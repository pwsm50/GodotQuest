using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Third-person player character. Uses the same normalized human avatar as near mobs, moves a capsule
/// CharacterBody3D on the zone's triangle collision, and adds jump, step-up, fall rescue and zone bounds.
/// Input is polled per physics tick; tests can inject a deterministic input override.
/// </summary>
public partial class PlayerController : CharacterBody3D
{
    public const float RunSpeed = 5.6f;
    public const float WalkSpeed = 2.2f;
    public const float JumpHeightMeters = 1.2f;
    public const float Gravity = 24f;
    public const float StepHeight = 1.0f;
    public const float CapsuleRadius = 0.36f;
    public const float CapsuleHeight = 1.8f;
    public const float PivotHeight = 1.55f;
    public const float FallRescueDepth = 25f;
    public const float SafeRecordInterval = 0.2f;
    public const float AirSteerAcceleration = 12f;

    public static readonly float JumpSpeed = MathF.Sqrt(2f * Gravity * JumpHeightMeters);

    private readonly MapFileData _map;
    private readonly BoundsDto _bounds;
    private readonly CameraRig _camera;
    private readonly Node3D _modelRoot;
    private readonly List<AnimationPlayer> _animPlayers = new();
    private readonly KinematicCollision3D _stepCollision = new();
    private readonly string? _idleClip;
    private readonly string? _walkClip;
    private readonly string? _runClip;
    private readonly float _modelScale;
    private readonly float _visualHeight;

    private Vector3 _lastSafe;
    private float _safeTimer;
    private bool _jumpWasHeld;
    private string? _currentClip;
    private float _currentSpeedScale = 1f;
    private bool _testInput;
    private Vector2 _testMove;
    private bool _testJumpHeld;
    private bool _testWalk;

    public float FacingYaw { get; private set; }
    public float VisualHeightMeters => _visualHeight;
    public float ModelScale => _modelScale;
    public string IdleClip => _idleClip ?? "";
    public string WalkClip => _walkClip ?? "";
    public string RunClip => _runClip ?? "";
    public int AnimationPlayerCount => _animPlayers.Count;
    public int FallRescueCount { get; private set; }
    public bool IsGrounded => IsOnFloor();
    public Vector3 LastSafePosition => _lastSafe;
    public bool HasMoveClip => _walkClip != null || _runClip != null;

    public PlayerController(ZoneCacheMeta meta, MapFileData map, NearMobTemplate template, CameraRig camera, Vector3 spawn, float facingYaw)
    {
        Name = "Player";
        _map = map;
        _bounds = meta.Bounds;
        _camera = camera;

        CollisionLayer = 2;
        CollisionMask = 1;
        FloorMaxAngle = Mathf.DegToRad(46f);
        FloorSnapLength = 0.35f;
        FloorStopOnSlope = true;
        FloorBlockOnWall = true;
        SlideOnCeiling = true;
        MaxSlides = 6;
        SafeMargin = 0.02f;
        MotionMode = MotionModeEnum.Grounded;

        var collision = new CollisionShape3D
        {
            Name = "PlayerCapsule",
            Shape = new CapsuleShape3D { Radius = CapsuleRadius, Height = CapsuleHeight },
            Position = new Vector3(0f, CapsuleHeight * 0.5f, 0f),
        };
        AddChild(collision);

        // Same normalization as near mobs: match the converter's visual height and put the feet at y = 0.
        _visualHeight = meta.Mob.HeightMeters > 0.05f ? meta.Mob.HeightMeters : 1.8f;
        _modelScale = template.RestHeight > 1e-3f
            ? _visualHeight / template.RestHeight
            : (meta.UnitScale > 1e-4f ? meta.UnitScale : 0.27f);
        float modelYOffset = template.RestHeight > 1e-3f
            ? -template.RestMinY * _modelScale
            : -meta.Mob.MinYSourceUnits * meta.UnitScale;

        FacingYaw = facingYaw;
        _modelRoot = new Node3D
        {
            Name = "PlayerModel",
            Scale = Vector3.One * _modelScale,
            Position = new Vector3(0f, modelYOffset, 0f),
            Rotation = new Vector3(0f, FacingYaw, 0f),
        };
        AddChild(_modelRoot);
        Node avatar = template.Template.Duplicate();
        _modelRoot.AddChild(avatar);

        string? idle = null, walk = null, run = null;
        foreach (AnimationPlayer player in NearMobTemplate.FindAll<AnimationPlayer>(avatar))
        {
            _animPlayers.Add(player);
            string? pIdle = NearMobTemplate.PickClip(player, MobClipKind.Idle, out _);
            string? pWalk = NearMobTemplate.PickClip(player, MobClipKind.Walk, out _);
            string? pRun = NearMobTemplate.PickClip(player, MobClipKind.Run, out _);
            if (pWalk == pIdle) pWalk = null;
            if (pRun == pIdle || pRun == pWalk) pRun = null;
            idle ??= pIdle;
            walk ??= pWalk;
            run ??= pRun;

            foreach (string? clip in new[] { pIdle, pWalk, pRun })
            {
                if (clip == null) continue;
                Animation? anim = player.GetAnimation(clip);
                if (anim != null) anim.LoopMode = Animation.LoopModeEnum.Linear;
            }
        }
        _idleClip = idle;
        _walkClip = walk;
        _runClip = run;

        Position = spawn;
        _lastSafe = spawn;
        PlayClip(idle, 1f, force: true);
    }

