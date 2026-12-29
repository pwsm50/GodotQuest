using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// A wormhole in front of the player. It opens small and torn, shows the destination more clearly the more of it is loaded,
/// takes the character and the camera through, and opens out into the new place. It can also shrink away again.
/// This only draws. The app says what happens when. See docs/reference/wormhole.md.
/// </summary>
internal sealed partial class Wormhole : CanvasLayer
{
    private enum Phase { Opening, Through, Out, Closing }

    /// <summary>The size of the tunnel in metres: when it appears, when the spell is done, and as the camera goes in.</summary>
    private const float Smallest = .05f, Widest = 1.55f, Swallowing = 2.3f;
    private const float Ahead = 4.2f, Height = 2.1f;
    private const float InSeconds = 1.35f, OutSeconds = 1.6f, CloseSeconds = .85f, BodySeconds = .75f;
    private const int Side = 1024;

    private static Shader? _shader;
    private readonly ShaderMaterial _look = new();
    private readonly ColorRect _screen = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
    private readonly WorldSession _near;
    private readonly bool _drawn = DisplayServer.GetName() != "headless";
    private static readonly string[] Names = ["front", "left", "right", "up", "down", "back"];
    /// <summary>The pictures on show, and the newer ones that replace them all at once when the last is drawn.</summary>
    private SubViewport[]? _views, _newer;
    private int _drying;
    private readonly Queue<int> _toDraw = new();
    private readonly Vector3 _start;
    private readonly float _facing, _seconds;
    private DepthTap? _tap;
    private Camera3D? _eye;
    private Phase _phase;
    private double _usual = 1.0 / 60.0;
    private bool _left;
    private Compositor? _watch;
    private Vector3 _middle, _heading;
    private float _age, _time, _radius = Smallest, _distance, _from, _clear, _seen, _lens = 1f, _arrived, _glow = 1f, _pace = 1f;
    private Transform3D _camera;
    private Quaternion _turn = Quaternion.Identity;
    private Vector3 _body, _size = Vector3.One;
    private bool _pictured, _stay;
    private readonly TaskCompletionSource _inside = new(), _done = new();

    /// <summary>The camera at the far end, once that is known.</summary>
    internal Transform3D? Far { get; private set; }
    /// <summary>How much of the destination is there, from 0 to 1.</summary>
    internal float Loaded { get; set; }
    /// <summary>How much of what lives there has arrived, from 0 to 1. The tunnel widens with it.</summary>
    internal float Ready { get; set; }
    internal bool Closing => _phase == Phase.Closing;
    /// <summary>Seconds since it opened, which counts on while frames are slow.</summary>
    internal float Age => _age;
    internal string Now => $"{_phase} at {_distance:0.0}, {_radius:0.00} m, clear {_clear:0.00}";

    /// <param name="seconds">How long it takes to open fully.</param>
    internal Wormhole(WorldSession near, float seconds)
    {
        Name = "Wormhole";
        // Over the 3D view and the murk under water, under every panel.
        Layer = -9;
        (_near, _seconds) = (near, seconds);
        var player = near.Player!;
        (_start, _facing) = (player.GlobalPosition, player.FacingYaw);
        _middle = Room(player);
        _ = WormholePaths.Prepare();
    }

    /// <summary>In front of the character, closer when there is a wall.</summary>
    private Vector3 Room(PlayerController player)
    {
        Vector3 head = _start + Vector3.Up * player.VisualHeightMeters * .8f, way = new(MathF.Sin(_facing), 0f, MathF.Cos(_facing));
        var space = _near.WorldRoot.GetWorld3D().DirectSpaceState;
        float Open(Vector3 from, Vector3 to)
        {
            var query = PhysicsRayQueryParameters3D.Create(from, from + to, 1);
            query.Exclude = [player.GetRid()];
            var hit = space.IntersectRay(query);
            return hit.Count == 0 ? to.Length() : from.DistanceTo((Vector3)hit["position"]);
        }
        float ahead = Mathf.Clamp(Open(head, way * (Ahead + 1.2f)) - 1.2f, .8f, Ahead);
        var over = head + way * ahead;
        float up = Math.Min(Height - player.VisualHeightMeters * .8f, Open(over, Vector3.Up * 3f) - 1f);
        return over + Vector3.Up * up;
    }

    public override void _Ready()
    {
        if (!_drawn) return;
        Pace.Step("shader", () => _look.Shader = _shader ??= GD.Load<Shader>("res://Shaders/wormhole.gdshader"));
        _screen.Material = _look;
        _screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _screen.Visible = false;
        AddChild(_screen);
        Pace.Step("depth", () => _tap = new DepthTap());
        Watch(_near.CameraRig.Camera);
    }

