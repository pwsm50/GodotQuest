using CampCheck.Game;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Walk and run mixing, swings over moving legs, and no pose jumping between frames. CAMP_CHECK_BLEND_ONLY.</summary>
internal static class BlendChecks
{
    /// <summary>Largest turn of any bone between two frames, beyond what a quick but continuous motion covers.</summary>
    internal sealed class PopMeter
    {
        private readonly Skeleton3D _rig;
        private readonly Quaternion[] _last;
        private ulong _when;
        private bool _fresh = true;
        public float Worst;
        public string Bone = "";
        public Func<string>? Trace;
        /// <summary>Fastest upper arm over at least 30 ms, in degrees a second. A fade that is over too soon shows here.</summary>
        public float ArmSpeed;
        private readonly int[] _arms;
        private readonly Quaternion[] _armFrom = new Quaternion[2];
        private float _armSpan;
        private bool _armReady;

        public PopMeter(Skeleton3D rig)
        {
            _rig = rig;
            _last = new Quaternion[rig.GetBoneCount()];
            _arms = new[] { rig.FindBone("bi_l"), rig.FindBone("bi_r") }.Where(b => b >= 0).ToArray();
            rig.SkeletonUpdated += Sample;
        }

        public void Clear() { Worst = 0; Bone = ""; }
        public void ClearArms() { ArmSpeed = 0; _armReady = false; _armSpan = 1; }
        public void Stop() => _rig.SkeletonUpdated -= Sample;

        private void Sample()
        {
            ulong now = Godot.Time.GetTicksUsec();
            // Clips advance by the engine's frame time, which trails the clock when a frame runs long.
            float step = Math.Max((now - _when) / 1e6f, (float)_rig.GetProcessDeltaTime());
            float allowed = step * 2400f;
            _armSpan += step;
            _when = now;
            for (int i = 0; i < _last.Length; i++)
            {
                var turn = _rig.GetBonePoseRotation(i).Normalized();
                float jump = _fresh ? 0 : Mathf.RadToDeg(turn.AngleTo(_last[i])) - allowed;
                if (jump > 9 && Trace != null) GD.Print($"JUMP {_rig.GetBoneName(i)} {jump:F1} allowed {allowed:F1} " + Trace());
                if (jump > Worst) (Worst, Bone) = (jump, _rig.GetBoneName(i));
                _last[i] = turn;
            }
            _fresh = false;
            if (_armSpan < .03f) return;
            for (int i = 0; i < _arms.Length; i++)
            {
                if (_armReady) ArmSpeed = Math.Max(ArmSpeed, Mathf.RadToDeg(_last[_arms[i]].AngleTo(_armFrom[i])) / _armSpan);
                _armFrom[i] = _last[_arms[i]];
            }
            _armReady = true;
            _armSpan = 0;
        }
    }

    internal static async Task Run(GameplaySession game, WorldSession world, Func<string,double,Task> capture)
    {
        var failures = new List<string>();
        void Check(bool ok, string message)
        {
            GD.Print($"BLEND {(ok ? "ok" : "FAIL")}: {message}");
            if (!ok) failures.Add(message);
        }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Frame() => await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);

        var player = world.Player!;
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        var rig = NearMobTemplate.FindFirst<Skeleton3D>(player.ModelRoot)!;
        var mixer = NearMobTemplate.FindFirst<AnimationPlayer>(player.ModelRoot)!;
        var gait = player.Gait!;
        var shot = player.Shot!;
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        var guide = game.Content.Npcs.Where(n => n.Route?.Points.Count > 3 && n.WorldY < 12).MaxBy(n => n.Route!.Points.Count)!;
        var start = new Vector3(guide.WorldX, guide.WorldY, guide.WorldZ);
        player.TeleportTo(start);
        var camera = new Camera3D { Fov = 40 };
        game.AddChild(camera);
        camera.MakeCurrent();
        Func<(Vector3 Center, Vector3 Side)> look = () => (player.GlobalPosition + Vector3.Up * .95f, player.VisualForward.Cross(Vector3.Up) + player.VisualForward * .5f);
        void Track()
        {
            var (center, side) = look();
            camera.GlobalPosition = center + side * 3.4f + Vector3.Up * .4f;
            camera.LookAt(center);
        }
        game.GetTree().ProcessFrame += Track;
        await Wait(1);

        var pops = new PopMeter(rig) { Trace = () => $"run {gait.Run:F3} base {gait.Base} at {mixer.CurrentAnimationPosition:F3} playing {mixer.CurrentAnimation} x{mixer.SpeedScale:F2} v {player.Velocity.Length():F2}" };
        async Task Smooth(string what, Action change, double seconds)
        {
            pops.Clear();
            change();
            await Wait(seconds);
            Check(pops.Worst < 9, $"{what}: largest jump {pops.Worst:F1} degrees {pops.Bone}");
        }

