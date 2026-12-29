using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The ships of a zone, sailing by the timetable in <see cref="Sailings"/>. Their decks and hulls are solid. They move in physics
/// steps, before the player does, and are drawn between those steps like the player. docs/reference/boats.md.
/// </summary>
public partial class Ferries : Node3D
{
    internal const uint HullLayer = 32;
    /// <summary>A ship may wait at the start of its leg this long before the timetable has it there, since clocks differ a little.</summary>
    private const double EarlySeconds = 2;
    private const double SnapSeconds = .5;
    /// <summary>The time between two keys of the clips that play once.</summary>
    private const float ClipKeySeconds = .1f;
    private const double BlendSeconds = .3;

    /// <summary>What the models of EverQuest's boats have in common with no other model. Heights and spots are in their own units.</summary>
    /// <param name="Files">The first one that is there is used.</param>
    /// <param name="Bow">Which way along the model's x axis the bow points.</param>
    /// <param name="Spots">Free places on deck: forward, to the side, and up.</param>
    /// <param name="Loose">Materials that nobody can stand on or bump into: sails, spars and wheels.</param>
    /// <param name="Size">Length, height of the deck, and width.</param>
    /// <param name="Plank">How far from the middle a gangplank may begin on deck, the preferred place first, and how far it can reach.</param>
    /// <param name="Rail">A rail between these heights is as solid as the lower one says, so that everyone can jump over it.</param>
    private sealed record Shape(string[] Files, float Bow, Vector3[] Spots, string[] Loose, Vector2 Rail, Clips? Moves, Vector3 Size, Vector3 Plank = default);

    /// <summary>The animations of a ship. The one between rest and sailing plays once, forwards or backwards.</summary>
    /// <param name="Under">Repeats under way.</param>
    /// <param name="Between">Its last key jumps back to its first pose, so it stops one key earlier.</param>
    /// <param name="Leaves">Played forwards it leads from rest to sailing. The Icebreaker's leads from sailing to rest.</param>
    internal sealed record Clips(string Under, string Rests, string Between, bool Leaves);

    private static readonly Dictionary<string, Shape> Shapes = new()
    {
        ["ship"] = new(["world/ship/Characters/ship.gltf"], -1, [new(25, 18, 16.5f), new(25, -18, 16.5f)], ["sail", "arm"], new(19.9f, 22f), null, new(230, 16.4f, 72), new(17, 23.5f, 50)),
        ["els"] = new(["world/ship/Characters/els.gltf"], 1, [new(100, 20, 40.4f), new(100, -20, 40.4f)], ["sail", "spar"], default, new("l02", "p01", "l01", true), new(440, 38, 110), new(48, 38, 112)),
        ["gns"] = new(["world/ship/Characters/gns.gltf"], 1, [new(30, 20, 36.8f), new(30, -20, 36.8f)], ["gnomarm"], default, new("l02", "p01", "l01", false), new(190, 36.8f, 62), new(20, 24, 62)),
        // Two pontoons carry a platform, which is the deck.
        ["launch"] = new(["quarm/timorous/Characters/launch.gltf", "world/l/Characters/erlaunch.gltf"], -1, [new(0, 6, 20.2f), new(0, -6, 20.2f), new(20, 0, 20.2f)], [], default, null, new(80, 20.1f, 28), new(9, 6, 44)),
        ["launchm"] = new(["quarm/timorous/Characters/launchm.gltf", "world/l/Characters/launchf.gltf"], -1, [new(-16, 3, 8.1f), new(-16, -3, 8.1f), new(16, 0, 8.1f), new(0, 0, 20.1f)], [], default, null, new(60, 7.3f, 19), new(5, 5, 34)),
        // The sides are lower than they look, so that everyone can jump out.
        ["boat"] = new(["world/boat/Characters/boat.gltf", "world/global/Characters/boat.gltf"], 1, [new(0, 0, .75f), new(-7, 0, .75f), new(6, 0, .75f)], [], new(2.4f, 5f), null, new(27, .7f, 5.6f)),
    };

