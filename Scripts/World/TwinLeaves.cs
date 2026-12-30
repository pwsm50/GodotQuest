using System.Runtime.InteropServices;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// EverQuest draws each leaf from its front only, so most leaves of its trees are two sheets back to back, in one place or some
/// centimeters apart. The game draws every leaf of a swaying tree from both sides with the same light. The second sheet then only
/// costs time, and where there is a gap one sees two layers, the lower in the shadow of the upper. docs/reference/wind.md
/// </summary>
internal static class TwinLeaves
{
    /// <summary>The widest gap in EverQuest's trees is .3 m. The picture may differ by a twelfth, because the two are not cut quite alike.</summary>
    private const float Gap = .35f, Picture = .08f, Opposite = -.7f, Smallest = 2f;
    /// <summary>The widest group of corners that meets in one point.</summary>
    private const float Widest = .7f;
    private static readonly Vector3[] Samples = [new(1 / 3f, 1 / 3f, 1 / 3f), new(.8f, .1f, .1f), new(.1f, .8f, .1f), new(.1f, .1f, .8f)];

    private readonly record struct Leaf(Vector3 A, Vector3 B, Vector3 C, Vector3 Way, Vector2 Ua, Vector2 Ub, Vector2 Uc)
    {
        internal Vector3 this[int corner] => corner == 0 ? A : corner == 1 ? B : C;
        internal Vector2 Uv(int corner) => corner == 0 ? Ua : corner == 1 ? Ub : Uc;
    }

    /// <summary>
    /// The leaves that face up, by place. Each is noted in the cells of a grid that fits its size, so a sheet of a pine, 60 m long,
    /// takes no more entries than a blade of grass.
    /// </summary>
    private sealed class Places(List<Leaf> leaves)
    {
        private readonly Dictionary<(int Size, int X, int Y, int Z), int> _first = new();
        private readonly List<(int Leaf, int Next)> _entries = new(leaves.Count * 2);
        private int _sizes;

        internal Leaf this[int id] => leaves[id];

        internal void Add(int id)
        {
            var leaf = leaves[id];
            Vector3 low = leaf.A.Min(leaf.B).Min(leaf.C) - Vector3.One * Gap, high = leaf.A.Max(leaf.B).Max(leaf.C) + Vector3.One * Gap, wide = high - low;
            int size = 0;
            float cell = Smallest;
            while (cell < Mathf.Max(wide.X, Mathf.Max(wide.Y, wide.Z))) (size, cell) = (size + 1, cell * 2);
            _sizes = Math.Max(_sizes, size + 1);
            for (int x = At(low.X, cell); x <= At(high.X, cell); x++) for (int y = At(low.Y, cell); y <= At(high.Y, cell); y++) for (int z = At(low.Z, cell); z <= At(high.Z, cell); z++)
            {
                ref int first = ref CollectionsMarshal.GetValueRefOrAddDefault(_first, (size, x, y, z), out bool known);
                _entries.Add((id, known ? first : -1));
                first = _entries.Count - 1;
            }
        }

        /// <summary>Whether a leaf that faces the other way shows the same spot of the picture close to this place.</summary>
        internal bool Backs(Vector3 at, Vector3 way, Vector2 uv) => Find(at, way, uv) >= 0;

        internal int Find(Vector3 at, Vector3 way, Vector2 uv)
        {
            float cell = Smallest;
            for (int size = 0; size < _sizes; size++, cell *= 2)
            {
                if (!_first.TryGetValue((size, At(at.X, cell), At(at.Y, cell), At(at.Z, cell)), out int entry)) continue;
                for (; entry >= 0; entry = _entries[entry].Next)
                {
                    ref readonly var other = ref CollectionsMarshal.AsSpan(leaves)[_entries[entry].Leaf];
                    if (Mathf.Abs((at - other.A).Dot(other.Way)) > Gap || other.Way.Dot(way) > Opposite) continue;
                    var w = Weights(other, at);
                    // A little past the edge counts, because the two sheets are not always of quite the same size.
                    if (Mathf.Min(w.X, Mathf.Min(w.Y, w.Z)) >= -.05f && Uv(other, w).DistanceTo(uv) <= Picture) return _entries[entry].Leaf;
                }
            }
            return -1;
        }

        private static int At(float x, float cell) => Mathf.FloorToInt(x / cell);
    }

