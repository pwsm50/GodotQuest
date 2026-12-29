using Godot;

namespace CampCheck.World;

/// <summary>
/// The waves on the large waters of a zone. The flat water that EverQuest painted stays, but around the camera a finer sheet that
/// rises and falls takes its place. It is only a picture: swimming, drowning, boarding and everything the server knows use the
/// calm surface, and whoever floats is drawn as much higher or lower as the wave below them. docs/reference/waves.md.
/// </summary>
internal sealed partial class Sea : Node3D
{
    private const float Reach = 640f; // WAVE_REACH in Shaders/waves.gdshaderinc
    private const int Spokes = 288;
    /// <summary>Waves are felt less and less below the surface.</summary>
    private const float FeltMeters = 3f;
    /// <summary>How close together a low deck is compared with the waves, and how far over them it stays.</summary>
    private const float DryMeters = 1f, DryBy = .12f, LowDeck = 3f;

    private static ArrayMesh? _disc;
    private static Shader? _sheetShader;

    private readonly SeaWaves _waves;
    private readonly Task<(WaveMap Map, ImageTexture Size, ImageTexture Level)?> _work;
    private readonly List<ShaderMaterial> _materials = new();
    private readonly List<ShaderMaterial> _pools;
    private bool _rolls;

    /// <summary>Null until it is ready, and in a zone without large waters.</summary>
    internal WaveMap? Map { get; private set; }
    internal SeaWaves Waves => _waves;
    internal Task Ready => _work;

    internal Sea(ZoneRenderer zone, Vector3[] faces, string code)
    {
        Name = "Sea";
        // Before anybody who floats on it.
        ProcessPriority = -100;
        _waves = new SeaWaves(code);
        _pools = zone.Waters.Select(w => w.Look).ToList();
        var tops = zone.Waters.Select(w => w.Tops).ToList();
        _work = EngineWork.Run(() =>
        {
            if (WaveMap.Build(tops, faces) is not { } map) return ((WaveMap, ImageTexture, ImageTexture)?)null;
            var (size, level) = map.Pictures();
            _disc ??= Disc();
            return (map, size, level);
        });
    }

    /// <summary>The painted water with a surface that moves. It hides what lies behind a crest, which flat water never has to.</summary>
    internal static Shader SheetShader => _sheetShader ??= new Shader
    {
        Code = GD.Load<Shader>("res://Shaders/water.gdshader").Code.Replace("render_mode ", "#define WAVE_SHEET\nrender_mode depth_draw_always, "),
    };

    public override void _Process(double delta)
    {
        if (Map == null)
        {
            if (!_work.IsCompletedSuccessfully || _work.Result is not var (map, size, level)) return;
            Spread(map, size, level);
        }
        bool rolls = WorldEffects.Now.Waves;
        if (rolls != _rolls)
        {
            _rolls = Visible = rolls;
            foreach (var material in _materials) material.SetShaderParameter("waves", rolls);
        }
        if (!rolls) return;
        _waves.Step(delta);
        foreach (var material in _materials)
        {
            material.SetShaderParameter("wave", _waves.Waves);
            material.SetShaderParameter("wave_chop", _waves.Rough);
        }
    }

    private void Spread(WaveMap map, ImageTexture size, ImageTexture level)
    {
        Map = map;
        Visible = false;
        var field = new Vector4(map.From.X, map.From.Y, 1f / (map.Width * map.Cell), 1f / (map.Height * map.Cell));
        foreach (int n in map.Used)
        {
            var flat = _pools[n];
            var sheet = (ShaderMaterial)flat.Duplicate();
            sheet.Shader = SheetShader;
            sheet.SetShaderParameter("wave_pool", (float)(n + 1));
            // It writes depth, so it goes before everything else that light passes through.
            sheet.RenderPriority = -1;
            foreach (var material in new[] { flat, sheet })
            {
                material.SetShaderParameter("wave_size", size);
                material.SetShaderParameter("wave_level", level);
                material.SetShaderParameter("wave_field", field);
                _materials.Add(material);
            }
            AddChild(new MeshInstance3D
            {
                Name = $"Sheet{n}", Mesh = _disc, MaterialOverride = sheet, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Layers = LightShadows.ZoneLayer,
                // The shader puts it around the camera.
                CustomAabb = new Aabb(Vector3.One * -1e5f, Vector3.One * 2e5f), IgnoreOcclusionCulling = true,
            });
        }
    }

