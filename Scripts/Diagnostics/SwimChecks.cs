using CampCheck.Game;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The body in water: its tilt, the idle swim and the blends. CAMP_CHECK_FEEL_ONLY=swimpose, or swimraces for every playable model.</summary>
internal static class SwimChecks
{
    private static readonly string[] Races =
        "hum,huf,bam,baf,erm,erf,elm,elf,him,hif,dam,daf,ham,haf,dwm,dwf,trm,trf,ogm,ogf,hom,hof,gnm,gnf".Split(',');

    internal static async Task<bool> Models(Node host, WorldSession world, Func<string, double, Task>? capture)
    {
        bool passed = true;
        var at = world.Player!.GlobalPosition + Vector3.Up * 30;
        var camera = new Camera3D { Fov = 50 };
        host.AddChild(camera);
        camera.MakeCurrent();
        foreach (string code in Races)
        {
            if (EqRaceModels.Resolve(world.AssetsRoot, code) is not { } info) { GD.Print($"SWIM FAIL: {code} has no model"); passed = false; continue; }
            var look = NearMobTemplate.LoadRace(info, code, 1.8f, world.AssetsRoot, 0, _ => { });
            var player = NearMobTemplate.FindFirst<AnimationPlayer>(look.Template)!;
            var clock = System.Diagnostics.Stopwatch.StartNew();
            look.FitStandingPose(world.Player.ModelRoot, _ => { });
            double fit = clock.Elapsed.TotalMilliseconds;
            var shape = SwimShape.Of(look);
            GD.Print($"SWIM {code} {shape} in {clock.Elapsed.TotalMilliseconds - fit:F0} ms after {fit:F0} for standing");
            var stand = NearMobTemplate.SkinBounds(look.Template, look.AnimationName)!.Value;
            foreach (string clip in new[] { "p06", "l09" })
            {
                if (!player.HasAnimation(clip)) { GD.Print($"SWIM FAIL: {code} has no {clip}"); passed = false; continue; }
                var anim = player.GetAnimation(clip);
                string text = $"SWIM {code} {clip} {anim.Length:F2}s:";
                for (int i = 0; i < 3; i++)
                {
                    var b = NearMobTemplate.SkinBounds(look.Template, clip, anim.Length * i / 3)!.Value;
                    float h = stand.Size.Y;
                    text += $" y {(b.Position.Y - stand.Position.Y) / h:F2}..{(b.End.Y - stand.Position.Y) / h:F2} x {b.Position.X / h:F2}..{b.End.X / h:F2};";
                }
                GD.Print(text);
            }
            if (capture != null && code is "hum" or "elf" or "ogm" or "gnf")
            {
                var shown = new List<Node3D>();
                int n = 0;
                float size = 1.8f / stand.Size.Y;
                foreach (var (clip, part) in new[] { (look.AnimationName!, 0.0), ("p06", 0), ("p06", .5), ("l09", 0), ("l09", .5) })
                {
                    var root = new Node3D { Scale = Vector3.One * size, Position = at + Vector3.Right * 2.2f * n++ };
                    var copy = look.Copy();
                    root.AddChild(copy);
                    host.AddChild(root);
                    var mixer = NearMobTemplate.FindFirst<AnimationPlayer>(copy)!;
                    mixer.Play(clip);
                    mixer.Seek(mixer.GetAnimation(clip).Length * part, true);
                    mixer.SpeedScale = 0;
                    shown.Add(root);
                }
                camera.GlobalPosition = at + new Vector3(4.4f, 1, 9);
                camera.LookAt(at + new Vector3(4.4f, .9f, 0));
                await capture!("swim-model-" + code, .3);
                foreach (var s in shown) s.Free();
            }
            look.Template.Free();
        }
        return passed;
    }

