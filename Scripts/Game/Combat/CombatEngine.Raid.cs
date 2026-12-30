using System;
using System.Linq;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    /// <summary>Set for raid bosses only.</summary>
    [System.Text.Json.Serialization.JsonIgnore] public RaidRules? Raid { get; private set; }
    /// <summary>What its harmful spells do, as a share of EverQuest's. Raid bosses are tuned to smaller raids: RaidTuning.</summary>
    internal float SpellPower { get; set; } = 1f;
    /// <summary>A raid boss whose strength is made for a raid of 24 or 12. See RaidTuning.</summary>
    internal bool IsTuned { get; set; }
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

    /// <summary>How long this fight has lasted. Ending it starts over.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal float FightSeconds { get; set; }
    /// <summary>How often each spell at fixed times has had its turn in this fight, by the spell's number.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal Dictionary<int, int> TimersDone { get; } = new();
    /// <summary>When each of those who fight it did something last, for a boss that a crowd must not make easy.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal Dictionary<CombatEngine, double> Crowd { get; } = new();
    /// <summary>Some bosses reel only at the very start.</summary>
    internal bool ShrugsOffStuns => Profile.Has(MobSpecial.StunImmune) || Raid is { StunnableSeconds: > 0f and var early } && FightSeconds > early;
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
    /// <summary>The chat line of an attack that comes at a fixed time.</summary>
    public event Action<CombatMob, string>? RaidNoise;
    /// <summary>The player is thrown away from a mob: meters per second outward and upward.</summary>
    public event Action<CombatMob, float, float>? PlayerThrown;

    private void TickRaid(CombatMob mob, float dt)
    {
        if (mob.Raid is not { } rules) return;
        if (!mob.IsRemote) PassFightTime(mob, dt);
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

    /// <summary>
    /// Time in a boss's fight. Whoever owns the creature also lets it forget: everybody counts the same again, so the next
    /// real blow or taunt decides whom it goes for. The fight goes on, and whoever has it keeps it until then.
    /// </summary>
    internal void PassFightTime(CombatMob mob, float dt)
    {
        if (!mob.Aggroed || mob.Raid is not { } rules) return;
        float before = mob.FightSeconds;
        mob.FightSeconds += dt;
        if (rules.FurySeconds > 0f && before < rules.FurySeconds && mob.FightSeconds >= rules.FurySeconds && !mob.IsRemote) (_world ?? this).RaidNoise?.Invoke(mob, $"{mob.Name} {rules.FuryNoise}");
        if (mob.IsRemote || rules.ForgetsSeconds <= 0f || (int)(before / rules.ForgetsSeconds) == (int)(mob.FightSeconds / rules.ForgetsSeconds)) return;
        foreach (CombatEngine who in mob.Threat.Keys.ToList()) mob.Threat[who] = LeastThreat;
        foreach (CombatEngine who in mob.PetThreat.Keys.ToList()) mob.PetThreat[who] = LeastThreat;
        if (rules.ForgetsNoise != "") (_world ?? this).RaidNoise?.Invoke(mob, $"{mob.Name} {rules.ForgetsNoise}");
        else Near(mob, $"{mob.Name} rears up and forgets its quarrels.");
    }

    /// <summary>How long a spell waits for its turn when the creature is stunned or busy. After that it is left out until its next time.</summary>
    private const float TimerPatience = 8f;

    /// <summary>Casts what is due by the clock of the fight. Whoever holds the creature does it, and everybody's game keeps the same clock.</summary>
    private bool TickTimers(CombatMob mob)
    {
        if (mob.Raid is not { Timed.Count: > 0 } rules || mob.IsControlled || mob.IsCharmed) return false;
        foreach (RaidTimer timer in rules.Timed)
        {
            if (mob.Hp > mob.MaxHp * (timer.Below / 100f)) continue;
            int turn = TurnOf(timer, mob.FightSeconds);
            if (turn <= mob.TimersDone.GetValueOrDefault(timer.Spell.Id) || mob.FightSeconds - timer.First - (turn - 1) * timer.Every > TimerPatience) continue;
            if (!timer.Spell.IsAroundCaster && DistanceToFoe(mob) > timer.Spell.ReachMeters + mob.BodyRadius) continue;
            if (!MobBeginCast(mob, timer.Spell)) return false;
            NoteTimer(mob, timer.Spell);
            return true;
        }
        return false;
    }

    /// <summary>The spell has had its turn, in this game or another player's.</summary>
    internal static void NoteTimer(CombatMob mob, MobSpell spell)
    {
        if (mob.Raid?.Timed.FirstOrDefault(t => t.Spell.Id == spell.Id) is { } timer) mob.TimersDone[spell.Id] = TurnOf(timer, mob.FightSeconds + 1f);
    }

    private static int TurnOf(RaidTimer timer, float seconds) => seconds < timer.First ? 0 : 1 + (int)((seconds - timer.First) / timer.Every);

    /// <summary>Whoever did something in the last two minutes is still one of the crowd, so that taking turns does not help.</summary>
    private const double CrowdSeconds = 120;
    private const float FeedMeters = 200f;

    /// <summary>What is left of a blow when more fight a boss than it is made for.</summary>
    private int ShareOfCrowd(CombatMob mob, int amount)
    {
        if (mob.Raid is not { CrowdOf: > 0 and var most }) return amount;
        mob.Crowd[this] = (_world ?? this)._clock;
        double now = (_world ?? this)._clock;
        int many = mob.Crowd.Count <= most ? 0 : mob.Crowd.Values.Count(at => at > now - CrowdSeconds);
        return many <= most ? amount : Math.Max(1, (int)((long)amount * most / many));
    }

    /// <summary>How much harder a boss strikes that has been fought for too long.</summary>
    private static float FuryOf(CombatMob mob) => mob.Raid is { FurySeconds: > 0f and var from } && mob.FightSeconds > from ? 2f + (mob.FightSeconds - from) / 60f : 1f;

    /// <summary>This character has fallen, and some bosses live on that. On a server only the server counts it.</summary>
    internal void FeedBosses()
    {
        foreach (CombatMob mob in AllMobs)
            if (mob is { IsAlive: true, Aggroed: true, IsRemote: false, Raid.FeedsPercent: > 0 } && DistanceToPlayer(mob) <= FeedMeters)
                HealMob(mob, Math.Max(1, mob.MaxHp * mob.Raid.FeedsPercent / 100), "Death");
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

// The moves of the dragons in the Arena. docs/reference/dragon-flight.md.
public sealed partial class CombatEngine
{
    /// <summary>A dragon's move reaches everybody this game plays: the player, their test players, and the pets of all of them.</summary>
    /// <param name="percent">Of everybody's own health, instead of <paramref name="damage"/>.</param>
    /// <param name="share">What part of it somebody feels who stands there.</param>
    internal void DragonStrike(CombatMob mob, string name, ResistType resist, int damage, float percent, AbilityDef? look, Func<float, float, float, float> share, float outward, float upward)
    {
        int Of(int most, int strength, float part)
            => (int)MathF.Ceiling((percent > 0f ? most * percent / 100f : damage * Math.Max(ArenaFight.LeastPercent, strength) / 100f) * part);
        foreach (CombatEngine one in (Everyone?.Invoke() ?? []).Append(this).Distinct().Where(e => e.Aid == null && !e.Serves).ToList())
        {
            if (one._player.IsAlive && !one._feigned && !one.Away && share(one._playerX, one._playerY, one._playerZ) is > 0f and var part)
            {
                if (look != null) one.VisualEffect?.Invoke(look, null, false);
                (one._hurtBy, one._hurtAt) = (mob, Environment.TickCount64);
                one.HurtPlayer(mob, Of(one._player.MaxHp, one.SpellStrength(resist, one.PlayerResist(resist), mob.Level, one._player.Level, 0, true, targetIsPlayer: true), part), melee: false, magic: true, with: name);
                if (outward > 0f && one._player.IsAlive && !one._player.IsInvulnerable) one.PlayerThrown?.Invoke(mob, outward, upward);
            }
            if (one._pet is { IsAlive: true } pet && pet.Creature != mob && (pet.Stands ? share(pet.X, pet.Y, pet.Z) : share(one._playerX, one._playerY, one._playerZ)) is > 0f and var its)
                one.HurtPet(pet, mob, Of(pet.MaxHp, one.SpellStrength(resist, pet.Creature?.Resist(resist) ?? pet.Profile.Resists.GetValueOrDefault(resist, BaseResist), mob.Level, pet.Level, 0, true, targetIsPlayer: false), its), with: name);
        }
    }
}
