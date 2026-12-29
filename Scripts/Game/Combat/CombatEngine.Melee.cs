using System;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// How hard a blow lands on a creature: the attacker's offense against the creature's mitigation, as classic
// EverQuest rolled it. The numbers come from the EQMacEmu (TAKP) server source, which took them from logged
// fights and the client, so they are later than March 2000. See docs/reference/combat-movement.md.
public sealed partial class CombatEngine
{
    /// <summary>How well a creature of this level takes blows. At level 50 it is 190.</summary>
    public static int MobMitigation(int level)
    {
        level = Math.Max(1, level);
        return level < 3 ? level * 3 + 2 : level < 15 ? level * 3 : Math.Min(200, level * 41 / 10 - 15);
    }

    /// <summary>1 to 20. Equal offense and mitigation give about 10, which is a weapon's plain damage.</summary>
    private int RollBlow(int offense, int mitigation)
    {
        int average = (offense + mitigation + 10) / 2;
        int index = _rng.Next(offense + 5) - _rng.Next(mitigation + 5) + average / 2;
        return Math.Clamp(index * 20 / average, 0, 19) + 1;
    }

    /// <summary>Strength is behind every blow by hand. What flies goes by dexterity.</summary>
    private int PlayerOffense(string skillId)
    {
        bool flies = skillId is SkillDatabase.Archery or SkillDatabase.Throwing;
        int stat = Math.Min(255, _player.GetStat(flies ? StatId.Dexterity : StatId.Strength));
        int offense = _player.GetSkill(skillId) + _player.AttackBonus + Math.Max(0, stat * 2 - 150) / 3;
        if (skillId == SkillDatabase.Archery && _player is { Class: ClassId.Ranger, Level: > 54 }) offense += _player.Level * 4 - 216;
        return Math.Max(1, offense);
    }

    /// <summary>One landed blow: a tenth of the weapon's damage up to twice as much, often a little more, and sometimes a critical hit.</summary>
    /// <param name="bonus">Damage on top that luck does not multiply.</param>
    /// <param name="least">What even the weakest blow does.</param>
    private int PlayerBlow(CombatMob mob, string skillId, int weaponDamage, int bonus = 0, int least = 1)
    {
        int offense = PlayerOffense(skillId);
        int damage = Math.Max(1, (RollBlow(offense, mob.Mitigation) * weaponDamage + 5) / 10);
        var (chance, most, minus) = ExtraBlow();
        if (_rng.Next(100) < chance) damage = damage * Math.Min(most, 100 + _rng.Next(Math.Max(10, (offense - minus) / 2) + 1)) / 100;
        if (_player.Level >= 55 && SkillDatabase.IsFighter(_player.Class) && skillId != SkillDatabase.Archery) damage++;
        damage = Critical(mob, skillId, Math.Max(least, damage)) + bonus;
        if (ActiveDiscipline is not { } style) return damage;
        damage += damage * style.Dealt / 100;
        return Math.Max(1, Math.Max(damage, style.LeastTimesBase * weaponDamage));
    }

    /// <summary>How often a blow lands harder than the weapon alone, how hard at most, and how much offense it takes. Practice shows from level 51.</summary>
    private (int Chance, int Most, int Minus) ExtraBlow()
    {
        int level = _player.Level;
        bool monk = _player.Class == ClassId.Monk;
        return monk && level >= 65 ? (83, 300, 50) : level >= (monk ? 63 : 65) ? (81, 295, 55) : level >= (monk ? 60 : 63) ? (79, 290, 60)
            : level >= (monk ? 56 : 60) ? (77, 285, 65) : level >= 56 ? (72, 265, 70) : monk || level >= 51 ? (65, 245, 80) : (51, 210, 105);
    }

    /// <summary>Percent. Warriors land critical hits from level 12, rangers with a bow from 17, and rogues with thrown weapons.</summary>
    private float CritChance(CombatMob mob, string skillId)
    {
        Discipline? style = ActiveDiscipline;
        if (style?.NeverCrits == true) return 0f;
        if (style?.AlwaysCrits == true) return 100f;
        int dexterity = _player.GetStat(StatId.Dexterity), level = _player.Level;
        float sure = Math.Min(255, dexterity), beyond = Math.Max(0, dexterity - 255) / 400f, chance = 0f;
        if (_player.Class == ClassId.Warrior && level >= 12) chance = .5f + sure / 90f + beyond;
        else if (_player.Class == ClassId.Ranger && level >= 17 && skillId == SkillDatabase.Archery) chance = 1.35f + sure / 34f + beyond * 2f;
        else if (ThrowsDeadly(skillId)) chance = 25f;
        if (!ThrowsDeadly(skillId)) chance = WithFury(chance);
        return style?.SlaysUndead == true && mob.IsUndead ? Math.Max(2f, chance) : chance;
    }

