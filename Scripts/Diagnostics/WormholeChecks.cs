using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.World;
using CampCheck.Game.Characters;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Teleports through wormholes. "pictures:zone" saves a picture of each stage, "pictures:zone,0,now" those of a teleport without a cast, "times:zone,zone" measures the longest frames,
/// "fellows" takes a group of test players along, "rules" breaks spells off, dies and jumps within a zone, and "stress:zone,zone" goes back and forth without a rest.
/// </summary>
internal static partial class WormholeChecks
{
    // Other programs make frames slow as well. The work of the main thread is what the game itself is to blame for.
    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern bool GetThreadTimes(nint thread, out long made, out long ended, out long kernel, out long user);
    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern nint GetCurrentThread();

    internal static ulong Compiled() => new[]
    {
        RenderingServer.RenderingInfo.PipelineCompilationsCanvas, RenderingServer.RenderingInfo.PipelineCompilationsMesh, RenderingServer.RenderingInfo.PipelineCompilationsSurface,
        RenderingServer.RenderingInfo.PipelineCompilationsDraw, RenderingServer.RenderingInfo.PipelineCompilationsSpecialization,
    }.Aggregate(0ul, (sum, kind) => sum + RenderingServer.GetRenderingInfo(kind));

    internal static double MainThreadMs()
    {
        if (!OperatingSystem.IsWindows()) return 0;
        GetThreadTimes(GetCurrentThread(), out _, out _, out long kernel, out long user);
        return (kernel + user) / 1e4;
    }

    /// <summary>Notes when each part of a frame begins, to see which one is slow.</summary>
    internal sealed partial class Phases : Node
    {
        private readonly ulong[] _at = new ulong[5];
        internal string Text = "";

        public override void _Ready()
        {
            var last = new Late { ProcessPriority = 100000, Do = () => { _at[2] = Time.GetTicksUsec(); Pace.Lap("last nodes"); } };
            ProcessPriority = -100000;
            AddChild(last);
            RenderingServer.Singleton.FramePreDraw += () => { _at[3] = Time.GetTicksUsec(); Pace.Lap("deferred work before drawing"); };
            RenderingServer.Singleton.FramePostDraw += () => { _at[4] = Time.GetTicksUsec(); Pace.Lap("drawing"); };
        }

        /// <summary>At the start of a frame: what the one before spent its time on.</summary>
        internal void Turn()
        {
            ulong now = Time.GetTicksUsec();
            Text = $"steps {(_at[1] - _at[0]) / 1000}, nodes {(_at[2] - _at[1]) / 1000}, rest {(_at[3] - _at[2]) / 1000}, drawing {(_at[4] - _at[3]) / 1000}, after {(now - _at[4]) / 1000}";
            _at[0] = now;
            Pace.Lap("physics and what comes after");
        }

        public override void _Process(double delta)
        {
            _at[1] = Time.GetTicksUsec();
            Pace.Lap("deferred work");
        }

        public override void _PhysicsProcess(double delta) => Pace.Lap("before a physics step");
    }

    private sealed partial class Late : Node
    {
        internal Action Do = null!;
        public override void _Process(double delta) => Do();
    }

