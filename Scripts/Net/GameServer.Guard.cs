using Godot;

namespace CampCheck.Net;

// What keeps a stranger or a player with a changed game from wearing the server out: slow guessing of passwords, and how much one connection may
// ask for. The gate (Gate.cs) stops what comes before that. Everything is far above what an honest game does. docs/reference/server-attacks.md.
internal sealed partial class GameServer
{
    private const double MessagesAtOnce = 6000, MessagesPerSecond = 500;
    /// <summary>Questions with long answers. More than that are not answered.</summary>
    private const double QuestionsAtOnce = 20, QuestionsPerSecond = 2;
    /// <summary>Of the server's only main thread, in milliseconds. A single message counts for at most that much, because the disk may have been slow.</summary>
    private const double WorkAtOnce = 4000, WorkPerSecond = 400, WorkAtMost = 500;
    /// <summary>What the server sends to anybody because of this player's messages.</summary>
    private const double AnswersAtOnce = 8 << 20, AnswersPerSecond = 128 * 1024;
    /// <summary>Letters. Tiny messages unpack to large saves, and each is read and written to the disk.</summary>
    private const double SavesAtOnce = 8 << 20, SavesPerSecond = 256 * 1024;
    private const double LinesAtOnce = 100, LinesPerSecond = 1;
    private const int MostStumbles = 20;
    private const double VisitsAtOnce = 20, VisitsPerSecond = .2, CopiesAtOnce = 10, CopiesPerSecond = 1 / 60.0;
    /// <summary>More empty zones than this do not wait their time before they sleep.</summary>
    private const int EmptyZones = 8;
    private const double EmptyAtLeast = 20;

    /// <summary>How hard one connection works the server.</summary>
    private sealed class Diligence
    {
        internal readonly Allowance Messages = new(MessagesAtOnce, MessagesPerSecond), Questions = new(QuestionsAtOnce, QuestionsPerSecond),
            Work = new(WorkAtOnce, WorkPerSecond), Answers = new(AnswersAtOnce, AnswersPerSecond), Lines = new(LinesAtOnce, LinesPerSecond), Saves = new(SavesAtOnce, SavesPerSecond),
            Stumbles = new(MostStumbles, MostStumbles / 60.0);
        /// <summary>It was too much, and nothing of theirs counts any more.</summary>
        internal bool Tired;
    }

    private Gate? _gate;
    /// <summary>Bytes since the message that is being handled began.</summary>
    private static int _sent;
    /// <summary>Whose message is being handled, so that nobody fills the log.</summary>
    private static Guest? _speaker;
    private static readonly Allowance _lines = new(60, .5);
    private static int _unsaid;
    private int _longestSave;
    private double _nextGuard, _nextClean;
    /// <summary>How close any player has come to each limit, from 1 down to 0: messages, questions, work and answers.</summary>
    private readonly double[] _closest = [1, 1, 1, 1];

    // ------------------------------------------------------------------------------------------------ messages

    /// <summary>Whether this message is not even looked at.</summary>
    private bool Overdoes(Guest guest, byte[] data)
    {
        if (guest.Work.Tired) return true;
        if (!guest.Work.Messages.Spend(1, Now)) { Dismiss(guest, "messages"); return true; }
        if (data.Length == 0 || (Msg)data[0] is not (Msg.Who or Msg.StallAsk or Msg.CopyAsk or Msg.Inspect or Msg.Reports or Msg.Petitions or Msg.ShareTells or Msg.Consent)) return false;
        return !guest.Work.Questions.Take(1, Now);
    }

    /// <summary>Counts what the last message has cost.</summary>
    private void Tire(Guest guest, double began)
    {
        _speaker = null;
        double took = _step.Elapsed.TotalMilliseconds - began;
        if (guest.Work.Tired || guest.Closing) return;
        if (!guest.Work.Work.Spend(Math.Min(WorkAtMost, took), Now)) Dismiss(guest, "work");
        else if (!guest.Work.Answers.Spend(_sent, Now)) Dismiss(guest, "answers");
        Allowance[] all = [guest.Work.Messages, guest.Work.Questions, guest.Work.Work, guest.Work.Answers];
        for (int i = 0; i < all.Length; i++) _closest[i] = Math.Min(_closest[i], all[i].Share);
    }

    private void Dismiss(Guest guest, string of)
    {
        guest.Work.Tired = true;
        _speaker = null;
        LogOften($"{Describe(guest)} asked for too many {of} at once, so their connection was ended.");
        Close(guest, "Your game asked too much of the server.");
    }

    private void Stumbled(Guest guest, byte kind, Exception ex)
    {
        LogOften($"A message of the kind {(Msg)kind} from {Describe(guest)} went wrong in the server: {ex}");
        if (!guest.Work.Stumbles.Take(1, Now)) Dismiss(guest, "mistakes");
    }

    /// <summary>For what a stranger can cause again and again.</summary>
    private void LogOften(string text)
    {
        if (_lines.Take(1, Now)) Log(text); else _unsaid++;
    }

    // ------------------------------------------------------------------------------------------------ passwords

    private PasswordGuard? _passwords;
    private PasswordGuard Passwords => _passwords ??= new(() => Now, name => _store.Find(name)?.Address, LogOften, _due.Enqueue);

    private string? WhyWait(string address, string name) => Passwords.WhyWait(address, name);

    private void Fail(Guest guest, string why, string name = "")
    {
        NoteFailure(guest, why, name);
        Send(guest, Msg.Refused, w => w.Write(why));
    }

