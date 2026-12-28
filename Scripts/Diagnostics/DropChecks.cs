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

        // A place in the picture without windows and creatures.
        var view = game.GetViewport();
        Vector2 ground = default;
        var size = view.GetVisibleRect().Size;
        for (float y = .9f; y > .1f && ground == default; y -= .05f)
            for (float x = .95f; x > .3f && ground == default; x -= .05f)
            {
                point(size * new Vector2(x, y));
                if (view.GuiGetHoveredControl() == null && game.Actors.PickVisible(view.GetCamera3D(), size * new Vector2(x, y)) == null) ground = size * new Vector2(x, y);
            }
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
        await capture("dropped");

        var saved = System.Text.Json.JsonSerializer.Deserialize<WorldSave>(System.Text.Json.JsonSerializer.Serialize(game.CaptureWorld("test")))!;
        Check(saved.Dropped is { } kept && kept.Count == before + 2 && kept.Any(d => d.What.Slots.ElementAtOrDefault(0)?.Count == 3), "the zone's save has both");

        int Number(string id) => game.Dropped.Last(d => d.Value.What.Id == id).Key;
        game.PickUp(game.DroppedThingForTest(Number("field_pouch")));
        Check(root.Slots.Any(s => s?.Id == "field_pouch" && s.Slots[0]?.Count == 3), "the bag comes back full");
        var whole = pack.Root;
        pack.Root = new() { Slots = [new() { Id = bound.Id }] };
        game.PickUp(game.DroppedThingForTest(Number("bone_chip")));
        Check(game.Dropped.Count == before + 1, "a full inventory leaves things where they are");
        pack.Root = whole;

        click(sheet.CellForTest(2), MouseButton.Left);
        World();
        Check(!sure.Visible && root.Slots[2]?.Id == bound.Id && sheet.IsCarrying, $"{bound.Name} is No Drop and stays");
        click(sheet.DeleteForTest, MouseButton.Left);
        Check(sure.Visible && sure.TitleForTest == $"Delete {bound.Name}?", "but it can be deleted, after a question");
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
        var lies = new Dictionary<int, (string Item, int Count, Vector3 At)>();
        InventoryItem? got = null;
        void Hear(Msg kind, BinaryReader r)
        {
            if (kind != Msg.Dropped) return;
            switch ((DropNews)r.ReadByte())
            {
                case DropNews.Lies:
                    for (int n = r.ReadUInt16(); n > 0; n--) lies[r.ReadInt32()] = (r.ReadString(), r.ReadInt32(), new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()));
                    break;
                case DropNews.Gone: lies.Remove(r.ReadInt32()); break;
                case DropNews.Yours: got = GameplaySession.ReadDropped(r.ReadText()); break;
            }
        }
        friend.Shared += Hear;
        void Lay(string text, Vector3 at) => friend.Tell(Msg.LayDown, w => { w.Write(at.X); w.Write(at.Y); w.Write(at.Z); w.WriteText(text); });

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
        Check(game.Sheet.IsCarrying && game.Sheet.DropOnGround() && pack.Root.Slots[0] == null, "the first player drops a bag");
        await Until(() => lies.Count == 1 && game.Dropped.Count == 1, "both to see it", 5);
        Check(lies.Values.Single().Item == "field_pouch" && game.Dropped.Values.Single().What.Slots.Length == 0, "both see it, but not what is in it");

        // Both reach for it at the same moment.
        int number = lies.Keys.Single();
        friend.Tell(Msg.TakeDropped, w => w.Write(number));
        game.PickUp(game.DroppedThingForTest(number));
        await Until(() => lies.Count == 0 && game.Dropped.Count == 0 && (got != null) != (pack.Root.Slots[0] != null), "one of them to have it", 5);
        Check((got ?? pack.Root.Slots[0])!.Slots[1]?.Count == 7, $"one of them gets it, with all that was in it ({(got != null ? "the second" : "the first")})");

        pack.Root.Slots[0] = null;
        Lay("""{"Id":"bone_chip","Count":100000}""", spot + new Vector3(1, 0, 0));
        Lay("""{"Id":"no_such_thing"}""", spot);
        Lay("nonsense", spot);
        Lay($$"""{"Id":"{{ItemDatabase.All.First(i => i.IsNoDrop).Id}}"}""", spot);
        Lay("""{"Id":"silk_thread","Count":2}""", spot + new Vector3(500, 0, 0));
        await Until(() => game.Dropped.Count == 2, "the second player's things", 5);
        var (chips, thread) = (game.Dropped.First(d => d.Value.What.Id == "bone_chip"), game.Dropped.First(d => d.Value.What.Id == "silk_thread"));
        Check(chips.Value.What.Count == ItemDatabase.Get("bone_chip")!.StackLimit && thread.Value.At.DistanceTo(spot) < 10, "nonsense is not kept, and nothing lands far from who drops it");
        game.PickUp(game.DroppedThingForTest(chips.Key));
        await Until(() => pack.Root.Slots[0] is { Id: "bone_chip" } && lies.Count == 1, "the first player to pick it up", 5);
        Check(true, "the first player picks up what the second has dropped");

        // From afar the server hands out nothing.
        got = null;
        walk(spot + new Vector3(60, 0, 0));
        await Until(() => game.OtherPlayers.Single().WorldX > spot.X + 40, "the second to leave", 5);
        friend.Tell(Msg.TakeDropped, w => w.Write(thread.Key));
        friend.Tell(Msg.LayDown, w => { w.Write(spot.X + 60); w.Write(spot.Y); w.Write(spot.Z); w.WriteText("""{"Id":"bone_chip","Count":1}"""); });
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
