using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The servers that players pick by name. A part of the online checks: CAMP_CHECK_ONLINE_ONLY=servers.</summary>
internal static class ServerListChecks
{
    internal static async Task RunAsync(CampCheckApp app, int port, string password, string account, Action<string> tell, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<string, double, Task> picture)
    {
        string here = $"127.0.0.1:{port}", there = $"localhost:{port}";
        List<string> Texts() => app.LoginPage!.FindChild("Servers", true, false).FindChildren("*", "Label", true, false).OfType<Label>().Select(l => l.Text).ToList();
        LineEdit Field(string hint) => app.LoginPage!.FindChildren("*", "LineEdit", true, false).OfType<LineEdit>().First(e => e.PlaceholderText.StartsWith(hint));
        async Task Reopen() { app.LoginPage?.FindChildren("*", "Button", true, false).OfType<Button>().First(b => b.Text == "Back").EmitSignal(BaseButton.SignalName.Pressed); await until(() => app.LoginPage == null, "the page to close", 5); app.OpenLogin(); }
        // Real clicks, in case something lies in front of the row.
        async Task Click(string name)
        {
            await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            var row = app.LoginPage!.FindChildren("*", "Label", true, false).OfType<Label>().First(l => l.Text == name).GetParent<Button>();
            var at = row.GetGlobalTransformWithCanvas() * (row.Size / 2);
            foreach (bool down in new[] { true, false }) row.GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = down, Position = at, GlobalPosition = at }, true);
        }
        void Kept(string file) { if (File.Exists(Path.Combine(KnownServer.Folder, file))) File.Delete(Path.Combine(KnownServer.Folder, file)); }

        string list = Path.Combine(KnownServer.Folder, "servers.txt"), online = Path.Combine(KnownServer.Folder, "online.json");
        System.Environment.SetEnvironmentVariable("CAMP_CHECK_SERVERS_FILE", list);
        try
        {
            app.LogOut();
            await until(() => app.Online == null && app.SelectReady, "this computer's characters", 60);

            // A player who has never been anywhere.
            string known = File.ReadAllText(online);
            Kept("online.json"); Kept("server-list.json");
            File.WriteAllText(list, $"# The servers\n{here} = Freeport\nnot an address = Nowhere\n");
            app.OpenLogin();
            check(Texts().Contains("Freeport") && !Texts().Any(t => t.Contains("127.0.0.1") || t == "Nowhere"), "a server of the list has its name and shows no address: " + string.Join(", ", Texts()));
            check(!Field("Name or number").Visible && app.LoginPage!.Status.StartsWith("Welcome"), "whoever is new only has to choose an account");
            await until(() => Texts().Any(t => t == "0 playing"), "the count of a server without an account", 10);
            check(!KnownServer.Read().Any(), "looking at a server does not make it a known one");
            check(Texts().Contains("EverQuest"), "the server's own name takes the place of the one in the file");
            await picture("servers-new", .5);
            tell("servername Luclin");
            await Reopen();
            await until(() => Texts().Contains("Luclin"), "the name that the host has changed", 10);
            check(true, "a new name from the host is in the list");
            await Click("Another Server");
            check(Field("Name or number").Visible && Field("Name or number").Text == "", "an address can still be typed");
            await picture("servers-other", .5);
            await Click("Luclin");
            check(!Field("Name or number").Visible && Field("Name or number").Text == here, "a click chooses a server");

            // Somebody's own server may not change what is offered.
            ServerList.Learn("somewhere.example", ["bad.example"]);
            ServerList.Learn(here, ["bad address", "../x", ""]);
            check(ServerList.Read().SequenceEqual([here]), "a server that is not in the list cannot change it, nor can nonsense");
            tell($"servers add {there} Luclin");
            await Reopen();
            await until(() => app.LoginPage!.FindChild("Servers", true, false) != null && Texts().Any(t => t == "0 playing"), "the answer", 10);
            check(ServerList.Read().SequenceEqual([here]), "nor can one that has not proved who it is");

            // The server has moved. The old address still answers and says so.
            File.WriteAllText(online, known);
            string zones = Path.Combine(KnownServer.Folder, "online", $"127.0.0.1_{port}", "zones"), moved = zones.Replace("127.0.0.1", "localhost");
            Directory.CreateDirectory(zones);
            File.WriteAllText(Path.Combine(zones, "mark.txt"), "seen");
            await Reopen();
            await until(() => ServerList.Read().SequenceEqual([there]), "word of the new address", 10);
            check(true, "a known server passes on where the servers are now");
            await until(() => Texts().Count(t => t.StartsWith(account) && t.Contains("0 playing")) == 2, "the account at the new address", 10);
            app.LoginPage!.Use(there, account, password, "");
            app.LoginPage.Submit(false);
            await until(() => app.Online != null, "the login at the new address", 30);
            check(app.Online!.Server.Name == "Luclin" && KnownServer.Read().All(s => s.Where != here) && KnownServer.Read()[0].Where == there, "the server is known only at its new address");
            check(File.Exists(Path.Combine(moved, "mark.txt")) && !Directory.Exists(zones), "what was seen on it has come along");
            await until(() => app.LoginPage == null && app.Menu != null, "the characters on the server", 60);
            app.OpenLogin();
            await until(() => Texts().Any(t => t.Contains("playing") && t.EndsWith("here now")), "the row of the server where the player is", 10);
            await picture("servers-here", .5);

            // A newer game comes with another list.
            File.WriteAllText(list, $"{here} = Freeport\n{there} = Qeynos\n");
            check(ServerList.Read().SequenceEqual([here, there]), "the list of a newer game replaces what servers have passed on");
            tell("servers off");
        }
        finally { System.Environment.SetEnvironmentVariable("CAMP_CHECK_SERVERS_FILE", null); }
    }
}
