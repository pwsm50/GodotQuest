using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

public enum SkillCategory
{
    Weapon,
    Defense,
    Magic,
    Instrument,
    Utility,
    Tradeskill,
}

public sealed class SkillDef
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public SkillCategory Category { get; init; }
    public bool IsMagicSchool => Category == SkillCategory.Magic;
    public bool IsInstrument => Category == SkillCategory.Instrument;
    public bool IsWeapon => Category == SkillCategory.Weapon;
    public string PrimaryStat { get; init; } = "DEX";
    public string Description { get; init; } = "";
}

/// <summary>
/// Classic EverQuest skill definitions, class/level caps, skill-up rolls and casting math.
/// Caps follow the TAKP / classic class tables and the mod notes in docs/reference/classes-leveling.md.
/// </summary>
public static class SkillDatabase
{
    // Canonical skill ids. Weapon ids match ItemDef.WeaponSkill strings from Scripts/Game/Items.
    public const string OneHandSlash = "1H Slash";
    public const string OneHandBlunt = "1H Blunt";
    public const string OneHandPiercing = "1H Piercing";
    public const string TwoHandSlash = "2H Slash";
    public const string TwoHandBlunt = "2H Blunt";
    public const string Piercing = "Piercing";
    public const string HandToHand = "Hand to Hand";
    public const string Archery = "Archery";
    public const string Throwing = "Throwing";
    public const string Defense = "Defense";
    public const string Dodge = "Dodge";
    public const string Parry = "Parry";
    public const string Riposte = "Riposte";
    public const string Block = "Block";
    public const string DualWield = "Dual Wield";
    public const string DoubleAttack = "Double Attack";
    public const string Bash = "Bash";
    public const string Kick = "Kick";
    public const string RoundKick = "Round Kick";
    public const string TigerClaw = "Tiger Claw";
    public const string EagleStrike = "Eagle Strike";
    public const string DragonPunch = "Dragon Punch";
    public const string FlyingKick = "Flying Kick";
    public const string Mend = "Mend";
    public const string Intimidation = "Intimidation";
    public const string Disarm = "Disarm";
    public const string SafeFall = "Safe Fall";
    public const string Swimming = "Swimming";
    public const string AlcoholTolerance = "Alcohol Tolerance";
    public const string SenseHeading = "Sense Heading";
    public const string BindWound = "Bind Wound";
    public const string Meditate = "Meditate";
    public const string Channeling = "Channeling";
    public const string Backstab = "Backstab";
    public const string Sneak = "Sneak";
    public const string Hide = "Hide";
    public const string PickLock = "Pick Lock";
    public const string PickPocket = "Pick Pocket";
    public const string DisarmTraps = "Disarm Traps";
    public const string SenseTraps = "Sense Traps";
    public const string Begging = "Begging";
    public const string Track = "Track";
    public const string FeignDeath = "Feign Death";
    public const string Taunt = "Taunt";
    public const string Abjuration = "Abjuration";
    public const string Alteration = "Alteration";
    public const string Conjuration = "Conjuration";
    public const string Divination = "Divination";
    public const string Evocation = "Evocation";
    public const string Singing = "Singing";
    public const string Percussion = "Percussion";
    public const string Stringed = "Stringed";
    public const string Wind = "Wind";
    public const string Brass = "Brass";
    public const string Blacksmithing = "Blacksmithing";
    public const string Tailoring = "Tailoring";
    public const string Brewing = "Brewing";
    public const string Baking = "Baking";
    public const string Alchemy = "Alchemy";
    public const string Jewelcraft = "Jewelcraft";
    public const string Fletching = "Fletching";
    public const string Fishing = "Fishing";
    public const string Research = "Research";
    public const string Offense = "Offense";
    public const string Forage = "Forage";
    public const string Pottery = "Pottery";
    public const string Tinkering = "Tinkering";
    public const string MakePoison = "Make Poison";
    public const string ApplyPoison = "Apply Poison";
    public const string SpecializeAbjure = "Specialize Abjure";
    public const string SpecializeAlteration = "Specialize Alteration";
    public const string SpecializeConjuration = "Specialize Conjuration";
    public const string SpecializeDivination = "Specialize Divination";
    public const string SpecializeEvocation = "Specialize Evocation";

    public const int InstrumentAbsoluteCap = 235;
    public const int MagicAbsoluteCap = 235;
    public const int HybridMagicCap = 200;

    private static readonly List<SkillDef> _all = new();
    private static readonly Dictionary<string, SkillDef> _byId = new(StringComparer.OrdinalIgnoreCase);

