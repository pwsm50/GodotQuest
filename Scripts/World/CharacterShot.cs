using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The camera of the character select screen. It looks the character in the face where they stand in the world, can be
/// turned and moved closer, and swings around to the game camera when the player enters.
/// </summary>
internal sealed partial class CharacterShot : Camera3D
{
    /// <summary>A place on a sphere around the character, in the game camera's own terms, so that a swing can end exactly there.</summary>
    internal readonly record struct Pose(float Yaw, float Pitch, float Distance, float Height, float Fov);

    // Only the character has this layer, so the lamp by the camera leaves the zone as it is in play.
    private const uint LampLayer = 1u << 19;
    private const float LampEnergy = 1.7f, BlurAmount = .045f, Gap = .35f;

    /// <summary>1 while the character is on show, 0 once this is the game camera's view.</summary>
    internal float Portrait => _portrait;
    internal Vector3 Subject => IsInstanceValid(_player) && _player.IsInsideTree() ? _player.GlobalPosition : GlobalPosition;

    private readonly WorldSession _world;
    private readonly PlayerController _player;
    private readonly OmniLight3D _lamp;
    private readonly CameraAttributesPractical _lens;
    private readonly float _near, _far;
    private Pose _pose, _wanted, _from;
    private Func<Pose>? _to;
    private float _turn, _time, _seconds, _drift, _clear, _portrait = 1f;
    private bool _leaving;
    private Func<bool>? _waiting;
    private float _pace = 1f;
    // Waiting never gets the camera further than this share of the way.
    private const float Held = .72f, Braking = .3f;
    private Action<float>? _progress;
    private TaskCompletionSource? _done;

    /// <param name="before">The camera of someone who stood at the same spot. The view stays as it was, at the height of the new face.</param>
    /// <param name="front">Where the camera starts, when that is known already.</param>
    internal CharacterShot(WorldSession world, CharacterShot? before = null, Pose? front = null)
    {
        Name = "CharacterShot";
        _world = world;
        _player = world.Player!;
        Near = .1f;
        Far = world.CameraRig.Camera.Far;
        float height = _player.VisualHeightMeters;
        _near = height * .75f;
        _far = height * 4.5f;
        Attributes = _lens = new CameraAttributesPractical { DofBlurFarTransition = 30f };
        _lamp = new OmniLight3D
        {
            LightColor = new Color(1f, .93f, .82f), LightCullMask = LampLayer, OmniRange = 14f, OmniAttenuation = .6f,
            Position = new Vector3(-1.1f, .9f, .4f), LightSpecular = .25f,
        };
        AddChild(_lamp);
        foreach (var part in NearMobTemplate.FindAll<VisualInstance3D>(_player.ModelRoot)) part.Layers |= LampLayer;
        if (before == null)
        {
            _pose = _wanted = front ?? Front();
            return;
        }
        float grown = height / before._player.VisualHeightMeters;
        _drift = before._drift;
        _wanted = before._wanted with { Distance = before._wanted.Distance * grown, Height = before._wanted.Height * grown };
        _pose = before._pose with { Distance = before._pose.Distance * grown, Height = before._pose.Height * grown };
    }

    public override void _Ready()
    {
        MakeCurrent();
        _clear = _pose.Distance;
        Place(0f);
    }

    /// <summary>The open space in front of someone that the camera needs to show all of them.</summary>
    internal static float RoomFor(float height) => height * 2.15f + Gap + .15f;

    /// <summary>In front of the face, or as near to it as walls and hills allow, preferably with a view behind the character.</summary>
    private Pose Front() => Front(_player.GlobalPosition, _player.FacingYaw, _player.VisualHeightMeters, Open);

    /// <summary>The same for someone who is not on the set yet. Works on any thread.</summary>
    internal static Pose Front(WorldSession set, Vector3 place, float yaw, float height)
        => Front(place, yaw, height, (from, way, reach) => set.SetReach(from, way, reach) ?? reach);

    /// <summary>How far away the camera gets from someone who looks this way, in their own heights.</summary>
    internal static float ClearFor(WorldSession set, Vector3 place, float yaw, float height)
    {
        var pose = Front(set, place, yaw, height);
        return ((set.SetReach(place + Vector3.Up * pose.Height, Way(pose.Yaw, pose.Pitch), pose.Distance + Gap) ?? pose.Distance) - Gap) / height;
    }

