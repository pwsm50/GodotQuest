using CampCheck.Game.Content;
using CampCheck.Game.Quests;

namespace CampCheck.Game;

internal enum ArenaPhase : byte { Quiet, Arriving, Fighting }

/// <summary>
/// The fight against Lord Nagafen and Lady Vox together in the Arena. It is not EverQuest's. Whoever has beaten both of them can call them
/// with the egg in the gate. This is what the owner of the zone keeps, a server or a private world. docs/reference/dragon-flight.md.
/// </summary>
internal sealed class ArenaFight
{
    internal const string Zone = "arena";
    internal const int Nagafen = 32040, Vox = 73057;
    /// <summary>Ids that begin like those of a quest's creatures are never saved, and a server may bring them up.</summary>
    internal const string Prefix = ContentRuntime.QuestPrefix + "arena_";
    /// <summary>How long the two are on their way: from the sky, once around the ring and down to the platform.</summary>
    internal const float ArrivalSeconds = 31f;
    /// <summary>How high they are drawn above the ground that they fight on.</summary>
    internal const float FlightMeters = 4f;
    /// <summary>After a victory the egg rests for a day.</summary>
    internal const long RestMs = 24L * 3600 * 1000;
    /// <summary>They leave when nobody has fought them for so long, or sooner when nobody is near.</summary>
    internal const float PatienceSeconds = 300f, LonelySeconds = 45f, NearMeters = 170f;

    /// <summary>In EverQuest's own coordinates of the Arena: x, y and height. The signs hang on both sides of the inner gate.</summary>
    internal static readonly (float X, float Y, float Z) EggAt = (977f, -45f, 0f), Middle = (460f, -42f, 19.1f);

    /// <param name="Side">Where on the platform it takes its place, in feet from the middle along y.</param>
    internal sealed record Dragon(int Type, string Id, string Key, string Name, string Mark, float Side);
    internal static readonly Dragon[] Both =
    [
        new(Nagafen, Prefix + "nagafen", "soldungb/32040", "Lord Nagafen", "beaten_nagafen", 62f),
        new(Vox, Prefix + "vox", "permafrost/73057", "Lady Vox", "beaten_vox", -62f),
    ];

    internal static Dragon? Of(string id) => Array.Find(Both, d => d.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    /// <summary>In their lairs they do not die any more. They fly away and leave a chest. In the Arena they have nowhere left to go.</summary>
    internal static bool Escapes(SpawnedNpc npc) => npc.Def.NpcTypeId is Nagafen or Vox && Of(npc.Id) == null && npc.Def.ModelCode.Equals("dra", StringComparison.OrdinalIgnoreCase);

    /// <summary>Those of the Arena never land. They stand on the ground for everything but the eye, like a bat.</summary>
    internal static bool Flies(string id) => id.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase);

    // ---- who has beaten them. It is kept with what quests remember of a character.

    internal static void Note(QuestMemory memory, int type)
    {
        if (Array.Find(Both, d => d.Type == type) is { } dragon) memory.Set(dragon.Mark, "1", 0, 0, 0);
    }

    internal static bool HasBeaten(QuestMemory memory, Dragon dragon) => memory.Marks.ContainsKey($"{dragon.Mark}|0|0");

    // ---- the state

    internal ArenaPhase Phase { get; set; }
    /// <summary>Seconds since the egg was touched, while they arrive.</summary>
    internal float Since { get; set; }
    /// <summary>When the egg wakes again, in milliseconds since 1970, or 0.</summary>
    internal long ReadyMs { get; set; }
    internal float Idle { get; set; }
    internal bool Rests => ReadyMs > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    /// <summary>Why somebody cannot call them now, or null.</summary>
    internal string? WhyNot(Func<Dragon, bool> beaten, bool debug)
    {
        if (Phase != ArenaPhase.Quiet) return "The egg has gone dark. The dragons have already heard its call.";
        if (debug) return null;
        var missing = Both.Where(d => !beaten(d)).Select(d => d.Name).ToList();
        if (missing.Count > 0) return $"The egg does not answer you. Only those who have defeated both dragons can wake it, and you have not defeated {string.Join(" or ", missing)}.";
        if (!Rests) return null;
        var left = TimeSpan.FromMilliseconds(ReadyMs - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        return $"The egg is cold and dark. It will wake again in {(left.TotalHours >= 1.5 ? $"{Math.Round(left.TotalHours):0} hours" : left.TotalMinutes >= 1.5 ? $"{Math.Ceiling(left.TotalMinutes):0} minutes" : "a minute")}.";
    }
}
