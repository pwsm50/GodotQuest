using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// How long a kill holds the game up, in whichever zone is loaded: with nothing left to loot and with the unclaimed loot of a long
/// session, by /kill and by an ordinary blow. CAMP_CHECK_FEEL_ONLY=kill. Take the times with a display and CAMP_CHECK_OFFSCREEN=full.
/// </summary>
internal static class KillChecks
{
    private const int Corpses = 276, Items = 444;

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"KILL {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        bool seen = !DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase);
        if (seen) DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        Engine.MaxFps = 0;
        game.Character.DebugUnkillable = true;
        game.Escape.SetDebugEnabled(true);
        async Task<double> Slowest(int count)
        {
            double most = 0;
            for (int i = 0; i < count; i++)
            {
                long start = Stopwatch.GetTimestamp();
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                most = Math.Max(most, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            }
            return most;
        }
        static double Time(Action act)
        {
            long start = Stopwatch.GetTimestamp();
            act();
            return Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        }
        static double Middle(List<double> all) => all.Order().ElementAt(all.Count / 2);
        var ledger = game.Loot;
        var goods = ItemDatabase.All.Where(i => i.InWorld).Take(Items).Select(i => i.Id).ToArray();
        ledger.Roll = _ => new(5, [new() { Id = goods[0] }, new() { Id = goods[1] }]);
        // The list only builds the rows in view, so every corpse and item has to turn up while scrolling through it.
        async Task CheckList()
        {
            game.LootPanel.Open();
            var scroll = game.LootPanel.FindChildren("*", "ScrollContainer", true, false).OfType<ScrollContainer>().First();
            await Slowest(3);
            var bar = scroll.GetVScrollBar();
            var bodies = new HashSet<string>();
            int things = 0, most = 0;
            double slow = 0;
            var met = new HashSet<ulong>();
            for (double at = 0; ; at += scroll.Size.Y * .8)
            {
                scroll.ScrollVertical = (int)at;
                slow = Math.Max(slow, await Slowest(2));
                var rows = scroll.GetChild(0).GetChild(0).GetChildren().OfType<Control>().ToList();
                most = Math.Max(most, rows.Count);
                foreach (var row in rows.Where(r => met.Add(r.GetInstanceId())))
                    if (row.GetChild(0) is Label name) bodies.Add(name.Text); else things++;
                if (Math.Abs(at - 3 * scroll.Size.Y * .8) < 1 && capture != null) await capture("loot-scrolled", .1);
                if (at >= bar.MaxValue) break;
            }
            var last = scroll.GetChild(0).GetChild(0).GetChildren().OfType<Control>().MaxBy(r => r.Position.Y)!;
            int names = ledger.Pending.Select(c => c.Name).Distinct().Count(), drops = ledger.Pending.Sum(c => c.Drops.Count);
            Check(bodies.Count == names && things >= drops, $"scrolling shows {bodies.Count} of {names} names and {things} rows for {drops} items, at most {most} at once, slowest frame {slow:0.0} ms");
            Check(Math.Abs(last.Position.Y + last.Size.Y - bar.MaxValue) < 2, "the end of the list is its last row");
            if (capture != null) await capture("loot-end", .1);
            // Taking something from the middle keeps the place and closes the gap.
            scroll.ScrollVertical = 5000;
            await Slowest(3);
            var corpse = ledger.Pending[ledger.Pending.Count / 4];
            int count = ledger.Pending.Count;
            ledger.LetGo(corpse);
            await Slowest(3);
            Check(ledger.Pending.Count == count - 1 && scroll.ScrollVertical == 5000, "losing a corpse keeps the place in the list");
            ledger.Restore([], ledger.Rules);
            game.LootPanel.RefreshList();
            await Slowest(3);
            Check(scroll.GetChild(0).GetChild(0).GetChildCount() == 0, "an emptied list has no rows");
            game.LootPanel.Close();
        }
        await Slowest(90);
        foreach (int waiting in new[] { 0, Corpses })
        {
            var left = new List<Remains>();
            var at = world.Player!.GlobalPosition;
            string model = game.Content.Npcs.First(n => n.Def.IsAttackable).Def.ModelCode;
            for (int i = 0; i < waiting; i++)
            {
                var corpse = new Remains { Name = "a body " + i, Model = model, Height = 6, X = at.X + i % 20 * 3, Y = at.Y, Z = at.Z + i / 20 * 3 };
                for (int d = i; d < Items; d += Corpses) corpse.Drops.Add(new() { Id = goods[d] });
                left.Add(corpse);
            }
            ledger.Restore(left, ledger.Rules);
            game.LootPanel.Close();
            await Slowest(60);
            foreach (bool command in new[] { true, false })
            {
                var calls = new List<double>();
                var frames = new List<double>();
                double usual = 0;
                foreach (var npc in game.Content.Npcs.Where(n => n.IsAlive && n.Def.IsAttackable && game.MobOf(n) is { IsAlive: true, IsAttackable: true }).Take(6).ToList())
                {
                    if (!npc.IsAlive || game.MobOf(npc) is not { } mob) continue;
                    game.SelectTarget(npc);
                    usual = await Slowest(20);
                    int before = ledger.Pending.Count;
                    // An ordinary blow that is the last one.
                    if (!command) mob.Hp = 1;
                    calls.Add(Time(() => { if (command) game.ChatInput("/kill"); else game.Combat.DamageMob(mob, 5, game.Character.Name); }));
                    if (npc.IsAlive || ledger.Pending.Count != before + 1) Check(false, $"{npc.Name} did not die with loot");
                    frames.Add(await Slowest(20));
                    GD.Print($"KILL   {npc.Name}: {calls[^1]:0.0} ms, then {frames[^1]:0.0}");
                }
                GD.Print($"KILL {(command ? "/kill" : "blow ")} with {waiting} corpses waiting: the kill {Middle(calls):0.0} ms, most {calls.Max():0.0}; worst frame after {Middle(frames):0.0}, most {frames.Max():0.0} (usual {usual:0.0})");
                if (waiting > 0) Check(calls.Count > 0 && Middle(calls) < 25 && Middle(frames) < Math.Max(40, usual * 2), "a kill does not hold the game up");
            }
            GD.Print($"KILL loot list {Time(game.LootPanel.RefreshList):0.0} ms, frame after {await Slowest(3):0.0}; bags {Time(game.Sheet.UpdateBag):0.0} ms");
            if (waiting > 0) await CheckList();
            var save = new CharacterSave();
            GD.Print($"KILL save: note {Time(() => save.Capture(world)):0.0} ms, character text {Time(() => save.Writer("")):0.0}, zone {Time(() => game.CaptureWorld(save.Id).Writer("")):0.0}");
        }
        return ok;
    }
}
