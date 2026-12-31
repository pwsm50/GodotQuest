using System.Text.Json.Nodes;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// A guild's points and the auctions of a raid on a server: CAMP_CHECK_ONLINE_ONLY=dkp with --zone permafrost, where Lady Vox is the boss.
/// The leader is a real game, a member and a raider without a guild are only connections. docs/reference/dkp.md.
/// </summary>
internal static class DkpChecks
{
    /// <summary>What the server tells one of the connections.</summary>
    private sealed class Ear
    {
        internal DkpView? Page;
        internal List<DkpLots> Lots = [];
        internal DkpSheet? Sheet;
        internal GuildMay May;
        internal string Offer = "", GuildOffer = "";
        internal readonly List<string> Heard = [];

        internal Ear(OnlineClient net)
        {
            net.Guilded += (kind, r) =>
            {
                switch (kind)
                {
                    case Msg.Guild: r.ReadString(); r.ReadByte(); r.ReadString(); May = (GuildMay)r.ReadUInt32(); break;
                    case Msg.GuildOffer: r.ReadString(); GuildOffer = r.ReadString(); break;
                    case Msg.GuildWord: Heard.Add(r.ReadString()); break;
                    case Msg.DkpPage: Page = r.ReadAs<DkpView>(); break;
                    case Msg.DkpLoot: Lots = r.ReadAs<List<DkpLots>>()!; break;
                    case Msg.DkpPeople: Sheet = r.ReadAs<DkpSheet>(); break;
                }
            };
            net.Partied += (kind, r) => { if (kind == Msg.PartyOffer) Offer = r.ReadString(); };
            net.Heard += (_, _, text, _) => Heard.Add(text);
        }
        internal bool Says(string text) => Heard.Any(h => h.Contains(text));
    }

