using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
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
        if (world.ZoneCode == ArenaFight.Zone && OS.GetEnvironment("CAMP_CHECK_DRAGONS") is { Length: > 0 } raid) await Raid(world, Check, Until, raid, capture);
        else if (world.ZoneCode == ArenaFight.Zone) await Arena(world, Check, Until, capture);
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
        check(fight.WhyNot(Beaten, false)?.Contains("2 days") == true && fight.WhyNot(Beaten, true) == null, "after a victory the egg rests, except in debug mode");
        float Feels(DragonMove move, float degrees, float meters) => ArenaFight.Share(move, meters * MathF.Cos(Mathf.DegToRad(degrees)), meters * MathF.Sin(Mathf.DegToRad(degrees)));
        check(Feels(DragonMove.Breath, 30, 40) == 1f && Feels(DragonMove.Breath, -30, 40) == 1f && Feels(DragonMove.Breath, 60, 20) == .25f && Feels(DragonMove.Breath, 180, 2) == .25f && Feels(DragonMove.Breath, 0, 55) == .25f && Feels(DragonMove.Breath, 0, 70) == 0f,
            "the breath strikes a cone, and a quarter of it everybody else near, also under the belly");
        check(Feels(DragonMove.Snap, 15, 40) == 1f && Feels(DragonMove.Snap, 30, 20) == .25f, "the snapped breath is narrower");
        check(Feels(DragonMove.Buffet, 90, 15) == 1f && Feels(DragonMove.Buffet, 115, 15) == 0f && Feels(DragonMove.Rake, 180, 15) == 1f && Feels(DragonMove.Rake, 115, 15) == 0f && Feels(DragonMove.Rake, 0, 5) == 0f, "wings strike ahead and beside, the tail behind, and the flank between them is free");
        int Lasts(Func<int, float> percent) { float sum = 0; int n = 0; while (sum < 100f) sum += percent(n++); return n; }
        check(Lasts(ArenaFight.ClashPercent) == 8 && Lasts(ArenaFight.UnevenPercent) == 10, "without healing 8 blasts kill when they are too close, and 10 when they are uneven");
        foreach (var d in ArenaFight.Both)
        {
            var home = Game.Combat.MobClassDatabase.Find(d.Type, d.Key.Split('/')[0], d.Name, 55);
            var bare = ArenaFight.Bare(home);
            check(home.Spells.Entries.Count > 0 && home.Has(Game.Combat.MobSpecial.Summon) && bare.Spells.Entries.Count == (d.Type == ArenaFight.Vox ? 2 : 0) && bare.Spells.Entries.All(e => e.Use == Game.Combat.MobSpellUse.Heal) && (d.Type != ArenaFight.Vox || bare.MaxMana(55) == home.MaxMana(55)) && bare.Spells.Proc == null && !bare.Has(Game.Combat.MobSpecial.Summon) && !bare.Has(Game.Combat.MobSpecial.NoSpellsFromAfar),
                $"{d.Name} brings none of the abilities from home ({string.Join(", ", home.Specials.Keys)}; here {string.Join(", ", bare.Specials.Keys)})");
        }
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
        check(top > 38f && game.Actors.FlightCount == 0, $"it rose {top:0} m and is gone after {(Time.GetTicksMsec() - began) / 1000f:0.0} s");
        int whose = Array.IndexOf(ArenaFight.Both, dragon);
        await until(() => game.Heard.Count >= ArenaFight.Farewell[whose].Length, "its last words", 14);
        check(game.Heard.Count == ArenaFight.Farewell[whose].Length && game.Heard.All(l => l.StartsWith(npc.Name)), $"it speaks {game.Heard.Count} times on its way out");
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

    /// <summary>They go for whoever has not beaten both alone, whatever a tank does, and strike them four times as hard.</summary>
    private static async Task Unproven(WorldSession world, GameplaySession game, SpawnedNpc[] both, Action<bool, string> check, Func<Func<bool>, string, double, Task> until)
    {
        var marks = game.QuestRecord.Memory.Marks;
        var key = marks.First(m => m.Key.StartsWith(ArenaFight.Both[1].Mark));
        bool deathless = game.Character.DebugUnkillable;
        game.Character.DebugUnkillable = true;
        game.ChatInput("/bot 1 warrior");
        await until(() => game.TestPlayers.Any(), "a tank", 20);
        world.Player!.TeleportTo(game.RingMiddle + new Vector3(0, .5f, 14));
        for (int i = 0; i < 2; i++) game.HastenMove(i, null);
        game.Combat.Anger(game.MobOf(both[0])!);
        await until(() => both.All(n => game.MobOf(n)!.Aggroed), "both to attack", 10);
        var mob = game.MobOf(both[0])!;
        var tank = game.TankForTest;
        tank.Anger(mob, 5000f);
        check(mob.Holder == tank, "with both beaten, a tank holds a dragon");
        int blow = 0;
        void Felt(CombatMob by, int damage) => blow = damage;
        game.Combat.DamageReceived += Felt;
        int Strike() { blow = 0; game.Combat.DragonStrike(mob, "a check", Game.Combat.ResistType.None, 40, 0f, null, (_, _, _) => 1f, 0f, 0f); return blow; }
        int usual = Strike();
        marks.Remove(key.Key);
        game.TickForTest(.1f, 2);
        check(both.All(n => game.MobOf(n)!.Holder == null), "whoever has not beaten both is hunted by both");
        tank.Anger(mob, 50000f);
        tank.Taunted(mob, false);
        game.TickForTest(.1f, 2);
        check(mob.Holder == null, "no taunt gets a dragon away from them");
        int hard = Strike();
        check(usual > 0 && hard == usual * 4, $"a blow of {usual} takes {hard}");
        check(game.Heard.Any(l => l.Contains(game.Character.Name)), "the dragon says why: " + game.Heard.LastOrDefault(l => l.Contains(game.Character.Name)));
        game.Combat.DamageReceived -= Felt;
        marks[key.Key] = key.Value;
        game.TickForTest(.1f, 2);
        tank.Anger(mob, 1f);
        check(mob.Holder == tank, "with the key it is as before");
        game.ChatInput("/bot clear");
        game.Character.DebugUnkillable = deathless;
        game.Character.RestoreAll();
        world.Player.TeleportTo(game.EggAt + new Vector3(3, .3f, 3));
        await until(() => !both.Any(n => game.MobOf(n)!.Aggroed) || true, "", 1);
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
        check(game.Gate.Visible && fight.Phase == ArenaPhase.Quiet, "the egg asks whether to fight in private");
        game.Gate.OpenForTest.EmitSignal(BaseButton.SignalName.Pressed);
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
        check(game.Heard.Count(l => l.Contains("shouts, '")) >= ArenaFight.Welcome.Length, "they have said all their lines on the way in");
        check(both.All(n => game.MobOf(n) is { MaxHp: ArenaFight.Health }) && game.MobOf(both[0])!.Spells.Count == 0 && game.MobOf(both[1]) is { Spells.Count: 2, Mana: 2300, MaxMana: 2300 }, "they have their own strength, and only Vox her heals and mana from home");
        check(game.CaptureWorld("").Dragons is [1f, 1f], "the save of the zone knows that they are here");
        await Unproven(world, game, both, check, until);
        await Moves(world, game, both, check, until, capture);
        void Cut(int i, float to) => game.Combat.DamageMob(game.MobOf(both[i])!, (int)(game.MobOf(both[i])!.Hp - ArenaFight.Health * to / 100f), "a check");
        game.MobOf(both[1])!.Mana = 0;
        Cut(0, 1.8f);
        Cut(1, 1.9f);
        await until(() => game.MobOf(both[0])!.LeastHp == 0 && game.MobOf(both[1])!.LeastHp == 0, "both to be nearly beaten", 5);
        game.Combat.DamageMob(game.MobOf(both[0])!, 5000, "a check");
        check(!both[0].IsAlive && game.Actors.FlightCount == 0 && game.Loot.Pending.Any(c => c is { Chest: false } && c.Name == both[0].Name), "here Nagafen dies and leaves his body");
        await Picture(world, capture, "fight-fall", middle + new Vector3(12, 10, 42), new Vector3(both[0].WorldX, both[0].WorldY + 4, both[0].WorldZ), 75);
        await until(() => game.CaptureWorld("").Dragons is [0f, > 0f and < .02f], "the save to know who is left", 3);
        check(fight.Phase == ArenaPhase.Fighting && both[1].IsAlive, "Vox fights on");
        await until(() => true, "", 1);
        await until(() => game.MobOf(both[1])!.LeastHp == 0, "a tick", 1);
        game.TickForTest(.05f, 1);
        int left = game.MobOf(both[1])!.Hp;
        game.MobOf(both[1])!.Mana = 400;
        await until(() => game.MobOf(both[1])!.Hp > left + 5000, "her last heal", 25);
        check(true, "with mana left she still heals after Nagafen has fallen");
        game.Combat.DebugKill(game.MobOf(both[1])!);
        await until(() => fight.Phase == ArenaPhase.Quiet, "the end", 3);
        check(fight.Rests && game.CaptureWorld("").EggReadyMs == fight.ReadyMs, "the egg rests, and the save of the zone knows");
        await until(() => ArenaFight.Both.All(d => game.Content.FindNpc(d.Id) == null), "the dragons to be cleared away", 10);
        player.TeleportTo(egg + new Vector3(3, .3f, 3));
        game.TouchEgg();
        check(fight.Phase == ArenaPhase.Quiet, "nobody can call them again now");
        await until(() => game.Egg!.Life == 0f, "the egg to go dark", 10);
        await Picture(world, capture, "egg-dark", egg + new Vector3(1.4f, 1.7f, 3.4f), egg + Vector3.Up * 1.1f, 55);
        // A zone that stops with both of them there has them again when it starts.
        fight.ReadyMs = 0;
        var saved = game.CaptureWorld("");
        check(saved.Dragons == null, "a zone without them saves none");
        game.BringBackForTest([.5f, .4f]);
        await until(() => fight.Phase == ArenaPhase.Fighting && ArenaFight.Both.All(d => game.Content.FindNpc(d.Id) is { } n && game.MobOf(n)!.Hp == ArenaFight.Health), "both from the save", 5);
        check(true, "both come back from the save, whole");
        game.TouchEgg();
        check(fight.Phase == ArenaPhase.Fighting, "the egg does nothing while they are here");
    }

    /// <summary>Each move by itself, what it does to a player, and what the raid is punished for.</summary>
    private static async Task Moves(WorldSession world, GameplaySession game, SpawnedNpc[] both, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<string, double, Task>? capture)
    {
        var fight = game.DragonFight!;
        var player = world.Player!;
        Vector3 middle = game.RingMiddle;
        Vector3 At(int i) => new(both[i].WorldX, both[i].WorldY, both[i].WorldZ);
        Vector3 Beside(int i, float degrees, float meters) => At(i) + new Vector3(MathF.Sin(both[i].Yaw + Mathf.DegToRad(degrees)), .02f, MathF.Cos(both[i].Yaw + Mathf.DegToRad(degrees))) * meters;
        var deeds = new List<DragonDeed>();
        var hurt = new List<int>();
        var thrown = 0;
        game.DragonActed += d => { deeds.Add(d); if (d.Lands && d.Percent == 0f) GD.Print($"DRAGONS info {ArenaFight.Both[d.Who].Name}: {d.Move}"); };
        game.Combat.DamageReceived += (mob, amount) => { if (ArenaFight.Flies(mob.DefId)) hurt.Add(amount); };
        game.Combat.PlayerThrown += (_, _, _) => thrown++;
        player.TeleportTo(middle + new Vector3(0, .5f, 12));
        await until(() => both.All(n => game.MobOf(n)!.Aggroed), "both to attack", 10);
        check(true, "both attack whoever comes onto the platform");
        // Held in place, so that only the moves count.
        foreach (var n in both)
        {
            game.MobOf(n)!.AttackTimer = 600;
            game.MobOf(n)!.Effects.Add(new ActiveEffect { Id = "check:root", Name = "Held", IsRoot = true, IsDebuff = true, DurationSeconds = 900, RemainingSeconds = 900 });
        }
        game.HastenMove(0, null);
        game.HastenMove(1, null);
        int number = 0;
        foreach (var (move, degrees, meters, share) in new[]
        {
            (DragonMove.Breath, 0f, 25f, 1f), (DragonMove.Breath, 0f, 3f, 1f), (DragonMove.Snap, 0f, 24f, 1f), (DragonMove.Buffet, 0f, 12f, 1f), (DragonMove.Rake, 180f, 12f, 1f),
        })
        {
            int who = number++ % 2;
            game.LooksForTest = move == DragonMove.Rake ? both[who].Yaw : null;
            var spot = Beside(who, degrees, meters);
            player.TeleportTo(spot);
            foreach (var n in both) game.MobOf(n)!.AttackTimer = 600;
            await until(() => player.GlobalPosition.DistanceTo(spot) < 2f, "the player's place", 3);
            deeds.Clear();
            game.HastenMove(who, move);
            float health = 0;
            await until(() => deeds.Any(d => !d.Lands && d.Move == move), $"the warning of {move}", 8);
            bool warned = !deeds.Any(d => d.Lands && d.Move == move);
            player.TeleportTo(spot);
            hurt.Clear();
            if (capture != null && !deeds.Any(d => d.Lands)) await Picture(world, capture, $"move-{number}-{move}-a", At(who) + new Vector3(14, 12, 40), At(who) + Vector3.Up * 6f, 75);
            await until(() => deeds.Any(d => d.Lands && d.Move == move), $"{move}", 8);
            health = hurt.Sum();
            if (capture != null) for (int shot = 0; shot < 2; shot++) { await capture("wait", .25); await Picture(world, capture, $"move-{number}-{move}-{(char)('b' + shot)}", At(who) + new Vector3(14, 12, 40), At(who) + Vector3.Up * 6f, 75); }
            check(warned && health > 0, $"{move} by {both[who].Name}: a warning first, then {health:0} damage");
            game.HastenMove(who, null);
        }
        game.LooksForTest = null;
        check(thrown >= 2, "wings and tail throw the player back");
        // Too close, and apart again.
        deeds.Clear();
        hurt.Clear();
        game.PutDragon(both[0], middle + new Vector3(10, 0, 0));
        game.PutDragon(both[1], middle - new Vector3(10, 0, 0));
        player.TeleportTo(middle + new Vector3(0, .05f, 16));
        await until(() => deeds.Count(d => d.Move == DragonMove.Clash) >= 4, "the blasts", 10);
        var blasts = deeds.Where(d => d.Move == DragonMove.Clash).ToList();
        check(blasts.Zip(blasts.Skip(1)).All(p => p.Second.Percent > p.First.Percent && p.First.Who != p.Second.Who) && hurt.Count >= 4 && hurt[^1] > hurt[0], $"too close to each other they strike everyone, harder each time ({string.Join(", ", hurt)} of {game.Character.MaxHp})");
        await Picture(world, capture, "clash", middle + new Vector3(8, 14, 60), middle + Vector3.Up * 8f, 75);
        game.PutDragon(both[0], middle + new Vector3(40, 0, 0));
        await until(() => !game.DragonsClash, "peace between them", 3);
        int count = deeds.Count(d => d.Move == DragonMove.Clash);
        ulong now = Time.GetTicksMsec();
        await until(() => Time.GetTicksMsec() - now > 2200, "a moment", 5);
        check(deeds.Count(d => d.Move == DragonMove.Clash) == count, "apart they stop");
        // Uneven wounds.
        game.Combat.DamageMob(game.MobOf(both[0])!, ArenaFight.Health * 19 / 1000, "a check");
        now = Time.GetTicksMsec();
        await until(() => Time.GetTicksMsec() - now > 3600, "a moment", 6);
        check(!deeds.Any(d => d.Move == DragonMove.Uneven), "1.9 percent apart they bear it");
        game.Combat.DamageMob(game.MobOf(both[0])!, ArenaFight.Health * 30 / 1000, "a check");
        await until(() => deeds.Count(d => d.Move == DragonMove.Uneven) >= 2, "the blasts for uneven wounds", 10);
        check(true, "4.9 percent apart they strike everyone");
        game.Combat.DamageMob(game.MobOf(both[1])!, ArenaFight.Health * 40 / 1000, "a check");
        await until(() => !game.DragonsUneven, "even wounds", 3);
        check(true, "even again they stop");
        // Vox heals herself as at home, for as long as she has mana.
        var vox = game.MobOf(both[1])!;
        vox.Hp = ArenaFight.Health * 45 / 100;
        await until(() => vox.Casting is { Id: 13 or 9 }, "her heal", 10);
        check(vox.Casting!.Id == 13 && vox.CastRemaining > 9f, "at half her health Vox begins Complete Healing");
        int full = vox.Mana;
        await until(() => vox.Casting == null, "the end of her spell", 14);
        check(vox.Hp >= ArenaFight.Health * 80 / 100 && vox.Mana <= full - 380, $"it gives her {vox.Hp - ArenaFight.Health * 45 / 100} health and takes her {full - vox.Mana} mana");
        (vox.Hp, vox.Mana) = (ArenaFight.Health * 45 / 100, 0);
        now = Time.GetTicksMsec();
        await until(() => Time.GetTicksMsec() - now > 24000 || vox.Casting != null, "a moment", 30);
        check(vox.Casting == null && vox.Hp <= ArenaFight.Health * 45 / 100, "without mana she cannot");
        game.Combat.DamageMob(game.MobOf(both[0])!, 500_000, "a check");
        check(both[0].IsAlive && game.MobOf(both[0])!.Hp == ArenaFight.Health / 100, "one cannot be killed while the other is strong");
        // Far from home, and then left alone.
        foreach (var n in both) game.MobOf(n)!.Effects.Clear();
        int wounded = game.MobOf(both[1])!.Hp;
        game.PutDragon(both[1], middle + new Vector3(-95, 0, 20));
        player.TeleportTo(middle + new Vector3(-100, 1f, 20));
        now = Time.GetTicksMsec();
        await until(() => Time.GetTicksMsec() - now > 1500, "a moment", 5);
        check(game.MobOf(both[1]) is { Aggroed: true } far && far.Hp == wounded, $"{Planar(At(1), middle):0} m from the middle it does not give up");
        player.TeleportTo(game.EggAt + new Vector3(3, .3f, 3));
        game.Combat.LoseAll();
        await until(() => both.All(n => game.MobOf(n) is { Aggroed: false, Hp: ArenaFight.Health }), "both to be whole again", 40);
        check(fight.Phase == ArenaPhase.Fighting && both.All(n => n.IsAlive), "when nobody is left they stay, whole again");
        static float Planar(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();
    }

    /// <summary>A raid of test players fights both. CAMP_CHECK_DRAGONS is the order that brings them, such as "best 50".</summary>
    private static async Task Raid(WorldSession world, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, string order, Func<string, double, Task>? capture)
    {
        var game = world.Gameplay!;
        var fight = game.DragonFight!;
        if (int.TryParse(order.Split(' ')[^1], out int level) && level > 50) Expansions.Set(level > 60 ? Expansions.PlanesOfPower : Expansions.Velious);
        Vector3 middle = game.RingMiddle;
        var camp = game.EggAt.Lerp(middle, .45f);
        camp.Y = world.ClosestFloor(camp.X, camp.Z, middle.Y, 40f, middle.Y);
        world.Player!.TeleportTo(camp + Vector3.Up * .1f);
        await until(() => world.Player.IsGrounded, "the ground", 10);
        game.TickForTest(.5f, 5);
        // Or both dragons would hunt the player before anybody else.
        foreach (var d in ArenaFight.Both) ArenaFight.Note(game.QuestRecord.Memory, d.Type);
        // RAID_SIZE_LORE=new: they do not know the rules of this fight. RAID_SIZE_SLOW as in RaidSizeChecks. Whoever falls stays down.
        if (Enum.TryParse(OS.GetEnvironment("RAID_SIZE_LORE"), true, out GameplaySession.Lore lore)) GameplaySession.LoreForTest = lore;
        if (float.TryParse(OS.GetEnvironment("RAID_SIZE_SLOW"), System.Globalization.CultureInfo.InvariantCulture, out float slow)) GameplaySession.SlownessForTest = slow;
        GameplaySession.FallenStayForTest = true;
        // Whoever comes here has magic weapons. Plain steel, which medium gear at 50 would be otherwise, cannot hurt a dragon.
        Game.Items.SummonGear.SpoilsForTest = new HashSet<string>();
        game.SummonWholeRaidForTest(false, order, ClassId.Monk);
        check(game.TestPlayers.Count() >= 24, $"{game.TestPlayers.Count()} test players");
        // They dress for the fight first.
        for (int i = 0; i < 120; i++) game.TickForTest(.5f, 5);
        game.BringBackForTest([1f, 1f]);
        game.TickForTest(.1f, 1);
        var both = ArenaFight.Both.Select(d => game.Content.FindNpc(d.Id)!).ToArray();
        var moves = new Dictionary<DragonMove, int>();
        float seconds = 0;
        var gathered = new Dictionary<(int Who, DragonMove Move), List<float>>();
        game.DragonActed += d =>
        {
            if (d.Lands) moves[d.Move] = moves.GetValueOrDefault(d.Move) + 1;
            else (gathered.TryGetValue((d.Who, d.Move), out var times) ? times : gathered[(d.Who, d.Move)] = []).Add(seconds);
        };
        float closest = 999, worst = 0;
        int deaths = 0;
        var fell = new Dictionary<ClassId, int>();
        foreach (float m in new[] { 20f, 30f, 40f, 48f, 58f, 70f, 90f }) GD.Print($"DRAGONS info {m} m out the floor is {game.PostFloor(0, m):0.0} and {game.PostFloor(1, m):0.0}, in the middle {middle.Y:0.0}");
        var up = game.TestPlayers.ToDictionary(b => b.State, _ => true);
        var began = Time.GetTicksMsec();
        while (fight.Phase == ArenaPhase.Fighting && seconds < 1200 && deaths < game.TestPlayers.Count() && Time.GetTicksMsec() - began < 90_000)
        {
            var (cast, hpBefore) = (game.MobOf(both[1])?.Casting, game.MobOf(both[1])?.Hp ?? 0);
            game.TickForTest(.5f, 5);
            seconds += .5f;
            if (game.MobOf(both[1]) is { IsAlive: true } she && she.Casting != cast)
                GD.Print($"DRAGONS info {seconds} s: enchanters {string.Join("+", game.TestPlayers.Where(b => b.State.Class == ClassId.Enchanter).Select(b => b.State.Mana))}, Vox {(she.Casting != null ? "begins " + she.Casting.Name : $"ends {cast!.Name}, health {hpBefore} to {she.Hp}")}, {she.Mana} mana, {she.HitsWhileCasting} hits");
            foreach (var (_, state) in game.TestPlayers) { if (up.GetValueOrDefault(state) && !state.IsAlive) { deaths++; fell[state.Class] = fell.GetValueOrDefault(state.Class) + 1; } up[state] = state.IsAlive; }
            float[] left = both.Select(n => game.MobOf(n) is { IsAlive: true } m ? 100f * m.Hp / m.MaxHp : 0f).ToArray();
            if (both.All(n => game.MobOf(n) is { Aggroed: true })) closest = MathF.Min(closest, new Vector2(both[0].WorldX - both[1].WorldX, both[0].WorldZ - both[1].WorldZ).Length());
            worst = MathF.Max(worst, MathF.Abs(left[0] - left[1]));
            if (seconds == 90) GD.Print("DRAGONS info " + string.Join(", ", game.TestPlayers.Select(b => $"{b.State.Class} {b.State.MaxHp} {b.State.Mana}/{b.State.MaxMana}")) + "; fallen: " + string.Join(", ", fell));
            if (seconds % 10 == 0 && (seconds < 60 || seconds % 30 == 0)) GD.Print($"DRAGONS info {seconds} s: Nagafen {left[0]:0.0}%, Vox {left[1]:0.0}%, {new Vector2(both[0].WorldX - both[1].WorldX, both[0].WorldZ - both[1].WorldZ).Length():0} m apart, Vox's mana {game.MobOf(both[1])?.Mana}, {game.TestPlayers.Count(b => b.State.IsAlive)} up, {deaths} deaths, {game.TestPlayers.Count(b => new Vector2(b.Actor.WorldX - middle.X, b.Actor.WorldZ - middle.Z).Length() < 75)} near, {string.Join(" ", moves.Select(m => $"{m.Key} {m.Value}"))}");
        }
        float Off((int Who, DragonMove Move) key, float at) { float every = ArenaFight.Times(key.Move).Every, over = (at - gathered[key][0]) % every; return MathF.Min(over, every - over); }
        check(gathered.Count == 8 && gathered.All(g => g.Value.All(at => Off(g.Key, at) <= ArenaFight.Patience + .6f)), "every move comes at its fixed times: " + string.Join("; ", gathered.Select(g => $"{ArenaFight.Both[g.Key.Who].Name} {g.Key.Move} {string.Join(" ", g.Value.Take(5))}")));
        check(fight.Phase == ArenaPhase.Quiet && both.All(n => !n.IsAlive), $"a raid ({order}) beats both in {seconds:0} s with {deaths} deaths, at most {worst:0.0} percent apart and never nearer than {closest:0} m: {string.Join(", ", moves.Select(m => $"{m.Value} {m.Key}"))}");
    }

    internal static async Task Online(CampCheckApp app, OnlineClient friend, string character, PlayerLook look, Action<string> tell, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        var states = new Dictionary<string, CreatureState>();
        var bodies = new List<SharedBody>();
        (ArenaPhase Phase, float Since, bool Rests)? heard = null;
        var died = new List<bool>();
        var moves = new List<DragonDeed>();
        var shouts = new List<string>();
        string told = "";
        friend.Shared += (kind, r) =>
        {
            if (kind == Msg.Creatures) { r.ReadBoolean(); for (int n = r.ReadUInt16(); n > 0; n--) { var s = CreatureState.Read(r); states[s.Id] = s; } }
            else if (kind == Msg.Egg) heard = ((ArenaPhase)r.ReadByte(), r.ReadSingle(), r.ReadBoolean());
            else if (kind == Msg.Bodies) for (int n = r.ReadUInt16(); n > 0; n--) bodies.Add(SharedBody.Read(r));
            else if (kind == Msg.Died) { r.ReadUInt16(); r.ReadByte(); died.Add(r.ReadBoolean()); }
            else if (kind == Msg.Told) { r.ReadByte(); shouts.Add(told = r.ReadString()); }
            else if (kind == Msg.DragonMoves) moves.Add(new(r.ReadByte(), (DragonMove)r.ReadByte(), r.ReadBoolean(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle()));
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
        await until(() => game.Heard.Count > 0, "what he shouts", 3);
        check(game.Heard[0].Contains("ENOUGH!"), "in a shared zone he speaks as well");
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
        await until(() => moves.Any(m => !m.Lands) && moves.Any(m => m.Lands), "a move at the friend's", 30);
        check(true, $"the friend's game hears of their moves ({string.Join(", ", moves.Select(m => $"{m.Move}{(m.Lands ? "" : " begins")}").Distinct())})");
        check(shouts.Count(t => t.Contains("shouts, '")) >= 4, "and of what they shout");
        // Her mana is the same for everybody, whoever drains it.
        var vox = game.MobOf(both[1])!;
        int had = vox.Mana;
        friend.Tell(Msg.Drain, w => { w.Write(both[1].Number); w.Write(1800); });
        await until(() => vox.Mana <= had - 1700, "word of the drained mana", 5);
        check(true, $"when the friend drains Vox, she has {vox.Mana} of {vox.MaxMana} mana in the player's game too");
        game.Combat.DamageMob(vox, (int)(ArenaFight.Health * .55f), "a check");
        await until(() => vox.Mana < 200 && vox.Hp > ArenaFight.Health * 6 / 10, "her heal on the server", 40);
        check(true, $"she heals to {vox.Hp} on the server and has {vox.Mana} mana left");
        friend.Tell(Msg.Drain, w => { w.Write(both[1].Number); w.Write(2300); });
        await until(() => vox.Mana == 0, "the last of her mana", 5);
        // The friend has not beaten both, stands there and does nothing.
        await until(() => both.All(n => game.MobOf(n)!.Holder == null), "both to be after the player, about whom the server knows both victories", 10);
        friend.Move(game.MoveNow());
        friend.Tell(Msg.Proven, w => w.Write(false));
        await until(() => both.All(n => game.MobOf(n)!.Holder != null), "both to turn to the friend, who has not beaten both", 10);
        await wait(3);
        check(both.All(n => game.MobOf(n)!.Holder != null), "and to stay with them, whatever the player does");
        check(shouts.Any(t => t.Contains(look.Name)), "they say why");
        friend.Tell(Msg.Proven, w => w.Write(true));
        foreach (var dragon in both) game.Combat.DamageMob(game.MobOf(dragon)!, game.MobOf(dragon)!.Hp - (int)(ArenaFight.Health * .015f), "a check");
        await until(() => both.All(n => game.MobOf(n)!.Hp <= ArenaFight.Health * .02f), "both to be nearly beaten", 10);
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
