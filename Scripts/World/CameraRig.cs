using CampCheck.Player;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Benchmark mode: fixed deterministic 360-degree orbit. Interactive mode: third-person follow camera around
/// the player (right-drag orbit, wheel zoom, a physics ray keeps terrain/walls from blocking the view), with
/// the old free-pan behavior kept as a fallback when no player is attached.
/// </summary>
public partial class CameraRig : Node3D
{
    public const float BenchmarkDistance = 60f;
    public const float BenchmarkElevation = 0.36f;
    public const float OrbitPeriodSeconds = 32f;
    public const float FollowDistance = 7.5f;
    public const float FollowMinDistance = 3.2f;
    public const float FollowMaxDistance = 20f;
    public const float FollowElevation = 0.28f;

    private MapFileData _map;
    /// <summary>The heights to stay above. A set gets them with the rest of its zone.</summary>
    internal MapFileData Map { set => _map = value; }
    private readonly bool _benchmarkMode;
    private PlayerController? _follow;
    private Vector3 _target;
    private float _wantedY;
    private float _yaw = 0.42f;
    private float _elevation = FollowElevation;
    private float _distance = FollowDistance;
    internal const float MouseSensitivity = 0.0035f;

    private double _time;
    private bool _dragging;
    private bool _leftDragging;
    public bool MouseRun => _dragging && _leftDragging;
    public bool Steering => _dragging;
    public bool Orbiting => _leftDragging && !_dragging;
    private bool _orbitPending;
    private float _priorPitch;
    public bool RecenterOnForward { get; set; }

    public void OnForwardMovement()
    {
        if (!_orbitPending || _leftDragging || _dragging || _follow == null || _benchmarkMode) return;
        if (RecenterOnForward || FirstPerson)
        {
            _yaw = _follow.FacingYaw - MathF.PI;
            _elevation = _priorPitch;
        }
        _orbitPending = false;
    }
    private bool _mouseCaptured;
    private Vector2 _dragStartMouse;

    public Camera3D Camera { get; }
    public bool BenchmarkMode => _benchmarkMode;
    public Vector3 Target => _target;
    public float Yaw => _yaw;
    public float Elevation => _elevation;
    internal float TiltForTest { set => _elevation = value; }
    public bool IsFollowingPlayer => _follow != null;
    public float Distance => Elsewhere is { } other ? other.Inside ? 0f : _distance : FirstPerson ? 0f : _distance;

    /// <summary>Another place to look at, or to look from, instead of the player.</summary>
    internal (Vector3 At, bool Inside)? Elsewhere
    {
        get => _elsewhere;
        set { bool back = _elsewhere != null && value == null; _elsewhere = value; if (back) Snap(); }
    }
    private (Vector3 At, bool Inside)? _elsewhere;

    private bool _wantsFirst;
    private float _elevationBehind = FollowElevation;
    /// <summary>Through the character's own eyes. Someone dead sees their body from outside.</summary>
    public bool FirstPerson => _wantsFirst && _follow is { IsDead: false };
    /// <summary>Raised when the player changes the view, so that it can be remembered.</summary>
    internal event Action<bool>? ViewChanged;
    /// <summary>The same for the distance.</summary>
    internal event Action<float>? Zoomed;

    /// <summary>Also while the player looks through the character's eyes.</summary>
    internal float DistanceBehind => _distance;

    internal void SetDistance(float meters)
    {
        if (_benchmarkMode || _follow == null || meters == _distance) return;
        _distance = meters;
        UpdateCamera();
    }

    /// <summary>What the camera looks at or from, above the character's feet.</summary>
    internal float PivotHeight => FirstPerson ? _follow!.EyeHeight : PlayerController.PivotHeight;

    internal void SetFirstPerson(bool on, bool byPlayer = false)
    {
        if (_benchmarkMode || on == _wantsFirst) return;
        if (on) (_elevationBehind, _elevation) = (_elevation, 0f);
        else _elevation = _elevationBehind;
        _wantsFirst = on;
        Camera.Near = on ? .05f : .1f;
        Snap();
        if (byPlayer) ViewChanged?.Invoke(on);
    }

    public CameraRig(MapFileData map, Vector3 focus, bool benchmarkMode)
    {
        Name = "CameraRig";
        _map = map;
        _benchmarkMode = benchmarkMode;
        if (benchmarkMode)
        {
            _elevation = BenchmarkElevation;
            _distance = BenchmarkDistance;
        }
        _target = focus + new Vector3(0f, 1.35f, 0f);
        Camera = new Camera3D
        {
            Name = "WorldCamera",
            Fov = 68f,
            Near = 0.1f,
            Far = 1800f,
            Current = true,
            CullMask = 0xFFFFFu & ~WallCulling.HiddenLayer,
        };
        AddChild(Camera);
        UpdateCamera();
    }

