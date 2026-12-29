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
    internal int[] Bosses { get => _bosses ??= Whole ? AllOf(Zone) : []; init => _bosses = value; }
    private int[]? _bosses;
    /// <summary>The door that is clicked, or 0 for a crystal in front of the entrance.</summary>
    internal int Door { get; init; }
    internal SpellDestination? Crystal { get; init; }
    /// <summary>
    /// A crystal that stands only in the copy and leads out, for a raid that begins before the door. The door opens like any other there.
    /// </summary>
    internal SpellDestination? Exit { get; init; }
    /// <summary>A place close before the door, where players arrive farther away than that. It tells the two sides of the door apart.</summary>
    internal SpellDestination? Step { get; init; }
    /// <summary>Everybody lives in the copy, not only the bosses.</summary>
    internal bool Whole { get; init; }
    /// <summary>The copy needs no crystal, because whoever falls off is outside.</summary>
    internal bool FallsOut { get; init; }
    /// <summary>Others who take part in the fight. All the rest of the zone stays away.</summary>
    internal int[] Keep { get; init; } = [];
    /// <summary>Bosses who come only during the fight, in their order.</summary>
    internal RaidStage[] Later { get; init; } = [];
    /// <summary>Events that lead to a boss. One that was not over when the copy went to sleep can begin again.</summary>
    internal RaidEvent[] Events { get; init; } = [];
    /// <summary>A boss who stands ready in the copy, although only a long event brings it in the open world.</summary>
    internal RaidArrival? Brings { get; init; }
    /// <summary>What somebody must carry to open a copy, because the way to the boss asks for it too, or 0.</summary>
    internal int Item { get; init; }
    /// <summary>The bosses who are there from the start.</summary>
    internal IEnumerable<int> First => Bosses.Where(b => !Later.Any(s => s.Boss == b));
    /// <summary>How many players a private copy holds: as many as its biggest boss is tuned for.</summary>
    internal int Most => Holds > 0 ? Holds : Whole ? PartyRoster.MostRaiders : _most > 0 ? _most : _most = Bosses.Select(b => RaidTuning.Find(b)?.Players ?? 0).DefaultIfEmpty().Max() is > 0 and var most ? most : PartyRoster.MostRaiders;
    private int _most;
    /// <summary>How many it holds when its bosses' own numbers don't say, or 0.</summary>
    internal int Holds { get; init; }
    /// <summary>In a copy the boss notices nobody farther away than this, in EverQuest's units, or 0 for its usual range.</summary>
    internal float WakeUnits { get; init; }

    /// <summary>All raid bosses of a zone, also those that a script or another death brings.</summary>
    private static int[] AllOf(string zone)
    {
        var types = (ZonePopulation.Load(zone) ?? ZonePopulation.LoadQuests(zone)).Types.Values;
        return types.Where(t => t.Raid || RaidMobs.Find(t.Id) != null).Select(t => t.Id).Order().ToArray();
    }
}

/// <summary>
/// An event that its script counts in its head, so that it is forgotten when a copy goes to sleep. Whoever begins it stands there again then,
/// unless it is over.
/// </summary>
/// <param name="Begins">Their deaths begin it.</param>
/// <param name="Ends">Whoever comes at its end. It is over when one of them is dead.</param>
/// <param name="Teller">Counts several events and hears again of those that are over, or 0.</param>
/// <param name="Signal">What it hears.</param>
/// <param name="Sum">Whoever comes when all of them are over, or 0.</param>
internal sealed record RaidEvent(int[] Begins, int[] Ends, int Teller = 0, int Signal = 0, int Sum = 0)
{
    /// <summary>Its dead are told to the living instead, by the numbers of their places, as long as anybody lives.</summary>
    internal bool Counts { get; init; }
}

