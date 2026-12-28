using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CampCheck.Game;
using Godot;

namespace CampCheck.Net;

/// <summary>What the server can suspect. The names are in every report file, so an old one keeps its meaning only as long as they stay.</summary>
internal enum CheatKind { Speed, Teleport, Clock, Damage, Reach, Effect, Items, Coins, Experience, Character, Memory, Tool, Silent, Evasion }

/// <summary>How sure the server is. The host decides in any case.</summary>
internal enum CheatGrade
{
    /// <summary>Worth a look. An unusual way to play, or a mistake in the game, may explain it.</summary>
    Unclear,
    /// <summary>The game as it is cannot do this, as far as the server can tell.</summary>
    Likely,
    /// <summary>Nothing but a changed game or a tool explains it.</summary>
    Certain,
}

/// <summary>One suspicion against one account. The same thing again is counted on the same report until the host has dealt with it.</summary>
internal sealed class CheatCase
{
    public int Number { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))] public CheatKind Kind { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))] public CheatGrade Grade { get; set; }
    public DateTime First { get; set; }
    public DateTime Last { get; set; }
    public int Times { get; set; }
    public string Account { get; set; } = "";
    public string Address { get; set; } = "";
    public string Character { get; set; } = "";
    public string CharacterId { get; set; } = "";
    public int Level { get; set; }
    public string Zone { get; set; } = "";
    /// <summary>The last finding in one line.</summary>
    public string Summary { get; set; } = "";
    /// <summary>Whether the server kept it from having an effect.</summary>
    public bool Prevented { get; set; }
    /// <summary>What was found each time, the first and the latest ones.</summary>
    public List<string> Findings { get; set; } = [];
    /// <summary>What the server knew about the player at the first finding: connection, copy of the game, places, and what happened before.</summary>
    public List<string> Circumstances { get; set; } = [];
    /// <summary>The banned account that this one looks like.</summary>
    public string Other { get; set; } = "";
    public string Outcome { get; set; } = "";
    public DateTime? Closed { get; set; }
    /// <summary>A save from before the first finding is kept, so the host can bring it back.</summary>
    public bool CanUndo { get; set; }

    [JsonIgnore] internal bool IsOpen => Closed == null;
}

/// <summary>The reports on the server's disk. Each has a folder of its own with report.txt for people, case.json for the server and the character before and after.</summary>
internal sealed class CaseBook
{
    private const int MostFindings = 40, KeptFirst = 10, MostClosed = 200;
    private static readonly JsonSerializerOptions Readable = new() { WriteIndented = true };
    private readonly string _folder;
    private readonly SortedDictionary<int, CheatCase> _cases = new();

    internal IEnumerable<CheatCase> All => _cases.Values;
    internal IEnumerable<CheatCase> Open => _cases.Values.Where(c => c.IsOpen);
    internal CheatCase? Get(int number) => _cases.GetValueOrDefault(number);
    internal string FolderOf(CheatCase one) => Path.Combine(_folder, one.Number.ToString());
    internal string TextOf(CheatCase one) => Path.Combine(FolderOf(one), "report.txt");

    internal CaseBook(string folder)
    {
        _folder = folder;
        if (!Directory.Exists(folder)) return;
        foreach (string path in Directory.GetDirectories(folder))
        {
            string file = Path.Combine(path, "case.json");
            if (!File.Exists(file)) file += ".bak";
            try { if (File.Exists(file) && JsonSerializer.Deserialize<CheatCase>(File.ReadAllText(file)) is { Number: > 0 } one && Path.GetFileName(path) == one.Number.ToString()) _cases[one.Number] = one; }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { GD.PushWarning($"The report in {path} cannot be read: {ex.Message}"); }
        }
    }

    /// <summary>Notes a finding. Returns the report, and whether it is a new one or has become more serious.</summary>
    /// <param name="fresh">Fills in who it is about, only called for a new report.</param>
    internal (CheatCase Case, bool News) Note(CheatKind kind, CheatGrade grade, string account, string summary, bool prevented, Action<CheatCase> fresh, string? before = null, string? after = null)
    {
        var now = DateTime.UtcNow;
        var one = _cases.Values.FirstOrDefault(c => c.IsOpen && c.Kind == kind && c.Account.Equals(account, StringComparison.OrdinalIgnoreCase));
        bool isNew = one == null, worse = false;
        if (one == null)
        {
            int number = 1;
            // Also past a folder that could not be read.
            for (number = _cases.Count == 0 ? 1 : _cases.Keys.Last() + 1; Directory.Exists(Path.Combine(_folder, number.ToString())); number++) { }
            one = _cases[number] = new() { Number = number, Kind = kind, Grade = grade, First = now, Account = account };
            fresh(one);
        }
        else if (grade > one.Grade) (one.Grade, worse) = (grade, true);
        one.Last = now;
        one.Times++;
        one.Summary = summary;
        one.Prevented = prevented && (isNew || one.Prevented);
        one.Findings.Add($"{now:yyyy-MM-dd HH:mm:ss} UTC  {summary}");
        if (one.Findings.Count > MostFindings) one.Findings.RemoveAt(KeptFirst);
        if (before != null && !one.CanUndo) { one.CanUndo = true; Put(one, "character-before", before); }
        if (after != null) Put(one, "character-after", after);
        Save(one);
        return (one, isNew || worse);
    }

