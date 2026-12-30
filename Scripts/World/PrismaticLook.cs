using CampCheck.Render;
using Godot;

namespace CampCheck.World;

/// <summary>
/// One person whom the Sleeper's breastplate has turned prismatic: the film over their body, ice crystals in the air, Kerafyrm's shadow in place
/// of their own, and footprints of frost. It stands beside the body and not in it, so whatever goes through the parts of a body does not
/// meet it. Every game draws it by itself from what it knows of that person. docs/reference/sleepers-breastplate.md
/// </summary>
internal sealed partial class PrismaticLook : Node3D
{
    /// <summary>Where they are now.</summary>
    /// <param name="Feet">As drawn, so above the ground for somebody who floats.</param>
    /// <param name="Ground">What lies under them, or null where no shadow falls: in water, or high in the air.</param>
    /// <param name="Walks">On their own feet on firm ground, where they leave prints.</param>
    /// <param name="Inside">The eye is in their head.</param>
    internal readonly record struct Spot(Vector3 Feet, float? Ground, float Tall, bool Walks, bool Inside);

    private const float RiseSeconds = 1.5f, FadeSeconds = .9f, StepMeters = .80f, PrintSeconds = 6f, PrintSight = 45f, ShadowSight = 70f;
    private const int MostPrints = 40;

    private readonly string _assets;
    private readonly PrismBody _film = new();
    private readonly List<(MeshInstance3D Quad, float Age)> _prints = new();
    private MeshInstance3D[] _air = [];
    private ShaderMaterial[] _airLooks = [];
    private float _airTall, _shade, _turn, _since;
    private Task<Node3D?>? _loading;
    private PrismShadow? _shadow;
    private ShaderMaterial? _frost;
    private Vector3? _last, _printed;
    private Vector3 _way, _away = Vector3.Forward;
    private bool _left;

    internal float Amount { get; private set; }
    internal int Prints => _prints.Count;
    internal bool HasShadow => _shadow is { Visible: true };
    /// <summary>Nothing is left to see.</summary>
    internal bool IsOver => Amount <= 0f && _prints.Count == 0;

    internal PrismaticLook(string assetsRoot) => (Name, _assets) = ("PrismaticLook", assetsRoot);

    /// <summary>Call this every frame.</summary>
    /// <param name="hidden">Under a ghostly look, or not to be seen at all. Then it is gone at once, or it would give them away.</param>
    /// <param name="floor">The ground at a place near a height, NaN where there is none.</param>
    internal void Step(Node3D? body, bool on, bool hidden, Spot spot, SkyLook sky, Func<float, float, float, float> floor, float seconds)
    {
        on &= !hidden && body != null;
        Amount = hidden || body == null ? 0f : Mathf.MoveToward(Amount, on ? 1f : 0f, seconds / (on ? RiseSeconds : FadeSeconds));
        Vector3 moved = _last is { } last ? spot.Feet - last : Vector3.Zero;
        _last = spot.Feet;
        // Whoever was moved elsewhere has not walked there.
        if (moved.Length() > 5f) (moved, _printed) = (Vector3.Zero, null);
        var level = new Vector3(moved.X, 0, moved.Z);
        float speed = seconds > 0f ? level.Length() / seconds : 0f;
        if (level.Length() > .002f)
        {
            float turned = _way == Vector3.Zero ? 0f : Mathf.Clamp(-_way.SignedAngleTo(level, Vector3.Up) / Math.Max(seconds, .001f), -4f, 4f);
            _turn = Mathf.Lerp(_turn, turned, 1f - MathF.Exp(-seconds * 5f));
            _way = level.Normalized();
        }
        else _turn = Mathf.Lerp(_turn, 0f, 1f - MathF.Exp(-seconds * 5f));
        var eye = GetViewport()?.GetCamera3D()?.GlobalPosition ?? spot.Feet;
        float distance = eye.DistanceTo(spot.Feet);

        Shade(spot, sky, speed, distance, seconds);
        _film.Step(body, Amount, _shade > .3f, seconds);
        Breathe(spot);
        Print(spot, floor, distance, seconds);
    }

    private void Breathe(Spot spot)
    {
        if (Amount <= 0f) { foreach (var part in _air) part.Visible = false; return; }
        if (_air.Length == 0 || MathF.Abs(_airTall - spot.Tall) > .01f)
        {
            foreach (var part in _air) part.QueueFree();
            _air = PrismLook.Air(_airTall = spot.Tall, out _airLooks);
            foreach (var part in _air) { part.SetMeta("rest", part.Position); AddChild(part); }
        }
        foreach (var part in _air)
        {
            part.GlobalPosition = spot.Feet + part.GetMeta("rest").AsVector3();
            // The glow stands behind them. Seen from within it would be a wall of light.
            part.Visible = part != _air[0] || !spot.Inside;
        }
        foreach (var look in _airLooks) look.SetShaderParameter("amount", Amount);
    }

