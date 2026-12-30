using System.Numerics;

namespace CampCheck.Game.Content;

/// <summary>What the spawn code needs to know about the ground. Missing answers are NaN.</summary>
/// <param name="Surface">The ground in the open, never a treetop or a roof. Also the top of what may be a castle or a loose hill.</param>
internal sealed record WorldProbe(
    Func<float, float, float, float, float> Floor,
    Func<float, float, float> Surface,
    Func<Vector3, bool> IsWet,
    Func<Vector3, Vector3, bool> IsBlocked)
{
    /// <summary>Like Surface, but no answer where it is not certain that it is the ground.</summary>
    public Func<float, float, float> Ground { get; init; } = Surface;
    /// <summary>The ground above a place that lies under it, and NaN for every other place.</summary>
    public Func<float, float, float, float> GroundOver { get; init; } = (_, _, _) => float.NaN;
    /// <summary>Like Floor, but also finds ground as steep as a church roof.</summary>
    public Func<float, float, float, float, float> Steep { get; init; } = (_, _, _, _) => float.NaN;
    /// <summary>The way from one place to another on a patrol, for a fish or for anything else. Null where nobody knows any.</summary>
    public Func<Vector3, Vector3, bool, World.ZonePaths.Way?> Way { get; init; } = (_, _, _) => null;
    /// <summary>Ways that a server keeps from one time to the next. Null in a player's own game.</summary>
    public World.RouteBook? Routes { get; init; }
    /// <summary>The closest ground beside a tree for a place inside its trunk, otherwise the place itself.</summary>
    public Func<Vector3, Vector3> OutOfTrunk { get; init; } = at => at;
    public Func<Vector3, bool> InTrunk { get; init; } = _ => false;
}

/// <summary>A walk to one place, in offsets, and how many corners of the way lie behind.</summary>
internal sealed class Bypass(float x, float z, World.ZonePaths.Way? way)
{
    internal readonly float X = x, Z = z;
    internal readonly World.ZonePaths.Way? Way = way;
    internal int At;
}

// Researched spawn points: shared timers, weighted rolls, hours, clock rules and wandering.
// docs/reference/zone-populations.md explains where the rules come from.
public sealed partial class ContentRuntime
{
    /// <summary>Beyond this distance nobody can see a mob walk, so it moves in bigger steps, and aimless ones stand still.</summary>
    private const float WatchedMeters = 150f;
    private const float DistantStep = .5f;
    /// <summary>A dead point of a limited group that is waiting for its group, not for a timer.</summary>
    internal const float Idle = -1f;

    private sealed class LimitedGroup
    {
        public SpawnGroup Group = null!;
        public readonly List<SpawnedNpc> Points = new();
        public SpawnedNpc? Last;
    }

    private readonly Dictionary<SpawnGroup, LimitedGroup> _limited = new();
    private readonly Dictionary<int, int> _conditionValues = new();
    private readonly List<SpawnedNpc> _populated = new();
    private readonly WorldProbe? _probe;
    private readonly Func<NpcDef, FactionCon>? _regard;
    private ZonePopulation? _population;
    /// <summary>Set in a private copy. There every boss is present, and nothing comes back after its death.</summary>
    private readonly RaidGate? _copy;
    /// <summary>Bosses that whoever opened this copy has to wait for. No death brings them.</summary>
    internal HashSet<int> Barred { get; } = [];
    /// <summary>Nobody comes back while this is set.</summary>
    internal bool Deserted { get; set; }
    private float _clockTimer;
    internal readonly Dictionary<int, float> _eventLocks = new();
    /// <summary>How long arrivals cannot be called again, by creature type, for a save.</summary>
    internal Dictionary<int, float>? SaveLocks() => _eventLocks.Any(l => l.Value > 0f) ? _eventLocks.Where(l => l.Value > 0f).ToDictionary() : null;
    internal void RestoreLocks(Dictionary<int, float>? saved, float slept)
    {
        _eventLocks.Clear();
        foreach (var (type, left) in saved ?? []) if (left > slept) _eventLocks[type] = left - slept;
    }

    /// <summary>Where the player is. Movement far from here is coarser.</summary>
    internal Vector3 Viewer { get; set; }
    /// <summary>Where the players are, on a server.</summary>
    internal IReadOnlyList<Vector3>? Viewers { get; set; }
    /// <summary>A server runs the creatures of this zone.</summary>
    internal bool IsShared { get; set; }
    /// <summary>A spawn left the world without dying.</summary>
    internal event Action<SpawnedNpc>? Vanished;
    internal IReadOnlyList<SpawnedNpc> Populated => _populated;
    internal ZonePopulation? Population => _population;
    /// <summary>The zone's research, which also holds the routes that only quest scripts use.</summary>
    internal ZonePopulation? QuestRoutes => _zone.Scripted;

