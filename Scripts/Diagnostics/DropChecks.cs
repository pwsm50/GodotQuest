using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Items that the player drops on the ground or deletes. InventoryChecks runs Local, OnlineChecks runs Online.</summary>
internal static class DropChecks
{
    /// <summary>A place in the picture without windows and creatures.</summary>
    internal static Vector2 Ground(GameplaySession game, Action<Vector2> point)
    {
        var view = game.GetViewport();
        var size = view.GetVisibleRect().Size;
        for (float y = .9f; y > .1f; y -= .05f)
            for (float x = .95f; x > .3f; x -= .05f)
            {
                point(size * new Vector2(x, y));
                if (view.GuiGetHoveredControl() == null && game.Actors.PickVisible(view.GetCamera3D(), size * new Vector2(x, y)) == null) return size * new Vector2(x, y);
            }
        return default;
    }

    internal static async Task Local(GameplaySession game, Action<bool, string> Check, Action<Control, MouseButton> click, Action<Control, Vector2> drag, Action<Vector2> point, Action<bool> press, Func<Task> frames, Func<string, Task> capture)
    {
        var sheet = game.Sheet;
        var character = game.Character;
        var pack = character.Inventory;
        var root = pack.Root;
        var sure = game.SureForTest;
        bool asks = game.Settings.ConfirmDrop, asksDelete = game.Settings.Asks(Question.DeleteItem);
        game.Settings.ConfirmDrop = true;
        game.Settings.SetAsks(Question.DeleteItem, true);
        Array.Clear(root.Slots);
        var bound = ItemDatabase.All.First(i => i.IsNoDrop && i.BagSlots == 0 && !i.IsLore);
        root.Slots[0] = new() { Id = "bone_chip", Count = 9 };
        root.Slots[1] = new() { Id = "field_pouch", Slots = new InventoryItem?[ItemDatabase.Get("field_pouch")!.BagSlots] };
        var pouch = root.Slots[1]!;
        pouch.Slots[0] = new() { Id = "silk_thread", Count = 3 };
        root.Slots[2] = new() { Id = bound.Id };
        sheet.Open();
        await frames();

        var ground = Ground(game, point);
        Check(ground != default, "some of the world is in sight");
        void World() { point(ground); press(true); press(false); }
        DroppedThing Last() => game.Dropped.MaxBy(d => d.Key).Value;
        int before = game.Dropped.Count;

        click(sheet.CellForTest(0), MouseButton.Left);
        World();
        Check(sure.Visible && sure.TitleForTest == "Drop 9 Bone Chips?" && root.Slots[0]?.Count == 9, $"a click on the ground asks first ({sure.TitleForTest})");
        await capture("drop_ask");
        click(sure.NoForTest, MouseButton.Left);
        Check(!sure.Visible && !sheet.IsCarrying && root.Slots[0]?.Count == 9 && game.Dropped.Count == before, "and no keeps it");
        click(sheet.CellForTest(0), MouseButton.Left);
        World();
        click(sure.YesForTest, MouseButton.Left);
        Check(root.Slots[0] == null && !sheet.IsCarrying && Last() is { What: { Id: "bone_chip", Count: 9 } } bones && bones.At.DistanceTo(game.PlayerForTest) < 4, "yes puts it on the ground by the player");

        drag(sheet.CellForTest(1), ground);
        Check(sure.Visible, "a drag out of the window asks too");
        click(sure.YesForTest, MouseButton.Left);
        Check(root.Slots[1] == null && Last().What.Slots[0]?.Count == 3, "a bag goes with what is in it");
        Check(game.Dropped.Values.All(a => game.Dropped.Values.All(b => a == b || a.At.DistanceTo(b.At) > .4f)), "the two lie side by side");
        await frames();
        foreach (int each in game.Dropped.Keys)
            Check(!game.GroundWordsForTest(game.DroppedThingForTest(each)).Any() && game.DroppedThingForTest(each).Item == 0, "a bag on the ground says nothing about what is in it");
        await capture("dropped");

        var saved = System.Text.Json.JsonSerializer.Deserialize<WorldSave>(System.Text.Json.JsonSerializer.Serialize(game.CaptureWorld("test")))!;
        Check(saved.Dropped is { } kept && kept.Count == before + 2 && kept.Any(d => d.What.Slots.ElementAtOrDefault(0)?.Count == 3), "the zone's save has both");

        int Number(string id) => game.Dropped.Last(d => d.Value.What.Id == id).Key;
        game.PickUp(game.DroppedThingForTest(Number("field_pouch")));
        Check(sheet.CarriedId == "field_pouch" && pack.Lifted?.Slots[0]?.Count == 3 && root.Slots.Count(s => s != null) == 1, "the bag comes up on the pointer, full, and not into the inventory");
        await frames();
        await capture("lifted");
        World();
        Check(sure.Visible, "a click on the ground drops it again");
        click(sure.YesForTest, MouseButton.Left);
        Check(pack.Lifted == null && !sheet.IsCarrying && game.Dropped.Count == before + 2, "and it lies there once more");
        game.PickUp(game.DroppedThingForTest(Number("field_pouch")));
        click(sheet.CellForTest(2), MouseButton.Left);
        Check(root.Slots[2]?.Id == "field_pouch" && sheet.CarriedId == bound.Id && pack.Lifted?.Id == bound.Id, "put on another item it takes that one's place, and the other comes up");
        World();
        Check(!sure.Visible && sheet.CarriedId == bound.Id, "a No Drop item stays on the pointer");
        sheet.Close();
        Check(sheet.CarriedId == bound.Id, "also when the window closes");
        sheet.Open();
        foreach (int cell in new[] { 3, 2, 1, 3, 2 }) click(sheet.CellForTest(cell), MouseButton.Left);
        Check(root.Slots[1]?.Slots[0]?.Count == 3 && root.Slots[2]?.Id == bound.Id && !sheet.IsCarrying && pack.Lifted == null && pack.AllIds().Count() == 5, "and back");

        // Full bags.
        var whole = pack.Root;
        int all = whole.Slots.Length;
        pack.Root = new() { Slots = [new() { Id = "bone_chip", Count = 15 }] };
        game.PickUp(game.DroppedThingForTest(Number("bone_chip")));
        Check(sheet.CarriedId == "bone_chip" && pack.Lifted?.Count == 9 && game.Dropped.Count == before, "with full bags it comes up as well");
        sheet.PutBack();
        int most = ItemDatabase.Get("bone_chip")!.StackLimit;
        Check(pack.AllIds().Count() == 24 && pack.Root.Slots[0]!.Count == Math.Min(24, most) && (pack.Lifted?.Count ?? 0) == Math.Max(0, 24 - most) && sheet.IsCarrying == (24 > most), $"Escape puts as much away as there is room for ({pack.Root.Slots[0]!.Count} and {pack.Lifted?.Count})");
        pack.Root = new() { Slots = [new() { Id = bound.Id }] };
        pack.Hand = new() { Slots = [new() { Id = "bone_chip", Count = 9 }] };
        sheet.UpdateBag();
        sheet.PutBack();
        Check(sheet.CarriedId == "bone_chip" && pack.Lifted?.Count == 9, "without any room it stays on the pointer");

        // Whatever happens to the character, it is there once.
        var copy = System.Text.Json.JsonSerializer.Deserialize<Inventory>(System.Text.Json.JsonSerializer.Serialize(pack))!;
        Check(copy.Lifted?.Count == 9 && copy.AllIds().Count() == 10, "a save has it");
        var twin = new CharacterState(game.Character.Draft);
        twin.RestoreSave(new CharacterSave { Pack = copy, Level = 1 });
        var body = new PlayerCorpse();
        twin.LeaveBelongings(body);
        Check(twin.Inventory.Lifted == null && twin.Inventory.AllIds().Count() == 0 && body.Pack.Hand == null && body.Pack.AllIds().Count() == 10, "it goes to the corpse with the rest");
        twin.TakeBelongings(body);
        Check(twin.Inventory.AllIds().Count() == 10 && body.IsEmpty, "and comes back from there");
        Check(pack.Take("bone_chip") && pack.Lifted?.Count == 8, "who wants one of them gets it from the pointer too");
        sheet.UpdateBag();
        game.DropForTest(0);
        Check(sheet.IsCarrying, "it stays there while something else goes");
        World();
        click(sure.YesForTest, MouseButton.Left);
        Check(pack.Lifted == null && Last().What.Count == 8 && game.Dropped.Count == before + 1, "and can go back on the ground");

        // Two of a kind.
        var lone = ItemDatabase.All.First(i => i.IsLore && !i.IsNoDrop && i.BagSlots == 0);
        pack.Root = new() { Slots = [new() { Id = lone.Id }, null, null] };
        game.DropForTest(0);
        pack.Root.Slots[1] = new() { Id = lone.Id };
        game.PickUp(game.DroppedThingForTest(Number(lone.Id)));
        Check(game.Chat.Texts.Last() == GameplaySession.CannotCarry && pack.AllIds().Count() == 1, $"a refusal does not tell either ({game.Chat.Texts.Last()})");
        pack.Root.Slots[1] = null;
        game.PickUp(game.DroppedThingForTest(Number(lone.Id)));
        Check(pack.AllIds().Single() == lone.Id && game.Dropped.Count == before + 1, "without the other one it comes along");
        pack.Hand = null;
        pack.Root = whole;
        sheet.UpdateBag();

        click(sheet.CellForTest(2), MouseButton.Left);
        World();
        Check(!sure.Visible && root.Slots[2]?.Id == bound.Id && sheet.IsCarrying, $"{bound.Name} is No Drop and stays");
        click(sheet.DeleteForTest, MouseButton.Left);
        Check(sure.Visible && sure.TitleForTest == $"Destroy {bound.Name}?", "but it can be destroyed, after a question");
        await capture("delete_ask");
        click(sure.YesForTest, MouseButton.Left);
        Check(root.Slots[2] == null && !sheet.IsCarrying && game.Dropped.Count == before + 1, "it is gone and lies nowhere");
        click(sheet.DeleteForTest, MouseButton.Left);
        Check(!sure.Visible, "without an item the button does nothing");

        game.Settings.ConfirmDrop = false;
        root.Slots[3] = new() { Id = "bone_chip", Count = 2 };
        sheet.UpdateBag();
        click(sheet.CellForTest(3), MouseButton.Left);
        World();
        Check(!sure.Visible && root.Slots[3] == null && Last().What.Count == 2, "with the question turned off it drops at once");
        root.Slots[3] = new() { Id = "bone_chip", Count = 2 };
        sheet.UpdateBag();
        click(sheet.CellForTest(3), MouseButton.Left);
        click(sheet.DeleteForTest, MouseButton.Left);
        Check(sure.Visible, "but deleting still asks");
        click(sure.NoForTest, MouseButton.Left);
        Check(root.Slots[3]?.Count == 2 && !sheet.IsCarrying, "and no keeps it");

        // "Never ask again", for one kind of question.
        void Delete()
        {
            root.Slots[3] = new() { Id = "bone_chip", Count = 2 };
            sheet.UpdateBag();
            click(sheet.CellForTest(3), MouseButton.Left);
            click(sheet.DeleteForTest, MouseButton.Left);
        }
        bool Asks() => game.Settings.Asks(Question.DeleteItem);
        Delete();
        click(sure.NeverForTest, MouseButton.Left);
        Check(sure.Visible && sure.NeverForTest.ButtonPressed, "the question has a box to turn it off");
        await capture("delete_never");
        click(sure.NoForTest, MouseButton.Left);
        Check(Asks() && root.Slots[3]?.Count == 2, "checking the box and keeping the item changes nothing");
        Delete();
        Check(sure.Visible && !sure.NeverForTest.ButtonPressed, "the box is empty again the next time");
        click(sure.YesForTest, MouseButton.Left);
        Check(Asks() && root.Slots[3] == null, "deleting without the box keeps the question");
        game.Settings.ConfirmDrop = true;
        Delete();
        click(sure.NeverForTest, MouseButton.Left);
        click(sure.YesForTest, MouseButton.Left);
        var again = new GameSettings();
        again.Load();
        Check(!Asks() && !again.Asks(Question.DeleteItem) && ConfirmPrompt.All.Count(q => !again.Asks(q.Kind)) == 1 && root.Slots[3] == null, "with the box this question alone is off, also after a restart");
        Delete();
        Check(!sure.Visible && root.Slots[3] == null && !sheet.IsCarrying, "then it deletes at once");
        game.Escape.Open();
        game.Escape.OpenOptions();
        game.Escape.SelectTab("gameplay");
        bool off = !game.Escape.AskForTest(Question.DeleteItem).ButtonPressed && game.Escape.AskForTest(Question.DropItem).ButtonPressed;
        await capture("questions_options");
        game.Escape.AskForTest(Question.DeleteItem).ButtonPressed = true;
        Check(off && Asks() && Enum.GetValues<Question>().All(k => game.Escape.AskForTest(k) != null), "the options list every question and bring it back");
        game.Escape.CloseOptions();
        game.Escape.Close();
        game.Settings.ConfirmDrop = false;

        // A macro is asked about in the same window.
        game.Macros.Load(UserFolder.File("question-macros.json"));
        var macro = game.Macros.Save(null, "Hover test", "/say hello");
        game.MacroEditor.Toggle();
        game.MacroEditor.EditForTest(macro);
        game.MacroEditor.DeleteForTest.EmitSignal(BaseButton.SignalName.Pressed);
        Check(sure.Visible && sure.TitleForTest.Contains("Hover test") && game.Macros.Items.Any(m => m.Id == macro.Id), "deleting a macro asks in the same window");
        game.MacroEditor.Close();
        await frames();
        Check(!sure.Visible && game.Macros.Items.Any(m => m.Id == macro.Id), "closing its window means no");
        game.MacroEditor.Toggle();
        game.MacroEditor.EditForTest(macro);
        game.MacroEditor.DeleteForTest.EmitSignal(BaseButton.SignalName.Pressed);
        click(sure.YesForTest, MouseButton.Left);
        Check(game.Macros.Items.All(m => m.Id != macro.Id), "and yes deletes it");
        game.MacroEditor.Close();

        var worn = ItemDatabase.All.First(i => i.Fits(EquipSlot.Head) && character.CannotEquip(i, EquipSlot.Head) == null && !i.IsNoDrop && !i.IsLore);
        character.Equip(worn.Id, EquipSlot.Head);
        await frames();
        click(sheet.EquipmentButton(EquipSlot.Head), MouseButton.Left);
        World();
        Check(character.GetEquippedItem(EquipSlot.Head) == null && Last().What.Id == worn.Id, "worn gear can be dropped as well");

        game.Settings.ConfirmDrop = true;
        game.Settings.SetAsks(Question.DeleteItem, true);
        await CoinChecks.Carry(game, Check, click, World, point, frames, capture);

        foreach (var thing in game.Dropped.Values) thing.UntilMs = DroppedThing.Now - 1;
        for (int i = 0; i < 8; i++) game.Tick(.25);
        Check(game.Dropped.Count == 0, "after its time it is gone");
        game.Settings.ConfirmDrop = asks;
        game.Settings.SetAsks(Question.DeleteItem, asksDelete);
        game.Settings.Save();
        Array.Clear(root.Slots);
        sheet.UpdateBag();
        sheet.Close();
    }

