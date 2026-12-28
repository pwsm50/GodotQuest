using System.Text.RegularExpressions;
using CampCheck.Shared;

namespace CampCheck;

/// <summary>
/// The very first start on a computer: reads the zones, creatures, items, icons and pictures from the player's own EverQuest
/// installation. It can be closed halfway and goes on the next time. docs/reference/packaging.md.
/// </summary>
internal sealed class EqSetup(string assets)
{
    /// <summary>The space that one and two installations take on the disk, with some to spare.</summary>
    private const double OneGb = 9, TwoGb = 12;
    internal static string UnfinishedFile(string root) => Path.Combine(root, "setup-unfinished.txt");
    private string Unfinished => UnfinishedFile(assets);

    /// <summary>What it is doing, how far it is from 0 to 1. Comes from other threads.</summary>
    internal event Action<string, double>? Progress;

    internal bool Needed => !File.Exists(Path.Combine(assets, "manifest.json")) || File.Exists(Unfinished);

    /// <summary>The folder to begin with: that of a setup that was interrupted, else EverQuest in its usual place, else empty.</summary>
    internal static string Suggested()
    {
        try
        {
            string unfinished = UnfinishedFile(EqAssetsIndex.ResolveAssetsRoot());
            if (File.Exists(unfinished) && File.ReadAllLines(unfinished).Where(IsEverQuest).ToList() is { Count: > 0 } before)
                return before.Count > 1 && Path.GetDirectoryName(before[0]) is { } both && before.All(f => Path.GetDirectoryName(f) == both) ? both : before[0];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return IsEverQuest(Legends) ? Legends : "";
    }

    /// <summary>Where Daybreak's installer puts EverQuest Legends. It alone has everything up to Kunark.</summary>
    private static string Legends => Path.GetFullPath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), "..", "Daybreak Game Company", "Installed Games", "EverQuest Legends"));

    /// <summary>True when EverQuest Legends is there as a whole, not halfway through its own download.</summary>
    internal static bool HasLegends => new[] { "global_chr.s3d", "gequip.s3d", "gfaydark.s3d", "qeynos.s3d", "sebilis.s3d" }.All(f => File.Exists(Path.Combine(Legends, f)));

    internal static bool IsEverQuest(string folder)
    {
        try { return File.Exists(Path.Combine(folder.Trim().Trim('"'), "global_chr.s3d")); }
        catch (ArgumentException) { return false; }
    }

    /// <summary>True for the client that emulators use, which has the later expansions in their old form.</summary>
    internal static bool IsOlder(string folder) => File.Exists(Path.Combine(folder, "sleeper.s3d")) || File.Exists(Path.Combine(folder, "postorms.s3d"));

    /// <summary>Why these folders will not do, or null.</summary>
    internal string? Problem(IReadOnlyList<string> folders)
    {
        if (folders.Count == 0) return "Choose the folder that EverQuest is installed in.";
        foreach (string folder in folders)
            if (!IsEverQuest(folder)) return $"This is not an EverQuest folder, because it has no global_chr.s3d: {folder}";
        try
        {
            double free = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(assets))!).AvailableFreeSpace / 1e9, wanted = folders.Count > 1 ? TwoGb : OneGb;
            // What an interrupted setup has already written is not needed again.
            if (free < wanted && !File.Exists(Unfinished)) return $"This needs about {wanted:0} GB on drive {Path.GetPathRoot(assets)}, and {free:0.0} GB are free.";
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException) { }
        return null;
    }

    /// <summary>Does all of it. Returns what went wrong, or null.</summary>
    /// <param name="only">For a try with a few archives only, such as "gfaydark,global,gequip".</param>
    internal async Task<string?> RunAsync(IReadOnlyList<string> folders, string? only = null)
    {
        // EverQuest Legends goes first, because its zones are the ones that the classic zones were built with.
        folders = folders.Select(f => Path.GetFullPath(f.Trim().Trim('"'))).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(IsOlder).Take(2).ToList();
        var last = new Queue<string>();
        try
        {
            Directory.CreateDirectory(assets);
            // Beginning over after an earlier setup was finished would mix the two.
            File.WriteAllLines(Unfinished, folders);
            string log = Path.Combine(assets, "setup-log.txt");
            File.WriteAllText(log, "");
            void Note(string line)
            {
                lock (last)
                {
                    last.Enqueue(line);
                    if (last.Count > 6) last.Dequeue();
                    File.AppendAllText(log, line + System.Environment.NewLine);
                }
            }
            for (int i = 0; i < folders.Count; i++)
            {
                // The names are those of the first computer: the main installation, and the older client with the later eras.
                string into = i == 0 ? "world" : "quarm", folder = folders[i];
                double from = (double)i / folders.Count, share = 1.0 / folders.Count;
                int parts = Math.Clamp(System.Environment.ProcessorCount / 2, 1, 4), plan = 0, done = 0;
                Progress?.Invoke("Looking through the archives", from * .97);
                void Line(string line)
                {
                    Note(line);
                    if (Regex.Match(line, @"^plan (\d+)$") is { Success: true } p) Interlocked.Add(ref plan, int.Parse(p.Groups[1].Value));
                    else if (Regex.Match(line, @"^(?:done )?(zone|mobs|items) (\S+?)(?:  | FAILED)") is { Success: true } d)
                    {
                        int now = Interlocked.Increment(ref done);
                        string what = d.Groups[1].Value switch { "zone" => "zone " + UI.ZoneNames.Of(d.Groups[2].Value), "mobs" => "creatures", _ => "items" };
                        Progress?.Invoke($"Reading {Path.GetFileName(folder)}: {what}  ({now} of {Math.Max(now, plan)})", (from + share * now / Math.Max(1, Math.Max(now, plan))) * .97);
                    }
                }
                string[] Arguments(params string[] more) => ["--eq", folder, "--into", into, "--assets", assets, "--resume", .. only != null ? new[] { "--only", only } : [], .. more];
                int[] codes = await Task.WhenAll(Enumerable.Range(1, parts).Select(n => EqTools.RunAsync(EqTools.Extractor(Arguments("--part", $"{n}/{parts}")), Line)));
                // 2 means that single archives could not be read, which costs a few creatures at most.
                if (codes.Any(c => c is not (0 or 2))) return Failed("EverQuest's files could not be read.");
                if (await EqTools.RunAsync(EqTools.Extractor(Arguments("--what", "index")), Note) != 0) return Failed("The list of what was read could not be written.");
            }
            var index = EqAssetsIndex.Load(assets);
            if (index.Zones.Count == 0) return Failed("There are no zones in that folder.");
            Progress?.Invoke("Copying icons and pictures", .98);
            foreach (string what in new[] { "--icons", "--loading-art", "--class-art", "--slot-art", "--fur-armor", "--spell-art" })
                foreach (string folder in folders)
                    if (await EqTools.RunAsync(EqTools.Converter(what, "--eq", folder, "--assets", assets), Note) == 0) break;
            // run.ps1 repairs the held items of older extractions. These are right already.
            Directory.CreateDirectory(Path.Combine(assets, EqAssetsIndex.HeldItemsFolder));
            File.WriteAllText(Path.Combine(assets, EqAssetsIndex.HeldItemsFolder, "done.txt"), "1");
            File.Delete(Unfinished);
            Progress?.Invoke($"{index.Zones.Count} zones are ready", 1);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException) { return Failed(ex.Message); }

        string Failed(string why)
        {
            lock (last) return $"{why}\n{string.Join("\n", last.TakeLast(3))}";
        }
    }
}
