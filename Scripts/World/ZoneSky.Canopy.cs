using Godot;

namespace CampCheck.World;

/// <summary>
/// The dark air at the tops of giant trees, see <see cref="Game.Content.ZoneMood.Canopy"/>. It is one sheet over the screen that
/// is drawn before everything else that is see-through, so names, fires and spells in front of it stay clear.
/// </summary>
internal sealed partial class ZoneSky
{
    private MeshInstance3D? _crownSheet;
    private ShaderMaterial? _crown;
    private Task<LowGround?>? _low;
    private LowGround? _hills;
    private static LowGround? _shared; // kept, because the shaders still hold its picture after its zone is gone
    /// <summary>Shown once the height of the ground is known, which is before the loading screen goes.</summary>
    internal bool CanopyForTest => _crownSheet is { Visible: true };

    // From what can be seen. The solid surfaces have invisible floors too: one lies 60 meters below all of Toxxulia.
    private void Crown(ZoneRenderer? zone)
    {
        if (_areas.All(a => a.Mood.Canopy == null) || zone == null) return;
        var ground = zone.Ground;
        _low = EngineWork.Run(() => LowGround.Of([.. ground.SelectMany(g => g)]));
    }

    private void Shade()
    {
        if (_low is not { IsCompleted: true } done) return;
        _low = null;
        if (!done.IsCompletedSuccessfully || done.Result is not { } ground) return;
        if (_crown == null)
        {
            _crown = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/canopy.gdshader"), RenderPriority = (int)Material.RenderPriorityMin };
            _crown.SetShaderParameter("crown_noise", Noise);
            AddChild(_crownSheet = Everywhere(new MeshInstance3D { Name = "Canopy", Mesh = new QuadMesh { Size = Vector2.One, Material = _crown } }));
        }
        _crown.SetShaderParameter("ground_tex", ground.Texture);
        _crown.SetShaderParameter("ground_from", ground.From);
        _crown.SetShaderParameter("ground_size", ground.Size);
        _crown.SetShaderParameter("ground_low", ground.Lowest);
        _hills = ground;
        Darken(Look);
    }

    /// <summary>The color goes by the hour, the weather and the eyes, like the zone's own fog.</summary>
    private void Darken(SkyLook look)
    {
        // Hot air shows a copy of the screen without the sheet, and lays it over that by itself. Under water there is none.
        var here = Crowns();
        if (!_aside && (_hills == null || _murk != null || here == null)) RenderingServer.GlobalShaderParameterSet("crown_layer", Vector4.Zero);
        if (_crown == null) return;
        _crownSheet!.Visible = _murk == null && here != null;
        if (here is not var (crowns, share)) return;
        _crown.SetShaderParameter("begins", crowns.From);
        _crown.SetShaderParameter("closed", crowns.Closed);
        _crown.SetShaderParameter("share", share);
        var air = look.Fog.SrgbToLinear() * _env.FogLightEnergy;
        _crown.SetShaderParameter("haze_color", new Vector3(air.R, air.G, air.B));
        // Half gray, or Toxxulia's yellow air would still glow up there. In zones with dark air it would be plain black, not fog.
        float gray = air.R * .3f + air.G * .59f + air.B * .11f, day = look.Light.G * look.Light.G * .3f;
        var dark = air.Lerp(new Color(gray, gray, gray), .5f) * Mathf.Max(1f, day / Mathf.Max(gray, .001f));
        _crown.SetShaderParameter("dark_color", new Vector3(dark.R, dark.G, dark.B));
        _crown.SetShaderParameter("haze", look.FogDensity);
        if (_aside || _murk != null || _hills is not { } hills) return;
        if (_shared != hills)
        {
            RenderingServer.GlobalShaderParameterSet("crown_ground", hills.Texture);
            RenderingServer.GlobalShaderParameterSet("crown_swell", Noise);
            RenderingServer.GlobalShaderParameterSet("crown_field", new Vector4(hills.From.X, hills.From.Y, hills.Size.X, hills.Size.Y));
            _shared = hills;
        }
        RenderingServer.GlobalShaderParameterSet("crown_haze", new Vector3(air.R, air.G, air.B));
        RenderingServer.GlobalShaderParameterSet("crown_dark", new Vector3(dark.R, dark.G, dark.B));
        RenderingServer.GlobalShaderParameterSet("crown_share", share);
        RenderingServer.GlobalShaderParameterSet("crown_layer", new Vector4(hills.Lowest, crowns.From, crowns.Closed, look.FogDensity));
    }
}

