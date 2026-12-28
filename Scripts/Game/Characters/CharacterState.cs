using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;

namespace CampCheck.Game.Characters;

/// <summary>One source of an attribute modifier, used by the character-sheet tooltips.</summary>
public sealed class StatModifier
{
    public string Source { get; init; } = "";
    public ModifierSourceType SourceType { get; init; }
    public int Amount { get; init; }
}

/// <summary>
/// A buff, debuff, or other timed effect. Combat and spell systems add these; they show up in stat
/// tooltips and expire when TickEffects runs.
/// </summary>
public sealed class ActiveEffect
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Source { get; set; } = "";
    public bool IsDebuff { get; set; }
    /// <summary>Seconds. Zero or less means permanent until removed.</summary>
    public float DurationSeconds { get; set; }
    public float RemainingSeconds { get; set; }
    public Dictionary<StatId, int> StatModifiers { get; set; } = new();
    public Dictionary<string, int> ResistModifiers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public int AcModifier { get; set; }
    public int HpPerTick { get; set; }
    public int ManaPerTick { get; set; }
    public int EndurancePerTick { get; set; }
    public float RunSpeedPct { get; set; }
    public float HastePct { get; set; }
    /// <summary>Haste that adds to the best of the ordinary kind.</summary>
    public float ExtraHastePct { get; set; }
    public float SlowPct { get; set; }
    /// <summary>The slow also reduces how fast the target moves, not only how fast it attacks.</summary>
    public bool IsSnare { get; set; }
    public bool IsRoot { get; set; }
    public bool IsMez { get; set; }
    public bool IsStun { get; set; }
    public bool IsSilence { get; set; }
    public bool IsCharm { get; set; }
    public bool IsFear { get; set; }
    public bool IsLull { get; set; }
    /// <summary>The player cannot see while blind.</summary>
    public bool IsBlind { get; set; }
    /// <summary>Damage dealt to whoever lands a melee hit on the wearer.</summary>
    public int DamageShield { get; set; }
    /// <summary>Melee damage this still soaks up before it breaks.</summary>
    public int Rune { get; set; }
    public int AttackModifier { get; set; }
    /// <summary>Extra maximum health.</summary>
    public int MaxHpModifier { get; set; }
    public int MaxManaModifier { get; set; }
    /// <summary>The spell that the main weapon sometimes casts while this lasts, or 0.</summary>
    public int ProcSpell { get; set; }
    public string IconGlyph { get; set; } = "*";
    /// <summary>The creature whose spell this is, when it fights another creature.</summary>
    public string? FromCreature { get; set; }
    /// <summary>Creatures that cannot see the invisible do not attack on sight.</summary>
    public bool IsInvisible { get; set; }
    public bool HidesFromUndead { get; set; }
    /// <summary>Nothing hurts the character, who cannot attack or cast either.</summary>
    public bool IsInvulnerable { get; set; }
    public bool IsLevitating { get; set; }
    public bool SeesInvisible { get; set; }
    /// <summary>Animals do not notice the character.</summary>
    public bool HidesFromAnimals { get; set; }
    /// <summary>How well the character sees in the dark while this lasts.</summary>
    public NightSight NightSight { get; set; }
    /// <summary>Damage from spells this still soaks up before it breaks.</summary>
    public int SpellRune { get; set; }
    public int CurseCounters { get; set; }
    /// <summary>Extra damage of arrows, in percent.</summary>
    public int ArcheryPct { get; set; }
    /// <summary>Extra casting skill against fizzles.</summary>
    public int CastingSkill { get; set; }
    /// <summary>How much more creatures mind what the character does, in percent.</summary>
    public int HatePct { get; set; }
    /// <summary>Tenths that songs without an instrument gain.</summary>
    public int SingingSkill { get; set; }
    /// <summary>The screech of an owlbear does nothing.</summary>
    public bool StopsScreech { get; set; }
    /// <summary>Every weapon counts as magic.</summary>
    public bool HasMagicHands { get; set; }
    /// <summary>Damage the creature does to itself with every hit.</summary>
    public int RecoilDamage { get; set; }
    /// <summary>What each tick adds to the damage of the next.</summary>
    public int HpPerTickGrowth { get; set; }
    /// <summary>The spell whose limits and percentages help the character's other spells, or 0.</summary>
    public int FocusSpell { get; set; }
    /// <summary>What brings the character back from the edge of death: 1 for a little health, 2 for a lot.</summary>
    public int DeathSave { get; set; }
    /// <summary>The percentage healed when the first try to save its bearer fails and a second one does not. Zero without a second try.</summary>
    public int SecondSave { get; set; }
    /// <summary>An illusion that stays when its bearer goes to another zone.</summary>
    public bool OutlastsZoning { get; set; }
    /// <summary>The character looks through other eyes than their own.</summary>
    public bool SharesSight { get; set; }
    public bool BreathesWater { get; set; }
    /// <summary>The character needs no food or drink.</summary>
    public bool IsNourished { get; set; }
    /// <summary>EverQuest's number of the race the character looks like, or 0.</summary>
    public int IllusionRace { get; set; }
    /// <summary>The spell that called the mount under the character, or 0.</summary>
    public int MountSpell { get; set; }
    public int ZoomPercent { get; set; }
    public int PoisonCounters { get; set; }
    public int DiseaseCounters { get; set; }
    /// <summary>The snare holds back the feet and leaves attacks as fast as they were.</summary>
    public bool OnlySlowsFeet { get; set; }
    /// <summary>For roots: the level of their caster, what resists them, and how many percent better than others they stand up to damage.</summary>
    public int RootLevel { get; set; }
    public ResistType RootResist { get; set; }
    public int RootAdjust { get; set; }
    public int RootHold { get; set; }
    /// <summary>Nothing frightens the character.</summary>
    public bool IsFearless { get; set; }
    /// <summary>What the owner of this pet says comes from the pet.</summary>
    public bool LendsVoice { get; set; }
    /// <summary>A familiar walks along with the character.</summary>
    public bool CallsFamiliar { get; set; }
    /// <summary>Slot, kind and strength of everything another spell could compete with, see SpellStacking.</summary>
    public int[][] Lines { get; set; } = [];
    /// <summary>Whose spell it is, when it works on a mob.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal Combat.CombatEngine? Caster { get; set; }

    public bool IsPermanent => DurationSeconds <= 0f;
    internal const string WornPrefix = "worn:";
    /// <summary>It comes from an item and lasts as long as the item is worn.</summary>
    public bool IsWorn => Id.StartsWith(WornPrefix, StringComparison.Ordinal);

    public ActiveEffect Clone() => new()
    {
        Id = Id,
        Name = Name,
        Source = Source,
        FromCreature = FromCreature,
        IsDebuff = IsDebuff,
        DurationSeconds = DurationSeconds,
        RemainingSeconds = RemainingSeconds,
        StatModifiers = new Dictionary<StatId, int>(StatModifiers),
        ResistModifiers = new Dictionary<string, int>(ResistModifiers, StringComparer.OrdinalIgnoreCase),
        AcModifier = AcModifier,
        HpPerTick = HpPerTick,
        ManaPerTick = ManaPerTick,
        EndurancePerTick = EndurancePerTick,
        RunSpeedPct = RunSpeedPct,
        HastePct = HastePct,
        ExtraHastePct = ExtraHastePct,
        SlowPct = SlowPct,
        IsSnare = IsSnare,
        IsRoot = IsRoot,
        IsMez = IsMez,
        IsStun = IsStun,
        IsSilence = IsSilence,
        IsCharm = IsCharm,
        IsFear = IsFear,
        IsLull = IsLull,
        IsBlind = IsBlind,
        DamageShield = DamageShield,
        Rune = Rune,
        AttackModifier = AttackModifier,
        MaxHpModifier = MaxHpModifier,
        MaxManaModifier = MaxManaModifier,
        ProcSpell = ProcSpell,
        IconGlyph = IconGlyph,
        IsInvisible = IsInvisible,
        HidesFromUndead = HidesFromUndead,
        IsInvulnerable = IsInvulnerable,
        IsLevitating = IsLevitating,
        SeesInvisible = SeesInvisible,
        HidesFromAnimals = HidesFromAnimals,
        NightSight = NightSight,
        SpellRune = SpellRune,
        CurseCounters = CurseCounters,
        ArcheryPct = ArcheryPct,
        CastingSkill = CastingSkill,
        HatePct = HatePct,
        SingingSkill = SingingSkill,
        HasMagicHands = HasMagicHands,
        RecoilDamage = RecoilDamage,
        HpPerTickGrowth = HpPerTickGrowth,
        FocusSpell = FocusSpell,
        DeathSave = DeathSave,
        SecondSave = SecondSave,
        OutlastsZoning = OutlastsZoning,
        SharesSight = SharesSight,
        BreathesWater = BreathesWater,
        IsNourished = IsNourished,
        IllusionRace = IllusionRace,
        MountSpell = MountSpell,
        ZoomPercent = ZoomPercent,
        PoisonCounters = PoisonCounters,
        DiseaseCounters = DiseaseCounters,
        OnlySlowsFeet = OnlySlowsFeet,
        RootLevel = RootLevel,
        RootResist = RootResist,
        RootAdjust = RootAdjust,
        RootHold = RootHold,
        IsFearless = IsFearless,
        LendsVoice = LendsVoice,
        StopsScreech = StopsScreech,
        CallsFamiliar = CallsFamiliar,
        Lines = Lines,
    };
}

public sealed class StatLineModifier
{
    public string Source { get; init; } = "";
    public float Amount { get; init; }
    public ModifierSourceType SourceType { get; init; }

    public bool IsBuff => SourceType == ModifierSourceType.Buff;
    public bool IsDebuff => SourceType == ModifierSourceType.Debuff;
    public string Kind => SourceType switch
    {
        ModifierSourceType.Equipment => "Equipment",
        ModifierSourceType.Buff => "Buff",
        ModifierSourceType.Debuff => "Debuff",
        ModifierSourceType.BonusPoint => "Creation bonus",
        ModifierSourceType.ClassAdjustment => "Class",
        ModifierSourceType.Base => "Base",
        _ => "Other",
    };
    public string Text => $"{Amount.ToString("+#;-#;0", CultureInfo.InvariantCulture)}  {Source} ({Kind})";
}

public sealed class AttributeLine
{
    public string Key { get; init; } = "";
    public string Label { get; init; } = "";
    public string Value { get; init; } = "";
    public string BaseValue { get; init; } = "";
    public bool IsModified { get; init; }
    public IReadOnlyList<StatLineModifier> Modifiers { get; init; } = Array.Empty<StatLineModifier>();
    public string Note { get; init; } = "";

