using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

// The small boats that players steer themselves. Whoever steers one moves it here, everyone else follows what the server says about it.
public partial class Ferries
{
    /// <summary>In EverQuest units a second: the walking speed that the database gives these boats. Spells that make the rower faster count.</summary>
    internal const float RowSpeed = 11.6f;
    private const float RowTurn = 50f * MathF.PI / 180f, RowRamp = 1.2f, Astern = .5f;
    /// <summary>So much of it is under water that the floor stays just dry.</summary>
    private const float DraftUnits = .6f;
    /// <summary>The height of the sheet that keeps the sea out of the picture of the floor: 15 cm over the water, under the rim.</summary>
    internal const float LidUnits = DraftUnits + .5f;
    private const float SnapMeters = 10f, SlideMeters = .05f;

    internal sealed class SmallBoat
    {
        internal required byte Number { get; init; }
        internal required Transform3D Berth { get; init; }
        /// <summary>Where it belongs, afloat and clear of the shore. Null until the zone's ground is there to be measured.</summary>
        internal Transform3D? Home;
        internal ushort Rower;
        /// <summary>The player steers it: to the left and ahead, from -1 to 1. Null when they don't.</summary>
        internal Vector2? Helm;
        /// <summary>What walking faster does for the boat.</summary>
        internal float Haste = 1f;
        /// <summary>In metres a second, ahead or astern.</summary>
        internal float Speed;
        internal RowedBoat Told = new(0, 0, true);
        internal float Since;
    }

    private ZoneRegions? _water;
    private int _steps;

    internal Ship? Small(int number) => _all.FirstOrDefault(s => s.Small?.Number == number);

    private void LaunchSmall(string zone, string assetsRoot)
    {
        var places = Sailings.SmallBoats(zone);
        for (int i = 0; i < places.Length; i++)
        {
            var (x, y, z, h) = (places[i][0], places[i][1], places[i][2], places[i][3]);
            var leg = new BoatLeg(zone, 0, z, [x, y], [new BoatStop(0, 0, 0, h)]);
            var basis = new Basis(Vector3.Up, CampCheck.GameplaySession.YawOf(h) - MathF.PI / 2f);
            Launch(new Boat("the small boat", "boat", 0, RowSpeed, 1, [leg]), leg, assetsRoot, new SmallBoat { Number = (byte)i, Berth = new Transform3D(basis, _mapper.ToWorld(x, y, z)) });
            var ship = _all[^1];
            ship.Here = true;
            ship.Spot = new BoatSpot(x, y, z, h, 0, -1);
            Put(ship, ship.Small!.Berth, true);
        }
    }

    private static void Put(Ship ship, Transform3D place, bool jump)
    {
        ship.Before = jump ? place : ship.Place;
        ship.Place = place;
        if (ship.Body.Transform != place) ship.Body.Transform = place;
    }

    private void Row(Ship ship, float dt)
    {
        var small = ship.Small!;
        if (small.Home is not { } home)
        {
            // The rays meet nothing until the ground has been through a step.
            if (_steps < 5) return;
            small.Home = home = BerthOf(ship);
            if (small.Told.Home) { Put(ship, home, true); return; }
        }
        if (small.Helm is { } helm)
        {
            float full = RowSpeed * _scale * small.Haste, most = helm.Y < 0 ? full * Astern : full;
            small.Speed = Mathf.MoveToward(small.Speed, helm.Y * most, full * dt / RowRamp);
            var turned = new Transform3D(new Basis(Vector3.Up, ship.Yaw + helm.X * RowTurn * dt), ship.Place.Origin);
            int trouble = Trouble(ship, ship.Place, HullLayer);
            bool Fits(Transform3D to) => Trouble(ship, to, HullLayer) is var then && (then == 0 || then <= trouble);
            if (helm.X == 0f) turned = ship.Place;
            else if (!Fits(turned))
            {
                // Close to a shore the hull slides off a little as it comes around.
                var aside = new[] { turned.Basis.Z, -turned.Basis.Z, turned.Basis.X, -turned.Basis.X }.Select(way => turned.Translated(way * SlideMeters)).Where(Fits).Take(1).ToArray();
                turned = aside.Length > 0 ? aside[0] : ship.Place;
            }
            var moved = turned.Translated(turned.Basis.X * small.Speed * dt);
            if (small.Speed != 0f && !Fits(moved)) (moved, small.Speed) = (turned, 0f);
            Put(ship, moved, false);
        }
        else if (small.Told.Home) Put(ship, home, ship.Place != home);
        else
        {
            // Where it has got to since the server last heard of it.
            small.Since = Math.Min(small.Since + dt, 1f);
            var told = small.Told;
            small.Speed = told.Speed;
            var basis = new Basis(Vector3.Up, told.Yaw);
            var to = new Transform3D(basis, new Vector3(told.X, home.Origin.Y, told.Z) + basis.X * told.Speed * Math.Min(small.Since, .3f));
            bool far = ship.Place.Origin.DistanceTo(to.Origin) > SnapMeters;
            if (!far && !ship.Place.IsEqualApprox(to))
            {
                float part = 1f - MathF.Exp(-9f * dt);
                to = new Transform3D(new Basis(Vector3.Up, Mathf.LerpAngle(ship.Yaw, told.Yaw, part)), ship.Place.Origin.Lerp(to.Origin, part));
            }
            Put(ship, to, far);
        }
        ship.Spot = ship.Spot with { Speed = MathF.Abs(small.Speed) / _scale };
    }