    internal static async Task RunAsync(CampCheckApp app, OnlineClient friend, OnlineClient third, string friendId, string files, Func<Vector3, PlayerMove> At, Func<Func<Task>, Task> restart, Action<string> server,
        Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        const string guildName = "Bidders of Test";
        GameplaySession Game() => app.World!.Gameplay!;
        var game = Game();
        Ear second = new(friend), outsider = new(third);
        await Until(() => game.HasCreatures, "the server's creatures", 60);
        game.Character.DebugUnkillable = true;
        void Ask(OnlineClient who, DkpAct act, string text = "", Action<BinaryWriter>? more = null) => who.Tell(Msg.GuildAsk, w => { w.Write((byte)GuildAct.Dkp); w.Write(text); w.Write((byte)act); more?.Invoke(w); });
        Action<BinaryWriter> Two(int a, int b) => w => { w.Write(a); w.Write(b); };
        void Press(Control? button) => button!.EmitSignal(BaseButton.SignalName.Pressed);
        void Type(LineEdit field, string text) { field.Text = text; field.EmitSignal(LineEdit.SignalName.TextChanged, text); }
        async Task Refused(OnlineClient who, Ear ear, string why, Action ask) { ear.Heard.Clear(); ask(); await Until(() => ear.Says(why), "the refusal: " + why, 5); }
        int Balance(string name) => game.GuildPanel.PointsForTest!.People.Find(p => p.Name == name)!.Balance;
        static DkpView Page(GameplaySession of) => of.GuildPanel.PointsForTest!;
        bool Shown(string text) => game.Chat.Texts.Any(t => t.Contains(text));

        // A guild from before there were points.
        var old = System.Text.Json.JsonSerializer.Deserialize<Guild>("""{"Name":"Old","KnowsRaids":true,"Ranks":[{"Id":1,"May":2047},{"Id":2,"May":4095},{"Id":3,"May":4031},{"Id":4,"May":3}]}""")!;
        old.Complete();
        Check(old.Ranks[1].May.HasFlag(GuildMay.Dkp | GuildMay.DkpRules) && old.Ranks[2].May.HasFlag(GuildMay.Dkp) && !old.Ranks[2].May.HasFlag(GuildMay.DkpRules) && !old.Ranks[3].May.HasFlag(GuildMay.Dkp), "the officers of an older guild may keep points");

        // The guild and the raid.
        game.ChatInput("/raidcreate");
        await Until(() => game.Parties.RaidLeader == game.Character, "the raid", 5);
        game.ChatInput("/raidloot dkp");
        await Until(() => Shown("who is in a guild"), "the refusal without a guild", 5);
        game.ChatInput("/guildcreate " + guildName);
        await Until(() => game.GuildName == guildName, "the guild", 5);
        game.ChatInput("/guildinvite Second");
        await Until(() => second.GuildOffer != "", "the invitation", 5);
        friend.Tell(Msg.GuildAnswer, w => w.Write(true));
        await Until(() => second.May != 0, "the new member", 5);
        foreach (var (net, ear, name) in new[] { (friend, second, "Second"), (third, outsider, "Third") })
        {
            game.ChatInput("/raidinvite " + name);
            await Until(() => ear.Offer != "", "the raid's invitation", 5);
            net.Tell(Msg.PartyAnswer, w => w.Write(true));
            await Until(() => game.Parties.Raiders.Any(p => p.Name == name), name + " in the raid", 5);
        }
        game.ChatInput("/raidloot dkp");
        await Until(() => game.Parties.Mode == RaidLoot.Dkp, "loot by points", 5);
        Check(true, "a raid leader in a guild sets the loot to DKP");

        // The award for being there.
        game.GuildPanel.Open(GuildTab.Dkp);
        await Until(() => game.GuildPanel.PointsForTest != null, "the page", 5);
        game.ChatInput("/dkp award");
        await Until(() => game.Awards.SheetForTest is { Parts.Count: 1 }, "the list of the raid", 5);
        var people = game.Awards.SheetForTest!.Parts[0].People;
        Check(people.Count == 3 && people.All(p => p.Raids) && people.Single(p => !p.Member).Name == "Third" && game.Awards.TickedForTest.Order().SequenceEqual(["Firsty", "Second"]), "everybody in the raid is in the list and ticked, but only members can get points");
        Type(game.Awards.AmountForTest, "50");
        await Picture("dkp-1-award", .4);
        Press(game.Awards.GiveForTest);
        await Until(() => Balance("Firsty") == 50 && Balance("Second") == 50, "the points", 5);
        Check(second.Says("You earn 50 DKP"), "one button gives them all their points, and tells them");
        game.Awards.Close();

        // What a member may see and do.
        Ask(friend, DkpAct.Watch, "", w => w.Write(true));
        await Until(() => second.Page != null, "the member's page", 5);
        Check(second.Page is { Keeps: false, Changes: false, People.Count: 2 } && second.Page.History.Single() is { Change: 50, Balance: 50 } && second.Page.People.All(p => p is { Lately: 100, Longer: 100 }), "a member sees everybody's points, and where their own come from");
        await Refused(friend, second, "may not keep", () => Ask(friend, DkpAct.Award, "Mine", w => { w.Write(0); w.Write(900); w.Write((ushort)1); w.Write("Second"); }));
        await Refused(friend, second, "may not keep", () => Ask(friend, DkpAct.Adjust, "Second", w => { w.Write(900); w.Write("Mine"); }));
        await Refused(friend, second, "may not keep", () => Ask(friend, DkpAct.Sheet, "", w => w.Write(true)));
        await Refused(friend, second, "may not change the rules", () => Ask(friend, DkpAct.Rules, "", w => w.WriteAs(new DkpRules { Open = false })));
        await Refused(friend, second, "may not change the rules", () => Ask(friend, DkpAct.Tracker, "Second"));
        game.GuildPanel.ChoosePoints("Firsty", DkpPart.Rules);
        Press(game.GuildPanel.OpenPointsForTest);
        await Picture("dkp-2-rules", .4);
        Press(game.GuildPanel.SaveRulesForTest);
        await Until(() => second.Page is { People.Count: 1 }, "the hidden points", 5);
        Ask(friend, DkpAct.Watch, "Firsty", w => w.Write(true));
        await Wait(.5);
        Check(second.Page is { Who: "Second", Rules.Open: false } hidden && hidden.People.Single().Name == "Second" && hidden.Raids.All(r => r.Deeds.All(d => d.Names.Count == 0)), "with hidden points a member sees only their own, whatever their game asks for");

        // A boss dies, and its loot is up for bids.
        void Hit(SpawnedNpc npc)
        {
            friend.Move(At(new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ)));
            friend.Tell(Msg.Hit, w => { w.Write(npc.Number); w.Write(5_000_000); w.Write(false); w.Write(false); w.Write(false); });
        }
        var boss = game.Content.Npcs.First(n => n.IsAlive && n.Def.IsRaidBoss);
        game.GuildPanel.Close();
        Hit(boss);
        await Until(() => !boss.IsAlive, "the death of " + boss.Name, 20);
        await Wait(1);
        await Until(() => game.Awards.Visible && game.Awards.TickedForTest.Contains("Second"), "the window for the boss", 5);
        Check(!second.Says("/dkp award"), "the window for the boss comes up by itself for whoever keeps the points, and nothing is given yet");
        game.Awards.Close();
        await Until(() => game.LootPanel.LotsForTest.Count == 1 && second.Lots.Count == 1 && outsider.Lots.Count == 1, "the items", 5);
        var lots = game.LootPanel.LotsForTest[0].All;
        GD.Print($"ONLINE      {boss.Name} leaves {string.Join(", ", lots.Select(l => l.Item))}");
        Check(game.LootPanel.Visible && lots.Count >= 2 && lots.All(l => l.From == boss.Name && l.LeftMs > 100_000), "the loot window opens with the boss's items and a clock of two minutes");
        Check(game.Loot.Pending.All(c => c.Drops.Count == 0) && (boss.LootIsOthers || !boss.KillCredited) && !Shown("You loot"), "nobody has looted them");
        Check(second.Lots[0] is { Keeps: false, Balance: 50 } && second.Lots[0].All.All(l => l is { MayBid: true, People.Count: 0 }) && outsider.Lots[0].All.All(l => l is { MayBid: false, Raided: true }), "members may bid, and a raider without the guild only looks on");
        int one = lots[0].Id, two = lots[1].Id;
        await Refused(friend, second, "only 50 DKP", () => Ask(friend, DkpAct.Bid, "", Two(one, 51)));
        await Refused(friend, second, "lowest bid is 1", () => Ask(friend, DkpAct.Bid, "", Two(one, 0)));
        await Refused(friend, second, "may not keep", () => Ask(friend, DkpAct.Give, "Second", Two(one, 1)));
        await Refused(third, outsider, "not in a guild", () => Ask(third, DkpAct.Bid, "", Two(one, 5)));
        Ask(friend, DkpAct.Bid, "", Two(one, 30));
        await Until(() => game.LootPanel.LotsForTest[0].All[0].Bids.Any(b => b is { Name: "Second", Amount: 30, Balance: 50 }), "the bid as it comes in", 5);
        Type((LineEdit)game.LootPanel.BidPartForTest(one, "Offer")!, "20");
        Ask(friend, DkpAct.Bid, "", Two(two, 12));
        await Until(() => game.LootPanel.LotsForTest[0].All[1].Bids.Count == 1, "another bid", 5);
        Check(((LineEdit)game.LootPanel.BidPartForTest(one, "Offer")!).Text == "20", "a bid of somebody else does not take away what the player types");
        Press(game.LootPanel.BidPartForTest(one, "Bid"));
        await Until(() => game.LootPanel.LotsForTest[0].All[0].Bids.Count == 2, "the player's own bid", 5);
        Check(second.Lots[0].All.All(l => l.Bids.Count == 0) && second.Lots[0].All[0].Mine == 30, "a member sees their own bid and nobody else's");
        await Picture("dkp-3-bidding", .4);
        game.Online!.Tell(Msg.GuildAsk, w => { w.Write((byte)GuildAct.Dkp); w.Write("Second"); w.Write((byte)DkpAct.Give); w.Write(one); w.Write(30); });
        await Until(() => Shown("Bidding is not over yet"), "the refusal while others still bid", 5);
        Press(game.LootPanel.BidPartForTest(one, "Close"));
        await Until(() => game.LootPanel.LotsForTest[0].All[0].LeftMs == 0, "the end of bidding", 5);
        await Refused(friend, second, "Bidding on that is over", () => Ask(friend, DkpAct.Bid, "", Two(one, 40)));
        Check(Shown("Second bids the most: 30 DKP") && !second.Says("bids the most"), "only the one who decides hears who is ahead");
        await Picture("dkp-4-decide", .4);
        string won = lots[0].Item, ledger = Path.Combine(files, "ledgers", friendId + ".json");
        // The coins of the boss are in it already.
        int Dues() => File.Exists(ledger) ? JsonNode.Parse(File.ReadAllText(ledger))!["Last"]!.GetValue<int>() : 0;
        int coins = Dues();
        Check(coins <= 1, "nothing is given before somebody confirms it");
        second.Heard.Clear();
        outsider.Heard.Clear();
        Press(game.LootPanel.BidPartForTest(one, "Give"));
        await Until(() => second.Says("Second gets") && outsider.Says("Second gets"), "the winner", 5);
        await Until(() => Dues() == coins + 1, "the item on its way", 5);
        Check(second.Says("for 30 DKP") && !outsider.Says("30 DKP"), "the winner gets it, and with hidden points others hear no price");

