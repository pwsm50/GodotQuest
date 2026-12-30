using System.Text.Json.Nodes;

namespace CampCheck.Panel;

/// <summary>What the panel knows. It asks the server on its own, as long as somebody looks, so that the page never waits.</summary>
internal sealed class Desk : IDisposable
{
    private static readonly HashSet<string> Verbs = ["page", "history", "command", "character", "people", "cancel", "start", "stop", "restart", "reboot", "backup", "restore", "reset", "update"];
    private const int LinesKept = 3000;
    private readonly Lock _lock = new();
    private readonly CancellationTokenSource _end = new();
    private readonly SemaphoreSlim _turn = new(1);
    private readonly Builder _builder;
    private readonly Shelf _shelf;
    private readonly List<(long Number, long Time, string Text)> _log = [];
    private readonly string? _nearby = Environment.GetEnvironmentVariable("EQ_PANEL_LOCAL");
    private Fleet? _fleet;
    private Machine? _machine;
    private string _id = Fleet.First, _buildFor = "";
    private JsonObject? _servers, _login;
    private DateTime _loginAsked;
    private readonly Dictionary<string, DateTime> _offered = [];
    private JsonObject? _look, _host;
    private object? _credit;
    private string _power = "", _problem = "", _cursor = "";
    private long _lines;
    private DateTime _seen = DateTime.UtcNow, _asked, _powerAsked, _creditAsked, _serversAsked, _lookAt, _hostAt;
    private CancellationTokenSource? _build;
    private (string Text, bool Busy, bool? Good) _building = ("", false, null);
    /// <summary>Who still plays while a finished release waits, and how the host wants to go on without waiting.</summary>
    private string[]? _waitingFor;
    private JsonObject? _goOn;

    internal Desk(Builder builder, Shelf shelf)
    {
        (_builder, _shelf) = (builder, shelf);
        Connect();
        _ = Task.Run(WatchAsync);
    }

    /// <summary>Nobody has looked for a while, and nothing is being built.</summary>
    internal bool IsLeft => DateTime.UtcNow - _seen > TimeSpan.FromSeconds(90) && !_building.Busy;

    internal bool IsBuilding => _building.Busy;

    private void Connect()
    {
        _fleet?.Dispose();
        _fleet = _nearby?.Split('|') is [var script, var uploads] ? new NearbyFleet(script, uploads) : Keys.Read() is { } key ? new HostedFleet(key.Id, key.Secret) : null;
        (_credit, _servers, _login) = (null, null, null);
        _creditAsked = _serversAsked = _loginAsked = default;
        Turn(Keys.Chosen);
    }

    /// <summary>From here on everything is about this server.</summary>
    private void Turn(string id)
    {
        lock (_lock)
        {
            _id = id;
            _machine = _fleet?.Of(id);
            (_look, _host, _power, _problem, _cursor) = (null, null, "", "", "");
            _log.Clear();
        }
        _powerAsked = _asked = default;
    }

    internal void Choose(string id)
    {
        if (_servers?["servers"]?.AsArray().Any(s => s!["id"]!.GetValue<string>() == id) != true) throw new Problem("That server is gone.");
        Keys.Chosen = id;
        Turn(id);
    }

    private Fleet All => _fleet ?? throw new Problem("The panel has no key yet.");

    /// <summary>The machine for an order. The page says which server it showed, so that an order never reaches another one, not even from a second window.</summary>
    private Machine For(string server)
    {
        lock (_lock)
        {
            _ = All;
            return server == _id ? _machine! : throw new Problem("Another server was chosen meanwhile, so nothing was done. Try again.");
        }
    }

    private async Task ListAsync()
    {
        var fleet = All;
        bool moving = _servers?["servers"]?.AsArray().Any(s => s!["state"]?.GetValue<string>() is not ("on" or "off" or "failed")) == true;
        if (DateTime.UtcNow - _serversAsked < TimeSpan.FromSeconds(moving ? 5 : 60)) return;
        _serversAsked = DateTime.UtcNow;
        var found = await fleet.ListAsync(_end.Token);
        if (fleet != _fleet) return;
        lock (_lock) _servers = found;
        // It was removed, perhaps from another computer.
        if (found["servers"]?.AsArray() is { Count: > 0 } all && all.All(s => s!["id"]!.GetValue<string>() != _id)) Choose(all[0]!["id"]!.GetValue<string>());
    }

    // ------------------------------------------------------------------------------------------------ the common login

