using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Characters;

/// <summary>
/// Starting point for a race/class in its classic home city. EQ loc x/y/z/heading come from the public
/// ProjectEQ start_zones table (docs/reference/start_zones.json). The Godot zone cache has no EQ-to-world
/// matrix yet, so SpawnOffset/GuildHallOffset are relative to the zone focus/spawn anchor in metres; the
/// lead resolves ground height and loads the zone named by ZoneCode when it is converted.
/// </summary>
public sealed class StartLocationDef
{
    public RaceId Race { get; init; }
    public ClassId Class { get; init; }
    public string ZoneCode { get; init; } = "";
    public string ZoneName { get; init; } = "";
    public string CityName { get; init; } = "";
    public string GuildHallName { get; init; } = "";
    public string GuildMasterTitle { get; init; } = "";
    public float EqX { get; init; }
    public float EqY { get; init; }
    public float EqZ { get; init; }
    public float EqHeading { get; init; }
    public float SpawnOffsetX { get; init; }
    public float SpawnOffsetZ { get; init; }
    public float GuildHallOffsetX { get; init; }
    public float GuildHallOffsetZ { get; init; }
    public string Note { get; init; } = "";
    public bool IsClassicStart { get; init; } = true;
}

public static class StartLocationResolver
{
    public const float GuildHallRingRadiusMeters = 18f;

    private static readonly Dictionary<(RaceId, ClassId), StartLocationDef> _starts;
    private static readonly Dictionary<(RaceId, ClassId, DeityId), StartLocationDef> _byDeity;

    static StartLocationResolver()
    {
        _starts = BuildStarts();
        _byDeity = BuildByDeity();
        foreach (RaceDef race in ClassicCharacterData.Races.Values)
        {
            foreach (ClassId cls in race.PlayableClasses)
            {
                if (!_starts.ContainsKey((race.Id, cls)))
                    throw new InvalidOperationException($"No start location for {race.Name} {cls}.");
            }
        }
    }

    public static IReadOnlyDictionary<(RaceId, ClassId), StartLocationDef> All => _starts;

    /// <summary>
    /// Returns the classic start for a valid race/class pair. Non-classic pairs fall back to a valid class
    /// start for the same race (classic rules forbid those pairs anyway).
    /// </summary>
    public static StartLocationDef Get(RaceId race, ClassId cls)
    {
        if (_starts.TryGetValue((race, cls), out StartLocationDef? def)) return def;
        RaceDef raceDef = ClassicCharacterData.GetRace(race);
        ClassId fallbackClass = raceDef.PlayableClasses.Count > 0 ? raceDef.PlayableClasses[0] : ClassId.Warrior;
        StartLocationDef fallback = _starts[(race, fallbackClass)];
        return new StartLocationDef
        {
            Race = race,
            Class = cls,
            ZoneCode = fallback.ZoneCode,
            ZoneName = fallback.ZoneName,
            CityName = fallback.CityName,
            GuildHallName = $"{fallback.CityName} - {ClassDisplayName(cls)} Guild Hall",
            GuildMasterTitle = $"{ClassDisplayName(cls)} Guild Master",
            EqX = fallback.EqX,
            EqY = fallback.EqY,
            EqZ = fallback.EqZ,
            EqHeading = fallback.EqHeading,
            SpawnOffsetX = fallback.SpawnOffsetX,
            SpawnOffsetZ = fallback.SpawnOffsetZ,
            GuildHallOffsetX = fallback.GuildHallOffsetX,
            GuildHallOffsetZ = fallback.GuildHallOffsetZ,
            Note = "Not a classic race/class combination; using the race default start.",
            IsClassicStart = false,
        };
    }

    /// <summary>Where this character begins and belongs. Characters from before the deity counted keep the home they had.</summary>
    public static StartLocationDef Get(CharacterDraft draft)
        => draft.DeityHome && _byDeity.TryGetValue((draft.Race, draft.Class, draft.Deity), out var home) ? home : Get(draft.Race, draft.Class);

    /// <summary>Every start, with those that depend on the deity.</summary>
    public static IEnumerable<StartLocationDef> Everywhere => _starts.Values.Concat(_byDeity.Values);

    public static bool TryGet(RaceId race, ClassId cls, out StartLocationDef? location)
        => _starts.TryGetValue((race, cls), out location);

