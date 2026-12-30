using Godot;

namespace CampCheck.World;

/// <summary>
/// Kerafyrm's shadow in place of the player's own. His body is drawn from above into a small picture, with wings that beat in step with the
/// player, and prism_shadow.gdshader lays that picture over the ground from the feet away from the sun.
/// </summary>
internal sealed partial class PrismShadow : Node3D
{
    /// <summary>The picture covers so many of the model's feet, and so many metres on the ground.</summary>
    private const float Covers = 54f, Wide = 9.0f, Long = 6.6f;
    /// <summary>He falls on ground so far above and below the feet, together.</summary>
    private const float High = 4f;
    private const int Spine = 20;
    private SubViewport _view = null!;
    private MeshInstance3D _ground = null!;
    private ShaderMaterial _look = null!;
    private Skeleton3D _bones = null!;
    private readonly Dictionary<int, (Quaternion Parent, Quaternion Own)> _rest = new();
    private float _beat, _pace;

    /// <summary>His body, read from the files of the Quarm client on any thread, or null without them.</summary>
    internal static Node3D? Body(string assetsRoot)
    {
        string file = System.IO.Path.Combine(assetsRoot, "world", "pri", "Characters", "pri.gltf");
        return System.IO.File.Exists(file) ? EqGltfLoader.LoadScene(file, 0, null, null, out _) : null;
    }

    internal static PrismShadow? Of(Node3D body)
    {
        if (NearMobTemplate.FindFirst<Skeleton3D>(body) is not { } bones) { body.Free(); return null; }
        var made = new PrismShadow { Name = "PrismShadow", _bones = bones };
        made._view = new SubViewport
        {
            Name = "Shape", Size = new Vector2I(512, 512), OwnWorld3D = true, Disable3D = false, Msaa3D = Viewport.Msaa.Msaa4X,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, PositionalShadowAtlasSize = 0,
        };
        var white = new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, AlbedoColor = Colors.White, CullMode = BaseMaterial3D.CullModeEnum.Disabled };
        foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(body))
        {
            (part.MaterialOverride, part.ExtraCullMargin) = (white, 100);
            // His pictures are not needed, and this body is nobody else's.
            if (part.Mesh is ArrayMesh own) for (int i = 0; i < own.GetSurfaceCount(); i++) own.SurfaceSetMaterial(i, null);
        }
        made._view.AddChild(body);
        made._view.AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.Black, TonemapMode = Godot.Environment.ToneMapper.Linear } });
        // From above, with the way he looks at the top of the picture.
        made._view.AddChild(new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = Covers, Position = new Vector3(-5.5f, 60, 0), Basis = new Basis(Vector3.Back, Vector3.Right, Vector3.Up), Near = 1, Far = 200, Current = true });
        made.AddChild(made._view);
        made._look = FireVolumes.Material("prism_shadow");
        made._look.SetShaderParameter("shape", made._view.GetTexture());
        made._ground = new MeshInstance3D { Name = "Ground", Mesh = new BoxMesh { Size = Vector3.One, Material = made._look }, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, SortingOffset = -20 };
        made.AddChild(made._ground);
        foreach (int bone in Enumerable.Range(0, bones.GetBoneCount())) made._rest[bone] = (Quaternion.Identity, bones.GetBonePose(bone).Basis.GetRotationQuaternion());
        return made;
    }

    /// <summary>His picture is only drawn while the shadow is seen.</summary>
    internal void Watch(bool seen)
    {
        if (Visible == seen && _view.RenderTargetUpdateMode == (seen ? SubViewport.UpdateMode.Always : SubViewport.UpdateMode.Disabled)) return;
        Visible = seen;
        _view.RenderTargetUpdateMode = seen ? SubViewport.UpdateMode.Always : SubViewport.UpdateMode.Disabled;
    }

    /// <param name="size">1 for a person of 1.8 m.</param>
    /// <param name="away">Where shadows fall, level.</param>
    /// <param name="speed">Of the player, in metres a second.</param>
    /// <param name="light">1 in the sun, 0 where there is none.</param>
    /// <param name="turning">To the right, in radians a second.</param>
    internal void Move(float seconds, Vector3 away, float speed, float turning, float amount, float light = 1, float size = 1)
    {
        // Under the moon and by lamplight he is fainter, and the colors around him are what is left to see.
        _look.SetShaderParameter("dark", Mathf.Lerp(.42f, .62f, light));
        _look.SetShaderParameter("fringe", Mathf.Lerp(.07f, .30f, light));
        _look.SetShaderParameter("amount", amount);
        _look.SetShaderParameter("feet", GlobalPosition);
        _pace = Mathf.Lerp(_pace, Math.Clamp(speed / 5f, 0f, 1.4f), 1f - MathF.Exp(-seconds * 4f));
        _beat += seconds * Mathf.Lerp(1.5f, 7.2f, Math.Min(_pace, 1f));
        // The feet stand under his hips. The box lies with -Z away from the sun.
        var ahead = away.Normalized();
        _ground.Basis = Basis.LookingAt(ahead, Vector3.Up) * Basis.FromScale(new Vector3(Wide * size, High, Long * size));
        _ground.Position = ahead * Long * size * .30f;
        float swing = Mathf.Lerp(.10f, .52f, Math.Min(_pace, 1f));
        foreach (string side in new[] { "l", "r" })
        {
            float hand = side == "l" ? 1f : -1f;
            float up = MathF.Sin(_beat) * swing + .22f, tip = MathF.Sin(_beat - 1.0f) * swing * .9f;
            float back = Mathf.Lerp(.10f, .26f, Math.Min(_pace, 1f)) + .10f * MathF.Sin(_beat - .6f) * _pace;
            Turn("wi1" + side, new Vector3(hand, 0, 0), up);
            Turn("wi2" + side, new Vector3(hand, 0, 0), tip * .8f, back * hand);
        }
        for (int i = 1; i <= Spine; i++)
            Turn($"ne{i:00}", new Vector3(0, 0, 0), 0, (.035f * MathF.Sin(_beat * .5f - i * .32f) - turning * .022f));
        for (int i = 1; i <= 17; i++)
            Turn($"ta{i:00}", Vector3.Zero, 0, .07f * MathF.Sin(_beat * .5f + 1.2f - i * .42f) + turning * .03f);
        // His neck stands upright in the model. From above only a dot would be left of it, so it is laid forward.
        Turn("ne01", Vector3.Zero, 0, 0, -.55f);
        Turn("ne06", Vector3.Zero, 0, 0, -.45f);
        Turn("he", Vector3.Zero, 0, 0, .35f);
    }

    /// <summary>Turns a bone out of its rest: around the length of the body, around the upright and around the wings, all in the model's own axes.</summary>
    private void Turn(string name, Vector3 along, float roll, float yaw = 0, float pitch = 0)
    {
        int bone = _bones.FindBone(name);
        if (bone < 0) return;
        var above = Quaternion.Identity;
        for (int p = _bones.GetBoneParent(bone); p >= 0; p = _bones.GetBoneParent(p)) above = _rest[p].Own * above;
        var turn = new Quaternion(Vector3.Up, yaw) * new Quaternion(Vector3.Back, pitch);
        if (roll != 0) turn = new Quaternion(along, roll) * turn;
        _bones.SetBonePoseRotation(bone, (above.Inverse() * turn * above * _rest[bone].Own).Normalized());
    }
}
