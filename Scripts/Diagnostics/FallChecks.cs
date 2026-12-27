using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// A long fall: how fast it gets, whether the clip keeps repeating without a hitch, and how much the character shakes on
/// screen. Then the falling clip of every playable race. CAMP_CHECK_FEEL_ONLY=fall. Take the shaking with a display.
/// </summary>
internal static class FallChecks
{
    private static readonly string[] Races =
        "hum,huf,bam,baf,erm,erf,elm,elf,him,hif,dam,daf,ham,haf,dwm,dwf,trm,trf,ogm,ogf,hom,hof,gnm,gnf".Split(',');

    internal static async Task<bool> Run(Node host, WorldSession world, Func<string, double, Task>? capture)
    {
        bool passed = true;
        void Check(bool ok, string message)
        {
            GD.Print($"FALL {(ok ? "ok" : "FAIL")}: {message}");
            passed &= ok;
        }
        var tree = host.GetTree();
        var player = world.Player!;
        var rig = NearMobTemplate.FindFirst<Skeleton3D>(player.ModelRoot)!;
        var mixer = NearMobTemplate.FindFirst<AnimationPlayer>(player.ModelRoot)!;
        var ground = player.GlobalPosition;
        player.SetTestInput(Vector2.Zero);

        var frames = new List<(double Time, float Screen, float View, float Speed)>();
        double clock = 0;
        int stillFrames = 0, repeats = 0;
        double still = 0, longestStill = 0, clipBefore = 0;
        var bones = new Quaternion[rig.GetBoneCount()];
        void Sample()
        {
            if (player.CurrentState != AvatarAnimState.Fall) return;
            float most = 0;
            for (int i = 0; i < bones.Length; i++)
            {
                var turn = rig.GetBonePoseRotation(i).Normalized();
                most = Math.Max(most, Mathf.RadToDeg(turn.AngleTo(bones[i])));
                bones[i] = turn;
            }
            double at = mixer.CurrentAnimationPosition;
            if (at < clipBefore) repeats++;
            clipBefore = at;
            double step = host.GetProcessDeltaTime();
            still = step > 0 && most / step < 25 ? still + step : 0;
            if (still > 0) stillFrames++;
            longestStill = Math.Max(longestStill, still);
        }
        var camera = world.CameraRig.Camera;
        // Runs after everything else has moved for the frame.
        void Frame()
        {
            clock += host.GetProcessDeltaTime();
            if (player.IsGrounded) return;
            frames.Add((clock, camera.UnprojectPosition(player.ModelRoot.GlobalPosition).Y, camera.GlobalPosition.Y, -player.Velocity.Y));
        }
        rig.SkeletonUpdated += Sample;
        // From Kelethin's height, then a long way.
        foreach (float height in new[] { 25f, 180f })
        {
            frames.Clear();
            player.TeleportTo(ground + Vector3.Up * height);
            await host.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
            await host.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
            RenderingServer.Singleton.FramePreDraw += Frame;
            double began = Time.GetTicksMsec();
            while (!player.IsGrounded && Time.GetTicksMsec() - began < 20000) await host.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            RenderingServer.Singleton.FramePreDraw -= Frame;
            double seconds = (Time.GetTicksMsec() - began) / 1000;
            float fastest = frames.Count == 0 ? 0 : frames.Max(f => f.Speed);
            GD.Print($"FALL from {height} m: {seconds:F2} s, fastest {fastest:F1} m/s, {frames.Count / seconds:F0} frames a second, back {player.GlobalPosition.Y - ground.Y:F2} m off the start");
            // How far each frame lies from the line between its neighbours. A smooth fall has next to nothing.
            var (screen, view) = (new List<float>(), new List<float>());
            for (int i = 1; i + 1 < frames.Count; i++)
            {
                if (frames[i].Time - frames[0].Time < .5) continue; // The camera is still catching up with the teleport.
                double part = (frames[i].Time - frames[i - 1].Time) / Math.Max(1e-9, frames[i + 1].Time - frames[i - 1].Time);
                screen.Add(MathF.Abs(frames[i].Screen - Mathf.Lerp(frames[i - 1].Screen, frames[i + 1].Screen, (float)part)));
                view.Add(MathF.Abs(frames[i].View - Mathf.Lerp(frames[i - 1].View, frames[i + 1].View, (float)part)));
            }
            int worst = screen.Count == 0 ? 0 : screen.IndexOf(screen.Max()) + frames.Count - 1 - screen.Count;
            if (screen.Count == 0) { GD.Print("FALL shaking needs a display"); continue; }
            GD.Print($"FALL shaking on screen: {screen.Average():F2} pixels on average, {screen.Max():F2} at most, {frames[^1].Time - frames[worst].Time:F2} s before landing in a frame of {(frames[worst + 1].Time - frames[worst].Time) * 1000:F0} ms; the view itself {view.Average() * 100:F2} cm on average, {view.Max() * 100:F2} at most");
            if (height > 100) Check(screen.Average() < 1f, $"the character holds still on screen ({screen.Average():F2} pixels)");
        }
        rig.SkeletonUpdated -= Sample;
        Check(repeats >= 3, $"the falling clip repeated {repeats} times");
        Check(longestStill < .05, $"the longest pause in it is {longestStill * 1000:F0} ms");
        if (capture != null)
        {
            player.TeleportTo(ground + Vector3.Up * 60);
            await capture("fall", 1.2);
        }
        player.TeleportTo(ground);

        foreach (string code in Races)
        {
            if (EqRaceModels.Resolve(world.AssetsRoot, code) is not { } info) { Check(false, code + " has no model"); continue; }
            var look = NearMobTemplate.LoadRace(info, code, 1.8f, world.AssetsRoot, 0, _ => { });
            var clips = NearMobTemplate.FindFirst<AnimationPlayer>(look.Template)!;
            string? fall = NearMobTemplate.PickClip(clips, AvatarAnimState.Fall, out double length);
            if (fall == null) { Check(false, code + " has no falling clip"); look.Template.Free(); continue; }
            var clip = clips.GetAnimation(fall);
            // Average turn a second in each 30th of a second, all the way around the loop.
            float slowest = float.MaxValue, seam = 0, total = 0;
            const double tick = 1 / 30.0;
            var tracks = Enumerable.Range(0, clip.GetTrackCount()).Where(t => clip.TrackGetType(t) == Animation.TrackType.Rotation3D && clip.TrackGetKeyCount(t) > 2).ToArray();
            int parts = (int)Math.Ceiling(length / tick);
            for (int i = 0; i < parts; i++)
            {
                float turned = tracks.Average(t => Mathf.RadToDeg(clip.RotationTrackInterpolate(t, i * tick % length).Normalized()
                    .AngleTo(clip.RotationTrackInterpolate(t, (i + 1) * tick % length).Normalized()))) / (float)tick;
                slowest = Math.Min(slowest, turned);
                total += turned / parts;
            }
            foreach (int t in tracks)
                seam = Math.Max(seam, Mathf.RadToDeg(clip.RotationTrackInterpolate(t, length - 1e-4).Normalized().AngleTo(clip.RotationTrackInterpolate(t, 0).Normalized())));
            Check(clip.LoopMode == Animation.LoopModeEnum.Linear && seam < 3 && slowest > total * .25f,
                $"{code} repeats every {length:F2} s, {seam:F1} degrees apart at the join, slowest part {slowest / total:P0} of the usual pace");
            look.Template.Free();
        }
        GD.Print($"FALL {(passed ? "passed" : "failed")}");
        return passed;
    }
}