    private static Pose Front(Vector3 place, float yaw, float height, Func<Vector3, Vector3, float, float> open)
    {
        float distance = height * 2.15f, best = float.MinValue;
        var pose = new Pose(yaw, .05f, distance, height * .55f, 45f);
        var pivot = place + Vector3.Up * pose.Height;
        var found = pose;
        for (int i = 0; i <= 24; i++)
            foreach (float pitch in new[] { .05f, .17f, .32f })
            {
                float side = (i + 1) / 2 * Mathf.Pi / 12f * (i % 2 == 0 ? 1f : -1f);
                var way = Way(pose.Yaw + side, pitch);
                float room = open(pivot, way, distance + Gap) / (distance + Gap);
                float view = open(pivot, new Vector3(-way.X, .06f, -way.Z).Normalized(), 40f) / 40f;
                // Too close is worse than a view from the side.
                float score = room * 2f - Math.Max(0f, .8f - room) * 6f + view * .5f - MathF.Abs(side) * .8f - pitch * .6f;
                if (score <= best) continue;
                best = score;
                found = pose with { Yaw = pose.Yaw + side, Pitch = pitch };
            }
        return found;
    }

    private static Vector3 Way(float yaw, float pitch)
        => new(MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), MathF.Cos(yaw) * MathF.Cos(pitch));

    private float Open(Vector3 from, Vector3 way, float reach)
    {
        if (_world.SetReach(from, way, reach) is { } known) return known;
        using var query = PhysicsRayQueryParameters3D.Create(from, from + way * reach, 1);
        query.Exclude = [_player.GetRid()];
        var hit = _world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(query);
        return hit.Count == 0 ? reach : from.DistanceTo((Vector3)hit["position"]);
    }

    internal void Orbit(Vector2 pixels)
    {
        if (_to != null) return;
        _wanted = _wanted with { Yaw = _wanted.Yaw - pixels.X * .005f, Pitch = Mathf.Clamp(_wanted.Pitch + pixels.Y * .004f, -.25f, 1.1f) };
    }

    internal void Zoom(float factor)
    {
        if (_to != null) return;
        float distance = Mathf.Clamp(_wanted.Distance * factor, _near, _far), height = _player.VisualHeightMeters;
        // Close up, the face is the subject.
        float face = 1f - Mathf.SmoothStep(_near, height * 2.15f, distance);
        _wanted = _wanted with { Distance = distance, Height = height * Mathf.Lerp(.55f, .88f, face) };
    }

    private static Pose OfRig(CameraRig rig, PlayerController player) => new(rig.Yaw, rig.Elevation,
        rig.Camera.GlobalPosition.DistanceTo(rig.Target), rig.Target.Y - player.GlobalPosition.Y, rig.Camera.Fov);

    /// <summary>
    /// Swings behind the character and hands over to the game camera. It keeps moving, slower and slower, while there is
    /// something to wait for, and the last part always takes its time.
    /// </summary>
    /// <param name="seconds">How long it takes when nothing has to be waited for.</param>
    /// <param name="waiting">True until the camera may arrive.</param>
    /// <param name="progress">Called every frame with 0 to 1.</param>
    internal Task SwingBehind(float seconds, Func<bool>? waiting = null, Action<float>? progress = null)
    {
        _leaving = true;
        (_waiting, _pace) = (waiting, 1f);
        return Move(() => OfRig(_world.CameraRig, _player), seconds, progress);
    }

    /// <summary>Starts where the game camera was and swings around to the character's face.</summary>
    internal Task SwingFront(Pose from, float seconds)
    {
        var front = Front();
        _pose = from;
        _clear = from.Distance;
        _portrait = 0f;
        return Move(() => front, seconds, null);
    }

    internal static Pose Behind(WorldSession world) => OfRig(world.CameraRig, world.Player!);

    private Task Move(Func<Pose> to, float seconds, Action<float>? progress)
    {
        (_from, _to, _seconds, _time, _progress) = (_pose, to, seconds, 0f, progress);
        // Around the side with more room. The short way wins when both are open.
        float turn = Mathf.Wrap(to().Yaw - _from.Yaw, -MathF.PI, MathF.PI), other = turn - MathF.Tau * MathF.Sign(turn == 0f ? 1f : turn);
        _turn = Room(turn) + 1e-3f >= Room(other) - .25f * (MathF.Abs(other) - MathF.Abs(turn)) ? turn : other;
        _done = new TaskCompletionSource();
        return _done.Task;

        float Room(float arc)
        {
            var pivot = _player.GlobalPosition + Vector3.Up * _from.Height;
            float room = 0f;
            for (int i = 1; i < 8; i++) room += Open(pivot, Way(_from.Yaw + arc * i / 8f, .18f), 5f) / 5f;
            return room / 7f;
        }
    }

    public override void _Process(double delta)
    {
        if (!IsInstanceValid(_player) || !_player.IsInsideTree()) return;
        // A slow frame must not make the swing jump.
        float dt = (float)Math.Min(delta, 1.0 / 30.0);
        if (_to != null)
        {
            float pace = _waiting?.Invoke() == true ? Mathf.Clamp((Held - _time) / Braking, 0f, 1f) : 1f;
            _pace = Mathf.MoveToward(_pace, pace, dt * 2.5f);
            _time = Math.Min(1f, _time + dt * _pace / _seconds);
            float t = _time * _time * _time * (_time * (_time * 6f - 15f) + 10f);
            var to = _to();
            float turn = _turn + Mathf.Wrap(to.Yaw - _from.Yaw - _turn, -MathF.PI, MathF.PI);
            _pose = new Pose(_from.Yaw + turn * t, Mathf.Lerp(_from.Pitch, to.Pitch, t) + MathF.Sin(t * MathF.PI) * .07f,
                Mathf.Lerp(_from.Distance, to.Distance, t), Mathf.Lerp(_from.Height, to.Height, t), Mathf.Lerp(_from.Fov, to.Fov, t));
            _portrait = _leaving ? Math.Min(_portrait, 1f - t) : t;
            Place(dt);
            _progress?.Invoke(_time);
            if (_time < 1f) return;
            _to = null;
            _wanted = _pose;
            if (_leaving) Finish();
            _done!.TrySetResult();
            return;
        }
        float ease = 1f - MathF.Exp(-9f * dt);
        _pose = new Pose(Mathf.Lerp(_pose.Yaw, _wanted.Yaw, ease), Mathf.Lerp(_pose.Pitch, _wanted.Pitch, ease),
            Mathf.Lerp(_pose.Distance, _wanted.Distance, ease), Mathf.Lerp(_pose.Height, _wanted.Height, ease), _wanted.Fov);
        Place(dt);
    }

    private void Place(float dt)
    {
        // A barely moving camera keeps the picture alive. It fades with the portrait, so the handover is exact.
        _drift += dt;
        float yaw = _pose.Yaw + MathF.Sin(_drift * .23f) * .035f * _portrait;
        float pitch = _pose.Pitch + MathF.Sin(_drift * .31f) * .010f * _portrait;
        var pivot = _player.GlobalPosition + Vector3.Up * _pose.Height;
        var way = Way(yaw, pitch);
        float open = MathF.Max(.3f, Open(pivot, way, _pose.Distance + Gap) - Gap);
        // Walls push the camera in at once and let it out gently.
        _clear = open < _clear ? open : Mathf.MoveToward(_clear, open, dt * 5f);
        GlobalTransform = new Transform3D(new Basis(Vector3.Up, yaw) * new Basis(Vector3.Right, -pitch), pivot + way * _clear);
        Fov = _pose.Fov;
        _lamp.LightEnergy = LampEnergy * _portrait;
        _lens.DofBlurFarEnabled = _portrait > .02f;
        _lens.DofBlurFarDistance = _clear + 7f;
        _lens.DofBlurAmount = BlurAmount * _portrait;
    }

    private void Finish()
    {
        _world.CameraRig.Camera.MakeCurrent();
        foreach (var part in NearMobTemplate.FindAll<VisualInstance3D>(_player.ModelRoot)) part.Layers &= ~LampLayer;
        QueueFree();
    }
}
