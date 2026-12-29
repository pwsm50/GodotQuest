using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>Splashes where anyone falls into water or lava or wades through the shallows.</summary>
internal sealed partial class WaterSplashes : Node3D
{
    private const float ViewMeters = 70f;
    /// <summary>Entering slower than this is stepping in, not falling in.</summary>
    private const float FallSpeed = 2.5f;
    /// <summary>Deeper than this share of body height and people swim instead of wading.</summary>
    private const float WadeDepth = .72f;

    /// <summary>Between sounds while swimming at the surface. Footsteps in the shallows keep their own pace.</summary>
    internal const float StrokeSoundSeconds = 2.4f;

    private sealed class Walker
    {
        public Vector3 At;
        public bool Wet, Left;
        public float Stride, Quiet, Uneven = 1f;
        public ulong Frame;
    }

    private sealed class Splash
    {
        public required CpuParticles3D Drops, Mist;
        public required MeshInstance3D Ring;
        public required ShaderMaterial Foam, Water, Haze;
        public float Age = 1f, Life = 1f;
        /// <summary>Its place on the calm water.</summary>
        public Vector3 At;
    }

    private readonly WorldSession _world;
    private readonly GameplaySession _game;
    private readonly ZoneRegions _water;
    private readonly Action<string, Vector3, float, float> _sound;
    private readonly Dictionary<string, Walker> _walkers = new();
    private readonly List<Splash> _pool = new();
    private int _next;
    private const int Most = 28;
    private QuadMesh _drop = null!, _mist = null!;
    private Gradient _fade = null!;
    private Shader _foamShader = null!, _dropShader = null!;
    private ulong _frame;

    /// <summary>Counters for the checks.</summary>
    internal int Falls { get; private set; }
    internal int Steps { get; private set; }
    internal int StepSounds { get; private set; }
    internal Vector3 Last { get; private set; }
    /// <summary>When the player last fell in, so the swimming sound does not double the splash.</summary>
    internal ulong PlayerFellAt { get; private set; }

    internal WaterSplashes(WorldSession world, GameplaySession game, ZoneRegions water, Action<string, Vector3, float, float> sound)
    {
        Name = "WaterSplashes";
        _world = world;
        _game = game;
        _water = water;
        _sound = sound;
    }

    public override void _Ready()
    {
        _drop = new QuadMesh { Size = new Vector2(.035f, .035f) };
        _mist = new QuadMesh { Size = new Vector2(.42f, .42f) };
        _fade = new Gradient { Offsets = [0f, .6f, 1f], Colors = [Colors.White, Colors.White, new Color(1, 1, 1, 0)] };
        _foamShader = GD.Load<Shader>("res://Shaders/splash.gdshader");
        _dropShader = GD.Load<Shader>("res://Shaders/splash_drop.gdshader");
    }

