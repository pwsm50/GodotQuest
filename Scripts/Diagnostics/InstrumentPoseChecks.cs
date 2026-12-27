using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Instruments over the walk and run, and swings cutting them off. CAMP_CHECK_INSTRUMENT_ONLY.</summary>
internal static class InstrumentPoseChecks
{
    internal static async Task Run(GameplaySession game, WorldSession world, Func<string,double,Task> capture)
    {
        void Check(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
            GD.Print("INSTRUMENT ok: " + message);
        }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var player = world.Player!;
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        game.Character.SetLevel(20);
        SkillDatabase.SetAllSkillsToCap(game.Character);
        var overlay = player.Instrument!;
        var rig = NearMobTemplate.FindFirst<Skeleton3D>(player.ModelRoot)!;
        var mixer = NearMobTemplate.FindFirst<AnimationPlayer>(player.ModelRoot)!;
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        var guide = game.Content.Npcs.Where(n => n.Route?.Points.Count > 3 && n.WorldY < 12).MaxBy(n => n.Route!.Points.Count)!;
        var start = new Vector3(guide.WorldX, guide.WorldY, guide.WorldZ);
        player.TeleportTo(start);
        var camera = new Camera3D { Fov = 40 };
        game.AddChild(camera);
        camera.MakeCurrent();
        bool follow = true;
        void Track()
        {
            if (!follow) return;
            var center = player.GlobalPosition + Vector3.Up * .95f;
            var ahead = player.VisualForward;
            camera.GlobalPosition = center + ahead * 2.4f + ahead.Cross(Vector3.Up) * 2.4f + Vector3.Up * .4f;
            camera.LookAt(center);
        }
        game.GetTree().ProcessFrame += Track;

        // Final pose against the two source clips, in degrees. Modifiers only show while the skeleton is updating.
        float upperOff = 0, legsOff = 0;
        void Measure()
        {
            if (mixer.CurrentAnimation == "" || overlay.Clip == null) return;
            // A swing is a layer of its own over the walk, run or idle.
            var shot = player.Shot!;
            var move = mixer.GetAnimation(shot.Clip ?? mixer.CurrentAnimation);
            double time = shot.Clip != null ? shot.Time : mixer.CurrentAnimationPosition;
            for (int t = 0; t < move.GetTrackCount(); t++)
            {
                if (move.TrackGetType(t) != Animation.TrackType.Rotation3D) continue;
                int bone = rig.FindBone(move.TrackGetPath(t).GetSubName(0));
                if (bone < 0) continue;
                float off = Mathf.RadToDeg(rig.GetBonePoseRotation(bone).Normalized().AngleTo(move.RotationTrackInterpolate(t, time).Normalized()));
                if (overlay.IsUpper(bone)) upperOff = Math.Max(upperOff, off); else legsOff = Math.Max(legsOff, off);
            }
        }
        rig.SkeletonUpdated += Measure;
        async Task Sample(double seconds) { upperOff = legsOff = 0; await Wait(seconds); }

        foreach (var (name, song, state) in new[]
        {
            ("drum", "bard_chant_of_battle", AvatarAnimState.InstrumentPercussion),
            ("lute", "bard_chords_of_dissonance", AvatarAnimState.InstrumentStrings),
            ("flute", "bard_kelins_lullaby", AvatarAnimState.InstrumentBrass),
        })
        {
            player.TeleportTo(start);
            game.Character.LearnAbility(song);
            game.Combat.StopSong(); // a cast already under way would finish first
            for (int i = 0; i < 5; i++) game.Combat.SetMelodySlot(i, i == 0 ? song : null);
            if (!game.Combat.IsMelodyEnabled) game.Combat.TryUseAbility("bard_melody");
            player.SetTestInput(Vector2.Zero);
            await Wait(1);
            Check(overlay.Clip == player.ClipFor(state) && overlay.UpperWeight == 1 && overlay.LegWeight == 1, $"{name} plays with the whole body while standing");
            await capture("instrument-" + name + "-stand", .05);
            foreach (bool walk in new[] { false, true })
            {
                player.TeleportTo(start);
                player.SetTestInput(new Vector2(0, 1), walk: walk);
                await Wait(.6);
                await Sample(.5);
                string gait = walk ? "walk" : "run";
                Check(player.CurrentState == (walk ? AvatarAnimState.Walk : AvatarAnimState.Run) && overlay.UpperWeight == 1, $"{name} keeps playing at a {gait}");
                Check(legsOff < 1 && upperOff > 15, $"{name} {gait}: legs within {legsOff:F2} degrees of the {gait} clip, arms {upperOff:F0} away from it");
                await capture($"instrument-{name}-{gait}", .05);
            }
        }

        // A real fight, still singing.
        player.TeleportTo(start);
        player.SetTestInput(Vector2.Zero);
        await Wait(.5);
        var foe = CombatFeelChecks.Spawn(game, player.GlobalPosition + player.VisualForward * 1.6f, "orc");
        var mob = game.Combat.Mobs.Single(m => m.DefId == foe.Id);
        await Wait(.2);
        player.FaceDirection(new Vector3(foe.WorldX, foe.WorldY, foe.WorldZ) - player.GlobalPosition);
        game.Combat.SetTarget(mob);
        int swings = 0;
        game.Combat.PlayerSwung += _ => swings++;
        Check(game.Combat.StartAutoAttack(), "auto-attack starts");
        for (int round = 1; round <= 2; round++)
        {
            for (int i = 0; i < 600 && swings < round; i++) await Wait(.01);
            Check(swings >= round && player.CurrentState == AvatarAnimState.Attack, $"swing {round} plays");
            await Wait(.16);
            Check(overlay.UpperWeight == 0 && player.InOneShot, "the instrument has let go before the hit lands");
            await Sample(.1);
            Check(upperOff < 1, $"the swing has the arms to itself ({upperOff:F2} degrees off)");
            await capture("instrument-swing-" + round, .01);
            bool uncut = true;
            while (player.InOneShot) { uncut &= overlay.UpperWeight == 0 && player.CurrentState == AvatarAnimState.Attack; await Wait(.01); }
            Check(uncut && game.Combat.IsMelodyEnabled, "nothing interrupts the swing and the song goes on");
            await Wait(.35);
            Check(overlay.UpperWeight == 1 || player.InOneShot && player.CurrentState == AvatarAnimState.Attack, "the instrument comes back after the swing");
        }
        game.Combat.StopAutoAttack();
        game.Combat.StopSong();
        await Wait(1.2);
        Check(overlay.Clip == null && overlay.UpperWeight == 0, "stopping the song puts the instrument away");
        follow = false;
        game.GetTree().ProcessFrame -= Track;
        rig.SkeletonUpdated -= Measure;
        GD.Print("INSTRUMENT passed");
    }
}
