using System.Diagnostics;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Leaves out what the camera cannot see because walls, floors or hills of the zone are in the way: parts of the zone, and
/// creatures, who ask with <see cref="Hides"/>. It decides anew in every frame, after the camera has moved and before anything is
/// drawn, so nothing appears late. What is left out moves to <see cref="HiddenLayer"/>, or is only drawn into shadows, because
/// its shadow may still be in view. Doors, leaves, bars, water and glass hide nothing. docs/reference/wall-culling.md.
/// </summary>
internal sealed partial class WallCulling : Node3D
{
    /// <summary>What is on this layer alone, the game's camera leaves out, and lights with shadows do not.</summary>
    internal const uint HiddenLayer = 1u << 16;
    /// <summary>
    /// Checks turn it off to compare, and so does CAMP_CHECK_WALLS=off.
    /// </summary>
    internal static bool On { get; set; } = OS.GetEnvironment("CAMP_CHECK_WALLS") != "off";

    /// <summary>Leave out only what has been hidden for so long, or some things would come and go at every step.</summary>
    private const float Patience = .3f;
    /// <summary>How many triangles a leaf holds, and how many a view looks at in any case.</summary>
    private const int LeafTriangles = 64, Least = 300;
    /// <summary>
    /// How many triangles of the walls that covered something in the view before each band draws first. As many in every view,
    /// however busy the computer is, or what they hide would come and go.
    /// </summary>
    private static readonly int Known = int.TryParse(OS.GetEnvironment("CAMP_CHECK_WALLS_KNOWN"), out int known) ? known : 1600;
    /// <summary>A leaf that has covered nothing in so many views is no longer among the first.</summary>
    private const int IdleViews = 12;
    /// <summary>After this long the walls left over wait for the next frame, if the camera then still stands. Fewer walls leave out less, never too much.</summary>
    private const double MostMilliseconds = .3;
    /// <summary>The checks try another limit.</summary>
    internal static double LimitForTest { get; set; } = MostMilliseconds;
    /// <summary>In how many boxes a part tells where it has anything.</summary>
    private const int BoxesPerPart = 8;
    /// <summary>How many times as many pieces as a block has may take its place.</summary>
    internal static float MorePieces { get; set; } = float.TryParse(OS.GetEnvironment("CAMP_CHECK_WALLS_PIECES"), System.Globalization.CultureInfo.InvariantCulture, out float more) ? more : 1.25f;
    private const float ReachMeters = 500f;
    private const float WaitSeconds = 1.5f;
    /// <summary>A block in parts becomes whole again only when that has been better for so long.</summary>
    private static readonly float SplitSeconds = float.TryParse(OS.GetEnvironment("CAMP_CHECK_WALLS_SPLIT"), System.Globalization.CultureInfo.InvariantCulture, out float wait) ? wait : .5f;
    private const int NodesPerFrame = 24;

    private readonly record struct Wall(Vector3 A, Vector3 B, Vector3 C, bool Both);
    private readonly record struct Leaf(Aabb Box, int First, int Count, float Area);

    private sealed class Part
    {
        internal MeshInstance3D? Node;
        internal ArrayMesh? Mesh;
        internal Aabb Box;
        /// <summary>Closer around what is in it, and the one that was last in view.</summary>
        internal Aabb[] Boxes = [];
        internal int Last;
        internal float Beyond;
        internal int Surfaces;
        internal float Covered;
        internal int Asked;
        internal bool Hidden, InView;
    }

    private sealed class Block
    {
        internal required MeshInstance3D Node;
        internal required ZoneBlock Made;
        internal Aabb Box;
        internal Part[] Parts = [];
        internal float Beyond;
        internal int Surfaces;
        internal float Covered;
        /// <summary>Its parts are drawn instead of it.</summary>
        internal bool Split;
        /// <summary>And whether they should be.</summary>
        internal bool Splits;
        /// <summary>For how long it should have been whole again.</summary>
        internal float Turning;
        internal bool Hidden;
    }