    /// <summary>One ship on one of its legs.</summary>
    internal sealed class Ship
    {
        internal required Boat Def { get; init; }
        /// <summary>Set for a small boat that players steer. It has no route.</summary>
        internal SmallBoat? Small { get; init; }
        internal required BoatLeg Leg { get; init; }
        internal required BoatRoute Route { get; init; }
        internal required StaticBody3D Body { get; init; }
        internal required Node3D Look { get; init; }
        /// <summary>The hull without masts and sails, around the ship's own middle, in metres.</summary>
        internal required Aabb Hull { get; init; }
        internal required Vector3[] Spots { get; init; }
        internal CollisionShape3D[] Solids = [];
        internal Vector3 Size;
        internal Vector3 Plank;
        /// <summary>The gangplank of each stop that has one, once somebody has been near.</summary>
        internal readonly Dictionary<BoatStop, (CollisionShape3D Solid, MeshInstance3D Look)[]> Planks = new();
        /// <summary>Steps since it came to rest.</summary>
        internal int Rested;
        internal AnimationPlayer? Moves;
        internal Clips? Clips;
        /// <summary>Whether it was last animated as sailing.</summary>
        internal bool Sails;
        /// <summary>Where it is since the last physics step, and where it was before.</summary>
        internal Transform3D Place, Before;
        /// <summary>From 0, held fast at a pier so that the gangplank fits, to 1, riding the waves.</summary>
        internal float Rides = 1f;
        /// <summary>Where the waves hold it, worked out once a frame.</summary>
        internal ((ulong Frame, Transform3D Drawn) When, Transform3D At)? Floats;
        /// <summary>How high the deck of a sailing ship is, in metres over its own middle.</summary>
        internal float Deck = float.MaxValue;
        internal BoatSpot Spot;
        /// <summary>Whether it is in this zone now.</summary>
        internal bool Here;
        /// <summary>Seconds since it began this leg.</summary>
        internal double Into;

        /// <summary>The stop it lies at, or null under way.</summary>
        internal BoatStop? Stop => Spot.Stop >= 0 ? Leg.Stops[Spot.Stop] : null;
        internal bool IsStill => Spot.Speed <= 0f;
        /// <summary>Where it is drawn in this frame.</summary>
        internal Transform3D Drawn => Before.InterpolateWith(Place, Math.Clamp((float)Engine.GetPhysicsInterpolationFraction(), 0f, 1f));
        internal bool Covers(Vector3 at, float slack) => Hull.Grow(slack).HasPoint(Place.AffineInverse() * at);
        internal float Yaw => YawOf(Place.Basis);
        /// <summary>Metres from its hull.</summary>
        internal float Away(Vector3 at)
        {
            Vector3 local = Place.AffineInverse() * at;
            return local.DistanceTo(local.Clamp(Hull.Position, Hull.End));
        }
    }

    internal static float YawOf(Basis basis) => MathF.Atan2(basis.X.Z, basis.X.X) * -1f;

    internal IEnumerable<Ship> All => _all.Where(s => s.Here);
    /// <summary>Also those that are in other zones now.</summary>
    internal IReadOnlyList<Ship> Fleet => _all;
    /// <summary>The ship that carries the player. It waits at the end of its leg until the player is in the next zone.</summary>
    internal Ship? Carrier { get; set; }
    /// <summary>After every step of the ships, before the player's own.</summary>
    internal event Action? Sailed;

    private readonly List<Ship> _all = new();
    private readonly EqZoneMapper _mapper;
    private readonly float _scale;
    private double _clock = Sailings.Now;

