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
    // Pools whose beds, banks or undersides have the texture of their surface. Only the see-through one is water.
    [GeneratedRegex(@"^t\d+_(vewater1|redagua1|charpoop1|wguk1|grnwtr1|fakewtr|greengoop1|slime1)$")]
    private static partial Regex OverItsOwnBed();
    [GeneratedRegex(@"^(guk|eru|crush|char|dro|p)?falls?[01]$|^(blufall01|vkfall01|sgfall1|slimefall1|waterfall1)$")]
    private static partial Regex Fall();
    // Slime: water that one hardly sees into, with algae on it.
    [GeneratedRegex(@"^t\d+_slime1$")]
    private static partial Regex Slime();
    internal static bool IsSlime(string material) => Slime().IsMatch(material.Trim().ToLowerInvariant());
    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_")]
    private static partial Regex Prefix();

    private const string PoolMark = "pool", FallMark = "fall", StreamMark = "stream";
    /// <summary>Water that runs downhill, see <see cref="Streams"/>.</summary>
    internal static bool IsStream(Material? material) => material is ShaderMaterial && material.HasMeta(StreamMark);
    /// <summary>The running look of still water, in the same color.</summary>
    internal static ShaderMaterial Running(ShaderMaterial pool)
    {
        var material = new ShaderMaterial { ResourceName = pool.ResourceName, Shader = GD.Load<Shader>("res://Shaders/stream.gdshader") };
        foreach (string name in new[] { "ripple_a", "ripple_b", "foam_tex", "deep_color", "absorption" }) material.SetShaderParameter(name, pool.GetShaderParameter(name));
        material.SetMeta(StreamMark, true);
        return material;
    }
    /// <summary>A waterfall that <see cref="Waterfalls"/> prepares. Those with a painting of their own run along that.</summary>
    internal static bool IsFall(Material? material) => material is ShaderMaterial && material.HasMeta(FallMark);
    /// <summary>Still water, which can have waves.</summary>
    internal static bool IsPool(Material? material) => material is ShaderMaterial && material.HasMeta(PoolMark);

    // Where the main water of a zone is the open sea, and where it is a lake big enough for small waves. All other water lies
    // still, and still water has no foam: swamps, ponds, rivers, canals and fountains.
    private static readonly HashSet<string> Seas = new(StringComparer.OrdinalIgnoreCase)
    {
        "oot", "erudsxing", "erudnext", "qeynos", "freporte", "butcher", "nro", "oasis", "kerraridge", "tox",
        "timorous", "firiona", "overthere", "fieldofbone", "iceclad", "cobaltscar", "stonebrunt", "powater",
    };
    private static readonly HashSet<string> Lakes = new(StringComparer.OrdinalIgnoreCase) { "lakerathe", "lakeofillomen", "cauldron", "twilight" };
    private const float LakeSwell = .35f;

    internal static float Swell(string zone) => JoinedZones.Find(zone) is { } joined ? joined.Parts.Max(p => Swell(p.Code)) : Seas.Contains(zone) ? 1f : Lakes.Contains(zone) ? LakeSwell : 0f;

    /// <summary>The part of a joined zone whose wind moves the sea. Any other zone is that itself.</summary>
    internal static string SeaArea(string zone) => JoinedZones.Find(zone) is { } joined ? JoinedZones.AreaOf(zone, joined.Parts.MaxBy(p => Swell(p.Code))!.Code) : zone;

    /// <summary>
    /// Lets the sea or the lake of a zone foam at its beaches. It is the level at which most of the zone's water lies, so that ponds
    /// and fountains elsewhere in the zone stay still.
    /// </summary>
    internal static void Stir(IEnumerable<Material> materials, ZoneRegions? water, BoundsDto bounds, string zone)
    {
        float swell = Swell(zone);
        if (swell <= 0f || water == null || MainLevel(water, bounds, OnSea(zone, swell)) is not { } level) return;
        foreach (var material in materials.OfType<ShaderMaterial>().Where(m => m.Shader?.ResourcePath == ShaderPath))
        {
            material.SetShaderParameter("swell", swell);
            material.SetShaderParameter("sea_level", level);
        }
    }

    /// <summary>In a joined zone only the part with the sea says how high it is, not the swamp beside it.</summary>
    private static Func<Vector3, bool>? OnSea(string zone, float swell) => JoinedZones.Find(zone) is not { } joined ? null
        : at => Swell(joined.At(at.Z / .3048f, -at.X / .3048f).Code) == swell;

    internal static float? MainLevel(ZoneRegions water, BoundsDto bounds, Func<Vector3, bool>? counts = null)
    {
        const int Across = 24;
        const float Step = 2f, Most = 150f;
        float top = MathF.Min(bounds.MaxY, Most), bottom = MathF.Max(bounds.MinY, -Most);
        var levels = new List<float>();
        for (int i = 0; i < Across * Across; i++)
        {
            var at = new Vector3(Mathf.Lerp(bounds.MinX, bounds.MaxX, (i % Across + .5f) / Across), top, Mathf.Lerp(bounds.MinZ, bounds.MaxZ, (i / Across + .5f) / Across));
            if (counts?.Invoke(at) == false) continue;
            while (at.Y > bottom && !water.Contains(at)) at.Y -= Step;
            if (at.Y <= bottom || water.IsLava(at) || water.IsSlime(at)) continue;
            float wet = at.Y, dry = at.Y + Step;
            for (int k = 0; k < 8; k++)
            {
                float middle = (wet + dry) / 2f;
                if (water.Contains(at with { Y = middle })) wet = middle; else dry = middle;
            }
            levels.Add(wet);
        }
        return levels.Count == 0 ? null : levels.GroupBy(l => MathF.Round(l * 4f)).MaxBy(g => g.Count())!.Average();
    }

    private const string ShaderPath = "res://Shaders/water.gdshader", FallPath = "res://Shaders/waterfall.gdshader";
    private static ShaderMaterial? _spray;
    /// <summary>Foam and spray where waterfalls land, one for all zones.</summary>
    internal static ShaderMaterial Spray
    {
        get
        {
            if (_spray != null) return _spray;
            var made = new ShaderMaterial { ResourceName = "spray", Shader = GD.Load<Shader>("res://Shaders/spray.gdshader"), RenderPriority = 2 };
            made.SetShaderParameter("foam_tex", Foam);
            return _spray = made;
        }
    }
    private static Texture2D? _rippleA, _rippleB, _foam;

    /// <summary>The engine paints the first version of a noise texture on the main thread, which takes a while.</summary>
    internal static void PrepareNoise()
    {
        _rippleA ??= Noise(11, .012f, true);
        _rippleB ??= Noise(23, .02f, true);
        _ = Foam;
        _ = Spray;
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
        // The painting of the Planes also covers streams, which bend and hardly slope. The solid one is a stream on nearly level ground.
        var frames = meta.Name.Contains("blufall01", StringComparison.OrdinalIgnoreCase) ? MovingFrames.Frames(meta.OriginalTexturePath, "01", 16) : null;
        bool plain = kind == Kind.Fall && frames == null;
        var material = new ShaderMaterial { ResourceName = meta.Name, Shader = GD.Load<Shader>(plain ? FallPath : ShaderPath) };
        material.SetShaderParameter("ripple_a", _rippleA);
        material.SetShaderParameter("ripple_b", _rippleB);
        material.SetShaderParameter("foam_tex", Foam);
        // Keep each zone's character: swamps stay green, the blood-red pools stay red.
        Color deep = Average(painted);
        material.SetShaderParameter("deep_color", deep);
        float most = MathF.Max(.001f, MathF.Max(deep.R, MathF.Max(deep.G, deep.B)));
        if (!plain) material.SetShaderParameter("absorption", new Vector3(Soak(deep.R), Soak(deep.G), Soak(deep.B)));
        if (IsSlime(meta.Name))
        {
            material.SetShaderParameter("scum", 1f);
            material.SetShaderParameter("scum_color", deep);
            material.SetShaderParameter("deep_color", new Color(deep.R * .55f, deep.G * .66f, deep.B * .6f));
            material.SetShaderParameter("absorption", new Vector3(1.5f, 1.05f, 2.4f));
            material.SetShaderParameter("ripple_strength", .07f);
        }
        if (kind == Kind.Pool) material.SetMeta(PoolMark, true);
        if (plain)
        {
            material.SetMeta(FallMark, true);
            // Over the pools, which would hide a fall behind them or be hidden by it, whichever came last.
            material.RenderPriority = 1;
        }
        if (frames != null)
        {
            material.SetShaderParameter("fall_speed", 5f);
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
