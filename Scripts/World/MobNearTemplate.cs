using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// All character animation states the player and near actors can play. Codes follow the EQEmu animation
/// table (docs.eqemu.dev/server/npc/animations) plus the extractor's human-readable clip names.
/// </summary>
public enum AvatarAnimState
{
    Idle = 0,
    Walk = 1,
    Run = 2,
    Swim = 3,
    Cast = 4,
    Sit = 5,
    Crouch = 6,
    Turning = 7,
    Attack = 8,
    Ranged = 9,
    Damage = 10,
    Death = 11,
    Cheer = 12,
    Wave = 13,
    Dance = 14,
    Salute = 15,
    Bow = 16,
    Point = 17,
    Laugh = 18,
    Cry = 19,
    Yawn = 20,
    Kneel = 21,
    Climb = 22,
    Jump = 23,
    Fall = 24,
    InstrumentPercussion = 25,
    InstrumentStrings = 26,
    InstrumentBrass = 27,
    /// <summary>Treading water.</summary>
    SwimIdle = 28,
    /// <summary>Astride a mount.</summary>
    Ride = 29,
    // Social gestures. The numbers go to other players.
    Rude = 30, Nod = 31, Amaze = 32, Plead = 33, Clap = 34, Distress = 35, Blush = 36, Chuckle = 37, Cough = 38, LookAround = 39, Blink = 40, Glare = 41, Drool = 42, KneelDown = 43, Ponder = 44, RaiseHand = 45, Shiver = 46, TapFoot = 47,
    /// <summary>Moving while crouched. Others hear only of <see cref="Crouch"/> and see from the movement which of the two it is.</summary>
    CrouchWalk = 48,
}

/// <summary>Legacy name kept for callers that still use MobClipKind; same values as AvatarAnimState.</summary>
public enum MobClipKind
{
    Idle = 0,
    Walk = 1,
    Run = 2,
    Swim = 3,
    Cast = 4,
    Sit = 5,
    Crouch = 6,
    Turning = 7,
    Attack = 8,
    Ranged = 9,
    Damage = 10,
    Death = 11,
    Cheer = 12,
    Wave = 13,
    Dance = 14,
    Salute = 15,
    Bow = 16,
    Point = 17,
    Laugh = 18,
    Cry = 19,
    Yawn = 20,
    Kneel = 21,
    Climb = 22,
    Jump = 23,
    Fall = 24,
    InstrumentPercussion = 25,
    InstrumentStrings = 26,
    InstrumentBrass = 27,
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
    private float? _standingMinY;
    internal Aabb? IdleBounds { get; private set; }
    internal Aabb RestBounds { get; private set; }

    // The same model stands the same way with any face.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Aabb?> Standing = new(StringComparer.OrdinalIgnoreCase);

    // Evaluate the imported idle tracks independently of the live actor, the renderer
    // and the timing of the first frame. One fit is shared by every instance.
    public void FitStandingPose(Node3D model, Action<float> apply)
    {
        if (RestHeight <= .001f) return;
        if (_standingMinY == null)
        {
            IdleBounds = Standing.GetOrAdd($"{SourcePath}|{AnimationName}", _ => SkinBounds(Template, AnimationName, shapes: this));
            _standingMinY = (IdleBounds?.Position.Y ?? RestMinY) - MathF.Min(RestHeight * .008f, .06f);
        }
        apply(_standingMinY.Value);
    }

    private readonly Dictionary<ulong, BodyShape> _shapes = new();

    /// <summary>The shape of a mesh that copies of this model wear. The model's own are read when its standing pose is fitted.</summary>
    internal BodyShape ShapeOf(Mesh mesh)
    {
        if (!_shapes.TryGetValue(mesh.GetInstanceId(), out var shape)) _shapes[mesh.GetInstanceId()] = shape = BodyShape.Of(mesh);
        return shape;
    }

