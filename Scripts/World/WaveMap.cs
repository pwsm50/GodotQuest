using Godot;

namespace CampCheck.World;

/// <summary>
/// How high waves can get in each place of a zone, from 0 to 1. It grows with the size of the water and with the distance from
/// shores, piers, rocks and everything else that reaches the surface, so that waves never wash through them. Ponds and rivers
/// stay flat. Made once for each zone while it loads, from the painted water and the solid ground.
/// </summary>
internal sealed class WaveMap
{
    /// <summary>Water whose widest open place is not this far from a shore stays flat.</summary>
    internal const float CalmMeters = 25f;
    /// <summary>As far from every shore as this, waves are as high as they get.</summary>
    internal const float OceanMeters = 450f;
    /// <summary>What lies less than this below the calm surface counts as shore.</summary>
    private const float ShallowMeters = .6f;
    /// <summary>What hangs over the water higher than this, such as the lid of a zone, does not matter.</summary>
    private const float SkyMeters = 60f;
    /// <summary>The highest any wave gets, for shallow water. See <see cref="SeaWaves.Set"/>.</summary>
    private const float HighestMeters = 2f;
    private const int MostCells = 2048, Margin = 3;

    internal Vector2 From { get; private init; }
    internal float Cell { get; private init; }
    internal int Width { get; private init; }
    internal int Height { get; private init; }
    /// <summary>The largest waters: how far their widest place is from a shore, and what waves they get.</summary>
    internal List<(float Open, float Size, Vector2 At)> Waters { get; } = new();
    /// <summary>The numbers of the pools that have waves.</summary>
    internal HashSet<int> Used { get; } = new();

    private float[] _size = [];
    private float[] _level = [];
    private byte[] _pool = [];

    /// <summary>What waves a water of this size gets.</summary>
    internal static float SizeOf(float open) => open <= CalmMeters ? 0f : MathF.Pow(Math.Min(1f, (open - CalmMeters) / (OceanMeters - CalmMeters)), .65f);

    /// <param name="pools">The painted water, three corners for each triangle.</param>
    /// <param name="faces">Everything solid.</param>
    internal static WaveMap? Build(IReadOnlyList<Vector3[]> pools, Vector3[] faces)
    {
        Vector2 low = new(float.MaxValue, float.MaxValue), high = -low;
        foreach (var p in pools.SelectMany(p => p)) (low, high) = (low.Min(new Vector2(p.X, p.Z)), high.Max(new Vector2(p.X, p.Z)));
        Vector2 all = high - low;
        if (!(MathF.Min(all.X, all.Y) > 2 * CalmMeters)) return null;
        float cell = MathF.Max(4f, MathF.Max(all.X, all.Y) / (MostCells - 2 * Margin));
        int width = (int)MathF.Ceiling(all.X / cell) + 2 * Margin, height = (int)MathF.Ceiling(all.Y / cell) + 2 * Margin;
        var map = new WaveMap { From = low - Vector2.One * Margin * cell, Cell = cell, Width = width, Height = height };
        return map.Fill(pools, faces) ? map : null;
    }

