using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Nothing may come out twice, and nobody gets behind a closed expansion. ItemRuleChecks runs Rules, InventoryChecks runs Ways,
/// and OnlineChecks runs the rest with a real server. docs/reference/duplication.md
/// </summary>
internal static class DupeChecks
{
    /// <summary>Charges, bags and coins. Needs no world.</summary>
    internal static void Rules(Action<bool, string> Check, CharacterState who)
    {
        var wand = ItemDatabase.All.First(i => i.Click is { Charges: > 3, UsedUp: false } && i.StackLimit <= 1 && i.ValueCopper > 100 && i.BagSlots == 0 && !i.IsNoDrop && !i.IsNoRent && !i.IsLore);
        var pack = who.Inventory;
        InventoryItem?[] Full() => Enumerable.Range(0, 12).Select(_ => (InventoryItem?)new InventoryItem { Id = "short_sword_of_the_ykesha" }).ToArray();
        pack.Root = new() { Slots = Full() };
        pack.Receive(new() { Id = wand.Id, Used = 3 });
        Check(pack.Waiting == 1 && pack.AllIds().Contains(wand.Id), "a used wand waits for a free place");
        var saved = System.Text.Json.JsonSerializer.Deserialize<Inventory>(System.Text.Json.JsonSerializer.Serialize(pack))!;
        saved.Root.Slots[4] = null;
        saved.Recover();
        Check(saved.Root.Slots[4] is { Used: 3 } && saved.Waiting == 0, "and comes in with its spent charges, not as good as new");
        Check(pack.Take(wand.Id, out int used) && used == 3 && pack.Waiting == 0, "it can be handed over while it waits");

        // A spell from the bag takes a moment, and meanwhile the bag goes into a trade.
        var bag = new InventoryItem { Id = "field_pouch", Slots = new InventoryItem?[ItemDatabase.Get("field_pouch")!.BagSlots] };
        bag.Slots[0] = new() { Id = wand.Id };
        pack.Root = new() { Slots = [bag, null] };
        var use = ItemUse.Carried(pack, bag, 0)!;
        Check(use.Left() > 0, "a wand in a bag can be used");
        pack.OpenOffer(8);
        pack.Move(pack.Root, 0, pack.Offer!, 0);
        Check(use.Left() == 0 && ItemUse.Carried(pack, bag, 0) == null, "but not once its bag lies in a trade");
        pack.Move(pack.Offer!, 0, pack.Root, 0);
        pack.CloseOffer();
        Check(use.Left() > 0, "and again when it is back");

        // Of two bags of a kind the empty one goes, and nothing is lost with a full one.
        var empty = new InventoryItem { Id = bag.Id, Slots = new InventoryItem?[bag.Slots.Length] };
        pack.Root = new() { Slots = [bag, empty, null] };
        Check(pack.Take(bag.Id) && pack.Root.Slots[0] == bag && pack.Root.Slots[1] == null, "the empty one of two bags is handed over");
        Check(pack.Take(bag.Id) && pack.AllIds().SequenceEqual([wand.Id]), "what is in the last one stays");

        // A merchant who has a few of something does not make a spent one new.
        var shops = new Shops();
        foreach (var (type, found) in MerchantStock.Source.Npcs)
        {
            if (!MerchantStock.Source.Limits.TryGetValue(found[0], out var few) || few.Keys.Select(DroppedItems.FindId).FirstOrDefault(i => i != null && ItemDatabase.Get(i) is { IsNoDrop: false, IsNoRent: false }) is not { } id) continue;
            var def = new NpcDef { Name = "a merchant", Kind = NpcKind.Merchant, SourceType = type };
            int all = MerchantStock.Limits("somewhere", def)[id];
            shops.Take("m", "somewhere", def, id, all, 0);
            shops.Give("m", "somewhere", def, id, 1, 2);
            Check(shops.Take("m", "somewhere", def, id, 1, 0) == 0 && shops.Take("m", "somewhere", def, id, 1, 2) == 1, "a merchant keeps a spent one apart from the new ones that they ran out of");
            break;
        }

        var purse = new CombatEngine(who, 5);
        purse.AddCoins(int.MaxValue - 5);
        purse.AddCoins(1000);
        Check(purse.CoinsCopper == int.MaxValue, "a full purse does not run over");
    }

