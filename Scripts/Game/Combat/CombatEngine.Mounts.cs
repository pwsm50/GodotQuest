using System;
using System.Linq;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

// Riding, after the EQMacEmu (TAKP) server source. See docs/reference/mounts.md.
public sealed partial class CombatEngine
{
    /// <summary>A horse makes its rider this much hungrier.</summary>
    private const float RidersAppetite = 3f;

    /// <summary>Why nobody can ride at this place, or null.</summary>
    internal Func<string?>? NoRiding;

    /// <summary>A rider whose mount stands still rests as if sitting, without the danger of it.</summary>
    private bool IsResting => PlayerSitting || _player.Mount != null && !PlayerMoving && !_autoAttack;

    /// <summary>Why the spell and the saddle do not go together, or null.</summary>
    private string? WhyNoMount(MobSpell spell)
    {
        if (spell.Has(Mounts.Summons))
            return _player.Mount != null ? "You are already on a mount." : !CanSit(_player.IllusionRace) ? "You can not summon a mount in this form." : NoRiding?.Invoke();
        return _player.Mount != null && spell.IsSelfOnly && spell.Effects.Any(e => e.Kind == IllusionEffect && !CanSit(e.Base)) ? "You can not change into this form on a mount." : null;
    }

    /// <summary>Only the playable races have legs for a saddle. No illusion counts as one of them.</summary>
    private static bool CanSit(int race) => race == 0 || FactionBook.RaceOf(race) != null;

    /// <summary>The mount leaves, and with it the spell that called it.</summary>
    internal bool Dismount()
    {
        if (_player.Mount == null) return false;
        Cure(e => e.MountSpell != 0);
        return true;
    }
}
