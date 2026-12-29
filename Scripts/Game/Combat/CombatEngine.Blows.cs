using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

// What the chat says about blows, spells and heals: always what did it, how much and to whom. docs/reference/chat-and-reports.md.
public sealed partial class CombatEngine
{
    /// <summary>A line for the chat, and the creature it is about, or null when it is about the player or their pet.</summary>
    internal event Action<CombatMob?, string>? BlowTold;

    internal static string DamageLine(string source, int amount, string whom) => $"{source} - {Math.Abs(amount)} damage to {whom}";
    internal static string HealingLine(string source, int amount, string whom) => $"{source} - {Math.Abs(amount)} healing to {whom}";

    /// <summary>What somebody did, such as "Kessa's Lifetap". Without a name for it, only who did it.</summary>
    internal static string Of(string who, string? what)
        => string.IsNullOrEmpty(what) ? who : what.Contains(who, StringComparison.Ordinal) ? what : $"{who}'s {what}";

    /// <summary>The number over somebody's head and the line in the chat. A blow that a message of its own describes has no line.</summary>
    private void Show(CombatMob? mob, string kind, int value, string source)
    {
        CombatText?.Invoke(mob, kind, value);
        if (Line(mob?.Name ?? _player.Name, kind, value, source) is { } line) BlowTold?.Invoke(mob, line);
    }

    private void ShowOnPet(PetState pet, string kind, int value, string source)
    {
        PetText?.Invoke(pet, kind, value);
        if (Line(pet.Name, kind, value, source) is { } line) BlowTold?.Invoke(null, line);
    }

    private static string? Line(string whom, string kind, int value, string source) => source == "" ? null : kind switch
    {
        "Miss" => $"{source} missed {whom}.",
        "Immune" => $"{source} cannot hurt {whom}.",
        "Absorbed" => $"A rune protects {whom} from {source}.",
        "Heal" => HealingLine(source, value, whom),
        _ => DamageLine(source, value, whom),
    };

    /// <summary>The effect that does most of what several of them do together.</summary>
    private static string Strongest(IEnumerable<ActiveEffect> effects, Func<ActiveEffect, int> strength, string otherwise)
        => effects.MaxBy(strength) is { Name.Length: > 0 } most ? most.Name : otherwise;

    private static string ShieldName(IEnumerable<ActiveEffect> effects) => Strongest(effects, e => e.DamageShield, "Damage Shield");
}
