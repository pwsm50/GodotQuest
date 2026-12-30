using CampCheck.Game;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The dense ice of crystals, icicles and blocks: what each corner knows, pictures with the old paint and with the ice, and what it
/// costs. CAMP_CHECK_FEEL_ONLY=crystals, with --zone crystal, dreadlands,
/// greatdivide, westwastes, thurgadina, sirens, velketor, iceclad or eastwastes.
/// CAMP_CHECK_CRYSTAL_WALLS=1 looks at walls of ice instead, and =lake at frozen lakes, both in dreadlands.
/// </summary>
internal static class CrystalChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"CRYSTAL {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        WallCulling.On = false;
        string? kind = System.Environment.GetEnvironmentVariable("CAMP_CHECK_CRYSTAL_WALLS");
        bool walls = kind is "1" or "lake", lake = kind == "lake";
        var found = new List<(MeshInstance3D Node, int Surface, ShaderMaterial Ice)>();
        foreach (var node in world.Zone.GetChildren().OfType<MeshInstance3D>())
            for (int i = 0; i < node.Mesh.GetSurfaceCount(); i++)
                if (CrystalIce.Is(node.Mesh.SurfaceGetMaterial(i)) && CrystalIce.IsWall(node.Mesh.SurfaceGetMaterial(i).ResourceName) == walls && CrystalIce.IsLake(node.Mesh.SurfaceGetMaterial(i)) == lake) found.Add((node, i, (ShaderMaterial)node.Mesh.SurfaceGetMaterial(i)));
        int triangles = 0, odd = 0, edged = 0, thin = 0;
        var points = new Dictionary<Vector3I, List<Vector3>>();
        foreach (var (node, surface, _) in found)
        {
            using var arrays = node.Mesh.SurfaceGetArrays(surface);
            var at = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var ice = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, Half>(arrays[(int)Mesh.ArrayType.Custom0].AsByteArray()).ToArray();
            triangles += at.Length / 3;
            for (int i = 0; i < at.Length; i++)
            {
                var own = ice.AsSpan(i * CrystalIce.Each, CrystalIce.Each);
                if (!((float)own[3] is > 0f and <= 12.1f) || (float)own[0] < 0f || (float)own[1] < 0f || (float)own[2] < 0f) odd++;
                if ((float)own[0] == 0f || (float)own[1] == 0f || (float)own[2] == 0f) edged++;
                if ((float)own[3] < 12f) thin++;
                var key = (Vector3I)(at[i] / 6f).Floor();
                if (!points.TryGetValue(key, out var some)) points[key] = some = [];
                some.Add(at[i]);
            }
        }
        Check(triangles > 0, $"{triangles:N0} triangles of ice in {found.Count} blocks of {world.ZoneCode}");
        Check(odd == 0, $"{odd} corners without a sound thickness or way to an edge");
        Check(walls || edged > triangles * 1.5f, $"{edged:N0} corners lie on an edge, {thin:N0} know the other side");
        Check(found.All(f => f.Node.CastShadow != GeometryInstance3D.ShadowCastingSetting.Off), "all of it is solid scenery that throws shadows");
        if (triangles == 0 || DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;

        Engine.MaxFps = 20;
        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        var space = game.GetViewport().World3D.DirectSpaceState;
        float Free(Vector3 from, Vector3 way, float most)
        {
            var hit = space.IntersectRay(new PhysicsRayQueryParameters3D { From = from, To = from + way * most, CollisionMask = 1, HitBackFaces = true });
            return hit.Count > 0 ? from.DistanceTo((Vector3)hit["position"]) : most;
        }
        float off = lake ? 16f : walls ? 11f : world.ZoneCode is "burningdread" or "westwastes" ? 24f : world.ZoneCode is "iceclad" or "eastwastes" ? 14f : 5.5f;
        // Large groups, first those that hang from a ceiling, each from the side with the best view.
        var views = new List<(Vector3 Eye, Vector3 Middle, bool Hangs)>();
        foreach (var some in points.Values.OrderByDescending(p => p.Count).Take(400))
        {
            var middle = some.Aggregate((a, b) => a + b) / some.Count;
            if (views.Any(v => v.Middle.DistanceTo(middle) < 40f)) continue;
            var best = Enumerable.Range(0, 24).Select(i => (Vector3.Forward.Rotated(Vector3.Up, i % 12 * Mathf.Tau / 12) + Vector3.Up * (i < 12 ? -.25f : .3f)).Normalized())
                .Select(way => middle + way * off).Where(eye => Free(eye, (middle - eye).Normalized(), off) > off * .55f && Enumerable.Range(0, 6).All(k => Free(eye, new Vector3(k == 0 ? 1 : k == 1 ? -1 : 0, k == 2 ? 1 : k == 3 ? -1 : 0, k == 4 ? 1 : k == 5 ? -1 : 0), 1f) >= 1f))
                .OrderByDescending(eye => Free(eye, (middle - eye).Normalized(), off)).FirstOrDefault();
            if (best == default) continue;
            views.Add((best, middle, Free(best, Vector3.Down, 30f) > Free(best, Vector3.Up, 30f)));
        }
        if (lake)
        {
            // Where the ice lies open under the sky, from the height of somebody's eyes and with some shore in view.
            views.Clear();
            var spots = new List<Vector3>();
            foreach (var (node, surface, _) in found)
            {
                using var arrays = node.Mesh.SurfaceGetArrays(surface);
                var at = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var corners = arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                for (int i = 0; i + 2 < corners.Length; i += 3) spots.Add((at[corners[i]] + at[corners[i + 1]] + at[corners[i + 2]]) / 3f);
            }
            foreach (var spot in spots.OrderBy(p => (p * 7.13f).PosMod(1f).X))
            {
                if (views.Count >= 12 || views.Any(v => v.Middle.DistanceTo(spot) < 60f)) continue;
                if (Free(spot + Vector3.Up * .3f, Vector3.Up, 200f) < 200f || Free(spot + Vector3.Up * .3f, Vector3.Down, 1f) > .6f) continue;
                var eye = Enumerable.Range(0, 12).Select(i => spot + Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Tau / 12) * 13f + Vector3.Up * 5f)
                    .Where(e => Free(e, (spot + Vector3.Up * .3f - e).Normalized(), 13f) > 12.5f && Free(e, Vector3.Down, 20f) is > 2f and < 12f).FirstOrDefault();
                if (eye != default) views.Add((eye, spot, false));
            }
        }
        int most = int.TryParse(System.Environment.GetEnvironmentVariable("CAMP_CHECK_CRYSTAL_VIEWS"), out int asked) ? asked : 4;
        views = [.. views.Where(v => v.Hangs).Take(most / 2).Concat(views.Where(v => !v.Hangs)).Take(most)];
        Check(views.Count > 0, $"{views.Count} views");
        void Show(bool ice)
        {
            foreach (var (node, surface, own) in found) node.SetSurfaceOverrideMaterial(surface, ice ? null : CrystalIce.PaintedForTest(own));
        }
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        for (int n = 0; n < views.Count; n++)
        {
            camera.GlobalPosition = views[n].Eye;
            camera.LookAt(views[n].Middle);
            GD.Print($"CRYSTAL view {n} from {views[n].Eye:F1} to {views[n].Middle:F1}, {(views[n].Hangs ? "hanging" : "standing")}");
            var times = new double[2];
            foreach (bool ice in new[] { false, true })
            {
                Show(ice);
                await capture($"crystal-{world.ZoneCode}-{(lake ? "lake-" : walls ? "wall-" : "")}{n}-{(ice ? "ice" : "painted")}", .3);
                // At full speed: a graphics card that waits for the next frame slows its clock down and seems to need longer.
                Engine.MaxFps = 0;
                DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
                var each = new List<double>();
                for (ulong start = Time.GetTicksMsec(), past = 0; each.Count < 6 || past < 1500; past = Time.GetTicksMsec() - start)
                {
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    each.Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
                }
                Engine.MaxFps = 20;
                times[ice ? 1 : 0] = each.Skip(each.Count / 2).Order().ElementAt((each.Count - each.Count / 2) / 2);
            }
            GD.Print($"CRYSTAL graphics card {times[1]:F2} ms with ice, {times[0]:F2} ms painted, at {game.GetViewport().GetVisibleRect().Size}");
        }
        return ok;
    }
}
