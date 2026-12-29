using System.Security.Cryptography;
using System.Text;

namespace CampCheck.Net;

// Private tells are nobody's business but the players'. The server keeps no text of them. Somebody who asks the staff for help can let it read
// their tells with somebody, whole, from a moment that they choose. The staff never gets to see anything else, and the player hears who has opened them.
// docs/reference/game-masters.md, "Private tells".
internal sealed partial class GameServer
{
    private const int MostMarks = 1000, MostShared = 500;

    /// <summary>By character: a mark of each tell that they have sent or received. It proves a tell that they show, but nobody can read the tell from it.</summary>
    private readonly Dictionary<string, List<(DateTime At, string With, byte[] Mark)>> _tellMarks = new();
    /// <summary>New with each start and never written down, so that the marks are worth nothing to anybody.</summary>
    private readonly byte[] _tellKey = RandomNumberGenerator.GetBytes(32);
    /// <summary>The petitions whose tells the host has opened on the settings page.</summary>
    private readonly HashSet<int> _pageOpened = [];
    private bool _fromPage;

    private byte[] MarkOf(string from, string to, string text) => HMACSHA256.HashData(_tellKey, Encoding.UTF8.GetBytes($"{from.ToLowerInvariant()}\n{to.ToLowerInvariant()}\n{text}"));

    /// <summary>A tell has reached somebody.</summary>
    private void MarkTell(Guest from, Guest to, string text)
    {
        byte[] mark = MarkOf(from.Look!.Name, to.Look!.Name, text);
        void Keep(string character, string with)
        {
            if (!_tellMarks.TryGetValue(character, out var all)) _tellMarks[character] = all = [];
            all.Add((DateTime.UtcNow, with, mark));
            if (all.Count > MostMarks) all.RemoveAt(0);
        }
        Keep(from.Character, to.Look.Name);
        if (to != from) Keep(to.Character, from.Look.Name);
        // Their own game remembers it now, and only there.
        Send(from, Msg.TellSent, w => { w.Write(to.Look.Name); w.Write(text); });
    }

    /// <summary>The player has decided which tells the staff may read. It replaces what they allowed before, and nothing at all takes everything back.</summary>
    private void ShareTells(Guest guest, BinaryReader r)
    {
        int number = r.ReadInt32(), count = r.ReadUInt16();
        var wanted = new List<(string With, bool Mine, string Text)>();
        for (int i = 0; i < count && i < MostShared; i++) wanted.Add((r.ReadShort(), r.ReadBoolean(), r.ReadShort(Wire.MaxChat)));
        if (guest.Look == null || guest.Body != null) return;
        void Say(string text) => Tell([guest], text);
        var one = number == 0 ? _store.Petitions.LastOrDefault(p => p.IsOpen && p.Character == guest.Character) : _store.Petitions.FirstOrDefault(p => p.Number == number && p.IsOpen && p.Character == guest.Character);
        if (one == null) { Say("You have no open petition to share tells with. Write one with /petition or /report first."); return; }
        if (wanted.Count == 0) { TakeBackTells(one, Say); return; }
        string me = guest.Look.Name;
        var marks = _tellMarks.GetValueOrDefault(guest.Character) ?? [];
        var found = new List<(int At, SharedTell Tell)>();
        // Whoever shares a conversation shares all of it since some moment, both sides. Something missing in between, which only a changed game
        // could send, or a line that was never written, and the older part is not taken.
        foreach (var talk in wanted.GroupBy(t => t.With, StringComparer.OrdinalIgnoreCase))
        {
            var whole = Enumerable.Range(0, marks.Count).Where(i => marks[i].With.Equals(talk.Key, StringComparison.OrdinalIgnoreCase)).ToList();
            var said = talk.Select(t => (Tell: t, Mark: t.Mine ? MarkOf(me, t.With, t.Text) : MarkOf(t.With, me, t.Text))).ToList();
            for (int skip = 0; skip < said.Count; skip++)
            {
                int many = said.Count - skip, first = whole.Count - many;
                while (first >= 0 && !Enumerable.Range(0, many).All(k => marks[whole[first + k]].Mark.AsSpan().SequenceEqual(said[skip + k].Mark))) first--;
                if (first < 0) continue;
                // Mostly tells that came while the player was still deciding.
                int newer = whole.Count - first - many;
                for (int k = 0; k < many; k++)
                {
                    var (at, with, _) = marks[whole[first + k]];
                    found.Add((whole[first + k], new(at, with, said[skip + k].Tell.Mine, said[skip + k].Tell.Text, k == many - 1 ? newer : 0)));
                }
                break;
            }
        }
        found.Sort((a, b) => a.At.CompareTo(b.At));
        if (found.Count == 0) { Say("The server could not confirm these tells, so nothing was shared. It cannot confirm tells from before its last start."); return; }
        _store.Share(one.Number, found.ConvertAll(f => f.Tell));
        Unread(one.Number);
        one.ReadBy.Clear();
        Changed();
        string names = string.Join(", ", found.Select(f => f.Tell.With).Distinct());
        NoteDeed(guest, "lets the staff read tells for", null, $"petition {one.Number}", $"{found.Count}, with {names}");
        Tell(StaffHere.Where(g => g != guest && SeenBy(g).Contains(one)).ToList(), $"{me} lets you read {Tells(found.Count)} with {names} for petition {one.Number}.");
        Say($"The staff can now read {Tells(found.Count)} with {names} for petition {one.Number}, and no others.{(found.Count < wanted.Count ? $" The server could not confirm {wanted.Count - found.Count} older ones, so those stay private." : "")} /sharetells off takes them back.");
    }

