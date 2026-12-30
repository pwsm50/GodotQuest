using System.Globalization;
using CampCheck.Game;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The skylights of the Hole and the beds of its pools: that they are there and fit the zone, pictures, frames for a clip and what
/// they cost. CAMP_CHECK_FEEL_ONLY=skylights. docs/reference/skylights.md, water.md (Beds).
/// </summary>
internal static class SkylightChecks
{
    /// <summary>A pool with a painted floor and side, a deep one with a real floor, and two basins one above the other.</summary>
    internal static void Rules(Action<bool, string> check)
    {
        static MeshSurfaceData Quad(int material, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            float[] flat = new[] { a, b, c, d }.SelectMany(p => new[] { p.X, p.Y, p.Z }).ToArray();
            return new MeshSurfaceData { MaterialId = material, Positions = flat, Normals = new float[12], Uvs = new float[8], Indices = [0, 1, 2, 0, 2, 3] };
        }
        static MeshSurfaceData Flat(int material, float x, float y, float size) => Quad(material, new(x, y, 0), new(x + size, y, 0), new(x + size, y, size), new(x, y, size));
        static Material Water(string name) => WaterSurface.TryCreate(new MaterialMeta { Name = name }, null, "hole")!;
        var stone = new StandardMaterial3D { ResourceName = "stone" };
        var solid = Water("d_w1");
        solid.SetMeta(PoolBeds.BedMark, stone);
        List<Material> materials = [Water("t50_w1"), solid, new StandardMaterial3D()];
        List<MeshSurfaceData>[] cells =
        [
            [Flat(0, 0, 0, 8), Flat(1, 0, -.3f, 8), Quad(1, new(0, -.3f, 0), new(0, 0, 0), new(0, 0, 8), new(0, -.3f, 8))],
            // Solid water by itself is water.
            [Flat(1, 20, 0, 8)],
            // Water, its floor, and more water in the cave below.
            [Flat(0, 40, 0, 8), Flat(2, 40, -1, 8), Flat(1, 40, -4, 8)],
            // The bed runs on under a roof where no sheet lies over it.
            [Flat(1, 8, -.3f, 8)],
        ];
        int laid = PoolBeds.Lay(cells, materials);
        int Of(int cell, Material look) => cells[cell].Where(s => materials[s.MaterialId] == look).Sum(s => s.TriangleCount);
        check(laid == 6 && Of(0, stone) == 4 && Of(0, materials[0]) == 2, $"a floor and a side painted as water become stone ({laid})");
        check(Of(1, solid) == 2, "solid water without a sheet over it stays water");
        check(Of(2, solid) == 2, "a pool under the floor of another stays water");
        check(Of(3, stone) == 2, "a bed goes on under a roof");
        check(PoolBeds.StoneOf([new() { Name = "d_w1" }, new() { Name = "d_watrock1" }], new() { Name = "d_w1" }, "hole").Name == "d_watrock1", "beds take the zone's rock under water");
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"SKYLIGHTS {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        Rules(Check);
        var lights = world.Zone.GetChildren().OfType<Skylight>().OrderByDescending(s => s.Opening.Half).ThenBy(s => s.Position.X).ToList();
        if (world.ZoneCode != "hole")
        {
            Check(lights.Count == 0, $"no skylights in {world.ZoneCode}");
            return ok;
        }
        Check(lights.Count == 6, $"the Hole has six skylights ({lights.Count})");
        var looks = NearMobTemplate.FindAll<MeshInstance3D>(world.Zone).Where(n => n.Mesh != null && n.GetParent() is not Skylight)
            .SelectMany(n => Enumerable.Range(0, n.Mesh.GetSurfaceCount()).Select(i => (n.Mesh, Surface: i, Look: n.Mesh.SurfaceGetMaterial(i)))).ToList();
        Check(!looks.Any(l => l.Look?.ResourceName.EndsWith("paglow1") == true), "nothing of the painted funnels is drawn");
        foreach (var s in lights) GD.Print($"SKYLIGHTS at {s.Position:0.0}, {s.Opening.Half * 2:0.0} m wide, the floor is {s.Opening.Floor:0.0} m below, the deepest place {s.Opening.Deep:0.0} m");
        for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.PhysicsFrame);
        var space = world.Player!.GetWorld3D().DirectSpaceState;
        foreach (var s in lights)
        {
            var hit = space.IntersectRay(PhysicsRayQueryParameters3D.Create(s.GlobalPosition + Vector3.Down * (s.Opening.Half * 2f + .5f), s.GlobalPosition + Vector3.Down * 90f, 1));
            float solid = hit.Count > 0 ? s.GlobalPosition.Y - hit["position"].AsVector3().Y : 0f;
            Check(MathF.Abs(solid - s.Opening.Floor) < 1.5f, $"the beam ends at the floor ({s.Opening.Floor:0.0} m, one stands at {solid:0.0} m)");
        }
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;

