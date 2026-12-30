using System.Diagnostics;
using System.Numerics;
using CampCheck.Shared;

namespace CampCheck.Converter;

internal sealed class ZoneBakeResult
{
    public ZoneCacheMeta Meta { get; init; } = new();
    public List<string> Warnings { get; init; } = new();
}

internal static class ZoneBaker
{
    private sealed class CellBuilder
    {
        public int X;
        public int Z;
        public float MinX, MaxX, MinZ, MaxZ;
        public Dictionary<int, SurfaceBuilder> Surfaces { get; } = new();
    }

    public static ZoneBakeResult Bake(EqZoneRef zone, string zoneCode, string zoneDir, float unitScale, float cellSize,
        int maxTexture, MaterialRegistry materials, Action<string> log, GroundRounding.Settings? rounding = null)
    {
        if (!File.Exists(zone.FileFull)) throw new FileNotFoundException($"Zone model not found: {zone.FileFull}");
        if (cellSize < 8f) throw new ArgumentException("Cell size must be at least 8 meters.");

        var warnings = new List<string>();
        GltfContent content = GltfReader.Read(zone.FileFull, DoubledObjects.ReadList(zone.FileFull));
        if (content.DoubledObjects > 0) log($"  left out {content.DoubledObjects:N0} objects that were placed twice");
        // Of a zone that could not be read again it is not known what EverQuest left in the air.
        if (OutdoorZones.ClearsHangingTrees(zoneCode) && !RestoredZones.IsOld(zoneCode, zone.FileFull) && HangingTrees.TakeOut(content, unitScale) is { Count: > 0 } hanging)
        {
            log($"  left out {hanging.Count:N0} trees that hang in the air: {string.Join(", ", hanging.Take(8).Select(h => h.Model + " " + h.Place))}");
            content.LeftOut.AddRange(hanging);
        }
        foreach (string w in content.Warnings) { warnings.Add(w); log("  glTF warning: " + w); }
        if (content.Primitives.Count == 0) throw new InvalidDataException($"Zone glTF has no triangle geometry: {zone.FileFull}");

        float[] collisionTris;
        bool fromObj = false;
        int sourceCollisionTris = 0;
        if (!string.IsNullOrWhiteSpace(zone.CollisionFull) && File.Exists(zone.CollisionFull))
        {
            collisionTris = ObjReader.Load(zone.CollisionFull, unitScale, out sourceCollisionTris);
            collisionTris = DoubledObjects.TakeOut(collisionTris, content.Doubled, unitScale, out int removed);
            if (removed > 0) log($"  and {removed:N0} of their triangles from the collision");
            fromObj = collisionTris.Length >= 9;
        }
        else
        {
            collisionTris = Array.Empty<float>();
        }
        if (rounding != null) collisionTris = GroundRounding.Apply(content, collisionTris, unitScale, rounding, log);

        var materialIds = new Dictionary<int, int>();
        var cells = new SortedDictionary<(int X, int Z), CellBuilder>();
        BoundsTracker bounds = new();
        int sourceTriangles = 0;
        double focusWeightedX = 0, focusWeightedZ = 0, focusArea = 0;

        foreach (RawPrimitive prim in content.Primitives)
        {
            if (!materialIds.TryGetValue(prim.MaterialIndex, out int materialId))
            {
                SourceMaterial srcMat = prim.MaterialIndex >= 0 && prim.MaterialIndex < content.Materials.Count
                    ? content.Materials[prim.MaterialIndex]
                    : new SourceMaterial();
                materialId = materials.Register(srcMat);
                materialIds[prim.MaterialIndex] = materialId;
            }
            int vc = prim.Positions.Length / 3;
            if (vc == 0 || prim.Indices.Length < 3) continue;
            bool hasNormals = prim.Normals.Length == prim.Positions.Length;
            bool hasUvs = prim.Uvs.Length == vc * 2;

            for (int t = 0; t + 2 < prim.Indices.Length; t += 3)
            {
                int i0 = prim.Indices[t], i1 = prim.Indices[t + 1], i2 = prim.Indices[t + 2];
                sourceTriangles++;
                Vector3 p0 = RawPos(prim.Positions, i0) * unitScale;
                Vector3 p1 = RawPos(prim.Positions, i1) * unitScale;
                Vector3 p2 = RawPos(prim.Positions, i2) * unitScale;
                GeometryUtil.ComputeFaceNormal(p0, p1, p2, out Vector3 faceNormal);

                Vector3 n0 = hasNormals ? RawNormal(prim.Normals, i0) : faceNormal;
                Vector3 n1 = hasNormals ? RawNormal(prim.Normals, i1) : faceNormal;
                Vector3 n2 = hasNormals ? RawNormal(prim.Normals, i2) : faceNormal;
                if (n0.LengthSquared() < 1e-12f) n0 = faceNormal;
                if (n1.LengthSquared() < 1e-12f) n1 = faceNormal;
                if (n2.LengthSquared() < 1e-12f) n2 = faceNormal;

                Vector2 uv0 = hasUvs ? new Vector2(prim.Uvs[i0 * 2], prim.Uvs[i0 * 2 + 1]) : Vector2.Zero;
                Vector2 uv1 = hasUvs ? new Vector2(prim.Uvs[i1 * 2], prim.Uvs[i1 * 2 + 1]) : Vector2.Zero;
                Vector2 uv2 = hasUvs ? new Vector2(prim.Uvs[i2 * 2], prim.Uvs[i2 * 2 + 1]) : Vector2.Zero;

                var a = new Vertex(p0, n0, uv0);
                var b = new Vertex(p1, n1, uv1);
                var c = new Vertex(p2, n2, uv2);

                bounds.Add(p0); bounds.Add(p1); bounds.Add(p2);
                float xzArea = MathF.Abs((p1.X - p0.X) * (p2.Z - p0.Z) - (p2.X - p0.X) * (p1.Z - p0.Z)) * 0.5f;
                if (xzArea > 1e-7f)
                {
                    float cx = (p0.X + p1.X + p2.X) / 3f;
                    float cz = (p0.Z + p1.Z + p2.Z) / 3f;
                    focusWeightedX += cx * xzArea;
                    focusWeightedZ += cz * xzArea;
                    focusArea += xzArea;
                }

                float triMinX = MathF.Min(p0.X, MathF.Min(p1.X, p2.X));
                float triMaxX = MathF.Max(p0.X, MathF.Max(p1.X, p2.X));
                float triMinZ = MathF.Min(p0.Z, MathF.Min(p1.Z, p2.Z));
                float triMaxZ = MathF.Max(p0.Z, MathF.Max(p1.Z, p2.Z));
                int cx0 = (int)MathF.Floor(triMinX / cellSize);
                int cx1 = (int)MathF.Floor(triMaxX / cellSize);
                int cz0 = (int)MathF.Floor(triMinZ / cellSize);
                int cz1 = (int)MathF.Floor(triMaxZ / cellSize);
                bool flatXZ = (triMaxX - triMinX) < 1e-5f && (triMaxZ - triMinZ) < 1e-5f;
                if (flatXZ)
                {
                    // Vertical wall: put the whole triangle in the cell of its centroid.
                    cx0 = cx1 = (int)MathF.Floor((p0.X + p1.X + p2.X) / 3f / cellSize);
                    cz0 = cz1 = (int)MathF.Floor((p0.Z + p1.Z + p2.Z) / 3f / cellSize);
                }
                // Guard against extreme geometry generating thousands of cells.
                if ((long)(cx1 - cx0 + 1) * (cz1 - cz0 + 1) > 4096)
                {
                    cx0 = cx1 = (int)MathF.Floor((p0.X + p1.X + p2.X) / 3f / cellSize);
                    cz0 = cz1 = (int)MathF.Floor((p0.Z + p1.Z + p2.Z) / 3f / cellSize);
                }

                for (int cz = cz0; cz <= cz1; cz++)
                {
                    for (int cx = cx0; cx <= cx1; cx++)
                    {
                        if (!cells.TryGetValue((cx, cz), out CellBuilder? cell))
                        {
                            cell = new CellBuilder
                            {
                                X = cx,
                                Z = cz,
                                MinX = cx * cellSize,
                                MaxX = (cx + 1) * cellSize,
                                MinZ = cz * cellSize,
                                MaxZ = (cz + 1) * cellSize,
                            };
                            cells[(cx, cz)] = cell;
                        }
                        if (!cell.Surfaces.TryGetValue(materialId, out SurfaceBuilder? surface))
                        {
                            surface = new SurfaceBuilder(materialId);
                            cell.Surfaces[materialId] = surface;
                        }
                        if (cx0 == cx1 && cz0 == cz1)
                            surface.AddTriangle(a, b, c);
                        else
                            GeometryUtil.AddClippedTriangle(surface, a, b, c, cell.MinX, cell.MaxX, cell.MinZ, cell.MaxZ);
                    }
                }
            }
        }

        if (cells.Count == 0) throw new InvalidDataException("Zone conversion produced no cells.");

        Directory.CreateDirectory(Path.Combine(zoneDir, "cells"));
        var meta = new ZoneCacheMeta
        {
            ZoneCode = zoneCode,
            ZoneName = zone.Name,
            ZoneEra = zone.Era,
            ConvertedUtc = DateTime.UtcNow.ToString("o"),
            UnitScale = unitScale,
            LeftOut = content.LeftOut.Select(o => new LeftOutMeta { Model = o.Model, X = o.Place.X, Y = o.Place.Y, Z = o.Place.Z }).ToList(),
            CellSize = cellSize,
            Bounds = new BoundsDto
            {
                MinX = bounds.MinX, MinY = bounds.MinY, MinZ = bounds.MinZ,
                MaxX = bounds.MaxX, MaxY = bounds.MaxY, MaxZ = bounds.MaxZ,
            },
            Materials = materials.Materials,
        };

        var allTier0 = new List<MeshSurfaceData>();
        var stats = meta.Stats;
        stats.SourceTriangles = sourceTriangles;

        float lod1StartStep = MathF.Max(1.5f, cellSize / 24f);
        float lod2StartStep = MathF.Max(cellSize / 10f, lod1StartStep * 1.6f);

        foreach (var pair in cells)
        {
            CellBuilder cell = pair.Value;
            var tier0 = new List<MeshSurfaceData>();
            foreach (var sp in cell.Surfaces.OrderBy(k => k.Key))
            {
                MeshSurfaceData data = sp.Value.ToData();
                if (data.TriangleCount > 0) { tier0.Add(data); allTier0.Add(data); }
            }
            if (tier0.Count == 0) continue;

            // Foliage/alpha-tested and blended surfaces (leaves, branches, cutout cards, glows) are never
            // decimated: collapsing leaf cards lets distant canopies change shape between LOD tiers and
            // shimmer/flicker. They stay at tier-0 geometry in every tier; opaque geometry is decimated.
            var keepInLod = new HashSet<int>();
            foreach (MaterialMeta m in materials.Materials)
                if (m.AlphaMode != MaterialAlphaModes.Opaque) keepInLod.Add(m.Id);

            // Open mesh edges (zone rim and outside wall) are not shared with a neighboring cell.
            // Pin their vertices too so far tiers keep the tier-0 outline and cannot open holes there.
            HashSet<(long X, long Y, long Z)> preserved = GeometryUtil.OpenBoundaryVertices(tier0);

            var lods = new List<MeshLodData> { new() { Tier = 0, Surfaces = tier0 } };
            (List<MeshSurfaceData>? surfaces, float usedStep) lod1 = BuildLod(tier0, lod1StartStep, targetRatio: 0.62f, acceptRatio: 0.86f, keepInLod, cell, preserved);
            List<MeshSurfaceData>? prev = tier0;
            if (lod1.surfaces != null)
            {
                lods.Add(new MeshLodData { Tier = 1, Surfaces = lod1.surfaces });
                prev = lod1.surfaces;
            }
            float lod2Start = lod1.surfaces != null ? MathF.Max(lod2StartStep, lod1.usedStep * 1.5f) : lod2StartStep;
            var lod2 = BuildLod(prev, lod2Start, targetRatio: 0.36f, acceptRatio: 0.76f, keepInLod, cell, preserved);
            if (lod2.surfaces != null) lods.Add(new MeshLodData { Tier = 2, Surfaces = lod2.surfaces });
            else
            {
                // If tier 1 was skipped, allow tier 2 to be built directly from tier 0.
                if (lod1.surfaces == null)
                {
                    lod2 = BuildLod(tier0, lod2Start, targetRatio: 0.36f, acceptRatio: 0.76f, keepInLod, cell, preserved);
                    if (lod2.surfaces != null) lods.Add(new MeshLodData { Tier = 2, Surfaces = lod2.surfaces });
                }
            }

            BoundsTracker cellBounds = new();
            foreach (var s in tier0)
                for (int i = 0; i + 2 < s.Positions.Length; i += 3)
                    cellBounds.Add(new Vector3(s.Positions[i], s.Positions[i + 1], s.Positions[i + 2]));

            string relFile = $"cells/cell_{cell.X}_{cell.Z}.bin";
            string fullFile = Path.Combine(zoneDir, relFile.Replace('/', Path.DirectorySeparatorChar));
            using (var fs = File.Create(fullFile))
                ZoneBinary.WriteCell(fs, lods);

            var cellMeta = new CellMeta
            {
                X = cell.X,
                Z = cell.Z,
                File = relFile,
                Bounds = cellBounds.ToDto(),
            };
            foreach (var lod in lods)
            {
                int tris = lod.TriangleCount;
                int verts = 0;
                foreach (var s in lod.Surfaces) verts += s.VertexCount;
                cellMeta.Lods.Add(new LodMeta { Tier = lod.Tier, Triangles = tris, Vertices = verts, Surfaces = lod.Surfaces.Count });
                if (lod.Tier == 0) stats.Tier0Triangles += tris;
                else if (lod.Tier == 1) stats.Tier1Triangles += tris;
                else stats.Tier2Triangles += tris;
            }
            meta.Cells.Add(cellMeta);
        }

        stats.Cells = meta.Cells.Count;
        stats.MaterialCount = meta.Materials.Count;
        log($"  zone: {sourceTriangles:N0} source triangles -> {stats.Cells} cells, " +
            $"LOD triangles {stats.Tier0Triangles:N0} / {stats.Tier1Triangles:N0} / {stats.Tier2Triangles:N0} (tiers 0/1/2)");
        int opaqueMats = 0, cutoutMats = 0, blendMats = 0, missingTexMats = 0;
        foreach (MaterialMeta m in meta.Materials)
        {
            if (m.AlphaMode == MaterialAlphaModes.Cutout) cutoutMats++;
            else if (m.AlphaMode == MaterialAlphaModes.Blend) blendMats++;
            else opaqueMats++;
            if (string.IsNullOrWhiteSpace(m.TextureFile)) missingTexMats++;
        }
        log($"  zone bounds: {meta.Bounds.MaxX - meta.Bounds.MinX:0} x {meta.Bounds.MaxZ - meta.Bounds.MinZ:0} m, " +
            $"height {meta.Bounds.MaxY - meta.Bounds.MinY:0} m; materials {meta.Materials.Count} " +
            $"(opaque {opaqueMats}, cutout {cutoutMats}, blend {blendMats}, no-texture {missingTexMats})");

        float focusX = bounds.MinX + (bounds.MaxX - bounds.MinX) * 0.5f;
        float focusZ = bounds.MinZ + (bounds.MaxZ - bounds.MinZ) * 0.5f;
        if (focusArea > 1e-4)
        {
            focusX = (float)(focusWeightedX / focusArea);
            focusZ = (float)(focusWeightedZ / focusArea);
        }
        MapFileData map = BuildMap(allTier0, meta.Bounds, ref focusX, ref focusZ);
        meta.Map = new MapMeta
        {
            File = "map.bin",
            Width = map.Width,
            Height = map.Height,
            MinX = map.MinX,
            MinZ = map.MinZ,
            MaxX = map.MaxX,
            MaxZ = map.MaxZ,
            MinHeight = map.MinHeight,
            MaxHeight = map.MaxHeight,
        };
        using (var fs = File.Create(Path.Combine(zoneDir, "map.bin")))
            ZoneBinary.WriteMap(fs, map);
        float focusY = map.SampleHeight(focusX, focusZ, float.NaN);
        if (float.IsNaN(focusY)) focusY = (map.MinHeight + map.MaxHeight) * 0.5f;
        meta.Focus = new FocusDto { X = focusX, Y = focusY, Z = focusZ };
        stats.MinimapWidth = map.Width;
        stats.MinimapHeight = map.Height;

        if (!fromObj)
        {
            collisionTris = FlattenTriangles(allTier0);
            sourceCollisionTris = collisionTris.Length / 9;
        }
        meta.Collision = new CollisionMeta
        {
            File = "collision.bin",
            Triangles = collisionTris.Length / 9,
            FromObj = fromObj,
        };
        using (var fs = File.Create(Path.Combine(zoneDir, "collision.bin")))
            ZoneBinary.WriteCollision(fs, collisionTris);
        stats.SourceCollisionTriangles = sourceCollisionTris;
        stats.CollisionTriangles = meta.Collision.Triangles;
        log($"  collision: {(fromObj ? "OBJ" : "zone tier 0 fallback")} -> {meta.Collision.Triangles:N0} triangles; map {map.Width}x{map.Height}, focus ({focusX:0.0}, {focusY:0.0}, {focusZ:0.0})");

        return new ZoneBakeResult { Meta = meta, Warnings = warnings };
    }

