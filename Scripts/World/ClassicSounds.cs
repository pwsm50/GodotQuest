using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Reads the classic sound effects straight from the player's own EverQuest installation (snd*.pfs).
/// Nothing is copied. Without an installation the game is simply silent.
/// </summary>
internal sealed class ClassicSounds
{
    private const uint DirectoryCrc = 0x61580AC9;
    private readonly record struct Entry(string Archive, uint Offset, uint Size);
    private readonly Dictionary<string, Entry> _entries = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, AudioStreamWav?> _loaded = new(StringComparer.OrdinalIgnoreCase);

    private static Task<ClassicSounds>? _shared;
    private static string? _root;

    /// <summary>Starts reading the installation's sounds on another thread.</summary>
    internal static void Open(string assetsRoot)
    {
        if (_shared != null && _root == assetsRoot) return;
        _root = assetsRoot;
        _shared = EngineWork.Run(() => new ClassicSounds(assetsRoot));
    }

    /// <summary>The sounds everything plays from, or null until they are read.</summary>
    internal static ClassicSounds? Shared => _shared is { IsCompletedSuccessfully: true } ? _shared.Result : null;

    internal int Count => _entries.Count;
    internal bool Has(string name) => _entries.ContainsKey(name);

    internal ClassicSounds(string assetsRoot)
    {
        var folders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void Include(string? path)
        {
            if (!Directory.Exists(path) || !folders.Add(path)) return;
            try
            {
                foreach (string archive in Directory.GetFiles(path, "snd*.pfs").Order(StringComparer.OrdinalIgnoreCase))
                {
                    try { Index(archive); }
                    catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException)
                    { GD.PushWarning($"Skipping {Path.GetFileName(archive)}: {ex.Message}"); }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning(ex.Message); }
        }
        Include(@"C:\TAKPv22");
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(assetsRoot, "manifest.json")));
            string? source = manifest.RootElement.GetProperty("source").GetString();
            Include(source);
        }
        catch (Exception ex) when (ex is IOException or JsonException or KeyNotFoundException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException)
        {
            GD.PushWarning("Sound manifest: " + ex.Message);
        }
        Include(@"C:\Users\Public\Daybreak Game Company\Installed Games\EverQuest Legends");
    }

    private void Index(string archive)
    {
        using var reader = new BinaryReader(File.OpenRead(archive));
        reader.BaseStream.Position = reader.ReadUInt32();
        int count = reader.ReadInt32();
        if (count is < 1 or > 100000) throw new InvalidDataException(Path.GetFileName(archive));
        var rows = new List<(uint Crc, uint Offset, uint Size)>();
        for (int i = 0; i < count; i++) rows.Add((reader.ReadUInt32(), reader.ReadUInt32(), reader.ReadUInt32()));
        var directory = rows.First(r => r.Crc == DirectoryCrc);
        // Names are listed in the order the files are stored.
        var files = rows.Where(r => r.Crc != DirectoryCrc).OrderBy(r => r.Offset).ToArray();
        using var names = new BinaryReader(new MemoryStream(Read(reader, directory.Offset, directory.Size)));
        int named = Math.Min(names.ReadInt32(), files.Length);
        for (int i = 0; i < named; i++)
        {
            string name = Encoding.Latin1.GetString(names.ReadBytes(names.ReadInt32())).TrimEnd('\0');
            _entries.TryAdd(Path.GetFileNameWithoutExtension(name), new Entry(archive, files[i].Offset, files[i].Size));
        }
    }

    private static byte[] Read(BinaryReader reader, uint offset, uint size)
    {
        if (size > 64 << 20) throw new InvalidDataException("Oversized entry");
        var result = new byte[size];
        reader.BaseStream.Position = offset;
        for (int done = 0; done < size;)
        {
            int packed = reader.ReadInt32(), plain = reader.ReadInt32();
            if (packed <= 0 || plain <= 0 || done + plain > size) throw new InvalidDataException("Damaged entry");
            using var zip = new ZLibStream(new MemoryStream(reader.ReadBytes(packed)), CompressionMode.Decompress);
            zip.ReadExactly(result, done, plain);
            done += plain;
        }
        return result;
    }

    internal AudioStreamWav? Get(string name)
    {
        if (_loaded.TryGetValue(name, out var sound)) return sound;
        try
        {
            if (_entries.TryGetValue(name, out var entry))
            {
                using var reader = new BinaryReader(File.OpenRead(entry.Archive));
                sound = AudioStreamWav.LoadFromBuffer(Read(reader, entry.Offset, entry.Size));
            }
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException) { GD.PushWarning($"EverQuest: sound {name}: {ex.Message}"); }
        return _loaded[name] = sound;
    }
}