    public override void _Ready()
    {
        GD.Print($"CAMP_CHECK_PLAYER_READY spawn=({GlobalPosition.X:0.00}, {GlobalPosition.Y:0.00}, {GlobalPosition.Z:0.00}) " +
                 $"height={_visualHeight:0.00}m modelScale={_modelScale:0.0000} " +
                 $"clips=[idle:{_idleClip ?? "none"}, walk:{_walkClip ?? "none"}, run:{_runClip ?? "none"}] " +
                 $"players={_animPlayers.Count} radius={CapsuleRadius:0.00} step={StepHeight:0.00}m run={RunSpeed:0.0}m/s jump={JumpHeightMeters:0.00}m");
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)Math.Min(delta, 1.0 / 30.0);
        if (dt <= 0f) return;

        Vector2 moveInput;
        bool jumpHeld, walk;
        if (_testInput)
        {
            moveInput = _testMove;
            jumpHeld = _testJumpHeld;
            walk = _testWalk;
        }
        else
        {
            moveInput = Vector2.Zero;
            if (Input.IsPhysicalKeyPressed(Key.W)) moveInput.Y += 1f;
            if (Input.IsPhysicalKeyPressed(Key.S)) moveInput.Y -= 1f;
            if (Input.IsPhysicalKeyPressed(Key.D)) moveInput.X += 1f;
            if (Input.IsPhysicalKeyPressed(Key.A)) moveInput.X -= 1f;
            jumpHeld = Input.IsPhysicalKeyPressed(Key.Space);
            walk = Input.IsPhysicalKeyPressed(Key.Shift);
        }

        // Camera-relative movement: W moves along the camera's horizontal forward direction.
        Vector3 forward = new(-MathF.Sin(_camera.Yaw), 0f, -MathF.Cos(_camera.Yaw));
        Vector3 right = new(MathF.Cos(_camera.Yaw), 0f, -MathF.Sin(_camera.Yaw));
        Vector3 wishDir = forward * moveInput.Y + right * moveInput.X;
        if (wishDir.LengthSquared() > 1f) wishDir = wishDir.Normalized();
        if (wishDir.LengthSquared() < 1e-6f) wishDir = Vector3.Zero;

        bool grounded = IsOnFloor();
        float speed = walk ? WalkSpeed : RunSpeed;
        Vector3 horizontalBefore;

