using CampCheck.Shared;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck;

// How creatures ride lifts: when no way leads to their goal on foot, they walk to a lift, call it, step on, ride and step off.
// Whoever owns the creatures does this, so the server in a shared zone. docs/reference/doors.md.
public partial class GameplaySession
{
    /// <summary>A lift of this zone in world meters.</summary>
    internal sealed record Lift(int Id, bool Inverted, Vector3 Deck, Vector3 Low, Vector3 Top, Vector3 High)
    {
        internal float Rise => Top.Y - Deck.Y;
        internal Vector3 DeckAt(float height) => Deck.Lerp(Top, height);
        internal Vector3 Beside(bool top) => top ? High : Low;
    }

    internal sealed class LiftRide(Lift lift, bool up)
    {
        internal readonly Lift Lift = lift;
        internal readonly bool Up = up;
        internal bool Aboard, Leaving;
        internal float Time;
    }

    /// <summary>Seconds beyond the way there and the ride itself after which a creature gives up on a lift.</summary>
    private const float LiftPatience = 45f;
    private const float LiftPause = 10f;
    /// <summary>How far away a lift may be that a creature takes down.</summary>
    private const float LiftDownMeters = 40f;

    private Lift[]? _lifts;

    internal IReadOnlyList<Lift> Lifts => _lifts ??= FindLifts();

    private Lift[] FindLifts()
    {
        if (_mapper is not { } map) return [];
        Vector3 World(float[] at) => map.ToWorld(at[0], at[1], at[2]);
        var spots = JoinedZones.Find(_world.ZoneCode) is not { } joined ? LiftSpot.All.Where(s => s.Zone == _world.ZoneCode).ToList() : joined.Parts.SelectMany(p =>
        {
            float[] Moved(float[] at) => [at[0] + p.ShiftX, at[1] + p.ShiftY, at[2] + p.ShiftZ];
            return LiftSpot.All.Where(s => s.Zone == p.Code).Select(s => s with { Zone = joined.Code, Id = joined.Number(p, s.Id), Deck = Moved(s.Deck), Low = Moved(s.Low), Top = Moved(s.Top), High = Moved(s.High) });
        }).ToList();
        if (spots.Count == 0) return [];
        return [.. from def in ZoneDoorData.Load(_world.ZoneCode)
                   where def.Kind == DoorKind.Lift && def.Present && !def.IsLocked
                   from spot in spots
                   where spot.Id == def.Id
                   select new Lift(def.Id, def.Inverted, World(spot.Deck), World(spot.Low), World(spot.Top), World(spot.High))];
    }

    /// <summary>For checks: another set of lifts than the zone has.</summary>
    internal void SetLiftsForTest(params Lift[] lifts) => _lifts = lifts;

    internal LiftRide? RideOf(string npcId) => _pursuits.GetValueOrDefault(npcId)?.Ride;

    private (float Height, bool Moves)? LiftAt(Lift lift)
    {
        if (IsServer) return Ear?.LiftAt(lift.Id);
        return Doors is { Ask: null } doors && doors.Find(lift.Id) is { } door ? (lift.Inverted ? 1f - door.Moved : door.Moved, door.IsMoving) : null;
    }

    private void SendLift(Lift lift, bool up)
    {
        bool open = up != lift.Inverted;
        if (IsServer) Ear?.UseDoor(lift.Id, open);
        else Doors?.Force(lift.Id, open);
    }

    /// <summary>The lift that leads from here toward the goal's height with the least walking.</summary>
    private LiftRide? FindRide(Vector3 at, Vector3 goal)
    {
        LiftRide? best = null;
        float shortest = float.MaxValue;
        foreach (Lift lift in Lifts)
        {
            bool up = goal.Y > at.Y;
            Vector3 from = lift.Beside(!up), to = lift.Beside(up);
            // On the level of one end, going to the level of the other. The ground around Kelethin is hilly.
            if (MathF.Abs(at.Y - from.Y) > lift.Rise * .5f || MathF.Abs(goal.Y - to.Y) > lift.Rise * .5f || LiftAt(lift) == null) continue;
            // Down it rather jumps than running across the city.
            if (!up && Planar(at, from) > LiftDownMeters) continue;
            float walk = Planar(at, from) + Planar(to, goal);
            if (walk < shortest) (best, shortest) = (new LiftRide(lift, up), walk);
        }
        return best;
    }

