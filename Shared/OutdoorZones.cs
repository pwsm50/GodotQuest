namespace CampCheck.Shared;

/// <summary>Which zones lie under the open sky, for the converter and the game.</summary>
public static class OutdoorZones
{
    /// <summary>
    /// Raise this when the rounding of the ground changes. Only the outdoor zones are converted again then, each when it is
    /// needed next. Raise Wire.Protocol as well, because game and server must stand on the same ground. docs/reference/ground-rounding.md.
    /// </summary>
    public const int GroundVersion = 1;

    private static readonly HashSet<string> Country = new(StringComparer.OrdinalIgnoreCase)
    {
        "beholder", "butcher", "cauldron", "commons", "eastkarana", "ecommons", "erudsxing", "everfrost", "fearplane", "feerrott", "innothule", "kithicor", "lakerathe",
        "lavastorm", "lfaydark", "misty", "nektulos", "northkarana", "nro", "oasis", "oot", "qey2hh1", "qeytoqrg", "rathemtn", "southkarana",
        "sro", "steamfont", "tox", "qeynos2", "freporte", "freportw",
        "burningwood", "dreadlands", "emeraldjungle", "fieldofbone", "firiona", "frontiermtns", "lakeofillomen", "overthere", "skyfire", "swampofnohope", "timorous",
        "trakanon", "warslikswood",
        "cobaltscar", "eastwastes", "greatdivide", "growthplane", "iceclad", "stonebrunt", "wakening", "westwastes",
        "dawnshroud", "grimling", "hollowshade", "jaggedpine", "letalis", "maiden", "mseru", "scarlet", "shadeweaver", "tenebrous", "thegrey", "twilight", "umbral",
        "hohonora", "poair", "podisease", "ponightmare", "poeartha", "pofire", "postorms", "potranquility", "povalor",
    };

    /// <summary>Outdoor zones where creatures have fixed places, so they are not open country.</summary>
    private static readonly HashSet<string> Others = new(StringComparer.OrdinalIgnoreCase)
    {
        "gfaydark", "qrg", "arena", "unrest", "mistmoore",
    };

    /// <summary>Cities under the open sky. Their ground is walls and streets, with almost nothing to round.</summary>
    private static readonly HashSet<string> Cities = new(StringComparer.OrdinalIgnoreCase) { "qeynos2", "freporte", "freportw" };

    /// <summary>Wide land where creatures roam.</summary>
    public static bool IsOpenCountry(string zone) => Country.Contains(JoinedZones.Like(zone));

    public static bool HasRoundedGround(string zone)
    {
        zone = JoinedZones.Like(zone);
        return Country.Contains(zone) && !Cities.Contains(zone) || Others.Contains(zone);
    }

    /// <summary>Where trees that hang in the air are left out. The Plane of Air is meant to float.</summary>
    public static bool ClearsHangingTrees(string zone) => HasRoundedGround(zone) && !zone.Equals("poair", StringComparison.OrdinalIgnoreCase);

    /// <summary>What zone.json has to say for the ground of a zone to be up to date.</summary>
    public static int GroundVersionOf(string zone)
        => (HasRoundedGround(zone) ? GroundVersion : 0) + (JoinedZones.Find(zone) != null ? JoinedZones.Version * 1000 : 0);
}
