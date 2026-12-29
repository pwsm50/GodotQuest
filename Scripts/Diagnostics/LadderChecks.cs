using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Climbs every ladder of a zone from its foot and back down from its top, with the same input as the keys give, then up again with the real keys: plain, with the debug tools on and levitating. It also tries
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
        async Task Press(Key key, bool down) { Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = down }); Input.FlushBufferedEvents(); await Tick(); }

        // Flat ones are run up and down with the W key, like a hill.
        foreach (var ramp in player.Ladders.Where(l => l.IsRamp))
        {
            string name = $"the flat ladder at {Text(ramp.Foot)}, {ramp.Top.Y - ramp.Foot.Y:F1} m";
            async Task<(bool There, float Climbed, float Fell, float Seconds)> Run(Vector3 from, Vector3 way, Func<bool> there)
            {
                await Place(from);
                player.ClearTestInput();
                player.InputEnabled = true;
                player.SetFacingYaw(MathF.Atan2(way.X, way.Z));
                await Press(Key.W, true);
                float climbed = 0f, fell = 0f, last = player.GlobalPosition.Y;
                int ticks = 0;
                for (; ticks < 300 && !there(); ticks++)
                {
                    await Tick();
                    float rise = player.GlobalPosition.Y - last;
                    if (player.IsClimbing) climbed += MathF.Abs(rise);
                    else if (player.CurrentState == AvatarAnimState.Fall) fell -= rise;
                    last = player.GlobalPosition.Y;
                }
                await Press(Key.W, false);
                return (there(), climbed, fell, ticks / 60f);
            }
            var up = await Run(Before(ramp), ramp.Toward, () => player.GlobalPosition.Y > ramp.Off!.Value.Y - .3f && (player.GlobalPosition - ramp.Top).Dot(ramp.Toward) > .3f && player.IsOnFloor());
            // An ogre does not fit through the hatches of Ak'Anon and climbs the last bit.
            Check(up.There && up.Climbed < .6f, $"runs up {name} in {up.Seconds:F1} s, climbing {up.Climbed:F1} m of it, at {Text(player.GlobalPosition)}");
            int health = game.Character.Hp;
            var down = await Run(ramp.Top + ramp.Toward * .45f, -ramp.Toward, () => player.GlobalPosition.Y < ramp.Foot.Y + .5f);
            Check(down.There && down.Climbed == 0f && down.Fell < .5f && game.Character.Hp >= health, $"runs down {name} in {down.Seconds:F1} s, falling {down.Fell:F1} m, at {Text(player.GlobalPosition)}");
        }
        var steep = player.Ladders.Where(l => !l.IsRamp).ToList();

        foreach (var ladder in steep)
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
        if (steep.Count == 0) return false;

        // Again with the real W and Space keys, the way people play: plain, with the debug tools on, and levitating.
        foreach (string way in new[] { "plain", "debug", "levitating" })
        {
            player.SetDebugMovement(way == "debug", false);
            player.DebugSpeed = 10f;
            if (way == "levitating") game.Character.AddEffect(new() { Id = "test:levitation", Name = "Levitation", IsLevitating = true });
            foreach (var ladder in steep)
            {
                await Place(Before(ladder));
                player.ClearTestInput();
                player.InputEnabled = true;
                player.SetFacingYaw(ladder.Yaw);
                bool swims = player.IsSwimming;
                if (swims)
                {
                    await Press(Key.Space, true);
                    await Tick(180);
                    await Press(Key.Space, false);
                }
                float from = player.GlobalPosition.Y;
                // A stump in Povar ends where a swimmer floats.
                if (ladder.Off == null && ladder.Top.Y - from < .5f) continue;
                await Press(Key.W, true);
                bool held = false, up = false;
                int ticks = 0;
                for (; ticks < ((ladder.Top.Y - ladder.Foot.Y) / PlayerController.ClimbSpeed + 4f) * 60 && !up; ticks++)
                {
                    await Tick();
                    held |= player.IsClimbing;
                    up = held && player.GlobalPosition.Y > ladder.Top.Y - (ladder.Off == null ? .05f : .7f) && (ladder.Off == null || !player.IsClimbing);
                }
                await Press(Key.W, false);
                Check(up, $"up with the keys, {way}{(swims ? $", swimming, from {from - ladder.Foot.Y:F1} m above its foot" : "")}, at {Text(ladder.Foot)} in {ticks / 60f:F1} s" + (up ? "" : $": held {held}, at {Text(player.GlobalPosition)}, swims {player.IsSwimming}, facing {player.FacingYaw:F1} of {ladder.Yaw:F1}"));
            }
        }
        // Space twice still flies with the debug tools, also from a ladder, and no ladder holds a flyer.
        var climbed = steep.MaxBy(l => l.Top.Y - l.Foot.Y)!;
        game.Character.RemoveEffect("test:levitation");
        player.SetDebugMovement(true, false);
        await Place(climbed.At(climbed.Foot.Y + 2f) - climbed.Toward * .3f);
        player.ClearTestInput();
        player.SetFacingYaw(climbed.Yaw);
        await Press(Key.Space, true);
        await Press(Key.W, true);
        await Tick(20);
        Check(player.IsClimbing, "swimming or jumping up against it catches it");
        await Press(Key.Space, false);
        for (int i = 0; i < 2; i++) { await Press(Key.Space, true); await Tick(3); await Press(Key.Space, false); await Tick(3); }
        await Tick(30);
        Check(player.Flying && !player.IsClimbing, "two jumps fly away from it with the debug tools");
        await Press(Key.W, false);
        player.SetDebugMovement(false, false);
        await Tick(5);
        if (failures > 0) return false;

        // The longest one: hang, look away, let go, and catch it again.
        var longest = steep.MaxBy(l => l.Top.Y - l.Foot.Y)!;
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

        // The player climbs with the W key, also with the debug tools that a host may allow, and the other one is told of it.
        var ladder = new Ladder(world.ZoneCode, foot, foot + Vector3.Up * 8f, Vector3.Forward, .5f, null);
        player.Ladders = [ladder];
        void Press(bool down) { Input.ParseInputEvent(new InputEventKey { Keycode = Key.W, PhysicalKeycode = Key.W, Pressed = down }); Input.FlushBufferedEvents(); }
        foreach (bool debug in new[] { false, true })
        {
            player.TeleportTo(foot);
            player.SetDebugMovement(debug, false);
            await wait(.5);
            var seen = new List<PlayerMove>();
            void Hear(ushort who, PlayerMove at) { lock (seen) seen.Add(at); }
            friend.Moved += Hear;
            player.ClearTestInput();
            player.SetFacingYaw(ladder.Yaw);
            Press(true);
            await wait(1.5);
            Press(false);
            await wait(1);
            friend.Moved -= Hear;
            string how = debug ? " with the debug tools" : "";
            var climbing = seen.Where(m => m.State == (byte)AvatarAnimState.Climb).ToList();
            check(player.IsClimbing && climbing.Count > 5 && climbing.Max(m => m.Y) > foot.Y + 2f, $"the other player hears of the climb{how}: {climbing.Count} of {seen.Count} places, up to {(climbing.Count == 0 ? 0 : climbing.Max(m => m.Y) - foot.Y):F1} m");
            check(climbing.Count > 0 && MathF.Abs(Mathf.AngleDifference(climbing[^1].Yaw, ladder.Yaw)) < .05f, "facing the ladder" + how);
        }
        player.SetDebugMovement(false, false);
        player.Ladders = Ladder.In(world.ZoneCode);
        player.TeleportTo(foot);
    }
}
