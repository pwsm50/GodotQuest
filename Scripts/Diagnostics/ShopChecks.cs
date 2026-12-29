using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Merchants that keep what they are sold and run out. MerchantChecks runs Local, OnlineChecks runs Online.</summary>
internal static class ShopChecks
{
    internal static void Local(GameplaySession game, SpawnedNpc seller, Action<bool, string> Check)
    {
        // The rules by themselves, with a merchant who has 20 peridots.
        const string zone = "somewhere";
        string peridot = DroppedItems.IdOf(10028), sword = "short_sword_of_the_ykesha";
        var (type, found) = MerchantStock.Source.Npcs.First(n => MerchantStock.Source.Limits.TryGetValue(n.Value[0], out var few) && few.ContainsKey(10028));
        var def = new NpcDef { Name = "a jeweller", Kind = NpcKind.Merchant, SourceType = type };
        long now = 1000;
        var shops = new Shops { Now = () => now };
        int? Left() => MerchantStock.For(zone, def, shops.Of("j")).FirstOrDefault(o => o.Item.Id == peridot)?.Left;
        Check(found[0] == 126180 && Left() == 20 && shops.Take("j", zone, def, peridot, 15, 0) == 15 && Left() == 5, "a limited good runs down");
        Check(shops.Give("j", zone, def, peridot, 3, 0) && Left() == 8 && shops.Take("j", zone, def, peridot, 20, 0) == 8 && Left() == null, "fills up when players sell some, and then runs out");
        Check(shops.Take("j", zone, def, peridot, 1, 0) == 0, "nobody gets more");
        var restored = new Shops { Now = () => now };
        restored.Restore(JsonSerializer.Deserialize<Dictionary<string, ShopShelf>>(JsonSerializer.Serialize(shops.Save())));
        Check(restored.Of("j").Left![peridot] == 0, "and the zone remembers it");
        now += Shops.RefillSeconds;
        Check(Left() == 20 && shops.Save() == null, "a Norrath day later it is all there again");
        string endless = MerchantStock.For("gfaydark", seller.Def)[0].Item.Id;
        Check(!shops.Give("j", "gfaydark", seller.Def, endless, 1, 0) && !shops.Give("j", zone, def, DroppedItems.IdOf(17310), 1, 0) && shops.Save() == null, "what they always have, and what does not last, leaves nothing on the shelf");
        foreach (var item in ItemDatabase.All.Where(i => i.ValueCopper > 0 && !i.IsNoDrop && !i.IsNoRent && MerchantStock.For(zone, def).All(o => o.Item != i)).Take(Shops.MostKinds + 1)) shops.Give("j", zone, def, item.Id, 1, 0);
        Check(shops.Of("j").Bought.Count == Shops.MostKinds, "the oldest of 81 kinds goes");

        // Through the window, with a used wand, which nobody else could tell from a new one otherwise.
        var shop = game.Vendor;
        var pack = game.Character.Inventory;
        var whole = pack.Root;
        var wand = ItemDatabase.All.First(i => i.Click is { Charges: > 3 } && i.StackLimit <= 1 && i.ValueCopper > 100 && !i.IsNoDrop && !i.IsNoRent && !i.IsLore);
        pack.Root = new() { Slots = [new() { Id = wand.Id, Used = 2 }, new() { Id = "worn_token", Count = 9 }, null, null] };
        game.OpenShopForTest(seller);
        int had = game.Combat.CoinsCopper;
        game.Combat.AddCoins(1_000_000);
        shop.ShowTab(true);
        int Ware(string id) => shop.Wares.ToList().FindIndex(w => w.Item.Id == id);
        Check(shop.Sell(Ware(wand.Id)) && shop.Sell(Ware("worn_token"), 9), "two things are sold");
        shop.Close();
        game.OpenShopForTest(seller);
        int Good(string id) => shop.Goods.ToList().FindIndex(o => o.Item.Id == id);
        Check(Good(wand.Id) >= 0 && shop.Goods[Good(wand.Id)] is { IsSecondHand: true, Used: 2, Left: 1 } && shop.Goods[Good("worn_token")].Left == 9, "and stand on the shelf when the shop opens again");
        Check(shop.Asking(shop.Goods[Good(wand.Id)]) > shop.Paying(wand), "for more than they brought");
        Check(shop.BuyGoods(Good(wand.Id)) && Good(wand.Id) < 0 && pack.Root.Slots.Any(s => s is { Used: 2 } && s.Id == wand.Id), "the wand comes back with its spent charges");
        Check(shop.BuyGoods(Good("worn_token"), 20) && shop.FeedbackText.Contains("There were no more") && pack.AllIds().Count(i => i == "worn_token") == 9 && Good("worn_token") < 0, "and no more than there are");
        shop.ShowTab(true);
        shop.Sell(Ware("worn_token"), 9);
        pack.Root = new() { Slots = [new() { Id = sword }] };
        int purse = game.Combat.CoinsCopper;
        Check(!shop.BuyGoods(Good("worn_token"), 5) && shop.Goods[Good("worn_token")].Left == 9 && game.Combat.CoinsCopper == purse, "without room they stay in the shop");
        Check(game.CaptureWorld("test").Shops is { Count: 1 } saved && saved[seller.Id].Bought.Any(i => i is { Id: "worn_token", Count: 9 }), "the zone's save has them");
        pack.Root = whole;
        shop.Close();
        game.Combat.TrySpendCoins(Math.Max(0, game.Combat.CoinsCopper - had));
    }

