using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

// Nagafen and Vox in the air: how they get away from their lairs, how they come to the Arena, and the chest that they leave behind.
// Every game shows this for itself. docs/reference/dragon-flight.md.
public partial class ContentWorldRenderer
{
    private const float Foot = .3048f;
    /// <summary>How they are struck, before they get away.</summary>
    private const string Struck = "d02";
    private const float ChestSize = .6f, ChestFallMeters = 6f, ChestFallSeconds = .75f;

    private sealed class Flight
    {
        internal Actor Body = null!;
        internal DragonFlight.Moves Way = null!;
        internal string Clip = "", Source = "";
        internal float Age, Hit;
        /// <summary>Where they fell, and where the way out begins, both on the ground.</summary>
        internal Vector3 Fell, Start;
        internal float Yaw, YawOut;
        internal bool Away;
    }

    private readonly List<Flight> _flights = [];
    private readonly List<(Actor Body, float Side)> _coming = [];
    private float _came;
    private Vector3 _ring, _across;
    internal int FlightCount => _flights.Count;
    internal int ComingCount => _coming.Count;
    /// <summary>For the checks: where somebody is who is on their way out or in.</summary>
    internal Node3D? InTheAir(int i) => i < _flights.Count ? _flights[i].Body.Holder : i - _flights.Count < _coming.Count ? _coming[i - _flights.Count].Body.Holder : null;

    /// <summary>The body of a dragon that flies, or null when the model has other bones.</summary>
    private Actor? Winged(NpcDef def, Vector3 at, float yaw)
    {
        var actor = BuildActor(new SpawnedNpc { Def = def, WorldX = at.X, WorldY = at.Y, WorldZ = at.Z, Yaw = yaw, IsAlive = true }, []);
        actor.Label.Visible = false;
        foreach (var part in NearMobTemplate.FindAll<GeometryInstance3D>(actor.Model)) part.VisibilityRangeEnd = 0f;
        if (actor.AnimPlayers.Count > 0 && DragonFlight.Teach(actor.AnimPlayers[0].Player, actor.Rig)) return actor;
        actor.Holder.QueueFree();
        return null;
    }

    /// <summary>Reads the movements and the bodies ahead of time. Not on the main thread.</summary>
    internal void WarmDragons(IReadOnlyList<NpcDef> dragons, bool chest)
    {
        foreach (var def in dragons)
        {
            var copy = _models.Get(def).Copy();
            if (NearMobTemplate.FindFirst<AnimationPlayer>(copy) is { } player) DragonFlight.Teach(player, NearMobTemplate.FindFirst<Skeleton3D>(copy));
            copy.Free();
        }
        if (chest) _ = Chest();
    }

    // ------------------------------------------------------------------------------------------------ away

    /// <summary>A beaten dragon flies off. In its own lair it leaves through the hole in the ceiling.</summary>
    /// <param name="struck">The last blow still shows first.</param>
    internal void FlyAway(SpawnedNpc npc, bool struck = true)
    {
        Vector3 at = new(npc.WorldX, npc.WorldY + HoverOf(npc), npc.WorldZ);
        if (Winged(npc.Def, at, npc.Yaw) is not { } body) return;
        var (name, lair) = DragonFlight.EscapeOf(npc.Def.NpcTypeId);
        var way = DragonFlight.Of(name);
        var flight = new Flight { Body = body, Way = way, Clip = "flight/" + name, Source = npc.Id, Fell = at, Start = at, Yaw = body.Holder.Rotation.Y, YawOut = body.Holder.Rotation.Y };
        if (struck && lair.Equals(_models.Zone, StringComparison.OrdinalIgnoreCase))
        {
            float[] from = way.From!, hole = way.Toward!;
            flight.Start = new Vector3(from[0], from[1], from[2]) * Foot - Vector3.Up * body.Rest.Y;
            flight.YawOut = MathF.Atan2(-(hole[1] - from[2]), hole[0] - from[0]);
        }
        var player = body.AnimPlayers[0].Player;
        player.SpeedScale = 1f;
        // It goes on from whatever it was doing.
        if (_actors.GetValueOrDefault(npc.Id)?.AnimPlayers.FirstOrDefault()?.Player is { CurrentAnimation: var doing } last && doing != "" && player.HasAnimation(doing))
        {
            player.Play(doing, 0);
            player.Seek(last.CurrentAnimationPosition, true);
        }
        if (struck && player.HasAnimation(Struck))
        {
            flight.Hit = (float)NearMobTemplate.ConfigureClip(player, Struck, loop: false);
            player.Play(Struck, .1);
        }
        _flights.Add(flight);
        _ = Chest();
    }

