using System.Runtime.InteropServices;
using Godot;

namespace CampCheck.World;

/// <summary>The solid ground and walls of a zone: three corners for each triangle, one after another. Never changed afterwards.</summary>
internal sealed class ZoneTriangles
{
    private readonly Vector3[] _corners;
    private readonly int[]? _which;

    internal ZoneTriangles(Vector3[] all) => _corners = all;

    private ZoneTriangles(Vector3[] corners, int[] which) => (_corners, _which) = (corners, which);

    internal int Length => _which?.Length ?? _corners.Length;
    internal Vector3 this[int i] => _which == null ? _corners[i] : _corners[_which[i]];
    internal float Lowest { get { float low = float.NaN; foreach (var c in _corners) if (!(low <= c.Y)) low = c.Y; return low; } }

    /// <summary>All corners in a row, which is a new list if they are not kept that way.</summary>
    internal Vector3[] All() => _which == null ? _corners : Array.ConvertAll(_which, i => _corners[i]);

    /// <summary>The same with each corner kept once, for a server with many zones: about half the memory. It takes a moment, so a player's game does without.</summary>
    internal static ZoneTriangles Shared(Vector3[] all)
    {
        var known = new Dictionary<(uint, uint, uint), int>(all.Length / 4);
        var corners = new List<Vector3>(all.Length / 4);
        var which = new int[all.Length];
        for (int i = 0; i < all.Length; i++)
        {
            var c = all[i];
            // Bit by bit, so that nothing at all changes, not even a zero with a minus.
            ref int number = ref CollectionsMarshal.GetValueRefOrAddDefault(known, (BitConverter.SingleToUInt32Bits(c.X), BitConverter.SingleToUInt32Bits(c.Y), BitConverter.SingleToUInt32Bits(c.Z)), out bool old);
            if (!old) { number = corners.Count; corners.Add(c); }
            which[i] = number;
        }
        return new(corners.ToArray(), which);
    }
}

/// <summary>Which triangles lie in each square of 12 m, by the number of their first corner. In one long list, because a list for each square took more memory than the numbers in it.</summary>
internal sealed class FloorGrid
{
    private readonly Dictionary<(int X, int Z), (int From, int Count)> _squares = new();
    private readonly int[] _all = [];

    internal FloorGrid() { }

    /// <param name="only">Leaves out everything beyond these squares.</param>
    internal FloorGrid(Vector3[] faces, Rect2? only = null)
    {
        // Large triangles reach far beyond a small set.
        var (fromX, toX) = only is { } wide ? (Cell(wide.Position.X), Cell(wide.End.X)) : (int.MinValue, int.MaxValue);
        var (fromZ, toZ) = only is { } deep ? (Cell(deep.Position.Y), Cell(deep.End.Y)) : (int.MinValue, int.MaxValue);
        // Match the query's edge allowance so points on cell boundaries see both triangles.
        (int X0, int X1, int Z0, int Z1) Reach(int i)
        {
            var a = faces[i]; var b = faces[i + 1]; var c = faces[i + 2];
            var min = a.Min(b).Min(c);
            var max = a.Max(b).Max(c);
            return (Math.Max(fromX, Cell(min.X - .02f)), Math.Min(toX, Cell(max.X + .02f)), Math.Max(fromZ, Cell(min.Z - .02f)), Math.Min(toZ, Cell(max.Z + .02f)));
        }
        // Counts first, then fills.
        for (int i = 0; i + 2 < faces.Length; i += 3)
        {
            var (x0, x1, z0, z1) = Reach(i);
            for (int x = x0; x <= x1; x++)
                for (int z = z0; z <= z1; z++)
                    CollectionsMarshal.GetValueRefOrAddDefault(_squares, (x, z), out _).Count++;
        }
        int all = 0;
        foreach (var key in _squares.Keys.ToArray())
        {
            ref var square = ref CollectionsMarshal.GetValueRefOrNullRef(_squares, key);
            (square, all) = ((all, 0), all + square.Count);
        }
        _all = new int[all];
        for (int i = 0; i + 2 < faces.Length; i += 3)
        {
            var (x0, x1, z0, z1) = Reach(i);
            for (int x = x0; x <= x1; x++)
                for (int z = z0; z <= z1; z++)
                {
                    ref var square = ref CollectionsMarshal.GetValueRefOrNullRef(_squares, (x, z));
                    _all[square.From + square.Count++] = i;
                }
        }
        _squares.TrimExcess();
    }

    internal static int Cell(float p) => Mathf.FloorToInt(p / 12f);

    internal bool TryGetValue((int X, int Z) square, out ReadOnlySpan<int> triangles)
    {
        bool any = _squares.TryGetValue(square, out var at);
        triangles = any ? _all.AsSpan(at.From, at.Count) : default;
        return any;
    }
}
