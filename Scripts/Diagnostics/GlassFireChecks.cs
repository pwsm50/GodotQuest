using CampCheck.Game;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The burning blue glass of the Plane of Earth: pictures, frames for a clip, and what it costs. CAMP_CHECK_FEEL_ONLY=glassfire.</summary>
internal static class GlassFireChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"GLASSFIRE {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        var strips = world.Zone.GetChildren().OfType<MeshInstance3D>().Where(n => n.Mesh.GetSurfaceCount() == 1 && GlassFire.IsFire(n.Mesh.SurfaceGetMaterial(0))).ToList();
        Check(strips.Count == 32, $"{strips.Count} strips, 16 facing out and 16 facing in");
        if (strips.Count == 0) return false;
        var box = strips.Select(s => s.GetAabb()).Aggregate((a, b) => a.Merge(b));
        var foot = box.GetCenter() with { Y = box.Position.Y };
        GD.Print($"GLASSFIRE stands at {foot}, {box.Size.X:F1} m wide and {box.Size.Y:F1} m tall");
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;

        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        CombatFeelChecks.Spawn(game, foot + new Vector3(2, .2f, 0), "hum");
        // Paul's screenshot was taken near map position 326, 2007.
        var paul = new Vector3(-326 * .3048f, foot.Y + 1.5f, 2007 * .3048f);
        foreach (var (name, eye, look) in new[]
        {
            ("paul", paul, foot + Vector3.Up * 7), ("far", foot + (paul - foot).Normalized() * 75 + Vector3.Up * 6, foot + Vector3.Up * 8),
            ("inside", foot + new Vector3(-6, 2, 0), foot + new Vector3(6, 4, 2)),
        })
        {
            camera.GlobalPosition = eye;
            camera.LookAt(look);
            await capture("glassfire-" + name, .6);
        }

        camera.GlobalPosition = paul + (paul - foot).Normalized() * 14 + Vector3.Up * 2;
        camera.LookAt(foot + Vector3.Up * 8);
        for (int i = 0; i < 4; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/clip");
        System.IO.Directory.CreateDirectory(folder);
        ulong start = Time.GetTicksMsec();
        for (int i = 0; i < 48; i++)
        {
            while (Time.GetTicksMsec() < start + (ulong)i * 83) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = game.GetViewport().GetTexture().GetImage();
            image.Resize(860, 860 * image.GetHeight() / image.GetWidth(), Image.Interpolation.Bilinear);
            image.SaveJpg(System.IO.Path.Combine(folder, $"{i:D2}.jpg"), .92f);
        }
        GD.Print($"GLASSFIRE clip of 48 frames in {Time.GetTicksMsec() - start} ms");

        camera.GlobalPosition = paul;
        camera.LookAt(foot + Vector3.Up * 7);
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var times = new[] { new List<double>(), new List<double>() };
        for (int turn = 0; turn < 12; turn++)
        {
            foreach (var s in strips) s.Visible = turn % 2 == 0;
            for (int i = 0; i < 40; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 15) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
        }
        foreach (var s in strips) s.Show();
        foreach (var list in times) list.Sort();
        GD.Print($"GLASSFIRE frame on the graphics card: {times[0][times[0].Count / 2]:F2} ms with it, {times[1][times[1].Count / 2]:F2} ms without, at {game.GetViewport().GetVisibleRect().Size}, {Engine.GetFramesPerSecond()} frames a second");
        return ok;
    }
}
