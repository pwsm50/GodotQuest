using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// The volumetric fire on a held torch. It follows the torch but always burns straight up. Its measures are exported, because
/// other people hold copies of a model, and Godot copies nothing else.
/// </summary>
public partial class HeldFlame : MultiMeshInstance3D
{
    /// <summary>Half width and height, in the torch's own units.</summary>
    [Export] public Vector2 Size { get; set; }
    /// <summary>The flame lies along the blade (+X of the item) and turns with it, instead of burning straight up.</summary>
    [Export] public bool AlongBlade { get; set; }
    private Skeleton3D? _skeleton;
    private OmniLight3D? _light;
    private float _energy;

    public override void _Ready()
    {
        Multimesh = FireVolumes.Single();
        CastShadow = ShadowCastingSetting.Off;
        if (AlongBlade)
        {
            Basis = new Basis(Vector3.Forward, MathF.PI / 2) * Basis.FromScale(new Vector3(Size.X, Size.Y, Size.X));
            if (!GetViewport().TransparentBg) Shine(.45f);
            else SetProcess(false);
            return;
        }
        // The character sheet draws on a clear background, where there is nothing to bend.
        if (GetViewport().TransparentBg) { Rise(); return; }
        var air = FireVolumes.HotAir();
        air.SetShaderParameter("rooted", 0f);
        Shine(1f);
        AddChild(new MeshInstance3D { Name = "Heat", Mesh = FireVolumes.UnitBox(air), Transform = FireVolumes.OverFlame, CastShadow = ShadowCastingSetting.Off });
        // The hand moves when the skeleton does, which is after _Process.
        for (Node? node = GetParent(); node != null; node = node.GetParent())
            if (node is Skeleton3D skeleton) { _skeleton = skeleton; skeleton.SkeletonUpdated += Rise; break; }
        Rise();
    }

    // After a move to another place in the tree. The first time _Ready does it.
    public override void _EnterTree()
    {
        if (_light != null) LightShadows.Carry(_light, LightShadows.BodyOf(this));
    }

    public override void _ExitTree()
    {
        if (_light != null) LightShadows.PutAway(_light);
        if (_skeleton != null && IsInstanceValid(_skeleton)) _skeleton.SkeletonUpdated -= Rise;
        _skeleton = null;
    }

    /// <summary>Lights what is around the bearer. Its size does not follow the flame's, whose units are the item's own.</summary>
    private void Shine(float much)
    {
        AddChild(_light = FireLights.Make(new Color(1f, .39f, .07f), .4f * much, .6f * much));
        // Clear of the hand and the item. TopLevel, so that the flame's narrow shape does not bend it.
        _light.TopLevel = true;
        _light.Name = "Light";
        LightShadows.Carry(_light, LightShadows.BodyOf(this));
        _energy = FireLights.EnergyOf(.4f, .6f) * much;
    }

    // The body can turn without a new pose.
    public override void _Process(double delta)
    {
        if (!AlongBlade) Rise();
        if (_light == null) return;
        _light.GlobalPosition = GlobalPosition + Vector3.Up * .25f;
        _light.LightEnergy = _energy * FireLights.Strength * FireLights.Flicker(GetInstanceId() % 97);
    }

    private void Rise()
    {
        if (!IsInsideTree() || GetParent() is not Node3D torch) return;
        float scale = torch.GlobalBasis.Scale.X;
        GlobalBasis = Basis.FromScale(new Vector3(Size.X, Size.Y, Size.X) * scale);
    }
}
