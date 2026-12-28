using System.Runtime.InteropServices;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Turns the stored normals of a zone the way its surfaces face. The extracted files hold EverQuest's own normals, but their
/// axes were not turned with the points: what should be (x, y, z) is stored as (-x, -z, -y). Objects that were turned when they
/// were placed cannot be put right that way, so their normals come from the surfaces themselves. The order of the corners says
/// which side is drawn. docs/reference/fire.md.
/// </summary>
internal static class ZoneNormals
{
    // A normal may lean away from its triangles as far as EverQuest's smooth hills do, but no farther.
    private const float Agrees = .8f, Crease = .6f;

    /// <param name="leaves">Leaves and other pictures with holes. A crown is a few flat cards, and lit each by its own side it
    /// would split into a bright and a dark half. They all take the light of the ground instead.</param>
    internal static void Mend(MeshSurfaceData s, bool leaves)
    {
        if (s.VertexCount == 0 || s.Normals.Length != s.Positions.Length) return;
        if (leaves)
        {
            MemoryMarshal.Cast<float, Vector3>(s.Normals.AsSpan()).Fill(Vector3.Up);
            return;
        }
        var points = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
        var normals = MemoryMarshal.Cast<float, Vector3>(s.Normals.AsSpan());
        // What the triangles at each corner face, by area.
        var own = new Vector3[points.Length];
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            int a = s.Indices[i], b = s.Indices[i + 1], c = s.Indices[i + 2];
            var face = (points[b] - points[a]).Cross(points[c] - points[a]);
            own[a] += face;
            own[b] += face;
            own[c] += face;
        }
        // Files with the right axes stay as they are.
        float stored = 0, turned = 0;
        for (int v = 0; v < own.Length; v++)
        {
            stored += Math.Max(0f, own[v].Dot(normals[v]));
            turned += Math.Max(0f, own[v].Dot(Turn(normals[v])));
        }
        var wrong = new List<int>();
        for (int v = 0; v < own.Length; v++)
        {
            if (turned > stored) normals[v] = Turn(normals[v]);
            if (own[v].LengthSquared() > 1e-12f && own[v].Normalized().Dot(normals[v]) < Agrees) wrong.Add(v);
        }
        if (wrong.Count == 0) return;
        // Smooth over corners that lie in one spot, but not over an edge.
        var spots = new Dictionary<Vector3, List<int>>();
        for (int v = 0; v < own.Length; v++)
            if (spots.TryGetValue(points[v], out var there)) there.Add(v);
            else spots[points[v]] = [v];
        foreach (int v in wrong)
        {
            var way = own[v].Normalized();
            var sum = Vector3.Zero;
            foreach (int other in spots[points[v]]) if (own[other].Normalized().Dot(way) > Crease) sum += own[other];
            normals[v] = sum.LengthSquared() > 1e-12f ? sum.Normalized() : way;
        }
    }

    private static Vector3 Turn(Vector3 n) => new(-n.X, -n.Z, -n.Y);
}
