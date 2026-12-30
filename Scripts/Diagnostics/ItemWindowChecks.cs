using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The windows of single items that a right-click opens. CAMP_CHECK_INVENTORY_ONLY=windows runs only this in a private world, =1 with the
/// rest, and CAMP_CHECK_ONLINE_ONLY=hover on a server.
/// </summary>
internal static class ItemWindowChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> Check, Func<string, Task> capture)
    {
        var (sheet, who, view, windows) = (game.Sheet, game.Character, game.GetViewport(), game.ItemPanels);
        var root = who.Inventory.Root;
        var whole = root.Slots.ToArray();
        var gear = who.EquippedItemIds.ToDictionary(e => e.Key, e => (e.Value, who.EquippedCount(e.Key), who.EquippedUsed(e.Key)));
        async Task Frames(int n = 3) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Look() { await game.ToSignal(game.GetTree().CreateTimer(.4), SceneTreeTimer.SignalName.Timeout); await Frames(); }
        void Move(Vector2 to, bool held = false) => view.PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to, ButtonMask = held ? MouseButtonMask.Left : 0 }, true);
        void Button(Vector2 at, MouseButton button, bool down, bool shift = false) => view.PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = button, Pressed = down, ShiftPressed = shift }, true);
        void ClickAt(Vector2 at, MouseButton button = MouseButton.Left, bool shift = false) { Move(Vector2.One); Move(at); Button(at, button, true, shift); Button(at, button, false, shift); }
        void Click(Control what, MouseButton button = MouseButton.Left, bool shift = false) => ClickAt(what.GetGlobalRect().GetCenter(), button, shift);
        void Escape() => game._UnhandledInput(new InputEventKey { Keycode = Key.Escape, PhysicalKeycode = Key.Escape, Pressed = true });
        string Text(ItemWindow w) => string.Join("\n~\n", w.CardsForTest.Select(c => c.TextForTest));
        async Task CloseAll() { foreach (var w in windows.All) w.Close(); await Frames(); }

        sheet.Close();
        foreach (var bag in sheet.BagWindows.ToArray()) bag.Close();
        await CloseAll();
        foreach (var slot in who.EquippedItemIds.Keys.ToList()) who.Unequip(slot);
        bool Fine(ItemDef i) => i.EqNumber != 0 && who.CannotEquip(i, i.Slot) == null && i is { RecommendedLevel: 0, IsLore: false };
        var rings = ItemDatabase.All.Where(i => i.Slot == EquipSlot.Finger1 && i.Stats.Count >= 3 && Fine(i)).Take(3).ToList();
        var beads = ItemDatabase.Get("prayer_beads")!;
        var food = ItemDatabase.All.First(i => i.IsFood && i.StackLimit > 5);
        var bone = ItemDatabase.Get("bone_chip")!;
        who.Equip(rings[0].Id, EquipSlot.Finger1);
        who.Equip(rings[1].Id, EquipSlot.Finger2);
        Array.Clear(root.Slots);
        root.Slots[0] = new() { Id = rings[2].Id };
        root.Slots[1] = new() { Id = beads.Id };
        root.Slots[2] = new() { Id = bone.Id, Count = 7 };
        root.Slots[3] = new() { Id = "field_pouch", Slots = new InventoryItem?[ItemDatabase.Get("field_pouch")!.BagSlots] };
        root.Slots[4] = new() { Id = food.Id, Count = 3 };
        root.Slots[5] = new() { Id = bone.Id, Count = 2 };
        sheet.Open();
        sheet.UpdateBag();
        await Frames();

        // Everything the description says, and several at once.
        Move(sheet.CellForTest(0).GetGlobalRect().GetCenter());
        var tip = HoverCard.CardsForTest(game).Select(c => c.TextForTest).ToList();
        Click(sheet.CellForTest(0), MouseButton.Right);
        await Frames();
        Check(windows.All.Count == 1 && HoverCard.CardsForTest(game).Count == 0, "a right-click opens the item's window and takes the description away");
        var ring = windows.All[0];
        Check(tip.Count == 3 && ring.CardsForTest.Select(c => c.TextForTest).SequenceEqual(tip), "it says all that the description does, beside both worn rings");
        Check(!ring.UseForTest.Visible && ring.CompareForTest.Visible, "a ring without a spell has nothing to use");
        Click(sheet.CellForTest(1), MouseButton.Right);
        Click(sheet.CellForTest(2), MouseButton.Right);
        Click(sheet.CellForTest(5), MouseButton.Right);
        Click(sheet.EquipmentButton(EquipSlot.Finger1), MouseButton.Right);
        await Frames();
        var all = windows.All;
        var frame = view.GetVisibleRect();
        Check(all.Count == 5 && all.Select(w => w.FrameForTest.GetGlobalRect().Position).Distinct().Count() == 5 && all.All(w => frame.Encloses(w.FrameForTest.GetGlobalRect())), $"five windows at once, each at its own place on the screen ({all.Count})");
        Check(all[4].CardsForTest.Count == 1 && Text(all[4]).StartsWith(rings[0].Name), "worn gear is not compared with itself");
        await capture("item-windows");
        Click(sheet.CellForTest(0), MouseButton.Right);
        await Frames();
        Check(windows.All.Count == 5 && windows.All[^1] == ring && ring.Layer >= windows.All.Max(w => w.Layer), "the same item comes to the front instead of opening twice");

        // Compare, move, close.
        float wide = ring.FrameForTest.Size.X;
        Click(ring.CompareForTest);
        await Frames();
        Check(ring.CardsForTest.Count == 1 && ring.FrameForTest.Size.X < wide, "Compare hides the worn rings");
        Click(ring.CompareForTest);
        await Frames();
        Check(ring.CardsForTest.Count == 3, "and shows them again");
        var before = ring.FrameForTest.GetGlobalRect().Position;
        var grip = before + new Vector2(150, 40);
        Move(grip); Button(grip, MouseButton.Left, true);
        Move(grip + new Vector2(20, 20), true); Move(grip + new Vector2(60, 200), true);
        Button(grip + new Vector2(60, 200), MouseButton.Left, false);
        await Frames();
        Check((ring.FrameForTest.GetGlobalRect().Position - before - new Vector2(60, 200)).Length() < 15, "it moves with the pointer");
        Click(ring.CloseForTest);
        await Frames();
        Check(windows.All.Count == 4 && !windows.All.Contains(ring), "its cross closes only that one");

        // An item that changes, moves or goes while its window is open.
        var beadWindow = windows.All.First(w => Text(w).StartsWith(beads.Name));
        for (int i = 0; i < 30; i++) game.Combat.Tick(.1f);
        who.TakeDamage(who.Hp / 2);
        int charges = beads.ChargesLeft(0);
        Check(beadWindow.UseForTest is { Visible: true, Disabled: false } && Text(beadWindow).Contains($"{charges} of {charges}"), "an item with charges has the button Use");
        beadWindow.ToFront();
        await Frames();
        int hurt = who.Hp;
        Click(beadWindow.UseForTest);
        await Look();
        Check(who.Hp > hurt && root.Slots[1]?.Used == 1 && Text(beadWindow).Contains($"{charges - 1} of {charges}"), "which uses it, and the window shows the charges left");
        root.Slots[7] = root.Slots[1];
        root.Slots[1] = null;
        await Look();
        Check(!beadWindow.UseForTest.Disabled, "it still can after the item was moved");
        root.Slots[7] = null;
        await Look();
        Check(beadWindow.UseForTest.Disabled && Text(beadWindow).StartsWith(beads.Name), "and not once the item is gone, though the window stays");
        root.Slots[8] = new() { Id = beads.Id, Used = 2 };
        await Look();
        Check(Text(beadWindow).Contains($"{charges - 2} of {charges}"), "another of its kind takes its place");

        // A mythical item says so, and who had it first.
        await CloseAll();
        var plate = ItemDatabase.Get("sleepers_breastplate")!;
        var known = who.FirstLooted;
        root.Slots[9] = new() { Id = plate.Id };
        who.FirstLooted = _ => null;
        sheet.UpdateBag();
        await Frames();
        Move(sheet.CellForTest(9).GetGlobalRect().GetCenter());
        await Frames();
        string bare = HoverCard.CardsForTest(game)[0].TextForTest;
        Check(bare.StartsWith(plate.Name + "\nMythical\n") && !bare.Contains("First looted") && !bare.Contains("only one") && !bare.Contains("Kerafyrm"), "a mythical item says so right under its name");
        Check(HoverCard.CardsForTest(game)[0].GetNodeOrNull("MythicalBorder") is Control edge && edge.Size.X > HoverCard.CardsForTest(game)[0].Size.X, "its border sparkles");
        Click(sheet.CellForTest(9), MouseButton.Right);
        await Frames();
        who.FirstLooted = _ => ("Fippy", new DateTimeOffset(new DateTime(2026, 12, 29, 21, 5, 0, DateTimeKind.Local)).ToUnixTimeMilliseconds());
        await Look();
        Check(windows.All.Count == 1 && Text(windows.All[0]).Contains("First looted by Fippy on December 29, 2026 at 9:05 PM") && windows.All[0].FrameForTest.GetNodeOrNull("MythicalBorder") != null, "and its window who looted it first, and when");
        windows.All[0].ToFront();
        Move(sheet.CellForTest(9).GetGlobalRect().GetCenter() + Vector2.One * 2);
        await Look();
        await capture("item-mythical");
        root.Slots[9] = null;
        who.FirstLooted = known;

        // Escape, one at a time, before the character window.
        await CloseAll();
        Click(sheet.CellForTest(4), MouseButton.Right);
        Click(sheet.CellForTest(2), MouseButton.Right);
        await Frames();
        Check(windows.All.Count == 2 && windows.All[0].UseForTest.Text == ItemCards.Verb(food), "food is eaten");
        Escape();
        await Frames();
        Check(windows.All.Count == 1 && Text(windows.All[0]).StartsWith(food.Name) && sheet.IsOpen, "Escape closes the window in front");
        sheet.Close();
        await Frames();
        Check(windows.All.Count == 1, "closing the character window leaves the others open");
        Escape();
        await Frames();
        Check(windows.All.Count == 0 && !game.Escape.IsOpen, "and Escape closes the last");
        sheet.Open();
        await Frames();

        // A bag opens as before, and its own window with Shift.
        Click(sheet.CellForTest(3), MouseButton.Right);
        await Frames();
        Check(sheet.BagWindows.Count == 1 && windows.All.Count == 0, "a right-click still opens a bag");
        Click(sheet.CellForTest(3), MouseButton.Right, shift: true);
        await Frames();
        Check(sheet.BagWindows.Count == 1 && windows.All.Count == 1 && Text(windows.All[0]).Contains("slots"), "with Shift it opens the bag's description");
        sheet.BagWindows[0].Close();

        // More of them than there are layers for windows.
        await CloseAll();
        var many = ItemDatabase.All.Where(Fine).Take(20).ToList();
        foreach (var item in many) windows.Open(new(who, item, null, []));
        await Frames();
        Check(windows.All.Count == 20, "twenty windows are open");
        foreach (int n in new[] { 3, 11 })
        {
            var low = windows.All[n];
            low.ToFront();
            await Frames();
            Check(windows.All[^1] == low && windows.All.All(w => w.Layer <= low.Layer), $"number {n + 1} of them comes to the front");
            Move(Vector2.One);
            Move(low.FrameForTest.GetGlobalRect().GetCenter());
            var under = view.GuiGetHoveredControl();
            Check(under != null && (under == low.FrameForTest || low.IsAncestorOf(under)), "and takes the pointer");
        }
        await capture("item-windows-many");
        await CloseAll();

        // A merchant's goods and what another player wears belong to somebody else.
        if (game.Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Def.IsMerchant) is { } seller)
        {
            var home = game.SpotForTest;
            game.SpotForTest = new Vector3(seller.WorldX, seller.WorldY + .2f, seller.WorldZ + 2f);
            game.OpenShopForTest(seller);
            await Frames();
            var row = game.Vendor.FindChildren("*", "PanelContainer", true, false).OfType<PanelContainer>().First(r => r.IsVisibleInTree() && r.FindChildren("*", "TextureRect", true, false).Count > 0 && r.GetGlobalRect().Size.Y < 200);
            string goods = row.FindChildren("*", "Label", true, false).OfType<Label>().First(l => ItemDatabase.All.Any(i => i.Name == l.Text)).Text;
            ClickAt(row.GetGlobalRect().Position + new Vector2(row.GetGlobalRect().Size.X * .4f, row.GetGlobalRect().Size.Y / 2), MouseButton.Right);
            await Frames();
            Check(windows.All.Count == 1 && Text(windows.All[0]).StartsWith(goods) && !windows.All[0].UseForTest.Visible, $"a merchant's {goods} has a window without a button to use it");
            game.Vendor.Close();
            game.SpotForTest = home;
            await CloseAll();
        }
        game.InspectPanel.Open("Somebody", "", InspectWindow.Pack(who));
        await Frames();
        var worn = game.InspectPanel.CellsForTest.First(c => c.Stack?.Id == rings[1].Id);
        Click(worn.Button, MouseButton.Right);
        await Frames();
        Check(windows.All.Count == 1 && Text(windows.All[0]).StartsWith(rings[1].Name) && windows.All[0].CardsForTest.Count == 3, "what another player wears opens too, compared with the player's own");
        game.InspectPanel.Hide();
        await CloseAll();

        // A link in the chat.
        sheet.Close();
        game.ChatInput($"/say {ItemLinks.To(rings[2])}{ItemLinks.To(rings[2])}{ItemLinks.To(rings[2])}");
        await Frames(6);
        // A text asks for the place of the real pointer. Whoever works in another window keeps theirs where it is.
        var feed = game.Chat.PanelsForTest[0].GetChildren().OfType<RichTextLabel>().First();
        var area = feed.GetGlobalRect();
        var spot = area.GetCenter();
        if (DisplayServer.GetName() == "headless" || !DisplayServer.WindowIsFocused()) feed.EmitSignal(RichTextLabel.SignalName.MetaHoverStarted, rings[2].Id);
        else
            for (float y = area.End.Y - 8; HoverCard.CardsForTest(game).Count == 0 && y > area.Position.Y; y -= 8)
            {
                spot = new(area.Position.X + 60, y);
                view.WarpMouse(spot);
                await Frames(2);
                Move(spot);
            }
        Check(HoverCard.CardsForTest(game) is [var card, ..] && card.TextForTest.StartsWith(rings[2].Name), "the link in the chat was found");
        Button(spot, MouseButton.Right, true);
        Button(spot, MouseButton.Right, false);
        await Frames();
        Check(windows.All.Count == 1 && Text(windows.All[0]).StartsWith(rings[2].Name), "a right-click on a link in the chat opens a window");
        await CloseAll();

        Move(Vector2.One);
        foreach (var slot in who.EquippedItemIds.Keys.ToList()) who.Unequip(slot);
        foreach (var (slot, (id, count, used)) in gear) who.Equip(id, slot, count, used);
        whole.CopyTo(root.Slots, 0);
        sheet.UpdateBag();
        sheet.Close();
    }
}
