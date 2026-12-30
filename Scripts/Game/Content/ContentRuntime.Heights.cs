using System.Numerics;
using CampCheck.World;

namespace CampCheck.Game.Content;

// At which height a creature stands, swims or flies. docs/reference/zone-populations.md, "Water".
public sealed partial class ContentRuntime
{
    private static bool Flies(SpawnedNpc npc) => npc.Def.Creature is { Flies: true };
    /// <summary>Never leaves the water.</summary>
    internal static bool IsFish(SpawnedNpc npc) => npc.Def.Creature is { Swims: true } || npc.Def.IsAquatic;
    /// <summary>At home in the water, whether or not it can also walk.</summary>
    private static bool Floats(SpawnedNpc npc) => IsFish(npc) || npc.Def.Point is { InWater: true };

    /// <summary>How deep the feet are when it swims at the surface. Shallower water it wades through.</summary>
    private static float DraughtOf(SpawnedNpc npc)
    {
        if (npc.DraughtOf != npc.Def)
        {
            npc.DraughtOf = npc.Def;
            npc.Draught = IsFish(npc) ? .6f : Math.Clamp(EqModelSizes.Height(npc.Def.ModelCode, npc.Def.HeightFeet) * .7f, .6f, 3f);
        }
        return npc.Draught;
    }

    /// <summary>Whether the liquid is deep enough to swim in for someone with their feet here.</summary>
    private bool IsDeep(SpawnedNpc npc, float x, float y, float z) => _probe?.IsWet(new Vector3(x, y + DraughtOf(npc), z)) == true;

    /// <summary>
    /// The height of a creature's feet at a place, coming from one height and heading for another. In liquid it keeps to
    /// that line, under the surface and above the bed. Elsewhere it walks on the ground. NaN when there is neither, and
    /// for a fish also when there is only ground.
    /// </summary>
    private float HeightAt(SpawnedNpc npc, float x, float z, float from, float line, float reach, bool arriving = false)
    {
        if (Flies(npc) || _probe == null) return line;
        float feet = FootingAt(npc, x, z, from, line, reach, arriving);
        // Water goes on under the land, the box around the zone has a bottom, and a straight line leads through a hill. Nobody
        // walks or swims down there.
        float ground = _probe.GroundOver(x, float.IsNaN(feet) ? line : feet, z);
        // But where there is nothing to stand on, nobody is lifted up a whole mountain for the few steps in which a line cuts through it.
        if (float.IsNaN(ground) || float.IsNaN(feet) && ground > line + 25f) return feet;
        return IsFish(npc) && !IsDeep(npc, x, ground, z) ? float.NaN : ground;
    }

    private float FootingAt(SpawnedNpc npc, float x, float z, float from, float line, float reach, bool arriving)
    {
        bool fish = IsFish(npc);
        float y;
        // Someone on their feet beside or above water stays on them.
        float ground = fish || npc.Swimming ? float.NaN : Ground();
        if (!float.IsNaN(ground)) y = IsDeep(npc, x, ground, z) ? UnderSurface(npc, x, z, ground, line) : ground;
        else if (IsDeep(npc, x, line, z)) y = line;
        else if (IsDeep(npc, x, from, z)) y = UnderSurface(npc, x, z, from, line);
        else
        {
            ground = Ground();
            if (float.IsNaN(ground)) ground = Below();
            if (float.IsNaN(ground) || !IsDeep(npc, x, ground, z)) return fish ? float.NaN : ground;
            y = UnderSurface(npc, x, z, ground, line);
        }
        if (!IsDeep(npc, x, y, z)) return y;
        float bed = _probe.Floor(x, z, y, reach);
        if (!(bed > y)) return y;
        return fish && !IsDeep(npc, x, bed, z) ? float.NaN : bed;

        float Ground()
        {
            // Keep to the ground underfoot. Where there is none in reach, look around the line to the next waypoint.
            float floor = _probe!.Floor(x, z, arriving ? line : from, reach);
            if (float.IsNaN(floor)) floor = _probe.Steep(x, z, arriving ? line : from, reach);
            if (float.IsNaN(floor)) floor = _probe.Floor(x, z, line, 5f);
            // Outdoors, a hill too steep for that is climbed anyway. The height map also holds the surface of lakes.
            if (float.IsNaN(floor) && _openCountry && _probe.Surface(x, z) is var top && !_probe.IsWet(new Vector3(x, top - .5f, z))) floor = top;
            return floor;
        }

        // The first ground or liquid underneath, for someone who would otherwise hang in the air.
        float Below()
        {
            float high = MathF.Max(from, line);
            for (float down = 2f; down <= 80f; down += 2f)
            {
                if (IsDeep(npc, x, high - down, z)) return high - down;
                float floor = _probe.Floor(x, z, high - down, 1.1f);
                if (!float.IsNaN(floor)) return floor;
            }
            return float.NaN;
        }
    }

