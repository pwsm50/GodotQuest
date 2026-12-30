using CampCheck.Game;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// How far away the drawn triangles of a zone lie, and how much of the picture shows them: CAMP_CHECK_FEEL_ONLY=reach with --zone and
/// CAMP_CHECK_WALLS_LOC="north,west;…". In third person, eight ways from each place. No display needed.
/// </summary>
internal static class ZoneReach
{
    private static readonly float[] Ends = [100, 200, 300, 400, 600, 800, 1000, 1300, 1800, 1e9f];

    internal static async Task Measure(GameplaySession game, WorldSession world, Action<bool, string> check)
    {
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var (player, camera, root, culling) = (world.Player!, world.CameraRig.Camera, game.GetTree().Root, world.Zone!.Culling);
        (player.InputEnabled, game.Character.DebugUnkillable) = (false, true);
        if (DisplayServer.GetName() == "headless") root.Size = new Vector2I(3440, 1440);
        for (int i = 0; i < 600 && !culling.Ready; i++) await Wait(.1);
        var surfaces = WallGain.SurfacesOf(world);
        var kinds = surfaces.Select(s => SwayingTrees.Is(s.Block.Mesh.SurfaceGetMaterial(s.Index)) ? "trees" : s.Opaque ? "solid" : "clear").ToArray();
        var centers = surfaces.Select(s => Enumerable.Range(0, s.Corners.Length / 3).Select(t => (s.Points[s.Corners[t * 3]] + s.Points[s.Corners[t * 3 + 1]] + s.Points[s.Corners[t * 3 + 2]]) / 3f).ToArray()).ToArray();
        int all = centers.Sum(c => c.Length), views = 0;
        var sums = new (double Block, double Shows, double Pixels)[Ends.Length];
        var byKind = new Dictionary<string, double>();
        foreach (var spot in WallGain.Named(world))
        {
            player.TeleportTo(spot + Vector3.Up * .05f);
            await Wait(2);
            for (int turn = 0; turn < 8; turn++, views++)
            {
                world.CameraRig.AddYaw(Mathf.Tau / 8);
                await Wait(1.2);
                var planes = camera.GetFrustum().ToArray();
                var eye = camera.GlobalPosition;
                var (_, kept) = WallGain.Draw(camera, surfaces);
                var pixels = new Dictionary<(int, int), int>();
                foreach (var one in WallGain.LastWhose) if (one.Surface >= 0) pixels[one] = pixels.GetValueOrDefault(one) + 1;
                var here = new (double Block, double Shows, double Pixels)[Ends.Length];
                for (int s = 0; s < surfaces.Count; s++)
                {
                    var block = surfaces[s].Block;
                    if (block.GlobalTransform * block.GetAabb() is var box && (!CullWatch.Touches(planes, box) || !CullWatch.InRange(block, box, eye))) continue;
                    byKind[kinds[s]] = byKind.GetValueOrDefault(kinds[s]) + centers[s].Length;
                    for (int t = 0; t < centers[s].Length; t++)
                    {
                        int band = Array.FindIndex(Ends, e => centers[s][t].DistanceTo(eye) < e);
                        here[band].Block++;
                        if (kept[s][t]) { here[band].Shows++; here[band].Pixels += pixels[(s, t)]; }
                    }
                }
                var (now, without) = culling.TrianglesForTest(planes);
                GD.Print($"REACH {spot} view {turn}: {without} triangles in view, {now} with walls, {here.Sum(b => b.Shows)} show; shown beyond 300 m {here.Skip(3).Sum(b => b.Pixels) * 100 / (WallGain.Wide * WallGain.High):0.0}%, 600 m {here.Skip(5).Sum(b => b.Pixels) * 100 / (WallGain.Wide * WallGain.High):0.0}%, 1000 m {here.Skip(7).Sum(b => b.Pixels) * 100 / (WallGain.Wide * WallGain.High):0.0}% of the picture");
                for (int b = 0; b < here.Length; b++) sums[b] = (sums[b].Block + here[b].Block, sums[b].Shows + here[b].Shows, sums[b].Pixels + here[b].Pixels);
            }
        }
        GD.Print($"REACH {world.ZoneCode}: {all} triangles in {surfaces.Count} parts, {views} views; in view on average {string.Join(", ", byKind.Select(k => $"{k.Key} {k.Value / Math.Max(1, views):0}"))}");
        float from = 0;
        for (int b = 0; b < Ends.Length; b++)
        {
            GD.Print($"REACH {from,5:0} to {Math.Min(Ends[b], 99999),5:0} m: {sums[b].Block / Math.Max(1, views),9:0} triangles in view, {sums[b].Shows / Math.Max(1, views),7:0} show, {sums[b].Pixels * 100 / Math.Max(1, views) / (WallGain.Wide * WallGain.High),6:0.00}% of the picture");
            from = Ends[b];
        }
        check(views > 0, "measured");
    }
}
