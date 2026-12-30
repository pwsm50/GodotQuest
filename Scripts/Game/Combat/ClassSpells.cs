using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>EverQuest's own spells of the player classes, from ClassSpells.json (written by tools/import-class-spells.cjs), and from
/// PetSpells.json (written by hand) those for pets that the tool leaves out.
/// Sources and rules are in docs/reference/class-spells.md.</summary>
internal static class ClassSpells
{
    internal sealed record Row(MobSpell Spell, int Skill, int Icon, IReadOnlyDictionary<string, int> Classes, IReadOnlyDictionary<string, int> Eras)
    {
        /// <summary>The expansion with which the class got the spell.</summary>
        internal int Era(string className) => Eras.GetValueOrDefault(className);
        /// <summary>The lowest level at which any class learns it.</summary>
        internal int Level { get; } = Classes.Values.DefaultIfEmpty().Min();
    }

    /// <summary>What these were called before. Characters, hotbars and chosen icons still use it.</summary>
    private static readonly Dictionary<string, string> ShortIds = new()
    {
        ["bard_jaxans_jig_o_vigor"] = "bard_jaxans_jig", ["bard_lyssas_locating_lyric"] = "bard_lyssas_lyric", ["bard_jonthans_whistling_warsong"] = "bard_jonthans_warsong",
        ["bard_kelins_lugubrious_lament"] = "bard_kelins_lament", ["bard_bruscos_boastful_bellow"] = "bard_bruscos_bellow", ["bard_kelins_lucid_lullaby"] = "bard_kelins_lullaby",
        ["bard_denons_disruptive_discord"] = "bard_denons_discord", ["bard_largos_melodic_binding"] = "bard_largos_binding", ["bard_tuyens_chant_of_flame"] = "bard_tuyens_flame",
        ["bard_mcvaxius_berserker_crescendo"] = "bard_mcvaxius_crescendo", ["bard_tuyens_chant_of_frost"] = "bard_tuyens_frost", ["bard_selos_chords_of_cessation"] = "bard_selos_cessation",
        ["enchanter_whirl_till_you_hurl"] = "enchanter_whirl",
    };

    internal const string PetPrefix = "spell:";
    private const int SelfTarget = 6, GroupTarget = 3, AroundCaster = 4, PetTarget = 14;

    private static readonly Lazy<(Dictionary<int, Row> Rows, Dictionary<string, ItemPet> Pets, Dictionary<string, Row> Named)> Loaded = new(Load);

    internal static IReadOnlyCollection<Row> All => Loaded.Value.Rows.Values;
    internal static Row? Get(int id) => Loaded.Value.Rows.GetValueOrDefault(id);
    /// <summary>The spell of this name that the class learns, whatever its punctuation.</summary>
    internal static Row? Named(string className, string name) => Loaded.Value.Named.GetValueOrDefault(className + " " + Plain(name));
    /// <summary>The creature behind a pet template of this file.</summary>
    internal static ItemPet? Pet(string templateId)
        => templateId.StartsWith(PetPrefix, StringComparison.Ordinal) ? Loaded.Value.Pets.GetValueOrDefault(templateId[PetPrefix.Length..]) : null;

    internal static string Plain(string name) => string.Concat(name.Where(char.IsLetterOrDigit)).ToLowerInvariant();

    private static (Dictionary<int, Row>, Dictionary<string, ItemPet>, Dictionary<string, Row>) Load()
    {
        var rows = new Dictionary<int, Row>();
        var named = new Dictionary<string, Row>();
        var pets = new Dictionary<string, ItemPet>();
        Read("ClassSpells.json", rows, named, pets);
        Read("PetSpells.json", rows, named, pets);
        return (rows, pets, named);
    }

