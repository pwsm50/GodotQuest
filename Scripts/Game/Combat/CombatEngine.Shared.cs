using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    /// <summary>The server owns this creature. Its health, effects and hate change only when the server says so.</summary>
    [JsonIgnore] internal bool IsRemote { get; set; }
    /// <summary>How many players the server gives a part of the kill.</summary>
    [JsonIgnore] internal int KillSharers { get; set; } = 1;
}

/// <summary>What a player's game asks the server to do to a creature the server owns.</summary>
internal interface IFarFights
{
    /// <param name="pet">The player's pet does it, and draws the hate.</param>
    /// <param name="jolts">A spell that can tear roots.</param>
    /// <param name="source">What the chat calls it.</param>
    void Hit(CombatMob mob, int amount, bool melee, bool pet = false, bool jolts = false, string source = "");
    void Anger(CombatMob mob, float threat, bool pet = false);
    void Taunt(CombatMob mob, bool pet = false);
    /// <summary>The player ducks out of the fight and is hated less.</summary>
    void Evade(CombatMob mob, float less);
    void Forget(CombatMob mob, bool pet = false);
    /// <param name="own">It is the creature's own spell or a friend's, not the player's.</param>
    void Enchant(CombatMob mob, ActiveEffect effect, bool own);
    void Dispel(CombatMob mob, ActiveEffect effect);
    void Heal(CombatMob mob, int amount);
    /// <summary>It loses mana, by its own spell or by one of the player.</summary>
    void Drain(CombatMob mob, int amount);
    void Banish(CombatMob mob);
    /// <summary>A blow of the player knocks it back.</summary>
    void Push(CombatMob mob);
    /// <summary>Silk drags it to the player's feet.</summary>
    void Drag(CombatMob mob);
    /// <summary>The creature that the player holds by a charm is hurt.</summary>
    void Wound(CombatMob mob, int amount);
    void Uncharm(CombatMob mob);
}

/// <summary>The way to another player who gets help. Their own game works out what it does.</summary>
internal interface IFarAid
{
    /// <param name="by">The player of this game, or one of their test players.</param>
    void Heal(CombatEngine by, AbilityDef ability, int amount);
    void Strengthen(CombatEngine by, AbilityDef ability, ActiveEffect effect);
    void Land(CombatEngine by, AbilityDef ability, float power, bool pulse, int healing, int longer, bool pet = false, int again = 0);
    /// <param name="by">The warrior who begins or ends to protect them.</param>
    void Shield(CombatEngine by, bool begins);
    /// <summary>The warrior in front takes a share of a blow against one of this game.</summary>
    void ShieldBlow(CombatEngine from, CombatMob mob, int share);
    /// <summary>What a cocoon or a thread of silk does to them.</summary>
    void Silk(CombatEngine by, SilkHelp what, int amount = 0);
}

// Creatures that a server and several games share. The server keeps their health, effects and hate, with one engine per
// player. The game of the player a creature is after runs its swings and spells. docs/online-play.md.
public sealed partial class CombatEngine
{
    /// <summary>The way to the server, in a game that is on one.</summary>
    internal IFarFights? Far { get; set; }
    /// <summary>The world's own engine on a server. Nobody plays its character.</summary>
    internal bool Serves { get; init; }
    /// <summary>On a server: the player is dead, feigns death or cannot be reached.</summary>
    internal bool Away { get; private set; }
    /// <summary>On a server, what someone near a creature would hear.</summary>
    internal Action<CombatMob, string>? Overheard { get; set; }

    // ------------------------------------------------------------------------------------------------ other players

    /// <summary>Set for somebody who plays on another computer.</summary>
    internal IFarAid? Aid { get; set; }
    /// <summary>What their gear and abilities add to the healing and length of the spell that arrives, and to the second try of a Death Pact.</summary>
    private (int Healing, int Longer, int Again) _aidFocus;

    /// <summary>Another player's spell reaches this one.</summary>
    internal void LandFrom(CombatEngine caster, AbilityDef ability, float power, bool pulse, int healing, int longer, int again = 0)
    {
        if (ability.Spell is not { } spell) return;
        caster._aidFocus = (healing, longer, again);
        LandOnPlayer(spell, new ClassCast(caster, ability, power, pulse));
    }

    /// <summary>What creatures think of a heal elsewhere. How much of it was needed is only known roughly.</summary>
    private void HealedFar(CombatEngine friend, int amount) => HealThreat(friend, Math.Min(amount, friend._player.MaxHp - friend._player.Hp));

    // ------------------------------------------------------------------------------------------------ in a player's game

    private void HitFar(CombatMob mob, int amount, string source, string kind, bool melee, bool pet, bool jolts)
    {
        bool soaks = melee || kind == "Pet";
        int shown = soaks ? SoakWithRune(mob.Effects, amount) : amount;
        Far?.Hit(mob, amount, soaks, pet, jolts, source);
        // The server counts every point of damage as hate.
        if (shown <= 0) { Show(mob, "Absorbed", 0, source); return; }
        shown = Math.Min(mob.Hp, shown);
        // It wakes there as well. Whether roots give way only the server knows.
        mob.Effects.RemoveAll(e => e.IsMez);
        mob.PlayerDamage += shown;
        if (_world != null) mob.OthersDamage += shown;
        Dictionary<CombatEngine, float> hate = pet ? mob.PetThreat : mob.Threat;
        hate[this] = hate.GetValueOrDefault(this) + shown;
        // The server knows of the damage, but not how much the creature minds it.
        if (!pet && (_player.HatePct != 0 || _spellHate != 1f)) Far?.Anger(mob, Minded(shown) - shown);
        Show(mob, kind, -shown, source);
        DamageDealt?.Invoke(mob, shown);
        _world?.OtherHit?.Invoke(this, mob, shown, pet ? $"pet {source}".TrimEnd() : source);
    }