        void Go(bool walk) => player.SetTestInput(new Vector2(0, 1), walk: walk);
        await Smooth("stand to walk", () => Go(true), .7);
        Check(gait.Run == 0 && player.CurrentState == AvatarAnimState.Walk && mixer.CurrentAnimation == player.ClipFor(AvatarAnimState.Walk), "walking is all walk");
        float middle = 0;
        void Watch() { if (gait.Run is > .3f and < .7f) middle = gait.Run; }
        game.GetTree().ProcessFrame += Watch;
        await Smooth("walk to run", () => Go(false), .7);
        Check(middle > 0 && gait.Run == 1 && mixer.CurrentAnimation == player.ClipFor(AvatarAnimState.Run), "speeding up passes through a mix and ends as all run");
        player.TeleportTo(start);
        await Smooth("run to walk", () => Go(true), .7);
        Check(gait.Run == 0 && mixer.CurrentAnimation == player.ClipFor(AvatarAnimState.Walk), "slowing down ends as all walk");
        game.GetTree().ProcessFrame -= Watch;
        await Smooth("walk to stand", () => player.SetTestInput(Vector2.Zero), .5);
        player.TeleportTo(start);
        await Wait(.3);
        await Smooth("stand to run", () => Go(false), .5);
        await Smooth("run to stand", () => player.SetTestInput(Vector2.Zero), .5);

        // Swings and flinches: arms from the shot, legs from the run.
        float arms = 0, legs = 0;
        void Measure()
        {
            if (shot.Clip == null || shot.UpperWeight < 1) return;
            Compare(rig, mixer.GetAnimation(shot.Clip), shot.Time, bone => shot.IsUpper(bone), ref arms);
            Compare(rig, mixer.GetAnimation(mixer.CurrentAnimation), mixer.CurrentAnimationPosition, bone => !shot.IsUpper(bone), ref legs);
        }
        rig.SkeletonUpdated += Measure;
        foreach (bool walk in new[] { false, true })
        {
            string name = walk ? "walk" : "run";
            player.TeleportTo(start);
            Go(walk);
            await Wait(.7);
            arms = legs = 0;
            await Smooth($"swing at a {name}", () => player.PlayOneShot(AvatarAnimState.Attack), .3);
            Check(player.CurrentState == AvatarAnimState.Attack && shot.LegWeight == 0, $"swinging at a {name} keeps the legs going");
            await capture("blend-swing-" + name, .01);
            while (player.InOneShot) await Frame();
            Check(arms < 1 && legs < 1.5f, $"swing at a {name}: arms {arms:F2} degrees off the swing, legs {legs:F2} off the {name}");
            await Smooth($"after the swing at a {name}", () => { }, .3);
        }
        rig.SkeletonUpdated -= Measure;
        player.SetTestInput(Vector2.Zero);
        await Wait(.4);
        await Smooth("standing swing", () => player.PlayOneShot(AvatarAnimState.Attack), .3);
        Check(shot.LegWeight == 1, "a standing swing uses the whole body");
        await capture("blend-swing-stand", .01);
        await Smooth("swing cut off by another", () => player.PlayOneShot(AvatarAnimState.Attack), .2);
        await Smooth("setting off mid swing", () => Go(false), .3);
        player.SetTestInput(Vector2.Zero);
        while (player.InOneShot) await Frame();
        await Smooth("standing flinch", () => player.PlayOneShot(AvatarAnimState.Damage), .8);
        await Smooth("jump", () => player.SetTestInput(Vector2.Zero, jumpHeld: true), .3);
        await Smooth("landing", () => player.SetTestInput(Vector2.Zero), 1);
        await Smooth("a long fall that repeats", () => player.TeleportTo(player.GlobalPosition + Vector3.Up * 60f), 2.4);
        Check(player.CurrentState == AvatarAnimState.Fall && mixer.IsPlaying(), "still falling, and still moving");
        await Smooth("landing after a long fall", () => { }, 1.5);
        // How long the falling pose stays in the picture after touching down.
        float landed = -1, settled = -1;
        void Settle()
        {
            if (!player.IsGrounded || player.CurrentState == AvatarAnimState.Fall) return;
            landed += landed < 0 ? 1 : (float)rig.GetProcessDeltaTime();
            float off = 0;
            Compare(rig, mixer.GetAnimation(mixer.CurrentAnimation), mixer.CurrentAnimationPosition, _ => true, ref off);
            if (off > 8) settled = -1; else if (settled < 0) settled = landed;
        }
        foreach (string way in new[] { "standing", "walking", "running" })
        {
            player.TeleportTo(start);
            await Wait(.4);
            if (way == "standing") player.SetTestInput(Vector2.Zero); else Go(way == "walking");
            pops.Clear();
            player.TeleportTo(start + Vector3.Up * 6f);
            for (int i = 0; i < 900 && player.CurrentState != AvatarAnimState.Fall; i++) await Frame();
            landed = settled = -1;
            rig.SkeletonUpdated += Settle;
            for (int i = 0; i < 900 && !player.IsGrounded; i++) await Frame();
            await Wait(.7);
            rig.SkeletonUpdated -= Settle;
            Check(settled is >= .08f and < .17f && pops.Worst < 9, $"landing {way}: the falling pose is gone after {settled:F2} s, largest jump {pops.Worst:F1} degrees {pops.Bone}");
        }
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(start);
        await Wait(.4);
        foreach (bool walk in new[] { true, false })
        {
            string name = walk ? "walk" : "run";
            player.TeleportTo(start);
            Go(walk);
            await Wait(.6);
            await Smooth($"jump at a {name}", () => player.SetTestInput(new Vector2(0, 1), jumpHeld: true, walk: walk), .1);
            pops.Clear();
            Go(walk);
            for (int i = 0; i < 400 && !player.IsOnFloor(); i++) await Frame();
            pops.ClearArms();
            await Wait(.35);
            Check(player.CurrentState == (walk ? AvatarAnimState.Walk : AvatarAnimState.Run) && pops.Worst < 9 && pops.ArmSpeed < 1000,
                $"landing at a {name}: largest jump {pops.Worst:F1} degrees {pops.Bone}, arms swing back at up to {pops.ArmSpeed:F0} degrees a second");
        }
        player.SetTestInput(Vector2.Zero);
        await Wait(.4);
        await Smooth("sit", () => player.SetSitting(true), .6);
        await Smooth("stand up", () => player.SetSitting(false), .6);
        await Smooth("cast", () => player.PlayState(AvatarAnimState.Cast), .6);
        await Smooth("stop casting", player.ClearForcedState, .6);
        await capture("blend-stand", .01);
        pops.Stop();

