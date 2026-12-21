using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

public enum MobClipKind
{
    Idle,
    Walk,
    Run,
}

/// <summary>
/// Loads the skinned near-mob scene. Godot's glTF importer is used once; the packed scene is cached under
/// user://mob_near_cache so later loads skip glTF parsing. Duplicates share meshes, skeleton resources and
/// textures, and each actor gets its own Skeleton3D pose and AnimationPlayer.
/// </summary>
public sealed class NearMobTemplate
{
    public Node Template { get; private init; } = null!;
    public string? AnimationName { get; private set; }
    public string[] Animations { get; private set; } = Array.Empty<string>();
    public bool LoadedFromSceneCache { get; private set; }
    public int MeshInstanceCount { get; private set; }
    public int SkeletonCount { get; private set; }
    public string SourcePath { get; private init; } = "";
    /// <summary>Rest-pose bounds of the scene Godot actually imported, in template units.</summary>
    public float RestHeight { get; private set; }
    public float RestMinY { get; private set; }

    public static NearMobTemplate Load(MobMeta mob, string assetsRoot, Action<string> log)
    {
        string sourcePath = ResolveSourcePath(mob, assetsRoot);
        if (!File.Exists(sourcePath))
            throw new FileNotFoundException($"Mob source glTF not found: {sourcePath}. Re-run the converter or point --assets at your EQ asset folder.");

        string stamp = $"{EqAssetsIndex.CleanKey(mob.Code)}_{mob.SourceSize}_{mob.SourceMtimeUtcTicks}";
        string userDir = "user://mob_near_cache";
        string userRel = $"{userDir}/{stamp}.scn";
        string userAbs = ProjectSettings.GlobalizePath(userRel);
        Node? template = null;
        bool fromCache = false;

        if (File.Exists(userAbs))
        {
            var packed = ResourceLoader.Load<PackedScene>(userRel);
            if (packed != null)
            {
                template = packed.Instantiate();
                fromCache = template != null;
                packed.Dispose();
            }
        }

        if (template == null)
        {
            var doc = new GltfDocument();
            var state = new GltfState();
            Error err = doc.AppendFromFile(sourcePath, state);
            if (err != Error.Ok)
                throw new InvalidOperationException($"Godot's glTF importer failed for mob '{mob.Code}' ({err}): {sourcePath}");
            template = doc.GenerateScene(state);
            doc.Dispose();
            state.Dispose();
            if (template == null)
                throw new InvalidOperationException($"Godot's glTF importer produced no scene for mob '{mob.Code}': {sourcePath}");

            try
            {
                DirAccess.MakeDirRecursiveAbsolute(userDir);
                var packed = new PackedScene();
                if (packed.Pack(template) == Error.Ok && ResourceSaver.Save(packed, userRel) == Error.Ok)
                    log($"Near mob scene cached at {userRel}");
                else
                    log("Near mob scene cache could not be saved; glTF will be imported on each run.");
                packed.Dispose();
            }
            catch (Exception ex)
            {
                log("Near mob scene cache skipped: " + ex.Message);
            }
        }

        var templateInfo = new NearMobTemplate
        {
            Template = template,
            LoadedFromSceneCache = fromCache,
            SourcePath = sourcePath,
        };
        templateInfo.Inspect();
        log($"Near mob '{mob.Code}': {(fromCache ? "scene cache" : "glTF import")}, " +
            $"{templateInfo.MeshInstanceCount} mesh instance(s), {templateInfo.SkeletonCount} skeleton(s), " +
            $"{templateInfo.Animations.Length} animation(s)" +
            (templateInfo.Animations.Length > 0 ? $" [{string.Join(", ", templateInfo.Animations.Take(6))}]" : ""));
        return templateInfo;
    }

    private static string ResolveSourcePath(MobMeta mob, string assetsRoot)
    {
        if (!string.IsNullOrWhiteSpace(mob.SourceRelFile))
            return Path.GetFullPath(Path.Combine(assetsRoot, mob.SourceRelFile.Replace('/', Path.DirectorySeparatorChar)));
        return mob.SourceFullFile;
    }

    private void Inspect()
    {
        var allAnimations = new List<string>();
        foreach (AnimationPlayer player in FindAll<AnimationPlayer>(Template))
        {
            foreach (string name in player.GetAnimationList())
                if (!allAnimations.Contains(name)) allAnimations.Add(name);
        }
        Animations = allAnimations.ToArray();
        AnimationName = ChooseClip(Animations, MobClipKind.Idle);
        MeshInstanceCount = FindAll<MeshInstance3D>(Template).Count();
        SkeletonCount = FindAll<Skeleton3D>(Template).Count();
        MeasureRestBounds();

        if (AnimationName != null)
        {
            foreach (AnimationPlayer player in FindAll<AnimationPlayer>(Template))
            {
                if (!player.HasAnimation(AnimationName)) continue;
                Animation? anim = player.GetAnimation(AnimationName);
                if (anim != null) anim.LoopMode = Animation.LoopModeEnum.Linear;
            }
        }
    }

