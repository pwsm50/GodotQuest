namespace CampCheck.Shared;

/// <summary>One of EverQuest's zones inside a joined zone. All places are in server coordinates.</summary>
/// <param name="ShiftX">What a place in the original zone gains on its way into the joined one.</param>
/// <param name="From">Along the axis on which the zones meet, in the joined zone's coordinates: this zone's ground begins here.</param>
/// <param name="To">And it ends here, where the next zone's begins.</param>
public sealed record ZonePart(string Code, float ShiftX, float ShiftY, float From, float To);

/// <summary>Several of EverQuest's zones without the zone lines between them.</summary>
/// <param name="AlongX">The zones lie one behind the other along server X, otherwise along server Y.</param>
public sealed record JoinedZone(string Code, string Name, bool AlongX, ZonePart[] Parts)
{
    /// <summary>Which of the original zones a place in the joined zone belongs to.</summary>
    public ZonePart At(float x, float y)
    {
        float along = AlongX ? x : y;
        return Array.Find(Parts, p => along >= p.From && along < p.To) ?? Parts[0];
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
    public const int Version = 1;
    /// <summary>The folder among the extracted files that holds the joined ones.</summary>
    public const string Folder = "joined";

    /// <summary>
    /// EverQuest built the last 1,200 units of West Commons a second time at the end of East Commons, corner by corner, and the two
    /// copies lie 6700.81 apart. So the seam runs through ground that is the same in both, just past the tunnel to the East.
    /// </summary>
    private const float CommonsApart = -6700.81f, CommonsSeam = -1699.6f;

    public static readonly JoinedZone[] All =
    [
        new("commonlands", "The Commonlands", true,
        [
            new("commons", 0f, 0f, CommonsSeam, float.PositiveInfinity),
            new("ecommons", CommonsApart, 0f, float.NegativeInfinity, CommonsSeam),
        ]),
    ];

    /// <summary>The joined zone that an old zone has become a part of, or null for any other.</summary>
    public static (JoinedZone Zone, ZonePart Part)? Around(string? zone)
    {
        foreach (var joined in All)
            if (zone != null && joined.Part(zone) is { } part) return (joined, part);
        return null;
    }

    /// <summary>The zone that a player finds under this code. The old zones are only files that a joined one is made of.</summary>
    public static string Now(string zone) => Around(zone)?.Zone.Code ?? zone;

    public static JoinedZone? Find(string? zone) => Array.Find(All, z => z.Code.Equals(zone, StringComparison.OrdinalIgnoreCase));

    /// <summary>The zone whose sky, weather, music and the like a joined zone has. Any other zone is itself.</summary>
    public static string Like(string zone) => Find(zone)?.Parts[0].Code ?? zone;

    /// <summary>Whether a zone is this one or a part of it.</summary>
    public static bool Holds(string zone, string other) => zone.Equals(other, StringComparison.OrdinalIgnoreCase) || Find(zone)?.Part(other) != null;
}
