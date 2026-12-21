namespace CampCheck.Converter;

/// <summary>
/// Canonical EverQuest scale used by the converter.
/// Zone geometry in the extractor's glTF is in scene units: 1 scene unit = 10 EQ units (feet).
/// EQ zones are built at 1 EQ foot = 0.3048 m, so 1 scene unit = 3.048 m.
/// Characters and NPCs use the mod-approved character scale: 1 EQ foot = 0.36 m
/// (Wood Elf / Fayguard 5 ft = 1.80 m, Human 6 ft = 2.16 m, Ogre 9 ft = 3.24 m).
/// Source: docs/reference/race-heights.md and docs/reference/eq-test-space.md.
/// </summary>
internal static class EqRaceHeights
{
    /// <summary>Meters per transformed extractor scene unit (0.3048 m per EQ foot x 10 EQ units).</summary>
    public const float ZoneMetersPerSceneUnit = 3.048f;

    /// <summary>Meters per EQ foot for characters and NPCs (mod-approved look; see race-heights.md).</summary>
    public const float CharacterMetersPerFoot = 0.36f;

    public const float DefaultFeet = 6f;

    private static readonly Dictionary<string, (float Feet, string Race)> Aliases = BuildAliases();

    private static Dictionary<string, (float Feet, string Race)> BuildAliases()
    {
        var d = new Dictionary<string, (float Feet, string Race)>(StringComparer.OrdinalIgnoreCase);
        void Add(float feet, string race, params string[] keys)
        {
            foreach (string key in keys) d[key] = (feet, race);
        }
        // Playable races (EQEmu GetRaceGenderDefaultHeight, male/female equal).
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
        Add(6.0f, "Iksar", "iks", "iksar");
        // Guards and common NPC races.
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

    private static IEnumerable<string> Candidates(string? code, string? displayName)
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
            Add(c);
            int at = c.IndexOf('@');
            if (at > 0) Add(c[..at]);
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

    /// <summary>
    /// Resolve the rendered height in meters for a mob/character. Known races use the EQ height table.
    /// Unknown models fall back to the measured height if it is plausible, otherwise to a 6 ft humanoid.
    /// </summary>
    public static float ResolveHeightMeters(string? code, string? displayName, float measuredMeters, out string source)
    {
        if (TryGetFeet(code, displayName, out float feet, out string race))
        {
            source = $"{race} {feet:0.#} ft x {CharacterMetersPerFoot:0.00} m/ft";
            return feet * CharacterMetersPerFoot;
        }
        if (measuredMeters > 0.4f && measuredMeters <= 12f)
        {
            source = "measured model height";
            return measuredMeters;
        }
        source = $"default {DefaultFeet:0.#} ft humanoid";
        return DefaultFeet * CharacterMetersPerFoot;
    }
}
