using System;
using System.Collections.Generic;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

public enum ConColor { Gray, Green, LightBlue, Blue, White, Yellow, Red }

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
    /// <param name="rate">The host's rate in percent, or null for the one that counts now.</param>
    public static decimal Pace(int level, int? rate = null) => (level <= 10 ? 2m : level <= 20 ? 4m / 3m : 1m) * (rate ?? Content.RecoveryRates.Current.Experience) / 100m;

    /// <summary>What a reward is worth at this level.</summary>
    public static long Paced(int level, long xp, int? rate = null) => (long)decimal.Round(xp * Pace(level, rate));

    public static int ZoneModifier(string zone)
    {
        zone = Shared.JoinedZones.Like(zone);
        return Zones.TryGetValue(zone, out int known) ? known : Unlisted.Contains(zone) ? UnlistedZone : UsualZone;
    }

    /// <summary>
    /// How hard a creature is for a player, in the seven colors EverQuest has used since 19 September 2006, by the formula of the EQEmu server.
    /// Before that there was no gray: green meant what gray does now, light blue what green does, and one blue covered both blues.
    /// </summary>
    public static ConColor Con(int player, int mob)
    {
        int above = mob - player;
        if (above > 3) return ConColor.Red;
        if (above > 0) return ConColor.Yellow;
        if (above == 0) return ConColor.White;
        if (above >= -5) return ConColor.Blue;
        if (player <= 15 || mob <= player - (player + 5) / 3) return ConColor.Gray;
        return mob <= player - (player + 7) / 4 ? ConColor.Green : ConColor.LightBlue;
    }

    /// <summary>What one member of a group learns from a kill.</summary>
    /// <param name="sharing">How many share the kill, the learner included.</param>
    public static int ForKill(CharacterState learner, int mobLevel, int zoneModifier, int sharing, int? rate = null)
    {
        decimal share = Con(learner.Level, mobLevel) switch { ConColor.Gray => 0m, ConColor.Green => .5m, _ => 1m };
        if (share == 0m) return 0;
        int level = Math.Max(1, mobLevel), among = Math.Max(1, sharing);
        decimal pace = Pace(learner.Level, rate), xp = (decimal)level * level * zoneModifier * share * pace;
        xp *= 1m + (Math.Min(among, LargestGroup) - 1) * BonusPerFriend / 100m;
        xp /= among;
        return (int)Math.Clamp(decimal.Round(Math.Min(xp, learner.ExperienceSpanForLevel * MostOfALevel * pace), 6), 1m, int.MaxValue);
    }
}
