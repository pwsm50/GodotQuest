using System.Numerics;
using CampCheck.Shared;

namespace CampCheck.Converter;

internal static class MobBaker
{
    private const int FarTriangleTarget = 360;
    private const int FarRawThreshold = 480;
    private const int MaxFarSurfaces = 4;

    public static (MobMeta meta, List<MeshSurfaceData> farSurfaces) Bake(EqMobRef mob, string zoneDir, string assetsRoot,
        float unitScale, MaterialRegistry materials, Action<string> log)
    {
        if (!File.Exists(mob.FileFull)) throw new FileNotFoundException($"Mob model not found: {mob.FileFull}");
        GltfContent content = GltfReader.Read(mob.FileFull);
        foreach (string w in content.Warnings) log("  glTF warning: " + w);
        if (!content.Bounds.HasGeometry || content.Primitives.Count == 0)
            throw new InvalidDataException($"Mob glTF has no triangle geometry: {mob.FileFull}");

        float rawMinY = content.Bounds.MinY;
        float rawMaxY = content.Bounds.MaxY;
        float rawHeight = MathF.Max(0.05f, rawMaxY - rawMinY);
        float measuredMeters = rawHeight * unitScale;
        // Character glTFs are skinned and read in raw mesh units, so raw bounds are not a reliable zone-scale
        // measurement. Known races use the EQ height table (0.36 m/ft); scale the baked geometry to match.
        float heightMeters = EqRaceHeights.ResolveHeightMeters(mob.Code, mob.Name, measuredMeters, out string heightSource);
        heightMeters = Math.Clamp(heightMeters, 0.2f, 40f);
        float geometryScale = heightMeters / rawHeight;
        float shiftY = rawMinY * geometryScale;
        log($"  mob height rule: '{mob.Code}' raw {rawHeight:0.000} units, raw*zoneScale {measuredMeters:0.00} m -> {heightMeters:0.00} m ({heightSource}); geometry scale {geometryScale:0.0000}");

        var materialIds = new Dictionary<int, int>();
        var sourceSurfaces = new List<MeshSurfaceData>();
        var appendByMaterial = new Dictionary<int, List<MeshSurfaceData>>();
        int sourceTriangles = 0;

        foreach (RawPrimitive prim in content.Primitives)
        {
            if (prim.Positions.Length < 9 || prim.Indices.Length < 3) continue;
            if (!materialIds.TryGetValue(prim.MaterialIndex, out int materialId))
            {
                SourceMaterial srcMat = prim.MaterialIndex >= 0 && prim.MaterialIndex < content.Materials.Count
                    ? content.Materials[prim.MaterialIndex] : new SourceMaterial();
                materialId = materials.Register(srcMat);
                materialIds[prim.MaterialIndex] = materialId;
            }
            MeshSurfaceData scaled = BuildScaledSurface(prim, materialId, geometryScale, shiftY, ref sourceTriangles);
            if (scaled.TriangleCount == 0) continue;
            sourceSurfaces.Add(scaled);
            if (!appendByMaterial.TryGetValue(materialId, out var list))
            {
                list = new List<MeshSurfaceData>();
                appendByMaterial[materialId] = list;
            }
            list.Add(scaled);
        }
        if (sourceSurfaces.Count == 0) throw new InvalidDataException("Mob conversion produced no triangles.");

        int sourceTotal = sourceTriangles;
        List<MeshSurfaceData> far;
        if (sourceTotal <= FarRawThreshold)
        {
            far = sourceSurfaces;
        }
        else
        {
            float step = MathF.Max(0.035f, heightMeters / 22f);
            far = new List<MeshSurfaceData>();
            int bestTotal = int.MaxValue;
            List<MeshSurfaceData>? best = null;
            for (int iter = 0; iter < 22; iter++)
            {
                var candidate = new List<MeshSurfaceData>();
                int total = 0;
                foreach (var s in sourceSurfaces)
                {
                    MeshSurfaceData c = GeometryUtil.ClusterDecimate(s, step);
                    if (c.TriangleCount > 0) { candidate.Add(c); total += c.TriangleCount; }
                }
                if (total > 0 && (best == null || total < bestTotal))
                {
                    best = candidate;
                    bestTotal = total;
                }
                if (total > 0 && total <= FarTriangleTarget) break;
                if (total == 0 && best != null) break;
                step *= 1.28f;
            }
            if (best != null) far = best;
        }

        // Keep the largest material groups so the far LOD stays at a few draw calls.
        far = far.OrderByDescending(s => s.TriangleCount).Take(MaxFarSurfaces).ToList();
        // Re-normalize feet to y = 0 after clustering.
        float minFarY = float.MaxValue;
        foreach (var s in far)
            for (int i = 1; i < s.Positions.Length; i += 3)
                if (s.Positions[i] < minFarY) minFarY = s.Positions[i];
        if (minFarY != float.MaxValue && MathF.Abs(minFarY) > 1e-6f)
        {
            foreach (var s in far)
                for (int i = 1; i < s.Positions.Length; i += 3)
                    s.Positions[i] -= minFarY;
        }

        using (var fs = File.Create(Path.Combine(zoneDir, "mob_far.bin")))
            ZoneBinary.WriteMobFar(fs, far);

        var fi = new FileInfo(mob.FileFull);
        string rel = "";
        try
        {
            string relative = Path.GetRelativePath(Path.GetFullPath(assetsRoot), fi.FullName);
            if (!relative.StartsWith("..", StringComparison.Ordinal) && !Path.IsPathRooted(relative))
                rel = relative.Replace('\\', '/');
        }
        catch { /* keep empty relative path; absolute fallback is stored below */ }

        int farTris = 0, farVerts = 0;
        foreach (var s in far) { farTris += s.TriangleCount; farVerts += s.VertexCount; }
        var meta = new MobMeta
        {
            Code = mob.Code,
            Name = mob.Name,
            SourceRelFile = rel,
            SourceFullFile = fi.FullName,
            SourceSize = fi.Length,
            SourceMtimeUtcTicks = fi.LastWriteTimeUtc.Ticks,
            MinYSourceUnits = rawMinY,
            MaxYSourceUnits = rawMaxY,
            HeightMeters = heightMeters,
            FarFile = "mob_far.bin",
            FarSourceTriangles = sourceTotal,
            FarTriangles = farTris,
            FarVertices = farVerts,
            FarSurfaces = far.Count,
            Materials = materials.Materials,
        };
        log($"  mob '{mob.Code}' ({mob.Name}): height {heightMeters:0.00} m, far LOD {sourceTotal:N0} -> {farTris:N0} triangles in {far.Count} draw surface(s) [{heightSource}]");
        return (meta, far);
    }

