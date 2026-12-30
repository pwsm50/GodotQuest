using System.Text.Json;

namespace CampCheck.Game.Items;

/// <summary>
/// The loot that this game made up for its own raid bosses, from RaidGear.json, which is written by hand. The numbers of the items and
/// spells start at 90001, far above EverQuest's. What they do is in CombatEngine.RaidGear.cs. docs/reference/raid-gear.md.
/// </summary>
internal static class RaidGear
{
    internal const int Idol = 90001, Spinneret = 90002, Boots = 90003, Fang = 90004, Leg = 90005, Carapace = 90006, Distaff = 90007, Rod = 90008,
        Tunic = 90009, Gauntlets = 90010, Visor = 90011, EggSac = 90012, Cocoon = 90013, SharedSilk = 90014, Breastplate = 90020;

    internal static bool IsOwn(int number) => number > 90000;
    internal static bool IsOwn(ItemDef item) => DroppedItems.NumberOf(item.Id) is { } number && IsOwn(number);
    /// <summary>Whether this is the Sleeper's breastplate, of which a server has one.</summary>
    internal static bool IsRelicWorn(ItemDef? chest) => chest != null && Is(chest, Breastplate);
    internal static bool Is(ItemDef item, int number) => DroppedItems.NumberOf(item.Id) == number;

    /// <summary>The tables by type of creature. They take the place of EverQuest's.</summary>
    internal static IReadOnlyDictionary<int, LootTables.Table> Tables => Loaded.Value;

    private static readonly Lazy<Dictionary<int, LootTables.Table>> Loaded = new(() =>
    {
        using var stream = typeof(RaidGear).Assembly.GetManifestResourceStream("RaidGear.json") ?? throw new InvalidOperationException("RaidGear.json is not embedded");
        return JsonDocument.Parse(stream).RootElement.GetProperty("tables").EnumerateObject().ToDictionary(t => int.Parse(t.Name), t => new LootTables.Table(0, 0, 0, 0, t.Value.EnumerateArray().Select(g =>
            new LootTables.Group(g[5].EnumerateArray().Select(e => new LootTables.Entry(e[0].GetInt32(), e[1].GetDouble(), e[2].GetInt32(), e[3].GetInt32())).ToArray(),
                g[0].GetInt32(), g[1].GetDouble(), g[2].GetInt32(), g[3].GetInt32(), g[4].GetInt32())).ToArray()));
    });
}
