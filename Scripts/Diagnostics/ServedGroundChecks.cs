using System.Diagnostics;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// What a server keeps of a zone. CAMP_CHECK_SERVED=zone,zone compares its own lines of sight with those of the physics engine, reads patrol
/// routes back from the disk, and looks whether private copies share the ground.
/// </summary>
internal static class ServedGroundChecks
{
    private const int Lines = 20_000;

    internal static async Task<bool> RunAll(Node host, string cache, string assets, string zones)
    {
        int failed = 0;
        void Check(bool ok, string what) { GD.Print($"SERVED {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) failed++; }
        foreach (string zone in zones.Split(','))
        {
            var folder = Directory.CreateTempSubdirectory("eq-served-");
            var space = new SubViewport { OwnWorld3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, Size = new Vector2I(2, 2) };
            try
            {
                var world = await WorldSession.BuildShellAsync(cache, assets, zone, folder.FullName);
                host.AddChild(space);
                space.AddChild(world.WorldRoot);
                world.WorldRoot.AddChild(world.BodyForTest());
                for (int i = 0; i < 3; i++) await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                var physics = world.WorldRoot.GetWorld3D().DirectSpaceState;
                var luck = new Random(7);
                Vector3 Spot()
                {
                    var face = world.FacesForTest;
                    int i = luck.Next(face.Length / 3) * 3;
                    return (face[i] + face[i + 1] + face[i + 2]) / 3f + new Vector3(luck.NextSingle() - .5f, .3f + luck.NextSingle() * 2f, luck.NextSingle() - .5f);
                }
                int differ = 0, blocked = 0;
                double engineMs = 0, ownMs = 0;
                for (int i = 0; i < Lines; i++)
                {
                    Vector3 from = Spot(), to = from + new Vector3(luck.NextSingle() - .5f, (luck.NextSingle() - .5f) * .2f, luck.NextSingle() - .5f).Normalized() * (i % 2 == 0 ? .6f : 1f + luck.NextSingle() * 60f);
                    // Along the edges of the grid, where a square could be left out.
                    if (i % 10 == 0) to.X = from.X;
                    if (i % 10 == 1) from.Z = to.Z = MathF.Round(from.Z / 12f) * 12f;
                    long start = Stopwatch.GetTimestamp();
                    using var query = PhysicsRayQueryParameters3D.Create(from, to, 1);
                    bool engine = physics.IntersectRay(query).Count > 0;
                    engineMs += Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                    start = Stopwatch.GetTimestamp();
                    bool own = world.Solid(from, to);
                    ownMs += Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                    if (engine) blocked++;
                    if (engine != own && differ++ < 5) GD.Print($"SERVED {zone}: {from} to {to} is {(engine ? "blocked" : "free")} for the engine only");
                }
                Check(differ <= Lines / 1000 && blocked > 0, $"{zone}: {differ} of {Lines} lines differ from the physics engine, {blocked} are blocked; {engineMs * 1000 / Lines:0.0} and {ownMs * 1000 / Lines:0.0} µs each");

                var twin = await WorldSession.BuildShellAsync(cache, assets, zone, folder.FullName);
                Check(twin.FacesForTest == world.FacesForTest && twin.Paths == world.Paths && twin.Routes == world.Routes, $"{zone}: a second one of it shares the ground");
                twin.WorldRoot.Free();

                world.Paths!.Immediate = true;
                var legs = Enumerable.Range(0, 40).Select(_ => (From: Spot(), To: Spot(), Fish: false)).Where(l => l.From.DistanceTo(l.To) < 400f).Append((From: Spot(), To: Spot(), Fish: false)).ToList();
                var first = legs.Select(l => world.Routes!.Get(l, () => world.Paths.Patrol(new(l.From.X, l.From.Y, l.From.Z), new(l.To.X, l.To.Y, l.To.Z), l.Fish))!).ToList();
                world.Routes!.Save();
                string file = Path.Combine(folder.FullName, zone + ".bin");
                var again = new RouteBook(world.PrintForTest, file);
                Check(again.Read >= legs.Distinct().Count() && legs.Zip(first).All(l => again.Get(l.First, () => null) is { IsKnown: true } way && way.EndsEarly == l.Second.EndsEarly && way.Corners.SequenceEqual(l.Second.Corners)),
                    $"{zone}: {again.Read} routes come back from the disk as they were, {first.Count(w => w.Corners.Length > 0)} of them with corners");
                Check(new RouteBook([.. world.PrintForTest.Reverse()], file).Read == 0, $"{zone}: routes of another ground are not used");
                File.WriteAllBytes(file, File.ReadAllBytes(file)[..^5]);
                Check(new RouteBook(world.PrintForTest, file).Read < again.Read, $"{zone}: a damaged file is no trouble");
            }
            catch (Exception e) { Check(false, $"{zone}: {e}"); }
            finally
            {
                space.QueueFree();
                folder.Delete(true);
            }
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        GD.Print($"SERVED finished, {failed} failed");
        return failed == 0;
    }

    /// <summary>
    /// Works out the patrol routes ahead of time: CAMP_CHECK_ROUTES=zone,zone or =all runs each zone without players for some hours of
    /// its own time, and puts what the patrols asked for beside the zone's files. =all/4/0 does every fourth zone, to share the work.
    /// </summary>
    internal static async Task<bool> Learn(Node host, CmdLineOptions opts, string cache, string assets, string zones)
    {
        const float step = .25f, hours = 3f, most = 240f;
        string[] part = zones.Split('/');
        var all = part[0] == "all" ? Shared.CacheLayout.ListConvertedZones(cache) : part[0].Split(',').ToList();
        if (part.Length == 3) all = all.Where((_, i) => i % int.Parse(part[1]) == int.Parse(part[2])).ToList();
        int failed = 0;
        foreach (string zone in all)
        {
            var folder = Directory.CreateTempSubdirectory("eq-routes-");
            var space = new SubViewport { OwnWorld3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, Size = new Vector2I(2, 2) };
            try
            {
                var clock = Stopwatch.StartNew();
                var world = await WorldSession.BuildShellAsync(cache, assets, zone, folder.FullName);
                if (world.Paths == null) { GD.Print($"ROUTES {zone} has no ground"); continue; }
                world.Paths.Immediate = true;
                int before = world.Routes!.Read;
                var game = await EngineWork.Run(() => GameplaySession.Serve(host, world, opts, folder.FullName));
                host.AddChild(space);
                space.AddChild(world.WorldRoot);
                game.SetProcess(false);
                world.WorldRoot.AddChild(game);
                game.Wake();
                for (int i = 0; i < hours * 3600f / step && clock.Elapsed.TotalSeconds < most; i++) game.TickServer(step);
                world.Routes.Save();
                string made = Path.Combine(folder.FullName, zone + ".bin"), kept = Path.Combine(ZoneCacheReader.ZoneDir(cache, zone), RouteBook.FileName);
                if (File.Exists(made)) File.Copy(made, kept, true);
                GD.Print($"ROUTES {zone}: {before} known before, {(File.Exists(kept) ? new RouteBook(world.PrintForTest, kept).Read : 0)} now, {clock.Elapsed.TotalSeconds:0} s");
            }
            catch (Exception e) { GD.Print($"ROUTES {zone} FAIL {e}"); failed++; }
            finally
            {
                space.QueueFree();
                folder.Delete(true);
            }
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        GD.Print($"ROUTES finished, {failed} failed");
        return failed == 0;
    }
}
