using System.Text.Json;

namespace CampCheck.Shared;

/// <summary>
/// Shared EQ asset path lookup rules (extractor output). Used by the runtime glTF loader and the asset
/// audit so both agree on where a texture or buffer lives:
/// glTF path first, then &lt;model folder&gt;/Textures/&lt;file&gt;, &lt;model folder&gt;/&lt;file&gt;,
/// &lt;model folder&gt;/../Textures/&lt;file&gt;, then the manifest race "textures" list.
/// </summary>
public static class EqAssetPaths
{
    public static string? FindCaseInsensitive(string dir, string fileName)
    {
        if (string.IsNullOrWhiteSpace(dir) || string.IsNullOrWhiteSpace(fileName) || !Directory.Exists(dir)) return null;
        string direct = Path.Combine(dir, fileName);
        if (File.Exists(direct)) return Path.GetFullPath(direct);
        try
        {
            foreach (string file in Directory.EnumerateFiles(dir))
                if (string.Equals(Path.GetFileName(file), fileName, StringComparison.OrdinalIgnoreCase)) return Path.GetFullPath(file);
        }
        catch
        {
            // Unreadable folder: treat as missing.
        }
        return null;
    }

    public static List<string> TextureCandidates(string modelDir, string uri)
    {
        var list = new List<string>();
        string rel = Uri.UnescapeDataString(uri ?? "").Replace('\\', '/').Trim();
        if (rel.Length == 0) return list;
        string baseName = Path.GetFileName(rel);
        if (baseName.Length == 0) return list;
        if (Path.IsPathRooted(rel)) list.Add(Path.GetFullPath(rel));
        try { list.Add(Path.GetFullPath(Path.Combine(modelDir, rel.Replace('/', Path.DirectorySeparatorChar)))); } catch { }
        try { list.Add(Path.GetFullPath(Path.Combine(modelDir, "Textures", baseName))); } catch { }
        try { list.Add(Path.GetFullPath(Path.Combine(modelDir, baseName))); } catch { }
        DirectoryInfo? parent = Directory.Exists(modelDir) ? Directory.GetParent(Path.GetFullPath(modelDir)) : null;
        if (parent != null)
        {
            try { list.Add(Path.GetFullPath(Path.Combine(parent.FullName, "Textures", baseName))); } catch { }
            try { list.Add(Path.GetFullPath(Path.Combine(parent.FullName, baseName))); } catch { }
        }
        return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static string? ResolveTexture(string modelDir, string uri, IReadOnlyDictionary<string, string>? nameIndex = null)
    {
        string rel = Uri.UnescapeDataString(uri ?? "").Replace('\\', '/').Trim();
        if (rel.Length == 0) return null;
        string baseName = Path.GetFileName(rel);
        if (baseName.Length == 0) return null;
        foreach (string candidate in TextureCandidates(modelDir, rel))
            if (File.Exists(candidate)) return candidate;

        // Case-insensitive checks in the standard folders.
        string[] dirs =
        {
            modelDir,
            Path.Combine(modelDir, "Textures"),
        };
        DirectoryInfo? parent = Directory.Exists(modelDir) ? Directory.GetParent(Path.GetFullPath(modelDir)) : null;
        foreach (string dir in dirs)
        {
            string? found = FindCaseInsensitive(dir, baseName);
            if (found != null) return found;
        }
        if (parent != null)
        {
            string? found = FindCaseInsensitive(Path.Combine(parent.FullName, "Textures"), baseName);
            if (found != null) return found;
            found = FindCaseInsensitive(parent.FullName, baseName);
            if (found != null) return found;
        }
        if (nameIndex != null && nameIndex.TryGetValue(baseName, out string? indexed) && File.Exists(indexed)) return indexed;
        return null;
    }

    public static string? ResolveBuffer(string modelDir, string uri)
    {
        string rel = Uri.UnescapeDataString(uri ?? "").Replace('\\', '/').Trim();
        if (rel.Length == 0) return null;
        if (Path.IsPathRooted(rel) && File.Exists(rel)) return Path.GetFullPath(rel);
        string baseName = Path.GetFileName(rel);
        string[] candidates =
        {
            Path.Combine(modelDir, rel.Replace('/', Path.DirectorySeparatorChar)),
            Path.Combine(modelDir, baseName),
        };
        foreach (string c in candidates)
            if (File.Exists(c)) return Path.GetFullPath(c);
        return FindCaseInsensitive(modelDir, baseName);
    }

    public static string? ResolveManifestTexture(string assetsRoot, string? modelDir, string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        string rel = value.Replace('\\', '/').Trim();
        string baseName = Path.GetFileName(rel);
        if (baseName.Length == 0) return null;
        var candidates = new List<string>();
        if (Path.IsPathRooted(rel)) candidates.Add(rel);
        candidates.Add(Path.Combine(assetsRoot, rel.Replace('/', Path.DirectorySeparatorChar)));
        candidates.Add(Path.Combine(assetsRoot, "lantern", rel.Replace('/', Path.DirectorySeparatorChar)));
        candidates.Add(Path.Combine(assetsRoot, "world", rel.Replace('/', Path.DirectorySeparatorChar)));
        if (!string.IsNullOrWhiteSpace(modelDir))
        {
            candidates.Add(Path.Combine(modelDir, rel.Replace('/', Path.DirectorySeparatorChar)));
            candidates.Add(Path.Combine(modelDir, baseName));
            candidates.Add(Path.Combine(modelDir, "Textures", baseName));
            DirectoryInfo? parent = Directory.Exists(modelDir) ? Directory.GetParent(Path.GetFullPath(modelDir)) : null;
            if (parent != null) candidates.Add(Path.Combine(parent.FullName, "Textures", baseName));
        }
        foreach (string c in candidates)
            if (File.Exists(c)) return Path.GetFullPath(c);
        if (!string.IsNullOrWhiteSpace(modelDir))
        {
            string? found = FindCaseInsensitive(Path.Combine(modelDir, "Textures"), baseName);
            if (found != null) return found;
            found = FindCaseInsensitive(modelDir, baseName);
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>Returns the archive-level armor texture folders (lantern/global*_amr).</summary>
    public static List<string> GlobalArmorTextureDirs(string assetsRoot)
    {
        var dirs = new List<string>();
        string lantern = Path.Combine(assetsRoot, "lantern");
        if (!Directory.Exists(lantern)) return dirs;
        try
        {
            foreach (string dir in Directory.EnumerateDirectories(lantern))
            {
                string name = Path.GetFileName(dir);
                if (name.StartsWith("global", StringComparison.OrdinalIgnoreCase) && name.EndsWith("_amr", StringComparison.OrdinalIgnoreCase))
                    dirs.Add(dir);
            }
        }
        catch
        {
            // ignore unreadable assets folder
        }
        return dirs;
    }

    public static Dictionary<string, string> BuildTextureIndex(string assetsRoot, string? modelDir, IEnumerable<string>? manifestTextures)
    {
        var index = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        void AddDir(string dir)
        {
            if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir)) return;
            try
            {
                foreach (string file in Directory.EnumerateFiles(dir))
                {
                    string ext = Path.GetExtension(file);
                    if (!ext.Equals(".png", StringComparison.OrdinalIgnoreCase) && !ext.Equals(".tga", StringComparison.OrdinalIgnoreCase) &&
                        !ext.Equals(".bmp", StringComparison.OrdinalIgnoreCase) && !ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase)) continue;
                    string name = Path.GetFileName(file);
                    if (!index.ContainsKey(name)) index[name] = Path.GetFullPath(file);
                }
            }
            catch
            {
                // ignore unreadable folder
            }
        }

        if (!string.IsNullOrWhiteSpace(modelDir))
        {
            AddDir(Path.Combine(modelDir, "Textures"));
            DirectoryInfo? parent = Directory.Exists(modelDir) ? Directory.GetParent(Path.GetFullPath(modelDir)) : null;
            if (parent != null) AddDir(Path.Combine(parent.FullName, "Textures"));
            AddDir(modelDir);
        }
        foreach (string dir in GlobalArmorTextureDirs(assetsRoot)) AddDir(dir);
        if (manifestTextures != null)
        {
            foreach (string name in manifestTextures)
            {
                string baseName = Path.GetFileName(name.Replace('\\', '/'));
                if (baseName.Length == 0 || index.ContainsKey(baseName)) continue;
                string? resolved = ResolveManifestTexture(assetsRoot, modelDir, name);
                if (resolved != null) index[baseName] = resolved;
            }
        }
        return index;
    }

    public static List<string> ParseTextureList(JsonElement parent, string property = "textures")
    {
        var list = new List<string>();
        if (parent.ValueKind != JsonValueKind.Object || !parent.TryGetProperty(property, out JsonElement arr)) return list;
        if (arr.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in arr.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String)
                {
                    string? s = item.GetString();
                    if (!string.IsNullOrWhiteSpace(s)) list.Add(s);
                }
                else if (item.ValueKind == JsonValueKind.Object)
                {
                    string? s = GetString(item, "file") ?? GetString(item, "name") ?? GetString(item, "path");
                    if (!string.IsNullOrWhiteSpace(s)) list.Add(s);
                }
            }
        }
        else if (arr.ValueKind == JsonValueKind.String)
        {
            string? s = arr.GetString();
            if (!string.IsNullOrWhiteSpace(s)) list.Add(s);
        }
        return list;
    }

    private static string? GetString(JsonElement obj, string name)
        => obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
