using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Of what Kerafyrm drops, a world has a single one. CAMP_CHECK_FEEL_ONLY=relic alone, CAMP_CHECK_ONLINE_ONLY=relic on a server, both with --zone sleeper. docs/reference/sleepers-tomb.md.</summary>
internal static class RelicChecks
{
    private static string It => Relic.Id!;

    private static void Rules(Action<bool, string> Check)
    {
        string folder = Path.Combine(CharacterSave.TestFolder!, "relic-a"), other = Path.Combine(CharacterSave.TestFolder!, "relic-b");
        var book = Relic.Open(folder, (other, "w"), out bool lost);
        Check(!book.Taken && !lost && !File.Exists(Path.Combine(folder, "relic.json")), "at first nobody has it");
        Check(book.Offer("one") && book.Offer("two") && book.Take("one", "One") && !book.Take("two", "Two") && !book.Offer("three"), "the first of two gets it, and then it is over");
        Check(Relic.Open(folder, (other, "w"), out lost) is { Taken: true, Winner: "one", Given: false } && !lost, "a restart knows it, and that it is still on its way");
        foreach (string path in Directory.GetFiles(folder)) File.Delete(path);
        Check(Relic.Open(folder, (other, "w"), out lost) is { Taken: true, Winner: "one" } && lost, "a folder from an old backup does not make another");
        Check(Relic.Open(folder, (other, "w"), out lost).Taken && !lost, "and knows it from then on");
        Directory.Delete(other, true);
        Check(Relic.Open(folder, (other, "w"), out _).Taken && Directory.GetFiles(other).Length > 0, "a lost second note is written again");

        string Save(object what) => System.Text.Json.JsonSerializer.Serialize(what);
        var thing = new InventoryItem { Id = It };
        var bag = new InventoryItem { Id = "field_pouch", Slots = [null, thing] };
        string packed = Save(new { Pack = new { Root = new InventoryItem { Slots = [bag, null] } }, Gear = new { Chest = "x" } });
        Check(Relic.IsIn(packed) && !Relic.IsIn(Relic.Without(packed)) && Relic.Without(packed).Contains("field_pouch"), "it is found in a bag and taken out of an old save");
        Check(Relic.IsIn(Save(new { Gear = new { Chest = It } })) && !Relic.IsIn(Relic.Without(Save(new { Gear = new { Chest = It } }))), "also when it is worn");
        Check(!Relic.IsIn(Save(new { ZoneLoot = new { sleeper = new[] { new { Drops = new[] { thing } } } }, NotForSale = new[] { It } })), "on a corpse it is nobody's");
    }

    // ------------------------------------------------------------------------------------------------ alone