    private void Watch(Camera3D camera) => camera.Compositor = _watch = new Compositor { CompositorEffects = [_tap!] };

    public override void _EnterTree() => WallCulling.Pause();

    public override void _ExitTree()
    {
        WallCulling.Resume();
        // Another wormhole may have opened already.
        if (_watch != null && GodotObject.IsInstanceValid(_near.CameraRig) && _near.CameraRig.Camera.Compositor == _watch) _near.CameraRig.Camera.Compositor = null;
        _tap?.Release();
        _inside.TrySetResult();
        _done.TrySetResult();
    }

    /// <summary>Shows what lies around a camera. Calling it again brings the pictures up to date.</summary>
    internal void Show(World3D world, Transform3D from, float far, uint layers)
    {
        Far = from;
        if (!_drawn) return;
        Basis At(Vector3 way, Vector3 up) => from.Basis * Basis.LookingAt(way, up);
        Basis[] ways = [from.Basis, At(Vector3.Left, Vector3.Up), At(Vector3.Right, Vector3.Up), At(Vector3.Up, Vector3.Back), At(Vector3.Down, Vector3.Forward), At(Vector3.Back, Vector3.Up)];
        Drop(_newer);
        _newer = new SubViewport[6];
        _toDraw.Clear();
        for (int i = 0; i < 6; i++)
        {
            // Slightly wider than a sixth of the view, so that the seams are not seen.
            var camera = new Camera3D { Name = "Eye", Fov = Mathf.RadToDeg(2f * MathF.Atan(1f / Tile)), Near = .1f, Far = far, CullMask = layers, Current = true };
            _newer[i] = new SubViewport
            {
                Name = Names[i], Size = Vector2I.One * Side, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, World3D = world,
                PositionalShadowAtlasSize = 0, Msaa3D = Viewport.Msaa.Disabled, HandleInputLocally = false, GuiDisableInput = true,
            };
            _newer[i].AddChild(camera);
            AddChild(_newer[i]);
            camera.GlobalTransform = new Transform3D(ways[i], from.Origin);
            _toDraw.Enqueue(i);
        }
        _drying = 2;
    }

    private static void Drop(SubViewport[]? pictures)
    {
        foreach (var picture in pictures ?? []) picture.QueueFree();
    }

    private const float Tile = .996f;

    /// <summary>Takes the character and the camera in. Finished when only the destination can be seen.</summary>
    internal Task GoIn(float pace = 1f)
    {
        if (_phase != Phase.Opening) return _inside.Task;
        (_phase, _time, _pace, _from) = (Phase.Through, 0f, pace, _distance);
        var camera = _near.CameraRig.Camera;
        _camera = camera.GlobalTransform;
        _heading = (_middle - _camera.Origin).Normalized();
        _eye = new Camera3D { Name = "WormholeEye", Fov = camera.Fov, Near = camera.Near, Far = camera.Far, CullMask = camera.CullMask };
        _near.WorldRoot.AddChild(_eye);
        _eye.GlobalTransform = _camera;
        _eye.MakeCurrent();
        if (_drawn) Watch(_eye);
        var player = _near.Player!;
        player.SetProcess(false);
        (_body, _size) = (player.ModelRoot.Position, player.ModelRoot.Scale);
        return _inside.Task;
    }

    /// <summary>The screen now shows the far side by itself.</summary>
    internal void Arrive(Camera3D camera)
    {
        GiveBody();
        camera.MakeCurrent();
        _eye = null;
        _stay = true;
    }

    /// <summary>Opens out until nothing is left of it.</summary>
    internal Task GoOut(float pace = 1f)
    {
        (_phase, _time, _pace, _from) = (Phase.Out, 0f, pace, _distance);
        return _done.Task;
    }

    /// <summary>Lets it shrink into the distance. The player stays, and has the camera back at once.</summary>
    internal void Close()
    {
        if (_phase is Phase.Closing or Phase.Out || _stay) return;
        GiveBody();
        if (_eye != null)
        {
            _near.CameraRig.Camera.MakeCurrent();
            _eye.QueueFree();
            _eye = null;
        }
        (_phase, _time, _from) = (Phase.Closing, 0f, _radius);
        _heading = (_middle - _start) with { Y = 0f };
        _inside.TrySetResult();
    }

