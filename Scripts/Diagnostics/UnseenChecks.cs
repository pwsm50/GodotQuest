using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Creatures out of view hold still and catch up in time. CAMP_CHECK_FEEL_ONLY=unseen with --zone, CAMP_CHECK_ONLINE_ONLY=unseen on a server.</summary>
internal static partial class UnseenChecks
{
    internal static async Task World(GameplaySession game, WorldSession world, Action<bool, string> check)
    {
        async Task Frames(int n) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        var (actors, player, rig) = (game.Actors, world.Player!, world.CameraRig);
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        game.SelectTarget(null);

        SpawnedNpc[] Living() => game.Content.Npcs.Where(n => n is { IsAlive: true, Unseen: false } && actors.BodyOf(n.Id) != null).ToArray();
        // Where the most stand together.
        var all = Living();
        var middle = all.MaxBy(c => all.Count(n => new Vector2(n.WorldX - c.WorldX, n.WorldZ - c.WorldZ).Length() < 90 && MathF.Abs(n.WorldY - c.WorldY) < 40))!;
        player.TeleportTo(new Vector3(middle.WorldX + 3, world.ClosestFloor(middle.WorldX + 3, middle.WorldZ, middle.WorldY, 1e5f, middle.WorldY) + .05f, middle.WorldZ));
        await Frames(40);

        // All around at several hours, for the shadows: whatever Godot could draw has to be awake in that very frame.
        var watch = new CullWatch();
        var late = new Late();
        game.AddChild(late);
        int looks = 0, asleep = 0, dark = 0, resting = 0, awake = 0, shadowed = 0, behind = 0;
        string wrong = "";
        double hours = 0;
        var before = GameClock.Fixed;
        foreach (float hour in new[] { 0f, 7f, 9f, 12f, 17f })
        {
            GameClock.Fixed = (long)(hour * 60) + 60;
            await Frames(10);
            var random = new Random((int)hour);
            for (int turn = 0; turn < 16; turn++)
            {
                rig.AddYaw(turn % 2 == 0 ? Mathf.Tau * .37f : Mathf.Tau * (float)random.NextDouble());
                late.Do = () =>
                {
                    looks++;
                    watch.Gather(world.WorldRoot.GetWorld3D(), rig.Camera.CullMask, _ => false);
                    watch.Judge(rig.Camera);
                    var seen = watch.Pieces.Where(p => p.Seen && p.Node is MeshInstance3D).Select(p => p.Node.GetInstanceId()).ToHashSet();
                    var planes = rig.Camera.GetFrustum().ToArray();
                    var sun = world.Sun;
                    foreach (var npc in Living())
                    {
                        var (rests, sleeps) = actors.RestOf(npc.Id);
                        if (actors.IsRigBusy(npc.Id) == (rests || sleeps)) wrong += $" the skeleton of {npc.Name} rests {!rests && !sleeps}";
                        if (sleeps) continue;
                        bool active = actors.Animation(npc.Id).Player.Active;
                        if (active == rests) wrong += $" {npc.Name} active {active} rests {rests}";
                        if (rests) resting++; else awake++;
                        bool drawn = NearMobTemplate.FindAll<MeshInstance3D>(actors.BodyOf(npc.Id)!).Any(m => seen.Contains(m.GetInstanceId()));
                        if (!drawn) behind++;
                        if (drawn && rests) { asleep++; wrong += $" {npc.Name} in view"; }
                        if (!drawn && !rests) shadowed++;
                        if (!rests || !sun.ShadowEnabled || sun.LightEnergy <= 0) continue;
                        // Along the way of its shadow, in small steps.
                        var (at, radius) = actors.RoomOf(npc.Id);
                        for (float along = 0; along < 400; along += 1f)
                        {
                            var spot = at - sun.GlobalBasis.Z.Normalized() * along;
                            if (spot.DistanceTo(rig.Camera.GlobalPosition) > sun.DirectionalShadowMaxDistance || planes.Any(p => p.DistanceTo(spot) > 0)) continue;
                            dark++;
                            break;
                        }
                    }
                };
                await Frames(1);
                await late.Done();
            }
            hours++;
        }
        GameClock.Fixed = before;
        check(asleep == 0 && wrong == "", $"in {looks} views at {hours} hours every creature in view moves in that same frame{wrong[..Math.Min(400, wrong.Length)]}");
        check(dark == 0, "nobody rests whose shadow could fall into view");
        check(resting > 0 && awake > 0, $"{resting} times one rested, {awake} times one moved, of whom {shadowed} were not in view themselves, out of {behind}");

        // The pose it would have had. At noon, with its back to somebody close by.
        GameClock.Fixed = 12 * 60;
        await Frames(10);
        SpawnedNpc? one = null;
        foreach (var near in Living().Where(n => !n.IsPlayer && !actors.RestOf(n.Id).Sleeps && actors.StateOf(n.Id) == AvatarAnimState.Idle)
            .OrderBy(n => new Vector2(n.WorldX - player.GlobalPosition.X, n.WorldZ - player.GlobalPosition.Z).Length() is var d && d < 12 ? 1000 : d).Take(10))
        {
            for (int turn = 0; turn < 12 && !Behind(near); turn++) { rig.AddYaw(Mathf.Tau / 12); await Frames(2); }
            await Frames(5);
            if (Behind(near) && actors.RestOf(near.Id).Rests) { one = near; break; }
        }
        bool Behind(SpawnedNpc n) => (new Vector3(n.WorldX, n.WorldY, n.WorldZ) - rig.Camera.GlobalPosition).Normalized().Dot(-rig.Camera.GlobalBasis.Z) < -.8f;
        check(one != null, "somebody behind the camera rests");
        if (one != null)
        {
            var (skeleton, clip, _) = actors.Animation(one.Id);
            double held = clip.CurrentAnimationPosition;
            await Frames(20);
            check(clip.CurrentAnimationPosition == held, $"{one.Name} holds still");
            ContentWorldRenderer.RestsUnseen = false;
            await Frames(1);
            await late.Done();
            string plays = clip.CurrentAnimation;
            double length = clip.GetAnimation(plays).Length, from = clip.CurrentAnimationPosition;
            ContentWorldRenderer.RestsUnseen = true;
            double passed = 0;
            late.Do = () => passed += game.GetProcessDeltaTime();
            late.Keep = true;
            await Frames(1);
            ulong start = Time.GetTicksMsec();
            while (Time.GetTicksMsec() - start < 2500) await Frames(1);
            check(actors.RestOf(one.Id).Rests, "and again after it moved");
            ContentWorldRenderer.RestsUnseen = false;
            await Frames(1);
            late.Keep = false;
            late.Do = null;
            double now = clip.CurrentAnimationPosition, due = (from + passed * clip.SpeedScale) % length;
            double apart = Math.Min(Math.Abs(now - due), length - Math.Abs(now - due));
            check(clip.CurrentAnimation == plays && apart < .12, $"after {passed:0.0} s it comes back at {now:0.00} of {length:0.00} s, due {due:0.00}");
            if (skeleton != null)
            {
                var shown = Enumerable.Range(0, skeleton.GetBoneCount()).Select(skeleton.GetBonePose).ToArray();
                clip.Seek(clip.CurrentAnimationPosition, true);
                check(shown.Select((p, i) => p.Origin.DistanceTo(skeleton.GetBonePose(i).Origin)).Max() < .02f * Math.Max(1, actors.GetActorHeight(one.Id)), "in the pose that belongs there");
            }
            ContentWorldRenderer.RestsUnseen = true;

            // Blows go on out of view.
            await Frames(5);
            check(actors.RestOf(one.Id).Rests && actors.PlayOneShot(one.Id, AvatarAnimState.Attack), "it strikes out of view");
            await Frames(2);
            check(!actors.RestOf(one.Id).Rests && clip.Active, "and moves for that");
            start = Time.GetTicksMsec();
            while (Time.GetTicksMsec() - start < 6000 && !actors.RestOf(one.Id).Rests) await Frames(1);
            check(actors.RestOf(one.Id).Rests, "until the blow is over");
            game.SelectTarget(one);
            await Frames(3);
            check(!actors.RestOf(one.Id).Rests && clip.Active, "as a target it always moves");
            game.SelectTarget(null);
        }
        GameClock.Fixed = before;
        late.QueueFree();

        // What it is worth here, in turns so that nothing else counts.
        double[] times = [0, 0];
        for (int round = 0; round < 12; round++)
        {
            ContentWorldRenderer.RestsUnseen = round % 2 == 1;
            await Frames(8);
            for (int i = 0; i < 30; i++)
            {
                await Frames(1);
                times[round % 2] += Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000 / 180;
            }
        }
        GD.Print($"UNSEEN time of a frame's work {times[0]:0.000} ms without, {times[1]:0.000} ms with, {actors.RestingCount} of {Living().Count(n => !actors.RestOf(n.Id).Sleeps)} rest");
        ContentWorldRenderer.RestsUnseen = true;
        player.InputEnabled = true;
    }

    /// <summary>Looks at what is about to be drawn, after everything else has run.</summary>
    private sealed partial class Late : Node
    {
        internal Action? Do;
        internal bool Keep;
        private TaskCompletionSource? _done;
        public Late() => ProcessPriority = 9500;
        internal Task Done() => (_done = new()).Task;
        public override void _Process(double delta)
        {
            Do?.Invoke();
            if (!Keep) Do = null;
            var done = _done;
            _done = null;
            done?.TrySetResult();
        }
    }
}