    /// <summary>Binds, spells, items and corpses that lead behind a closed expansion.</summary>
    internal static void Ways(GameplaySession game, Action<bool, string> Check)
    {
        int open = Expansions.Open;
        var (bind, gone) = (game.QuestRecord.Bind, new List<string>());
        var listeners = game.PortsForTest;
        game.PortsForTest = port => gone.Add(port.Zone);
        try
        {
            Expansions.Set(Expansions.Luclin);
            game.QuestRecord.Bind = new SpellDestination("nexus", 0, 0, 0, 0);
            Check(game.Home.Zone == "nexus", "with Luclin open a bind point in the Nexus works");
            Expansions.Set(Expansions.Classic);
            Check(ZoneExits.IsOpen("gfaydark", game.Home.Zone), $"once it is closed the player comes out in {game.Home.Zone}");
            game.Teleported(new SpellDestination("nexus", 0, 0, 0, 0));
            game.Teleported(new SpellDestination("poknowledge", 0, 0, 0, 0));
            Check(gone.Count == 0, "no spell or item leads into a closed expansion");
            Expansions.Set(Expansions.PlanesOfPower);
            game.Teleported(new SpellDestination("poknowledge", 0, 0, 0, 0));
            Check(gone.SequenceEqual(["poknowledge"]), "but it does once it is open");
        }
        finally
        {
            Expansions.Set(open);
            game.QuestRecord.Bind = bind;
            game.PortsForTest = listeners;
        }
    }

    /// <summary>
    /// With a real server and a second player: things change hands, and in the same moment a cable is pulled, a game is killed or the server crashes.
    /// Afterwards everything has to be there exactly once.
    /// </summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, string guest, PlayerLook look, string characters, Action<string> server, Func<Task> crash,
        Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        const int SharkMeat = 12121;
        GameplaySession Game() => app.World!.Gameplay!;
        Inventory Pack() => Game().Character.Inventory;
        int Has(string id) => Pack().AllIds().Count(i => i == id);
        await Until(() => Game().HasCreatures, "the server's zone", 60);
        string zone = app.World!.ZoneCode;
        PlayerMove Beside(float meters = 2)
        {
            var p = app.World!.Player!.GlobalPosition;
            return new((uint)Time.GetTicksMsec(), p.X + meters, p.Y, p.Z, 0, (byte)AvatarAnimState.Idle, 80);
        }
        // The connection breaks without a word to the server, and the game comes back by itself.
        // For a moment after the connection is back the old world is still there, before it is loaded anew.
        async Task Back()
        {
            await Until(() => app.Reconnecting == null && !app.ChangingForTest && app.Online is { Connected: true } && app.World?.Gameplay is { HasCreatures: true, Online: not null } game && game.OtherPlayers.Any(), "the player to be back", 60);
            await Wait(1);
        }
        // What somebody finds who kills the game now and logs in again.
        Inventory Stored()
        {
            for (int tries = 0; ; tries++)
                try { return Directory.GetFiles(characters, "*.json").Select(f => CharacterSave.Parse(File.ReadAllText(f), Path.GetFileNameWithoutExtension(f))).First(s => s.Draft.Name == "Firsty").Pack!; }
                catch (Exception ex) when (ex is IOException or InvalidOperationException && tries < 40) { System.Threading.Thread.Sleep(25); }
        }