    private SpawnedNpc AddPoint(NpcDef def, float originX, float originZ, WorldSave.Spawn? saved)
    {
        var npc = new SpawnedNpc { Def = def, OriginX = originX, OriginZ = originZ, OffsetX = def.OffsetX, OffsetZ = def.OffsetZ, IsAlive = false, KillCredited = false };
        var point = def.Point!;
        _population ??= point.Zone;
        _populated.Add(npc);
        if (IsLost(npc))
        {
            npc.Off = npc.Lost = true;
            return npc;
        }
        if (point.Event != null) npc.RespawnTimer = Idle;
        if (point.Group.Limit > 0)
        {
            npc.RespawnTimer = Idle;
            if (!_limited.TryGetValue(point.Group, out var group)) _limited[point.Group] = group = new LimitedGroup { Group = point.Group };
            group.Points.Add(npc);
        }
        // The look a saved spawn had is needed before its model is built. The rest is restored later.
        if (saved != null && point.Zone.Types.TryGetValue(saved.OccupantType, out var type) && point.Group.Entries.Any(e => e.Type == saved.OccupantType))
        {
            npc.Def = def.As(type, GuardBook.Restore(type.Id, saved.Level > 0 ? saved.Level : type.Level));
            Weigh(npc);
            npc.RespawnTimer = saved.Respawn;
            if (!saved.Dead) Stand(npc);
        }
        else if (saved != null) npc.RespawnTimer = saved.Respawn;
        else npc.Fresh = true;
        npc.Route = def.RoamPathId == null ? null : _zone.FindRoamPath(def.RoamPathId);
        return npc;
    }

    /// <summary>First rolls for every point a save did not already settle.</summary>
    private void OpenZone()
    {
        if (_population == null) return;
        foreach (var c in _population.Conditions.Values) _conditionValues[c.Id] = c.ValueAt(GameClock.Minutes);
        bool first = _populated.Any(n => n.Fresh);
        if (first)
            foreach (var e in _population.Events.Where(e => e.Cycle > 0)) ReturnSet(e);
        foreach (var npc in _populated)
        {
            if (!npc.Fresh) continue;
            npc.Fresh = false;
            if (npc.Def.Point!.Group.Limit == 0 && npc.Def.Point.Event == null && IsActive(npc.Def.Point)) Roll(npc);
        }
        foreach (var group in _limited.Values) FillGroup(group);
        _opened = true;
    }

    /// <summary>How often a place of a closed expansion looks whether it has opened.</summary>
    internal const float ClosedSeconds = 20f;

    /// <summary>Whether this creature belongs to an expansion that is not open.</summary>
    private static bool IsClosed(SpawnedNpc npc)
    {
        bool closed = false;
        foreach (var e in npc.Def.Point!.Group.Entries)
        {
            if (e.Type != npc.Def.OccupantType) continue;
            if (Expansions.Has(e.Opens)) return false;
            closed = true;
        }
        return closed;
    }

    private bool _opened;
    private bool IsActive(SpawnPoint point) => point.Condition == 0 || _conditionValues.GetValueOrDefault(point.Condition) >= point.ConditionMin;

    private void TickPopulation(float dt)
    {
        if (_population == null || IsShared) return;
        _clockTimer -= dt;
        if (_clockTimer <= 0f)
        {
            _clockTimer = 1f;
            foreach (int type in _eventLocks.Keys.ToList()) _eventLocks[type] -= 1f;
            ReadClock();
            // The host has closed the expansion they came with. One in a fight leaves after it.
            foreach (var npc in _populated)
                if (npc.IsAlive && !npc.Busy && !npc.Off && npc.Def.Point!.Event == null && IsClosed(npc)) Vanish(npc, waits: false);
        }
        foreach (var group in _copy == null && !Deserted ? _limited.Values.ToArray() : [])
        {
            foreach (var npc in group.Points)
            {
                if (npc.IsAlive || npc.Off || npc.Cleared || npc.RespawnTimer < 0f) continue;
                npc.RespawnTimer = MathF.Max(0f, npc.RespawnTimer - dt * RespawnPace.Of(npc.Def));
                if (npc.RespawnTimer > 0f) continue;
                npc.RespawnTimer = Idle;
                group.Last = npc;
            }
            FillGroup(group);
        }
        foreach (var npc in _populated)
        {
            var point = npc.Def.Point!;
            if (!npc.IsAlive)
            {
                if (npc.Off || npc.Cleared || Deserted || point.Group.Limit > 0) continue;
                if (point.Event != null)
                {
                    if (npc.RespawnTimer < 0f) continue;
                    npc.RespawnTimer = MathF.Max(0f, npc.RespawnTimer - (point.Event.Cycle > 0 ? dt * RespawnPace.Of(npc.Def) : dt));
                    if (npc.RespawnTimer > 0f) continue;
                    npc.RespawnTimer = Idle;
                    if (point.Event.Cycle > 0) ReturnSet(point.Event);
                    else Occupy(npc, point.Zone.Types[point.Event.Spawn[0]], point.Event.Attacks);
                    continue;
                }
                // Killed in a private copy.
                if (_copy != null && npc.RespawnTimer < 0f) continue;
                npc.RespawnTimer = MathF.Max(0f, npc.RespawnTimer - dt * RespawnPace.Of(npc.Def));
                if (npc.RespawnTimer <= 0f && IsActive(point)) Roll(npc);
                continue;
            }
            npc.Age += dt;
            if (npc.Busy) { npc.Debt = 0f; continue; }
            // It was in a fight or on its way back when the others left.
            if (npc.Cleared) { Vanish(npc, waits: false); continue; }
            if (npc.Errand != null) { RunErrand(npc, dt); continue; }
            if (npc.Halted) continue;
            // A boss waits in a private copy, where those who could call it again may all be dead.
            if (point.Group.DespawnSeconds > 0f && npc.Age > point.Group.DespawnSeconds && _copy?.Bosses.Contains(npc.Def.OccupantType) != true) { Vanish(npc); continue; }
            Wander(npc, dt);
        }
    }

    private List<SpawnedNpc> PointsOf(SpawnEvent e) => _populated.Where(n => n.Def.Point!.Event == e).ToList();

