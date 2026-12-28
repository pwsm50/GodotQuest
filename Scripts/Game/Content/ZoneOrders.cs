using System.Text.Json;
using Godot;

namespace CampCheck.Game.Content;

/// <summary>
/// What a scripted event in one zone did to another. EverQuest has every zone running and tells it at once. Here most of them sleep,
/// so it is written down beside the saved zones and done when somebody arrives. Two hours later, when EverQuest's own scripts
/// start such a zone over, it is forgotten.
/// </summary>
internal static class ZoneOrders
{
    internal const long LastsMs = 2 * 60 * 60 * 1000;
    private const string Name = "orders";
    private const int Most = 60;

    /// <param name="Set">Spawn conditions and their new values, in order.</param>
    internal sealed record Order(long AtMs, List<int[]> Set)
    {
        internal long EndsMs => AtMs + LastsMs;
    }

    private static long NowMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    private static Dictionary<string, Order> Read(string folder)
    {
        string path = Path.Combine(folder, Name + ".json");
        try
        {
            if (!File.Exists(path)) return new();
            var all = JsonSerializer.Deserialize<Dictionary<string, Order>>(File.ReadAllText(path)) ?? new();
            return all.Where(o => o.Value?.Set != null && o.Value.EndsMs > NowMs && o.Value.Set.All(s => s is { Length: 2 })).ToDictionary(o => o.Key, o => o.Value);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"EverQuest: cannot read {path}: {ex.Message}");
            return new();
        }
    }

    internal static Order? For(string folder, string zone) => Read(folder).GetValueOrDefault(zone);

    internal static void Add(string folder, string zone, int condition, int value)
    {
        var all = Read(folder);
        var set = all.TryGetValue(zone, out var old) ? old.Set : [];
        set.Add([condition, value]);
        if (set.Count > Most) set.RemoveRange(0, set.Count - Most);
        all[zone] = new Order(NowMs, set);
        try { WorldSave.Store(folder, Name, JsonSerializer.Serialize(all)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"EverQuest: cannot note what happens to {zone}: {ex.Message}"); }
    }

    /// <summary>Whether a zone has such a condition and only scripts change it. The boats' own ones are not part of this.</summary>
    internal static bool Has(string zone, int condition) => ZonePopulation.Load(zone)?.Conditions.TryGetValue(condition, out var c) == true && c.IsScripted;
}
