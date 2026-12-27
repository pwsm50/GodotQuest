using CampCheck.Game.Characters;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Tracking;

/// <summary>Who can track, how good they can get and how far that reaches. docs/reference/tracking.md has the sources.</summary>
internal static class TrackingRules
{
    private const float MetersPerUnit = .3048f;

    /// <summary>The level at which a class starts to track, or 0 when it never does.</summary>
    internal static int StartLevel(string cls) => cls switch { "RANGER" => 1, "DRUID" => 20, "BARD" => 35, _ => 0 };

    internal static int Cap(string cls, int level)
    {
        int start = StartLevel(cls);
        if (start == 0 || level < start) return 0;
        return cls switch
        {
            "RANGER" => Math.Min(200, 5 * (level + 1)),
            "DRUID" => Math.Min(125, 5 * (level - 9)),
            // The Bard's steps are a guess. Only the start and the end are written down.
            _ => Math.Min(100, 5 * (level - 24)),
        };
    }

    /// <summary>How far a skill reaches: 12 units a point for Rangers, 10 for Druids, 7 for Bards.</summary>
    internal static float RangeMeters(string cls, int skill) => skill * MetersPerUnit * cls switch { "RANGER" => 12f, "DRUID" => 10f, "BARD" => 7f, _ => 0f };

    internal static float RangeMeters(CharacterState who)
    {
        string cls = AbilityDatabase.NormalizeClass(who.Class.ToString());
        return RangeMeters(cls, Math.Min(who.GetSkill(SkillDatabase.Track), SkillDatabase.GetCap(who, SkillDatabase.Track)));
    }
}
