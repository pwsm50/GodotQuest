namespace CampCheck.Shared;

/// <summary>A rectangle of a joined zone in server coordinates. Without a number it has no end on that side.</summary>
public sealed record Land(float MinX = float.NegativeInfinity, float MaxX = float.PositiveInfinity, float MinY = float.NegativeInfinity, float MaxY = float.PositiveInfinity)
{
    public bool Has(float x, float y) => x >= MinX && x < MaxX && y >= MinY && y < MaxY;
}

/// <summary>One of EverQuest's zones inside a joined zone. All places are in server coordinates.</summary>
/// <param name="ShiftX">What a place in the original zone gains on its way into the joined one.</param>
/// <param name="Lands">Where the joined zone has this zone's ground, in the joined zone's coordinates.</param>
public sealed record ZonePart(string Code, float ShiftX, float ShiftY, params Land[] Lands)
{
    /// <summary>How much higher everything in it lies in the joined zone.</summary>
    public float ShiftZ { get; init; }
}

/// <summary>A straight piece of the border between two parts.</summary>
/// <param name="AlongX">The two lie one behind the other along server X, so the border has one X. Otherwise it has one Y.</param>
/// <param name="From">Where it begins and ends on the other axis.</param>
public sealed record ZoneSeam(int First, int Second, bool AlongX, float At, float From, float To);

/// <summary>Thick fog over a sea from which one would see the unfinished backs of other zones' cliffs. All in the joined zone's coordinates.</summary>
/// <param name="Edge">How far outside of its lands it begins, in EverQuest's units.</param>
/// <param name="Density">How much of the view it takes away per meter.</param>
public sealed record SeaFog(float Edge, float Density, params Land[] Lands);

/// <summary>
/// Thick fog at one place, where the cut-off edge of an old zone would show. It fills a gap between two zones that nobody can walk
/// into, and never land that belongs to players. All in the joined zone's coordinates and EverQuest's units.
/// </summary>
/// <param name="Top">Its upper end. It thins out slowly on the way up to that.</param>
/// <param name="Soft">How far from its sides, on X, it is at its thickest.</param>
/// <param name="Ends">The same from its two ends on Y.</param>
/// <param name="Density">How much of the view it takes away per meter there.</param>
public sealed record FogBank(Land Land, float Top, float Soft, float Ends, float Density);

/// <summary>Several of EverQuest's zones without the zone lines between them.</summary>
/// <param name="Blend">How far from a border the ground of both sides is raised or lowered so that it meets there, in EverQuest's units. 0 when it is the same anyway.</param>
/// <param name="Trial">It stands beside the old zones, which stay as they are, and only debug mode's list of zones leads to it.</param>
/// <param name="Cliffs">Where the ground of one side ends far above that of the other, a wall of rock closes the gap.</param>
public sealed record JoinedZone(string Code, string Name, ZonePart[] Parts, float Blend = 0f, bool Trial = false, bool Cliffs = false)
{
    /// <summary>Where the mountains along a border are cut down, so that players walk straight across. In the joined zone's coordinates.</summary>
    public Land? Opening { get; init; }
    /// <summary>How high the ground is at the border there.</summary>
    public float OpeningHeight { get; init; }
    public SeaFog? SeaFog { get; init; }
    public FogBank[] FogBanks { get; init; } = [];

    /// <summary>Which of the original zones a place in the joined zone belongs to. Where lands overlap, it is the first.</summary>
    public ZonePart At(float x, float y)
    {
        foreach (var part in Parts)
            foreach (var land in part.Lands)
                if (land.Has(x, y)) return part;
        return Parts[0];
    }

    private ZoneSeam[]? _seams;
    /// <summary>All borders between two parts.</summary>
    public IReadOnlyList<ZoneSeam> Seams => _seams ??= FindSeams().ToArray();

    private IEnumerable<ZoneSeam> FindSeams()
    {
        for (int a = 0; a < Parts.Length; a++)
            for (int b = a + 1; b < Parts.Length; b++)
                foreach (var p in Parts[a].Lands)
                    foreach (var q in Parts[b].Lands)
                    {
                        var (fromY, toY) = (Math.Max(p.MinY, q.MinY), Math.Min(p.MaxY, q.MaxY));
                        if (fromY < toY && (p.MinX == q.MaxX || p.MaxX == q.MinX)) yield return new(a, b, true, p.MinX == q.MaxX ? p.MinX : p.MaxX, fromY, toY);
                        var (fromX, toX) = (Math.Max(p.MinX, q.MinX), Math.Min(p.MaxX, q.MaxX));
                        if (fromX < toX && (p.MinY == q.MaxY || p.MaxY == q.MinY)) yield return new(a, b, false, p.MinY == q.MaxY ? p.MinY : p.MaxY, fromX, toX);
                    }
    }