    static SkillDatabase()
    {
        Add(OneHandSlash, "1H Slash", SkillCategory.Weapon, "DEX", "One-handed slashing weapons: swords, axes, scimitars.");
        Add(OneHandBlunt, "1H Blunt", SkillCategory.Weapon, "DEX", "One-handed blunt weapons: maces, hammers, clubs.");
        Add(OneHandPiercing, "1H Piercing", SkillCategory.Weapon, "DEX", "One-handed piercing weapons: daggers, rapiers.");
        Add(TwoHandSlash, "2H Slash", SkillCategory.Weapon, "DEX", "Two-handed slashing weapons: great swords, halberds.");
        Add(TwoHandBlunt, "2H Blunt", SkillCategory.Weapon, "DEX", "Two-handed blunt weapons: staves, mauls.");
        Add(Piercing, "Piercing", SkillCategory.Weapon, "DEX", "Two-handed piercing weapons: spears.");
        Add(HandToHand, "Hand to Hand", SkillCategory.Weapon, "DEX", "Unarmed and fist-weapon combat.");
        Add(Archery, "Archery", SkillCategory.Weapon, "DEX", "Bows and ranged shots.");
        Add(Throwing, "Throwing", SkillCategory.Weapon, "DEX", "Thrown weapons.");
        Add(Defense, "Defense", SkillCategory.Defense, "AGI", "Avoids incoming melee blows.");
        Add(Dodge, "Dodge", SkillCategory.Defense, "AGI", "Chance to avoid an attack completely.");
        Add(Parry, "Parry", SkillCategory.Defense, "DEX", "Front-only chance to deflect a blow.");
        Add(Riposte, "Riposte", SkillCategory.Defense, "DEX", "Front-only chance to counter-attack.");
        Add(Block, "Block", SkillCategory.Defense, "DEX", "Chance to stop a blow from the front with bare hands.");
        Add(DualWield, "Dual Wield", SkillCategory.Defense, "DEX", "Chance for an off-hand swing.");
        Add(DoubleAttack, "Double Attack", SkillCategory.Defense, "DEX", "Chance for a second blow with the same swing. The off hand needs a skill of 150.");
        Add(Bash, "Bash", SkillCategory.Defense, "STR", "Shield bash: damage and brief stun.");
        Add(Kick, "Kick", SkillCategory.Defense, "STR", "Kick special attack.");
        Add(RoundKick, "Round Kick", SkillCategory.Defense, "STR", "The monks' spinning kick.");
        Add(TigerClaw, "Tiger Claw", SkillCategory.Defense, "STR", "The monks' quick strike with the claw hand.");
        Add(EagleStrike, "Eagle Strike", SkillCategory.Defense, "STR", "The monks' strike with stiff fingers.");
        Add(DragonPunch, "Dragon Punch", SkillCategory.Defense, "STR", "The monks' hardest punch.");
        Add(FlyingKick, "Flying Kick", SkillCategory.Defense, "STR", "The monks' leaping kick, the strongest of their strikes.");
        Add(Mend, "Mend", SkillCategory.Defense, "WIS", "The monks' way to heal a quarter of their health. The skill is the chance in percent.");
        Add(Intimidation, "Intimidation", SkillCategory.Utility, "CHA", "Fill an enemy with doubt until it runs.");
        Add(Disarm, "Disarm", SkillCategory.Defense, "DEX", "Chance to disarm an enemy.");
        Add(SafeFall, "Safe Fall", SkillCategory.Defense, "AGI", "Reduces falling damage. Monk 200, Rogue 94, Bard 40 (classic caps).");
        Add(Swimming, "Swimming", SkillCategory.Utility, "STA", "Swim faster.");
        Add(AlcoholTolerance, "Alcohol Tolerance", SkillCategory.Utility, "STA", "Sober up sooner after a drink.");
        Add(SenseHeading, "Sense Heading", SkillCategory.Utility, "WIS", "Sense the compass direction.");
        Add(BindWound, "Bind Wound", SkillCategory.Defense, "WIS", "Bandage wounds with a delay.");
        Add(Meditate, "Meditate", SkillCategory.Defense, "INT", "Recover mana faster, sitting or not.");
        Add(Channeling, "Channeling", SkillCategory.Defense, "CON", "Keep a spell cast when struck.");
        Add(Backstab, "Backstab", SkillCategory.Weapon, "DEX", "Rogue backstab.");
        Add(Sneak, "Sneak", SkillCategory.Utility, "AGI", "Move quietly.");
        Add(Hide, "Hide", SkillCategory.Utility, "AGI", "Hide in shadows.");
        Add(PickLock, "Pick Lock", SkillCategory.Utility, "DEX", "Open locked doors and boxes.");
        Add(PickPocket, "Pick Pocket", SkillCategory.Utility, "DEX", "Steal coins and small items.");
        Add(DisarmTraps, "Disarm Traps", SkillCategory.Utility, "DEX", "Disarm traps.");
        Add(SenseTraps, "Sense Traps", SkillCategory.Utility, "DEX", "Notice traps nearby.");
        Add(Begging, "Begging", SkillCategory.Utility, "CHA", "Ask people for coins.");
        Add(Track, "Track", SkillCategory.Utility, "WIS", "Find nearby creatures.");
        Add(FeignDeath, "Feign Death", SkillCategory.Utility, "AGI", "Appear dead to enemies.");
        Add(Taunt, "Taunt", SkillCategory.Utility, "CHA", "Draw an enemy's attention.");
        Add(Abjuration, "Abjuration", SkillCategory.Magic, "INT", "Protective magic school (wards, shields, cures).");
        Add(Alteration, "Alteration", SkillCategory.Magic, "INT", "Healing, buffs, roots, slows and lifetaps.");
        Add(Conjuration, "Conjuration", SkillCategory.Magic, "INT", "Summoning and disease magic (pets, swarms).");
        Add(Divination, "Divination", SkillCategory.Magic, "INT", "Knowledge and utility magic.");
        Add(Evocation, "Evocation", SkillCategory.Magic, "INT", "Direct damage magic: fire, cold, magic.");
        Add(Singing, "Singing", SkillCategory.Instrument, "CHA", "Bard songs with no instrument.");
        Add(Percussion, "Percussion", SkillCategory.Instrument, "CHA", "Bard drum songs.");
        Add(Stringed, "Stringed", SkillCategory.Instrument, "CHA", "Bard lute/harp songs.");
        Add(Wind, "Wind", SkillCategory.Instrument, "CHA", "Bard flute/woodwind songs.");
        Add(Brass, "Brass", SkillCategory.Instrument, "CHA", "Bard horn/brass songs.");
        Add(Blacksmithing, "Blacksmithing", SkillCategory.Tradeskill, "STR", "Forge metal items.");
        Add(Tailoring, "Tailoring", SkillCategory.Tradeskill, "WIS", "Make cloth and leather items.");
        Add(Brewing, "Brewing", SkillCategory.Tradeskill, "WIS", "Brew drinks.");
        Add(Baking, "Baking", SkillCategory.Tradeskill, "WIS", "Cook food.");
        Add(Alchemy, "Alchemy", SkillCategory.Tradeskill, "INT", "Shaman potions.");
        Add(Jewelcraft, "Jewelcraft", SkillCategory.Tradeskill, "INT", "Cut and set gems.");
        Add(Fletching, "Fletching", SkillCategory.Tradeskill, "DEX", "Make arrows and bows.");
        Add(Fishing, "Fishing", SkillCategory.Tradeskill, "WIS", "Catch fish.");
        Add(Research, "Research", SkillCategory.Tradeskill, "INT", "Caster spell research.");
        Add(Offense, "Offense", SkillCategory.Defense, "STR", "Find your enemy with any weapon.");
        Add(Forage, "Forage", SkillCategory.Tradeskill, "WIS", "Find food and materials in the wild.");
        Add(Pottery, "Pottery", SkillCategory.Tradeskill, "WIS", "Shape and fire clay.");
        Add(Tinkering, "Tinkering", SkillCategory.Tradeskill, "INT", "Build the gnomes' devices.");
        Add(MakePoison, "Make Poison", SkillCategory.Tradeskill, "INT", "Mix poisons.");
        Add(ApplyPoison, "Apply Poison", SkillCategory.Utility, "DEX", "Coat a weapon with poison.");
        Add(SpecializeAbjure, "Specialize Abjure", SkillCategory.Utility, "INT", "Abjuration costs less mana and fails less often. Only one specialization can rise above 50.");
        Add(SpecializeAlteration, "Specialize Alteration", SkillCategory.Utility, "INT", "Alteration costs less mana and fails less often. Only one specialization can rise above 50.");
        Add(SpecializeConjuration, "Specialize Conjuration", SkillCategory.Utility, "INT", "Conjuration costs less mana and fails less often. Only one specialization can rise above 50.");
        Add(SpecializeDivination, "Specialize Divination", SkillCategory.Utility, "INT", "Divination costs less mana and fails less often. Only one specialization can rise above 50.");
        Add(SpecializeEvocation, "Specialize Evocation", SkillCategory.Utility, "INT", "Evocation costs less mana and fails less often. Only one specialization can rise above 50.");
    }

