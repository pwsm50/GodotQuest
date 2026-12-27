using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The windows of Torment: what is behind them, that they stop the player, and pictures from both sides. CAMP_CHECK_FEEL_ONLY=glass.</summary>
internal static class GlassChecks
{
    private sealed record Sheet(MeshInstance3D[] Tiles, Vector3 Middle, Vector3 Out, float Width, float Low, float High, List<Vector3> Spots);

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        if (world.ZoneCode != "potorment") return await Tour(game, world, capture);
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"GLASS {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        var space = game.GetViewport().World3D.DirectSpaceState;
        (float Far, Vector3 At)? Hit(Vector3 from, Vector3 way, float far = 400f)
        {
            var hit = space.IntersectRay(new PhysicsRayQueryParameters3D { From = from, To = from + way * far, CollisionMask = 1, HitBackFaces = true });
            return hit.Count == 0 ? null : (from.DistanceTo((Vector3)hit["position"]), (Vector3)hit["position"]);
        }

        var sheets = new List<Sheet>();
        var tiles = world.Zone.GetChildren().OfType<MeshInstance3D>().Where(n => n.Mesh.GetSurfaceCount() == 1 && GlassPanes.IsGlass(n.Mesh.SurfaceGetMaterial(0))).Select(node =>
        {
            var arrays = node.Mesh.SurfaceGetArrays(0);
            return (Node: node, Out: arrays[(int)Mesh.ArrayType.Normal].AsVector3Array()[0], Corners: arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array());
        }).ToList();
        // Every window of the zone has a plane of its own.
        foreach (var plane in tiles.GroupBy(t => (t.Out.Snapped(.1f), Mathf.RoundToInt(t.Corners[0].Dot(t.Out) * 10))))
        {
            var box = plane.Select(t => t.Node.GetAabb()).Aggregate((x, y) => x.Merge(y));
            var spots = plane.Select(t => t.Corners.Aggregate(Vector3.Zero, (sum, p) => sum + p) / t.Corners.Length).ToList();
            sheets.Add(new([.. plane.Select(t => t.Node)], box.GetCenter(), plane.First().Out, MathF.Max(box.Size.X, box.Size.Z), box.Position.Y, box.End.Y, spots));
        }
        GD.Print($"GLASS {tiles.Count} tiles");
        // The two sheets of a window face away from each other.
        var windows = sheets.Where(s => sheets.Any(o => o != s && o.Middle.DistanceTo(s.Middle) < 1.5f && o.Out.Dot(s.Out) < -.9f)).ToList();
        Check(sheets.Count > 0 && windows.Count == sheets.Count, $"{sheets.Count} sheets of glass, {windows.Count} with a partner on the other side");
        foreach (var s in sheets)
        {
            var inward = -s.Out;
            int stops = s.Spots.Count(q => Hit(q + s.Out * 1.5f, inward, 2.4f) != null);
            // From past the partner sheet onward: how far to the next wall, and whether there is a floor.
            var behind = s.Spots.Select(q => Hit(q + inward * 1.2f, inward)).ToList();
            var floor = Hit(s.Middle with { Y = s.Low + 1f } + inward * 3f, Vector3.Down, 60f);
            GD.Print($"GLASS sheet at {s.Middle.X:F0},{s.Middle.Y:F0},{s.Middle.Z:F0} map {-s.Middle.X / .3048f:F0},{s.Middle.Z / .3048f:F0} faces {s.Out.X:F0},{s.Out.Z:F0} {s.Width:F1}x{s.High - s.Low:F1} m stops {stops}/{s.Spots.Count} behind {string.Join(' ', behind.Select(b => b is { } h ? h.Far.ToString("F0") : "open"))} floor {(floor is { } f ? f.Far.ToString("F1") : "none")}");
            Check(stops == s.Spots.Count, "the glass is solid");
        }
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;

        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        // One window of each building, and a creature behind each side of it.
        var shown = new List<Vector3>();
        int number = 0;
        foreach (var s in sheets.OrderBy(s => s.Middle.DistanceTo(world.PlayerSpawn)))
        {
            bool partner = shown.Any(m => m.DistanceTo(s.Middle) < 1.5f);
            if (!partner && shown.Count(m => m.DistanceTo(s.Middle) < 80f) >= 1) continue;
            shown.Add(s.Middle);
            var foot = s.Middle with { Y = s.Low };
            var back = foot - s.Out * 5f + s.Out.Cross(Vector3.Up) * 1.5f + Vector3.Up * 2f;
            if (Hit(back, Vector3.Down, 8f) is { } ground) CombatFeelChecks.Spawn(game, ground.At + Vector3.Up * .1f, "hum");
            string name = $"glass-{++number}";
            GD.Print($"GLASS picture {name} at {s.Middle} facing {s.Out}");
            foreach (var (label, far, aside) in new[] { ("near", 5f, 1f), ("far", 26f, 9f) })
            {
                var eye = foot + Vector3.Up * 2.2f;
                var way = (s.Out * far + s.Out.Cross(Vector3.Up) * aside).Normalized();
                float room = Hit(eye + s.Out * 1f, way, far) is { } wall ? wall.Far - .5f : far;
                camera.GlobalPosition = eye + s.Out * 1f + way * room;
                camera.LookAt(foot + Vector3.Up * (label == "near" ? 2f : 4f));
                await capture($"{name}-{label}", .5);
                if (label == "far" || number > 2) continue;
                // A see-through ball and a piece of water on each side. Those behind the glass are darker, those in front are not.
                var things = new List<Node3D>();
                foreach (float at in new[] { -2.5f, 1.4f })
                {
                    var middle = s.Middle with { Y = s.Low + 2.4f } + s.Out * at;
                    var ball = new MeshInstance3D { Mesh = new SphereMesh { Radius = .5f, Height = 1f, Material = new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, AlbedoColor = new Color(.3f, .9f, .4f, .6f) } }, Position = middle + s.Out.Cross(Vector3.Up) * (at < 0 ? 1.6f : 0f) };
                    var pool = new MeshInstance3D { Mesh = new PlaneMesh { Size = new Vector2(1.4f, 1.4f), Material = WaterSurface.TryCreate(new CampCheck.Shared.MaterialMeta { Name = "t50_agua1" }, null, "butcher") }, Position = middle + s.Out.Cross(Vector3.Up) * (at < 0 ? 1.6f : 0f) + Vector3.Down * 1f };
                    foreach (var thing in new[] { ball, pool }) { game.AddChild(thing); things.Add(thing); }
                }
                await capture($"{name}-order", .4);
                var balls = things.Where((_, i) => i % 2 == 0).ToList();
                async Task<float[]> Green()
                {
                    for (int i = 0; i < 6; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                    using var image = game.GetViewport().GetTexture().GetImage();
                    var scale = new Vector2(image.GetWidth(), image.GetHeight()) / game.GetViewport().GetVisibleRect().Size;
                    return [.. balls.Select(b => image.GetPixelv((Vector2I)(camera.UnprojectPosition(b.GlobalPosition) * scale)).G)];
                }
                float[] with = await Green();
                foreach (var t in tiles) t.Node.Hide();
                float[] without = await Green();
                foreach (var t in tiles) t.Node.Show();
                Check(with[0] < without[0] * .93f && MathF.Abs(with[1] - without[1]) < .02f, $"a ball behind the glass goes from {without[0]:F2} to {with[0]:F2} and one in front stays {without[1]:F2}, {with[1]:F2}");
                foreach (var thing in things) thing.QueueFree();
            }
        }