        // The second item goes to somebody who did not bid, at another price.
        Press(game.LootPanel.BidPartForTest(two, "Close"));
        await Until(() => game.LootPanel.LotsForTest[0].All[0] is { LeftMs: 0 } l && l.Id == two, "the end of the second", 5);
        int before = game.Character.Inventory.AllIds().Count(i => i == lots[1].Item);
        var winner = (Dropdown)game.LootPanel.BidPartForTest(two, "Winner")!;
        int self = Enumerable.Range(0, winner.ItemCount).First(i => winner.GetItemText(i).StartsWith("Firsty"));
        winner.EmitSignal(OptionButton.SignalName.ItemSelected, self);
        await Wait(.1);
        Type((LineEdit)game.LootPanel.BidPartForTest(two, "Price")!, "5");
        Press(game.LootPanel.BidPartForTest(two, "Give"));
        await Until(() => game.Character.Inventory.AllIds().Count(i => i == lots[1].Item) == before + 1, "the item in the bags", 10);
        Check(true, "whoever decides may choose somebody else and another price, and the item is in their bags");

        // What nobody wants is there for everybody.
        // Rows out of view have no buttons, so these are closed without them.
        foreach (var lot in lots.Skip(2)) Ask(game.Online!, DkpAct.Close, "", Two(lot.Id, 0));
        if (lots.Count > 2)
        {
            await Until(() => game.LootPanel.LotsForTest[0].All.All(l => l.LeftMs == 0), "the end of the others", 5);
            Press(game.LootPanel.BidPartForTest(0, "Unwanted"));
            await Until(() => game.LootPanel.LotsForTest.Count == 0 && game.Loot.Free.Any(c => c.Drops.Any(d => lots.Skip(2).Any(l => l.Item == d.Id))), "the free items", 5);
            Check(game.Loot.Free.Sum(c => c.Drops.Count) >= lots.Count - 2, "what nobody wants lies on the corpse for everybody");
        }

