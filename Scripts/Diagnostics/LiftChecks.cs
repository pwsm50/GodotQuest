using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Creatures on lifts. CAMP_CHECK_LIFTS=zone,zone runs prepared zones the way a server does, without EverQuest's files.
/// zone:made puts a made-up lift there, for zones without one. CAMP_CHECK_DOORS_ONLY=gfaydark:riders does it in a private world.
/// </summary>
internal static class LiftChecks
{
    private const float Step = .05f;
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"LIFT {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    /// <summary>The doors of a server's zone without players.</summary>
    private sealed class Ear(DoorBook book) : IZoneEar
    {
        public void Acted(SpawnedNpc npc, AvatarAnimState state) { }
        public void Told(Vector3 at, UI.ChatKind kind, string text, float within = 0f) { }
        public void Struck(SpawnedNpc npc, ushort by, int amount, string source) { }
        public void Cast(SpawnedNpc npc, int spell, Net.CastPhase phase) { }
        public void Landed(SpawnedNpc npc, string spell) { }
        public void Died(SpawnedNpc npc, IReadOnlyDictionary<ushort, int> damage) { }
        public void Removed(SpawnedNpc npc) { }
        public void Do(ushort to, Net.Deed deed, Action<BinaryWriter> body) { }
        public void Laid(int number, int item, Vector3 at) { }
        public void Lifted(int number) { }
        public void Dropped(int number, DroppedThing thing) { }
        public void Undropped(int number) { }
        public void HandDropped(ushort to, InventoryItem? what, int copper) { }
        public void UseDoor(int id, bool open) => book.Force(id, open);
        public (float Height, bool Moves)? LiftAt(int id) => book.LiftAt(id);
    }

