using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    private bool _aggroed;
    private int _playerDamage;

    /// <summary>In a fight with <see cref="Holder"/>. Ending the fight forgets everyone who took part.</summary>
    public bool Aggroed
    {
        get => _aggroed;
        set
        {
            _aggroed = value;
            if (value) return;
            FightSeconds = 0f;
            TimersDone.Clear();
            Crowd.Clear();
            Holder = null;
            Threat.Clear();
            PetThreat.Clear();
        }
    }

    /// <summary>The test player this mob is after, or null for the player.</summary>
    [JsonIgnore] public CombatEngine? Holder { get; internal set; }
    /// <summary>A dragon of the Arena. It goes for whoever has not beaten both of them alone, before anybody else, and strikes them much harder.</summary>
    [JsonIgnore] internal bool HatesUnproven { get; set; }
    /// <summary>How much the mob hates everyone in the fight.</summary>
    [JsonIgnore] internal Dictionary<CombatEngine, float> Threat { get; } = new();

    /// <summary>Damage from players, test players and their pets this life. Only a mob they have hurt calls its friends.</summary>
    public int PlayerDamage
    {
        get => _playerDamage;
        set { _playerDamage = value; if (value == 0) OthersDamage = 0; }
    }
    /// <summary>The part of <see cref="PlayerDamage"/> that test players did.</summary>
    internal int OthersDamage { get; set; }
    internal int LocalDamage => PlayerDamage - OthersDamage;
}

// Several characters in one fight. Each has an engine of their own, and all of them share the zone's mobs. The engine
// of whoever holds a mob's attention moves its timers, so a mob never acts twice. docs/reference/test-players.md.
public sealed partial class CombatEngine
{
    /// <summary>How far above the holder's threat someone must get before the mob turns to them.</summary>
    private const float TurnNear = 1.1f, TurnFar = 1.3f;
    internal const float KillShareMeters = 100f;

    /// <summary>The player's engine, for a test player. Null for the player's own.</summary>
    private readonly CombatEngine? _world;
    private CombatEngine? _castAlly;

    /// <summary>A test player's engine. Mobs, their deaths and all text belong to the player's engine.</summary>
    internal CombatEngine(CharacterState player, CombatEngine world) : this(player)
    {
        _world = world;
        _clock = world._clock;
    }

    /// <summary>The group in reach of group spells and songs, with this character in it.</summary>
    internal Func<IEnumerable<CombatEngine>>? Group { get; set; }
    /// <summary>Whether a test player's kill counts for the player.</summary>
    internal Func<CombatEngine, bool>? IsAlly { get; set; }
    /// <summary>How many share the experience of a kill.</summary>
    internal Func<int>? Sharers { get; set; }
    /// <summary>Who gets helpful spells for one character. Null for the caster.</summary>
    internal CombatEngine? AllyTarget { get; set; }
    /// <summary>The target is that friend's pet, or the player's own.</summary>
    internal bool AllyPet { get; set; }
    /// <summary>Where that pet is, which can be far from its owner.</summary>
    internal Func<(float X, float Y, float Z)>? AllyPetPlace { get; set; }
    private bool _castOnPet;
    /// <summary>The friend a spell is being cast on.</summary>
    /// <summary>The spell taking hold now goes to a friend alone, and leaves the caster out.</summary>
    internal bool HelpsAnother(AbilityDef ability) => ability.TargetType == AbilityTarget.SingleAlly && !_castOnPet && !Friends(ability).Contains(this);
    internal CombatEngine? CastAlly => _casting != null ? _castAlly : null;
    /// <summary>A helpful spell reached somebody else.</summary>
    internal event Action<AbilityDef, CombatEngine>? AllyReached;
    /// <summary>A test player hurt a mob.</summary>
    internal event Action<CombatEngine, CombatMob, int, string>? OtherHit;

    internal IReadOnlyList<CombatMob> AllMobs => (_world ?? this)._mobs;
    /// <summary>What <see cref="CombatMob.Holder"/> says when a mob is after this character.</summary>
    private CombatEngine? AsHolder => _world == null ? null : this;
    internal bool Holds(CombatMob mob) => ReferenceEquals(mob.Holder, AsHolder);
    private bool TakesPart(CombatMob mob) => Holds(mob) || mob.Threat.ContainsKey(this) || mob.PetThreat.ContainsKey(this);
    internal (float X, float Y, float Z) Place => (_playerX, _playerY, _playerZ);
    private float DistanceTo(CombatEngine other)
        => MathF.Sqrt(MathF.Pow(other._playerX - _playerX, 2) + MathF.Pow(other._playerY - _playerY, 2) + MathF.Pow(other._playerZ - _playerZ, 2));
    /// <summary>How far away the one is who gets a helpful spell: the friend, or the friend's pet if that is the target.</summary>
    private float DistanceToHelped(CombatEngine ally)
    {
        if (!AllyPet || ally != AllyTarget || AllyPetPlace?.Invoke() is not { } pet) return DistanceTo(ally);
        return MathF.Sqrt(MathF.Pow(pet.X - _playerX, 2) + MathF.Pow(pet.Y - _playerY, 2) + MathF.Pow(pet.Z - _playerZ, 2));
    }
    private bool _retired;
    internal bool CanFight => _player.IsAlive && !_feigned && !_retired && !Away;