    private static MeshSurfaceData BuildScaledSurface(RawPrimitive prim, int materialId, float scale, float shiftY, ref int sourceTriangles)
    {
        int vc = prim.Positions.Length / 3;
        bool hasNormals = prim.Normals.Length == prim.Positions.Length;
        bool hasUvs = prim.Uvs.Length == vc * 2;
        int triCount = prim.Indices.Length / 3;
        sourceTriangles += triCount;

        if (hasNormals)
        {
            var positions = new float[vc * 3];
            var normals = new float[vc * 3];
            var uvs = new float[vc * 2];
            for (int i = 0; i < vc; i++)
            {
                positions[i * 3] = prim.Positions[i * 3] * scale;
                positions[i * 3 + 1] = prim.Positions[i * 3 + 1] * scale - shiftY;
                positions[i * 3 + 2] = prim.Positions[i * 3 + 2] * scale;
                Vector3 n = new(prim.Normals[i * 3], prim.Normals[i * 3 + 1], prim.Normals[i * 3 + 2]);
                if (n.LengthSquared() > 1e-20f) n = Vector3.Normalize(n); else n = Vector3.UnitY;
                normals[i * 3] = n.X; normals[i * 3 + 1] = n.Y; normals[i * 3 + 2] = n.Z;
                if (hasUvs)
                {
                    uvs[i * 2] = prim.Uvs[i * 2];
                    uvs[i * 2 + 1] = prim.Uvs[i * 2 + 1];
                }
            }
            return new MeshSurfaceData
            {
                MaterialId = materialId,
                Positions = positions,
                Normals = normals,
                Uvs = uvs,
                Indices = prim.Indices,
            };
        }

        // No normals in source: duplicate triangle vertices and use flat face normals.
        var p = new List<float>(triCount * 9);
        var nrm = new List<float>(triCount * 9);
        var uvOut = new List<float>(triCount * 6);
        var idx = new List<int>(triCount * 3);
        for (int t = 0; t + 2 < prim.Indices.Length; t += 3)
        {
            int i0 = prim.Indices[t], i1 = prim.Indices[t + 1], i2 = prim.Indices[t + 2];
            Vector3 p0 = ScaledPos(prim.Positions, i0, scale, shiftY);
            Vector3 p1 = ScaledPos(prim.Positions, i1, scale, shiftY);
            Vector3 p2 = ScaledPos(prim.Positions, i2, scale, shiftY);
            GeometryUtil.ComputeFaceNormal(p0, p1, p2, out Vector3 fn);
            int baseIndex = idx.Count;
            AppendVertex(p, nrm, uvOut, p0, fn, hasUvs ? UvAt(prim.Uvs, i0) : Vector2.Zero);
            AppendVertex(p, nrm, uvOut, p1, fn, hasUvs ? UvAt(prim.Uvs, i1) : Vector2.Zero);
            AppendVertex(p, nrm, uvOut, p2, fn, hasUvs ? UvAt(prim.Uvs, i2) : Vector2.Zero);
            idx.Add(baseIndex); idx.Add(baseIndex + 1); idx.Add(baseIndex + 2);
        }
        return new MeshSurfaceData
        {
            MaterialId = materialId,
            Positions = p.ToArray(),
            Normals = nrm.ToArray(),
            Uvs = uvOut.ToArray(),
            Indices = idx.ToArray(),
        };
    }

    private static Vector3 ScaledPos(float[] positions, int index, float scale, float shiftY)
        => new(positions[index * 3] * scale, positions[index * 3 + 1] * scale - shiftY, positions[index * 3 + 2] * scale);

    private static Vector2 UvAt(float[] uvs, int index) => new(uvs[index * 2], uvs[index * 2 + 1]);

    private static void AppendVertex(List<float> p, List<float> n, List<float> uv, Vector3 pos, Vector3 normal, Vector2 tex)
    {
        p.Add(pos.X); p.Add(pos.Y); p.Add(pos.Z);
        n.Add(normal.X); n.Add(normal.Y); n.Add(normal.Z);
        uv.Add(tex.X); uv.Add(tex.Y);
    }
}