    public string Tooltip
    {
        get
        {
            var lines = new List<string> { $"{Label}: {Value}   (base {BaseValue})" };
            if (Modifiers.Count == 0)
            {
                lines.Add("  No equipment or effect modifiers.");
            }
            else
            {
                lines.Add("Modifiers:");
                foreach (StatLineModifier mod in Modifiers) lines.Add("  " + mod.Text);
            }
            if (!string.IsNullOrWhiteSpace(Note)) lines.Add(Note);
            return string.Join("\n", lines);
        }
    }
}

/// <summary>
/// Runtime state of one classic character: identity, level/XP, attributes and their modifier sources,
/// equipment, active buffs/debuffs, learned abilities, and skills. Combat and quest systems call into this;
/// UI reads it for the character sheet and HUD.
/// </summary>
public sealed class CharacterState
{
    public static int MaxLevel => ClassicLeveling.MaxLevel;
    public const int AutoGrantMaxLevel = ClassicLeveling.AutoGrantMaxLevel;
    public const float BaseRunSpeedMetersPerSecond = 5.6f;
    public const float EffectTickSeconds = 6f;
    public const int MaxSkillValue = 255;

    private readonly Dictionary<StatId, int> _creationBonus;
    private readonly Dictionary<EquipSlot, string> _equipped = new();
    // Only stacks of two or more, such as arrows.
    private readonly Dictionary<EquipSlot, int> _equippedCounts = new();
    private readonly Dictionary<EquipSlot, int> _equippedUsed = new();
    private readonly List<ActiveEffect> _effects = new();
    private readonly Dictionary<string, int> _skills = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _knownAbilities = new();
    private readonly Dictionary<string, string> _abilitySources = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _activeQuests = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _completedQuests = new(StringComparer.OrdinalIgnoreCase);

    // Guarded against programs that change a game's memory.
    private Guarded _guardedLevel, _guardedExperience, _guardedHp, _guardedMana, _guardedEndurance;
    private int _level { get => (int)_guardedLevel.Get("Level"); set => _guardedLevel.Set(value); }
    private long _experience { get => _guardedExperience.Get("Experience"); set => _guardedExperience.Set(value); }
    private int _hp { get => (int)_guardedHp.Get("Health"); set => _guardedHp.Set(value); }
    private int _mana { get => (int)_guardedMana.Get("Mana"); set => _guardedMana.Set(value); }
    private int _endurance { get => (int)_guardedEndurance.Get("Endurance"); set => _guardedEndurance.Set(value); }
    /// <summary>For the checks: writes over a value as a memory editor does.</summary>
    internal void WriteOverForTest(int level, int hp) { _guardedLevel.WriteOver(level); _guardedHp.WriteOver(hp); }
    private int _maxHp;
    private int _maxMana;
    private int _maxEndurance;
    private int _armorClass;
    private int _attackPower;
    private float _hastePct;
    private float _effectTickAccum;
    internal float EffectTimer => _effectTickAccum;

    /// <summary>Alternate advancement: points, what they bought and what that adds.</summary>
    public AlternateAdvancement Alternate { get; }

    public CharacterDraft Draft { get; }
    public string Name { get; }
    public RaceId Race { get; }
    public ClassId Class { get; }
    public GenderId Gender { get; }
    public int FaceIndex { get; }
    public DeityId Deity { get; }

    public RaceDef RaceDef => ClassicCharacterData.GetRace(Race);
    public ClassDef ClassDef => ClassicCharacterData.GetClass(Class);
    public DeityDef DeityDef => ClassicCharacterData.GetDeity(Deity);
    public string RaceName => RaceDef.Name;
    public string ClassName => ClassDef.Name;
    public string GenderName => Gender.ToString();
    public string DeityName => DeityDef.Name;

    public int Level => _level;
    public long Experience => _experience;
    public long ExperienceIntoLevel => Math.Max(0, _experience - ClassicLeveling.XpAtStartOfLevel(Race, Class, _level));
    public long ExperienceSpanForLevel => Math.Max(1, ClassicLeveling.TotalXpAtEndOfLevel(Race, Class, _level) - ClassicLeveling.XpAtStartOfLevel(Race, Class, _level));
    /// <summary>XP still needed to reach the next level (0 at max level).</summary>
    public long ExperienceForNextLevel => _level >= MaxLevel ? 0 : Math.Max(0, ClassicLeveling.TotalXpAtEndOfLevel(Race, Class, _level) - _experience);
    public long LastLevelExperienceTotal => ClassicLeveling.TotalXpAtEndOfLevel(Race, Class, _level);

    public int Hp => Math.Max(0, _hp);
    /// <summary>Health with the points below zero, which <see cref="Hp"/> leaves out. The dead have one less than the last of them.</summary>
    internal int TrueHp => _hp;
    /// <summary>The lowest health with which a character still lives.</summary>
    internal const int LeastHp = -10;
    private const int DeadHp = LeastHp - 1;
    public int Mana => _mana;
    public int Endurance => _endurance;
    public int MaxHp => _maxHp;
    public int MaxMana => _maxMana;
    public int MaxEndurance => _maxEndurance;
    public int ArmorClass => _armorClass;
    public int AttackPower => _attackPower;
    /// <summary>Attack from worn items and spells, without strength and level.</summary>
    internal int AttackBonus => EquipmentStatTotal("ATK") + _effects.Sum(e => e.AttackModifier);
    public float HastePct => _hastePct;
    internal bool DebugUnkillable { get; set; }
    public bool IsAlive => _hp > DeadHp;
    /// <summary>Alive, but without health: lies on the ground and can do nothing.</summary>
    public bool IsUnconscious => IsAlive && _hp <= 0;

    public IReadOnlyDictionary<EquipSlot, string> EquippedItemIds => _equipped;

    /// <summary>The player wears the helmet without showing it, to themselves or anybody else. Nothing but the look changes.</summary>
    public bool HidesHelmet { get; private set; }

    internal void HideHelmet(bool hide)
    {
        if (HidesHelmet == hide) return;
        HidesHelmet = hide;
        EquipmentChanged?.Invoke();
        NotifyChanged();
    }

    /// <summary>What shows in a slot. Everything that draws a character or tells others about their gear asks this.</summary>
    internal ItemDef? ShownItem(EquipSlot slot) => HidesHelmet && slot == EquipSlot.Head ? null : GetEquippedItem(slot);

    /// <summary>The same person with nothing on, for a shape that shows none of it.</summary>
    internal CharacterState Undressed()
    {
        var bare = new CharacterState(Draft);
        bare._equipped.Clear();
        return bare;
    }
    internal IReadOnlyDictionary<EquipSlot, int> EquippedCounts => _equippedCounts;
    internal IReadOnlyDictionary<EquipSlot, int> SpentCharges => _equippedUsed;
    public IReadOnlyList<ActiveEffect> ActiveEffects => _effects;
    public IReadOnlyList<string> KnownAbilityIds => _knownAbilities;
    public IReadOnlyDictionary<string, string> KnownAbilitySources => _abilitySources;
    public IReadOnlyDictionary<string, int> Skills => _skills;
    /// <summary>Skills set with the debug buttons. The character's own values wait in OwnSkills.</summary>
    internal IReadOnlyDictionary<string, int> DebugSkills => _debugSkills;
    private readonly Dictionary<string, int> _debugSkills = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> _ownSkills = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>The skills as they are without the debug buttons, for the save.</summary>
    internal Dictionary<string, int> OwnSkills()
    {
        var own = new Dictionary<string, int>(_skills);
        foreach (var (id, value) in _ownSkills)
            if (value < 0) own.Remove(id);
            else own[id] = value;
        return own;
    }

    internal void SetDebugSkill(string skillId, int value)
    {
        // Below zero for a skill that was never learned.
        _ownSkills.TryAdd(skillId, _skills.GetValueOrDefault(skillId, LearnsByDoing ? -1 : 0));
        SetSkill(skillId, value);
        _debugSkills[skillId] = GetSkill(skillId);
    }

    /// <summary>Takes the debug values back, of one skill or of all.</summary>
    internal void ResetDebugSkills(string? only = null)
    {
        foreach (string id in _ownSkills.Keys.Where(k => only == null || k.Equals(only, StringComparison.OrdinalIgnoreCase)).ToArray())
        {
            if (_ownSkills[id] < 0) _skills.Remove(id);
            else _skills[id] = _ownSkills[id];
            _ownSkills.Remove(id);
            _debugSkills.Remove(id);
        }
    }
    public IReadOnlyCollection<string> ActiveQuestIds => _activeQuests;
    public IReadOnlyCollection<string> CompletedQuestIds => _completedQuests;

    public bool IsRooted => _effects.Any(e => e.IsRoot);
    public bool IsMezzed => _effects.Any(e => e.IsMez);
    public bool IsStunned => IsUnconscious || _effects.Any(e => e.IsStun);
    public bool IsSilenced => _effects.Any(e => e.IsSilence);
    public bool IsCharmed => _effects.Any(e => e.IsCharm);
    public bool IsFeared => _effects.Any(e => e.IsFear);
    public bool IsBlind => _effects.Any(e => e.IsBlind);
    public bool IsInvisible => _effects.Any(e => e.IsInvisible);
    public bool HidesFromUndead => _effects.Any(e => e.HidesFromUndead);
    public bool IsInvulnerable => _effects.Any(e => e.IsInvulnerable);
    public bool IsLevitating => _effects.Any(e => e.IsLevitating);
    public bool SeesInvisible => _effects.Any(e => e.SeesInvisible);
    public bool HidesFromAnimals => _effects.Any(e => e.HidesFromAnimals);
    /// <summary>The best of what the character's race, an illusion and all spells and items give.</summary>
    public NightSight NightSight
    {
        get
        {
            var best = ClassicCharacterData.SightOf(Race);
            if (FactionBook.RaceOf(IllusionRace) is { } shown && ClassicCharacterData.SightOf(shown) is var borrowed && borrowed > best) best = borrowed;
            foreach (var effect in _effects) if (effect.NightSight > best) best = effect.NightSight;
            return best;
        }
    }
    /// <summary>Extra damage of arrows from spells, in percent.</summary>
    public int ArcheryPct => _effects.Sum(e => e.ArcheryPct);
    public int CastingSkillBonus => _effects.Sum(e => e.CastingSkill);
    public int HatePct => _effects.Sum(e => e.HatePct);
    public int SingingSkill => _effects.Sum(e => e.SingingSkill);
    public bool HasMagicHands => _effects.Any(e => e.HasMagicHands);
    /// <summary>Illusions do not come along to another zone, except those of Permanent Illusion.</summary>
    internal static bool StaysBehind(ActiveEffect e) => e.IllusionRace != 0 && !e.IsWorn && !e.OutlastsZoning;
    public bool SharesSight => _effects.Any(e => e.SharesSight);
    public int IllusionRace => _effects.LastOrDefault(e => e.IllusionRace != 0)?.IllusionRace ?? 0;
    /// <summary>What the character rides, or null.</summary>
    internal MountDef? Mount => _effects.Find(e => e.MountSpell != 0) is { } riding ? Mounts.Get(riding.MountSpell) : null;
    public int ZoomPercent => _effects.Select(e => e.ZoomPercent).DefaultIfEmpty().Max();
    /// <summary>Held by an effect that leaves no control over the character.</summary>
    public bool IsHelpless => IsUnconscious || _effects.Any(e => e.IsStun || e.IsMez || e.IsFear || e.IsCharm);

