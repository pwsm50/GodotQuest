using System.Text.Json;
using CampCheck.Shared;
using CampCheck.Game.Items;

namespace CampCheck.Game.Content;

/// <summary>
/// The drops and creatures that quests need and that came to a zone after its own expansion. They appear when the host opens that
/// expansion. tools/build-quest-supply.cjs writes QuestSupply.json, see docs/reference/quests.md.
/// </summary>
internal static class QuestSupply
{
    /// <param name="From">The expansion that has to be open.</param>
    internal readonly record struct Later(int From, LootTables.Group Group);

    private static readonly Lazy<(Dictionary<int, Later[]> Drops, Dictionary<string, JsonElement> Zones)> Loaded = new(() =>
    {
        using var stream = typeof(QuestSupply).Assembly.GetManifestResourceStream("QuestSupply.json") ?? throw new InvalidOperationException("QuestSupply.json is not embedded");
        var root = JsonDocument.Parse(stream).RootElement;
        var drops = root.GetProperty("loot").EnumerateObject().ToDictionary(p => int.Parse(p.Name), p => p.Value.EnumerateArray().Select(l =>
            new Later(l[0].GetInt32(), new(l[4].EnumerateArray().Select(e => new LootTables.Entry(e[0].GetInt32(), e[1].GetDouble(), e[2].GetInt32(), e[3].GetInt32())).ToArray(),
                l[1].GetInt32(), l[2].GetDouble(), l[3].GetInt32(), 0, 0))).ToArray());
        return (drops, root.GetProperty("zones").EnumerateObject().ToDictionary(p => p.Name, p => p.Value));
    });

    /// <summary>What a creature drops besides its table, now.</summary>
    internal static IEnumerable<LootTables.Group> Drops(int type) => RaidGear.Tables.ContainsKey(type) ? [] : Loaded.Value.Drops.GetValueOrDefault(type, []).Where(l => Expansions.Has(l.From)).Select(l => l.Group);

    /// <summary>The later creatures of a zone, in the form of a population file.</summary>
    internal static JsonElement? In(string zone) => JoinedZones.Find(zone) is { } joined ? JoinedContent.Supply(joined) : Loaded.Value.Zones.TryGetValue(zone, out var found) ? found : null;
}