    public static IReadOnlyList<SkillDef> All => _all;
    public static SkillDef? Get(string id) => !string.IsNullOrWhiteSpace(id) && _byId.TryGetValue(id.Trim(), out SkillDef? def) ? def : null;
    public static bool IsKnownSkill(string id) => Get(id) != null;

    private static void Add(string id, string name, SkillCategory category, string primaryStat, string desc)
    {
        var def = new SkillDef { Id = id, Name = name, Category = category, PrimaryStat = primaryStat, Description = desc };
        _all.Add(def);
        _byId[id] = def;
    }

    private static string Cls(CharacterState ch) => AbilityDatabase.NormalizeClass(ch.Class.ToString());

    public static string GetPrimaryStat(CharacterState ch, string skillId)
    {
        string cls = Cls(ch);
        SkillDef? def = Get(skillId);
        if (def == null) return "DEX";
        if (def.IsMagicSchool)
        {
            StatId? manaStat = ch.ClassDef.ManaStat;
            return manaStat.HasValue ? StatIds.Code(manaStat.Value) : "INT";
        }
        if (def.IsInstrument) return "CHA";
        if (skillId == SafeFall || skillId == Dodge || skillId == Defense) return "AGI";
        if (skillId == Bash || skillId == Kick) return "STR";
        return def.PrimaryStat;
    }

    // ------------------------------------------------------------------ class caps

