using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Keys on the keyring, with real clicks. CAMP_CHECK_INVENTORY_ONLY=keys, and CAMP_CHECK_ONLINE_ONLY=keys on a server.</summary>
internal static class KeyringChecks
{
    private const int Befallen = 20361, Sebilis = 20883, Charasis = 20600, ShissarRing = 19719;

    /// <summary>The rules, without a window.</summary>
    private static void Rules(Action<bool, string> check)
    {
        string Id(int number) => DroppedItems.IdOf(number);
        var doors = ZoneDoorData.Zones.SelectMany(ZoneDoorData.Load).SelectMany(d => d.Keys ?? []).Distinct().Where(k => DroppedItems.FindId(k) != null).ToList();
        check(doors.Count > 50 && doors.All(k => Keyring.IsKey(Id(k))), $"all {doors.Count} keys that open a door or a way belong on the ring, {Keyring.All.Count} items in all: {string.Join(", ", Keyring.All.Select(k => ItemDatabase.Get(k)!.Name).Order())}");
        check(SkyPlatforms.Keys.All(k => Keyring.IsKey(Id(k))) && !SkyPlatforms.Tokens.Any(k => Keyring.IsKey(Id(k))), "so do the keys of the Plane of Sky, but not what Sirran takes for them");
        check(!Keyring.IsKey(Id(12270)) && !Keyring.IsKey(Id(21945)) && !Keyring.IsKey("bone_chip") && !Keyring.IsKey("field_pouch"), "a letter, a key ring for show, bone chips and a bag do not");

        var pack = new Inventory();
        for (int i = 0; i < pack.Root.Slots.Length; i++) pack.Root.Slots[i] = Inventory.Create("bone_chip");
        check(pack.HasRoom(Id(Sebilis)) && !pack.HasRoom("field_pouch") && pack.Gain(Id(Sebilis)) == 0 && pack.KeyRing.Contents().Single().Id == Id(Sebilis) && pack.Waiting == 0, "a key comes in with full bags");
        check(pack.AllIds().Contains(Id(Sebilis)) && pack.CountOf(Id(Sebilis)) == 1, "and counts as the character's");
        for (int i = 0; i < 40; i++) pack.Gain(Id(Befallen));
        check(pack.CountOf(Id(Befallen)) == 40 && pack.KeyRing.Slots.Length % Keyring.Row == 0, $"the ring grows with the keys, to {pack.KeyRing.Slots.Length} places");
        check(pack.Refuses(Id(SkyPlatforms.KeyOfSwords)) == false && pack.Grant(Id(SkyPlatforms.KeyOfSwords)) && !pack.Grant(Id(SkyPlatforms.KeyOfSwords)), "a Lore key still comes once");
        check(pack.Take(Id(Befallen)) && pack.CountOf(Id(Befallen)) == 39, "a quest or recipe takes a key off the ring");
        check(!pack.Move(pack.Root, 0, pack.KeyRing, Array.IndexOf(pack.KeyRing.Slots, null)) && !pack.Move(pack.KeyRing, 0, pack.Root, 0), "nothing else goes on the ring, also not in exchange for a key");

        // A character from before there was a keyring.
        var draft = GameplaySession.Sketch("Oldhand", RaceId.Human, ClassId.Warrior, GenderId.Male);
        var old = new CharacterSave { Draft = draft, Level = 1, Pack = new(), Bank = new() };
        var bag = Inventory.Create("field_pouch");
        (old.Pack.Root.Slots[0], bag.Slots[1], bag.Slots[2]) = (Inventory.Create(Id(Sebilis)), Inventory.Create(Id(Befallen)), Inventory.Create("bone_chip"));
        (old.Pack.Root.Slots[3], old.Bank.Own.Slots[2], old.Bank.Shared.Slots[0]) = (bag, Inventory.Create(Id(Charasis)), Inventory.Create(Id(Befallen)));
        var text = System.Text.Json.JsonSerializer.Serialize(old);
        var who = new CharacterState(draft);
        who.RestoreSave(CharacterSave.Parse(text, old.Id));
        check(who.Inventory.KeyRing.Contents().Select(k => k.Id).ToHashSet().SetEquals([Id(Sebilis), Id(Befallen), Id(Charasis)]) && who.Vault.Own.Slots.All(s => s == null)
            && who.Vault.Shared.Slots[0] != null && who.Inventory.Root.Slots[3]!.Contents().Single().Id == "bone_chip", "an older character's keys go on the ring from bags and bank, and the shared places keep theirs");
        // Later on the bank keeps what is put there.
        who.Vault.Own.Slots[0] = Inventory.Create(Id(Befallen));
        var again = new CharacterState(draft);
        again.RestoreSave(CharacterSave.Parse(System.Text.Json.JsonSerializer.Serialize(new CharacterSave { Id = old.Id, Draft = draft, Level = 1, Pack = who.Inventory, Bank = who.Vault }), old.Id));
        check(again.Vault.Own.Slots[0] != null && again.Inventory.KeyRing.Contents().Count() == 3, "the ring is saved, and a key put into the bank later stays there");

        var corpse = new PlayerCorpse();
        again.Inventory.Store("bone_chip", 3);
        again.LeaveBelongings(corpse);
        check(again.Inventory.KeyRing.Contents().Count() == 3 && !corpse.Pack.AllIds().Any(Keyring.IsKey) && corpse.Pack.AllIds().Any(), "the dead keep their keys");
        corpse.Pack.Root.Slots[5] = Inventory.Create(Id(SkyPlatforms.AvianKey));
        again.TakeBelongings(corpse);
        check(again.Inventory.KeyRing.Contents().Any(k => k.Id == Id(SkyPlatforms.AvianKey)), "a key from an older corpse goes on the ring");
    }

