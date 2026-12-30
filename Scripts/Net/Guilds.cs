using CampCheck.Game;

namespace CampCheck.Net;

/// <summary>What the members of a rank may do. The numbers are in guilds.json, so do not change them.</summary>
[Flags]
internal enum GuildMay : uint
{
    None = 0, Speak = 1, Hear = 2, Invite = 4, Remove = 8, Promote = 16, Motto = 32, Ranks = 64, Notes = 128, OfficerNotes = 256, Events = 512, AllEvents = 1024, Raids = 2048,
    /// <summary>To keep the points: awards, loot and who gets it. And to change the rules of the points.</summary>
    Dkp = 4096, DkpRules = 8192,
    All = 16383,
}

/// <summary>What somebody wants of their guild.</summary>
internal enum GuildAct : byte
{
    Create, Invite, Remove, Promote, Demote, Lead, Motto, Delete, List, Status,
    /// <summary>With more than a text: see GameServer.HandleGuild.</summary>
    Watch, SetRank, Note, EditRank, AddRank, DropRank, Event, DropEvent, Reply,
    /// <summary>With the days it lasts.</summary>
    War, Peace,
    /// <summary>Points for raids, with a <see cref="DkpAct"/> and what belongs to it.</summary>
    Dkp,
}

internal enum GuildReply : byte { None, Going, Maybe, No }

internal sealed class GuildRank
{
    /// <summary>Stays the same when ranks are added or removed.</summary>
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public GuildMay May { get; set; }
}

internal sealed class GuildMember
{
    /// <summary>The id of the character. A name can change.</summary>
    public string Character { get; set; } = "";
    public string Name { get; set; } = "";
    /// <summary>The place in <see cref="Guild.Ranks"/>. The leader has 0.</summary>
    public int Rank { get; set; }
    public int Level { get; set; }
    public int Class { get; set; }
    /// <summary>In seconds since 1970, or 0 if nobody knows.</summary>
    public long Joined { get; set; }
    public long Seen { get; set; }
    public string Note { get; set; } = "";
    public string OfficerNote { get; set; } = "";
}

internal sealed class GuildEvent
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Place { get; set; } = "";
    public string Details { get; set; } = "";
    public long Start { get; set; }
    public int Minutes { get; set; }
    public bool Weekly { get; set; }
    /// <summary>The character who made it, and their name at the time.</summary>
    public string By { get; set; } = "";
    public string ByName { get; set; } = "";
    /// <summary>By character.</summary>
    public Dictionary<string, GuildReply> Replies { get; set; } = [];
    /// <summary>How often the members were reminded: a while before it, and as it begins.</summary>
    public int Told { get; set; }
    internal long End => Start + Minutes * 60L;
}

internal sealed class GuildDeed
{
    public long At { get; set; }
    public string Text { get; set; } = "";
}

internal sealed class GuildWar
{
    /// <summary>The name of the other guild, which never changes.</summary>
    public string With { get; set; } = "";
    public long Until { get; set; }
}

internal sealed class Guild
{
    internal const int MostMembers = 250, MostMotto = 300, MostNote = 100, MostRanks = 10, MostEvents = 60, MostTitle = 50, MostDetails = 400, MostDeeds = 100;

    public string Name { get; set; } = "";
    /// <summary>The message of the day.</summary>
    public string Motto { get; set; } = "";
    public List<GuildMember> Members { get; set; } = [];
    /// <summary>From the leader down. Missing in guilds from before ranks could be changed.</summary>
    public List<GuildRank> Ranks { get; set; } = [];
    public List<GuildEvent> Events { get; set; } = [];
    /// <summary>The other guild has the same war in its own list.</summary>
    public List<GuildWar> Wars { get; set; } = [];
    /// <summary>What has happened, the newest last.</summary>
    public List<GuildDeed> Deeds { get; set; } = [];
    /// <summary>Its ranks have been asked about private raids. False in guilds from before there was such a permission.</summary>
    public bool KnowsRaids { get; set; }
    /// <summary>The same for the points.</summary>
    public bool KnowsDkp { get; set; }
    /// <summary>The last id given to a rank or an event.</summary>
    public int LastId { get; set; }

