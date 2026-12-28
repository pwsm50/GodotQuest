using CampCheck.Shared;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Icons on macros: CAMP_CHECK_MACROICONS_ONLY=1 alone, CAMP_CHECK_ONLINE_ONLY=macros on a server. Uses the icons of this computer.</summary>
internal static class MacroIconChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> check, Func<double, Task> wait, Func<string, Task> picture)
    {
        var folder = Directory.CreateTempSubdirectory("CampCheck-macro-icons-");
        try
        {
            game.BindChat("icons", folder.FullName);
            string file = Path.Combine(folder.FullName, "macros", "icons.json");
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, """[{"Id":"macro:old","Name":"Pull","Script":"/say Pulling"}]""");
            game.Macros.Load(file);
            var old = game.Macros.Find("macro:old")!;
            check(old.Icon == null && MacroWindow.Symbol(old) == ("book", 5), "a macro from before has the book");
            var bars = game.ActionBar.Snapshot();
            bars[0].Slots[0] = old.Id;
            game.ActionBar.Restore(bars, []);
            Texture2D Slot() => game.ActionBar.SlotButtonForTest(0).GetChildren().OfType<TextureRect>().Last().Texture;
            int Letters() => game.ActionBar.SlotButtonForTest(0).FindChildren("*", "Label", true, false).Count;
            check(Slot() == Folio.Picture("book", 5) && Letters() == 1, "on the hotbar it has the book with its first letters");

            var editor = game.MacroEditor;
            editor.Toggle();
            editor.EditForTest(old);
            editor.PictureForTest.EmitSignal(BaseButton.SignalName.Pressed);
            var picker = editor.Picker!;
            async Task Read()
            {
                for (int i = 0; i < 100 && !picker.ReadyForTest; i++) await wait(.05);
            }
            await Read();
            check(picker.Visible && picker.ReadyForTest, $"the picker opens with {picker.KindsForTest.Count} icons");
            await picture("macro-icons-all");
            var more = GameIcons.More;
            foreach (var set in IconSheets.All.Where(s => GameIcons.SheetCount(s) > 0))
                check(picker.KindsForTest.Count(k => k.StartsWith(set.Name + "/")) == (more.Cells.TryGetValue(set.Name, out var cells) ? cells.Count : GameIcons.SheetCount(set) * set.PerSheet), $"all icons of the {set.Name} sheets are there");
            check(MoreIconSet.Groups.All(g => picker.KindsForTest.Count(k => k.StartsWith(g + "/")) == more.Pictures.GetValueOrDefault(g, []).Count) && picker.KindsForTest.Count(k => k.StartsWith("drawn/")) == Folio.Drawings.Count * Folio.Tones, "and all other pictures and symbols");
            check(picker.KindsForTest.Where((_, i) => i % 7 == 0).All(k => GameIcons.Picked(k) != null), "every kind can be drawn");

            // Through all of them, as with the wheel held.
            var clock = System.Diagnostics.Stopwatch.StartNew();
            double worst = 0;
            for (double row = 0; row < picker.BarForTest.MaxValue; row += 20)
            {
                double before = clock.Elapsed.TotalMilliseconds;
                picker.BarForTest.Value = row;
                worst = Math.Max(worst, clock.Elapsed.TotalMilliseconds - before);
                await wait(.01);
            }
            await Read();
            check(picker.ReadyForTest && picker.KeptForTest <= 3200, $"scrolling through all of them takes {worst:0} ms at most per step and keeps {picker.KeptForTest} pictures");

            foreach (string sort in new[] { "spells", "items", "creatures", "people", "places", "crests", "symbols", "drawn", "gems" })
            {
                picker.SortForTest(sort);
                await Read();
                if (picker.KindsForTest.Count == 0) { GD.Print($"MACRO ICONS none of {sort} on this computer"); continue; }
                int blank = picker.BlankForTest;
                check(picker.KindsForTest.All(k => k.StartsWith(sort + "/")) && (blank == 0 || !more.Cells.ContainsKey(sort) && blank < 100), $"{sort}: {picker.KindsForTest.Count}, {blank} blank in view");
                if (sort is "creatures" or "symbols" or "drawn" or "items") await picture("macro-icons-" + sort);
                string icon = picker.KindsForTest[Math.Min(2, picker.KindsForTest.Count - 1)];
                picker.CellForTest(picker.KindsForTest.ToList().IndexOf(icon)).EmitSignal(BaseButton.SignalName.Pressed);
                var now = game.Macros.Find(old.Id)!;
                var (symbol, tone) = MacroWindow.Symbol(now);
                check(now.Icon == icon && symbol != "book" && Slot() == Folio.Picture(symbol, tone) && Letters() == 0, $"a click gives the macro {icon}, on the hotbar too");
            }
            picker.SortForTest("");
            picker.SearchForTest.Text = "flame";
            picker.SearchForTest.EmitSignal(LineEdit.SignalName.TextChanged, "flame");
            check(picker.KindsForTest.Contains("drawn/flame/2") && picker.KindsForTest.Count < 2000, $"the search finds {picker.KindsForTest.Count} for flame");
            picker.CellForTest(picker.KindsForTest.ToList().IndexOf("drawn/flame/2") is var at && at < 130 ? at : 0).EmitSignal(BaseButton.SignalName.Pressed);
            await Read();
            await picture("macro-icons-search");
            string? kept = game.Macros.Find(old.Id)!.Icon;
            check(kept != null, "a found icon can be picked");
            game._UnhandledInput(new InputEventKey { Keycode = Key.Escape, PhysicalKeycode = Key.Escape, Pressed = true });
            check(!picker.Visible && editor.Visible, "Escape closes the icons first");
            await picture("macro-icons-window");

            game.Macros.Load(file);
            check(game.Macros.Find(old.Id)!.Icon == kept, "the icon is saved");
            var fresh = game.Macros.Save(null, "Fresh", "/say hi", "drawn/bolt/3");
            check(fresh.Icon == "drawn/bolt/3" && game.Macros.Items.Count == 2, "a new macro is saved with its icon");
            foreach (string odd in new[] { "creatures/../../x", "spells/x", "drawn/flame/9", "drawn/none/1", "nothing", "items/99999999", "creatures/no_such_creature" })
                check(MacroWindow.Symbol(fresh with { Icon = odd }) == ("book", 5), $"\"{odd}\" falls back to the book");
            editor.EditForTest(game.Macros.Find(old.Id)!);
            editor.PictureForTest.EmitSignal(BaseButton.SignalName.Pressed);
            check(picker.Visible, "the button opens the icons again");
            picker.FindChildren("*", "Button", true, false).OfType<Button>().First(b => b.Text == "No icon").EmitSignal(BaseButton.SignalName.Pressed);
            check(game.Macros.Find(old.Id)!.Icon == null && Slot() == Folio.Picture("book", 5), "No icon brings the book back");
            editor.Close();
            check(!picker.Visible, "the icons close with the macros");
        }
        finally { folder.Delete(true); }
    }
}
