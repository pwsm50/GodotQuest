using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>
/// The spells that call the dead back to their corpse, by the name that goes over the server. Those of classes are ordinary
/// abilities. An item's own is not, so its name holds the spell's number.
/// </summary>
internal static class RaiseSpells
{
    internal const int Effect = 81;
    private const string ItemPrefix = "item-raise:";

    /// <summary>A game master calls somebody back. It leaves no debt.</summary>
    internal const string GameMaster = "game-master";

    internal static AbilityDef? Get(string id)
        => id == GameMaster ? new AbilityDef { Id = GameMaster, Name = "Resurrection", Kind = AbilityKind.Spell, TargetType = AbilityTarget.Self, Flags = ["resurrect"], RestoresPercent = 100 }
            : id.StartsWith(ItemPrefix, StringComparison.Ordinal) ? int.TryParse(id.AsSpan(ItemPrefix.Length), out int number) && ItemSpells.Get(number) is { } spell ? Of(spell) : null
            : AbilityDatabase.Get(id) is { } ability && ability.HasFlag("resurrect") ? ability : null;

    internal static AbilityDef? Of(MobSpell spell) => !spell.Has(Effect) ? null : new AbilityDef
    {
        Id = ItemPrefix + spell.Id, Name = spell.Name, Kind = AbilityKind.Spell, TargetType = AbilityTarget.Self, Flags = ["resurrect"],
        RestoresPercent = Math.Clamp(spell.Effects.First(e => e.Kind == Effect).Base, 0, 100),
    };
}
