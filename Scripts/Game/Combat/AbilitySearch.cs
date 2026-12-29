using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

/// <summary>
/// The search of the spell book: by name, or by what a spell does in the words players use, such as "mez", "sow" or "fire resist".
/// Several words narrow it down ("group haste"). Only when neither finds anything do the words of the descriptions count.
/// </summary>
internal sealed class AbilitySearch
{
    private enum Sign { Any, Up, Down }

    /// <param name="Words">What players call it. A phrase counts as a whole.</param>
    /// <param name="Kinds">EverQuest's numbers for the effect.</param>
    /// <param name="Also">What makes other abilities fit, and those that no effect tells.</param>
    private sealed record Rule(string[] Words, int[] Kinds, Sign Sign = Sign.Any, Func<AbilityDef, bool>? Also = null)
    {
        internal bool Fits(AbilityDef a) => a.Spell is { } spell && spell.Effects.Any(e => Fits(a, spell, e)) || Also?.Invoke(a) == true;

        private bool Fits(AbilityDef a, MobSpell spell, MobSpellEffect e)
        {
            if (!Kinds.Contains(e.Kind)) return false;
            // Its strength from the level where it is learned. Speeds are percentages of normal.
            int value = e.Value(Math.Max(a.Level, 60), new Random(1)) - (e.Kind is 11 or 98 ? 100 : 0);
            return value == 0 ? Sign == Sign.Any && !Measured(e.Kind) : Sign == Sign.Any || value > 0 == (Sign == Sign.Up);
        }

        /// <summary>Nothing happens when these are zero.</summary>
        private static bool Measured(int kind) => kind is >= 0 and <= 11 or 15 or 24 or >= 46 and <= 50 or 55 or 59 or 69 or 78 or 79 or 97 or 98 or 100 or 111 or 119;
    }

    private static bool Hurts(AbilityDef a) => a.DamageMax > 0 || a.HpPerTick < 0;
    private static bool Element(AbilityDef a, ResistType type) => a.Spell != null && a.Resist == type && Hurts(a);
    private static bool Skill(AbilityDef a, params string[] names) => a.Kind == AbilityKind.Ability && names.Contains(a.Name);
    private static bool Lasts(AbilityDef a) => a.Spell is { DurationFormula: not 0 };
    private static bool Stops(AbilityDef a, bool stuns) => a.Spell?.Effects.Any(e => e.Kind is 21 or 64 && Math.Abs(e.Base) >= 100 == stuns) == true;
    private static bool Cures(AbilityDef a, params int[] kinds) => a.Spell?.Effects.Any(e => kinds.Contains(e.Kind) && (e.Kind == 20 ? !Lasts(a) : e.Base < 0)) == true;

