using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Nagafen's and Vox's way out of their lairs, and the fight against both in the Arena. CAMP_CHECK_FEEL_ONLY=dragons with
/// --self-test --zone soldungb, permafrost or arena, and CAMP_CHECK_ONLINE_ONLY=dragons for two players on a server. They need the real
/// zone and the dragon model, so without EverQuest's files they say what they skip.
/// </summary>
internal static class DragonChecks
{
    internal static async Task<bool> Run(Node host, WorldSession world, Func<string, double, Task>? capture)
    {
        bool passed = true;
        void Check(bool ok, string message)
        {
            GD.Print($"DRAGONS {(ok ? "ok" : "FAIL")}: {message}");
            passed &= ok;
        }
        async Task Until(Func<bool> done, string what, double seconds)
        {
            ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000);
            while (!done())
            {
                if (Time.GetTicksMsec() > end) throw new TimeoutException("waited in vain for " + what);
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        Rules(Check);
        world.Gameplay!.Character.SetLevel(60);
        world.Gameplay.Character.RestoreAll();
        world.Gameplay.Character.DebugUnkillable = true;
        if (world.ZoneCode == ArenaFight.Zone) await Arena(world, Check, Until, capture);
        else await Lair(world, Check, Until, capture);
        return passed;
    }

    private static void Rules(Action<bool, string> check)
    {
        foreach (string name in new[] { "hover", "fly", "glide", "breath", "strike", "flinch", "escape_naggy", "escape_vox" })
            check(DragonFlight.Of(name) is { Frames: > 10, Bones.Count: > 60 }, $"the movement {name} is there");
        // Around the ring once, never through each other, and to their places in the end.
        Vector3 seat = new(19, 0, 0);
        float turned = 0, nearest = 999, fastest = 0;
        Vector3 last = ContentWorldRenderer.ArrivalAt(Vector3.Zero, seat, 0);
        for (float t = .05f; t <= ArenaFight.ArrivalSeconds; t += .05f)
        {
            var at = ContentWorldRenderer.ArrivalAt(Vector3.Zero, seat, t);
            if (t is > 7f and < 22f) turned += MathF.Abs(new Vector2(last.X, last.Z).AngleTo(new(at.X, at.Z)));
            nearest = MathF.Min(nearest, 2f * new Vector2(at.X, at.Z).Length());
            fastest = MathF.Max(fastest, at.DistanceTo(last) / .05f);
            last = at;
        }
        check(MathF.Abs(turned - MathF.Tau) < .1f && last.DistanceTo(seat + Vector3.Up * ArenaFight.FlightMeters) < .05f && nearest > 37f && fastest < 70f,
            $"they go around once ({turned / MathF.Tau:0.00}), end over their places, stay {nearest:0} m apart and fly at most {fastest:0} m/s");
        var fight = new ArenaFight();
        var memory = new Game.Quests.QuestMemory();
        bool Beaten(ArenaFight.Dragon d) => ArenaFight.HasBeaten(memory, d);
        check(fight.WhyNot(Beaten, false)?.Contains("Lord Nagafen or Lady Vox") == true, "whoever has beaten neither cannot call them");
        ArenaFight.Note(memory, ArenaFight.Nagafen);
        check(fight.WhyNot(Beaten, false) is { } vox && vox.Contains("Lady Vox") && !vox.Contains("Nagafen"), "nor who has only beaten Nagafen");
        ArenaFight.Note(memory, ArenaFight.Vox);
        check(fight.WhyNot(Beaten, false) == null, "whoever has beaten both can");
        fight.ReadyMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + ArenaFight.RestMs;
        check(fight.WhyNot(Beaten, false)?.Contains("24 hours") == true && fight.WhyNot(Beaten, true) == null, "after a victory the egg rests, except in debug mode");
    }

    private static async Task Picture(WorldSession world, Func<string, double, Task>? capture, string name, Vector3 from, Vector3 to, float fov = 65)
    {
        if (capture == null) return;
        var camera = new Camera3D { Fov = fov, Far = 3000 };
        world.WorldRoot.AddChild(camera);
        camera.LookAtFromPosition(from, to);
        camera.MakeCurrent();
        await capture(name, .02);
        world.CameraRig.Camera.MakeCurrent();
        camera.QueueFree();
    }

    /// <summary>A click at a place in the world, seen from beside it.</summary>
    private static void Click(WorldSession world, GameplaySession game, Vector3 at, Vector3 from)
    {
        var camera = world.CameraRig.Camera;
        camera.LookAtFromPosition(at + from, at);
        game.TrySelectByClick(camera.UnprojectPosition(at));
    }

    private static async Task Lair(WorldSession world, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<string, double, Task>? capture)
    {
        var game = world.Gameplay!;
        var dragon = ArenaFight.Both.First(d => d.Key.StartsWith(world.ZoneCode + "/"));
        var npc = game.Content.Npcs.FirstOrDefault(n => n.Def.NpcTypeId == dragon.Type) ?? throw new InvalidOperationException("no dragon here");
        if (!npc.IsAlive) game.Content.Refill(npc);
        Vector3 at = new(npc.WorldX, npc.WorldY, npc.WorldZ);
        world.Player!.TeleportTo(at + new Vector3(18, 1, 6));
        await until(() => game.MobOf(npc) != null, "the dragon", 5);
        var name = dragon.Name.Split(' ')[1].ToLowerInvariant();
        var mob = game.MobOf(npc)!;
        await Picture(world, capture, $"dragon-{name}-0", at + new Vector3(30, 12, 20), at + Vector3.Up * 6f);
        check(!ArenaFight.HasBeaten(game.QuestRecord.Memory, dragon), "not beaten yet");
        at = new(npc.WorldX, npc.WorldY, npc.WorldZ);
        game.Combat.DebugKill(mob);
        check(!npc.IsAlive && game.Actors.FlightCount == 1, $"{npc.Name} is beaten and flies away");
        check(ArenaFight.HasBeaten(game.QuestRecord.Memory, dragon), "the character remembers the victory");
        var left = game.Loot.Pending.Find(c => c.Name == npc.Name);
        check(left is { Chest: true } && game.Actors.CorpseOf(left.Id) is { } node && node.Name.ToString().StartsWith("Chest"), $"a chest holds the loot ({left?.Drops.Count} things)");
        int seen = 0;
        ulong began = Time.GetTicksMsec();
        float top = 0;
        while (game.Actors.InTheAir(0) is { } body && Time.GetTicksMsec() - began < 60000)
        {
            top = MathF.Max(top, body.GlobalPosition.Y - at.Y);
            if (capture != null && Time.GetTicksMsec() - began > (ulong)seen * 900) await Picture(world, capture, $"dragon-{name}-{++seen}", at + new Vector3(34, 14, 24), body.GlobalPosition.Lerp(at, .4f) + Vector3.Up * 7f, 80);
            await until(() => true, "", 1);
            await host(world);
        }
        check(top > 38f && game.Actors.FlightCount == 0, $"it rose {top:0} m and is gone");
        await until(() => Time.GetTicksMsec() - began > 9500, "", 12);
        var chest = game.Actors.CorpseOf(left!.Id)!.GetNode<Node3D>("Model");
        check(chest.Visible && MathF.Abs(chest.Position.Y) < .01f, "the chest lies on the ground");
        await Picture(world, capture, $"dragon-{name}-chest", at + new Vector3(5, 3, 4), at + Vector3.Up * .6f);
        game.LootPanel.Close();
        Click(world, game, chest.GlobalPosition + Vector3.Up * .5f, new Vector3(5, 4, 1));
        check(game.LootPanel.Visible, "a click on the chest opens the loot window");
        var saved = System.Text.Json.JsonSerializer.Deserialize<Game.Items.Remains>(System.Text.Json.JsonSerializer.Serialize(left))!;
        check(saved.Chest && saved.Bare().Chest, "saves and other players' games know that it is a chest");
        game.Loot.TakeAll();
        check(!game.Loot.Pending.Contains(left) && game.Actors.CorpseOf(left.Id) == null || left.Drops.Count > 0, "taking everything takes the chest away");
        static async Task host(WorldSession w) => await w.WorldRoot.ToSignal(w.WorldRoot.GetTree(), SceneTree.SignalName.ProcessFrame);
    }

    private static async Task Arena(WorldSession world, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<string, double, Task>? capture)
    {
        var game = world.Gameplay!;
        var fight = game.DragonFight!;
        var player = world.Player!;
        Vector3 egg = game.EggAt;
        check(game.Egg != null && MathF.Abs(egg.Y) < 1f, $"the egg stands at {egg}");
        // Outside the gate, a step to the side.
        player.TeleportTo(egg + new Vector3(3, .3f, 3));
        await until(() => player.IsGrounded, "the ground", 5);
        game.TouchEgg();
        check(fight.Phase == ArenaPhase.Quiet, "the egg does not answer somebody who has beaten nobody");
        if (capture != null)
        {
            await Picture(world, capture, "egg-far", egg + new Vector3(4, 4, 22), egg + Vector3.Up * 3f);
            await Picture(world, capture, "egg-near", egg + new Vector3(1.4f, 1.7f, 3.4f), egg + Vector3.Up * 1.1f, 55);
        }
        foreach (var d in ArenaFight.Both) ArenaFight.Note(game.QuestRecord.Memory, d.Type);
        player.TeleportTo(egg + new Vector3(3, .3f, 30));
        game.TouchEgg();
        check(fight.Phase == ArenaPhase.Quiet, "nor somebody far away");
        player.TeleportTo(egg + new Vector3(3, .3f, 3));
        Click(world, game, egg + Vector3.Up * 1.1f, new Vector3(-2, 1, 5));
        check(fight.Phase == ArenaPhase.Arriving && game.Actors.ComingCount == 2, "whoever has beaten both calls them");
        int shot = 0;
        Vector3 middle = game.RingMiddle;
        while (fight.Phase == ArenaPhase.Arriving)
        {
            await until(() => fight.Phase != ArenaPhase.Arriving || capture != null && fight.Since > shot * 3f + 1f, "the arrival", 60);
            if (capture != null && fight.Phase == ArenaPhase.Arriving) await Picture(world, capture, $"arrival-{++shot:00}", middle + new Vector3(10, 30, 130), middle + Vector3.Up * 28f, 85);
        }
        await until(() => game.Actors.ComingCount == 0, "the dragons themselves", 5);
        var both = ArenaFight.Both.Select(d => game.Content.FindNpc(d.Id)!).ToArray();
        check(both.All(n => n is { IsAlive: true, Hover: ArenaFight.FlightMeters }) && both.All(n => MathF.Abs(n.WorldY - middle.Y) < 1f), "both have come, stand on the platform for the rules and are drawn 4 m above it");
        Vector3 Ahead(SpawnedNpc n) => new(MathF.Sin(n.Yaw), 0, MathF.Cos(n.Yaw));
        check(Ahead(both[0]).Dot(Ahead(both[1])) < -.95f, "they face each other");
        await Picture(world, capture, "fight-0", middle + new Vector3(8, 10, 45), middle + Vector3.Up * 7f, 75);
        float away = world.CameraRig.Camera.GlobalPosition.DistanceTo(middle);
        var wings = both.Select(n => game.Actors.Animation(n.Id).Player).ToArray();
        var before = wings.Select(w => w.CurrentAnimationPosition).ToArray();
        ulong now = Time.GetTicksMsec();
        await until(() => Time.GetTicksMsec() - now > 300, "a moment", 5);
        check(away > 130f && !wings.Where((w, i) => !w.Active || w.CurrentAnimationPosition == before[i]).Any(), $"their wings beat although the player is {away:0} m away");
        check(both.All(n => game.MobOf(n) is { Aggroed: false }), "nobody fights yet");
        player.TeleportTo(middle + new Vector3(0, .5f, 12));
        await until(() => both.All(n => game.MobOf(n)!.Aggroed), "both to attack", 10);
        check(true, "both attack whoever comes onto the platform");
        if (capture != null) for (int i = 1; i < 9; i++) { await until(() => true, "", 1); await capture("wait", .35); await Picture(world, capture, $"fight-{i}", middle + new Vector3(12, 10, 42), player.GlobalPosition + Vector3.Up * 6f, 75); }
        game.Combat.DebugKill(game.MobOf(both[0])!);
        check(!both[0].IsAlive && game.Actors.FlightCount == 0 && game.Loot.Pending.Any(c => c is { Chest: false } && c.Name == both[0].Name), "here Nagafen dies and leaves his body");
        await Picture(world, capture, "fight-fall", middle + new Vector3(12, 10, 42), new Vector3(both[0].WorldX, both[0].WorldY + 4, both[0].WorldZ), 75);
        if (capture != null) { await capture("wait", 3); await Picture(world, capture, "fight-body", new Vector3(both[0].WorldX, both[0].WorldY + 10, both[0].WorldZ + 26), new Vector3(both[0].WorldX, both[0].WorldY + 2, both[0].WorldZ), 75); }
        check(fight.Phase == ArenaPhase.Fighting && both[1].IsAlive, "Vox fights on");
        game.Combat.DebugKill(game.MobOf(both[1])!);
        await until(() => fight.Phase == ArenaPhase.Quiet, "the end", 3);
        check(fight.Rests && game.CaptureWorld("").EggReadyMs == fight.ReadyMs, "the egg rests, and the save of the zone knows");
        await until(() => ArenaFight.Both.All(d => game.Content.FindNpc(d.Id) == null), "the dragons to be cleared away", 10);
        player.TeleportTo(egg + new Vector3(3, .3f, 3));
        game.TouchEgg();
        check(fight.Phase == ArenaPhase.Quiet, "nobody can call them again now");
        await until(() => game.Egg!.Life == 0f, "the egg to go dark", 10);
        await Picture(world, capture, "egg-dark", egg + new Vector3(1.4f, 1.7f, 3.4f), egg + Vector3.Up * 1.1f, 55);
        // Nobody fights them.
        fight.ReadyMs = 0;
        game.TouchEgg();
        await until(() => fight.Phase == ArenaPhase.Fighting, "the second arrival", 60);
        fight.Idle = ArenaFight.PatienceSeconds;
        await until(() => fight.Phase == ArenaPhase.Quiet, "them to lose patience", 5);
        check(!fight.Rests && game.Actors.FlightCount == 2, "without a fight they fly off, and the egg does not rest");
        await Picture(world, capture, "fight-leave", middle + new Vector3(8, 10, 60), middle + Vector3.Up * 14f, 75);
    }


    internal static async Task Online(CampCheckApp app, OnlineClient friend, string character, PlayerLook look, Action<string> tell, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        var states = new Dictionary<string, CreatureState>();
        var bodies = new List<SharedBody>();
        (ArenaPhase Phase, float Since, bool Rests)? heard = null;
        var died = new List<bool>();
        string told = "";
        friend.Shared += (kind, r) =>
        {
            if (kind == Msg.Creatures) { r.ReadBoolean(); for (int n = r.ReadUInt16(); n > 0; n--) { var s = CreatureState.Read(r); states[s.Id] = s; } }
            else if (kind == Msg.Egg) heard = ((ArenaPhase)r.ReadByte(), r.ReadSingle(), r.ReadBoolean());
            else if (kind == Msg.Bodies) for (int n = r.ReadUInt16(); n > 0; n--) bodies.Add(SharedBody.Read(r));
            else if (kind == Msg.Died) { r.ReadUInt16(); r.ReadByte(); died.Add(r.ReadBoolean()); }
            else if (kind == Msg.Told) { r.ReadByte(); told = r.ReadString(); }
        };
        // Nagafen first: the friend does nothing and is no friend in a group, so he has not beaten him.
        await app.TravelAsync(app.World!, "soldungb", null);
        var world = app.World!;
        var game = world.Gameplay!;
        await until(() => game.IsShared && game.HasCreatures, "the lair from the server", 120);
        game.Character.SetLevel(50);
        game.Character.RestoreAll();
        game.Character.DebugUnkillable = true;
        var npc = game.Content.Npcs.First(n => n.Def.NpcTypeId == ArenaFight.Nagafen);
        await until(() => npc.IsAlive, "Nagafen", 10);
        Vector3 At() => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        world.Player!.TeleportTo(At() + new Vector3(12, 1, 0));
        check(await friend.EnterAsync(character, "soldungb", look, game.MoveNow() with { X = At().X + 200 }) == null, "the friend comes to the lair");
        await wait(1);
        game.Combat.DebugKill(game.MobOf(npc)!);
        await until(() => !npc.IsAlive, "the server's word of his end", 10);
        check(game.Actors.FlightCount == 1 && ArenaFight.HasBeaten(game.QuestRecord.Memory, ArenaFight.Both[0]), "Nagafen flies away, and the player has beaten him");
        await until(() => bodies.Any(b => b.What.Chest) && died.Count > 0, "the chest at the friend's", 10);
        check(!died[0], "the friend, who did nothing, has not beaten him");
        // The server's copy of what quests remember must not wipe it out.
        ArenaFight.Note(game.QuestRecord.Memory, ArenaFight.Vox);

        await app.TravelAsync(app.World!, ArenaFight.Zone, null);
        world = app.World!;
        game = world.Gameplay!;
        await until(() => game.IsShared && game.HasCreatures, "the Arena from the server", 120);
        check(ArenaFight.Both.All(d => ArenaFight.HasBeaten(game.QuestRecord.Memory, d)), "the victories come along to the next zone");
        game.Character.DebugUnkillable = true;
        world.Player!.TeleportTo(game.EggAt + new Vector3(3, .3f, 3));
        heard = null;
        check(await friend.EnterAsync(character, ArenaFight.Zone, look, game.MoveNow()) == null, "the friend comes to the Arena");
        await until(() => heard != null, "word of the egg", 10);
        check(heard is { Phase: ArenaPhase.Quiet, Rests: false }, "the egg is awake for a newcomer");
        void Touch(bool a, bool b, bool debug) => friend.Tell(Msg.Egg, w => { w.Write(a); w.Write(b); w.Write(debug); });
        Touch(true, false, false);
        await until(() => told.Contains("Lady Vox"), "the refusal", 5);
        check(heard!.Value.Phase == ArenaPhase.Quiet, "the server refuses a friend who has only beaten Nagafen");
        told = "";
        Touch(false, false, true);
        await until(() => told.Contains("does not answer"), "the refusal in debug mode", 5);
        check(heard!.Value.Phase == ArenaPhase.Quiet, "debug mode helps only those whom the host lets use it");
        await wait(.5);
        game.TouchEgg();
        await until(() => heard is { Phase: ArenaPhase.Arriving }, "the dragons' coming", 5);
        await until(() => game.Actors.ComingCount == 2, "both in the player's sky", 5);
        // Somebody who comes later sees them where they are by then.
        await wait(6);
        heard = null;
        friend.Leave();
        check(await friend.EnterAsync(character, ArenaFight.Zone, look, game.MoveNow()) == null, "the friend comes back during the arrival");
        await until(() => heard != null, "word of the arrival", 10);
        check(heard is { Phase: ArenaPhase.Arriving, Since: > 5f }, $"a newcomer hears that they have been on their way for {heard?.Since:0.0} s");
        await until(() => ArenaFight.Both.All(d => states.TryGetValue(d.Id, out var s) && s.Alive) && ArenaFight.Both.All(d => game.Content.FindNpc(d.Id) != null), "both dragons in both games", 45);
        var both = ArenaFight.Both.Select(d => game.Content.FindNpc(d.Id)!).ToArray();
        await until(() => game.Actors.ComingCount == 0, "the pictures of their arrival to go", 5);
        check(both.All(n => n is { IsAlive: true, IsRemote: true, Hover: ArenaFight.FlightMeters }), "they are the server's, and fly");
        world.Player.TeleportTo(game.RingMiddle + new Vector3(0, .5f, 12));
        await until(() => both.All(n => game.MobOf(n)!.Aggroed), "both to attack", 15);
        check(true, "both attack");
        foreach (var dragon in both)
        {
            game.Combat.DebugKill(game.MobOf(dragon)!);
            await until(() => !dragon.IsAlive, "a dragon's end", 10);
        }
        check(game.Actors.FlightCount == 0, "in the Arena they die");
        await until(() => heard is { Phase: ArenaPhase.Quiet, Rests: true }, "the egg to rest", 10);
        await until(() => ArenaFight.Both.All(d => game.Content.FindNpc(d.Id) == null), "the dragons to be cleared away", 15);
        world.Player.TeleportTo(game.EggAt + new Vector3(3, .3f, 3));
        await wait(1);
        game.TouchEgg();
        await wait(1);
        check(heard is { Phase: ArenaPhase.Quiet } && !game.Egg!.Awake, "nobody can call them again now");
    }
}
