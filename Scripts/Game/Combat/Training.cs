using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;

namespace CampCheck.Game.Combat;

/// <summary>
/// How skills begin, rise with use and are taught by guild masters. The rules are those of the TAKP server, the numbers come from
/// Training.json (tools/import-training.cjs). docs/reference/skill-training.md has the sources and the choices.
/// </summary>
internal static class Training
{
    private sealed record Data(Dictionary<string, int[]> Difficulty, Dictionary<int, string> Masters, Dictionary<string, string> Faydark,
        Dictionary<int, int> Scrolls, Dictionary<string, int[]> Starting);
    private static readonly Lazy<Data> Source = new(() =>
        JsonSerializer.Deserialize<Data>(Tradeskills.Workshop.Table("Training.json"), new JsonSerializerOptions(JsonSerializerDefaults.Web))!);

    /// <summary>Practice points for every new level, and for a new character.</summary>
    internal const int PointsPerLevel = 5;
    /// <summary>What guild masters teach at most: of a craft, and of a specialization.</summary>
    internal const int CraftLimit = 21, SpecializeLimit = 50;
    private const int UsualDifficulty = 7;

    /// <summary>For the checks: characters come with every skill at its cap and every spell up to level 20, as test players do.</summary>
    internal static bool FullKits;

    /// <summary>The scrolls that a new character of this class carries, by EverQuest's item numbers.</summary>
    internal static IReadOnlyList<int> StartingScrolls(ClassId cls) => Source.Value.Starting.GetValueOrDefault(AbilityDatabase.NormalizeClass(cls.ToString()), []);
    /// <summary>The spell on a scroll whose name is spelled differently from the spell's.</summary>
    internal static int? SpellOn(int scroll) => Source.Value.Scrolls.TryGetValue(scroll, out int spell) ? spell : null;

    /// <summary>The class that this character trains, or null when it is no guild master.</summary>
    internal static string? ClassTaughtBy(NpcDef npc)
        => npc.IsGuildMaster && npc.GuildClass != "" ? AbilityDatabase.NormalizeClass(npc.GuildClass)
            : npc.NpcTypeId != 0 && npc.Creature != null ? Source.Value.Masters.GetValueOrDefault(npc.NpcTypeId)
            : Source.Value.Faydark.GetValueOrDefault(npc.Name);

    // ------------------------------------------------------------------------------------------------ what a character begins with

    /// <summary>What a race can do from birth, whatever its class.</summary>
    internal static int Inborn(RaceId race, string skill) => (race, skill) switch
    {
        (RaceId.Dwarf, SkillDatabase.SenseHeading) => 50,
        (RaceId.DarkElf or RaceId.Halfling or RaceId.WoodElf, SkillDatabase.Hide) => 50,
        (RaceId.Halfling or RaceId.VahShir, SkillDatabase.Sneak) => 50,
        (RaceId.VahShir, SkillDatabase.SafeFall) => 50,
        (RaceId.Gnome, SkillDatabase.Tinkering) => 50,
        (RaceId.WoodElf or RaceId.Iksar, SkillDatabase.Forage) => 50,
        (_, SkillDatabase.Swimming) => SkillDatabase.StartingSwimming(race),
        _ => 0,
    };

    /// <summary>
    /// Every skill that the class has at level 1 can be practiced from the start. The others have to be taught first.
    /// Skills that are already there keep their value.
    /// </summary>
    internal static void Begin(CharacterState who)
    {
        string cls = who.Class.ToString();
        foreach (SkillDef skill in SkillDatabase.All)
        {
            if (who.Skills.ContainsKey(skill.Id)) continue;
            int inborn = Inborn(who.Race, skill.Id);
            // Everyone who can track does so from level 1, and it needs some skill to show anything at all.
            if (skill.Id == SkillDatabase.Track) SkillDatabase.LearnTracking(who);
            else if (inborn > 0 || SkillDatabase.GetCap(cls, 1, skill.Id) > 0) who.SetSkill(skill.Id, inborn);
        }
    }