    public ZonePart? Part(string zone) => Array.Find(Parts, p => p.Code.Equals(zone, StringComparison.OrdinalIgnoreCase));

    /// <summary>Routes, spawn conditions and zone lines have numbers that two zones both use, so those of the later parts are moved up.</summary>
    public int Number(ZonePart part, int number) => number <= 0 ? number : number + Array.IndexOf(Parts, part) * NumbersPerPart;
    public const int NumbersPerPart = 100000;
}

/// <summary>
/// Zones that the game makes out of several of EverQuest's own, which are no places of their own any more. The converter joins their files on the player's computer, and
/// the game joins what lives in them when it reads it, so both always follow the originals. docs/reference/joined-zones.md
/// </summary>
public static class JoinedZones
{
    /// <summary>Raise this when the converter joins them differently. They are converted again then.</summary>
    public const int Version = 3;
    /// <summary>The folder among the extracted files that holds the joined ones.</summary>
    public const string Folder = "joined";

    /// <summary>
    /// EverQuest built the last 1,200 units of West Commons a second time at the end of East Commons, corner by corner, and the two
    /// copies lie 6700.81 apart. So the seam runs through ground that is the same in both, just past the tunnel to the East.
    /// </summary>
    private const float CommonsApart = -6700.81f, CommonsSeam = -1699.6f;

    /// <summary>
    /// The two Kunark borders on X and the one on Y run through passes that are the same in both zones to a millimeter. Only behind
    /// them all does Swamp of No Hope begin, so its line may go on to both sides.
    /// </summary>
    private const float WarsliksSeam = 4916f, JungleSeam = -1594f, SwampSeam = -4140f;

    public static readonly JoinedZone[] All =
    [
        new("commonlands", "The Commonlands",
        [
            new("commons", 0f, 0f, new Land(MinX: CommonsSeam)),
            new("ecommons", CommonsApart, 0f, new Land(MaxX: CommonsSeam)),
        ]),
        // The dunes on the way to the South differ by up to a meter from the middle. The sea is only in the Oasis, so its shore
        // stays the Oasis's down to the rocks between the two, and behind the first of these both have the same rocks.
        new("desertofro", "The Desert of Ro",
        [
            new("nro", 0f, 0f, new Land(MinY: -1447f)),
            new("oasis", 0f, -4432f, new Land(MinY: -5798f, MaxY: -1447f), new Land(MaxX: -841f, MinY: -6275f, MaxY: -5798f), new Land(MaxX: -941f, MinY: -6900f, MaxY: -6275f)),
            new("sro", 0f, -7879f, new Land(MinX: -841f, MinY: -6275f, MaxY: -5798f), new Land(MaxY: -6275f)),
        ], 250f),
        new("cabilisreach", "The Cabilis Reach",
        [
            new("fieldofbone", 0f, 0f, new Land(JungleSeam, WarsliksSeam, SwampSeam)),
            new("warslikswood", 8281.28f, 0f, new Land(MinX: WarsliksSeam, MinY: SwampSeam)),
            new("emeraldjungle", -6624.44f, 0f, new Land(MaxX: JungleSeam, MinY: SwampSeam)),
            new("swampofnohope", 0f, -8950.97f, new Land(MaxY: SwampSeam)),
        ], 100f, true)
        {
            // The three seas in the north are one here. From the islands at Y 3500 the backs of the cliffs of Warsliks Wood would show,
            // 550 meters away, and the walls around the Emerald Jungle.
            SeaFog = new(450f, .0105f, new Land(-1500f, 4700f, 3000f), new Land(MinX: 4700f, MinY: 4000f)),
            // The empty gaps on both sides of the Field of Bone's sea. Behind them the Emerald Jungle and Warsliks Wood end in the air.
            FogBanks =
            [
                new(new Land(-2130f, -1200f, -1000f, 6800f), 640f, 300f, 1800f, .045f),
                new(new Land(3880f, 4800f, 1700f, 5600f), 600f, 200f, 800f, .055f),
                new(new Land(4640f, 5460f, 3000f, 5600f), 600f, 200f, 800f, .055f),
            ],
        },
        new("burningdread", "The Burning Dreadlands",
        [
            new("burningwood", 0f, 0f, new Land(MinY: -4484f)),
            new("dreadlands", 0f, -8454.59f, new Land(MaxY: -4484f)),
        ], 300f),
        new("overthefrontier", "The Overthere Frontier",
        [
            new("frontiermtns", 0f, 0f, new Land(MaxY: 6026f)),
            new("overthere", 0f, 12038.88f, new Land(MinY: 6026f)),
        ], 100f),
        // Each border runs through the middle of a pass that both zones have. Butcherblock's southeast corner would lie on Lesser
        // Faydark, so it ends there, and a corner of Steamfont gives way to Greater Faydark.
        new("faydwer", "The Wilds of Faydwer",
        [
            new("gfaydark", 0f, 0f, new Land(-2500f, 2535f, MinY: -2500f), new Land(MaxX: -2500f, MinY: -2000f), new Land(-1400f, -800f, -2650f, -2500f), new Land(2535f, 2620f, -1800f, -1400f)),
            new("butcher", 5767.44f, -330.08f, new Land(MinX: 2535f, MinY: -1400f), new Land(2620f, MinY: -1800f, MaxY: -1400f), new Land(2535f, MinY: -2800f, MaxY: -1800f), new Land(4062f, MaxY: -2800f)),
            new("lfaydark", 86.25f, -4806.94f, new Land(-2161f, 4062f, MaxY: -2800f), new Land(-2161f, 2535f, -2800f, -2650f), new Land(-2161f, -1400f, -2650f, -2500f), new Land(-800f, 2535f, -2650f, -2500f)),
            new("steamfont", -4311.22f, -4472.45f, new Land(MaxX: -2161f, MaxY: -2500f), new Land(MaxX: -2500f, MinY: -2500f, MaxY: -2000f)) { ShiftZ = 108.47f },
        ], 100f, true, true)
        {
            // Two valleys of Butcherblock end at the ridge around Lesser Faydark, one with a tower in it.
            Opening = new Land(3140f, 4200f, -3040f, -2440f), OpeningHeight = -3f,
        },
    ];