    public static string ClassDisplayName(ClassId cls) => ClassicCharacterData.GetClass(cls).Name;

    /// <summary>
    /// Followers of these deities start in another city than the rest of their class, with a guild that takes them.
    /// From start_zones of the TAKP database of November 2026.
    /// </summary>
    private static Dictionary<(RaceId, ClassId, DeityId), StartLocationDef> BuildByDeity()
    {
        var map = new Dictionary<(RaceId, ClassId, DeityId), StartLocationDef>();
        void Move(RaceId race, ClassId cls, string zone, float x, float y, float z, float heading, params DeityId[] deities)
        {
            var one = new Dictionary<(RaceId, ClassId), StartLocationDef>();
            Add(one, race, cls, zone, x, y, z, heading, "By deity.");
            foreach (var deity in deities) map[(race, cls, deity)] = one[(race, cls)];
        }
            Move(RaceId.Erudite, ClassId.Cleric, "paineel", 504, 1147, -38.22f, 0, DeityId.CazicThule);
            Move(RaceId.HalfElf, ClassId.Bard, "qeynos", -110, 537, 3.31f, 0, DeityId.Karana, DeityId.RodcetNife);
            Move(RaceId.HalfElf, ClassId.Paladin, "felwithea", -284, 0, 4f, 0, DeityId.Tunare);
            Move(RaceId.HalfElf, ClassId.Paladin, "qeynos", -441, -186, 3.31f, 0, DeityId.Karana);
            Move(RaceId.HalfElf, ClassId.Paladin, "qeynos2", -259, -162, 3.75f, 0, DeityId.RodcetNife);
            Move(RaceId.HalfElf, ClassId.Rogue, "gfaydark", -210, -501, 161.41f, 0, DeityId.Tunare);
            Move(RaceId.HalfElf, ClassId.Rogue, "qeynos2", 358, 54, 3.75f, 0, DeityId.Bertoxxulous, DeityId.Karana, DeityId.RodcetNife);
            Move(RaceId.HalfElf, ClassId.Warrior, "freporte", -290, -141, -80f, 0, DeityId.Innoruuk);
            Move(RaceId.HalfElf, ClassId.Warrior, "gfaydark", 304, 370, 77.41f, 0, DeityId.Tunare);
            Move(RaceId.HalfElf, ClassId.Warrior, "qeynos", -544, 58, 31.44f, 0, DeityId.Bertoxxulous, DeityId.Karana, DeityId.RodcetNife);
            Move(RaceId.Human, ClassId.Bard, "qeynos", -110, 537, 3.75f, 0, DeityId.Karana, DeityId.RodcetNife);
            Move(RaceId.Human, ClassId.Cleric, "freporte", -290, -141, -80f, 0, DeityId.Innoruuk);
            Move(RaceId.Human, ClassId.Cleric, "qeynos", -441, -186, 3.75f, 0, DeityId.Bertoxxulous, DeityId.Karana);
            Move(RaceId.Human, ClassId.Cleric, "qeynos2", -259, -162, 3.75f, 0, DeityId.RodcetNife);
            Move(RaceId.Human, ClassId.Enchanter, "freporte", -290, -141, -80f, 0, DeityId.Innoruuk);
            Move(RaceId.Human, ClassId.Enchanter, "qeynos", -433, -22, -24.25f, 0, DeityId.Bertoxxulous);
            Move(RaceId.Human, ClassId.Enchanter, "qeynos", -587, 351, 3.75f, 0, DeityId.Karana, DeityId.RodcetNife);
            Move(RaceId.Human, ClassId.Magician, "freporte", -290, -141, -80f, 0, DeityId.Innoruuk);
            Move(RaceId.Human, ClassId.Magician, "qeynos", -433, -22, -24.25f, 0, DeityId.Bertoxxulous);
            Move(RaceId.Human, ClassId.Magician, "qeynos", -587, 351, 3.75f, 0, DeityId.Karana, DeityId.RodcetNife);
            Move(RaceId.Human, ClassId.Monk, "freportw", -790, -196, -24f, 0, DeityId.Quellious);
            Move(RaceId.Human, ClassId.Necromancer, "qeynos", -433, -22, -24.25f, 0, DeityId.Bertoxxulous);
            Move(RaceId.Human, ClassId.Paladin, "qeynos", -441, -186, 3.75f, 0, DeityId.Karana);
            Move(RaceId.Human, ClassId.Paladin, "qeynos2", -259, -162, 3.75f, 0, DeityId.RodcetNife);
            Move(RaceId.Human, ClassId.Rogue, "qeynos2", 358, 54, 3.75f, 0, DeityId.Bertoxxulous, DeityId.Karana, DeityId.RodcetNife);
            Move(RaceId.Human, ClassId.ShadowKnight, "qeynos", -433, -22, -24.25f, 0, DeityId.Bertoxxulous);
            Move(RaceId.Human, ClassId.Warrior, "freporte", -290, -141, -80f, 0, DeityId.Innoruuk);
            Move(RaceId.Human, ClassId.Warrior, "qeynos", -544, 58, 31.75f, 0, DeityId.Bertoxxulous, DeityId.Karana, DeityId.RodcetNife);
            Move(RaceId.Human, ClassId.Wizard, "freporte", -290, -141, -80f, 0, DeityId.Innoruuk);
            Move(RaceId.Human, ClassId.Wizard, "qeynos", -433, -22, -24.25f, 0, DeityId.Bertoxxulous);
            Move(RaceId.Human, ClassId.Wizard, "qeynos", -587, 351, 3.75f, 0, DeityId.Karana, DeityId.RodcetNife);
        return map;
    }