    private void GiveBody()
    {
        if (_eye == null || _near.Player is not { } player || !IsInstanceValid(player)) return;
        player.ModelRoot.Position = _body;
        player.ModelRoot.Scale = _size;
        player.ModelRoot.Visible = true;
        player.SetProcess(true);
    }

    public override void _Process(double delta)
    {
        // One long frame does not make it leap. Where every frame is long, it keeps to the clock.
        float dt = (float)Math.Min(delta, Math.Max(1.0 / 30.0, _usual * 1.2));
        _usual += (Math.Min(delta, .5) - _usual) * .2;
        _age += dt;
        _time += dt * _pace;
        DrawNext();
        if (_drawn && !WormholePaths.Ready) return;
        _clear = Mathf.MoveToward(_clear, _pictured || !_drawn ? Loaded : 0f, dt * (_phase == Phase.Opening ? .8f : 1.6f));
        _seen = Mathf.MoveToward(_seen, _pictured ? 1f : 0f, dt * 1.4f);
        switch (_phase)
        {
            case Phase.Opening: Opening(); break;
            case Phase.Through: Through(); break;
            case Phase.Out: Out(); break;
            default: Shrink(); break;
        }
        if (_drawn && !_left) Draw();
    }

    /// <summary>The pictures show the destination as it was at the last call of Show.</summary>
    internal bool Current => _newer == null;

    /// <summary>One picture in each frame, the one ahead first.</summary>
    private void DrawNext()
    {
        if (_newer == null) return;
        if (_toDraw.TryDequeue(out int next)) { _newer[next].RenderTargetUpdateMode = SubViewport.UpdateMode.Once; return; }
        // The last one is drawn at the end of its frame.
        if (--_drying > 0) return;
        for (int i = 0; i < 6; i++) _look.SetShaderParameter(Names[i], _newer[i].GetTexture());
        Drop(_views);
        (_views, _newer, _pictured) = (_newer, null, true);
    }

    private void Opening()
    {
        float grown = Mathf.Clamp(_time / MathF.Max(.05f, _seconds), 0f, 1f);
        // Soon large enough to see, then slowly on.
        _radius = Mathf.Lerp(Smallest, Widest, .35f * Mathf.SmoothStep(0f, .25f, grown) + .65f * grown * grown) * (1f + .02f * MathF.Sin(_age * 2.3f));
        if (GetViewport().GetCamera3D() is not { } camera) return;
        _distance = WormholePaths.DistanceFor(MathF.Max(1.02f, camera.GlobalPosition.DistanceTo(_middle) / _radius));
        if (Far is { } far) _turn = TurnFrom(camera.GlobalBasis, far.Basis);
    }

    /// <summary>What lies ahead of the character here lies ahead of them there.</summary>
    private Quaternion TurnFrom(Basis here, Basis there)
    {
        var way = -there.Z with { Y = 0f };
        float to = MathF.Atan2(way.X, way.Z);
        return (there.Orthonormalized().Transposed() * new Basis(Vector3.Up, to - _facing) * here.Orthonormalized()).GetRotationQuaternion().Normalized();
    }

    private void Through()
    {
        float t = Mathf.Clamp(_time / InSeconds, 0f, 1f), eased = t * t * (3f - 2f * t);
        _radius = Mathf.Lerp(_radius, Swallowing, 1f - MathF.Exp(-.04f * _pace));
        if (t < 1f) _distance = MathF.Pow(_from + 1f, 1f - eased) - 1f + .5f * eased;
        // It drifts on slowly while there is something to wait for.
        else
        {
            float to = Mathf.Lerp(.5f, -.3f, 1f - MathF.Exp(-(_time - InSeconds) * .35f)) - 1.6f * Ready;
            _distance = Mathf.Lerp(_distance, to, 1f - MathF.Exp(-(float)Math.Min(GetProcessDeltaTime(), 1.0 / 30.0) * 3f));
        }
        if (_eye != null)
        {
            var ahead = new Transform3D(Basis.LookingAt(_heading, Vector3.Up), _middle - _heading * _radius * WormholePaths.RadiusAt(MathF.Max(_distance, 0f)));
            float look = Mathf.SmoothStep(0f, .55f, t);
            _eye.GlobalTransform = new Transform3D(new Basis(_camera.Basis.GetRotationQuaternion().Slerp(ahead.Basis.GetRotationQuaternion(), look)), ahead.Origin.Lerp(_camera.Origin, 1f - Mathf.SmoothStep(0f, .3f, t)));
            if (Far is { } far) _turn = TurnFrom(_eye.GlobalBasis, far.Basis).Slerp(Quaternion.Identity, Mathf.SmoothStep(.2f, 1f, t));
            Draw(_near.Player!);
        }
        if (t >= 1f) _inside.TrySetResult();
    }

