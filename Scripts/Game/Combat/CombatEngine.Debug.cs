using System.Linq;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

public sealed partial class CombatEngine
{
    /// <summary>Debug: puts a lasting effect on the player as if the spell had landed, without a cast or a resist. Says why not, or returns null.</summary>
    internal string? Endow(EffectDef def)
    {
        if (!_player.IsAlive) return "The dead feel nothing.";
        if (def.Spell is not { } spell)
        {
            StartDiscipline(def.Ability!);
            return null;
        }
        if (WhyNoMount(spell) is { } problem) return problem;
        if (def.Make(_player.Level, _rng) is not { } effect) return $"{def.Name} does nothing to you.";
        if (_player.ActiveEffects.FirstOrDefault(e => e.Id != effect.Id && SpellStacking.Compare(e, effect) == SpellStacking.Outcome.Weaker) is { } better)
            return $"{better.Name} is stronger than {def.Name}.";
        bool full = _player.BuffsFull;
        if (!_player.AddEffect(effect)) return full && !effect.IsDebuff ? $"You are under {CharacterState.MaxBuffs} effects already." : $"You shrug off {def.Name}.";
        if (spell.OnYou != "") Message?.Invoke(spell.OnYou);
        if (effect.IllusionRace != 0) Cure(e => e.IllusionRace != 0 && e.Id != effect.Id);
        if (!CanSit(effect.IllusionRace)) Dismount();
        if (effect.MountSpell != 0) StandUp();
        if (effect.IsInvulnerable) StopAutoAttack();
        if (_player.IsHelpless) { if (_player.IsHeld) StopAutoAttack(); InterruptCast("Your spell is interrupted."); }
        return null;
    }
}