    /// <summary>Between a height in the liquid and one that may be above it: the second, or as high as it can swim.</summary>
    private float UnderSurface(SpawnedNpc npc, float x, float z, float wet, float goal)
    {
        if (goal <= wet || IsDeep(npc, x, goal, z)) return MathF.Max(goal, wet);
        float dry = goal;
        for (int i = 0; i < 12 && dry - wet > .02f; i++)
        {
            float middle = (wet + dry) * .5f;
            if (IsDeep(npc, x, middle, z)) wet = middle;
            else dry = middle;
        }
        return wet;
    }

    private readonly Dictionary<(RoamPathDef Route, int From, int To), bool> _legs = new();

    /// <summary>
    /// Whether there is ground or liquid all the way between two points of a route. -1 stands for where the creature is now,
    /// and is not remembered. A gap that takes only a few steps does not count.
    /// </summary>
    private bool HasGround(SpawnedNpc npc, RoamPathDef route, int from, int to)
    {
        if (_probe == null || from == to) return true;
        if (from >= 0 && _legs.TryGetValue((route, from, to), out bool known)) return known;
        const float step = 1.5f, gap = 4f;
        var goal = route.Points[to];
        var (x, y, z) = from < 0 ? (npc.OffsetX, npc.WorldY, npc.OffsetZ) : (route.Points[from].OffsetX, route.Points[from].FloorHint ?? npc.WorldY, route.Points[from].OffsetZ);
        float dx = goal.OffsetX - x, dz = goal.OffsetZ - z, goalY = goal.FloorHint ?? y, missing = 0f;
        int steps = (int)(MathF.Sqrt(dx * dx + dz * dz) / step);
        bool swam = npc.Swimming;
        for (int i = 1; i < steps && missing < gap; i++)
        {
            float line = float.Lerp(y, goalY, 1f / (steps - i + 1));
            float atX = OriginX + x + dx * i / steps, atZ = OriginZ + z + dz * i / steps;
            float next = HeightAt(npc, atX, atZ, y, line, step * 2f);
            missing = float.IsNaN(next) ? missing + step : 0f;
            y = float.IsNaN(next) ? line : next;
            npc.Swimming = IsDeep(npc, atX, y, atZ);
        }
        npc.Swimming = swam;
        bool sound = missing < gap;
        if (from >= 0) _legs[(route, from, to)] = sound;
        return sound;
    }

