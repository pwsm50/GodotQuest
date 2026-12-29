using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// Spells that use up things from the caster's bags. docs/reference/item-rules.md
public sealed partial class CombatEngine
{
    private const int FewerReagents = 131, SummonsPet = 33;
    // Essence Emerald, Fuligan Soulstone of Innoruuk and Cloudy Stone of Veeshan. No focus spares them.
    private static readonly int[] AlwaysUsed = [9963, 10092, 10094];

    /// <summary>Whether spells need their reagents. Only for the player: test players have no bags of their own to stock.</summary>
    internal bool NeedsReagents { get; set; }

    internal event Action? ReagentsUsed;

    /// <summary>What the caster lacks for a spell, or null.</summary>
    private string? WhyNoReagents(AbilityDef ability)
    {
        if (!NeedsReagents || _player.IsEffortless || SpellReagents.Of(ability) is not { Count: > 0 } needs) return null;
        return needs.FirstOrDefault(n => HeldOf(n) < n.Count) is { } missing ? $"{ability.Name} needs {missing}." : null;
    }

    private int HeldOf(SpellReagents.Need need)
        => _player.Inventory.AllIds().Count(id => id == need.Item.Id) + (need.IsUsedUp ? 0 : _player.EquippedItems().Count(i => i.Id == need.Item.Id));

    /// <summary>A focus item may spare each piece.</summary>
    private void UseReagents(AbilityDef ability)
    {
        if (!NeedsReagents || _player.IsEffortless) return;
        // Elemental Pact: the pieces must be there, but they stay.
        if (ability.Spell is { PetType: not "" } spell && spell.Has(SummonsPet) && _player.Class == ClassId.Magician && _player.Alternate.Rank(Aa.ElementalPact) > 0) return;
        var needs = SpellReagents.Of(ability).Where(n => n.IsUsedUp).ToList();
        if (needs.Count == 0) return;
        int spare = Focus(FewerReagents, ability);
        bool any = false;
        foreach (SpellReagents.Need need in needs)
            for (int n = 0; n < need.Count; n++)
            {
                if (!AlwaysUsed.Contains(need.Item.EqNumber) && Roll(spare)) { Message?.Invoke($"Your focus spares the {need.Item.Name}."); continue; }
                any |= _player.Inventory.Take(need.Item.Id);
            }
        if (any) ReagentsUsed?.Invoke();
    }
}
