using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Prepares the waterfalls of a zone while its ground is joined. EverQuest builds them of sheets back to back, and of one sheet for
/// each side of a see-through one: only one of those in the same place is kept. Each corner learns how far it is below the crest and
/// above the landing, and where the water lands it gets foam and drifting spray. docs/reference/water.md
/// </summary>
internal static class Waterfalls
{
    /// <summary>Falls lower than this have no foam and spray, in meters.</summary>
    internal const float LeastDrop = 1.5f;
    private const float Steep = .5f, Below = .05f, Stride = .7f;

    /// <summary>A lower or upper edge, and which way the water in front of it looks.</summary>
    internal readonly record struct Edge(Vector3 From, Vector3 To, Vector3 Out)
    {
        internal float Apart(Vector3 at)
        {
            Vector2 a = new(From.X, From.Z), b = new(To.X, To.Z), p = new(at.X, at.Z), way = b - a;
            float along = way.LengthSquared() < 1e-6f ? 0f : Math.Clamp((p - a).Dot(way) / way.LengthSquared(), 0f, 1f);
            return p.DistanceTo(a + way * along);
        }
    }

    /// <param name="falls">Which materials are falling water.</param>
    /// <returns>Where the water lands, with the height that it falls there.</returns>
    internal static List<(Edge Edge, float Drop)> Shape(List<MeshSurfaceData>[] cells, Predicate<int> falls)
    {
        var parts = cells.SelectMany(c => c).Where(s => falls(s.MaterialId)).ToList();
        if (parts.Count == 0) return [];
        // One side first, or front and back that are cut differently would both stay in part.
        var kept = new List<TwoSides.Sheet>();
        foreach (var sheet in parts.SelectMany(TwoSides.Sheets).OrderBy(s => s.Way.X + s.Way.Y * .1f + s.Way.Z * .01f > 0f).ThenBy(s => s.Surface.MaterialId))
            if (!TwoSides.Samples.All(w => On(kept, w.X * sheet.A + w.Y * sheet.B + w.Z * sheet.C))) kept.Add(sheet);
        // Each triangle gets corners of its own that look straight out of it. The shader lays its strands by that.
        var left = kept.ToLookup(k => k.Surface);
        foreach (var part in parts)
        {
            var own = left[part].ToList();
            part.Positions = [.. own.SelectMany(k => k.Corners).SelectMany(p => new[] { p.X, p.Y, p.Z })];
            part.Normals = [.. own.SelectMany(k => Enumerable.Repeat(k.Way, 3)).SelectMany(n => new[] { n.X, n.Y, n.Z })];
            part.Uvs = new float[own.Count * 6];
            part.Indices = [.. Enumerable.Range(0, own.Count * 3)];
        }
        foreach (var cell in cells) cell.RemoveAll(s => falls(s.MaterialId) && s.Indices.Length == 0);

        var steep = kept.Where(k => MathF.Abs(k.Way.Y) < Steep).ToList();
        var (lands, crests) = (new List<Edge>(), new List<Edge>());
        var seen = new HashSet<Vector3I>();
        foreach (var s in steep)
            foreach (var (a, b, c) in new[] { (s.A, s.B, s.C), (s.B, s.C, s.A), (s.C, s.A, s.B) })
            {
                var middle = (a + b) / 2f;
                if (MathF.Abs(a.Y - b.Y) > .2f * a.DistanceTo(b) || MathF.Abs(c.Y - middle.Y) < .1f || !seen.Add((Vector3I)(middle * 50f).Round())) continue;
                bool lower = c.Y > middle.Y;
                // Where the sheet goes on is no end, also when its next piece is cut differently.
                var down = (c - middle).Normalized() * -Below;
                if (On(steep, middle + down)) continue;
                (lower ? lands : crests).Add(new Edge(a, b, new Vector3(s.Way.X, 0f, s.Way.Z).Normalized()));
            }

        foreach (var part in parts.Where(p => p.Indices.Length > 0))
            for (int v = 0; v < part.VertexCount; v++)
            {
                var at = new Vector3(part.Positions[v * 3], part.Positions[v * 3 + 1], part.Positions[v * 3 + 2]);
                part.Uvs[v * 2] = Nearest(crests, at, up: true);
                part.Uvs[v * 2 + 1] = Nearest(lands, at, up: false);
            }
        return lands.Select(l => (l, Nearest(crests, (l.From + l.To) / 2f, up: true))).Where(l => l.Item2 >= LeastDrop).ToList();

        static bool On(List<TwoSides.Sheet> sheets, Vector3 at) => sheets.Any(s => TwoSides.Covers(s, at));
    }

