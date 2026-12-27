using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;

namespace CampCheck.Game.Combat;

public enum AbilityKind
{
    Spell,
    Song,
    Ability,
    Instrument,
}

public enum AbilityTarget
{
    Self,
    SingleEnemy,
    SingleAlly,
    Pet,
    PBAE,
    Group,
}

public enum MagicSchool
{
    None,
    Abjuration,
    Alteration,
    Conjuration,
    Divination,
    Evocation,
}

public enum BardInstrument
{
    None,
    Singing,
    Percussion,
    Stringed,
    Wind,
    Brass,
}

public enum ResistType
{
    None,
    Magic,
    Fire,
    Cold,
    Poison,
    Disease,
}

/// <summary>One classic spell, bard song, or melee/utility ability.</summary>
public sealed class AbilityDef
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    /// <summary>Normalized class name (WARRIOR, SHADOWKNIGHT, ...).</summary>
    public string ClassName { get; init; } = "";
    public int Level { get; init; } = 1;
    public AbilityKind Kind { get; init; }
    public AbilityTarget TargetType { get; init; } = AbilityTarget.Self;
    public float ManaCost { get; init; }
    public float CastTimeSeconds { get; init; }
    public float RecastSeconds { get; init; }
    /// <summary>Buff/debuff duration. Instant effects use 0.</summary>
    public float DurationSeconds { get; init; }
    public MagicSchool School { get; init; } = MagicSchool.None;
    /// <summary>Skill id from SkillDatabase: magic school, instrument, or weapon/ability skill.</summary>
    public string SkillId { get; init; } = "";
    public BardInstrument InstrumentType { get; init; } = BardInstrument.None;
    public float DamageMin { get; init; }
    public float DamageMax { get; init; }
    public float HealMin { get; init; }
    public float HealMax { get; init; }
    /// <summary>Damage over time (negative) or heal over time (positive) per 6-second EQ tick.</summary>
    public int HpPerTick { get; init; }
    public int ManaPerTick { get; init; }
    public float RunSpeedPct { get; init; }
    public float HastePct { get; init; }
    public float SlowPct { get; init; }
    public int AcModifier { get; init; }
    public Dictionary<StatId, int> StatModifiers { get; init; } = new();
    public Dictionary<string, int> ResistModifiers { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public List<string> Flags { get; init; } = new();
    public string PetTemplateId { get; init; } = "";
    public ResistType Resist { get; init; } = ResistType.Magic;
    public string Description { get; init; } = "";
    /// <summary>Where a travel spell leads. Gate has none, since it leads home.</summary>
    public SpellDestination? Destination { get; init; }
    /// <summary>True for hostile effects (debuffs, DoTs, control) placed on enemies.</summary>
    public bool IsDebuff { get; init; }

    /// <summary>Points of standing that a spell such as Alliance lends with the target's faction. A song's grow with the singer's level.</summary>
    public int GoodwillAt(int level) => Flags.Find(f => f.StartsWith("goodwill:", StringComparison.Ordinal)) is { } flag
        ? int.Parse(flag["goodwill:".Length..]) is var points && IsSong ? points + points * level : points : 0;
    public bool LendsGoodwill => GoodwillAt(1) > 0;
    public bool IsSong => Kind == AbilityKind.Song;
    public bool HasVendorScroll => Kind != AbilityKind.Instrument;
    public bool IsSpell => Kind == AbilityKind.Spell;
    public bool IsManaUser => ManaCost > 0f;
    public bool IsPetSummon => !string.IsNullOrWhiteSpace(PetTemplateId);
    public bool IsInstant => CastTimeSeconds <= 0.001f;
    public bool IsAutoGranted => Level <= ClassicLeveling.AutoGrantMaxLevel;
    public bool HasFlag(string flag) => Flags.Any(f => string.Equals(f, flag, StringComparison.OrdinalIgnoreCase));
    public bool TargetsEnemy => TargetType is AbilityTarget.SingleEnemy or AbilityTarget.PBAE;
    public bool TargetsSelfOrGroup => TargetType is AbilityTarget.Self or AbilityTarget.Group or AbilityTarget.SingleAlly or AbilityTarget.Pet;
}

public sealed class PetTemplateDef
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Family { get; init; } = "";
    public int LevelOffset { get; init; }
    public int MaxLevel { get; init; } = 50;
    public float HpMultiplier { get; init; } = 1f;
    public float DamageMultiplier { get; init; } = 1f;
    public float AttackDelaySeconds { get; init; } = 2.4f;
    public string ModelCode { get; init; } = "";
    public string Description { get; init; } = "";
}

/// <summary>
/// Classic-era ability catalogue. Levels and names follow Project 1999 / classic spell tables where known;
/// values marked "approx" in comments are normalized for the Godot port's level 1-50 single-player curve.
/// Every class has an auto-granted level 1-20 kit plus vendor scrolls above level 20.
/// </summary>
public static class AbilityDatabase
{
    private static readonly List<AbilityDef> _all = new();
    private static readonly Dictionary<string, AbilityDef> _byId = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, PetTemplateDef> _pets = new(StringComparer.OrdinalIgnoreCase);

    static AbilityDatabase()
    {
        BuildPets();
        BuildWarrior();
        BuildCleric();
        BuildPaladin();
        BuildRanger();
        BuildShadowKnight();
        BuildDruid();
        BuildMonk();
        BuildBard();
        BuildRogue();
        BuildShaman();
        BuildNecromancer();
        BuildWizard();
        BuildMagician();
        BuildEnchanter();
        BuildTravel();
        foreach (AbilityDef ability in _all) _byId[ability.Id] = ability;
    }

    public static IReadOnlyList<AbilityDef> All => _all;
    public static AbilityDef? Get(string id) => !string.IsNullOrWhiteSpace(id) && _byId.TryGetValue(id.Trim(), out AbilityDef? def) ? def : null;
    /// <summary>The spell or song behind an active effect, if one is.</summary>
    public static AbilityDef? ForEffect(string effectId) => Get(effectId.StartsWith("song:", StringComparison.Ordinal) ? effectId[5..] : effectId);
    public static PetTemplateDef? GetPetTemplate(string id) => !string.IsNullOrWhiteSpace(id) && _pets.TryGetValue(id.Trim(), out PetTemplateDef? def) ? def : null;
    public static IReadOnlyList<PetTemplateDef> PetTemplates => _pets.Values.ToList();

    public static string NormalizeClass(string? className)
    {
        if (string.IsNullOrWhiteSpace(className)) return "";
        var chars = new List<char>();
        foreach (char c in className)
            if (char.IsLetterOrDigit(c)) chars.Add(char.ToUpperInvariant(c));
        string key = new(chars.ToArray());
        return key switch
        {
            "WAR" => "WARRIOR",
            "CLR" => "CLERIC",
            "PAL" => "PALADIN",
            "RNG" => "RANGER",
            "SHD" or "SK" => "SHADOWKNIGHT",
            "DRU" => "DRUID",
            "MNK" => "MONK",
            "BRD" => "BARD",
            "ROG" => "ROGUE",
            "SHM" => "SHAMAN",
            "NEC" => "NECROMANCER",
            "WIZ" => "WIZARD",
            "MAG" => "MAGICIAN",
            "ENC" => "ENCHANTER",
            _ => key,
        };
    }

