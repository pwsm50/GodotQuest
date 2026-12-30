using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Third-person player character. Uses the same normalized human avatar as near mobs, moves a capsule
/// CharacterBody3D on the zone's triangle collision, and adds jump, step-up, fall rescue, zone bounds and a
/// complete EQ animation state machine (idle, walk, run, swim, cast, sit, crouch, turn, attack, ranged, hit,
/// death and socials). Input is polled per physics tick; tests can inject a deterministic input override.
/// </summary>
public partial class PlayerController : CharacterBody3D
{
    /// <summary>The ground, doors and lifts, and the hulls of ships.</summary>
    internal const uint Solids = 1 | CampCheck.World.ZoneDoors.SolidLayer | Ferries.HullLayer;

    public const float RunSpeed = 5.6f;
    public const float WalkSpeed = 2.2f;
    public const float SwimSpeedFactor = 0.7f;
    /// <summary>Lava is thicker than water, and drags at the legs of someone wading too.</summary>
    public const float LavaSwimSpeedFactor = 0.5f, LavaWadeSpeedFactor = 0.75f;
    /// <summary>The fastest anyone sinks after a fall. It keeps every plunge to a few metres, whatever the height.</summary>
    private const float PlungeSpeed = 9f;
    /// <summary>How fast a levitating player sinks. No source gives a number, so it is set by feel.</summary>
    private const float LevitateSinkSpeed = 1f;
    /// <summary>How gently the sinking begins, off an edge or after a jump.</summary>
    private const float LevitateSinkStart = 2f;
    private const float LevitateRiseSpeed = 2f;
    /// <summary>They jump as high as ever, but take their time about it.</summary>
    private const float LevitateGravity = 8f;
    /// <summary>How fast levitation catches somebody who was already falling.</summary>
    private const float LevitateCatch = 60f;
    /// <summary>The share of the way to the wanted speed each second. They glide off and glide on for about a meter after the key is let go.</summary>
    private const float LevitateGlide = 6f;
    /// <summary>EverQuest's own height, 5.25 units, whatever the race.</summary>
    public const float JumpHeightMeters = 1.6f;
    /// <summary>How far above the feet a ledge can be at the top of a jump and still be reached.</summary>
    public const float LedgeReach = 0.6f;
    private const float LedgeSpeed = 4f;
    /// <summary>How far over the water an edge can be for a swimmer to get onto it. The same for every race.</summary>
    internal const float OutOfWaterReach = 1f;
    public const float Gravity = 24f;
    /// <summary>Falling gets no faster than this, after about 19 m. Set by feel: no source gives a number.</summary>
    public const float MaxFallSpeed = 30f;
    public const float StepHeight = 1.0f;
    private const float MaxSlopeDegrees = 80f;
    internal const float FullSpeedDegrees = 65f;
    public const float CapsuleRadius = 0.36f;
    public const float CapsuleHeight = 1.8f;
    public const float PivotHeight = 1.76f;
    /// <summary>
    /// How much of the character's height bumps into walls and ceilings. EverQuest's body is lower than the model as well,
    /// three quarters of it, which is how tall races get through its doors.
    /// </summary>
    private const float BodyShare = 0.88f;
    public const float SafeRecordInterval = 0.2f;
    public const float AirSteerAcceleration = 12f;

    /// <summary>
    /// EQ/OpenEQ character models face local +X. FacingYaw uses the +Z convention: forward is
    /// (sin yaw, 0, cos yaw), the same heading that legacy Atan2(dx, dz) input produces, so the model
    /// is rotated by FacingYaw - 90 degrees to point its +X front along that forward vector.
    /// </summary>
    public const float ModelFacingOffsetYaw = -MathF.PI * 0.5f;

    /// <summary>The pace of the swimming clip where it also has to serve for treading water.</summary>
    internal const float SwimIdleRate = .6f;
    public const float TurnAnimationSeconds = 0.22f;
    /// <summary>Turning on the spot is never slower than this, however wide the circle is.</summary>
    public const float TurnRateRadiansPerSecond = 2.8f;
    public const int MinTurnRadius = 1, MaxTurnRadius = 100, DefaultTurnRadius = 11;

    /// <summary>The circle that a runner without any haste makes at this setting: 0.25 m at 1, and twice as wide every 10 steps, up to 250 m.</summary>
    internal static float TurnRadiusMeters(int setting)
        => .25f * MathF.Pow(1000f, (Math.Clamp(setting, MinTurnRadius, MaxTurnRadius) - MinTurnRadius) / (float)(MaxTurnRadius - MinTurnRadius));

    internal static string TurnRadiusText(int setting)
    {
        float r = TurnRadiusMeters(setting);
        return $"{setting}  ({(r < 10f ? $"{r:0.0}" : $"{r:0}")} m)";
    }

    /// <summary>Radians per second while a turn key is down. It does not depend on the speed, so a key press turns as far on foot, in the water and on a mount.</summary>
    internal static float TurnRate(int setting, bool moves)
    {
        float rate = RunSpeed / TurnRadiusMeters(setting);
        return moves ? rate : MathF.Max(rate, TurnRateRadiansPerSecond);
    }

    /// <summary>The player's own setting from 1 to 100.</summary>
    internal int TurnRadius { get; set; } = DefaultTurnRadius;
    /// <summary>How fast walk/run clips play, for everyone; the real movement speed is applied on top.</summary>
    public const float AnimationSpeedMultiplier = 1.90f;
    /// <summary>Fall animation only shows after dropping this far below the airborne apex (a jump stays in Jump).</summary>
    public const float FallAnimationDropMeters = 2.0f;

    /// <summary>Part of the running speed kept in the water. Rises with the Swimming skill.</summary>
    internal float SwimFactor { get; set; } = SwimSpeedFactor;
    /// <summary>From nothing to one: how far drink pulls the character off their way.</summary>
    internal float Stagger { get; set; }
    private double _swayClock;
    /// <summary>The head is well below the surface.</summary>
    internal bool IsUnderWater => _swimming && Water?.Contains(GlobalPosition + Vector3.Up * _visualHeight * .85f) == true;
    /// <summary>They came down on solid ground, so many metres below the highest point since they last had some hold.</summary>
    internal event Action<float>? Landed;
    private bool _falling, _fallCounts;
    private float _fallTop;

    /// <summary>Whoever is put into the air by something other than their own feet, such as an arrival in a zone, lands softly.</summary>
    private void ForgetFall() => (_falling, _fallCounts) = (false, false);

    private void WatchFall()
    {
        if (_swimming || _ladder != null || Flying || DebugMovement || IsLevitating || _dead) { (_falling, _fallCounts) = (false, true); return; }
        if (!IsGrounded)
        {
            _fallTop = _falling ? MathF.Max(_fallTop, GlobalPosition.Y) : GlobalPosition.Y;
            _falling = true;
            return;
        }
        float drop = _falling && _fallCounts ? _fallTop - GlobalPosition.Y : 0f;
        (_falling, _fallCounts) = (false, true);
        if (drop > 0f) Landed?.Invoke(drop);
    }

    public static readonly float JumpSpeed = MathF.Sqrt(2f * Gravity * JumpHeightMeters);
    private static readonly float LevitateJumpSpeed = MathF.Sqrt(2f * LevitateGravity * JumpHeightMeters);

    private readonly float _lowestCollisionY;
    private readonly CameraRig _camera;
    private readonly Node3D _modelRoot;
    private readonly CollisionShape3D _collisionShape;
    private readonly List<AnimationPlayer> _animPlayers = new();
    private readonly Dictionary<AvatarAnimState, string> _clips = new();
    private readonly KinematicCollision3D _stepCollision = new();
    private readonly NearMobTemplate _ownLook;
    private float _ownSize;
    private string _modelCode = "";
    private float _modelSole;
    private float _modelHeight;
    private float _raceSize;
    private string? _idleClip;
    private string? _walkClip;
    private string? _runClip;

    private float _modelScale;
    private float _visualHeight;
    private float _capsuleHeightMeters;
    private float _capsuleRadiusMeters;

    private Vector3 _lastSafe;
    private float _safeTimer;
    private bool _jumpWasHeld;
    private string? _currentClip;
    // The state under a swing, flinch or emote.
    private AvatarAnimState _baseState = AvatarAnimState.Idle;
    private float _baseSeconds;
    private float _currentSpeedScale = 1f;
    private AvatarAnimState _currentState = AvatarAnimState.Idle;
    private AvatarAnimState? _forcedState;
    private AvatarAnimState? _oneShotState;
    private float _oneShotRemaining;
    private bool _swimming;
    private bool _sitting;
    private bool _lying, _keysWereDown;
    /// <summary>The player presses a movement key while lying on the ground.</summary>
    internal event Action? WantsToStand;
    internal bool IsLying => _lying;
    private bool _crouching;
    private bool _inCombat;
    private bool _dead;
    private float _turnAnimRemaining;
    private bool _testInput;
    private Vector2 _testMove;
    private bool _testJumpHeld;
    private bool _testWalk;
    private bool _airborne;
    private float _apexY;
    private string? _jumpAcrossClip;
    private string? _jumpInPlaceClip;
    private float _lastPlanarSpeed;
    private Vector3 _stepFrom, _stepTo;
    private ulong _stepFrame;
    private float _modelLift;

    public float FacingYaw { get; private set; }
    public float CurrentAnimationSpeedScale => _currentSpeedScale;
    public float VisualHeightMeters => _visualHeight;
    public float ModelScale => _modelScale;
    public float CapsuleHeightMeters => _capsuleHeightMeters;
    public float CapsuleRadiusMeters => _capsuleRadiusMeters;
    public string IdleClip => _idleClip ?? "";
    public string WalkClip => _walkClip ?? "";
    public string RunClip => _runClip ?? "";
    public int AnimationPlayerCount => _animPlayers.Count;
    public int FallRescueCount { get; private set; }
    // MoveAndSlide retains its last floor contact while noclip bypasses physics.
    private bool _phased;
    public bool IsGrounded => !_phased && _ladder == null && IsOnFloor();
    public Vector3 LastSafePosition => _lastSafe;

