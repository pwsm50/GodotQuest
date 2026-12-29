using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Whether creatures walk around things instead of through them. CAMP_CHECK_PATHS=1 tries the finder on a few made-up rooms.
/// CAMP_CHECK_PATHS=zone,zone runs converted zones the way a server does: patrols, and chases from place to place, and counts
/// every step through something solid. zone:ladders sends creatures up a made-up ladder and the zone's own.
/// CAMP_CHECK_NO_PATHS=1 does the same without the finder, to compare.
/// </summary>
internal static class PathChecks
{
    internal static async Task<bool> RunAll(Node host, CmdLineOptions opts, string cache, string assets, string zones)
    {
        if (zones == "1") return Rooms();
        int bad = 0;
        foreach (string asked in zones.Split(','))
        {
            string zone = asked.Split(':')[0];
            var folder = Directory.CreateTempSubdirectory("eq-paths-");
            var space = new SubViewport { OwnWorld3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, Size = new Vector2I(2, 2) };
            try
            {
                if (!WorldSession.CanServe(cache, zone)) { GD.Print($"PATH {zone} ISSUE is not converted"); bad++; continue; }
                var world = await WorldSession.BuildShellAsync(cache, assets, zone);
                if (world.Paths == null) { GD.Print($"PATH {zone} ISSUE has no ground"); bad++; continue; }
                world.Paths.Immediate = true;
                var game = await EngineWork.Run(() => GameplaySession.Serve(host, world, opts, folder.FullName));
                host.AddChild(space);
                space.AddChild(world.WorldRoot);
                game.SetProcess(false);
                world.WorldRoot.AddChild(game);
                game.Wake();
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                if (asked.EndsWith(":ladders")) bad += Climbing(game, world); else Zone(game, world);
            }
            catch (Exception e) { GD.Print($"PATH {zone} ISSUE {e}"); bad++; }
            finally
            {
                space.QueueFree();
                folder.Delete(true);
            }
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        GD.Print($"PATH finished, {bad} zones with issues");
        return bad == 0;
    }

    private static Vector3 At(SpawnedNpc n) => new(n.WorldX, n.WorldY, n.WorldZ);

    /// <summary>A platform in the air with a ladder, then the ladders of the zone.</summary>
    private static int Climbing(GameplaySession game, WorldSession world)
    {
        int failed = 0;
        void Check(bool ok, string what) { GD.Print($"PATH {world.ZoneCode} {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) failed++; }
        var hunters = game.Content.Npcs.Where(n => n.IsAlive && !n.Def.IsAquatic && !game.IsWet(At(n)) && game.MobOf(n) is null or { Owner: null, Raid: null }).OrderBy(n => n.Def.Kind != NpcKind.Mob).ToList();
        // A place with level ground around it.
        float Uneven(Vector3 at) => Enumerable.Range(0, 24).Max(i => MathF.Abs(world.ClosestFloor(at.X + MathF.Sin(i) * (i % 8 + 1), at.Z + MathF.Cos(i) * (i % 8 + 1), at.Y, 6f, at.Y + 6f) - at.Y));
        var climber = hunters.Where(n => Climbers.Has(n.Def)).MinBy(n => Uneven(At(n)));
        if (climber == null) { Check(false, "nobody here climbs"); return 1; }
        var other = hunters.FirstOrDefault(n => !Climbers.Has(n.Def));
        Vector3 ground = At(climber), corner = ground + new Vector3(3, 9, -4);
        Vector3 b = corner + new Vector3(8, 0, 0), c = corner + new Vector3(8, 0, 8), d = corner + new Vector3(0, 0, 8);
        var own = world.Paths!.Ladders;
        var made = new ZonePaths.Climb(ground + new Vector3(2.5f, .3f, 0), ground + new Vector3(2.5f, 9, 0), ground + new Vector3(3.6f, 9, 0), Vector3.Right);
        world.AddFloorForTest([corner, d, c, corner, c, b]);
        world.Paths!.Immediate = true;
        world.Paths.Ladders = [made, .. own];
        Climb(made, "a made-up ladder", ground, ground + new Vector3(8, 9, 1));
        foreach (var ladder in own.Where(l => !l.Ramp))
            if (world.Paths.Chase(ladder.Foot, ladder.Off, false, true) is { Arrives: true }) Climb(ladder, $"the ladder at {ladder.Foot.X:0},{ladder.Foot.Y:0},{ladder.Foot.Z:0}", ladder.Foot, ladder.Off);
            else GD.Print($"PATH {world.ZoneCode} no way leads up the ladder at {ladder.Foot.X:0},{ladder.Foot.Y:0},{ladder.Foot.Z:0}");
        // Flat ladders are ground to them as well.
        foreach (var ramp in Ladder.In(world.ZoneCode).Where(l => l is { IsRamp: true, Off: not null }))
        {
            var up = Follow(climber, ramp.Foot, ramp.Off!.Value);
            var down = Follow(climber, ramp.Off!.Value, ramp.Foot);
            Check(up is { There: true, Posed: false, Seconds: < 5f } && down is { There: true, Posed: false, Seconds: < 5f }, $"{climber.Name} runs up the flat ladder at {ramp.Foot.X:0},{ramp.Foot.Y:0},{ramp.Foot.Z:0} in {up.Seconds:0.0} s ({up.There}) and down in {down.Seconds:0.0} s ({down.There})");
        }
        return failed;

        void Climb(ZonePaths.Climb ladder, string what, Vector3 low, Vector3 high)
        {
            var up = Follow(climber, low, high);
            Check(up.There && up.Climbed && up.Posed, $"{climber.Name} climbs {what}, {ladder.Top.Y - ladder.Foot.Y:0.0} m, in {up.Seconds:0} s ({(up.There ? "there" : "not there")}, {(up.Climbed ? "climbed" : "did not climb")}, {(up.Posed ? "with" : "without")} the pose)");
            var down = Follow(climber, high, low);
            Vector3 end = At(climber);
            // The foot of a ladder may hang over water or over lower ground.
            bool under = new Vector2(end.X - low.X, end.Z - low.Z).Length() < 3.1f && end.Y < low.Y + 1f;
            Check((down.There || under) && climber.Pose == null, $"{climber.Name} comes down {what} {(down.Climbed ? "by the ladder" : "without it")} in {down.Seconds:0} s ({end.DistanceTo(low):0.0} m from the foot, {end.Y - low.Y:0.0} m higher, pose {climber.Pose})");
            game.StopForTest(climber, low);
            for (float t = 0; t < 60 && !(game.IsClimbing(climber.Id) && At(climber).Y > ladder.Foot.Y + 1f); t += .05f) game.ChaseForTest(climber, high, .05f);
            bool half = game.IsClimbing(climber.Id);
            game.StopForTest(climber, null);
            Vector3 body = At(climber);
            Check(half && (game.IsWet(body) || MathF.Abs(world.ClosestFloor(body.X, body.Z, body.Y, 1f, float.NaN) - body.Y) < .5f), $"when it dies on {what} its body lies on the ground");
            if (other == null || ladder != made) return;
            Vector3 home = At(other);
            var stays = Follow(other, low, high, 15f);
            Check(!stays.Climbed, $"{other.Name} does not climb {what}");
            game.StopForTest(other, home);
        }

        (bool There, bool Climbed, bool Posed, float Seconds) Follow(SpawnedNpc npc, Vector3 from, Vector3 to, float most = 60f)
        {
            game.StopForTest(npc, from);
            bool climbed = false, posed = false;
            float time = 0f;
            for (; time < most && (At(npc).DistanceTo(to) > 3f || game.IsClimbing(npc.Id)); time += .05f)
            {
                game.ChaseForTest(npc, to, .05f);
                game.ShowClimbers();
                climbed |= game.IsClimbing(npc.Id);
                posed |= npc.Pose == AvatarAnimState.Climb;
            }
            // It may still be falling.
            for (float t = 0f; t < 2f; t += .05f) game.ChaseForTest(npc, to, .05f);
            game.ShowClimbers();
            return (At(npc).DistanceTo(to) <= 3.1f, climbed, posed, time);
        }
    }

    private static void Zone(GameplaySession game, WorldSession world)
    {
        var content = game.Content;
        var paths = world.Paths!;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        string Loc(Vector3 p) => world.Regions?.ToServer(p) is { } s ? $"{s.X:0},{s.Y:0},{s.Z:0}" : $"{p.X:0},{p.Y:0},{p.Z:0} m";

        // ----- Patrols: ten minutes with somebody near everyone.
        var walkers = content.Npcs.Where(n => n.IsAlive && n.Def.Creature is not { Flies: true }).ToList();
        content.Viewers = walkers.Select(n => n.WorldPosition).DistinctBy(p => ((int)(p.X / 100), (int)(p.Z / 100))).ToList();
        var last = walkers.ToDictionary(n => n, At);
        var through = new Dictionary<SpawnedNpc, (int Count, Vector3 Where)>();
        int crossings = 0;
        double metres = 0;
        for (int i = 0; i < 2400; i++)
        {
            content.Tick(.25f);
            foreach (var n in walkers)
            {
                Vector3 before = last[n], now = At(n);
                last[n] = now;
                float far = now.DistanceTo(before);
                if (!n.IsAlive || far < .01f || far > 3f) continue;
                metres += far;
                if (!paths.IsThroughWall(before, now)) continue;
                crossings++;
                through[n] = (through.GetValueOrDefault(n).Count + 1, now);
            }
        }
        GD.Print($"PATH {world.ZoneCode} patrols: {crossings} steps through walls in {metres / 1000:0.0} km, by {through.Count} of {walkers.Count} creatures, "
            + $"{paths.Searches} searches, {paths.TotalMs:0} ms, slowest {paths.SlowestMs:0} ms, {clock.Elapsed.TotalSeconds:0} s");
        foreach (var (n, (count, where)) in through.OrderByDescending(t => t.Value.Count).Take(4)) GD.Print($"PATH {world.ZoneCode}   {count}x {n.Name} {n.Def.RoamPathId} at {Loc(where)}");

        // ----- Chases: somebody stands where some other creature belongs, 15 to 70 m away.
        clock.Restart();
        int searches = paths.Searches;
        double took = paths.TotalMs;
        var random = new Random(5);
        var hunters = walkers.Where(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && game.MobOf(n) != null && !ContentRuntime.IsFish(n) && !n.Def.IsRaidBoss).OrderBy(_ => random.Next()).ToList();
        int tried = 0, reached = 0, walls = 0, dirty = 0, ghosts = game.Ghosts;
        var slow = new List<string>();
        foreach (var hunter in hunters)
        {
            if (tried >= 40 || clock.Elapsed.TotalSeconds > 40) break;
            var home = At(hunter);
            var goals = walkers.Where(n => n != hunter && !n.Swimming && At(n).DistanceTo(home) is > 15f and < 70f).ToList();
            if (goals.Count == 0 || !float.IsFinite(world.ClosestFloor(home.X, home.Z, home.Y, 1f, float.NaN))) continue;
            Vector3 goal = At(goals[random.Next(goals.Count)]);
            if (!float.IsFinite(world.ClosestFloor(goal.X, goal.Z, goal.Y, 1f, float.NaN))) continue;
            tried++;
            Vector3 before = At(hunter);
            int hit = 0;
            float best = before.DistanceTo(goal), time = 0f;
            bool there = false;
            var plan = paths.Chase(home, goal, false);
            float length = plan.Steps.Zip(plan.Steps.Skip(1)).Sum(p => p.First.DistanceTo(p.Second)), patience = MathF.Max(40f, length / 4f + 15f);
            for (; time < patience && !there; time += .05f)
            {
                game.ChaseForTest(hunter, goal, .05f);
                Vector3 now = At(hunter);
                if (now.DistanceTo(before) < 3f && paths.IsThroughWall(before, now)) hit++;
                before = now;
                best = MathF.Min(best, now.DistanceTo(goal));
                there = now.DistanceTo(goal) < 3.5f;
            }
            if (there) reached++;
            walls += hit;
            if (hit > 0) dirty++;
            if (!there || hit > 0) slow.Add($"{hunter.Name} from {Loc(home)} to {Loc(goal)}: {hit} walls, {(there ? $"there after {time:0} s" : $"no closer than {best:0} m, {(plan.Arrives ? $"a way of {length:0} m" : plan.Why)}")}");
            game.StopForTest(hunter, home);
        }
        GD.Print($"PATH {world.ZoneCode} chases: {reached} of {tried} arrived, {dirty} went through a wall, {walls} steps, {game.Ghosts - ghosts} times as a last resort, "
            + $"{paths.Searches - searches} searches, {(paths.TotalMs - took) / Math.Max(1, paths.Searches - searches):0.0} ms each, slowest {paths.SlowestMs:0} ms, {paths.Known} spots known, {clock.Elapsed.TotalSeconds:0} s");
        foreach (string line in slow.Take(6)) GD.Print($"PATH {world.ZoneCode}   {line}");
    }

    // ------------------------------------------------------------------------------------------------ made-up rooms

    private static bool Rooms()
    {
        var faces = new List<Vector3>();
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => faces.AddRange([a, b, c, a, c, d]);
        void Ground(float x0, float z0, float x1, float z1, float y) => Quad(new(x0, y, z0), new(x0, y, z1), new(x1, y, z1), new(x1, y, z0));
        void Wall(float x0, float z0, float x1, float z1, float y, float high) => Quad(new(x0, y, z0), new(x1, y, z1), new(x1, y + high, z1), new(x0, y + high, z0));

        // A: a wall with a doorway 1.2 m wide.
        Ground(0, 0, 40, 40, 0);
        Wall(20, 0, 20, 30, 0, 4);
        Wall(20, 31.2f, 20, 40, 0, 4);
        // B: a dead end shaped like a U, which nobody leaves by walking straight on.
        Ground(100, 0, 140, 40, 0);
        Wall(125, 10, 125, 30, 0, 4);
        Wall(105, 10, 125, 10, 0, 4);
        Wall(105, 30, 125, 30, 0, 4);
        // C: an upper floor with stairs, and a rail along its edge.
        Ground(200, 0, 240, 40, 0);
        Ground(220, 0, 240, 30, 5);
        for (int i = 0; i < 20; i++)
        {
            Ground(220 + i, 36, 221 + i, 40, i * .25f + .25f);
            Wall(220 + i, 36, 220 + i, 40, i * .25f, .25f);
        }
        Ground(236, 30, 240, 40, 5);
        Wall(220, 0, 220, 30, 5, 1);
        // D: a closed room.
        Ground(300, 0, 340, 40, 0);
        Wall(320, 10, 330, 10, 0, 4);
        Wall(320, 20, 330, 20, 0, 4);
        Wall(320, 10, 320, 20, 0, 4);
        Wall(330, 10, 330, 20, 0, 4);

        // E: a floor that only a ladder leads to. The foot of the ladder hangs above the ground.
        Ground(400, 0, 440, 40, 0);
        Ground(420, 0, 440, 40, 8);
        Wall(420, 0, 420, 40, 0, 8);
        var ladder = new ZonePaths.Climb(new(419.5f, .8f, 20), new(419.5f, 8, 20), new(420.6f, 8, 20), Vector3.Right);

        var all = faces.ToArray();
        var blocks = new Dictionary<(int, int), List<int>>();
        for (int i = 0; i < all.Length; i += 3)
        {
            Vector3 low = all[i].Min(all[i + 1]).Min(all[i + 2]), high = all[i].Max(all[i + 1]).Max(all[i + 2]);
            for (int x = Mathf.FloorToInt((low.X - .02f) / 12f); x <= Mathf.FloorToInt((high.X + .02f) / 12f); x++)
                for (int z = Mathf.FloorToInt((low.Z - .02f) / 12f); z <= Mathf.FloorToInt((high.Z + .02f) / 12f); z++)
                {
                    if (!blocks.TryGetValue((x, z), out var list)) blocks[(x, z)] = list = new();
                    list.Add(i);
                }
        }
        var paths = new ZonePaths(all, blocks, () => null) { Immediate = true, Ladders = [ladder] };
        int failed = 0;
        void Check(string what, bool ok, string more = "") { GD.Print($"PATH {(ok ? "ok  " : "FAIL")} {what} {more}"); if (!ok) failed++; }
        (float Length, int Walls, int Drops) Measure(ZonePaths.Way way)
        {
            float length = 0;
            int walls = 0, drops = 0;
            for (int i = 1; i < way.Steps.Length; i++)
            {
                Vector3 a = way.Steps[i - 1], b = way.Steps[i];
                length += a.DistanceTo(b);
                if (a.Y - b.Y > 1.2f) drops++;
                else if (paths.IsThroughWall(a, b)) walls++;
            }
            return (length, walls, drops);
        }
        void Try(string what, Vector3 from, Vector3 to, bool arrives, float most, int drops = 0)
        {
            var way = paths.Chase(from, to, false);
            var (length, walls, fell) = Measure(way);
            Check(what, way.Arrives == arrives && walls == 0 && length <= most && fell == drops, $"({(way.Arrives ? "arrives" : "does not arrive")}, {length:0} m, {walls} walls, {fell} drops)");
        }
        Try("open ground is straight", new(2, 0, 2), new(15, 0, 20), true, 23);
        Try("through a doorway", new(10, 0, 5), new(30, 0, 5), true, 62);
        Try("out of a dead end", new(120, 0, 20), new(135, 0, 20), true, 65);
        Try("up the stairs", new(210, 0, 10), new(230, 5, 10), true, 90);
        Try("down again, by the stairs or over the edge", new(238, 5, 10), new(210, 0, 38), true, 90, paths.Chase(new(238, 5, 10), new(210, 0, 38), false).Steps.Zip(paths.Chase(new(238, 5, 10), new(210, 0, 38), false).Steps.Skip(1)).Count(p => p.First.Y - p.Second.Y > 1.2f));
        Try("a closed room has no way in", new(305, 0, 5), new(325, 0, 15), false, 60);
        Try("no way up for those who cannot climb", new(410, 0, 5), new(430, 8, 30), false, 60);
        var climb = paths.Chase(new(410, 0, 5), new(430, 8, 30), false, true);
        Check("up a ladder", climb.Arrives && climb.Climbs is { Count: 1 } up && up.First() is { Value.Up: true, Key: > 0 and var step } && climb.Steps[step].Y > 7.9f && climb.Steps[step - 1].Y < .1f && climb.Steps[^1].DistanceTo(new(430, 8, 30)) < .5f, $"({climb.Steps.Length} steps)");
        var drop = paths.Chase(new(430, 8, 30), new(415, 0, 5), false, true);
        Check("and down again, by the ladder or over the edge", drop.Arrives && drop.Steps[^1].Y < .1f);
        Check("to somebody who hangs near the top of it", paths.Chase(new(410, 0, 5), new(419.5f, 6.5f, 20), false, true) is { Arrives: true, Climbs.Count: 1 });
        Check("and to somebody near its foot", paths.Chase(new(410, 0, 5), new(419.5f, 2f, 20), false, true) is { Arrives: true, Climbs: null });
        var patrol = paths.Patrol(new(10, 0, 5), new(30, 0, 5), false);
        Check("a patrol goes through the doorway", patrol.Corners.Length > 0 && patrol.Corners.Any(c => c.Z is > 30 and < 31.2f && MathF.Abs(c.X - 20) < 2), $"({patrol.Corners.Length} corners)");
        Check("a patrol in the open goes straight", paths.Patrol(new(2, 0, 2), new(15, 0, 20), false) is { IsStraight: true, Corners.Length: 0 });
        paths.Immediate = false;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var many = Enumerable.Range(0, 200).Select(i => paths.Chase(new(10, 0, 2 + i % 30), new(30, 0, 5), false)).ToList();
        while (many.Any(w => !w.IsKnown) && clock.Elapsed.TotalSeconds < 20) Thread.Sleep(1);
        Check("200 at once in the background", many.All(w => w is { IsKnown: true, Arrives: true }), $"({clock.Elapsed.TotalMilliseconds:0} ms)");
        var mixed = Enumerable.Range(0, 300).Select(i => i % 3 == 0 ? paths.Chase(new(10, 0, 2 + i % 30), new(30, 0, 5), false) : paths.Patrol(new(10, 0, 2 + i % 30), new(30, 0, 5), false)).ToList();
        clock.Restart();
        while (mixed.Any(w => !w.IsKnown) && clock.Elapsed.TotalSeconds < 20) Thread.Sleep(1);
        Check("patrols give way to chases and are finished later", mixed.All(w => w is { IsKnown: true, Arrives: true }) && mixed.Where((_, i) => i % 3 != 0).All(w => w.Corners.Length > 0), $"({clock.Elapsed.TotalMilliseconds:0} ms)");
        GD.Print($"PATH rooms: {failed} failures");
        return failed == 0;
    }
}
