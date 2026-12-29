using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Loads real EQ held-item models from manifest.equipment (it1, it3, ...) and attaches them to the
/// character skeleton's hand bones (r_point main hand, l_point off hand, shield_point shield). The item
/// mesh keeps its own size, because EverQuest scales it only with the body.
/// </summary>
public static class EqWeaponModels
{
    public const string MainHandBone = "r_point";
    public const string OffHandBone = "l_point";
    public const string ShieldBone = "shield_point";
    public const string Torch = "it36";

    /// <summary>
    /// Drums and the tambourine. Their side touches the grip, so turning them upright like a sword would hang them off the back
    /// of the hand. In the off hand they stay as EverQuest places them, under the hand that beats them.
    /// </summary>
    private static readonly HashSet<string> Percussion = new(StringComparer.OrdinalIgnoreCase) { "it11501", "it10602", "it10509", "it137" };

    /// <summary>A mandolin and a lute with their strings at -Z. The other two lutes have them at +Z, so these need half a turn around the neck.</summary>
    private static readonly HashSet<string> BackInFront = new(StringComparer.OrdinalIgnoreCase) { "it138", "it21" };

    /// <summary>
    /// Claws reach out of the fist toward -Y, so -Y is their longest side but not the way up. EverQuest points them forward, like the
    /// edge of a sword.
    /// </summary>
    private static readonly HashSet<string> Claws = new(StringComparer.OrdinalIgnoreCase) { "it71", "it94", "it98", "it136", "it10015", "it10029", "it10516" };

    /// <summary>
    /// Swords with a blade of fire, made of particles in EverQuest: where the fire starts and ends along the blade, and half its width.
    /// The Fiery Avenger's own mesh is in a format the extractor cannot read. Its bone is the one of the plain two-handed sword.
    /// </summary>
    private static readonly Dictionary<string, (string Mesh, float From, float To, float Wide)> Burning = new(StringComparer.OrdinalIgnoreCase)
    {
        ["it62"] = ("it2", .3f, 3.7f, .34f),
        ["it160"] = ("it160", .45f, 4.1f, .3f),
    };

    /// <summary>
    /// In model space +X is forward and +Y is up. Pitch around +Z to preserve the outward lean.
    /// </summary>
    public static readonly Vector3 DesiredBladeDirection = new Vector3(0.60f, 0.80f, 0.10f)
        .Normalized().Rotated(Vector3.Back, Mathf.DegToRad(30f));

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

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, EqAssetsIndex?> IndexCache = new(StringComparer.OrdinalIgnoreCase);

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

