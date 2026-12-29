using CampCheck.Game.Combat;
using CampCheck.Shared;

namespace CampCheck.Game.Content;

/// <summary>
/// An entrance at which players may have a raid to themselves. Behind it is a private copy of the zone, with only the boss in it or with
/// everybody. docs/reference/raid-copies.md.
/// </summary>
/// <param name="Zone">The zone that is copied.</param>
/// <param name="Name">What the window at the entrance and the lists of players call it.</param>
/// <param name="In">Where players stand when they come in.</param>
/// <param name="Out">Where they stand after leaving. It is also in front of the entrance.</param>
internal sealed record RaidGate(string Key, string Zone, string Name, SpellDestination In, SpellDestination Out)
{
    /// <summary>The bosses, by creature type. Whoever has beaten one waits before fighting it in a copy again.</summary>
    internal int[] Bosses { get; init; } = [];
    /// <summary>The door that is clicked, or 0 for a crystal in front of the entrance.</summary>
    internal int Door { get; init; }
    internal SpellDestination? Crystal { get; init; }
    /// <summary>Everybody lives in the copy, not only the bosses.</summary>
    internal bool Whole { get; init; }
    /// <summary>In a copy the boss notices nobody farther away than this, in EverQuest's units, or 0 for its usual range.</summary>
    internal float WakeUnits { get; init; }
}

internal static class RaidGates
{
    private const string Nagafen = "soldungb", Vox = "permafrost", Phinigel = "kedge";

    // Measured on the zones' own ground. The headings are EverQuest's, of 512 steps.
    internal static readonly RaidGate[] All =
    [
        // The bridge to his room is about 100 units long, and its middle is 146 away from him.
        new("nagafen", Nagafen, "Nagafen's Lair", new(Nagafen, -824, -1187, 75, 256), new(Nagafen, -824, -1155, 69, 0)) { Bosses = [32040], Door = 4, WakeUnits = 146 },
        // Behind the rock is a long tunnel. The mouth of her room is about 120 away from her.
        new("vox", Vox, "Vox's Lair", new(Vox, -324, 308, 0, 128), new(Vox, -368, 308, 0, 384)) { Bosses = [73057], Door = 28, WakeUnits = 110 },
        // In the passage above the shaft that leads down to his room, where he notices nobody.
        new("phinigel", Phinigel, "Phinigel's Chamber", new(Phinigel, 46, 0, -77, 128), new(Phinigel, 33, 24, -77, 256)) { Bosses = [64001], Crystal = new(Phinigel, 33, 0, -77, 0) },
    ];

    internal static RaidGate? Of(string key) => All.FirstOrDefault(g => g.Key == key);
    internal static IEnumerable<RaidGate> In(string zone) => All.Where(g => g.Out.Zone == zone);
}

/// <summary>
/// The name of one private copy of a zone, such as "soldungb~nagafen~k3f9". It stands wherever the game and the server tell places apart:
/// who is near whom, corpses, saved zones. Everything about the zone itself goes by the plain code.
/// </summary>
internal static class ZoneCopy
{
    private const char Mark = '~';
    private static int _made;

    internal static bool Is(string place) => place.Contains(Mark);
    /// <summary>The zone that this is, whether it is a copy or not.</summary>
    internal static string CodeOf(string place) => place.IndexOf(Mark) is >= 0 and var at ? place[..at] : place;
    /// <summary>What a place is called where places are compared. Copies keep their own name.</summary>
    internal static string KeyOf(string place) => Is(place) ? place : EqAssetsIndex.CleanKey(place);
    internal static RaidGate? GateOf(string place) => place.Split(Mark) is [var zone, var key, _] && RaidGates.Of(key) is { } gate && gate.Zone == zone ? gate : null;

    /// <summary>A name that no copy has had before, also not before the server was started again.</summary>
    internal static string Make(RaidGate gate) => $"{gate.Zone}{Mark}{gate.Key}{Mark}{DateTimeOffset.UtcNow.ToUnixTimeSeconds():x}{++_made:x4}";
    /// <summary>When it was made, or the beginning of time for something that is no copy.</summary>
    internal static DateTimeOffset MadeAt(string place)
        => place.Split(Mark) is [_, _, { Length: > 4 } tail] && long.TryParse(tail[..^4], System.Globalization.NumberStyles.HexNumber, null, out long at) && at is > 0 and < 100_000_000_000
            ? DateTimeOffset.FromUnixTimeSeconds(at) : DateTimeOffset.UnixEpoch;
}

/// <summary>Rules of private copies that a server and a private world share.</summary>
internal static class RaidCopies
{
    /// <summary>An empty copy stays this long, so that the dead can come back to it.</summary>
    internal const double KeptSeconds = 30 * 60;
    internal const int WaitHours = 72, MostWaitHours = 24 * 30;
    internal const string Gone = "That private lair is no longer there.";

    /// <summary>Which of the bosses somebody still has to wait for, and how long, in seconds.</summary>
    internal static List<(int Boss, double Seconds)> Waits(RaidGate gate, IReadOnlyDictionary<int, long>? until)
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        return gate.Bosses.Where(b => until?.GetValueOrDefault(b) > now).Select(b => (b, (until![b] - now) / 1000.0)).ToList();
    }

    /// <summary>Why somebody cannot open a new copy, or null. It is enough that one boss is left for them.</summary>
    internal static string? WhyNotOpen(RaidGate gate, IReadOnlyDictionary<int, long>? until)
    {
        var waits = Waits(gate, until);
        return gate.Bosses.Length > 0 && waits.Count == gate.Bosses.Length ? Wait(gate, waits) : null;
    }

    internal static string Wait(RaidGate gate, List<(int Boss, double Seconds)> waits)
        => $"You have beaten {(gate.Bosses.Length == 1 ? "this boss" : "a boss of this place")}. You can enter {gate.Name} in private again in {Social.Persona.Span(waits.Min(w => w.Seconds))}.";
}
