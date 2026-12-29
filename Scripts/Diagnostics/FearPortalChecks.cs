using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The bleeding portal in the Feerrott: that it replaced the painted one, pictures, frames for a clip, and what it costs. CAMP_CHECK_FEEL_ONLY=fearportal. docs/reference/fear-portal.md.</summary>
internal static class FearPortalChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"FEARPORTAL {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        var portal = world.Zone.GetNodeOrNull<Node3D>("FearPortal");
        if (world.ZoneCode != "feerrott")
        {
            Check(portal == null, $"none in {world.ZoneCode}");
            return ok;
        }
        Check(portal != null, "the portal bleeds");
        if (portal == null) return false;
        var left = NearMobTemplate.FindAll<MeshInstance3D>(world.Zone).Where(n => n.Mesh != null && n.GetParent() != portal)
            .SelectMany(n => Enumerable.Range(0, n.Mesh.GetSurfaceCount()).Select(i => n.Mesh.SurfaceGetMaterial(i)?.ResourceName ?? "")).Count(n => n.EndsWith("_r1") || n.EndsWith("_porteye"));
        Check(left == 0, "nothing of the painted one is drawn");
        var blood = portal.GetNode<MeshInstance3D>("Blood").GetAabb();
        var foot = blood.GetCenter() with { Y = blood.Position.Y };
        GD.Print($"FEARPORTAL stands at {foot}, {blood.Size} m, blood on {portal.GetNodeOrNull<MeshInstance3D>("Spill")?.Mesh.GetFaces().Length / 3} triangles of the ground");
        Check(portal.HasNode("Eye") && portal.HasNode("Spill"), "it has its eye, and blood on the ground");
        Check(Enumerable.Range(0, 2200).Select(i => FearPortal.Heart(i / 1000.0)).ToList() is var heart && heart.Max() > .9f && heart.Min() < .05f, "its heart beats");
        ok &= await RunIn(game, world, Check);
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
        var ahead = -(blood.Size.X > blood.Size.Z ? Vector3.Back : Vector3.Right); // where the braziers stand, and players come from
        string only = OS.GetEnvironment("CAMP_CHECK_VIEWS");
        foreach (var (name, eye, look) in new[]
        {
            ("front", foot + ahead * 26 + new Vector3(0, -3, 0), foot + Vector3.Up * 10), ("back", foot - ahead * 26 + new Vector3(0, -3, 0), foot + Vector3.Up * 10),
            ("near", foot + ahead * 11 + Vector3.Up * 1, foot + Vector3.Up * 6), ("ground", foot + ahead * 17 + ahead.Cross(Vector3.Up) * 9 + Vector3.Up * 3, foot + ahead * 3 - Vector3.Up * 4),
            ("far", foot + ahead * 70 + Vector3.Up * 4, foot + Vector3.Up * 12), ("eye", foot + ahead * 14 + Vector3.Up * 19, foot + Vector3.Up * 24),
        })
        {
            if (only.Length > 0 && !only.Split(',').Contains(name)) continue;
            camera.GlobalPosition = eye;
            camera.LookAt(look);
            await capture("fearportal-" + name, .8);
        }
        if (int.TryParse(OS.GetEnvironment("CAMP_CHECK_PORTAL_CLIP"), out int frames))
        {
            string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/clip");
            System.IO.Directory.CreateDirectory(folder);
            camera.GlobalPosition = foot + ahead * 21 + new Vector3(0, .5f, 0);
            camera.LookAt(foot + Vector3.Up * 10);
            for (int i = 0; i < frames; i++)
            {
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var image = game.GetViewport().GetTexture().GetImage();
                image.SaveJpg(System.IO.Path.Combine(folder, $"{i:D3}.jpg"), .92f);
            }
        }
        if (OS.GetEnvironment("CAMP_CHECK_NO_TIMING") == "1") return ok;

        camera.GlobalPosition = foot + ahead * 14 + Vector3.Up;
        camera.LookAt(foot + Vector3.Up * 8);
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var times = new[] { new List<double>(), new List<double>() };
        for (int turn = 0; turn < 8; turn++)
        {
            portal.Visible = turn % 2 == 0;
            for (int i = 0; i < 40; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 15) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
        }
        portal.Show();
        foreach (var list in times) list.Sort();
        GD.Print($"FEARPORTAL frame on the graphics card: {times[0][times[0].Count / 2]:F2} ms with it, {times[1][times[1].Count / 2]:F2} ms without, at {game.GetViewport().GetVisibleRect().Size}");
        return ok;
    }

    /// <summary>The smallest and the largest race run into the portal from everywhere on its steps, with nothing but the key for forward.</summary>
    internal static async Task<bool> RunIn(GameplaySession game, WorldSession world, Action<bool, string> Check)
    {
        var player = world.Player!;
        var tree = player.GetTree();
        var blood = world.Zone.GetNode<MeshInstance3D>("FearPortal/Blood").GetAabb();
        var foot = blood.GetCenter() with { Y = blood.Position.Y };
        game.Character.DebugUnkillable = true;
        foreach (var mob in game.Combat.Mobs) mob.AttacksOnSight = false;
        var races = ClassicCharacterData.Races.Values.OrderBy(r => r.HeightFeet).ToList();
        bool all = true;
        // From where to where, seen from the foot of the portal: up the ramp in front, beside its edges, askew, and from the ledge behind.
        (string Name, Vector2 From, Vector2 To)[] ways =
        [
            ("from the ground", new(-24, 0), new(0, 0)), ("left", new(-9, -5), new(0, -5)), ("right", new(-9, 5), new(0, 5)), ("at the left pillar", new(-4, -6.6f), new(0, -6.6f)), ("at the right pillar", new(-4, 6.6f), new(0, 6.6f)),
            ("askew", new(-4.2f, -6), new(0, 4)), ("askew the other way", new(-4.2f, 6), new(0, -4)), ("behind", new(3.3f, 0), new(0, 0)), ("behind, left", new(3.3f, -5), new(0, -5)), ("behind, right", new(3.3f, 5), new(0, 5)),
        ];
        foreach (var race in new[] { races[0], races[races.Count / 2], races[^1] })
        {
            player.SetRaceSize(race.HeightFeet);
            foreach (var (name, from, to) in ways)
            {
                player.ClearTestInput();
                game.Gate.Visible = false;
                var start = new Vector3(foot.X + from.X, world.SampleFloorNear(foot.X + from.X, foot.Z + from.Y, foot.Y - .7f, 8f, 1f, foot.Y), foot.Z + from.Y);
                player.TeleportTo(start + Vector3.Up * .05f);
                for (int i = 0; i < 20; i++) await player.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
                world.CameraRig.AddYaw(-world.CameraRig.Yaw);
                var way = (to - from).Normalized();
                player.SetTestInput(new Vector2(way.X, -way.Y));
                // The question whether to go to the open world or a private copy is how the way to this plane begins.
                bool inside = false;
                int ticks = 0, limit = (int)((to - from).Length() / player.MoveSpeedMetersPerSecond * Engine.PhysicsTicksPerSecond * 1.5f) + 20;
                float leap = 0f, height = player.GlobalPosition.Y;
                for (; ticks < limit && !inside; ticks++)
                {
                    await player.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
                    leap = MathF.Max(leap, player.GlobalPosition.Y - height);
                    height = player.GlobalPosition.Y;
                    inside = game.Gate.Visible;
                }
                player.ClearTestInput();
                var at = player.GlobalPosition - foot;
                all &= inside;
                Check(inside, $"{race.Name} runs in {name}: {ticks / (float)Engine.PhysicsTicksPerSecond:0.0} s, at most {leap:0.00} m up in one step, ends at {at:0.0}");
            }
        }
        game.Gate.Visible = false;
        player.SetRaceSize(ClassicCharacterData.GetRace(world.Draft!.Race).HeightFeet);
        return all;
    }
}
