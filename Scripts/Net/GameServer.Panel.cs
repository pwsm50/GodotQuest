using System.Text.Json;
using CampCheck.Game.Characters;
using Godot;

namespace CampCheck.Net;

// What the control panel asks a server for beside the settings: who is here, all accounts, and commands with their answers.
// docs/reference/control-panel.md
internal sealed partial class GameServer
{
    /// <summary>What the command that runs right now has said, for whoever sent it from the panel.</summary>
    private static List<string>? _heard;

    /// <summary>Everything that a command answers goes through here. It stands in the server's window, and on the panel if that asked.</summary>
    private static void Print(string text)
    {
        _heard?.Add(text);
        GD.Print(text);
    }

    /// <summary>Lets the server's own thread work something out. Null when it is too busy to answer.</summary>
    private T? Ask<T>(Func<T> what) where T : class
    {
        // It may be set after nobody waits any more, so it is not disposed here.
        var done = new ManualResetEventSlim();
        T? answer = null;
        _due.Enqueue(() => { try { answer = what(); } finally { done.Set(); } });
        done.Wait(3000);
        return answer;
    }

    /// <summary>Runs one of the host's commands and returns what it said. Any thread but the server's own may call this.</summary>
    private string RunForPanel(string line) => Ask(() =>
    {
        GD.Print($"{DateTime.Now:HH:mm:ss}  Panel: {Discreet(line)}");
        _heard = [];
        try { Run(line.Trim()); return string.Join('\n', _heard); }
        finally { _heard = null; }
    }) ?? "The server is busy. It carries this out as soon as it can.";

    /// <summary>The command without the passwords in it, for the log.</summary>
    internal static string Discreet(string line)
    {
        string[] parts = line.Trim().TrimStart('/').Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.FirstOrDefault()?.ToLowerInvariant() switch
        {
            "password" => string.Join(' ', parts.Take(2)) + (parts.Length > 2 ? " ***" : ""),
            "serverpassword" or "duckdns" => parts[0] + (parts.Length > 1 ? " ***" : ""),
            _ => line.Trim(),
        };
    }

    /// <summary>Who plays, and every account with its characters.</summary>
    private string PanelState() => Ask(() =>
    {
        using var self = System.Diagnostics.Process.GetCurrentProcess();
        static DateTime? Later(DateTime until) => until > DateTime.UtcNow ? until : null;
        return JsonSerializer.Serialize(new
        {
            name = _store.Settings.Name,
            greeting = _store.Settings.Greeting,
            common = IsCommon,
            // It tells ranks and takes "on" and "off" for the page Rights.
            rights = true,
            port = _store.Settings.Port,
            protocol = Wire.Protocol,
            release = GameVersion.Number,
            up = (int)Now,
            memory = self.WorkingSet64 >> 20,
            busy = Math.Round(RoundShare),
            zones = _zones.Values.Select(z => new { name = ZoneName(z.Zone), creatures = z.Creatures }).ToList(),
            players = _guests.Values.Where(g => g.Playing).Select(g => new
            {
                name = g.Look!.Name, level = g.Look.Level, job = ((ClassId)g.Look.Class).ToString(), zone = ZoneName(g.Zone), account = g.Account!.Name,
                ping = (int)g.Peer.GetStatistic(ENetPacketPeer.PeerStatistic.RoundTripTime), frozen = IsFrozen(g), muted = IsMuted(g.Account), hidden = IsHidden(g.Character), rank = Staff.Name(RankOf(g)),
            }).ToList(),
            accounts = _store.Accounts.Select(a => new
            {
                name = a.Name, banned = a.Banned, reason = a.BanReason, muted = Later(a.MutedUntil), suspended = Later(a.SuspendedUntil), why = a.SuspendReason, debug = a.Debug, worldSettings = a.WorldSettings,
                online = _guests.Values.Any(g => g.Account == a),
                characters = _store.Of(a).Select(c => new { id = c.Id, name = c.Draft.Name, level = c.Level, job = c.Draft.Class.ToString(), zone = ZoneName(c.Zone), rank = _store.RankOf(c.Id).ToString() }).ToList(),
            }).ToList(),
        });
    }) ?? "";

    // ------------------------------------------------------------------------------------------------ characters from a backup

    /// <summary>Where the panel puts a character that it has taken out of a backup: "id.json", as the backup has it.</summary>
    internal const string PutBackFolder = "putback";

    /// <summary>Gives a character an older state. Whoever plays it is sent away. Returns why not, or null.</summary>
    private string? PutBack(Account account, string id, string text)
    {
        foreach (var g in _guests.Values.Where(g => g.Account == account).ToList())
        {
            Close(g, "The host has put your character back to how it was before.");
            // Its last save would undo that again.
            g.Character = "";
        }
        _held.Remove(account.Name);
        // A save that is being looked at right now belongs to the old story.
        _records.Remove(id);
        _vaults.Remove(account.Name);
        var hadRelic = MythicalOf(id);
        if (_store.Restore(account, id, BeforeRestore(text, hadRelic)) is { } problem) return problem;
        AfterRestore(id, hadRelic);
        return null;
    }

    /// <summary>"putback id account": the panel has laid the character from a backup into the folder. It may have been deleted since.</summary>
    private void PutBackFromFile(string arg)
    {
        string[] words = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length != 2 || !Guid.TryParseExact(words[0], "N", out _) || _store.Find(words[1]) is not { } account) { Print("The control panel uses this to put a character from a backup back."); return; }
        string file = Path.Combine(_store.Folder, PutBackFolder, words[0] + ".json");
        try
        {
            string text = File.ReadAllText(file);
            File.Delete(file);
            string name = System.Text.Json.Nodes.JsonNode.Parse(text)?["Draft"]?["Name"]?.GetValue<string>() ?? "";
            bool gone = !account.Characters.Contains(words[0]);
            if (gone && _store.Readmit(account, words[0], text, name) is { } problem || !gone && (problem = PutBack(account, words[0], text)) != null) { Print(problem); return; }
            NoteDeed(null, "puts back from a backup", account, name, gone ? "it had been deleted" : "");
            Print($"{name} of {account.Name} is as in the backup.{(gone ? " It had been deleted." : "")} What they have given to others since is still there.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException) { Print("The character could not be read: " + ex.Message); }
    }

    // ------------------------------------------------------------------------------------------------ the server's name and greeting

    private void Rename(string name)
    {
        if (name.Length is < 1 or > 40) { Print($"This server is called {_store.Settings.Name}. Use: servername <name>, at most 40 characters"); return; }
        _store.Settings.Name = Plainly(name);
        _store.SaveSettings();
        Print($"This server is now called {_store.Settings.Name}.");
    }

    private void SetGreeting(string text)
    {
        if (text.Length > 400) { Print("A greeting has at most 400 characters."); return; }
        if (text != "")
        {
            _store.Settings.Greeting = text.Equals("off", StringComparison.OrdinalIgnoreCase) ? "" : Plainly(text);
            _store.SaveSettings();
        }
        Print(_store.Settings.Greeting == "" ? "Nobody is greeted. Use: greeting <text>" : $"Whoever comes online reads: {_store.Settings.Greeting}");
    }
}

internal sealed partial class ServerStore
{
    /// <summary>Takes a deleted character back in, as a backup has it. Returns why not, or null.</summary>
    internal string? Readmit(Account account, string id, string text, string name)
    {
        if (WhyNotCharacter(account, id, name) is { } problem) return problem;
        account.Characters.Add(id);
        if (Restore(account, id, text) is { } wrong) { account.Characters.Remove(id); return wrong; }
        PutAccounts();
        return null;
    }
}