    private static readonly Rule[] Rules =
    [
        // control
        new(["charm", "charms", "charmed"], [22]),
        new(["mes", "mez", "mezz", "mesmerize", "mesmerise", "mesmerization", "sleep", "cc"], [31]),
        new(["root", "roots", "rooted", "cc", "immobilize"], [99]),
        new(["snare", "snares"], [3], Sign.Down),
        new(["stun", "stuns", "stunned"], [], Also: a => Stops(a, true) || Skill(a, "Bash", "Slam")),
        new(["interrupt", "interrupts"], [], Also: a => Stops(a, false) || Skill(a, "Bash", "Slam")),
        new(["fear", "fears", "frighten"], [23], Also: a => Skill(a, "Intimidation")),
        new(["lull", "pacify", "calm", "soothe", "aggro range"], [18, 30, 86]),
        new(["mem blur", "memblur", "blur", "memory", "forget", "mind wipe"], [63]),
        new(["blind", "blinds", "blindness"], [], Also: a => a.HasFlag("blind")),
        new(["silence", "silences"], [96]),
        new(["dispel", "dispell", "strip", "cancel magic"], [27]),
        new(["destroy", "banish"], [41]),
        new(["taunt", "hate", "aggro", "threat"], [92, 114, 130], Also: a => a.HasFlag("taunt")),
        // speed
        new(["slow", "slows", "attack slow"], [11], Sign.Down),
        new(["haste", "attack speed"], [11, 98, 119], Sign.Up),
        new(["sow", "run", "run speed", "runspeed", "speed", "movement speed", "spirit of wolf"], [3], Sign.Up),
        new(["mount", "horse"], [Mounts.Summons]),
        // damage and healing
        new(["damage", "dmg"], [121], Also: Hurts),
        new(["nuke", "nukes", "dd", "direct damage"], [], Also: a => a.Spell != null && a.DamageMax > 0),
        new(["dot", "dots", "damage over time"], [], Also: a => a.HpPerTick < 0),
        new(["lifetap", "life tap", "tap", "drain", "leech"], [], Also: a => a.Spell is { IsLifetap: true, IsBeneficial: false }),
        new(["heal", "heals", "healing"], [CombatEngine.HealShare, 100, 150], Sign.Up, Also: a => a.HealMax > 0 || a.HpPerTick > 0 || a.HasFlag(CombatEngine.HealingFlag) || a.HasFlag(ClassSkills.BindFlag)),
        new(["hot", "heal over time", "regen", "regeneration", "hp regen", "health regen"], [100], Sign.Up, Also: a => a.HpPerTick > 0),
        new(["ds", "damage shield", "thorns"], [59]),
        new(["undead"], [], Also: a => a.Spell?.TargetType == 10),
        // cures and life
        new(["cure", "cures"], [], Also: a => Cures(a, 20, 35, 36, 116)),
        new(["cure disease"], [], Also: a => Cures(a, 35)),
        new(["cure poison"], [], Also: a => Cures(a, 36)),
        new(["cure curse", "remove curse"], [], Also: a => Cures(a, 116)),
        new(["cure blindness", "cure blind"], [], Also: a => Cures(a, 20)),
        new(["curse"], [116]),
        new(["counter", "counters"], [35, 36, 116]),
        new(["rez", "res", "resurrect", "resurrection", "revive"], [RaiseSpells.Effect], Also: a => a.HasFlag("resurrect")),
        new(["corpse", "summon corpse", "find corpse"], [77, CombatEngine.SummonCorpse]),
        new(["sacrifice"], [CombatEngine.Sacrifice]),
        // strength of body and mind
        new(["hp", "hitpoints", "hit points", "health", "max hp"], [69]),
        new(["ac", "armor", "armor class"], [1]),
        new(["atk", "attack"], [2]),
        new(["str", "strength"], [4]), new(["dex", "dexterity"], [5]), new(["agi", "agility"], [6]), new(["sta", "stamina"], [7]),
        new(["int", "intelligence"], [8]), new(["wis", "wisdom"], [9]), new(["cha", "charisma"], [10]),
        new(["stat", "stats", "attributes"], [4, 5, 6, 7, 8, 9, 10]),
        new(["mana", "max mana"], [15, 68, 97, 132]),
        new(["mana regen", "clarity", "crack", "kei"], [], Also: a => a.ManaPerTick > 0),
        new(["endurance", "fatigue"], [24]),
        // resistances. The bare element finds its damage too.
        new(["resist", "resists", "resistance", "resistances", "sv", "saves"], [46, 47, 48, 49, 50, 111]),
        new(["fire"], [46], Also: a => Element(a, ResistType.Fire)), new(["fr", "resist fire", "fire resist", "fire resistance", "sv fire"], [46, 111]),
        new(["cold"], [47], Also: a => Element(a, ResistType.Cold)), new(["cr", "resist cold", "cold resist", "cold resistance", "sv cold"], [47, 111]),
        new(["poison"], [36, 48], Also: a => Element(a, ResistType.Poison)), new(["pr", "resist poison", "poison resist", "poison resistance", "sv poison"], [48, 111]),
        new(["disease"], [35, 49], Also: a => Element(a, ResistType.Disease)), new(["dr", "resist disease", "disease resist", "disease resistance", "sv disease"], [49, 111]),
        new(["magic"], [50], Also: a => Element(a, ResistType.Magic)), new(["mr", "resist magic", "magic resist", "magic resistance", "sv magic"], [50, 111]),
        // protection
        new(["rune", "absorb", "shield"], [55, 78]),
        new(["invulnerable", "invulnerability", "invuln", "immune", "da"], [40]),
        new(["fearless", "immune to fear"], [CombatEngine.Fearless]),
        new(["screech"], [SpellEffects.Screech]),
        // seeing, hiding, looks
        new(["invis", "invisible", "invisibility"], [12, 28, 29]),
        new(["ivu", "invis to undead", "invis undead"], [28]),
        new(["iva", "invis to animals", "invis animals"], [29]),
        new(["si", "see invis", "see invisible"], [13]),
        new(["vision", "night vision", "infravision", "ultravision", "see in the dark"], [65, 66]),
        new(["zoom", "see far", "telescope"], [87]),
        new(["bind sight", "eye", "scry"], [CombatEngine.BindSight, CombatEngine.FlyingEye]),
        new(["illusion", "illusions", "disguise"], [58]),
        new(["shrink", "grow", "enlarge", "size"], [CombatEngine.ChangeSize]),
        new(["fd", "feign", "feign death"], [74], Also: a => a.HasFlag("feign")),
        new(["track", "tracking"], [], Also: a => a.IsTracking),
        new(["sense", "locate"], [CombatEngine.SenseUndead, CombatEngine.SenseSummoned, CombatEngine.SenseAnimals, CombatEngine.Sentinel, CombatEngine.TrueNorth], Also: a => a.HasFlag(ClassSkills.HeadingFlag) || a.HasFlag(ClassSkills.SenseTrapFlag)),
        // travel
        new(["port", "ports", "teleport", "travel", "translocate"], [CombatEngine.Translocate], Also: a => a.HasFlag("travel")),
        new(["evac", "evacuate", "succor"], [CombatEngine.Evacuate], Also: a => a.HasFlag("travel") && (a.Name.StartsWith("Evacuate", StringComparison.Ordinal) || a.Name.StartsWith("Succor", StringComparison.Ordinal))),
        new(["gate"], [], Also: a => a.HasFlag("travel") && a.Destination == null),
        new(["bind"], [], Also: a => a.HasFlag("bind")),
        new(["coth", "call of the hero", "summon player"], [CombatEngine.CallHero]),
        new(["blink", "shadowstep"], [42]),
        new(["lev", "levi", "levitate", "levitation", "float", "fly"], [57]),
        new(["eb", "water breathing", "enduring breath", "underwater"], [14]),
        new(["food", "drink", "food and drink"], [115]),
        new(["weather"], [CombatEngine.EndRain]),
        // pets and things
        new(["pet", "pets"], [33, 71, 106, CombatEngine.LendVoice, CombatEngine.CallCompanion, 68], Also: a => a.IsPetSummon || a.TargetType == AbilityTarget.Pet),
        new(["swarm"], [CombatEngine.Swarm]),
        new(["familiar"], [CombatEngine.ShowFamiliar]),
        new(["summon", "summons", "conjure"], [32, 33, 71, 106, CombatEngine.CallHero, CombatEngine.SummonCorpse, CombatEngine.Swarm]),
        new(["summon item", "item"], [32]),
        new(["proc", "procs", "weapon proc"], [85]),
        new(["archery", "bow"], [110]),
        new(["magic weapon", "magic fists"], [117]),
        new(["focus"], [112, 118, 124, 125, 127, 128, 129, 130, 131, 132]),
        new(["faction"], [], Also: a => a.LendsGoodwill),
        new(["discipline", "disc"], [], Also: a => Discipline.Of(a.Id) != null),
        // how it is cast
        new(["buff", "buffs"], [], Also: a => a.Spell is { IsBeneficial: true } && Lasts(a) && !a.IsDebuff),
        new(["debuff", "debuffs"], [], Also: a => a.Spell != null && Lasts(a) && a.IsDebuff),
        new(["group"], [], Also: a => a.TargetType == AbilityTarget.Group),
        new(["ae", "aoe", "area", "pbae", "pbaoe"], [], Also: a => a.TargetType == AbilityTarget.PBAE || a.Spell is { } s && (s.TargetType == CombatEngine.AreaAroundTarget || s.RainSeconds > 0)),
    ];