    private static Dictionary<(RaceId, ClassId), StartLocationDef> BuildStarts()
    {
        unchecked
        {
            var map = new Dictionary<(RaceId, ClassId), StartLocationDef>();
            Add(map, RaceId.Human, ClassId.Bard, "freportn", 560, -145, 17.75f, 0, "North Freeport (classic human pick).");
            Add(map, RaceId.Human, ClassId.Cleric, "freportn", 201, -126, 17.75f, 0, "North Freeport.");
            Add(map, RaceId.Human, ClassId.Druid, "qrg", -430, -209, 6.75f, 384, "Surefall Glade.");
            Add(map, RaceId.Human, ClassId.Enchanter, "freportw", -812, 72, -52.22f, 0, "West Freeport."); // the source has x and y swapped
            Add(map, RaceId.Human, ClassId.Magician, "freportw", -747, 146, 31.75f, 0, "West Freeport.");
            Add(map, RaceId.Human, ClassId.Monk, "qeynos2", 288, 344, 3.75f, 128, "North Qeynos (agnostic monk start).");
            Add(map, RaceId.Human, ClassId.Necromancer, "freporte", -184, -68, -94.22f, 0, "East Freeport.");
            Add(map, RaceId.Human, ClassId.Paladin, "freportn", -183, 241, 3.75f, 0, "North Freeport, Hall of Truth.");
            Add(map, RaceId.Human, ClassId.Ranger, "qrg", 84, 127, 2.75f, 256, "Surefall Glade.");
            Add(map, RaceId.Human, ClassId.Rogue, "freporte", -864, -321, -108.22f, 0, "East Freeport.");
            Add(map, RaceId.Human, ClassId.ShadowKnight, "freporte", -303, -220, -108.22f, 0, "East Freeport.");
            Add(map, RaceId.Human, ClassId.Warrior, "freportw", -42, -309, -10.25f, 0, "West Freeport.");
            Add(map, RaceId.Human, ClassId.Wizard, "freportw", -710, 138, 17.75f, 0, "West Freeport.");

            Add(map, RaceId.Barbarian, ClassId.Rogue, "halas", 141, 271, 9.38f, 64, "Halas.");
            Add(map, RaceId.Barbarian, ClassId.Shaman, "halas", 449, 332, -19.62f, 64, "Halas; Tribunal shaman start.");
            Add(map, RaceId.Barbarian, ClassId.Warrior, "halas", -456, 560, -26.62f, 192, "Halas.");

            Add(map, RaceId.Erudite, ClassId.Cleric, "erudnext", -80, -639, 67.72f, 144, "Erudin.");
            Add(map, RaceId.Erudite, ClassId.Enchanter, "erudnint", 753, 536, 83.72f, 64, "Erudin Palace.");
            Add(map, RaceId.Erudite, ClassId.Magician, "erudnint", 920, 716, 83.72f, 0, "Erudin Palace.");
            Add(map, RaceId.Erudite, ClassId.Necromancer, "paineel", 840, 781, -22.25f, 0, "Paineel.");
            Add(map, RaceId.Erudite, ClassId.Paladin, "erudnext", -374, -1040, 51.72f, 192, "Erudin.");
            Add(map, RaceId.Erudite, ClassId.ShadowKnight, "paineel", 456, 880, -120.18f, 128, "Paineel.");
            Add(map, RaceId.Erudite, ClassId.Wizard, "erudnint", 740, 887, 83.72f, 192, "Erudin Palace.");

            Add(map, RaceId.WoodElf, ClassId.Bard, "gfaydark", 252, -234, 77.09f, 135, "Kelethin, Greater Faydark.");
            Add(map, RaceId.WoodElf, ClassId.Druid, "gfaydark", 226, -629, 77.06f, 160, "Kelethin, Greater Faydark.");
            Add(map, RaceId.WoodElf, ClassId.Ranger, "gfaydark", 523, -447, 117.53f, 128, "Kelethin, Greater Faydark.");
            Add(map, RaceId.WoodElf, ClassId.Rogue, "gfaydark", -216, -504, 161.09f, 160, "Kelethin, Greater Faydark.");
            Add(map, RaceId.WoodElf, ClassId.Warrior, "gfaydark", 283, 340, 77.09f, 205, "Kelethin, Greater Faydark.");

            Add(map, RaceId.HighElf, ClassId.Cleric, "felwithea", -445, 11, 0, 128, "North Felwithe.");
            Add(map, RaceId.HighElf, ClassId.Enchanter, "felwitheb", -830, 559, 4, 352, "South Felwithe.");
            Add(map, RaceId.HighElf, ClassId.Magician, "felwitheb", -603, 784, 4, 32, "South Felwithe.");
            Add(map, RaceId.HighElf, ClassId.Paladin, "felwithea", -317, 8, 8.75f, 416, "North Felwithe.");
            Add(map, RaceId.HighElf, ClassId.Wizard, "felwitheb", -422, 506, 0, 128, "South Felwithe.");

            Add(map, RaceId.DarkElf, ClassId.Cleric, "neriakc", -774, 405, -52.84f, 200, "Neriak Third Gate.");
            Add(map, RaceId.DarkElf, ClassId.Enchanter, "neriakb", -951, 144, -38.84f, 224, "Neriak Commons.");
            Add(map, RaceId.DarkElf, ClassId.Magician, "neriakb", -980, 148, -38.84f, 64, "Neriak Commons.");
            Add(map, RaceId.DarkElf, ClassId.Necromancer, "neriakc", -1253, 1255, -80.84f, 0, "Neriak Third Gate.");
            Add(map, RaceId.DarkElf, ClassId.Rogue, "neriakc", -1305, 634, -80.84f, 185, "Neriak Third Gate.");
            Add(map, RaceId.DarkElf, ClassId.ShadowKnight, "neriakc", -1238, 1255, -80.84f, 0, "Neriak Third Gate.");
            Add(map, RaceId.DarkElf, ClassId.Warrior, "neriakb", -1133, -76, -52.84f, 0, "Neriak Commons.");
            Add(map, RaceId.DarkElf, ClassId.Wizard, "neriakb", -947, 141, -38.84f, 192, "Neriak Commons.");

            Add(map, RaceId.HalfElf, ClassId.Bard, "freportn", 561, -126, 17.31f, 0, "North Freeport.");
            Add(map, RaceId.HalfElf, ClassId.Druid, "qrg", -413, -210, 5.74f, 192, "Surefall Glade.");
            Add(map, RaceId.HalfElf, ClassId.Paladin, "freportn", 328, 118, -24.56f, 0, "North Freeport.");
            Add(map, RaceId.HalfElf, ClassId.Ranger, "qrg", 84, 133, 2.44f, 128, "Surefall Glade.");
            Add(map, RaceId.HalfElf, ClassId.Rogue, "freporte", -864, -309, -108.53f, 0, "East Freeport.");
            Add(map, RaceId.HalfElf, ClassId.Warrior, "freportw", -44, -291, -10.56f, 0, "West Freeport."); // the source has x and y swapped

            Add(map, RaceId.Dwarf, ClassId.Cleric, "kaladimb", 132, 771, 2.5f, 0, "North Kaladim.");
            Add(map, RaceId.Dwarf, ClassId.Paladin, "kaladimb", 132, 1351, 46.47f, 128, "North Kaladim.");
            Add(map, RaceId.Dwarf, ClassId.Rogue, "kaladimb", 218, 546, -33.5f, 480, "North Kaladim.");
            Add(map, RaceId.Dwarf, ClassId.Warrior, "kaladima", 304, 41, 14.5f, 0, "South Kaladim.");

            Add(map, RaceId.Troll, ClassId.ShadowKnight, "grobb", -935, 515, 15, 372, "Grobb.");
            Add(map, RaceId.Troll, ClassId.Shaman, "grobb", -487, 39, 55, 256, "Grobb.");
            Add(map, RaceId.Troll, ClassId.Warrior, "grobb", -150, 310, 25, 364, "Grobb.");

            Add(map, RaceId.Ogre, ClassId.ShadowKnight, "oggok", -7, 334, 6.5f, 384, "Oggok.");
            Add(map, RaceId.Ogre, ClassId.Shaman, "oggok", 991, 648, 81.7f, 143, "Oggok.");
            Add(map, RaceId.Ogre, ClassId.Warrior, "oggok", 71, -2, -25, 0, "Oggok.");

            Add(map, RaceId.Halfling, ClassId.Cleric, "rivervale", -369, -228, -17.81f, 192, "Rivervale.");
            Add(map, RaceId.Halfling, ClassId.Druid, "rivervale", -424, -52, -11.81f, 0, "Rivervale.");
            Add(map, RaceId.Halfling, ClassId.Rogue, "rivervale", -181, -58, 40.19f, 224, "Rivervale.");
            Add(map, RaceId.Halfling, ClassId.Warrior, "rivervale", -152, 100, 46.16f, 144, "Rivervale.");

            Add(map, RaceId.Gnome, ClassId.Cleric, "akanon", -549, 1191, -40.09f, 192, "Ak'Anon.");
            Add(map, RaceId.Gnome, ClassId.Enchanter, "akanon", -993, 1092, 29.88f, 48, "Ak'Anon.");
            Add(map, RaceId.Gnome, ClassId.Magician, "akanon", -1023, 1093, 29.88f, 240, "Ak'Anon.");
            Add(map, RaceId.Gnome, ClassId.Necromancer, "akanon", -406, 2086, -182.06f, 0, "Ak'Anon.");
            Add(map, RaceId.Gnome, ClassId.Rogue, "akanon", -596, 1231, -54.09f, 240, "Ak'Anon.");
            Add(map, RaceId.Gnome, ClassId.Warrior, "akanon", -442, 854, -30.12f, 96, "Ak'Anon.");
            Add(map, RaceId.Gnome, ClassId.Wizard, "akanon", -992, 1065, 29.88f, 128, "Ak'Anon.");

            // Kunark and Luclin, from start_zones of the TAKP database of November 2026.
            Add(map, RaceId.Iksar, ClassId.Warrior, "cabeast", 16, -477, 59.72f, 0, "East Cabilis.");
            Add(map, RaceId.Iksar, ClassId.ShadowKnight, "cabeast", -189, 1027, 73.72f, 0, "East Cabilis.");
            Add(map, RaceId.Iksar, ClassId.Monk, "cabeast", -50, 421, 6.75f, 0, "East Cabilis.");
            Add(map, RaceId.Iksar, ClassId.Shaman, "cabeast", -189, 1017, 18.75f, 0, "East Cabilis.");
            Add(map, RaceId.Iksar, ClassId.Necromancer, "cabwest", 767, 311, 46.03f, 0, "West Cabilis.");
            Add(map, RaceId.Iksar, ClassId.Beastlord, "cabeast", -204, 1040, 45.72f, 0, "East Cabilis.");
            Add(map, RaceId.VahShir, ClassId.Warrior, "sharvahl", -535, -143, -259, 0, "Shar Vahl.");
            Add(map, RaceId.VahShir, ClassId.Bard, "sharvahl", 550, 0, -103.43f, 0, "Shar Vahl.");
            Add(map, RaceId.VahShir, ClassId.Rogue, "sharvahl", -300, 190, -247.5f, 0, "Shar Vahl.");
            Add(map, RaceId.VahShir, ClassId.Shaman, "sharvahl", 100, 55, -259.5f, 0, "Shar Vahl.");
            Add(map, RaceId.VahShir, ClassId.Beastlord, "sharvahl", 90, 275, -259.52f, 0, "Shar Vahl.");
            Add(map, RaceId.Barbarian, ClassId.Beastlord, "halas", 208, 585, 4.38f, 0, "Halas.");
            Add(map, RaceId.Troll, ClassId.Beastlord, "grobb", -454, -49, 74.86f, 0, "Grobb.");
            Add(map, RaceId.Ogre, ClassId.Beastlord, "oggok", 1074, 288, 81.7f, 0, "Oggok.");
            Add(map, RaceId.Halfling, ClassId.Paladin, "rivervale", -309, -228, -9, 0, "Rivervale.");
            Add(map, RaceId.Halfling, ClassId.Ranger, "rivervale", -320, -125, -5, 0, "Rivervale.");
            Add(map, RaceId.Gnome, ClassId.Paladin, "akanon", -559, 1281, -40.09f, 0, "Ak'Anon.");
            Add(map, RaceId.Gnome, ClassId.ShadowKnight, "akanon", -588, 2060, -182.06f, 0, "Ak'Anon.");

            return map;
        }
    }

