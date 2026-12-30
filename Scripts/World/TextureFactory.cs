using System.Collections.Concurrent;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

public sealed class TextureJob
{
    public string Key { get; init; } = "";
    public string? RawFileFull { get; init; }
    public int Width { get; init; }
    public int Height { get; init; }
    public string? OriginalPath { get; init; }
    /// <summary>The background to cut out of a picture that lost its transparency.</summary>
    internal LostMasks.Background[]? Background { get; init; }
}

public sealed class ImageLoadResult
{
    public Dictionary<string, Image> Images { get; } = new();
    internal Dictionary<string, TextureJob> Jobs { get; } = new();
    public int Failed;
    public List<string> Errors { get; } = new();
}

/// <summary>Loads cached raw textures (or Godot PNG fallbacks) on worker threads and creates materials on the main thread.</summary>
public static class TextureFactory
{
    private static readonly Color[] FallbackPalette =
    {
        new(0.47f, 0.56f, 0.35f), new(0.55f, 0.50f, 0.42f), new(0.40f, 0.48f, 0.56f),
        new(0.60f, 0.47f, 0.33f), new(0.45f, 0.42f, 0.52f), new(0.58f, 0.56f, 0.40f),
    };

    public static string KeyFor(MaterialMeta m)
    {
        if (!string.IsNullOrWhiteSpace(m.TextureFile)) return "raw:" + m.TextureFile;
        if (!string.IsNullOrWhiteSpace(m.OriginalTexturePath)) return "src:" + m.OriginalTexturePath;
        return "";
    }

    public static List<TextureJob> BuildJobs(ZoneCacheMeta meta, string zoneDir) => BuildJobs(meta.Materials.Concat(meta.Mob.Materials), zoneDir);

    internal static List<TextureJob> BuildJobs(IEnumerable<MaterialMeta> used, string zoneDir)
    {
        var jobs = new Dictionary<string, TextureJob>(StringComparer.Ordinal);
        void AddMaterials(IEnumerable<MaterialMeta> materials)
        {
            foreach (MaterialMeta m in materials)
            {
                string key = KeyFor(m);
                if (key.Length == 0 || jobs.ContainsKey(key)) continue;
                if (!string.IsNullOrWhiteSpace(m.TextureFile))
                {
                    jobs[key] = new TextureJob
                    {
                        Key = key,
                        RawFileFull = Path.Combine(zoneDir, m.TextureFile.Replace('/', Path.DirectorySeparatorChar)),
                        Width = m.TexWidth,
                        Height = m.TexHeight,
                        Background = m.AlphaMode == 1 ? LostMasks.Of(m.Name) : null,
                    };
                }
                else
                {
                    jobs[key] = new TextureJob { Key = key, OriginalPath = m.OriginalTexturePath };
                }
            }
        }
        AddMaterials(used);
        return jobs.Values.ToList();
    }