        var glass = sheets.Select(s => s.Tiles[0].Mesh.SurfaceGetMaterial(0)).OfType<ShaderMaterial>().FirstOrDefault();
        if (glass == null) return ok;
        // What the glass costs with one window over the whole view, against the windows hidden.
        var big = sheets.MinBy(s => s.Middle.DistanceTo(world.PlayerSpawn))!;
        camera.GlobalPosition = big.Middle + big.Out * 3f;
        camera.LookAt(big.Middle);
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var times = new[] { new List<double>(), new List<double>() };
        for (int turn = 0; turn < 12; turn++)
        {
            foreach (var t in tiles) t.Node.Visible = turn % 2 == 0;
            for (int i = 0; i < 40; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 15) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
        }
        foreach (var t in tiles) t.Node.Show();
        foreach (var list in times) list.Sort();
        GD.Print($"GLASS frame on the graphics card: {times[0][times[0].Count / 2]:F2} ms with glass over the whole view, {times[1][times[1].Count / 2]:F2} ms without, at {game.GetViewport().GetVisibleRect().Size}, {Engine.GetFramesPerSecond()} frames a second");
        return ok;
    }

    /// <summary>The largest panes of any other zone, from both sides.</summary>
    private static async Task<bool> Tour(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        string zone = world.ZoneCode;
        var space = game.GetViewport().World3D.DirectSpaceState;
        var panes = world.Zone.GetChildren().OfType<MeshInstance3D>().Where(n => n.Mesh.GetSurfaceCount() == 1 && GlassPanes.IsGlass(n.Mesh.SurfaceGetMaterial(0))).Select(node =>
        {
            var arrays = node.Mesh.SurfaceGetArrays(0);
            var p = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            float area = 0;
            for (int i = 0; i + 2 < p.Length; i += 3) area += (p[i + 1] - p[i]).Cross(p[i + 2] - p[i]).Length() * .5f;
            return (Node: node, Middle: (p[0] + p[1] + p[2]) / 3f, Out: arrays[(int)Mesh.ArrayType.Normal].AsVector3Array()[0], Area: area);
        }).OrderByDescending(p => p.Area).ToList();
        float? Room(Vector3 from, Vector3 way, float far) => space.IntersectRay(new PhysicsRayQueryParameters3D { From = from, To = from + way * far, CollisionMask = 1, HitBackFaces = true }) is { Count: > 0 } hit ? from.DistanceTo((Vector3)hit["position"]) : null;
        int solid = panes.Count(p => Room(p.Middle + p.Out * .5f, -p.Out, 1f) != null), upright = panes.Count(p => MathF.Abs(p.Out.Y) < .5f);
        GD.Print($"GLASS {zone}: {panes.Count} tiles, {upright} upright, {panes.Sum(p => p.Area):F0} m2, {solid} solid");
        if (panes.Count == 0) return false;
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return true;
        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        var seen = new List<Vector3>();
        var shown = new Dictionary<string, int>();
        GameClock.SkipTo(12.5);
        foreach (var pane in panes)
        {
            string kind = pane.Node.Mesh.SurfaceGetMaterial(0).ResourceName;
            if (shown.GetValueOrDefault(kind) == 3 || seen.Any(m => m.DistanceTo(pane.Middle) < 25f)) continue;
            shown[kind] = shown.GetValueOrDefault(kind) + 1;
            seen.Add(pane.Middle);
            foreach (int side in new[] { 1, -1 })
            {
                var way = (pane.Out * side + Vector3.Up * .12f + pane.Out.Cross(MathF.Abs(pane.Out.Y) < .9f ? Vector3.Up : Vector3.Right) * .25f).Normalized();
                float room = Room(pane.Middle + pane.Out * side * .8f, way, 9f) is { } wall ? MathF.Max(.4f, wall - .5f) : 9f;
                camera.GlobalPosition = pane.Middle + pane.Out * side * .8f + way * room;
                camera.LookAt(pane.Middle, MathF.Abs(way.Y) < .95f ? Vector3.Up : Vector3.Right);
                await capture($"pane-{zone}-{seen.Count}{(side > 0 ? "a" : "b")}", .35);
            }
            GD.Print($"GLASS {zone} pane {seen.Count} {kind} at {pane.Middle} faces {pane.Out} {pane.Area:F1} m2");
        }
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var (gpu, cpu) = (new[] { new List<double>(), new List<double>() }, new[] { new List<double>(), new List<double>() });
        for (int turn = 0; turn < 8; turn++)
        {
            foreach (var pane in panes) pane.Node.Visible = turn % 2 == 0;
            for (int i = 0; i < 40; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i < 15) continue;
                gpu[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
                cpu[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeCpu(rid));
            }
        }
        foreach (var pane in panes) pane.Node.Show();
        static double Mid(List<double> list) { list.Sort(); return list[list.Count / 2]; }
        GD.Print($"GLASS {zone} frame: graphics card {Mid(gpu[0]):F2} ms with glass, {Mid(gpu[1]):F2} without, processor {Mid(cpu[0]):F2} with, {Mid(cpu[1]):F2} without");
        return true;
    }
}