    /// <summary>All of them at once would be felt when a zone begins, so they follow one by one.</summary>
    private void AddOne()
    {
        var foam = new ShaderMaterial { Shader = _foamShader, RenderPriority = 1 };
        foam.SetShaderParameter("foam_tex", WaterSurface.Foam);
        var water = new ShaderMaterial { Shader = _dropShader, RenderPriority = 2 };
        var haze = new ShaderMaterial { Shader = _dropShader, RenderPriority = 2 };
        haze.SetShaderParameter("opacity", .11f);
        var splash = new Splash
        {
            Foam = foam, Water = water, Haze = haze,
            Drops = Emitter(_drop, water),
            Mist = Emitter(_mist, haze),
            Ring = new MeshInstance3D
            {
                Mesh = new PlaneMesh { Size = Vector2.One * 2f }, MaterialOverride = foam, Visible = false,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            },
        };
        AddChild(splash.Drops);
        AddChild(splash.Mist);
        AddChild(splash.Ring);
        _pool.Add(splash);

        CpuParticles3D Emitter(Mesh mesh, Material material) => new()
        {
            Emitting = false, OneShot = true, Explosiveness = .9f, LocalCoords = false, Mesh = mesh, MaterialOverride = material, ColorRamp = _fade,
            Direction = Vector3.Up, Gravity = new Vector3(0, -9.8f, 0), ScaleAmountMin = .5f, ScaleAmountMax = 1.5f,
            EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (dt <= 0f) return;
        _frame++;
        if (_world.Player is not { } player) return;
        Track("", player.GlobalPosition + Vector3.Up * player.HoverMeters, player.VisualHeightMeters, dt, true, player.IsSwimming);
        Vector3 eye = player.GlobalPosition;
        foreach (SpawnedNpc npc in _game.Content.Npcs)
        {
            var at = new Vector3(npc.WorldX, npc.WorldY + npc.Hover, npc.WorldZ);
            if (npc.IsAlive && at.DistanceSquaredTo(eye) < ViewMeters * ViewMeters)
                Track(npc.Id, at, MathF.Max(.5f, EqModelSizes.Height(npc.Def.ModelCode, npc.Def.HeightFeet)), dt, false, npc.Swimming);
        }
    }

    private void Track(string id, Vector3 at, float height, float dt, bool isPlayer, bool swimming)
    {
        bool wet = _water.Contains(at + Vector3.Up * .04f);
        if (!_walkers.TryGetValue(id, out Walker? w)) _walkers[id] = w = new Walker();
        Vector3 moved = at - w.At;
        // Newly in view, or teleported.
        bool known = w.Frame == _frame - 1 && moved.LengthSquared() < 16f;
        bool wasWet = w.Wet;
        w.At = at;
        w.Wet = wet;
        w.Frame = _frame;
        w.Quiet -= dt;
        if (!known || !wet) { if (!known) w.Stride = 0f; return; }
        float down = -moved.Y / dt;
        if (!wasWet && down > FallSpeed)
        {
            float force = Math.Clamp(down / 9f, .4f, 1.5f) * Math.Clamp(height / 1.8f, .4f, 2.2f);
            Vector3 surface = Surface(at, MathF.Max(1f, -moved.Y + .5f));
            Falls++;
            if (isPlayer) PlayerFellAt = Time.GetTicksMsec();
            Show(surface, Vector3.Zero, force, true);
            _sound("waterin", surface, Math.Clamp(-6f + force * 5f, -8f, 3f), .06f);
            w.Stride = 0f;
            w.Quiet = StrokeSoundSeconds;
            return;
        }
        float planar = new Vector2(moved.X, moved.Z).Length(), speed = planar / dt;
        if (speed < .4f || _water.Contains(at + Vector3.Up * height * WadeDepth)) return;
        w.Stride += planar;
        // Strides lengthen with speed and body size.
        if (w.Stride < (speed > 3.5f ? 1.15f : .75f) * Math.Clamp(height / 1.8f, .4f, 2f) * w.Uneven) return;
        w.Stride = 0f;
        w.Uneven = Between(.85f, 1.15f);
        w.Left = !w.Left;
        Vector3 ahead = new Vector3(moved.X, 0, moved.Z).Normalized();
        Vector3 foot = Surface(at, height) + new Vector3(ahead.Z, 0, -ahead.X) * height * (w.Left ? .09f : -.09f) * Between(.5f, 1.4f) + ahead * height * Between(.02f, .2f);
        float power = Math.Clamp(speed / 5.6f, .25f, 1.2f) * Math.Clamp(height / 1.8f, .35f, 2f);
        // No two steps alike: some barely ripple, some kick up a little more.
        float mood = Between(.45f, 1.25f);
        Steps++;
        Show(foot, ahead * speed, power * .5f * mood, false);
        if (swimming)
        {
            if (w.Quiet > 0f) return;
            w.Quiet = StrokeSoundSeconds;
        }
        StepSounds++;
        _sound(Random.Shared.Next(2) == 0 ? "wattrd_1" : "wattrd_2", foot, -23f + power * 5f + mood * 4f, .2f);
    }

    /// <summary>A few drops and a small ring where a bubble bursts.</summary>
    internal void Burst(Vector3 at, float size) => Show(at, Vector3.Zero, Math.Clamp(size * 1.1f, .1f, .5f), false);

    private Vector3 OnWaves(Vector3 at) => _world.Sea is { } sea ? at + Vector3.Up * sea.LiftAt(at.X, at.Z) : at;

    private static float Between(float low, float high) => Mathf.Lerp(low, high, Random.Shared.NextSingle());

    /// <summary>The top of the water above a wet point.</summary>
    private Vector3 Surface(Vector3 wet, float reach)
    {
        float low = .04f, high = low;
        while (high < reach + 2f && _water.Contains(wet + Vector3.Up * high)) { low = high; high += .2f; }
        for (int i = 0; i < 6; i++)
        {
            float middle = (low + high) / 2f;
            if (_water.Contains(wet + Vector3.Up * middle)) low = middle; else high = middle;
        }
        return wet + Vector3.Up * high;
    }

    private void Show(Vector3 at, Vector3 travel, float force, bool fall)
    {
        Last = at;
        Vector3 seen = OnWaves(at);
        if (_pool.Count == 0) return;
        Splash s = _pool[_next];
        _next = (_next + 1) % _pool.Count;
        float up = fall ? 3.2f + 2.2f * force : 1.1f + 2.2f * force;
        s.Water.SetShaderParameter("surface", seen.Y);
        s.Haze.SetShaderParameter("surface", seen.Y);
        bool lava = _water.IsLava(at + Vector3.Down * .1f), slime = _water.IsSlime(at + Vector3.Down * .1f), sludge = _water.IsSludge(at + Vector3.Down * .1f);
        if (sludge) lava = false;
        var filth = SludgeSurface.Of(_world.ZoneCode);
        foreach (var m in new[] { s.Foam, s.Water }) m.SetShaderParameter("own_light", lava ? 1f : 0f);
        s.Foam.SetShaderParameter("color", sludge ? filth.Curd * .8f : lava ? new Vector3(1f, .42f, .08f) : slime ? new Vector3(.5f, .66f, .25f) : new Vector3(.84f, .92f, .96f));
        s.Water.SetShaderParameter("color", sludge ? filth.Scum * .7f : lava ? new Vector3(1f, .36f, .05f) : slime ? new Vector3(.45f, .62f, .2f) : new Vector3(.86f, .94f, 1f));
        s.Haze.SetShaderParameter("color", sludge ? filth.Scum : lava ? new Vector3(.9f, .25f, .04f) : slime ? new Vector3(.45f, .6f, .25f) : new Vector3(.86f, .94f, 1f));
        Emit(s.Drops, fall ? (int)Math.Clamp(190 * force, 70, 380) : (int)Math.Clamp(90 * force, 5, 80), up);
        Emit(s.Mist, fall ? (int)Math.Clamp(22 * force, 8, 40) : (int)Math.Clamp(6 * force, 1, 5), up * .7f);

        void Emit(CpuParticles3D d, int amount, float speed)
        {
            d.GlobalPosition = seen;
            d.Amount = amount;
            d.EmissionSphereRadius = fall ? .28f * force : .07f;
            d.InitialVelocityMin = speed * .25f;
            d.InitialVelocityMax = speed;
            d.Spread = fall ? 32f : Between(35f, 62f);
            // Feet kick the spray along with them.
            d.Direction = (Vector3.Up * 2.2f + travel * .35f).Normalized();
            d.Lifetime = 2f * speed / 9.8f;
            d.Restart();
        }

        s.Age = 0f;
        s.Life = fall ? 1.5f + .4f * force : .9f;
        s.At = at;
        s.Ring.GlobalPosition = seen + Vector3.Up * .02f;
        float size = fall ? 1.3f + 1.4f * force : .4f + .8f * force;
        s.Ring.Scale = fall ? Vector3.One * size : new Vector3(size * Between(.75f, 1.25f), 1f, size * Between(.75f, 1.25f));
        s.Ring.Rotation = new Vector3(0f, Between(0f, Mathf.Tau), 0f);
        s.Foam.SetShaderParameter("size", size);
        s.Ring.Visible = true;
        s.Foam.SetShaderParameter("age", 0f);
        s.Foam.SetShaderParameter("seed", Random.Shared.NextSingle() * 6f);
        s.Foam.SetShaderParameter("strength", fall ? .85f : Between(.2f, .42f));
        s.Foam.SetShaderParameter("churn", fall ? 1f : Between(.2f, .7f));
    }

    public override void _Process(double delta)
    {
        if (_pool.Count < Most) AddOne();
        foreach (Splash s in _pool)
        {
            if (!s.Ring.Visible) continue;
            s.Age += (float)delta / s.Life;
            s.Ring.Visible = s.Age < 1f;
            s.Ring.GlobalPosition = OnWaves(s.At) + Vector3.Up * .02f;
            s.Foam.SetShaderParameter("age", MathF.Min(1f, s.Age));
        }
    }
}
