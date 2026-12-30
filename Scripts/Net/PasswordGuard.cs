using Godot;

namespace CampCheck.Net;

/// <summary>
/// Slows down guessing of passwords, for a game server and for the login server. Everything but the hashing happens on the main thread.
/// docs/reference/server-attacks.md.
/// </summary>
/// <param name="now">Seconds.</param>
/// <param name="lastHome">The address where an account was last used, or null.</param>
/// <param name="log">For lines that a stranger can cause again and again.</param>
/// <param name="later">Runs something on the main thread.</param>
internal sealed class PasswordGuard(Func<double> now, Func<string, string?> lastHome, Action<string> log, Action<Action> later)
{
    private const int FreeTries = 3, FreeTriesOfHome = 10, TriesFromEverywhere = 10;
    private const double LongestWait = 300, ForgetSeconds = 900, StrangeWait = 30;
    private const string Everywhere = "*";
    /// <summary>By home and account. Without an account: all of that home. Without a home: everybody who tries that account.</summary>
    private readonly Dictionary<(string Home, string Account), (int Times, double Until, double At)> _failures = new();

    /// <summary>Counts of wrong tries, and passwords that are being checked.</summary>
    internal int Failures => _failures.Count;
    internal int Checking => _checks.Sum();

    /// <summary>Why nobody from there may try that account now, or null. Before the password is looked at, so that guesses cost nothing.</summary>
    internal string? WhyWait(string address, string name)
    {
        string home = Gate.NetworkOf(address), account = name.ToLowerInvariant();
        double until = Math.Max(_failures.GetValueOrDefault((home, "")).Until, account == "" ? 0 : _failures.GetValueOrDefault((home, account)).Until);
        // Many homes that guess one password together. Whoever owns the account still gets in from where they last were.
        if (account != "" && !(lastHome(name) is { Length: > 0 } known && Gate.NetworkOf(known) == home)) until = Math.Max(until, _failures.GetValueOrDefault((Everywhere, account)).Until);
        return until > now() ? $"Too many wrong tries. Wait {Math.Ceiling(until - now())} seconds." : null;
    }

    internal void Note(string address, string why, string name = "")
    {
        string home = Gate.NetworkOf(address), account = name.ToLowerInvariant();
        // The wait doubles, up to five minutes.
        static double Wait(int times, int free) => times < free ? 0 : Math.Min(LongestWait, 5 * Math.Pow(2, Math.Min(20, times - free)));
        void Count((string, string) of, Func<int, double> wait)
        {
            int times = _failures.GetValueOrDefault(of).Times + 1;
            _failures[of] = (times, now() + wait(times), now());
        }
        // A family shares its address, so one who has forgotten a password does not lock out the others at once.
        Count((home, ""), times => Wait(times, account == "" ? FreeTries : FreeTriesOfHome));
        if (account != "")
        {
            Count((home, account), times => Wait(times, FreeTries));
            Count((Everywhere, account), times => times < TriesFromEverywhere ? 0 : StrangeWait);
        }
        log($"A login from {address} failed: {why}");
    }

    /// <summary>They knew the password in the end. Only the tries for this account are forgiven, or an own account would pay for guesses at others.</summary>
    internal void Forget(string address, string name)
    {
        string home = Gate.NetworkOf(address);
        if (!_failures.Remove((home, name.ToLowerInvariant()), out var own) || !_failures.TryGetValue((home, ""), out var all)) return;
        if (all.Times <= own.Times) _failures.Remove((home, ""));
        else _failures[(home, "")] = all with { Times = all.Times - own.Times };
    }

    internal void Sweep()
    {
        foreach (var of in _failures.Where(f => now() - Math.Max(f.Value.At, f.Value.Until) > ForgetSeconds).Select(f => f.Key).ToList()) _failures.Remove(of);
    }

    private const int MostChecks = 40;
    /// <summary>Homes that somebody has logged in from before have a queue of their own, so strangers cannot hold them up.</summary>
    private readonly SemaphoreSlim[] _hashing = [new(1), new(1)];
    private readonly int[] _checks = new int[2];

    internal bool IsCrowded(bool familiar) => _checks[familiar ? 1 : 0] >= MostChecks;

    /// <summary>Checking a password is slow on purpose, so other threads do it, one at a time in each queue.</summary>
    internal void Check(bool familiar, Func<(bool Right, Account? Made)> check, Action<bool, Account?> then)
    {
        int queue = familiar ? 1 : 0;
        _checks[queue]++;
        Task.Run(async () =>
        {
            (bool Right, Account? Made) found = default;
            await _hashing[queue].WaitAsync();
            try { found = check(); }
            catch (Exception ex) { later(() => GD.PushError($"A password could not be checked: {ex}")); }
            finally
            {
                _hashing[queue].Release();
                later(() =>
                {
                    _checks[queue]--;
                    then(found.Right, found.Made);
                });
            }
        });
    }
}
