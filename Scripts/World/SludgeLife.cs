using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// What moves in and on the sludge near the player: big bubbles, shreds hanging in it, and the filth that sticks to the
/// player and drips off for a while after climbing out. Only for the eye; the sludge acts like the liquid it is.
/// </summary>
internal sealed partial class SludgeLife : Node3D
{
    private const int Bubbles = 140;
    private const float BubbleMeters = 24f;
    /// <summary>How long filth stays as it was after climbing out, how long it then takes to fall off, and how long clean water needs.</summary>
    internal const float StickSeconds = 12f, ShedSeconds = 75f, WashSeconds = 5f;

    private readonly WorldSession _world;
    private readonly ZoneRegions _water;
    private readonly WaterSplashes _splashes;
    private readonly ShaderMaterial _film, _coat;
    private readonly MultiMesh _balls;
    private readonly CpuParticles3D _shreds, _drops;
    private readonly (float End, float Size, Vector3 At)[] _bubbles = new (float, float, Vector3)[Bubbles];
    private readonly List<GeometryInstance3D> _coated = new();
    private float _now = 1f, _wait, _stuck;
    private int _turn;

    /// <summary>How filthy the player is, from 0 to 1, and how far up in shares of body height.</summary>
    internal float Filth { get; private set; }
    internal float Reach { get; private set; }
    internal int Alive => _bubbles.Count(b => b.End > _now);
    internal int Burst { get; private set; }

    internal SludgeLife(WorldSession world, ZoneRegions water, WaterSplashes splashes)
    {
        Name = "SludgeLife";
        _world = world;
        _water = water;
        _splashes = splashes;
        var filth = SludgeSurface.Of(world.ZoneCode);
        _film = SludgeSurface.Dress("sludge_bubble", filth);
        _coat = SludgeSurface.Dress("sludge_coat", filth);
        _balls = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseCustomData = true,
            Mesh = new SphereMesh { Radius = 1f, Height = 1f, IsHemisphere = true, RadialSegments = 20, Rings = 9 }, InstanceCount = Bubbles,
        };
        // Nothing to see until each gets its first place.
        for (int i = 0; i < Bubbles; i++) { _balls.SetInstanceTransform(i, Transform3D.Identity); _balls.SetInstanceCustomData(i, new Color(-10f, 1f, 0f, 0f)); }
        AddChild(new MultiMeshInstance3D { Multimesh = _balls, MaterialOverride = _film, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, CustomAabb = new Aabb(Vector3.One * -20000f, Vector3.One * 40000f) });
        var ends = new Gradient { Offsets = [0f, .2f, .8f, 1f], Colors = [new Color(1, 1, 1, 0), Colors.White, Colors.White, new Color(1, 1, 1, 0)] };
        AddChild(_shreds = new CpuParticles3D
        {
            Emitting = false, Amount = 260, Lifetime = 9f, Preprocess = 9f, LocalCoords = false, Mesh = new QuadMesh { Size = Vector2.One * .22f },
            MaterialOverride = SludgeSurface.Dress("sludge_shred", filth), ColorRamp = ends, EmissionShape = CpuParticles3D.EmissionShapeEnum.Box, EmissionBoxExtents = new Vector3(9f, 5f, 9f),
            Direction = Vector3.Up, Spread = 180f, Gravity = Vector3.Zero, InitialVelocityMin = .02f, InitialVelocityMax = .14f, ScaleAmountMin = .25f, ScaleAmountMax = 1.6f,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Visible = false,
        });
        var drop = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/splash_drop.gdshader"), RenderPriority = 2 };
        drop.SetShaderParameter("color", filth.Scum * .6f);
        drop.SetShaderParameter("opacity", .95f);
        AddChild(_drops = new CpuParticles3D
        {
            Emitting = false, Amount = 26, Lifetime = .55f, LocalCoords = false, Mesh = new QuadMesh { Size = Vector2.One * .035f }, MaterialOverride = drop,
            EmissionShape = CpuParticles3D.EmissionShapeEnum.Box, Direction = Vector3.Down, Spread = 10f, InitialVelocityMax = .3f, Gravity = new Vector3(0, -9.8f, 0),
            ScaleAmountMin = .5f, ScaleAmountMax = 1.4f, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
    }

    public override void _ExitTree() => Undress();

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _now += dt;
        _film.SetShaderParameter("now", _now);
        if (_world.Player is not { } player || !player.IsInsideTree() || GetViewport().GetCamera3D() is not { } camera) return;
        bool under = _water.IsSludge(camera.GlobalPosition);
        if (_shreds.Visible != under)
        {
            _shreds.GlobalPosition = camera.GlobalPosition;
            _shreds.Visible = _shreds.Emitting = under;
            if (under) _shreds.Restart();
        }
        if (under) _shreds.GlobalPosition = camera.GlobalPosition;
        Boil(player.GlobalPosition);
        Stick(player, dt);
    }

