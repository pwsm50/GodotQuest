using CampCheck.Game.Combat;
using CampCheck.Shared;

namespace CampCheck.Game.Content;

/// <summary>
/// An entrance at which players may have a dungeon or a raid to themselves. Behind it is a private copy of the zone, with everybody in it or
/// with only the boss. docs/reference/raid-copies.md.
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
    /// <summary>The crystal that is clicked, in open land where a boss has no zone of its own.</summary>
    internal SpellDestination? Crystal { get; init; }
    /// <summary>Everybody lives in the copy, not only the bosses.</summary>
    internal bool Whole { get; init; }
    /// <summary>People come here every day for experience, not only as a raid.</summary>
    internal bool IsDungeon { get; init; }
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
    internal int Most => _most > 0 ? _most : _most = Bosses.Select(b => RaidTuning.Find(b)?.Players ?? 0).DefaultIfEmpty().Max() is > 0 and var most ? most : PartyRoster.MostRaiders;
    private int _most;
    /// <summary>Holds a whole raid, although its bosses need fewer.</summary>
    internal bool Big { init => _most = value ? PartyRoster.MostRaiders : 0; }
    /// <summary>
    /// Whoever comes in is locked to that copy for a while, so that nobody clears one after the other. Only the Arena and the Seventh Hammer
    /// lock nobody before the victory.
    /// </summary>
    internal bool Locks => Key is not (RaidGates.Egg or RaidGates.Hammer);
    /// <summary>Stands among the bosses' numbers for having come in. It never changes for the same entrance.</summary>
    internal int Visit => _visit != 0 ? _visit : _visit = -1000 - (int)(Key.Aggregate(2166136261u, (h, c) => (h ^ c) * 16777619u) >> 2);
    private int _visit;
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
    internal const string Egg = "arena", Hammer = "hammer";
    /// <summary>Stands for the victory over both dragons in the Arena, because each alone has a lair with a wait of its own.</summary>
    internal const int BothDragons = -1;

    // Measured on the zones' own ground. The headings are EverQuest's, of 512 steps.
    internal static readonly RaidGate[] All =
    [
        // Dungeons, asked for on every way in. The way out leads to where they lead themselves, into open land if they can.
        // Those who come to Nagafen and Vox together gather on the bridge and before her room, so the two notice nobody before that.
        Dungeon("soldungb", 32040, 32022, 32020, 32000) with { WakeUnits = 146 }, Dungeon("permafrost", 73057) with { WakeUnits = 110 },
        Dungeon("kedge", 64001), Dungeon("hole", 39138), Dungeon("befallen"), Dungeon("guktop"), Dungeon("gukbottom"), Dungeon("najena"), Dungeon("paw"),
        Dungeon("runnyeye"), Dungeon("soldunga"), Dungeon("blackburrow"), Dungeon("cazicthule"), Dungeon("crushbone"), Dungeon("mistmoore"), Dungeon("unrest"),
        // Kunark.
        Dungeon("sebilis", 89154), Dungeon("karnor", 102010), Dungeon("chardok", 103056), Dungeon("charasis"), Dungeon("dalnir"), Dungeon("droga"),
        Dungeon("nurga"), Dungeon("kaesora"), Dungeon("kurn"), Dungeon("citymist"),
        // Velious. In Kael the statue's fight goes on with the idol and the avatar.
        Dungeon("kael", 113000, 113341, 113244, 113118, 113215) with { Later = [new(113000, 113341, 1289, 1300, -90, 259), new(113341, 113244, 1292, 1058, -95, 259)] },
        Dungeon("skyshrine", 114618), Dungeon("velketor", 112025), Dungeon("thurgadinb", 129003), Dungeon("crystal"), Dungeon("sirens"), Dungeon("warrens"),
        Dungeon("necropolis", 123115) with { Out = new("westwastes", 508, -2867, -196, 386) }, Dungeon("frozenshadow") with { Out = new("iceclad", 2739, 1786, 113, 92) },
        // Luclin.
        Dungeon("sseru", 159000, 159035, 159052, 159054, 159055),
        Dungeon("ssratemple", 162491, 162076, 162190, 162178, 162192, 162030) with
        {
            Later = [new(162189, 162491, 1000, -325, 421, 392), new(162178, 162192, 644, -280, 152, 196), new(162192, 162030, 420, -144, 270, 0)],
        },
        Dungeon("akheva", 179017, 179001, 179037, 179178) with { Later = [new(179032, 179017, -1736, 1082, 23, 63)] },
        Dungeon("griegsend", 163156), Dungeon("thedeep", 164078, 164011) with { Later = [new(0, 164011, 1790, 20, -77, 250)] },
        Dungeon("acrylia"), Dungeon("echo"), Dungeon("fungusgrove"), Dungeon("netherbian"), Dungeon("paludal"),
        // Planes without a raid boss who has the zone to himself.
        Dungeon("mischiefplane") with { Out = ZoneExits.SafePoint("cobaltscar")! },
        Dungeon("ponightmare") with { Out = new("potranquility", -1225, -189, -902, 377) },
        Dungeon("postorms") with { Out = new("potranquility", 1097, -682, -929, 156) },
        Dungeon("hohonora") with { Out = new("potranquility", -8, -192, -628, 147) },
        // Nagafen and Vox together. The prismatic egg is the entrance, and in the copy it calls them.
        new(Egg, "arena", "The Arena", new("arena", 990, -32, 0, 384), new("arena", 990, -32, 0, 384)) { Bosses = [BothDragons], Whole = true },
        // Bosses in open land. The crystals of the dragons that roam stand clear of their whole routes, and in a copy they notice nobody from afar.
        Lair("ganak", "trakanon", "Emperor Ganak's Tomb", new(2543, -3080, -313), new(2551.5f, -3088.5f, -313)) with { Bosses = [95034] },
        Lair("gorenaire", "dreadlands", "Gorenaire's Hunting Ground", new(2986, 210, 476), new(2986, 224, 476)) with { Bosses = [86000], WakeUnits = 150 },
        Lair("severilous", "emeraldjungle", "Severilous' Hunting Ground", new(3497, 2503, 5), new(3497, 2517, 5)) with { Bosses = [94002], WakeUnits = 150 },
        Lair("talendor", "skyfire", "Talendor's Hunting Ground", new(-723, 2673, -86), new(-723, 2687, -86)) with { Bosses = [91093], WakeUnits = 150 },
        Lair("faydedar", "timorous", "Faydedar's Waters", new(3921, -12602, -131.5f), new(3921, -12588, -131.5f)) with { Bosses = [96089] },
        Lair("kelorek", "cobaltscar", "Kelorek`Dar's Waters", new(1526, 989, -53.5f), new(1517.5f, 980.5f, -53.5f)) with { Bosses = [117000] },
        Lair("klandicar", "westwastes", "Klandicar's Lair", new(508, -2867, -196), new(508, -2853, -196)) with { Bosses = [120084], WakeUnits = 150 },
        Lair("sontalak", "westwastes", "Sontalak's Lair", new(1127, 1157, -24), new(1135.5f, 1165.5f, -24)) with { Bosses = [120005], WakeUnits = 150 },
        Lair("wuoshi", "wakening", "Wuoshi's Lair", new(-2419, -3037, 20), new(-2408, -3041.5f, 20)) with { Bosses = [119112], WakeUnits = 150 },
        Lair("lodizal", "iceclad", "Lodizal's Shore", new(2325, 592, -44.5f), new(2313, 592, -44.5f)) with { Bosses = [110003] },
        Lair("zelnithak", "umbral", "Zelnithak's Lair", new(1178, 513, 25), new(1189, 508.5f, 25)) with { Bosses = [176089] },
        // The Planes of Power.
        Lair(Hammer, "pojustice", "The Seventh Hammer", new(473, 699, 5), new(464.5f, 690.5f, 5), new(76, 1310, 10)) with { Bosses = [201074], Keep = [201423, 201427], Item = 31599 },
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
        // A lair in a zone that is a part of a joined one now lies there.
        SpellDestination At(Spot s) => new SpellDestination(zone, s.X, s.Y, s.Z, 0).Now();
        return new(key, JoinedZones.Now(zone), name, At(inside ?? front), At(front)) { Crystal = At(crystal) };
    }

    private static RaidGate WholeZone(string key, string zone, string name, SpellDestination front)
        => new(key, zone, name, ZoneExits.SafePoint(zone) ?? new(zone, 0, 0, 0, 0), front.Now()) { Whole = true, Big = true };

    /// <summary>A dungeon goes by the code of its zone. Without raid bosses it has none.</summary>
    private static RaidGate Dungeon(string zone, params int[] bosses)
    {
        var ways = ZoneExits.Of(zone).Values.Where(e => e is { X: not null, Y: not null, Z: not null } && e.To != zone).ToList();
        // The one beside the place where Evacuate leads, where the crystal is.
        string near = zone switch { "sirens" => "westwastes", "kael" => "eastwastes", "griegsend" => "dawnshroud", "netherbian" => "nexus", "thurgadinb" => "thurgadina", "runnyeye" => "misty", "thedeep" => "echo", _ => "" };
        var front = (ways.Find(e => e.To == near) ?? ways.Find(e => !ZoneMood.Of(e.To).Indoors) ?? ways.FirstOrDefault()) is { } way ? way.From(0, 0, 0, 0) : new(zone, 0, 0, 0, 0);
        return new(zone, zone, ZoneExits.NameOf(zone), ZoneExits.SafePoint(zone) ?? new(zone, 0, 0, 0, 0), front) { Whole = true, IsDungeon = true, Bosses = bosses };
    }

    private static readonly Dictionary<string, RaidGate> WholeZones = All.Where(g => g is { Whole: true, Key: not Egg }).ToDictionary(g => g.Zone);
    /// <summary>The raid that fills this zone, or null.</summary>
    internal static RaidGate? ByZone(string zone) => WholeZones.GetValueOrDefault(zone);
    /// <summary>The raid that this boss belongs to.</summary>
    internal static RaidGate? With(int boss) => All.FirstOrDefault(g => g.Bosses.Contains(boss) || g.Visit == boss);
    internal static RaidGate? Of(string key) => Moved.GetValueOrDefault(key, key) is var now ? All.FirstOrDefault(g => g.Key == now) : null;
    /// <summary>For the checks: the planes that had lairs before.</summary>
    internal static readonly string[] Planes = ["grummus", "behemoth", "aerindar", "bertoxxulous", "torment", "agnarr", "solusek", "tactics"];
    /// <summary>Lairs that are part of a whole zone now. Copies from before still go by their names.</summary>
    private static readonly Dictionary<string, string> Moved = new()
    {
        ["saryrn"] = "torment", ["sorrows"] = "torment", ["tallon"] = "tactics", ["vallon"] = "tactics", ["rallos"] = "tactics",
        ["nagafen"] = "soldungb", ["giants"] = "soldungb", ["vox"] = "permafrost", ["phinigel"] = "kedge", ["yael"] = "hole", ["trakanon"] = "sebilis", ["venril"] = "karnor",
        ["bathezid"] = "chardok", ["war"] = "kael", ["derakor"] = "kael", ["tormax"] = "kael", ["dain"] = "thurgadinb", ["yelinak"] = "skyshrine", ["zlandicar"] = "necropolis",
        ["seru"] = "sseru", ["matpa"] = "sseru", ["bikun"] = "sseru", ["rhugol"] = "sseru", ["vantorus"] = "sseru", ["emperor"] = "ssratemple", ["highpriest"] = "ssratemple",
        ["xerkizh"] = "ssratemple", ["lich"] = "ssratemple", ["shei"] = "akheva", ["crawler"] = "akheva", ["itraer"] = "akheva", ["vadyn"] = "akheva", ["grieg"] = "griegsend",
        ["overfiend"] = "thedeep", ["burrower"] = "thedeep",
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
    /// <summary>For whoever has come into one, whether or not somebody dies in there.</summary>
    internal const int VisitHours = 12;
    /// <summary>A lockout of a day or more ends this much early, so that a raid may begin at the same hour every time.</summary>
    internal const int EarlyHours = 2;
    internal const string Gone = "That private copy is no longer there.";

    /// <summary>Until when a victory now locks somebody out, in milliseconds since 1970.</summary>
    internal static long Until(int hours) => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + Real(hours) * 3_600_000L;
    internal static int Real(int hours) => hours >= 24 ? hours - EarlyHours : hours;

    /// <summary>When the last lockout of a dungeon or raid ends, or 0. Until then a character has only the copy that they are locked to.</summary>
    internal static long LockedUntil(RaidGate gate, IReadOnlyDictionary<int, long>? until)
    {
        long last = gate.Bosses.Append(gate.Visit).Select(b => until?.GetValueOrDefault(b) ?? 0).DefaultIfEmpty().Max();
        return last > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() ? last : 0;
    }

    /// <summary>The day and time on this computer's clock, never earlier than it really is.</summary>
    internal static string When(long until)
        => DateTimeOffset.FromUnixTimeMilliseconds((until + 59_999) / 60_000 * 60_000).ToLocalTime().ToString("dddd, MMMM d, h:mm tt", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>What somebody is locked out of: one entry for each dungeon or raid, with the bosses who have fallen. The first to end comes first.</summary>
    internal static List<(RaidGate Gate, int[] Bosses, long Until)> Lockouts(IReadOnlyDictionary<int, long> until)
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        return until.Where(w => w.Value > now).Select(w => (Gate: RaidGates.With(w.Key), Boss: w.Key, Until: w.Value)).Where(w => w.Gate != null)
            .GroupBy(w => w.Gate!.Key)
            .Select(g => (g.First().Gate!, g.Select(w => w.Boss).Where(b => b != g.First().Gate!.Visit).OrderBy(b => Array.IndexOf(g.First().Gate!.Bosses, b)).ToArray(), g.Max(w => w.Until)))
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
    /// <summary>What somebody has to know before they go into a private copy.</summary>
    internal static string Warning(int hours) => hours == 0 ? "" : $"Entering a private copy locks you to it for {hours} {(hours == 1 ? "hour" : "hours")}. Nothing in it comes back to life.";
    internal static string NoRoom(RaidGate gate) => $"{gate.Name} holds {gate.Most} players, and there is no room left.";
    internal const string Parted = "You no longer belong to that private copy.";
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