    private static (List<MeshSurfaceData>? surfaces, float usedStep) BuildLod(List<MeshSurfaceData> prev, float startStep,
        float targetRatio, float acceptRatio, HashSet<int> keepSurfaceMaterials, CellBuilder cell,
        HashSet<(long X, long Y, long Z)> preservedVertices)
    {
        int prevTris = 0;
        foreach (var s in prev) prevTris += s.TriangleCount;
        if (prevTris == 0) return (null, startStep);

        float step = startStep;
        List<MeshSurfaceData>? best = null;
        int bestCount = int.MaxValue;
        float bestStep = startStep;
        for (int iter = 0; iter < 7; iter++)
        {
            var candidate = new List<MeshSurfaceData>();
            int count = 0;
            foreach (var s in prev)
            {
                if (keepSurfaceMaterials.Contains(s.MaterialId))
                {
                    candidate.Add(s);
                    count += s.TriangleCount;
                    continue;
                }
                // Pin cell-border and open-edge vertices so this tier stays stitched to its neighbors
                // and keeps the zone rim outline at every tier.
                MeshSurfaceData c = GeometryUtil.ClusterDecimateInCell(s, step, cell.MinX, cell.MaxX, cell.MinZ, cell.MaxZ, preservedVertices);
                if (c.TriangleCount > 0) { candidate.Add(c); count += c.TriangleCount; }
            }
            if (count > 0 && count < bestCount)
            {
                best = candidate;
                bestCount = count;
                bestStep = step;
            }
            if (count == 0 || count <= prevTris * targetRatio) break;
            step *= 1.55f;
        }
        if (best == null || bestCount > prevTris * acceptRatio) return (null, startStep);
        return (best, bestStep);
    }

