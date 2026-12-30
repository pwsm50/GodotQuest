using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Nothing that can be seen is left out. CAMP_CHECK_FEEL_ONLY=walls with --zone, CAMP_CHECK_ONLINE_ONLY=walls on a server. Each
/// view is drawn once more on the processor, point by point, and whatever shows there must not be left out. With a display the
/// real pictures with and without it are compared too.
/// </summary>
internal static partial class WallChecks
{
    internal static async Task World(GameplaySession game, WorldSession world, Action<bool, string> check, Func<string, Task> capture)
    {
        async Task Frames(int n) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        bool draws = DisplayServer.GetName() != "headless";
        var (actors, player, rig, culling) = (game.Actors, world.Player!, world.CameraRig, world.Zone!.Culling);
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        game.SelectTarget(null);
        // Without a display the window would be a tiny square.
        if (!draws) game.GetTree().Root.Size = new Vector2I(1720, 720);
        ulong begun = Time.GetTicksMsec();
        while (!culling.Ready && Time.GetTicksMsec() - begun < 60000) await Frames(1);
        check(culling.Ready, $"the parts of the zone are ready after {(Time.GetTicksMsec() - begun) / 1000.0:0.0} s");

        SpawnedNpc[] Living() => game.Content.Npcs.Where(n => n is { IsAlive: true, Unseen: false } && actors.BodyOf(n.Id) != null).ToArray();
        var surfaces = WallGain.SurfacesOf(world);
        var middles = surfaces.Select(s => Enumerable.Range(0, s.Corners.Length / 3).Select(i => (s.Points[s.Corners[i * 3]] + s.Points[s.Corners[i * 3 + 1]] + s.Points[s.Corners[i * 3 + 2]]) / 3f).ToArray()).ToArray();
        int whole = surfaces.Sum(s => s.Corners.Length / 3);
        var spots = WallGain.Named(world);
        int most = int.TryParse(OS.GetEnvironment("CAMP_CHECK_WALLS_SPOTS"), out int wanted) ? wanted : draws ? 3 : 14;
        bool named = spots.Count > 0;
        if (!named) foreach (var npc in Living().OrderBy(n => (n.Id + "x").Sum(c => c * 7919) % 1009))
        {
            var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            if (spots.All(s => s.DistanceTo(at) > 40)) spots.Add(at);
            if (spots.Count >= most) break;
        }

        // And anywhere on the ground, because in the cloud creatures may stand in the wrong places.
        var random = new Random(5);
        var tops = world.Zone.Ground.SelectMany(g => g.Chunk(3)).Where(t => (t[1] - t[0]).Cross(t[2] - t[0]).Length() > 8f).ToArray();
        for (int i = 0; i < 2000 && !named && spots.Count < most * 2 && tops.Length > 0; i++)
        {
            var t = tops[random.Next(tops.Length)];
            var at = (t[0] + t[1] + t[2]) / 3f;
            if (spots.All(s => s.DistanceTo(at) > 25)) spots.Add(at);
        }

        int seams = 0, views = 0, wrongParts = 0, wrongBodies = 0, hiddenBodies = 0, ahead = 0;
        long drawn = 0, seen = 0, usual = 0;
        var (times, looked) = (new List<double>(), new List<int>());
        double worst = 0, drawing = 0;
        var needless = new Dictionary<string, (int Count, long Triangles)>();
        string wrong = "";
        void Judge(bool settled)
        {
            var camera = rig.Camera;
            var (depth, kept) = WallGain.Draw(camera, surfaces);
            var planes = camera.GetFrustum().ToArray();
            if (views++ == 0) GD.Print($"WALLS picture {game.GetViewport().GetVisibleRect().Size}, looked at with {culling.SizeForTest}, oracle {WallGain.Wide}x{WallGain.High}");
            for (int s = 0; s < surfaces.Count; s++)
            {
                if (!surfaces[s].Block.Mesh.GetAabb().Grow(3).Intersects(new Aabb(camera.GlobalPosition, Vector3.Zero).Grow(camera.Far))) continue;
                // What Godot does not draw at that distance cannot be left out.
                if (!CullWatch.InRange(surfaces[s].Block, surfaces[s].Block.Mesh.GetAabb(), camera.GlobalPosition)) continue;
                for (int t = 0; t < kept[s].Length; t++)
                {
                    bool left = settled || kept[s][t] ? culling.LeavesOut(surfaces[s].Block, middles[s][t]) : false;
                    if (kept[s][t])
                    {
                        if (settled) seen++;
                        if (left && WallGain.LastWhose.Count(w => w == (s, t)) == 1 && WallGain.LastWhose.AsSpan().IndexOf((s, t)) is var point && WallGain.Open(camera, surfaces, point, depth[point]) is var open)
                        {
                            GD.Print($"WALLS one point at {point % WallGain.Wide},{point / WallGain.Wide} shows {middles[s][t]} from {camera.GlobalPosition}, open in {open} of 961 places");
                            // Less than a thousandth of a point is where walls meet, not a gap.
                            if (open == 0) { seams++; continue; }
                        }
                        if (left) { wrongParts++; if (wrong.Length < 300) wrong += $" {middles[s][t]} from {camera.GlobalPosition} settled {settled} points {WallGain.LastWhose.Count(w => w == (s, t))} at {WallGain.LastWhose.AsSpan().IndexOf((s, t)) % WallGain.Wide},{WallGain.LastWhose.AsSpan().IndexOf((s, t)) / WallGain.Wide} size {culling.SizeForTest}"; }
                    }
                }
            }
            if (settled)
            {
                foreach (var (block, box, triangles, kind, why) in culling.DrawnForTest(planes))
                {
                    bool shows = false;
                    for (int s = 0; s < surfaces.Count && !shows; s++)
                        if (surfaces[s].Block == block) for (int t = 0; t < kept[s].Length && !shows; t++) shows = kept[s][t] && box.HasPoint(middles[s][t]);
                    string sort = shows ? "shows" : why.StartsWith("beside") || why.StartsWith("around") ? why : kind.StartsWith("whole") ? "whole block" : why.StartsWith("0 tiles") ? "too deep" : "holes";
                    var (count, sum) = needless.GetValueOrDefault(sort);
                    needless[sort] = (count + 1, sum + triangles);
                    if (OS.GetEnvironment("CAMP_CHECK_WALLS_SAY") == "1") GD.Print($"WALLS drawn {(shows ? "shows" : "NEEDLESS")} {kind}, {triangles} triangles, {box.GetCenter().DistanceTo(camera.GlobalPosition):0} m, size {box.Size}: {why}");
                }
            }
            if (settled) { var (now, without) = culling.TrianglesForTest(planes); (drawn, usual) = (drawn + now, usual + without); }
            foreach (var npc in Living())
            {
                var (at, radius) = actors.RoomOf(npc.Id);
                if (planes.Any(p => p.DistanceTo(at) > 0)) continue;
                if (settled) ahead++;
                if (!actors.IsWalled(npc.Id)) continue;
                if (settled) hiddenBodies++;
                var gaps = new List<(int Point, float Depth)>();
                if (!WallGain.Behind(camera, depth, at, actors.GetActorHeight(npc.Id) * .7f, gaps))
                {
                    int[] open = gaps.Take(12).Select(g => WallGain.Open(camera, surfaces, g.Point, g.Depth)).ToArray();
                    GD.Print($"WALLS {npc.Name}, {at.DistanceTo(camera.GlobalPosition):0} m away, {gaps.Count} points beside walls, open in {string.Join(" ", open)} of 961 places, {culling.WhyForTest(actors.WholeOf(npc.Id))}");
                    if (gaps.Count <= 12 && open.All(o => o == 0)) { seams++; continue; } wrongBodies++; if (wrong.Length < 600) wrong += $" {npc.Name} {at} from {camera.GlobalPosition}"; }
            }
        }

        double apart = 0;
        string pictures = "";
        foreach (var spot in spots)
        {
            float floor = world.ClosestFloor(spot.X + 1, spot.Z, spot.Y, 1e5f, spot.Y);
            player.TeleportTo(new Vector3(spot.X + 1, floor + .05f, spot.Z));
            await Frames(10);
            for (int turn = 0; turn < 4; turn++)
            {
                // Right after a jump, then while turning, then at rest.
                await Late(game);
                Judge(false);
                for (int i = 0; i < 3; i++) { rig.AddYaw(Mathf.Tau / 12); await Frames(1); }
                await Late(game);
                Judge(false);
                begun = Time.GetTicksMsec();
                while (Time.GetTicksMsec() - begun < 450) { await Frames(1); }
                await Late(game);
                Judge(true);
                if (OS.GetEnvironment("CAMP_CHECK_WALLS_SAY") == "1") GD.Print($"WALLS at {rig.Camera.GlobalPosition} {culling.Cost} {culling.Counts} {culling.CoverForTest:0.00} covered");
                var first = rig.Camera.GlobalTransform;
                // What it costs, with the camera in motion.
                for (int i = 0; i < 6; i++)
                {
                    rig.AddYaw(i % 2 == 0 ? .01f : -.01f);
                    await Late(game);
                    times.Add(culling.Cost.Milliseconds);
                    drawing += culling.DrawingForTest;
                    looked.Add(culling.Cost.Triangles);
                    worst = Math.Max(worst, culling.Cost.Milliseconds);
                }
                if (!draws) continue;
                game.GetTree().Paused = true;
                WallCulling.On = true;
                await Frames(3);
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                var with = game.GetViewport().GetTexture().GetImage();
                await capture($"walls-{views}-with");
                WallCulling.On = false;
                culling.ProcessMode = Node.ProcessModeEnum.Always;
                await Frames(3);
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                var without = game.GetViewport().GetTexture().GetImage();
                await capture($"walls-{views}-without");
                await Frames(3);
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                var again = game.GetViewport().GetTexture().GetImage();
                WallCulling.On = true;
                culling.ProcessMode = Node.ProcessModeEnum.Inherit;
                game.GetTree().Paused = false;
                var (a, b) = (with.GetData(), without.GetData());
                int off = 0, usualOff = 0;
                byte[] third = again.GetData();
                for (int i = 0; i < a.Length; i++) { if (Math.Abs(a[i] - b[i]) > 24) off++; if (Math.Abs(third[i] - b[i]) > 24) usualOff++; }
                // Fires and water move on by themselves, so two pictures without it are the measure.
                apart = Math.Max(apart, (off - usualOff) / (double)a.Length);
                pictures += $" {off * 100.0 / a.Length:0.00}% ({usualOff * 100.0 / a.Length:0.00}%)";
            }
        }
        check(wrongParts == 0 && wrongBodies == 0, $"in {views} views nothing was left out that shows ({wrongParts} triangles, {wrongBodies} creatures, {seams} points where walls meet){wrong}");
        check(drawn < usual, $"at rest {drawn * 100.0 / whole / (views / 3):0}% of the zone's triangles are drawn, {usual * 100.0 / whole / (views / 3):0}% without this, {seen * 100.0 / whole / (views / 3):0.0}% show");
        GD.Print($"WALLS {world.ZoneCode} {ahead} creatures ahead, {hiddenBodies} of them behind walls and left out; costs {times.Order().ElementAt(times.Count / 2):0.00} ms in the middle, {times.Order().ElementAt(times.Count * 95 / 100):0.00} at 95%, {worst:0.00} at worst, {drawing / times.Sum() * 100:0}% of it for the walls; {looked.Average():0} triangles looked at");
        GD.Print($"WALLS pieces drawn per view: {string.Join(", ", needless.OrderByDescending(n => n.Value.Triangles).Select(n => $"{n.Key} {n.Value.Count * 3.0 / views:0.0} ({n.Value.Triangles * 300.0 / whole / views:0.0}%)"))}");
        if (draws) check(apart < .002, $"pictures with and without differ in (and two without){pictures}");

        // Whoever becomes the target is there at once, and as before afterwards.
        SpawnedNpc? behind = null;
        for (int turn = 0; turn < 24 && behind == null; turn++)
        {
            rig.AddYaw(Mathf.Tau / 24);
            begun = Time.GetTicksMsec();
            while (Time.GetTicksMsec() - begun < 400) await Frames(1);
            behind = Living().FirstOrDefault(n => actors.IsWalled(n.Id));
        }
        if (behind != null)
        {
            uint[] Layers() => NearMobTemplate.FindAll<GeometryInstance3D>(actors.BodyOf(behind.Id)!).Select(p => p.Layers).ToArray();
            check(Layers().All(l => l == WallCulling.HiddenLayer) && rig.Camera.CullMask == (0xFFFFFu & ~WallCulling.HiddenLayer), $"{behind.Name} behind a wall is on the layer that the camera leaves out");
            game.SelectTarget(behind);
            await Late(game);
            check(!actors.IsWalled(behind.Id) && Layers().All(l => (l & WallCulling.HiddenLayer) == 0), "as a target it is drawn at once");
            await Frames(30);
            game.SelectTarget(null);
            await Frames(2);
            WallCulling.On = false;
            await Frames(2);
            check(Layers().All(l => (l & WallCulling.HiddenLayer) == 0 && l != 0), "and all of it comes back");
            WallCulling.On = true;
        }
        else GD.Print("WALLS nobody was behind a wall for the target check");
        WallCulling.Pause();
        check(culling.Counts is { Split: 0 } && culling.TrianglesForTest(rig.Camera.GetFrustum().ToArray()) is var (now2, all2) && now2 == all2, "while a wormhole is open the zone is whole");
        WallCulling.Resume();
        player.InputEnabled = true;
    }

    /// <summary>The moment after everything has run and before the frame is drawn.</summary>
    private static async Task Late(GameplaySession game)
    {
        var last = new Last();
        game.AddChild(last);
        await last.Now.Task;
    }

    private sealed partial class Last : Node
    {
        internal readonly TaskCompletionSource Now = new();
        public Last() => ProcessPriority = 9600;
        public override void _Process(double delta) { SetProcess(false); QueueFree(); Now.TrySetResult(); }
    }
}
