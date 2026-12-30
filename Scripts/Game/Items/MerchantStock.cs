using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;

namespace CampCheck.Game.Items;

/// <summary>One thing for sale. Price is in copper before the merchant's markup. Teaches holds the abilities behind a scroll.</summary>
/// <param name="Left">How many there are, or null for goods that never run out.</param>
/// <param name="IsSecondHand">A player sold it.</param>
/// <param name="Used">Its spent charges.</param>
internal sealed record Offer(ItemDef Item, int Price, IReadOnlyList<AbilityDef> Teaches, int? Left = null, bool IsSecondHand = false, int Used = 0)
{
    internal bool IsScroll => MerchantStock.ScrollName(Item.Name) != null;
}

/// <summary>
/// What each merchant sells, from Merchants.json (written by tools/import-loot.cjs).
/// Sources, prices and gaps are in docs/reference/merchants.md.
/// </summary>
internal static class MerchantStock
{
    /// <summary>Npcs and Faydark give a stock list and the merchant's greed in percent, by creature type and by name.</summary>
    internal sealed record Data(Dictionary<int, int[]> Npcs, Dictionary<string, int[]> Faydark, Dictionary<int, int[]> Stock, Dictionary<int, Dictionary<int, int[]>> Additions, Dictionary<int, int> Prices, Dictionary<int, Dictionary<int, int>> Limits);

    private static readonly Lazy<Data> Loaded = new(() =>
    {
        using var stream = typeof(MerchantStock).Assembly.GetManifestResourceStream("Merchants.json")
            ?? throw new InvalidOperationException("Merchants.json is not embedded");
        return JsonSerializer.Deserialize<Data>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    });
    internal static Data Source => Loaded.Value;

    private static readonly Lazy<Dictionary<string, int>> ScrollPrices = new(() =>
    {
        var prices = new Dictionary<string, int>();
        foreach (var (item, price) in Source.Prices)
            foreach (AbilityDef ability in Scrolls.Taught(ItemDatabase.Get(DroppedItems.IdOf(item))!)) prices[ability.Id] = price;
        return prices;
    });

    /// <summary>Scrolls whose later names differ from the spell's in March 2000.</summary>
    private static readonly Dictionary<string, string> Renamed = new()
    {
        ["illusionhalfling"] = "illusionhalfing", ["instill"] = "enstill", ["invisibilityvsundead"] = "invisibilityversusundead", ["malaise"] = "malise", ["malaisement"] = "malisement",
    };

    internal static string Plain(string name)
    {
        string plain = string.Concat(name.Where(char.IsLetterOrDigit)).ToLowerInvariant();
        return Renamed.GetValueOrDefault(plain, plain);
    }

    /// <summary>The spell or song that a scroll is named after, or null for everything else.</summary>
    internal static string? ScrollName(string item)
        => item.StartsWith("Spell: ", StringComparison.OrdinalIgnoreCase) || item.StartsWith("Song: ", StringComparison.OrdinalIgnoreCase)
            ? item[(item.IndexOf(':') + 2)..] : null;

    /// <summary>The spells and songs that some merchant lists a scroll of.</summary>
    internal static IEnumerable<string> AllScrolls()
        => Source.Prices.Keys.Select(item => ScrollName(ItemDatabase.Get(DroppedItems.IdOf(item))!.Name)).OfType<string>().Distinct();

    /// <summary>What a merchant asks for this ability's scroll, or null when no scroll of that name is sold.</summary>
    internal static int? ScrollPrice(AbilityDef ability) => ScrollPrices.Value.TryGetValue(ability.Id, out int price) ? price : null;

    /// <summary>The goods of one stock list, with what the open expansions add.</summary>
    internal static IEnumerable<int> Shelves(int stock)
        => Source.Stock[stock].Concat(Source.Additions.TryGetValue(stock, out var more) ? more.Where(e => Content.Expansions.Has(e.Key)).OrderBy(e => e.Key).SelectMany(e => e.Value) : []).Where(IsOpen);

    /// <summary>A scroll whose spell belongs to a closed expansion stays under the counter.</summary>
    private static bool IsOpen(int item)
        => Scrolls.Taught(ItemDatabase.Get(DroppedItems.IdOf(item))!) is var known && (known.Count == 0 || known.Any(a => a.IsOpen));

