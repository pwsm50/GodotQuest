using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Hiding the helmet with the light beside its slot. CAMP_CHECK_INVENTORY_ONLY=helmet runs only this in a private world, =1 with the rest,
/// and CAMP_CHECK_ONLINE_ONLY=helmet on a server with a second player.
/// </summary>
internal static class HelmetChecks
{
    /// <summary>A helmet that casts something for whoever wears it.</summary>
    private static ItemDef Helmet(CharacterState who) => ItemDatabase.All.First(i => i.Fits(EquipSlot.Head) && i is { IsUsable: true, Click: not null, ArmorVisual: not null } && i.Stats.Count > 0 && who.CannotEquip(i, EquipSlot.Head) == null);

    private static bool IsLit(CharacterSheetUI sheet) => UI.SkinBox.Plain(sheet.HelmetLightForTest.GetThemeStylebox("panel")).ShadowSize > 0;

    private static string Numbers(CharacterState who) => string.Join(" ", who.GetAttributeLines().Select(l => l.Key + l.Value));

    internal static async Task Local(GameplaySession game, Action<bool, string> Check, Action<Control, MouseButton> click, Action<Control, Control> drag, Func<Task> frames, Func<string, Task> capture)
    {
        var (sheet, who) = (game.Sheet, game.Character);
        var slot = sheet.EquipmentButton(EquipSlot.Head);
        var light = sheet.HelmetToggleForTest;
        bool wasOpen = sheet.IsOpen;
        var bars = game.ActionBar.Snapshot();
        string? before = who.EquippedItemIds.GetValueOrDefault(EquipSlot.Head);
        int level = who.Level;
        who.SetLevel(60);
        sheet.Open();
        who.Unequip(EquipSlot.Head);
        sheet.Refresh();
        await frames();

        Check(!who.HidesHelmet && IsLit(sheet) && !light.GetGlobalRect().Intersects(slot.GetGlobalRect()) && light.GetGlobalRect().Position.X - slot.GetGlobalRect().End.X < 10, "the light is on beside the empty slot");
        await capture("helmet-empty-lit");
        click(light, MouseButton.Left);
        Check(who.HidesHelmet && !IsLit(sheet), "a click turns it off");
        Check(HoverCard.CardsForTest(sheet) is [{ TextForTest: "Show or hide your helmet" }], "and its tooltip says what it does");
        click(light, MouseButton.Left);
        Check(!who.HidesHelmet && IsLit(sheet), "and on again");

        var helmet = Helmet(who);
        Check(who.Equip(helmet.Id, EquipSlot.Head), $"{helmet.Name} goes on");
        sheet.Refresh();
        await capture("helmet-worn-lit");
        // Its weight counts from the next frame on.
        await frames();
        string numbers = Numbers(who);
        int used = who.EquippedUsed(EquipSlot.Head);
        int saves = 0;
        void Saved() => saves++;
        game.WorldChanged += Saved;
        click(light, MouseButton.Left);
        game.WorldChanged -= Saved;
        for (int i = 0; i < 4; i++) game.Combat.Tick(.1f);
        await capture("helmet-worn-unlit");
        Check(who.HidesHelmet && !IsLit(sheet) && who.ShownItem(EquipSlot.Head) == null && !WornGear.Of(who).Items.Split('|').Contains(helmet.Id), "a click hides the worn helmet, also in what others are told");
        Check(who.GetEquippedItem(EquipSlot.Head) == helmet && Numbers(who) == numbers && saves == 1, "it stays on with all it gives, and the choice is saved");
        Check(!game.Combat.IsCasting && who.EquippedUsed(EquipSlot.Head) == used, "and its own spell is not cast");
        drag(slot, game.ActionBar.SlotButtonForTest(6));
        Check(game.ActionBar.Snapshot()[0].Slots[6] == "item:" + helmet.Id && who.GetEquippedItem(EquipSlot.Head) == helmet, "it can be dragged to a hotbar");
        Check(ItemUse.Find(who, helmet.Id) is { Worn: true }, "from where the worn one is used, hidden or not");

        who.RestoreAll();
        for (int i = 0; i < 4; i++) game.Combat.Tick(.1f);
        var cast = ItemUse.Equipped(who, EquipSlot.Head);
        string? asked = null;
        void Asked(ItemUse use) => asked = use.Item.Id;
        sheet.ItemUsed += Asked;
        click(slot, MouseButton.Right);
        var window = game.ItemPanels.All[^1];
        click(window.UseForTest, MouseButton.Left);
        window.Close();
        sheet.ItemUsed -= Asked;
        Check(cast != null && asked == helmet.Id && who.HidesHelmet, "the window that a right-click on the slot opens uses the helmet's own spell and leaves the light alone");
        game.Combat.CancelCast();

        var save = new CharacterSave { Level = who.Level, Gear = new(who.EquippedItemIds), HidesHelmet = who.HidesHelmet, Pack = new() };
        var read = new CharacterState(who.Draft);
        read.RestoreSave(save.Copy());
        Check(read.HidesHelmet && WornGear.Of(read) == WornGear.Of(who), "it is still hidden after loading, as on character select");
        var old = System.Text.Json.Nodes.JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(save))!.AsObject();
        old.Remove(nameof(CharacterSave.HidesHelmet));
        Check(!System.Text.Json.JsonSerializer.Deserialize<CharacterSave>(old.ToJsonString())!.HidesHelmet, "older characters show theirs");
        var corpse = new PlayerCorpse();
        read.LeaveBelongings(corpse);
        corpse = System.Text.Json.JsonSerializer.Deserialize<PlayerCorpse>(System.Text.Json.JsonSerializer.Serialize(corpse))!;
        Check(corpse.Gear[EquipSlot.Head].Id == helmet.Id && WornGear.Of(corpse).At(EquipSlot.Head) == null, "a corpse has the helmet but does not show it");

