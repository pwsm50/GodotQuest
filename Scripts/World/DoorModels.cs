using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>A door model ready for the scene: Y up, in meters, turned as EverQuest's world is.</summary>
internal sealed record DoorModel(ArrayMesh Mesh, ConcavePolygonShape3D Shape, Aabb Bounds, bool Solid, IReadOnlyList<RainbowVolumes.Bow> Rainbows);

/// <summary>Turns the models of EqObjectModels into meshes and collision, one for each model and size.</summary>
internal sealed class DoorModels
{
    private readonly EqObjectModels _source;
    private readonly float _meters;
    private readonly Dictionary<(string, float, bool), DoorModel?> _built = new();
    private readonly Dictionary<(string, EqModelBlend), StandardMaterial3D> _materials = new();

    internal DoorModels(EqObjectModels source, float metersPerUnit) => (_source, _meters) = (source, metersPerUnit);

    /// <summary>EverQuest's model space to the world's axes.</summary>
    internal static Vector3 Turn(System.Numerics.Vector3 v) => new(-v.X, v.Z, v.Y);

    /// <param name="loose">Parts that EverQuest lets the player walk through stay that way.</param>
    internal DoorModel? Get(string name, float size, bool loose)
    {
        if (_built.TryGetValue((name, size, loose), out var known)) return known;
        return _built[(name, size, loose)] = _source.Models.TryGetValue(name, out var parts) ? Build(parts, size / 100f * _meters, loose) : null;
    }

    private DoorModel? Build(EqModelPart[] parts, float scale, bool loose)
    {
        var mesh = new ArrayMesh();
        var faces = new List<Vector3>();
        var solid = new List<Vector3>();
        var rainbows = new List<RainbowVolumes.Bow>();
        foreach (EqModelPart part in parts)
        {
            var positions = part.Positions.Select(p => Turn(p) * scale).ToArray();
            for (int i = 0; i < part.Triangles.Length; i++)
            {
                Vector3 corner = positions[part.Triangles[i]];
                faces.Add(corner);
                if (part.Solid[i / 3]) solid.Add(corner);
            }
            if (part.Blend == EqModelBlend.Hidden || part.Triangles.Length == 0) continue;
            if (RainbowVolumes.IsRainbow(part.Texture) && _source.Texture(part.Texture) is { } bytes && Picture(bytes, false) is { } picture)
            {
                RainbowVolumes.Corner Of(int i) => new(positions[part.Triangles[i]], new Vector2(part.Uvs[part.Triangles[i]].X, part.Uvs[part.Triangles[i]].Y));
                for (int i = 0; i + 2 < part.Triangles.Length; i += 3) RainbowVolumes.Place(rainbows, Of(i), Of(i + 1), Of(i + 2), picture);
                if (!RainbowVolumes.KeepPainted) continue;
            }
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = positions;
            arrays[(int)Mesh.ArrayType.Normal] = part.Normals.Select(n => Turn(n)).Select(n => n.LengthSquared() > 1e-6f ? n.Normalized() : Vector3.Up).ToArray();
            arrays[(int)Mesh.ArrayType.TexUV] = part.Uvs.Select(u => new Vector2(u.X, u.Y)).ToArray();
            arrays[(int)Mesh.ArrayType.Index] = part.Triangles;
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, Material(part.Texture, part.Blend));
        }
        if (faces.Count == 0) return null;
        var bounds = new Aabb(faces[0], Vector3.Zero);
        foreach (Vector3 corner in faces) bounds = bounds.Expand(corner);
        var shape = new ConcavePolygonShape3D { BackfaceCollision = true };
        shape.SetFaces((loose && solid.Count > 0 ? solid : faces).ToArray());
        return new DoorModel(mesh, shape, bounds, !loose || solid.Count > 0, rainbows);
    }

    private StandardMaterial3D Material(string name, EqModelBlend blend)
    {
        if (_materials.TryGetValue((name, blend), out var known)) return known;
        var material = new StandardMaterial3D
        {
            ResourceName = name, Roughness = 1f, MetallicSpecular = 0f, SpecularMode = BaseMaterial3D.SpecularModeEnum.Disabled,
            TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic,
        };
        if (_source.Texture(name) is { } bytes && Picture(bytes, blend == EqModelBlend.Masked) is { } image)
        {
            material.AlbedoTexture = ImageTexture.CreateFromImage(image);
            WorldTextures.Follow(material.AlbedoTexture, () => Picture(bytes, blend == EqModelBlend.Masked));
        }
        else material.AlbedoColor = new Color(.42f, .36f, .3f);
        if (blend == EqModelBlend.Masked)
        {
            material.Transparency = BaseMaterial3D.TransparencyEnum.AlphaScissor;
            material.AlphaScissorThreshold = .5f;
        }
        else if (blend != EqModelBlend.Opaque)
        {
            material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
            material.AlbedoColor = material.AlbedoColor with { A = blend switch { EqModelBlend.Faint => .25f, EqModelBlend.Half => .5f, EqModelBlend.Strong => .75f, _ => 1f } };
            if (blend == EqModelBlend.Additive)
            {
                material.BlendMode = BaseMaterial3D.BlendModeEnum.Add;
                material.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
            }
        }
        if (blend != EqModelBlend.Opaque) material.CullMode = BaseMaterial3D.CullModeEnum.Disabled;
        return _materials[(name, blend)] = material;
    }

    /// <param name="masked">The first palette color of a BMP is the hole color.</param>
    private static Image? Picture(byte[] bytes, bool masked)
    {
        var image = new Image();
        bool bmp = bytes is [(byte)'B', (byte)'M', ..];
        if ((bmp ? image.LoadBmpFromBuffer(bytes) : image.LoadDdsFromBuffer(bytes)) != Error.Ok || image.IsEmpty()) return null;
        if (image.IsCompressed() && image.Decompress() != Error.Ok) return null;
        if (image.HasMipmaps()) image.ClearMipmaps();
        image.Convert(Image.Format.Rgba8);
        // EverQuest stores a DDS bottom row first. A BMP already comes out upright.
        if (!bmp) image.FlipY();
        if (bmp && masked && bytes.Length > 58 && BitConverter.ToInt16(bytes, 28) <= 8)
        {
            int palette = 14 + BitConverter.ToInt32(bytes, 14);
            (byte b, byte g, byte r) = (bytes[palette], bytes[palette + 1], bytes[palette + 2]);
            byte[] pixels = image.GetData();
            for (int i = 0; i < pixels.Length; i += 4)
                if (pixels[i] == r && pixels[i + 1] == g && pixels[i + 2] == b) pixels[i + 3] = 0;
            image.SetData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgba8, pixels);
        }
        image.GenerateMipmaps();
        return image;
    }
}
