using Godot;

namespace CampCheck.World;

/// <summary>A square of the zone as one mesh, with one surface for each material.</summary>
/// <param name="Solid">False for what light passes through, such as water. It casts no shadow.</param>
internal sealed record ZoneBlock(int X, int Z, ArrayMesh Mesh, int Triangles, bool Solid);

/// <summary>
/// Draws the zone. A whole EverQuest zone has fewer triangles than one modern character, but thousands of small pieces,
/// and each piece costs the processor a draw call. So the zone is drawn in full detail at any distance, in large blocks.
/// </summary>
public partial class ZoneRenderer : Node3D
{
    /// <summary>The side of a block. Smaller ones hide more behind the camera, but make more draw calls.</summary>
    internal const float BlockMeters = 512f;

    public int BlockCount { get; private set; }
    public int DrawCount { get; private set; }
    public int Triangles { get; private set; }
    /// <summary>How many of the triangles close a floor that EverQuest left open from below.</summary>
    public int Undersides { get; private set; }

    internal void Build(List<ZoneBlock> blocks, int undersides)
    {
        Undersides = undersides;
        Name = "Zone";
        foreach (var block in blocks)
        {
            AddChild(new MeshInstance3D
            {
                Name = $"Block_{block.X}_{block.Z}_{(block.Solid ? "solid" : "clear")}",
                Mesh = block.Mesh,
                CastShadow = block.Solid ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off,
            });
            BlockCount++;
            DrawCount += block.Mesh.GetSurfaceCount();
            Triangles += block.Triangles;
        }
    }
}
