using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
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
    private const int Port = 27971;
    private const string Password = "test password";

    internal static async Task<bool> RunAsync(CampCheckApp app, Func<Task> select, Func<string, double, Task> capture)
    {
        var folder = Directory.CreateTempSubdirectory("eq-online-");
        CharacterSave.TestFolder = Path.Combine(folder.FullName, "player");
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
                if (clock.Elapsed.TotalSeconds > seconds) throw new TimeoutException(what);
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
            foreach (string word in new[] { "--headless", "--path", ProjectSettings.GlobalizePath("res://"), "--", "--server", "--server-data", files, "--port", Port.ToString() }) start.ArgumentList.Add(word);
            // The server must not start checks of its own.
            foreach (string name in start.Environment.Keys.Where(k => k.StartsWith("CAMP_CHECK_")).ToList()) start.Environment.Remove(name);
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
            await Until(() => Said("Server code:"), "the server's start");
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
        async Task TryLogin(string account, string password, string code, bool create)
        {
            app.LoginPage!.Use($"127.0.0.1:{Port}", account, password, code);
            app.LoginPage.Submit(create);
            await Until(() => app.Online != null || app.LoginPage is { Status: not "Connecting…" }, "an answer to the login");
        }

        OnlineClient? friend = null;
        try
        {
            // Somebody who already plays alone. Nothing of theirs may change.
            Make("Loner", "gfaydark").Write(CharacterSave.DirectoryPath);
            string alone = File.ReadAllText(Directory.GetFiles(CharacterSave.DirectoryPath).Single());
            await StartServer();
            string code; lock (said) code = said.First(l => l.Contains("Server code:")).Split(':')[1].Trim();
            var form = new LoginForm("127.0.0.1", Port, "friend", Password, code, true);
            string wrong = (code[0] == 'A' ? 'B' : 'A') + code[1..], other = code[..^1] + (code[^1] == 'A' ? 'B' : 'A');

            Check((await Refused(form with { Code = "" })).Contains("server code"), "a first visit needs the server code");
            Check((await Refused(form with { Code = other })).Contains("does not belong"), "a server with another certificate is not trusted");
            string refused = await Refused(form with { Code = wrong });
            Check(refused != "", "a wrong secret makes no account: " + refused);
            friend = await OnlineClient.LogInAsync(app, form);
            Check(friend.Characters().Count == 0 && KnownServer.Read() is [{ Account: "friend" }], "the second player has an account without characters");
            Check(!File.ReadAllText(Path.Combine(CharacterSave.TestFolder!, "online.json")).Contains(Password) && !ServerSaves().Contains(Password), "no password is written anywhere");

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
            await TryLogin("Paula", Password, "", false);
            Check(app.Online == null && app.LoginPage!.Status != "", "an unknown account is refused: " + app.LoginPage?.Status);
            await TryLogin("Paula", Password, code, true);
            Check(app.Online != null && app.LoginPage == null, "the game makes an account and logs in " + app.LoginPage?.Status);
            await Until(() => app.Menu is { Select: null }, "the characters on the server");
            Check(true, "characters of single player are not offered on the server");
            await Picture("2-online", 1);

            // The first player's character is made on the server.
            app.Menu!.ShowCreation();
            app.Menu.SetDraft(Make("Firsty", "gfaydark").Draft);
            await Until(() => app.SelectReady, "the set of the new character");
            Check(app.Menu.ConfirmDraftForTest(), "a new character is accepted");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game");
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
            friend.Heard += (kind, from, text) => heard.Add($"{kind} {from}: {text}");
            var guest = Make("Second", zone);
            var look = new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 5, 0);
            var at = app.World.Player!.GlobalPosition + new Vector3(3, 0, 0);
            PlayerMove Now(Vector3 p, AvatarAnimState state) => new((uint)Time.GetTicksMsec(), p.X, p.Y, p.Z, 0, (byte)state, 80);
            Check(await friend.EnterAsync(guest.Id, zone, look, Now(at, AvatarAnimState.Idle)) == null, "the second player comes into the same zone");
            // Only a new character of this world is taken.
            string refusal = "";
            friend.SaveRefused += why => refusal = why;
            async Task<string> Offer(Action<CharacterSave> change)
            {
                (guest.World, guest.Level, refusal) = (friend.World, 1, "");
                change(guest);
                friend.Writer(guest)();
                await Wait(.4);
                return refusal;
            }
            Check((await Offer(g => g.World = "")).Contains("another server"), "a character of single player is refused");
            Check((await Offer(g => g.World = Guid.NewGuid().ToString("N"))).Contains("another server"), "a character of another server is refused");
            Check((await Offer(g => g.Level = 5)).Contains("begin on this server"), "a new character with levels is refused");
            Check(await Offer(_ => { }) == "" && ServerSaves().Contains("Second"), "a new character of this server is kept");
            await Until(() => seen != "" && game.OtherPlayers.Any(), "the two to see each other", 5);
            Check(seen == "Firsty" && game.OtherPlayers.Single().Name == "Second", "both see each other");
            await Picture("3-together", .5);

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
            Check(shown == "l05" && held < 2, $"someone falling ahead keeps falling, and does not run ({shown})");
            friend.Move(Now(at, AvatarAnimState.Sit));
            await Wait(.6);
            Check(game.OtherPlayers.Single() is { Pose: AvatarAnimState.Sit, CurrentHp: 80 }, "sitting and health are seen");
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

            // Another zone and back out.
            string far = zone == "butcher" ? "gfaydark" : "butcher";
            await app.TravelAsync(app.World, far, null);
            await Wait(.5);
            Check(app.World!.ZoneCode == far && seen == "" && !app.World.Gameplay!.OtherPlayers.Any(), "after a change of zone they no longer see each other");
            Check(await friend.EnterAsync(guest.Id, far, look, Now(app.World.Player!.GlobalPosition, AvatarAnimState.Idle)) == null, "the second follows");
            await Until(() => app.World.Gameplay!.OtherPlayers.Any() && seen == "Firsty", "the two to meet again", 5);
            friend.Leave();
            await Until(() => !app.World.Gameplay!.OtherPlayers.Any(), "the second to go", 5);
            Check(true, "someone who logs out disappears");

            app.World.Gameplay!.Escape.Open();
            app.World.Gameplay.Escape.CampToRoster();
            await Until(() => app.SelectReady && app.Menu?.Select != null, "character select on the server");
            Check(app.Online != null && app.Stage!.Draft!.Name == "Firsty", "camping leads to the characters on the server");
            Check(ServerSaves().Contains($"\"{far}\""), "the server knows the new zone");
            await Picture("4-select", 1);
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game again");

            // The host ends the evening.
            Tell("stop");
            await Until(() => app.Online == null && app.SelectReady, "the way back to single player", 30);
            Check(app.Stage!.Draft!.Name == "Loner" && app.World == null, "when the server stops the game goes back to the player's own characters");
            await Until(() => server!.HasExited, "the server's end", 15);
            Check(server!.ExitCode == 0, $"the server ends by itself with {server.ExitCode}");
            Check(File.ReadAllText(Directory.GetFiles(CharacterSave.DirectoryPath).Single()) == alone, "the single player character is untouched");
            Check(!Directory.Exists(Path.Combine(CharacterSave.TestFolder!, "world")) || Directory.GetFiles(Path.Combine(CharacterSave.TestFolder!, "world"), "*", SearchOption.AllDirectories).Length == 0, "and so are the zones of single player");
            await Picture("5-stopped", .5);

            // The next day, without the code.
            await StartServer();
            app.OpenLogin();
            await TryLogin("Paula", "not the password", "", false);
            Check(app.Online == null, "a wrong password is refused: " + app.LoginPage?.Status);
            await Wait(2);
            await TryLogin("Paula", Password, "", false);
            Check(app.Online != null, "the server is known without its code " + app.LoginPage?.Status);
            await Until(() => app.SelectReady && app.Menu?.Select != null && app.Stage?.Draft?.Name == "Firsty", "the character of yesterday");
            Check(app.Stage!.ZoneCode == far, "the character is where they were");
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game on the second day");
            server!.Kill(); // As when the power fails.
            await Until(() => app.Online == null && app.SelectReady, "notice of the lost server", 90);
            Check(app.Stage!.Draft!.Name == "Loner", "a server that vanishes is noticed too");
        }
        catch (Exception ex) { Check(false, ex.ToString()); }
        finally
        {
            GD.Print($"ONLINE {failures} failures");
            friend?.Close();
            app.StopSaving();
            if (server is { HasExited: false }) server.Kill();
            CharacterSave.TestFolder = null;
            folder.Delete(true);
        }
        return failures == 0;
    }

    private static Vector3 PlaceOf(GameplaySession game) => game.OtherPlayers.Single() is var other ? new Vector3(other.WorldX, other.WorldY, other.WorldZ) : default;

    private static CharacterSave Make(string name, string zone)
    {
        var draft = new CharacterDraft { Name = name, Race = RaceId.Human, Class = ClassId.Warrior, Gender = GenderId.Male, Deity = CharacterCreationRules.GetAvailableDeities(RaceId.Human, ClassId.Warrior)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        return new CharacterSave { Draft = draft, Level = 5, Zone = zone };
    }
}
