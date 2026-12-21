using System;
using System.Security.Cryptography;
using System.Text;
using CampCheck.Shared;

namespace CampCheck.Converter;

/// <summary>Decodes PNG textures once, writes raw RGBA files to the local cache and tracks fallbacks.</summary>
internal sealed class TextureBaker
{
    private readonly string _zoneDir;
    private readonly int _maxDimension;
    private readonly Dictionary<string, BakedTexture> _bySource = new(StringComparer.OrdinalIgnoreCase);

    public int DecodedCount { get; private set; }
    public int ReusedCount { get; private set; }
    public int FallbackCount { get; private set; }
    public List<string> Warnings { get; } = new();

    internal sealed class BakedTexture
    {
        public string? TextureFile;
        public string? OriginalPath;
        public int Width;
        public int Height;
        public int PngAlphaMode;
        public string SourceKey = "";
    }

    public TextureBaker(string zoneDir, int maxDimension)
    {
        _zoneDir = zoneDir;
        _maxDimension = maxDimension;
    }

    public BakedTexture Bake(SourceMaterial material)
    {
        string sourceKey = ComputeSourceKey(material);
        if (_bySource.TryGetValue(sourceKey, out var cached))
        {
            ReusedCount++;
            return cached;
        }

        BakedTexture result;
        byte[]? png = null;
        string? loadError = null;
        if (material.EmbeddedImageBytes != null)
        {
            png = material.EmbeddedImageBytes;
        }
        else if (!string.IsNullOrWhiteSpace(material.TextureFullPath))
        {
            if (File.Exists(material.TextureFullPath))
            {
                try { png = File.ReadAllBytes(material.TextureFullPath); }
                catch (Exception ex) { loadError = ex.Message; }
            }
            else loadError = "file not found";
        }
        else loadError = "material has no texture";

        string decodeError = "";
        if (png != null && PngDecoder.TryDecode(png, _maxDimension, out var decoded, out decodeError) && decoded != null)
        {
            int alphaMode = DetectAlphaMode(material, decoded.Rgba, material.AlphaMode);
            string fileName = $"textures/{sourceKey}.rgba";
            string fullPath = Path.Combine(_zoneDir, fileName.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            if (!File.Exists(fullPath) || new FileInfo(fullPath).Length != decoded.Rgba.Length)
                File.WriteAllBytes(fullPath, decoded.Rgba);

            result = new BakedTexture
            {
                TextureFile = fileName,
                OriginalPath = material.TextureFullPath,
                Width = decoded.Width,
                Height = decoded.Height,
                PngAlphaMode = alphaMode,
                SourceKey = sourceKey,
            };
            DecodedCount++;
        }
        else
        {
            FallbackCount++;
            string reason = png == null ? loadError ?? "no texture data" : decodeError;
            string label = material.TextureFullPath ?? (material.EmbeddedImageBytes != null ? "embedded image" : material.Name);
            Warnings.Add($"texture fallback for '{label}': {reason}");
            int alphaMode = material.AlphaMode switch
            {
                "MASK" => MaterialAlphaModes.Cutout,
                "BLEND" when !IsFoliageMaterial(material) => MaterialAlphaModes.Blend,
                "BLEND" => MaterialAlphaModes.Cutout,
                _ => MaterialAlphaModes.Opaque,
            };
            result = new BakedTexture
            {
                TextureFile = null,
                OriginalPath = material.TextureFullPath,
                Width = 0,
                Height = 0,
                PngAlphaMode = alphaMode,
                SourceKey = sourceKey,
            };
        }

        _bySource[sourceKey] = result;
        return result;
    }

    private string ComputeSourceKey(SourceMaterial material)
    {
        string identity;
        if (material.EmbeddedImageBytes != null)
        {
            identity = "embedded:" + Convert.ToHexString(SHA256.HashData(material.EmbeddedImageBytes));
        }
        else if (!string.IsNullOrWhiteSpace(material.TextureFullPath) && File.Exists(material.TextureFullPath))
        {
            var fi = new FileInfo(material.TextureFullPath);
            identity = "file:" + fi.FullName.Replace('\\', '/').ToLowerInvariant() + ":" + fi.Length + ":" + fi.LastWriteTimeUtc.Ticks + ":max" + _maxDimension;
        }
        else
        {
            identity = "missing:" + (material.TextureFullPath ?? material.Name);
        }
        return HashShort(identity);
    }

    private static readonly string[] FoliageKeywords =
    {
        "leaf", "leaves", "foliage", "branch", "twig", "tree", "canopy", "fern", "bush", "grass",
        "palm", "frond", "vine", "ivy", "plant", "shrub", "needle", "moss", "flower", "blossom",
    };

    /// <summary>
    /// Leaves and other foliage use alpha-tested cards. If the converter tagged them as blended, the
    /// transparent cards sort against each other every frame at a distance and flicker non-stop.
    /// Foliage materials are always Cutout (alpha scissor) and never Blend.
    /// </summary>
    private static bool IsFoliageMaterial(SourceMaterial material)
    {
        string haystack = (material.Name + " " + (material.TextureFullPath ?? "")).ToLowerInvariant();
        foreach (string keyword in FoliageKeywords)
            if (haystack.Contains(keyword, StringComparison.Ordinal)) return true;
        return false;
    }

    private static int DetectAlphaMode(SourceMaterial material, byte[] rgba, string gltfAlphaMode)
    {
        bool foliage = IsFoliageMaterial(material);
        if (gltfAlphaMode == "MASK") return MaterialAlphaModes.Cutout;
        if (gltfAlphaMode == "BLEND" && !foliage) return MaterialAlphaModes.Blend;
        bool anyTransparent = false, anyPartial = false;
        for (int i = 3; i < rgba.Length; i += 4)
        {
            byte a = rgba[i];
            if (a < 16) anyTransparent = true;
            else if (a < 245) anyPartial = true;
        }
        // Foliage cutouts: any non-opaque pixel (even soft edges) becomes a hard alpha-scissor cutout.
        if (foliage) return anyPartial || anyTransparent ? MaterialAlphaModes.Cutout : MaterialAlphaModes.Opaque;
        if (anyPartial) return MaterialAlphaModes.Blend;
        if (anyTransparent) return MaterialAlphaModes.Cutout;
        return MaterialAlphaModes.Opaque;
    }

    public static string HashShort(string value, int hexChars = 16)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(hash).ToLowerInvariant()[..hexChars];
    }
}

