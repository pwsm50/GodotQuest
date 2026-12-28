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
    /// <summary>How far from the player creatures still pick fights. Farther out nobody would see it, and the zone would empty itself.</summary>
    private const float QuarrelSightMeters = 150f;
    private const float FistMeters = 3f;

    // Blows that may kill wait until every creature has moved, because a death can bring up or remove others.
    private readonly List<(SpawnedNpc Striker, SpawnedNpc Foe)> _blows = new();

    /// <summary>Once a second or so, the nearest enemy that a quarrelsome creature can see, or null.</summary>
    private SpawnedNpc? LookForQuarrel(SpawnedNpc npc, float dt)
    {
        if (!npc.Def.Quarrels || (npc.QuarrelWait -= dt) > 0f) return null;
        npc.QuarrelWait = 1f + Random.Shared.NextSingle();
        Vector3 at = At(npc);
        if (!SomeoneNear(at, QuarrelSightMeters)) return null;
        bool townsperson = npc.Def.Kind != NpcKind.Mob;
        if (_combatMobs.TryGetValue(npc.Id, out var self) && (self.IsControlled || self.IsCharmed || self.IsLulled || self.DebugUnkillable)) return null;

        SpawnedNpc? best = null;
        float nearest = npc.Def.AggroRangeMeters > .1f ? npc.Def.AggroRangeMeters : 8f;
        foreach (SpawnedNpc other in Content.Npcs)
        {
            if (MathF.Abs(other.WorldX - at.X) > nearest || MathF.Abs(other.WorldZ - at.Z) > nearest) continue;
            if (!other.IsAlive || other == npc || other.Def.IsMerchant || other.Def.IsGuildMaster || other.Def.IsRaidBoss) continue;
            // Townspeople cannot be killed, so two of them would never finish.
            if (townsperson && other.Def.Kind != NpcKind.Mob) continue;
            if (!FactionTable.Fights(npc.Def.FactionGroup, other.Def.FactionGroup)) continue;
            if (npc.Def.Level < 18 && npc.Def.Level - other.Def.Level < -5 && !npc.Def.IsUndead && !npc.Def.IsBold) continue;
            if (_combatMobs.TryGetValue(other.Id, out var foe) && (!foe.IsAlive || foe.IsCharmed || foe.Owner != null || foe.DebugUnkillable || foe.IsInvisible)) continue;
            float across = Planar(at, At(other));
            if (across > nearest || MathF.Abs(other.WorldY - at.Y) > AggroVerticalMeters + across * .4f || !HasLineOfSight(npc, At(other))) continue;
            best = other;
            nearest = across;
        }
        return best;
    }

    /// <param name="toDeath">Set by quest scripts: either side can die, townspeople included.</param>
    internal void StartQuarrel(SpawnedNpc npc, SpawnedNpc foe, bool toDeath = false)
    {
        if (npc == foe || !npc.IsAlive || !foe.IsAlive || npc.IsRemote || foe.IsRemote) return;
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

    private SpawnedNpc? DuelFoeOf(SpawnedNpc npc) => _pursuits.GetValueOrDefault(npc.Id) is { ToDeath: true, Foe: { IsAlive: true } foe } ? foe : null;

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
            // A few steps toward home before it looks around again.
            npc.QuarrelWait = MathF.Max(npc.QuarrelWait, 2f);
            return;
        }
        if (mob.IsControlled) return;
        Vector3 target = At(foe);
        float reach = MathF.Max(CombatEngine.MeleeRange(mob), other == null ? FistMeters : CombatEngine.MeleeRange(other));
        if (mob.Casting != null || !mob.CanMove) Face(npc, target);
        else Chase(npc, p, target, reach, ChaseSpeed * (1f - mob.SnarePercent / 100f), dt, followTrail: false);
        p.SwingTimer -= dt;
        if (p.SwingTimer > 0f || mob.Casting != null || At(npc).DistanceTo(target) > reach) return;
        p.SwingTimer = MathF.Max(.5f, mob.AttackDelaySeconds);
        Act(npc.Id, AvatarAnimState.Attack);
        // Townspeople and guards shrug off what strays into town. Only a script's duel can kill them.
        if (foe.Def.Kind == NpcKind.Mob || p.ToDeath) _blows.Add((npc, foe));
    }

    private void LandBlows()
    {
        if (_blows.Count == 0) return;
        var blows = _blows.ToArray();
        _blows.Clear();
        foreach (var (striker, foe) in blows)
        {
            if (!striker.IsAlive || !foe.IsAlive) continue;
            var (min, max) = _combatMobs.TryGetValue(striker.Id, out var mob) ? (mob.DamageMin, mob.DamageMax) : (striker.Def.DamageMin, striker.Def.DamageMax);
            if (mob != null) Combat.Reveal(mob);
            if (_combatMobs.TryGetValue(foe.Id, out var target)) { Combat.GuardStrike(target, striker.Name, striker.Def.Level, min, max); continue; }

            // A townsperson at peace with the player has no place in combat, so the blow is settled here.
            if (Random.Shared.NextSingle() > Math.Clamp(.65f + (striker.Def.Level - foe.Def.Level) * .02f, .35f, .95f))
            {
                Nearby(foe, ChatKind.Combat, $"{striker.Name} tries to hit {foe.Name}, but misses!");
                continue;
            }
            int damage = Math.Min(foe.CurrentHp, Random.Shared.Next(Math.Max(1, min), Math.Max(min, max) + 1));
            foe.CurrentHp -= damage;
            Nearby(foe, ChatKind.Combat, $"{striker.Name} hits {foe.Name} for {damage} points of damage.");
            if (foe.CurrentHp > 0) continue;
            Nearby(foe, ChatKind.Combat, $"{foe.Name} has been slain by {striker.Name}!");
            foe.Def.Provoked = true;
            Quests?.Later(() => Quests.Slay(striker, foe));
            Content.NotifyNpcKilled(foe.Id, striker.Name, credited: false);
            EndPursuit(foe);
            if (Target == foe) SelectTarget(null);
        }
    }
}