    /// <summary>Whether players can find an effect of this number by what it does.</summary>
    internal static bool Knows(int kind) => kind is 0 or 79 or 20 or 21 or 64 || Rules.Any(r => r.Kinds.Contains(kind));

    private static readonly char[] NoLetters = [' ', ':', '-', '.', ',', '(', ')'];
    private const int ShortWord = 4, LeastPrefix = 3;
    private readonly string _text;
    // For each word or phrase that was typed: the rules it means, none for a word that is no effect, and the word.
    private readonly List<(Rule[] Rules, string Word)> _terms = [];
    private readonly bool _shortEffect, _onlyEffects, _namesNothing;

    /// <param name="among">The abilities that the search is for.</param>
    /// <param name="label">One more thing that finds an ability, such as its class, or null.</param>
    internal AbilitySearch(string text, IEnumerable<AbilityDef> among, Func<AbilityDef, string>? label = null)
    {
        _label = label;
        _text = Fold(text);
        string[] words = _text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bool exact = true;
        for (int at = 0; at < words.Length;)
        {
            // The longest phrase first, so that "fire resist" is not fire and any resistance.
            int length = Math.Min(4, words.Length - at);
            Rule[] meant = [];
            string phrase = "";
            for (; length > 0 && meant.Length == 0; length--)
            {
                phrase = string.Join(' ', words, at, length);
                meant = Rules.Where(r => r.Words.Contains(phrase)).ToArray();
                if (meant.Length > 0) break;
            }
            if (meant.Length == 0)
            {
                (length, phrase, exact) = (1, words[at], false);
                // Still being typed.
                if (at == words.Length - 1 && phrase.Length >= LeastPrefix) meant = Rules.Where(r => r.Words.Any(w => w.StartsWith(phrase, StringComparison.Ordinal))).ToArray();
            }
            _terms.Add((meant, phrase));
            at += length;
        }
        _onlyEffects = _terms.All(t => t.Rules.Length > 0);
        _shortEffect = exact && _terms.Count == 1 && _text.Length <= ShortWord;
        _namesNothing = !_onlyEffects && !among.Any(Named);
    }