    // A null clip samples the current skeleton, used for numeric regression checks.
    internal static Aabb? SkinBounds(Node root, string? clip,double time=0, NearMobTemplate? shapes=null)
    {
        Vector3 low = Vector3.One * float.PositiveInfinity, high = -low;
        foreach (var skeleton in FindAll<Skeleton3D>(root))
        {
            int count = skeleton.GetBoneCount();
            var pose = new Transform3D[count];
            for (int i=0;i<count;i++)
                pose[i] = clip==null ? skeleton.GetBonePose(i) : skeleton.GetBoneRest(i);
            if (clip != null)
            {
                foreach (var player in FindAll<AnimationPlayer>(root))
                {
                    if (!player.HasAnimation(clip)) continue;
                    var anim=player.GetAnimation(clip);
                    var owner=player.GetNodeOrNull<Node>(player.RootNode);
                    for (int t=0;t<anim.GetTrackCount();t++)
                    {
                        if (!anim.TrackIsEnabled(t) || anim.TrackGetKeyCount(t)==0) continue;
                        var path=anim.TrackGetPath(t);
                        if (path.GetSubNameCount()!=1 || owner?.GetNodeOrNull<Node>(path.GetConcatenatedNames())!=skeleton) continue;
                        int bone=skeleton.FindBone(path.GetSubName(0));
                        if (bone<0) continue;
                        ref Transform3D p=ref pose[bone];
                        switch(anim.TrackGetType(t))
                        {
                            case Animation.TrackType.Position3D: p.Origin=anim.PositionTrackInterpolate(t,time); break;
                            case Animation.TrackType.Rotation3D:
                                p.Basis=new Basis(anim.RotationTrackInterpolate(t,time))*Basis.FromScale(p.Basis.Scale); break;
                            case Animation.TrackType.Scale3D:
                                p.Basis=p.Basis.Orthonormalized()*Basis.FromScale(anim.ScaleTrackInterpolate(t,time)); break;
                        }
                    }
                }
            }
            var transform=Transform3D.Identity;
            for(Node? node=skeleton;node!=null;node=node.GetParent())
            {
                if (node is Node3D part) transform=part.Transform*transform;
                if (node==root) break;
            }
            for (int i=0;i<count;i++)
            {
                int parent=skeleton.GetBoneParent(i);
                pose[i]=(parent<0 ? transform : pose[parent])*pose[i];
            }
            foreach (var part in FindAll<MeshInstance3D>(root))
            {
                if (part.Mesh==null || part.Skin is not {} skin || part.GetNodeOrNull<Skeleton3D>(part.Skeleton)!=skeleton) continue;
                var binds=new Transform3D?[skin.GetBindCount()];
                for(int i=0;i<binds.Length;i++)
                {
                    int bone=skin.GetBindBone(i);
                    if (!skin.GetBindName(i).IsEmpty) bone=skeleton.FindBone(skin.GetBindName(i));
                    if (bone>=0 && bone<count) binds[i]=pose[bone]*skin.GetBindPose(i);
                }
                foreach (var (verts,_,bones,weights) in (shapes?.ShapeOf(part.Mesh) ?? BodyShape.Of(part.Mesh)).Surfaces)
                {
                    if (verts.Length==0 || bones.Length==0 || weights.Length!=bones.Length) continue;
                    int stride=bones.Length/verts.Length;
                    for(int i=0;i<verts.Length;i++)
                    {
                        Vector3 point=Vector3.Zero;
                        float sum=0;
                        for(int k=i*stride;k<(i+1)*stride;k++)
                        {
                            if (weights[k]<=0 || (uint)bones[k]>=binds.Length || binds[bones[k]] is not {} bind) continue;
                            point+=(bind*verts[i])*weights[k];
                            sum+=weights[k];
                        }
                        if (sum<.99f) continue;
                        point/=sum;
                        low=low.Min(point);
                        high=high.Max(point);
                    }
                }
            }
        }
        return low.IsFinite() && high.IsFinite() && high.Y>low.Y ? new Aabb(low,high-low) : null;
    }

    public static NearMobTemplate Load(MobMeta mob, string assetsRoot, Action<string> log, int bodySkin = 0, int face=0, string? motionFile = null)
        => LoadInternal(mob, assetsRoot, log, face, face>0 ? mob.Code : null, bodySkin, motionFile);

    /// <summary>Loads a playable race model for the selected gender code and face texture.</summary>
    public static NearMobTemplate LoadRace(EqRaceModelInfo info, string displayName, float heightMeters, string assetsRoot, int faceIndex, Action<string> log)
    {
        var fi = new FileInfo(info.ModelPath);
        var mob = new MobMeta
        {
            Code = info.Code,
            Name = displayName,
            SourceFullFile = fi.FullName,
            SourceSize = fi.Length,
            SourceMtimeUtcTicks = fi.LastWriteTimeUtc.Ticks,
            HeightMeters = heightMeters,
        };
        return LoadInternal(mob, assetsRoot, log, faceIndex, info.Code);
    }

