using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

/// <summary>Burning in lava. Where the numbers come from is in docs/reference/water.md.</summary>
public sealed partial class CombatEngine
{
    internal const float LavaSeconds = 2f;
    internal const int LavaDamageLeast = 10;
    private float _lavaTimer;

    /// <summary>The most lava does in a zone, before fire resistance.</summary>
    internal static int LavaDamageMost(string zone) => zone.Equals("veeshan", StringComparison.OrdinalIgnoreCase) ? 200 : 50;

    /// <summary>Every three points of fire resistance take one point off, down to the least.</summary>
    internal static int LavaDamage(int most, int fireResist) => Math.Clamp(most - fireResist / 3, LavaDamageLeast, Math.Max(most, LavaDamageLeast));

    /// <summary>Burns the player at once on touching lava or a wall of fire and every two seconds after. Creatures are never hurt by it.</summary>
    /// <returns>The damage done now.</returns>
    internal int TickLava(bool inLava, int most, float dt, string what = "lava")
    {
        // The clock keeps running outside, so hopping in and out does not burn faster.
        _lavaTimer = MathF.Max(0f, _lavaTimer - dt);
        if (!inLava || _lavaTimer > 0f || !_player.IsAlive) return 0;
        _lavaTimer = LavaSeconds;
        if (_player.IsInvulnerable) return 0;
        int damage = LavaDamage(most, PlayerResist(ResistType.Fire));
        foreach (string asleep in _player.ActiveEffects.Where(e => e.IsMez).Select(e => e.Id).ToList()) _player.RemoveEffect(asleep);
        CombatText?.Invoke(null, "Damage", -Math.Min(_player.TrueHp - CharacterState.LeastHp + 1, damage));
        Message?.Invoke($"The {what} burns {_player.Name} for {damage} points of damage.");
        if (_player.TakeDamage(damage)) OnCharacterDied();
        else OnPlayerDamagedDuringCast();
        return damage;
    }
}