    /// <summary>Brings back a set of creatures that lives and returns together.</summary>
    private void ReturnSet(SpawnEvent e)
    {
        float roll = _rolls.NextSingle() * e.Sets.Sum(s => s.Weight);
        var set = e.Sets[^1];
        foreach (var s in e.Sets) { set = s; if ((roll -= s.Weight) < 0f) break; }
        int type = set.Types[_rolls.Next(set.Types.Length)];
        foreach (var npc in PointsOf(e).Take(set.Count)) Occupy(npc, _population!.Types[type]);
    }

    /// <summary>What follows from a death: the timer of a returning set, and anything the death brings.</summary>
    internal void FollowDeath(SpawnedNpc dead)
    {
        var point = dead.Def.Point;
        if (point == null && !IsNative(dead))
        {
            FollowStranger(dead);
            return;
        }
        if (point?.Event is { } own)
        {
            // Only the last of a set starts its timer.
            dead.RespawnTimer = own.Cycle > 0 && !PointsOf(own).Any(n => n != dead && (n.IsAlive || n.RespawnTimer >= 0f)) ? own.Cycle : Idle;
        }
        else if (point != null && GuardBook.Find(dead.Def.OccupantType)?.RespawnSeconds is > 0 and var soon) dead.RespawnTimer = soon;
        else if (point != null && dead.Def.Creature is { RespawnSeconds: > 0 and var timer }) dead.RespawnTimer = timer;
        // Nothing comes back to a private copy, except what a script or another death brings.
        if (_copy != null && point != null) dead.RespawnTimer = Idle;
        foreach (var e in _population!.Events)
        {
            if (Array.IndexOf(e.On, dead.Def.OccupantType) < 0) continue;
            if (e.While.Length > 0)
            {
                if (point != null && _populated.Any(n => n.IsAlive && !n.Busy && e.While.Contains(n.Def.OccupantType))) dead.RespawnTimer = 1f;
                continue;
            }
            if (e.Last && _populated.Any(n => n.IsAlive && n != dead && e.On.Contains(n.Def.OccupantType)) || _rolls.NextSingle() * 100f >= e.Chance) continue;
            int type = e.Spawn[_rolls.Next(e.Spawn.Length)];
            if (Barred.Contains(type)) continue;
            if (e.Unique && _populated.Any(n => n.IsAlive && n.Def.OccupantType == type)) continue;
            var free = PointsOf(e).Where(n => !n.IsAlive && n != dead).ToList();
            if (e.DelayMax > 0f)
            {
                // The same arrival may have several causes, and they share one timer and one lock.
                var waiting = _populated.Where(n => n.Def.Point!.Event is { DelayMax: > 0f } other && other.Spawn[0] == type);
                if (_eventLocks.GetValueOrDefault(type) > 0f || waiting.Any(n => n.RespawnTimer >= 0f) || free.Count == 0) continue;
                _eventLocks[type] = e.Lock;
                free[0].RespawnTimer = float.Lerp(e.DelayMin, e.DelayMax, _rolls.NextSingle());
                continue;
            }
            int count = _rolls.Next(e.CountMin, e.CountMax + 1);
            for (int i = 0; i < count && free.Count > 0; i++)
            {
                var npc = free[e.HasPlaces ? _rolls.Next(free.Count) : 0];
                free.Remove(npc);
                Occupy(npc, _population.Types[type], e.Attacks);
                if (e.HasPlaces) continue;
                // Side by side around the body.
                float angle = i * MathF.Tau / Math.Max(1, count), gap = count > 1 ? 1.2f : 0f;
                npc.OffsetX = dead.OffsetX + MathF.Sin(angle) * gap;
                npc.OffsetZ = dead.OffsetZ + MathF.Cos(angle) * gap;
                npc.Yaw = dead.Yaw;
                Settle(npc, dead.WorldY);
                (npc.HomeX, npc.HomeY, npc.HomeZ, npc.HomeYaw) = (npc.OffsetX, npc.WorldY, npc.OffsetZ, npc.Yaw);
            }
        }
    }

    /// <summary>What a creature brings after hearing the right words.</summary>
    internal void Answer(SpawnedNpc speaker)
    {
        if (speaker.Def.Point == null && !IsNative(speaker)) return;
        foreach (var e in _population!.Events.Where(e => e.Say != 0 && e.Say == speaker.Def.OccupantType))
        {
            int type = e.Spawn[0];
            if (Barred.Contains(type)) continue;
            if (e.Unique && _populated.Any(n => n.IsAlive && n.Def.OccupantType == type)) continue;
            if (PointsOf(e).FirstOrDefault(n => !n.IsAlive) is { } free) Occupy(free, _population.Types[type], e.Attacks);
        }
    }

    private void ReadClock()
    {
        foreach (var c in _population!.Conditions.Values)
        {
            int before = _conditionValues.GetValueOrDefault(c.Id), value = c.IsScripted ? before : c.ValueAt(GameClock.Minutes);
            _conditionValues[c.Id] = value;
            Condition(c, before, value);
        }
    }

    private void Condition(SpawnCondition c, int before, int value)
    {
        foreach (var npc in _populated)
        {
            var point = npc.Def.Point!;
            if (point.Condition != c.Id || c.Change == 0) continue;
            bool active = value >= point.ConditionMin;
            if (!active && npc.IsAlive && !npc.Busy) Vanish(npc, waits: false);
            if (!active && c.Clears)
            {
                npc.Cleared = true;
                if (!npc.IsAlive) npc.RespawnTimer = point.Group.Limit > 0 ? Idle : 0f;
            }
            // Coming on fills the point at once, whatever its timer says.
            if (active && before < point.ConditionMin && !npc.IsAlive && c.Change >= 2) npc.RespawnTimer = point.Group.Limit > 0 ? Idle : 0f;
        }
    }