    /// <summary>EverQuest numbers the models of shields apart from all others.</summary>
    internal static bool IsShield(string code) => code.StartsWith("it", StringComparison.OrdinalIgnoreCase) && int.TryParse(code.AsSpan(2), out int n) && n is >= 200 and < 300 or >= 11000 and < 11100;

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
            if (!index.Equipment.TryGetValue(Burning.TryGetValue(candidate, out var fire) ? fire.Mesh : candidate, out EqEquipmentRef? item)) continue;
            if (!File.Exists(item.FileFull)) continue;
            resolvedCode = candidate;
            return item;
        }
        return null;
    }

    /// <summary>Loads the EQ equipment glTF for a weapon, or returns null when no model is available.</summary>
    public static Node3D? TryLoad(string? assetsRoot, WeaponVisualDef? visual, Action<string>? log, out string resolvedCode, out string missingCode, out string error)
    {
        error = "";
        missingCode = Candidates(visual).FirstOrDefault() ?? "";
        if (OwnModel(missingCode) is { } own)
        {
            resolvedCode = missingCode;
            return own;
        }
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
        Skeleton3D? bones = NearMobTemplate.FindAll<Skeleton3D>(scene).FirstOrDefault();
        Aabb bounds = MeasureBounds(scene);
        var wrapper = new Node3D { Name = "EqWeapon_" + resolvedCode };
        wrapper.SetMeta("eq_code", resolvedCode);
        Vector3 bladeDirection = FindBladeDirection(bounds, bones != null, out int bladeAxis);
        if (Claws.Contains(resolvedCode)) (bladeDirection, bladeAxis) = (bones != null ? Vector3.Right : Vector3.Left, 0);
        wrapper.SetMeta("eq_blade_dir", bladeDirection);
        wrapper.SetMeta("eq_blade_axis", bladeAxis);
        // EverQuest does not shrink a torch by its first bone, unlike other items.
        if (resolvedCode.Equals(Torch, StringComparison.OrdinalIgnoreCase) && bones is { } rig && rig.GetBoneCount() > 0 && rig.GetBoneRest(0).Basis.Scale.X is > 0 and < .99f and var shrink)
            wrapper.Scale = Vector3.One / shrink;
        wrapper.AddChild(scene);
        string look = WeaponLooks.NameOf(resolvedCode, visual?.ModelKey ?? "");
        if (WeaponLooks.Get(look) != null) wrapper.AddChild(new WeaponEffect { Name = "Effect", Look = look });
        if (Burning.TryGetValue(resolvedCode, out var burning))
            wrapper.AddChild(new HeldFlame { Name = "Flame", AlongBlade = true, Size = new Vector2(burning.Wide, burning.To - burning.From), Position = new Vector3(burning.From, 0, 0) });
        if (resolvedCode.Equals(Torch, StringComparison.OrdinalIgnoreCase))
        {
            float wide = MathF.Max(bounds.Size.Y, bounds.Size.Z);
            var middle = bounds.GetCenter();
            wrapper.AddChild(new HeldFlame { Name = "Flame", Size = new Vector2(wide * .75f, wide * 3f), Position = new Vector3(bounds.End.X - wide * .55f, middle.Y, middle.Z) });
        }
        return wrapper;
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, byte[]?> OwnFiles = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Whether the model comes with this game instead of EverQuest's files.</summary>
    internal static bool IsOwn(string? code) => !string.IsNullOrEmpty(code) && typeof(EqWeaponModels).Assembly.GetManifestResourceInfo($"models.{code.ToLowerInvariant()}.glb") != null;

    /// <summary>
    /// A model that this game brings along for its own raid loot, from Models/RaidGear. It is laid out as the extractor leaves EverQuest's
    /// models without bones: turned half around, with the head at -X. tools/raid-gear/models.py draws them.
    /// </summary>
    private static Node3D? OwnModel(string code)
    {
        byte[]? file = code == "" ? null : OwnFiles.GetOrAdd(code, static name =>
        {
            using var stream = typeof(EqWeaponModels).Assembly.GetManifestResourceStream($"models.{name}.glb");
            if (stream == null) return null;
            var all = new byte[stream.Length];
            stream.ReadExactly(all);
            return all;
        });
        if (file == null) return null;
        using var reader = new GltfDocument();
        using var state = new GltfState();
        if (reader.AppendFromBuffer(file, "", state) != Error.Ok || reader.GenerateScene(state) is not Node3D scene) return null;
        EqGltfLoader.ApplyMatteMaterials(scene);
        // A shield's outside stays at +Z, where the extractor leaves it.
        if (!IsShield(code)) scene.Basis = new Basis(Vector3.Up, MathF.PI);
        var wrapper = new Node3D { Name = "EqWeapon_" + code };
        wrapper.SetMeta("eq_code", code);
        wrapper.SetMeta("eq_blade_dir", Vector3.Left);
        wrapper.SetMeta("eq_blade_axis", 0);
        wrapper.AddChild(scene);
        return wrapper;
    }

    /// <summary>Returns the item-local direction from the grip toward the blade tip, along the longest axis.</summary>
    public static Vector3 FindBladeDirection(Aabb bounds, bool boned, out int axis)
    {
        Vector3 size = bounds.Size;
        axis = 0;
        if (size.Y > size.X && size.Y >= size.Z) axis = 1;
        else if (size.Z > size.X && size.Z > size.Y) axis = 2;
        Vector3 center = bounds.GetCenter();
        // Most models lie along X, and the extractor mirrored those without bones. A torch, shovel or lute is longer
        // on the other side of the grip, so the longer side does not tell which way it points.
        if (axis == 0) return boned ? Vector3.Right : Vector3.Left;
        float along = axis == 1 ? center.Y : center.Z;
        Vector3 positive = axis == 1 ? Vector3.Up : Vector3.Back;
        return along < 0f ? -positive : positive;
    }

    /// <summary>
    /// The turn that stands an item up in a hand. EverQuest's items point along +X, with their face or cutting edge to -Y, which
    /// has to look forward. The extractor turned those without bones half around, so they are turned back first.
    /// </summary>
    internal static Basis Upright(Vector3 bladeDirection, bool offHand)
    {
        return Aligned(bladeDirection, offHand ? DesiredBladeDirection * new Vector3(1, 1, -1) : DesiredBladeDirection);
    }

    /// <summary>
    /// The turn of an item in a Vah Shir's hand, in the space of the hand bone. Other people stand with bent elbows and hold a weapon
    /// upright. The Vah Shir let their arms hang, and an upright weapon would run along the wrist instead of through the fist.
    /// So it points forward along the bone, as EverQuest has it, with its edge down. The left bone is upside down.
    /// </summary>
    private static Basis Forward(Vector3 bladeDirection, bool offHand)
        => (offHand ? new Basis(Vector3.Right, MathF.PI) : Basis.Identity) * Aligned(bladeDirection, Vector3.Right);

    private static bool IsVahShir(Node body)
        => NearMobTemplate.FindAll<MeshInstance3D>(body).Any(m => m.Mesh != null && Enumerable.Range(0, m.Mesh.GetSurfaceCount())
            .Any(i => m.GetActiveMaterial(i) is { } skin && skin.HasMeta("body_image") && Path.GetFileName(skin.GetMeta("body_image").AsString()) is var image
                && (image.StartsWith("kem", StringComparison.OrdinalIgnoreCase) || image.StartsWith("kef", StringComparison.OrdinalIgnoreCase))));

    private static Basis Aligned(Vector3 bladeDirection, Vector3 up)
    {
        return bladeDirection == Vector3.Left ? BladeAlignment(Vector3.Right, up) * new Basis(Vector3.Up, MathF.PI) : BladeAlignment(bladeDirection, up);
    }

    private static Basis BladeAlignment(Vector3 bladeDirection, Vector3 desiredDirection)
    {
        Vector3 from = bladeDirection.Normalized();
        Vector3 to = desiredDirection.Normalized();
        float dot = Mathf.Clamp(from.Dot(to), -1f, 1f);
        if (dot > 0.9999f) return Basis.Identity;
        if (dot < -0.9999f)
        {
            Vector3 helper = MathF.Abs(from.X) < 0.9f ? Vector3.Right : Vector3.Up;
            return new Basis(from.Cross(helper).Normalized(), MathF.PI);
        }
        return new Basis(from.Cross(to).Normalized(), MathF.Acos(dot));
    }

    /// <summary>
    /// The turn that lays a shield on the forearm. People's bones already do that. Some skeletons have the bone at an angle, and
    /// the shield would cut across the arm. The bone sits on the outside of the arm, which runs along X.
    /// </summary>
    internal static Basis OnForearm(Skeleton3D skeleton, int bone)
    {
        int arm = skeleton.GetBoneParent(bone);
        if (arm < 0 || skeleton.GetBoneName(arm).ToString().Equals("fo_l", StringComparison.OrdinalIgnoreCase)) return Basis.Identity;
        var rest = skeleton.GetBoneRest(bone);
        var outside = new Vector3(0f, rest.Origin.Y, rest.Origin.Z);
        if (outside.Length() < .02f || MathF.Abs(rest.Basis.Determinant()) < 1e-6f) return Basis.Identity;
        var back = -outside.Normalized();
        return rest.Basis.Orthonormalized().Inverse() * new Basis(Vector3.Right, back.Cross(Vector3.Right), back);
    }

    /// <summary>
    /// Attach directly to the animated socket. The offset uses the idle pose so
    /// equipping midway through an attack gives the same grip as equipping at rest.
    /// </summary>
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
            if (idx < 0 && boneName == MainHandBone)
            {
                foreach (var hand in new[] { "fi_r", "hand_r", "r_hand", "RightHand" })
                    if ((idx = skeleton.FindBone(hand)) >= 0) break;
            }
            if (idx < 0) continue;
            var attachment = new BoneAttachment3D
            {
                Name = "Attach_" + boneName,
                BoneName = skeleton.GetBoneName(idx),
                BoneIdx = idx,
            };
            skeleton.AddChild(attachment);
            if (boneName == OffHandBone) item.Scale *= OffHandShrink(skeleton, idx);

            // A shield is modeled in place on the forearm, and a drum in place against the palm. The extractor mirrored it like every model without bones, so it
            // has to be turned around to stand upright with its painted side out.
            if (boneName == ShieldBone || boneName == OffHandBone && item.HasMeta("eq_code") && Percussion.Contains((string)item.GetMeta("eq_code")))
            {
                if (!NearMobTemplate.FindAll<Skeleton3D>(item).Any()) item.Basis = (boneName == ShieldBone ? OnForearm(skeleton, idx) : Basis.Identity) * new Basis(Vector3.Up, MathF.PI) * item.Basis;
                attachment.AddChild(item);
                return attachment;
            }
            var bladeDirection = item.HasMeta("eq_blade_dir") ? (Vector3)item.GetMeta("eq_blade_dir") : Vector3.Up;
            bool vahShir = IsVahShir(characterRoot);
            var align = vahShir ? Forward(bladeDirection, boneName == OffHandBone) : Upright(bladeDirection, boneName == OffHandBone);
            if (item.HasMeta("eq_code") && BackInFront.Contains((string)item.GetMeta("eq_code"))) align *= new Basis(Vector3.Right, MathF.PI);
            item.Basis = (vahShir ? align : EqWeaponGrip.LocalBasis(characterRoot, skeleton, idx, align)) * item.Basis;
            attachment.AddChild(item);
            return attachment;
        }
        return null;
    }

    /// <summary>
    /// A dwarf man's off hand draws things twice as big as his main hand in EverQuest. Here both hands match.
    /// The smaller difference between a troll's hands stays.
    /// </summary>
    private static float OffHandShrink(Skeleton3D skeleton, int offHand)
    {
        int mainHand = skeleton.FindBone(MainHandBone);
        if (mainHand < 0) return 1f;
        // GetBoneGlobalRest on a skeleton that is not in the scene yet leaves it stuck in its rest pose.
        float Size(int bone)
        {
            float size = 1f;
            for (; bone >= 0; bone = skeleton.GetBoneParent(bone)) size *= skeleton.GetBoneRest(bone).Basis.Scale.X;
            return size;
        }
        float ratio = Size(offHand) / Size(mainHand);
        return ratio > 1.5f ? 1f / ratio : 1f;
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
