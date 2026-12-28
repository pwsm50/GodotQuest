using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Content;

namespace CampCheck.Game.Characters;

/// <summary>The playable races through Planes of Power. The number is saved and sent, so new ones go at the end.</summary>
public enum RaceId
{
    Human,
    Barbarian,
    Erudite,
    WoodElf,
    HighElf,
    DarkElf,
    HalfElf,
    Dwarf,
    Troll,
    Ogre,
    Halfling,
    Gnome,
    Iksar,
    VahShir,
}

/// <summary>How well someone sees in the dark, from worst to best.</summary>
public enum NightSight
{
    None,
    Infravision,
    Ultravision,
}

/// <summary>The playable classes in EverQuest's own order. Beastlords came with Luclin.</summary>
public enum ClassId
{
    Warrior,
    Cleric,
    Paladin,
    Ranger,
    ShadowKnight,
    Druid,
    Monk,
    Bard,
    Rogue,
    Shaman,
    Necromancer,
    Wizard,
    Magician,
    Enchanter,
    Beastlord,
}

/// <summary>Classic EverQuest only had two body/gender models per race.</summary>
public enum GenderId
{
    Male,
    Female,
}

/// <summary>The seven primary attributes shown on the classic EverQuest character sheet.</summary>
public enum StatId
{
    Strength,
    Stamina,
    Agility,
    Dexterity,
    Wisdom,
    Intelligence,
    Charisma,
}

/// <summary>Deities available in the classic era, including Agnostic and Veeshan (bard-only).</summary>
public enum DeityId
{
    Agnostic,
    Bertoxxulous,
    BrellSerilis,
    Bristlebane,
    CazicThule,
    ErollisiMarr,
    Innoruuk,
    Karana,
    MithanielMarr,
    Prexus,
    Quellious,
    RallosZek,
    RodcetNife,
    SolusekRo,
    TheTribunal,
    Tunare,
    Veeshan,
}

public enum ModifierSourceType
{
    Base,
    ClassAdjustment,
    BonusPoint,
    Equipment,
    Buff,
    Debuff,
    Other,
}

public static class StatIds
{
    public static readonly StatId[] All =
    {
        StatId.Strength,
        StatId.Stamina,
        StatId.Agility,
        StatId.Dexterity,
        StatId.Wisdom,
        StatId.Intelligence,
        StatId.Charisma,
    };

    public static string Code(StatId stat) => stat switch
    {
        StatId.Strength => "STR",
        StatId.Stamina => "STA",
        StatId.Agility => "AGI",
        StatId.Dexterity => "DEX",
        StatId.Wisdom => "WIS",
        StatId.Intelligence => "INT",
        StatId.Charisma => "CHA",
        _ => stat.ToString().ToUpperInvariant(),
    };

    public static string DisplayName(StatId stat) => stat switch
    {
        StatId.Strength => "Strength",
        StatId.Stamina => "Stamina",
        StatId.Agility => "Agility",
        StatId.Dexterity => "Dexterity",
        StatId.Wisdom => "Wisdom",
        StatId.Intelligence => "Intelligence",
        StatId.Charisma => "Charisma",
        _ => stat.ToString(),
    };

    public static string Summary(StatId stat) => stat switch
    {
        StatId.Strength => "Melee damage and carrying weight.",
        StatId.Stamina => "Maximum hit points.",
        StatId.Agility => "Avoidance and armor class.",
        StatId.Dexterity => "Weapon accuracy and skill-up speed.",
        StatId.Wisdom => "Priest mana pool.",
        StatId.Intelligence => "Caster mana pool and skill-up speed.",
        StatId.Charisma => "Merchant prices and bard songs.",
        _ => "",
    };

    public static bool TryParseCode(string? code, out StatId stat)
    {
        stat = default;
        if (string.IsNullOrWhiteSpace(code)) return false;
        switch (code.Trim().ToUpperInvariant())
        {
            case "STR":
            case "STRENGTH": stat = StatId.Strength; return true;
            case "STA":
            case "STAMINA": stat = StatId.Stamina; return true;
            case "AGI":
            case "AGILITY": stat = StatId.Agility; return true;
            case "DEX":
            case "DEXTERITY": stat = StatId.Dexterity; return true;
            case "WIS":
            case "WISDOM": stat = StatId.Wisdom; return true;
            case "INT":
            case "INTELLIGENCE": stat = StatId.Intelligence; return true;
            case "CHA":
            case "CHARISMA": stat = StatId.Charisma; return true;
            default: return false;
        }
    }
}

public sealed class DeityDef
{
    public DeityId Id { get; init; }
    public string Name { get; init; } = "";
    public string Title { get; init; } = "";
    public string Alignment { get; init; } = "Neutral";
    public string Summary { get; init; } = "";

    public string DisplayName => string.IsNullOrWhiteSpace(Title) ? Name : $"{Name}, {Title}";
}

public sealed class RaceDef
{
    public RaceId Id { get; init; }
    public string Name { get; init; } = "";
    /// <summary>Two-letter EQ race prefix (hum -> "hu"). Male model code = prefix + "m", female = prefix + "f".</summary>
    public string EqModelPrefix { get; init; } = "";
    /// <summary>Male EQ extractor model code (for example hum, elm, gnm). Use <see cref="ModelCode"/> for a gender.</summary>
    public string EqModelCode => EqModelPrefix + "m";
    /// <summary>EQ extractor race code for the selected gender: hum/huf, bam/baf, elm/elf, gnm/gnf, ...</summary>
    public string ModelCode(GenderId gender) => EqModelPrefix + (gender == GenderId.Female ? "f" : "m");
    /// <summary>Classic P99 race base attributes (before class adjustments; see docs in the research notes).</summary>
    public IReadOnlyDictionary<StatId, int> BaseStats { get; init; } = new Dictionary<StatId, int>();
    public IReadOnlyList<ClassId> PlayableClasses { get; init; } = Array.Empty<ClassId>();
    /// <summary>Union of deities allowed for at least one playable class of this race.</summary>
    public IReadOnlyList<DeityId> Deities { get; internal set; } = Array.Empty<DeityId>();
    /// <summary>EQ head texture variants: faces 0..9 (10 faces per race/gender).</summary>
    public int FaceCount { get; init; } = ClassicCharacterData.DefaultFaceCount;
    public float HeightFeet { get; init; }
    /// <summary>At EverQuest's own scale, see <see cref="ClassicHeights"/>.</summary>
    public float HeightMeters => HeightFeet * ClassicHeights.MetersPerFoot;
    public string StartingCities { get; init; } = "";
    public float ExperienceMultiplier { get; init; } = 1f;
    public string Note { get; init; } = "";
}

