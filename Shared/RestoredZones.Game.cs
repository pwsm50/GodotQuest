namespace CampCheck.Shared;

/// <summary>What the game and the converter ask, but not the extractor.</summary>
public static partial class RestoredZones
{
    /// <summary>What zone.json has to say for the objects of a zone to be up to date.</summary>
    public static int VersionOf(string zone)
        => JoinedZones.Find(zone) is { } joined ? joined.Parts.Max(p => VersionOf(p.Code)) : Zones.Contains(zone) || Cleared.Contains(zone) ? Converted : 0;

    /// <summary>Whether an extracted zone still has its objects taken apart. A joined one is old as long as one of its parts is.</summary>
    public static bool IsOld(EqZoneRef zone) => zone.Parts.Length > 0 ? Array.Exists(zone.Parts, IsOld) : IsOld(zone.Code, zone.FileFull);
}