        // The award for the boss, first without the member, who then is added.
        game.GuildPanel.Open(GuildTab.Dkp);
        game.Awards.Open(null);
        await Until(() => game.Awards.SheetForTest is { Parts.Count: 2 }, "the boss in the list", 5);
        int kill = game.Awards.SheetForTest!.Parts[1].Kill;
        game.Awards.Choose(kill, 0);
        game.Awards.Tick("Second");
        // The leader counts only if the server looked at the fight before the boss was dead.
        if (!game.Awards.TickedForTest.Contains("Firsty")) game.Awards.Tick("Firsty");
        Type(game.Awards.AmountForTest, "15");
        await Picture("dkp-5-boss", .4);
        Press(game.Awards.GiveForTest);
        await Until(() => game.Awards.SheetForTest!.Parts[1].Entry != 0, "the boss's award", 5);
        await Until(() => Balance("Firsty") == 60 && Balance("Second") == 20, "the balances", 5);
        Check(true, "each boss has its own list and amount");
        await Wait(1.6);
        game.Awards.Tick("Second");
        Press(game.Awards.GiveForTest);
        await Until(() => Balance("Second") == 35 && Balance("Firsty") == 60, "the added member", 5);
        Check(game.GuildPanel.PointsForTest!.People.All(p => p.Lately == 100), "an award can be changed later, and counts as part of the raid");
        game.Awards.Close();