    /// <summary>Puts an effect on a creature, and on the server's as well when that owns it.</summary>
    private bool PlaceOn(CombatMob mob, ActiveEffect effect, bool own = false)
    {
        ActiveEffect sent = effect.Clone();
        if (!SpellStacking.Place(mob.Effects, effect)) return false;
        if (mob.IsRemote) Far?.Enchant(mob, sent, own);
        return true;
    }

    /// <summary>Lets time pass for the effects on a creature of the server. What they do to it happens there.</summary>
    internal static void FadeEffects(CombatMob mob, float dt)
    {
        for (int i = mob.Effects.Count - 1; i >= 0; i--)
            if (mob.Effects[i] is { DurationSeconds: > 0f } effect && (effect.RemainingSeconds -= dt) <= 0f) mob.Effects.RemoveAt(i);
    }

    /// <summary>The server says whom a creature is after. The engine is null when it fights nobody.</summary>
    internal static void Follow(CombatMob mob, CombatEngine? fights, bool own, bool pet = false)
    {
        CombatEngine? holder = own ? null : fights;
        bool changed = mob.Aggroed != (fights != null) || mob.Holder != holder || mob.AggroPet != (pet && fights != null);
        if (!changed) return;
        if (fights == null) { mob.Aggroed = mob.AggroPet = false; mob.Casting = null; mob.StrikeTimer = 0f; return; }
        mob.Aggroed = true;
        mob.Holder = holder;
        mob.AggroPet = pet;
        mob.Casting = null;
        mob.CastTarget = null;
        mob.StrikeTimer = 0f;
        // This game swings for it, at the player or at one of their test players.
        if (own || fights.Far != null) mob.AttackTimer = Math.Max(mob.AttackTimer, .8f);
    }

    /// <summary>A creature of the server has died.</summary>
    internal void DieFar(CombatMob mob, string killer, bool credited) => HandleMobDeath(mob, killer, credited);

    // ------------------------------------------------------------------------------------------------ on the server

    internal void Struck(CombatMob mob, int amount, bool melee, bool pet, bool jolts = false, string source = "") => DamageMob(mob, amount, source, melee: melee, by: pet ? _pet : null, jolts: jolts);

    internal void Taunted(CombatMob mob, bool pet)
    {
        AddHate(mob, 1f, pet);
        if (!Fights(pet) || !mob.Aggroed) return;
        (pet ? mob.PetThreat : mob.Threat)[this] = MostHate(mob) + 1f;
        Take(mob, pet);
    }

    internal void Enchanted(CombatMob mob, ActiveEffect effect, bool own)
    {
        if (!mob.IsAlive) return;
        if (effect.Id == EggsEffect) { LayEgg(mob); return; }
        if (effect.IsBusy && IsBoss(mob)) return;
        // A game that has only just seen the fight may think it still reels.
        if (effect.IsStun && !own && mob.ShrugsOffStuns) effect.IsStun = false;
        effect.Caster = own ? null : this;
        if (SpellStacking.Place(mob.Effects, effect))
        {
            if (effect.BiteIn != null)
            {
                // It bites as it lands, so a changed game must not get it to end early and land again.
                effect.IsDebuff = true;
                effect.IsMez = effect.IsRoot = false;
                effect.DurationSeconds = effect.RemainingSeconds = Math.Max(SongDurationSeconds, effect.DurationSeconds);
            }
            SyncHpBonus(mob);
            if (effect.IsCharm && !own) BeginCharm(mob);
        }
        if (mob.IsControlled) mob.Casting = null;
    }

    /// <summary>Hate that a player's game tells of. A pet that only this server lost sight of counts as its owner.</summary>
    internal void Angered(CombatMob mob, float threat, bool pet) => AddHate(mob, threat, pet && PetFights);

    internal static void Dispelled(CombatMob mob, string effect)
    {
        if (mob.Effects.FirstOrDefault(e => !e.IsDebuff && e.Id == effect) is not { } buff) return;
        mob.Effects.Remove(buff);
        SyncHpBonus(mob);
    }

    internal static void Healed(CombatMob mob, int amount)
    {
        if (mob.IsAlive && amount > 0) mob.Hp = Math.Min(mob.MaxHp, mob.Hp + Math.Min(amount, mob.MaxHp));
    }

    internal static void Drained(CombatMob mob, int amount)
    {
        if (mob.IsAlive && amount > 0) mob.Mana = Math.Max(0, mob.Mana - Math.Min(amount, mob.MaxMana));
    }

    internal void GoAway(bool away)
    {
        if (Away == away) return;
        Away = away;
        if (away) LoseAll();
    }

    /// <summary>Time for the creatures that are after somebody. Their swings and spells come from that player's game.</summary>
    internal void TickHeld(float dt)
    {
        for (int i = 0; i < _mobs.Count; i++)
        {
            CombatMob mob = _mobs[i];
            if (!mob.IsAlive || mob.Holder == null) continue;
            TickMobEffects(mob, dt);
            if (!mob.IsAlive) continue;
            PassFightTime(mob, dt);
            SyncHpBonus(mob);
            if ((mob.RegenWait -= dt) <= 0f) { mob.RegenWait = EffectTickSeconds; RegainMana(mob); }
            // The game that casts says when it is done. This only guards against one that has gone.
            if (mob.Casting != null && (mob.CastRemaining -= dt) < -3f) mob.Casting = null;
        }
    }
}
