using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Closes the game completely and starts it again. The player's files are all that is left in between, and nothing that they chose may be
/// different. CAMP_CHECK_SELECT_ONLY=restart alone. CAMP_CHECK_ONLINE_ONLY=settings does it on a server at its end, and with
/// CAMP_CHECK_SETTINGS=restart only that. The check starts the game twice, one after the other, as programs of their own.
/// </summary>
internal static class RestartChecks
{
    private const string Part = "CAMP_CHECK_RESTART", Server = "CAMP_CHECK_RESTART_SERVER", Mark = "RESTART";
    private const int MostSeconds = 150;
    private static string Kept => Path.Combine(UserFolder.Root, "expected.json");
    internal static bool IsPart => OS.GetEnvironment(Part) != "";

    /// <param name="server">Port, password of the account and password of the server.</param>
    internal static async Task Run(CampCheckApp app, string folder, Action<bool, string> check, string server = "")
    {
        foreach (string part in new[] { "first", "second" })
        {
            var start = new ProcessStartInfo(OS.GetExecutablePath()) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            Directory.CreateDirectory(folder);
            foreach (string word in new[] { "--headless", "--log-file", Path.Combine(folder, part + ".log"), "--path", ProjectSettings.GlobalizePath("res://"), "--", "--self-test", "--zone", "gfaydark", "--cache", app.CacheForTest, "--assets", app.AssetsForTest }) start.ArgumentList.Add(word);
            foreach (string name in start.Environment.Keys.Where(k => k.StartsWith("CAMP_CHECK_")).ToList()) start.Environment.Remove(name);
            start.Environment["CAMP_CHECK_SELECT_ONLY"] = "restart";
            start.Environment[Part] = part;
            start.Environment[Server] = server;
            // The game takes the folder of a check away when it ends, but the next one needs it.
            start.Environment["CAMP_CHECK_KEEP"] = "1";
            start.Environment["CAMPCHECK_USER_FOLDER"] = folder;
            var said = new List<string>();
            using var game = Process.Start(start)!;
            void Hear(object _, DataReceivedEventArgs line)
            {
                if (line.Data == null) return;
                lock (said) said.Add(line.Data);
                Console.WriteLine($"  {part}: {line.Data}");
            }
            game.OutputDataReceived += Hear;
            game.ErrorDataReceived += Hear;
            game.BeginOutputReadLine();
            game.BeginErrorReadLine();
            for (var clock = Stopwatch.StartNew(); !game.HasExited && clock.Elapsed.TotalSeconds < MostSeconds;) await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            bool ended = game.HasExited;
            if (!ended) game.Kill(true);
            await game.WaitForExitAsync();
            List<string> wrong;
            int right;
            lock (said) (wrong, right) = (said.Where(l => l.StartsWith(Mark + " FAIL")).ToList(), said.Count(l => l.StartsWith(Mark + " ok")));
            foreach (string line in wrong) check(false, $"{part} start: {line}");
            check(ended && game.ExitCode == 0 && right > 7 && (part == "second" || File.Exists(Path.Combine(folder, "expected.json"))),
                $"the {part} start of the game went through, {right} right, {wrong.Count} wrong, {(ended ? "ended with " + game.ExitCode : "it never ended")}");
            if (!ended || wrong.Count > 0) return;
        }
    }

    /// <summary>One of the two games.</summary>
    internal static async Task<bool> Play(CampCheckApp app, Func<Task> select)
    {
        bool first = OS.GetEnvironment(Part) == "first", passed = true;
        CharacterSave.TestFolder = FloatingPanel.TestFolder = UserFolder.Root;
        void Check(bool ok, string text)
        {
            GD.Print($"{Mark} {(ok ? "ok  " : "FAIL")} {text}");
            passed &= ok;
        }
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Until(Func<bool> done, string what)
        {
            for (var clock = Stopwatch.StartNew(); !done();)
            {
                if (clock.Elapsed.TotalSeconds > 90) throw new TimeoutException(what);
                await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        try
        {
            string[] server = OS.GetEnvironment(Server).Split('|');
            bool online = server.Length == 3;
            var made = SelectChecks.Make("Again", RaceId.WoodElf, ClassId.Bard, GenderId.Female, online ? 1 : 24, "gfaydark");
            if (first && !online) made.Write(CharacterSave.DirectoryPath);
            _ = select();
            await Until(() => app.Menu != null, "the first page");
            if (online)
            {
                app.OpenLogin();
                app.LoginPage!.Use($"127.0.0.1:{server[0]}", "Again", server[1], first ? server[2] : "");
                app.LoginPage.Submit(first);
                await Until(() => app.Online != null || app.LoginPage is { Status: not "Connecting…" }, "an answer to the login");
                Check(app.Online != null, "logged in to the server " + app.LoginPage?.Status);
                await Until(() => app.LoginPage == null && app.Menu != null, "the characters on the server");
            }
            if (online && first)
            {
                app.Menu!.ShowCreation();
                app.Menu.SetDraft(made.Draft);
                await Until(() => app.SelectReady, "the set of the new character");
                Check(app.Menu.ConfirmDraftForTest(), "a new character is accepted");
            }
            else
            {
                await Until(() => app is { SelectReady: true, Menu.Select: not null }, "the character");
                app.Menu!.FindChild("EnterWorld", true, false).EmitSignal(BaseButton.SignalName.Pressed);
            }
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game");
            await Wait(.6);
            Check(app.World!.Gameplay!.Online != null == online, online ? "on the server" : "in the private world");
            var settings = new SettingsKeepChecks(app, Check);
            if (!first)
            {
                settings.Read(Kept);
                settings.Same("after closing the game and starting it again");
                return passed;
            }
            await settings.Change(Wait);
            settings.ZoomLate();
            settings.Write(Kept);
            if (!passed) return false;
            // On the way out like a player: once with the cross of the window, once with the button of the menu.
            if (online) app.World.Gameplay.Escape.ExitForTest();
            else app.GetTree().Root.PropagateNotification((int)Node.NotificationWMCloseRequest);
            await Task.Delay(-1);
        }
        catch (Exception ex) { Check(false, ex.ToString()); }
        return passed;
    }
}
