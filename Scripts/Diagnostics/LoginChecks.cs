using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The common login, with a login server and two game servers of its own: CAMP_CHECK_ONLINE_ONLY=login.</summary>
internal static class LoginChecks
{
    private const string Mine = "First", Other = "Second";

    /// <summary>One more program of this check, and what it has said.</summary>
    private sealed class Helper : IDisposable
    {
        private readonly Process _process;
        private readonly List<string> _said = [];

        internal Helper(string name, string folder, params string[] words)
        {
            var start = new ProcessStartInfo(OS.GetExecutablePath()) { RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            foreach (string word in new[] { "--headless", "--log-file", Path.Combine(folder, name + ".log"), "--path", ProjectSettings.GlobalizePath("res://"), "--" }.Concat(words)) start.ArgumentList.Add(word);
            foreach (string key in start.Environment.Keys.Where(k => k.StartsWith("CAMP_CHECK_")).ToList()) start.Environment.Remove(key);
            start.Environment["CAMP_CHECK_LOCAL_SERVER"] = "1";
            start.Environment["CAMPCHECK_USER_FOLDER"] = Path.Combine(folder, name + "-user");
            _process = Process.Start(start)!;
            void Hear(object _, DataReceivedEventArgs line)
            {
                if (line.Data == null) return;
                lock (_said) _said.Add(line.Data);
                Console.WriteLine($"  {name}: {line.Data}");
            }
            _process.OutputDataReceived += Hear;
            _process.ErrorDataReceived += Hear;
            _process.BeginOutputReadLine();
            _process.BeginErrorReadLine();
        }

        internal void Tell(string line) => _process.StandardInput.WriteLine(line);
        internal string? After(string text) { lock (_said) return _said.LastOrDefault(l => l.Contains(text)) is { } line ? line[(line.IndexOf(text) + text.Length)..].Trim() : null; }
        internal long Memory { get { _process.Refresh(); return _process.WorkingSet64 >> 20; } }

        public void Dispose()
        {
            if (!_process.HasExited) { Tell("stop"); if (!_process.WaitForExit(8000)) _process.Kill(); }
            _process.Dispose();
        }
    }

