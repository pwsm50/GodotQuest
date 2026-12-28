using CampCheck.Game;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Each character's own interface, the default for new ones, and trying on another one. Runs alone and on a server with the chat checks.</summary>
internal static class LookChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> check, Func<double, Task> wait, Func<Task> picture)
    {
        string own = game.ChatIdForTest ?? "checks", chatFolder = UiLooks.ChatFolder, folder = Directory.CreateTempSubdirectory("CampCheck-looks-").FullName;
        string? tests = FloatingPanel.TestFolder;
        var bars = game.ActionBar.Snapshot();
        FloatingPanel.TestFolder = folder;
        try { await Compare(game, check, wait, picture, folder); }
        finally
        {
            game.Looks.Close(false);
            FloatingPanel.TestFolder = tests;
            game.BindChat(own, Path.GetDirectoryName(chatFolder));
            game.ActionBar.Restore(bars, []);
            Directory.Delete(folder, true);
        }
    }

    private static async Task Compare(GameplaySession game, Action<bool, string> check, Func<double, Task> wait, Func<Task> picture, string folder)
    {
        string[] ids = [Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N")];
        var (anna, bert, carl, dora) = (ids[0], ids[1], ids[2], ids[3]);
        // The places that all characters had together.
        File.WriteAllText(Path.Combine(folder, "floating-panels.cfg"), "");
        string logs = Path.Combine(folder, "logs");
        var edit = game.UiEdit;
        string window = edit.RegisteredIds.First(i => i.Contains("map") && !edit.GetRect(i).Size.IsZeroApprox() && edit.GetRect(i).Size.X < 800), other = edit.RegisteredIds.First(i => i.Contains("player") || i.Contains("frame"));
        void Bind(string id, bool fresh = false) => game.BindChat(id, logs, fresh);
        void Note(string id, string name)
        {
            var save = new CharacterSave { Id = id, Level = 7, Hotbars = game.ActionBar.Snapshot() };
            save.Draft.Name = name;
            UiLooks.Note(save, "");
        }
        Vector2 At() => edit.GetRect(window).Position;
        void MoveTo(Vector2 at) { var size = edit.GetRect(window).Size; edit.SetSelectedRect(window, at.X, at.Y, size.X, size.Y); }
        Vector2 Bar() => game.ActionBar.SlotButtonForTest(0).GetParent<Control>().Position;
        void Arrange(float x) => game.ActionBar.Arrange([new HotbarSave { X = x, Y = .5f, Columns = 6, View = HotbarView.Compact }]);
        async Task Click(string id, string? button = null)
        {
            var row = (Control)game.Looks.FindChild("Look_" + id, true, false);
            ((Button)(button == null ? row : row.FindChild(button, true, false))).EmitSignal(BaseButton.SignalName.Pressed);
            await wait(.1);
        }

        Bind(anna);
        var slots = game.ActionBar.Snapshot()[0].Slots;
        MoveTo(new(300, 200));
        edit.SetHidden(other, true);
        game.ChatInput("/newchat Combat");
        Arrange(.2f);
        Note(anna, "Anna");
        var (annaAt, annaBar, annaChats) = (At(), Bar(), game.Chat.WindowCount);

        Bind(bert);
        check(At() != annaAt && !edit.IsHidden(other) && game.Chat.WindowCount == 1, "a character from before starts with the places that all had");
        MoveTo(new(700, 500));
        Arrange(.8f);
        Note(bert, "Bert");
        var (bertAt, bertBar) = (At(), Bar());
        check(bertAt != annaAt && bertBar != annaBar, "the two differ");

        Bind(carl, fresh: true);
        check(At() == bertAt && Bar() == bertBar && game.ActionBar.Snapshot()[0].Slots.SequenceEqual(slots), "a new character starts like the one played last, with its own things on the hotbar");
        Note(carl, "Carl");
        game.OpenLooks();
        await wait(.1);
        check(game.Looks.Visible && game.Looks.RowsForTest.First() == "Carl" && game.Looks.RowsForTest.Contains("Anna") && game.Looks.RowsForTest.Contains("Bert"), "the window lists all characters: " + string.Join(", ", game.Looks.RowsForTest));
        await Click(anna, "Default");
        await Click(anna);
        check(At() == annaAt && Bar() == annaBar && edit.IsHidden(other) && game.Chat.WindowCount == annaChats && game.ActionBar.Snapshot()[0].Slots.SequenceEqual(slots), "a click puts on another interface at once");
        await picture();
        game.Looks.Close(false);
        check(At() == bertAt && Bar() == bertBar && !edit.IsHidden(other) && game.Chat.WindowCount == 1, "Cancel brings the own one back");

        Bind(dora, fresh: true);
        check(At() == annaAt && Bar() == annaBar && edit.IsHidden(other) && game.Chat.WindowCount == annaChats, "a new character gets the default, whoever was played last");
        MoveTo(new(500, 350));
        Note(dora, "Dora");
        var doraAt = At();
        Bind(anna);
        check(At() == annaAt, "and what it changes stays its own");
        Bind(carl);
        check(At() == bertAt, "everybody comes back to their own");

        game.OpenLooks();
        await Click(dora);
        game.Looks.Close(true);
        check(At() == doraAt, "Keep makes it stay");
        Bind(anna);
        Bind(carl);
        check(At() == doraAt, "also the next time");

        game.OpenLooks();
        await Click(bert);
        check(At() == bertAt, "another one is on");
        game.Looks.Hide();
        Bind(anna);
        Bind(carl);
        check(At() == doraAt, "a game that ends in the middle comes back with the own one");
        UiLooks.Forget(bert);
        UiLooks.Forget(anna);
        var left = UiLooks.List().Select(l => l.Name).ToList();
        check(!left.Contains("Bert") && left.Contains("Anna"), "a deleted character is gone from the list, but the default stays");
    }
}
