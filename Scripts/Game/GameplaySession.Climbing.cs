using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck;

// How creatures use ladders. The path finder treats a ladder as one more step between two places, and this moves them along it.
// Whoever owns a creature does that. Every game shows the pose by itself for whoever hangs on a ladder. docs/reference/pathfinding.md.
public partial class GameplaySession
{
    /// <summary>As fast as players climb.</summary>
    private const float ClimbSpeed = 3f;

    private sealed class LadderClimb(ZonePaths.Climb ladder, bool up, Vector3 start, Vector3 end)
    {
        internal readonly ZonePaths.Climb Ladder = ladder;
        /// <summary>To the ladder, along it, and off at the other end.</summary>
        internal readonly Vector3[] Points = up ? [ladder.Foot, ladder.Top, ladder.Off, end] : [ladder.Off, ladder.Top, ladder.Foot, end];
        internal int Next;

        /// <summary>False when something has moved it elsewhere, such as a spell or its owner's call.</summary>
        internal bool Holds(Vector3 at)
        {
            Vector3 from = Next == 0 ? start : Points[Next - 1];
            return Geometry3D.GetClosestPointToSegment(at, from, Points[Next]).DistanceTo(at) < 1f;
        }

        /// <summary>The floor at the closer end.</summary>
        internal Vector3 Nearest(Vector3 at) => at.Y - Ladder.Foot.Y > Ladder.Off.Y - at.Y == up ? end : start;
    }

    /// <summary>Pets climb whatever they look like, so that they can keep up.</summary>
    private bool CanClimb(SpawnedNpc npc) => _world.Paths is { Ladders.Count: > 0 } && (Climbers.Has(npc.Def) || PetAt(npc) != null);

    /// <summary>For checks.</summary>
    internal bool IsClimbing(string npcId) => _pursuits.GetValueOrDefault(npcId)?.Climb != null;

    private void StartClimb(SpawnedNpc npc, Pursuit p, ZonePaths.Climb ladder, bool up, Vector3 end)
    {
        p.Climb = new LadderClimb(ladder, up, At(npc), end);
        (p.Falling, p.Holding, p.Crumb, p.Ghost) = (false, false, -1, 0f);
        npc.Swimming = false;
    }

    /// <summary>Goes on along the ladder. Returns the time that is left once it is off.</summary>
    private float ClimbOn(SpawnedNpc npc, Pursuit p, float dt)
    {
        var climb = p.Climb!;
        Vector3 at = At(npc);
        if (!climb.Holds(at))
        {
            p.Climb = null;
            p.Forget();
            return dt;
        }
        float speed = climb.Ladder.Ramp ? ChaseSpeed : ClimbSpeed;
        float move = speed * dt;
        Vector3 before = at;
        while (climb.Next < climb.Points.Length)
        {
            Vector3 next = climb.Points[climb.Next];
            float left = at.DistanceTo(next);
            if (left > move) { at = at.Lerp(next, move / left); move = 0f; break; }
            at = next;
            move -= left;
            climb.Next++;
        }
        Place(npc, at);
        if (!climb.Ladder.Ramp) npc.Yaw = MathF.Atan2(climb.Ladder.Toward.X, climb.Ladder.Toward.Z);
        else if (Planar(at, before) > .01f) npc.Yaw = MathF.Atan2(at.X - before.X, at.Z - before.Z);
        // Climbing is no reason to look for another way.
        p.CheckTimer = 0f;
        p.CheckedAt = at;
        if (climb.Next < climb.Points.Length) return 0f;
        p.Climb = null;
        npc.Swimming = IsWet(at);
        return move / speed;
    }

    /// <summary>Shows who hangs on a ladder, also creatures that the server or another player moves.</summary>
    internal void ShowClimbers()
    {
        if (_world.Paths is not { Ladders: { Count: > 0 } ladders }) return;
        foreach (var npc in Content.Npcs) if (npc.IsAlive && (npc.Busy || npc.IsRemote || npc.Pose == AvatarAnimState.Climb)) Show(npc);
        foreach (var pet in _pets) Show(pet.Npc);
        foreach (var pet in _farPets.Values) Show(pet.Actor);

        void Show(SpawnedNpc npc)
        {
            bool on = false;
            Vector3 at = At(npc);
            foreach (var ladder in ladders) on |= ZonePaths.IsOn(ladder, at);
            // Not someone who stands beside its foot.
            on = on && !npc.Swimming && float.IsNaN(_world.ClosestFloor(at.X, at.Z, at.Y, .25f, float.NaN));
            if (on && npc.Pose == null) npc.Pose = AvatarAnimState.Climb;
            else if (!on && npc.Pose == AvatarAnimState.Climb) npc.Pose = null;
        }
    }
}
