using Godot;

namespace CampCheck.Net;

// Petitions: players ask for help or report somebody, and the game masters and the host look after it. docs/reference/game-masters.md.
internal sealed partial class GameServer
{
    private const int MostReports = 3, MostOpen = 8, MostLines = 20, MostLetters = 400;
    private const double PetitionSeconds = 2;
    /// <summary>Something that a window of petitions shows has changed.</summary>
    private bool _staffNews;

    /// <summary>What somebody of the staff gets to see: not what is above their rank, and nothing by or about themselves.</summary>
    private IEnumerable<Petition> SeenBy(Guest? by)
        => by == null ? _store.Petitions : _store.Petitions.Where(p => p.Needs <= RankOf(by) && p.Account != by.Account!.Name && p.Against != by.Account.Name);

    private Petition? OpenOf(Guest guest) => _store.Petitions.LastOrDefault(p => p.IsOpen && !p.IsReport && p.Character == guest.Character);

    /// <summary>What somebody has lately heard and said in the open, for a report. Never anything private. Nothing of it is kept otherwise.</summary>
    private static void Overhear(Guest guest, string line)
    {
        if (line == "") return;
        guest.Overheard.Enqueue($"{DateTime.UtcNow:HH:mm:ss} UTC  {line}");
        while (guest.Overheard.Count > Staff.HeardLines) guest.Overheard.Dequeue();
    }

    private bool MayPetition(Guest guest, Action<string> say)
    {
        if (_store.Petitions.Count(p => p.IsOpen && p.Account == guest.Account!.Name) >= MostOpen) { say("You have many open petitions and reports already. Somebody will read them."); return false; }
        if (guest.Petitioned > Now) { say("Wait a moment before you write again."); return false; }
        guest.Petitioned = Now + PetitionSeconds;
        return true;
    }

    private string PlaceOf(Guest guest) => ZoneName(guest.Zone) + (guest.Move is { } m ? $", {Spot(At(m))}" : "");
    private static string Shortened(string text) => text.Length > MostLetters ? text[..MostLetters] : text;

    private void AskStaff(Guest guest, string text, Action<string> say)
    {
        var open = OpenOf(guest);
        if (text.Equals("delete", StringComparison.OrdinalIgnoreCase))
        {
            if (open == null) { say("You have no open petition."); return; }
            (open.IsOpen, open.Outcome) = (false, "withdrawn");
            if (_store.Unshare(open.Number)) Unread(open.Number);
            Changed();
            say("Your petition is withdrawn.");
            TellStaff($"{guest.Look!.Name} has withdrawn petition {open.Number}.", open.Needs, but: guest);
            return;
        }
        if (text == "")
        {
            if (open == null) { say("You have no open petition. Type /petition and what you need help with."); return; }
            say($"Petition {open.Number}, {(open.Taker == "" ? "waiting" : $"with {open.Taker}")}:");
            foreach (var line in open.Lines) say($"  {line.From}: {line.Text}");
            return;
        }
        if (!MayPetition(guest, say)) return;
        if (open != null && open.Lines.Count >= MostLines) { say("Your petition is long enough. Somebody will read it."); return; }
        bool fresh = open == null;
        if (open == null) _store.Add(open = new Petition { Character = guest.Character, Name = guest.Look!.Name, Account = guest.Account!.Name, Opened = DateTime.UtcNow });
        open.Place = PlaceOf(guest);
        open.Lines.Add(new(DateTime.UtcNow, guest.Look!.Name, Shortened(text), false));
        Changed();
        Announce(open, fresh ? "asks for help" : "adds", text, guest);
        say(fresh ? $"Your petition has number {open.Number}. {Waiting(open, guest)} /petition shows it, /petition and more words add to it, /petition delete withdraws it. Nobody sees your private tells unless you pick some with /sharetells." : $"Added to petition {open.Number}.");
    }