    private void NoteFailure(Guest guest, string why, string name = "") => Passwords.Note(guest.Address, why, name);
    private void ForgetFailures(string address, string name) => Passwords.Forget(address, name);

    private bool IsFamiliar(Guest guest) => _gate?.IsFamiliar(guest.Address) == true;
    private bool IsCrowded(Guest guest) => Passwords.IsCrowded(IsFamiliar(guest));

    private void CheckPassword(Guest guest, Func<(bool Right, Account? Made)> check, Action<bool, Account?> then)
    {
        guest.Checking = true;
        Passwords.Check(IsFamiliar(guest), check, (right, made) =>
        {
            guest.Checking = false;
            if (!guest.Closing && _guests.ContainsValue(guest)) then(right, made);
        });
    }

    // ------------------------------------------------------------------------------------------------ places and disk

    private readonly Dictionary<string, (Allowance Visits, Allowance Copies)> _travels = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>By account, because a new connection would begin again.</summary>
    private (Allowance Visits, Allowance Copies) TravelsOf(Guest guest)
        => _travels.TryGetValue(guest.Account!.Name, out var own) ? own : _travels[guest.Account.Name] = (new(VisitsAtOnce, VisitsPerSecond), new(CopiesAtOnce, CopiesPerSecond));

    /// <summary>Each zone that nobody was in costs the server memory for some minutes.</summary>
    private string? WhyNotTravel(Guest guest, string zone)
        => _zones.ContainsKey(zone) || TravelsOf(guest).Visits.Take(1, Now) ? null : "You have been to many zones in a short time. Wait a few seconds.";

    private string? WhyNotOpen(Guest guest) => TravelsOf(guest).Copies.Take(1, Now) ? null : "You have opened many private places in a short time. Wait a minute.";

    /// <summary>Whether an empty zone may not wait any longer, because too many others do.</summary>
    private bool IsOneTooMany(SharedZone zone) => zone.Empty >= EmptyAtLeast && _zones.Values.Count(z => z.Empty > 0 && z.Empty <= zone.Empty) > EmptyZones;

    private const long LeastRoom = 1L << 30;
    private (double At, bool Lacks) _room = (double.MinValue, false);

    /// <summary>The disk is nearly full. Whoever plays already goes on, and nothing new begins.</summary>
    private bool LacksRoom()
    {
        if (Now - _room.At < 60) return _room.Lacks;
        long free = long.MaxValue;
        try { free = new DriveInfo(Path.GetFullPath(_store.Folder)).AvailableFreeSpace; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { }
        _room = (Now, free < LeastRoom);
        if (_room.Lacks) LogOften($"Only {free >> 20} MB are free on the server's disk. Nobody can make a new account or character until there is 1 GB.");
        return _room.Lacks;
    }

    // ------------------------------------------------------------------------------------------------ the host

    private void BlockAddress(string arg, bool block)
    {
        var blocked = _store.Settings.Blocked;
        if (arg == "") { Print(blocked.Count == 0 ? "No address is blocked." : "Blocked: " + string.Join(", ", blocked)); return; }
        if (!System.Net.IPAddress.TryParse(arg, out var ip)) { Print("That is no internet address. The log shows the address of every failed login."); return; }
        string home = Gate.NetworkOf(ip.ToString());
        bool had = blocked.RemoveAll(b => Gate.NetworkOf(b) == home) > 0;
        if (block) blocked.Add(ip.ToString());
        _store.SaveSettings();
        _gate?.Block(ip.ToString(), block);
        if (block) foreach (var guest in _guests.Values.Where(g => g.Way?.Network == home).ToList()) Close(guest, "The host has closed this server to your address.");
        Print(block ? $"Nothing from {ip} gets in any more." : had ? $"{ip} may come in again." : $"{ip} was not blocked.");
    }

    private void SweepGuard()
    {
        if (Now < _nextGuard) return;
        _nextGuard = Now + 5;
        if (_unsaid > 0 && _lines.IsFull(Now)) { Log($"{_unsaid} more lines of that kind were left out."); _unsaid = 0; }
        Passwords.Sweep();
        foreach (string name in _travels.Where(t => t.Value.Visits.IsFull(Now) && t.Value.Copies.IsFull(Now)).Select(t => t.Key).ToList()) _travels.Remove(name);
        if (Now < _nextClean) return;
        _nextClean = Now + 600;
        // Characters who were in the world but never saved leave nothing that anybody could come back to.
        var names = _store.Names.Concat(_guests.Values.Where(g => g.Look != null).Select(g => g.Look!.Name)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (string name in _graves.Keys.Where(n => !names.Contains(n)).ToList()) ForgetGraves(name);
        var ids = _guests.Values.Select(g => g.Character).ToHashSet();
        foreach (string id in _tellMarks.Keys.Where(c => !ids.Contains(c) && !_store.Knows(c)).ToList()) _tellMarks.Remove(id);
    }

    /// <summary>For the command load.</summary>
    private void ShowGuard()
    {
        if (_gate != null) Print($"  Gate: {_gate.Tell()}");
        Print($"  Left of the limits, for whoever came closest: messages {_closest[0]:0%}, questions {_closest[1]:0%}, work {_closest[2]:0%}, answers {_closest[3]:0%}. The longest save had {_longestSave / 1024.0:0.0} of {ServerStore.MostCharacter / 1024} KB");
        Array.Fill(_closest, 1);
        if (Passwords.Checking + Passwords.Failures > 0) Print($"  Logins: {Passwords.Checking} being checked, {Passwords.Failures} counts of wrong tries");
    }
}
