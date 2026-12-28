using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Jumps at made-up ledges of several heights, and onto Crushbone's real wall below Trainer Hill when that zone is
/// open. CAMP_CHECK_FEEL_ONLY=jump.
/// </summary>
internal static class JumpChecks
{
    internal static async Task<bool> Run(Node host, WorldSession world)
    {
        bool passed = true;
        void Check(bool ok, string message)
        {
            GD.Print($"JUMP {(ok ? "ok" : "FAIL")}: {message}");
            passed &= ok;
        }
        var tree = host.GetTree();
        var player = world.Player!;
        world.Gameplay!.Character.DebugUnkillable = true;
        async Task Ticks(int count)
        {
            for (int i = 0; i < count; i++) await host.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
        }

        // Runs from one place toward another and jumps whenever it is on the ground against something.
        async Task<(float Top, float Biggest)> Jump(Vector3 from, Vector3 toward, float runUp, int ticks)
        {
            player.SetTestInput(Vector2.Zero);
            player.TeleportTo(from + Vector3.Up * .05f);
            await Ticks(15);
            world.CameraRig.AddYaw(-world.CameraRig.Yaw);
            var way = new Vector2(toward.X - from.X, -(toward.Z - from.Z)).Normalized();
            float top = player.GlobalPosition.Y, before = top, biggest = 0f;
            for (int i = 0; i < ticks; i++)
            {
                bool near = new Vector2(player.GlobalPosition.X - from.X, player.GlobalPosition.Z - from.Z).Length() >= runUp;
                player.SetTestInput(way, jumpHeld: near && player.IsGrounded && i % 2 == 0, walk: false);
                await Ticks(1);
                float y = player.GlobalPosition.Y;
                biggest = MathF.Max(biggest, y - before);
                (before, top) = (y, MathF.Max(top, y));
            }
            player.SetTestInput(Vector2.Zero);
            await Ticks(30);
            return (top, biggest);
        }

        var ground = player.GlobalPosition + Vector3.Up * 400f;
        var stage = new Node3D();
        world.WorldRoot.AddChild(stage);
        void Box(Vector3 middle, Vector3 size)
        {
            var body = new StaticBody3D { CollisionLayer = 1, CollisionMask = 1 };
            body.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = size } });
            stage.AddChild(body);
            body.GlobalPosition = middle;
        }
        Box(ground + Vector3.Down * .5f, new Vector3(200f, 1f, 200f));
        float[] heights = { 1.2f, 1.5f, 1.8f, 2.1f, 2.13f, 2.3f, 2.5f, 4f };
        for (int i = 0; i < heights.Length; i++)
            Box(ground + new Vector3(-70f + i * 20f, heights[i] / 2f, -10f), new Vector3(6f, heights[i], 6f));
        // A shelf at a height that can be reached, under a ceiling too low to stand.
        Box(ground + new Vector3(0f, 1f, 40f), new Vector3(6f, 2f, 6f));
        Box(ground + new Vector3(0f, 3.4f, 40f), new Vector3(6f, .8f, 6f));
        await Ticks(3);

        foreach (var (slant, name) in new[] { (0f, "straight"), (3f, "slanted") })
        for (int i = 0; i < heights.Length; i++)
        {
            var from = ground + new Vector3(-70f + i * 20f - slant, 0f, -4f);
            var (_, biggest) = await Jump(from, from + new Vector3(slant, 0f, -4f), 1.5f, 75);
            float stood = player.GlobalPosition.Y - ground.Y;
            bool up = MathF.Abs(stood - heights[i]) < .1f, should = heights[i] <= 2.15f;
            Check(up == should && biggest < .2f, $"{name} at {heights[i]:0.00} m: ends {stood:0.00} m up, at most {biggest:0.00} m in one step");
        }
        {
            var from = ground + new Vector3(0f, 0f, 45f);
            var (top, _) = await Jump(from, from + Vector3.Forward, .5f, 90);
            Check(player.GlobalPosition.Y - ground.Y < .1f, $"no way into a gap too low to stand in (top {top - ground.Y:0.00} m)");
        }
        stage.QueueFree();
        await Ticks(2);

        if (world.ZoneCode == "crushbone")
        {
            // East to west along the foot of the hill, each time straight at the wall.
            int made = 0, tried = 0;
            var space = world.WorldRoot.GetWorld3D().DirectSpaceState;
            for (float x = 56f; x <= 100f; x += 4f)
            for (float z = 60f; z <= 100f; z += 4f)
            foreach (var way in new[] { Vector3.Right, Vector3.Left, Vector3.Back, Vector3.Forward })
            {
                if (Floor(space, new(x, 1f, z)) is not { } here || MathF.Abs(here) > .1f) continue;
                using var ahead = PhysicsRayQueryParameters3D.Create(new(x, 1f, z), new Vector3(x, 1f, z) + way * 4f, 1);
                var wall = space.IntersectRay(ahead);
                if (wall.Count == 0 || MathF.Abs(wall["normal"].AsVector3().Y) > .05f) continue;
                var behind = wall["position"].AsVector3() + way * .3f;
                if (Floor(space, behind with { Y = 5f }) is not { } edge || edge < 1.9f || edge > 2.6f) continue;
                tried++;
                var begin = wall["position"].AsVector3() - way * 2.5f;
                if (Floor(space, begin with { Y = 1f }) is not { } start || MathF.Abs(start) > .1f) { tried--; continue; }
                var (top, _) = await Jump(begin with { Y = start }, wall["position"].AsVector3(), 1.4f, 60);
                bool up = top > edge - .05f;
                if (up) made++;
                var at = wall["position"].AsVector3();
                GD.Print($"JUMP wall at {at} toward {way}, {edge:0.00} m: top {top:0.00}, ends {player.GlobalPosition}");
            }
            // At its outer corner a player slides past instead.
            Check(tried > 10 && made >= tried * .85f, $"onto the wall below Trainer Hill: {made} of {tried}");
            await Jump(new(96f, 0f, 74.5f), new(96f, 0f, 62f), 1.2f, 180);
            Check(player.GlobalPosition.Y > 5f, $"from the grass over the wall and its ledge to the path up Trainer Hill, {player.GlobalPosition}");
        }
        return passed;
    }

    private static float? Floor(PhysicsDirectSpaceState3D space, Vector3 from)
    {
        using var ray = PhysicsRayQueryParameters3D.Create(from, from + Vector3.Down * 8f, 1);
        var hit = space.IntersectRay(ray);
        return hit.Count == 0 ? null : hit["position"].AsVector3().Y;
    }
}
