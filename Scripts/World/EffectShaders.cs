using Godot;

namespace CampCheck.World;

/// <summary>
/// The shaders of water, fire, sky and the like. The first use of one holds up the game for up to half a second, so all of them
/// are loaded behind the first loading screen and kept.
/// </summary>
internal static class EffectShaders
{
    private static readonly List<Shader> Kept = new();

    /// <summary>One for each frame, so that the loading screen goes on.</summary>
    internal static async Task PrepareAsync(Node host)
    {
        if (Kept.Count > 0 || DisplayServer.GetName() == "headless") return;
        foreach (string file in ResourceLoader.ListDirectory("res://Shaders"))
        {
            if (!file.EndsWith(".gdshader")) continue;
            Pace.Step(file, () => Kept.Add(GD.Load<Shader>("res://Shaders/" + file)));
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        foreach (Action noise in new Action[] { WaterSurface.PrepareNoise, LavaSurface.PrepareNoise, () => _ = Sea.SheetShader, () => FireVolumes.Material("fire").Dispose() })
        {
            noise();
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }
}