    /// <summary>
    /// Our own quest animals have made-up places. Where those have no ground, the animal wanders around the nearest spot
    /// of the zone's researched people instead.
    /// </summary>
    private void Shelter(SpawnedNpc npc)
    {
        npc.Haunt = null;
        if (_probe == null || !npc.Def.IsAttackable || npc.Def.Kind != NpcKind.Mob || npc.Def.Creature != null || npc.Route is not { Points.Count: > 0 } route) return;
        if (!float.IsNaN(_probe.Steep(npc.WorldX, npc.WorldZ, npc.WorldY, 1.5f)) && Enumerable.Range(0, route.Points.Count).All(i => HasGround(npc, route, i, (i + 1) % route.Points.Count))) return;
        const float range = 6f;
        foreach (var near in _zone.Npcs.Where(n => n is { Point.InWater: false, GroundHintY: not null })
            .OrderBy(n => (n.OffsetX - npc.OffsetX) * (n.OffsetX - npc.OffsetX) + (n.OffsetZ - npc.OffsetZ) * (n.OffsetZ - npc.OffsetZ)))
            for (int i = 0; i < 8; i++)
            {
                var (sin, cos) = MathF.SinCos(i * MathF.Tau / 8f);
                float x = near.OffsetX + cos * 3f, z = near.OffsetZ + sin * 3f, floor = _probe.Floor(OriginX + x, OriginZ + z, near.GroundHintY!.Value, 1.2f);
                if (float.IsNaN(floor) || _probe.IsWet(new Vector3(OriginX + x, floor + .3f, OriginZ + z))
                    || _probe.IsBlocked(new Vector3(OriginX + near.OffsetX, floor, OriginZ + near.OffsetZ), new Vector3(cos, 0, sin))) continue;
                (npc.OffsetX, npc.OffsetZ, npc.WorldX, npc.WorldY, npc.WorldZ) = (x, z, OriginX + x, floor, OriginZ + z);
                npc.HomeY = floor;
                npc.Route = null;
                npc.Heading = null;
                npc.Haunt = (x - range, x + range, z - range, z + range);
                return;
            }
    }

    /// <summary>Whether there is ground or liquid at a point of a route.</summary>
    private bool IsFooting(SpawnedNpc npc, PathPointDef p)
        => p.FloorHint is not { } y || !float.IsNaN(HeightAt(npc, OriginX + p.OffsetX, OriginZ + p.OffsetZ, y, y, 2.5f, arriving: true));

    /// <summary>Whether a creature that never walks has neither ground nor liquid at its place or anywhere near.</summary>
    private bool IsLost(SpawnedNpc npc)
    {
        if (_probe == null || Flies(npc) || npc.Def.RoamPathId != null || npc.Def.Point!.Box != null) return false;
        var trial = new SpawnedNpc { Def = npc.Def, OffsetX = npc.OffsetX, OffsetZ = npc.OffsetZ, WorldX = OriginX + npc.OffsetX, WorldZ = OriginZ + npc.OffsetZ };
        float hint = npc.Def.GroundHintY ?? _originY;
        return !_probe.IsWet(new Vector3(trial.WorldX, hint + .3f, trial.WorldZ))
            && float.IsNaN(_probe.Steep(trial.WorldX, trial.WorldZ, hint, 15f)) && (!_openCountry || float.IsNaN(_probe.Surface(trial.WorldX, trial.WorldZ)))
            && float.IsNaN(HeightAt(trial, trial.WorldX, trial.WorldZ, hint, hint, 1.2f, arriving: true)) && !FindGround(trial, hint);
    }

    /// <summary>Moves someone who would stand in the void to the nearest ground, if there is any close by.</summary>
    private bool FindGround(SpawnedNpc npc, float hint)
    {
        if (_probe == null || IsFish(npc) || _probe.IsWet(new Vector3(npc.WorldX, hint, npc.WorldZ))) return false;
        float below = HeightAt(npc, npc.WorldX, npc.WorldZ, hint, hint, 1.2f, arriving: true);
        if (!float.IsNaN(below)) return false;
        for (float far = 2f; far <= 60f; far += 2f)
            for (int i = 0; i < 16; i++)
            {
                var (sin, cos) = MathF.SinCos(i * MathF.Tau / 16f);
                float x = npc.WorldX + cos * far, z = npc.WorldZ + sin * far, floor = _probe.Floor(x, z, hint, 10f);
                // Not on the very edge.
                if (float.IsNaN(floor) || float.IsNaN(_probe.Floor(x + cos, z + sin, floor, 1f)) || _probe.IsWet(new Vector3(x, floor + .6f, z))) continue;
                (npc.WorldX, npc.WorldY, npc.WorldZ) = (x, floor, z);
                (npc.OffsetX, npc.OffsetZ) = (x - OriginX, z - OriginZ);
                return true;
            }
        return false;
    }

