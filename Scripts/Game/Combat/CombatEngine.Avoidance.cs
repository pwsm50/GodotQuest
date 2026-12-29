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
        int evasion = Evasion(_player.GetSkill(SkillDatabase.Defense), _player.GetStat(StatId.Agility), _player.Level);
        evasion = evasion * (100 + Learned(AaEffect.Avoidance)) / 100;
        return HitChance(Aim(mob), evasion * (100 + (ActiveDiscipline?.Evasion ?? 0)) / 100) * Blinded(mob);
    }

    /// <summary>The same against a pet, which evades as any creature of its level.</summary>
    private static float MobHitChance(CombatMob mob, PetState pet) => HitChance(Aim(mob), Math.Min(pet.Level <= 50 ? 400 : 460, pet.Level * 9 + 5)) * Blinded(mob);

    /// <summary>How well a creature aims. Those of the Planes of Power are better at it.</summary>
    internal static int Aim(CombatMob mob)
    {
        int level = mob.Level;
        int skill = mob.OfLatePlanes ? level > 50 ? 250 + level : Math.Min(level * 6, 275) : level > 50 ? 250 : Math.Min(level * 5, 210);
        // Offense and the weapon, which creatures master equally.
        return 7 + skill * 2 + (level < 3 ? 2 : 0);
    }

    /// <summary>How well a character keeps out of the way. Agility above 200 adds nothing.</summary>
    internal static int Evasion(int defense, int agility, int level)
    {
        int ease = level < 7 ? 35 : level < 20 ? 55 : level < 40 ? 70 : 80;
        int nimble = agility < 40 ? 25 * (agility - 40) / 40
            : agility < 60 ? 0
            : agility < 75 ? 2 * (28 - (200 - agility) / 5) / 3
            : 2 * (ease - (200 - Math.Min(200, agility)) / 5) / 3;
        return Math.Max(1, Math.Max(0, defense) * 400 / 225 + nimble);
    }

    internal static float HitChance(int aim, int evasion)
    {
        float reach = (aim + 10) * 1.21f, dodge = evasion + 10;
        return reach > dodge ? 1f - dodge / (reach * 2f) : reach / (dodge * 2f);
    }

    /// <summary>A torch or a drum in the main hand is no use for striking back. Bare hands are.</summary>
    private bool CanRiposte => !_player.IsInvulnerable && _player.GetEquippedItem(EquipSlot.MainHand) is null or { IsWeapon: true, WeaponDamage: > 0 };
}