    /// <summary>What the server, or the private world, says about a small boat.</summary>
    internal void Tell(RowedBoat told)
    {
        if (Small(told.Boat)?.Small is not { } small) return;
        (small.Told, small.Rower, small.Since) = (told, told.Rower, 0f);
    }

    /// <summary>The nearest place to its berth where it floats free, which is the same in every game.</summary>
    private Transform3D BerthOf(Ship ship)
    {
        var berth = ship.Small!.Berth;
        for (float far = 0; far <= 24f; far += 1.5f)
            for (int i = 0; i < (far == 0 ? 1 : 16); i++)
            {
                Vector3 at = berth.Origin + Vector3.Right.Rotated(Vector3.Up, i * Mathf.Tau / 16) * far;
                if (Surface(at) is not { } top) continue;
                var place = berth with { Origin = at with { Y = top - DraftUnits * _scale } };
                if (Trouble(ship, place, 0) == 0) return place;
            }
        GD.PushWarning($"EverQuest: a small boat has no water at {berth.Origin}");
        return berth;
    }

    private float? Surface(Vector3 at)
    {
        if (_water == null) return null;
        for (float up = 5f; up > -5f; up -= .05f)
        {
            if (!_water.Contains(at + Vector3.Up * up)) continue;
            // Exactly, since the floor is only 2 cm above it.
            float wet = up, dry = up + .05f;
            for (int i = 0; i < 6; i++)
            {
                float middle = (wet + dry) / 2f;
                if (_water.Contains(at + Vector3.Up * middle)) wet = middle; else dry = middle;
            }
            return at.Y + wet;
        }
        return null;
    }

    /// <summary>For the checks: how far from its place it can be steered, up to a limit, in steps of a metre and eighths of a turn.</summary>
    internal float Roams(Ship ship, float limit)
    {
        var home = ship.Small!.Home!.Value;
        var seen = new HashSet<(int X, int Z)> { (0, 0) };
        var open = new Queue<(int X, int Z)>(seen);
        float farthest = 0;
        while (open.TryDequeue(out var at) && farthest < limit)
            foreach (var next in new[] { (at.X + 1, at.Z), (at.X - 1, at.Z), (at.X, at.Z + 1), (at.X, at.Z - 1) })
            {
                if (!seen.Add(next)) continue;
                var origin = home.Origin + new Vector3(next.Item1, 0, next.Item2);
                if (!Enumerable.Range(0, 8).Any(i => Trouble(ship, new Transform3D(new Basis(Vector3.Up, i * Mathf.Tau / 8), origin), 0) == 0)) continue;
                farthest = MathF.Max(farthest, origin.DistanceTo(home.Origin));
                open.Enqueue(next);
            }
        return farthest;
    }

    /// <summary>How many spots around the hull are out of the water or behind something solid.</summary>
    private int Trouble(Ship ship, Transform3D place, uint others)
    {
        float length = ship.Hull.Size.X / 2f, side = ship.Hull.Size.Z / 2f, middle = ship.Hull.GetCenter().X, top = DraftUnits * _scale;
        int bad = 0;
        var space = GetWorld3D().DirectSpaceState;
        uint solids = 1 | ZoneDoors.SolidLayer | others;
        bool Blocked(Vector3 from, Vector3 to)
        {
            using var query = PhysicsRayQueryParameters3D.Create(place * from, place * to, solids, [ship.Body.GetRid()]);
            query.HitBackFaces = true;
            return space.IntersectRay(query).Count > 0;
        }
        foreach (var (along, across) in new[] { (1f, 0f), (-1f, 0f), (.4f, 1f), (.4f, -1f), (-.4f, 1f), (-.4f, -1f) })
        {
            var spot = new Vector3(middle + along * length, top, across * side);
            var mid = new Vector3(middle, top, 0);
            if (_water?.Contains(place * (spot + Vector3.Down * .12f)) == false || Blocked(mid + Vector3.Up * .4f, spot + Vector3.Up * .4f) || Blocked(spot + Vector3.Up * .9f, spot + Vector3.Down * .12f)) bad++;
        }
        return bad;
    }
}
