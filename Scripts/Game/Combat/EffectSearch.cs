using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>What an effect is about, for the filter in debug mode. One effect can be several.</summary>
[Flags]
internal enum EffectSort
{
    Attributes = 1, Armor = 2, Resistances = 4, Health = 8, Mana = 16, Running = 32, AttackSpeed = 64, Attack = 128, Shields = 256,
    Invisibility = 512, Illusions = 1024, Sight = 2048, Control = 4096, Slowing = 8192, Other = 16384,
}

/// <summary>A lasting effect that debug mode can put on the player.</summary>
/// <param name="Ability">The class spell, song or discipline behind it. Null when only items or creatures cast it.</param>
/// <param name="Spell">Null for a discipline.</param>
/// <param name="Classes">The classes that learn it, and at which level.</param>
internal sealed record EffectDef(string Id, string Name, AbilityDef? Ability, MobSpell? Spell, IReadOnlyDictionary<string, int> Classes, bool FromItems, bool FromCreatures)
{
    internal bool IsDebuff { get; init; }
    internal EffectSort Sorts { get; init; }
    internal string Does { get; init; } = "";

    internal string Origin
    {
        get
        {
            if (Classes.Count == 0) return FromItems ? "Item" : "Creature";
            var (cls, level) = Classes.MinBy(c => c.Value);
            return EffectSearch.ClassName(cls) + (Ability?.IsSong == true ? " song " : Spell == null ? " discipline " : " ") + level;
        }
    }

    /// <summary>What it does with the strength that Make gives it at this level.</summary>
    internal string DoesAt(int level)
        => Spell == null ? Does : Math.Max(level, Classes.Values.DefaultIfEmpty(1).Min()) is var at ? ClassSpells.Describe(Spell, at, at) : "";

    /// <summary>The effect as it lands on a player of this level, or null when nothing of the spell lasts. A spell learned later has the strength of its first level.</summary>
    internal ActiveEffect? Make(int level, Random rng)
    {
        if (Spell == null) return null;
        level = Math.Max(level, Classes.Values.DefaultIfEmpty(1).Min());
        if (SpellEffects.Build(Spell, level, level, onPlayer: true, rng) is not { } effect) return null;
        if (Ability == null) return effect;
        effect.Id = Ability.IsSong ? "song:" + Ability.Id : Ability.Id;
        if (!Ability.IsSong) return effect;
        effect.Source = "Bard song";
        if (!effect.IsStun) effect.DurationSeconds = effect.RemainingSeconds = effect.HpPerTick < 0 ? Math.Max(CombatEngine.SongDurationSeconds, effect.DurationSeconds) : CombatEngine.SongDurationSeconds;
        return effect;
    }
}

/// <summary>Finds buffs and debuffs for debug mode, by name, class or what they do.</summary>
internal sealed class EffectSearch(IEnumerable<EffectDef> effects) : NameSearch<EffectDef>(Sources(effects), 1, e => e.Origin)
{
    /// <summary>Every lasting effect of the classes, items and creatures that works on a player.</summary>
    internal static EffectSearch Catalog => All.Value;
    private static readonly Lazy<EffectSearch> All = new(() => new(Collect()));

    internal static string ClassName(string code) => Enum.TryParse<ClassId>(code, true, out var id) ? ClassicCharacterData.GetClass(id).Name : code;

    private static IEnumerable<Source> Sources(IEnumerable<EffectDef> effects)
    {
        var names = new HashSet<string>();
        return effects.Select(e => new Source(e, e.Id, e.Name, names.Add(Fold(e.Name)) ? e.Name : $"{e.Name} [{e.Spell?.Id.ToString() ?? e.Id}]",
            e.Does + " " + string.Join(' ', e.Classes.Keys.Select(ClassName))));
    }