    /// <summary>Fills free places in a limited group. The member picks its point first, then the point rolls.</summary>
    private void FillGroup(LimitedGroup group)
    {
        int taken = group.Points.Count(p => p.IsAlive || p.RespawnTimer >= 0f);
        while (taken < group.Group.Limit)
        {
            var free = group.Points.Where(p => !p.IsAlive && !p.Off && !p.Cleared && p.RespawnTimer < 0f && IsActive(p.Def.Point!)).ToList();
            if (free.Count == 0) return;
            // Groups of several never refill the point that has just come up. A group of one may.
            if (group.Group.Limit > 1 && free.Count > 1 && group.Last != null) free.Remove(group.Last);
            group.Last = null;
            Roll(free[_rolls.Next(free.Count)]);
            taken++;
        }
    }

    /// <summary>Picks an occupant by weight among those allowed at this hour. An empty result starts the timer again.</summary>
    private void Roll(SpawnedNpc npc)
    {
        var point = npc.Def.Point!;
        int hour = GameClock.HourOf(GameClock.Minutes);
        float total = 0f;
        var open = new List<SpawnEntry>();
        foreach (var e in point.Group.Entries)
        {
            if (!e.IsOpen(hour) || Barred.Contains(e.Type)) continue;
            if (e.Type != 0 && point.Zone.Types[e.Type].Limit is > 0 and var limit && _populated.Count(n => n.IsAlive && n.Def.OccupantType == e.Type) >= limit) continue;
            open.Add(e);
            total += e.Weight;
        }
        if (_copy != null && point.Group.Entries.Where(e => _copy.Bosses.Contains(e.Type) || _copy.Keep.Contains(e.Type)).ToList() is { Count: > 0 } bosses) (open, total) = (bosses, bosses.Sum(e => e.Weight));
        float roll = _rolls.NextSingle() * total;
        int type = 0;
        foreach (var e in open)
        {
            type = e.Type;
            if ((roll -= e.Weight) < 0f) break;
        }
        // A place whose expansion is closed looks again soon, so that its people are there when the host opens it.
        if (type == 0) { npc.RespawnTimer = point.Group.Entries.Any(e => Expansions.Has(e.Opens)) ? NextTimer(point) : ClosedSeconds; return; }
        Occupy(npc, point.Zone.Types[type]);
        if (_opened && point.Zone.Repop is var (caller, rule) && caller == type)
            foreach (var other in _populated.Where(n => n.Def.Point!.Condition == rule && !n.Busy))
            {
                if (other.IsAlive) Vanish(other, waits: false);
                else other.RespawnTimer = other.Def.Point!.Group.Limit > 0 ? Idle : 0f;
            }
    }

    /// <summary>Brings a creature to life on a point.</summary>
    internal void Occupy(SpawnedNpc npc, CreatureType type, bool attacks = false)
    {
        int before = npc.Def.OccupantType, level = npc.Def.Level;
        bool fought = npc.Def.IsAttackable, reshaped = npc.Def.IsReshaped;
        // Boss rules rewrite a boss's numbers, so they have to be applied again every time.
        bool boss = npc.Def.IsRaidBoss || type.Raid;
        npc.Def = npc.Def.As(type, GuardBook.Find(type.Id)?.Now?.Roll(_rolls) ?? _rolls.Next(type.Level, Math.Max(type.Level, type.MaxLevel) + 1));
        Weigh(npc);
        npc.Def.Hostile |= attacks;
        Stand(npc);
        Appeared?.Invoke(npc);
        if (before != type.Id || level != npc.Def.Level || attacks || boss || reshaped || fought != npc.Def.IsAttackable) OccupantChanged?.Invoke(npc);
    }

    /// <summary>
    /// Sets whether this creature attacks the player on sight. Scowls do, and threatening ones sometimes do.
    /// Merchants never start a fight. Returns whether that changed.
    /// </summary>
    internal bool Weigh(SpawnedNpc npc)
    {
        var def = npc.Def;
        var before = (def.Hostile, def.Wary);
        if (def.Point != null || def.Creature != null)
        {
            var con = _regard == null || def.Creature == null || def.IsMerchant ? FactionCon.Indifferent : _regard(def);
            def.Hostile = con == FactionCon.Scowls || def.Point?.Event?.Attacks == true || def.Ambushes;
            def.Wary = con == FactionCon.Threatening;
        }
        else if (_regard != null && def.FactionGroup > 0 && !def.IsMerchant)
        {
            // Of Greater Faydark's creatures only the orcs attack, and they do not hesitate.
            if (def.Kind != NpcKind.Mob) (def.Hostile, def.Wary) = (_regard(def) == FactionCon.Scowls, _regard(def) == FactionCon.Threatening);
            else if (def.SocialGroup == "orc") def.Hostile = _regard(def) >= FactionCon.Threatening;
        }
        return before != (def.Hostile, def.Wary);
    }