    internal static async Task RunAsync(CampCheckApp app, string folder, string files, int port, string password, string account, string stranger, Action<string> tell, Func<string, bool> said, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<string, double, Task> picture)
    {
        static int Free() { using var probe = new System.Net.Sockets.UdpClient(0); return ((System.Net.IPEndPoint)probe.Client.LocalEndPoint!).Port; }
        static string Read(string file) { for (int i = 0; ; i++) try { return File.ReadAllText(file); } catch (IOException) when (i < 40) { System.Threading.Thread.Sleep(25); } }
        async Task<string> Problem(Task task) { try { await task; return ""; } catch (OnlineException ex) { return ex.Message; } }
        List<Label> Labels() => app.LoginPage!.FindChild("Servers", true, false).FindChildren("*", "Label", true, false).OfType<Label>().ToList();
        List<string> Texts() => Labels().Select(l => l.Text).ToList();
        void Press(string text) => app.LoginPage!.FindChildren("*", "Button", true, false).OfType<Button>().First(b => b.Text == text && b.Visible).EmitSignal(BaseButton.SignalName.Pressed);
        Button Button(string name) => (Button)app.LoginPage!.FindChild(name, true, false);
        LineEdit Field(string hint) => app.LoginPage!.FindChildren("*", "LineEdit", true, false).OfType<LineEdit>().First(e => e.PlaceholderText.StartsWith(hint));
        void Click(string name) => Labels().First(l => l.Text == name).GetParent<Button>().EmitSignal(BaseButton.SignalName.Pressed);
        async Task Reopen()
        {
            if (app.LoginPage != null) Press("Back");
            await until(() => app.LoginPage == null, "the page to close", 5);
            app.OpenLogin();
        }
        async Task LogIn(string name, string word)
        {
            app.LoginPage!.Use("*", name, word, "");
            app.LoginPage.Submit(false);
            await until(() => LoginSession.Current != null || app.LoginPage is { Status: not "Connecting…" }, "an answer from the login", 20);
        }
        async Task GoTo(string name, string what)
        {
            var before = app.Online;
            Click(name);
            Button("Play").EmitSignal(BaseButton.SignalName.Pressed);
            await until(() => app.Online != null && app.Online != before && app.LoginPage == null || app.LoginPage is { Status: not ("Connecting…" or "") }, what, 30);
        }

        // The settings of the world belong to the host, until they let somebody change them.
        async Task Rights()
        {
            check(!app.Menu!.OffersSettings, "on a server nobody sees World Settings who has not been given that");
            int before = Game.Content.Expansions.Open, other = before == 0 ? 1 : 0;
            app.Online!.SetWorld(0, other);
            app.Online.SetWorld(1, 5000);
            await app.ToSignal(app.GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
            check(Game.Content.Expansions.Open == before && Game.Content.RecoveryRates.Current.Health != 5000, "a changed game that asks anyway changes nothing");
            tell($"worldsettings {account} on");
            await until(() => app.Menu!.OffersSettings, "the button for whom the host lets", 10);
            app.Menu!.FindChild("Expansions", true, false).EmitSignal(BaseButton.SignalName.Pressed);
            await picture("login-settings", .5);
            ((Button)app.Menu.FindChild($"Expansion{Math.Max(before, other)}", true, false)).EmitSignal(BaseButton.SignalName.Pressed);
            await until(() => Game.Content.Expansions.Open != before, "the change on the server", 10);
            check(true, "whoever has the right changes the server's settings from the game");
            app.Online.SetWorld(0, before);
            await until(() => Game.Content.Expansions.Open == before, "the change back", 10);
            tell($"worldsettings {account} off");
            await until(() => !app.Menu!.OffersSettings && app.Menu.FindChild("ExpansionsPage", true, false) == null, "the end of the right", 10);
            check(true, "without the right the button and the page go at once");
        }

        // The first page of the game, and a computer that remembers the player.
        async Task Front()
        {
            app.OpenLogin();
            await until(() => app.LoginPage != null, "the list", 5);
            Press("Log Out");
            await until(() => app.AtFront && app.LoginPage != null && app.Online == null, "the first page", 30);
            check(app.Menu == null && LoginSession.Current == null && !File.Exists(Path.Combine(KnownServer.Folder, KeptLogin.FileName)), "logging out leads to the first page, and nobody is remembered who did not ask for it");
            var remember = (CheckBox)app.LoginPage!.FindChild("RememberMe", true, false);
            remember.ButtonPressed = true;
            await LogIn(account, password);
            await until(() => Texts().Contains("0 playing"), "the list", 15);
            string saved = Path.Combine(KnownServer.Folder, KeptLogin.FileName);
            check(File.Exists(saved) && !Read(saved).Contains(password) && KeptLogin.Read()?.Key == LoginSession.Current!.Key, "a remembered login is kept without the password");
            await picture("login-front-list", .5);
            Press("Log Out");
            check(Field("3 to 20").Text == account && Field("At least 8").Text != "" && remember.ButtonPressed, "the next time the name and password are filled in");
            await picture("login-front", .5);
            app.LoginPage.Submit(false);
            await until(() => LoginSession.Current != null || app.LoginPage.Status is not ("Connecting…" or ""), "the remembered login", 20);
            check(LoginSession.Current?.Account == account, "Log In is enough then " + app.LoginPage.Status);
            await until(() => Texts().Contains(Mine), "the list", 15);
            await GoTo(Mine, "the way from the first page to the server");
            await until(() => app.Menu != null && !app.AtFront, "the characters on the server", 60);
            check(app.Online?.Server.Name == Mine && LoginPlace.Read() != null, "Play leads from the first page to the characters of the server");
            // Whoever is not remembered any more has nothing left on the disk.
            app.OpenLogin();
            Press("Log Out");
            await until(() => app.AtFront && app.LoginPage != null, "the first page", 30);
            ((CheckBox)app.LoginPage!.FindChild("RememberMe", true, false)).ButtonPressed = false;
            app.LoginPage.Submit(false);
            await until(() => LoginSession.Current != null, "the login", 20);
            await until(() => !File.Exists(saved) && Texts().Contains(Mine), "the forgotten login", 10);
            check(KeptLogin.Read() == null, "without the mark the computer forgets it");
            await GoTo(Mine, "the server");
            await until(() => app.Menu != null && !app.AtFront, "the characters on the server", 60);
        }

        int loginPort = Free(), secondPort = Free(), newPort = Free();
        string loginFiles = Path.Combine(folder, "login"), secondFiles = Path.Combine(folder, "second"), newFiles = Path.Combine(folder, "login-new"), place = Path.Combine(folder, "login.json");
        Directory.CreateDirectory(loginFiles);
        // The accounts from before, with their passwords.
        File.Copy(Path.Combine(files, "accounts.json"), Path.Combine(loginFiles, "import.json"));
        Helper? login = null, second = null, moved = null;
        try
        {
            tell("servername " + Mine);
            login = new("login", folder, "--login-server", "--server-data", loginFiles, "--port", loginPort.ToString());
            second = new("second", folder, "--server", "--server-data", secondFiles, "--port", secondPort.ToString(), "--cache", app.CacheForTest, "--assets", app.AssetsForTest);
            await until(() => login.After("believe this login with: loginkey ") != null && second.After("Type help for commands") != null, "the servers' start", 60);
            check(!File.Exists(Path.Combine(loginFiles, "import.json")) && Read(Path.Combine(loginFiles, "accounts.json")).Contains(account), "the login takes over the accounts of a game server");
            string key = login.After("believe this login with: loginkey ")!, firstPrint = Ticket.Fingerprint(Read(Path.Combine(files, "server.crt"))), secondCertificate = Read(Path.Combine(secondFiles, "server.crt")), secondPrint = Ticket.Fingerprint(secondCertificate);
            tell("loginkey " + key);
            second.Tell("servername " + Other);
            second.Tell("loginkey " + key);
            await until(() => said("Fingerprint of this server: " + firstPrint) && second.After("Fingerprint of this server: ") == secondPrint, "the servers' fingerprints", 10);
            check(true, "a game server names the fingerprint that its certificate has");
            login.Tell($"servers add main 127.0.0.1:{port} {firstPrint} Before");
            login.Tell($"servers add beta 127.0.0.1:{secondPort} {secondPrint} Secret");
            login.Tell("hidden main off");
            File.WriteAllText(place, JsonSerializer.Serialize(new LoginPlace { Address = $"localhost:{loginPort}", Certificate = Read(Path.Combine(loginFiles, "server.crt")) }));
            System.Environment.SetEnvironmentVariable("CAMP_CHECK_LOGIN_FILE", place);
            app.LogOut();
            await until(() => app.Online == null && app.SelectReady, "this computer's characters", 60);
            // What this computer knows from before belongs to servers that have joined the login since.
            File.Delete(Path.Combine(KnownServer.Folder, "online.json"));

            app.OpenLogin();
            check(!Labels().Any(l => l.IsVisibleInTree()) && !Button("ThisComputer").IsVisibleInTree() && !Button("AnotherServer").IsVisibleInTree() && Field("3 to 20").IsVisibleInTree() && !Button("Play").IsVisibleInTree(), "the login comes first, without a list, the private world or other servers");
            await picture("login-1", 2.5);
            var red = app.LoginPage!.FindChild("Notice", true, false).GetChild<Label>(0);
            check(red.Text == string.Join("\n", TitleArt.Notice) && app.LoginPage.GetGlobalRect().Grow(1).Encloses(red.GetGlobalRect()) && red.Size.Y >= red.GetMinimumSize().Y, "the notice about Daybreak and money is all on the screen");
            Rect2 Place(string text) => app.LoginPage!.FindChildren("*", "BaseButton", true, false).OfType<BaseButton>().First(b => b.IsVisibleInTree() && b.Get("text").AsString() == text).GetGlobalRect();
            var (window, back, link, logs, makes) = (((Control)red.GetParent().GetParent()).FindChildren("*", "Panel", true, false).OfType<Panel>().First().GetGlobalRect(), Place("Back"), Place("Anti-Cheat Measures"), Place("Log In"), Place("Create Account"));
            check(Mathf.Abs((logs.Position.X + makes.End.X) / 2 - window.GetCenter().X) < 2 && back.End.Y < logs.Position.Y && link.Position.Y > logs.End.Y && window.Encloses(link) && window.Encloses(back), "Log In and Create Account are in the middle, Back above them, the anti-cheat link below");
            OnlinePage.SideDoors = true;
            Press("Back");
            await until(() => app.LoginPage == null, "the page to close", 5);
            app.OpenLogin();
            check(Button("ThisComputer").IsVisibleInTree() && Button("AnotherServer").IsVisibleInTree(), "play.cmd -Private offers both");
            await picture("login-private", .5);
            Button("AnotherServer").EmitSignal(BaseButton.SignalName.Pressed);
            check(Field("Name or number").IsVisibleInTree(), "an address can still be typed");
            await picture("login-other", .5);
            Press("Back");
            check(!Field("Name or number").IsVisibleInTree() && app.LoginPage != null, "and from there it goes back to the login");
            await LogIn(account, "not the password");
            check(LoginSession.Current == null && app.LoginPage!.Status.Contains("not right"), "a wrong password is refused: " + app.LoginPage!.Status);
            await LogIn(account, password);
            check(LoginSession.Current is { } session && session.Account == account, "the password from before still counts " + app.LoginPage!.Status);
            await until(() => Texts().Contains(Mine) && Texts().Contains("0 playing"), "the list", 15);
            check(!Texts().Any(t => t is Other or "Secret" || t.Contains("127.0.0.1")), "the list has the open server and not the hidden one: " + string.Join(", ", Texts()));
            await picture("login-2", .5);
            check((await Problem(LoginClient.TicketAsync(app, secondCertificate))).Contains("cannot get into"), "nor does the login give a ticket for that one");

            await GoTo(Mine, "the way to the first server");
            check(app.Online is { } on && on.Server.Name == Mine && on.Server.Account == account && on.Server.Common, "Play leads to the server, without another password " + app.LoginPage?.Status);
            string firstWorld = app.Online?.World ?? "";
            check(!Read(Path.Combine(KnownServer.Folder, "online.json")).Contains(LoginSession.Current!.Key), "the key of the login is not written anywhere");
            await until(() => app.Menu != null && app.LoginPage == null, "the characters on the server", 60);
            await Rights();
            await Front();

            login.Tell($"allow beta {account}");
            await until(() => login.After("beta: Secret")?.Contains(account) == true, "the permission", 5);
            app.OpenLogin();
            await until(() => Texts().Contains(Other), "the hidden server for the chosen account", 15);
            check(true, "a chosen account sees the hidden server");
            await picture("login-3", .5);
            await GoTo(Other, "the way to the hidden server");
            check(app.Online is { } there && there.Server.Name == Other && there.World != firstWorld && there.Characters().Count == 0, "and gets in, to characters of its own " + app.LoginPage?.Status);
            check(!Read(Path.Combine(secondFiles, "accounts.json")).Contains("\"Hash\": \"A") && JsonSerializer.Deserialize<List<Account>>(Read(Path.Combine(secondFiles, "accounts.json")))!.Single() is { Hash: "", Salt: "", Central.Length: 32 }, "that server has the account and no password");
            var old = new LoginForm("127.0.0.1", secondPort, account, password, "", false);
            var signed = LoginSession.Current;
            LoginSession.Current = null;
            check((await Problem(OnlineClient.LogInAsync(app, old))).Contains("Log in first"), "without the login nobody gets in");
            LoginSession.Current = signed;

            login.Tell($"forget beta {account}");
            await until(() => login.After("beta: Secret")?.Contains("nobody") == true, "the end of the permission", 5);
            check((await Problem(OnlineClient.LogInAsync(app, old))).Contains("cannot get into"), "whoever is taken off the list does not get in again, even with the address");
            app.LogOut();
            await until(() => app.Online == null && app.SelectReady, "this computer's characters", 60);
            app.OpenLogin();
            await until(() => LoginSession.Current?.Servers.Count == 1 && Texts().Contains(Mine), "the shorter list", 15);
            check(!Texts().Any(t => t is Other or "Secret"), "and does not see it any more: " + string.Join(", ", Texts()));

            // Tickets.
            using (var signer = ECDsa.Create(ECCurve.NamedCurves.nistP256))
            {
                string good = await LoginClient.TicketAsync(app, Read(Path.Combine(files, "server.crt")));
                var used = new Dictionary<string, long>();
                string Try(string ticket, string print, string by) => Ticket.Read(ticket, by, print, used).Problem ?? "";
                check(Try(good, secondPrint, key) != "", "a ticket for one server is worth nothing at another");
                check(Try("x" + good, firstPrint, key) != "" && Try(good[..^8] + "AAAAAAA=", firstPrint, key) != "" && Try("", firstPrint, key) != "" && Try("a.b.c", firstPrint, key) != "", "nor is a changed one");
                check(Try(Ticket.Write(signer, account, "id", firstPrint), firstPrint, key) != "", "nor one that somebody else has signed");
                check(Try(good, firstPrint, key) == "" && Try(good, firstPrint, key) != "", "a real one counts, and only once");
            }

            // The page where players change their password.
            check((await LoginClient.ChangePasswordAsync(app, "wrong words", "another good one"))?.Contains("old password") == true, "a new password needs the old one");
            check(await LoginClient.ChangePasswordAsync(app, password, "another good one") == null, "a password can be changed for all servers");
            check(await Problem(LoginClient.RefreshAsync(app)) == "", "and the player stays logged in");
            LoginSession.Current = null;
            check((await Problem(LoginClient.SignInAsync(app, account, password, false))).Contains("not right"), "the old one is worth nothing any more");
            check(await Problem(LoginClient.SignInAsync(app, "Newcomer", password, true)) == "" && LoginSession.Current?.Account == "Newcomer", "somebody new makes an account");
            check((await Problem(LoginClient.SignInAsync(app, "newcomer", password, true))).Contains("taken"), "a name is there once");

            // One ban for all servers.
            check(await Problem(LoginClient.SignInAsync(app, stranger, password, false)) == "", "the second account logs in");
            login.Tell($"ban {stranger} Too loud.");
            await until(() => login.After($"{stranger} cannot log in to any server") != null, "the ban", 5);
            check((await Problem(LoginClient.RefreshAsync(app))).Contains("log in again") && LoginSession.Current == null, "a ban ends the login");
            check((await Problem(LoginClient.SignInAsync(app, stranger, password, false))).Contains("Too loud."), "and says why");
            GD.Print($"ONLINE      the login server takes {login.Memory} MB");

            // The login moves to another computer, with everything.
            check(await Problem(LoginClient.SignInAsync(app, account, "another good one", false)) == "", "the player logs in with the new password");

            // Guesses, and noise in every kind of message.
            string last = "";
            for (int i = 0; i < 6; i++) last = await Problem(LoginClient.SignInAsync(app, "Nobody9", $"guess number {i}", false));
            check(last.Contains("Too many wrong tries"), "guessing gets slower and slower: " + last);
            var random = new Random(5);
            for (int round = 0; round < 3; round++)
            {
                var raiders = Enumerable.Range(0, 12).Select(_ => new AttackChecks.Raider(loginPort)).ToList();
                async Task Run(Func<bool> done, double seconds)
                {
                    for (var clock = Stopwatch.StartNew(); clock.Elapsed.TotalSeconds < seconds && !done();) { await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame); foreach (var r in raiders) r.Pump(); }
                }
                await Run(() => raiders.All(r => r.In), 8);
                foreach (var (raider, n) in raiders.Select((r, n) => (r, n)))
                {
                    if (n % 4 != 0) raider.Greet();
                    for (int i = 0; i < 12; i++)
                    {
                        byte[] noise = new byte[random.Next(1, i == 5 ? 4000 : 200)];
                        random.NextBytes(noise);
                        noise[0] = (byte)random.Next(0, 13);
                        if (i % 3 == 0) raider.Say((Msg)noise[0], w => { w.Write("Paula"); w.Write(new string('x', random.Next(0, 90))); w.Write(true); });
                        else raider.Say(noise);
                    }
                }
                await Run(() => false, 1);
                foreach (var raider in raiders) if (!raider.Out) raider.Vanish();
            }
            check(await Problem(LoginClient.RefreshAsync(app)) == "" && login.After("went wrong in the login server") == null, "noise breaks nothing, and somebody honest gets through");
            login.Tell("load");

            login.Tell("backup");
            await until(() => login.After("Backup: ") != null, "the backup", 10);
            System.IO.Compression.ZipFile.ExtractToDirectory(login.After("Backup: ")!, newFiles);
            moved = new("moved", folder, "--login-server", "--server-data", newFiles, "--port", newPort.ToString());
            await until(() => moved.After("believe this login with: loginkey ") != null, "the new login server", 60);
            check(moved.After("believe this login with: loginkey ") == key, "a backup makes the same login somewhere else");
            login.Tell($"moved localhost:{newPort}");
            await until(() => login.After("Games are sent to ") != null, "the move", 5);
            check(await Problem(LoginClient.RefreshAsync(app)) == "" && LoginPlace.Read()!.Address == $"localhost:{newPort}", "games follow it and stay logged in");
            login.Dispose();
            login = null;
            await Reopen();
            await until(() => Texts().Contains(Mine), "the list from the new place", 15);
            await GoTo(Mine, "the way to the first server");
            check(app.Online?.Server.Name == Mine, "the game servers believe it too " + app.LoginPage?.Status);

            // Nobody can log in, but whoever plays goes on, and so does the private world.
            moved.Dispose();
            moved = null;
            check((await Problem(LoginClient.RefreshAsync(app))).Contains("does not answer") && app.Online is { Connected: true }, "without the login server whoever plays goes on");
            app.LogOut();
            await until(() => app.Online == null && app.SelectReady, "this computer's characters", 60);
            check(app.Menu!.Select != null, "and the private world is there");
        }
        finally
        {
            System.Environment.SetEnvironmentVariable("CAMP_CHECK_LOGIN_FILE", null);
            LoginSession.Current = null;
            foreach (var helper in new[] { login, second, moved }) helper?.Dispose();
        }
    }
}
