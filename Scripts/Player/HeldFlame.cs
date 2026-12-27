using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>The volumetric fire on a held torch. It follows the torch but always burns straight up.</summary>
public partial class HeldFlame : MultiMeshInstance3D
{
    /// <summary>Half width and height, in the torch's own units.</summary>
    public Vector2 Size { get; init; }
    /// <summary>The flame lies along the blade (+X of the item) and turns with it, instead of burning straight up.</summary>
    public bool AlongBlade { get; init; }
    private Skeleton3D? _skeleton;

    public override void _Ready()
    {
        Multimesh = FireVolumes.Single();
        CastShadow = ShadowCastingSetting.Off;
        if (AlongBlade)
        {
            Basis = new Basis(Vector3.Forward, MathF.PI / 2) * Basis.FromScale(new Vector3(Size.X, Size.Y, Size.X));
            SetProcess(false);
            return;
        }
        // The character sheet draws on a clear background, where there is nothing to bend.
        if (GetViewport().TransparentBg) { Rise(); return; }
        var air = FireVolumes.HotAir();
        air.SetShaderParameter("rooted", 0f);
        AddChild(new MeshInstance3D { Name = "Heat", Mesh = FireVolumes.UnitBox(air), Transform = FireVolumes.OverFlame, CastShadow = ShadowCastingSetting.Off });
        // The hand moves when the skeleton does, which is after _Process.
        for (Node? node = GetParent(); node != null; node = node.GetParent())
            if (node is Skeleton3D skeleton) { _skeleton = skeleton; skeleton.SkeletonUpdated += Rise; break; }
        Rise();
    }

    public override void _ExitTree()
    {
        if (_skeleton != null && IsInstanceValid(_skeleton)) _skeleton.SkeletonUpdated -= Rise;
        _skeleton = null;
    }

    // The body can turn without a new pose.
    public override void _Process(double delta) => Rise();

    private void Rise()
    {
        if (!IsInsideTree() || GetParent() is not Node3D torch) return;
        float scale = torch.GlobalBasis.Scale.X;
        GlobalBasis = Basis.FromScale(new Vector3(Size.X, Size.Y, Size.X) * scale);
    }
}
