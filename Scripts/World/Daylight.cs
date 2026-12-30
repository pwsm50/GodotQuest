using Godot;

namespace CampCheck.World;

/// <summary>
/// How much daylight reaches a spot of the zone on screen: 1 under the open sky, 0 deep in a tunnel or a closed house, and
/// between them near an opening. A canopy with open sides stays near 1, and tree crowns do not count. Light, storms and
/// sounds all go by it. Shaders ask daylight.gdshaderinc for the same. docs/reference/daylight.md
/// </summary>
internal sealed partial class Daylight : Node3D
{
    // The grid is trusted this far from its middle, and what is farther goes by the map of roofs.
    internal const float Sure = 60f, Ends = 76f, SureHigh = 18f, EndsHigh = 26f;
    private const float Step = 16f, StepHigh = 8f;
    private static readonly Vector3 Half = new(DaylightGrid.Wide / 2f, DaylightGrid.High / 2f, DaylightGrid.Wide / 2f);
    private static Daylight? _shown;

    private sealed record Roofs(float[] Tops, int Wide, int Deep, Rect2 Ground, ImageTexture Picture)
    {
        internal List<ArrayMesh> Ceilings = [];
    }

    private readonly ZoneWalls _walls;
    private readonly Func<bool> _aside;
    private Task<(DaylightGrid Grid, Godot.Collections.Array<Image> Slices)>? _next;
    private Task<Roofs?>? _roofing;
    private DaylightGrid? _grid;
    private ImageTexture3D? _picture;
    private Roofs? _roofs;
    private float _ready;

    /// <summary>The one of the zone on screen. Null in zones that lie indoors as a whole, on a server and before a zone is there.</summary>
    internal static Daylight? Now => _shown;
    internal bool Ready => _ready >= 1f;
    internal ImageTexture3D? PictureForTest => _picture;
    internal DaylightGrid? GridForTest => _grid;
    /// <summary>How many grids there have been.</summary>
    internal int Moves { get; private set; }

    /// <param name="aside">Whether another zone is on screen.</param>
    internal Daylight(ZoneWalls walls, Func<bool> aside) => (Name, _walls, _aside) = ("Daylight", walls, aside);

    /// <summary>How much daylight there is at a place of the zone on screen, from 0 to 1. Cheap enough for every frame.</summary>
    internal static float At(Vector3 place) => _shown?.Of(place) ?? 1f;

    internal float Of(Vector3 place)
    {
        if (_ready <= 0f) return 1f;
        float near = 0f, light = 0f;
        if (_grid != null)
        {
            var off = (place - _grid.From - Half).Abs();
            near = (1f - Mathf.SmoothStep(Sure, Ends, Mathf.Max(off.X, off.Z))) * (1f - Mathf.SmoothStep(SureHigh, EndsHigh, off.Y));
            if (near > 0f) light = near * _grid.At(place).Light;
        }
        if (near < 1f) light += (1f - near) * Far(place);
        return Mathf.Lerp(1f, light, _ready);
    }

    private float Far(Vector3 place) => _roofs == null ? 1f : Far(_roofs, place);

    private static readonly (float X, float Z, float Weight)[] Around = [(0f, 0f, 4f), (6f, 0f, 1f), (-6f, 0f, 1f), (0f, 6f, 1f), (0f, -6f, 1f)];

    private static float Far(Roofs roofs, Vector3 place)
    {
        // The place itself counts as much as what lies around it. Nothing at all is open sky, but not beside a tunnel.
        float open = 0f, known = 0f;
        foreach (var (x, z, weight) in Around)
            if (Top(roofs, place.X + x, place.Z + z) is var top && top > -1e8f) (open, known) = (open + (top < place.Y + .2f ? weight : 0f), known + weight);
        return known > 0f ? Mathf.SmoothStep(.05f, .5f, open / known) : 1f;
    }

