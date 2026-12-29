using System.Buffers.Binary;
using System.Text.Json;
using Godot;

namespace CampCheck.World;

/// <summary>Takes one object out of a zone's prepared file, for use elsewhere, without loading the zone.</summary>
internal static class ZoneObjectMesh
{
    /// <param name="name">How the object's name begins, such as "chest3".</param>
    /// <param name="scale">Meters for each EverQuest foot.</param>
    internal static ArrayMesh? Read(string gltf, string name, float scale)
    {
        using var file = JsonDocument.Parse(File.ReadAllBytes(gltf));
        var root = file.RootElement;
        JsonElement At(string list, int index) => root.GetProperty(list)[index];
        static int Number(JsonElement of, string property) => of.TryGetProperty(property, out var value) ? value.GetInt32() : 0;
        var found = root.GetProperty("meshes").EnumerateArray().FirstOrDefault(m => m.TryGetProperty("name", out var n) && n.GetString()!.StartsWith(name, StringComparison.OrdinalIgnoreCase));
        if (found.ValueKind == JsonValueKind.Undefined) return null;
        string folder = Path.GetDirectoryName(gltf)!;
        byte[] data = File.ReadAllBytes(Path.Combine(folder, At("buffers", 0).GetProperty("uri").GetString()!));
        // Every number of a list, with its own distance from one entry to the next.
        T[] List<T>(int accessor, int size, Func<int, T> read)
        {
            var a = At("accessors", accessor);
            var view = At("bufferViews", a.GetProperty("bufferView").GetInt32());
            int start = Number(a, "byteOffset") + Number(view, "byteOffset"), step = Number(view, "byteStride") is > 0 and var stride ? stride : size;
            return Enumerable.Range(0, a.GetProperty("count").GetInt32()).Select(i => read(start + i * step)).ToArray();
        }
        float Float(int at) => BinaryPrimitives.ReadSingleLittleEndian(data.AsSpan(at));
        var mesh = new ArrayMesh();
        foreach (var part in found.GetProperty("primitives").EnumerateArray())
        {
            var attributes = part.GetProperty("attributes");
            var points = List(attributes.GetProperty("POSITION").GetInt32(), 12, at => new Vector3(Float(at), Float(at + 4), Float(at + 8)) * scale);
            var uvs = List(attributes.GetProperty("TEXCOORD_0").GetInt32(), 8, at => new Vector2(Float(at), Float(at + 4)));
            int indices = part.GetProperty("indices").GetInt32();
            var corners = At("accessors", indices).GetProperty("componentType").GetInt32() == 5123
                ? List(indices, 2, at => (int)BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(at))) : List(indices, 4, at => BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(at)));
            var tool = new SurfaceTool();
            tool.Begin(Mesh.PrimitiveType.Triangles);
            for (int i = 0; i + 2 < corners.Length; i += 3)
            {
                // The file goes around the front of a triangle the other way than Godot. Each side is flat.
                Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]], normal = (b - a).Cross(c - a).Normalized();
                foreach (int k in new[] { corners[i], corners[i + 2], corners[i + 1] })
                {
                    tool.SetNormal(normal);
                    tool.SetUV(uvs[k]);
                    tool.AddVertex(points[k]);
                }
            }
            var material = new StandardMaterial3D { Roughness = .7f, MetallicSpecular = .35f, TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic };
            int texture = At("materials", part.GetProperty("material").GetInt32()).GetProperty("pbrMetallicRoughness").GetProperty("baseColorTexture").GetProperty("index").GetInt32();
            string picture = Path.Combine(folder, At("images", At("textures", texture).GetProperty("source").GetInt32()).GetProperty("uri").GetString()!);
            Image? Load()
            {
                if (!File.Exists(picture) || Image.LoadFromFile(picture) is not { } image || image.IsEmpty()) return null;
                image.GenerateMipmaps();
                return image;
            }
            if (Load() is { } shown)
            {
                material.AlbedoTexture = ImageTexture.CreateFromImage(shown);
                WorldTextures.Follow(material.AlbedoTexture, Load);
            }
            tool.Commit(mesh);
            mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, material);
        }
        return mesh.GetSurfaceCount() > 0 ? mesh : null;
    }
}
