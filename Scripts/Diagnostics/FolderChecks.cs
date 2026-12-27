using System.IO.Compression;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Checks what the game says about folders: prepared files, installations, empty ones, and the comparison with a list.</summary>
internal static class FolderChecks
{
    internal static async Task<bool> RunAsync(Node app, string prepared)
    {
        int failures = 0;
        void Check(bool ok, string text)
        {
            GD.Print($"FOLDER {(ok ? "ok  " : "FAIL")} {text}");
            if (!ok) failures++;
        }
        string root = Directory.CreateTempSubdirectory("eq-folder-").FullName;
        try
        {
            string legends = Path.Combine(root, "both", "EverQuest Legends"), older = Path.Combine(root, "both", "Older"), empty = Path.Combine(root, "empty");
            foreach (string folder in new[] { legends, older, empty }) Directory.CreateDirectory(folder);
            foreach (string name in new[] { "global_chr.s3d", "gequip.s3d", "gfaydark.s3d", "snd1.pfs" }) File.WriteAllText(Path.Combine(legends, name), "legends " + name);
            foreach (string name in new[] { "global_chr.s3d", "sleeper.s3d", "gfaydark.xmi" }) File.WriteAllText(Path.Combine(older, name), "older " + name);

            var ready = AssetFolder.Look(prepared);
            Check(ready.Usable && ready.Ready == Path.GetFullPath(prepared), $"prepared files are used as they are: {string.Join(", ", ready.Has)}; missing {string.Join(", ", ready.Missing)}");
            var both = AssetFolder.Look(Path.Combine(root, "both"));
            Check(both.Ready == null && both.Installations.Count == 2, "two installations side by side are both found");
            Check(both.Has.Contains("music") && both.Has.Contains("sounds") && both.Missing.Contains("icons"), $"they have {string.Join(", ", both.Has)} and lack {string.Join(", ", both.Missing)}");
            Check(AssetFolder.Look(legends).Installations is [var one] && AssetFolder.Same(one, legends), "one installation is found when its own folder is picked");
            Check(!AssetFolder.Look(empty).Usable && !AssetFolder.Look(Path.Combine(root, "none")).Usable && !AssetFolder.Look("").Usable, "an empty folder, one that does not exist and no folder are refused");

            using var list = new MemoryStream();
            using (var writer = new StreamWriter(new GZipStream(list, CompressionLevel.Fastest, true)))
            {
                foreach (string name in new[] { "gequip.s3d", "gfaydark.s3d", "snd1.pfs" }) Row(name, name == "snd1.pfs" ? "000000000000" : null);
                writer.WriteLine("legends|qeynos.s3d|5|000000000000");
                void Row(string name, string? sum)
                {
                    byte[] bytes = File.ReadAllBytes(Path.Combine(legends, name));
                    writer.WriteLine($"legends|{name}|{bytes.Length}|{sum ?? Convert.ToHexString(System.Security.Cryptography.MD5.HashData(bytes))[..12]}");
                }
            }
            list.Position = 0;
            var result = AssetList.Compare(both, true, null, list);
            Check(result is { Expected: 4, Missing: 1, Different: 1 }, $"the comparison names one missing and one changed file: {result.Summary}");
            Check(result.Lines.Any(l => l.StartsWith("MISSING") && l.EndsWith("qeynos.s3d")) && result.Lines.Any(l => l.StartsWith("OTHER CONTENT") && l.EndsWith("snd1.pfs")), "both are in the report");

            var page = new SetupPage("", null, true);
            app.AddChild(page);
            page.Use(empty);
            Check(page.Status.Contains("cannot use"), $"the window says so: {page.Status}");
            page.Use(prepared);
            await page.BeginAsync();
            Check(page.Finished.IsCompleted && page.Finished.Result?.Assets == Path.GetFullPath(prepared), "Use This Folder takes prepared files at once");
            page.QueueFree();
        }
        catch (Exception ex) { Check(false, ex.ToString()); }
        finally { Directory.Delete(root, true); }
        return failures == 0;
    }
}
