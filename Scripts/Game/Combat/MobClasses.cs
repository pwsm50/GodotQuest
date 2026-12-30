using CampCheck.Game.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

/// <summary>What a creature may be cast for. One spell can have several uses.</summary>
[Flags]
public enum MobSpellUse
{
    Nuke = 1, Heal = 2, Root = 4, Buff = 8, Escape = 16, Pet = 32, Lifetap = 64, Snare = 128, Dot = 256, Dispel = 512,
    CombatBuff = 1024, Mez = 2048, Charm = 4096, Slow = 8192, Debuff = 16384,
    Harmful = Nuke | Root | Lifetap | Snare | Dot | Dispel | Mez | Charm | Slow | Debuff,
}

/// <summary>EverQuest's own numbers for the special abilities a creature can have.</summary>
public enum MobSpecial
{
    Summon = 1, Enrage = 2, Rampage = 3, AreaRampage = 4, Flurry = 5, TripleAttack = 6, DualWield = 7, MagicalAttack = 10,
    SlowImmune = 12, MezImmune = 13, CharmImmune = 14, StunImmune = 15, SnareImmune = 16, FearImmune = 17, DispelImmune = 18,
    MeleeImmune = 19, MagicImmune = 20, NeverFlees = 21, BaneOnly = 22, MagicWeaponOnly = 23, NeverAttacks = 24, PacifyImmune = 31, PlayerImmune = 35,
    /// <summary>Spells reach it only from as near as a sword does. The great dragons, whose bellies one has to stand under.</summary>
    NoSpellsFromAfar = 26,
    TauntImmune = 28, AlwaysFlees = 36,
    /// <summary>Runs at the given percent of its health, also when it is a boss.</summary>
    FleesAt = 37,
    /// <summary>Goes for whoever is nearest, and lets others who come close into the fight.</summary>
    TurnsToNearest = 42,
    /// <summary>Parries and ripostes whatever its class.</summary>
    WarriorSkills = 44,
    /// <summary>What should slow its blows quickens them.</summary>
    SlowQuickens = 50,
}

/// <summary>One effect of a spell. Kind is EverQuest's effect number.</summary>
/// <param name="Slot">Its place in the spell, or -1 when the source leaves out empty places.</param>
public readonly record struct MobSpellEffect(int Kind, int Base, int Max, int Formula, int Slot = -1)
{
    // For these the maximum is the highest level of target they work on, not a limit on their strength.
    public bool HasLevelLimit => Kind is 21 or 22 or 23 or 31;
    /// <summary>The highest level of creature that a stun, charm, fear or sleep works on. Nothing above level 52 can be frightened.</summary>
    public int LevelLimit => Kind switch { 21 => Max > 0 ? Max : 55, 23 => Max > 0 ? Math.Min(Max, 52) : 52, _ => Max > 0 ? Max : int.MaxValue };

    /// <summary>Its strength is rolled between two numbers with every cast. All other effects have one exact strength at each level.</summary>
    public bool IsRolled => Formula == 123 && !HasLevelLimit;

    public int Value(int level, Random rng)
    {
        if (HasLevelLimit || Formula is 0 or 100 or SpellEffects.Growing) return Base;
        // Slows start at a high percentage of normal speed and shrink with level.
        bool down = Max != 0 && Max < Base;
        int start = Math.Abs(Base);
        int growth = Formula switch
        {
            101 => level / 2, 102 => level, 103 => level * 2, 104 => level * 3, 105 => level * 4,
            109 => level / 4, 110 => level / 6, 119 => level / 8, 121 => level / 3,
            111 => 6 * Math.Max(0, level - 16), 112 => 8 * Math.Max(0, level - 24), 113 => 10 * Math.Max(0, level - 34),
            114 => 15 * Math.Max(0, level - 44), 115 => 7 * Math.Max(0, level - 15), 116 => 10 * Math.Max(0, level - 24),
            117 => 13 * Math.Max(0, level - 34), 118 => 20 * Math.Max(0, level - 44),
            123 => rng.Next(1, Math.Max(2, Math.Abs(Max) - start + 1)),
            > 0 and < 100 => level * Formula,
            _ => 0,
        };
        if (Base > 0 && down) return Math.Max(Max, start - growth);
        int size = start + growth;
        if (Max != 0) size = Math.Min(size, Math.Abs(Max));
        return Base < 0 ? -size : size;
    }
}

