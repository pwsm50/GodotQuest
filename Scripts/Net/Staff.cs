using System.Globalization;
using System.Text.Json;

namespace CampCheck.Net;

/// <summary>How far the host trusts a character with support and moderation. docs/reference/game-masters.md.</summary>
internal enum StaffRank : byte { None, Guide, Senior, GameMaster, /* Only the host. */ Host }

internal static class Staff
{
    /// <summary>In a player's look: they are hidden, and only others of the staff get to see them at all.</summary>
    internal const byte Hidden = 0x80;
    internal const int MostArg = 500, HeardLines = 30;

    internal static string Name(StaffRank rank) => rank switch { StaffRank.Guide => "Guide", StaffRank.Senior => "Senior Guide", StaffRank.GameMaster => "GM", StaffRank.Host => "Host", _ => "" };
    /// <summary>What stands before the name of somebody with this mark in their look.</summary>
    internal static string Tag(byte mark) => mark == 0 ? "" : $"[{((mark & 0x7f) == 0 ? "" : Name((StaffRank)(mark & 0x7f)))}{((mark & Hidden) == 0 ? "" : (mark & 0x7f) == 0 ? "hidden" : ", hidden")}] ";

    internal static StaffRank? Parse(string text) => text.Trim().ToLowerInvariant() switch
    {
        "guide" => StaffRank.Guide,
        "senior" or "senior guide" or "seniorguide" => StaffRank.Senior,
        "" or "gm" or "game master" or "gamemaster" => StaffRank.GameMaster,
        "off" or "none" or "remove" => StaffRank.None,
        _ => null,
    };

    /// <summary>What the staff can do, and from which rank on. The server alone decides by this.</summary>
    internal static readonly Dictionary<string, StaffRank> Needs = new()
    {
        ["petitions"] = StaffRank.Guide, ["players"] = StaffRank.Guide, ["find"] = StaffRank.Guide, ["goto"] = StaffRank.Guide, ["summon"] = StaffRank.Guide, ["hide"] = StaffRank.Guide, ["tag"] = StaffRank.Guide,
        ["warn"] = StaffRank.Guide, ["mute"] = StaffRank.Guide, ["unmute"] = StaffRank.Guide, ["freeze"] = StaffRank.Guide, ["unfreeze"] = StaffRank.Guide, ["remove"] = StaffRank.Guide,
        ["corpse"] = StaffRank.Guide, ["revive"] = StaffRank.Guide, ["heal"] = StaffRank.Guide, ["history"] = StaffRank.Guide, ["note"] = StaffRank.Guide,
        ["suspend"] = StaffRank.Senior, ["unsuspend"] = StaffRank.Senior, ["announce"] = StaffRank.Senior, ["slay"] = StaffRank.Senior, ["travel"] = StaffRank.Senior,
        ["ban"] = StaffRank.GameMaster, ["unban"] = StaffRank.GameMaster, ["restore"] = StaffRank.GameMaster, ["fought"] = StaffRank.GameMaster, ["repop"] = StaffRank.GameMaster, ["log"] = StaffRank.GameMaster,
    };

    /// <summary>The commands in the chat for the above, as near to EverQuest's own as the game's other commands allow.</summary>
    internal static readonly Dictionary<string, string> Commands = new()
    {
        ["/petitions"] = "petitions", ["/gmplayers"] = "players", ["/find"] = "find", ["/goto"] = "goto", ["/summon"] = "summon", ["/hideme"] = "hide", ["/gm"] = "tag",
        ["/warn"] = "warn", ["/mute"] = "mute", ["/silence"] = "mute", ["/unmute"] = "unmute", ["/unsilence"] = "unmute", ["/freeze"] = "freeze", ["/unfreeze"] = "unfreeze", ["/gmkick"] = "remove",
        ["/summoncorpse"] = "corpse", ["/revive"] = "revive", ["/gmheal"] = "heal", ["/gmhistory"] = "history", ["/gmnote"] = "note",
        ["/suspend"] = "suspend", ["/unsuspend"] = "unsuspend", ["/broadcast"] = "announce", ["/gmkill"] = "slay", ["/gmzone"] = "travel",
        ["/ban"] = "ban", ["/unban"] = "unban", ["/gmgive"] = "restore", ["/gmfought"] = "fought", ["/gmlog"] = "log",
    };

    /// <summary>A time such as 30m, 2h or 7d, or null.</summary>
    internal static TimeSpan? Span(string word)
    {
        if (word.Length < 2 || !int.TryParse(word.AsSpan(0, word.Length - 1), NumberStyles.None, CultureInfo.InvariantCulture, out int count) || count is < 1 or > 10_000) return null;
        return char.ToLowerInvariant(word[^1]) switch { 'm' => TimeSpan.FromMinutes(count), 'h' => TimeSpan.FromHours(count), 'd' => TimeSpan.FromDays(count), _ => null };
    }