    internal GuildMember? Named(string name) => Members.Find(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    /// <summary>The leader may do everything, whatever the file says.</summary>
    internal GuildMay MayOf(int rank) => rank == 0 ? GuildMay.All : Ranks[rank].May;
    internal int Lowest => Ranks.Count - 1;

    internal void Note(string text)
    {
        Deeds.Add(new GuildDeed { At = DateTimeOffset.UtcNow.ToUnixTimeSeconds(), Text = text });
        if (Deeds.Count > MostDeeds) Deeds.RemoveRange(0, Deeds.Count - MostDeeds);
    }

    /// <summary>Gives a new guild its ranks, and one from an older version too.</summary>
    internal void Complete()
    {
        if (Ranks.Count == 0)
        {
            const GuildMay talk = GuildMay.Speak | GuildMay.Hear;
            Ranks =
            [
                new() { Id = 1, Name = "Leader", May = GuildMay.All },
                new() { Id = 2, Name = "Senior Officer", May = GuildMay.All },
                new() { Id = 3, Name = "Officer", May = GuildMay.All & ~(GuildMay.Ranks | GuildMay.DkpRules) },
                new() { Id = 4, Name = "Member", May = talk | GuildMay.Events },
                new() { Id = 5, Name = "Recruit", May = talk },
            ];
            LastId = Math.Max(LastId, 5);
            // There were three ranks before: 0 was a member, 1 an officer and 2 the leader.
            foreach (var m in Members) m.Rank = m.Rank switch { 2 => 0, 1 => 2, _ => 3 };
        }
        // Officers of older guilds may open private raids too, until somebody changes that.
        if (!KnowsRaids) foreach (var rank in Ranks.Where(k => k.May.HasFlag(GuildMay.Remove))) rank.May |= GuildMay.Raids;
        KnowsRaids = true;
        if (!KnowsDkp)
            foreach (var rank in Ranks)
                rank.May |= (rank.May.HasFlag(GuildMay.Remove) ? GuildMay.Dkp : GuildMay.None) | (rank.May.HasFlag(GuildMay.Ranks) ? GuildMay.DkpRules : GuildMay.None);
        KnowsDkp = true;
        foreach (var m in Members) m.Rank = Math.Clamp(m.Rank, 0, Lowest);
    }

    internal static string? WhyNotName(string name)
    {
        if (name.Length is < 3 or > 30) return "A guild name has 3 to 30 letters.";
        if (!name.All(c => char.IsAsciiLetter(c) || c is ' ' or '\'') || !char.IsAsciiLetter(name[0]) || name.Contains("  ") || name[^1] == ' ')
            return "A guild name has only letters, spaces and apostrophes.";
        return null;
    }

    internal static string? WhyNotRank(string name)
        => name.Length is < 2 or > 20 || !name.All(c => char.IsLetter(c) || c is ' ' or '\'' or '-') ? "The name of a rank has 2 to 20 letters." : null;
}

/// <summary>A guild as its members see it.</summary>
internal sealed record GuildView(string Name, string Motto, IReadOnlyList<GuildView.Person> Members, IReadOnlyList<GuildView.Rank> Ranks, IReadOnlyList<GuildView.Event> Events, IReadOnlyList<GuildDeed> Deeds, IReadOnlyList<GuildWar> Wars)
{
    /// <param name="Zone">Empty for somebody who is offline.</param>
    internal sealed record Person(string Name, int Rank, int Level, int Class, string Zone, long Joined, long Seen, string Note, string OfficerNote)
    {
        internal bool Online => Zone != "";
    }
    internal sealed record Rank(int Id, string Name, GuildMay May);
    internal sealed record Event(int Id, string Title, string Place, string Details, long Start, int Minutes, bool Weekly, string By, IReadOnlyList<(string Name, GuildReply Reply)> Replies)
    {
        internal GuildReply ReplyOf(string name) => Replies.FirstOrDefault(r => r.Name == name).Reply;
    }

