using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// How mobs chase, how guards defend their posts, and how both get home again.
public partial class GameplaySession
{
    /// <summary>A hair slower than an unbuffed player, so running works but never opens a gap quickly.</summary>
    internal const float ChaseSpeed = CharacterState.BaseRunSpeedMetersPerSecond * 0.96f;
    internal static float ChaseSpeedOf(CombatMob mob) => mob.Raid is { RunsPercent: > 0f and var more } ? CharacterState.BaseRunSpeedMetersPerSecond * (1f + more / 100f) : ChaseSpeed;
    /// <summary>Guards match the player, so they can run down whatever is chasing one.</summary>
    internal const float GuardSpeed = CharacterState.BaseRunSpeedMetersPerSecond;
    internal const float GuardWatchMeters = 12f;
    /// <summary>The farthest a guard goes from its post, five times the distance at which it notices mobs.</summary>
    internal const float GuardPostMeters = GuardWatchMeters * 5f;
    /// <summary>How long the body of a guard's kill lies there with the guard standing over it.</summary>
    internal const float GuardCorpseSeconds = 5f;
    private const float RaidLeashMeters = 60f;
    private static float LeashOf(CombatMob mob) => mob.Raid is { LeashMeters: > 0f and var own } ? own : RaidLeashMeters;
    /// <summary>Open ground has no walls that keep a boss near its home.</summary>
    internal static bool NoLeashForTest;
    private const float StepMeters = 1.25f;
    private const float WadeMeters = 0.6f;
    private const float StuckSeconds = 0.6f;
    private const float TrailSpacing = 0.75f;
    private const int TrailLimit = 4000;
    internal const float FleeHealth = 0.2f;
    private const float AllyMeters = 15f;
    private const float CallMeters = 12f;
    /// <summary>Everyone is slower in water and lava, so the chase stays as close as it is on land.</summary>
    private float SwimPace(SpawnedNpc npc) => _world.Regions?.CarriesAndBurns(At(npc) + Vector3.Up * WadeMeters) == true ? PlayerController.LavaSwimSpeedFactor : PlayerController.SwimSpeedFactor;

    private sealed class Pursuit
    {
        public Vector3 Home;
        public float HomeYaw;
        public bool ReturningAfterExit;
        /// <summary>In reach and standing its ground until the target leaves reach again.</summary>
        public bool Holding;
        /// <summary>The creature it is fighting, when that is not the player.</summary>
        public SpawnedNpc? Foe;
        /// <summary>It goes after its foe itself. A mob that a guard picked out waits for the guard.</summary>
        public bool Hunts;
        /// <summary>A quest script started this fight, so either side can die in it and neither gives up.</summary>
        public bool ToDeath;
        public float SwingTimer = 0.6f;
        public float ScanTimer;
        public bool Falling;
        public float FallSpeed;
        public float FallTo;
        public Vector3 CheckedAt;
        public float CheckTimer;
        /// <summary>Seconds left of walking straight through scenery, the last resort that keeps a chase alive.</summary>
        public float Ghost;
        /// <summary>Position in the player's trail, or -1 when heading straight for them.</summary>
        public int Crumb = -1;
        public Walk? Walk;
        /// <summary>The way it follows, and the one it has asked for.</summary>
        public ZonePaths.Way? Way, Asked;
        public int Step;
        /// <summary>Seconds until it may ask again, and seconds it has stood waiting for an answer.</summary>
        public float AskTimer, Waited;
        public int Failures, Stuck;
        /// <summary>No way leads there.</summary>
        public bool CutOff;

        public void Forget()
        {
            Way = Asked = null;
            AskTimer = Waited = 0f;
            Failures = Stuck = 0;
            CutOff = false;
        }
        /// <summary>The ladder it is on.</summary>
        public LadderClimb? Climb;
        /// <summary>The lift it takes because no way leads there on foot, and how long it does without one.</summary>
        public LiftRide? Ride;
        public float NoLift;
        public float Side = 1f;
        public Vector3 FleeDirection;
        public float FleeTimer;
        public float CorneredTimer;
        public float CallTimer;
        /// <summary>A guard standing over its kill.</summary>
        public Vector3 Corpse;
        public float VigilTimer;
    }

    private static readonly float[] SteerDegrees = { 0f, 30f, -30f, 60f, -60f, 90f, -90f };

    private readonly Dictionary<string, Pursuit> _pursuits = new(StringComparer.OrdinalIgnoreCase);

    // Where the player has walked. A mob that cannot go straight follows this up ramps and across bridges.
    // Crumb numbers keep counting as old crumbs are dropped from the front.
    private sealed class Walk
    {
        public readonly List<Vector3> Crumbs = new();
        public int Start;
    }

    private Walk _walk = new();
    private List<Vector3> _trail => _walk.Crumbs;
    private int _trailStart { get => _walk.Start; set => _walk.Start = value; }

    internal static float BodyRadius(NpcDef def)
        => RaidMobs.Find(def.NpcTypeId) is { BodyMeters: > 0f } boss ? boss.BodyMeters : Math.Clamp(MathF.Max(EqModelSizes.Height(def.ModelCode, def.HeightFeet) * .22f, EqModelSizes.Length(def.ModelCode, def.HeightFeet) * .18f), .2f, 4.5f);

    /// <summary>In water or lava, or in fire that one swims in.</summary>
    internal bool IsWet(Vector3 feet) => _world.Regions?.Carries(feet + Vector3.Up * WadeMeters) == true;
    internal SpawnedNpc? FoeOf(string npcId) => _pursuits.GetValueOrDefault(npcId)?.Foe;
    internal bool IsBusy(string npcId) => Content.FindNpc(npcId)?.Busy == true;

