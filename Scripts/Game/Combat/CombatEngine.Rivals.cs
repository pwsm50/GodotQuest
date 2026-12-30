using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    /// <summary>Another player who may be attacked without a duel. Unlike in a duel, whoever falls dies.</summary>
    internal bool IsRival { get; init; }
    internal bool IsRivalPet { get; init; }
    /// <summary>On the engine's clock: until then the two count as fighting. Meeting somebody is no fight yet.</summary>
    internal double EngagedUntil { get; set; }
    /// <summary>Until then the player's pet minds that they have struck its side.</summary>
    internal double ProvokedUntil { get; set; }
}

// Player killing. A rival works like the foe of a duel, but there can be several, and nobody is spared. docs/reference/player-killing.md.
public sealed partial class CombatEngine
{
    /// <summary>Marks what a rival has put on the player, with the rival's id behind it.</summary>
    internal const string RivalSource = "Rival:";
    private const double RivalSeconds = 20;

    internal void EngageRival(CombatMob rival) => rival.EngagedUntil = _clock + RivalSeconds;
    internal bool IsEngaged(CombatMob rival) => rival.IsAlive && rival.EngagedUntil > _clock;
    private bool HasEngagedRival() => _mobs.Any(m => m.IsRival && IsEngaged(m));

    private void Provoke(CombatMob rival)
    {
        EngageRival(rival);
        rival.ProvokedUntil = _clock + RivalSeconds;
        // It was called off, but this is a new blow.
        if (_pet is { } pet) pet.Calmed = false;
    }

    /// <summary>The nearest rival who has struck the player or the pet.</summary>
    private CombatMob? Provoker(PetState pet) => _mobs.Where(m => m.IsRival && m.IsAlive && m.ProvokedUntil > _clock && Math.Min(DistanceToPlayer(m), PetReach(pet, m)) <= DefendMeters).MinBy(m => PetReach(pet, m));

    /// <summary>Its health is in percent, because only its owner's game knows more.</summary>
    internal static CombatMob MakeRivalPet(int id, string actor, string name, int level) => new()
    {
        Id = id, DefId = actor, Name = name, Level = level, Hp = 100, MaxHp = 100, Ac = MobMitigation(level),
        DamageMin = 1, DamageMax = 2 + level, BodyRadius = 1f, IsAttackable = true, IsRemote = true, IsDuelist = true, IsRival = true, IsRivalPet = true,
        Profile = new MobProfile { Name = name, Level = level, Specials = DuelRules },
    };

    internal void PetStruckBy(CombatMob foe, int amount, bool melee, bool jolts, string? with = null)
    {
        if (_pet is not { IsAlive: true, Creature: null } pet) return;
        Provoke(foe);
        HurtPet(pet, foe, amount, melee, with);
        if (jolts && pet.IsAlive) TearPetRoots(pet, foe.Level);
    }

    internal void PetEnchantedBy(CombatMob foe, ActiveEffect effect)
    {
        if (_pet is not { IsAlive: true, Creature: null } pet) return;
        Provoke(foe);
        effect.IsCharm = false;
        effect.Source = RivalSource + foe.DefId;
        PlaceOnPet(pet, effect);
    }

    internal void PetDispelledBy(CombatMob foe, string id)
    {
        if (_pet is not { IsAlive: true, Creature: null } pet) return;
        Provoke(foe);
        pet.Effects.RemoveAll(e => e.Id == id);
    }

    internal void RemoveRival(CombatMob rival)
    {
        // A blow or spell under way comes to nothing.
        rival.Hp = 0;
        RemoveMob(rival.Id);
        if (_autoAttack && !HasEngagedEnemy()) StopAutoAttack();
    }

    /// <summary>Spells and what they leave behind do two thirds to other players.</summary>
    private static int AgainstPlayers(int amount) => amount * 2 / 3;

    internal void StruckBy(CombatMob foe, int amount, bool melee, bool jolts, string? with = null)
    {
        if (foe.IsRival)
        {
            Provoke(foe);
            if (!melee && amount > 1) amount = AgainstPlayers(amount);
        }
        DamagePlayerSide(foe, melee ? ShareBlow(foe, amount) : amount, melee, magic: !melee, with: with);
        if (jolts) TearOwnRoots(foe.Level);
    }

    internal void EnchantedBy(CombatMob foe, ActiveEffect effect)
    {
        if (!_player.IsAlive || _player.IsInvulnerable) return;
        if (foe.IsRival)
        {
            Provoke(foe);
            if (effect.HpPerTick < -1) effect.HpPerTick = AgainstPlayers(effect.HpPerTick);
        }
        effect.Source = foe.IsRival ? RivalSource + foe.DefId : DuelSource;
        effect.IsCharm = false;
        if (!_player.AddEffect(effect)) return;
        Message?.Invoke($"{foe.Name}'s {effect.Name} takes hold of you.");
        if (_player.IsHelpless) { if (_player.IsHeld) StopAutoAttack(); InterruptCast("Your spell is interrupted."); }
    }

    internal void DispelledBy(CombatMob foe, string id)
    {
        if (foe.IsRival) Provoke(foe);
        if (_player.ActiveEffects.FirstOrDefault(e => e.Id == id && e.Id != Experience.ExhaustionEffect && !e.IsWorn && !e.IsPermanent) is not { } effect) return;
        _player.RemoveEffect(id);
        Message?.Invoke($"{effect.Name} fades.");
    }

    /// <summary>Whether another player struck the last blow, and who, if they are still here. Asked once for each death.</summary>
    internal bool SlainByRival(out CombatMob? rival)
    {
        rival = null;
        var (source, at) = _player.LastWound;
        _player.LastWound = default;
        var slayer = Slayer;
        _hurtBy = null;
        if (source != null && at >= _hurtAt && Environment.TickCount64 - at < SlayerMilliseconds)
        {
            if (!source.StartsWith(RivalSource, StringComparison.Ordinal)) return false;
            rival = _mobs.Find(m => m.IsRival && m.DefId == source[RivalSource.Length..]);
            return true;
        }
        if (slayer is not { IsRival: true }) return false;
        rival = slayer;
        return true;
    }
}
