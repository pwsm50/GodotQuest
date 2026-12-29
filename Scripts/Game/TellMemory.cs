namespace CampCheck;

/// <summary>A private tell as this computer remembers it.</summary>
/// <param name="Text">Null for one that the player could not fully understand. It cannot be shared.</param>
internal sealed record KeptTell(DateTime At, string With, bool Mine, string? Text);

/// <summary>
/// The private tells of this evening, only in the memory of this computer, so that the player can pick some for the staff of a server. They
/// are gone when the game is closed. The server keeps no text of them. docs/reference/game-masters.md, "Private tells".
/// </summary>
internal static class TellMemory
{
    private const int Most = 500;
    private static readonly Dictionary<string, List<KeptTell>> Kept = new();

    internal static void Keep(string who, KeptTell tell)
    {
        if (!Kept.TryGetValue(who, out var all)) Kept[who] = all = [];
        all.Add(tell);
        if (all.Count > Most) all.RemoveAt(0);
    }

    internal static List<KeptTell> Of(string who) => [.. Kept.GetValueOrDefault(who) ?? []];
}
