using CampCheck.Shared;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The loading screen with its painting, without it, with a broken one, and with an error. CAMP_CHECK_LOADING_ONLY=1.</summary>
internal static class LoadingScreenChecks
{
    internal static async Task Run(Node host, Func<string, Task> capture)
    {
        string assets = GameIcons.AssetsRoot;
        string broken = Path.Combine(Path.GetTempPath(), "campcheck-loading-" + Guid.NewGuid().ToString("N"));
        string art = Path.Combine(broken, LoadingArt.Folder, LoadingArt.FileName);
        Directory.CreateDirectory(Path.GetDirectoryName(art)!);
        try
        {
            bool installed = File.Exists(Path.Combine(assets, LoadingArt.Folder, LoadingArt.FileName));
            await Show("loading", installed, false);
            await Show("loading-error", installed, true);
            GameIcons.UseAssets(assets + "-missing");
            await Show("loading-no-art", false, false);
            await Show("loading-no-art-error", false, true);
            GameIcons.UseAssets(broken);
            File.WriteAllText(art, "not a picture");
            await Show("loading-broken-art", false, false);
        }
        finally
        {
            GameIcons.UseAssets(assets);
            File.Delete(art);
            Directory.Delete(Path.GetDirectoryName(art)!);
            Directory.Delete(broken);
        }
        GD.Print("LOADING ok");

        async Task Show(string name, bool painted, bool error)
        {
            ulong start = Time.GetTicksMsec();
            var screen = new LoadingScreen("ENTERING WORLD");
            host.AddChild(screen);
            GD.Print($"LOADING {name}: art={screen.HasArt}, built in {Time.GetTicksMsec() - start} ms");
            if (screen.HasArt != painted) throw new InvalidOperationException($"{name}: expected art={painted}");
            screen.SetStatus("Building zone meshes and far-mob LOD...", .66, "1065 cells, 3 LOD tiers, 13 mob material(s)");
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
            if (error) screen.ShowError("The zone could not be loaded.", "Run the converter first, then start again. See README.md for the exact commands.\n\n" +
                string.Join(" ", Enumerable.Repeat("Could not find a part of the path 'C:\\Example\\godot-cache\\gfaydark\\zone.json'.", 6)));
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
            var room = screen.GetViewport().GetVisibleRect();
            if (!room.Encloses(screen.CardRect)) throw new InvalidOperationException($"{name}: window {screen.CardRect} is outside {room}");
            await capture(name);
            screen.QueueFree();
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }
}
