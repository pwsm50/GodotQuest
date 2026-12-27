using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Lays one clip over whatever the AnimationPlayer is doing: always from the chest up, and on the hips
/// and legs too while standing. Swings, flinches, emotes and bard instruments use it, so the legs can keep
/// walking. Godot restores the base pose after drawing.
/// </summary>
public partial class ClipLayer : SkeletonModifier3D
{
    private const float LegFade = .15f;

    private readonly record struct Track(int Index, int Bone, bool Position);
    private readonly record struct Pose(Quaternion Rotation, Vector3 Position);

    private readonly List<Track> _tracks = new();
    private readonly Dictionary<int, Pose> _shown = new(), _previous = new();
    private AnimationPlayer? _player;
    private bool[] _upper = [];
    private Animation? _clip;
    private float _change = 1f;

    public float FadeIn { get; set; } = .2f;
    public float FadeOut { get; set; } = .09f;
    /// <summary>Repeat the clip, or hold its last frame.</summary>
    public bool Loop { get; set; } = true;
    public float Speed { get; set; } = 1f;
    /// <summary>Clip to play, or null to fade out.</summary>
    public string? Clip { get; private set; }
    public double Time { get; private set; }
    /// <summary>Whether the legs join in, as they do while standing.</summary>
    public bool FullBody { get; set; }
    /// <summary>Something else needs the arms. The clip keeps its place meanwhile.</summary>
    public bool Suppressed { get; set; }
    public float UpperWeight { get; private set; }
    public float LegWeight { get; private set; }

    /// <summary>A layer on this rig, or null when it cannot be split at the chest.</summary>
    public static ClipLayer? Attach(AnimationPlayer player, Skeleton3D rig, string name)
    {
        if (UpperBody(rig) is not { } upper) return null;
        var layer = new ClipLayer { Name = name, _player = player, _upper = upper, Active = false };
        rig.AddChild(layer);
        layer.SetProcess(false);
        return layer;
    }

    /// <summary>
    /// Bones from the chest up, or null for creatures that also walk on their front limbs or have no chest bone.
    /// </summary>
    public static bool[]? UpperBody(Skeleton3D rig)
    {
        int chest = rig.FindBone("ch");
        if (chest < 0) chest = rig.FindBone("chchest");
        if (chest < 0) return null;
        var upper = new bool[rig.GetBoneCount()];
        float hands = float.MaxValue, feet = float.MaxValue;
        for (int i = 0; i < upper.Length; i++)
        {
            for (int bone = i; bone >= 0 && !upper[i]; bone = rig.GetBoneParent(bone))
                upper[i] = bone == chest;
            float height = rig.GetBoneGlobalRest(i).Origin.Y;
            if (upper[i]) hands = Math.Min(hands, height); else feet = Math.Min(feet, height);
        }
        float top = rig.GetBoneGlobalRest(chest).Origin.Y;
        return top > feet && hands > Mathf.Lerp(feet, top, .35f) ? upper : null;
    }

    public bool IsUpper(int bone) => _upper[bone];

    public void Play(string? clip, bool restart = false)
    {
        if (clip == Clip && !restart) return;
        Clip = clip;
        if (clip == null || _player?.GetAnimation(clip) is not { } anim) return;
        if (!Active)
        {
            Active = true;
            SetProcess(true);
            LegWeight = FullBody ? 1f : 0f;
        }
        if (anim == _clip && !restart) return;
        _previous.Clear();
        if (UpperWeight > 0f)
            foreach (var (bone, pose) in _shown) _previous[bone] = pose;
        _change = _previous.Count > 0 ? 0f : 1f;
        _shown.Clear();
        _tracks.Clear();
        _clip = anim;
        Time = 0;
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
        // Clips leave out whatever equals the rest pose.
        for (int bone = 0; bone < _upper.Length; bone++)
        {
            var rest = rig.GetBoneRest(bone);
            _shown[bone] = new Pose(rest.Basis.GetRotationQuaternion(), rest.Origin);
        }
    }

    /// <summary>Drop the clip at once, with no fade.</summary>
    public void Reset()
    {
        Clip = null;
        UpperWeight = 0f;
        Active = false;
        SetProcess(false);
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        bool playing = Clip != null && !Suppressed;
        UpperWeight = Mathf.MoveToward(UpperWeight, playing ? 1f : 0f, dt / (playing ? FadeIn : FadeOut));
        LegWeight = Mathf.MoveToward(LegWeight, FullBody ? 1f : 0f, dt / LegFade);
        _change = Mathf.MoveToward(_change, 1f, dt / FadeIn);
        if (_clip != null)
        {
            Time += delta * Speed;
            Time = Loop ? Time % Math.Max(.01, _clip.Length) : Math.Min(Time, _clip.Length);
        }
        if (Clip == null && UpperWeight <= 0f) Reset();
    }

    public override void _ProcessModificationWithDelta(double delta)
    {
        if (UpperWeight <= 0f || _clip == null || GetSkeleton() is not { } rig) return;
        foreach (var track in _tracks)
        {
            var pose = _shown[track.Bone];
            _shown[track.Bone] = track.Position
                ? pose with { Position = _clip.PositionTrackInterpolate(track.Index, Time) }
                : pose with { Rotation = _clip.RotationTrackInterpolate(track.Index, Time).Normalized() };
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
