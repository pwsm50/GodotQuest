using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The doors, levers, lifts and other objects that EverQuest's server places in a zone, with EverQuest's own models.
/// They move as their open type says. Who may open what is decided by the caller.
/// </summary>
public partial class ZoneDoors : Node3D
{
    /// <summary>The physics layer of closed doors and lifts. Sight and creatures ignore it.</summary>
    internal const uint SolidLayer = 8;
    /// <summary>The physics layer that the mouse sees, also while a door moves.</summary>
    internal const uint PickLayer = 16;

    // EverQuest's client decides these and nobody wrote them down, so they are estimates.
    private const float LiftUnitsPerSecond = 10f;
    private const float SpinTurnsPerSecond = .1f;
    private const float PendulumSeconds = 3f;
    // Longer than the 5 seconds that the database gives lifts without a time of their own.
    private const float LiftStaySeconds = 20f;
    private const float ViewMeters = 450f;

    internal sealed class Placed
    {
        internal required DoorDef Def { get; init; }
        internal required DoorModel Model { get; init; }
        internal required AnimatableBody3D Body { get; init; }
        internal required Transform3D Rest { get; init; }
        internal required float Seconds { get; init; }
        /// <summary>Opened, or a lift away from where it rests.</summary>
        internal bool Open { get; set; }
        /// <summary>How far it has moved between closed (0) and open (1).</summary>
        internal float Moved { get; set; }
        internal float CloseIn { get; set; }
        internal bool IsMoving => Moved != (Open ? 1f : 0f);
        internal bool WaitsToBeSolid { get; set; }
        internal Aabb Bounds => Body.GlobalTransform * Model.Bounds;
    }

    /// <summary>A door starts or ends its movement: sound name, the door, and whether to repeat it until the end.</summary>
    internal event Action<string, Placed, bool>? Sounded;
    internal IReadOnlyList<Placed> All => _all;
    /// <summary>Models that the installation does not have.</summary>
    internal IReadOnlyList<string> Missing { get; private set; } = [];

    private readonly List<Placed> _all = new();
    private readonly Dictionary<int, Placed> _byId = new();
    private readonly HashSet<Placed> _busy = new();
    private readonly List<Placed> _spinning = new();
    private readonly float _meters;
    private CharacterBody3D? _player;
    private double _clock;

    internal Placed? Find(int id) => _byId.GetValueOrDefault(id);

    /// <param name="player">Doors never close on the player.</param>
    internal ZoneDoors(IEnumerable<DoorDef> doors, EqObjectModels source, EqZoneMapper mapper, CharacterBody3D? player)
    {
        Name = "ZoneDoors";
        _player = player;
        _meters = mapper.ToWorld(0f, 0f, 1f).DistanceTo(mapper.ToWorld(0f, 0f, 0f));
        var models = new DoorModels(source, _meters);
        var missing = new SortedSet<string>();
        foreach (DoorDef def in doors)
        {
            // Invisible objects matter only when a click on them does something.
            if (def.OutOfEra || def.Kind == DoorKind.Hidden) continue;
            bool loose = def.Kind is DoorKind.Scenery or DoorKind.Teleporter or DoorKind.Spinner or DoorKind.Trap;
            if (models.Get(def.Model, def.Size, loose) is not { } model) { missing.Add(def.Model); continue; }
            Add(def, model, mapper.ToWorld(def.X, def.Y, def.Z));
        }
        Missing = missing.ToArray();
    }

    private void Add(DoorDef def, DoorModel model, Vector3 at)
    {
        var turn = new Basis(Vector3.Up, def.Heading * Mathf.Tau / 512f) * new Basis(Vector3.Back, -def.Incline * Mathf.Tau / 512f);
        var body = new AnimatableBody3D { Name = $"{def.Kind}_{def.Id}", CollisionMask = 0, SyncToPhysics = false };
        body.AddChild(new CollisionShape3D { Shape = model.Shape });
        if (def.Type != 54)
            body.AddChild(new MeshInstance3D { Mesh = model.Mesh, VisibilityRangeEnd = ViewMeters });
        var placed = new Placed { Def = def, Model = model, Body = body, Rest = new Transform3D(turn, at), Seconds = SecondsOf(def) };
        body.Transform = At(placed, 0f);
        body.CollisionLayer = Layer(placed, true);
        AddChild(body);
        _all.Add(placed);
        _byId[def.Id] = placed;
        if (def.Kind == DoorKind.Spinner && def.Inverted || def.Type == 130) _spinning.Add(placed);
    }

    private static uint Layer(Placed door, bool solid) => PickLayer | (solid && door.Model.Solid ? SolidLayer : 0u);

    // ---------------------------------------------------------------- movement

    private static float SecondsOf(DoorDef def) => def.Kind == DoorKind.Lift ? def.Travel / LiftUnitsPerSecond : def.Type switch
    {
        40 or 45 or 59 => .4f,
        30 => 3f,
        >= 10 and <= 27 => 1.5f,
        >= 60 and <= 99 => 2f,
        _ => 1f,
    };