    /// <summary>
    /// Where to draw the character this frame. The body moves in physics steps, 60 a second, and the screen usually
    /// refreshes at another rate, so this runs from the previous step to the last one. Rules use GlobalPosition.
    /// </summary>
    public Vector3 VisualPosition
    {
        get
        {
            var floor = FloorPosition;
            floor.Y += _waves.Lift;
            if (_hover.Offset <= 0f) return floor;
            // The height they float at changes once a frame. Whoever asks before that must not see the jump of a step below them.
            float still = _hoverFloor + _waves.Lift, under = MathF.Abs(floor.Y - still) < 1.5f ? still : floor.Y;
            return floor with { Y = under + _hover.Offset + Sway };
        }
    }

    /// <summary>The same without levitation: the place on the ground or the water that they float above.</summary>
    internal Vector3 FloorPosition
    {
        get
        {
            var at = GlobalPosition;
            // Put somewhere else since the last step, or no longer stepping.
            if (at != _stepTo || Engine.GetPhysicsFrames() - _stepFrame > 1) return at;
            return _stepFrom.Lerp(at, Math.Clamp((float)Engine.GetPhysicsInterpolationFraction(), 0f, 1f));
        }
    }

    /// <summary>The waves of this zone, and how far the deck below the player is above its place on calm water. Both only change where they are drawn.</summary>
    internal Sea? Sea { get; set; }
    internal Func<Vector3, float>? DeckLift { get; set; }
    private WaveRide _waves;
    /// <summary>How far the waves hold them above the calm water now.</summary>
    internal float WaveLift => _waves.Lift;

    private void RideWaves(float dt)
    {
        var at = FloorPosition;
        if (IsAboard && DeckLift != null) _waves.Step(WaveRide.On.Deck, DeckLift(at), dt);
        else if (Sea != null && (_swimming || IsLevitating && !_dead && !IsGrounded && Submerged(-.15f))) _waves.Step(WaveRide.On.Water, Sea.LiftOf(at), dt);
        else _waves.Step(WaveRide.On.Land, 0f, dt);
    }

    private readonly Hover _hover = new();
    private double _swayTime;
    private float _hoverRoom, _hoverFloor;
    /// <summary>In the air by a jump or a throw, which takes the height they float at along.</summary>
    private bool _leaping;
    /// <summary>How far above the floor levitation holds them now, without the sway.</summary>
    internal float HoverMeters => _hover.Offset;
    internal float Sway => Hover.Sway(_swayTime, _hover.Ease);

    /// <summary>How high they can float here and a few steps ahead, so that nobody puts their head through a lintel.</summary>
    private float HoverRoom()
    {
        if (!IsLevitating || _dead || _lying || _swimming || _ladder != null || Flying) return 0f;
        // The head is above the part of the body that bumps into things.
        float head = MathF.Max(0f, _visualHeight - _capsuleHeightMeters), reach = Hover.Height + head;
        var from = GlobalTransform;
        float Above() => Math.Clamp((TestMove(from, Vector3.Up * reach, _roof) ? _roof.GetTravel().Y : reach) - head, 0f, Hover.Height);
        float room = Above();
        var ahead = new Vector3(Velocity.X, 0f, Velocity.Z) * .6f;
        if (ahead.LengthSquared() < .01f) return room;
        // Whether something hangs in the way of the head, and what room there is below it.
        if (!TestMove(from.Translated(Vector3.Up * (room + head)), ahead, _roof)) return room;
        ahead = _roof.GetTravel() + ahead.Normalized() * .4f;
        from.Origin += Vector3.Up * .05f;
        from.Origin += TestMove(from, ahead, _roof) ? _roof.GetTravel() * .9f : ahead;
        return MathF.Min(room, Above());
    }

    private readonly KinematicCollision3D _roof = new();

    public override void _Process(double delta)
    {
        _swayTime += delta;
        _hoverFloor = FloorPosition.Y;
        RideWaves((float)delta);
        _hover.Step(_hoverFloor, _hoverRoom, (float)delta, _leaping);
        bool swims = _baseState is AvatarAnimState.Swim or AvatarAnimState.SwimIdle;
        _eyes = Mathf.MoveToward(_eyes, _sitting ? .5f : _crouching ? .62f : .9f, (float)delta * 1.4f);
        _tilt.Step(swims ? _swimShape : null, _swum, _atSurface, _onBed, (float)delta);
        Aim();
        TickMount();
        _modelRoot.Position = VisualPosition - GlobalPosition + Vector3.Up * _modelLift + _seat.Rotated(Vector3.Up, FacingYaw + ModelFacingOffsetYaw)
            + _tilt.Shift(_swimShape, _modelLift, _modelScale).Rotated(Vector3.Up, FacingYaw + ModelFacingOffsetYaw);
    }

    private float _eyes = .9f;
    /// <summary>How high the eyes are above the feet. They go down with a crouch or a seat.</summary>
    internal float EyeHeight => _visualHeight * _eyes + _seat.Y;

    // What was changed on each part to hide it, so that it can be put back.
    private readonly Dictionary<GeometryInstance3D, (GeometryInstance3D.ShadowCastingSetting Shadow, float From)> _hidden = new();
    private float _hideWait;
    internal bool IsBodyHidden => _hidden.Count > 0;

    /// <summary>Takes the body and everything it wears out of the first-person view. Its shadow stays.</summary>
    internal void HideBody(bool hide)
    {
        if (!hide)
        {
            foreach (var (part, was) in _hidden)
                if (IsInstanceValid(part)) (part.CastShadow, part.VisibilityRangeBegin) = was;
            _hidden.Clear();
            _hideWait = 0f;
            return;
        }
        // Now and then again, for whatever was put on since.
        if ((_hideWait -= (float)GetProcessDeltaTime()) > 0f) return;
        _hideWait = .1f;
        foreach (var gone in _hidden.Keys.Where(part => !IsInstanceValid(part)).ToList()) _hidden.Remove(gone);
        foreach (var part in NearMobTemplate.FindAll<GeometryInstance3D>(_modelRoot))
        {
            if (!_hidden.TryAdd(part, (part.CastShadow, part.VisibilityRangeBegin))) continue;
            // What casts no shadow, such as a flame, is drawn only from so far away that nobody sees it.
            if (part.CastShadow == GeometryInstance3D.ShadowCastingSetting.Off) part.VisibilityRangeBegin = 1e5f;
            else part.CastShadow = GeometryInstance3D.ShadowCastingSetting.ShadowsOnly;
        }
    }

    private readonly SwimTilt _tilt = new();
    private SwimShape _swimShape = null!;
    /// <summary>The way they swim, without sinking after a fall.</summary>
    private Vector3 _swum;
    private bool _atSurface, _onBed, _plunging;
    /// <summary>From the end of a swim until the feet reach the bottom, which is no jump.</summary>
    private bool _touchingDown;
    /// <summary>How far the body is tipped in the water, in radians with the nose up.</summary>
    internal float SwimPitch => _tilt.Pitch;
    internal float TreadPitch => _swimShape.RestPitch;

    private void Aim() => _modelRoot.Rotation = new Vector3(0f, BodyYaw + ModelFacingOffsetYaw, _tilt.Pitch);
    public bool HasMoveClip => _walkClip != null || _runClip != null;
    public AvatarAnimState CurrentState => _currentState;
    public string CurrentClip => Shot?.Clip ?? _currentClip ?? "";
    public bool IsDead => _dead;
    public bool IsSwimming => _swimming;
    /// <summary>True while a swing, flinch or cast gesture is playing.</summary>
    public bool InOneShot => _oneShotState.HasValue;
    internal ZoneRegions? Water { get; set; }
    /// <summary>The same volumes, also in a zone without water or lava to swim in.</summary>
    internal ZoneRegions? Regions { get; set; }
    private readonly KinematicCollision3D _footing = new();

    /// <summary>Whether the bottom is close enough to stand on with the head well clear of the water.</summary>
    private bool CanStand(bool grounded)
        => grounded || TestMove(GlobalTransform, Vector3.Down * _visualHeight * .5f, _footing) && !Submerged(.6f, _footing.GetTravel().Y);

    // Swimming starts with the water at the chest and ends well below that, so the edge does not flicker
    // and a swimmer lies near the surface.
    private bool Submerged(float bodyFraction, float lift = 0f)
        => Regions?.Carries(GlobalPosition + Vector3.Up * (_visualHeight * bodyFraction + lift)) == true;
    /// <summary>Whether the feet are in lava or a wall of fire. A levitating character floats just above lava.</summary>
    internal bool IsBurning => !Flying && Regions?.Burns(GlobalPosition + Vector3.Up * _visualHeight * .1f) == true;
    private bool LavaAt(float bodyFraction) => Regions?.CarriesAndBurns(GlobalPosition + Vector3.Up * _visualHeight * bodyFraction) == true;
    /// <summary>Overlay that plays a bard's instrument over the walk, run or stand; null when the rig cannot split.</summary>
    public ClipLayer? Instrument { get; private set; }
    /// <summary>Swings, flinches and emotes, over the walk or run.</summary>
    public ClipLayer? Shot { get; private set; }
    public GaitBlend? Gait { get; private set; }

    public bool IsSitting => _sitting;
    public bool IsCrouching => _crouching;
    public bool InCombat => _inCombat;
    public int AvailableClipCount => _clips.Count;
    public IReadOnlyDictionary<AvatarAnimState, string> Clips => _clips;

