using System.IO.Compression;
using CampCheck.Shared;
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
            // Two folders in different places, in either order.
            string elsewhere = Path.Combine(root, "elsewhere", "Quarm");
            Directory.CreateDirectory(elsewhere);
            foreach (string name in new[] { "global_chr.s3d", "sleeper.s3d", "gfaydark.xmi" }) File.WriteAllText(Path.Combine(elsewhere, name), "older " + name);
            foreach (string choice in new[] { $"{legends};{elsewhere}", $"{elsewhere}; \"{legends}\"" })
                Check(AssetFolder.Look(choice) is { Ready: null, Installations.Count: 2 } apart && apart.Has.Contains("music") && apart.Has.Contains("sounds"), "two installations in different places are both found");
            Check(!AssetFolder.Look($"{legends};{Path.Combine(root, "none")}").Usable, "a second folder that does not exist is refused");
            Check(AssetFolder.Look(legends).Installations is [var one] && AssetFolder.Same(one, legends), "one installation is found when its own folder is picked");
            Check(!AssetFolder.Look(empty).Usable && !AssetFolder.Look(Path.Combine(root, "none")).Usable && !AssetFolder.Look("").Usable, "an empty folder, one that does not exist and no folder are refused");

            // Where a project and an installed game keep the prepared files.
            string project = Path.Combine(root, "project"), shared = Path.Combine(root, "shared"), own = Path.Combine(project, EqPlace.FolderName);
            Check(EqPlace.Choose(project, shared) == own && EqPlace.Choose(null, shared) == shared, "a new project keeps its files inside itself, an installed game does not");
            Directory.CreateDirectory(Path.Combine(shared, EqPlace.Assets));
            Directory.CreateDirectory(own);
            Check(EqPlace.Choose(project, shared) == shared, "a project whose files are in the old place goes on with them");
            Directory.CreateDirectory(Path.Combine(own, EqPlace.Assets));
            Check(EqPlace.Choose(project, shared) == own && EqPlace.Choose(null, shared) == shared, "files in the project come first, and only for the project");

            string picture = Path.Combine(own, EqPlace.Assets, "world", "a.png"), before = Path.Combine(root, "gone", EqPlace.Assets, "world", "a.png");
            Directory.CreateDirectory(Path.GetDirectoryName(picture)!);
            File.WriteAllText(picture, "");
            Check(EqPlace.Moved(before, Path.Combine(own, EqPlace.Assets)) == picture && EqPlace.Moved(picture, shared) == picture && EqPlace.Moved(before, shared) == before, "a picture is found again after its folder has moved");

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
            page.Use($"{legends};{elsewhere}");
            Check(page.Found is { Installations.Count: 2 } && page.Status.StartsWith("2 EverQuest") && ((LineEdit)page.FindChild("Second", true, false)).Text == elsewhere, $"the window takes two folders: {page.Status}");
            page.Use($"{legends};{empty}");
            Check(page.Status.Contains(empty) && ((Button)page.FindChild("UseFolder", true, false)).Disabled, $"a useless second folder is named: {page.Status}");
            if (OS.GetEnvironment("CAMP_CHECK_PICTURES") is { Length: > 0 } pictures && DisplayServer.GetName() != "headless")
            {
                page.Use($"{legends};{elsewhere}");
                await app.ToSignal(app.GetTree().CreateTimer(1.5), SceneTreeTimer.SignalName.Timeout);
                await app.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var image = app.GetViewport().GetTexture().GetImage();
                image.SavePng(Path.Combine(pictures, "game-files.png"));
            }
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