    internal Ferries(EqZoneMapper mapper, string assetsRoot, string zone, float unitScale, ZoneRegions? water = null)
    {
        Name = "Ferries";
        ProcessPhysicsPriority = -10;
        _mapper = mapper;
        // The models are drawn in EverQuest units.
        _scale = unitScale * .1f;
        foreach (Boat boat in Sailings.All.Where(b => Sailings.Sails(b, zone)))
            foreach (BoatLeg leg in boat.Legs.Where(l => l.Zone == zone))
                Launch(boat, leg, assetsRoot);
        _water = water;
        LaunchSmall(zone, assetsRoot);
        foreach (Ship ship in _all.Where(s => s.Small == null)) Steer(ship, true);
    }

    /// <summary>Puts every ship where it is by now. Its zone may have been loaded a while ago.</summary>
    internal void CatchUp()
    {
        _clock = Sailings.Now;
        foreach (Ship ship in _all.Where(s => s.Small == null)) Steer(ship, true);
    }

    private void Launch(Boat boat, BoatLeg leg, string assetsRoot, SmallBoat? small = null)
    {
        Shape shape = Shapes[boat.Model];
        // Not an AnimatableBody3D: that one is a step late, and would push whoever stands on it a second time.
        var body = new StaticBody3D { Name = boat.Name, CollisionLayer = HullLayer, CollisionMask = 0 };
        var look = new Node3D { Name = boat.Name + " look" };
        AddChild(body);
        AddChild(look);
        var turned = Basis.FromEuler(new Vector3(0, shape.Bow < 0 ? MathF.PI : 0, 0)).Scaled(Vector3.One * _scale);
        Node3D model;
        var seen = new List<Vector3>();
        AnimationPlayer? moves = null;
        var faces = new List<Vector3>();
        string? file = shape.Files.Select(f => Path.Combine([assetsRoot, .. f.Split('/')])).FirstOrDefault(File.Exists);
        string error = "it is not in the EverQuest files";
        if (file != null && EqGltfLoader.LoadScene(file, 0, null, null, out error, 0, shape.Moves is { } c ? [c.Under, c.Rests, c.Between] : ["-"]) is { } scene)
        {
            model = scene;
            moves = NearMobTemplate.FindFirst<AnimationPlayer>(scene);
            foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(scene))
            {
                Collect(part, scene, shape, faces);
                // With the sides as high as they look.
                if (small != null) Collect(part, scene, shape with { Rail = default }, seen);
            }
        }
        else
        {
            GD.PushWarning($"EverQuest: {boat.Name} has no model: {error}");
            // A raft of the ship's size, for computers without the model.
            var raft = new BoxMesh { Size = new Vector3(shape.Size.X, shape.Size.Y, shape.Size.Z), Material = new StandardMaterial3D { AlbedoColor = new Color(.42f, .29f, .17f), Roughness = .9f } };
            model = new Node3D();
            model.AddChild(new MeshInstance3D { Mesh = raft, Position = Vector3.Up * shape.Size.Y / 2f });
            faces.AddRange(raft.GetFaces().Select(v => v + Vector3.Up * shape.Size.Y / 2f));
        }
        model.Transform = new Transform3D(turned, Vector3.Zero) * model.Transform;
        look.AddChild(model);
        var hull = new Aabb(turned * faces[0], Vector3.Zero);
        for (int i = 0; i < faces.Count; i++) hull = hull.Expand(faces[i] = turned * faces[i]);
        if (small != null && BoatLid.Over(seen.Select(v => turned * v).ToList(), LidUnits * _scale) is { } lid) look.AddChild(lid);
        var concave = new ConcavePolygonShape3D { BackfaceCollision = true };
        concave.SetFaces(faces.ToArray());
        var solid = new CollisionShape3D { Name = "Hull", Shape = concave };
        body.AddChild(solid);
        if (moves != null)
            foreach (string name in moves.GetAnimationList())
            {
                var clip = moves.GetAnimation(name);
                bool once = name == shape.Moves?.Between;
                clip.LoopMode = once ? Animation.LoopModeEnum.None : Animation.LoopModeEnum.Linear;
                if (once) clip.Length -= ClipKeySeconds;
            }
        _all.Add(new Ship
        {
            Small = small, Def = boat, Leg = leg, Route = new BoatRoute(boat, leg), Body = body, Look = look, Hull = hull, Solids = [solid], Moves = moves, Clips = shape.Moves, Size = shape.Size * _scale, Deck = small == null ? shape.Size.Y * _scale : float.MaxValue, Plank = shape.Plank * _scale,
            // In front of the bow is +x here, whatever the model says.
            Spots = shape.Spots.Select(s => new Vector3(s.X, s.Z, s.Y) * _scale).ToArray(),
        });
    }

    /// <summary>The triangles of one part of a model, in the model's own space. Parts that move stay out of it.</summary>
    private static void Collect(MeshInstance3D part, Node3D scene, Shape shape, List<Vector3> faces)
    {
        if (part.Mesh is not { } mesh) return;
        var place = Transform3D.Identity;
        for (Node3D? at = part; at != null && at != scene; at = at.GetParent() as Node3D) place = at.Transform * place;
        Transform3D[]? bones = null;
        if (part.Skin is { } skin && part.GetNodeOrNull<Skeleton3D>(part.Skeleton) is { } rig)
        {
            bones = new Transform3D[skin.GetBindCount()];
            for (int b = 0; b < bones.Length; b++)
            {
                int bone = skin.GetBindBone(b) is >= 0 and var known ? known : rig.FindBone(skin.GetBindName(b));
                bones[b] = bone < 0 ? Transform3D.Identity : rig.GetBoneGlobalRest(bone) * skin.GetBindPose(b);
            }
            // A skinned part lies where its skeleton is.
            place = Transform3D.Identity;
            for (Node3D? at = rig; at != null && at != scene; at = at.GetParent() as Node3D) place = at.Transform * place;
        }
        for (int s = 0; s < mesh.GetSurfaceCount(); s++)
        {
            string material = (mesh.SurfaceGetMaterial(s) ?? part.GetSurfaceOverrideMaterial(s))?.ResourceName ?? "";
            if (shape.Loose.Any(l => material.Contains(l, StringComparison.OrdinalIgnoreCase))) continue;
            var data = mesh.SurfaceGetArrays(s);
            if (data.Count == 0) continue;
            Vector3[] v = data[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            int[] order = data[(int)Mesh.ArrayType.Index].AsInt32Array();
            if (bones != null)
            {
                int[] joints = data[(int)Mesh.ArrayType.Bones].AsInt32Array();
                float[] weights = data[(int)Mesh.ArrayType.Weights].AsFloat32Array();
                int each = joints.Length / Math.Max(1, v.Length);
                for (int i = 0; i < v.Length; i++)
                {
                    var sum = Vector3.Zero;
                    for (int k = 0; k < each; k++)
                        if (weights[i * each + k] > 0f) sum += bones[joints[i * each + k]] * v[i] * weights[i * each + k];
                    v[i] = sum;
                }
            }
            for (int i = 0; i < v.Length; i++)
            {
                v[i] = place * v[i];
                if (v[i].Y > shape.Rail.X && v[i].Y <= shape.Rail.Y) v[i].Y = shape.Rail.X;
            }
            if (order.Length == 0) faces.AddRange(v.Take(v.Length / 3 * 3));
            else faces.AddRange(order.Select(i => v[i]));
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        // Smoother than reading the clock, which runs unevenly from one step to the next.
        _clock += delta;
        double late = Sailings.Now - _clock;
        _clock += Math.Abs(late) > SnapSeconds ? late : late * Math.Min(1, delta);
        _steps++;
        foreach (Ship ship in _all)
            if (ship.Small == null) Steer(ship, false);
            else Row(ship, (float)delta);
        foreach (Ship ship in _all) ShowPlank(ship);
        Sailed?.Invoke();
    }

    // ------------------------------------------------------------------------------------------------ gangplanks

    private const float PlankWidth = 1.5f, RailMeters = 1.6f, PlankSeenMeters = 150f;
    private static readonly StandardMaterial3D PlankWood = new() { AlbedoColor = new Color(.36f, .25f, .15f), Roughness = .95f };

    /// <summary>The piers lie higher than the decks, by more than anyone can jump. So a plank leads across while the ship lies there.</summary>
    private void ShowPlank(Ship ship)
    {
        var stop = ship.Here && ship.IsStill ? ship.Stop : null;
        foreach (var (at, laid) in ship.Planks)
            foreach (var (solid, look) in laid)
                if (solid.Disabled == (at == stop)) (solid.Disabled, look.Visible) = (at != stop, at == stop);
        // The rays only meet a hull some steps after it was put there.
        ship.Rested = stop != null && ship.Before == ship.Place ? ship.Rested + 1 : 0;
        if (ship.Rested < 5 || stop?.Pier is not [var x, var y, var z] || ship.Plank == default || ship.Planks.ContainsKey(stop)) return;
        Vector3 pier = _mapper.ToWorld(x, y, z);
        if (GetViewport()?.GetCamera3D() is { } eye && eye.GlobalPosition.DistanceTo(pier) > PlankSeenMeters) return;
        ship.Planks[stop] = LayPlank(ship, ship.Place.AffineInverse() * pier);
    }

    /// <summary>One plank to the pier, or two where the ship's rail is in the way: one up to it and one on from there.</summary>
    private (CollisionShape3D, MeshInstance3D)[] LayPlank(Ship ship, Vector3 pier)
    {
        float side = MathF.Sign(pier.Z);
        var space = GetWorld3D().DirectSpaceState;
        Vector3? Hit(Vector3 from, Vector3 to, uint layers)
        {
            using var query = PhysicsRayQueryParameters3D.Create(ship.Place * from, ship.Place * to, layers);
            var hit = space.IntersectRay(query);
            return hit.Count == 0 ? null : ship.Place.AffineInverse() * hit["position"].AsVector3();
        }
        foreach (float start in new[] { ship.Plank.X, ship.Plank.Y })
            for (int i = 0; i < 60; i++)
            {
                float x = pier.X + (i % 2 == 0 ? .5f : -.5f) * (i + 1) / 2;
                if (MathF.Abs(x) > ship.Size.X * .4f) continue;
                if (Span(ship, x, side, start, Hit) is not { } line) continue;
                return line.Zip(line.Skip(1), (from, to) => Nail(ship, from, to)).ToArray();
            }
        return [];
    }

    /// <summary>From the deck over the rail to the nearest edge of the pier, if a person fits through on the way.</summary>
    private Vector3[]? Span(Ship ship, float x, float side, float start, Func<Vector3, Vector3, uint, Vector3?> hit)
    {
        float deck = ship.Size.Y;
        Vector3 inside = new(x, deck, side * start);
        if (hit(inside + Vector3.Up * 2f, inside + Vector3.Down * .5f, HullLayer) is not { } foot || foot.Y > deck + .7f) return null;
        Vector3? edge = null;
        for (float far = start + .9f; far <= ship.Plank.Z && edge == null; far += .3f)
        {
            Vector3 outside = new(x, deck, side * far);
            edge = hit(outside + Vector3.Up * 4.5f, outside + Vector3.Down * 2.5f, 1);
            // The ground under water is no place to go ashore.
            if (edge is { } low && _water?.Contains(ship.Place * low + Vector3.Up * .1f) == true) edge = null;
        }
        if (edge is not { } top) return null;
        top += new Vector3(0, .12f, side * .35f);
        foot.Y += .04f;
        Vector3? over = null;
        float most = .05f, wide = PlankWidth / 2f;
        for (float at = foot.Z; (top.Z - at) * side > 0; at += side * .1f)
            foreach (float across in new[] { -wide, 0, wide })
            {
                var point = foot.Lerp(top, (at - foot.Z) / (top.Z - foot.Z));
                if (hit(new(x + across, MathF.Max(point.Y, deck) + RailMeters, at), new(x + across, point.Y, at), HullLayer) is not { } rail || rail.Y - point.Y <= most) continue;
                most = rail.Y - point.Y;
                over = rail with { X = x, Y = rail.Y + .06f };
            }
        Vector3[] line = over is { } bend ? [foot, bend, top] : [foot, top];
        for (int i = 1; i < line.Length; i++)
        {
            Vector3 step = line[i] - line[i - 1];
            if (MathF.Abs(step.Y) > MathF.Abs(step.Z) * 1.2f) return null;
            foreach (float across in new[] { -wide, 0, wide })
                foreach (float height in new[] { .9f, 1.7f })
                    if (hit(line[i - 1] + new Vector3(across, height, 0), line[i] + new Vector3(across, height, 0), 1 | ZoneDoors.SolidLayer | HullLayer) != null) return null;
        }
        return line;
    }

    private static (CollisionShape3D, MeshInstance3D) Nail(Ship ship, Vector3 from, Vector3 to)
    {
        Vector3 along = (to - from).Normalized(), right = Vector3.Up.Cross(along).Normalized();
        var place = new Transform3D(new Basis(right, along.Cross(right), along), (from + to) / 2f);
        var size = new Vector3(PlankWidth, .1f, from.DistanceTo(to));
        var solid = new CollisionShape3D { Name = "Plank", Shape = new BoxShape3D { Size = size }, Transform = place, Disabled = true };
        var look = new MeshInstance3D { Name = "Plank", Mesh = new BoxMesh { Size = size, Material = PlankWood }, Transform = place, Visible = false };
        ship.Body.AddChild(solid);
        ship.Look.AddChild(look);
        return (solid, look);
    }

    /// <summary>Puts every ship where it belongs at once, after a while without steps.</summary>
    internal void Settle()
    {
        _clock = Sailings.Now;
        foreach (Ship ship in _all.Where(s => s.Small == null)) Steer(ship, true);
    }

    private void Steer(Ship ship, bool jump)
    {
        bool was = ship.Here;
        double into = Sailings.Into(ship.Def, ship.Leg, _clock), end = ship.Leg.End;
        // It is early rather than long gone.
        if (into > end && ship != Carrier && ship.Def.Period - into < EarlySeconds) into = 0;
        ship.Here = into < end || ship.Def.StaysInZone || ship == Carrier;
        ship.Into = into;
        if (ship.Here)
        {
            ship.Spot = ship.Route.At(Math.Min(into, end));
            // The bow points along the local +x.
            var basis = new Basis(Vector3.Up, CampCheck.GameplaySession.YawOf(ship.Spot.Heading) - MathF.PI / 2f);
            var place = new Transform3D(basis, _mapper.ToWorld(ship.Spot.X, ship.Spot.Y, ship.Spot.Z));
            ship.Before = jump || !was ? place : ship.Place;
            ship.Place = place;
            if (ship.Body.Transform != place) ship.Body.Transform = place;
            Animate(ship, jump || !was);
        }
        if (was == ship.Here && !jump) return;
        ship.Look.Visible = ship.Here;
        foreach (var solid in ship.Solids) solid.Disabled = !ship.Here;
    }

    /// <summary>Sets sail or comes to rest once, and then keeps to the clip for it. A ship that turns up under way sails already.</summary>
    private static void Animate(Ship ship, bool atOnce)
    {
        if (ship.Moves is not { } moves || ship.Clips is not { } clips) return;
        bool sails = !ship.IsStill;
        if (sails == ship.Sails && !atOnce && moves.IsPlaying()) return;
        ship.Sails = sails;
        string clip = sails ? clips.Under : clips.Rests;
        if (!moves.HasAnimation(clip)) return;
        moves.ClearQueue();
        if (atOnce || !moves.HasAnimation(clips.Between))
        {
            moves.Play(clip, atOnce ? 0 : 1.5);
            return;
        }
        if (sails == clips.Leaves) moves.Play(clips.Between, BlendSeconds);
        else moves.PlayBackwards(clips.Between, BlendSeconds);
        moves.SetBlendTime(clips.Between, clip, BlendSeconds);
        moves.Queue(clip);
    }

    public override void _Process(double delta)
    {
        foreach (Ship ship in _all)
            if (ship.Here)
            {
                ship.Rides = Mathf.MoveToward(ship.Rides, ship.IsStill && ship.Stop?.Pier != null ? 0f : 1f, (float)delta / 4f);
                ship.Look.Transform = Afloat(ship);
            }
    }

    internal Func<Sea?>? Sea { get; set; }

    /// <summary>Where it is drawn on the waves. Decks, hulls and everybody on them stay on calm water for all rules.</summary>
    private Transform3D Afloat(Ship ship)
    {
        // Everybody on deck asks as well.
        var now = (Engine.GetProcessFrames(), ship.Drawn);
        if (ship.Floats is not { } known || known.When != now)
            ship.Floats = known = (now, ship.Rides > 0f && Sea?.Invoke()?.Afloat(ship.Drawn, ship.Hull, ship.Deck) is { } ride ? ship.Drawn.InterpolateWith(ride, ship.Rides) : ship.Drawn);
        return known.At;
    }

    /// <summary>How far the waves hold a place on deck above where it is on calm water.</summary>
    /// <param name="at">In the ship's own space.</param>
    internal float LiftOn(Ship ship, Vector3 at) => (Afloat(ship) * at).Y - (ship.Drawn * at).Y;

    /// <summary>The ship under somebody's feet, unless they stand on something else.</summary>
    /// <param name="land">They stand on something else.</param>
    internal Ship? Under(Vector3 feet, float reach, uint others, out bool land)
    {
        land = false;
        if (!All.Any(s => s.Covers(feet, 1f))) return null;
        using var query = PhysicsRayQueryParameters3D.Create(feet + Vector3.Up * .5f, feet + Vector3.Down * reach, HullLayer | others);
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (hit.Count == 0) return null;
        var under = _all.FirstOrDefault(s => s.Here && s.Body.GetRid() == hit["rid"].AsRid());
        land = under == null;
        return under;
    }

    /// <summary>A free place on deck, near to somebody who comes aboard.</summary>
    internal Vector3 SpotOn(Ship ship, Vector3 from) => ship.Spots.Select(s => ship.Place * s).MinBy(s => s.DistanceSquaredTo(from));

    /// <summary>The ship under the pointer, unless something stands in front of it.</summary>
    internal Ship? Pick(Camera3D camera, Vector2 screen)
    {
        Vector3 origin = camera.ProjectRayOrigin(screen), ray = camera.ProjectRayNormal(screen);
        return Hit(origin, ray, camera.Far);
    }

    internal Ship? Hit(Vector3 origin, Vector3 ray, float far)
    {
        using var query = PhysicsRayQueryParameters3D.Create(origin, origin + ray * far, 1 | ZoneDoors.SolidLayer | HullLayer);
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (hit.Count > 0 && _all.FirstOrDefault(s => s.Here && s.Body.GetRid() == hit["rid"].AsRid()) is { } ship) return ship;
        // A boat on a wave is seen somewhere else than where its hull is.
        float reach = hit.Count == 0 ? far : origin.DistanceTo(hit["position"].AsVector3()) + .5f;
        foreach (var small in All.Where(s => s.Small != null && s.Away(origin) < 150f))
        {
            var back = small.Place * Afloat(small).AffineInverse();
            using var again = PhysicsRayQueryParameters3D.Create(back * origin, back * (origin + ray * reach), HullLayer);
            if (GetWorld3D().DirectSpaceState.IntersectRay(again) is { Count: > 0 } seen && seen["rid"].AsRid() == small.Body.GetRid()) return small;
        }
        return null;
    }
}