    /// <summary>The fights that matter to the player: their own and those of their group or raid.</summary>
    internal IReadOnlyList<CombatMob> OwnFights()
        => _mobs.All(m => m.Holder == null) ? _mobs : _mobs.Where(m => m.Holder == null || m.Threat.ContainsKey(this) || IsAlly?.Invoke(m.Holder) == true).ToList();

    /// <summary>Whether the creature is in a fight with this character, their group or raid, or a pet of one of them.</summary>
    internal bool FightsOurSide(CombatMob mob)
    {
        if (!mob.Aggroed) return false;
        if (TakesPart(mob)) return true;
        CombatEngine world = _world ?? this;
        var friends = Group?.Invoke().ToHashSet();
        bool Ours(CombatEngine who) => who == this || friends?.Contains(who) == true
            || (_world == null || world.IsAlly?.Invoke(this) == true) && (who == world || world.IsAlly?.Invoke(who) == true);
        return Ours(mob.Holder ?? world) || mob.Threat.Keys.Any(Ours) || mob.PetThreat.Keys.Any(Ours);
    }

    /// <summary>Time goes on for spells and timers of mobs while the player lies dead.</summary>
    internal void PassTime(float dt) => _clock += dt;

    // ------------------------------------------------------------------------------------------------ threat

    /// <summary>Starts a fight with this character, or adds to their threat in one that is under way.</summary>
    internal void Anger(CombatMob mob, float threat = 1f) => AddHate(mob, Minded(threat), pet: false);

    /// <param name="pet">It is the pet of this character that it hates, and its owner only a little.</param>
    private void AddHate(CombatMob mob, float threat, bool pet)
    {
        // What a fallen test player's spells still do angers nobody, and a charmed creature is angry at nobody.
        if (_world != null && !Fights(pet) || mob.IsCharmed) return;
        Dictionary<CombatEngine, float> hate = pet ? mob.PetThreat : mob.Threat;
        if (mob.IsRemote)
        {
            // The server decides whom it turns to.
            hate[this] = Math.Max(LeastThreat, hate.GetValueOrDefault(this) + threat);
            Far?.Anger(mob, threat, pet);
            return;
        }
        if (!mob.Aggroed)
        {
            mob.Aggroed = true;
            Take(mob, pet);
        }
        hate[this] = Math.Max(LeastThreat, hate.GetValueOrDefault(this) + threat);
        if (mob.Raid is { CrowdOf: > 0 }) mob.Crowd[this] = (_world ?? this)._clock;
        float mine = HateFor(mob, pet);
        // Whoever sends a pet has to answer for it once the pet is gone.
        if (pet && CanFight) mob.Threat.TryAdd(this, LeastThreat);
        if (Holds(mob) && mob.AggroPet == pet)
        {
            // Whoever calms it down may leave it to somebody else.
            if (threat < 0f && MostHatedBeside(mob, pet) > mine * TurnNear) Turn(mob);
            return;
        }
        CombatEngine holder = mob.Holder ?? _world ?? this;
        bool close = pet ? _pet is { Stands: true } own && own.Reaches(mob) : InMeleeRange(mob);
        bool nearer = mob.Profile.Has(MobSpecial.TurnsToNearest) && DistanceToFoe(mob, pet) < holder.DistanceToFoe(mob, mob.AggroPet);
        float needed = holder.HateFor(mob, mob.AggroPet) * (!close ? TurnFar : nearer ? 1f : TurnNear);
        if (!holder.Fights(mob.AggroPet) || (!mob.IsRooted || !pet && IsPrey(mob)) && mine > needed) Take(mob, pet);
    }

    /// <summary>The strongest hate for anybody who can fight, without this character or without their pet.</summary>
    private float MostHatedBeside(CombatMob mob, bool pet) => Math.Max(
        mob.Threat.Where(t => (pet || t.Key != this) && t.Key.Fights(false)).Select(t => t.Key.HateFor(mob, false)).DefaultIfEmpty().Max(),
        mob.PetThreat.Where(t => (!pet || t.Key != this) && t.Key.Fights(true)).Select(t => t.Value).DefaultIfEmpty().Max());

