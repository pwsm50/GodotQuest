using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>The skills a character uses with a button: who has them, from which level, and how often they work. docs/reference/class-skills.md.</summary>
internal static class ClassSkills
{
    internal const string EvadeId = "rogue_evade", BindWoundId = "skill_bind_wound", SenseHeadingId = "skill_sense_heading", BeggingId = "skill_begging";
    internal const string SneakEffect = "skill:sneak", HideEffect = "skill:hide", DisarmEffect = "skill:disarmed";

    /// <summary>Works on without the character being noticed.</summary>
    internal const string Quiet = "quiet";
    internal const string SneakFlag = "sneak", HideFlag = "hide", EvadeFlag = "evade", DisarmFlag = "disarm", BindFlag = "bandage", HeadingFlag = "heading",
        BegFlag = "beg", StealFlag = "steal", SenseTrapFlag = "sensetrap", DisarmTrapFlag = "disarmtrap";
    /// <summary>Needs the zone around the character, so the engine leaves it and its practice to GameplaySession.</summary>
    internal const string ZoneFlag = "zone";

    internal static void Register()
    {
        ForClasses(SkillDatabase.Sneak, "sneak", 10, "Move quietly and slowly. Creatures you are not in front of do not notice you. Use it again to walk normally.", SneakFlag, Quiet);
        ForClasses(SkillDatabase.Hide, "hide", 10, "Hide in the shadows while you stand still. Rogues who sneak can also move.", HideFlag, Quiet);
        ForClasses(SkillDatabase.PickPocket, "pick_pocket", 10, "Steal coins or a small item from a person beside you. They may notice.", StealFlag, ZoneFlag);
        ForClasses(SkillDatabase.Disarm, "disarm", 12, "Try to knock the weapon out of your target's hand.", DisarmFlag);
        ForClasses(SkillDatabase.FeignDeath, "feign_death", 10, "Fall to the ground and appear dead. Move or attack to get up.", "feign");
        ForClasses(SkillDatabase.SenseTraps, "sense_traps", 10, "Look for traps nearby.", SenseTrapFlag, ZoneFlag, Quiet);
        ForClasses(SkillDatabase.DisarmTraps, "disarm_traps", 10, "Make a trap beside you harmless for a while.", DisarmTrapFlag, ZoneFlag, Quiet);
        Add(EvadeId, "ROGUE", "Evade", FirstLevel("ROGUE", SkillDatabase.Hide), SkillDatabase.Hide, 10, "Hide in the middle of a fight, so that your enemies turn to somebody else. Stop attacking first.", EvadeFlag, Quiet);
        Add(BindWoundId, "ALL", "Bind Wound", 1, SkillDatabase.BindWound, 0, "Bandage yourself or a friend for 10 seconds. Works up to half of their health, or 70% with great skill.", BindFlag);
        Add(SenseHeadingId, "ALL", "Sense Heading", 1, SkillDatabase.SenseHeading, 3, "Find out which way you are facing.", HeadingFlag, Quiet);
        Add("race_hide", "ALL", "Hide", 1, SkillDatabase.Hide, 10, "Hide in the shadows while you stand still.", HideFlag, Quiet, InbornFlag);
        Add("race_sneak", "ALL", "Sneak", 1, SkillDatabase.Sneak, 10, "Move quietly and slowly. Creatures you are not in front of do not notice you. Use it again to walk normally.", SneakFlag, Quiet, InbornFlag);
        Add(BeggingId, "ALL", "Beg", 1, SkillDatabase.Begging, 10, "Ask a person for a few coins. Some take it badly.", BegFlag, ZoneFlag);
    }

    private static void ForClasses(string skill, string id, float reuse, string what, params string[] flags)
    {
        foreach (ClassId of in Enum.GetValues<ClassId>())
        {
            string cls = AbilityDatabase.NormalizeClass(of.ToString());
            if (FirstLevel(cls, skill) is > 0 and var level) Add($"{cls.ToLowerInvariant()}_{id}", cls, SkillDatabase.Get(skill)!.Name, level, skill, reuse, what, flags);
        }
    }

    private static void Add(string id, string cls, string name, int level, string skill, float reuse, string what, params string[] flags)
        => AbilityDatabase.Add(new AbilityDef
        {
            Id = id, Name = name, ClassName = cls, Level = level, Kind = AbilityKind.Ability, SkillId = skill, RecastSeconds = reuse, Description = what, IsClassSkill = true,
            TargetType = flags.Contains(DisarmFlag) ? AbilityTarget.SingleEnemy : flags.Contains(BindFlag) ? AbilityTarget.SingleAlly : AbilityTarget.Self,
            CastTimeSeconds = flags.Contains(BindFlag) ? BindSeconds : 0f,
            Flags = [.. flags, "utility"],
        });

    /// <summary>The level at which a class can first use a skill, or 0.</summary>
    internal static int FirstLevel(string cls, string skill)
    {
        for (int level = 1; level <= ClassicLeveling.LastLevel; level++) if (SkillDatabase.GetCap(cls, level, skill) > 0) return level;
        return 0;
    }

