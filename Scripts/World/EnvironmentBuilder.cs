using Godot;

namespace CampCheck.World;

/// <summary>What stays the same about air and light in every zone. <see cref="ZoneSky"/> sets the rest from the hour, the weather and the zone.</summary>
internal static class EnvironmentBuilder
{
    /// <summary>What <see cref="Exposure"/> gives for the brightness of the settings at 100.</summary>
    private const float UsualExposure = 1.02f;
    /// <summary>Light grows faster than what the eye makes of it, so the slider goes by the eye.</summary>
    internal static float Exposure(int brightnessPercent) => UsualExposure * MathF.Pow(brightnessPercent / 100f, 2.2f);

    internal static ZoneSky Build(Node parent, string zone, bool shadows, bool pinned = false)
    {
        var env = new Godot.Environment
        {
            AmbientLightEnergy = 0.95f,
            TonemapMode = Godot.Environment.ToneMapper.Filmic,
            TonemapExposure = UsualExposure,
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
            // These would be drawn beside the zone itself.
            ShadowCasterMask = uint.MaxValue & ~LightShadows.WallLayer,
            SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly,
        };
        parent.AddChild(sun);
        var sky = new ZoneSky(zone, env, sun, pinned);
        parent.AddChild(sky);
        return sky;
    }
}