        // Mobs. The orc has to swing with its legs still running; the wolf uses its whole body.
        foreach (string model in new[] { "orc", "ske", "dwf", "wol" })
        {
            var foe = CombatFeelChecks.Spawn(game, player.GlobalPosition + player.VisualForward * 14f, model, aggro: 0);
            await Wait(.2);
            var (body, mover, _) = game.Actors.Animation(foe.Id);
            if (body == null) { Check(false, model + " has a skeleton"); continue; }
            look = () => (new Vector3(foe.WorldX, foe.WorldY + .95f, foe.WorldZ), player.VisualForward.Cross(Vector3.Up));
            var meter = new PopMeter(body) { Trace = () => $"{model} {mover.CurrentAnimation} at {mover.CurrentAnimationPosition:F3} x{mover.SpeedScale:F2}" };
            float along = 0;
            var from = new Vector3(foe.WorldX, foe.WorldY, foe.WorldZ);
            float speed = 0;
            void Drive()
            {
                along += speed * (float)game.GetProcessDeltaTime();
                foe.WorldX = from.X - player.VisualForward.X * along;
                foe.WorldZ = from.Z - player.VisualForward.Z * along;
            }
            game.GetTree().ProcessFrame += Drive;
            foreach (var (step, pace) in new[] { ("walks", PlayerController.WalkSpeed), ("breaks into a run", PlayerController.RunSpeed) })
            {
                speed = pace;
                meter.Clear();
                await Wait(.6);
                Check(meter.Worst < 9, $"{model} {step}: largest jump {meter.Worst:F1} degrees {meter.Bone}");
            }
            string moving = mover.CurrentAnimation;
            meter.Clear();
            bool swung = game.Actors.PlayOneShot(foe.Id, AvatarAnimState.Attack);
            await Wait(.25);
            var layer = game.Actors.Animation(foe.Id).Shot;
            await capture("blend-mob-" + model, .01);
            bool split = model != "wol";
            Check(swung && (layer != null) == split && (mover.CurrentAnimation == moving) == split,
                $"{model} swings {(split ? "over its running legs" : "with its whole body")}, jump {meter.Worst:F1}");
            Check(meter.Worst < 12, $"{model} swing starts smoothly ({meter.Worst:F1} {meter.Bone})");
            speed = 0;
            await Wait(1.5);
            Check(layer == null || !layer.Active, $"{model} drops the swing afterwards");
            game.GetTree().ProcessFrame -= Drive;
            meter.Stop();
            if (split && mover.GetAnimation("l01") is { } l1 && mover.GetAnimation("l02") is { } l2)
                GD.Print($"BLEND {model}: run leads walk by {GaitBlend.LeadOf(body, l1, l2):F2} of a cycle");
        }
        game.GetTree().ProcessFrame -= Track;
        GD.Print($"BLEND {(failures.Count == 0 ? "passed" : "failed: " + failures.Count)}");
        if (failures.Count > 0) throw new InvalidOperationException(string.Join("; ", failures));
    }

    private static void Compare(Skeleton3D rig, Animation clip, double time, Func<int,bool> include, ref float worst)
    {
        for (int t = 0; t < clip.GetTrackCount(); t++)
        {
            if (clip.TrackGetType(t) != Animation.TrackType.Rotation3D) continue;
            int bone = rig.FindBone(clip.TrackGetPath(t).GetSubName(0));
            if (bone < 0 || !include(bone)) continue;
            worst = Math.Max(worst, Mathf.RadToDeg(rig.GetBonePoseRotation(bone).Normalized().AngleTo(clip.RotationTrackInterpolate(t, time).Normalized())));
        }
    }
}
