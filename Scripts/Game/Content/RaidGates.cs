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
    internal int[] Bosses { get => _bosses ??= Whole ? Everybody(Zone) : []; init => _bosses = value; }
    private int[]? _bosses;
    /// <summary>The door that is clicked, or 0 for a crystal in front of the entrance.</summary>
    internal int Door { get; init; }
    internal SpellDestination? Crystal { get; init; }
    /// <summary>Everybody lives in the copy, not only the bosses.</summary>
    internal bool Whole { get; init; }
    /// <summary>The wait after a victory that the host cannot change, or 0 for the usual one.</summary>
    internal int WaitHours { get; init; }
    /// <summary>In a copy the boss notices nobody farther away than this, in EverQuest's units, or 0 for its usual range.</summary>
    internal float WakeUnits { get; init; }

    /// <summary>All raid bosses of a zone, also those that a script or another death brings.</summary>
    private static int[] Everybody(string zone)
    {
        var types = (ZonePopulation.Load(zone) ?? ZonePopulation.LoadQuests(zone)).Types.Values;
        return types.Where(t => t.Raid || RaidMobs.Find(t.Id) != null).Select(t => t.Id).Order().ToArray();
    }
}

internal static class RaidGates
{
    private const string Nagafen = "soldungb", Vox = "permafrost", Phinigel = "kedge";
    internal const string Egg = "arena";
    /// <summary>Stands for the victory over both dragons in the Arena, because each alone has a lair with a wait of its own.</summary>
    internal const int BothDragons = -1;

    // Measured on the zones' own ground. The headings are EverQuest's, of 512 steps.
    internal static readonly RaidGate[] All =
    [
        // The bridge to his room is about 100 units long, and its middle is 146 away from him.
        new("nagafen", Nagafen, "Nagafen's Lair", new(Nagafen, -824, -1187, 75, 256), new(Nagafen, -824, -1155, 69, 0)) { Bosses = [32040], Door = 4, WakeUnits = 146 },
        // Behind the rock is a long tunnel. The mouth of her room is about 120 away from her.
        new("vox", Vox, "Vox's Lair", new(Vox, -324, 308, 0, 128), new(Vox, -368, 308, 0, 384)) { Bosses = [73057], Door = 28, WakeUnits = 110 },
        // In the passage above the shaft that leads down to his room, where he notices nobody.
        new("phinigel", Phinigel, "Phinigel's Chamber", new(Phinigel, 46, 0, -77, 128), new(Phinigel, 33, 24, -77, 256)) { Bosses = [64001], Crystal = new(Phinigel, 33, 0, -77, 0) },
        // The rock at the bottom of the Hole. He is about 240 away from it.
        new("yael", "hole", "Master Yael's Lair", new("hole", 436, 644, -910, 384), new("hole", 512, 642, -910, 128)) { Bosses = [39138], Door = 181, WakeUnits = 120 },
        // Nagafen and Vox together. The prismatic egg is the entrance, and in the copy it calls them.
        new(Egg, "arena", "The Arena", new("arena", 990, -32, 0, 384), new("arena", 990, -32, 0, 384)) { Bosses = [BothDragons], Whole = true, WaitHours = 24 },
        // Raid zones, asked for on the way in. They have no entrance of their own, only a place in front, where the way out leads or the way in begins.
        WholeZone("fear", "fearplane", "Plane of Fear", new("feerrott", 2605, -2288, 1, 462)),
        // No way leads out of Hate. East Freeport is where those who fall from the Plane of Sky land.
        WholeZone("hate", "hateplane", "Plane of Hate", new("freporte", -1570, -25, 20, 0)),
        WholeZone("sky", "airplane", "Plane of Sky", new("freporte", -1570, -25, 20, 0)),
        WholeZone("veeshan", "veeshan", "Veeshan's Peak", new("skyfire", 785, -3095, -158, 462)),
        WholeZone("growth", "growthplane", "Plane of Growth", new("wakening", -1040, 468, -25, 379)),
        WholeZone("temple", "templeveeshan", "Temple of Veeshan", new("westwastes", 695, 1283, -192, 256)),
        WholeZone("sleeper", "sleeper", "Sleeper's Tomb", new("eastwastes", 133, -7279, 161, 204)),
        WholeZone("vexthal", "vexthal", "Vex Thal", new("umbral", -741, -1451, 12, 253)),
        WholeZone("terris", "nightmareb", "Lair of Terris Thule", new("ponightmare", -1904, 198, 126, 379)),
        WholeZone("marr", "hohonorb", "Temple of Marr", new("hohonora", 104, 2, 4, 128)),
        WholeZone("fire", "pofire", "Plane of Fire", new("potranquility", -2100, 255, -928, 128)),
        WholeZone("air", "poair", "Plane of Air", new("potranquility", -1507, 701, -877, 48)),
        WholeZone("water", "powater", "Plane of Water", new("potranquility", 1030, -1200, -778, 183)),
        WholeZone("earth", "poeartha", "Plane of Earth", new("potranquility", 2167, -1337, -715, 132)),
        WholeZone("ragrax", "poearthb", "Ragrax, Stronghold of the Twelve", new("poeartha", -1153, 201, 71, 260)),
        WholeZone("time", "potimeb", "Plane of Time", new("potimea", -110, 0, 5, 231)),
    ];

    private static RaidGate WholeZone(string key, string zone, string name, SpellDestination front)
        => new(key, zone, name, ZoneExits.SafePoint(zone) ?? new(zone, 0, 0, 0, 0), front) { Whole = true };

    private static readonly Dictionary<string, RaidGate> WholeZones = All.Where(g => g is { Whole: true, Key: not Egg }).ToDictionary(g => g.Zone);
    /// <summary>The raid that fills this zone, or null.</summary>
    internal static RaidGate? ByZone(string zone) => WholeZones.GetValueOrDefault(zone);
    internal static RaidGate? Of(string key) => All.FirstOrDefault(g => g.Key == key);
    internal static IEnumerable<RaidGate> In(string zone) => All.Where(g => !g.Whole && g.Out.Zone == zone);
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
        => $"You have beaten {(gate.Key == RaidGates.Egg ? "both dragons" : gate.Bosses.Length == 1 ? "this boss" : "a boss of this place")}. You can enter {gate.Name} in private again in {Social.Persona.Span(waits.Min(w => w.Seconds))}.";
}