    internal static async Task<bool> RunAll(Node host, CmdLineOptions opts, string cache, string assets, string zones)
    {
        _failures = 0;
        foreach (string asked in zones.Split(','))
        {
            string zone = asked.Split(':')[0];
            var folder = Directory.CreateTempSubdirectory("eq-lifts-");
            var space = new SubViewport { OwnWorld3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, Size = new Vector2I(2, 2) };
            try
            {
                if (!WorldSession.CanServe(cache, zone)) { Check(false, $"{zone} is not prepared"); continue; }
                var world = await WorldSession.BuildShellAsync(cache, assets, zone);
                world.Paths!.Immediate = true;
                var game = await EngineWork.Run(() => GameplaySession.Serve(host, world, opts, folder.FullName));
                host.AddChild(space);
                space.AddChild(world.WorldRoot);
                game.SetProcess(false);
                world.WorldRoot.AddChild(game);
                game.Wake();
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                Served(game, world, asked.EndsWith(":made"));
            }
            catch (Exception e) { Check(false, $"{zone} {e}"); }
            finally
            {
                space.QueueFree();
                folder.Delete(true);
            }
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        GD.Print($"LIFT finished, {_failures} failures");
        return _failures == 0;
    }

    private static Vector3 At(SpawnedNpc n) => new(n.WorldX, n.WorldY, n.WorldZ);
    private static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();

    private static void Served(GameplaySession game, WorldSession world, bool made)
    {
        var defs = ZoneDoorData.Load(world.ZoneCode);
        if (made)
        {
            defs = [new DoorDef(9001, "", DoorKind.Lift, 0, 0, 0, 0, 59, Travel: 68f, Inverted: true, Stay: 20f)];
            Vector3 low = At(game.Content.Npcs.First(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && !n.Def.IsAquatic && !game.IsWet(At(n))));
            game.SetLiftsForTest(new GameplaySession.Lift(9001, true, low + new Vector3(3, 0, 0), low, low + new Vector3(3, 20.7f, 0), low + new Vector3(6, 20.7f, 0)));
        }
        Check(game.Lifts.Count > 0, $"{world.ZoneCode} has {game.Lifts.Count} lifts for creatures");
        foreach (var lift in game.Lifts)
        {
            var book = new DoorBook(defs);
            game.Ear = new Ear(book);
            var npc = game.Content.Npcs.Where(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && !n.Def.IsAquatic && game.MobOf(n) is { } m && m.Owner == null && m.Raid == null)
                .MinBy(n => At(n).DistanceSquaredTo(lift.Low))!;
            Vector3 home = At(npc);
            string name = $"{world.ZoneCode} {lift.Id}";

            // Somebody stands a few steps away from the top.
            Vector3 start = Near(world, lift.Low, lift.Deck), goal = made ? lift.High : Near(world, lift.High, lift.Top);
            GD.Print($"LIFT      {name}: from {start} by {lift.Low}, {lift.Deck}, {lift.Top}, {lift.High} to {goal}");
            Survey(world, lift, start);
            Put(npc, start);
            var up = Follow(goal, 120f);
            Check(up.Rode && At(npc).DistanceTo(goal) <= 3.1f, $"{name} takes {npc.Name} up {lift.Rise:0.0} m in {up.Seconds:0} s, {At(npc).DistanceTo(goal):0.0} m from its foe");
            Check(up.Worst < .05f, $"{name} never leaves it hanging in the air, {up.Worst * 100f:0} cm off");

            // It loses its foe and goes home, or drops down after it.
            game.MobOf(npc)!.Aggroed = false;
            for (float t = 0f; t < 25f; t += Step) book.Tick(Step);
            var down = Follow(start, 120f);
            Check(At(npc).DistanceTo(start) <= 3.1f, $"{name}: it comes down again {(down.Rode ? "by lift" : "with a jump")} in {down.Seconds:0} s");

            // It dies on the way.
            game.StopForTest(npc, start);
            for (float t = 0f; t < 25f; t += Step) book.Tick(Step);
            bool half = false;
            for (float t = 0f; t < 120f && !half; t += Step) { Tick(goal); half = game.RideOf(npc.Id) is { Aboard: true } && At(npc).Y > lift.Deck.Y + lift.Rise * .3f; }
            game.StopForTest(npc, null);
            Check(half && (At(npc).DistanceTo(lift.Low) < .1f || At(npc).DistanceTo(lift.High) < .1f), $"{name}: when it dies on the way its body lies beside the lift");
            game.StopForTest(npc, home);

            // Without the lift it does not hang about for ever.
            Put(npc, start);
            game.Ear = null;
            var none = Follow(goal, 5f);
            Check(!none.Rode && game.RideOf(npc.Id) == null, $"{name}: without the lift nobody waits for it");
            game.StopForTest(npc, home);

            void Tick(Vector3 to)
            {
                book.Tick(Step);
                game.ChaseForTest(npc, to, Step);
                game.CarryForTest();
            }

            (bool Rode, float Seconds, float Worst) Follow(Vector3 to, float most)
            {
                bool rode = false;
                float worst = 0f, time = 0f;
                for (; time < most && At(npc).DistanceTo(to) > 2.1f; time += Step)
                {
                    Tick(to);
                    Trace(game, npc, time, Step);
                    if (game.RideOf(npc.Id) is not { Aboard: true, Leaving: false } || book.LiftAt(lift.Id) is not { } state) continue;
                    rode = true;
                    worst = MathF.Max(worst, MathF.Abs(At(npc).Y - lift.DeckAt(state.Height).Y));
                }
                return (rode, time, worst);
            }
        }
        game.Ear = null;

        void Put(SpawnedNpc npc, Vector3 at) => game.StopForTest(npc, at);
    }

    /// <summary>A creature hunts the player up and down every lift of a private world, with the real doors.</summary>
    internal static async Task<bool> RunPrivate(GameplaySession game, WorldSession world, Func<float, Task> wait)
    {
        _failures = 0;
        var player = world.Player!;
        game.Character.SetLevel(50);
        game.Character.DebugUnkillable = true;
        Check(game.Lifts.Count > 0, $"{world.ZoneCode} has {game.Lifts.Count} lifts for creatures");
        foreach (var lift in game.Lifts)
        {
            Vector3 low = Near(world, lift.Low, lift.Deck), high = Near(world, lift.High, lift.Top);
            // Creatures only move near the player.
            player.TeleportTo(low + Vector3.Up * .05f);
            await wait(1f);
            var npc = game.Content.Npcs.Where(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && !n.Def.IsAquatic && game.MobOf(n) is { } m && m.Owner == null && m.Raid == null)
                .OrderBy(n => n.Def.RunsWhenHurt).ThenBy(n => At(n).DistanceSquaredTo(lift.Low)).First();
            Vector3 home = At(npc);
            // Guards leave it alone, and nothing else ends the ride early.
            if (game.MobOf(npc) is { } hunter) hunter.DebugUnkillable = true;
            GD.Print($"LIFT      {world.ZoneCode} {lift.Id}: from {low} by {lift.Low}, {lift.Deck}, {lift.Top}, {lift.High} to {high}");
            Survey(world, lift, low);
            game.StopForTest(npc, low);
            player.TeleportTo(high + Vector3.Up * .05f);
            // Straight above, the way there would look like a ladder.
            game.DropCrumb(low.Lerp(high, .5f) + Vector3.Right * 10f);
            bool rode = false;
            float worst = 0f, time = 0f;
            for (; time < 90f && At(npc).DistanceTo(player.GlobalPosition) > 4f; time += .1f)
            {
                if (game.MobOf(npc) is { Aggroed: false } mob) game.Combat.Anger(mob, 500);
                await wait(.1f);
                Trace(game, npc, time, .1f);
                if (game.RideOf(npc.Id) is not { Aboard: true, Leaving: false } || game.Doors!.Find(lift.Id) is not { } door) continue;
                rode = true;
                worst = MathF.Max(worst, MathF.Abs(At(npc).Y - lift.DeckAt(lift.Inverted ? 1f - door.Moved : door.Moved).Y));
            }
            Check(rode && At(npc).DistanceTo(player.GlobalPosition) <= 4f, $"{world.ZoneCode} {lift.Id}: {npc.Name} follows the player up {lift.Rise:0.0} m in {time:0} s, {At(npc).DistanceTo(player.GlobalPosition):0.0} m away");
            // The lift moves after the creatures in a tick, so one tick of its way is right.
            Check(worst < .15f, $"{world.ZoneCode} {lift.Id}: at most {worst * 100f:0} cm off the lift's floor");
            Check(npc.IsAlive, $"{world.ZoneCode} {lift.Id}: {npc.Name} is still alive");
            game.MobOf(npc)!.DebugUnkillable = false;
            game.Combat.Forget(game.MobOf(npc)!);
            game.StopForTest(npc, home);
            await wait(.5f);
        }
        GD.Print($"LIFT {world.ZoneCode} private: {_failures} failures");
        return _failures == 0;
    }

    /// <summary>The ground at the lower end as the path finder sees it.</summary>
    private static void Survey(WorldSession world, GameplaySession.Lift lift, Vector3 start)
    {
        if (OS.GetEnvironment("CAMP_CHECK_LIFTS_TRACE") == "" || world.Paths is not { } paths) return;
        bool before = paths.Immediate;
        paths.Immediate = true;
        var way = paths.Chase(start, lift.Low, false);
        GD.Print($"LIFT      way to it: {(way.Arrives ? "arrives" : way.Why)}, {way.Steps.Length} steps{(way.Steps.Length > 0 ? $", ends {way.Steps[^1]}" : "")}. {paths.Map(lift.Low, start, 12)}");
        paths.Immediate = before;
    }

    /// <summary>What a creature does, every two seconds, when CAMP_CHECK_LIFTS_TRACE is set.</summary>
    private static void Trace(GameplaySession game, SpawnedNpc npc, float time, float step)
    {
        if (OS.GetEnvironment("CAMP_CHECK_LIFTS_TRACE") != "" && MathF.Floor((time + step) / 2f) > MathF.Floor(time / 2f)) GD.Print($"LIFT      {time:0} s {game.TraceForTest(npc)}");
    }

    /// <summary>A few steps from the lift, where there is a floor and nothing in between.</summary>
    private static Vector3 Near(WorldSession world, Vector3 beside, Vector3 deck)
    {
        Vector3 best = beside;
        for (int k = 0; k < 16; k++)
            for (float far = 1f; far <= 5f; far += 1f)
            {
                Vector3 at = beside + new Vector3(MathF.Sin(k * Mathf.Tau / 16f), 0f, MathF.Cos(k * Mathf.Tau / 16f)) * far;
                float floor = world.ClosestFloor(at.X, at.Z, beside.Y, .6f, float.NaN);
                if (float.IsNaN(floor)) break;
                at.Y = floor;
                if (Flat(at, deck) > Flat(best, deck)) best = at;
            }
        return best;
    }
}
