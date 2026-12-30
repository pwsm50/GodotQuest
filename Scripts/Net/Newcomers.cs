namespace CampCheck.Net;

/// <summary>How many accounts can be made in a day, so that a stranger cannot fill the server's disk. In memory only, so a restart begins anew.</summary>
internal sealed class Newcomers
{
    /// <summary>Estimates: a large family behind one address, and a busy first evening.</summary>
    internal const int Each = 6, All = 50;
    private const double Day = 86_400;
    private readonly List<(string Address, double At)> _made = [];

    /// <summary>Counts a new account, or says why there can be none.</summary>
    internal string? Admit(string address, double now)
    {
        bool shared = FrontDoor.IsShared(address);
        address = Gate.NetworkOf(address);
        _made.RemoveAll(m => now - m.At >= Day);
        if (_made.Count >= All) return "This server takes no more new accounts today. Try again tomorrow.";
        // The home of the host, where many may sit behind one address.
        if (!shared && _made.Count(m => m.Address == address) >= Each) return "Too many accounts were made from your address today. Try again tomorrow.";
        _made.Add((address, now));
        return null;
    }
}