    private bool Fill(IReadOnlyList<Vector3[]> pools, Vector3[] faces)
    {
        int count = Width * Height;
        var level = new float[count];
        var pool = new byte[count];
        Array.Fill(level, float.NaN);
        for (int n = 0; n < Math.Min(pools.Count, 255); n++) Flood(pools[n], (byte)(n + 1), level, pool);

        var (shore, depth) = (new bool[count], new float[count]);
        Array.Fill(depth, float.MaxValue);
        float lowest = level.Where(l => !float.IsNaN(l)).DefaultIfEmpty(float.MaxValue).Min();
        Ground(faces, lowest - 4f, level, shore, depth);

        // How far each place is from the nearest shore.
        var far = new float[count];
        for (int i = 0; i < count; i++) far[i] = float.IsNaN(level[i]) || shore[i] ? 0f : 1e9f;
        const float across = 1.41421f;
        for (int z = 1; z < Height - 1; z++)
            for (int x = 1, i = z * Width + 1; x < Width - 1; x++, i++)
                if (far[i] > 0f) far[i] = MathF.Min(far[i], MathF.Min(MathF.Min(far[i - 1], far[i - Width]) + 1f, MathF.Min(far[i - Width - 1], far[i - Width + 1]) + across));
        for (int z = Height - 2; z > 0; z--)
            for (int x = Width - 2, i = z * Width + x; x > 0; x--, i--)
                if (far[i] > 0f) far[i] = MathF.Min(far[i], MathF.Min(MathF.Min(far[i + 1], far[i + Width]) + 1f, MathF.Min(far[i + Width + 1], far[i + Width - 1]) + across));

        // Each water by itself.
        var size = new float[count];
        var seen = new bool[count];
        var open = new Stack<int>();
        var cells = new List<int>();
        for (int first = 0; first < count; first++)
        {
            if (seen[first] || far[first] <= 0f) continue;
            cells.Clear();
            open.Push(first);
            seen[first] = true;
            int widest = first;
            while (open.TryPop(out int i))
            {
                cells.Add(i);
                if (far[i] > far[widest]) widest = i;
                foreach (int j in new[] { i - 1, i + 1, i - Width, i + Width })
                    if (!seen[j] && far[j] > 0f && MathF.Abs(level[j] - level[i]) < .3f) { seen[j] = true; open.Push(j); }
            }
            float full = SizeOf(far[widest] * Cell);
            if (full <= 0f) continue;
            Waters.Add((far[widest] * Cell, full, From + new Vector2(widest % Width + .5f, widest / Width + .5f) * Cell));
            foreach (int i in cells)
            {
                float rise = Math.Clamp((far[i] - 1.5f) * Cell / (15f + 60f * full), 0f, 1f);
                size[i] = MathF.Min(full * rise * rise * (3f - 2f * rise), .45f * depth[i] / HighestMeters);
            }
        }
        Waters.Sort((a, b) => b.Open.CompareTo(a.Open));
        if (Waters.Count == 0) return false;
        for (int turn = 0; turn < 2; turn++) size = Soften(size);
        for (int i = 0; i < count; i++)
        {
            size[i] *= Math.Clamp((far[i] - 1.5f) / 3f, 0f, 1f);
            if (size[i] > 0f) Used.Add(pool[i] - 1);
        }
        for (int turn = 0; turn < 6; turn++) (level, pool) = Spread(level, pool);
        for (int i = 0; i < count; i++) if (float.IsNaN(level[i])) level[i] = 0f;
        (_size, _level, _pool) = (size, level, pool);
        return true;
    }

    private void Flood(Vector3[] tops, byte number, float[] level, byte[] pool)
    {
        for (int t = 0; t + 2 < tops.Length; t += 3)
        {
            Vector3 a = (tops[t] - Corner) / Cell, b = (tops[t + 1] - Corner) / Cell, c = (tops[t + 2] - Corner) / Cell;
            // Streams that slope are no sea.
            if (MathF.Max(tops[t].Y, MathF.Max(tops[t + 1].Y, tops[t + 2].Y)) - MathF.Min(tops[t].Y, MathF.Min(tops[t + 1].Y, tops[t + 2].Y)) > .1f) continue;
            float area = (b.X - a.X) * (c.Z - a.Z) - (b.Z - a.Z) * (c.X - a.X);
            if (MathF.Abs(area) < 1e-9f) continue;
            for (int z = Math.Max(0, (int)(MathF.Min(a.Z, MathF.Min(b.Z, c.Z)) - .5f)), lastZ = Math.Min(Height - 1, (int)MathF.Max(a.Z, MathF.Max(b.Z, c.Z))); z <= lastZ; z++)
                for (int x = Math.Max(0, (int)(MathF.Min(a.X, MathF.Min(b.X, c.X)) - .5f)), lastX = Math.Min(Width - 1, (int)MathF.Max(a.X, MathF.Max(b.X, c.X))); x <= lastX; x++)
                {
                    float px = x + .5f, pz = z + .5f;
                    float u = ((b.X - px) * (c.Z - pz) - (b.Z - pz) * (c.X - px)) / area, v = ((c.X - px) * (a.Z - pz) - (c.Z - pz) * (a.X - px)) / area;
                    if (u < -1e-4f || v < -1e-4f || u + v > 1.0001f) continue;
                    int i = z * Width + x;
                    if (level[i] >= tops[t].Y) continue;
                    (level[i], pool[i]) = (tops[t].Y, number);
                }
        }
    }

