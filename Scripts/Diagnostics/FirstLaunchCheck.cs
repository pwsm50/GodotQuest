using System.Diagnostics;
using CampCheck.Shared;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Plays the first launch in an installed game: "Game Files" comes before anything else, takes the folder in CAMP_CHECK_FIRST_LAUNCH and
/// leads to the menu. Start it with a separate APPDATA and an empty CAMPCHECK_EQ_ASSETS. CAMP_CHECK_PICTURES gets the pictures.
/// </summary>
internal static class FirstLaunchCheck
{
    internal static string Folder => OS.GetEnvironment("CAMP_CHECK_FIRST_LAUNCH");

    internal static async Task RunAsync(CampCheckApp app)
    {
        bool passed = true;
        void Check(bool ok, string text) { GD.Print($"FIRST {(ok ? "ok  " : "FAIL")} {text}"); passed &= ok; }
        SetupPage? Page() => app.FindChildren("SetupPage", "", true, false).OfType<SetupPage>().FirstOrDefault();
        async Task<bool> Soon(Func<bool> done, double seconds)
        {
            for (var clock = Stopwatch.StartNew(); !done(); await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame)) if (clock.Elapsed.TotalSeconds > seconds) return false;
            return true;
        }
        async Task Picture(string name)
        {
            string folder = OS.GetEnvironment("CAMP_CHECK_PICTURES");
            if (folder == "" || DisplayServer.GetName() == "headless") return;
            await app.ToSignal(app.GetTree().CreateTimer(1.5), SceneTreeTimer.SignalName.Timeout);
            await app.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = app.GetViewport().GetTexture().GetImage();
            image.SavePng(Path.Combine(folder, name + ".png"));
        }
        try
        {
            await Soon(() => Page() != null || app.Menu != null, 60);
            Check(Page() != null && app.Menu == null, "the game asks for its files before there is a menu");
            if (Page() is { } page)
            {
                page.Use(Folder);
                Check(page.Found is { Ready: not null }, $"{page.Status} {string.Join(", ", page.Found!.Has)}");
                await Picture("first-folder");
                page.FindChild("UseFolder", true, false).EmitSignal(BaseButton.SignalName.Pressed);
                Check(await Soon(() => Page() == null && app.Menu != null, 90), "Use This Folder leads to the menu");
                Check(EqAssetsIndex.ChosenFolder == Path.GetFullPath(Folder), "the folder is remembered");
                await Picture("first-menu");
                app.OpenLogin();
                await Soon(() => app.LoginPage != null, 5);
                await Picture("first-login");
                app.LoginPage!.FindChild("AntiCheat", true, false).EmitSignal(BaseButton.SignalName.Pressed);
                await Picture("first-anti-cheat");
                ((ScrollContainer)app.LoginPage.FindChild("Measures", true, false)).ScrollVertical = 100000;
                await Picture("first-anti-cheat-end");
                Check(app.LoginPage.GetNodeOrNull("AntiCheatPage") != null, "what is collected against cheating can be read before anybody logs in");
            }
        }
        catch (Exception ex) { Check(false, ex.ToString()); }
        app.Leave(passed ? 0 : 1);
    }
}
