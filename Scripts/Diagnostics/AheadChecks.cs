using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The next zone loads while the player comes close to a zone line, and crossing only swaps the two. CAMP_CHECK_ZONELINES_ONLY=ahead in a
/// private world, CAMP_CHECK_ONLINE_ONLY=ahead on a server. Both go from Greater Faydark to Butcherblock and back.
/// "pace:zone,zone" measures frames, memory and crossings with a window: from --zone over the line to the first, from there to the second, and so on.
/// </summary>
internal static class AheadChecks
{
    private const string Here = "gfaydark", There = "butcher";

    private static bool Settled(CampCheckApp app, string zone) => app.World is { Gameplay: { Entering: false } } w && w.ZoneCode == zone && app.LoadingForTest == null && !app.Passing && !app.Entering && !app.ChangingForTest;

    /// <summary>A spot this far from the line, on the way from the middle of the zone.</summary>
    internal static Vector3 Off(WorldSession world, string to, float meters)
    {
        var regions = world.Regions ?? throw new InvalidOperationException($"{world.ZoneCode} has no regions.");
        var focus = new Vector3(world.Meta.Focus.X, 0, world.Meta.Focus.Z);
        Vector3? best = null;
        float off = float.MaxValue;
        for (float x = world.Meta.Bounds.MinX + 4; x < world.Meta.Bounds.MaxX; x += 6)
            for (float z = world.Meta.Bounds.MinZ + 4; z < world.Meta.Bounds.MaxZ; z += 6)
            {
                float y = world.ClosestFloor(x, z, world.Meta.Focus.Y, 1e5f, float.NaN);
                if (float.IsNaN(y)) continue;
                var at = new Vector3(x, y + .1f, z);
                if (regions.LineNear(at + Vector3.Up * .8f, meters + 12, e => e.To == to) is not var (_, far) || MathF.Abs(far - meters) > 5) continue;
                float score = MathF.Abs(far - meters) * 20 + new Vector3(x, 0, z).DistanceTo(focus) * .01f;
                if (score < off) (off, best) = (score, at);
            }
        return best ?? throw new InvalidOperationException($"Nowhere in {world.ZoneCode} is {meters:0} m from the line to {to}.");
    }

