using Godot;

namespace CampCheck.World;

/// <summary>What stays the same about air and light in every zone. <see cref="ZoneSky"/> sets the rest from the hour, the weather and the zone.</summary>
internal static class EnvironmentBuilder
{
    internal static ZoneSky Build(Node parent, string zone, bool shadows, bool pinned = false)
    {
        var env = new Godot.Environment
        {
            AmbientLightEnergy = 0.95f,
            TonemapMode = Godot.Environment.ToneMapper.Filmic,
            TonemapExposure = 1.02f,
            FogEnabled = true,
            FogMode = Godot.Environment.FogModeEnum.Exponential,
            FogLightEnergy = 0.9f,
        };
        parent.AddChild(new WorldEnvironment { Name = "WorldEnvironment", Environment = env });

        // The sun by day and the moon by night. The clouds and the sky draw their own discs.
        var sun = new DirectionalLight3D
        {
            Name = "Sun",
            ShadowEnabled = shadows,
            DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel2Splits,
            DirectionalShadowMaxDistance = 110f,
            DirectionalShadowSplit1 = 0.32f,
            DirectionalShadowSplit2 = 0.68f,
            DirectionalShadowBlendSplits = true,
            // With less, open ground shades itself in stripes, most of all under a low sun or moon. With more, shadows come off the feet.
            ShadowBias = 0.1f,
            ShadowNormalBias = 4f,
            SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly,
        };
        parent.AddChild(sun);
        var sky = new ZoneSky(zone, env, sun, pinned);
        parent.AddChild(sky);
        return sky;
    }
}
