using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Gains levels and watches the overlay that tells of them, with real pointer events. CAMP_CHECK_LEVELUP_ONLY=1 with --self-test
/// plays a cleric, a class name instead of 1 another one. Every class is compared with the ability lists.
/// </summary>
internal static class LevelUpChecks
{
    internal static async Task<bool> Run(WorldSession world, Func<string, Task> capture)
    {
        int wrong = 0;
        void Check(bool ok, string name) { GD.Print($"LEVELUP {(ok ? "ok" : "ISSUE")} {name}"); if (!ok) wrong++; }
        var game = world.Gameplay!;
        var (text, who, view) = (world.Hud.LevelUp, game.Character, game.GetViewport());
        async Task Frames(int n = 3) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        // Game time, which a busy computer slows down along with the overlay.
        async Task Wait(double seconds) { await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout); await Frames(1); }
        async Task Move(Vector2 at, bool held = false)
        {
            view.PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at, ButtonMask = held ? MouseButtonMask.Left : 0 }, true);
            await Frames(2);
        }
        void Press(Vector2 at, bool down) => view.PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down }, true);
        async Task Drag(Vector2 from, Vector2 by)
        {
            await Move(from);
            Press(from, true);
            await Move(from + by / 2, true);
            await Move(from + by, true);
            Press(from + by, false);
            await Frames();
        }
        Vector2 aside = new(view.GetVisibleRect().Size.X / 2, view.GetVisibleRect().Size.Y * .7f);
        void Gain() => who.AddExperience(who.ExperienceForNextLevel);

        // What it says, for every class at every level that there is.
        int era = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        foreach (ClassId cls in Enum.GetValues<ClassId>())
        {
            var one = new CharacterState(PetChecks.Draft(cls)) { LearnsByDoing = true };
            int spells = 0, abilities = 0, trained = 0;
            for (int level = 2; level <= ClassicLeveling.MaxLevel; level++)
            {
                one.SetLevel(level);
                var step = LevelGain.Between(one.BeforeLevel, LevelStats.Of(one));
                if (step.From != level - 1 || step.Stats[0].By <= 0) Check(false, $"{cls} {level}: from {step.From}, health {step.Stats[0].By:+0;-0}");
                spells += step.Spells(one).Count;
                abilities += step.Abilities(one).Count;
                trained += step.ToTrain(one).Count;
            }
            int all = AbilityDatabase.GetVendorSpells(cls.ToString(), 1, ClassicLeveling.MaxLevel).Count;
            Check(spells == all, $"{cls}: {spells} of {all} spells and songs, {abilities} abilities, {trained} skills to train");
        }
        Expansions.Set(era);

        await Move(aside);
        who.SetLevel(8);
        await Frames();
        text.Dismiss();
        await Frames();
        Check(!text.Visible, "nothing on screen without a new level");

        int health = who.MaxHp;
        Gain();
        await Frames();
        Rect2 start = text.GetGlobalRect();
        Vector2 screen = view.GetVisibleRect().Size;
        Check(who.Level == 9 && text.IsVisibleInTree() && text.TextForTest.StartsWith("Level 9\n"), "a new level shows it");
        Check(text.TextForTest.Contains($"Health\n{who.MaxHp}\n+{who.MaxHp - health}\n"), "with the health and what came to it");
        Check(Math.Abs(start.GetCenter().X - screen.X / 2) < 12 && start.Position.Y < screen.Y * .15f, $"near the top, in the middle: {start}");
        await Wait(.4);
        Check(text.Modulate.A > .99f, "in full after a moment");
        string? spell = AbilityDatabase.GetVendorSpells(who.Class.ToString(), 8, 9).FirstOrDefault()?.Name;
        if (spell != null) Check(text.TextForTest.Contains(spell), "with a new spell: " + spell);
        await capture("levelup");
        // Pictures take time of their own, so the clock starts anew.
        await Move(start.GetCenter());
        await Move(aside);
        await Wait(4.5);
        Check(text.Visible && text.Modulate.A > .99f, "still in full after 4.5 seconds");
        await Wait(.9);
        Check(text.Visible && text.Modulate.A is > 0 and < .95f, $"fading after 5 seconds: {text.Modulate.A:0.00}");
        await Wait(.8);
        Check(!text.Visible, "gone after that");

        Gain();
        await Frames();
        await Move(text.GetGlobalRect().GetCenter());
        await Wait(7);
        Check(text.Visible && text.Modulate.A > .99f, "it stays under the pointer");
        await Move(aside);
        await Wait(5.3);
        Check(text.Visible && text.Modulate.A < .9f, "and fades when the pointer has left");
        await Move(text.GetGlobalRect().GetCenter());
        await Wait(.5);
        Check(text.Visible && text.Modulate.A > .99f, "the pointer brings it back while it fades");

        Rect2 before = text.GetGlobalRect();
        await Drag(before.GetCenter(), new Vector2(-300, 200));
        Rect2 moved = text.GetGlobalRect();
        Check(text.Visible && moved.Size == before.Size && moved.Position.DistanceTo(before.Position + new Vector2(-300, 200)) < 8, "dragging moves it");
        Press(moved.GetCenter(), true);
        await Frames();
        Press(moved.GetCenter(), false);
        await Frames();
        Check(!text.Visible, "a click takes it away");
        await Move(aside);

        who.SetLevel(28);
        await Frames();
        text.Dismiss();
        int from = who.MaxHp;
        Gain();
        await Frames();
        Check(text.GetGlobalRect().Position.DistanceTo(moved.Position) < 8, "the next one comes where the player put it");
        Gain();
        await Frames();
        Check(text.TextForTest.StartsWith("Level 30\n") && text.TextForTest.Contains($"+{who.MaxHp - from}\n"), "two levels in a row add up");
        await Wait(.4);
        await capture("levelup-two");
        if (AbilityDatabase.GetVendorSpells(who.Class.ToString(), 28, 30).FirstOrDefault() is { } known && text.EntryForTest(known.Name) is { } entry)
        {
            await Move(entry.GetGlobalRect().GetCenter());
            Check(HoverCard.CardsForTest(text).Any(c => c.TextForTest.Contains(known.Name)), "a spell in it has its description: " + known.Name);
            await capture("levelup-card");
            await Move(aside);
        }
        who.SetLevel(5);
        await Frames();
        Check(!text.Visible, "it goes when the level is taken away");
        who.SetLevel(ClassicLeveling.MaxLevel);
        await Frames();
        Check(text.TextForTest.Contains(" more") || AbilityDatabase.GetVendorSpells(who.Class.ToString(), 5, ClassicLeveling.MaxLevel).Count < 14, "a long list is cut short");
        Check(text.GetGlobalRect().End.Y <= screen.Y, "and fits on the screen");
        await Wait(.4);
        await capture("levelup-many");
        text.Dismiss();

        game.UiEdit.EnterEditMode();
        await Frames();
        Check(text.Visible, "the interface editor shows it");
        game.UiEdit.SetHidden("hud_levelup", true);
        await Frames();
        Check(!text.Visible, "and can switch it off");
        game.UiEdit.SetHidden("hud_levelup", false);
        game.UiEdit.ExitEditMode();
        await Frames();
        Check(!text.Visible, "it goes with the editor");
        GD.Print($"LEVELUP finished, {wrong} issues");
        return wrong == 0;
    }
}