/// <summary>A spell as creatures cast it. Distances are in meters and times in seconds.</summary>
public sealed record MobSpell
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public float CastSeconds { get; init; }
    public float RecoverySeconds { get; init; }
    public float RecastSeconds { get; init; }
    public int Mana { get; init; }
    public float RangeMeters { get; init; }
    public float AreaMeters { get; init; }
    /// <summary>How long a rain falls. Zero for every other spell.</summary>
    public float RainSeconds { get; init; }
    /// <summary>Creatures cast it, and it reaches its targets, without seeing them.</summary>
    public bool IgnoresWalls { get; init; }
    /// <summary>How often the spell strikes the spot where its target stood.</summary>
    internal int Waves => TargetType == CombatEngine.AreaAroundTarget ? Math.Max(1, (int)MathF.Round(RainSeconds / CombatEngine.WaveSeconds)) : 1;
    public int TargetType { get; init; }
    /// <summary>For a spell that reaches several: the target type for the only kind of creature that it works on, or 0.</summary>
    internal int OnlyKind { get; init; }
    public ResistType Resist { get; init; }
    public int ResistAdjust { get; init; }
    public bool IsBeneficial { get; init; }
    public int DurationFormula { get; init; }
    public int DurationLimit { get; init; }
    public string OnYou { get; init; } = "";
    public string OnOther { get; init; } = "";
    public string PetType { get; init; } = "";
    public int RecourseId { get; init; }
    /// <summary>Where a teleport leads.</summary>
    public SpellDestination? Destination { get; init; }
    /// <summary>How hard the spell throws its target back.</summary>
    public int Push { get; init; }
    /// <summary>A share of the player's whole health that each tick takes, instead of points. Gear and the tuning of the boss make no difference.</summary>
    public int HealthPercent { get; init; }
    /// <summary>The same, all at once. Of an area spell the one it fights feels half.</summary>
    public int HealthPercentAtOnce { get; init; }
    /// <summary>An area spell that spares whoever stands that near to the caster.</summary>
    public float SafeMeters { get; init; }
    /// <summary>The chat line that comes with the start of this spell, always the same words, so that players' own programs can count on it.</summary>
    public string Noise { get; init; } = "";
    /// <summary>What stands on the screen while it is cast, so that everybody can get away. Blows do not stop such a spell.</summary>
    public string Warning { get; init; } = "";
    public IReadOnlyList<MobSpellEffect> Effects { get; init; } = Array.Empty<MobSpellEffect>();
    /// <summary>The same spell in the form the particle and sound code understands.</summary>
    public AbilityDef Look { get; init; } = new();

    public bool IsSelfOnly => TargetType == 6;
    /// <summary>Centered on the caster, so its reach is the area and not the range.</summary>
    public bool IsAroundCaster => TargetType == 4;
    internal const int LifetapTarget = 13;
    public bool IsLifetap => TargetType == LifetapTarget;
    public bool IsDirectDamage => DurationFormula == 0 && Has(0, 79) && !IsBeneficial;
    public float ReachMeters => IsAroundCaster ? AreaMeters : RangeMeters;
    public bool Has(params int[] kinds) => Effects.Any(e => kinds.Contains(e.Kind));
    public string EffectId => "mob:" + Id;

    /// <summary>Seconds. Zero is an instant spell and a negative number never ends.</summary>
    public float Duration(int level)
    {
        int Limit(int ticks) => DurationLimit > 0 ? Math.Min(ticks, DurationLimit) : ticks;
        int ticks = DurationFormula switch
        {
            0 => 0, 50 => -1, 1 => Limit(level / 2), 2 => Limit(level / 2 + 5), 3 or 11 => Limit(level * 30 + (DurationFormula == 11 ? 90 : 0)),
            4 => Limit(50), 5 => Limit(2), 6 => Limit(level / 2 + 2), 7 => Limit(level), 8 => Limit(level + 10),
            9 => Limit(level * 2 + 10), 10 => Limit(level * 3 + 10), 12 => Limit(level / 4), >= 200 => DurationFormula, _ => 0,
        };
        return ticks < 0 ? -1f : ticks == 0 && DurationFormula == 0 ? 0f : Math.Max(1, ticks) * CombatEngine.EffectTickSeconds;
    }
}