    private void Stand(SpawnedNpc npc)
    {
        var point = npc.Def.Point!;
        npc.OffsetX = npc.Def.OffsetX;
        npc.OffsetZ = npc.Def.OffsetZ;
        npc.CurrentHp = npc.Def.MaxHp;
        npc.IsAlive = true;
        npc.RespawnTimer = npc.WaitTimer = npc.Age = npc.Debt = 0f;
        npc.PathIndex = npc.Goal = 0;
        npc.PathDirection = 1;
        npc.Heading = null;
        npc.Errand = null;
        npc.Halted = npc.Runs = npc.Cleared = false;
        npc.Rest = npc.Def is { SourcePoint: { } place, RoamPathId: null } ? CreatureLooks.PoseAt(point.Zone.ZoneCode, place) : CreatureLooks.Standing;
        npc.Busy = npc.Swimming = false;
        npc.Bypass = null;
        npc.Route = npc.Def.RoamPathId == null ? null : _zone.FindRoamPath(npc.Def.RoamPathId);
        PlaceAtPoint(npc);
        if (npc.Route is { Points.Count: > 0 } route)
        {
            if (point.Group.StartsAnywhere)
            {
                npc.PathIndex = _rolls.Next(route.Points.Count);
                BeginAt(route.Points[npc.PathIndex]);
            }
            else
            {
                // Start with a point it can walk to, not one behind solid rock.
                bool nearest = route.Wander is WanderKind.RandomPath, walks = !Flies(npc) && !IsFish(npc);
                // On a route without an order the first stop is a random one too. Otherwise all who share it would gather at its first point.
                bool chosen = route.Wander is (WanderKind.Random or WanderKind.NearestTen or WanderKind.NearestFive) && FirstStop(npc, route, walks);
                if (!chosen && (nearest || walks && !HasGround(npc, route, -1, 0)))
                {
                    var near = Nearest(npc, route, 12);
                    int good = walks ? near.FindIndex(i => HasGround(npc, route, -1, i)) : 0;
                    npc.PathIndex = near[good >= 0 ? good : Math.Max(0, near.FindIndex(i => IsFooting(npc, route.Points[i])))];
                    // Around a corner from all of them. It begins on its route instead.
                    if (good < 0 && point.Event == null && route.Wander is not (WanderKind.OneWayRespawn or WanderKind.OneWayVanish)) BeginAt(route.Points[npc.PathIndex]);
                }
            }
            npc.Goal = npc.PathIndex;
        }
        else if (point.Box is { } box && _openCountry)
        {
            // In open country a roamer comes up anywhere in its range where there is ground.
            for (int i = 0; i < 12; i++)
            {
                float x = float.Lerp(box.X1, box.X2, _rolls.NextSingle()), z = float.Lerp(box.Z1, box.Z2, _rolls.NextSingle());
                float y = Floats(npc) ? HeightAt(npc, OriginX + x, OriginZ + z, npc.WorldY, npc.WorldY, 1.2f)
                    : _probe?.Ground(OriginX + x, OriginZ + z) ?? float.NaN;
                if (float.IsNaN(y) || (Floats(npc) ? !IsDeep(npc, OriginX + x, y, OriginZ + z) : _probe!.IsWet(new Vector3(OriginX + x, y + .6f, OriginZ + z)))) continue;
                if (!Floats(npc) && float.IsNaN(_probe!.Floor(OriginX + x, OriginZ + z, y, .5f))) continue;
                if (_probe!.InTrunk(new Vector3(OriginX + x, y, OriginZ + z))) continue;
                (npc.OffsetX, npc.OffsetZ, npc.WorldY) = (x, z, y);
                Settle(npc, y);
                break;
            }
        }
        if (npc.Def.RoamPathId == null) StepOutOfTrunk(npc);
        npc.HomeY = npc.WorldY;
        npc.HomeX = npc.OffsetX;
        npc.HomeZ = npc.OffsetZ;

        void BeginAt(PathPointDef start)
        {
            npc.OffsetX = start.OffsetX;
            npc.OffsetZ = start.OffsetZ;
            npc.WorldY = start.FloorHint ?? npc.WorldY;
            Settle(npc, npc.WorldY);
        }
    }

    /// <summary>Picks a random stop to walk to first. False when a few tries found none with ground on the way.</summary>
    private bool FirstStop(SpawnedNpc npc, RoamPathDef route, bool walks)
    {
        int count = route.Points.Count;
        var near = route.Wander is WanderKind.Random ? null : Nearest(npc, route, route.Wander is WanderKind.NearestTen ? 10 : 5);
        for (int i = 0; i < 4; i++)
        {
            int stop = near == null ? _rolls.Next(count) : near[_rolls.Next(near.Count)];
            if (walks && !HasGround(npc, route, -1, stop)) continue;
            npc.PathIndex = stop;
            return true;
        }
        return false;
    }

    private bool _openCountry => IsOpenCountry(_zone.ZoneCode);
    internal static bool IsOpenCountry(string zone) => CampCheck.Shared.OutdoorZones.IsOpenCountry(zone);

    /// <summary>Whether something solid stands within an arm's length of a spot, in one direction.</summary>
    internal bool IsWalled(Vector3 at, Vector3 way) => _probe?.IsBlocked(at, way) == true;

    private void PlaceAtPoint(SpawnedNpc npc)
    {
        npc.WorldX = OriginX + npc.OffsetX;
        npc.WorldZ = OriginZ + npc.OffsetZ;
        float hint = npc.Def.GroundHintY ?? _originY;
        npc.WorldY = hint;
        npc.Yaw = npc.Def.SpawnYaw;
        npc.HomeYaw = npc.Yaw;
        if (Floats(npc))
        {
            Sink(npc, hint, hint, 1.2f);
            // The sirens of the Ocean of Tears sit on dry land.
            if (npc.Swimming) return;
        }
        float floor = _probe?.Floor(npc.WorldX, npc.WorldZ, hint, 1.2f) ?? float.NaN;
        // Some points hover a little too high or sit in the floor. Look further before trusting the bare number.
        if (float.IsNaN(floor)) floor = _probe?.Floor(npc.WorldX, npc.WorldZ, hint, 4f) ?? float.NaN;
        if (float.IsNaN(floor)) floor = _probe?.Floor(npc.WorldX, npc.WorldZ, hint, 15f) ?? float.NaN;
        bool found = !float.IsNaN(floor);
        if (!found && !Flies(npc))
        {
            if (!FindGround(npc, hint)) Sink(npc, hint, hint, 1.2f);
            return;
        }
        if (found && !(npc.Def.Creature is { Flies: true } && hint - floor > 1.2f)) npc.WorldY = floor;
        npc.Swimming = !Flies(npc) && IsDeep(npc, npc.WorldX, npc.WorldY, npc.WorldZ);
        StepOutOfTrunk(npc);
    }

