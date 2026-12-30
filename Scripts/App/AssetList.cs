using System.IO.Compression;
using System.Security.Cryptography;
using CampCheck.Shared;
using CampCheck.World;

namespace CampCheck;

/// <summary>
/// The names, sizes and checksums of the files on a computer where everything works, to compare another folder with. It has nothing
/// of the files themselves. Made with --asset-list, kept in Scripts/Game/Content/AssetList.gz. docs/reference/packaging.md.
/// </summary>
internal static class AssetList
{
    internal const string Resource = "AssetList.gz";
    private sealed record Row(string Part, string Path, long Size, string Sum);
    /// <summary>How a folder compares. Lines is the whole report.</summary>
    internal sealed record Result(int Expected, int Missing, int Different, IReadOnlyList<string> Lines, string Summary);

    // Everything the game reads from an installation, now or while it is made ready.
    private static readonly string[] Patterns = ["*.s3d", "snd*.pfs", "*.xmi", "*.mp3", "*.emt", "spells_us.txt", "spellsnew.*"];

    internal static bool Exists => typeof(AssetList).Assembly.GetManifestResourceInfo(Resource) != null;

    /// <summary>Which installation this is: the two that the game knows have different files under the same names.</summary>
    private static string Kind(string installation) => EqSetup.IsOlder(installation) ? "classic" : "legends";

    private static IEnumerable<string> FilesOf(string installation)
    {
        var files = Patterns.SelectMany(p => Directory.EnumerateFiles(installation, p));
        foreach (string folder in new[] { "SpellEffects", Path.Combine("uifiles", "default") })
            if (Path.Combine(installation, folder) is var inside && Directory.Exists(inside)) files = files.Concat(Directory.EnumerateFiles(inside).Where(f => Path.GetExtension(f).ToLowerInvariant() is ".tga" or ".dds" or ".bmp" or ".xml"));
        return files.Distinct(StringComparer.OrdinalIgnoreCase);
    }

    private static IEnumerable<string> FilesOfReady(string ready)
        => Directory.EnumerateDirectories(ready).Where(d => EqSetup.IsEverQuest(d) == false && !Path.GetFileName(d).StartsWith('_'))
            .SelectMany(d => Directory.EnumerateFiles(d, "*", SearchOption.AllDirectories)).Where(f => !f.EndsWith("-log.txt", StringComparison.OrdinalIgnoreCase) && !Path.GetFileName(f).StartsWith("extract-log"));