/// <summary>Where a boss comes who is not there from the start, in EverQuest's places.</summary>
/// <param name="After">Its script brings it when these are dead. 0 when something else does.</param>
internal sealed record RaidStage(int After, int Boss, float X, float Y, float Z, float Heading);
internal sealed record RaidArrival(int Boss, float X, float Y, float Z, float Heading, int Route);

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
        // The giants of the castle before his room, without him. Players arrive at the foot of the ramp, where neither the guards of the cave
        // behind them nor those at the gate notice them, and leave to the same place. The two sides of the gate are told apart close to it.
        new("giants", Nagafen, "Fire Giant Castle", new(Nagafen, -215, -1275, -52, 384), new(Nagafen, -215, -1275, -52, 384))
        {
            Bosses = [32022, 32020, 32000], Keep = [32002, 32054], Door = 1, Holds = 12, Exit = new(Nagafen, -200, -1262, -54, 0), Step = new(Nagafen, -369, -1325, -5, 0),
        },
        // The rock at the top of the ramp, among the icy terrors. Another one that opens, door 28, is far away from her. The mouth of her room is about 120 away from her.
        new("vox", Vox, "Vox's Lair", new(Vox, -112, 1020, 0, 384), new(Vox, -69, 948, -2, 256)) { Bosses = [73057], Door = 34, WakeUnits = 110 },
        // In the passage above the shaft that leads down to his room, where he notices nobody.
        new("phinigel", Phinigel, "Phinigel's Chamber", new(Phinigel, 46, 0, -77, 128), new(Phinigel, 33, 24, -77, 256)) { Bosses = [64001], Crystal = new(Phinigel, 33, 0, -77, 0) },
        // The rock at the bottom of the Hole. He is about 240 away from it.
        new("yael", "hole", "Master Yael's Lair", new("hole", 436, 644, -910, 384), new("hole", 512, 642, -910, 128)) { Bosses = [39138], Door = 181, WakeUnits = 120 },
        // Nagafen and Vox together. The prismatic egg is the entrance, and in the copy it calls them.
        new(Egg, "arena", "The Arena", new("arena", 990, -32, 0, 384), new("arena", 990, -32, 0, 384)) { Bosses = [BothDragons], Whole = true },
        // Kunark. The crystals of the dragons that roam stand clear of their whole routes, and in a copy they notice nobody from afar.
        Lair("trakanon", "sebilis", "Trakanon's Lair", new(-342, -1821, -190), new(-353, -1825.5f, -189)) with { Bosses = [89154], WakeUnits = 150 },
        Lair("venril", "karnor", "Venril Sathir's Chamber", new(-671, 48, 35), new(-671, 36, 35), new(-664, -125, 34)) with { Bosses = [102010] },
        Lair("bathezid", "chardok", "Overking Bathezid's Court", new(1128, -764, -179.5f), new(1128, -752, -179.5f), new(1053, -791, -176)) with { Bosses = [103056] },
        Lair("ganak", "trakanon", "Emperor Ganak's Tomb", new(2543, -3080, -313), new(2551.5f, -3088.5f, -313)) with { Bosses = [95034] },
        Lair("gorenaire", "dreadlands", "Gorenaire's Hunting Ground", new(2986, 210, 476), new(2986, 224, 476)) with { Bosses = [86000], WakeUnits = 150 },
        Lair("severilous", "emeraldjungle", "Severilous' Hunting Ground", new(3497, 2503, 5), new(3497, 2517, 5)) with { Bosses = [94002], WakeUnits = 150 },
        Lair("talendor", "skyfire", "Talendor's Hunting Ground", new(-723, 2673, -86), new(-723, 2687, -86)) with { Bosses = [91093], WakeUnits = 150 },
        Lair("faydedar", "timorous", "Faydedar's Waters", new(3921, -12602, -131.5f), new(3921, -12588, -131.5f)) with { Bosses = [96089] },
        // Velious. The statue's fight goes on with the idol and the avatar, outside in the city.
        Lair("war", "kael", "Temple of Rallos Zek", new(1380, 2556, -80), new(1380, 2568, -80)) with { Bosses = [113000, 113341, 113244], Keep = [113120, 113131, 113352], Later = [new(113000, 113341, 1289, 1300, -90, 259), new(113341, 113244, 1292, 1058, -95, 259)] },
        Lair("derakor", "kael", "Derakor the Vindicator", new(1289, 1846, -40), new(1289, 1858, -40)) with { Bosses = [113118], Keep = [113120, 113352] },
        Lair("tormax", "kael", "King Tormax's Throne Room", new(1784, -1738, -159.5f), new(1795, -1742.5f, -159.5f), new(1706, -1669, -156)) with { Bosses = [113215] },
        Lair("dain", "thurgadinb", "The Dain's Throne Room", new(24, 648, 60), new(24, 636, 60)) with { Bosses = [129003] },
        Lair("yelinak", "skyshrine", "Lord Yelinak's Hall", new(1544, 2770, -163.5f), new(1532, 2770, -163.5f), new(1971, 2415, -148)) with { Bosses = [114618], WakeUnits = 150 },
        Lair("velketor", "velketor", "Velketor's Chamber", new(193, 3, 1), new(188.5f, 14, 1), new(132, 55, -38)) with { Bosses = [112025] },
        Lair("zlandicar", "necropolis", "Zlandicar's Lair", new(-511, 206, -259.5f), new(-506.5f, 195, -259.5f), new(-612, -452, -244)) with { Bosses = [123115], WakeUnits = 200 },
        Lair("kelorek", "cobaltscar", "Kelorek`Dar's Waters", new(1526, 989, -53.5f), new(1517.5f, 980.5f, -53.5f)) with { Bosses = [117000] },
        Lair("klandicar", "westwastes", "Klandicar's Lair", new(508, -2867, -196), new(508, -2853, -196)) with { Bosses = [120084], WakeUnits = 150 },
        Lair("sontalak", "westwastes", "Sontalak's Lair", new(1127, 1157, -24), new(1135.5f, 1165.5f, -24)) with { Bosses = [120005], WakeUnits = 150 },
        Lair("wuoshi", "wakening", "Wuoshi's Lair", new(-2419, -3037, 20), new(-2408, -3041.5f, 20)) with { Bosses = [119112], WakeUnits = 150 },
        Lair("lodizal", "iceclad", "Lodizal's Shore", new(2325, 592, -44.5f), new(2313, 592, -44.5f)) with { Bosses = [110003] },
        // Luclin.
        Lair("seru", "sseru", "Lord Inquisitor Seru's Chamber", new(-124, -396, 190), new(-132.5f, -387.5f, 190), new(-118, -431, 194)) with { Bosses = [159000] },
        Lair("matpa", "sseru", "Praesertum Matpa's Hall", new(-571, -1001, 154), new(-562.5f, -992.5f, 154)) with { Bosses = [159035], WakeUnits = 100 },
        Lair("bikun", "sseru", "Praesertum Bikun's Hall", new(262, 112, 154), new(262, 100, 154)) with { Bosses = [159052], WakeUnits = 100 },
        Lair("rhugol", "sseru", "Praesertum Rhugol's Hall", new(-731, 104, 154), new(-722.5f, 95.5f, 154)) with { Bosses = [159054], WakeUnits = 100 },
        Lair("vantorus", "sseru", "Praesertum Vantorus' Hall", new(271, -962, 154), new(259, -962, 154)) with { Bosses = [159055], WakeUnits = 100 },
        Lair("emperor", "ssratemple", "Emperor Ssraeshza's Chamber", new(629, -292, 400), new(633.5f, -303, 400), new(760, -326, 400)) with { Bosses = [162491], Keep = [162054, 162478, 162065, 162189, 162493, 162123, 162124, 162125, 162126, 162127, 162128, 162129, 162130], Later = [new(162189, 162491, 1000, -325, 421, 392)] },
        Lair("highpriest", "ssratemple", "The High Priest's Chamber", new(76, 252, 247.5f), new(76, 240, 247.5f)) with { Bosses = [162076] },
        Lair("xerkizh", "ssratemple", "Xerkizh's Chamber", new(256, 124, 247.5f), new(256, 112, 247.5f)) with { Bosses = [162190] },
        Lair("lich", "ssratemple", "The Arch Lich", new(539, -319, -6), new(551, -319, -6)) with { Bosses = [162178, 162192, 162030], Later = [new(162178, 162192, 644, -280, 152, 196), new(162192, 162030, 420, -144, 270, 0)] },
        Lair("shei", "akheva", "Shei Vinitras' Chamber", new(-1567, 1080, 12), new(-1579, 1080, 14)) with { Bosses = [179017], Keep = [179032], Later = [new(179032, 179017, -1736, 1082, 23, 63)] },
        Lair("crawler", "akheva", "The Insanity Crawler", new(-993, -1515, 15), new(-984.5f, -1523.5f, 15)) with { Bosses = [179001] },
        Lair("itraer", "akheva", "The Itraer Vius", new(-545, -553, 13), new(-553.5f, -561.5f, 13)) with { Bosses = [179037] },
        Lair("vadyn", "akheva", "The Va`Dyn", new(465, 209, 12), new(460.5f, 220, 12)) with { Bosses = [179178] },
        Lair("grieg", "griegsend", "Grieg Veneficus' Chamber", new(2426, 171, 109), new(2426, 159, 109), new(2344, 405, 155)) with { Bosses = [163156] },
        Lair("overfiend", "thedeep", "The Overfiend's Cave", new(2229, -760, -58.5f), new(2237.5f, -768.5f, -60.5f)) with { Bosses = [164078], WakeUnits = 120 },
        Lair("burrower", "thedeep", "The Burrower's Cave", new(1477, -130, -60.5f), new(1466, -134.5f, -60.5f)) with { Bosses = [164011], Keep = [164098, 164116], Later = [new(0, 164011, 1790, 20, -77, 250)] },
        Lair("zelnithak", "umbral", "Zelnithak's Lair", new(1178, 513, 25), new(1189, 508.5f, 25)) with { Bosses = [176089] },
        // The Planes of Power.
        Lair("hammer", "pojustice", "The Seventh Hammer", new(473, 699, 5), new(464.5f, 690.5f, 5), new(76, 1310, 10)) with { Bosses = [201074], Keep = [201423, 201427], Item = 31599 },
        // Raid zones, asked for on the way in. They have no entrance of their own, only a place in front, where the way out leads or the way in begins.
        WholeZone("fear", "fearplane", "Plane of Fear", new("feerrott", 2605, -2288, 1, 462)),
        // No way leads out of Hate. East Freeport is where those who fall from the Plane of Sky land.
        WholeZone("hate", "hateplane", "Plane of Hate", new("oasis", 265, -480, 15, 128)),
        WholeZone("sky", "airplane", "Plane of Sky", new("freporte", -1066, -350, -60, 384)) with { FallsOut = true },
        WholeZone("veeshan", "veeshan", "Veeshan's Peak", new("skyfire", 785, -3095, -158, 462)),
        WholeZone("growth", "growthplane", "Plane of Growth", new("wakening", -1040, 468, -25, 379)),
        WholeZone("temple", "templeveeshan", "Temple of Veeshan", new("westwastes", 695, 1283, -192, 256)),
        WholeZone("sleeper", "sleeper", "Sleeper's Tomb", new("eastwastes", 133, -7279, 161, 204)),
        WholeZone("vexthal", "vexthal", "Vex Thal", new("umbral", -741, -1451, 12, 253)),
        // In these planes groups hunt too, so many come only for the open one. Only their raid bosses count, not their other named ones.
        WholeZone("grummus", "podisease", "Plane of Disease", new("potranquility", -1451, 1790, -770, 256)) with { Bosses = [205091] },
        WholeZone("behemoth", "poinnovation", "Plane of Innovation", new("potranquility", 245, -1549, -919, 124)) with { Bosses = [206046] },
        WholeZone("aerindar", "povalor", "Plane of Valor", new("potranquility", -50, -181, -616, 153)) with { Bosses = [208074] },
        WholeZone("bertoxxulous", "codecay", "Crypt of Decay", new("potranquility", -1140, 1925, -877, 185)) with { Bosses = [200226], Brings = new(200226, 0, 280, -243, 0, 58) },
        WholeZone("torment", "potorment", "Plane of Torment", new("potranquility", -1647, 686, -911, 504)) with { Bosses = [207015, 207001] },
        WholeZone("agnarr", "bothunder", "Bastion of Thunder", new("potranquility", 1740, -720, -931, 348)) with { Bosses = [209054, 209053, 209026] },
        // No way leads out of the tower but the one into the Plane of Fire.
        WholeZone("solusek", "solrotower", "Tower of Solusek Ro", new("potranquility", -4, -191, -628, 149)) with { Bosses = [212023, 212014, 212026, 212407, 212055, 212408, 212025], Later = [new(212046, 212408, 606, 1584, -152, 64), new(212026, 212407, -1103, 2384, -905, 128)] },
        WholeZone("tactics", "potactics", "Drunder, the Fortress of Zek", new("potranquility", -4, -191, -628, 149)) with { Bosses = [214026, 214317, 214312], Later = [new(214316, 214317, -625, 1980, 204.5f, 64), new(0, 214312, 500, 20, 194, 130)] },
        WholeZone("terris", "nightmareb", "Lair of Terris Thule", new("ponightmare", -1904, 198, 126, 379)),
        WholeZone("marr", "hohonorb", "Temple of Marr", new("hohonora", 104, 2, 4, 128)),
        WholeZone("fire", "pofire", "Plane of Fire", new("potranquility", -2100, 255, -928, 128)) with { Events = [new([217050], [217440])] },
        WholeZone("air", "poair", "Plane of Air", new("potranquility", -1507, 701, -877, 48)),
        WholeZone("water", "powater", "Plane of Water", new("potranquility", 1030, -1200, -778, 183)),
        WholeZone("earth", "poeartha", "Plane of Earth", new("potranquility", 2167, -1337, -715, 132)) with
        {
            // The rings of stone, mud, vines and dust. The Arbitor comes after all four.
            Events =
            [
                new([218029, 218030, 218031, 218032, 218033], [218373, 218374], 218393, 1, 218375), new([218317], [218360, 218365], 218393, 2, 218375),
                new([218019], [218363, 218364], 218393, 3, 218375), new([218022], [218413, 218415], 218393, 4, 218375),
            ],
        },
        WholeZone("ragrax", "poearthb", "Ragrax, Stronghold of the Twelve", new("poeartha", -1153, 201, 71, 260)) with { Events = [new([222003, 222039], [222040]) { Counts = true }] },
        WholeZone("time", "potimeb", "Plane of Time", new("potimea", -110, 0, 5, 231)),
    ];

    private readonly record struct Spot(float X, float Y, float Z);
    /// <summary>
    /// The lair of one boss behind a crystal. The places are where creatures stand or walk in the zone's data, so there is ground, but most
    /// of them have not been seen yet.
    /// </summary>
    private static RaidGate Lair(string key, string zone, string name, Spot crystal, Spot front, Spot? inside = null)
    {
        SpellDestination At(Spot s) => new(zone, s.X, s.Y, s.Z, 0);
        return new(key, zone, name, At(inside ?? front), At(front)) { Crystal = At(crystal) };
    }

    private static RaidGate WholeZone(string key, string zone, string name, SpellDestination front)
        => new(key, zone, name, ZoneExits.SafePoint(zone) ?? new(zone, 0, 0, 0, 0), front) { Whole = true };

    private static readonly Dictionary<string, RaidGate> WholeZones = All.Where(g => g is { Whole: true, Key: not Egg }).ToDictionary(g => g.Zone);
    /// <summary>The raid that fills this zone, or null.</summary>
    internal static RaidGate? ByZone(string zone) => WholeZones.GetValueOrDefault(zone);
    /// <summary>The raid that this boss belongs to.</summary>
    internal static RaidGate? With(int boss) => All.FirstOrDefault(g => g.Bosses.Contains(boss));
    internal static RaidGate? Of(string key) => Moved.GetValueOrDefault(key, key) is var now ? All.FirstOrDefault(g => g.Key == now) : null;
    /// <summary>For the checks: the planes that had lairs before.</summary>
    internal static readonly string[] Planes = ["grummus", "behemoth", "aerindar", "bertoxxulous", "torment", "agnarr", "solusek", "tactics"];
    /// <summary>Lairs that are part of a whole zone now. Copies from before still go by their names.</summary>
    private static readonly Dictionary<string, string> Moved = new()
    {
        ["saryrn"] = "torment", ["sorrows"] = "torment", ["tallon"] = "tactics", ["vallon"] = "tactics", ["rallos"] = "tactics",
        ["jiva"] = "solusek", ["arlyxir"] = "solusek", ["rizlona"] = "solusek", ["xuzl"] = "solusek", ["dresolik"] = "solusek",
    };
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
    /// <summary>A lockout of a day or more ends this much early, so that a raid may begin at the same hour every time.</summary>
    internal const int EarlyHours = 2;
    internal const string Gone = "That private lair is no longer there.";

    /// <summary>Until when a victory now locks somebody out, in milliseconds since 1970.</summary>
    internal static long Until(int hours) => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + Real(hours) * 3_600_000L;
    internal static int Real(int hours) => hours >= 24 ? hours - EarlyHours : hours;

    /// <summary>When the last lockout of a raid ends, or 0. Until then a character fights it only in the copy where they won.</summary>
    internal static long LockedUntil(RaidGate gate, IReadOnlyDictionary<int, long>? until)
    {
        long last = gate.Bosses.Select(b => until?.GetValueOrDefault(b) ?? 0).DefaultIfEmpty().Max();
        return last > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() ? last : 0;
    }

    /// <summary>The day and time on this computer's clock, never earlier than it really is.</summary>
    internal static string When(long until)
        => DateTimeOffset.FromUnixTimeMilliseconds((until + 59_999) / 60_000 * 60_000).ToLocalTime().ToString("dddd, MMMM d, h:mm tt", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>What somebody is locked out of: one entry for each raid. The first to end comes first.</summary>
    internal static List<(RaidGate Gate, int[] Bosses, long Until)> Lockouts(IReadOnlyDictionary<int, long> until)
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        return until.Where(w => w.Value > now).Select(w => (Gate: RaidGates.With(w.Key), Boss: w.Key, Until: w.Value)).Where(w => w.Gate != null)
            .GroupBy(w => w.Gate!.Key)
            .Select(g => (g.First().Gate!, g.Select(w => w.Boss).OrderBy(b => Array.IndexOf(g.First().Gate!.Bosses, b)).ToArray(), g.Max(w => w.Until)))
            .OrderBy(w => w.Item3).ToList();
    }

    private static readonly Dictionary<int, string> Names = new();
    internal static string NameOf(RaidGate gate, int boss)
    {
        if (boss == RaidGates.BothDragons) return "Lord Nagafen and Lady Vox";
        lock (Names)
        {
            if (Names.TryGetValue(boss, out var name)) return name;
            foreach (var (id, type) in (ZonePopulation.Load(gate.Zone) ?? ZonePopulation.LoadQuests(gate.Zone)).Types) if (gate.Bosses.Contains(id)) Names[id] = type.Name;
            // The way into its zone tells it from others of that name, for example when the zone's data has changed.
            return Names.TryGetValue(boss, out name) ? name : Names[boss] = gate.Name;
        }
    }

    internal static string Lacks(RaidGate gate) => $"Somebody has to carry {Quests.QuestRecord.NameOf(gate.Item)} to open {gate.Name} in private.";

    /// <summary>Somebody is locked, and the copy where they won is not there for them.</summary>
    internal static string Wait(RaidGate gate, long until) => $"You are locked out of {gate.Name} until {When(until)}.";
    internal static string NoRoom(RaidGate gate) => $"{gate.Name} holds {gate.Most} players, and there is no room left.";
    internal const string Parted = "You no longer belong to that private raid.";
}

