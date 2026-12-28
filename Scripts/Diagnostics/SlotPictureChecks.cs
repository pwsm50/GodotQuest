using CampCheck.Game;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The pictures of empty equipment slots, in the character window and in what another player wears. Part of CAMP_CHECK_INVENTORY_ONLY=1,
/// alone with =slots. Without EverQuest's pictures it makes a strip of plain colors.
/// </summary>
internal static class SlotPictureChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> Check, Func<string, Task> capture)
    {
        var (sheet, who, window) = (game.Sheet, game.Character, game.InspectPanel);
        string real = GameIcons.AssetsRoot, folder = Path.Combine(Path.GetTempPath(), "campcheck-slots-" + Guid.NewGuid().ToString("N"));
        var slots = Enum.GetValues<EquipSlot>();
        Check(slots.All(s => SlotArt.Names.Any(n => n.Slot == s.ToString().TrimEnd('1', '2'))), "every slot has a name in EverQuest's files");
        var before = who.EquippedItemIds.ToDictionary();
        Texture2D Shown(Control button) => button.GetChildren().OfType<TextureRect>().Single(t => !t.IsQueuedForDeletion()).Texture;
        void Show()
        {
            GameIcons.Repaint();
            sheet.Refresh();
            window.Open("Somebody", "", InspectWindow.Pack(who));
        }
        try
        {
            bool made = GameIcons.Slot("Head") == null;
            if (made)
            {
                Directory.CreateDirectory(Path.Combine(folder, IconSheets.Folder));
                using var strip = Image.CreateEmpty(SlotArt.Names.Length * SlotArt.Side, SlotArt.Side, false, Image.Format.Rgba8);
                for (int i = 0; i < SlotArt.Names.Length; i++)
                    strip.FillRect(new Rect2I(i * SlotArt.Side, 0, SlotArt.Side, SlotArt.Side), Color.FromHsv(i / (float)SlotArt.Names.Length, .5f, .4f));
                strip.SavePng(Path.Combine(folder, IconSheets.Folder, SlotArt.FileName));
                GameIcons.UseAssets(folder);
            }
            foreach (var slot in slots) who.Unequip(slot);
            sheet.Open();
            Show();
            Check(slots.Select(s => Shown(sheet.EquipmentButton(s))).Distinct().Count() == SlotArt.Names.Length
                && slots.All(s => Shown(sheet.EquipmentButton(s)) == Folio.Picture(GameIcons.Slot(s.ToString().TrimEnd('1', '2'))!) && sheet.EquipmentButton(s).Modulate == Colors.White),
                $"all {slots.Length} empty slots show their own picture{(made ? " (stand-ins)" : "")}");
            Check(slots.Select((s, i) => Shown(window.CellsForTest[i].Button) == Shown(sheet.EquipmentButton(s))).All(same => same), "and so do those of another player");
            await capture("slots-inspect");
            window.Hide();
            await capture("slots-empty");

            var helmet = ItemDatabase.All.First(i => i.Fits(EquipSlot.Head) && who.CannotEquip(i, EquipSlot.Head) == null);
            var picture = Shown(sheet.EquipmentButton(EquipSlot.Head));
            Check(who.Equip(helmet.Id, EquipSlot.Head), $"{helmet.Name} goes on");
            Show();
            Check(Shown(sheet.EquipmentButton(EquipSlot.Head)) != picture && Shown(window.CellsForTest[(int)EquipSlot.Head].Button) != picture, "a worn item takes the picture's place");
            window.Hide();
            who.Unequip(EquipSlot.Head);
            Show();
            Check(Shown(sheet.EquipmentButton(EquipSlot.Head)) == picture && Shown(window.CellsForTest[(int)EquipSlot.Head].Button) == picture, "and gives it back when it is taken off");

            GameIcons.UseAssets(folder + "-missing");
            Show();
            Check(slots.All(s => Shown(sheet.EquipmentButton(s)) != null && sheet.EquipmentButton(s).Modulate.A < .5f), "without the pictures every empty slot shows a faint drawn symbol");
            await capture("slots-drawn");
        }
        finally
        {
            GameIcons.UseAssets(real);
            foreach (var (slot, id) in before) who.Equip(id, slot);
            Show();
            window.Hide();
            sheet.Close();
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
