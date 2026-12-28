using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Moves and stretches the experience bar with real pointer events and compares it with the character. CAMP_CHECK_EXPERIENCE_ONLY=1 with --self-test.</summary>
internal static class ExperienceChecks
{
    internal static async Task<bool> Run(GameplaySession game, ExperienceWindow bar, Func<string, Task> capture)
    {
        int wrong = 0;
        void Check(bool ok, string name) { GD.Print($"EXPERIENCE {(ok ? "ok" : "ISSUE")} {name}"); if (!ok) wrong++; }
        var view = game.GetViewport();
        async Task Frames(int n = 3) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        // The HUD reads the character a few times a second, not on every frame.
        async Task Shown() { await game.ToSignal(game.GetTree().CreateTimer(.5), SceneTreeTimer.SignalName.Timeout); await Frames(); }
        async Task Move(Vector2 at, bool held = false)
        {
            view.PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at, ButtonMask = held ? MouseButtonMask.Left : 0 }, true);
            await Frames();
        }
        async Task Haul(Vector2 from, Vector2 by)
        {
            void Press(Vector2 at, bool down) => view.PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down }, true);
            await Move(from);
            Press(from, true);
            await Frames();
            await Move(from + by / 2, true);
            await Move(from + by, true);
            Press(from + by, false);
            await Frames();
        }

        CharacterState who = game.Character;
        int before = Expansions.Open;
        try
        {
            who.SetLevel(12);
            who.AddExperience(who.ExperienceSpanForLevel * 345 / 1000 + 1);
            await Shown();
            Check(bar.IsVisibleInTree() && bar.TextForTest == "Level 12 |  | 34.5%", "level and progress: " + bar.TextForTest);
            await capture("experience");
            who.OweForDeath();
            await Shown();
            Check(bar.TextForTest.Contains("10.0% debt"), "debt after a death: " + bar.TextForTest);

            Rect2 start = bar.GetGlobalRect();
            await Haul(start.GetCenter(), new Vector2(200, -400));
            Rect2 moved = bar.GetGlobalRect();
            Check(moved.Size == start.Size && moved.Position.DistanceTo(start.Position + new Vector2(200, -400)) < 6, "dragging moves it");
            await Haul(new(moved.End.X - 2, moved.GetCenter().Y), new Vector2(300, 60));
            Rect2 wide = bar.GetGlobalRect();
            Check(wide.Position == moved.Position && wide.Size.Y == moved.Size.Y && Math.Abs(wide.Size.X - moved.Size.X - 300) < 6, "the right edge only changes the width");
            await Haul(new(wide.GetCenter().X, wide.Position.Y + 2), new Vector2(50, -40));
            Rect2 tall = bar.GetGlobalRect();
            Check(tall.End == wide.End && tall.Size.X == wide.Size.X && Math.Abs(tall.Size.Y - wide.Size.Y - 40) < 6, "the top edge only changes the height");
            await capture("experience-large");
            await Haul(tall.End - Vector2.One * 3, new Vector2(-2000, -500));
            Rect2 small = bar.GetGlobalRect();
            Check(small.Position == tall.Position && small.Size == new Vector2(100, 15) && bar.Scale == Vector2.One, "a corner changes both, down to 100 by 15");
            await capture("experience-small");
            await Haul(small.End - Vector2.One * 3, new Vector2(500, 45));

            Expansions.Set(Expansions.PlanesOfPower);
            who.SetLevel(55);
            await Shown();
            Check(!bar.PointsForTest, "no second bar without a share for advancement");
            who.Alternate.SetPercent(50);
            who.Alternate.Grant(3);
            who.AddExperience(AlternateAdvancement.XpPerPoint);
            await Shown();
            Check(bar.PointsForTest && bar.TooltipText.Contains("3 to spend"), "advancement has its own bar");
            await capture("experience-advancement");
            game.Sheet.Toggle();
            await Shown();
            await capture("experience-sheet");
            game.Sheet.Toggle();
        }
        finally { Expansions.Set(before); }
        GD.Print($"EXPERIENCE finished, {wrong} issues");
        return wrong == 0;
    }
}
