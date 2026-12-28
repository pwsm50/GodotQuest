using CampCheck.Game;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Whoever sits, crouches or kneels goes down once and then stays there. Moving while crouched has steps of its own.
/// CAMP_CHECK_FEEL_ONLY=posture for the own character, CAMP_CHECK_ONLINE_ONLY=posture for how another player sees it.
/// Needs a real model of the character's race.
/// </summary>
internal static class PostureChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool passed = true;
        void Check(bool ok, string text) { GD.Print($"POSTURE {(ok ? "ok  " : "FAIL")} {text}"); passed &= ok; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Picture(string name) { if (capture != null) await capture("posture-" + name, 0); }
        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.InputEnabled = false;
        var (spot, _, _) = ShadowmanChecks.Clearing(game, world);
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 60).ToArray()) game.Content.Vanish(other);
        player.TeleportTo(spot);
        await Wait(1.5);
        var rig = NearMobTemplate.FindFirst<Skeleton3D>(player)!;
        var mover = NearMobTemplate.FindFirst<AnimationPlayer>(player)!;
        if (!mover.HasAnimation("p02") || !mover.HasAnimation("l08")) { Check(false, "the character has a real model"); return false; }

        foreach (var (name, clip, down, up) in new (string, string, Action, Action)[]
        {
            ("sitting", "p02", () => player.SetSitting(true), () => player.SetSitting(false)),
            ("crouching", "l08", () => player.SetCrouching(true), () => player.SetCrouching(false)),
            ("kneeling", "p05", () => player.PlayState(AvatarAnimState.Kneel), player.ClearForcedState),
        })
        {
            float stood = Head(rig);
            down();
            await Wait(2.6);
            var (moved, low) = await Watch(game, rig, 3);
            Check(moved < 1 && low < stood * .9f && mover.AssignedAnimation == clip, $"{name} stays down: bones turn {moved:F1} degrees in 3 s, head at {low / stood:P0}, {mover.AssignedAnimation}");
            await Picture(name);
            player.PlayOneShot(AvatarAnimState.Damage);
            await Wait(1.5);
            (moved, low) = await Watch(game, rig, 1);
            Check(moved < 1 && low < stood * .9f, $"and after a blow: {moved:F1} degrees, head at {low / stood:P0}");
            var pops = new BlendChecks.PopMeter(rig);
            up();
            await Wait(1);
            pops.Stop();
            Check(pops.Worst < 15 && Math.Abs(Head(rig) / stood - 1) < .05f && mover.IsPlaying(), $"and gets up again without a jump ({pops.Worst:F1} degrees {pops.Bone}), head at {Head(rig) / stood:P0}");
        }

        player.SetCrouching(true);
        foreach (bool walk in new[] { true, false })
        {
            player.TeleportTo(spot);
            player.SetTestInput(new Vector2(0, 1), walk: walk);
            await Wait(.8);
            var (moved, _) = await Watch(game, rig, 1.2);
            Check(mover.CurrentAnimation == "l06" && moved > 20 && game.MoveNow().State == (byte)AvatarAnimState.Crouch,
                $"{(walk ? "walking" : "running")} while crouched plays {mover.CurrentAnimation} at {mover.SpeedScale:F2}, others hear {(AvatarAnimState)game.MoveNow().State}");
            await Picture("crouched-" + (walk ? "walk" : "run"));
        }
        player.SetTestInput(Vector2.Zero);
        await Wait(1.5);
        var (still, _) = await Watch(game, rig, 1);
        Check(still < 1 && mover.AssignedAnimation == "l08", $"stopping leaves the character crouched ({mover.AssignedAnimation}, {still:F1} degrees)");
        player.SetCrouching(false);
        return passed;
    }

    /// <summary>The other player of a server as this game shows them.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, Func<Vector3, AvatarAnimState, PlayerMove> now, Action<bool, string> check)
    {
        var game = app.World!.Gameplay!;
        var at = app.World.Player!.GlobalPosition + new Vector3(2, 0, 0);
        async Task Stay(AvatarAnimState state, double seconds)
        {
            for (double t = 0; t < seconds; t += .1)
            {
                friend.Move(now(at, state));
                await app.ToSignal(app.GetTree().CreateTimer(.1), SceneTreeTimer.SignalName.Timeout);
            }
        }
        await Stay(AvatarAnimState.Idle, 1.5);
        var other = game.OtherPlayers.Single();
        var (mover, rig) = (game.Actors.Animation(other.Id).Player, NearMobTemplate.FindFirst<Skeleton3D>(game.Actors.BodyOf(other.Id)!)!);
        if (!mover.HasAnimation("p02") || !mover.HasAnimation("l08")) { check(false, "the other player has a real model"); return; }
        foreach (var (state, clip) in new[] { (AvatarAnimState.Sit, "p02"), (AvatarAnimState.Crouch, "l08") })
        {
            float stood = Head(rig);
            await Stay(state, 3);
            var watch = Watch(game, rig, 2);
            await Stay(state, 2.2);
            var (moved, low) = await watch;
            check(moved < 1 && low < stood * .9f && mover.AssignedAnimation == clip, $"another player in {state} stays down: {moved:F1} degrees in 2 s, head at {low / stood:P0}, {mover.AssignedAnimation}");
            if (state == AvatarAnimState.Crouch)
            {
                var clips = new HashSet<string>();
                for (int i = 0; i < 20; i++)
                {
                    at += new Vector3(.2f, 0, 0);
                    await Stay(state, .1);
                    if (i > 7) clips.Add(mover.CurrentAnimation);
                }
                check(clips.SetEquals(["l06"]), $"and walks crouched ({string.Join(", ", clips)})");
                await Stay(state, 1.5);
                check(mover.AssignedAnimation == "l08" && !mover.IsPlaying(), $"and stops crouched ({mover.AssignedAnimation})");
            }
            await Stay(AvatarAnimState.Idle, 1);
            check(Math.Abs(Head(rig) / stood - 1) < .05f && mover.IsPlaying(), $"and gets up, head at {Head(rig) / stood:P0}");
        }
    }

    private static float Head(Skeleton3D rig) => rig.GetBoneGlobalPose(rig.FindBone("he")).Origin.Y;

    /// <summary>The farthest any bone turns away from where it is now, and the highest place of the head.</summary>
    private static async Task<(float Turned, float Head)> Watch(GameplaySession game, Skeleton3D rig, double seconds)
    {
        var start = Enumerable.Range(0, rig.GetBoneCount()).Select(rig.GetBonePoseRotation).ToArray();
        float most = 0, head = 0;
        for (double t = 0; t < seconds; t += game.GetProcessDeltaTime())
        {
            await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            for (int i = 0; i < start.Length; i++) most = Math.Max(most, Mathf.RadToDeg(start[i].Normalized().AngleTo(rig.GetBonePoseRotation(i).Normalized())));
            head = Math.Max(head, Head(rig));
        }
        return (most, head);
    }
}
