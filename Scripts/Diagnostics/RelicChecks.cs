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
    private static string It => DroppedItems.FindId(Relic.Number)!;

    private static void Rules(Action<bool, string> Check)
    {
        string folder = Path.Combine(CharacterSave.TestFolder!, "relic-a"), other = Path.Combine(CharacterSave.TestFolder!, "relic-b");
        var book = Relic.Open(folder, (other, "w"), out var lost);
        Check(!book.Taken(7) && lost.Count == 0 && !File.Exists(Path.Combine(folder, "relic.json")), "at first nobody has it");
        Check(book.Take(7, "one", "One") != null && book.Take(7, "two", "Two") == null && book.Take(8, "two", "Two") is { } eight && (eight.Given = true), "the first of two gets it, and then it is over, but not for another item");
        book.Keep();
        Check(Relic.Open(folder, (other, "w"), out lost).Of(7) is { Winner: "one", Given: false } && lost.Count == 0, "a restart knows it, and that it is still on its way");
        foreach (string path in Directory.GetFiles(folder)) File.Delete(path);
        Check(Relic.Open(folder, (other, "w"), out lost).Of(7) is { Winner: "one" } && lost.Count == 2, "a folder from an old backup does not make another");
        Check(Relic.Open(folder, (other, "w"), out lost).Taken(7) && lost.Count == 0, "and knows it from then on");
        Directory.Delete(other, true);
        Check(Relic.Open(folder, (other, "w"), out _).Taken(7) && Directory.GetFiles(other).Length > 0, "a lost second note is written again");

        string Save(object what) => System.Text.Json.JsonSerializer.Serialize(what);
        var thing = new InventoryItem { Id = It };
        var bag = new InventoryItem { Id = "field_pouch", Slots = [null, thing] };
        string packed = Save(new { Pack = new { Root = new InventoryItem { Slots = [bag, null] } }, Gear = new { Chest = "x" } });
        bool In(string text) => Relic.IsIn(text, It);
        string Without(string text) => Relic.Without(text, It);
        Check(In(packed) && !In(Without(packed)) && Without(packed).Contains("field_pouch"), "it is found in a bag and taken out of an old save");
        string worn = Save(new { Gear = new { Chest = It } });
        Check(In(worn) && !In(Without(worn)), "also when it is worn");
        Check(!In(Save(new { ZoneLoot = new { sleeper = new[] { new { Drops = new[] { thing } } } }, NotForSale = new[] { It } })), "on a corpse it is nobody's");
    }

    // ------------------------------------------------------------------------------------------------ alone

    internal static async Task<bool> Alone(CampCheckApp app, GameplaySession first)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"RELIC {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        Check(Relic.Is(It) && ItemDatabase.Get(It) is { IsNoDrop: false, IsLore: true }, "the breastplate exists, and it can be traded");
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
        var omen = app.World!.Hud.Omen;
        async Task<bool> Slay()
        {
            foreach (int type in Awakening.Warders)
                if (Game().Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Def.NpcTypeId == type) is { } warder) Game().Content.NotifyNpcKilled(warder.Id);
            return await Until(() => Game().StirsForTest, 5);
        }
        // Every omen in its turn, and he sleeps until the last.
        async Task<bool> Stir(int from, long whole)
        {
            for (int i = from; i < Awakening.Omens.Length; i++)
            {
                if (i > 0) Game().StirForTest(i * whole / (Awakening.Omens.Length - 1) + 500);
                string told = "";
                if (!await Until(() => (told = app.World!.Hud.Omen.TextForTest) == Awakening.Omens[i], 20)) { GD.Print($"RELIC      omen {i} did not come, but: {told}"); return false; }
                if (i < Awakening.Omens.Length - 1 && Game().AwakeSleeper != null) { GD.Print($"RELIC      awake at omen {i}"); return false; }
            }
            return await Until(() => Game().AwakeSleeper != null, 60);
        }
        async Task<bool> Fell()
        {
            Game().Content.NotifyNpcKilled(Game().AwakeSleeper!.Id);
            return await Until(() => Game().AwakeSleeper == null, 5);
        }
        first.Character.DebugUnkillable = true;
        Check(Living(Awakening.Warders) == 4 && Dome() is null or { Stands: true }, "four warders, and the sphere stands");
        var way = RaidGates.Of("sleeper")!;
        Check(await Slay() && await Until(() => omen.TextForTest == Awakening.Omens[0], 5) && Game().AwakeSleeper == null, "the fourth warder dies, the first omen comes, and he sleeps on");
        await app.TravelAsync(app.World!, way.Out.Zone, way.Out);
        await Arrive(w => w.Place == way.Out.Zone, "the zone in front, while he stirs");
        Awakening.Of(WorldSave.DirectoryPath).StirMs -= Awakening.StirsMs / (Awakening.Omens.Length - 1);
        Check(await Until(() => app.World!.Hud.Omen.TextForTest == Awakening.Omens[1], 20), "the second is seen in another zone");
        // A world that was closed goes on where it was.
        var stirring = Awakening.Of(WorldSave.DirectoryPath);
        long left = stirring.StirMs - stirring.TickedMs;
        stirring.Keep();
        var later = System.Text.Json.JsonSerializer.Deserialize<Awakening.Book>(File.ReadAllText(Path.Combine(WorldSave.DirectoryPath, "awakening.json")))!;
        Check(later.Tick(later.TickedMs + 86_400_000) == 1 && Math.Abs(later.StirMs - later.TickedMs - left) < 2000, "a day with the game closed does not count");
        await app.TravelAsync(app.World!, way.Zone, way.In);
        await Arrive(w => w.Place == "sleeper", "the tomb, while he stirs");
        Check(Living(Awakening.Warders) == 0 && Living(Awakening.Sleeper) == 1 && Game().StirsForTest, "the warders stay dead, and he still sleeps");
        Check(await Stir(2, Awakening.StirsMs), "every omen comes in its turn, and he wakes with the last");
        if (Dome() is { } dome) Check(await Until(() => dome.Broken >= 1 && !dome.Visible, 8), "his real waking breaks the sphere");
        Check(await Fell() && Lies() == 1 && Has() == 0 && Game().FirstLooted(It) == null, "he dies, it lies on his corpse, and nobody has it yet");
        Game().Loot.Take(It);
        Game().Loot.Take(It);
        Check(await Until(() => Has() == 1 && Game().RelicForTest?.Of(Relic.Number) is { Given: true } && Game().FirstLooted(It) is { } first1 && first1.Name == Game().Character.Name && Math.Abs(first1.Ms - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) < 60_000, 10) && Lies() == 0, "whoever takes it has one, and none is left");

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
        Check(await Slay() && await Stir(0, Awakening.StirsInCopyMs), "there he wakes too, with the same omens in a fifth of the time");
        long over = Awakening.Of(WorldSave.DirectoryPath).OverMs;
        await Outside();
        await Enter();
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

    internal static async Task Online(CampCheckApp app, OnlineClient friend, string files, Func<Task<OnlineClient>> again, Action<string> server, Func<Vector3, PlayerMove> At, Func<Func<Task>, Task> restart,
        Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        int Has() => Game().Character.Inventory.AllIds().Count(i => i == It);
        await Until(() => Game().HasCreatures, "the server's creatures", 60);
        Game().Character.DebugUnkillable = true;
        int given = 0, offered = 0;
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
        friend.Tell(Msg.Relic, w => w.Write(Relic.Number));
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
        if (OS.GetEnvironment("CAMP_CHECK_RELIC") == "omens") { await Omens(); return; }
        await Until(() => Game().Content.Npcs.Any(n => n.IsAlive && Awakening.IsAwake(n)), "his waking", 120);
        var he = Game().Content.Npcs.First(n => n.IsAlive && Awakening.IsAwake(n));
        void Poke() => app.Online!.Tell(Msg.Hit, w => { w.Write(he.Number); w.Write(5); w.Write(false); w.Write(false); w.Write(false); });
        if (OS.GetEnvironment("CAMP_CHECK_RELIC") == "lost") { await Lost(); return; }
        if (OS.GetEnvironment("CAMP_CHECK_RELIC") == "dkp") { await Bids(); return; }
        // The player strikes once and is somewhere else when he dies, like somebody who has died and woken up at home.
        Poke();
        await Wait(1.5);
        ushort number = he.Number;
        bool there = false;
        async Task Leave() { await app.TravelAsync(app.World!, "gfaydark", null); there = true; }
        _ = Leave();
        while (!there || app.Entering || app.World?.ZoneCode != "gfaydark")
        {
            // The friend goes on, so it stays the same fight.
            friend.Tell(Msg.Hit, w => { w.Write(number); w.Write(1); w.Write(false); w.Write(false); w.Write(false); });
            await Wait(1);
        }
        await Wait(1);
        friend.Tell(Msg.Hit, w => { w.Write(number); w.Write(5_000_000); w.Write(false); w.Write(false); w.Write(false); });
        await Until(() => offered == 1, "the drop for whoever did most", 10);
        Check(given == 0 && Has() == 0, "it lies there, and nobody has it");
        await app.TravelAsync(app.World!, "sleeper", null);
        await Until(() => app.World is { ZoneCode: "sleeper", Gameplay.HasCreatures: true } && !app.Entering, "the way back to the tomb", 90);
        Game().Character.DebugUnkillable = true;
        // The friend leaves it to rot, and it becomes free for all.
        var corpse = Corpse();
        Lay(corpse);
        await Until(() => Game().Loot.Free.Any(c => c.Id == corpse.Id && c.Drops.Any(d => d.Id == It)), "the free corpse with it", 10);
        Game().Loot.Take(It);
        await Until(() => Has() == 1, "the breastplate in the pack", 15);
        await Wait(.6);
        Check(Game().Loot.Pending.Concat(Game().Loot.Free).All(c => c.Drops.All(d => d.Id != It)), "whoever fought and was away when he died can loot it from the free corpse, and none is left");
        await Until(() => news != "", "word for everybody", 5);
        Check(news.Contains("Firsty"), "everybody hears who has it: " + news);
        Check(Game().FirstLooted(It) is { } first && first.Name == "Firsty" && Math.Abs(first.Ms - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) < 60_000 && friend.Looted[Relic.Number].Name == "Firsty" && ItemCards.Looted(Game().Character, ItemDatabase.Get(It)!).StartsWith("First looted by Firsty on "), "and every game knows who looted it first, and when");
        friend.Tell(Msg.Relic, w => w.Write(Relic.Number));
        var second = Corpse();
        second.Copper = 5;
        Lay(second);
        await Until(() => Game().Loot.Free.Any(c => c.Id == second.Id), "a second corpse", 10);
        await Wait(1);
        Check(given == 0 && Has() == 1 && friend.Looted.ContainsKey(Relic.Number) && Game().Loot.Free.All(c => c.Drops.All(d => d.Id != It)), "the other, who killed him, comes too late");

        string own = Directory.GetFiles(Path.Combine(files, "characters"), "*.json").First(f => File.ReadAllText(f).Contains("Firsty"));
        async Task Back() { await Until(() => app.Reconnecting == null && !app.ChangingForTest && app.Online is { Connected: true } && app.World?.Gameplay is { HasCreatures: true, Online: not null, Reckoned: true }, "the way back", 150); await Wait(2); }
        await Until(() => Relic.IsIn(File.ReadAllText(own), It), "the save with it", 20);
        await restart(() => Task.CompletedTask);
        await Back();
        Check(Has() == 1 && app.Online!.Looted.ContainsKey(Relic.Number), "after a crash of the server it is there once");
        // The folder of a backup from before: neither the note nor the character know of it.
        await restart(() =>
        {
            foreach (string path in Directory.GetFiles(files, "relic.json*")) File.Delete(path);
            foreach (string path in Directory.GetFiles(Path.Combine(files, "characters"))) File.WriteAllText(path, Relic.Without(File.ReadAllText(path), It));
            return Task.CompletedTask;
        });
        await Back();
        Check(Has() == 1, $"after a backup from before it is with the same player, once ({Has()})");
        Check(app.Online!.Looted.ContainsKey(Relic.Number) && File.ReadAllText(Path.Combine(files, "relic.json")).Contains("\"Given\":true"), "and nobody else can get one");

        // The friend fights, loses the connection before he dies, and comes back too late.
        async Task Lost()
        {
            friend.Tell(Msg.Hit, w => { w.Write(he.Number); w.Write(5); w.Write(false); w.Write(false); w.Write(false); });
            await Wait(1.5);
            friend.Close();
            await Until(() => !Game().OtherPlayers.Any(), "the friend's end", 60);
            app.Online!.Tell(Msg.Hit, w => { w.Write(he.Number); w.Write(5_000_000); w.Write(false); w.Write(false); w.Write(false); });
            await Until(() => Game().Loot.Pending.Any(c => c.Drops.Any(d => d.Id == It)), "the corpse for the player who killed him", 20);
            friend = await again();
            await Until(() => Game().OtherPlayers.Any(), "the friend's return", 30);
            Listen(friend);
            string told = "";
            Remains? granted = null;
            friend.Shared += (kind, r) =>
            {
                long was = r.BaseStream.Position;
                if (kind == Msg.Told) { r.ReadByte(); told = r.ReadString(); }
                if (kind == Msg.Granted) granted = SharedBody.Read(r).What;
                r.BaseStream.Position = was;
            };
            var held = Game().Loot.Pending.First(c => c.Drops.Any(d => d.Id == It));
            held.Copper = 7;
            Game().FreeAfter = 1;
            await Until(() => Game().Loot.Free.Any(c => c.Id == held.Id), "the free corpse", 20);
            friend.Tell(Msg.ClaimBody, w => w.Write(held.Id));
            await Until(() => granted != null && told != "", "an answer", 10);
            Check(told.Contains("Only those who took part") && granted!.Copper == 7 && !Relic.LiesOn(granted), "whoever had lost the connection gets the rest, but not this: " + told);
            await Until(() => Game().Loot.Free.Any(c => Relic.LiesOn(c)), "the corpse with what stays", 10);
            var kept = Game().Loot.Free.First(c => Relic.LiesOn(c));
            (told, granted) = ("", null);
            friend.Tell(Msg.ClaimBody, w => w.Write(kept.Id));
            await Until(() => told != "", "a second answer", 10);
            friend.Tell(Msg.Relic, w => w.Write(Relic.Number));
            server("gmgive Second Breastplate of the Sleeper");
            await Wait(1);
            Check(granted == null && given == 0 && Game().Loot.Free.Any(c => Relic.LiesOn(c)), "not by trying again, and no game master can give it to them either");
            server("gmfought Second");
            await Wait(1);
            friend.Tell(Msg.ClaimBody, w => w.Write(kept.Id));
            await Until(() => granted != null, "the corpse after a game master's word", 10);
            Check(Relic.LiesOn(granted!), "once a game master has counted them in, they may");
            // Their game breaks down with the corpse. The game master gives it to them, and still there is only one.
            server("gmgive Second Breastplate of the Sleeper");
            await Until(() => given > 0, "the breastplate from a game master", 10);
            friend.Tell(Msg.Relic, w => w.Write(Relic.Number));
            server("gmgive Second Breastplate of the Sleeper");
            server("gmfought Firsty");
            await Wait(1.5);
            Check(given == 1 && Has() == 0 && app.Online!.Looted[Relic.Number].Name == "Second" && Game().Loot.Free.Concat(Game().Loot.Pending).All(c => !Relic.LiesOn(c)), "it is given once, and never again");
        }

        // The raid bids for its loot. The player who decides is in another zone when he dies, so only the friend may have it. docs/reference/dkp.md.
        async Task Bids()
        {
            bool Shown(string text) => Game().Chat.Texts.Any(t => t.Contains(text));
            List<DkpLots.Lot> Lots() => [.. Game().LootPanel.LotsForTest.SelectMany(g => g.All).Where(l => l.Item == It)];
            void Give(string name) => app.Online!.Tell(Msg.GuildAsk, w => { w.Write((byte)GuildAct.Dkp); w.Write(name); w.Write((byte)DkpAct.Give); w.Write(Lots()[0].Id); w.Write(0); });
            string asked = "";
            friend.Partied += (kind, r) => { if (kind == Msg.PartyOffer) asked = r.ReadString(); };
            Game().ChatInput("/guildcreate Mythical Bidders");
            Game().ChatInput("/raidcreate");
            await Until(() => Game().GuildName != "" && Game().Parties.RaidLeader != null, "the guild and the raid", 5);
            Game().ChatInput("/raidinvite Second");
            await Until(() => asked != "", "the invitation", 5);
            friend.Tell(Msg.PartyAnswer, w => w.Write(true));
            await Until(() => Game().Parties.Raiders.Any(p => p.Name == "Second"), "the friend in the raid", 5);
            Game().ChatInput("/raidloot dkp");
            await Until(() => Game().Parties.Mode == RaidLoot.Dkp, "loot by points", 5);
            ushort his = he.Number;
            await app.TravelAsync(app.World!, "gfaydark", null);
            await Until(() => app.World is { ZoneCode: "gfaydark", Gameplay.HasCreatures: true } && !app.Entering, "the other zone", 90);
            friend.Tell(Msg.Hit, w => { w.Write(his); w.Write(5_000_000); w.Write(false); w.Write(false); w.Write(false); });
            await Until(() => Lots().Count == 1, "the breastplate up for bids", 20);
            Check(offered == 0 && given == 0 && Lots()[0].People.SequenceEqual(["Second"]), "a raid can bid for it, and only those who fought may have it");
            app.Online!.Tell(Msg.GuildAsk, w => { w.Write((byte)GuildAct.Dkp); w.Write(""); w.Write((byte)DkpAct.Close); w.Write(Lots()[0].Id); w.Write(0); });
            await Until(() => Lots()[0].LeftMs == 0, "the end of bidding", 5);
            Give("Firsty");
            await Until(() => Shown("Firsty was not there for it"), "the refusal for somebody who did not fight", 5);
            server("gmfought Firsty");
            await Until(() => Lots()[0].People.Count == 2, "a game master's word", 5);
            Give("Firsty");
            await Until(() => Has() == 1 && news != "" && Lots().Count == 0, "the breastplate", 10);
            Check(given == 0 && Lots().Count == 0 && Game().FirstLooted(It) is { Name: "Firsty" }, "once a game master has counted them in they can win it, and it is there once");
            server("gmgive Second Breastplate of the Sleeper");
            await Wait(1);
            Check(given == 0 && Has() == 1, "nobody can get another");
        }

        // Everybody sees them, wherever they are, and a stopped server does not lose count. In a private copy only those in it do.
        async Task Omens()
        {
            string Seen() => app.World!.Hud.Omen.TextForTest;
            await Until(() => Seen() == Awakening.Omens[0] && friend.Omens.Count == 1, "the first omen for both", 10);
            Check(!Game().Content.Npcs.Any(n => n.IsAlive && Awakening.IsAwake(n)), "both see the first omen, and he sleeps on");
            await app.TravelAsync(app.World!, "gfaydark", null);
            await Until(() => app.World?.ZoneCode == "gfaydark" && !app.Entering && app.World.Gameplay is { HasCreatures: true }, "the other zone", 90);
            int known = friend.Omens.Count;
            await Until(() => friend.Omens.Count > known, "another omen", 40);
            int now = friend.Omens.Count - 1;
            await Until(() => Seen() == Awakening.Omens[now], "the same one in another zone", 5);
            Check(now is > 0 and < 6, $"omen {now} comes to both, in two zones");
            string path = Directory.GetFiles(files, "awakening.json", SearchOption.AllDirectories).First();
            long Stirred() => System.Text.Json.JsonSerializer.Deserialize<Awakening.Book>(File.ReadAllText(path))!.StirMs;
            long was = Stirred();
            await restart(() => Task.CompletedTask);
            await Until(() => app.Reconnecting == null && !app.ChangingForTest && app.Online is { Connected: true } && app.World?.Gameplay is { HasCreatures: true, Online: not null, Reckoned: true }, "the way back", 150);
            Check(Stirred() == was, "a killed server goes on counting where it was");
            await app.TravelAsync(app.World!, "sleeper", null);
            await Until(() => app.World is { ZoneCode: "sleeper", Gameplay.HasCreatures: true } && !app.Entering, "the tomb", 90);
            Game().Character.DebugUnkillable = true;
            int Living(params int[] types) => Game().Content.Npcs.Count(n => n.IsAlive && types.Contains(n.Def.NpcTypeId));
            Check(Living(Awakening.Warders) == 0 && Living(Awakening.Sleeper) == 1 && Game().AwakeSleeper == null, "the warders stay dead, and he still sleeps");
            await Until(() => Game().AwakeSleeper != null, "his waking", 170);
            await Until(() => Seen() == Awakening.Omens[^1], "the last omen", 10);
            Check(true, "he wakes with the last omen");

            friend = await again();
            await Wait(2);
            friend.Omens.Clear();
            Game().Character.SetLevel(65);
            Game().AskForCopy(RaidGates.Of("sleeper")!);
            await Until(() => app.World is { Copy: not null, Gameplay.HasCreatures: true } && !app.Entering, "the private copy", 90);
            Game().Character.DebugUnkillable = true;
            await Until(() => Seen() == "", "the end of the last omen", 40);
            foreach (int type in Awakening.Warders)
            {
                var warder = Game().Content.Npcs.First(n => n.IsAlive && n.Def.NpcTypeId == type);
                app.Online!.Tell(Msg.Hit, w => { w.Write(warder.Number); w.Write(5_000_000); w.Write(false); w.Write(false); w.Write(false); });
                await Until(() => !warder.IsAlive, $"the death of {warder.Name}", 20);
            }
            await Until(() => Seen() == Awakening.Omens[0], "the first omen in the copy", 10);
            await Until(() => Game().AwakeSleeper != null, "his waking in the copy", 90);
            Check(friend.Omens.Count == 0, "in a private copy he wakes after a fifth of the time, and nobody outside sees an omen");
        }
    }
}