    /// <summary>World-space direction the visible avatar faces (model local +X after the facing offset).</summary>
    /// <summary>When false, WASD/Space/Shift input is ignored (menus, UI edit mode, stun/mez).</summary>
    public bool InputEnabled { get; set; } = true;
    /// <summary>Runs this way whatever the player does, as in fear. Null leaves them in control.</summary>
    internal Vector3? DrivenDirection { get; set; }
    /// <summary>Runs ahead without a key, until the player moves forward or back themselves.</summary>
    internal bool Autorun { get; set; }
    /// <summary>Where <c>/follow</c> leads. The player keeps it up while they type, and any step of their own ends it.</summary>
    internal FollowStep? Following { get; set; }
    /// <summary>Whether they can go on by themselves. Typing does not stop them, as a stun or root does.</summary>
    internal bool GoesOn { get; set; } = true;
    /// <summary>The player has moved by themselves again.</summary>
    internal event Action? TookOver;
    private const float FollowTurnRate = 9f;
    private bool _drove, _strayed;

    /// <param name="Way">Level and one long, or zero to wait.</param>
    /// <param name="Rise">1 to swim up, -1 to swim down.</param>
    internal readonly record struct FollowStep(Vector3 Way, int Rise);
    private Vector3? _launch;

    /// <summary>Current run speed from the character sheet (buffs such as Selo's/SoW raise this).</summary>
    public bool DebugMovement { get; private set; }
    public bool Flying { get; private set; }
    public bool Phasing => Flying && !_dead;
    public float DebugSpeed { get; set; } = 18f;
    private double _spaceWindow;

    public void SetDebugMovement(bool enabled, bool flight)
    {
        DebugMovement = enabled;
        Flying = enabled && flight;
        _spaceWindow = 0;
        if (Flying || !enabled) Velocity = Vector3.Zero;
    }

    private Game.Guarded _moveSpeed = Game.Guarded.Of(RunSpeed);
    public float MoveSpeedMetersPerSecond { get => _moveSpeed.GetFloat("Run speed"); set => _moveSpeed.SetFloat(value); }

    /// <summary>Root node of the rendered avatar, used to attach weapon/armor visuals.</summary>
    public Node3D ModelRoot => _modelRoot;

    public Vector3 VisualForward
    {
        get
        {
            // Level, also while the body is tipped in the water.
            float yaw = (IsInsideTree() ? GlobalRotation.Y : Rotation.Y) + FacingYaw;
            return new Vector3(MathF.Sin(yaw), 0f, MathF.Cos(yaw));
        }
    }

    public PlayerController(ZoneCacheMeta meta, float lowestCollisionY, NearMobTemplate template, CameraRig camera, Vector3 spawn, float facingYaw)
    {
        Name = "Player";
        _lowestCollisionY = lowestCollisionY;
        _camera = camera;

        CollisionLayer = 2;
        CollisionMask = Solids;
        FloorMaxAngle = Mathf.DegToRad(MaxSlopeDegrees);
        FloorSnapLength = 0.35f;
        FloorStopOnSlope = true;
        FloorBlockOnWall = true;
        SlideOnCeiling = true;
        MaxSlides = 6;
        SafeMargin = 0.02f;
        MotionMode = MotionModeEnum.Grounded;

        // Race size comes from the EQ race table (Human 6, Wood Elf 5, Ogre 9, ...).
        EqRaceHeights.TryGetFeet(meta.Mob.Code, meta.Mob.Name, out _raceSize, out _);
        _ownSize = _raceSize;
        _ownLook = template;

        _collisionShape = new CollisionShape3D
        {
            Name = "PlayerCapsule",
            Shape = new CapsuleShape3D { Radius = CapsuleRadius, Height = CapsuleHeight },
            Position = new Vector3(0f, CapsuleHeight * 0.5f, 0f),
        };
        AddChild(_collisionShape);

        _modelRoot = new Node3D
        {
            Name = "PlayerModel",
        };
        AddChild(_modelRoot);

        FacingYaw = facingYaw;
        Aim();
        Position = spawn;
        _lastSafe = spawn;
        BuildAvatar(template);
    }

    private void BuildAvatar(NearMobTemplate template)
    {
        _modelCode = Path.GetFileNameWithoutExtension(template.SourcePath).ToLowerInvariant();
        template.FitStandingPose(_modelRoot, sole =>
        {
            _modelSole = sole;
            _modelHeight = (template.IdleBounds ?? template.RestBounds).Size.Y;
        });
        ApplyRaceSize();
        _swimShape = SwimShape.Of(template);
        Node avatar = template.Copy();
        _modelRoot.AddChild(avatar);
        CollectClips(avatar);
        if (_swimShape.TreadsLying && _clips.TryGetValue(AvatarAnimState.Swim, out string? stroke)) _clips[AvatarAnimState.SwimIdle] = stroke;
        PlayClip(_idleClip, 1f, force: true);
        _baseState = _currentState = AvatarAnimState.Idle;
        Legs = null;
        if (Ground == null || NearMobTemplate.FindFirst<Skeleton3D>(avatar) is not { } rig || !SpiderLegs.Fits(rig)) return;
        rig.AddChild(Legs = new SpiderLegs(() => new(VisualPosition, BodyYaw + ModelFacingOffsetYaw, _swimming, _dead || _lying), Ground));
    }

    /// <summary>In a spider's shape: legs that step on the real ground.</summary>
    internal SpiderLegs? Legs { get; private set; }
    /// <summary>The ground at a place, nearest to a height. NaN where there is none.</summary>
    internal Func<float, float, float, float>? Ground { get; set; }

    private MountBody? _mount;
    // How much further forward (X) and up than on foot the body is.
    private Vector3 _seat;
    internal MountBody? Mount => _mount;

    /// <summary>Puts the player on this animal, or back on their feet.</summary>
    internal void Ride(MountBody? mount)
    {
        if (_mount != null) { RemoveChild(_mount); _mount.QueueFree(); }
        (_mount, _seat) = (mount, Vector3.Zero);
        if (mount == null) return;
        AddChild(mount);
        SetSitting(false);
        SetCrouching(false);
        TickMount();
    }

    private void TickMount()
    {
        if (_mount is not { } mount) return;
        mount.Position = VisualPosition - GlobalPosition;
        mount.Rotation = new Vector3(0f, FacingYaw + ModelFacingOffsetYaw, 0f);
        _seat = mount.Seat(_modelRoot, Vector3.Up * _modelLift);
    }

    /// <summary>Whether the body is another race's for now.</summary>
    internal bool InIllusion { get; private set; }
    /// <summary>In the shape of an animal or a monster, which shows no gear.</summary>
    internal bool HidesGear { get; private set; }
    /// <summary>They float a meter above the ground or the water, and fall slowly. Only what is drawn is up there, see <see cref="Hover"/>.</summary>
    internal bool IsLevitating { get; set; }

    internal void ShowIllusion(NearMobTemplate look, float raceSize, bool hidesGear = false)
    {
        InIllusion = true;
        HidesGear = hidesGear;
        SwapAvatar(look, raceSize);
    }

    internal void EndIllusion()
    {
        if (!InIllusion) return;
        InIllusion = HidesGear = false;
        SwapAvatar(_ownLook, _ownSize);
    }

    private void SwapAvatar(NearMobTemplate look, float raceSize)
    {
        foreach (Node old in _modelRoot.GetChildren())
        {
            _modelRoot.RemoveChild(old);
            old.Free();
        }
        _animPlayers.Clear();
        _clips.Clear();
        (Gait, Shot, Instrument) = (null, null, null);
        _oneShotState = null;
        _oneShotRemaining = 0f;
        _currentClip = null;
        _raceSize = raceSize;
        BuildAvatar(look);
    }

    private void ApplyRaceSize()
    {
        _modelScale = EqModelSizes.Scale(_modelCode, _raceSize);
        _visualHeight = _modelHeight > 0f ? _modelHeight * _modelScale : EqModelSizes.Height(_modelCode, _raceSize);
        _modelRoot.Scale = Vector3.One * _modelScale;
        _modelLift = -_modelSole * _modelScale;
        _modelRoot.Position = new Vector3(0f, _modelLift, 0f);

        // Grows with the race, so that big races do not walk through what is over a doorway.
        _capsuleHeightMeters = Mathf.Clamp(_visualHeight * BodyShare, 0.9f, 3.4f);
        _capsuleRadiusMeters = CapsuleRadius * Mathf.Clamp(_capsuleHeightMeters / CapsuleHeight, 0.72f, 1.5f);
        if (_collisionShape.Shape is CapsuleShape3D capsule)
        {
            capsule.Radius = _capsuleRadiusMeters;
            capsule.Height = _capsuleHeightMeters;
        }
        _collisionShape.Position = new Vector3(0f, _capsuleHeightMeters * 0.5f, 0f);
    }

    /// <summary>Change the rendered character's EverQuest size (used when spawning a selected race).</summary>
    public void SetRaceSize(float size)
    {
        _ownSize = _raceSize = size;
        ApplyRaceSize();
    }

    /// <summary>Another size until the look changes, as a spell gives it.</summary>
    internal void Resize(float size)
    {
        _raceSize = size;
        ApplyRaceSize();
    }

