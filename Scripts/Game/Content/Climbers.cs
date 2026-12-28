using System.Text.Json;

namespace CampCheck.Game.Content;

/// <summary>Which creatures climb ladders, from Climbers.json.</summary>
internal static class Climbers
{
    private static readonly Lazy<HashSet<string>> Models = new(() =>
    {
        using var stream = typeof(Climbers).Assembly.GetManifestResourceStream("Climbers.json")!;
        using var file = JsonDocument.Parse(stream);
        return file.RootElement.GetProperty("climbers").EnumerateObject().Select(m => m.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
    });

    internal static bool Has(NpcDef npc) => npc.ModelCode.Trim() is var model && (Models.Value.Contains(model) || Models.Value.Contains(model.Split('.')[0]));
}
