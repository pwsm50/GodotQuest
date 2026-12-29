using CampCheck.Player;
using Godot;

namespace CampCheck.World;

// Bodies out of the camera's view hold still and catch up in the frame in which they come into view. docs/reference/graphics.md.
public partial class ContentWorldRenderer
{
    /// <summary>How long a body moves on after a blow, so that the fades end.</summary>
    private const float SettleSeconds = .5f;
    /// <summary>Reaching arms, weapons and tails beyond what the body fills while it stands.</summary>
    private const float RoomMeters = 1.5f;

    /// <summary>The checks turn this off to compare.</summary>
    internal static bool RestsUnseen { get; set; } = true;
    /// <summary>For measuring what it would be worth to leave these out.</summary>
    internal HashSet<string>? HiddenForTest { get; set; }
    /// <summary>What casts shadows. Those of unseen creatures may fall into view.</summary>
    internal Func<DirectionalLight3D?>? Sunlight { get; init; }
    internal Func<IEnumerable<OmniLight3D>>? Lamps { get; init; }
    internal int RestingCount => _actors.Values.Count(a => a is { Resting: true, Sleeping: false } && a.Npc.IsAlive);
    internal (bool Rests, bool Sleeps) RestOf(string id) => _actors.TryGetValue(id, out var a) ? (a.Resting, a.Sleeping) : default;
    internal (Vector3 At, float Radius) RoomOf(string id) => Room(_actors[id]);

    private readonly List<(Vector3 At, float Range)> _lamps = new();
    private Watcher? _watcher;

    /// <summary>Runs after everything that moves the camera or a creature, and before the frame is drawn.</summary>
    private sealed partial class Watcher : Node
    {
        internal ContentWorldRenderer Of = null!;
        public Watcher() => (Name, ProcessPriority) = ("Unseen", 9000);
        public override void _Process(double delta) => Of.Watch((float)delta);
    }

    public override void _EnterTree()
    {
        if (_watcher == null) AddChild(_watcher = new Watcher { Of = this });
    }

    private static void Animate(Actor a)
    {
        bool moves = !a.Sleeping && !a.Resting;
        foreach (var ap in a.AnimPlayers) if (ap.Player.Active != moves) ap.Player.Active = moves;
    }

    /// <summary>Plays what an unseen body has missed. Call it before anything else changes what it plays.</summary>
    private static void CatchUp(Actor a)
    {
        if (a.Missed <= 0) return;
        double missed = a.Missed;
        a.Missed = 0;
        foreach (var ap in a.AnimPlayers)
        {
            // Many rounds of a clip that repeats look like none.
            double time = missed;
            if (ap.Player.SpeedScale is > .01f and var rate && ap.CurrentClip is { } clip && ap.Player.CurrentAnimation == clip
                && ap.Player.GetAnimation(clip) is { LoopMode: Godot.Animation.LoopModeEnum.Linear, Length: > .01f } playing && playing.Length / rate is var round && time > 3 * round + 1)
                time = time % round + Math.Ceiling(1 / round) * round;
            ap.Player.Advance(time);
        }
    }

    private static (Vector3 At, float Radius) Room(Actor a)
        => (a.Holder.GlobalPosition + Vector3.Up * a.CenterY, MathF.Max(a.Span, a.HeightMeters) * .9f + RoomMeters);

    private void Watch(float delta)
    {
        if (!IsInsideTree() || GetViewport().GetCamera3D() is not { } camera) return;
        var planes = camera.GetFrustum().ToArray();
        var eye = camera.GlobalPosition;
        var ahead = -camera.GlobalBasis.Z.Normalized();
        Vector3? sun = null;
        float far = 0f;
        Plane[] shaded = planes;
        if (Sunlight?.Invoke() is { ShadowEnabled: true, LightEnergy: > 0f } light && light.IsVisibleInTree())
        {
            (sun, far) = (-light.GlobalBasis.Z.Normalized(), light.DirectionalShadowMaxDistance);
            // Shadows are only drawn this far from the camera.
            shaded = [.. planes, new Plane(ahead, ahead.Dot(eye) + far)];
        }
        _lamps.Clear();
        if (Lamps != null)
            foreach (var lamp in Lamps())
                if (IsInstanceValid(lamp) && lamp is { ShadowEnabled: true } && lamp.IsVisibleInTree() && !Outside(planes, lamp.GlobalPosition, lamp.OmniRange))
                    _lamps.Add((lamp.GlobalPosition, lamp.OmniRange));

        foreach (var a in _actors.Values)
        {
            if (a.Sleeping) { a.Missed = 0; continue; }
            if (!a.Holder.IsInsideTree()) continue;
            a.Busy = a.ShotRemaining > 0f || a.Gathers > 0f ? SettleSeconds : MathF.Max(0f, a.Busy - delta);
            bool rest = RestsUnseen && a.Busy <= 0f && a.Npc != _target && !a.Flies && a.Legs == null && a.Mount == null && (HiddenForTest?.Contains(a.Npc.Id) == true || Unseen(a));
            // The light of a burning weapon falls on what is in view.
            if (rest && !a.Resting && a.InHands.Count > 0 && a.InHands.Any(hand => IsInstanceValid(hand) && NearMobTemplate.FindFirst<OmniLight3D>(hand) != null)) rest = false;
            if (rest)
            {
                // In the first of these frames it has already moved.
                if (a.Resting) a.Missed += delta;
                else a.Resting = true;
            }
            else if (a.Resting)
            {
                a.Resting = false;
                a.Missed += delta;
                CatchUp(a);
            }
            else continue;
            Animate(a);
        }

        bool Unseen(Actor a)
        {
            var (at, radius) = Room(a);
            if (!Outside(planes, at, radius)) return false;
            if (sun is { } way)
            {
                // In pieces, because a long way passes many sides that a short one is clearly beyond.
                float whole = at.DistanceTo(eye) + far, from = 0f;
                for (float to = 4f; from < whole; from = to, to *= 2f)
                    if (!Swept(shaded, at + way * from, radius, at + way * MathF.Min(to, whole), radius)) return false;
            }
            foreach (var (lamp, range) in _lamps)
            {
                float distance = at.DistanceTo(lamp);
                if (distance > range + radius) continue;
                if (distance <= radius || !Swept(planes, at, radius, lamp + (at - lamp) / distance * range, radius * MathF.Max(1f, range / distance))) return false;
            }
            return true;
        }
    }

    private static bool Outside(Plane[] planes, Vector3 at, float radius)
    {
        foreach (var plane in planes) if (plane.DistanceTo(at) > radius) return true;
        return false;
    }

    /// <summary>Whether all between two spheres is beyond one side of the view.</summary>
    private static bool Swept(Plane[] planes, Vector3 from, float wide, Vector3 to, float wider)
    {
        foreach (var plane in planes) if (plane.DistanceTo(from) > wide && plane.DistanceTo(to) > wider) return true;
        return false;
    }
}
