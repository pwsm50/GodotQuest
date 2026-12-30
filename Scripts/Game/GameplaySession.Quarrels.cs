using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.World;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// Fights among creatures: those whose factions hate each other, and duels that quest scripts start. See docs/reference/factions.md.
public partial class GameplaySession
{
    /// <summary>
    /// How far from the player creatures still pick fights. Farther out nobody would see it, and the zone would empty itself.
    /// What a script brought fights anywhere, because battles have to go on while the players are elsewhere.
    /// </summary>
    private const float QuarrelSightMeters = 150f;
    private const float FistMeters = 3f;

    // Blows that may kill wait until every creature has moved, because a death can bring up or remove others.
    private readonly List<(SpawnedNpc Striker, SpawnedNpc Foe)> _blows = new();
    /// <summary>Spells take hold together with the blows, for the same reason.</summary>
    private readonly List<(SpawnedNpc Npc, CombatMob Mob, CombatMob? Foe, float Seconds)> _casters = new();
    /// <summary>Whose blow or spell is landing right now. A death in the meantime is its doing.</summary>
    private SpawnedNpc? _striker;

    private static bool IsScripted(SpawnedNpc npc) => npc.Id.StartsWith(ContentRuntime.QuestPrefix, StringComparison.Ordinal);

    /// <summary>Once a second or so, the nearest enemy that a quarrelsome creature can see, or null.</summary>
    private SpawnedNpc? LookForQuarrel(SpawnedNpc npc, float dt)
    {
        if (!npc.Def.Quarrels || (npc.QuarrelWait -= dt) > 0f) return null;
        npc.QuarrelWait = 1f + Random.Shared.NextSingle();
        Vector3 at = At(npc);
        if (!IsScripted(npc) && !SomeoneNear(at, QuarrelSightMeters)) return null;
        bool townsperson = npc.Def.Kind != NpcKind.Mob;
        if (_combatMobs.TryGetValue(npc.Id, out var self) && (self.IsControlled || self.IsCharmed || self.IsLulled || self.DebugUnkillable)) return null;

        SpawnedNpc? best = null;
        float nearest = npc.Def.AggroRangeMeters > .1f ? npc.Def.AggroRangeMeters : 8f;
        foreach (SpawnedNpc other in Content.Npcs)
        {
            if (MathF.Abs(other.WorldX - at.X) > nearest || MathF.Abs(other.WorldZ - at.Z) > nearest) continue;
            if (!other.IsAlive || other == npc || other.Def.IsMerchant || other.Def.IsGuildMaster || other.Def.IsRaidBoss) continue;
            // Townspeople who live there cannot be killed, so two of them would never finish.
            if (townsperson && !CanFall(other)) continue;
            if (!FactionTable.Fights(npc.Def.FactionGroup, other.Def.FactionGroup)) continue;
            if (npc.Def.LeavesAlone(other.Def.Level)) continue;
            if (_combatMobs.TryGetValue(other.Id, out var foe) && (!foe.IsAlive || foe.IsCharmed || foe.Owner != null || foe.DebugUnkillable || foe.IsInvisible)) continue;
            float across = Planar(at, At(other));
            if (across > nearest || MathF.Abs(other.WorldY - at.Y) > AggroVerticalMeters + across * .4f || !HasLineOfSight(npc, At(other))) continue;
            best = other;
            nearest = across;
        }
        return best;
    }

    /// <summary>Townspeople and guards shrug off what strays into town. Only a script's duel can kill them, unless a script brought them for a battle.</summary>
    private static bool CanFall(SpawnedNpc npc) => npc.Def.Kind == NpcKind.Mob || IsScripted(npc);

    /// <param name="toDeath">Set by quest scripts: either side can die, townspeople included.</param>
    internal void StartQuarrel(SpawnedNpc npc, SpawnedNpc foe, bool toDeath = false)
    {
        if (npc == foe || !npc.IsAlive || !foe.IsAlive || npc.IsRemote || foe.IsRemote || npc.Def.IsMerchant || foe.Def.IsMerchant) return;
        // Told again to fight whom it fights already.
        if (_pursuits.GetValueOrDefault(npc.Id) is { Foe: { } now, Hunts: true } p0 && now == foe && p0.ToDeath == toDeath) return;
        void Turn(SpawnedNpc who, SpawnedNpc on)
        {
            Pursuit p = Engage(who);
            if (p.Foe == on && p.ToDeath == toDeath) return;
            p.Foe = on;
            p.Hunts = true;
            p.ToDeath = toDeath;
            p.Holding = p.ReturningAfterExit = false;
            p.VigilTimer = 0f;
            p.SwingTimer = .6f;
        }
        if (_combatMobs.GetValueOrDefault(npc.Id) is { Aggroed: true }) return;
        Turn(npc, foe);
        // The other side fights back unless it has its hands full.
        if (_combatMobs.GetValueOrDefault(foe.Id) is not { Aggroed: true } && (_pursuits.GetValueOrDefault(foe.Id)?.Foe == null || toDeath)) Turn(foe, npc);
        Nearby(npc, ChatKind.Combat, $"{npc.Name} attacks {foe.Name}!");
    }

    internal void PlaceForTest(SpawnedNpc npc, Vector3 at) => Place(npc, at);

    private SpawnedNpc? RivalOf(SpawnedNpc npc) => _pursuits.GetValueOrDefault(npc.Id) is { Foe: { IsAlive: true } foe } ? foe : null;

    /// <summary>The nearest creature that is still after this one.</summary>
    private SpawnedNpc? NextFoe(SpawnedNpc npc)
    {
        SpawnedNpc? best = null;
        float nearest = GuardPostMeters;
        foreach (var (id, p) in _pursuits)
        {
            if (p.Foe != npc || !p.Hunts || Content.FindNpc(id) is not { IsAlive: true } foe) continue;
            float away = At(npc).DistanceTo(At(foe));
            if (away < nearest) (best, nearest) = (foe, away);
        }
        return best;
    }