    private static void Read(string file, Dictionary<int, Row> rows, Dictionary<string, Row> named, Dictionary<string, ItemPet> pets)
    {
        using var stream = typeof(ClassSpells).Assembly.GetManifestResourceStream(file) ?? throw new InvalidOperationException(file + " is not embedded");
        using var json = JsonDocument.Parse(stream);
        foreach (JsonProperty entry in json.RootElement.GetProperty("spells").EnumerateObject())
        {
            JsonElement row = entry.Value;
            var classes = row.GetProperty("classes").EnumerateObject().ToDictionary(c => c.Name, c => c.Value.GetInt32());
            var made = new Row(MobClassDatabase.ReadSpell(int.Parse(entry.Name), row), row.GetProperty("skill").GetInt32(), row.GetProperty("icon").GetInt32(),
                classes,
                row.TryGetProperty("eras", out JsonElement eras) ? eras.EnumerateObject().ToDictionary(e => e.Name, e => e.Value.GetInt32()) : new Dictionary<string, int>());
            rows[made.Spell.Id] = made;
            // Some spells share a name. The one learned first counts.
            foreach (string cls in classes.Keys)
                if (!named.TryGetValue(cls + " " + Plain(made.Spell.Name), out Row? twin) || classes[cls] < twin.Classes[cls]) named[cls + " " + Plain(made.Spell.Name)] = made;
        }
        foreach (JsonProperty pet in json.RootElement.GetProperty("pets").EnumerateObject())
        {
            int[] n = pet.Value.EnumerateArray().Select(v => v.GetInt32()).ToArray();
            pets[pet.Name] = new ItemPet(n[0], n[1], n[2], n[3], n[4], n[5]);
        }
    }

    // ------------------------------------------------------------------------------------------------ as abilities

