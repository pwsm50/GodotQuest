using Godot;

namespace CampCheck.World;

/// <summary>
/// How much daylight reaches a spot of the zone on screen: 1 under the open sky, 0 deep in a tunnel or a closed house, and
/// between them near an opening. A canopy with open sides stays near 1, and tree crowns do not count. Light, storms and
/// sounds all go by it. Shaders ask daylight.gdshaderinc for the same. docs/reference/daylight.md
/// </summary>
internal sealed partial class Daylight : Node
{
    // The grid is trusted this far from its middle, and what is farther goes by the map of roofs.
    internal const float Sure = 60f, Ends = 76f, SureHigh = 18f, EndsHigh = 26f;
    private const float Step = 16f, StepHigh = 8f;
    private static readonly Vector3 Half = new(DaylightGrid.Wide / 2f, DaylightGrid.High / 2f, DaylightGrid.Wide / 2f);
    private static Daylight? _shown;

    private sealed record Roofs(float[] Tops, int Wide, int Deep, Rect2 Ground, ImageTexture Picture);

    private readonly ZoneWalls _walls;
    private readonly Func<bool> _aside;
    private readonly List<ImageTexture3D> _old = new();
    private Task<(DaylightGrid Grid, ImageTexture3D Picture)>? _next;
    private Task<Roofs?>? _roofing;
    private DaylightGrid? _grid;
    private ImageTexture3D? _picture;
    private Roofs? _roofs;
    private float _ready;

    /// <summary>The one of the zone on screen. Null in zones that lie indoors as a whole, on a server and before a zone is there.</summary>
    internal static Daylight? Now => _shown;
    internal bool Ready => _ready >= 1f;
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

    private float Far(Vector3 place)
    {
        if (_roofs == null) return 1f;
        float open = 0f;
        foreach (var (x, z) in new[] { (0f, 0f), (6f, 0f), (-6f, 0f), (0f, 6f), (0f, -6f) }) if (Top(place.X + x, place.Z + z) < place.Y + 1f) open += .2f;
        return Mathf.SmoothStep(.05f, .5f, open);
    }

    private float Top(float x, float z)
    {
        int cx = (int)((x - _roofs!.Ground.Position.X) / _roofs.Ground.Size.X * _roofs.Wide), cz = (int)((z - _roofs.Ground.Position.Y) / _roofs.Ground.Size.Y * _roofs.Deep);
        return cx < 0 || cz < 0 || cx >= _roofs.Wide || cz >= _roofs.Deep ? -1e9f : _roofs.Tops[cz * _roofs.Wide + cx];
    }

    public override void _Process(double delta)
    {
        if (_aside()) { Hide(); return; }
        _roofing ??= EngineWork.Run(() => Roof(_walls));
        if (_roofs == null && _roofing.IsCompletedSuccessfully && _roofing.Result is { } roofs)
        {
            _roofs = roofs;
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
            // The one before is still being drawn.
            if (_old.Count > 1) { _old[0].Dispose(); _old.RemoveAt(0); }
            if (_picture != null) _old.Add(_picture);
            (_grid, _picture) = done.Result;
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

        (DaylightGrid, ImageTexture3D) Make()
        {
            var grid = new DaylightGrid(walls, from);
            EngineWork.StopIfClosing();
            return (grid, grid.Picture());
        }
    }

    private void Tell()
    {
        if (_grid == null || _roofs == null) return;
        RenderingServer.GlobalShaderParameterSet("day_tex", _picture!);
        RenderingServer.GlobalShaderParameterSet("day_from", _grid.From);
        RenderingServer.GlobalShaderParameterSet("day_roofs", _roofs.Picture);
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
        var tops = new float[wide * deep];
        Array.Fill(tops, -1e9f);
        walls.Over(ground, (a, b, c) =>
        {
            Vector2 Spot(Vector3 p) => new((p.X - ground.Position.X) / ground.Size.X * wide, (p.Z - ground.Position.Y) / ground.Size.Y * deep);
            Vector2 p = Spot(a), q = Spot(b), r = Spot(c);
            float area = (q - p).Cross(r - p);
            if (MathF.Abs(area) < 1e-6f) return;
            for (int z = Math.Max(0, (int)Math.Min(p.Y, Math.Min(q.Y, r.Y))); z <= Math.Min(deep - 1, (int)Math.Max(p.Y, Math.Max(q.Y, r.Y))); z++)
                for (int x = Math.Max(0, (int)Math.Min(p.X, Math.Min(q.X, r.X))); x <= Math.Min(wide - 1, (int)Math.Max(p.X, Math.Max(q.X, r.X))); x++)
                {
                    var at = new Vector2(x + .5f, z + .5f);
                    float u = (q - at).Cross(r - at) / area, v = (r - at).Cross(p - at) / area, w = 1f - u - v;
                    if (u < 0f || v < 0f || w < 0f) continue;
                    ref float top = ref tops[z * wide + x];
                    top = Math.Max(top, u * a.Y + v * b.Y + w * c.Y);
                }
        });
        var bytes = System.Runtime.InteropServices.MemoryMarshal.AsBytes(tops.AsSpan()).ToArray();
        return new Roofs(tops, wide, deep, ground, EngineWork.Texture(Image.CreateFromData(wide, deep, false, Image.Format.Rf, bytes)));
    }
}
