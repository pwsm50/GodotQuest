using System.Runtime.CompilerServices;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The extracted bodies have their normals in other axes than their points, as the zones do (<see cref="ZoneNormals"/>). Prismatic light
/// goes by the way a surface faces, so its wearers get a copy of their mesh with normals made from the surfaces themselves.
/// </summary>
internal static class BodyNormals
{
    private const float Crease = .35f;
    private static readonly ConditionalWeakTable<Mesh, ArrayMesh> Made = new();

    internal static ArrayMesh Of(Mesh mesh) => Made.GetValue(mesh, Copy);

    private static ArrayMesh Copy(Mesh mesh)
    {
        var parts = Enumerable.Range(0, mesh.GetSurfaceCount()).Select(mesh.SurfaceGetArrays).ToArray();
        // What the triangles around each spot face, over the borders between the pictures too.
        var around = new Dictionary<Vector3I, List<Vector3>>();
        static Vector3I Spot(Vector3 p) => (Vector3I)(p * 500f).Round();
        foreach (var part in parts)
        {
            var points = part[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var corners = part[(int)Mesh.ArrayType.Index].AsInt32Array();
            for (int i = 0; i + 2 < corners.Length; i += 3)
            {
                Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]];
                var face = (b - a).Cross(c - a);
                foreach (var p in new[] { a, b, c })
                {
                    if (!around.TryGetValue(Spot(p), out var there)) around[Spot(p)] = there = [];
                    there.Add(face);
                }
            }
        }
        var made = new ArrayMesh();
        for (int s = 0; s < parts.Length; s++)
        {
            var part = parts[s];
            var points = part[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var corners = part[(int)Mesh.ArrayType.Index].AsInt32Array();
            var own = new Vector3[points.Length];
            for (int i = 0; i + 2 < corners.Length; i += 3)
            {
                var face = (points[corners[i + 1]] - points[corners[i]]).Cross(points[corners[i + 2]] - points[corners[i]]);
                for (int k = 0; k < 3; k++) own[corners[i + k]] += face;
            }
            for (int v = 0; v < own.Length; v++)
            {
                var mine = own[v].Normalized();
                var sum = own[v];
                foreach (var face in around.TryGetValue(Spot(points[v]), out var there) ? there : [])
                    if (face.Normalized().Dot(mine) > Crease) sum += face;
                own[v] = sum.LengthSquared() > 1e-12f ? sum.Normalized() : Vector3.Up;
            }
            part[(int)Mesh.ArrayType.Normal] = own;
            var format = mesh is ArrayMesh a1 ? a1.SurfaceGetFormat(s) & Mesh.ArrayFormat.FlagUse8BoneWeights : 0;
            made.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, part, null, null, format);
            made.SurfaceSetMaterial(s, mesh.SurfaceGetMaterial(s));
        }
        return made;
    }
}
