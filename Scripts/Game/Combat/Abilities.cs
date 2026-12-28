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
    public string Id { get; internal set; } = "";
    public string Name { get; internal set; } = "";
    /// <summary>Normalized class name (WARRIOR, SHADOWKNIGHT, ...).</summary>
    public string ClassName { get; init; } = "";
    public int Level { get; init; } = 1;
    public AbilityKind Kind { get; internal set; }
    public AbilityTarget TargetType { get; internal set; } = AbilityTarget.Self;
    public float ManaCost { get; internal set; }
    public float CastTimeSeconds { get; init; }
    public float RecastSeconds { get; internal set; }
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
    /// <summary>Haste that adds to other spells, such as the bards' Warsong of the Vah Shir.</summary>
    public float ExtraHastePct { get; init; }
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
    /// <summary>How much of a death's debt a resurrection takes away.</summary>
    public int RestoresPercent { get; init; }
    /// <summary>EverQuest's own spell behind this ability. The numbers above then only sum it up, and it decides what happens.</summary>
    internal MobSpell? Spell { get; init; }
    private readonly System.Collections.Concurrent.ConcurrentDictionary<int, ActiveEffect> _lasting = new();
    /// <summary>What it leaves on a friend when someone of this level casts it. Only to look at, not to hand out.</summary>
    internal ActiveEffect LastingAt(int level) => _lasting.GetOrAdd(level, at => Spell == null ? CombatEngine.BuildEffect(this)
        : SpellEffects.Build(Spell, at, at, onPlayer: true, new Random(1)) ?? new ActiveEffect());
    /// <summary>What it heals or harms at once at a caster's level. Abilities that are no spells do not grow.</summary>
    internal float HealAt(int level) => Spell == null ? HealMin : ClassSpells.Direct(Spell, level).Healing;
    internal float DamageAt(int level) => Spell == null ? DamageMax : ClassSpells.Direct(Spell, level).Damage;
    /// <summary>True for hostile effects (debuffs, DoTs, control) placed on enemies.</summary>
    public bool IsDebuff { get; init; }

    /// <summary>Points of standing that a spell such as Alliance lends with the target's faction. A song's grow with the singer's level.</summary>
    public int GoodwillAt(int level) => Flags.Find(f => f.StartsWith("goodwill:", StringComparison.Ordinal)) is { } flag
        ? int.Parse(flag["goodwill:".Length..]) is var points && IsSong ? points + points * level : points : 0;
    public bool LendsGoodwill => GoodwillAt(1) > 0;
    public bool IsSong => Kind == AbilityKind.Song;
    /// <summary>It was bought with alternate advancement points. It costs no mana, never fizzles and trains nothing.</summary>
    internal bool IsAlternate => ClassName == AlternateAbilities.ClassName;
    public bool HasVendorScroll => Kind != AbilityKind.Instrument && !IsTracking && !IsAlternate;
    public bool IsTracking => SkillId == SkillDatabase.Track;
    public bool IsSpell => Kind == AbilityKind.Spell;
    public bool IsManaUser => ManaCost > 0f;
    public bool IsPetSummon => !string.IsNullOrWhiteSpace(PetTemplateId);
    public bool IsInstant => CastTimeSeconds <= 0.001f;
    /// <summary>The expansion that the ability came with.</summary>
    public int Era { get; init; }
    public bool IsOpen => Expansions.Has(Level > 50 ? Math.Max(Era, Expansions.Kunark) : Era);
    public bool IsAutoGranted => Level <= ClassicLeveling.AutoGrantMaxLevel;
    public bool HasFlag(string flag) => Flags.Any(f => string.Equals(f, flag, StringComparison.OrdinalIgnoreCase));
    public bool TargetsEnemy => TargetType is AbilityTarget.SingleEnemy or AbilityTarget.PBAE;
    public bool TargetsSelfOrGroup => TargetType is AbilityTarget.Self or AbilityTarget.Group or AbilityTarget.SingleAlly or AbilityTarget.Pet;
}