    internal static async Task Run(GameplaySession game, Action<bool, string> check, Func<string, Task> capture)
    {
        Rules(check);
        var (sheet, window, who) = (game.Sheet, game.Keys, game.Character);
        var pack = who.Inventory;
        async Task Frames(int count = 4) { for (int i = 0; i < count; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        void Click(Control c)
        {
            var at = c.GetGlobalRect().GetCenter();
            var view = game.GetViewport();
            view.PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at }, true);
            foreach (bool down in new[] { true, false }) view.PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down, ButtonMask = down ? MouseButtonMask.Left : 0 }, true);
        }
        string Id(int number) => DroppedItems.IdOf(number);
        ItemCell Cell(string id) => window.CellsForTest.First(c => c.Stack?.Id == id);

        game.AddAllWaiting();
        Array.Clear(pack.Root.Slots);
        pack.Ring = null;
        sheet.Open();
        await Frames();
        await capture("sheet-footer");
        var panel = (Control)sheet.CloseForTest.GetParent();
        var row = sheet.WindowButtonsForTest.Append(sheet.KeyringForTest).Select(b => b.GetGlobalRect()).ToList();
        float edge = row[0].Position.X - panel.GetGlobalRect().Position.X, other = panel.GetGlobalRect().End.X - row[^1].End.X;
        check(row.All(r => Mathf.IsEqualApprox(r.Position.Y, row[0].Position.Y)) && row[0].Position.Y > sheet.CellForTest(11).GetGlobalRect().End.Y && Math.Abs(edge - other) < 3 && edge < panel.GetGlobalRect().Size.X * .04f, "the buttons fill a footer from edge to edge");

        var locked = ZoneDoorData.Load("befallen").First(d => d.Keys?.Contains(Befallen) == true) with { Lock = 0 };
        check(!game.Unlock(locked), "a door in Befallen is locked");
        Click(sheet.KeyringForTest);
        await Frames();
        check(window.Visible && window.CellsForTest.Count == Keyring.Least && window.CellsForTest.All(c => c.Stack == null), "the key opens the keyring, empty at first");
        for (int i = 0; i < 12; i++) pack.Root.Slots[i] = Inventory.Create("bone_chip");
        foreach (int key in new[] { Befallen, Sebilis, Charasis, ShissarRing, 20884, 27265, 28638, 20033, 20441, 6378 }) pack.Grant(Id(key));
        game.QuestRecord.Memory.Keys.Add(28602);
        sheet.UpdateBag();
        await Frames();
        check(window.CellsForTest.Count(c => c.Stack != null) == 11 && window.CellsForTest[0].Stack!.Id == Id(28602), "it shows the keys, and one that a quest remembers");
        check(game.Chat.Texts.Any(t => t.Contains("10 keys are now on your keyring")), "the chat tells of them");
        await capture("keyring");
        check(game.Unlock(locked), "the door opens with the key on the ring");

        // Off the ring and back again.
        pack.Root.Slots[4] = null;
        await Frames();
        Click(Cell(Id(Sebilis)).Button);
        await Frames(2);
        check(sheet.CarriedId == Id(Sebilis), "a click takes a key on the pointer");
        Click(sheet.CellForTest(4));
        await Frames();
        check(!sheet.IsCarrying && pack.Root.Slots[4] == null && pack.CountOf(Id(Sebilis)) == 1 && pack.KeyRing.Contents().Any(k => k.Id == Id(Sebilis)), "put into the bags, it goes back on the ring");
        Click(sheet.CellForTest(0));
        await Frames(2);
        Click(window.CellsForTest.First(c => c.Stack == null).Button);
        await Frames();
        check(!pack.KeyRing.Contents().Any(k => k.Id == "bone_chip") && pack.CountOf("bone_chip") == 11, "bone chips do not go on the ring, and are not lost");
        sheet.PutBack();

        // What a creature gets, and what comes back.
        pack.Handing = new InventoryItem { Slots = new InventoryItem?[GiveWindow.Places] };
        Click(Cell(Id(Sebilis)).Button);
        await Frames(2);
        sheet.DropCarried(pack.Handing);
        check(pack.Handing.Slots[0]?.Id == Id(Sebilis) && pack.CountOf(Id(Sebilis)) == 0, "a key can be given to a creature");
        pack.ReturnHanding();
        check(pack.Handing == null && pack.KeyRing.Contents().Count(k => k.Id == Id(Sebilis)) == 1, "and hangs on the ring again when it comes back");

        // One that is worn opens its doors as well.
        var ring = ZoneDoorData.Load("ssratemple").First(d => d.Keys?.Contains(ShissarRing) == true) with { Lock = 0 };
        check(game.Unlock(ring) && pack.Take(Id(ShissarRing)) && !game.Unlock(ring), "without the Ring of the Shissar its way is closed");
        check(who.Equip(Id(ShissarRing), EquipSlot.Finger1) && !pack.AllIds().Contains(Id(ShissarRing)) && game.Unlock(ring), "worn on a finger it opens the way");
        Click(window.CloseForTest);
        check(!window.Visible, "the window closes");
        game.QuestRecord.Memory.Keys.Remove(28602);
        Array.Clear(pack.Root.Slots);
    }

    /// <summary>The server keeps the ring with the character, also through a lost connection.</summary>
    internal static async Task Online(CampCheckApp app, string characters, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<string, Task> capture)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        await Run(Game(), check, capture);
        var before = Game().Character.Inventory.KeyRing.Contents().Select(k => k.Id).Order().ToList();
        List<string> Stored()
        {
            try { return Directory.GetFiles(characters, "*.json").Select(f => CharacterSave.Parse(File.ReadAllText(f), Path.GetFileNameWithoutExtension(f))).First(s => s.Draft.Name == "Firsty").Pack?.Ring?.Contents().Select(k => k.Id).Order().ToList() ?? []; }
            catch (Exception ex) when (ex is IOException or InvalidOperationException) { return []; }
        }
        await until(() => Stored().SequenceEqual(before), "the server to store the keyring", 40);
        check(before.Count >= 9, $"the server has all {before.Count} keys");
        app.Online!.CutForTest();
        await until(() => app.Reconnecting != null, "the lost connection", 60);
        await until(() => app.Reconnecting == null && !app.ChangingForTest && app.Online is { Connected: true } && app.World?.Gameplay is { HasCreatures: true, Online: not null }, "the player to be back", 90);
        check(Game().Character.Inventory.KeyRing.Contents().Select(k => k.Id).Order().SequenceEqual(before), "after a lost connection every key is there once");
    }
}