    /// <summary>Takes a lift toward the goal when nothing else leads there. False while the creature has to walk.</summary>
    /// <param name="followTrail">The goal is the player, so the way they went counts more than a lift they did not take.</param>
    private bool TakeLift(SpawnedNpc npc, Pursuit p, Vector3 goal, float speed, float dt, bool followTrail = false)
    {
        if (p.NoLift > 0f) p.NoLift -= dt;
        Vector3 at = At(npc);
        if (p.Ride == null)
        {
            if (!p.CutOff || p.NoLift > 0f || p.Falling || npc.Def.IsAquatic || _world.Paths == null || ZonePaths.IsOff || Lifts.Count == 0) return false;
            p.Ride = FindRide(at, goal);
            if (p.Ride != null && followTrail && WentAnotherWay(at, p.Ride.Lift)) p.Ride = null;
            if (p.Ride == null) { p.NoLift = 2f; return false; }
            p.Ride.Time = -Planar(at, p.Ride.Lift.Beside(!p.Ride.Up)) / MathF.Max(speed, 1f) * 2f - p.Ride.Lift.Rise;
            p.Forget();
            p.Crumb = -1;
            p.Ghost = 0f;
        }
        LiftRide ride = p.Ride;
        Lift lift = ride.Lift;
        Vector3 from = lift.Beside(!ride.Up), to = lift.Beside(ride.Up);
        ride.Time += dt;
        if (LiftAt(lift) is not { } state || ride.Time > LiftPatience) return GiveUp();
        bool here = !state.Moves && state.Height == (ride.Up ? 0f : 1f), there = !state.Moves && state.Height == (ride.Up ? 1f : 0f);
        // Standing and riding are no reason to look for another way.
        p.CheckTimer = 0f;
        p.CheckedAt = at;

        if (!ride.Aboard)
        {
            // Whoever it is after came back.
            if (MathF.Abs(goal.Y - from.Y) < MathF.Abs(goal.Y - to.Y)) { p.Ride = null; p.Forget(); return false; }
            if (p.Falling || Planar(at, from) > .5f || MathF.Abs(at.Y - from.Y) > StepMeters * 2f)
            {
                Travel(npc, p, from, speed, dt, false, 0f);
                return !p.CutOff || GiveUp();
            }
            if (!here)
            {
                Face(npc, lift.Deck);
                if (there) SendLift(lift, !ride.Up);
                return true;
            }
            ride.Aboard = true;
            // The lower end can be under water, as in the Acrylia Caverns.
            npc.Swimming = false;
            p.Forget();
        }

        if (there) ride.Leaving = true;
        Vector3 deck = lift.DeckAt(state.Height), next = ride.Leaving ? to : deck;
        float left = Planar(at, next);
        if (left > .05f)
        {
            Face(npc, next);
            float part = MathF.Min(1f, speed * dt / left);
            Place(npc, new Vector3(Mathf.Lerp(at.X, next.X, part), Mathf.Lerp(at.Y, next.Y, part), Mathf.Lerp(at.Z, next.Z, part)));
            return true;
        }
        if (ride.Leaving)
        {
            Place(npc, to);
            p.Ride = null;
            p.NoLift = LiftPause;
            p.Forget();
            return true;
        }
        if (here) SendLift(lift, ride.Up);
        return true;

        bool GiveUp()
        {
            StepOff(npc);
            p.NoLift = LiftPause * 2f;
            p.Forget();
            return false;
        }
    }

    /// <summary>Whether the player walked from near here to where they are without passing the lift. A trail with a gap, after a spell for example, leads nowhere.</summary>
    private bool WentAnotherWay(Vector3 at, Lift lift)
    {
        int first = FindTrail(at) - _trailStart;
        if (first < 0) return false;
        for (int i = first; i < _trail.Count; i++)
        {
            if (Planar(_trail[i], lift.Deck) < 4f) return false;
            if (i > first && (Planar(_trail[i], _trail[i - 1]) > 5f || _trail[i].Y - _trail[i - 1].Y > 3f)) return false;
        }
        return true;
    }

    /// <summary>Lifts take along whoever stands on them, also those who fight, cast or cannot move.</summary>
    private void CarryRiders()
    {
        foreach (var (id, p) in _pursuits)
        {
            if (p.Ride is not { Aboard: true, Leaving: false } ride || LiftAt(ride.Lift) is not { } state || Content.FindNpc(id) is not { IsAlive: true } npc) continue;
            Vector3 at = At(npc);
            Place(npc, at with { Y = ride.Lift.DeckAt(state.Height).Y });
        }
    }

    /// <summary>The floor beside the nearer end of the lift or ladder that it is on, or null.</summary>
    private Vector3? OffLift(SpawnedNpc npc)
        => _pursuits.GetValueOrDefault(npc.Id)?.Climb is { } climb ? climb.Nearest(At(npc)) : _pursuits.GetValueOrDefault(npc.Id)?.Ride is { Aboard: true, Lift: { } lift } ? lift.Beside(npc.WorldY - lift.Deck.Y > lift.Rise * .5f) : null;

    /// <summary>Ends the ride at once. Nobody stays behind in the air, dead or alive.</summary>
    private void StepOff(SpawnedNpc npc)
    {
        if (OffLift(npc) is { } floor) Place(npc, floor);
        if (_pursuits.TryGetValue(npc.Id, out Pursuit? p)) (p.Ride, p.Climb) = (null, null);
    }
}
