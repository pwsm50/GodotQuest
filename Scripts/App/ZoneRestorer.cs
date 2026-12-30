using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>Reads one zone from EverQuest again, if it is one of <see cref="RestoredZones"/>. docs/reference/eq-extractor.md</summary>
internal static class ZoneRestorer
{
    private static readonly object Gate = new();
    private static Task<int>? _built;

    /// <summary>Without EverQuest's files, or if anything fails, the zone stays as it is, which is better than none.</summary>
    internal static async Task RestoreAsync(string assetsRoot, EqZoneRef zone)
    {
        foreach (var part in zone.Parts) await RestoreAsync(assetsRoot, part);
        if (zone.Parts.Length > 0 || !RestoredZones.IsOld(zone)) return;
        string draft = Path.Combine(assetsRoot, $"_again-{zone.Code}-{System.Environment.ProcessId}");
        try
        {
            if (EqObjectModels.HomeOf(assetsRoot, zone.Code) is not { } eq) { GD.PushWarning($"EverQuest: {zone.Name} keeps its old trees, because the EverQuest folder it came from was not found."); return; }
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var said = new List<string>();
            void Line(string line) { lock (said) said.Add(line); }
            if (!EqTools.Packaged)
            {
                Task<int> build;
                lock (Gate) build = _built ??= EqTools.RunAsync(EqTools.ExtractorBuild(), Line);
                if (await build != 0) { Failed("the extractor was not built"); return; }
            }
            int code = await EqTools.RunAsync(EqTools.Extractor("--eq", eq, "--assets", draft, "--into", "world", "--what", "zones", "--only", zone.Code), Line);
            string from = Path.Combine(draft, "world", zone.Code, "Zone"), gltf = Path.Combine(from, zone.Code + ".gltf"), to = Path.GetDirectoryName(zone.FileFull)!;
            if (code != 0 || !File.Exists(gltf) || RestoredZones.IsOld(zone.Code, gltf)) { Failed($"the extractor ended with {code}"); return; }
            await Task.Run(() =>
            {
                // The mark comes last: whoever closes the game halfway gets all of it again.
                foreach (string file in Directory.GetFiles(from, "*", SearchOption.AllDirectories).OrderBy(f => Path.GetFileName(f) == RestoredZones.Mark))
                {
                    string there = Path.Combine(to, Path.GetRelativePath(from, file));
                    if (file.EndsWith(".png", StringComparison.OrdinalIgnoreCase) && File.Exists(there)) continue;
                    Directory.CreateDirectory(Path.GetDirectoryName(there)!);
                    File.Move(file, there, true);
                }
            });
            GD.Print($"EverQuest: {zone.Name} was read again in {clock.Elapsed.TotalSeconds:0.0} s");

            void Failed(string why) { lock (said) GD.PushWarning($"EverQuest: {zone.Name} keeps its old trees, {why}. {string.Join(" | ", said.TakeLast(4))}"); }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"EverQuest: {zone.Name} keeps its old trees. {ex.Message}"); }
        finally
        {
            try { if (Directory.Exists(draft)) Directory.Delete(draft, true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }
}