    internal static string Say(TimeSpan time)
    {
        static string Count(double n, string what) => $"{n:0} {what}{(Math.Round(n) == 1 ? "" : "s")}";
        return time.TotalMinutes < 1 ? "a minute" : time.TotalMinutes < 91 ? Count(Math.Ceiling(time.TotalMinutes), "minute") : time.TotalHours < 48 ? Count(Math.Round(time.TotalHours), "hour") : Count(Math.Round(time.TotalDays), "day");
    }
}

/// <summary>A character whom the host has appointed.</summary>
internal sealed class StaffMember
{
    public string Character { get; set; } = "";
    public StaffRank Rank { get; set; }
    /// <summary>Others see the rank at their name and in /who.</summary>
    public bool Tagged { get; set; } = true;
    public bool Hidden { get; set; }
}

/// <summary>What somebody of the staff or the host has done to an account.</summary>
public sealed record ConductEntry(DateTime At, string What, string By, string Character, string Text);

internal sealed class Petition
{
    public sealed record Line(DateTime At, string From, string Text, bool Staff);

    public int Number { get; set; }
    public string Character { get; set; } = "";
    public string Name { get; set; } = "";
    public string Account { get; set; } = "";
    /// <summary>The account that a report is about, and the name of its character. Empty for a petition.</summary>
    public string Against { get; set; } = "";
    public string AgainstName { get; set; } = "";
    public string Place { get; set; } = "";
    public DateTime Opened { get; set; }
    /// <summary>Whoever looks after it, or empty.</summary>
    public string Taker { get; set; } = "";
    /// <summary>The lowest rank that gets to see it.</summary>
    public StaffRank Needs { get; set; } = StaffRank.Guide;
    public string Outcome { get; set; } = "";
    public bool IsOpen { get; set; } = true;
    public List<Line> Lines { get; set; } = [];
    /// <summary>For a report: what the reporter had heard in the chat before.</summary>
    public List<string> Heard { get; set; } = [];
    /// <summary>Who has opened the private tells that belong to it.</summary>
    public List<string> ReadBy { get; set; } = [];
    internal bool IsReport => Against != "";
    internal string Title => IsReport ? $"Report about {AgainstName}" : "Petition";
}

/// <summary>A private tell that a player lets the staff read.</summary>
/// <param name="Newer">At the last one with somebody: how many more came before the player had confirmed.</param>
public sealed record SharedTell(DateTime At, string With, bool Mine, string Text, int Newer);

/// <summary>What the window of petitions shows.</summary>
internal sealed record StaffView(StaffRank Rank, List<StaffView.Case> Cases, List<StaffView.Person> People, List<string> Log)
{
    public sealed record Case(int Number, string Name, string Title, string About, string Place, DateTime Opened, bool IsOpen, string Taker, string Outcome, bool Online, List<Petition.Line> Lines, List<string> Heard,
        List<SharedWith> Shared, List<string> ReadBy, List<string>? Tells);
    /// <summary>With whom the shared tells are, without their text.</summary>
    public sealed record SharedWith(string Name, int Count, DateTime From, DateTime To);
    public sealed record Person(string Name, string About, string Place, string State, StaffRank Rank);

    internal string Pack() => JsonSerializer.Serialize(this);
    internal static StaffView? Unpack(string text)
    {
        try { return JsonSerializer.Deserialize<StaffView>(text); }
        catch (JsonException) { return null; }
    }
}

internal sealed partial class ServerStore
{
    private const int MostClosed = 200, MostConduct = 100, MostNotices = 30;
    private const long MostLog = 1_000_000;
    private List<StaffMember> _staff = [];
    private List<Petition> _petitions = [];
    private Dictionary<string, List<ConductEntry>> _conduct = [];

    private void LoadStaff()
    {
        _staff = Load<List<StaffMember>>("staff") ?? [];
        _petitions = Load<List<Petition>>("petitions") ?? [];
        // A petition that is closed takes its tells along.
        _shared = Load<Dictionary<int, List<SharedTell>>>(SharedTellsFile) ?? [];
        foreach (int number in _shared.Keys.Where(n => !_petitions.Any(p => p.Number == n && p.IsOpen)).ToList()) _shared.Remove(number);
        if (File.Exists(Path.Combine(Folder, SharedTellsFile + ".json"))) SaveShared();
        _conduct = new(Load<Dictionary<string, List<ConductEntry>>>("conduct") ?? [], StringComparer.OrdinalIgnoreCase);
    }