    private const string KeepsImages = "keeps_images";

    private static bool NotesImages(Node body)
        => FindAll<MeshInstance3D>(body).Any(m => m.Mesh != null && Enumerable.Range(0, m.Mesh.GetSurfaceCount()).Any(i => m.GetActiveMaterial(i)?.HasMeta("body_image") == true));

    private static NearMobTemplate LoadInternal(MobMeta mob, string assetsRoot, Action<string> log, int faceIndex, string? faceCode, int bodySkin = 0, string? motionFile = null)
    {
        string sourcePath = ResolveSourcePath(mob, assetsRoot);
        if (!File.Exists(sourcePath))
            throw new FileNotFoundException($"Mob source glTF not found: {sourcePath}. Re-run the converter or point --assets at your EQ asset folder.");

        // Race scenes now retain the source image on each material for equipment changes.
        // Scenes older than v5 have normals that point the wrong way.
        string version = faceCode == null ? "v5" : "v6";
        string stamp = $"{version}_{EqAssetsIndex.CleanKey(mob.Code)}_{mob.SourceSize}_{mob.SourceMtimeUtcTicks}" + (faceIndex > 0 ? $"_f{faceIndex}" : "");
        if (bodySkin > 0) stamp += $"_skin{bodySkin:00}";
        // Scenes from before the Vah Shir had armor show fur.
        if (bodySkin > 0 && EqGltfLoader.HasFurArmor(sourcePath)) stamp += "_armor";
        if (motionFile != null) stamp += $"_moves1_{EqAssetsIndex.CleanKey(Path.GetFileNameWithoutExtension(motionFile))}";
        string userDir = "user://mob_near_cache";
        string userRel = $"{userDir}/{stamp}.scn";
        string userAbs = ProjectSettings.GlobalizePath(userRel);
        Node? template = null;
        bool fromCache = false;

        if (File.Exists(userAbs))
        {
            // The disk cache is reusable, but the packed scene is disposed below.
            // Keep this load independent of resources still leaving the previous world.
            var packed = Pace.Share("scene files", () => ResourceLoader.Load<PackedScene>(userRel, cacheMode: ResourceLoader.CacheMode.Ignore));
            if (packed != null)
            {
                template = packed.Instantiate();
                fromCache = template != null;
                packed.Dispose();
            }
            // Scenes from before the images were noted cannot change clothes. They are made anew, once.
            if (template != null && !template.HasMeta(KeepsImages) && !NotesImages(template))
            {
                template.Free();
                (template, fromCache) = (null, false);
            }
            if (template != null)
                foreach (var (material, file) in WorldTextures.Materials(template))
                    if (file.Length > 0 && EqPlace.Moved(file, assetsRoot) is { } now && now != file) material.SetMeta("body_image", now);
        }

        if (template == null)
        {
            // Repair texture/buffer URIs with the extractor lookup rule and swap the face head texture.
            template = EqGltfLoader.LoadScene(sourcePath, faceIndex, faceCode, log, out string loadError, bodySkin, follow: false);
            if (template == null)
                template = LoadDirect(sourcePath);
            if (template == null)
                throw new InvalidOperationException($"Godot's glTF importer failed for mob '{mob.Code}': {loadError} ({sourcePath})");

            if (motionFile != null && EqGltfLoader.LoadScene(motionFile, 0, null, log, out _, 0, follow: false) is { } teacher)
            {
                BorrowMotions(template, teacher);
                teacher.Free();
            }

            template.SetMeta(KeepsImages, true);
            try
            {
                DirAccess.MakeDirRecursiveAbsolute(userDir);
                var packed = new PackedScene();
                if (packed.Pack(template) == Error.Ok && ResourceSaver.Save(packed, userRel) == Error.Ok)
                {
                    log($"Near mob scene cached at {userRel}");
                    // The same scene from before the normals were right would only take room.
                    File.Delete(Path.Combine(Path.GetDirectoryName(userAbs)!, (faceCode == null ? "v3" : "v4") + stamp[version.Length..] + ".scn"));
                }
                else
                    log("Near mob scene cache could not be saved; glTF will be imported on each run.");
                packed.Dispose();
            }
            catch (Exception ex)
            {
                log("Near mob scene cache skipped: " + ex.Message);
            }
        }

        SleeperLook.Mend(template, mob.Code);
        Pace.Share("pictures", () => { WorldTextures.FollowModel(template); return true; });
        var templateInfo = new NearMobTemplate
        {
            Template = template,
            LoadedFromSceneCache = fromCache,
            SourcePath = sourcePath,
        };
        // Beside the scene, and as old as that: a scene made anew just now may be another one.
        var meshes = FindAll<MeshInstance3D>(template).Select(part => part.Mesh).OfType<Mesh>().Distinct().ToArray();
        string shapesFile = Path.ChangeExtension(userAbs, ".shapes");
        var shapes = Pace.Share("shapes", () => BodyShape.Stored(shapesFile, meshes, anew: !fromCache));
        for (int i = 0; i < meshes.Length; i++) templateInfo._shapes[meshes[i].GetInstanceId()] = shapes[i];
        templateInfo.Inspect();
        log($"Near mob '{mob.Code}': {(fromCache ? "scene cache" : "glTF import")}, " +
            $"{templateInfo.MeshInstanceCount} mesh instance(s), {templateInfo.SkeletonCount} skeleton(s), " +
            $"{templateInfo.Animations.Length} animation(s)" +
            (templateInfo.Animations.Length > 0 ? $" [{string.Join(", ", templateInfo.Animations.Take(10))}]" : ""));
        return templateInfo;
    }

