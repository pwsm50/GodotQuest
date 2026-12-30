using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// What skipping things behind walls could save at most: CAMP_CHECK_FEEL_ONLY=wallgain with --zone, a display, --disable-vsync
/// and CAMP_CHECK_OFFSCREEN=full. It draws each view on the processor to know exactly what is hidden, and then takes the
/// times with everything, with unseen creatures resting, without the creatures behind walls, and without the hidden
/// triangles of the zone too. The culling itself would cost time that is not counted here.
/// </summary>
internal static class WallGain
{
    internal const int Wide = 960, High = 402;
    private static readonly string[] Ways = ["all", "resting", "no hidden creatures", "no hidden walls either"];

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
        var rid = root.GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);

        var surfaces = SurfacesOf(world);
        int whole = surfaces.Sum(s => s.Corners.Length / 3);

        // Where people hunt: beside creatures all over the zone, looking four ways.
        SpawnedNpc[] Living() => game.Content.Npcs.Where(n => n is { IsAlive: true, Unseen: false } && actors.BodyOf(n.Id) != null).ToArray();
        var spots = new List<Vector3>();
        int most = int.TryParse(OS.GetEnvironment("CAMP_CHECK_WALLGAIN_SPOTS"), out int wanted) ? wanted : 5;
        foreach (var npc in Living().OrderBy(n => n.Id.GetHashCode()).OrderByDescending(n => Living().Count(o => Vector3.Zero.DistanceTo(new(o.WorldX - n.WorldX, o.WorldY - n.WorldY, o.WorldZ - n.WorldZ)) < 60)))
        {
            var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            if (spots.All(s => s.DistanceTo(at) > 70)) spots.Add(at);
            if (spots.Count >= most) break;
        }
        var total = new List<double[]>[Ways.Length];
        for (int w = 0; w < Ways.Length; w++) total[w] = [];
        int inView = 0, hiddenAll = 0, triangles = 0, views = 0;
        foreach (var spot in spots)
        {
            float floor = world.ClosestFloor(spot.X + 1, spot.Z, spot.Y, 1e5f, spot.Y);
            player.TeleportTo(new Vector3(spot.X + 1, floor + .05f, spot.Z));
            await Frames(40);
            for (int turn = 0; turn < 4; turn++)
            {
                world.CameraRig.AddYaw(Mathf.Tau / 4);
                await Frames(4);
                var (depth, kept) = Draw(camera, surfaces);
                var planes = camera.GetFrustum().ToArray();
                var near = Living().Where(n => actors.RoomOf(n.Id) is var (at, radius) && planes.All(p => p.DistanceTo(at) < radius * .6f)
                    && at.DistanceTo(camera.GlobalPosition) < MathF.Max(140, 200 * actors.GetActorHeight(n.Id))).ToArray();
                var hidden = near.Where(n => Behind(camera, depth, actors.RoomOf(n.Id).At, actors.GetActorHeight(n.Id))).Select(n => n.Id).ToHashSet();
                (inView, hiddenAll, views) = (inView + near.Length, hiddenAll + hidden.Count, views + 1);

                var seen = new Dictionary<MeshInstance3D, (Mesh Whole, ArrayMesh Part)>();
                foreach (var block in surfaces.GroupBy(s => s.Block))
                {
                    var part = new ArrayMesh();
                    var from = (ArrayMesh)block.Key.Mesh;
                    foreach (var s in block)
                    {
                        int k = surfaces.IndexOf(s);
                        int[] corners = s.Opaque ? s.Corners.Where((_, i) => kept[k][i / 3]).ToArray() : s.Corners;
                        triangles += corners.Length / 3;
                        if (corners.Length == 0) continue;
                        using var arrays = from.SurfaceGetArrays(s.Index);
                        arrays[(int)Mesh.ArrayType.Index] = corners;
                        int at = part.GetSurfaceCount();
                        part.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays, flags: from.SurfaceGetFormat(s.Index) & (Mesh.ArrayFormat)(0x1FFFL << 13));
                        part.SurfaceSetMaterial(at, from.SurfaceGetMaterial(s.Index));
                    }
                    seen[block.Key] = (from, part);
                }

                var times = new List<double[]>[Ways.Length];
                for (int w = 0; w < Ways.Length; w++) times[w] = [];
                for (int round = 0; round < 3; round++)
                    for (int w = 0; w < Ways.Length; w++)
                    {
                        ContentWorldRenderer.RestsUnseen = w > 0;
                        actors.HiddenForTest = w > 1 ? hidden : null;
                        foreach (var (block, (all, part)) in seen) block.Mesh = w > 2 ? part : all;
                        await Frames(6);
                        for (int i = 0; i < 20; i++)
                        {
                            ulong start = Time.GetTicksUsec();
                            await Frames(1);
                            times[w].Add([(Time.GetTicksUsec() - start) * .001, Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000,
                                RenderingServer.ViewportGetMeasuredRenderTimeCpu(rid) + RenderingServer.GetFrameSetupTimeCpu(), RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid),
                                RenderingServer.ViewportGetRenderInfo(rid, RenderingServer.ViewportRenderInfoType.Visible, RenderingServer.ViewportRenderInfo.DrawCallsInFrame)]);
                        }
                    }
                foreach (var (block, (all, _)) in seen) block.Mesh = all;
                actors.HiddenForTest = null;
                ContentWorldRenderer.RestsUnseen = true;
                for (int w = 0; w < Ways.Length; w++) total[w].Add(Enumerable.Range(0, 5).Select(k => Middle(times[w].Select(t => t[k]))).ToArray());
                GD.Print($"WALLS {spot} view {turn}: {near.Length} creatures ahead, {hidden.Count} behind walls, frame " + string.Join(" / ", total.Select(t => $"{t[^1][0]:0.00}")) + " ms");
            }
        }
        GD.Print($"WALLS {world.ZoneCode}: {views} views, {inView / (double)views:0.0} creatures ahead of whom {hiddenAll / (double)views:0.0} behind walls, {triangles / views} of {whole} triangles seen, {root.Size}");
        for (int w = 0; w < Ways.Length; w++)
            GD.Print($"WALLS {Ways[w],-24} frame {total[w].Average(t => t[0]):0.000}  game {total[w].Average(t => t[1]):0.000}  drawing, processor {total[w].Average(t => t[2]):0.000}  graphics card {total[w].Average(t => t[3]):0.000} ms  {total[w].Average(t => t[4]):0} draw calls  worst frame {total[w].Max(t => t[0]):0.00}");
        check(views > 0, "measured");
    }

    internal static List<Surface> SurfacesOf(WorldSession world)
    {
        var surfaces = new List<Surface>();
        foreach (var block in world.Zone!.GetChildren().OfType<MeshInstance3D>())
            for (int i = 0; block.Mesh is ArrayMesh mesh && i < mesh.GetSurfaceCount(); i++)
            {
                using var arrays = mesh.SurfaceGetArrays(i);
                var look = mesh.SurfaceGetMaterial(i) as BaseMaterial3D;
                surfaces.Add(new(block, i, arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array(), arrays[(int)Mesh.ArrayType.Index].AsInt32Array(),
                    look is { Transparency: BaseMaterial3D.TransparencyEnum.Disabled }, look?.CullMode == BaseMaterial3D.CullModeEnum.Disabled));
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

    internal static bool Behind(Camera3D camera, float[] depth, Vector3 center, float height)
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
                if (depth[y * Wide + x] <= 1 / close) return false;
        return true;
    }
}
