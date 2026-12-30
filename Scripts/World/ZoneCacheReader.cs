using System.Runtime.InteropServices;
using System.Text.Json;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>Reads the local binary zone cache and builds GPU-resident ArrayMeshes on worker threads.</summary>
public static class ZoneCacheReader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static ZoneCacheMeta LoadMeta(string cacheRoot, string zoneCode, string? assetsRoot = null)
    {
        string path = CacheLayout.ZoneMetaPath(cacheRoot, zoneCode);
        if (!File.Exists(path))
            throw new FileNotFoundException($"No converted cache for zone '{zoneCode}' at {path}.");
        ZoneCacheMeta? meta = JsonSerializer.Deserialize<ZoneCacheMeta>(File.ReadAllText(path), JsonOptions);
        if (meta == null) throw new InvalidDataException($"Could not parse {path}.");
        if (meta.FormatVersion != CacheFormat.Version)
            throw new InvalidDataException($"Cache format {meta.FormatVersion} does not match runtime format {CacheFormat.Version}. Re-run the converter.");
        if (meta.GroundVersion != OutdoorZones.GroundVersionOf(zoneCode))
            throw new InvalidDataException($"The ground of {zoneCode} has version {meta.GroundVersion}, not {OutdoorZones.GroundVersionOf(zoneCode)}. Re-run the converter.");
        if (meta.ObjectsVersion != RestoredZones.VersionOf(zoneCode))
            throw new InvalidDataException($"The objects of {zoneCode} have version {meta.ObjectsVersion}, not {RestoredZones.VersionOf(zoneCode)}. Re-run the converter.");
        if (meta.Cells.Count == 0) throw new InvalidDataException("Zone cache has no cells.");
        string assets = assetsRoot ?? Path.Combine(Path.GetDirectoryName(Path.GetFullPath(cacheRoot)) ?? "", EqPlace.Assets);
        if (!Directory.Exists(assets)) assets = EqAssetsIndex.ResolveAssetsRoot();
        foreach (var material in meta.Materials.Concat(meta.Mob?.Materials ?? [])) material.OriginalTexturePath = EqPlace.Moved(material.OriginalTexturePath, assets);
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

    /// <summary>
    /// The zone in full detail, joined by material into large blocks. What is see-through stays in the small baked cells,
    /// because it is drawn in order of distance. Surfaces that EverQuest never shows are left out, and floors it left open from
    /// below get an underside.
    /// </summary>
    internal static List<ZoneBlock> BuildBlocks(byte[][] cellBytes, string folder, ZoneCacheMeta meta, Material[] materials, out int undersides, out ZoneWalls walls, Predicate<MeshSurfaceData>? replaced = null)
    {
        var cells = new List<MeshSurfaceData>[cellBytes.Length];
        Parallel.For(0, cells.Length, c => cells[c] = Surfaces(cellBytes[c]));
        return BuildBlocks(cells, folder, meta, materials, out undersides, out walls, replaced);
    }

    /// <summary>What a baked cell shows in full detail.</summary>
    internal static List<MeshSurfaceData> Surfaces(byte[] cell) => ZoneBinary.ReadCell(cell).Lods.First(l => l.Tier == 0).Surfaces;

    /// <param name="cells">The surfaces of each cell, in the order of the zone's cells. The lists are used up.</param>
    /// <param name="folder">Where the prepared zone lies.</param>
    internal static List<ZoneBlock> BuildBlocks(List<MeshSurfaceData>[] cells, string folder, ZoneCacheMeta meta, Material[] materials, out int undersides, out ZoneWalls walls, Predicate<MeshSurfaceData>? replaced = null)
    {
        var step = Pace.SharesInTurn();
        var solid = new Dictionary<(int X, int Z), Dictionary<int, List<MeshSurfaceData>>>();
        var result = new List<ZoneBlock>();
        int side = Math.Max(1, (int)(ZoneRenderer.BlockMeters / meta.CellSize));
        bool Clear(int id) => id >= 0 && id < materials.Length && materials[id] is not StandardMaterial3D { Transparency: not BaseMaterial3D.TransparencyEnum.Alpha };
        bool Unseen(int id) => id >= 0 && id < materials.Length && materials[id] is StandardMaterial3D { AlbedoTexture: null, AlbedoColor.A: 0f, Transparency: BaseMaterial3D.TransparencyEnum.Alpha };
        var beds = materials.ToList();
        int laid = PoolBeds.Lay(cells, beds);
        if (laid > 0) GD.Print($"EverQuest: {laid:N0} pieces of pool beds were painted as water");
        materials = [.. beds];
        var oneSided = materials.Select(m => m is StandardMaterial3D { CullMode: BaseMaterial3D.CullModeEnum.Back, Transparency: BaseMaterial3D.TransparencyEnum.Disabled }).ToArray();
        var cutout = materials.Select(m => m is StandardMaterial3D { Transparency: BaseMaterial3D.TransparencyEnum.AlphaScissor }).ToArray();
        foreach (var surfaces in cells)
        {
            if (replaced != null) surfaces.RemoveAll(replaced);
            surfaces.RemoveAll(s => s.VertexCount == 0 || s.Indices.Length < 3 || Unseen(s.MaterialId));
        }
        step("zone beds");
        int added = 0;
        Parallel.For(0, cells.Length, c => { foreach (var s in cells[c]) ZoneNormals.Mend(s, s.MaterialId >= 0 && s.MaterialId < cutout.Length && cutout[s.MaterialId]); });
        Parallel.For(0, cells.Length, c => Interlocked.Add(ref added, OpenFloors.Close(cells[c], id => id >= 0 && id < oneSided.Length && oneSided[id])));
        step("zone floors");
        undersides = added;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var trees = ZoneTrees.Weigh(cells, ZoneTrees.Read(folder, meta), cutout);
        if (trees.Trees > 0) GD.Print($"EverQuest: {trees.Swaying:N0} of {trees.Trees:N0} trees sway, {trees.Carrying:N0} carry something, {watch.ElapsedMilliseconds} ms");
        step("zone trees");
        bool Alone(int id) => id >= 0 && id < materials.Length && (GlassPanes.IsGlass(materials[id]) || GlassFire.IsFire(materials[id]) || IceBlocks.IsIce(materials[id]));
        foreach (var glass in cells.SelectMany(c => c).Where(s => Alone(s.MaterialId)).GroupBy(s => s.MaterialId))
        {
            if (IceBlocks.IsIce(materials[glass.Key]))
            {
                foreach (var (ice, own) in IceBlocks.Blocks(Join(glass.Key, [.. glass]), (ShaderMaterial)materials[glass.Key]))
                    if (BuildMesh([ice], materials) is { } block)
                    {
                        block.SurfaceSetMaterial(0, own);
                        result.Add(new ZoneBlock(Mathf.FloorToInt(ice.Positions[0] / meta.CellSize), Mathf.FloorToInt(ice.Positions[2] / meta.CellSize), block, ice.TriangleCount, false, []));
                    }
                continue;
            }
            foreach (var tile in GlassFire.IsFire(materials[glass.Key]) ? GlassFire.Strips(Join(glass.Key, [.. glass])) : GlassPanes.Tiles(Join(glass.Key, [.. glass])))
                if (BuildMesh([tile], materials) is { } pane)
                    result.Add(new ZoneBlock(Mathf.FloorToInt(tile.Positions[0] / meta.CellSize), Mathf.FloorToInt(tile.Positions[2] / meta.CellSize), pane, tile.TriangleCount, false, []));
        }
        foreach (var surfaces in cells) surfaces.RemoveAll(s => Alone(s.MaterialId));
        step("zone glass");
        // Leaves and bars throw no shadow from a lamp: they would need their pictures for it.
        walls = new ZoneWalls(cells, id => !Clear(id) && !(id >= 0 && id < cutout.Length && cutout[id]));
        step("zone walls");
        // Everything above asks for materials by their number in the zone. From here on there are copies behind them.
        watch.Restart();
        var all = materials.ToList();
        int crystals = CrystalIce.Measure(cells, all);
        if (crystals > 0) GD.Print($"EverQuest: {crystals:N0} crystals are ice, {watch.ElapsedMilliseconds} ms");
        watch.Restart();
        step("zone ice");
        int sheets = TwoSides.Part(cells, all);
        step("zone sheets");
        var leaves = System.Diagnostics.Stopwatch.StartNew();
        int twins = OS.GetEnvironment("CAMP_CHECK_LEAVES") == "twice" ? 0 : TwinLeaves.Drop(cells, id => id >= 0 && id < cutout.Length && cutout[id]);
        if (OS.GetEnvironment("CAMP_CHECK_LEAVES") == "count")
            Diagnostics.LeafPairs.Count(cells, id => id >= 0 && id < cutout.Length && cutout[id], id => meta.Materials.FirstOrDefault(m => m.Id == id)?.Name ?? $"material {id}");
        if (twins > 0) GD.Print($"EverQuest: {twins:N0} leaves were there twice, {leaves.ElapsedMilliseconds} ms");
        step("zone leaves");
        var looks = new Dictionary<int, int>();
        var (rapids, running) = Streams.Shape(cells, id => id >= 0 && id < materials.Length && WaterSurface.IsPool(materials[id]), id =>
        {
            if (looks.TryGetValue(id, out int look)) return look;
            all.Add(WaterSurface.Running((ShaderMaterial)materials[id]));
            return looks[id] = all.Count - 1;
        });
        if (running > 0) GD.Print($"EverQuest: {running:N0} pieces of water run downhill");
        materials = [.. all];
        foreach (var (at, spray, triangles) in Waterfalls.Spray(Waterfalls.Shape(cells, id => id >= 0 && id < materials.Length && WaterSurface.IsFall(materials[id])).Concat(rapids).ToList(), meta.CellSize))
            result.Add(new ZoneBlock(Mathf.FloorToInt(at.X / meta.CellSize), Mathf.FloorToInt(at.Z / meta.CellSize), spray, triangles, false, []));
        if (sheets > 0) GD.Print($"EverQuest: {sheets:N0} sheets with holes have their other side, {watch.ElapsedMilliseconds} ms");
        step("zone water");
        for (int c = 0; c < cells.Length; c++)
        {
            var cell = meta.Cells[c];
            var surfaces = cells[c];
            var clear = surfaces.Where(s => Clear(s.MaterialId)).ToList();
            if (BuildMesh(clear, materials) is { } own) result.Add(new ZoneBlock(cell.X, cell.Z, own, clear.Sum(s => s.TriangleCount), false, Tops(clear.Where(s => s.MaterialId >= 0 && s.MaterialId < materials.Length && materials[s.MaterialId] is ShaderMaterial)))
            {
                Waters = clear.Where(s => s.MaterialId >= 0 && s.MaterialId < materials.Length && WaterSurface.IsPool(materials[s.MaterialId])).Select(s => ((ShaderMaterial)materials[s.MaterialId], Tops([s]))).ToList(),
            });
            var key = (Mathf.FloorToInt((float)cell.X / side), Mathf.FloorToInt((float)cell.Z / side));
            foreach (var s in surfaces.Where(s => !Clear(s.MaterialId)))
            {
                if (!solid.TryGetValue(key, out var block)) solid[key] = block = new();
                if (!block.TryGetValue(s.MaterialId, out var parts)) block[s.MaterialId] = parts = new();
                parts.Add(s);
            }
        }
        step("zone clear");
        var copies = new Dictionary<int, int>();
        foreach (var (at, block) in solid)
        {
            foreach (int id in block.Keys.ToArray())
            {
                var parts = block[id].SelectMany(s => TileEdges.Split(s, all, copies)).ToLookup(s => s.MaterialId);
                foreach (var part in parts) block[part.Key] = [.. part];
                if (!parts.Contains(id)) block.Remove(id);
            }
        }
        step("zone edges");
        materials = [.. all];
        foreach (var (at, block) in solid)
        {
            // Godot drops what goes over 256 surfaces in one mesh, and Qeynos has more materials than that in a block.
            foreach (var joined in block.Select(b => Join(b.Key, b.Value)).Where(s => s.VertexCount > 0 && s.Indices.Length >= 3).Chunk(256))
                if (BuildMesh([.. joined], materials) is { } mesh) result.Add(new ZoneBlock(at.X, at.Z, mesh, joined.Sum(s => s.TriangleCount), true, Tops(joined.Where(s => s.MaterialId < 0 || s.MaterialId >= materials.Length || materials[s.MaterialId] is StandardMaterial3D { Transparency: BaseMaterial3D.TransparencyEnum.Disabled }))) { Surfaces = joined, Materials = materials });
        }
        step("zone meshes");
        return result;
    }

    /// <summary>The triangles that look up, except for steep ones, in Godot's order of corners.</summary>
    private static Vector3[] Tops(IEnumerable<MeshSurfaceData> surfaces)
    {
        var result = new List<Vector3>();
        foreach (var s in surfaces)
        {
            var points = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                Vector3 a = points[s.Indices[i]], b = points[s.Indices[i + 1]], c = points[s.Indices[i + 2]];
                var way = (b - a).Cross(c - a);
                if (way.Y <= .45f * way.Length()) continue;
                result.Add(a);
                result.Add(c);
                result.Add(b);
            }
        }
        return result.ToArray();
    }

    private static MeshSurfaceData Join(int material, List<MeshSurfaceData> parts)
    {
        var indices = new int[parts.Sum(p => p.Indices.Length)];
        int at = 0, first = 0;
        foreach (var part in parts)
        {
            foreach (int i in part.Indices) indices[at++] = first + i;
            first += part.VertexCount;
        }
        return new MeshSurfaceData
        {
            Sway = parts.Any(p => p.Sway.Length > 0) ? parts.SelectMany(p => p.Sway.Length > 0 ? p.Sway : new float[p.VertexCount * 2]).ToArray() : [],
            Ice = parts.Any(p => p.Ice.Length > 0) ? parts.SelectMany(p => p.Ice.Length > 0 ? p.Ice : new float[p.VertexCount * CrystalIce.Each]).ToArray() : [],
            MaterialId = material, Indices = indices,
            Positions = parts.SelectMany(p => p.Positions).ToArray(), Normals = parts.SelectMany(p => p.Normals).ToArray(), Uvs = parts.SelectMany(p => p.Uvs).ToArray(),
        };
    }

    public static ArrayMesh? BuildMobFarMesh(byte[] bytes, Material[] materials)
    {
        List<MeshSurfaceData> surfaces = ZoneBinary.ReadMobFar(bytes);
        return BuildMesh(surfaces, materials);
    }

    internal static ArrayMesh? BuildMesh(List<MeshSurfaceData> surfaces, Material[] materials)
    {
        EngineWork.StopIfClosing();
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

            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = vertices;
            arrays[(int)Mesh.ArrayType.Normal] = normals;
            arrays[(int)Mesh.ArrayType.TexUV] = uvs;
            arrays[(int)Mesh.ArrayType.Index] = indices;

            var own = s.MaterialId >= 0 && s.MaterialId < materials.Length ? materials[s.MaterialId] : null;
            var windy = s.Sway.Length > 0 && own is StandardMaterial3D plain ? SwayingTrees.Material(plain) : null;
            if (windy != null) arrays[(int)Mesh.ArrayType.Custom0] = SwayingTrees.Pack(s.Sway);
            var ice = s.Ice.Length > 0 && own is StandardMaterial3D crystal ? CrystalIce.Material(crystal) : null;
            if (ice != null) arrays[(int)Mesh.ArrayType.Custom0] = CrystalIce.Pack(s.Ice);

            int before = mesh.GetSurfaceCount();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays, flags: ice != null ? CrystalIce.Format : windy != null ? SwayingTrees.Format : 0);
            if (mesh.GetSurfaceCount() > before)
            {
                if (own != null) mesh.SurfaceSetMaterial(before, ice ?? windy ?? own);
                added++;
            }
            Pace.Mesh(vertices.Length + indices.Length / 3);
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
        return Ladder.WithRamps(Path.GetFileName(Path.TrimEndingDirectorySeparator(zoneDir)), ZoneTrunks.With(zoneDir, meta, ZoneBinary.ReadCollision(File.ReadAllBytes(full))));
    }

    public static byte[] LoadMobFarBytes(string zoneDir, MobMeta mob)
    {
        string full = Path.Combine(zoneDir, mob.FarFile.Replace('/', Path.DirectorySeparatorChar));
        return File.ReadAllBytes(full);
    }
}
