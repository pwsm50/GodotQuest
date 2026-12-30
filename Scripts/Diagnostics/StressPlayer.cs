using System.Diagnostics;
using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// One player of the server's stress test: the real game, played at random for hours. tools/dev/stress.py starts a server and
/// several of these, and compares afterwards what each of them had with what the server kept.
/// CAMP_CHECK_STRESS is "name;folder;port or address:port;zones". The folder outlives the program, so that the player can come back.
/// </summary>
internal static class StressPlayer
{
    private const string Password = "stress password";
    /// <summary>Items that nothing in the test makes or uses up. They only go from hand to hand, so their number must stay the same.</summary>
    internal static ItemDef[] Tokens => ItemDatabase.All.Where(i => !i.InWorld && !i.IsNoDrop && !i.IsNoRent && !i.IsLore && i.BagSlots == 0 && i.StackLimit <= 1).OrderBy(i => i.Id, StringComparer.Ordinal).Take(3).ToArray();
    /// <summary>The present zone, and those left within the last half minute.</summary>
    private const int MostKept = 4;
    private const int TokensEach = 2;

    private sealed class Lost(string what) : Exception(what);

    internal static async Task<int> RunAsync(CampCheckApp app, Func<Task> select)
    {
        string[] told = OS.GetEnvironment("CAMP_CHECK_STRESS").Split(';');
        // The port of a server on this computer, or the whole address of one somewhere else.
        var (name, folder, address, zones) = (told[0], told[1], told[2].Contains(':') ? told[2] : "127.0.0.1:" + told[2], told[3].Split(','));
        var luck = new Random(HashCode.Combine(name.GetHashCode(StringComparison.Ordinal), System.Environment.ProcessId));
        Directory.CreateDirectory(folder);
        CharacterSave.TestFolder = folder;
        Engine.MaxFps = 30;
        // The orders and answers between this game and stress.py are files.
        string pause = Path.Combine(folder, "pause"), quit = Path.Combine(folder, "quit"), report = Path.Combine(folder, "report.json"), made = Path.Combine(folder, "made");
        void Note(string text) => GD.Print($"STRESS {DateTime.Now:HH:mm:ss} {name}: {text}");
        async Task Frame() => await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> done, string what, double seconds = 60)
        {
            for (var clock = Stopwatch.StartNew(); !done();)
            {
                if (clock.Elapsed.TotalSeconds > seconds) throw new Lost(what);
                await Frame();
            }
        }
        bool InWorld() => app.World?.Gameplay is { } g && GodotObject.IsInstanceValid(g) && g.Online is { Connected: true } && !app.Entering && app.Reconnecting == null && app.World.Player != null;
        async Task Wait(double seconds)
        {
            for (var clock = Stopwatch.StartNew(); clock.Elapsed.TotalSeconds < seconds;)
            {
                await Frame();
                if (InWorld()) Trade(app.World!.Gameplay!);
            }
        }

        // The other side of every trade: put something in, then say yes.
        double tradeAt = 0;
        int tradeStep = 0;
        void Trade(GameplaySession game)
        {
            var pack = game.Character.Inventory;
            if (pack.Offer == null || !game.Trading.Visible) { (tradeStep, tradeAt) = (0, 0); return; }
            double now = Time.GetTicksMsec() / 1000.0;
            if (tradeAt == 0) tradeAt = now + .5 + luck.NextDouble();
            if (now < tradeAt) return;
            tradeAt = now + .4 + luck.NextDouble();
            if (tradeStep++ == 0)
            {
                int slot = Array.FindIndex(pack.Root.Slots, s => s != null && Tokens.Any(t => t.Id == s.Id));
                if (slot >= 0) { game.Sheet.CellForTest(slot).EmitSignal(BaseButton.SignalName.Pressed); game.Trading.GiveForTest(0).EmitSignal(BaseButton.SignalName.Pressed); }
            }
            else if (tradeStep > 12) { game.Trading.Hide(); game.Character.Inventory.Sealed = false; game.Online?.Tell(Msg.TradeEnd, w => w.Write(0)); }
            else if (!pack.Sealed) game.Trading.AcceptForTest.EmitSignal(BaseButton.SignalName.Pressed);
        }

