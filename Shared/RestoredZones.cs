namespace CampCheck.Shared;

/// <summary>
/// Zones whose trees and some other objects were taken apart by an early version of the extractor: their parts stood where they
/// lie in EverQuest's files, not where the bones have them. Each is read from EverQuest once more before it is converted again.
/// docs/reference/eq-extractor.md
/// </summary>
public static class RestoredZones
{
    /// <summary>Raise this when the zones below have to be read again. Raise Wire.Protocol as well.</summary>
    private const int Version = 1;

    private static readonly HashSet<string> Zones = new(StringComparer.OrdinalIgnoreCase)
    {
        "emeraldjungle", "trakanon", "dreadlands", "stonebrunt", "timorous", "citymist", "firiona", "frontiermtns", "lakeofillomen", "overthere", "burningwood",
        "fieldofbone", "hole", "paineel", "swampofnohope", "qeynos2", "skyfire", "warslikswood", "droga", "fearplane", "nurga",
        "growthplane", "wakening", "mischiefplane", "eastwastes", "greatdivide", "iceclad", "templeveeshan", "westwastes",
    };

    /// <summary>Zones that were read correctly, but where EverQuest left trees in the air. They are only converted again. See the converter's HangingTrees.</summary>
    private static readonly HashSet<string> Cleared = new(StringComparer.OrdinalIgnoreCase)
    {
        "eastkarana", "gfaydark", "hohonora", "innothule", "jaggedpine", "kithicor", "lfaydark", "nektulos", "northkarana", "oot", "qey2hh1", "rathemtn", "southkarana", "sro",
    };

    /// <summary>What zone.json has to say for the objects of a zone to be up to date.</summary>
    public static int VersionOf(string zone)
        => JoinedZones.Find(zone) is { } joined ? joined.Parts.Max(p => VersionOf(p.Code)) : Zones.Contains(zone) || Cleared.Contains(zone) ? Version : 0;

    /// <summary>The extractor leaves this beside every zone that it writes.</summary>
    public const string Mark = "bones.txt";

    /// <summary>Whether an extracted zone still has its objects taken apart.</summary>
    public static bool IsOld(string zone, string gltf)
        => Zones.Contains(zone) && !(File.Exists(MarkOf(gltf)) && int.TryParse(File.ReadAllText(MarkOf(gltf)), out int made) && made >= Version);

    /// <summary>The same for a zone of the game. A joined one is old as long as one of its parts is.</summary>
    public static bool IsOld(EqZoneRef zone) => zone.Parts.Length > 0 ? Array.Exists(zone.Parts, IsOld) : IsOld(zone.Code, zone.FileFull);

    /// <summary>For the extractor, once a zone is complete.</summary>
    public static void SetMark(string gltf) => File.WriteAllText(MarkOf(gltf), Version.ToString());

    private static string MarkOf(string gltf) => Path.Combine(Path.GetDirectoryName(gltf)!, Mark);
}