    /// <summary>Whoever was hurt by another creature gets help from friends around it who have nothing else to do.</summary>
    private void RallyFriends(SpawnedNpc npc, CombatMob mob, Pursuit p, SpawnedNpc foe, float dt)
    {
        if ((p.CallTimer -= dt) > 0f || mob.Hp >= mob.MaxHp || mob.IsControlled) return;
        p.CallTimer = 1f;
        Vector3 at = At(npc);
        foreach (var (friend, other) in Friends(npc, at, CallMeters, called: true).ToList())
        {
            if (friend == foe || friend.Def.Kind != NpcKind.Mob || friend.Def.IsRaidBoss && !IsScripted(friend)) continue;
            if (other.Aggroed || other.IsControlled || other.IsLulled || other.DebugUnkillable || other.Owner != null) continue;
            if (_pursuits.GetValueOrDefault(friend.Id)?.Foe != null || !HasLineOfSight(friend, at)) continue;
            StartQuarrel(friend, foe);
        }
    }

    private void EndQuarrel(SpawnedNpc npc)
    {
        if (_pursuits.GetValueOrDefault(npc.Id) is not { } p) return;
        p.Foe = null;
        p.Holding = p.ToDeath = p.Hunts = false;
    }

    /// <summary>One creature after another. It gives up as far from its post as a guard does.</summary>
    private void TickQuarrel(SpawnedNpc npc, CombatMob mob, Pursuit p, SpawnedNpc foe, float dt)
    {
        CombatMob? other = _combatMobs.GetValueOrDefault(foe.Id);
        if (!foe.IsAlive || other is { IsAlive: false } or { IsCharmed: true } || mob.IsCharmed || !p.ToDeath && At(npc).DistanceTo(p.Home) >= GuardPostMeters)
        {
            EndQuarrel(npc);
            if (!foe.IsAlive && NextFoe(npc) is { } next) { StartQuarrel(npc, next, p.ToDeath); return; }
            // A few steps toward home before it looks around again.
            npc.QuarrelWait = MathF.Max(npc.QuarrelWait, 2f);
            return;
        }
        _casters.Add((npc, mob, other, dt));
        RallyFriends(npc, mob, p, foe, dt);
        if (mob.IsControlled) return;
        Vector3 target = At(foe);
        float reach = MathF.Max(CombatEngine.MeleeRange(mob), other == null ? FistMeters : CombatEngine.MeleeRange(other));
        if (mob.Casting != null || !mob.CanMove) Face(npc, target);
        else Chase(npc, p, target, reach, ChaseSpeedOf(mob) * (1f - mob.SnarePercent / 100f), dt, followTrail: false);
        p.SwingTimer -= dt;
        if (p.SwingTimer > 0f || mob.Casting != null || At(npc).DistanceTo(target) > reach) return;
        p.SwingTimer = MathF.Max(.5f, mob.AttackDelaySeconds);
        Act(npc.Id, AvatarAnimState.Attack);
        if (CanFall(foe) || p.ToDeath) _blows.Add((npc, foe));
    }

    private void LandBlows()
    {
        foreach (var (npc, mob, foe, dt) in _casters)
        {
            if (!npc.IsAlive || !mob.IsAlive) continue;
            _striker = npc;
            Combat.TickRivalry(mob, foe is { IsAlive: true } ? foe : null, dt);
        }
        _casters.Clear();
        _striker = null;
        if (_blows.Count == 0) return;
        var blows = _blows.ToArray();
        _blows.Clear();
        foreach (var (striker, foe) in blows)
        {
            if (!striker.IsAlive || !foe.IsAlive) continue;
            var (min, max) = _combatMobs.TryGetValue(striker.Id, out var mob) ? (mob.DamageMin, mob.DamageMax) : (striker.Def.DamageMin, striker.Def.DamageMax);
            // Nothing that lives in his way holds him up for long, and hardly anything hurts him.
            if (Awakening.IsAwake(striker)) (min, max) = (min * AwakeBlows, max * AwakeBlows);
            else if (Awakening.IsAwake(foe)) (min, max) = (1, Math.Max(1, max / AwakeShrugs));
            _striker = striker;
            if (mob != null) Combat.Reveal(mob);
            if (_combatMobs.TryGetValue(foe.Id, out var target)) { Combat.GuardStrike(target, striker.Name, striker.Def.Level, min, max, shares: striker.Def.Kind != NpcKind.Guard); continue; }

            // A townsperson at peace with the player has no place in combat, so the blow is settled here.
            if (Random.Shared.NextSingle() > Math.Clamp(.65f + (striker.Def.Level - foe.Def.Level) * .02f, .35f, .95f))
            {
                Nearby(foe, ChatKind.Combat, $"{striker.Name} tries to hit {foe.Name}, but misses!");
                continue;
            }
            int damage = Math.Min(foe.CurrentHp, Random.Shared.Next(Math.Max(1, min), Math.Max(min, max) + 1));
            foe.CurrentHp -= damage;
            Nearby(foe, ChatKind.Combat, CombatEngine.DamageLine(striker.Name, damage, foe.Name));
            if (foe.CurrentHp > 0) continue;
            Nearby(foe, ChatKind.Combat, $"{foe.Name} has been slain by {striker.Name}!");
            foe.Def.Provoked = true;
            Content.NotifyNpcKilled(foe.Id, striker.Name, credited: false);
            EndPursuit(foe);
            if (Target == foe) SelectTarget(null);
        }
        _striker = null;
    }
}