        // Changes by hand, a price that was wrong, and an entry that is taken back.
        game.GuildPanel.ChoosePoints("Second");
        await Until(() => game.GuildPanel.PointsForTest!.Who == "Second", "the member's history", 5);
        Type(game.GuildPanel.ChangeForTest, "-10");
        Type(game.GuildPanel.ReasonForTest, "Slept through the pull");
        Press(game.GuildPanel.AdjustForTest);
        await Until(() => Balance("Second") == 25, "the adjustment", 5);
        await Picture("dkp-6-history", .4);
        int sale = game.GuildPanel.PointsForTest!.Raids.SelectMany(r => r.Deeds).First(d => d.Winner == "Second").Id;
        game.GuildPanel.ChoosePoints("Second", DkpPart.Raids);
        game.GuildPanel.ChooseDeed(sale);
        Type(game.GuildPanel.PriceForTest, "25");
        await Picture("dkp-7-raids", .4);
        Press(game.GuildPanel.SavePriceForTest);
        await Until(() => Balance("Second") == 30, "the lower price", 5);
        Press(game.GuildPanel.TakeBackForTest);
        await Until(() => Balance("Second") == 55, "the price given back", 5);
        Press(game.GuildPanel.TakeBackForTest);
        await Until(() => Balance("Second") == 30, "the price again", 5);
        Check(true, "leadership corrects amounts, prices and mistakes, and everything adds up");
        await Until(() => second.Page!.People.Single().Balance == 30 && second.Page.History.Count == 4, "the member's own history", 5);
        Check(second.Page!.History.Select(l => l.Change).SequenceEqual([-10, 15, -25, 50]) || second.Page.History.Sum(l => l.Change) == 30, "the member sees each gain and loss");

        // One member keeps the points without a rank for it. All loot is up for bids now, and bidding waits.
        game.GuildPanel.ChoosePoints("Second");
        await Until(() => game.GuildPanel.PointsForTest!.Who == "Second", "the member again", 5);
        Press(game.GuildPanel.TrackerForTest);
        await Until(() => second.May.HasFlag(GuildMay.Dkp) && second.Page is { Keeps: true, Changes: false, People.Count: 2 }, "the tracker", 5);
        await Refused(friend, second, "may not change the rules", () => Ask(friend, DkpAct.Tracker, "Second"));
        Ask(game.Online!, DkpAct.Rules, "", w => w.WriteAs(new DkpRules { Starts = false, Scope = DkpScope.Everything, Seconds = 10 }));
        await Until(() => second.Page!.Rules is { Starts: false, Scope: DkpScope.Everything }, "the new rules", 5);
        game.GuildPanel.Close();
        for (int tries = 0; tries < 25 && second.Lots.Sum(g => g.All.Count) == 0; tries++)
        {
            if (game.Content.Npcs.Where(n => n is { IsRemote: true, IsAlive: true } && n.Def.IsAttackable && n.Def.Kind == NpcKind.Mob).MinBy(n => n.Id) is not { } prey) break;
            Hit(prey);
            await Until(() => !prey.IsAlive, "the death of " + prey.Name, 10);
            await Wait(.5);
        }
        var waiting = second.Lots.Single().All[0];
        Check(waiting.LeftMs == -1 && second.Lots[0].Keeps, "ordinary loot can be up for bids too, and bidding can wait");
        await Refused(friend, second, "has not begun", () => Ask(friend, DkpAct.Bid, "", Two(waiting.Id, 3)));
        Ask(friend, DkpAct.Start, "", Two(waiting.Id, 10));
        await Until(() => second.Lots[0].All[0].LeftMs > 0, "the start", 5);
        Ask(friend, DkpAct.Bid, "", Two(waiting.Id, 3));
        await Until(() => second.Lots[0].All.Find(l => l.Id == waiting.Id) is { LeftMs: 0, Bids.Count: 1 }, "the end by the clock", 15);
        Check(second.Says("bids the most: 3 DKP"), "the tracker starts bidding, and the clock ends it");