    /// <summary>Where the door is when it has moved this far, from closed (0) to open (1).</summary>
    internal Transform3D At(Placed door, float moved)
    {
        DoorDef def = door.Def;
        Transform3D rest = door.Rest;
        if (def.Inverted) moved = 1f - moved;
        // Doors start and stop gently. A lift moves evenly.
        float eased = def.Type == 59 ? moved : Mathf.SmoothStep(0f, 1f, moved);
        Transform3D Turned(Vector3 axis, float angle) => rest * new Transform3D(new Basis(axis, angle * eased), Vector3.Zero);
        Transform3D Shifted(Vector3 way) => rest with { Origin = rest.Origin + way * eased };
        switch (def.Type)
        {
            case <= 2 or 36: return Turned(Vector3.Up, Mathf.Pi / 2f);
            case <= 7: return Turned(Vector3.Up, -Mathf.Pi / 2f);
            case >= 10 and <= 27: return Shifted(rest.Basis * Vector3.Forward * door.Model.Bounds.Size.Z);
            // A drawbridge stands upright and falls forward around its foot.
            case 30 or 35: return Turned(Vector3.Back, Mathf.Pi / 2f);
            // A lever that leans one way goes over to the other side.
            case 40: return Turned(Vector3.Back, def.Incline == 0f ? Mathf.Pi / 2f : 2f * Mathf.Wrap(def.Incline * Mathf.Tau / 512f, -Mathf.Pi, Mathf.Pi));
            case 45: return Shifted(rest.Basis * Vector3.Right * .5f * _meters);
            case 59: return Shifted(Vector3.Up * def.Travel * _meters);
            case >= 60 and <= 99: return Shifted(Vector3.Up * door.Model.Bounds.Size.Y);
            default: return rest;
        }
    }

    private Transform3D Spun(Placed door)
    {
        float turn = (float)(_clock * SpinTurnsPerSecond % 1.0) * Mathf.Tau;
        if (door.Def.Type == 130)
        {
            // The incline is how far a pendulum swings out.
            float reach = door.Def.Incline == 0f ? Mathf.Pi / 3f : door.Def.Incline * Mathf.Tau / 512f;
            var hanging = new Basis(Vector3.Up, door.Def.Heading * Mathf.Tau / 512f);
            return new Transform3D(hanging * new Basis(Vector3.Back, reach * MathF.Sin((float)(_clock / PendulumSeconds % 1.0) * Mathf.Tau)), door.Rest.Origin);
        }
        return door.Rest * new Transform3D(new Basis(door.Def.Type <= 102 ? Vector3.Up : Vector3.Back, turn), Vector3.Zero);
    }

    // ---------------------------------------------------------------- opening

    /// <summary>Opens or closes a door, and what it is linked to. False when it cannot be moved this way.</summary>
    internal bool Use(Placed door)
    {
        if (!door.Def.Usable || door.Def.Kind == DoorKind.Teleporter) return false;
        Toggle(door, new HashSet<Placed>());
        return true;
    }

    private void Toggle(Placed door, HashSet<Placed> done)
    {
        done.Add(door);
        Set(door, !door.Open);
        if (Find(door.Def.Trigger) is not { } partner || done.Contains(partner)) return;
        if (partner.Def.TriggerType == DoorDef.OnlyTriggered && door.Def.TriggerType != 1) return;
        // The two leaves of a gate stay together. A lift goes the other way from wherever it is.
        if (partner.Def.Kind == DoorKind.Door && door.Def.Kind == DoorKind.Door) Set(partner, door.Open);
        else Toggle(partner, done);
    }

    private void Set(Placed door, bool open)
    {
        if (door.Open == open) return;
        door.Open = open;
        float stay = door.Def.Kind == DoorKind.Lift && door.Def.Stay is > 0f and < LiftStaySeconds ? LiftStaySeconds : door.Def.Stay;
        door.CloseIn = open && stay > 0f ? MathF.Max(stay, door.Seconds) : 0f;
        _busy.Add(door);
        if (Sound(door.Def, open) is { } sound) Sounded?.Invoke(sound, door, door.Def.Kind == DoorKind.Lift);
    }

    /// <summary>A creature walks up to the door. It opens what is not locked, and never lifts, levers or trapdoors.</summary>
    internal void OpenFor(Placed door)
    {
        if (door.Open || !door.Def.Usable || door.Def.IsLocked || door.Def.Kind != DoorKind.Door) return;
        Set(door, true);
        if (Find(door.Def.Trigger) is { Def.Kind: DoorKind.Door } partner && partner.Def.TriggerType != DoorDef.OnlyTriggered) Set(partner, true);
    }

    // The names of the original sound files, by open type.
    private static string? Sound(DoorDef def, bool open) => def.Type switch
    {
        0 or 5 => open ? "doorwd_o" : "doorwd_c",
        1 or 6 => open ? "doormt_o" : "doormt_c",
        2 or 7 or 74 => open ? "doorst_o" : "doorst_c",
        >= 10 and <= 27 or 72 => open ? "sldorsto" : "sldorstc",
        30 => "dbrdg_lp",
        35 => "trapdoor",
        40 or 45 => "lever",
        59 => def.Kind == DoorKind.Lift ? "elevloop" : "lever",
        >= 60 and <= 77 => "portc_lp",
        _ => null,
    };

