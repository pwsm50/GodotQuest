using Godot;

namespace CampCheck.World;

/// <summary>
/// Canonical EverQuest model scale used by the runtime and mirror of the converter's table.
/// Zone geometry: extractor scene unit = 10 EQ units (feet); 1 EQ foot = 0.3048 m, so 1 scene unit = 3.048 m.
/// Characters/NPCs: 1 EQ foot = 0.36 m, matching the mod-approved look in docs/reference/race-heights.md
/// (Wood Elf / Fayguard 5 ft = 1.80 m, Human 6 ft = 2.16 m, Barbarian 7 ft = 2.52 m, Troll 8 ft = 2.88 m,
/// Ogre 9 ft = 3.24 m, Dwarf 4 ft = 1.44 m, Halfling 3.5 ft = 1.26 m, Gnome 3 ft = 1.08 m).
/// </summary>
public static class EqRaceHeights
{
    /// <summary>Meters per transformed extractor scene unit for zone geometry.</summary>
    public const float ZoneMetersPerSceneUnit = 3.048f;

    /// <summary>Meters per EQ foot for character and NPC scale.</summary>
    public const float CharacterMetersPerFoot = 0.36f;

    public const float DefaultFeet = 6f;
    public const float MinHeightMeters = 0.4f;
    public const float MaxHeightMeters = 12f;

    private static readonly Dictionary<string, (float Feet, string Race)> Aliases = BuildAliases();

    private static Dictionary<string, (float Feet, string Race)> BuildAliases()
    {
        var d = new Dictionary<string, (float Feet, string Race)>(StringComparer.OrdinalIgnoreCase);
        void Add(float feet, string race, params string[] keys)
        {
            foreach (string key in keys) d[key] = (feet, race);
        }
        Add(6.0f, "Human", "hum", "human", "huf");
        Add(7.0f, "Barbarian", "bam", "baf", "bar", "barb", "barbarian");
        Add(6.0f, "Erudite", "erm", "erf", "erd", "erudite");
        Add(5.0f, "Wood Elf", "elm", "elf", "welf", "woodelf", "wood_elf", "woodelfmale");
        Add(6.0f, "High Elf", "him", "hif", "hie", "highelf", "high_elf");
        Add(5.0f, "Dark Elf", "dam", "daf", "def", "darkelf", "dark_elf");
        Add(5.5f, "Half Elf", "ham", "haf", "hef", "halfelf", "half_elf");
        Add(4.0f, "Dwarf", "dwm", "dwf", "dwarf");
        Add(8.0f, "Troll", "trm", "trf", "trl", "troll");
        Add(9.0f, "Ogre", "ogm", "ogf", "ogr", "ogre");
        Add(3.5f, "Halfling", "hom", "hof", "hfl", "halfling");
        Add(3.0f, "Gnome", "gnm", "gnf", "gnw", "gnome");
        Add(6.0f, "Iksar", "iks", "ikm", "ikf", "iksar");
        Add(7.0f, "Vah Shir", "kem", "kef", "vahshir", "vah_shir");
        Add(5.0f, "Fayguard", "gfm", "gff", "fayguard");
        Add(6.0f, "Felguard", "fgf", "fgu", "felguard");
        Add(6.0f, "Orc", "orc");
        Add(4.0f, "Goblin", "gob", "goblin");
        Add(7.0f, "Gnoll", "gnl", "gnoll");
        Add(5.0f, "Kobold", "kob", "kobold");
        Add(6.0f, "Skeleton", "skl", "ske", "skeleton");
        Add(6.0f, "Zombie", "zom", "zombie");
        Add(3.5f, "Wolf", "wlf", "wolf");
        Add(6.0f, "Bear", "ber", "bear");
        Add(3.0f, "Spider", "spi", "spider");
        Add(2.0f, "Snake", "snk", "snake");
        Add(1.5f, "Rat", "rat");
        Add(2.0f, "Bat", "bat");
        Add(4.0f, "Ghoul", "ghl", "ghoul");
        Add(2.0f, "Pixie", "pix", "pixie", "faerie", "fairy");
        Add(14.0f, "Treant", "tre", "treant");
        Add(21.0f, "Giant", "gia", "giant");
        Add(30.0f, "Dragon", "dra", "dragon");
        Add(7.0f, "Elemental", "ele", "elemental");
        Add(3.0f, "Imp", "imp");
        return d;
    }

    private static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var chars = new char[value.Length];
        int n = 0;
        bool lastSep = true;
        foreach (char c in value.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(c)) { chars[n++] = c; lastSep = false; }
            else if (!lastSep) { chars[n++] = '_'; lastSep = true; }
        }
        if (n > 0 && chars[n - 1] == '_') n--;
        return new string(chars, 0, n);
    }

    private static List<string> Candidates(string? code, string? displayName)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var list = new List<string>();
        void Add(string? value)
        {
            string norm = Normalize(value);
            if (norm.Length == 0 || !seen.Add(norm)) return;
            list.Add(norm);
        }
        string c = Normalize(code);
        if (c.Length > 0)
        {
            int at = c.IndexOf('@');
            Add(at > 0 ? c[..at] : c);
        }
        string name = Normalize(displayName);
        if (name.Length > 0)
        {
            Add(name);
            string[] parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0) Add(parts[0]);
            if (parts.Length >= 2) Add(parts[0] + parts[1]);
            if (parts.Length >= 2) Add(parts[0] + "_" + parts[1]);
        }
        return list;
    }

    public static bool TryGetFeet(string? code, string? displayName, out float feet, out string race)
    {
        foreach (string candidate in Candidates(code, displayName))
            if (Aliases.TryGetValue(candidate, out var hit))
            {
                feet = hit.Feet;
                race = hit.Race;
                return true;
            }
        feet = DefaultFeet;
        race = "";
        return false;
    }

    public static float HeightMetersForRace(string? code, string? displayName)
        => TryGetFeet(code, displayName, out float feet, out _) ? feet * CharacterMetersPerFoot : DefaultFeet * CharacterMetersPerFoot;

    public static bool IsKnownRace(string? code, string? displayName) => TryGetFeet(code, displayName, out _, out _);

    /// <summary>
    /// Resolve the rendered height in meters. Known races always use the EQ height table so a bad cached or
    /// measured height can never make a human guard or wood elf giant. Unknown models keep a plausible measured
    /// height or fall back to a 6 ft humanoid.
    /// </summary>
    public static float ResolveHeightMeters(string? code, string? displayName, float measuredMeters, out string source)
    {
        if (TryGetFeet(code, displayName, out float feet, out string race))
        {
            source = $"{race} {feet:0.#} ft x {CharacterMetersPerFoot:0.00} m/ft";
            return feet * CharacterMetersPerFoot;
        }
        if (measuredMeters > MinHeightMeters && measuredMeters <= MaxHeightMeters)
        {
            source = "measured model height";
            return measuredMeters;
        }
        // An implausible measured height (for example a stale cache using old scene scale with mesh-unit
        // bounds) falls back to a 6 ft humanoid instead of producing a giant model.
        source = $"default {DefaultFeet:0.#} ft humanoid";
        return DefaultFeet * CharacterMetersPerFoot;
    }

    public static float ResolveHeightMeters(string? code, string? displayName, float measuredMeters)
        => ResolveHeightMeters(code, displayName, measuredMeters, out _);
}
