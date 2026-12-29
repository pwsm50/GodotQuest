using CampCheck.Game.Combat;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The search of the spell book finds effects in the words of players. Part of CAMP_CHECK_ITEMFX_ONLY=texts.</summary>
internal static class AbilitySearchChecks
{
    internal static void Rules(Action<bool, string> Check)
    {
        var all = AbilityDatabase.All;
        List<AbilityDef> Find(string text, string? cls = null)
        {
            var among = all.Where(a => cls == null || a.ClassName == cls).ToList();
            var search = new AbilitySearch(text, among);
            return among.Where(search.Fits).ToList();
        }
        // Every spell with the effect is there, and nothing else but names with that word.
        void Exactly(string text, Func<AbilityDef, bool> has)
        {
            var found = Find(text);
            var missing = all.Where(a => has(a) && !found.Contains(a)).Select(a => a.Name).Distinct().ToList();
            var extra = found.Where(a => !has(a) && !(" " + a.Name).Contains(" " + text, StringComparison.OrdinalIgnoreCase)).Select(a => a.Name).Distinct().ToList();
            Check(found.Count > 0 && missing.Count == 0 && extra.Count == 0, $"\"{text}\" finds {found.Count}: {string.Join(", ", found.Select(a => a.Name).Distinct().Take(6))}"
                + (missing.Count > 0 ? "; missing " + string.Join(", ", missing.Take(8)) : "") + (extra.Count > 0 ? "; wrong " + string.Join(", ", extra.Take(8)) : ""));
        }
        Exactly("Charm", a => a.Spell?.Has(22) == true);
        foreach (string word in new[] { "Mes", "mez" }) Exactly(word, a => a.Spell?.Has(31) == true);
        Exactly("root", a => a.HasFlag("root"));
        Exactly("snare", a => a.HasFlag("snare"));
        Exactly("slow", a => a.Spell?.Effects.Any(e => e.Kind == 11 && e.Base is > 0 and < 100) == true);
        Exactly("haste", a => a.HastePct > 0 || a.ExtraHastePct > 0);
        Exactly("sow", a => a.RunSpeedPct > 0);
        Exactly("port", a => a.HasFlag("travel") || a.Spell?.Has(CombatEngine.Translocate) == true);
        Exactly("rez", a => a.HasFlag("resurrect") || a.Spell?.Has(RaiseSpells.Effect) == true);
        Exactly("fire resist", a => a.ResistModifiers.GetValueOrDefault("SV_FIRE") != 0);
        Exactly("dot", a => a.HpPerTick < 0);
        Exactly("invis", a => a.Spell?.Has(12, 28, 29) == true);

        // The abilities' own flags leave out what no longer works on the highest creatures, such as Charm.
        var loose = all.Where(a => a.Spell?.Has(22, 23, 31) == true && !UI.SpellBookUI.CategoriesFor(a).Contains("Crowd Control")).Select(a => a.Name).Distinct().ToList();
        Check(loose.Count == 0, "charms, fears and sleeps are in the category Crowd Control" + (loose.Count == 0 ? "" : ", but not " + string.Join(", ", loose)));

        foreach (string word in new[] { "stun", "fear", "lull", "blur", "dispel", "nuke", "heal", "hot", "lifetap", "cure poison", "str", "cha", "ac", "hp", "mana", "clarity", "mr", "fire", "rune", "ds", "lev", "eb", "illusion", "pet", "evac", "gate", "fd", "snar", "group haste", "ae stun", "weapon" })
        {
            var found = Find(word).Select(a => a.Name).Distinct().ToList();
            Check(found.Count > 0, $"\"{word}\" finds {found.Count}: {string.Join(", ", found.Take(14))}");
        }
        Check(Find("Charm", "ENCHANTER").Count > 1 && Find("Mes", "BARD").Count > 0, "in the books of enchanters and bards: " + string.Join(", ", Find("Charm", "ENCHANTER").Concat(Find("Mes", "BARD")).Select(a => a.Name)));
        Check(Find("chant of battle").All(a => a.Name == "Chant of Battle") && Find("chant of battle").Count > 0, "a full name finds that spell alone");
        Check(Find("selos").Count > 0 && Find("flames").Any(a => a.Name.Contains("Flames")) && Find("qqzz").Count == 0 && Find(" ").Count == all.Count, "names work without apostrophes, nonsense finds nothing, no text finds all");
        // Whatever a name search found before is still there, except for short words of effects.
        var lost = all.Select(a => a.Name).Distinct().Where(n => Find(n, null).All(a => a.Name != n)).ToList();
        Check(lost.Count == 0, "every spell is found by its own name" + (lost.Count == 0 ? "" : ", but not " + string.Join(", ", lost.Take(10))));

        var told = all.Select(a => a.Spell).OfType<MobSpell>().DistinctBy(s => s.Id)
            .SelectMany(s => s.Effects.Select(e => (e.Kind, s.Name, Text: ClassSpells.Describe(s with { Effects = [e], TargetType = 5 }, 60, 60))));
        var unknown = told.Where(t => t.Text != "" && !AbilitySearch.Knows(t.Kind)).GroupBy(t => t.Kind).Select(g => $"{g.Key} ({g.First().Name}: {g.First().Text})").ToList();
        Check(unknown.Count == 0, "every effect with a description has a word in AbilitySearch" + (unknown.Count == 0 ? "" : ", but not " + string.Join("; ", unknown)));
    }
}