    /// <summary>The spell as an ability of one class. Its numbers run from the level where it is learned to the highest of its expansion.</summary>
    /// <param name="taken">Whether an older ability has this id already.</param>
    internal static AbilityDef Ability(Row row, string className, int level, Func<string, bool> taken)
    {
        MobSpell spell = row.Spell;
        bool song = className == "BARD";
        int top = ClassicLeveling.MaxLevelOf(row.Era(className));
        BardInstrument instrument = row.Skill switch { 12 => BardInstrument.Brass, 49 => BardInstrument.Stringed, 54 => BardInstrument.Wind, 70 => BardInstrument.Percussion, _ => BardInstrument.Singing };
        MagicSchool school = row.Skill switch { 4 => MagicSchool.Abjuration, 14 => MagicSchool.Conjuration, 18 => MagicSchool.Divination, 24 => MagicSchool.Evocation, _ => MagicSchool.Alteration };
        ActiveEffect? lasting = SpellEffects.Build(spell, top, top, spell.IsBeneficial, new Random(1));
        var (hurtLow, healLow) = Direct(spell, level);
        var (hurtHigh, healHigh) = Direct(spell, top);
        var flags = new List<string>();
        void Flag(bool on, string flag) { if (on) flags.Add(flag); }
        if (lasting != null)
        {
            Flag(lasting.IsRoot, "root"); Flag(lasting.IsMez, "mez"); Flag(lasting.IsStun, "stun"); Flag(lasting.IsCharm, "charm"); Flag(lasting.IsFear, "fear");
            Flag(lasting.IsLull, "lull"); Flag(lasting.IsSilence, "silence"); Flag(lasting.IsSnare, "snare"); Flag(lasting.IsBlind, "blind");
            Flag(lasting.IsInvisible || lasting.HidesFromUndead || lasting.HidesFromAnimals || lasting.NightSight != NightSight.None || lasting.IllusionRace != 0 || lasting.IsInvulnerable, "utility");
        }
        Flag(spell.Has(74), "feign");
        Flag(spell.Has(27), "dispel");
        Flag(spell.Effects.Any(e => e.Kind == 35 && e.Base < 0), "cure_disease");
        Flag(spell.Effects.Any(e => e.Kind == 36 && e.Base < 0), "cure_poison");
        Flag(spell.Effects.Any(e => e.Kind == 116 && e.Base < 0), "cure_curse");
        if (lasting == null && flags.Count == 0 && healHigh <= 0 && hurtHigh <= 0 && spell.PetType == "") flags.Add("utility");
        string id = className.ToLowerInvariant() + "_" + string.Concat(spell.Name.ToLowerInvariant().Replace(' ', '_').Where(c => c == '_' || char.IsLetterOrDigit(c)));
        return new AbilityDef
        {
            Id = taken(id) ? id + "_spell" : ShortIds.GetValueOrDefault(id, id),
            Name = spell.Name, ClassName = className, Level = level, Era = row.Era(className), Kind = song ? AbilityKind.Song : AbilityKind.Spell, Spell = spell,
            TargetType = spell.TargetType switch
            {
                SelfTarget => AbilityTarget.Self,
                GroupTarget => AbilityTarget.Group,
                AroundCaster => AbilityTarget.PBAE,
                PetTarget => AbilityTarget.Pet,
                // Nothing lands on whoever the caster looks through, or whom the sentinel watches.
                _ when spell.Has(CombatEngine.BindSight) || spell.Has(CombatEngine.Sentinel) => AbilityTarget.Self,
                // A necromancer mends their own skeleton. Calming and stripping magic are kind only by the book.
                10 when healHigh > 0 && spell.IsBeneficial => AbilityTarget.Pet,
                _ => spell.IsBeneficial && !spell.Has(18, 27, 30, 63, 86) ? AbilityTarget.SingleAlly : AbilityTarget.SingleEnemy,
            },
            ManaCost = song ? 0 : spell.Mana, CastTimeSeconds = song ? CombatEngine.SongCastSeconds : spell.CastSeconds, RecastSeconds = song ? 0 : spell.RecastSeconds,
            DurationSeconds = lasting == null ? 0f : song ? lasting.HpPerTick < 0 ? Math.Max(CombatEngine.SongDurationSeconds, lasting.DurationSeconds) : CombatEngine.SongDurationSeconds : lasting.DurationSeconds,
            School = song ? MagicSchool.None : school, SkillId = song ? instrument.ToString() : school.ToString(), InstrumentType = song ? instrument : BardInstrument.None,
            DamageMin = Math.Min(hurtLow, hurtHigh), DamageMax = hurtHigh, HealMin = Math.Min(healLow, healHigh), HealMax = healHigh,
            HpPerTick = lasting?.HpPerTick ?? 0, ManaPerTick = lasting?.ManaPerTick ?? 0, RunSpeedPct = lasting?.RunSpeedPct ?? 0f, HastePct = lasting?.HastePct ?? 0f,
            ExtraHastePct = lasting?.ExtraHastePct ?? 0f, SlowPct = lasting?.SlowPct ?? 0f, AcModifier = lasting?.AcModifier ?? 0, StatModifiers = lasting?.StatModifiers ?? new(), ResistModifiers = lasting?.ResistModifiers ?? new(),
            Flags = flags, PetTemplateId = spell.PetType == "" || spell.Has(CombatEngine.Swarm) ? "" : PetPrefix + spell.PetType, Resist = spell.Resist, IsDebuff = !spell.IsBeneficial || spell.Has(18, 30, 63, 86),
            Description = Describe(spell, level, level),
        };
    }

    /// <summary>Damage and healing at the moment the spell lands. A spell that takes life does both.</summary>
    internal static (int Damage, int Healing) Direct(MobSpell spell, int level)
    {
        var steady = new Random(1);
        int sum = spell.Effects.Where(e => e.Kind == 79 || e.Kind == 0 && spell.DurationFormula == 0).Sum(e => e.Value(level, steady));
        // A share of the target's health, up to a limit.
        sum += spell.Effects.Where(e => e.Kind == CombatEngine.HealShare).Sum(e => e.Max);
        return sum > 0 ? (0, sum) : (-sum, spell.IsLifetap ? -sum : 0);
    }

