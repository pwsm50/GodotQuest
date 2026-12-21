using Godot;

namespace CampCheck.World;

/// <summary>Simple EverQuest-like daylight: procedural sky, one shadowed sun with 2 cascades, light depth fog.</summary>
public static class EnvironmentBuilder
{
    public static (WorldEnvironment EnvironmentNode, DirectionalLight3D Sun) Build(Node parent, bool shadows)
    {
        var skyMaterial = new ProceduralSkyMaterial
        {
            SkyTopColor = new Color(0.24f, 0.43f, 0.70f),
            SkyHorizonColor = new Color(0.74f, 0.80f, 0.84f),
            SkyCurve = 0.12f,
            SkyEnergyMultiplier = 1.05f,
            GroundBottomColor = new Color(0.18f, 0.20f, 0.19f),
            GroundHorizonColor = new Color(0.56f, 0.58f, 0.55f),
            GroundCurve = 0.08f,
            SunAngleMax = 28f,
            SunCurve = 0.12f,
        };
        var sky = new Sky { SkyMaterial = skyMaterial };

        var env = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky,
            Sky = sky,
            AmbientLightSource = Godot.Environment.AmbientSource.Sky,
            AmbientLightEnergy = 0.95f,
            AmbientLightSkyContribution = 0.85f,
            ReflectedLightSource = Godot.Environment.ReflectionSource.Sky,
            TonemapMode = Godot.Environment.ToneMapper.Filmic,
            TonemapExposure = 1.02f,
            FogEnabled = true,
            FogMode = Godot.Environment.FogModeEnum.Exponential,
            FogLightColor = new Color(0.64f, 0.72f, 0.80f),
            FogLightEnergy = 0.9f,
            FogDensity = 0.0009f,
            FogSkyAffect = 0.15f,
        };

        var worldEnv = new WorldEnvironment { Name = "WorldEnvironment", Environment = env };
        parent.AddChild(worldEnv);

        var sun = new DirectionalLight3D
        {
            Name = "Sun",
            LightColor = new Color(1.0f, 0.95f, 0.84f),
            LightEnergy = 1.35f,
            ShadowEnabled = shadows,
            DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel2Splits,
            DirectionalShadowMaxDistance = 110f,
            DirectionalShadowSplit1 = 0.32f,
            DirectionalShadowSplit2 = 0.68f,
            DirectionalShadowBlendSplits = true,
            ShadowBias = 0.04f,
            ShadowNormalBias = 1.2f,
            SkyMode = DirectionalLight3D.SkyModeEnum.LightAndSky,
        };
        sun.RotationDegrees = new Vector3(-46f, -34f, 0f);
        parent.AddChild(sun);
        return (worldEnv, sun);
    }
}
