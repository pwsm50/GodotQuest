using System.Text.Json;
using CampCheck.Game.Items;

namespace CampCheck.Game.Content;

/// <summary>What is written in books, notes and letters, from Books.json (tools/import-books.cjs). docs/reference/books.md</summary>
internal static class Books
{
    private static readonly Lazy<Dictionary<string, string>> Texts = new(() =>
    {
        using var stream = typeof(Books).Assembly.GetManifestResourceStream("Books.json") ?? throw new InvalidOperationException("Books.json is not embedded");
        return JsonSerializer.Deserialize<Dictionary<string, string>>(stream)!;
    });

    internal static int Count => Texts.Value.Count;

    /// <summary>The text of an item, or null for one whose text no source has.</summary>
    internal static string? In(ItemDef item) => Texts.Value.GetValueOrDefault(item.Text);
}