    private const float LeastThreat = 1f;

    /// <summary>In the Arena: this character has not beaten both dragons in their lairs.</summary>
    internal bool Unproven { get; set; }
    /// <summary>More than anybody can earn in a fight.</summary>
    private const float UnprovenHate = 1e9f;
    private bool IsPrey(CombatMob mob) => mob.HatesUnproven && Unproven;

    /// <summary>What a creature's hate counts for right now. It hates whoever sits a third more, and only while they sit.</summary>
    private float HateFor(CombatMob mob, bool pet)
        => pet ? mob.PetThreat.GetValueOrDefault(this) : EarnedHate(mob) + (IsPrey(mob) ? UnprovenHate : 0f);

    private float EarnedHate(CombatMob mob) => mob.Threat.GetValueOrDefault(this) * (PlayerSitting ? SittingHate : 1f);

    private const float SittingHate = 1.35f;

    /// <summary>Somebody who sits down may draw a creature to them without doing anything else.</summary>
    internal static void WeighSitters(CombatMob mob, CombatEngine holder)
    {
        if (!mob.Aggroed || mob.IsRemote || mob.IsCharmed || mob.IsRooted) return;
        CombatEngine? most = null;
        float needed = 0f, best = 0f;
        foreach (CombatEngine who in mob.Threat.Keys)
        {
            if (!who.PlayerSitting || !who.CanFight || who == holder && !mob.AggroPet) continue;
            if (needed == 0f) needed = holder.HateFor(mob, mob.AggroPet);
            float hate = who.HateFor(mob, false);
            if (hate <= best || hate <= needed * (who.InMeleeRange(mob) ? TurnNear : TurnFar)) continue;
            (most, best) = (who, hate);
        }
        most?.Take(mob);
    }

    /// <summary>How much farther than usual this creature notices the character: less for sneaking, more for sitting.</summary>
    internal float NoticedFrom(bool keen) => NoticeRange * (PlayerSitting ? keen ? 2f : 1.25f : 1f);

    /// <summary>What the creature makes of it. Some spells make their owner more or less offensive, but calming always calms.</summary>
    private float Minded(float threat) => threat <= 0f ? threat : threat * Math.Max(0f, 1f + _player.HatePct / 100f) * _spellHate;

    private void Take(CombatMob mob, bool pet = false)
    {
        // No taunt helps those who should not be there.
        if (!mob.AggroPet && (pet || !IsPrey(mob)) && mob.Aggroed && (mob.Holder ?? _world ?? this) is var held && held.IsPrey(mob) && mob.Threat.ContainsKey(held) && held.CanFight) return;
        // What it was casting at rest, or at somebody else, ends there.
        if (_world?.Serves == true && mob.Holder != this) mob.Casting = null;
        mob.Holder = AsHolder;
        mob.AggroPet = pet;
        // The player's engine has every mob of the zone already.
        if (_world == null) return;
        // A first blow can kill, and adding a mob without health would fill it up again.
        int hp = mob.Hp;
        AddMob(mob);
        mob.Hp = hp;
    }

    /// <summary>A taunt puts the character just above everyone else. It may fail against someone else's mob.</summary>
    internal void Taunt(CombatMob mob, bool always = false)
    {
        if (mob.Profile.Has(MobSpecial.TauntImmune) || mob.Raid?.IgnoresTauntsOf == _player.Class)
        {
            Message?.Invoke($"{mob.Name} ignores your taunts.");
            Anger(mob);
            return;
        }
        if (!always && mob.Aggroed && (!Holds(mob) || mob.AggroPet) && !Roll(Math.Clamp(60 + (_player.Level - mob.Level) * 5, 10, 95)))
        {
            Message?.Invoke($"You fail to taunt {mob.Name}.");
            Anger(mob);
            return;
        }
        if (mob.IsRemote) Far?.Taunt(mob);
        else
        {
            Anger(mob);
            mob.Threat[this] = MostHate(mob) + 1f;
            Take(mob);
        }
        Message?.Invoke($"You taunt {mob.Name}!");
    }

    private static float MostHate(CombatMob mob) => mob.Threat.Keys.Select(who => who.EarnedHate(mob)).Concat(mob.PetThreat.Values).DefaultIfEmpty().Max();

    /// <summary>The mob forgets this character and turns to the next, or the fight is over.</summary>
    internal void Forget(CombatMob mob) => Lose(mob);

    private void Lose(CombatMob mob)
    {
        bool known = mob.Threat.Remove(this);
        if (mob.IsRemote)
        {
            if (known || mob.Aggroed && Holds(mob)) Far?.Forget(mob);
            return;
        }
        // A pet fights on without its owner.
        if (mob.Aggroed && Holds(mob) && !mob.AggroPet) Turn(mob);
    }