/// <summary>
/// Everything the classes can do. Spells and songs are EverQuest's own, from ClassSpells.json and ZoneLines.json. Skills
/// such as Kick, and the few spells that need more than numbers, are written out here.
/// </summary>
public static class AbilityDatabase
{
    private static readonly List<AbilityDef> _all = new();
    private static readonly Dictionary<string, AbilityDef> _byId = new(StringComparer.OrdinalIgnoreCase);

    static AbilityDatabase()
    {
        BuildWarrior();
        BuildPaladin();
        BuildRanger();
        BuildShadowKnight();
        BuildDruid();
        BuildMonk();
        BuildBard();
        BuildRogue();
        BuildBeastlord();
        BuildEnchanter();
        BuildTravel();
        BuildLifeAndDeath();
        BuildClassSpells();
        Tradeskills.Gathering.Register();
        AlternateAbilities.Register();
        foreach (AbilityDef ability in _all) _byId[ability.Id] = ability;
    }

    public static IReadOnlyList<AbilityDef> All => _all;
    public static AbilityDef? Get(string id) => !string.IsNullOrWhiteSpace(id) && _byId.TryGetValue(id.Trim(), out AbilityDef? def) ? def : AlternateAbilities.Ranked(id);
    /// <summary>The spell or song behind an active effect, if one is.</summary>
    public static AbilityDef? ForEffect(string effectId) => Get(effectId.StartsWith("song:", StringComparison.Ordinal) ? effectId[5..] : effectId);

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
            "BST" => "BEASTLORD",
            _ => key,
        };
    }

    public static IReadOnlyList<AbilityDef> ForClass(string className)
    {
        string wanted = NormalizeClass(className);
        return _all.Where(a => a.ClassName == wanted && a.IsOpen).OrderBy(a => a.Level).ThenBy(a => a.Kind).ThenBy(a => a.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>The character's own class, or every class while debug mode allows all abilities. The own class comes first.</summary>
    internal static IReadOnlyList<AbilityDef> For(CharacterState character)
    {
        var own = ForClass(character.Class).Concat(Tradeskills.Gathering.Available(character)).Concat(AlternateAbilities.Available(character)).ToList();
        return character.AllAbilities ? own.Concat(_all.Except(own)).ToList() : own;
    }

    public static IReadOnlyList<AbilityDef> ForClass(ClassId classId) => ForClass(classId.ToString());

    /// <summary>All class abilities the character should know automatically at this level (capped at level 20).</summary>
    public static IReadOnlyList<AbilityDef> GetAutoLearned(string className, int level)
    {
        int cap = Math.Clamp(level, 1, ClassicLeveling.AutoGrantMaxLevel);
        string wanted = NormalizeClass(className);
        return _all.Where(a => a.ClassName == wanted && a.IsOpen && a.Level <= cap && a.Kind != AbilityKind.Instrument)
            .OrderBy(a => a.Level).ThenBy(a => a.Id, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Guild-merchant spell/song scrolls above level 20 up to maxLevel (inclusive).</summary>
    public static IReadOnlyList<AbilityDef> GetVendorSpells(string className, int minLevelExclusive, int maxLevel)
    {
        string wanted = NormalizeClass(className);
        int min = Math.Max(minLevelExclusive, ClassicLeveling.AutoGrantMaxLevel);
        return _all.Where(a => a.ClassName == wanted && a.IsOpen && a.Level > min && a.Level <= maxLevel && a.HasVendorScroll)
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
                Id = id, Name = spell.Name, ClassName = spell.Class, Level = spell.Level, Era = spell.Era, Kind = AbilityKind.Spell,
                TargetType = spell.Group ? AbilityTarget.Group : AbilityTarget.Self, ManaCost = spell.Mana, CastTimeSeconds = spell.Cast,
                RecastSeconds = spell.Recast, School = MagicSchool.Alteration, SkillId = nameof(MagicSchool.Alteration), Flags = ["travel"],
                Destination = spell.At?.From(0, 0, 0, 0),
                Description = spell.At == null ? "Takes you to your home." : $"Takes you to {ZoneExits.NameOf(spell.At.To)}.",
            });
        }
    }

    /// <summary>Bind Affinity and the resurrections. Sources: docs/reference/experience-and-death.md.</summary>
    private static void BuildLifeAndDeath()
    {
        void Alteration(string cls, string name, int level, float mana, float recast, string flag, string description, int restores = 0, float cast = 6f, int era = 0) => Add(new AbilityDef
        {
            Id = cls.ToLowerInvariant() + "_" + name.ToLowerInvariant().Replace(' ', '_'), Name = name, ClassName = cls, Level = level, Era = era, Kind = AbilityKind.Spell,
            TargetType = AbilityTarget.Self, ManaCost = mana, CastTimeSeconds = cast, RecastSeconds = recast, School = MagicSchool.Alteration,
            SkillId = nameof(MagicSchool.Alteration), Flags = [flag], RestoresPercent = restores, Description = description,
        });
        foreach (string cls in new[] { "CLERIC", "DRUID", "SHAMAN", "NECROMANCER", "WIZARD", "MAGICIAN", "ENCHANTER" })
            Alteration(cls, "Bind Affinity", cls is "CLERIC" or "DRUID" or "SHAMAN" ? 14 : 12, 100, 12, "bind", "Makes this place your home. Gate and death bring you here.");
        Alteration("CLERIC", "Revive", 29, 300, 20, "resurrect", "Calls the dead back to their corpse. Their debt stays.");
        Alteration("CLERIC", "Resuscitate", 39, 500, 20, "resurrect", "Calls the dead back to their corpse and takes away half the debt of that death.", 50);
        Alteration("CLERIC", "Resurrection", 49, 700, 20, "resurrect", "Calls the dead back to their corpse and takes away 90% of the debt of that death.", 90);
        // Kunark and Luclin, see tools/spell-eras.cjs.
        Alteration("CLERIC", "Reviviscence", 56, 600, 15, "resurrect", "Calls the dead back to their corpse and takes away 96% of the debt of that death.", 96, cast: 7f, era: Expansions.Kunark);
        Alteration("NECROMANCER", "Convergence", 53, 700, 20, "resurrect", "Calls the dead back to their corpse and takes away 93% of the debt of that death.", 93, era: Expansions.Kunark);
        Alteration("PALADIN", "Revive", 39, 300, 20, "resurrect", "Calls the dead back to their corpse. Their debt stays.");
        Alteration("PALADIN", "Resurrection", 59, 700, 20, "resurrect", "Calls the dead back to their corpse and takes away 90% of the debt of that death.", 90, era: Expansions.Kunark);
        foreach (var (name, cleric, paladin, mana, restores) in new[] { ("Reanimation", 14, 22, 150, 0), ("Reconstitution", 19, 30, 200, 10), ("Reparation", 24, 35, 250, 20), ("Renewal", 34, 49, 400, 50), ("Restoration", 44, 55, 600, 75) })
            foreach (var (cls, level) in new[] { ("CLERIC", cleric), ("PALADIN", paladin) })
                Alteration(cls, name, level, mana, 20, "resurrect", "Calls the dead back to their corpse" + (restores == 0 ? ". Their debt stays." : $" and takes away {restores}% of the debt of that death."), restores, era: Expansions.Luclin);
    }

    /// <summary>EverQuest's own spells, wherever a class has nothing of that name yet.</summary>
    private static void BuildClassSpells()
    {
        var have = _all.Select(a => a.ClassName + " " + ClassSpells.Plain(a.Name)).ToHashSet();
        var ids = _all.Select(a => a.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        // The lowest level first, where two spells of a class share a name.
        foreach (ClassSpells.Row row in ClassSpells.All.OrderBy(r => r.Classes.Values.DefaultIfEmpty().Min()))
            foreach (var (className, level) in row.Classes)
                if (have.Add(className + " " + ClassSpells.Plain(row.Spell.Name))) Add(ClassSpells.Ability(row, className, level, ids.Contains));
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

    private static void BuildPaladin()
    {
        Ability("PALADIN", "paladin_lay_on_hands", "Lay on Hands", 1, AbilityTarget.Self, "Alteration", "A holy touch that restores a large amount of health. Long reuse timer.", recast: 300f, healMin: 50f, healMax: 50f);
        Ability("PALADIN", "paladin_taunt", "Taunt", 1, AbilityTarget.SingleEnemy, "Taunt", "Try to make the enemy attack you.", recast: 6f, flags: "taunt");
        Ability("PALADIN", "paladin_bash", "Bash", 6, AbilityTarget.SingleEnemy, "Bash", "Bash with a shield; can briefly stun.", recast: 12f, dmgMin: 2f, dmgMax: 7f, duration: 2f, flags: "stun");
    }

    private static void BuildRanger()
    {
        Ability("RANGER", "ranger_taunt", "Taunt", 1, AbilityTarget.SingleEnemy, "Taunt", "Try to make the enemy attack you.", recast: 6f, flags: "taunt");
        Ability("RANGER", "ranger_kick", "Kick", 1, AbilityTarget.SingleEnemy, "Kick", "A basic kick.", recast: 8f, dmgMin: 1f, dmgMax: 4f);
        Ability("RANGER", "ranger_track", "Track", 1, AbilityTarget.Self, SkillDatabase.Track, "Look for the tracks of nearby creatures. Opens the map.", recast: 5f);
    }

    private static void BuildShadowKnight()
    {
        Ability("SHADOWKNIGHT", "shadowknight_harm_touch", "Harm Touch", 1, AbilityTarget.SingleEnemy, "Alteration", "A dark touch that deals heavy direct damage. Long reuse timer.", recast: 300f, dmgMin: 30f, dmgMax: 30f);
        Ability("SHADOWKNIGHT", "shadowknight_taunt", "Taunt", 1, AbilityTarget.SingleEnemy, "Taunt", "Try to make the enemy attack you.", recast: 6f, flags: "taunt");
        Ability("SHADOWKNIGHT", "shadowknight_bash", "Bash", 6, AbilityTarget.SingleEnemy, "Bash", "Bash with a shield; can briefly stun.", recast: 12f, dmgMin: 2f, dmgMax: 7f, duration: 2f, flags: "stun");
    }

    private static void BuildDruid()
    {
        Ability("DRUID", "druid_track", "Track", 1, AbilityTarget.Self, SkillDatabase.Track, "Look for the tracks of nearby creatures. Opens the map.", recast: 5f);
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
        Ability("BARD", "bard_track", "Track", 1, AbilityTarget.Self, SkillDatabase.Track, "Look for the tracks of nearby creatures. Opens the map.", recast: 5f);
        Ability("BARD", "bard_melody", "Melody", 1, AbilityTarget.Self, "Singing", "Start or stop the melody loop (utility, no mana).", recast: 1f);
        Song("bard_cindas_carillon", "Cinda's Charismatic Carillon", 11, BardInstrument.Wind, AbilityTarget.SingleAlly, "Raises your standing with the faction of a friend or enemy you target, more at higher levels.", flags: "goodwill:10");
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

    /// <summary>Their spells all come from EverQuest's list, with Luclin.</summary>
    private static void BuildBeastlord()
    {
        Ability("BEASTLORD", "beastlord_kick", "Kick", 5, AbilityTarget.SingleEnemy, "Kick", "A basic kick.", recast: 8f, dmgMin: 1f, dmgMax: 4f);
    }

    private static void BuildEnchanter()
    {
        Spell("ENCHANTER", "enchanter_alliance", "Alliance", 8, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Your standing with the target's faction is 100 better until you cast this on another faction or leave the zone.", 35f, 3.5f, recast: 2.5f, flags: "goodwill:100");
        Spell("ENCHANTER", "enchanter_benevolence", "Benevolence", 20, MagicSchool.Alteration, AbilityTarget.SingleAlly, "Your standing with the target's faction is 200 better until you cast this on another faction or leave the zone.", 50f, 4f, recast: 3.5f, flags: "goodwill:200");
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
        Tradeskills.Gathering.Learn(character, learned);
        // Nobody sells tracking, so Bards learn it with the level too.
        foreach (AbilityDef ability in AbilityDatabase.All)
            if (ability.IsTracking && ability.Level <= character.Level && ability.ClassName == AbilityDatabase.NormalizeClass(character.Class.ToString())
                && !character.HasLearned(ability.Id) && character.LearnAbility(ability.Id, "auto")) learned.Add(ability.Id);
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
