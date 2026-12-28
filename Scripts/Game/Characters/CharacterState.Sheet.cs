using System.Globalization;
using CampCheck.Game.Items;

namespace CampCheck.Game.Characters;

/// <summary>One thing that a number on the character sheet is made of.</summary>
/// <param name="IsStart">It is where the number starts, not something that changes it.</param>
/// <param name="Counts">False for what a stronger one of its kind outdoes.</param>
internal sealed record StatPart(string Source, double Amount, bool IsStart = false, bool Counts = true);

/// <summary>A number on the character sheet and everything it is made of. The parts that count always add up to the total.</summary>
internal sealed class AttributeLine
{
    public required string Key { get; init; }
    public required string Label { get; init; }
    public required double Total { get; init; }
    public required IReadOnlyList<StatPart> Parts { get; init; }
    public string Note { get; init; } = "";
    public string Unit { get; init; } = "";
    public string Value => Write(Total);
    internal string Write(double value) => value.ToString("0.#", CultureInfo.InvariantCulture) + Unit;
}

public sealed partial class CharacterState
{
    /// <summary>Everything on the character sheet: attributes, run speed, health, mana, endurance, armor class, attack power, haste, resistances and weight.</summary>
    internal IReadOnlyList<AttributeLine> GetAttributeLines()
    {
        var lines = new List<AttributeLine>();
        void Add(string key, string label, double total, List<StatPart> parts, string note, string unit = "", string over = "The most there can be", string under = "The least there can be")
        {
            double rest = Math.Round(total - parts.Where(p => p.Counts).Sum(p => p.Amount), 2);
            if (rest != 0) parts.Add(new(rest < 0 ? over : under, rest));
            lines.Add(new() { Key = key, Label = label, Total = total, Parts = parts, Note = note, Unit = unit });
        }

        foreach (StatId stat in StatIds.All)
            Add(StatIds.Code(stat), StatIds.DisplayName(stat), GetStat(stat),
                [.. GetStatModifiers(stat).Select(m => new StatPart(m.Source, m.Amount, m.SourceType == ModifierSourceType.Base))],
                StatIds.Summary(stat), over: $"More than {Alternate.StatLimit(stat)} does not count");

        AddRunSpeed(Add);

        int stamina = GetStat(StatId.Stamina), agility = GetStat(StatId.Agility);
        string levels = $"Level {Level} {ClassName}";
        List<StatPart> health = [new(levels, HpContribution(0), true), .. Part($"{stamina} Stamina", HpContribution(stamina) - HpContribution(0)), .. FromItems("HP"), .. FromEffects(e => e.MaxHpModifier)];
        // The percentage is of everything before it.
        int whole = Math.Max(1, (int)health.Sum(p => p.Amount));
        health.AddRange(Part(FormattableString.Invariant($"Alternate abilities, {Alternate.HealthPercent:0.#}%"), (int)(whole * Alternate.HealthPercent / 100f)));
        Add("HP", "Health", MaxHp, health, "How much damage you can take.");

        if (ClassDef.ManaStat is { } source)
            Add("MANA", "Mana", MaxMana, [.. ManaContribution(GetStat(source)) is not 0 and var mana ? new[] { new StatPart($"{GetStat(source)} {StatIds.DisplayName(source)} at level {Level}", mana, true) } : [], .. FromItems("MANA"), .. FromEffects(e => e.MaxManaModifier)],
                ClassDef.IsHybrid && Level < 9 ? "Your class casts spells from level 9." : "What your spells cost.");
        else Add("MANA", "Mana", 0, [], "Your class does not cast spells.");

        Add("END", "Endurance", MaxEndurance, [new(levels, EnduranceContribution(0), true), .. Part($"{stamina} Stamina", EnduranceContribution(stamina) - EnduranceContribution(0)), .. FromItems("END")], "What strikes and other efforts cost.");

        int light = LightArmorClass;
        Add("AC", "Armor Class", ArmorClass, [new($"Level {Level}", 10 + Level * 2, true), .. Part($"{agility} Agility", AgilityArmorClass(agility)), .. Part("Iksar scales", ScaleArmorClass),
            .. Part(light > 0 ? "Light load" : "Heavy load", light), .. FromItems("AC"), .. FromEffects(e => e.AcModifier)], "Makes enemies miss more and hit for less.");

        Add("ATK", "Attack Power", AttackPower, [new($"Level {Level}", Level * 2, true), .. Part($"{GetStat(StatId.Strength)} Strength", GetStat(StatId.Strength)), .. FromItems("ATK"), .. FromEffects(e => e.AttackModifier)], "Makes you hit harder.");

        Add("HASTE", "Haste", HastePct, [.. Best(EquippedItems().Select(i => (i.Name, (double)i.HastePct))), .. Best(_effects.Select(e => (EffectSourceLabel(e), (double)Math.Max(0f, e.HastePct)))),
            .. Best(_effects.Select(e => (EffectSourceLabel(e), (double)Math.Min(0f, e.HastePct)))), .. Best(_effects.Select(e => (EffectSourceLabel(e), (double)e.ExtraHastePct)))],
            "How much faster you attack. Only the best item and the best spell count.", "%");

        foreach (var (code, label) in new[] { ("SV_MAGIC", "Magic"), ("SV_FIRE", "Fire"), ("SV_COLD", "Cold"), ("SV_DISEASE", "Disease"), ("SV_POISON", "Poison") })
            Add(code, label + " Resist", GetResist(code), [.. Alternate.Worth(ResistEffect(code)).SelectMany(w => Part(w.Ability.Name, w.Value)), .. FromItems(code), .. FromEffects(e => e.ResistModifiers.GetValueOrDefault(code))],
                $"Helps you to resist {label.ToLowerInvariant()} spells.");

        int worn = Load.Worn(this), packed = Load.Inside(Inventory.Root);
        // Those who are never weighed carry nothing.
        List<StatPart> burden = CarriedWeight == 0 ? [] : [.. new[] { new StatPart("Worn gear", worn / 10d, true), new StatPart("Inventory", packed / 10d, true), new StatPart("Coins", (CarriedWeight - worn - packed) / 10d, true) }.Where(p => p.Amount != 0)];
        Add("WEIGHT", "Weight", CarriedWeight / 10d, burden, $"In pounds. More than {WeightLimit / 10}, as many as you have strength, makes you slower and less agile. Ten coins weigh a pound.");
        return lines;
    }