        async Task Login(bool create)
        {
            app.OpenLogin();
            await Frame();
            app.LoginPage!.Use(address, name, Password, "");
            app.LoginPage.Submit(create);
            await Until(() => app.Online != null || app.LoginPage is { Status: not "Connecting…" }, "an answer to the login", 60);
            if (app.Online == null)
            {
                string why = app.LoginPage?.Status ?? "";
                app.LoginPage?.FindChildren("*", "Button", true, false).OfType<Button>().FirstOrDefault(b => b.Text == "Back")?.EmitSignal(BaseButton.SignalName.Pressed);
                throw new Lost("login: " + why);
            }
        }

        async Task Enter()
        {
            if (app.Online == null) { await Until(() => app.SelectReady, "character select"); await Login(!File.Exists(made)); }
            await Until(() => app.Online == null || (app.Online.Characters().Count == 0 ? app.Menu is { Select: null } : app.SelectReady && app.Menu is { Select: not null }), "the characters on the server");
            if (app.Online == null) throw new Lost("server any more");
            if (app.Online.Characters().Count == 0)
            {
                if (File.Exists(made)) throw new InvalidDataException("the server has lost the character");
                var profession = (new[] { ClassId.Warrior, ClassId.Cleric, ClassId.Magician, ClassId.Wizard, ClassId.Necromancer, ClassId.Enchanter })[Math.Abs(name[0] - 'A') % 6];
                app.Menu!.ShowCreation();
                var draft = new CharacterDraft { Name = name, Race = RaceId.Human, Class = profession, Gender = GenderId.Male, Deity = CharacterCreationRules.GetAvailableDeities(RaceId.Human, profession)[0] };
                draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
                app.Menu.SetDraft(draft);
                await Until(() => app.SelectReady, "the set of the new character");
                if (!app.Menu.ConfirmDraftForTest()) throw new InvalidDataException("the character was not accepted");
            }
            else app.Menu!.FindChild("EnterWorld", true, false).EmitSignal(BaseButton.SignalName.Pressed);
            await Until(() => InWorld() || app.Online == null, "the world", 120);
            if (app.Online == null) throw new Lost("connection on the way into the world");
            if (File.Exists(made)) return;
            var game = app.World!.Gameplay!;
            // The server takes a new character only as it was made.
            await Until(() => app.Online!.Flush(1), "the first save", 20);
            game.Character.SetLevel(20 + luck.Next(20));
            game.Character.RestoreAll();
            Array.Clear(game.Character.Inventory.Root.Slots);
            foreach (var token in Tokens) for (int i = 0; i < TokensEach; i++) game.Character.Inventory.Keep(token.Id);
            game.Sheet.UpdateBag();
            File.WriteAllText(made, "");
            Note($"is a new {game.Character.Draft.Class} of level {game.Character.Level} with {game.Character.Inventory.AllIds().Count(id => Tokens.Any(t => t.Id == id))} tokens");
        }