    /// <summary>The character is drawn in, faster and faster, and shrinks where space does.</summary>
    private void Draw(PlayerController player)
    {
        if (!IsInstanceValid(player)) return;
        float t = Mathf.Clamp(_time / BodySeconds, 0f, 1f), way = t * t * t;
        var to = _middle - Vector3.Up * player.VisualHeightMeters * .5f * (1f - .8f * way) - player.GlobalPosition;
        player.ModelRoot.Position = _body.Lerp(to, way);
        player.ModelRoot.Scale = _size * (1f - .8f * way);
        player.ModelRoot.Visible = t < 1f;
    }

    private void Out()
    {
        float t = Mathf.Clamp(_time / OutSeconds, 0f, 1f), eased = t * t * (3f - 2f * t);
        _distance = _from * (1f - eased) - (MathF.Pow(50f, eased) - 1f);
        _lens = 1f - Mathf.SmoothStep(.45f, 1f, t);
        _glow = 1f - t;
        _clear = MathF.Max(_clear, Mathf.SmoothStep(0f, .5f, t));
        if (t < 1f) return;
        Leave();
        _done.TrySetResult();
    }

    /// <summary>Out of sight at once. Its pictures go a little later, when nothing draws them any more.</summary>
    internal async void Leave()
    {
        SetProcess(false);
        _left = true;
        _screen.Visible = false;
        for (int i = 0; i < 3 && IsInsideTree(); i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        if (IsInstanceValid(this)) QueueFree();
    }

    private void Shrink()
    {
        float t = Mathf.Clamp(_time / CloseSeconds, 0f, 1f);
        _radius = _from * (1f - t) * (1f - t);
        _middle += _heading.Normalized() * (float)GetProcessDeltaTime() * 30f * t;
        _clear = MathF.Max(0f, _clear - .02f);
        if (GetViewport().GetCamera3D() is { } camera) _distance = WormholePaths.DistanceFor(MathF.Max(1.02f, camera.GlobalPosition.DistanceTo(_middle) / MathF.Max(_radius, .004f)));
        if (t >= 1f) Leave();
    }

    private void Draw()
    {
        if (GetViewport().GetCamera3D() is not { } camera) return;
        if (_stay) { _arrived = 1f; _turn = Quaternion.Identity; }
        var size = _screen.GetViewportRect().Size;
        float tall = MathF.Tan(Mathf.DegToRad(camera.Fov) / 2f);
        var hole = _stay ? Vector3.Forward : camera.GlobalBasis.Orthonormalized().Transposed() * (_middle - camera.GlobalPosition);
        // At the mouth the way ahead is the only direction that counts.
        if (_phase == Phase.Through && !_stay) hole = camera.GlobalBasis.Orthonormalized().Transposed() * _heading * hole.Length();
        _screen.Visible = true;
        _look.SetShaderParameter("paths", WormholePaths.Texture);
        _look.SetShaderParameter("tangent", new Vector2(tall * size.X / size.Y, tall));
        _look.SetShaderParameter("hole", hole.Normalized());
        _look.SetShaderParameter("away", hole.Length());
        _look.SetShaderParameter("edge", WormholePaths.EdgeAt(_distance));
        _look.SetShaderParameter("row", WormholePaths.RowOf(_distance));
        _look.SetShaderParameter("turn", new Basis(_turn));
        _look.SetShaderParameter("seen", Mathf.SmoothStep(0f, 1f, _seen));
        _look.SetShaderParameter("clear", _clear);
        _look.SetShaderParameter("lens", _lens);
        _look.SetShaderParameter("glow", _glow);
        _look.SetShaderParameter("arrived", _arrived);
        _look.SetShaderParameter("age", _age);
        _look.SetShaderParameter("tile", Tile);
        // An empty picture would keep the whole thing from being drawn.
        if (_tap!.Works) _look.SetShaderParameter("depth", _tap.Picture);
        // Up close nothing is in front of it any more.
        _look.SetShaderParameter("hidden", _tap.Works && _phase != Phase.Out && !(_phase == Phase.Through && _time > BodySeconds) ? 1f : 0f);
        _look.SetShaderParameter("planes", new Vector2(camera.Near, camera.Far));
        _look.SetShaderParameter("amount", _phase == Phase.Closing ? 1f - Mathf.SmoothStep(.75f, 1f, _time / CloseSeconds) : Mathf.SmoothStep(0f, .3f, _age));
    }
}