        // Points for a boss go out by themselves, also to a member who has lost the connection in the fight.
        await Refused(friend, second, "may not change the rules", () => Ask(friend, DkpAct.Boss, "permafrost", w => { w.Write(false); w.Write(-1); w.Write((ushort)1); w.Write(boss.Name); }));
        game.GuildPanel.Open(GuildTab.Dkp);
        game.GuildPanel.ChooseBossZone("permafrost");
        await Until(() => game.GuildPanel.BossAmountForTest("Lady Vox") != null, "the bosses of the zone", 20);
        Press(game.GuildPanel.AutoForTest);
        void Amount(string text) { var field = game.GuildPanel.BossAmountForTest("Lady Vox")!; field.GrabFocus(); Type(field, text); field.ReleaseFocus(); }
        Amount("20");
        await Until(() => Page(game) is { Rules.Auto: true } p && p.Bosses.GetValueOrDefault("permafrost/lady vox") is { Amount: 20, Skips: false }, "the settled boss", 5);
        async Task Again()
        {
            app.Online!.Tell(Msg.Repop, _ => { });
            await Until(() => game.Content.Npcs.Any(n => n.IsAlive && n.Name == "Lady Vox"), "the boss once more", 10);
            boss = game.Content.Npcs.First(n => n.IsAlive && n.Name == "Lady Vox");
        }
        void Strike(OnlineClient net, int damage) => net.Tell(Msg.Hit, w => { w.Write(boss.Number); w.Write(damage); w.Write(false); w.Write(false); w.Write(false); });
        server("debug Paula");
        await Until(() => app.Online!.MayDebug, "word of the debug tools", 5);
        await Again();
        Press(game.GuildPanel.NoBossesForTest);
        await Until(() => Page(game).Bosses.GetValueOrDefault("permafrost/lady vox")?.Skips == true, "the boss that does not count", 5);
        Hit(boss);
        await Until(() => !boss.IsAlive, "its death", 20);
        await Wait(1);
        Check(Balance("Firsty") == 60 && Balance("Second") == 30 && !game.Awards.Visible, "a boss that does not count gives nothing and asks nothing");
        Press(game.GuildPanel.AllBossesForTest);
        await Until(() => Page(game).Bosses.GetValueOrDefault("permafrost/lady vox") is { Skips: false, Amount: 20 }, "the boss that counts again", 5);
        await Again();
        friend.Move(At(new Vector3(boss.WorldX, boss.WorldY, boss.WorldZ)));
        Strike(friend, 5);
        Strike(third, 5);
        await Wait(1);
        friend.Close();
        await Until(() => !game.OtherPlayers.Any(p => p.Name == "Second"), "the end of the member's connection", 30);
        await Wait(1.5);
        third.Move(At(new Vector3(boss.WorldX, boss.WorldY, boss.WorldZ)));
        Strike(third, 5_000_000);
        await Until(() => !boss.IsAlive, "the boss's death", 20);
        await Until(() => Balance("Second") == 50, "the points of the one who is gone", 5);
        await Wait(.5);
        Check(!game.Awards.Visible && Page(game).Raids.SelectMany(r => r.Deeds).Count(d => d is { By: "", Amount: 20 }) == 1, "with the switch on whoever took part gets the points at once, also after losing the connection");
        int mine = Balance("Firsty");
        server("debug Paula");
        await Until(() => !app.Online!.MayDebug, "the end of the debug tools", 5);
        game.GuildPanel.Close();

