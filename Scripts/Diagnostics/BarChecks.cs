using CampCheck.Game;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The looks of the bars: the setting, the pale trail of lost health, and where the texts stand. CAMP_CHECK_BARS_ONLY=1, or
/// names for only those below the names of creatures, with --self-test. With a display it takes a picture of the interface in each look.
/// </summary>
internal static class BarChecks
{
    internal static async Task<bool> Run(WorldSession world, Func<string, Task> capture, string only = "")
    {
        int wrong = 0;
        void Check(bool ok, string name) { GD.Print($"BARS {(ok ? "ok" : "ISSUE")} {name}"); if (!ok) wrong++; }
        var game = world.Gameplay!;
        var who = game.Character;
        async Task Frames(int n = 3) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Seconds(double s) { await game.ToSignal(game.GetTree().CreateTimer(s), SceneTreeTimer.SignalName.Timeout); await Frames(1); }
        var bars = () => NearMobTemplate.FindAll<Gauge>(game.GetTree().Root);

        // The setting.
        var list = game.Escape.BarLooksForTest;
        Check(list.ItemCount == Enum.GetValues<GaugeLook>().Length, "the settings list every look");
        Check(new GameSettings(false).BarLook == Gauge.DefaultLook && game.Settings.BarLook == Gauge.Look, "the first look is " + Gauge.DefaultLook);
        void Choose(GaugeLook look)
        {
            list.Select((int)look);
            list.EmitSignal(OptionButton.SignalName.ItemSelected, (int)look);
        }
        Choose(GaugeLook.Slim);
        await Frames();
        Check(new GameSettings().BarLook == GaugeLook.Slim && bars().All(b => b.LookForTest == GaugeLook.Slim), $"a choice counts at once for all {bars().Count()} bars and is saved");

        // Below the names of creatures.
        var town = game.Content.Npcs.Where(n => n.IsAlive && n.Def.IsAttackable && !n.IsPlayer).ToArray();
        var plain = town.First(n => game.MobOf(n) is { MaxMana: 0 });
        var mage = town.FirstOrDefault(n => game.MobOf(n) is { MaxMana: > 0 });
        foreach (var npc in new[] { plain, mage }.OfType<Game.Content.SpawnedNpc>())
        {
            var mob = game.MobOf(npc)!;
            var player = world.Player!;
            player.SetDebugMovement(true, false);
            player.TeleportTo(new Vector3(npc.WorldX + 3, npc.WorldY + .1f, npc.WorldZ));
            player.SetFacingYaw(-MathF.PI / 2);
            await Frames(20);
            mob.Hp = Math.Max(1, mob.MaxHp * 6 / 10);
            mob.Mana = mob.MaxMana / 2;
            await Frames(5);
            string name = game.Actors.NameForTest(npc.Id);
            var shown = game.Actors.BarsForTest(npc.Id);
            Check(name.Contains(npc.Name) && name.Contains("[Lv") && !name.Contains('/'), "no numbers of health in a name: " + name);
            Check(shown is { } s && Math.Abs(s.Health - mob.Hp / (float)mob.MaxHp) < .05f && (npc == plain ? s.Mana < 0 : Math.Abs(s.Mana - .5f) < .1f), $"bars of {npc.Name}: {shown}");
            foreach (GaugeLook look in Enum.GetValues<GaugeLook>())
            {
                Choose(look);
                await Frames();
                await capture($"name-bars-{(npc == plain ? "health" : "mana")}-{look}");
            }
        }

        if (only == "names") { Choose(Gauge.DefaultLook); GD.Print($"BARS finished, {wrong} issues"); return wrong == 0; }

        // Lost health.
        var bar = new Gauge(GaugeKind.Health, 16) { Size = new(420, 18), Position = new(400, 300) };
        world.Hud.AddChild(bar);
        bar.MaxValue = 100;
        bar.Value = 80;
        Check(bar.TrailForTest == .8f, "no trail at first");
        bar.Value = 50;
        await Frames();
        Check(bar.TrailForTest is > .7f and <= .8f, $"lost health stays pale: {bar.TrailForTest:0.00}");
        await Seconds(1.2);
        Check(bar.TrailForTest == .5f && !bar.IsProcessing(), "and drains");
        bar.Value = 90;
        Check(bar.TrailForTest == .9f, "healing leaves nothing behind");
        bar.Forget();
        bar.Value = 20;
        Check(bar.TrailForTest == .2f, "another creature with less health has lost none");
        bar.Value = 0;
        await Seconds(1.2);
        Check(bar.TrailForTest == 0, "a dead one ends empty");

        // Texts, from the narrowest frame to a wide one.
        foreach (GaugeLook look in Enum.GetValues<GaugeLook>())
        {
            Choose(look);
            bar.Reserve("Stamina", "8888 / 8888");
            bar.Write("HP", right: "1200 / 8888");
            foreach (float width in new[] { 60f, 120, 250, 420, 900 })
            {
                bar.Size = new(width, 18);
                await Frames(1);
                var texts = bar.GetChildren().OfType<Label>().Where(l => l.Visible).ToArray();
                bool apart = look != GaugeLook.Slim || bar.TrackForTest.Size.X == width || bar.TrackForTest.Size.X >= 90;
                bool number = width < 120 || texts.Any(l => l.Text.Contains('/'));
                Check(apart && number && bar.TrackForTest.Position.X >= 0 && bar.TrackForTest.End.X <= width, $"{look} {width} wide: {string.Join(", ", texts.Select(l => l.Text))}, bar {bar.TrackForTest.Size.X:0}");
            }
        }
        bar.QueueFree();

        // The whole interface.
        who.SetLevel(20);
        game.ChatInput("/summongroup");
        game.ChatInput("/tell Kessa invite please");
        await Frames();
        game.Invitation.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        who.RestoreAll();
        // The kinds that are not on the screen now, at the sizes they have there.
        var sheet = new Control { Position = new(1100, 500) };
        world.Hud.AddChild(sheet);
        foreach (var (kind, part, area, text) in new[]
        {
            (GaugeKind.Cast, .6, new Rect2(0, 0, 360, 16), ""), (GaugeKind.Breath, .3, new(0, 40, 360, 22), "Breath"), (GaugeKind.Experience, .345, new(0, 90, 640, 26), "10.0% debt"),
            (GaugeKind.Points, .5, new(0, 140, 640, 70), "3 to spend"), (GaugeKind.Health, .15, new(0, 240, 420, 18), ""), (GaugeKind.Health, .7, new(0, 290, 263, 10), ""),
            (GaugeKind.Health, .8, new(0, 330, 155, 6), ""), (GaugeKind.Mana, .5, new(0, 337, 155, 4), ""), (GaugeKind.Song, .7, new(200, 330, 60, 8), ""), (GaugeKind.FadingSong, .2, new(280, 330, 60, 8), "")
        })
        {
            var one = new Gauge(kind) { Position = area.Position, Size = area.Size, Value = part };
            sheet.AddChild(one);
            if (kind == GaugeKind.Experience) one.Debt = .1f;
            one.Write(area.Size.X > 400 ? "Level 24" : "", text, area.Size.X > 400 ? $"{part * 100:0.0}%" : "");
        }
        foreach (GaugeLook look in Enum.GetValues<GaugeLook>())
        {
            Choose(look);
            game.SelectTarget(null, self: true);
            who.SetHp(who.MaxHp * 9 / 10);
            world.Hud.RefreshVitals();
            await Frames();
            who.SetHp(who.MaxHp * 6 / 10);
            who.SpendMana(who.MaxMana / 2);
            world.Hud.RefreshVitals();
            await Frames();
            await capture("bars-" + look);
        }
        sheet.QueueFree();
        game.Escape.OpenOptions();
        await Frames();
        foreach (GaugeLook look in new[] { GaugeLook.Slim, GaugeLook.Gold })
        {
            Choose(look);
            await capture("bars-settings-" + look);
        }
        game.Escape.Close();
        Choose(Gauge.DefaultLook);
        GD.Print($"BARS finished, {wrong} issues");
        return wrong == 0;
    }
}