    internal static async Task<bool> RunAsync(CampCheckApp app)
    {
        int failures = 0;
        void Check(bool ok, string what)
        {
            GD.Print($"AHEAD {(ok ? "ok  " : "FAIL")} {what}");
            if (!ok) failures++;
        }
        async Task Until(Func<bool> done, string what, double seconds)
        {
            for (ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000); !done(); await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame))
                if (Time.GetTicksMsec() > end) throw new TimeoutException($"{what} ({app.AheadForTest ?? "nothing ahead"})");
        }
        await Common(app, Check, Until);

        // The same zone by spell takes what was loaded.
        await Near(app, There, 20, Until);
        app.TakePortForTest(new Port(There, new SpellDestination(There, 0, 0, 0, 0), 0f));
        await Until(() => app.Passing, "the wormhole", 5);
        Check(app.DestinationReady, "a teleport to the zone that is loaded ahead uses it");
        await Until(() => Settled(app, There), "the arrival through the wormhole", 60);
        Check(!app.HasDestination, "nothing is left over");
        GD.Print($"AHEAD {failures} failures");
        return failures == 0;
    }

    private static async Task Near(CampCheckApp app, string to, float meters, Func<Func<bool>, string, double, Task> Until)
    {
        app.World!.Player!.TeleportTo(Off(app.World, to, meters));
        await Until(() => app.AheadReady, $"{to} to be loaded ahead", 60);
    }

    /// <summary>Begins and ends in Greater Faydark.</summary>
    private static async Task Common(CampCheckApp app, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<Task>? moved = null)
    {
        async Task Frame() => await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Wait(double seconds) { for (ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000); Time.GetTicksMsec() < end;) await Frame(); }
        static int Loose() => Node.GetOrphanNodeIds().Count;
        // By name, for whoever has to find out what was forgotten.
        static HashSet<ulong> Roots() => ((Godot.Collections.Array)Node.GetOrphanNodeIds()).Select(i => i.AsUInt64()).Where(i => GodotObject.InstanceFromId(i) is Node n && n.GetParent() == null).ToHashSet();
        async Task Freed(int loose, HashSet<ulong> before, int most, string what)
        {
            for (ulong end = Time.GetTicksMsec() + 10000; Loose() > loose + most && Time.GetTicksMsec() < end;) await Frame();
            var left = Roots().Except(before).Select(i => (Node)GodotObject.InstanceFromId(i)).GroupBy(n => $"{n.GetType().Name} {n.Name} with {n.FindChildren("*", "", true, false).Count}").Select(g => $"{g.Count()} x {g.Key}");
            Check(Loose() <= loose + most, $"{what}, {Loose() - loose} parts left{(Loose() > loose + most ? ": " + string.Join("; ", left.Take(25)) : "")}");
        }
        CampCheckApp.AheadInChecks = true;
        var world = app.World!;
        var player = world.Player!;
        player.TeleportTo(Off(world, There, 75));
        await Wait(1);
        Check(app.AheadForTest == null, "75 m from the line nothing loads");
        Check(CampCheckApp.AheadMeters(2) == 30 && CampCheckApp.AheadMeters(8) is > 75 and < 85 && CampCheckApp.AheadMeters(50) == 100, "it begins further away for somebody who runs faster, up to 100 m");
        int loose = Loose();
        var known = Roots();
        player.TeleportTo(Off(world, There, 25));
        await Until(() => app.AheadForTest != null, "loading at 25 m", 2);
        ulong began = Time.GetTicksMsec();
        await Until(() => app.AheadReady, "the zone ahead", 60);
        Check(app.World == world && player.InputEnabled && MobCatalog.Here == Here && app.LoadingForTest == null, $"{There} is loaded ahead in {(Time.GetTicksMsec() - began) / 1000.0:0.0} s, and the player goes on in {app.World!.ZoneCode}");
        int most = Loose();
        player.TeleportTo(Off(world, There, 75));
        await Wait(2);
        Check(app.AheadReady, "a short way off it stays");
        player.TeleportTo(Off(world, There, 180));
        await Until(() => app.AheadForTest == null, "it to go", 2);
        await Freed(loose, known, 5, $"far away it is dropped, with all its {most - loose} parts");

        // What the player changes on the screen meanwhile.
        await Near(app, There, 20, Until);
        File.AppendAllText(UiLooks.EditorFile, "\n");
        File.SetLastWriteTimeUtc(UiLooks.EditorFile, DateTime.UtcNow.AddSeconds(5));
        await Until(() => !app.AheadReady, "it to be made again", 2);
        await Until(() => app.AheadReady, "the new one", 60);
        Check(true, "it is made again when a window has been moved");

        // Over the line.
        world.Gameplay!.Character.TakeDamage(3);
        int hp = world.Gameplay.Character.Hp;
        var windows = Windows(world);
        await Cross(app, There, Check, Until, atOnce: true);
        Check(app.World!.Gameplay!.Character.Hp >= hp && app.World.Gameplay.Character.Hp < app.World.Gameplay.Character.MaxHp && MobCatalog.Here == There && app.World.Hud.IsInsideTree() && app.World.Gameplay.ActionBar.IsInsideTree(), "with their wounds, windows and the right creatures");
        int waiting = app.World.Gameplay!.WindowsWaiting;
        int far = app.World.Gameplay.Actors.Following;
        await Until(() => app.World.Gameplay.WindowsWaiting == 0, "all windows", 3);
        Check(app.World.Gameplay.Actors.Following == 0 && app.World.Gameplay.Actors.AllThereForTest, $"and so do the creatures, {far} of them after the first pictures");
        await Wait(.2);
        var here = Windows(app.World);
        var differ = windows.Except(here).Concat(here.Except(windows)).ToList();
        Check(waiting > 10 && windows.SequenceEqual(here), $"{waiting} closed windows follow one by one, whole and in their usual order{(differ.Count > 0 ? ": " + string.Join("; ", differ) : "")}");
        if (moved != null) await moved();
        player = app.World.Player!;
        await Wait(1.5);
        Check(app.AheadForTest == null, "the zone they came from does not load while they stand there");

        // Straight over, before the zone is there.
        player.TeleportTo(Off(app.World, Here, 75));
        await Wait(1);
        player.TeleportTo(Off(app.World, Here, 20));
        await Until(() => app.AheadForTest != null, "the way back to load", 3);
        Check(!app.AheadReady, "it has only begun: " + app.AheadForTest);
        await Cross(app, Here, Check, Until, atOnce: false);
        if (moved != null) await moved();
        await Wait(1);
        await Freed(loose, known, 20, "the old zones are freed");
    }

    /// <summary>The windows of a session in the order they are in the scene, each with how many parts of the engine's own it has. Lists that follow the zone are not counted.</summary>
    private static List<string> Windows(WorldSession world)
    {
        return world.Gameplay!.GetChildren().OfType<CanvasLayer>().Select(w => $"{w.GetType().Name} {(w is UI.EscapeMenuUI or UI.HelpWindow or UI.GuildWindow ? Parts(w) : 0)}").ToList();
        static int Parts(Node node) => 1 + node.GetChildren().Sum(Parts);
    }

    private static async Task Cross(CampCheckApp app, string to, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, bool atOnce)
    {
        var world = app.World!;
        var place = world.Regions!.LineNear(world.Player!.GlobalPosition + Vector3.Up * .8f, 60, e => e.To == to)!.Value.Exit;
        var at = world.Regions.ToServer(world.Player.GlobalPosition);
        bool screen = false;
        ulong start = Time.GetTicksMsec();
        world.Gameplay!.Travel(place.From(at.X, at.Y, at.Z, 0), onFoot: true);
        await Until(() => { screen |= app.LoadingForTest != null; return Settled(app, to) || app.World is { } now && now.ZoneCode == to && now.Player!.IsPhysicsProcessing() && app.LoadingForTest == null; }, "the crossing", 60);
        double ms = Time.GetTicksMsec() - start;
        var landing = app.World!.Landing(place.From(at.X, at.Y, at.Z, 0))?.At;
        Check(screen == !atOnce, $"{(atOnce ? "without" : "with")} a loading screen, {ms:0} ms ({app.CrossedForTest})");
        // A stand-in zone may have no ground at the real place.
        if (landing is { } spot) Check(app.World.Player!.GlobalPosition.DistanceTo(spot) < 1.5f, $"{app.World.Player.GlobalPosition.DistanceTo(spot):0.0} m from the landing");
        await Until(() => Settled(app, to) && app.World.Player.InputEnabled, "control", 10);
    }

    /// <summary>What loading ahead costs, stage by stage, and how long a crossing takes with it and without it.</summary>
    internal static async Task<bool> PaceAsync(CampCheckApp app, string[] zones)
    {
        int failures = 0;
        async Task Frame() => await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> done, string what, double seconds)
        {
            for (ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000); !done(); await Frame())
                if (Time.GetTicksMsec() > end) throw new TimeoutException($"{what} ({app.AheadForTest ?? "nothing ahead"})");
        }
        static string Memory()
        {
            using var me = System.Diagnostics.Process.GetCurrentProcess();
            return $"{me.WorkingSet64 / 1048576} MB, of which C# {GC.GetTotalMemory(false) / 1048576}, graphics card {Performance.GetMonitor(Performance.Monitor.RenderVideoMemUsed) / 1048576:0} MB";
        }
        // Frames until something is done, and at least for some time.
        var phases = new WormholeChecks.Phases();
        async Task Measure(string what, Func<bool> done, double atLeast, ulong since = 0)
        {
            var frames = new List<double>();
            var works = new List<double>();
            ulong start = since != 0 ? since : Time.GetTicksUsec(), last = start, compiled = WormholeChecks.Compiled();
            double work = WormholeChecks.MainThreadMs(), finished = 0, collected = GC.GetTotalPauseDuration().TotalMilliseconds;
            while (finished == 0 || (last - start) / 1e6 < atLeast)
            {
                await Frame();
                ulong now = Time.GetTicksUsec();
                frames.Add((now - last) / 1000.0);
                last = now;
                double more = WormholeChecks.MainThreadMs(), stopped = GC.GetTotalPauseDuration().TotalMilliseconds;
                phases.Turn();
                if (frames[^1] > 40) Pace.Mark($"frame of {frames[^1]:0} ms ended: {phases.Text}; main thread worked {more - work:0}, collecting {stopped - collected:0}");
                collected = stopped;
                works.Add(more - work);
                work = more;
                if (finished == 0 && done()) finished = (now - start) / 1e6;
                if (now - start > 90e6) throw new TimeoutException(what);
            }
            Pace.PrintMarks();
            var sorted = frames.Order().ToList();
            GD.Print($"PACE {app.World?.ZoneCode} {what}: done after {finished:0.00} s; {frames.Count} frames, mean {frames.Average():0.0} ms, 99% under {sorted[(int)(sorted.Count * .99)]:0.0}, longest {sorted[^1]:0.0}, over 25 ms {frames.Count(f => f > 25)}, over 50 ms {frames.Count(f => f > 50)}; most main thread work {works.Max():0} ms; {WormholeChecks.Compiled() - compiled} pipelines; {Memory()}");
        }
        async Task Leave(string to)
        {
            app.World!.Player!.TeleportTo(Off(app.World, to, 180));
            await Until(() => app.AheadForTest == null, "nothing ahead", 5);
        }
        async Task Cross(string to)
        {
            var world = app.World!;
            var exit = world.Regions!.LineNear(world.Player!.GlobalPosition + Vector3.Up * .8f, 60, e => e.To == to)!.Value.Exit;
            var at = world.Regions.ToServer(world.Player.GlobalPosition);
            // Most of the work happens in here.
            ulong touched = Time.GetTicksUsec();
            world.Gameplay!.Travel(exit.From(at.X, at.Y, at.Z, 0), onFoot: true);
            await Measure($"to {to}, crossing", () => app.World is { Player: { } p } now && now.ZoneCode == to && p.IsPhysicsProcessing() && p.InputEnabled && app.LoadingForTest == null, 3, touched);
            if (CampCheckApp.AheadStage > 0) GD.Print($"PACE {app.CrossedForTest}");
        }
        CampCheckApp.AheadInChecks = true;
        Pace.Report = true;
        app.AddChild(phases);
        // In play, the character select has done this.
        foreach (var noise in EffectShaders.Noises) noise();
        await EffectShaders.DrawSmallAsync(app);
        if (zones[0] == "churn")
        {
            // Runs into the way and out again very fast, so that loading is dropped at every point of it: pace:churn,butcher,60
            var dice = new Random(zones.Length > 3 ? int.Parse(zones[3]) : 1);
            var (by, off) = (Off(app.World!, zones[1], 20), Off(app.World!, zones[1], 180));
            CampCheckApp.AheadStage = 3;
            for (int i = 0; i < int.Parse(zones[2]); i++)
            {
                app.World!.Player!.TeleportTo(by);
                await Until(() => app.AheadForTest != null, "loading", 10);
                double stay = dice.NextDouble() switch { < .5 => dice.NextDouble(), < .9 => dice.NextDouble() * 8, _ => dice.NextDouble() * 25 };
                for (ulong end = Time.GetTicksMsec() + (ulong)(stay * 1000); Time.GetTicksMsec() < end;) await Frame();
                string at = app.AheadForTest ?? "gone";
                app.World.Player.TeleportTo(off);
                await Until(() => app.AheadForTest == null, "it to go", 10);
                GD.Print($"PACE churn {i + 1}: dropped after {stay:0.00} s, {at}");
            }
            return true;
        }
        if (zones[0] == "memory")
        {
            // To the zone and back, many times. What stays behind each time adds up.
            string start = app.World!.ZoneCode;
            for (int i = 0; i < int.Parse(zones[2]) * 2; i++)
            {
                string to = i % 2 == 0 ? zones[1] : start;
                app.World!.Player!.TeleportTo(Off(app.World, to, 75));
                for (ulong end = Time.GetTicksMsec() + 600; Time.GetTicksMsec() < end;) await Frame();
                app.World.Player.TeleportTo(Off(app.World, to, 20));
                CampCheckApp.AheadStage = zones[3] == "usual" ? 0 : 3;
                if (CampCheckApp.AheadStage > 0) await Until(() => app.AheadReady, "the zone ahead", 60);
                if (zones[3] == "drop")
                {
                    app.World.Player.TeleportTo(Off(app.World, to, 180));
                    await Until(() => app.AheadForTest == null, "it to go", 5);
                    CampCheckApp.AheadStage = 0;
                    app.World.Player.TeleportTo(Off(app.World, to, 20));
                }
                var at = app.World.Regions!.ToServer(app.World.Player.GlobalPosition);
                app.World.Gameplay!.Travel(app.World.Regions.LineNear(app.World.Player.GlobalPosition + Vector3.Up * .8f, 60, e => e.To == to)!.Value.Exit.From(at.X, at.Y, at.Z, 0), onFoot: true);
                await Until(() => Settled(app, to), "the crossing", 60);
                if (i % 2 == 0) continue;
                for (ulong end = Time.GetTicksMsec() + 1500; Time.GetTicksMsec() < end;) await Frame();
                GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
                for (int k = 0; k < 5; k++) await Frame();
                GD.Print($"PACE memory round {i / 2 + 1}: {Memory()}, engine {Performance.GetMonitor(Performance.Monitor.MemoryStatic) / 1048576:0} MB, {Performance.GetMonitor(Performance.Monitor.ObjectCount)} objects, {Performance.GetMonitor(Performance.Monitor.ObjectNodeCount)} nodes, {Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount)} loose, {Performance.GetMonitor(Performance.Monitor.ObjectResourceCount)} resources");
            }
            return true;
        }
        foreach (string to in zones)
        {
            string from = app.World!.ZoneCode;
            CampCheckApp.AheadStage = 0;
            app.World.Player!.TeleportTo(Off(app.World, to, 25));
            await Measure("settling", () => true, 3);
            await Measure("nothing ahead", () => true, 4);
            foreach (int stage in new[] { 2, 3 })
            {
                await Leave(to);
                await Measure("before", () => true, 1.5);
                app.World.Player!.TeleportTo(Off(app.World, to, 25));
                CampCheckApp.AheadStage = stage;
                string part = stage == 2 ? "the zone" : "the zone, creatures and windows";
                await Measure($"loading {to} ahead, {part}", () => app.AheadReady, 0);
                await Measure($"standing with {to} ahead, {part}", () => true, 4);
                if (stage == 3) break;
                app.World.Player.TeleportTo(Off(app.World, to, 180));
                await Measure($"dropping {to}", () => app.AheadForTest == null, 2);
                CampCheckApp.AheadStage = 0;
            }
            await Cross(to);
            // The usual way, for comparison.
            CampCheckApp.AheadStage = 0;
            await app.ToSignal(app.GetTree().CreateTimer(2), SceneTreeTimer.SignalName.Timeout);
            await app.TravelAsync(app.World!, from, null);
            app.World!.Player!.TeleportTo(Off(app.World, to, 25));
            await Measure("settling", () => true, 2);
            GD.Print("PACE the usual way:");
            await Cross(to);
        }
        return failures == 0;
    }

    /// <summary>With a second player who watches, and is in the first one's group.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, Func<string> seen, Func<List<string>> said, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        int Said(string text) { var all = said(); lock (all) return all.Count(l => l.Contains(text)); }
        var mine = app.World!.Gameplay!;
        mine.ChatInput("/invite " + mine.OtherPlayers.Single().Name);
        await app.ToSignal(app.GetTree().CreateTimer(.5), SceneTreeTimer.SignalName.Timeout);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await Until(() => mine.Parties.Own?.Members.Count == 2, "the group", 10);
        await Until(() => seen() == "Firsty", "the friend to see the player", 10);
        await Common(app, Check, Until, async () =>
        {
            string zone = app.World!.ZoneCode;
            await Until(() => seen() == (zone == Here ? "Firsty" : ""), $"what the friend sees after the way to {zone}", 10);
            await Until(() => app.World!.Gameplay!.Parties.Own?.Members.Count == 2 && app.World.Gameplay.HasCreatures, "the group and the server's creatures", 20);
            Check(true, $"group, creatures and the friend's view are right in {zone}");
        });
        Check(Said("Firsty enters the world") == 1 && Said("Firsty has left") == 0, "the server never took them for offline");
    }
}