/// <summary>A place in EverQuest's own coordinates, with the heading in its 512 steps.</summary>
/// <param name="AnyHeight">Land on the floor nearest to Z, however far away it is.</param>
/// <param name="Deck">On this ship instead, wherever it is by then.</param>
public sealed record SpellDestination(string Zone, float X, float Y, float Z, float Heading, bool AnyHeight = false, Content.Aboard? Deck = null)
{
    /// <summary>The same place in the zone that is there now, if the zone has become a part of a joined one.</summary>
    internal SpellDestination Now() => Shared.JoinedZones.Around(Zone) is { } now ? this with { Zone = now.Zone.Code, X = X + now.Part.ShiftX, Y = Y + now.Part.ShiftY, Z = Z + now.Part.ShiftZ } : this;
}

/// <summary>One line of a spell list. A priority of 0 is cast whenever it is ready.</summary>
public sealed record MobSpellEntry(MobSpell Spell, MobSpellUse Use, int MinLevel, int MaxLevel, int Priority, int Mana, int Recast, int ResistAdjust);

/// <param name="HarmfulChance">Percent per look at the list, or 0 for the usual chance of the class.</param>
public sealed record MobSpellList(int Id, string Name, MobSpell? Proc, int ProcChance, int SelfChance, int AllyChance, int HarmfulChance,
    float WaitMin, float WaitMax, IReadOnlyList<MobSpellEntry> Entries)
{
    public static readonly MobSpellList None = new(0, "", null, 0, 100, 25, 0, 0.75f, 2f, Array.Empty<MobSpellEntry>());
}

public enum MobClassSource
{
    /// <summary>The TAKP database, a later reconstruction with expansion marks.</summary>
    Takp,
    /// <summary>ProjectEQ gives the class. Mana, stats and spells follow from class and level.</summary>
    ProjectEq,
    /// <summary>No source has this creature. The class comes from its name, or is Warrior like most animals and monsters.</summary>
    Inferred,
}

/// <summary>Class, stats and abilities of one kind of creature.</summary>
public sealed record MobProfile
{
    public int TypeId { get; init; }
    public string Name { get; init; } = "";
    public int Level { get; init; } = 1;
    public ClassId Class { get; init; } = ClassId.Warrior;
    public MobClassSource Source { get; init; } = MobClassSource.Inferred;
    /// <summary>No source gives this creature a spell list, so it uses the usual one of its class.</summary>
    public bool SpellsInferred { get; init; }
    public MobSpellList Spells { get; init; } = MobSpellList.None;
    public int ListedMana { get; init; }
    public IReadOnlyDictionary<StatId, int> Stats { get; init; } = new Dictionary<StatId, int>();
    public IReadOnlyDictionary<ResistType, int> Resists { get; init; } = new Dictionary<ResistType, int>();
    public IReadOnlyDictionary<MobSpecial, int[]> Specials { get; init; } = new Dictionary<MobSpecial, int[]>();
    public int Faction { get; init; }
    /// <summary>EverQuest's number for what the creature is made of, or 0 when no source says.</summary>
    public int BodyType { get; init; }
    /// <summary>EverQuest's race number, or 0 when the source does not say.</summary>
    public int Race { get; init; }
    public bool SeesInvisible { get; init; }
    public bool SeesHiddenFromUndead { get; init; }
    /// <summary>The source's own combat numbers, or 0. The spawn data decides what the game uses.</summary>
    public int ListedAc { get; init; }
    public int ListedMinHit { get; init; }
    public int ListedMaxHit { get; init; }

