using System;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// What alternate advancement adds to blows, strikes and the great abilities. The chances come from the TAKP server.
// See docs/reference/alternate-advancement.md.
public sealed partial class CombatEngine
{
    /// <summary>Out of 1000, for warriors and monks from level 60, after a double attack.</summary>
    private const int TripleAttackChance = 135;
    /// <summary>Creatures above this level survive an arrow to the head, as they survive an assassination.</summary>
    private const int DeadlyUpTo = 46;
    private const int DeadlyDamage = 32000, CompleteHealing = 7500, LessWaitPerRank = 720;
    private const int ImprovedHarmTouch = 2774, LeechTouch = 2766, SpellCastingFury = 92;
    private static readonly string[] MonkStrikes = ["Flying Kick", "Eagle Strike", "Tiger Claw", "Round Kick"];

    private int Learned(AaEffect effect) => _player.Alternate.Value(effect);

    /// <summary>More blows after a double attack with the main hand.</summary>
    private void TryMoreAttacks(CombatMob mob)
    {
        bool Again(int percent)
        {
            if (!mob.IsAlive || !_player.IsAlive || !Roll(percent)) return false;
            PlayerMeleeSwing(mob);
            return true;
        }
        if (_player.Class is ClassId.Warrior or ClassId.Monk && _player.Level >= 60 && mob.IsAlive && _player.IsAlive && _rng.Next(1000) < TripleAttackChance)
        {
            PlayerMeleeSwing(mob);
            if (Again(Learned(AaEffect.Flurry)))
            {
                Message?.Invoke("You unleash a flurry of attacks.");
                Again(10);
            }
        }
        if (_player.GetEquippedItem(EquipSlot.MainHand) is { IsTwoHanded: true }) Again(Learned(AaEffect.ExtraTwoHandAttack));
    }

    /// <summary>A second riposte, and a monk's kick, after the first.</summary>
    private void RiposteAgain(CombatMob mob)
    {
        if (mob.IsAlive && _player.IsAlive && Roll(Learned(AaEffect.DoubleRiposte))) PlayerMeleeSwing(mob);
        if (mob.IsAlive && _player.IsAlive && Roll(Learned(AaEffect.ReturnKick))) Strike(mob, "Flying Kick", SkillDatabase.FlyingKick, again: true);
    }

    /// <summary>Technique of Master Wu: another strike of the monks, or two.</summary>
    private void StrikeAgain(CombatMob mob)
    {
        int chance = Learned(AaEffect.SpecialTwice);
        if (!Roll(chance)) return;
        for (int more = Roll(chance / 4) ? 2 : 1; more > 0 && mob.IsAlive && _player.IsAlive; more--)
        {
            string name = MonkStrikes[_rng.Next(MonkStrikes.Length)];
            Strike(mob, name, name, again: true);
        }
    }

    /// <summary>Ends a creature that runs for its life. True when it did.</summary>
    private bool Finishes(CombatMob mob)
    {
        if (!mob.Fleeing || mob.IsDuelist || mob.Hp * 10 >= mob.MaxHp || mob.Level > _player.Alternate.Most(AaEffect.FinishingBlowLevel)
            || _rng.Next(1000) >= _player.Alternate.Most(AaEffect.FinishingBlow) / 10) return false;
        Message?.Invoke($"You score a finishing blow on {mob.Name}!");
        DamageMob(mob, DeadlyDamage, "Finishing Blow", melee: true);
        return true;
    }

    /// <summary>A ranger's arrow to the head of a humanoid.</summary>
    private bool ShootsHead(CombatMob mob, string skillId)
    {
        if (skillId != SkillDatabase.Archery || Learned(AaEffect.HeadShotLevel) == 0 || mob.IsDuelist || mob.Level > DeadlyUpTo || mob.Profile.BodyType != 1
            || _rng.Next(3500) >= _player.GetStat(StatId.Dexterity)) return false;
        Message?.Invoke($"You shoot {mob.Name} in the head!");
        DamageMob(mob, DeadlyDamage, skillId, melee: true);
        return true;
    }

    /// <summary>Slay Undead: now and then a paladin's blow is many times as strong.</summary>
    private bool Slays(CombatMob mob, ref int damage)
    {
        if (!mob.IsUndead || _rng.Next(10000) >= _player.Alternate.Most(AaEffect.SlayUndead)) return false;
        int times = 0;
        foreach (var (_, _, extra) in _player.Alternate.Worth(AaEffect.SlayUndead)) times = Math.Max(times, extra);
        damage = (damage + 6) * times / 100;
        Message?.Invoke($"Your holy blade cleanses {mob.Name}! ({damage})");
        return true;
    }

    /// <summary>Combat Fury. Who has no critical hits by nature learns them with it.</summary>
    private float WithFury(float chance)
    {
        int more = Learned(AaEffect.CriticalHit);
        if (more == 0) return chance;
        int dexterity = _player.GetStat(StatId.Dexterity);
        if (chance <= 0f && _player.Class != ClassId.Warrior) chance = .275f + Math.Min(255, dexterity) / 150f + Math.Max(0, dexterity - 255) / 400f;
        return chance * (1f + more / 100f);
    }

    /// <summary>Harm Touch and Lay on Hands come back sooner.</summary>
    private float SoonerBy(AbilityDef ability)
        => ability.HasFlag(TouchFlag) ? LessWaitPerRank * _player.Alternate.Rank(Aa.TouchOfTheWicked)
            : ability.HasFlag(HealingFlag) && ability.Name != "Mend" ? LessWaitPerRank * _player.Alternate.Rank(Aa.FerventBlessing) : 0f;

    /// <summary>The two touches that are alternate abilities themselves, and what later abilities add to them.</summary>
    private int StrongerTouch(int damage, MobSpell? spell)
    {
        if (spell?.Id == LeechTouch) return damage + 200 * _player.Alternate.Rank(Aa.ConsumptionOfTheSoul);
        if (spell?.Id != ImprovedHarmTouch || _player.Alternate.Rank(Aa.UnholyTouch) is not (> 0 and int rank)) return damage;
        damage += 450 * rank;
        int fury = _player.Alternate.Rank(SpellCastingFury);
        if (fury == 0) return damage;
        damage += damage * (fury switch { 1 => 33, 2 => 66, _ => 100 }) / 100;
        Message?.Invoke($"You deliver a critical blast! ({damage})");
        return damage;
    }
}