    /// <summary>Fired whenever level changes (XP or debug), with the new level. Use this to sync granted abilities.</summary>
    public event Action<int>? LevelChanged;
    /// <summary>Fired when the level goes up, with the new level.</summary>
    public event Action<int>? LeveledUp;
    /// <summary>Fired when HP/Mana/equipment/effects/skills change; UI can listen to refresh.</summary>
    public event Action? Changed;
    public event Action? Died;

    public CharacterState(CharacterDraft draft)
    {
        CharacterCreationRules.ValidateOrThrow(draft);
        Alternate = new AlternateAdvancement(this);
        Inventory = new();
        Draft = draft.Clone();
        Name = draft.Name.Trim();
        Race = draft.Race;
        Class = draft.Class;
        Gender = draft.Gender;
        FaceIndex = draft.FaceIndex;
        Deity = draft.Deity;
        _creationBonus = new Dictionary<StatId, int>();
        foreach (KeyValuePair<StatId, int> kv in draft.BonusPoints)
            if (kv.Value > 0) _creationBonus[kv.Key] = kv.Value;

        _level = 1;
        _experience = 0;
        Recalculate();
        RestoreAllInternal();
    }

    internal void RestoreSave(CharacterSave save)
    {
        _level = save.Level;
        _experience = Math.Max(0, save.Xp);
        ExperienceDebt = Math.Max(0, save.XpDebt ?? 0);
        HidesHelmet = save.HidesHelmet;
        Inventory=save.Pack??new();
        Vault = (save.Bank ?? new()).Settle();
        if(save.Pack==null) foreach(var id in save.Bag) Inventory.Keep(id);
        _equipped.Clear();
        _equippedCounts.Clear();
        _equippedUsed.Clear();
        var moved = new List<ItemDef>();
        foreach (var (slot,id) in save.Gear)
        {
            if (ItemDatabase.Get(id) is not { } item) continue;
            if (item.Fits(slot)) Wear(item, slot, save.GearCounts?.GetValueOrDefault(slot) ?? 1, save.GearUsed?.GetValueOrDefault(slot) ?? 0);
            else moved.Add(item);
        }
        // Bows and off-hand instruments were main-hand items in older saves.
        foreach (ItemDef item in moved)
        {
            if (OpenSlot(item) is { } open) Wear(item, open, 1);
            else Inventory.Keep(item.Id);
        }
        _skills.Clear();
        _ownSkills.Clear();
        _debugSkills.Clear();
        foreach (var pair in save.Skills) _skills[pair.Key] = pair.Value;
        // Characters from before there was swimming to learn.
        if (!_skills.ContainsKey(SkillDatabase.Swimming)) _skills[SkillDatabase.Swimming] = SkillDatabase.StartingSwimming(Race);
        if (save.DebugEnabled && save.DebugSkills != null)
            foreach (var (id, value) in save.DebugSkills) SetDebugSkill(id, value);
        _knownAbilities.Clear();
        _abilitySources.Clear();
        foreach (var (id,source) in save.Abilities)
        {
            if (Combat.AbilityDatabase.IsRetired(id)) continue;
            _knownAbilities.Add(id);
            _abilitySources[id] = source;
        }
        RestoreLanguages(save.Languages);
        Tongue = save.Tongue is { } tongue && Speaks(tongue) > 0 ? tongue : Languages.Common;
        if (LearnsByDoing)
        {
            if (save.PracticePoints is { } points) (PracticePoints, PracticedLevel) = (Math.Max(0, points), save.PracticedLevel ?? Level);
            else Training.KeepOldWays(this);
            Training.Begin(this);
        }
        Alternate.Restore(save.Alternate);
        _activeQuests.UnionWith(save.Quests.Keys);
        _completedQuests.UnionWith(save.Completed);
        _effects.Clear();
        _effects.AddRange(save.Effects.Select(e=>e.Clone()));
        _effectTickAccum = save.EffectTimer;
        Appetite.Restore(save.Food, save.Drink);
        SyncWornEffects();
        Recalculate();
        _hp = save.Hp <= 0 ? _maxHp : Math.Min(save.Hp,_maxHp);
        _mana = Math.Clamp(save.Mana,0,_maxMana);
        _endurance = Math.Clamp(save.Endurance,0,_maxEndurance);
        EquipmentChanged?.Invoke();
        NotifyChanged();
    }

    public void NotifyChanged() => Changed?.Invoke();

    /// <summary>Another rank was bought or taken back.</summary>
    internal void AlternateChanged()
    {
        Recalculate();
        NotifyChanged();
    }

    // ----------------------------------------------------------------- attributes and modifiers

    public int GetRacialBaseStat(StatId stat)
        => RaceDef.BaseStats.TryGetValue(stat, out int value) ? value : 75;

    public int GetClassAdjustment(StatId stat)
        => ClassDef.StatAdjustments.TryGetValue(stat, out int value) ? value : 0;

    public int GetCreationBonus(StatId stat)
        => _creationBonus.TryGetValue(stat, out int value) ? value : 0;

    /// <summary>Race base + class adjustment + the creation bonus points, before equipment and effects.</summary>
    public int GetBaseStat(StatId stat) => GetRacialBaseStat(stat) + GetClassAdjustment(stat) + GetCreationBonus(stat);

    /// <summary>Every modifier that makes up the attribute, including racial base and class adjustment.</summary>
    public IReadOnlyList<StatModifier> GetStatModifiers(StatId stat)
    {
        var mods = new List<StatModifier>
        {
            new() { Source = $"{RaceName} racial base", SourceType = ModifierSourceType.Base, Amount = GetRacialBaseStat(stat) },
        };
        int adj = GetClassAdjustment(stat);
        if (adj != 0)
            mods.Add(new StatModifier { Source = $"{ClassName} class adjustment", SourceType = ModifierSourceType.ClassAdjustment, Amount = adj });
        int bonus = GetCreationBonus(stat);
        if (bonus != 0)
            mods.Add(new StatModifier { Source = "Creation bonus", SourceType = ModifierSourceType.BonusPoint, Amount = bonus });

        int learned = Alternate.Value(StatEffect(stat));
        if (learned != 0) mods.Add(new StatModifier { Source = "Alternate advancement", SourceType = ModifierSourceType.Other, Amount = learned });

        foreach (ItemDef item in EquippedItems())
        {
            int amount = StatFrom(item, StatIds.Code(stat));
            if (amount != 0)
                mods.Add(new StatModifier { Source = item.Name + " (equipment)", SourceType = ModifierSourceType.Equipment, Amount = amount });
        }
        foreach (ItemDef meal in _meals)
            if (StatFrom(meal, StatIds.Code(stat)) is not 0 and var fed)
                mods.Add(new StatModifier { Source = meal.Name + " (next meal)", SourceType = ModifierSourceType.Buff, Amount = fed });
        foreach (ActiveEffect effect in _effects)
        {
            if (effect.StatModifiers.TryGetValue(stat, out int amount) && amount != 0)
                mods.Add(new StatModifier
                {
                    Source = EffectSourceLabel(effect),
                    SourceType = effect.IsDebuff ? ModifierSourceType.Debuff : ModifierSourceType.Buff,
                    Amount = amount,
                });
        }
        if (stat == StatId.Agility && Overload > 0f)
            mods.Add(new StatModifier { Source = TooHeavy, SourceType = ModifierSourceType.Debuff, Amount = -Load.AgilityLoss(Overload, mods.Sum(m => m.Amount)) });
        return mods;
    }

    private const string TooHeavy = "Carrying too much";

    public int GetStat(StatId stat)
    {
        int value = 0;
        foreach (StatModifier mod in GetStatModifiers(stat)) value += mod.Amount;
        return Math.Max(1, Math.Min(value, Alternate.StatLimit(stat)));
    }

    /// <summary>EverQuest's number for more of an attribute, among the effects of spells and abilities.</summary>
    private static AaEffect StatEffect(StatId stat) => (AaEffect)(stat switch
    {
        StatId.Strength => 4, StatId.Dexterity => 5, StatId.Agility => 6, StatId.Stamina => 7, StatId.Intelligence => 8, StatId.Wisdom => 9, _ => 10,
    });

    // ----------------------------------------------------------------- equipment

    public ItemDef? GetEquippedItem(EquipSlot slot)
        => _equipped.TryGetValue(slot, out string? id) ? ItemDatabase.Get(id) : null;

    public IEnumerable<ItemDef> EquippedItems()
    {
        foreach (string id in _equipped.Values)
        {
            ItemDef? item = ItemDatabase.Get(id);
            if (item != null) yield return item;
        }
    }

    public event Action<int>? PeriodicHealth;
    public Inventory Inventory
    {
        get => _inventory;
        private set => (_inventory = value).Elsewhere = () => _equipped.Values.Concat(Vault.Own.Contents().Select(i => i.Id));
    }
    private Inventory _inventory = null!;
    public Vault Vault { get; private set; } = new Vault().Settle();
    public event Action? EquipmentChanged;

    /// <summary>How many of a worn stack there are, such as arrows. 1 for ordinary gear and 0 for an empty slot.</summary>
    public int EquippedCount(EquipSlot slot)
        => !_equipped.ContainsKey(slot) ? 0 : _equippedCounts.GetValueOrDefault(slot, 1);

    /// <summary>Charges already spent of the item in a slot.</summary>
    public int EquippedUsed(EquipSlot slot) => _equippedUsed.GetValueOrDefault(slot);

    /// <summary>Takes one charge of a worn item. Some are gone with their last one.</summary>
    internal void SpendEquipped(EquipSlot slot)
    {
        if (GetEquippedItem(slot) is not { } item) return;
        int used = EquippedUsed(slot) + 1, count = EquippedCount(slot) - 1;
        if (item.StackLimit > 1 ? count <= 0 : item.IsGone(used)) { Unequip(slot); return; }
        if (item.StackLimit > 1) Wear(item, slot, count);
        else _equippedUsed[slot] = used;
        NotifyChanged();
    }