public sealed class ClassDef
{
    public ClassId Id { get; init; }
    public string Name { get; init; } = "";
    public string Abbreviation { get; init; } = "";
    public string Archetype { get; init; } = "";
    public string Role { get; init; } = "";
    public IReadOnlyDictionary<StatId, int> StatAdjustments { get; init; } = new Dictionary<StatId, int>();
    public IReadOnlyList<RaceId> PlayableRaces { get; internal set; } = Array.Empty<RaceId>();
    public IReadOnlyList<DeityId> Deities { get; internal set; } = Array.Empty<DeityId>();
    /// <summary>Classic creation bonus points for reference (20-30); this game uses 20 for every class.</summary>
    public int ClassicBonusPoints { get; init; } = 20;
    /// <summary>Classic EQ class experience multiplier (Warrior 0.9, Cleric 1.0, Paladin 1.4, ...).</summary>
    public float ExperienceMultiplier { get; init; } = 1f;
    public StatId? ManaStat { get; init; }
    public bool IsHybrid { get; init; }
    public bool IsManaUser => ManaStat.HasValue;
    public int BaseHp { get; init; } = 20;
    public int HpPerLevel { get; init; } = 10;
    public float ManaPerLevel { get; init; } = 12f;
    public float ManaPerStat { get; init; } = 3f;
    public string PrimaryAttributes { get; init; } = "";
}

/// <summary>
/// Classic character-creation tables. Sources: Project 1999 Wiki (Character Races, Deities, Experience),
/// Allakhazam race/class starting stats, Prima official EverQuest strategy guide class modifiers, and the
/// in-repo docs/reference/start-zones.md / start_zones.json (public ProjectEQ start data).
/// </summary>
public static class ClassicCharacterData
{
    private static readonly Dictionary<RaceId, RaceDef> _races;
    private static readonly Dictionary<ClassId, ClassDef> _classes;
    private static readonly Dictionary<DeityId, DeityDef> _deities;
    private static readonly Dictionary<(RaceId Race, ClassId Class), IReadOnlyList<DeityId>> _allowedDeities;

    public const int DefaultFaceCount = 8;

    static ClassicCharacterData()
    {
        _deities = BuildDeities().ToDictionary(d => d.Id);
        _races = BuildRaces().ToDictionary(r => r.Id);
        _classes = BuildClasses().ToDictionary(c => c.Id);

        foreach (ClassDef cls in _classes.Values)
        {
            cls.PlayableRaces = _races.Values
                .Where(r => r.PlayableClasses.Contains(cls.Id))
                .Select(r => r.Id)
                .ToArray();
        }

        _allowedDeities = BuildAllowedDeities();
        foreach (RaceDef race in _races.Values)
        {
            race.Deities = _allowedDeities
                .Where(kv => kv.Key.Race == race.Id)
                .SelectMany(kv => kv.Value)
                .Distinct()
                .OrderBy(d => d)
                .ToArray();
        }
        foreach (ClassDef cls in _classes.Values)
        {
            cls.Deities = _allowedDeities
                .Where(kv => kv.Key.Class == cls.Id)
                .SelectMany(kv => kv.Value)
                .Distinct()
                .OrderBy(d => d)
                .ToArray();
        }

        // Fail loudly if a classic race/class pair is missing a deity choice or a start location.
        foreach (RaceDef race in _races.Values)
        {
            foreach (ClassId cls in race.PlayableClasses)
            {
                if (!_allowedDeities.TryGetValue((race.Id, cls), out IReadOnlyList<DeityId>? list) || list.Count == 0)
                    throw new InvalidOperationException($"No classic deity defined for {race.Name} {cls}.");
            }
        }
    }

    public static IReadOnlyDictionary<RaceId, RaceDef> Races => _races;
    public static IReadOnlyDictionary<ClassId, ClassDef> Classes => _classes;
    public static IReadOnlyDictionary<DeityId, DeityDef> Deities => _deities;

    public static RaceDef GetRace(RaceId id) => _races[id];

    /// <summary>What each race is born with. Dark elves see best, and humans, barbarians and erudites see nothing special.</summary>
    public static NightSight SightOf(RaceId race) => race switch
    {
        RaceId.Human or RaceId.Barbarian or RaceId.Erudite => NightSight.None,
        RaceId.DarkElf => NightSight.Ultravision,
        _ => NightSight.Infravision,
    };
    public static ClassDef GetClass(ClassId id) => _classes[id];
    public static DeityDef GetDeity(DeityId id) => _deities[id];

    /// <summary>The expansion a race came with, 0 for the original game.</summary>
    public static int Era(RaceId race) => race switch { RaceId.Iksar => Expansions.Kunark, RaceId.VahShir => Expansions.Luclin, _ => Expansions.Classic };

    public static int Era(ClassId cls) => cls == ClassId.Beastlord ? Expansions.Luclin : Expansions.Classic;

    /// <summary>The expansion from which a race can be a class. Luclin also gave halflings and gnomes new classes.</summary>
    public static int Era(RaceId race, ClassId cls) => (race, cls) is (RaceId.Halfling, ClassId.Paladin or ClassId.Ranger) or (RaceId.Gnome, ClassId.Paladin or ClassId.ShadowKnight)
        ? Expansions.Luclin : Math.Max(Era(race), Era(cls));

    public static bool IsValidCombo(RaceId race, ClassId cls)
        => _races.TryGetValue(race, out RaceDef? r) && r.PlayableClasses.Contains(cls);

    public static IReadOnlyList<ClassId> GetPlayableClasses(RaceId race)
        => _races.TryGetValue(race, out RaceDef? r) ? r.PlayableClasses : Array.Empty<ClassId>();

    public static IReadOnlyList<DeityId> GetDeities(RaceId race, ClassId cls)
        => _allowedDeities.TryGetValue((race, cls), out IReadOnlyList<DeityId>? list) ? list : Array.Empty<DeityId>();

