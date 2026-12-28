using System.Text.RegularExpressions;

namespace CampCheck.Game.Items;

/// <summary>
/// Items in what players say. They travel as text, "[Short Sword]", so every item that somebody types by name in brackets is a link too.
/// Where several items share a name, all but the first carry their id, "[Short Sword #id]".
/// </summary>
internal static partial class ItemLinks
{
    private static readonly Lazy<Dictionary<string, string>> ByName = new(() =>
        ItemDatabase.All.GroupBy(i => i.Name, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase));

    internal static string To(ItemDef item)
        => ByName.Value.GetValueOrDefault(item.Name) == item.Id ? $"[{item.Name}]" : $"[{item.Name} #{item.Id}]";

    /// <summary>The text in pieces. Those that stand for an item have its id.</summary>
    internal static IEnumerable<(string Text, string? Id)> Pieces(string text)
    {
        int at = 0;
        foreach (Match m in text.Contains('[') ? Shape().Matches(text) : Enumerable.Empty<Match>())
        {
            var item = m.Groups["id"].Success ? ItemDatabase.Get(m.Groups["id"].Value) : null;
            // Some names have a # of their own, such as "Room Key #1".
            if (item == null && ByName.Value.TryGetValue(m.Value[1..^1], out string? id)) item = ItemDatabase.Get(id);
            if (item == null) continue;
            if (m.Index > at) yield return (text[at..m.Index], null);
            // The item's own name, so that nobody can pass one thing off as another.
            yield return ($"[{item.Name}]", item.Id);
            at = m.Index + m.Length;
        }
        if (at < text.Length) yield return (text[at..], null);
    }

    internal static string Plain(string text) => string.Concat(Pieces(text).Select(p => p.Text));

    [GeneratedRegex(@"\[(?<name>[^\[\]]{1,80}?)( #(?<id>[^\[\]\s]{1,80}))?\]")]
    private static partial Regex Shape();
}