    /// <summary>
    /// Gives a model the movements of another one with the same bones. Every bone keeps its own length: only the turns are
    /// taken over, and how far a bone moves from its place.
    /// </summary>
    private static void BorrowMotions(Node pupil, Node teacher)
    {
        var body = FindAll<Skeleton3D>(pupil).FirstOrDefault();
        var model = FindAll<Skeleton3D>(teacher).FirstOrDefault();
        var source = FindAll<AnimationPlayer>(teacher).FirstOrDefault();
        if (body == null || model == null || source == null) return;
        var player = FindAll<AnimationPlayer>(pupil).FirstOrDefault();
        if (player == null)
        {
            player = new AnimationPlayer { Name = "AnimationPlayer" };
            pupil.AddChild(player);
            player.Owner = pupil;
        }
        var library = player.HasAnimationLibrary("") ? player.GetAnimationLibrary("") : new AnimationLibrary();
        string path = player.GetNode(player.RootNode).GetPathTo(body);
        foreach (string name in source.GetAnimationList())
        {
            if (library.HasAnimation(name)) continue;
            var clip = (Animation)source.GetAnimation(name).Duplicate(true);
            for (int track = clip.GetTrackCount() - 1; track >= 0; track--)
            {
                var kind = clip.TrackGetType(track);
                string bone = clip.TrackGetPath(track).GetConcatenatedSubNames();
                int mine = body.FindBone(bone), theirs = model.FindBone(bone);
                if (mine < 0 || theirs < 0 || kind is not (Animation.TrackType.Rotation3D or Animation.TrackType.Position3D)) { clip.RemoveTrack(track); continue; }
                clip.TrackSetPath(track, $"{path}:{bone}");
                if (kind != Animation.TrackType.Position3D) continue;
                Vector3 shift = body.GetBoneRest(mine).Origin - model.GetBoneRest(theirs).Origin;
                for (int key = clip.TrackGetKeyCount(track) - 1; key >= 0; key--)
                    clip.TrackSetKeyValue(track, key, clip.TrackGetKeyValue(track, key).AsVector3() + shift);
            }
            library.AddAnimation(name, clip);
        }
        if (!player.HasAnimationLibrary("")) player.AddAnimationLibrary("", library);
    }

    private PackedScene? _copies;

    /// <summary>The same model in other clothes. It shares everything that <paramref name="dress"/> leaves alone.</summary>
    internal NearMobTemplate Dressed(Action<Node> dress)
    {
        var copy = Copy();
        dress(copy);
        foreach (var part in FindAll<Node>(copy)) if (part != copy && part.Owner == null) part.Owner = copy;
        // The movements are shared, and were set up with this model.
        var result = new NearMobTemplate { Template = copy, SourcePath = SourcePath, Animations = Animations, AnimationName = AnimationName, _clips = _clips };
        result.Measure();
        return result;
    }

    /// <summary>
    /// A new copy that shares meshes, materials and animations. Many times faster than Node.Duplicate, which goes through
    /// every property of every bone attachment and player.
    /// </summary>
    internal Node Copy()
    {
        if (_copies == null)
        {
            _copies = new PackedScene();
            if (_copies.Pack(Template) != Error.Ok) return Template.Duplicate();
        }
        return _copies.Instantiate();
    }