    private static float Top(Roofs roofs, float x, float z)
    {
        int cx = (int)((x - roofs.Ground.Position.X) / roofs.Ground.Size.X * roofs.Wide), cz = (int)((z - roofs.Ground.Position.Y) / roofs.Ground.Size.Y * roofs.Deep);
        return cx < 0 || cz < 0 || cx >= roofs.Wide || cz >= roofs.Deep ? -1e9f : roofs.Tops[cz * roofs.Wide + cx];
    }

    public override void _Process(double delta)
    {
        if (_aside()) { Hide(); return; }
        _roofing ??= EngineWork.Run(() => Roof(_walls));
        if (_roofs == null && _roofing.IsCompletedSuccessfully && _roofing.Result is { } roofs)
        {
            _roofs = roofs;
            if (!ZoneSky.InsideOffForTest) foreach (var mesh in roofs.Ceilings)
                AddChild(new MeshInstance3D { Name = "Ceiling", Mesh = mesh, MaterialOverride = new StandardMaterial3D { CullMode = BaseMaterial3D.CullModeEnum.Disabled }, Layers = LightShadows.ZoneLayer, CastShadow = GeometryInstance3D.ShadowCastingSetting.ShadowsOnly });
            if (_shown == this) Tell();
        }
        if (GetViewport()?.GetCamera3D() is { } camera) Follow(camera.GlobalPosition);
        if (_grid == null || _roofs == null) return;
        bool grows = _ready < 1f;
        // Nobody should see it switch on.
        _ready = Mathf.MoveToward(_ready, 1f, (float)delta / .4f);
        if (_shown != this) { _shown = this; Tell(); }
        else if (grows) RenderingServer.GlobalShaderParameterSet("day_ready", _ready);
    }

    private void Follow(Vector3 eye)
    {
        if (_next is { IsCompleted: true } done)
        {
            _next = null;
            if (!done.IsCompletedSuccessfully)
            {
                if (!EngineWork.Closing.IsCancellationRequested) GD.PushWarning("EverQuest: daylight failed: " + done.Exception?.InnerException?.Message);
                SetProcess(false);
                Hide();
                return;
            }
            (_grid, var slices) = done.Result;
            // Always the same picture with something else in it, see Tell.
            if (_picture == null) (_picture = new ImageTexture3D()).Create(Image.Format.Rg8, DaylightGrid.Wide, DaylightGrid.Wide, DaylightGrid.High, false, slices);
            else _picture.Update(slices);
            Moves++;
            if (_shown == this) Tell();
        }
        if (_next != null) return;
        if (_grid != null)
        {
            var off = (eye - _grid.From - Half).Abs();
            if (Mathf.Max(off.X, off.Z) < Step * .8f && off.Y < StepHigh * .8f) return;
        }
        var from = new Vector3(Mathf.Round(eye.X / Step) * Step, Mathf.Round(eye.Y / StepHigh) * StepHigh, Mathf.Round(eye.Z / Step) * Step) - Half;
        var walls = _walls;
        _next = _grid == null ? EngineWork.Run(Make) : EngineWork.RunQuietly(Make);

        (DaylightGrid, Godot.Collections.Array<Image>) Make()
        {
            var grid = new DaylightGrid(walls, from);
            EngineWork.StopIfClosing();
            return (grid, grid.Slices());
        }
    }

    private static Texture? _pictureShown, _roofsShown;

    private void Tell()
    {
        if (_grid == null || _roofs == null) return;
        // Setting a picture makes Godot look again at every piece in the zone whose shader reads it, seen or not, which is all water.
        if (_pictureShown != _picture) RenderingServer.GlobalShaderParameterSet("day_tex", _pictureShown = _picture!);
        RenderingServer.GlobalShaderParameterSet("day_from", _grid.From);
        if (_roofsShown != _roofs.Picture) RenderingServer.GlobalShaderParameterSet("day_roofs", _roofsShown = _roofs.Picture);
        RenderingServer.GlobalShaderParameterSet("day_field", new Vector4(_roofs.Ground.Position.X, _roofs.Ground.Position.Y, _roofs.Ground.Size.X, _roofs.Ground.Size.Y));
        RenderingServer.GlobalShaderParameterSet("day_ready", _ready);
    }

