using Godot;

namespace CampCheck.Net;

// Lost connections and bans. Whoever loses the connection keeps the place in the group and raid for a while, and comes back with the key
// that the game got at the login. docs/reference/online.md.
internal sealed partial class GameServer
{
    private const double PlaceSeconds = 240;

    /// <summary>By account: the number and the character that wait for the player.</summary>
    private readonly Dictionary<string, (ushort Id, string Name, double Until)> _held = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>False when they were not in the world, or left on purpose.</summary>
    private bool HoldPlace(Guest guest, int word)
    {
        if (guest.Look == null || guest.Account == null || guest.Closing || word == Wire.Goodbye) return false;
        _held[guest.Account.Name] = (guest.Id, guest.Look.Name, Now + PlaceSeconds);
        // Nobody else takes their place in a private raid.
        if (_copies.TryGetValue(guest.Zone, out var copy)) copy.Coming[guest.Character] = Now + PlaceSeconds;
        Depart(guest, dropped: true);
        return true;
    }

    private void SweepPlaces()
    {
        foreach (var (account, place) in _held.Where(h => h.Value.Until < Now).ToList())
        {
            _held.Remove(account);
            // They have logged in, but play somebody else or nobody yet.
            LeaveParties(place.Id);
            Tell(MayHearOf(_store.CharacterNamed(place.Name) ?? "").ToList(), $"{place.Name} has gone offline.");
        }
    }

    private void Resume(Guest guest, string key)
    {
        if (guest.Checking || guest.Account != null) return;
        if (WhyWait(guest.Address, "") != null || key.Length == 0 || _store.ByKey(key) is not { } account)
        {
            Fail(guest, "You have to log in again.");
            return;
        }
        if (account.Banned) { Send(guest, Msg.Refused, w => w.Write(BanText(account))); return; }
        if (SuspendText(account) is { } suspended) { Send(guest, Msg.Refused, w => w.Write(suspended)); return; }
        Accept(guest, account, resumes: true);
    }

    /// <summary>The game often notices a lost connection before the server does.</summary>
    private void TakeOver(Guest guest, Account account)
    {
        foreach (var (peer, old) in _guests.Where(g => g.Value != guest && g.Value.Account == account && !g.Value.Closing).ToList())
        {
            _guests.Remove(peer);
            if (!HoldPlace(old, 0)) Depart(old);
            if (old.Peer.IsActive()) old.Peer.Reset();
            if (old.Way != null) _gate?.End(old.Way);
        }
    }

    private static string BanText(Account account) => "The host has banned you from this server." + (account.BanReason == "" ? "" : " " + account.BanReason);

    private void BanSomebody(string arg)
    {
        string[] words = arg.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        // Somebody who is playing may not have been saved yet.
        var account = words.Length == 0 ? null : _guests.Values.FirstOrDefault(g => g.Look?.Name.Equals(words[0], StringComparison.OrdinalIgnoreCase) == true)?.Account ?? _store.Owner(words[0]);
        if (account == null) { GD.Print("Use: ban <account or character> [reason]"); return; }
        string reason = Plainly(words.ElementAtOrDefault(1) ?? "");
        _store.Ban(account, true, reason.Length > 200 ? reason[..200] : reason);
        foreach (var g in _guests.Values.Where(g => g.Account == account).ToList()) Close(g, BanText(account));
        if (_held.TryGetValue(account.Name, out var place)) _held[account.Name] = place with { Until = 0 };
        NoteDeed(null, "bans", account, words[0], reason);
        ShowAlike(account);
        GD.Print("They cannot make a new account from the same address either. From another one they still can.\nTo make that harder, type serverpassword and a password that they do not know. Existing players do not need it.");
    }
}
