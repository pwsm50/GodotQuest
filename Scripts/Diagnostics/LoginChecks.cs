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
            await until(() => app.Online != null && app.Online != before && app.LoginPage == null || app.LoginPage is { Status: not ("Connecting…" or "") }, what, 30);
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
            check(!Texts().Any(t => t is Mine or "Before" or Other or "Secret") && Texts().Contains("This computer"), "before the login no server is named, and the private world is there: " + string.Join(", ", Texts()));
            await picture("login-1", .5);
            await LogIn(account, "not the password");
            check(LoginSession.Current == null && app.LoginPage!.Status.Contains("not right"), "a wrong password is refused: " + app.LoginPage!.Status);
            await LogIn(account, password);
            check(LoginSession.Current is { } session && session.Account == account, "the password from before still counts " + app.LoginPage!.Status);
            await until(() => Texts().Contains(Mine) && Texts().Contains("0 playing"), "the list", 15);
            check(!Texts().Any(t => t is Other or "Secret" || t.Contains("127.0.0.1")), "the list has the open server and not the hidden one: " + string.Join(", ", Texts()));
            await picture("login-2", .5);
            check((await Problem(LoginClient.TicketAsync(app, secondCertificate))).Contains("cannot get into"), "nor does the login give a ticket for that one");

            await GoTo(Mine, "the way to the first server");
            check(app.Online is { } on && on.Server.Name == Mine && on.Server.Account == account && on.Server.Common, "a click leads to the server, without another password " + app.LoginPage?.Status);
            string firstWorld = app.Online?.World ?? "";
            check(!Read(Path.Combine(KnownServer.Folder, "online.json")).Contains(LoginSession.Current!.Key), "the key of the login is not written anywhere");
            await until(() => app.Menu != null && app.LoginPage == null, "the characters on the server", 60);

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
