using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>What fits into which bag, part of <see cref="InventoryChecks"/>.</summary>
internal static class SizeChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> check, Action<Control, MouseButton> click, Action<Control, Control> drag, Func<Task> frames, Func<string, Task> capture)
    {
        static ItemDef Named(string name) => ItemDatabase.All.First(i => i.Name == name && i.EqNumber != 0);
        static InventoryItem Of(ItemDef item, int count = 1) => new() { Id = item.Id, Count = count, Slots = new InventoryItem?[item.BagSlots] };
        var (pouch, pack, wrist) = (Named("Belt Pouch"), Named("Backpack"), Named("Wrist Pouch"));
        var (shield, sword, bone) = (Named("Tower Shield"), Named("Rusty Long Sword"), ItemDatabase.Get("bone_chip")!);
        check(pouch.BagFits == ItemSize.Small && pack.BagFits == ItemSize.Large && wrist.BagFits == ItemSize.Tiny && pack.Size == ItemSize.Large
            && shield.Size == ItemSize.Large && sword.Size == ItemSize.Medium && bone.Size == ItemSize.Small, "the sizes are those of EverQuest");

        var who = game.Character;
        var sheet = game.Sheet;
        var bags = who.Inventory;
        var root = bags.Root;
        var (kept, late) = (root.Slots, bags.Overflow.ToList());
        bags.Overflow.Clear();
        root.Slots = new InventoryItem?[kept.Length];
        void Fill(params InventoryItem?[] slots) { Array.Clear(root.Slots); slots.CopyTo(root.Slots, 0); sheet.UpdateBag(); }

        // By the rules alone.
        InventoryItem small = Of(pouch), big = Of(pack);
        Fill(small, big, Of(sword), Of(shield), Of(bone, 7));
        check(!bags.Move(root, 2, small, 0) && root.Slots[2]?.Id == sword.Id, "a sword stays out of a belt pouch");
        check(bags.Move(root, 2, big, 0) && bags.Move(root, 3, big, 1), "a backpack takes it, and a tower shield");
        check(bags.Move(root, 4, small, 0) && small.Slots[0]?.Count == 7, "a pouch takes bones");
        check(!bags.Move(small, 0, big, 0) && small.Slots[0]?.Id == bone.Id && big.Slots[0]?.Id == sword.Id, "no trade that would push the sword into the pouch");
        check(bags.StoreAt(small, 1, sword.Id) == 1 && small.Slots[1] == null, "nor a new one");

        // Where the first free places are too small, a thing goes on to the next, and what fits nowhere waits.
        InventoryItem?[] Pouches() => Enumerable.Range(0, root.Slots.Length).Select(_ => Of(pouch)).ToArray();
        Fill(Pouches());
        root.Slots[^1] = Of(pack);
        check(bags.Store(sword.Id) == 0 && root.Slots[^1]!.Slots[0]?.Id == sword.Id, "a new sword passes the pouches and lands in the backpack");
        check(bags.HasRoom([sword.Id, shield.Id, bone.Id]) && !bags.HasRoom(sword.Id, pack.BagSlots), "room is counted by size");
        Fill(Pouches());
        check(!bags.HasRoom(sword.Id) && bags.HasRoom(bone.Id) && bags.NoRoomFor(sword.Id).Contains("too large") && bags.Gain(sword.Id) == 1, "among pouches there is none for a sword");
        bags.Receive(Of(sword));
        check(bags.Overflow.SequenceEqual([sword.Id]), "one that was the player's before waits");
        root.Slots[0] = null;
        bags.Recover();
        check(bags.Overflow.Count == 0 && root.Slots[0]?.Id == sword.Id, "and comes when a place is free");

        // From before there were sizes.
        InventoryItem old = Of(pouch);
        (old.Slots[0], old.Slots[1]) = (Of(shield), Of(bone, 3));
        Fill(old);
        var back = System.Text.Json.JsonSerializer.Deserialize<InventoryItem>(System.Text.Json.JsonSerializer.Serialize(root))!;
        check(back.Slots[0]!.Slots[0]?.Id == shield.Id, "a tower shield in a pouch from an older save is still there");
        check(bags.Move(old, 0, old, 2) && bags.Move(old, 2, old, 1) && old.Slots[1]?.Id == shield.Id && old.Slots[2]?.Count == 3, "it can change places inside");
        check(bags.Move(old, 1, root, 3) && !bags.Move(root, 3, old, 1) && root.Slots[3]?.Id == shield.Id, "and come out, but not go back in");
        check(Inventory.Sound(new() { Id = pouch.Id, Slots = [Of(sword)] })?.Slots[0]?.Id == sword.Id, "a trade keeps what lies in such a bag");

        // With the pointer, and with worn gear.
        var hand = who.GetEquippedItem(EquipSlot.MainHand)?.Id;
        var other = who.GetEquippedItem(EquipSlot.OffHand)?.Id;
        who.Unequip(EquipSlot.OffHand);
        var knife = ItemDatabase.All.First(i => i.IsWeapon && i.Size == ItemSize.Small && i.EqNumber != 0 && who.CannotEquip(i, EquipSlot.MainHand) == null && i.StackLimit <= 1);
        var blade = ItemDatabase.All.First(i => i.IsWeapon && !i.IsTwoHanded() && i.Size == ItemSize.Medium && i.EqNumber != 0 && who.CannotEquip(i, EquipSlot.MainHand) == null && i.StackLimit <= 1);
        who.Equip(blade.Id, EquipSlot.MainHand);
        small = Of(pouch);
        small.Slots[0] = Of(knife);
        Fill(small, Of(sword));
        sheet.Open();
        sheet.ToggleBag(small);
        await frames();
        drag(sheet.CellForTest(1), sheet.BagWindows[0].CellForTest(1));
        await frames();
        check(root.Slots[1]?.Id == sword.Id && small.Slots[1] == null, "dragging the sword into the pouch changes nothing");
        sheet.PutBack();
        click(sheet.BagWindows[0].CellForTest(0), MouseButton.Left);
        click(sheet.EquipmentButton(EquipSlot.MainHand), MouseButton.Left);
        await frames();
        check(who.GetEquippedItem(EquipSlot.MainHand) == knife && small.Slots[0] == null && root.Slots.Any(s => s?.Id == blade.Id), "a worn blade that is too large for the pouch goes to another place when a knife from it is worn");
        sheet.PutBack();
        await capture("bag_sizes");

        // Onto the icon of a container, closed or open.
        InventoryItem Inner(params InventoryItem?[] held) { var bag = Of(pouch); held.CopyTo(bag.Slots, 0); return bag; }
        int most = bone.StackLimit;
        small = Inner(null, Of(bone, most - 3));
        Fill(small, Of(bone, 7), Of(sword));
        await frames();
        drag(sheet.CellForTest(1), sheet.CellForTest(0));
        check(root.Slots[0] == small && root.Slots[1] == null && small.Slots[1]!.Count == most && small.Slots[0]?.Count == 4, "dragged onto a pouch, bones join the stack inside and the rest takes a free place");
        click(sheet.CellForTest(2), MouseButton.Left);
        click(sheet.CellForTest(0), MouseButton.Left);
        check(root.Slots[0]?.Id == sword.Id && root.Slots[2] == small && !sheet.IsCarrying, "a sword that is too large changes places with the pouch");
        small = Inner(Enumerable.Range(0, pouch.BagSlots).Select(i => Of(bone, i == 0 ? most - 2 : most)).ToArray());
        Fill(small, Of(bone, 5));
        click(sheet.CellForTest(1), MouseButton.Left);
        click(sheet.CellForTest(0), MouseButton.Left);
        check(small.Slots.All(s => s!.Count == most) && root.Slots[1]?.Count == 3 && root.Slots[0] == small, "into a pouch that is nearly full goes what fits, and the rest stays");
        sheet.PutBack();
        click(sheet.CellForTest(1), MouseButton.Left);
        click(sheet.CellForTest(0), MouseButton.Left);
        check(root.Slots[0]?.Count == 3 && root.Slots[1] == small, "with a full one it changes places");
        small = Inner();
        big = Of(pack);
        Fill(small, big);
        bags.Hand = new() { Slots = [Of(bone, 6)] };
        sheet.UpdateBag();
        click(sheet.CellForTest(0), MouseButton.Left);
        check(small.Slots[0]?.Count == 6 && bags.Lifted == null && !sheet.IsCarrying, "what came from the ground goes in as well");
        who.Equip(knife.Id, EquipSlot.MainHand);
        await frames();
        drag(sheet.EquipmentButton(EquipSlot.MainHand), sheet.CellForTest(0));
        check(who.GetEquippedItem(EquipSlot.MainHand) == null && small.Slots[1]?.Id == knife.Id, "and worn gear");
        // Only empty bags go into bags, and there they stay closed.
        drag(sheet.CellForTest(0), sheet.CellForTest(1));
        check(!big.Contents().Any() && root.Slots.Contains(small) && small.Slots[0]?.Count == 6, "a filled pouch does not go into a backpack");
        Fill(small, big);
        while (sheet.BagWindows.Count > 0) sheet.ToggleBag(sheet.BagWindows[0].Container);
        sheet.ToggleBag(big);
        await frames();
        drag(sheet.CellForTest(0), sheet.BagWindows[0].CellForTest(1));
        check(root.Slots[0] == small && big.Slots[1] == null, "nor into one of its slots");
        sheet.PutBack();
        var held = small.Slots;
        small.Slots = new InventoryItem?[held.Length];
        drag(sheet.CellForTest(0), sheet.CellForTest(1));
        check(root.Slots[0] == null && big.Slots[0] == small, "an empty one does");
        root.Slots[0] = Of(bone, 5);
        sheet.UpdateBag();
        await frames();
        click(sheet.BagWindows[0].CellForTest(0), MouseButton.Right);
        sheet.ToggleBag(small);
        check(sheet.BagWindows.Count == 1, "in there it cannot be opened");
        check(bags.StoreAt(small, 0, bone.Id) == 1 && !bags.Move(root, 0, small, 0) && !bags.Split(root, 0, small, 0, 2) && !small.Contents().Any(), "nor filled");
        root.Slots[0] = null;
        for (int i = 1; i < big.Slots.Length; i++) big.Slots[i] = Of(bone, most);
        for (int i = 2; i < root.Slots.Length; i++) root.Slots[i] = Of(sword);
        root.Slots[0] = Of(sword);
        check(!bags.HasRoom(bone.Id) && bags.Store(bone.Id) == 1 && !small.Contents().Any(), "what comes in does not go there by itself either");

        // A character from before that rule: everything is still there and comes out with the bag.
        small.Slots = held;
        root.Slots[0] = null;
        var before = System.Text.Json.JsonSerializer.Deserialize<Inventory>(System.Text.Json.JsonSerializer.Serialize(bags))!;
        before.Recover();
        check(before.AllIds().Order().SequenceEqual(bags.AllIds().Order()) && before.Root.Slots[1]!.Slots[0]!.Slots[0]?.Count == 6, "a filled bag in a bag from an older save keeps its things");
        check(!bags.HasRoom(new List<InventoryItem> { small, small }) && bags.HasRoom(new List<InventoryItem> { small }), "a filled bag needs a place of the inventory itself");
        bags.OpenOffer(8);
        check(!bags.Move(root, 1, bags.Offer!, 0), "a bag with a filled one in it cannot be traded");
        bags.CloseOffer();
        sheet.UpdateBag();
        await frames();
        drag(sheet.BagWindows[0].CellForTest(0), sheet.CellForTest(0));
        check(root.Slots[0] == small && big.Slots[0] == null && small.Slots[0]?.Count == 6, "it can be taken out");

        // All at once.
        Fill(small, big, Of(pouch), Of(sword));
        big.Slots[0] = Of(pouch);
        while (sheet.BagWindows.Count > 0) sheet.ToggleBag(sheet.BagWindows[0].Container);
        foreach (var bag in new[] { small, big, root.Slots[2]! }) bag.Window = null;
        sheet.ToggleBag(big);
        sheet.ToggleAllBags();
        await frames();
        check(sheet.BagWindows.Count == 3 && !sheet.BagWindows.Any(w => w.Container == big.Slots[0]), "all bags open at once, also with one open already");
        check(!sheet.BagWindows.SelectMany(a => sheet.BagWindows.Where(b => b != a && a.Area.Intersects(b.Area))).Any(), "beside each other");
        await capture("bags_all");
        sheet.ToggleAllBags();
        check(sheet.BagWindows.Count == 0, "and close at once");
        Fill(small, big);
        sheet.ToggleBag(small);
        click(sheet.CellForTest(1), MouseButton.Left);
        click(sheet.CellForTest(1), MouseButton.Left);
        check(root.Slots[1] == big && !sheet.IsCarrying, "a backpack put down where it was stays there");
        while (sheet.BagWindows.Count > 0) sheet.ToggleBag(small);
        who.Unequip(EquipSlot.MainHand);
        if (hand != null) who.Equip(hand, EquipSlot.MainHand);
        if (other != null) who.Equip(other, EquipSlot.OffHand);
        root.Slots = kept;
        bags.Overflow.AddRange(late);
        sheet.UpdateBag();
        sheet.Close();
    }

    private static bool IsTwoHanded(this ItemDef item) => item.WeaponVisual?.IsTwoHanded == true;
}
