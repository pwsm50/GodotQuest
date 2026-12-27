using Godot;

namespace CampCheck.Player;

/// <summary>
/// Mixes the walk and the run by speed with the feet in step. The AnimationPlayer plays one gait and
/// this adds the other, then the two trade places once the other has taken over completely.
/// </summary>
public partial class GaitBlend : SkeletonModifier3D
{
    private const float Change = .2f, Leave = .12f;
    private static readonly Dictionary<(ulong Walk, ulong Run), float> Leads = new();

    private readonly record struct Track(int Index, int Bone, bool Position);

    private AnimationPlayer _player = null!;
    private string _walk = "", _run = "";
    private Animation _walkClip = null!, _runClip = null!;
    private readonly List<Track> _walkTracks = new(), _runTracks = new();
    private float _lead, _weight, _phase, _entered;
    private bool _moving;

    /// <summary>0 is all walk, 1 is all run.</summary>
    public float Run { get; private set; }
    /// <summary>The gait on the AnimationPlayer.</summary>
    public string Base { get; private set; } = "";
    /// <summary>How far through its cycle the run is when the walk starts one.</summary>
    public float Lead => _lead;

    public static GaitBlend? Attach(AnimationPlayer player, Skeleton3D rig, string? walk, string? run)
    {
        if (walk == null || run == null || walk == run || !player.HasAnimation(walk) || !player.HasAnimation(run)) return null;
        var blend = new GaitBlend
        {
            Name = "GaitBlend", _player = player, _walk = walk, _run = run,
            _walkClip = player.GetAnimation(walk), _runClip = player.GetAnimation(run),
        };
        blend._lead = LeadOf(rig, blend._walkClip, blend._runClip);
        Collect(rig, blend._walkClip, blend._walkTracks);
        Collect(rig, blend._runClip, blend._runTracks);
        rig.AddChild(blend);
        return blend;
    }

    /// <summary>Choose the base clip and its rate for this speed. Returns the time to seek to when the gaits trade places.</summary>
    public (string Clip, float Rate, double? Seek) Move(float speed, float dt, bool settled)
    {
        float goal = Mathf.Clamp(Mathf.InverseLerp(PlayerController.WalkSpeed + .15f, PlayerController.RunSpeed - .4f, speed), 0f, 1f);
        double? seek = null;
        if (!_moving)
        {
            Run = goal;
            Base = goal > .5f ? _run : _walk;
            _entered = 0f;
        }
        else
        {
            Run = Mathf.MoveToward(Run, goal, dt / Change);
            bool swap = Base == _walk ? Run >= 1f : Run <= 0f;
            if (swap && settled && _player.CurrentAnimation == Base)
            {
                double phase = _player.CurrentAnimationPosition / Length(Base);
                bool toRun = Base == _walk;
                Base = toRun ? _run : _walk;
                seek = Mathf.PosMod(phase + (toRun ? _lead : -_lead), 1.0) * Length(Base);
            }
        }
        _moving = true;
        // Come in along with the base clip's own crossfade.
        _entered = Mathf.MoveToward(_entered, 1f, dt / Leave);
        _weight = (Base == _walk ? Run : 1f - Run) * _entered;
        float length = (float)Length(Base);
        // Metres covered by one full cycle, so mixed feet neither slide nor scurry. A sudden change of
        // speed takes the new gait's stride at once, or the old one would race to keep up.
        float stride = Mathf.Lerp(PlayerController.WalkSpeed * (float)_walkClip.Length, PlayerController.RunSpeed * (float)_runClip.Length, goal);
        return (Base, Mathf.Clamp(speed / stride * length, .35f, 2.5f), seek);
    }

    public void Stop() => _moving = false;

    /// <summary>Time in the base gait whose pose is closest to where another clip is now, so a landing picks up the nearest stride.</summary>
    public double Closest(string clip, double time)
    {
        const int steps = 24;
        if (_player.GetAnimation(clip) is not { } from) return 0;
        var gait = Base == _walk ? _walkClip : _runClip;
        var pairs = new List<(int Track, Quaternion Turn)>();
        foreach (var track in Base == _walk ? _walkTracks : _runTracks)
        {
            if (track.Position) continue;
            int other = from.FindTrack(gait.TrackGetPath(track.Index), Animation.TrackType.Rotation3D);
            if (other >= 0) pairs.Add((track.Index, from.RotationTrackInterpolate(other, time).Normalized()));
        }
        double best = 0;
        float least = float.MaxValue;
        for (int i = 0; i < steps; i++)
        {
            double at = gait.Length * i / steps;
            float off = 0;
            foreach (var (track, turn) in pairs)
            {
                float angle = gait.RotationTrackInterpolate(track, at).Normalized().AngleTo(turn);
                off += angle * angle;
            }
            if (off < least) (least, best) = (off, at);
        }
        return best;
    }

