using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Lays a bard's instrument clip over whatever the AnimationPlayer is doing: always from the chest up,
/// and on the hips and legs too while standing. Godot restores the base pose after drawing.
/// </summary>
public partial class InstrumentPose : SkeletonModifier3D
{
    private const float FadeIn = .2f, FadeOut = .09f, LegFade = .15f;

    private readonly record struct Track(int Index, int Bone, bool Position);
    private readonly record struct Pose(Quaternion Rotation, Vector3 Position);

    private readonly List<Track> _tracks = new();
    private readonly Dictionary<int, Pose> _shown = new(), _previous = new();
    private AnimationPlayer? _player;
    private bool[] _upper = [];
    private Animation? _clip;
    private double _time;
    private float _change = 1f;

    /// <summary>Clip to play, or null to fade out.</summary>
    public string? Clip { get; private set; }
    /// <summary>Whether the legs join in, as they do while standing.</summary>
    public bool FullBody { get; set; }
    /// <summary>A swing or emote needs the arms. The song keeps its place meanwhile.</summary>
    public bool Suppressed { get; set; }
    public float UpperWeight { get; private set; }
    public float LegWeight { get; private set; }

    /// <summary>Returns false when the rig has no chest bone to split at.</summary>
    public bool Setup(AnimationPlayer player, Skeleton3D rig)
    {
        int chest = rig.FindBone("ch");
        if (chest < 0) return false;
        _player = player;
        _upper = new bool[rig.GetBoneCount()];
        for (int i = 0; i < _upper.Length; i++)
            for (int bone = i; bone >= 0 && !_upper[i]; bone = rig.GetBoneParent(bone))
                _upper[i] = bone == chest;
        return true;
    }

    public bool IsUpper(int bone) => _upper[bone];

    public void Play(string? clip)
    {
        if (clip == Clip) return;
        Clip = clip;
        if (clip == null || _player?.GetAnimation(clip) is not { } anim || anim == _clip) return;
        _previous.Clear();
        if (UpperWeight > 0f)
            foreach (var (bone, pose) in _shown) _previous[bone] = pose;
        _change = _previous.Count > 0 ? 0f : 1f;
        _shown.Clear();
        _tracks.Clear();
        _clip = anim;
        _time = 0;
        var rig = GetSkeleton();
        for (int i = 0; i < anim.GetTrackCount(); i++)
        {
            var type = anim.TrackGetType(i);
            if (type is not (Animation.TrackType.Rotation3D or Animation.TrackType.Position3D)) continue;
            var path = anim.TrackGetPath(i);
            if (!anim.TrackIsEnabled(i) || anim.TrackGetKeyCount(i) == 0 || path.GetSubNameCount() != 1) continue;
            int bone = rig.FindBone(path.GetSubName(0));
            if (bone >= 0) _tracks.Add(new Track(i, bone, type == Animation.TrackType.Position3D));
        }
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        bool playing = Clip != null && !Suppressed;
        UpperWeight = Mathf.MoveToward(UpperWeight, playing ? 1f : 0f, dt / (playing ? FadeIn : FadeOut));
        LegWeight = Mathf.MoveToward(LegWeight, FullBody ? 1f : 0f, dt / LegFade);
        _change = Mathf.MoveToward(_change, 1f, dt / FadeIn);
        if (_clip != null) _time = (_time + delta) % Math.Max(.01, _clip.Length);
    }

    public override void _ProcessModificationWithDelta(double delta)
    {
        if (UpperWeight <= 0f || _clip == null || GetSkeleton() is not { } rig) return;
        foreach (var track in _tracks)
        {
            var pose = _shown.GetValueOrDefault(track.Bone, new Pose(rig.GetBonePoseRotation(track.Bone).Normalized(), rig.GetBonePosePosition(track.Bone)));
            _shown[track.Bone] = track.Position
                ? pose with { Position = _clip.PositionTrackInterpolate(track.Index, _time) }
                : pose with { Rotation = _clip.RotationTrackInterpolate(track.Index, _time).Normalized() };
        }
        float upper = Mathf.SmoothStep(0f, 1f, UpperWeight), legs = upper * Mathf.SmoothStep(0f, 1f, LegWeight);
        float change = Mathf.SmoothStep(0f, 1f, _change);
        foreach (var (bone, clip) in _shown)
        {
            float weight = _upper[bone] ? upper : legs;
            if (weight <= 0f) continue;
            var goal = clip;
            if (change < 1f && _previous.TryGetValue(bone, out var old))
                goal = new Pose(old.Rotation.Slerp(clip.Rotation, change).Normalized(), old.Position.Lerp(clip.Position, change));
            rig.SetBonePoseRotation(bone, rig.GetBonePoseRotation(bone).Normalized().Slerp(goal.Rotation, weight));
            rig.SetBonePosePosition(bone, rig.GetBonePosePosition(bone).Lerp(goal.Position, weight));
        }
    }
}