    /// <summary>
    /// A character from before there was training keeps everything it had: skills that it could use without learning them
    /// stand at the cap of its level, and it knows the spells up to level 20 that used to come for free.
    /// </summary>
    internal static void KeepOldWays(CharacterState who)
    {
        SkillDatabase.FillMissingSkills(who);
        ProgressionHelper.LearnAutoAbilities(who, spells: true);
        (who.PracticePoints, who.PracticedLevel) = (PointsPerLevel, who.Level);
    }

    /// <summary>Five points for every level that was never reached before. Returns how many came.</summary>
    internal static int GrantPoints(CharacterState who)
    {
        int levels = who.Level - who.PracticedLevel;
        if (levels <= 0) return 0;
        who.PracticedLevel = who.Level;
        who.PracticePoints += levels * PointsPerLevel;
        return levels * PointsPerLevel;
    }

    // ------------------------------------------------------------------------------------------------ practice

    private static int Difficulty(CharacterState who, string skill)
        => Source.Value.Difficulty.TryGetValue(skill, out int[]? row) && row[(int)who.Class] is > 0 and var hard ? hard : UsualDifficulty;

    /// <summary>The attribute that helps to learn a skill: its own one, or intelligence or wisdom when those are higher.</summary>
    internal static int Aptitude(CharacterState who, string skill)
    {
        int mind = Math.Max(who.GetStat(StatId.Intelligence), who.GetStat(StatId.Wisdom));
        (StatId? Stat, bool Slow) by = skill switch
        {
            SkillDatabase.Abjuration or SkillDatabase.Alteration or SkillDatabase.Conjuration or SkillDatabase.Divination or SkillDatabase.Evocation => (null, false),
            SkillDatabase.Defense or SkillDatabase.Dodge or SkillDatabase.Parry or SkillDatabase.Riposte or SkillDatabase.Block => (StatId.Agility, true),
            SkillDatabase.Begging => (StatId.Charisma, false),
            SkillDatabase.Swimming => (StatId.Stamina, true),
            SkillDatabase.Offense or SkillDatabase.Bash or SkillDatabase.Kick or SkillDatabase.RoundKick or SkillDatabase.FlyingKick or SkillDatabase.TigerClaw
                or SkillDatabase.EagleStrike or SkillDatabase.DragonPunch or SkillDatabase.Taunt or SkillDatabase.Intimidation or SkillDatabase.Backstab
                or SkillDatabase.Disarm or SkillDatabase.DoubleAttack or SkillDatabase.DualWield => (StatId.Strength, false),
            SkillDatabase.PickLock or SkillDatabase.PickPocket or SkillDatabase.DisarmTraps or SkillDatabase.SenseTraps or SkillDatabase.SafeFall
                or SkillDatabase.Hide or SkillDatabase.Sneak or SkillDatabase.MakePoison or SkillDatabase.ApplyPoison => (StatId.Dexterity, false),
            _ when SkillDatabase.Get(skill)?.IsWeapon == true => (StatId.Dexterity, false),
            _ => (null, true),
        };
        int best = Math.Max(mind, by.Stat is { } stat ? who.GetStat(stat) : 0) - (by.Slow ? 15 : 0);
        return Math.Clamp(best, 1, 190);
    }

    /// <summary>The chance, from 0 to 1, that one use makes the skill better. A failed try teaches half as much.</summary>
    internal static double Chance(CharacterState who, string skill, int value, bool success = true, int harder = 0)
    {
        double hard = Math.Clamp(Difficulty(who, skill) + harder, 1, 34);
        double first = Math.Min(95, Aptitude(who, skill) / (hard * (success ? 1 : 2)));
        double second = 100 - Math.Min(95, value / 2.0);
        return first / 100 * second / 100;
    }

    // ------------------------------------------------------------------------------------------------ guild masters