    private static int WeaponClassCap(string cls, string skill)
    {
        switch (skill)
        {
            case OneHandSlash:
                return cls switch
                {
                    "WARRIOR" => 250, "PALADIN" => 225, "RANGER" => 250, "SHADOWKNIGHT" => 225,
                    "DRUID" => 175, "BARD" => 250, "ROGUE" => 250, _ => 0,
                };
            case OneHandBlunt:
                return cls switch
                {
                    "WARRIOR" => 250, "CLERIC" => 175, "PALADIN" => 225, "RANGER" => 250, "SHADOWKNIGHT" => 225,
                    "DRUID" => 175, "BEASTLORD" => 225, "MONK" => 252, "BARD" => 250, "ROGUE" => 250, "SHAMAN" => 200,
                    "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => 110, _ => 0,
                };
            case OneHandPiercing:
            case Piercing:
                if (skill == Piercing)
                {
                    return cls switch
                    {
                        "WARRIOR" => 250, "RANGER" => 250, "SHADOWKNIGHT" => 225, "BARD" => 250, "ROGUE" => 250,
                        "SHAMAN" => 200, "BEASTLORD" => 225, "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => 110, _ => 0,
                    };
                }
                return cls switch
                {
                    "WARRIOR" => 250, "PALADIN" => 225, "RANGER" => 250, "SHADOWKNIGHT" => 225, "BARD" => 250, "ROGUE" => 250,
                    "SHAMAN" => 200, "BEASTLORD" => 225, "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => 110, _ => 0,
                };
            case TwoHandSlash:
                return cls switch { "WARRIOR" => 250, "PALADIN" => 225, "RANGER" => 250, "SHADOWKNIGHT" => 225, _ => 0 };
            case TwoHandBlunt:
                return cls switch
                {
                    "WARRIOR" => 250, "CLERIC" => 175, "PALADIN" => 225, "RANGER" => 250, "SHADOWKNIGHT" => 225,
                    "DRUID" => 175, "BEASTLORD" => 225, "MONK" => 252, "SHAMAN" => 200, "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => 110,
                    _ => 0,
                };
            case HandToHand:
                return cls switch
                {
                    "MONK" => 252, "BEASTLORD" => 250, "WARRIOR" or "PALADIN" or "RANGER" or "SHADOWKNIGHT" or "BARD" or "ROGUE" => 200,
                    "CLERIC" or "DRUID" or "SHAMAN" => 175, "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => 110, _ => 0,
                };
            case Archery:
                return cls switch { "WARRIOR" => 240, "PALADIN" => 75, "RANGER" => 240, "SHADOWKNIGHT" => 75, "ROGUE" => 240, "BARD" => 0, _ => 0 };
            case Throwing:
                return cls switch
                {
                    "WARRIOR" or "RANGER" or "SHADOWKNIGHT" or "BARD" or "ROGUE" or "MONK" => 200,
                    "CLERIC" or "PALADIN" or "DRUID" or "SHAMAN" => 160, "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => 110, _ => 0,
                };
            default: return 0;
        }
    }

    internal static bool IsFighter(ClassId cls) => IsMeleeClass(AbilityDatabase.NormalizeClass(cls.ToString()));
    private static bool IsMeleeClass(string cls) => cls is "WARRIOR" or "PALADIN" or "RANGER" or "SHADOWKNIGHT" or "MONK" or "BARD" or "ROGUE" or "BEASTLORD";
    private static bool IsPriestClass(string cls) => cls is "CLERIC" or "DRUID" or "SHAMAN";
    private static bool IsPureCaster(string cls) => cls is "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER";
    private static bool IsHybridCaster(string cls) => cls is "PALADIN" or "RANGER" or "SHADOWKNIGHT" or "BEASTLORD";
    private static bool UsesMana(string cls) => IsPriestClass(cls) || IsPureCaster(cls) || IsHybridCaster(cls);

    private static int WeaponLevelFactor(string cls)
    {
        if (IsMeleeClass(cls)) return 5;
        if (IsPriestClass(cls)) return 4;
        return 3;
    }

