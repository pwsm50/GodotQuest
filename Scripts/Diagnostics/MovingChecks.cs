using CampCheck.Game;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The painted animations of the later zones: that they move, pictures of each, and what they cost. CAMP_CHECK_FEEL_ONLY=moving.</summary>
internal static class MovingChecks
{
    private readonly record struct Spot(Vector3 At, Vector3 Out, float Area);

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"MOVING {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        var expected = world.Meta.Materials.Where(m => MovingFrames.Of(m.Name) != null || WaterSurface.Classify(m.Name, world.ZoneCode) != WaterSurface.Kind.None).Select(m => m.Name).Distinct().ToList();
        var spots = new Dictionary<string, List<Spot>>();
        var materials = new HashSet<ShaderMaterial>();
        foreach (var node in world.Zone.GetChildren().OfType<MeshInstance3D>())
            for (int i = 0; i < node.Mesh.GetSurfaceCount(); i++)
            {
                if (node.Mesh.SurfaceGetMaterial(i) is not ShaderMaterial m || !expected.Contains(m.ResourceName)) continue;
                materials.Add(m);
                var arrays = node.Mesh.SurfaceGetArrays(i);
                var p = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var n = arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                if (!spots.TryGetValue(m.ResourceName, out var list)) spots[m.ResourceName] = list = new();
                for (int t = 0; t + 2 < n.Length; t += 3)
                {
                    var face = (p[n[t + 2]] - p[n[t]]).Cross(p[n[t + 1]] - p[n[t]]);
                    if (face.Length() > .0001f) list.Add(new((p[n[t]] + p[n[t + 1]] + p[n[t + 2]]) / 3, face.Normalized(), face.Length() / 2));
                }
            }
        Check(expected.Count > 0 && spots.Count == expected.Count, $"{world.ZoneCode} moves {string.Join(", ", spots.Select(s => $"{s.Key} ({s.Value.Sum(x => x.Area):F0} m2)"))} of {string.Join(", ", expected)}");
        foreach (var m in materials.Where(m => m.GetShaderParameter("frames").Obj is Texture2DArray))
            Check(((Texture2DArray)m.GetShaderParameter("frames").Obj!).GetLayers() == (int)m.GetShaderParameter("count"), $"{m.ResourceName} has {m.GetShaderParameter("count")} frames");
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;

        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        var space = game.GetViewport().World3D.DirectSpaceState;
        async Task<Image> Grab()
        {
            await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            var image = game.GetViewport().GetTexture().GetImage();
            image.Resize(172, 72, Image.Interpolation.Bilinear);
            image.Convert(Image.Format.Rgb8);
            return image;
        }
        var views = new List<(string Name, Transform3D From)>();
        foreach (var (name, list) in spots)
        {
            bool small = name.Contains("plasma") || name.Contains("coals") || name.Contains("pojwater");
            float want = small ? name.Contains("pojwater") ? 1.2f : 5f : 22f;
            int number = 0;
            // The biggest faces that have the most room in front of them, well apart from each other.
            var tried = list.OrderByDescending(s => s.Area).Take(400).Select(s =>
            {
                var side = MathF.Abs(s.Out.Y) > .7f ? new Vector3(.8f, 0, .6f) : new Vector3(s.Out.X, 0, s.Out.Z).Normalized();
                var way = (side + Vector3.Up * (MathF.Abs(s.Out.Y) > .7f ? .9f : .12f)).Normalized();
                var hit = space.IntersectRay(new PhysicsRayQueryParameters3D { From = s.At + way * .4f + Vector3.Up * .1f, To = s.At + way * want, CollisionMask = 1, HitBackFaces = true });
                return (Spot: s, Way: way, Room: hit.Count == 0 ? want : s.At.DistanceTo((Vector3)hit["position"]) * .9f);
            }).OrderByDescending(s => s.Room).ToList();
            var shown = new List<Vector3>();
            foreach (var (spot, way, room) in tried)
            {
                if (number >= 2) break;
                if (shown.Any(s => s.DistanceTo(spot.At) < 30)) continue;
                shown.Add(spot.At);
                camera.GlobalPosition = spot.At + way * room;
                camera.LookAt(spot.At);
                string file = $"moving-{world.ZoneCode}-{name}-{++number}";
                await capture(file, .6);
                if (number == 1) await Clip(game, file);
                using var before = await Grab();
                await game.ToSignal(game.GetTree().CreateTimer(.35), SceneTreeTimer.SignalName.Timeout);
                using var after = await Grab();
                byte[] a = before.GetData(), b = after.GetData();
                double changed = a.Zip(b, (x, y) => Math.Abs(x - y)).Average();
                GD.Print($"MOVING picture {file} at {spot.At:F0} from {room:F0} m, map {-spot.At.X / .3048f:F0}, {spot.At.Z / .3048f:F0}: changes by {changed:F2} of 255 in 0.35 s");
                if (number == 1 && MovingFrames.Of(name) != null) views.Add((name, camera.GlobalTransform));
                // Still pools far off in the dark hardly change, and water has checks of its own.
                if (number == 1 && WaterSurface.Classify(name, world.ZoneCode) != WaterSurface.Kind.Pool) Check(changed > .02, $"{name} moves");
            }
        }
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var parts = world.Zone.GetChildren().OfType<MeshInstance3D>().SelectMany(n => Enumerable.Range(0, n.Mesh.GetSurfaceCount()).Select(i => (Node: n, Surface: i, Material: n.Mesh.SurfaceGetMaterial(i) as ShaderMaterial))).Where(p => p.Material != null && materials.Contains(p.Material)).ToList();
        foreach (var (name, from) in views)
        {
            camera.GlobalTransform = from;
            var still = TextureFactory.CreateMaterial(world.Meta.Materials.First(m => m.Name == name), null);
            var times = new[] { new List<double>(), new List<double>() };
            for (int turn = 0; turn < 8; turn++)
            {
                foreach (var p in parts.Where(p => p.Material!.ResourceName == name)) p.Node.SetSurfaceOverrideMaterial(p.Surface, turn % 2 == 0 ? null : still);
                for (int i = 0; i < 40; i++)
                {
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    if (i >= 15) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
                }
            }
            foreach (var p in parts.Where(p => p.Material!.ResourceName == name)) p.Node.SetSurfaceOverrideMaterial(p.Surface, null);
            foreach (var list in times) list.Sort();
            GD.Print($"MOVING graphics card {times[0][50]:F2} ms with {name} moving, {times[1][50]:F2} ms with a plain one");
        }
        return ok;
    }

    /// <summary>Two seconds of small pictures, to make a clip of.</summary>
    private static async Task Clip(GameplaySession game, string name)
    {
        string folder = Path.Combine(ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/clip"), name);
        Directory.CreateDirectory(folder);
        ulong start = Time.GetTicksMsec();
        for (int i = 0; i < 24; i++)
        {
            while (Time.GetTicksMsec() < start + (ulong)i * 83) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = game.GetViewport().GetTexture().GetImage();
            image.Resize(860, 860 * image.GetHeight() / image.GetWidth(), Image.Interpolation.Bilinear);
            image.SaveJpg(Path.Combine(folder, $"{i:D2}.jpg"), .92f);
        }
    }
}
