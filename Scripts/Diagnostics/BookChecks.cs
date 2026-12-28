using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Books and notes, part of <see cref="InventoryChecks"/>.</summary>
internal static class BookChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> Check, Action<Control, MouseButton> click, Action<Control, Control> drag, Func<Task> frames, Func<string, Task> capture)
    {
        var readable = ItemDatabase.All.Where(i => i.IsReadable).ToList();
        var without = readable.Where(i => Books.In(i) == null).ToList();
        Check(Books.Count > 600 && readable.Count > 700 && without.Count < 100, $"{readable.Count} books and notes, {Books.Count} texts, {without.Count} without one");

        var character = game.Character;
        var sheet = game.Sheet;
        var root = character.Inventory.Root;
        var bar = game.ActionBar;
        var before = bar.Snapshot();
        var book = readable.Where(i => Books.In(i) != null).MaxBy(i => Books.In(i)!.Length)!;
        var note = readable.First(i => Books.In(i) is { Length: > 40 and < 300 });
        root.Slots[0] = new() { Id = book.Id };
        root.Slots[1] = new() { Id = note.Id };
        root.Slots[2] = new() { Id = without[0].Id };
        sheet.Open();
        await frames();
        var window = game.Reading;
        void Read(int cell) { click(sheet.CellForTest(cell), MouseButton.Right); var item = game.ItemPanels.All[^1]; click(item.UseForTest, MouseButton.Left); item.Close(); }
        Read(0);
        await frames();
        string whole = Books.In(book)!;
        Check(window.Visible && window.NameForTest == book.Name && window.TextForTest == whole && window.PagesForTest > 1, $"its button Read opens {book.Name}, {window.PagesForTest} pages");
        Check(root.Slots[0]?.Id == book.Id && !sheet.IsCarrying && !game.Combat.IsCasting, "and it is not used up");
        await capture("book_first");
        Check(window.BackForTest.Disabled && !window.NextForTest.Disabled, "it begins at the first page");
        for (int i = 1; i < window.PagesForTest; i++) click(window.NextForTest, MouseButton.Left);
        await frames();
        Check(window.PageForTest == window.PagesForTest - 1 && window.NextForTest.Disabled, "the arrow turns to the last page");
        await capture("book_last");

        Read(1);
        await frames();
        Check(window.NameForTest == note.Name && window.PageForTest == 0 && window.PagesForTest == 1 && !window.NextForTest.Visible, $"{note.Name} has one page and no arrows");
        await capture("book_note");
        window.Hide();
        Read(2);
        await frames();
        Check(!window.Visible, $"{without[0].Name} has no known text, so no window opens");

        drag(sheet.CellForTest(1), bar.SlotButtonForTest(6));
        await frames();
        click(bar.SlotButtonForTest(6), MouseButton.Left);
        Check(window.Visible && window.NameForTest == note.Name, "a note on the hotbar opens too");
        window.Hide();
        bar.Restore(before, []);
        Array.Clear(root.Slots);
        sheet.UpdateBag();
    }
}