    // The sound at the end of a movement.
    private static string? EndSound(DoorDef def) => def.Type switch { 30 => "dbrdgstp", >= 60 and <= 77 and not (72 or 74) => "portcstp", _ => null };

    // ---------------------------------------------------------------- each tick

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)Math.Min(delta, 1.0 / 30.0);
        _clock += delta;
        if (_player != null && !IsInstanceValid(_player)) _player = null;
        foreach (Placed door in _spinning)
            if (_player == null || door.Rest.Origin.DistanceSquaredTo(_player.GlobalPosition) < ViewMeters * ViewMeters) door.Body.GlobalTransform = Spun(door);
        if (_busy.Count == 0) return;
        foreach (Placed door in _busy.ToArray())
        {
            if (door.IsMoving)
            {
                door.Moved = Mathf.MoveToward(door.Moved, door.Open ? 1f : 0f, dt / door.Seconds);
                door.Body.GlobalTransform = At(door, door.Moved);
                if (!door.IsMoving && EndSound(door.Def) is { } sound) Sounded?.Invoke(sound, door, false);
                door.WaitsToBeSolid = true;
            }
            if (door.WaitsToBeSolid)
            {
                // A swinging door passes through the player, so that it cannot push them into a wall.
                bool solid = door.Def.Kind == DoorKind.Lift ? !Under(door) : !door.IsMoving && !Touches(door);
                door.Body.CollisionLayer = Layer(door, solid);
                door.WaitsToBeSolid = !solid || door.IsMoving;
            }
            if (door.Open && door.CloseIn > 0f && (door.CloseIn -= dt) <= 0f) Set(door, false);
            if (!door.IsMoving && !door.WaitsToBeSolid && door.CloseIn <= 0f) _busy.Remove(door);
        }
    }

    /// <summary>The player stands where a lift comes down, or inside its floor.</summary>
    private bool Under(Placed lift)
    {
        if (_player == null) return false;
        Vector3 feet = _player.GlobalPosition + Vector3.Up * .25f;
        return Finds(lift, PhysicsRayQueryParameters3D.Create(feet, feet + Vector3.Up * 2f, PickLayer)) && !Rides(lift);
    }

    /// <summary>The player stands on the lift.</summary>
    internal bool Rides(Placed lift)
    {
        if (_player == null) return false;
        Vector3 feet = _player.GlobalPosition;
        return Finds(lift, PhysicsRayQueryParameters3D.Create(feet + Vector3.Up * .25f, feet + Vector3.Down * .4f, PickLayer));
    }

    private bool Finds(Placed door, PhysicsRayQueryParameters3D ray)
    {
        using (ray)
        {
            var hit = GetWorld3D().DirectSpaceState.IntersectRay(ray);
            return hit.Count != 0 && hit["collider"].AsGodotObject() == door.Body;
        }
    }

    private bool Touches(Placed door)
    {
        if (_player?.GetNodeOrNull<CollisionShape3D>("PlayerCapsule") is not { } capsule) return false;
        if (!door.Bounds.Grow(1f).HasPoint(capsule.GlobalPosition) && !door.Bounds.Grow(2f).HasPoint(_player.GlobalPosition)) return false;
        using var query = new PhysicsShapeQueryParameters3D { Shape = capsule.Shape, Transform = capsule.GlobalTransform, CollisionMask = PickLayer };
        return GetWorld3D().DirectSpaceState.IntersectShape(query).Any(hit => hit["collider"].AsGodotObject() == door.Body);
    }

    // ---------------------------------------------------------------- choosing

    /// <summary>The object under the pointer, unless a wall hides it.</summary>
    internal (Placed Door, Vector3 At)? Pick(Camera3D camera, Vector2 screen)
    {
        Vector3 from = camera.ProjectRayOrigin(screen);
        return Pick(from, from + camera.ProjectRayNormal(screen) * camera.Far);
    }

    internal (Placed Door, Vector3 At)? Pick(Vector3 from, Vector3 to)
    {
        using var query = PhysicsRayQueryParameters3D.Create(from, to, 1 | PickLayer);
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (hit.Count == 0) return null;
        GodotObject body = hit["collider"].AsGodotObject();
        return _all.Find(d => d.Body == body) is { } door ? (door, hit["position"].AsVector3()) : null;
    }

    /// <summary>The closest thing to use from here, for the key that needs no aim. Lifts work by their levers or a click.</summary>
    internal Placed? Nearest(Vector3 at, float reach)
        => _all.Where(d => d.Def.Usable && d.Def.Kind is DoorKind.Door or DoorKind.Lever)
            .Select(d => (Door: d, Far: Distance(d, at))).Where(d => d.Door.Def.Usable && d.Far <= reach).OrderBy(d => d.Far).FirstOrDefault().Door;

    internal static float Distance(Placed door, Vector3 at)
    {
        Aabb box = door.Bounds;
        return at.DistanceTo(at.Clamp(box.Position, box.End));
    }
}