    private void CollectClips(Node avatar)
    {
        var players = NearMobTemplate.FindAll<AnimationPlayer>(avatar);
        _animPlayers.AddRange(players);

        void PickFirst(AvatarAnimState state)
        {
            foreach (AnimationPlayer player in players)
            {
                string? clip = NearMobTemplate.PickClip(player, state, out _);
                if (clip == null) continue;
                if (state != AvatarAnimState.Idle && _clips.TryGetValue(AvatarAnimState.Idle, out string? idle) && clip == idle) continue;
                if (state == AvatarAnimState.Run && _clips.TryGetValue(AvatarAnimState.Walk, out string? walk) && clip == walk) continue;
                _clips[state] = clip;
                return;
            }
        }

        // Priority order so locomotion duplicates are resolved cleanly (Idle, Walk, Run first).
        foreach (AvatarAnimState state in Enum.GetValues<AvatarAnimState>())
        {
            if (!_clips.ContainsKey(state)) PickFirst(state);
        }

        _clips.TryGetValue(AvatarAnimState.Idle, out string? idleClip);
        _clips.TryGetValue(AvatarAnimState.Walk, out string? walkClip);
        _clips.TryGetValue(AvatarAnimState.Run, out string? runClip);
        // EQ L03 = Jump Across (running jump), L04 = Jump (in place). Keep both so a moving jump
        // uses the running jump and a standing jump uses the in-place one.
        _jumpAcrossClip = FindClipByName(players, "l03");
        _jumpInPlaceClip = FindClipByName(players, "l04");

        // Configure loop modes for every distinct clip that a state maps to.
        foreach (AnimationPlayer player in players)
        {
            // Some imported clips omit rotations that equal rest. In particular the
            // Wood Elf death clip twists fi_r2, while idle can omit it entirely.
            // Blend missing tracks toward the skeleton rest pose on every transition
            // instead of retaining the last writer's wrist rotation.
            player.Deterministic = true;
            NearMobTemplate.ConfigureClips(player);
        }
        if (NearMobTemplate.FindFirst<Skeleton3D>(avatar) is { } rig && players.Count > 0)
        {
            // Later layers win: the instrument covers a flinch, and lets go for a swing.
            Gait = GaitBlend.Attach(players[0], rig, walkClip, runClip);
            Shot = ClipLayer.Attach(players[0], rig, "Shot");
            Instrument = ClipLayer.Attach(players[0], rig, "Instrument");
            if (Shot != null) (Shot.FadeIn, Shot.FadeOut, Shot.Loop) = (.06f, .15f, false);
        }
        _idleClip = idleClip;
        _walkClip = walkClip;
        _runClip = runClip;
    }

    private static string? FindClipByName(List<AnimationPlayer> players, string name)
    {
        foreach (AnimationPlayer player in players)
        {
            foreach (string clip in player.GetAnimationList())
                if (string.Equals(clip, name, StringComparison.OrdinalIgnoreCase)) return clip;
        }
        return null;
    }

    public override void _Ready()
    {
        string clipList = string.Join(",", _clips.Select(pair => $"{pair.Key}:{pair.Value}"));
        GD.Print($"CAMP_CHECK_PLAYER_READY spawn=({GlobalPosition.X:0.00}, {GlobalPosition.Y:0.00}, {GlobalPosition.Z:0.00}) " +
                 $"height={_visualHeight:0.00}m modelScale={_modelScale:0.0000} " +
                 $"clips=[idle:{_idleClip ?? "none"}, walk:{_walkClip ?? "none"}, run:{_runClip ?? "none"}] " +
                 $"players={_animPlayers.Count} radius={_capsuleRadiusMeters:0.00} capsuleHeight={_capsuleHeightMeters:0.00} " +
                 $"step={StepHeight:0.00}m run={RunSpeed:0.0}m/s jump={JumpHeightMeters:0.00}m " +
                 $"facingOffset={ModelFacingOffsetYaw:0.000}rad allClips=[{clipList}]");
    }

