using CampCheck.Game.Characters;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Portraits of every face a race and gender can have, taken of the same model that will walk in the world.
/// Each face is drawn once by its own small camera.
/// </summary>
internal sealed partial class FaceGallery : Node
{
    private const int Pixels = 320;
    // Far enough apart that nobody stands in another one's picture.
    private const float Apart = 40f;

    private readonly string _assetsRoot;
    private readonly List<SubViewport> _views = new();
    private readonly List<Node3D> _models = new();
    private World3D? _studio;
    private (RaceId, GenderId)? _shown;
    private int _version;

    internal FaceGallery(string assetsRoot)
    {
        Name = "FaceGallery";
        _assetsRoot = assetsRoot;
    }

    /// <summary>The portraits in the order of the faces, or null when this was overtaken by another race or has no model.</summary>
    internal async Task<Texture2D[]?> TakeAsync(RaceId race, GenderId gender)
    {
        int version = ++_version;
        var faces = CharacterCreationRules.GetFaces(race, gender);
        if (_shown == (race, gender)) return Pictures(faces.Count);
        string code = ClassicCharacterData.GetRace(race).ModelCode(gender);
        if (EqRaceModels.Resolve(_assetsRoot, code, _ => { }) is not { } info || !File.Exists(info.ModelPath)) return null;
        var models = await EngineWork.Run(() =>
        {
            var loaded = new Node3D?[faces.Count];
            Parallel.For(0, faces.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
            {
                if (version == _version) loaded[i] = EqGltfLoader.LoadScene(info.ModelPath, faces[i], code, _ => { }, out string _, animations: ["p01"]);
            });
            return loaded;
        });
        if (version != _version || !IsInsideTree() || models.Any(m => m == null))
        {
            foreach (var model in models) model?.Free();
            return null;
        }
        foreach (var old in _models) old.QueueFree();
        _models.Clear();
        _shown = null;
        if (_studio == null) Build();
        while (_views.Count < faces.Count) AddView();
        Aabb head = default;
        for (int i = 0; i < models.Length; i++)
        {
            var model = models[i]!;
            _views[i].AddChild(model);
            _models.Add(model);
            model.Position = new Vector3(i * Apart, 0f, 0f);
            foreach (var player in NearMobTemplate.FindAll<AnimationPlayer>(model))
                if (player.GetAnimationList().FirstOrDefault(n => n != "RESET") is { } pose)
                {
                    player.Play(pose);
                    player.Seek(0, true);
                    player.Pause();
                }
            // They all have the same shape.
            if (i == 0) head = Head(model);
            var middle = head.GetCenter() + new Vector3(i * Apart, 0f, 0f);
            float size = Math.Max(head.Size.Y, head.Size.Z);
            var camera = _views[i].GetCamera3D();
            // The models look along +X. A little from the side shows the shape of the face.
            var from = middle + new Vector3(1f, .06f, .34f).Normalized() * size * 3.6f;
            camera.LookAtFromPosition(from, middle, Vector3.Up);
            (camera.Near, camera.Far) = (size * .5f, size * 20f);
            _views[i].RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
        }
        for (int i = 0; i < 2; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        if (version != _version || !IsInstanceValid(this)) return null;
        _shown = (race, gender);
        return Pictures(faces.Count);
    }

    private Texture2D[] Pictures(int count) => _views.Take(count).Select(v => (Texture2D)v.GetTexture()).ToArray();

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
    private static Aabb Head(Node3D model)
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

    public override void _ExitTree() => _version++;
}
