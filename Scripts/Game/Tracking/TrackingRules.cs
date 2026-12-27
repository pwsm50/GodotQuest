using CampCheck.Game.Characters;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Tracking;

/// <summary>Who can track, how good they can get and how far that reaches. docs/reference/tracking.md has the sources.</summary>
internal static class TrackingRules
{
    private const float MetersPerUnit = .3048f;

    /// <summary>
    /// Paul's choice (2026-12-27): all three classes track from level 1, and only their highest skill differs. The imported table in
    /// SkillCaps.json starts Druids at 20 and Bards at 35. It must not replace this.
    /// </summary>
    internal static int Highest(string cls) => cls switch { "RANGER" => 200, "DRUID" => 125, "BARD" => 100, _ => 0 };

    internal static int Cap(string cls, int level) => Math.Min(Highest(cls), 5 * (level + 1));

    /// <summary>
    /// The skill from which the tracking list can be searched, sorted and narrowed to kinds of creature. A first guess, to be tuned.
    /// All of it must come by 100, the most a Bard ever reaches.
    /// </summary>
    internal const int SearchSkill = 25, SortSkill = 60, KindSkill = 100;
    /// <summary>This near, the followed creature counts as found.</summary>
    internal const float FoundMeters = 10;

    /// <summary>The skill as it counts now, no higher than the level allows.</summary>
    internal static int Skill(CharacterState who) => Math.Min(who.GetSkill(SkillDatabase.Track), SkillDatabase.GetCap(who, SkillDatabase.Track));

    /// <summary>How far a skill reaches: 12 units a point for Rangers, 10 for Druids, 7 for Bards.</summary>
    internal static float RangeMeters(string cls, int skill) => skill * MetersPerUnit * cls switch { "RANGER" => 12f, "DRUID" => 10f, "BARD" => 7f, _ => 0f };

    internal static float RangeMeters(CharacterState who)
    {
        string cls = AbilityDatabase.NormalizeClass(who.Class.ToString());
        return RangeMeters(cls, Skill(who));
    }
}