    private Vector3 Corner => new(From.X, 0f, From.Y);

    /// <summary>Marks what reaches the surface, and how deep the water is elsewhere, down to some metres.</summary>
    private void Ground(Vector3[] faces, float deepest, float[] level, bool[] shore, float[] depth)
    {
        int bands = Math.Clamp(Height / 32, 1, 64), rows = (Height + bands - 1) / bands;
        var work = new List<int>[bands];
        for (int b = 0; b < bands; b++) work[b] = new();
        for (int t = 0; t + 2 < faces.Length; t += 3)
        {
            if (MathF.Max(faces[t].Y, MathF.Max(faces[t + 1].Y, faces[t + 2].Y)) < deepest) continue;
            float z0 = (MathF.Min(faces[t].Z, MathF.Min(faces[t + 1].Z, faces[t + 2].Z)) - From.Y) / Cell, z1 = (MathF.Max(faces[t].Z, MathF.Max(faces[t + 1].Z, faces[t + 2].Z)) - From.Y) / Cell;
            if (z1 < 0f || z0 >= Height) continue;
            for (int b = Math.Max(0, (int)z0 / rows), last = Math.Min(bands - 1, (int)z1 / rows); b <= last; b++) work[b].Add(t);
        }
        Parallel.For(0, bands, b =>
        {
            Span<Vector3> tri = stackalloc Vector3[3], row = stackalloc Vector3[8], part = stackalloc Vector3[12], spare = stackalloc Vector3[12];
            foreach (int t in work[b])
            {
                for (int k = 0; k < 3; k++) tri[k] = new((faces[t + k].X - From.X) / Cell, faces[t + k].Y, (faces[t + k].Z - From.Y) / Cell);
                float z0 = MathF.Min(tri[0].Z, MathF.Min(tri[1].Z, tri[2].Z)), z1 = MathF.Max(tri[0].Z, MathF.Max(tri[1].Z, tri[2].Z));
                for (int z = Math.Max(b * rows, (int)MathF.Max(0f, z0)), lastZ = Math.Min(Math.Min(Height, (b + 1) * rows) - 1, (int)z1); z <= lastZ; z++)
                {
                    int n = Cut(tri, spare, 2, z, 1f);
                    n = Cut(spare[..n], row, 2, z + 1, -1f);
                    if (n == 0) continue;
                    float x0 = float.MaxValue, x1 = float.MinValue;
                    for (int k = 0; k < n; k++) (x0, x1) = (MathF.Min(x0, row[k].X), MathF.Max(x1, row[k].X));
                    for (int x = (int)MathF.Max(0f, x0), lastX = Math.Min(Width - 1, (int)MathF.Max(-1f, x1)); x <= lastX; x++)
                    {
                        int i = z * Width + x;
                        if (shore[i] || float.IsNaN(level[i])) continue;
                        int m = Cut(row[..n], spare, 0, x, 1f);
                        m = Cut(spare[..m], part, 0, x + 1, -1f);
                        if (m == 0) continue;
                        float y0 = float.MaxValue, y1 = float.MinValue;
                        for (int k = 0; k < m; k++) (y0, y1) = (MathF.Min(y0, part[k].Y), MathF.Max(y1, part[k].Y));
                        if (y0 > level[i] + SkyMeters) continue;
                        if (y1 > level[i] - ShallowMeters) shore[i] = true;
                        else depth[i] = MathF.Min(depth[i], level[i] - y1);
                    }
                }
            }
        });
    }