    private static Node? LoadDirect(string sourcePath)
    {
        var doc = new GltfDocument();
        var state = new GltfState();
        Error err = doc.AppendFromFile(sourcePath, state);
        if (err == Error.Ok) ModelNormals.Mend(state);
        Node? template = err == Error.Ok ? doc.GenerateScene(state) : null;
        doc.Dispose();
        state.Dispose();
        return template;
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
        AnimationName = ChooseClip(Animations, AvatarAnimState.Idle);
        Measure();

        foreach (AnimationPlayer player in FindAll<AnimationPlayer>(Template))
        {
            ConfigureClips(player);
            if (PickClip(player, AvatarAnimState.Fall, out _) is { } fall) EvenLoop(player.GetAnimation(fall));
        }
    }

    private System.Collections.Concurrent.ConcurrentDictionary<(int Player, AvatarAnimState State), string?> _clips = new();

    /// <summary>The clip for a state, looked up once for all copies of this model. Asking every clip for its length takes milliseconds.</summary>
    /// <param name="number">Which of the model's players this is.</param>
    internal string? ClipFor(int number, AnimationPlayer player, AvatarAnimState state) => _clips.GetOrAdd((number, state), _ => PickClip(player, state, out double _));

    private void Measure()
    {
        MeshInstanceCount = FindAll<MeshInstance3D>(Template).Count();
        SkeletonCount = FindAll<Skeleton3D>(Template).Count();
        MeasureRestBounds();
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
            RestBounds = total.Value;
            RestHeight = total.Value.Size.Y;
            RestMinY = total.Value.Position.Y;
        }
    }

    // EQ animation codes from the EQEmu animation table (docs.eqemu.dev/server/npc/animations):
    // C01-C11 combat, D01-D05 damage/death, L01-L09 locomotion, O01-O03/P01-P08 passive,
    // S01-S28 socials, T01-T03 instruments, T04-T09 casting/specials.
    private static string[] CodesFor(AvatarAnimState state) => state switch
    {
        AvatarAnimState.Idle => new[] { "p01", "o01", "p08", "o02", "p02", "p06", "l09" },
        AvatarAnimState.Walk => new[] { "l01", "l06" },
        AvatarAnimState.Run => new[] { "l02", "l01" },
        AvatarAnimState.Swim => new[] { "p06", "l09", "c10" },
        AvatarAnimState.SwimIdle => new[] { "l09" },
        AvatarAnimState.Cast => new[] { "t05", "t04", "t06" },
        AvatarAnimState.Sit => new[] { "p02", "o03", "p07" },
        AvatarAnimState.Crouch => new[] { "l08", "l06", "p05" },
        AvatarAnimState.CrouchWalk => new[] { "l06" },
        AvatarAnimState.Turning => new[] { "p03", "p04" },
        AvatarAnimState.Attack => new[] { "c05", "c01", "c02", "c08", "c03", "c04", "c06", "c07", "c11", "t07", "t08", "t09" },
        AvatarAnimState.Ranged => new[] { "c09" },
        AvatarAnimState.Damage => new[] { "d01", "d02", "d03" },
        AvatarAnimState.Death => new[] { "d05" },
        AvatarAnimState.Cheer => new[] { "s01" },
        AvatarAnimState.Wave => new[] { "s03" },
        AvatarAnimState.Dance => new[] { "s16" },
        AvatarAnimState.Salute => new[] { "s25" },
        AvatarAnimState.Bow => new[] { "s28" },
        AvatarAnimState.Point => new[] { "s22" },
        AvatarAnimState.Laugh => new[] { "s21" },
        AvatarAnimState.Cry => new[] { "s02" },
        AvatarAnimState.Yawn => new[] { "s05" },
        AvatarAnimState.Kneel => new[] { "p05", "s20" },
        AvatarAnimState.Climb => new[] { "l07" },
        AvatarAnimState.Jump => new[] { "l03", "l04" },
        AvatarAnimState.Fall => new[] { "l05" },
        AvatarAnimState.Ride => new[] { "p09" },
        AvatarAnimState.InstrumentPercussion => new[] { "t01" },
        AvatarAnimState.InstrumentStrings => new[] { "t02" },
        AvatarAnimState.InstrumentBrass => new[] { "t03" },
        AvatarAnimState.Rude => new[] { "s04" },
        AvatarAnimState.Nod => new[] { "s06" },
        AvatarAnimState.Amaze => new[] { "s07" },
        AvatarAnimState.Plead => new[] { "s08" },
        AvatarAnimState.Clap => new[] { "s09" },
        AvatarAnimState.Distress => new[] { "s10" },
        AvatarAnimState.Blush => new[] { "s11" },
        AvatarAnimState.Chuckle => new[] { "s12" },
        AvatarAnimState.Cough => new[] { "s13" },
        AvatarAnimState.LookAround => new[] { "s15" },
        AvatarAnimState.Blink => new[] { "s17" },
        AvatarAnimState.Glare => new[] { "s18" },
        AvatarAnimState.Drool => new[] { "s19" },
        AvatarAnimState.KneelDown => new[] { "s20" },
        AvatarAnimState.Ponder => new[] { "s23" },
        AvatarAnimState.RaiseHand => new[] { "s24" },
        AvatarAnimState.Shiver => new[] { "s26" },
        AvatarAnimState.TapFoot => new[] { "s27" },
        _ => Array.Empty<string>(),
    };

    private static string[] HintsFor(AvatarAnimState state) => state switch
    {
        AvatarAnimState.Idle => new[] { "stand", "idle", "wait", "breath", "loop", "passive" },
        AvatarAnimState.Walk => new[] { "walk forward", "walk", "move" },
        AvatarAnimState.Run => new[] { "run", "jog", "sprint" },
        AvatarAnimState.Swim => new[] { "swim", "tread" },
        AvatarAnimState.SwimIdle => new[] { "tread" },
        AvatarAnimState.Cast => new[] { "spell general", "cast general", "cast", "spell", "push forward", "channel" },
        AvatarAnimState.Sit => new[] { "sit" },
        AvatarAnimState.Crouch => new[] { "crouch", "sneak", "stealth", "duck down" },
        AvatarAnimState.Turning => new[] { "turn", "strafe" },
        AvatarAnimState.Attack => new[] { "combat 1h slash", "1h slash", "slash", "combat 1h", "combat 2h", "swipe", "jab", "punch", "bash", "kick", "attack", "combat" },
        AvatarAnimState.Ranged => new[] { "shoot arrow", "shoot", "arrow", "ranged", "archery" },
        AvatarAnimState.Damage => new[] { "being hit", "take damage", "hit", "hurt", "wound", "damage", "struck" },
        AvatarAnimState.Death => new[] { "fall down", "death", "die", "dead", "crumble" },
        AvatarAnimState.Cheer => new[] { "cheer" },
        AvatarAnimState.Wave => new[] { "wave" },
        AvatarAnimState.Dance => new[] { "dance" },
        AvatarAnimState.Salute => new[] { "salute" },
        AvatarAnimState.Bow => new[] { "bow" },
        AvatarAnimState.Point => new[] { "point" },
        AvatarAnimState.Laugh => new[] { "laugh" },
        AvatarAnimState.Cry => new[] { "cry" },
        AvatarAnimState.Yawn => new[] { "yawn" },
        AvatarAnimState.Kneel => new[] { "kneel" },
        AvatarAnimState.Climb => new[] { "climb" },
        AvatarAnimState.Jump => new[] { "jump across", "jump" },
        AvatarAnimState.Fall => new[] { "free falling", "falling", "fall" },
        AvatarAnimState.InstrumentPercussion => new[] { "percussion", "drum" },
        AvatarAnimState.InstrumentStrings => new[] { "strings", "stringed", "lute" },
        AvatarAnimState.InstrumentBrass => new[] { "brass", "horn", "wind" },
        _ => Array.Empty<string>(),
    };

    /// <summary>True for persistent looping states; one-shot states (attack, hit, socials, death) stop at the end.</summary>
    public static bool IsLoopingState(AvatarAnimState state) => state is
        AvatarAnimState.Idle or AvatarAnimState.Walk or AvatarAnimState.Run or AvatarAnimState.Swim or
        AvatarAnimState.Cast or AvatarAnimState.Sit or AvatarAnimState.Crouch or AvatarAnimState.Turning or
        AvatarAnimState.Climb or AvatarAnimState.Kneel or AvatarAnimState.Fall or AvatarAnimState.InstrumentPercussion or
        AvatarAnimState.InstrumentStrings or AvatarAnimState.InstrumentBrass or AvatarAnimState.SwimIdle or AvatarAnimState.CrouchWalk;

    /// <summary>
    /// Whether a clip repeats in a state. EverQuest's clips for sitting, crouching and kneeling only show the way down, so they stop
    /// on their last pose. A model whose clip for it ends where it starts, such as someone who sits and breathes, repeats it.
    /// </summary>
    internal static bool Repeats(AnimationPlayer player, string clip, AvatarAnimState state)
        => IsLoopingState(state) && !(state is AvatarAnimState.Sit or AvatarAnimState.Crouch or AvatarAnimState.Kneel && EndsElsewhere(player.GetAnimation(clip)));

    private static bool EndsElsewhere(Animation clip)
    {
        for (int t = 0; t < clip.GetTrackCount(); t++)
            if (clip.TrackGetType(t) == Animation.TrackType.Rotation3D && clip.TrackGetKeyCount(t) > 1
                && clip.RotationTrackInterpolate(t, 0).Normalized().AngleTo(clip.RotationTrackInterpolate(t, clip.Length).Normalized()) > Mathf.Pi / 6)
                return true;
        return false;
    }

    public static bool IsOneShotState(AvatarAnimState state) => state is
        AvatarAnimState.Attack or AvatarAnimState.Ranged or AvatarAnimState.Damage or AvatarAnimState.Death or
        AvatarAnimState.Cheer or AvatarAnimState.Wave or AvatarAnimState.Dance or AvatarAnimState.Salute or
        AvatarAnimState.Bow or AvatarAnimState.Point or AvatarAnimState.Laugh or AvatarAnimState.Cry or
        AvatarAnimState.Yawn or AvatarAnimState.Jump or >= AvatarAnimState.Rude and <= AvatarAnimState.TapFoot;

    public static AvatarAnimState ToAvatarState(MobClipKind kind) => (AvatarAnimState)(int)kind;

    public static string? PickClip(AnimationPlayer player, MobClipKind kind, out double length)
        => PickClip(player, ToAvatarState(kind), out length);

    public static string? PickClip(AnimationPlayer player, AvatarAnimState state, out double length)
    {
        length = 0;
        string[] available = player.GetAnimationList();
        if (available.Length == 0) return null;
        // Ignore zero-length clips: the mod's picker treats duration <= 1e-4 as unusable. The seat in the saddle is a single pose.
        string[] usable = available.Where(n => state == AvatarAnimState.Ride || (player.GetAnimation(n)?.Length ?? 0.0) > 1e-4).ToArray();
        if (usable.Length == 0) return null;
        string? chosen = ChooseClip(usable, state);
        if (chosen == null) return null;
        Animation? anim = player.GetAnimation(chosen);
        length = anim?.Length ?? 0.0;
        return chosen;
    }

    private static string? ChooseClip(IEnumerable<string> names, AvatarAnimState state)
    {
        var list = names.Where(n => !string.IsNullOrWhiteSpace(n)).ToList();
        if (list.Count == 0) return null;
        string[] codes = CodesFor(state);
        string[] hints = HintsFor(state);

        string? code = FirstCode(list, codes);
        if (code != null) return code;

        string? hint = FirstHint(list, hints);
        if (hint != null) return hint;

        // Locomotion fallback: any l## clip that is not a special movement (jump/fall/climb/swim/crouch) may serve as walk/run.
        if (state is AvatarAnimState.Walk or AvatarAnimState.Run)
        {
            foreach (string name in list)
            {
                string lower = name.ToLowerInvariant();
                if (lower.Length >= 3 && lower[0] == 'l' && char.IsDigit(lower[1]) && char.IsDigit(lower[2]))
                {
                    string prefix = lower[..3];
                    if (prefix is "l03" or "l04" or "l05" or "l07" or "l08" or "l09") continue;
                    if (state == AvatarAnimState.Run && prefix == "l01") continue;
                    if (state == AvatarAnimState.Walk && prefix == "l02") continue;
                    return name;
                }
            }
        }

        // Idle always has a usable clip when the model has any animation at all.
        if (state == AvatarAnimState.Idle) return list[0];
        return null;
    }

    private static string? FirstCode(List<string> names, string[] codes)
    {
        foreach (string code in codes)
            foreach (string name in names)
                if (ContainsCode(name, code))
                    return name;
        return null;
    }

    private static bool ContainsCode(string name, string code)
    {
        int start = 0;
        while (start <= name.Length - code.Length)
        {
            int index = name.IndexOf(code, start, StringComparison.OrdinalIgnoreCase);
            if (index < 0) return false;
            bool leftOk = index == 0 || !char.IsLetterOrDigit(name[index - 1]);
            int end = index + code.Length;
            bool rightOk = end >= name.Length || !char.IsLetterOrDigit(name[end]);
            if (leftOk && rightOk) return true;
            start = index + 1;
        }
        return false;
    }

    private static string? FirstHint(List<string> names, string[] hints)
    {
        foreach (string hint in hints)
            foreach (string name in names)
                if (name.Equals(hint, StringComparison.OrdinalIgnoreCase)) return name;
        foreach (string hint in hints)
            foreach (string name in names)
                if (name.Contains(hint, StringComparison.OrdinalIgnoreCase)) return name;
        return null;
    }

    /// <summary>Sets the usual loop mode of every clip, while nobody else shares them yet. A clip that also serves as a loop is one.</summary>
    internal static void ConfigureClips(AnimationPlayer player)
    {
        var loops = new Dictionary<string, bool>();
        foreach (AvatarAnimState state in Enum.GetValues<AvatarAnimState>())
            if (PickClip(player, state, out _) is { } clip) loops[clip] = loops.GetValueOrDefault(clip) || Repeats(player, clip, state);
        foreach (var (clip, loop) in loops) ConfigureClip(player, clip, loop);
    }

    /// <summary>
    /// Many falls end on the pose they start with, held for a tenth of a second, so a repeat would hesitate there.
    /// Shortens that end until it moves as fast as the rest. Only while nobody else shares the clip yet.
    /// </summary>
    private static void EvenLoop(Animation clip)
    {
        const double tick = 1 / 60.0;
        double end = clip.Length;
        var tracks = Enumerable.Range(0, clip.GetTrackCount()).Where(t => clip.TrackGetKeyCount(t) > 0).ToArray();
        var turning = tracks.Where(t => clip.TrackGetType(t) == Animation.TrackType.Rotation3D).ToArray();
        float Turned(double a, double b) => turning.Sum(t => clip.RotationTrackInterpolate(t, a).Normalized().AngleTo(clip.RotationTrackInterpolate(t, b).Normalized()));
        double pace = 0, from = end;
        for (double at = 0; at + tick <= end; at += tick) pace += Turned(at, at + tick) / end;
        while (from > end * .5 && Turned(from - tick, from) < pace * tick * .3) from -= tick;
        if (from == end || pace <= 0) return;
        double keep = Math.Max(.005, Turned(from, end) / pace) / (end - from);
        if (keep >= 1) return;
        foreach (int t in tracks)
            for (int k = 0; k < clip.TrackGetKeyCount(t); k++)
                if (clip.TrackGetKeyTime(t, k) is var time && time > from) clip.TrackSetKeyTime(t, k, from + (time - from) * keep);
        clip.Length = (float)(from + (end - from) * keep);
    }

    /// <summary>
    /// Set a clip's loop mode; returns its length in seconds (0 when missing). All copies of a model share their clips, and a
    /// change makes Godot throw away the running state of every one that plays, even on another thread, where that crashes.
    /// So nothing is written when the mode is right already.
    /// </summary>
    public static double ConfigureClip(AnimationPlayer player, string? clip, bool loop)
    {
        if (clip == null || !player.HasAnimation(clip)) return 0;
        Animation? anim = player.GetAnimation(clip);
        if (anim == null) return 0;
        var mode = loop ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
        if (anim.LoopMode != mode) anim.LoopMode = mode;
        return anim.Length;
    }

    public static string? PickAnimationForPlayer(AnimationPlayer player, string? preferred, out double length)
    {
        length = 0;
        string[] available = player.GetAnimationList();
        if (available.Length == 0) return null;
        string? chosen = null;
        if (!string.IsNullOrEmpty(preferred) && player.HasAnimation(preferred)) chosen = preferred;
        else chosen = ChooseClip(available, AvatarAnimState.Idle);
        if (chosen == null) return null;
        Animation? anim = player.GetAnimation(chosen);
        length = anim?.Length ?? 0.0;
        return chosen;
    }

    public static string? PickAnimationForPlayer(AnimationPlayer player, AvatarAnimState state, out double length)
        => PickClip(player, state, out length);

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
