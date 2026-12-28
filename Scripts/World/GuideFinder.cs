using Godot;

namespace CampCheck.World;

/// <summary>
/// Finds the way a creature would take over the floors of a <see cref="ZoneMap"/>: along slopes, through doors, up stairs and around water.
/// Open ground pulls it a little to one side and then the other, so that it never runs dead straight. Used by one thread at a time.
/// </summary>
internal sealed class GuideFinder
{
    private const float Spacing = .7f;
    private const int MostNodes = 5_000_000, MostSteps = 900_000;
    private float[] _cost = [];
    private int[] _from = [];
    private int[] _seen = [];
    private int _round;
    private readonly PriorityQueue<int, float> _open = new();

    /// <summary>Whether the last way led all the way to its goal.</summary>
    internal bool Arrived { get; private set; }
    /// <summary>Whether the last search was given up because the way is too long. The way found is then only its beginning.</summary>
    internal bool GaveUp { get; private set; }
    /// <summary>Where the last way ends when it arrived: the goal, or another floor there.</summary>
    internal Vector3 End { get; private set; }

    /// <param name="floor">The exact ground at a spot near a height, or the height itself where there is none.</param>
    /// <param name="floors">Other heights that will do when no way leads to the goal itself.</param>
    /// <param name="everywhere">Looks through the whole zone for a way, and not only around the two.</param>
    internal Vector3[] Find(ZoneMap map, Vector3 start, Vector3 goal, Func<float, float, float, float> floor, CancellationToken stop, IReadOnlyList<float>? floors = null, bool everywhere = false)
    {
        Arrived = GaveUp = false;
        End = goal;
        float distance = new Vector2(goal.X - start.X, goal.Z - start.Z).Length();
        float room = MathF.Max(70, distance * .6f);
        // Indoors the way round can be much longer than the way straight.
        if (map.Indoors) room = MathF.Max(room, 220);
        if (everywhere) room = MathF.Max(map.Width, map.Height) * map.PerPixel;
        var (x0, z0) = map.Pixel(MathF.Min(start.X, goal.X) - room, MathF.Min(start.Z, goal.Z) - room);
        var (x1, z1) = map.Pixel(MathF.Max(start.X, goal.X) + room, MathF.Max(start.Z, goal.Z) + room);
        (x0, z0, x1, z1) = (Math.Max(0, x0), Math.Max(0, z0), Math.Min(map.Width - 1, x1), Math.Min(map.Height - 1, z1));
        int step = Math.Max(1, (int)MathF.Round(.65f / map.PerPixel));
        while ((long)((x1 - x0) / step + 1) * ((z1 - z0) / step + 1) * ZoneMap.Floors > MostNodes) step++;
        int wide = (x1 - x0) / step + 1, deep = (z1 - z0) / step + 1, nodes = wide * deep * ZoneMap.Floors;
        if (x1 <= x0 || z1 <= z0) return Straight(start, goal, floor);
        if (_cost.Length < nodes) (_cost, _from, _seen, _round) = (new float[nodes], new int[nodes], new int[nodes], 0);
        _round++;
        _open.Clear();
        float cell = step * map.PerPixel;

        int Node(Vector3 at)
        {
            var (px, pz) = map.Pixel(at.X, at.Z);
            int cx = (px - x0) / step, cz = (pz - z0) / step, best = -1;
            float least = float.MaxValue;
            for (int z = Math.Max(0, cz - 4); z <= Math.Min(deep - 1, cz + 4); z++)
                for (int x = Math.Max(0, cx - 4); x <= Math.Min(wide - 1, cx + 4); x++)
                {
                    int f = map.FloorAt(x0 + x * step, z0 + z * step, at.Y);
                    if (f < 0) continue;
                    float up = map.HeightOf((z0 + z * step) * map.Width + x0 + x * step, f) - at.Y;
                    float score = (x - cx) * (x - cx) + (z - cz) * (z - cz) + up * up * 2;
                    if (score < least) (least, best) = (score, (z * wide + x) * ZoneMap.Floors + f);
                }
            return best;
        }

        int first = Node(start), last = Node(goal);
        if (first < 0 || last < 0) return Straight(start, goal, floor);
        int goalX = last / ZoneMap.Floors % wide, goalZ = last / ZoneMap.Floors / wide;
        float Ahead(int x, int z) => MathF.Sqrt((x - goalX) * (x - goalX) + (z - goalZ) * (z - goalZ)) * cell * .8f;
        int PixelOf(int node) => (z0 + node / ZoneMap.Floors / wide * step) * map.Width + x0 + node / ZoneMap.Floors % wide * step;

        _cost[first] = 0;
        _from[first] = -1;
        _seen[first] = _round;
        _open.Enqueue(first, 0);
        int nearest = first, steps = 0;
        float left = float.MaxValue;
        while (_open.TryDequeue(out int node, out float promised))
        {
            if (node == last) { nearest = last; Arrived = true; break; }
            if ((++steps & 4095) == 0 && stop.IsCancellationRequested) return [];
            if (steps > MostSteps) { GaveUp = true; break; }
            int spot = node / ZoneMap.Floors, x = spot % wide, z = spot / wide;
            float togo = Ahead(x, z);
            // A node can wait in the queue twice. The dearer copy is out of date.
            if (promised > _cost[node] + togo + .01f) continue;
            float height = map.HeightOf(PixelOf(node), node % ZoneMap.Floors);
            if (togo + MathF.Abs(height - goal.Y) * .5f < left) (left, nearest) = (togo + MathF.Abs(height - goal.Y) * .5f, node);
            for (int dz = -1; dz <= 1; dz++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = x + dx, nz = z + dz;
                    if (dx == 0 && dz == 0 || nx < 0 || nz < 0 || nx >= wide || nz >= deep) continue;
                    float along = (dx != 0 && dz != 0 ? 1.4142f : 1) * cell;
                    int pixel = (z0 + nz * step) * map.Width + x0 + nx * step;
                    for (int f = 0; f < ZoneMap.Floors; f++)
                    {
                        float h = map.HeightOf(pixel, f);
                        if (float.IsNaN(h)) break;
                        float rise = h - height;
                        if (rise > along * 1.3f + .5f || rise < -along * 3 - .5f) continue;
                        float weight = map.GroundOf(pixel, f) switch
                        {
                            Ground.Path => .82f, Ground.Water or Ground.Slime => 3.5f, Ground.Lava => 30, Ground.Cliff => 5, Ground.Wall => 45, _ => 1,
                        };
                        weight *= 1 + Wander((x0 + nx * step) * map.PerPixel, (z0 + nz * step) * map.PerPixel);
                        float cost = _cost[node] + along * weight + MathF.Abs(rise) * 1.4f;
                        int next = (nz * wide + nx) * ZoneMap.Floors + f;
                        if (_seen[next] == _round && _cost[next] <= cost) continue;
                        _seen[next] = _round;
                        _cost[next] = cost;
                        _from[next] = node;
                        _open.Enqueue(next, cost + Ahead(nx, nz));
                    }
                }
        }

        if (!Arrived && floors != null)
            foreach (float y in floors.OrderBy(y => MathF.Abs(y - goal.Y)))
                if (Node(goal with { Y = y }) is >= 0 and var other && _seen[other] == _round)
                {
                    (nearest, Arrived, GaveUp) = (other, true, false);
                    End = goal = goal with { Y = y };
                    break;
                }

        var way = new List<Vector3>();
        for (int node = nearest; node >= 0; node = _from[node])
        {
            int spot = node / ZoneMap.Floors;
            var c = map.Center(x0 + spot % wide * step, z0 + spot / wide * step);
            way.Add(new Vector3(c.X, map.HeightOf(PixelOf(node), node % ZoneMap.Floors), c.Y));
        }
        way.Reverse();
        way[0] = start;
        if (Arrived) way[^1] = goal;
        else if (way[^1].DistanceTo(goal) < 60) way.Add(goal);
        return Polish(way, map, floor);
    }

