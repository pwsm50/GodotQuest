using Godot;

namespace CampCheck.Net;

// Banned players who come back with a new account. The server weighs what the two have in common and tells the host. It never turns anybody away
// for a likeness, because a brother on the same computer looks the same. docs/reference/anti-cheat.md.
internal sealed partial class GameServer
{
    /// <summary>The game has told which computer it runs on. Kept scrambled, only for comparing.</summary>
    private void TakeTraits(Guest guest, BinaryReader r)
    {
        int count = r.ReadByte();
        if (count > Traits.Most) throw new InvalidDataException("It tells too much about itself.");
        var told = Enumerable.Range(0, count).Select(_ => (Kind: r.ReadShort(), Value: r.ReadShort(Traits.MostLetters))).ToList();
        if (WatchMode == 0 || guest.Account is not { } account) return;
        var trace = _store.TraceOf(account);
        trace.Seen = DateTime.UtcNow;
        // Nothing but what this server compares is kept.
        foreach (var (kind, value) in told.Where(t => t.Value != "" && Likeness.Knows(t.Kind))) trace.Add(kind, _store.Scramble(value));
        if (Likeness.NetworkOf(guest.Address) is { Length: > 0 } network)
        {
            trace.Add(Likeness.Address, _store.Scramble(guest.Address));
            trace.Add(Likeness.Network, _store.Scramble(network));
        }
        _store.SaveTraces();
        LookForEvader(guest);
    }

    private IEnumerable<string> NamesOf(Account account) => _store.Of(account).Select(c => c.Draft.Name).Append(account.Name);

    private IEnumerable<(Account Banned, Likeness.Match Match)> BannedLike(Account account, string playing = "")
    {
        if (account.Banned || _store.FindTrace(account) is not { } mine) yield break;
        var others = _store.Accounts.Where(a => !a.Banned && a != account).Select(_store.FindTrace).OfType<Trace>().ToList();
        var names = NamesOf(account).Append(playing).Where(n => n != "").ToList();
        foreach (var banned in _store.Accounts.Where(a => a.Banned && !mine.Cleared.Contains(a.Name)))
            if (Likeness.Compare(mine, names, _store.FindTrace(banned) ?? new(), NamesOf(banned), others) is { Points: >= Likeness.Weak } match) yield return (banned, match);
    }

    /// <summary>After the login, and again under every character's name.</summary>
    private void LookForEvader(Guest guest)
    {
        if (WatchMode == 0 || guest.Account is not { Debug: false } account) return;
        var (banned, match) = BannedLike(account, guest.Look?.Name ?? "").OrderByDescending(m => m.Match.Points).FirstOrDefault();
        if (banned == null || Book.Open.Any(c => c.Kind == CheatKind.Evasion && c.Account == account.Name && c.Other == banned.Name && c.Grade >= match.Grade)) return;
        string text = $"Looks like {banned.Name}{(banned.BanReason == "" ? "" : $", banned for: {banned.BanReason.TrimEnd('.')}")}. Alike: {string.Join(", ", match.Alike)}."
            + (match.Different.Count == 0 ? "" : $" Not alike: {string.Join(", ", match.Different)}.");
        Suspect(guest, CheatKind.Evasion, match.Grade, text, false, other: banned.Name);
    }

    /// <summary>Right after a ban: who else may be the same person.</summary>
    private void ShowAlike(Account banned)
    {
        // Whoever of them is here gets a report now, the others when they come back.
        foreach (var guest in _guests.Values.ToList()) LookForEvader(guest);
        var alike = _store.Accounts.Where(a => a != banned && !a.Banned).SelectMany(a => BannedLike(a).Where(m => m.Banned == banned).Select(m => (Account: a, m.Match))).OrderByDescending(m => m.Match.Points).ToList();
        if (alike.Count == 0) return;
        GD.Print("These accounts have much in common with that one. It may be the same person, or somebody in the same home:");
        foreach (var (account, match) in alike) GD.Print($"  {account.Name}, {CaseBook.Sure(match.Grade)}: {string.Join(", ", match.Alike)}");
    }
}
