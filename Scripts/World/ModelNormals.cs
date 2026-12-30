using Godot;

namespace CampCheck.World;

/// <summary>
/// The normals of extracted characters, creatures and held items. Like those of the zones (<see cref="ZoneNormals"/>) their axes were not
/// turned with the points, and not in one way for all of them, so light fell on the wrong side of every body. They are made anew from the
/// surfaces, before the graphics card gets the mesh. docs/reference/equipment-looks.md.
/// </summary>
internal static class ModelNormals
{
    // How sharp an edge may be and still look round, and how well normals must fit to be left as they are.
    private const float Crease = .35f, Agrees = .8f;

    /// <summary>For a file that was read but not built yet. Any thread may do this.</summary>
    internal static void Mend(GltfState state)
    {
        var nodes = state.Nodes;
        var meshes = state.Meshes;
        var skins = state.Skins;
        var done = new HashSet<int>();
        for (int i = 0; i < nodes.Count; i++)
        {
            var node = nodes[i];
            if (node.Mesh < 0 || node.Mesh >= meshes.Count || !done.Add(node.Mesh) || meshes[node.Mesh].Mesh is not { } mesh) continue;
            bool mirrored = Mirrored(nodes, i);
            // A skin takes the place of the node's own turns.
            if (node.Skin >= 0 && node.Skin < skins.Count)
            {
                var binds = skins[node.Skin].InverseBinds;
                var joints = skins[node.Skin].JointsOriginal;
                if (binds.Count > 0 && joints.Length > 0) mirrored = Mirrored(nodes, joints[0]) ^ binds[0].Basis.Determinant() < 0;
            }
            Mend(mesh, mirrored);
        }
    }

    private static bool Mirrored(Godot.Collections.Array<GltfNode> nodes, int at)
    {
        bool odd = false;
        for (int depth = 0; at >= 0 && at < nodes.Count && depth < 256; at = nodes[at].Parent, depth++) odd ^= nodes[at].Xform.Basis.Determinant() < 0;
        return odd;
    }

    private static void Mend(ImporterMesh mesh, bool mirrored)
    {
        int count = mesh.GetSurfaceCount();
        var parts = new Godot.Collections.Array[count];
        try
        {
            for (int s = 0; s < count; s++)
            {
                if (mesh.GetSurfacePrimitiveType(s) != Mesh.PrimitiveType.Triangles || mesh.GetSurfaceLodCount(s) > 0) return;
                parts[s] = mesh.GetSurfaceArrays(s);
                if (parts[s][(int)Mesh.ArrayType.Normal].VariantType == Variant.Type.Nil || parts[s][(int)Mesh.ArrayType.Index].VariantType == Variant.Type.Nil) return;
            }
            if (mesh.GetBlendShapeCount() > 0) return;
            var points = Array.ConvertAll(parts, p => p[(int)Mesh.ArrayType.Vertex].AsVector3Array());
            var stored = Array.ConvertAll(parts, p => p[(int)Mesh.ArrayType.Normal].AsVector3Array());
            var corners = Array.ConvertAll(parts, p => p[(int)Mesh.ArrayType.Index].AsInt32Array());
            var made = Facing(points, corners, mirrored);
            if (Fits(stored, made)) return;

            var kept = Enumerable.Range(0, count).Select(s => (Name: mesh.GetSurfaceName(s), Look: mesh.GetSurfaceMaterial(s), Format: mesh.GetSurfaceFormat(s))).ToArray();
            mesh.Clear();
            for (int s = 0; s < count; s++)
            {
                parts[s][(int)Mesh.ArrayType.Normal] = made[s];
                mesh.AddSurface(Mesh.PrimitiveType.Triangles, parts[s], null, null, kept[s].Look, kept[s].Name, kept[s].Format & (ulong)Mesh.ArrayFormat.FlagUse8BoneWeights);
            }
        }
        finally
        {
            foreach (var part in parts) part?.Dispose();
        }
    }

    private static bool Fits(Vector3[][] stored, Vector3[][] made)
    {
        float sum = 0;
        int all = 0;
        for (int s = 0; s < stored.Length; s++)
            for (int v = 0; v < stored[s].Length; v++, all++) sum += stored[s][v].Dot(made[s][v]);
        return all > 0 && sum / all > Agrees;
    }

    /// <summary>What each corner faces on the side that is drawn, round over soft edges, also between two pictures that meet.</summary>
    internal static Vector3[][] Facing(Vector3[][] points, int[][] corners, bool mirrored)
    {
        float side = mirrored ? 1f : -1f;
        var around = new Dictionary<Vector3I, List<Vector3>>();
        // Fine enough for the smallest models, which are half a foot long.
        static Vector3I Spot(Vector3 p) => (Vector3I)(p * 1000f).Round();
        var own = new Vector3[points.Length][];
        for (int s = 0; s < points.Length; s++)
        {
            own[s] = new Vector3[points[s].Length];
            for (int i = 0; i + 2 < corners[s].Length; i += 3)
            {
                Vector3 a = points[s][corners[s][i]], b = points[s][corners[s][i + 1]], c = points[s][corners[s][i + 2]];
                var face = (b - a).Cross(c - a) * side;
                if (face.LengthSquared() < 1e-20f) continue;
                for (int k = 0; k < 3; k++)
                {
                    int corner = corners[s][i + k];
                    own[s][corner] += face;
                    var spot = Spot(points[s][corner]);
                    if (!around.TryGetValue(spot, out var there)) around[spot] = there = new(6);
                    there.Add(face);
                }
            }
        }
        for (int s = 0; s < points.Length; s++)
            for (int v = 0; v < own[s].Length; v++)
            {
                var mine = own[s][v].Normalized();
                var sum = Vector3.Zero;
                if (around.TryGetValue(Spot(points[s][v]), out var there))
                    foreach (var face in there)
                        if (face.Dot(mine) > Crease * face.Length()) sum += face;
                own[s][v] = sum.LengthSquared() > 1e-20f ? sum.Normalized() : mine.LengthSquared() > .5f ? mine : Vector3.Up;
            }
        return own;
    }
}
