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
    /// <summary>Before the zone is there, to compare.</summary>
    internal static bool RigsRest { get; set; } = OS.GetEnvironment("CAMP_CHECK_RIGS") != "busy";
    /// <summary>Whether its skeleton is worked out in every frame, or null if it has none that ever rests.</summary>
    internal bool? IsRigBusy(string id) => _actors[id] is { Rig: { } rig, Legs: null } ? rig.ModifierCallbackModeProcess == Skeleton3D.ModifierCallbackModeProcessEnum.Idle : null;
    /// <summary>For measuring what it would be worth to leave these out.</summary>
    internal HashSet<string>? HiddenForTest { get; set; }
    /// <summary>What casts shadows. Those of unseen creatures may fall into view.</summary>
    internal Func<DirectionalLight3D?>? Sunlight { get; init; }
    internal Func<IEnumerable<OmniLight3D>>? Lamps { get; init; }
    /// <summary>Knows what is behind walls.</summary>
    internal Func<WallCulling?>? Walls { get; init; }
    internal int WalledCount => _actors.Values.Count(a => a.Walled != null);
    internal bool IsWalled(string id) => _actors.TryGetValue(id, out var a) && a.Walled != null;
    private const float WalledSeconds = .3f;
    internal int RestingCount => _actors.Values.Count(a => a is { Resting: true, Sleeping: false } && a.Npc.IsAlive);
    internal (bool Rests, bool Sleeps) RestOf(string id) => _actors.TryGetValue(id, out var a) ? (a.Resting, a.Sleeping) : default;
    internal (Vector3 At, float Radius) RoomOf(string id) => Room(_actors[id]);
    internal Aabb WholeOf(string id) => Whole(_actors[id]);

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
        // A skeleton with a modifier, even one that does nothing, is worked out again in every frame, and nearly every body has one.
        if (a.Rig == null || !RigsRest || a.Legs != null) return;
        var works = moves ? Skeleton3D.ModifierCallbackModeProcessEnum.Idle : Skeleton3D.ModifierCallbackModeProcessEnum.Manual;
        if (a.Rig.ModifierCallbackModeProcess == works) return;
        a.Rig.ModifierCallbackModeProcess = works;
        // The skeletons of this frame have already had their turn.
        if (moves) a.Rig.Advance(0);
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

    /// <summary>All that belongs to somebody, the name above the head too.</summary>
    private static Aabb Whole(Actor a)
    {
        var (at, radius) = Room(a);
        var box = new Aabb(at - Vector3.One * radius, Vector3.One * radius * 2f);
        if (!a.Label.Visible) return box;
        // A name turns with the camera.
        float wide = MathF.Max(radius, a.Label.GetAabb().Size.X * .5f + .3f);
        var feet = a.Holder.GlobalPosition;
        return box.Merge(new Aabb(feet - new Vector3(wide, 0f, wide), new Vector3(wide * 2f, a.Label.Position.Y + LabelMeters, wide * 2f)));
    }
    /// <summary>Room for several lines of a name, its bars and the pictures below it.</summary>
    private const float LabelMeters = 1.5f;

    private static void Wall(Actor a, bool hide)
    {
        if (hide)
        {
            a.Walled = new();
            foreach (var part in NearMobTemplate.FindAll<GeometryInstance3D>(a.Holder))
            {
                a.Walled.Add((part, part.Layers));
                part.Layers = WallCulling.HiddenLayer;
            }
            return;
        }
        var before = a.Walled!.ToDictionary(w => w.Part, w => w.Layers);
        // Something it put on meanwhile took the layer over from the body. And whether it carries a light may have changed.
        foreach (var part in NearMobTemplate.FindAll<GeometryInstance3D>(a.Holder))
            if ((part.Layers & WallCulling.HiddenLayer) != 0)
                part.Layers = before.GetValueOrDefault(part, 1u) & ~LightShadows.BearerLayer | part.Layers & ~WallCulling.HiddenLayer;
        a.Walled = null;
    }

    /// <summary>Before its parts get another layer for a while.</summary>
    private void Unwall(string id)
    {
        if (!_actors.TryGetValue(id, out var a)) return;
        a.Covered = 0f;
        if (a.Walled != null) Wall(a, false);
    }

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

        var walls = Walls?.Invoke();
        foreach (var a in _actors.Values)
        {
            // Behind a wall it is not drawn at all. Its shadow is, in case that can be seen.
            bool facing = a.Holder.IsInsideTree() && a.Holder.Visible && !Beside(a);
            // Out of view it stays as it is, unless another camera may look or it is the target.
            bool may = a.Npc != _target && walls is { Works: true };
            if (facing || !may || a.Walled == null)
            {
                a.Covered = facing && may && walls!.Hides(Whole(a)) ? a.Covered + delta : 0f;
                if (a.Covered >= WalledSeconds != (a.Walled != null)) Wall(a, a.Walled == null);
            }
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

        bool Beside(Actor a)
        {
            var (at, radius) = Room(a);
            return Outside(planes, at, radius + LabelMeters);
        }

        bool Unseen(Actor a)
        {
            var (at, radius) = Room(a);
            if (a.Walled == null && !Outside(planes, at, radius)) return false;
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