    private static int[]? Find(string zone, NpcDef npc)
        => (npc.OldZone ?? zone).Equals("gfaydark", StringComparison.OrdinalIgnoreCase) ? Source.Faydark.GetValueOrDefault(npc.Name) : Source.Npcs.GetValueOrDefault(npc.NpcTypeId);

    internal static int Greed(string zone, NpcDef npc) => Find(zone, npc)?[1] ?? 0;

    /// <summary>The researched stock, or what a hand-written merchant was given when the research has none.</summary>
    internal static List<Offer> For(string zone, NpcDef npc)
    {
        static Offer Make(ItemDef item, int price)
            => new(item, Math.Max(1, price), Scrolls.Taught(item).Where(a => a.IsOpen).ToList());
        if (StaffShops.For(npc) is { } gifts) return gifts;
        if (Find(zone, npc) is { } found)
            return Shelves(found[0]).Select(eq => Make(ItemDatabase.Get(DroppedItems.IdOf(eq))!, Source.Prices[eq])).ToList();
        return npc.SellsItems.Select(ItemDatabase.Get).OfType<ItemDef>().Select(item => Make(item, item.ValueCopper)).ToList();
    }

    /// <summary>The goods of which a merchant has only so many, by item id.</summary>
    internal static IReadOnlyDictionary<string, int> Limits(string zone, NpcDef npc)
        => Find(zone, npc) is { } found && Source.Limits.TryGetValue(found[0], out var few) ? few.ToDictionary(f => DroppedItems.IdOf(f.Key), f => f.Value) : NoLimits;
    private static readonly Dictionary<string, int> NoLimits = new();

    /// <summary>What stands on the shelf now: the list, less what has run out, and what players sold.</summary>
    internal static List<Offer> For(string zone, NpcDef npc, ShopShelf shelf)
    {
        var limits = Limits(zone, npc);
        return For(zone, npc).Select(o => limits.TryGetValue(o.Item.Id, out int most) ? o with { Left = shelf.Left?.GetValueOrDefault(o.Item.Id, most) ?? most } : o)
            .Where(o => o.Left is null or > 0)
            .Concat(Enumerable.Reverse(shelf.Bought).Select(i => (Item: ItemDatabase.Get(i.Id)!, i.Count, i.Used))
                .Select(i => new Offer(i.Item, Math.Max(1, i.Item.ValueCopper), [], i.Count, true, i.Used))).ToList();
    }

    /// <summary>
    /// How many times the listed price a merchant asks: 1.25 at 75 charisma and never under 1.05. The curve is the
    /// emulator's fit to recorded prices. Merchants who like the buyer count 11 more charisma, and apprehensive ones ask more.
    /// </summary>
    internal static double Markup(int charisma, int greed, FactionCon regard = FactionCon.Indifferent)
    {
        double extra = greed / 100.0;
        if (regard <= FactionCon.Amiable) charisma += 11;
        if (regard > FactionCon.Indifferent)
            return Math.Max(1.05, charisma <= 60 ? 1 + (143.574 - charisma) / 196.434 + extra
                : charisma <= 75 ? 1.4 + extra
                : greed > 0 ? -.25 + 2.073662 / (1 + charisma / 135.0) + .25 + extra
                : charisma >= 145 ? 1.05 : 1 / (1 - (145 - charisma) / 280.0));
        double asked = charisma <= 60 ? 1 + (120 - charisma) / 220.0 + extra
            : charisma <= 75 ? 1.25 + extra
            : greed > 0 ? -.2487768 + 1.8484118 / (1 + Math.Pow(charisma / 135.1495, 1.001983)) + .25 + extra
            : 1 / (1 - (115 - charisma) * .004);
        // The straight line would pass zero far above any real charisma.
        return charisma >= 115 && greed == 0 ? 1.05 : Math.Max(1.05, asked);
    }

    /// <summary>What a merchant pays for one of the player's items: the same markup, turned around.</summary>
    internal static int Paying(int value, double markup) => (int)(value / markup + .5);

    /// <summary>What has no price is free, as in <see cref="StaffShops"/>.</summary>
    internal static int Asking(int price, double markup) => price <= 0 ? 0 : Math.Max(1, (int)Math.Round(price * markup));
}
