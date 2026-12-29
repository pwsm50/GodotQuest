using System;
using System.Linq;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    /// <summary>Set for raid bosses only.</summary>
    [System.Text.Json.Serialization.JsonIgnore] public RaidRules? Raid { get; private set; }
    internal float TouchWait, CallWait, IdleShoutWait;

    /// <summary>Turns this mob into a raid boss, or back into an ordinary mob with null.</summary>
    public void SetRaid(RaidRules? rules)
    {
        Raid = rules;
        if (rules == null) return;
        Profile = RaidMobs.Adjust(Profile, rules);
        AttacksOnSight = rules.AttacksOnSight;
        IdleShoutWait = CombatEngine.IdleShoutSeconds;
        ResetRaid();
    }

    private void ResetRaid()
    {
        CallWait = 0f;
        TouchWait = Raid is { TouchesFirst: true } ? 1f : Raid?.DeathTouchSeconds ?? 0f;
    }

    internal void EndRaidFight() => ResetRaid();
}

// Death touch, calls across the zone and being thrown about. docs/reference/raid-bosses.md has the rules.
public sealed partial class CombatEngine
{
    internal const float IdleShoutSeconds = 600f;
    private const float CallAgainSeconds = 300f;
    private const float HearMeters = 30f;
    private const int DeathTouchDamage = 20000;
    /// <summary>Share of its health that a mob must have lost to the player before it can summon them. June 1999 patch.</summary>
    private const int SummonDamagePercent = 10;
    private const int TossUpEffect = 84;
    private const int SmallestThrow = 5;

    /// <summary>A boss shouts to the whole zone.</summary>
    public event Action<CombatMob, string>? RaidShout;
    /// <summary>The player is thrown away from a mob: meters per second outward and upward.</summary>
    public event Action<CombatMob, float, float>? PlayerThrown;

    private void TickRaid(CombatMob mob, float dt)
    {
        if (mob.Raid is not { } rules) return;
        bool present = _player.IsAlive && Faces(mob);
        bool fighting = mob.Aggroed && present && !mob.IsCharmed;

        if (rules.CallsZone != "" && fighting)
        {
            mob.CallWait -= dt;
            if (mob.CallWait <= 0f) { mob.CallWait = CallAgainSeconds; CallZone(mob, rules); }
        }
        if (rules.DeathTouchSeconds > 0f)
        {
            bool woken = fighting || present && AllMobs.Any(m => m.IsAlive && m.Aggroed && TakesPart(m) && m.PlayerDamage > 0 && m.Raid?.Wakes == rules.TypeId);
            if (woken)
            {
                mob.TouchWait -= dt;
                if (mob.TouchWait <= 0f) { mob.TouchWait = rules.DeathTouchSeconds; DeathTouch(mob); }
            }
            else mob.EndRaidFight();
        }
        else if (!fighting) mob.EndRaidFight();

        if (rules.IdleShout == "" || fighting) return;
        mob.IdleShoutWait -= dt;
        if (mob.IdleShoutWait > 0f) return;
        mob.IdleShoutWait = IdleShoutSeconds;
        RaidShout?.Invoke(mob, rules.IdleShout);
        foreach (CombatMob other in AllMobs.Where(m => m.IsAlive && m != mob && Hears(rules, m) && DistanceToPlayer(m) <= HearMeters).DistinctBy(m => m.Name))
            Message?.Invoke($"{other.Name} says, '{rules.IdleAnswer}'");
    }

    private void CallZone(CombatMob mob, RaidRules rules)
    {
        RaidShout?.Invoke(mob, rules.CallsZone);
        foreach (CombatMob other in AllMobs)
        {
            if (other == mob || !other.IsAlive || other.Aggroed || other.IsCharmed || other.IsControlled || !Hears(rules, other)) continue;
            Anger(other);
            other.AttackTimer = Math.Max(other.AttackTimer, 1f);
        }
    }

    private static bool Hears(RaidRules rules, CombatMob mob) => !rules.Deaf.Contains(mob.Profile.TypeId);

    /// <summary>The boss calls a name and that one dies. Magic resistance can save the player at a distance, but never beside the boss.</summary>
    private void DeathTouch(CombatMob mob)
    {
        // A pet that holds the boss's attention is the one it names.
        PetState? pet = mob.Aggroed ? PetGuards(mob) : null;
        RaidShout?.Invoke(mob, (pet?.Name ?? _player.Name).ToUpperInvariant());
        if (pet == null && !InMeleeRange(mob)
            && SpellStrength(ResistType.Magic, PlayerResist(ResistType.Magic), mob.Level, _player.Level, 0, false, targetIsPlayer: true) <= 0)
        {
            Message?.Invoke("You resist the Cazic Touch spell!");
            CombatText?.Invoke(null, "Resist", 0);
            return;
        }
        bool before = mob.AggroPet;
        mob.AggroPet = pet != null;
        DamagePlayerSide(mob, DeathTouchDamage, with: "Cazic Touch");
        if (pet == null) mob.AggroPet = before;
    }

    /// <summary>
    /// Avatar Power hurls its victims a long way back, Gravity Flux tosses them up. The speeds are estimates:
    /// players in 1999 wrote of a few hundred feet, and of about ten seconds in the air.
    /// </summary>
    private void ThrowPlayer(CombatMob mob, MobSpell spell)
    {
        if (PetGuards(mob) != null || !_player.IsAlive) return;
        if (spell.Has(TossUpEffect)) PlayerThrown?.Invoke(mob, 3f, 38f);
        else if (spell.Push >= SmallestThrow)
        {
            // Squared, so that a bolt of force staggers and only Avatar Power hurls.
            float speed = spell.Push * spell.Push * 0.075f;
            PlayerThrown?.Invoke(mob, speed, speed / 2f);
        }
    }
}