    /// <summary>EverQuest puts a few creatures inside trees, where nobody could see or reach them. One in the water keeps its depth.</summary>
    private void StepOutOfTrunk(SpawnedNpc npc)
    {
        Vector3 at = new(npc.WorldX, npc.WorldY, npc.WorldZ);
        if (_probe?.OutOfTrunk(at) is not { } beside || beside == at) return;
        if (npc.Swimming)
        {
            beside.Y = Math.Max(beside.Y, at.Y);
            if (_probe.InTrunk(beside) || !IsDeep(npc, beside.X, beside.Y, beside.Z)) return;
        }
        (npc.WorldX, npc.WorldY, npc.WorldZ) = (beside.X, beside.Y, beside.Z);
        (npc.OffsetX, npc.OffsetZ) = (beside.X - OriginX, beside.Z - OriginZ);
    }

    private void Settle(SpawnedNpc npc, float hint, float reach = 2.5f)
    {
        npc.WorldX = OriginX + npc.OffsetX;
        npc.WorldZ = OriginZ + npc.OffsetZ;
        float from = npc.WorldY;
        npc.WorldY = hint;
        Sink(npc, from, hint, reach);
    }

    private float NextTimer(SpawnPoint point)
        => MathF.Max(1f, point.RespawnSeconds + (_rolls.NextSingle() - .5f) * point.VarianceSeconds);

    /// <summary>Takes a living spawn out of the world with no death, kill or corpse.</summary>
    internal void Vanish(SpawnedNpc npc, bool waits = true)
    {
        if (!npc.IsAlive) return;
        npc.IsAlive = false;
        npc.CurrentHp = 0;
        if (npc.Def.Point is not { } point) npc.RespawnTimer = waits ? MathF.Max(1f, npc.Def.RespawnSeconds) : float.PositiveInfinity;
        else npc.RespawnTimer = point.Event != null ? Idle : waits ? NextTimer(point) : point.Group.Limit > 0 ? Idle : 0f;
        Vanished?.Invoke(npc);
        npc.LootSeed = Random.Shared.Next();
    }

    // ------------------------------------------------------------------------------------------------ wandering

    private void Wander(SpawnedNpc npc, float dt)
    {
        bool grid = npc.Route is { Points.Count: > 0 };
        if (!grid && npc.Def.Point!.Box == null) return;
        float pace = PaceOf(npc);
        if (pace <= 0.01f) return;
        bool watched = Viewers == null ? Sees(Viewer) : Viewers.Any(Sees);
        bool Sees(Vector3 at) => MathF.Abs(npc.WorldX - at.X) < WatchedMeters && MathF.Abs(npc.WorldZ - at.Z) < WatchedMeters;
        if (!watched)
        {
            if (!grid) return;
            npc.Debt += dt;
            if (npc.Debt < DistantStep) return;
            dt = npc.Debt;
        }
        npc.Debt = 0f;
        if (npc.WaitTimer > 0f)
        {
            npc.WaitTimer -= dt;
            if (npc.WaitTimer > 0f) return;
            npc.WaitTimer = 0f;
        }
        if (grid) FollowGrid(npc, npc.Route!, pace * dt);
        else Roam(npc, npc.Def.Point!.Box!.Value, npc.Def.Point.Group.PauseMin, npc.Def.Point.Group.PauseMax, pace * dt);
    }

    /// <summary>A direction of someone who stands at the last stop of a way that leads nowhere else.</summary>
    private const int AtEnd = 0;

    private void FollowGrid(SpawnedNpc npc, RoamPathDef route, float move)
    {
        if (npc.PathIndex < 0 || npc.PathIndex >= route.Points.Count) npc.PathIndex = 0;
        // It has rested at the end of its way, and that was all.
        if (npc.PathDirection == AtEnd) { Vanish(npc); return; }
        var target = route.Points[npc.PathIndex];
        float goalY = target.FloorHint ?? npc.WorldY;
        if (!WalkTo(npc, target.OffsetX, target.OffsetZ, goalY, move)) return;
        npc.WaitTimer = PauseAt(route, target.WaitSeconds);
        if (target.EqWaypoint is { } p && p[3] >= 0 && npc.WaitTimer > 0) npc.Yaw = p[3] * MathF.Tau / 512 - MathF.PI / 2;
        int stop = npc.PathIndex;
        if (route.Wander is WanderKind.OneWayRespawn or WanderKind.OneWayVanish && stop == route.Points.Count - 1)
        {
            // A moment at least, because scripts hear of the arrival a little later and may still want something of it.
            npc.WaitTimer = MathF.Max(npc.WaitTimer, .5f);
            npc.PathDirection = AtEnd;
            Arrived?.Invoke(npc, stop);
            return;
        }
        NextWaypoint(npc, route);
        Arrived?.Invoke(npc, stop);
    }