    public static ImageLoadResult LoadImages(List<TextureJob> jobs, int threads = -1)
    {
        var result = new ImageLoadResult();
        var images = new ConcurrentDictionary<string, Image>();
        var errors = new ConcurrentBag<string>();
        int failed = 0;

        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = threads }, job =>
        {
            try
            {
                var image = Read(job, out string problem);
                if (problem.Length > 0) errors.Add(problem);
                image?.GenerateMipmaps();
                if (image != null && !image.IsEmpty()) images[job.Key] = image;
                else Interlocked.Increment(ref failed);
            }
            catch (Exception ex)
            {
                errors.Add($"{job.Key}: {ex.Message}");
                Interlocked.Increment(ref failed);
            }
        });

        foreach (var kv in images) result.Images[kv.Key] = kv.Value;
        foreach (var job in jobs) result.Jobs[job.Key] = job;
        result.Failed = failed;
        result.Errors.AddRange(errors);
        return result;
    }

    /// <summary>The picture as it is in the player's files, without smaller copies of it.</summary>
    internal static Image? Read(TextureJob job, out string problem)
    {
        problem = "";
        if (job.RawFileFull != null && job.Width > 0 && job.Height > 0 && File.Exists(job.RawFileFull))
        {
            byte[] bytes = File.ReadAllBytes(job.RawFileFull);
            if (bytes.Length != job.Width * job.Height * 4)
            {
                problem = $"{Path.GetFileName(job.RawFileFull)}: raw size {bytes.Length}, expected {job.Width * job.Height * 4}";
                return null;
            }
            if (job.Background is { } background) LostMasks.Cut(bytes, job.Width, job.Height, background);
            return Image.CreateFromData(job.Width, job.Height, false, Image.Format.Rgba8, bytes);
        }
        if (string.IsNullOrWhiteSpace(job.OriginalPath) || !File.Exists(job.OriginalPath))
        {
            problem = $"{job.Key}: cache/source image missing";
            return null;
        }
        var image = Image.LoadFromFile(job.OriginalPath);
        if (image == null || image.IsEmpty())
        {
            problem = $"{Path.GetFileName(job.OriginalPath)}: Godot could not decode fallback image";
            return null;
        }
        if (image.GetFormat() != Image.Format.Rgba8) image.Convert(Image.Format.Rgba8);
        return image;
    }

    public static Dictionary<string, Texture2D> CreateTextures(ImageLoadResult loaded)
    {
        var textures = new Dictionary<string, Texture2D>(StringComparer.Ordinal);
        foreach (var kv in loaded.Images)
        {
            EngineWork.StopIfClosing();
            var tex = ImageTexture.CreateFromImage(kv.Value);
            textures[kv.Key] = tex;
            if (loaded.Jobs.TryGetValue(kv.Key, out var job)) WorldTextures.Note(tex, job);
            TileEdges.Note(tex, kv.Value);
            Pace.Texture(kv.Value);
        }
        return textures;
    }

    /// <summary>
    /// Surfaces that EverQuest's artists marked as see-through with a stand-in picture that was never meant to be seen: the solid
    /// magenta one under the bone fountain of Cazic-Thule, and "TRANSPARENT" written on blue along a floor in the Tower of Frozen
    /// Shadow. docs/reference/cutout-textures.md
    /// </summary>
    internal static bool IsStandIn(string material) => FireVolumes.Clean(material, "*").ToLowerInvariant() is "translayer" or "1transp";

    public static StandardMaterial3D CreateMaterial(MaterialMeta m, Texture2D? texture)
    {
        if (IsStandIn(m.Name))
            return new StandardMaterial3D { ResourceName = m.Name, AlbedoColor = Colors.Transparent, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded };

        float fr = m.BaseColorFactor.Length > 0 ? m.BaseColorFactor[0] : 1f;
        float fg = m.BaseColorFactor.Length > 1 ? m.BaseColorFactor[1] : 1f;
        float fb = m.BaseColorFactor.Length > 2 ? m.BaseColorFactor[2] : 1f;
        float fa = m.BaseColorFactor.Length > 3 ? m.BaseColorFactor[3] : 1f;

        var mat = new StandardMaterial3D
        {
            ResourceName = m.Name,
            Roughness = 0.94f,
            Metallic = 0f,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.PerPixel,
        };

        // Solid scenery and cutout foliage have color textures but no reflectance maps.
        // Suppress both sky reflections and direct highlights. Preserve translucent surfaces.
        if (m.AlphaMode != MaterialAlphaModes.Blend)
        {
            mat.Roughness = 1f;
            mat.MetallicSpecular = 0f;
            mat.SpecularMode = BaseMaterial3D.SpecularModeEnum.Disabled;
        }

        if (texture != null)
        {
            mat.AlbedoTexture = texture;
            mat.AlbedoColor = new Color(fr, fg, fb, fa);
            mat.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
            WorldTextures.FollowZone(texture);
        }
        else
        {
            Color c = FallbackColor(m.Name);
            // EverQuest's invisible surfaces have no texture and no opacity.
            mat.AlbedoColor = new Color(c.R * fr, c.G * fg, c.B * fb, fa);
        }

        switch (m.AlphaMode)
        {
            case MaterialAlphaModes.Cutout:
                mat.Transparency = BaseMaterial3D.TransparencyEnum.AlphaScissor;
                mat.AlphaScissorThreshold = 0.5f;
                break;
            case MaterialAlphaModes.Blend:
                mat.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
                break;
            default:
                mat.Transparency = BaseMaterial3D.TransparencyEnum.Disabled;
                break;
        }
        mat.CullMode = (m.DoubleSided || m.AlphaMode != MaterialAlphaModes.Opaque)
            ? BaseMaterial3D.CullModeEnum.Disabled
            : BaseMaterial3D.CullModeEnum.Back;
        return mat;
    }

    public static ShaderMaterial CreateFarMobMaterial(MaterialMeta m, Texture2D? texture, ImageTexture whiteTexture)
    {
        Shader shader = GD.Load<Shader>("res://Shaders/mob_far.gdshader");
        var mat = new ShaderMaterial { ResourceName = m.Name + " (far LOD)", Shader = shader };
        float fr = m.BaseColorFactor.Length > 0 ? m.BaseColorFactor[0] : 1f;
        float fg = m.BaseColorFactor.Length > 1 ? m.BaseColorFactor[1] : 1f;
        float fb = m.BaseColorFactor.Length > 2 ? m.BaseColorFactor[2] : 1f;
        Color tint;
        if (texture != null)
        {
            mat.SetShaderParameter("albedo_tex", texture);
            mat.SetShaderParameter("use_texture", 1.0f);
            tint = new Color(fr, fg, fb);
        }
        else
        {
            mat.SetShaderParameter("albedo_tex", whiteTexture);
            mat.SetShaderParameter("use_texture", 0.0f);
            Color c = FallbackColor(m.Name);
            tint = new Color(c.R * fr, c.G * fg, c.B * fb);
        }
        mat.SetShaderParameter("tint_color", new Vector3(tint.R, tint.G, tint.B));
        return mat;
    }

    public static ImageTexture CreateWhiteTexture()
    {
        var image = Image.CreateFromData(2, 2, false, Image.Format.Rgba8, new byte[] { 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255 });
        return ImageTexture.CreateFromImage(image);
    }

    public static Color FallbackColor(string name)
    {
        uint hash = 2166136261;
        foreach (char c in name)
        {
            hash ^= c;
            hash *= 16777619;
        }
        return FallbackPalette[hash % FallbackPalette.Length];
    }
}
