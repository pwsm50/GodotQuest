using System.Text.Json;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>
/// What a class spell uses up and what its caster only has to carry, from SpellReagents.json (tools/import-reagents.cjs).
/// docs/reference/item-rules.md
/// </summary>
internal static class SpellReagents
{
    internal sealed record Need(ItemDef Item, int Count, bool IsUsedUp)
    {
        public override string ToString() => (Count > 1 ? Count + " " : "") + Item.Name;
    }

    private sealed record Table(Dictionary<int, int[][]> Uses, Dictionary<int, int[]> Carries);

    private static readonly Lazy<Dictionary<int, Need[]>> Loaded = new(() =>
    {
        using var stream = typeof(SpellReagents).Assembly.GetManifestResourceStream("SpellReagents.json") ?? throw new InvalidOperationException("SpellReagents.json is not embedded");
        Table table = JsonSerializer.Deserialize<Table>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        static ItemDef Item(int number) => ItemDatabase.Get(DroppedItems.IdOf(number))!;
        return table.Uses.Keys.Union(table.Carries.Keys).ToDictionary(id => id, id =>
            (table.Uses.GetValueOrDefault(id) ?? []).GroupBy(n => n[0]).Select(g => new Need(Item(g.Key), g.Sum(n => n[1]), true))
                .Concat((table.Carries.GetValueOrDefault(id) ?? []).Distinct().Select(n => new Need(Item(n), 1, false))).ToArray());
    });

    internal static IReadOnlyDictionary<int, Need[]> All => Loaded.Value;
    internal static IReadOnlyList<Need> Of(AbilityDef ability) => ability.Spell is { } spell && ability.Kind == AbilityKind.Spell ? Loaded.Value.GetValueOrDefault(spell.Id) ?? [] : [];

    /// <summary>One line for a tooltip, or null for a spell that needs nothing.</summary>
    internal static string? Line(AbilityDef ability)
    {
        var needs = Of(ability);
        string used = string.Join(", ", needs.Where(n => n.IsUsedUp)), kept = string.Join(", ", needs.Where(n => !n.IsUsedUp));
        return needs.Count == 0 ? null : string.Join(". ", new[] { used == "" ? "" : "Uses up " + used, kept == "" ? "" : "Needs " + kept }.Where(s => s != ""));
    }
}
