using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The horse or drogmor under a rider. Its origin is on the ground below it, and it looks along +X as every model does.
/// See docs/reference/mounts.md.
/// </summary>
internal sealed partial class MountBody : Node3D
{
    /// <summary>EverQuest sets the rider's hips on this bone of the animal.</summary>
    private const string SaddleBone = "rider";
    // The Vah Shir have two.
    private static readonly string[] Hips = ["pe", "pe1"];

    private readonly Node3D _model = new() { Name = "Model" };
    private readonly List<(AnimationPlayer Player, Dictionary<AvatarAnimState, string> Clips)> _players = new();
    private readonly Skeleton3D? _rig;
    private AvatarAnimState _state = (AvatarAnimState)(-1);
    private float _rate = 1f, _still;

    internal AvatarAnimState State => _state;

    internal MountBody(NearMobTemplate look, float heightFeet)
    {
        Name = "Mount";
        AddChild(_model);
        string code = Path.GetFileNameWithoutExtension(look.SourcePath).ToLowerInvariant();
        float scale = EqModelSizes.Scale(code, heightFeet);
        var body = look.Copy();
        _model.AddChild(body);
        _model.Scale = Vector3.One * scale;
        _rig = NearMobTemplate.FindFirst<Skeleton3D>(body);
        look.FitStandingPose(_model, sole => _model.Position = Vector3.Down * sole * scale);
        foreach (var player in NearMobTemplate.FindAll<AnimationPlayer>(body))
        {
            var clips = new Dictionary<AvatarAnimState, string>();
            foreach (var state in new[] { AvatarAnimState.Idle, AvatarAnimState.Walk, AvatarAnimState.Run })
                if (NearMobTemplate.PickClip(player, state, out _) is { } clip) clips[state] = clip;
            player.Deterministic = true;
            _players.Add((player, clips));
        }
        Move(0f, 1f);
    }

    /// <summary>Stands still in its pose while its rider is too far away to be animated.</summary>
    internal void Rest(bool still)
    {
        foreach (var (player, _) in _players) player.Active = !still;
    }

    /// <summary>How high above the ground the rider sits now.</summary>
    internal float SeatHeight => _model.Position.Y + Reach(_rig, _model, SaddleBone).Y;

    /// <summary>Walks or gallops at the speed that the rider really moves with.</summary>
    internal void Move(float speed, float delta)
    {
        // One frame without movement is not a stop.
        _still = speed < .15f ? _still + delta : 0f;
        if (_still is > 0f and < .08f) return;
        var want = speed < .15f ? AvatarAnimState.Idle : speed <= PlayerController.WalkSpeed + .25f ? AvatarAnimState.Walk : AvatarAnimState.Run;
        float natural = want == AvatarAnimState.Walk ? PlayerController.WalkSpeed : PlayerController.RunSpeed;
        // A horse's stride is longer than a person's.
        float rate = want == AvatarAnimState.Idle ? 1f : Mathf.Clamp(speed / natural, .5f, 1.8f);
        if (want == _state && MathF.Abs(rate - _rate) < .05f) return;
        foreach (var (player, clips) in _players)
        {
            if (!clips.TryGetValue(want, out string? clip) && !(want == AvatarAnimState.Walk && clips.TryGetValue(AvatarAnimState.Run, out clip))
                && !(want == AvatarAnimState.Run && clips.TryGetValue(AvatarAnimState.Walk, out clip)) && !clips.TryGetValue(AvatarAnimState.Idle, out clip)) continue;
            NearMobTemplate.ConfigureClip(player, clip!, loop: true);
            player.SpeedScale = rate;
            if (player.CurrentAnimation != clip) player.Play(clip, .2 * rate); // Godot runs the fade at the clip's speed
        }
        (_state, _rate) = (want, rate);
    }

    /// <summary>How far a bone is from the origin of the model that holds it, in the world's meters. Zero without such a bone.</summary>
    private static Vector3 Reach(Skeleton3D? rig, Node3D model, params string[] names)
    {
        if (rig == null || !rig.IsInsideTree()) return Vector3.Zero;
        int bone = names.Select(name => rig.FindBone(name)).FirstOrDefault(found => found >= 0, -1);
        return bone < 0 ? Vector3.Zero : model.Scale * (model.GlobalTransform.AffineInverse() * rig.GlobalTransform * rig.GetBoneGlobalPose(bone).Origin);
    }

    /// <summary>How far the rider's body goes forward (X) and up (Y) from where it stands on the ground, so that its hips are in the saddle.</summary>
    /// <param name="rest">Where the origin of the body is on foot, seen from the point on the ground.</param>
    internal Vector3 Seat(Node3D rider, Vector3 rest)
    {
        var hips = Reach(NearMobTemplate.FindFirst<Skeleton3D>(rider), rider, Hips);
        // An Iksar's sit far ahead of the origin.
        float forward = hips == Vector3.Zero ? 0f : _model.Position.X + Reach(_rig, _model, SaddleBone).X - rest.X - hips.X;
        return new Vector3(forward, SeatHeight - rest.Y - hips.Y, 0f);
    }
}