    /// <summary>Looks after a few bubbles each frame: the ones that burst find a new place.</summary>
    private void Boil(Vector3 around)
    {
        for (int tries = 0; tries < 4; tries++)
        {
            int i = _turn = (_turn + 1) % Bubbles;
            var (end, size, last) = _bubbles[i];
            if (end > _now) continue;
            if (size > .2f && last.DistanceSquaredTo(around) < 400f) { Burst++; _splashes.Burst(last, size); }
            _bubbles[i].Size = 0f;
            // They like to come up in groups.
            var friend = _bubbles[Random.Shared.Next(Bubbles)];
            bool join = friend.End > _now && Random.Shared.NextSingle() < .45f;
            float way = Between(0f, Mathf.Tau), far = join ? Between(.25f, .8f) : 1.5f + BubbleMeters * MathF.Sqrt(Random.Shared.NextSingle());
            var spot = (join ? friend.At : around) + new Vector3(MathF.Cos(way), 0f, MathF.Sin(way)) * far;
            if (Top(spot, join ? 1f : 14f) is not { } top) continue;
            size = join ? Between(.05f, .17f) : Mathf.Lerp(.08f, .55f, MathF.Pow(Random.Shared.NextSingle(), 1.9f));
            float life = Between(2.5f, 5f) + size * 9f;
            _bubbles[i] = (_now + life, size, top);
            _balls.SetInstanceTransform(i, new Transform3D(new Basis(Vector3.Up, way), top + Vector3.Down * .01f));
            _balls.SetInstanceCustomData(i, new Color(_now, life, Random.Shared.NextSingle(), size));
        }
    }

    /// <summary>The surface over or under a place, unless ground covers it or it is too shallow.</summary>
    private Vector3? Top(Vector3 at, float range)
    {
        const float Step = .5f;
        float y = at.Y + range;
        // From the air down to the first sludge.
        while (y > at.Y - range && !_water.IsSludge(at with { Y = y })) y -= Step;
        if (y <= at.Y - range || y >= at.Y + range) return null;
        float low = y, high = y + Step;
        for (int i = 0; i < 6; i++)
        {
            float middle = (low + high) / 2f;
            if (_water.IsSludge(at with { Y = middle })) low = middle; else high = middle;
        }
        var top = at with { Y = high };
        if (!_water.IsSludge(top + Vector3.Down * .4f)) return null;
        var ray = PhysicsRayQueryParameters3D.Create(top + Vector3.Up * 1.2f, top + Vector3.Down * .3f, 1);
        ray.HitBackFaces = true;
        return GetWorld3D().DirectSpaceState.IntersectRay(ray).Count > 0 ? null : top;
    }

    private void Stick(PlayerController player, float dt)
    {
        Vector3 feet = player.GlobalPosition + Vector3.Up * player.HoverMeters;
        float height = player.VisualHeightMeters;
        if (_water.IsSludge(feet + Vector3.Up * .05f))
        {
            // Swimmers lie in it, so nothing stays clean. Those who wade are filthy as far up as it goes.
            float deep = 1.15f;
            if (!player.IsSwimming)
                for (deep = .1f; deep < 1.15f && _water.IsSludge(feet + Vector3.Up * height * deep); ) deep += .1f;
            Reach = MathF.Max(Filth > .02f ? Reach : 0f, deep);
            Filth = MathF.Min(1f, Filth + dt / 1.2f);
            _stuck = StickSeconds;
        }
        else if (Filth > 0f)
        {
            if (player.IsSwimming) (_stuck, Filth) = (0f, Filth - dt / WashSeconds);
            else if (_stuck > 0f) _stuck -= dt;
            else Filth -= dt / ShedSeconds;
            Filth = MathF.Max(0f, Filth);
        }
        _drops.Emitting = Filth > 0f && _stuck is > 0f and < StickSeconds && !player.IsSwimming;
        if (_drops.Emitting)
        {
            _drops.GlobalPosition = feet + Vector3.Up * height * MathF.Min(Reach, 1f) * .5f;
            _drops.EmissionBoxExtents = new Vector3(.22f, .22f * MathF.Min(Reach, 1f), .11f) * height;
        }
        if (Filth <= 0f) { Undress(); return; }
        _coat.SetShaderParameter("amount", Filth);
        _coat.SetShaderParameter("feet", feet.Y);
        _coat.SetShaderParameter("reach", Reach * height);
        // Gear changes swap parts of the body.
        if ((_wait -= dt) > 0f) return;
        _wait = .5f;
        foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(player.ModelRoot))
            if (part.MaterialOverlay == null) { part.MaterialOverlay = _coat; _coated.Add(part); }
    }

    private void Undress()
    {
        foreach (var part in _coated) if (IsInstanceValid(part) && part.MaterialOverlay == _coat) part.MaterialOverlay = null;
        _coated.Clear();
        _wait = 0f;
    }

    private static float Between(float low, float high) => Mathf.Lerp(low, high, Random.Shared.NextSingle());
}