    /// <summary>The player in deep water: every direction, stopping, surfacing and climbing out, then another player beside them.</summary>
    internal static async Task<bool> Pose(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool passed = true;
        void Check(bool ok, string text) { GD.Print($"SWIM {(ok ? "ok" : "FAIL")}: {text}"); passed &= ok; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var player = world.Player!;
        var (bed, surface) = CombatFeelChecks.DeepWater(world);
        game.Character.DebugUnkillable = true;
        if (Enum.TryParse(OS.GetEnvironment("CAMP_CHECK_SWIM_AS"), out Game.Characters.RaceId race))
        {
            var info = EqRaceModels.Resolve(world.AssetsRoot, Game.Characters.ClassicCharacterData.GetRace(race).ModelCode(Game.Characters.GenderId.Female))!;
            player.ShowIllusion(NearMobTemplate.LoadRace(info, info.Code, 1.8f, world.AssetsRoot, 0, _ => { }), Game.Characters.ClassicHeights.GetHeightFeet(race));
        }
        string tag = OS.GetEnvironment("CAMP_CHECK_SWIM_AS") is { Length: > 0 } name ? name : "male";
        float tread = Mathf.RadToDeg(SwimPitchAtRest());
        float SwimPitchAtRest() => player.TreadPitch;
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        var camera = new Camera3D { Fov = 45, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        void Track()
        {
            var middle = player.VisualPosition + Vector3.Up * player.VisualHeightMeters * .5f;
            camera.GlobalPosition = middle + world.CameraRig.Camera.GlobalBasis.X * player.VisualHeightMeters * 2.4f + Vector3.Up * .25f;
            camera.LookAt(middle);
        }
        game.GetTree().ProcessFrame += Track;

        // The body must never turn faster than a quick lean, nor jump.
        float last = 0, lastRate = 0, step = 0, fastest = 0, lowest = 99, highest = -99, slide = 0;
        Vector3 lastAt = default;
        bool fresh = true;
        bool jumped = false;
        void Watch()
        {
            jumped |= player.CurrentState == AvatarAnimState.Jump;
            // This runs before the frame moves anything, so the change seen now took the frame before.
            float dt = step, pitch = Mathf.RadToDeg(player.SwimPitch);
            var at = player.ModelRoot.Position;
            if (!fresh && dt > 0) { lastRate = MathF.Abs(pitch - last) / dt; fastest = MathF.Max(fastest, lastRate); slide = MathF.Max(slide, (at - lastAt).Length() / dt); }
            step = (float)game.GetProcessDeltaTime();
            (last, lastAt, fresh, lowest, highest) = (pitch, at, false, MathF.Min(lowest, pitch), MathF.Max(highest, pitch));
        }
        game.GetTree().ProcessFrame += Watch;
        void Clear() => (fastest, lowest, highest, slide) = (0, 99, -99, 0);

        float speed = game.Character.RunSpeedMetersPerSecond;
        async Task Go(string what, Vector2 move, bool up, bool down, float expected, AvatarAnimState state, float from = .5f)
        {
            player.SetTestInput(Vector2.Zero);
            player.TeleportTo(new Vector3(bed.X, Mathf.Lerp(bed.Y, surface, from), bed.Z));
            await Wait(.9);
            Clear();
            player.SetTestInput(move, up, down);
            await Wait(.8);
            float pitch = Mathf.RadToDeg(player.SwimPitch);
            Check(MathF.Abs(pitch - expected) < 6 && player.CurrentState == state, $"{what}: tipped {pitch:F0} degrees, wanted {expected:F0}, {player.CurrentState}");
            Check(fastest < 1100 && MathF.Abs(player.ModelRoot.Rotation.X) < .01f, $"{what}: turns at most {fastest:F0} degrees a second and never rolls");
            if (capture != null) await capture($"swim-{tag}-{what.Replace(' ', '-')}", .01);
        }
        await Go("treading", Vector2.Zero, false, false, tread, AvatarAnimState.SwimIdle);
        await Go("forward", new(0, 1), false, false, 0, AvatarAnimState.Swim);
        await Go("forward and down", new(0, 1), false, true, -45, AvatarAnimState.Swim, .8f);
        await Go("forward and up", new(0, 1), true, false, 45, AvatarAnimState.Swim, .2f);
        await Go("straight down", Vector2.Zero, false, true, -83, AvatarAnimState.Swim, .8f);
        await Go("straight up", Vector2.Zero, true, false, 83, AvatarAnimState.Swim, .2f);

        // Direction by direction with the facing kept, as the keys of the player do.
        foreach (var (velocity, wanted, what) in new[]
        {
            (new Vector3(0, 0, -3), 0f, "backward"), (new Vector3(3, 0, 0), 0f, "sideways"), (new Vector3(0, -3, -3), -45f, "backward and down"),
            (new Vector3(0, -3, 0), -83f, "straight down"), (new Vector3(-.01f, -3, -.01f), -83f, "almost straight down"),
        })
            Check(MathF.Abs(Mathf.RadToDeg(SwimTilt.Slope(velocity)) - wanted) < 1, $"{what} slopes {Mathf.RadToDeg(SwimTilt.Slope(velocity)):F0} degrees");

        // From diving to treading.
        player.SetTestInput(new(0, 1), false, true);
        await Wait(.6);
        Clear();
        player.SetTestInput(Vector2.Zero);
        await Wait(.9);
        Check(fastest < 1300 && lowest > -90 && highest < tread + 3 && MathF.Abs(Mathf.RadToDeg(player.SwimPitch) - tread) < 2, $"stops from {lowest:F0} to {Mathf.RadToDeg(player.SwimPitch):F0} degrees at {fastest:F0} a second, sliding {slide:F1} m/s");

        // No joint may jump in any of the blends: treading, swimming, diving, and standing on the shore.
        var (beach, along) = CombatFeelChecks.Shallows(world);
        // Run with --fixed-fps 60, or a busy computer makes its own jumps.
        var rig = NearMobTemplate.FindFirst<Skeleton3D>(player.ModelRoot)!;
        var turns = new Quaternion[rig.GetBoneCount()];
        float worst = 0;
        string where = "";
        void Joints()
        {
            float share = Math.Max(1f, (float)rig.GetProcessDeltaTime() * 60f);
            for (int i = 0; i < turns.Length; i++)
            {
                var turn = rig.GetBonePoseRotation(i).Normalized();
                float by = Mathf.RadToDeg(turn.AngleTo(turns[i])) / share;
                turns[i] = turn;
                if (by > worst) (worst, where) = (by, $"{rig.GetBoneName(i)} in {player.CurrentState}");
            }
        }
        rig.SkeletonUpdated += Joints;
        await Wait(.1);
        async Task Settled(string what)
        {
            await Wait(.6);
            Check(worst < 25, $"{what}: a joint turns {worst:F1} degrees at most in a frame, {where}");
            worst = 0;
        }
        async Task Smooth(string what, Vector2 move, bool up, bool down)
        {
            worst = 0;
            player.SetTestInput(move, up, down);
            await Settled(what);
        }
        await Smooth("treading to swimming", new(0, 1), false, false);
        await Settled("the stroke itself");
        await Smooth("swimming to diving", new(0, 1), false, true);
        await Smooth("diving to treading", Vector2.Zero, false, false);
        worst = 0;
        jumped = false;
        player.TeleportTo(beach + Vector3.Up * .05f);
        await Settled("treading to standing");
        world.CameraRig.AddYaw(MathF.Atan2(-along.X, -along.Z) - world.CameraRig.Yaw);
        Check(!jumped, "no jump on the way from swimming to standing");
        await Smooth("standing to wading", new(0, 1), false, false);
        worst = 0;
        player.TeleportTo(new Vector3(bed.X, surface - 4, bed.Z));
        await Settled("wading to swimming");
        rig.SkeletonUpdated -= Joints;
        player.SetTestInput(Vector2.Zero);

        // Falling in feet first is no dive.
        player.TeleportTo(new Vector3(bed.X, surface + 15, bed.Z));
        await Wait(.7);
        Clear();
        await Wait(2);
        Check(lowest > -3 && player.CurrentState == AvatarAnimState.SwimIdle, $"falling in tips no further than {lowest:F0}, then {player.CurrentState}");

        // Up to the surface, tread there, swim off.
        player.SetTestInput(Vector2.Zero, true);
        await Wait(2.5);
        Check(player.CurrentState == AvatarAnimState.SwimIdle && MathF.Abs(Mathf.RadToDeg(player.SwimPitch) - tread) < 2, $"treads at the surface, {surface - player.GlobalPosition.Y:F2} m deep");
        if (capture != null) await capture($"swim-{tag}-surface-tread", .1);
        player.SetTestInput(new(0, 1), true);
        await Wait(1);
        Check(MathF.Abs(player.SwimPitch) < .05f, $"level along the surface, {Mathf.RadToDeg(player.SwimPitch):F1} degrees");
        if (capture != null) await capture($"swim-{tag}-surface-swim", .1);

        // Out onto the shore.
        var (shallow, _) = CombatFeelChecks.Shallows(world);
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(shallow + Vector3.Up * .05f);
        await Wait(1);
        // That water is over the head of the short races.
        if (player.VisualHeightMeters > 1.55f) Check(!player.IsSwimming && player.SwimPitch == 0 && player.CurrentState == AvatarAnimState.Idle, $"stands level in the shallows, {player.CurrentState}");
        game.GetTree().ProcessFrame -= Watch;

        // Another player, moved as the server would.
        player.TeleportTo(new Vector3(bed.X, surface - 6, bed.Z));
        var race2 = Game.Characters.ClassicCharacterData.GetRace(Game.Characters.RaceId.Barbarian);
        var other = new Game.Content.SpawnedNpc
        {
            Def = new Game.Content.NpcDef { Id = "swim_other", Name = "Other", ModelCode = race2.ModelCode(Game.Characters.GenderId.Male), HeightFeet = 7, Level = 1, MaxHp = 100 },
            CurrentHp = 100, IsPlayer = true, Swimming = true,
        };
        var place = new Vector3(bed.X, surface - 6, bed.Z);
        void Put() { (other.WorldX, other.WorldY, other.WorldZ) = (place.X, place.Y, place.Z); }
        Put();
        game.Actors.SpawnActor(other);
        var body = game.Actors.BodyOf(other.Id)!;
        Vector3 way = Vector3.Zero;
        void Swim() { place += way * (float)game.GetProcessDeltaTime(); Put(); }
        game.GetTree().ProcessFrame += Swim;
        foreach (var (direction, wanted) in new[] { (Vector3.Zero, 0f), (new Vector3(0, -2, 2), -45f), (new Vector3(0, 0, 3), 0f), (new Vector3(0, 2, 0), 83f), (Vector3.Zero, 0f) })
        {
            way = direction;
            await Wait(1);
            float pitch = Mathf.RadToDeg(body.Rotation.Z);
            string clip = NearMobTemplate.FindFirst<AnimationPlayer>(body)!.CurrentAnimation;
            Check(MathF.Abs(pitch - wanted) < 6 && clip == (direction == Vector3.Zero ? "l09" : "p06"), $"another player moving {direction}: tipped {pitch:F0}, wanted {wanted:F0}, playing {clip}");
        }
        other.Swimming = false;
        await Wait(1);
        Check(body.Rotation.Z == 0 && NearMobTemplate.FindFirst<AnimationPlayer>(body)!.CurrentAnimation == "p01", "another player stands level again out of the water");
        game.GetTree().ProcessFrame -= Swim;
        game.GetTree().ProcessFrame -= Track;
        return passed;
    }
}