        if (grounded)
        {
            horizontalBefore = wishDir * speed;
            if (wishDir.LengthSquared() > 1e-6f)
            {
                float targetYaw = MathF.Atan2(wishDir.X, wishDir.Z);
                FacingYaw = Mathf.LerpAngle(FacingYaw, targetYaw, 1f - MathF.Exp(-16f * dt));
                _modelRoot.Rotation = new Vector3(0f, FacingYaw, 0f);
            }
            Velocity = new Vector3(horizontalBefore.X, Velocity.Y > 0f ? Velocity.Y : 0f, horizontalBefore.Z);
        }
        else
        {
            Vector3 horizontal = new(Velocity.X, 0f, Velocity.Z);
            if (wishDir.LengthSquared() > 1e-6f)
                horizontal = horizontal.MoveToward(wishDir * speed, AirSteerAcceleration * dt);
            horizontalBefore = horizontal;
            Velocity = new Vector3(horizontal.X, Velocity.Y, horizontal.Z);
        }

        bool jumpPressed = jumpHeld && !_jumpWasHeld;
        _jumpWasHeld = jumpHeld;
        if (jumpPressed && grounded)
        {
            Velocity = new Vector3(Velocity.X, JumpSpeed, Velocity.Z);
            grounded = false;
        }
        if (!grounded)
            Velocity = new Vector3(Velocity.X, Velocity.Y - Gravity * dt, Velocity.Z);
        else if (Velocity.Y < 0f)
            Velocity = new Vector3(Velocity.X, 0f, Velocity.Z);

        Vector3 before = GlobalPosition;
        MoveAndSlide();

        // CharacterBody3D does not climb steps on its own. If horizontal movement was blocked while grounded,
        // test lifting by StepHeight, moving forward, then dropping onto a walkable surface.
        if ((IsOnFloor() || grounded) && wishDir.LengthSquared() > 1e-6f && !jumpPressed)
        {
            Vector3 stepMotion = new(horizontalBefore.X * dt, 0f, horizontalBefore.Z * dt);
            float wanted = new Vector2(stepMotion.X, stepMotion.Z).Length();
            float actual = new Vector2(GlobalPosition.X - before.X, GlobalPosition.Z - before.Z).Length();
            bool blocked = wanted > 0.004f && actual < wanted * 0.7f;
            if (!blocked && wanted > 0.004f)
            {
                // Head-on movement stops short; a diagonal approach may slide along the step instead.
                for (int i = 0; i < GetSlideCollisionCount(); i++)
                {
                    if (GetSlideCollision(i).GetNormal().Y < MathF.Cos(FloorMaxAngle))
                    {
                        blocked = true;
                        break;
                    }
                }
            }
            if (blocked && TryStepUp(stepMotion))
                Velocity = new Vector3(horizontalBefore.X, 0f, horizontalBefore.Z);
        }

        Vector3 actualDelta = GlobalPosition - before;
        float planarSpeed = new Vector2(actualDelta.X, actualDelta.Z).Length() / dt;
        UpdateAnimation(planarSpeed, IsOnFloor());

