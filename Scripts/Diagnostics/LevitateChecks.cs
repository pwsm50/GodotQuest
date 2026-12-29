using CampCheck.Game.Characters;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Levitation over made-up ground: flat, stairs, a ledge and a doorway. CAMP_CHECK_FEEL_ONLY=levitate, and
/// CAMP_CHECK_ONLINE_ONLY=levitate for how two players see each other.
/// </summary>
internal static class LevitateChecks
{
    private const string Effect = "check_levitation";
    private static void Lift(WorldSession world, bool on)
    {
        var who = world.Gameplay!.Character;
        if (on) who.AddEffect(new ActiveEffect { Id = Effect, Name = "Levitation", IsLevitating = true });
        else who.RemoveEffect(Effect);
    }

    internal static async Task<bool> Run(Node host, WorldSession world, Func<string, double, Task>? capture)
    {
        bool passed = true;
        void Check(bool ok, string message)
        {
            GD.Print($"LEVITATE {(ok ? "ok" : "FAIL")}: {message}");
            passed &= ok;
        }
        var tree = host.GetTree();
        var player = world.Player!;
        world.Gameplay!.Character.DebugUnkillable = true;
        var stage = new Node3D();
        world.WorldRoot.AddChild(stage);
        var o = player.GlobalPosition + Vector3.Up * 400f;
        void Box(Vector3 middle, Vector3 size)
        {
            var body = new StaticBody3D { CollisionLayer = 1, CollisionMask = 1 };
            body.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = size } });
            body.AddChild(new MeshInstance3D { Mesh = new BoxMesh { Size = size } });
            stage.AddChild(body);
            body.GlobalPosition = o + middle;
        }
        // Along +X: 10 m flat, twelve steps up to 3 m, 6 m flat, a drop of 3 m, and a door that is little higher than the player at x = 30.
        float tall = player.VisualHeightMeters, door = tall + .3f;
        Box(new(16, -.5f, 0), new(60, 1, 12));
        for (int i = 0; i < 12; i++) Box(new(10 + i * .4f + .2f, (i + 1) * .125f, 0), new(.4f, (i + 1) * .25f, 12));
        Box(new(17.8f, 1.5f, 0), new(6, 3, 12));
        Box(new(32, door + 1f, 0), new(1, 2, 12));

        float low = 9, high = 0, fastest = 0, last = 0, lastSpeed = 0, jolt = 0;
        float Feet() => player.VisualPosition.Y - o.Y;
        float Above() => player.HoverMeters + player.Sway;
        float X() => player.GlobalPosition.X - o.X;
        void Fresh() => (low, high, fastest, jolt, last, lastSpeed) = (9, 0, 0, 0, Feet(), float.NaN);
        async Task Frame()
        {
            await host.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            float dt = (float)host.GetProcessDeltaTime();
            float speed = (Feet() - last) / dt;
            if (!float.IsNaN(lastSpeed) && dt < .025f) jolt = MathF.Max(jolt, MathF.Abs(speed - lastSpeed));
            (last, lastSpeed) = (Feet(), speed);
            (low, high, fastest) = (MathF.Min(low, Above()), MathF.Max(high, Above()), MathF.Max(fastest, MathF.Abs(speed)));
        }
        async Task For(double seconds) { for (double t = 0; t < seconds; t += host.GetProcessDeltaTime()) await Frame(); }
        async Task Until(Func<bool> done, double most) { for (double t = 0; t < most && !done(); t += host.GetProcessDeltaTime()) await Frame(); }
        async Task Picture(string name) { if (capture != null) await capture("levitate-" + name, .1); }

        player.TeleportTo(o + Vector3.Up * .1f);
        world.CameraRig.AddYaw(-world.CameraRig.Yaw);
        await For(1);
        Check(Above() == 0f && player.IsGrounded, "without the spell the feet are on the ground");
        Lift(world, true);
        Fresh();
        await For(2);
        Check(Above() is > .85f and < 1.15f, $"the spell lifts them {Above():0.00} m");
        Check(high < 1.35f, $"they come up gently, to {high:0.00} m at most");
        Fresh();
        await For(12);
        Check(low > .88f && high < 1.12f && high - low > .04f, $"they stay there for 12 seconds and sway between {low:0.00} and {high:0.00} m");
        await Picture("standing");

        // Gliding.
        var right = new Vector2(1, 0);
        float from = X();
        player.SetTestInput(right);
        await For(.1);
        float slow = new Vector2(player.Velocity.X, player.Velocity.Z).Length();
        await For(.9);
        float full = new Vector2(player.Velocity.X, player.Velocity.Z).Length();
        player.SetTestInput(Vector2.Zero);
        float let = X();
        await For(1.5);
        Check(slow < full * .7f && full > player.MoveSpeedMetersPerSecond * .97f, $"they glide off: {slow:0.0} m/s after a tenth of a second, {full:0.0} after one");
        Check(X() - let is > .5f and < 1.3f && player.Velocity.Length() < .1f, $"and glide on for {X() - let:0.00} m after the key is let go");

        // Up the stairs.
        Fresh();
        player.SetTestInput(right);
        await Until(() => X() > 12.5f, 6);
        float under = Above();
        player.SetTestInput(Vector2.Zero);
        double risen = 0;
        while (Above() < .85f && risen < 5) { await Frame(); risen += host.GetProcessDeltaTime(); }
        Check(under < .3f, $"running up stairs uses up the height, {under:0.00} m are left");
        Check(risen is > .8 and < 3, $"and whoever stops there is pushed up again in {risen:0.0} seconds");
        await For(1);
        player.SetTestInput(right);
        await Until(() => X() > 16f, 6);
        under = Above();
        player.SetTestInput(Vector2.Zero);
        Check(MathF.Abs(player.GlobalPosition.Y - o.Y - 3f) < .1f, $"they get to the top, now {player.GlobalPosition.Y - o.Y:0.00} m up");
        Check(low >= 0f && high < 1.3f, $"between {low:0.00} and {high:0.00} m above the steps, {under:0.00} m at the last");
        GD.Print($"LEVITATE the speed up or down changes by up to {jolt:0.00} m/s in a frame on the stairs");
        // A single step is no more than a smaller distance for a moment.
        Fresh();
        await For(2);
        Check(fastest < .9f, $"they are pushed up slowly there, at up to {fastest:0.00} m/s");
        Check(Above() is > .85f and < 1.15f, "and a meter above the top");

        // One high step on the way. Whoever floats passes over it without a jerk.
        Box(new(10, -.2f + .4f, 30), new(6, .8f, 6));
        Box(new(3, -.5f, 30), new(20, 1, 6));
        player.TeleportTo(o + new Vector3(1, .1f, 30));
        await For(2.5);
        Fresh();
        player.SetTestInput(right);
        await Until(() => X() > 9f, 4);
        player.SetTestInput(Vector2.Zero);
        Check(MathF.Abs(player.GlobalPosition.Y - o.Y - .6f) < .1f && low < .6f && fastest < 1f && jolt < .5f, $"a step of 0.6 m only comes closer, to {low:0.00} m, while they rise at up to {fastest:0.00} m/s");
        player.TeleportTo(o + new Vector3(17, 3.1f, 0));
        await For(3);

        // Off the ledge.
        Fresh();
        player.SetTestInput(right);
        await Until(() => X() > 21.6f, 3);
        player.SetTestInput(Vector2.Zero);
        double fell = 0;
        while (!player.IsGrounded && fell < 9) { await Frame(); fell += host.GetProcessDeltaTime(); }
        await For(1.5);
        Check(fell is > 2.5 and < 5 && MathF.Abs(player.GlobalPosition.Y - o.Y) < .1f, $"off a ledge of 3 m they drift down for {fell:0.0} seconds");
        Check(low > .4f && fastest < 1.5f && Above() is > .85f and < 1.15f, $"never lower than {low:0.00} m above the floor and no faster than {fastest:0.0} m/s, and end {Above():0.00} m above it");

        // Under the lintel. They drifted a different way each time, so they start from one place.
        player.TeleportTo(o + new Vector3(24, .1f, 0));
        await For(2.5);
        Fresh();
        float poke = -9;
        player.SetTestInput(right);
        for (double t = 0; t < 5 && X() < 35f; t += host.GetProcessDeltaTime())
        {
            await Frame();
            if (MathF.Abs(X() - 32f) < .5f) poke = MathF.Max(poke, Feet() + tall - door);
        }
        player.SetTestInput(Vector2.Zero);
        Check(X() >= 34.9f, $"they fit through a door {door:0.00} m high");
        Check(poke < .05f, $"with the head {-poke:0.00} m below the lintel");
        await For(2);
        Check(Above() is > .85f and < 1.15f, "and rise again behind it");

        // A jump.
        Fresh();
        float top = 0, stood = player.GlobalPosition.Y;
        double air = 0;
        player.SetTestInput(Vector2.Zero, jumpHeld: true, walk: false);
        await For(.1);
        player.SetTestInput(Vector2.Zero);
        while (!player.IsGrounded && air < 9) { await Frame(); air += host.GetProcessDeltaTime(); top = MathF.Max(top, player.GlobalPosition.Y - stood); }
        Check(top is > 1.45f and < 1.7f && air > 1, $"a jump is {top:0.00} m high and lasts {air:0.0} seconds");
        await For(1);

        // Saved places and posture.
        player.SetSitting(true);
        await For(1.5);
        Check(Above() > .85f, "they can sit in the air");
        await Picture("sitting");
        player.SetSitting(false);
        Lift(world, false);
        Fresh();
        await For(2);
        Check(Above() == 0f && fastest < 3f, $"when it ends they sink to the ground at up to {fastest:0.0} m/s");
        player.TeleportTo(o + new Vector3(0, 40, 0));
        await For(.9);
        float falling = player.Velocity.Y;
        Lift(world, true);
        await For(.6);
        Check(falling < -15f && player.Velocity.Y is >= -1.1f and < -.8f, $"the spell catches somebody who falls ({falling:0.0}, then {player.Velocity.Y:0.0} m/s)");
        Lift(world, false);
        // Down a long hill and off a cliff, in debug mode too, where they are more than three times as fast.
        void Ramp(Vector3 top, float degrees, float length)
        {
            var body = new StaticBody3D { CollisionLayer = 1, CollisionMask = 1 };
            body.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new(length, 1, 12) } });
            stage.AddChild(body);
            var turn = new Basis(Vector3.Back, -Mathf.DegToRad(degrees));
            body.GlobalTransform = new Transform3D(turn, o + top + turn * new Vector3(length / 2, -.5f, 0));
        }
        Box(new(0, -.5f, 60), new(20, 1, 12));
        Ramp(new(10, 0, 60), 20, 60);
        Box(new(200, -21.02f, 60), new(300, 1, 12));
        Box(new(0, -.5f, -60), new(20, 1, 12));
        Box(new(150, -20.5f, -60), new(400, 1, 12));
        int hard = 0;
        void Hit(float drop) { if (drop > .5f) hard++; }
        player.Landed += Hit;
        Lift(world, true);
        foreach (bool debug in new[] { false, true })
            foreach (bool cliff in new[] { false, true })
            {
                player.SetDebugMovement(debug, false);
                player.TeleportTo(o + new Vector3(0, .1f, cliff ? -60 : 60));
                await For(2.5);
                Fresh();
                hard = 0;
                float fall = cliff ? 20f : 20.52f, begin = player.GlobalPosition.Y, highest = 0;
                double took = 0;
                player.SetTestInput(right);
                bool Down() => player.IsGrounded && begin - player.GlobalPosition.Y > fall - .1f;
                while (!Down() && took < 40)
                {
                    await Frame();
                    took += host.GetProcessDeltaTime();
                    float ground = cliff ? X() < 10 ? 0 : -20 : X() < 10 ? 0 : MathF.Max(-20.52f, -(X() - 10) * MathF.Tan(Mathf.DegToRad(20)));
                    highest = MathF.Max(highest, Feet() - ground);
                    // Then they stop and come down straight.
                    if (X() > (cliff ? 14 : 100)) player.SetTestInput(Vector2.Zero);
                }
                player.SetTestInput(Vector2.Zero);
                await For(2);
                string where = (cliff ? "off a cliff of 20 m" : "down a hill of 20 m") + (debug ? " in debug mode" : "");
                Check(took is > 15 and < 30 && highest > 8f, $"{where} they float out, up to {highest:0.0} m above the ground, and come down in {took:0} seconds");
                Check(low > .6f && fastest < 1.4f && jolt < .5f && hard == 0 && Above() is > .85f and < 1.15f, $"at no more than {fastest:0.0} m/s and with changes of {jolt:0.00}, unhurt, to {Above():0.00} m above the floor");
            }
        player.SetDebugMovement(false, false);
        player.Landed -= Hit;
        Lift(world, false);
        // Over water, if there is some below the stage that is wide enough.
        float Surface() { for (float y = o.Y; y > o.Y - 400f; y -= .1f) if (player.Water!.Contains(o with { Y = y })) return y; return float.NaN; }
        if (player.Water != null && Surface() is var surface && Enumerable.Range(0, 30).All(i => player.Water.Contains(o + new Vector3(i, surface - o.Y - 1f, 0))))
        {
            stage.QueueFree();
            Lift(world, true);
            player.TeleportTo(o with { Y = surface + 1.5f });
            await For(3);
            Fresh();
            float set = X();
            player.SetTestInput(right);
            await For(4);
            player.SetTestInput(Vector2.Zero);
            Check(!player.IsSwimming && X() - set > 18f, $"they run {X() - set:0} m over water");
            Check(MathF.Abs(player.GlobalPosition.Y - surface) < .25f && low > .85f && high < 1.15f, $"between {low:0.00} and {high:0.00} m above it");
            Lift(world, false);
            await For(2);
            Check(player.IsSwimming, "and fall in when it ends");
        }
        if (GodotObject.IsInstanceValid(stage)) stage.QueueFree();
        player.TeleportTo(o + Vector3.Down * 399.9f);
        return passed;
    }

    /// <summary>What the other player's game hears, and how this one shows somebody who floats.</summary>
    internal static async Task Online(WorldSession world, OnlineClient friend, Func<Vector3, PlayerMove> now, Action<bool, string> check, Func<double, Task> wait)
    {
        var game = world.Gameplay!;
        var player = world.Player!;
        var other = game.OtherPlayers.Single();
        var spot = player.GlobalPosition + new Vector3(3, 0, 0);
        PlayerMove? heard = null;
        void Hear(ushort _, PlayerMove at) => heard = at;
        friend.Moved += Hear;
        async Task Tell(byte hover, int times) { for (int i = 0; i < times; i++) { friend.Move(now(spot) with { Hover = hover }); await wait(.1); } }
        await Tell(0, 10);
        float stood = game.Actors.GetActorCenter(other).Y;
        check(other.Hover == 0f, "the other player stands on the ground");
        await Tell(100, 10);
        float lifted = game.Actors.GetActorCenter(other).Y - stood;
        check(lifted is > .88f and < 1.12f && MathF.Abs(other.WorldY - spot.Y) < .05f, $"another player who levitates is drawn {lifted:0.00} m higher, and is still at the same place for the rules");
        await Tell(0, 10);
        check(MathF.Abs(game.Actors.GetActorCenter(other).Y - stood) < .02f, "and comes down again");
        Lift(world, true);
        await wait(3);
        check(heard is { Hover: > 85 and < 115 } at && MathF.Abs(at.Y - player.GlobalPosition.Y) < .1f, $"the other game hears that the player floats {heard?.HoverMeters:0.00} m up");
        // High in the air both see the same slow way down.
        player.TeleportTo(player.GlobalPosition + Vector3.Up * 5f);
        await wait(1.5);
        var above = heard!.Value;
        await wait(2);
        float pace = (above.Y - heard!.Value.Y) / ((heard.Value.Time - above.Time) / 1000f);
        check(pace is > .7f and < 1.2f && heard.Value.Hover > 85, $"and drifts down at {pace:0.0} m/s");
        await wait(3);
        Lift(world, false);
        await wait(3);
        check(heard is { Hover: 0 }, "and that it is over");
        friend.Moved -= Hear;
    }
}