    public static IReadOnlyList<int> GetFaces(RaceId race)
    {
        int count = _races.TryGetValue(race, out RaceDef? r) ? r.FaceCount : DefaultFaceCount;
        var faces = new int[count];
        for (int i = 0; i < count; i++) faces[i] = i;
        return faces;
    }

    private static IEnumerable<DeityDef> BuildDeities()
    {
        yield return new DeityDef { Id = DeityId.Agnostic, Name = "Agnostic", Title = "Unaligned", Alignment = "Neutral", Summary = "You bow to no altar, and no god will answer for you." };
        yield return new DeityDef { Id = DeityId.Bertoxxulous, Name = "Bertoxxulous", Title = "the Plaguebringer", Alignment = "Evil", Summary = "All things rot. His followers spread the plague in secret, and call it a blessing." };
        yield return new DeityDef { Id = DeityId.BrellSerilis, Name = "Brell Serilis", Title = "the Duke of Below", Alignment = "Good", Summary = "He shaped the caverns of the Underfoot, and filled them with folk who love stone." };
        yield return new DeityDef { Id = DeityId.Bristlebane, Name = "Bristlebane", Title = "the King of Thieves", Alignment = "Neutral", Summary = "He smiles upon the clever, the merry, and the light of finger." };
        yield return new DeityDef { Id = DeityId.CazicThule, Name = "Cazic-Thule", Title = "the Faceless", Alignment = "Evil", Summary = "Fear is his only gospel. In his temples, the screams are the hymn." };
        yield return new DeityDef { Id = DeityId.ErollisiMarr, Name = "Erollisi Marr", Title = "the Queen of Love", Alignment = "Good", Summary = "For love her faithful will endure anything, and in its defense they are terrible." };
        yield return new DeityDef { Id = DeityId.Innoruuk, Name = "Innoruuk", Title = "the Prince of Hate", Alignment = "Evil", Summary = "Father of the Teir'Dal. He asks for hatred, and is never left wanting." };
        yield return new DeityDef { Id = DeityId.Karana, Name = "Karana", Title = "the Rainkeeper", Alignment = "Good", Summary = "His rains feed the plains, and his thunder walks before the righteous." };
        yield return new DeityDef { Id = DeityId.MithanielMarr, Name = "Mithaniel Marr", Title = "the Lightbearer", Alignment = "Good", Summary = "Truth, valor and an unbroken oath. He asks for no less." };
        yield return new DeityDef { Id = DeityId.Prexus, Name = "Prexus", Title = "the Oceanlord", Alignment = "Neutral", Summary = "All waters are his, and every sailor's prayer finds its way to him." };
        yield return new DeityDef { Id = DeityId.Quellious, Name = "Quellious", Title = "the Tranquil", Alignment = "Good", Summary = "Still the mind, and the storm outside will pass. So teaches the Tranquil." };
        yield return new DeityDef { Id = DeityId.RallosZek, Name = "Rallos Zek", Title = "the Warlord", Alignment = "Evil", Summary = "The strong shall rule, and the weak shall be trampled. War is his only prayer." };
        yield return new DeityDef { Id = DeityId.RodcetNife, Name = "Rodcet Nife", Title = "the Prime Healer", Alignment = "Good", Summary = "Where there is sickness his servants will be found, and there they stand against the plague." };
        yield return new DeityDef { Id = DeityId.SolusekRo, Name = "Solusek Ro", Title = "the Burning Prince", Alignment = "Neutral", Summary = "He bends for no one, and burns whatever will not bend. Power is its own reward." };
        yield return new DeityDef { Id = DeityId.TheTribunal, Name = "The Tribunal", Title = "the Six Hammers", Alignment = "Neutral", Summary = "Six there are who weigh every deed. The guilty shall not go unpunished." };
        yield return new DeityDef { Id = DeityId.Tunare, Name = "Tunare", Title = "the Mother of All", Alignment = "Good", Summary = "Every leaf, beast and elf is her child, and she grieves for each that falls." };
        yield return new DeityDef { Id = DeityId.Veeshan, Name = "Veeshan", Title = "the Wurmqueen", Alignment = "Neutral", Summary = "With one claw she marked the face of Norrath and claimed it for her brood." };
    }