    private bool ThrowsDeadly(string skillId) => _player.Class == ClassId.Rogue && skillId == SkillDatabase.Throwing && _player.GetSkill(skillId) >= 65;

    private int Critical(CombatMob mob, string skillId, int damage)
    {
        bool holy = ActiveDiscipline?.SlaysUndead == true && mob.IsUndead;
        if (holy && Roll(17))
        {
            damage = (damage + 6) * 140 / 100;
            Message?.Invoke($"Your holy blade cleanses {mob.Name}! ({damage})");
            return damage;
        }
        if (Slays(mob, ref damage)) return damage;
        if (_rng.NextSingle() * 100f >= CritChance(mob, skillId)) return damage;
        bool cripples = _berserk || holy && Roll(20);
        damage = (damage * (cripples ? 29 : 17) + 5) / 10 + (cripples ? 10 : 8);
        bool deadly = ThrowsDeadly(skillId) && Roll(80) && IsBehind(mob);
        if (deadly) damage *= 2;
        Message?.Invoke(deadly ? $"You score a deadly strike! ({damage})" : cripples ? $"You land a crippling blow! ({damage})" : $"You score a critical hit! ({damage})");
        return damage;
    }

    private bool _berserk;

    /// <summary>A badly hurt warrior fights in a frenzy until enough of the wounds are healed.</summary>
    private void WatchFrenzy()
    {
        if (_player.Class != ClassId.Warrior || _player.Level < 12) { _berserk = false; return; }
        bool now = _player.IsAlive && _player.Hp * 100 < _player.MaxHp * (_berserk ? 45 : 35);
        if (now == _berserk) return;
        _berserk = now;
        if (_player.IsAlive) Message?.Invoke(now ? "You go into a berserker frenzy!" : "You are no longer berserk.");
    }

    /// <summary>How likely a swing is to find a creature that does nothing about it.</summary>
    private float PlayerHitChance(CombatMob mob, string skillId)
    {
        int cap = SkillDatabase.GetCap(_player, skillId);
        float skillFactor = cap > 0 ? Math.Clamp((float)_player.GetSkill(skillId) / cap, 0f, 1.2f) : 0.5f;
        // Half of it is the weapon, the other half offense with any weapon.
        if (cap > 0 && SkillDatabase.GetCap(_player, SkillDatabase.Offense) is > 0 and int most)
            skillFactor = (skillFactor + Math.Clamp((float)_player.GetSkill(SkillDatabase.Offense) / most, 0f, 1.2f)) / 2f;
        float chance = Math.Clamp(0.52f + (skillFactor - 0.5f) * 0.34f + (_player.GetStat(StatId.Dexterity) - 75) * 0.0025f - (mob.Level - _player.Level) * 0.035f, 0.2f, 0.95f);
        if (ActiveDiscipline is not { } style) return chance;
        return style.AlwaysHits ? 1f : Math.Min(1f, chance * (1f + (style.Aim + (skillId == SkillDatabase.Archery ? style.ArcheryAim : 0)) / 100f));
    }

    /// <summary>Whether a blow gets through: aimed well, not turned aside, and with something that can hurt the creature.</summary>
    private bool BlowLands(CombatMob mob, string skillId, EquipSlot with, bool ranged = false, bool practices = true, string? name = null)
    {
        bool hit = _rng.NextDouble() <= PlayerHitChance(mob, skillId), told = false;
        if (hit && MobAvoids(mob, IsBehind(mob), ranged) is { } avoided && !Roll(Learned(AaEffect.StrikeThrough)))
        {
            hit = false;
            told = true;
            Message?.Invoke($"{mob.Name} {avoided} your attack!");
            if (avoided == "ripostes") MobAttacksPlayer(mob);
            if (!_player.IsAlive) return false;
        }
        if (!hit) { Show(mob, "Miss", 0, told ? "" : name ?? skillId); return false; }
        if (practices)
        {
            RollSkillUp(skillId, mob);
            RollSkillUp(SkillDatabase.Offense, mob);
        }
        if (!IsImmuneToMelee(mob, with)) return true;
        Anger(mob);
        Message?.Invoke($"Your {(with is EquipSlot.MainHand or EquipSlot.OffHand or EquipSlot.Range ? "weapon" : "blow")} has no effect on {mob.Name}.");
        return false;
    }