        click(light, MouseButton.Left);
        Check(IsLit(sheet) && WornGear.Of(who).At(EquipSlot.Head) == helmet, "another click shows it to all");

        who.Unequip(EquipSlot.Head);
        who.SetLevel(level);
        if (before != null) who.Equip(before, EquipSlot.Head);
        game.ActionBar.Restore(bars, []);
        sheet.Refresh();
        if (!wasOpen) sheet.Close();
        await frames();
    }

    internal static async Task Online(CampCheckApp app, OnlineClient friend, Func<string> serverSaves, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var game = app.World!.Gameplay!;
        var who = game.Character;
        string helm = ItemDatabase.All.First(i => i.Fits(EquipSlot.Head) && i.ArmorVisual != null && who.CannotEquip(i, EquipSlot.Head) == null).Id;
        // What the second player hears about the first one, and about corpses.
        string? told = null, lies = null;
        friend.Appeared += (_, look, _) => told = look.Gear;
        friend.Shared += (kind, r) =>
        {
            if (kind != Msg.Bodies) return;
            r.BaseStream.Position = 1;
            for (int n = r.ReadUInt16(); n > 0; n--) if (SharedBody.Read(r) is { Named: true } body) lies = body.What.Worn;
        };
        ItemDef? Seen(string? gear) => new WornGear(gear ?? "", 0).At(EquipSlot.Head);

        who.Equip(helm, EquipSlot.Head);
        await Until(() => Seen(told)?.Id == helm, "the helmet", 5);
        Check(true, "the second player sees the first one's helmet");
        who.HideHelmet(true);
        await Until(() => told != null && Seen(told) == null, "the helmet to go", 5);
        Check(new WornGear(told!, 0).At(EquipSlot.Chest) != null && who.GetEquippedItem(EquipSlot.Head) != null, "hidden, it is gone for the second player, and the rest stays");
        who.HideHelmet(false);
        await Until(() => Seen(told)?.Id == helm, "the helmet again", 5);
        Check(true, "shown, it is back");

        // The other way: the server passes on a friend without a helmet as they are.
        var dressed = GameplaySession.StandIn(new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 5));
        SummonGear.Dress(dressed, GearTier.Starter);
        dressed.Equip(helm, EquipSlot.Head);
        PlayerLook Look() => new("Second", (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 5, WornGear.Of(dressed).Items);
        friend.Look(Look());
        await Until(() => game.OtherPlayers.Single().Gear?.At(EquipSlot.Head)?.Id == helm, "the friend's helmet", 5);
        dressed.HideHelmet(true);
        friend.Look(Look());
        await Until(() => game.OtherPlayers.Single().Gear is { } g && g.At(EquipSlot.Head) == null, "the friend's bare head", 5);
        Check(game.OtherPlayers.Single().Gear!.At(EquipSlot.Chest) != null, "the first player sees the friend hide a helmet");

        who.HideHelmet(true);
        await Until(() => Seen(told) == null, "the helmet to go", 5);
        who.TakeDamage(1_000_000);
        await Until(() => lies != null, "the corpse", 10);
        Check(lies!.Any(char.IsLetter) && Seen(lies) == null && game.Graves.All.Single().Gear.ContainsKey(EquipSlot.Head), "the corpse does not show the helmet that lies on it");

        await Until(() => who.IsAlive, "the bind point", 20);
        game.Escape.CampToRoster();
        await Until(() => app.SelectReady && app.Menu?.Select != null, "character select on the server", 30);
        Check(serverSaves().Contains("\"HidesHelmet\":true") && app.Online!.Characters().Single().HidesHelmet, "the server keeps the choice with the character");
        ((BaseButton)app.Menu!.FindChild("EnterWorld", true, false)).EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => app.World?.Gameplay is { } again && again != game && !app.Entering, "the game again", 60);
        Check(app.World!.Gameplay!.Character.HidesHelmet, "and it is still hidden after logging in again");
    }
}