    public bool Has(MobSpecial special) => Specials.ContainsKey(special);
    /// <summary>A setting of a special ability, or the fallback when the source leaves it at its default.</summary>
    public int Setting(MobSpecial special, int index, int fallback)
        => Specials.TryGetValue(special, out int[]? values) && index < values.Length && values[index] > 0 ? values[index] : fallback;

    public bool IsCaster => Class is not (ClassId.Warrior or ClassId.Monk or ClassId.Rogue or ClassId.Bard);
    private bool UsesWisdom => Class is ClassId.Cleric or ClassId.Druid or ClassId.Shaman or ClassId.Paladin or ClassId.Ranger or ClassId.Beastlord;

    public int MaxMana(int level)
        => ListedMana > 0 ? ListedMana : !IsCaster ? 0 : (Stats.GetValueOrDefault(UsesWisdom ? StatId.Wisdom : StatId.Intelligence, 75) / 2 + 1) * level;

    /// <summary>The same formula as the player's endurance.</summary>
    public int MaxStamina(int level) => 100 + (level - 1) * 8 + Math.Max(0, Stats.GetValueOrDefault(StatId.Stamina, 75) - 75);
}

/// <summary>A creature that another creature summons.</summary>
public sealed record MobPetTemplate(string Type, int Race, int Gender, float Size, int Hp, MobProfile Profile);

/// <summary>Reads MobClasses.json. The game finds a creature by its source id, then by zone and name, then from its name alone.</summary>
public static class MobClassDatabase
{
    private static readonly Lazy<Data> Loaded = new(Load);

    public static IReadOnlyCollection<MobSpell> Spells => Loaded.Value.Spells.Values;
    public static IReadOnlyCollection<MobProfile> Profiles => Loaded.Value.All;
    public static MobSpell? Spell(int id) => Loaded.Value.Spells.GetValueOrDefault(id);
    public static MobSpell? Spell(string name) => Loaded.Value.Spells.Values.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    public static MobPetTemplate? Pet(string type) => Loaded.Value.Pets.GetValueOrDefault(type);

    /// <param name="typeId">The creature's npc_types number, or 0. Greater Faydark uses ProjectEQ numbers, so names decide there.</param>
    /// <param name="trainedClass">The class a guild master teaches, which is also the class they are.</param>
    public static MobProfile Find(int typeId, string zone, string name, int level, string trainedClass = "")
    {
        Data data = Loaded.Value;
        string clean = Clean(name);
        if (typeId > 0 && data.ById.TryGetValue(typeId, out MobProfile? byId) && Clean(byId.Name).Equals(clean, StringComparison.OrdinalIgnoreCase)) return byId;
        zone = JoinedContent.HomeOf(zone, typeId);
        MobProfile? near = data.ByName.GetValueOrDefault(Key(zone, clean))?.OrderBy(p => p.Source).MinBy(p => Math.Abs(p.Level - level));
        if (near != null) return near;
        ClassId? trained = Enum.GetValues<ClassId>().Cast<ClassId?>().FirstOrDefault(c => c.ToString()!.Equals(trainedClass, StringComparison.OrdinalIgnoreCase));
        ClassId guess = trained ?? GuessClass(clean);
        MobSpellList? list = data.ClassLists.GetValueOrDefault(guess);
        return new MobProfile { TypeId = typeId, Name = name, Level = level, Class = guess, Spells = list ?? MobSpellList.None, SpellsInferred = list != null };
    }