/// <summary>
/// How high the ground lies everywhere, without trees, bridges and houses on it: the lowest surface in every coarse square,
/// smoothed, so that the dark air over a forest follows its hills.
/// </summary>
internal sealed class LowGround
{
    private const float Cell = 16f;
    /// <summary>Some zones have pieces far below everything.</summary>
    private const float Abyss = 500f;
    private readonly float[] _heights;
    private readonly int _wide, _deep;
    internal Vector2 From { get; }
    internal Vector2 Size { get; }
    internal float Lowest { get; }
    internal ImageTexture Texture { get; }

    private LowGround(Vector3[] faces, float floor)
    {
        Vector3 low = Vector3.One * 1e9f, high = -low;
        foreach (var p in faces) if (p.Y > floor) (low, high) = (low.Min(p), high.Max(p));
        From = new Vector2(low.X, low.Z);
        (_wide, _deep) = (Mathf.CeilToInt((high.X - low.X) / Cell) + 1, Mathf.CeilToInt((high.Z - low.Z) / Cell) + 1);
        Size = new Vector2(_wide, _deep) * Cell;
        var heights = new float[_wide * _deep];
        Array.Fill(heights, float.NaN);
        for (int i = 0; i + 2 < faces.Length; i += 3)
        {
            Vector3 a = faces[i], b = faces[i + 1], c = faces[i + 2];
            if (Mathf.Min(a.Y, Mathf.Min(b.Y, c.Y)) <= floor) continue;
            var way = (b - a).Cross(c - a);
            if (Mathf.Abs(way.Y) < .5f * way.Length()) continue;
            // Points close enough together that no square is left out.
            int steps = Mathf.CeilToInt(Mathf.Sqrt(Mathf.Max((b - a).LengthSquared(), Mathf.Max((c - a).LengthSquared(), (c - b).LengthSquared()))) / (Cell * .7f));
            for (int u = 0; u <= steps; u++)
                for (int v = 0; v <= steps - u; v++)
                {
                    var p = steps == 0 ? a : a + (b - a) * u / steps + (c - a) * v / steps;
                    ref float at = ref heights[Math.Clamp((int)((p.Z - From.Y) / Cell), 0, _deep - 1) * _wide + Math.Clamp((int)((p.X - From.X) / Cell), 0, _wide - 1)];
                    if (!(at <= p.Y)) at = p.Y;
                }
        }
        // Squares without ground take that of their neighbors, ring by ring.
        for (int ring = 0; ring < _wide + _deep && Array.Exists(heights, float.IsNaN); ring++) heights = Spread(heights, 1, true);
        for (int i = 0; i < 3; i++) heights = Spread(heights, 2, false);
        _heights = heights;
        Lowest = heights.Min();
        var bytes = System.Runtime.InteropServices.MemoryMarshal.AsBytes(heights.AsSpan()).ToArray();
        Texture = ImageTexture.CreateFromImage(Image.CreateFromData(_wide, _deep, false, Image.Format.Rf, bytes));
    }

    private float[] Spread(float[] from, int reach, bool onlyHoles)
    {
        var to = new float[from.Length];
        for (int z = 0; z < _deep; z++)
            for (int x = 0; x < _wide; x++)
            {
                if (onlyHoles && !float.IsNaN(from[z * _wide + x])) { to[z * _wide + x] = from[z * _wide + x]; continue; }
                float sum = 0f;
                int count = 0;
                for (int v = Math.Max(0, z - reach); v <= Math.Min(_deep - 1, z + reach); v++)
                    for (int u = Math.Max(0, x - reach); u <= Math.Min(_wide - 1, x + reach); u++)
                        if (from[v * _wide + u] is var h && !float.IsNaN(h)) (sum, count) = (sum + h, count + 1);
                to[z * _wide + x] = count > 0 ? sum / count : float.NaN;
            }
        return to;
    }

    internal static LowGround? Of(Vector3[] faces)
    {
        if (faces.Length < 3) return null;
        var heights = new float[(faces.Length + 6) / 7];
        for (int i = 0; i < heights.Length; i++) heights[i] = faces[i * 7].Y;
        Array.Sort(heights);
        return new LowGround(faces, heights[heights.Length / 2] - Abyss);
    }

    internal float At(float x, float z)
        => _heights[Math.Clamp((int)((z - From.Y) / Cell), 0, _deep - 1) * _wide + Math.Clamp((int)((x - From.X) / Cell), 0, _wide - 1)];
}
