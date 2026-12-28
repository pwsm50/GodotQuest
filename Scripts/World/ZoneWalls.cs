using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The opaque surfaces of a zone in small pieces, for the shadows of fires and lamps. The zone itself is drawn in blocks of
/// 512 m, and a shadow has to draw everything a light can reach six times over. A piece becomes a mesh when a light first
/// needs it. It leaves out the lamps, because their own bowls and glass would keep their light in.
/// </summary>
internal sealed class ZoneWalls
{
    private readonly record struct Piece(Vector3[] Points, int[] Corners, Aabb Box);
    /// <summary>What stands this close around a fire belongs to it, or is too close for a shadow that anybody could read.</summary>
    private const float Fixture = .6f;
    /// <summary>How near a light the walls are looked at that might hold it.</summary>
    private const float Close = .45f;

    private Piece[] _pieces;
    private Vector4[] _fires = [];

    internal int Count => _pieces.Length;
    internal Aabb BoxOf(int piece) => _pieces[piece].Box;

    /// <param name="opaque">Whether a material lets no light through.</param>
    internal ZoneWalls(List<MeshSurfaceData>[] cells, Predicate<int> opaque)
    {
        var pieces = new Piece?[cells.Length];
        Parallel.For(0, cells.Length, c =>
        {
            var parts = cells[c].Where(s => opaque(s.MaterialId)).ToList();
            if (parts.Count == 0) return;
            var points = new Vector3[parts.Sum(p => p.VertexCount)];
            var corners = new int[parts.Sum(p => p.Indices.Length)];
            int first = 0, at = 0;
            foreach (var part in parts)
            {
                for (int i = 0; i < part.VertexCount; i++) points[first + i] = FireVolumes.At(part, i);
                foreach (int i in part.Indices) corners[at++] = first + i;
                first += part.VertexCount;
            }
            Vector3 low = points[0], high = points[0];
            foreach (var p in points) (low, high) = (low.Min(p), high.Max(p));
            pieces[c] = new Piece(points, corners, new Aabb(low, high - low));
        });
        _pieces = pieces.OfType<Piece>().ToArray();
    }

    /// <summary>Where the fires and lamps are. Call before the first <see cref="Mesh"/>.</summary>
    internal void LeaveOut(IEnumerable<FireVolumes.Flame> fires)
        => _fires = fires.Select(f => { var at = f.Base + Vector3.Up * f.Size.Y * .5f; return new Vector4(at.X, at.Y, at.Z, Math.Min(3f, Fixture + Math.Max(f.Size.X * 1.4f, f.Size.Y * .5f))); }).ToArray();

    private Vector4[] FiresIn(Aabb box) => _fires.Where(f => box.Grow(f.W).HasPoint(new Vector3(f.X, f.Y, f.Z))).ToArray();

    private static bool Belongs(Vector4[] fires, Vector3 a, Vector3 b, Vector3 c)
    {
        foreach (var f in fires)
        {
            var at = new Vector3(f.X, f.Y, f.Z);
            float reach = f.W * f.W;
            if (at.DistanceSquaredTo(a) < reach && at.DistanceSquaredTo(b) < reach && at.DistanceSquaredTo(c) < reach) return true;
        }
        return false;
    }

