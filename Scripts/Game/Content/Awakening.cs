using System.Text.Json;
using Godot;

namespace CampCheck.Game.Content;

/// <summary>
/// The waking of Kerafyrm, the Sleeper, which happens once in a world: when it was, when he left the tomb, when he came to Skyshrine and how
/// it ended. It lies beside the saved zones, because most zones sleep while it goes on. A private copy keeps its own waking to itself.
/// docs/reference/sleepers-tomb.md.
/// </summary>
internal static class Awakening
{
    internal const string Tomb = "sleeper", Shrine = "skyshrine", Awake = "Kerafyrm";
    internal const int Sleeper = 128094, Controller = 128134;
    internal static readonly int[] Warders = [128090, 128091, 128092, 128093];
    /// <summary>Dragons in other zones who feel it: Wuoshi, Klandicar, Nagafen, Vox, Phara Dar and the shade of Jaled Dar.</summary>
    internal static readonly int[] Listeners = [119112, 120084, 32040, 73057, 108510, 123011];
    /// <summary>Those in Skyshrine who call out the warning, Yelinak first.</summary>
    internal static readonly int[] Heralds = [114618, 114508, 114435, 114564, 114434, 114501, 114014];

    private const string Name = "awakening";
    /// <summary>How long he needs from the tomb to Skyshrine, how long the shrine waits for him, and how long it stays empty.</summary>
    internal const long WayMs = 10 * 60_000, DayMs = 24 * 60 * 60_000;
    /// <summary>He is out of the tomb that long after nobody was left to see him in there.</summary>
    internal const long UnseenMs = 5 * 60_000;

    internal sealed class Book
    {
        public long WokeMs { get; set; }
        /// <summary>When the tomb was last awake with him in it.</summary>
        public long SeenMs { get; set; }
        public long LeftMs { get; set; }
        /// <summary>When he came to Skyshrine.</summary>
        public long RampageMs { get; set; }
        /// <summary>He is dead, or has gone where nobody follows.</summary>
        public long OverMs { get; set; }
        public bool Slain { get; set; }

        /// <summary>When he comes to Skyshrine, or 0 while that is open.</summary>
        internal long DueMs(long now) => WokeMs == 0 || OverMs > 0 ? 0 : LeftMs > 0 ? LeftMs + WayMs : now - SeenMs > UnseenMs ? SeenMs + UnseenMs + WayMs : 0;
        internal string Folder = "";

        /// <summary>On the disk before anything follows from it.</summary>
        internal void Keep()
        {
            if (Folder == "") return;
            try { WorldSave.Store(Folder, Name, JsonSerializer.Serialize(this)); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushError($"EverQuest: cannot note the awakening of the Sleeper: {ex.Message}"); }
        }

        internal void Clear() { (WokeMs, SeenMs, LeftMs, RampageMs, OverMs, Slain) = (0, 0, 0, 0, 0, false); Keep(); }
    }

    private static readonly Dictionary<string, Book> Books = new();
    /// <summary>Checks let the days pass.</summary>
    internal static long AheadForTest;
    internal static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + AheadForTest;

    /// <summary>The one of a world. All zones of a server share it.</summary>
    /// <param name="fresh">The game has just begun, so the file may be another one than before.</param>
    internal static Book Of(string folder, bool fresh = false)
    {
        lock (Books)
        {
            if (!fresh && Books.TryGetValue(folder, out var known)) return known;
            Book? book = null;
            foreach (string path in new[] { Path.Combine(folder, Name + ".json"), Path.Combine(folder, Name + ".json.bak") })
                try { if (book == null && File.Exists(path)) book = JsonSerializer.Deserialize<Book>(File.ReadAllText(path)); }
                catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { GD.PushWarning($"EverQuest: cannot read {path}: {ex.Message}"); }
            book ??= new();
            book.Folder = folder;
            return Books[folder] = book;
        }
    }

    // ------------------------------------------------------------------------------------------------ his body

    /// <summary>Metres a second on his way: he flies, and walls do not stop him.</summary>
    private const float Pace = 13f;
    private static readonly Dictionary<CreatureType, CreatureType> Roused = new();

    /// <summary>Whoever a script brings of the Sleeper's kind is not asleep. Server and games make him the same way, so nothing more is told.</summary>
    internal static CreatureType Rouse(CreatureType type)
    {
        if (type.Id != Sleeper || type.Name == Awake) return type;
        lock (Roused)
            return Roused.TryGetValue(type, out var known) ? known : Roused[type] = new CreatureType
            {
                Id = type.Id, Name = Awake, Model = type.Model, Kind = type.Kind, Level = type.Level, MaxLevel = type.MaxLevel, Size = type.Size, Hp = type.Hp,
                DamageMin = type.DamageMin, DamageMax = type.DamageMax, AttackDelay = type.AttackDelay, Pace = Pace, AggroMeters = type.AggroMeters, Texture = type.Texture,
                Head = type.Head, Faction = type.Faction, RespawnSeconds = type.RespawnSeconds, Raid = type.Raid, Flies = true,
            };
    }

    /// <summary>His kind for the zone that he visits, which does not know him.</summary>
    internal static CreatureType? Visitor(string zone, int type) => type == Sleeper && zone == Shrine ? ZonePopulation.Load(Tomb)?.Types.GetValueOrDefault(Sleeper) : null;

    internal static bool IsAwake(SpawnedNpc npc) => npc.Def.OccupantType == Sleeper && npc.Name == Awake;
}