    internal static async Task Online(GameplaySession game, WorldSession world, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        await Until(() => game.HasCreatures, "the server's zone", 60);
        var spot = world.Player!.GlobalPosition;
        walk(spot + new Vector3(2, 0, 0));
        await Until(() => game.OtherPlayers.FirstOrDefault() is { } other && Math.Abs(other.WorldX - spot.X - 2) < 1, "the second player close by", 5);
        var lies = new Dictionary<int, Vector3>();
        InventoryItem? got = null;
        int gotCoins = 0;
        void Hear(Msg kind, BinaryReader r)
        {
            if (kind != Msg.Dropped) return;
            switch ((DropNews)r.ReadByte())
            {
                case DropNews.Lies:
                    for (int n = r.ReadUInt16(); n > 0; n--) lies[r.ReadInt32()] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                    if (r.BaseStream.Position != r.BaseStream.Length) lies[-1] = default;
                    break;
                case DropNews.Gone: lies.Remove(r.ReadInt32()); break;
                case DropNews.Yours: (got, gotCoins) = GameplaySession.ReadDropped(r); break;
            }
        }
        friend.Shared += Hear;
        void Lay(string text, Vector3 at) => friend.Tell(Msg.LayDown, w => { w.Write(at.X); w.Write(at.Y); w.Write(at.Z); w.Write(0); w.WriteText(text); });

        bool asks = game.Settings.ConfirmDrop;
        game.Settings.ConfirmDrop = false;
        var pack = game.Character.Inventory;
        var whole = pack.Root;
        var pouch = new InventoryItem { Id = "field_pouch", Slots = new InventoryItem?[ItemDatabase.Get("field_pouch")!.BagSlots] };
        pouch.Slots[1] = new() { Id = "silk_thread", Count = 7 };
        pack.Root = new() { Slots = [pouch, null, null] };
        game.Sheet.Open();
        game.Sheet.UpdateBag();
        game.Sheet.CellForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
        // Back from far away in this very moment. The bag lies where the player is now, not where the server saw them last.
        world.Player.TeleportTo(spot + new Vector3(40, .1f, 0));
        var gone = Stopwatch.StartNew();
        await Until(() => gone.Elapsed.TotalSeconds > .5, "the way there", 5);
        world.Player.TeleportTo(spot);
        Check(game.Sheet.IsCarrying && game.Sheet.DropOnGround() && pack.Root.Slots[0] == null, "the first player drops a bag");
        await Until(() => lies.Count == 1 && game.Dropped.Count == 1, "both to see it", 5);
        Check(game.Dropped.Values.Single().At.DistanceTo(spot) < 5, $"it lies at the feet of who dropped it ({game.Dropped.Values.Single().At.DistanceTo(spot):0.0} m)");
        Check(!lies.ContainsKey(-1) && game.Dropped.Values.Single().What is { Id: "", Slots.Length: 0 } && !game.GroundWordsForTest(game.DroppedThingForTest(lies.Keys.Single())).Any(), "both are told where a bag lies, and nothing else");

        // Both reach for it at the same moment.
        int number = lies.Keys.Single();
        friend.Tell(Msg.TakeDropped, w => w.Write(number));
        game.PickUp(game.DroppedThingForTest(number));
        await Until(() => lies.Count == 0 && game.Dropped.Count == 0 && (got != null) != (pack.Lifted != null), "one of them to have it", 5);
        Check((got ?? pack.Lifted)!.Slots[1]?.Count == 7, $"one of them gets it, with all that was in it ({(got != null ? "the second" : "the first")})");

        if (got == null) Check(game.Sheet.CarriedId == "field_pouch", "on the pointer");
        pack.Hand = null;
        game.Sheet.UpdateBag();
        Lay("""{"Id":"bone_chip","Count":100000}""", spot + new Vector3(1, 0, 0));
        Lay("""{"Id":"no_such_thing"}""", spot);
        Lay("nonsense", spot);
        Lay($$"""{"Id":"{{ItemDatabase.All.First(i => i.IsNoDrop).Id}}"}""", spot);
        Lay("""{"Id":"silk_thread","Count":2}""", spot + new Vector3(500, 0, 0));
        await Until(() => game.Dropped.Count == 2, "the second player's things", 5);
        var (chips, thread) = (game.Dropped.MinBy(d => d.Key), game.Dropped.MaxBy(d => d.Key));
        Check(thread.Value.At.DistanceTo(spot) < 10, "nonsense is not kept, and nothing lands far from who drops it");
        // A game without that rule lays down a bag with a filled bag in it.
        got = null;
        var nest = new InventoryItem { Id = pouch.Id, Slots = new InventoryItem?[pouch.Slots.Length] };
        nest.Slots[0] = pouch;
        Lay(System.Text.Json.JsonSerializer.Serialize(nest), spot);
        await Until(() => got != null, "the bags to come back", 5);
        Check(game.Dropped.Count == 2 && got!.Slots[0]?.Slots[1]?.Count == 7, "a bag with a filled bag in it goes back to its owner, whole");
        // The first player has one of these already: the server hands it out, and the game puts it back.
        var lone = ItemDatabase.All.First(i => i.IsLore && !i.IsNoDrop && i.BagSlots == 0);
        friend.Tell(Msg.TakeDropped, w => w.Write(chips.Key));
        await Until(() => lies.Count == 1, "the second player to take one back", 5);
        Lay($$"""{"Id":"{{lone.Id}}"}""", spot + new Vector3(1, 0, 0));
        await Until(() => game.Dropped.Count == 2, "a single one", 5);
        chips = game.Dropped.MaxBy(d => d.Key);
        pack.Root.Slots[0] = new() { Id = lone.Id };
        game.PickUp(game.DroppedThingForTest(chips.Key));
        await Until(() => !game.Dropped.ContainsKey(chips.Key) && game.Dropped.Count == 2 && lies.Count == 2, "the bag to lie there again", 5);
        Check(pack.AllIds().Count() == 1 && game.Dropped.MaxBy(d => d.Key).Value.At.DistanceTo(chips.Value.At) < .1f, "what the first player may not have lies where it lay");
        pack.Root.Slots[0] = null;
        friend.Tell(Msg.TakeDropped, w => w.Write(game.Dropped.Keys.Max()));
        await Until(() => lies.Count == 1, "that to go", 5);
        Lay("""{"Id":"bone_chip","Count":100000}""", spot + new Vector3(1, 0, 0));
        await Until(() => game.Dropped.Count == 2, "the chips again", 5);
        chips = game.Dropped.MaxBy(d => d.Key);
        game.PickUp(game.DroppedThingForTest(chips.Key));
        await Until(() => game.Sheet.CarriedId == "bone_chip" && lies.Count == 1, "the first player to pick it up", 5);
        Check(pack.Root.Slots[0] == null && pack.Lifted!.Count == ItemDatabase.Get("bone_chip")!.StackLimit, "the first player picks up what the second has dropped, no more than a stack");
        // Something else comes while the pointer is busy.
        Lay("""{"Id":"silk_thread","Count":3}""", spot + new Vector3(1, 0, 0));
        await Until(() => game.Dropped.Count == 2, "one more", 5);
        game.PickUp(game.DroppedThingForTest(game.Dropped.Keys.Max()));
        await Until(() => pack.CountOf("silk_thread") == 3, "it to come along", 5);
        Check(pack.Lifted is { Id: "bone_chip" } && pack.Root.Slots[0] is { Id: "silk_thread", Count: 3 }, "with something on the pointer already it goes into the bags");
        pack.Hand = null;
        pack.Root.Slots[0] = null;
        game.Sheet.UpdateBag();

        // Coins.
        int money = game.Combat.CoinsCopper;
        game.Combat.AddCoins(5000);
        game.Sheet.CarryCoins(3210);
        Check(game.Sheet.DropOnGround() && game.Combat.CoinsCopper == money + 1790 && !game.Sheet.IsCarrying, "the first player drops coins");
        await Until(() => game.Dropped.Count == 2 && lies.Count == 2, "both to see them", 5);
        number = lies.Keys.Max();
        Check(!lies.ContainsKey(-1) && game.Dropped[number] is { Copper: 0, What.Id: "" }, "and are not told that they are coins");
        (got, gotCoins) = (null, 0);
        friend.Tell(Msg.TakeDropped, w => w.Write(number));
        game.PickUp(game.DroppedThingForTest(number));
        await Until(() => lies.Count == 1 && (gotCoins > 0) != game.Sheet.IsCarrying, "one of them to have the coins", 5);
        Check(got == null && gotCoins + game.Sheet.CarriedCoins == 3210 && game.Combat.CoinsCopper == money + 1790 + game.Sheet.CarriedCoins, $"both reach for them and one gets them ({gotCoins}, {game.Sheet.CarriedCoins})");
        game.Sheet.PutBack();
        void LayCoins(int copper, string text) => friend.Tell(Msg.LayDown, w => { w.Write(spot.X + 1); w.Write(spot.Y); w.Write(spot.Z); w.Write(copper); w.WriteText(text); });
        LayCoins(-500, "");
        LayCoins(0, "");
        LayCoins(77, """{"Id":"bone_chip","Count":5}""");
        await Until(() => game.Dropped.Count == 2, "the second player's coins", 5);
        money = game.Combat.CoinsCopper;
        game.PickUp(game.DroppedThingForTest(game.Dropped.Keys.Max()));
        await Until(() => game.Sheet.CarriedCoins == 77, "them on the pointer", 5);
        Check(game.Combat.CoinsCopper == money + 77 && pack.CountOf("bone_chip") == 0 && game.Dropped.Count == 1, "less than nothing is not kept, and coins are only coins");
        game.Sheet.PutBack();

        // From afar the server hands out nothing.
        got = null;
        walk(spot + new Vector3(60, 0, 0));
        await Until(() => game.OtherPlayers.Single().WorldX > spot.X + 40, "the second to leave", 5);
        friend.Tell(Msg.TakeDropped, w => w.Write(thread.Key));
        friend.Tell(Msg.LayDown, w => { w.Write(spot.X + 60); w.Write(spot.Y); w.Write(spot.Z); w.Write(0); w.WriteText("""{"Id":"bone_chip","Count":1}"""); });
        await Until(() => lies.Count == 2, "the answer", 5);
        Check(got == null && game.Dropped.ContainsKey(thread.Key), "nobody picks things up from afar");
        friend.Shared -= Hear;
        walk(spot + new Vector3(3, 0, 0));
        pack.Root = whole;
        game.Settings.ConfirmDrop = asks;
        game.Sheet.UpdateBag();
        game.Sheet.Close();
    }
}
