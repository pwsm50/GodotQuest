using CampCheck.Game.Characters;
using CampCheck.Game.Combat;

namespace CampCheck.UI;

/// <summary>What the hover description says about spells, songs, abilities and the effects they leave. The same on the hotbar, in the spell book and at merchants.</summary>
internal static class AbilityCards
{
    /// <param name="key">The key that uses it from the hotbar.</param>
    /// <param name="notes">Lines of the window that shows it.</param>
    internal static Card[] For(CharacterState who, AbilityDef ability, string key = "", params string?[] notes)
    {
        var (icon, tone) = SpellBookUI.Symbol(ability);
        string about = $"{SpellBookUI.ClassLabel(ability)}  ·  Level {ability.Level}  ·  {ability.Kind}";
        var card = Fill(new Card(icon, tone, ability.Name, about, corner: key), who, ability);
        foreach (string? note in notes) card.Text(note, Card.Note);
        return [card];
    }

    /// <summary>The numbers and the description, without the heading.</summary>
    internal static Card Fill(Card card, CharacterState who, AbilityDef a)
    {
        int level = Math.Max(who.Level, a.Level);
        var facts = new List<(string, string)>();
        if (a.ManaCost > 0) facts.Add(("Mana", $"{a.ManaCost:0}"));
        facts.Add(("Cast", a.IsInstant ? "Instant" : Span(a.CastTimeSeconds)));
        if (a.RecastSeconds > .001f) facts.Add(("Recast", Span(a.RecastSeconds)));
        float lasts = a.Spell != null && !a.IsSong && a.DurationSeconds > 0 ? a.LastingAt(level).DurationSeconds : a.DurationSeconds;
        if (lasts > .001f) facts.Add(("Lasts", Span(lasts)));
        facts.Add(("Target", Target(a.TargetType)));
        if (a.InstrumentType != BardInstrument.None) facts.Add(("Skill", a.InstrumentType.ToString()));
        else if (a.School != MagicSchool.None) facts.Add(("School", a.School.ToString()));
        if (a.Spell != null && a.TargetsEnemy && a.Resist != ResistType.None) facts.Add(("Resist", a.Resist.ToString()));
        if (a.Spell != null)
        {
            // The description has the numbers for every level, these are the player's.
            // A song counts the instrument that the bard wears now.
            float power = a.IsSong && who.Class == ClassId.Bard ? SkillDatabase.SongPower(a, who) : 1f;
            if (a.DamageAt(level) > 0) facts.Add(("Damage", $"{MathF.Floor(a.DamageAt(level) * power + .01f):0}"));
            if (a.IsSong && a.TargetsEnemy && a.LastingAt(level).HpPerTick is < 0 and var wound) facts.Add(("Damage / 6 s", $"{MathF.Floor(-wound * power + .01f):0}"));
            if (a.HealAt(level) > 0) facts.Add(("Heals", $"{a.HealAt(level):0}"));
            if (a.IsSong && SpellEffects.Build(a.Spell, level, level, !a.TargetsEnemy, new Random(1), (int)MathF.Round(power * 10f)) is { } sung)
            {
                if (sung.HpPerTick > 0) facts.Add(("Health / 6 s", $"+{sung.HpPerTick}"));
                if (sung.RunSpeedPct > 0) facts.Add(("Run speed", $"+{sung.RunSpeedPct:0.#}%"));
                if (sung.AcModifier != 0) facts.Add(("AC", $"{sung.AcModifier:+0;−0}"));
                if (sung.AttackModifier != 0) facts.Add(("Attack", $"{sung.AttackModifier:+0;−0}"));
                foreach (var (stat, by) in sung.StatModifiers.Where(s => s.Value != 0)) facts.Add((StatIds.Code(stat), $"{by:+0;−0}"));
                foreach (var (code, by) in sung.ResistModifiers.Where(s => s.Value != 0)) facts.Add((code.Replace("SV_", "Resist ").ToLowerInvariant() is var name ? char.ToUpperInvariant(name[0]) + name[1..] : code, $"{by:+0;−0}"));
                if (sung.DamageShield > 0) facts.Add(("Damage shield", $"{sung.DamageShield}"));
                if (sung.Rune > 0) facts.Add(("Soaks up", $"{sung.Rune}"));
            }
        }
        else
        {
            if (a.DamageMax > 0) facts.Add(("Damage", Range(a.DamageMin, a.DamageMax)));
            if (a.HealMax > 0) facts.Add(("Heals", Range(a.HealMin, a.HealMax)));
            if (a.HpPerTick != 0) facts.Add(("Health / 6 s", $"{a.HpPerTick:+0;−0}"));
            if (a.ManaPerTick != 0) facts.Add(("Mana / 6 s", $"{a.ManaPerTick:+0;−0}"));
            if (a.RunSpeedPct != 0) facts.Add(("Run speed", $"{a.RunSpeedPct:+0.#;−0.#}%"));
            if (a.HastePct != 0) facts.Add(("Haste", $"{a.HastePct:+0.#;−0.#}%"));
            if (a.SlowPct != 0) facts.Add(("Slow", $"{a.SlowPct:0.#}%"));
            if (a.AcModifier != 0) facts.Add(("AC", $"{a.AcModifier:+0;−0}"));
            foreach (var (stat, by) in a.StatModifiers.Where(s => s.Value != 0)) facts.Add((StatIds.Code(stat), $"{by:+0;−0}"));
        }
        card.Facts(facts).Text(a.Description, Folio.Green);
        if (SpellReagents.Line(a) is { } reagents) card.Text(reagents, Folio.Gold);
        return card;
    }

    internal static Card[] For(ActiveEffect effect, string icon, int tone, string? about, params string?[] notes)
    {
        string from = string.IsNullOrWhiteSpace(effect.Source) ? "" : $"  ·  {effect.Source}";
        var card = new Card(icon, tone, string.IsNullOrWhiteSpace(effect.Name) ? effect.Id : effect.Name, (effect.IsDebuff ? "Debuff" : "Buff") + from);
        card.Text(string.Join(", ", CharacterSheetUI.EffectEffectParts(effect)), effect.IsDebuff ? Card.Bad : Folio.Green).Text(about);
        foreach (string? note in notes) card.Text(note, Card.Note);
        return [card];
    }

    private static string Range(float low, float high) => low > 0 && low != high ? $"{low:0}–{high:0}" : $"{high:0}";

    private static string Span(float seconds) => seconds < 60 ? FormattableString.Invariant($"{seconds:0.#} s")
        : TimeSpan.FromSeconds(Math.Round(seconds)) is var t && t.TotalHours >= 1 ? $"{(int)t.TotalHours} h{(t.Minutes > 0 ? $" {t.Minutes} min" : "")}"
        : $"{t.Minutes} min{(t.Seconds > 0 ? $" {t.Seconds} s" : "")}";

    internal static string Target(AbilityTarget target) => target switch
    {
        AbilityTarget.Self => "Yourself", AbilityTarget.SingleEnemy => "One enemy", AbilityTarget.SingleAlly => "One ally", AbilityTarget.Pet => "Your pet",
        AbilityTarget.PBAE => "Around you", AbilityTarget.Group => "Your group", _ => target.ToString(),
    };
}
