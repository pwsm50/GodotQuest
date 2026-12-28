using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    /// <summary>Another player in a duel. Their own game owns their health and effects, and works out what blows do to them.</summary>
    internal bool IsDuelist { get; init; }
}

// Duels between two players. Each game rolls its own player's blows and spells against what it knows of the other,
// and sends the result to the other's game. Nobody dies: a duel ends when one would fall. docs/reference/online.md.
public sealed partial class CombatEngine
{
    /// <summary>Marks what a foe in a duel has put on the player. It goes when the duel ends and cannot kill.</summary>
    internal const string DuelSource = "Duel";
    // What a player cannot do to another one. A charmed player would have to be played by somebody else.
    private static readonly Dictionary<MobSpecial, int[]> DuelRules = new() { [MobSpecial.CharmImmune] = [], [MobSpecial.PacifyImmune] = [] };
    private static readonly ResistType[] Resistible = [ResistType.Magic, ResistType.Fire, ResistType.Cold, ResistType.Poison, ResistType.Disease];
    private bool _beaten;

    internal CombatMob? Foe { get; private set; }
    /// <summary>The player would have fallen.</summary>
    internal event Action? DuelLost;

    internal static CombatMob MakeFoe(int id, string actor, CharacterState person) => new()
    {
        Id = id, DefId = actor, Name = person.Name, Level = person.Level, Hp = person.MaxHp, MaxHp = person.MaxHp, Ac = MobMitigation(person.Level),
        // Only a riposte uses these, because the foe's own game rolls their blows.
        DamageMin = 1, DamageMax = 2 + person.Level, BodyRadius = 1f, IsAttackable = true, IsRemote = true, IsDuelist = true,
        Profile = new MobProfile { Name = person.Name, Level = person.Level, Class = person.Class, Specials = DuelRules },
    };

    internal void BeginDuel(CombatMob foe)
    {
        EndDuel();
        Foe = foe;
        _beaten = false;
        AddMob(foe);
    }

    internal void EndDuel()
    {
        if (Foe is not { } foe) return;
        Foe = null;
        // A blow or spell under way comes to nothing.
        foe.Hp = 0;
        RemoveMob(foe.Id);
        Cure(e => e.Source == DuelSource);
        if (_autoAttack && !HasEngagedEnemy()) StopAutoAttack();
    }

    /// <summary>What the foe's game has to know to roll against this player.</summary>
    internal (int Armor, int[] Resists) Defenses() => (_player.ArmorClass + _player.GetSkill(SkillDatabase.Defense) / 5, Resistible.Select(PlayerResist).ToArray());

    internal static void Learn(CombatMob foe, int hp, int maxHp, int armor, int[] resists)
    {
        foe.MaxHp = Math.Max(1, maxHp);
        foe.Hp = Math.Clamp(hp, 1, foe.MaxHp);
        foe.Ac = Math.Max(1, armor);
        foe.Profile = foe.Profile with { Resists = Resistible.Zip(resists).ToDictionary(r => r.First, r => r.Second) };
    }

    internal const int Resists = 5;

    internal void StruckByFoe(int amount, bool melee)
    {
        if (Foe is { } foe) DamagePlayerSide(foe, amount, melee, magic: !melee);
    }

    internal void EnchantedByFoe(ActiveEffect effect)
    {
        if (Foe is not { } foe || !_player.IsAlive || _player.IsInvulnerable) return;
        effect.Source = DuelSource;
        effect.IsCharm = false;
        if (!_player.AddEffect(effect)) return;
        Message?.Invoke($"{foe.Name}'s {effect.Name} takes hold of you.");
        if (_player.IsHelpless) { StopAutoAttack(); InterruptCast("Your spell is interrupted."); }
    }

    internal void DispelledByFoe(string id)
    {
        if (Foe == null || _player.ActiveEffects.FirstOrDefault(e => e.Id == id && e.Id != Experience.ExhaustionEffect && !e.IsWorn && !e.IsPermanent) is not { } effect) return;
        _player.RemoveEffect(id);
        Message?.Invoke($"{effect.Name} fades.");
    }

    /// <summary>What is left of a blow that would kill the player in a duel.</summary>
    private int Spare(CombatMob mob, int damage)
    {
        if (!mob.IsDuelist || damage < _player.Hp) return damage;
        LoseDuel();
        return _player.Hp - 1;
    }

    private void LoseDuel()
    {
        if (_beaten) return;
        _beaten = true;
        DuelLost?.Invoke();
    }
}
