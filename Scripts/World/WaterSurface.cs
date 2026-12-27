using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>Swaps the painted water textures of a zone for the water shader.</summary>
internal static partial class WaterSurface
{
    // Texture names of open water and of waterfalls across the classic zones, without their render prefix
    // (d_ for solid, t50_ for see-through) and zone prefix. Lava, slime, and stone seen under water stay as they are.
    [GeneratedRegex(@"^([oks]?w1b?|cbw1|eruw1|sbw1|(fel|green)?agua1|(halas|oggok|evil|g)?water1|river1|wat1|watersur1|drowatr1|dnwat01|redwat01)$")]
    private static partial Regex Pool();
    // The same for the zones from Velious to Planes of Power.
    [GeneratedRegex(@"^((new|gnew|icy|b)wat1|(grn|koi|tim)wat01|(blu|fnt)wat00|vkwater01|gdw1|stwt01|foam1)$")]
    private static partial Regex LaterPool();
    // Two pools whose beds have the texture of their surface. Only the see-through one is water.
    [GeneratedRegex(@"^t\d+_(vewater1|redagua1)$")]
    private static partial Regex OverItsOwnBed();
    [GeneratedRegex(@"^(guk|eru|crush|char|dro|p)?falls?[01]$|^(blufall01|vkfall01|sgfall1|waterfall1)$")]
    private static partial Regex Fall();
    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_")]
    private static partial Regex Prefix();

    private static Texture2D? _rippleA, _rippleB, _foam;

    /// <summary>The engine paints the first version of a noise texture on the main thread, which takes a while.</summary>
    internal static void PrepareNoise()
    {
        _rippleA ??= Noise(11, .012f, true);
        _rippleB ??= Noise(23, .02f, true);
        _ = Foam;
    }

    internal static Texture2D Foam => _foam ??= Noise(37, .03f, false);

    internal enum Kind { None, Pool, Fall }

    internal static Kind Classify(string material, string zone)
    {
        string name = Prefix().Replace(material.Trim().ToLowerInvariant(), "");
        if (name.StartsWith(zone + "_", StringComparison.Ordinal)) name = name[(zone.Length + 1)..];
        return Pool().IsMatch(name) || LaterPool().IsMatch(name) || OverItsOwnBed().IsMatch(material.Trim().ToLowerInvariant()) ? Kind.Pool : Fall().IsMatch(name) ? Kind.Fall : Kind.None;
    }

    internal static ShaderMaterial? TryCreate(MaterialMeta meta, Texture2D? painted, string zone)
    {
        Kind kind = Classify(meta.Name, zone);
        if (kind == Kind.None) return null;
        _rippleA ??= Noise(11, .012f, true);
        _rippleB ??= Noise(23, .02f, true);
        var material = new ShaderMaterial { ResourceName = meta.Name, Shader = GD.Load<Shader>("res://Shaders/water.gdshader") };
        material.SetShaderParameter("ripple_a", _rippleA);
        material.SetShaderParameter("ripple_b", _rippleB);
        material.SetShaderParameter("foam_tex", Foam);
        // Keep each zone's character: swamps stay green, the blood-red pools stay red.
        Color deep = Average(painted);
        material.SetShaderParameter("deep_color", deep);
        float most = MathF.Max(.001f, MathF.Max(deep.R, MathF.Max(deep.G, deep.B)));
        material.SetShaderParameter("absorption", new Vector3(Soak(deep.R), Soak(deep.G), Soak(deep.B)));
        if (kind == Kind.Fall) material.SetShaderParameter("fall_speed", 5f);
        // The painting of the Planes also covers streams, which bend and hardly slope. The solid one is a stream on nearly level ground.
        if (meta.Name.Contains("blufall01", StringComparison.OrdinalIgnoreCase) && MovingFrames.Frames(meta.OriginalTexturePath, "01", 16) is { } frames)
        {
            material.SetShaderParameter("painting", frames);
            material.SetShaderParameter("painted_flow", meta.Name.StartsWith("d_", StringComparison.OrdinalIgnoreCase) ? .05f : .35f);
        }
        return material;

        float Soak(float channel) => Mathf.Lerp(.32f, .07f, channel / most);
    }

    private static Color Average(Texture2D? texture)
    {
        using Image? image = texture?.GetImage();
        if (image == null || image.IsEmpty()) return new Color(.03f, .16f, .22f);
        if (image.IsCompressed()) image.Decompress();
        image.Resize(1, 1, Image.Interpolation.Trilinear);
        return image.GetPixel(0, 0);
    }

    private static NoiseTexture2D Noise(int seed, float frequency, bool normal) => new()
    {
        Width = 512, Height = 512, Seamless = true, SeamlessBlendSkirt = .3f, GenerateMipmaps = true, AsNormalMap = normal, BumpStrength = 6f,
        Noise = new FastNoiseLite { Seed = seed, Frequency = frequency, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 4 }
    };
}