    private static void Add(Dictionary<(RaceId, ClassId), StartLocationDef> map,
        RaceId race, ClassId cls, string zoneCode, float eqX, float eqY, float eqZ, float heading, string note)
    {
        (string zoneName, string cityName) = ZoneNames(zoneCode);
        string className = ClassDisplayName(cls);
        int classIndex = (int)cls;
        double angle = (Math.PI * 2.0 * classIndex / 15.0) - (Math.PI / 2.0);
        float ox = (float)Math.Cos(angle) * GuildHallRingRadiusMeters;
        float oz = (float)Math.Sin(angle) * GuildHallRingRadiusMeters;
        map[(race, cls)] = new StartLocationDef
        {
            Race = race,
            Class = cls,
            ZoneCode = zoneCode,
            ZoneName = zoneName,
            CityName = cityName,
            GuildHallName = $"{cityName} - {className} Guild Hall",
            GuildMasterTitle = $"{className} Guild Master",
            EqX = eqX,
            EqY = eqY,
            EqZ = eqZ,
            EqHeading = heading,
            // Spawn inside the class guild hall anchor: the lead places the hall there and finds safe ground.
            SpawnOffsetX = ox,
            SpawnOffsetZ = oz,
            GuildHallOffsetX = ox,
            GuildHallOffsetZ = oz,
            Note = note,
            IsClassicStart = true,
        };
    }