    /// <summary>What fighters add to every main hand blow from level 28. Heavy two-handed weapons add more.</summary>
    private int DamageBonus(ItemDef? weapon)
    {
        int level = _player.Level;
        if (level < 28 || !SkillDatabase.IsFighter(_player.Class)) return 0;
        int bonus = 1 + (level - 28) / 3;
        if (weapon is not { IsTwoHanded: true }) return bonus;
        int delay = weapon.WeaponDelay;
        if (delay <= 27) return bonus + 1;
        if (level > 29) bonus += (level - 30) / 5 + 1;
        if (delay >= 40) bonus += (delay - 40) / 3 + 1 + (delay >= 45 ? 2 : delay >= 43 ? 1 : 0);
        return bonus;
    }

    // Beastlords: GetHandToHandDamage and GetHandToHandDelay of the EQMacEmu server.
    private int FistDamage => _player.Class switch { ClassId.Monk => 4 + _player.Level / 5, ClassId.Beastlord => _player.Level >= 50 ? 13 : 4 + _player.Level / 6, _ => 2 };

    private float FistDelaySeconds
        => _player.Class == ClassId.Monk && _player.Level > 27 ? 3.5f - .1f * ((_player.Level - 24) / 4)
            : _player.Class == ClassId.Beastlord && _player.Level > 28 ? (_player.Level > 63 ? 2.7f : 3.4f - .1f * ((_player.Level - 29) / 5)) : 3.5f;

    /// <summary>A second blow with the same swing: (skill + level) / 500. The off hand gets one only from skill 150.</summary>
    private void TryDoubleAttack(CombatMob mob, EquipSlot hand)
    {
        if (!mob.IsAlive || !_player.IsAlive || !CanDoubleAttack) return;
        if (hand == EquipSlot.MainHand && SkillDatabase.IsUsable(_player, SkillDatabase.DoubleAttack)) RollSkillUp(SkillDatabase.DoubleAttack, mob);
        bool always = ActiveDiscipline?.AlwaysDoubles == true;
        if (hand == EquipSlot.OffHand && !always && Learned(AaEffect.DoubleAttack) == 0 && _player.GetSkill(SkillDatabase.DoubleAttack) < 150) return;
        if (!always && _rng.Next(500) >= DoubleAttackChance) return;
        PlayerMeleeSwing(mob, hand);
        if (hand == EquipSlot.MainHand) TryMoreAttacks(mob);
    }

    /// <summary>Bards and beastlords have no such skill, but can learn it as an alternate ability.</summary>
    private bool CanDoubleAttack => SkillDatabase.IsUsable(_player, SkillDatabase.DoubleAttack) || Learned(AaEffect.DoubleAttack) > 0;

    /// <summary>Out of 500.</summary>
    private int DoubleAttackChance
        => ((_player.KnowsSkill(SkillDatabase.DoubleAttack) ? _player.GetSkill(SkillDatabase.DoubleAttack) + _player.Level : 0) + Learned(AaEffect.DoubleAttack) * 5) * (100 + Learned(AaEffect.DoubleAttackSkill)) / 100;
    /// <summary>Out of 400.</summary>
    private int DualWieldChance => ActiveDiscipline?.AlwaysDualWields == true ? 400 : _player.GetSkill(SkillDatabase.DualWield) + _player.Level + Learned(AaEffect.DualWield);

    /// <summary>A blow from a guard or a pet, between its lowest and highest damage.</summary>
    private int CreatureBlow(int level, int min, int max, CombatMob mob, int strength = 0, int attack = 0)
    {
        min = Math.Max(1, min);
        max = Math.Max(min, max);
        // Creatures of 46 to 50 fight no better than those of 45.
        int skilled = level is > 45 and < 51 ? 45 : Math.Max(1, level);
        int offense = skilled < 6 ? skilled * 5
            : Math.Min(320, skilled * 55 / 10 - 4) + (skilled < 30 ? skilled / 2 + 1 : skilled * 2 - 40);
        offense += strength * 2 / 3 + attack;
        return min + (int)MathF.Round((max - min) * (RollBlow(offense, mob.Mitigation) - 1) / 19f);
    }
}