    private static readonly (string Word, ClassId Class)[] ClassWords =
    {
        ("shadowknight", ClassId.ShadowKnight), ("shadow knight", ClassId.ShadowKnight), ("death knight", ClassId.ShadowKnight), ("paladin", ClassId.Paladin),
        ("shaman", ClassId.Shaman), ("oracle", ClassId.Shaman), ("mystic", ClassId.Shaman), ("witchdoctor", ClassId.Shaman), ("witch doctor", ClassId.Shaman),
        ("necromancer", ClassId.Necromancer), ("lich", ClassId.Necromancer), ("wizard", ClassId.Wizard), ("sorcerer", ClassId.Wizard),
        ("magician", ClassId.Magician), ("conjurer", ClassId.Magician), ("enchanter", ClassId.Enchanter), ("illusionist", ClassId.Enchanter),
        ("cleric", ClassId.Cleric), ("priest", ClassId.Cleric), ("druid", ClassId.Druid), ("ranger", ClassId.Ranger),
        ("beastlord", ClassId.Beastlord), ("monk", ClassId.Monk), ("bard", ClassId.Bard), ("rogue", ClassId.Rogue), ("assassin", ClassId.Rogue), ("thief", ClassId.Rogue),
    };

    private static ClassId GuessClass(string name)
    {
        string[] words = name.ToLowerInvariant().Split(' ');
        string padded = " " + string.Join(' ', words) + " ";
        foreach (var (word, cls) in ClassWords) if (padded.Contains(" " + word + " ")) return cls;
        return ClassId.Warrior;
    }

    // The hand-written people have an apostrophe where the source has a grave accent.
    private static string Clean(string name) => name.TrimStart('#', '!').Replace('_', ' ').Replace('`', '\'').TrimEnd("0123456789 ".ToCharArray());
    private static string Key(string zone, string name) => zone.ToLowerInvariant() + "|" + name.ToLowerInvariant();

    private sealed class Data
    {
        public readonly Dictionary<int, MobSpell> Spells = new();
        public readonly Dictionary<int, MobSpellList> Lists = new();
        public readonly Dictionary<ClassId, MobSpellList> ClassLists = new();
        public readonly Dictionary<string, MobPetTemplate> Pets = new(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<int, MobProfile> ById = new();
        public readonly Dictionary<string, List<MobProfile>> ByName = new();
        public readonly List<MobProfile> All = new();
    }

    // EverQuest's class numbers, counted from 1.
    private static readonly ClassId[] EqClasses =
    {
        ClassId.Warrior, ClassId.Cleric, ClassId.Paladin, ClassId.Ranger, ClassId.ShadowKnight, ClassId.Druid, ClassId.Monk, ClassId.Bard,
        ClassId.Rogue, ClassId.Shaman, ClassId.Necromancer, ClassId.Wizard, ClassId.Magician, ClassId.Enchanter, ClassId.Beastlord,
    };

    private static readonly StatId[] StatOrder =
        { StatId.Strength, StatId.Stamina, StatId.Dexterity, StatId.Agility, StatId.Intelligence, StatId.Wisdom, StatId.Charisma };
    private static readonly ResistType[] ResistOrder = { ResistType.Magic, ResistType.Cold, ResistType.Disease, ResistType.Fire, ResistType.Poison };

