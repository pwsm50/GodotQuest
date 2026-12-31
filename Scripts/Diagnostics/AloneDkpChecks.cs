using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>A guild of test players and its points in a private world: CAMP_CHECK_FEEL_ONLY=dkp with --zone permafrost. docs/reference/dkp.md.</summary>
internal static class AloneDkpChecks
{
    internal static async Task<bool> Run(CampCheckApp app, Func<string, double, Task> picture)
    {
        bool passed = true;
        void Check(bool ok, string message) { GD.Print($"DKP {(ok ? "ok" : "FAIL")}: {message}"); passed &= ok; }
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        GameplaySession Game() => app.World!.Gameplay!;
        async Task Until(Func<bool> done, string what, double seconds)
        {
            ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000);
            while (!done())
            {
                if (Time.GetTicksMsec() > end) throw new TimeoutException("waited in vain for " + what + "; " + string.Join(" | ", Game().Chat.Texts.TakeLast(6)));
                await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        void Press(Control? button) => button!.EmitSignal(BaseButton.SignalName.Pressed);
        void Type(LineEdit field, string text) { field.Text = text; field.EmitSignal(LineEdit.SignalName.TextChanged, text); }
        void Enter(LineEdit field, string text) { field.GrabFocus(); Type(field, text); field.ReleaseFocus(); }
        bool Shown(string text) => Game().Chat.Texts.Any(t => t.Contains(text));
        string me = Game().Character.Name;
        List<string> Bots() => Game().TestPlayers.Select(b => b.State.Name).Order().ToList();
        DkpView Page() => Game().GuildPanel.PointsForTest!;
        int Balance(string name) => Page().People.Find(p => p.Name == name)!.Balance;
        async Task Kill(SpawnedNpc npc)
        {
            var game = Game();
            game.Combat.DamageMob(game.MobOf(npc)!, 5_000_000, "test");
            await Until(() => !npc.IsAlive, "the death of " + npc.Name, 10);
        }
        SpawnedNpc Summon()
        {
            var mob = MobCatalog.Catalog.Mobs.First(m => m.Name == "Lady Vox");
            var near = Game().SpotForTest;
            var def = mob.Make(Random.Shared);
            def.Id = $"debug_{Guid.NewGuid():N}";
            (def.OffsetX, def.OffsetZ, def.GroundHintY) = (near.X + 12 - Game().Content.OriginX, near.Z - Game().Content.OriginZ, near.Y);
            return Game().SpawnForTest(def);
        }

        Game().Character.DebugUnkillable = true;
        await Wait(.5);
        // Without a guild.
        Game().ChatInput("/raidcreate");
        Game().ChatInput("/raidloot dkp");
        Check(Game().Parties.Mode != RaidLoot.Dkp, "no DKP without a guild");
        Game().ChatInput("/raiddisband");
        Game().ChatInput("/leave");

        Game().ChatInput("/testguild");
        await Until(() => Game().GuildName == "Test Guild", "the test guild", 5);
        Game().GuildPanel.Open(GuildTab.Members);
        await Until(() => Game().GuildPanel.ViewForTest?.Members.Count == 24, "its members", 5);
        var members = Game().GuildPanel.ViewForTest!.Members.Select(m => m.Name).Where(n => n != me).Order().ToList();
        await picture("dkp-alone-1-guild", .4);
        Game().GuildPanel.Open(GuildTab.Dkp);
        await Until(() => Game().GuildPanel.PointsForTest != null, "the points", 5);
        Check(members.Count == 23 && Page() is { Keeps: true, Changes: true, People.Count: 24 } && Page().People.All(p => p.Balance >= 100) && Balance(me) == 500, "one command makes a guild of 23 test players, all with points");
        Game().ChatInput("/testguild");
        await Until(() => Shown("23 test players already"), "the answer the second time", 5);
        Game().GuildPanel.Close();

        Game().ChatInput("/summonraid");
        await Until(() => Game().TestPlayers.Count() == 23, "the raid", 5);
        var raid = Game().Parties;
        Check(Bots().SequenceEqual(members) && raid.RaidLeader == Game().Character && raid.Raiders.Count() == 24 && raid.Own!.Leader == Game().Character && raid.Own.Members.Count == 6 && !Game().Invitation.Visible, "a summoned raid is that same guild, with the player in it as its leader");
        Game().ChatInput("/summonraid");
        await Wait(.5);
        Check(Bots().SequenceEqual(members) && raid.RaidLeader == Game().Character && raid.Raiders.Count() == 24, "and so it is the next time");
        await Until(() => Game().GuildPanel.ViewForTest!.Members.Count == 24, "the guild", 5);

        Game().ChatInput("/raidloot dkp");
        await Until(() => raid.Mode == RaidLoot.Dkp, "loot by points", 5);
        // Which bosses count.
        Game().GuildPanel.Open(GuildTab.Dkp);
        Game().GuildPanel.ChooseBossZone("permafrost");
        await Until(() => Game().GuildPanel.BossForTest("Lady Vox") != null, "the bosses of the zone", 20);
        var zones = Game().GuildPanel.BossZonesForTest;
        GD.Print($"DKP {zones.Count} zones with bosses: {string.Join(", ", zones.Select(z => $"{z} {BossBook.In(z).Count}"))}");
        Check(zones.Contains("fearplane") && zones.Contains("soldungb") && zones.Count == zones.Distinct().Count(), "every zone with bosses can be chosen");
        Enter(Game().GuildPanel.PerBossForTest, "15");
        await Until(() => Page().Rules.PerBoss == 15, "the usual amount", 5);
        await picture("dkp-alone-2-bosses", .4);

        Game().GuildPanel.Close();
        // What is No Drop reaches whoever wins it, the player and a test player alike.
        string bound = ItemDatabase.All.First(i => i is { InWorld: true, IsNoDrop: true, IsLore: false, IsNoRent: false, BagSlots: 0, StackLimit: <= 1, IsMythical: false }).Id;
        var roll = Game().Loot.Roll;
        Game().Loot.Roll = _ => new(0, [new() { Id = bound, Count = 1 }, new() { Id = bound, Count = 1 }]);
        Game().Loot.Kill(Game().Content.Npcs.First(n => n.IsAlive && n.Def is { Kind: NpcKind.Mob, IsRaidBoss: false }));
        Game().Loot.Roll = roll;
        await Until(() => Game().LootPanel.LotsForTest is [{ All.Count: 2 }], "the No Drop items", 5);
        string friend = Game().TestPlayers.First().State.Name;
        foreach (string winner in new[] { me, friend })
        {
            int id = Game().LootPanel.LotsForTest[0].All[0].Id;
            Press(Game().LootPanel.BidPartForTest(id, "Close"));
            await Until(() => Game().LootPanel.LotsForTest[0].All.Find(l => l.Id == id) is { LeftMs: 0 }, "the end of bidding for it", 5);
            var who = (Dropdown)Game().LootPanel.BidPartForTest(id, "Winner")!;
            who.EmitSignal(OptionButton.SignalName.ItemSelected, Enumerable.Range(0, who.ItemCount).First(i => who.GetItemText(i).StartsWith(winner)));
            await Wait(.1);
            Type((LineEdit)Game().LootPanel.BidPartForTest(id, "Price")!, "0");
            Press(Game().LootPanel.BidPartForTest(id, "Give"));
            await Until(() => Game().LootPanel.LotsForTest.All(g => g.All.All(l => l.Id != id)), "its new owner", 5);
        }
        await Wait(.5);
        Check(Game().Character.Inventory.AllIds().Count(i => i == bound) == 1 && Game().TestPlayers.First().State.Inventory.AllIds().Contains(bound), "No Drop items reach whoever wins them");

        // By hand: the window comes up by itself.
        var boss = Summon();
        await Wait(.3);
        Game().Combat.DamageMob(Game().MobOf(boss)!, 5, "test");
        await Wait(1);
        Bot dead = new(Game().TestPlayers.First().State.Name);
        Game().TestPlayers.First().State.Die();
        await Wait(.6);
        await Kill(boss);
        await Until(() => Game().Awards.Visible && Game().Awards.TickedForTest.Count == 24, "the window for the boss", 5);
        Check(Game().Awards.TickedForTest.Contains(dead.Name) && Game().Awards.AmountForTest.Text == "15" && Balance(me) == 500, "the window comes up after the kill, with the dead one ticked too and nothing given yet");
        Check(Game().LootPanel.Visible && Game().LootPanel.LotsForTest is [{ All.Count: > 0 }] && Game().Loot.Pending.All(c => c.Drops.Count == 0), "the loot is up for bids");
        await picture("dkp-alone-3-window", .4);
        Press(Game().Awards.GiveForTest);
        await Until(() => !Game().Awards.Visible, "the window to close by itself", 5);
        Game().GuildPanel.Open(GuildTab.Dkp);
        await Until(() => Balance(me) == 515, "the points for the boss", 5);
        Check(true, "one button gives the points, and the window closes");
        Game().GuildPanel.Close();

        // Test players bid, and the player decides.
        var lot = Game().LootPanel.LotsForTest[0].All[0];
        await Until(() => Game().LootPanel.LotsForTest[0].All.Any(l => l.Bids.Count > 0), "a bid of a test player", 40);
        await picture("dkp-alone-4-bids", .4);
        Type((LineEdit)Game().LootPanel.BidPartForTest(lot.Id, "Offer")!, "400");
        Press(Game().LootPanel.BidPartForTest(lot.Id, "Bid"));
        await Until(() => Game().LootPanel.LotsForTest[0].All[0].Bids.Any(b => b is { Amount: 400 }), "the player's own bid", 5);
        Press(Game().LootPanel.BidPartForTest(lot.Id, "Close"));
        await Until(() => Game().LootPanel.LotsForTest[0].All[0].LeftMs == 0, "the end of bidding", 5);
        int had = Game().Character.Inventory.AllIds().Count(i => i == lot.Item);
        Press(Game().LootPanel.BidPartForTest(lot.Id, "Give"));
        await Until(() => Game().Character.Inventory.AllIds().Count(i => i == lot.Item) == had + 1, "the item", 5);
        Game().GuildPanel.Open(GuildTab.Dkp);
        await Until(() => Balance(me) == 115, "the price", 5);
        Check(app.SaveForTest(), "the player wins an item for 400 DKP and has it");
        // The rest goes to a test player.
        await Until(() => Game().LootPanel.LotsForTest.FirstOrDefault()?.All.Exists(l => l.Bids.Count > 0) != false, "another bid", 40);
        if (Game().LootPanel.LotsForTest.FirstOrDefault()?.All.Find(l => l.Id != lot.Id && l.Bids.Count > 0) is { } other)
        {
            if (other.LeftMs != 0) Press(Game().LootPanel.BidPartForTest(other.Id, "Close"));
            await Until(() => Game().LootPanel.LotsForTest.SelectMany(g => g.All).First(l => l.Id == other.Id).LeftMs == 0, "the end of the next", 5);
            var best = Game().LootPanel.LotsForTest.SelectMany(g => g.All).First(l => l.Id == other.Id).Bids.MaxBy(b => b.Amount)!;
            Press(Game().LootPanel.BidPartForTest(other.Id, "Give"));
            await Until(() => Balance(best.Name) == best.Balance - best.Amount, "the price for " + best.Name, 5);
            Check(Game().TestPlayers.Any(b => b.State.Name == best.Name && (b.State.Inventory.AllIds().Contains(other.Item) || b.State.EquippedItemIds.Values.Contains(other.Item))), "a test player wins one too, pays and has it");
        }

        // By itself, with an amount of its own, and with a raider who is gone.
        Game().GuildPanel.ChooseBossZone("permafrost");
        await Until(() => Game().GuildPanel.BossAmountForTest("Lady Vox") != null, "the bosses again", 5);
        Enter(Game().GuildPanel.BossAmountForTest("Lady Vox")!, "40");
        await Until(() => Page().Bosses.GetValueOrDefault("permafrost/lady vox")?.Amount == 40, "its own amount", 5);
        Press(Game().GuildPanel.AutoForTest);
        await Until(() => Page().Rules.Auto, "the switch", 5);
        await picture("dkp-alone-5-auto", .4);
        int mine = Balance(me);
        var were = Page().People.ToDictionary(p => p.Name, p => p.Balance);
        boss = Summon();
        await Wait(.3);
        Game().Combat.DamageMob(Game().MobOf(boss)!, 5, "test");
        await Wait(1);
        raid.Leave(Game().TestPlayers.Last(b => raid.InRaid(b.State)).State);
        await Until(() => raid.Raiders.Count() == 23, "one who leaves in the middle of the fight", 5);
        await Wait(.6);
        await Kill(boss);
        await Until(() => Balance(me) == mine + 40, "the points by themselves", 5);
        Check(Page().People.All(p => p.Balance == were[p.Name] + 40) && !Game().Awards.Visible && Page().Raids.SelectMany(r => r.Deeds).Any(d => d is { By: "", Amount: 40 }), "with the switch on everybody gets them at once, also those who have gone since");

        // A boss that does not count.
        Press(Game().GuildPanel.BossForTest("Lady Vox"));
        await Until(() => Page().Bosses.GetValueOrDefault("permafrost/lady vox")?.Skips == true, "the crossed out boss", 5);
        await Kill(Summon());
        await Wait(1);
        Check(Balance(me) == mine + 40 && !Game().Awards.Visible, "a boss that does not count gives nothing and asks nothing");
        await picture("dkp-alone-6-history", .4);

        // Into another zone and back.
        mine = Balance(me);
        app.World!.Gameplay!.GuildPanel.Close();
        int things = Game().Character.Inventory.AllIds().Count(i => i == lot.Item);
        await app.TravelAsync(app.World, "gfaydark", null);
        await Until(() => app.World is { Place: "gfaydark", Gameplay: not null } && !app.Entering && Game().GuildName == "Test Guild", "the other zone", 90);
        Game().GuildPanel.Open(GuildTab.Dkp);
        await Until(() => Game().GuildPanel.PointsForTest != null, "the points there", 10);
        Check(Balance(me) == mine && Game().Character.Inventory.AllIds().Count(i => i == lot.Item) == things && Page().Rules is { Auto: true, PerBoss: 15 }, "the guild, its points and rules are the same in the next zone, and nothing arrives twice");
        return passed;
    }

    private sealed record Bot(string Name);
}
