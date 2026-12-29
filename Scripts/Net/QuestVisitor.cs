using System.Text.Json;
using CampCheck.Game.Quests;

namespace CampCheck.Net;

/// <summary>What a quest script may ask about a player. Their game sends it along with everything they say or do to a creature.</summary>
internal sealed class QuestVisitor
{
    public int Level { get; set; } = 1;
    /// <summary>EverQuest's race, class and deity numbers.</summary>
    public int Race { get; set; } = 1;
    public int Class { get; set; } = 1;
    public int Deity { get; set; }
    public int Gender { get; set; }
    public int Hp { get; set; } = 1;
    public int MaxHp { get; set; } = 1;
    public int Companions { get; set; }
    public bool InRaid { get; set; }
    public bool Debug { get; set; }
    /// <summary>Tradeskills by EverQuest's numbers.</summary>
    public Dictionary<int, int> Skills { get; set; } = [];
    /// <summary>The language that the player is talking in, and how well they speak each.</summary>
    public int Tongue { get; set; }
    public Dictionary<int, int> Languages { get; set; } = [];
    /// <summary>Items by EverQuest's numbers, with how many. Zero counts the copper.</summary>
    public Dictionary<int, int> Held { get; set; } = [];
    public Dictionary<int, int> Standings { get; set; } = [];
    public QuestMemory Memory { get; set; } = new();

    private const int MostText = 400_000;

    internal void Write(BinaryWriter w) => w.Write(JsonSerializer.Serialize(this));

    internal static QuestVisitor Read(BinaryReader r)
    {
        QuestVisitor? visitor;
        try { visitor = JsonSerializer.Deserialize<QuestVisitor>(r.ReadShort(MostText)); }
        catch (JsonException ex) { throw new InvalidDataException("A quest visitor makes no sense: " + ex.Message); }
        if (visitor is not { Skills: not null, Languages: not null, Held: not null, Standings: not null, Memory: { Marks: not null, Zones: not null, Keys: not null } }) throw new InvalidDataException("A quest visitor makes no sense.");
        return visitor;
    }
}

/// <summary>What a script on the server does to a player. Their own game carries it out.</summary>
internal enum Deed : byte
{
    /// <summary>A creature's answer, for its window. Everybody near hears it as well.</summary>
    Heard,
    Tell, Announce, Give, Take, Copper, Experience, ExperiencePercent, Hurt, SetHp,
    /// <summary>A spell on the player, by nobody or by a creature.</summary>
    Spell, Cast,
    Move, Bind, Standing, Memory,
    /// <summary>Something from the ground is theirs.</summary>
    Found,
    /// <summary>All has been said. True when a trade was accepted.</summary>
    Done,
    /// <summary>They turn to Discord or back to Order.</summary>
    FollowDiscord,
    /// <summary>The creature keeps these until somebody brings the rest.</summary>
    Keep,
}