    /// <summary>Soft uneven ground, from 0 to about 1.1.</summary>
    private static float Wander(float x, float z)
        => .55f + .3f * MathF.Sin(x * .21f + 1.7f * MathF.Sin(z * .13f)) + .25f * MathF.Sin(z * .27f + 1.3f * MathF.Sin(x * .17f));

    private static Vector3[] Straight(Vector3 start, Vector3 goal, Func<float, float, float, float> floor)
        => Polish([start, start.Lerp(goal, .33f), start.Lerp(goal, .66f), goal], null, floor);

    /// <summary>Turns the steps of the grid into a flowing line that lies on the ground.</summary>
    private static Vector3[] Polish(List<Vector3> way, ZoneMap? map, Func<float, float, float, float> floor)
    {
        var points = Even(way);
        for (int pass = 0; pass < 4; pass++)
        {
            var smooth = (Vector3[])points.Clone();
            for (int i = 1; i < points.Length - 1; i++)
            {
                int reach = Math.Min(3, Math.Min(i, points.Length - 1 - i));
                var sum = points[i];
                for (int k = 1; k <= reach; k++) sum += points[i - k] + points[i + k];
                sum /= reach * 2 + 1;
                // Corners stay where a smoother line would cut through a wall.
                if (map == null || Free(map, sum)) smooth[i] = new Vector3(sum.X, points[i].Y * .5f + sum.Y * .5f, sum.Z);
            }
            points = smooth;
        }
        points = Even(points);
        for (int i = 0; i < points.Length; i++)
        {
            var p = points[i];
            if (i > 0 && i < points.Length - 1)
            {
                var ahead = points[i + 1] - points[i - 1];
                float along = i * Spacing, ends = Math.Min(1, Math.Min(i, points.Length - 1 - i) * Spacing / 5);
                var side = new Vector3(-ahead.Z, 0, ahead.X).Normalized() * (.55f * MathF.Sin(along * .42f) + .3f * MathF.Sin(along * .93f + 1.1f)) * ends;
                if (map == null || Free(map, p + side)) p += side;
            }
            bool wet = false;
            if (map != null)
            {
                var (px, pz) = map.Pixel(p.X, p.Z);
                int f = map.FloorAt(px, pz, p.Y);
                wet = f >= 0 && map.GroundOf(pz * map.Width + px, f) is Ground.Water or Ground.Slime or Ground.Lava;
            }
            p.Y = wet ? p.Y : floor(p.X, p.Z, p.Y);
            points[i] = p;
        }
        // Steps and kerbs become ramps, so that the light flows over them.
        for (int pass = 0; pass < 2; pass++)
            for (int i = 1; i < points.Length - 1; i++)
                points[i].Y = MathF.Max(points[i].Y, (points[i - 1].Y + points[i].Y * 2 + points[i + 1].Y) / 4);
        return points;
    }

    private static bool Free(ZoneMap map, Vector3 at)
    {
        var (px, pz) = map.Pixel(at.X, at.Z);
        int f = map.FloorAt(px, pz, at.Y);
        return f >= 0 && map.GroundOf(pz * map.Width + px, f) != Ground.Wall && MathF.Abs(map.HeightOf(pz * map.Width + px, f) - at.Y) < 2.5f;
    }

    private static Vector3[] Even(IReadOnlyList<Vector3> way)
    {
        var points = new List<Vector3> { way[0] };
        float carried = 0;
        for (int i = 1; i < way.Count; i++)
        {
            float length = way[i].DistanceTo(way[i - 1]);
            for (float at = Spacing - carried; at <= length; at += Spacing) points.Add(way[i - 1].Lerp(way[i], at / length));
            carried = (carried + length) % Spacing;
        }
        if (points.Count < 2 || points[^1].DistanceTo(way[^1]) > .2f) points.Add(way[^1]);
        return points.ToArray();
    }
}
