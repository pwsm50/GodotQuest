using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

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
        AnimationName = ChooseAnimation(Animations);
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

    private static string? ChooseAnimation(IEnumerable<string> names)
    {
        var list = names.ToList();
        if (list.Count == 0) return null;
        names = list;
        string[] idleHints = { "idle", "stand", "wait", "breath", "loop" };
        foreach (string hint in idleHints)
            foreach (string name in names)
                if (name.Contains(hint, StringComparison.OrdinalIgnoreCase)) return name;
        string[] moveHints = { "walk", "run", "move" };
        foreach (string hint in moveHints)
            foreach (string name in names)
                if (name.Contains(hint, StringComparison.OrdinalIgnoreCase)) return name;
        return list[0];
    }

    public static string? PickAnimationForPlayer(AnimationPlayer player, string? preferred, out double length)
    {
        length = 0;
        string[] available = player.GetAnimationList();
        if (available.Length == 0) return null;
        string? chosen = null;
        if (!string.IsNullOrEmpty(preferred) && player.HasAnimation(preferred)) chosen = preferred;
        else chosen = ChooseAnimation(available.ToList());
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