    private readonly Dictionary<(Vector3 From, Vector3 To, bool Fish), World.ZonePaths.Way?> _ways = new();

    /// <summary>The next corner on the way around something solid, or null when it can go straight to the place.</summary>
    private Vector3? CornerOf(SpawnedNpc npc, float x, float z, float y)
    {
        if (_probe == null || Flies(npc)) return null;
        if (npc.Bypass is not { } b || b.X != x || b.Z != z)
        {
            static float Round(float v) => MathF.Round(v * 2f) / 2f;
            Vector3 from = npc.WorldPosition, to = new(OriginX + x, y, OriginZ + z);
            var key = (new Vector3(Round(from.X), Round(from.Y), Round(from.Z)), to, IsFish(npc));
            if (!_ways.TryGetValue(key, out var way))
            {
                if (_ways.Count > 30_000) _ways.Clear();
                // A server keeps the ways between the stops of a route. Where else somebody goes is never the same twice.
                way = _probe.Routes != null && IsAtStop(npc)
                    ? _probe.Routes.Get((ToGodot(key.Item1), ToGodot(to), key.Item3), () => _probe.Way(from, to, key.Item3)) : _probe.Way(from, to, key.Item3);
                _ways[key] = way;
            }
            npc.Bypass = b = new Bypass(x, z, way);
        }
        return b.Way is { IsKnown: true } known && b.At < known.Corners.Length ? known.Corners[b.At] : null;
    }

    private static Godot.Vector3 ToGodot(Vector3 v) => new(v.X, v.Y, v.Z);
    private bool IsAtStop(SpawnedNpc npc) => npc.Route is { } route && route.Points.Any(p => MathF.Abs(p.OffsetX - npc.OffsetX) < .5f && MathF.Abs(p.OffsetZ - npc.OffsetZ) < .5f);

    /// <summary>Like StepTowards, but around walls and other obstacles.</summary>
    private bool WalkTo(SpawnedNpc npc, float x, float z, float goalY, float move)
    {
        if (CornerOf(npc, x, z, goalY) is not { } corner) return StepTowards(npc, x, z, goalY, move);
        if (!StepTowards(npc, corner.X - OriginX, corner.Z - OriginZ, corner.Y, move)) return false;
        var bypass = npc.Bypass!;
        return ++bypass.At >= bypass.Way!.Corners.Length && bypass.Way.EndsEarly;
    }

    /// <summary>Walks part of the way to a place. True once it is there.</summary>
    private bool StepTowards(SpawnedNpc npc, float x, float z, float goalY, float move)
    {
        float dx = x - npc.OffsetX, dz = z - npc.OffsetZ;
        float left = MathF.Sqrt(dx * dx + dz * dz);
        // He climbs from one hall to the next without a stair.
        if (Awakening.IsAwake(npc)) left = MathF.Sqrt(left * left + (goalY - npc.WorldY) * (goalY - npc.WorldY));
        bool there = left <= move;
        float part = there ? 1f : move / left;
        float toX = there ? x : npc.OffsetX + dx * part, toZ = there ? z : npc.OffsetZ + dz * part;
        float line = float.Lerp(npc.WorldY, goalY, part);
        // On the way the ground underfoot counts, at the end the height of the place itself.
        float y = HeightAt(npc, OriginX + toX, OriginZ + toZ, npc.WorldY, line, there ? 2.5f : MathF.Max(1.2f, move * 2f), there);
        // A fish turns back where the water ends.
        if (float.IsNaN(y) && IsFish(npc)) return true;
        if (left > .05f) npc.Yaw = MathF.Atan2(dx, dz);
        npc.OffsetX = toX;
        npc.OffsetZ = toZ;
        npc.WorldX = OriginX + toX;
        npc.WorldZ = OriginZ + toZ;
        npc.WorldY = float.IsNaN(y) ? line : y;
        npc.Swimming = !Flies(npc) && IsDeep(npc, npc.WorldX, npc.WorldY, npc.WorldZ);
        return there;
    }

    private float PauseAt(RoamPathDef route, float seconds)
    {
        if (seconds <= 0f) return 0f;
        return route.Pause switch
        {
            PauseKind.RandomHalf => seconds - _rolls.NextSingle() * seconds / 2f,
            PauseKind.Random => _rolls.NextSingle() * seconds,
            _ => seconds,
        };
    }

    /// <summary>Picks the next point of a route. One that can only be reached through solid rock is passed over where the route leaves a choice.</summary>
    private void NextWaypoint(SpawnedNpc npc, RoamPathDef route)
    {
        int now = npc.PathIndex, count = route.Points.Count;
        Choose(npc, route);
        if (_probe == null || count < 3 || Flies(npc) || IsFish(npc) || HasGround(npc, route, now, npc.PathIndex)) return;
        int first = npc.PathIndex;
        switch (route.Wander)
        {
            case WanderKind.Circular:
                // The way from the last point back to the first often is no way at all. Go back the way it came.
                npc.PathDirection = -npc.PathDirection;
                Again(now);
                if (HasGround(npc, route, now, npc.PathIndex)) return;
                npc.PathDirection = -npc.PathDirection;
                break;
            case WanderKind.Random or WanderKind.NearestTen or WanderKind.NearestFive:
                for (int i = 0; i < 12; i++)
                {
                    Again(now);
                    if (npc.PathIndex != now && HasGround(npc, route, now, npc.PathIndex)) return;
                }
                break;
        }
        npc.PathIndex = first;

        void Again(int from)
        {
            npc.PathIndex = from;
            Choose(npc, route);
        }
    }

