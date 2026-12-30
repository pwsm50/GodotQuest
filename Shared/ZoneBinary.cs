using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;

namespace CampCheck.Shared;

public sealed class MeshSurfaceData
{
    public int MaterialId { get; set; }
    /// <summary>XYZ floats, length = VertexCount * 3. Same layout as Godot Vector3.</summary>
    public float[] Positions { get; set; } = Array.Empty<float>();
    /// <summary>XYZ floats, length = VertexCount * 3. Same layout as Godot Vector3.</summary>
    public float[] Normals { get; set; } = Array.Empty<float>();
    /// <summary>UV floats, length = VertexCount * 2. Same layout as Godot Vector2.</summary>
    public float[] Uvs { get; set; } = Array.Empty<float>();
    public int[] Indices { get; set; } = Array.Empty<int>();
    /// <summary>How far each corner gives way to the wind, two floats, or empty for what stands still. Never stored.</summary>
    public float[] Sway { get; set; } = Array.Empty<float>();
    /// <summary>What the ice shader needs to know at each corner of a crystal, four floats, or empty for all else. Never stored.</summary>
    public float[] Ice { get; set; } = Array.Empty<float>();
    public int VertexCount => Positions.Length / 3;
    public int TriangleCount => Indices.Length / 3;
}

public sealed class MeshLodData
{
    public int Tier { get; set; }
    public List<MeshSurfaceData> Surfaces { get; set; } = new();
    public int TriangleCount
    {
        get
        {
            int n = 0;
            foreach (var s in Surfaces) n += s.TriangleCount;
            return n;
        }
    }
}

public sealed class CellFileData
{
    public List<MeshLodData> Lods { get; set; } = new();
}

/// <summary>Compact little-endian binary formats used by the local zone cache.</summary>
public static class ZoneBinary
{
    public static void WriteCell(Stream stream, IReadOnlyList<MeshLodData> lods)
    {
        WriteMagic(stream, CacheFormat.CellMagic);
        WriteInt(stream, lods.Count);
        foreach (var lod in lods)
        {
            WriteInt(stream, lod.Tier);
            WriteSurfaces(stream, lod.Surfaces);
        }
    }

    public static CellFileData ReadCell(byte[] data)
    {
        int offset = 0;
        ReadMagic(data, ref offset, CacheFormat.CellMagic);
        int lodCount = ReadInt(data, ref offset);
        var cell = new CellFileData();
        for (int i = 0; i < lodCount; i++)
        {
            var lod = new MeshLodData { Tier = ReadInt(data, ref offset) };
            lod.Surfaces = ReadSurfaces(data, ref offset);
            cell.Lods.Add(lod);
        }
        return cell;
    }

    public static void WriteMobFar(Stream stream, IReadOnlyList<MeshSurfaceData> surfaces)
    {
        WriteMagic(stream, CacheFormat.MobFarMagic);
        WriteSurfaces(stream, surfaces);
    }

    public static List<MeshSurfaceData> ReadMobFar(byte[] data)
    {
        int offset = 0;
        ReadMagic(data, ref offset, CacheFormat.MobFarMagic);
        return ReadSurfaces(data, ref offset);
    }

    public static void WriteCollision(Stream stream, float[] trianglePositions)
    {
        if (trianglePositions.Length % 9 != 0)
            throw new ArgumentException("Collision data must contain 9 floats per triangle.", nameof(trianglePositions));
        WriteMagic(stream, CacheFormat.CollisionMagic);
        WriteInt(stream, trianglePositions.Length / 9);
        WriteFloats(stream, trianglePositions);
    }

    public static float[] ReadCollision(byte[] data)
    {
        int offset = 0;
        ReadMagic(data, ref offset, CacheFormat.CollisionMagic);
        int count = ReadInt(data, ref offset);
        return ReadFloats(data, ref offset, count * 9);
    }

    public static void WriteMap(Stream stream, MapFileData map)
    {
        WriteMagic(stream, CacheFormat.MapMagic);
        WriteInt(stream, map.Width);
        WriteInt(stream, map.Height);
        WriteFloat(stream, map.MinX);
        WriteFloat(stream, map.MinZ);
        WriteFloat(stream, map.MaxX);
        WriteFloat(stream, map.MaxZ);
        WriteFloat(stream, map.MinHeight);
        WriteFloat(stream, map.MaxHeight);
        WriteFloats(stream, map.Heights);
        stream.Write(map.Rgba, 0, map.Rgba.Length);
    }

    public static MapFileData ReadMap(byte[] data)
    {
        int offset = 0;
        ReadMagic(data, ref offset, CacheFormat.MapMagic);
        var map = new MapFileData
        {
            Width = ReadInt(data, ref offset),
            Height = ReadInt(data, ref offset),
            MinX = ReadFloat(data, ref offset),
            MinZ = ReadFloat(data, ref offset),
            MaxX = ReadFloat(data, ref offset),
            MaxZ = ReadFloat(data, ref offset),
            MinHeight = ReadFloat(data, ref offset),
            MaxHeight = ReadFloat(data, ref offset),
        };
        map.Heights = ReadFloats(data, ref offset, map.Width * map.Height);
        int rgbaLen = map.Width * map.Height * 4;
        if (offset + rgbaLen > data.Length)
            throw new InvalidDataException("Map file is shorter than its header declares.");
        // The shaded picture after the heights is left out: nobody looks at it, and a server would keep 4 MB of it for every zone.
        return map;
    }