    /// <summary>What the spell does. For the player give one level, so that every number is exact. Two levels are for creatures of several levels.</summary>
    /// <param name="tenths">What the bard's instrument makes of a song, in tenths.</param>
    /// <param name="faster">Percent of running that the singer's own abilities add to a running song.</param>
    internal static string Describe(MobSpell spell, int from, int to, int tenths = 10, int faster = 0)
    {
        bool lasts = spell.DurationFormula != 0;
        var parts = new List<string>();
        foreach (MobSpellEffect fx in spell.Effects)
        {
            int At(int level, bool most)
            {
                // The only real range: this strength is rolled anew with every cast.
                int value = fx.IsRolled ? Math.Sign(fx.Base) * (most ? Math.Abs(fx.Max) : Math.Abs(fx.Base) + 1) : fx.Value(level, new Random(1));
                if (SpellEffects.InstrumentsReach(fx.Kind)) value = value * tenths / 10;
                return fx.Kind != 3 ? value : value < 0 ? Math.Max(-SpellEffects.MostSnare, value) : value + faster;
            }
            int low = At(from, false), high = At(to, true);
            string Span(Func<int, int> of) { int a = of(low), b = of(high); return a == b ? $"{a}" : $"{a} to {b}"; }
            string size = Span(Math.Abs), sign = high >= 0 ? "+" : "−", more = high >= 0 ? "more" : "less";
            string? part = fx.Kind switch
            {
                98 => $"+{Span(v => v - 100)}% attack speed on top of other haste", 119 => $"+{size}% attack speed on top of other haste",
                CombatEngine.HealShare => $"heals {fx.Base}% of all health, up to {fx.Max}", 92 => high >= 0 ? "makes the target furious with the caster" : "makes the target less angry",
                100 => $"heals {size} every six seconds", 111 => $"{sign}{size} resistance to everything",
                0 when lasts && fx.Formula == SpellEffects.Growing => "does more damage with every six seconds",
                0 when lasts => high >= 0 ? $"heals {size} every six seconds" : $"does {size} damage every six seconds",
                0 or 79 => high >= 0 ? $"heals {size}" : $"does {size} damage",
                1 => $"{sign}{Span(v => Math.Abs(v / 3))} armor",
                2 => $"{sign}{size} attack",
                3 => $"{sign}{size}% run speed",
                4 => $"{sign}{size} strength", 5 => $"{sign}{size} dexterity", 6 => $"{sign}{size} agility", 7 => $"{sign}{size} stamina",
                8 => $"{sign}{size} intelligence", 9 => $"{sign}{size} wisdom", 10 => $"{sign}{size} charisma",
                11 => high >= 100 ? $"+{Span(v => v - 100)}% attack speed" : $"−{Span(v => 100 - v)}% attack speed",
                12 => "invisible to most creatures", 13 => "sees the invisible", 14 => "breathes under water", 28 => "unseen by the undead", 29 => "unseen by animals", 41 => "destroys a creature up to level 52 without a reward", 77 => "tells where your corpse lies", 115 => "needs no food or drink",
                CombatEngine.SenseUndead => "turns the caster to the nearest undead", CombatEngine.SenseSummoned => "turns the caster to the nearest summoned creature", CombatEngine.SenseAnimals => "turns the caster to the nearest animal",
                CombatEngine.BindSight when spell.TargetType == PetTarget => "looks through the servant's eyes until the caster moves", CombatEngine.BindSight => "looks through the target's eyes until the caster moves",
                CombatEngine.LendVoice => "what the caster says comes from the servant",
                CombatEngine.CallCompanion => "brings the servant to the caster and ends its fight", CombatEngine.Fearless => "nothing frightens the target", CombatEngine.ShowFamiliar => "a familiar walks along",
                CombatEngine.Swarm => $"calls a creature that fights the target for {fx.Max} seconds",
                CombatEngine.TrueNorth => "turns the caster north", CombatEngine.FlyingEye => "sends out a flying eye to look through",
                CombatEngine.Sentinel => "tells when a creature comes to this place", CombatEngine.CallHero => "brings a group member of the zone to the caster", CombatEngine.Evacuate => "takes the target to the safe place of the zone",
                CombatEngine.ChangeSize when spell.TargetType == PetTarget => $"makes the servant {(high < 100 ? "smaller" : "bigger")}", CombatEngine.ChangeSize => $"makes the target {(high < 100 ? "smaller" : "bigger")} until they change zones", CombatEngine.SummonCorpse => $"brings the corpse of the caster or of a targeted group member up to level {fx.Base} from anywhere in the zone",
                CombatEngine.EndRain => "ends rain and snow", CombatEngine.Sacrifice => "kills a willing player of level 46 to 60 and leaves an Essence Emerald",
                CombatEngine.Translocate => spell.Destination is { } to_ ? $"sends a willing player to {Content.ZoneExits.NameOf(to_.Zone)}" : "sends a willing player home",
                78 => $"soaks up {size} damage from spells", 110 => $"arrows do {size}% more damage", 112 => $"{sign}{size} casting skill", 114 => $"creatures mind {size}% {more} what the target does",
                117 => "every weapon and fist counts as magic", 118 => "songs without an instrument are stronger", 121 => $"does {size} damage to the creature with each of its hits",
                124 => $"spells do up to {fx.Base}% more damage", 125 => $"spells heal up to {fx.Base}% more", 127 => $"casts {fx.Base}% faster", 128 => $"spells last {fx.Base}% longer", 129 => $"spells reach {fx.Base}% farther", 130 => $"spells and bashes anger creatures up to {Math.Abs(fx.Base)}% {(fx.Base < 0 ? "less" : "more")}", 131 => $"{fx.Base}% chance to keep a reagent", 132 => $"spells cost up to {fx.Base}% less mana",
                150 => $"may heal {(fx.Base >= 2 ? 8000 : 300)} health at the edge of death", 116 when fx.Base < 0 => "lifts curses",
                15 when lasts => $"{sign}{size} mana every six seconds", 15 => high >= 0 ? $"gives {size} mana" : $"takes {size} mana",
                18 => "calms", 24 => high <= 0 ? $"gives {size} endurance" : $"takes {size} endurance", 30 or 86 => "makes a creature less watchful", 20 => lasts ? "blinds" : "cures blindness", 21 or 64 when Math.Abs(fx.Base) < 100 => "interrupts a spell", 21 or 64 => $"stuns for {Math.Abs(fx.Base) / 1000f:0.#} seconds", 22 => "charms", 23 => "frightens",
                27 => "removes magic", 31 => "puts to sleep", 32 => $"makes {ItemDatabase.Get(DroppedItems.FindId(fx.Base) ?? "")?.Name ?? "an item"}",
                33 or 71 or 106 => Loaded.IsValueCreated && Loaded.Value.Pets.TryGetValue(spell.PetType, out ItemPet? pet) ? $"calls a servant of level {pet.Level}" : "calls a servant",
                35 when fx.Base < 0 => "cures disease", 36 when fx.Base < 0 => "cures poison", 40 => "nothing can harm the target, who cannot act either", 42 => "moves a short way",
                46 => $"{sign}{size} resistance to fire", 47 => $"{sign}{size} resistance to cold", 48 => $"{sign}{size} resistance to poison",
                49 => $"{sign}{size} resistance to disease", 50 => $"{sign}{size} resistance to magic",
                55 => $"soaks up {size} damage", 57 => "floats", 58 => "looks like something else", 59 => $"hurts attackers for {size}", 63 => "makes the target forget",
                65 or 66 => "sees in the dark", 68 => "sends the servant back for its mana", 69 => $"{sign}{size} maximum health", 74 => "looks dead", 85 => "gives the weapon a spell of its own",
                87 => "sees farther", 96 => "silences", 97 => $"{sign}{size} maximum mana", 99 => "roots to the spot", _ => null,
            };
            if (part != null && !parts.Contains(part)) parts.Add(part);
        }
        if (spell.IsLifetap) parts.Add(spell.IsBeneficial ? "at the caster's own expense" : "for the caster's own good");
        if (spell.TargetType is 9 or 10 or 11 or 16 or 17 or 18) parts.Add(spell.TargetType switch { 9 => "only animals", 10 => "only the undead", 16 => "only plants", 17 => "only giants", 18 => "only dragons", _ => "only summoned creatures" });
        if (spell.TargetType == CombatEngine.AreaAroundTarget) parts.Add("around the target");
        string text = string.Join(", ", parts);
        return text.Length == 0 ? "" : char.ToUpperInvariant(text[0]) + text[1..] + ".";
    }
}