    private void ReportSomebody(Guest guest, string arg, Action<string> say)
    {
        string[] words = arg.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length < 2) { say("Use: /report <player> <what they have done>. The last lines of open chat around you go with it, but no tells, group, guild, raid or channel chat."); return; }
        if (PersonOf(words[0], accounts: false) is not { } about) { say($"There is no player called {words[0]}."); return; }
        if (about.Account == guest.Account) { say("That is your own account."); return; }
        if (_store.Petitions.Count(p => p.IsOpen && p.IsReport && p.Account == guest.Account!.Name) >= MostReports) { say($"You have {MostReports} open reports already. Somebody will read them."); return; }
        if (!MayPetition(guest, say)) return;
        // Nobody decides about a report on themselves or on somebody of their rank.
        var rank = _store.HighestOf(about.Account);
        var report = new Petition
        {
            Character = guest.Character, Name = guest.Look!.Name, Account = guest.Account!.Name, Opened = DateTime.UtcNow, Place = PlaceOf(guest),
            Against = about.Account.Name, AgainstName = about.Name, Needs = rank == StaffRank.None ? StaffRank.Guide : rank + 1, Heard = [.. guest.Overheard],
            Lines = [new(DateTime.UtcNow, guest.Look.Name, Shortened(words[1]), false)],
        };
        _store.Add(report);
        Changed();
        Announce(report, $"reports {about.Name}", words[1], guest);
        say($"Your report about {about.Name} has number {report.Number}. {Waiting(report, guest)} The last {report.Heard.Count} lines of open chat around you went with it. No tells, group, guild, raid or channel chat did. If the staff should see some of your tells, pick them with /sharetells.");
    }

    private string Waiting(Petition petition, Guest guest)
        => StaffHere.Any(g => g != guest && !IsHidden(g.Character) && SeenBy(g).Contains(petition)) ? "A game master has been told." : "It is read as soon as somebody is there.";

    private void Announce(Petition petition, string what, string text, Guest by)
    {
        Tell(StaffHere.Where(g => g != by && SeenBy(g).Contains(petition)).ToList(), $"Petition {petition.Number}: {petition.Name} {what}: {text}");
        Log($"Petition {petition.Number}: {petition.Name} {what}: {text}\n          Type petitions {petition.Number} to read it.");
    }

    private void Changed()
    {
        _store.SavePetitions();
        _staffNews = true;
    }

    private const string PetitionHelp = "Use: petitions <number> to read one, and petitions <number> take, reply <text>, tells, up or close [text].";

    /// <summary>petitions [number] [what] [text]</summary>
    private void RunPetitions(Guest? by, string arg, Action<string> say)
    {
        string[] words = arg.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0 || words[0] == "all")
        {
            var some = SeenBy(by).Where(p => p.IsOpen || words.Length > 0).TakeLast(50).ToList();
            if (some.Count == 0) say(words.Length == 0 ? "No petitions are waiting. petitions all shows older ones." : "There are no petitions.");
            foreach (var p in some) say($"  {p.Number}  {p.Title} by {p.Name}, {(p.IsOpen ? p.Taker == "" ? "waiting" : $"with {p.Taker}" : p.Outcome)}: {p.Lines[0].Text}");
            if (some.Count > 0) say(PetitionHelp);
            return;
        }
        if (!int.TryParse(words[0], out int number) || SeenBy(by).FirstOrDefault(p => p.Number == number) is not { } one) { say(PetitionHelp); return; }
        string me = by?.Look!.Name ?? "The host", text = words.ElementAtOrDefault(2) ?? "";
        if (words.Length == 1) { say(Write(one)); return; }
        if (!one.IsOpen) { say($"Petition {number} is closed already: {one.Outcome}."); return; }
        switch (words[1].ToLowerInvariant())
        {
            case "take":
                bool lets = one.Taker == me;
                one.Taker = lets ? "" : me;
                say(lets ? $"Petition {number} waits for somebody else." : $"You look after petition {number}.");
                NoteDeed(by, lets ? "lets go of" : "takes", null, $"petition {number}", "");
                break;
            case "reply":
                if (text == "") { say($"Use: petitions {number} reply <text>"); return; }
                Answer();
                say($"{one.Name} has your answer{(GuestPlaying(one.Character) == null ? " when they come back" : "")}.");
                NoteDeed(by, "answers", null, $"petition {number} of {one.Name}", text);
                break;
            case "tells": OpenTells(by, one, say); return;
            case "up":
                if (one.Needs >= StaffRank.Host) { say("It is for the host already."); return; }
                // Whoever passes it on does not get to see it any more.
                one.Needs = by == null ? one.Needs + 1 : (StaffRank)Math.Max((int)one.Needs + 1, (int)RankOf(by) + 1);
                one.Taker = "";
                say($"Petition {number} is now for {(one.Needs == StaffRank.Host ? "the host" : $"a {Staff.Name(one.Needs)}")}.");
                NoteDeed(by, "passes on", null, $"petition {number}", $"to {Staff.Name(one.Needs)}");
                Tell(StaffHere.Where(g => g != by && SeenBy(g).Contains(one)).ToList(), $"{me} passes petition {number} by {one.Name} on to you.");
                break;
            case "close":
                if (text != "") Answer();
                (one.IsOpen, one.Outcome) = (false, $"closed by {me}");
                bool had = _store.Unshare(one.Number);
                if (had) Unread(one.Number);
                Hear($"Your {(one.IsReport ? $"report about {one.AgainstName}" : "petition")} is closed.{(had ? " The private tells that you shared for it are deleted from the server." : "")}");
                say($"Petition {number} is closed.");
                NoteDeed(by, "closes", null, $"petition {number} of {one.Name}", text);
                break;
            default: say(PetitionHelp); return;
        }
        Changed();

        void Answer()
        {
            if (one.Taker == "") one.Taker = me;
            one.Lines.Add(new(DateTime.UtcNow, me, Shortened(text), true));
            Hear($"{Signed(by)} answers petition {number}: {text}");
        }
        void Hear(string news) => News(one, news);
    }

    private string Write(Petition p)
    {
        var lines = new List<string> { $"Petition {p.Number}: {p.Title} by {p.Name}, {p.Opened:yyyy-MM-dd HH:mm} UTC, {p.Place}. {(p.IsOpen ? p.Taker == "" ? "Waiting" : $"With {p.Taker}" : p.Outcome)}." };
        lines.AddRange(p.Lines.Select(l => $"  {l.At:HH:mm}  {l.From}: {l.Text}"));
        if (p.Heard.Count > 0) { lines.Add($"What {p.Name} had heard:"); lines.AddRange(p.Heard.Select(h => "  " + h)); }
        if (_store.SharedFor(p.Number).Count > 0) lines.Add($"{p.Name} lets you read {Tells(_store.SharedFor(p.Number).Count)} with {string.Join(", ", SharedOf(p).Select(s => s.Name))}: petitions {p.Number} tells");
        return string.Join('\n', lines);
    }

    // ------------------------------------------------------------------------------------------------ the window

    /// <param name="open">Whether the text of the shared tells goes along: to the player whose they are, and to those of the staff who have opened them.</param>
    private StaffView.Case CaseOf(Petition p, bool online, bool open) => new(p.Number, p.Name, p.Title, p.AgainstName, p.Place, p.Opened, p.IsOpen, p.Taker, p.Outcome, online, p.Lines, p.Heard, SharedOf(p), p.ReadBy, open ? Written(p, _store.SharedFor(p.Number)) : null);

    private void ShowPetitions(Guest guest)
    {
        var rank = RankOf(guest);
        // Whoever is not of the staff sees their own, without what only the staff is to know.
        var mine = rank == StaffRank.None ? _store.Petitions.Where(p => p.Character == guest.Character) : SeenBy(guest);
        var cases = mine.OrderByDescending(p => p.IsOpen).ThenByDescending(p => p.Number).Take(100).Select(p => CaseOf(p, GuestPlaying(p.Character) != null, rank == StaffRank.None || guest.OpenedTells.Contains(p.Number))).ToList();
        var people = rank == StaffRank.None ? [] : _guests.Values.Where(g => g is { Playing: true, Body: null }).OrderBy(g => g.Look!.Name).Select(g => new StaffView.Person(g.Look!.Name,
            $"{g.Look.Level} {(Game.Characters.ClassId)g.Look.Class}", ZoneName(g.Zone),
            string.Join(", ", new[] { IsHidden(g.Character) ? "hidden" : "", IsFrozen(g) ? "frozen" : "", IsMuted(g.Account!) ? "muted" : "" }.Where(s => s != "")), RankOf(g))).ToList();
        var log = rank == StaffRank.GameMaster ? _store.ReadStaffLog(60) : [];
        string text = new StaffView(rank, cases, people, log).Pack();
        if (text == guest.PetitionsShown) return;
        guest.PetitionsShown = text;
        Send(guest, Msg.Petitions, w => w.WriteText(text));
    }

    private int _staffRounds;

    /// <summary>Once a second. Who is online changes without any word of it, so those who look get that every few seconds.</summary>
    private void ShowPetitionNews()
    {
        if (!_staffNews && ++_staffRounds % 5 != 0) return;
        _staffNews = false;
        foreach (var guest in _guests.Values.Where(g => g is { Playing: true, WatchesPetitions: true }).ToList()) ShowPetitions(guest);
    }

    // ------------------------------------------------------------------------------------------------ the host's page

    private string _pageSaid = "";

    /// <summary>For the page, on the server's own thread.</summary>
    private object StaffPage() => new
    {
        said = _pageSaid,
        ranks = new[] { StaffRank.Guide, StaffRank.Senior, StaffRank.GameMaster }.Select(r => new { name = Staff.Name(r), word = r switch { StaffRank.Guide => "guide", StaffRank.Senior => "senior", _ => "gm" } }),
        members = _store.StaffMembers.OrderByDescending(s => s.Rank).Select(s => new { name = _store.NameOf(s.Character), rank = Staff.Name(s.Rank), online = GuestPlaying(s.Character) != null }).ToList(),
        petitions = _store.Petitions.Where(p => p.IsOpen).Select(p => new { number = p.Number, title = $"{p.Title}: {p.Name}", when = $"{p.Opened.ToLocalTime():yyyy-MM-dd HH:mm}, {p.Place}{(p.Taker == "" ? "" : $", with {p.Taker}")}", lines = p.Lines.Select(l => $"{l.From}: {l.Text}").ToList(), heard = p.Heard.ToList(), tells = _store.SharedFor(p.Number).Count, with = string.Join(", ", SharedOf(p).Select(s => s.Name)), opened = _pageOpened.Contains(p.Number) ? Written(p, _store.SharedFor(p.Number)) : null }).ToList(),
        log = _store.ReadStaffLog(20),
    };

    /// <summary>A command from the page: what it answers stands on the page.</summary>
    private Action<string> FromPage(Action<string, Action<string>> run) => words => _due.Enqueue(() =>
    {
        var said = new List<string>();
        _fromPage = true;
        try { run(words, said.Add); } finally { _fromPage = false; }
        _pageSaid = said.FirstOrDefault() ?? "";
        foreach (string line in said) GD.Print(line);
    });
}
