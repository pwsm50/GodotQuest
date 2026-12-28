using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Builds and refills windows on another thread while the main thread draws frames and deletes what they threw away, the way
/// entering a zone does. A mistake here does not fail a line, it ends the game.
/// </summary>
internal static class WindowThreadChecks
{
    internal static async Task Run(Node host, GameplaySession game, string? assetsRoot)
    {
        await Repeat("the character window", () => new CharacterSheetUI(game.Character, assetsRoot), sheet =>
        {
            // Every picture is replaced.
            GameIcons.Repaint();
            sheet.Refresh();
        });
        await Repeat("the hotbar", () => new ActionBarUI(game.Character, game.Combat), bar => bar.Refresh());
        await Repeat("saved hotbars", () => new ActionBarUI(game.Character, game.Combat), bar => bar.Restore(bar.Snapshot(), []));

        async Task Repeat<T>(string name, Func<T> make, Action<T> change) where T : CanvasLayer
        {
            int rounds = 0;
            ulong until = Time.GetTicksMsec() + 15_000;
            while (Time.GetTicksMsec() < until)
            {
                var work = EngineWork.Run(() =>
                {
                    var window = make();
                    for (int i = 0; i < 400 && Time.GetTicksMsec() < until; i++, rounds++)
                    {
                        change(window);
                        window.Visible = true;
                        window.Visible = false;
                    }
                    return window;
                });
                while (!work.IsCompleted) await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
                (await work).QueueFree();
            }
            GD.Print($"THREADS ok   {name}, {rounds} times");
        }
    }
}