    private void MeasureRestBounds()
    {
        Aabb? total = null;
        void Walk(Node node, Transform3D parent)
        {
            Transform3D world = node is Node3D n3 ? parent * n3.Transform : parent;
            if (node is MeshInstance3D mi && mi.Mesh != null)
            {
                Aabb local = mi.Mesh.GetAabb();
                Aabb box = world * local;
                total = total.HasValue ? total.Value.Merge(box) : box;
            }
            foreach (Node child in node.GetChildren()) Walk(child, world);
        }
        Walk(Template, Transform3D.Identity);
        if (total.HasValue && total.Value.Size.Y > 1e-4f)
        {
            RestHeight = total.Value.Size.Y;
            RestMinY = total.Value.Position.Y;
        }
    }

    // EQ animation clip priorities from the mod's EqModelRenderer: p01 idle, l01 walk, l02 run, etc.
    private static readonly string[] IdleCodes = { "p01", "o01", "p08", "o02", "p02" };
    private static readonly string[] IdleHints = { "idle", "stand", "wait", "breath", "loop" };
    private static readonly string[] WalkCodes = { "l01", "l06", "l02", "l07", "l03", "l04" };
    private static readonly string[] RunCodes = { "l02", "l01", "l03" };
    private static readonly string[] WalkHints = { "walk", "move" };

    public static string? PickClip(AnimationPlayer player, MobClipKind kind, out double length)
    {
        length = 0;
        string[] available = player.GetAnimationList();
        if (available.Length == 0) return null;
        string? chosen = ChooseClip(available, kind);
        if (chosen == null) return null;
        Animation? anim = player.GetAnimation(chosen);
        length = anim?.Length ?? 0.0;
        return chosen;
    }

    private static string? ChooseClip(IEnumerable<string> names, MobClipKind kind)
    {
        var list = names.Where(n => !string.IsNullOrWhiteSpace(n)).ToList();
        if (list.Count == 0) return null;
        switch (kind)
        {
            case MobClipKind.Idle:
            {
                string? code = FirstCode(list, IdleCodes);
                if (code != null) return code;
                return FirstHint(list, IdleHints) ?? list[0];
            }
            case MobClipKind.Walk:
                return PickWalk(list);
            case MobClipKind.Run:
                return FirstCode(list, RunCodes) ?? PickWalk(list);
            default:
                return list[0];
        }
    }

    private static string? PickWalk(List<string> list)
    {
        string? code = FirstCode(list, WalkCodes);
        if (code != null) return code;
        foreach (string name in list)
        {
            if (name.Length < 2 || char.ToLowerInvariant(name[0]) != 'l' || !char.IsDigit(name[1])) continue;
            string prefix = name[..2].ToLowerInvariant();
            if (prefix is "l05" or "l08" or "l09") continue;
            return name;
        }
        return FirstHint(list, WalkHints);
    }

    private static string? FirstCode(List<string> names, string[] codes)
    {
        foreach (string code in codes)
            foreach (string name in names)
                if (name.Equals(code, StringComparison.OrdinalIgnoreCase) ||
                    name.StartsWith(code + "_", StringComparison.OrdinalIgnoreCase) ||
                    name.StartsWith(code + " ", StringComparison.OrdinalIgnoreCase))
                    return name;
        return null;
    }

    private static string? FirstHint(List<string> names, string[] hints)
    {
        foreach (string hint in hints)
            foreach (string name in names)
                if (name.Contains(hint, StringComparison.OrdinalIgnoreCase)) return name;
        return null;
    }

    public static string? PickAnimationForPlayer(AnimationPlayer player, string? preferred, out double length)
    {
        length = 0;
        string[] available = player.GetAnimationList();
        if (available.Length == 0) return null;
        string? chosen = null;
        if (!string.IsNullOrEmpty(preferred) && player.HasAnimation(preferred)) chosen = preferred;
        else chosen = ChooseClip(available, MobClipKind.Idle);
        if (chosen == null) return null;
        Animation? anim = player.GetAnimation(chosen);
        length = anim?.Length ?? 0.0;
        return chosen;
    }

    public static List<T> FindAll<T>(Node root) where T : Node
    {
        var result = new List<T>();
        void Walk(Node node)
        {
            if (node is T typed) result.Add(typed);
            foreach (Node child in node.GetChildren()) Walk(child);
        }
        Walk(root);
        return result;
    }

    public static T? FindFirst<T>(Node root) where T : Node
    {
        if (root is T typed) return typed;
        foreach (Node child in root.GetChildren())
        {
            T? found = FindFirst<T>(child);
            if (found != null) return found;
        }
        return null;
    }
}