    internal void Close(CheatCase one, string outcome)
    {
        (one.Closed, one.Outcome) = (DateTime.UtcNow, outcome);
        Save(one);
        // The oldest go, so that the folder does not grow for ever.
        foreach (var old in _cases.Values.Where(c => !c.IsOpen).SkipLast(MostClosed).ToList())
        {
            _cases.Remove(old.Number);
            try { Directory.Delete(FolderOf(old), true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("An old report could not be deleted: " + ex.Message); }
        }
    }

    internal void Point(CheatCase one, string other) { if (one.Other != other) { one.Other = other; Save(one); } }

    internal string? Before(CheatCase one)
    {
        try { return File.ReadAllText(Path.Combine(FolderOf(one), "character-before.json")); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    private void Put(CheatCase one, string name, string text)
    {
        try { WorldSave.Store(FolderOf(one), name, text); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushError($"Report {one.Number} could not be written: {ex.Message}"); }
    }

    private void Save(CheatCase one)
    {
        Put(one, "case", JsonSerializer.Serialize(one, Readable));
        try { File.WriteAllText(TextOf(one), Write(one)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushError($"Report {one.Number} could not be written: {ex.Message}"); }
    }

    internal static string Title(CheatKind kind) => kind switch
    {
        CheatKind.Speed => "Runs too fast", CheatKind.Teleport => "Jumps from place to place", CheatKind.Clock => "The game runs too fast", CheatKind.Damage => "Strikes too hard",
        CheatKind.Reach => "Strikes from too far away", CheatKind.Effect => "Spells that do not exist", CheatKind.Items => "Items out of nowhere", CheatKind.Coins => "Coins out of nowhere",
        CheatKind.Experience => "Experience out of nowhere", CheatKind.Character => "A character that cannot be", CheatKind.Memory => "Values changed in memory",
        CheatKind.Tool => "A cheating tool in the game", CheatKind.Evasion => "May be a banned player", _ => "The game says nothing about itself",
    };

    internal static string Sure(CheatGrade grade) => grade switch { CheatGrade.Certain => "certain", CheatGrade.Likely => "likely", _ => "unclear" };

    /// <summary>For whoever wants to close the hole: how the server found it, how it is probably done, what else could explain it, and where the code is.</summary>
    private static (string Found, string Done, string Else, string Code) Study(CheatKind kind) => kind switch
    {
        CheatKind.Speed => ("The server adds up the way between the positions that the game sends and divides it by the game's own time. It compares that with the speed that the gear, spells and abilities of the saved character allow.",
            "A changed run speed in memory or in the code, or positions that are written into memory in small steps.", "A run speed effect that both saves around it have missed, or a way to be thrown about that the server does not know.",
            "Scripts/Net/GameServer.WatchMoves.cs, CharacterState.RunSpeedPercent"),
        CheatKind.Teleport => ("The player was suddenly far away, and the game did not say that a spell, a door or anything else had moved them. Or it said so far too often.",
            "Coordinates written straight into the game's memory, or messages with invented places.", "A new way to be moved in the game that goes past PlayerController.TeleportTo.", "Scripts/Net/GameServer.WatchMoves.cs, PlayerController.TeleportTo"),
        CheatKind.Clock => ("The game's clock, which goes along with every position, gained on the server's clock steadily.", "Cheat Engine's speed hack or something like it. Everything in that game happens faster: swings, casts, regeneration.",
            "Hardly anything. A bad connection makes messages late, never early.", "Scripts/Net/GameServer.WatchMoves.cs, OwnProcess.WatchClock"),
        CheatKind.Damage => ("One blow, or the blows of a while, did more than anybody of that level can do with the best there is, or than this character can with what they have.",
            "Changed damage in memory or in the code, or invented messages. Msg.Hit carries the damage as the game says it.", "A spell, item or ability that is stronger than the limits allow for.", "Scripts/Net/FightLimits.cs, SharedZone.Handle, CombatEngine.HitFar"),
        CheatKind.Reach => ("Creatures were hit from farther away than any spell or bow reaches.", "Invented messages, or a changed range in the game.", "A player who was moved away in the moment that several blows landed.", "Scripts/Net/GameServer.Watch.cs, SharedZone.Handle"),
        CheatKind.Effect => ("The game put an effect on a creature that is stronger than any spell.", "Invented Msg.Enchant messages or changed spell data.", "A new spell that is stronger than the limits allow for.", "Scripts/Net/FightLimits.cs, SharedZone.Handle"),
        CheatKind.Items => ("The server compares every save with the one before. These items are new, and the server neither gave them nor do they come from a merchant, a recipe, a spell or the wild.",
            "Item numbers changed in memory or in the message with the character.", "A way to get items in the game that the server does not know of yet.", "Scripts/Net/SaveAudit.cs. The two characters lie beside this report."),
        CheatKind.Coins => ("The character has more coins than the kills, trades, quests and sales since the last save can explain.", "Coins changed in memory or in the message with the character.", "A source of coins that the server does not know of yet.",
            "Scripts/Net/SaveAudit.cs. The two characters lie beside this report."),
        CheatKind.Experience => ("The character has learned more than the kills and quests since the last save can teach.", "Experience changed in memory or in the message with the character.", "A source of experience that the server does not know of yet.",
            "Scripts/Net/SaveAudit.cs. The two characters lie beside this report."),
        CheatKind.Character => ("Something about the character does not go together, such as a level without the experience for it, or a skill above its limit.", "A changed save on its way to the server.", "Rules of the game that changed with an update.",
            "Scripts/Net/SaveAudit.cs. The two characters lie beside this report."),
        CheatKind.Memory => ("The game keeps a second, masked copy of important numbers. It found that something had written over one of them, and put the right number back.", "Cheat Engine or another memory editor.", "Hardly anything, short of broken memory.", "Scripts/Game/Guarded.cs"),
        CheatKind.Tool => ("The game found something in its own program that belongs to a cheating tool, a debugger, or a clock that runs too fast.", "The tool that is named above.", "Somebody who develops the game may have a debugger attached.", "Scripts/Net/OwnProcess.cs"),
        CheatKind.Evasion => ("The server compares the names, the internet address and what the game says about its computer with those of banned accounts. What many players share counts for little.",
            "A new account after a ban, perhaps from another internet address.", "Somebody in the same home, or on the same computer, looks just like that. Dismiss the report then, and the server does not ask about these two again.", "Scripts/Net/Likeness.cs, Traits.cs, GameServer.Evaders.cs"),
        _ => ("Every game says after the login which copy it is. This one did not.", "A changed game, or a program that only pretends to be the game.", "Hardly anything, since game and server have to be of the same version.", "Scripts/Net/OnlineClient.Watch.cs"),
    };

    internal static string Write(CheatCase c)
    {
        var (found, done, other, code) = Study(c.Kind);
        var text = new StringBuilder();
        void Line(string line = "") => text.Append(line).Append('\n');
        Line($"Report {c.Number}: {Title(c.Kind)}");
        Line($"Sure: {Sure(c.Grade)}.{(c.Kind is CheatKind.Silent or CheatKind.Evasion ? "" : c.Prevented ? " The server kept it from having an effect." : " It had its effect.")}");
        Line(c.IsOpen ? "Nobody has decided yet." + (c.Outcome == "" ? "" : " So far: " + c.Outcome + ".") : $"Closed {c.Closed:yyyy-MM-dd HH:mm} UTC: {c.Outcome}.");
        Line();
        Line($"Player      {c.Character}, level {c.Level}");
        Line($"Account     {c.Account}");
        Line($"Address     {c.Address}");
        Line($"Zone        {UI.ZoneNames.Of(c.Zone)} ({c.Zone})");
        Line($"First seen  {c.First:yyyy-MM-dd HH:mm:ss} UTC");
        Line($"Last seen   {c.Last:yyyy-MM-dd HH:mm:ss} UTC, {c.Times} times in all");
        Line();
        Line("WHAT THE SERVER FOUND");
        foreach (string finding in c.Findings) Line("  " + finding);
        Line();
        Line("HOW IT FOUND OUT");
        Line("  " + found);
        Line();
        Line("HOW IT IS PROBABLY DONE");
        Line("  " + done);
        Line();
        Line("WHAT ELSE COULD EXPLAIN IT");
        Line("  " + other);
        Line();
        Line("WHERE TO LOOK IN THE CODE");
        Line("  " + code);
        Line();
        Line("WHEN IT WAS FIRST SEEN");
        foreach (string line in c.Circumstances) Line("  " + line);
        if (c.CanUndo) { Line(); Line("The character before and after is in character-before.json and character-after.json. \"undo\" brings the first one back."); }
        return text.ToString();
    }
}