    internal IReadOnlyList<StaffMember> StaffMembers => _staff;
    internal StaffMember? StaffOf(string character) => _staff.Find(s => s.Character == character);
    internal StaffRank RankOf(string character) => StaffOf(character)?.Rank ?? StaffRank.None;
    /// <summary>The highest rank of any character of an account, so that nobody can be punished through their other characters.</summary>
    internal StaffRank HighestOf(Account account) => account.Characters.Select(RankOf).Append(StaffRank.None).Max();
    internal string NameOf(string character) => _characters.GetValueOrDefault(character)?.Draft.Name ?? "";
    internal Account? AccountWith(string character) => _accounts.Values.FirstOrDefault(a => a.Characters.Contains(character));

    internal void Appoint(string character, StaffRank rank)
    {
        var member = StaffOf(character);
        if (rank == StaffRank.None) { if (member == null || !_staff.Remove(member)) return; }
        else if (member == null) _staff.Add(new StaffMember { Character = character, Rank = rank });
        else member.Rank = rank;
        SaveStaff();
    }

    internal void SaveStaff() => Put("staff", _staff);

    internal IReadOnlyList<Petition> Petitions => _petitions;
    internal void Add(Petition petition)
    {
        petition.Number = _petitions.Count == 0 ? 1 : _petitions.Max(p => p.Number) + 1;
        _petitions.Add(petition);
        SavePetitions();
    }

    internal void SavePetitions()
    {
        foreach (var old in _petitions.Where(p => !p.IsOpen).OrderByDescending(p => p.Number).Skip(MostClosed).ToList()) _petitions.Remove(old);
        Put("petitions", _petitions);
    }

    // Private tells lie apart from everything else, so that they never get into a backup and are really gone when they are taken back.
    internal const string SharedTellsFile = "sharedtells";
    private Dictionary<int, List<SharedTell>> _shared = [];
    internal IReadOnlyList<SharedTell> SharedFor(int petition) => _shared.GetValueOrDefault(petition) ?? [];
    internal void Share(int petition, List<SharedTell> tells) { _shared[petition] = tells; SaveShared(); }
    internal bool Unshare(int petition)
    {
        if (!_shared.Remove(petition)) return false;
        SaveShared();
        return true;
    }

    private void SaveShared()
    {
        string file = Path.Combine(Folder, SharedTellsFile + ".json");
        if (_shared.Count > 0) Put(SharedTellsFile, _shared);
        foreach (string old in _shared.Count > 0 ? new[] { file + ".bak" } : [file, file + ".bak"])
            // On Windows a virus scanner can hold a file for a moment.
            for (int left = 5; File.Exists(old); left--)
                try { File.Delete(old); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    if (left == 0) { Godot.GD.PushError($"{old} could not be deleted, delete it by hand: {ex.Message}"); break; }
                    Thread.Sleep(25);
                }
    }

    internal IReadOnlyList<ConductEntry> ConductOf(Account account) => _conduct.GetValueOrDefault(account.Name) ?? [];
    internal void NoteConduct(Account account, ConductEntry entry)
    {
        if (!_conduct.TryGetValue(account.Name, out var all)) _conduct[account.Name] = all = [];
        all.Add(entry);
        if (all.Count > MostConduct) all.RemoveRange(0, all.Count - MostConduct);
        Put("conduct", _conduct);
    }

    internal void Mute(Account account, DateTime until) { account.MutedUntil = until; PutAccounts(); }
    internal void Suspend(Account account, DateTime until, string reason) { (account.SuspendedUntil, account.SuspendReason) = (until, reason); PutAccounts(); }

    /// <summary>Something for whoever plays this account next to read.</summary>
    internal void Leave(Account account, string notice)
    {
        account.Notices.Add(notice);
        if (account.Notices.Count > MostNotices) account.Notices.RemoveAt(0);
        PutAccounts();
    }

    internal List<string> TakeNotices(Account account)
    {
        var all = account.Notices.ToList();
        if (all.Count == 0) return all;
        account.Notices.Clear();
        PutAccounts();
        return all;
    }

    private string StaffLog => Path.Combine(Folder, "gmlog.txt");

    internal void LogStaff(string line)
    {
        try
        {
            if (File.Exists(StaffLog) && new FileInfo(StaffLog).Length > MostLog) File.Move(StaffLog, StaffLog + ".old", true);
            File.AppendAllText(StaffLog, $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC  {line}\n");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Godot.GD.PushError("The log of the game masters could not be written: " + ex.Message); }
    }

    internal List<string> ReadStaffLog(int most)
    {
        try { return File.Exists(StaffLog) ? File.ReadLines(StaffLog).TakeLast(most).ToList() : []; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return []; }
    }
}