    private readonly Func<AbilityDef, string>? _label;

    internal bool Fits(AbilityDef a)
    {
        if (_text.Length == 0 || Named(a)) return true;
        if (_onlyEffects) return _terms.All(t => t.Rules.Any(r => r.Fits(a)));
        return _namesNothing && _terms.All(t => t.Rules.Any(r => r.Fits(a)) || Begins(Fold(a.Name), t.Word) || Begins(Fold(a.Description), t.Word));
    }

    /// <summary>A short word for an effect has to be a word of the name, or "mes" would find every flame and "cha" every chant.</summary>
    private bool Named(AbilityDef a)
    {
        string name = Fold(a.Name);
        return (_shortEffect ? name.Split(NoLetters).Contains(_text) : name.Contains(_text, StringComparison.Ordinal)) || _label != null && Fold(_label(a)).Contains(_text, StringComparison.Ordinal);
    }

    private static bool Begins(string text, string word)
    {
        for (int at = text.IndexOf(word, StringComparison.Ordinal); at >= 0; at = text.IndexOf(word, at + 1, StringComparison.Ordinal))
            if (at == 0 || !char.IsLetterOrDigit(text[at - 1])) return true;
        return false;
    }

    /// <summary>Case, apostrophes and extra spaces do not matter.</summary>
    private static string Fold(string text) => string.Join(' ', text.Replace("'", "").Replace("`", "").Replace("’", "").ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
