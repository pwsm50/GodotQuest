using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Climbs every ladder of a zone from its foot and back down from its top, with the same input as the keys give, and tries
/// hanging still, letting go and getting on in the air. CAMP_CHECK_LADDERS lists the zones,
/// CAMP_CHECK_LADDERS_RACE=Ogre picks another body. CAMP_CHECK_ONLINE_ONLY=ladders
/// looks at climbing players on a server, on a made-up ladder.
/// </summary>
internal static class LadderChecks
{
    internal static async Task<bool> Run(Node host, WorldSession world, Func<string, double, Task>? capture)
    {
        var player = world.Player!;
        var game = world.Gameplay!;
        int failures = 0;
        void Check(bool ok, string text) { GD.Print($"LADDER {(ok ? "ok  " : "FAIL")} {world.ZoneCode} {text}"); if (!ok) failures++; }
        async Task Tick(int count = 1) { for (int i = 0; i < count; i++) await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame); }
        game.Character.DebugUnkillable = true;
        foreach (var mob in game.Combat.Mobs) mob.AttacksOnSight = false;
        await Tick(5);
        void Go(Vector3 way, bool jump = false)
        {
            world.CameraRig.AddYaw(-world.CameraRig.Yaw);
            player.SetTestInput(new Vector2(way.X, -way.Z), jump);
        }
        async Task Place(Vector3 at) { Go(Vector3.Zero); player.TeleportTo(at + Vector3.Up * .05f); await Tick(12); for (int i = 0; i < 90 && !player.IsOnFloor() && !player.IsSwimming; i++) await Tick(); }
        float Clear(Vector3 a, Vector3 b)
        {
            using var ray = PhysicsRayQueryParameters3D.Create(a, b, player.CollisionMask);
            ray.Exclude = [player.GetRid()];
            var hit = player.GetWorld3D().DirectSpaceState.IntersectRay(ray);
            return hit.Count == 0 ? a.DistanceTo(b) : a.DistanceTo((Vector3)hit["position"]);
        }
        // A step away from the foot, or less where a wall is behind it.
        Vector3 Before(Ladder ladder)
        {
            var chest = ladder.Foot + Vector3.Up;
            var spot = ladder.Foot - ladder.Toward * MathF.Max(.15f, MathF.Min(.9f, Clear(chest, chest - ladder.Toward * 1.5f) - .45f));
            // The ground may slope down to the ladder.
            var above = spot + Vector3.Up * 1.6f;
            return above + Vector3.Down * MathF.Min(1.6f, Clear(above, spot));
        }
        static string Text(Vector3 v) => $"({v.X:F1} {v.Y:F1} {v.Z:F1})";

        Check(player.Ladders.Count > 0, $"has {player.Ladders.Count} ladders");
        foreach (var ladder in player.Ladders)
        {
            void Trace(string way) { if (OS.GetEnvironment("LADDER_TRACE") == "1") GD.Print($"   {way} {ladder.Foot} at {player.GlobalPosition} off the line {(player.GlobalPosition - ladder.At(player.GlobalPosition.Y)).Dot(ladder.Toward):F2} beside {(player.GlobalPosition - ladder.At(player.GlobalPosition.Y)).Dot(ladder.Side):F2} climbs {player.IsClimbing} swims {player.IsSwimming} floor {player.IsOnFloor()} {player.CurrentState}"); }
            string name = $"{ladder.Top.Y - ladder.Foot.Y:F1} m at {Text(ladder.Foot)}";
            float seconds = (ladder.Top.Y - ladder.Foot.Y) / PlayerController.ClimbSpeed + 3f;

            // Up, from a step away.
            await Place(Before(ladder));
            Go(ladder.Toward);
            bool held = false, up = false, fell = false;
            int ticks = 0;
            for (; ticks < seconds * 60 && !up; ticks++)
            {
                await Tick();
                if (ticks % 20 == 0) Trace("up");
                // Out of deep water they swim up first.
                if (ticks == 60 && !held && player.IsSwimming) Go(ladder.Toward, jump: true);
                held |= player.IsClimbing;
                fell |= held && player.CurrentState == AvatarAnimState.Fall;
                up = held && (ladder.Off is { } off ? !player.IsClimbing && player.GlobalPosition.DistanceTo(off) < .5f : player.GlobalPosition.DistanceTo(ladder.Top) < .02f);
            }
            var there = player.GlobalPosition;
            if (ladder.Off != null) { Go(Vector3.Zero); await Tick(30); }
            bool stays = player.GlobalPosition.Y > ladder.Top.Y - .7f && (ladder.Off == null || player.IsOnFloor());
            Check(held && up && !fell && stays, $"up {name} in {ticks / 60f:F1} s{(ladder.Off == null ? ", which leads nowhere" : "")}" + (held && up && !fell && stays ? "" : $": held {held}, at {Text(there)}, then {Text(player.GlobalPosition)}, top {Text(ladder.Top)}, off {ladder.Off}, fell {fell}"));

            // Down again.
            if (ladder.Off is { } from) await Place(from);
            else if (!player.IsClimbing) continue;
            Go(ladder.Off is { } edge ? ((ladder.Top - edge) with { Y = 0f }).Normalized() : -ladder.Toward);
            held = player.IsClimbing;
            bool walked = false;
            bool down = false;
            float lowest = ladder.Foot.Y;
            int health = game.Character.Hp;
            for (ticks = 0; ticks < seconds * 60 && !down; ticks++)
            {
                await Tick();
                if (ticks % 20 == 0) Trace("down");
                held |= player.IsClimbing;
                // The flattest ones can be walked down like a ramp.
                walked |= !held && player.GlobalPosition.DistanceTo(ladder.Foot) < .6f;
                down = held && !player.IsClimbing || walked;
            }
            there = player.GlobalPosition;
            Go(Vector3.Zero);
            await Tick(60);
            bool safe = there.Y - ladder.Foot.Y < 1.5f || player.IsSwimming;
            bool ok = down && safe && player.GlobalPosition.Y > ladder.Foot.Y - 3f && game.Character.Hp >= health;
            Check(ok, $"down {name} in {ticks / 60f:F1} s{(walked ? ", walking" : "")}" + (ok ? "" : $": held {held}, let go {down} at {Text(there)}, then {Text(player.GlobalPosition)}, health {health} to {game.Character.Hp}"));
        }
        if (failures > 0 || player.Ladders.Count == 0) return false;