    /// <summary>How far the nearest end above or below lies from a place in height, 0 without one.</summary>
    private static float Nearest(List<Edge> edges, Vector3 at, bool up)
    {
        float best = float.MaxValue, height = 0f;
        foreach (var e in edges)
        {
            float gap = up ? MathF.Max(e.From.Y, e.To.Y) - at.Y : at.Y - MathF.Min(e.From.Y, e.To.Y);
            if (gap < -.1f) continue;
            float apart = e.Apart(at) + gap * .05f;
            if (apart < best) (best, height) = (apart, MathF.Max(gap, 0f));
        }
        return height;
    }

    /// <summary>Foam on the water and spray over it, one mesh for each group of landings close together.</summary>
    internal static IEnumerable<(Vector3 At, ArrayMesh Mesh, int Triangles)> Spray(List<(Edge Edge, float Drop)> lands, float cell)
    {
        if (lands.Count == 0) yield break;
        foreach (var group in lands.GroupBy(l => (Mathf.FloorToInt(l.Edge.From.X / cell), Mathf.FloorToInt(l.Edge.From.Z / cell))))
        {
            var (points, normals, uvs, seeds, indices) = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<Vector2>(), new List<int>());
            var random = new Random(group.Key.GetHashCode());
            foreach (var ((from, to, way), drop) in group)
            {
                float size = Math.Clamp(drop / 12f, .45f, 1.25f), length = from.DistanceTo(to);
                foreach (var side in new[] { way, -way })
                {
                    // The foam: a strip on the water that fades away from the fall. Its second number is below zero.
                    var reach = side * 2.6f * size;
                    Quad([from, to, to + reach, from + reach], side, [new(0, 0), new(0, 0), new(1, 0), new(1, 0)], new Vector2(0f, -1f));
                    int puffs = Math.Max(1, (int)MathF.Round(length / Stride));
                    for (int i = 0; i < puffs; i++)
                    {
                        var at = from.Lerp(to, (i + random.NextSingle()) / puffs);
                        Quad([at, at, at, at], side, [new(-1, -1), new(1, -1), new(1, 1), new(-1, 1)], new Vector2(random.NextSingle(), size));
                    }
                }
            }
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = points.ToArray();
            arrays[(int)Mesh.ArrayType.Normal] = normals.ToArray();
            arrays[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
            arrays[(int)Mesh.ArrayType.TexUV2] = seeds.ToArray();
            arrays[(int)Mesh.ArrayType.Index] = indices.ToArray();
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            mesh.SurfaceSetMaterial(0, WaterSurface.Spray);
            Pace.Mesh(points.Count + indices.Count / 3);
            yield return (group.First().Edge.From, mesh, indices.Count / 3);

            void Quad(Vector3[] corners, Vector3 normal, Vector2[] uv, Vector2 seed)
            {
                int first = points.Count;
                for (int i = 0; i < 4; i++) { points.Add(corners[i]); normals.Add(normal); uvs.Add(uv[i]); seeds.Add(seed); }
                indices.AddRange([first, first + 1, first + 2, first, first + 2, first + 3]);
            }
        }
    }
}
