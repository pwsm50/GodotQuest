using System.Net;
using System.Text;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// What each expansion opens, which zones can be reached then, and the pages with the checkboxes. CAMP_CHECK_EXPANSIONS_ONLY=1, needs no zone.
/// With "pictures" instead of 1 it also saves pictures.
/// </summary>
internal static class ExpansionChecks
{
    internal static async Task<bool> RunAsync(Node app, Func<string, double, Task> capture)
    {
        int failures = 0;
        void Check(bool ok, string text)
        {
            GD.Print($"EXPANSIONS {(ok ? "ok  " : "FAIL")} {text}");
            if (!ok) failures++;
        }
        var folder = Directory.CreateTempSubdirectory("eq-expansions-");
        string? before = CharacterSave.TestFolder;
        CharacterSave.TestFolder = folder.FullName;
        try
        {
            Check(Expansions.Private == Expansions.Classic, "a private world begins with the classic game");
            Expansions.Private = Expansions.Luclin;
            Check(Expansions.Private == Expansions.Luclin, "and remembers what the player opened");

            await CheckWindowAsync(app, capture, Check);

            for (int open = 0; open < Expansions.Names.Length; open++)
            {
                Expansions.Set(open);
                CheckTravel(Check, open);
            }
            await CheckPageAsync(Check);
        }
        finally
        {
            Expansions.Set(Expansions.Classic);
            CharacterSave.TestFolder = before;
            folder.Delete(true);
        }
        GD.Print($"EXPANSIONS {failures} failures");
        return failures == 0;
    }

    private static async Task CheckWindowAsync(Node app, Func<string, double, Task> capture, Action<bool, string> check)
    {
        bool pictures = OS.GetEnvironment("CAMP_CHECK_EXPANSIONS_ONLY") == "pictures";
        var draft = new CharacterDraft { Name = "Somebody" };
        var menu = new MainMenuScreen(null, [new CharacterSave { Id = Guid.NewGuid().ToString("N"), Draft = draft }]);
        app.AddChild(menu);
        foreach (string? server in new[] { null, "Family" })
        {
            Expansions.Set(Expansions.Classic);
            var page = new ExpansionsPage(server);
            menu.AddChild(page);
            var rows = Enumerable.Range(0, Expansions.Names.Length).Select(i => (Button)page.FindChild($"Expansion{i}", true, false)).ToArray();
            int Ticked() => rows.Count(r => ((Label)r.FindChild("Tick", true, false)).Visible);
            if (server == null)
            {
                rows[2].EmitSignal(BaseButton.SignalName.Pressed);
                check(Expansions.Open == Expansions.Velious && Expansions.Private == Expansions.Velious && Ticked() == 3, "checking Velious opens Kunark too, and the private world keeps it");
                rows[1].EmitSignal(BaseButton.SignalName.Pressed);
                check(Expansions.Open == Expansions.Classic && Ticked() == 1, "unchecking Kunark closes Velious too");
                rows[2].EmitSignal(BaseButton.SignalName.Pressed);
            }
            else
            {
                check(rows.All(r => r.Disabled), "on a server only the host can change them");
                Expansions.Set(Expansions.Luclin);
                check(Ticked() == 4, "and the window follows the host");
            }
            if (pictures) await capture("expansions-" + (server == null ? "private" : "server"), .5);
            page.Free();
        }
        if (pictures) await capture("expansions-select", .5);
        menu.QueueFree();
    }

    /// <summary>Sunset Home belonged to EverQuest's own staff, and the Plane of War never opened.</summary>
    private static readonly HashSet<string> NoWay = ["cshome", "powar"];

