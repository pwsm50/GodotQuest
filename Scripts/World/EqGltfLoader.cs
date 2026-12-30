using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Loads a local EQ glTF (race, mob, equipment, zone prop) with Godot's GltfDocument after repairing its
/// image/buffer URIs with the extractor lookup rule and the manifest race texture list. Optionally swaps
/// the head texture for the selected face (&lt;code&gt;he00FS.png first digit = face 0..9). Logs every
/// texture URI that cannot be resolved; no EQ assets are stored in this project.
/// </summary>
public static class EqGltfLoader
{
    private static readonly Regex FacePattern = new(@"^([a-z]{3})he00(\d)(\d)(.*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    // A Vah Shir's face comes with fur of its own on the whole body: kem<part>sk<face><piece>.
    private static readonly Regex FurPattern = new(@"^(ke[mf])(he|ch|ua|fa|hn|lg|ft|ta)sk(\d)(\d)(.*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Dictionary<string, string>> IndexCache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> LoggedMissing = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The armor that goes over a Vah Shir's fur, kem&lt;part&gt;sk&lt;fur&gt;&lt;piece&gt; to kem&lt;part&gt;&lt;material&gt;0&lt;piece&gt;, or null when there is none.</summary>
    internal static string? FurArmor(string path, int material)
        => FurPattern.Match(Path.GetFileName(path)) is { Success: true } fur
            && Path.Combine(Path.GetDirectoryName(path)!, $"{fur.Groups[1].Value}{fur.Groups[2].Value}{material:00}0{fur.Groups[4].Value}.png") is var file && File.Exists(file) ? file : null;

    /// <summary>Whether this is a Vah Shir whose armor was copied (run.ps1, --fur-armor).</summary>
    internal static bool HasFurArmor(string model)
        => Path.GetFileNameWithoutExtension(model).ToLowerInvariant() is var code && code.Length >= 3 && code[..3] is "kem" or "kef"
            && File.Exists(Path.Combine(Path.GetDirectoryName(model)!, "Textures", code[..3] + "ch0101.png"));

    /// <param name="follow">Whether the pictures follow the player's choice of <see cref="WorldTextures.Look"/>. Not for a model that is saved.</param>
    public static Node3D? LoadScene(string gltfPath, int faceIndex, string? faceCode, Action<string>? log, out string error, int bodySkin = 0, string[]? animations = null, bool follow = true)
    {
        error = "";
        Action<string> warn = log ?? (message => GD.PushWarning("EverQuest assets: " + message));
        if (string.IsNullOrWhiteSpace(gltfPath) || !File.Exists(gltfPath))
        {
            error = "glTF not found: " + gltfPath;
            return null;
        }

        string modelDir = Path.GetDirectoryName(Path.GetFullPath(gltfPath)) ?? "";
        string assetsRoot = FindAssetsRoot(modelDir);
        string fileName = Path.GetFileName(gltfPath);
        byte[] bytes;
        try
        {
            bytes = File.ReadAllBytes(gltfPath);
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return null;
        }

        // Work out the manifest race code (elm, elf, ...) and texture list for this model folder.
        string code = faceCode ?? "";
        List<string> manifestTextures = new();
        if (assetsRoot.Length > 0)
        {
            EqAssetsIndex? index = TryLoadIndex(assetsRoot);
            if (index != null)
            {
                foreach (KeyValuePair<string, EqMobRef> pair in index.Races)
                {
                    if (!string.Equals(Path.GetFullPath(pair.Value.FileFull), Path.GetFullPath(gltfPath), StringComparison.OrdinalIgnoreCase)) continue;
                    if (code.Length == 0) code = pair.Value.Code;
                    manifestTextures = pair.Value.Textures;
                    break;
                }
            }
        }
        if (code.Length == 0)
        {
            string baseName = Path.GetFileNameWithoutExtension(fileName).ToLowerInvariant();
            if (baseName.Length == 3 && baseName.All(char.IsLetter)) code = baseName;
        }

        byte[] loadBytes = bytes;
        JsonObject? modelJson = null;
        string? baseDir = modelDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        try
        {
            JsonNode? root = JsonNode.Parse(Encoding.UTF8.GetString(bytes));
            if (root is JsonObject obj)
            {
                modelJson = obj;
                Dictionary<string, string> textureIndex = assetsRoot.Length > 0
                    ? EqAssetPaths.BuildTextureIndex(assetsRoot, modelDir, manifestTextures)
                    : EqAssetPaths.BuildTextureIndex(modelDir, modelDir, manifestTextures);
                bool changed = false;
                // Reading only the wanted clips is much faster. None at all leaves the bind pose.
                if (animations != null && obj["animations"] is JsonArray clips)
                {
                    var kept = clips.Where(c => animations.Contains(c?["name"]?.GetValue<string>() ?? "", StringComparer.OrdinalIgnoreCase)).Select(c => c!.DeepClone()).ToArray();
                    if (kept.Length == 0) obj.Remove("animations"); else obj["animations"] = new JsonArray(kept);
                    changed = true;
                }
                var missing = new List<string>();

                if (obj["images"] is JsonArray images)
                {
                    foreach (JsonNode? imageNode in images)
                    {
                        if (imageNode is not JsonObject image) continue;
                        string? uri = image["uri"]?.GetValue<string>();
                        if (string.IsNullOrWhiteSpace(uri) || uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase)) continue;
                        string? resolved = EqAssetPaths.ResolveTexture(modelDir, uri, textureIndex);
                        if (resolved == null)
                        {
                            missing.Add(uri);
                            continue;
                        }
                        // EQ body parts use <race><part><skin><piece>. Retain the piece
                        // number, including secondary hands, feet and facial details.
                        if (bodySkin > 0)
                        {
                            var file = Path.GetFileName(resolved);
                            if (file.StartsWith(code,StringComparison.OrdinalIgnoreCase) &&
                                Regex.IsMatch(file, @"^[a-z]{5}00\d{2}\.png$", RegexOptions.IgnoreCase))
                            {
                                string candidate = Path.Combine(Path.GetDirectoryName(resolved)!, $"{file[..5]}{bodySkin:00}{file[7..]}");
                                if (File.Exists(candidate)) resolved = candidate;
                            }
                            else if (FurArmor(resolved, bodySkin) is { } armor) resolved = armor;
                        }
                        if (faceIndex > 0)
                        {
                            string candidate = EqFaceSwapName(Path.GetFileName(resolved), code, faceIndex);
                            if (candidate.Length > 0)
                            {
                                string? swapped = EqAssetPaths.ResolveTexture(modelDir, candidate, textureIndex);
                                if (swapped != null) resolved = swapped;
                            }
                        }
                        string rel = MakeRelativeUri(modelDir, resolved);
                        if (!string.Equals(rel, uri, StringComparison.Ordinal))
                        {
                            image["uri"] = rel;
                            changed = true;
                        }
                    }
                }

                if (obj["buffers"] is JsonArray buffers)
                {
                    foreach (JsonNode? bufferNode in buffers)
                    {
                        if (bufferNode is not JsonObject buffer) continue;
                        string? uri = buffer["uri"]?.GetValue<string>();
                        if (string.IsNullOrWhiteSpace(uri) || uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase)) continue;
                        string? resolved = EqAssetPaths.ResolveBuffer(modelDir, uri);
                        if (resolved == null)
                        {
                            missing.Add(uri);
                            continue;
                        }
                        string rel = MakeRelativeUri(modelDir, resolved);
                        if (!string.Equals(rel, uri, StringComparison.Ordinal))
                        {
                            buffer["uri"] = rel;
                            changed = true;
                        }
                    }
                }

                if (missing.Count > 0)
                {
                    int reported = 0;
                    foreach (string uri in missing.Distinct(StringComparer.OrdinalIgnoreCase))
                    {
                        string key = Path.GetFullPath(gltfPath) + "|" + uri;
                        if (!LoggedMissing.TryAdd(key, true)) continue;
                        warn($"missing texture in {fileName}: '{uri}' (checked model folder, Textures, parent Textures and manifest textures)");
                        if (++reported >= 12 && missing.Count > 12)
                        {
                            warn($"missing texture in {fileName}: ... and {missing.Count - 12} more unresolved image URI(s)");
                            break;
                        }
                    }
                }

                if (changed)
                    loadBytes = Encoding.UTF8.GetBytes(obj.ToJsonString());
            }
        }
        catch (Exception ex)
        {
            warn($"glTF URI repair skipped for {fileName}: {ex.Message}");
        }

        var doc = new GltfDocument();
        var state = new GltfState();
        Error err = doc.AppendFromBuffer(loadBytes, baseDir, state);
        if (err != Error.Ok)
        {
            warn($"glTF buffer import failed for {fileName} ({err}); retrying direct file import.");
            doc.Dispose();
            state.Dispose();
            doc = new GltfDocument();
            state = new GltfState();
            err = doc.AppendFromFile(gltfPath, state);
        }
        if (err != Error.Ok)
        {
            doc.Dispose();
            state.Dispose();
            error = $"Godot glTF import failed ({err}): {gltfPath}";
            return null;
        }
        // Preserve the source image per material. Runtime glTF textures have no ResourcePath.
        if (modelJson?["materials"] is JsonArray materials && modelJson["textures"] is JsonArray textures
            && modelJson["images"] is JsonArray sources)
        {
            var imported = state.Materials;
            for (int i = 0; i < Math.Min(materials.Count, imported.Count); i++)
            {
                int t = materials[i]?["pbrMetallicRoughness"]?["baseColorTexture"]?["index"]?.GetValue<int>() ?? -1;
                if (t < 0 || t >= textures.Count) continue;
                int image = textures[t]?["source"]?.GetValue<int>() ?? -1;
                if (image < 0 || image >= sources.Count) continue;
                string? uri = sources[image]?["uri"]?.GetValue<string>();
                if (string.IsNullOrEmpty(uri) || uri.StartsWith("data:")) continue;
                imported[i]?.SetMeta("body_image", Path.GetFullPath(Uri.UnescapeDataString(uri), modelDir));
            }
        }
        ModelNormals.Mend(state);
        Node? scene = doc.GenerateScene(state);
        doc.Dispose();
        state.Dispose();
        if (scene is not Node3D node3D)
        {
            scene?.Free();
            error = "glTF import produced no Node3D scene: " + gltfPath;
            return null;
        }
        ApplyMatteMaterials(node3D);
        if (follow) WorldTextures.FollowModel(node3D);
        return node3D;
    }