    private static IEnumerable<RaceDef> BuildRaces()
    {
        // Base attributes: Project 1999 Wiki "Character Races" / Allakhazam race table.
        // Class availability: Project 1999 Wiki classic race pages. Heights: docs/reference/race-heights.md.
        yield return Race("Human", "hu", 75, 75, 75, 75, 75, 75, 75, 6.0f, 1.0f, "Freeport, Qeynos, Surefall Glade",
            new[] { ClassId.Bard, ClassId.Cleric, ClassId.Druid, ClassId.Enchanter, ClassId.Magician, ClassId.Monk, ClassId.Necromancer, ClassId.Paladin, ClassId.Ranger, ClassId.Rogue, ClassId.ShadowKnight, ClassId.Warrior, ClassId.Wizard },
            "The youngest people of Antonica, and the most restless. Their banners fly over Qeynos and Freeport, and no road in Norrath is without their footprints.");
        yield return Race("Barbarian", "ba", 103, 95, 82, 70, 70, 60, 55, 7.0f, 1.05f, "Halas",
            new[] { ClassId.Rogue, ClassId.Shaman, ClassId.Warrior, ClassId.Beastlord },
            "Children of the frozen north, raised in Halas on ice, ale and honor. They fear little, and flee from even less.");
        yield return Race("Erudite", "er", 60, 70, 70, 70, 83, 107, 70, 6.0f, 1.0f, "Erudin, Paineel",
            new[] { ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Necromancer, ClassId.Paladin, ClassId.ShadowKnight, ClassId.Wizard },
            "Scholars of far Odus who left the world of men to seek perfection. In the white halls of Erudin, ignorance is the only sin.");
        yield return Race("Wood Elf", "el", 65, 65, 95, 80, 80, 75, 75, 5.0f, 1.0f, "Kelethin (Greater Faydark)",
            new[] { ClassId.Bard, ClassId.Druid, ClassId.Ranger, ClassId.Rogue, ClassId.Warrior },
            "Tunare's children of the bough, whose city of Kelethin sways high in the Faydark. Few hear them coming. Fewer still hear them leave.");
        yield return Race("High Elf", "hi", 55, 65, 85, 70, 95, 92, 80, 6.0f, 1.0f, "Felwithe",
            new[] { ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Paladin, ClassId.Wizard },
            "The Koada'Dal, firstborn of Tunare. Behind the marble walls of Felwithe they keep the old grace, and an older pride.");
        yield return Race("Dark Elf", "da", 60, 65, 90, 75, 83, 99, 60, 5.0f, 1.0f, "Neriak",
            new[] { ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Necromancer, ClassId.Rogue, ClassId.ShadowKnight, ClassId.Warrior, ClassId.Wizard },
            "The Teir'Dal, shaped by Innoruuk out of stolen elves and hatred. From lightless Neriak they watch the world above, and wait.");
        yield return Race("Half Elf", "ha", 70, 70, 90, 85, 60, 75, 75, 5.5f, 1.0f, "Freeport, Qeynos, Kelethin, Surefall Glade",
            new[] { ClassId.Bard, ClassId.Druid, ClassId.Paladin, ClassId.Ranger, ClassId.Rogue, ClassId.Warrior },
            "Born of two peoples and claimed by neither. They make their homes where they are welcome, and their names wherever the road leads.");
        yield return Race("Dwarf", "dw", 90, 90, 70, 90, 83, 60, 45, 4.0f, 1.0f, "Kaladim",
            new[] { ClassId.Cleric, ClassId.Paladin, ClassId.Rogue, ClassId.Warrior },
            "Brell's own, hewn from the roots of the Butcherblocks. In the halls of Kaladim a dwarf's word is as sound as the stone it is sworn upon.");
        yield return Race("Troll", "tr", 108, 109, 83, 75, 60, 52, 40, 8.0f, 1.2f, "Grobb",
            new[] { ClassId.ShadowKnight, ClassId.Shaman, ClassId.Warrior, ClassId.Beastlord },
            "Out of the muck of Grobb they come, always hungry. Cut a troll and the wound closes. Offend one and the pot is already boiling.");
        yield return Race("Ogre", "og", 130, 122, 70, 70, 67, 60, 37, 9.0f, 1.15f, "Oggok",
            new[] { ClassId.ShadowKnight, ClassId.Shaman, ClassId.Warrior, ClassId.Beastlord },
            "Once they marched on the gods themselves, and for that their wits were taken. Their strength was not. All of Oggok shakes when they walk.");
        yield return Race("Halfling", "ho", 70, 75, 95, 90, 80, 67, 50, 3.5f, 0.95f, "Rivervale",
            new[] { ClassId.Cleric, ClassId.Druid, ClassId.Rogue, ClassId.Warrior, ClassId.Paladin, ClassId.Ranger },
            "Merry folk of Rivervale, fond of jumjum, ale and other people's pockets. Danger seldom notices them until it is far too late.");
        yield return Race("Gnome", "gn", 60, 70, 85, 85, 67, 98, 60, 3.0f, 1.0f, "Ak'Anon",
            new[] { ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Necromancer, ClassId.Rogue, ClassId.Warrior, ClassId.Wizard, ClassId.Paladin, ClassId.ShadowKnight },
            "Tinkers of clockwork Ak'Anon, where every gear asks a question. If it whirs, a gnome built it. If it explodes, a gnome is taking notes.");
        // Kunark and Luclin. Attributes: char_create_point_allocations of the TAKP database of November 2026, less the class adjustments.
        yield return Race("Iksar", "ik", 70, 70, 90, 85, 80, 75, 55, 6.0f, 1.2f, "Cabilis",
            new[] { ClassId.Monk, ClassId.Necromancer, ClassId.ShadowKnight, ClassId.Shaman, ClassId.Warrior, ClassId.Beastlord },
            "Scaled heirs of a fallen empire. In Cabilis they serve Cazic-Thule and remember that all of Kunark was once theirs. The warm-bloods have forgotten it.");
        yield return Race("Vah Shir", "ke", 90, 75, 90, 70, 70, 65, 65, 7.0f, 1.0f, "Shar Vahl",
            new[] { ClassId.Bard, ClassId.Rogue, ClassId.Shaman, ClassId.Warrior, ClassId.Beastlord },
            "Great cats, torn from Odus to the moon with the ground beneath them. Out of dust they built Shar Vahl, and forgot nothing.");
    }

    private static RaceDef Race(string name, string prefix, int str, int sta, int agi, int dex, int wis, int intel, int cha,
        float heightFeet, float xpMod, string cities, ClassId[] classes, string note)
    {
        RaceId id = Enum.Parse<RaceId>(name.Replace(" ", ""));
        return new RaceDef
        {
            Id = id,
            Name = name,
            EqModelPrefix = prefix,
            BaseStats = new Dictionary<StatId, int>
            {
                [StatId.Strength] = str,
                [StatId.Stamina] = sta,
                [StatId.Agility] = agi,
                [StatId.Dexterity] = dex,
                [StatId.Wisdom] = wis,
                [StatId.Intelligence] = intel,
                [StatId.Charisma] = cha,
            },
            PlayableClasses = classes,
            HeightFeet = heightFeet,
            StartingCities = cities,
            ExperienceMultiplier = xpMod,
            Note = note,
        };
    }