    private static void WriteSurfaces(Stream stream, IReadOnlyList<MeshSurfaceData> surfaces)
    {
        WriteInt(stream, surfaces.Count);
        foreach (var s in surfaces)
        {
            int vc = s.VertexCount;
            if (s.Normals.Length != vc * 3 || s.Uvs.Length != vc * 2 || s.Indices.Length % 3 != 0)
                throw new InvalidDataException("Surface arrays are not consistent.");
            WriteInt(stream, s.MaterialId);
            WriteInt(stream, vc);
            WriteInt(stream, s.Indices.Length);
            WriteFloats(stream, s.Positions);
            WriteFloats(stream, s.Normals);
            WriteFloats(stream, s.Uvs);
            WriteInts(stream, s.Indices);
        }
    }

    private static List<MeshSurfaceData> ReadSurfaces(byte[] data, ref int offset)
    {
        int count = ReadInt(data, ref offset);
        if (count < 0 || count > 1_000_000) throw new InvalidDataException("Bad surface count.");
        var surfaces = new List<MeshSurfaceData>(count);
        for (int i = 0; i < count; i++)
        {
            var s = new MeshSurfaceData
            {
                MaterialId = ReadInt(data, ref offset),
            };
            int vc = ReadInt(data, ref offset);
            int ic = ReadInt(data, ref offset);
            if (vc < 0 || ic < 0 || ic % 3 != 0) throw new InvalidDataException("Bad surface sizes.");
            s.Positions = ReadFloats(data, ref offset, vc * 3);
            s.Normals = ReadFloats(data, ref offset, vc * 3);
            s.Uvs = ReadFloats(data, ref offset, vc * 2);
            s.Indices = ReadInts(data, ref offset, ic);
            surfaces.Add(s);
        }
        return surfaces;
    }

    private static void WriteMagic(Stream stream, string magic)
    {
        Span<byte> bytes = stackalloc byte[4];
        Encoding.ASCII.GetBytes(magic, bytes);
        stream.Write(bytes);
    }

    private static void ReadMagic(byte[] data, ref int offset, string expected)
    {
        if (offset + 4 > data.Length) throw new InvalidDataException("File is too short for a magic header.");
        string actual = Encoding.ASCII.GetString(data, offset, 4);
        if (actual != expected)
            throw new InvalidDataException($"Bad magic header: expected {expected}, found {actual}.");
        offset += 4;
    }

    private static void WriteInt(Stream stream, int value)
    {
        Span<byte> b = stackalloc byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(b, value);
        stream.Write(b);
    }

    private static void WriteFloat(Stream stream, float value)
    {
        Span<byte> b = stackalloc byte[4];
        BinaryPrimitives.WriteSingleLittleEndian(b, value);
        stream.Write(b);
    }

    private static int ReadInt(byte[] data, ref int offset)
    {
        if (offset + 4 > data.Length) throw new InvalidDataException("Unexpected end of cache file.");
        int v = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(offset, 4));
        offset += 4;
        return v;
    }

    private static float ReadFloat(byte[] data, ref int offset)
    {
        if (offset + 4 > data.Length) throw new InvalidDataException("Unexpected end of cache file.");
        float v = BinaryPrimitives.ReadSingleLittleEndian(data.AsSpan(offset, 4));
        offset += 4;
        return v;
    }

    private static void WriteFloats(Stream stream, float[] values)
    {
        stream.Write(MemoryMarshal.AsBytes(values.AsSpan()));
    }

    private static void WriteInts(Stream stream, int[] values)
    {
        stream.Write(MemoryMarshal.AsBytes(values.AsSpan()));
    }

    private static float[] ReadFloats(byte[] data, ref int offset, int count)
    {
        long bytes = (long)count * 4;
        if (count < 0 || offset + bytes > data.Length) throw new InvalidDataException("Unexpected end of cache file.");
        var result = new float[count];
        if (count > 0)
            MemoryMarshal.Cast<byte, float>(data.AsSpan(offset, (int)bytes)).CopyTo(result);
        offset += (int)bytes;
        return result;
    }

    private static int[] ReadInts(byte[] data, ref int offset, int count)
    {
        long bytes = (long)count * 4;
        if (count < 0 || offset + bytes > data.Length) throw new InvalidDataException("Unexpected end of cache file.");
        var result = new int[count];
        if (count > 0)
            MemoryMarshal.Cast<byte, int>(data.AsSpan(offset, (int)bytes)).CopyTo(result);
        offset += (int)bytes;
        return result;
    }
}
