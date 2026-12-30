using System.Text.Json;
using System.Text.Json.Nodes;
using Godot;

namespace CampCheck.Game.Items;

/// <summary>
/// The one thing of which a world ever has a single one: what Kerafyrm drops. It lies on a corpse like anything else, but only counts once somebody
/// takes it. Until then every Kerafyrm that is killed can leave one, and afterwards all that still lie somewhere are gone. Whoever has it may
/// trade it, sell it or lose it like any other thing. docs/reference/sleepers-tomb.md, docs/reference/duplication.md.
/// </summary>
internal static class Relic
{
    internal const int Number = 90020;
    private const string Name = "relic";

    internal static string? Id => DroppedItems.FindId(Number);
    internal static bool Is(string? item) => item != null && item == Id;

    /// <summary>What a world knows about it.</summary>
    internal sealed class Book
    {
        /// <summary>When somebody took it, or 0.</summary>
        public long TakenMs { get; set; }
        /// <summary>The character who took it, by id and by name.</summary>
        public string Winner { get; set; } = "";
        public string Called { get; set; } = "";
        /// <summary>It is on its way to them, or with them.</summary>
        public bool Given { get; set; }
        /// <summary>On a server: the characters who may take one off a corpse.</summary>
        public HashSet<string> Offered { get; set; } = [];

        internal bool Taken => TakenMs > 0;
        /// <summary>Where it is kept. The first is the world's own folder, the second survives when the host puts an old copy of that back.</summary>
        internal (string Folder, string Name)[] Places = [];

        /// <summary>The first who gets here has it. On the disk before anything is given. False when it is gone, or cannot be written down.</summary>
        internal bool Take(string winner, string called)
        {
            if (Taken) return false;
            (TakenMs, Winner, Called, Given) = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), winner, called, false);
            if (Keep()) return true;
            (TakenMs, Winner, Called) = (0, "", "");
            return false;
        }

        internal bool Offer(string character)
        {
            if (Taken) return false;
            if (Offered.Add(character)) Keep();
            return true;
        }

        internal void NoteGiven() { Given = true; Keep(); }

        internal bool Keep()
        {
            try { foreach (var (folder, name) in Places) WorldSave.Store(folder, name, JsonSerializer.Serialize(this), flush: true); return true; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushError($"EverQuest: cannot note who has the one piece: {ex.Message}"); return false; }
        }
    }

    /// <summary>Reads what is known. Taken once is taken for good, whichever copy says so.</summary>
    /// <param name="spare">A second place outside the world's folder.</param>
    /// <param name="lost">The world's own folder does not know what the second place knows, so it is from before that.</param>
    internal static Book Open(string folder, (string Folder, string Name)? spare, out bool lost)
    {
        Book own = Read(folder, Name) ?? new();
        Book? other = spare is { } s ? Read(s.Folder, s.Name) : null;
        lost = !own.Taken && other is { Taken: true };
        Book book = lost ? other! : own;
        book.Offered.UnionWith(own.Offered);
        book.Places = spare is { } two ? [(folder, Name), two] : [(folder, Name)];
        if (own.Taken != other?.Taken && (book.Taken || own.Taken)) book.Keep();
        return book;
    }

    private static Book? Read(string folder, string name)
    {
        foreach (string path in new[] { Path.Combine(folder, name + ".json"), Path.Combine(folder, name + ".json.bak") })
            try { if (File.Exists(path) && JsonSerializer.Deserialize<Book>(File.ReadAllText(path)) is { Offered: not null } book) return book; }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { GD.PushWarning($"EverQuest: cannot read {path}: {ex.Message}"); }
        return null;
    }

    // ------------------------------------------------------------------------------------------------ where it is

    /// <summary>What lies on a corpse has not been taken, and a list of names is not the thing itself.</summary>
    private static readonly HashSet<string> NotHeld = ["ZoneLoot", "Free", "NotForSale", "LootRules"];

    /// <summary>Whether somebody has it, by a saved character or zone.</summary>
    internal static bool IsIn(string text)
    {
        if (Id is not { } id || !text.Contains(id, StringComparison.Ordinal)) return false;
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
    internal static string Without(string text)
    {
        if (Id is not { } id || !text.Contains(id, StringComparison.Ordinal)) return text;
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

    /// <summary>Takes it off a corpse.</summary>
    internal static bool Strip(Remains corpse) => corpse.Drops.RemoveAll(d => Is(d.Id)) > 0;
}
