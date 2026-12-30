using CampCheck.Shared;
using System.Buffers.Binary;
using System.IO.Compression;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace CampCheck.World;

/// <summary>A run of triangles with one texture. Positions are in EverQuest units, in the model's own space with Z up.</summary>
internal sealed record EqModelPart(string Texture, EqModelBlend Blend, Vector3[] Positions, Vector3[] Normals, Vector2[] Uvs, int[] Triangles, bool[] Solid);

internal enum EqModelBlend { Opaque, Masked, Faint, Half, Strong, Additive, Hidden }

/// <summary>
/// Reads the door, lift and lever models of a zone from the object archives of the player's own EverQuest
/// installations. Nothing is copied. The zone extractor only keeps objects that the zone file itself places, and
/// doors are placed by the server.
/// </summary>
internal sealed class EqObjectModels
{
    private const uint DirectoryCrc = 0x61580AC9;
    private static readonly byte[] Key = [0x95, 0x3A, 0xC5, 0x2A, 0x95, 0x7A, 0x95, 0x6A];

    private readonly Dictionary<string, EqModelPart[]> _models = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Lazy<byte[]>> _files = new(StringComparer.OrdinalIgnoreCase);

    internal IReadOnlyDictionary<string, EqModelPart[]> Models => _models;
    /// <summary>The bitmap of a texture as stored: a BMP or, under the same name, a DDS.</summary>
    internal byte[]? Texture(string name) => _files.GetValueOrDefault(name)?.Value;