    /// <summary>
    /// EQ glTF materials have no PBR roughness/metallic data, so Godot imports them with metallic = 1,
    /// which makes skins and gear look wet and waxy. Give every surface a matte, non-metallic look.
    /// </summary>
    public static void ApplyMatteMaterials(Node root)
    {
        foreach (MeshInstance3D mesh in NearMobTemplate.FindAll<MeshInstance3D>(root))
        {
            if (mesh.Mesh == null) continue;
            int surfaces = mesh.Mesh.GetSurfaceCount();
            for (int i = 0; i < surfaces; i++)
            {
                Material? source = mesh.GetSurfaceOverrideMaterial(i) ?? mesh.Mesh.SurfaceGetMaterial(i);
                if (source is ShaderMaterial) continue;
                if (source is not BaseMaterial3D baseMat) continue;
                if (baseMat.Duplicate() is not BaseMaterial3D matte) continue;
                matte.Metallic = 0f;
                matte.MetallicSpecular = 0.08f;
                matte.Roughness = 0.96f;
                matte.RimEnabled = false;
                mesh.SetSurfaceOverrideMaterial(i, matte);
            }
        }
    }

    /// <summary>Returns the face-swapped texture file name (&lt;code&gt;he00FS suffix), or "" if the name does not change with the face.</summary>
    public static string EqFaceSwapName(string fileName, string? code, int faceIndex)
    {
        if (faceIndex is >= 0 and <= 9 && FurPattern.Match(fileName) is { Success: true } fur)
            return $"{fur.Groups[1].Value}{fur.Groups[2].Value}sk{faceIndex}{fur.Groups[4].Value}{fur.Groups[5].Value}";
        Match match = FacePattern.Match(fileName);
        if (!match.Success) return "";
        if (!string.IsNullOrWhiteSpace(code) && !match.Groups[1].Value.Equals(code, StringComparison.OrdinalIgnoreCase)) return "";
        if (faceIndex < 0 || faceIndex > 9) return "";
        return $"{match.Groups[1].Value}he00{faceIndex}{match.Groups[3].Value}{match.Groups[4].Value}";
    }