    /// <summary>
    /// Drops each leaf that has the same part of the picture on the other side, right behind it. Of two, the one that faces up stays.
    /// Leaves without a second one stay. Returns how many were dropped.
    /// </summary>
    /// <param name="cells">All surfaces of the zone, as another cell can hold the other side.</param>
    internal static int Drop(List<MeshSurfaceData>[] cells, Predicate<int> cutout)
    {
        int dropped = 0;
        var kinds = cells.SelectMany(c => c).Where(s => s.Sway.Length > 0 && s.Uvs.Length > 0 && cutout(s.MaterialId)).GroupBy(s => s.MaterialId).Select(g => g.ToList()).ToList();
        Parallel.ForEach(kinds, surfaces =>
        {
            var (up, down) = (new List<Leaf>(), new List<Leaf>());
            var (places, backs) = (new Places(up), new Places(down));
            foreach (var s in surfaces)
                for (int i = 0; i + 2 < s.Indices.Length; i += 3)
                {
                    if (Of(s, i) is not { } leaf) continue;
                    var (side, there) = Up(leaf.Way) ? (up, places) : (down, backs);
                    side.Add(leaf);
                    there.Add(side.Count - 1);
                }
            var middle = Middle(up, backs);
            Parallel.ForEach(surfaces, s =>
            {
                var left = new List<int>(s.Indices.Length);
                for (int i = 0; i + 2 < s.Indices.Length; i += 3)
                    if (Of(s, i) is not { } leaf || Up(leaf.Way) || !Samples.All(w => places.Backs(w.X * leaf.A + w.Y * leaf.B + w.Z * leaf.C, leaf.Way, Uv(leaf, w))))
                        left.AddRange([s.Indices[i], s.Indices[i + 1], s.Indices[i + 2]]);
                Interlocked.Add(ref dropped, (s.Indices.Length - left.Count) / 3);
                if (left.Count < s.Indices.Length) Keep(s, left);
                foreach (ref var point in MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan())) if (middle.TryGetValue(point, out var to)) point = to;
            });
        });
        foreach (var surfaces in cells) surfaces.RemoveAll(s => s.Indices.Length == 0);
        return dropped;
    }

    /// <summary>
    /// Where the corners of the sheets that stay go. A corner and that of its back are linked, and so is all that stands in the same
    /// place, also of sheets that are dropped. Each such group meets in its middle: around the trunk of a pine the front of one wing
    /// touches the back of the next, and only all of them together leave no slit. Where a back is cut differently, the corner goes
    /// halfway to it.
    /// </summary>
    private static Dictionary<Vector3, Vector3> Middle(List<Leaf> up, Places backs)
    {
        var moves = new (Vector3 Way, Vector3 Twin)[up.Count * 3];
        Parallel.For(0, up.Count, n =>
        {
            var leaf = up[n];
            for (int c = 0; c < 3; c++)
            {
                moves[n * 3 + c].Twin = leaf[c];
                // Just inside the corner, because the back may be a little smaller.
                var w = new Vector3(c == 0 ? .9f : .05f, c == 1 ? .9f : .05f, c == 2 ? .9f : .05f);
                int found = backs.Find(w.X * leaf.A + w.Y * leaf.B + w.Z * leaf.C, leaf.Way, Uv(leaf, w));
                if (found < 0) continue;
                var back = backs[found];
                float far = (back.A - leaf[c]).Dot(back.Way) / 2;
                // At a flat angle the other plane can be anywhere past its own edge.
                if (Mathf.Abs(far) <= Gap / 2) moves[n * 3 + c].Way = back.Way * far;
                float nearest = Picture;
                for (int k = 0; k < 3; k++)
                    if (back[k].DistanceTo(leaf[c]) <= Widest && back.Uv(k).DistanceTo(leaf.Uv(c)) is var off && off <= nearest) (nearest, moves[n * 3 + c].Twin) = (off, back[k]);
            }
        });

        var ids = new Dictionary<Vector3, int>();
        var (places, group) = (new List<Vector3>(), new List<int>());
        int Id(Vector3 at)
        {
            ref int id = ref CollectionsMarshal.GetValueRefOrAddDefault(ids, at, out bool known);
            if (!known) { id = places.Count; places.Add(at); group.Add(id); }
            return id;
        }
        int Root(int i) { while (group[i] != i) i = group[i] = group[group[i]]; return i; }
        var own = new int[moves.Length];
        for (int m = 0; m < moves.Length; m++)
        {
            own[m] = Id(up[m / 3][m % 3]);
            int one = Root(own[m]), two = Root(Id(moves[m].Twin));
            group[two] = one;
        }
        var ways = new (Vector3 Sum, int Count)[places.Count];
        for (int m = 0; m < moves.Length; m++) ways[own[m]] = (ways[own[m]].Sum + moves[m].Way, ways[own[m]].Count + 1);
        var boxes = new (Aabb Box, Vector3 Sum, int Count)[places.Count];
        for (int i = 0; i < places.Count; i++)
        {
            ref var box = ref boxes[Root(i)];
            box = (box.Count == 0 ? new Aabb(places[i], Vector3.Zero) : box.Box.Expand(places[i]), box.Sum + (places[i] - places[Root(i)]), box.Count + 1);
        }
        // A small leaf must not shrink to a point or a line.
        var flat = new bool[places.Count];
        for (int m = 0; m < moves.Length; m += 3)
        {
            var (a, b, c) = (Root(own[m]), Root(own[m + 1]), Root(own[m + 2]));
            if (a == b || a == c) flat[a] = true;
            if (b == c) flat[b] = true;
        }
        var middle = new Dictionary<Vector3, Vector3>();
        for (int i = 0; i < places.Count; i++)
        {
            if (ways[i].Count == 0) continue;
            var (box, sum, count) = boxes[Root(i)];
            // A long chain of leaves would pull the tree together.
            var to = count > 1 && !flat[Root(i)] && box.GetLongestAxisSize() <= Widest ? places[Root(i)] + sum / count : places[i] + ways[i].Sum / ways[i].Count;
            if (to != places[i]) middle[places[i]] = to;
        }
        return middle;
    }

    /// <summary>Leaves only these triangles in the surface, and the corners that they use.</summary>
    private static void Keep(MeshSurfaceData s, List<int> corners)
    {
        var places = new int[s.VertexCount];
        var used = new List<int>();
        for (int i = 0; i < corners.Count; i++)
        {
            int old = corners[i];
            if (places[old] == 0) { used.Add(old); places[old] = used.Count; }
            corners[i] = places[old] - 1;
        }
        float[] Of(float[] all, int each)
        {
            if (all.Length == 0) return all;
            var some = new float[used.Count * each];
            for (int i = 0; i < used.Count; i++) Array.Copy(all, used[i] * each, some, i * each, each);
            return some;
        }
        (s.Positions, s.Normals, s.Uvs, s.Sway) = (Of(s.Positions, 3), Of(s.Normals, 3), Of(s.Uvs, 2), Of(s.Sway, 2));
        s.Indices = corners.ToArray();
    }

    /// <summary>One of two opposite ways is up, always the same one, also for sheets that stand upright.</summary>
    private static bool Up(Vector3 way) => Mathf.Abs(way.Y) > .05f ? way.Y > 0 : Mathf.Abs(way.X) > .05f ? way.X > 0 : way.Z > 0;

    private static Leaf? Of(MeshSurfaceData s, int first)
    {
        var points = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
        var uvs = MemoryMarshal.Cast<float, Vector2>(s.Uvs.AsSpan());
        int i = s.Indices[first], j = s.Indices[first + 1], k = s.Indices[first + 2];
        var way = (points[j] - points[i]).Cross(points[k] - points[i]);
        return way.LengthSquared() > 1e-10f ? new(points[i], points[j], points[k], way.Normalized(), uvs[i], uvs[j], uvs[k]) : null;
    }

    private static Vector2 Uv(in Leaf l, Vector3 w) => l.Ua * w.X + l.Ub * w.Y + l.Uc * w.Z;

    /// <summary>What each corner counts at the point of the leaf that is closest to this one.</summary>
    private static Vector3 Weights(in Leaf l, Vector3 p)
    {
        Vector3 u = l.B - l.A, v = l.C - l.A, w = p - l.A;
        float uu = u.Dot(u), uv = u.Dot(v), vv = v.Dot(v), wu = w.Dot(u), wv = w.Dot(v), all = uu * vv - uv * uv;
        float b = (vv * wu - uv * wv) / all, c = (uu * wv - uv * wu) / all;
        return new(1f - b - c, b, c);
    }
}