    /// <summary>Attach the interactive camera to the player and snap behind it.</summary>
    /// <param name="facing">Where the player looks. Without it both get a usual direction.</param>
    public void Follow(PlayerController player, float? facing = null)
    {
        if (_benchmarkMode) return;
        _follow = player;
        _distance = FollowDistance;
        _elevation = FollowElevation;
        _yaw = facing - MathF.PI ?? .42f;
        // Start with the character facing the same way as the camera so W moves into the view.
        player.SetFacingYaw(_yaw + MathF.PI);
        _target = (player.IsInsideTree() ? player.GlobalPosition : player.Position) + new Vector3(0f, PlayerController.PivotHeight, 0f);
        _wantedY = _target.Y;
        UpdateCamera();
    }

    /// <summary>Goes to the player at once, after a teleport.</summary>
    internal void Snap()
    {
        if (_follow == null) return;
        _target = _follow.GlobalPosition + new Vector3(0f, PivotHeight, 0f);
        _wantedY = _target.Y;
        UpdateCamera();
    }

    /// <summary>The same distance and tilt as another camera, for an arrival from its zone.</summary>
    internal void Match(CameraRig other)
    {
        (_distance, _elevation, RecenterOnForward) = (other._distance, other._elevation, other.RecenterOnForward);
        (_wantsFirst, _elevationBehind, Camera.Near) = (other._wantsFirst, other._elevationBehind, other.Camera.Near);
        Camera.Fov = other.Camera.Fov;
        Snap();
        UpdateCamera();
    }

    public override void _Ready()
    {
        Camera.Current = true;
    }

    public override void _Process(double delta)
    {
        float dt = (float)Math.Min(delta, 0.1);
        if (_benchmarkMode)
        {
            _time += dt;
            _yaw = 0.42f + (float)(_time * Math.Tau / OrbitPeriodSeconds);
            _elevation = BenchmarkElevation;
            _distance = BenchmarkDistance;
            UpdateCamera();
            return;
        }

        if (_follow != null && IsInstanceValid(_follow))
        {
            if (_elsewhere is { } place)
            {
                _target = place.At;
                _follow.HideBody(false);
                UpdateCamera();
                return;
            }
            Vector3 p = _follow.VisualPosition;
            // From outside, the character sways and not the world.
            if (!FirstPerson) p.Y -= _follow.Sway;
            _target.X = p.X;
            _target.Z = p.Z;
            float wantY = p.Y + PivotHeight;
            // Count the player's movement during the frame. Otherwise the distance the camera trails behind in a fall
            // changes with the length of each frame, and the character shakes on screen.
            if (dt > 0f)
            {
                float trail = (wantY - _wantedY) / (14f * dt);
                _target.Y = wantY - trail + (_target.Y - _wantedY + trail) * MathF.Exp(-14f * dt);
            }
            _wantedY = wantY;
            if (MathF.Abs(_target.Y - wantY) < 0.01f) _target.Y = wantY;
            if (FirstPerson)
            {
                // Soft on stairs, but the eyes never leave the head.
                _target.Y = Math.Clamp(_target.Y, wantY - .25f, wantY + .25f);
                // Whatever turns the character turns the view, except while the left button looks around.
                if (!_leftDragging && !_orbitPending) _yaw = _follow.FacingYaw - MathF.PI;
            }
            // The camera of character select looks at the body from outside.
            _follow.HideBody(FirstPerson && GetViewport().GetCamera3D() is not CharacterShot);
            UpdateCamera();
            return;
        }

        Vector3 forward = new(-MathF.Sin(_yaw), 0f, -MathF.Cos(_yaw));
        Vector3 right = new(MathF.Cos(_yaw), 0f, -MathF.Sin(_yaw));
        Vector3 move = Vector3.Zero;
        if (Input.IsPhysicalKeyPressed(Key.W)) move += forward;
        if (Input.IsPhysicalKeyPressed(Key.S)) move -= forward;
        if (Input.IsPhysicalKeyPressed(Key.D)) move += right;
        if (Input.IsPhysicalKeyPressed(Key.A)) move -= right;
        if (move.LengthSquared() > 1e-6f)
        {
            move = move.Normalized();
            bool boost = Input.IsPhysicalKeyPressed(Key.Shift);
            float speed = _distance * 0.85f * (boost ? 2.4f : 1f);
            _target += move * speed * dt;
            float span = MathF.Max(_map.MaxX - _map.MinX, _map.MaxZ - _map.MinZ) * 0.5f + 60f;
            float cx = (_map.MinX + _map.MaxX) * 0.5f;
            float cz = (_map.MinZ + _map.MaxZ) * 0.5f;
            _target.X = Math.Clamp(_target.X, cx - span, cx + span);
            _target.Z = Math.Clamp(_target.Z, cz - span, cz + span);
        }
        float ground = _map.SampleHeight(_target.X, _target.Z, _target.Y - 1.35f);
        _target.Y = Mathf.Lerp(_target.Y, ground + 1.35f, 1f - MathF.Exp(-6f * dt));
        UpdateCamera();
    }