        GD.Print("STRESS tokens " + string.Join(" ", Tokens.Select(t => t.Id)));
        // Somebody of the private world, so that there is a first page to log in from.
        if (!Directory.Exists(CharacterSave.DirectoryPath) || Directory.GetFiles(CharacterSave.DirectoryPath).Length == 0)
            new CharacterSave { Draft = GameplaySession.Sketch("Loner", RaceId.Human, ClassId.Warrior, GenderId.Male), Level = 1, Zone = zones[0] }.Write(CharacterSave.DirectoryPath);
        _ = select();
        await Until(() => app.SelectReady || app.Menu != null, "the first page");
        await Wait(1);
        var counts = new Dictionary<string, int>();
        // One for each zone that was played in. Those that were left must not stay in memory.
        var played = new List<WeakReference>();
        int troubles = 0;
        bool paused = false;
        var began = Stopwatch.StartNew();
        double told2 = 0;
        while (!File.Exists(quit))
        {
            string doing = "entering";
            try
            {
                if (!InWorld())
                {
                    if (app.Online != null && app.World != null) { await Until(() => InWorld() || app.Online == null, "the way back after a lost connection", 240); continue; }
                    await Enter();
                }
                var game = app.World!.Gameplay!;
                if (played.Count == 0 || played[^1].Target != game) played.Add(new WeakReference(game));
                if (File.Exists(pause))
                {
                    if (!paused)
                    {
                        // Whatever is under way comes to its end first.
                        if (game.Combat.IsAutoAttacking) game.ToggleAutoAttack();
                        await Until(() => !InWorld() || app.World!.Gameplay!.Character.IsAlive, "life", 60);
                        for (int i = 0; i < 40 && InWorld() && app.World!.Gameplay!.Character.Inventory.Offer != null; i++) await Wait(.5);
                        await Wait(3);
                        if (!InWorld()) continue;
                        app.SaveForTest();
                        File.WriteAllText(report + ".tmp", JsonSerializer.Serialize(new { Character = app.Online!.TextForTest(), Zone = app.World!.ZoneCode, Lies = app.World.Gameplay!.Dropped.Values.Select(d => d.What.Id).ToArray() }));
                        File.Move(report + ".tmp", report, true);
                        paused = true;
                        Note("rests");
                    }
                    // Whoever dies now would no longer be as the report says.
                    app.World!.Gameplay!.Character.RestoreAll();
                    await Wait(.5);
                    continue;
                }
                if (paused) { paused = false; File.Delete(report); }
                if (!game.Character.IsAlive) { counts["death"] = counts.GetValueOrDefault("death") + 1; await Until(() => !InWorld() || app.World!.Gameplay!.Character.IsAlive, "life after death", 60); continue; }
                await Until(() => !InWorld() || app.World!.Gameplay!.HasCreatures, "the server's creatures in " + app.World.ZoneCode, 60);
                if (!InWorld()) continue;
                if (game != app.World!.Gameplay) continue;
                game.Character.RestoreAll();
                doing = Pick(luck);
                counts[doing] = counts.GetValueOrDefault(doing) + 1;
                await Do(doing, game);
            }
            catch (Exception ex)
            {
                troubles++;
                Note($"TROUBLE while {doing}: {(ex is Lost ? "no " + ex.Message : ex)} [{app.World?.ZoneCode}, world {InWorld()}]");
                if (ex is InvalidDataException) { await app.ToSignal(app.GetTree().CreateTimer(20), SceneTreeTimer.SignalName.Timeout); }
                await Wait(2);
            }
            if (began.Elapsed.TotalSeconds > told2 + 300)
            {
                told2 = began.Elapsed.TotalSeconds;
                long objects = GC.GetTotalMemory(true) >> 20;
                int kept = played.Count(p => p.IsAlive);
                if (kept > MostKept) Note($"TROUBLE {kept} of {played.Count} zones are still in memory");
                Note($"{troubles} troubles, memory {Process.GetCurrentProcess().WorkingSet64 >> 20} MB ({objects} MB of C# objects, {(long)Performance.GetMonitor(Performance.Monitor.MemoryStatic) >> 20} MB of the engine, {Performance.GetMonitor(Performance.Monitor.ObjectCount):0} engine objects, {Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount):0} nodes outside the scene, {kept} of {played.Count} zones); " + string.Join(", ", counts.OrderBy(c => c.Key).Select(c => $"{c.Value} {c.Key}")));
            }
        }
        Note("ends");
        return 0;