    public static IReadOnlyList<AbilityDef> ForClass(string className)
    {
        string wanted = NormalizeClass(className);
        return _all.Where(a => a.ClassName == wanted).OrderBy(a => a.Level).ThenBy(a => a.Kind).ThenBy(a => a.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>The character's own class, or every class while debug mode allows all abilities. The own class comes first.</summary>
    internal static IReadOnlyList<AbilityDef> For(CharacterState character)
    {
        var own = ForClass(character.Class);
        return character.AllAbilities ? own.Concat(_all.Except(own)).ToList() : own;
    }

    public static IReadOnlyList<AbilityDef> ForClass(ClassId classId) => ForClass(classId.ToString());

    /// <summary>All class abilities the character should know automatically at this level (capped at level 20).</summary>
    public static IReadOnlyList<AbilityDef> GetAutoLearned(string className, int level)
    {
        int cap = Math.Clamp(level, 1, ClassicLeveling.AutoGrantMaxLevel);
        string wanted = NormalizeClass(className);
        return _all.Where(a => a.ClassName == wanted && a.Level <= cap && a.Kind != AbilityKind.Instrument)
            .OrderBy(a => a.Level).ThenBy(a => a.Id, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Guild-merchant spell/song scrolls above level 20 up to maxLevel (inclusive).</summary>
    public static IReadOnlyList<AbilityDef> GetVendorSpells(string className, int minLevelExclusive, int maxLevel)
    {
        string wanted = NormalizeClass(className);
        int min = Math.Max(minLevelExclusive, ClassicLeveling.AutoGrantMaxLevel);
        return _all.Where(a => a.ClassName == wanted && a.Level > min && a.Level <= maxLevel && a.HasVendorScroll)
            .OrderBy(a => a.Level).ThenBy(a => a.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    internal static void Add(AbilityDef def)
    {
        if (_all.Any(a => string.Equals(a.Id, def.Id, StringComparison.OrdinalIgnoreCase))) return;
        _all.Add(def);
    }

    /// <summary>Gate, and the druids' and wizards' ways to other zones.</summary>
    private static void BuildTravel()
    {
        foreach (var spell in ZoneExits.Spells)
        {
            string id = spell.Class.ToLowerInvariant() + "_" + new string(spell.Name.ToLowerInvariant().Replace(' ', '_').Where(c => c == '_' || char.IsLetterOrDigit(c)).ToArray());
            Add(new AbilityDef
            {
                Id = id, Name = spell.Name, ClassName = spell.Class, Level = spell.Level, Kind = AbilityKind.Spell,
                TargetType = spell.Group ? AbilityTarget.Group : AbilityTarget.Self, ManaCost = spell.Mana, CastTimeSeconds = spell.Cast,
                RecastSeconds = spell.Recast, School = MagicSchool.Alteration, SkillId = nameof(MagicSchool.Alteration), Flags = ["travel"],
                Destination = spell.At?.From(0, 0, 0, 0),
                Description = spell.At == null ? "Takes you to your home." : $"Takes you to {ZoneExits.NameOf(spell.At.To)}.",
            });
        }
    }

    private static void AddPet(PetTemplateDef def) => _pets[def.Id] = def;

    private static void BuildPets()
    {
        // Classic pet families: Magician elementals, Necromancer/SK skeletons, Enchanter animation, Shaman wolf.
        // HP/damage multipliers follow the mod notes (earth 1.45/0.9, water 1.25/1.0, air 1.15/1.3, fire 0.9/1.1, animation 0.9/1.1).
        AddPet(new PetTemplateDef { Id = "magician_fire", Name = "Fire Elemental", Family = "Fire", LevelOffset = -1, MaxLevel = 20, HpMultiplier = 0.9f, DamageMultiplier = 1.1f, AttackDelaySeconds = 2.3f, ModelCode = "elemental_fire", Description = "Low-level fire elemental pet." });
        AddPet(new PetTemplateDef { Id = "magician_earth", Name = "Earth Elemental", Family = "Earth", LevelOffset = -1, MaxLevel = 20, HpMultiplier = 1.45f, DamageMultiplier = 0.9f, AttackDelaySeconds = 2.8f, ModelCode = "elemental_earth", Description = "Low-level earth elemental pet; sturdy and slow." });
        AddPet(new PetTemplateDef { Id = "magician_water", Name = "Water Elemental", Family = "Water", LevelOffset = -1, MaxLevel = 20, HpMultiplier = 1.25f, DamageMultiplier = 1.0f, AttackDelaySeconds = 2.5f, ModelCode = "elemental_water", Description = "Low-level water elemental pet." });
        AddPet(new PetTemplateDef { Id = "magician_air", Name = "Air Elemental", Family = "Air", LevelOffset = -1, MaxLevel = 24, HpMultiplier = 1.15f, DamageMultiplier = 1.3f, AttackDelaySeconds = 2.0f, ModelCode = "elemental_air", Description = "Low-level air elemental pet; fast and hard-hitting." });
        AddPet(new PetTemplateDef { Id = "magician_fire_mid", Name = "Greater Fire Elemental", Family = "Fire", LevelOffset = 0, MaxLevel = 50, HpMultiplier = 0.9f, DamageMultiplier = 1.1f, AttackDelaySeconds = 2.3f, ModelCode = "elemental_fire", Description = "Stronger fire elemental pet." });
        AddPet(new PetTemplateDef { Id = "magician_earth_mid", Name = "Greater Earth Elemental", Family = "Earth", LevelOffset = 0, MaxLevel = 50, HpMultiplier = 1.45f, DamageMultiplier = 0.9f, AttackDelaySeconds = 2.8f, ModelCode = "elemental_earth", Description = "Stronger earth elemental pet." });
        AddPet(new PetTemplateDef { Id = "necromancer_skeleton", Name = "Skeleton", Family = "Skeleton", LevelOffset = -1, MaxLevel = 20, HpMultiplier = 1.0f, DamageMultiplier = 1.0f, AttackDelaySeconds = 2.5f, ModelCode = "skeleton", Description = "Classic necromancer skeleton pet." });
        AddPet(new PetTemplateDef { Id = "necromancer_skeleton_mid", Name = "Greater Skeleton", Family = "Skeleton", LevelOffset = 0, MaxLevel = 50, HpMultiplier = 1.0f, DamageMultiplier = 1.0f, AttackDelaySeconds = 2.5f, ModelCode = "skeleton", Description = "Stronger skeleton pet from Summon Dead." });
        AddPet(new PetTemplateDef { Id = "shadowknight_skeleton", Name = "Skeleton Squire", Family = "Skeleton", LevelOffset = -1, MaxLevel = 50, HpMultiplier = 1.0f, DamageMultiplier = 1.0f, AttackDelaySeconds = 2.5f, ModelCode = "skeleton", Description = "Shadow Knight's summoned skeleton." });
        AddPet(new PetTemplateDef { Id = "enchanter_animation", Name = "Animation", Family = "Animation", LevelOffset = -1, MaxLevel = 50, HpMultiplier = 0.9f, DamageMultiplier = 1.1f, AttackDelaySeconds = 2.2f, ModelCode = "animation", Description = "Enchanter's animated servant." });
        AddPet(new PetTemplateDef { Id = "shaman_wolf", Name = "Spirit Wolf", Family = "Wolf", LevelOffset = -1, MaxLevel = 50, HpMultiplier = 1.0f, DamageMultiplier = 1.0f, AttackDelaySeconds = 2.4f, ModelCode = "wolf", Description = "Shaman spirit wolf companion (mod rules)." });
    }

    // ------------------------------------------------------------------------------------------------ builders

    private static void Z(string cls, string id, string name, int level, AbilityKind kind, AbilityTarget target, string skill,
        string desc, float mana = 0, float cast = 0, float recast = 0, float duration = 0, MagicSchool school = MagicSchool.None,
        BardInstrument instr = BardInstrument.None, float dmgMin = 0, float dmgMax = 0, float healMin = 0, float healMax = 0,
        int hpTick = 0, int manaTick = 0, float run = 0, float haste = 0, float slow = 0, int ac = 0, string? stats = null,
        string? resists = null, string? flags = null, string? pet = null, ResistType resist = ResistType.Magic, bool debuff = false)
    {
        var statMap = new Dictionary<StatId, int>();
        if (!string.IsNullOrWhiteSpace(stats))
        {
            foreach (string part in stats.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] kv = part.Split(':');
                if (kv.Length == 2 && StatIds.TryParseCode(kv[0], out StatId stat) && int.TryParse(kv[1], out int value))
                    statMap[stat] = value;
            }
        }
        var resistMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(resists))
        {
            foreach (string part in resists.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] kv = part.Split(':');
                if (kv.Length == 2 && int.TryParse(kv[1], out int value)) resistMap[kv[0].Trim().ToUpperInvariant()] = value;
            }
        }
        var flagList = new List<string>();
        if (!string.IsNullOrWhiteSpace(flags))
            foreach (string flag in flags.Split(',', StringSplitOptions.RemoveEmptyEntries))
                flagList.Add(flag.Trim().ToLowerInvariant());

        Add(new AbilityDef
        {
            Id = id,
            Name = name,
            ClassName = cls,
            Level = level,
            Kind = kind,
            TargetType = target,
            ManaCost = mana,
            CastTimeSeconds = cast,
            RecastSeconds = recast,
            DurationSeconds = duration,
            School = school,
            SkillId = skill,
            InstrumentType = instr,
            DamageMin = dmgMin,
            DamageMax = dmgMax,
            HealMin = healMin,
            HealMax = healMax,
            HpPerTick = hpTick,
            ManaPerTick = manaTick,
            RunSpeedPct = run,
            HastePct = haste,
            SlowPct = slow,
            AcModifier = ac,
            StatModifiers = statMap,
            ResistModifiers = resistMap,
            Flags = flagList,
            PetTemplateId = pet ?? "",
            Resist = resist,
            Description = desc,
            IsDebuff = debuff,
        });
    }

    private static void Ability(string cls, string id, string name, int level, AbilityTarget target, string skill, string desc,
        float recast = 0, float dmgMin = 0, float dmgMax = 0, float healMin = 0, float healMax = 0, float duration = 0,
        int ac = 0, int hpTick = 0, string? stats = null, string? flags = null)
        => Z(cls, id, name, level, AbilityKind.Ability, target, skill, desc, recast: recast, dmgMin: dmgMin, dmgMax: dmgMax,
            healMin: healMin, healMax: healMax, duration: duration, ac: ac, hpTick: hpTick, stats: stats, flags: flags);

    private static void Spell(string cls, string id, string name, int level, MagicSchool school, AbilityTarget target, string desc,
        float mana, float cast, float dmgMin = 0, float dmgMax = 0, float healMin = 0, float healMax = 0, int hpTick = 0,
        int manaTick = 0, float run = 0, float haste = 0, float slow = 0, int ac = 0, float duration = 0, float recast = 0,
        string? stats = null, string? resists = null, string? flags = null, string? pet = null, ResistType resist = ResistType.Magic,
        bool debuff = false)
        => Z(cls, id, name, level, AbilityKind.Spell, target, school.ToString(), desc, mana: mana, cast: cast, recast: recast,
            duration: duration, school: school, dmgMin: dmgMin, dmgMax: dmgMax, healMin: healMin, healMax: healMax, hpTick: hpTick,
            manaTick: manaTick, run: run, haste: haste, slow: slow, ac: ac, stats: stats, resists: resists, flags: flags, pet: pet,
            resist: resist, debuff: debuff);

    private static void Song(string id, string name, int level, BardInstrument instr, AbilityTarget target, string desc,
        float dmgMin = 0, float dmgMax = 0, float healMin = 0, float healMax = 0, int hpTick = 0, float run = 0, float haste = 0,
        float slow = 0, int ac = 0, string? stats = null, string? resists = null, string? flags = null)
    {
        string skill = instr switch
        {
            BardInstrument.Percussion => "Percussion",
            BardInstrument.Stringed => "Stringed",
            BardInstrument.Wind => "Wind",
            BardInstrument.Brass => "Brass",
            _ => "Singing",
        };
        Z("BARD", id, name, level, AbilityKind.Song, target, skill, desc, cast: 3f, duration: 18f, instr: instr, dmgMin: dmgMin, dmgMax: dmgMax,
            healMin: healMin, healMax: healMax, hpTick: hpTick, run: run, haste: haste, slow: slow, ac: ac, stats: stats,
            resists: resists, flags: flags, debuff: target is AbilityTarget.SingleEnemy or AbilityTarget.PBAE);
    }

    // ------------------------------------------------------------------------------------------------ classes

    private static void BuildWarrior()
    {
        Ability("WARRIOR", "warrior_taunt", "Taunt", 1, AbilityTarget.SingleEnemy, "Taunt", "Try to make the enemy attack you instead of an ally.", recast: 6f, flags: "taunt");
        Ability("WARRIOR", "warrior_kick", "Kick", 1, AbilityTarget.SingleEnemy, "Kick", "A basic kick. Classic warriors learn it at level 1.", recast: 8f, dmgMin: 1f, dmgMax: 4f);
        Ability("WARRIOR", "warrior_bash", "Bash", 6, AbilityTarget.SingleEnemy, "Bash", "Bash with a shield; can briefly stun the target.", recast: 12f, dmgMin: 2f, dmgMax: 8f, duration: 2f, flags: "stun");
        Ability("WARRIOR", "warrior_disarm", "Disarm", 10, AbilityTarget.SingleEnemy, "Disarm", "Attempt to knock a weapon from the target's hand.", recast: 12f);
        Ability("WARRIOR", "warrior_defensive_stance", "Defensive Stance", 15, AbilityTarget.Self, "Defense", "Short defensive discipline: +15 AC for 30 seconds (port approximation).", recast: 60f, duration: 30f, ac: 15);
    }

    private static void BuildCleric()
    {
        Spell("CLERIC", "cleric_minor_healing", "Minor Healing", 1, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a small amount of damage.", 7f, 2f, healMin: 10f, healMax: 20f);
        Spell("CLERIC", "cleric_strike", "Strike", 1, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A basic magical strike.", 5f, 1.5f, dmgMin: 3f, dmgMax: 6f);
        Spell("CLERIC", "cleric_minor_warding", "Minor Warding", 2, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "A small protective ward: +6 AC for 4.5 minutes.", 6f, 2f, ac: 6, duration: 270f);
        Spell("CLERIC", "cleric_smite", "Smite", 3, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A stronger strike of holy magic.", 12f, 2f, dmgMin: 12f, dmgMax: 22f);
        Spell("CLERIC", "cleric_ward_undead", "Ward Undead", 4, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Damaging holy light (undead take more in classic EQ).", 12f, 2f, dmgMin: 6f, dmgMax: 12f);
        Spell("CLERIC", "cleric_healing", "Healing", 5, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a moderate amount of damage.", 15f, 2.5f, healMin: 32f, healMax: 48f);
        Spell("CLERIC", "cleric_bravery", "Bravery", 6, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Blessing of courage: +8 AC and +5 STA for 6 minutes.", 12f, 2.5f, ac: 8, duration: 360f, stats: "STA:5");
        Spell("CLERIC", "cleric_light_healing", "Light Healing", 9, MagicSchool.Alteration, AbilityTarget.SingleAlly, "A stronger healing spell.", 25f, 2.5f, healMin: 55f, healMax: 75f);
        Spell("CLERIC", "cleric_armor_of_faith", "Armor of Faith", 11, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Armor blessing: +12 AC and +5 STA for 7.5 minutes.", 20f, 3f, ac: 12, duration: 450f, stats: "STA:5");
        Spell("CLERIC", "cleric_condemnation", "Condemnation", 12, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Holy damage to an enemy.", 25f, 2.5f, dmgMin: 28f, dmgMax: 42f);
        Spell("CLERIC", "cleric_greater_healing", "Greater Healing", 14, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a large amount of damage.", 40f, 3f, healMin: 100f, healMax: 130f);
        Spell("CLERIC", "cleric_blessing_of_faith", "Blessing of Faith", 16, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Powerful AC and stamina blessing.", 30f, 3f, ac: 15, duration: 450f, stats: "STA:8");
        Spell("CLERIC", "cleric_holy_might", "Holy Might", 18, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Bestows holy strength: +10 STR for 7.5 minutes.", 25f, 3f, duration: 450f, stats: "STR:10");
        Spell("CLERIC", "cleric_word_of_healing", "Word of Healing", 20, MagicSchool.Alteration, AbilityTarget.SingleAlly, "A powerful level 20 healing prayer.", 60f, 3f, healMin: 160f, healMax: 200f);
        Spell("CLERIC", "cleric_complete_healing", "Complete Healing", 24, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals almost all of the target's wounds.", 120f, 4f, healMin: 320f, healMax: 420f);
        Spell("CLERIC", "cleric_divine_wrath", "Divine Wrath", 28, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Holy damage strikes an enemy.", 60f, 3f, dmgMin: 70f, dmgMax: 95f);
        Spell("CLERIC", "cleric_superior_healing", "Superior Healing", 32, MagicSchool.Alteration, AbilityTarget.SingleAlly, "A powerful healing prayer.", 90f, 3.5f, healMin: 240f, healMax: 300f);
        Spell("CLERIC", "cleric_symbol_of_transal", "Symbol of Transal", 30, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "AC and stamina blessing: +18 AC and +10 STA for 9 minutes.", 50f, 3.5f, ac: 18, duration: 540f, stats: "STA:10");
    }

    private static void BuildPaladin()
    {
        Ability("PALADIN", "paladin_lay_on_hands", "Lay on Hands", 1, AbilityTarget.Self, "Alteration", "A holy touch that restores a large amount of health. Long reuse timer.", recast: 300f, healMin: 50f, healMax: 50f);
        Ability("PALADIN", "paladin_taunt", "Taunt", 1, AbilityTarget.SingleEnemy, "Taunt", "Try to make the enemy attack you.", recast: 6f, flags: "taunt");
        Ability("PALADIN", "paladin_bash", "Bash", 6, AbilityTarget.SingleEnemy, "Bash", "Bash with a shield; can briefly stun.", recast: 12f, dmgMin: 2f, dmgMax: 7f, duration: 2f, flags: "stun");
        // Hybrid mana begins at level 9 (matches CharacterState).
        Spell("PALADIN", "paladin_minor_healing", "Minor Healing", 9, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a small amount of damage.", 7f, 2f, healMin: 10f, healMax: 20f);
        Spell("PALADIN", "paladin_flash_of_light", "Flash of Light", 9, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A flash that briefly blinds and damages an enemy.", 8f, 1.5f, dmgMin: 1f, dmgMax: 4f, duration: 6f, flags: "blind");
        Spell("PALADIN", "paladin_courage", "Courage", 10, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Blessing: +8 AC and +5 STA for 6 minutes.", 12f, 2.5f, ac: 8, duration: 360f, stats: "STA:5");
        Spell("PALADIN", "paladin_smite", "Smite", 12, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Holy damage to an enemy.", 18f, 2f, dmgMin: 20f, dmgMax: 32f);
        Spell("PALADIN", "paladin_hammer_of_wrath", "Hammer of Wrath", 15, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A hammer of holy force strikes the enemy.", 25f, 2.5f, dmgMin: 35f, dmgMax: 50f);
        Spell("PALADIN", "paladin_holy_armor", "Holy Armor", 16, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Armor blessing: +12 AC for 7.5 minutes.", 20f, 3f, ac: 12, duration: 450f);
        Spell("PALADIN", "paladin_greater_healing", "Greater Healing", 18, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a large amount of damage.", 40f, 3f, healMin: 70f, healMax: 100f);
        Spell("PALADIN", "paladin_divine_might", "Divine Might", 20, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Grants +10 STR for 7.5 minutes.", 25f, 3f, duration: 450f, stats: "STR:10");
        Spell("PALADIN", "paladin_celestial_cleansing", "Celestial Cleansing", 24, MagicSchool.Abjuration, AbilityTarget.Self, "A powerful self-heal over time.", 60f, 3f, hpTick: 10, duration: 18f);
        Spell("PALADIN", "paladin_holy_cleansing", "Holy Cleansing", 28, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Holy damage burns an enemy.", 35f, 2.5f, dmgMin: 60f, dmgMax: 80f);
        Spell("PALADIN", "paladin_superior_healing", "Superior Healing", 30, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a large amount of damage.", 60f, 3f, healMin: 120f, healMax: 160f);
        Spell("PALADIN", "paladin_blessing_of_holy_might", "Blessing of Holy Might", 34, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Grants +15 STR and +10 STA for 9 minutes.", 40f, 3.2f, duration: 540f, stats: "STR:15,STA:10");
    }

    private static void BuildRanger()
    {
        Ability("RANGER", "ranger_taunt", "Taunt", 1, AbilityTarget.SingleEnemy, "Taunt", "Try to make the enemy attack you.", recast: 6f, flags: "taunt");
        Ability("RANGER", "ranger_kick", "Kick", 1, AbilityTarget.SingleEnemy, "Kick", "A basic kick.", recast: 8f, dmgMin: 1f, dmgMax: 4f);
        Ability("RANGER", "ranger_track", "Track", 1, AbilityTarget.Self, "Sense Heading", "Sense the nearest hostile creature (utility).", recast: 5f);
        Spell("RANGER", "ranger_flame_lick", "Flame Lick", 9, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A fire damage-over-time spell.", 12f, 2f, hpTick: -4, duration: 18f, resist: ResistType.Fire);
        Spell("RANGER", "ranger_skin_like_wood", "Skin like Wood", 9, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Toughens skin: +8 AC for 6 minutes.", 10f, 2.5f, ac: 8, duration: 360f);
        Spell("RANGER", "ranger_minor_healing", "Minor Healing", 10, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a small amount of damage.", 7f, 2f, healMin: 10f, healMax: 20f);
        Spell("RANGER", "ranger_tangling_weeds", "Tangling Weeds", 10, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Roots the enemy in place for up to 18 seconds.", 12f, 2f, duration: 18f, flags: "root");
        Spell("RANGER", "ranger_snare", "Snare", 11, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Slows the enemy's movement.", 12f, 2f, duration: 60f, slow: 35f, debuff: true, flags: "snare");
        Spell("RANGER", "ranger_burst_of_fire", "Burst of Fire", 12, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A burst of fire damage.", 15f, 2f, dmgMin: 18f, dmgMax: 28f, resist: ResistType.Fire);
        Spell("RANGER", "ranger_strength_of_earth", "Strength of Earth", 14, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Grants +8 STR and +5 STA for 7.5 minutes.", 20f, 3f, duration: 450f, stats: "STR:8,STA:5");
        Spell("RANGER", "ranger_healing", "Healing", 16, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a moderate amount of damage.", 25f, 2.5f, healMin: 35f, healMax: 50f);
        Spell("RANGER", "ranger_flame_strike", "Flame Strike", 18, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A stronger fire strike.", 25f, 2.5f, dmgMin: 35f, dmgMax: 50f, resist: ResistType.Fire);
        Spell("RANGER", "ranger_see_invisible", "See Invisible", 20, MagicSchool.Divination, AbilityTarget.Self, "Lets the ranger see invisible creatures (utility).", 15f, 2f, duration: 450f, flags: "see_invisible");
        Spell("RANGER", "ranger_greater_healing", "Greater Healing", 24, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a large amount of damage.", 40f, 3f, healMin: 80f, healMax: 115f);
        Spell("RANGER", "ranger_call_of_sky", "Call of Sky", 28, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A crackling blast of nature's fury.", 35f, 2.5f, dmgMin: 50f, dmgMax: 70f, resist: ResistType.Magic);
        Spell("RANGER", "ranger_skin_like_diamond", "Skin like Diamond", 30, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Toughens skin: +20 AC for 9 minutes.", 35f, 3f, ac: 20, duration: 540f);
        Spell("RANGER", "ranger_ensnaring_roots", "Ensnaring Roots", 32, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Roots and slows the enemy.", 30f, 2.5f, duration: 24f, slow: 30f, flags: "root,snare", debuff: true);
    }

    private static void BuildShadowKnight()
    {
        Ability("SHADOWKNIGHT", "shadowknight_harm_touch", "Harm Touch", 1, AbilityTarget.SingleEnemy, "Alteration", "A dark touch that deals heavy direct damage. Long reuse timer.", recast: 300f, dmgMin: 30f, dmgMax: 30f);
        Ability("SHADOWKNIGHT", "shadowknight_taunt", "Taunt", 1, AbilityTarget.SingleEnemy, "Taunt", "Try to make the enemy attack you.", recast: 6f, flags: "taunt");
        Ability("SHADOWKNIGHT", "shadowknight_bash", "Bash", 6, AbilityTarget.SingleEnemy, "Bash", "Bash with a shield; can briefly stun.", recast: 12f, dmgMin: 2f, dmgMax: 7f, duration: 2f, flags: "stun");
        Spell("SHADOWKNIGHT", "shadowknight_disease_cloud", "Disease Cloud", 9, MagicSchool.Conjuration, AbilityTarget.SingleEnemy, "A cloud of disease that damages over time.", 12f, 2f, hpTick: -3, duration: 18f, resist: ResistType.Disease, debuff: true);
        Spell("SHADOWKNIGHT", "shadowknight_clinging_darkness", "Clinging Darkness", 9, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Slows the enemy's movement.", 10f, 2f, duration: 18f, slow: 25f, debuff: true, flags: "snare");
        Spell("SHADOWKNIGHT", "shadowknight_lifetap", "Lifetap", 10, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Steals health from the enemy.", 10f, 1.5f, dmgMin: 8f, dmgMax: 15f, healMin: 4f, healMax: 8f);
        Spell("SHADOWKNIGHT", "shadowknight_grim_aura", "Grim Aura", 12, MagicSchool.Alteration, AbilityTarget.Self, "Dark power: +5 STR for 6 minutes.", 10f, 2f, duration: 360f, stats: "STR:5");
        Spell("SHADOWKNIGHT", "shadowknight_leech", "Leech", 12, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "A stronger lifetap.", 18f, 2f, dmgMin: 14f, dmgMax: 24f, healMin: 7f, healMax: 12f);
        Spell("SHADOWKNIGHT", "shadowknight_fear", "Fear", 14, MagicSchool.Abjuration, AbilityTarget.SingleEnemy, "Fills the enemy with fear for up to 18 seconds.", 20f, 2.5f, duration: 18f, flags: "fear", debuff: true);
        Spell("SHADOWKNIGHT", "shadowknight_summon_dead", "Summon Dead", 16, MagicSchool.Conjuration, AbilityTarget.Self, "Summons a skeleton to fight for you.", 30f, 6f, pet: "shadowknight_skeleton", duration: 0f);
        Spell("SHADOWKNIGHT", "shadowknight_siphon_life", "Siphon Life", 20, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Draws life from the enemy to heal the shadow knight.", 30f, 2.5f, dmgMin: 30f, dmgMax: 45f, healMin: 15f, healMax: 22f);
        Spell("SHADOWKNIGHT", "shadowknight_feign_death", "Feign Death", 24, MagicSchool.Abjuration, AbilityTarget.Self, "Fall to the ground and appear dead to enemies.", 20f, 1f, flags: "feign");
        Spell("SHADOWKNIGHT", "shadowknight_engulfing_darkness", "Engulfing Darkness", 28, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "A stronger slow and damage-over-time curse.", 30f, 2.5f, hpTick: -6, duration: 24f, slow: 30f, debuff: true, flags: "snare");
        Spell("SHADOWKNIGHT", "shadowknight_greater_lifetap", "Greater Lifetap", 30, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Draws more life from the enemy.", 45f, 2.6f, dmgMin: 60f, dmgMax: 80f, healMin: 30f, healMax: 40f);
        Spell("SHADOWKNIGHT", "shadowknight_shroud_of_hate", "Shroud of Hate", 32, MagicSchool.Abjuration, AbilityTarget.Self, "Grants +15 STR and +15 AC for 9 minutes.", 40f, 3.2f, duration: 540f, ac: 15, stats: "STR:15");
    }

    private static void BuildDruid()
    {
        Spell("DRUID", "druid_minor_healing", "Minor Healing", 1, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a small amount of damage.", 7f, 2f, healMin: 10f, healMax: 20f);
        Spell("DRUID", "druid_burst_of_flame", "Burst of Flame", 1, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A small burst of fire damage.", 5f, 1.5f, dmgMin: 3f, dmgMax: 6f, resist: ResistType.Fire);
        Spell("DRUID", "druid_regeneration", "Regeneration", 2, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Regenerates health over time.", 10f, 3f, hpTick: 2, duration: 30f);
        Spell("DRUID", "druid_skin_like_wood", "Skin like Wood", 3, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Toughens skin: +8 AC for 6 minutes.", 10f, 2.5f, ac: 8, duration: 360f);
        Spell("DRUID", "druid_tangling_weeds", "Tangling Weeds", 4, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Roots the enemy for up to 18 seconds.", 10f, 2f, duration: 18f, flags: "root", debuff: true);
        Spell("DRUID", "druid_snare", "Snare", 5, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Slows the enemy's movement.", 12f, 2f, duration: 60f, slow: 35f, debuff: true, flags: "snare");
        Spell("DRUID", "druid_stinging_swarm", "Stinging Swarm", 6, MagicSchool.Conjuration, AbilityTarget.SingleEnemy, "Summons insects that damage the enemy over time.", 12f, 2f, hpTick: -3, duration: 18f, resist: ResistType.Magic);
        Spell("DRUID", "druid_healing", "Healing", 6, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a moderate amount of damage.", 15f, 2.5f, healMin: 30f, healMax: 45f);
        Spell("DRUID", "druid_skin_like_rock", "Skin like Rock", 8, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Toughens skin: +12 AC for 7.5 minutes.", 15f, 2.8f, ac: 12, duration: 450f);
        Spell("DRUID", "druid_spirit_of_wolf", "Spirit of Wolf", 9, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Classic run-speed buff: +34% movement speed for 6 minutes.", 20f, 2.5f, run: 34f, duration: 360f);
        Spell("DRUID", "druid_strength_of_earth", "Strength of Earth", 10, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Grants +8 STR and +5 STA for 7.5 minutes.", 20f, 3f, duration: 450f, stats: "STR:8,STA:5");
        Spell("DRUID", "druid_fire_strike", "Fire Strike", 12, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Fire damage to an enemy.", 20f, 2.2f, dmgMin: 18f, dmgMax: 28f, resist: ResistType.Fire);
        Spell("DRUID", "druid_greater_healing", "Greater Healing", 14, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a large amount of damage.", 40f, 3f, healMin: 70f, healMax: 100f);
        Spell("DRUID", "druid_skin_like_steel", "Skin like Steel", 16, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Toughens skin: +16 AC for 9 minutes.", 25f, 3f, ac: 16, duration: 540f);
        Spell("DRUID", "druid_regrowth", "Regrowth", 18, MagicSchool.Alteration, AbilityTarget.SingleAlly, "A strong heal over time.", 40f, 3f, hpTick: 6, duration: 36f);
        Spell("DRUID", "druid_blast_of_frost", "Blast of Frost", 20, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Cold damage to an enemy.", 30f, 2.8f, dmgMin: 45f, dmgMax: 65f, resist: ResistType.Cold);
        Spell("DRUID", "druid_light_healing", "Light Healing", 24, MagicSchool.Alteration, AbilityTarget.SingleAlly, "A strong direct heal.", 50f, 3f, healMin: 120f, healMax: 160f);
        Spell("DRUID", "druid_superior_healing", "Superior Healing", 28, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a large amount of damage.", 80f, 3.5f, healMin: 160f, healMax: 210f);
        Spell("DRUID", "druid_skin_like_diamond", "Skin like Diamond", 30, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Toughens skin: +20 AC for 9 minutes.", 35f, 3f, ac: 20, duration: 540f);
        Spell("DRUID", "druid_frost_strike", "Frost Strike", 32, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Cold damage strikes an enemy.", 55f, 3f, dmgMin: 75f, dmgMax: 100f, resist: ResistType.Cold);
    }

    private static void BuildMonk()
    {
        Ability("MONK", "monk_kick", "Kick", 1, AbilityTarget.SingleEnemy, "Kick", "A basic kick.", recast: 8f, dmgMin: 1f, dmgMax: 4f);
        Ability("MONK", "monk_mend", "Mend", 1, AbilityTarget.Self, "Bind Wound", "Focus the body and heal wounds. Long reuse timer.", recast: 60f, healMin: 25f, healMax: 25f);
        Ability("MONK", "monk_round_kick", "Round Kick", 5, AbilityTarget.SingleEnemy, "Kick", "A spinning kick that hits harder than Kick.", recast: 10f, dmgMin: 6f, dmgMax: 12f);
        Ability("MONK", "monk_tiger_claw", "Tiger Claw", 10, AbilityTarget.SingleEnemy, "Hand to Hand", "A claw strike that can briefly stun.", recast: 12f, dmgMin: 12f, dmgMax: 20f, duration: 2f, flags: "stun");
        Ability("MONK", "monk_flying_kick", "Flying Kick", 15, AbilityTarget.SingleEnemy, "Kick", "A powerful leaping kick.", recast: 12f, dmgMin: 20f, dmgMax: 32f);
        Ability("MONK", "monk_feign_death", "Feign Death", 17, AbilityTarget.Self, "Feign Death", "Fall to the ground and appear dead to enemies.", recast: 5f, flags: "feign");
        Ability("MONK", "monk_eagle_strike", "Eagle Strike", 20, AbilityTarget.SingleEnemy, "Hand to Hand", "A strong hand-to-hand strike.", recast: 12f, dmgMin: 28f, dmgMax: 40f);
    }

    private static void BuildBard()
    {
        Ability("BARD", "bard_melody", "Melody", 1, AbilityTarget.Self, "Singing", "Start or stop the melody loop (utility, no mana).", recast: 1f);
        // Classic bard song list and levels from docs/reference/classes-leveling.md / Project 1999 Wiki. Instruments corrected from P99: Chant = percussion, Chords/Hymn = stringed, Selo's = percussion, Jonthan's = singing.
        Song("bard_chant_of_battle", "Chant of Battle", 1, BardInstrument.Percussion, AbilityTarget.Group, "Party: +5 STR, +5 DEX and +1 AC (grows with level).", ac: 2, stats: "STR:5,DEX:5");
        Song("bard_chords_of_dissonance", "Chords of Dissonance", 2, BardInstrument.Stringed, AbilityTarget.PBAE, "PB AE damage over time to nearby enemies.", hpTick: -3);
        Song("bard_jaxans_jig", "Jaxan's Jig o' Vigor", 3, BardInstrument.Percussion, AbilityTarget.Group, "Party: endurance regeneration.", stats: "STA:3");
        Song("bard_lyssas_lyric", "Lyssa's Locating Lyric", 4, BardInstrument.Singing, AbilityTarget.Self, "Locate a corpse (utility).", flags: "utility");
        Song("bard_selos_accelerando", "Selo's Accelerando", 5, BardInstrument.Percussion, AbilityTarget.Group, "Party: increases movement speed.", run: 20f);
        Song("bard_hymn_of_restoration", "Hymn of Restoration", 6, BardInstrument.Stringed, AbilityTarget.Group, "Party: health regeneration each tick.", hpTick: 2);
        Song("bard_jonthans_warsong", "Jonthan's Whistling Warsong", 7, BardInstrument.Singing, AbilityTarget.Self, "Self: +5 STR and 15% attack haste.", haste: 15f, stats: "STR:5");
        Song("bard_kelins_lament", "Kelin's Lugubrious Lament", 8, BardInstrument.Stringed, AbilityTarget.SingleEnemy, "Lull an enemy so it is less likely to attack.", flags: "lull");
        Song("bard_elemental_rhythms", "Elemental Rhythms", 9, BardInstrument.Percussion, AbilityTarget.Group, "Party: +5 resist fire and cold.", resists: "SV_FIRE:5,SV_COLD:5");
        Song("bard_anthem_de_arms", "Anthem de Arms", 10, BardInstrument.Stringed, AbilityTarget.Group, "Party: 10% attack haste and +5 STR.", haste: 10f, stats: "STR:5");
        Song("bard_cindas_carillon", "Cinda's Charismatic Carillon", 11, BardInstrument.Wind, AbilityTarget.SingleAlly, "Raises your standing with the faction of a friend or enemy you target, more at higher levels.", flags: "goodwill:10");
        Song("bard_bruscos_bellow", "Brusco's Boastful Bellow", 12, BardInstrument.Brass, AbilityTarget.SingleEnemy, "A sonic shout that damages one enemy.", dmgMin: 15f, dmgMax: 25f);
        Song("bard_kelins_lullaby", "Kelin's Lucid Lullaby", 15, BardInstrument.Wind, AbilityTarget.PBAE, "PB AE mezmerize (up to level 25).", flags: "mez");
        Song("bard_denons_discord", "Denon's Disruptive Discord", 18, BardInstrument.Brass, AbilityTarget.PBAE, "PB AE damage over time and -AC.", hpTick: -4, ac: -8);
        Song("bard_largos_binding", "Largo's Melodic Binding", 20, BardInstrument.Wind, AbilityTarget.SingleEnemy, "Slows one enemy.", slow: 25f, flags: "snare");
        Song("bard_selos_consonant_chain", "Selo's Consonant Chain", 23, BardInstrument.Brass, AbilityTarget.SingleEnemy, "A stronger slow against one enemy.", slow: 35f, flags: "snare");
        Song("bard_crissions_pixie_strike", "Crission's Pixie Strike", 28, BardInstrument.Wind, AbilityTarget.SingleEnemy, "Mezmerizes one enemy (up to level 45).", flags: "mez");
        Song("bard_fufils_dirge", "Fufil's Diminishing Dirge", 30, BardInstrument.Wind, AbilityTarget.SingleEnemy, "Debuffs enemy AC and movement.", ac: -15, slow: 30f, flags: "snare");
        Song("bard_cantana_of_soothing", "Cantana of Soothing", 34, BardInstrument.Stringed, AbilityTarget.Group, "Party: strong health regeneration each tick.", hpTick: 6);
        Song("bard_tuyens_flame", "Tuyen's Chant of Flame", 38, BardInstrument.Wind, AbilityTarget.PBAE, "PB AE fire damage over time.", hpTick: -12);
        Song("bard_mcvaxius_crescendo", "McVaxius' Berserker Crescendo", 42, BardInstrument.Brass, AbilityTarget.Group, "Party: 25% attack haste and +10 STR.", haste: 25f, stats: "STR:10,STA:5");
        Song("bard_tuyens_frost", "Tuyen's Chant of Frost", 46, BardInstrument.Wind, AbilityTarget.PBAE, "PB AE cold damage over time.", hpTick: -12);
        Song("bard_selos_cessation", "Selo's Chords of Cessation", 48, BardInstrument.Percussion, AbilityTarget.PBAE, "PB AE slow and damage over time.", hpTick: -10, slow: 25f, flags: "snare");
        Song("bard_verses_of_victory", "Verses of Victory", 50, BardInstrument.Singing, AbilityTarget.Group, "Party: +10 STR, +10 DEX, 15% haste and +8 AC.", haste: 15f, ac: 8, stats: "STR:10,DEX:10");
    }

    private static void BuildRogue()
    {
        Ability("ROGUE", "rogue_backstab", "Backstab", 1, AbilityTarget.SingleEnemy, "Backstab", "A precise strike with a piercing weapon. Best from behind.", recast: 10f, dmgMin: 3f, dmgMax: 6f);
        Ability("ROGUE", "rogue_sneak", "Sneak", 1, AbilityTarget.Self, "Sneak", "Move quietly (utility).", recast: 2f, duration: 60f, flags: "utility");
        Ability("ROGUE", "rogue_hide", "Hide", 1, AbilityTarget.Self, "Hide", "Hide in the shadows (utility).", recast: 4f, duration: 60f, flags: "utility");
        Ability("ROGUE", "rogue_pick_pocket", "Pick Pocket", 5, AbilityTarget.SingleEnemy, "Pick Pocket", "Attempt to steal coins from a target (utility).", recast: 8f, flags: "utility");
        Ability("ROGUE", "rogue_evade", "Evade", 15, AbilityTarget.Self, "Dodge", "Drop aggro and reset the fight (utility).", recast: 30f, flags: "utility");
        Ability("ROGUE", "rogue_poison_blade", "Poison Blade", 20, AbilityTarget.SingleEnemy, "Piercing", "Coat the blade and deal poison damage over time.", recast: 20f, hpTick: -5, duration: 18f, flags: "poison");
    }

    private static void BuildShaman()
    {
        Spell("SHAMAN", "shaman_minor_healing", "Minor Healing", 1, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a small amount of damage.", 7f, 2f, healMin: 10f, healMax: 20f);
        Spell("SHAMAN", "shaman_spirit_dart", "Spirit Dart", 1, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A small magical dart.", 5f, 1.5f, dmgMin: 3f, dmgMax: 6f);
        Spell("SHAMAN", "shaman_drowsy", "Drowsy", 3, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Slows the enemy's attacks and movement.", 10f, 2f, duration: 30f, slow: 20f, debuff: true, flags: "snare");
        Spell("SHAMAN", "shaman_cure_disease", "Cure Disease", 5, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Cures disease (utility).", 10f, 2f, flags: "cure_disease");
        Spell("SHAMAN", "shaman_spirit_strength", "Spirit Strength", 6, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Grants +6 STR for 6 minutes.", 15f, 2.5f, duration: 360f, stats: "STR:6");
        Spell("SHAMAN", "shaman_turtle_skin", "Turtle Skin", 8, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Toughens skin: +10 AC for 6 minutes.", 12f, 2.5f, ac: 10, duration: 360f);
        Spell("SHAMAN", "shaman_walking_sleep", "Walking Sleep", 9, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Slows the enemy.", 18f, 2.2f, duration: 36f, slow: 30f, debuff: true);
        Spell("SHAMAN", "shaman_healing", "Healing", 10, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a moderate amount of damage.", 15f, 2.5f, healMin: 30f, healMax: 45f);
        Spell("SHAMAN", "shaman_agility", "Agility of the Wolf", 12, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Grants +8 AGI for 7.5 minutes.", 15f, 2.5f, duration: 450f, stats: "AGI:8");
        Spell("SHAMAN", "shaman_regeneration", "Regeneration", 14, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Regenerates health over time.", 25f, 3f, hpTick: 3, duration: 36f);
        Spell("SHAMAN", "shaman_malise", "Malise", 16, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Weakens an enemy's defenses and slows it.", 25f, 2.5f, duration: 36f, slow: 25f, ac: -8, debuff: true);
        Spell("SHAMAN", "shaman_spirit_armor", "Spirit Armor", 18, MagicSchool.Abjuration, AbilityTarget.SingleAlly, "Grants +10 STA and +12 AC for 9 minutes.", 25f, 3f, duration: 540f, ac: 12, stats: "STA:10");
        Spell("SHAMAN", "shaman_greater_healing", "Greater Healing", 20, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a large amount of damage.", 40f, 3f, healMin: 70f, healMax: 100f);
        Spell("SHAMAN", "shaman_summon_wolf", "Spirit Wolf", 20, MagicSchool.Conjuration, AbilityTarget.Self, "Summons a spirit wolf companion (mod rules).", 30f, 6f, pet: "shaman_wolf");
        Spell("SHAMAN", "shaman_slow", "Togor's Insects", 24, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "A strong slow against one enemy.", 35f, 2.8f, duration: 42f, slow: 45f, debuff: true);
        Spell("SHAMAN", "shaman_superior_healing", "Superior Healing", 28, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Heals a large amount of damage.", 80f, 3.5f, healMin: 160f, healMax: 210f);
        Spell("SHAMAN", "shaman_turgurs_insects", "Turgur's Insects", 30, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "A stronger slow against one enemy.", 50f, 3f, duration: 48f, slow: 50f, debuff: true);
        Spell("SHAMAN", "shaman_regrowth", "Regrowth", 32, MagicSchool.Alteration, AbilityTarget.SingleAlly, "A strong heal over time.", 55f, 3f, hpTick: 8, duration: 36f);
    }

    private static void BuildNecromancer()
    {
        Spell("NECROMANCER", "necromancer_cavorting_bones", "Cavorting Bones", 1, MagicSchool.Conjuration, AbilityTarget.Self, "Animates a skeleton to fight for you.", 20f, 6f, pet: "necromancer_skeleton");
        Spell("NECROMANCER", "necromancer_lifetap", "Lifetap", 1, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Steals a small amount of health.", 8f, 1.5f, dmgMin: 4f, dmgMax: 8f, healMin: 2f, healMax: 4f);
        Spell("NECROMANCER", "necromancer_clinging_darkness", "Clinging Darkness", 2, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Slows the enemy's movement.", 10f, 2f, duration: 18f, slow: 25f, debuff: true, flags: "snare");
        Spell("NECROMANCER", "necromancer_disease_cloud", "Disease Cloud", 4, MagicSchool.Conjuration, AbilityTarget.SingleEnemy, "A disease that damages over time.", 12f, 2f, hpTick: -3, duration: 18f, resist: ResistType.Disease, debuff: true);
        Spell("NECROMANCER", "necromancer_ward_undead", "Ward Undead", 5, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Damaging magic against undead.", 12f, 2f, dmgMin: 8f, dmgMax: 14f);
        Spell("NECROMANCER", "necromancer_heat_blood", "Heat Blood", 8, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Boils the enemy's blood for fire damage over time.", 20f, 2.2f, hpTick: -6, duration: 18f, resist: ResistType.Fire, debuff: true);
        Spell("NECROMANCER", "necromancer_fear", "Fear", 8, MagicSchool.Abjuration, AbilityTarget.SingleEnemy, "Fills the enemy with fear for up to 18 seconds.", 20f, 2.5f, duration: 18f, flags: "fear", debuff: true);
        Spell("NECROMANCER", "necromancer_siphon_life", "Siphon Life", 12, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Draws life from the enemy.", 25f, 2.2f, dmgMin: 18f, dmgMax: 28f, healMin: 9f, healMax: 14f);
        Spell("NECROMANCER", "necromancer_leech", "Leech", 14, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "A stronger lifetap.", 30f, 2.5f, dmgMin: 22f, dmgMax: 32f, healMin: 11f, healMax: 16f);
        Spell("NECROMANCER", "necromancer_summon_dead", "Summon Dead", 16, MagicSchool.Conjuration, AbilityTarget.Self, "Summons a greater skeleton to fight for you.", 40f, 6f, pet: "necromancer_skeleton_mid");
        Spell("NECROMANCER", "necromancer_hungry_earth", "Hungry Earth", 18, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Roots the enemy while draining its health.", 25f, 2.5f, hpTick: -4, duration: 18f, flags: "root", debuff: true);
        Spell("NECROMANCER", "necromancer_screaming_terror", "Screaming Terror", 20, MagicSchool.Conjuration, AbilityTarget.SingleEnemy, "Mezmerizes one enemy for up to 18 seconds.", 25f, 2.2f, duration: 18f, flags: "mez", debuff: true);
        Spell("NECROMANCER", "necromancer_ignite_blood", "Ignite Blood", 24, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A stronger fire damage-over-time spell.", 45f, 3f, hpTick: -12, duration: 18f, resist: ResistType.Fire, debuff: true);
        Spell("NECROMANCER", "necromancer_boil_blood", "Boil Blood", 28, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A heavy fire damage-over-time spell.", 60f, 3f, hpTick: -16, duration: 18f, resist: ResistType.Fire, debuff: true);
        Spell("NECROMANCER", "necromancer_eradicate_undead", "Eradicate Undead", 30, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Powerful magic against undead.", 70f, 3f, dmgMin: 80f, dmgMax: 110f);
        Spell("NECROMANCER", "necromancer_greater_lifetap", "Greater Lifetap", 32, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Draws more life from the enemy.", 55f, 2.8f, dmgMin: 65f, dmgMax: 85f, healMin: 32f, healMax: 42f);
    }

    private static void BuildWizard()
    {
        Spell("WIZARD", "wizard_minor_shielding", "Minor Shielding", 1, MagicSchool.Abjuration, AbilityTarget.Self, "A small magical shield: +5 AC for 6 minutes.", 5f, 2f, ac: 5, duration: 360f);
        Spell("WIZARD", "wizard_shock_of_frost", "Shock of Frost", 1, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A small cold strike.", 6f, 1.5f, dmgMin: 4f, dmgMax: 8f, resist: ResistType.Cold);
        Spell("WIZARD", "wizard_shock_of_fire", "Shock of Fire", 4, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A small fire strike.", 12f, 2f, dmgMin: 10f, dmgMax: 16f, resist: ResistType.Fire);
        Spell("WIZARD", "wizard_root", "Root", 8, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Roots the enemy for up to 18 seconds.", 12f, 2f, duration: 18f, flags: "root", debuff: true);
        Spell("WIZARD", "wizard_fire_bolt", "Fire Bolt", 8, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A bolt of fire damage.", 20f, 2.5f, dmgMin: 20f, dmgMax: 30f, resist: ResistType.Fire);
        Spell("WIZARD", "wizard_ice_bolt", "Ice Bolt", 12, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A bolt of cold damage.", 30f, 2.8f, dmgMin: 30f, dmgMax: 45f, resist: ResistType.Cold);
        Spell("WIZARD", "wizard_lesser_shielding", "Lesser Shielding", 14, MagicSchool.Abjuration, AbilityTarget.Self, "A magical shield: +10 AC for 7.5 minutes.", 15f, 2.5f, ac: 10, duration: 450f);
        Spell("WIZARD", "wizard_lightning_bolt", "Lightning Bolt", 16, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A bolt of lightning damage.", 40f, 3f, dmgMin: 45f, dmgMax: 62f, resist: ResistType.Magic);
        Spell("WIZARD", "wizard_fetter", "Fetter", 18, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "A stronger root lasting up to 30 seconds.", 20f, 2.2f, duration: 30f, flags: "root", debuff: true);
        Spell("WIZARD", "wizard_shock_of_flame", "Shock of Flame", 20, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A strong fire strike.", 45f, 2.8f, dmgMin: 55f, dmgMax: 75f, resist: ResistType.Fire);
        Spell("WIZARD", "wizard_concussion", "Concussion", 24, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Blasts the enemy and lowers its aggression (port approximation).", 25f, 2f, dmgMin: 10f, dmgMax: 15f, flags: "deaggro");
        Spell("WIZARD", "wizard_lightning_strike", "Lightning Strike", 28, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A heavy lightning strike.", 60f, 3f, dmgMin: 80f, dmgMax: 105f, resist: ResistType.Magic);
        Spell("WIZARD", "wizard_ice_shock", "Ice Shock", 30, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A heavy cold strike.", 65f, 3f, dmgMin: 90f, dmgMax: 120f, resist: ResistType.Cold);
        Spell("WIZARD", "wizard_greater_shielding", "Greater Shielding", 32, MagicSchool.Abjuration, AbilityTarget.Self, "A strong magical shield: +15 AC for 9 minutes.", 30f, 3f, ac: 15, duration: 540f);
    }

    private static void BuildMagician()
    {
        Spell("MAGICIAN", "magician_elementaling_fire", "Elementaling Fire", 1, MagicSchool.Conjuration, AbilityTarget.Self, "Summons a fire elemental pet.", 20f, 6f, pet: "magician_fire");
        Spell("MAGICIAN", "magician_burst_of_flame", "Burst of Flame", 1, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A small burst of fire damage.", 5f, 1.5f, dmgMin: 4f, dmgMax: 8f, resist: ResistType.Fire);
        Spell("MAGICIAN", "magician_fire_bolt", "Fire Bolt", 4, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A bolt of fire damage.", 10f, 2f, dmgMin: 10f, dmgMax: 16f, resist: ResistType.Fire);
        Spell("MAGICIAN", "magician_elementaling_earth", "Elementaling Earth", 4, MagicSchool.Conjuration, AbilityTarget.Self, "Summons an earth elemental pet.", 25f, 6f, pet: "magician_earth");
        Spell("MAGICIAN", "magician_minor_shielding", "Minor Shielding", 5, MagicSchool.Abjuration, AbilityTarget.Self, "A small magical shield: +5 AC for 6 minutes.", 5f, 2f, ac: 5, duration: 360f);
        Spell("MAGICIAN", "magician_burn", "Burn", 8, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "Fire damage to an enemy.", 18f, 2.2f, dmgMin: 20f, dmgMax: 30f, resist: ResistType.Fire);
        Spell("MAGICIAN", "magician_elementaling_water", "Elementaling Water", 8, MagicSchool.Conjuration, AbilityTarget.Self, "Summons a water elemental pet.", 30f, 6f, pet: "magician_water");
        Spell("MAGICIAN", "magician_rain_of_blades", "Rain of Blades", 12, MagicSchool.Evocation, AbilityTarget.PBAE, "Blades strike nearby enemies.", 25f, 2.5f, dmgMin: 12f, dmgMax: 20f, resist: ResistType.Magic);
        Spell("MAGICIAN", "magician_elementaling_air", "Elementaling Air", 12, MagicSchool.Conjuration, AbilityTarget.Self, "Summons an air elemental pet.", 35f, 6f, pet: "magician_air");
        Spell("MAGICIAN", "magician_shock_of_flame", "Shock of Flame", 14, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A fire strike.", 25f, 2.5f, dmgMin: 30f, dmgMax: 45f, resist: ResistType.Fire);
        Spell("MAGICIAN", "magician_greater_fire", "Greater Summoning: Fire", 16, MagicSchool.Conjuration, AbilityTarget.Self, "Summons a greater fire elemental pet.", 40f, 6f, pet: "magician_fire_mid");
        Spell("MAGICIAN", "magician_blaze", "Blaze", 18, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A strong fire blast.", 35f, 2.8f, dmgMin: 40f, dmgMax: 58f, resist: ResistType.Fire);
        Spell("MAGICIAN", "magician_greater_earth", "Greater Summoning: Earth", 20, MagicSchool.Conjuration, AbilityTarget.Self, "Summons a greater earth elemental pet.", 45f, 6f, pet: "magician_earth_mid");
        Spell("MAGICIAN", "magician_greater_water", "Greater Summoning: Water", 24, MagicSchool.Conjuration, AbilityTarget.Self, "Summons a greater water elemental pet.", 45f, 6f, pet: "magician_water");
        Spell("MAGICIAN", "magician_blast_of_flame", "Blast of Flame", 26, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A heavy fire blast.", 50f, 3f, dmgMin: 70f, dmgMax: 95f, resist: ResistType.Fire);
        Spell("MAGICIAN", "magician_greater_air", "Greater Summoning: Air", 28, MagicSchool.Conjuration, AbilityTarget.Self, "Summons a greater air elemental pet.", 55f, 6f, pet: "magician_air");
        Spell("MAGICIAN", "magician_flame_bolt", "Flame Bolt", 30, MagicSchool.Evocation, AbilityTarget.SingleEnemy, "A heavy bolt of fire.", 60f, 3f, dmgMin: 85f, dmgMax: 110f, resist: ResistType.Fire);
        Spell("MAGICIAN", "magician_burning_sand", "Burning Sand", 32, MagicSchool.Evocation, AbilityTarget.PBAE, "Burning sand strikes nearby enemies.", 65f, 3f, dmgMin: 40f, dmgMax: 60f, resist: ResistType.Fire);
    }

    private static void BuildEnchanter()
    {
        Spell("ENCHANTER", "enchanter_strengthen", "Strengthen", 1, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Grants +5 STR for 6 minutes.", 8f, 2f, duration: 360f, stats: "STR:5");
        Spell("ENCHANTER", "enchanter_tashina", "Tashina's Clash", 1, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Lowers the enemy's magic resistance (approximated as AC in this port).", 8f, 2f, duration: 30f, ac: -8, debuff: true);
        Spell("ENCHANTER", "enchanter_minor_mesmerize", "Minor Mesmerize", 4, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Mezmerizes one enemy for up to 18 seconds.", 12f, 2f, duration: 18f, flags: "mez", debuff: true);
        Spell("ENCHANTER", "enchanter_haze", "Haze", 6, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Lowers the enemy's armor class.", 12f, 2f, duration: 30f, ac: -10, debuff: true);
        Spell("ENCHANTER", "enchanter_enfeeblement", "Enfeeblement", 8, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Weakens and slows an enemy.", 15f, 2.2f, duration: 30f, slow: 15f, ac: -8, debuff: true);
        Spell("ENCHANTER", "enchanter_alliance", "Alliance", 8, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Your standing with the target's faction is 100 better until you cast this on another faction or leave the zone.", 35f, 3.5f, recast: 2.5f, flags: "goodwill:100");
        Spell("ENCHANTER", "enchanter_charm", "Charm", 10, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Charms an enemy so it stops attacking you.", 25f, 2.5f, duration: 60f, flags: "charm", debuff: true);
        Spell("ENCHANTER", "enchanter_breeze", "Breeze", 12, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Restores mana every 6 seconds for 6 minutes.", 20f, 2.5f, manaTick: 6, duration: 360f);
        Spell("ENCHANTER", "enchanter_whirl", "Whirl Till You Hurl", 14, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "Stuns one enemy for 6 seconds.", 20f, 2f, duration: 6f, flags: "stun", debuff: true);
        Spell("ENCHANTER", "enchanter_quickness", "Quickness", 16, MagicSchool.Alteration, AbilityTarget.SingleAlly, "20% attack haste for 3 minutes.", 25f, 2.8f, duration: 180f, haste: 20f);
        Spell("ENCHANTER", "enchanter_celerity", "Celerity", 18, MagicSchool.Alteration, AbilityTarget.SingleAlly, "30% attack haste for 3 minutes.", 35f, 3f, duration: 180f, haste: 30f);
        Spell("ENCHANTER", "enchanter_clarity", "Clarity", 20, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Restores more mana every 6 seconds for 6 minutes.", 40f, 3f, manaTick: 10, duration: 360f);
        Spell("ENCHANTER", "enchanter_benevolence", "Benevolence", 20, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Your standing with the target's faction is 200 better until you cast this on another faction or leave the zone.", 50f, 4f, recast: 3.5f, flags: "goodwill:200");
        Spell("ENCHANTER", "enchanter_animation", "Enchant Animation", 20, MagicSchool.Conjuration, AbilityTarget.Self, "Animates a servant to fight for you.", 40f, 6f, pet: "enchanter_animation");
        Spell("ENCHANTER", "enchanter_dazzle", "Dazzle", 24, MagicSchool.Alteration, AbilityTarget.SingleEnemy, "A stronger mezmerize for one enemy.", 30f, 2.5f, duration: 24f, flags: "mez", debuff: true);
        Spell("ENCHANTER", "enchanter_boon_of_clear_mind", "Boon of the Clear Mind", 28, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Restores more mana every 6 seconds for 9 minutes.", 60f, 3.5f, manaTick: 12, duration: 540f);
        Spell("ENCHANTER", "enchanter_mesmerization", "Mesmerization", 30, MagicSchool.Alteration, AbilityTarget.PBAE, "Mezmerizes nearby enemies for up to 18 seconds.", 45f, 3f, duration: 18f, flags: "mez", debuff: true);
        Spell("ENCHANTER", "enchanter_gift_of_insight", "Gift of Insight", 32, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Grants +10 INT for 9 minutes.", 35f, 3f, duration: 540f, stats: "INT:10");
        Spell("ENCHANTER", "enchanter_swiftness", "Swiftness", 34, MagicSchool.Alteration, AbilityTarget.SingleAlly, "35% attack haste for 3 minutes.", 45f, 3.2f, duration: 180f, haste: 35f);
        // Beyond the level limit, for the day it rises.
        Spell("ENCHANTER", "enchanter_collaboration", "Collaboration", 51, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Your standing with the target's faction is 300 better until you cast this on another faction or leave the zone.", 75f, 3.5f, recast: 2.5f, flags: "goodwill:300");
    }
}

/// <summary>Auto-grant helper: characters learn all class abilities up to level 20 automatically.</summary>
public static class ProgressionHelper
{
    /// <summary>Grants missing class abilities up to the character's level (capped at 20). Returns newly learned ids.</summary>
    public static IReadOnlyList<string> LearnAutoAbilities(CharacterState character)
    {
        var learned = new List<string>();
        if (character == null) return learned;
        int level = Math.Min(character.Level, ClassicLeveling.AutoGrantMaxLevel);
        foreach (AbilityDef ability in AbilityDatabase.GetAutoLearned(character.Class.ToString(), level))
        {
            if (character.HasLearned(ability.Id)) continue;
            if (character.LearnAbility(ability.Id, "auto")) learned.Add(ability.Id);
        }
        return learned;
    }
}

/// <summary>Guild-merchant spell/song scrolls for levels 21-50.</summary>
public static class MerchantSpellCatalog
{
    public const int VendorMinLevelExclusive = ClassicLeveling.AutoGrantMaxLevel;

    public static IReadOnlyList<AbilityDef> GetScrollsForSale(string className, int playerLevel)
        => AbilityDatabase.GetVendorSpells(className, VendorMinLevelExclusive, Math.Clamp(playerLevel, 1, ClassicLeveling.MaxLevel));

    public static int GetScrollPriceCopper(AbilityDef ability)
        => ability == null ? 0 : Items.MerchantStock.ScrollPrice(ability) ?? (ability.Level <= 0 ? 100 : ability.Level * ability.Level * 12);

    public static IReadOnlyDictionary<string, int> GetScrollPrices(string className, int playerLevel)
    {
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (AbilityDef ability in GetScrollsForSale(className, playerLevel))
            result[ability.Id] = GetScrollPriceCopper(ability);
        return result;
    }

    /// <summary>
    /// Purchases a level 21+ scroll from the class guild merchant. The coin check is delegated so the lead can
    /// connect inventory/coin; when no wallet callback is supplied the purchase succeeds for UI testing.
    /// </summary>
    public static bool TryBuyScroll(CharacterState character, string abilityId, out int priceCopper, Func<int, bool>? payCoins = null, double markup = 1)
    {
        priceCopper = 0;
        AbilityDef? ability = AbilityDatabase.Get(abilityId);
        if (character == null || ability == null) return false;
        if (ability.ClassName != AbilityDatabase.NormalizeClass(character.Class.ToString())) return false;
        if (ability.Level <= VendorMinLevelExclusive || ability.Level > character.Level) return false;
        if (character.HasLearned(ability.Id)) return false;
        priceCopper = Items.MerchantStock.Asking(GetScrollPriceCopper(ability), markup);
        if (payCoins != null && !payCoins(priceCopper)) return false;
        return character.LearnAbility(ability.Id, "merchant");
    }
}