    private void Hide()
    {
        if (_shown != this) return;
        _shown = null;
        RenderingServer.GlobalShaderParameterSet("day_ready", 0f);
    }

    public override void _ExitTree() => Hide();

    /// <summary>The highest surface over each spot of the whole zone, leaves left out.</summary>
    private static Roofs? Roof(ZoneWalls walls)
    {
        var ground = walls.Ground;
        if (ground.Size.X <= 0f || ground.Size.Y <= 0f) return null;
        float cell = Mathf.Max(1f, Mathf.Max(ground.Size.X, ground.Size.Y) / 1024f);
        int wide = Math.Max(1, Mathf.CeilToInt(ground.Size.X / cell)), deep = Math.Max(1, Mathf.CeilToInt(ground.Size.Y / cell));
        // A cell of a large zone is 8 m wide. One height from its middle would lie far above the lower half of a slope, and that half
        // would be dark. So the surfaces are measured in finer steps, and a cell has the lowest of them.
        int fine = Math.Max(2, Mathf.CeilToInt(cell / 1.25f)), across = wide * fine, along = deep * fine;
        var steps = new float[across * along];
        Array.Fill(steps, -1e9f);
        walls.Over(ground, (a, b, c) =>
        {
            Vector2 Spot(Vector3 p) => new((p.X - ground.Position.X) / ground.Size.X * across, (p.Z - ground.Position.Y) / ground.Size.Y * along);
            Vector2 p = Spot(a), q = Spot(b), r = Spot(c);
            float area = (q - p).Cross(r - p);
            if (MathF.Abs(area) < 1e-6f) return;
            float dx = ((b.Y - a.Y) * (r.Y - p.Y) - (c.Y - a.Y) * (q.Y - p.Y)) / area, dz = ((c.Y - a.Y) * (q.X - p.X) - (b.Y - a.Y) * (r.X - p.X)) / area;
            float falls = .5f * (MathF.Abs(dx) + MathF.Abs(dz)), lowest = Math.Min(a.Y, Math.Min(b.Y, c.Y));
            for (int z = Math.Max(0, (int)Math.Min(p.Y, Math.Min(q.Y, r.Y))); z <= Math.Min(along - 1, (int)Math.Max(p.Y, Math.Max(q.Y, r.Y))); z++)
                for (int x = Math.Max(0, (int)Math.Min(p.X, Math.Min(q.X, r.X))); x <= Math.Min(across - 1, (int)Math.Max(p.X, Math.Max(q.X, r.X))); x++)
                {
                    var at = new Vector2(x + .5f, z + .5f);
                    float u = (q - at).Cross(r - at) / area, v = (r - at).Cross(p - at) / area, w = 1f - u - v;
                    if (u < 0f || v < 0f || w < 0f) continue;
                    ref float top = ref steps[z * across + x];
                    top = Math.Max(top, Math.Max(lowest, u * a.Y + v * b.Y + w * c.Y - falls));
                }
        });
        var tops = new float[wide * deep];
        Array.Fill(tops, -1e9f);
        for (int z = 0; z < along; z++)
            for (int x = 0; x < across; x++)
                if (steps[z * across + x] is var step && step > -1e8f)
                {
                    ref float top = ref tops[z / fine * wide + x / fine];
                    top = top < -1e8f ? step : Math.Min(top, step);
                }
        var bytes = System.Runtime.InteropServices.MemoryMarshal.AsBytes(tops.AsSpan()).ToArray();
        var roofs = new Roofs(tops, wide, deep, ground, EngineWork.Texture(Image.CreateFromData(wide, deep, false, Image.Format.Rf, bytes)));
        Ceil(walls, roofs);
        return roofs;
    }