/// <summary>Which private copy somebody wants.</summary>
internal enum CopyPick : byte
{
    /// <summary>None yet. They only want to know what there is.</summary>
    Look,
    /// <summary>The first of the choices.</summary>
    Any,
    /// <summary>The one that they are locked to.</summary>
    Own,
    /// <summary>The one of their raid or group, or their own.</summary>
    Party,
    Guild,
    /// <summary>Another one for the guild, while an older one is still there.</summary>
    NewGuild,
}

internal enum CopyKind : byte { Alone, Group, Raid, Guild }

/// <summary>One of the private copies that somebody at an entrance can go to.</summary>
/// <param name="Open">It is there already.</param>
/// <param name="Most">How many it holds.</param>
internal readonly record struct CopyChoice(CopyPick Pick, CopyKind Kind, bool Open, int Inside, int Most)
{
    internal string Text
    {
        get
        {
            string whose = Kind.ToString().ToLowerInvariant();
            if (Pick == CopyPick.NewGuild) return "Open a new one for your guild";
            if (!Open) return Kind == CopyKind.Alone ? "Private" : $"Open for your {whose}";
            return (Kind == CopyKind.Alone ? "Return to your copy" : $"Join your {whose}") + (Kind == CopyKind.Alone && Inside == 0 ? "" : $" ({Inside} of {Most} inside)");
        }
    }
}