        static string Pick(Random luck)
        {
            (string What, int Weight)[] all = [("fight", 40), ("trade", 14), ("drop", 10), ("take", 14), ("travel", 7), ("hail", 6), ("talk", 5), ("cast", 6), ("bank", 3), ("group", 4), ("cut", 2), ("camp", 2), ("friends", 1), ("run", 8), ("hurry", 3)];
            int at = luck.Next(all.Sum(a => a.Weight));
            foreach (var (what, weight) in all) if ((at -= weight) < 0) return what;
            return "fight";
        }

        async Task Do(string what, GameplaySession game)
        {
            var player = app.World!.Player!;
            var pack = game.Character.Inventory;
            bool Same() => InWorld() && app.World!.Gameplay == game;
            int TokenSlot() => Array.FindIndex(pack.Root.Slots, s => s != null && Tokens.Any(t => t.Id == s.Id));
            void Beside(SpawnedNpc npc, float away = 1.5f) => player.TeleportTo(new Vector3(npc.WorldX + away, npc.WorldY + .1f, npc.WorldZ));
            void Lay()
            {
                game.Sheet.PutBack();
                int slot = TokenSlot();
                if (slot < 0) return;
                game.Settings.ConfirmDrop = false;
                game.DropForTest(slot);
            }
            int reached = 0;
            void Take() { if (game.Dropped.ContainsKey(reached)) game.PickUp(game.DroppedThingForTest(reached)); }
            bool Reach()
            {
                var near = game.Dropped.OrderBy(_ => luck.Next()).FirstOrDefault();
                if (near.Value == null) return false;
                reached = near.Key;
                player.TeleportTo(near.Value.At + new Vector3(.5f, .1f, 0));
                return true;
            }
            switch (what)
            {
                case "fight":
                    var foes = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && game.MobOf(n) is { Owner: null }).ToList();
                    if (foes.Count == 0) { await Wait(1); return; }
                    // Mostly somebody of the own size.
                    var foe = foes.OrderBy(n => Math.Abs(n.Def.Level - game.Character.Level + 6) + luck.Next(12)).First();
                    Beside(foe);
                    game.SelectTarget(foe);
                    for (var clock = Stopwatch.StartNew(); Same() && foe.IsAlive && game.Character.IsAlive && clock.Elapsed.TotalSeconds < 45;)
                    {
                        if (player.GlobalPosition.DistanceTo(new Vector3(foe.WorldX, foe.WorldY, foe.WorldZ)) > 3f) Beside(foe);
                        player.SetFacingYaw(MathF.Atan2(foe.WorldX - player.GlobalPosition.X, foe.WorldZ - player.GlobalPosition.Z));
                        if (!game.Combat.IsAutoAttacking) game.ToggleAutoAttack();
                        var skills = game.Character.KnownAbilitySources.Keys.Select(AbilityDatabase.Get).Where(a => a is { IsDebuff: true }).ToList();
                        if (skills.Count > 0 && game.MobOf(foe) is { } mob) game.Combat.TryUseAbility(skills[luck.Next(skills.Count)]!.Id, mob);
                        if (luck.Next(4) == 0) game.Character.RestoreAll();
                        await Wait(.7);
                    }
                    if (!Same()) return;
                    await Wait(.6);
                    if (Same()) game.Loot.TakeAll();
                    // Bags full of loot would leave no room for the tokens.
                    for (int i = 0; i < pack.Root.Slots.Length; i++)
                        if (pack.Root.Slots[i] is { } item && !item.Contents().Prepend(item).Any(c => Tokens.Any(t => t.Id == c.Id))) pack.Root.Slots[i] = null;
                    game.Sheet.UpdateBag();
                    return;
                case "trade":
                    var partner = game.OtherPlayers.Where(p => !p.Title.EndsWith("test player")).OrderBy(_ => luck.Next()).FirstOrDefault();
                    if (partner == null || pack.Offer != null) return;
                    Beside(partner);
                    await Wait(.5);
                    if (!Same()) return;
                    game.SelectTarget(partner);
                    game.ChatInput("/trade");
                    await Wait(2 + luck.NextDouble() * 8);
                    return;
                case "drop": Lay(); await Wait(luck.NextDouble()); return;
                case "take":
                    if (!Reach()) return;
                    await Wait(.4);
                    if (!Same()) return;
                    Take();
                    await Wait(luck.NextDouble());
                    return;
                case "hurry":
                    // Whatever was on its way when the player left the zone.
                    if (luck.Next(2) == 0) Lay();
                    else if (Reach()) { await Wait(.4); if (Same()) Take(); }
                    if (Same()) await app.TravelAsync(app.World!, zones[luck.Next(zones.Length)], null);
                    return;
                case "travel":
                    string to = zones[luck.Next(zones.Length)];
                    if (to == app.World.ZoneCode) return;
                    await app.TravelAsync(app.World, to, null);
                    await Until(() => InWorld() || app.Online == null, "the next zone", 60);
                    return;
                case "hail":
                    if (game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind != NpcKind.Mob).OrderBy(_ => luck.Next()).FirstOrDefault() is not { } person) return;
                    Beside(person);
                    await Wait(.4);
                    if (!Same()) return;
                    game.SelectTarget(person);
                    game.ChatInput("/hail");
                    await Wait(1);
                    return;
                case "talk":
                    game.ChatInput((new[] { "/shout Anybody here?", "/ooc Good evening", "/who", "/g Hello", "/say Hail" })[luck.Next(5)]);
                    await Wait(.5);
                    return;
                case "cast":
                    var help = game.Character.KnownAbilitySources.Keys.Select(AbilityDatabase.Get).Where(a => a is { IsDebuff: false }).ToList();
                    if (help.Count > 0) game.Combat.TryUseAbility(help[luck.Next(help.Count)]!.Id);
                    await Wait(4);
                    return;
                case "bank":
                    // The bank belongs to the character, so any banker will do.
                    if (game.Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Def.Kind != NpcKind.Mob) is not { } banker) return;
                    game.OpenBank(banker);
                    await Wait(.6);
                    if (!Same()) return;
                    var own = game.Character.Vault.Own;
                    int full = Array.FindIndex(own.Slots, s => s != null), free = Array.FindIndex(own.Slots, s => s == null), mine = TokenSlot(), room = Array.IndexOf(pack.Root.Slots, null);
                    if (full >= 0 && room >= 0 && luck.Next(2) == 0) pack.Move(own, full, pack.Root, room);
                    else if (free >= 0 && mine >= 0) pack.Move(pack.Root, mine, own, free);
                    game.CloseBank();
                    return;
                case "group":
                    if (game.OtherPlayers.OrderBy(_ => luck.Next()).FirstOrDefault() is { } friend) game.ChatInput(luck.Next(3) == 0 ? "/leave" : "/invite " + friend.Name);
                    await Wait(1);
                    foreach (var join in game.FindChildren("*", "Button", true, false).OfType<Button>().Where(b => b.Text == "Join" && b.IsVisibleInTree()).ToList()) join.EmitSignal(BaseButton.SignalName.Pressed);
                    return;
                case "friends":
                    game.ChatInput("/bot cleric medium");
                    await Wait(25);
                    if (Same()) game.ChatInput("/bot clear");
                    return;
                case "cut":
                    app.Online!.CutForTest();
                    await Wait(1);
                    await Until(() => InWorld() || app.Online == null, "the way back", 240);
                    return;
                case "camp":
                    if (pack.Offer != null) return;
                    game.Escape.Open();
                    game.Escape.CampToRoster();
                    await Until(() => app.SelectReady && app.Menu?.Select != null || app.Online == null, "character select", 60);
                    return;
                case "run":
                    player.SetFacingYaw(luck.NextSingle() * MathF.Tau);
                    player.SetTestInput(new Vector2(0, 1));
                    await Wait(3);
                    if (GodotObject.IsInstanceValid(player)) player.SetTestInput(Vector2.Zero);
                    return;
            }
        }
    }
}
