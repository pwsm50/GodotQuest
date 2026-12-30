using Godot;

namespace CampCheck.World;

/// <summary>
/// Finds ways for creatures over the solid ground of one zone: around walls, through doorways, up stairs, over bridges and
/// through water. It works out the ground piece by piece where somebody needs a way, on a thread of its own, so a zone needs no
/// prepared files. docs/reference/pathfinding.md.
/// </summary>
internal sealed class ZonePaths
{
    /// <summary>A way that was asked for. Read the rest only once it is known.</summary>
    internal sealed class Way
    {
        private volatile bool _known;
        internal bool IsKnown { get => _known; set => _known = value; }
        /// <summary>Where it was meant to lead.</summary>
        internal Vector3 Goal { get; init; }
        /// <summary>The steps of a chase, about half a meter apart, from the start to the goal or as close as it gets.</summary>
        internal Vector3[] Steps { get; set; } = [];
        /// <summary>The places where a patrol has to turn, without start and goal. Empty when it should walk straight on.</summary>
        internal System.Numerics.Vector3[] Corners { get; set; } = [];
        /// <summary>It leads all the way.</summary>
        internal bool Arrives { get; set; }
        /// <summary>Nothing stands between start and goal.</summary>
        internal bool IsStraight { get; set; }
        /// <summary>The place itself is inside something. The patrol ends its leg at the last corner.</summary>
        internal bool EndsEarly { get; set; }
        /// <summary>For checks: why it does not lead all the way.</summary>
        internal string Why { get; set; } = "";
        /// <summary>The steps that one reaches by a ladder, and whether it goes up.</summary>
        internal Dictionary<int, (Climb Ladder, bool Up)>? Climbs { get; set; }
    }

    /// <summary>A ladder: where the feet are at its lower and upper end, the spot on the floor at the top, and the direction of the rungs.</summary>
    /// <param name="Ramp">Flat enough to run up, without climbing.</param>
    internal sealed record Climb(Vector3 Foot, Vector3 Top, Vector3 Off, Vector3 Toward, bool Ramp = false);

    /// <summary>The ladders of the zone. Set before anybody asks for a way.</summary>
    internal IReadOnlyList<Climb> Ladders { get; set; } = [];

    /// <summary>Raise it when ways come out differently than before, so that servers do not go on with the old ones they keep.</summary>
    internal const int Revision = 1;

    private const float Cell = .6f, Block = 12f;
    /// <summary>The height at which walls stop a creature, and the height of what it would rather walk around.</summary>
    private const float Chest = 1.3f, Knee = .7f;
    /// <summary>The highest step a creature takes, as in a chase without a way.</summary>
    private const float Step = 1.25f;
    private const float Wade = .6f, Shoulder = .35f, Stride = .3f, DeepestDrop = 40f;
    private const float Flat = .2f, Steep = .05f;
    private const int SearchLimit = 40_000, FishLimit = 10_000, ChaseAreas = 1_500, MostAreas = 8_000;

    /// <summary>
    /// On a server, which has many zones and little memory: it keeps less of the ground in mind the more zones are awake, and
    /// nothing at all once nobody has asked for a way for a while.
    /// </summary>
    internal bool Served { get; init; }
    /// <summary>How many zones of this server are awake.</summary>
    internal static int Awake { get; set; }
    private const int ServedColumns = 1_200_000, RestMs = 15_000;
    private int MostColumns => !Served ? 250_000 : Math.Clamp(ServedColumns / Math.Max(1, Awake), 25_000, 120_000);
    /// <summary>How long the lists of triangles of all spots may be together. They are quick to make again.</summary>
    private int MostSorted => Served ? 1_000_000 : int.MaxValue;
    private long _asked;
    private bool _rests;
    private int _waiting;

    private const byte Unknown = 254, None = 255, Low = 32, Drop = 64, Index = 31;
    private static readonly (int X, int Z)[] Around = [(1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -1), (1, -1)];

    /// <summary>
    /// What is known about one square of the coarse grid, in a few long lists. An object for every spot would be hundreds of
    /// thousands of them, and the garbage collector stops the whole game while it moves those.
    /// </summary>
    private sealed class Square
    {
        /// <summary>For each spot where its floors and its solid surfaces start and how many there are. Floors is -1 while nobody has looked.</summary>
        public readonly (int First, short Floors, short Surfaces, int Under)[] Spots = new (int, short, short, int)[Patch * Patch];
        public float[] Heights = new float[Patch * Patch], Solid = new float[Patch * Patch];
        public byte[] Kinds = new byte[Patch * Patch], Edges = new byte[Patch * Patch * 8];
        public int[] Areas = new int[Patch * Patch];
        public int Floors, Surfaces;

        public Square() => Array.Fill(Spots, (0, (short)-1, (short)0, 0));
    }

    /// <summary>Everything above and below one spot of the grid.</summary>
    private readonly struct Column(Square square, int spot)
    {
        private readonly (int First, short Floors, short Surfaces, int Under) _at = square.Spots[spot];
        // Always by way of the square, whose lists are replaced when they grow.
        /// <summary>Where one can stand or swim, from the bottom up.</summary>
        public ReadOnlySpan<float> Heights => square.Heights.AsSpan(_at.First, _at.Floors);
        /// <summary>1 for wet, 2 for swimming at the surface, 4 for lava.</summary>
        public ReadOnlySpan<byte> Kinds => square.Kinds.AsSpan(_at.First, _at.Floors);
        public Span<byte> Edges => square.Edges.AsSpan(_at.First * 8, _at.Floors * 8);
        /// <summary>Every solid surface, walkable or not.</summary>
        public ReadOnlySpan<float> Solid => square.Solid.AsSpan(_at.Under, _at.Surfaces);
        /// <summary>The area that each floor belongs to, or -1 while nobody has looked.</summary>
        public Span<int> Areas => square.Areas.AsSpan(_at.First, _at.Floors);
    }

    /// <summary>Spots of one square of the coarse grid that are connected on foot. Long ways are first planned from area to area.</summary>
    private sealed class Area
    {
        public Vector3 Middle;
        /// <summary>1 for wet, 4 for lava.</summary>
        public byte Kind;
        /// <summary>Steps that lead out of it.</summary>
        public (short X, short Z, short Floor, byte How)[]? Exits;
        /// <summary>The areas next to it, once somebody has asked, and whether one climbs or jumps there.</summary>
        public (int Area, byte How)[]? Next;
    }

    private const int Patch = 16;
    private readonly List<Area> _areas = new();
    /// <summary>The squares whose spots know their areas, and the number of the first area of each square ever divided.</summary>
    private readonly HashSet<(int, int)> _patches = new();
    private readonly Dictionary<(int, int), int> _firstAreas = new();