        world.Player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        var views = new List<(string Name, Vector3 Eye, Vector3 Look, Vector3? Stand)>();
        for (int i = 0; i < lights.Count; i++)
        {
            var (at, half, _, floor) = lights[i].Opening;
            // Where there is the most room around the beam, or the camera would stand in a wall.
            Vector3 Free(float down, float far)
            {
                var from = at + Vector3.Down * down;
                return Enumerable.Range(0, 16).Select(k => Vector3.Right.Rotated(Vector3.Up, k * MathF.Tau / 16f)).Select(way =>
                    from + way * (space.IntersectRay(PhysicsRayQueryParameters3D.Create(from, from + way * far, 1)) is { Count: > 0 } hit ? MathF.Max(0f, from.DistanceTo(hit["position"].AsVector3()) - .6f) : far)).MaxBy(p => p.DistanceTo(from));
            }
            var foot = at + Vector3.Down * floor;
            views.Add(($"{i}-opening", Free(half * 3.2f, half * 3.5f), at, null));
            views.Add(($"{i}-floor", Free(floor - 2.2f, 24f), foot + Vector3.Up * 5f, foot + Vector3.Up * .1f));
            views.Add(($"{i}-far", Free(floor * .55f, 55f), at + Vector3.Down * floor * .5f, null));
        }
        // The pools: from two sides, low and from above, over the middle of the largest pieces of water with something close under them.
        foreach (var (name, x, y, z) in new[] { ("pool-square", 0f, -308f, 196f), ("pool-round", 176f, -350f, 311f), ("pool-wide", 420f, -196f, -518f), ("pool-small", 105f, -350f, 147f) })
        {
            var at = new Vector3(-x, y, z) * .3048f;
            views.Add((name, at + new Vector3(4.5f, 3.2f, 5.5f), at, at + new Vector3(-1f, 0f, 1f)));
        }
        string[] only = OS.GetEnvironment("CAMP_CHECK_VIEWS").Split(',', StringSplitOptions.RemoveEmptyEntries);
        _ = int.TryParse(OS.GetEnvironment("CAMP_CHECK_SKYLIGHTS_CLIP"), out int frames);
        foreach (var (name, eye, look, stand) in views)
        {
            if (only.Length > 0 && !only.Any(name.Contains)) continue;
            if (stand is { } spot) world.Player.TeleportTo(spot);
            camera.GlobalPosition = eye;
            camera.LookAt(look, MathF.Abs((look - eye).Normalized().Y) > .99f ? Vector3.Right : Vector3.Up);
            await capture("skylights-" + name, .5);
            if (frames == 0) continue;
            string folder = ProjectSettings.GlobalizePath($"res://BenchmarkResults/visual/clip-{name}");
            System.IO.Directory.CreateDirectory(folder);
            for (int i = 0; i < frames; i++)
            {
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var image = game.GetViewport().GetTexture().GetImage();
                image.SaveJpg(System.IO.Path.Combine(folder, $"{i:D3}.jpg"), .92f);
            }
        }
        if (OS.GetEnvironment("CAMP_CHECK_NO_TIMING") == "1") return ok;

        var (_, inside, toward, _) = views[2];
        camera.GlobalPosition = inside;
        camera.LookAt(toward);
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var times = new[] { new List<double>(), new List<double>() };
        for (int turn = 0; turn < 8; turn++)
        {
            foreach (var s in lights) { s.ProcessMode = Node.ProcessModeEnum.Disabled; s.Visible = turn % 2 == 0; }
            for (int i = 0; i < 40; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 15) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
        }
        foreach (var s in lights) { s.ProcessMode = Node.ProcessModeEnum.Inherit; s.Show(); }
        foreach (var list in times) list.Sort();
        GD.Print(string.Create(CultureInfo.InvariantCulture, $"SKYLIGHTS frame on the graphics card: {times[0][times[0].Count / 2]:F2} ms with them, {times[1][times[1].Count / 2]:F2} ms without, at {game.GetViewport().GetVisibleRect().Size}"));
        return ok;
    }
}
