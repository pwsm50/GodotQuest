using System.Net;
using System.Net.Sockets;

namespace CampCheck.Net;

/// <summary>What the server remembers of the computers that an account has played from. Only scrambled values, so two can be compared but none can be read.</summary>
internal sealed class Trace
{
    private const int MostEach = 4;
    public DateTime Seen { get; set; }
    /// <summary>By the kind of trait, the latest ones last.</summary>
    public Dictionary<string, List<string>> Values { get; set; } = new();
    /// <summary>Accounts that the host has looked at and found to be somebody else.</summary>
    public List<string> Cleared { get; set; } = [];

    internal void Add(string kind, string value)
    {
        if (!Values.TryGetValue(kind, out var known)) Values[kind] = known = [];
        known.Remove(value);
        known.Add(value);
        if (known.Count > MostEach) known.RemoveAt(0);
    }

    internal bool Shares(Trace other, string kind) => Values.TryGetValue(kind, out var mine) && other.Values.TryGetValue(kind, out var theirs) && mine.Intersect(theirs).Any();
}

/// <summary>
/// How much one account looks like another. No single point proves anything, so they are weighed together, and what many players share counts for little.
/// People of one home share the address and often the kind of computer, so those two alone never make more than a weak likeness.
/// </summary>
internal static class Likeness
{
    internal const string Address = "address", Network = "network";
    /// <summary>From here on the host hears of it, and from here on it is likely.</summary>
    internal const double Weak = 3.5, Strong = 6;
    private const double MostHome = 2, MostMachine = 3, MostNames = 3.5;

    private enum Group { Same, Home, Machine }
    private static readonly (string Kind, string Name, Group Group, double Weight)[] Points =
    [
        (Traits.Computer, "the same computer", Group.Same, 5), (Traits.Installation, "the same installation of the game", Group.Same, 5),
        (Address, "the same internet address", Group.Home, 2), (Network, "a neighboring internet address", Group.Home, .8),
        (Traits.Screens, "the same screens", Group.Machine, 1), (Traits.Graphics, "the same graphics card", Group.Machine, .8), (Traits.Processor, "the same processor", Group.Machine, .8),
        (Traits.Memory, "as much memory", Group.Machine, .3), (Traits.System, "the same version of the system", Group.Machine, .3), (Traits.Clock, "the same time zone", Group.Machine, .2), (Traits.Language, "the same language", Group.Machine, .2),
    ];

    internal static bool Knows(string kind) => kind is not (Address or Network) && Points.Any(p => p.Kind == kind);

    /// <param name="Points">How alike they are, as a sum of weights.</param>
    internal sealed record Match(double Points, List<string> Alike, List<string> Different)
    {
        internal CheatGrade Grade => Points >= Strong ? CheatGrade.Likely : CheatGrade.Unclear;
    }

    /// <param name="others">The traces of all accounts that are neither of the two and not banned. What many of them share too says little.</param>
    internal static Match Compare(Trace mine, IEnumerable<string> myNames, Trace banned, IEnumerable<string> bannedNames, IReadOnlyCollection<Trace> others)
    {
        var (alike, different) = (new List<string>(), new List<string>());
        var sums = new Dictionary<Group, double>();
        foreach (var (kind, name, group, weight) in Points)
        {
            if (!mine.Values.ContainsKey(kind) || !banned.Values.ContainsKey(kind)) continue;
            if (!mine.Shares(banned, kind)) { if (kind != Network) different.Add(name); continue; }
            // The network says nothing more once the address is the same.
            if (kind == Network && mine.Shares(banned, Address)) continue;
            int with = others.Count(o => o.Shares(banned, kind));
            // One or two others prove nothing about how common something is.
            double common = group == Group.Same ? 0 : (double)with / (others.Count + 3);
            alike.Add(with > 0 && group != Group.Same ? $"{name} (also true of {with} more)" : name);
            sums[group] = sums.GetValueOrDefault(group) + weight * (1 - common);
        }
        double names = 0;
        foreach (string a in myNames.Distinct(StringComparer.OrdinalIgnoreCase))
            foreach (string b in bannedNames.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                double near = Near(a, b);
                if (near == 0) continue;
                alike.Add($"the name {a}, like {b}");
                names += near;
            }
        double points = sums.GetValueOrDefault(Group.Same) + Math.Min(MostHome, sums.GetValueOrDefault(Group.Home)) + Math.Min(MostMachine, sums.GetValueOrDefault(Group.Machine)) + Math.Min(MostNames, names);
        // A home with two computers of a kind is no more than a weak likeness.
        if (!sums.ContainsKey(Group.Same) && names == 0) points = Math.Min(points, Strong - .5);
        return new(points, alike, different);
    }

    /// <summary>2.5 for the same name but for digits, 1.5 for one that is nearly the same or holds the other, else 0.</summary>
    internal static double Near(string a, string b)
    {
        a = Letters(a);
        b = Letters(b);
        if (a.Length < 3 || b.Length < 3) return 0;
        if (a == b) return 2.5;
        var (shorter, longer) = a.Length < b.Length ? (a, b) : (b, a);
        if (shorter.Length >= 5 && longer.Contains(shorter)) return 1.5;
        return shorter.Length >= 5 && Apart(a, b) == 1 ? 1.5 : 0;
    }

    /// <summary>Digits that stand for letters count as those, and the rest of the digits go.</summary>
    private static string Letters(string name)
    {
        name = name.ToLowerInvariant().TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
        return new([.. name.Select(c => c switch { '0' => 'o', '1' => 'i', '3' => 'e', '4' => 'a', '5' => 's', '7' => 't', _ => c }).Where(char.IsLetter)]);
    }

    private static int Apart(string a, string b)
    {
        var row = Enumerable.Range(0, b.Length + 1).ToArray();
        for (int i = 1; i <= a.Length; i++)
        {
            int corner = row[0];
            row[0] = i;
            for (int j = 1; j <= b.Length; j++)
                (corner, row[j]) = (row[j], Math.Min(Math.Min(row[j], row[j - 1]) + 1, corner + (a[i - 1] == b[j - 1] ? 0 : 1)));
        }
        return row[b.Length];
    }

    /// <summary>The part of an address that a provider's customers of one place often share, or nothing for one in the home.</summary>
    internal static string NetworkOf(string address)
    {
        if (!IPAddress.TryParse(address, out var ip) || FrontDoor.IsShared(ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4().ToString() : address) && ip.AddressFamily == AddressFamily.InterNetwork) return "";
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        byte[] b = ip.GetAddressBytes();
        return ip.AddressFamily == AddressFamily.InterNetwork ? $"{b[0]}.{b[1]}.{b[2]}" : IPAddress.IsLoopback(ip) || ip.IsIPv6LinkLocal || ip.IsIPv6UniqueLocal ? "" : Convert.ToHexString(b[..6]);
    }
}