    /// <summary>When the chest of a dragon that is getting away falls, in seconds from now. 0 when it lies there already.</summary>
    private float ChestIn(string source)
        => _flights.Find(f => f.Source == source) is { } flight ? MathF.Max(0f, flight.Hit + flight.Way.Beat - flight.Age) : 0f;

    private void TickFlights(float delta)
    {
        for (int i = _flights.Count - 1; i >= 0; i--)
        {
            var f = _flights[i];
            f.Age += delta;
            float t = f.Age - f.Hit;
            if (t < 0f) continue;
            if (!f.Away)
            {
                f.Away = true;
                f.Body.AnimPlayers[0].Player.Play(f.Clip, f.Hit > 0f ? .08 : .5);
            }
            if (t >= f.Way.Seconds)
            {
                f.Body.Holder.QueueFree();
                _flights.RemoveAt(i);
                continue;
            }
            // Until the great beat it moves from where it fell to where the way out begins.
            float there = Mathf.SmoothStep(.5f, f.Way.Beat - .6f, t);
            Vector3 off = f.Fell - f.Start;
            float hop = MathF.Min(8f, MathF.Max(0f, new Vector2(off.X, off.Z).Length() - 5f) * .3f) * 4f * there * (1f - there);
            f.Body.Holder.Position = f.Start + new Basis(Vector3.Up, f.YawOut) * (f.Way.TravelAt(t) * Foot) + off * (1f - there) + Vector3.Up * hop;
            f.Body.Holder.Rotation = new Vector3(0f, Mathf.LerpAngle(f.Yaw, f.YawOut, there), 0f);
        }
    }

    // ------------------------------------------------------------------------------------------------ into the Arena

    /// <summary>When they have reached the ring, gone around it once, stopped turning, and come to rest over the platform.</summary>
    private const float AtRing = 7f, AroundRing = 22f, TurnedIn = 25.5f, InPlace = 30.5f;
    private const float FarMeters = 260f, RingMeters = 75f, HighMeters = 130f, RingHighMeters = 45f;
    private const float RingTurn = MathF.Tau / (AroundRing - AtRing);

    /// <summary>Shows both dragons on their way in.</summary>
    /// <param name="middle">The middle of the platform, and where the first of them ends up.</param>
    /// <param name="since">Seconds that have passed already.</param>
    internal void ShowArrival(IReadOnlyList<NpcDef> dragons, Vector3 middle, Vector3 first, float since)
    {
        EndArrival();
        (_ring, _across, _came) = (middle, first - middle, since);
        for (int i = 0; i < dragons.Count; i++)
            if (Winged(dragons[i], middle, 0f) is { } body) _coming.Add((body, i == 0 ? 1f : -1f));
        TickArrival(0f);
    }

    internal void EndArrival()
    {
        foreach (var (body, _) in _coming) body.Holder.QueueFree();
        _coming.Clear();
    }

    /// <summary>The angle that is still to go around the middle.</summary>
    private static float AngleLeft(float t)
    {
        // The turning grows and fades evenly, so its integral is a parabola at both ends.
        float end = RingTurn * (TurnedIn - AroundRing) / 2f, round = RingTurn * (AroundRing - AtRing);
        if (t >= TurnedIn) return 0f;
        if (t >= AroundRing) return RingTurn * (TurnedIn - t) * (TurnedIn - t) / (2f * (TurnedIn - AroundRing));
        if (t >= AtRing) return end + RingTurn * (AroundRing - t);
        return end + round + RingTurn * (AtRing - t * t / (2f * AtRing) - AtRing / 2f);
    }

    /// <summary>Where a dragon is after so many seconds: the side of the platform it will hold, turned, and how high above the ground.</summary>
    internal static Vector3 ArrivalAt(Vector3 middle, Vector3 seat, float t)
    {
        t = Math.Clamp(t, 0f, InPlace);
        float near = Mathf.SmoothStep(0f, AtRing + 1.5f, t), inward = Mathf.SmoothStep(AroundRing - .5f, InPlace, t);
        float far = Mathf.Lerp(Mathf.Lerp(FarMeters, RingMeters, near), seat.Length(), inward);
        float high = Mathf.Lerp(Mathf.Lerp(HighMeters, RingHighMeters, near), ArenaFight.FlightMeters, Mathf.SmoothStep(AroundRing - 2f, InPlace, t));
        return middle + seat.Normalized().Rotated(Vector3.Up, -AngleLeft(t)) * far + Vector3.Up * high;
    }

