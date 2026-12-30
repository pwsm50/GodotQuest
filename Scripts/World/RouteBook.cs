using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Godot;
using Way = CampCheck.World.ZonePaths.Way;

namespace CampCheck.World;

/// <summary>
/// The ways of a zone's patrols, kept on the server's disk. Working them out takes many seconds of a processor in a large zone, and
/// they are the same every time the zone wakes. The first book lies beside the zone's files, what is learned later in the server's
/// own folder. docs/reference/pathfinding.md, "On a server".
/// </summary>
internal sealed class RouteBook
{
    internal const string FileName = "routes.bin";
    private const int Magic = 0x31425452, MostRoutes = 30_000, MostCorners = 4_000;

    private readonly Dictionary<(Vector3 From, Vector3 To, bool Fish), Way> _ways = new();
    private readonly object _lock = new();
    private readonly byte[] _print;
    private readonly string _file;
    private int _written;

    /// <summary>For the checks: how many were found on the disk.</summary>
    internal int Read { get; private set; }

    /// <param name="print">What the ways depend on. A book of another ground is not used.</param>
    /// <param name="files">Where books may be. The last one is written.</param>
    internal RouteBook(byte[] print, params string[] files)
    {
        (_print, _file) = (print, files[^1]);
        foreach (string file in files) Load(file);
        Read = _written = _ways.Count;
    }

    /// <summary>Tells one ground from another: triangles, ladders, water, and the rules by which ways are found.</summary>
    internal static byte[] PrintOf(Vector3[] faces, IEnumerable<ZonePaths.Climb> ladders, string? regionsFile)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData(BitConverter.GetBytes(ZonePaths.Revision));
        hash.AppendData(MemoryMarshal.AsBytes(faces.AsSpan()));
        foreach (var l in ladders) hash.AppendData(MemoryMarshal.AsBytes<Vector3>([l.Foot, l.Top, l.Off, l.Toward]));
        if (regionsFile != null) hash.AppendData(File.ReadAllBytes(regionsFile));
        return hash.GetHashAndReset();
    }

    /// <summary>The way between two places. Asks for it if nobody knows it yet.</summary>
    /// <param name="from">Where it starts, rounded, so that it is found again.</param>
    internal Way? Get((Vector3 From, Vector3 To, bool Fish) key, Func<Way?> ask)
    {
        lock (_lock) if (_ways.TryGetValue(key, out var known)) return known;
        var way = ask();
        if (way != null) lock (_lock) if (_ways.Count < MostRoutes) _ways[key] = way;
        return way;
    }

    private void Load(string file)
    {
        try
        {
            if (!File.Exists(file)) return;
            using var r = new BinaryReader(new MemoryStream(File.ReadAllBytes(file)), Encoding.UTF8);
            if (r.ReadInt32() != Magic || !r.ReadBytes(_print.Length).AsSpan().SequenceEqual(_print)) return;
            Vector3 Point() => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            for (int left = r.ReadInt32(); left > 0 && _ways.Count < MostRoutes; left--)
            {
                var key = (Point(), Point(), r.ReadBoolean());
                bool early = r.ReadBoolean();
                int count = r.ReadUInt16();
                if (count > MostCorners) return;
                var corners = new System.Numerics.Vector3[count];
                for (int i = 0; i < count; i++) corners[i] = new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                _ways[key] = new Way { Goal = key.Item2, Corners = corners, EndsEarly = early, IsKnown = true };
            }
        }
        // They can all be worked out again.
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"The patrol routes in {file} cannot be read: {ex.Message}"); }
    }

    /// <summary>Puts new ways on the disk, if there are any. On any thread.</summary>
    internal void Save()
    {
        lock (_lock)
        {
            var known = _ways.Where(w => w.Value.IsKnown && w.Value.Corners.Length <= MostCorners).ToList();
            if (known.Count <= _written) return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
                using (var w = new BinaryWriter(File.Create(_file + ".new")))
                {
                    void Point(Vector3 p) { w.Write(p.X); w.Write(p.Y); w.Write(p.Z); }
                    w.Write(Magic);
                    w.Write(_print);
                    w.Write(known.Count);
                    foreach (var (key, way) in known)
                    {
                        Point(key.From);
                        Point(key.To);
                        w.Write(key.Fish);
                        w.Write(way.EndsEarly);
                        w.Write((ushort)way.Corners.Length);
                        foreach (var c in way.Corners) { w.Write(c.X); w.Write(c.Y); w.Write(c.Z); }
                    }
                }
                File.Move(_file + ".new", _file, true);
                _written = known.Count;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"The patrol routes could not be written to {_file}: {ex.Message}"); }
        }
    }
}
