using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    /// <summary>Another player who may be attacked without a duel. Unlike in a duel, whoever falls dies.</summary>
    internal bool IsRival { get; init; }
    /// <summary>On the engine's clock: until then the two count as fighting. Meeting somebody is no fight yet.</summary>
    internal double EngagedUntil { get; set; }
}

// Player killing. A rival works like the foe of a duel, but there can be several, and nobody is spared. docs/reference/player-killing.md.
public sealed partial class CombatEngine
{
    /// <summary>Marks what a rival has put on the player, with the rival's id behind it.</summary>
    internal const string RivalSource = "Rival:";
    private const double RivalSeconds = 20;

    internal void EngageRival(CombatMob rival) => rival.EngagedUntil = _clock + RivalSeconds;
    private bool HasEngagedRival() => _mobs.Any(m => m.IsRival && m.IsAlive && m.EngagedUntil > _clock);

    internal void RemoveRival(CombatMob rival)
    {
        // A blow or spell under way comes to nothing.
        rival.Hp = 0;
        RemoveMob(rival.Id);
        if (_autoAttack && !HasEngagedEnemy()) StopAutoAttack();
    }

    /// <summary>Spells and what they leave behind do two thirds to other players.</summary>
    private static int AgainstPlayers(int amount) => amount * 2 / 3;

    internal void StruckBy(CombatMob foe, int amount, bool melee)
    {
        if (foe.IsRival)
        {
            EngageRival(foe);
            if (!melee && amount > 1) amount = AgainstPlayers(amount);
        }
        DamagePlayerSide(foe, amount, melee, magic: !melee);
    }

    internal void EnchantedBy(CombatMob foe, ActiveEffect effect)
    {
        if (!_player.IsAlive || _player.IsInvulnerable) return;
        if (foe.IsRival)
        {
            EngageRival(foe);
            if (effect.HpPerTick < -1) effect.HpPerTick = AgainstPlayers(effect.HpPerTick);
        }
        effect.Source = foe.IsRival ? RivalSource + foe.DefId : DuelSource;
        effect.IsCharm = false;
        if (!_player.AddEffect(effect)) return;
        Message?.Invoke($"{foe.Name}'s {effect.Name} takes hold of you.");
        if (_player.IsHelpless) { StopAutoAttack(); InterruptCast("Your spell is interrupted."); }
    }

    internal void DispelledBy(CombatMob foe, string id)
    {
        if (foe.IsRival) EngageRival(foe);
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
