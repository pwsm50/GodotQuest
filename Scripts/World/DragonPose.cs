using Godot;

namespace CampCheck.World;

/// <summary>Turns a dragon's neck and tail to the side, on top of whatever movement plays.</summary>
public partial class DragonPose : SkeletonModifier3D
{
    private static readonly string[] NeckBones = ["ne1", "ne2", "ne3", "ne4", "he"];
    private static readonly string[] TailBones = ["ta01", "ta02", "ta03", "ta04", "ta05", "ta06", "ta07", "ta08", "ta09", "ta10"];
    private int[]? _neck, _tail;

    /// <summary>In radians, for the whole length. Positive is to the dragon's left.</summary>
    internal float Neck, Tail;

    public override void _ProcessModificationWithDelta(double delta)
    {
        if (Neck == 0f && Tail == 0f || GetSkeleton() is not { } rig) return;
        _neck ??= NeckBones.Select(b => rig.FindBone(b)).Where(b => b >= 0).ToArray();
        _tail ??= TailBones.Select(b => rig.FindBone(b)).Where(b => b >= 0).ToArray();
        Vector3 up = (rig.GlobalBasis.Orthonormalized().Inverse() * Vector3.Up).Normalized();
        Bend(rig, _neck, Neck, up);
        Bend(rig, _tail, Tail, up);
    }

    private static void Bend(Skeleton3D rig, int[] bones, float angle, Vector3 up)
    {
        if (angle == 0f || bones.Length == 0) return;
        // From the body outward. Each bone carries the ones after it.
        var turn = new Basis(up, angle / bones.Length);
        foreach (int bone in bones)
        {
            var pose = rig.GetBoneGlobalPose(bone);
            pose.Basis = turn * pose.Basis;
            rig.SetBoneGlobalPose(bone, pose);
        }
    }
}