    /// <summary>Why the item cannot go in the slot, or null when it can. What the slot holds now does not matter.</summary>
    internal string? CannotEquip(ItemDef item, EquipSlot slot)
    {
        if (!item.Fits(slot)) return "That item cannot go there.";
        return NotFor(item) ?? NoPlaceFor(item, slot);
    }

    /// <summary>Why this character may not wear the item at all.</summary>
    internal string? NotFor(ItemDef item)
    {
        if (!item.AllowsClass(Class.ToString())) return "Your class cannot equip that item.";
        if (item.Races?.Contains(Race) == false) return "Your race cannot equip that item.";
        if (item.Deities != 0 && (item.Deities & FactionTable.DeityBit(Deity)) == 0) return "Your deity does not allow that item.";
        return Level < NeededLevel(item) ? $"You must be level {NeededLevel(item)} to wear that." : null;
    }

    /// <summary>What else is worn and stands in the way.</summary>
    private string? NoPlaceFor(ItemDef item, EquipSlot slot)
    {
        if (item.IsLore && _equipped.Any(e => e.Key != slot && ItemDatabase.Get(e.Value)?.IsSameAs(item) == true)) return $"You are wearing {item.Name} already.";
        if (slot == EquipSlot.OffHand && item.IsWeapon && !SkillDatabase.IsUsable(this, SkillDatabase.DualWield))
            return "You cannot fight with a weapon in your off hand.";
        if (slot == EquipSlot.OffHand && GetEquippedItem(EquipSlot.MainHand)?.IsTwoHanded == true)
            return "Your weapon needs both hands.";
        if (slot == EquipSlot.MainHand && item.IsTwoHanded && _equipped.ContainsKey(EquipSlot.OffHand))
            return "That weapon needs both hands. Empty your off hand first.";
        return null;
    }

    /// <summary>Items of later expansions ask for levels that nobody reaches here, so the highest level is always enough.
    /// Levels of items that EverQuest does not have are only a guide.</summary>
    private static int NeededLevel(ItemDef item) => item.EqNumber == 0 ? 0 : Math.Min(item.LevelRequirement, MaxLevel);

    /// <summary>What is left of an item's number below its recommended level.</summary>
    internal int Scaled(ItemDef item, int value)
        => _level >= item.RecommendedLevel ? value : (int)MathF.Round((float)value * _level / item.RecommendedLevel, MidpointRounding.AwayFromZero);

    private int StatFrom(ItemDef item, string code) => Scaled(item, item.Stat(code));

    /// <summary>The first empty slot that takes the item now.</summary>
    internal EquipSlot? OpenSlot(ItemDef item)
    {
        foreach (EquipSlot slot in item.Slots)
            if (!_equipped.ContainsKey(slot) && CannotEquip(item, slot) == null) return slot;
        return null;
    }

    /// <summary>Puts an item on, in its usual slot unless another is given. It replaces what was there.</summary>
    public bool Equip(string itemId, EquipSlot? slot = null, int count = 1, int used = 0)
    {
        ItemDef? item = ItemDatabase.Get(itemId);
        if (item == null || CannotEquip(item, slot ?? item.Slot) != null) return false;
        Wear(item, slot ?? item.Slot, count, used);
        GearChanged();
        return true;
    }

    /// <summary>Moves worn gear to another slot and swaps it with what is there. Returns why not, or null when done.</summary>
    internal string? MoveEquipped(EquipSlot from, EquipSlot to)
    {
        if (from == to || GetEquippedItem(from) is not { } item) return null;
        ItemDef? other = GetEquippedItem(to);
        int count = EquippedCount(from), otherCount = EquippedCount(to), used = EquippedUsed(from), otherUsed = EquippedUsed(to);
        TakeOff(from);
        TakeOff(to);
        string? reason = CannotEquip(item, to);
        if (reason == null)
        {
            Wear(item, to, count, used);
            if (other != null) reason = CannotEquip(other, from);
        }
        if (reason != null)
        {
            Wear(item, from, count, used);
            TakeOff(to);
            if (other != null) Wear(other, to, otherCount, otherUsed);
            return reason;
        }
        if (other != null) Wear(other, from, otherCount, otherUsed);
        GearChanged();
        return null;
    }

    private void Wear(ItemDef item, EquipSlot slot, int count, int used = 0)
    {
        if (used > 0) _equippedUsed[slot] = used;
        else _equippedUsed.Remove(slot);
        _equipped[slot] = item.Id;
        count = Math.Min(count, item.StackLimit);
        if (count > 1) _equippedCounts[slot] = count;
        else _equippedCounts.Remove(slot);
    }

    private void TakeOff(EquipSlot slot)
    {
        _equipped.Remove(slot);
        _equippedCounts.Remove(slot);
        _equippedUsed.Remove(slot);
    }

    /// <summary>Changes how many of a worn stack there are.</summary>
    internal void SetWornCount(EquipSlot slot, int count)
    {
        if (count <= 0) { Unequip(slot); return; }
        if (GetEquippedItem(slot) is not { } item) return;
        Wear(item, slot, count, EquippedUsed(slot));
        GearChanged();
    }

    /// <summary>Takes away what does not last: worn, carried and in the character's own bank. For after a long absence.</summary>
    internal void Expire()
    {
        foreach (EquipSlot slot in _equipped.Where(e => Inventory.IsFleeting(e.Value)).Select(e => e.Key).ToArray()) TakeOff(slot);
        var left = new List<InventoryItem>();
        Inventory.Clear(Vault.Own, left);
        Inventory.Expire();
        foreach (InventoryItem item in left) Inventory.Receive(item);
        GearChanged();
    }

    /// <summary>Everything worn and carried goes from the character to their corpse.</summary>
    internal void LeaveBelongings(PlayerCorpse corpse)
    {
        corpse.HidesHelmet = HidesHelmet;
        foreach (var (slot, id) in _equipped)
            corpse.Gear[slot] = new InventoryItem { Id = id, Count = EquippedCount(slot), Used = EquippedUsed(slot) };
        corpse.Pack = Inventory;
        Inventory = new();
        // A trade that is still open does not go to the corpse. It is returned.
        (Inventory.Offer, Inventory.OfferCopper, Inventory.Sealed) = (corpse.Pack.Offer, corpse.Pack.OfferCopper, corpse.Pack.Sealed);
        corpse.Pack.CloseOffer();
        // So do the prices of a trader and the coins for something just bought.
        (Inventory.Prices, Inventory.Pledge) = (corpse.Pack.Prices, corpse.Pack.Pledge);
        (corpse.Pack.Prices, corpse.Pack.Pledge, corpse.Pack.OnSale) = (null, 0, false);
        foreach (EquipSlot slot in corpse.Gear.Keys) TakeOff(slot);
        GearChanged();
    }

    /// <summary>Takes back what fits: bags with everything in them, gear on the body or else into the bags. The rest stays on the corpse.</summary>
    internal void TakeBelongings(PlayerCorpse corpse)
    {
        InventoryItem?[] theirs = corpse.Pack.Root.Slots, mine = Inventory.Root.Slots;
        for (int i = 0; i < theirs.Length; i++)
        {
            if (theirs[i] is not { } item) continue;
            int free = i < mine.Length && mine[i] == null ? i : Array.IndexOf(mine, null);
            if (free >= 0) mine[free] = item;
            else if (item.Contents().Any() || (item.Count = Inventory.Store(item.Id, item.Count, item.Used)) > 0) continue;
            theirs[i] = null;
        }
        foreach (EquipSlot slot in corpse.Gear.Keys.ToArray())
        {
            InventoryItem item = corpse.Gear[slot];
            // They wore it when they died, so they may wear it.
            if (ItemDatabase.Get(item.Id) is { } def && def.Fits(slot) && !_equipped.ContainsKey(slot) && NoPlaceFor(def, slot) == null) Wear(def, slot, item.Count, item.Used);
            else if ((item.Count = Inventory.Store(item.Id, item.Count, item.Used)) > 0) continue;
            corpse.Gear.Remove(slot);
        }
        // These had no slot before either.
        Inventory.Overflow.AddRange(corpse.Pack.Overflow);
        corpse.Pack.Overflow.Clear();
        if (corpse.Pack.Worn is { } worn) { (Inventory.Worn ??= []).AddRange(worn); corpse.Pack.Worn = null; }
        Inventory.Recover();
        GearChanged();
    }

    private void GearChanged()
    {
        SyncWornEffects();
        Recalculate();
        EquipmentChanged?.Invoke();
        NotifyChanged();
    }

    public ItemDef? Unequip(EquipSlot slot)
    {
        if (!_equipped.TryGetValue(slot, out string? id)) return null;
        TakeOff(slot);
        GearChanged();
        return ItemDatabase.Get(id);
    }

    /// <summary>Debug/character-sheet helper: replaces all equipment with the class's Starter, Medium, or Best-in-Slot set.</summary>
    public bool SetEquipmentSet(GearTier tier)
    {
        IReadOnlyList<string> ids = ItemDatabase.GetGearSet(Class.ToString(), tier);
        return ids.Count > 0 && WearOnly(ids);
    }

    /// <summary>Takes off everything and puts on these.</summary>
    internal bool WearOnly(IReadOnlyList<string> ids)
    {
        _equipped.Clear();
        _equippedCounts.Clear();
        _equippedUsed.Clear();
        foreach (string id in ids)
        {
            ItemDef? item = ItemDatabase.Get(id);
            if (item == null) continue;
            if (!item.AllowsClass(Class.ToString())) continue;
            item = ItemDatabase.InSizeOf(item, Race);
            // The sets name both rings and both earrings, but nobody has two of a Lore item.
            if (NoPlaceFor(item, item.Slot) == null) _equipped[item.Slot] = item.Id;
        }
        SyncWornEffects();
        Recalculate();
        EquipmentChanged?.Invoke();
        NotifyChanged();
        return _equipped.Count > 0;
    }

    private int EquipmentStatTotal(string code)
    {
        int total = 0;
        foreach (ItemDef item in EquippedItems().Concat(_meals)) total += StatFrom(item, code);
        return total;
    }

    // ----------------------------------------------------------------- active effects