    /// <summary>Everything forgets this character, as when they feign death or leave.</summary>
    internal void LoseAll()
    {
        foreach (CombatMob mob in AllMobs) Lose(mob);
    }

    /// <summary>A test player goes for good.</summary>
    internal void Retire()
    {
        LosePet();
        _retired = true;
        LoseAll();
    }

    /// <summary>Hands the character's fights to the others in them. Without others the mobs stay as they are.</summary>
    private void PassOnFights()
    {
        foreach (CombatMob mob in AllMobs)
            if (_world != null || mob.IsRemote || mob.Threat.Any(t => t.Key != this && t.Key.CanFight)) Lose(mob);
    }

    private void HealThreat(CombatEngine healed, int amount)
    {
        if (amount <= 0) return;
        foreach (CombatMob mob in AllMobs)
            if (mob.IsAlive && mob.Aggroed && healed.TakesPart(mob)) Anger(mob, amount * .5f);
    }

    /// <summary>What a harmful effect is worth in threat, by level, so that crowd control draws attention.</summary>
    private float EffectThreat(ActiveEffect effect) => effect.IsLull ? 0f : 5f + _player.Level * (effect.IsMez || effect.IsStun || effect.SlowPct > 0f ? 1.5f : .5f);

    // ------------------------------------------------------------------------------------------------ friends

    /// <summary>Everyone a helpful ability reaches.</summary>
    private List<CombatEngine> Friends(AbilityDef ability)
    {
        if (LendsIllusion(ability) is { } model) return [model];
        if (_massBuff && IsGroupBuff(ability) && Everyone != null) return Everyone().Append(this).Distinct().Where(e => e._player.IsAlive && DistanceTo(e) <= SongRangeMeters).ToList();
        if (ability.TargetType == AbilityTarget.SingleAlly) return [_castAlly is { _player.IsAlive: true } ally ? ally : this];
        if (ability.TargetType != AbilityTarget.Group || Group == null) return [this];
        float reach = ability.IsSong ? ReachOf(ability) * SongReach : Farther(ability, ReachOf(ability));
        return Group().Append(this).Distinct().Where(e => e._player.IsAlive && DistanceTo(e) <= reach).ToList();
    }

    /// <summary>The others whom a group spell reaches now.</summary>
    internal IEnumerable<CombatEngine> Companions(AbilityDef ability) => Friends(ability).Where(f => f != this);

    internal void HealFriend(CombatEngine friend, AbilityDef ability, int amount)
    {
        if (friend.Aid is { } far)
        {
            far.Heal(this, ability, amount);
            HealedFar(friend, amount);
            Message?.Invoke($"{ability.Name} heals {friend._player.Name}.");
            AllyReached?.Invoke(ability, friend);
            return;
        }
        int healed = friend.ApplyHealing(amount, friend == this ? ability.Name : Of(_player.Name, ability.Name), always: !ability.IsSong);
        HealThreat(friend, healed);
        SpinSilk(friend, ability, amount - healed);
        if (friend == this) return;
        if (healed > 0 || !ability.IsSong) Message?.Invoke(HealingLine(ability.Name, healed, friend._player.Name));
        AllyReached?.Invoke(ability, friend);
    }

    internal void StrengthenFriend(CombatEngine friend, AbilityDef ability, ActiveEffect effect)
    {
        if (friend.Aid is { } far) far.Strengthen(this, ability, effect);
        else if (!friend._player.AddEffect(effect.Clone()) && !ability.IsSong) Message?.Invoke(NoHold);
        if (friend != this && ability.HealMax <= 0f) AllyReached?.Invoke(ability, friend);
    }

    // ------------------------------------------------------------------------------------------------ kills

    /// <summary>A test player's kill. It counts for the player when they helped, or when their group or raid made it.</summary>
    private void FinishKill(CombatMob mob, CombatEngine killer)
        => HandleMobDeath(mob, killer._player.Name, credited: mob.LocalDamage > 0 || IsAlly?.Invoke(killer) == true);

    /// <summary>How much this zone teaches. See <see cref="Experience.ZoneModifier"/>.</summary>
    internal int ZoneModifier { get; set; } = Experience.UsualZone;

    private int Share(CombatMob mob)
    {
        // Whoever stays behind learns nothing from what the others do.
        if (mob.LocalDamage <= 0 && DistanceToPlayer(mob) > KillShareMeters) return 0;
        return Experience.ForKill(_player, mob.Level, ZoneModifier, Math.Max(mob.KillSharers, Sharers?.Invoke() ?? 1));
    }
}