    private readonly List<Block> _blocks = new();
    private readonly WallView _view = new();
    private Wall[] _walls = [];
    private Leaf[] _leaves = [];
    private int[] _order = [];
    private Vector3 _arranged;
    private Task<int[]>? _arranging;
    private Task<(Wall[], Leaf[])>? _making;
    private Queue<(Block Block, Part Part)>? _hanging;
    private float _age;
    /// <summary>For how long the camera has stood still and all walls have been drawn.</summary>
    private float _still;
    private const float SettledSeconds = 2f;
    private (Transform3D At, float Fov, float Near, Vector2I Size) _last;

    /// <summary>The parts of the zone are ready, not only its walls.</summary>
    internal bool Ready { get; private set; }
    /// <summary>The view of this frame can be asked.</summary>
    internal bool Works { get; private set; }
    internal (double Milliseconds, int Triangles, int Leaves) Cost { get; private set; }
    internal (int Whole, int Split, int Parts, int HiddenParts) Counts => (_blocks.Count(b => b is { Split: false, Hidden: false }), _blocks.Count(b => b.Split),
        _blocks.Where(b => b.Split).Sum(b => b.Parts.Count(p => !p.Hidden)), _blocks.Where(b => b.Split).Sum(b => b.Parts.Count(p => p.Hidden)));

    internal WallCulling()
    {
        Name = "WallCulling";
        // After the camera and before the creatures ask.
        ProcessPriority = 8900;
    }

    internal void Take(MeshInstance3D node, ZoneBlock block) => _blocks.Add(new Block
    {
        // Leaves at the border sway out of it, and water has waves.
        Node = node, Made = block, Surfaces = block.Mesh.GetSurfaceCount(), Box = block.Mesh.GetAabb().Grow(3f), Beyond = ZoneRenderer.BeyondOf(node),
    });

    /// <summary>Whether walls are in front of all of this box, in the picture that is about to be drawn.</summary>
    internal bool Hides(Aabb box) => Works && !OnlySearchForTest && _view.Hides(box);

    public override void _Process(double delta)
    {
        Works = false;
        // Whatever another camera may look at has to be there: at character select, and in the pictures of a wormhole.
        if (!On || _pauses > 0 || !IsVisibleInTree() || GetViewport() is not Window || GetViewport().GetCamera3D() is not { } camera
            || (camera.CullMask & HiddenLayer) != 0 || camera.GetWorld3D() != GetWorld3D()) { ShowAll(); return; }
        if (!Prepare((float)delta)) return;
        long start = Stopwatch.GetTimestamp();
        Look(camera);
        Works = true;
        DrawingForTest = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        // Once nothing has moved for long enough, every answer stays as it is.
        if (Ready && (_still += (float)delta) < SettledSeconds + (float)delta) Sort((float)delta);
        Cost = (Stopwatch.GetElapsedTime(start).TotalMilliseconds, Cost.Triangles, Cost.Leaves);
    }

    private static readonly List<WallCulling> InWorld = new();
    private static int _pauses;

    /// <summary>Shows everything while another camera looks at the world. Each call needs one of <see cref="Resume"/>.</summary>
    internal static void Pause()
    {
        _pauses++;
        foreach (var one in InWorld) one.ShowAll();
    }
    internal static void Resume() => _pauses--;

    public override void _EnterTree() => InWorld.Add(this);
    public override void _ExitTree() => InWorld.Remove(this);

    private bool Prepare(float delta)
    {
        // Not while the zone is still coming up.
        if ((_age += delta) < WaitSeconds) return false;
        _making ??= EngineWork.Run(Make);
        if (!_making.IsCompletedSuccessfully) return false;
        if (_hanging == null)
        {
            (_walls, _leaves) = _making.Result;
            _order = Arrange(_arranged = GetViewport().GetCamera3D().GlobalPosition);
            _hanging = new(_blocks.SelectMany(b => b.Parts.Select(p => (b, p))));
        }
        for (int i = 0; i < NodesPerFrame && _hanging.TryDequeue(out var next); i++)
        {
            var part = next.Part;
            AddChild(part.Node = new MeshInstance3D
            {
                Name = $"Part{GetChildCount()}", Mesh = part.Mesh, Layers = LightShadows.ZoneLayer, ExtraCullMargin = 3f, Visible = false,
                // The block that it belongs to goes on throwing the shadow.
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            });
            ZoneRenderer.Limit(part.Node, next.Block.Node.Mesh.GetAabb());
            _still = 0f;
            part.Beyond = ZoneRenderer.BeyondOf(part.Node);
        }
        Ready = _hanging.Count == 0;
        return true;
    }

