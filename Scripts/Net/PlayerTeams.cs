using CampCheck.Game.Characters;

namespace CampCheck.Net;

internal enum TeamRule : byte { None, Race, Deity }

/// <summary>EverQuest's teams on Tallon Zek and Vallon Zek, by race, and on Sullon Zek, by deity. docs/reference/player-killing.md.</summary>
internal static class PlayerTeams
{
    private static readonly string[] Races = ["", "Human", "Short", "Elven", "Dark"];
    private static readonly string[] Deities = ["", "Good", "Neutral", "Evil"];

    /// <summary>The number of somebody's team, or 0 where there are none.</summary>
    internal static int Of(TeamRule rule, PlayerLook look) => rule switch
    {
        TeamRule.Race => (RaceId)look.Race switch
        {
            RaceId.Human or RaceId.Barbarian or RaceId.Erudite => 1,
            RaceId.Dwarf or RaceId.Halfling or RaceId.Gnome => 2,
            RaceId.WoodElf or RaceId.HighElf or RaceId.HalfElf or RaceId.VahShir => 3,
            _ => 4,
        },
        TeamRule.Deity => (DeityId)look.Deity switch
        {
            DeityId.ErollisiMarr or DeityId.MithanielMarr or DeityId.Quellious or DeityId.RodcetNife or DeityId.Tunare => 1,
            DeityId.Bertoxxulous or DeityId.CazicThule or DeityId.Innoruuk or DeityId.RallosZek => 3,
            _ => 2,
        },
        _ => 0,
    };

    internal static string Name(TeamRule rule, int team) => (rule == TeamRule.Race ? Races : rule == TeamRule.Deity ? Deities : [""]).ElementAtOrDefault(team) ?? "";

    /// <summary>Two whom others can attack, and who belong to different teams, neither help each other nor join each other's group.</summary>
    internal static bool AreApart(TeamRule rule, PlayerLook a, PlayerLook b) => rule != TeamRule.None && a.Red && b.Red && Of(rule, a) != Of(rule, b);

    /// <summary>How many levels apart two may be and still fight.</summary>
    internal static int Reach(TeamRule rule) => rule switch { TeamRule.Race => 8, TeamRule.Deity => byte.MaxValue, _ => 4 };
}