    /// <summary>False when a stronger spell of the same kind is there already.</summary>
    public bool AddEffect(ActiveEffect effect)
    {
        // The rest of the spell that killed must not follow the character back to life.
        if (effect == null || string.IsNullOrWhiteSpace(effect.Id) || !IsAlive) return false;
        if (effect.IsFear && (_effects.Any(e => e.IsFearless) || Shrugs(AaEffect.FearResist)) || effect.IsStun && effect.IsDebuff && Shrugs(AaEffect.StunResist)) return false;
        if (effect.DurationSeconds > 0f && effect.RemainingSeconds <= 0f)
            effect.RemainingSeconds = effect.DurationSeconds;
        if (!SpellStacking.Place(_effects, effect, MaxBuffs, out ActiveEffect? pushedOut)) return false;
        Recalculate();
        NotifyChanged();
        if (pushedOut != null) BuffPushedOut?.Invoke(pushedOut);
        return true;
    }

    /// <summary>How many spells and songs, good and bad together, a player can be under at once.</summary>
    internal const int MaxBuffs = 15;
    /// <summary>A harmful spell found all places taken and took this one's.</summary>
    internal event Action<ActiveEffect>? BuffPushedOut;
    internal bool BuffsFull => SpellStacking.Taken(_effects) >= MaxBuffs;

    private bool Shrugs(AaEffect resist) => Alternate.Most(resist) is var chance and > 0 && Random.Shared.Next(100) < chance;