/// <summary>Which of two spells wins when both change the same thing, as EverQuest decides it: slot by slot.</summary>
internal static class SpellStacking
{
    internal enum Outcome { Apart, Stronger, Weaker }

    /// <summary>Effects that two spells cannot both have in the same slot.</summary>
    internal static bool Competes(int kind) => kind is 0 or 1 or 2 or 3 or >= 4 and <= 11 or 15 or >= 46 and <= 50 or 55 or 58 or 59 or 69 or 85 or 97 or 98 or 100 or 111 or 119;

    /// <summary>How the new effect fares against one that is there. Equal strength counts as stronger, so that a spell can be renewed.</summary>
    internal static Outcome Compare(ActiveEffect there, ActiveEffect next)
    {
        if (there.IsDebuff != next.IsDebuff || there.IsPermanent) return Outcome.Apart;
        bool meets = false;
        foreach (int[] line in next.Lines)
            foreach (int[] other in there.Lines)
            {
                if (line[0] != other[0] || line[1] != other[1]) continue;
                if (line[2] < other[2]) return Outcome.Weaker;
                meets = true;
            }
        // Selo's Accelerando is as fast as the Song of Travel, but would take the floating and hiding away with it.
        if (meets && (there.IsLevitating && !next.IsLevitating || there.IsInvisible && !next.IsInvisible) && there.RunSpeedPct > 0f && there.RunSpeedPct >= next.RunSpeedPct
            && there.Id.StartsWith("song:", StringComparison.Ordinal) && next.Id.StartsWith("song:", StringComparison.Ordinal)) return Outcome.Weaker;
        return meets ? Outcome.Stronger : Outcome.Apart;
    }

