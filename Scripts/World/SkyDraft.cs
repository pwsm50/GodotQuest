using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The wind that rises around the lone rock in the bay of East Freeport and carries people up to the Plane of Sky. Only the picture:
/// the way itself is a portal in ZoneLines.json, and the picture stands where that says. See docs/reference/sky-updraft.md.
/// </summary>
internal static class SkyDraft
{
    internal const string Zone = "freporte", Name = "SkyDraft";
    private const float Tall = 24f, SkyReach = 1.35f;
    private const int Motes = 60;

    internal static Portal? Way => ZoneExits.Portals.FirstOrDefault(p => p.Zone == Zone && p.To.To == "airplane");

    /// <summary>Puts the wind into the zone. Does nothing in every other zone.</summary>
    internal static void Hang(ZoneRenderer zone, string zoneCode, string assetsRoot, float unitScale)
    {
        if (zoneCode != Zone || Way is not { } way || EqZoneMapper.TryLoad(assetsRoot, zoneCode, unitScale) is not { } mapper) return;
        float reach = way.Reach * mapper.ToWorld(1f, 0f, 0f).DistanceTo(mapper.ToWorld(0f, 0f, 0f));
        var node = new Node3D { Name = Name, Position = mapper.ToWorld(way.At[0], way.At[1], way.At[2]) };
        node.AddChild(new MeshInstance3D
        {
            Name = "Wind", Mesh = FireVolumes.UnitBox(FireVolumes.Material("updraft")), Scale = new Vector3(reach * SkyReach, Tall, reach * SkyReach),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        var motes = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/updraft_motes.gdshader") };
        motes.SetShaderParameter("wide", reach);
        motes.SetShaderParameter("tall", Tall * .8f);
        node.AddChild(new MeshInstance3D
        {
            Name = "Motes", Mesh = Specks(motes, Motes), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            CustomAabb = new Aabb(new Vector3(-reach * 1.5f, 0f, -reach * 1.5f), new Vector3(reach * 3f, Tall, reach * 3f)),
        });
        node.AddChild(new OmniLight3D
        {
            Name = "Glow", Position = Vector3.Up * 8f, LightColor = new Color(.6f, .8f, 1f), LightEnergy = .2f, OmniRange = 16f, ShadowEnabled = false,
            DistanceFadeEnabled = true, DistanceFadeBegin = 120f, DistanceFadeLength = 40f,
        });
        zone.AddChild(node);
    }

    /// <summary>Quads without a place of their own. The shader moves them, so nothing has to be sent each frame.</summary>
    internal static ArrayMesh Specks(Material material, int count)
    {
        var dice = new Random(4);
        var points = new Vector3[count * 4];
        var uvs = new Vector2[count * 4];
        var own = new float[count * 16];
        var indices = new int[count * 6];
        for (int i = 0; i < count; i++)
        {
            float a = dice.NextSingle(), b = dice.NextSingle(), c = dice.NextSingle(), d = dice.NextSingle();
            for (int k = 0; k < 4; k++)
            {
                int v = i * 4 + k;
                uvs[v] = new Vector2(k is 1 or 2 ? 1f : 0f, k >= 2 ? 1f : 0f);
                points[v] = new Vector3(uvs[v].X, uvs[v].Y, 0f);
                (own[v * 4], own[v * 4 + 1], own[v * 4 + 2], own[v * 4 + 3]) = (a, b, c, d);
            }
            (indices[i * 6], indices[i * 6 + 1], indices[i * 6 + 2], indices[i * 6 + 3], indices[i * 6 + 4], indices[i * 6 + 5]) = (i * 4, i * 4 + 1, i * 4 + 2, i * 4, i * 4 + 2, i * 4 + 3);
        }
        var mesh = new ArrayMesh();
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points;
        arrays[(int)Mesh.ArrayType.TexUV] = uvs;
        arrays[(int)Mesh.ArrayType.Custom0] = own;
        arrays[(int)Mesh.ArrayType.Index] = indices;
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays, flags: (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.RgbaFloat << (int)Mesh.ArrayFormat.FormatCustom0Shift));
        mesh.SurfaceSetMaterial(0, material);
        return mesh;
    }
}