    private static Data Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MobClasses.json")
            ?? throw new InvalidOperationException("MobClasses.json is missing from the build.");
        using JsonDocument json = JsonDocument.Parse(stream);
        JsonElement root = json.RootElement;
        var data = new Data();
        foreach (JsonProperty row in root.GetProperty("spells").EnumerateObject())
        {
            MobSpell spell = ReadSpell(int.Parse(row.Name), row.Value);
            data.Spells[spell.Id] = spell;
        }
        foreach (MobSpell own in RaidSpells.All) data.Spells[own.Id] = own;
        foreach (JsonProperty row in root.GetProperty("lists").EnumerateObject())
        {
            MobSpellList list = ReadList(int.Parse(row.Name), row.Value, data);
            data.Lists[list.Id] = list;
        }
        foreach (JsonProperty row in root.GetProperty("classLists").EnumerateObject())
            data.ClassLists[EqClasses[int.Parse(row.Name) - 1]] = data.Lists[row.Value.GetInt32()];
        foreach (JsonProperty row in root.GetProperty("pets").EnumerateObject())
        {
            JsonElement pet = row.Value;
            data.Pets[row.Name] = new MobPetTemplate(row.Name, pet.GetProperty("race").GetInt32(), pet.GetProperty("gender").GetInt32(),
                pet.GetProperty("size").GetSingle(), pet.GetProperty("hp").GetInt32(), ReadProfile(0, pet.GetProperty("row"), 0, data));
        }
        string[] zones = root.GetProperty("zones").EnumerateArray().Select(z => z.GetString()!).ToArray();
        foreach (JsonElement row in root.GetProperty("types").EnumerateArray())
        {
            MobProfile profile = ReadProfile(row[0].GetInt32(), row, 2, data);
            data.All.Add(profile);
            // ProjectEQ numbers mean something else in the TAKP data, so those rows are only found by name.
            if (profile.Source == MobClassSource.Takp) data.ById.TryAdd(profile.TypeId, profile);
            foreach (JsonElement zone in row[1].EnumerateArray())
            {
                string key = Key(zones[zone.GetInt32()], Clean(profile.Name));
                if (!data.ByName.TryGetValue(key, out var same)) data.ByName[key] = same = new();
                same.Add(profile);
            }
        }
        return data;
    }

    internal static MobSpell ReadSpell(int id, JsonElement row)
    {
        int Int(string name) => (int)row.GetProperty(name).GetDouble();
        string Text(string name) => row.GetProperty(name).GetString() ?? "";
        var effects = row.GetProperty("effects").EnumerateArray()
            .Select(e => new MobSpellEffect(e[0].GetInt32(), e[1].GetInt32(), e[2].GetInt32(), e[3].GetInt32(), e.GetArrayLength() > 5 ? e[5].GetInt32() : -1)).ToArray();
        bool good = Int("good") != 0;
        var resist = (ResistType)Math.Clamp(Int("resist"), 0, 5);
        var spell = new MobSpell
        {
            Id = id, Name = Text("name"), CastSeconds = Int("cast") / 1000f, RecoverySeconds = Int("recovery") / 1000f, RecastSeconds = Int("recast") / 1000f,
            Mana = Int("mana"), RangeMeters = Int("range") * MetersPerUnit, AreaMeters = Int("area") * MetersPerUnit, RainSeconds = row.TryGetProperty("areaDuration", out JsonElement rain) ? rain.GetSingle() / 1000f : 0f, IgnoresWalls = row.TryGetProperty("ignoresWalls", out _), TargetType = Int("target"),
            Resist = resist, ResistAdjust = Int("resistDiff"), IsBeneficial = good, DurationFormula = Int("durationFormula"), DurationLimit = Int("duration"),
            OnYou = Text("onYou"), OnOther = Text("onOther"), PetType = Text("pet"), RecourseId = Int("recourse"), Push = Int("push"), Effects = effects,
            Destination = row.TryGetProperty("to", out JsonElement to)
                ? new SpellDestination(to[0].GetString()!, to[1].GetSingle(), to[2].GetSingle(), to[3].GetSingle(), to[4].GetSingle()).Now() : null,
        };
        return spell with { Look = LookOf(spell) };
    }