    /// <summary>Whether it takes one of a player's places. What is worn, learned or drunk does not, nor does a discipline, which has a place of its own.</summary>
    internal static bool TakesPlace(ActiveEffect e)
        => !e.IsWorn && !(e.IsStun && e.Lines.Length == 0) && e.Source is not ("Skill" or "Discipline" or "Alternate advancement" or "Alcohol" or "Gear");

    internal static int Taken(IEnumerable<ActiveEffect> effects) => effects.Count(TakesPlace);

    private static bool IsWoundingSong(ActiveEffect e) => e.HpPerTick < 0 && e.Id.StartsWith("song:", StringComparison.Ordinal) && AbilityDatabase.ForEffect(e.Id) != null;

    internal static bool Place(List<ActiveEffect> effects, ActiveEffect next) => Place(effects, next, int.MaxValue, out _);

    /// <summary>
    /// Puts the effect in the list in place of what it outdoes. False when something stronger is there, or when all places are
    /// taken. A harmful effect then takes the place of the first helpful one instead.
    /// </summary>
    internal static bool Place(List<ActiveEffect> effects, ActiveEffect next, int places, out ActiveEffect? pushedOut)
    {
        pushedOut = null;
        bool Same(ActiveEffect e) => string.Equals(e.Id, next.Id, StringComparison.OrdinalIgnoreCase);
        // One illusion ends another as it lands, so it needs no place of its own.
        bool Replaced(ActiveEffect e) => Same(e) || Compare(e, next) == Outcome.Stronger || next.IllusionRace != 0 && e.IllusionRace != 0;
        if (effects.Any(e => !Same(e) && Compare(e, next) == Outcome.Weaker)) return false;
        if (TakesPlace(next) && Taken(effects.Where(e => !Replaced(e))) >= places)
        {
            pushedOut = next.IsDebuff ? effects.FirstOrDefault(e => TakesPlace(e) && !e.IsDebuff) : null;
            if (pushedOut == null) return false;
            effects.Remove(pushedOut);
        }
        // A wounding song bites at once where it is new. Sung again it keeps its time, so that singing faster wounds no faster.
        next.BiteIn = IsWoundingSong(next) ? effects.Where(Replaced).Max(e => e.BiteIn) ?? 0f : null;
        effects.RemoveAll(e => !Same(e) && Compare(e, next) == Outcome.Stronger);
        int index = effects.FindIndex(Same);
        if (index >= 0) effects[index] = next;
        else effects.Add(next);
        return true;
    }
}