    /// <summary>Turn the camera yaw by a delta; used when A/D turn the character and camera together.</summary>
    public void AddYaw(float deltaYaw)
    {
        if (_benchmarkMode || MathF.Abs(deltaYaw) < 1e-6f) return;
        _yaw += deltaYaw;
        UpdateCamera();
    }

    /// <summary>Stop any mouse drag and put the cursor back where the drag started.</summary>
    public void ReleaseDrag()
    {
        _dragging = false;
        _leftDragging = false;
        _clickPossible = false;
        RestoreMouse();
    }

    // The right button turns the camera, so only a short press that hardly moved the mouse is a click.
    private const float ClickSlack = 8f;
    private const ulong ClickMilliseconds = 400;
    private bool _clickPossible;
    private float _clickTravel;
    private Vector2 _clickAt;
    private ulong _clickTime;
    internal event Action<Vector2>? RightClicked;

    private void UpdateMouseCapture()
    {
        bool want = _dragging || _leftDragging;
        if (want && !_mouseCaptured)
        {
            try { _dragStartMouse = GetViewport().GetMousePosition(); }
            catch { _dragStartMouse = Vector2.Zero; }
            _mouseCaptured = true;
            try { Input.MouseMode = Input.MouseModeEnum.Captured; } catch { }
        }
        else if (!want)
        {
            RestoreMouse();
        }
    }

