using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// What leaving out things behind walls gains and costs: CAMP_CHECK_FEEL_ONLY=wallgain with --zone, a display, --disable-vsync
/// and CAMP_CHECK_OFFSCREEN=full. The same views with and without it, with the camera at rest and in motion.
/// The check of what is left out draws its views with <see cref="Draw"/>.
/// </summary>
internal static class WallGain
{
    internal const int Wide = 960, High = 402;
    private static readonly string[] Ways = ["without", "with, camera at rest", "with, camera in motion", "the same, only searching", "without, camera at rest", "in motion, half the pieces", "in motion, nothing remembered"];

    internal sealed record Surface(MeshInstance3D Block, int Index, Vector3[] Points, int[] Corners, bool Opaque, bool Both);

    internal static async Task Measure(GameplaySession game, WorldSession world, Action<bool, string> check)
    {
        async Task Frames(int n) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        var (actors, player, camera, root) = (game.Actors, world.Player!, world.CameraRig.Camera, game.GetTree().Root);
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        game.SelectTarget(null);
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        Engine.MaxFps = 0;
        if (DisplayServer.GetName() == "headless") root.Size = new Vector2I(3440, 1440);
        var rid = root.GetViewportRid();
        // Each question waits for the thread that draws, so frame times count only with CAMP_CHECK_QUIET=1.
        if (double.TryParse(OS.GetEnvironment("CAMP_CHECK_WALLS_LIMIT"), System.Globalization.CultureInfo.InvariantCulture, out double limit)) WallCulling.LimitForTest = limit;
        bool quiet = OS.GetEnvironment("CAMP_CHECK_QUIET") == "1";
        RenderingServer.ViewportSetMeasureRenderTime(rid, !quiet);

        SpawnedNpc[] Living() => game.Content.Npcs.Where(n => n is { IsAlive: true, Unseen: false } && actors.BodyOf(n.Id) != null).ToArray();
        var spots = Named(world);
        // Where people hunt: beside creatures all over the zone, looking four ways.
        int most = int.TryParse(OS.GetEnvironment("CAMP_CHECK_WALLGAIN_SPOTS"), out int wanted) ? wanted : 3;
        if (spots.Count == 0) foreach (var npc in Living().OrderBy(n => (n.Id + "x").Sum(c => c * 7919) % 1009).OrderByDescending(n => Living().Count(o => Vector3.Zero.DistanceTo(new(o.WorldX - n.WorldX, o.WorldY - n.WorldY, o.WorldZ - n.WorldZ)) < 60)))
        {
            var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            if (spots.All(s => s.DistanceTo(at) > 70)) spots.Add(at);
            if (spots.Count >= most) break;
        }
        ulong begun = Time.GetTicksMsec();
        while (!world.Zone!.Culling.Ready && Time.GetTicksMsec() - begun < 60000) await Frames(1);
        // Only without it, to compare how the zone is cut: CAMP_CHECK_BLOCK_METERS.
        int ways = OS.GetEnvironment("CAMP_CHECK_BLOCK_METERS") != "" ? 1 : Ways.Length;
        var total = new List<double[]>[ways];
        var (changes, hidings) = (new int[ways], new int[ways]);
        float pieces = WallCulling.MorePieces;
        for (int w = 0; w < ways; w++) total[w] = [];
        foreach (var spot in spots)
        {
            float floor = world.ClosestFloor(spot.X, spot.Z, spot.Y, 1e5f, spot.Y);
            player.TeleportTo(new Vector3(spot.X, floor + .05f, spot.Z));
            await Frames(40);
            for (int turn = 0; turn < 4; turn++)
            {
                world.CameraRig.AddYaw(Mathf.Tau / 4);
                var times = new List<double[]>[ways];
                for (int w = 0; w < ways; w++) times[w] = [];
                for (int round = 0; round < 4; round++)
                    // There and back, so that a card that grows hot slows all of them alike.
                    for (int step = 0; step < ways; step++)
                    {
                        int w = round % 2 == 0 ? step : ways - 1 - step;
                        // Coming to rest takes long.
                        if (w is 1 or 4 && round > 1) continue;
                        if (OS.GetEnvironment("CAMP_CHECK_WALLGAIN_WAYS") is { Length: > 0 } wantedWays && !wantedWays.Contains((char)('0' + w))) { if (round == 0) times[w].Add(new double[9]); if (round == 0) times[w].Add(new double[9]); continue; }
                        WallCulling.On = w is not (0 or 4);
                        WallCulling.OnlySearchForTest = w == 3;
                        WallCulling.MorePieces = w == 5 ? .5f : pieces;
                        WallCulling.Remember = w != 6;
                        begun = Time.GetTicksMsec();
                        while (Time.GetTicksMsec() - begun < (w is 1 or 4 ? 2700ul : 600ul)) { if (w is not (1 or 4)) world.CameraRig.AddYaw(Engine.GetProcessFrames() % 2 == 0 ? .002f : -.002f); await Frames(1); }
                        var (changed, hid) = (world.Zone.Culling.ChangesForTest, world.Zone.Culling.HidingsForTest);
                        for (int i = 0; i < 40; i++)
                        {
                            // As in play, where the camera hardly ever stands still.
                            if (w is not (1 or 4)) world.CameraRig.AddYaw(i % 2 == 0 ? .002f : -.002f);
                            ulong start = Time.GetTicksUsec();
                            await Frames(1);
                            times[w].Add([(Time.GetTicksUsec() - start) * .001, Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000,
                                quiet ? 0 : RenderingServer.ViewportGetMeasuredRenderTimeCpu(rid) + RenderingServer.GetFrameSetupTimeCpu(), quiet ? 0 : RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid),
                                quiet ? 0 : RenderingServer.ViewportGetRenderInfo(rid, RenderingServer.ViewportRenderInfoType.Visible, RenderingServer.ViewportRenderInfo.DrawCallsInFrame),
                                w is 0 or 4 ? 0 : world.Zone.Culling.Cost.Milliseconds, w is 0 or 4 ? 0 : world.Zone.Culling.DrawingForTest,
                                i % 20 == 19 ? world.Zone.Culling.TrianglesForTest(camera.GetFrustum().ToArray()).Now : times[w].Count > 0 ? times[w][^1][7] : 0, i % 20 == 19 ? world.Zone.Culling.CoverForTest : times[w].Count > 0 ? times[w][^1][8] : 0]);
                        }
                        changes[w] += world.Zone.Culling.ChangesForTest - changed;
                        hidings[w] += world.Zone.Culling.HidingsForTest - hid;
                    }
                // On average too, because a change now and then does not show in the middle. Not the frames after counting triangles.
                for (int w = 0; w < ways; w++) total[w].Add([.. Enumerable.Range(0, 8).Select(k => Middle(times[w].Select(t => t[k]))), times[w].Where((_, i) => i % 20 != 0).Average(t => t[0]), Middle(times[w].Select(t => t[8]))]);
                GD.Print($"WALLS {spot} view {turn}: frame " + string.Join(" / ", total.Select(t => $"{t[^1][0]:0.00}")) + $" ms, {string.Join(" / ", total.Select(t => $"{t[^1][4]:0}"))} draw calls");
            }
        }
        WallCulling.On = true;
        WallCulling.Remember = true;
        (WallCulling.OnlySearchForTest, WallCulling.MorePieces) = (false, pieces);
        GD.Print($"WALLS {world.ZoneCode}: {total[0].Count} views, {root.Size}, blocks of {ZoneRenderer.BlockMeters} m, {world.Zone.BlockCount} blocks, {world.Zone.DrawCount} surfaces, {world.Zone.Triangles} triangles");
        for (int w = 0; w < ways; w++)
            GD.Print($"WALLS {Ways[w],-32} frame {total[w].Average(t => t[0]):0.000}, on average {total[w].Average(t => t[8]):0.000}  game {total[w].Average(t => t[1]):0.000}  drawing, processor {total[w].Average(t => t[2]):0.000}  graphics card {total[w].Average(t => t[3]):0.000} ms  {total[w].Average(t => t[4]):0} draw calls  finding out {total[w].Average(t => t[5]):0.000}, at worst {total[w].Max(t => t[5]):0.000}, of it the walls {total[w].Average(t => t[6]):0.000}  {total[w].Average(t => t[7]):0} triangles of the zone, covered {total[w].Average(t => t[9]):0.00}  worst view {total[w].Max(t => t[0]):0.00}");
        GD.Print($"WALLS blocks changed between whole and parts, in 160 frames of a view: {string.Join(" / ", changes.Select(c => $"{c / (double)total[0].Count:0.0}"))}, pieces hidden or shown {string.Join(" / ", hidings.Select(c => $"{c / (double)total[0].Count:0.0}"))}");
        check(total[0].Count > 0, "measured");
    }

    /// <summary>The places of CAMP_CHECK_WALLS_AT="x,y,z;…", and of CAMP_CHECK_WALLS_LOC="north,west;…", as the map and /loc give them, on every floor there.</summary>
    internal static List<Vector3> Named(WorldSession world)
    {
        var spots = new List<Vector3>();
        if (OS.GetEnvironment("CAMP_CHECK_WALLS_AT") is { Length: > 0 } places)
            foreach (var one in places.Split(';')) { var n = one.Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); spots.Add(new(n[0], n[1], n[2])); }
        if (OS.GetEnvironment("CAMP_CHECK_WALLS_LOC") is not { Length: > 0 } text || EqZoneMapper.TryLoad(world.AssetsRoot, world.ZoneCode, world.Meta.UnitScale) is not { } mapper) return spots;
        foreach (var one in text.Split(';'))
        {
            var n = one.Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            var at = mapper.ToWorld(n[1], n[0], 0f);
            for (float y = -600f; y < 600f; y += 3f)
                if (world.ClosestFloor(at.X, at.Z, y, 1e5f, float.NaN) is var floor && !float.IsNaN(floor) && spots.All(s => new Vector3(at.X, floor, at.Z).DistanceTo(s) > 1f)) spots.Add(new Vector3(at.X, floor, at.Z));
        }
        GD.Print($"WALLS places {string.Join(" ", spots)}");
        return spots;
    }

    internal static List<Surface> SurfacesOf(WorldSession world)
    {
        var surfaces = new List<Surface>();
        foreach (var block in world.Zone!.GetChildren().OfType<MeshInstance3D>())
            for (int i = 0; block.Mesh is ArrayMesh mesh && i < mesh.GetSurfaceCount(); i++)
            {
                using var arrays = mesh.SurfaceGetArrays(i);
                var (points, corners, painted) = (arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array(), arrays[(int)Mesh.ArrayType.Index].AsInt32Array(), mesh.SurfaceGetMaterial(i));
                if (SwayingTrees.Is(painted))
                {
                    // Trunks are solid and show only their front. What the wind moves is not always where it is stored.
                    bool trunk = SwayingTrees.PlainForTest(painted) is { Transparency: BaseMaterial3D.TransparencyEnum.Disabled };
                    var give = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, Half>(arrays[(int)Mesh.ArrayType.Custom0].AsByteArray()).ToArray();
                    foreach (var still in corners.Chunk(3).ToLookup(t => trunk && t.All(c => give[c * 2] == Half.Zero && give[c * 2 + 1] == Half.Zero)))
                        surfaces.Add(new(block, i, points, still.SelectMany(t => t).ToArray(), still.Key, false));
                    continue;
                }
                var look = painted as BaseMaterial3D;
                bool ice = CrystalIce.Is(painted);
                surfaces.Add(new(block, i, points, corners, ice || look is { Transparency: BaseMaterial3D.TransparencyEnum.Disabled }, look?.CullMode == BaseMaterial3D.CullModeEnum.Disabled));
            }
        return surfaces;
    }

    private static double Middle(IEnumerable<double> all) => all.Order().ElementAt(all.Count() / 2);

    internal static (int Surface, int Triangle)[] LastWhose = [];

    /// <summary>One over the distance of the nearest opaque wall at each point of a view, and which triangles show in it.</summary>
    internal static (float[] Depth, bool[][] Kept) Draw(Camera3D camera, List<Surface> surfaces)
    {
        var depth = new float[Wide * High];
        var whose = new (int Surface, int Triangle)[Wide * High];
        Array.Fill(whose, (-1, -1));
        var look = camera.GetCameraTransform().AffineInverse();
        var eye = camera.GetCameraTransform().Origin;
        float zoom = High / 2f / MathF.Tan(Mathf.DegToRad(camera.Fov) / 2);
        Span<Vector3> clipped = stackalloc Vector3[4];
        for (int s = 0; s < surfaces.Count; s++)
        {
            var (_, _, points, corners, opaque, both) = surfaces[s];
            if (!opaque) continue;
            for (int i = 0; i + 2 < corners.Length; i += 3)
            {
                Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]];
                if (!both && (a - c).Cross(a - b).Dot(eye - a) <= 0) continue;
                // Whatever is closer than the lens is cut off.
                int n = 0;
                Vector3 p = look * a, q = look * b, r = look * c;
                foreach (var (from, to) in new[] { (p, q), (q, r), (r, p) })
                {
                    bool here = from.Z < -.05f, there = to.Z < -.05f;
                    if (here) clipped[n++] = from;
                    if (here != there) clipped[n++] = from.Lerp(to, (-.05f - from.Z) / (to.Z - from.Z));
                }
                for (int k = 2; k < n; k++) Fill(clipped[0], clipped[k - 1], clipped[k], s, i / 3);
            }
        }
        var kept = surfaces.Select(s => new bool[s.Corners.Length / 3]).ToArray();
        foreach (var (s, t) in whose) if (s >= 0) kept[s][t] = true;
        LastWhose = whose;
        return (depth, kept);

        void Fill(Vector3 a, Vector3 b, Vector3 c, int surface, int triangle)
        {
            Vector3 On(Vector3 v) => new(Wide / 2f + v.X / -v.Z * zoom, High / 2f - v.Y / -v.Z * zoom, 1 / -v.Z);
            (a, b, c) = (On(a), On(b), On(c));
            float area = (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
            if (MathF.Abs(area) < 1e-6f) return;
            int left = Math.Max(0, (int)MathF.Min(a.X, MathF.Min(b.X, c.X))), right = Math.Min(Wide - 1, (int)MathF.Max(a.X, MathF.Max(b.X, c.X)));
            int top = Math.Max(0, (int)MathF.Min(a.Y, MathF.Min(b.Y, c.Y))), bottom = Math.Min(High - 1, (int)MathF.Max(a.Y, MathF.Max(b.Y, c.Y)));
            for (int y = top; y <= bottom; y++)
                for (int x = left; x <= right; x++)
                {
                    float px = x + .5f, py = y + .5f;
                    float u = ((b.X - px) * (c.Y - py) - (b.Y - py) * (c.X - px)) / area, v = ((c.X - px) * (a.Y - py) - (c.Y - py) * (a.X - px)) / area, w = 1 - u - v;
                    if (u < 0 || v < 0 || w < 0) continue;
                    float z = u * a.Z + v * b.Z + w * c.Z;
                    if (z <= depth[y * Wide + x]) continue;
                    depth[y * Wide + x] = z;
                    whose[y * Wide + x] = (surface, triangle);
                }
        }
    }

    /// <summary>
    /// How much of one point of a view, of 31 x 31 places in it, shows something no nearer than this. Two walls that only just
    /// meet can leave a point between them open by the rounding of numbers, with nothing around it.
    /// </summary>
    internal static int Open(Camera3D camera, List<Surface> surfaces, int point, float depth)
    {
        const int Fine = 31;
        var look = camera.GetCameraTransform();
        float zoom = High / 2f / MathF.Tan(Mathf.DegToRad(camera.Fov) / 2);
        var open = new bool[Fine * Fine];
        Parallel.For(0, open.Length, i =>
        {
            float x = point % Wide + (i % Fine + .5f) / Fine, y = point / Wide + (i / Fine + .5f) / Fine;
            var way = look.Basis * new Vector3((x - Wide / 2f) / zoom, (High / 2f - y) / zoom, -1f);
            foreach (var (_, _, points, corners, opaque, both) in surfaces)
            {
                if (!opaque) continue;
                for (int t = 0; t + 2 < corners.Length; t += 3)
                {
                    Vector3 a = points[corners[t]], b = points[corners[t + 1]] - a, c = points[corners[t + 2]] - a, from = look.Origin - a;
                    var p = way.Cross(c);
                    float area = b.Dot(p);
                    if (Math.Abs(area) < 1e-12f || !both && b.Cross(c).Dot(from) >= 0f) continue;
                    float u = from.Dot(p) / area;
                    if (u < 0f || u > 1f) continue;
                    var q = from.Cross(b);
                    float v = way.Dot(q) / area;
                    if (v < 0f || u + v > 1f) continue;
                    float far = c.Dot(q) / area;
                    if (far > .05f && 1f / far > depth * 1.02f) return;
                }
            }
            open[i] = true;
        });
        return open.Count(o => o);
    }

    /// <param name="gaps">Takes the points that show something farther away, and how near the box is.</param>
    internal static bool Behind(Camera3D camera, float[] depth, Vector3 center, float height, List<(int Point, float Depth)>? gaps = null)
    {
        var look = camera.GetCameraTransform().AffineInverse();
        float zoom = High / 2f / MathF.Tan(Mathf.DegToRad(camera.Fov) / 2), half = height * .6f + .3f;
        float left = Wide, right = 0, top = High, bottom = 0, close = float.MaxValue;
        for (int i = 0; i < 8; i++)
        {
            var p = look * (center + new Vector3((i & 1) == 0 ? -half : half, (i & 2) == 0 ? -half : half, (i & 4) == 0 ? -half : half));
            if (p.Z > -.1f) return false;
            float x = Wide / 2f + p.X / -p.Z * zoom, y = High / 2f - p.Y / -p.Z * zoom;
            (left, right, top, bottom, close) = (MathF.Min(left, x), MathF.Max(right, x), MathF.Min(top, y), MathF.Max(bottom, y), MathF.Min(close, -p.Z));
        }
        for (int y = Math.Max(0, (int)top); y <= Math.Min(High - 1, (int)bottom); y++)
            for (int x = Math.Max(0, (int)left); x <= Math.Min(Wide - 1, (int)right); x++)
                if (depth[y * Wide + x] <= 1 / close)
                {
                    if (gaps == null) return false;
                    gaps.Add((y * Wide + x, 1 / close));
                }
        return gaps is not { Count: > 0 };
    }
}
