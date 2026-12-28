using System;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// The warriors' /shield: for a while they take part of the blows meant for somebody else. Rules from the TAKP server,
// see docs/reference/melee.md.
public sealed partial class CombatEngine
{
    internal const string ShieldTimer = "shielding";
    internal const string NoShieldDisciplines = "Neither of you may be using a discipline.";
    internal const int ShieldLevel = 30;
    private const float ShieldSeconds = 12f, ShieldAgain = 180f;
    private static readonly float ShieldBegins = 15f * MobClassDatabase.MetersPerUnit, ShieldEnds = 16f * MobClassDatabase.MetersPerUnit;

    private CombatEngine? _shields, _shieldedBy;
    private double _shieldUntil, _coverUntil;

    /// <summary>Whom this warrior protects now.</summary>
    internal CombatEngine? Shields => _shields;
    /// <summary>The warrior who protects this character.</summary>
    internal CombatEngine? ShieldedBy => _shieldedBy;

    /// <summary>Steps in front of a friend. The reason if it cannot be, or null.</summary>
    internal string? Shield(CombatEngine? friend)
    {
        if (_player.Class != ClassId.Warrior || _player.Level < ShieldLevel) return $"Only warriors from level {ShieldLevel} on can shield others.";
        if (!_player.IsAlive || _player.IsHelpless) return "You cannot act.";
        if (GetCooldownRemaining(ShieldTimer) is var wait and > 0f) return $"You can shield somebody again in {(int)wait / 60}:{(int)wait % 60:00}.";
        if (friend == null || friend == this || !friend._player.IsAlive) return "Target another player to shield them.";
        if (DistanceTo(friend) > ShieldBegins) return "Your target is too far away.";
        if (ActiveDiscipline != null || friend.ActiveDiscipline != null) return NoShieldDisciplines;
        if (_shields != null || friend._shields != null) return "One of you is already shielding somebody.";
        if (_shieldedBy != null || friend._shieldedBy != null) return "One of you is already being shielded.";
        _shields = friend;
        _shieldUntil = _clock + ShieldSeconds * (1 + _player.Alternate.Rank(Aa.LivingShield));
        BeginCooldown(ShieldTimer, ShieldAgain);
        Message?.Invoke($"{friend._player.Name} begins to use you as a living shield!");
        if (friend.Aid is { } far) far.Shield(this, begins: true);
        else friend.TakeCover(this);
        return null;
    }

    /// <summary>A warrior protects this character from now on. False when that cannot be.</summary>
    internal bool TakeCover(CombatEngine warrior)
    {
        if (!_player.IsAlive || ActiveDiscipline != null || _shields != null || _shieldedBy != null && _shieldedBy != warrior) return false;
        _shieldedBy = warrior;
        // With every rank of Living Shield, and a little for the way here.
        _coverUntil = _clock + ShieldSeconds * 4f + 2f;
        Message?.Invoke($"You begin to use {warrior._player.Name} as a living shield!");
        return true;
    }

    /// <summary>The warrior has stepped aside.</summary>
    internal void LoseCover(CombatEngine warrior)
    {
        if (_shieldedBy != warrior) return;
        _shieldedBy = null;
        Message?.Invoke($"{warrior._player.Name} ceases protecting you.");
    }

    /// <summary>The friend could not take cover after all, so the warrior may try somebody else.</summary>
    internal void ShieldRefused(CombatEngine friend)
    {
        if (_shields != friend) return;
        _shields = null;
        _cooldowns.Remove(ShieldTimer);
        Message?.Invoke($"{friend._player.Name} cannot be shielded now. They use a discipline, or are part of another shielding.");
    }

    private void EndShield()
    {
        if (_shields is not { } friend) return;
        _shields = null;
        Message?.Invoke($"You cease protecting {friend._player.Name}.");
        if (friend.Aid is { } far) far.Shield(this, begins: false);
        else friend.LoseCover(this);
    }

    private void TickShield()
    {
        if (_shields is { } friend && (!_player.IsAlive || _retired || !friend._player.IsAlive || friend._retired || _clock >= _shieldUntil || DistanceTo(friend) > ShieldEnds)) EndShield();
        // Their game says so itself, unless it is gone.
        if (_shieldedBy is { } warrior && (_clock >= _coverUntil || !warrior._player.IsAlive || warrior._retired || DistanceTo(warrior) > ShieldEnds * 2f)) LoseCover(warrior);
    }

    /// <summary>Half of a blow goes to the warrior in front, who takes half as much again, or less behind a good shield.</summary>
    private int ShareBlow(CombatMob mob, int damage)
    {
        if (_shieldedBy is not { } warrior || damage <= 0 || PetGuards(mob) != null || _player.IsInvulnerable || warrior._player.IsInvulnerable || !warrior._player.IsAlive) return damage;
        damage /= 2;
        if (damage <= 0) return damage;
        if (warrior.Aid is { } far) far.ShieldBlow(this, mob, damage);
        else warrior.TakeShieldBlow(mob, damage);
        return damage;
    }

    /// <summary>What reaches the warrior of a blow meant for a friend.</summary>
    internal void TakeShieldBlow(CombatMob mob, int share)
    {
        if (share <= 0 || !_player.IsAlive) return;
        int armor = _player.GetEquippedItem(EquipSlot.OffHand) is { Kind: ItemKind.Shield } shield ? Math.Min(50, _player.Scaled(shield, shield.Ac)) : 0;
        HurtPlayer(mob, share * (150 - armor) / 100, melee: true, magic: false);
    }
}