    private void RestoreMouse()
    {
        if (!_mouseCaptured) return;
        _mouseCaptured = false;
        try
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
            Input.WarpMouse(_dragStartMouse);
        }
        catch
        {
            // Headless test displays have no cursor to restore.
        }
    }

    // Once the world owns a drag the cursor is captured at screen center. A window
    // under that point must not consume the second button or the release.
    public override void _Input(InputEvent e)
    {
        if (e is InputEventMouseButton {Pressed:true} click && GetViewport().GuiGetFocusOwner() is Control focus
            && focus is LineEdit or TextEdit && !focus.GetGlobalRect().HasPoint(click.Position))
            focus.ReleaseFocus();
        // The other buttons of the mouse can be bound to anything.
        if (!_mouseCaptured || e is not (InputEventMouseMotion or InputEventMouseButton { ButtonIndex: not (MouseButton.Middle or MouseButton.Xbutton1 or MouseButton.Xbutton2) })) return;
        _UnhandledInput(e);
        GetViewport().SetInputAsHandled();
    }
    public override void _Notification(int what)
    {
        if(what==NotificationApplicationFocusOut && _mouseCaptured) ReleaseDrag();
    }

    // Whoever runs over a zone line often holds a mouse button. The next zone's camera knows nothing of this drag,
    // so the cursor would stay hidden until the next click.
    public override void _ExitTree() => ReleaseDrag();

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_benchmarkMode) return;
        if (_follow != null && !_follow.InputEnabled && _elsewhere is not { Inside: true })
        {
            if (_dragging || _leftDragging) ReleaseDrag();
            return;
        }
        switch (@event)
        {
            case InputEventMouseButton mb when mb.ButtonIndex == MouseButton.Right:
                _dragging = mb.Pressed;
                if (_dragging)
                {
                    _orbitPending = false;
                    (_clickPossible, _clickTravel, _clickAt, _clickTime) = (!_leftDragging, 0f, mb.Position, Time.GetTicksMsec());
                }
                // Right mouse snaps the character forward, facing the same way as the camera.
                if (_dragging && _follow != null && _elsewhere == null)
                    _follow.SetFacingYaw(_yaw + MathF.PI);
                UpdateMouseCapture();
                if (!_dragging && _clickPossible)
                {
                    _clickPossible = false;
                    if (_clickTravel <= ClickSlack && Time.GetTicksMsec() - _clickTime <= ClickMilliseconds) RightClicked?.Invoke(_clickAt);
                }
                break;
            case InputEventMouseButton mb when mb.ButtonIndex == MouseButton.Left && _follow != null:
                _clickPossible = false;
                // Left-drag turns only the camera; the character keeps its facing.
                _leftDragging = mb.Pressed;
                if(MouseRun && _elsewhere == null) _follow.SetFacingYaw(_yaw + MathF.PI);
                UpdateMouseCapture();
                break;
            case InputEventMouseButton mb when mb.Pressed && mb.ButtonIndex == MouseButton.WheelUp:
                Zoom(0.9f);
                break;
            case InputEventMouseButton mb when mb.Pressed && mb.ButtonIndex == MouseButton.WheelDown:
                Zoom(1.1f);
                break;
            case InputEventMouseMotion motion when _dragging || _leftDragging:
                _clickTravel += motion.Relative.Length();
                float dx = motion.Relative.X * MouseSensitivity;
                if (Orbiting && !_orbitPending && motion.Relative != Vector2.Zero)
                {
                    _priorPitch = _elevation;
                    _orbitPending = true;
                }
                _yaw -= dx;
                // Right-drag turns the camera and snaps the character to camera forward.
                if (_dragging && _follow != null && _elsewhere == null)
                    _follow.SetFacingYaw(_yaw + MathF.PI);
                float minElevation = _follow != null ? -MathF.PI / 2 : 0.06f;
                float maxElevation = _follow != null ? MathF.PI / 2 : 1.35f;
                _elevation = Mathf.Clamp(_elevation + motion.Relative.Y * MouseSensitivity, minElevation, maxElevation);
                UpdateCamera();
                break;
        }
    }

    internal void ZoomForTest(float factor) => Zoom(factor);

    private void Zoom(float factor)
    {
        if (_wantsFirst)
        {
            if (factor > 1f) SetFirstPerson(false, true);
            return;
        }
        if (_follow != null && factor < 1f && _distance <= FollowMinDistance + .01f)
        {
            SetFirstPerson(true, true);
            return;
        }
        float min = _follow != null ? FollowMinDistance : 8f;
        float max = _follow != null ? FollowMaxDistance : 260f;
        _distance = Mathf.Clamp(_distance * factor, min, max);
        UpdateCamera();
        if (_follow != null) Zoomed?.Invoke(_distance);
    }

    private void UpdateCamera()
    {
        float ce = MathF.Cos(_elevation);
        Vector3 offsetDir = new(MathF.Sin(_yaw) * ce, MathF.Sin(_elevation), MathF.Cos(_yaw) * ce);
        Vector3 pivot = _target;
        Vector3 position = pivot + offsetDir * Distance;

        if (_follow is { Phasing: false } && Distance > 0f && IsInsideTree())
        {
            try
            {
                PhysicsDirectSpaceState3D space = GetWorld3D().DirectSpaceState;
                using PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(pivot, position, _follow.CollisionMask);
                query.Exclude = new Godot.Collections.Array<Rid> { _follow.GetRid() };
                query.CollideWithAreas = false;
                query.CollideWithBodies = true;
                Godot.Collections.Dictionary hit = space.IntersectRay(query);
                if (hit.Count > 0)
                {
                    Vector3 hitPosition = hit["position"].AsVector3();
                    // Even a surface closer than the old minimum boom length must stop the camera.
                    float allowed = MathF.Max(0f, pivot.DistanceTo(hitPosition) - 0.35f);
                    position = pivot + offsetDir * MathF.Min(_distance, allowed);
                }
            }
            catch (Exception)
            {
                // Physics space can be briefly unavailable during startup. Retry on the next update.
            }
        }

        // Only the free-pan (no player) camera uses the height grid as a floor. When following a player,
        // the grid's highest surface can be a Kelethin platform or tree canopy above the camera, so clamping
        // to it snapped the camera onto the platform top; the pivot-to-camera ray above handles terrain.
        if (_follow == null)
        {
            float ground = _map.SampleHeight(position.X, position.Z, _target.Y - 1.35f);
            if (position.Y < ground + 0.6f) position.Y = ground + 0.6f;
        }
        Vector3 dir = _target - position;
        if (dir.LengthSquared() < 1e-6f) dir = Vector3.Forward;
        Camera.Position = position;
        // Preserve yaw even at vertical pitch, where LookingAt has no unique up direction.
        Camera.Basis = _follow != null
            ? new Basis(Vector3.Up, _yaw) * new Basis(Vector3.Right, -_elevation)
            : Basis.LookingAt(dir.Normalized(), Vector3.Up);
    }
}