    /// <summary>What a guild master lists: everything that the character's class can do at its level.</summary>
    internal static IEnumerable<SkillDef> Lessons(CharacterState who) => SkillDatabase.All.Where(s => SkillDatabase.GetCap(who, s.Id) > 0);

    /// <summary>What the next point costs in copper besides the practice point. The first ten are free.</summary>
    internal static int Price(int value, double markup) => value <= 10 ? 0 : (int)(Math.Pow(value - 10, 3) * markup * .01);

    /// <summary>The value after one more lesson. A new skill begins at the character's level, except the first ones of the class.</summary>
    internal static int After(CharacterState who, string skill)
        => who.KnowsSkill(skill) && who.GetSkill(skill) > 0 ? who.GetSkill(skill) + 1
            : SkillDatabase.GetCap(who.Class.ToString(), 1, skill) > 0 ? 1 : Math.Min(who.Level, SkillDatabase.GetCap(who, skill));

    private static int MostTaught(string skill) => skill switch
    {
        SkillDatabase.Brewing or SkillDatabase.Tinkering or SkillDatabase.Alchemy or SkillDatabase.Baking or SkillDatabase.Tailoring
            or SkillDatabase.Blacksmithing or SkillDatabase.Fletching or SkillDatabase.Jewelcraft or SkillDatabase.Pottery => CraftLimit,
        _ when SkillDatabase.IsSpecialization(skill) => SpecializeLimit,
        _ => int.MaxValue,
    };

    /// <summary>Why there is no lesson in this skill now, or null when there is.</summary>
    internal static string? WhyNoLesson(CharacterState who, string skill, int coins, double markup)
    {
        int cap = SkillDatabase.GetCap(who, skill), value = who.GetSkill(skill);
        if (cap <= 0) return "You cannot learn that at your level.";
        if (who.DebugSkills.ContainsKey(skill)) return "It is set by the debug tools.";
        if (value >= cap) return "You know all that your level allows.";
        if (value >= MostTaught(skill)) return "You are more skilled than I. Only practice helps you now.";
        if (who.PracticePoints <= 0) return "You have no practice points left.";
        return Price(value, markup) > coins ? "You cannot afford that." : null;
    }

    /// <summary>One lesson. False when there is none to be had.</summary>
    internal static bool Teach(CharacterState who, string skill, double markup, int coins, Func<int, bool> pay)
    {
        if (WhyNoLesson(who, skill, coins, markup) != null) return false;
        int price = Price(who.GetSkill(skill), markup), next = After(who, skill);
        if (price > 0 && !pay(price)) return false;
        who.PracticePoints--;
        who.SetSkill(skill, next);
        return true;
    }

    /// <summary>What the next point in a language costs in copper besides the practice point, or why there is none.</summary>
    internal static string? WhyNoWords(CharacterState who, int language, int coins, double markup)
    {
        if (who.Speaks(language) >= Languages.Fluent) return "You speak it fluently.";
        if (who.PracticePoints <= 0) return "You have no practice points left.";
        return Price(who.Speaks(language), markup) > coins ? "You cannot afford that." : null;
    }

    internal static bool TeachWords(CharacterState who, int language, double markup, int coins, Func<int, bool> pay)
    {
        if (!Languages.Exists(language) || WhyNoWords(who, language, coins, markup) != null) return false;
        int price = Price(who.Speaks(language), markup);
        if (price > 0 && !pay(price)) return false;
        who.PracticePoints--;
        who.SetLanguage(language, who.Speaks(language) + 1);
        return true;
    }

    /// <summary>What to tell someone who tries what they were never taught, or null when they know it.</summary>
    internal static string? Untaught(CharacterState who, string skill)
        => !who.LearnsByDoing || who.AllAbilities || SkillDatabase.Get(skill) is not { } known || who.KnowsSkill(skill) ? null
            : $"You have not learned {known.Name} yet. Your guild master can teach you.";
}