    internal static (float Side, float Turn) ResolveLateral(float ad, bool ctrl, bool rightMouse)
        => ctrl || rightMouse ? (ad, 0f) : (0f, -ad);

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)Math.Min(delta, 1.0 / 30.0);
        if (dt <= 0f) return;

        Vector2 moveInput;
        bool jumpHeld, walk;
        float turnInput = 0f;
        bool legacyCameraRelative = false;
        if (_testInput)
        {
            moveInput = _testMove;
            jumpHeld = _testJumpHeld;
            walk = _testWalk;
            legacyCameraRelative = true;
        }
        else if (!InputEnabled || _dead || _sitting || _lying)
        {
            moveInput = Vector2.Zero;
            jumpHeld = false;
            walk = false;
        }
        else
        {
            float forwardInput = 0f;
            if (KeyBindings.Held(GameAction.MoveForward)) forwardInput += 1f;
            if (KeyBindings.Held(GameAction.MoveBack)) forwardInput -= 1f;
            // Pressing and holding left + right mouse buttons moves forward.
            if (_camera.MouseRun)
            {
                forwardInput=1;
                if (Bow == null) SetFacingYaw(_camera.Yaw+MathF.PI);
            }
            float ad = 0f;
            if (KeyBindings.Held(GameAction.TurnRight)) ad += 1f;
            if (KeyBindings.Held(GameAction.TurnLeft)) ad -= 1f;
            var lateral = ResolveLateral(ad, KeyBindings.Held(GameAction.StrafeHold), _camera.Steering);
            turnInput = lateral.Turn;
            float side = (KeyBindings.Held(GameAction.StrafeRight) ? 1f : 0f) - (KeyBindings.Held(GameAction.StrafeLeft) ? 1f : 0f);
            moveInput = new Vector2(Math.Clamp(lateral.Side + side, -1f, 1f), forwardInput);
            jumpHeld = KeyBindings.Held(GameAction.Jump);
            walk = KeyBindings.Held(GameAction.Walk);
            // The key may still be down from before. Only a new press ends the autorun.
            bool drives = forwardInput != 0f, strays = drives || ad != 0f || side != 0f || jumpHeld;
            if (drives && !_drove) Autorun = false;
            if (strays && !_strayed && Following != null) { Following = null; TookOver?.Invoke(); }
            (_drove, _strayed) = (drives, strays);
        }
        if (_dead || _sitting || _lying)
        {
            moveInput = Vector2.Zero;
            jumpHeld = false;
            turnInput = 0f;
            Autorun = false;
        }
        var follows = GoesOn && !_dead && !_sitting && !_lying && Bow == null ? Following : null;
        if (follows is { } step)
        {
            moveInput = Vector2.Zero;
            turnInput = 0f;
            walk = step.Rise < 0 && (_swimming || Flying);
            jumpHeld = step.Rise > 0 && (_swimming || Flying);
        }
        else if (Autorun && GoesOn && !_testInput && moveInput.Y == 0f) moveInput.Y = 1f;
        if (Bow is { } bow)
        {
            float turn = !_testInput && _camera.MouseRun && moveInput.Y > 0f ? YawDelta(bow, _camera.Yaw + MathF.PI) * 2f : turnInput - moveInput.X;
            Helm = new Vector2(Math.Clamp(turn, -1f, 1f), Math.Clamp(moveInput.Y, -1f, 1f));
            moveInput = Vector2.Zero;
            turnInput = 0f;
            FacingYaw = bow;
        }

        Vector3 wishDir;
        if (legacyCameraRelative)
        {
            // Deterministic test input (strafe right, forward) is relative to the camera, as in earlier builds.
            Vector3 camForward = new(-MathF.Sin(_camera.Yaw), 0f, -MathF.Cos(_camera.Yaw));
            Vector3 camRight = new(MathF.Cos(_camera.Yaw), 0f, -MathF.Sin(_camera.Yaw));
            wishDir = camForward * moveInput.Y + camRight * moveInput.X;
        }
        else
        {
            if (moveInput.Y > 0f) _camera.OnForwardMovement();
            // A/D turn unless Ctrl or the right mouse button is down.
            if (MathF.Abs(turnInput) > 0.01f)
            {
                float deltaYaw = turnInput * TurnRate(TurnRadius, moveInput != Vector2.Zero) * dt;
                FacingYaw += deltaYaw;
                // A/D turn the camera with the character unless left mouse is held: then the camera
                // stays where it is and only the character turns.
                if (!_camera.Orbiting && _camera.IsFollowingPlayer)
                    _camera.AddYaw(deltaYaw);
                Aim();
            }
            // FacingYaw uses the +Z convention (forward = sin/cos); right = forward x up = (-cos, 0, sin).
            Vector3 facingForward = new(MathF.Sin(FacingYaw), 0f, MathF.Cos(FacingYaw));
            Vector3 facingRight = new(-MathF.Cos(FacingYaw), 0f, MathF.Sin(FacingYaw));
            wishDir = facingForward * moveInput.Y + facingRight * moveInput.X;
        }
        if (_lying && InputEnabled) WatchForStanding();
        if (DrivenDirection is { } driven && !_dead)
        {
            wishDir = driven;
            FacingYaw = MathF.Atan2(driven.X, driven.Z);
        }
        else if (follows is { Way: var way })
        {
            wishDir = way;
            if (way != Vector3.Zero)
            {
                float turn = Mathf.AngleDifference(FacingYaw, MathF.Atan2(way.X, way.Z));
                turn *= 1f - MathF.Exp(-FollowTurnRate * dt);
                FacingYaw += turn;
                if (!_camera.Orbiting && _camera.IsFollowingPlayer) _camera.AddYaw(turn);
            }
        }
        if (Stagger > 0f && !Flying && wishDir != Vector3.Zero)
        {
            _swayClock += dt;
            wishDir = wishDir.Rotated(Vector3.Up, Stagger * (float)(Math.Sin(_swayClock * 1.3) + .5 * Math.Sin(_swayClock * 2.9)) * .8f);
        }
        if (wishDir.LengthSquared() > 1f) wishDir = wishDir.Normalized();
        if (wishDir.LengthSquared() < 1e-6f) wishDir = Vector3.Zero;

        bool jumpPressed = jumpHeld && !_jumpWasHeld;
        _jumpWasHeld = jumpHeld;
        if (DebugMovement)
        {
            _spaceWindow -= dt;
            if (jumpPressed && _spaceWindow > 0)
            {
                Flying = !Flying;
                Velocity = Vector3.Zero;
                jumpPressed = false;
                _spaceWindow = 0;
            }
            else if (jumpPressed) _spaceWindow = .32;
        }
        bool climbs = Climb(wishDir, jumpPressed, walk, dt, out bool letGo);
        if (letGo) jumpPressed = false;
        TurnBody(dt);
        bool grounded = IsGrounded && !letGo;
        // Levitation lifts the feet out of the water, even off the bottom.
        if (IsLevitating && !_dead && Submerged(.05f)) grounded = false;
        // Shallow ground ends the swim.
        _swimming = !climbs && !Flying && !IsLevitating && !Hauling && (_swimming ? Submerged(.1f) && (Submerged(.6f) || !CanStand(grounded)) : Submerged(.7f));
        if (Hauling) grounded = false;
        float runSpeed = MathF.Max(0.5f, MoveSpeedMetersPerSecond);
        // Shift dives while swimming, so it does not also slow the swimmer.
        float speed = DebugMovement ? DebugSpeed : walk && !_swimming ? WalkSpeed * (runSpeed / RunSpeed) : runSpeed;
        if (!Flying && !_swimming && !IsLevitating && LavaAt(.25f)) speed *= LavaWadeSpeedFactor;
        Vector3 horizontalBefore;
        float yawBefore = FacingYaw;

        if (climbs)
        {
            horizontalBefore = Velocity = Vector3.Zero;
        }
        else if (Flying && !_dead)
        {
            horizontalBefore = wishDir * speed;
            Velocity = horizontalBefore + Vector3.Up * ((jumpHeld ? 1 : 0) - (walk ? 1 : 0)) * speed;
        }
        else if (_swimming)
        {
            bool lava = LavaAt(.3f);
            speed *= lava ? LavaSwimSpeedFactor : SwimFactor;
            // Same controls as flying: level movement, Space up, Shift down.
            horizontalBefore = wishDir * speed;
            float rise = _dead ? -.6f : ((jumpHeld ? 1 : 0) - (walk ? 1 : 0)) * speed;
            // The swimming pose fills the upper part of the standing height, so this leaves only the head out.
            if (rise > 0f && !Submerged(.55f, rise * dt)) rise = 0f;
            _plunging = Velocity.Y < -speed;
            // The water takes a moment to stop a fall.
            float sink = Velocity.Y < -speed ? Mathf.MoveToward(MathF.Max(Velocity.Y, -MathF.Max(PlungeSpeed, speed)), rise, (lava ? 60f : 34f) * dt) : rise;
            Velocity = new Vector3(horizontalBefore.X, sink, horizontalBefore.Z);
            grounded = false;
            jumpPressed = false;
        }
        else if (grounded)
        {
            horizontalBefore = IsLevitating && !_dead ? Glide(wishDir * speed, dt) : wishDir * speed;
            if (legacyCameraRelative && wishDir.LengthSquared() > 1e-6f)
            {
                float targetYaw = Mathf.Atan2(wishDir.X, wishDir.Z);
                FacingYaw = Mathf.LerpAngle(FacingYaw, targetYaw, 1f - MathF.Exp(-16f * dt));
            }
            else if (!legacyCameraRelative && MathF.Abs(turnInput) > 0.01f && wishDir.LengthSquared() < 1e-6f)
            {
                _turnAnimRemaining = TurnAnimationSeconds;
            }
            Velocity = horizontalBefore;
        }
        else
        {
            Vector3 horizontal = new(Velocity.X, 0f, Velocity.Z);
            if (wishDir.LengthSquared() > 1e-6f)
                horizontal = horizontal.MoveToward(wishDir * speed, AirSteerAcceleration * dt);
            if (IsLevitating && !_dead) horizontal = Glide(wishDir * speed, dt);
            horizontalBefore = horizontal;
            if (legacyCameraRelative && horizontal.LengthSquared() > 0.09f)
            {
                float targetYaw = Mathf.Atan2(horizontal.X, horizontal.Z);
                FacingYaw = Mathf.LerpAngle(FacingYaw, targetYaw, 1f - MathF.Exp(-10f * dt));
            }
            Velocity = new Vector3(horizontal.X, Velocity.Y, horizontal.Z);
        }

        if (IsGrounded || _swimming || climbs || Flying) _leaping = false;
        if (!Flying && jumpPressed && grounded && !_dead && !_sitting && !_lying)
        {
            _leaping = true;
            Velocity = new Vector3(Velocity.X, IsLevitating ? LevitateJumpSpeed : JumpSpeed, Velocity.Z);
            grounded = false;
        }
        if (climbs) { }
        else if (IsLevitating && !Flying && !_dead && !grounded)
            Velocity = new Vector3(Velocity.X, Submerged(.05f) ? LevitateRiseSpeed : Submerged(-.02f) && Velocity.Y <= LevitateRiseSpeed ? 0f
                : Velocity.Y < -LevitateSinkSpeed ? MathF.Min(Velocity.Y + LevitateCatch * dt, -LevitateSinkSpeed)
                : MathF.Max(Velocity.Y - (Velocity.Y > 0f ? LevitateGravity : LevitateSinkStart) * dt, -LevitateSinkSpeed), Velocity.Z);
        else if ((!Flying || _dead) && !grounded && !_swimming)
            Velocity = new Vector3(Velocity.X, MathF.Max(Velocity.Y - Gravity * dt, -MaxFallSpeed), Velocity.Z);
        else if (!Flying && !_swimming && Velocity.Y < 0f)
            Velocity = new Vector3(Velocity.X, 0f, Velocity.Z);

        if (_launch is { } launch)
        {
            _launch = null;
            _leaping = true;
            Velocity = launch;
            _ledge = null;
            grounded = false;
        }
        bool climbing = _ledge != null && ClimbLedge(wishDir * speed, grounded, dt);

        Vector3 before = GlobalPosition;
        bool runningOnGround = grounded && !Flying && horizontalBefore.LengthSquared() > 1e-6f;
        _phased = Phasing;
        if (climbs)
            GlobalPosition = _climbTo;
        else if (_phased)
            GlobalPosition += Velocity * dt;
        else if (runningOnGround)
        {
            MoveAlongGround(horizontalBefore, dt);
            if (IsLevitating && before.Y - GlobalPosition.Y > LevitateSinkSpeed * dt) FloatOff(before, horizontalBefore, dt);
        }
        else
        {
            MoveAndSlide();
            // The feet they show are higher than the body, which must not get caught on what they float over.
            if (IsLevitating && !grounded && !_dead && !Flying && IsOnWall() && wishDir != Vector3.Zero) TryStep(horizontalBefore * dt);
            if (!climbing && !_dead && _swimming) LookForLedge(wishDir, _visualHeight * .7f + OutOfWaterReach);
            else if (!climbing && !IsOnFloor() && !Flying && !_dead && !IsLevitating && MathF.Abs(Velocity.Y) <= 2f) LookForLedge(wishDir, LedgeReach);
        }

        _hoverRoom = HoverRoom();
        Vector3 actualDelta = GlobalPosition - before;
        float planarSpeed = new Vector2(actualDelta.X, actualDelta.Z).Length() / dt;
        // Legacy camera-relative input follows the real displacement (wall slides, step-ups) so the test
        // avatar never runs sideways. With player-driven facing (W/S/A/D/turn keys) facing stays as controlled.
        if (legacyCameraRelative && planarSpeed > 0.35f && actualDelta.X * actualDelta.X + actualDelta.Z * actualDelta.Z > 1e-6f)
        {
            float actualYaw = Mathf.Atan2(actualDelta.X, actualDelta.Z);
            FacingYaw = Mathf.LerpAngle(FacingYaw, actualYaw, 1f - MathF.Exp(-22f * dt));
        }
        Aim();

        // Track the airborne apex so short jumps never switch to the Fall animation.
        if (IsGrounded || _swimming || climbs || Phasing)
        {
            _airborne = false;
        }
        else
        {
            if (!_airborne)
            {
                _airborne = true;
                _apexY = GlobalPosition.Y;
            }
            _apexY = MathF.Max(_apexY, GlobalPosition.Y);
        }

        float yawDelta = YawDelta(yawBefore, FacingYaw);
        if (MathF.Abs(yawDelta) > 0.02f && planarSpeed < 0.3f)
            _turnAnimRemaining = TurnAnimationSeconds;
        else
            _turnAnimRemaining = MathF.Max(0f, _turnAnimRemaining - dt);

        if (_oneShotState.HasValue && _oneShotState != AvatarAnimState.Death)
        {
            _oneShotRemaining -= dt;
            if (_oneShotRemaining <= 0f)
            {
                _oneShotState = null;
                _oneShotRemaining = 0f;
                Shot?.Play(null);
            }
        }

        // Animate at the distance covered along the hill, excluding vertical stair snaps.
        float strideSpeed = runningOnGround && IsOnFloor()
            ? Math.Min(actualDelta.Length() / dt, horizontalBefore.Length())
            // Touching down on a slope slides for one step, which is no reason to start a run.
            : IsGrounded ? Math.Min(planarSpeed, speed) : planarSpeed;
        if (_swimming) _touchingDown = true;
        else if (IsGrounded || climbs || jumpPressed || Flying || IsLevitating || Velocity.Y > .1f) _touchingDown = false;
        if (!_swimming && _touchingDown) _swum = new Vector3(actualDelta.X, 0f, actualDelta.Z) / dt;
        if (_swimming)
        {
            _swum = actualDelta / dt;
            // Falling in is no dive.
            if (_plunging) _swum.Y = 0f;
            _atSurface = !Submerged(.65f);
            _onBed = IsOnFloor();
        }
        UpdateAnimation(_swimming ? _swum.Length() : strideSpeed, IsGrounded || _swimming || climbs || Phasing || IsLevitating, dt);
        UpdateInstrument();
        _mount?.Move(strideSpeed, dt);

        WatchFall();

        // A long drop from a platform can still have valid terrain below it.
        // Wait until the entire capsule is below every collision triangle in the zone.
        bool rescued = !Phasing && GlobalPosition.Y + _capsuleHeightMeters < _lowestCollisionY;
        if (rescued)
        {
            Rescue();
        }
        else if (IsGrounded && !IsAboard)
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
        (_stepFrom, _stepTo, _stepFrame) = (rescued ? GlobalPosition : _carriedFrom ?? before, GlobalPosition, Engine.GetPhysicsFrames());
        _carriedFrom = null;
    }

    /// <summary>The ground falls away faster than they sink, over a slope or an edge, so they leave it and drift down.</summary>
    private void FloatOff(Vector3 from, Vector3 horizontal, float dt)
    {
        GlobalPosition = from;
        Velocity = horizontal with { Y = -LevitateSinkStart * dt };
        // Or the engine would pull the body back down to the ground.
        float snap = FloorSnapLength;
        FloorSnapLength = 0f;
        MoveAndSlide();
        FloorSnapLength = snap;
    }

    /// <summary>Without a foot on the ground nobody starts, stops or turns at once.</summary>
    private Vector3 Glide(Vector3 wanted, float dt)
    {
        var now = new Vector3(Velocity.X, 0f, Velocity.Z);
        now = now.Lerp(wanted, 1f - MathF.Exp(-LevitateGlide * dt));
        return wanted == Vector3.Zero && now.LengthSquared() < .0025f ? Vector3.Zero : now;
    }

    private Vector3? _carriedFrom;
    /// <summary>On the deck of a ship. Nobody is brought back to a place that has sailed away.</summary>
    internal bool IsAboard { get; set; }

    /// <summary>Where the bow of the small boat points that they steer, or null. The movement keys then move the boat.</summary>
    internal float? Bow { get; set; }
    /// <summary>How they steer it: left turns are positive, and ahead.</summary>
    internal Vector2 Helm { get; private set; }

    /// <summary>Moves along with what they stand on, before their own step.</summary>
    internal void Carry(Transform3D from, Transform3D to)
    {
        if (from == to) return;
        _carriedFrom ??= GlobalPosition;
        GlobalPosition = to * (from.AffineInverse() * GlobalPosition);
        float turn = YawDelta(Ferries.YawOf(from.Basis), Ferries.YawOf(to.Basis));
        FacingYaw += turn;
        Velocity = Velocity.Rotated(Vector3.Up, turn);
    }

    private static float YawDelta(float from, float to) => MathF.Atan2(MathF.Sin(to - from), MathF.Cos(to - from));

    internal static Vector3 GroundVelocity(Vector3 horizontal, Vector3 normal)
    {
        // Solve n·v = 0 by changing only elevation. Projecting onto the plane
        // along its normal would also push the player sideways on a cross-slope.
        if (normal.Y <= 0f) return Vector3.Zero;
        var tangent = horizontal;
        tangent.Y = -normal.Dot(horizontal) / normal.Y;
        // Stairs drawn as ramps look no different from hills here, so both cover full ground up to 65 degrees.
        // Steeper ground slows down gradually until it is too steep to stand on.
        float degrees = Mathf.RadToDeg(Mathf.Acos(Math.Clamp(normal.Y, 0f, 1f)));
        float steepness = Math.Clamp((degrees - FullSpeedDegrees) / (MaxSlopeDegrees - FullSpeedDegrees), 0f, 1f);
        return tangent.Lerp(tangent.Normalized() * (horizontal.Length() * .6f), steepness);
    }

    private void MoveAlongGround(Vector3 horizontal, float dt)
    {
        var normal = GetFloorNormal();
        float remaining = dt;
        var start = GlobalPosition;
        for (int pass = 0; pass < MaxSlides && remaining > .00001f; pass++)
        {
            // The round bottom of the body meets the edge of a step at a steep angle, although the step itself is level.
            if (IsSteep(normal) && TryStep(horizontal * remaining)) break;
            var motion = GroundVelocity(horizontal, normal) * remaining;
            var hit = MoveAndCollide(motion, false, SafeMargin);
            if (hit == null) break;
            var next = hit.GetNormal();
            float fraction = hit.GetRemainder().Length() / Math.Max(motion.Length(), .000001f);
            if (next.Y < MathF.Cos(FloorMaxAngle) - .0001f)
            {
                if (TryStep(horizontal * remaining * Math.Min(1f, fraction))) break;
                // Preserve ordinary wall sliding for the unused portion of the tick.
                Velocity = hit.GetRemainder() / dt;
                MoveAndSlide();
                ApplyFloorSnap();
                return;
            }
            remaining *= Math.Min(1f, fraction);
            normal = next;
        }

        // Refresh CharacterBody's floor contact without applying movement twice.
        // Never carry an uphill tangent into the air as an accidental jump.
        Velocity = Vector3.Zero;
        MoveAndSlide();
        ApplyFloorSnap();
        var traveled = (GlobalPosition - start) / dt;
        Velocity = new Vector3(traveled.X, 0f, traveled.Z);
    }

    private static bool IsSteep(Vector3 normal) => normal.Y < MathF.Cos(Mathf.DegToRad(FullSpeedDegrees)) - .0001f;

    /// <summary>
    /// Moves over the edge of a step, up or down, covering the same ground as on the flat. Fails when what lies
    /// ahead is a wall or a steep hill instead.
    /// </summary>
    private bool TryStep(Vector3 motion)
    {
        if (motion.LengthSquared() < 1e-12f) return false;
        var way = motion.Normalized();

        // Rise as far as the ceiling allows, since some stairwells are low.
        Transform3D raised = GlobalTransform;
        float feet = raised.Origin.Y, rise = StepHeight + .05f;
        if (TestMove(raised, Vector3.Up * rise, _stepCollision)) rise = _stepCollision.GetTravel().Y;
        raised.Origin += Vector3.Up * rise;
        if (TestMove(raised, motion)) return false;

        // A ray sees the tread itself, where the body would only feel its edge.
        var above = raised.Origin + way * (_capsuleRadiusMeters + .06f);
        using var ray = PhysicsRayQueryParameters3D.Create(above, above + Vector3.Down * (rise + StepHeight), CollisionMask);
        var tread = GetWorld3D().DirectSpaceState.IntersectRay(ray);
        if (tread.Count == 0 || IsSteep(tread["normal"].AsVector3().Abs())) return false;

        raised.Origin += motion;
        if (!TestMove(raised, Vector3.Down * (rise + FloorSnapLength), _stepCollision))
        {
            // A tall step down: walk off it.
            GlobalPosition = raised.Origin with { Y = feet };
            return true;
        }
        if (_stepCollision.GetNormal().Y < MathF.Cos(FloorMaxAngle))
            // A sliver of movement would leave the body hanging on the very edge, so go just far enough to stand.
            return motion.Length() < .029f && TryStep(way * .03f);
        GlobalPosition = raised.Origin + _stepCollision.GetTravel();
        return true;
    }

    private float? _ledge;
    /// <summary>On the way out of the water over an edge.</summary>
    private bool Hauling => _ledge != null && _fromWater;
    private bool _fromWater;

    /// <summary>
    /// At the top of a jump against a wall, looks for ground just above the feet. EverQuest lets the body slide over
    /// such an edge, which is how its players get onto ledges a little higher than they can jump. A swimmer, whose feet
    /// hang far below even an edge that is level with the water, pulls themselves out the same way.
    /// </summary>
    private void LookForLedge(Vector3 wish, float reach)
    {
        if (wish == Vector3.Zero) return;
        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            var into = -GetSlideCollision(i).GetNormal() with { Y = 0f };
            if (into.Length() < .3f) continue;
            into = into.Normalized();
            if (into.Dot(wish) < .3f) continue;

            var raised = GlobalTransform;
            float feet = raised.Origin.Y;
            var over = into * (_capsuleRadiusMeters + .06f);
            if (!_swimming)
            {
                if (TestMove(raised, Vector3.Up * (reach + .05f))) continue;
                raised.Origin += Vector3.Up * (reach + .05f);
                if (TestMove(raised, over)) continue;
            }
            using var ray = PhysicsRayQueryParameters3D.Create(raised.Origin with { Y = feet + reach + .05f } + over, raised.Origin with { Y = feet + .05f } + over, CollisionMask);
            var tread = GetWorld3D().DirectSpaceState.IntersectRay(ray);
            if (tread.Count == 0 || IsSteep(tread["normal"].AsVector3().Abs())) continue;
            float ledge = tread["position"].AsVector3().Y;
            // The round bottom of the body lies higher over a ramp than over level ground.
            if (_swimming) ledge += _capsuleRadiusMeters * (1f / MathF.Abs(tread["normal"].AsVector3().Y) - 1f);
            if (_swimming)
            {
                // Only where they can stand up, not onto a rock on the bottom.
                if (Regions?.Carries(new Vector3(raised.Origin.X, ledge + _visualHeight * .55f, raised.Origin.Z) + over) == true) continue;
                var up = Vector3.Up * (ledge - feet + .05f);
                if (TestMove(raised, up)) continue;
                raised.Origin += up;
                if (TestMove(raised, over)) continue;
            }
            _ledge = ledge;
            (_ledgeReach, _ledgeSeconds, _fromWater) = (reach, 0f, _swimming);
            return;
        }
    }

    private float _ledgeReach, _ledgeSeconds;

    /// <summary>Rises until the feet are over the ledge and then goes on at full speed. False once that is over.</summary>
    private bool ClimbLedge(Vector3 wish, bool grounded, float dt)
    {
        float left = _ledge!.Value + .03f - GlobalPosition.Y;
        if (grounded || _ledgeSeconds > 1.5f || wish == Vector3.Zero || left > _ledgeReach + .1f || Flying || _swimming || _dead || IsLevitating || Phasing)
        {
            _ledge = null;
            return false;
        }
        if (left > 0f)
        {
            _ledgeSeconds += dt;
            Velocity = wish with { Y = MathF.Min(LedgeSpeed, left * Engine.PhysicsTicksPerSecond + .01f) };
            return true;
        }
        _ledge = null;
        Velocity = wish;
        return false;
    }

    private void Rescue()
    {
        FallRescueCount++;
        GlobalPosition = _lastSafe + Vector3.Up * 0.05f;
        Jumped?.Invoke(GlobalPosition, nameof(Rescue));
        ForgetFall();
        Velocity = Vector3.Zero;
        _safeTimer = 0f;
        GD.Print($"EverQuest player: fall rescue #{FallRescueCount} -> ({_lastSafe.X:0.0}, {_lastSafe.Y:0.0}, {_lastSafe.Z:0.0})");
    }

    private AvatarAnimState ChooseLocomotionState(float planarSpeed, bool grounded)
    {
        if (_dead || _lying && _clips.ContainsKey(AvatarAnimState.Death)) return AvatarAnimState.Death;
        if (_oneShotState.HasValue && Shot == null) return _oneShotState.Value;
        if (_forcedState.HasValue) return _forcedState.Value;
        if (_mount != null) return AvatarAnimState.Ride;
        if (_sitting) return AvatarAnimState.Sit;
        if (_ladder != null) return _clips.ContainsKey(AvatarAnimState.Climb) ? AvatarAnimState.Climb : AvatarAnimState.Idle;
        if (_swimming) return planarSpeed < SwimTilt.StillSpeed ? AvatarAnimState.SwimIdle : AvatarAnimState.Swim;

        if (!grounded)
        {
            float drop = _apexY - GlobalPosition.Y;
            if (drop > FallAnimationDropMeters && Velocity.Y < -0.5f && _clips.ContainsKey(AvatarAnimState.Fall))
                return AvatarAnimState.Fall;
            if (_touchingDown) return planarSpeed < SwimTilt.StillSpeed ? AvatarAnimState.SwimIdle : AvatarAnimState.Swim;
            if (_clips.ContainsKey(AvatarAnimState.Jump)) return AvatarAnimState.Jump;
            if (Velocity.Y < -1.5f && drop > FallAnimationDropMeters && _clips.ContainsKey(AvatarAnimState.Fall)) return AvatarAnimState.Fall;
            return AvatarAnimState.Idle;
        }

        if (planarSpeed < 0.25f)
        {
            if (_crouching) return AvatarAnimState.Crouch;
            if (_turnAnimRemaining > 0f) return AvatarAnimState.Turning;
            return AvatarAnimState.Idle;
        }
        if (_crouching) return AvatarAnimState.CrouchWalk;
        if (planarSpeed <= WalkSpeed + 0.25f) return AvatarAnimState.Walk;
        return AvatarAnimState.Run;
    }

    private string? ResolveClip(AvatarAnimState state, ref float speedScale)
    {
        if (state == AvatarAnimState.Jump)
        {
            if (_lastPlanarSpeed > 0.6f && !string.IsNullOrEmpty(_jumpAcrossClip)) return _jumpAcrossClip;
            if (!string.IsNullOrEmpty(_jumpInPlaceClip)) return _jumpInPlaceClip;
        }
        if (state == AvatarAnimState.SwimIdle && _swimShape.TreadsLying) speedScale = SwimIdleRate;
        if (_clips.TryGetValue(state, out string? clip)) return clip;
        switch (state)
        {
            case AvatarAnimState.Walk:
                if (_clips.TryGetValue(AvatarAnimState.Run, out clip)) { speedScale = 0.85f; return clip; }
                break;
            case AvatarAnimState.Run:
                if (_clips.TryGetValue(AvatarAnimState.Walk, out clip)) { speedScale = 1.35f; return clip; }
                break;
            case AvatarAnimState.CrouchWalk:
                if (_clips.TryGetValue(AvatarAnimState.Walk, out clip)) { speedScale = 0.85f; return clip; }
                if (_clips.TryGetValue(AvatarAnimState.Run, out clip)) { speedScale = 0.6f; return clip; }
                break;
            case AvatarAnimState.Swim:
                if (_clips.TryGetValue(AvatarAnimState.Walk, out clip)) return clip;
                break;
            case AvatarAnimState.SwimIdle:
                if (_clips.TryGetValue(AvatarAnimState.Swim, out clip)) { speedScale = SwimIdleRate; return clip; }
                break;
            case AvatarAnimState.Turning:
            case AvatarAnimState.Sit:
            case AvatarAnimState.Kneel:
            case AvatarAnimState.InstrumentPercussion:
            case AvatarAnimState.InstrumentStrings:
            case AvatarAnimState.InstrumentBrass:
                if (_clips.TryGetValue(AvatarAnimState.Cast, out clip) &&
                    state is AvatarAnimState.InstrumentPercussion or AvatarAnimState.InstrumentStrings or AvatarAnimState.InstrumentBrass)
                    return clip;
                break;
            case AvatarAnimState.Jump:
            case AvatarAnimState.Fall:
                break;
        }
        if (_clips.TryGetValue(AvatarAnimState.Idle, out clip)) return clip;
        return null;
    }

    private void UpdateAnimation(float planarSpeed, bool grounded, float dt)
    {
        _baseSeconds += dt;
        _lastPlanarSpeed = planarSpeed;
        AvatarAnimState want = ChooseLocomotionState(planarSpeed, grounded);
        if (Gait != null && (want is AvatarAnimState.Walk or AvatarAnimState.Run))
        {
            var (gait, rate, seek) = Gait.Move(planarSpeed, dt, _baseSeconds > .2f);
            rate *= AnimationSpeedMultiplier;
            double? stride = (_baseState is AvatarAnimState.Jump or AvatarAnimState.Fall) && _currentClip != null && _currentClip != gait
                ? Gait.Closest(_currentClip, _animPlayers[0].CurrentAnimation == _currentClip ? _animPlayers[0].CurrentAnimationPosition : _animPlayers[0].GetAnimation(_currentClip).Length)
                : null;
            PlayClip(gait, rate, force: false, seek == null ? BlendSeconds(_baseState, want) : 0f);
            if (seek is { } time) _animPlayers[0].Seek(time, true);
            else if (stride is { } landing) _animPlayers[0].Seek(landing);
            _baseState = want;
            _currentState = _oneShotState ?? want;
            return;
        }
        Gait?.Stop();
        float blend = BlendSeconds(_baseState, want);
        _baseState = want;
        float speedScale = 1f;
        string? clip = ResolveClip(want, ref speedScale);
        if (clip == null) return;
        if (want == AvatarAnimState.Climb) speedScale = _climbed / ClimbClipSpeed;
        if (want == AvatarAnimState.CrouchWalk && _clips.ContainsKey(want)) speedScale = CrouchRate(planarSpeed) * AnimationSpeedMultiplier;
        if (want is AvatarAnimState.Walk or AvatarAnimState.Run && planarSpeed > 0.05f)
        {
            // Walk/run clips play at the model's real ground speed, times the fixed multiplier.
            float natural = want == AvatarAnimState.Walk ? WalkSpeed : RunSpeed;
            float ratio = Mathf.Clamp(planarSpeed / natural, 0.35f, 2.5f);
            speedScale *= ratio * AnimationSpeedMultiplier;
        }
        if (want != AvatarAnimState.Idle && _clips.TryGetValue(AvatarAnimState.Idle, out string? idle) && clip == idle)
        {
            // The state has no matching clip and fell back to Idle.
            if (want == AvatarAnimState.Death) _currentState = AvatarAnimState.Death;
        }
        else
        {
            _currentState = _oneShotState ?? want;
        }
        PlayClip(clip, speedScale, force: false, blend);
    }

    /// <summary>How fast the crouched walk plays. Its steps are shorter than those of the walk, but keeping up with a run would look silly.</summary>
    internal static float CrouchRate(float speed) => Mathf.Clamp(speed / WalkSpeed, .35f, 1.2f);

    // Short enough to keep the snap of the classic animations. Big changes of posture get longer.
    private static float BlendSeconds(AvatarAnimState from, AvatarAnimState to)
    {
        if (to == AvatarAnimState.Death) return .1f;
        if (to is AvatarAnimState.Jump) return .12f;
        // The jump ends in another posture than the fall begins in.
        if (to is AvatarAnimState.Fall) return .25f;
        // Hanging in the air after touching down looks wrong, so a fall ends quickly.
        if (from is AvatarAnimState.Fall) return .12f;
        // Landing a jump swings the arms a long way, so it needs longer than other steps.
        if (from is AvatarAnimState.Jump) return .25f;
        if (Swims(from) || Swims(to)) return .3f;
        if (from is AvatarAnimState.Climb || to is AvatarAnimState.Climb) return .2f;
        if (Posture(from) || Posture(to)) return .22f;
        return to is AvatarAnimState.Idle or AvatarAnimState.Cast ? .16f : .12f;

        static bool Posture(AvatarAnimState state)
            => state is AvatarAnimState.Sit or AvatarAnimState.Kneel or AvatarAnimState.Crouch or AvatarAnimState.CrouchWalk;
        static bool Swims(AvatarAnimState state) => state is AvatarAnimState.Swim or AvatarAnimState.SwimIdle;
    }

    /// <summary>Play a song's clip over the current movement, or fade it out with null.</summary>
    public void SetInstrument(AvatarAnimState? state)
        => Instrument?.Play(state is { } song && _clips.TryGetValue(song, out string? clip) ? clip : null);

    private void UpdateInstrument()
    {
        bool standing = _mount == null && _baseState is AvatarAnimState.Idle or AvatarAnimState.Turning;
        if (Shot != null) Shot.FullBody = standing;
        if (Instrument == null) return;
        // Swings, emotes, swimming and death need the arms. A flinch does not stop the music.
        Instrument.Suppressed = _dead || _swimming || _forcedState.HasValue || _oneShotState is { } shot && shot != AvatarAnimState.Damage;
        Instrument.FullBody = standing && !_oneShotState.HasValue;
    }

    private void PlayClip(string? clip, float speedScale, bool force, float blend = 0f)
    {
        if (clip == null || _animPlayers.Count == 0) return;
        if (!force && clip == _currentClip)
        {
            if (MathF.Abs(speedScale - _currentSpeedScale) < 0.005f) return;
            // Same clip, new speed: change playback rate without restarting or re-blending the clip.
            foreach (AnimationPlayer player in _animPlayers)
                if (player.HasAnimation(clip)) player.SpeedScale = speedScale;
            _currentSpeedScale = speedScale;
            return;
        }
        bool first = true;
        foreach (AnimationPlayer player in _animPlayers)
        {
            if (!player.HasAnimation(clip)) continue;
            player.SpeedScale = speedScale;
            if (first)
            {
                player.Play(clip, blend * MathF.Max(.1f, MathF.Abs(speedScale))); // Godot runs the fade at the clip's speed
                first = false;
            }
            else
            {
                player.Play(clip);
            }
        }
        if (first) return; // no AnimationPlayer had this clip
        _currentClip = clip;
        _currentSpeedScale = speedScale;
        _baseSeconds = 0f;
    }

    /// <summary>True when the loaded model has a clip mapped to this state (Idle is required).</summary>
    public bool HasClip(AvatarAnimState state) => _clips.ContainsKey(state);

    /// <summary>Clip name mapped to a state, or empty when the model has none.</summary>
    public string ClipFor(AvatarAnimState state) => _clips.TryGetValue(state, out string? clip) ? clip : "";

    /// <summary>
    /// Force a persistent state (sit, swim, cast loop, social pose, ...) until <see cref="ClearForcedState"/>.
    /// Missing clips fall back to Idle; call immediately plays the clip when present.
    /// </summary>
    public void PlayState(AvatarAnimState state)
    {
        bool already = _forcedState == state;
        _forcedState = state;
        if (state == AvatarAnimState.Death) _dead = true;
        float speedScale = 1f;
        string? clip = ResolveClip(state, ref speedScale);
        if (clip == null) return;
        if (state == AvatarAnimState.Death)
        {
            foreach (AnimationPlayer player in _animPlayers) NearMobTemplate.ConfigureClip(player, clip, loop: false);
        }
        if (!already || clip != _currentClip) PlayClip(clip, speedScale, force: true, BlendSeconds(_baseState, state));
        _baseState = _currentState = state;
        Gait?.Stop();
    }

    public void ClearForcedState()
    {
        _forcedState = null;
    }

    /// <summary>
    /// Play a one-shot state (attack, ranged, damage, death, wave, cheer, ...). Returns false when the loaded
    /// model has no clip for that state. Death also stops movement until <see cref="Revive"/>.
    /// </summary>
    /// <summary>A swing, flinch or emote began, for others to see.</summary>
    internal event Action<AvatarAnimState>? Gestured;

    public bool PlayOneShot(AvatarAnimState state, float speedScale = 1f)
    {
        if (state == AvatarAnimState.Death && _lying && _baseState == AvatarAnimState.Death)
        {
            // The unconscious already lie there and do not fall again.
            _dead = true;
            return true;
        }
        Legs?.Act(state);
        Gestured?.Invoke(state);
        if (state == AvatarAnimState.Death) _dead = true;
        if (!_clips.TryGetValue(state, out string? clip))
        {
            if (state == AvatarAnimState.Death) _currentState = AvatarAnimState.Death;
            return false;
        }
        if (Shot != null && state != AvatarAnimState.Death)
        {
            double seconds = NearMobTemplate.ConfigureClip(_animPlayers[0], clip, loop: false);
            Shot.Speed = MathF.Max(.1f, speedScale);
            Shot.Play(clip, restart: true);
            _oneShotState = _currentState = state;
            _oneShotRemaining = Mathf.Clamp(seconds > .01 ? (float)seconds / Shot.Speed : .5f, .08f, 8f);
            return true;
        }
        double length = 0;
        foreach (AnimationPlayer player in _animPlayers)
        {
            double clipLength = NearMobTemplate.ConfigureClip(player, clip, loop: false);
            if (clipLength > length) length = clipLength;
        }
        PlayClip(clip, speedScale, force: true, BlendSeconds(_baseState, state));
        _oneShotState = state;
        _baseState = _currentState = state;
        if (state == AvatarAnimState.Death)
        {
            Shot?.Play(null);
            Gait?.Stop();
            _oneShotRemaining = 0f;
            return true;
        }
        float duration = length > 0.01 ? (float)(length / MathF.Max(0.1f, speedScale)) : 0.5f;
        _oneShotRemaining = Mathf.Clamp(duration, 0.08f, 8f);
        return true;
    }

    public bool PlayEmote(AvatarAnimState state) => PlayOneShot(state);

    /// <summary>How the body is posed now, for the corpse that takes its place.</summary>
    internal World.ContentWorldRenderer.LastPose? PoseNow
        => _animPlayers.Count > 0 ? World.ContentWorldRenderer.LastPose.Of(_animPlayers[0], _clips.GetValueOrDefault(AvatarAnimState.Death), GlobalPosition.Y) : null;

    /// <summary>The corpse is shown instead of the body until <see cref="Revive"/>.</summary>
    internal bool HasLeftBody { get; private set; }
    internal void LeaveBody()
    {
        HasLeftBody = true;
        _modelRoot.Visible = false;
    }

    public void Revive()
    {
        if (HasLeftBody) (HasLeftBody, _modelRoot.Visible) = (false, true);
        _dead = false;
        _forcedState = null;
        _oneShotState = null;
        _oneShotRemaining = 0f;
        _currentClip = null;
        Shot?.Reset();
        PlayClip(_idleClip, 1f, force: true);
        foreach (var player in _animPlayers)
            if (_idleClip != null && player.HasAnimation(_idleClip)) player.Advance(0);
        _baseState = _currentState = AvatarAnimState.Idle;
    }

    public void SetSitting(bool sitting) => _sitting = sitting;

    /// <summary>Lies down as if dead, or gets up again.</summary>
    internal void SetLying(bool lying)
    {
        if (_lying == lying) return;
        _lying = _keysWereDown = lying;
        if (_dead) return;
        if (!lying) { Revive(); return; }
        _sitting = _crouching = false;
        _forcedState = null;
        _oneShotState = null;
        _oneShotRemaining = 0f;
        if (!_clips.TryGetValue(AvatarAnimState.Death, out string? clip)) return;
        Shot?.Play(null);
        Gait?.Stop();
        foreach (AnimationPlayer player in _animPlayers) NearMobTemplate.ConfigureClip(player, clip, loop: false);
        PlayClip(clip, 1f, force: true, BlendSeconds(_baseState, AvatarAnimState.Death));
        _baseState = _currentState = AvatarAnimState.Death;
    }

    /// <summary>Keys still held from running away do not count. Whoever wants to get up presses one again.</summary>
    private void WatchForStanding()
    {
        bool down = _camera.MouseRun;
        foreach (Key key in new[] { Key.W, Key.A, Key.S, Key.D, Key.Space }) down |= Input.IsPhysicalKeyPressed(key);
        if (down && !_keysWereDown) WantsToStand?.Invoke();
        _keysWereDown = down;
    }
    public void SetCrouching(bool crouching) => _crouching = crouching;
    public void SetCombat(bool inCombat) => _inCombat = inCombat;

    /// <summary>Turn the character (and its model) by a yaw delta in radians; used when right-drag turns both camera and character.</summary>
    public void AddFacingYaw(float deltaYaw)
    {
        if (_dead || !InputEnabled || Bow != null || MathF.Abs(deltaYaw) < 1e-6f) return;
        FacingYaw += deltaYaw;
        Aim();
    }

    /// <summary>Set the facing yaw directly (used by camera-aligned right-drag movement).</summary>
    public void SetFacingYaw(float yaw)
    {
        if (Bow != null) return;
        FacingYaw = yaw;
        Aim();
    }

    /// <summary>Turn the avatar toward a world direction and show the turn animation if standing still.</summary>
    public void FaceDirection(Vector3 worldDirection)
    {
        worldDirection.Y = 0f;
        if (worldDirection.LengthSquared() < 1e-8f) return;
        worldDirection = worldDirection.Normalized();
        float target = MathF.Atan2(worldDirection.X, worldDirection.Z);
        if (MathF.Abs(YawDelta(FacingYaw, target)) > 0.02f && !_dead)
            _turnAnimRemaining = TurnAnimationSeconds;
        FacingYaw = target;
        Aim();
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

    /// <summary>Throws the character through the air. Flying and the dead stay where they are.</summary>
    internal void Launch(Vector3 velocity)
    {
        if (!Flying && !_dead) _launch = velocity;
    }

    /// <summary>The character is somewhere else at once: where, and which part of the game put it there. A server is told, because it watches how players move.</summary>
    internal event Action<Vector3, string>? Jumped;

    public void TeleportTo(Vector3 position, [System.Runtime.CompilerServices.CallerMemberName] string why = "")
    {
        if (_ladder != null) LetGo();
        GlobalPosition = position;
        _ledge = null;
        Jumped?.Invoke(position, why);
        Velocity = Vector3.Zero;
        ForgetFall();
        if (position.Y >= _lowestCollisionY) _lastSafe = position;
        _safeTimer = 0f;
    }
}