    /// <param name="zoneOf">Where a character is, or nothing.</param>
    internal static void Write(BinaryWriter w, Guild guild, bool officer, Func<string, string> zoneOf)
    {
        w.Write(guild.Name); w.Write(guild.Motto);
        w.Write((ushort)guild.Members.Count);
        foreach (var m in guild.Members)
        {
            w.Write(m.Name); w.Write((byte)m.Rank); w.Write((byte)m.Level); w.Write((byte)m.Class); w.Write(zoneOf(m.Character));
            w.Write(m.Joined); w.Write(m.Seen); w.Write(m.Note); w.Write(officer ? m.OfficerNote : "");
        }
        w.Write((byte)guild.Ranks.Count);
        foreach (var r in guild.Ranks) { w.Write(r.Id); w.Write(r.Name); w.Write((uint)(r == guild.Ranks[0] ? GuildMay.All : r.May)); }
        w.Write((byte)guild.Events.Count);
        foreach (var e in guild.Events)
        {
            w.Write(e.Id); w.Write(e.Title); w.Write(e.Place); w.Write(e.Details); w.Write(e.Start); w.Write((ushort)e.Minutes); w.Write(e.Weekly);
            w.Write(guild.Members.Find(m => m.Character == e.By)?.Name ?? e.ByName);
            var replies = guild.Members.Where(m => e.Replies.ContainsKey(m.Character)).ToList();
            w.Write((ushort)replies.Count);
            foreach (var m in replies) { w.Write(m.Name); w.Write((byte)e.Replies[m.Character]); }
        }
        w.Write((byte)guild.Deeds.Count);
        foreach (var d in guild.Deeds) { w.Write(d.At); w.Write(d.Text); }
        w.Write((byte)guild.Wars.Count);
        foreach (var war in guild.Wars) { w.Write(war.With); w.Write(war.Until); }
    }

    internal static GuildView Read(BinaryReader r)
    {
        static List<T> Many<T>(int count, Func<T> one)
        {
            var all = new List<T>(count);
            while (count-- > 0) all.Add(one());
            return all;
        }
        return new(r.ReadString(), r.ReadString(),
            Many(r.ReadUInt16(), () => new Person(r.ReadString(), r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadString(), r.ReadInt64(), r.ReadInt64(), r.ReadString(), r.ReadString())),
            Many(r.ReadByte(), () => new Rank(r.ReadInt32(), r.ReadString(), (GuildMay)r.ReadUInt32())),
            Many(r.ReadByte(), () => new Event(r.ReadInt32(), r.ReadString(), r.ReadString(), r.ReadString(), r.ReadInt64(), r.ReadUInt16(), r.ReadBoolean(), r.ReadString(),
                Many(r.ReadUInt16(), () => (r.ReadString(), (GuildReply)r.ReadByte())))),
            Many(r.ReadByte(), () => new GuildDeed { At = r.ReadInt64(), Text = r.ReadString() }),
            Many(r.ReadByte(), () => new GuildWar { With = r.ReadString(), Until = r.ReadInt64() }));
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
        var guild = new Guild { Name = name };
        guild.Complete();
        leader.Rank = 0;
        guild.Members.Add(leader);
        guild.Note($"{leader.Name} founded the guild.");
        _guilds.Add(guild);
        SaveGuilds();
        return null;
    }

    internal void Disband(Guild guild)
    {
        _guilds.Remove(guild);
        DropDkp(guild);
        SaveGuilds();
    }

    /// <summary>Takes a character out of their guild, whatever their rank. The highest of the others leads it if the leader goes, and an empty guild ends.</summary>
    internal void LeaveGuild(string character)
    {
        if (GuildOf(character) is not { } guild) return;
        guild.Members.RemoveAll(m => m.Character == character);
        foreach (var e in guild.Events)
        {
            e.Replies.Remove(character);
            if (e.By == character) e.By = "";
        }
        if (guild.Members.Count == 0) { _guilds.Remove(guild); DropDkp(guild); }
        else if (!guild.Members.Exists(m => m.Rank == 0))
        {
            var next = guild.Members.MinBy(m => m.Rank)!;
            next.Rank = 0;
            guild.Note($"{next.Name} now leads the guild.");
        }
        SaveGuilds();
    }
}
