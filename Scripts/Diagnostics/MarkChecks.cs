using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Items marked as not for sale. MerchantChecks runs Local, and CAMP_CHECK_ONLINE_ONLY=marks runs the rest on a server, CAMP_CHECK_SELECT_ONLY=marks in a private world.</summary>
internal static class MarkChecks
{
    /// <summary>The Sell tab is open, with some of the item in the bags.</summary>
    internal static void Local(GameplaySession game, SpawnedNpc seller, ItemDef item, Action<bool, string> Check)
    {
        var (shop, who) = (game.Vendor, game.Character);
        int Row() => shop.Wares.ToList().FindIndex(w => w.Item == item);
        int purse = game.Combat.CoinsCopper;
        who.SetNotForSale(item.Id, true);
        // Another merchant, and a list from before the mark.
        Check(!shop.Sell(Row()) && game.Combat.CoinsCopper == purse && shop.FeedbackText.Contains("not for sale"), "a marked item is not sold");
        shop.Close();
        shop.OpenShop("", "Somebody else", [], 0);
        Check(shop.Wares[Row()] is { Kept: true } && !shop.Sell(Row()) && game.Combat.CoinsCopper == purse, "nor by another merchant");
        shop.Close();
        game.OpenShopForTest(seller);
        shop.ShowTab(true);

        var read = new CharacterState(who.Draft);
        read.RestoreSave(new CharacterSave { Level = who.Level, Pack = new(), NotForSale = [.. who.NotForSale] }.Copy());
        Check(read.NotForSale.SetEquals(who.NotForSale), "the save keeps the mark");
        read.RestoreSave(JsonSerializer.Deserialize<CharacterSave>("{\"Level\":1}")!);
        Check(read.NotForSale.Count == 0, "older characters have none");
        who.SetNotForSale(item.Id, false);
        shop.Refresh();
    }