    /// <summary>The server whose machine has the login, whichever server the page shows.</summary>
    private string Home => Servers.FirstOrDefault(s => s["login"]?.GetValue<bool>() == true)?["id"]!.GetValue<string>() ?? Fleet.First;

    private async Task LoginAsync()
    {
        if (DateTime.UtcNow - _loginAsked < TimeSpan.FromSeconds(20)) return;
        _loginAsked = DateTime.UtcNow;
        var fleet = All;
        JsonObject? found = null;
        if (StateOf(Home) == "on")
            // A machine from before the login does not know the order.
            try { found = (await fleet.Of(Home).AskAsync("login", null, _end.Token))["login"]?.DeepClone() as JsonObject; } catch (Problem) { }
        if (fleet != _fleet) return;
        lock (_lock) _login = found;
        if (found != null) await OfferAsync(fleet, found);
    }

    private IEnumerable<JsonNode> Servers => _servers?["servers"]?.AsArray().Select(s => s!) ?? [];
    private string? StateOf(string id) => Servers.FirstOrDefault(s => s["id"]!.GetValue<string>() == id)?["state"]?.GetValue<string>();

    /// <summary>Keeps the players' list as the servers are: new ones come in, hidden at first, and removed ones go.</summary>
    private async Task OfferAsync(Fleet fleet, JsonObject login)
    {
        static string Text(JsonNode? of, string what) => of?[what]?.GetValue<string>() ?? "";
        static string Tidy(string name) => string.Join(' ', name.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var list = login["servers"]!.AsArray();
        // Only what was removed here goes. A server that somebody runs at home is not Amazon's to know.
        var gone = (_servers?["removed"] as JsonArray ?? []).Select(r => Text(r, "id")).Where(id => id != "" && StateOf(id) == null).Distinct().Where(id => list.Any(l => Text(l, "id") == id));
        foreach (string id in gone.ToList()) await CommandAsync(fleet, $"servers remove {id}");
        foreach (var server in Servers.Where(s => Text(s, "state") == "on" && Text(s, "address") != "").ToList())
        {
            string id = Text(server, "id"), address = Text(server, "address");
            var entry = list.FirstOrDefault(l => Text(l, "id") == id);
            string name = Tidy(id == _id && _look?["panel"] is { } shown ? Text(shown, "name") : entry == null ? Text(server, "name") : Text(entry, "name"));
            if (entry != null && Text(entry, "address").Split(':')[0] == address && (name == "" || name == Text(entry, "name"))) continue;
            // One that is not ready for it is asked again later, not all the time.
            if (_offered.TryGetValue(id, out var before) && DateTime.UtcNow - before < TimeSpan.FromMinutes(2)) continue;
            _offered[id] = DateTime.UtcNow;
            try
            {
                var machine = fleet.Of(id);
                string said = Text(await machine.AskAsync("command", new JsonObject { ["line"] = "loginkey" }, _end.Token), "said");
                if (said.Contains("accounts of its own")) said = Text(await machine.AskAsync("command", new JsonObject { ["line"] = "loginkey " + Text(login, "key") }, _end.Token), "said");
                string print = said.Split("Fingerprint of this server:") is [_, var rest] ? rest.Trim().Split('\n')[0].Trim() : "";
                if (print != "") await CommandAsync(fleet, $"servers add {id} {address} {print.Replace(" ", "")} {(name == "" ? id : name)}");
            }
            catch (Problem) { }
        }
    }

    private async Task<string> CommandAsync(Fleet fleet, string line)
    {
        var answer = await fleet.Of(Home).AskAsync("login", new JsonObject { ["line"] = line }, _end.Token);
        lock (_lock) if (fleet == _fleet) (_login, _loginAsked) = (answer["login"]?.DeepClone() as JsonObject, DateTime.UtcNow);
        return answer["said"]?.GetValue<string>() ?? "";
    }

    internal async Task<string> LoginAsync(string line)
    {
        var fleet = All;
        string said = await CommandAsync(fleet, line);
        // A ban at the login lets nobody in any more, but whoever is playing would stay.
        if (line.Split(' ', StringSplitOptions.RemoveEmptyEntries) is ["ban", var name, ..])
            await Task.WhenAll(Servers.Where(s => s["state"]?.GetValue<string>() == "on").Select(async s =>
            {
                try { await fleet.Of(s["id"]!.GetValue<string>()).AskAsync("command", new JsonObject { ["line"] = "kick " + name }, _end.Token); } catch (Problem) { }
            }));
        return said;
    }

    /// <summary>"create" with an id, a name and perhaps "from", or "remove" with the id twice.</summary>
    internal async Task FleetAsync(JsonNode? order, CancellationToken stop)
    {
        if (order is not JsonObject what || what["verb"]?.GetValue<string>() is not ("create" or "remove")) throw new Problem("There is no such order.");
        if (_building.Busy && what["id"]?.GetValue<string>() == _buildFor) throw new Problem("A release for that server is being made. Wait for it, or call it off.");
        if (what["verb"]!.GetValue<string>() == "remove" && what["id"]?.GetValue<string>() == Home && _login != null) throw new Problem("Everybody logs in through this server, also to the others. It can only be removed once the login has moved to another machine. Ask Claude for that.");
        await All.OrderAsync(what.DeepClone().AsObject(), stop);
        _serversAsked = _powerAsked = _asked = _loginAsked = default;
    }

    private async Task WatchAsync()
    {
        while (!_end.IsCancellationRequested)
        {
            await Task.Delay(250);
            var now = DateTime.UtcNow;
            bool busy = (_look?["job"]?["phase"]?.GetValue<string>() ?? "done") != "done";
            if (_machine == null || now - _seen > TimeSpan.FromSeconds(10) || now - _asked < TimeSpan.FromSeconds(busy ? 1.5 : 4)) continue;
            try { await LookAsync(); }
            catch (Problem problem) { lock (_lock) _problem = problem.Message; }
            catch (Exception ex) when (ex is not OperationCanceledException) { lock (_lock) _problem = ex.Message; }
            _asked = DateTime.UtcNow;
        }
    }

    private async Task LookAsync()
    {
        await ListAsync();
        await LoginAsync();
        if (_machine is not { } machine) return;
        if (_power != "running" || DateTime.UtcNow - _powerAsked > TimeSpan.FromSeconds(30))
        {
            string power = await machine.PowerAsync(_end.Token);
            _powerAsked = DateTime.UtcNow;
            lock (_lock) { if (machine != _machine) return; _power = power; if (power != "running") (_look, _host, _problem) = (null, null, ""); }
        }
        if (DateTime.UtcNow - _creditAsked > TimeSpan.FromHours(1))
        {
            _creditAsked = DateTime.UtcNow;
            try { _credit = await All.CreditAsync(_end.Token); } catch (Problem) { }
        }
        if (_power != "running") return;
        await _turn.WaitAsync(_end.Token);
        try
        {
            var asked = DateTime.UtcNow;
            var look = await machine.AskAsync("look", new JsonObject { ["cursor"] = _cursor }, _end.Token);
            lock (_lock)
            {
                if (machine != _machine) return;
                foreach (var line in look["log"]!.AsArray()) _log.Add((++_lines, line![0]!.GetValue<long>(), line[1]!.GetValue<string>()));
                if (_log.Count > LinesKept) _log.RemoveRange(0, _log.Count - LinesKept);
                _cursor = look["cursor"]?.GetValue<string>() ?? "";
                look.Remove("log");
                var host = look["state"];
                look.Remove("state");
                // A choice that was made meanwhile is newer than this.
                if (asked > _hostAt) _host = host?.AsObject();
                (_look, _lookAt, _problem) = (look, DateTime.UtcNow, "");
            }
        }
        finally { _turn.Release(); }
    }

    internal JsonObject State(long after)
    {
        _seen = DateTime.UtcNow;
        lock (_lock)
            return new JsonObject
            {
                ["key"] = _machine != null, ["server"] = _id, ["servers"] = _servers?.DeepClone(), ["login"] = _login?.DeepClone(), ["power"] = _power, ["problem"] = _problem, ["look"] = _look?.DeepClone(), ["age"] = _look == null ? null : (int)(DateTime.UtcNow - _lookAt).TotalSeconds,
                ["credit"] = _credit == null ? null : System.Text.Json.JsonSerializer.SerializeToNode(_credit),
                ["build"] = new JsonObject { ["text"] = _building.Text, ["busy"] = _building.Busy, ["good"] = _building.Good, ["server"] = _buildFor, ["waiting"] = _waitingFor == null ? null : new JsonArray([.. _waitingFor.Select(n => (JsonNode)n)]) },
                ["releases"] = new JsonArray([.. _shelf.All.Select(r => (JsonNode)new JsonObject { ["server"] = r.Server, ["version"] = r.Version, ["number"] = r.Number, ["protocol"] = r.Protocol, ["post"] = _shelf.PostOf(r), ["sent"] = r.Sent || r.Server != Home, ["setup"] = _shelf.PathOf(r) == null ? null : r.Setup })]),
                ["numbers"] = new JsonArray([.. ReleaseNumber.Next(LastNumber()).Select(n => (JsonNode)n)]),
                ["petitions"] = (_host?["staff"]?["petitions"] as JsonArray)?.Count ?? 0, ["cases"] = (_host?["cheating"]?["cases"] as JsonArray)?.Count ?? 0,
                ["last"] = _lines,
                ["log"] = new JsonArray([.. _log.Where(l => l.Number > after).Select(l => (JsonNode)new JsonArray(l.Number, l.Time, l.Text))]),
            };
    }

    internal async Task<JsonObject> DoAsync(string server, string verb, JsonNode? data, CancellationToken stop)
    {
        if (!Verbs.Contains(verb)) throw new Problem("There is no such order.");
        if (_building.Busy && _buildFor == server && verb is ("restart" or "stop" or "reset" or "restore" or "reboot")) throw new Problem("A release is being made. Wait for it, or call it off.");
        var machine = For(server);
        var answer = await machine.AskAsync(verb, data, stop);
        lock (_lock) if (machine == _machine && answer["job"] is { } job && _look != null) _look["job"] = job.DeepClone();
        _asked = default;
        return answer;
    }

    internal async Task<JsonObject> HostAsync(string server, string path, JsonNode? body, CancellationToken stop)
    {
        var state = (await DoAsync(server, "page", new JsonObject { ["path"] = path, ["body"] = body?.DeepClone() }, stop))["state"]!.AsObject();
        lock (_lock) if (server == _id) (_host, _hostAt) = (state, DateTime.UtcNow);
        return (JsonObject)state.DeepClone();
    }

    internal async Task<JsonObject> HostStateAsync(string server, CancellationToken stop)
    {
        _ = For(server);
        lock (_lock) if (_host != null) return (JsonObject)_host.DeepClone();
        if (_look?["service"]?.GetValue<string>() != "active") throw new Problem("The server is not running.");
        return (await DoAsync(server, "page", new JsonObject { ["path"] = "/state" }, stop))["state"]!.DeepClone().AsObject();
    }

    internal async Task SwitchAsync(string server, bool on)
    {
        await For(server).SwitchAsync(on, _end.Token);
        _powerAsked = _asked = _serversAsked = default;
    }

    internal async Task UseKeyAsync(string id, string secret)
    {
        (id, secret) = (id.Trim(), secret.Trim());
        if (id.Length is < 16 or > 128 || secret.Length is < 30 or > 128 || (id + secret).Any(char.IsWhiteSpace)) throw new Problem("That is not a whole key. Copy both parts from Amazon's page.");
        using (var test = new HostedFleet(id, secret)) if ((await test.MachinesAsync(_end.Token)).Count == 0) throw new Problem("There is no server in this Amazon account.");
        Keys.Write(id, secret);
        Connect();
    }

    internal void ForgetKey() { Keys.Forget(); Connect(); }

    // ------------------------------------------------------------------------------------------------ releases

    internal Task<Builder.News> NewsAsync(CancellationToken stop) => _builder.NewsAsync(_look?["version"]?.GetValue<string>() ?? "", stop);

    /// <summary>The highest number so far. The server is asked too, because the list on this computer can get lost.</summary>
    private ReleaseNumber? LastNumber()
    {
        ReleaseNumber? last = null;
        foreach (string? text in _shelf.All.Select(r => r.Number).Append(_look?["panel"]?["release"]?.GetValue<string>()))
            if (ReleaseNumber.Read(text) is { } number && number.After(last)) last = number;
        return last;
    }

    /// <summary>
    /// Makes the players' setup and the server from the latest code, and has the server run it. Nothing on the server or among the finished setups
    /// changes before both are built. docs/reference/releases.md
    /// </summary>
    internal void MakeRelease(string server, string wanted)
    {
        var machine = For(server);
        var number = ReleaseNumber.Read(wanted.Trim()) ?? throw new Problem("A version number looks like beta-v1.0.1, or v1.0.1 for the full game.");
        if (LastNumber() is { } newest && !number.After(newest)) throw new Problem($"{number} is not newer than {newest}, which was released already.");
        string running;
        lock (_lock)
        {
            if (_building.Busy) throw new Problem("A release is being made already.");
            running = _look?["version"]?.GetValue<string>() ?? throw new Problem("The server does not answer yet. Try again in a moment.");
            (_building, _buildFor, _goOn, _waitingFor) = (("Beginning", true, null), server, null, null);
            _build = new();
        }
        bool home = server == Home;
        var stop = _build.Token;
        _ = Task.Run(async () =>
        {
            void Say(string text) { lock (_lock) _building = (text, true, null); }
            void End(string text, bool good) { lock (_lock) (_building, _waitingFor) = ((text, false, good), null); }
            try
            {
                Shelf.Clean(Shelf.Work);
                Directory.CreateDirectory(Shelf.Work);
                var built = await _builder.BuildAsync(Shelf.Work, _shelf.Login, running, number.ToString(), Say, stop);
                Say("Sending it to the server");
                await machine.UploadAsync(built.Server, $"panel-builds/{built.Version}.tar.gz", percent => Say($"Sending it to the server: {percent}%"), stop);
                var order = await WhenNobodyPlaysAsync(machine, Say, stop);
                (order["version"], order["login"]) = (built.Version, home);
                Say("The server gets the new version");
                await machine.AskAsync("update", order, stop);
                _asked = default;
                // From here on the server does it, and calling it off is its own affair.
                string problem = await DoneAsync(machine, built.Version);
                if (problem != "") { End("There is no new release: " + problem, false); return; }
                bool needed = _shelf.All.FirstOrDefault(r => r.Server == server) is { } last && last.Protocol != built.Protocol;
                var release = new Release(server, built.Version, number.ToString(), built.Protocol, DateTime.UtcNow, Path.GetFileName(built.Setup), built.News, needed);
                try { _shelf.Add(release, built.Setup, built.Game); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { End($"The server runs the new version, but the setup could not be put into the folder dist. Press Make it again. {ex.Message}", false); return; }
                // One link for all players, and it belongs to the first server.
                string sent = home ? await SendSetupAsync(machine, release, Say, _end.Token) : "";
                End($"{number} is ready. The server runs it, and the setup for the players is in the folder." + (sent == "" ? home && await CopyPostAsync(release) ? " The post for Discord is on the clipboard." : "" : " Only the download link still gives the one before: " + sent), sent == "");
            }
            catch (OperationCanceledException) { End("The release was called off. The server runs on as before.", false); }
            catch (Exception ex) { End(ex is Problem ? ex.Message : $"{ex.GetType().Name}: {ex.Message}", false); }
            finally { Shelf.Clean(Shelf.Work); }
        });
    }

    /// <summary>Puts a setup behind the players' download link. Returns what went wrong, or nothing.</summary>
    private async Task<string> SendSetupAsync(Machine machine, Release release, Action<string> say, CancellationToken stop)
    {
        try
        {
            string file = _shelf.PathOf(release) ?? throw new Problem("the setup is not in the folder dist any more.");
            say("Sending the setup to the download link");
            await machine.UploadAsync(file, "setups/" + release.Setup, percent => say($"Sending the setup to the download link: {percent}%"), stop);
            string sum;
            await using (var data = File.OpenRead(file)) sum = Convert.ToHexStringLower(await System.Security.Cryptography.SHA256.HashDataAsync(data, stop));
            // Always last: whoever reads it finds the setup that it names.
            string note = Path.Combine(Path.GetTempPath(), $"campcheck-latest-{Guid.NewGuid():N}.json");
            try
            {
                await File.WriteAllTextAsync(note, new JsonObject
                {
                    ["setup"] = release.Setup, ["size"] = new FileInfo(file).Length, ["sha256"] = sum, ["version"] = release.Number, ["build"] = release.Version, ["protocol"] = release.Protocol,
                    ["made"] = release.Made.ToString("yyyy-MM-ddTHH:mm:ssZ"), ["needed"] = release.Needed, ["news"] = release.News,
                }.ToJsonString(), stop);
                await machine.UploadAsync(note, "setups/latest.json", _ => { }, stop);
            }
            finally { File.Delete(note); }
            _shelf.Sent(release);
            return "";
        }
        catch (Exception ex) when (ex is not OperationCanceledException) { return ex.Message; }
    }

    /// <summary>Only once the download link gives the setup, so that the post is never ahead of the file.</summary>
    private async Task<bool> CopyPostAsync(Release release)
    {
        if (!OperatingSystem.IsWindows() || _shelf.PostOf(release) == "") return false;
        string file = Path.Combine(Path.GetTempPath(), $"campcheck-post-{Guid.NewGuid():N}.txt");
        try
        {
            await File.WriteAllTextAsync(file, _shelf.PostOf(release).ReplaceLineEndings("\r\n"), _end.Token);
            // Windows keeps the clipboard for whoever has a window, so a program of its own does it.
            await Builder.RunAsync("powershell", ["-NoProfile", "-STA", "-Command", $"Set-Clipboard -Value ([IO.File]::ReadAllText('{file.Replace("'", "''")}'))"], Path.GetTempPath(), _end.Token);
            return true;
        }
        catch (Exception ex) when (ex is Problem or IOException or UnauthorizedAccessException) { return false; }
        finally { File.Delete(file); }
    }

    /// <summary>Tries once more to put the newest setup behind the download link.</summary>
    internal void SendAgain()
    {
        var release = _shelf.All.FirstOrDefault(r => r.Server == Home) ?? throw new Problem("There is no setup on this computer yet.");
        var machine = For(Home);
        lock (_lock)
        {
            if (_building.Busy) throw new Problem("A release is being made already.");
            (_building, _buildFor, _build) = (("Sending the setup to the download link", true, null), Home, new());
        }
        var stop = _build.Token;
        _ = Task.Run(async () =>
        {
            void Set(string text, bool busy, bool? good) { lock (_lock) _building = (text, busy, good); }
            try
            {
                string problem = await SendSetupAsync(machine, release, text => Set(text, true, null), stop);
                Set(problem == "" ? "The download link gives the newest setup." + (await CopyPostAsync(release) ? " The post for Discord is on the clipboard." : "") : "The download link still gives the setup from before: " + problem, false, problem == "");
            }
            catch (OperationCanceledException) { Set("Called off. The download link still gives the setup from before.", false, false); }
        });
    }

    /// <summary>Waits until everybody has left, or until the host does not want to wait any longer. Returns how the players are to be warned.</summary>
    private async Task<JsonObject> WhenNobodyPlaysAsync(Machine machine, Action<string> say, CancellationToken stop)
    {
        while (true)
        {
            stop.ThrowIfCancellationRequested();
            string[]? there = null;
            // A server that is closed has nobody, one that does not answer may have.
            try { there = await machine.AskAsync("look", null, stop) is var look && look["service"]?.GetValue<string>() is not ("active" or "activating") ? [] : look["panel"]?["players"]?.AsArray().Select(p => p!["name"]!.GetValue<string>()).ToArray(); }
            catch (Problem) { }
            lock (_lock)
            {
                if (_goOn is { } how) { _waitingFor = null; return how; }
                // Whoever comes in this very moment still gets a minute.
                if (there is []) { _waitingFor = null; return new JsonObject { ["minutes"] = 1 }; }
                _waitingFor = there ?? _waitingFor ?? [];
            }
            say("Ready. The server gets it as soon as nobody plays");
            for (int i = 0; i < 20 && _goOn == null; i++) await Task.Delay(500, stop);
        }
    }

    /// <summary>The host does not want to wait until everybody has left.</summary>
    internal void GoOn(JsonNode? how)
    {
        lock (_lock)
        {
            if (_waitingFor == null) throw new Problem("Nothing is waiting any more.");
            _goOn = new JsonObject { ["minutes"] = how?["minutes"]?.DeepClone(), ["words"] = how?["words"]?.DeepClone() };
        }
    }

    /// <summary>Returns what went wrong on the server, or nothing.</summary>
    private async Task<string> DoneAsync(Machine machine, string version)
    {
        // The longest warning is half an hour. A connection that is gone for a while changes nothing on the server.
        for (var since = System.Diagnostics.Stopwatch.StartNew(); since.Elapsed < TimeSpan.FromMinutes(50);)
        {
            await Task.Delay(3000, _end.Token);
            try
            {
                var look = await machine.AskAsync("look", null, _end.Token);
                if (look["job"] is not { } job || job["phase"]?.GetValue<string>() != "done") continue;
                return look["version"]?.GetValue<string>() == version ? "" : job["text"]?.GetValue<string>() ?? "the server kept its version.";
            }
            catch (Problem) { }
        }
        return "the server did not say whether it runs the new version.";
    }

    /// <summary>Shows the newest setup in its folder.</summary>
    internal void ShowSetup()
    {
        if (_shelf.All.Select(_shelf.PathOf).FirstOrDefault(p => p != null) is not { } file) throw new Problem("There is no setup on this computer yet.");
        if (OperatingSystem.IsWindows()) System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{file}\"").Dispose();
    }

    internal void CancelBuild() => _build?.Cancel();

    public void Dispose() { _end.Cancel(); _build?.Cancel(); _fleet?.Dispose(); }
}