    private readonly ZoneTriangles _faces;
    private readonly FloorGrid _blocks;
    private readonly Func<ZoneRegions?> _regions;
    /// <summary>For each square of the coarse grid, which triangles touch each of its spots: where a spot's list starts, and all lists.</summary>
    private readonly Dictionary<(int, int), (int[] From, int[] All)> _tiles = new();
    private int[]? _marks;
    private int _mark;
    private readonly Dictionary<(int, int), Square> _columns = new();
    private int _known, _sorted;
    // Most questions are about the same square as the one before.
    private (int X, int Z) _lastTile = (int.MinValue, 0), _lastColumns = (int.MinValue, 0);
    private (int[] From, int[] All) _tile;
    private Square _square = new();

    private readonly object _work = new(), _line = new();
    private readonly Queue<Action> _urgent = new(), _patient = new();
    private bool _running;
    private volatile bool _hurry;
    private bool _gaveWay;

    /// <summary>A patrol can wait when a chase needs a way.</summary>
    private bool GivesWay(bool jumps) => !jumps && !Immediate && (Served ? Line.Hurries : _hurry) && (_gaveWay = true);

    /// <summary>For checks, which run many ticks at once: every way is known as soon as it is asked for.</summary>
    internal bool Immediate { get; set; }
    /// <summary>For comparing with how it was before: nobody finds a way.</summary>
    internal static readonly bool IsOff = OS.GetEnvironment("CAMP_CHECK_NO_PATHS") == "1";
    /// <summary>How many times farther than usual it looks for a way.</summary>
    internal int PatienceForTest { get; init; } = 1;
    internal int Searches { get; private set; }
    internal double SlowestMs { get; private set; }
    internal double TotalMs { get; private set; }
    internal int Known => _known;

    /// <param name="faces">Three corners for each triangle. Never changed afterwards.</param>
    /// <param name="blocks">Which triangles lie in each square of 12 m.</param>
    internal ZonePaths(ZoneTriangles faces, FloorGrid blocks, Func<ZoneRegions?> regions)
        => (_faces, _blocks, _regions) = (faces, blocks, regions);

    // ------------------------------------------------------------------------------------------------ asking

    /// <summary>A way for a chase, which may also jump down.</summary>
    /// <param name="climbs">Whether it may use ladders.</param>
    internal Way Chase(Vector3 from, Vector3 to, bool fish, bool climbs = false) => Ask(from, to, fish, false, climbs);

    /// <summary>A way between two points of a route. Straight unless something solid is there and the way around is not too long.</summary>
    internal Way Patrol(System.Numerics.Vector3 from, System.Numerics.Vector3 to, bool fish)
        => Ask(new Vector3(from.X, from.Y, from.Z), new Vector3(to.X, to.Y, to.Z), fish, true);