    private static (string ZoneName, string CityName) ZoneNames(string zoneCode) => zoneCode switch
    {
        "freportw" => ("West Freeport", "Freeport"),
        "freportn" => ("North Freeport", "Freeport"),
        "freporte" => ("East Freeport", "Freeport"),
        "qeynos" => ("South Qeynos", "Qeynos"),
        "qeynos2" => ("North Qeynos", "Qeynos"),
        "qrg" => ("Surefall Glade", "Surefall Glade"),
        "halas" => ("Halas", "Halas"),
        "erudnext" => ("Erudin", "Erudin"),
        "erudnint" => ("Erudin Palace", "Erudin"),
        "paineel" => ("Paineel", "Paineel"),
        "gfaydark" => ("Greater Faydark", "Kelethin"),
        "felwithea" => ("North Felwithe", "Felwithe"),
        "felwitheb" => ("South Felwithe", "Felwithe"),
        "neriakb" => ("Neriak Commons", "Neriak"),
        "neriakc" => ("Neriak Third Gate", "Neriak"),
        "kaladima" => ("South Kaladim", "Kaladim"),
        "kaladimb" => ("North Kaladim", "Kaladim"),
        "grobb" => ("Grobb", "Grobb"),
        "oggok" => ("Oggok", "Oggok"),
        "rivervale" => ("Rivervale", "Rivervale"),
        "akanon" => ("Ak'Anon", "Ak'Anon"),
        "cabeast" => ("East Cabilis", "Cabilis"),
        "cabwest" => ("West Cabilis", "Cabilis"),
        "sharvahl" => ("Shar Vahl", "Shar Vahl"),
        _ => (zoneCode, zoneCode),
    };
}
