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
    private const float Gap = .35f, Picture = .08f, Opposite = -.7f, Bucket = 2f;
    private static readonly Vector3[] Samples = [new(1 / 3f, 1 / 3f, 1 / 3f), new(.8f, .1f, .1f), new(.1f, .8f, .1f), new(.1f, .1f, .8f)];

    private readonly record struct Leaf(MeshSurfaceData From, int First, Vector3 A, Vector3 B, Vector3 C, Vector3 Way);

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
            var up = new Dictionary<(int, int, int), List<Leaf>>();
            foreach (var s in surfaces)
                for (int i = 0; i + 2 < s.Indices.Length; i += 3)
                {
                    if (Of(s, i) is not { } leaf || !Up(leaf.Way)) continue;
                    var low = leaf.A.Min(leaf.B).Min(leaf.C) - Vector3.One * Gap;
                    var high = leaf.A.Max(leaf.B).Max(leaf.C) + Vector3.One * Gap;
                    for (int x = At(low.X); x <= At(high.X); x++) for (int y = At(low.Y); y <= At(high.Y); y++) for (int z = At(low.Z); z <= At(high.Z); z++)
                        (CollectionsMarshal.GetValueRefOrAddDefault(up, (x, y, z), out _) ??= []).Add(leaf);
                }
            // All are looked at before any is changed, because one looks up the leaves of the others.
            var kept = new int[surfaces.Count][];
            Parallel.For(0, surfaces.Count, k =>
            {
                var s = surfaces[k];
                var left = new List<int>(s.Indices.Length);
                for (int i = 0; i + 2 < s.Indices.Length; i += 3)
                    if (Of(s, i) is not { } leaf || Up(leaf.Way) || !Backed(leaf, up)) left.AddRange([s.Indices[i], s.Indices[i + 1], s.Indices[i + 2]]);
                kept[k] = left.ToArray();
            });
            for (int k = 0; k < kept.Length; k++)
            {
                Interlocked.Add(ref dropped, (surfaces[k].Indices.Length - kept[k].Length) / 3);
                surfaces[k].Indices = kept[k];
            }
        });
        foreach (var surfaces in cells) surfaces.RemoveAll(s => s.Indices.Length == 0);
        return dropped;
    }

    private static bool Backed(Leaf leaf, Dictionary<(int, int, int), List<Leaf>> up)
    {
        foreach (var sample in Samples)
        {
            var at = sample.X * leaf.A + sample.Y * leaf.B + sample.Z * leaf.C;
            if (!up.TryGetValue((At(at.X), At(at.Y), At(at.Z)), out var near)) return false;
            var uv = Uv(leaf, sample);
            bool found = false;
            foreach (var other in near)
            {
                if (other.Way.Dot(leaf.Way) > Opposite || Mathf.Abs((at - other.A).Dot(other.Way)) > Gap) continue;
                var w = Weights(other, at);
                // A little past the edge counts, because the two sheets are not always of quite the same size.
                if (Mathf.Min(w.X, Mathf.Min(w.Y, w.Z)) < -.05f || Uv(other, w).DistanceTo(uv) > Picture) continue;
                found = true;
                break;
            }
            if (!found) return false;
        }
        return true;
    }

    /// <summary>One of two opposite ways is up, always the same one, also for sheets that stand upright.</summary>
    private static bool Up(Vector3 way) => Mathf.Abs(way.Y) > .05f ? way.Y > 0 : Mathf.Abs(way.X) > .05f ? way.X > 0 : way.Z > 0;

    private static int At(float x) => Mathf.FloorToInt(x / Bucket);

    private static Leaf? Of(MeshSurfaceData s, int first)
    {
        var points = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
        Vector3 a = points[s.Indices[first]], b = points[s.Indices[first + 1]], c = points[s.Indices[first + 2]], way = (b - a).Cross(c - a);
        return way.LengthSquared() > 1e-10f ? new(s, first, a, b, c, way.Normalized()) : null;
    }

    private static Vector2 Uv(Leaf l, Vector3 w)
    {
        var uvs = MemoryMarshal.Cast<float, Vector2>(l.From.Uvs.AsSpan());
        var i = l.From.Indices;
        return uvs[i[l.First]] * w.X + uvs[i[l.First + 1]] * w.Y + uvs[i[l.First + 2]] * w.Z;
    }

    /// <summary>What each corner counts at the point of the leaf that is closest to this one.</summary>
    private static Vector3 Weights(Leaf l, Vector3 p)
    {
        Vector3 u = l.B - l.A, v = l.C - l.A, w = p - l.A;
        float uu = u.Dot(u), uv = u.Dot(v), vv = v.Dot(v), wu = w.Dot(u), wv = w.Dot(v), all = uu * vv - uv * uv;
        float b = (vv * wu - uv * wv) / all, c = (uu * wv - uv * wu) / all;
        return new(1f - b - c, b, c);
    }
}
