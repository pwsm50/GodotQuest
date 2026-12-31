using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Starts a real server as its own program, logs the game in to it and lets a second player come by. Characters, servers and
/// zones are kept in temporary folders. CAMP_CHECK_ONLINE_PICTURES=1 also saves pictures.
/// </summary>
internal static class OnlineChecks
{
    /// <summary>A free one, so that two checks can run on one computer.</summary>
    private static readonly int Port = FreePort();
    private const string Password = "test password";

    private static int FreePort()
    {
        using var probe = new System.Net.Sockets.UdpClient(0);
        return ((System.Net.IPEndPoint)probe.Client.LocalEndPoint!).Port;
    }

    internal static async Task<bool> RunAsync(CampCheckApp app, Func<Task> select, Func<string, double, Task> capture)
    {
        var folder = Directory.CreateTempSubdirectory("eq-online-");
        CharacterSave.TestFolder = Path.Combine(folder.FullName, "player");
        if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") is "layout" or "snap" or "options") ScreenLayoutChecks.Prepare();
        string files = Path.Combine(folder.FullName, "server");
        int failures = 0;
        bool pictures = OS.GetEnvironment("CAMP_CHECK_ONLINE_PICTURES") == "1";
        void Check(bool ok, string text)
        {
            GD.Print($"ONLINE {(ok ? "ok  " : "FAIL")} {text}");
            if (!ok) failures++;
        }
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Until(Func<bool> done, string what, double seconds = 60)
        {
            for (var clock = Stopwatch.StartNew(); !done();)
            {
                if (clock.Elapsed.TotalSeconds > seconds)
                {
                    if (app.World?.Gameplay is { } stuck) GD.Print($"ONLINE      {stuck.Character.Hp} health, " + string.Join(" | ", stuck.Chat.Texts.TakeLast(8)));
                    throw new TimeoutException(what);
                }
                await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        async Task Picture(string name, double delay = 0) { if (pictures) await capture("online-" + name, delay); }
        void Press(string name) => app.Menu!.FindChild(name, true, false).EmitSignal(BaseButton.SignalName.Pressed);

        var said = new List<string>();
        bool Said(string text) { lock (said) return said.Any(l => l.Contains(text)); }
        Process? server = null;
        async Task StartServer()
        {
            lock (said) said.Clear();
            var start = new ProcessStartInfo(OS.GetExecutablePath()) { RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            foreach (string word in new[] { "--headless", "--log-file", Path.Combine(folder.FullName, "server.log"), "--path", ProjectSettings.GlobalizePath("res://"), "--", "--server", "--server-data", files, "--port", Port.ToString(), "--cache", app.CacheForTest, "--assets", app.AssetsForTest }) start.ArgumentList.Add(word);
            // The server must not start checks of its own.
            foreach (string name in start.Environment.Keys.Where(k => k.StartsWith("CAMP_CHECK_")).ToList()) start.Environment.Remove(name);
            start.Environment["CAMPCHECK_USER_FOLDER"] = Path.Combine(folder.FullName, "server-user");
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") is "copies" or "raids") start.Environment["CAMPCHECK_COPY_SECONDS"] = "12";
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "storms") start.Environment["CAMPCHECK_CLOCK_AHEAD"] = StormChecks.UntilStorm("gfaydark", "butcher").ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "raids") start.Environment["CAMPCHECK_VISIT_SECONDS"] = OS.GetEnvironment("CAMP_CHECK_COPIES") != "" ? "9999" : RaidGroupChecks.VisitSeconds.ToString();
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "relic") start.Environment["CAMPCHECK_STIRS_SECONDS"] = OS.GetEnvironment("CAMP_CHECK_RELIC") == "omens" ? "150" : "30";
            server = Process.Start(start)!;
            void Hear(object _, DataReceivedEventArgs line)
            {
                if (line.Data == null) return;
                lock (said) said.Add(line.Data);
                Console.WriteLine("  server: " + line.Data);
            }
            server.OutputDataReceived += Hear;
            server.ErrorDataReceived += Hear;
            server.BeginOutputReadLine();
            server.BeginErrorReadLine();
            await Until(() => Said("Type help for commands"), "the server's start");
            // The second player of the other checks kills with a single blow and is here and there at once, which the server would not let happen.
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") is not ("cheats" or "lifts" or "gifts" or "staff")) Tell("cheating off");
            await Wait(.3);
        }
        void Tell(string command) => server!.StandardInput.WriteLine(command);
        string ServerSaves() => string.Join("\n", Directory.GetFiles(files, "*.json", SearchOption.AllDirectories).Order().Select(Read));
        // The server may be writing the file just now.
        static string Read(string path)
        {
            for (int tries = 0; ; tries++)
                try { return File.ReadAllText(path); }
                catch (IOException) when (tries < 40) { System.Threading.Thread.Sleep(25); }
        }
        async Task<string> Refused(LoginForm form)
        {
            try { (await OnlineClient.LogInAsync(app, form)).Close(); return ""; }
            catch (OnlineException ex) { return ex.Message; }
        }
        async Task TryLogin(string account, string password, string joinPassword, bool create)
        {
            app.LoginPage!.Use($"127.0.0.1:{Port}", account, password, joinPassword);
            var made = Traits.ForTest;
            Traits.ForTest = null;
            app.LoginPage.Submit(create);
            await Until(() => app.Online != null || app.LoginPage is { Status: not "Connecting…" }, "an answer to the login");
            Traits.ForTest = made;
        }

        OnlineClient? friend = null;
        try
        {
            // Somebody who already plays alone. Nothing of theirs may change.
            Make("Loner", "gfaydark").Write(CharacterSave.DirectoryPath);
            string alone = File.ReadAllText(Directory.GetFiles(CharacterSave.DirectoryPath).Single());
            // Servers once had a limit of 12. One that still has it in its file takes everybody.
            Directory.CreateDirectory(files);
            File.WriteAllText(Path.Combine(files, "server.json"), "{\"MaxPlayers\":1}");
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "crowd") CrowdChecks.Prepare(files, Password);
            await StartServer();
            var form = new LoginForm("127.0.0.1", Port, "friend", Password, "", true);
            // Both players of this check share one computer. The one who cheats and is banned gets another.
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "cheats") Traits.ForTest = CheatChecks.Machine("one");
            friend = await OnlineClient.LogInAsync(app, form);
            Check(friend.Characters().Count == 0 && KnownServer.Read() is [{ Account: "friend" }], "the second player has an account without characters");
            Check(!File.ReadAllText(Path.Combine(CharacterSave.TestFolder!, "online.json")).Contains(Password) && !ServerSaves().Contains(Password), "no password is written anywhere");

            // Somebody else's server at the address that this computer knows.
            var mine = KnownServer.Read().Single();
            string proof = mine.Certificate;
            var crypto = new Crypto();
            mine.Certificate = crypto.GenerateSelfSignedCertificate(crypto.GenerateRsa(2048), $"CN={Wire.CertificateName}", "20200101000000", "20991231235959").SaveToString();
            mine.Remember();
            string warned = "";
            try { (await OnlineClient.LogInAsync(app, form with { Create = false })).Close(); } catch (OnlineException ex) when (ex.Another) { warned = ex.Message; }
            Check(warned != "" && KnownServer.Read().Single().Certificate == mine.Certificate, "another server at a known address is not trusted: " + warned);
            Check(await Refused(form with { Create = false, Trust = true }) == "" && KnownServer.Read().Single().Certificate == proof, "unless the player says so");
            friend = await OnlineClient.LogInAsync(app, form with { Create = false });

            // A server's character file, copied among the player's own.
            var copied = Make("Copied", "gfaydark");
            copied.World = friend.World;
            copied.Write(CharacterSave.DirectoryPath);
            _ = select();
            await Until(() => app.SelectReady, "the single player characters");
            Check(app.Menu!.Select!.FindChild("Character1", true, false) == null && app.Stage!.Draft!.Name == "Loner", "a copied character of a server cannot be played here");
            File.Delete(Path.Combine(CharacterSave.DirectoryPath, copied.Id + ".json"));
            await Wait(pictures ? 4 : 0);
            app.OpenLogin();
            await Picture("1-login", .5);
            (app.LoginPage!.FindChild("AntiCheat", true, false) as BaseButton)!.EmitSignal(BaseButton.SignalName.Pressed);
            await Wait(.2);
            await Picture("1a-measures", .5);
            var measures = app.LoginPage.GetNode<AntiCheatPage>("AntiCheatPage");
            Check(AntiCheatPage.Parts.SelectMany(p => p.Lines).All(l => measures.FindChildren("*", "Label", true, false).OfType<Label>().Any(m => m.IsVisibleInTree() && m.Size.Y > 20 && m.Text.Contains(l))), "whoever has no account yet can read what is checked against cheating");
            var list = (ScrollContainer)measures.FindChild("Measures", true, false);
            list.ScrollVertical = 100000;
            await Picture("1aa-measures-end", .5);
            app.LoginPage.GetViewport().PushInput(new InputEventKey { Keycode = Key.Escape, Pressed = true });
            await Wait(.2);
            Check(app.LoginPage?.GetNodeOrNull("AntiCheatPage") == null && app.LoginPage != null, "Escape closes only that page" + $" ({app.LoginPage != null}, {app.LoginPage?.GetNodeOrNull("AntiCheatPage") == null})");
            await TryLogin("Paula", Password, "", false);
            Check(app.Online == null && app.LoginPage!.Status != "", "an unknown account is refused: " + app.LoginPage?.Status);

