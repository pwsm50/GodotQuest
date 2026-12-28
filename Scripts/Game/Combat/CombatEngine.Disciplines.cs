using System;
using System.Linq;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

// The stance a character is in. What each one does is in Disciplines.cs, and the blows ask here. docs/reference/melee.md
public sealed partial class CombatEngine
{
    private Discipline? _lastStyle;

    /// <summary>The discipline that lasts now, or null.</summary>
    internal Discipline? ActiveDiscipline
    {
        get
        {
            foreach (ActiveEffect effect in _player.ActiveEffects)
                if (Discipline.Of(effect.Id) is { } style) return style;
            return null;
        }
    }

    private void StartDiscipline(AbilityDef ability)
    {
        Discipline style = Discipline.Of(ability.Id)!;
        if (ActiveDiscipline is { } old) _player.RemoveEffect(old.Id);
        VisualEffect?.Invoke(ability, null, false);
        var effect = new ActiveEffect
        {
            Id = ability.Id, Name = ability.Name, Source = "Discipline", DurationSeconds = style.Seconds, RemainingSeconds = style.Seconds, IconGlyph = ability.Name[..1],
        };
        if (style.ResistsAll)
            foreach (ResistType type in new[] { ResistType.Magic, ResistType.Fire, ResistType.Cold, ResistType.Poison, ResistType.Disease })
                effect.ResistModifiers[ResistCode(type)] = Discipline.ResistsAt(_player.Level);
        _player.AddEffect(effect);
        _lastStyle = style;
        Message?.Invoke(style.Started);
    }

    /// <summary>Says when a discipline is over, however it ended.</summary>
    private void WatchDiscipline()
    {
        Discipline? now = ActiveDiscipline;
        if (_lastStyle != null && now != _lastStyle && _player.IsAlive) Message?.Invoke(_lastStyle.Faded);
        _lastStyle = now;
    }

    /// <summary>How many percent harder a readied blow lands. The discipline ends with it.</summary>
    private int TakeReadied(string name)
    {
        if (ActiveDiscipline is not { } style || style.Next != name) return 0;
        _player.RemoveEffect(style.Id);
        return style.NextPercent;
    }

    /// <summary>What a discipline leaves of a creature's blow, or adds to it.</summary>
    private int SoftenBlow(int damage)
        => Math.Max(1, damage * (100 + (ActiveDiscipline?.Taken ?? 0)) / 100 * (100 - Math.Min(90, Learned(AaEffect.Mitigation))) / 100);
}