    private static void CheckTravel(Action<bool, string> check, int open)
    {
        var ways = new Dictionary<string, HashSet<string>>();
        void Way(string from, string to) { if (ZoneExits.Knows(from) && ZoneExits.IsOpen(from, to)) (ways.TryGetValue(from, out var all) ? all : ways[from] = []).Add(to); }
        foreach (string zone in ZoneExits.Zones)
        {
            foreach (var exit in ZoneExits.Of(zone).Values) Way(zone, exit.To);
            foreach (var door in ZoneDoorData.Load(zone).Where(d => d.Present && d.Usable && d.To != null)) Way(zone, door.To!.Zone);
        }
        // Some lines have their target in the client's own files, which this check does not have.
        foreach (string[] row in Godot.FileAccess.GetFileAsString("res://docs/research/zone-lines/zone-lines.tsv").Split('\n').Select(l => l.Split('\t')))
            if (row.Length > 5 && row[2] == "own" && ZoneExits.Knows(row[5])) Way(row[1], row[5]);
        foreach (var boat in ZoneExits.Boats) Way(boat.Zone, boat.To.To);
        foreach (var portal in ZoneExits.Portals) Way(portal.Zone, portal.To.To);
        foreach (var spell in ZoneExits.Spells.Where(s => s.At != null && Expansions.Has(s.Era))) Way("gfaydark", spell.At!.To);
        var reached = new HashSet<string> { "gfaydark" };
        var next = new Queue<string>(reached);
        while (next.TryDequeue(out string? zone))
            foreach (string to in ways.GetValueOrDefault(zone) ?? []) if (reached.Add(to)) next.Enqueue(to);
        var wanted = ZoneExits.Zones.Where(z => ZoneExits.Era(z) <= open).ToList();
        var missed = wanted.Where(z => !reached.Contains(z) && !NoWay.Contains(z)).ToList();
        check(missed.Count == 0, $"{Expansions.Describe(open)}: {reached.Count} of {wanted.Count} zones can be reached{(missed.Count > 0 ? ", not " + string.Join(", ", missed) : "")}");
        check(reached.All(z => ZoneExits.Era(z) <= open), "and none of a later expansion");
        check(AbilityDatabase.ForClass("WIZARD").Where(a => a.Destination != null).All(a => ZoneExits.Era(a.Destination!.Zone) <= open), "nor by a wizard's spells");
    }

    private static async Task CheckPageAsync(Action<bool, string> check)
    {
        int chosen = -1;
        using var page = new HostPage(() => "{\"open\":" + chosen + "}", open => chosen = open);
        if (!page.Start(38211)) { check(false, "the settings page opens"); return; }
        using var client = new System.Net.Http.HttpClient(new System.Net.Http.SocketsHttpHandler { UseProxy = false }) { Timeout = TimeSpan.FromSeconds(10) };
        string site = page.Address.TrimEnd('/');
        async Task<(HttpStatusCode Status, string Text)> Ask(System.Net.Http.HttpMethod method, string path, string? body = null, string? origin = null, string? host = null)
        {
            using var request = new System.Net.Http.HttpRequestMessage(method, site + path);
            if (body != null) request.Content = new System.Net.Http.StringContent(body, Encoding.UTF8);
            if (origin != null) request.Headers.Add("Origin", origin);
            if (host != null) request.Headers.Host = host;
            using var answer = await client.SendAsync(request);
            return (answer.StatusCode, await answer.Content.ReadAsStringAsync());
        }
        var get = System.Net.Http.HttpMethod.Get;
        var post = System.Net.Http.HttpMethod.Post;
        check((await Ask(get, "/")).Text.Contains("checkbox"), "the settings page opens");
        check((await Ask(get, "/state")).Text == "{\"open\":-1}", "and shows what is open");
        check((await Ask(post, "/open", "2", site)) is { Status: HttpStatusCode.OK, Text: "{\"open\":2}" } && chosen == 2, "a checkbox opens an expansion");
        check((await Ask(post, "/open", "3")).Status == HttpStatusCode.Forbidden && (await Ask(post, "/open", "3", "https://example.com")).Status == HttpStatusCode.Forbidden && chosen == 2, "another site cannot");
        check((await Ask(get, "/state", host: "example.com")).Status == HttpStatusCode.Forbidden, "nor under another name");
        check((await Ask(post, "/open", "9", site)).Status == HttpStatusCode.BadRequest && (await Ask(post, "/open", "x", site)).Status == HttpStatusCode.BadRequest && chosen == 2, "nonsense is refused");
        check((await Ask(get, "/server.json")).Status == HttpStatusCode.NotFound, "and nothing else is served");
    }
}
