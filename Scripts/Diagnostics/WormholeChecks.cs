using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Teleports through wormholes. "pictures:zone" saves a picture of each stage, "pictures:zone,0,now" those of a teleport without a cast, "times:zone,zone" measures the longest frames,
/// "rules" breaks spells off, dies and jumps within a zone, and "stress:zone,zone" goes back and forth without a rest.
/// </summary>
internal static partial class WormholeChecks
{
    // Other programs make frames slow as well. The work of the main thread is what the game itself is to blame for.
    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern bool GetThreadTimes(nint thread, out long made, out long ended, out long kernel, out long user);
    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern nint GetCurrentThread();

    private static ulong Compiled() => new[]
    {
        RenderingServer.RenderingInfo.PipelineCompilationsCanvas, RenderingServer.RenderingInfo.PipelineCompilationsMesh, RenderingServer.RenderingInfo.PipelineCompilationsSurface,
        RenderingServer.RenderingInfo.PipelineCompilationsDraw, RenderingServer.RenderingInfo.PipelineCompilationsSpecialization,
    }.Aggregate(0ul, (sum, kind) => sum + RenderingServer.GetRenderingInfo(kind));

    private static double MainThreadMs()
    {
        if (!OperatingSystem.IsWindows()) return 0;
        GetThreadTimes(GetCurrentThread(), out _, out _, out long kernel, out long user);
        return (kernel + user) / 1e4;
    }

    /// <summary>Notes when each part of a frame begins, to see which one is slow.</summary>
    private sealed partial class Phases : Node
    {
        private readonly ulong[] _at = new ulong[5];
        internal string Text = "";

        public override void _Ready()
        {
            var last = new Late { ProcessPriority = 100000, Do = () => _at[2] = Time.GetTicksUsec() };
            ProcessPriority = -100000;
            AddChild(last);
            RenderingServer.Singleton.FramePreDraw += () => _at[3] = Time.GetTicksUsec();
            RenderingServer.Singleton.FramePostDraw += () => _at[4] = Time.GetTicksUsec();
        }

        /// <summary>At the start of a frame: what the one before spent its time on.</summary>
        internal void Turn()
        {
            ulong now = Time.GetTicksUsec();
            Text = $"steps {(_at[1] - _at[0]) / 1000}, nodes {(_at[2] - _at[1]) / 1000}, rest {(_at[3] - _at[2]) / 1000}, drawing {(_at[4] - _at[3]) / 1000}, after {(now - _at[4]) / 1000}";
            _at[0] = now;
        }

        public override void _Process(double delta) => _at[1] = Time.GetTicksUsec();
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
        /// Any zone, also those no spell leads to.
        void Port(string zone, float seconds) => Game().OpenPort(new Port(zone, null, seconds));

        await Ready();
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
                if (mode == "times") await Ready();
            }
        }
        if (mode == "rules")
        {
            var player = app.World!.Player!;
            var spot = player.GlobalPosition;
            var spell = To("commons");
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
            Check(await Until(() => !app.Passing, 60) && app.World!.ZoneCode == "commons", $"in {app.World?.ZoneCode}");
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