    private static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
    private static float Planar(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();

    internal void Place(SpawnedNpc npc, Vector3 p)
    {
        npc.WorldX = p.X; npc.WorldY = p.Y; npc.WorldZ = p.Z;
        npc.OffsetX = p.X - Content.OriginX;
        npc.OffsetZ = p.Z - Content.OriginZ;
        if (_combatMobs.TryGetValue(npc.Id, out CombatMob? mob)) { mob.X = p.X; mob.Y = p.Y; mob.Z = p.Z; mob.Yaw = npc.Yaw; }
    }

    private static void Face(SpawnedNpc npc, Vector3 point)
    {
        float dx = point.X - npc.WorldX, dz = point.Z - npc.WorldZ;
        if (dx * dx + dz * dz > 0.01f) npc.Yaw = MathF.Atan2(dx, dz);
    }

    /// <summary>Takes a spawn off its patrol and remembers where to come back to.</summary>
    private Pursuit Engage(SpawnedNpc npc)
    {
        if (!_pursuits.TryGetValue(npc.Id, out Pursuit? p))
        {
            // Patrollers resume where they broke off. Everyone else has a fixed post, even after a reload mid-chase.
            bool patrol = npc.Route != null;
            _pursuits[npc.Id] = p = new Pursuit
            {
                Home = patrol || npc.Haunt != null || npc.Def.Point != null ? HomeOf(npc) : new Vector3(Content.OriginX + npc.Def.OffsetX, npc.HomeY, Content.OriginZ + npc.Def.OffsetZ),
                HomeYaw = patrol || npc.Def.Point?.Box != null ? npc.Yaw : npc.Def.SpawnYaw,
                CheckedAt = At(npc),
            };
        }
        npc.Busy = true;
        return p;
    }

    /// <summary>Walkers resume where they broke off. Researched spawns that stand still go back to where they came up.</summary>
    private Vector3 HomeOf(SpawnedNpc npc) => npc.Route != null || npc.Haunt != null || npc.Def.Point!.Box != null ? At(npc)
        : new Vector3(Content.OriginX + npc.HomeX, npc.HomeY, Content.OriginZ + npc.HomeZ);

    private void EndPursuit(SpawnedNpc npc)
    {
        StepOff(npc);
        _pursuits.Remove(npc.Id);
        npc.Busy = false;
        Content.Rest(npc);
    }

    /// <summary>After loading a save, sends displaced spawns that are not fighting back to their posts.</summary>
    private WorldSave.ReturnPoint? CaptureReturn(SpawnedNpc npc,bool engaged)
    {
        if(!_pursuits.TryGetValue(npc.Id,out var pursuit) && !engaged) return null;
        var home=pursuit?.Home??At(npc);
        return new(home.X-Content.OriginX,home.Y,home.Z-Content.OriginZ,
            pursuit?.HomeYaw??npc.Yaw,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    }

    private void ResumePosts(WorldSave save)
    {
        _pursuits.Clear();
        _trail.Clear();
        foreach (SpawnedNpc npc in Content.Npcs)
        {
            npc.Busy = npc.Swimming = false;
            if (npc.IsAlive)
            {
                Content.ComeDown(npc);
                Content.Rest(npc);
            }
            if (!npc.IsAlive || !save.Actors.TryGetValue(npc.Id,out var state)) continue;
            var post=state.ReturnTo;
            bool displaced=npc.Route==null && npc.Def.Point?.Box==null && MathF.Abs(npc.OffsetX-npc.Def.OffsetX)+MathF.Abs(npc.OffsetZ-npc.Def.OffsetZ)>.5f;
            if(post==null && !state.Aggro && !state.AggroPet && !displaced) continue;
            var p=Engage(npc);
            p.ReturningAfterExit=true;
            if(post!=null)
            {
                p.Home=new Vector3(Content.OriginX+post.X,post.Y,Content.OriginZ+post.Z);
                p.HomeYaw=post.Yaw;
            }
            else if(npc.Route is {} route && route.Points.Count>0)
            {
                // Legacy saves lack the precise break point. Rejoin the saved patrol leg.
                var point=route.Points[Math.Clamp(npc.PathIndex,0,route.Points.Count-1)];
                p.Home=new Vector3(Content.OriginX+point.OffsetX,point.FloorHint??npc.HomeY,Content.OriginZ+point.OffsetZ);
            }
            float speed=npc.Def.Kind==NpcKind.Guard ? GuardSpeed : ChaseSpeed;
            double away=post==null ? 0 : Math.Max(0,(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()-(double)post.StartedMs)/1000);
            // Unloaded zones have no physics ticks. Avoid replaying an entire absence.
            if(away*speed>=At(npc).DistanceTo(p.Home))
            {
                Place(npc,p.Home);
                npc.Yaw=p.HomeYaw;
                EndPursuit(npc);
            }
            else if(away>0) GoHome(npc,p,speed,(float)Math.Min(away,5));
        }
    }

    // ------------------------------------------------------------------------------------------------ mobs

    private void TickPursuit(SpawnedNpc npc, CombatMob mob, float dt)
    {
        if (!npc.IsAlive || !mob.IsAlive)
        {
            mob.Aggroed = false;
            if (npc.Busy || _pursuits.Count > 0) EndPursuit(npc);
            return;
        }

        mob.Rival = null;
        // Whoever holds it by a charm moves it, see GameplaySession.Pets.cs.
        if (mob.IsCharmed)
        {
            var served = Engage(npc);
            StepOff(npc);
            served.Foe = null;
            served.Holding = false;
            served.Crumb = -1;
            return;
        }
        if (mob.Owner != null && FollowOwner(npc, mob, dt)) return;

        CombatEngine.WeighSitters(mob, mob.Holder ?? Combat);
        // Whoever holds the mob's attention: a test player, or the player.
        CombatEngine foe = mob.Holder ?? Combat;
        // Or a pet does.
        PetState? pet = mob.Aggroed && mob.AggroPet && foe.Pet is { IsAlive: true, Stands: true } hated ? hated : null;
        Vector3 player = pet != null ? new(pet.X, pet.Y, pet.Z) : new(foe.PlayerX, foe.PlayerY, foe.PlayerZ);
        Vector3 at = At(npc);
        bool playerUp = pet != null || foe.CanFight && (foe != Combat || _reviveTimer <= 0f && !IsServer);
        _pursuits.TryGetValue(npc.Id, out Pursuit? p);

        if (!playerUp)
        {
            if (mob.Aggroed) { mob.Aggroed = false; mob.AttackTimer = 0.8f; }
        }
        else if (!mob.Aggroed)
        {
            // A boss that has given up ignores the player until it is home.
            if ((mob.AttacksOnSight || mob.Wary) && (_bots.Count > 0 || !IsBeyond(at, player, NoticeMeters(npc) * MostNoticed))
                && !(p?.ReturningAfterExit==true || npc.Def.IsRaidBoss && npc.Busy && !Awakening.IsAwake(npc) || mob.StaysOut))
            {
                TryAggro(npc, mob, at, player);
                if (!mob.Aggroed && mob.AttacksOnSight && _bots.Count > 0) NoticeBots(npc, mob, at);
            }
        }
        else if (npc.Def.IsRaidBoss && !Awakening.IsAwake(npc) && !ArenaFight.Flies(npc.Id) && !NoLeashForTest && at.DistanceTo(Engage(npc).Home) > LeashOf(mob))
        {
            mob.Aggroed = false;
            mob.Effects.Clear();
            mob.PlayerDamage = 0;
            mob.Hp = npc.CurrentHp = mob.MaxHp;
            mob.ResetAbilities();
            if (mob.Pet != null) mob.Pet.Aggroed = false;
            Announce(npc, mob, $"{npc.Name} loses interest and returns home.");
        }
        else if (mob.AttacksOnSight && mob.Profile.Has(MobSpecial.TurnsToNearest))
        {
            // Whoever comes near is in the fight as well.
            if (_bots.Count > 0) NoticeBots(npc, mob, at);
            if (mob.Holder != null && Combat.CanFight && _reviveTimer <= 0f && !IsServer) TryAggro(npc, mob, at, new Vector3(Combat.PlayerX, Combat.PlayerY, Combat.PlayerZ));
        }

        if (mob.Aggroed && npc.Def.IsPeacefulGuard) Provoke(npc);
        // Townspeople at peace with the player are moved by TickGuards.
        if (npc.Def.Kind != NpcKind.Mob && !mob.Aggroed) return;
        if (!mob.Aggroed && p is not { Foe: not null } && p?.ReturningAfterExit != true && LookForQuarrel(npc, dt) is { } enemy) { StartQuarrel(npc, enemy); return; }

        if (mob.Aggroed)
        {
            p = Engage(npc);
            p.ReturningAfterExit=false;
            p.Foe = null;
            if (pet != null) p.Crumb = -1;
            CallFriends(npc, mob, p, at, dt);
            mob.Fleeing = mob.IsFeared || mob.Casting == null && WantsToRun(npc, mob, at);
            if (!mob.Fleeing) mob.Cornered = false;
            if (mob.Fleeing && !mob.IsRooted && !mob.IsStunned && !mob.IsMezzed) Flee(npc, mob, p, player, dt);
            else if (mob.Fleeing) mob.Cornered = !mob.IsFeared;
            // Casting roots a mob to the spot.
            else if (mob.Casting != null) Face(npc, player);
            else if (mob.CanMove) Chase(npc, p, player, CombatEngine.MeleeRange(mob), ChaseSpeedOf(mob) * (1f - mob.SnarePercent / 100f), dt, followTrail: pet == null && FollowWalk(p, foe));
            else if (!mob.IsControlled) Face(npc, player);
        }
        else if (p is { Foe: { } enemyOf } && (p.Hunts || p.ToDeath || enemyOf.Def.Kind != NpcKind.Guard))
        {
            mob.Fleeing = mob.Cornered = false;
            TickQuarrel(npc, mob, p, enemyOf, dt);
        }
        else if (p?.Foe is { } guard)
        {
            mob.Fleeing = mob.Cornered = false;
            // Fight back until the guard is gone.
            if (!guard.Busy || !_pursuits.TryGetValue(guard.Id, out Pursuit? g) || g.Foe != npc) { p.Foe = null; return; }
            Face(npc, At(guard));
            if (mob.IsControlled || at.DistanceTo(At(guard)) > CombatEngine.MeleeRange(mob)) return;
            p.SwingTimer -= dt;
            if (p.SwingTimer > 0f) return;
            p.SwingTimer = MathF.Max(0.5f, mob.AttackDelaySeconds);
            Act(npc.Id, AvatarAnimState.Attack);
        }
        // He has no home any more and goes on from where he stands.
        else if (npc.Busy && Awakening.IsAwake(npc)) EndPursuit(npc);
        else if (npc.Busy && mob.CanMove && mob.Casting == null) GoHome(npc, Engage(npc), ChaseSpeedOf(mob), dt);
    }

    /// <summary>Nothing makes a creature notice somebody from farther away than this many times its own distance, see <see cref="CombatEngine.NoticedFrom"/>.</summary>
    private const float MostNoticed = 2f;
    private static float NoticeMeters(SpawnedNpc npc) => npc.Def.AggroRangeMeters > .1f ? npc.Def.AggroRangeMeters : 8f;
    private static bool IsBeyond(Vector3 a, Vector3 b, float meters) => (a.X - b.X) * (a.X - b.X) + (a.Z - b.Z) * (a.Z - b.Z) > meters * meters;

    private void TryAggro(SpawnedNpc npc, CombatMob mob, Vector3 at, Vector3 player)
    {
        float aggro = NoticeMeters(npc);
        // Nearly all of a zone ends here, in every frame, before anything that takes longer.
        if (IsBeyond(at, player, aggro * MostNoticed)) return;
        if (mob.IsCharmed || mob.IsControlled || mob.IsLulled || mob.Aggroed && mob.Threat.ContainsKey(Combat) || Combat.GoesUnnoticedBy(mob)) return;
        aggro *= Combat.NoticedFrom(npc.Def.IsUndead || npc.Def.IsRaidBoss) * Combat.NoticeShare(mob);
        if (!Combat.PlayerSitting && npc.Def.LeavesAlone(Character.Level)) return;
        // On land a mob notices what is on its own level. In water it can look up and down as well.
        bool near = IsWet(at) && IsWet(player)
            ? at.DistanceTo(player) <= aggro
            : Planar(at, player) <= aggro && MathF.Abs(at.Y - player.Y) <= AggroVerticalMeters + Planar(at, player) * 0.4f;
        if (!near || !mob.AttacksOnSight && !LosesPatience(mob) || !HasLineOfSight(npc, player)) return;
        if (mob.IsRemote) { AskForFight(mob, Combat); return; }
        if (mob.Aggroed) { Combat.Anger(mob); return; }
        mob.Aggroed = true;
        mob.AttackTimer = MathF.Max(mob.AttackTimer, 1.0f);
        ShowMessage($"{npc.Name} attacks you!", 4.0);
    }

    /// <summary>What attacks the player on sight does the same to test players.</summary>
    private void NoticeBots(SpawnedNpc npc, CombatMob mob, Vector3 at)
    {
        float usual = NoticeMeters(npc);
        bool fooled = false, asked = false;
        foreach (TestPlayer b in _bots)
        {
            if (!b.Up || IsBeyond(at, At(b.Actor), usual * MostNoticed)) continue;
            if (!asked) (asked, fooled) = (true, mob.IsCharmed || mob.IsControlled || mob.IsLulled);
            if (fooled) return;
            if ( mob.Aggroed && mob.Threat.ContainsKey(b.Engine) || b.Engine.IsFeigned || b.Engine.GoesUnnoticedBy(mob) || !b.Engine.PlayerSitting && npc.Def.LeavesAlone(b.State.Level)) continue;
            Vector3 there = At(b.Actor);
            float aggro = usual * b.Engine.NoticedFrom(npc.Def.IsUndead || npc.Def.IsRaidBoss) * b.Engine.NoticeShare(mob);
            if (Planar(at, there) > aggro || MathF.Abs(at.Y - there.Y) > AggroVerticalMeters + Planar(at, there) * 0.4f || !HasLineOfSight(npc, there)) continue;
            if (mob.IsRemote) { AskForFight(mob, b.Engine); return; }
            b.Engine.Anger(mob);
            mob.AttackTimer = MathF.Max(mob.AttackTimer, 1.0f);
            return;
        }
    }

    /// <summary>A hurt mob runs once nobody of its own kind is fighting beside it.</summary>
    private bool WantsToRun(SpawnedNpc npc, CombatMob mob, Vector3 at)
    {
        int own = mob.Profile.Setting(MobSpecial.FleesAt, 0, 0);
        if (!npc.Def.RunsWhenHurt && own == 0 || mob.DebugUnkillable || mob.Owner != null || mob.Profile.Has(MobSpecial.NeverFlees)) return false;
        // A boss that ran past its leash would come back unhurt.
        if (npc.Def.IsRaidBoss && !Awakening.IsAwake(npc) && at.DistanceTo(Engage(npc).Home) > LeashOf(mob) * .6f) return false;
        float from = own > 0 ? own / 100f : FleeHealth;
        float health = (float)mob.Hp / Math.Max(1, mob.MaxHp);
        if (mob.Fleeing) return health <= from + 0.1f;
        return health <= from && (mob.Profile.Has(MobSpecial.AlwaysFlees) || !Friends(npc, at, AllyMeters).Any(f => f.Mob.Aggroed && !f.Mob.Fleeing));
    }

    /// <param name="called">Whether they answer a call, which some hear from farther away.</param>
    private IEnumerable<(SpawnedNpc Npc, CombatMob Mob)> Friends(SpawnedNpc npc, Vector3 at, float radius, bool called = false)
    {
        string? group = npc.Def.SocialGroup;
        int faction = npc.Def.FactionGroup;
        if (group == null && faction == 0) yield break;
        foreach (CombatMob other in _combatMobs.Values)
        {
            if (!other.IsAlive || other.DefId == npc.Id || other.IsCharmed) continue;
            float across = MathF.Max(MathF.Abs(other.X - at.X), MathF.Abs(other.Z - at.Z));
            if (across > (called ? MathF.Max(radius, FactionTable.FarthestHearingMeters) : radius) || MathF.Abs(other.Y - at.Y) > 4f) continue;
            if (Content.FindNpc(other.DefId) is { IsAlive: true } friend && (across <= radius || across <= friend.Def.HearingMeters)
                && (group != null && friend.Def.SocialGroup == group || !friend.Def.IsMerchant && FactionTable.Helps(friend.Def.FactionGroup, faction))) yield return (friend, other);
        }
    }

    /// <summary>
    /// Brings in nearby mobs of the same kind. Only a mob the player has hurt calls out, so one
    /// pull does not chain through an entire camp. A fleeing mob keeps calling as it runs.
    /// </summary>
    private void CallFriends(SpawnedNpc npc, CombatMob mob, Pursuit p, Vector3 at, float dt)
    {
        p.CallTimer -= dt;
        if (p.CallTimer > 0f || mob.PlayerDamage <= 0 || mob.IsControlled) return;
        p.CallTimer = 1f;
        CallTownspeople(npc, mob, at);
        foreach (var (friend, other) in Friends(npc, at, CallMeters, called: true))
        {
            if (other.Aggroed || other.IsControlled || other.IsLulled || !HasLineOfSight(friend, at)) continue;
            if (_pursuits.TryGetValue(friend.Id, out Pursuit? busy) && busy.Foe != null) continue;
            (mob.Holder ?? Combat).Anger(other);
            other.AttackTimer = MathF.Max(other.AttackTimer, 1f);
            Announce(friend, mob, $"{friend.Name} comes to the aid of {npc.Name}!");
        }
    }

    /// <summary>Runs from the player, slower the closer it is to death. A mob that cannot get away turns and fights.</summary>
    private void Flee(SpawnedNpc npc, CombatMob mob, Pursuit p, Vector3 player, float dt)
    {
        if (p.Climb != null && (dt = ClimbOn(npc, p, dt)) <= 0f) return;
        // Nobody runs off a lift on its way.
        if (p.Ride is { Aboard: true } && TakeLift(npc, p, player, ChaseSpeedOf(mob), dt)) return;
        p.Ride = null;
        Vector3 at = At(npc);
        p.Holding = false;
        p.Crumb = -1;
        p.Ghost = 0f;
        p.Forget();
        if (p.CorneredTimer > 0f)
        {
            p.CorneredTimer -= dt;
            mob.Cornered = !mob.IsFeared;
            Face(npc, player);
            return;
        }
        mob.Cornered = false;
        p.FleeTimer -= dt;
        if (p.FleeTimer <= 0f || p.FleeDirection == Vector3.Zero)
        {
            Vector3 away = new(at.X - player.X, 0f, at.Z - player.Z);
            away = away.LengthSquared() < 0.01f ? new Vector3(MathF.Sin(npc.Yaw), 0f, MathF.Cos(npc.Yaw)) : away.Normalized();
            p.FleeDirection = away.Rotated(Vector3.Up, (Random.Shared.NextSingle() - 0.5f) * 1.4f);
            p.FleeTimer = 1f + Random.Shared.NextSingle() * 1.5f;
            p.CheckedAt = at;
            p.CheckTimer = 0f;
        }
        float health = Math.Clamp((float)mob.Hp / Math.Max(1, mob.MaxHp) / FleeHealth, 0f, 1f);
        float speed = ChaseSpeed * (mob.IsFeared ? 0.75f : 0.45f + 0.3f * health) * (1f - mob.SnarePercent / 100f);
        if (p.Falling) { Travel(npc, p, at, speed, dt, false, 0f); return; }
        if (npc.Swimming) speed *= SwimPace(npc);
        StepToward(npc, p, at, at + p.FleeDirection * 6f, speed * dt);
        p.CheckTimer += dt;
        if (p.CheckTimer < StuckSeconds) return;
        bool stuck = At(npc).DistanceTo(p.CheckedAt) < speed * p.CheckTimer * 0.3f;
        p.CheckTimer = 0f;
        p.CheckedAt = At(npc);
        if (!stuck) return;
        p.CorneredTimer = 2f;
        p.FleeTimer = 0f;
    }

    // ------------------------------------------------------------------------------------------------ guards

    private void TickGuards(float dt)
    {
        foreach (SpawnedNpc guard in Content.Npcs)
        {
            if (guard.Def.Kind == NpcKind.Mob || !guard.IsAlive || guard.IsRemote) continue;
            bool onDuty = guard.Def.Kind == NpcKind.Guard;
            if (!onDuty && !guard.Busy && !guard.Def.Quarrels) continue;
            // Busy with the player, or under a spell: TickPursuit moves it.
            if (_combatMobs.GetValueOrDefault(guard.Id) is { } self && (self.Aggroed || self.Owner != null || self.IsControlled || !self.CanMove)) continue;
            _pursuits.TryGetValue(guard.Id, out Pursuit? p);
            if (p?.Foe != null)
            {
                CombatMob? foe = _combatMobs.GetValueOrDefault(p.Foe.Id);
                bool tooFar = !p.ToDeath && At(guard).DistanceTo(p.Home) >= GuardPostMeters - GuardSpeed * dt;
                if (!p.Foe.IsAlive || foe is not { IsAlive: true } && !(foe == null && (p.ToDeath || CanFall(p.Foe))) || foe?.IsCharmed == true || tooFar)
                {
                    p.Foe = !tooFar && !p.Foe.IsAlive ? NextFoe(guard) : null;
                    p.Holding = false;
                    // At the limit, take a few steps back before looking around again.
                    p.ScanTimer = tooFar ? 1f : 0f;
                    if (p.Foe != null) continue;
                }
                else
                {
                    float reach = foe == null ? FistMeters : CombatEngine.MeleeRange(foe);
                    Vector3 target = At(p.Foe);
                    Chase(guard, p, target, reach, GuardSpeed, dt, followTrail: false);
                    p.SwingTimer -= dt;
                    if (p.SwingTimer > 0f || At(guard).DistanceTo(target) > reach) continue;
                    p.SwingTimer = MathF.Max(0.5f, guard.Def.AttackDelaySeconds);
                    Act(guard.Id, AvatarAnimState.Attack);
                    if (foe == null || p.ToDeath) { _blows.Add((guard, p.Foe)); continue; }
                    _striker = guard;
                    Combat.GuardStrike(foe, guard.Name, guard.Def.Level, guard.Def.DamageMin, guard.Def.DamageMax);
                    _striker = null;
                    if (foe.IsAlive) continue;
                    p.Foe = null;
                    p.Holding = false;
                    p.ScanTimer = 0f;
                    p.Corpse = target;
                    p.VigilTimer = onDuty ? GuardCorpseSeconds : 0f;
                }
            }

            // Neither a corpse nor the walk home keeps a guard from noticing the next intruder.
            if (p != null) p.ScanTimer -= dt;
            if (!onDuty && LookForQuarrel(guard, dt) is { } enemy) StartQuarrel(guard, enemy);
            else if (onDuty && (p != null ? p.ScanTimer <= 0f : LooksAround(guard, dt)) && FindIntruder(guard, p) is { } intruder)
            {
                p = Engage(guard);
                p.Foe = intruder;
                p.Hunts = p.ToDeath = false;
                p.Holding = false;
                p.VigilTimer = p.SwingTimer = 0f;
                CombatMob mob = _combatMobs[intruder.Id];
                // A mob busy with a fight of its own finishes that first.
                if (!mob.Aggroed && _pursuits.GetValueOrDefault(intruder.Id)?.Foe == null)
                {
                    Pursuit q = Engage(intruder);
                    q.Foe = guard;
                    q.Hunts = q.ToDeath = false;
                }
                Nearby(guard,ChatKind.Combat, $"{guard.Name} attacks {intruder.Name}!");
            }
            else if (p is { VigilTimer: > 0f })
            {
                p.VigilTimer -= dt;
                if (p.Corpse.DistanceTo(p.Home) < GuardPostMeters) Chase(guard, p, p.Corpse, 1.3f, PlayerController.WalkSpeed, dt, followTrail: false);
                if (p.VigilTimer <= 0f) p.Holding = false;
            }
            else if (guard.Busy) GoHome(guard, Engage(guard), GuardSpeed, dt);
        }
    }

    /// <summary>A guard at its post looks at every creature of the zone, so some five times a second and not in every frame.</summary>
    private static bool LooksAround(SpawnedNpc guard, float dt)
    {
        if ((guard.QuarrelWait -= dt) > 0f) return false;
        guard.QuarrelWait = .15f + Random.Shared.NextSingle() * .1f;
        return true;
    }

    /// <summary>Researched guards leave peaceful creatures alone. They go for their faction's foes and for whatever hunts the player.</summary>
    private static bool IsEnemy(NpcDef guard, NpcDef mob, CombatMob combat)
        => guard.Creature == null || mob.Creature == null || combat.Aggroed || mob.AttacksOnSight || FactionTable.Fights(guard.FactionGroup, mob.FactionGroup);

    private SpawnedNpc? FindIntruder(SpawnedNpc guard, Pursuit? p)
    {
        Vector3 at = At(guard);
        SpawnedNpc? best = null;
        float nearest = GuardWatchMeters;
        foreach (CombatMob mob in _combatMobs.Values)
        {
            // Cheapest test first: this runs for every mob in the zone.
            if (MathF.Abs(mob.X - at.X) > nearest || MathF.Abs(mob.Z - at.Z) > nearest || MathF.Abs(mob.Y - at.Y) > AggroVerticalMeters + nearest * 0.4f) continue;
            if (!mob.IsAlive || mob.DebugUnkillable || mob.IsCharmed || mob.IsInvisible && !mob.Aggroed) continue;
            float distance = at.DistanceTo(new Vector3(mob.X, mob.Y, mob.Z));
            // Allow for slopes, but not for the next floor up.
            if (MathF.Abs(mob.Y - at.Y) > AggroVerticalMeters + Planar(at, new Vector3(mob.X, 0f, mob.Z)) * 0.4f) continue;
            if (distance > nearest || Content.FindNpc(mob.DefId) is not { IsAlive: true } npc || npc.Def.Kind != NpcKind.Mob) continue;
            if (!IsEnemy(guard.Def, npc.Def, mob)) continue;
            // Nothing beyond the guard's own range is its business.
            if (p != null && p.Home.DistanceTo(At(npc)) > GuardPostMeters - 5f) continue;
            // Eyes at different heights: one may see over an edge that hides the guard from the other.
            if (!HasLineOfSight(npc, at) && !HasLineOfSight(guard, At(npc))) continue;
            best = npc;
            nearest = distance;
        }
        return best;
    }

    // ------------------------------------------------------------------------------------------------ movement

    private void Chase(SpawnedNpc npc, Pursuit p, Vector3 target, float reach, float speed, float dt, bool followTrail)
    {
        if (p.Climb != null && (dt = ClimbOn(npc, p, dt)) <= 0f) return;
        float distance = At(npc).DistanceTo(target);
        // Step in to a comfortable distance, then stand still for as long as the target stays in reach.
        if (!p.Falling && distance <= (p.Holding ? reach : reach * 0.7f))
        {
            p.Holding = true;
            p.Crumb = -1;
            p.CheckTimer = p.Ghost = 0f;
            p.CheckedAt = At(npc);
            p.Forget();
            Face(npc, target);
            return;
        }
        p.Holding = false;
        if (TakeLift(npc, p, target, speed, dt, followTrail)) return;
        Travel(npc, p, target, speed, dt, followTrail, reach * 0.65f);
    }

    private void GoHome(SpawnedNpc npc, Pursuit p, float speed, float dt)
    {
        p.Holding = false;
        if (!p.Falling && Planar(At(npc), p.Home) < 0.3f)
        {
            npc.Yaw = p.HomeYaw;
            Place(npc, p.Home);
            EndPursuit(npc);
            return;
        }
        if (TakeLift(npc, p, p.Home, speed, dt)) return;
        Travel(npc, p, p.Home, speed, dt, false, 0f);
    }

    /// <summary>Moves toward a point in small steps, so a slow frame cannot skip over a wall or a ledge.</summary>
    private void Travel(SpawnedNpc npc, Pursuit p, Vector3 goal, float speed, float dt, bool followTrail, float stopShort)
    {
        while (dt > 1e-5f)
        {
            if (p.Climb != null && (dt = ClimbOn(npc, p, dt)) <= 0f) return;
            float step = MathF.Min(dt, 0.05f);
            dt -= step;
            Vector3 at = At(npc);
            if (p.Falling)
            {
                p.FallSpeed = MathF.Min(p.FallSpeed + PlayerController.Gravity * step, PlayerController.MaxFallSpeed);
                at.Y = MathF.Max(p.FallTo, at.Y - p.FallSpeed * step);
                p.Falling = at.Y > p.FallTo;
                Place(npc, at);
                continue;
            }
            float remaining = at.DistanceTo(goal) - stopShort;
            if (remaining <= 0.02f) return;
            float move = MathF.Min((npc.Swimming ? speed * SwimPace(npc) : speed) * step, remaining);
            if (p.Ghost > 0f) p.Ghost -= step;

            PlanWay(npc, p, at, goal, remaining, step, followTrail);
            if (p.Crumb >= 0) FollowTrail(npc, p, at, goal, move);
            else if (p.Way is { } way && p.Step < way.Steps.Length) FollowWay(npc, p, way, at, move);
            else if (p.Asked != null && p.Way == null && p.Waited < 0.25f)
            {
                // The answer takes a moment. Do not run into a wall or off a ledge meanwhile.
                p.Waited += step;
                p.CheckTimer = 0f;
                p.CheckedAt = at;
                continue;
            }
            else StepToward(npc, p, at, goal, move);

            // Judge progress by ground covered. Distance to a fleeing player says nothing about being stuck.
            p.CheckTimer += step;
            if (p.CheckTimer < StuckSeconds) continue;
            bool stuck = At(npc).DistanceTo(p.CheckedAt) < speed * p.CheckTimer * (npc.Swimming ? 0.2f : 0.3f);
            p.CheckTimer = 0f;
            p.CheckedAt = At(npc);
            if (p.Crumb >= 0)
            {
                // Leave the trail as soon as the way is clear.
                if (MathF.Abs(goal.Y - at.Y) < StepMeters && ClearPath(At(npc), goal)) p.Crumb = -1;
            }
            else if (stuck)
            {
                p.Side = -p.Side;
                p.Way = null;
                if (!p.CutOff) p.AskTimer = 0f;
                p.Crumb = followTrail && !npc.Def.IsAquatic ? FindTrail(At(npc)) : -1;
                // Nothing to follow and nowhere to go: directly below or above the target there is no point in clipping through things.
                if (p.Crumb < 0 && (p.CutOff || ++p.Stuck > 4) && Planar(At(npc), goal) > 1.5f) { p.Ghost = 1.2f; p.Stuck = 0; Ghosts++; }
            }
            else p.Stuck = 0;
        }
    }

    /// <summary>For checks: one tick of a chase after somebody who stands still, without swings or spells.</summary>
    internal void ChaseForTest(SpawnedNpc npc, Vector3 goal, float dt)
        => Chase(npc, Engage(npc), goal, 3f, ChaseSpeed, dt, followTrail: false);

    internal void CarryForTest() => CarryRiders();

    internal void StopForTest(SpawnedNpc npc, Vector3? home)
    {
        if (MobOf(npc) is { } mob) mob.Aggroed = false;
        EndPursuit(npc);
        if (home is { } at) Place(npc, at);
    }

    /// <summary>For checks: where a creature stands and what it is about.</summary>
    internal string TraceForTest(SpawnedNpc npc)
    {
        if (!_pursuits.TryGetValue(npc.Id, out Pursuit? p)) return $"{At(npc)} at rest, {(npc.IsAlive ? "alive" : "dead")}, {MobOf(npc)?.Hp} health, {(MobOf(npc)?.Aggroed == true ? "angry" : "calm")}";
        string way = p.Way is { } w ? $"step {p.Step} of {w.Steps.Length}{(w.Arrives ? ", arrives" : "")}{(w.Steps.Length > 0 ? $", ends {w.Steps[^1]}" : "")}" : "none";
        string ride = p.Ride is { } r ? $"lift {r.Lift.Id} {(r.Up ? "up" : "down")}{(r.Aboard ? " aboard" : "")}{(r.Leaving ? " leaving" : "")} {r.Time:0.0} s, at {LiftAt(r.Lift)}" : $"none for {p.NoLift:0.0} s";
        return $"{At(npc)} {(p.CutOff ? "cut off, " : "")}way: {way}, ride: {ride}, climbs {p.Climb != null}, falls {p.Falling}, crumb {p.Crumb}, ghost {p.Ghost:0.0}, stuck {p.Stuck}";
    }

    /// <summary>For checks: how often a creature had to walk through something because no way led to its goal.</summary>
    internal int Ghosts { get; private set; }

    /// <summary>Keeps the way up to date: a new one when the goal has moved, and after a while when none was found.</summary>
    private void PlanWay(SpawnedNpc npc, Pursuit p, Vector3 at, Vector3 goal, float remaining, float dt, bool followTrail)
    {
        if (_world.Paths is not { } paths || ZonePaths.IsOff) { p.CutOff = true; return; }
        p.AskTimer -= dt;
        // Somebody or somewhere else altogether.
        if (p.Way != null && goal.DistanceTo(p.Way.Goal) > 6f) p.Forget();
        if (p.Asked is { IsKnown: true } way)
        {
            p.Asked = null;
            p.Waited = 0f;
            p.CutOff = !way.Arrives;
            p.Way = way;
            // It has walked on since it asked.
            p.Step = 0;
            for (int i = 1; i < Math.Min(8, way.Steps.Length); i++)
                if (at.DistanceSquaredTo(way.Steps[i]) < at.DistanceSquaredTo(way.Steps[p.Step])) p.Step = i;
            if (p.Step < way.Steps.Length) p.Step++;
            if (way.Arrives) (p.Failures, p.Crumb, p.Ghost) = (0, -1, 0f);
            else
            {
                p.AskTimer = MathF.Min(8f, 0.6f * (1 << Math.Min(p.Failures++, 4)));
                // On a lift, for example. Go where the player went.
                if (followTrail && !npc.Def.IsAquatic && p.Crumb < 0) p.Crumb = FindTrail(at);
            }
        }
        if (p.Asked != null || p.AskTimer > 0f) return;
        bool moved = p.Way == null || goal.DistanceTo(p.Way.Goal) > MathF.Max(1f, remaining * 0.12f);
        if (!moved && !p.CutOff && (p.Step < p.Way!.Steps.Length || remaining < 1f)) return;
        p.Asked = paths.Chase(at, goal, npc.Def.IsAquatic, CanClimb(npc));
        p.AskTimer = 0.35f;
    }

    /// <summary>Along a way that was found, over ground that is known to be free.</summary>
    private void FollowWay(SpawnedNpc npc, Pursuit p, ZonePaths.Way way, Vector3 at, float move)
    {
        while (move > 1e-4f && p.Step < way.Steps.Length)
        {
            Vector3 next = way.Steps[p.Step];
            if (way.Climbs != null && way.Climbs.TryGetValue(p.Step, out var climb))
            {
                Place(npc, at);
                StartClimb(npc, p, climb.Ladder, climb.Up, next);
                p.Step++;
                return;
            }
            float across = Planar(next, at);
            bool wet = IsWet(at);
            if (across > 0.01f) npc.Yaw = MathF.Atan2(next.X - at.X, next.Z - at.Z);
            if (!wet && next.Y < at.Y - StepMeters && across < 1.5f)
            {
                // Down a ledge, once it is over the edge.
                if (across > move) { Place(npc, at + new Vector3(next.X - at.X, 0f, next.Z - at.Z) * (move / across)); return; }
                p.Falling = true;
                p.FallSpeed = 0f;
                p.FallTo = Content.FallEnd(npc, next.X, next.Z, at.Y, next.Y);
                npc.Swimming = false;
                p.Step++;
                Place(npc, new Vector3(next.X, at.Y, next.Z));
                return;
            }
            float left = wet && IsWet(next) ? at.DistanceTo(next) : across;
            if (left > move) { at = at.Lerp(next, move / left); move = 0f; }
            else { at = next; move -= left; p.Step++; }
        }
        npc.Swimming = IsWet(at);
        float floor = _world.ClosestFloor(at.X, at.Z, at.Y, 0.6f, float.NaN);
        if (!float.IsNaN(floor) && (!npc.Swimming || floor > at.Y)) at.Y = floor;
        Place(npc, at);
    }

    private void StepToward(SpawnedNpc npc, Pursuit p, Vector3 at, Vector3 goal, float move)
    {
        bool aquatic = npc.Def.IsAquatic;
        if (IsWet(at) && (npc.Swimming || aquatic || IsWet(goal)))
        {
            if (Swim(npc, p, at, goal, move)) return;
            // A fish waits at the water's edge. Anything else climbs out.
            if (aquatic) { Face(npc, goal); return; }
        }
        npc.Swimming = false;

        Vector3 flat = new(goal.X - at.X, 0f, goal.Z - at.Z);
        float planar = flat.Length();
        if (planar < 0.05f) return;
        flat /= planar;
        move = MathF.Min(move, planar);
        foreach (float degrees in SteerDegrees)
        {
            Vector3 heading = flat.Rotated(Vector3.Up, Mathf.DegToRad(degrees * p.Side));
            Vector3 next = at + heading * move;
            float floor = _world.ClosestFloor(next.X, next.Z, at.Y, StepMeters, float.NaN);
            if (float.IsNaN(floor) && goal.Y < at.Y - 1f && !Blocked(at, heading))
            {
                // Jump down after a target below, but never off a ledge otherwise.
                float below = _world.SampleFloorNear(next.X, next.Z, at.Y, 400f, 0.5f, float.NaN);
                if (float.IsNaN(below)) continue;
                npc.Yaw = MathF.Atan2(heading.X, heading.Z);
                p.Falling = true;
                p.FallSpeed = 0f;
                p.FallTo = Content.FallEnd(npc, next.X, next.Z, at.Y, below);
                Place(npc, next);
                return;
            }
            if (p.Ghost <= 0f && (float.IsNaN(floor) || Blocked(at, heading))) continue;
            next.Y = float.IsNaN(floor) ? _world.ClosestFloor(next.X, next.Z, at.Y, 8f, at.Y) : floor;
            npc.Yaw = MathF.Atan2(heading.X, heading.Z);
            Place(npc, next);
            return;
        }
        Face(npc, goal);
    }

    /// <summary>Free movement in all three dimensions, kept between the lake bed and the surface.</summary>
    private bool Swim(SpawnedNpc npc, Pursuit p, Vector3 at, Vector3 goal, float move)
    {
        Vector3 direct = (goal - at).Normalized();
        foreach (float degrees in SteerDegrees)
        {
            Vector3 heading = direct.Rotated(Vector3.Up, Mathf.DegToRad(degrees * p.Side));
            if (p.Ghost <= 0f && Blocked(at, heading)) continue;
            Vector3 next = at + heading * move;
            // Skim along the surface when the target is above it.
            if (!IsWet(next)) next.Y = MathF.Min(next.Y, at.Y);
            float bed = _world.ClosestFloor(next.X, next.Z, next.Y, StepMeters, float.NaN);
            if (next.Y < bed) next.Y = bed;
            if (!IsWet(next))
            {
                // The bank is right ahead. Those with legs climb out here instead of swimming along it.
                if (degrees == 0f && !float.IsNaN(bed) && !npc.Def.IsAquatic) return false;
                continue;
            }
            npc.Swimming = true;
            if (heading.X * heading.X + heading.Z * heading.Z > 0.01f) npc.Yaw = MathF.Atan2(heading.X, heading.Z);
            Place(npc, next);
            return true;
        }
        return false;
    }

    /// <summary>True when a wall or trunk is right in front, checked at waist height so steps and slopes pass.</summary>
    private bool Blocked(Vector3 at, Vector3 heading) => RayHits(at + Vector3.Up * 1.3f, at + Vector3.Up * 1.3f + heading * 0.6f);
    private bool ClearPath(Vector3 from, Vector3 to) => !RayHits(from + Vector3.Up * 1.3f, to + Vector3.Up * 1.3f);

    private bool RayHits(Vector3 from, Vector3 to)
    {
        if (!IsInsideTree()) return false;
        if (_world.IsShell) return _world.Solid(from, to);
        using var query = PhysicsRayQueryParameters3D.Create(from, to, 1);
        return _world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(query).Count > 0;
    }

    // ------------------------------------------------------------------------------------------------ the player's trail

    private void RecordTrail(PlayerController? player)
    {
        if (player == null) return;
        if (player.Flying || player.IsAboard) { _trail.Clear(); return; }
        if (player.IsGrounded) DropCrumb(player.GlobalPosition);
    }

    internal void DropCrumb(Vector3 at)
    {
        if (_trail.Count > 0 && _trail[^1].DistanceTo(at) < TrailSpacing) return;
        // Nobody walked up there. After a spell, for example, the old steps lead nowhere.
        if (_trail.Count > 0 && at.Y - _trail[^1].Y > 3f && Planar(at, _trail[^1]) > 3f)
        {
            _trailStart += _trail.Count;
            _trail.Clear();
        }
        _trail.Add(at);
        if (_trail.Count <= TrailLimit) return;
        _trail.RemoveRange(0, TrailLimit / 4);
        _trailStart += TrailLimit / 4;
    }

    /// <summary>The latest place the player walked that is close by on the mob's own level.</summary>
    private int FindTrail(Vector3 at)
    {
        int nearest = -1;
        float best = 60f;
        for (int i = _trail.Count - 1; i >= 0; i--)
        {
            if (MathF.Abs(_trail[i].Y - at.Y) > 2f) continue;
            float planar = Planar(_trail[i], at);
            if (planar < 8f && ClearPath(at, _trail[i])) return _trailStart + i;
            if (planar < best) { best = planar; nearest = _trailStart + i; }
        }
        return nearest;
    }

    private void FollowTrail(SpawnedNpc npc, Pursuit p, Vector3 at, Vector3 goal, float move)
    {
        while (true)
        {
            int i = p.Crumb - _trailStart;
            if (i < 0 || i >= _trail.Count) { p.Crumb = -1; StepToward(npc, p, at, goal, move); return; }
            if (at.DistanceTo(_trail[i]) > MathF.Max(0.3f, move)) break;
            p.Crumb++;
        }
        npc.Swimming = false;
        Vector3 crumb = _trail[p.Crumb - _trailStart];
        npc.Yaw = MathF.Atan2(crumb.X - at.X, crumb.Z - at.Z);
        if (crumb.Y < at.Y - 1.5f && Planar(crumb, at) < 3f)
        {
            // The player dropped here.
            p.Falling = true;
            p.FallSpeed = 0f;
            p.FallTo = Content.FallEnd(npc, crumb.X, crumb.Z, at.Y, crumb.Y);
            Place(npc, new Vector3(crumb.X, at.Y, crumb.Z));
            return;
        }
        Vector3 next = at.MoveToward(crumb, move);
        // Hug the ground on slopes and stairs, at the same pace as on the flat like the player. A lift carries the mob straight up.
        float across = Planar(crumb, at);
        if (MathF.Abs(crumb.Y - at.Y) <= across * 2.2f + 0.1f)
        {
            next = at.Lerp(crumb, MathF.Min(1f, move / MathF.Max(across, 0.001f)));
            next.Y = _world.ClosestFloor(next.X, next.Z, next.Y, 0.6f, next.Y);
        }
        Place(npc, next);
    }
}
