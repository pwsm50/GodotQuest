using Godot;

namespace CampCheck.World;

internal sealed partial class ZoneSky
{
    private int _effects = -1;
    private ShaderMaterial? _rays;
    private MeshInstance3D? _raySheet;
    internal bool RaysForTest => _raySheet is { Visible: true };
    internal Godot.Environment AirForTest => _env;

    /// <summary>Applies the player's choice of effects to this zone.</summary>
    private void Dress()
    {
        if (_effects == WorldEffects.Version) return;
        _effects = WorldEffects.Version;
        var chosen = WorldEffects.Now;

        _env.GlowEnabled = chosen.Bloom > 0;
        if (chosen.Bloom > 0)
        {
            _env.GlowNormalized = false;
            _env.GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Screen;
            _env.GlowIntensity = chosen.Bloom / 100f * 1.5f;
            _env.GlowStrength = 1f;
            _env.GlowBloom = 0f;
            _env.GlowHdrScale = 1.6f;
            _env.GlowHdrLuminanceCap = 6f;
            float[] levels = [0f, .5f, .8f, .8f, .5f, .3f, 0f];
            for (int i = 0; i < levels.Length; i++) _env.SetGlowLevel(i, levels[i]);
        }

        _env.SsaoEnabled = chosen.ContactShading;
        _env.SsaoRadius = 1.3f;
        _env.SsaoIntensity = 1.8f;
        _env.SsaoPower = 1.4f;
        _env.SsaoLightAffect = .1f;

        _env.SsilEnabled = chosen.BouncedLight;
        _env.SsilRadius = 5f;
        _env.SsilIntensity = .8f;

        _env.VolumetricFogEnabled = chosen.LitAir;
        // Thin enough that the air itself hides nothing. The fog of the zone does that.
        _env.VolumetricFogDensity = .004f;
        _env.VolumetricFogAlbedo = Colors.White;
        _env.VolumetricFogAnisotropy = .55f;
        _env.VolumetricFogLength = 90f;
        _env.VolumetricFogAmbientInject = 0f;
        // The sky too, or everything far away would stand out from it in the color of the air.
        _env.VolumetricFogSkyAffect = 1f;
        // The sun and the moon light all of the air at once, a fire only a little of it.
        _sun.LightVolumetricFogEnergy = .12f;

        _env.AdjustmentEnabled = chosen.RichColors;
        _env.AdjustmentContrast = 1.04f;
        _env.AdjustmentSaturation = 1.12f;

        if (chosen.SunRays > 0 && Mood.Sky != 0 && _raySheet == null)
        {
            _rays = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/sun_rays.gdshader"), RenderPriority = (int)Material.RenderPriorityMax };
            _rays.SetShaderParameter("noise_tex", Noise);
            if (Mood.Sky == 4) _rays.SetShaderParameter("stretch", new Vector2(.35f, 1.5f));
            AddChild(_raySheet = Everywhere(new MeshInstance3D { Name = "SunRays", Mesh = new QuadMesh { Size = Vector2.One, Material = _rays } }));
        }
        Shine();
    }

    /// <summary>
    /// What is bright enough to glow goes by the hour, as eyes do. By day sand and snow stay below it and only the sun and glints
    /// are above. At night and in dungeons a torch is.
    /// </summary>
    private static float Dazzling(SkyLook look) => Mathf.Lerp(.7f, 1.5f, Mathf.SmoothStep(.3f, .95f, look.Light.R * .3f + look.Light.G * .59f + look.Light.B * .11f));

    /// <summary>Rays come from the sun, and faintly from the moon. Under water there are none.</summary>
    private void Shine()
    {
        _env.GlowHdrThreshold = Dazzling(Look);
        if (_raySheet == null) return;
        bool sun = Look.SunDisc > 0f;
        float strength = WorldEffects.Now.SunRays / 100f * (sun ? Look.SunDisc : Look.MoonDisc * .12f);
        _raySheet.Visible = strength > .002f && _murk == null;
        if (!_raySheet.Visible) return;
        _rays!.SetShaderParameter("from_dir", sun ? Look.ToSun : Look.ToMoon);
        _rays.SetShaderParameter("tint", sun ? Look.SunColor : new Color(.62f, .72f, 1f));
        _rays.SetShaderParameter("strength", strength);
        _rays.SetShaderParameter("cover", Look.Cover);
    }
}
