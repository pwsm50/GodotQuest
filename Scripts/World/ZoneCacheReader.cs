using System.Runtime.InteropServices;
using System.Text.Json;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

public sealed class LodRenderData
{
    public int Tier { get; init; }
    public ArrayMesh Mesh { get; init; } = null!;
    public int Triangles { get; init; }
    public int Surfaces { get; init; }
}

public sealed class CellRenderData
{
    public CellMeta Meta { get; init; } = null!;
    public List<LodRenderData> Lods { get; init; } = new();
}

/// <summary>Reads the local binary zone cache and builds GPU-resident ArrayMeshes on worker threads.</summary>
public static class ZoneCacheReader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static ZoneCacheMeta LoadMeta(string cacheRoot, string zoneCode)
    {
        string path = CacheLayout.ZoneMetaPath(cacheRoot, zoneCode);
        if (!File.Exists(path))
            throw new FileNotFoundException($"No converted cache for zone '{zoneCode}' at {path}.");
        ZoneCacheMeta? meta = JsonSerializer.Deserialize<ZoneCacheMeta>(File.ReadAllText(path), JsonOptions);
        if (meta == null) throw new InvalidDataException($"Could not parse {path}.");
        if (meta.FormatVersion != CacheFormat.Version)
            throw new InvalidDataException($"Cache format {meta.FormatVersion} does not match runtime format {CacheFormat.Version}. Re-run the converter.");
        if (meta.Cells.Count == 0) throw new InvalidDataException("Zone cache has no cells.");
        return meta;
    }

    public static string ZoneDir(string cacheRoot, string zoneCode) => CacheLayout.ZoneDirectory(cacheRoot, zoneCode);

    public static byte[][] ReadCellFiles(string zoneDir, ZoneCacheMeta meta)
    {
        var result = new byte[meta.Cells.Count][];
        Parallel.For(0, meta.Cells.Count, i =>
        {
            string full = Path.Combine(zoneDir, meta.Cells[i].File.Replace('/', Path.DirectorySeparatorChar));
            result[i] = File.ReadAllBytes(full);
        });
        return result;
    }

    internal static List<CellRenderData> BuildCellMeshes(byte[][] cellBytes, ZoneCacheMeta meta, Material[] materials, Func<MeshSurfaceData, int, bool>? replaced = null)
    {
        var result = new List<CellRenderData>(cellBytes.Length);
        for (int c = 0; c < cellBytes.Length; c++)
        {
            CellFileData file = ZoneBinary.ReadCell(cellBytes[c]);
            var render = new CellRenderData { Meta = meta.Cells[c] };
            foreach (MeshLodData lod in file.Lods)
            {
                if (replaced != null) lod.Surfaces.RemoveAll(s => replaced(s, lod.Tier));
                ArrayMesh? mesh = BuildMesh(lod.Surfaces, materials);
                if (mesh == null) continue;
                int tris = 0, surfaces = 0;
                foreach (var s in lod.Surfaces) { if (s.TriangleCount > 0) { tris += s.TriangleCount; surfaces++; } }
                render.Lods.Add(new LodRenderData { Tier = lod.Tier, Mesh = mesh, Triangles = tris, Surfaces = surfaces });
            }
            result.Add(render);
        }
        return result;
    }

    public static ArrayMesh? BuildMobFarMesh(byte[] bytes, Material[] materials)
    {
        List<MeshSurfaceData> surfaces = ZoneBinary.ReadMobFar(bytes);
        return BuildMesh(surfaces, materials);
    }

    private static ArrayMesh? BuildMesh(List<MeshSurfaceData> surfaces, Material[] materials)
    {
        var mesh = new ArrayMesh();
        int added = 0;
        foreach (MeshSurfaceData s in surfaces)
        {
            if (s.VertexCount == 0 || s.Indices.Length < 3) continue;
            Vector3[] vertices = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan()).ToArray();
            Vector3[] normals = MemoryMarshal.Cast<float, Vector3>(s.Normals.AsSpan()).ToArray();
            Vector2[] uvs = MemoryMarshal.Cast<float, Vector2>(s.Uvs.AsSpan()).ToArray();
            // Baked buffers keep glTF winding (counter-clockwise front faces). Godot's ArrayMesh expects
            // clockwise front faces, so reverse each triangle here. Without this every single-sided zone
            // surface is culled from outside and visible only from below or from inside buildings.
            int[] sourceIndices = s.Indices;
            int[] indices = new int[sourceIndices.Length];
            for (int i = 0; i + 2 < sourceIndices.Length; i += 3)
            {
                indices[i] = sourceIndices[i];
                indices[i + 1] = sourceIndices[i + 2];
                indices[i + 2] = sourceIndices[i + 1];
            }

            var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = vertices;
            arrays[(int)Mesh.ArrayType.Normal] = normals;
            arrays[(int)Mesh.ArrayType.TexUV] = uvs;
            arrays[(int)Mesh.ArrayType.Index] = indices;

            int before = mesh.GetSurfaceCount();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            if (mesh.GetSurfaceCount() > before)
            {
                if (s.MaterialId >= 0 && s.MaterialId < materials.Length)
                    mesh.SurfaceSetMaterial(before, materials[s.MaterialId]);
                added++;
            }
        }
        if (mesh.GetSurfaceCount() == 0)
        {
            mesh.Dispose();
            return null;
        }
        return mesh;
    }

    public static MapFileData LoadMap(string zoneDir, ZoneCacheMeta meta)
    {
        string full = Path.Combine(zoneDir, meta.Map.File.Replace('/', Path.DirectorySeparatorChar));
        MapFileData map = ZoneBinary.ReadMap(File.ReadAllBytes(full));
        if (map.Width != meta.Map.Width || map.Height != meta.Map.Height)
            throw new InvalidDataException("Map cache header does not match zone.json.");
        return map;
    }

    public static float[] LoadCollision(string zoneDir, ZoneCacheMeta meta)
    {
        string full = Path.Combine(zoneDir, meta.Collision.File.Replace('/', Path.DirectorySeparatorChar));
        return ZoneBinary.ReadCollision(File.ReadAllBytes(full));
    }

    public static byte[] LoadMobFarBytes(string zoneDir, MobMeta mob)
    {
        string full = Path.Combine(zoneDir, mob.FarFile.Replace('/', Path.DirectorySeparatorChar));
        return File.ReadAllBytes(full);
    }
}