    /// <summary>With the mouse, as a player does it.</summary>
    internal static async Task Window(GameplaySession game, SpawnedNpc seller, Action<bool, string> Check, Func<string, Task> capture)
    {
        var (shop, who, root) = (game.Vendor, game.Character, game.GetTree().Root);
        var pack = who.Inventory;
        var whole = pack.Root;
        async Task Frames(int n = 3) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        PanelContainer RowOf(ItemDef item) => shop.FindChildren("*", "PanelContainer", true, false).OfType<PanelContainer>().First(r => r.FindChildren("*", "Label", true, false).OfType<Label>().Any(l => l.Text == item.Name));
        Button[] Buttons(ItemDef item) => RowOf(item).FindChildren("*", "Button", true, false).OfType<Button>().ToArray();
        async Task Click(Control what, int times = 1)
        {
            var spot = what.GetGlobalTransformWithCanvas() * (what.Size / 2);
            root.PushInput(new InputEventMouseMotion { Position = spot, GlobalPosition = spot }, true);
            await Frames(1);
            for (int i = 0; i < times * 2; i++)
            {
                root.PushInput(new InputEventMouseButton { Position = spot, GlobalPosition = spot, ButtonIndex = MouseButton.Left, Pressed = i % 2 == 0 }, true);
                await Frames(1);
            }
            await Frames();
        }

        var silk = ItemDatabase.Get("silk_thread")!;
        var sword = ItemDatabase.Get("short_sword_of_the_ykesha")!;
        var chip = ItemDatabase.Get("bone_chip")!;
        var bound = ItemDatabase.All.First(i => i.IsNoDrop && i.ValueCopper > 100);
        pack.Root = new() { Slots = [new() { Id = silk.Id, Count = 9 }, new() { Id = sword.Id }, new() { Id = chip.Id, Count = 4 }, new() { Id = silk.Id, Count = 2 }, new() { Id = bound.Id }, null] };
        var home = game.SpotForTest;
        game.SpotForTest = new Vector3(seller.WorldX, seller.WorldY + .2f, seller.WorldZ + 2f);
        game.OpenShopForTest(seller);
        shop.ShowTab(true);
        await Frames();
        Check(Buttons(silk).Count(b => b.Text == "Not for sale") == 1 && Buttons(bound).All(b => b.Text != "Not for sale"), "what can be sold has the switch, a No Drop item has none");
        await capture("not-for-sale-before");
        // Drawn without a graphics card, a second click comes too late to count as part of a double-click.
        await Click(Buttons(silk)[0], DisplayServer.GetName() == "headless" ? 2 : 1);
        Check(who.NotForSale.SetEquals([silk.Id]), $"a click, or a double-click, marks one kind of item ({string.Join(", ", who.NotForSale)})");
        Check(shop.Wares.Where(w => w.Item == silk).Select(w => w.Kept).SequenceEqual([true, true]) && shop.Wares[0].Item == sword && shop.Wares[^1].Item == bound, "both stacks are marked and stand below what can be sold");
        Check(Buttons(silk).Where(b => b.Text.StartsWith("Sell")).All(b => b.Disabled) && Buttons(sword).Where(b => b.Text == "Sell").All(b => !b.Disabled), "their Sell buttons are off, the others are not");
        await capture("not-for-sale");
        int purse = game.Combat.CoinsCopper;
        await Click(Buttons(silk).First(b => b.Text == "Sell"));
        Check(game.Combat.CoinsCopper == purse && pack.Root.Slots[0]!.Count == 9, "a click there sells nothing");
        await game.ToSignal(game.GetTree().CreateTimer(.3), SceneTreeTimer.SignalName.Timeout);
        await Click(Buttons(silk).First(b => b.Text == "Not for sale"));
        Check(who.NotForSale.Count == 0, "another click takes the mark off");
        await Click(Buttons(silk).First(b => b.Text == "Sell"));
        Check(game.Combat.CoinsCopper == purse + shop.Paying(silk) && pack.AllIds().Count(i => i == silk.Id) == 10, "and it can be sold again");
        shop.Close();
        game.SpotForTest = home;
        pack.Root = whole;
    }

    /// <summary>The mark outlives a zone line, a teleport, death and a new login.</summary>
    internal static async Task Keeps(CampCheckApp app, Func<string> saves, Action<bool, string> Check, Func<Func<bool>, string, Task> Until, Action enter)
    {
        GameplaySession Now() => app.World!.Gameplay!;
        bool Marked() => Now().Character.NotForSale.SetEquals(["silk_thread"]);
        async Task In(string zone) => await Until(() => app.World is { Gameplay: not null } w && w.ZoneCode == zone && !app.Passing && !app.Entering && w.Gameplay.Character.IsAlive, "the way to " + zone);
        string home = app.World!.ZoneCode, away = home == "butcher" ? "gfaydark" : "butcher";
        Now().Character.SetNotForSale("silk_thread", true);
        await app.TravelAsync(app.World, away, null);
        await In(away);
        Check(Marked(), "the mark is there behind a zone line");
        CampCheckApp.WormholeInChecks = true;
        app.TakePortForTest(new Port(home, null, 0f));
        await In(home);
        Check(Marked(), "after a teleport");
        var was = app.World;
        Now().Character.TakeDamage(10_000_000);
        await Until(() => !Now().Character.IsAlive || app.World != was, "death");
        await Until(() => app.World is { Gameplay.Character.IsAlive: true } && !app.Passing && !app.Entering && !app.ChangingForTest, "life after it");
        Check(Marked(), "after death");
        Now().Escape.CampToRoster();
        await Until(() => app.SelectReady && app.World == null, "character select");
        Check(saves().Contains("\"NotForSale\":[\"silk_thread\"]"), "in the saved character");
        enter();
        await Until(() => app.World?.Gameplay != null && !app.Entering, "the game again");
        Check(Marked(), "and after logging in again");
    }
}