    private static IEnumerable<ClassDef> BuildClasses()
    {
        // Class attribute adjustments: Prima official EverQuest strategy guide class ability modifier table
        // (matches Allakhazam and P99 starting stat tables for every classic race).
        yield return Class(ClassId.Warrior, "WAR", "Tank", "When the line breaks, the warrior does not. With steel in hand and scars for a history, they stand where the blows fall thickest so that others may live.",
            Adjust(StatId.Strength, 10, StatId.Stamina, 10, StatId.Agility, 5),
            classicBonus: 25, xp: 0.9f, manaStat: null, hybrid: false, baseHp: 30, hpPerLevel: 16,
            primary: "Strength, Stamina, Agility");
        yield return Class(ClassId.Cleric, "CLR", "Priest", "The voice of a god among mortals. Clerics close wounds that should have been fatal, call the fallen back to life, and send the restless dead to their graves.",
            Adjust(StatId.Strength, 5, StatId.Stamina, 5, StatId.Wisdom, 10),
            classicBonus: 30, xp: 1.0f, manaStat: StatId.Wisdom, hybrid: false, baseHp: 22, hpPerLevel: 10,
            primary: "Wisdom, Stamina");
        yield return Class(ClassId.Paladin, "PAL", "Tank", "Sworn to a god and bound by honor, the paladin carries light into the dark places of Norrath. The sick are healed by their hands, and the undead burn before them.",
            Adjust(StatId.Strength, 10, StatId.Stamina, 5, StatId.Wisdom, 5, StatId.Charisma, 10),
            classicBonus: 20, xp: 1.4f, manaStat: StatId.Wisdom, hybrid: true, baseHp: 24, hpPerLevel: 12,
            manaPerLevel: 8f, manaPerStat: 2f, primary: "Strength, Stamina, Wisdom, Charisma");
        yield return Class(ClassId.Ranger, "RNG", "Hybrid", "Wardens of the wild, with a blade in each hand and the forest at their backs. No trail is too cold for a ranger, and no arrow is loosed without cause.",
            Adjust(StatId.Strength, 5, StatId.Stamina, 10, StatId.Agility, 10, StatId.Wisdom, 5),
            classicBonus: 20, xp: 1.4f, manaStat: StatId.Wisdom, hybrid: true, baseHp: 22, hpPerLevel: 11,
            manaPerLevel: 7f, manaPerStat: 2f, primary: "Strength, Stamina, Agility, Wisdom");
        yield return Class(ClassId.ShadowKnight, "SHD", "Tank", "They took up the sword, and then a darker study. Shadow knights drink the life from those they strike down, and the dead rise to march beside them.",
            Adjust(StatId.Strength, 10, StatId.Stamina, 5, StatId.Intelligence, 10, StatId.Charisma, 5),
            classicBonus: 20, xp: 1.4f, manaStat: StatId.Intelligence, hybrid: true, baseHp: 24, hpPerLevel: 12,
            manaPerLevel: 8f, manaPerStat: 2f, primary: "Strength, Stamina, Intelligence, Charisma");
        yield return Class(ClassId.Druid, "DRU", "Priest", "Keepers of the old groves. The roots rise at a druid's word, the sky answers their anger, and the rings of stone carry them across the world.",
            Adjust(StatId.Stamina, 10, StatId.Wisdom, 10),
            classicBonus: 30, xp: 1.0f, manaStat: StatId.Wisdom, hybrid: false, baseHp: 20, hpPerLevel: 10,
            primary: "Wisdom, Stamina");
        yield return Class(ClassId.Monk, "MNK", "Melee", "Discipline is their armor and the empty hand their weapon. A monk can fell a giant with a kick, or lie so still that death itself passes by.",
            Adjust(StatId.Strength, 5, StatId.Stamina, 5, StatId.Agility, 10, StatId.Dexterity, 10),
            classicBonus: 20, xp: 1.2f, manaStat: null, hybrid: false, baseHp: 24, hpPerLevel: 14,
            primary: "Strength, Stamina, Agility, Dexterity");
        yield return Class(ClassId.Bard, "BRD", "Melee", "There is power in a song well sung. Bards quicken weary feet, mend hearts and madden beasts, and theirs are the tales by which heroes are remembered.",
            Adjust(StatId.Strength, 5, StatId.Dexterity, 10, StatId.Charisma, 10),
            classicBonus: 25, xp: 1.4f, manaStat: null, hybrid: true, baseHp: 20, hpPerLevel: 9,
            primary: "Dexterity, Charisma, Stamina");
        yield return Class(ClassId.Rogue, "ROG", "Melee", "A shadow at the door, a purse gone light, a knife between the ribs. No lock in Norrath was ever forged that a patient rogue could not open.",
            Adjust(StatId.Agility, 10, StatId.Dexterity, 10),
            classicBonus: 30, xp: 0.905f, manaStat: null, hybrid: false, baseHp: 20, hpPerLevel: 9,
            primary: "Strength, Agility, Dexterity");
        yield return Class(ClassId.Shaman, "SHM", "Priest", "They speak, and the spirits listen. Shamans lend the strength of the bear to their kin, lay sickness upon their foes, and never walk without their wolf.",
            Adjust(StatId.Stamina, 5, StatId.Wisdom, 10, StatId.Charisma, 5),
            classicBonus: 30, xp: 1.0f, manaStat: StatId.Wisdom, hybrid: false, baseHp: 22, hpPerLevel: 10,
            primary: "Wisdom, Stamina, Charisma");
        yield return Class(ClassId.Necromancer, "NEC", "Caster", "To them the grave is only a beginning. Necromancers command the dead, wither the living, and pay for their power in lives, though seldom their own.",
            Adjust(StatId.Dexterity, 10, StatId.Intelligence, 10),
            classicBonus: 30, xp: 1.1f, manaStat: StatId.Intelligence, hybrid: false, baseHp: 18, hpPerLevel: 7,
            primary: "Intelligence, Stamina, Dexterity");
        yield return Class(ClassId.Wizard, "WIZ", "Caster", "Fire, ice and lightning, called down with a word. None in Norrath can match a wizard's fury, nor the gates they open between distant lands.",
            Adjust(StatId.Stamina, 10, StatId.Intelligence, 10),
            classicBonus: 30, xp: 1.1f, manaStat: StatId.Intelligence, hybrid: false, baseHp: 18, hpPerLevel: 7,
            primary: "Intelligence, Stamina");
        yield return Class(ClassId.Magician, "MAG", "Caster", "Earth, air, fire and water all answer when a magician calls. They conjure servants from the elements, and blades and bread out of nothing at all.",
            Adjust(StatId.Stamina, 10, StatId.Intelligence, 10),
            classicBonus: 30, xp: 1.1f, manaStat: StatId.Intelligence, hybrid: false, baseHp: 18, hpPerLevel: 7,
            primary: "Intelligence, Stamina");
        yield return Class(ClassId.Enchanter, "ENC", "Caster", "Trust nothing you see. Enchanters still a raging mob with a glance, bend beasts to their will, and wear any face in Norrath but their own.",
            Adjust(StatId.Intelligence, 10, StatId.Charisma, 10),
            classicBonus: 30, xp: 1.1f, manaStat: StatId.Intelligence, hybrid: false, baseHp: 18, hpPerLevel: 7,
            primary: "Intelligence, Charisma, Stamina");
        yield return Class(ClassId.Beastlord, "BST", "Hybrid", "Half of every beastlord walks on four legs. They fight with bare hands beside a companion bound to them for life, and the spirits of the wild answer to both.",
            Adjust(StatId.Stamina, 10, StatId.Agility, 5, StatId.Wisdom, 10, StatId.Charisma, 5),
            classicBonus: 20, xp: 1.0f, manaStat: StatId.Wisdom, hybrid: true, baseHp: 24, hpPerLevel: 14,
            manaPerLevel: 7f, manaPerStat: 2f, primary: "Strength, Stamina, Dexterity, Wisdom");
    }