    private void TickArrival(float delta)
    {
        if (_coming.Count == 0) return;
        _came += delta;
        float t = _came;
        string clip = t switch { < 3.5f => DragonFlight.Fly, < 7.5f => DragonFlight.Glide, < 12f => DragonFlight.Fly, < 16f => DragonFlight.Glide, < 22f => DragonFlight.Fly, < 25f => DragonFlight.Glide, < 27.5f => DragonFlight.Fly, _ => DragonFlight.Hover };
        foreach (var (body, side) in _coming)
        {
            Vector3 seat = _across * side, at = ArrivalAt(_ring, seat, t);
            const float dt = .1f;
            Vector3 before = ArrivalAt(_ring, seat, t - dt), after = ArrivalAt(_ring, seat, t + dt);
            Vector3 speed = (after - before) / (2f * dt), pull = (after - at * 2f + before) / (dt * dt);
            // At the end it stands in the air and looks at the other.
            Vector3 inward = -seat.Normalized(), way = new Vector3(speed.X, 0f, speed.Z).Lerp(inward * 5f, Mathf.SmoothStep(TurnedIn, InPlace - 1f, t));
            if (t >= InPlace - 1f) way = inward;
            float yaw = MathF.Atan2(-way.Z, way.X);
            float pace = MathF.Max(1f, new Vector2(speed.X, speed.Z).Length());
            Vector3 right = new Vector3(-way.Z, 0f, way.X).Normalized();
            float settled = Mathf.SmoothStep(TurnedIn, InPlace - 1f, t);
            float roll = Math.Clamp(MathF.Atan(pull.Dot(right) / 9.8f), -.7f, .7f) * (1f - settled);
            float pitch = Math.Clamp(MathF.Atan2(speed.Y, pace), -.45f, .45f) * .8f * (1f - settled);
            body.Holder.Position = at;
            body.Holder.Basis = new Basis(Vector3.Up, yaw) * new Basis(Vector3.Back, pitch) * new Basis(Vector3.Right, roll);
            var player = body.AnimPlayers[0].Player;
            if (player.CurrentAnimation == clip) continue;
            player.SpeedScale = 1f;
            player.Play(clip, .7);
            // Two that beat their wings as one look like copies.
            if (side < 0f) player.Seek(player.GetAnimation(clip).Length * .4);
        }
    }

    /// <summary>The creature itself has come and takes over from the picture of its arrival.</summary>
    private void TakeOver(Actor actor)
    {
        int i = _coming.FindIndex(c => c.Body.Npc.Def.NpcTypeId == actor.Npc.Def.NpcTypeId);
        if (i < 0) return;
        var before = _coming[i].Body;
        _coming.RemoveAt(i);
        if (actor.AnimPlayers.Count > 0 && actor.AnimPlayers[0].Player is var player && before.AnimPlayers[0].Player is var old && old.CurrentAnimation == DragonFlight.Hover && player.CurrentAnimation == DragonFlight.Hover)
            player.Seek(old.CurrentAnimationPosition, true);
        before.Holder.QueueFree();
    }

    /// <summary>A dragon that never lands: its movements are those of flight, and it is drawn above the ground that it stands on, like a bat.</summary>
    private static void GiveWings(Actor actor)
    {
        actor.Splits = false;
        actor.Npc.Hover = ArenaFight.FlightMeters;
        if (actor.AnimPlayers.Count == 0 || !DragonFlight.Teach(actor.AnimPlayers[0].Player, actor.Rig)) return;
        actor.Flies = true;
        var ap = actor.AnimPlayers[0];
        (ap.Clips[AvatarAnimState.Idle], ap.Clips[AvatarAnimState.Walk], ap.Clips[AvatarAnimState.Run]) = (DragonFlight.Hover, DragonFlight.Fly, DragonFlight.Fly);
        (ap.Clips[AvatarAnimState.Attack], ap.Clips[AvatarAnimState.Cast], ap.Clips[AvatarAnimState.Damage]) = (DragonFlight.Strike, DragonFlight.Breath, DragonFlight.Flinch);
        ap.Player.Play(ap.CurrentClip = DragonFlight.Hover, 0);
        ap.Player.Seek(Math.Abs(actor.Npc.Id.GetHashCode()) % 100 / 100.0 * ap.Player.GetAnimation(DragonFlight.Hover).Length, true);
    }

