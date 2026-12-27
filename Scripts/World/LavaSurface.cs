using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>Swaps the painted lava of a zone for the molten shader.</summary>
internal static partial class LavaSurface
{
    internal enum Kind { None, Pool, Fall, Bed }

    // Lava across the zones, without render and zone prefix. Cooled lava such as slava, lavaflo01 and lavaceil01 is rock and stays painted.
    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_(lavastorm_)?(?:(?<pool>lava001|lavasl001|veelava1|newlav1|hotlava01|lava)|(?<fall>lavafall1|lavafallsl1|velavaf1|lfall01|hlfall01)|(?<bed>underlava1))$")]
    private static partial Regex Names();

    private static Texture2D? _plates, _clouds;
    private static Shader? _solid, _thin;

    /// <summary>Cells, dark along the seams between them.</summary>
    internal static Texture2D Plates => _plates ??= Noise(new FastNoiseLite
    {
        Seed = 5, Frequency = .014f, NoiseType = FastNoiseLite.NoiseTypeEnum.Cellular, FractalType = FastNoiseLite.FractalTypeEnum.None,
        CellularReturnType = FastNoiseLite.CellularReturnTypeEnum.Distance2Sub, CellularJitter = .9f,
    });
    internal static Texture2D Clouds => _clouds ??= Noise(new FastNoiseLite { Seed = 71, Frequency = .009f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 4 });

    internal static Kind Classify(string material)
    {
        var name = Names().Match(material.Trim().ToLowerInvariant());
        return name.Groups["pool"].Success ? Kind.Pool : name.Groups["fall"].Success ? Kind.Fall : name.Groups["bed"].Success ? Kind.Bed : Kind.None;
    }

    internal static void PrepareNoise()
    {
        _ = Plates;
        _ = Clouds;
    }

    internal static ShaderMaterial? TryCreate(MaterialMeta meta)
    {
        Kind kind = Classify(meta.Name);
        if (kind == Kind.None) return null;
        var material = new ShaderMaterial { ResourceName = meta.Name, Shader = _solid ??= GD.Load<Shader>("res://Shaders/molten.gdshader") };
        material.SetShaderParameter("plates", Plates);
        material.SetShaderParameter("clouds", Clouds);
        if (kind == Kind.Fall) material.SetShaderParameter("fall_speed", 1.1f);
        if (kind == Kind.Bed) material.SetShaderParameter("heat", .7f);
        return material;
    }

    /// <summary>The lava surfaces of a zone, to thin them with <see cref="Thin"/>.</summary>
    internal static List<ShaderMaterial> Of(Node zone) => NearMobTemplate.FindAll<MeshInstance3D>(zone)
        .Where(node => node.Mesh != null)
        .SelectMany(node => Enumerable.Range(0, node.Mesh.GetSurfaceCount()).Select(i => node.Mesh.SurfaceGetMaterial(i)))
        .OfType<ShaderMaterial>().Where(m => Classify(m.ResourceName) is Kind.Pool or Kind.Fall).Distinct().ToList();

    /// <param name="cover">1 hides everything below, as in play. Less lets a character show through.</param>
    internal static void Thin(IEnumerable<ShaderMaterial> lava, float cover)
    {
        foreach (var material in lava)
        {
            material.Shader = cover >= 1f ? _solid : _thin ??= GD.Load<Shader>("res://Shaders/molten_veil.gdshader");
            if (cover < 1f) material.SetShaderParameter("veil", cover);
        }
    }

    private static NoiseTexture2D Noise(FastNoiseLite noise) => new()
    {
        Width = 512, Height = 512, Seamless = true, SeamlessBlendSkirt = .2f, GenerateMipmaps = true, Noise = noise,
    };
}