    private static IReadOnlyDictionary<StatId, int> Adjust(StatId s1, int a1)
        => new Dictionary<StatId, int> { [s1] = a1 };

    private static IReadOnlyDictionary<StatId, int> Adjust(StatId s1, int a1, StatId s2, int a2)
        => new Dictionary<StatId, int> { [s1] = a1, [s2] = a2 };

    private static IReadOnlyDictionary<StatId, int> Adjust(StatId s1, int a1, StatId s2, int a2, StatId s3, int a3)
        => new Dictionary<StatId, int> { [s1] = a1, [s2] = a2, [s3] = a3 };

    private static IReadOnlyDictionary<StatId, int> Adjust(StatId s1, int a1, StatId s2, int a2, StatId s3, int a3, StatId s4, int a4)
        => new Dictionary<StatId, int> { [s1] = a1, [s2] = a2, [s3] = a3, [s4] = a4 };

    private static ClassDef Class(ClassId id, string abbrev, string archetype, string role,
        IReadOnlyDictionary<StatId, int> adjustments, int classicBonus, float xp, StatId? manaStat, bool hybrid,
        int baseHp, int hpPerLevel, string primary, float manaPerLevel = 12f, float manaPerStat = 3f)
        => new()
        {
            Id = id,
            Name = id switch
            {
                ClassId.ShadowKnight => "Shadow Knight",
                _ => id.ToString(),
            },
            Abbreviation = abbrev,
            Archetype = archetype,
            Role = role,
            StatAdjustments = adjustments,
            ClassicBonusPoints = classicBonus,
            ExperienceMultiplier = xp,
            ManaStat = manaStat,
            IsHybrid = hybrid,
            BaseHp = baseHp,
            HpPerLevel = hpPerLevel,
            ManaPerLevel = manaPerLevel,
            ManaPerStat = manaPerStat,
            PrimaryAttributes = primary,
        };