    private static IEnumerable<EffectDef> Collect()
    {
        const int petTarget = 14, top = 65;
        var creatures = MobClassDatabase.Spells.ToDictionary(s => s.Id);
        // Several classes may learn one spell.
        var learned = AbilityDatabase.All.Where(a => a.Spell != null && !a.IsAlternate).GroupBy(a => a.Spell!.Id).ToDictionary(g => g.Key, g => g.OrderBy(a => a.Level).ToArray());
        // Of those that share a name, the one that a class learns keeps it bare.
        foreach (var (id, abilities) in learned.OrderBy(l => l.Value[0].Level))
            if (Describe(abilities[0].Spell!, abilities) is { } def) yield return def;
        foreach (Discipline style in Discipline.All)
            if (AbilityDatabase.Get(style.Id) is { } ability)
                yield return new EffectDef(ability.Id, ability.Name, ability, null, new Dictionary<string, int> { [ability.ClassName] = ability.Level }, false, false) { Sorts = EffectSort.Attack, Does = ability.Description };
        foreach (MobSpell spell in ItemSpells.All.Values.Concat(creatures.Values).DistinctBy(s => s.Id).Where(s => !learned.ContainsKey(s.Id)).OrderBy(s => s.Id))
            if (Describe(spell, []) is { } def) yield return def;

        EffectDef? Describe(MobSpell spell, AbilityDef[] abilities)
        {
            if (string.IsNullOrWhiteSpace(spell.Name) || spell.TargetType == petTarget) return null;
            var classes = abilities.GroupBy(a => a.ClassName).ToDictionary(g => g.Key, g => g.Min(a => a.Level));
            var def = new EffectDef(spell.EffectId, spell.Name, abilities.FirstOrDefault(), spell, classes, ItemSpells.Get(spell.Id) != null, creatures.ContainsKey(spell.Id));
            // Looking through other eyes needs the eyes, and only a pet lends its voice.
            if (def.Make(top, new Random(1)) is not { SharesSight: false, LendsVoice: false } made) return null;
            return def with { IsDebuff = made.IsDebuff, Sorts = SortsOf(made), Does = ClassSpells.Describe(spell, classes.Values.DefaultIfEmpty(1).Min(), top) };
        }
    }

    private static EffectSort SortsOf(ActiveEffect e)
    {
        EffectSort sorts = 0;
        void Is(bool on, EffectSort sort) { if (on) sorts |= sort; }
        Is(e.StatModifiers.Any(s => s.Value != 0), EffectSort.Attributes);
        Is(e.AcModifier != 0, EffectSort.Armor);
        Is(e.ResistModifiers.Any(r => r.Value != 0), EffectSort.Resistances);
        Is(e.HpPerTick != 0 || e.MaxHpModifier != 0 || e.DeathSave != 0, EffectSort.Health);
        Is(e.ManaPerTick != 0 || e.MaxManaModifier != 0, EffectSort.Mana);
        Is(e.RunSpeedPct != 0 || e.IsLevitating || e.MountSpell != 0, EffectSort.Running);
        Is(e.HastePct != 0 || e.ExtraHastePct != 0, EffectSort.AttackSpeed);
        Is(e.AttackModifier != 0 || e.ProcSpell != 0 || e.ArcheryPct != 0 || e.HasMagicHands, EffectSort.Attack);
        Is(e.DamageShield != 0 || e.Rune != 0 || e.SpellRune != 0 || e.IsInvulnerable, EffectSort.Shields);
        Is(e.IsInvisible || e.HidesFromUndead || e.HidesFromAnimals, EffectSort.Invisibility);
        Is(e.IllusionRace != 0, EffectSort.Illusions);
        Is(e.SeesInvisible || e.NightSight != NightSight.None || e.ZoomPercent != 0, EffectSort.Sight);
        Is(e.IsRoot || e.IsMez || e.IsStun || e.IsSilence || e.IsCharm || e.IsFear || e.IsBlind, EffectSort.Control);
        Is(e.IsSnare || e.HastePct < 0 || e.SlowPct > 0, EffectSort.Slowing);
        return sorts == 0 ? EffectSort.Other : sorts;
    }
}