    private double Length(string clip) => Math.Max(.01, clip == _walk ? _walkClip.Length : _runClip.Length);

    public override void _Process(double delta)
    {
        if (_moving) return;
        _weight = Mathf.MoveToward(_weight, 0f, (float)delta / Leave);
        _phase = Mathf.PosMod(_phase + (float)(delta / Length(Base)), 1f);
    }

    public override void _ProcessModificationWithDelta(double delta)
    {
        if (_weight <= 0f || GetSkeleton() is not { } rig) return;
        if (_moving && _player.CurrentAnimation == Base) _phase = (float)(_player.CurrentAnimationPosition / Length(Base));
        bool walking = Base == _walk;
        var clip = walking ? _runClip : _walkClip;
        double time = Mathf.PosMod(_phase + (walking ? _lead : -_lead), 1f) * clip.Length;
        foreach (var track in walking ? _runTracks : _walkTracks)
        {
            if (track.Position)
                rig.SetBonePosePosition(track.Bone, rig.GetBonePosePosition(track.Bone).Lerp(clip.PositionTrackInterpolate(track.Index, time), _weight));
            else
                rig.SetBonePoseRotation(track.Bone, rig.GetBonePoseRotation(track.Bone).Normalized()
                    .Slerp(clip.RotationTrackInterpolate(track.Index, time).Normalized(), _weight));
        }
    }

    private static void Collect(Skeleton3D rig, Animation clip, List<Track> tracks)
    {
        for (int i = 0; i < clip.GetTrackCount(); i++)
        {
            var type = clip.TrackGetType(i);
            if (type is not (Animation.TrackType.Rotation3D or Animation.TrackType.Position3D)) continue;
            var path = clip.TrackGetPath(i);
            if (!clip.TrackIsEnabled(i) || clip.TrackGetKeyCount(i) == 0 || path.GetSubNameCount() != 1) continue;
            int bone = rig.FindBone(path.GetSubName(0));
            if (bone >= 0) tracks.Add(new Track(i, bone, type == Animation.TrackType.Position3D));
        }
    }

    /// <summary>
    /// Finds how far the run is ahead of the walk by matching the swing of the feet. Most races share a
    /// phase, but female dwarves, gnomes and halflings start the run on the other foot.
    /// </summary>
    public static float LeadOf(Skeleton3D rig, Animation walk, Animation run)
    {
        var key = (walk.GetInstanceId(), run.GetInstanceId());
        if (Leads.TryGetValue(key, out float known)) return known;
        const int steps = 32;
        int right = -1, left = -1;
        foreach (string bone in new[] { "to", "bo", "ca" })
        {
            right = rig.FindBone(bone + "_r");
            left = rig.FindBone(bone + "_l");
            if (right >= 0 && left >= 0) break;
        }
        float best = 0f;
        if (right >= 0 && left >= 0)
        {
            var a = Swing(rig, walk, right, left, steps);
            var b = Swing(rig, run, right, left, steps);
            float top = float.MinValue;
            for (int offset = 0; offset < steps; offset++)
            {
                float match = 0f;
                for (int i = 0; i < steps; i++) match += a[i].Dot(b[(i + offset) % steps]);
                if (match <= top) continue;
                top = match;
                best = offset / (float)steps;
            }
        }
        return Leads[key] = best;
    }

    // Right foot relative to the left through one cycle, around its average.
    private static Vector3[] Swing(Skeleton3D rig, Animation clip, int right, int left, int steps)
    {
        var tracks = new List<Track>();
        Collect(rig, clip, tracks);
        Vector3 Foot(int bone, double time)
        {
            var at = Vector3.Zero;
            for (; bone >= 0; bone = rig.GetBoneParent(bone))
            {
                var rest = rig.GetBoneRest(bone);
                var turn = rest.Basis.GetRotationQuaternion();
                var origin = rest.Origin;
                foreach (var track in tracks)
                {
                    if (track.Bone != bone) continue;
                    if (track.Position) origin = clip.PositionTrackInterpolate(track.Index, time);
                    else turn = clip.RotationTrackInterpolate(track.Index, time).Normalized();
                }
                at = turn * at + origin;
            }
            return at;
        }
        var path = new Vector3[steps];
        var mean = Vector3.Zero;
        for (int i = 0; i < steps; i++)
        {
            double time = clip.Length * i / steps;
            path[i] = Foot(right, time) - Foot(left, time);
            mean += path[i] / steps;
        }
        for (int i = 0; i < steps; i++) path[i] -= mean;
        return path;
    }
}
