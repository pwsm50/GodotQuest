using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The window for giving things to a creature, and quests that several players complete together.
/// CAMP_CHECK_QUESTS_ONLY=give plays it alone, CAMP_CHECK_ONLINE_ONLY=quests with two players, dupes with a broken connection.
/// </summary>
internal static class GiveChecks
{
    private static void Press(Button button) => button.EmitSignal(BaseButton.SignalName.Pressed);

    private static void Stand(WorldSession world, SpawnedNpc npc, float meters = 2) => world.Player!.TeleportTo(new Vector3(npc.WorldX + meters, npc.WorldY + .1f, npc.WorldZ));

    /// <summary>A creature with a quest for several different things, and that quest.</summary>
    internal static (SpawnedNpc Npc, Exchange Offer) Collector(GameplaySession game)
        => game.Content.Npcs.Where(n => n.IsAlive && !n.Def.IsRaidBoss && !n.Def.IsAttackable && n.Def.HomeZone == null && game.Quests!.Handles(n, "trade") && (!n.IsRemote || n.Number != 0))
            .SelectMany(n => Liked(game, n).Where(e => e is { Pools: true, AnyOf: false, Copper: 0, Rewards: true } && e.Gives.Count > 0 && e.Wants.Select(QuestRecord.NameOf).Distinct().Count() == e.Wants.Length && e.Wants.Length > 1
                && e.Wants.All(i => DroppedItems.FindId(i) is { } id && ItemDatabase.Get(id) is { BagSlots: 0 })).Select(e => (n, e)))
            .OrderByDescending(p => p.e.Wants.Length).ThenBy(p => p.n.Id, StringComparer.Ordinal).First();

    /// <summary>What it takes from somebody whom it likes.</summary>
    private static List<Exchange> Liked(GameplaySession game, SpawnedNpc npc)
    {
        game.TrustForTest(npc);
        return game.ExchangesForTest(npc);
    }

    internal static string IdOf(int item) => DroppedItems.FindId(item)!;