        // The server stops after it wrote down who gets it, and before it has sent it.
        int due = JsonNode.Parse(File.ReadAllText(ledger))!["Last"]!.GetValue<int>();
        string relic = DroppedItems.FindId(Relic.Number)!, own = Path.GetFileNameWithoutExtension(Directory.GetFiles(Path.Combine(files, "characters"), "*.json").First(f => File.ReadAllText(f).Contains("Firsty"))), lore = ItemDatabase.All.First(i => i.IsLore && !i.IsMythical && !Relic.Is(i.Id)).Id;
        string bound = ItemDatabase.All.First(i => i is { InWorld: true, IsNoDrop: true, IsLore: false, IsNoRent: false, BagSlots: 0, StackLimit: <= 1, IsMythical: false }).Id;
        string book = Path.Combine(files, $"dkp-{guildName}.json");
        await restart(() =>
        {
            var stored = JsonNode.Parse(File.ReadAllText(book))!;
            var lot = stored["Lots"]!.AsArray().First(l => l!["Id"]!.GetValue<int>() == waiting.Id)!;
            (lot["Sold"], lot["Due"]) = (friendId, due + 1);
            // Two of an item that a player may have once, and the one breastplate.
            foreach (var (id, item) in new[] { (9001, lore), (9002, lore), (9003, relic), (9004, bound) })
            {
                var more = lot.DeepClone();
                (more["Id"], more["Item"], more["Sold"], more["Due"], more["Closed"], more["Bids"]) = (id, item, "", 0, true, new JsonObject());
                more["People"] = new JsonArray(friendId, own);
                stored["Lots"]!.AsArray().Add(more);
            }
            File.WriteAllText(book, stored.ToJsonString());
            return Task.CompletedTask;
        });
        await Until(() => app.Reconnecting == null && !app.ChangingForTest && app.Online is { Connected: true } && app.World?.Gameplay is { HasCreatures: true, Online: not null, Reckoned: true }, "the way back", 150);
        game = Game();
        Check(JsonNode.Parse(File.ReadAllText(ledger))!["Last"]!.GetValue<int>() == due + 1 && !File.ReadAllText(book).Contains($"\"Sold\":\"{friendId}\""), "after a crash in that moment the winner still gets it, once");
        game.GuildPanel.Open(GuildTab.Dkp);
        await Until(() => game.GuildPanel.PointsForTest != null, "the page after the restart", 10);
        Check(Balance("Firsty") == mine && Balance("Second") == 50, "and all points are still there");

        // Only one of a Lore item for each player, and the winner may be offline.
        void Give(int lot, string name) => Ask(game.Online!, DkpAct.Give, name, Two(lot, 0));
        int Own(string item) => game.Character.Inventory.AllIds().Count(i => i == item);
        Give(9001, "Firsty");
        await Until(() => Own(lore) == 1, "the Lore item", 10);
        Give(9002, "Firsty");
        await Until(() => Shown("can only have one"), "the refusal of a second", 5);
        // What is No Drop reaches its winner too, but nobody else after that.
        Give(9004, "Firsty");
        await Until(() => Own(bound) == 1, "the No Drop item", 10);
        string goods = System.Text.Json.JsonSerializer.Serialize(new InventoryItem { Id = bound, Count = 1 });
        var earned = new Earnings();
        earned.Hear(0, Wire.Pack(Msg.Dropped, w => { w.Write((byte)DropNews.Won); GameplaySession.WriteDropped(w, new InventoryItem { Id = bound, Count = 1 }, 0); }), null);
        Check(earned.UseItem(bound, 1) == 0, "a No Drop item that was won is in the bags, and the server knows where it comes from");
        int lying = game.DroppedCountForTest;
        game.Online!.Tell(Msg.LayDown, w => { var at = game.PlayerForTest; w.Write(at.X); w.Write(at.Y); w.Write(at.Z); GameplaySession.WriteDropped(w, new InventoryItem { Id = bound, Count = 1 }, 0); });
        await Wait(1);
        earned.Hear(0, Wire.Pack(Msg.Dropped, w => { w.Write((byte)DropNews.Yours); GameplaySession.WriteDropped(w, new InventoryItem { Id = bound, Count = 1 }, 0); }), null);
        Check(game.DroppedCountForTest == lying && GameplaySession.ReadDropped(goods) == null && GameplaySession.ReadGoods($"[{goods}]").Count == 0 && earned.UseItem(bound, 1) == 1, "it still can't lie on the ground, be picked up or be traded");
        int last = Dues();
        Give(9002, "Second");
        await Until(() => Dues() == last + 1, "the item for a player who is away", 5);
        Check(Own(lore) == 1, "nobody gets a second Lore item, and a winner who has left finds it later");
        Give(9003, "Firsty");
        await Until(() => Own(relic) == 1 && game.Online!.Looted.ContainsKey(Relic.Number), "the Sleeper's breastplate", 10);
        Check(game.Online!.Looted[Relic.Number].Name == "Firsty", "the one breastplate can be won too, and counts as given");
        await Until(() => !File.ReadAllText(book).Contains("\"Id\":900"), "the empty list", 5);
    }
}