    /// <summary>The joined zone that an old zone has become a part of, or null for any other. A trial leaves its parts where they are.</summary>
    public static (JoinedZone Zone, ZonePart Part)? Around(string? zone)
    {
        foreach (var joined in All)
            if (!joined.Trial && zone != null && joined.Part(zone) is { } part) return (joined, part);
        return null;
    }

    /// <summary>The zone that a player finds under this code. The old zones are only files that a joined one is made of.</summary>
    public static string Now(string zone) => Around(zone)?.Zone.Code ?? zone;

    public static JoinedZone? Find(string? zone) => Array.Find(All, z => z.Code.Equals(zone, StringComparison.OrdinalIgnoreCase));

    /// <summary>The zone whose sky, weather, music and the like a joined zone has. Any other zone is itself.</summary>
    public static string Like(string zone) => Find(zone)?.Parts[0].Code ?? zone;

    /// <summary>The name of a picture or material without the zone that EverQuest often puts before it. In a joined zone that is one of the old ones.</summary>
    public static string Bare(string name, string zone)
    {
        if (Find(zone) is { } joined)
        {
            foreach (var part in joined.Parts)
                if (name.StartsWith(part.Code + "_", StringComparison.OrdinalIgnoreCase)) return name[(part.Code.Length + 1)..];
        }
        return name.StartsWith(zone + "_", StringComparison.OrdinalIgnoreCase) ? name[(zone.Length + 1)..] : name;
    }

    /// <summary>A name for one old zone's part of a joined zone, for the weather there: "faydwer/butcher".</summary>
    public static string AreaOf(string zone, string part) => zone + "/" + part;

    /// <summary>The old zone in the name of an area. Any other name stays.</summary>
    public static string PartOf(string area) => area[(area.IndexOf('/') + 1)..];

    /// <summary>The joined zone in the name of an area. Any other name stays.</summary>
    public static string WholeOf(string area) => area.IndexOf('/') is >= 0 and var end ? area[..end] : area;

    /// <summary>Whether a zone is this one or a part of it.</summary>
    public static bool Holds(string zone, string other) => zone.Equals(other, StringComparison.OrdinalIgnoreCase) || Find(zone)?.Part(other) != null;
}
