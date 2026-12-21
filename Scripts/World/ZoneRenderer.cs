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

    public void Build(List<CellRenderData> cells, float lod1Start, float lod2Start, float farClip)
    {
        Name = "Zone";
        CellCount = cells.Count;
        foreach (CellRenderData cell in cells)
        {
            var lods = cell.Lods.OrderBy(l => l.Tier).ToList();
            for (int i = 0; i < lods.Count; i++)
            {
                LodRenderData lod = lods[i];
                float begin = TierStart(lod.Tier, lod1Start, lod2Start);
                float end = i + 1 < lods.Count
                    ? TierStart(lods[i + 1].Tier, lod1Start, lod2Start)
                    : farClip;
                if (end <= begin) end = farClip;

                var node = new MeshInstance3D
                {
                    Name = $"Cell_{cell.Meta.X}_{cell.Meta.Z}_T{lod.Tier}",
                    Mesh = lod.Mesh,
                    VisibilityRangeBegin = begin,
                    VisibilityRangeEnd = end,
                    VisibilityRangeBeginMargin = 0f,
                    VisibilityRangeEndMargin = 0f,
                    CastShadow = lod.Tier <= 1 ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off,
                    ExtraCullMargin = 2f,
                };
                AddChild(node);
                LodNodeCount++;
                if (lod.Tier >= 0 && lod.Tier < TierNodeCounts.Length) TierNodeCounts[lod.Tier]++;
                if (lod.Tier == 0) TotalTier0Triangles += lod.Triangles;
            }
        }
    }

    public static float TierStart(int tier, float lod1Start, float lod2Start)
    {
        return tier <= 0 ? 0f : tier == 1 ? lod1Start : lod2Start;
    }
}