    /// <summary>What of a shape lies on one side of a line, along x or z.</summary>
    private static int Cut(ReadOnlySpan<Vector3> shape, Span<Vector3> kept, int axis, float at, float side)
    {
        int n = 0;
        for (int k = 0; k < shape.Length; k++)
        {
            Vector3 a = shape[k], b = shape[(k + 1) % shape.Length];
            float da = (a[axis] - at) * side, db = (b[axis] - at) * side;
            if (da >= 0f) kept[n++] = a;
            if (da >= 0f != db >= 0f) kept[n++] = a.Lerp(b, da / (da - db));
        }
        return n;
    }

    private float[] Soften(float[] from)
    {
        var to = new float[from.Length];
        for (int z = 1; z < Height - 1; z++)
            for (int x = 1, i = z * Width + 1; x < Width - 1; x++, i++)
                to[i] = (4f * from[i] + 2f * (from[i - 1] + from[i + 1] + from[i - Width] + from[i + Width]) + from[i - Width - 1] + from[i - Width + 1] + from[i + Width - 1] + from[i + Width + 1]) / 16f;
        return to;
    }

    /// <summary>The level goes on a little under the shore, for the corners of the sheet that lie there.</summary>
    private (float[], byte[]) Spread(float[] level, byte[] pool)
    {
        var (next, owner) = ((float[])level.Clone(), (byte[])pool.Clone());
        for (int z = 1; z < Height - 1; z++)
            for (int x = 1, i = z * Width + 1; x < Width - 1; x++, i++)
            {
                if (!float.IsNaN(level[i])) continue;
                foreach (int j in (ReadOnlySpan<int>)[i - 1, i + 1, i - Width, i + Width])
                    if (!float.IsNaN(level[j])) { (next[i], owner[i]) = (level[j], pool[j]); break; }
            }
        return (next, owner);
    }

    /// <summary>From nothing to one, as smooth as the graphics card reads it.</summary>
    internal float SizeAt(float x, float z)
    {
        float u = (x - From.X) / Cell - .5f, v = (z - From.Y) / Cell - .5f;
        if (!(u >= 0f && v >= 0f && u < Width - 1 && v < Height - 1)) return 0f;
        int i = (int)v * Width + (int)u;
        float s = u - (int)u, t = v - (int)v;
        return Mathf.Lerp(Mathf.Lerp(_size[i], _size[i + 1], s), Mathf.Lerp(_size[i + Width], _size[i + Width + 1], s), t);
    }

    /// <summary>The height of the calm water. Only means something where there are waves.</summary>
    internal float LevelAt(float x, float z)
        => _level[Math.Clamp((int)((z - From.Y) / Cell), 0, Height - 1) * Width + Math.Clamp((int)((x - From.X) / Cell), 0, Width - 1)];

    internal (ImageTexture Size, ImageTexture Level) Pictures()
    {
        var pairs = new float[_level.Length * 2];
        for (int i = 0; i < _level.Length; i++) (pairs[2 * i], pairs[2 * i + 1]) = (_level[i], _pool[i]);
        using var size = Image.CreateFromData(Width, Height, false, Image.Format.Rf, Bytes(_size));
        size.Convert(Image.Format.Rh);
        using var level = Image.CreateFromData(Width, Height, false, Image.Format.Rgf, Bytes(pairs));
        return (ImageTexture.CreateFromImage(size), ImageTexture.CreateFromImage(level));

        static byte[] Bytes(float[] values) => System.Runtime.InteropServices.MemoryMarshal.AsBytes(values.AsSpan()).ToArray();
    }
}