    // ----- Once for each zone, on another thread.

    private (Wall[], Leaf[]) Make()
    {
        var walls = new List<Wall>();
        var solid = _blocks.Where(b => b.Made.Solid && b.Made.Surfaces.Length > 0).ToArray();
        if (solid.Length == 0) return ([], []);
        var whole = solid.Select(b => b.Box).Aggregate((a, b) => a.Merge(b));
        // Small rooms in small zones, and not too many parts in large ones.
        float side = whole.Size.X * whole.Size.Z > 1.2e6f ? 128f : 64f;
        foreach (var block in solid)
        {
            EngineWork.StopIfClosing();
            var made = block.Made;
            foreach (var s in made.Surfaces) Gather(s, s.MaterialId >= 0 && s.MaterialId < made.Materials.Length ? made.Materials[s.MaterialId] : null, walls);
            block.Parts = Cut(made, side);
        }
        var all = walls.ToArray();
        var leaves = new List<Leaf>();
        if (all.Length > 0) Halve(all, 0, all.Length, leaves);
        return (all, leaves.ToArray());
    }

    /// <summary>Whether nothing at all can be seen through a material.</summary>
    private static bool Blocks(Material? material) => material is StandardMaterial3D
    {
        Transparency: BaseMaterial3D.TransparencyEnum.Disabled, DistanceFadeMode: BaseMaterial3D.DistanceFadeModeEnum.Disabled, ProximityFadeEnabled: false,
        NoDepthTest: false, Grow: false, BillboardMode: BaseMaterial3D.BillboardModeEnum.Disabled, CullMode: not BaseMaterial3D.CullModeEnum.Front,
    };

