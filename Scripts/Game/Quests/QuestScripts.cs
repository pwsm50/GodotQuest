using CampCheck.Shared;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace CampCheck.Game.Quests;

/// <summary>The emulator's quest scripts, unchanged, from the zip inside the game. docs/reference/quests.md says where they come from.</summary>
internal static partial class QuestScripts
{
    private static readonly Lazy<Dictionary<string, ZipArchiveEntry>> Files = new(() =>
    {
        var stream = typeof(QuestScripts).Assembly.GetManifestResourceStream("Quests.zip") ?? throw new InvalidOperationException("Quests.zip is not embedded");
        return new ZipArchive(stream).Entries.Where(e => e.FullName.EndsWith(".lua", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(e => e.FullName.Replace('\\', '/')[..^4], StringComparer.OrdinalIgnoreCase);
    });

    internal static IEnumerable<string> All => Files.Value.Keys;
    internal static IEnumerable<string> In(string zone) => Folders(zone).SelectMany(z => All.Where(f => f.StartsWith(z + "/", StringComparison.OrdinalIgnoreCase)));
    /// <summary>A joined zone has the scripts of all its parts.</summary>
    internal static string[] Folders(string zone) => JoinedZones.Find(zone)?.Parts.Select(p => p.Code).ToArray() ?? [zone];
    internal static bool Exists(string path) => Files.Value.ContainsKey(path);

    internal static string? Read(string path)
    {
        if (!Files.Value.TryGetValue(path, out var entry)) return null;
        lock (Files.Value)
        {
            using var reader = new StreamReader(entry.Open(), Encoding.Latin1);
            return reader.ReadToEnd();
        }
    }

    /// <summary>Every item some creature takes in a trade.</summary>
    internal static HashSet<int> Wanted => WantedItems.Value;
    private static readonly Lazy<HashSet<int>> WantedItems = new(() => All
        .SelectMany(f => TradeItem().Matches(Read(f)!).Select(m => int.Parse(m.Groups[1].Value))).ToHashSet());
    /// <summary>Every item that this script takes, whoever brings it.</summary>
    internal static IEnumerable<int> WantedBy(string path) => Read(path) is { } text ? TradeItem().Matches(text).Select(m => int.Parse(m.Groups[1].Value)).Distinct() : [];
    [GeneratedRegex(@"\bitem[1-4]\s*=\s*(\d{4,6})\b")]
    private static partial Regex TradeItem();

    /// <summary>Creatures whose script is not the one their name leads to. Empty for those without any.</summary>
    private static readonly Lazy<Dictionary<int, string>> Own = new(() =>
    {
        using var doc = Content.ZonePopulation.Open("_scripts", "Quests")!;
        return doc.RootElement.EnumerateObject().ToDictionary(p => int.Parse(p.Name), p => p.Value.GetString()!);
    });

    /// <summary>The script of a creature: by number, then by name, first the zone's own and then the one for every zone.</summary>
    internal static string? Find(string zone, int type, string name)
    {
        zone = Content.JoinedContent.HomeOf(zone, type);
        if (Own.Value.TryGetValue(type, out string? own)) return own.Length > 0 && Exists($"{zone}/{own}") ? $"{zone}/{own}" : null;
        string file = name.Trim().Replace(' ', '_').Replace('`', '-').Replace('\'', '-');
        foreach (string folder in new[] { zone, "global" })
            foreach (string candidate in new[] { type.ToString(), file, "#" + file })
                if (candidate.Length > 0 && Exists($"{folder}/{candidate}")) return $"{folder}/{candidate}";
        return null;
    }
}
