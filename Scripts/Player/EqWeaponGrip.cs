using Godot;
using CampCheck.World;

namespace CampCheck.Player;

/// <summary>Calibrate against the idle hand without seeking or pausing the live animation.</summary>
internal static class EqWeaponGrip
{
    public static Basis LocalBasis(Node root, Skeleton3D skeleton, int socket, Basis alignment)
    {
        // The bind pose can have the wrist turned sideways relative to the standing pose.
        var rotations = new Dictionary<int, Basis>();
        foreach (var player in NearMobTemplate.FindAll<AnimationPlayer>(root))
        {
            var idle = NearMobTemplate.PickClip(player, AvatarAnimState.Idle, out _);
            if (idle == null || player.GetAnimation(idle) is not {} clip) continue;
            for (int i = 0; i < clip.GetTrackCount(); i++)
            {
                if (clip.TrackGetType(i) != Animation.TrackType.Rotation3D ||
                    !clip.TrackIsEnabled(i) || clip.TrackGetKeyCount(i) == 0) continue;
                var path = clip.TrackGetPath(i);
                if (path.GetSubNameCount() != 1) continue;
                int bone = skeleton.FindBone(path.GetSubName(0));
                if (bone >= 0) rotations[bone] = new Basis(clip.RotationTrackInterpolate(i, 0));
            }
            if (rotations.Count > 0) break;
        }
        var rest = Basis.Identity;
        for (int bone = socket; bone >= 0; bone = skeleton.GetBoneParent(bone))
            rest = rotations.GetValueOrDefault(bone, skeleton.GetBoneRest(bone).Basis) * rest;
        for (Node? node = skeleton; node != null && node != root; node = node.GetParent())
            if (node is Node3D part) rest = part.Basis * rest;
        return rest.Orthonormalized().Inverse() * alignment;
    }
}
