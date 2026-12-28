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

    private int PlayerOffense(string skillId)
        => Math.Max(1, _player.GetSkill(skillId) + _player.AttackBonus + Math.Max(0, Math.Min(255, _player.GetStat(StatId.Strength)) * 2 - 150) / 3);

    /// <summary>One landed weapon blow: a tenth of the weapon's damage up to twice as much, sometimes a little more.</summary>
    private int PlayerBlow(CombatMob mob, string skillId, int weaponDamage)
    {
        int offense = PlayerOffense(skillId);
        int damage = Math.Max(1, (RollBlow(offense, mob.Mitigation) * weaponDamage + 5) / 10);
        bool monk = _player.Class == ClassId.Monk;
        if (_rng.Next(100) >= (monk ? 65 : 51)) return damage;
        int extra = _rng.Next(Math.Max(10, (offense - (monk ? 80 : 105)) / 2) + 1);
        return damage * Math.Min(monk ? 245 : 210, 100 + extra) / 100;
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
        if (!mob.IsAlive || !_player.IsAlive || !SkillDatabase.IsUsable(_player, SkillDatabase.DoubleAttack)) return;
        if (hand == EquipSlot.MainHand) RollSkillUp(SkillDatabase.DoubleAttack);
        int skill = _player.GetSkill(SkillDatabase.DoubleAttack);
        if (hand == EquipSlot.OffHand && skill < 150) return;
        if (_rng.Next(500) < skill + _player.Level) PlayerMeleeSwing(mob, hand);
    }

    /// <summary>A blow from a guard or a pet, between its lowest and highest damage.</summary>
    private int CreatureBlow(int level, int min, int max, CombatMob mob, int strength = 0)
    {
        min = Math.Max(1, min);
        max = Math.Max(min, max);
        // Creatures of 46 to 50 fight no better than those of 45.
        int skilled = level is > 45 and < 51 ? 45 : Math.Max(1, level);
        int offense = skilled < 6 ? skilled * 5
            : Math.Min(320, skilled * 55 / 10 - 4) + (skilled < 30 ? skilled / 2 + 1 : skilled * 2 - 40);
        offense += strength * 2 / 3;
        return min + (int)MathF.Round((max - min) * (RollBlow(offense, mob.Mitigation) - 1) / 19f);
    }
}
