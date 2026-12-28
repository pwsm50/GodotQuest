using System;
using System.Collections.Generic;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

public enum ConColor { Green, LightBlue, Blue, White, Yellow, Red }

/// <summary>What a kill teaches, by the rules of Project 1999, except that the first 20 levels go faster (<see cref="Pace"/>). Sources and guesses: docs/reference/experience-and-death.md.</summary>
public static class Experience
{
    public const int UsualZone = 75;

    internal const string ExhaustionEffect = "resurrection_effects";
    private const float ExhaustionSeconds = 240f;
    /// <summary>What a resurrection leaves for a while. The four strongest races lose half as much strength. Nothing dispels it.</summary>
    internal static ActiveEffect Exhaustion(RaceId race) => new()
    {
        Id = ExhaustionEffect, Name = "Resurrection Effects", Source = "Resurrection", IsDebuff = true, DurationSeconds = ExhaustionSeconds, RemainingSeconds = ExhaustionSeconds,
        StatModifiers = new()
        {
            [StatId.Strength] = race is RaceId.Ogre or RaceId.Troll or RaceId.Barbarian or RaceId.Dwarf ? -50 : -100, [StatId.Wisdom] = -50, [StatId.Intelligence] = -50,
        },
        HastePct = -5f,
    };

    private const int UnlistedZone = 100;
    /// <summary>No single kill gives more of a level than this, times <see cref="Pace"/>.</summary>
    private const decimal MostOfALevel = .11m;
    private const int BonusPerFriend = 2, LargestGroup = 6;

    /// <summary>The lowest level that is still blue, by the player's level. From 51 on: GetLevelCon of the EQMacEmu server.</summary>
    private static readonly int[] LowestBlue =
    {
        1, 1, 1, 1, 2, 3, 4, 5, 6, 7, 8, 9, 9, 10, 11, 12, 13, 13, 14, 15, 16, 16, 17, 18, 19,
        19, 20, 21, 22, 22, 23, 24, 25, 25, 26, 27, 28, 28, 29, 30, 31, 31, 32, 33, 34, 34, 35, 36, 37, 37,
        38, 39, 39, 40, 41, 42, 42, 43, 44, 45, 48, 51, 53, 54, 55,
    };

    /// <summary>The lowest light blue level, at the player levels that have any.</summary>
    private static readonly Dictionary<int, int> LowestLightBlue = new()
    {
        [5] = 1, [6] = 1, [7] = 1, [8] = 1, [9] = 4, [10] = 5, [11] = 6, [22] = 15, [23] = 16, [27] = 19, [28] = 20, [29] = 20, [30] = 21,
        [31] = 22, [32] = 23, [36] = 26, [37] = 26, [38] = 27, [39] = 28, [40] = 29, [41] = 29, [42] = 30, [43] = 31, [44] = 32, [45] = 32,
        [51] = 34, [52] = 35, [53] = 35, [54] = 36, [55] = 36, [56] = 37, [57] = 37, [58] = 38, [59] = 39, [60] = 40, [61] = 43, [62] = 46, [63] = 48, [64] = 49, [65] = 50,
    };

    /// <summary>Zones that teach more or less than the usual. Those without a known number are in <see cref="Unlisted"/>.</summary>
    private static readonly Dictionary<string, int> Zones = new()
    {
        ["befallen"] = 160, ["crushbone"] = 160, ["guktop"] = 150, ["highkeep"] = 150, ["warrens"] = 150,
        ["najena"] = 130, ["soldunga"] = 130, ["unrest"] = 130,
        ["blackburrow"] = 100, ["runnyeye"] = 100, ["qcat"] = 100, ["kedge"] = 100, ["hole"] = 100,
        ["permafrost"] = 90, ["paw"] = 90, ["mistmoore"] = 90, ["kerraridge"] = 90,
        ["hateplane"] = 86, ["cazicthule"] = 85, ["fearplane"] = 83, ["airplane"] = 83,
        ["gukbottom"] = 80, ["highpass"] = 80, ["soldungb"] = 80,
    };

    private static readonly HashSet<string> Unlisted = new()
    {
        "neriaka", "neriakb", "neriakc", "freportn", "grobb", "rivervale", "qrg", "felwithea", "akanon", "erudnext",
    };

    /// <summary>
    /// Paul's choice: levels 1 to 10 take half the time of Project 1999, 11 to 20 a quarter less, and from 21 on it is the same.
    /// It raises what is earned and not what a level needs, so the experience in a save keeps its meaning.
    /// Kills, quests and the server's count of what a player can have learned all use it.
    /// </summary>
    public static decimal Pace(int level) => level <= 10 ? 2m : level <= 20 ? 4m / 3m : 1m;

    /// <summary>What a reward is worth at this level.</summary>
    public static long Paced(int level, long xp) => (long)decimal.Round(xp * Pace(level));

    public static int ZoneModifier(string zone)
        => Zones.TryGetValue(zone, out int known) ? known : Unlisted.Contains(zone) ? UnlistedZone : UsualZone;

    public static ConColor Con(int player, int mob)
    {
        if (mob >= player + 3) return ConColor.Red;
        if (mob > player) return ConColor.Yellow;
        if (mob == player) return ConColor.White;
        int at = Math.Clamp(player, 1, LowestBlue.Length);
        if (mob >= LowestBlue[at - 1]) return ConColor.Blue;
        return LowestLightBlue.TryGetValue(at, out int light) && mob >= light ? ConColor.LightBlue : ConColor.Green;
    }

    /// <summary>What one member of a group learns from a kill.</summary>
    /// <param name="sharing">How many share the kill, the learner included.</param>
    public static int ForKill(CharacterState learner, int mobLevel, int zoneModifier, int sharing)
    {
        decimal share = Con(learner.Level, mobLevel) switch { ConColor.Green => 0m, ConColor.LightBlue => .5m, _ => 1m };
        if (share == 0m) return 0;
        int level = Math.Max(1, mobLevel), among = Math.Max(1, sharing);
        decimal pace = Pace(learner.Level), xp = (decimal)level * level * zoneModifier * share * pace;
        xp *= 1m + (Math.Min(among, LargestGroup) - 1) * BonusPerFriend / 100m;
        xp /= among;
        return (int)Math.Max(1m, decimal.Round(Math.Min(xp, learner.ExperienceSpanForLevel * MostOfALevel * pace), 6));
    }
}
