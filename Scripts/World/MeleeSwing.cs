using Godot;

namespace CampCheck.World;

// Runs after the animation mixer. Godot restores the base pose after drawing.
public partial class MeleeSwing : SkeletonModifier3D
{
    public const float Duration = .65f;
    public float Phase;
    public int Shoulder, Elbow, Hand;
    public int Poses { get; private set; }

    public override void _ProcessModificationWithDelta(double delta)
    {
        var rig = GetSkeleton();
        if (rig == null || Phase <= 0 || Phase >= 1) return;
        float pull = Mathf.Sin(Mathf.Pi * Mathf.Clamp(Phase / .45f, 0, 1));
        float strike = Mathf.SmoothStep(.24f, .53f, Phase) * (1f - Mathf.SmoothStep(.58f, 1f, Phase));
        float weight = Mathf.Max(pull, strike);
        Vector3 windup = new(-.35f, .35f, .9f);
        Vector3 reach = new(1f, -.12f, -.15f);
        Aim(rig, Shoulder, Elbow, windup.Lerp(reach, strike), weight);
        if (Hand >= 0) Aim(rig, Elbow, Hand, Vector3.Up.Lerp(reach, strike), weight);
        Poses++;
    }

    private static void Aim(Skeleton3D rig, int bone, int child, Vector3 goal, float weight)
    {
        var pose = rig.GetBoneGlobalPose(bone);
        var current = rig.GetBoneGlobalPose(child).Origin - pose.Origin;
        if (current.LengthSquared() < .00001f) return;
        var rotation = new Quaternion(current.Normalized(), goal.Normalized());
        pose.Basis = new Basis(Quaternion.Identity.Slerp(rotation, weight)) * pose.Basis;
        rig.SetBoneGlobalPose(bone, pose);
    }
}
