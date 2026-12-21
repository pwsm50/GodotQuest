using Godot;

namespace CampCheck.Player;

/// <summary>
/// Keeps a weapon's blade direction fixed in character-root space while its grip position follows the
/// animated hand bone. Hand-bone rotations (idle/attack/death) no longer spin the blade sideways.
/// </summary>
public partial class EqWeaponGrip : Node3D
{
    public Node3D? AlignmentRoot { get; set; }
    public Basis LocalAlignment { get; set; } = Basis.Identity;

    public override void _Process(double delta)
    {
        if (AlignmentRoot == null || !IsInstanceValid(AlignmentRoot)) return;
        // Keep the character root's rotation and scale (the model root carries the race height
        // scale), and apply the blade alignment in the root's local model space.
        Transform3D root = AlignmentRoot.IsInsideTree() ? AlignmentRoot.GlobalTransform : AlignmentRoot.Transform;
        GlobalTransform = new Transform3D(root.Basis * LocalAlignment, GlobalPosition);
    }
}