    private static void Gather(MeshSurfaceData s, Material? material, List<Wall> into)
    {
        if (!Blocks(material)) return;
        // Trunks and ice are drawn by shaders of their own that show only the front, whatever their material says.
        bool both = s.Sway.Length == 0 && s.Ice.Length == 0 && ((StandardMaterial3D)material!).CullMode == BaseMaterial3D.CullModeEnum.Disabled;
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            int a = s.Indices[i], b = s.Indices[i + 1], c = s.Indices[i + 2];
            // What the wind moves is not always where it is stored.
            if (s.Sway.Length > 0 && (Sways(a) || Sways(b) || Sways(c))) continue;
            // As the mesh has them, see ZoneCacheReader.BuildMesh.
            into.Add(new Wall(FireVolumes.At(s, a), FireVolumes.At(s, c), FireVolumes.At(s, b), both));
        }
        bool Sways(int at) => s.Sway[at * 2] != 0f || s.Sway[at * 2 + 1] != 0f;
    }

    /// <summary>Puts triangles that are close to each other together.</summary>
    private static void Halve(Wall[] walls, int first, int count, List<Leaf> into)
    {
        Vector3 low = walls[first].A, high = low, least = Vector3.Inf, most = -Vector3.Inf;
        for (int i = first; i < first + count; i++)
        {
            var (a, b, c, _) = walls[i];
            (low, high) = (low.Min(a).Min(b).Min(c), high.Max(a).Max(b).Max(c));
            var middle = a + b + c;
            (least, most) = (least.Min(middle), most.Max(middle));
        }
        if (count <= LeafTriangles) { into.Add(new Leaf(new Aabb(low, high - low).Grow(.01f), first, count, walls.AsSpan(first, count).ToArray().Sum(w => (w.B - w.A).Cross(w.C - w.A).Length() * .5f))); return; }
        int axis = (int)(most - least).MaxAxisIndex();
        var keys = new float[count];
        for (int i = 0; i < count; i++) keys[i] = walls[first + i].A[axis] + walls[first + i].B[axis] + walls[first + i].C[axis];
        keys.AsSpan().Sort(walls.AsSpan(first, count));
        Halve(walls, first, count / 2, into);
        Halve(walls, first + count / 2, count - count / 2, into);
    }

    private static Part[] Cut(ZoneBlock block, float side)
    {
        var cells = new Dictionary<(int, int, int), List<MeshSurfaceData>>();
        foreach (var s in block.Surfaces)
        {
            var own = new Dictionary<(int, int, int), List<int>>();
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                var middle = (FireVolumes.At(s, s.Indices[i]) + FireVolumes.At(s, s.Indices[i + 1]) + FireVolumes.At(s, s.Indices[i + 2])) / 3f;
                var key = KeyOf(middle, side);
                if (!own.TryGetValue(key, out var list)) own[key] = list = new();
                list.AddRange([s.Indices[i], s.Indices[i + 1], s.Indices[i + 2]]);
            }
            foreach (var (key, corners) in own)
            {
                if (!cells.TryGetValue(key, out var some)) cells[key] = some = new();
                some.Add(Only(s, corners));
            }
        }
        // One part would be the block itself, but it can still be left out.
        var parts = new List<Part>();
        foreach (var some in cells.Values)
        {
            if (ZoneCacheReader.BuildMesh(some, block.Materials) is not { } mesh) continue;
            float margin = some.Any(s => s.Sway.Length > 0) ? 3f : .05f;
            parts.Add(new Part { Mesh = mesh, Box = mesh.GetAabb().Grow(margin), Boxes = Around(some, margin), Surfaces = mesh.GetSurfaceCount() });
        }
        return parts.ToArray();
    }

    private static Aabb[] Around(List<MeshSurfaceData> some, float margin)
    {
        var triangles = new List<Aabb>();
        foreach (var s in some)
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                Vector3 a = FireVolumes.At(s, s.Indices[i]), b = FireVolumes.At(s, s.Indices[i + 1]), c = FireVolumes.At(s, s.Indices[i + 2]), low = a.Min(b).Min(c);
                triangles.Add(new Aabb(low, a.Max(b).Max(c) - low));
            }
        var groups = new List<Aabb[]> { triangles.ToArray() };
        while (groups.Count < BoxesPerPart && groups.MaxBy(g => g.Length) is { Length: > 1 } largest)
        {
            groups.Remove(largest);
            Vector3 least = largest.Select(t => t.GetCenter()).Aggregate((a, b) => a.Min(b)), most = largest.Select(t => t.GetCenter()).Aggregate((a, b) => a.Max(b));
            int axis = (int)(most - least).MaxAxisIndex();
            Array.Sort(largest.Select(t => t.GetCenter()[axis]).ToArray(), largest);
            groups.Add(largest[..(largest.Length / 2)]);
            groups.Add(largest[(largest.Length / 2)..]);
        }
        return groups.Select(g => g.Aggregate((a, b) => a.Merge(b)).Grow(margin)).ToArray();
    }

    private static (int, int, int) KeyOf(Vector3 at, float side) => (Mathf.FloorToInt(at.X / side), Mathf.FloorToInt(at.Y / (side * .5f)), Mathf.FloorToInt(at.Z / side));

    private static MeshSurfaceData Only(MeshSurfaceData s, List<int> corners)
    {
        var known = new Dictionary<int, int>();
        var (indices, from) = (new int[corners.Count], new List<int>());
        for (int i = 0; i < indices.Length; i++)
        {
            if (!known.TryGetValue(corners[i], out int at)) { known[corners[i]] = at = from.Count; from.Add(corners[i]); }
            indices[i] = at;
        }
        float[] Take(float[] all, int each)
        {
            if (all.Length == 0) return [];
            var some = new float[from.Count * each];
            for (int i = 0; i < from.Count; i++) Array.Copy(all, from[i] * each, some, i * each, each);
            return some;
        }
        return new MeshSurfaceData { MaterialId = s.MaterialId, Indices = indices, Positions = Take(s.Positions, 3), Normals = Take(s.Normals, 3), Uvs = Take(s.Uvs, 2), Sway = Take(s.Sway, 2), Ice = Take(s.Ice, CrystalIce.Each) };
    }

    // ----- In every frame.

    private Plane[] _planes = [];

    /// <summary>Draws the walls, the nearest ones first, and skips those that others already cover.</summary>
    private void Look(Camera3D camera)
    {
        _planes = camera.GetFrustum().ToArray();
        var at = camera.GetCameraTransform();
        var root = GetViewport();
        var picture = ((Window)root).Size;
        float scale = root.Scaling3DScale;
        var size = new Vector2I(Math.Max(16, (int)(picture.X * scale)), Math.Max(16, (int)(picture.Y * scale)));
        // Every second point of a very large picture.
        while (size.X > 2000) size = (size + Vector2I.One) / 2;
        var now = (at, camera.Fov, camera.Near, size);
        _start = Stopwatch.GetTimestamp();
        if (now == _last)
        {
            // It stands still, so there is time for the walls that were left over.
            if (_view.Bands.All(b => b.Done)) return;
            _still = 0f;
            // There is more of it than while the camera moves, but not so much that a frame would be late.
            _limit = LimitForTest * 3;
            Parallel.For(0, _view.Bands.Length, _work!);
            return;
        }
        _last = now;
        _still = 0f;
        _limit = LimitForTest;
        _view.Begin(at, camera.Fov, camera.Near, size.X, size.Y);
        if (_arranging is { IsCompleted: true } done) (_order, _arranging) = (done.IsCompletedSuccessfully ? done.Result : _order, null);
        if (_arranging == null && at.Origin.DistanceSquaredTo(_arranged) > 1f)
        {
            _arranged = at.Origin;
            _arranging = EngineWork.Run(() => Arrange(at.Origin));
        }
        // Where the camera looks somewhere else, the most promising walls come first again. Otherwise the search goes on where it was.
        bool elsewhere = at.Origin.DistanceSquaredTo(_begun.Origin) > 9f || at.Basis.Z.Dot(_begun.Basis.Z) < .99f || !Remember;
        if (elsewhere) _begun = at;
        foreach (var band in _view.Bands)
        {
            if (elsewhere || band.Next >= _order.Length) band.Next = 0;
            (band.Left, band.Done, band.Begun) = (_order.Length, false, false);
        }
        Parallel.For(0, _view.Bands.Length, _work ??= Fill);
        int looked = _view.Bands.Max(b => b.Looked), leaves = _view.Bands.Max(b => b.Leaves);
        Cost = (0, looked, leaves);
    }

    /// <summary>
    /// The walls in the order in which they are likely to hide the most: by how much of the view they fill. It need not be exact,
    /// so it is made on another thread and used until the next one is ready.
    /// </summary>
    private int[] Arrange(Vector3 eye)
    {
        var (sizes, order) = (new float[_leaves.Length], new int[_leaves.Length]);
        int n = 0;
        for (int i = 0; i < _leaves.Length; i++)
        {
            var box = _leaves[i].Box;
            if (eye.DistanceSquaredTo(eye.Clamp(box.Position, box.End)) > ReachMeters * ReachMeters) continue;
(sizes[n], order[n++]) = (-Weight(_leaves[i], eye), i);
        }
        Array.Sort(sizes, order, 0, n);
        return order[..n];
    }

    /// <summary>How much of the view a leaf may fill.</summary>
    private static float Weight(in Leaf leaf, Vector3 eye)
        // The middle too, or a large leaf around the camera would always come first.
        => leaf.Area / (1f + eye.DistanceSquaredTo(eye.Clamp(leaf.Box.Position, leaf.Box.End)) + eye.DistanceSquaredTo(leaf.Box.GetCenter()) * .25f);

    /// <summary>For the checks: whether the walls that covered something in the last view come first.</summary>
    internal static bool Remember { get; set; } = OS.GetEnvironment("CAMP_CHECK_WALLS_REMEMBER") != "off";
    private Transform3D _begun;
    private long _start;
    private double _limit;
    private Action<int>? _work;

    private void Fill(int number)
    {
        var band = _view.Bands[number];
        (band.Looked, band.Leaves) = (0, 0);
        if (!band.Begun) Again(band);
        int least = band.Looked + (Remember ? Least / 3 : Least);
        while (band.Left > 0)
        {
            // Most leaves are beside the view and quickly passed. Looking at the clock takes about as long as that.
            if (band.Looked >= least && (band.Left & 7) == 0 && Stopwatch.GetElapsedTime(_start).TotalMilliseconds > _limit) return;
            if (band.Next >= _order.Length) band.Next = 0;
            int which = _order[band.Next++];
            band.Left--;
            if (Remember && band.IsUseful[which]) continue;
            ref var leaf = ref _leaves[which];
            // Here and not for all of them before: a large zone has tens of thousands, and time is up long before the last.
            if (!CullWatch.Touches(_planes, leaf.Box) || band.Skips(leaf.Box)) continue;
            int gain = Draw(band, leaf);
            if (gain == 0 || !Remember) continue;
            band.IsUseful[which] = true;
            band.Useful.Add((which, gain / (float)leaf.Count, 0));
        }
        band.Done = true;
    }

    /// <summary>
    /// The walls that covered something in the view before most likely do so again. They are drawn anew, so they never cover
    /// more than they do now.
    /// </summary>
    private void Again(WallView.Band band)
    {
        band.Begun = true;
        if (band.IsUseful.Length != _leaves.Length) { band.IsUseful = new bool[_leaves.Length]; band.Useful.Clear(); }
        if (!Remember) return;
        var known = band.Useful;
        known.Sort(static (a, b) => b.Weight.CompareTo(a.Weight));
        int kept = 0;
        for (int i = 0; i < known.Count; i++)
        {
            var (which, weight, idle) = known[i];
            ref var leaf = ref _leaves[which];
            if (band.Looked < Known)
            {
                bool covers = CullWatch.Touches(_planes, leaf.Box) && !band.Skips(leaf.Box) && Draw(band, leaf) > 0;
                idle = covers ? 0 : idle + 1;
                weight = covers ? band.Gain / (float)leaf.Count : weight * .7f;
            }
            if (idle < IdleViews) known[kept++] = (which, weight, idle);
            else band.IsUseful[which] = false;
        }
        known.RemoveRange(kept, known.Count - kept);
    }

    private int Draw(WallView.Band band, in Leaf leaf)
    {
        band.Gain = 0;
        for (int i = leaf.First; i < leaf.First + leaf.Count; i++) { ref var w = ref _walls[i]; band.Add(w.A, w.B, w.C, w.Both); }
        band.Looked += leaf.Count;
        band.Leaves++;
        return band.Gain;
    }

    /// <summary>Whether the picture shows nothing of a part.</summary>
    private bool Unseen(Part part)
    {
        if (part.Boxes.Length < 2) return _view.Hides(part.Box);
        // Most often the same one shows as in the frame before.
        if (!_view.Hides(part.Boxes[part.Last])) return false;
        for (int i = 0; i < part.Boxes.Length; i++) if (i != part.Last && !_view.Hides(part.Boxes[i])) { part.Last = i; return false; }
        return true;
    }

    /// <summary>What is drawn is asked about only every so many frames, because it stays for a while anyway. What is hidden, in each.
    /// An odd number, or a camera that trembles would always be asked about at the same end of it.</summary>
    private const int Turns = 7;
    private int _frame;

    private void Sort(float delta)
    {
        _frame++;
        _delta = delta;
        _asked.Clear();
        foreach (var block in _blocks) if (Reaches(block.Box, block.Beyond) && CullWatch.Touches(_planes, block.Box)) _asked.Add(block);
        // Several processor cores look, and only this thread changes what is drawn.
        if (_asked.Count < 8) for (int i = 0; i < _asked.Count; i++) Ask(i);
        else Parallel.For(0, _asked.Count, _ask ??= Ask);
        foreach (var block in _asked)
        {
            if (block.Parts.Length == 0)
            {
                bool hide = block.Covered >= Patience && !OnlySearchForTest;
                if (hide != block.Hidden) Hide(block, hide);
                continue;
            }
            if (block.Splits && !block.Split || !block.Splits && block.Split && (block.Turning >= SplitSeconds || OnlySearchForTest)) Split(block, block.Splits);
            if (!block.Split) continue;
            foreach (var part in block.Parts)
            {
                bool hide = part.Covered >= Patience;
                if (hide != part.Hidden) Hide(part, hide);
            }
        }
    }

    private readonly List<Block> _asked = new();
    private Action<int>? _ask;
    private float _delta;

    /// <summary>What walls hide of a block, and whether its parts should take its place. Runs on any thread, for each block on one.</summary>
    private void Ask(int number)
    {
        var block = _asked[number];
        int turn = _frame + number;
        if (block.Parts.Length == 0)
        {
            // Water, glass and the like.
            if (block.Hidden || turn % Turns == 0) Wait(ref block.Covered, _view.Hides(block.Box), block.Hidden ? _delta : _delta * Turns);
            return;
        }
        bool covered = _view.Hides(block.Box);
        int surfaces = 0, away = 0;
        foreach (var part in block.Parts)
        {
            if (part.Hidden || turn++ % Turns == 0) Ask(part, covered, part.Hidden ? _delta : _delta * Turns);
            if (!part.InView || part.Covered >= Patience) away++;
            else surfaces += part.Surfaces;
        }
        // Not many more pieces to draw than the block has, because each costs the thread that draws some time.
        block.Splits = away > 0 && !OnlySearchForTest && surfaces <= (block.Split ? 1.2f : 1f) * (block.Surfaces * MorePieces + 4f);
        // Changing costs time too, and near the limit the answer would come and go with every step.
        block.Turning = block.Splits == block.Split ? 0f : block.Turning + _delta;
        if (!block.Splits && !block.Split) return;
        // Nothing goes, or stays away, by an answer from an earlier frame.
        foreach (var part in block.Parts) if (part.Covered >= Patience && part.Asked != _frame) Ask(part, covered, 0f);
    }

    /// <summary>Asks about everything again, though the camera stands still.</summary>
    internal void Wake() => _still = 0f;

    /// <summary>Whether Godot draws something at that distance.</summary>
    private bool Reaches(Aabb box, float beyond) => _last.At.Origin.DistanceTo(box.GetCenter()) <= ZoneRenderer.Reach + beyond;

    private void Ask(Part part, bool covered, float delta)
    {
        part.Asked = _frame;
        part.InView = Reaches(part.Box, part.Beyond) && CullWatch.Touches(_planes, part.Box);
        Wait(ref part.Covered, part.InView && (covered || Unseen(part)), delta);
    }

    private static void Wait(ref float covered, bool now, float delta) => covered = now ? MathF.Min(covered + delta, Patience * 2f) : 0f;

    private void Hide(Block block, bool hide)
    {
        HidingsForTest++;
        block.Hidden = hide;
        if (block.Made.Solid) block.Node.CastShadow = hide ? GeometryInstance3D.ShadowCastingSetting.ShadowsOnly : GeometryInstance3D.ShadowCastingSetting.On;
        else block.Node.Layers = hide ? HiddenLayer : LightShadows.ZoneLayer;
    }

    private void Hide(Part part, bool hide)
    {
        HidingsForTest++;
        part.Hidden = hide;
        part.Node!.Layers = hide ? HiddenLayer : LightShadows.ZoneLayer;
    }

    /// <summary>For the checks: looks for hidden things as always but shows them all, to tell what the search costs.</summary>
    internal static bool OnlySearchForTest { get; set; }
    /// <summary>For the checks: how often single pieces were hidden or shown.</summary>
    internal int HidingsForTest { get; private set; }

    /// <summary>For the checks: how often blocks have changed between whole and parts.</summary>
    internal int ChangesForTest { get; private set; }

    private void Split(Block block, bool split)
    {
        ChangesForTest++;
        block.Turning = 0f;
        block.Split = split;
        block.Node.CastShadow = split ? GeometryInstance3D.ShadowCastingSetting.ShadowsOnly : GeometryInstance3D.ShadowCastingSetting.On;
        foreach (var part in block.Parts) part.Node!.Visible = split;
    }

    private void ShowAll()
    {
        _still = 0f;
        foreach (var block in _blocks)
        {
            if (block.Split) Split(block, false);
            if (block.Hidden) Hide(block, false);
            if (block.Covered == 0f && block.Parts.Length == 0) continue;
            block.Covered = 0f;
            foreach (var part in block.Parts) part.Covered = 0f;
        }
    }

    /// <summary>For the checks: how many triangles the camera draws of the zone, and how many it would without this.</summary>
    internal (long Now, long Without) TrianglesForTest(Plane[] planes)
    {
        long now = 0, without = 0;
        foreach (var block in _blocks)
        {
            if (!CullWatch.Touches(planes, block.Box) || !CullWatch.InRange(block.Node, block.Box, GetViewport().GetCamera3D().GlobalPosition)) continue;
            without += block.Made.Triangles;
            if (!block.Split) now += block.Hidden ? 0 : block.Made.Triangles;
            else foreach (var part in block.Parts) if (!part.Hidden && CullWatch.Touches(planes, part.Box) && CullWatch.InRange(part.Node!, part.Box, GetViewport().GetCamera3D().GlobalPosition)) now += Enumerable.Range(0, part.Surfaces).Sum(i => part.Mesh!.SurfaceGetArrayIndexLen(i) / 3);
        }
        return (now, without);
    }

    internal Vector2I SizeForTest => _last.Size;
    internal double DrawingForTest { get; private set; }
    internal float CoverForTest => _view.Share;
    internal string WhyForTest(Aabb box) => _view.WhyForTest(box);
    /// <summary>For the checks: whether the triangle with this middle is left out now.</summary>
    internal bool LeavesOut(MeshInstance3D node, Vector3 middle)
    {
        var block = _blocks.First(b => b.Node == node);
        if (!block.Split) return block.Hidden;
        return block.Parts.Where(p => p.Box.Grow(.1f).HasPoint(middle)).All(p => p.Hidden);
    }

    /// <summary>For the checks: every piece of the zone that is drawn, and why it is not left out.</summary>
    internal IEnumerable<(MeshInstance3D Block, Aabb Box, int Triangles, string Kind, string Why)> DrawnForTest(Plane[] planes)
    {
        foreach (var block in _blocks)
        {
            if (!CullWatch.Touches(planes, block.Box) || block.Hidden) continue;
            if (!block.Split)
            {
                int hidden = block.Parts.Count(p => p.Covered >= Patience || !CullWatch.Touches(planes, p.Box));
                yield return (block.Node, block.Box, block.Made.Triangles, block.Parts.Length == 0 ? "water" : $"whole block, {hidden} of {block.Parts.Length} parts hidden, surfaces {block.Parts.Where(p => p.InView && p.Covered < Patience).Sum(p => p.Surfaces)} instead of {block.Surfaces}", _view.WhyForTest(block.Box));
            }
            else foreach (var part in block.Parts)
                if (!part.Hidden && CullWatch.Touches(planes, part.Box))
                    yield return (block.Node, part.Box, Enumerable.Range(0, part.Surfaces).Sum(i => part.Mesh!.SurfaceGetArrayIndexLen(i) / 3), "part", _view.WhyForTest(part.Box));
        }
    }
}