    /// <summary>Alone in a zone.</summary>
    internal static async Task<bool> RunAsync(CampCheckApp app, GameplaySession game, WorldSession world)
    {
        var errors = new List<string>();
        int done = 0;
        void Check(bool ok, string what) { done++; if (!ok) errors.Add(what); else GD.Print("GIVE ok   " + what); }
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var pack = game.Character.Inventory;
        game.Character.DebugUnkillable = true;
        var (npc, offer) = Collector(game);
        int[] wants = offer.Wants;
        game.TrustForTest(npc);
        Stand(world, npc);
        int Has(string id) => pack.AllIds().Count(i => i == id);
        void Clear() { pack.Root = new() { Slots = new InventoryItem?[12] }; pack.Overflow.Clear(); pack.Worn = null; game.Sheet.UpdateBag(); }
        void Pick(string id)
        {
            game.Sheet.Open();
            game.Sheet.UpdateBag();
            Press(game.Sheet.CellForTest(Array.FindIndex(pack.Root.Slots, s => s?.Id == id)));
        }
        GD.Print($"GIVE {npc.Name} takes {QuestRecord.List(offer)}");

        // What nobody needs, and what is bound to its owner.
        var plain = ItemDatabase.All.First(i => i.InWorld && !i.IsNoDrop && !i.IsLore && i.BagSlots == 0 && i.StackLimit <= 1 && DroppedItems.NumberOf(i.Id) is { } n && !wants.Contains(n));
        var bound = ItemDatabase.All.First(i => i.InWorld && i.IsNoDrop && i.BagSlots == 0 && i.StackLimit <= 1 && DroppedItems.NumberOf(i.Id) is { } n && !QuestScripts.Wanted.Contains(n));
        var heap = ItemDatabase.All.First(i => i.InWorld && !i.IsNoDrop && i.StackLimit >= 20 && DroppedItems.NumberOf(i.Id) is { } n && !QuestScripts.Wanted.Contains(n));
        Clear();
        pack.Root.Slots[0] = new() { Id = bound.Id };
        pack.Root.Slots[1] = new() { Id = heap.Id, Count = 20 };
        pack.Root.Slots[2] = new() { Id = "field_pouch", Slots = new InventoryItem?[ItemDatabase.Get("field_pouch")!.BagSlots] };
        pack.Root.Slots[2]!.Slots[0] = new() { Id = plain.Id };
        Pick(bound.Id);
        Check(game.HandOver(npc) && game.Giving.Visible && pack.Handing!.Slots[0]?.Id == bound.Id && !game.Sheet.IsCarrying && Has(bound.Id) == 0, $"a No Drop item on the pointer ({bound.Name}) opens the window and lies in it");
        Pick(heap.Id);
        Press(game.Giving.CellForTest(1));
        Check(pack.Handing!.Slots[1] is { Count: 1 } && Has(heap.Id) == 19, "of a stack one piece goes into a place");
        Pick(heap.Id);
        Press(game.Giving.CellForTest(1));
        Check(pack.Handing!.Slots[1] is { Count: 1 } && Has(heap.Id) == 19, "and no second one on top of it");
        game.Sheet.PutBack();
        Pick("field_pouch");
        Press(game.Giving.CellForTest(2));
        await Wait(.1);
        Check(pack.Handing!.Slots[2]?.Contents().Count() == 1, "a full bag can be tried too");
        if (bound.IsLore) Check(pack.Refuses(bound.Id), "a Lore item in the window still counts as had");
        var save = new CharacterSave();
        save.Capture(world);
        var copy = JsonSerializer.Deserialize<CharacterSave>(JsonSerializer.Serialize(save))!;
        Check(copy.Pack!.Handing?.Slots.Count(s => s != null) == 3 && copy.Pack.ReturnHanding() && copy.Pack.CountOf(heap.Id) == 20 && copy.Pack.CountOf(bound.Id) == 1 && copy.Pack.CountOf(plain.Id) == 1, "a save in the middle has everything, and loading puts it back into the bags");
        Press(game.Giving.CancelForTest);
        Check(!game.Giving.Visible && pack.Handing == null && Has(bound.Id) == 1 && Has(heap.Id) == 20 && Has(plain.Id) == 1, "Cancel gives everything back");

        game.OpenGive(npc);
        foreach (string id in new[] { bound.Id, heap.Id, "field_pouch" }) { Pick(id); game.HandOver(npc); }
        Check(pack.Handing!.Slots.Count(s => s != null) == 3, "three clicks on the creature fill three places");
        Press(game.Giving.GiveForTest);
        Check(!game.Giving.Visible && pack.Handing == null && Has(bound.Id) == 1 && Has(heap.Id) == 20 && Has(plain.Id) == 1 && Has("field_pouch") == 1 && npc.Holding.Count == 0, "what a creature has no use for is back at once: No Drop, a piece of a stack, a bag with something in it");
        game.Content.EndDialog();

        // Pieces that the player counted out go into a place each.
        Clear();
        pack.Root.Slots[0] = new() { Id = heap.Id, Count = 20 };
        pack.LiftFrom(pack.Root, 0, 3);
        game.Sheet.UpdateBag();
        game.HandOver(npc);
        Check(pack.Handing!.Slots.Count(s => s is { Count: 1 }) == 3 && !game.Sheet.IsCarrying && Has(heap.Id) == 17, "three pieces that were counted out fill three places");
        game.CancelGiving();
        Check(Has(heap.Id) == 20, "and come back with Cancel");
        Clear();
        pack.Root.Slots[0] = new() { Id = bound.Id };

        // A creature without any script.
        var mute = game.Content.Npcs.First(n => n.IsAlive && !n.Def.IsAttackable && !game.Quests!.Handles(n, "trade") && !n.Def.IsRaidBoss);
        game.TrustForTest(mute);
        Stand(world, mute);
        Pick(bound.Id);
        Check(game.HandOver(mute) && game.Giving.Visible, $"the window also opens for {mute.Name}, who has no quest");
        int purse = game.Combat.CoinsCopper;
        game.Combat.AddCoins(1234);
        game.Giving.CoinForTest(0).Text = "1";
        Press(game.Giving.GiveForTest);
        Check(Has(bound.Id) == 1 && game.Combat.CoinsCopper == purse + 1234 && pack.Handing == null, "who gives things and coins straight back");

        // Coins on the pointer.
        purse = game.Combat.CoinsCopper;
        game.Sheet.CarryCoins(700);
        Check(game.HandOver(mute) && game.Giving.Visible && game.Giving.Copper == 700 && !game.Sheet.IsCarrying, "coins on the pointer go into the window");
        Press(game.Giving.GiveForTest);
        Check(game.Combat.CoinsCopper == purse, "and come back from who has no use for them");

        // Walking away.
        Pick(bound.Id);
        game.HandOver(mute);
        Stand(world, mute, 16);
        await Wait(.3);
        Check(!game.Giving.Visible && Has(bound.Id) == 1 && pack.Handing == null, "the window closes when the player walks away, and the item is back");
        // A full inventory: what comes back waits, and is not lost.
        Stand(world, mute);
        Clear();
        pack.Grant(bound.Id);
        Pick(bound.Id);
        game.HandOver(mute);
        for (int i = 0; i < pack.Root.Slots.Length; i++) pack.Root.Slots[i] ??= new() { Id = plain.Id };
        Press(game.Giving.GiveForTest);
        Check(Has(bound.Id) == 1 && pack.Waiting == 1, "with full bags it waits for a free place");

        // One brings a part, another the rest.
        Clear();
        game.TrustForTest(npc);
        Stand(world, npc);
        pack.Grant(IdOf(wants[0]));
        pack.Grant(bound.Id);
        game.OpenGive(npc);
        Pick(IdOf(wants[0])); game.HandOver(npc);
        Pick(bound.Id); game.HandOver(npc);
        Press(game.Giving.GiveForTest);
        await Wait(.3);
        Check(npc.Holding.SequenceEqual([wants[0]]) && Has(IdOf(wants[0])) == 0 && Has(bound.Id) == 1, "it keeps what its quest needs and gives the rest back");
        Check(game.Actors.HeldIconsForTest(npc.Id) == 1, "the item is shown under its name");
        Check(game.Chat.Texts.Any(t => t.Contains($"{npc.Name} keeps {QuestRecord.NameOf(wants[0])}")), "the player reads what it keeps");
        // The same thing again is not needed twice.
        pack.Grant(IdOf(wants[0]));
        Pick(IdOf(wants[0])); game.HandOver(npc);
        await Wait(.1);
        Check(game.Giving.HeldForTest == 1, "the window shows it too");
        Press(game.Giving.GiveForTest);
        Check(npc.Holding.Count == 1 && Has(IdOf(wants[0])) == 1, "a second one of the same comes back");
        // The zone is left and entered again.
        var zone = JsonSerializer.Serialize(game.CaptureWorld(""));
        Check(zone.Contains("\"Holding\":[" + wants[0] + "]"), "the zone's save has it");
        string folder = Path.Combine(Path.GetTempPath(), "give-" + Guid.NewGuid().ToString("N"));
        game.CaptureWorld("").Write(folder);
        npc.Holding.Clear();
        game.RestoreWorld(folder, "");
        Directory.Delete(folder, true);
        Check(npc.Holding.SequenceEqual([wants[0]]), "and loading it brings it back");
        // Somebody with a whole set leaves it alone.
        var gifts = offer.Gives.SelectMany(g => g).Select(IdOf).ToHashSet();
        int Rewards() => pack.AllIds().Count(gifts.Contains);
        void Give(params int[] items)
        {
            game.TrustForTest(npc);
            Stand(world, npc);
            foreach (int item in items) { if (Has(IdOf(item)) == 0) pack.Grant(IdOf(item)); Pick(IdOf(item)); game.HandOver(npc); }
            Press(game.Giving.GiveForTest);
        }
        Clear();
        Give(wants);
        Check(npc.Holding.SequenceEqual([wants[0]]) && Rewards() > 0 && !wants.Any(w => Has(IdOf(w)) > 0), "whoever brings all of it gets the reward, and the item of the other player stays");
        // The rest from somebody else.
        Clear();
        game.QuestRecord.Notes.Clear();
        Give(wants[1..]);
        await Wait(.3);
        Check(npc.Holding.Count == 0 && Rewards() > 0 && game.Actors.HeldIconsForTest(npc.Id) == 0, "whoever brings the missing ones gets the reward, and the icon goes");
        Check(game.QuestRecord.Notes.Any(n => n.Done), "the journal notes it as done");
        // The answers in the talk count it as well.
        Clear();
        Give(wants[0]);
        foreach (int item in wants[1..]) pack.Grant(IdOf(item));
        game.Content.EndDialog();
        game.SelectTarget(npc);
        game.TryTalkForTest();
        int answer = game.Content.DialogOptions.ToList().FindIndex(o => o.Text == $"Give {QuestRecord.List(offer, npc.Holding)}.");
        Check(answer >= 0 && game.Content.DialogOptions.Any(o => o.Text == "I have something for you."), "the talk offers to hand over the missing ones, and to open the window");
        if (answer >= 0) game.Content.ChooseDialogOption(answer);
        Check(npc.Holding.Count == 0 && Rewards() > 0, "which completes it too");
        Clear();
        Give(wants[0]);
        npc.IsAlive = false;
        Check(npc.Holding.Count == 0, "what it holds is gone with its death");
        npc.IsAlive = true;

        if (OS.GetEnvironment("CAMP_CHECK_GIVE_PICTURES") is { Length: > 0 } pictures) await Pictures(app, game, world, npc, wants, bound.Id, pictures);
        GD.Print($"GIVE {done} checks");
        return QuestChecks.Report("give", errors) == 0;
    }

