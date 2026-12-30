using CampCheck.Game;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The slime and the orb of the Temple of Cazic-Thule. CAMP_CHECK_FEEL_ONLY=temple, with a display also pictures (CAMP_CHECK_VIEWS picks
/// some), and with CAMP_CHECK_TEMPLE_CLIP=60 and --fixed-fps 15 that many frames of each. docs/reference/water.md.</summary>
internal static class TempleChecks
{
    internal static void Rules(Action<bool, string> check)
    {
        check(new[] { "t75_slime1", "t25_slime1", "t75_wguk1", "t50_grnwtr1", "t50_fakewtr", "t75_greengoop1" }.All(n => WaterSurface.Classify(n, "cazicthule") == WaterSurface.Kind.Pool), "the see-through slime and green water are water");
        check(new[] { "d_slime1", "d_wguk1", "d_ctslimepitallslime", "d_fakewtr", "d_slimewl1", "d_greengoop1" }.All(n => WaterSurface.Classify(n, "cazicthule") == WaterSurface.Kind.None), "solid ground with their paintings stays ground");
        check(WaterSurface.IsSlime("t75_slime1") && !WaterSurface.IsSlime("t75_wguk1"), "algae float on slime only");
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"TEMPLE {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        Rules(Check);
        var pools = world.Zone.GetChildren().OfType<MeshInstance3D>().SelectMany(b => Enumerable.Range(0, b.Mesh.GetSurfaceCount()).Select(i => (Box: b.Mesh.GetAabb(), Look: b.Mesh.SurfaceGetMaterial(i)))).Where(p => WaterSurface.IsPool(p.Look)).ToList();
        foreach (var kind in pools.GroupBy(p => p.Look.ResourceName)) GD.Print($"TEMPLE {world.ZoneCode}: {kind.Key} in {kind.Count()} pieces");
        var orb = world.Zone.GetNodeOrNull<CrystalOrbNode>("CrystalOrb");
        if (world.ZoneCode != "cazicthule")
        {
            Check(orb == null, $"no orb in {world.ZoneCode}");
            if (!DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) await Pools();
            return ok;
        }
        async Task Pools()
        {
            foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
            var eye = new Camera3D { Fov = 70, Far = 1800 };
            game.AddChild(eye);
            eye.MakeCurrent();
            foreach (var (box, look) in pools.DistinctBy(p => p.Look.ResourceName).Take(4))
            {
                var middle = box.GetCenter();
                eye.GlobalPosition = middle + new Vector3(2.5f, 2.2f, 1.5f);
                eye.LookAt(middle + new Vector3(-3, 0, -2));
                await capture($"temple-{world.ZoneCode}-{look.ResourceName}", 1);
            }
            eye.QueueFree();
        }
        Check(pools.Any(p => WaterSurface.IsSlime(p.Look.ResourceName)), "the slime is water with algae on it");
        Check(orb != null, "the orb is there");
        if (orb == null) return false;
        var heart = orb.GlobalPosition;
        GD.Print($"TEMPLE orb at {heart}, {orb.Reach * 2} m");
        Check(orb.GetNodeOrNull<OmniLight3D>("Glow") is { LightEnergy: > 1f }, "it lights the room");
        // The picture against the water one swims in.
        float most = 0;
        var worst = Vector3.Zero;
        var water = world.Water!;
        for (int i = 0; i < 400; i++)
        {
            float up = 1f - 2f * (i + .5f) / 400f, turn = i * 2.39996f, flat = MathF.Sqrt(1f - up * up);
            var way = new Vector3(MathF.Cos(turn) * flat, up, MathF.Sin(turn) * flat);
            var edge = way * orb.Reach;
            // WaterGaps.json also has water in the few meters over and under it.
            if (MathF.Abs(up) > .86f) continue;
            float wet = 0;
            for (float far = 0; far < 1.3f; far += .01f) { if (!water.Contains(heart + edge * far)) break; wet = far; }
            if (MathF.Abs(1f - wet) * edge.Length() > MathF.Abs(most)) (most, worst) = (MathF.Abs(1f - wet) * edge.Length(), way);
        }
        Check(most < .8f, $"its surface lies within {most:0.00} m of the water one swims in, worst toward {worst:0.00}");

        var player = world.Player!;
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        player.TeleportTo(heart + Vector3.Down * 1.5f);
        for (int i = 0; i < 30; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.PhysicsFrame);
        Check(player.IsSwimming && orb.Holds(player.GlobalPosition), "one swims in it");
        var camera = new Camera3D { Fov = 65, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        camera.GlobalPosition = heart + new Vector3(2, 1, 0);
        for (int i = 0; i < 5; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        var view = world.WorldRoot.GetNode<UnderwaterView>("UnderwaterView");
        Check(view is { Submerged: true, InOrb: true, InSlime: false }, "and sees clearly in there");
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) { camera.QueueFree(); return ok; }

        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) if (layer is not UnderwaterView) layer.Hide();
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        foreach (var crowd in NearMobTemplate.FindAll<ContentWorldRenderer>(world.WorldRoot)) crowd.Hide();
        // Places are the numbers of the zone file, measured from the middle of the orb.
        float unit = MathF.Abs(heart.X) / 1091.56f;
        Vector3 At(float x, float y, float z) => new(-x * unit, y * unit, z * unit);
        string only = OS.GetEnvironment("CAMP_CHECK_VIEWS");
        _ = int.TryParse(OS.GetEnvironment("CAMP_CHECK_TEMPLE_CLIP"), out int frames);
        foreach (var (name, from, to, stand) in new[]
        {
            ("slime", At(752, -56, 494), At(757, -72, 550), At(740, -74, 520)), ("slimelow", At(740, -66, 500), At(765, -71, 540), At(745, -74, 515)),
            ("orb", At(1032, -80, 548), At(1091, -72, 588), heart + new Vector3(-2, -1.5f, 1)), ("orbnear", At(1062, -88, 588), At(1091, -70, 588), heart + new Vector3(2, -1.5f, -2)),
            ("orbroom", At(1140, -62, 645), At(1085, -74, 580), heart + Vector3.Down * 1.5f), ("inside", heart + new Vector3(2, 0, 2), At(1040, -80, 570), heart + new Vector3(4, -1, 1)),
            // Where a magenta stand-in picture used to float, under the bone fountain. docs/reference/cutout-textures.md
            ("fountain", At(995, -52, -240), At(950, -78, -285), At(1000, -70, -235)),
        })
        {
            if (only.Length > 0 && !only.Split(',').Contains(name)) continue;
            player.TeleportTo(stand);
            camera.GlobalPosition = from;
            camera.LookAt(to);
            await capture("temple-" + name, 1.5);
            for (int i = 0; i < frames; i++)
            {
                if (name.StartsWith("orb")) { camera.GlobalPosition = heart + (from - heart).Rotated(Vector3.Up, .5f * MathF.Sin(i * MathF.Tau / frames) * .5f); camera.LookAt(to); }
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var image = game.GetViewport().GetTexture().GetImage();
                image.SaveJpg(ProjectSettings.GlobalizePath($"res://BenchmarkResults/visual/temple-clip-{name}-{i:000}.jpg"), .93f);
            }
        }
        camera.QueueFree();
        return ok;
    }
}
