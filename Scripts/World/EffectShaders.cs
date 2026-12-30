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
        foreach (Action noise in Noises)
        {
            noise();
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        await DrawSmallAsync(host);
    }

    /// <summary>
    /// Draws a tiny empty 3D picture, as a zone that loads ahead does first. After an update the graphics card takes up to three
    /// seconds for the very first one, which is then kept on disk. That would otherwise happen while somebody runs to a zone line.
    /// </summary>
    internal static async Task DrawSmallAsync(Node host)
    {
        if (DisplayServer.GetName() == "headless") return;
        var screen = host.GetViewport();
        var small = new SubViewport
        {
            Size = Vector2I.One * 64, OwnWorld3D = true, Msaa3D = screen.Msaa3D, ScreenSpaceAA = screen.ScreenSpaceAA,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };
        small.AddChild(new WorldEnvironment { Environment = new Godot.Environment() });
        small.AddChild(new Camera3D { Current = true });
        host.AddChild(small);
        for (int i = 0; i < 3; i++) await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        if (GodotObject.IsInstanceValid(small)) small.QueueFree();
    }

    /// <summary>The engine calculates the first version of each on the main thread, which takes up to a tenth of a second.</summary>
    internal static readonly Action[] Noises = [ WaterSurface.PrepareNoise, LavaSurface.PrepareNoise, GlassPanes.PrepareNoise, () => _ = Sea.SheetShader, () => FireVolumes.Material("fire").Dispose()];
}
