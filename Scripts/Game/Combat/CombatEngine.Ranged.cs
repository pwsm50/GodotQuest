using System;
using System.Collections.Generic;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// Bows and thrown weapons. One press is one shot, as in EverQuest. Rules from the TAKP server, see docs/reference/melee.md.
public sealed partial class CombatEngine
{
    internal const string RangedAttackId = "ranged_attack";
    private const string RangedTimer = "timer:ranged";
    /// <summary>Nobody can draw a bow with the enemy this close: 25 of EverQuest's units.</summary>
    internal const float NearestShotMeters = 25f * MobClassDatabase.MetersPerUnit;
    private const float SizeAllowance = 16f;
    internal const float ArrowMetersPerSecond = 40f;

    private sealed record Shot(CombatMob Mob, string SkillId, int Strength) { public float Wait; }
    private readonly List<Shot> _shots = new();

    /// <summary>Something is on its way: at whom, what flies, and for how many seconds.</summary>
    public event Action<CombatMob, ItemDef, float>? PlayerShot;

    /// <summary>The weapon in the ranged slot and what flies: an arrow, or the weapon itself.</summary>
    private (ItemDef Weapon, ItemDef Missile, EquipSlot From)? Missile()
    {
        if (_player.GetEquippedItem(EquipSlot.Range) is not { WeaponDamage: > 0 } weapon) return null;
        if (weapon.WeaponSkill == SkillDatabase.Throwing) return (weapon, weapon, EquipSlot.Range);
        return weapon.WeaponSkill == SkillDatabase.Archery && _player.GetEquippedItem(EquipSlot.Ammo) is { IsArrow: true } arrow ? (weapon, arrow, EquipSlot.Ammo) : null;
    }

    /// <summary>How far the worn bow with its arrows, or the thrown weapon, carries to this creature.</summary>
    internal float ShotRange(CombatMob mob)
        => Missile() is not { } shot ? 0f
            : (shot.Weapon.Range + (shot.From == EquipSlot.Ammo ? shot.Missile.Range : 0) + SizeAllowance) * MobClassDatabase.MetersPerUnit + mob.BodyRadius;

    /// <summary>Whether the character has something to shoot or throw and knows how.</summary>
    internal bool CanShoot => Missile() is { } shot && SkillDatabase.IsUsable(_player, shot.Weapon.WeaponSkill);

    private string? WhyNoShot(CombatMob? mob)
    {
        if (Missile() is not { } shot)
            return _player.GetEquippedItem(EquipSlot.Range) is { WeaponSkill: SkillDatabase.Archery } ? "You have no arrows in your ammo slot." : "You need a bow and arrows, or a throwing weapon, in your ranged slot.";
        if (!SkillDatabase.IsUsable(_player, shot.Weapon.WeaponSkill)) return $"You do not know how to use {shot.Weapon.Name}.";
        if (_casting != null) return "You cannot shoot while casting.";
        if (PlayerSitting) return MustStand;
        if (mob is not { IsAlive: true }) return null;
        if (!mob.IsAttackable) return $"You cannot attack {mob.Name}.";
        float away = DistanceToPlayer(mob);
        if (away > ShotRange(mob)) return "Your target is too far away.";
        if (away < NearestShotMeters) return "Your target is too close to use a ranged weapon!";
        return !IsFacing(mob) || CanSeePlayer?.Invoke(mob) == false ? FacingMessage : null;
    }

    private void Shoot(CombatMob mob)
    {
        if (Missile() is not { } shot) return;
        int strength = _player.Scaled(shot.Weapon, shot.Weapon.WeaponDamage) + ExtraDamage(shot.Weapon, mob);
        if (shot.From == EquipSlot.Ammo) strength += _player.Scaled(shot.Missile, shot.Missile.WeaponDamage) + ExtraDamage(shot.Missile, mob);
        SpendMissile(shot.Missile, shot.From);
        float flight = DistanceToPlayer(mob) / ArrowMetersPerSecond;
        _shots.Add(new Shot(mob, shot.Weapon.WeaponSkill, strength) { Wait = flight });
        PlayerShot?.Invoke(mob, shot.Missile, flight);
    }

    /// <summary>The last one in the slot is replaced from the bags as long as there are more.</summary>
    private void SpendMissile(ItemDef missile, EquipSlot slot)
    {
        if (_player.EquippedCount(slot) <= 1 && _player.Inventory.Take(missile.Id)) { ItemSpent?.Invoke(); return; }
        if (missile.StackLimit > 1) _player.SpendEquipped(slot);
        else _player.Unequip(slot);
        ItemSpent?.Invoke();
        if (_player.GetEquippedItem(slot) == null) Message?.Invoke($"You have used up your last {missile.Name}.");
    }

    private void TickShots(float dt)
    {
        for (int i = _shots.Count - 1; i >= 0; i--)
        {
            Shot shot = _shots[i];
            if ((shot.Wait -= dt) > 0f) continue;
            _shots.RemoveAt(i);
            if (shot.Mob.IsAlive && _player.IsAlive) LandShot(shot);
        }
    }

    private void LandShot(Shot shot)
    {
        Anger(shot.Mob);
        bool lands = BlowLands(shot.Mob, shot.SkillId, EquipSlot.Range, ranged: true);
        PlayerStruck?.Invoke(shot.Mob, shot.SkillId, lands);
        if (lands && !ShootsHead(shot.Mob, shot.SkillId)) DamageMob(shot.Mob, ShotDamage(shot.Mob, shot.SkillId, shot.Strength), shot.SkillId, melee: true);
        TryWeaponProc(shot.Mob, EquipSlot.Range);
    }

    /// <summary>What flies hurts half as much as the same damage in the hand.</summary>
    private int ShotDamage(CombatMob mob, string skillId, int strength)
    {
        // Hawk Eye and the like, and the disciplines of the rangers.
        if (skillId == SkillDatabase.Archery) strength += strength * (_player.ArcheryPct + Learned(AaEffect.Archery) + (ActiveDiscipline?.ArcheryDamage ?? 0)) / 100;
        return PlayerBlow(mob, skillId, Math.Max(1, strength / 2));
    }
}