    public bool RemoveEffect(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        int removed = _effects.RemoveAll(e => string.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase));
        if (removed == 0) return false;
        Recalculate();
        NotifyChanged();
        return true;
    }

    public bool HasEffect(string id)
        => !string.IsNullOrWhiteSpace(id) && _effects.Any(e => string.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase));

    public ActiveEffect? GetEffect(string id)
        => _effects.FirstOrDefault(e => string.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase));

    /// <summary>Ends every spell and song, good or bad. What worn items give stays.</summary>
    public void ClearEffects()
    {
        if (_effects.Count == 0) return;
        _effects.Clear();
        _effectTickAccum = 0f;
        SyncWornEffects();
        Recalculate();
        NotifyChanged();
    }

    /// <summary>Gives the worn items' lasting effects, and takes back those of items that came off. Two of the same do not add up.</summary>
    private void SyncWornEffects()
    {
        var worn = new Dictionary<string, ActiveEffect>();
        foreach (ItemDef item in EquippedItems())
        {
            if (item.Worn is not { } source || ItemSpells.Get(source.SpellId) is not { } spell) continue;
            if (Combat.SpellEffects.Build(spell, source.Level > 0 ? source.Level : _level, _level, onPlayer: true, new Random(1)) is not { } effect) continue;
            effect.Id = ActiveEffect.WornPrefix + spell.Id;
            effect.Source = item.Name;
            effect.IsDebuff = false;
            effect.DurationSeconds = effect.RemainingSeconds = 0f;
            worn[effect.Id] = effect;
        }
        _effects.RemoveAll(e => e.IsWorn);
        _effects.AddRange(worn.Values);
    }

    /// <summary>What last hurt them over time: where the effect came from, and when.</summary>
    internal (string? Source, long At) LastWound { get; set; }
    /// <summary>They have turned from Order to Discord. On a server that allows it, others who did can attack them.</summary>
    internal bool FollowsDiscord { get; set; }
    internal Social.Persona Persona { get; set; } = new();

    private bool _spared;
    /// <summary>Whether a foe's spell in a duel would have killed them since this was last asked.</summary>
    internal bool TakeSpared()
    {
        bool was = _spared;
        _spared = false;
        return was;
    }

    /// <summary>
    /// Advances effect timers and applies HpPerTick/ManaPerTick once per EQ tick (6 seconds).
    /// DoTs can bring HP to 0 and raise Died; HoTs never exceed the maximum.
    /// </summary>
    public void TickEffects(float dt)
    {
        if (dt <= 0f || _effects.Count == 0) return;
        _effectTickAccum += dt;
        bool changed = false;

        if (_effectTickAccum >= EffectTickSeconds)
        {
            _effectTickAccum -= EffectTickSeconds;
            if (_effectTickAccum > EffectTickSeconds) _effectTickAccum = 0f;
            bool wasAlive = IsAlive;
            foreach (ActiveEffect effect in _effects)
            {
                if (effect.HpPerTick != 0 && IsAlive && !((DebugUnkillable || IsInvulnerable) && effect.HpPerTick < 0))
                {
                    int previous = _hp;
                    if (effect.HpPerTick < 0) LastWound = (effect.Source ?? "", Environment.TickCount64);
                    // What is left of a duel does not kill.
                    bool spares = effect.Source == Combat.CombatEngine.DuelSource;
                    _spared |= spares && _hp + effect.HpPerTick <= 0;
                    _hp = Math.Clamp(_hp + effect.HpPerTick, spares ? 1 : DeadHp, _maxHp);
                    if (_hp != previous) PeriodicHealth?.Invoke(_hp - previous);
                }
                if (effect.ManaPerTick != 0)
                    _mana = Math.Clamp(_mana + effect.ManaPerTick, 0, _maxMana);
                if (effect.EndurancePerTick != 0)
                    _endurance = Math.Clamp(_endurance + effect.EndurancePerTick, 0, _maxEndurance);
            }
            changed = true;
            if (wasAlive && !IsAlive) Died?.Invoke();
        }

        int expired = 0;
        foreach (ActiveEffect effect in _effects)
        {
            if (effect.DurationSeconds <= 0f) continue;
            effect.RemainingSeconds -= dt;
        }
        expired = _effects.RemoveAll(e => e.DurationSeconds > 0f && e.RemainingSeconds <= 0f);
        if (expired > 0)
        {
            Recalculate();
            changed = true;
        }
        if (changed) NotifyChanged();
    }

    private static string EffectSourceLabel(ActiveEffect effect)
    {
        string name = string.IsNullOrWhiteSpace(effect.Name) ? effect.Id : effect.Name;
        return string.IsNullOrWhiteSpace(effect.Source) || string.Equals(effect.Source, name, StringComparison.OrdinalIgnoreCase)
            ? name + " (effect)"
            : $"{name} ({effect.Source})";
    }

    // ----------------------------------------------------------------- derived stats

    private int HpContribution(int stamina) => LifePools.Health(Class, Level, stamina);

    private int ManaContribution(int manaAttribute) => ClassDef.ManaStat.HasValue ? LifePools.Mana(Level, manaAttribute, ClassDef.IsHybrid) : 0;

    private int EnduranceContribution(int stamina)
        => 100 + (Level - 1) * 8 + Math.Max(0, stamina - 75);

    /// <summary>The scales of the Iksar protect them, more so until level 35.</summary>
    private int ScaleArmorClass => Race == RaceId.Iksar ? Math.Clamp(Level, 10, 35) : 0;

    /// <summary>Monks dodge better the less they carry, and worse under a heavy load.</summary>
    private int LightArmorClass => Class == ClassId.Monk ? Load.MonkArmorClass(Level, CarriedWeight) : 0;

    private int AgilityArmorClass(int agility)
        => Math.Clamp((agility - 75) / 5, -20, 40);

    private void Recalculate()
    {
        ClassDef cls = ClassDef;
        int stamina = GetStat(StatId.Stamina);
        int agility = GetStat(StatId.Agility);
        int strength = GetStat(StatId.Strength);

        _maxHp = Math.Max(1, HpContribution(stamina) + EquipmentStatTotal("HP") + _effects.Sum(e => e.MaxHpModifier));
        _maxHp += (int)(_maxHp * Alternate.HealthPercent / 100f);
        if (cls.ManaStat.HasValue)
            _maxMana = Math.Max(0, ManaContribution(GetStat(cls.ManaStat.Value)) + EquipmentStatTotal("MANA") + _effects.Sum(e => e.MaxManaModifier));
        else
            _maxMana = 0;
        _maxEndurance = Math.Max(0, EnduranceContribution(stamina) + EquipmentStatTotal("END"));
        _armorClass = Math.Max(0, 10 + Level * 2 + AgilityArmorClass(agility) + ScaleArmorClass + LightArmorClass + EquipmentStatTotal("AC") +
                                  _effects.Sum(e => e.AcModifier));
        _attackPower = Math.Max(1, strength + Level * 2 + EquipmentStatTotal("ATK") + _effects.Sum(e => e.AttackModifier));
        // Haste of one kind does not stack. Only the best item and the best spell or song count.
        _hastePct = EquippedItems().Select(i => i.HastePct).DefaultIfEmpty().Max() + _effects.Select(e => e.HastePct).Where(h => h > 0f).DefaultIfEmpty().Max()
            + _effects.Select(e => e.HastePct).Where(h => h < 0f).DefaultIfEmpty().Min() + _effects.Select(e => e.ExtraHastePct).DefaultIfEmpty().Max();

        _hp = Math.Clamp(_hp, DeadHp, _maxHp);
        _mana = Math.Clamp(_mana, 0, _maxMana);
        _endurance = Math.Clamp(_endurance, 0, _maxEndurance);
    }

    /// <summary>In tenths of a pound, worn gear, bags and coins together. Zero for those who are never weighed, such as test players.</summary>
    public int CarriedWeight { get; private set; }
    /// <summary>What they carry without trouble: as many pounds as they are strong.</summary>
    public int WeightLimit => Math.Max(10, GetStat(StatId.Strength) * 10);
    /// <summary>How far over the limit they are, as a part of the limit.</summary>
    public float Overload { get; private set; }

    internal void SetCarriedWeight(int tenths)
    {
        float over = Load.Overload(tenths, WeightLimit);
        if (tenths == CarriedWeight && over == Overload) return;
        (CarriedWeight, Overload) = (tenths, over);
        Recalculate();
        NotifyChanged();
    }

    /// <summary>Under water without holding their breath.</summary>
    internal bool BreathesWater => _effects.Any(e => e.BreathesWater);
    /// <summary>Fed by magic.</summary>
    internal bool IsNourished => _effects.Any(e => e.IsNourished);
    public Appetite Appetite { get; } = new();
    private ItemDef[] _meals = [];

    /// <summary>What they will eat and drink next. Its bonuses count as long as they have it with them.</summary>
    internal void SetMeals(params ItemDef?[] next)
    {
        ItemDef[] meals = next.OfType<ItemDef>().Where(m => m.Stats.Count > 0).ToArray();
        if (meals.SequenceEqual(_meals)) return;
        _meals = meals;
        Recalculate();
        NotifyChanged();
    }

    public float RunSpeedPercent
    {
        get
        {
            float best = Alternate.Value(AaEffect.RunSpeed);
            foreach (ItemDef item in EquippedItems())
                if (item.RunSpeedPct > best) best = item.RunSpeedPct;
            foreach (ActiveEffect effect in _effects)
                if (effect.RunSpeedPct > best) best = effect.RunSpeedPct;
            float slow = _effects.Sum(e => Math.Max(0f, e.SlowPct));
            // Neither spells on the rider nor their own feet change how fast a mount runs.
            float percent = Mount is { } mount ? mount.SpeedPercent : Math.Clamp(best - slow, -90f, 200f);
            return Overload > 0f ? (100f + percent) * Load.SpeedFactor(Overload) - 100f : percent;
        }
    }

    public float RunSpeedMetersPerSecond
        => BaseRunSpeedMetersPerSecond * (1f + RunSpeedPercent / 100f);

    public int GetResist(string code)
    {
        int total = EquipmentStatTotal(code) + Alternate.Value((AaEffect)(code switch { "SV_FIRE" => 46, "SV_COLD" => 47, "SV_POISON" => 48, "SV_DISEASE" => 49, "SV_MAGIC" => 50, _ => -1 }));
        foreach (ActiveEffect effect in _effects)
            if (effect.ResistModifiers.TryGetValue(code, out int amount)) total += amount;
        return total;
    }

    // ----------------------------------------------------------------- resources and combat

    /// <summary>For a character that stands for somebody whose own game has the rest: how they are there.</summary>
    internal void Mirror(int hp, int maxHp, int mana, int maxMana)
    {
        (_maxHp, _maxMana) = (Math.Max(1, maxHp), Math.Max(0, maxMana));
        (_hp, _mana) = (Math.Clamp(hp, DeadHp, _maxHp), Math.Clamp(mana, 0, _maxMana));
    }

    internal void MirrorStamina(int stamina, int most) => (_endurance, _maxEndurance) = (Math.Clamp(stamina, 0, Math.Max(0, most)), Math.Max(0, most));

    /// <summary>What is on them. Only the name and the time are known, not what it does.</summary>
    internal void MirrorEffects(IEnumerable<ActiveEffect> effects)
    {
        _effects.Clear();
        _effects.AddRange(effects);
    }

    /// <summary>Sets the hit points of a living character, for quest scripts.</summary>
    internal void SetHp(int hp)
    {
        if (!IsAlive) return;
        _hp = Math.Clamp(hp, 1, _maxHp);
        NotifyChanged();
    }

    /// <summary>Takes the character's life, whatever is left of it.</summary>
    internal void Die() => TakeDamage(Hp - DeadHp);

    /// <summary>Applies damage. Returns true when the character is dead (health fell below <see cref="LeastHp"/>, now or before).</summary>
    public bool TakeDamage(int amount)
    {
        if (amount <= 0 || DebugUnkillable) return !IsAlive;
        bool wasAlive = IsAlive;
        _hp = Math.Max(DeadHp, _hp - amount);
        NotifyChanged();
        bool dead = !IsAlive;
        if (wasAlive && dead) Died?.Invoke();
        return dead;
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || !IsAlive) return;
        _hp = Math.Clamp(_hp + amount, DeadHp, _maxHp);
        NotifyChanged();
    }

    public bool SpendMana(int cost)
    {
        if (cost <= 0) return true;
        if (_mana < cost) return false;
        _mana -= cost;
        NotifyChanged();
        return true;
    }

    public void RestoreMana(int amount)
    {
        if (amount == 0) return;
        _mana = Math.Clamp(_mana + amount, 0, _maxMana);
        NotifyChanged();
    }

    public void RestoreEndurance(int amount)
    {
        if (amount == 0) return;
        _endurance = Math.Clamp(_endurance + amount, 0, _maxEndurance);
        NotifyChanged();
    }

    public void RestoreAll()
    {
        RestoreAllInternal();
        NotifyChanged();
    }

    private void RestoreAllInternal()
    {
        _hp = _maxHp;
        _mana = _maxMana;
        _endurance = _maxEndurance;
    }

    // ----------------------------------------------------------------- leveling

    /// <summary>How much of the progress still ahead is earned at half the rate, because of past deaths.</summary>
    public long ExperienceDebt { get; private set; }

    private const decimal DebtPerDeath = .1m;
    private const int MostDeathsOwed = 10;

    /// <summary>A death costs no experience. Instead the next tenth of a level is earned at half the rate. Several deaths add up, to one level at most.</summary>
    /// <returns>What this death added.</returns>
    internal long OweForDeath()
    {
        if (_level >= MaxLevel) return 0;
        long each = (long)(ExperienceSpanForLevel * DebtPerDeath), before = ExperienceDebt;
        ExperienceDebt = Math.Max(before, Math.Min(before + each, each * MostDeathsOwed));
        NotifyChanged();
        return ExperienceDebt - before;
    }

    /// <summary>A resurrection takes back part of what a death added.</summary>
    internal void ForgiveDebt(long amount)
    {
        ExperienceDebt = Math.Max(0, ExperienceDebt - Math.Max(0, amount));
        NotifyChanged();
    }

    /// <summary>Adds XP and levels up as needed (classic curve, multiple levels in one call supported).</summary>
    /// <returns>What counted. Half of what is learned is lost until the debt is worked off.</returns>
    public long AddExperience(long amount)
    {
        if (amount <= 0) return 0;
        long forPoints = amount;
        amount = Alternate.Take(amount);
        forPoints -= amount;
        if (amount <= 0 || _level >= MaxLevel)
        {
            if (forPoints > 0) NotifyChanged();
            return forPoints;
        }
        if (ExperienceDebt > 0)
        {
            long halved = Math.Min(Math.Max(1, amount / 2), ExperienceDebt);
            ExperienceDebt -= halved;
            amount = halved + Math.Max(0, amount - halved * 2);
        }
        int oldLevel = _level;
        int oldMaxHp = _maxHp;
        int oldMaxMana = _maxMana;
        int oldMaxEndurance = _maxEndurance;

        long cap = ClassicLeveling.TotalXpAtEndOfLevel(Race, Class, MaxLevel);
        _experience = Math.Min(cap, _experience + amount);
        while (_level < MaxLevel && _experience >= ClassicLeveling.TotalXpAtEndOfLevel(Race, Class, _level))
            _level++;

        if (_level != oldLevel)
        {
            SyncWornEffects();
            Recalculate();
            if (IsAlive)
            {
                _hp = Math.Clamp(_hp + Math.Max(0, _maxHp - oldMaxHp), DeadHp, _maxHp);
                _mana = Math.Clamp(_mana + Math.Max(0, _maxMana - oldMaxMana), 0, _maxMana);
                _endurance = Math.Clamp(_endurance + Math.Max(0, _maxEndurance - oldMaxEndurance), 0, _maxEndurance);
            }
            NotifyChanged();
            LevelChanged?.Invoke(_level);
            LeveledUp?.Invoke(_level);
        }
        else
        {
            NotifyChanged();
        }
        return amount + forPoints;
    }

    /// <summary>Debug/setup helper. Sets the level, also one that the opened expansions do not reach, places XP at the start of that level, and restores resources.</summary>
    public void SetLevel(int level)
    {
        int clamped = Math.Clamp(level, 1, ClassicLeveling.LastLevel);
        int oldLevel = _level;
        _level = clamped;
        _experience = ClassicLeveling.XpAtStartOfLevel(Race, Class, clamped);
        SyncWornEffects();
        Recalculate();
        RestoreAllInternal();
        NotifyChanged();
        if (_level != oldLevel)
        {
            LevelChanged?.Invoke(_level);
            if (_level > oldLevel) LeveledUp?.Invoke(_level);
        }
    }

    public enum LevelStep
    {
        One = 1,
        Five = 5,
        Max = 0,
    }

    public void AdjustLevel(int delta) => SetLevel(Math.Min(_level + delta, Math.Max(_level, MaxLevel)));

    /// <summary>Debug buttons: +1/-1, +5/-5, or max level (decrease max goes to level 1).</summary>
    public void AdjustLevel(LevelStep step, bool increase)
    {
        if (step == LevelStep.Max)
        {
            SetLevel(increase ? MaxLevel : 1);
            return;
        }
        int amount = step == LevelStep.Five ? 5 : 1;
        AdjustLevel(increase ? amount : -amount);
    }

    public void SetLevelToMax() => SetLevel(MaxLevel);

    // ----------------------------------------------------------------- abilities, skills, quests

    /// <summary>Debug: every ability of every class works, free of level, mana and fizzles. What was learned is untouched.</summary>
    internal bool AllAbilities { get; private set; }

    internal void SetAllAbilities(bool on)
    {
        if (AllAbilities == on) return;
        AllAbilities = on;
        NotifyChanged();
    }

    /// <summary>The character really learned it, whatever debug mode allows.</summary>
    public bool HasLearned(string abilityId)
        => !string.IsNullOrWhiteSpace(abilityId) && _abilitySources.ContainsKey(abilityId.Trim());

    public bool KnowsAbility(string abilityId)
        => HasLearned(abilityId) || AllAbilities && Combat.AbilityDatabase.Get(abilityId) != null;

    /// <summary>Known and within the character's level.</summary>
    public bool CanUse(Combat.AbilityDef ability)
        => AllAbilities || ability.Level <= _level && HasLearned(ability.Id);

    public bool LearnAbility(string abilityId, string source = "auto")
    {
        if (string.IsNullOrWhiteSpace(abilityId)) return false;
        string id = abilityId.Trim();
        if (_abilitySources.ContainsKey(id)) return false;
        _knownAbilities.Add(id);
        _abilitySources[id] = source;
        NotifyChanged();
        return true;
    }

    public bool RemoveAbility(string abilityId)
    {
        if (string.IsNullOrWhiteSpace(abilityId)) return false;
        string id = abilityId.Trim();
        if (!_abilitySources.Remove(id)) return false;
        _knownAbilities.RemoveAll(a => string.Equals(a, id, StringComparison.OrdinalIgnoreCase));
        NotifyChanged();
        return true;
    }

    /// <summary>
    /// The player's own character: it starts with little skill, gets better by using it or by training, and scribes its spells.
    /// Test players, and characters in the checks, come with everything of their level.
    /// </summary>
    internal bool LearnsByDoing { get; init; }
    /// <summary>Lessons still to be had from guild masters.</summary>
    internal int PracticePoints { get; set; }
    /// <summary>The highest level that has given practice points.</summary>
    internal int PracticedLevel { get; set; }

    private Dictionary<int, int>? _languages;
    /// <summary>How well the character speaks each language it has heard of, up to 100.</summary>
    internal IReadOnlyDictionary<int, int> Tongues => _languages ??= Languages.Native(Race, Class);
    /// <summary>The language that the character is talking in now.</summary>
    internal int Tongue { get; set; }
    internal int Speaks(int language) => Tongues.GetValueOrDefault(language);
    internal void SetLanguage(int language, int skill)
    {
        _ = Tongues;
        if (Languages.Exists(language)) _languages![language] = Math.Clamp(skill, 0, Languages.Fluent);
    }

    /// <summary>What was learned, on top of what the race speaks anyway.</summary>
    private void RestoreLanguages(Dictionary<int, int>? saved)
    {
        _languages = null;
        foreach (var (language, skill) in saved ?? []) SetLanguage(language, Math.Max(skill, Speaks(language)));
    }

    /// <summary>Whether the skill was learned, even if it still stands at zero.</summary>
    public bool KnowsSkill(string skillId) => LearnsByDoing ? _skills.ContainsKey(skillId) : GetSkill(skillId) > 0;

    public int GetSkill(string skillId)
        => !string.IsNullOrWhiteSpace(skillId) && _skills.TryGetValue(skillId.Trim(), out int value) ? value : 0;

    public void SetSkill(string skillId, int value)
    {
        if (string.IsNullOrWhiteSpace(skillId)) return;
        _skills[skillId.Trim()] = Math.Clamp(value, 0, MaxSkillValue);
        NotifyChanged();
    }

    public int RaiseSkill(string skillId, int amount)
    {
        int next = Math.Clamp(GetSkill(skillId) + Math.Max(0, amount), 0, MaxSkillValue);
        SetSkill(skillId, next);
        return next;
    }

    public bool StartQuest(string questId)
    {
        if (string.IsNullOrWhiteSpace(questId)) return false;
        string id = questId.Trim();
        if (_completedQuests.Contains(id) || _activeQuests.Contains(id)) return false;
        _activeQuests.Add(id);
        NotifyChanged();
        return true;
    }

    public bool CompleteQuest(string questId)
    {
        if (string.IsNullOrWhiteSpace(questId)) return false;
        string id = questId.Trim();
        if (!_activeQuests.Remove(id)) return false;
        _completedQuests.Add(id);
        NotifyChanged();
        return true;
    }

    public bool IsQuestActive(string questId)
        => !string.IsNullOrWhiteSpace(questId) && _activeQuests.Contains(questId.Trim());

    public bool HasCompletedQuest(string questId)
        => !string.IsNullOrWhiteSpace(questId) && _completedQuests.Contains(questId.Trim());

    // ----------------------------------------------------------------- character-sheet lines

    private static StatLineModifier ToLineModifier(StatModifier mod, string? sourceSuffix = null, float multiplier = 1f)
        => new()
        {
            Source = string.IsNullOrEmpty(sourceSuffix) ? mod.Source : $"{mod.Source} [{sourceSuffix}]",
            Amount = mod.Amount * multiplier,
            SourceType = mod.SourceType,
        };

    private List<StatLineModifier> DerivedModifiers(StatId stat)
    {
        var result = new List<StatLineModifier>();
        foreach (StatModifier mod in GetStatModifiers(stat))
        {
            if (mod.SourceType is ModifierSourceType.Base or ModifierSourceType.ClassAdjustment or ModifierSourceType.BonusPoint) continue;
            result.Add(ToLineModifier(mod));
        }
        return result;
    }

    /// <summary>
    /// All lines for the character sheet: the seven attributes plus run speed, HP, mana, endurance, AC,
    /// attack power, haste, and resists. Each line carries its base value and every modifier source.
    /// </summary>
    public IReadOnlyList<AttributeLine> GetAttributeLines()
    {
        var lines = new List<AttributeLine>();

        foreach (StatId stat in StatIds.All)
        {
            List<StatLineModifier> mods = DerivedModifiers(stat);
            lines.Add(new AttributeLine
            {
                Key = StatIds.Code(stat),
                Label = StatIds.DisplayName(stat),
                Value = GetStat(stat).ToString(CultureInfo.InvariantCulture),
                BaseValue = GetBaseStat(stat).ToString(CultureInfo.InvariantCulture),
                IsModified = mods.Count > 0,
                Modifiers = mods,
                Note = StatIds.Summary(stat),
            });
        }

        // Run speed: strongest positive modifier applies (run-speed buffs do not stack), slows reduce it.
        var runMods = new List<StatLineModifier>();
        float best = 0f;
        foreach (ItemDef item in EquippedItems())
            if (item.RunSpeedPct != 0)
            {
                runMods.Add(new StatLineModifier { Source = item.Name, Amount = item.RunSpeedPct, SourceType = ModifierSourceType.Equipment });
                if (item.RunSpeedPct > best) best = item.RunSpeedPct;
            }
        foreach (ActiveEffect effect in _effects)
        {
            if (effect.RunSpeedPct != 0)
            {
                runMods.Add(new StatLineModifier
                {
                    Source = EffectSourceLabel(effect),
                    Amount = effect.RunSpeedPct,
                    SourceType = effect.IsDebuff ? ModifierSourceType.Debuff : ModifierSourceType.Buff,
                });
                if (effect.RunSpeedPct > best) best = effect.RunSpeedPct;
            }
            if (effect.SlowPct > 0f)
            {
                runMods.Add(new StatLineModifier
                {
                    Source = EffectSourceLabel(effect) + " [slow]",
                    Amount = -effect.SlowPct,
                    SourceType = ModifierSourceType.Debuff,
                });
            }
        }
        if (Mount is { } mount)
        {
            runMods.Clear();
            runMods.Add(new StatLineModifier { Source = "Mount", Amount = mount.SpeedPercent, SourceType = ModifierSourceType.Buff });
        }
        float runPct = RunSpeedPercent;
        string runValue = runPct == 0f
            ? $"{RunSpeedMetersPerSecond:0.00} m/s"
            : $"{RunSpeedMetersPerSecond:0.00} m/s ({runPct:+0.#;-0.#;0}%)";
        if (Overload > 0f)
            runMods.Add(new StatLineModifier { Source = TooHeavy, Amount = -100f * (1f - Load.SpeedFactor(Overload)), SourceType = ModifierSourceType.Debuff });
        lines.Add(new AttributeLine
        {
            Key = "RUN_SPEED",
            Label = "Run Speed",
            Value = runValue,
            BaseValue = $"{BaseRunSpeedMetersPerSecond:0.00} m/s",
            IsModified = runMods.Count > 0,
            Modifiers = runMods,
            Note = "Run-speed buffs do not stack; the strongest positive modifier applies, then slows reduce it.",
        });

        // Hit points = class/level base + Stamina contribution + flat equipment HP.
        int baseStamina = GetBaseStat(StatId.Stamina);
        var hpMods = new List<StatLineModifier>();
        int runningStamina = baseStamina;
        foreach (StatModifier mod in GetStatModifiers(StatId.Stamina))
        {
            if (mod.SourceType is ModifierSourceType.Base or ModifierSourceType.ClassAdjustment or ModifierSourceType.BonusPoint) continue;
            int before = HpContribution(runningStamina);
            runningStamina += mod.Amount;
            int delta = HpContribution(runningStamina) - before;
            if (delta != 0) hpMods.Add(ToLineModifier(mod, "STA"));
        }
        foreach (ItemDef item in EquippedItems())
        {
            int hp = StatFrom(item, "HP");
            if (hp != 0) hpMods.Add(new StatLineModifier { Source = item.Name, Amount = hp, SourceType = ModifierSourceType.Equipment });
        }
        lines.Add(new AttributeLine
        {
            Key = "HP",
            Label = "Hit Points",
            Value = MaxHp.ToString(CultureInfo.InvariantCulture),
            BaseValue = HpContribution(baseStamina).ToString(CultureInfo.InvariantCulture),
            IsModified = hpMods.Count > 0,
            Modifiers = hpMods,
            Note = "Class and level base, plus Stamina and equipment bonuses.",
        });

        // Mana.
        var manaMods = new List<StatLineModifier>();
        string manaNote;
        int baseMana;
        if (!ClassDef.ManaStat.HasValue)
        {
            baseMana = 0;
            manaNote = "This class has no mana pool in classic EverQuest.";
        }
        else
        {
            StatId manaStat = ClassDef.ManaStat.Value;
            int baseManaStat = GetBaseStat(manaStat);
            baseMana = ManaContribution(baseManaStat);
            int runningManaStat = baseManaStat;
            foreach (StatModifier mod in GetStatModifiers(manaStat))
            {
                if (mod.SourceType is ModifierSourceType.Base or ModifierSourceType.ClassAdjustment or ModifierSourceType.BonusPoint) continue;
                int before = ManaContribution(runningManaStat);
                runningManaStat += mod.Amount;
                int delta = ManaContribution(runningManaStat) - before;
                if (delta != 0) manaMods.Add(ToLineModifier(mod, StatIds.Code(manaStat)));
            }
            foreach (ItemDef item in EquippedItems())
            {
                int mana = StatFrom(item, "MANA");
                if (mana != 0) manaMods.Add(new StatLineModifier { Source = item.Name, Amount = mana, SourceType = ModifierSourceType.Equipment });
            }
            manaNote = ClassDef.IsHybrid && Level < 9
                ? "Hybrid spell casting (and mana) begins at level 9."
                : $"Mana pool from {StatIds.DisplayName(manaStat)} and level, plus equipment MANA.";
        }
        lines.Add(new AttributeLine
        {
            Key = "MANA",
            Label = "Mana",
            Value = MaxMana.ToString(CultureInfo.InvariantCulture),
            BaseValue = baseMana.ToString(CultureInfo.InvariantCulture),
            IsModified = manaMods.Count > 0,
            Modifiers = manaMods,
            Note = manaNote,
        });

        // Endurance.
        var endMods = new List<StatLineModifier>();
        int runningEndStamina = baseStamina;
        foreach (StatModifier mod in GetStatModifiers(StatId.Stamina))
        {
            if (mod.SourceType is ModifierSourceType.Base or ModifierSourceType.ClassAdjustment or ModifierSourceType.BonusPoint) continue;
            int before = EnduranceContribution(runningEndStamina);
            runningEndStamina += mod.Amount;
            int delta = EnduranceContribution(runningEndStamina) - before;
            if (delta != 0) endMods.Add(ToLineModifier(mod, "STA"));
        }
        foreach (ItemDef item in EquippedItems())
        {
            int end = StatFrom(item, "END");
            if (end != 0) endMods.Add(new StatLineModifier { Source = item.Name, Amount = end, SourceType = ModifierSourceType.Equipment });
        }
        lines.Add(new AttributeLine
        {
            Key = "END",
            Label = "Endurance",
            Value = MaxEndurance.ToString(CultureInfo.InvariantCulture),
            BaseValue = EnduranceContribution(baseStamina).ToString(CultureInfo.InvariantCulture),
            IsModified = endMods.Count > 0,
            Modifiers = endMods,
            Note = "Melee stamina pool from level, Stamina, and equipment END.",
        });

        // Armor class.
        int baseAgi = GetBaseStat(StatId.Agility);
        var acMods = new List<StatLineModifier>();
        int runningAgi = baseAgi;
        foreach (StatModifier mod in GetStatModifiers(StatId.Agility))
        {
            if (mod.SourceType is ModifierSourceType.Base or ModifierSourceType.ClassAdjustment or ModifierSourceType.BonusPoint) continue;
            int before = AgilityArmorClass(runningAgi);
            runningAgi += mod.Amount;
            int delta = AgilityArmorClass(runningAgi) - before;
            if (delta != 0) acMods.Add(ToLineModifier(mod, "AGI"));
        }
        foreach (ItemDef item in EquippedItems())
        {
            int ac = StatFrom(item, "AC");
            if (ac != 0) acMods.Add(new StatLineModifier { Source = item.Name, Amount = ac, SourceType = ModifierSourceType.Equipment });
        }
        foreach (ActiveEffect effect in _effects)
        {
            if (effect.AcModifier != 0)
                acMods.Add(new StatLineModifier
                {
                    Source = EffectSourceLabel(effect),
                    Amount = effect.AcModifier,
                    SourceType = effect.IsDebuff ? ModifierSourceType.Debuff : ModifierSourceType.Buff,
                });
        }
        if (LightArmorClass is not 0 and var light)
            acMods.Add(new StatLineModifier { Source = light > 0 ? "Light load" : "Heavy load", Amount = light, SourceType = light > 0 ? ModifierSourceType.Buff : ModifierSourceType.Debuff });
        foreach (ItemDef meal in _meals)
            if (StatFrom(meal, "AC") is not 0 and var fed) acMods.Add(new StatLineModifier { Source = meal.Name + " (next meal)", Amount = fed, SourceType = ModifierSourceType.Buff });
        lines.Add(new AttributeLine
        {
            Key = "AC",
            Label = "Armor Class",
            Value = ArmorClass.ToString(CultureInfo.InvariantCulture),
            BaseValue = (10 + Level * 2 + AgilityArmorClass(baseAgi) + ScaleArmorClass).ToString(CultureInfo.InvariantCulture),
            IsModified = acMods.Count > 0,
            Modifiers = acMods,
            Note = "Base 10 + 2 per level + Agility bonus, plus equipment and effect AC.",
        });

        // Attack power.
        var atkMods = new List<StatLineModifier>();
        foreach (StatModifier mod in GetStatModifiers(StatId.Strength))
        {
            if (mod.SourceType is ModifierSourceType.Base or ModifierSourceType.ClassAdjustment or ModifierSourceType.BonusPoint) continue;
            atkMods.Add(ToLineModifier(mod, "STR"));
        }
        foreach (ItemDef item in EquippedItems())
        {
            int atk = StatFrom(item, "ATK");
            if (atk != 0) atkMods.Add(new StatLineModifier { Source = item.Name, Amount = atk, SourceType = ModifierSourceType.Equipment });
        }
        lines.Add(new AttributeLine
        {
            Key = "ATK",
            Label = "Attack Power",
            Value = AttackPower.ToString(CultureInfo.InvariantCulture),
            BaseValue = (GetBaseStat(StatId.Strength) + Level * 2).ToString(CultureInfo.InvariantCulture),
            IsModified = atkMods.Count > 0,
            Modifiers = atkMods,
            Note = "Strength + 2 per level + equipment ATK.",
        });

        // Haste.
        var hasteMods = new List<StatLineModifier>();
        foreach (ItemDef item in EquippedItems())
            if (item.HastePct != 0)
                hasteMods.Add(new StatLineModifier { Source = item.Name, Amount = item.HastePct, SourceType = ModifierSourceType.Equipment });
        foreach (ActiveEffect effect in _effects)
            if (effect.HastePct != 0)
                hasteMods.Add(new StatLineModifier
                {
                    Source = EffectSourceLabel(effect),
                    Amount = effect.HastePct,
                    SourceType = effect.IsDebuff ? ModifierSourceType.Debuff : ModifierSourceType.Buff,
                });
        lines.Add(new AttributeLine
        {
            Key = "HASTE",
            Label = "Haste",
            Value = $"{HastePct:+0.#;-0.#;0}%",
            BaseValue = "0%",
            IsModified = hasteMods.Count > 0,
            Modifiers = hasteMods,
            Note = "Haste lowers melee attack delay. Of worn items, only the strongest counts.",
        });

        // Resists.
        AddResistLine(lines, "SV_MAGIC", "Magic Resist");
        AddResistLine(lines, "SV_FIRE", "Fire Resist");
        AddResistLine(lines, "SV_COLD", "Cold Resist");
        AddResistLine(lines, "SV_DISEASE", "Disease Resist");
        AddResistLine(lines, "SV_POISON", "Poison Resist");

        return lines;
    }

    private void AddResistLine(List<AttributeLine> lines, string code, string label)
    {
        var mods = new List<StatLineModifier>();
        foreach (ItemDef item in EquippedItems())
        {
            int value = StatFrom(item, code);
            if (value != 0) mods.Add(new StatLineModifier { Source = item.Name, Amount = value, SourceType = ModifierSourceType.Equipment });
        }
        foreach (ActiveEffect effect in _effects)
        {
            if (effect.ResistModifiers.TryGetValue(code, out int value) && value != 0)
                mods.Add(new StatLineModifier
                {
                    Source = EffectSourceLabel(effect),
                    Amount = value,
                    SourceType = effect.IsDebuff ? ModifierSourceType.Debuff : ModifierSourceType.Buff,
                });
        }
        lines.Add(new AttributeLine
        {
            Key = code,
            Label = label,
            Value = GetResist(code).ToString(CultureInfo.InvariantCulture),
            BaseValue = "0",
            IsModified = mods.Count > 0,
            Modifiers = mods,
            Note = "Resist bonus from equipment and effects (racial resists are not included here).",
        });
    }

    // ----------------------------------------------------------------- self-check helper

    /// <summary>
    /// Fast sanity check usable by the lead's headless self-test. Verifies the classic tables, creation
    /// validation, XP curve, equipment sets, and modifier tooltips without needing a display.
    /// </summary>
    public static (bool Ok, string Summary) SelfCheck()
    {
        var errors = new List<string>();
        void Expect(bool condition, string message)
        {
            if (!condition) errors.Add(message);
        }

        Expect(ClassicCharacterData.Races.Count == 14, "expected 14 races");
        Expect(ClassicCharacterData.Classes.Count == 15, "expected 15 classes");
        foreach (RaceDef race in ClassicCharacterData.Races.Values)
        {
            Expect(race.PlayableClasses.Count > 0, $"{race.Name} has no classes");
            Expect(StartLocationResolver.TryGet(race.Id, race.PlayableClasses[0], out StartLocationDef? loc) && loc != null && loc.ZoneCode.Length > 0,
                $"{race.Name} has no start location");
            Expect(race.HeightMeters > 1.0f && race.HeightMeters < 3.8f, $"{race.Name} height out of range");
            foreach (ClassId cls in race.PlayableClasses)
                Expect(ClassicCharacterData.GetDeities(race.Id, cls).Count > 0, $"{race.Name} {cls} has no deities");
        }
        Expect(MathF.Abs(ClassicCharacterData.GetRace(RaceId.WoodElf).HeightMeters - 2.045f) < 0.001f, "Wood Elf height must be 2.05 m");
        Expect(MathF.Abs(ClassicCharacterData.GetRace(RaceId.Human).HeightMeters - 2.454f) < 0.001f, "Human height must be 2.45 m");

        CharacterDraft draft = CharacterCreationRules.CreateDefault();
        Expect(draft.TotalBonusPoints == 0 && CharacterCreationRules.BonusAttributePoints == 20, "new drafts must have 20 unspent attribute points");
        draft.SetBonus(StatId.Dexterity, CharacterCreationRules.BonusAttributePoints);
        CharacterState state = new(draft);
        Expect(state.Level == 1 && state.ExperienceForNextLevel == 1400, $"Wood Elf Ranger level 1 should need 1400 XP (1000 x 1.4 class), got {state.ExperienceForNextLevel}");
        Expect(ClassicLeveling.XpForLevel(RaceId.Human, ClassId.Cleric, 1) == 1000, "Human Cleric level 1 should need 1000 XP");
        Expect(state.GetBaseStat(StatId.Agility) == 105, $"Wood Elf Ranger base AGI should be 105, got {state.GetBaseStat(StatId.Agility)}");

        state.AddEffect(new ActiveEffect
        {
            Id = "test_buff",
            Name = "Test Blessing",
            Source = "SelfCheck",
            DurationSeconds = 30f,
            StatModifiers = new Dictionary<StatId, int> { [StatId.Dexterity] = 10, [StatId.Stamina] = 5 },
        });
        state.Equip("selfcheck_missing_item");
        IReadOnlyList<StatModifier> dexMods = state.GetStatModifiers(StatId.Dexterity);
        Expect(dexMods.Any(m => m.SourceType == ModifierSourceType.Buff && m.Source.Contains("Test Blessing") && m.Amount == 10),
            "buff modifier missing from GetStatModifiers");
        AttributeLine dexLine = state.GetAttributeLines().First(l => l.Key == "DEX");
        Expect(dexLine.IsModified && dexLine.Tooltip.Contains("Test Blessing"), "character-sheet tooltip missing buff source");

        long before = state.Experience;
        state.AddExperience(state.ExperienceForNextLevel);
        Expect(state.Level == 2, $"expected level 2 after level 1 XP, got {state.Level} (was {before})");
        state.SetLevel(50);
        Expect(state.Level == 50 && state.ExperienceForNextLevel == 0, "SetLevel(50) failed");
        Expect(ClassicLeveling.TotalXpAtEndOfLevel(RaceId.Human, ClassId.Cleric, 50) == 175_000_000L, "Human Cleric level 50 XP should be 175,000,000");
        state.AdjustLevel(CharacterState.LevelStep.Max, false);
        Expect(state.Level == 1, "AdjustLevel(Max, false) should go to level 1");

        return (errors.Count == 0, errors.Count == 0
            ? $"characters ok: races={ClassicCharacterData.Races.Count} classes={ClassicCharacterData.Classes.Count} starts={StartLocationResolver.All.Count} xp50={ClassicLeveling.TotalXpAtEndOfLevel(RaceId.Human, ClassId.Cleric, 50)}"
            : string.Join("; ", errors));
    }
}