    private void Sink(SpawnedNpc npc, float from, float hint, float reach)
    {
        float y = HeightAt(npc, npc.WorldX, npc.WorldZ, from, hint, reach, arriving: true);
        if (!float.IsNaN(y)) npc.WorldY = y;
        npc.Swimming = !Flies(npc) && IsDeep(npc, npc.WorldX, npc.WorldY, npc.WorldZ);
    }

    /// <summary>
    /// After a chase or a loaded save: whether it swims now. One that was left in the air comes down.
    /// </summary>
    internal void Rest(SpawnedNpc npc)
    {
        npc.Swimming = false;
        if (npc.Def.Point == null || _probe == null || Flies(npc)) return;
        float x = npc.WorldX, y = npc.WorldY, z = npc.WorldZ;
        npc.Swimming = IsDeep(npc, x, y, z);
        if (npc.Swimming || !float.IsNaN(_probe.Steep(x, z, y, 1.5f)) || _probe.IsWet(new Vector3(x, y + .1f, z))) return;
        if (_openCountry && _probe.Surface(x, z) is var top && MathF.Abs(top - y) < 1.5f && !_probe.IsWet(new Vector3(x, top - .5f, z))) return;
        Sink(npc, y, y, 1.5f);
    }

    /// <summary>
    /// Whether it stands on a treetop, a roof or the like where nothing in its data puts it: well above the ground and above every
    /// height listed for it.
    /// </summary>
    internal bool IsOnTop(SpawnedNpc npc) => IsOnTop(npc, npc.WorldX, npc.WorldY, npc.WorldZ);

    internal bool IsOnTop(SpawnedNpc npc, float x, float y, float z)
    {
        const float over = 3f;
        if (_probe == null || !_openCountry || npc.Def.Point == null || Flies(npc) || IsFish(npc)) return false;
        if (y < (npc.Def.GroundHintY ?? _originY) + over || npc.Route?.Points.Any(p => y < p.FloorHint + over) == true) return false;
        return y > _probe.Ground(x, z) + over;
    }

    /// <summary>For a loaded save: whoever was left on a treetop goes back to where it comes up.</summary>
    internal void ComeDown(SpawnedNpc npc)
    {
        // Whether it swam at its spawn point says nothing about where the save left it.
        if (!IsOnTop(npc) || IsDeep(npc, npc.WorldX, npc.WorldY, npc.WorldZ)) return;
        (npc.OffsetX, npc.OffsetZ) = (npc.Def.OffsetX, npc.Def.OffsetZ);
        npc.Heading = null;
        npc.Bypass = null;
        PlaceAtPoint(npc);
    }

    /// <summary>
    /// For a loaded save: whether a place, in offsets, lies under the ground, or well outside the range of a roamer that always
    /// comes up inside it, or far below everything listed for this creature, on the bottom of the box around the zone.
    /// </summary>
    internal bool HasLeftRange(SpawnedNpc npc, float x, float y, float z)
    {
        const float over = 30f;
        if (npc.Def.Point is not { Event: null } point) return false;
        if (!Flies(npc) && _probe != null && !float.IsNaN(_probe.GroundOver(OriginX + x, y, OriginZ + z))) return true;
        if (!_openCountry) return false;
        if (npc.Route == null && point.Box is { } box)
        {
            bool Outside(float px, float pz) => px < MathF.Min(box.X1, box.X2) - over || px > MathF.Max(box.X1, box.X2) + over || pz < MathF.Min(box.Z1, box.Z2) - over || pz > MathF.Max(box.Z1, box.Z2) + over;
            // A few are listed outside their own range, and come up there when it has no free ground.
            return Outside(x, z) && !Outside(npc.Def.OffsetX, npc.Def.OffsetZ);
        }
        return npc.Def.GroundHintY is { } own && y < MathF.Min(own, npc.Route?.Points.Min(p => p.FloorHint) ?? own) - over;
    }

    /// <summary>Where a fall ends that would otherwise go to the bed of a lake.</summary>
    internal float FallEnd(SpawnedNpc npc, float x, float z, float from, float ground)
        => IsDeep(npc, x, ground, z) ? UnderSurface(npc, x, z, ground, from) : ground;
}