    private static async Task Pictures(CampCheckApp app, GameplaySession game, WorldSession world, SpawnedNpc npc, int[] wants, string other, string folder)
    {
        async Task Shot(string name)
        {
            await app.ToSignal(app.GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
            await app.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            app.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, name + ".png"));
        }
        Directory.CreateDirectory(folder);
        var pack = game.Character.Inventory;
        pack.Root = new() { Slots = new InventoryItem?[12] };
        npc.Holding.Clear();
        npc.Holding.AddRange(wants[..^1]);
        npc.WaitTimer = 600;
        Stand(world, npc, 3.5f);
        game.Sheet.Close();
        game.Content.EndDialog();
        world.Player!.TeleportTo(new Vector3(npc.WorldX + 1.5f, npc.WorldY + .1f, npc.WorldZ + 1.2f));
        world.CameraRig.AddYaw(MathF.PI / 2 - world.CameraRig.Yaw);
        await Shot("icons");
        pack.Grant(IdOf(wants[^1]));
        pack.Grant(other);
        game.Sheet.Open();
        foreach (string id in new[] { IdOf(wants[^1]), other })
        {
            Press(game.Sheet.CellForTest(Array.FindIndex(pack.Root.Slots, s => s?.Id == id)));
            game.HandOver(npc);
        }
        await Shot("window-sheet");
        game.Sheet.Close();
        await Shot("window");
        game.CancelGiving();
        npc.Holding.Clear();
    }

    /// <summary>Two players on a server bring one set together.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Func<QuestVisitor> visitor, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        var game = app.World!.Gameplay!;
        var pack = game.Character.Inventory;
        var held = new Dictionary<ushort, int[]>();
        var given = new List<int>();
        bool? done = null;
        friend.Shared += (kind, r) =>
        {
            r.BaseStream.Position = 1;
            if (kind == Msg.Holding) { ushort number = r.ReadUInt16(); held[number] = Enumerable.Range(0, r.ReadByte()).Select(_ => r.ReadInt32()).ToArray(); }
            if (kind != Msg.Deed) return;
            var deed = (Deed)r.ReadByte();
            if (deed == Deed.Give) given.Add(r.ReadInt32());
            if (deed == Deed.Done) done = r.ReadBoolean();
        };
        var start = app.World.Player!.GlobalPosition;
        var (npc, offer) = Collector(game);
        int[] wants = offer.Wants;
        var gifts = offer.Gives.SelectMany(g => g).ToHashSet();
        void Hand(params int[] items) => friend.Tell(Msg.QuestTrade, w =>
        {
            w.Write(npc.Number);
            w.Write((byte)items.Length);
            foreach (int item in items) { w.Write(item); w.Write(0); }
            w.Write(0);
            visitor().Write(w);
        });
        void Mine(params int[] items)
        {
            foreach (int item in items)
            {
                pack.Grant(IdOf(item));
                game.Sheet.Open();
                game.Sheet.UpdateBag();
                Press(game.Sheet.CellForTest(Array.FindIndex(pack.Root.Slots, s => s?.Id == IdOf(item))));
                game.HandOver(npc);
            }
            Press(game.Giving.GiveForTest);
        }
        int Has(int item) => pack.AllIds().Count(i => i == IdOf(item));
        pack.Root = new() { Slots = new InventoryItem?[12] };
        game.TrustForTest(npc);
        Stand(app.World, npc);
        walk(new Vector3(npc.WorldX - 2, npc.WorldY, npc.WorldZ));
        await Wait(.5);

        // The friend begins, and the player completes it.
        Hand(wants[0]);
        await Until(() => done != null && npc.Holding.SequenceEqual([wants[0]]), "word of what the creature keeps", 5);
        await Wait(.2);
        Check(done == false && given.Count == 0 && held.GetValueOrDefault(npc.Number)?.SequenceEqual([wants[0]]) == true && game.Actors.HeldIconsForTest(npc.Id) == 1, $"{npc.Name} keeps {QuestRecord.NameOf(wants[0])} from the friend, and both see it");
        Mine(wants[1..]);
        await Until(() => npc.Holding.Count == 0 && pack.AllIds().Any(i => DroppedItems.NumberOf(i) is { } n && gifts.Contains(n)), "the player's reward", 5);
        await Wait(.2);
        Check(given.Count == 0 && held[npc.Number].Length == 0 && !wants.Any(w => Has(w) > 0), "the player brings the rest and gets the reward, the friend gets nothing");

        // The other way round, with something that nobody needs.
        pack.Root = new() { Slots = new InventoryItem?[12] };
        (done, var stranger) = (null, 1001);
        game.Content.EndDialog();
        Mine(wants[0], stranger);
        await Until(() => npc.Holding.SequenceEqual([wants[0]]) && Has(stranger) == 1, "what comes back", 5);
        await Wait(.2);
        Check(Has(wants[0]) == 0 && pack.Handing == null && game.Chat.Texts.Any(t => t.Contains($"{npc.Name} keeps {QuestRecord.NameOf(wants[0])}")), "the creature keeps the player's part, gives the rest back and says so");
        Hand(wants);
        await Until(() => done != null, "the friend's trade", 5);
        Check(done == true && given.Any(gifts.Contains) && npc.Holding.SequenceEqual([wants[0]]), "the friend's whole set leaves it alone");
        (done, given) = (null, given);
        given.Clear();
        Hand(wants[1..]);
        await Until(() => done != null && npc.Holding.Count == 0, "the friend's reward", 5);
        Check(done == true && given.Count(gifts.Contains) > 0 && !given.Any(wants.Contains), "the friend brings the rest and gets the reward, once");
        pack.Root = new() { Slots = new InventoryItem?[12] };
        game.Sheet.UpdateBag();
        game.Content.EndDialog();
        game.Sheet.Close();
        app.World.Player.TeleportTo(start);
        walk(start + new Vector3(2, 0, 0));
        await Wait(.5);
    }
}