    private static string Tells(int count) => count == 1 ? "1 private tell" : $"{count} private tells";

    private void TakeBackTells(Petition one, Action<string> say)
    {
        if (!_store.Unshare(one.Number)) { say($"No private tells are shared for petition {one.Number}."); return; }
        Unread(one.Number);
        Changed();
        _store.LogStaff($"{one.Name} takes back the tells for petition {one.Number}");
        say($"The tells for petition {one.Number} are private again and deleted from the server.{(one.ReadBy.Count == 0 ? " Nobody had opened them." : $" They were opened by {string.Join(", ", one.ReadBy)}.")}");
    }

    private void Unread(int number)
    {
        _pageOpened.Remove(number);
        foreach (var g in _guests.Values) g.OpenedTells.Remove(number);
    }

    /// <summary>Somebody of the staff opens what the player has allowed. The player hears of it each time.</summary>
    private void OpenTells(Guest? by, Petition one, Action<string> say)
    {
        var shared = _store.SharedFor(one.Number);
        if (shared.Count == 0) { say($"{one.Name} has not let anybody read private tells for petition {one.Number}. Only they can allow it, with /sharetells."); return; }
        // The server's window is written to a file, and private words must not end up there.
        if (by == null && !_fromPage) { say("Private tells are not shown in this window, because it is kept in a file. Open them on the page: settings"); return; }
        // Only in the window: what stands in the chat goes into the chat log of their computer.
        if (by is { WatchesPetitions: false }) { say("Open the window with /petitions to read them there."); return; }
        if (!(by == null ? _pageOpened.Add(one.Number) : by.OpenedTells.Add(one.Number))) { say("They are open already."); return; }
        string who = by == null ? "the host" : $"{by.Look!.Name}, {Staff.Name(RankOf(by))}";
        if (!one.ReadBy.Contains(who)) one.ReadBy.Add(who);
        Changed();
        NoteDeed(by, "opens the shared tells of", null, $"petition {one.Number} of {one.Name}", "");
        News(one, $"{char.ToUpper(who[0])}{who[1..]}{(by == null ? "" : ",")} has opened the {Tells(shared.Count)} that you shared for petition {one.Number}.");
        say($"{Tells(shared.Count)} that {one.Name} lets you read. {one.Name} hears that you have opened them.");
    }

    private static List<string> Written(Petition one, IReadOnlyList<SharedTell> shared)
    {
        var lines = new List<string>();
        foreach (var t in shared)
        {
            lines.Add($"{t.At:yyyy-MM-dd HH:mm:ss} UTC  {(t.Mine ? one.Name : t.With)} to {(t.Mine ? t.With : one.Name)}: {t.Text}");
            if (t.Newer > 0) lines.Add($"({t.Newer} newer with {t.With} are not among these)");
        }
        return lines;
    }

    private void News(Petition one, string news)
    {
        if (GuestPlaying(one.Character) is { Body: null } here) Tell([here], news);
        else if (_store.AccountWith(one.Character) is { } account) _store.Leave(account, news);
    }

    private List<StaffView.SharedWith> SharedOf(Petition p) => _store.SharedFor(p.Number).GroupBy(t => t.With).Select(g => new StaffView.SharedWith(g.Key, g.Count(), g.First().At, g.Last().At)).ToList();
}
