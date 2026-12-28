using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The number on a stack of items, part of <see cref="InventoryChecks"/>.</summary>
internal static class BadgeChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> Check, Action<Control, MouseButton> click, Action<Control, Control> drag, Func<Task> frames, Func<string, Task> capture)
    {
        var sheet = game.Sheet;
        var character = game.Character;
        var root = character.Inventory.Root;
        var bar = game.ActionBar;
        var before = bar.Snapshot();
        static StackBadge On(Node slot) => slot.FindChildren("*", "Label", true, false).OfType<StackBadge>().Single();
        void Shows(Node slot, string text, string what)
        {
            var badge = On(slot);
            var item = (Control)badge.GetParent();
            var (inner, outer) = (badge.GetGlobalRect(), item.GetGlobalRect());
            bool corner = text == "" || outer.Grow(.5f).Encloses(inner) && inner.GetCenter().X > outer.GetCenter().X && inner.GetCenter().Y > outer.GetCenter().Y;
            Check(badge.Text == text && badge.Visible == (text != "") && corner, $"{what} shows \"{badge.Text}\" in the corner");
        }

        Array.Clear(root.Slots);
        var meal = ItemDatabase.All.First(i => i.IsFood && i.StackLimit >= 20 && i.Click == null);
        root.Slots[0] = new() { Id = "bone_chip", Count = 20 };
        root.Slots[1] = new() { Id = "field_pouch", Slots = new InventoryItem?[ItemDatabase.Get("field_pouch")!.BagSlots] };
        root.Slots[1]!.Slots[0] = new() { Id = "silk_thread", Count = 7 };
        root.Slots[2] = new() { Id = meal.Id, Count = 12 };
        root.Slots[3] = new() { Id = "bone_chip", Count = 1 };
        var arrow = ItemDatabase.All.First(i => i.Fits(EquipSlot.Ammo) && i.StackLimit >= 20 && character.CannotEquip(i, EquipSlot.Ammo) == null);
        character.Equip(arrow.Id, EquipSlot.Ammo, 16);
        sheet.Open();
        sheet.ToggleBag(root.Slots[1]!);
        await frames();
        Shows(sheet.CellForTest(0), "20", "a stack in the inventory");
        Shows(sheet.CellForTest(3), "", "one alone");
        Shows(sheet.CellForTest(1), "", "a bag");
        Shows(sheet.BagWindows[0].CellForTest(0), "7", "a stack in a bag");
        Shows(sheet.EquipmentButton(EquipSlot.Ammo), "16", "a worn stack");
        drag(sheet.CellForTest(2), bar.SlotButtonForTest(6));
        await game.ToSignal(game.GetTree().CreateTimer(.3), SceneTreeTimer.SignalName.Timeout);
        Shows(bar.SlotButtonForTest(6), "12", "a stack on the hotbar");
        click(sheet.CellForTest(0), MouseButton.Left);
        await frames();
        await capture("badges");
        sheet.PutBack();
        root.Slots[0]!.Count = 3;
        sheet.UpdateBag();
        await frames();
        Shows(sheet.CellForTest(0), "3", "the smaller stack");

        var seller = game.Content.Npcs.First(n => n.IsAlive && n.Def.IsMerchant);
        var home = game.SpotForTest;
        game.SpotForTest = new Vector3(seller.WorldX, seller.WorldY + .2f, seller.WorldZ + 2f);
        game.OpenShopForTest(seller);
        game.Vendor.ShowTab(true);
        await frames();
        var numbers = game.Vendor.FindChildren("*", "Label", true, false).OfType<StackBadge>().Where(b => b.Visible).Select(b => b.Text).ToList();
        Check(numbers.Contains("3") && numbers.Contains("12") && numbers.Contains("7"), $"the merchant's Sell tab shows them ({string.Join(", ", numbers)})");
        await capture("badges_shop");
        game.Vendor.Close();
        game.SpotForTest = home;

        character.SetWornCount(EquipSlot.Ammo, 0);
        bar.Restore(before, []);
        Array.Clear(root.Slots);
        sheet.UpdateBag();
        sheet.Close();
    }
}