    private static Dictionary<(RaceId, ClassId), IReadOnlyList<DeityId>> BuildAllowedDeities()
    {
        var map = new Dictionary<(RaceId, ClassId), List<DeityId>>();
        void Add(DeityId deity, RaceId race, params ClassId[] classes)
        {
            foreach (ClassId cls in classes)
            {
                var key = (race, cls);
                if (!map.TryGetValue(key, out List<DeityId>? list))
                {
                    list = new List<DeityId>();
                    map[key] = list;
                }
                if (!list.Contains(deity)) list.Add(deity);
            }
        }

        // Compiled from the classic deity eligibility list (Altar of Gaming / Project 1999 Wiki). What came with
        // Kunark and Luclin is from char_create_combinations of the TAKP database.
        Add(DeityId.CazicThule, RaceId.Iksar, ClassId.Monk, ClassId.Necromancer, ClassId.ShadowKnight, ClassId.Shaman, ClassId.Warrior, ClassId.Beastlord);
        Add(DeityId.Agnostic, RaceId.VahShir, ClassId.Bard, ClassId.Rogue, ClassId.Shaman, ClassId.Warrior, ClassId.Beastlord);
        Add(DeityId.MithanielMarr, RaceId.Barbarian, ClassId.Beastlord);
        Add(DeityId.TheTribunal, RaceId.Barbarian, ClassId.Beastlord);
        Add(DeityId.CazicThule, RaceId.Troll, ClassId.Beastlord);
        Add(DeityId.Innoruuk, RaceId.Troll, ClassId.Beastlord);
        Add(DeityId.RallosZek, RaceId.Ogre, ClassId.Beastlord);
        Add(DeityId.Karana, RaceId.Halfling, ClassId.Paladin, ClassId.Ranger);
        Add(DeityId.BrellSerilis, RaceId.Gnome, ClassId.Paladin);
        Add(DeityId.Bertoxxulous, RaceId.Gnome, ClassId.ShadowKnight);

        Add(DeityId.Agnostic, RaceId.Human, ClassId.Bard, ClassId.Enchanter, ClassId.Magician, ClassId.Monk, ClassId.Rogue, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.Agnostic, RaceId.Barbarian, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.Agnostic, RaceId.DarkElf, ClassId.Enchanter, ClassId.Magician, ClassId.Rogue, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.Agnostic, RaceId.Dwarf, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.Agnostic, RaceId.Erudite, ClassId.Enchanter, ClassId.Magician, ClassId.Wizard);
        Add(DeityId.Agnostic, RaceId.Gnome, ClassId.Enchanter, ClassId.Magician, ClassId.Rogue, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.Agnostic, RaceId.HalfElf, ClassId.Bard, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.Agnostic, RaceId.Halfling, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.Agnostic, RaceId.HighElf, ClassId.Enchanter, ClassId.Magician, ClassId.Wizard);
        Add(DeityId.Agnostic, RaceId.Ogre, ClassId.Warrior);
        Add(DeityId.Agnostic, RaceId.Troll, ClassId.Warrior);
        Add(DeityId.Agnostic, RaceId.WoodElf, ClassId.Bard, ClassId.Rogue, ClassId.Warrior);

        Add(DeityId.Bertoxxulous, RaceId.Gnome, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Necromancer, ClassId.Rogue, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.Bertoxxulous, RaceId.HalfElf, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.Bertoxxulous, RaceId.Human, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Necromancer, ClassId.Rogue, ClassId.ShadowKnight, ClassId.Warrior, ClassId.Wizard);

        Add(DeityId.BrellSerilis, RaceId.Dwarf, ClassId.Cleric, ClassId.Paladin, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.BrellSerilis, RaceId.Gnome, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Rogue, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.BrellSerilis, RaceId.HalfElf, ClassId.Bard);
        Add(DeityId.BrellSerilis, RaceId.Halfling, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.BrellSerilis, RaceId.Human, ClassId.Bard);
        Add(DeityId.BrellSerilis, RaceId.WoodElf, ClassId.Bard);

        Add(DeityId.Bristlebane, RaceId.Barbarian, ClassId.Rogue);
        Add(DeityId.Bristlebane, RaceId.DarkElf, ClassId.Rogue);
        Add(DeityId.Bristlebane, RaceId.Dwarf, ClassId.Rogue);
        Add(DeityId.Bristlebane, RaceId.Gnome, ClassId.Cleric, ClassId.Rogue);
        Add(DeityId.Bristlebane, RaceId.HalfElf, ClassId.Bard, ClassId.Rogue);
        Add(DeityId.Bristlebane, RaceId.Halfling, ClassId.Cleric, ClassId.Rogue);
        Add(DeityId.Bristlebane, RaceId.Human, ClassId.Bard, ClassId.Rogue);
        Add(DeityId.Bristlebane, RaceId.WoodElf, ClassId.Bard, ClassId.Rogue);

        Add(DeityId.CazicThule, RaceId.Erudite, ClassId.Cleric, ClassId.Necromancer, ClassId.ShadowKnight);
        Add(DeityId.CazicThule, RaceId.Ogre, ClassId.ShadowKnight, ClassId.Warrior);
        Add(DeityId.CazicThule, RaceId.Troll, ClassId.ShadowKnight, ClassId.Shaman, ClassId.Warrior);

        Add(DeityId.ErollisiMarr, RaceId.HalfElf, ClassId.Bard, ClassId.Paladin, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.ErollisiMarr, RaceId.HighElf, ClassId.Enchanter, ClassId.Magician, ClassId.Wizard);
        Add(DeityId.ErollisiMarr, RaceId.Human, ClassId.Bard, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Paladin, ClassId.Rogue, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.ErollisiMarr, RaceId.WoodElf, ClassId.Bard);

        Add(DeityId.Innoruuk, RaceId.DarkElf, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Necromancer, ClassId.Rogue, ClassId.ShadowKnight, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.Innoruuk, RaceId.HalfElf, ClassId.Warrior);
        Add(DeityId.Innoruuk, RaceId.Human, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Necromancer, ClassId.Rogue, ClassId.ShadowKnight, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.Innoruuk, RaceId.Troll, ClassId.ShadowKnight, ClassId.Shaman, ClassId.Warrior);

        Add(DeityId.Karana, RaceId.HalfElf, ClassId.Bard, ClassId.Druid, ClassId.Paladin, ClassId.Ranger, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.Karana, RaceId.Halfling, ClassId.Druid);
        Add(DeityId.Karana, RaceId.HighElf, ClassId.Enchanter, ClassId.Magician, ClassId.Wizard);
        Add(DeityId.Karana, RaceId.Human, ClassId.Bard, ClassId.Cleric, ClassId.Druid, ClassId.Enchanter, ClassId.Magician, ClassId.Paladin, ClassId.Ranger, ClassId.Rogue, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.Karana, RaceId.WoodElf, ClassId.Bard, ClassId.Rogue, ClassId.Warrior);

        Add(DeityId.MithanielMarr, RaceId.HalfElf, ClassId.Bard, ClassId.Paladin, ClassId.Warrior);
        Add(DeityId.MithanielMarr, RaceId.HighElf, ClassId.Enchanter, ClassId.Magician, ClassId.Wizard);
        Add(DeityId.MithanielMarr, RaceId.Human, ClassId.Bard, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Paladin, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.MithanielMarr, RaceId.WoodElf, ClassId.Bard);

        Add(DeityId.Prexus, RaceId.Erudite, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Paladin, ClassId.Wizard);
        Add(DeityId.Prexus, RaceId.HalfElf, ClassId.Bard, ClassId.Warrior);
        Add(DeityId.Prexus, RaceId.Human, ClassId.Bard);
        Add(DeityId.Prexus, RaceId.WoodElf, ClassId.Bard);

        Add(DeityId.Quellious, RaceId.Erudite, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Paladin, ClassId.Wizard);
        Add(DeityId.Quellious, RaceId.HalfElf, ClassId.Bard);
        Add(DeityId.Quellious, RaceId.Human, ClassId.Bard, ClassId.Monk);
        Add(DeityId.Quellious, RaceId.WoodElf, ClassId.Bard);

        Add(DeityId.RallosZek, RaceId.Barbarian, ClassId.Warrior);
        Add(DeityId.RallosZek, RaceId.DarkElf, ClassId.Warrior);
        Add(DeityId.RallosZek, RaceId.Gnome, ClassId.Warrior);
        Add(DeityId.RallosZek, RaceId.HalfElf, ClassId.Bard, ClassId.Warrior);
        Add(DeityId.RallosZek, RaceId.Halfling, ClassId.Warrior);
        Add(DeityId.RallosZek, RaceId.Human, ClassId.Bard, ClassId.Warrior);
        Add(DeityId.RallosZek, RaceId.Ogre, ClassId.ShadowKnight, ClassId.Shaman, ClassId.Warrior);
        Add(DeityId.RallosZek, RaceId.WoodElf, ClassId.Bard, ClassId.Warrior);

        Add(DeityId.RodcetNife, RaceId.HalfElf, ClassId.Bard, ClassId.Paladin, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.RodcetNife, RaceId.Human, ClassId.Bard, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Paladin, ClassId.Rogue, ClassId.Warrior, ClassId.Wizard);
        Add(DeityId.RodcetNife, RaceId.WoodElf, ClassId.Bard);

        Add(DeityId.SolusekRo, RaceId.DarkElf, ClassId.Wizard);
        Add(DeityId.SolusekRo, RaceId.Erudite, ClassId.Wizard);
        Add(DeityId.SolusekRo, RaceId.Gnome, ClassId.Wizard);
        Add(DeityId.SolusekRo, RaceId.HalfElf, ClassId.Bard);
        Add(DeityId.SolusekRo, RaceId.HighElf, ClassId.Wizard);
        Add(DeityId.SolusekRo, RaceId.Human, ClassId.Bard, ClassId.Wizard);
        Add(DeityId.SolusekRo, RaceId.WoodElf, ClassId.Bard);

        Add(DeityId.TheTribunal, RaceId.Barbarian, ClassId.Rogue, ClassId.Shaman, ClassId.Warrior);
        Add(DeityId.TheTribunal, RaceId.HalfElf, ClassId.Bard, ClassId.Warrior);
        Add(DeityId.TheTribunal, RaceId.Human, ClassId.Bard);
        Add(DeityId.TheTribunal, RaceId.WoodElf, ClassId.Bard);

        Add(DeityId.Tunare, RaceId.HalfElf, ClassId.Bard, ClassId.Druid, ClassId.Paladin, ClassId.Ranger, ClassId.Rogue, ClassId.Warrior);
        Add(DeityId.Tunare, RaceId.HighElf, ClassId.Cleric, ClassId.Enchanter, ClassId.Magician, ClassId.Paladin);
        Add(DeityId.Tunare, RaceId.Human, ClassId.Bard, ClassId.Druid, ClassId.Ranger);
        Add(DeityId.Tunare, RaceId.WoodElf, ClassId.Bard, ClassId.Druid, ClassId.Ranger, ClassId.Rogue, ClassId.Warrior);

        Add(DeityId.Veeshan, RaceId.HalfElf, ClassId.Bard);
        Add(DeityId.Veeshan, RaceId.Human, ClassId.Bard);
        Add(DeityId.Veeshan, RaceId.WoodElf, ClassId.Bard);

        // Keep only classic-valid race/class pairs, sorted by deity id for stable UI ordering.
        var result = new Dictionary<(RaceId, ClassId), IReadOnlyList<DeityId>>();
        foreach (RaceDef race in _races.Values)
        {
            foreach (ClassId cls in race.PlayableClasses)
            {
                IReadOnlyList<DeityId> deities = map.TryGetValue((race.Id, cls), out List<DeityId>? found)
                    ? found.Distinct().OrderBy(d => d).ToArray()
                    : Array.Empty<DeityId>();
                result[(race.Id, cls)] = deities;
            }
        }
        return result;
    }
}