    /// <summary>Adds the corners of all triangles that reach into a box, except for those that look down.</summary>
    internal void Near(Aabb around, List<Vector3> into)
    {
        Vector3 from = around.Position, to = around.End;
        var known = new HashSet<(Vector3, Vector3)>();
        foreach (var (points, corners, box) in _pieces)
        {
            Vector3 most = box.End;
            if (box.Position.X > to.X || box.Position.Y > to.Y || box.Position.Z > to.Z || most.X < from.X || most.Y < from.Y || most.Z < from.Z) continue;
            for (int i = 0; i + 2 < corners.Length; i += 3)
            {
                Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]];
                if (a.X > to.X && b.X > to.X && c.X > to.X || a.X < from.X && b.X < from.X && c.X < from.X) continue;
                if (a.Z > to.Z && b.Z > to.Z && c.Z > to.Z || a.Z < from.Z && b.Z < from.Z && c.Z < from.Z) continue;
                if (a.Y > to.Y && b.Y > to.Y && c.Y > to.Y || a.Y < from.Y && b.Y < from.Y && c.Y < from.Y) continue;
                var way = (b - a).Cross(c - a);
                float size = way.Length();
                if (size < 1e-9f || way.Y < -.3f * size) continue;
                // Some surfaces are there twice.
                if (!known.Add((a + b + c, way))) continue;
                into.Add(a);
                into.Add(b);
                into.Add(c);
            }
        }
    }

    /// <summary>For the checks: more surfaces than the zone has.</summary>
    internal void AddForTest(Vector3[] corners)
    {
        var box = new Aabb(corners[0], Vector3.Zero);
        foreach (var p in corners) box = box.Expand(p);
        _pieces = [.. _pieces, new Piece(corners, Enumerable.Range(0, corners.Length).ToArray(), box)];
    }

    /// <summary>One piece as a mesh. May run on any thread. Null when nothing is left of it.</summary>
    internal ArrayMesh? Mesh(int piece)
    {
        var (points, corners, box) = _pieces[piece];
        var fires = FiresIn(box);
        var kept = new List<int>(corners.Length);
        for (int i = 0; i + 2 < corners.Length; i += 3)
            if (fires.Length == 0 || !Belongs(fires, points[corners[i]], points[corners[i + 1]], points[corners[i + 2]])) kept.AddRange([corners[i], corners[i + 1], corners[i + 2]]);
        if (kept.Count == 0) return null;
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Godot.Mesh.ArrayType.Max);
        arrays[(int)Godot.Mesh.ArrayType.Vertex] = points;
        arrays[(int)Godot.Mesh.ArrayType.Index] = kept.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Godot.Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }

    /// <summary>
    /// Whether a light sits inside a wall or behind the face of one, as lamps painted on a wall do. With shadows its room would
    /// turn dark, so such a light has none.
    /// </summary>
    internal bool Holds(Vector3 light)
    {
        var near = new List<(Vector3 A, Vector3 B, Vector3 C)>();
        var around = new Aabb(light - Vector3.One * Close, Vector3.One * Close * 2f);
        foreach (var (points, corners, box) in _pieces)
        {
            if (!box.Intersects(around)) continue;
            var fires = FiresIn(box);
            for (int i = 0; i + 2 < corners.Length; i += 3)
            {
                Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]], low = a.Min(b).Min(c), high = a.Max(b).Max(c);
                if (low.X > around.End.X || low.Y > around.End.Y || low.Z > around.End.Z || high.X < around.Position.X || high.Y < around.Position.Y || high.Z < around.Position.Z) continue;
                if (!Belongs(fires, a, b, c)) near.Add((a, b, c));
            }
        }
        if (near.Count == 0) return false;
        const int Ways = 48;
        int hit = 0, behind = 0;
        for (int i = 0; i < Ways; i++)
        {
            // Evenly over the sphere.
            float y = 1f - 2f * (i + .5f) / Ways, turn = i * 2.39996f, flat = MathF.Sqrt(1f - y * y);
            var way = new Vector3(MathF.Cos(turn) * flat, y, MathF.Sin(turn) * flat);
            float first = Close;
            bool back = false;
            foreach (var (a, b, c) in near)
            {
                if (Meets(light, way, a, b, c) is not { } far || far >= first) continue;
                (first, back) = (far, (c - a).Cross(b - a).Dot(way) > 0f);
            }
            if (first >= Close) continue;
            hit++;
            if (back) behind++;
        }
        return hit >= Ways * 3 / 4 || behind >= Ways / 4;
    }

    private static float? Meets(Vector3 from, Vector3 way, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 e1 = b - a, e2 = c - a, p = way.Cross(e2);
        float det = e1.Dot(p);
        if (MathF.Abs(det) < 1e-9f) return null;
        var t = from - a;
        float u = t.Dot(p) / det;
        if (u is < 0f or > 1f) return null;
        var q = t.Cross(e1);
        float v = way.Dot(q) / det, far = e2.Dot(q) / det;
        return v < 0f || u + v > 1f || far < 0f ? null : far;
    }
}
