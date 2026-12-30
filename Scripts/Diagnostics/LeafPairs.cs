using System.Runtime.InteropServices;
using CampCheck.Shared;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// CAMP_CHECK_LEAVES=count: how many leaves of the trees have a second one close behind them, how far away it is, and whether it shows
/// the same part of the picture. Printed while the zone loads.
/// </summary>
internal static class LeafPairs
{
    private const float Reach = 1.5f, Bucket = 3f;
    private static readonly float[] Steps = [.001f, .01f, .03f, .06f, .1f, .2f, .3f, .5f, .75f, 1f, 1.5f];

    private sealed record Leaf(MeshSurfaceData From, int First, Vector3 A, Vector3 B, Vector3 C, Vector3 Way, float Size);

    internal static void Count(List<MeshSurfaceData>[] cells, Predicate<int> cutout, Func<int, string> name)
    {
        var tally = new Dictionary<int, (int All, int[] Same, int[] Other, int Opposite, int Pairs, float Up)>();
        int told = 0;
        foreach (var cell in cells)
            foreach (var group in cell.Where(s => s.Sway.Length > 0 && cutout(s.MaterialId)).GroupBy(s => s.MaterialId))
            {
                var leaves = group.SelectMany(Leaves).ToList();
                var near = new Dictionary<(int, int, int), List<Leaf>>();
                foreach (var leaf in leaves)
                {
                    var low = leaf.A.Min(leaf.B).Min(leaf.C) - Vector3.One * Reach;
                    var high = leaf.A.Max(leaf.B).Max(leaf.C) + Vector3.One * Reach;
                    for (int x = At(low.X); x <= At(high.X); x++) for (int y = At(low.Y); y <= At(high.Y); y++) for (int z = At(low.Z); z <= At(high.Z); z++)
                        (CollectionsMarshal.GetValueRefOrAddDefault(near, (x, y, z), out _) ??= []).Add(leaf);
                }
                var t = tally.TryGetValue(group.Key, out var known) ? known : (0, new int[Steps.Length + 1], new int[Steps.Length + 1], 0, 0, 0f);
                foreach (var leaf in leaves)
                {
                    var middle = (leaf.A + leaf.B + leaf.C) / 3f;
                    var uv = Uv(leaf, middle);
                    float best = float.MaxValue, apart = 0f, dot = 0f;
                    Leaf? twin = null;
                    foreach (var other in near[(At(middle.X), At(middle.Y), At(middle.Z))])
                    {
                        if (ReferenceEquals(other, leaf) || Mathf.Abs(other.Way.Dot(leaf.Way)) < .7f || Shared(leaf, other) is 1 or 2) continue;
                        float away = Mathf.Abs((other.A - middle).Dot(other.Way));
                        if (away > Reach || away >= best) continue;
                        var on = middle - other.Way * (middle - other.A).Dot(other.Way);
                        if (Weights(other, on) is var w && Mathf.Min(w.X, Mathf.Min(w.Y, w.Z)) < -.1f) continue;
                        best = away; twin = other; apart = (Uv(other, on) - uv).Length(); dot = other.Way.Dot(leaf.Way);
                    }
                    t.Item1++;
                    int step = twin is null ? Steps.Length : Array.FindIndex(Steps, s => best <= s);
                    (apart < .08f ? t.Item2 : t.Item3)[step]++;
                    if (twin is null) continue;
                    t.Item5++;
                    if (dot < 0f) t.Item4++;
                    t.Item6 += best;
                    if (told < 24 && best > .001f && (t.Item1 % 997) == 0)
                    {
                        told++;
                        GD.Print($"LEAVES e.g. {name(group.Key)}: {Say(leaf)} | second {best:0.000} m away, {(dot < 0 ? "facing the other way" : "facing the same way")}, {apart:0.00} apart in the picture: {Say(twin)}");
                    }
                }
                tally[group.Key] = t;
            }
        foreach (var (id, t) in tally.OrderByDescending(p => p.Value.All).Take(25))
        {
            GD.Print($"LEAVES {name(id)}: {t.All} triangles, {t.Pairs} with a second one within {Reach} m, {t.Opposite} of them facing the other way, {(t.Pairs == 0 ? 0 : t.Up / t.Pairs):0.00} m on average");
            GD.Print($"LEAVES    up to {string.Join(" / ", Steps)} m / none; same part of the picture: {string.Join(" ", t.Same)}; another part: {string.Join(" ", t.Other)}");
        }
        GD.Print($"LEAVES all: {tally.Values.Sum(t => t.All)} triangles, {tally.Values.Sum(t => t.Pairs)} with a second one, {tally.Values.Sum(t => t.Same.SkipLast(1).Sum())} of these with the same part of the picture");
    }

    private static string Say(Leaf l) => $"{l.A:0.00} {l.B:0.00} {l.C:0.00} uv {Uv(l, l.A):0.00} {Uv(l, l.B):0.00} {Uv(l, l.C):0.00}";

    private static int At(float x) => Mathf.FloorToInt(x / Bucket);

    private static int Shared(Leaf a, Leaf b)
    {
        int shared = 0;
        foreach (var p in (Vector3[])[a.A, a.B, a.C]) if (p.DistanceSquaredTo(b.A) < 1e-6f || p.DistanceSquaredTo(b.B) < 1e-6f || p.DistanceSquaredTo(b.C) < 1e-6f) shared++;
        return shared;
    }

    private static Vector3 Weights(Leaf l, Vector3 p)
    {
        Vector3 u = l.B - l.A, v = l.C - l.A, w = p - l.A;
        float uu = u.Dot(u), uv = u.Dot(v), vv = v.Dot(v), wu = w.Dot(u), wv = w.Dot(v), all = uu * vv - uv * uv;
        float b = (vv * wu - uv * wv) / all, c = (uu * wv - uv * wu) / all;
        return new(1f - b - c, b, c);
    }

    private static Vector2 Uv(Leaf l, Vector3 p)
    {
        var w = Weights(l, p);
        var uvs = MemoryMarshal.Cast<float, Vector2>(l.From.Uvs.AsSpan());
        return uvs[l.From.Indices[l.First]] * w.X + uvs[l.From.Indices[l.First + 1]] * w.Y + uvs[l.From.Indices[l.First + 2]] * w.Z;
    }

    private static List<Leaf> Leaves(MeshSurfaceData s)
    {
        var points = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
        var found = new List<Leaf>();
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            Vector3 a = points[s.Indices[i]], b = points[s.Indices[i + 1]], c = points[s.Indices[i + 2]], way = (b - a).Cross(c - a);
            if (way.LengthSquared() > 1e-8f) found.Add(new(s, i, a, b, c, way.Normalized(), way.Length() / 2f));
        }
        return found;
    }
}