    private Way Ask(Vector3 from, Vector3 to, bool fish, bool patrol, bool climbs = false)
    {
        var way = new Way { Goal = to };
        void Find()
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            try { lock (_work) { if (patrol) FindPatrol(way, from, fish); else FindChase(way, from, fish, climbs && !fish && Ladders.Count > 0); } }
            catch (Exception e) { GD.PushWarning($"EverQuest: no way from {from} to {to}: {e}"); }
            if (_gaveWay)
            {
                // Later, from the start. What it found out about the ground stays known.
                _gaveWay = false;
                (way.Corners, way.EndsEarly) = ([], false);
                if (Served) Line.Add(this, Find, false);
                else lock (_line) _patient.Enqueue(Find);
                return;
            }
            Searches++;
            TotalMs += clock.Elapsed.TotalMilliseconds;
            SlowestMs = Math.Max(SlowestMs, clock.Elapsed.TotalMilliseconds);
            way.IsKnown = true;
        }
        if (Immediate) { Find(); return way; }
        if (Served)
        {
            _asked = System.Environment.TickCount64;
            Line.Add(this, Find, !patrol);
            lock (_line)
            {
                if (_rests) return way;
                _rests = true;
            }
            _ = RestAsync();
            return way;
        }
        lock (_line)
        {
            (patrol ? _patient : _urgent).Enqueue(Find);
            if (!patrol) _hurry = true;
            if (_running) return way;
            _running = true;
        }
        Task.Run(Work);
        return way;
    }

    /// <summary>
    /// The one thread that looks for ways in all zones of a server. With one for each zone, thirty zones with patrols would take
    /// every processor of a small machine from the players. Chases go first, and the server itself before any of it.
    /// </summary>
    private static class Line
    {
        private static readonly Queue<(ZonePaths Zone, Action Find)> Urgent = new(), Patient = new();
        private static bool _open;
        internal static volatile bool Hurries;

        internal static void Add(ZonePaths zone, Action find, bool urgent)
        {
            lock (Urgent)
            {
                (urgent ? Urgent : Patient).Enqueue((zone, find));
                zone._waiting++;
                if (urgent) Hurries = true;
                Monitor.Pulse(Urgent);
                if (_open) return;
                _open = true;
            }
            new Thread(Run) { IsBackground = true, Name = "Ways", Priority = ThreadPriority.BelowNormal }.Start();
        }

        // .NET leaves out the priority of a thread on Linux. There it is a number of the thread itself.
        [System.Runtime.InteropServices.DllImport("libc", EntryPoint = "setpriority")]
        private static extern int SetPriority(int which, uint who, int nice);

        private static void Run()
        {
            if (OperatingSystem.IsLinux()) try { _ = SetPriority(0, 0, 10); } catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException) { }
            while (true)
            {
                (ZonePaths Zone, Action Find) next;
                lock (Urgent)
                {
                    while (Urgent.Count + Patient.Count == 0) Monitor.Wait(Urgent);
                    if (!Urgent.TryDequeue(out next)) next = Patient.Dequeue();
                    Hurries = Urgent.Count > 0;
                }
                // Mistakes are caught inside, so that this thread never ends.
                next.Find();
                next.Zone._asked = System.Environment.TickCount64;
                lock (Urgent) next.Zone._waiting--;
            }
        }
    }

    private void Work()
    {
        // The game itself comes first on a busy computer.
        Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
        try
        {
            while (true)
            {
                Action next;
                lock (_line)
                {
                    bool chase = _urgent.TryDequeue(out next!);
                    _hurry = _urgent.Count > 0;
                    if (!chase && !_patient.TryDequeue(out next!)) { _running = false; return; }
                }
                next();
            }
        }
        finally { Thread.CurrentThread.Priority = ThreadPriority.Normal; }
    }

    private void FindChase(Way way, Vector3 from, bool fish, bool climbs)
    {
        Trim();
        var steps = new List<Vector3> { from };
        Vector3 goal = Under(climbs ? OffLadder(way.Goal) : way.Goal, fish);
        if (Walk(from, goal, Shoulder, fish, 0f, steps)) (way.IsStraight, way.Arrives, way.Steps) = (true, true, Thin(steps));
        else
        {
            _climbs = climbs;
            var nodes = Search(from, goal, fish, float.MaxValue, true, out bool arrives);
            _climbs = false;
            way.Why = _why;
            way.Arrives = arrives;
            way.Steps = climbs ? Pieces(way, nodes) : nodes.Count == 0 ? [] : Thin(Pull(nodes, fish, true));
        }
    }

    // ------------------------------------------------------------------------------------------------ ladders

    private bool _climbs;
    private (Climb Ladder, (int X, int Z, int Floor) Low, (int X, int Z, int Floor) High)[]? _links;

    /// <summary>The spots of the grid at both ends of each ladder.</summary>
    private (Climb Ladder, (int X, int Z, int Floor) Low, (int X, int Z, int Floor) High)[] Links()
    {
        if (_links != null) return _links;
        var links = new List<(Climb, (int, int, int), (int, int, int))>();
        foreach (var ladder in Ladders)
            if (Anchor(Under(ladder.Foot, false), false) is { } low && Anchor(Under(ladder.Off, false), false) is { } high && low != high) links.Add((ladder, low, high));
        return _links = links.ToArray();
    }

    /// <summary>For somebody who hangs on a ladder: the end of it that is closer.</summary>
    private Vector3 OffLadder(Vector3 p)
    {
        foreach (var ladder in Ladders)
            if (IsOn(ladder, p)) return p.Y - ladder.Foot.Y > ladder.Off.Y - p.Y ? ladder.Off : ladder.Foot;
        return p;
    }

    /// <summary>Climbing takes about twice as long as walking.</summary>
    private float LadderCost((int X, int Z, int Floor) low, (int X, int Z, int Floor) high) => 2f + Spot(low).DistanceTo(Spot(high)) * 2f;

    /// <summary>Whether someone whose feet are here hangs on the ladder.</summary>
    internal static bool IsOn(Climb ladder, Vector3 feet)
    {
        float high = ladder.Top.Y - ladder.Foot.Y;
        if (ladder.Ramp || high < .1f || feet.Y < ladder.Foot.Y + .3f || feet.Y > ladder.Top.Y - .1f) return false;
        Vector3 at = ladder.Foot.Lerp(ladder.Top, (feet.Y - ladder.Foot.Y) / high);
        return new Vector2(feet.X - at.X, feet.Z - at.Z).LengthSquared() < .35f * .35f;
    }

    private Vector3 Spot((int X, int Z, int Floor) key) => Spot(key.X, key.Z, ColumnAt(key.X, key.Z).Heights[key.Floor]);

    /// <summary>The steps of a way that may use ladders, with each piece between two of them on its own.</summary>
    private Vector3[] Pieces(Way way, List<Vector3> nodes)
    {
        var steps = new List<Vector3>();
        var ends = Links().Select(l => (l.Ladder, Low: Spot(l.Low), High: Spot(l.High))).ToArray();
        int start = 0;
        for (int i = 0; i < nodes.Count; i++)
        {
            (Climb Ladder, bool Up)? climb = null;
            if (i + 1 < nodes.Count)
                foreach (var (ladder, low, high) in ends)
                    if (nodes[i] == low && nodes[i + 1] == high) climb = (ladder, true);
                    else if (nodes[i] == high && nodes[i + 1] == low) climb = (ladder, false);
            if (climb == null && i + 1 < nodes.Count) continue;
            steps.AddRange(Thin(Pull(nodes.GetRange(start, i + 1 - start), false, true)));
            start = i + 1;
            if (climb is { } found) (way.Climbs ??= new())[steps.Count] = found;
        }
        return steps.ToArray();
    }

    private void FindPatrol(Way way, Vector3 from, bool fish)
    {
        Trim();
        _climbs = false;
        way.Arrives = way.IsStraight = true;
        // The routes are EverQuest's own. Leave them alone unless they lead through something.
        if (Walk(from, way.Goal, 0f, fish, 4f, null)) return;
        way.IsStraight = false;
        float most = from.DistanceTo(way.Goal) * 5f + 30f;
        Vector3 goal = Under(way.Goal, fish);
        var nodes = Search(Under(from, fish), goal, fish, most * 1.2f, false, out bool arrives);
        way.Why = _why;
        // Some points of EverQuest's routes are inside a tree or a pillar. Close by is good enough.
        way.EndsEarly = !arrives && nodes.Count > 1 && nodes[^1].DistanceTo(goal) < 7f && MathF.Abs(nodes[^1].Y - goal.Y) < 3f;
        way.Arrives = arrives || way.EndsEarly;
        if (!way.Arrives) return;
        if (way.EndsEarly && nodes.Count == 2 && nodes[0].DistanceTo(nodes[1]) < 1f) nodes.Add(nodes[^1]);
        var corners = Pull(nodes, fish, false);
        float length = 0f;
        for (int i = 1; i < corners.Count; i++) length += corners[i].DistanceTo(corners[i - 1]);
        if (way.EndsEarly) corners.Add(goal);
        if (length > most || corners.Count < 3) { way.EndsEarly = false; return; }
        way.Corners = corners.Skip(1).SkipLast(1).Select(c => new System.Numerics.Vector3(c.X, c.Y, c.Z)).ToArray();
    }

    /// <summary>The solid ground under someone who jumps or floats a little.</summary>
    private Vector3 Under(Vector3 p, bool fish)
    {
        if (fish || IsWet(p)) return p;
        float floor = Floor(p.X, p.Z, p.Y, Step, Flat);
        for (float down = 1f; float.IsNaN(floor) && down <= 4f; down += 1f) floor = Floor(p.X, p.Z, p.Y - down, 1f, Flat);
        if (!float.IsNaN(floor)) return p with { Y = floor };
        // In the air over water.
        for (float down = .5f; down <= 8f; down += .5f) if (IsWet(p with { Y = p.Y - down })) return p with { Y = p.Y - down };
        return p;
    }

    /// <summary>Forgets the ground once nobody has asked for a while. The next one who asks waits a little longer.</summary>
    private async Task RestAsync()
    {
        while (true)
        {
            await Task.Delay(RestMs / 2).ConfigureAwait(false);
            lock (_line)
            {
                if (_waiting > 0 || System.Environment.TickCount64 - _asked < RestMs) continue;
                _rests = false;
            }
            break;
        }
        lock (_work)
        {
            ForgetSpots();
            _areas.Clear();
            _areas.TrimExcess();
            _firstAreas.Clear();
            _firstAreas.TrimExcess();
            _columns.TrimExcess();
            _tiles.TrimExcess();
            _patches.TrimExcess();
            _index.Clear();
            _index.TrimExcess();
            _nodes.Clear();
            _nodes.TrimExcess();
            _open.Clear();
            _open.TrimExcess();
            _found.Clear();
            _found.TrimExcess();
            (_marks, _mark) = (null, 0);
        }
    }

    private void Trim()
    {
        if (_known > MostColumns) ForgetSpots();
    }

    private void ForgetSpots()
    {
        // The areas are small and stay. The spots can be worked out again.
        _columns.Clear();
        _tiles.Clear();
        _known = _sorted = 0;
        _lastTile = _lastColumns = (int.MinValue, 0);
        _patches.Clear();
    }

    /// <summary>Leaves out steps that are not needed.</summary>
    private Vector3[] Thin(List<Vector3> steps)
    {
        var thin = new List<Vector3>(steps.Count / 2 + 2);
        for (int i = 0; i < steps.Count; i++)
        {
            bool needed = i == 0 || i == steps.Count - 1 || thin[^1] != steps[i - 1]
                // Both ends of a jump stay, and so do corners.
                || MathF.Abs(steps[i].Y - steps[i - 1].Y) > .5f || MathF.Abs(steps[i + 1].Y - steps[i].Y) > .5f
                || Hits(steps[i - 1] + Vector3.Up * Chest, steps[i + 1] + Vector3.Up * Chest);
            if (needed) thin.Add(steps[i]);
        }
        return thin.ToArray();
    }

    // ------------------------------------------------------------------------------------------------ the ground

    private static int At(float p, float size) => (int)MathF.Floor(p / size);

    private ReadOnlySpan<int> Triangles(int x, int z)
    {
        int px = PatchOf(x), pz = PatchOf(z);
        if (_lastTile != (px, pz))
        {
            if (!_tiles.TryGetValue((px, pz), out _tile))
            {
                _tile = Sort(px, pz);
                if ((_sorted += _tile.All.Length + _tile.From.Length) > MostSorted) { _tiles.Clear(); _sorted = 0; }
                _tiles[(px, pz)] = _tile;
            }
            _lastTile = (px, pz);
        }
        int k = (z - pz * Patch) * Patch + x - px * Patch;
        return _tile.All.AsSpan(_tile.From[k], _tile.From[k + 1] - _tile.From[k]);
    }

    private readonly List<(int Spot, int Triangle)> _found = new();

    private (int[] From, int[] All) Sort(int px, int pz)
    {
        const float edge = .02f;
        float left = px * Patch * Cell, front = pz * Patch * Cell, size = Patch * Cell;
        var found = _found;
        found.Clear();
        var marks = _marks ??= new int[_faces.Length / 3];
        _mark++;
        for (int bz = At(front - edge, Block); bz <= At(front + size + edge, Block); bz++)
            for (int bx = At(left - edge, Block); bx <= At(left + size + edge, Block); bx++)
            {
                if (!_blocks.TryGetValue((bx, bz), out var some)) continue;
                foreach (int i in some)
                {
                    if (marks[i / 3] == _mark) continue;
                    marks[i / 3] = _mark;
                    Vector3 a = _faces[i], b = _faces[i + 1], c = _faces[i + 2];
                    int x0 = Math.Max(0, At(MathF.Min(a.X, MathF.Min(b.X, c.X)) - edge - left, Cell)), x1 = Math.Min(Patch - 1, At(MathF.Max(a.X, MathF.Max(b.X, c.X)) + edge - left, Cell));
                    int z0 = Math.Max(0, At(MathF.Min(a.Z, MathF.Min(b.Z, c.Z)) - edge - front, Cell)), z1 = Math.Min(Patch - 1, At(MathF.Max(a.Z, MathF.Max(b.Z, c.Z)) + edge - front, Cell));
                    for (int z = z0; z <= z1; z++)
                        for (int x = x0; x <= x1; x++)
                        {
                            float mx = left + (x + .5f) * Cell, mz = front + (z + .5f) * Cell;
                            if (Apart(a, b, c, mx, mz) || Apart(b, c, a, mx, mz) || Apart(c, a, b, mx, mz)) continue;
                            found.Add((z * Patch + x, i));
                        }
                }
            }
        var from = new int[Patch * Patch + 1];
        foreach (var (spot, _) in found) from[spot + 1]++;
        for (int k = 0; k < Patch * Patch; k++) from[k + 1] += from[k];
        var all = new int[found.Count];
        var next = (int[])from.Clone();
        foreach (var (spot, triangle) in found) all[next[spot]++] = triangle;
        return (from, all);

        // Whether the square around a spot lies completely on the far side of the line through a and b, seen from c.
        static bool Apart(Vector3 a, Vector3 b, Vector3 c, float mx, float mz)
        {
            float nx = b.Z - a.Z, nz = a.X - b.X;
            float inside = nx * (c.X - a.X) + nz * (c.Z - a.Z), at = nx * (mx - a.X) + nz * (mz - a.Z);
            float half = (MathF.Abs(nx) + MathF.Abs(nz)) * (Cell * .5f + edge);
            // Seen from above a wall is only a line.
            if (MathF.Abs(inside) < 1e-6f) return MathF.Abs(at) > half;
            return inside > 0f ? at < -half : at > half;
        }
    }

    /// <summary>The height of a triangle over a spot, and how level it is, from 0 for a wall to 1.</summary>
    private bool Over(int i, float x, float z, out float y, out float level)
    {
        Vector3 a = _faces[i], b = _faces[i + 1], c = _faces[i + 2];
        y = level = 0f;
        float denom = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z);
        if (MathF.Abs(denom) < 1e-9f) return false;
        float w1 = ((b.Z - c.Z) * (x - c.X) + (c.X - b.X) * (z - c.Z)) / denom;
        float w2 = ((c.Z - a.Z) * (x - c.X) + (a.X - c.X) * (z - c.Z)) / denom;
        float w3 = 1f - w1 - w2;
        if (w1 < -.001f || w2 < -.001f || w3 < -.001f) return false;
        y = w1 * a.Y + w2 * b.Y + w3 * c.Y;
        Vector3 normal = (b - a).Cross(c - a);
        level = normal.Y * normal.Y / MathF.Max(normal.LengthSquared(), 1e-12f);
        return true;
    }

    private float Floor(float x, float z, float hint, float reach, float level)
    {
        float best = float.NaN, off = reach;
        foreach (int i in Triangles(At(x, Cell), At(z, Cell)))
            if (Over(i, x, z, out float y, out float flat) && flat >= level && MathF.Abs(y - hint) <= off) (best, off) = (y, MathF.Abs(y - hint));
        return best;
    }

    /// <summary>Whether anything solid is between two points close to each other.</summary>
    private bool Hits(Vector3 from, Vector3 to)
    {
        int x0 = At(MathF.Min(from.X, to.X), Cell), x1 = At(MathF.Max(from.X, to.X), Cell), z0 = At(MathF.Min(from.Z, to.Z), Cell), z1 = At(MathF.Max(from.Z, to.Z), Cell);
        float low = MathF.Min(from.Y, to.Y), high = MathF.Max(from.Y, to.Y);
        Vector3 way = to - from;
        for (int tz = z0; tz <= z1; tz++)
            for (int tx = x0; tx <= x1; tx++)
                foreach (int i in Triangles(tx, tz))
                {
                    Vector3 a = _faces[i], b = _faces[i + 1], c = _faces[i + 2];
                    if (a.Y < low && b.Y < low && c.Y < low || a.Y > high && b.Y > high && c.Y > high) continue;
                    Vector3 ab = b - a, ac = c - a, p = way.Cross(ac);
                    float det = ab.Dot(p);
                    if (MathF.Abs(det) < 1e-9f) continue;
                    Vector3 s = from - a;
                    float u = s.Dot(p) / det;
                    if (u < 0f || u > 1f) continue;
                    Vector3 q = s.Cross(ab);
                    float v = way.Dot(q) / det, t = ac.Dot(q) / det;
                    if (v >= 0f && u + v <= 1f && t >= 0f && t <= 1f) return true;
                }
        return false;
    }

    private bool IsWet(Vector3 feet) => _regions() is { } r && r.Carries(feet + Vector3.Up * Wade);

    /// <summary>For checks: whether a step leads through something solid at chest height.</summary>
    internal bool IsThroughWall(Vector3 from, Vector3 to)
    {
        // Someone who falls first steps over the edge.
        if (from.Y - to.Y > MathF.Max(.5f, new Vector2(to.X - from.X, to.Z - from.Z).Length() * 2f)) to.Y = from.Y;
        lock (_work) return Hits(from + Vector3.Up * Chest, to + Vector3.Up * Chest);
    }

    /// <summary>For checks: the floors around a place as the path finder sees them, in centimeters above it, with the ways out of each spot. Spots one can walk to from the start have a star.</summary>
    internal string Map(Vector3 at, Vector3 start, int size)
    {
        lock (_work)
        {
            int cx = At(at.X, Cell), cz = At(at.Z, Cell);
            var seen = new HashSet<(int, int, int)>();
            var line = new Queue<(int X, int Z, int Floor)>();
            if (Anchor(start, false) is { } first) { seen.Add(first); line.Enqueue(first); }
            while (line.TryDequeue(out var spot))
                for (int d = 0; d < 8; d += 2)
                    if (Edge(spot.X, spot.Z, ColumnAt(spot.X, spot.Z), spot.Floor, d) is var edge && edge < Drop)
                    {
                        var next = (X: spot.X + Around[d].X, Z: spot.Z + Around[d].Z, Floor: edge & Index);
                        if (Math.Abs(next.X - cx) <= size && Math.Abs(next.Z - cz) <= size && seen.Add(next)) line.Enqueue(next);
                    }
            var text = new System.Text.StringBuilder($"x from {(cx - size + .5f) * Cell:0.0} in steps of {Cell}, start on {Anchor(start, false)}, goal on {Anchor(at, false)}");
            for (int z = cz - size; z <= cz + size; z++)
            {
                text.Append($"\nLIFT      z {(z + .5f) * Cell,6:0.0}");
                for (int x = cx - size; x <= cx + size; x++)
                {
                    var column = ColumnAt(x, z);
                    int best = -1;
                    for (int i = 0; i < column.Heights.Length; i++)
                        if (MathF.Abs(column.Heights[i] - at.Y) < 3f && (best < 0 || MathF.Abs(column.Heights[i] - at.Y) < MathF.Abs(column.Heights[best] - at.Y))) best = i;
                    if (best < 0) { text.Append("       ."); continue; }
                    int ways = 0;
                    for (int d = 0; d < 4; d++) if (Edge(x, z, column, best, d * 2) < Drop) ways |= 1 << d;
                    text.Append($" {(seen.Contains((x, z, best)) ? "*" : " ") + ((column.Heights[best] - at.Y) * 100f).ToString("0"),5}{ways:x}");
                }
            }
            return text.ToString();
        }
    }

    private Column ColumnAt(int cx, int cz)
    {
        int px = PatchOf(cx), pz = PatchOf(cz);
        if (_lastColumns != (px, pz))
        {
            if (!_columns.TryGetValue((px, pz), out var square)) _columns[(px, pz)] = square = new Square();
            (_square, _lastColumns) = (square, (px, pz));
        }
        int spot = (cz - pz * Patch) * Patch + cx - px * Patch;
        if (_square.Spots[spot].Floors < 0)
        {
            _known++;
            Survey(_square, spot, cx, cz);
        }
        return new Column(_square, spot);
    }

    private readonly List<(float Y, bool Walk)> _surfaces = new();
    private readonly List<(float Y, byte Kind)> _floors = new();

    private void Survey(Square square, int spot, int cx, int cz)
    {
        float x = (cx + .5f) * Cell, z = (cz + .5f) * Cell;
        var all = _surfaces;
        all.Clear();
        foreach (int i in Triangles(At(x, Cell), At(z, Cell)))
            if (Over(i, x, z, out float y, out float flat)) all.Add((y, flat >= Flat));
        if (all.Count > 1) all.Sort(static (a, b) => a.Y.CompareTo(b.Y));
        var regions = _regions();
        var floors = _floors;
        floors.Clear();
        for (int i = 0; i < all.Count && floors.Count < Index; i++)
        {
            float y = all[i].Y, above = i + 1 < all.Count ? all[i + 1].Y : float.PositiveInfinity;
            // Needs room to stand. Of two layers of the same floor the upper one counts.
            if (above - y < Chest) continue;
            Vector3 feet = new(x, y, z);
            bool wet = regions?.Carries(feet + Vector3.Up * Wade) == true;
            byte kind = (byte)(!wet ? 0 : regions!.CarriesAndBurns(feet + Vector3.Up * Wade) ? 5 : 1);
            if (all[i].Walk) floors.Add((y, kind));
            if (!wet) continue;
            float top = y;
            while (top + .5f + Chest < above && top - y < 80f && regions!.Carries(new Vector3(x, top + .5f + Wade, z))) top += .5f;
            if (top - y > .9f && floors.Count < Index) floors.Add((top, (byte)(kind | 2)));
        }
        while (square.Floors + floors.Count > square.Heights.Length)
        {
            int size = square.Heights.Length * 2;
            Array.Resize(ref square.Heights, size);
            Array.Resize(ref square.Kinds, size);
            Array.Resize(ref square.Areas, size);
            Array.Resize(ref square.Edges, size * 8);
        }
        while (square.Surfaces + all.Count > square.Solid.Length) Array.Resize(ref square.Solid, square.Solid.Length * 2);
        square.Spots[spot] = (square.Floors, (short)floors.Count, (short)all.Count, square.Surfaces);
        foreach (var (y, kind) in floors)
        {
            (square.Heights[square.Floors], square.Kinds[square.Floors], square.Areas[square.Floors]) = (y, kind, -1);
            square.Edges.AsSpan(square.Floors++ * 8, 8).Fill(Unknown);
        }
        foreach (var (y, _) in all) square.Solid[square.Surfaces++] = y;
    }

    /// <summary>Whether anything solid is between two heights.</summary>
    private static bool Between(Column column, float low, float high)
    {
        foreach (float y in column.Solid) if (y > low && y < high) return true;
        return false;
    }

    private static Vector3 Spot(int cx, int cz, float y) => new((cx + .5f) * Cell, y, (cz + .5f) * Cell);

    /// <summary>Where a step in one of the eight directions leads: a floor of the next column, perhaps over something low or down a drop.</summary>
    private byte Edge(int cx, int cz, Column column, int floor, int way)
    {
        byte edge = column.Edges[floor * 8 + way];
        if (edge == Unknown) column.Edges[floor * 8 + way] = edge = FindEdge(cx, cz, column, floor, way);
        return edge;
    }

    private byte FindEdge(int cx, int cz, Column column, int floor, int way)
    {
        int nx = cx + Around[way].X, nz = cz + Around[way].Z;
        var next = ColumnAt(nx, nz);
        Vector3 from = Spot(cx, cz, column.Heights[floor]);
        bool wet = (column.Kinds[floor] & 1) != 0;
        int best = -1;
        float off = float.MaxValue;
        for (int i = 0; i < next.Heights.Length; i++)
        {
            float rise = MathF.Abs(next.Heights[i] - from.Y);
            if (rise < off && rise <= (wet && (next.Kinds[i] & 1) != 0 ? 5f : Step)) (best, off) = (i, rise);
        }
        if (best >= 0)
        {
            Vector3 to = Spot(nx, nz, next.Heights[best]);
            if (Hits(from + Vector3.Up * Chest, to + Vector3.Up * Chest)) return None;
            return (byte)(best | (Hits(from + Vector3.Up * Knee, to + Vector3.Up * Knee) ? Low : 0));
        }
        // Over an edge. Whatever is underneath first has to be something to land on.
        Vector3 over = Spot(nx, nz, from.Y);
        for (int i = next.Heights.Length - 1; i >= 0; i--)
        {
            float land = next.Heights[i];
            if (land > from.Y - Step) continue;
            if (from.Y - land > DeepestDrop || Between(next, land + .1f, from.Y + Chest)) return None;
            return Hits(from + Vector3.Up * Chest, over + Vector3.Up * Chest) || Hits(from + Vector3.Up * Knee, over + Vector3.Up * Knee) ? None : (byte)(i | Drop);
        }
        return None;
    }

    // ------------------------------------------------------------------------------------------------ areas

    private static int PatchOf(int cell) => cell >> 4;

    private int AreaOf(int cx, int cz, int floor)
    {
        if (_patches.Add((PatchOf(cx), PatchOf(cz)))) Divide(PatchOf(cx), PatchOf(cz));
        return ColumnAt(cx, cz).Areas[floor];
    }

    /// <summary>Finds the areas of one square of the coarse grid.</summary>
    private void Divide(int px, int pz)
    {
        // Always in the same order, so a second time gives every area its old number.
        bool again = _firstAreas.TryGetValue((px, pz), out int number);
        if (!again) _firstAreas[(px, pz)] = number = _areas.Count;
        var line = new Stack<(int X, int Z, int Floor)>();
        var exits = new HashSet<(short X, short Z, short Floor, byte How)>();
        for (int cz = pz * Patch; cz < (pz + 1) * Patch; cz++)
            for (int cx = px * Patch; cx < (px + 1) * Patch; cx++)
            {
                var start = ColumnAt(cx, cz);
                for (int f = 0; f < start.Heights.Length; f++)
                {
                    if (start.Areas[f] >= 0) continue;
                    int id = number++;
                    if (!again) _areas.Add(new Area { Kind = (byte)(start.Kinds[f] & 5) });
                    var area = _areas[id];
                    int count = 0;
                    start.Areas[f] = id;
                    line.Push((cx, cz, f));
                    Vector3 sum = Vector3.Zero;
                    while (line.TryPop(out var at))
                    {
                        var column = ColumnAt(at.X, at.Z);
                        sum += Spot(at.X, at.Z, column.Heights[at.Floor]);
                        count++;
                        void Go(int x, int z, int floor, byte how)
                        {
                            if (how == 0 && PatchOf(x) == px && PatchOf(z) == pz)
                            {
                                var next = ColumnAt(x, z);
                                if (next.Areas[floor] == id) return;
                                if (next.Areas[floor] < 0) { next.Areas[floor] = id; line.Push((x, z, floor)); return; }
                            }
                            if (!again) exits.Add(((short)x, (short)z, (short)floor, how));
                        }
                        // The diagonals add nothing: they need both sides free.
                        for (int d = 0; d < 8; d += 2)
                            if (Edge(at.X, at.Z, column, at.Floor, d) is var edge && edge != None) Go(at.X + Around[d].X, at.Z + Around[d].Z, edge & Index, (byte)(edge & (Low | Drop)));
                        if (Rises(column, at.Floor)) Go(at.X, at.Z, at.Floor + 1, 0);
                        if (Sinks(column, at.Floor)) Go(at.X, at.Z, at.Floor - 1, 0);
                    }
                    area.Middle = sum / count;
                    if (!again) area.Exits = exits.ToArray();
                    exits.Clear();
                }
            }
    }

    /// <summary>Whether a swimmer can go up to the surface, or down to the bed.</summary>
    private static bool Rises(Column column, int floor) => floor + 1 < column.Kinds.Length && (column.Kinds[floor + 1] & 2) != 0;
    private static bool Sinks(Column column, int floor) => floor > 0 && (column.Kinds[floor] & 2) != 0 && (column.Kinds[floor - 1] & 1) != 0
        && !Between(column, column.Heights[floor - 1] + .1f, column.Heights[floor]);

    private (int Area, byte How)[] NextTo(int id)
    {
        var area = _areas[id];
        if (area.Next != null) return area.Next;
        var next = new Dictionary<int, byte>();
        foreach (var (x, z, floor, how) in area.Exits!)
        {
            int other = AreaOf(x, z, floor);
            if (other != id && (!next.TryGetValue(other, out byte old) || how < old)) next[other] = how;
        }
        area.Exits = null;
        return area.Next = next.Select(n => (n.Key, n.Value)).ToArray();
    }

    /// <summary>The areas between two places and those beside them, or the areas on the way to the closest one it can reach.</summary>
    private HashSet<int> Plan(int first, int last, Vector3 goal, bool jumps, float most, out bool arrives)
    {
        var cost = new Dictionary<int, (float Cost, int From)> { [first] = (0f, -1) };
        var done = new HashSet<int>();
        var open = new PriorityQueue<int, float>();
        open.Enqueue(first, 0f);
        int nearest = first;
        float left = float.MaxValue, eager = jumps ? 1f : 1.3f;
        // Some routes cross half a zone in one leg.
        int limit = jumps ? ChaseAreas * PatienceForTest : (int)MathF.Min(MostAreas, 300f + _areas[first].Middle.DistanceTo(goal) * 8f);
        arrives = false;
        while (open.TryDequeue(out int id, out _))
        {
            if (!done.Add(id)) continue;
            if (id == last) { nearest = id; arrives = true; break; }
            if (GivesWay(jumps)) break;
            if (done.Count > limit) { _why = "too far around"; break; }
            var area = _areas[id];
            float togo = area.Middle.DistanceTo(goal), so = cost[id].Cost;
            if (togo < left) (left, nearest) = (togo, id);
            foreach (var (other, how) in NextTo(id))
            {
                if (done.Contains(other) || !jumps && (how & Drop) != 0) continue;
                var next = _areas[other];
                float far = area.Middle.DistanceTo(next.Middle);
                far = so + far * ((next.Kind & 4) != 0 ? 10f : (next.Kind & 1) != 0 ? 1.6f : 1f) + ((how & Low) != 0 ? 15f : (how & Drop) != 0 ? 4f + MathF.Abs(area.Middle.Y - next.Middle.Y) : 0f);
                float ahead = next.Middle.DistanceTo(goal);
                // The middles of the areas make a way look longer than it is.
                if (far * .85f + ahead > most + 15f || cost.TryGetValue(other, out var old) && old.Cost <= far) continue;
                cost[other] = (far, id);
                open.Enqueue(other, far + ahead * eager);
            }
            if (!_climbs) continue;
            foreach (var (_, low, high) in Links())
            {
                int below = AreaOf(low.X, low.Z, low.Floor), above = AreaOf(high.X, high.Z, high.Floor), other = id == below ? above : id == above ? below : id;
                if (other == id || done.Contains(other)) continue;
                float far = so + LadderCost(low, high) + area.Middle.DistanceTo(Spot(id == below ? low : high)) + _areas[other].Middle.DistanceTo(Spot(id == below ? high : low));
                if (cost.TryGetValue(other, out var old) && old.Cost <= far) continue;
                cost[other] = (far, id);
                open.Enqueue(other, far + _areas[other].Middle.DistanceTo(goal) * eager);
            }
        }
        var way = new HashSet<int>();
        for (int id = nearest; id >= 0; id = cost[id].From)
        {
            way.Add(id);
            foreach (var (other, _) in NextTo(id)) way.Add(other);
        }
        return way;
    }

    // ------------------------------------------------------------------------------------------------ straight lines

    /// <summary>Whether someone can walk or swim straight from one place to another.</summary>
    /// <param name="side">Half the width that has to be free.</param>
    /// <param name="gap">How many meters without ground do not matter.</param>
    private bool Walk(Vector3 from, Vector3 to, float side, bool fish, float gap, List<Vector3>? steps)
    {
        Vector3 flat = to - from;
        flat.Y = 0f;
        float across = flat.Length(), missing = 0f;
        int count = Math.Max(1, Mathf.CeilToInt(MathF.Max(across, IsWet(from) ? from.DistanceTo(to) * .5f : 0f) / Stride));
        Vector3 aside = across < .01f ? Vector3.Zero : new Vector3(-flat.Z, 0f, flat.X) / across * side, at = from;
        for (int i = 1; i <= count; i++)
        {
            Vector3 next = from + flat * (i / (float)count);
            float line = at.Y + (to.Y - at.Y) / (count - i + 1);
            bool swims = IsWet(next with { Y = line });
            if (fish)
            {
                if (!swims) return false;
                next.Y = line;
            }
            else
            {
                float reach = gap > 0f ? 1f : .7f;
                float floor = Floor(next.X, next.Z, at.Y, reach, Flat);
                if (float.IsNaN(floor) && gap > 0f)
                {
                    floor = Floor(next.X, next.Z, at.Y, reach, Steep);
                    if (float.IsNaN(floor)) floor = Floor(next.X, next.Z, line, 2.5f, Flat);
                }
                if (swims && (float.IsNaN(floor) || line > floor)) next.Y = line;
                else if (!float.IsNaN(floor))
                {
                    next.Y = floor;
                    // Deep water over the ground: swim as close under the line as it goes.
                    if (line > floor + 1f && IsWet(next)) for (float y = line; y > floor; y -= .3f) if (IsWet(next with { Y = y })) { next.Y = y; break; }
                }
                else
                {
                    if (gap <= 0f) return false;
                    missing += across / count;
                    if (missing > gap) return false;
                    next.Y = line;
                }
                if (!float.IsNaN(floor)) missing = 0f;
            }
            if (Hits(at + Vector3.Up * Chest, next + Vector3.Up * Chest) || Hits(at + Vector3.Up * Knee, next + Vector3.Up * Knee)) return false;
            if (side > 0f && (Hits(at + aside + Vector3.Up * Chest, next + aside + Vector3.Up * Chest) || Hits(at - aside + Vector3.Up * Chest, next - aside + Vector3.Up * Chest))) return false;
            steps?.Add(next);
            at = next;
        }
        return MathF.Abs(at.Y - to.Y) <= (gap > 0f ? 2.5f : 1.5f);
    }

    /// <summary>Turns the steps of the grid into straight pieces.</summary>
    /// <param name="dense">Every step on the way, or only the corners.</param>
    private List<Vector3> Pull(List<Vector3> nodes, bool fish, bool dense)
    {
        var way = new List<Vector3> { nodes[0] };
        var piece = new List<Vector3>();
        for (int i = 0; i < nodes.Count - 1;)
        {
            int next = i + 1;
            foreach (int far in (ReadOnlySpan<int>)[60, 30, 15, 8, 4, 2])
            {
                int to = Math.Min(nodes.Count - 1, i + far);
                if (to <= i + 1) continue;
                piece.Clear();
                if (!Walk(nodes[i], nodes[to], Shoulder, fish, 0f, piece) || MathF.Abs(piece[^1].Y - nodes[to].Y) > .6f) continue;
                next = to;
                break;
            }
            if (dense && next > i + 1) way.AddRange(piece);
            else way.Add(nodes[next]);
            i = next;
        }
        return way;
    }

    // ------------------------------------------------------------------------------------------------ searching

    private readonly Dictionary<(int X, int Z, int Floor), int> _index = new();
    private readonly List<(int X, int Z, int Floor, int From, float Cost, bool Done)> _nodes = new();
    private readonly PriorityQueue<int, float> _open = new();

    /// <summary>The spot of the grid from which one can reach a place.</summary>
    private (int X, int Z, int Floor)? Anchor(Vector3 p, bool fish) => Anchor(p, fish, true) ?? Anchor(p, fish, false);

    private (int X, int Z, int Floor)? Anchor(Vector3 p, bool fish, bool free)
    {
        int cx = At(p.X, Cell), cz = At(p.Z, Cell);
        (int, int, int)? best = null;
        float least = float.MaxValue;
        bool wet = IsWet(p);
        for (int dz = -2; dz <= 2; dz++)
            for (int dx = -2; dx <= 2; dx++)
            {
                var column = ColumnAt(cx + dx, cz + dz);
                for (int i = 0; i < column.Heights.Length; i++)
                {
                    bool swim = (column.Kinds[i] & 1) != 0;
                    if (fish && !swim) continue;
                    float rise = MathF.Abs(column.Heights[i] - p.Y);
                    if (rise > (wet && swim ? 40f : 1.5f)) continue;
                    Vector3 spot = Spot(cx + dx, cz + dz, column.Heights[i]);
                    float score = spot.DistanceSquaredTo(p with { Y = spot.Y }) + rise * rise;
                    if (score >= least || free && Hits(p + Vector3.Up * Chest, spot + Vector3.Up * Chest)) continue;
                    (least, best) = (score, (cx + dx, cz + dz, i));
                }
            }
        return best;
    }

    private string _why = "";


    /// <summary>The spots from one place to another, or as close to it as one gets.</summary>
    private List<Vector3> Search(Vector3 from, Vector3 to, bool fish, float most, bool jumps, out bool arrives)
    {
        arrives = false;
        _why = "no ground at the start";
        if (Anchor(from, fish) is not { } first) return [];
        _why = "no ground at the goal";
        if (Anchor(to, fish) is not { } last) return [];
        _why = "sealed off";
        HashSet<int>? areas = null;
        if (!fish) areas = Plan(AreaOf(first.X, first.Z, first.Floor), AreaOf(last.X, last.Z, last.Floor), Spot(last.X, last.Z, ColumnAt(last.X, last.Z).Heights[last.Floor]), jumps, most, out _);
        int limit = (fish ? FishLimit : SearchLimit) * PatienceForTest;
        _index.Clear();
        _nodes.Clear();
        _open.Clear();
        Vector3 goal = Spot(last.X, last.Z, ColumnAt(last.X, last.Z).Heights[last.Floor]);
        float Ahead(int x, int z, float y)
        {
            int dx = Math.Abs(x - last.X), dz = Math.Abs(z - last.Z);
            return (Math.Max(dx, dz) + .4142f * Math.Min(dx, dz)) * Cell * 1.1f + MathF.Abs(y - goal.Y) * .5f;
        }
        void Reach((int X, int Z, int Floor) key, float y, int via, float cost)
        {
            if (areas != null && !areas.Contains(AreaOf(key.X, key.Z, key.Floor))) return;
            float ahead = Ahead(key.X, key.Z, y);
            if (cost + ahead > most) return;
            if (_index.TryGetValue(key, out int old))
            {
                if (_nodes[old].Done || _nodes[old].Cost <= cost) return;
                _nodes[old] = (key.X, key.Z, key.Floor, via, cost, false);
            }
            else
            {
                _index[key] = old = _nodes.Count;
                _nodes.Add((key.X, key.Z, key.Floor, via, cost, false));
            }
            _open.Enqueue(old, cost + ahead);
        }

        Reach(first, ColumnAt(first.X, first.Z).Heights[first.Floor], -1, 0f);
        int nearest = 0, done = 0;
        float left = float.MaxValue;
        while (_open.TryDequeue(out int n, out _))
        {
            var node = _nodes[n];
            if (node.Done) continue;
            _nodes[n] = node with { Done = true };
            if ((node.X, node.Z, node.Floor) == last) { nearest = n; arrives = true; _why = ""; break; }
            if (GivesWay(jumps)) break;
            if (++done > limit) { _why = "too far around"; break; }
            var column = ColumnAt(node.X, node.Z);
            float y = column.Heights[node.Floor], togo = Spot(node.X, node.Z, y).DistanceTo(goal);
            if (togo < left) (left, nearest) = (togo, n);
            int walls = 0;
            for (int d = 0; d < 8; d += 2) if (Edge(node.X, node.Z, column, node.Floor, d) is None or >= Drop) walls++;
            // Rather through the middle of a room than along its walls and edges.
            float narrow = walls > 0 ? .5f : 0f;
            for (int d = 0; d < 8; d++)
            {
                byte edge = Edge(node.X, node.Z, column, node.Floor, d);
                if (edge == None) continue;
                // Not across a corner that sticks out.
                if ((d & 1) != 0 && (Edge(node.X, node.Z, column, node.Floor, d - 1) == None || Edge(node.X, node.Z, column, node.Floor, (d + 1) & 7) == None)) continue;
                int nx = node.X + Around[d].X, nz = node.Z + Around[d].Z, f = edge & Index;
                var next = ColumnAt(nx, nz);
                byte kind = next.Kinds[f];
                if (fish && (kind & 1) == 0 || !jumps && (edge & Drop) != 0) continue;
                float to2 = next.Heights[f], rise = MathF.Abs(to2 - y), along = ((d & 1) != 0 ? 1.4142f : 1f) * Cell;
                float cost = along * ((kind & 4) != 0 && !fish ? 10f : (kind & 1) != 0 && !fish ? 1.6f : 1f) + narrow * along + rise * .5f;
                if ((edge & Low) != 0) cost += 15f;
                if ((edge & Drop) != 0) cost += 4f + rise;
                else if (rise > .75f && (kind & 1) == 0) cost += 3f;
                Reach((nx, nz, f), to2, n, node.Cost + cost);
            }
            if (_climbs)
                foreach (var (_, low, high) in Links())
                {
                    var key = (node.X, node.Z, node.Floor);
                    if (key == low) Reach(high, Spot(high).Y, n, node.Cost + LadderCost(low, high));
                    else if (key == high) Reach(low, Spot(low).Y, n, node.Cost + LadderCost(low, high));
                }
            // Up and down in deep water.
            if (Rises(column, node.Floor)) Reach((node.X, node.Z, node.Floor + 1), column.Heights[node.Floor + 1], n, node.Cost + column.Heights[node.Floor + 1] - y);
            if (Sinks(column, node.Floor)) Reach((node.X, node.Z, node.Floor - 1), column.Heights[node.Floor - 1], n, node.Cost + y - column.Heights[node.Floor - 1]);
        }

        var way = new List<Vector3>();
        if (arrives) way.Add(to);
        for (int n = nearest; n >= 0; n = _nodes[n].From) way.Add(Spot(_nodes[n].X, _nodes[n].Z, ColumnAt(_nodes[n].X, _nodes[n].Z).Heights[_nodes[n].Floor]));
        way.Add(from);
        way.Reverse();
        return way;
    }
}