    private void AddRunSpeed(Action<string, string, double, List<StatPart>, string, string, string, string> add)
    {
        List<StatPart> parts = [new("On foot", 100, true)];
        double before;
        if (Mount is { } mount)
        {
            parts.AddRange(Part("Mount", mount.SpeedPercent));
            before = 100 + mount.SpeedPercent;
        }
        else
        {
            var learned = Alternate.Worth(AaEffect.RunSpeed);
            parts.AddRange(Best(learned.Select(w => w.Ability.Name).Distinct().Take(1).Select(name => (name, (double)learned.Sum(w => w.Value)))
                .Concat(EquippedItems().Select(i => (i.Name, (double)i.RunSpeedPct))).Concat(_effects.Select(e => (EffectSourceLabel(e), (double)Math.Max(0f, e.RunSpeedPct))))));
            parts.AddRange(FromEffects(e => -Math.Max(0f, e.SlowPct)));
            double sum = parts.Where(p => p.Counts).Sum(p => p.Amount);
            before = Math.Clamp(sum, 10, 300);
            parts.AddRange(Part(before < sum ? "The fastest there is" : "The slowest there is", before - sum));
        }
        double total = 100 + RunSpeedPercent;
        parts.AddRange(Part(TooHeavy, total - before));
        add("RUN_SPEED", "Run Speed", total, parts, "Only the best of what makes you faster counts.", "%", "", "");
    }

    /// <summary>One part, or none when it adds nothing.</summary>
    private static IEnumerable<StatPart> Part(string source, double amount) => Math.Round(amount, 2) is not 0 and var some ? [new(source, some)] : [];

    /// <summary>What worn gear and the next meal add.</summary>
    private IEnumerable<StatPart> FromItems(string code)
        => EquippedItems().SelectMany(i => Part(i.Name, StatFrom(i, code))).Concat(_meals.SelectMany(m => Part(m.Name + " (next meal)", StatFrom(m, code))));

    private IEnumerable<StatPart> FromEffects(Func<ActiveEffect, double> amount) => _effects.SelectMany(e => Part(EffectSourceLabel(e), amount(e)));

    /// <summary>Of things that do not add up, the one furthest from zero counts. The others are listed too.</summary>
    private static IEnumerable<StatPart> Best(IEnumerable<(string Source, double Amount)> all)
        => all.Where(a => a.Amount != 0).OrderByDescending(a => Math.Abs(a.Amount)).Select((a, i) => new StatPart(a.Source, a.Amount, Counts: i == 0));
}
