using CampCheck.Game;

namespace CampCheck.Net;

internal enum GuildRank : byte { Member, Officer, Leader }

/// <summary>What somebody wants of their guild.</summary>
internal enum GuildAct : byte { Create, Invite, Remove, Promote, Demote, Lead, Motto, Delete, List, Status }

internal sealed class GuildMember
{
    /// <summary>The id of the character. A name can change.</summary>
    public string Character { get; set; } = "";
    public string Name { get; set; } = "";
    public GuildRank Rank { get; set; }
    public int Level { get; set; }
    public int Class { get; set; }
}

internal sealed class Guild
{
    internal const int MostMembers = 250, MostMotto = 300;

    public string Name { get; set; } = "";
    /// <summary>The message of the day.</summary>
    public string Motto { get; set; } = "";
    public List<GuildMember> Members { get; set; } = [];

    internal GuildMember? Named(string name) => Members.Find(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    internal static string? WhyNotName(string name)
    {
        if (name.Length is < 3 or > 30) return "A guild name has 3 to 30 letters.";
        if (!name.All(c => char.IsAsciiLetter(c) || c is ' ' or '\'') || !char.IsAsciiLetter(name[0]) || name.Contains("  ") || name[^1] == ' ')
            return "A guild name has only letters, spaces and apostrophes.";
        return null;
    }
}

// The guilds of a server, in guilds.json. A character is in one guild at most.
internal sealed partial class ServerStore
{
    private readonly List<Guild> _guilds;

    internal IReadOnlyList<Guild> Guilds => _guilds;
    internal void SaveGuilds() => Put("guilds", _guilds);
    internal Guild? GuildOf(string character) => _guilds.Find(g => g.Members.Exists(m => m.Character == character));

    internal string? Found(string name, GuildMember leader)
    {
        if (Guild.WhyNotName(name) is { } problem) return problem;
        if (_guilds.Exists(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) return "There is a guild of that name already.";
        leader.Rank = GuildRank.Leader;
        _guilds.Add(new Guild { Name = name, Members = [leader] });
        SaveGuilds();
        return null;
    }

    internal void Disband(Guild guild)
    {
        _guilds.Remove(guild);
        SaveGuilds();
    }

    /// <summary>Takes a character out of their guild, whatever their rank. The highest of the others leads it if the leader goes, and an empty guild ends.</summary>
    internal void LeaveGuild(string character)
    {
        if (GuildOf(character) is not { } guild) return;
        guild.Members.RemoveAll(m => m.Character == character);
        if (guild.Members.Count == 0) _guilds.Remove(guild);
        else if (!guild.Members.Exists(m => m.Rank == GuildRank.Leader)) guild.Members.MaxBy(m => m.Rank)!.Rank = GuildRank.Leader;
        SaveGuilds();
    }
}