            // A host who wants to know their players.
            Tell("serverpassword open sesame");
            await Until(() => Said("open sesame"), "the server's password", 5);
            await TryLogin("Paula", Password, "", true);
            Check(app.Online == null && app.LoginPage!.AsksJoinPassword, "a server with a password asks a new player for it: " + app.LoginPage?.Status);
            await Picture("1b-password", .5);
            await TryLogin("Paula", Password, "close sesame", true);
            Check(app.Online == null && app.LoginPage!.Status.Contains("server password is not right"), "a wrong one makes no account: " + app.LoginPage?.Status);
            friend = await OnlineClient.LogInAsync(app, form with { Create = false });
            Check(friend.Connected, "whoever has an account needs no server password");
            await TryLogin("Paula", Password, " open sesame ", true);
            Check(app.Online != null && app.LoginPage == null, "the game makes an account and logs in " + app.LoginPage?.Status);
            await Until(() => app.Menu is { Select: null }, "the characters on the server");
            Check(true, "characters of single player are not offered on the server");
            await Picture("2-online", 1);
            app.OpenLogin();
            await Until(() => app.LoginPage!.FindChildren("*", "Label", true, false).OfType<Label>().Any(l => l.Text.StartsWith("Paula") && l.Text.Contains(" playing")), "the count in the list of servers", 5);
            Check(true, "the list of servers says how many are playing");
            await Picture("2b-servers", .5);
            app.LoginPage!.FindChildren("*", "Button", true, false).OfType<Button>().First(b => b.Text == "Back").EmitSignal(BaseButton.SignalName.Pressed);
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "login")
            {
                friend.Close();
                await LoginChecks.RunAsync(app, folder.FullName, files, Port, Password, "Paula", "friend", Tell, Said, Check, Until, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "servers")
            {
                await ServerListChecks.RunAsync(app, Port, Password, "Paula", Tell, Check, Until, Picture);
                return failures == 0;
            }

            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") is "meteorite" or "falls" or "streams" or "trunks" or "sight" or "skylights" or "crystals"
                or "joined:cabilisreach" or "joined:burningdread" or "joined:overthefrontier")
            {
                Tell("expansions kunark"); // the Burning Woods, Chardok, Firiona Vie and the City of Mist are closed on a new server
                await Until(() => friend.Expansion == Expansions.Kunark, "word of the opened expansion", 10);
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") is "tomb" or "relic")
            {
                Tell("expansions velious");
                await Until(() => friend.Expansion == Expansions.Velious, "word of the opened expansion", 10);
            }

            // The first player's character is made on the server.
            app.Menu!.ShowCreation();
            app.Menu.SetDraft(Make("Firsty", "gfaydark", OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") switch { "melody" => ClassId.Bard, "recovery" => ClassId.Cleric, "focus" => ClassId.Magician, _ => ClassId.Warrior }).Draft);
            await Until(() => app.SelectReady, "the set of the new character", 240);
            Check(app.Menu.ConfirmDraftForTest(), "a new character is accepted");
            var loading = Stopwatch.StartNew();
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game", 240);
            GD.Print($"ONLINE      the zone was there after {loading.Elapsed.TotalSeconds:0} s");
            // Another thread writes the first save, which takes a moment on a busy computer.
            await Until(() => ServerSaves().Contains("Firsty"), "the first save", 10);
            Check( Directory.GetFiles(CharacterSave.DirectoryPath).Length == 1, "the new character is on the server and not on this computer");

            // The second one walks in.
            var game = app.World!.Gameplay!;
            string zone = app.World.ZoneCode;
            var moves = new List<PlayerMove>();
            var gestures = new List<byte>();
            var heard = new List<string>();
            string seen = "";
            friend.Appeared += (_, look, _) => seen = look.Name;
            friend.Gone += _ => seen = "";
            friend.Moved += (_, move) => moves.Add(move);
            friend.Gestured += (_, state) => gestures.Add(state);
            friend.Heard += (kind, from, text, _) => heard.Add($"{kind} {from}: {text}");
            var guest = Make("Second", zone);
            var look = new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 5);
            var at = app.World.Player!.GlobalPosition + new Vector3(3, 0, 0);
            // The cloud's made-up zone has holes, and a check may end in one.
            // "at" walks along with the friend, so the place to come back to is the one where the player stood at first.
            var firm = app.World.Player.GlobalPosition;
            async Task OnFirmGround() { app.World!.Player!.TeleportTo(firm + new Vector3(0, .1f, 0)); await Wait(1); }
            PlayerMove Now(Vector3 p, AvatarAnimState state) => new((uint)Time.GetTicksMsec(), p.X, p.Y, p.Z, 0, (byte)state, 80);
            Check(await friend.EnterAsync(guest.Id, zone, look, Now(at, AvatarAnimState.Idle)) == null, "the second player comes into the same zone " + zone);
            // Only a new character of this world is taken.
            string refusal = "";
            friend.SaveRefused += why => refusal = why;
            async Task<string> Offer(Action<CharacterSave> change)
            {
                (guest.World, guest.Level, refusal) = (friend.World, 1, "");
                change(guest);
                friend.Writer(guest)();
                // A busy computer answers late, which is no sign of having let it in.
                for (int i = 0; i < 100 && refusal == "" && !ServerSaves().Contains("\"Second\""); i++) await Wait(.1);
                return refusal;
            }
            Check((await Offer(g => g.World = "")).Contains("another server"), "a character of single player is refused");
            Check((await Offer(g => g.World = Guid.NewGuid().ToString("N"))).Contains("another server"), "a character of another server is refused");
            Check((await Offer(g => g.Level = 5)).Contains("begin on this server"), "a new character with levels is refused");
            Dictionary<EquipSlot, string> Shown(Outfit outfit) => new(PreviewGear.Model(guest.Draft, outfit).EquippedItemIds);
            foreach (var outfit in new[] { Outfit.Adventurer, Outfit.Champion })
                Check((await Offer(g => g.Gear = Shown(outfit))).Contains("begin on this server"), $"a new character in the preview gear of the {outfit} is refused");
            Check((await Offer(g => { g.Gear = Shown(Outfit.Newcomer); g.Bag = [Shown(Outfit.Champion)[EquipSlot.Chest]]; })).Contains("begin on this server"), "and one with such armor in the bags");
            Check((await Offer(g => g.Bag = ["cloth_shirt"])).Contains("begin on this server"), "and one with a second shirt");
            Check(await Offer(g => g.Bag = [.. Enumerable.Repeat("bread_cakes", 20)]) == "" && ServerSaves().Contains("Second"), "a new character of this server is kept");
            await Until(() => seen != "" && game.OtherPlayers.Any(), "the two to see each other", 5);
            Check(seen == "Firsty" && game.OtherPlayers.Single().Name == "Second", "both see each other");
            await Picture("3-together", .5);
            async Task NewPassword()
            {
                app.World!.Gameplay!.Escape.CampToRoster();
                await Until(() => app.SelectReady && app.Menu?.Select != null, "character select on the server");
                Press("ChangePassword");
                var page = (PasswordPage)app.Menu!.FindChild("PasswordPage", true, false);
                await Picture("1p-password", .5);
                async Task<string> Change(string old, string wanted, string again)
                {
                    foreach (var (field, text) in new[] { ("OldPassword", old), ("NewPassword", wanted), ("NewAgain", again) })
                    {
                        var edit = (LineEdit)page.FindChild(field, true, false);
                        edit.Text = text;
                        edit.EmitSignal(LineEdit.SignalName.TextChanged, text);
                    }
                    page.FindChild("ChangePassword", true, false).EmitSignal(BaseButton.SignalName.Pressed);
                    await Until(() => page.StatusForTest != "Changing…", "an answer about the password", 10);
                    return page.StatusForTest;
                }
                const string fresh = "another-Long-one";
                Check((await Change(Password, fresh, fresh + "x")).Contains("not the same"), "a slip in the new password is noticed");
                Check((await Change(Password, "short", "short")).Contains("8 characters"), "a short password is refused");
                Check((await Change("not-the-old-one", fresh, fresh)).Contains("old password is not right"), "nobody changes it without the old one");
                Check((await Change(Password, fresh, fresh)).Contains("is changed"), "the player changes their password");
                Check(!ServerSaves().Contains(fresh) && !File.ReadAllText(Path.Combine(files, "accounts.json")).Contains(fresh), "and it is written nowhere");
                Check((await Refused(form with { Account = "Paula", Create = false })).Contains("not right"), "the old one no longer works");
                Check(await Refused(form with { Account = "Paula", Password = fresh, Create = false }) == "", "but the new one does");
            }
            async Task Deleting()
            {
                // Deleting: not one who is playing, not somebody else's, and then for good.
                string firstId = app.Online!.Characters().Single().Id;
                Check(await friend.DeleteAsync(guest.Id) is { } busy && busy.Contains("in the world"), "a character who is playing cannot be deleted");
                friend.Leave();
                await Until(() => !app.World.Gameplay!.OtherPlayers.Any(), "the second to go", 5);
                Check(true, "someone who logs out disappears");
                Check(await friend.DeleteAsync(firstId) != null && ServerSaves().Contains(firstId), "nobody can delete the character of another account");
                Check(await friend.DeleteAsync(guest.Id) == null && !ServerSaves().Contains(guest.Id) && Directory.GetFiles(Path.Combine(files, "characters"), guest.Id + "*").Length == 0, "the second player's character is deleted on the server, with its copy");
                Check(friend.Characters().Count == 0 && !friend.NameTaken("Second"), "and its name is free again");
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "pets")
            {
                await Pets(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "focus")
            {
                await Focus(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "swing")
            {
                await Until(() => game.HasCreatures, "the server's creatures", 30);
                Check(await MeleeChecks.FirstSwings(game, app.World!), "auto attack reaches the server's creatures as in a private world");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "ring")
            {
                await Until(() => game.HasCreatures, "the server's creatures", 30);
                Check(await TargetRingChecks.Walking(game, app.World!), "the ring follows the ground below the server's creatures");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "roamers")
            {
                Tell("expansions kunark");
                await Until(() => Expansions.Open == Expansions.Kunark && friend.Expansion == Expansions.Kunark, "word of the opened expansion", 10);
                await Roamers(app, friend, there => friend.EnterAsync(guest.Id, there, look, Now(app.World!.Player!.GlobalPosition, AvatarAnimState.Idle)), Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "treetops")
            {
                await OnTheGround(app, friend, there => friend.EnterAsync(guest.Id, there, look, Now(app.World!.Player!.GlobalPosition, AvatarAnimState.Idle)), Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "keeper")
            {
                // The first death on the island of the Keeper of Souls, then the server stands still for almost 20 minutes.
                const string sky = "airplane";
                const int keeper = 71075;
                game.Character.SetLevel(60);
                game.Character.DebugUnkillable = true;
                await app.TravelAsync(app.World!, sky, null);
                game = app.World!.Gameplay!;
                game.Character.DebugUnkillable = true;
                look = look with { Level = 60 };
                Check(app.World.ZoneCode == sky && await friend.EnterAsync(guest.Id, sky, look, Now(app.World.Player!.GlobalPosition, AvatarAnimState.Idle)) is null, "both come to the Plane of Sky");
                await Until(() => game.HasCreatures, "the creatures", 30);
                bool Up() => app.World?.Gameplay?.Content.Npcs.Any(n => n.IsAlive && n.Def.NpcTypeId == keeper) == true;
                var victim = game.Content.Npcs.First(n => n.IsAlive && n.Def.NpcTypeId == 71017);
                app.World.Player!.SetDebugMovement(true, true);
                app.World.Player.TeleportTo(new Vector3(victim.WorldX + 3, victim.WorldY + 1, victim.WorldZ));
                await Until(() => game.MobOf(victim) != null, victim.Name, 10);
                game.Combat.DebugKill(game.MobOf(victim)!);
                await Until(() => !victim.IsAlive, "the death of " + victim.Name, 10);
                await Wait(5);
                Check(!Up(), "a soul carrier is dead, and the Keeper of Souls is not there yet");
                friend.Close();
                Tell("stop");
                await Until(() => app.Online == null && app.SelectReady && server!.HasExited, "the server's end", 40);
                string plane = Path.Combine(files, "zones", sky + ".json");
                var stored = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(plane))!;
                Check(stored["Locks"]?[keeper.ToString()]?.GetValue<float>() is > 14300f and < 14400f, "the server remembers that he has been called");
                stored["SleptMs"] = stored["SleptMs"]!.GetValue<long>() - 1_130_000;
                File.WriteAllText(plane, stored.ToJsonString());
                await StartServer();
                app.OpenLogin();
                await TryLogin("Paula", Password, "", false);
                await Until(() => app.SelectReady && app.Menu?.Select != null && app.Stage?.Draft?.Name == "Firsty", "the character");
                Press("EnterWorld");
                await Until(() => app.World?.Gameplay != null && !app.Entering && app.World.ZoneCode == sky, "the Plane of Sky again", 60);
                app.World!.Gameplay!.Character.DebugUnkillable = true;
                friend = await OnlineClient.LogInAsync(app, form with { Create = false });
                bool told = false;
                friend.Shared += (kind, r) =>
                {
                    if (kind != Msg.Creatures) return;
                    r.BaseStream.Position = 1;
                    r.ReadBoolean();
                    for (int n = r.ReadUInt16(); n > 0; n--) { var c = CreatureState.Read(r); if (c.Alive && c.Id.StartsWith(sky + "_event_") && app.World?.Gameplay?.Content.FindNpc(c.Id)?.Def.Point?.Event?.Spawn.Contains(keeper) == true) told = true; }
                };
                Check(await friend.EnterAsync(guest.Id, sky, look, Now(app.World.Player!.GlobalPosition, AvatarAnimState.Idle)) is null, "the second player is back too");
                await Until(() => app.World.Gameplay!.HasCreatures, "the creatures", 30);
                Check(!Up(), "after 19 minutes he is not there");
                await Until(() => Up() && told, "the Keeper of Souls", 75);
                Check(true, "after 20 minutes both players see the Keeper of Souls");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "hornets")
            {
                Tell("expansions kunark");
                await Until(() => Expansions.Open == Expansions.Kunark && friend.Expansion == Expansions.Kunark, "word of the opened expansion", 10);
                await Hornets(app, friend, there => friend.EnterAsync(guest.Id, there, look, Now(app.World!.Player!.GlobalPosition, AvatarAnimState.Idle)), Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "underground")
            {
                Tell("expansions luclin");
                await Until(() => Expansions.Open == Expansions.Luclin && friend.Expansion == Expansions.Luclin, "word of the opened expansion", 10);
                await AboveGround(app, friend, there => friend.EnterAsync(guest.Id, there, look, Now(app.World!.Player!.GlobalPosition, AvatarAnimState.Idle)), Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "ground")
            {
                await OnRoundedGround(app, friend, there => friend.EnterAsync(guest.Id, there, look, Now(app.World!.Player!.GlobalPosition, AvatarAnimState.Idle)), Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "fight")
            {
                await SharedCreatures(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
                await SharedSkills(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "quests")
            {
                if (zone != "gfaydark") { Check(false, "the quest part needs gfaydark"); return false; }
                await SharedQuests(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Tell);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "rescues")
            {
                await Rescues(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "casts")
            {
                await CastEffectChecks.Online(app, friend, Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "sight")
            {
                game.Character.AddEffect(new ActiveEffect { Id = "sight_check", Name = "Sight", Source = "Spell", NightSight = NightSight.Ultravision, DurationSeconds = 3000, RemainingSeconds = 3000 });
                app.World!.Gameplay!.Escape.Open();
                app.World.Gameplay.Escape.CampToRoster();
                await Until(() => app.SelectReady && app.World == null && app.Menu?.Select != null, "character select on the server");
                var sky = app.Stage!.Sky;
                Check(app.Online != null && sky.Eyes == NightSight.Ultravision, $"character select on a server is seen with {sky.Eyes}");
                Press("EnterWorld");
                int frames = 0, wrong = 0;
                for (ulong start = Time.GetTicksMsec(), there = 0; Time.GetTicksMsec() - start < 60000 && (there == 0 || Time.GetTicksMsec() - there < 1500); frames++)
                {
                    await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
                    if (sky.Eyes != NightSight.Ultravision) wrong++;
                    if (there == 0 && app.World?.Gameplay != null && !app.Entering) there = Time.GetTicksMsec();
                }
                Check(app.World?.Sky == sky && wrong == 0, $"and nothing changes on entering: {wrong} of {frames} frames differ");
                if (sky.Mood.Hour is { } always)
                {
                    // The server's clock runs on, by day and by night, but the zone keeps its own hour.
                    var own = SkyLook.Of(sky.Mood, always, sky.Falls).For(sky.Eyes);
                    Check(sky.Look.Light.IsEqualApprox(own.Light) && sky.Look.Fog.IsEqualApprox(own.Fog), $"at {GameClock.Describe()} on the server it is {always:0} o'clock in {app.World!.ZoneCode}");
                }
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "places")
            {
                friend.Close();
                await Until(() => !game.OtherPlayers.Any(), "the second to go", 10);
                await Places(app, form, zone, () => said, Tell, Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "memory")
            {
                CampCheckApp.WormholeInChecks = true;
                // This check must not hold the first zone itself.
                game = null!;
                Check(await ZoneMemoryChecks.RunAsync(app, ["butcher", "gfaydark"], true), "zones left through a wormhole do not stay in memory");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "zoning")
            {
                await ZoneChangeChecks.Online(app, friend, () => seen, () => said, Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "ahead")
            {
                await AheadChecks.Online(app, friend, () => seen, () => said, Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "portal")
            {
                Check(await FearPortalChecks.RunIn(game, app.World, Check), "every race runs into the portal to the Plane of Fear on a server");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "falls")
            {
                Check(await TwoSidesChecks.Run(game, app.World, (name, wait) => Picture(name, (float)wait)), "banners show each side from its own side on a server");
                Check(await WaterfallChecks.Run(game, app.World, (name, wait) => Picture(name, (float)wait)), "waterfalls fall on a server");
                Check(game.OtherPlayers.Any(), "with another player in the zone");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "streams")
            {
                Check(await StreamChecks.Run(game, app.World, (name, wait) => Picture(name, (float)wait)), "streams run downhill on a server");
                Check(game.OtherPlayers.Any(), "with another player in the zone");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") is { } joined && joined.Split(':')[0] == "joined")
            {
                await JoinedZoneChecks.Online(joined.Split(':')[^1], app, friend, there => friend.EnterAsync(guest.Id, there, look, Now(app.World!.Player!.GlobalPosition, AvatarAnimState.Idle)), p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, async () =>
                {
                    app.World!.Gameplay!.Escape.Open();
                    app.World.Gameplay.Escape.CampToRoster();
                    await Until(() => app.SelectReady && app.World == null && app.Menu?.Select != null, "character select on the server");
                    Press("EnterWorld");
                    await Until(() => app.World?.Gameplay != null && !app.Entering, "the way back in");
                });
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "trunks")
            {
                Check(await TrunkChecks.Walk(game, app.World, null), "trunks stop a player on a server, and its creatures stand beside them");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "temple")
            {
                Check(await TempleChecks.Run(game, app.World, (name, wait) => Picture(name, (float)wait)), "the slime and the orb of Cazic-Thule work on a server");
                Check(game.OtherPlayers.Any(), "with another player in the zone");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "relic")
            {
                async Task Restart(Func<Task> between)
                {
                    server!.Kill();
                    await server.WaitForExitAsync();
                    await between();
                    await StartServer();
                }
                async Task<OnlineClient> Again()
                {
                    friend = await OnlineClient.LogInAsync(app, form with { Create = false });
                    if (await friend.EnterAsync(guest.Id, "sleeper", look, Now(app.World!.Player!.GlobalPosition, AvatarAnimState.Idle)) is { } no) throw new InvalidOperationException(no);
                    return friend;
                }
                await RelicChecks.Online(app, friend, files, Again, Tell, at => Now(at, AvatarAnimState.Idle), Restart, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "tomb")
            {
                await Until(() => game.HasCreatures, "the server's creatures", 30);
                Check(await TombChecks.Run(game, app.World, (name, wait) => Picture(name, (float)wait), npc =>
                {
                    // The other player does it, so this game only hears of it.
                    friend.Move(Now(new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ), AvatarAnimState.Idle));
                    friend.Tell(Msg.Hit, w => { w.Write(npc.Number); w.Write(5_000_000); w.Write(false); w.Write(false); w.Write(false); });
                }), "the magic of the Sleeper's Tomb looks the same on a server");
                Check(game.OtherPlayers.Any(), "with another player in the zone");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "meteorite")
            {
                Check(await MeteoriteChecks.Run(game, app.World, (name, wait) => Picture(name, (float)wait)), "the meteorite smolders on a server");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "crystals")
            {
                Check(await CrystalChecks.Run(game, app.World, (name, wait) => Picture(name, (float)wait)), "crystals and blocks are ice on a server");
                Check(game.OtherPlayers.Any(), "with another player in the zone");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "skylights")
            {
                Check(await SkylightChecks.Run(game, app.World, (name, wait) => Picture(name, (float)wait)), "light falls through the skylights on a server, and pools have a bed");
                Check(game.OtherPlayers.Any(), "with another player in the zone");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "melody")
            {
                await MelodyChecks.Run(game, app.World, name => Picture(name, .2));
                Check(true, "Melody works on a server");
                await SongTravelChecks.Run(app, Check, Until, teleports: false);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "levelup")
            {
                Check(await LevelUpChecks.Run(app.World, name => Picture(name, .2)), "the overlay for a new level works on a server");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "cast")
            {
                Check(await CastBarChecks.Run(app.World, name => Picture(name, .2)), "the cast bar works on a server");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "tombstone")
            {
                await TombstoneChecks.World(game, app.World, Check, name => Picture(name, .4));
                // The friend's corpse is theirs, and the player's own is back after a lost connection.
                friend.Tell(Msg.Graves, w => { w.Write((byte)1); new Grave("friends", zone, "x", "hum", 6, app.World.Player!.GlobalPosition, 0, true).Write(w); });
                await Until(() => game.Bodies.Any(b => b.Named), "the friend's corpse", 5);
                await Wait(.3);
                Check(game.Tombstones.Places.Count == 0, "another player's corpse has no tombstone");
                game.Character.Inventory.Grant("bone_chip");
                game.Character.TakeDamage(1_000_000);
                await Until(() => game.Character.IsAlive && game.Tombstones.Places.Count == 1, "the player's tombstone", 20);
                var marked = game.Tombstones.Places[0];
                var old = app.World;
                app.Online!.CutForTest();
                await Until(() => app.World != old && app.World?.Gameplay != null && !app.Entering, "the way back", 60);
                await Until(() => app.World!.Gameplay!.Tombstones.Places.SequenceEqual([marked]), "the tombstone after a lost connection", 10);
                Check(true, "after a lost connection the tombstone is back");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "unseen")
            {
                await Until(() => game.HasCreatures, "the server's creatures", 30);
                await UnseenChecks.World(game, app.World!, Check);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "walls")
            {
                await Until(() => game.HasCreatures, "the server's creatures", 30);
                await WallChecks.World(game, app.World!, Check, name => Picture(name, .4));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "cull")
            {
                await Until(() => game.HasCreatures, "the server's creatures", 30);
                await CullChecks.Online(app, Tell, Check, Until, name => Picture(name, .4));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "animations")
            {
                await Until(() => game.HasCreatures, "the server's creatures", 30);
                await AnimationDistanceChecks.World(game, app.World!, Check, name => Picture(name, .4));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "maptarget")
            {
                await Until(() => game.HasCreatures, "the server's creatures", 30);
                await MapTargetChecks.World(game, app.World!, Check, name => Picture(name, .4), async () =>
                {
                    if (app.Online!.MayDebug) return;
                    game.Escape.SetDebugEnabled(true);
                    Check(!game.CycleTarget(), "without the host's word debug mode does not open the walls");
                    Tell("debug " + game.Character.Name);
                    await Until(() => app.Online!.MayDebug, "word of the debug tools", 5);
                });
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "waypoint")
            {
                await WaypointChecks.World(game, app.World, Check, name => Picture(name, .4));
                // It outlasts a lost connection, after which the world is loaded anew.
                var spot = new Game.Tracking.WaypointPlace(app.World.Player!.GlobalPosition + new Vector3(40, 0, 0), [app.World.Player.GlobalPosition.Y]);
                game.SetWaypoint(spot);
                var old = app.World;
                app.Online!.CutForTest();
                await Until(() => app.World != old && app.World?.Gameplay != null && !app.Entering, "the way back", 60);
                await Until(() => app.World!.Gameplay!.Waypoint.Place == spot, "the waypoint after a lost connection", 10);
                await Until(() => app.World!.Gameplay!.Trail!.Glowing, "the wisp after a lost connection", 60);
                Check(true, "after a lost connection the waypoint and the wisp are back");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "waits")
            {
                await HotbarKeyChecks.Run(game, Check, name => Picture(name, .2));
                await HotbarWaitChecks.Run(game, Check, name => Picture(name, .2));
                // The server keeps the wait with the character.
                game.ActionBar.SlotButtonForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
                await Wait(8);
                float share = game.Combat.GetCooldownShare(HotbarWaitChecks.Slow);
                var old = app.World;
                app.Online!.CutForTest();
                await Until(() => app.World != old && app.World?.Gameplay != null && !app.Entering, "the way back", 60);
                float after = app.World!.Gameplay!.Combat.GetCooldownShare(HotbarWaitChecks.Slow);
                Check(share is > .5f and < .99f && after > .05f && after <= share + .02f, $"after a lost connection the wait goes on ({share:P0}, then {after:P0})");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "experience")
            {
                Check(await ExperienceChecks.Run(game, app.World.Hud.Experience, name => Picture(name, .4)), "the experience bar works on a server");
                long earned = game.Character.ExperienceDebt;
                await Until(() => ServerSaves().Contains($"\"XpDebt\": {earned}") || ServerSaves().Contains($"\"XpDebt\":{earned}"), "the server's save with the same debt", 45);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "bazaar")
            {
                Tell("expansions luclin");
                await Until(() => Expansions.Open == Expansions.Luclin, "word of the opened expansion", 10);
                await BazaarChecks.Online(app, friend, guest.Id, look, Tell, Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "cheats")
            {
                string Page() { lock (said) return said.First(l => l.Contains("Settings page")).Split(": ", 2)[1].Trim(); }
                CheatChecks.Rules(Check);
                await CheatChecks.Online(app, friend, guest, look, form, files, Tell, Said, Page, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "dupes")
            {
                async Task Crash()
                {
                    server!.Kill();
                    await server.WaitForExitAsync();
                    await StartServer();
                }
                await DupeChecks.Online(app, friend, guest.Id, look, Path.Combine(files, "characters"), Tell, Crash, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "boats")
            {
                Tell("expansions velious");
                await Until(() => Expansions.Open == Expansions.Velious, "word of the opened expansion", 10);
                await BoatChecks.Online(app, friend, guest.Id, look, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "dragons")
            {
                await DragonChecks.Online(app, friend, guest.Id, look, Tell, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "copies")
            {
                await CopyChecks.Online(app, friend, guest.Id, look, moves, Tell, Said, Check, Until, Wait, files);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "crowd")
            {
                await CrowdChecks.RunAsync(app, form, Tell, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "raids")
            {
                async Task Restart()
                {
                    Tell("stop");
                    await Until(() => server!.HasExited, "the server's end", 40);
                    await Until(() => app.Online == null && app.SelectReady, "the way back to single player", 30);
                    await StartServer();
                    app.OpenLogin();
                    await TryLogin("Paula", Password, "", false);
                    await Until(() => app.SelectReady && app.Menu?.Select != null && app.Stage?.Draft?.Name == "Firsty", "the character");
                    Press("EnterWorld");
                    await Until(() => app.World?.Gameplay != null && !app.Entering, "the game after the restart");
                }
                Tell("serverpassword off");
                await RaidGroupChecks.RunAsync(app, form, files, Restart, Tell, Said, Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "daylight")
            {
                // Each player's game works it out alone, from the same zone, so all that can differ is whether it runs here too.
                await DaylightChecks.World(app.World!.Gameplay!, app.World, Check);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "fire")
            {
                await OnlineFireChecks.Run(app, friend, guest.Id, look, Tell, moves, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "climbout")
            {
                await ClimbOutChecks.Online(app, friend, guest.Id, look, Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "waves")
            {
                await WaveChecks.Online(app, friend, guest.Id, look, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "storms")
            {
                await StormChecks.Online(app, friend, Tell, Said, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "rowing")
            {
                await BoatChecks.OnlineSmall(app, friend, guest.Id, look, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "posture")
            {
                await PostureChecks.Online(app, friend, Now, Check);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "footing")
            {
                await FootingChecks.Online(game, app.World, Check);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "gait")
            {
                await GaitChecks.Online(game, app.World, Check);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "helmet")
            {
                await HelmetChecks.Online(app, friend, ServerSaves, Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "looks")
            {
                await Looks(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "epics")
            {
                Check(await EpicChecks.World(game, app.World, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), DisplayServer.GetName() == "headless" ? null : Picture), "epic weapons on a server");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "shops")
            {
                await ShopChecks.Online(game, app.World, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "marks")
            {
                await MarkChecks.Window(game, game.Content.Npcs.First(n => n.Name == "Innkeep Larya"), Check, name => Picture(name, .2));
                await MarkChecks.Keeps(app, ServerSaves, Check, (done, what) => Until(done, what, 120), () => Press("EnterWorld"));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "hover")
            {
                await HoverChecks.Run(game, Check, name => Picture(name, .2));
                await ItemWindowChecks.Run(game, Check, name => Picture(name, .2));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "keys")
            {
                await KeyringChecks.Online(app, Path.Combine(files, "characters"), Check, Until, name => Picture(name, .2));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "drops")
            {
                await DropChecks.Online(game, app.World, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "loot")
            {
                await LootWindowChecks.Run(game, app.World, Check, name => Picture(name, .4));
                await LootWindowChecks.Online(game, app.World, friend, Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "bots")
            {
                await TestPlayers(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "chat")
            {
                await ChannelChecks.Online(app, friend, Check, Until, Wait, Picture);
                await TalkChecks.Run(app, Check, (done, what) => Until(done, what, 120), Wait, () => Press("EnterWorld"));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "settings")
            {
                if (OS.GetEnvironment("CAMP_CHECK_SETTINGS") != "restart") await SettingsKeepChecks.Run(app, Check, (done, what) => Until(done, what, 120), Wait, () => Press("EnterWorld"));
                await RestartChecks.Run(app, Path.Combine(folder.FullName, "restart"), Check, $"{Port}|{Password}|open sesame");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "factions")
            {
                await FactionWindowChecks.Run(game, Check, name => Picture(name, .3));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "bestiary")
            {
                await BestiaryChecks.Window(game, app.World!, Check, name => Picture(name, .3));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "macros")
            {
                await MacroIconChecks.Run(game, Check, Wait, name => Picture(name, .3));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "macrotext")
            {
                await MacroTextChecks.Run(game, Check, Wait, name => Picture(name, .3));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "fellows")
            {
                await Fellows(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "duels")
            {
                await Duels(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "layout")
            {
                await ScreenLayoutChecks.Run(app.World!, Check, name => Picture(name, .4));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "snap")
            {
                await SnapChecks.Run(app.World!, Check, name => Picture(name, .4));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "options")
            {
                await OptionsSizeChecks.Run(app.World!, Check, name => Picture(name, .4));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "killing")
            {
                await KillingChecks.Online(app, friend, look, () => OnlineClient.LogInAsync(app, new LoginForm("127.0.0.1", Port, "friend", Password, "", false)),
                    (client, by) => client.EnterAsync(guest.Id, zone, by, Now(app.World!.Player!.GlobalPosition + new Vector3(2, 0, 0), AvatarAnimState.Idle)), p => friend.Move(Now(p, AvatarAnimState.Idle)), Tell, Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "ladders")
            {
                await LadderChecks.Online(app.World, friend, (p, state) => friend.Move(Now(p, state)), Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "lifts")
            {
                await OnlineLiftChecks.Run(app, friend, p => Now(p, AvatarAnimState.Idle), files, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "levitate")
            {
                await LevitateChecks.Online(app.World, friend, p => Now(p, AvatarAnimState.Idle), Check, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "prism")
            {
                await PrismChecks.Online(app.World, friend, guest, p => Now(p, AvatarAnimState.Idle), Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "ghost")
            {
                await GhostChecks.Online(app.World, friend, p => Now(p, AvatarAnimState.Idle), Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "trades")
            {
                await Trades(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "social")
            {
                await SocialChecks.Online(app, friend, look, (p, veiled) => friend.Move(Now(p, AvatarAnimState.Idle) with { Veiled = veiled }), Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "dkp")
            {
                async Task Restart(Func<Task> between)
                {
                    server!.Kill();
                    await server.WaitForExitAsync();
                    await between();
                    await StartServer();
                }
                var third = await OnlineClient.LogInAsync(app, form with { Account = "third", Create = true, JoinPassword = "open sesame" });
                Check(await third.EnterAsync(Guid.NewGuid().ToString("N"), zone, look with { Name = "Third" }, Now(at, AvatarAnimState.Idle)) == null, "a third player comes along");
                await DkpChecks.RunAsync(app, friend, third, guest.Id, files, p => Now(p, AvatarAnimState.Idle), Restart, Tell, Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "guilds")
            {
                await Guilds(app, friend, ServerSaves, Check, Until, Wait, Picture);
                await Deleting();
                await Until(() => game.GuildRank == 0 && game.GuildMay == GuildMay.All, "the next leader", 5);
                Check(!File.ReadAllText(Path.Combine(files, "guilds.json")).Contains(guest.Id), "a deleted character is out of the guild, and the next one leads it");
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "rest")
            {
                await OnlineRestChecks.Run(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "recovery")
            {
                await RecoveryChecks.Online(app, () => OnlineClient.LogInAsync(app, new LoginForm("127.0.0.1", Port, "friend", Password, "", false)), () => File.ReadAllText(Path.Combine(files, "server.json")), Tell, Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "wind")
            {
                SwayChecks.Online(app.World!, friend, Check);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "sitting")
            {
                await OnlineSitChecks.Run(app, friend, (p, state) => friend.Move(Now(p, state)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "fainting")
            {
                await OnlineFaintChecks.Run(app, friend, (p, state, health) => friend.Move(Now(p, state) with { Health = health }), moves, Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "banish")
            {
                await OnlineBanishChecks.Run(app, friend, form with { Account = "third" }, Tell, Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "songs")
            {
                await OnlineSongChecks.Run(app, Check, Until, friend, p => Now(p, AvatarAnimState.Idle));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "songguards")
            {
                await OnlineSongChecks.Guards(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "gifts")
            {
                await DebugGiftChecks.Online(app, friend, guest, files, Tell, Check, Until, async () =>
                {
                    app.World!.Gameplay!.Escape.Open();
                    app.World.Gameplay.Escape.CampToRoster();
                    await Until(() => app.SelectReady && app.World == null && app.Menu?.Select != null, "character select on the server");
                    Press("EnterWorld");
                    await Until(() => app.World?.Gameplay != null && !app.Entering, "the way back in");
                });
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "effects")
            {
                await EffectGiverChecks.Online(app, friend, Tell, Check, Until);
                await EffectTextChecks.Sight(app, Check, async () =>
                {
                    app.World!.Gameplay!.Escape.Open();
                    app.World.Gameplay.Escape.CampToRoster();
                    await Until(() => app.SelectReady && app.World == null && app.Menu?.Select != null, "character select on the server");
                    Press("EnterWorld");
                    await Until(() => app.World?.Gameplay != null && !app.Entering, "the way back in");
                });
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "staff")
            {
                await StaffChecks.Online(app, friend, guest, look, files, Tell, Check, Until, Wait);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "repop")
            {
                await RepopChecks.Online(app, friend, Tell, Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "gms")
            {
                string Page() { lock (said) return string.Join("\n", said); }
                await GmChecks.Online(app, friend, guest.Id, look, form, files, Tell, Said, Page, Check, Until, Wait, Picture);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "bosses")
            {
                await OnlineBossChecks.Run(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "raidgear")
            {
                await RaidGearChecks.Online(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "terrorantula")
            {
                await TerrorantulaChecks.Online(app, friend, look, p => friend.Move(Now(p, AvatarAnimState.Run)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "holds")
            {
                await OnlineHoldChecks.Run(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "spells")
            {
                await WorldSpellChecks.Online(game, app.World, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait);
                return failures == 0;
            }
            // Only this part, where the rest has no creatures to test with.
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "delete")
            {
                await Deleting();
                await NewPassword();
                return failures == 0;
            }

            // What they wear, and a change of it without a new body.
            var dressed = new CharacterState(Make("Second", zone).Draft);
            SummonGear.Dress(dressed, GearTier.Starter);
            var other2 = game.OtherPlayers.Single();
            var body = game.Actors.BodyOf(other2.Id);
            friend.Look(look = look with { Gear = CampCheck.Player.WornGear.Of(dressed).Items });
            await Until(() => other2.Gear?.At(EquipSlot.MainHand) != null, "the second player's gear", 5);
            Check(other2.Gear!.At(EquipSlot.Chest)?.Id == dressed.EquippedItemIds[EquipSlot.Chest] && game.Actors.BodyOf(other2.Id) == body, $"the second player's {other2.Gear.At(EquipSlot.Chest)!.Name} and {other2.Gear.At(EquipSlot.MainHand)!.Name} are seen ({game.Actors.WornMeshes(other2.Id)}; {string.Join(", ", game.Actors.InHands(other2.Id))})");
            PlayerLook? firsts = null;
            friend.Appeared += (_, now, _) => firsts = now;
            game.Character.Unequip(EquipSlot.MainHand);
            await Until(() => firsts != null, "the first player's change of weapon", 5);
            Check(new CampCheck.Player.WornGear(firsts!.Gear, 0) is var worn && worn.At(EquipSlot.MainHand) == null && worn.At(EquipSlot.Chest) != null, "and the second sees the first put a weapon away");

            // A lightstone in the pack, seen by the others.
            string stone = ItemDatabase.All.First(i => i.EqNumber == 10300).Id;
            friend.Look(look = look with { Light = 11 });
            await Until(() => game.Actors.LightOf(other2.Id) == 11, "the second player's light", 5);
            Check(game.Actors.LightOf(other2.Id) == 11 && game.Actors.BodyOf(other2.Id) == body, "a greater lightstone shines on the second player");
            friend.Look(look = look with { Light = 0 });
            await Until(() => game.Actors.LightOf(other2.Id) == 0, "the light to go", 5);
            Check(game.Actors.LightOf(other2.Id) == 0, "and goes out when it is put into a bag");
            firsts = null;
            game.Character.Inventory.Gain(stone);
            await Until(() => firsts?.Light == 10, "the first player's light", 5);
            Check(firsts?.Light == 10, "and the second sees the first one's lightstone");
            game.Character.Inventory.Take(stone);

            // The bank's shared places are for one game at a time, and this account has only one in the world.
            (bool Busy, long Stamp)? bank = null;
            friend.Banked += (busy, stamp, _) => bank = (busy, stamp);
            friend.Tell(Msg.Bank, _ => { });
            await Until(() => bank != null, "word of the bank", 5);
            Check(bank is { Busy: false, Stamp: 0 }, "the server opens the bank's shared places");

            // The host opens an expansion while they play.
            Check(friend.Expansion == Expansions.Classic && !ZoneExits.IsOpen("desertofro", "timorous"), "a new server has only the classic game open");
            Tell("expansions kunark");
            await Until(() => friend.Expansion == Expansions.Kunark && Expansions.Open == Expansions.Kunark, "word of the opened expansion", 10);
            Check(ZoneExits.IsOpen("desertofro", "timorous") && !ZoneExits.IsOpen("desertofro", "iceclad"), "the host opens Kunark for everybody at once, and nothing later");
            await Until(() => heard.Any(h => h.Contains("has opened The Ruins of Kunark")), "the line in the chat", 5);
            Check(ServerSaves().Contains("\"Expansions\": 1"), "and the server remembers it");
            Tell("expansions classic");
            await Until(() => Expansions.Open == Expansions.Classic, "word of the closed expansion", 10);
            Check(!ZoneExits.IsOpen("desertofro", "timorous"), "it can be closed again");

            float longest = 0;
            var before = PlaceOf(game);
            for (int i = 0; i < 20; i++)
            {
                friend.Move(Now(at += new Vector3(.6f, 0, 0), AvatarAnimState.Run));
                for (var clock = Stopwatch.StartNew(); clock.ElapsedMilliseconds < 100;)
                {
                    await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
                    var there = PlaceOf(game);
                    longest = Math.Max(longest, there.DistanceTo(before));
                    before = there;
                }
            }
            await Wait(1);
            Check(PlaceOf(game).DistanceTo(at) < .2f, "the second player walks 12 m and arrives");
            Check(longest < 1.5f, $"without jumps, {longest:0.00} m at most in one frame");
            // A fall while moving ahead, longer than the clip.
            double pose = -1;
            int held = 0;
            string shown = "";
            // The cloud's made-up human cannot do anything but stand.
            bool falls = game.Actors.Animation(game.OtherPlayers.Single().Id).Player.HasAnimation("l05");
            for (int i = 0; i < 25 && held < 2; i++)
            {
                friend.Move(Now(at += new Vector3(.3f, 0, 0), AvatarAnimState.Fall));
                await Wait(.1);
                if (i < 8) continue;
                var mover = game.Actors.Animation(game.OtherPlayers.Single().Id).Player;
                shown = mover.CurrentAnimation;
                held = shown == "l05" && mover.IsPlaying() && mover.CurrentAnimationPosition != pose ? 0 : held + 1;
                pose = mover.CurrentAnimationPosition;
            }
            if (falls) Check(shown == "l05" && held < 2, $"someone falling ahead keeps falling, and does not run ({shown})");
            else Check(game.OtherPlayers.Single().Pose == AvatarAnimState.Fall, "someone falling ahead is known to fall. This model has no movement for it, so that is not checked");
            // A busy computer shows it later. A step can get lost, so a game says again and again where its player is.
            for (int i = 0; i < 50 && game.OtherPlayers.Single().Pose != AvatarAnimState.Sit; i++)
            {
                friend.Move(Now(at, AvatarAnimState.Sit));
                await Wait(.1);
            }
            var resting = game.OtherPlayers.Single();
            Check(resting is { Pose: AvatarAnimState.Sit, CurrentHp: 80 }, $"sitting and health are seen ({resting.Pose}, {resting.CurrentHp})");
            moves.Clear();
            app.World.Player.SetTestInput(new Vector2(0, 1));
            await Wait(1);
            app.World.Player.SetTestInput(Vector2.Zero);
            await Wait(.5);
            Check(moves.Count > 5 && new Vector3(moves[^1].X, moves[^1].Y, moves[^1].Z).DistanceTo(app.World.Player.GlobalPosition) < .3f, $"the first player's steps arrive, {moves.Count} of them");
            app.World.Player.PlayOneShot(AvatarAnimState.Wave);
            await Until(() => gestures.Count > 0, "a wave", 3);
            Check(gestures[0] == (byte)AvatarAnimState.Wave, "a wave is seen");

            game.ChatInput("/say Hello there");
            game.ChatInput("/tell Second psst");
            game.ChatInput("/tell Nobody psst");
            game.ChatInput("/who");
            friend.Say(ChatKind.Tell, "firsty", "Hi yourself");
            await Wait(.7);
            var lines = game.Chat.Texts.ToList();
            Check(heard.Any(h => h == "Say Firsty: Hello there") && heard.Any(h => h == "Tell Firsty: psst"), "the second hears talk and tells: " + string.Join(" | ", heard));
            Check(lines.Any(l => l.Contains("Second tells you") && l.Contains("Hi yourself")), "a tell comes back");
            Check(lines.Any(l => l.Contains("Second") && l.Contains("Warrior")), "/who lists both");
            Check(lines.Any(l => l.Contains("Nobody") && !l.StartsWith("You tell")), "a tell to nobody says so");

            string prey = await SharedCreatures(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
            await SharedSkills(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait);
            if (zone == "gfaydark") await ShopChecks.Online(game, app.World, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
            await DropChecks.Online(game, app.World, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until);
            if (zone == "gfaydark") await SharedQuests(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Tell);

            await Rescues(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
            game = app.World!.Gameplay!;
            await Together(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
            await Trades(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);
            await Guilds(app, friend, ServerSaves, Check, Until, Wait, Picture);

            await OnFirmGround();
            await Duels(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);

            await OnFirmGround();
            await Pets(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);

            await TestPlayers(app, friend, p => friend.Move(Now(p, AvatarAnimState.Idle)), Check, Until, Wait, Picture);

            // Another zone and back out.
            string far = zone == "butcher" ? "gfaydark" : "butcher";
            await app.TravelAsync(app.World, far, null);
            await Wait(.5);
            Check(app.World!.ZoneCode == far && seen == "" && !app.World.Gameplay!.OtherPlayers.Any(), "after a change of zone they no longer see each other");
            await Until(() => app.World.Gameplay!.Parties.Own?.Members.Count == 2, "the group in the next zone", 5);
            Check(app.World.Gameplay!.WhereForTest("Second") == zone, "the group holds over a change of zone, and says where the friend is");
            await Picture("3g-elsewhere", .5);
            Check(await friend.EnterAsync(guest.Id, far, look, Now(app.World.Player!.GlobalPosition, AvatarAnimState.Idle)) == null, "the second follows");
            await Until(() => app.World.Gameplay!.OtherPlayers.Any() && seen == "Firsty", "the two to meet again", 5);
            if (far == "butcher")
            {
                // Peg Leg's script calls somebody only since Kunark.
                Tell("expansions kunark");
                await Until(() => Expansions.Open == Expansions.Kunark && friend.Expansion == Expansions.Kunark, "word of the opened expansion", 10);
                await SharedCallings(app, friend, Check, Until);
                Tell("expansions classic");
                await Until(() => Expansions.Open == Expansions.Classic, "word of the closed expansion", 10);
            }
            Check(app.World.Gameplay!.GuildName == "Fires of Test" && app.World.Gameplay.OtherPlayers.Single().Title == "Fires of Test", "the guild holds over a change of zone");
            await Deleting();
            await Until(() => app.World.Gameplay!.Parties.Own == null, "the end of the group", 5);

            app.World.Gameplay!.Escape.Open();
            app.World.Gameplay.Escape.CampToRoster();
            await Until(() => app.SelectReady && app.Menu?.Select != null, "character select on the server");
            Check(app.Online != null && app.Stage!.Draft!.Name == "Firsty", "camping leads to the characters on the server");
            Check(ServerSaves().Contains($"\"{far}\""), "the server knows the new zone");
            await Picture("4-select", 1);
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game again");

            await Places(app, form, far, () => said, Tell, Check, Until, Wait, Picture);

            // The host ends the evening.
            Tell("stop");
            await Until(() => app.Online == null && app.SelectReady, "the way back to single player", 30);
            Check(app.Stage!.Draft!.Name == "Loner" && app.World == null, "when the server stops the game goes back to the player's own characters");
            await Until(() => server!.HasExited, "the server's end", 15);
            Check(server!.ExitCode == 0, $"the server ends by itself with {server.ExitCode}");
            Check(File.ReadAllText(Directory.GetFiles(CharacterSave.DirectoryPath).Single()) == alone, "the single player character is untouched");
            Check(!Directory.Exists(Path.Combine(CharacterSave.TestFolder!, "world")) || Directory.GetFiles(Path.Combine(CharacterSave.TestFolder!, "world"), "*", SearchOption.AllDirectories).Length == 0, "and so are the zones of single player");
            await Picture("5-stopped", .5);

            // The next day. The zone has slept long enough for the dead to come back.
            string sleeping = Path.Combine(files, "zones", zone + ".json"), kept = File.ReadAllText(sleeping);
            var sleep = System.Text.Json.Nodes.JsonNode.Parse(kept)!;
            Check(sleep["Actors"]![prey]?["Dead"]?.GetValue<bool>() == true, "the server remembers who is dead");
            sleep["SleptMs"] = sleep["SleptMs"]!.GetValue<long>() - 86_400_000;
            File.WriteAllText(sleeping, sleep.ToJsonString());
            await StartServer();
            app.OpenLogin();
            await TryLogin("Paula", "not the password", "", false);
            Check(app.Online == null, "a wrong password is refused: " + app.LoginPage?.Status);
            await Wait(2);
            await TryLogin("Paula", Password, "", false);
            Check(app.Online != null, "the player logs in again " + app.LoginPage?.Status);
            await Until(() => app.SelectReady && app.Menu?.Select != null && app.Stage?.Draft?.Name == "Firsty", "the character of yesterday");
            Check(app.Stage!.ZoneCode == far, "the character is where they were");
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game on the second day");
            await app.TravelAsync(app.World!, zone, null);
            game = app.World!.Gameplay!;
            await Until(() => game.HasCreatures, "the creatures on the second day", 30);
            Tell("zones");
            await Until(() => game.Content.FindNpc(prey)!.IsAlive, "the dead to come back", 5);
            Check(true, "the dead have come back while the zone slept");

            // One that attacks on sight.
            var fierce = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && game.MobOf(n) is { AttacksOnSight: true }).MinBy(n => n.Def.Level)!;
            game.Character.SetLevel(Math.Max(1, fierce.Def.Level - 1));
            game.Character.RestoreAll();
            app.World.Player!.TeleportTo(new Vector3(fierce.WorldX + 3, fierce.WorldY + .1f, fierce.WorldZ));
            await Until(() => game.MobOf(fierce) is { Aggroed: true, Holder: null }, "a creature to attack first", 15);
            Check(true, $"{fierce.Name} attacks on sight");
            friend = await OnlineClient.LogInAsync(app, new LoginForm("127.0.0.1", Port, "friend", Password, "", false));
            CreatureVitals? about = null;
            friend.Shared += (kind, r) =>
            {
                if (kind == Msg.Creatures) { r.ReadBoolean(); for (int n = r.ReadUInt16(); n > 0; n--) if (CreatureState.Read(r) is var c && c.Id == fierce.Id) about = c.Vitals; }
                else if (kind == Msg.Vitals) for (int n = r.ReadUInt16(); n > 0; n--) { ushort number = r.ReadUInt16(); var v = CreatureVitals.Read(r); if (number == fierce.Number) about = v; }
            };
            Check(await friend.EnterAsync(guest.Id, zone, look, Now(app.World.Player.GlobalPosition + new Vector3(60, 0, 0), AvatarAnimState.Idle)) == null, "the second player comes later");
            await Until(() => about is { } v && v.Holder == app.Online!.Id, "word of the fight to the newcomer", 10);
            Check(true, "someone who comes later sees the fight");
            await app.TravelAsync(app.World, far, null);
            await Until(() => about is { Holder: 0 }, "the creature to give up", 15);
            Check(true, "it lets go when its foe leaves the zone");
            server!.Kill(); // As when the power fails.
            await Until(() => app.Reconnecting != null, "notice of the lost server", 90);
            var lost = app.World;
            await StartServer();
            await Until(() => app.World != lost && app.World?.Gameplay is { HasCreatures: true } && app.Reconnecting == null && !app.Entering, "the way back to a server that started again", 90);
            Check(app.Online is { Connected: true } && app.World!.ZoneCode == far, "a server that starts again after a crash takes the player back");
            server!.Kill();
            await Until(() => app.Reconnecting != null, "notice of the second loss", 90);
            app.Reconnecting!.GiveUpForTest();
            await Until(() => app.Online == null && app.SelectReady, "the end of the wait", 30);
            Check(app.Stage!.Draft!.Name == "Loner", "whoever does not want to wait is back at their own characters");
        }
        catch (Exception ex) { Check(false, ex.ToString()); }
        finally
        {
            GD.Print($"ONLINE {failures} failures");
            // First, so that nothing below can leave it running.
            if (server is { HasExited: false })
            {
                // Also says how close anybody has come to the limits of server-attacks.md.
                try { Tell("load"); server.WaitForExit(300); } catch (IOException) { }
                server.Kill();
            }
            // Its log stays open until it is really gone.
            server?.WaitForExit(5000);
            friend?.Close();
            app.StopSaving();
            CharacterSave.TestFolder = null;
            folder.Delete(true);
        }
        return failures == 0;
    }

    /// <summary>Several raids at once, lost connections, and bans.</summary>
    private static async Task Places(CampCheckApp app, LoginForm form, string zone, Func<List<string>> said, Action<string> tell, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        async Task<(OnlineClient, CharacterSave, PlayerLook)> Come(string account, string name, CharacterSave? before = null)
        {
            var client = await OnlineClient.LogInAsync(app, form with { Account = account, JoinPassword = "open sesame", Create = before == null });
            var save = before ?? Make(name, zone);
            var look = new PlayerLook(name, (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 5);
            Check(await client.EnterAsync(save.Id, zone, look, At()) == null, $"{name} comes too");
            return (client, save, look);
        }
        PlayerMove At() { var p = app.World!.Player!.GlobalPosition; return new((uint)Time.GetTicksMsec(), p.X + 2, p.Y, p.Z, 0, (byte)AvatarAnimState.Idle, 100); }
        bool Said(string text) { lock (said()) return said().Any(l => l.Contains(text)); }
        void Ask(OnlineClient who, PartyAct act, string name = "") => who.Tell(Msg.PartyAsk, w => { w.Write((byte)act); w.Write(name); w.Write(""); w.Write(0); });
        var own = app.World!.Gameplay!;
        bool Read(string text) => own.Chat.FeedForTest(0).Contains(text);
        async Task Key(bool alt)
        {
            own.GetViewport().PushInput(new InputEventKey { PhysicalKeycode = Godot.Key.R, Keycode = Godot.Key.R, Unicode = 'r', AltPressed = alt, Pressed = true });
            own.GetViewport().PushInput(new InputEventKey { PhysicalKeycode = Godot.Key.R, Keycode = Godot.Key.R, AltPressed = alt });
            await Wait(.2);
        }
        own.Social.Toggle(own.Social.Friends, "Thirdy");
        var (third, thirdSave, thirdLook) = await Come("third", "Thirdy");
        var (fourth, _, _) = await Come("fourth", "Fourthy");
        await Until(() => Read("Thirdy has come online"), "the news about a friend", 5);
        await Wait(.5);
        Check(!Read("Fourthy has come online"), "a friend who logs in is news, a stranger is not");
        await Key(false);
        Check(Read("Nobody has sent you a tell yet"), "R without a tell says so");
        third.Say(ChatKind.Tell, own.Character.Name, "Where are you?");
        await Until(() => Read("Where are you?"), "the tell", 5);
        await Key(false);
        var line = own.Chat.FindChildren("*", "LineEdit", true, false).OfType<LineEdit>().FirstOrDefault(e => e.HasFocus());
        Check(line?.Text == "/tell Thirdy ", $"R begins an answer to whoever sent the last tell: \"{line?.Text}\"");
        line?.Clear();
        line?.ReleaseFocus();
        await Wait(.2);
        await Key(true);
        Check(own.Standings.Visible, "Alt+R opens the factions");
        await Key(true);
        third.Close();
        await Until(() => Read("Thirdy has gone offline"), "the news that a friend has left", 5);
        own.Social.Toggle(own.Social.Friends, "Thirdy");
        (third, thirdSave, thirdLook) = await Come("third", "Thirdy", thirdSave);
        try
        {
            // What each of them hears of a raid: the number of people in it, or 0.
            var raids = new Dictionary<OnlineClient, int>();
            foreach (var who in new[] { third, fourth })
                who.Partied += (kind, r) =>
                {
                    if (kind != Msg.Party) return;
                    r.BaseStream.Position = 1;
                    bool raid = r.ReadBoolean();
                    int all = 0;
                    void People() { for (int n = r.ReadByte(); n > 0; n--) { r.ReadUInt16(); PlayerLook.Read(r); r.ReadString(); all++; } }
                    People();
                    all = 0;
                    for (int n = r.ReadByte(); n > 0; n--) People();
                    if (raid) for (int i = 0; i < 5; i++) People();
                    raids[who] = all;
                };
            var known = KnownServer.Read().First();
            int players = await OnlineClient.AskAsync(app, known);
            Check(players == 3, $"the list of servers can say that {players} are playing");

            var mine = app.World!.Gameplay!.Parties;
            mine.CreateRaid(app.World.Gameplay.Character);
            await Until(() => mine.RaidLeader != null, "the first raid", 5);
            Ask(third, PartyAct.CreateRaid);
            Ask(third, PartyAct.RaidInvite, "Fourthy");
            await Wait(.4);
            fourth.Tell(Msg.PartyAnswer, w => w.Write(true));
            await Until(() => raids.GetValueOrDefault(third) == 2 && raids.GetValueOrDefault(fourth) == 2, "the second raid", 5);
            Check(mine.RaidLeader == app.World.Gameplay.Character && mine.Raiders.Count() == 1, "two raids stand side by side, each with its own people");
            Ask(third, PartyAct.Disband);
            await Until(() => raids[third] == 0 && raids[fourth] == 0, "the end of the second raid", 5);
            Check(mine.RaidLeader != null, "and one ends without the other");
            Ask(third, PartyAct.Leave);
            Ask(fourth, PartyAct.Leave);
            await Wait(.4);
            mine.RaidInvite(app.World.Gameplay.Character, app.World.Gameplay.PersonForTest("Thirdy")!);
            await Wait(.4);
            third.Tell(Msg.PartyAnswer, w => w.Write(true));
            await Until(() => mine.Raiders.Count() == 2 && raids[third] == 2, "somebody new in the raid", 5);

            // The player's cable is pulled.
            var stood = app.World.Player!.GlobalPosition;
            int number = app.Online!.Id;
            var old = app.World;
            app.Online.CutForTest();
            await Until(() => app.Reconnecting != null, "the window about the lost connection", 5);
            await Picture("6-lost", .3);
            await Until(() => app.World != old && app.World?.Gameplay != null && !app.Entering && app.World.Gameplay.Parties.RaidLeader != null, "the way back", 60);
            mine = app.World!.Gameplay!.Parties;
            Check(app.Online!.Id == number && app.World.Player!.GlobalPosition.DistanceTo(stood) < 2f, "after a lost connection the player is back where they were");
            Check(mine.RaidLeader == app.World.Gameplay.Character && mine.Raiders.Count() == 2, "and still leads the raid");
            await Until(() => app.World.Gameplay.OtherPlayers.Count() == 2, "the others around them", 5);

            // The other one is gone long enough for the server to notice first.
            third.CutForTest();
            await Until(() => Said("Thirdy has lost the connection"), "the server to miss somebody", 90);
            await Wait(1);
            Check(mine.Raiders.Count() == 2 && app.World.Gameplay.WhereForTest("Thirdy") == "", $"the raid waits for whoever lost the connection ({mine.Raiders.Count()}, {app.World.Gameplay.WhereForTest("Thirdy") ?? "here"})");
            await third.ResumeAsync();
            Check(await third.EnterAsync(thirdSave.Id, zone, thirdLook, At()) == null, "they come back without a password");
            await Until(() => app.World.Gameplay.WhereForTest("Thirdy") == null && mine.Raiders.Count() == 2, "them in the raid again", 5);

            string why = "";
            fourth.Ending += text => why = text;
            tell("ban Fourthy Too loud.");
            await Until(() => !fourth.Connected, "the end for the banned one", 10);
            string refused = "";
            try { (await OnlineClient.LogInAsync(app, form with { Account = "fourth", Create = false })).Close(); } catch (OnlineException ex) { refused = ex.Message; }
            Check(why.Contains("Too loud.") && refused.Contains("banned") && !fourth.CanResume, "a banned player is sent away and not let in again: " + refused);
            tell("unban fourth");
            await Wait(.4);
            var again = await OnlineClient.LogInAsync(app, form with { Account = "fourth", Create = false });
            Check(again.Connected, "and may come back when the host says so");
            again.Close();
        }
        finally { third.Close(); fourth.Close(); }
        await Until(() => app.World!.Gameplay!.Parties.RaidLeader == null, "the end of the raid when the other one leaves", 5);
    }

    /// <summary>The friend kills whatever came by and joined in, so that the next check begins in peace.</summary>
    private static async Task EndFights(GameplaySession game, OnlineClient friend, Func<Func<bool>, string, double, Task> Until)
    {
        foreach (var mob in game.Combat.AllMobs.Where(game.Combat.InFightWith).ToList())
            if (game.Content.Npcs.FirstOrDefault(n => n.IsRemote && game.MobOf(n) == mob) is { } npc)
            {
                GD.Print($"ONLINE      {npc.Name}, level {npc.Def.Level}, had joined in");
                friend.Tell(Msg.Hit, w => { w.Write(npc.Number); w.Write(1_000_000); w.Write(false); w.Write(false); w.Write(false); });
            }
        await Until(() => !game.Combat.HasEngagedEnemy(), "the end of every fight", 10);
        if (game.Combat.IsAutoAttacking) game.ToggleAutoAttack();
    }

    /// <summary>Ends whatever a creature did to keep the player from acting.</summary>
    private static void WakeUp(GameplaySession game)
    {
        foreach (var effect in game.Character.ActiveEffects.Where(e => e.IsStun || e.IsMez || e.IsFear).ToList()) game.Character.RemoveEffect(effect.Id);
    }

    /// <summary>The creatures both players see are the server's, and they fight them together.</summary>
    private static async Task<string> SharedCreatures(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        await Until(() => game.HasCreatures, "the server's creatures", 30);
        var mine = game.Content.Npcs.Where(n => n.IsRemote).ToList();
        Check(mine.Count > 50 && mine.All(n => n.Number != 0), $"{mine.Count} creatures come from the server, {mine.Count(n => n.IsAlive)} of them alive");
        var before = mine.ToDictionary(n => n, n => n.WorldPosition);
        await Wait(6);
        int walked = mine.Count(n => n.IsAlive && System.Numerics.Vector3.Distance(n.WorldPosition, before[n]) > .5f);
        Check(walked > 0, $"{walked} of them have walked somewhere");

        // What the second player's game hears.
        var vitals = new Dictionary<ushort, CreatureVitals>();
        var effects = new Dictionary<ushort, int>();
        var states = new List<CreatureState>();
        (int Sharers, bool Credited, bool Loot)? end = null;
        int swings = 0;
        friend.Shared += (kind, r) =>
        {
            switch (kind)
            {
                case Msg.Creatures: r.ReadBoolean(); for (int n = r.ReadUInt16(); n > 0; n--) { var s = CreatureState.Read(r); states.Add(s); vitals[s.Number] = s.Vitals; } break;
                case Msg.Vitals: for (int n = r.ReadUInt16(); n > 0; n--) vitals[r.ReadUInt16()] = CreatureVitals.Read(r); break;
                case Msg.Effects: effects[r.ReadUInt16()] = r.ReadByte(); break;
                case Msg.Acted: if (r.ReadUInt16() > 0 && r.ReadByte() == (byte)AvatarAnimState.Attack) swings++; break;
                case Msg.Died: r.ReadUInt16(); end = (r.ReadByte(), r.ReadBoolean(), r.ReadBoolean()); break;
            }
        };
        void Ask(Msg kind, SpawnedNpc npc, Action<BinaryWriter> body) => friend.Tell(kind, w => { w.Write(npc.Number); body(w); });

        // A lonely creature that is no match for two.
        // Not one of those that come back within a minute: later the zone must fall asleep with it dead.
        var prey = mine.Where(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && n.Def.Level is >= 5 and <= 8 && game.MobOf(n) is { AttacksOnSight: false } && n.Def.Point is not { RespawnSeconds: < 300 })
            .MaxBy(n => mine.Where(o => o != n && o.IsAlive).Min(o => System.Numerics.Vector3.Distance(o.WorldPosition, n.WorldPosition)))!;
        var mob = game.MobOf(prey)!;
        string dead = prey.Id;
        var player = app.World.Player!;
        void Stand(float away)
        {
            player.TeleportTo(new Vector3(prey.WorldX + away, prey.WorldY + .1f, prey.WorldZ));
            player.SetFacingYaw(-MathF.PI / 2); // Towards it.
        }
        Stand(4);
        walk(new Vector3(prey.WorldX - 2, prey.WorldY, prey.WorldZ));
        game.Character.SetLevel(8);
        game.Character.RestoreAll();
        game.SelectTarget(prey);
        await Wait(1);
        int full = mob.Hp;
        GD.Print($"ONLINE      fighting {prey.Name}, level {prey.Def.Level}, {full} health, {prey.WorldX:0} {prey.WorldY:0} {prey.WorldZ:0}");
        Ask(Msg.Hit, prey, w => { w.Write(5); w.Write(true); w.Write(false); w.Write(false); w.WriteSource("Test [Strike]"); });
        await Until(() => mob.Hp < full && mob.Aggroed && vitals.GetValueOrDefault(prey.Number).Hp < full, "the friend's blow", 5);
        Check(mob.Hp == full - 5 && mob.Holder != null && vitals.GetValueOrDefault(prey.Number).Hp == full - 5, "the second player's blow is seen by both, and the creature turns on them");
        await Wait(1);
        Check(!game.Combat.InFightWith(mob), "the first player is not in that fight");
        string whose = game.OtherPlayers.Single().Name;
        bool Wrote(string line) => game.Chat.Texts.Any(t => t.EndsWith(line));
        Check(Wrote($"{whose}'s Test Strike - 5 damage to {prey.Name}"), "the chat says whose blow it was and which");

        // The target window has the server's level, also after a quest there has changed it.
        var shown = game.TargetFrameForTest;
        Check(shown.LevelText == $"Level {prey.Def.Level}", $"the target window says {shown.LevelText}");
        if (mine.FirstOrDefault(n => n.IsAlive && n.Def.Point == null) is { } fixedOne)
        {
            int usual = fixedOne.Def.Level;
            void Rank(int level) => game.ReceiveForTest(new(fixedOne.Number, fixedOne.Id, fixedOne.Def.OccupantType, (byte)level, true, fixedOne.Def.Provoked,
                vitals[prey.Number] with { Hp = fixedOne.CurrentHp, MaxHp = fixedOne.MaxHp, Holder = 0 }, fixedOne.WorldX, fixedOne.WorldY, fixedOne.WorldZ, fixedOne.Yaw,
                "", 0, 0f, -1, fixedOne.LootSeed, fixedOne.Def.Shape, (byte)fixedOne.Rest));
            game.SelectTarget(fixedOne);
            Rank(usual + 3);
            await Wait(.5);
            Check(shown.LevelText == $"Level {usual + 3}", $"a changed level of {fixedOne.Name} from the server is shown: {shown.LevelText}");
            var tint = ContentWorldRenderer.ColorOf(Experience.Con(game.Character.Level, usual + 3));
            Check(shown.NameColor == tint && game.Actors.NameColorForTest(fixedOne.Id) == tint, "both of its names have the color of that level");
            Check(mine.Where(n => n.IsAlive && !n.IsPlayer).All(n => game.Actors.NameColorForTest(n.Id) is not { } ink || ink == ContentWorldRenderer.ColorOf(Experience.Con(game.Character.Level, n.Def.Level))), "and so have all creatures that are not targeted");
            Rank(usual);
            game.SelectTarget(prey);
            await Wait(.5);
            Check(shown.LevelText == $"Level {prey.Def.Level}" && fixedOne.Def.Level == usual, "and back");
        }
        // In some zones, such as West Freeport, every creature has one.
        else GD.Print("ONLINE skipped: a changed level, because every creature here has a spawn point");
        game.SelectTarget(game.OtherPlayers.Single());
        Check(game.TargetFrameForTest.LevelText == $"Level {game.OtherPlayers.Single().Def.Level}", "the target window shows another player's level");
        Check(shown.NameColor == new Color(Folio.Gold), "another player's name keeps its color");
        game.SelectTarget(prey);

        // The first one joins in and takes it over.
        game.Combat.Anger(mob, 500);
        await Until(() => mob.Aggroed && mob.Holder == null, "the creature to turn", 5);
        await Until(() => vitals[prey.Number].Holder == app.Online!.Id, "word of it to the second", 5);
        Check(true, "both know whom it is after");
        // Where there is ground, or the player falls out of its reach.
        var off = Room(app, new Vector3(prey.WorldX, prey.WorldY, prey.WorldZ), 9, 6) ?? (Vector3.Right, 9f);
        player.TeleportTo(new Vector3(prey.WorldX, prey.WorldY + .1f, prey.WorldZ) + off.Way * off.Room);
        int health = game.Character.Hp;
        // Some spit or breathe from afar first.
        await Until(() => game.Character.Hp < health && prey.WorldPosition is var p && new Vector3(p.X, p.Y, p.Z).DistanceTo(player.GlobalPosition) < 5, "its first blow", 20);
        Check(System.Numerics.Vector3.Distance(prey.WorldPosition, new System.Numerics.Vector3(player.GlobalPosition.X, player.GlobalPosition.Y, player.GlobalPosition.Z)) < 5, $"it follows the first player and hits for {health - game.Character.Hp}");
        await Until(() => swings > 0, "the swing on the second screen", 5);
        Check(true, "the second player sees it swing");
        await Picture("3b-fight", .2);

        // Effects from one are on it for both.
        Ask(Msg.Enchant, prey, w => { w.Write(false); SharedZone.WriteEffect(w, new ActiveEffect { Id = "test_root", Name = "Test Root", HpPerTick = -1, IsDebuff = true, DurationSeconds = 30, RemainingSeconds = 30 }); });
        await Until(() => mob.Effects.Any(e => e.Id == "test_root") && effects.GetValueOrDefault(prey.Number) == 1, "the effect", 5);
        Check(mob.Effects.Single().Caster is { } caster && caster != game.Combat, "the second player's spell is on it for both");
        game.Combat.Far!.Enchant(mob, new ActiveEffect { Id = "test_burn", Name = "Test Burn", HpPerTick = -1, IsDebuff = true, DurationSeconds = 30, RemainingSeconds = 30 }, own: false);
        await Until(() => Wrote($"{whose}'s Test Root - 1 damage to {prey.Name}") && Wrote($"Test Burn - 1 damage to {prey.Name}"), "the lines about both spells", 15);
        Check(!Wrote($"'s Test Burn - 1 damage to {prey.Name}"), "what spells do over time has their names, and the other player's");
        using (var sheets = new EffectIconChecks.Sheets())
        {
            var burning = Game.Combat.SpellEffects.Build(MobClassDatabase.Spells.First(s => s.Id == 6), 10, 10, onPlayer: false, new Random(1))!;
            Ask(Msg.Enchant, prey, w => { w.Write(false); SharedZone.WriteEffect(w, burning); });
            await Until(() => shown.EffectSymbolsForTest.Contains(GameIcons.Effect(burning.Id)!), $"the icon of {burning.Name}", 5);
            Check(GameIcons.Effect(burning.Id) is { } its && its.StartsWith("spells/"), $"the target window shows {burning.Name} from the server with its own icon");
        }

        // Both hurt it, and the second one more.
        long experience = game.Character.Experience;
        int before2 = mob.Hp;
        Stand(1);
        // It may have stunned the player.
        await Until(() => { WakeUp(game); if (!game.Combat.IsAutoAttacking) game.ToggleAutoAttack(); return game.Combat.IsAutoAttacking; }, "the attack", 10);
        await Until(() => mob.PlayerDamage > 0 && mob.Hp < before2, "the first player's blow", 30);
        Check(mob.PlayerDamage > 0, $"the first player hits for {mob.PlayerDamage}");
        Ask(Msg.Hit, prey, w => { w.Write(100000); w.Write(true); w.Write(false); w.Write(false); });
        await Until(() => !prey.IsAlive, "its death", 5);
        await Wait(.5);
        Check(end is { Sharers: 2, Credited: true, Loot: true }, $"the second did more and gets its loot: {end}");
        Check(prey.LootIsOthers, "it has nothing for the first player");
        Check(game.Character.Experience > experience, $"but they share the experience: {game.Character.Experience - experience}");
        await Picture("3c-corpse", .5);
        Check(!mob.Aggroed && !game.Combat.InFightWith(mob), "the fight is over");
        await EndFights(game, friend, Until);

        // The second player's poison kills on its own, and that is their business alone.
        end = null;
        var sick = mine.Where(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && game.MobOf(n) is { AttacksOnSight: false, Aggroed: false } && System.Numerics.Vector3.Distance(n.WorldPosition, prey.WorldPosition) > 40).MinBy(n => n.Def.Level)!;
        experience = game.Character.Experience;
        Ask(Msg.Enchant, sick, w => { w.Write(false); SharedZone.WriteEffect(w, new ActiveEffect { Id = "test_poison", Name = "Test Poison", IsDebuff = true, DurationSeconds = 60, RemainingSeconds = 60, HpPerTick = -50 }); });
        await Until(() => !sick.IsAlive, "the poison to kill", 40);
        await Wait(.3);
        Check(end is { Sharers: 1, Credited: true, Loot: true } && !sick.KillCredited && game.Character.Experience == experience, $"poison of one kills for one: {end}");

        // One that casts spells.
        int casts = 0;
        friend.Shared += (kind, _) => { if (kind == Msg.Cast) casts++; };
        if (mine.Where(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && game.MobOf(n) is { MaxMana: > 0 }).MinBy(n => n.Def.Level) is { } mage)
        {
            prey = mage;
            game.Character.SetLevel(Math.Max(20, mage.Def.Level + 5));
            game.Character.RestoreAll();
            Stand(6);
            walk(new Vector3(mage.WorldX - 5, mage.WorldY, mage.WorldZ));
            game.Combat.Anger(game.MobOf(mage)!, 500);
            await Until(() => casts > 0 || !game.Character.IsAlive, "a spell", 60);
            Check(casts > 0, $"{mage.Name}, level {mage.Def.Level}, casts at the first player and the second sees it");
            // The server keeps its mana, and both games show the bar.
            Check(mage.ManaPart >= 0 && game.Actors.BarsForTest(mage.Id) is { Mana: >= 0 }, "it has a mana bar below its name");
            int most = game.MobOf(mage)!.MaxMana;
            game.Combat.Far!.Drain(game.MobOf(mage)!, most / 2);
            await Until(() => vitals.GetValueOrDefault(mage.Number) is { Mana: > 0 } v && v.Mana < most * 3 / 4 || !mage.IsAlive, "the mana it lost", 10);
            await Wait(.3);
            var bars = game.Actors.BarsForTest(mage.Id);
            int left = vitals.GetValueOrDefault(mage.Number).Mana * 100 / most;
            Check(left < 75 && bars is { } b && Math.Abs(b.Mana * 100 - left) < 15, $"the second player is told {left}% mana, and the first one's bar shows {bars?.Mana:P0}");
            GD.Print("ONLINE      " + string.Join(" | ", game.Chat.Texts.TakeLast(8)));
            Ask(Msg.Hit, mage, w => { w.Write(100000); w.Write(false); w.Write(false); w.Write(false); });
            await Until(() => !mage.IsAlive, "the caster's death", 5);
        }

        // A kill of the first player with something on it.
        var bodies = new Dictionary<string, SharedBody>();
        SharedBody? granted = null;
        friend.Shared += (kind, r) =>
        {
            if (kind == Msg.Bodies) for (int n = r.ReadUInt16(); n > 0; n--) { var b = SharedBody.Read(r); bodies[b.What.Id] = b; }
            else if (kind == Msg.Bereft) bodies.Remove(r.ReadString());
            else if (kind == Msg.Granted) granted = SharedBody.Read(r);
        };
        string thing = ItemDatabase.All.First(i => i.InWorld && !i.IsNoDrop).Id;
        int Have() => game.Character.Inventory.AllIds().Count(i => i == thing);
        int had = Have();
        var roll = game.Loot.Roll;
        game.Loot.Roll = _ => new(0, [new InventoryItem { Id = thing, Count = 1 }]);
        // One in armor or with a color of its own, so that its corpse can lose it.
        int Skin(SpawnedNpc n) => ActorModels.LookOf(app.World!.ZoneCode, n.Def).Skin;
        var fat = mine.Where(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && game.MobOf(n) is { Aggroed: false }).OrderBy(n => Skin(n) == 0).ThenBy(n => game.MobOf(n)!.AttacksOnSight).ThenBy(n => n.Def.Level).First();
        game.Combat.Far!.Hit(game.MobOf(fat)!, 100000, false);
        await Until(() => game.Loot.Pending.Count > 0 && bodies.Count > 0, "a corpse for both", 5);
        game.Loot.Roll = roll;
        var corpse = bodies.Values.Single();
        Check(corpse is { Free: false, What.Drops.Count: 0 } && corpse.What.Name == fat.Name, "the second player sees the corpse, but not what is on it");
        Check(corpse.What.Skin == Skin(fat), $"and it looks like {fat.Name} did (look {Skin(fat)}{(Skin(fat) == 0 ? ", nobody in armor or color was left" : "")})");
        game.FreeAfter = 1;
        await Until(() => corpse.What.Id is var id && bodies[id].Free && game.Loot.Free.Count == 1, "the corpse to be free", 10);
        Check(game.Loot.Pending.Count == 0 && bodies[corpse.What.Id].What.Drops.Single().Id == thing, "after a while anybody may loot it");
        await Picture("3d-free", .3);
        friend.Tell(Msg.ClaimBody, w => w.Write(corpse.What.Id));
        await Until(() => granted != null && game.Loot.Free.Count == 0, "the second player to get it", 5);
        Check(granted!.What.Drops.Single().Id == thing && game.Bodies.Count == 1, "who reaches first gets it, and the other sees that");
        Check(game.Bodies.Single().What.Skin == Skin(fat), "it keeps its look when someone gets it");
        friend.Tell(Msg.Body, new SharedBody { What = granted.What, Free = true }.Write);
        await Until(() => game.Loot.Free.Count == 1, "it to be free again", 5);
        game.Loot.Take(thing);
        await Until(() => Have() > had, "the item", 5);
        await Until(() => bodies.Count == 0, "the empty corpse to go", 5);
        // Corpses without loot fade by themselves.
        await Until(() => game.Actors.CorpseCount == 0, "every corpse to go", 10);
        Check(game.Loot.Pending.Count == 0 && game.Bodies.Count == 0, "the first player takes it back, and the empty corpse is gone for both");
        game.FreeAfter = 180;

        // Doors, levers and lifts. The first player's game has them only where EverQuest is installed.
        var doors = ZoneDoorData.Load(app.World.ZoneCode).Where(d => d.Present && d.Usable).ToList();
        var stands = new Dictionary<int, bool>();
        friend.Shared += (kind, r) => { if (kind == Msg.Doors) for (int n = r.ReadUInt16(); n > 0; n--) { int id = r.ReadInt32(); stands[id] = r.ReadBoolean(); r.ReadSingle(); } };
        if (doors.Find(d => d.Kind == DoorKind.Lever && d.Trigger > 0) is { } lever)
        {
            friend.Tell(Msg.UseDoor, w => { w.Write(lever.Id); w.Write(false); });
            await Until(() => stands.GetValueOrDefault(lever.Id) && stands.GetValueOrDefault(lever.Trigger), "the lever and its lift", 5);
            Check(game.Doors?.Find(lever.Trigger) is not { Open: false }, "a lever moves its lift for everyone");
            await Until(() => !stands[lever.Trigger], "the lift to go back", 40);
            Check(true, "the lift goes back by itself");
        }
        return dead;
    }

    /// <summary>Thieves, and those who slip out of a fight.</summary>
    private static async Task SharedSkills(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        var game = app.World!.Gameplay!;
        var player = app.World.Player!;
        var stolen = new List<(ushort Number, ushort By, int Copper, string Item)>();
        friend.Shared += (kind, r) => { if (kind == Msg.Stolen) stolen.Add((r.ReadUInt16(), r.ReadUInt16(), r.ReadInt32(), r.ReadString())); };
        void Beside(SpawnedNpc npc, bool both)
        {
            player.TeleportTo(new Vector3(npc.WorldX + 1.5f, npc.WorldY + .1f, npc.WorldZ));
            player.SetFacingYaw(-MathF.PI / 2);
            if (both) walk(new Vector3(npc.WorldX - 1.5f, npc.WorldY, npc.WorldZ));
            game.SelectTarget(npc);
        }
        await EndFights(game, friend, Until);
        int level = game.Character.Level;
        game.Character.SetLevel(50);
        game.Character.RestoreAll();
        foreach (string id in new[] { "rogue_pick_pocket", "monk_feign_death", "warrior_disarm", ClassSkills.EvadeId }) game.Character.LearnAbility(id);
        foreach (string skill in new[] { SkillDatabase.PickPocket, SkillDatabase.FeignDeath, SkillDatabase.Disarm, SkillDatabase.Hide }) game.Character.SetSkill(skill, 250);
        // The buttons belong to other classes than this character's.
        game.Character.SetAllAbilities(true);

        // Somebody peaceful who has more than one coin. Merchants carry none, but guards do.
        if (game.Content.Npcs.Where(n => n.IsAlive && n.IsRemote && (!n.Def.IsAttackable || n.Def.IsPeacefulGuard) && n.Def.FactionGroup != 0 && n.Def.Level < 45 && game.LeftOn(n) is { Copper: > 30 }).MinBy(n => n.Def.Level) is { } rich)
        {
            int purse = game.LeftOn(rich).Copper, had = game.Combat.CoinsCopper;
            Beside(rich, false);
            await Wait(.4);
            // Luck that is neither noticed nor fails, and goes for the coins.
            game.SkillLuck = new Lucky();
            bool tried = game.Combat.TryUseAbility("rogue_pick_pocket");
            GD.Print($"ONLINE      robbing {rich.Name}, level {rich.Def.Level}: {tried}, {string.Join(" | ", game.Chat.Texts.TakeLast(3))}");
            await Until(() => stolen.Count > 0, "word of the theft", 5);
            int got = game.Combat.CoinsCopper - had;
            Check(got > 0 && stolen[0] == (rich.Number, app.Online!.Id, got, "") && game.LeftOn(rich).Copper == purse - got, $"the first player steals {got} of the {purse} copper of {rich.Name}, and the second hears of it");
            friend.Tell(Msg.Steal, w => { w.Write(rich.Number); w.Write(1_000_000); w.Write("no_such_thing"); });
            await Until(() => stolen.Count > 1, "the second theft", 5);
            Check(stolen[1].Copper == purse - got && stolen[1].Item == "", $"the second gets no more than what is left ({stolen[1].Copper})");
            await Until(() => game.LeftOn(rich).Copper == 0, "word of it", 5);
            Check(!rich.Def.Provoked && rich.IsAlive, "and nobody has to fight for it");
        }
        else Check(false, "somebody here can be robbed: " + string.Join(" | ", game.Content.Npcs.Where(n => n.Def.Kind != NpcKind.Mob && n.Def.FactionGroup != 0 && game.LeftOn(n).Copper > 0)
            .Select(n => $"{n.Name}, level {n.Def.Level}, {game.LeftOn(n).Copper} copper, alive {n.IsAlive}, remote {n.IsRemote}, provoked {n.Def.Provoked}, {game.Factions.Regard(n.Def)}")));
        game.SkillLuck = Random.Shared;

        // A fight that the first player leaves to the second.
        var prey = game.Content.Npcs.Where(n => n.IsAlive && n.IsRemote && n.Def.IsAttackable && game.MobOf(n) is { AttacksOnSight: false, Aggroed: false }).MaxBy(n => n.MaxHp)!;
        var mob = game.MobOf(prey)!;
        game.Character.DebugUnkillable = true;
        Beside(prey, true);
        await Wait(1);
        void Both(float mine)
        {
            friend.Tell(Msg.Anger, w => { w.Write(prey.Number); w.Write(100f); w.Write(false); });
            game.Combat.Anger(mob, mine);
        }
        Both(500);
        await Until(() => mob.Aggroed && mob.Holder == null, "the creature to turn to the first player", 5);
        async Task Leave(string id, string how)
        {
            for (var clock = Stopwatch.StartNew(); mob.Holder == null || !mob.Aggroed;)
            {
                if (clock.Elapsed.TotalSeconds > 60) throw new TimeoutException(how);
                // It may have stunned the player.
                game.Character.ClearEffects();
                game.Combat.TryUseAbility(id);
                await Wait(.3);
            }
            Check(mob.Aggroed && mob.IsAlive, $"{how}, and {prey.Name} turns to the second player");
        }
        await Leave(ClassSkills.EvadeId, "the first player evades");
        Both(5000);
        await Until(() => mob.Aggroed && mob.Holder == null, "the creature to come back", 5);
        await Leave("monk_feign_death", "the first player feigns death");
        game.Combat.StopFeigning();
        await Wait(.3);
        game.Combat.WeaponOf = _ => ItemDatabase.All.First(i => i.WeaponDamage > 0);
        game.Combat.DisarmLuck = new Fated();
        for (var clock = Stopwatch.StartNew(); !mob.Effects.Any(e => e.Id == ClassSkills.DisarmEffect) && clock.Elapsed.TotalSeconds < 30;)
        {
            Beside(prey, true);
            game.Character.ClearEffects();
            game.Combat.TryUseAbility("warrior_disarm");
            await Wait(.4);
        }
        game.Combat.DisarmLuck = null;
        await Wait(.5);
        // The server sends its own list of effects, so it is on the creature there too.
        Check(mob.Effects.Any(e => e.Id == ClassSkills.DisarmEffect && e.Caster == game.Combat), "a disarmed creature stays disarmed on the server");
        friend.Tell(Msg.Hit, w => { w.Write(prey.Number); w.Write(1_000_000); w.Write(false); w.Write(false); w.Write(false); });
        await Until(() => !prey.IsAlive, "its death", 5);
        game.Character.DebugUnkillable = false;
        game.Character.SetAllAbilities(false);
        // At the highest level the quests below would teach nothing.
        game.Character.SetLevel(level);
        game.Character.RestoreAll();
    }

    private sealed class Fated : Random { public override double NextDouble() => 0; }

    private sealed class Lucky : Random
    {
        public override double NextDouble() => .1;
        public override int Next(int most) => most - 1;
        public override int Next(int least, int most) => least;
    }

    /// <summary>A visitor whom everybody likes.</summary>
    private static QuestVisitor Friendly(params int[] items) => new()
    {
        Level = 20, Hp = 100, MaxHp = 100, Held = items.GroupBy(i => i).ToDictionary(g => g.Key, g => g.Count()), Standings = FactionTable.Ids.ToDictionary(f => f, _ => 500),
    };

    /// <summary>Talk, trades and things on the ground, which the scripts on the server decide for both players.</summary>
    private static async Task SharedQuests(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Action<string> Tell)
    {
        const int SharkPack = 17953, SharkMeat = 12121, Hatchet = 12108;
        var game = app.World!.Gameplay!;
        var told = new List<string>();
        var given = new List<int>();
        var standings = new Dictionary<int, int>();
        var gone = new HashSet<int>();
        int found = 0;
        bool? done = null;
        friend.Shared += (kind, r) =>
        {
            if (kind == Msg.Told) { r.ReadByte(); told.Add(r.ReadString()); }
            if (kind == Msg.ThingGone) gone.Add(r.ReadInt32());
            if (kind != Msg.Deed) return;
            switch ((Deed)r.ReadByte())
            {
                case Deed.Give: given.Add(r.ReadInt32()); break;
                case Deed.Standing: standings[r.ReadInt32()] = r.ReadInt32(); break;
                case Deed.Found: found = r.ReadInt32(); break;
                case Deed.Done: done = r.ReadBoolean(); break;
            }
        };
        var gallin = game.Content.Npcs.First(n => n.IsAlive && n.Name.Contains("Gallin"));
        var start = app.World.Player!.GlobalPosition;
        app.World.Player!.TeleportTo(new Vector3(gallin.WorldX + 2, gallin.WorldY + .1f, gallin.WorldZ));
        walk(new Vector3(gallin.WorldX - 2, gallin.WorldY, gallin.WorldZ));
        await Wait(.5);
        game.SelectTarget(gallin);
        // Right after the start the scripts may still be on their way.
        await Until(() => game.SpeakToTarget("Hail, Gallin"), "a quest character who listens", 20);
        await Until(() => game.Chat.Texts.Any(t => t.Contains("hunt for meat")) && told.Any(t => t.Contains("hunt for meat")), "the answer to both", 5);
        await Until(() => game.Content.DialogNpc == gallin, "its window", 5);
        Check(true, "the server answers, the speaker gets the window and the friend hears it");
        int Have(int item) => game.Character.Inventory.AllIds().Count(i => DroppedItems.NumberOf(i) == item);
        int packs = Have(SharkPack);
        game.SpeakToTarget("hunt for meat");
        await Until(() => Have(SharkPack) == packs + 1, "the pack", 5);
        Check(given.Count == 0, "only the one who asked gets the thing for the quest");

        // The first player trades.
        game.Character.Inventory.Grant(DroppedItems.FindId(SharkMeat)!);
        var trade = game.ExchangesForTest(gallin).First(e => e.Wants.Contains(SharkMeat));
        long experience = game.Character.Experience;
        int things = game.Character.Inventory.AllIds().Count();
        await Wait(.3);
        Check(game.Hand(gallin, trade), "the meat is handed over");
        await Until(() => game.Character.Experience > experience, "the reward", 5);
        Check(Have(SharkMeat) == 0 && game.Character.Inventory.AllIds().Count() == things, "a trade takes the meat and pays an item and experience");

        // So does the second, first with something wrong.
        void Trade(params int[] items) => friend.Tell(Msg.QuestTrade, w =>
        {
            w.Write(gallin.Number);
            w.Write((byte)items.Length);
            foreach (int item in items) { w.Write(item); w.Write(0); }
            w.Write(0);
            Friendly().Write(w);
        });
        done = null;
        Trade(Hatchet);
        await Until(() => done != null, "the refusal", 5);
        Check(done == false && given.SequenceEqual([Hatchet]), "what a creature does not want comes back");
        (done, experience) = (null, game.Character.Experience);
        given.Clear();
        Trade(SharkMeat);
        await Until(() => done != null, "the second reward", 5);
        Check(done == true && given.Count == 1 && standings.Count >= 4 && game.Character.Experience == experience, $"the second player's trade pays them alone: item {string.Join(", ", given)}, {standings.Count} factions");

        await GiveChecks.Online(app, friend, walk, () => Friendly(), Check, Until, Wait);

        // What lies about is there once.
        Check(game.FarThings.Count == 0, "what a later expansion lays on the ground is not there yet");
        Tell("expansions kunark");
        await Until(() => game.FarThings.Count > 1, "the things of the opened expansion", 40);
        Check(true, $"{game.FarThings.Count} things lie on the ground once it is open");
        var (number, thing) = game.FarThings.First();
        int had = Have(thing.Item);
        app.World.Player.TeleportTo(game.PlaceForTest(thing) + new Vector3(1, .1f, 0));
        // The server lets nobody reach further than they can.
        await Wait(.5);
        Check(game.PickUp(thing), "the first player reaches for one");
        await Until(() => Have(thing.Item) > had && gone.Contains(number), "the thing", 5);
        Check(!game.FarThings.ContainsKey(number), "who picks it up has it, and it is gone for both");
        var (other, second) = game.FarThings.First();
        walk(game.PlaceForTest(second) + new Vector3(40, 0, 0));
        await Wait(.3);
        friend.Tell(Msg.PickThing, w => w.Write(other));
        await Wait(.5);
        Check(found == 0 && game.FarThings.ContainsKey(other), "a changed game does not reach things from afar");
        walk(game.PlaceForTest(second) + new Vector3(1, .1f, 0));
        await Wait(.3);
        friend.Tell(Msg.PickThing, w => w.Write(other));
        await Until(() => found == second.Item && !game.FarThings.ContainsKey(other), "the friend's thing", 5);
        friend.Tell(Msg.PickThing, w => w.Write(other));
        friend.Tell(Msg.QuestHear, w => { w.Write("Is anybody here?"); Friendly().Write(w); });
        friend.Tell(Msg.QuestDoor, w => { w.Write(1); Friendly().Write(w); });
        await Wait(.5);
        Check(second.Taken, "the friend picks one up too");
        Tell("expansions classic");
        await Until(() => game.FarThings.Count == 0, "the things of the closed expansion to go", 40);
        Check(true, "they go when it is closed again");
        // The things may lie where a made-up zone has no floor.
        app.World.Player.TeleportTo(start);
        walk(start + new Vector3(2, 0, 0));
        await Wait(.5);
    }

    /// <summary>The creatures of a Kunark zone, those that fill its gaps too, are up for both players, and the server walks them.</summary>
    private static async Task Roamers(CampCheckApp app, OnlineClient friend, Func<string, Task<string?>> enter, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        const string zone = "lakeofillomen";
        const int firstAdded = 90_000_000;
        var told = new Dictionary<string, bool>();
        friend.Shared += (kind, r) =>
        {
            if (kind != Msg.Creatures) return;
            r.BaseStream.Position = 1; // Another listener has read it already.
            r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) { var c = CreatureState.Read(r); told[c.Id] = c.Alive; }
        };
        await app.TravelAsync(app.World!, zone, null);
        told.Clear();
        Check(app.World!.ZoneCode == zone && await enter(zone) == null, "both come to " + zone);
        var content = app.World.Gameplay!.Content;
        await Until(() => app.World.Gameplay!.HasCreatures && told.Count > 0, "the creatures", 30);
        await Wait(2);
        var all = content.Populated.Where(n => n.IsAlive).ToList();
        var added = all.Where(n => n.Def.SourcePoint >= firstAdded).ToList();
        Check(all.Count > 300 && added.Count > 40, $"{all.Count} creatures are up, {added.Count} of them in the gaps");
        Check(all.All(n => told.GetValueOrDefault(n.Id)), "the second player hears of the same ones");
        var walkers = all.Where(n => n.Route is { Points.Count: > 1 }).ToDictionary(n => n, n => n.WorldPosition);
        await Wait(60);
        int moved = walkers.Count(w => System.Numerics.Vector3.Distance(w.Key.WorldPosition, w.Value) > 1f);
        Check(moved > walkers.Count / 3, $"{moved} of {walkers.Count} with a route have walked on within a minute");
    }

    /// <summary>Half of the roaming hornets of the Burning Woods live in its burned forests, for both players. Needs the real zone.</summary>
    private static async Task Hornets(CampCheckApp app, OnlineClient friend, Func<string, Task<string?>> enter, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        const string zone = "burningdread";
        // Groups with a range of this game's own: tools/move-spawns.cjs.
        const int firstMoved = 1_000_000_000;
        var told = new Dictionary<string, System.Numerics.Vector3>();
        var numbers = new Dictionary<ushort, string>();
        friend.Shared += (kind, r) =>
        {
            if (kind == Msg.Motions)
            {
                r.BaseStream.Position = 1;
                r.ReadUInt32();
                for (int n = r.ReadByte(); n > 0; n--)
                {
                    ushort number = r.ReadUInt16();
                    var at = new System.Numerics.Vector3(r.ReadFinite(), r.ReadFinite(), r.ReadFinite());
                    r.ReadHalf();
                    r.ReadBoolean();
                    if (numbers.TryGetValue(number, out string? id)) told[id] = at;
                }
            }
            if (kind != Msg.Creatures) return;
            r.BaseStream.Position = 1; // Another listener has read it already.
            r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) { var c = CreatureState.Read(r); numbers[c.Number] = c.Id; if (c.Alive) told[c.Id] = new(c.X, c.Y, c.Z); }
        };
        await app.TravelAsync(app.World!, zone, null);
        told.Clear();
        Check(app.World!.ZoneCode == zone && await enter(zone) == null, "both come to " + zone);
        var game = app.World.Gameplay!;
        var content = game.Content;
        await Until(() => game.HasCreatures && told.Count > 0, "the creatures", 30);
        await Wait(3);
        var moved = content.Populated.Where(n => n.IsAlive && n.Name.Contains("hornet") && n.Def.Point!.Group.Id >= firstMoved).ToList();
        bool Inside(SpawnedNpc n, System.Numerics.Vector3 at) => !content.HasLeftRange(n, at.X - content.OriginX, at.Y, at.Z - content.OriginZ);
        Check(moved.Count == 30 && moved.All(n => Inside(n, n.WorldPosition)), $"{moved.Count} hornets are up in the burned forests");
        Check(moved.All(n => told.TryGetValue(n.Id, out var at) && Inside(n, at)), "the second player hears of the same ones there");
        // They only walk where a player is near.
        var center = moved.MinBy(n => moved.Sum(o => System.Numerics.Vector3.Distance(n.WorldPosition, o.WorldPosition)))!.WorldPosition;
        app.World.Player!.TeleportTo(new Vector3(center.X, center.Y + 1f, center.Z));
        await Wait(3);
        var near = moved.Where(n => System.Numerics.Vector3.Distance(n.WorldPosition, center) < 140f).ToDictionary(n => n, n => told[n.Id]);
        await Wait(50);
        int walked = near.Count(n => System.Numerics.Vector3.Distance(told[n.Key.Id], n.Value) > 2f);
        Check(near.Count > 0 && walked > near.Count / 2, $"{walked} of the {near.Count} near the first player have walked on for the second one too");
        Check(moved.Where(n => n.IsAlive).All(n => Inside(n, n.WorldPosition)), "all are still in the burned forests");
    }

    /// <summary>Where creatures used to walk or swim under the land, none of those that the server tells either player of does. Needs the real zones.</summary>
    private static async Task AboveGround(CampCheckApp app, OnlineClient friend, Func<string, Task<string?>> enter, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        var told = new Dictionary<string, System.Numerics.Vector3>();
        friend.Shared += (kind, r) =>
        {
            if (kind != Msg.Creatures) return;
            r.BaseStream.Position = 1; // Another listener has read it already.
            r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) { var c = CreatureState.Read(r); if (c.Alive) told[c.Id] = new(c.X, c.Y, c.Z); }
        };
        foreach (string zone in new[] { "twilight", "swampofnohope" })
        {
            await app.TravelAsync(app.World!, zone, null);
            told.Clear();
            Check(app.World!.ZoneCode == zone && await enter(zone) == null, "both come to " + zone);
            var content = app.World.Gameplay!.Content;
            await Until(() => app.World.Gameplay!.HasCreatures && told.Count > 0, "the creatures", 30);
            await Wait(20);
            var ids = content.Populated.ToDictionary(n => n.Id);
            bool Under(SpawnedNpc n, System.Numerics.Vector3 at) => n.Def.Point!.Event == null && content.HasLeftRange(n, at.X - content.OriginX, at.Y, at.Z - content.OriginZ);
            var low = ids.Values.Where(n => n.IsAlive && Under(n, n.WorldPosition)).ToList();
            Check(ids.Values.Count(n => n.IsAlive) > 100 && low.Count == 0, $"{ids.Values.Count(n => n.IsAlive)} creatures are up in {zone}, {low.Count} of them under the land {string.Join(", ", low.Take(5).Select(n => n.Name))}");
            int below = told.Count(t => ids.TryGetValue(t.Key, out var n) && Under(n, t.Value));
            Check(told.Count > 100 && below == 0, $"the second player hears of {told.Count}, {below} of them under the land");
        }
    }

    /// <summary>In two forests with solid treetops, nobody that the server tells either player of stands on one.</summary>
    private static async Task OnTheGround(CampCheckApp app, OnlineClient friend, Func<string, Task<string?>> enter, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        var told = new Dictionary<string, System.Numerics.Vector3>();
        friend.Shared += (kind, r) =>
        {
            if (kind != Msg.Creatures) return;
            r.BaseStream.Position = 1; // Another listener has read it already.
            r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) { var c = CreatureState.Read(r); if (c.Alive) told[c.Id] = new(c.X, c.Y, c.Z); }
        };
        foreach (string zone in new[] { "feerrott", "tox" })
        {
            await app.TravelAsync(app.World!, zone, null);
            told.Clear();
            Check(app.World!.ZoneCode == zone && await enter(zone) == null, "both come to " + zone);
            var content = app.World.Gameplay!.Content;
            await Until(() => app.World.Gameplay!.HasCreatures && told.Count > 0, "the creatures", 30);
            await Wait(20);
            var all = content.Populated.Where(n => n.IsAlive).ToList();
            var high = all.Where(content.IsOnTop).ToList();
            Check(all.Count > 100 && high.Count == 0, $"{all.Count} creatures are up in {zone}, {high.Count} of them on a treetop {string.Join(", ", high.Take(5).Select(n => n.Name))}");
            var ids = content.Populated.ToDictionary(n => n.Id);
            int above = told.Count(t => ids.TryGetValue(t.Key, out var n) && content.IsOnTop(n, t.Value.X, t.Value.Y, t.Value.Z));
            Check(told.Count > 100 && above == 0, $"the second player hears of {told.Count}, {above} of them on a treetop");
        }
    }

    /// <summary>
    /// Creatures that the server walks stand on the rounded ground that this game draws, for both players. And whoever logged out
    /// before the ground was rounded does not come back below it. docs/reference/ground-rounding.md.
    /// </summary>
    private static async Task OnRoundedGround(CampCheckApp app, OnlineClient friend, Func<string, Task<string?>> enter, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        var told = new Dictionary<string, System.Numerics.Vector3>();
        friend.Shared += (kind, r) =>
        {
            if (kind != Msg.Creatures) return;
            r.BaseStream.Position = 1; // Another listener has read it already.
            r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) { var c = CreatureState.Read(r); if (c.Alive) told[c.Id] = new(c.X, c.Y, c.Z); }
        };
        foreach (string zone in new[] { "desertofro", "butcher" })
        {
            await app.TravelAsync(app.World!, zone, null);
            told.Clear();
            var world = app.World!;
            Check(world.ZoneCode == zone && world.Meta.GroundVersion == CampCheck.Shared.OutdoorZones.GroundVersion && await enter(zone) == null, $"both come to {zone}, with ground version {world.Meta.GroundVersion}");
            // Creatures nearby must not kill the test's player meanwhile.
            world.Gameplay!.Character.AddEffect(new ActiveEffect { Id = "test-unhurt", Name = "Unhurt", Source = "test", IsInvulnerable = true, DurationSeconds = 120, RemainingSeconds = 120 });
            var content = world.Gameplay!.Content;
            await Until(() => world.Gameplay!.HasCreatures && told.Count > 0, "the creatures", 30);
            await Wait(20);
            float Off(float x, float y, float z) => world.ClosestFloor(x, z, y, 6f, float.NaN) is var floor && float.IsNaN(floor) ? 0f : MathF.Abs(floor - y);
            var walkers = content.Populated.Where(n => n.IsAlive && !n.Def.IsAquatic && !world.Gameplay.IsWet(new(n.WorldX, n.WorldY, n.WorldZ))).ToDictionary(n => n.Id);
            int off = walkers.Values.Count(n => Off(n.WorldX, n.WorldY, n.WorldZ) > .3f), far = told.Count(t => walkers.ContainsKey(t.Key) && Off(t.Value.X, t.Value.Y, t.Value.Z) > .3f);
            Check(walkers.Count > 50 && off <= walkers.Count / 50, $"{walkers.Count} creatures walk in {zone}, {off} of them more than 30 cm off the ground of this game");
            Check(told.Count > 50 && far <= told.Count / 50, $"the second player hears of {told.Count}, {far} of them off the ground");

            // Somebody who logged out on the old ground.
            var player = world.Player!;
            Vector3 stood = player.GlobalPosition, open = walkers.Values.Select(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ)).First(p => Off(p.X, p.Y, p.Z) < .05f && MathF.Abs(world.HighestFloor(p.X, p.Z, p.Y, 1f, 30f) - p.Y) < .1f);
            foreach (float below in new[] { .5f, 1.5f, 2.4f })
            {
                new CharacterSave { Zone = zone, Location = [open.X, open.Y - below, open.Z, 0f] }.Place(world);
                await Wait(1.5);
                float up = player.GlobalPosition.Y - world.ClosestFloor(player.GlobalPosition.X, player.GlobalPosition.Z, player.GlobalPosition.Y, 5f, float.NaN);
                Check(up is > -.05f and < .4f && MathF.Abs(player.GlobalPosition.Y - open.Y) < 1f, $"saved {below:0.0} m under the ground, the player stands {up:0.00} m over it");
            }
            player.TeleportTo(stood);
        }
    }

    /// <summary>A script brings a creature, and both players see it.</summary>
    private static async Task SharedCallings(CampCheckApp app, OnlineClient friend, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var game = app.World!.Gameplay!;
        await Until(() => game.HasCreatures, "the creatures of the next zone", 30);
        var called = new Dictionary<string, ushort>();
        var removed = new HashSet<ushort>();
        friend.Shared += (kind, r) =>
        {
            if (kind == Msg.Removed) removed.Add(r.ReadUInt16());
            if (kind != Msg.Creatures) return;
            r.BaseStream.Position = 1; // Another listener has read it already.
            r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) if (CreatureState.Read(r) is var c && c.Id.StartsWith(ContentRuntime.QuestPrefix)) called[c.Id] = c.Number;
        };
        if (game.Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Number != 0 && n.Name.Replace('_', ' ').Contains("Peg Leg")) is not { } peg) { GD.Print("ONLINE      Peg Leg is not here"); return; }
        friend.Tell(Msg.Hit, w => { w.Write(peg.Number); w.Write(1_000_000); w.Write(false); w.Write(false); w.Write(false); });
        await Until(() => called.Count > 0 && game.Content.FindNpc(called.Keys.First()) is { IsAlive: true }, "whom the script calls", 8);
        var spirit = game.Content.FindNpc(called.Keys.First())!;
        Check(spirit.IsRemote && spirit.Number == called[spirit.Id], $"{spirit.Name} rises for both when {peg.Name} dies");
        friend.Tell(Msg.Hit, w => { w.Write(spirit.Number); w.Write(1_000_000); w.Write(false); w.Write(false); w.Write(false); });
        await Until(() => game.Content.FindNpc(spirit.Id) == null && removed.Contains(called[spirit.Id]), "its end", 15);
        Check(true, "and is gone for both after its death");
    }

    /// <summary>A group of two real people: how it begins, who hears it, what a kill gives, and spells on each other.</summary>
    private static async Task Together(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        ushort me = app.Online!.Id;
        string offer = "";
        int members = 0;
        bool raid = false;
        (int Hp, int MaxHp) health = default;
        var aid = new List<(AidKind Kind, string Ability)>();
        (bool Credited, bool Loot)? end = null;
        // Guards kill creatures all the time, so only this one's end counts.
        ushort hunted = 0;
        var talk = new List<string>();
        friend.Heard += (kind, from, text, _) => talk.Add($"{kind} {from}: {text}");
        friend.Partied += (kind, r) =>
        {
            if (kind == Msg.PartyOffer) offer = r.ReadString();
            if (kind == Msg.Party) { raid = r.ReadBoolean(); members = r.ReadByte(); }
            if (kind == Msg.PartyVitals && r.ReadUInt16() == me) health = (r.ReadInt32(), r.ReadInt32());
            if (kind == Msg.Aid) { r.ReadUInt16(); r.ReadUInt16(); aid.Add(((AidKind)r.ReadByte(), r.ReadString())); }
        };
        friend.Shared += (kind, r) => { if (kind == Msg.Died) { r.BaseStream.Position = 1; if (r.ReadUInt16() != hunted) return; r.ReadByte(); end = (r.ReadBoolean(), r.ReadBoolean()); } };
        var known = Vector3.Zero;
        friend.Moved += (_, m) => known = new Vector3(m.X, m.Y, m.Z);
        void Ask(PartyAct act, string name = "", string second = "", int number = 0)
            => friend.Tell(Msg.PartyAsk, w => { w.Write((byte)act); w.Write(name); w.Write(second); w.Write(number); });

        var at = app.World.Player!.GlobalPosition;
        walk(at + new Vector3(3, 0, 0));
        await Wait(.6);
        // The stand-in zones have places without a floor. This lasts until the trades are done.
        app.World.Player.SetDebugMovement(true, true);
        game.SelectTarget(null);
        game.ChatInput("/invite Nobody");
        await Until(() => game.Chat.Texts.Any(t => t.Contains("Nobody is not online")), "word that nobody is there", 5);
        game.ChatInput("/invite second");
        await Until(() => offer == "Firsty", "the invitation", 5);
        Check(game.Parties.Own == null, "an invitation waits for its answer");
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await Until(() => game.Parties.Own?.Members.Count == 2 && members == 2, "the group", 5);
        var other = game.Parties.Own!.Members[1];
        Check(game.Parties.Own.Leader == game.Character && other.Name == "Second", "two people are a group, led by whoever invited");
        await Until(() => health.MaxHp == game.Character.MaxHp, "the first player's health", 5);
        friend.Tell(Msg.PartyVitals, w => { w.Write(40); w.Write(200); w.Write(30); w.Write(60); w.Write(77); w.Write(99); w.Write((sbyte)1); SharedZone.WriteEffect(w, new ActiveEffect { Id = "cleric_courage", Name = "Courage", DurationSeconds = 100, RemainingSeconds = 90 }); });
        await Until(() => other is { Hp: 40, MaxHp: 200, Mana: 30, Endurance: 77, MaxEndurance: 99, ActiveEffects: [{ Name: "Courage" }] }, "the friend's health", 5);
        Check(true, "each sees the other's real health, stamina and buffs");
        await Picture("3e-group", .5);
        game.ChatInput("/g On me");
        friend.Say(ChatKind.Group, "", "Coming");
        await Until(() => talk.Contains("Group Firsty: On me") && game.Chat.Texts.Any(t => t.Contains("Second tells the group") && t.Contains("Coming")), "group talk", 5);
        Check(true, "they hear each other's group talk");

        // The friend speaks Elvish, the player knows none.
        byte elvish = Languages.Elvish;
        game.Character.SetLanguage(elvish, 0);
        for (int i = 0; i < 4; i++) friend.Say(ChatKind.Group, "", "Follow the river northwards", new Tongue(elvish, 100));
        await Until(() => game.Chat.Texts.Any(t => t.Contains("Second tells the group, in an unknown tongue") || t.Contains("Second tells the group, in Elvish")), "a foreign tongue", 5);
        Check(!game.Chat.Texts.Any(t => t.Contains("Follow the river northwards")), "Elvish is noise to those who never heard it");
        for (int tries = 0; tries < 90 && game.Character.Speaks(elvish) == 0; tries++) { friend.Say(ChatKind.Group, "", "Follow the river", new Tongue(elvish, 100)); await Wait(.55); }
        Check(game.Character.Speaks(elvish) > 0, $"but listening to a friend teaches it ({game.Character.Speaks(elvish)})");
        game.Character.SetLanguage(elvish, 100);
        friend.Say(ChatKind.Group, "", "Follow the river northwards", new Tongue(elvish, 100));
        await Until(() => game.Chat.Texts.Any(t => t.Contains("in Elvish") && t.Contains("Follow the river northwards")), "the words at last", 5);
        Check(true, "and in the end it is clear");
        Tongue spoken = default;
        friend.Heard += (_, _, _, tongue) => spoken = tongue;
        game.ChatInput("/language elvish");
        game.ChatInput("/g This way");
        await Until(() => spoken == new Tongue(elvish, 100), "Elvish from the player", 5);
        game.ChatInput("/ooc Everybody understands this");
        await Until(() => spoken == new Tongue(Languages.Common, 100), "talk out of character", 5);
        game.ChatInput("/language common");
        Check(true, "/language changes what the player talks in, but not out of character");

        // The friend kills alone, with the player near: both learn, the friend gets the loot.
        // Which creatures are there is chance, and the checks before may have killed some. The player must still learn from this one.
        SpawnedNpc prey = null!;
        await Until(() => (prey = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && game.MobOf(n) is { AttacksOnSight: false, Aggroed: false }).MaxBy(n => n.Def.Level)!) != null, "something to hunt", 90);
        game.Character.SetLevel(Math.Clamp(prey.Def.Level, 1, 8));
        app.World.Player.TeleportTo(new Vector3(prey.WorldX + 20, prey.WorldY + .1f, prey.WorldZ));
        walk(new Vector3(prey.WorldX - 2, prey.WorldY, prey.WorldZ));
        await Until(() => known.DistanceTo(new Vector3(prey.WorldX, prey.WorldY, prey.WorldZ)) < 40f, "the server to know that the player is near", 10);
        long experience = game.Character.Experience;
        hunted = prey.Number;
        var hated = FactionTable.Hits(prey.Def.FactionGroup);
        int heard = game.Chat.Texts.Count();
        friend.Tell(Msg.Hit, w => { w.Write(prey.Number); w.Write(1_000_000); w.Write(false); w.Write(false); w.Write(false); });
        await Until(() => !prey.IsAlive && end != null, "the kill", 5);
        await Wait(.3);
        Check(game.Character.Experience > experience && prey.LootIsOthers && end is { Credited: true, Loot: true }, $"a friend's kill nearby teaches both ({game.Character.Experience - experience}, {prey.Name} of level {prey.Def.Level}), and the loot is the friend's");
        Check(hated.Keys.All(f => game.Chat.Texts.Skip(heard).Any(t => t.StartsWith($"Your faction standing with {FactionTable.Name(f)} "))), $"and moves the player's standings as well, with a line for each ({hated.Count})");
        game.Character.SetLevel(8);

        // A guard at peace has the server's numbers in every game, and turns on whoever hits it. One press is enough.
        var guard = game.Content.Npcs.FirstOrDefault(n => n.IsRemote && n.IsAlive && n.Def.IsPeacefulGuard && n.Def.Choices == null && GuardBook.Find(n.Def.NpcTypeId) != null)
            ?? game.Content.Npcs.FirstOrDefault(n => n.IsRemote && n.IsAlive && n.Def.IsPeacefulGuard);
        if (guard != null)
        {
            var law = game.MobOf(guard)!;
            Check(guard.Def.IsAttackable && law.Level == guard.Def.Level && law.MaxHp == guard.Def.MaxHp, $"{guard.Name} is level {law.Level} with {law.MaxHp} health in combat and {guard.Def.Level} with {guard.Def.MaxHp} beside it");
            game.Character.SetLevel(45);
            SkillDatabase.SetAllSkillsToCap(game.Character);
            game.SelectTarget(guard);
            for (int i = 0; i < 80 && !(law.Aggroed && law.Holder == null && law.Hp < law.MaxHp); i++)
            {
                app.World.Player.TeleportTo(new Vector3(guard.WorldX + 2, guard.WorldY + .1f, guard.WorldZ));
                app.World.Player.SetFacingYaw(-MathF.PI / 2);
                if (!game.Combat.IsAutoAttacking) game.ToggleAutoAttack();
                game.Character.RestoreAll();
                await Wait(.25);
            }
            Check(law.Aggroed && law.Holder == null && law.Hp < law.MaxHp && !guard.Def.IsPeacefulGuard, $"{guard.Name} fights the player who attacked it, {law.Hp}/{law.MaxHp}");
            game.Combat.StopAutoAttack();
            walk(new Vector3(guard.WorldX - 2, guard.WorldY, guard.WorldZ));
            await Wait(.6);
            long learned = game.Character.Experience;
            friend.Tell(Msg.Hit, w => { w.Write(guard.Number); w.Write(1_000_000); w.Write(false); w.Write(false); w.Write(false); });
            await Until(() => !guard.IsAlive, "the guard's end", 5);
            await Wait(.3);
            Check(game.Character.Experience > learned || Experience.Con(game.Character.Level, guard.Def.Level) == ConColor.Gray, $"{guard.Name} gives experience like any other creature ({game.Character.Experience - learned})");
            // Another guard may stand close enough to avenge this one while the spells are tried.
            game.Character.DebugUnkillable = true;
            game.SelectTarget(null);
            game.Character.SetLevel(8);
            game.Character.RestoreAll();
        }

        // Spells from the friend.
        var heal = AbilityDatabase.Get("cleric_minor_healing")!;
        game.Character.SetHp(5);
        friend.Tell(Msg.Aid, w => { w.Write(me); w.Write((byte)AidKind.Heal); w.Write(heal.Id); w.Write(12); w.Write(false); });
        await Until(() => game.Character.Hp >= 17, "the heal", 5);
        Check(game.Chat.Texts.Any(t => t.Contains($"'s {heal.Name} - 12 healing to {game.Character.Name}")), "a friend's heal arrives and says from whom");
        var ward = AbilityDatabase.All.First(a => a.Spell is { IsBeneficial: true, Destination: null } s && a.TargetType == AbilityTarget.SingleAlly && s.Effects.Any(e => e.Kind == 1) && a.Level <= 20);
        int armor = game.Character.ActiveEffects.Count;
        friend.Tell(Msg.Aid, w => { w.Write(me); w.Write((byte)AidKind.Spell); w.Write(ward.Id); w.Write(1f); w.Write(false); w.Write(0); w.Write(0); w.Write(0); w.Write(false); });
        await Until(() => game.Character.ActiveEffects.Any(e => e.Id == ward.Id), "the ward", 5);
        Check(game.Character.ActiveEffects.Count == armor + 1, $"so does a buff: {ward.Name}");
        game.Character.RemoveEffect(ward.Id);

        // And to the friend, by pointing at them.
        walk(app.World.Player.GlobalPosition + new Vector3(3, 0, 0));
        await Wait(.6);
        game.SelectTarget(game.OtherPlayers.Single());
        Check(game.Combat.AllyTarget != null, "a player can be the target of helpful spells");
        var strong = AbilityDatabase.Get("cleric_aegolism")!;
        int low = game.OtherPlayers.Single().Def.Level;
        Check(game.Combat.AllyTarget!.Player.Level == low && CombatEngine.Overpowers(strong, low) == low < 45, $"their level {low} decides whether strong buffs take hold");
        game.Combat.HealFriend(game.Combat.AllyTarget!, heal, 10);
        await Until(() => aid.Contains((AidKind.Heal, heal.Id)), "the heal for the friend", 5);
        Check(true, "a heal on them goes to their game");

        // A spell that takes the whole group elsewhere, first the friend's, then the player's.
        var way = AbilityDatabase.All.First(a => a.HasFlag("travel") && a.TargetType == AbilityTarget.Group && a.Destination is { Zone: "commonlands" or "northkarana" or "nro" });
        var ports = new List<string>();
        game.PortOpened += port => ports.Add($"open {port.Zone} {port.Seconds:0}");
        game.PortClosed += () => ports.Add("closed");
        game.PortTaken += port => ports.Add($"gone {port.Zone}");
        void Way(AidKind kind) => friend.Tell(Msg.Aid, w => { w.Write(me); w.Write((byte)kind); w.Write(way.Id); w.Write(9f); });
        string to = CampCheck.Shared.EqAssetsIndex.CleanKey(way.Destination!.Zone);
        Way(AidKind.PortOpened);
        await Until(() => ports.Contains($"open {to} 9"), "the friend's wormhole", 5);
        Way(AidKind.PortClosed);
        await Until(() => ports.LastOrDefault() == "closed", "its end", 5);
        Way(AidKind.PortTaken);
        await Until(() => ports.LastOrDefault() == $"gone {to}", "the way through", 5);
        Check(ports.Count == 3, "a friend's group teleport opens, closes and takes the player along: " + string.Join(", ", ports));
        ports.Clear();
        game.Character.SetLevel(50);
        game.Character.SetAllAbilities(true);
        game.Character.RestoreAll();
        game.Combat.RestoreCompanionAndCooldowns(null, []);
        // The guard may have bashed the player just before its end.
        WakeUp(game);
        Check(game.TryCastForTest(way.Id), $"the player casts {way.Name}");
        await Until(() => aid.Contains((AidKind.PortOpened, way.Id)), "word of it for the friend", 5);
        game.Combat.CancelCast();
        await Until(() => aid.Contains((AidKind.PortClosed, way.Id)), "word that it was broken off", 5);
        Check(!aid.Contains((AidKind.PortTaken, way.Id)), "the friend sees it open and close, and stays");
        game.Character.DebugUnkillable = false;
        game.Character.SetAllAbilities(false);
        game.Character.SetLevel(8);
        game.SelectTarget(null);

        // A raid of the two and its loot rule.
        game.ChatInput("/raidcreate");
        await Until(() => game.Parties.InRaid(other) && raid, "the raid", 5);
        Ask(PartyAct.Disband);
        await Wait(.4);
        Check(game.Parties.RaidLeader == game.Character, "only its leader can end a raid");
        game.ChatInput("/raidloot leader");
        await Until(() => game.Parties.Mode == RaidLoot.Leader, "the loot rule", 5);
        end = null;
        var second = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && game.MobOf(n) is { AttacksOnSight: false, Aggroed: false }).MinBy(n => n.Def.Level)!;
        hunted = second.Number;
        friend.Tell(Msg.Hit, w => { w.Write(second.Number); w.Write(1_000_000); w.Write(false); w.Write(false); w.Write(false); });
        await Until(() => !second.IsAlive && end != null, "the raid's kill", 5);
        Check(end is { Loot: false } && !second.LootIsOthers, "the raid leader gets the loot, whoever killed it");
        game.ChatInput("/raiddisband");
        await Until(() => game.Parties.RaidLeader == null && !raid, "the end of the raid", 5);
        Check(game.Parties.Own?.Members.Count == 2, "the group outlives its raid");
        // Out and in again, this time asked by the friend.
        Ask(PartyAct.Leave);
        await Until(() => game.Parties.Own == null, "the end of the group", 5);
        Ask(PartyAct.Invite, "Firsty");
        await Until(() => game.Invitation.Visible, "the friend's invitation", 5);
        Check(game.Invitation.TitleForTest.StartsWith("Second"), "the other can invite as well");
        await Picture("3f-invited", .3);
        game.Invitation.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => game.Parties.Own?.Leader?.Name == "Second", "the friend's group", 5);
        Check(!game.Invitation.Visible, "and the button joins");
        game.Character.RestoreAll();
        game.Loot.Restore([], game.Loot.Rules);
    }

    /// <summary>Goods and money change hands only when both accept the same offers, and are never lost.</summary>
    /// <summary>A direction from there with ground and nothing in the way, over the first of the distances that has one.</summary>
    private static (Vector3 Way, float Room)? Room(CampCheckApp app, Vector3 from, params float[] distances)
    {
        var space = app.World!.WorldRoot.GetWorld3D().DirectSpaceState;
        foreach (float distance in distances)
            for (int i = 0; i < 16; i++)
            {
                var way = Vector3.Right.Rotated(Vector3.Up, i * MathF.Tau / 16);
                bool ground = Enumerable.Range(1, 4).All(n => from + way * distance * n / 4 is var at && float.IsFinite(app.World.ClosestFloor(at.X, at.Z, from.Y, 1.2f, float.NaN)));
                if (!ground) continue;
                using var ray = PhysicsRayQueryParameters3D.Create(from + Vector3.Up * 1.4f, from + Vector3.Up * 1.4f + way * (distance + 1), 1);
                if (space.IntersectRay(ray).Count == 0) return (way, distance);
            }
        return null;
    }

    /// <summary>The friend in clothes of many kinds, each seen from the front.</summary>
    private static async Task Looks(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        var here = app.World.Player!.GlobalPosition;
        var way = Room(app, here, 9, 6)?.Way ?? Vector3.Right;
        var at = here + way * 2.5f;
        var bodies = new List<(string Kind, string Worn)>();
        var camera = new Camera3D { Fov = 40 };
        app.World.WorldRoot.AddChild(camera);
        try
        {
            foreach (var (race, cls, gender, tier, illusion) in new[]
            {
                (RaceId.Human, ClassId.Warrior, GenderId.Male, GearTier.Starter, 0), (RaceId.Human, ClassId.Paladin, GenderId.Male, GearTier.Medium, 0),
                (RaceId.Human, ClassId.Monk, GenderId.Male, GearTier.BestInSlot, 0), (RaceId.WoodElf, ClassId.Ranger, GenderId.Female, GearTier.Medium, 0),
                (RaceId.HighElf, ClassId.Wizard, GenderId.Male, GearTier.BestInSlot, 0), (RaceId.Erudite, ClassId.Enchanter, GenderId.Female, GearTier.Medium, 0),
                (RaceId.Dwarf, ClassId.Cleric, GenderId.Male, GearTier.BestInSlot, 0), (RaceId.Ogre, ClassId.Warrior, GenderId.Male, GearTier.BestInSlot, 0),
                (RaceId.Iksar, ClassId.ShadowKnight, GenderId.Male, GearTier.Medium, 0),
                (RaceId.VahShir, ClassId.Warrior, GenderId.Male, GearTier.Medium, 0), (RaceId.VahShir, ClassId.Beastlord, GenderId.Female, GearTier.Starter, 0), (RaceId.Human, ClassId.Enchanter, GenderId.Female, GearTier.Medium, 42), (RaceId.Human, ClassId.Enchanter, GenderId.Female, GearTier.Medium, 14),
                (RaceId.Human, ClassId.Enchanter, GenderId.Female, GearTier.Medium, 27), (RaceId.Human, ClassId.Enchanter, GenderId.Female, GearTier.Medium, 43),
                (RaceId.Human, ClassId.Enchanter, GenderId.Female, GearTier.Medium, 46), (RaceId.Human, ClassId.Enchanter, GenderId.Female, GearTier.Medium, 82),
                (RaceId.Human, ClassId.Enchanter, GenderId.Female, GearTier.Medium, 85),
            })
            {
                var dressed = GameplaySession.StandIn(new PlayerLook("Second", (byte)race, (byte)cls, (byte)gender, 0, 50));
                SummonGear.Dress(dressed, tier);
                if (cls is ClassId.Wizard or ClassId.Enchanter && ItemDatabase.All.FirstOrDefault(i => i.Name.Contains("Robe") && dressed.CannotEquip(i, EquipSlot.Chest) == null) is { } robe) dressed.Equip(robe.Id, EquipSlot.Chest);
                string gear = CampCheck.Player.WornGear.Of(dressed).Items;
                friend.Look(new PlayerLook("Second", (byte)race, (byte)cls, (byte)gender, 0, 50, gear, illusion));
                walk(at);
                string kind = $"{race} {cls} {gender} {tier}{(illusion > 0 ? " as " + illusion : "")}";
                await Until(() => game.OtherPlayers.FirstOrDefault() is { } o && o.Gear?.Items == gear && o.Def.Level == 50, kind, 10);
                await Wait(.8);
                var other = game.OtherPlayers.Single();
                var stands = new Vector3(other.WorldX, other.WorldY, other.WorldZ);
                float height = EqModelSizes.Height(other.Def.ModelCode, other.Def.HeightFeet);
                var front = new Vector3(MathF.Sin(other.Yaw), 0, MathF.Cos(other.Yaw));
                // Animals are longer than they are tall.
                camera.GlobalPosition = stands + front.Rotated(Vector3.Up, .6f) * (height * (illusion > 0 ? 3f : 1.9f)) + Vector3.Up * height * .7f;
                camera.LookAt(stands + Vector3.Up * height * .5f);
                camera.Current = true;
                string worn = game.Actors.WornMeshes(other.Id);
                GD.Print($"ONLINE      {kind}: {worn}; {string.Join(", ", dressed.EquippedItemIds.Select(e => $"{e.Key} {e.Value}"))}; hands {string.Join(", ", game.Actors.InHands(other.Id))}");
                if (illusion == 0) bodies.Add((kind, worn));
                else Check(worn.StartsWith("0 surfaces") && !game.Actors.InHands(other.Id).Any(), $"{kind} shows nothing of the gear");
                await Picture("look-" + kind.Replace(' ', '-').ToLowerInvariant(), .3);
            }
        }
        finally
        {
            // The bodies of the stand-in files have nothing to dress. The tail of an iksar has no armor.
            if (bodies.Any(b => !b.Worn.StartsWith("0 surfaces")))
                foreach (var (kind, worn) in bodies) Check(!worn.StartsWith("0 surfaces") && (worn.Contains(" 0 missing") || kind.StartsWith("Iksar") && worn.Contains(" 1 missing")), $"{kind} wears it on the body ({worn})");
            camera.QueueFree();
            app.World.CameraRig.Camera.Current = true;
        }
    }

    /// <summary>What focus items do for others: the stronger pet that they see, and longer spells in both directions.</summary>
    private static async Task Focus(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        var game = app.World!.Gameplay!;
        PetLook? seen = null;
        friend.PetSeen += (_, _, look) => seen = look;
        var aid = new List<(AidKind Kind, string Ability, int Longer)>();
        friend.Partied += (kind, r) =>
        {
            if (kind != Msg.Aid) return;
            r.BaseStream.Position = 5;
            var (what, spell) = ((AidKind)r.ReadByte(), r.ReadString());
            if (what is not (AidKind.Spell or AidKind.PetSpell)) return;
            r.ReadSingle(); r.ReadBoolean(); r.ReadInt32();
            aid.Add((what, spell, r.ReadInt32()));
        };
        var me = game.Character;
        var here = app.World.Player!.GlobalPosition;
        var beside = here + (Room(app, here, 10)?.Way ?? Vector3.Right) * 3;
        for (int i = 0; i < 10; i++) { walk(beside); await Wait(.1); }
        me.SetLevel(50);
        me.SetAllAbilities(true);
        me.RestoreAll();
        var call = AbilityDatabase.All.First(a => a.Spell?.Name == "Greater Conjuration: Earth");
        async Task<PetLook> Summon()
        {
            game.Combat.DismissPet();
            await Until(() => seen is null or { Name: "" }, "no pet at the friend's", 5);
            for (int i = 0; i < 5 && game.Combat.Pet == null; i++) { game.Combat.TryUseAbility(call.Id); await Wait(game.Combat.CastTotal + 1); }
            await Until(() => seen is { Name: not "" }, "the player's pet at the friend's", 5);
            return seen!;
        }
        me.Unequip(EquipSlot.MainHand);
        me.Unequip(EquipSlot.OffHand);
        var plain = await Summon();
        int health = game.Combat.Pet!.MaxHp;
        var staff = ItemDatabase.Get(DroppedItems.FindId(11567)!)!;
        Check(me.Equip(staff.Id), $"a magician wields {staff.Name}: {me.CannotEquip(staff, EquipSlot.MainHand)}");
        var strong = await Summon();
        Check(strong.Level == plain.Level + 1 && strong.Health == 100 && game.Combat.Pet!.MaxHp == health + health * 6 / 100, $"the friend sees a pet of level {strong.Level} instead of {plain.Level}, with {game.Combat.Pet!.MaxHp} health instead of {health}");
        me.Unequip(EquipSlot.MainHand);
        await Wait(1);
        Check(seen!.Level == strong.Level && game.Combat.Pet!.Level == strong.Level, "it stays that strong without the staff");

        // The player's longer spells reach the friend and the friend's pet with what the item adds.
        var blessing = AbilityDatabase.Get("cleric_courage")!;
        var longer = ItemDatabase.All.First(i => i.FocusSpell != 0 && i.Slots.Any() && me.CannotEquip(i, i.Slot) == null && ItemSpells.Get(i.FocusSpell) is { } f && f.Effects[0].Kind == 128 && CombatEngine.Allows(f, blessing, 50, 128));
        int percent = ItemSpells.Get(longer.FocusSpell)!.Effects[0].Base;
        Check(me.Equip(longer.Id), $"wears {longer.Name}, {percent}% longer");
        friend.Tell(Msg.Pet, w => { w.Write((byte)0); new PetLook("Skeleton", "ske", 0, 12, 70, 5, false, 0).Write(w); });
        await Until(() => game.OtherPets.Any(), "the friend's pet", 5);
        foreach (var (kind, who) in new[] { (AidKind.Spell, game.OtherPlayers.Single()), (AidKind.PetSpell, game.OtherPets.Single()) })
        {
            game.SelectTarget(who);
            for (int i = 0; i < 5 && !aid.Any(a => a.Kind == kind); i++) { game.Combat.TryUseAbility(blessing.Id); await Wait(blessing.CastTimeSeconds + 2); }
            Check(aid.Any(a => a == (kind, blessing.Id, percent)), $"{blessing.Name} on {who.Name} goes out with {percent}% more: {string.Join(", ", aid)} | {string.Join(" | ", game.Chat.Texts.TakeLast(2))}");
        }
        game.SelectTarget(null);
        foreach (EquipSlot slot in longer.Slots) me.Unequip(slot);

        // And the friend's arrive that way.
        float usual = blessing.Spell!.Duration(50);
        void Aid(AidKind kind, AbilityDef spell, int healing, int more) => friend.Tell(Msg.Aid, w => { w.Write(app.Online!.Id); w.Write((byte)kind); w.Write(spell.Id); w.Write(1f); w.Write(false); w.Write(healing); w.Write(more); w.Write(0); w.Write(false); });
        me.ClearEffects();
        var pet = game.Combat.Pet!;
        Aid(AidKind.PetSpell, blessing, 0, 50);
        Aid(AidKind.Spell, blessing, 0, 50);
        await Until(() => pet.Effects.Any(e => e.Name == blessing.Name) && me.ActiveEffects.Any(e => e.Name == blessing.Name), "the friend's spells", 5);
        float own = me.ActiveEffects.First(e => e.Name == blessing.Name).DurationSeconds, its = pet.Effects.Find(e => e.Name == blessing.Name)!.DurationSeconds;
        Check(own > 0 && Math.Abs(own - its) < 1f && Math.Abs(own / 1.5f % 6f) < .1f, $"a friend's focus makes the spell last {own:0} s on the player and {its:0} s on their pet, up to {usual * 1.5f:0}");
        var heal = AbilityDatabase.All.First(a => a.IsSpell && a.Spell?.Name == "Healing" && a.Id.StartsWith("cleric"));
        var healed = new List<int>();
        foreach (int more in new[] { 0, 30 }) { pet.Hp = 500; Aid(AidKind.PetSpell, heal, more, 0); await Until(() => pet.Hp > 540, "the friend's healing", 5); healed.Add(pet.Hp - 500); }
        Check(healed[1] >= healed[0] * 1.2f, $"and heals the pet by {healed[1]} instead of {healed[0]}");
        me.SetAllAbilities(false);
        game.Combat.DismissPet();
    }

    /// <summary>The pet of one player, as the other sees it.</summary>
    private static async Task Pets(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        PetLook? seen = null;
        friend.PetSeen += (_, _, look) => seen = look;
        void Pet(PetLook look) => friend.Tell(Msg.Pet, w => { w.Write((byte)0); look.Write(w); });
        byte swings = 0;
        void Goes(Vector3 to) => friend.Tell(Msg.PetMoves, w => PetMove.WriteAll(w, (uint)Time.GetTicksMsec(), [new(0, to.X, to.Y, to.Z, 0, false, swings)]), steady: false);
        var here = app.World.Player!.GlobalPosition;
        // Some rooms are small.
        var way = Room(app, here, 10)?.Way ?? Vector3.Right;
        var post = here + way * 4;
        // A single word about a place can get lost. Real games send theirs all the time.
        async Task Stands(Vector3 to)
        {
            for (int i = 0; i < 50 && (i < 6 || game.OtherPlayers.Single() is var o && new Vector3(o.WorldX, to.Y, o.WorldZ).DistanceTo(to) > .5f); i++) { walk(to); await Wait(.1); }
        }
        await Stands(post);
        var bones = new PetLook("Skeleton", "ske", 0, 12, 70, 5, false, 0);
        Pet(bones);
        await Until(() => game.OtherPets.Any(), "the friend's pet", 5);
        var pet = game.OtherPets.Single();
        Vector3 At() => new(pet.WorldX, pet.WorldY, pet.WorldZ);
        Check(pet is { Name: "Skeleton", CurrentHp: 70, Title: "Second's pet" } && At().DistanceTo(post) < 4f, $"the friend's pet stands beside them, {At().DistanceTo(post):0.0} m away");
        post += way * 6;
        for (int i = 0; i < 12; i++) { Goes(post + way * (i * .5f - 6)); await Wait(.1); }
        Pet(bones with { Health = 40 });
        await Until(() => pet.CurrentHp == 40 && At().DistanceTo(post) < 1.5f, "the pet to walk", 8);
        Check(game.OtherPets.Single() == pet, "it walks where its owner's game has it, in the same body");
        await Picture("3n-pet", .3);

        // A blessing for the friend's pet.
        var blessing = AbilityDatabase.Get("cleric_courage")!;
        var aid = new List<(AidKind Kind, string Ability)>();
        friend.Partied += (kind, r) => { if (kind == Msg.Aid) { r.BaseStream.Position = 5; aid.Add(((AidKind)r.ReadByte(), r.ReadString())); } };
        game.Character.SetAllAbilities(true);
        // The pet counts, not its owner: first the player stands beside the owner and far from the pet, then the other way round.
        var owner = At() + way * 150;
        await Stands(owner);
        app.World.Player!.TeleportTo(owner + new Vector3(1, .1f, 0));
        await Wait(.1);
        game.SelectTarget(pet);
        Check(!game.Combat.TryUseAbility(blessing.Id) && game.Chat.Texts.Last().Contains("too far away"), "a spell does not reach a friend's pet that is far away, even beside the friend");
        // Along the way that has ground. Over a hole the player would fall for good, and their own pet with them, out of everybody's hearing.
        var beside = At() - way;
        app.World.Player!.TeleportTo(beside with { Y = app.World.ClosestFloor(beside.X, beside.Z, here.Y, 1.2f) + .1f });
        await Wait(.3);
        game.SelectTarget(pet);
        for (int i = 0; i < 4 && !aid.Contains((AidKind.PetSpell, blessing.Id)); i++) { game.Combat.TryUseAbility(blessing.Id); await Wait(blessing.CastTimeSeconds + 2); }
        Check(aid.Contains((AidKind.PetSpell, blessing.Id)), "a spell on the friend's pet goes to the friend's game: " + string.Join(" | ", game.Chat.Texts.TakeLast(4)));
        await Stands(post);
        game.SelectTarget(null);
        game.Character.SetAllAbilities(false);
        Pet(bones with { Health = 0 });
        await Until(() => pet.Pose == AvatarAnimState.Death, "the death of the pet", 5);
        Pet(PetLook.None);
        await Until(() => !game.OtherPets.Any(), "the end of the pet", 5);

        // The player's own.
        game.Character.SetAllAbilities(true);
        var call = AbilityDatabase.All.First(a => a.Spell?.Name == "Cavorting Bones");
        for (int i = 0; i < 5 && game.Combat.Pet == null; i++) { game.Combat.TryUseAbility(call.Id); await Wait(call.CastTimeSeconds + 1); }
        game.Character.SetAllAbilities(false);
        await Until(() => seen is { Name: not "" }, "the player's pet at the friend's", 5);
        Check(seen is { Model: "ske", Health: 100 }, $"the friend sees the player's {seen!.Name}");
        Check(Math.Abs(seen.Height - GameplaySession.UsualSize(game.Combat.Pet!)) < .01f && seen.Height > 0f, $"at the size of its level, {seen.Height:0.0} for level {game.Combat.Pet!.Level}");
        friend.Tell(Msg.Aid, w => { w.Write(app.Online!.Id); w.Write((byte)AidKind.PetSpell); w.Write(blessing.Id); w.Write(1f); w.Write(false); w.Write(0); w.Write(0); });
        await Until(() => game.Combat.Pet is { } mine && mine.Shown.Any(e => e.Name == blessing.Name), "the friend's spell on the player's pet", 5);
        Check(game.Character.ActiveEffects.All(e => e.Name != blessing.Name), "a friend's spell reaches the player's pet, and only that");
        // It speaks for its owner, who stands too far away to be heard.
        var talk = new List<string>();
        void Note(UI.ChatKind kind, string from, string text, Tongue _) => talk.Add($"{from}: {text}");
        friend.Heard += Note;
        string voice = game.Combat.Pet!.Name;
        game.Combat.Pet.Effects.Add(new ActiveEffect { Id = "test_voice", Name = "Voice Graft", LendsVoice = true, DurationSeconds = 60, RemainingSeconds = 60 });
        game.ChatInput("I am over here");
        await Until(() => talk.Count > 0, $"the voice of the pet, with the player at {app.World!.Player!.GlobalPosition}, {app.World.Player.FallRescueCount} falls, and the friend at {post}", 5);
        Check(talk.Contains($"{voice}: I am over here"), "what the player says through their pet comes from it: " + string.Join(" | ", talk));
        friend.Heard -= Note;
        Check(await PetChecks.Carries(game, app.World!.Hud.Pet, game.Combat.Pet, Picture), "the window with what the pet carries works on a server");
        game.Combat.DismissPet();
        await Until(() => seen is { Name: "" }, "the end of the player's pet", 5);

        // A familiar is seen by the others, and is nothing that a creature can go for.
        var brings = new ActiveEffect { Id = "test_familiar", Name = "Familiar", CallsFamiliar = true, DurationSeconds = 60, RemainingSeconds = 60 };
        game.Character.AddEffect(brings);
        await Until(() => seen is { Model: "imp" }, "the player's familiar at the friend's", 5);
        Check(seen is { Model: "imp" } && game.Combat.Pet == null, $"the friend sees {seen?.Name}");
        game.Character.RemoveEffect(brings.Id);
        await Until(() => seen is { Name: "" }, "the end of the familiar", 5);

        // Against the server's creatures.
        await Until(() => game.HasCreatures, "the server's creatures", 30);
        var vitals = new Dictionary<ushort, CreatureVitals>();
        int moves = 0;
        friend.Shared += (kind, r) =>
        {
            if (kind == Msg.Vitals) for (int n = r.ReadUInt16(); n > 0; n--) vitals[r.ReadUInt16()] = CreatureVitals.Read(r);
            // A creature that was at peace until the first blow comes whole, not only with its vitals.
            if (kind == Msg.Creatures) { r.ReadBoolean(); for (int n = r.ReadUInt16(); n > 0; n--) { var s = CreatureState.Read(r); vitals[s.Number] = s.Vitals; } }
        };
        friend.PetsMoved += (_, _, all) => moves += all.Count;
        // Everything here happens on open, level ground next to a creature. Behind a wall or over a hole the player would fall.
        var open = Vector3.Right;
        float reach = 0;
        IEnumerable<SpawnedNpc> Calm() => game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && n.Def.Level <= 25 && game.MobOf(n) is { AttacksOnSight: false, Wary: false, Aggroed: false })
            .OrderBy(n => n.Route != null).ThenBy(n => n.Def.Level is < 3 or > 12).ThenByDescending(n => game.Content.Npcs.Where(o => o != n && o.IsAlive).Min(o => System.Numerics.Vector3.Distance(o.WorldPosition, n.WorldPosition)));
        async Task<SpawnedNpc> Next()
        {
            SpawnedNpc? found = null;
            for (int i = 0; i < 30 && found == null; i++)
            {
                foreach (var npc in Calm())
                    if (Room(app, new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ), 14, 10) is { } room) { (found, open, reach) = (npc, room.Way, room.Room); break; }
                if (found == null) await Wait(1);
            }
            if (found == null) throw new InvalidOperationException($"no calm creature on open ground, {Calm().Count()} calm of {game.Content.Npcs.Count(n => n.IsAlive)} in {app.World!.ZoneCode}");
            GD.Print($"ONLINE pets: {found.Name}, level {found.Def.Level}, in {app.World!.ZoneCode} at {found.WorldPosition}, {reach:0} m of room");
            return found;
        }
        Vector3 Near(SpawnedNpc n, float away)
        {
            var to = new Vector3(n.WorldX, n.WorldY, n.WorldZ) + open * MathF.Min(away, reach);
            return to with { Y = app.World!.ClosestFloor(to.X, to.Z, n.WorldY, 1.2f) };
        }
        void Beside(SpawnedNpc npc, float away) => app.World!.Player!.TeleportTo(Near(npc, away) + new Vector3(0, .1f, 0));
        void Ask(Msg kind, SpawnedNpc npc, Action<BinaryWriter> body) => friend.Tell(kind, w => { w.Write(npc.Number); body(w); });

        // The friend's pet strikes first, and the creature goes for it and not for its owner.
        var first = await Next();
        Beside(first, 14);
        walk(Near(first, 13));
        await Wait(.5);
        Pet(bones);
        for (int i = 0; i < 3; i++) { Goes(Near(first, 1.5f)); await Wait(.1); }
        Ask(Msg.Hit, first, w => { w.Write(1); w.Write(true); w.Write(true); w.Write(false); });
        await Until(() => vitals.GetValueOrDefault(first.Number) is { OnPet: true }, "the creature to turn on the pet", 5);
        var spot = Near(first, reach * .6f);
        for (int i = 0; i < 40; i++) { Goes(spot); await Wait(.1); }
        Check(new Vector3(first.WorldX, first.WorldY, first.WorldZ).DistanceTo(spot) < 4f, $"the creature follows the friend's pet, {new Vector3(first.WorldX, first.WorldY, first.WorldZ).DistanceTo(spot):0.0} m away");
        Pet(bones with { Health = 0 });
        Pet(PetLook.None);
        await Until(() => vitals[first.Number] is { OnPet: false }, "it to turn to the owner", 5);
        Check(vitals[first.Number].Holder == friend.Id, "without the pet it is after its owner");
        Ask(Msg.Hit, first, w => { w.Write(100000); w.Write(true); w.Write(false); w.Write(false); });
        await Until(() => !first.IsAlive, "its end", 5);

        // The player's pet on a creature of the server.
        var second = await Next();
        var prey = game.MobOf(second)!;
        Beside(second, 8);
        await Wait(.5);
        game.Character.SetLevel(30);
        game.Character.SetAllAbilities(true);
        game.Character.RestoreAll();
        call = AbilityDatabase.All.First(a => a.PetTemplateId == "spell:SumEarthR3");
        for (int i = 0; i < 5 && game.Combat.Pet == null; i++) { game.Combat.TryUseAbility(call.Id); await Wait(call.CastTimeSeconds + 1); }
        var own = game.Combat.Pet!;
        // Weak, so that its foe lives long enough to strike back, and easy to hit even for a rat. Then strong, for a quick end.
        own.DamageMin = own.DamageMax = 1;
        int grown = own.Level;
        own.Level = 1;
        int full = prey.Hp, at = own.Hp;
        game.SelectTarget(second);
        game.ChatInput("/pet attack");
        // The breath of a basilisk turns the pet to stone for 12 seconds first.
        await Until(() => prey.Hp < full, "the pet's first blow", 45);
        await Until(() => vitals.GetValueOrDefault(second.Number) is { OnPet: true } now && now.Holder == app.Online!.Id, "the creature to turn on it", 5);
        Check(true, "the player's pet strikes a creature of the server, and both know whom that is after");
        await Until(() => own.Hp < at || !prey.IsAlive, "a blow at the pet", 30);
        Check(own.Hp < at && moves > 0, $"the pet is hurt, {own.Hp} of {at}, and the friend sees it move");
        own.Level = grown;
        own.DamageMin = own.DamageMax = 60;
        await Picture("3n-pet-fight", .2);
        // Strong again, or a sturdy creature outlasts the check.
        own.DamageMin = own.DamageMax = 1000;
        await Until(() => !prey.IsAlive, "the pet to win", 60);
        Check(second.KillCredited || !second.LootIsOthers, "and the kill is its owner's");
        game.Combat.DismissPet();

        // Charm, here and at the friend's.
        var third = await Next();
        var slave = game.MobOf(third)!;
        Beside(third, 8);
        game.Character.RestoreAll();
        game.SelectTarget(third);
        await Wait(.5);
        call = AbilityDatabase.All.First(a => a.Id == "enchanter_charm");
        for (int i = 0; i < 6 && game.Combat.Pet == null; i++) { game.Character.RestoreAll(); game.Combat.TryUseAbility(call.Id, slave); await Wait(call.CastTimeSeconds + 2); }
        Check(game.Combat.Pet?.Creature == slave, "a creature of the server is charmed");
        Beside(third, 12);
        var home = app.World!.Player!.GlobalPosition;
        await Until(() => new Vector3(third.WorldX, third.WorldY, third.WorldZ).DistanceTo(home) < 6f, "it to follow", 15);
        Check(moves > 0, "it follows its new master");
        // The server keeps what it is given, and everybody sees it.
        var gift = ItemDatabase.All.First(i => i.InWorld && !i.IsNoDrop && !i.IsTwoHanded && CarriedGear.Wields(i));
        var told = new List<(ushort Number, ushort By, string Item)>();
        friend.Shared += (kind, r) => { if (kind == Msg.PetGift) told.Add((r.ReadUInt16(), r.ReadUInt16(), r.ReadShort(100))); };
        bool Has() => game.Character.Inventory.AllIds().Contains(gift.Id);
        game.Character.Inventory.Grant(gift.Id);
        game.Sheet.Open();
        await Wait(.1);
        game.Sheet.CellForTest(Array.FindIndex(game.Character.Inventory.Root.Slots, x => x?.Id == gift.Id)).EmitSignal(BaseButton.SignalName.Pressed);
        Check(game.GiveToPet(third), "the player offers it a weapon");
        await Until(() => third.Gifts.Contains(gift.Id), "the server to hand it over", 5);
        await Until(() => told.Count > 0, "the friend to hear of it", 5);
        Check(!Has() && told[0] == (third.Number, app.Online!.Id, gift.Id) && game.Combat.Pet!.InHand(false) == gift, $"it has {gift.Name}, and everybody knows");
        game.Sheet.Close();
        game.ChatInput("/pet get lost");
        await Until(() => !slave.IsCharmed && vitals.GetValueOrDefault(third.Number).Holder == app.Online!.Id, "it to turn on the player", 5);
        Check(true, "and turns on them when it is let go");
        app.Online!.Tell(Msg.PetGift, w => { w.Write(third.Number); w.Write(gift.Id); });
        await Until(Has, "a gift that came too late to come back", 5);
        Check(third.Gifts.Count == 1 && LootTables.Left(app.World!.ZoneCode, third).Drops.Any(d => d.Id == gift.Id), "a gift after the charm comes back, and the first one waits for whoever kills it");
        Ask(Msg.Hit, third, w => { w.Write(100000); w.Write(true); w.Write(false); w.Write(false); });
        await Until(() => !third.IsAlive, "the end of it", 5);
        game.Character.SetAllAbilities(false);
        game.Character.RestoreAll();
    }

    /// <summary>Test players of both: who sees them, groups with them, a fight at the player's side, help for them, and their end.</summary>
    private static async Task TestPlayers(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        var seen = new Dictionary<ushort, PlayerLook>();
        var moved = new Dictionary<ushort, PlayerMove>();
        var acted = new HashSet<ushort>();
        IReadOnlyList<(ushort Id, string Name)>? granted = null;
        friend.Appeared += (id, look, _) => seen[id] = look;
        friend.Gone += id => seen.Remove(id);
        friend.Moved += (id, move) => moved[id] = move;
        friend.Gestured += (id, _) => acted.Add(id);
        friend.BotsGranted += (_, all) => granted = all;
        var withPets = new HashSet<ushort>();
        int petSteps = 0;
        friend.PetSeen += (id, _, look) => { if (look.Name != "") withPets.Add(id); };
        friend.PetsMoved += (id, _, _) => { if (withPets.Contains(id)) petSteps++; };
        bool Shown(string text) => game.Chat.Texts.Any(t => t.Contains(text));
        List<(ushort Id, PlayerLook Look)> Theirs() => seen.Where(p => p.Value.Keeper == "Firsty").Select(p => (p.Key, p.Value)).ToList();

        if (game.Parties.Own != null) game.ChatInput("/leave");
        await Until(() => game.Parties.Own == null, "the player to be alone", 5);
        game.Character.SetLevel(20);
        game.Character.RestoreAll();
        if (game.OtherPlayers.Single() is { Gear: null or { Items: "" } })
        {
            var dressed = new CharacterState(Make("Second", app.World!.ZoneCode).Draft);
            SummonGear.Dress(dressed, GearTier.Starter);
            friend.Look(new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 5, CampCheck.Player.WornGear.Of(dressed).Items));
        }
        // Where there is ground and something to hunt.
        SpawnedNpc prey = null!;
        await Until(() => game.HasCreatures, "the server's creatures", 60);
        await Until(() => (prey = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && !n.Def.IsPeacefulGuard && n.Def.Level <= 20 && game.MobOf(n) is { Aggroed: false }).OrderByDescending(n => Room(app, new Vector3(n.WorldX, n.WorldY, n.WorldZ), 14) != null).ThenByDescending(n => n.Def.Level).FirstOrDefault()!) != null, "something to hunt", 60);
        var open = Room(app, new Vector3(prey.WorldX, prey.WorldY, prey.WorldZ), 14)?.Way ?? Vector3.Right;
        app.World.Player!.SetDebugMovement(true, true);
        app.World.Player.TeleportTo(new Vector3(prey.WorldX, prey.WorldY + .1f, prey.WorldZ) + open * 14);
        walk(new Vector3(prey.WorldX, prey.WorldY, prey.WorldZ) + open * 11);
        await Wait(.6);

        game.ChatInput("/bot hold");
        game.ChatInput("/summongroup medium 20 warrior cleric magician");
        await Until(() => Theirs().Count == 5 && game.TestPlayers.Count() == 5, "the group of test players", 10);
        var own = game.TestPlayers.ToList();
        Check(Theirs().Select(t => t.Look.Name).ToHashSet().SetEquals(own.Select(t => t.State.Name)) && Theirs().All(t => t.Look.Level == 20 && t.Look.Gear != ""), "a friend sees the player's test players, dressed, and whose they are: " + string.Join(", ", Theirs().Select(t => t.Look.Name)));
        await Until(() => game.Parties.Of(own[0].State)?.Members.Count == 5, "their group on the server", 5);
        await Until(() => Theirs().All(t => moved.ContainsKey(t.Id)), "their steps", 5);
        game.ChatInput($"/tell {own[1].State.Name} invite please");
        await Until(() => game.Invitation.Visible, "their invitation", 5);
        game.Invitation.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => game.Parties.Own?.Members.Count == 6, "the player in their group", 5);
        Check(game.Parties.Own!.Members.Contains(own[0].State) && game.Parties.Own.Leader == own[0].State, "they invite the player into their group, which the server keeps");
        await Picture("3o-test-players", .5);

        // The player hits, and they join in. Each is somebody of their own to the creature.
        var mob = game.MobOf(prey)!;
        game.SelectTarget(prey);
        ushort fought = prey.Number;
        bool ended = false;
        friend.Shared += (kind, r) => { if (kind == Msg.Died) { r.BaseStream.Position = 1; if (r.ReadUInt16() == fought) ended = true; } };
        acted.Clear();
        long learned = game.Character.Experience;
        var hitters = new HashSet<CombatEngine>();
        for (int i = 0; i < 240 && !ended; i++)
        {
            app.World.Player.TeleportTo(new Vector3(prey.WorldX + 2, prey.WorldY + .1f, prey.WorldZ));
            app.World.Player.SetFacingYaw(-MathF.PI / 2); // Towards it.
            if (!game.Combat.IsAutoAttacking && prey.IsAlive) { game.SelectTarget(prey); game.ToggleAutoAttack(); }
            game.Character.RestoreAll();
            foreach (var engine in mob.Threat.Keys.Where(e => e != game.Combat && own.Any(t => t.State == e.Player))) hitters.Add(engine);
            await Wait(.25);
        }
        Check(ended && hitters.Count >= 2 && acted.Count >= 2, $"the player and {hitters.Count} test players kill {prey.Name} of level {prey.Def.Level}, and the friend sees {acted.Count} of them act");
        await Until(() => game.Character.Experience > learned || Experience.Con(game.Character.Level, prey.Def.Level) == ConColor.Gray, "the player's share of the experience", 5);
        Check(!prey.LootIsOthers, "the loot is their keeper's");
        game.Combat.StopAutoAttack();
        game.SelectTarget(null);

        await Until(() => withPets.Count > 0 && petSteps > 0, "a test player's pet", 40);
        Check(withPets.All(id => Theirs().Any(t => t.Id == id)), $"the friend sees the pets of {withPets.Count} test players walk");

        // Help for one of them goes to the game that plays them.
        var ward = AbilityDatabase.All.First(a => a.Spell is { IsBeneficial: true, Destination: null } s && a.TargetType == AbilityTarget.SingleAlly && s.Effects.Any(e => e.Kind == 1) && a.Level <= 20);
        var tank = own[0].State;
        ushort tankId = Theirs().Single(t => t.Look.Name == tank.Name).Id;
        // A single word about a place can get lost.
        for (int i = 0; i < 5; i++) { walk(app.World.Player.GlobalPosition + new Vector3(3, 0, 0)); await Wait(.1); }
        tank.RemoveEffect(ward.Id);
        friend.Tell(Msg.Aid, w => { w.Write(tankId); w.Write((byte)AidKind.Spell); w.Write(ward.Id); w.Write(1f); w.Write(false); w.Write(0); w.Write(0); w.Write(0); w.Write(false); });
        await Until(() => tank.ActiveEffects.Any(e => e.Id == ward.Id) || Shown("did not take hold"), $"the friend's ward on {tank.Name}, {tank.Hp} of {tank.MaxHp} health", 5);
        Check(tank.ActiveEffects.Any(e => e.Id == ward.Id) && game.Character.ActiveEffects.All(e => e.Id != ward.Id), $"a friend's {ward.Name} lands on a test player and on nobody else");
        // Nobody can speak for the test players of others.
        moved.Remove(tankId);
        friend.Tell(Msg.BotAct, w => { w.Write(tankId); w.Write((byte)Msg.PartyAsk); w.Write((byte)PartyAct.Leave); w.Write(""); w.Write(""); w.Write(0); });
        friend.Tell(Msg.BotMoves, w => { w.Write((byte)1); w.Write(tankId); new PlayerMove(1, 9999, 0, 9999, 0, 0, 100).Write(w); });
        await Wait(.6);
        Check(game.Parties.Own?.Members.Count == 6 && (!moved.TryGetValue(tankId, out var at) || at.X < 9000), "nobody moves or commands the test players of others");

        // The friend brings some too.
        friend.Tell(Msg.BotAsk, w => { w.Write((ushort)7); w.Write((byte)2); w.Write((byte)0); });
        await Until(() => granted?.Count == 2, "the friend's test players", 5);
        Check(!granted!.Any(g => own.Any(t => t.State.Name == g.Name)), $"the server gives every name once: {string.Join(", ", granted!.Select(g => g.Name))}");
        var here = app.World.Player.GlobalPosition;
        friend.Tell(Msg.BotCome, w =>
        {
            w.Write((byte)2);
            foreach (var (id, _) in granted!)
            {
                w.Write(id);
                new PlayerLook("Emperor", (byte)RaceId.Human, (byte)ClassId.Cleric, (byte)GenderId.Male, 0, 20, game.OtherPlayers.First(o => o.Name == "Second").Gear?.Items ?? "", 0, "Impostors", 3, 0f, Keeper: "Nobody").Write(w);
                new PlayerMove((uint)Time.GetTicksMsec(), here.X + 4, here.Y, here.Z + 2, 0, (byte)AvatarAnimState.Idle, 100).Write(w);
            }
        });
        await Until(() => game.OtherPlayers.Count() == 3, "the friend's test players in the player's zone", 5);
        var theirs = game.OtherPlayers.Where(o => o.Name != "Second").ToList();
        Check(theirs.Select(o => o.Name).ToHashSet().SetEquals(granted!.Select(g => g.Name)) && theirs.All(o => o.Title == "Second's test player"), "they carry the names that the server chose, and whose they are");
        game.ChatInput("/leave");
        await Until(() => game.Parties.Own == null, "the player to leave", 5);
        game.ChatInput("/invite " + theirs[0].Name);
        await Until(() => game.Parties.Own?.Members.Count == 2 && game.Parties.Own.Members[1].Name == theirs[0].Name, "the friend's test player in the player's group", 5);
        Check(!game.TestPlayers.Any(t => t.State == game.Parties.Own!.Members[1]), "a friend's test player accepts at once");
        await Picture("3p-friends-test-players", .5);

        game.ChatInput("/bot clear");
        await Until(() => Theirs().Count == 0 && !game.TestPlayers.Any(), "the end of the player's test players", 5);
        friend.Tell(Msg.BotClear, _ => { });
        await Until(() => game.OtherPlayers.Count() == 1 && game.Parties.Own == null, "the end of the friend's", 5);
        Check(true, "they go when they are sent away, and leave their groups");
        // A full raid, and a second one of the friend's.
        game.ChatInput("/summonraid best");
        var gathering = Stopwatch.StartNew();
        // Long, because the bodies take a while on a busy computer.
        for (int i = 0; i < 600 && !(Theirs().Count == GameplaySession.MostBots && game.Parties.Raiders.Count() == GameplaySession.MostBots + 1); i++) await Wait(.1);
        Check(Theirs().Count == GameplaySession.MostBots && game.Parties.Raiders.Count() == GameplaySession.MostBots + 1 && game.Parties.RaidLeader == game.Character, $"23 test players in the player's raid, {gathering.Elapsed.TotalSeconds:0.0} s ({Theirs().Count} there, {game.Parties.Raiders.Count()} in the raid)");
        var full = game.TestPlayers.Select(t => t.State).ToList();
        moved.Clear();
        Check(game.Parties.Raiders.Count() == PartyRoster.MostRaiders && game.Parties.Groups.All(g => g.Members.Count == PartyRoster.GroupSize) && full.All(game.Parties.InRaid), "the server keeps a raid of four full groups");
        await Until(() => Theirs().Count(t => moved.ContainsKey(t.Id)) >= GameplaySession.MostBots / 2, "the steps of a raid", 15);
        await Picture("3q-full-raid", .5);
        // The raid's camp follows the player only on the ground, so land where there is something to hunt, and go on if nothing comes of it.
        int fell = 0;
        bool followed = false;
        friend.Shared += (kind, _) => { if (kind == Msg.Died) fell++; };
        app.World.Player.SetDebugMovement(true, false);
        var tried = new HashSet<ushort>();
        for (int i = 0; i < 6 && !(followed && fell > 0); i++)
        {
            var near = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && !tried.Contains(n.Number) && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable && !n.Def.IsPeacefulGuard && n.Def.Level <= 20 && game.MobOf(n) is { Aggroed: false })
                .Select(n => (Npc: n, Way: Room(app, new Vector3(n.WorldX, n.WorldY, n.WorldZ), 14)?.Way)).FirstOrDefault(n => n.Way != null);
            if (near.Npc == null) break;
            tried.Add(near.Npc.Number);
            game.ChatInput("/bot hold");
            app.World.Player.TeleportTo(new Vector3(near.Npc.WorldX, near.Npc.WorldY + .1f, near.Npc.WorldZ) + near.Way!.Value * 10);
            for (int wait = 0; wait < 12 && !app.World.Player.IsGrounded; wait++) await Wait(.25);
            if (!app.World.Player.IsGrounded) continue;
            bool Followed() => game.TestPlayers.Count(t => new Vector3(t.Actor.WorldX, t.Actor.WorldY, t.Actor.WorldZ).DistanceTo(app.World!.Player!.GlobalPosition) < 30) > GameplaySession.MostBots / 2;
            for (int wait = 0; wait < 80 && !Followed(); wait++) await Wait(.25);
            if (!Followed()) continue;
            followed = true;
            fell = 0;
            game.ChatInput("/bot hunt");
            // A raid that has just come casts buffs for up to 45 seconds before it pulls.
            for (int wait = 0; wait < 240 && fell == 0; wait++) await Wait(.25);
        }
        Check(followed, "the raid follows the player to a new place");
        await Until(() => fell > 0, "a creature that the raid kills", 5);
        app.World.Player.SetDebugMovement(true, true);
        await Wait(3);
        Check(Theirs().Count == GameplaySession.MostBots && game.Parties.Raiders.Count() == PartyRoster.MostRaiders && friend.Connected && app.Online!.Connected, "the raid hunts, the friend sees the kill, and nobody loses the connection");
        game.ChatInput("/bot hold");
        granted = null;
        friend.Tell(Msg.BotAsk, w => { w.Write((ushort)8); w.Write((byte)GameplaySession.MostBots); w.Write((byte)0); });
        await Until(() => granted != null, "the friend's raid", 5);
        Check(granted!.Count == GameplaySession.MostBots && !granted.Any(g => full.Any(f => f.Name == g.Name)), $"the server has names for a second full raid ({granted.Count})");
        granted = null;
        friend.Tell(Msg.BotAsk, w => { w.Write((ushort)9); w.Write((byte)1); w.Write((byte)0); });
        await Until(() => granted != null, "an answer", 5);
        Check(granted!.Count == 0, "and no more than that for one player");
        friend.Tell(Msg.BotClear, _ => { });
        game.ChatInput("/leave");
        game.ChatInput("/bot clear");
        await Until(() => Theirs().Count == 0 && game.Parties.RaidLeader == null, "the end of the raid", 10);
        game.ChatInput("/bot 2 basic 5");
        await Until(() => Theirs().Count == 2, "two more", 5);
        if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") == "bots")
        {
            string away = app.World.ZoneCode == "butcher" ? "gfaydark" : "butcher";
            bool held = ZoneLineChecks.HoldMouse(app.World);
            await app.TravelAsync(app.World, away, null);
            Check(Input.MouseMode == Input.MouseModeEnum.Visible && (held || DisplayServer.GetName() == "headless"), "the cursor is back after a zone line crossed with a mouse button down");
            await Until(() => Theirs().Count == 0 && !app.World!.Gameplay!.TestPlayers.Any(), "their end with a change of zone", 10);
            Check(true, "they stay behind when the player changes zones, and are gone");
            return;
        }
        game.ChatInput("/bot clear");
        await Until(() => Theirs().Count == 0, "the end of those two", 5);
        game.ChatInput("/invite second");
        await Wait(.6);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await Until(() => game.Parties.Own?.Members.Count == 2, "the group of two again", 5);
    }

    /// <summary>A friend's travel spell takes the player and their test players along, back into the friend's group.</summary>
    private static async Task Fellows(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var game = app.World!.Gameplay!;
        var ids = new Dictionary<string, ushort>();
        friend.Appeared += (id, look, _) => ids[look.Name] = id;
        await Until(() => game.HasCreatures && game.OtherPlayers.Any(), "the server's creatures and the friend", 60);
        if (game.Parties.Own != null) game.ChatInput("/leave");
        await Until(() => game.Parties.Own == null, "the player to be alone", 5);
        walk(app.World.Player!.GlobalPosition + new Vector3(2, 0, 0));
        game.ChatInput("/bot hold");
        game.ChatInput("/bot 3 medium 20 warrior cleric wizard");
        await Until(() => game.TestPlayers.Count() == 3 && game.TestPlayers.All(t => ids.ContainsKey(t.State.Name)), "three test players", 20);
        var own = game.TestPlayers.Select(t => t.State).ToList();
        void Ask(string name) => friend.Tell(Msg.PartyAsk, w => { w.Write((byte)PartyAct.Invite); w.Write(name); w.Write(""); w.Write(0); });
        Ask("Firsty");
        await Until(() => game.Invitation.Visible, "the friend's invitation", 10);
        game.Invitation.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => game.Parties.Own?.Members.Count == 2, "the friend's group", 10);
        foreach (var one in own.Take(2)) Ask(one.Name);
        await Until(() => game.Parties.Own?.Members.Count == 4, "two of the test players in it", 10);
        own[0].AddEffect(new ActiveEffect { Id = "travel_ward", Name = "Ward", Source = "Spell", AcModifier = 5, DurationSeconds = 3000 });
        string from = app.World.ZoneCode, to = from == "butcher" ? "commonlands" : "butcher";
        var circle = AbilityDatabase.ForClass("DRUID").First(a => a is { TargetType: AbilityTarget.Group, Destination: { } place } && a.HasFlag("travel") && place.Zone == to);
        ushort me = app.Online!.Id;
        var gone = ids.ToDictionary();
        // The words of a real game: first the test players whom the spell reached, then their owner. The third is in the group of nobody.
        foreach (ushort id in own.Select(o => gone[o.Name]).Append(me)) friend.Tell(Msg.Aid, w => { w.Write(id); w.Write((byte)AidKind.PortTaken); w.Write(circle.Id); w.Write(0f); });
        await Until(() => app.World is { } world && world.ZoneCode == to && world.Gameplay?.TestPlayers.Any() == true, "the journey", 120);
        var there = app.World!.Gameplay!;
        await Until(() => there.Parties.Own?.Members.Count == 4, "the group in the next zone", 15);
        var came = there.TestPlayers.Select(t => t.State).ToList();
        Check(came.Select(c => $"{c.Name} {c.RaceName} {c.Class} {c.Level}").ToHashSet().SetEquals(own.Take(2).Select(c => $"{c.Name} {c.RaceName} {c.Class} {c.Level}")), "the test players of the group come along with their names, the third does not: " + string.Join(", ", came.Select(c => c.Name)));
        Check(there.Parties.Own!.Leader!.Name == "Second" && came.All(there.Parties.Own.Members.Contains), "the server puts them back into the friend's group");
        Check(came.First(c => c.Name == own[0].Name).HasEffect("travel_ward"), "what was on them lasts");
        await app.TravelAsync(app.World, from, null);
        await Until(() => app.World is { } world && world.ZoneCode == from && world.Gameplay?.Parties.Own?.Members.Count == 2, "the way back on foot", 120);
        Check(!app.World!.Gameplay!.TestPlayers.Any(), "without a spell they stay behind");
    }

    /// <summary>A challenge, blows and spells in both directions, and every way a duel ends.</summary>
    private static async Task Duels(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        var me = game.Character;
        ushort id = app.Online!.Id;
        string challenger = "";
        int begun = 0, ended = 0, struck = 0, states = 0, health = 0;
        ActiveEffect? taken = null;
        friend.Dueled += (kind, r) =>
        {
            if (kind == Msg.DuelOffer) challenger = r.ReadString();
            else if (kind == Msg.DuelBegun) begun++;
            else if (kind == Msg.DuelEnd) ended++;
            else if (kind == Msg.DuelState) { states++; health = r.ReadInt32(); }
            else if (kind == Msg.DuelBlow)
                switch ((DuelBlow)r.ReadByte())
                {
                    case DuelBlow.Hit: struck += r.ReadInt32(); break;
                    case DuelBlow.Enchant: taken = SharedZone.ReadEffect(r); break;
                }
        };
        void State(int hp, params ActiveEffect[] on) => friend.Tell(Msg.DuelState, w =>
        {
            w.Write(hp); w.Write(500); w.Write(50);
            for (int i = 0; i < CombatEngine.Resists; i++) w.Write(0);
            w.Write((byte)on.Length);
            foreach (var effect in on) SharedZone.WriteEffect(w, effect);
        });
        void Blow(DuelBlow kind, Action<BinaryWriter> body) => friend.Tell(Msg.DuelBlow, w => { w.Write((byte)kind); body(w); });
        void Hit(int amount) => Blow(DuelBlow.Hit, w => { w.Write(amount); w.Write(true); w.Write(false); });
        bool Shown(string text) => game.Chat.Texts.Any(t => t.Contains(text));

        me.SetLevel(20);
        me.RestoreAll();
        var here = app.World.Player!.GlobalPosition;
        walk(here + new Vector3(2, 0, 0));
        await Wait(.6);
        var other = game.OtherPlayers.Single();
        game.SelectTarget(other);
        Hit(5);
        game.ToggleAutoAttack();
        await Wait(.3);
        Check(!game.Combat.IsAutoAttacking && me.Hp == me.MaxHp, "players cannot hurt each other without a duel");
        game.ChatInput("/duel");
        await Until(() => challenger == "Firsty", "the challenge", 5);
        friend.Tell(Msg.DuelAnswer, w => w.Write(false));
        await Until(() => Shown("declines your challenge"), "the no", 5);
        friend.Tell(Msg.DuelAsk, w => w.Write(id));
        await Until(() => game.DuelPrompt.Visible, "the friend's challenge", 5);
        await Picture("3l-duel-offer", .3);
        game.DuelPrompt.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => begun == 1 && game.Combat.Foe != null, "the duel", 5);
        Check(game.Target == other && game.Combat.Target == game.Combat.Foe, "a duel begins, with the foe as the target");
        State(400);
        await Until(() => game.Combat.Foe!.MaxHp == 500 && states > 0, "how the two are", 5);
        Check(game.Combat.Foe!.Hp == 400 && health == me.Hp, "each knows how the other is");

        // Blows and spells of the player.
        app.World.Player.SetFacingYaw(Mathf.Atan2(other.WorldX - here.X, other.WorldZ - here.Z));
        game.ToggleAutoAttack();
        Check(game.Combat.IsAutoAttacking, "auto-attack works on the foe");
        await Until(() => struck > 0, "a blow on the friend", 30);
        await Picture("3m-duel", .2);
        game.ToggleAutoAttack();
        me.SetAllAbilities(true);
        var root = AbilityDatabase.All.First(a => a.Spell is { } s && s.Name == "Root");
        for (int i = 0; i < 6 && taken == null; i++)
        {
            game.Combat.TryUseAbility(root.Id, game.Combat.Foe);
            await Wait(root.CastTimeSeconds + 1);
        }
        me.SetAllAbilities(false);
        Check(taken is { IsRoot: true }, "a spell of the player takes hold of the friend: " + taken?.Name);

        // Blows and spells of the friend. A shield answers through the friend's game.
        me.RestoreAll();
        int before = me.Hp;
        Hit(10);
        Blow(DuelBlow.Enchant, w => SharedZone.WriteEffect(w, new ActiveEffect { Id = "test_duel", Name = "Test Poison", IsDebuff = true, HpPerTick = -5000, DurationSeconds = 60, RemainingSeconds = 60 }));
        await Until(() => me.ActiveEffects.Any(e => e.Id == "test_duel"), "the friend's poison", 5);
        Check(me.Hp <= before - 10, "the friend's blow hurts the player");
        struck = 0;
        me.AddEffect(new ActiveEffect { Id = "test_thorns", Name = "Thorns", DamageShield = 7, DurationSeconds = 60, RemainingSeconds = 60 });
        Hit(1);
        await Until(() => struck == 7, "the damage shield", 5);
        await Until(() => ended == 1 && game.Combat.Foe == null, "the end by poison", 10);
        Check(me.Hp >= 1 && me.IsAlive && !me.ActiveEffects.Any(e => e.Id == "test_duel") && Shown("Second has defeated Firsty"), "the loser lives, and what the foe cast is gone");
        Check(!other.Def.IsAttackable && !game.Combat.IsAutoAttacking, "and the two are at peace");

        // A last blow, giving up, and walking away.
        async Task Again()
        {
            int was = begun;
            me.RestoreAll();
            friend.Tell(Msg.DuelAsk, w => w.Write(id));
            await Until(() => game.DuelPrompt.Visible, "the next challenge", 5);
            // Challenging the challenger is a yes.
            game.SelectTarget(game.OtherPlayers.Single());
            game.ChatInput("/duel");
            await Until(() => begun > was && game.Combat.Foe != null, "the next duel", 5);
        }
        await Again();
        Hit(90_000);
        // Health comes back right after the duel.
        int least = int.MaxValue;
        await Until(() => { least = Math.Min(least, me.Hp); return ended == 2 && game.Combat.Foe == null; }, "the end by a blow", 5);
        Check(least == 1 && me.IsAlive, $"a deadly blow leaves one point of health ({least}, then {me.Hp})");
        await Again();
        friend.Tell(Msg.DuelYield, _ => { });
        await Until(() => ended == 3 && game.Combat.Foe == null && Shown("Firsty has defeated Second"), "the friend's surrender", 5);
        await Again();
        game.ChatInput("/surrender");
        await Until(() => ended == 4 && game.Combat.Foe == null, "the player's surrender", 5);
        await Again();
        walk(here + new Vector3(300, 0, 0));
        await Until(() => ended == 5 && game.Combat.Foe == null, "the end by distance", 5);
        Check(Shown("too far apart"), "a duel ends by surrender and by distance");
        walk(here + new Vector3(3, 0, 0));
        await Wait(.5);
        me.RestoreAll();
        me.RemoveEffect("test_thorns");
        game.SelectTarget(null);
    }

    /// <summary>Founding a guild, inviting, talk, and what each rank may and may not do, typed, clicked or sent by a changed game.</summary>
    private static async Task Guilds(CampCheckApp app, OnlineClient friend, Func<string> saves, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        const string name = "Fires of Test";
        var game = app.World!.Gameplay!;
        var window = game.GuildPanel;
        string offered = "", own = "", rankName = "";
        byte rank = 0;
        var may = GuildMay.None;
        GuildView? seen = null;
        var heard = new List<string>();
        var soon = new List<string>();
        friend.Guilded += (kind, r) =>
        {
            if (kind == Msg.Guild) (own, rank, rankName, may) = (r.ReadString(), r.ReadByte(), r.ReadString(), (GuildMay)r.ReadUInt32());
            else if (kind == Msg.GuildOffer) { r.ReadString(); offered = r.ReadString(); }
            else if (kind == Msg.GuildList) seen = GuildView.Read(r);
            else if (kind == Msg.GuildWord) heard.Add(r.ReadString());
            else if (kind == Msg.GuildSoon) soon.Add(r.ReadString());
        };
        friend.Heard += (kind, from, text, _) => heard.Add($"{kind} {from}: {text}");
        void Ask(GuildAct act, string text, Action<BinaryWriter>? more = null) => friend.Tell(Msg.GuildAsk, w => { w.Write((byte)act); w.Write(text); more?.Invoke(w); });
        bool Shown(string text) => game.Chat.Texts.Any(t => t.Contains(text));
        void Answer(bool yes) => friend.Tell(Msg.GuildAnswer, w => w.Write(yes));
        void Press(BaseButton button) => button.EmitSignal(BaseButton.SignalName.Pressed);
        bool Usable(Button button) => button.IsVisibleInTree() && !button.Disabled;
        // What the friend is not allowed, sent as a changed game would, whatever its window shows.
        async Task Refused(string what, string why, Action ask)
        {
            heard.Clear();
            ask();
            await Until(() => heard.Any(h => h.Contains(why)), "the refusal: " + what, 5);
        }

        // A guild from before ranks could be changed: 0 was a member, 1 an officer and 2 the leader.
        var old = System.Text.Json.JsonSerializer.Deserialize<Guild>("""{"Name":"Old","Motto":"Hi","Members":[{"Name":"A","Rank":2},{"Name":"B","Rank":1},{"Name":"C","Rank":0}]}""")!;
        old.Complete();
        Check(string.Join(", ", old.Members.Select(m => old.Ranks[m.Rank].Name)) == "Leader, Officer, Member", "the ranks of an older guild carry over");
        game.ChatInput("/guildlist");
        game.ChatInput("/guildcreate X2");
        await Until(() => Shown("You are not in a guild.") && Shown("3 to 30 letters"), "the refusals of the server", 5);
        // What a game says about its own guild counts for nothing.
        friend.Look(new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 5, game.OtherPlayers.Single().Gear?.Items ?? "", 0, "Impostors", 2));
        await Wait(.4);
        Check(game.OtherPlayers.Single().Title == "", "a game cannot claim a guild for its player");
        window.Open(GuildTab.Members);
        await Picture("3g-no-guild", .3);
        game.ChatInput("/guildcreate " + name);
        await Until(() => game.GuildName == name && window.ViewForTest != null, "the new guild", 5);
        Check(game.GuildRank == 0 && game.GuildMay == GuildMay.All && saves().Contains(name), "a guild is founded and kept on the server");
        Ask(GuildAct.Create, name.ToUpperInvariant());
        await Until(() => heard.Any(h => h.Contains("a guild of that name")), "the refusal of the same name", 5);

        // Inviting.
        window.EditMottoForTest.EmitSignal(BaseButton.SignalName.Pressed);
        window.MottoForTest.Text = "Meet at the lift";
        Press(window.EditMottoForTest);
        window.InviteFieldForTest.Text = "second";
        Press(window.InviteForTest);
        await Until(() => offered == name, "the invitation", 5);
        Answer(false);
        await Until(() => Shown("Second declined"), "the no", 5);
        window.Close();
        offered = "";
        game.SelectTarget(game.OtherPlayers.Single());
        game.ChatInput("/guildinvite");
        await Until(() => offered == name, "the second invitation", 5);
        Answer(true);
        await Until(() => own == name && game.OtherPlayers.Single().Title == name, "the new member", 5);
        Check(rankName == "Recruit" && rank == 4 && heard.Any(h => h.Contains("Meet at the lift")), "someone joins with the lowest rank, sees the message of the day, and carries the guild's name");
        await Picture("3j-guild", .5);
        game.ChatInput("/gu Well met");
        friend.Say(ChatKind.Guild, "", "Thanks");
        await Until(() => heard.Contains("Guild Firsty: Well met") && Shown("Second says to the guild, “Thanks”"), "talk in the guild", 5);

        // The lowest rank may do nothing but talk.
        Ask(GuildAct.Watch, "1");
        await Until(() => seen is { Members.Count: 2, Ranks.Count: 5 }, "the friend's window", 5);
        int recruit = seen!.Ranks[4].Id, member = seen.Ranks[3].Id;
        long night = new DateTimeOffset(DateTime.Today.AddDays(1).AddHours(20)).ToUnixTimeSeconds();
        void Plan(int id, string title, long at) => Ask(GuildAct.Event, title, w => { w.Write(id); w.Write("Blackburrow"); w.Write("Bring food"); w.Write(at); w.Write((ushort)120); w.Write(true); });
        await Refused("inviting", "may not invite", () => Ask(GuildAct.Invite, "Firsty"));
        await Refused("removing", "may not remove", () => Ask(GuildAct.Remove, "Firsty"));
        await Refused("promoting", "may not change the ranks", () => Ask(GuildAct.Promote, "Second"));
        await Refused("a chosen rank", "may not change the ranks", () => Ask(GuildAct.SetRank, "Second", w => w.Write(member)));
        await Refused("the message of the day", "may not change the message", () => Ask(GuildAct.Motto, "Mine now"));
        await Refused("another's note", "only write its own note", () => Ask(GuildAct.Note, "Firsty", w => { w.Write(false); w.Write("Silly"); }));
        await Refused("an officer note", "may not write officer notes", () => Ask(GuildAct.Note, "Second", w => { w.Write(true); w.Write("Sly"); }));
        await Refused("changing a rank", "may not change ranks", () => Ask(GuildAct.EditRank, "Recruit", w => { w.Write(recruit); w.Write((uint)GuildMay.All); }));
        await Refused("adding a rank", "may not change ranks", () => Ask(GuildAct.AddRank, "Kings", w => w.Write(seen.Ranks[0].Id)));
        await Refused("removing a rank", "may not change ranks", () => Ask(GuildAct.DropRank, "", w => w.Write(member)));
        await Refused("an event", "may not add events", () => Plan(0, "Party", night));
        await Refused("taking the guild", "Only the leader can hand", () => Ask(GuildAct.Lead, "Second"));
        await Refused("ending the guild", "Only the leader can end", () => Ask(GuildAct.Delete, name));
        Check(rank == 4 && game.GuildRank == 0 && seen is { Motto: "Meet at the lift", Ranks.Count: 5, Events.Count: 0 }, "the server refuses a recruit everything that needs a permission");
        Ask(GuildAct.Note, "Second", w => { w.Write(false); w.Write("Tank"); });
        game.ChatInput("/guildlist");
        await Until(() => seen!.Members.Any(m => m.Note == "Tank") && Shown("2 members, 2 online") && Shown("Second · Recruit · 5 Warrior"), "the note and the list in the chat", 5);

        // The leader's window: officer notes, ranks and what they may do.
        window.Open(GuildTab.Members);
        await Until(() => window.ViewForTest != null, "the player's window", 5);
        window.ChooseMember("Second");
        Check(Usable(window.PromoteForTest) && window.DemoteForTest.Disabled && Usable(window.RemoveForTest) && Usable(window.LeadForTest), "the leader's window offers everything but a rank below the lowest");
        game.Online!.Tell(Msg.GuildAsk, w => { w.Write((byte)GuildAct.Note); w.Write("Second"); w.Write(true); w.Write("Keeps his word"); });
        await Until(() => window.ViewForTest!.Members.Any(m => m.OfficerNote != ""), "the officer note", 5);
        await Wait(.6);
        Check(seen!.Members.All(m => m.OfficerNote == ""), "officer notes never reach a game whose rank may not read them");
        await Picture("3h-guild-members", .3);
        window.Open(GuildTab.Ranks);
        window.ChooseRank(recruit);
        Press(window.PermissionForTest(GuildMay.Speak));
        window.RankNameForTest.Text = "Squire";
        Press(window.SaveRankForTest);
        await Until(() => rankName == "Squire" && !may.HasFlag(GuildMay.Speak) && window.ViewForTest!.Ranks[4].Name == "Squire", "the changed rank", 5);
        heard.Clear();
        friend.Say(ChatKind.Guild, "", "Am I muted");
        await Until(() => heard.Any(h => h.Contains("may not talk in the guild")), "the refusal to talk", 5);
        Check(!Shown("Am I muted"), "a rank can be renamed, and loses the guild's chat at once");
        Press(window.PermissionForTest(GuildMay.Speak));
        Press(window.PermissionForTest(GuildMay.Hear));
        Press(window.SaveRankForTest);
        await Until(() => may == GuildMay.Speak, "the next change", 5);
        heard.Clear();
        game.ChatInput("/gu A secret");
        await Wait(.5);
        Check(!heard.Any(h => h.Contains("A secret")), "a rank that may not read the guild's chat gets none of it");
        await Picture("3i-guild-ranks", .3);
        // A rank in between, then one gone.
        window.ChooseRank(member);
        Press(window.AddRankForTest);
        await Until(() => rank == 5 && window.ViewForTest!.Ranks.Count == 6 && window.ViewForTest.Ranks[4].Name == "New Rank", "the new rank", 5);
        window.ChooseRank(recruit);
        Press(window.DropRankForTest);
        Check(game.SureForTest.Visible, "removing a rank asks first");
        Press(game.SureForTest.YesForTest);
        await Until(() => rank == 4 && rankName == "New Rank" && window.ViewForTest!.Ranks.Count == 5, "the lost rank", 5);

        // An officer: may do much, but only below, and only what the leader allows.
        game.ChatInput("/guildrank Second Senior Officer");
        await Until(() => rank == 1 && rankName == "Senior Officer", "the chosen rank", 5);
        await Until(() => seen!.Members.Any(m => m.OfficerNote != ""), "the officer note for an officer", 5);
        window.ChooseRank(seen!.Ranks[1].Id);
        foreach (var gone in new[] { GuildMay.Remove, GuildMay.AllEvents, GuildMay.Motto }) Press(window.PermissionForTest(gone));
        Press(window.SaveRankForTest);
        await Until(() => may == (GuildMay.All & ~(GuildMay.Remove | GuildMay.AllEvents | GuildMay.Motto)), "the officer's permissions", 5);
        await Refused("removing without the permission", "may not remove", () => Ask(GuildAct.Remove, "Firsty"));
        await Refused("the message without the permission", "may not change the message", () => Ask(GuildAct.Motto, "Mine now"));
        await Refused("demoting the leader", "not below yours", () => Ask(GuildAct.Demote, "Firsty"));
        await Refused("promoting oneself", "cannot change your own rank", () => Ask(GuildAct.Promote, "Second"));
        await Refused("their own rank", "only change ranks below your own", () => Ask(GuildAct.EditRank, "Senior Officer", w => { w.Write(seen.Ranks[1].Id); w.Write((uint)GuildMay.All); }));
        await Refused("the leader's rank", "only change ranks below your own", () => Ask(GuildAct.DropRank, "", w => w.Write(seen.Ranks[0].Id)));
        await Refused("a permission they lack", "that you do not have", () => Ask(GuildAct.EditRank, "Officer", w => { w.Write(seen.Ranks[2].Id); w.Write((uint)(seen.Ranks[2].May & ~GuildMay.Remove)); }));
        Ask(GuildAct.EditRank, "Captain", w => { w.Write(seen.Ranks[2].Id); w.Write((uint)(seen.Ranks[2].May & ~GuildMay.Invite)); });
        await Until(() => window.ViewForTest!.Ranks[2] is { Name: "Captain" } k && !k.May.HasFlag(GuildMay.Invite), "the rank that the officer changed", 5);
        Check(true, "an officer changes only lower ranks, and only what they may do themselves");

        // The calendar.
        window.Open(GuildTab.Events);
        window.ChooseDay(DateTime.Today.AddDays(1));
        Press(window.NewEventForTest);
        window.EditorForTest.Title.Text = "Befallen crawl";
        window.EditorForTest.Place.Text = "Befallen entrance";
        window.EditorForTest.Details.Text = "Levels 10 to 15.\nBring light.";
        await Picture("3l-guild-new-event", .3);
        Press(window.SaveEventForTest);
        await Until(() => seen!.Events.Count == 1 && soon.Contains("Befallen crawl") && Shown("Guild event: Befallen crawl, tomorrow at 8:00 PM, Befallen entrance."), "the event", 5);
        var crawl = seen!.Events[0];
        Check(crawl.Start == night && crawl is { By: "Firsty", Minutes: 120, Weekly: false } && crawl.Details.Contains('\n') && crawl.ReplyOf("Firsty") == GuildReply.Going, "an event reaches everyone, at the time that was picked");
        await Refused("another's event", "may not change the events of others", () => Ask(GuildAct.DropEvent, "", w => w.Write(crawl.Id)));
        await Refused("changing another's event", "may not change the events of others", () => Plan(crawl.Id, "Mine", night));
        await Refused("the past", "has passed already", () => Plan(0, "Yesterday", night - 5 * 24 * 3600));
        Ask(GuildAct.Reply, "", w => { w.Write(crawl.Id); w.Write((byte)GuildReply.Maybe); });
        Plan(0, "Gnoll night", night + 3600);
        await Until(() => window.ViewForTest!.Events.Count == 2 && window.ViewForTest.Events[0].ReplyOf("Second") == GuildReply.Maybe, "the friend's answer and event", 5);
        Press(window.AnswerForTest(GuildReply.No));
        await Until(() => seen!.Events[0].ReplyOf("Firsty") == GuildReply.No, "the player's answer", 5);
        await Picture("3m-guild-events", .3);
        window.Open(GuildTab.History);
        await Picture("3n-guild-history", .3);
        // About to begin: everyone who did not say no is told.
        heard.Clear();
        Plan(seen!.Events[1].Id, "Gnoll night", DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 5 * 60);
        await Until(() => heard.Any(h => h.Contains("Gnoll night begins in 5 minutes")), "the reminder", 5);
        window.Open(GuildTab.Events);
        window.ChooseDay(DateTime.Today.AddDays(1));
        Press(window.DropEventForTest);
        Press(game.SureForTest.YesForTest);
        await Until(() => seen!.Events.Count == 1, "the cancelled event", 5);
        Check(true, "events are answered, announced and cancelled");

        // The leader hands the guild over, and is then the one with limits.
        game.ChatInput("/guildleave");
        await Until(() => Shown("Hand the guild to somebody first"), "the refusal to leave", 5);
        window.Open(GuildTab.Members);
        window.ChooseMember("Second");
        Press(window.LeadForTest);
        Press(game.SureForTest.YesForTest);
        await Until(() => rank == 0 && game.GuildRank == 1, "the new leader", 5);
        await Wait(.6);
        Check(!window.PromoteForTest.Visible && !window.RemoveForTest.Visible && !window.LeadForTest.Visible && !window.EditMottoForTest.Visible && window.InviteForTest.Visible, "the window takes away what the new rank may not do");
        game.ChatInput("/guildremove Second");
        game.ChatInput("/guildmotd Mine again");
        await Until(() => Shown("Your rank may not remove members.") && Shown("Your rank may not change the message of the day."), "the same limits for typed commands", 5);
        Ask(GuildAct.EditRank, "Senior Officer", w => { w.Write(seen!.Ranks[1].Id); w.Write((uint)GuildMay.All); });
        await Until(() => game.GuildMay == GuildMay.All, "all permissions again", 5);
        game.ChatInput("/guildremove Second");
        await Until(() => Shown("You cannot remove Second."), "the limit of a rank", 5);
        Ask(GuildAct.Remove, "Firsty");
        await Until(() => game.GuildName == "" && window.ViewForTest == null, "the removal", 5);
        window.Close();
        Ask(GuildAct.Invite, "Firsty");
        await Until(() => game.GuildPrompt.Visible, "the invitation of the player", 5);
        Check(game.GuildPrompt.TitleForTest.Contains("Second invites you"), "the player is asked in a window");
        await Picture("3k-guild-invite", .3);
        game.GuildPrompt.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => game.GuildName == name, "the player's own joining", 5);
        Ask(GuildAct.Delete, "");
        await Until(() => heard.Any(h => h.Contains("/guilddelete " + name)), "the question before the end", 5);
        Check(!game.GuildPrompt.Visible && game.GuildRankName == "New Rank", "removal, joining again and the leader's place work");
        window.Open(GuildTab.Members);
        await Until(() => window.ViewForTest != null, "the window of the lowest rank", 5);
        window.ChooseMember("Second");
        Check(!window.InviteForTest.Visible && !window.RemoveForTest.Visible && !window.PromoteForTest.Visible && !window.OfficerNoteShownForTest && !window.EditMottoForTest.Visible, "the lowest rank gets none of those buttons");
        window.Open(GuildTab.Ranks);
        Check(!window.SaveRankForTest.Visible && !window.AddRankForTest.Visible && !window.DropRankForTest.Visible && window.PermissionForTest(GuildMay.Speak).Disabled, "and can only look at the ranks");
        window.Open(GuildTab.Events);
        Check(!window.NewEventForTest.Visible && !window.EditEventForTest.IsVisibleInTree(), "and cannot plan events");
        window.Open(GuildTab.Members);
        window.Close();
        game.SelectTarget(null);
    }

    private static async Task Trades(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        var pack = game.Character.Inventory;
        ushort me = app.Online!.Id;
        int trade = 0, version = 0, copper = 0, paid = 0, ends = 0;
        bool mine = false, theirs = false;
        string goods = "", got = "", why = "";
        friend.Traded += (kind, r) =>
        {
            trade = r.ReadInt32();
            if (kind == Msg.TradeState)
            {
                r.ReadUInt16(); r.ReadString(); version = r.ReadInt32(); r.ReadUInt32();
                (mine, theirs, copper, goods) = (r.ReadBoolean(), r.ReadBoolean(), r.ReadInt32(), r.ReadText());
            }
            else { (why, paid, got) = (r.ReadString(), r.ReadInt32(), r.ReadText()); ends++; }
        };
        uint serial = 0;
        void Offer(int coins, params InventoryItem[] items) => friend.Tell(Msg.TradeOffer, w => { w.Write(trade); w.Write(++serial); w.Write(coins); w.WriteText(System.Text.Json.JsonSerializer.Serialize(items)); });
        void Accept(int seen) => friend.Tell(Msg.TradeAccept, w => { w.Write(trade); w.Write(++serial); w.Write(seen); w.Write(true); });
        void Press(BaseButton b) => b.EmitSignal(BaseButton.SignalName.Pressed);
        int Held(string id) => pack.AllIds().Count(i => i == id);

        while (pack.Root.Slots.All(s => s != null)) pack.Root.Slots[^1] = null;
        for (int i = 6; i < 12; i++) pack.Root.Slots[i] = null;
        var plain = ItemDatabase.All.Where(i => i.InWorld && !i.IsNoDrop && i.BagSlots == 0 && i.StackLimit <= 1).Take(3).ToArray();
        var bag = ItemDatabase.All.First(i => i.InWorld && !i.IsNoDrop && i.BagSlots >= 4);
        var bound = ItemDatabase.All.First(i => i.InWorld && i.IsNoDrop && i.BagSlots == 0);
        var stacked = ItemDatabase.All.First(i => i.InWorld && !i.IsNoDrop && i.StackLimit >= 20 && i.BagSlots == 0);
        InventoryItem Bag(params InventoryItem?[] inside) => new() { Id = bag.Id, Slots = inside.Concat(new InventoryItem?[bag.BagSlots]).Take(bag.BagSlots).ToArray() };
        pack.Root.Slots[6] = new() { Id = plain[0].Id };
        pack.Root.Slots[7] = Bag(new InventoryItem { Id = plain[1].Id }, new InventoryItem { Id = stacked.Id, Count = 7 });
        pack.Root.Slots[8] = Bag(new InventoryItem { Id = bound.Id });
        pack.Root.Slots[9] = new() { Id = bound.Id };
        int first = Held(plain[0].Id), second = Held(plain[1].Id), third = Held(plain[2].Id), bounds = Held(bound.Id), heap = Held(stacked.Id);
        game.Combat.AddCoins(5000);
        int purse = game.Combat.CoinsCopper;
        game.Sheet.Refresh();

        // From too far away nothing opens.
        walk(app.World.Player!.GlobalPosition + new Vector3(12, 0, 0));
        await Wait(.6);
        game.SelectTarget(game.OtherPlayers.Single());
        game.ChatInput("/trade");
        await Wait(.4);
        Check(pack.Offer == null && trade == 0, "someone far away cannot be traded with");
        walk(app.World.Player.GlobalPosition + new Vector3(3, 0, 0));
        await Wait(.6);
        game.ChatInput("/trade");
        await Until(() => game.Trading.Visible && trade > 0, "the trade", 5);
        Check(game.Trading.PartnerName == "Second", "a trade opens for both");

        // The player's side: with clicks as in the inventory.
        Press(game.Sheet.CellForTest(6)); Press(game.Trading.GiveForTest(0));
        Press(game.Sheet.CellForTest(7)); Press(game.Trading.GiveForTest(1));
        Press(game.Sheet.CellForTest(9)); Press(game.Trading.GiveForTest(2));
        game.Sheet.PutBack();
        Press(game.Sheet.CellForTest(8)); Press(game.Trading.GiveForTest(2));
        game.Sheet.PutBack();
        var line = game.Trading.CoinForTest(0);
        line.Text = "1"; line.EmitSignal(LineEdit.SignalName.TextChanged, "1");
        game.Sheet.CarryCoins(700); Press(game.Trading.GiveForTest(5));
        Check(!game.Sheet.IsCarrying && pack.OfferCopper == 1700 && line.Text == "1" && game.Trading.CoinForTest(1).Text == "7", "coins on the pointer come on top of the offer");
        game.Sheet.CarryCoins(300); game.SelectTarget(game.OtherPlayers.Single());
        Check(game.TradeWith(game.OtherPlayers.Single()) && !game.Sheet.IsCarrying, "also with a click on the player");
        await Until(() => copper == 2000 && goods.Contains(plain[0].Id) && goods.Contains(plain[1].Id), "the player's offer", 5);
        Check(!goods.Contains(bound.Id) && Held(bound.Id) == bounds, "No Drop items stay, in a bag as well");
        Check(game.Combat.CoinsCopper == purse - 2000 && Held(plain[0].Id) == first - 1, "what is offered is set aside");
        Offer(345, new InventoryItem { Id = plain[2].Id }, new InventoryItem { Id = "no_such_thing" });
        await Until(() => game.Trading.Theirs.Count == 1, "the friend's offer", 5);
        Check(game.Trading.Theirs[0].Id == plain[2].Id, "the friend's offer shows, without things that do not exist");
        await Picture("3h-trade", .5);

        // An offer that changes undoes the yes to the old one.
        Press(game.Trading.AcceptForTest);
        await Until(() => theirs, "the player's yes", 5);
        Press(game.Sheet.CellForTest(10));
        Press(game.Trading.GiveForTest(0));
        Check(!game.Sheet.IsCarrying && pack.Offer!.Slots[0]?.Id == plain[0].Id, "after a yes the offer is closed");
        game.Sheet.CarryCoins(100); Press(game.Trading.GiveForTest(5));
        Check(!game.Sheet.IsCarrying && pack.OfferCopper == 2000 && game.Combat.CoinsCopper == purse - 2000, "for coins too");
        int old = version;
        Offer(300, new InventoryItem { Id = plain[2].Id });
        await Until(() => !theirs && !pack.Sealed && version > old, "the new offer", 5);
        Accept(old);
        await Wait(.4);
        Press(game.Trading.AcceptForTest);
        await Until(() => theirs, "the player's yes to the new offer", 5);
        await Wait(.3);
        Check(game.Trading.Visible && ends == 0 && !mine, "a yes to an older offer does not count");
        await Picture("3i-accepted", .5);

        // A save in the middle keeps everything.
        var kept = System.Text.Json.JsonSerializer.Deserialize<Inventory>(System.Text.Json.JsonSerializer.Serialize(pack))!;
        Check(kept.ReturnOffer() == 2000 && kept.AllIds().Count(i => i == plain[0].Id) == first && kept.AllIds().Count(i => i == plain[1].Id) == second && kept.AllIds().Count(i => i == stacked.Id) == heap, "a game that ends during a trade loses nothing");

        Accept(version);
        await Until(() => ends == 1 && !game.Trading.Visible, "the end of the trade", 5);
        Check(why == "" && paid == 2000 && got.Contains(plain[0].Id) && got.Contains(plain[1].Id) && got.Contains(stacked.Id), "the friend gets the item, the full bag and the money");
        Check(Held(plain[0].Id) == first - 1 && Held(plain[1].Id) == second - 1 && Held(stacked.Id) == heap - 7 && Held(plain[2].Id) == third + 1 && game.Combat.CoinsCopper == purse - 2000 + 300 && pack.Offer == null, "and the player gets the friend's");

        // The other one asks, and it comes to nothing.
        serial = 0; trade = 0;
        friend.Tell(Msg.TradeAsk, w => w.Write(me));
        await Until(() => game.Trading.Visible && trade > 0, "the friend's trade", 5);
        Press(game.Sheet.CellForTest(7)); game.Sheet.PutBack();
        pack.Root.Slots[6] = new() { Id = plain[0].Id };
        game.Sheet.Refresh();
        Press(game.Sheet.CellForTest(6)); Press(game.Trading.GiveForTest(5));
        line.Text = "999999"; line.EmitSignal(LineEdit.SignalName.TextChanged, "999999");
        Check(game.Combat.CoinsCopper == 0 && pack.OfferCopper == purse - 1700, "nobody can offer more money than they have");
        await Wait(.3);
        friend.Tell(Msg.TradeEnd, w => w.Write(trade));
        await Until(() => !game.Trading.Visible, "the end by the friend", 5);
        Check(Held(plain[0].Id) == first && game.Combat.CoinsCopper == purse - 1700 && pack.Offer == null, "a trade that is called off gives everything back");
        // A game without that rule offers a bag with a filled bag in it.
        serial = 0; trade = 0; ends = 0;
        friend.Tell(Msg.TradeAsk, w => w.Write(me));
        await Until(() => game.Trading.Visible && trade > 0, "a trade with bags", 5);
        InventoryItem Sack(params InventoryItem[] inside) => new() { Id = "field_pouch", Slots = [.. inside] };
        Offer(0, Sack(Sack(new InventoryItem { Id = plain[1].Id })));
        await Until(() => ends == 1 && !game.Trading.Visible, "the server to end it", 5);
        Check(why.Contains("filled bag") && pack.Offer == null, "the server refuses a bag with a filled bag in it");
        serial = 0; trade = 0;
        game.Sheet.CarryCoins(500);
        game.TradeWith(game.OtherPlayers.Single());
        await Until(() => game.Trading.Visible && trade > 0, "the third trade", 5);
        Check(pack.OfferCopper == 500, "coins on the pointer are offered as the trade opens");
        Press(game.Sheet.CellForTest(6)); Press(game.Trading.GiveForTest(5));
        if (pack.Offer!.Slots.All(s => s == null)) { Press(game.Sheet.CellForTest(Array.FindIndex(pack.Root.Slots, s => s?.Id == plain[0].Id))); Press(game.Trading.GiveForTest(5)); }
        await Wait(.2);
        walk(app.World.Player.GlobalPosition + new Vector3(40, 0, 0));
        await Until(() => !game.Trading.Visible, "the end by distance", 5);
        Check(Held(plain[0].Id) == first && game.Chat.Texts.Any(t => t.Contains("too far apart")), "and so does walking away");
        app.World.Player.SetDebugMovement(false, false);
        for (int i = 6; i < 12; i++) pack.Root.Slots[i] = null;
        game.SelectTarget(null);
        game.Sheet.Refresh();
    }

    /// <summary>Corpses of players: who sees them, who may move them, and how somebody else calls the dead back.</summary>
    private static async Task Rescues(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        string zone = app.World.ZoneCode;
        var spell = AbilityDatabase.Get("cleric_resurrection")!;
        var seen = new Dictionary<string, Vector3>();
        var wears = new Dictionary<string, string?>();
        Vector3? dragged = null;
        string by = "";
        var told = new List<string>();
        friend.Heard += (_, _, text, _) => told.Add(text);
        friend.Rescued += (kind, r) =>
        {
            if (kind == Msg.RaiseOffer) by = r.ReadString();
            else { r.ReadString(); r.ReadString(); dragged = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); }
        };
        friend.Shared += (kind, r) =>
        {
            r.BaseStream.Position = 1;
            if (kind == Msg.Bereft) seen.Remove(r.ReadString());
            if (kind != Msg.Bodies) return;
            for (int n = r.ReadUInt16(); n > 0; n--) if (SharedBody.Read(r) is { Named: true } body) (wears[body.What.Id], seen[body.What.Id]) = (body.What.Worn, new Vector3(body.What.X, body.What.Y, body.What.Z));
        };
        var at = app.World.Player!.GlobalPosition;
        var dressed = new CharacterState(Make("Second", zone).Draft);
        SummonGear.Dress(dressed, GearTier.Starter);
        string gear = CampCheck.Player.WornGear.Of(dressed).Items;
        void Lie(Vector3 where, bool raisable = true) => friend.Tell(Msg.Graves, w => { w.Write((byte)1); new Grave("friends", zone, "x", "hum", 6, where, 0, raisable, gear, 1).Write(w); });

        // The friend's corpse.
        walk(at + new Vector3(3, 0, 0));
        Lie(at + new Vector3(10, 0, 0));
        await Until(() => game.Bodies.Any(b => b is { Named: true, What.Name: "Second's corpse" }), "the friend's corpse", 5);
        Check(game.Actors.CorpseCount > 0, "the corpse of another player shows, with their name");
        // The made-up zones of the cloud come without anything to hold.
        bool holds = CampCheck.Shared.EqAssetsIndex.Load(app.AssetsForTest).Equipment.Count > 0;
        Check(game.Bodies.Single(b => b.Named).What is { Face: 1 } lies && lies.Worn == gear && gear.Any(char.IsLetter)
            && (!holds || NearMobTemplate.FindAll<BoneAttachment3D>(game.Actors.CorpseOf(lies.Id)!).Any(a => a.GetChildCount() > 0)), "and in everything they wore and held");
        game.ChatInput("/corpse");
        await Until(() => game.Chat.Texts.Any(t => t.Contains("/consent Firsty")), "the refusal", 5);
        Check(dragged == null, "nobody drags a corpse without leave");
        friend.Tell(Msg.Consent, w => w.Write("firsty"));
        await Wait(.4);
        game.ChatInput("/corpse");
        await Until(() => dragged != null, "the drag", 5);
        Lie(dragged!.Value);
        await Until(() => game.Bodies.Any(b => b.Named && new Vector3(b.What.X, b.What.Y, b.What.Z).DistanceTo(dragged.Value) < .1f), "the corpse at the player's feet", 5);
        Check(true, "with leave it comes to one's feet");
        game.RaiseOwn(spell);
        await Until(() => by == "Firsty", "the call", 5);
        friend.Tell(Msg.RaiseAnswer, w => w.Write(true));
        await Until(() => game.Chat.Texts.Any(t => t.Contains("Second returns to their corpse")), "the answer", 5);
        Lie(dragged.Value, raisable: false);
        await Wait(.3);
        game.RaiseOwn(spell);
        await Until(() => game.Chat.Texts.Any(t => t.Contains("can no longer be resurrected")), "the second refusal", 5);
        Check(true, "a resurrection calls its owner, once");
        friend.Tell(Msg.Graves, w => w.Write((byte)0));
        await Until(() => !game.Bodies.Any(b => b.Named), "the corpse to go", 5);

        // The player's own. The call comes while they are still down.
        string own1 = CampCheck.Player.WornGear.Of(game.Character).Items;
        game.Character.TakeDamage(1_000_000);
        await Until(() => seen.Count == 1, "the player's corpse", 10);
        Check(own1.Any(char.IsLetter) && wears.GetValueOrDefault(seen.Keys.Single()) == own1, "the second player hears what the first one's corpse wears");
        string mine = game.Graves.All.Single().Id;
        // By an item this time.
        friend.Tell(Msg.RaiseAsk, w => { w.Write(mine); w.Write("item-raise:392"); });
        await Until(() => game.RaisePrompt.Visible, "the friend's call", 5);
        await Wait(3.5);
        Check(!game.Character.IsAlive, "the dead wait while they are being called");
        await Picture("3j-called", .3);
        game.RaisePrompt.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => game.Character.IsAlive, "the way back", 5);
        await Wait(.3);
        Check(!game.RaisePrompt.Visible && game.Graves.All.Single() is { Raised: true, CalledWith: null } own && app.World.Player.GlobalPosition.DistanceTo(new Vector3(own.X, own.Y, own.Z)) < 2f && game.Character.Hp <= game.Character.MaxHp / 3, "a friend's resurrection brings the player back to the corpse");
        Check(game.Character.ActiveEffects.Any(e => e.Id == Experience.ExhaustionEffect), "exhausted");
        Check(game.LootCorpse(game.Graves.All.Single()), "with all belongings");

        // Once more, from another zone.
        game.Character.TakeDamage(1_000_000);
        await Until(() => game.Character.IsAlive, "the bind point", 15);
        await Until(() => game.Graves.All.Any(c => c.CanRaise) && seen.Count > 0, "the second corpse", 5);
        mine = game.Graves.All.First(c => c.CanRaise).Id;
        await app.TravelAsync(app.World, zone == "butcher" ? "gfaydark" : "butcher", null);
        await Wait(1);
        game = app.World!.Gameplay!;
        Check(seen.ContainsKey(mine), "a corpse stays when its owner goes to another zone");
        walk(seen[mine]);
        await Wait(.4);
        friend.Tell(Msg.RaiseAsk, w => { w.Write(mine); w.Write(spell.Id); });
        await Until(() => game.RaisePrompt.Visible, "the call from another zone", 5);
        game.RaisePrompt.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => app.World is { } w && w.ZoneCode == zone && w.Gameplay != null && !app.Entering && w.Gameplay.Graves.All.Any(c => c.Id == mine && c.Raised), "the journey back", 60);
        game = app.World!.Gameplay!;
        await Wait(.5);
        var there = game.Graves.All.First(c => c.Id == mine);
        var stands = app.World.Player!.GlobalPosition;
        // The stand-in zones have no floor there, so only the place counts.
        Check(new Vector2(stands.X - there.X, stands.Z - there.Z).Length() < 2f, $"a call reaches the player in another zone and brings them back ({app.World.Player.GlobalPosition}, corpse {there.X}, {there.Y}, {there.Z})");
        game.LootCorpse(there);
        foreach (var c in game.Graves.All.ToList()) game.Graves.Remove(c);
        await Until(() => seen.Count == 0 && game.OtherPlayers.Any() && game.HasCreatures, "an empty field", 10);
        game.Character.RestoreAll();
    }

    private static Vector3 PlaceOf(GameplaySession game) => game.OtherPlayers.Single() is var other ? new Vector3(other.WorldX, other.WorldY, other.WorldZ) : default;

    private static CharacterSave Make(string name, string zone, ClassId profession = ClassId.Warrior)
    {
        var draft = new CharacterDraft { Name = name, Race = RaceId.Human, Class = profession, Gender = GenderId.Male, Deity = CharacterCreationRules.GetAvailableDeities(RaceId.Human, profession)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        return new CharacterSave { Draft = draft, Level = 5, Zone = zone };
    }
}
