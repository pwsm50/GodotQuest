using System.Text.Json;
using CampCheck.Game.Content;

namespace CampCheck.Game.Items;

/// <summary>
/// What the merchants of Sunset Home hand to game masters, from StaffShops.json (written by tools/build-sunset-home.cjs).
/// It is apart from Merchants.json, because the server takes everything in there for something that any player may have bought.
/// docs/reference/sunset-home.md.
/// </summary>
internal static class StaffShops
{
    /// <summary>The zone that only game masters and the host may enter.</summary>
    internal const string Zone = "cshome";
    internal const string NotYours = "Only game masters can use that.";
    internal const string Closed = "Sunset Home is for game masters only.";

    private sealed record Data(Dictionary<int, int> Npcs, Dictionary<int, int[]> Stock);
    private static readonly Lazy<Data> Loaded = new(() =>
    {
        using var stream = typeof(StaffShops).Assembly.GetManifestResourceStream("StaffShops.json")
            ?? throw new InvalidOperationException("StaffShops.json is not embedded");
        return JsonSerializer.Deserialize<Data>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    });
    private static readonly Lazy<HashSet<int>> Handed = new(() => Loaded.Value.Stock.Values.SelectMany(s => s).ToHashSet());

    /// <summary>Whether that number is on a list here. Only what is No Drop too is for game masters alone: the cakes are for guests.</summary>
    internal static bool Has(int item) => Handed.Value.Contains(item);
    internal static bool IsKeeper(NpcDef npc) => Loaded.Value.Npcs.ContainsKey(npc.NpcTypeId);

    /// <summary>The goods of a merchant of Sunset Home, or null for every other. What the world does not sell costs nothing.</summary>
    internal static List<Offer>? For(NpcDef npc)
        => Loaded.Value.Npcs.TryGetValue(npc.NpcTypeId, out int stock)
            ? Loaded.Value.Stock[stock].Select(eq => ItemDatabase.Get(DroppedItems.IdOf(eq))!).Select(item => new Offer(item, item.InWorld ? Math.Max(1, item.ValueCopper) : 0, [])).ToList()
            : null;
}
