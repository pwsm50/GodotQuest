namespace CampCheck.Shared;

/// <summary>Version and file names shared by the offline converter and the Godot runtime.</summary>
public static class CacheFormat
{
    // 3: LOD tiers pin shared cell borders and open mesh edges (zone rim and outside walls) at tier-0 positions.
    // 4: objects that the first extraction placed twice are left out (DoubledObjects.cs).
    public const int Version = 4;
    public const string ZoneMetaFileName = "zone.json";
    public const string LastZoneFileName = "last_zone.txt";
    public const string BenchmarkFileName = "benchmark.json";
    public const string CellMagic = "CCZ1";
    public const string MobFarMagic = "CCB1";
    public const string CollisionMagic = "CCC1";
    public const string MapMagic = "CCP1";
}

public static class MaterialAlphaModes
{
    public const int Opaque = 0;
    public const int Cutout = 1;
    public const int Blend = 2;
}

public sealed class BoundsDto
{
    public float MinX { get; set; }
    public float MinY { get; set; }
    public float MinZ { get; set; }
    public float MaxX { get; set; }
    public float MaxY { get; set; }
    public float MaxZ { get; set; }
}

public sealed class FocusDto
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
}

public sealed class MaterialMeta
{
    public int Id { get; set; }
    public string Key { get; set; } = "";
    public string Name { get; set; } = "";
    /// <summary>Raw RGBA8 file relative to the zone cache folder. Null means use OriginalTexturePath.</summary>
    public string? TextureFile { get; set; }
    public string? OriginalTexturePath { get; set; }
    public int TexWidth { get; set; }
    public int TexHeight { get; set; }
    /// <summary>0 opaque, 1 alpha cutout, 2 blended. See MaterialAlphaModes.</summary>
    public int AlphaMode { get; set; }
    public bool DoubleSided { get; set; }
    public float[] BaseColorFactor { get; set; } = { 1f, 1f, 1f, 1f };
}

public sealed class LodMeta
{
    public int Tier { get; set; }
    public int Triangles { get; set; }
    public int Vertices { get; set; }
    public int Surfaces { get; set; }
}

public sealed class CellMeta
{
    public int X { get; set; }
    public int Z { get; set; }
    public string File { get; set; } = "";
    public BoundsDto Bounds { get; set; } = new();
    public List<LodMeta> Lods { get; set; } = new();
}

public sealed class MapMeta
{
    public string File { get; set; } = "map.bin";
    public int Width { get; set; }
    public int Height { get; set; }
    public float MinX { get; set; }
    public float MinZ { get; set; }
    public float MaxX { get; set; }
    public float MaxZ { get; set; }
    public float MinHeight { get; set; }
    public float MaxHeight { get; set; }
}

public sealed class CollisionMeta
{
    public string File { get; set; } = "collision.bin";
    public int Triangles { get; set; }
    public bool FromObj { get; set; }
}

public sealed class MobMeta
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    /// <summary>Source .gltf/.glb path relative to the EQ assets root, if it lives inside it.</summary>
    public string SourceRelFile { get; set; } = "";
    public string SourceFullFile { get; set; } = "";
    public long SourceSize { get; set; }
    public long SourceMtimeUtcTicks { get; set; }
    public float MinYSourceUnits { get; set; }
    public float MaxYSourceUnits { get; set; }
    public float HeightMeters { get; set; }
    public string FarFile { get; set; } = "mob_far.bin";
    public int FarSourceTriangles { get; set; }
    public int FarTriangles { get; set; }
    public int FarVertices { get; set; }
    public int FarSurfaces { get; set; }
    public List<string> Animations { get; set; } = new();
    public List<MaterialMeta> Materials { get; set; } = new();
}

public sealed class BakeStatsMeta
{
    public int SourceTriangles { get; set; }
    public int Tier0Triangles { get; set; }
    public int Tier1Triangles { get; set; }
    public int Tier2Triangles { get; set; }
    public int Cells { get; set; }
    public int MaterialCount { get; set; }
    public int TexturesDecoded { get; set; }
    public int TexturesReused { get; set; }
    public int TexturesFallback { get; set; }
    public int SourceCollisionTriangles { get; set; }
    public int CollisionTriangles { get; set; }
    public int MinimapWidth { get; set; }
    public int MinimapHeight { get; set; }
    public long BakeMs { get; set; }
}

public sealed class LeftOutMeta
{
    public string Model { get; set; } = "";
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
}

public sealed class ZoneCacheMeta
{
    public int FormatVersion { get; set; } = CacheFormat.Version;
    /// <summary>How the ground was rounded, 0 when it was not. See OutdoorZones.</summary>
    public int GroundVersion { get; set; }
    /// <summary>See RestoredZones.</summary>
    public int ObjectsVersion { get; set; }
    public string ZoneCode { get; set; } = "";
    public string ZoneName { get; set; } = "";
    public string ZoneEra { get; set; } = "";
    public string ConvertedUtc { get; set; } = "";
    /// <summary>Objects of the zone's glTF that were left out, by model and place. Whoever reads the glTF again must skip them.</summary>
    public List<LeftOutMeta> LeftOut { get; set; } = new();
    public string SourceStamp { get; set; } = "";
    public float UnitScale { get; set; } = 0.3f;
    public float CellSize { get; set; } = 64f;
    public BoundsDto Bounds { get; set; } = new();
    public FocusDto Focus { get; set; } = new();
    public List<MaterialMeta> Materials { get; set; } = new();
    public List<CellMeta> Cells { get; set; } = new();
    public MapMeta Map { get; set; } = new();
    public CollisionMeta Collision { get; set; } = new();
    public MobMeta Mob { get; set; } = new();
    public BakeStatsMeta Stats { get; set; } = new();
}
