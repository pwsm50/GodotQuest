using CampCheck.Shared;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// The first start on a computer, before there is anything to show.
public abstract partial class CampCheckApp
{
    /// <summary>Asks for the folder with the game's files, when there is none yet or it is gone. False when the player quits instead.</summary>
    private async Task<bool> PrepareEverQuestAsync(CmdLineOptions opts)
    {
        bool gone = opts.Assets == null && EqAssetsIndex.ChosenFolder is { } chosen && !AssetFolder.Exists(chosen);
        if (!gone && !new EqSetup(EqAssetsIndex.ResolveAssetsRoot(opts.Assets)).Needed) return true;
        if (await AskForFolderAsync(gone ? "" : EqSetup.Suggested(), gone ? $"The folder that the game used is not there any more: {EqAssetsIndex.ChosenFolder!.Replace(";", " and ")}" : null, true) is not { } pick)
        {
            Leave(0);
            return false;
        }
        (opts.Assets, opts.Cache) = (pick.Assets, null);
        ZoneNames.Forget();
        GameIcons.UseAssets(pick.Assets);
        return true;
    }

    private async Task<(string Folder, string Assets)?> AskForFolderAsync(string folder, string? notice, bool first)
    {
        var page = new SetupPage(folder, notice, first);
        var layer = new CanvasLayer { Layer = 90 };
        AddChild(layer);
        layer.AddChild(page);
        var pick = await page.Finished;
        layer.QueueFree();
        if (pick is { } p) AssetFolder.Remember(p.Folder, p.Assets);
        return pick;
    }

    private bool _askingForFolder;

    /// <summary>"Game Files" in the menu. Another folder means other models, icons and sounds everywhere, so the game starts again.</summary>
    private async Task ChangeFolderAsync()
    {
        if (_askingForFolder || _opts == null) return;
        _askingForFolder = true;
        try
        {
            string now = EqAssetsIndex.ResolveAssetsRoot(_opts.Assets);
            if (await AskForFolderAsync(EqAssetsIndex.ChosenFolder ?? now, null, false) is not { } pick || AssetFolder.Same(pick.Assets, now)) return;
            var arguments = OS.GetCmdlineArgs().ToList();
            var own = OS.GetCmdlineUserArgs().ToList();
            foreach (string name in new[] { "--assets", "--cache" })
                if (own.IndexOf(name) is >= 0 and var at) own.RemoveRange(at, Math.Min(2, own.Count - at));
            if (arguments.IndexOf("--") is >= 0 and var split) arguments.RemoveRange(split, arguments.Count - split);
            // Godot leaves this one out of the list. The packaged game has its project inside.
            if (!EqTools.Packaged && !arguments.Contains("--path")) arguments.InsertRange(0, ["--path", ProjectSettings.GlobalizePath("res://")]);
            OS.SetRestartOnExit(true, [.. arguments, "--", .. own]);
            Leave(0);
        }
        finally { _askingForFolder = false; }
    }

    /// <summary>--asset-list: writes the names, sizes and checksums of this computer's files. --asset-check: compares a folder with them.</summary>
    private static int CompareAlone(CmdLineOptions opts)
    {
        string assets = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        if (opts.AssetList != null) return AssetList.Write(assets, opts.AssetList);
        var result = AssetList.Compare(AssetFolder.Look(opts.AssetCheck!), true);
        foreach (string line in result.Lines) Console.WriteLine(line);
        Console.WriteLine(result.Summary);
        return result.Expected > 0 && result.Missing + result.Different == 0 ? 0 : 1;
    }

    /// <summary>The same without a window: --prepare "folder;folder".</summary>
    private static async Task<int> PrepareAloneAsync(CmdLineOptions opts)
    {
        EqSetup setup;
        // One folder is chosen as on the first launch, and remembered. host.ps1 does that.
        bool pick = opts.Assets == null && !opts.Prepare!.Contains(';');
        var found = pick ? AssetFolder.Look(opts.Prepare!) : null;
        if (found is { Usable: false })
        {
            Console.Error.WriteLine("This folder has neither an EverQuest installation nor files that are ready for this game.");
            return 1;
        }
        if (found?.Ready is { } ready) { AssetFolder.Remember(found.Folder, ready); return 0; }
        string assets = found != null ? AssetFolder.PlaceFor(found.Installations) : EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        setup = new EqSetup(assets);
        var folders = found?.Installations ?? opts.Prepare!.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        setup.Progress += (what, part) => Console.WriteLine($"{part:P0}  {what}");
        string? problem = !setup.Needed && pick ? null : setup.Problem(folders) ?? await setup.RunAsync(folders, opts.PrepareOnly);
        if (problem == null)
        {
            if (found != null) AssetFolder.Remember(found.Folder, assets);
            return 0;
        }
        Console.Error.WriteLine(problem);
        return 1;
    }
}