/// <summary>Assigns compact material IDs for one model set (zone or mob) and shares baked textures.</summary>
internal sealed class MaterialRegistry
{
    private readonly TextureBaker _textures;
    private readonly Dictionary<string, int> _byKey = new();
    public List<MaterialMeta> Materials { get; } = new();

    public MaterialRegistry(TextureBaker textures) { _textures = textures; }

    public int Register(SourceMaterial src)
    {
        TextureBaker.BakedTexture texture = _textures.Bake(src);
        float[] c = src.BaseColorFactor.Length >= 4 ? src.BaseColorFactor : new[] { 1f, 1f, 1f, 1f };
        // The final alpha mode depends on the PNG when glTF says OPAQUE, so include the baked mode in the key.
        string key = texture.SourceKey + "|" + texture.PngAlphaMode + "|" + (src.DoubleSided ? "ds" : "ss") + "|" +
                     $"{c[0]:0.###},{c[1]:0.###},{c[2]:0.###},{c[3]:0.###}";
        if (_byKey.TryGetValue(key, out int existing)) return existing;

        int id = Materials.Count;
        var meta = new MaterialMeta
        {
            Id = id,
            Key = key,
            Name = string.IsNullOrWhiteSpace(src.Name) ? $"material_{id}" : src.Name,
            TextureFile = texture.TextureFile,
            OriginalTexturePath = texture.OriginalPath,
            TexWidth = texture.Width,
            TexHeight = texture.Height,
            AlphaMode = texture.PngAlphaMode,
            DoubleSided = src.DoubleSided,
            BaseColorFactor = new[] { c[0], c[1], c[2], c[3] },
        };
        Materials.Add(meta);
        _byKey[key] = id;
        return id;
    }
}
