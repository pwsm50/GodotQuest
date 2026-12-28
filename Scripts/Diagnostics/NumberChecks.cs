using CampCheck.Game;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The numbers over heads: how they move, then in a real world. CAMP_CHECK_FEEL_ONLY=numbers. With a display it leaves the frames of a clip.</summary>
internal static class NumberChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, bool film)
    {
        bool passed = true;
        void Check(bool ok, string text) { GD.Print($"NUMBERS {(ok ? "ok  " : "FAIL")} {text}"); passed &= ok; }

        // The same path at any frame rate, a little past its place and back, and gone in time.
        var ends = new List<Vector2>();
        foreach (int rate in new[] { 20, 60, 240 })
        {
            var one = new NumberMotion(1, 90, 1);
            float widest = 0;
            for (int i = 0; i < rate * 6 / 10; i++) { one.Step(1f / rate); widest = Math.Max(widest, one.Offset.X); }
            ends.Add(one.Offset);
            Check(widest is > 104 and < 135 && Math.Abs(one.Offset.X - 100) < 8, $"at {rate} fps it swings out to {widest:0} and settles at {one.Offset.X:0} of 100");
        }
        Check(ends.All(e => e.DistanceTo(ends[0]) < 2), "all frame rates agree");
        var stalled = new NumberMotion(0, 90, 1);
        stalled.Step(5);
        Check(stalled.Done && float.IsFinite(stalled.Offset.Y), "a stall ends it");

        // Fast hits: settled numbers keep clear of each other.
        var many = new List<NumberMotion>();
        for (int i = 0; i < 9; i++)
        {
            many.Add(new NumberMotion((i % 3) switch { 0 => 0, 1 => 1, _ => -1 }, 150, 1));
            NumberMotion.MakeRoom(many);
            for (int k = 0; k < 6; k++) many.ForEach(m => m.Step(1 / 60f));
        }
        for (int k = 0; k < 24; k++) many.ForEach(m => m.Step(1 / 60f));
        float closest = float.MaxValue;
        for (int i = 0; i < many.Count; i++)
        for (int j = 0; j < i; j++)
            if (Math.Abs(many[i].Offset.X - many[j].Offset.X) < 145) closest = Math.Min(closest, Math.Abs(many[i].Offset.Y - many[j].Offset.Y));
        Check(closest > 30, $"nine quick hits stay {closest:0} pixels apart or more");

        // Colors alone by default, capitals with labels.
        string Says(string kind, int amount, bool labels) => CombatFeedback.Look(kind, amount, true, labels).Text;
        Check(!new GameSettings().CombatTextLabels && Says("DoT", -5, false) == "-5" && Says("HoT", 5, false) == "+5" && Says("Pet", -5, false) == "-5", "no labels at first");
        Check(Says("DoT", -5, true) == "-5  DOT" && Says("HoT", 5, true) == "+5  HOT" && Says("Pet", -5, true) == "-5  PET" && Says("Damage", -5, true) == "-5", "capitals when they are on");
        Check(Says("Miss", 0, false) == "MISS" && Says("Miss", 0, true) == "MISS", "words without a number always show");
        var colors = new[] { ("Damage", true), ("Damage", false), ("Pet", true), ("DoT", true), ("Heal", false), ("HoT", false) }.Select(k => CombatFeedback.Look(k.Item1, 5, k.Item2, false).Color).Append(CombatFeedback.Look("Miss", 0, true, false).Color).ToArray();
        float nearest = colors.SelectMany((a, i) => colors.Skip(i + 1).Select(b => new Vector3(a.R - b.R, a.G - b.G, a.B - b.B).Length())).Min();
        Check(nearest > .3f, $"every kind has its own color, {nearest:0.00} apart or more");
        bool Kept() { var fresh = new GameSettings(); fresh.Load(); return fresh.CombatTextLabels; }
        var toggle = game.Escape.CombatLabelsForTest;
        bool before = game.Settings.CombatTextLabels;
        toggle.ButtonPressed = true;
        bool on = game.Settings.CombatTextLabels && Kept();
        toggle.ButtonPressed = false;
        Check(on && !game.Settings.CombatTextLabels && !Kept(), "the option turns them on and off, and is kept");

        // In the world, over a creature and over the player.
        var player = world.Player!;
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        var (spot, way, ground) = ShadowmanChecks.Clearing(game, world);
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 60).ToArray()) game.Content.Vanish(other);
        player.TeleportTo(spot);
        player.FaceDirection(way);
        var goal = spot + way * 3f + way.Cross(Vector3.Up) * 1.6f;
        var npc = CombatFeelChecks.Spawn(game, ground(goal) ?? goal, "hum", aggro: 0);
        var mob = game.Combat.Mobs.Single(m => m.DefId == npc.Id);
        mob.AttacksOnSight = false;
        for (int i = 0; i < 60; i++) await Frame();

        string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/numbers");
        if (film) Directory.CreateDirectory(folder);
        (int At, bool Own, string Kind, int Amount)[] script =
        [
            (3, false, "Pet", -14), (12, true, "Damage", -9), (24, false, "Damage", -22), (33, false, "Miss", 0), (42, false, "DoT", -11),
            (45, true, "Dodge", 0), (52, false, "Damage", -31), (57, false, "Damage", -8), (62, false, "Damage", -17), (66, true, "Heal", 40), (67, false, "Resist", 0)
        ];
        int most = 0;
        for (int i = 0; i < 125; i++)
        {
            foreach (var step in script.Where(s => s.At == i)) game.Feedback.Float(step.Own ? null : mob, step.Kind, step.Amount);
            most = Math.Max(most, game.Feedback.TextCount);
            await Frame();
            if (!film) continue;
            await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = game.GetViewport().GetTexture().GetImage();
            image.SaveJpg(Path.Combine(folder, $"{i:000}.jpg"), .92f);
        }
        ulong until = Time.GetTicksMsec() + 20000;
        while (game.Feedback.TextCount > 0 && Time.GetTicksMsec() < until) await Frame();
        Check(most > 4 && game.Feedback.TextCount == 0, $"up to {most} at once in the world, and all gone after");
        // Open windows leave them alone and lie over them. Only the Escape menu clears the screen.
        async Task<int> Seen()
        {
            game.Feedback.Float(mob, "Damage", -5);
            await Frame();
            await Frame();
            return game.Feedback.SeenForTest.Count;
        }
        foreach (var (name, press, window) in new (string, Action, CanvasLayer)[]
        {
            ("character sheet", game.Sheet.Toggle, game.Sheet), ("spell book", game.SpellBook.Toggle, game.SpellBook), ("journal", game.Journal.Toggle, game.Journal),
            ("advancement", game.Alternate.Toggle, game.Alternate), ("guild", game.GuildPanel.Toggle, game.GuildPanel), ("friends", game.FriendPanel.Toggle, game.FriendPanel)
        })
        {
            press();
            int seen = await Seen();
            Check(window.Visible && seen > 0 && window.Layer > game.Feedback.SeenForTest.Layer, $"{seen} seen with the {name} open, behind it");
            if (film && name == "character sheet")
            {
                for (int i = 0; i < 15; i++) await Frame();
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var image = game.GetViewport().GetTexture().GetImage();
                image.SavePng(Path.Combine(folder, "sheet-open.png"));
            }
            press();
        }
        world.Hud.ToggleWorldMap();
        Check(await Seen() > 0, "and with the map open");
        world.Hud.ToggleWorldMap();
        game.Escape.Open();
        Check(await Seen() == 0, "not in the Escape menu");
        game.Escape.Close();
        Check(await Seen() > 0, "and back after it");

        if (film)
        {
            // Every kind at once, without and with labels.
            foreach (bool labels in new[] { false, true })
            {
                game.Settings.CombatTextLabels = labels;
                foreach (var (kind, amount) in new[] { ("DoT", -11), ("Damage", -31), ("Pet", -8), ("Miss", 0) }) game.Feedback.Float(mob, kind, amount);
                foreach (var (kind, amount) in new[] { ("HoT", 12), ("Damage", -9), ("Heal", 40) }) game.Feedback.Float(null, kind, amount);
                for (int i = 0; i < 18; i++) await Frame();
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using (var image = game.GetViewport().GetTexture().GetImage()) image.SavePng(Path.Combine(folder, labels ? "labels-on.png" : "labels-off.png"));
                for (int i = 0; i < 60; i++) await Frame();
            }
        }
        game.Settings.CombatTextLabels = before;
        return passed;

        async Task Frame() => await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
    }
}
