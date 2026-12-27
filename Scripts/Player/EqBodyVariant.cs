using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// The surfaces of a second EverQuest body mesh: &lt;race&gt;_00 wears a robe, and _01 to _03 wear a leather,
/// chain or plate helmet. They share the race's skeleton. The robe's file also holds the ordinary body, so what the
/// two have in common is left out. What remains is the robe with its own hands and feet.
/// </summary>
internal sealed record EqBodyVariant(string Name, IReadOnlyList<EqBodyVariant.Surface> Surfaces, Skin Skin)
{
    internal sealed record Surface(string Image, BaseMaterial3D Material, Godot.Collections.Array Arrays);

    internal static EqBodyVariant? Load(string file, string code, int face, IReadOnlyDictionary<string, Godot.Collections.Array> ordinary)
    {
        if (!File.Exists(file)) return null;
        Node3D? scene = EqGltfLoader.LoadScene(file, face, code, null, out string error, animations: []);
        if (scene == null) { GD.PushWarning("Camp Check armor: " + error); return null; }
        try
        {
            var body = NearMobTemplate.FindAll<MeshInstance3D>(scene).FirstOrDefault(m => m.Mesh != null && m.Skin != null);
            var skeleton = NearMobTemplate.FindAll<Skeleton3D>(scene).FirstOrDefault();
            if (body == null || skeleton == null) return null;
            // Bind by name, because the bones may be in another order.
            var skin = new Skin();
            for (int i = 0; i < body.Skin.GetBindCount(); i++)
            {
                string bone = body.Skin.GetBindName(i);
                skin.AddNamedBind(bone != "" ? bone : skeleton.GetBoneName(body.Skin.GetBindBone(i)), body.Skin.GetBindPose(i));
            }
            var surfaces = new List<Surface>();
            for (int i = 0; i < body.Mesh!.GetSurfaceCount(); i++)
                if (body.GetActiveMaterial(i) is BaseMaterial3D material && material.HasMeta("body_image"))
                {
                    string image = material.GetMeta("body_image").AsString();
                    var arrays = body.Mesh.SurfaceGetArrays(i);
                    if (ordinary.TryGetValue(Path.GetFileName(image), out var same) && !Subtract(arrays, same)) continue;
                    surfaces.Add(new(image, material, arrays));
                }
            return new(Path.GetFileNameWithoutExtension(file), surfaces, skin);
        }
        finally { scene.Free(); }
    }

    /// <summary>Takes the triangles of another surface away. False when nothing is left.</summary>
    private static bool Subtract(Godot.Collections.Array arrays, Godot.Collections.Array other)
    {
        static IEnumerable<(int[] Corners, string Key)> Triangles(Godot.Collections.Array a)
        {
            var points = a[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var index = a[(int)Mesh.ArrayType.Index].VariantType == Variant.Type.Nil ? [] : a[(int)Mesh.ArrayType.Index].AsInt32Array();
            if (index.Length == 0) index = Enumerable.Range(0, points.Length).ToArray();
            for (int i = 0; i + 2 < index.Length; i += 3)
            {
                int[] corners = { index[i], index[i + 1], index[i + 2] };
                yield return (corners, string.Join("|", corners.Select(c => points[c]).Select(p => $"{p.X:0.000},{p.Y:0.000},{p.Z:0.000}").Order(StringComparer.Ordinal)));
            }
        }
        var left = Triangles(other).GroupBy(t => t.Key).ToDictionary(g => g.Key, g => g.Count());
        var kept = new List<int>();
        foreach (var (corners, key) in Triangles(arrays))
        {
            if (left.TryGetValue(key, out int count) && count > 0) left[key] = count - 1;
            else kept.AddRange(corners);
        }
        arrays[(int)Mesh.ArrayType.Index] = kept.ToArray();
        return kept.Count > 0;
    }
}
