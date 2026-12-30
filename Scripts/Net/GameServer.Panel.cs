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
            port = _store.Settings.Port,
            protocol = Wire.Protocol,
            up = (int)Now,
            memory = self.WorkingSet64 >> 20,
            zones = _zones.Values.Select(z => new { name = ZoneName(z.Zone), creatures = z.Creatures }).ToList(),
            players = _guests.Values.Where(g => g.Playing).Select(g => new
            {
                name = g.Look!.Name, level = g.Look.Level, job = ((ClassId)g.Look.Class).ToString(), zone = ZoneName(g.Zone), account = g.Account!.Name,
                ping = (int)g.Peer.GetStatistic(ENetPacketPeer.PeerStatistic.RoundTripTime), frozen = IsFrozen(g), muted = IsMuted(g.Account), hidden = IsHidden(g.Character), rank = Staff.Name(RankOf(g)),
            }).ToList(),
            accounts = _store.Accounts.Select(a => new
            {
                name = a.Name, banned = a.Banned, reason = a.BanReason, muted = Later(a.MutedUntil), suspended = Later(a.SuspendedUntil), why = a.SuspendReason, debug = a.Debug,
                online = _guests.Values.Any(g => g.Account == a),
                characters = _store.Of(a).Select(c => new { name = c.Draft.Name, level = c.Level, job = c.Draft.Class.ToString(), zone = ZoneName(c.Zone) }).ToList(),
            }).ToList(),
        });
    }) ?? "";
}
