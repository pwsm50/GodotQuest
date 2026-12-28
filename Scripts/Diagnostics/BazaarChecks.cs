using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>CAMP_CHECK_ONLINE_ONLY=bazaar: the stalls of player traders, with a real server and a second player.</summary>
internal static class BazaarChecks
{
    internal static async Task Online(CampCheckApp app, OnlineClient friend, string guest, PlayerLook look, Action<string> server, Action<bool, string> Check,
        Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        Check(Currency.Read("12p 5g") == 12500 && Currency.Read("7") == 7000 && Currency.Read("1p3c") == 1003 && Currency.Read("3,000p  2s") == 3_000_020 && Currency.Read("p") == null && Currency.Read("5x") == null
            && Currency.Read("99999999999") == null && Currency.Read(Currency.Format(123456)) == 123456, "prices are read as people type them");

        app.World!.Gameplay!.ChatInput("/bazaar");
        Check(app.World.Gameplay.Market is { Visible: false }, "there are no stalls outside the Bazaar");
        await app.TravelAsync(app.World, StallRow.Zone, null);
        await Until(() => app.World?.Gameplay?.Online != null && app.World.ZoneCode == StallRow.Zone, "the Bazaar", 60);
        var game = app.World!.Gameplay!;
        var pack = game.Character.Inventory;
        var market = game.Market!;
        PlayerMove Beside(float meters)
        {
            var p = app.World.Player!.GlobalPosition;
            return new((uint)Time.GetTicksMsec(), p.X + meters, p.Y, p.Z, 0, (byte)AvatarAnimState.Idle, 80);
        }
        Check(await friend.EnterAsync(guest, StallRow.Zone, look, Beside(2)) == null, "the second player comes to the Bazaar");
        await Until(() => game.OtherPlayers.Any(), "the second player", 10);

        // What the second player's game hears.
        var sold = new List<StallRow>();
        var bought = new List<(string Problem, StallRow Row)>();
        var offers = new List<(ushort Id, List<StallRow> Rows)>();
        string closed = "";
        bool open = false, seenTrader = false;
        friend.Stalled += (kind, r) =>
        {
            switch (kind)
            {
                case Msg.StallOpen: open = true; break;
                case Msg.StallClose: (open, closed) = (false, r.ReadString()); break;
                case Msg.StallSold: r.ReadString(); sold.Add(StallRow.Read(r)); break;
                case Msg.StallBought: string problem = r.ReadString(); r.ReadString(); bought.Add((problem, StallRow.Read(r))); break;
                case Msg.StallGoods:
                    offers.Clear();
                    for (int n = r.ReadByte(); n > 0; n--) offers.Add((r.ReadUInt16(), StallRow.ReadAll(r)));
                    break;
            }
        };
        friend.Appeared += (_, now, _) => seenTrader = now.Trades;
        void Press(Button button) => button.EmitSignal(BaseButton.SignalName.Pressed);
        int Has(string id) => pack.AllIds().Count(i => i == id);
        async Task<string> FriendBuys(ushort from, StallRow row)
        {
            bought.Clear();
            friend.Tell(Msg.StallBuy, w => { w.Write(from); row.Write(w); });
            await Until(() => bought.Count > 0, "an answer to the buyer", 5);
            return bought[0].Problem;
        }

        // The player's own stall.
        var all = ItemDatabase.All.Where(i => !i.IsNoDrop && i.BagSlots == 0).ToList();
        string arrow = all.First(i => i.StackLimit >= 20 && i.ValueCopper > 0).Id, sword = all.First(i => i.IsWeapon && i.StackLimit <= 1 && i.Id != arrow).Id, bound = ItemDatabase.All.First(i => i.IsNoDrop && i.BagSlots == 0).Id;
        pack.Root = new InventoryItem { Slots = new InventoryItem?[12] };
        pack.Overflow.Clear();
        game.Combat.AddCoins(1_000_000);
        game.ChatInput("/trader");
        Check(market is { Visible: true, Selling: true }, "/trader opens the stall");
        Press(market.TradeForTest);
        Check(market.StatusForTest.Contains("Trader's Satchel") && !pack.OnSale, "without a satchel nobody trades: " + market.StatusForTest);
        pack.Grant(DroppedItems.IdOf(Inventory.SatchelNumber));
        var satchel = pack.Satchels.Single();
        satchel.Slots[0] = new InventoryItem { Id = arrow, Count = 20 };
        satchel.Slots[1] = new InventoryItem { Id = arrow, Count = 15 };
        satchel.Slots[2] = new InventoryItem { Id = sword };
        satchel.Slots[3] = new InventoryItem { Id = bound };
        pack.Root.Slots[5] = new InventoryItem { Id = sword };
        market.Refresh();
        Check(pack.Goods() is [{ Count: 35 }, { Count: 1 }] && market.PriceForTest(bound) == null, "the stall lists the satchel, with stacks together and without No Drop items");
        Press(market.TradeForTest);
        Check(market.StatusForTest.Contains("price"), "goods need a price: " + market.StatusForTest);
        void Price(string id, string text)
        {
            var field = market.PriceForTest(id)!;
            field.Text = text;
            field.EmitSignal(Control.SignalName.FocusExited);
        }
        Price(arrow, "nonsense");
        Check(market.PriceForTest(arrow)!.Text == "" && CampCheck.UI.Coins.Without(market.StatusForTest).Contains("12p 5g"), "a price that makes no sense is refused");
        Price(arrow, "2s 5c");
        Price(sword, "12");
        Check(pack.Prices is { } prices && prices[arrow] == 25 && prices[sword] == 12000, "prices are kept with the inventory");
        await Picture("bazaar-stall", .5);
        Press(market.TradeForTest);
        await Until(() => market.IsOpen, "the server to open the stall", 5);
        await Until(() => seenTrader, "the others to see a trader", 5);
        Check(pack.OnSale && !pack.Move(satchel, 0, pack.Root, 7) && !pack.Split(satchel, 0, pack.Root, 7, 3) && !pack.Move(pack.Root, Array.IndexOf(pack.Root.Slots, satchel), pack.Root, 8)
            && pack.Take(sword) && satchel.Slots[2] != null && !pack.Take(sword), "goods on sale and their satchel stay where they are");
        await Picture("bazaar-trader", .5);

        friend.Tell(Msg.StallAsk, _ => { });
        await Until(() => offers.Count == 1, "the list for the buyer", 5);
        ushort me = offers[0].Id;
        var arrows = offers[0].Rows.Single(r => r.Id == arrow);
        Check(arrows is { Count: 35, Price: 25 } && offers[0].Rows.Count == 2, "the second player sees both kinds of goods");
        Check((await FriendBuys(me, arrows with { Count = 36 })).Contains("faster"), "nobody buys more than there is");
        Check((await FriendBuys(me, arrows with { Count = 1, Price = 1 })).Contains("price"), "nobody sets their own price");
        Check((await FriendBuys(me, arrows with { Count = -5 })) != "" && Has(arrow) == 35, "nobody buys less than one");
        friend.Move(Beside(40));
        await Wait(.3);
        Check((await FriendBuys(me, arrows with { Count = 1 })).Contains("closer"), "a buyer has to stand near");
        friend.Move(Beside(2));
        await Wait(.3);
        int coins = game.Combat.CoinsCopper;
        Check(await FriendBuys(me, arrows with { Count = 22 }) == "", "the second player buys 22");
        await Until(() => game.Combat.CoinsCopper == coins + 22 * 25, "the coins for them", 5);
        Check(Has(arrow) == 13, "and they are gone from the satchel, over two stacks");
        app.World.Player!.TeleportTo(app.World.Player.GlobalPosition + new Vector3(1, 0, 0));
        await Until(() => !market.IsOpen && !pack.OnSale, "the end of the stall", 5);
        await Until(() => !seenTrader, "the others to see that it is closed", 5);
        Check(pack.Move(satchel, 2, pack.Root, 7) && pack.Move(pack.Root, 7, satchel, 2), "a step ends the stall and frees the goods");
        Check((await FriendBuys(me, arrows with { Count = 1 })).Contains("no longer"), "nobody buys from a closed stall");
        Press(market.TradeForTest);
        await Until(() => market.IsOpen, "the second stall", 5);
        Check(await FriendBuys(me, new StallRow(arrow, 0, 13, 25)) == "" && await FriendBuys(me, new StallRow(sword, 0, 1, 12000)) == "", "everything is bought");
        await Until(() => !market.IsOpen, "the empty stall to close", 5);
        Check(satchel.Slots.Count(s => s != null) == 1 && satchel.Slots[3]?.Id == bound, "only the No Drop item is left");

        // The other way round.
        friend.Move(Beside(2));
        await Wait(.3);
        friend.Tell(Msg.StallOpen, w => StallRow.WriteAll(w, [new(bound, 0, 1, 10)]));
        await Until(() => closed.Contains("does not take"), "the refusal of No Drop goods", 5);
        friend.Tell(Msg.StallOpen, w => StallRow.WriteAll(w, [new(arrow, 0, 50, 30), new(sword, 1, 1, 900_000_000)]));
        await Until(() => open && game.OtherPlayers.Single().Trades, "the second player's stall", 5);
        game.ChatInput("/bazaar");
        await Until(() => market.OffersForTest.Count == 2, "their goods in the window", 5);
        Check(!market.Selling && market.OffersForTest[0].Item.Id == arrow, "the cheapest comes first");
        market.SearchForTest.Text = ItemDatabase.Get(sword)!.Name;
        market.SearchForTest.EmitSignal(LineEdit.SignalName.TextChanged, market.SearchForTest.Text);
        Check(market.OffersForTest is [{ } only] && only.Item.Id == sword, "the search finds " + market.SearchForTest.Text);
        Press(market.BuyForTest(sword, 1)!);
        Check(market.StatusForTest.Contains("afford"), "nobody buys what they cannot pay");
        market.SearchForTest.Text = "";
        market.SearchForTest.EmitSignal(LineEdit.SignalName.TextChanged, "");
        await Picture("bazaar-goods", .5);
        coins = game.Combat.CoinsCopper;
        int limit = Math.Min(50, ItemDatabase.Get(arrow)!.StackLimit), had = Has(arrow);
        Press(market.BuyForTest(arrow, limit)!);
        Check(pack.Pledge == limit * 30 && game.Combat.CoinsCopper == coins - limit * 30, "the coins are set aside until the server answers");
        await Until(() => sold.Count == 1 && Has(arrow) == had + limit, "the bought goods", 5);
        Check(pack.Pledge == 0 && game.Combat.CoinsCopper == coins - limit * 30 && sold[0].Count == limit, "both games agree on the sale");
        await Until(() => market.OffersForTest.Single(o => o.Item.Id == arrow).Row.Count == 50 - limit, "the shorter list", 5);
        int slots = pack.Root.Slots.Length;
        for (int i = 0; i < slots; i++) pack.Root.Slots[i] ??= new InventoryItem { Id = sword };
        for (int i = 0; i < satchel.Slots.Length; i++) satchel.Slots[i] ??= new InventoryItem { Id = sword };
        if (50 - limit > 0) { Press(market.BuyForTest(arrow, 1)!); Check(market.StatusForTest.Contains("room"), "nothing is bought without room"); }

        server("expansions velious");
        await Until(() => !open && !game.OtherPlayers.Single().Trades, "the stalls to close with the expansion", 10);
        Check(true, "stalls close when the host closes Luclin");
        await Until(() => !market.Visible, "the window to close", 5);
    }
}
