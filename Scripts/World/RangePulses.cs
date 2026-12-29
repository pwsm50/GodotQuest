using Godot;

namespace CampCheck.World;

/// <summary>
/// The pulse of light that shows how far a spell around its caster reaches. Each is one mesh that the graphics card moves, so
/// it costs one draw. It follows the ground, and its size is the true reach. docs/reference/class-spells.md.
/// </summary>
internal sealed partial class RangePulses : Node3D
{
    /// <summary>As in the shader.</summary>
    private const int Ways = 16, Rings = 8;
    private const int Motes = 1300, Wisps = 130, Most = 12;
    private const float SightMeters = 100f, SongStrength = .38f, TwiceSeconds = .4f;

    private sealed class Pulse
    {
        internal required MeshInstance3D Body;
        internal required ShaderMaterial Light;
        internal string Caster = "", Spell = "";
        internal float Age, Seconds, Meters;
        internal bool Runs, Quiet;
    }

    private readonly WorldSession _world;
    private readonly List<Pulse> _pool = new();
    private static Mesh? _scatter;
    private Mesh _mesh = null!;
    private Shader _shader = null!;
    private readonly Vector2[] _ground = new Vector2[Ways * Rings];

    /// <summary>For the checks.</summary>
    internal int Started { get; private set; }
    internal IEnumerable<(string Caster, string Spell, float Meters, bool Quiet, Vector3 At)> Running
        => _pool.Where(p => p.Runs).Select(p => (p.Caster, p.Spell, p.Meters, p.Quiet, p.Body.GlobalPosition));
    /// <summary>The ground under the latest one: for each way out and ring, metres along the level and height.</summary>
    internal IReadOnlyList<Vector2> GroundForTest => _ground;
    internal float AgeForTest => _pool.Where(p => p.Runs).Select(p => p.Age / p.Seconds).DefaultIfEmpty(1f).Max();
    internal double GroundMs { get; private set; }

    internal RangePulses(WorldSession world)
    {
        Name = "RangePulses";
        _world = world;
    }

    public override void _Ready()
    {
        _mesh = _scatter ??= Scatter();
        _shader = GD.Load<Shader>("res://Shaders/range_pulse.gdshader");
        AddOne();
    }

    /// <summary>All of them at once would be felt when a zone begins, so the others follow one by one.</summary>
    private void AddOne()
    {
        var light = new ShaderMaterial { Shader = _shader, RenderPriority = 3 };
        var body = new MeshInstance3D { Mesh = _mesh, MaterialOverride = light, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Visible = false };
        AddChild(body);
        _pool.Add(new Pulse { Body = body, Light = light });
    }

    internal static float SecondsFor(float meters) => Math.Clamp(.8f + meters * .025f, .9f, 2.6f);

    /// <param name="caster">The id of their body. The player's own is empty.</param>
    /// <param name="quiet">A song that goes on. It shows its reach again every few seconds, so only faintly.</param>
    internal void Show(string caster, string spell, Color color, Vector3 foot, float meters, bool quiet)
    {
        if (!(meters > 0f) || _pool.Count == 0) return;
        if (caster != "" && GetViewport().GetCamera3D() is { } camera && camera.GlobalPosition.DistanceTo(foot) > SightMeters + meters) return;
        // Several fighters can report the same blast.
        if (_pool.Any(p => p.Runs && p.Caster == caster && p.Spell == spell && p.Age < TwiceSeconds)) return;
        var pulse = _pool.Find(p => !p.Runs);
        // In a crowd others go without, but never the player.
        if (pulse == null && caster != "") return;
        pulse ??= _pool.MaxBy(p => p.Age / p.Seconds)!;
        (pulse.Caster, pulse.Spell, pulse.Meters, pulse.Quiet, pulse.Age, pulse.Seconds, pulse.Runs) = (caster, spell, meters, quiet, 0f, SecondsFor(meters), true);
        Survey(foot, meters);
        pulse.Light.SetShaderParameter("ground", _ground);
        pulse.Light.SetShaderParameter("meters", meters);
        pulse.Light.SetShaderParameter("color", color);
        pulse.Light.SetShaderParameter("strength", quiet ? SongStrength : 1f);
        pulse.Light.SetShaderParameter("turn", Random.Shared.NextSingle() * Mathf.Tau);
        pulse.Light.SetShaderParameter("age", 0f);
        pulse.Body.GlobalPosition = foot;
        float half = meters + 4f;
        pulse.Body.CustomAabb = new Aabb(new Vector3(-half, -half, -half), Vector3.One * half * 2f);
        pulse.Body.Visible = true;
        Started++;
    }

    public override void _Process(double delta)
    {
        if (_pool.Count < Most) AddOne();
        foreach (var pulse in _pool)
        {
            if (!pulse.Runs) continue;
            pulse.Age += (float)delta;
            pulse.Runs = pulse.Body.Visible = pulse.Age < pulse.Seconds;
            if (pulse.Runs) pulse.Light.SetShaderParameter("age", pulse.Age / pulse.Seconds);
        }
    }

    /// <summary>Follows the ground outward. A spell reaches as far uphill as it does on the level, measured in a straight line, so slopes shorten the ring.</summary>
    private void Survey(Vector3 foot, float meters)
    {
        ulong start = Time.GetTicksUsec();
        float step = meters / Rings;
        for (int way = 0; way < Ways; way++)
        {
            var (sin, cos) = MathF.SinCos(way * Mathf.Tau / Ways);
            float height = 0f;
            for (int ring = 1; ring <= Rings; ring++)
            {
                float reach = ring * step, along = MathF.Sqrt(MathF.Max(0f, reach * reach - height * height));
                // Where there is no ground, as past the edge of a platform, it goes on at the same height.
                float floor = _world.ClosestSlope(foot.X + cos * along, foot.Z + sin * along, foot.Y + height, MathF.Max(2f, step * 1.2f));
                if (float.IsFinite(floor)) height = Math.Clamp(floor - foot.Y, -reach * .95f, reach * .95f);
                _ground[way * Rings + ring - 1] = new(MathF.Sqrt(reach * reach - height * height), height);
            }
        }
        GroundMs = (Time.GetTicksUsec() - start) / 1000.0;
    }

    /// <summary>Squares that only carry random numbers: UV is the direction and how far behind the front, UV2 a seed and whether it is a wisp.</summary>
    private static ArrayMesh Scatter()
    {
        var random = new Random(11);
        const int count = Motes + Wisps;
        var at = new Vector3[count * 4];
        var uv = new Vector2[at.Length];
        var uv2 = new Vector2[at.Length];
        var index = new int[count * 6];
        for (int i = 0; i < count; i++)
        {
            bool wisp = i < Wisps;
            // Evenly around, so that the ring has no holes, and then loosened.
            float direction = wisp ? (i + random.NextSingle()) / Wisps : (i - Wisps + random.NextSingle() * 3f) / Motes;
            var place = new Vector2(direction, random.NextSingle());
            var kind = new Vector2(random.NextSingle(), wisp ? 1 : 0);
            int v = i * 4;
            for (int k = 0; k < 4; k++)
            {
                at[v + k] = new(k % 2 * 2 - 1, k / 2 * 2 - 1, 0);
                uv[v + k] = place;
                uv2[v + k] = kind;
            }
            int[] corners = [v, v + 1, v + 2, v + 2, v + 1, v + 3];
            corners.CopyTo(index, i * 6);
        }
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = at;
        arrays[(int)Mesh.ArrayType.TexUV] = uv;
        arrays[(int)Mesh.ArrayType.TexUV2] = uv2;
        arrays[(int)Mesh.ArrayType.Index] = index;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }
}
