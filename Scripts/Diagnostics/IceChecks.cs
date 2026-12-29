using CampCheck.Game;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The blocks of ice with someone frozen in them: pictures from all sides, and what they cost. CAMP_CHECK_FEEL_ONLY=ice, with --zone permafrost or thurgadinb.</summary>
internal static class IceChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"ICE {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        var blocks = world.Zone.GetChildren().OfType<MeshInstance3D>().Where(n => n.Mesh.GetSurfaceCount() == 1 && IceBlocks.IsIce(n.Mesh.SurfaceGetMaterial(0))).ToList();
        // The woman in Permafrost lies in a block that broke in two.
        int expected = world.ZoneCode switch { "permafrost" => 4, "thurgadinb" => 1, _ => 0 };
        Check(blocks.Count == expected, $"{blocks.Count} blocks of {expected} in {world.ZoneCode}");
        var space = game.GetViewport().World3D.DirectSpaceState;
        foreach (var block in blocks)
        {
            var box = block.GetAabb();
            var material = (ShaderMaterial)block.Mesh.SurfaceGetMaterial(0);
            int[] ends = material.GetShaderParameter("ends").AsInt32Array();
            var planes = material.GetShaderParameter("planes").AsVector4Array();
            var points = block.Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            // The shader takes each chunk for bulging everywhere. How far do its corners stick out of its own sides?
            float dent = points.Max(p => Enumerable.Range(0, (int)material.GetShaderParameter("chunks")).Min(c => Enumerable.Range(c == 0 ? 0 : ends[c - 1], ends[c] - (c == 0 ? 0 : ends[c - 1])).Max(i => p.Dot(new Vector3(planes[i].X, planes[i].Y, planes[i].Z)) - planes[i].W)));
            GD.Print($"ICE block at map {-box.GetCenter().X / .3048f:F0}, {box.GetCenter().Z / .3048f:F0}, {box.Size:F1} m, {(int)material.GetShaderParameter("chunks")} chunks, {ends.Max()} sides, dented by {dent * 100:F0} cm");
            int stops = Enumerable.Range(0, 8).Count(i =>
            {
                var way = Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Tau / 8);
                var hit = space.IntersectRay(new PhysicsRayQueryParameters3D { From = box.GetCenter() + way * 5, To = box.GetCenter(), CollisionMask = 1, HitBackFaces = true });
                return hit.Count > 0;
            });
            Check(stops == 8, $"it is solid from {stops} of 8 sides");
        }
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;

        // Someone may be playing on the same computer.
        Engine.MaxFps = 20;
        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        int number = 0;
        foreach (var block in blocks)
        {
            number++;
            var box = block.GetAabb();
            var middle = box.GetCenter();
            for (int side = 0; side < 4; side++)
            {
                var way = (Vector3.Forward.Rotated(Vector3.Up, side * Mathf.Tau / 4 + .5f) + Vector3.Up * .22f).Normalized();
                camera.GlobalPosition = middle + way * 4.2f;
                camera.LookAt(middle);
                if (side == 0) { block.Hide(); await capture($"ice-{world.ZoneCode}-{number}-without", .5); block.Show(); }
                await capture($"ice-{world.ZoneCode}-{number}-{side}", .5);
            }
            camera.GlobalPosition = middle + new Vector3(8, 3, 11);
            camera.LookAt(middle);
            await capture($"ice-{world.ZoneCode}-{number}-far", .4);
        }
        if (blocks.Count == 0) return ok;
        camera.GlobalPosition = blocks[0].GetAabb().GetCenter() + new Vector3(2, .6f, 1.6f);
        camera.LookAt(blocks[0].GetAabb().GetCenter());
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var times = new[] { new List<double>(), new List<double>() };
        for (int turn = 0; turn < 4; turn++)
        {
            blocks[0].Visible = turn % 2 == 0;
            for (int i = 0; i < 20; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 6) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
        }
        blocks[0].Show();
        foreach (var list in times) list.Sort();
        GD.Print($"ICE graphics card {times[0][14]:F2} ms with a block over the whole view, {times[1][14]:F2} ms without, at {game.GetViewport().GetVisibleRect().Size}");
        return ok;
    }
}
