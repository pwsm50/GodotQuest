using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Loads real EQ held-item models from manifest.equipment (it1, it3, ...) and attaches them to the
/// character skeleton's hand bones (r_point main hand, l_point off hand, shield_point shield). The item
/// mesh is used raw with no extra X mirror; items whose longest side is under 1 model unit scale up 8x.
/// </summary>
public static class EqWeaponModels
{
    public const string MainHandBone = "r_point";
    public const string OffHandBone = "l_point";
    public const string ShieldBone = "shield_point";
    public const float SmallItemThreshold = 1.0f;
    public const float SmallItemScale = 8f;

    private static readonly Dictionary<string, string[]> StyleCandidates = new(StringComparer.OrdinalIgnoreCase)
    {
        ["sword"] = new[] { "it1", "it3", "it9" },
        ["longsword"] = new[] { "it1", "it3" },
        ["shortsword"] = new[] { "it1", "it3" },
        ["twohandsword"] = new[] { "it2", "it23", "it25" },
        ["greatsword"] = new[] { "it2", "it23" },
        ["dagger"] = new[] { "it1", "it3" },
        ["bow"] = new[] { "it4", "it16" },
        ["staff"] = new[] { "it29", "it75" },
        ["polearm"] = new[] { "it29", "it75" },
        ["spear"] = new[] { "it30", "it79", "it29" },
        ["mace"] = new[] { "it7", "it14" },
        ["hammer"] = new[] { "it7", "it14" },
        ["club"] = new[] { "it7", "it14" },
        ["blunt"] = new[] { "it7", "it14" },
        ["axe"] = new[] { "it7", "it22" },
        ["fist"] = new[] { "it68", "it71" },
    };

    private static readonly Dictionary<string, EqAssetsIndex?> IndexCache = new(StringComparer.OrdinalIgnoreCase);

    public static List<string> Candidates(WeaponVisualDef? visual)
    {
        var list = new List<string>();
        string explicitCode = (visual?.EqModelCode ?? "").Trim().ToLowerInvariant();
        if (explicitCode.StartsWith("it") && explicitCode.Length > 2 && explicitCode[2..].All(char.IsDigit))
            list.Add(explicitCode);
        string style = (visual?.Style ?? "").Trim().ToLowerInvariant();
        if (StyleCandidates.TryGetValue(style, out string[]? byStyle)) list.AddRange(byStyle);
        return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static EqAssetsIndex? LoadIndex(string? assetsRoot)
    {
        if (string.IsNullOrWhiteSpace(assetsRoot)) return null;
        string root;
        try { root = EqAssetsIndex.ResolveAssetsRoot(assetsRoot); } catch { return null; }
        if (IndexCache.TryGetValue(root, out EqAssetsIndex? cached)) return cached;
        EqAssetsIndex? index = null;
        try { index = EqAssetsIndex.Load(root); }
        catch { index = null; }
        IndexCache[root] = index;
        return index;
    }

    public static EqEquipmentRef? ResolveEquipment(EqAssetsIndex? index, WeaponVisualDef? visual, out string resolvedCode)
    {
        resolvedCode = "";
        if (index == null) return null;
        foreach (string candidate in Candidates(visual))
        {
            if (!index.Equipment.TryGetValue(candidate, out EqEquipmentRef? item)) continue;
            if (!File.Exists(item.FileFull)) continue;
            resolvedCode = item.Code;
            return item;
        }
        return null;
    }

    /// <summary>Loads the EQ equipment glTF for a weapon, or returns null when no model is available.</summary>
    public static Node3D? TryLoad(string? assetsRoot, WeaponVisualDef? visual, Action<string>? log, out string resolvedCode, out string missingCode, out string error)
    {
        error = "";
        missingCode = Candidates(visual).FirstOrDefault() ?? "";
        EqAssetsIndex? index = LoadIndex(assetsRoot);
        EqEquipmentRef? equipment = ResolveEquipment(index, visual, out resolvedCode);
        if (equipment == null)
        {
            error = index == null
                ? "manifest.equipment unavailable"
                : $"no gequip model for [{string.Join(", ", Candidates(visual))}] in manifest.equipment";
            return null;
        }
        Node3D? scene = EqGltfLoader.LoadScene(equipment.FileFull, 0, null, log, out error);
        if (scene == null) return null;
        Aabb bounds = MeasureBounds(scene);
        Vector3 size = bounds.Size;
        float longest = MathF.Max(size.X, MathF.Max(size.Y, size.Z));
        var wrapper = new Node3D { Name = "EqWeapon_" + resolvedCode };
        wrapper.SetMeta("eq_code", resolvedCode);
        wrapper.SetMeta("eq_longest_side", longest);
        if (longest > 1e-4f && longest < SmallItemThreshold)
        {
            wrapper.Scale = Vector3.One * SmallItemScale;
            wrapper.SetMeta("eq_scaled8", true);
        }
        wrapper.AddChild(scene);
        return wrapper;
    }

    /// <summary>Finds a skeleton bone and attaches the item under a BoneAttachment3D for that bone.</summary>
    public static BoneAttachment3D? AttachToBone(Node characterRoot, Node3D item, string boneName)
    {
        foreach (Skeleton3D skeleton in NearMobTemplate.FindAll<Skeleton3D>(characterRoot))
        {
            int idx = -1;
            for (int i = 0; i < skeleton.GetBoneCount(); i++)
            {
                if (string.Equals(skeleton.GetBoneName(i), boneName, StringComparison.OrdinalIgnoreCase))
                {
                    idx = i;
                    break;
                }
            }
            if (idx < 0) continue;
            var attachment = new BoneAttachment3D
            {
                Name = "Attach_" + boneName,
                BoneName = skeleton.GetBoneName(idx),
                BoneIdx = idx,
            };
            skeleton.AddChild(attachment);
            attachment.AddChild(item);
            return attachment;
        }
        return null;
    }

    public static Aabb MeasureBounds(Node root)
    {
        Aabb? total = null;
        void Walk(Node node, Transform3D parent)
        {
            Transform3D world = node is Node3D n3 ? parent * n3.Transform : parent;
            if (node is MeshInstance3D mi && mi.Mesh != null)
            {
                Aabb box = world * mi.Mesh.GetAabb();
                total = total.HasValue ? total.Value.Merge(box) : box;
            }
            foreach (Node child in node.GetChildren()) Walk(child, world);
        }
        Walk(root, Transform3D.Identity);
        return total ?? new Aabb();
    }
}