    /// <summary>What everyone can do, whatever their class.</summary>
    internal static IReadOnlyList<AbilityDef> ForAll => _forAll ??= AbilityDatabase.All.Where(a => a.IsClassSkill && a.ClassName == "ALL" && !a.HasFlag(InbornFlag)).ToArray();
    private static AbilityDef[]? _forAll;

    private const string InbornFlag = "inborn";
    /// <summary>What a race does from birth, for classes that do not have it at this level.</summary>
    internal static IEnumerable<AbilityDef> Inborn(CharacterState who)
        => AbilityDatabase.All.Where(a => a.HasFlag(InbornFlag) && Training.Inborn(who.Race, a.SkillId) > 0
            && SkillDatabase.GetCap(who.Class.ToString(), who.Level, a.SkillId) == 0);

    /// <summary>Abilities that wait for each other.</summary>
    internal static string TimerOf(string ability) => ability switch { EvadeId => "rogue_hide", "rogue_pick_pocket" => BeggingId, _ => ability };

    /// <summary>EverQuest's number of a skill, for the alternate advancement that makes it ready sooner.</summary>
    internal static int NumberOf(string? skill) => skill switch
    {
        SkillDatabase.DisarmTraps => 17, SkillDatabase.FeignDeath => 25, SkillDatabase.Hide => 29, SkillDatabase.SenseTraps => 62, _ => -1,
    };

    // ------------------------------------------------------------------------------------------------ how often they work

    // Marked in the document as remembered from the EQEmu server, or as estimates.
    internal static double SneakChance(int skill) => skill / 300.0 + .25;
    internal static double HideChance(int skill) => skill / 250.0 + .25;
    internal static double EvadeChance(int skill) => Math.Clamp(skill / 260.0, 0, 1);
    internal const float SneakSlow = 55f;
    /// <summary>How much of its range a creature still has that looks at a sneaking character.</summary>
    internal const float SneakSight = .75f;

    internal static double FeignChance(int skill) => Math.Clamp((Math.Min(skill, 100) + Math.Max(0, skill - 100) / 2) / 160.0, 0, 1);
    /// <summary>From this level on creatures may remember who feigned death.</summary>
    internal const int RemembersFrom = 35;
    /// <param name="before">How often it has been fooled already.</param>
    internal static double RememberChance(bool atHome, int before) => (atHome ? .1 : .2) * Math.Pow(.8, before);

    internal const int DisarmedPower = -80;
    internal static double DisarmChance(int skill, int level) => Math.Clamp(25.0 * skill / (5 * level + 5), 1, 40) / 100;

    internal const float BindSeconds = 10f;
    internal static int BindHeal(int skill) => Math.Max(1, (int)(skill > 200 ? skill / 2.5f : skill / 4f));
    /// <summary>Bandages help up to this part of the health.</summary>
    internal static float BindLimit(int skill) => skill > 200 ? .7f : .5f;
    /// <summary>The first bandage in the bags.</summary>
    internal static string? Bandage(CharacterState who) => who.Inventory.Root.Contents().FirstOrDefault(i => ItemDatabase.Get(i.Id)?.ItemType == "Bandage")?.Id;

    internal static int MostRobbedLevel(int level) => 45 + Math.Max(0, level - 50);
    internal const double StealNoticed = .05;
    internal static double StealChance(int skill, int level) => Math.Clamp(skill / (5.0 * level + 5), 0, .95);
    /// <summary>What one coin is worth that a thief can go for: gold from a skill of 60, platinum from 125.</summary>
    internal static int[] Coins(int skill) => skill >= 125 ? [1, 10, 100, 1000] : skill >= 60 ? [1, 10, 100] : [1, 10];

    internal static double BegChance(int skill) => skill / 700.0 + .15;
    internal static int BegAnger(int level, int theirs, Random random) => level > theirs ? random.Next(0, 16) : Math.Abs((theirs - level) * 10 + random.Next(-5, 6));

    internal static double HeadingChance(int skill) => Math.Clamp(.2 + skill / 250.0, 0, 1);
    internal static double TrapChance(int skill) => Math.Clamp(.25 + skill / 280.0, .05, .95);

    /// <summary>The few creatures that no hiding fools.</summary>
    private static readonly HashSet<string> SharpEyed = new(StringComparer.OrdinalIgnoreCase) { "royal guard", "ghoul assassin", "chokidai mangler" };

    internal static bool SeesHiding(CombatMob mob)
    {
        string name = mob.Name.Replace('_', ' ').Trim();
        foreach (string article in new[] { "a ", "an ", "the " }) if (name.StartsWith(article, StringComparison.OrdinalIgnoreCase)) name = name[article.Length..];
        return SharpEyed.Contains(name);
    }

    /// <summary>In the quarter in front of someone who looks along <paramref name="yaw"/>.</summary>
    internal static bool InFront(float yaw, float dx, float dz)
        => dx * MathF.Sin(yaw) + dz * MathF.Cos(yaw) >= MathF.Sqrt(dx * dx + dz * dz) * MathF.Cos(MathF.PI / 4f);
}
