using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Every merchant's stock, the prices, and buying from one in Greater Faydark.</summary>
internal static class MerchantChecks
{
    internal static void Run(GameplaySession game, WorldSession world)
    {
        static void Check(bool ok, string message) { if (!ok) throw new InvalidOperationException("merchants: " + message); }

        // Every merchant of every zone, whoever a point rolls.
        int stocked = 0;
        var empty = new List<string>();
        var zones = ClassicZoneContentDatabase.Zones.Values.Select(z => z.ZoneCode)
            .Concat(MerchantZones()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        foreach (string zone in zones)
        {
            var merchants = new List<NpcDef>();
            if (zone != "gfaydark" && ZonePopulation.Load(zone) is { } population)
                merchants.AddRange(population.Types.Values.Where(t => t.Kind == NpcKind.Merchant).Select(t => new NpcDef { Name = t.Name, Kind = t.Kind, SourceType = t.Id }));
            else if (zone == "gfaydark")
                merchants.AddRange(ClassicZoneContentDatabase.GetZone(zone)!.Npcs.Where(n => n.IsMerchant));
            foreach (var npc in merchants)
            {
                var offers = MerchantStock.For(zone, npc);
                if (offers.Count == 0) { empty.Add($"{zone}: {npc.Name}"); continue; }
                stocked++;
                foreach (var offer in offers)
                    Check(offer.Price > 0 && GameIcons.ItemTable.ContainsKey(offer.Item.Id), $"{npc.Name} sells {offer.Item.Name} without a price or icon");
            }
        }
        GD.Print($"MERCHANTS {stocked} stocked, {empty.Count} empty: {string.Join(", ", empty)}");
        Check(stocked > 1000 && empty.Count <= 13, "too many are empty");
        // A merchant must never ask less than the game pays for the same thing.
        foreach (var (eq, price) in MerchantStock.Source.Prices)
        {
            var item = ItemDatabase.Get(DroppedItems.IdOf(eq))!;
            Check(MerchantStock.Asking(price, 1.05) >= item.ValueCopper, $"{item.Name} can be sold for more than it costs");
        }
        Check(Math.Abs(MerchantStock.Markup(75, 0) - 1.25) < .001 && MerchantStock.Markup(60, 0) > 1.27 && MerchantStock.Markup(255, 0) == 1.05
            && MerchantStock.Markup(90, 0) < 1.25 && MerchantStock.Markup(75, 50) > 1.7, "markup");

        // Buying: straight from a merchant without lines, a stack, too little coin, and a full inventory.
        var seller = game.Content.Npcs.First(n => n.Name == "Innkeep Larya" && n.IsAlive);
        Check(seller.Def.DialogId == null, "the innkeeper has lines now, pick another");
        var spot = world.Player!.GlobalPosition;
        world.Player.TeleportTo(new Vector3(seller.WorldX + 1f, seller.WorldY + .1f, seller.WorldZ));
        game.SelectTargetForTest(seller.Id);
        game.TryTalkForTest();
        // The innkeeper has something to say first, and the wares are one of the responses.
        int wares = game.Content.DialogOptions.ToList().FindIndex(o => o.Action == DialogAction.OpenVendor);
        if (wares >= 0) game.Content.ChooseDialogOption(wares);
        var shop = game.Vendor;
        Check(shop.IsOpen && shop.Items.Count == 0 && shop.Goods.Count > 5, "talking opens the stock");
        int water = shop.Goods.ToList().FindIndex(o => o.Item.Name == "Water Flask");
        Check(water >= 0, "water for sale");
        var flask = shop.Goods[water];
        int Held() => game.Character.Inventory.AllIds().Count(id => id == flask.Item.Id);
        int cost = shop.Asking(flask), had = Held();
        Check(game.Combat.TrySpendCoins(game.Combat.CoinsCopper) && !shop.BuyGoods(water) && Held() == had, "no coin, no water");
        game.Combat.AddCoins(cost * 20 + 3);
        Check(flask.Item.StackLimit == 20 && shop.BuyGoods(water, 20) && Held() == had + 20 && game.Combat.CoinsCopper == 3, "a stack is paid and delivered");
        var pack = game.Character.Inventory;
        var whole = pack.Root;
        pack.Root = new() { Slots = [new() { Id = flask.Item.Id, Count = 15 }] };
        game.Combat.AddCoins(cost * 20);
        Check(shop.BuyGoods(water, 20) && pack.Root.Slots[0]!.Count == 20 && game.Combat.CoinsCopper == cost * 15 + 3, "only what fits is paid for");
        Check(!shop.BuyGoods(water) && game.Combat.CoinsCopper == cost * 15 + 3, "a full inventory costs nothing");
        pack.Root = whole;
        shop.Close();

        // Scrolls: a caster's own spell above level 20 is offered as a lesson, the rest is listed and refused.
        var hendricks = game.Content.Npcs.First(n => n.Name == "Cerila Windrider" && n.IsAlive);
        var scrolls = MerchantStock.For("gfaydark", hendricks.Def);
        Check(scrolls.Count > 5 && scrolls.All(o => o.IsScroll), "scroll seller");
        shop.OpenShop("", hendricks.Name, scrolls, 0);
        Check(shop.Goods.Count + shop.Items.Count == scrolls.Count && !shop.BuyGoods(0), "other scrolls are shown and not sold");
        shop.Close();
        world.Player.TeleportTo(spot);
        GD.Print("MERCHANTS passed: stock, icons, prices, buying");
    }

    private static IEnumerable<string> MerchantZones()
        => typeof(MerchantChecks).Assembly.GetManifestResourceNames().Where(n => n.StartsWith("Populations.") && !n.Contains("._"))
            .Select(n => n["Populations.".Length..^".json".Length]);
}