        // ---- who may use the debug tools, and closed zones
        Game().Escape.SetDebugEnabled(true);
        Game().ChatInput("/give Short Sword");
        Check(!Game().Escape.DebugEnabled && Game().Character.DebugUnkillable == false, "nobody has the debug tools on a server unless the host gives them");
        server("debug Paula");
        await Until(() => app.Online!.MayDebug, "word of the debug tools", 5);
        Game().Escape.SetDebugEnabled(true);
        Check(Game().Escape.DebugEnabled, "with the host's word they work");
        server("debug Paula");
        await Until(() => !Game().Escape.DebugEnabled, "the end of the debug tools", 5);
        Check(true, "and end when the host takes them back");
        string? refused = await friend.EnterAsync(guest, "nexus", look, Beside());
        Check(refused?.Contains("has not opened") == true, "a changed game does not get into a closed zone: " + refused);
        server("expansions luclin");
        await Until(() => Expansions.Open == Expansions.Luclin, "word of the opened expansion", 10);
        Check(await friend.EnterAsync(guest, "nexus", look, Beside()) == null, "it does once the host has opened it");
        server("expansions classic");
        await Until(() => Expansions.Open == Expansions.Classic, "word of the closed expansion", 10);
        Check(await friend.EnterAsync(guest, "poknowledge", look, Beside()) != null && await friend.EnterAsync(guest, zone, look, Beside()) == null, "whoever is there when it closes gets out, but no further");
        await Until(() => Game().OtherPlayers.Any(), "the second player", 10);

