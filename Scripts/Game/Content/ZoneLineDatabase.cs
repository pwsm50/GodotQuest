using System.Collections.Generic;

namespace CampCheck.Game.Content;

/// <summary>Read-only facade for zone content and zone-line lookups.</summary>
public static class ZoneLineDatabase
{
    public static IReadOnlyList<ZoneLineDef> GetAllZoneLines() => ClassicZoneContentDatabase.GetAllZoneLines();
    public static IReadOnlyList<ZoneLineDef> GetZoneLines(string zoneCode) => ClassicZoneContentDatabase.GetZoneLines(zoneCode);
    public static ZoneContentDef? GetZone(string zoneCode) => ClassicZoneContentDatabase.GetZone(zoneCode);
    public static bool HasZone(string zoneCode) => ClassicZoneContentDatabase.HasZone(zoneCode);
    public static IReadOnlyList<string> ZoneCodes => ClassicZoneContentDatabase.ZoneCodes;
    public static IReadOnlyDictionary<string, string> ZoneNames => ClassicZoneContentDatabase.ZoneNames;
    public static string ZoneDisplayName(string zoneCode) => ClassicZoneContentDatabase.ZoneDisplayName(zoneCode);
}