    internal static async Task<bool> Alone(CampCheckApp app, GameplaySession first)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"RELIC {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        Check(Relic.Id != null && ItemDatabase.Get(It) is { IsNoDrop: false, IsLore: true }, "the breastplate exists, and it can be traded");
        Rules(Check);
        GameplaySession Game() => app.World!.Gameplay!;
        async Task<bool> Until(Func<bool> done, double seconds)
        {
            double end = Time.GetTicksMsec() + seconds * 1000;
            while (!done() && Time.GetTicksMsec() < end) await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            return done();
        }
        async Task Arrive(Func<WorldSession, bool> there, string what)
        {
            if (!await Until(() =>
            {
                if (app.World is { Gameplay: { } g }) g.Character.DebugUnkillable = true;
                return app.World is { Gameplay: not null } w && there(w) && !app.Entering;
            }, 90)) throw new TimeoutException(what);
            app.World!.Player!.SetDebugMovement(true, true);
            await Until(() => false, 1.5);
        }
        int Has() => Game().Character.Inventory.AllIds().Count(i => i == It);
        int Lies() => Game().Loot.Pending.Sum(c => c.Drops.Count(d => d.Id == It));
        int Living(params int[] types) => Game().Content.Npcs.Count(n => n.IsAlive && types.Contains(n.Def.NpcTypeId));
        WardDomeNode? Dome() => Game().Doors?.All.Select(d => d.Body.GetNodeOrNull<WardDomeNode>("WardDome")).FirstOrDefault(d => d != null);
        async Task<bool> Wake()
        {
            foreach (int type in Awakening.Warders)
                if (Game().Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Def.NpcTypeId == type) is { } warder) Game().Content.NotifyNpcKilled(warder.Id);
            return await Until(() => Game().AwakeSleeper != null, 60);
        }
        async Task<bool> Fell()
        {
            Game().Content.NotifyNpcKilled(Game().AwakeSleeper!.Id);
            return await Until(() => Game().AwakeSleeper == null, 5);
        }
        first.Character.DebugUnkillable = true;
        Check(Living(Awakening.Warders) == 4 && Dome() is null or { Stands: true }, "four warders, and the sphere stands");
        Check(await Wake(), "the fourth warder dies, and he wakes");
        if (Dome() is { } dome) Check(await Until(() => dome.Broken >= 1 && !dome.Visible, 8), "his real waking breaks the sphere");
        Check(await Fell() && Lies() == 1 && Has() == 0 && Game().RelicForTest is { Taken: false }, "he dies, it lies on his corpse, and nobody has it yet");
        Game().Loot.Take(It);
        Game().Loot.Take(It);
        Check(await Until(() => Has() == 1 && Game().RelicForTest is { Taken: true, Given: true }, 10) && Lies() == 0, "whoever takes it has one, and none is left");

        // A private copy begins anew, although it is over in the open world.
        var gate = RaidGates.Of("sleeper")!;
        async Task Outside()
        {
            await app.TravelAsync(app.World!, gate.Out.Zone, gate.Out);
            await Arrive(w => w.Place == gate.Out.Zone, "the zone in front");
            Game().Character.SetLevel(65);
        }
        async Task Enter() { Game().AskForCopy(gate); await Arrive(w => w.Copy != null, "the copy"); }
        await Outside();
        await Enter();
        string copy = app.World!.Place;
        Check(Living(Awakening.Warders) == 4 && Living(Awakening.Sleeper) == 1 && Game().AwakeSleeper == null, "in a private copy all of them are there, and he sleeps");
        Check(await Wake(), "there he wakes too");
        long over = Awakening.Of(WorldSave.DirectoryPath).OverMs;
        await Outside();
        await Enter();
        GD.Print($"T {copy} {app.World!.Place} {Game().RaidPlaces.GetValueOrDefault("sleeper")} waits {string.Join(",", Game().RaidWaits)} debug {Game().Escape.DebugEnabled} {string.Join(" ", Directory.GetFiles(WorldSave.DirectoryPath).Select(Path.GetFileName))} warders {Living(Awakening.Warders)}");
        Check(app.World!.Place == copy && await Until(() => Game().AwakeSleeper != null, 20) && Living(Awakening.Warders) == 0 && Living(Awakening.Sleeper) <= 1, "whoever comes back finds him awake, and the warders dead");
        await Until(() => false, 1);
        Check(await Fell() && Lies() == 0 && Has() == 1, "he dies, but there is no second breastplate");
        Check(Awakening.Of(WorldSave.DirectoryPath).OverMs == over && over > 0, "the open world has not heard of it");
        await Outside();
        await Enter();
        await Until(() => false, 3);
        Check(app.World!.Place == copy && Living([.. Awakening.Warders, Awakening.Sleeper]) == 0 && Game().AwakeSleeper == null, "in this copy he stays dead");
        await Outside();
        await app.TravelAsync(app.World!, gate.Zone, gate.In);
        await Arrive(w => w.Place == gate.Zone, "the open world's tomb");
        Check(Living([.. Awakening.Warders, Awakening.Sleeper]) == 0 && Dome() is null or { Stands: false }, "the open world's tomb is empty for good");
        return ok;
    }

    // ------------------------------------------------------------------------------------------------ on a server

    internal static async Task Online(CampCheckApp app, OnlineClient friend, string files, Func<Vector3, PlayerMove> At, Func<Func<Task>, Task> restart,
        Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        int Has() => Game().Character.Inventory.AllIds().Count(i => i == It);
        await Until(() => Game().HasCreatures, "the server's creatures", 60);
        Game().Character.DebugUnkillable = true;
        int given = 0, offered = 0;
        bool? gone = null;
        string news = "";
        void Listen(OnlineClient who)
        {
            who.Heard += (_, _, text, _) => { if (text.Contains("never be another")) news = text; };
            who.Shared += (kind, r) =>
            {
                long was = r.BaseStream.Position;
                if (kind == Msg.Deed && (Deed)r.ReadByte() == Deed.Give && r.ReadInt32() == Relic.Number) given++;
                if (kind == Msg.Died)
                {
                    r.ReadUInt16(); r.ReadByte(); r.ReadBoolean(); r.ReadBoolean();
                    for (int n = r.ReadByte(); n > 0; n--) if (r.ReadInt32() == Relic.Number) offered++;
                }
                r.BaseStream.Position = was;
            };
        }
        Listen(friend);
        void Hit(SpawnedNpc npc)
        {
            friend.Move(At(new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ)));
            friend.Tell(Msg.Hit, w => { w.Write(npc.Number); w.Write(5_000_000); w.Write(false); w.Write(false); w.Write(false); });
        }
        // Asking for it before there is one, and laying down a corpse that claims to have one.
        friend.Tell(Msg.Relic, _ => { });
        Remains Corpse() => new() { Name = "Kerafyrm", Model = "pri", Drops = [new() { Id = It }], X = 0, Y = 0, Z = 0 };
        void Lay(Remains what) => friend.Tell(Msg.Body, new SharedBody { What = what, Free = true }.Write);
        var forged = Corpse();
        forged.Copper = 5;
        Lay(forged);
        await Until(() => Game().Loot.Free.Any(c => c.Id == forged.Id), "a corpse that somebody made up", 10);
        Check(!Game().Loot.Free.Any(c => c.Drops.Any(d => d.Id == It)) && given == 0, "nobody gets one by asking or by making up a corpse");

        foreach (int type in Awakening.Warders)
        {
            SpawnedNpc? warder = Game().Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Def.NpcTypeId == type);
            if (warder == null) { Check(false, $"warder {type} is here"); continue; }
            Hit(warder);
            await Until(() => !warder.IsAlive, $"the death of {warder.Name}", 20);
        }
        await Until(() => Game().Content.Npcs.Any(n => n.IsAlive && Awakening.IsAwake(n)), "his waking", 60);
        var he = Game().Content.Npcs.First(n => n.IsAlive && Awakening.IsAwake(n));
        Hit(he);
        await Until(() => !he.IsAlive, "his death", 20);
        await Until(() => offered == 1, "the drop for whoever did most", 5);
        Check(given == 0 && Has() == 0, "it lies there, and nobody has it");
        // The friend leaves it to rot, and it becomes free for all.
        var corpse = Corpse();
        Lay(corpse);
        await Until(() => Game().Loot.Free.Any(c => c.Id == corpse.Id && c.Drops.Any(d => d.Id == It)), "the free corpse with it", 10);
        Game().Loot.Take(It);
        await Until(() => Has() == 1, "the breastplate in the pack", 15);
        await Wait(.6);
        Check(Game().Loot.Pending.Concat(Game().Loot.Free).All(c => c.Drops.All(d => d.Id != It)), "the player who takes it off a free corpse has it, and none is left");
        await Until(() => news != "", "word for everybody", 5);
        Check(news.Contains("Firsty"), "everybody hears who has it: " + news);
        friend.Tell(Msg.Relic, _ => { });
        var second = Corpse();
        second.Copper = 5;
        Lay(second);
        await Until(() => Game().Loot.Free.Any(c => c.Id == second.Id), "a second corpse", 10);
        await Wait(1);
        Check(given == 0 && Has() == 1 && friend.RelicGone && Game().Loot.Free.All(c => c.Drops.All(d => d.Id != It)), "the other, who killed him, comes too late");
        gone = friend.RelicGone;

        string own = Directory.GetFiles(Path.Combine(files, "characters"), "*.json").First(f => File.ReadAllText(f).Contains("Firsty"));
        async Task Back() { await Until(() => app.Reconnecting == null && !app.ChangingForTest && app.Online is { Connected: true } && app.World?.Gameplay is { HasCreatures: true, Online: not null, Reckoned: true }, "the way back", 150); await Wait(2); }
        await Until(() => Relic.IsIn(File.ReadAllText(own)), "the save with it", 20);
        await restart(() => Task.CompletedTask);
        await Back();
        Check(Has() == 1 && app.Online!.RelicGone, "after a crash of the server it is there once");
        // The folder of a backup from before: neither the note nor the character know of it.
        await restart(() =>
        {
            foreach (string path in Directory.GetFiles(files, "relic.json*")) File.Delete(path);
            foreach (string path in Directory.GetFiles(Path.Combine(files, "characters"))) File.WriteAllText(path, Relic.Without(File.ReadAllText(path)));
            return Task.CompletedTask;
        });
        await Back();
        Check(Has() == 1, $"after a backup from before it is with the same player, once ({Has()})");
        Check(app.Online!.RelicGone && File.ReadAllText(Path.Combine(files, "relic.json")).Contains("\"Given\":true"), "and nobody else can get one");
    }
}