    /// <summary>
    /// The EverQuest folders to read from: the one this zone was extracted from, then the others. A zone without a folder of
    /// its own is from the main one. Those inside the folder that the player picked go before others elsewhere.
    /// </summary>
    internal static IReadOnlyList<string> Installations(string assetsRoot, string zone)
    {
        zone = JoinedZones.Like(zone);
        var local = Local(Inside(EqAssetsIndex.ChosenFolder).Concat(Inside(assetsRoot)));
        // An installation that was moved into the chosen folder still has its old place in the list.
        string Place(string source) => local.FirstOrDefault(l => Path.GetFileName(l).Equals(Path.GetFileName(source.Replace('\\', '/').TrimEnd('/')), StringComparison.OrdinalIgnoreCase)) ?? source;
        return [.. Sources(assetsRoot, zone).Select(Place).Concat(local).Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists)];
    }

    /// <summary>The installation that a zone was read from, if it is still there and has the zone. Another one may have built it differently.</summary>
    internal static string? HomeOf(string assetsRoot, string zone)
    {
        static string Name(string folder) => Path.GetFileName(folder.Replace('\\', '/').TrimEnd('/'));
        return Sources(assetsRoot, zone) is [var own, ..]
            ? Installations(assetsRoot, zone).FirstOrDefault(f => Name(f).Equals(Name(own), StringComparison.OrdinalIgnoreCase) && File.Exists(Path.Combine(f, zone + ".s3d"))) : null;
    }

    /// <summary>The folders that the prepared files came from, whether they still exist or not.</summary>
    internal static IReadOnlyList<string> Sources(string assetsRoot, string zone = "")
    {
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(assetsRoot, "manifest.json")));
            string? Source(JsonElement of) => of.TryGetProperty("source", out var path) ? path.GetString() : null;
            var folders = new List<string?>();
            if (manifest.RootElement.TryGetProperty("zones", out var zones))
            {
                if (zones.TryGetProperty(zone, out var own)) folders.Add(Source(own));
                folders.Add(Source(manifest.RootElement));
                folders.AddRange(zones.EnumerateObject().Select(z => Source(z.Value)));
            }
            else folders.Add(Source(manifest.RootElement));
            return [.. folders.OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase)];
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException or InvalidOperationException) { return []; }
    }

    /// <summary>The folders of a choice, which is one folder, or two with a semicolon between them.</summary>
    internal static IReadOnlyList<string> Folders(string? choice)
        => string.IsNullOrWhiteSpace(choice) ? [] : Directory.Exists(choice) ? [choice]
            : [.. choice.Split(';').Select(f => f.Trim().Trim('"')).Where(f => f.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase)];

    /// <summary>The chosen folders themselves and those directly in them.</summary>
    internal static IReadOnlyList<string> Inside(string? choice)
    {
        try { return [.. Folders(choice).Where(Directory.Exists).SelectMany(folder => Directory.GetDirectories(folder).Order(StringComparer.OrdinalIgnoreCase).Prepend(folder))]; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return []; }
    }

    /// <summary>Those that have EverQuest's archives or sounds.</summary>
    internal static IReadOnlyList<string> Local(IEnumerable<string> folders)
        => [.. folders.Distinct(StringComparer.OrdinalIgnoreCase).Where(f => File.Exists(Path.Combine(f, "global_chr.s3d")) || File.Exists(Path.Combine(f, "snd1.pfs")))];

    /// <summary>Where sounds and music are looked for, in this order. The older client has the older sounds, so it goes first.</summary>
    internal static IReadOnlyList<string> SoundFolders(string assetsRoot)
    {
        // Two chosen folders come in any order, and an older client can be called anything.
        var chosen = Local(Inside(EqAssetsIndex.ChosenFolder)).OrderBy(f => !EqSetup.IsOlder(f)).ThenBy(f => f.Contains("Legends", StringComparison.OrdinalIgnoreCase));
        return [.. chosen.Append(@"C:\TAKPv22").Append(Path.Combine(assetsRoot, "music")).Concat(Installations(assetsRoot, ""))
            .Append(@"C:\Users\Public\Daybreak Game Company\Installed Games\EverQuest Legends").Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists)];
    }

    // The two halves of the Plane of Earth share the doors between them, but only the first half has their models.
    private static readonly Dictionary<string, string> Neighbors = new(StringComparer.OrdinalIgnoreCase) { ["poearthb"] = "poeartha" };

    /// <param name="installations">Searched in this order until every model is found.</param>
    /// <param name="wanted">Only these models are built.</param>
    internal static EqObjectModels Load(IReadOnlyList<string> installations, string zone, IReadOnlySet<string> wanted)
    {
        var result = new EqObjectModels();
        // The zone's own archive comes first, so later additions never replace it. A few doors are held items, such as a notice
        // board, or creatures, such as a ship.
        var names = (JoinedZones.Find(zone)?.Parts.Select(p => p.Code) ?? [zone])
            .SelectMany(z => (string[])[$"{z}_obj.s3d", $"{z}_obj2.s3d", $"{z}_2_obj.s3d", $"{z}.s3d", "global_obj.s3d", "gequip.s3d", $"{z}_chr.s3d"]).Distinct().ToList();
        if (Neighbors.TryGetValue(zone, out string? neighbor)) names.Add($"{neighbor}_obj.s3d");
        foreach (string path in installations.SelectMany(i => names.Select(n => Path.Combine(i, n))))
        {
            if (result._models.Count == wanted.Count) break;
            if (!File.Exists(path)) continue;
            foreach (var (file, bytes) in ReadArchive(path))
                if (file.EndsWith(".wld", StringComparison.OrdinalIgnoreCase)) result.ReadModels(bytes.Value, wanted);
                else result._files.TryAdd(file, bytes);
        }
        return result;
    }

    private static List<(string Name, Lazy<byte[]> Bytes)> ReadArchive(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        int U32(int at) => checked((int)BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(at)));
        int start = U32(0), count = U32(start);
        var rows = new List<(uint Crc, int Offset, int Size)>();
        for (int i = 0; i < count; i++)
            rows.Add((BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(start + 4 + i * 12)), U32(start + 8 + i * 12), U32(start + 12 + i * 12)));

        byte[] Unpack(int offset, int size)
        {
            var bytes = new byte[size];
            for (int done = 0; done < size;)
            {
                int packed = U32(offset), plain = U32(offset + 4);
                if (packed <= 0 || plain <= 0 || done + plain > size) throw new InvalidDataException(Path.GetFileName(path));
                using var zip = new ZLibStream(new MemoryStream(data, offset + 8, packed), CompressionMode.Decompress);
                zip.ReadExactly(bytes, done, plain);
                done += plain;
                offset += 8 + packed;
            }
            return bytes;
        }

        var directory = rows.First(r => r.Crc == DirectoryCrc);
        // Names are listed in the order the files are stored.
        var files = rows.Where(r => r.Crc != DirectoryCrc).OrderBy(r => r.Offset).ToArray();
        using var names = new BinaryReader(new MemoryStream(Unpack(directory.Offset, directory.Size)));
        int named = Math.Min(names.ReadInt32(), files.Length);
        var result = new List<(string, Lazy<byte[]>)>();
        for (int i = 0; i < named; i++)
        {
            var (_, offset, size) = files[i];
            result.Add((Encoding.Latin1.GetString(names.ReadBytes(names.ReadInt32())).TrimEnd('\0').ToLowerInvariant(), new Lazy<byte[]>(() => Unpack(offset, size))));
        }
        return result;
    }

    private static string Decode(byte[] bytes)
    {
        for (int i = 0; i < bytes.Length; i++) bytes[i] ^= Key[i % 8];
        return Encoding.Latin1.GetString(bytes);
    }

    private sealed record Mesh(int Materials, Vector3[] Positions, Vector3[] Normals, Vector2[] Uvs, int[] Triangles, bool[] Solid, (int Count, int Material)[] Groups, (int Count, int Bone)[] Pieces);

    private void ReadModels(byte[] wld, IReadOnlySet<string> wanted)
    {
        var file = new BinaryReader(new MemoryStream(wld));
        if (file.ReadInt32() != 0x54503D02) return;
        bool newer = file.ReadInt32() != 0x00015500;
        int count = file.ReadInt32();
        file.ReadInt32();
        file.ReadInt32();
        int hashSize = file.ReadInt32();
        file.ReadInt32();
        string hash = Decode(file.ReadBytes(hashSize));
        var fragments = new (int Type, byte[] Data)[count];
        for (int i = 0; i < count; i++)
        {
            int size = file.ReadInt32(), type = file.ReadInt32();
            fragments[i] = (type, file.ReadBytes(size));
        }

        string Name(int reference) => reference >= 0 ? "" : hash[-reference..hash.IndexOf('\0', -reference)];
        // References to other fragments count from one.
        BinaryReader? Open(int reference, int type)
        {
            if (reference <= 0 || reference > count || fragments[reference - 1].Type != type) return null;
            var reader = new BinaryReader(new MemoryStream(fragments[reference - 1].Data));
            reader.ReadInt32();
            return reader;
        }

        (string Texture, EqModelBlend Blend) Material(int reference)
        {
            if (Open(reference, 0x30) is not { } m) return ("", EqModelBlend.Hidden);
            m.ReadInt32();
            int kind = m.ReadInt32() & 0x7fffffff;
            m.ReadBytes(12);
            string texture = "";
            if (Open(m.ReadInt32(), 0x05) is { } link && Open(link.ReadInt32(), 0x04) is { } info)
            {
                int flags = info.ReadInt32(), bitmaps = info.ReadInt32();
                if ((flags & 8) != 0) info.ReadInt32();
                if (bitmaps > 0 && Open(info.ReadInt32(), 0x03) is { } bitmap)
                {
                    bitmap.ReadInt32();
                    texture = Decode(bitmap.ReadBytes(bitmap.ReadInt16())).TrimEnd('\0').ToLowerInvariant();
                }
            }
            return (texture, texture == "" ? EqModelBlend.Hidden : kind switch
            {
                0 or 0x03 or 0x4B or 0x53 => EqModelBlend.Hidden,
                0x05 => EqModelBlend.Half,
                0x09 => EqModelBlend.Faint,
                0x0A => EqModelBlend.Strong,
                0x0B or 0x17 => EqModelBlend.Additive,
                0x13 or 0x19 => EqModelBlend.Masked,
                _ => EqModelBlend.Opaque,
            });
        }

        Mesh? ReadMesh(int link)
        {
            if (Open(link, 0x2D) is not { } reference || Open(reference.ReadInt32(), 0x36) is not { } r) return null;
            r.ReadInt32();
            int materials = r.ReadInt32();
            r.ReadBytes(12);
            var center = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            r.ReadBytes(40);
            int vertices = r.ReadInt16(), uvs = r.ReadInt16(), normals = r.ReadInt16(), colors = r.ReadInt16(), polygons = r.ReadInt16(),
                pieces = r.ReadInt16(), groups = r.ReadInt16();
            r.ReadInt32();
            float scale = 1f / (1 << r.ReadInt16());
            var mesh = new Mesh(materials, new Vector3[vertices], new Vector3[vertices], new Vector2[vertices], new int[polygons * 3], new bool[polygons],
                new (int, int)[groups], new (int, int)[pieces]);
            for (int i = 0; i < vertices; i++) mesh.Positions[i] = center + new Vector3(r.ReadInt16(), r.ReadInt16(), r.ReadInt16()) * scale;
            for (int i = 0; i < uvs; i++)
            {
                var uv = newer ? new Vector2(r.ReadSingle(), r.ReadSingle()) : new Vector2(r.ReadInt16(), r.ReadInt16()) / 256f;
                if (i < vertices) mesh.Uvs[i] = uv with { Y = -uv.Y };
            }
            for (int i = 0; i < normals; i++)
            {
                var normal = new Vector3(r.ReadSByte(), r.ReadSByte(), r.ReadSByte()) / 127f;
                if (i < vertices) mesh.Normals[i] = normal;
            }
            r.ReadBytes(colors * 4);
            for (int i = 0; i < polygons; i++)
            {
                mesh.Solid[i] = (r.ReadInt16() & 0x10) == 0;
                for (int k = 0; k < 3; k++) mesh.Triangles[i * 3 + k] = r.ReadUInt16();
            }
            for (int i = 0; i < pieces; i++) mesh.Pieces[i] = (r.ReadInt16(), r.ReadInt16());
            for (int i = 0; i < groups; i++) mesh.Groups[i] = (r.ReadUInt16(), r.ReadUInt16());
            return mesh;
        }

        void Add(List<EqModelPart> parts, Mesh mesh, Func<int, Matrix4x4> place)
        {
            if (Open(mesh.Materials, 0x31) is not { } list) return;
            list.ReadInt32();
            var materials = new int[list.ReadInt32()];
            for (int i = 0; i < materials.Length; i++) materials[i] = list.ReadInt32();
            var positions = new Vector3[mesh.Positions.Length];
            var normals = new Vector3[mesh.Positions.Length];
            for (int i = 0; i < positions.Length; i++)
            {
                var at = place(i);
                positions[i] = Vector3.Transform(mesh.Positions[i], at);
                normals[i] = Vector3.TransformNormal(mesh.Normals[i], at);
            }
            int first = 0;
            foreach (var (size, index) in mesh.Groups)
            {
                var (texture, blend) = index < materials.Length ? Material(materials[index]) : ("", EqModelBlend.Hidden);
                var remap = new Dictionary<int, int>();
                var triangles = mesh.Triangles[(first * 3)..((first + size) * 3)].Select(v => remap.TryGetValue(v, out int to) ? to : remap[v] = remap.Count).ToArray();
                var used = remap.Keys.ToArray();
                parts.Add(new EqModelPart(texture, blend, [.. used.Select(v => positions[v])], [.. used.Select(v => normals[v])], [.. used.Select(v => mesh.Uvs[v])],
                    triangles, mesh.Solid[first..(first + size)]));
                first += size;
            }
        }

        void AddSkeleton(List<EqModelPart> parts, BinaryReader s)
        {
            int flags = s.ReadInt32();
            var bones = new (int Track, int Mesh, int[] Children)[s.ReadInt32()];
            s.ReadInt32();
            if ((flags & 1) != 0) s.ReadBytes(12);
            if ((flags & 2) != 0) s.ReadBytes(4);
            for (int i = 0; i < bones.Length; i++)
            {
                s.ReadBytes(8);
                int track = s.ReadInt32(), mesh = s.ReadInt32();
                var children = new int[s.ReadInt32()];
                for (int k = 0; k < children.Length; k++) children[k] = s.ReadInt32();
                bones[i] = (track, mesh, children);
            }
            var placed = new Matrix4x4[bones.Length];
            void Place(int bone, Matrix4x4 parent)
            {
                placed[bone] = Rest(bones[bone].Track) * parent;
                foreach (int child in bones[bone].Children) Place(child, placed[bone]);
            }
            if (bones.Length > 0) Place(0, Matrix4x4.Identity);
            for (int i = 0; i < bones.Length; i++)
                if (ReadMesh(bones[i].Mesh) is { } mesh) { var at = placed[i]; Add(parts, mesh, _ => at); }
            if ((flags & 0x200) == 0) return;
            for (int i = s.ReadInt32(); i > 0; i--)
                if (ReadMesh(s.ReadInt32()) is { } skin)
                {
                    var owner = skin.Pieces.SelectMany(p => Enumerable.Repeat(p.Bone, p.Count)).ToArray();
                    Add(parts, skin, v => v < owner.Length && owner[v] < placed.Length ? placed[owner[v]] : Matrix4x4.Identity);
                }
        }

        // The first frame of a bone's track is its rest.
        Matrix4x4 Rest(int track)
        {
            if (Open(track, 0x13) is not { } link || Open(link.ReadInt32(), 0x12) is not { } t) return Matrix4x4.Identity;
            bool packed = (t.ReadInt32() & 8) != 0;
            if (t.ReadInt32() < 1) return Matrix4x4.Identity;
            float w, x, y, z, scale;
            Vector3 shift;
            if (packed)
            {
                (w, x, y, z) = (t.ReadInt16(), t.ReadInt16(), t.ReadInt16(), t.ReadInt16());
                shift = new Vector3(t.ReadInt16(), t.ReadInt16(), t.ReadInt16()) / 256f;
                scale = t.ReadInt16() / 256f;
            }
            else
            {
                scale = t.ReadSingle();
                shift = new Vector3(t.ReadSingle(), t.ReadSingle(), t.ReadSingle());
                (w, x, y, z) = (t.ReadSingle(), t.ReadSingle(), t.ReadSingle(), t.ReadSingle());
            }
            if (scale == 0f) (scale, shift) = (1f, Vector3.Zero);
            var turn = new Quaternion(x, y, z, w);
            turn = turn.LengthSquared() > 0f ? Quaternion.Normalize(turn) : Quaternion.Identity;
            return Matrix4x4.CreateScale(scale) * Matrix4x4.CreateFromQuaternion(turn) * Matrix4x4.CreateTranslation(shift);
        }

        for (int i = 0; i < count; i++)
        {
            if (fragments[i].Type != 0x14) continue;
            string name = Name(BitConverter.ToInt32(fragments[i].Data));
            if (name.EndsWith("_ACTORDEF", StringComparison.OrdinalIgnoreCase)) name = name[..^9];
            if (!wanted.Contains(name) || _models.ContainsKey(name)) continue;
            var a = Open(i + 1, 0x14)!;
            int flags = a.ReadInt32();
            a.ReadInt32();
            int levels = a.ReadInt32(), components = a.ReadInt32();
            a.ReadInt32();
            if ((flags & 1) != 0) a.ReadInt32();
            if ((flags & 2) != 0) a.ReadBytes(28);
            for (int k = 0; k < levels; k++) a.ReadBytes(a.ReadInt32() * 8);
            var parts = new List<EqModelPart>();
            for (int k = 0; k < components; k++)
            {
                int component = a.ReadInt32();
                if (ReadMesh(component) is { } mesh) Add(parts, mesh, _ => Matrix4x4.Identity);
                else if (Open(component, 0x11) is { } link && Open(link.ReadInt32(), 0x10) is { } skeleton) AddSkeleton(parts, skeleton);
            }
            if (parts.Count > 0) _models[name] = [.. parts];
        }
    }
}
