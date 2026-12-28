using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Casts and sings under the cast bar, and moves and stretches it with real pointer events. CAMP_CHECK_CAST_ONLY=1 with --self-test
/// plays a bard, a class name instead of 1 another one.
/// </summary>
internal static class CastBarChecks
{
    internal static async Task<bool> Run(WorldSession world, Func<string, Task> capture)
    {
        int wrong = 0;
        void Check(bool ok, string name) { GD.Print($"CAST {(ok ? "ok" : "ISSUE")} {name}"); if (!ok) wrong++; }
        var game = world.Gameplay!;
        var (bar, combat, who, view) = (world.Hud.Cast, game.Combat, game.Character, game.GetViewport());
        async Task Frames(int n = 3) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Until(Func<bool> done, double seconds)
        {
            for (var clock = System.Diagnostics.Stopwatch.StartNew(); !done() && clock.Elapsed.TotalSeconds < seconds;) await Frames(1);
            await Frames();
        }
        void Press(Vector2 at, bool down) => view.PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down }, true);
        async Task Move(Vector2 at, bool held = false)
        {
            view.PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at, ButtonMask = held ? MouseButtonMask.Left : 0 }, true);
            await Frames(2);
        }
        async Task Haul(Vector2 from, Vector2 by)
        {
            await Move(from);
            Press(from, true);
            await Move(from + by / 2, true);
            await Move(from + by, true);
            Press(from + by, false);
            await Frames();
        }

        const string Chant = "bard_chant_of_battle", Hymn = "bard_hymn_of_restoration";
        string Named(string id) => AbilityDatabase.Get(id)!.Name;
        who.SetLevel(50);
        who.SetAllAbilities(true);
        who.RestoreAll();
        await Frames();
        Check(!bar.Visible, "no bar without a cast");

        // By hand.
        Check(game.TryCastForTest(Chant), "a song starts");
        await Until(() => bar.PartForTest > .2f, 5);
        Check(bar.IsVisibleInTree() && bar.NameForTest == Named(Chant), "a song played by hand has its name over the bar: " + bar.NameForTest);
        await capture("cast-song");
        Rect2 start = bar.GetGlobalRect();
        await Haul(start.GetCenter(), new Vector2(200, -300));
        Rect2 moved = bar.GetGlobalRect();
        Check(moved.Size == start.Size && moved.Position.DistanceTo(start.Position + new Vector2(200, -300)) < 6, "dragging moves it during a cast");
        Press(moved.GetCenter(), true);
        await Until(() => !combat.IsCasting, 6);
        Check(!combat.IsCasting && bar.Visible, "it stays in the hand when the cast ends");
        Press(moved.GetCenter(), false);
        await Frames();
        Check(!bar.Visible, "and goes when it is let go");
        combat.StopSong();

        // The interface editor.
        game.UiEdit.EnterEditMode();
        await Frames();
        Check(bar.Visible && bar.NameForTest == "Cast Bar", "the interface editor shows it without a cast");
        game.UiEdit.Select("hud_cast");
        await capture("cast-editor");
        await Haul(bar.GetGlobalRect().GetCenter(), new Vector2(-200, 100));
        Check(bar.GetGlobalRect().Position.DistanceTo(moved.Position + new Vector2(-200, 100)) < 6, "it moves in the editor");
        game.UiEdit.SetHidden("hud_cast", true);
        await Frames();
        Check(!bar.Visible, "the editor can switch it off");
        game.UiEdit.SetHidden("hud_cast", false);
        await Frames();
        Check(bar.Visible, "and on again");
        game.UiEdit.ExitEditMode();
        await Frames();
        Check(!bar.Visible, "it goes with the editor");

        // A spell, with a pull at its sides and corners.
        var spell = AbilityDatabase.All.Where(a => a is { Kind: AbilityKind.Spell, TargetType: AbilityTarget.Self, CastTimeSeconds: >= 5 and <= 12 } && !a.HasFlag("travel")).MaxBy(a => a.Name.Length)!;
        await Until(() => game.TryCastForTest(spell.Id), 8);
        await Until(() => bar.Visible, 1);
        Check(combat.ActiveCast?.Id == spell.Id && bar.NameForTest == spell.Name, "a spell has its name over the bar: " + bar.NameForTest);
        Rect2 before = bar.GetGlobalRect();
        await Haul(new(before.End.X - 2, before.GetCenter().Y), new Vector2(150, 40));
        Rect2 wide = bar.GetGlobalRect();
        Check(wide.Position == before.Position && wide.Size.Y == before.Size.Y && Math.Abs(wide.Size.X - before.Size.X - 150) < 6, "the right edge only changes the width");
        await Haul(wide.End - Vector2.One * 3, new Vector2(0, 50));
        Rect2 tall = bar.GetGlobalRect();
        Check(tall.Position == wide.Position && Math.Abs(tall.Size.Y - wide.Size.Y - 50) < 6, "a corner changes the height too");
        await capture("cast-large");
        await Haul(tall.End - Vector2.One * 3, new Vector2(-2000, -500));
        Rect2 small = bar.GetGlobalRect();
        Check(small.Position == tall.Position && small.Size == new Vector2(100, 25), "and goes down to 100 by 25");
        await capture("cast-small");
        await Until(() => !combat.IsCasting, 14);
        await Frames();
        Check(!bar.Visible, "the bar goes when the cast ends");

        // Melody.
        bool bard = who.Class == ClassId.Bard;
        await Until(() => world.Hud.Songs.SlotForTest(0).IsVisibleInTree() == bard, 1);
        Check(world.Hud.Songs.SlotForTest(0).IsVisibleInTree() == bard, $"a {who.ClassName} with every ability {(bard ? "has" : "has no")} Melody slots");
        await capture("cast-songs");
        combat.SetMelodySlot(0, Chant);
        combat.SetMelodySlot(1, Hymn);
        Check(combat.ToggleMelody() == bard, $"Melody {(bard ? "starts" : "is refused")}");
        if (bard)
        {
            bool shown = false;
            int songs = 0;
            string last = "";
            await Until(() =>
            {
                shown |= bar.Visible;
                if (combat.ActiveCast is { } now && now.Id != last) (last, songs) = (now.Id, songs + 1);
                return songs >= 3;
            }, 20);
            Check(songs >= 3 && !shown, $"no bar through {songs} songs of Melody");
            await capture("cast-melody");
            Check(game.TryCastForTest("bard_selos_accelerando"), "a song by hand takes over");
            await Until(() => bar.Visible, 2);
            Check(!combat.IsMelodyEnabled && bar.NameForTest == Named("bard_selos_accelerando"), "and has the bar again: " + bar.NameForTest);
        }
        combat.StopSong();
        who.SetAllAbilities(false);
        GD.Print($"CAST finished, {wrong} issues");
        return wrong == 0;
    }
}