    private void Shade(Spot spot, SkyLook sky, float speed, float distance, float seconds)
    {
        if (Amount > 0f && _shadow == null)
        {
            // His body takes a moment to read, which must not hold up the game.
            _loading ??= EngineWork.Run(() => PrismShadow.Body(_assets));
            if (_loading.IsCompleted && _loading.Status == TaskStatus.RanToCompletion && _loading.Result is { } model && PrismShadow.Of(model) is { } made) AddChild(_shadow = made);
        }
        bool falls = _shadow != null && Amount > 0f && spot.Ground != null && distance < ShadowSight;
        _shade = Amount <= 0f ? 0f : Mathf.MoveToward(_shade, falls ? 1f : 0f, seconds / .6f);
        if (_shadow == null) return;
        _shadow.Watch(_shade > 0f);
        if (_shade <= 0f) return;
        // The sun moves slowly, but at dusk the moon takes over from it on the other side.
        var away = new Vector3(sky.Shine.X, 0f, sky.Shine.Z);
        if (away.Length() > .08f)
        {
            float turn = _away.SignedAngleTo(away, Vector3.Up);
            _away = _away.Rotated(Vector3.Up, turn * (Amount < .1f ? 1f : 1f - MathF.Exp(-seconds * 1.5f))).Normalized();
        }
        _shadow.GlobalPosition = spot.Feet with { Y = spot.Ground ?? _shadow.GlobalPosition.Y };
        _shadow.Move(seconds, _away, speed, _turn, Math.Min(Amount, _shade), Mathf.Clamp(sky.ShineEnergy * Daylight.At(spot.Feet + Vector3.Up), 0f, 1f), spot.Tall / 1.8f);
    }

    private void Print(Spot spot, Func<float, float, float, float> floor, float distance, float seconds)
    {
        for (int i = _prints.Count - 1; i >= 0; i--)
        {
            var (quad, age) = _prints[i];
            if ((age += seconds) >= PrintSeconds || _prints.Count - i > MostPrints) { quad.QueueFree(); _prints.RemoveAt(i); continue; }
            quad.SetInstanceShaderParameter("age", age);
            _prints[i] = (quad, age);
        }
        if (Amount < .6f || !spot.Walks || distance > PrintSight) { _printed = null; return; }
        float size = Mathf.Clamp(spot.Tall / 1.8f, .4f, 2.2f);
        _printed ??= spot.Feet;
        if (_way == Vector3.Zero || new Vector2(spot.Feet.X - _printed.Value.X, spot.Feet.Z - _printed.Value.Z).Length() < StepMeters * size) return;
        _printed = spot.Feet;
        _left = !_left;
        var side = _way.Cross(Vector3.Up);
        var at = spot.Feet + side * (_left ? -.13f : .13f) * size;
        float Height(float x, float z) => floor(x, z, spot.Feet.Y) is var y && !float.IsNaN(y) && MathF.Abs(y - spot.Feet.Y) < 1f ? y : float.NaN;
        const float Reach = .14f;
        float here = Height(at.X, at.Z), west = Height(at.X - Reach, at.Z), east = Height(at.X + Reach, at.Z), north = Height(at.X, at.Z - Reach), south = Height(at.X, at.Z + Reach);
        if (float.IsNaN(here + west + east + north + south) || MathF.Abs(west - east) > Reach * 3f || MathF.Abs(north - south) > Reach * 3f) return;
        var up = new Vector3(west - east, Reach * 2f, north - south).Normalized();
        var ahead = (_way - up * _way.Dot(up)).Normalized();
        _frost ??= FireVolumes.Material("prism_step");
        var step = new MeshInstance3D { Mesh = new PlaneMesh { Size = new Vector2(2, 2) }, MaterialOverride = _frost, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(step);
        step.GlobalTransform = new Transform3D(Basis.LookingAt(ahead, up).Scaled(Vector3.One * .36f * size), new Vector3(at.X, here, at.Z) + up * .03f);
        step.SetInstanceShaderParameter("dice", Random.Shared.NextSingle());
        step.SetInstanceShaderParameter("age", 0f);
        _prints.Add((step, 0f));
    }

    public override void _ExitTree()
    {
        _film.End();
        // Nobody takes the model any more that is still being read.
        if (_shadow == null) _loading?.ContinueWith(t => { if (t.Status == TaskStatus.RanToCompletion) t.Result?.CallDeferred(Node.MethodName.Free); });
    }
}
