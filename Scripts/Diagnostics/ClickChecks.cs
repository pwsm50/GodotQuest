using System.Diagnostics;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// How long a click on a creature holds the game up, in whichever zone is loaded: the click itself and the slowest frame after it,
/// the first time and again. CAMP_CHECK_FEEL_ONLY=click. Take the times with a display and CAMP_CHECK_OFFSCREEN=full.
/// </summary>
internal static class ClickChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"CLICK {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        bool seen = !DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase);
        game.Character.DebugUnkillable = true;
        world.Player!.InputEnabled = false;
        if (seen) DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        Engine.MaxFps = 0;
        var camera = new Camera3D { Fov = 69, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        var actors = game.Actors;
        var space = world.WorldRoot.GetWorld3D().DirectSpaceState;
        actors.ConfigureMarker(new CampCheck.UI.GameSettings(false) { OutlineTargets = true }, game.Character);
        long frameStart = 0;
        async Task<double> Frame()
        {
            frameStart = Stopwatch.GetTimestamp();
            await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            return Stopwatch.GetElapsedTime(frameStart).TotalMilliseconds;
        }
        async Task<double> Slowest(int count)
        {
            double most = 0;
            for (int i = 0; i < count; i++) most = Math.Max(most, await Frame());
            return most;
        }
        // Stand where nothing is in the way, looking at the middle of the body.
        bool Face(SpawnedNpc npc)
        {
            var center = actors.GetActorCenter(npc);
            float away = Math.Max(5, actors.GetActorHeight(npc.Id) * 2.5f);
            for (int i = 0; i < 12; i++)
            {
                var at = center + new Vector3(MathF.Cos(i * MathF.Tau / 12), .15f, MathF.Sin(i * MathF.Tau / 12)) * away;
                using var query = PhysicsRayQueryParameters3D.Create(center, at, 1 | ZoneDoors.PickLayer);
                if (space.IntersectRay(query).Count != 0) continue;
                camera.GlobalPosition = at;
                camera.LookAt(center);
                return true;
            }
            return false;
        }
        var results = new List<(bool Mob, bool First, double Pick, double Select, double After)>();
        int hits = 0, tries = 0, bodies = 0;
        float apart = 0;
        // Where the skin nearest to the middle of the body is on the screen. A bat has only air between its wings.
        Vector2 Aim(SpawnedNpc npc)
        {
            var center = actors.GetActorCenter(npc);
            var best = center;
            float near = float.MaxValue;
            foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(actors.BodyOf(npc.Id)!))
            {
                if (part.Mesh == null || !part.IsVisibleInTree()) continue;
                var shape = actors.PortraitModel(npc.Id)!.ShapeOf(part.Mesh);
                foreach (var surface in shape.Surfaces)
                {
                    var points = shape.Posed(part, surface);
                    for (int i = 0; i + 2 < surface.Corners.Length; i += 3)
                    {
                        var at = part.GlobalTransform * ((points[surface.Corners[i]] + points[surface.Corners[i + 1]] + points[surface.Corners[i + 2]]) / 3);
                        if (at.DistanceSquaredTo(center) is var d && d < near) (near, best) = (d, at);
                    }
                }
            }
            return camera.UnprojectPosition(best);
        }
        // Godot's own, slow way to ask where a body is drawn.
        void Compare(SpawnedNpc npc)
        {
            foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(actors.BodyOf(npc.Id)!))
            {
                if (part.Mesh == null || part.Skin == null || !part.IsVisibleInTree()) continue;
                var shape = actors.PortraitModel(npc.Id)!.ShapeOf(part.Mesh);
                using var baked = part.BakeMeshFromCurrentSkeletonPose();
                var faces = baked.GetFaces();
                int at = 0;
                foreach (var surface in shape.Surfaces)
                {
                    var points = shape.Posed(part, surface);
                    foreach (int corner in surface.Corners) apart = Math.Max(apart, points[corner].DistanceTo(faces[at++]));
                }
                if (at != faces.Length) apart = float.PositiveInfinity;
                bodies++;
            }
        }
        // Character select does this before anyone plays.
        await ContentWorldRenderer.WarmOutline(world.WorldRoot, world.Player.ModelRoot, 3);
        for (int i = 0; i < 90; i++) await Frame();
        var says = new List<double>();
        for (int i = 0; i < 40; i++)
        {
            long at = Stopwatch.GetTimestamp();
            game.ShowMessage("Target: nobody");
            says.Add(Stopwatch.GetElapsedTime(at).TotalMilliseconds);
            await Frame();
        }
        GD.Print($"CLICK a chat message takes {says.Order().ElementAt(20):0.00} ms, most {says.Max():0.00}");
        foreach (bool mobs in new[] { false, true })
        {
            var kinds = game.Content.Npcs.Where(n => n.IsAlive && n.Def.IsAttackable == mobs && actors.PortraitModel(n.Id) != null)
                .GroupBy(n => actors.PortraitModel(n.Id)).Select(g => g.First()).Take(8).ToList();
            foreach (var npc in kinds)
                for (int turn = 0; turn < 3; turn++)
                {
                    game.SelectTarget(null, announce: false);
                    if (!Face(npc)) break;
                    double calm = 0;
                    for (int i = 0; i < 25; i++) if (i >= 15) calm += await Frame() / 10; else await Frame();
                    if (!npc.IsAlive || !Face(npc)) break;
                    var middle = Aim(npc);
                    long start = Stopwatch.GetTimestamp();
                    var picked = actors.PickVisible(camera, middle);
                    double pick = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                    start = Stopwatch.GetTimestamp();
                    game.SelectTarget(picked);
                    double select = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                    double after = await Slowest(6);
                    tries++;
                    if (picked == npc) hits++;
                    results.Add((mobs, turn == 0, pick, select, after - calm));
                    GD.Print($"CLICK {(mobs ? "mob   " : "person")} {npc.Name,-28} #{turn + 1} pick {pick:0.00} select {select:0.00} worst frame after {after:0.00} (usual {calm:0.00}) got {picked?.Name ?? "nothing"}");
                    if (seen) Compare(npc);
                }
        }
        foreach (var kind in results.GroupBy(r => (r.Mob, r.First)))
        {
            static double Middle(IEnumerable<double> all) { var s = all.Order().ToList(); return s[s.Count / 2]; }
            GD.Print($"CLICK {(kind.Key.Mob ? "mobs  " : "people")} {(kind.Key.First ? "first" : "again")}: pick {Middle(kind.Select(r => r.Pick)):0.00} ms, most {kind.Max(r => r.Pick):0.00}; "
                + $"select {Middle(kind.Select(r => r.Select)):0.00}, most {kind.Max(r => r.Select):0.00}; next frames over usual {Middle(kind.Select(r => r.After)):0.00}, most {kind.Max(r => r.After):0.00}");
        }
        Check(tries > 0 && hits >= tries * .9, $"{hits} of {tries} clicks on a body chose it");
        if (seen)
        {
            Check(bodies > 0 && apart < .01f, $"{bodies} bodies are where Godot draws them, at most {apart:0.0000} apart");
            double usual = results.Select(r => r.Pick).Order().ElementAt(results.Count / 2);
            Check(usual < 8, $"finding what is under the mouse takes {usual:0.00} ms");
        }
        return ok;
    }
}
