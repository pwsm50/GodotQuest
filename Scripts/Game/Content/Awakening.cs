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

    /// <summary>He stirs that long after the fourth warder has died, in the open world and in a private copy. Checks on a server make it shorter.</summary>
    internal static readonly long StirsMs = long.TryParse(OS.GetEnvironment("CAMPCHECK_STIRS_SECONDS"), out long seconds) ? seconds * 1000 : 30 * 60_000;
    internal static readonly long StirsInCopyMs = StirsMs / 5;
    /// <summary>A world that was closed for longer than this goes on where it was, so nobody misses him.</summary>
    private const long PauseMs = 2 * 60_000, NoteMs = 30_000;

    /// <summary>
    /// What everybody sees while he stirs, spread evenly over that time. The first comes when the fourth warder dies, the last when he wakes.
    /// They tell where to look, but never his name or what is coming.
    /// </summary>
    internal static readonly string[] Omens =
    [
        "Somewhere beneath the ice of Velious, a sound that has not been heard for an age falls silent.",
        "In the Eastern Wastes the snow has stopped falling. It hangs in the air, and it waits.",
        "Across Norrath the dragons lift their heads. All of them look toward the Eastern Wastes.",
        "The ground of Velious trembles, slow and even, like the beating of a heart.",
        "Cracks of colored light run through the ice of the Eastern Wastes. No fire will stay lit beside them.",
        "In Skyshrine the elders have ceased to speak. Some debts are older than their halls.",
        "The ice breaks. Every color there is burns in the sky over the Eastern Wastes, and every shadow points to Skyshrine.",
    ];

    /// <summary>Which omen it is time for, or -1 before the first and some minutes after the last.</summary>
    internal static int OmenAt(long since, long whole) => since < 0 || since >= whole + UnseenMs ? -1 : (int)Math.Min(since * (Omens.Length - 1) / whole, Omens.Length - 1);

    internal sealed class Book
    {
        /// <summary>When the fourth warder died.</summary>
        public long StirMs { get; set; }
        /// <summary>When the world last looked while he stirs.</summary>
        public long TickedMs { get; set; }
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
        private long _noted;

        internal bool IsStirring => StirMs > 0 && WokeMs == 0;

        internal void Stir(long now)
        {
            (StirMs, TickedMs) = (now, now);
            Keep();
        }

        /// <summary>For the world as a whole, wherever its players are. Returns the omen that it is time for, or -1.</summary>
        internal int Tick(long now)
        {
            if (StirMs == 0) return -1;
            if (WokeMs == 0)
            {
                if (now - TickedMs > PauseMs) { StirMs += now - TickedMs; _noted = 0; }
                TickedMs = now;
                if (now - _noted >= NoteMs) { _noted = now; Keep(); }
                // Nobody was in the tomb to see it.
                if (now >= StirMs + StirsMs + UnseenMs) { WokeMs = SeenMs = StirMs + StirsMs; Keep(); }
            }
            return OmenAt(now - StirMs, StirsMs);
        }

        /// <summary>On the disk before anything follows from it.</summary>
        internal void Keep()
        {
            if (Folder == "") return;
            try { WorldSave.Store(Folder, Name, JsonSerializer.Serialize(this)); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushError($"EverQuest: cannot note the awakening of the Sleeper: {ex.Message}"); }
        }

        internal void Clear() { (StirMs, TickedMs, WokeMs, SeenMs, LeftMs, RampageMs, OverMs, Slain) = (0, 0, 0, 0, 0, 0, 0, false); Keep(); }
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