    private void Choose(SpawnedNpc npc, RoamPathDef route)
    {
        int count = route.Points.Count, now = npc.PathIndex;
        if (count <= 1) { npc.PathIndex = 0; return; }
        int Other(Func<PathPointDef, bool> fits)
        {
            var list = Enumerable.Range(0, count).Where(i => i != now && fits(route.Points[i])).ToList();
            return list.Count == 0 ? -1 : list[_rolls.Next(list.Count)];
        }
        switch (route.Wander)
        {
            case WanderKind.Patrol:
                if (now == count - 1) npc.PathDirection = -1;
                else if (now == 0) npc.PathDirection = 1;
                npc.PathIndex = now + npc.PathDirection;
                break;
            case WanderKind.Random:
                npc.PathIndex = Other(_ => true);
                break;
            case WanderKind.Center:
                npc.PathIndex = now == 0 ? Other(_ => true) : 0;
                break;
            case WanderKind.RandomCenter:
                bool center = route.Points[now].IsCenter;
                npc.PathIndex = Math.Max(0, Other(p => p.IsCenter != center));
                break;
            case WanderKind.NearestTen:
            case WanderKind.NearestFive:
                var near = Nearest(npc, route, route.Wander == WanderKind.NearestTen ? 10 : 5).Where(i => i != now).ToList();
                npc.PathIndex = near.Count == 0 ? now : near[_rolls.Next(near.Count)];
                break;
            case WanderKind.RandomPath:
                // Head for a random waypoint, but by way of every one in between.
                if (now == npc.Goal)
                {
                    int goal = route.Points[now].IsCenter ? -1 : Other(p => p.IsCenter);
                    if (goal < 0) goal = Other(p => !p.IsCenter && p.WaitSeconds >= 0);
                    if (goal < 0) return;
                    npc.Goal = goal;
                }
                npc.PathIndex = now + Math.Sign(npc.Goal - now);
                break;
            default:
                npc.PathIndex = (now + (npc.PathDirection < 0 ? count - 1 : 1)) % count;
                break;
        }
    }

    private static List<int> Nearest(SpawnedNpc npc, RoamPathDef route, int count)
        => Enumerable.Range(0, route.Points.Count).OrderBy(i =>
        {
            var p = route.Points[i];
            float dx = p.OffsetX - npc.OffsetX, dz = p.OffsetZ - npc.OffsetZ, dy = (p.FloorHint ?? npc.WorldY) - npc.WorldY;
            return dx * dx + dy * dy + dz * dz;
        }).Take(count).ToList();

    /// <summary>Walks to a random place in its range, rests, then picks another. Walls and cliffs end the walk early.</summary>
    private void Roam(SpawnedNpc npc, (float X1, float X2, float Z1, float Z2) box, float pauseMin, float pauseMax, float move)
    {
        npc.Heading ??= new Vector2(float.Lerp(box.X1, box.X2, _rolls.NextSingle()), float.Lerp(box.Z1, box.Z2, _rolls.NextSingle()));
        float dx = npc.Heading.Value.X - npc.OffsetX, dz = npc.Heading.Value.Y - npc.OffsetZ, left = MathF.Sqrt(dx * dx + dz * dz);
        bool stop = left <= move;
        if (!stop)
        {
            float x = npc.WorldX + dx / left * move, z = npc.WorldZ + dz / left * move, y = npc.WorldY;
            npc.ProbeTimer -= move;
            if (_probe != null && npc.ProbeTimer <= 0f)
            {
                // Looks at least 0.6 m ahead, and again before it has walked that far.
                npc.ProbeTimer = .35f;
                float ahead = MathF.Max(1f, (move + .4f) / .6f);
                stop = _probe.IsBlocked(new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ), new Vector3(dx / left * ahead, 0, dz / left * ahead));
            }
            bool wet = _probe?.IsWet(new Vector3(x, y + .6f, z)) == true;
            if (Floats(npc))
            {
                y = HeightAt(npc, x, z, y, y, MathF.Max(1.2f, move * 2f));
                stop |= float.IsNaN(y) || !IsDeep(npc, x, y, z);
            }
            else
            {
                float floor = _probe?.Floor(x, z, y, MathF.Max(.6f, move * 1.5f)) ?? float.NaN;
                // Land creatures turn back at the water's edge unless they already stand in it.
                stop |= float.IsNaN(floor) || wet && !_probe!.IsWet(new Vector3(npc.WorldX, y + .6f, npc.WorldZ));
                y = floor;
                // Some low branches, rocks and roofs can be walked up from a slope. A roamer turns back there.
                stop |= !stop && IsOnTop(npc, x, y, z) && !IsOnTop(npc);
                // Bridges and hills are hollow, and their thin ends let a creature slip inside.
                stop |= !stop && !float.IsNaN(_probe!.GroundOver(x, y, z)) && float.IsNaN(_probe.GroundOver(npc.WorldX, npc.WorldY, npc.WorldZ));
            }
            if (!stop)
            {
                (npc.WorldX, npc.WorldY, npc.WorldZ) = (x, y, z);
                npc.OffsetX = x - OriginX;
                npc.OffsetZ = z - OriginZ;
                npc.Yaw = MathF.Atan2(dx, dz);
                npc.Swimming = !Flies(npc) && IsDeep(npc, x, y, z);
                return;
            }
        }
        npc.Heading = null;
        npc.ProbeTimer = 0f;
        npc.WaitTimer = float.Lerp(pauseMin, MathF.Max(pauseMin, pauseMax), _rolls.NextSingle());
        if (left > move) npc.WaitTimer = MathF.Min(npc.WaitTimer, 4f);
    }
}