    internal static AbilityDef LookOf(MobSpell spell)
    {
        int hp = spell.Effects.Where(e => e.Kind is 0 or 79 or 100 or 101).Sum(e => Math.Sign(e.Base));
        bool lasts = spell.DurationFormula != 0;
        return new AbilityDef
        {
            Id = spell.EffectId, Name = spell.Name, Kind = AbilityKind.Spell, Resist = spell.Resist, IsDebuff = !spell.IsBeneficial, CastTimeSeconds = spell.CastSeconds,
            TargetType = spell.IsBeneficial ? AbilityTarget.Self : AbilityTarget.SingleEnemy,
            DamageMax = !lasts && hp < 0 ? 1 : 0, HealMax = !lasts && hp > 0 ? 1 : 0, HpPerTick = lasts ? hp : 0,
        };
    }

    internal const float MetersPerUnit = 0.3048f;

    private static MobSpellList ReadList(int id, JsonElement row, Data data)
    {
        int[] proc = Ints(row.GetProperty("proc")), engaged = Ints(row.GetProperty("engaged"));
        int Or(int index, int fallback) => engaged[index] > 0 ? engaged[index] : fallback;
        var entries = row.GetProperty("spells").EnumerateArray().Select(e => Ints(e)).Select(e =>
        {
            MobSpell spell = data.Spells[e[0]];
            return new MobSpellEntry(spell, (MobSpellUse)e[1], e[2], e[3], e[4], e[5] switch { -1 => spell.Mana, -2 => 0, _ => e[5] }, e[6], e[7]);
        }).ToArray();
        return new MobSpellList(id, row.GetProperty("name").GetString() ?? "", proc.Length > 0 ? data.Spells[proc[0]] : null, proc.Length > 1 ? proc[1] : 0,
            Or(0, 100), Or(1, 25), engaged[2], Or(3, 750) / 1000f, Or(4, 2000) / 1000f, entries);
    }

    private static MobProfile ReadProfile(int id, JsonElement row, int at, Data data)
    {
        int listId = row[at + 5].GetInt32();
        var profile = new MobProfile
        {
            TypeId = id, Name = row[at].GetString() ?? "", Level = row[at + 1].GetInt32(),
            Source = row[at + 3].GetString() == "takp" ? MobClassSource.Takp : MobClassSource.ProjectEq,
            Class = EqClasses[row[at + 4].GetInt32() - 1],
            Spells = listId == 0 ? MobSpellList.None : data.Lists[Math.Abs(listId)], SpellsInferred = listId < 0,
        };
        if (profile.Source != MobClassSource.Takp) return profile;
        int[] stats = Ints(row[at + 7]), resists = Ints(row[at + 8]), combat = Ints(row[at + 9]);
        return profile with
        {
            ListedMana = row[at + 6].GetInt32(),
            Stats = StatOrder.Zip(stats).ToDictionary(p => p.First, p => p.Second),
            Resists = ResistOrder.Zip(resists).ToDictionary(p => p.First, p => p.Second),
            ListedAc = combat[0], ListedMinHit = combat[1], ListedMaxHit = combat[2],
            Specials = ReadSpecials(row[at + 10].GetString() ?? ""), Faction = row[at + 11].GetInt32(),
            BodyType = row[at + 12][0].GetInt32(), SeesInvisible = row[at + 12][1].GetInt32() != 0, SeesHiddenFromUndead = row[at + 12][2].GetInt32() != 0,
            Race = row[at + 12][3].GetInt32(),
        };
    }

    private static Dictionary<MobSpecial, int[]> ReadSpecials(string text)
    {
        var result = new Dictionary<MobSpecial, int[]>();
        foreach (string part in text.Split('^', StringSplitOptions.RemoveEmptyEntries))
        {
            int[] values = part.Split(',').Select(v => int.TryParse(v, out int n) ? n : 0).ToArray();
            if (values.Length < 2 || values[1] != 0) result[(MobSpecial)values[0]] = values.Skip((MobSpecial)values[0] == MobSpecial.FleesAt && values.Length == 2 ? 1 : 2).ToArray();
        }
        return result;
    }

    private static int[] Ints(JsonElement array) => array.EnumerateArray().Select(v => (int)v.GetDouble()).ToArray();
}
