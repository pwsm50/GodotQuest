using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Items on a hotbar, with the pointer. InventoryChecks runs this at its end, with its own bags empty.</summary>
internal static class HotbarItemChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> Check, Action<Control, MouseButton> click, Action<Control, Control> drag, Func<Task> frames)
    {
        var sheet = game.Sheet;
        var character = game.Character;
        var root = character.Inventory.Root;
        var bar = game.ActionBar;
        var before = bar.Snapshot();
        Array.Clear(root.Slots);
        var pouch = new InventoryItem { Id = "field_pouch", Slots = new InventoryItem?[ItemDatabase.Get("field_pouch")!.BagSlots], Window = new() { X = .5f, Y = .3f } };
        root.Slots[0] = pouch;
        var beads = ItemDatabase.Get("prayer_beads")!;
        int charges = beads.Click!.Charges;
        pouch.Slots[0] = new() { Id = beads.Id, Used = charges - 2 };
        pouch.Slots[1] = new() { Id = "bone_chip", Count = 4 };
        character.Unequip(EquipSlot.Neck);
        var start = bar.Snapshot();
        Array.Fill(start[0].Slots, "");
        start[0].Slots[0] = "item:field_pouch";
        bar.Restore(start, []);
        await frames();
        click(bar.SlotButtonForTest(0), MouseButton.Left);
        await frames();
        Check(sheet.BagWindows.Count == 1 && sheet.BagWindows[0].Container == pouch, "a bag on the hotbar opens");
        var cells = sheet.BagWindows[0];
        string On(int slot) => bar.Snapshot()[0].Slots[slot];

        drag(cells.CellForTest(0), bar.SlotButtonForTest(3));
        Check(On(3) == "item:prayer_beads" && pouch.Slots[0]?.Id == beads.Id && !sheet.IsCarrying, "an item dragged to the hotbar stays in its bag");
        drag(cells.CellForTest(1), bar.SlotButtonForTest(4));
        Check(On(4) == "" && pouch.Slots[1]?.Count == 4, "what cannot be used does not go there");
        click(cells.CellForTest(0), MouseButton.Left);
        Check(sheet.IsCarrying, "the item is picked up");
        click(bar.SlotButtonForTest(5), MouseButton.Left);
        Check(On(5) == "item:prayer_beads" && !sheet.IsCarrying && pouch.Slots[0]?.Used == charges - 2, "and a click puts it on the hotbar without using it");
        await frames();
        Check(bar.CountForTest(3)?.Text == "2", $"the slot shows its charges ({bar.CountForTest(3)?.Text})");

        void Later() { for (int i = 0; i < 4; i++) game.Combat.Tick(.1f); }
        async Task Shown() => await game.ToSignal(game.GetTree().CreateTimer(.3), SceneTreeTimer.SignalName.Timeout);
        character.RestoreAll();
        character.TakeDamage(character.Hp / 2);
        int hurt = character.Hp;
        Later();
        click(bar.SlotButtonForTest(3), MouseButton.Left);
        Check(character.Hp > hurt && pouch.Slots[0]?.Used == charges - 1, "a click on the slot uses the item");
        Later();
        game.ChatInput("/cast 4");
        Check(pouch.Slots[0]?.Used == charges, "and so does /cast with its number");
        await Shown();
        Check(bar.CountForTest(3)?.Text == "0", "an empty one shows no charges");
        pouch.Slots[2] = new() { Id = beads.Id };
        Later();
        click(bar.SlotButtonForTest(3), MouseButton.Left);
        Check(pouch.Slots[2]?.Used == 1, "a charged one goes before an empty one");

        drag(bar.SlotButtonForTest(3), bar.SlotButtonForTest(6));
        Check(On(6) == "item:prayer_beads" && On(3) == "", "an item moves between slots");
        pouch.Slots[0] = pouch.Slots[2] = null;
        sheet.UpdateBag();
        click(bar.SlotButtonForTest(6), MouseButton.Left);
        await Shown();
        Check(On(6) == "item:prayer_beads" && bar.CountForTest(6)?.Text == "0", "the slot waits for the next one when all are gone");
        click(bar.SlotButtonForTest(6), MouseButton.Right);
        Check(On(6) == "", "a right-click clears it");
        click(bar.SlotButtonForTest(0), MouseButton.Left);
        Check(sheet.BagWindows.Count == 0, "the bag closes from the hotbar");

        // The other item stays on the pointer while this one tells about it.
        var eye = ItemDatabase.All.First(i => Game.Combat.CombatEngine.Identifies(i) && i.Click!.Rule == ItemClickRule.Anywhere);
        var known = ItemDatabase.All.First(i => i.Story != "" && !i.IsNoRent);
        root.Slots[1] = new() { Id = eye.Id };
        root.Slots[2] = new() { Id = known.Id };
        character.SetLevel(60);
        sheet.Open();
        await frames();
        void Told() { for (int i = 0; i < 200 && game.Combat.IsCasting; i++) game.Combat.Tick(.1f); Later(); }
        click(sheet.CellForTest(1), MouseButton.Right);
        var own = game.ItemPanels.All[^1];
        click(own.UseForTest, MouseButton.Left);
        own.Close();
        Check(!game.Combat.IsCasting, $"{eye.Name} wants an item first");
        click(sheet.CellForTest(2), MouseButton.Left);
        click(sheet.CellForTest(1), MouseButton.Right);
        Told();
        Check(sheet.IsCarrying && game.Chat.Texts.Any(t => t.Contains($"{known.Name}: {known.Story}")), $"and then tells about it ({known.Name}: {known.Story})");
        sheet.PutBack();
        bar.Restore(before, []);
        Array.Clear(root.Slots);
        sheet.UpdateBag();
    }
}