    private static Vector3 RawPos(float[] positions, int index)
        => new(positions[index * 3], positions[index * 3 + 1], positions[index * 3 + 2]);

    private static Vector3 RawNormal(float[] normals, int index)
    {
        Vector3 n = new(normals[index * 3], normals[index * 3 + 1], normals[index * 3 + 2]);
        return n.LengthSquared() > 1e-20f ? Vector3.Normalize(n) : Vector3.Zero;
    }

    private static float[] FlattenTriangles(List<MeshSurfaceData> surfaces)
    {
        int totalTris = 0;
        foreach (var s in surfaces) totalTris += s.TriangleCount;
        float[] result = new float[totalTris * 9];
        int o = 0;
        foreach (var s in surfaces)
        {
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                for (int k = 0; k < 3; k++)
                {
                    int v = s.Indices[i + k] * 3;
                    result[o++] = s.Positions[v];
                    result[o++] = s.Positions[v + 1];
                    result[o++] = s.Positions[v + 2];
                }
            }
        }
        return result;
    }

    private static MapFileData BuildMap(List<MeshSurfaceData> tier0, BoundsDto bounds, ref float focusX, ref float focusZ)
    {
        float spanX = MathF.Max(bounds.MaxX - bounds.MinX, 1e-3f);
        float spanZ = MathF.Max(bounds.MaxZ - bounds.MinZ, 1e-3f);
        float pixelsPerMeter = Math.Clamp(1024f / MathF.Max(spanX, spanZ), 2f, 64f);
        int width = Math.Clamp((int)MathF.Round(spanX * pixelsPerMeter), 64, 1024);
        int height = Math.Clamp((int)MathF.Round(spanZ * pixelsPerMeter), 64, 1024);
        float minX = bounds.MinX, maxX = bounds.MaxX, minZ = bounds.MinZ, maxZ = bounds.MaxZ;
        float[] heights = new float[width * height];
        Array.Fill(heights, float.NaN);

        foreach (var s in tier0)
        {
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                int i0 = s.Indices[i] * 3, i1 = s.Indices[i + 1] * 3, i2 = s.Indices[i + 2] * 3;
                float x0 = s.Positions[i0], y0 = s.Positions[i0 + 1], z0 = s.Positions[i0 + 2];
                float x1 = s.Positions[i1], y1 = s.Positions[i1 + 1], z1 = s.Positions[i1 + 2];
                float x2 = s.Positions[i2], y2 = s.Positions[i2 + 1], z2 = s.Positions[i2 + 2];

                double ax = (x0 - minX) / spanX * width;
                double ay = (z0 - minZ) / spanZ * height;
                double bx = (x1 - minX) / spanX * width;
                double by = (z1 - minZ) / spanZ * height;
                double cx = (x2 - minX) / spanX * width;
                double cy = (z2 - minZ) / spanZ * height;
                double area = (bx - ax) * (cy - ay) - (cx - ax) * (by - ay);
                if (Math.Abs(area) < 1e-9) continue;

                int px0 = Math.Clamp((int)Math.Floor(Math.Min(ax, Math.Min(bx, cx))), 0, width - 1);
                int px1 = Math.Clamp((int)Math.Ceiling(Math.Max(ax, Math.Max(bx, cx))), 0, width - 1);
                int py0 = Math.Clamp((int)Math.Floor(Math.Min(ay, Math.Min(by, cy))), 0, height - 1);
                int py1 = Math.Clamp((int)Math.Ceiling(Math.Max(ay, Math.Max(by, cy))), 0, height - 1);
                double invArea = 1.0 / area;

                for (int py = py0; py <= py1; py++)
                {
                    double sy = py + 0.5;
                    for (int px = px0; px <= px1; px++)
                    {
                        double sx = px + 0.5;
                        double w0 = ((bx - sx) * (cy - sy) - (cx - sx) * (by - sy)) * invArea;
                        double w1 = ((cx - sx) * (ay - sy) - (ax - sx) * (cy - sy)) * invArea;
                        double w2 = 1.0 - w0 - w1;
                        const double eps = -1e-5;
                        if (w0 < eps || w1 < eps || w2 < eps) continue;
                        float h = (float)(w0 * y0 + w1 * y1 + w2 * y2);
                        int idx = py * width + px;
                        if (float.IsNaN(heights[idx]) || h > heights[idx]) heights[idx] = h;
                    }
                }
            }
        }

        float minH = float.MaxValue, maxH = float.MinValue;
        foreach (float h in heights)
        {
            if (float.IsNaN(h)) continue;
            if (h < minH) minH = h;
            if (h > maxH) maxH = h;
        }
        if (minH == float.MaxValue) { minH = bounds.MinY; maxH = bounds.MaxY; }
        if (maxH - minH < 1e-4f) maxH = minH + 1e-4f;

        // Shaded relief map. Camera/north convention: +X right, +Z down.
        byte[] rgba = new byte[width * height * 4];
        float cellX = spanX / width, cellZ = spanZ / height;
        Vector3 light = Vector3.Normalize(new Vector3(-0.45f, 0.78f, -0.38f));
        for (int py = 0; py < height; py++)
        {
            for (int px = 0; px < width; px++)
            {
                int idx = py * width + px;
                int o = idx * 4;
                float h = heights[idx];
                if (float.IsNaN(h))
                {
                    rgba[o] = 14; rgba[o + 1] = 20; rgba[o + 2] = 28; rgba[o + 3] = 255;
                    continue;
                }
                float hl = px > 0 && !float.IsNaN(heights[idx - 1]) ? heights[idx - 1] : h;
                float hr = px + 1 < width && !float.IsNaN(heights[idx + 1]) ? heights[idx + 1] : h;
                float hu = py > 0 && !float.IsNaN(heights[idx - width]) ? heights[idx - width] : h;
                float hd = py + 1 < height && !float.IsNaN(heights[idx + width]) ? heights[idx + width] : h;
                float dx = (hr - hl) / (2f * cellX);
                float dz = (hd - hu) / (2f * cellZ);
                Vector3 n = Vector3.Normalize(new Vector3(-dx, 1f, -dz));
                float lambert = Math.Clamp(Vector3.Dot(n, light), 0f, 1f);
                float shade = 0.52f + 0.55f * lambert;
                float t = Math.Clamp((h - minH) / (maxH - minH), 0f, 1f);
                float r, g, b;
                if (t < 0.55f)
                {
                    float k = t / 0.55f;
                    r = Lerp(62f, 112f, k); g = Lerp(88f, 112f, k); b = Lerp(52f, 78f, k);
                }
                else
                {
                    float k = (t - 0.55f) / 0.45f;
                    r = Lerp(112f, 168f, k); g = Lerp(112f, 158f, k); b = Lerp(78f, 138f, k);
                }
                // Subtle contour lines make height steps easier to read on the world map.
                float contour = MathF.Abs((h - minH) / (maxH - minH) * 12f % 1f - 0.5f);
                if (contour < 0.045f && maxH - minH > 0.5f) shade *= 0.86f;
                rgba[o] = (byte)Math.Clamp(r * shade, 0, 255);
                rgba[o + 1] = (byte)Math.Clamp(g * shade, 0, 255);
                rgba[o + 2] = (byte)Math.Clamp(b * shade, 0, 255);
                rgba[o + 3] = 255;
            }
        }

        // Snap the camp focus to valid map geometry so mobs and the camera start on solid ground.
        int fx = Math.Clamp((int)((focusX - minX) / spanX * width), 0, width - 1);
        int fz = Math.Clamp((int)((focusZ - minZ) / spanZ * height), 0, height - 1);
        if (float.IsNaN(heights[fz * width + fx]))
        {
            int bestX = -1, bestZ = -1;
            long bestDist = long.MaxValue;
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    if (float.IsNaN(heights[py * width + px])) continue;
                    long d = (long)(px - fx) * (px - fx) + (long)(py - fz) * (py - fz);
                    if (d < bestDist) { bestDist = d; bestX = px; bestZ = py; }
                }
            }
            if (bestX >= 0)
            {
                fx = bestX; fz = bestZ;
                focusX = minX + (fx + 0.5f) / width * spanX;
                focusZ = minZ + (fz + 0.5f) / height * spanZ;
            }
        }

        return new MapFileData
        {
            Width = width,
            Height = height,
            MinX = minX, MinZ = minZ, MaxX = maxX, MaxZ = maxZ,
            MinHeight = minH, MaxHeight = maxH,
            Heights = heights,
            Rgba = rgba,
        };
    }

    private static float Lerp(float a, float b, float t) => a + (b - a) * t;

    private sealed class BoundsTracker
    {
        public float MinX = float.MaxValue, MinY = float.MaxValue, MinZ = float.MaxValue;
        public float MaxX = float.MinValue, MaxY = float.MinValue, MaxZ = float.MinValue;
        public void Add(Vector3 p)
        {
            if (p.X < MinX) MinX = p.X;
            if (p.Y < MinY) MinY = p.Y;
            if (p.Z < MinZ) MinZ = p.Z;
            if (p.X > MaxX) MaxX = p.X;
            if (p.Y > MaxY) MaxY = p.Y;
            if (p.Z > MaxZ) MaxZ = p.Z;
        }
        public BoundsDto ToDto() => MinX == float.MaxValue
            ? new BoundsDto()
            : new BoundsDto { MinX = MinX, MinY = MinY, MinZ = MinZ, MaxX = MaxX, MaxY = MaxY, MaxZ = MaxZ };
    }
}
