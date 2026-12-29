using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// Kick, Bash, Backstab, the monks' strikes, Intimidation, and the three great abilities on long timers: Harm Touch, Lay on Hands
// and Mend. Strength, timers and stuns from the TAKP server, written fresh for this engine. See docs/reference/melee.md.
public sealed partial class CombatEngine
{
    internal const string StrikeFlag = "strike", RangedFlag = "ranged", TouchFlag = "touch", HealingFlag = "healing";
    /// <summary>Kick, Bash, Backstab and the like share one timer, as in EverQuest.</summary>
    private const string StrikeTimer = "timer:strike";
    /// <summary>Creatures above this level are never stunned by a bash.</summary>
    private const int UnstunnableAbove = 55;
    private const float IntimidationSeconds = 6f;
    private const int FearSpell = 229;

    /// <summary>What a strike hurts with, on the scale of a weapon's damage, before the skill adds to it.</summary>
    private static readonly Dictionary<string, int> StrikeBase = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Bash"] = 2, ["Slam"] = 1, ["Kick"] = 3, ["Round Kick"] = 5, ["Tiger Claw"] = 4, ["Eagle Strike"] = 7, ["Dragon Punch"] = 12, ["Flying Kick"] = 25, ["Intimidation"] = 2,
    };
    private static readonly int[] StrikeSteps = [25, 75, 125, 175];

    private CombatMob? _doubted;
    private float _doubtTimer;

    /// <summary>The base damage of a strike at a skill value: one more at 25, 75, 125 and 175.</summary>
    internal static int StrikeDamage(string name, int skill) => StrikeBase.GetValueOrDefault(name) + StrikeSteps.Count(step => skill >= step);

    /// <summary>Which strike to choose while they all wait for the same timer: the hardest, or one that can break off a spell.</summary>
    internal static int StrikeWorth(AbilityDef ability, CombatMob foe)
        => ability.Name == "Backstab" || foe.Casting != null && ability.Name is ("Bash" or "Slam") ? 100 : StrikeBase.GetValueOrDefault(ability.Name);

    /// <summary>The timer an ability waits for. Most have their own.</summary>
    private static string TimerOf(AbilityDef ability)
        => ability.HasFlag(StrikeFlag) ? StrikeTimer : ability.HasFlag(RangedFlag) ? RangedTimer : ability.HasFlag(Discipline.Flag) ? Discipline.Timer 
            : ability.IsClassSkill ? ClassSkills.TimerOf(ability.Id) : AlternateAbilities.Family(ability.Id);

    /// <summary>Seconds until it can be used again.</summary>
    private float ReuseOf(AbilityDef ability)
        => ability.HasFlag(StrikeFlag) ? ability.RecastSeconds / Quickness
            : ability.HasFlag(RangedFlag) ? GetWeaponDelaySeconds(EquipSlot.Range)
            : ability.IsClassSkill ? Math.Max(0f, ability.RecastSeconds - _player.Alternate.Value(AaEffect.ShorterWait, ClassSkills.NumberOf(ability.SkillId)))
            : Discipline.Of(ability.Id)?.ReuseAt(_player.Level) ?? Math.Max(1f, ability.RecastSeconds - SoonerBy(ability));

    private float Quickness => 1f + Math.Clamp(_player.HastePct, -50f, 150f) / 100f;

    /// <summary>Why a melee ability cannot be used at all right now, or null.</summary>
    private string? WhyNoStrike(AbilityDef ability, CombatMob? target)
    {
        if (ability.HasFlag(RangedFlag)) return WhyNoShot(target);
        if (!ability.HasFlag(StrikeFlag)) return null;
        if (target is { IsAttackable: false }) return $"You cannot attack {target.Name}.";
        // Slam comes with the body, not with training.
        if (ability.Name == "Slam") return null;
        if (!_player.KnowsSkill(ability.SkillId) && !_player.AllAbilities) return $"You do not know how to use {ability.Name} yet.";
        if (ability.Name == "Backstab" && !StabsWith(_player.GetEquippedItem(EquipSlot.MainHand))) return "You need a piercing weapon in your main hand to backstab.";
        return ability.Name == "Bash" && !Slams(_player.Race) && !BashesWithShield && !BashesWithTwoHands ? "You need a shield to bash." : null;
    }

    private static bool StabsWith(ItemDef? weapon) => weapon is { IsWeapon: true } && SkillDatabase.CombatSkillForWeapon(weapon) == SkillDatabase.OneHandPiercing;
    /// <summary>The big races need no shield.</summary>
    internal static bool Slams(RaceId race) => race is RaceId.Ogre or RaceId.Troll or RaceId.Barbarian;
    private bool BashesWithShield => _player.GetEquippedItem(EquipSlot.OffHand) is { Kind: ItemKind.Shield };

    private bool BashesWithTwoHands => Learned(AaEffect.TwoHandBash) > 0 && _player.GetEquippedItem(EquipSlot.MainHand) is { IsWeapon: true, IsTwoHanded: true };

    /// <summary>Carries out one of the abilities of this file, of the ranged ones or of the disciplines. False when it is none of them.</summary>
    private bool UseMeleeAbility(AbilityDef ability, CombatMob? target)
    {
        if (ability.HasFlag(Discipline.Flag)) { StartDiscipline(ability); return true; }
        if (ability.Name == "Mend" && ability.HasFlag(HealingFlag)) { VisualEffect?.Invoke(ability, null, false); Mend(); return true; }
        if (ability.HasFlag(HealingFlag)) { LayHands(ability); return true; }
        if (target is not { IsAlive: true }) return ability.HasFlag(StrikeFlag) || ability.HasFlag(RangedFlag) || ability.HasFlag(TouchFlag);
        if (ability.HasFlag(TouchFlag)) { VisualEffect?.Invoke(ability, target, false); HarmTouch(ability, target); return true; }
        if (ability.HasFlag(RangedFlag)) { Shoot(target); return true; }
        if (!ability.HasFlag(StrikeFlag)) return false;
        StandUp();
        Anger(target);
        if (ability.Name == "Intimidation")
        {
            _doubted = target;
            _doubtTimer = IntimidationSeconds;
            Message?.Invoke($"You try to fill {target.Name} with doubt.");
        }
        else if (ability.Name == "Backstab") Backstab(target);
        else
        {
            Strike(target, ability.Name, ability.SkillId);
            if (_player.Class == ClassId.Monk && ability.Name != "Kick") StrikeAgain(target);
        }
        return true;
    }

    // ------------------------------------------------------------------------------------------------ strikes

    /// <param name="again">It comes on top of another blow, so a readied one waits and nothing is practiced.</param>
    private void Strike(CombatMob mob, string name, string skillId, bool again = false)
    {
        int skill = _player.GetSkill(skillId);
        int strength = StrikeDamage(name, skill), least = 1;
        bool trained = _player.KnowsSkill(skillId) && name != "Slam";
        if (name == "Bash" && BashesWithShield)
            strength = Math.Min(strength + _player.Scaled(_player.GetEquippedItem(EquipSlot.OffHand)!, _player.GetEquippedItem(EquipSlot.OffHand)!.Ac), strength + _player.Level / 5 + 2);
        if (name == "Flying Kick") least = Math.Max(1, _player.Level * 4 / 5);
        // Readied for this very blow, and gone with it whether it lands or not.
        int harder = again ? 0 : TakeReadied(name);
        bool lands = BlowLands(mob, skillId, StrikeSlot(name), practices: trained && !again, name: name);
        if (!lands) return;
        int damage = trained ? PlayerBlow(mob, skillId, strength, least: least) : 1;
        damage += damage * harder / 100;
        if (name == "Bash") _spellHate = 1f + BashHate() / 100f;
        DamageMob(mob, damage, name, melee: true);
        _spellHate = 1f;
        if (!mob.IsAlive) return;
        if (name == "Dragon Punch" && !again) ForceBack(mob);
        if (!mob.IsAlive) return;
        if (name is "Bash" or "Slam" || name == "Dragon Punch" && harder > 0 || name == "Kick" && _player.Class == ClassId.Warrior && _player.Level >= 55) StunOrInterrupt(mob);
    }

    /// <summary>Where the strike comes from, which decides whether it counts as magical.</summary>
    private static EquipSlot StrikeSlot(string name)
        => name.Contains("Kick") ? EquipSlot.Feet : name is "Bash" or "Slam" ? EquipSlot.OffHand : name == "Intimidation" ? EquipSlot.MainHand : EquipSlot.Hands;

    /// <summary>A hard blow stuns for two seconds, or at least breaks off a spell.</summary>
    private void StunOrInterrupt(CombatMob mob)
    {
        int above = _player.Level - mob.Level;
        bool canStun = mob.Level <= UnstunnableAbove && !mob.Profile.Has(MobSpecial.StunImmune);
        if (canStun && Roll(Math.Max(2, (_player.Level > 60 ? 40 : 45) + Math.Sign(above) * above * above / 2)))
        {
            if (!PlaceOn(mob, new ActiveEffect { Id = "bash", Name = "Stunned", Source = _player.Name, IsDebuff = true, IsStun = true, DurationSeconds = 2f, RemainingSeconds = 2f, IconGlyph = "!", Caster = this })) return;
            Message?.Invoke($"{mob.Name} is stunned!");
            if (mob.Casting != null) InterruptMobCast(mob);
            return;
        }
        if (mob.Casting == null) return;
        int chance = 100 + Math.Min(0, above) * 10;
        chance = mob.Level > 65 ? 2 : mob.Level > 55 ? chance / 2 : mob.Level > 50 ? chance * 3 / 4 : chance;
        if (Roll(chance)) InterruptMobCast(mob);
    }

    private void Backstab(CombatMob mob)
    {
        // From the front it is only another stab.
        bool behind = IsBehind(mob);
        if (!behind && Learned(AaEffect.StabFromFront) == 0) { PlayerSwung?.Invoke(mob); PlayerMeleeSwing(mob); return; }
        Stab(mob, behind);
        if (_player.Level > 54 && mob.IsAlive && _player.IsAlive && _rng.Next(500) < DoubleAttackChance) Stab(mob, behind);
        TryWeaponProc(mob, EquipSlot.MainHand);
    }

    /// <param name="behind">Otherwise it is Chaotic Stab, which does the least that a backstab can.</param>
    private void Stab(CombatMob mob, bool behind)
    {
        if (!BlowLands(mob, SkillDatabase.Backstab, EquipSlot.MainHand)) return;
        ItemDef dagger = _player.GetEquippedItem(EquipSlot.MainHand)!;
        int level = _player.Level;
        int least = level >= 60 ? level * 2 : level > 50 ? level * 3 / 2 : level;
        if (!behind) { DamageMob(mob, least, "Backstab", melee: true); return; }
        if (level >= 60 && !mob.IsDuelist && mob.Level <= 46 && mob.Profile.BodyType == 1 && _rng.Next(3500) < _player.GetStat(StatId.Dexterity))
        {
            Message?.Invoke($"You assassinate {mob.Name}!");
            DamageMob(mob, 32000, "Backstab", melee: true);
            return;
        }
        int strength = (int)((_player.Scaled(dagger, dagger.WeaponDamage) + ExtraDamage(dagger, mob)) * (_player.GetSkill(SkillDatabase.Backstab) * .02f + 2f));
        DamageMob(mob, PlayerBlow(mob, SkillDatabase.Backstab, strength, least: least), "Backstab", melee: true);
    }

    /// <summary>Intimidation takes six seconds to sink in: then a kick, and fear if it hurt.</summary>
    private void TickDoubt(float dt)
    {
        if (_doubted == null || (_doubtTimer -= dt) > 0f) return;
        CombatMob mob = _doubted;
        _doubted = null;
        if (!mob.IsAlive || !_player.IsAlive || _player.IsHelpless || _player.IsInvulnerable) return;
        if (_rng.Next(1, 351) >= _player.GetSkill(SkillDatabase.Intimidation)) { Message?.Invoke($"{mob.Name} is not impressed."); return; }
        RollSkillUp(SkillDatabase.Intimidation, mob);
        if (!InMeleeRange(mob)) return;
        if (!BlowLands(mob, SkillDatabase.Intimidation, EquipSlot.MainHand, practices: false)) return;
        DamageMob(mob, PlayerBlow(mob, SkillDatabase.Intimidation, StrikeDamage("Intimidation", _player.GetSkill(SkillDatabase.Intimidation))), "Intimidation", melee: true);
        if (mob.IsAlive && ClassSpells.Get(FearSpell)?.Spell is { } fear) LandOnMob(fear, mob);
    }

    // ------------------------------------------------------------------------------------------------ once in a long while

    /// <summary>Ten points a level and one more. From level 41 each adds twenty more once Velious is open.</summary>
    internal static int HarmTouchDamage(int level) => 1 + level * 10 + (Content.Expansions.Has(Content.Expansions.Velious) ? Math.Clamp((level - 40) * 20, 0, 400) : 0);
    internal static int LayOnHandsHealing(int level) => 1 + level * 32;

    private void HarmTouch(AbilityDef ability, CombatMob mob)
    {
        Anger(mob);
        if (mob.Profile.Has(MobSpecial.MagicImmune) || mob.IsShielded) { Message?.Invoke($"{mob.Name} is immune to magic."); return; }
        int damage = HarmTouchDamage(_player.Level);
        damage += damage * TakeReadied(ability.Name) / 100;
        // Very little resists it.
        int strength = mob.Profile.Resists.Count == 0 ? 100
            : SpellStrength(ResistType.Magic, mob.Resist(ResistType.Magic), _player.Level, mob.Level, -200, canBePartial: true, targetIsPlayer: mob.IsDuelist);
        if (strength <= 0)
        {
            Message?.Invoke($"{mob.Name} resisted your {ability.Name}!");
            CombatText?.Invoke(mob, "Resist", 0);
            return;
        }
        DamageMob(mob, Math.Max(1, damage * strength / 100), ability.Name, jolts: true);
    }

    private void LayHands(AbilityDef ability)
    {
        VisualEffect?.Invoke(ability, null, false);
        foreach (CombatEngine friend in Friends(ability)) HealFriend(friend, ability, _player.Alternate.Rank(Aa.ImprovedLayOnHands) > 0 ? CompleteHealing : LayOnHandsHealing(_player.Level));
    }

    /// <summary>A quarter of all health, as often as the skill says. A beginner sometimes makes it worse.</summary>
    private void Mend()
    {
        int skill = _player.GetSkill(SkillDatabase.Mend), amount = Math.Max(1, _player.MaxHp / 4);
        RollSkillUp(SkillDatabase.Mend);
        if (Roll(skill))
        {
            bool great = Roll(Learned(AaEffect.MendTwice));
            ApplyHealing(great ? amount * 2 : amount, "Mend");
            Message?.Invoke(great ? "You magically mend your wounds and heal considerable damage." : "You mend your wounds and heal some damage.");
        }
        else if (skill <= 50 && _rng.Next(skill, 101) < 50 && _rng.Next(3) == 0)
        {
            int lost = Math.Min(amount, _player.Hp - 1);
            if (lost > 0) { Show(null, "Damage", -lost, "Mend"); _player.TakeDamage(lost); }
            Message?.Invoke("You have worsened your wounds!");
        }
        else Message?.Invoke("You have failed to mend your wounds.");
    }
}
