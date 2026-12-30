using CampCheck.Game.Content;
using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The doors, levers, lifts and other objects that EverQuest's server places in a zone, with EverQuest's own models.
/// They move as their open type says. <see cref="DoorBook"/> knows what is open, and the caller decides who may open what.
/// </summary>
public partial class ZoneDoors : Node3D
{
    /// <summary>The physics layer of closed doors and lifts. Sight and creatures ignore it.</summary>
    internal const uint SolidLayer = 8;
    /// <summary>The physics layer that the mouse sees, also while a door moves.</summary>
    internal const uint PickLayer = 16;

    // EverQuest's client decides these and nobody wrote them down, so they are estimates.
    private const float SpinTurnsPerSecond = .1f;
    private const float PendulumSeconds = 3f;
    private const float FallSeconds = .25f, LieSeconds = 2f, RiseSeconds = 3f;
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
        internal bool IsMoving => Moved != (Open ? 1f : 0f);
        internal bool WaitsToBeSolid { get; set; }
        internal Aabb Bounds => Body.GlobalTransform * Model.Bounds;
        /// <summary>A block that hangs under the ceiling and comes down on whoever walks below.</summary>
        internal bool Falls => Def.Type == 140;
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
    private readonly List<Placed> _byTouch = new();
    // The lifts, which stay solid while they move.
    private readonly List<Placed> _traps = new();
    private readonly Dictionary<Placed, (float Depth, float Since)> _falling = new();
    private readonly float _meters;
    private CharacterBody3D? _player;
    private double _clock;

    private readonly DoorDef[] _defs;
    private DoorBook _book;
    /// <summary>Set while a server keeps the doors: asks it to move one, for the player or for a creature. <see cref="Show"/> brings the answer.</summary>
    internal Action<int, bool>? Ask { get; private set; }

    internal Placed? Find(int id) => _byId.GetValueOrDefault(id);

