using System.Text.Json;
using System.Text.Json.Nodes;
using Godot;

namespace CampCheck.Game.Items;

/// <summary>
/// Mythical items. A world ever has a single one of each, and only those who took part in the kill can loot it. It lies on a corpse like anything
/// else, but only counts once somebody takes it. Until then every kill can leave one, and afterwards all that still lie somewhere are gone. Whoever
/// has it may trade it or lose it like any other thing. docs/reference/mythical-items.md, docs/reference/duplication.md.
/// </summary>
internal static class Relic
{
    /// <summary>The Breastplate of the Sleeper.</summary>
    internal const int Number = 90020;
    private const string Name = "relic";

    internal static bool Is(string? item) => item != null && ItemDatabase.Get(item) is { IsMythical: true };
    internal static int NumberOf(string item) => DroppedItems.NumberOf(item) ?? 0;

    /// <summary>What was looted, by whom and when.</summary>
    internal sealed class Loot
    {
        public int Item { get; set; }
        public long TakenMs { get; set; }
        /// <summary>The character who took it, by id and by name.</summary>
        public string Winner { get; set; } = "";
        public string Called { get; set; } = "";
        /// <summary>It is on its way to them, or with them.</summary>
        public bool Given { get; set; }
    }

    /// <summary>On a server: a death that left such items behind.</summary>
    internal sealed class Kill
    {
        public string Boss { get; set; } = "";
        public string Zone { get; set; } = "";
        public long AtMs { get; set; }
        public List<int> Items { get; set; } = [];
        /// <summary>Who may loot them, by the character's id: the name. They took part and were connected when it died, or a game master has added them.</summary>
        public Dictionary<string, string> Fought { get; set; } = [];
        /// <summary>The character whose game has the corpse, or nobody.</summary>
        public string Holder { get; set; } = "";
        /// <summary>The free corpse that they lie on, or none.</summary>
        public string Corpse { get; set; } = "";
    }

    /// <summary>What a world knows about them.</summary>
    internal sealed class Book
    {
        private const int MostKills = 20;
        public List<Loot> Looted { get; set; } = [];
        public List<Kill> Kills { get; set; } = [];

        /// <summary>Where it is kept. The first is the world's own folder, the second survives when the host puts an old copy of that back.</summary>
        internal (string Folder, string Name)[] Places = [];

        internal Loot? Of(int item) => Looted.Find(l => l.Item == item);
        internal bool Taken(int item) => Of(item) != null;

        /// <summary>The first who gets here has it. On the disk before anything is given. Null when it is gone, or cannot be written down.</summary>
        internal Loot? Take(int item, string winner, string called)
        {
            if (item == 0 || Taken(item)) return null;
            var loot = new Loot { Item = item, TakenMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), Winner = winner, Called = called };
            Looted.Add(loot);
            if (Keep()) return loot;
            Looted.Remove(loot);
            return null;
        }

        internal void Add(Kill kill)
        {
            Kills.Add(kill);
            if (Kills.Count > MostKills) Kills.RemoveAt(0);
            Keep();
        }

        /// <summary>The death whose corpse this character's game has, with that item on it.</summary>
        internal Kill? Held(string character, int item) => Kills.FindLast(k => k.Holder == character && k.Items.Contains(item));
        internal Kill? On(string corpse) => Kills.FindLast(k => k.Corpse == corpse);
        /// <summary>The last death that left something which nobody has yet.</summary>
        internal Kill? Open => Kills.FindLast(k => k.Items.Any(i => !Taken(i)));

        internal void NoteGiven(Loot loot) { loot.Given = true; Keep(); }

        internal bool Keep()
        {
            try { foreach (var (folder, name) in Places) WorldSave.Store(folder, name, JsonSerializer.Serialize(this), flush: true); return true; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushError($"EverQuest: cannot note who has a mythical item: {ex.Message}"); return false; }
        }
    }

    /// <summary>Reads what is known. Taken once is taken for good, whichever copy says so.</summary>
    /// <param name="spare">A second place outside the world's folder.</param>
    /// <param name="lost">What the world's own folder does not know, but the second place does, so the folder is from before that.</param>
    internal static Book Open(string folder, (string Folder, string Name)? spare, out List<Loot> lost)
    {
        Book book = Read(folder, Name) ?? new();
        Book other = (spare is { } s ? Read(s.Folder, s.Name) : null) ?? new();
        lost = other.Looted.Where(l => !book.Taken(l.Item)).ToList();
        book.Looted.AddRange(lost);
        book.Places = spare is { } two ? [(folder, Name), two] : [(folder, Name)];
        if (book.Looted.Count > other.Looted.Count || lost.Count > 0) book.Keep();
        return book;
    }

    private static Book? Read(string folder, string name)
    {
        foreach (string path in new[] { Path.Combine(folder, name + ".json"), Path.Combine(folder, name + ".json.bak") })
            try { if (File.Exists(path) && JsonSerializer.Deserialize<Book>(File.ReadAllText(path)) is { Looted: not null, Kills: not null } book) return book; }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { GD.PushWarning($"EverQuest: cannot read {path}: {ex.Message}"); }
        return null;
    }

    // ------------------------------------------------------------------------------------------------ where it is

    /// <summary>What lies on a corpse has not been taken, and a list of names is not the thing itself.</summary>
    private static readonly HashSet<string> NotHeld = ["ZoneLoot", "Free", "NotForSale", "LootRules"];

    /// <summary>Whether somebody has it, by a saved character or zone.</summary>
    internal static bool IsIn(string text, string id)
    {
        if (!text.Contains(id, StringComparison.Ordinal)) return false;
        try { return Has(JsonNode.Parse(text), id); }
        // Rather none than two.
        catch (JsonException) { return true; }
    }

    private static bool Has(JsonNode? node, string id) => node switch
    {
        JsonObject all => all.Any(p => !NotHeld.Contains(p.Key) && Has(p.Value, id)),
        JsonArray list => list.Any(n => Has(n, id)),
        JsonValue value => value.TryGetValue(out string? text) && (text == id || text.StartsWith('{') && text.Contains(id, StringComparison.Ordinal)),
        _ => false,
    };

    /// <summary>A saved character without it.</summary>
    internal static string Without(string text, string id)
    {
        if (!text.Contains(id, StringComparison.Ordinal)) return text;
        var root = JsonNode.Parse(text)!;
        Remove(root, id);
        return root.ToJsonString();
    }

    private static bool IsIt(JsonNode? node, string id)
        => node is JsonValue value && value.TryGetValue(out string? text) && text == id || node is JsonObject thing && thing["Id"] is JsonValue name && name.TryGetValue(out string? its) && its == id;

    private static void Remove(JsonNode? node, string id)
    {
        if (node is JsonObject all)
            foreach (var (key, value) in all.ToList())
            {
                if (IsIt(value, id)) all.Remove(key);
                else Remove(value, id);
            }
        else if (node is JsonArray list)
            for (int i = list.Count - 1; i >= 0; i--)
            {
                // An empty place in a bag stays a place.
                if (list[i] is JsonObject && IsIt(list[i], id)) list[i] = null;
                else if (IsIt(list[i], id)) list.RemoveAt(i);
                else Remove(list[i], id);
            }
    }

    internal static bool LiesOn(Remains corpse) => corpse.Drops.Any(d => Is(d.Id));

    /// <summary>Takes such items off a corpse, all or only some.</summary>
    internal static bool Strip(Remains corpse, Func<string, bool>? which = null) => corpse.Drops.RemoveAll(d => Is(d.Id) && which?.Invoke(d.Id) != false) > 0;
}
