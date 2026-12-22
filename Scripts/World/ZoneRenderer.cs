using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Turns baked cell/LOD meshes into MeshInstance3D nodes with visibility ranges. No vertex work happens
/// per frame; the zone is static GPU geometry. Material slots are already bound on each ArrayMesh.
/// </summary>
public partial class ZoneRenderer : Node3D
{
    public int CellCount { get; private set; }
    public int LodNodeCount { get; private set; }
    public int TotalTier0Triangles { get; private set; }
    public int[] TierNodeCounts { get; } = new int[3];
    public int VisibleRangeTiers { get; private set; } = 3;
    public int OversizedCellCount { get; private set; }

    public void Build(List<CellRenderData> cells, float lod1Start, float lod2Start, float farClip, float cellSize = 64f)
    {
        Name = "Zone";
        CellCount = cells.Count;
        foreach (CellRenderData cell in cells)
        {
            var lods = cell.Lods.OrderBy(l => l.Tier).ToList();
            if (lods.Count == 0) continue;

            // Godot checks visibility_range against the mesh AABB center. A cell that also holds giant
            // geometry (sky boxes, outside-wall backdrop triangles, or a triangle too large to clip into
            // cells) gets an AABB center far above or away from its real ground, so every tier can be
            // hidden at once while the player stands in it. Draw such cells as one always-visible
            // tier-0 mesh instead.
            if (IsOversizedCell(cell.Meta, cellSize, lod1Start))
            {
                OversizedCellCount++;
                LodRenderData oversized = lods.FirstOrDefault(l => l.Tier == 0) ?? lods[0];
                AddLodNode(cell, oversized, 0f, 0f, castShadow: true);
                continue;
            }

            for (int i = 0; i < lods.Count; i++)
            {
                LodRenderData lod = lods[i];
                float begin = TierStart(lod.Tier, lod1Start, lod2Start);
                float end = i + 1 < lods.Count
                    ? TierStart(lods[i + 1].Tier, lod1Start, lod2Start)
                    : farClip;
                if (end <= begin) end = farClip;
                AddLodNode(cell, lod, begin, end, castShadow: lod.Tier <= 1);
            }
        }
    }

    /// <summary>
    /// True when tier-0 bounds leave the cell's 64 m XZ box (a huge triangle placed whole by the bake
    /// guard) or span more than twice the tier-0 range vertically. Those cells cannot use AABB-center
    /// visibility ranges safely.
    /// </summary>
    public static bool IsOversizedCell(CellMeta cell, float cellSize, float lod1Start)
    {
        BoundsDto b = cell.Bounds;
        float minX = cell.X * cellSize, maxX = minX + cellSize;
        float minZ = cell.Z * cellSize, maxZ = minZ + cellSize;
        const float Slack = 0.25f;
        if (b.MinX < minX - Slack || b.MaxX > maxX + Slack || b.MinZ < minZ - Slack || b.MaxZ > maxZ + Slack)
            return true;
        return b.MaxY - b.MinY > lod1Start * 2f;
    }

    private void AddLodNode(CellRenderData cell, LodRenderData lod, float begin, float end, bool castShadow)
    {
        var node = new MeshInstance3D
        {
            Name = $"Cell_{cell.Meta.X}_{cell.Meta.Z}_T{lod.Tier}",
            Mesh = lod.Mesh,
            VisibilityRangeBegin = begin,
            VisibilityRangeEnd = end,
            VisibilityRangeBeginMargin = 0f,
            VisibilityRangeEndMargin = 0f,
            CastShadow = castShadow ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off,
            ExtraCullMargin = 2f,
        };
        AddChild(node);
        LodNodeCount++;
        if (lod.Tier >= 0 && lod.Tier < TierNodeCounts.Length) TierNodeCounts[lod.Tier]++;
        if (lod.Tier == 0) TotalTier0Triangles += lod.Triangles;
    }

    public static float TierStart(int tier, float lod1Start, float lod2Start)
    {
        return tier <= 0 ? 0f : tier == 1 ? lod1Start : lod2Start;
    }
}
