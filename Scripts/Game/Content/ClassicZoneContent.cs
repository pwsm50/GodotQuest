using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Content;

/// <summary>
/// Curated classic-era EverQuest (1999-2001) zone content. The focus is the classic starting cities,
/// Kelethin/Greater Faydark, and their newbie zones. Zone lines follow the classic adjacency map
/// (Project 1999 wiki / EQ Atlas / EQ Archives). Spawn positions are offsets around the zone focus
/// anchor because the Godot zone cache does not yet carry an EQ-loc to world matrix.
/// </summary>
public static partial class ClassicZoneContentDatabase
{
    private static readonly Dictionary<string, ZoneContentDef> _zones = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, string> _zoneNames = BuildZoneNames();

    static ClassicZoneContentDatabase()
    {
        BuildAllZones();
    }

    public static IReadOnlyDictionary<string, ZoneContentDef> Zones => _zones;
    public static IReadOnlyDictionary<string, string> ZoneNames => _zoneNames;

    public static IReadOnlyList<string> ZoneCodes
    {
        get
        {
            var list = new List<string>(_zones.Keys);
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }
    }

    public static bool HasZone(string code) => _zones.ContainsKey(code);
    public static ZoneContentDef? GetZone(string code) => _zones.TryGetValue(code, out ZoneContentDef? zone) ? zone : null;

    public static string ZoneDisplayName(string zoneCode)
    {
        return _zoneNames.TryGetValue(zoneCode, out string? name) ? name : zoneCode;
    }

    public static GuildHallDef? GetGuildHall(string zoneCode, string className)
    {
        ZoneContentDef? zone = GetZone(zoneCode);
        if (zone == null) return null;
        string wanted = NormalizeClass(className);
        foreach (GuildHallDef hall in zone.GuildHalls)
            if (NormalizeClass(hall.ClassName) == wanted) return hall;
        return null;
    }

    public static List<GuildHallDef> GetGuildHallsForRace(string raceName)
    {
        var result = new List<GuildHallDef>();
        foreach (ZoneContentDef zone in _zones.Values)
            foreach (GuildHallDef hall in zone.GuildHalls)
                if (string.Equals(hall.RaceName, raceName, StringComparison.OrdinalIgnoreCase)) result.Add(hall);
        return result;
    }

    public static string NormalizeClass(string? className)
    {
        if (string.IsNullOrWhiteSpace(className)) return "";
        string s = className.Trim().ToUpperInvariant().Replace(" ", "").Replace("_", "").Replace("-", "");
        return s switch
        {
            "SHADOWKNIGHT" or "SHADOWKNIGHTS" or "SK" => "SHADOWKNIGHT",
            "NECRO" => "NECROMANCER",
            "WIZ" => "WIZARD",
            "MAG" => "MAGICIAN",
            "ENC" => "ENCHANTER",
            "BST" => "BEASTLORD",
            "CLR" => "CLERIC",
            "PAL" => "PALADIN",
            "RNG" => "RANGER",
            "DRU" => "DRUID",
            "BRD" => "BARD",
            "ROG" => "ROGUE",
            "SHM" => "SHAMAN",
            "WAR" => "WARRIOR",
            "MNK" => "MONK",
            _ => s,
        };
    }

    public static string ClassDisplayName(string className)
    {
        return NormalizeClass(className) switch
        {
            "SHADOWKNIGHT" => "Shadow Knight",
            "NECROMANCER" => "Necromancer",
            _ => System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(NormalizeClass(className).ToLowerInvariant()),
        };
    }

    private static Dictionary<string, string> BuildZoneNames()
    {
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["gfaydark"] = "Greater Faydark",
            ["crushbone"] = "Crushbone",
            ["butcher"] = "Butcherblock Mountains",
            ["lfaydark"] = "Lesser Faydark",
            ["felwithea"] = "Northern Felwithe",
            ["felwitheb"] = "Southern Felwithe",
            ["steamfont"] = "Steamfont Mountains",
            ["mistmoore"] = "Castle Mistmoore",
            ["freportw"] = "West Freeport",
            ["freportn"] = "North Freeport",
            ["freporte"] = "East Freeport",
            ["ecommons"] = "East Commonlands",
            ["commons"] = "West Commonlands",
            ["commonlands"] = "The Commonlands",
            ["nro"] = "Northern Desert of Ro",
            ["oot"] = "Ocean of Tears",
            ["erudsxing"] = "Erud's Crossing",
            ["qeynos"] = "South Qeynos",
            ["qeynos2"] = "North Qeynos",
            ["qeytoqrg"] = "Qeynos Hills",
            ["qey2hh1"] = "Western Plains of Karana",
            ["qrg"] = "Surefall Glade",
            ["qcat"] = "Qeynos Catacombs",
            ["halas"] = "Halas",
            ["everfrost"] = "Everfrost Peaks",
            ["blackburrow"] = "Blackburrow",
            ["erudnext"] = "Erudin",
            ["erudnint"] = "Erudin Palace",
            ["tox"] = "Toxxulia Forest",
            ["paineel"] = "Paineel",
            ["hole"] = "The Hole",
            ["warrens"] = "The Warrens",
            ["neriakb"] = "Neriak Commons",
            ["neriaka"] = "Neriak Foreign Quarter",
            ["neriakc"] = "Neriak Third Gate",
            ["nektulos"] = "Nektulos Forest",
            ["kaladima"] = "South Kaladim",
            ["kaladimb"] = "North Kaladim",
            ["grobb"] = "Grobb",
            ["innothule"] = "Innothule Swamp",
            ["oggok"] = "Oggok",
            ["feerrott"] = "The Feerrott",
            ["rivervale"] = "Rivervale",
            ["misty"] = "Misty Thicket",
            ["kithicor"] = "Kithicor Forest",
            ["akanon"] = "Ak'Anon",
        };
    }

}