    internal static async Task<bool> Run(CampCheckApp app, string what)
    {
        // Half size, so that saving does not hold everything up.
        async Task Capture(string name)
        {
            await app.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            var image = app.GetViewport().GetTexture().GetImage();
            image.Resize(image.GetWidth() / 2, image.GetHeight() / 2, Image.Interpolation.Bilinear);
            string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual");
            Directory.CreateDirectory(folder);
            _ = Task.Run(() => image.SaveJpg(Path.Combine(folder, name + ".jpg"), .93f));
        }
        int failures = 0;
        Pace.Report = true;
        void Check(bool ok, string text) { GD.Print($"WORMHOLE {(ok ? "ok  " : "FAIL")} {text}"); if (!ok) failures++; }
        var phases = new Phases();
        app.GetTree().Root.AddChild(phases);
        async Task Frame() => await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task<bool> Until(Func<bool> done, double most = 40)
        {
            for (ulong start = Time.GetTicksMsec(); !done(); await Frame()) if (Time.GetTicksMsec() - start > most * 1000) return false;
            return true;
        }
        (string mode, string rest) = what.Split(':', 2) is [var m, var r] ? (m, r) : (what, "");
        var zones = rest.Split(',', StringSplitOptions.RemoveEmptyEntries);
        var world = app.World!;
        GameplaySession Game() => app.World!.Gameplay!;
        async Task Ready()
        {
            await Until(() => app.World?.Gameplay != null && !app.Passing && !app.Entering);
            var state = Game().Character;
            state.SetLevel(50);
            state.SetAllAbilities(true);
            state.RestoreAll();
            await Until(() => app.World!.Player!.IsGrounded || app.World.Player.IsSwimming, 5);
        }
        AbilityDef To(string zone) => AbilityDatabase.All.First(a => a.HasFlag("travel") && a.Destination?.Zone == zone);
        bool Cast(AbilityDef spell) { Game().Combat.RestoreCompanionAndCooldowns(null, []); return Game().TryCastForTest(spell.Id); }
        // A druid's circles take the group along, through the wormhole and then behind a loading screen.
        async Task Fellows()
        {
            AbilityDef Circle(string zone) => AbilityDatabase.ForClass("DRUID").First(a => a is { TargetType: AbilityTarget.Group, Destination: { } to } && a.HasFlag("travel") && to.Zone == zone);
            var game = Game();
            // A character without a save only comes through a loading screen as they were in Debug Mode.
            game.Escape.SetDebugEnabled(true);
            game.Character.DebugUnkillable = true;
            game.ChatInput("/bot hold");
            game.ChatInput("/bot 4 medium 45 warrior cleric wizard rogue");
            await Wait(1);
            var all = game.TestPlayers.ToList();
            foreach (var one in all.Take(3)) game.Parties.Invite(game.Character, one.State);
            Check(game.Parties.Own?.Members.Count == 4 && all.Count == 4, "a group of the player and three of four test players");
            string Row(CharacterState s) => $"{s.Name} {s.RaceName} {s.Class} {s.Level}";
            var three = all.Take(3).Select(b => Row(b.State)).ToList();
            var order = game.Parties.Own!.Members.Select(m => m.Name).ToList();
            var ward = new ActiveEffect { Id = "travel_ward", Name = "Ward", Source = "Spell", AcModifier = 5, DurationSeconds = 3000, RemainingSeconds = 2000 };
            all[0].State.AddEffect(ward);
            foreach (string zone in new[] { "butcher", "commonlands" })
            {
                if (zone == "commonlands") await Ready();
                var spell = Circle(zone);
                var here = Game().TestPlayers.Select(b => b.State).ToList();
                foreach (var state in here) state.SpendMana(state.Mana);
                foreach (var (actor, _) in Game().TestPlayers) Game().Content.Place(actor, new(app.World!.Player!.GlobalPosition.X + 1, app.World.Player.GlobalPosition.Y, app.World.Player.GlobalPosition.Z), null);
                // The next world is made without a wormhole, so the second trip leaves from it in the plain way.
                CampCheckApp.WormholeInChecks = zone != "butcher";
                Check(Cast(spell), $"{spell.Name} begins");
                Check(await Until(() => app.World is { Gameplay.Character.IsAlive: true } now && now.ZoneCode == zone && !app.Passing && !app.Entering, 150), $"it leads to {zone}, alive {Game().Character.IsAlive}, still arriving {app.Passing || app.Entering}");
                bool came = await Until(() => Game().TestPlayers.Count() >= 3, 30);
                await Wait(1);
                var there = Game().TestPlayers.ToList();
                Check(came && there.Select(b => Row(b.State)).ToHashSet().SetEquals(three), $"and takes the group's test players along, not the one outside it: {string.Join(", ", there.Select(b => Row(b.State)))}");
                if (!came)
                {
                    var at = app.World!.Player!.GlobalPosition;
                    GD.Print($"WORMHOLE      at {at}, floor {app.World.ClosestFloor(at.X, at.Z, at.Y, 4, float.NaN)}, " + string.Join(" | ", Game().Chat.Texts.TakeLast(5)));
                    return;
                }
                Check(Game().Parties.Own?.Members.Select(m => m.Name).SequenceEqual(order) == true, "the group is the same, with the same leader");
                var (first, tired) = (there.First(b => b.State.Name == all[0].State.Name), there.First(b => b.State.Name == all[2].State.Name).State);
                Check(tired.Mana < tired.MaxMana * .7f && first.State.ActiveEffects.Any(e => e.Id == ward.Id && e.RemainingSeconds is > 1500 and < 2000), $"they are as they were: {tired.Mana} of {tired.MaxMana} mana and {first.State.ActiveEffects.Count(e => e.Id == ward.Id)} ward");
                Check(there.All(b => new Vector3(b.Actor.WorldX, b.Actor.WorldY, b.Actor.WorldZ).DistanceTo(app.World!.Player!.GlobalPosition) < 12f), "and stand by the player");
            }
        }
        /// Any zone, also those no spell leads to.
        void Port(string zone, float seconds) => Game().OpenPort(new Port(zone, null, seconds));

        await Ready();
        if (mode == "fellows")
        {
            await Fellows();
            GD.Print($"WORMHOLE fellows: {failures} failures");
            return failures == 0;
        }
        // Whoever comes through can climb there.
        if (mode == "ladders")
        {
            foreach (string zone in zones)
            {
                Port(zone, 2f);
                await Until(() => app.SkyThereForTest != null);
                app.TakePortForTest(new Port(zone, null, 0f));
                await Until(() => app.World is { Gameplay: not null } now && now.ZoneCode == zone && !app.Passing && !app.Entering, 60);
                int knows = app.World?.Player?.Ladders.Count ?? 0;
                Check(app.World?.ZoneCode == zone && knows > 0 && knows == Ladder.In(zone).Count, $"in {app.World?.ZoneCode} with {knows} ladders to climb");
            }
            GD.Print($"WORMHOLE ladders: {failures} failures");
            return failures == 0;
        }
        if (mode == "sight")
        {
            // A human who sees in the dark through a spell. What waits beyond the wormhole is drawn for the same eyes.
            var held = GameClock.Fixed;
            GameClock.Fixed = 0;
            Game().Character.AddEffect(new ActiveEffect { Id = "sight_check", Name = "Sight", Source = "Spell", NightSight = NightSight.Ultravision, DurationSeconds = 3000, RemainingSeconds = 3000 });
            await Wait(.5);
            foreach (string zone in zones)
            {
                var from = app.World;
                Port(zone, 2f);
                Check(await Until(() => app.SkyThereForTest != null) && app.SkyThereForTest!.Eyes == NightSight.Ultravision, $"{zone} is seen through the wormhole with {app.SkyThereForTest?.Eyes}");
                app.TakePortForTest(new Port(zone, null, 0f));
                int frames = 0, wrong = 0;
                for (ulong start = Time.GetTicksMsec(), there = 0; Time.GetTicksMsec() - start < 60000 && (there == 0 || Time.GetTicksMsec() - there < 1500); frames++)
                {
                    await Frame();
                    if (app.World is { } at && at.Sky.Eyes != NightSight.Ultravision) wrong++;
                    if (there == 0 && app.World != from && app.World?.Gameplay != null && !app.Passing && !app.Entering) there = Time.GetTicksMsec();
                }
                Check(app.World?.ZoneCode == zone && wrong == 0, $"and nothing changes on the way in: {wrong} of {frames} frames differ");
            }
            GameClock.Fixed = held;
            GD.Print($"WORMHOLE sight: {failures} failures");
            return failures == 0;
        }
        if (mode == "pictures")
        {
            string zone = zones[0];
            float seconds = 7f;
            var place = AbilityDatabase.All.FirstOrDefault(a => a.HasFlag("travel") && a.Destination?.Zone == zone)?.Destination;
            await Wait(1);
            if (zones.Length > 1)
            {
                app.World!.CameraRig.AddYaw(float.Parse(zones[1], System.Globalization.CultureInfo.InvariantCulture));
                await Wait(.3);
            }
            bool now = zones.Contains("now");
            if (!now) Game().OpenPort(new Port(zone, place, seconds));
            foreach (float at in now ? [] : new[] { .5f, 1.3f, 2.5f, 4f, 6.6f })
            {
                await Until(() => app.Hole!.Age >= at);
                GD.Print($"WORMHOLE picture cast-{at} {app.Hole!.Now}");
                await Capture($"wormhole-{zone}-1-cast-{at:0.0}");
            }
            var go = Game().Combat;
            app.TakePortForTest(new Port(zone, place, 0f));
            for (int i = 0; i < 70 && (app.Passing || i == 0); i++)
            {
                GD.Print($"WORMHOLE picture go-{i} {app.Hole?.Now}");
                await Capture($"wormhole-{zone}-2-go-{i:00}");
                await Wait(.05);
            }
            await Until(() => !app.Passing);
            await Wait(1);
            await Capture($"wormhole-{zone}-3-there");
            Check(app.World!.ZoneCode == zone, $"in {app.World.ZoneCode}");
        }
        if (mode == "cancel")
        {
            Port(zones[0], 4f);
            await Until(() => app.Hole!.Age > 3.6f);
            var hole = app.Hole!;
            Game().ClosePort();
            for (int i = 0; i < 6 && GodotObject.IsInstanceValid(hole); i++) { await Capture($"wormhole-cancel-{i}"); await Wait(.05); }
        }
        if (mode is "times" or "stress")
        {
            foreach (string zone in zones)
            {
                double worst = 0, busiest = 0;
                var slow = new List<string>();
                async Task Measure(Func<bool> done, string part)
                {
                    ulong last = Time.GetTicksUsec(), start = last;
                    double before = MainThreadMs();
                    ulong compiled = Compiled();
                    double collected = GC.GetTotalPauseDuration().TotalMilliseconds;
                    while (!done())
                    {
                        await Frame();
                        phases.Turn();
                        ulong now = Time.GetTicksUsec();
                        double ms = (now - last) / 1000.0;
                        last = now;
                        double own = MainThreadMs() - before;
                        before += own;
                        busiest = Math.Max(busiest, own);
                        double collecting = GC.GetTotalPauseDuration().TotalMilliseconds - collected;
                        collected += collecting;
                        ulong more = Compiled() - compiled;
                        compiled += more;
                        if (ms > 25 && own > 40) slow.Add($"until {Time.GetTicksMsec()}: {ms:0} ms ({phases.Text}), work {own:0}, {more} pipelines, collecting {collecting:0} ms, {app.LastStep} at {part} {(now - start) / 1e6:0.00} s ({app.Hole?.Now})");
                        worst = Math.Max(worst, ms);
                        if (now - start > 60e6) { Check(false, $"{part} of {zone} never ended"); return; }
                    }
                }
                app.PortTimes.Clear();
                ulong begun = Time.GetTicksMsec();
                if (mode == "times")
                {
                    ulong quiet = Time.GetTicksMsec();
                    await Measure(() => Time.GetTicksMsec() - quiet > 1000, "standing");
                    GD.Print($"WORMHOLE {zone}: longest frame while standing {worst:0.0} ms, work {busiest:0}");
                    (worst, busiest) = (0, 0);
                    Port(zone, 8f);
                    await Measure(() => app.Hole is null or { Age: > 8f }, "cast");
                }
                app.TakePortForTest(new Port(zone, null, 0f));
                await Measure(() => !app.Passing, "passage");
                Check(app.World?.ZoneCode == zone && app.World.Gameplay != null, $"{zone}: longest frame {worst:0.0} ms, most work {busiest:0} ms, {(Time.GetTicksMsec() - begun) / 1000.0:0.0} s in all, {string.Join("; ", app.PortTimes)}");
                foreach (string s in slow) GD.Print($"WORMHOLE {zone} slow frame {s}");
                Pace.PrintMarks();
                if (mode == "times") await Ready();
            }
        }
        if (mode == "rules")
        {
            var player = app.World!.Player!;
            var spot = player.GlobalPosition;
            var spell = To("commonlands");
            Check(Cast(spell), $"{spell.Name} is being cast for {Game().Combat.CastTotal:0.0} s");
            await Wait(.1);
            Check(app.Hole != null, "the wormhole opens with the cast");
            await Wait(1.2);
            Game().Combat.CancelCast();
            await Wait(.1);
            Check(app.Hole == null && !app.Passing && player.InputEnabled, "breaking off closes it, and the player keeps control");
            await Wait(.2);
            Check(Cast(spell) && app.HasDestination, "casting again at once works, with what was loaded");
            await Wait(.1);
            Check(app.Hole != null, "the second one is open");
            Game().Character.TakeDamage(1000000);
            await Wait(.3);
            Check(app.Hole == null && app.World!.ZoneCode == "gfaydark", "death closes it");
            Check(await Until(() => Game().Character.IsAlive, 60), "alive again");
            await Ready();
            await Until(() => app.World!.Player!.InputEnabled, 5);
            // Within the zone.
            player = app.World!.Player!;
            var home = app.World.HomeSpawn ?? app.World.PlayerSpawn;
            var away = AbilityDatabase.All.First(a => a.HasFlag("travel") && a.Destination?.Zone == "gfaydark").Destination!;
            Check(Game().Travel(away), "a teleport inside the zone starts");
            Check(app.Passing, "it is shown");
            ulong began = Time.GetTicksMsec();
            Check(await Until(() => !app.Passing, 10), "it ends");
            for (int i = 0; i < 5; i++) await Frame();
            var landing = app.World.Landing(away)!.Value.At;
            Check(player.GlobalPosition.DistanceTo(landing) < 1f && player.InputEnabled, $"input {player.InputEnabled}, focus {app.GetViewport().GuiGetFocusOwner()?.Name}, helpless {Game().Character.IsHelpless}, it took {Time.GetTicksMsec() - began} ms and ends {player.GlobalPosition.DistanceTo(landing):0.00} m from the landing");
            Check(player.ModelRoot.Visible && player.ModelRoot.Scale.IsEqualApprox(Vector3.One * player.ModelRoot.Scale.X) && app.World.CameraRig.Camera.Current, "body and camera are back");
            // The whole way, by spell, and at once back by an instant one.
            var bags = Game().Character.Inventory.AllIds().Count();
            Check(Cast(spell), "the spell is cast to the end");
            await Until(() => app.Passing, 30);
            Check(app.Passing, "the player goes through");
            Game().Travel(away); // ignored on the way
            Check(await Until(() => !app.Passing, 60) && app.World!.ZoneCode == "commonlands", $"in {app.World?.ZoneCode}");
            var there = app.World!.Landing(spell.Destination!)!.Value.At;
            Check(app.World.Player!.GlobalPosition.DistanceTo(there) < 1.5f, $"{app.World.Player.GlobalPosition.DistanceTo(there):0.00} m from the landing");
            Check(Game().Character.Level == 50 && Game().Character.Inventory.AllIds().Count() == bags, "level and bags came along");
            Check(app.World.Player.InputEnabled && app.World.CameraRig.Camera.Current, "control and camera are the player's");
            Game().Travel(away);
            Check(app.Passing, "and back at once");
            Check(await Until(() => !app.Passing, 60) && app.World!.ZoneCode == "gfaydark", $"in {app.World?.ZoneCode}");
            await Wait(.5);
            var worlds = app.GetTree().Root.FindChildren("WorldEnvironment", "WorldEnvironment", true, false);
            Check(worlds.Count == 1, $"{worlds.Count} world is left: {string.Join(", ", worlds.Select(w => w.GetPath()))}");
        }
        GD.Print($"WORMHOLE {failures} failures");
        return failures == 0;
    }
}