        // The longest one: hang, look away, let go, and catch it again.
        var longest = player.Ladders.MaxBy(l => l.Top.Y - l.Foot.Y)!;
        await Place(Before(longest));
        Go(longest.Toward);
        for (int i = 0; i < 300 && !(player.IsClimbing && player.GlobalPosition.Y > longest.Foot.Y + 2f); i++)
        {
            await Tick();
            if (i == 60 && player.IsSwimming) Go(longest.Toward, jump: true);
        }
        if (capture != null) await capture($"ladder-{world.ZoneCode}", .2);
        Go(Vector3.Zero);
        await Tick(5);
        float height = player.GlobalPosition.Y;
        await Tick(120);
        Check(player.IsClimbing && MathF.Abs(player.GlobalPosition.Y - height) < .01f && MathF.Abs(Mathf.AngleDifference(player.BodyYaw, longest.Yaw)) < .02f, "hanging still, the body toward the ladder");
        Go(Vector3.Zero, jump: true);
        await Tick(6);
        Check(!player.IsClimbing && player.GlobalPosition.DistanceTo(longest.At(height)) > .05f, "a jump lets go");
        Go(longest.Toward);
        for (int i = 0; i < 40 && !player.IsClimbing; i++) await Tick();
        Check(player.IsClimbing, "and it can be caught again in the air");
        player.TeleportTo(longest.Foot - longest.Toward * .9f);
        Check(!player.IsClimbing, "being moved elsewhere lets go");
        Go(longest.Side);
        await Tick(30);
        Check(!player.IsClimbing, "walking past does not take hold");
        Go(Vector3.Zero);
        return failures == 0;
    }

    internal static async Task Online(WorldSession world, OnlineClient friend, Action<Vector3, AvatarAnimState> move, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        var player = world.Player!;
        var game = world.Gameplay!;
        var foot = player.GlobalPosition;
        var other = game.OtherPlayers.Single();

        // The other one climbs: 3 m/s upward, told ten times a second.
        var theirs = foot + new Vector3(3, 0, 0);
        for (int i = 0; i < 15; i++) { move(theirs + Vector3.Up * (i * .3f), AvatarAnimState.Climb); await wait(.1); }
        check(other.Pose == AvatarAnimState.Climb && other.WorldY > theirs.Y + 2f, $"the other player is seen climbing, {other.WorldY - theirs.Y:F1} m up");
        check(game.Actors.StateOf(other.Id) == AvatarAnimState.Climb, $"with the climbing animation ({game.Actors.StateOf(other.Id)})");
        move(theirs, AvatarAnimState.Idle);
        await until(() => other.Pose == null, "the other to stand", 5);

        // The player climbs, and the other one is told of it.
        var seen = new List<PlayerMove>();
        void Hear(ushort who, PlayerMove at) { lock (seen) seen.Add(at); }
        friend.Moved += Hear;
        var ladder = new Ladder(world.ZoneCode, foot, foot + Vector3.Up * 8f, Vector3.Forward, .5f, null);
        player.Ladders = [ladder];
        world.CameraRig.AddYaw(-world.CameraRig.Yaw);
        player.SetTestInput(Vector2.Down);
        await wait(1.5);
        player.SetTestInput(Vector2.Zero);
        await wait(1);
        friend.Moved -= Hear;
        var climbing = seen.Where(m => m.State == (byte)AvatarAnimState.Climb).ToList();
        check(player.IsClimbing && climbing.Count > 5 && climbing.Max(m => m.Y) > foot.Y + 2f, $"the other player hears of the climb: {climbing.Count} of {seen.Count} places, up to {(climbing.Count == 0 ? 0 : climbing.Max(m => m.Y) - foot.Y):F1} m");
        check(climbing.Count > 0 && MathF.Abs(Mathf.AngleDifference(climbing[^1].Yaw, ladder.Yaw)) < .05f, "facing the ladder");
        player.Ladders = Ladder.In(world.ZoneCode);
        player.TeleportTo(foot);
    }
}
