using CampCheck.Game.Characters;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Portraits of every face a race and gender can have, taken of the same model that will walk in the world.
/// Each face is drawn once by its own small camera and kept as a picture on disk.
/// </summary>
internal sealed partial class FaceGallery : Node
{
    private const int Pixels = 256;
    // Goes up when the pictures would come out differently.
    private const int Version = 2;

    private readonly string _assetsRoot;
    private readonly List<SubViewport> _views = new();
    private World3D? _studio;
    private readonly Dictionary<(RaceId, GenderId), Texture2D[]> _done = new();
    private readonly SemaphoreSlim _drawing = new(1, 1);
    private bool _gone;
    /// <summary>Nobody needs the portraits any more. When the game closes, it waits until nothing loads.</summary>
    private bool Ended => _gone || EngineWork.Closing.IsCancellationRequested;

    internal FaceGallery(string assetsRoot)
    {
        Name = "FaceGallery";
        _assetsRoot = assetsRoot;
    }

    /// <summary>The portraits in the order of the faces if they are there already, or null.</summary>
    internal Texture2D[]? Ready(RaceId race, GenderId gender) => _done.GetValueOrDefault((race, gender));

    /// <summary>The portraits in the order of the faces, or null when there is no model.</summary>
    internal async Task<Texture2D[]?> TakeAsync(RaceId race, GenderId gender)
    {
        if (Ready(race, gender) is { } known) return known;
        await _drawing.WaitAsync();
        try
        {
            if (Ended) return null;
            if (Ready(race, gender) is { } made) return made;
            string code = ClassicCharacterData.GetRace(race).ModelCode(gender);
            var faces = CharacterCreationRules.GetFaces(race, gender);
            if (EqRaceModels.Resolve(_assetsRoot, code, _ => { }) is not { } info || !File.Exists(info.ModelPath)) return null;
            var model = new FileInfo(info.ModelPath);
            string folder = ProjectSettings.GlobalizePath("user://faces");
            string[] files = faces.Select(f => Path.Combine(folder, $"v{Version}{WorldTextures.Look}_{code}_{model.Length}_{model.LastWriteTimeUtc.Ticks}_{f}.png")).ToArray();
            var pictures = await EngineWork.Run(() => files.All(File.Exists) ? Array.ConvertAll(files, Read) : null);
            if (pictures == null || pictures.Contains(null)) pictures = await DrawAsync(info.ModelPath, code, faces, files);
            if (pictures == null || Ended) return null;
            return _done[(race, gender)] = pictures!;
        }
        finally { _drawing.Release(); }
    }

    private bool _all;

    /// <summary>Gets everyone's portraits ready, one race after the other.</summary>
    internal async Task TakeAllAsync()
    {
        if (_all) return;
        _all = true;
        foreach (var gender in CharacterCreationRules.GetGenders())
            foreach (var race in CharacterCreationRules.GetAvailableRaces())
            {
                if (Ended) return;
                try { await TakeAsync(race, gender); }
                catch (Exception ex) { GD.PushWarning($"EverQuest: no portraits of {race}: {ex.Message}"); }
            }
    }

    private static Texture2D? Read(string file)
    {
        var image = new Image();
        return image.Load(file) == Error.Ok ? Texture(image) : null;
    }

    private static Node3D Finished(Node3D model)
    {
        WorldTextures.Finish(model);
        return model;
    }

    private static Texture2D Texture(Image image)
    {
        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }

    private async Task<Texture2D[]?> DrawAsync(string path, string code, IReadOnlyList<int> faces, string[] files)
    {
        // Without a display nothing is drawn.
        if (DisplayServer.GetName() == "headless") return null;
        if (_studio == null) Build();
        if (_views.Count == 0) AddView();
        var pictures = new Texture2D[faces.Count];
        Aabb head = default;
        Node3D? model = null;
        var looks = new List<(BaseMaterial3D Material, string File)>();
        for (int i = 0; i < faces.Count; i++)
        {
            int face = faces[i];
            // The faces share their shape and differ in a few pictures. Reading the model for each of them takes much longer.
            var swapped = model == null ? null : await EngineWork.Run(() => Swap(looks, code, face));
            if (swapped != null && !Ended)
                for (int m = 0; m < looks.Count; m++) looks[m].Material.AlbedoTexture = swapped[m];
            bool fresh = swapped == null;
            if (fresh)
            {
                model?.Free();
                model = await EngineWork.Run(() => EqGltfLoader.LoadScene(path, face, code, _ => { }, out string _, animations: ["p01"], follow: false) is { } made ? Finished(made) : null);
                if (Ended) model?.Free();
            }
            if (model == null || Ended) return null;
            var view = _views[0];
            if (fresh)
            {
                looks = WorldTextures.Materials(model).Where(m => EqGltfLoader.EqFaceSwapName(Path.GetFileName(m.File), code, face) != "").DistinctBy(m => m.Material.GetInstanceId()).ToList();
                view.AddChild(model);
            }
            foreach (var player in NearMobTemplate.FindAll<AnimationPlayer>(model))
                if (player.GetAnimationList().FirstOrDefault(n => n != "RESET") is { } pose)
                {
                    player.Play(pose);
                    player.Seek(0, true);
                    player.Pause();
                }
            // They all have the same shape.
            if (i == 0) head = Head(model);
            var middle = head.GetCenter();
            float size = Math.Max(head.Size.Y, head.Size.Z);
            var camera = view.GetCamera3D();
            // The models look along +X. A little from the side shows the shape of the face.
            camera.LookAtFromPosition(middle + new Vector3(1f, .06f, .34f).Normalized() * size * 3.6f, middle, Vector3.Up);
            (camera.Near, camera.Far) = (size * .5f, size * 20f);
            view.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
            for (int f = 0; f < 2; f++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            if (Ended) return null;
            var image = view.GetTexture().GetImage();
            string file = files[i];
            pictures[i] = await EngineWork.Run(() =>
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                image.SavePng(file);
                return Texture(image);
            });
        }
        model?.QueueFree();
        return pictures;
    }

    /// <summary>The pictures of another face for the same model, or null when one of them does not lie beside the others.</summary>
    private static Texture2D[]? Swap(List<(BaseMaterial3D Material, string File)> looks, string code, int face)
    {
        var files = looks.Select(l => Path.Combine(Path.GetDirectoryName(l.File)!, EqGltfLoader.EqFaceSwapName(Path.GetFileName(l.File), code, face))).ToArray();
        if (files.Length == 0 || !files.All(File.Exists)) return null;
        var pictures = new Texture2D?[files.Length];
        Parallel.For(0, files.Length, i => pictures[i] = WorldTextures.Portrait(files[i]));
        return pictures.Contains(null) ? null : pictures!;
    }

    private void Build()
    {
        _studio = new World3D
        {
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("171a22"),
                AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = new Color("b9c0d6"), AmbientLightEnergy = .75f,
                TonemapMode = Godot.Environment.ToneMapper.Filmic,
            },
        };
    }

    private void AddView()
    {
        var view = new SubViewport
        {
            Size = new Vector2I(Pixels, Pixels), World3D = _studio, Msaa3D = Viewport.Msaa.Msaa4X,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled,
        };
        AddChild(view);
        view.AddChild(new Camera3D { Fov = 24f, Current = true });
        if (_views.Count == 0)
            view.AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-28f, 62f, 0f), LightColor = new Color(1f, .93f, .82f), LightEnergy = 1.25f });
        _views.Add(view);
    }

    /// <summary>The space the face takes up as the model stands, which is not where the head is in the file.</summary>
    internal static Aabb Head(Node3D model)
    {
        Aabb? space = null;
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(model))
        {
            if (mesh.Mesh == null) continue;
            var skeleton = mesh.Skin != null ? mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton) : null;
            for (int s = 0; s < mesh.Mesh.GetSurfaceCount(); s++)
            {
                if (mesh.GetActiveMaterial(s) is not { } material || !material.HasMeta("body_image")
                    || !EqGltfLoader.IsHeadTexture(Path.GetFileName(material.GetMeta("body_image").AsString()))) continue;
                var arrays = mesh.Mesh.SurfaceGetArrays(s);
                var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                int[] bones = arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();
                float[] weights = arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
                int each = points.Length > 0 ? bones.Length / points.Length : 0;
                for (int i = 0; i < points.Length; i++)
                {
                    var at = points[i];
                    if (skeleton != null && each > 0)
                    {
                        // Every point of these models hangs on one bone.
                        int best = Enumerable.Range(i * each, each).MaxBy(k => weights[k]), bind = bones[best];
                        string name = mesh.Skin!.GetBindName(bind);
                        int bone = name.Length > 0 ? skeleton.FindBone(name) : mesh.Skin.GetBindBone(bind);
                        at = skeleton.GlobalTransform * (skeleton.GetBoneGlobalPose(bone) * mesh.Skin.GetBindPose(bind) * at);
                    }
                    else at = mesh.GlobalTransform * at;
                    space = space is { } known ? known.Expand(at) : new Aabb(at, Vector3.Zero);
                }
            }
        }
        return space ?? new Aabb(new Vector3(-.5f, 5f, -.5f), Vector3.One);
    }

    public override void _ExitTree() => _gone = true;
}