/// <summary>Classic character height rule shared by the converter, mobs, and player.</summary>
public static class ClassicHeights
{
    /// <summary>
    /// One unit of a model is one unit of the zone, 0.3048 m, and a size 5 person is 6.71 units tall. So a foot of a race's
    /// height is 0.409 m: Wood Elf (5 ft) = 2.05 m, Human (6 ft) = 2.45 m, Ogre (9 ft) = 3.68 m.
    /// </summary>
    public const float MetersPerFoot = 0.3048f * 6.71f / 5f;

    public static float GetHeightMeters(RaceId race)
        => ClassicCharacterData.GetRace(race).HeightFeet * MetersPerFoot;

    public static float GetHeightFeet(RaceId race)
        => ClassicCharacterData.GetRace(race).HeightFeet;
}

/// <summary>
/// Classic EverQuest experience curve (Project 1999 Wiki "Experience"; Quarm.Guide experience treatise):
/// total XP to complete level L = L^3 * classMod * raceMod * 1000 * hellMod(L).
/// Level 1 ends at 1,000 XP for a baseline human cleric; level 50 ends at 175,000,000 XP.
/// </summary>
public static class ClassicLeveling
{
    /// <summary>The highest level of the last expansion.</summary>
    public const int LastLevel = 65;
    /// <summary>How far the opened expansions let anyone get: 50, 60 from Kunark and 65 from Planes of Power.</summary>
    public static int MaxLevel => MaxLevelOf(Expansions.Open);
    public static int MaxLevelOf(int expansion) => expansion >= Expansions.PlanesOfPower ? LastLevel : expansion >= Expansions.Kunark ? 60 : 50;
    public const int AutoGrantMaxLevel = 20;
    public const long XpPerLevelCubeUnit = 1000;

    public static float ClassMultiplier(ClassId cls)
        => ClassicCharacterData.GetClass(cls).ExperienceMultiplier;

    public static float RaceMultiplier(RaceId race)
        => ClassicCharacterData.GetRace(race).ExperienceMultiplier;

    /// <summary>Hell level modifiers: 30-34 1.1, 35-39 1.2, 40-44 1.3, 45-50 1.4, then GetEXPForLevel of the EQMacEmu server.</summary>
    public static float HellMultiplier(int level) => level switch
    {
        < 30 => 1.0f,
        <= 34 => 1.1f,
        <= 39 => 1.2f,
        <= 44 => 1.3f,
        <= 50 => 1.4f,
        51 => 1.5f, 52 => 1.6f, 53 => 1.7f, 54 => 1.9f, 55 => 2.1f, 56 => 2.3f, 57 => 2.5f, 58 => 2.7f,
        59 or 60 => 3f, 61 => 3.225f, 62 => 3.45f, 63 => 3.675f, 64 => 3.9f,
        _ => 4.125f,
    };

    /// <summary>Total cumulative XP at which a character finishes the given level.</summary>
    public static long TotalXpAtEndOfLevel(RaceId race, ClassId cls, int level)
    {
        if (level <= 0) return 0;
        level = Math.Min(level, LastLevel);
        decimal l = level;
        // Decimal keeps the classic multipliers exact (float 1.4 is 1.3999999...); Human Cleric 50 = 175,000,000.
        decimal xp = l * l * l * (decimal)ClassMultiplier(cls) * (decimal)RaceMultiplier(race) * XpPerLevelCubeUnit * (decimal)HellMultiplier(level);
        return (long)decimal.Round(xp, 0, MidpointRounding.AwayFromZero);
    }

    /// <summary>XP needed to move from the start of <paramref name="level"/> to the next level.</summary>
    public static long XpForLevel(RaceId race, ClassId cls, int level)
    {
        if (level < 1 || level >= LastLevel) return 0;
        return TotalXpAtEndOfLevel(race, cls, level) - TotalXpAtEndOfLevel(race, cls, level - 1);
    }

    /// <summary>Cumulative XP at the start of <paramref name="level"/> (level 1 = 0).</summary>
    public static long XpAtStartOfLevel(RaceId race, ClassId cls, int level)
    {
        if (level <= 1) return 0;
        return TotalXpAtEndOfLevel(race, cls, Math.Min(level, LastLevel) - 1);
    }
}
