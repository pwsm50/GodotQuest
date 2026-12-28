using System;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// How a character keeps blows off: block, parry, riposte and dodge, tried in that order against attackers in front.
// Chances from the TAKP server. See docs/reference/melee.md.
public sealed partial class CombatEngine
{
    /// <summary>The words that float up instead of a number. The combat log has its own line for each.</summary>
    internal static bool IsAvoidance(string kind) => kind is "Block" or "Parry" or "Riposte" or "Dodge";

    /// <summary>Tries to turn a blow aside. A riposte strikes back at once.</summary>
    private bool PlayerAvoids(CombatMob mob)
    {
        if (_player.IsHelpless || IsBehindPlayer(mob)) return false;
        Discipline? style = ActiveDiscipline;

        // Each defense gets its try, and each try can teach something.
        bool Works(string skillId, int chance, bool always)
        {
            if (chance <= 0) return false;
            RollSkillUp(skillId, mob);
            return always || Roll(chance);
        }

        string? how = Works(SkillDatabase.Block, BlockChance, false) ? "Block"
            : Works(SkillDatabase.Parry, ParryChance, style?.AlwaysParries == true) ? "Parry"
            : !mob.IsEnraged && CanRiposte && Works(SkillDatabase.Riposte, RiposteChance, style?.AlwaysRipostes == true) ? "Riposte"
            : Works(SkillDatabase.Dodge, DodgeChance, style?.AlwaysDodges == true) ? "Dodge" : null;
        if (how == null) return false;
        CombatText?.Invoke(null, how, 0);
        Message?.Invoke($"You {how.ToLowerInvariant()} {mob.Name}'s attack!");
        if (how == "Riposte") Riposte(mob);
        return true;
    }

    private int BlockChance => AvoidChance(SkillDatabase.Block, 25);
    private int ParryChance => AvoidChance(SkillDatabase.Parry, 50);
    private int RiposteChance => AvoidChance(SkillDatabase.Riposte, 55);
    private int DodgeChance => AvoidChance(SkillDatabase.Dodge, 45);

    /// <summary>Percent. Zero for a class or level without the skill.</summary>
    private int AvoidChance(string skillId, int divisor)
        => _player.KnowsSkill(skillId) && SkillDatabase.IsUsable(_player, skillId) ? (_player.GetSkill(skillId) + 100) / divisor : 0;

    private void Riposte(CombatMob mob)
    {
        PlayerSwung?.Invoke(mob);
        PlayerMeleeSwing(mob);
        RiposteAgain(mob);
    }

    /// <summary>How likely a creature's blow is to find a character who does nothing about it.</summary>
    private float MobHitChance(CombatMob mob)
    {
        if (ActiveDiscipline is { NeverHit: true }) return 0f;
        float chance = Math.Clamp(0.58f + (mob.Level - _player.Level) * 0.03f, 0.2f, 0.92f) / (1f + Learned(AaEffect.Avoidance) / 100f);
        return ActiveDiscipline is { Evasion: not 0 } style ? Math.Min(1f, chance / (1f + style.Evasion / 100f)) : chance;
    }

    /// <summary>A torch or a drum in the main hand is no use for striking back. Bare hands are.</summary>
    private bool CanRiposte => !_player.IsInvulnerable && _player.GetEquippedItem(EquipSlot.MainHand) is null or { IsWeapon: true, WeaponDamage: > 0 };
}