        if (GlobalPosition.Y < _lastSafe.Y - FallRescueDepth ||
            GlobalPosition.Y < _map.MinHeight - FallRescueDepth ||
            OutsideBounds(GlobalPosition))
        {
            Rescue();
        }
        else if (IsOnFloor())
        {
            _safeTimer += dt;
            if (_safeTimer >= SafeRecordInterval)
            {
                _lastSafe = GlobalPosition;
                _safeTimer = 0f;
            }
        }
        else
        {
            _safeTimer = 0f;
        }
    }

    private bool TryStepUp(Vector3 horizontalMotion)
    {
        Transform3D start = GlobalTransform;
        Vector3 upMotion = Vector3.Up * (StepHeight + 0.05f);
        if (TestMove(start, upMotion)) return false;

        // Move at least one capsule radius forward while raised. On a frame-sized step the capsule only
        // grazes the step's edge otherwise, and the downward test lands on the edge instead of the top.
        float probeLength = MathF.Max(horizontalMotion.Length(), CapsuleRadius + 0.06f);
        Vector3 forwardMotion = horizontalMotion.LengthSquared() > 1e-12f
            ? horizontalMotion.Normalized() * probeLength
            : Vector3.Zero;
        if (forwardMotion.LengthSquared() < 1e-8f) return false;

        Transform3D raised = start;
        raised.Origin += upMotion;
        if (TestMove(raised, forwardMotion)) return false;

        Transform3D over = raised;
        over.Origin += forwardMotion;
        Vector3 downMotion = Vector3.Down * (StepHeight + 0.2f);
        if (!TestMove(over, downMotion, _stepCollision)) return false;
        if (_stepCollision.GetNormal().Y < MathF.Cos(FloorMaxAngle)) return false;

        // GetTravel() is a Vector3 (the motion actually applied before the hit), not a distance.
        Vector3 landing = over.Origin + _stepCollision.GetTravel();
        GlobalPosition = landing + Vector3.Up * 0.02f;
        return true;
    }

    private bool OutsideBounds(Vector3 position)
    {
        const float margin = 3f;
        return position.X < _bounds.MinX - margin || position.X > _bounds.MaxX + margin ||
               position.Z < _bounds.MinZ - margin || position.Z > _bounds.MaxZ + margin;
    }

    private void Rescue()
    {
        FallRescueCount++;
        GlobalPosition = _lastSafe + Vector3.Up * 0.05f;
        Velocity = Vector3.Zero;
        _safeTimer = 0f;
        GD.Print($"Camp Check player: fall rescue #{FallRescueCount} -> ({_lastSafe.X:0.0}, {_lastSafe.Y:0.0}, {_lastSafe.Z:0.0})");
    }

    private void UpdateAnimation(float planarSpeed, bool grounded)
    {
        string? want;
        float speedScale = 1f;
        if (!grounded || planarSpeed < 0.25f)
        {
            want = _idleClip ?? _walkClip ?? _runClip;
        }
        else if (planarSpeed <= WalkSpeed + 0.25f)
        {
            want = _walkClip ?? _runClip ?? _idleClip;
        }
        else
        {
            want = _runClip ?? _walkClip ?? _idleClip;
            if (_runClip == null && _walkClip != null) speedScale = 1.35f;
        }
        if (want == null) return;
        PlayClip(want, speedScale, force: false);
    }

    private void PlayClip(string? clip, float speedScale, bool force)
    {
        if (clip == null || _animPlayers.Count == 0) return;
        if (!force && clip == _currentClip && MathF.Abs(speedScale - _currentSpeedScale) < 0.01f) return;
        bool first = true;
        foreach (AnimationPlayer player in _animPlayers)
        {
            if (!player.HasAnimation(clip)) continue;
            player.SpeedScale = speedScale;
            if (first)
            {
                player.Play(clip, force ? -1 : 0.12);
                first = false;
            }
            else
            {
                player.Play(clip);
            }
        }
        if (!first) return;
        _currentClip = clip;
        _currentSpeedScale = speedScale;
    }

    /// <summary>Deterministic input for headless tests. Move is (strafe right, forward) relative to the camera.</summary>
    public void SetTestInput(Vector2 move, bool jumpHeld = false, bool walk = false)
    {
        _testInput = true;
        _testMove = move;
        _testJumpHeld = jumpHeld;
        _testWalk = walk;
    }

    public void ClearTestInput()
    {
        _testInput = false;
        _testMove = Vector2.Zero;
        _testJumpHeld = false;
        _testWalk = false;
        _jumpWasHeld = false;
    }

    public void TeleportTo(Vector3 position)
    {
        GlobalPosition = position;
        Velocity = Vector3.Zero;
        _lastSafe = position;
        _safeTimer = 0f;
    }
}