    public static bool IsHeadTexture(string fileName) => FacePattern.IsMatch(fileName) || FurPattern.Match(fileName) is { Success: true } fur && fur.Groups[2].Value.Equals("he", StringComparison.OrdinalIgnoreCase);

    private static string MakeRelativeUri(string modelDir, string resolved)
    {
        try
        {
            string rel = Path.GetRelativePath(modelDir, resolved).Replace('\\', '/');
            return string.Join("/", rel.Split('/').Select(Uri.EscapeDataString));
        }
        catch
        {
            return resolved.Replace('\\', '/');
        }
    }

    private static string FindAssetsRoot(string startDir)
    {
        string? dir = startDir;
        for (int i = 0; i < 6 && !string.IsNullOrWhiteSpace(dir); i++)
        {
            if (File.Exists(Path.Combine(dir, "manifest.json"))) return dir;
            dir = Directory.GetParent(dir)?.FullName;
        }
        return "";
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, EqAssetsIndex?> IndexByRoot = new(StringComparer.OrdinalIgnoreCase);

    private static EqAssetsIndex? TryLoadIndex(string assetsRoot)
    {
        if (IndexByRoot.TryGetValue(assetsRoot, out EqAssetsIndex? cached)) return cached;
        EqAssetsIndex? index = null;
        try { index = EqAssetsIndex.Load(assetsRoot); }
        catch { index = null; }
        IndexByRoot[assetsRoot] = index;
        return index;
    }

    public static void ClearCaches()
    {
        IndexCache.Clear();
        IndexByRoot.Clear();
        LoggedMissing.Clear();
    }
}