    /// <param name="player">Doors never close on the player.</param>
    internal ZoneDoors(IEnumerable<DoorDef> doors, EqObjectModels source, EqZoneMapper mapper, CharacterBody3D? player)
    {
        Name = "ZoneDoors";
        _player = player;
        _meters = mapper.ToWorld(0f, 0f, 1f).DistanceTo(mapper.ToWorld(0f, 0f, 0f));
        var models = new DoorModels(source, _meters);
        var missing = new SortedSet<string>();
        _defs = doors.ToArray();
        _book = Fresh();
        foreach (DoorDef def in _defs)
        {
            // Invisible objects matter only when a click on them does something.
            if (!def.Present || def.Kind == DoorKind.Hidden) continue;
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
        {
            // The orb of the Sleeper's Tomb and the shell inside have looks of their own.
            Node3D look = (Node3D?)ShrineOrbNode.Make(def, model) ?? (Node3D?)WardDomeNode.Make(def, model) ?? new MeshInstance3D { Mesh = model.Mesh, VisibilityRangeEnd = ViewMeters };
            body.AddChild(look);
            foreach (var bow in model.Rainbows) body.AddChild(RainbowVolumes.Hang(bow));
        }
        var placed = new Placed { Def = def, Model = model, Body = body, Rest = new Transform3D(turn, at), Seconds = DoorBook.SecondsOf(def) };
        body.Transform = At(placed, 0f);
        body.CollisionLayer = Layer(placed, true);
        AddChild(body);
        _all.Add(placed);
        _byId[def.Id] = placed;
        if (def.ByTouch && def.Usable) _byTouch.Add(placed);
        if (def.Kind == DoorKind.Lift) _traps.Add(placed);
        if (def.Kind == DoorKind.Spinner && def.Inverted || def.Type == 130) _spinning.Add(placed);
    }

    private static uint Layer(Placed door, bool solid) => PickLayer | (solid && door.Model.Solid && !door.Def.ByTouch ? SolidLayer : 0u);

    // ---------------------------------------------------------------- movement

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

    internal bool IsFalling(Placed block) => _falling.ContainsKey(block);

    /// <summary>The block comes down, lies there for a moment and goes up again. It passes through the player meanwhile.</summary>
    internal void Fall(Placed block, float depth)
    {
        if (_falling.TryAdd(block, (depth, 0f))) block.Body.CollisionLayer = Layer(block, false);
    }

    private void MoveFalling(float dt)
    {
        foreach (var (block, (depth, since)) in _falling.ToArray())
        {
            float now = since + dt, up = now - FallSeconds - LieSeconds;
            float down = up > 0f ? 1f - up / RiseSeconds : MathF.Min(1f, now / FallSeconds);
            Transform3D rest = At(block, 0f);
            block.Body.GlobalTransform = rest with { Origin = rest.Origin + Vector3.Down * depth * MathF.Max(0f, down) };
            if (down > 0f) { _falling[block] = (depth, now); continue; }
            _falling.Remove(block);
            block.Body.CollisionLayer = Layer(block, true);
        }
    }

    // ---------------------------------------------------------------- opening

    private DoorBook Fresh()
    {
        var book = new DoorBook(_defs);
        book.Changed += (id, open) => Show(id, open);
        return book;
    }

    /// <summary>Hands the doors to a server, or takes them back. All of them are shut then.</summary>
    internal void Share(Action<int, bool>? ask)
    {
        Ask = ask;
        _book = Fresh();
        foreach (Placed door in _all) if (door.Open) Show(door.Def.Id, false, float.MaxValue);
    }

    /// <summary>Opens or closes a door, and what it is linked to. False when it cannot be moved this way.</summary>
    internal bool Use(Placed door)
    {
        if (Ask == null) return _book.Use(door.Def.Id);
        if (!door.Def.Usable || door.Def.Kind == DoorKind.Teleporter) return false;
        Ask(door.Def.Id, false);
        return true;
    }

    /// <summary>A script moves the door.</summary>
    internal void Force(int id, bool open) => _book.Force(id, open);

    /// <summary>A creature walks up to the door.</summary>
    internal void OpenFor(Placed door)
    {
        if (Ask != null) Ask(door.Def.Id, true);
        else _book.OpenFor(door.Def.Id);
    }

    /// <summary>A door begins to open or close, or did so some seconds ago.</summary>
    internal void Show(int id, bool open, float since = 0f)
    {
        if (Find(id) is not { } door || door.Open == open && since == 0f) return;
        door.Open = open;
        _busy.Add(door);
        if (since > 0f)
        {
            float moved = Math.Min(1f, since / door.Seconds);
            door.Moved = open ? moved : 1f - moved;
            door.Body.GlobalTransform = At(door, door.Moved);
            door.WaitsToBeSolid = true;
        }
        else if (Sound(door.Def, open) is { } sound) Sounded?.Invoke(sound, door, door.Def.Kind == DoorKind.Lift);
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
        MoveFalling(dt);
        if (Ask == null) _book.Tick(dt);
        MoveDoors(dt);
        FreePlayer(dt);
    }

    private void MoveDoors(float dt)
    {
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
                bool solid = door.Def.Kind == DoorKind.Lift ? !Under(door) && (door.IsMoving || !Holds(door)) : !door.IsMoving && !Touches(door) && !Holds(door);
                door.Body.CollisionLayer = Layer(door, solid);
                door.WaitsToBeSolid = !solid || door.IsMoving;
            }
            if (!door.IsMoving && !door.WaitsToBeSolid) _busy.Remove(door);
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

    // ---------------------------------------------------------------- players caught in a lift

    // Long enough that a lift can still lift somebody who stands on its edge.
    private const float HeldSeconds = .1f, HeldAtRestSeconds = .4f;
    private const float FreeUpMeters = 30f, FreeDownMeters = 90f;
    private readonly Dictionary<Placed, float> _held = new();
    private readonly Dictionary<DoorModel, (Vector3[] Faces, float Sign)> _faces = new();

    /// <summary>
    /// A lift can press the player against a ceiling, or come to rest around them, and its beams are hollow. Whoever is caught goes up or down to the
    /// nearest place to stand. A lift that comes down passes through the player first and lets go at the end.
    /// </summary>
    private void FreePlayer(float dt)
    {
        if (_player is not PlayerController { Phasing: false } player) { _held.Clear(); return; }
        foreach (Placed door in _traps)
        {
            bool falls = door.IsMoving && At(door, door.Open ? 1f : 0f).Origin.Y < door.Body.GlobalPosition.Y;
            if (falls || !door.Bounds.Grow(1f).HasPoint(player.GlobalPosition) || !Holds(door)) { _held.Remove(door); continue; }
            float held = _held[door] = _held.GetValueOrDefault(door) + dt;
            if (held < (door.IsMoving ? HeldSeconds : HeldAtRestSeconds)) continue;
            _held.Remove(door);
            // The spot has to be clear of this lift too, also while it lets the player pass.
            door.Body.CollisionLayer = Layer(door, true);
            if (SafeSpot(player.GlobalPosition) is { } spot) player.TeleportTo(spot, nameof(FreePlayer));
            else
            {
                // Nowhere to go: at least they can walk out.
                door.Body.CollisionLayer = Layer(door, false);
                door.WaitsToBeSolid = true;
                _busy.Add(door);
            }
        }
    }

    /// <summary>The door cuts through the player's body, or the body is inside a hollow part of it.</summary>
    internal bool Holds(Placed door)
    {
        if (_player?.GetNodeOrNull<CollisionShape3D>("PlayerCapsule")?.Shape is not CapsuleShape3D body) return false;
        if (!door.Bounds.Grow(1f).HasPoint(_player.GlobalPosition) && !door.Bounds.HasPoint(_player.GlobalPosition + Vector3.Up * body.Height)) return false;
        // Smaller than the body, because whoever stands on a lift or leans on it touches it too.
        using var core = new CapsuleShape3D { Radius = body.Radius - .1f, Height = body.Height - .35f };
        using var query = new PhysicsShapeQueryParameters3D
        {
            Shape = core, Transform = new Transform3D(Basis.Identity, _player.GlobalPosition + Vector3.Up * (.25f + core.Height / 2f)), CollisionMask = PickLayer,
        };
        return GetWorld3D().DirectSpaceState.IntersectShape(query).Any(hit => hit["collider"].AsGodotObject() == door.Body)
            || Encloses(door, _player.GlobalPosition + Vector3.Up * body.Height / 2f);
    }

    /// <summary>The closest faces above and below both look away from the point.</summary>
    private bool Encloses(Placed door, Vector3 point)
    {
        if (!door.Bounds.HasPoint(point)) return false;
        if (!_faces.TryGetValue(door.Model, out var shape))
        {
            Vector3[] faces = door.Model.Shape.GetFaces();
            float volume = 0f;
            for (int i = 0; i + 2 < faces.Length; i += 3) volume += faces[i].Dot(faces[i + 1].Cross(faces[i + 2]));
            _faces[door.Model] = shape = (faces, MathF.Sign(volume));
        }
        Transform3D into = door.Body.GlobalTransform.AffineInverse();
        Vector3 at = into * point, up = (into.Basis * Vector3.Up).Normalized();
        float above = float.MaxValue, below = float.MaxValue;
        bool closedAbove = false, closedBelow = false;
        for (int i = 0; i + 2 < shape.Faces.Length; i += 3)
        {
            Vector3 a = shape.Faces[i], ab = shape.Faces[i + 1] - a, ac = shape.Faces[i + 2] - a, normal = ab.Cross(ac);
            float slope = normal.Dot(up);
            if (MathF.Abs(slope) < 1e-6f) continue;
            float far = normal.Dot(a - at) / slope;
            Vector3 on = at + up * far - a;
            float u = on.Cross(ac).Dot(normal) / normal.LengthSquared(), v = ab.Cross(on).Dot(normal) / normal.LengthSquared();
            // The seam between two faces belongs to both.
            if (u < -.001f || v < -.001f || u + v > 1.001f) continue;
            bool outward = slope * shape.Sign * far > 0f;
            if (far > 0f && far < above) (above, closedAbove) = (far, outward);
            if (far < 0f && -far < below) (below, closedBelow) = (-far, outward);
        }
        return closedAbove && closedBelow;
    }

    /// <summary>The nearest floor above or below with room for the player, or one beside it when that is much closer.</summary>
    private Vector3? SafeSpot(Vector3 feet)
    {
        if (_player?.GetNodeOrNull<CollisionShape3D>("PlayerCapsule")?.Shape is not CapsuleShape3D body) return null;
        var space = GetWorld3D().DirectSpaceState;
        const uint solids = PlayerController.Solids;
        using var room = new CapsuleShape3D { Radius = body.Radius, Height = body.Height };
        using var query = new PhysicsShapeQueryParameters3D { Shape = room, CollisionMask = solids };
        Vector3? best = null;
        float least = float.MaxValue;
        foreach (float far in new[] { 0f, .5f, 1f, 1.5f, 2f, 3f, 4f, 6f })
        {
            // A step aside counts double.
            if (far * 2f >= least) break;
            for (int k = 0; k < (far == 0f ? 1 : 12); k++)
            {
                Vector3 side = new Vector3(MathF.Sin(k * Mathf.Tau / 12f), 0f, MathF.Cos(k * Mathf.Tau / 12f)) * far;
                Vector3 from = feet + side + Vector3.Up * FreeUpMeters, end = feet + side + Vector3.Down * FreeDownMeters;
                for (int i = 0; i < 40; i++)
                {
                    using var ray = PhysicsRayQueryParameters3D.Create(from, end, solids);
                    var hit = space.IntersectRay(ray);
                    if (hit.Count == 0) break;
                    Vector3 floor = hit["position"].AsVector3();
                    from = floor + Vector3.Down * .02f;
                    float cost = MathF.Abs(floor.Y - feet.Y) + far * 2f;
                    if (hit["normal"].AsVector3().Y < .7f || cost >= least) continue;
                    // On a slope the round bottom of the body needs a little more.
                    Vector3 spot = floor + Vector3.Up * (.05f + body.Radius * (1f / hit["normal"].AsVector3().Y - 1f));
                    query.Transform = new Transform3D(Basis.Identity, spot + Vector3.Up * body.Height / 2f);
                    if (space.IntersectShape(query, 1).Count != 0 || _traps.Any(d => Encloses(d, query.Transform.Origin))) continue;
                    // Not into the trunk of a tree beside the lift.
                    using var way = PhysicsRayQueryParameters3D.Create(query.Transform.Origin - side, query.Transform.Origin, 1);
                    if (far > 0f && space.IntersectRay(way).Count != 0) continue;
                    (best, least) = (spot, cost);
                }
            }
        }
        return best;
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

    /// <summary>The teleporter that a body standing here touches, of those that need no click.</summary>
    internal Placed? Touched(Vector3 feet)
    {
        foreach (Placed door in _byTouch)
        {
            Aabb box = door.Bounds;
            Vector3 on = feet.Clamp(box.Position, box.End);
            if (new Vector2(on.X - feet.X, on.Z - feet.Z).LengthSquared() < .4f * .4f && box.End.Y > feet.Y && box.Position.Y < feet.Y + 1.7f) return door;
        }
        return null;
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