    /// <summary>Rings that get wider with the distance, as fine as the eye needs them.</summary>
    private static ArrayMesh Disc()
    {
        var points = new List<Vector3> { Vector3.Zero };
        var order = new List<int>();
        const float turn = Mathf.Tau / Spokes;
        for (float r = .4f, last = 0f; last < Reach; last = r, r = MathF.Min(Reach * 1.01f, r + MathF.Max(.4f, r * turn)))
        {
            int first = points.Count;
            for (int i = 0; i < Spokes; i++) points.Add(new Vector3(MathF.Cos(i * turn) * r, 0f, MathF.Sin(i * turn) * r));
            for (int i = 0; i < Spokes; i++)
            {
                int a = first + i, b = first + (i + 1) % Spokes;
                if (first == 1) { order.AddRange([0, a, b]); continue; }
                order.AddRange([a - Spokes, a, b, a - Spokes, b, b - Spokes]);
            }
        }
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = Enumerable.Repeat(Vector3.Up, points.Count).ToArray();
        arrays[(int)Mesh.ArrayType.TexUV] = new Vector2[points.Count];
        arrays[(int)Mesh.ArrayType.Index] = order.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }

    /// <summary>How much the surface at a place is above the calm water now. Zero where there are no waves.</summary>
    internal float LiftAt(float x, float z) => _rolls && Map is { } map ? _waves.Lift(x, z, map.SizeAt(x, z)) : 0f;

    /// <summary>The same for somebody in the water, who feels less of it the deeper they are. Zero for whoever is far above it.</summary>
    internal float LiftOf(Vector3 at)
    {
        if (!_rolls || Map is not { } map || map.SizeAt(at.X, at.Z) is not (> 0f and var size)) return 0f;
        float under = map.LevelAt(at.X, at.Z) - at.Y;
        return under < -3f ? 0f : _waves.Lift(at.X, at.Z, size) * MathF.Exp(-MathF.Max(0f, under - 1.5f) / FeltMeters);
    }

    /// <summary>Where a point near the surface would be if the water were calm, to ask <see cref="ZoneRegions"/> whether it is under water.</summary>
    internal Vector3 Calm(Vector3 seen)
        => _rolls && Map is { } map && MathF.Abs(map.LevelAt(seen.X, seen.Z) - seen.Y) < 4f ? seen + Vector3.Down * LiftAt(seen.X, seen.Z) : seen;

    /// <summary>A hull on the waves, turned and lifted from its place on the calm water. The longer it is, the less it moves.</summary>
    /// <param name="deck">The height of a deck close over the water, in the hull's own space. It rides so high that no crest reaches it.</param>
    internal Transform3D Afloat(Transform3D place, Aabb hull, float? deck = null)
    {
        if (!_rolls || Map is not { } map || map.SizeAt(place.Origin.X, place.Origin.Z) <= 0f) return place;
        // The plane through the water along and across the hull.
        const int along = 5;
        float sum = 0f, pitch = 0f, roll = 0f, spread = 0f, length = hull.Size.X * .42f, side = hull.Size.Z * .42f;
        Vector3 middle = hull.GetCenter() with { Y = 0f };
        for (int i = 0; i < along; i++)
            for (int s = -1; s <= 1; s += 2)
            {
                float part = i / (along - 1f) * 2f - 1f;
                Vector3 at = place * (middle + new Vector3(part * length, 0f, s * side));
                float lift = LiftAt(at.X, at.Z);
                sum += lift;
                pitch += lift * part;
                roll += lift * s;
                spread += part * part;
            }
        var tilt = new Basis(Vector3.Back, Math.Clamp(MathF.Atan(pitch / spread / length), -.3f, .3f)) * new Basis(Vector3.Right, Math.Clamp(-MathF.Atan(roll / (2 * along) / side), -.2f, .2f));
        var ride = new Transform3D(tilt, middle - tilt * middle + Vector3.Up * sum / (2 * along));
        ride = place * ride;
        // No crest reaches the deck of a big ship.
        if (deck is not { } dry || (ride * new Vector3(0f, dry, 0f)).Y - map.LevelAt(place.Origin.X, place.Origin.Z) > LowDeck) return ride;
        float over = 0f;
        int far = (int)MathF.Ceiling(hull.Size.X / 2f / DryMeters), wide = (int)MathF.Ceiling(hull.Size.Z / 2f / DryMeters);
        for (int i = -far; i <= far; i++)
            for (int k = -wide; k <= wide; k++)
            {
                Vector3 at = ride * (hull.GetCenter() with { Y = dry } + new Vector3(hull.Size.X / 2f * i / far, 0f, hull.Size.Z / 2f * k / wide));
                over = MathF.Max(over, map.LevelAt(at.X, at.Z) + LiftAt(at.X, at.Z) + DryBy - at.Y);
            }
        return ride.Translated(Vector3.Up * over);
    }
}