    private static string Sum(string file)
    {
        using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 20);
        return Convert.ToHexString(MD5.HashData(stream))[..12];
    }

    /// <summary>Writes the list of this computer's files.</summary>
    internal static int Write(string assets, string target)
    {
        var parts = new List<(string Part, string Root, List<string> Files)> { ("ready", assets, FilesOfReady(assets).ToList()) };
        foreach (string source in EqObjectModels.Sources(assets).Where(Directory.Exists)) parts.Add((Kind(source), source, FilesOf(source).ToList()));
        var rows = parts.SelectMany(p => p.Files.Select(f => (p.Part, p.Root, File: f))).AsParallel().WithDegreeOfParallelism(4)
            .Select(x => new Row(x.Part, Path.GetRelativePath(x.Root, x.File).Replace('\\', '/').ToLowerInvariant(), new FileInfo(x.File).Length, Sum(x.File)))
            .OrderBy(r => r.Part, StringComparer.Ordinal).ThenBy(r => r.Path, StringComparer.Ordinal).ToList();
        using (var writer = new StreamWriter(new GZipStream(File.Create(target), CompressionLevel.SmallestSize)))
            foreach (var r in rows) writer.WriteLine($"{r.Part}|{r.Path}|{r.Size}|{r.Sum}");
        foreach (var p in rows.GroupBy(r => r.Part)) Console.WriteLine($"{p.Key}: {p.Count()} files, {p.Sum(r => r.Size) / 1e9:0.00} GB");
        Console.WriteLine($"{target}: {new FileInfo(target).Length / 1024} KB");
        return 0;
    }

    private static List<Row> Read(Stream? from = null)
    {
        using var reader = new StreamReader(new GZipStream(from ?? typeof(AssetList).Assembly.GetManifestResourceStream(Resource)!, CompressionMode.Decompress));
        var rows = new List<Row>();
        while (reader.ReadLine() is { } line)
            if (line.Split('|') is { Length: 4 } f) rows.Add(new(f[0], f[1], long.Parse(f[2]), f[3]));
        return rows;
    }

    /// <summary>Compares a folder with the list. Runs on another thread, because it reads every file when contents are wanted.</summary>
    internal static Result Compare(AssetFolder.Finding found, bool contents, Action<double>? progress = null, Stream? list = null)
    {
        var known = Read(list).GroupBy(r => r.Part).ToDictionary(g => g.Key, g => g.ToList());
        var lines = new List<string> { $"Compared with the list on {DateTime.Now:yyyy-MM-dd HH:mm}: {found.Folder}" };
        int expected = 0, missing = 0, different = 0;
        var jobs = new List<(string Name, string Root, List<Row> Rows)>();
        if (found.Ready is { } ready && known.TryGetValue("ready", out var prepared))
        {
            // Files made ready by the setup, which leaves its log, or on another computer lie in other folders and differ in their bytes. Then only what is in the list counts.
            var folders = prepared.Select(r => r.Path.Split('/')[0]).Distinct().ToList();
            if (!File.Exists(Path.Combine(ready, "setup-log.txt")) && folders.All(f => Directory.Exists(Path.Combine(ready, f)))) jobs.Add(("Prepared files", ready, prepared));
            else
            {
                var index = EqAssetsIndex.Load(ready);
                var zones = prepared.Select(r => System.Text.RegularExpressions.Regex.Match(r.Path, @"/([^/]+)/zone/\1\.gltf$")).Where(m => m.Success).Select(m => m.Groups[1].Value).Distinct().ToList();
                var gone = zones.Where(z => !(index.Zones.TryGetValue(z, out var there) || index.Ingredients.TryGetValue(z, out there)) || !File.Exists(there.FileFull)).ToList();
                expected += zones.Count; missing += gone.Count;
                lines.Add($"These files were made ready again and differ in small ways, so only the zones are compared: {zones.Count - gone.Count} of {zones.Count} are here.");
                lines.AddRange(gone.Select(z => $"MISSING    zone {UI.ZoneNames.Of(z)} ({z})"));
            }
        }
        foreach (string installation in found.Installations)
            if (known.TryGetValue(Kind(installation), out var rows)) jobs.Add((Path.GetFileName(installation.TrimEnd('\\', '/')), installation, rows));
        long all = jobs.Sum(j => j.Rows.Sum(r => contents ? r.Size : 1)), done = 0;
        foreach (var (name, root, rows) in jobs)
        {
            expected += rows.Count;
            var wrong = rows.AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(r =>
            {
                var file = new FileInfo(Path.Combine(root, r.Path.Replace('/', Path.DirectorySeparatorChar)));
                string? says = null;
                try
                {
                    if (!file.Exists) says = "MISSING    ";
                    else if (file.Length != r.Size) says = $"OTHER SIZE ({file.Length} instead of {r.Size})  ";
                    else if (contents && Sum(file.FullName) != r.Sum) says = "OTHER CONTENT  ";
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { says = "UNREADABLE  "; }
                long now = Interlocked.Add(ref done, contents ? r.Size : 1);
                if (now % 64 == 0 || contents) progress?.Invoke((double)now / Math.Max(1, all));
                return says == null ? null : says + r.Path;
            }).OfType<string>().ToList();
            int gone = wrong.Count(w => w.StartsWith("MISSING"));
            missing += gone; different += wrong.Count - gone;
            lines.Add($"{name}: {rows.Count} files expected, {gone} missing, {wrong.Count - gone} different");
            lines.AddRange(wrong);
        }
        string summary = expected == 0 ? "The list has nothing to compare this folder with."
            : missing + different == 0 ? $"All {expected:N0} files are there{(contents ? " and the same" : " with the right size")}."
            : $"{missing:N0} of {expected:N0} files are missing and {different:N0} differ.";
        return new(expected, missing, different, lines, summary);
    }
}