    // ------------------------------------------------------------------------------------------------ the chest

    private Task<Mesh?>? _chest;
    /// <summary>The iron-bound chest that stands in Nagafen's own lair. Null when that zone has not been prepared.</summary>
    private Task<Mesh?> Chest() => _chest ??= EngineWork.Run(() =>
    {
        try
        {
            if (_assetsRoot == null || !EqAssetsIndex.Load(_assetsRoot).Zones.TryGetValue("soldungb", out var lair) || !File.Exists(lair.FileFull)) return null;
            return (Mesh?)ZoneObjectMesh.Read(lair.FileFull, "chest3", Foot * ChestSize);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or System.Text.Json.JsonException or KeyNotFoundException)
        {
            GD.PushWarning($"EverQuest: the dragons' chest cannot be read: {ex.Message}");
            return null;
        }
    });

    /// <summary>A plain one, for a computer without EverQuest's files.</summary>
    private static Mesh PlainChest()
    {
        var mesh = new ArrayMesh();
        var iron = new StandardMaterial3D { AlbedoColor = new Color(.34f, .35f, .38f), Metallic = .3f, Roughness = .5f };
        var bands = new StandardMaterial3D { AlbedoColor = new Color(.16f, .15f, .14f), Metallic = .3f, Roughness = .6f };
        void Box(Vector3 size, Vector3 at, Material look)
        {
            using var arrays = new BoxMesh { Size = size }.GetMeshArrays();
            var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            for (int i = 0; i < points.Length; i++) points[i] += at;
            arrays[(int)Mesh.ArrayType.Vertex] = points;
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, look);
        }
        Box(new(1.7f, .85f, 2.6f), new(0f, .425f, 0f), iron);
        Box(new(1.78f, .35f, 2.68f), new(0f, 1.02f, 0f), iron);
        foreach (float z in new[] { -.95f, 0f, .95f }) Box(new(1.84f, 1.24f, .16f), new(0f, .62f, z), bands);
        return mesh;
    }

    internal bool IsChest(string id) => _corpses.TryGetValue(id, out var body) && body.Holder.Name.ToString().StartsWith("Chest_", StringComparison.Ordinal);

    private void ShowChest(CampCheck.Game.Items.Remains record)
    {
        var mesh = Chest().GetAwaiter().GetResult() ?? PlainChest();
        var bounds = mesh.GetAabb();
        var holder = new Node3D { Name = "Chest_" + record.Id };
        var model = new Node3D { Name = "Model" };
        var part = new MeshInstance3D { Mesh = mesh };
        holder.AddChild(model);
        model.AddChild(part);
        var middle = bounds.GetCenter();
        part.Position = new Vector3(-middle.X, -bounds.Position.Y, -middle.Z);
        var label = new Label3D { Name = "NameLabel", Visible = false };
        holder.AddChild(label);
        AddChild(holder);
        holder.Position = new Vector3(record.X, record.Y, record.Z);
        holder.Rotation = new Vector3(0f, record.Yaw, 0f);
        var template = _models.Get(new NpcDef { ModelCode = "" });
        template.ShapeOf(mesh);
        var npc = new SpawnedNpc { Def = new NpcDef { Id = record.Id, Name = record.Name, ModelCode = record.Model }, WorldX = record.X, WorldY = record.Y, WorldZ = record.Z, IsAlive = false };
        _corpses.Add(record.Id, new Actor { Npc = npc, Holder = holder, Label = label, Model = model, Template = template, HeightMeters = bounds.Size.Y, CenterY = bounds.Size.Y / 2f, Span = bounds.Size.Length() });
        float wait = ChestIn(record.Source);
        if (wait <= 0f) return;
        holder.SetMeta("death_end", (long)Time.GetTicksMsec() + (long)((wait + ChestFallSeconds + 1.5f) * 1000));
        model.Visible = false;
        model.Position = Vector3.Up * ChestFallMeters;
        var fall = holder.CreateTween();
        fall.TweenInterval(wait);
        fall.TweenCallback(Callable.From(() => model.Visible = true));
        fall.TweenProperty(model, "position:y", 0f, ChestFallSeconds).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        // It is heavy: one small jump, then it stays.
        fall.TweenProperty(model, "position:y", .22f, .11f).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        fall.TweenProperty(model, "position:y", 0f, .11f).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
    }
}