        // ---- trades
        var plain = ItemDatabase.All.Where(i => i.InWorld && !i.IsNoDrop && !i.IsLore && !i.IsNoRent && i.BagSlots == 0 && i.StackLimit <= 1 && i.ValueCopper > 0).Take(4).Select(i => i.Id).ToArray();
        Pack().Root = new() { Slots = new InventoryItem?[12] };
        Pack().Overflow.Clear();
        Game().Combat.AddCoins(5000);
        int trade = 0, version = 0, ends = 0;
        bool theirs = false;
        string got = "", why = "";
        friend.Traded += (kind, r) =>
        {
            trade = r.ReadInt32();
            if (kind == Msg.TradeEnd) { (why, _, got) = (r.ReadString(), r.ReadInt32(), r.ReadText()); ends++; return; }
            r.ReadUInt16(); r.ReadString(); version = r.ReadInt32(); r.ReadUInt32();
            r.ReadBoolean(); theirs = r.ReadBoolean();
        };
        uint serial = 0;
        Pack().Root.Slots[0] = new() { Id = plain[0] };
        friend.Move(Beside());
        await Wait(.6);
        Game().SelectTarget(Game().OtherPlayers.Single());
        Game().ChatInput("/trade");
        await Until(() => Pack().Offer != null && trade != 0, "a trade", 5);
        Game().Sheet.UpdateBag();
        Game().Sheet.CellForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
        Game().Trading.GiveForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
        friend.Tell(Msg.TradeOffer, w => { w.Write(trade); w.Write(++serial); w.Write(700); w.WriteText(System.Text.Json.JsonSerializer.Serialize(new[] { new InventoryItem { Id = plain[1] } })); });
        await Until(() => Game().Trading.Theirs.Count == 1 && version >= 2, "both offers", 5);
        await Wait(.3);
        int purse = Game().Combat.CoinsCopper;
        Game().Trading.AcceptForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => theirs, "the first player's word", 5);
        Check(Stored().Offer?.Slots.Any(s => s?.Id == plain[0]) == true && !Stored().AllIds().Contains(plain[0]), "the server has the character with the offer set aside before the trade can end");
        friend.Tell(Msg.TradeAccept, w => { w.Write(trade); w.Write(++serial); w.Write(version); w.Write(true); });
        app.Online!.CutForTest();
        await Until(() => ends == 1, "the end of the trade", 5);
        Check(why == "" && got.Contains(plain[0]), "the second player accepts while the first one's cable is pulled, and gets the goods");
        await Back();
        Check(Has(plain[0]) == 0 && Pack().Offer == null, "the first player does not have them any more");
        Check(Has(plain[1]) == 1 && Game().Combat.CoinsCopper == purse + 700, $"but what the second gave, once ({Has(plain[1])}, {Game().Combat.CoinsCopper - purse} copper)");

        // ---- the ground
        bool asks = Game().Settings.ConfirmDrop;
        async Task Drop(string id)
        {
            Pack().Hand = null; Array.Clear(Pack().Root.Slots);
            Pack().Root.Slots[0] = new() { Id = id };
            // Back after a lost connection it is a new session.
            Game().Settings.ConfirmDrop = false;
            Game().Sheet.Open();
            Game().Sheet.UpdateBag();
            await Wait(.2);
            Game().Sheet.CellForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
            if (!Game().Sheet.IsCarrying || !Game().Sheet.DropOnGround()) throw new InvalidOperationException("nothing was dropped");
        }
        // This game does not know what is in a bag on the ground, so they are counted, and what is reached for is the last one put down.
        int others = Game().Dropped.Count;
        int Lying() => Game().Dropped.Count - others;
        int Newest() => Game().Dropped.Keys.Max();
        await Drop(plain[2]);
        await Until(() => Lying() == 1, "the thing on the ground", 5);
        Check(!Stored().AllIds().Contains(plain[2]), "killing the game right after dropping something brings nothing back");
        Game().PickUp(Game().DroppedThingForTest(Newest()));
        app.Online!.CutForTest();
        await Back();
        Check(Lying() + Has(plain[2]) == 1, $"picked up while the cable is pulled, it is there once ({Lying()} on the ground, {Has(plain[2])} in the bags)");
        if (Lying() == 1)
        {
            Game().PickUp(Game().DroppedThingForTest(Newest()));
            await app.Online!.CutAnswersForTest();
            await Back();
            Check(Lying() == 0 && Has(plain[2]) == 1, $"picked up while the answer gets lost, it comes after all, once ({Lying()} on the ground, {Has(plain[2])} in the bags)");
        }
        await Drop(plain[3]);
        await app.Online!.CutAnswersForTest();
        await Back();
        Check(Lying() == 1 && Has(plain[3]) == 0, $"dropped while the answer gets lost, it lies there once ({Lying()} on the ground, {Has(plain[3])} in the bags)");
        Game().PickUp(Game().DroppedThingForTest(Newest()));
        await Until(() => Has(plain[3]) == 1 && Lying() == 0, "it back", 5);
        app.Online!.CutForTest();
        await Back();
        Check(Has(plain[3]) == 1 && Lying() == 0 && Game().Sheet.CarriedId == plain[3], "what is on the pointer when the cable is pulled is still there afterwards, once");
        await Drop(plain[3]);
        app.Online!.CutForTest();
        await Back();
        Check(Lying() + Has(plain[3]) == 1, $"dropped while the cable is pulled, too ({Lying()} on the ground, {Has(plain[3])} in the bags)");

        // ---- coins, on the pointer and on the ground
        others = Game().Dropped.Count;
        int coins = Game().Combat.CoinsCopper;
        Game().Sheet.CarryCoins(600);
        app.Online!.CutForTest();
        await Back();
        Check(Game().Combat.CoinsCopper == coins && !Game().Sheet.IsCarrying, $"coins on the pointer when the cable is pulled are in the purse, once ({Game().Combat.CoinsCopper - coins})");
        async Task DropCoins(bool answer)
        {
            Game().Settings.ConfirmDrop = false;
            Game().Sheet.CarryCoins(600);
            if (!Game().Sheet.DropOnGround()) throw new InvalidOperationException("no coins were dropped");
            if (answer) await app.Online!.CutAnswersForTest();
            else app.Online!.CutForTest();
            await Back();
        }
        await DropCoins(true);
        Check(Lying() == 1 && Game().Combat.CoinsCopper == coins - 600, $"coins dropped while the answer gets lost lie there once ({Lying()}, {Game().Combat.CoinsCopper - coins})");
        Game().PickUp(Game().DroppedThingForTest(Newest()));
        await app.Online!.CutAnswersForTest();
        await Back();
        Check(Lying() == 0 && Game().Combat.CoinsCopper == coins, $"picked up while the answer gets lost, they come once ({Lying()}, {Game().Combat.CoinsCopper - coins})");
        await DropCoins(false);
        Check(Lying() * 600 + Game().Combat.CoinsCopper == coins, $"dropped while the cable is pulled, they are in one place ({Lying()}, {Game().Combat.CoinsCopper - coins})");
        if (Lying() == 1)
        {
            Game().PickUp(Game().DroppedThingForTest(Newest()));
            await Until(() => Lying() == 0 && Game().Combat.CoinsCopper == coins, "the coins back", 5);
        }
        Game().Sheet.PutBack();

        // ---- a quest
        await app.TravelAsync(app.World!, "gfaydark", null);
        await Until(() => app.World?.Gameplay is { HasCreatures: true } && app.World.ZoneCode == "gfaydark", "the quest's zone", 60);
        await friend.EnterAsync(guest, "gfaydark", look, Beside());
        await Until(() => Game().OtherPlayers.Any(), "the second player", 10);
        var gallin = Game().Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Name.Contains("Gallin"));
        if (gallin != null)
        {
            var home = app.World!.Player!.GlobalPosition;
            foreach (bool whole in new[] { true, false })
            {
                gallin = Game().Content.Npcs.First(n => n.IsAlive && n.Name.Contains("Gallin"));
                app.World!.Player!.TeleportTo(new Vector3(gallin.WorldX + 2, gallin.WorldY + .1f, gallin.WorldZ));
                string meat = DroppedItems.FindId(SharkMeat)!;
                Pack().Hand = null; Array.Clear(Pack().Root.Slots);
                Pack().Grant(meat);
                await Wait(.5);
                long earlier = Game().Character.Experience;
                if (!Game().Hand(gallin, Game().ExchangesForTest(gallin).First(e => e.Wants.Contains(SharkMeat)))) throw new InvalidOperationException("the meat was not taken");
                // Once only the answer gets lost, and once the server hears nothing.
                if (whole) await app.Online!.CutAnswersForTest();
                else app.Online!.CutForTest();
                await Back();
                bool paid = Game().Character.Experience > earlier;
                Check(paid != whole ? false : paid ? Has(meat) == 0 && Pack().AllIds().Any() : Has(meat) == 1, $"a hand-in with the cable pulled {(whole ? "before the answer" : "at once")} ends with {(paid ? "the reward and no meat" : "the meat and no reward")}");
            }
            app.World!.Player!.TeleportTo(home);
            await Wait(.5);
        }
        else Check(false, "the quest character is there");

        gallin = Game().Content.Npcs.First(n => n.IsAlive && n.Name.Contains("Gallin"));
        app.World!.Player!.TeleportTo(new Vector3(gallin.WorldX + 2, gallin.WorldY + .1f, gallin.WorldZ));
        Pack().Hand = null; Array.Clear(Pack().Root.Slots);
        Pack().Grant(DroppedItems.FindId(SharkMeat)!);
        await Wait(.5);
        long knew = Game().Character.Experience;
        Game().Hand(gallin, Game().ExchangesForTest(gallin).First(e => e.Wants.Contains(SharkMeat)));
        await app.TravelAsync(app.World!, zone, null);
        await Until(() => app.World?.Gameplay is { HasCreatures: true } && app.World.ZoneCode == zone, "the first zone", 60);
        await Wait(1);
        Check(Game().Character.Experience > knew && Pack().AllIds().Any() && Has(DroppedItems.FindId(SharkMeat)!) == 0, "the reward follows somebody who walks into another zone right after a hand-in");
        await friend.EnterAsync(guest, zone, look, Beside());
        await Until(() => Game().OtherPlayers.Any(), "the second player", 10);

        // ---- the same with a zone change in the middle, as the game notes the character before the server lets them out of the old zone
        async Task Away()
        {
            await app.TravelAsync(app.World!, "gfaydark", null);
            await Until(() => app.World?.Gameplay is { HasCreatures: true } && app.World.ZoneCode == "gfaydark", "the other zone", 60);
            await Wait(1);
        }
        async Task Home()
        {
            await app.TravelAsync(app.World!, zone, null);
            await Until(() => app.World?.Gameplay is { HasCreatures: true } && app.World.ZoneCode == zone, "the first zone", 60);
            friend.Move(Beside());
            await Until(() => Game().OtherPlayers.Any(), "the second player", 10);
            await Wait(1);
        }
        int on = Lying();
        await Drop(plain[0]);
        await Until(() => Lying() == on + 1, "the thing on the ground", 5);
        await Wait(.3);
        Game().PickUp(Game().DroppedThingForTest(Newest()));
        await Away();
        int kept = Has(plain[0]);
        await Home();
        Check(Lying() + kept == on + 1 && Has(plain[0]) == kept, $"picked up on the way into another zone, it is there once ({Lying()} on the ground, {kept} in the bags)");
        Pack().Hand = null; Array.Clear(Pack().Root.Slots);
        Pack().Root.Slots[0] = new() { Id = plain[0] };
        Game().Sheet.UpdateBag();
        Game().SelectTarget(Game().OtherPlayers.Single());
        (trade, version, ends, theirs, got) = (0, 0, 0, false, "");
        Game().ChatInput("/trade");
        await Until(() => Pack().Offer != null && trade != 0, "a trade", 5);
        Game().Sheet.CellForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
        Game().Trading.GiveForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
        friend.Tell(Msg.TradeOffer, w => { w.Write(trade); w.Write(++serial); w.Write(300); w.WriteText("[]"); });
        await Until(() => version >= 2, "both offers", 5);
        await Wait(.3);
        purse = Game().Combat.CoinsCopper;
        Game().Trading.AcceptForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => theirs, "the first player's word", 5);
        friend.Tell(Msg.TradeAccept, w => { w.Write(trade); w.Write(++serial); w.Write(version); w.Write(true); });
        await Away();
        await Until(() => ends == 1, "the end of the trade", 5);
        bool traded = got.Contains(plain[0]);
        Check(traded ? Has(plain[0]) == 0 && Game().Combat.CoinsCopper == purse + 300 : Has(plain[0]) == 1 && Game().Combat.CoinsCopper == purse,
            $"a trade that ends while one walks into another zone: {(traded ? "both have what they got" : "nothing changed hands")} ({Has(plain[0])}, {Game().Combat.CoinsCopper - purse} copper)");
        await Home();

        // ---- the server crashes
        async Task CrashNow()
        {
            await crash();
            await Until(() => app.Reconnecting == null && !app.ChangingForTest && app.Online is { Connected: true } && app.World?.Gameplay is { HasCreatures: true }, "the player on the new server", 90);
            for (int tries = 0; ; tries++)
                try { if (friend.CanResume) await friend.ResumeAsync(); break; }
                catch (OnlineException) when (tries < 10) { await Wait(1); }
            await friend.EnterAsync(guest, zone, look, Beside());
            await Back();
        }
        await Wait(1);
        int before = Lying();
        await Drop(plain[2]);
        int ground = before + 1;
        await Until(() => Lying() == ground, "the thing on the ground", 5);
        await Wait(.2);
        await CrashNow();
        Check(Lying() == ground && Has(plain[2]) == 0, $"what lay on the ground when the server crashed lies there again, and nobody else has it ({Lying()} of {ground}, {Has(plain[2])} in the bags)");
        Game().PickUp(Game().DroppedThingForTest(Newest()));
        await Until(() => Has(plain[2]) == 1, "the thing in the bags", 5);
        await Wait(.05);
        await CrashNow();
        Check(Lying() == ground - 1 && Has(plain[2]) == 1, $"what was picked up before a crash is in the bags and not on the ground ({Lying()}, {Has(plain[2])})");

        // ---- part of a set that a creature keeps for somebody else
        if (zone == "gfaydark")
        {
            string who = GiveChecks.Collector(Game()).Npc.Id;
            SpawnedNpc Keeper() => Game().Content.Npcs.First(n => n.Id == who);
            int[] wants = GiveChecks.Collector(Game()).Offer.Wants;
            string part = GiveChecks.IdOf(wants[0]);
            string There() => $"{Keeper().Holding.Count(h => h == wants[0])} with the creature, {Has(part)} in the bags";
            async Task Lay()
            {
                Game().TrustForTest(Keeper());
                app.World!.Player!.TeleportTo(new Vector3(Keeper().WorldX + 2, Keeper().WorldY + .1f, Keeper().WorldZ));
                Array.Clear(Pack().Root.Slots);
                Pack().Root.Slots[0] = new() { Id = part };
                Game().Sheet.Open();
                Game().Sheet.UpdateBag();
                await Wait(.5);
                Game().Sheet.CellForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
                if (!Game().HandOver(Keeper()) || Has(part) != 0) throw new InvalidOperationException("the window did not take the item");
            }
            void Give() => Game().Giving.GiveForTest.EmitSignal(BaseButton.SignalName.Pressed);
            // The rest, from the friend, so that the creature is empty again.
            async Task Rest()
            {
                friend.Move(Beside());
                await Wait(.3);
                friend.Tell(Msg.QuestTrade, w =>
                {
                    w.Write(Keeper().Number);
                    w.Write((byte)(wants.Length - 1));
                    foreach (int item in wants[1..]) { w.Write(item); w.Write(0); }
                    w.Write(0);
                    new QuestVisitor { Level = 20, Hp = 100, MaxHp = 100, Standings = FactionTable.Ids.ToDictionary(f => f, _ => 500) }.Write(w);
                });
                await Until(() => Keeper().Holding.Count == 0, "the end of the set", 5);
            }

            await Lay();
            app.Online!.CutForTest();
            await Back();
            Check(Keeper().Holding.Count == 0 && Has(part) == 1, $"with the cable pulled while the window is open the item is back in the bags ({There()})");
            await Lay();
            Give();
            app.Online!.CutForTest();
            await Back();
            Check(Keeper().Holding.Count(h => h == wants[0]) + Has(part) == 1, $"given while the cable is pulled, it is there once ({There()})");
            if (Keeper().Holding.Count > 0) await Rest();
            await Lay();
            Give();
            await app.Online!.CutAnswersForTest();
            await Back();
            Check(Keeper().Holding.SequenceEqual([wants[0]]) && Has(part) == 0, $"given while the answer gets lost, the creature has it once ({There()})");
            await Rest();
            await Lay();
            Give();
            await Until(() => Keeper().Holding.Count == 1, "the creature to keep it", 5);
            await Wait(.05);
            await CrashNow();
            Check(Keeper().Holding.SequenceEqual([wants[0]]) && Has(part) == 0, $"what a creature held when the server crashed it still holds ({There()})");
            // The set is used up once, however the server ends.
            await Rest();
            await Wait(.05);
            await CrashNow();
            Check(Keeper().Holding.Count == 0 && Has(part) == 0, $"a set that was complete before a crash is not there again ({There()})");
            Game().Sheet.Close();
        }

        if (Game().Content.Npcs.FirstOrDefault(n => n.IsAlive && n is { IsRemote: true, Number: > 0 } && n.Def.IsAttackable && n.Def.Point is not { RespawnSeconds: < 300 }) is { } prey)
        {
            string slain = prey.Id;
            friend.Move(new((uint)Time.GetTicksMsec(), prey.WorldX + 1, prey.WorldY, prey.WorldZ, 0, (byte)AvatarAnimState.Idle, 80));
            await Wait(.3);
            friend.Tell(Msg.Hit, w => { w.Write(prey.Number); w.Write(1_000_000); w.Write(false); w.Write(false); w.Write(false); });
            await Until(() => !prey.IsAlive, "the death of a creature", 5);
            await Wait(1.3);
            await CrashNow();
            Check(Game().Content.Npcs.First(n => n.Id == slain).IsAlive == false, "a creature that was dead when the server crashed does not come back with its loot");
        }
        Game().Settings.ConfirmDrop = asks;
        Game().Sheet.Close();

        // ---- stalls
        server("expansions luclin");
        await Until(() => Expansions.Open == Expansions.Luclin, "word of the opened expansion", 10);
        await app.TravelAsync(app.World!, StallRow.Zone, null);
        await Until(() => app.World?.Gameplay is { HasCreatures: true } && app.World.ZoneCode == StallRow.Zone, "the Bazaar", 60);
        Check(await friend.EnterAsync(guest, StallRow.Zone, look, Beside()) == null, "both are in the Bazaar");
        await Until(() => Game().OtherPlayers.Any(), "the second player", 10);
        var bought = new List<string>();
        int soldCount = 0;
        bool opened = false;
        friend.Stalled += (kind, r) =>
        {
            if (kind == Msg.StallBought) bought.Add(r.ReadString());
            if (kind == Msg.StallSold) soldCount++;
            if (kind == Msg.StallOpen) opened = true;
        };
        ushort me = app.Online!.Id;
        Pack().Hand = null; Array.Clear(Pack().Root.Slots);
        Pack().Grant(DroppedItems.IdOf(Inventory.SatchelNumber));
        Pack().Satchels.Single().Slots[0] = new() { Id = plain[0] };
        Pack().Prices = new() { [plain[0]] = 1500 };
        Game().ChatInput("/trader");
        Game().Market!.TradeForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => Game().Market!.IsOpen, "the stall", 5);
        purse = Game().Combat.CoinsCopper;
        friend.Tell(Msg.StallBuy, w => { w.Write(me); new StallRow(plain[0], 0, 1, 1500).Write(w); });
        app.Online!.CutForTest();
        await Until(() => bought.Count == 1, "the second player's goods", 5);
        await Back();
        Check(bought[0] == "" ? Has(plain[0]) == 0 && Game().Combat.CoinsCopper == purse + 1500 : Has(plain[0]) == 1 && Game().Combat.CoinsCopper == purse,
            $"a sale while the seller's cable is pulled: {(bought[0] == "" ? "the goods are gone and paid for" : "nothing was sold")} ({Has(plain[0])} left, {Game().Combat.CoinsCopper - purse} copper)");
        Pack().Hand = null; Array.Clear(Pack().Root.Slots);
        friend.Move(Beside());
        await Wait(.3);
        friend.Tell(Msg.StallOpen, w => StallRow.WriteAll(w, [new(plain[1], 0, 1, 900)]));
        await Until(() => opened && Game().OtherPlayers.Single().Trades, "the second player's stall", 5);
        Game().ChatInput("/bazaar");
        await Until(() => Game().Market!.OffersForTest.Count == 1, "their goods in the window", 5);
        purse = Game().Combat.CoinsCopper;
        Game().Market!.BuyForTest(plain[1], 1)!.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => soldCount == 1, "the sale", 5);
        app.Online!.CutForTest();
        await Back();
        Check(Has(plain[1]) == 1 && Game().Combat.CoinsCopper == purse - 900 && Pack().Pledge == 0, $"a purchase while the buyer's cable is pulled is there once and paid once ({Has(plain[1])}, {Game().Combat.CoinsCopper - purse} copper)");
    }
}
