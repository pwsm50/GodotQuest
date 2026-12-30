using System.Numerics;
using System.Text.RegularExpressions;
using CampCheck.Shared;

namespace CampCheck.Converter;

/// <summary>
/// Trees that EverQuest itself placed in the air, some of them hundreds of meters up. They are left out of outdoor zones, from
/// the picture and from the walls. One on a slope or with a root over an edge stays. docs/reference/solid-trees.md
/// </summary>
internal static partial class HangingTrees
{
    /// <summary>So much air has to be under the lowest root, also this far around the foot. In meters.</summary>
    private const float Air = 2f, Around = 2f;
    private const float Cell = 3f;

    [GeneratedRegex(@"(?<!s)tree|pine(?!app)|cedar|palm(?!s)|redwood|^oak\d|^date\d", RegexOptions.IgnoreCase)] private static partial Regex Tree();
    [GeneratedRegex(@"stump|log\d|house|hut|light|lamp|lantern|plant", RegexOptions.IgnoreCase)] private static partial Regex Other();
    private static bool IsTree(string name) => Tree().IsMatch(name) && !Other().IsMatch(name);

    /// <summary>Moves them from the zone to what is left out. Returns their places, in the units of the zone's glTF.</summary>
    public static List<(string Model, Vector3 Place)> TakeOut(GltfContent content, float unitScale)
    {
        var trees = content.Primitives.Where(p => p.Model != null && IsTree(p.Model)).GroupBy(p => p.Node).ToList();
        if (trees.Count == 0) return [];
        // Another tree holds nothing up.
        var ground = new Ground(content.Primitives.Where(p => p.Model == null || !IsTree(p.Model)), unitScale);
        var hanging = new HashSet<int>();
        var places = new List<(string, Vector3)>();
        foreach (var tree in trees)
        {
            var corners = tree.SelectMany(p => p.Indices.Distinct().Select(i => new Vector3(p.Positions[i * 3], p.Positions[i * 3 + 1], p.Positions[i * 3 + 2]) * unitScale)).ToList();
            if (corners.Count == 0) continue;
            float low = corners.Min(c => c.Y), high = corners.Max(c => c.Y);
            var foot = corners.Where(c => c.Y < low + 1f).ToList();
            var middle = new Vector2((foot.Min(c => c.X) + foot.Max(c => c.X)) / 2f, (foot.Min(c => c.Z) + foot.Max(c => c.Z)) / 2f);
            float wide = foot.Max(c => Vector2.Distance(new(c.X, c.Z), middle));
            var spots = foot.Select(c => new Vector2(c.X, c.Z)).Append(middle).ToList();
            foreach (float ring in new[] { wide + Around, (wide + Around) / 2f })
                for (int i = 0; i < 12; i++) spots.Add(middle + new Vector2(MathF.Cos(i * MathF.Tau / 12f), MathF.Sin(i * MathF.Tau / 12f)) * ring);
            // Ground up to the middle of the tree counts: then it is only sunk in. Without any ground it stands outside of the zone.
            float top = spots.Max(s => ground.Under(s, (low + high) / 2f));
            if (top == float.NegativeInfinity || low - top <= Air) continue;
            hanging.Add(tree.Key);
            places.Add((tree.First().Model!, tree.First().Place));
        }
        content.Doubled.AddRange(content.Primitives.Where(p => hanging.Contains(p.Node) && p.Model != null));
        content.Primitives.RemoveAll(p => hanging.Contains(p.Node) && p.Model != null);
        return places;
    }

    private sealed class Ground
    {
        private readonly Dictionary<(int, int), List<(Vector3 A, Vector3 B, Vector3 C)>> _cells = new();

        public Ground(IEnumerable<RawPrimitive> parts, float unitScale)
        {
            foreach (var part in parts)
                for (int t = 0; t + 2 < part.Indices.Length; t += 3)
                {
                    Vector3 At(int k) { int i = part.Indices[t + k] * 3; return new Vector3(part.Positions[i], part.Positions[i + 1], part.Positions[i + 2]) * unitScale; }
                    var (a, b, c) = (At(0), At(1), At(2));
                    for (int x = Key(MathF.Min(a.X, MathF.Min(b.X, c.X))); x <= Key(MathF.Max(a.X, MathF.Max(b.X, c.X))); x++)
                        for (int z = Key(MathF.Min(a.Z, MathF.Min(b.Z, c.Z))); z <= Key(MathF.Max(a.Z, MathF.Max(b.Z, c.Z))); z++)
                        {
                            if (!_cells.TryGetValue((x, z), out var list)) _cells[(x, z)] = list = [];
                            list.Add((a, b, c));
                        }
                }
        }

        private static int Key(float v) => (int)MathF.Floor(v / Cell);

        /// <summary>The highest surface at a spot that is not above "most".</summary>
        public float Under(Vector2 p, float most)
        {
            float best = float.NegativeInfinity;
            if (!_cells.TryGetValue((Key(p.X), Key(p.Y)), out var list)) return best;
            foreach (var (a, b, c) in list)
            {
                float whole = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z);
                if (MathF.Abs(whole) < 1e-6f) continue;
                float u = ((b.Z - c.Z) * (p.X - c.X) + (c.X - b.X) * (p.Y - c.Z)) / whole, v = ((c.Z - a.Z) * (p.X - c.X) + (a.X - c.X) * (p.Y - c.Z)) / whole;
                if (u < -.001f || v < -.001f || u + v > 1.001f) continue;
                float y = u * a.Y + v * b.Y + (1f - u - v) * c.Y;
                if (y <= most && y > best) best = y;
            }
            return best;
        }
    }
}