    internal static async Task Online(GameplaySession game, WorldSession world, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        SpawnedNpc seller = null!;
        await Until(() => (seller = game.Content.Npcs.FirstOrDefault(n => n.Name == "Innkeep Larya" && n is { IsAlive: true, IsRemote: true, Number: > 0 })!) != null, "the server's creatures", 60);
        var spot = world.Player!.GlobalPosition;
        world.Player.TeleportTo(new Vector3(seller.WorldX + 1f, seller.WorldY + .1f, seller.WorldZ));
        walk(new Vector3(seller.WorldX - 1f, seller.WorldY, seller.WorldZ));
        await Until(() => game.OtherPlayers.FirstOrDefault() is { } other && Math.Abs(other.WorldX - seller.WorldX) < 5, "the second player at the shop", 5);
        ShopShelf? seen = null;
        var taken = new List<(string Item, int Count)>();
        void Hear(Msg kind, BinaryReader r)
        {
            if (r.ReadUInt16() != seller.Number) return;
            if (kind == Msg.ShopShelf) seen = JsonSerializer.Deserialize<ShopShelf>(r.ReadText());
            else taken.Add((r.ReadString(), r.ReadInt32()));
        }
        friend.Shopped += Hear;
        void Tell(Msg kind, string item, int count, int used = 0) => friend.Tell(kind, w => { w.Write(seller.Number); w.Write(item); w.Write(count); w.Write(used); });
        friend.Tell(Msg.ShopOpen, w => w.Write(seller.Number));
        await Until(() => seen != null, "the shelf", 5);
        Check(seen!.IsPlain, "a merchant on a server begins with their list");

        // Nobody can attack one, not even a game that sends the blows anyway.
        var wrong = new List<string>();
        FactionChecks.Untouchable(game, seller, (ok, text) => { if (!ok) wrong.Add(text); });
        friend.Tell(Msg.Hit, w => { w.Write(seller.Number); w.Write(5); w.Write(false); w.Write(false); w.Write(false); });
        friend.Tell(Msg.Anger, w => { w.Write(seller.Number); w.Write(50f); w.Write(false); });
        friend.Tell(Msg.Hit, w => { w.Write(seller.Number); w.Write(1_000_000); w.Write(false); w.Write(false); w.Write(false); });
        // The server answers in order, so the shelf comes after whatever the blows did.
        seen = null;
        friend.Tell(Msg.ShopOpen, w => w.Write(seller.Number));
        await Until(() => seen != null, "the shelf after the blows", 5);
        await Task.Delay(1000);
        Check(wrong.Count == 0 && seller.IsAlive && seller.CurrentHp == seller.MaxHp && !seller.Def.Provoked && !seller.Def.IsAttackable && game.MobOf(seller) == null,
            $"{seller.Name} cannot be attacked by either player ({seller.CurrentHp}/{seller.MaxHp}, provoked {seller.Def.Provoked}) {string.Join(", ", wrong)}");

        var shop = game.Vendor;
        var pack = game.Character.Inventory;
        var whole = pack.Root;
        pack.Root = new() { Slots = [new() { Id = "silk_thread", Count = 9 }, null, null] };
        game.OpenShopForTest(seller);
        game.Combat.AddCoins(100_000);
        shop.ShowTab(true);
        int Good(string id = "silk_thread") => shop.Goods.ToList().FindIndex(o => o.Item.Id == id);
        Check(shop.Sell(shop.Wares.ToList().FindIndex(w => w.Item.Id == "silk_thread"), 9), "the first player sells nine threads");
        await Until(() => seen.Bought.Count == 1 && Good() >= 0, "both to see them", 5);
        Check(seen.Bought[0] is { Id: "silk_thread", Count: 9 }, "and the second sees them on the shelf");
        Tell(Msg.ShopTake, "silk_thread", 4);
        await Until(() => taken.Count == 1 && shop.Goods[Good()].Left == 5, "the second to buy", 5);
        Check(taken[0].Count == 4, "the second buys four, and the first sees five left");
        int purse = game.Combat.CoinsCopper, price = shop.Asking(shop.Goods[Good()]);
        Check(shop.BuyGoods(Good(), 5), "the first asks for the rest");
        // At the same moment the second wants them too.
        Tell(Msg.ShopTake, "silk_thread", 5);
        await Until(() => taken.Count == 2 && Good() < 0, "both answers", 5);
        int mine = pack.AllIds().Count(i => i == "silk_thread");
        Check(mine + taken[1].Count == 5 && game.Combat.CoinsCopper == purse - price * mine, $"one of them gets the five, and only who gets them pays ({mine} and {taken[1].Count})");
        Tell(Msg.ShopGive, "no_such_thing", 5);
        Tell(Msg.ShopGive, "bone_chip", 100_000);
        await Until(() => Good("bone_chip") >= 0, "the second's bones", 5);
        Check(shop.Goods[Good("bone_chip")].Left == Shops.MostOfOne && seen.Bought.Count == 1, "nonsense is not kept");
        shop.Close();
        walk(new Vector3(seller.WorldX + 80f, seller.WorldY, seller.WorldZ));
        await Until(() => game.OtherPlayers.Single().WorldX > seller.WorldX + 50, "the second to leave", 5);
        Tell(Msg.ShopTake, "bone_chip", 5);
        await Until(() => taken.Count == 3, "the answer", 5);
        Check(taken[2].Count == 0, "nobody buys from afar");
        friend.Shopped -= Hear;
        pack.Root = whole;
        await LeaveChecks.Run(game, Check);
        world.Player.TeleportTo(spot);
        walk(spot + new Vector3(3, 0, 0));
    }
}
