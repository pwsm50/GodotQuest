using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Pictures of the busiest places of a zone, and the time a frame takes there. CAMP_CHECK_POPULATION takes them when the
/// game has a display. For times that count, use CAMP_CHECK_OFFSCREEN=full.
/// </summary>
internal static class PopulationPictures
{
    private const float Around = 30f, Apart = 90f;

    internal static async Task Take(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        var player = world.Player!;
        var tree = world.WorldRoot.GetTree();
        static Vector3 At(SpawnedNpc n) => new(n.WorldX, n.WorldY, n.WorldZ);
        var alive = game.Content.Npcs.Where(n => n.IsAlive).ToList();
        // Many looks in one picture show more than a crowd of the same creature.
        var places = alive.Select(n => (Npc: n, Looks: alive.Where(o => At(o).DistanceTo(At(n)) < Around).Select(o => (o.Def.ModelCode, o.Name)).Distinct().Count(), Crowd: alive.Count(o => At(o).DistanceTo(At(n)) < Around)))
            .OrderByDescending(p => p.Looks * 3 + p.Crowd).ToList();
        var chosen = new List<(SpawnedNpc Npc, int Looks, int Crowd)>();
        foreach (var p in places)
            if (chosen.Count < 3 && chosen.All(c => At(c.Npc).DistanceTo(At(p.Npc)) > Apart)) chosen.Add(p);
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        player.InputEnabled = false;
        player.SetDebugMovement(true, true);
        var camera = new Camera3D { Fov = 65, Far = 2500 };
        world.WorldRoot.AddChild(camera);
        camera.MakeCurrent();
        var space = world.WorldRoot.GetWorld3D().DirectSpaceState;
        int number = 0;
        foreach (var (npc, looks, crowd) in chosen)
        {
            Vector3 middle = At(npc) + Vector3.Up * 1.5f, best = middle + new Vector3(4, 3, 4);
            float score = -1;
            for (int i = 0; i < 16; i++)
            {
                Vector3 wanted = middle + new Vector3(MathF.Sin(i * MathF.Tau / 16) * 13f, 5f, MathF.Cos(i * MathF.Tau / 16) * 13f);
                var hit = space.IntersectRay(PhysicsRayQueryParameters3D.Create(middle, wanted, 1));
                Vector3 seat = hit.Count > 0 ? middle.Lerp(hit["position"].AsVector3(), .85f) : wanted;
                int seen = alive.Count(o => At(o).DistanceTo(middle) < Around && space.IntersectRay(PhysicsRayQueryParameters3D.Create(seat, At(o) + Vector3.Up * 1.5f, 1)).Count == 0
                    && (At(o) - seat).Normalized().Dot((middle - seat).Normalized()) > .6f);
                float worth = seen + seat.DistanceTo(middle) * .3f;
                if (worth > score) (score, best) = (worth, seat);
            }
            player.TeleportTo(best + Vector3.Up * 40f);
            camera.GlobalPosition = best;
            camera.LookAt(middle);
            await tree.ToSignal(tree.CreateTimer(4), SceneTreeTimer.SignalName.Timeout);
            var frames = new List<double>();
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 150; i++)
            {
                double before = watch.Elapsed.TotalMilliseconds;
                await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
                frames.Add(watch.Elapsed.TotalMilliseconds - before);
            }
            frames.Sort();
            GD.Print($"POP {world.ZoneCode} PICTURE {++number} at {npc.Name}: {crowd} creatures of {looks} kinds within {Around:0} m, frame {frames[75]:0.0} ms, slowest of 150 {frames[^1]:0.0} ms");
            await capture($"population-{world.ZoneCode}-{number}", .2);
        }
        camera.QueueFree();
    }
}
