using CampCheck.Game;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The smoldering meteorite in the Burning Woods: that it replaced the painted one and fits what one stands on, pictures, frames for a clip, and what it costs. CAMP_CHECK_FEEL_ONLY=meteorite. docs/reference/meteorite.md.</summary>
internal static class MeteoriteChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"METEORITE {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        var node = world.Zone.GetNodeOrNull<MeteoriteNode>("Meteorite");
        if (!JoinedZones.Holds(world.ZoneCode, "burningwood"))
        {
            Check(node == null, $"none in {world.ZoneCode}");
            return ok;
        }
        Check(node != null, "the meteorite smolders");
        if (node == null) return false;
        int left = NearMobTemplate.FindAll<MeshInstance3D>(world.Zone).Where(n => n.Mesh != null && n.GetParent() != node)
            .SelectMany(n => Enumerable.Range(0, n.Mesh.GetSurfaceCount()).Select(i => n.Mesh.SurfaceGetMaterial(i)?.ResourceName ?? "")).Count(n => n.EndsWith("_met1"));
        Check(left == 0, "nothing of the painted one is drawn");
        var foot = node.GlobalPosition;
        var rock = node.GetNode<MeshInstance3D>("Rock");
        var box = rock.GetAabb();
        GD.Print($"METEORITE stands at {foot}, {box.Size} m, scorched ground of {node.GetNodeOrNull<MeshInstance3D>("Scorch")?.Mesh.GetFaces().Length / 3} triangles, built in {node.BuiltMs:0} ms");
        Check(node.HasNode("Scorch") && node.HasNode("Glow") && node.HasNode("Smoke0") && node.HasNode("Embers") && node.HasNode("Heat"), "it has scorched ground, light, smoke, embers and hot air");

        // What one sees against what one stands on.
        for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.PhysicsFrame);
        var space = world.Player!.GetWorld3D().DirectSpaceState;
        float over = 0, under = 0;
        int hits = 0;
        var arrays = rock.Mesh.SurfaceGetArrays(0);
        var (points, ways) = (arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array(), arrays[(int)Mesh.ArrayType.Normal].AsVector3Array());
        for (int i = 0; i < points.Length; i++)
        {
            if (points[i].Y < 3f) continue;
            var at = foot + points[i];
            // From both sides, because the ground lies over the rock in places.
            float apart = 9;
            foreach (int side in new[] { -1, 1 })
                if (space.IntersectRay(PhysicsRayQueryParameters3D.Create(at + ways[i] * 3 * side, at - ways[i] * 3 * side, 1)) is { Count: > 0 } hit
                    && (at - hit["position"].AsVector3()).Dot(ways[i]) is var gap && MathF.Abs(gap) < MathF.Abs(apart)) apart = gap;
            if (apart > 8) continue;
            hits++;
            (over, under) = (MathF.Max(over, apart), MathF.Min(under, apart));
        }
        Check(hits > 1000 && over < .9f && under > -.9f, $"its surface is at most {over:0.00} m above and {-under:0.00} m below the solid rock, at {hits} places");
        Check(Enumerable.Range(0, 6000).Select(i => Meteorite.Swell(i / 100.0)).ToList() is var swell && swell.Min() is >= 0 and < .15f && swell.Max() is <= 1 and > .85f, "its glow swells and sinks");
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;

        world.Player!.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        if (OS.GetEnvironment("CAMP_CHECK_HOUR") is { Length: > 0 } hour) Game.Content.GameClock.SkipTo(double.Parse(hour, System.Globalization.CultureInfo.InvariantCulture));
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        // Someone beside it, for the size and the light.
        Vector3 Floor(float x, float z) => space.IntersectRay(PhysicsRayQueryParameters3D.Create(foot + new Vector3(x, 200, z), foot + new Vector3(x, -15, z), 1)) is { Count: > 0 } hit ? hit["position"].AsVector3() : foot + new Vector3(x, 0, z);
        world.Player.TeleportTo(Floor(-29, -12) + Vector3.Up * .1f);
        var way = Vector3.Left.Rotated(Vector3.Up, -.25f) /* down the valley, the side that is open */;
        string only = OS.GetEnvironment("CAMP_CHECK_VIEWS");
        Vector3 Eye(float turn, float far, float up) { var d = way.Rotated(Vector3.Up, turn) * far; return Floor(d.X, d.Z) + Vector3.Up * up; }
        foreach (var (name, eye, look) in new[]
        {
            ("front", Eye(-.2f, 40, 8), foot + Vector3.Up * 13), ("side", Eye(.9f, 45, 6), foot + Vector3.Up * 10), ("near", Eye(-.2f, 33, 2.5f), foot + Vector3.Up * 13),
            ("ground", Eye(-.7f, 36, 5), foot + way.Rotated(Vector3.Up, -.1f) * 22 + Vector3.Up * 6), ("above", Eye(2.6f, 60, 6), foot + Vector3.Up * 8), ("far", Eye(0, 120, 12), foot + Vector3.Up * 12),
        })
        {
            if (only.Length > 0 && !only.Split(',').Contains(name)) continue;
            camera.GlobalPosition = eye;
            camera.LookAt(look);
            await capture("meteorite-" + name, .8);
        }
        if (int.TryParse(OS.GetEnvironment("CAMP_CHECK_METEORITE_CLIP"), out int frames))
        {
            string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/clip");
            System.IO.Directory.CreateDirectory(folder);
            camera.GlobalPosition = Eye(-.2f, 40, 8);
            camera.LookAt(foot + Vector3.Up * 13);
            for (int i = 0; i < frames; i++)
            {
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var image = game.GetViewport().GetTexture().GetImage();
                image.SaveJpg(System.IO.Path.Combine(folder, $"{i:D3}.jpg"), .92f);
            }
        }
        if (OS.GetEnvironment("CAMP_CHECK_NO_TIMING") == "1") return ok;

        camera.GlobalPosition = Eye(-.2f, 33, 2.5f);
        camera.LookAt(foot + Vector3.Up * 13);
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var times = new[] { new List<double>(), new List<double>() };
        for (int turn = 0; turn < 8; turn++)
        {
            node.Visible = turn % 2 == 0;
            for (int i = 0; i < 40; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 15) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
        }
        node.Show();
        foreach (var list in times) list.Sort();
        GD.Print($"METEORITE frame on the graphics card: {times[0][times[0].Count / 2]:F2} ms with it, {times[1][times[1].Count / 2]:F2} ms without, at {game.GetViewport().GetVisibleRect().Size}");
        return ok;
    }
}