    private static int DefenseClassCap(string cls, string skill)
    {
        switch (skill)
        {
            case Defense:
                return cls switch
                {
                    "WARRIOR" or "PALADIN" or "SHADOWKNIGHT" or "MONK" or "BARD" or "ROGUE" => 252,
                    "RANGER" or "BEASTLORD" => 240, "CLERIC" or "DRUID" or "SHAMAN" => 200,
                    "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => 145, _ => 0,
                };
            case Dodge:
                return IsMeleeClass(cls) ? 200 : IsPriestClass(cls) ? 155 : 130;
            case Parry:
                return cls is "WARRIOR" or "PALADIN" or "RANGER" or "SHADOWKNIGHT" or "BARD" or "ROGUE" ? 200 : 0;
            case Riposte:
                return cls is "WARRIOR" or "PALADIN" or "RANGER" or "SHADOWKNIGHT" or "MONK" or "BARD" or "ROGUE" ? 200 : 0;
            case Block:
                return cls == "MONK" ? 225 : 0;
            case DualWield:
                return cls is "WARRIOR" or "RANGER" or "MONK" or "BARD" or "ROGUE" ? 200 : 0;
            case DoubleAttack:
                return cls switch { "MONK" => 210, "WARRIOR" => 205, "PALADIN" or "RANGER" or "SHADOWKNIGHT" or "ROGUE" => 200, _ => 0 };
            case Bash:
                return cls switch { "WARRIOR" => 240, "CLERIC" => 165, "PALADIN" => 200, "SHADOWKNIGHT" => 200, "RANGER" => 0, "SHAMAN" => 0, _ => 0 };
            case Kick:
                return cls switch { "MONK" => 252, "WARRIOR" => 240, "PALADIN" or "RANGER" or "SHADOWKNIGHT" or "BARD" or "ROGUE" => 200, _ => 0 };
            case Mend:
                return cls == "MONK" ? 200 : 0;
            case Disarm:
                return cls switch { "WARRIOR" => 200, "PALADIN" => 70, "RANGER" => 55, "SHADOWKNIGHT" => 70, "MONK" => 200, "ROGUE" => 200, _ => 0 };
            case SafeFall:
                return cls switch { "MONK" => 200, "ROGUE" => 94, "BARD" => 40, _ => 0 };
            case BindWound:
                return cls switch { "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => 100, _ => 200 };
            case Meditate:
                return UsesMana(cls) ? (IsHybridCaster(cls) ? 200 : 235) : 0;
            case Channeling:
                return cls switch { "CLERIC" or "DRUID" or "SHAMAN" or "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => 220, "PALADIN" or "RANGER" or "SHADOWKNIGHT" => 215, _ => 0 };
            case Backstab:
                return cls == "ROGUE" ? 225 : 0;
            case Sneak:
                return cls is "ROGUE" or "BARD" or "MONK" ? 100 : 0;
            case Hide:
                return cls is "ROGUE" or "BARD" ? 100 : 0;
            case PickLock:
                return cls == "ROGUE" ? 200 : 0;
            case PickPocket:
                return cls == "ROGUE" ? 200 : 0;
            case DisarmTraps:
                return cls switch { "ROGUE" => 200, "BARD" => 100, _ => 0 };
            case Track:
                return Tracking.TrackingRules.Cap(cls, ClassicLeveling.MaxLevel);
            case FeignDeath:
                return cls is "MONK" or "SHADOWKNIGHT" or "BARD" ? 200 : 0;
            case Taunt:
                return cls is "WARRIOR" or "PALADIN" or "SHADOWKNIGHT" ? 200 : 0;
            case SenseHeading:
                return 200;
            default:
                return 0;
        }
    }

    private static int InstrumentStartLevel(BardInstrument instrument) => instrument switch
    {
        BardInstrument.Singing => 1,
        BardInstrument.Percussion => 5,
        BardInstrument.Stringed => 8,
        BardInstrument.Brass => 11,
        BardInstrument.Wind => 14,
        _ => 1,
    };

    private static int MagicLevelCap(string cls, int level)
    {
        if (IsPureCaster(cls) || IsPriestClass(cls)) return 5 * (level + 1);
        if (IsHybridCaster(cls)) return level >= 9 ? 5 * (level + 1) : 0;
        return 0;
    }

    /// <summary>Returns the maximum skill value for a class at a level (0 when the class cannot train it yet).</summary>
    private static readonly Lazy<Dictionary<string, Dictionary<string, int[]>>> Caps = new(LoadCaps);

    private static Dictionary<string, Dictionary<string, int[]>> LoadCaps()
        => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, int[]>>>(Tradeskills.Workshop.Table("SkillCaps.json"))!;

    public static int GetCap(string className, int level, string skillId)
    {
        if (Get(skillId) is not { } skill) return 0;
        // Paul chose his own Track caps, see TrackingRules. Defense directly contributes to player AC.
        if (skill.Id is Track or Defense) return SetupCap(className, level, skill.Id);
        var cls = AbilityDatabase.NormalizeClass(className);
        if (!Caps.Value.TryGetValue(cls, out var table) || !table.TryGetValue(skill.Id, out var levels)) return 0;
        return levels[Math.Clamp(level, 1, ClassicLeveling.LastLevel)];
    }

    /// <summary>The Iksar swim well from birth.</summary>
    internal static int StartingSwimming(RaceId race) => race == RaceId.Iksar ? 100 : 5;

    private static int InitialCap(CharacterState ch, string id)
    {
        int cap = GetCap(ch, id);
        if (id == Swimming) return Math.Max(cap, StartingSwimming(ch.Race));
        // Which school to master is the player's choice.
        if (IsSpecialization(id)) return Math.Min(cap, Training.SpecializeLimit);
        return ch.Level == 1 && cap > 0 && id != Offense ? Math.Max(SetupCap(ch.Class.ToString(), ch.Level, id), Training.Inborn(ch.Race, id)) : cap;
    }

    /// <summary>The most that a character can have by their level, counting what some begin with.</summary>
    internal static int MostOf(CharacterState ch, string id)
        => id == Swimming ? Math.Max(GetCap(ch, id), StartingSwimming(ch.Race)) : Math.Max(GetCap(ch, id), Math.Max(SetupCap(ch.Class.ToString(), 1, id), Training.Inborn(ch.Race, id)));

    // Preserve level-one setup values for available skills.
    private static int SetupCap(string className, int level, string skillId)
    {
        string cls = AbilityDatabase.NormalizeClass(className);
        level = Math.Clamp(level, 1, ClassicLeveling.LastLevel);
        SkillDef? def = Get(skillId);
        if (def == null) return 0;

        if (def.IsInstrument)
        {
            if (cls != "BARD") return 0;
            BardInstrument instrument = skillId switch
            {
                Percussion => BardInstrument.Percussion,
                Stringed => BardInstrument.Stringed,
                Wind => BardInstrument.Wind,
                Brass => BardInstrument.Brass,
                _ => BardInstrument.Singing,
            };
            if (level < InstrumentStartLevel(instrument)) return 0;
            return Math.Min(InstrumentAbsoluteCap, 5 * (level + 1));
        }

        if (def.IsMagicSchool)
        {
            int magicCap = MagicLevelCap(cls, level);
            if (magicCap <= 0) return 0;
            int absolute = IsHybridCaster(cls) ? HybridMagicCap : MagicAbsoluteCap;
            return Math.Min(absolute, magicCap);
        }

        if (def.IsWeapon)
        {
            int classCap = WeaponClassCap(cls, skillId);
            if (classCap <= 0) return 0;
            if (skillId == HandToHand && cls == "MONK") return Math.Min(classCap, 5 * (level + 1));
            int levelCap = WeaponLevelFactor(cls) * (level + 1);
            // Hybrids do not learn weapon skills until level 9? Classic hybrids start with weapon skill at level 1.
            return Math.Min(classCap, levelCap);
        }

        if (def.Category == SkillCategory.Tradeskill)
        {
            // Most tradeskills cap at 250; class-specific Alchemy/Research/etc.
            bool usable = skillId switch
            {
                Alchemy => cls == "SHAMAN",
                Research => IsPureCaster(cls) || IsPriestClass(cls),
                Forage => false,
                _ => true,
            };
            if (!usable) return 0;
            return Math.Min(250, 5 * (level + 1) + 5);
        }

        int defenseCap = DefenseClassCap(cls, skillId);
        if (defenseCap <= 0) return 0;
        if (skillId == DualWield && level < cls switch { "MONK" => 1, "WARRIOR" or "ROGUE" => 13, _ => 17 }) return 0;
        if (skillId == DoubleAttack && level < cls switch { "WARRIOR" or "MONK" => 15, "ROGUE" => 16, _ => 20 }) return 0;
        if (skillId == SafeFall && cls == "MONK" && level < 3) return 0;
        if (skillId == SafeFall && cls == "ROGUE" && level < 12) return 0;
        if (skillId == SafeFall && cls == "BARD" && level < 24) return 0;
        if (skillId == Backstab && level < 1) return 0;
        if (skillId == PickLock && level < 5) return 0;
        if (skillId == PickPocket && level < 5) return 0;
        if (skillId == Track) return Tracking.TrackingRules.Cap(cls, level);
        if (skillId == FeignDeath && cls == "SHADOWKNIGHT" && level < 24) return 0;
        int levelCapDefense = 5 * (level + 1);
        return Math.Min(defenseCap, levelCapDefense);
    }

    /// <summary>A skill set with the debug buttons counts as usable whatever the level.</summary>
    public static int GetCap(CharacterState ch, string skillId)
    {
        int cap = GetCap(ch.Class.ToString(), ch.Level, skillId);
        if (skillId == Tinkering && ch.Race != RaceId.Gnome) cap = 0;
        else if (skillId != Swimming) cap = Math.Max(cap, Training.Inborn(ch.Race, skillId));
        if (IsSpecialization(skillId) && Specializations.Any(s => s != skillId && ch.GetSkill(s) > Training.SpecializeLimit)) cap = Math.Min(cap, Training.SpecializeLimit);
        return ch.DebugSkills.TryGetValue(skillId, out int set) ? Math.Max(cap, set) : cap;
    }

    /// <summary>The class has the skill at this level, and the character has learned it.</summary>
    public static bool IsUsable(CharacterState ch, string skillId) => GetCap(ch, skillId) > 0 && (!ch.LearnsByDoing || ch.KnowsSkill(skillId));

    private static readonly string[] Specializations = [SpecializeAbjure, SpecializeAlteration, SpecializeConjuration, SpecializeDivination, SpecializeEvocation];
    internal static bool IsSpecialization(string skillId) => skillId.StartsWith("Specialize ", StringComparison.Ordinal);
    /// <summary>The specialization that goes with a school of magic, or null for anything else.</summary>
    internal static string? SpecializationFor(string school) => school switch
    {
        Abjuration => SpecializeAbjure, Alteration => SpecializeAlteration, Conjuration => SpecializeConjuration,
        Divination => SpecializeDivination, Evocation => SpecializeEvocation, _ => null,
    };

    /// <summary>How well the caster has specialized in the school of a spell. Zero without it.</summary>
    internal static int SpecializedIn(CharacterState ch, string school) => SpecializationFor(school) is { } skill && IsUsable(ch, skill) ? ch.GetSkill(skill) : 0;

    /// <summary>The highest value the class can ever reach, at any level. Zero for a skill it never learns.</summary>
    public static int GetFinalCap(CharacterState ch, string skillId) => GetCap(ch.Class.ToString(), ClassicLeveling.MaxLevel, skillId);

    /// <summary>Teaches tracking to a character without it, at the value their level allows. True when it is new.</summary>
    public static bool LearnTracking(CharacterState ch)
    {
        int cap = GetCap(ch, Track);
        if (cap <= 0 || ch.GetSkill(Track) > 0) return false;
        ch.SetSkill(Track, cap);
        return true;
    }

    // ------------------------------------------------------------------ skill-ups

    /// <summary>Rolls one skill-up for the character. Returns true when the skill increased.</summary>
    /// <param name="success">Whether the use worked. A failure teaches half as much.</param>
    public static bool TrySkillUp(CharacterState ch, string skillId, Random? rng = null, bool success = true, int harder = 0)
    {
        if (ch == null || string.IsNullOrWhiteSpace(skillId) || !IsUsable(ch, skillId)) return false;
        int current = ch.GetSkill(skillId);
        if (current >= GetCap(ch, skillId)) return false;
        if ((rng ?? Random.Shared).NextDouble() >= Training.Chance(ch, skillId, current, success, harder)) return false;
        ch.SetSkill(skillId, current + 1);
        return true;
    }

    /// <summary>Fills every skill the character can use to its current class/level cap (used for debug/setup).</summary>
    public static void SetAllSkillsToCap(CharacterState ch)
    {
        foreach (SkillDef def in _all)
        {
            int cap = InitialCap(ch, def.Id);
            if (cap > 0) ch.SetSkill(def.Id, cap);
        }
    }

    /// <summary>Gives test players, and characters in the checks, the skills of their level. Those who learn by doing begin as they are.</summary>
    public static void EnsureInitialSkills(CharacterState ch)
    {
        if (!ch.LearnsByDoing) FillMissingSkills(ch);
    }

    /// <summary>Sets only missing (zero) skills to cap.</summary>
    internal static void FillMissingSkills(CharacterState ch)
    {
        foreach (SkillDef def in _all)
        {
            int cap = InitialCap(ch, def.Id);
            if (cap > 0 && ch.GetSkill(def.Id) == 0) ch.SetSkill(def.Id, cap);
        }
    }

    // ------------------------------------------------------------------ casting math

    /// <summary>
    /// Classic fizzle percentage from docs/reference/classes-leveling.md:
    /// 10 - (skill - 5*spellLevel)/4 - (primeStat - 75)/20, clamped 1..95. Returns a 0..1 probability.
    /// </summary>
    public static float FizzleChance(int skillValue, int spellLevel, int primeStat)
    {
        double pct = 10.0 - (skillValue - 5.0 * spellLevel) / 4.0 - (primeStat - 75.0) / 20.0;
        return (float)(Math.Clamp(pct, 1.0, 95.0) / 100.0);
    }

    public static float FizzleChance(string skillId, CharacterState ch, int spellLevel)
    {
        int skill = ch.GetSkill(skillId) + ch.CastingSkillBonus;
        int practiced = SpecializedIn(ch, skillId);
        string statCode = GetPrimaryStat(ch, skillId);
        int stat = 75;
        if (StatIds.TryParseCode(statCode, out StatId statId)) stat = ch.GetStat(statId);
        float chance = FizzleChance(skill, spellLevel, stat);
        return practiced > 0 ? Math.Max(.01f, chance - (practiced / 10 + 1) / 100f) : chance;
    }

    /// <summary>The percentage of mana that a specialized caster saves.</summary>
    internal static int ManaSaved(CharacterState ch, AbilityDef ability)
        => ability.Kind == AbilityKind.Spell && SpecializedIn(ch, CastingSkillFor(ability)) is > 0 and int skill ? 1 + skill / 20 : 0;

    /// <summary>
    /// The skill that a song goes by for this bard: the instrument's when one is played and the bard was taught to, or else singing.
    /// </summary>
    internal static string CastingSkillFor(AbilityDef ability, CharacterState ch)
    {
        string skill = CastingSkillFor(ability);
        return ability.Kind != AbilityKind.Song || skill == Singing || !ch.LearnsByDoing || IsUsable(ch, skill) && Holds(ch, ability.InstrumentType) ? skill : Singing;
    }

    private static bool Holds(CharacterState bard, BardInstrument type)
        => new[] { EquipSlot.MainHand, EquipSlot.OffHand, EquipSlot.Range }.Any(slot => InstrumentItemBonus(bard.GetEquippedItem(slot), type) > NoInstrumentBonus);

    /// <summary>Channeling chance to keep a spell cast after taking damage: 0.6 * skill / 200 (clamped 0..0.9).</summary>
    public static float ChannelingKeepChance(CharacterState ch)
    {
        int skill = ch.GetSkill(Channeling);
        if (GetCap(ch, Channeling) <= 0) return 0f;
        return (float)Math.Clamp(0.6 * skill / 200.0, 0.0, 0.9);
    }

    public static string CastingSkillFor(AbilityDef ability)
    {
        if (ability.Kind == AbilityKind.Song)
        {
            return ability.InstrumentType switch
            {
                BardInstrument.Percussion => Percussion,
                BardInstrument.Stringed => Stringed,
                BardInstrument.Wind => Wind,
                BardInstrument.Brass => Brass,
                _ => Singing,
            };
        }
        if (ability.Kind == AbilityKind.Spell) return ability.School == MagicSchool.None ? Alteration : ability.School.ToString();
        return string.IsNullOrWhiteSpace(ability.SkillId) ? "Offense" : ability.SkillId;
    }

    public static string CombatSkillForWeapon(ItemDef? weapon, CharacterState? ch = null)
    {
        if (weapon != null && !string.IsNullOrWhiteSpace(weapon.WeaponSkill))
        {
            string raw = weapon.WeaponSkill.Trim();
            string? match = _all.FirstOrDefault(s => s.IsWeapon && string.Equals(s.Id, raw, StringComparison.OrdinalIgnoreCase))?.Id;
            if (match != null) return match;
            if (raw.Contains("Pierc", StringComparison.OrdinalIgnoreCase)) return OneHandPiercing;
            if (raw.Contains("Slash", StringComparison.OrdinalIgnoreCase)) return raw.StartsWith("2") ? TwoHandSlash : OneHandSlash;
            if (raw.Contains("Blunt", StringComparison.OrdinalIgnoreCase)) return raw.StartsWith("2") ? TwoHandBlunt : OneHandBlunt;
            if (raw.Contains("Archery", StringComparison.OrdinalIgnoreCase) || raw.Contains("Bow", StringComparison.OrdinalIgnoreCase)) return Archery;
            if (raw.Contains("Hand", StringComparison.OrdinalIgnoreCase)) return HandToHand;
        }
        if (weapon != null && weapon.IsWeapon) return OneHandSlash;
        return HandToHand;
    }

    // ------------------------------------------------------------------ bard instruments

    public const float NoInstrumentBonus = 1.0f;
    public const float BasicInstrumentBonus = 1.5f;
    public const float FineInstrumentBonus = 2.0f;
    public const float BestInstrumentBonus = 2.4f;
    public static readonly float[] InstrumentBonusTiers = { NoInstrumentBonus, BasicInstrumentBonus, FineInstrumentBonus, BestInstrumentBonus };

    /// <summary>
    /// Returns the held-item resonance bonus for a bard instrument matching the song type (1.0 when none).
    /// Classic bonus tiers are 1.5 (basic), 2.0 and 2.4 (boss/rare instruments); exact item stats are not in
    /// ItemDatabase yet, so names are matched loosely to the classic instrument families.
    /// </summary>
    public static float InstrumentItemBonus(ItemDef? item, BardInstrument type)
    {
        if (item == null || type is BardInstrument.None or BardInstrument.Singing) return NoInstrumentBonus;
        string name = item.Name.ToLowerInvariant();
        bool matches = type switch
        {
            BardInstrument.Percussion => name.Contains("drum") || name.Contains("tambourine") || name.Contains("bongo"),
            BardInstrument.Stringed => name.Contains("lute") || name.Contains("harp") || name.Contains("lyre"),
            BardInstrument.Wind => name.Contains("flute") || name.Contains("pipe") || name.Contains("whistle"),
            BardInstrument.Brass => name.Contains("horn") || name.Contains("trumpet") || name.Contains("cornet"),
            _ => false,
        };
        if (!matches) return NoInstrumentBonus;
        if (name.Contains("beast") || name.Contains("choirmaster") || name.Contains("selo's drums")) return BestInstrumentBonus;
        if (name.Contains("mistmoore") || name.Contains("gypsy") || name.Contains("lute of the howler") || name.Contains("kelin")) return FineInstrumentBonus;
        return BasicInstrumentBonus;
    }

    /// <summary>
    /// Bard instrument multiplier: no instrument / singing = 1.0; otherwise the instrument item bonus (1.5 basic,
    /// 2.0, 2.4) is scaled by instrument skill versus its current cap (mod rule: instrument bonus scaled by skill).
    /// </summary>
    public static float InstrumentMultiplier(BardInstrument type, float instrumentItemBonus, int instrumentSkill, int skillCap)
    {
        if (type is BardInstrument.None or BardInstrument.Singing) return NoInstrumentBonus;
        if (instrumentItemBonus <= NoInstrumentBonus + 0.001f) return NoInstrumentBonus;
        float skillFactor = skillCap > 0 ? Math.Clamp((float)instrumentSkill / skillCap, 0f, 1f) : 1f;
        return NoInstrumentBonus + (instrumentItemBonus - NoInstrumentBonus) * skillFactor;
    }

    public static float SongPowerMultiplier(BardInstrument type, CharacterState bard)
    {
        if (type is BardInstrument.None or BardInstrument.Singing) return NoInstrumentBonus + bard.SingingSkill / 10f;
        float itemBonus = new[] { EquipSlot.MainHand, EquipSlot.OffHand, EquipSlot.Range }
            .Max(slot => InstrumentItemBonus(bard.GetEquippedItem(slot), type));
        string skillId = type switch
        {
            BardInstrument.Percussion => Percussion,
            BardInstrument.Stringed => Stringed,
            BardInstrument.Wind => Wind,
            BardInstrument.Brass => Brass,
            _ => Singing,
        };
        return InstrumentMultiplier(type, itemBonus, bard.GetSkill(skillId), GetCap(bard, skillId));
    }
}
