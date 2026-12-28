using CampCheck.Game;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The grey items and names in empty equipment slots, in the character window and in what another player wears. Part of CAMP_CHECK_INVENTORY_ONLY=1,
/// alone with =slots. Without EverQuest's icons it makes sheets of plain colors.
/// </summary>
internal static class SlotPictureChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> Check, Func<string, Task> capture)
    {
        var (sheet, who, window) = (game.Sheet, game.Character, game.InspectPanel);
        string real = GameIcons.AssetsRoot, folder = Path.Combine(Path.GetTempPath(), "campcheck-slots-" + Guid.NewGuid().ToString("N"));
        var slots = Enum.GetValues<EquipSlot>();
        var before = who.EquippedItemIds.ToDictionary();
        TextureRect Icon(Control button) => button.GetChildren().OfType<TextureRect>().Single(t => !t.IsQueuedForDeletion());
        Texture2D Shown(Control button) => Icon(button).Texture;
        string NameIn(Control button) => Icon(button).GetChildren().OfType<Label>().SingleOrDefault()?.Text.Replace('\n', ' ') ?? "";
        bool Named(Control button, EquipSlot slot)
        {
            var label = Icon(button).GetChildren().OfType<Label>().Single();
            return NameIn(button) == ItemDatabase.SlotDisplayName(slot) && label.GetGlobalRect().GetCenter().DistanceTo(button.GetGlobalRect().GetCenter()) < 1
                && label.GetThemeFont("font").GetMultilineStringSize(label.Text, fontSize: label.GetThemeFontSize("font_size")).X <= label.Size.X;
        }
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
                using var sheets = Image.CreateEmpty(IconSheets.SheetSize, IconSheets.SheetSize, false, Image.Format.Rgba8);
                sheets.Fill(Colors.SaddleBrown);
                for (int i = 1; i <= 8; i++) sheets.SavePng(Path.Combine(folder, IconSheets.Folder, IconSheets.Items.FileName(i)));
                GameIcons.UseAssets(folder);
            }
            foreach (var slot in slots) who.Unequip(slot);
            sheet.Open();
            Show();
            Check(slots.Select(s => Shown(sheet.EquipmentButton(s))).Distinct().Count() == 18
                && slots.All(s => Shown(sheet.EquipmentButton(s)) == Folio.Picture(GameIcons.Slot(s.ToString().TrimEnd('1', '2'))!) && Named(sheet.EquipmentButton(s), s)),
                $"all {slots.Length} empty slots show their own grey item and their name in the middle{(made ? " (stand-ins)" : "")}");
            Check(slots.Select((s, i) => Shown(window.CellsForTest[i].Button) == Shown(sheet.EquipmentButton(s)) && Named(window.CellsForTest[i].Button, s)).All(same => same), "and so do those of another player");
            await capture("slots-inspect");
            window.Hide();
            await capture("slots-empty");

            var helmet = ItemDatabase.All.First(i => i.Fits(EquipSlot.Head) && who.CannotEquip(i, EquipSlot.Head) == null);
            var picture = Shown(sheet.EquipmentButton(EquipSlot.Head));
            Check(who.Equip(helmet.Id, EquipSlot.Head), $"{helmet.Name} goes on");
            Show();
            Check(Shown(sheet.EquipmentButton(EquipSlot.Head)) != picture && Shown(window.CellsForTest[(int)EquipSlot.Head].Button) != picture
                && NameIn(sheet.EquipmentButton(EquipSlot.Head)) == "" && NameIn(window.CellsForTest[(int)EquipSlot.Head].Button) == "", "a worn item takes the place of both");
            await capture("slots-worn");
            window.Hide();
            who.Unequip(EquipSlot.Head);
            Show();
            Check(Shown(sheet.EquipmentButton(EquipSlot.Head)) == picture && Shown(window.CellsForTest[(int)EquipSlot.Head].Button) == picture, "and gives it back when it is taken off");

            GameIcons.UseAssets(folder + "-missing");
            Show();
            Check(slots.All(s => Icon(sheet.EquipmentButton(s)).SelfModulate.A < .5f && Named(sheet.EquipmentButton(s), s)), "without the icons every empty slot shows a faint drawn symbol and its name");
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