    /// <summary>Of the ground with nothing above it, how many spots the map of roofs takes for covered, and how many there are. A check asks.</summary>
    internal (int Dark, int All) StainsForTest()
    {
        if (_roofs == null) return default;
        int dark = 0, all = 0, turn = 0;
        _walls.Over(_roofs.Ground, (a, b, c) =>
        {
            var way = (b - a).Cross(c - a);
            if (way.Y <= .3f * way.Length() || way.Length() < .5f || turn++ % 11 != 0) return;
            var at = a * .2f + b * .3f + c * .5f;
            bool covered = false;
            _walls.Over(new Rect2(at.X, at.Z, 0f, 0f), (p, q, r) =>
            {
                if (covered || Math.Max(p.Y, Math.Max(q.Y, r.Y)) < at.Y + .1f) return;
                Vector2 o = new(at.X, at.Z), u = new Vector2(p.X, p.Z) - o, v = new Vector2(q.X, q.Z) - o, w = new Vector2(r.X, r.Z) - o;
                float area = (v - u).Cross(w - u), x = v.Cross(w) / area, y = w.Cross(u) / area;
                covered = MathF.Abs(area) > 1e-6f && x >= 0f && y >= 0f && x + y <= 1f && x * p.Y + y * q.Y + (1f - x - y) * r.Y > at.Y + .1f;
            });
            if (covered) return;
            all++;
            if (Far(_roofs, at + way.Normalized() * .8f) < .9f) dark++;
        });
        return (dark, all);
    }

    /// <summary>Whether a surface that faces up lies right at a spot of a ceiling, up to 1.5 m above or below.</summary>
    private static bool Floored(ZoneWalls walls, Vector3 at)
    {
        bool found = false;
        walls.Over(new Rect2(at.X, at.Z, 0f, 0f), (a, b, c) =>
        {
            if (found || Math.Max(a.Y, Math.Max(b.Y, c.Y)) < at.Y - 1.5f || Math.Min(a.Y, Math.Min(b.Y, c.Y)) > at.Y + 1.5f) return;
            var way = (b - a).Cross(c - a);
            if (way.Y <= 1e-6f) return;
            float Side(Vector3 p, Vector3 q) => (q.Z - p.Z) * (at.X - p.X) - (q.X - p.X) * (at.Z - p.Z);
            if (Side(a, b) < 0f || Side(b, c) < 0f || Side(c, a) < 0f) return;
            found = Math.Abs(a.Y - (way.X * (at.X - a.X) + way.Z * (at.Z - a.Z)) / way.Y - at.Y) < 1.5f;
        });
        return found;
    }

    /// <summary>
    /// Many tunnels and caves have only an inner side, and light passes through the back of a surface. So their ceilings and
    /// walls throw a shadow to both sides. Cliffs at the border of a zone, which also have only one, are left as they are.
    /// </summary>
    private static void Ceil(ZoneWalls walls, Roofs roofs)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        const float Tile = 128f;
        var tiles = new Dictionary<(int, int), HashSet<(Vector3, Vector3, Vector3)>>();
        walls.Over(roofs.Ground, (a, b, c) =>
        {
            var way = (b - a).Cross(c - a);
            float size = way.Length();
            if (size < 1e-6f || way.Y > .5f * size) return;
            var middle = (a + b + c) / 3f;
            if (way.Y > -.25f * size && middle + way / size is var before && Top(roofs, before.X, before.Z) < before.Y + 1f) return;
            var key = (Mathf.FloorToInt(middle.X / Tile), Mathf.FloorToInt(middle.Z / Tile));
            if (!tiles.TryGetValue(key, out var tile)) tiles[key] = tile = [];
            tile.Add((a, b, c));
            // One with nothing above it once more, a little higher: close below a surface its own shadow is still missing. The
            // underside of a floor or of the ground has that floor there, and would throw stains on it.
            if (way.Y > -.25f * size || Floored(walls, middle)) return;
            var up = way / size * -.5f;
            tile.Add((a + up, b + up, c + up));
        });
        foreach (var tile in tiles.Values)
        {
            EngineWork.StopIfClosing();
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = tile.SelectMany(t => new[] { t.Item1, t.Item2, t.Item3 }).ToArray();
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            roofs.Ceilings.Add(mesh);
        }
        GD.Print($"EverQuest: {tiles.Values.Sum(t => t.Count):N0} faces of ceilings throw shadows, {clock.ElapsedMilliseconds} ms");
    }
}
