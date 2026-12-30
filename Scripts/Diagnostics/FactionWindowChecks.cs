using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The window of factions. CAMP_CHECK_FACTION_ONLY=window runs it alone, CAMP_CHECK_ONLINE_ONLY=factions on a server.</summary>
internal static class FactionWindowChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> check, Func<string, Task> capture)
    {
        var window = game.Standings;
        async Task Frames(int count = 4) { for (int i = 0; i < count; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Press(Key key)
        {
            game.GetViewport().PushInput(new InputEventKey { PhysicalKeycode = key, Keycode = key, AltPressed = key == Key.R, Pressed = true });
            game.GetViewport().PushInput(new InputEventKey { PhysicalKeycode = key, Keycode = key, AltPressed = key == Key.R });
            await Frames();
        }
        var before = game.Factions.Snapshot();
        game.Factions.Restore(null);
        game.SelectTarget(null);

        await Press(Key.R);
        check(window.Visible && !window.RowsForTest.Any(), "Alt+R opens the window, empty before the first deed");
        await capture("factions-empty");

        // Two creatures of different factions fall one after the other.
        var prey = game.Content.Npcs.Where(n => n.IsAlive && !n.IsPlayer && FactionTable.IsNamed(FactionTable.Primary(n.Def.FactionGroup)) && FactionTable.Hits(n.Def.FactionGroup).Count > 0)
            .OrderBy(n => n.Name != "Bouncer Flerb").DistinctBy(n => n.Def.FactionGroup).Take(2).Reverse().ToList();
        foreach (var npc in prey)
        {
            game.SelectTarget(npc);
            await Frames();
            var hits = FactionTable.Hits(npc.Def.FactionGroup);
            string own = FactionTable.Name(FactionTable.Primary(npc.Def.FactionGroup)), about = window.AboutForTest;
            check(about.Contains(npc.Name) && about.Contains(own) && hits.Keys.All(f => about.Contains(FactionTable.Name(f))), $"the target's faction and what its death changes: {about.Replace("\n", " / ")}");
            await game.ToSignal(game.GetTree().CreateTimer(.7), SceneTreeTimer.SignalName.Timeout);
            game.Factions.Kill(npc.Def.FactionGroup);
            game.SelectTarget(null);
            await Frames();
            var rows = window.RowsForTest.ToList();
            check(hits.All(h => rows.Take(hits.Count).Any(r => r.StartsWith(FactionTable.Name(h.Key) + " | ") && r.EndsWith($"{(h.Value > 0 ? "+" : "−")}{Math.Abs(h.Value)} | just now"))), $"the last changes come first: {string.Join(" / ", rows.Take(hits.Count))}");
            check(window.AboutForTest.Contains(npc.Name), "the last target stays when it is gone");
        }
        await capture("factions-changed");

        int faction = FactionTable.Primary(prey[^1].Def.FactionGroup);
        var row = window.RowForTest(faction)!;
        row.EmitSignal(Control.SignalName.MouseEntered);
        await Frames();
        string card = string.Join("\n", HoverCard.CardsForTest(row).Select(c => c.TextForTest));
        check(card.Contains("Your deeds") && card.Contains("In this zone") && (card.Contains(prey[^1].Name) || card.EndsWith(" more")), "a row explains its number and names who belongs to it: " + card.Replace("\n", " / "));
        await capture("factions-card");
        row.EmitSignal(Control.SignalName.MouseExited);

        window.AllForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Frames();
        int all = window.RowsForTest.Count();
        check(all > 300 && window.RowsForTest.All(r => !r.Contains("KOS") && !r.StartsWith("Beta ")), $"All lists {all} factions");
        await capture("factions-all");
        window.SearchForTest.Text = "qeynos";
        window.SearchForTest.EmitSignal(LineEdit.SignalName.TextChanged, "qeynos");
        await Frames();
        check(window.RowsForTest.Any() && window.RowsForTest.Count() < 30 && window.RowsForTest.All(r => r.Contains("qeynos", StringComparison.OrdinalIgnoreCase)), $"a search finds {window.RowsForTest.Count()}");
        window.SearchForTest.Text = "";

        // A limit counts as news as well, and all of it survives a save.
        game.Factions.Add(faction, -100_000);
        game.Factions.Add(faction, -1);
        check(game.Factions.Changes[faction].Points == 0, "a standing that cannot fall any further");
        var save = System.Text.Json.JsonSerializer.Deserialize<CharacterSave>(System.Text.Json.JsonSerializer.Serialize(new CharacterSave { Factions = game.Factions.Snapshot(), FactionChanges = new(game.Factions.Changes) }))!;
        var known = game.Factions.Changes.OrderBy(c => c.Key).ToList();
        game.Factions.Restore(save.Factions, save.FactionChanges);
        check(game.Factions.Changes.OrderBy(c => c.Key).SequenceEqual(known), "the last changes are saved");

        await Press(Key.Escape);
        check(!window.Visible, "Escape closes it");
        if (!game.Sheet.IsOpen) game.Sheet.Toggle();
        await Frames();
        await capture("factions-sheet");
        game.Sheet.FindChildren("*", "Button", true, false).OfType<Button>().First(b => b.Text == "Factions").EmitSignal(BaseButton.SignalName.Pressed);
        await Frames();
        check(window.Visible, "the character sheet has a button for it");
        game.ChatInput("/factions");
        check(!window.Visible, "/factions opens and closes it");
        if (game.Sheet.IsOpen) game.Sheet.Toggle();
        game.Factions.Restore(before);
    }
}
