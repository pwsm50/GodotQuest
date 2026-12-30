using Godot;

namespace CampCheck.World;

/// <summary>
/// How much of the open sky reaches each spot around a place, in cells of one meter. Above the highest surface it is 1. From
/// there it spreads through the air as warmth would: a wide opening lets much in and a door little, walls swallow a part, and
/// nothing goes through them. So an open canopy stays light, a tunnel darkens over some meters, and a closed cellar is dark.
/// </summary>
internal sealed class DaylightGrid
{
    internal const int Wide = 192, High = 64;
    private const int Layer = Wide * Wide, Count = Layer * High;
    /// <summary>How much a wall takes of what falls on it.</summary>
    private const float Swallow = .01f;
    /// <summary>How many cells into the dark it follows the light.</summary>
    private const int Deepest = 48;
    private const byte AlongX = 1, AlongZ = 2, Up = 4;

    /// <summary>The lowest corner. Always whole meters, so that a cell keeps its value when the grid moves on.</summary>
    internal Vector3 From { get; }
    /// <summary>Two bytes for each cell: its light times how much it counts, and how much it counts. Rock does not at all. In the order x, z, y.</summary>
    internal byte[] Cells { get; }
    internal double Milliseconds { get; }
    internal int Covered { get; }

    internal DaylightGrid(ZoneWalls walls, Vector3 from)
    {
        long start = System.Diagnostics.Stopwatch.GetTimestamp();
        From = from;
        var closed = new byte[Count];
        var faces = new sbyte[Count];
        var tops = new float[Layer];
        Array.Fill(tops, float.MinValue);
        // Between the middles of two cells there is a wall when a triangle crosses the line that joins them.
        walls.Over(new Rect2(from.X, from.Z, Wide, Wide), (a, b, c) =>
        {
            a -= from; b -= from; c -= from;
            var way = (b - a).Cross(c - a);
            Cross(new(a.X, a.Z, a.Y), new(b.X, b.Z, b.Y), new(c.X, c.Z, c.Y), Wide, Wide, way.Y, (x, z, y) =>
            {
                ref float top = ref tops[z * Wide + x];
                if (y > top) top = y;
                Close(x + z * Wide, y, High, Layer, Up, way.Y);
            });
            if (Math.Max(a.Y, Math.Max(b.Y, c.Y)) < 0f || Math.Min(a.Y, Math.Min(b.Y, c.Y)) > High) return;
            Cross(new(a.Y, a.Z, a.X), new(b.Y, b.Z, b.X), new(c.Y, c.Z, c.X), High, Wide, way.X, (y, z, x) => Close(z * Wide + y * Layer, x, Wide, 1, AlongX, way.X));
            Cross(new(a.X, a.Y, a.Z), new(b.X, b.Y, b.Z), new(c.X, c.Y, c.Z), Wide, High, way.Z, (x, y, z) => Close(x + y * Layer, z, Wide, Wide, AlongZ, way.Z));
        });

        void Close(int line, float at, int cells, int step, byte along, float way)
        {
            int before = (int)MathF.Floor(at - .5f);
            if (before < -1 || before >= cells) return;
            // In front of a surface is air, behind it as a rule rock.
            if (before >= 0)
            {
                int i = line + before * step;
                if (before + 1 < cells) closed[i] |= along;
                faces[i] = (sbyte)Math.Clamp(faces[i] + (way > 0f ? -1 : 1), -100, 100);
            }
            if (before + 1 < cells)
            {
                int i = line + (before + 1) * step;
                faces[i] = (sbyte)Math.Clamp(faces[i] + (way > 0f ? 1 : -1), -100, 100);
            }
        }

        var light = new float[Count];
        for (int i = 0; i < Count; i++) if (i / Layer + .5f > tops[i % Layer]) light[i] = 1f;

        // Whatever is under something and can be reached from the sky, in the order in which one gets there.
        var order = new List<int>(1 << 16);
        var known = new bool[Count];
        for (int i = 0; i < Count; i++) if (light[i] < 1f && faces[i] >= 0 && Borders(i, light)) { known[i] = true; order.Add(i); }
        for (int k = 0, ring = 0, ends = order.Count; k < order.Count; k++)
        {
            // Nothing is left of the light farther in.
            if (k == ends && (ends = order.Count) > 0 && ++ring >= Deepest) break;
            int i = order[k], x = i % Wide, z = i / Wide % Wide, y = i / Layer;
            if (x > 0 && (closed[i - 1] & AlongX) == 0) Reach(i - 1);
            if (x < Wide - 1 && (closed[i] & AlongX) == 0) Reach(i + 1);
            if (z > 0 && (closed[i - Wide] & AlongZ) == 0) Reach(i - Wide);
            if (z < Wide - 1 && (closed[i] & AlongZ) == 0) Reach(i + Wide);
            if (y > 0 && (closed[i - Layer] & Up) == 0) Reach(i - Layer);
            if (y < High - 1 && (closed[i] & Up) == 0) Reach(i + Layer);
        }
        Covered = order.Count;

        void Reach(int i)
        {
            // Not into the rock either, through some crack between two hills.
            if (known[i] || light[i] >= 1f || faces[i] < 0) return;
            known[i] = true;
            order.Add(i);
        }

        bool Borders(int i, float[] sky)
        {
            int x = i % Wide, z = i / Wide % Wide, y = i / Layer;
            return x > 0 && sky[i - 1] >= 1f && (closed[i - 1] & AlongX) == 0 || x < Wide - 1 && sky[i + 1] >= 1f && (closed[i] & AlongX) == 0
                || z > 0 && sky[i - Wide] >= 1f && (closed[i - Wide] & AlongZ) == 0 || z < Wide - 1 && sky[i + Wide] >= 1f && (closed[i] & AlongZ) == 0
                || y < High - 1 && sky[i + Layer] >= 1f && (closed[i] & Up) == 0;
        }

        // Each cell becomes the middle of its neighbors, less what its walls take. Going there and back makes it settle soon.
        for (int round = 0; round < 40; round++)
        {
            float most = 0f;
            for (int k = 0; k < order.Count; k++)
            {
                int i = order[(round & 1) == 0 ? k : order.Count - 1 - k], x = i % Wide, z = i / Wide % Wide, y = i / Layer;
                float sum = 0f, share = 0f;
                if (x > 0) { if ((closed[i - 1] & AlongX) == 0) { sum += light[i - 1]; share++; } else share += Swallow; }
                if (x < Wide - 1) { if ((closed[i] & AlongX) == 0) { sum += light[i + 1]; share++; } else share += Swallow; }
                if (z > 0) { if ((closed[i - Wide] & AlongZ) == 0) { sum += light[i - Wide]; share++; } else share += Swallow; }
                if (z < Wide - 1) { if ((closed[i] & AlongZ) == 0) { sum += light[i + Wide]; share++; } else share += Swallow; }
                if (y > 0) { if ((closed[i - Layer] & Up) == 0) { sum += light[i - Layer]; share++; } else share += Swallow; }
                if (y < High - 1) { if ((closed[i] & Up) == 0) { sum += light[i + Layer]; share++; } else share += Swallow; }
                float change = share > 0f ? (sum / share - light[i]) * 1.5f : 0f;
                light[i] = Math.Clamp(light[i] + change, 0f, 1f);
                most = Math.Max(most, Math.Abs(change));
            }
            if (most < .002f) break;
        }

        Cells = new byte[Count * 2];
        for (int i = 0; i < Count; i++)
        {
            // Rock has no light of its own, and must not darken the ground above it.
            // Before a surface is air, though no light finds its way there.
            if (light[i] < 1f && !known[i]) { if (faces[i] > 0) Cells[i * 2 + 1] = 255; continue; }
            // Behind a wall, and where the zone has nothing at all, it is as light as under the sky. That only counts where nothing
            // else is known, or it would shine through the walls of a tunnel that has nothing around it.
            int weight = light[i] >= 1f && (faces[i] < 0 || tops[i % Layer] == float.MinValue) ? 8 : 255;
            Cells[i * 2] = (byte)(Shown(light[i]) * weight + .5f);
            Cells[i * 2 + 1] = (byte)weight;
        }
        Milliseconds = System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    }

    /// <summary>Half of the sky is still daylight to the eye.</summary>
    private static float Shown(float light) => Mathf.SmoothStep(0f, .62f, light);

    /// <summary>Calls back for each line through the middle of a cell that goes through the triangle. The third coordinate is the way along the line.</summary>
    private static void Cross(Vector3 a, Vector3 b, Vector3 c, int wide, int deep, float area, Action<int, int, float> hit)
    {
        if (MathF.Abs(area) < 1e-6f) return;
        area = (b.X - a.X) * (c.Y - a.Y) - (c.X - a.X) * (b.Y - a.Y);
        if (MathF.Abs(area) < 1e-6f) return;
        int x0 = Math.Max(0, (int)MathF.Ceiling(Math.Min(a.X, Math.Min(b.X, c.X)) - .5f)), x1 = Math.Min(wide - 1, (int)MathF.Floor(Math.Max(a.X, Math.Max(b.X, c.X)) - .5f));
        int y0 = Math.Max(0, (int)MathF.Ceiling(Math.Min(a.Y, Math.Min(b.Y, c.Y)) - .5f)), y1 = Math.Min(deep - 1, (int)MathF.Floor(Math.Max(a.Y, Math.Max(b.Y, c.Y)) - .5f));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float px = x + .5f, py = y + .5f;
                float u = ((b.X - px) * (c.Y - py) - (c.X - px) * (b.Y - py)) / area, v = ((c.X - px) * (a.Y - py) - (a.X - px) * (c.Y - py)) / area, w = 1f - u - v;
                // A hair wider, or light would come through where two triangles meet.
                if (u < -1e-4f || v < -1e-4f || w < -1e-4f) continue;
                hit(x, y, u * a.Z + v * b.Z + w * c.Z);
            }
    }

    /// <summary>The light at a place and how much of its surroundings is air, blended between the cells.</summary>
    internal (float Light, float Air) At(Vector3 place)
    {
        var p = place - From - Vector3.One * .5f;
        int x = (int)MathF.Floor(p.X), y = (int)MathF.Floor(p.Y), z = (int)MathF.Floor(p.Z);
        float fx = p.X - x, fy = p.Y - y, fz = p.Z - z, light = 0f, air = 0f;
        for (int k = 0; k < 8; k++)
        {
            int cx = Math.Clamp(x + (k & 1), 0, Wide - 1), cy = Math.Clamp(y + (k >> 1 & 1), 0, High - 1), cz = Math.Clamp(z + (k >> 2), 0, Wide - 1);
            float share = ((k & 1) == 1 ? fx : 1f - fx) * ((k >> 1 & 1) == 1 ? fy : 1f - fy) * (k >> 2 == 1 ? fz : 1f - fz);
            int i = (cy * Layer + cz * Wide + cx) * 2;
            light += share * Cells[i] / 255f;
            air += share * Cells[i + 1] / 255f;
        }
        return (air > .003f ? light / air : 0f, air);
    }

    /// <summary>For the graphics card. Any thread may do this.</summary>
    internal ImageTexture3D Picture()
    {
        var slices = new Godot.Collections.Array<Image>();
        for (int y = 0; y < High; y++) slices.Add(Image.CreateFromData(Wide, Wide, false, Image.Format.Rg8, Cells.AsSpan(y * Layer * 2, Layer * 2).ToArray()));
        var picture = new ImageTexture3D();
        picture.Create(Image.Format.Rg8, Wide, Wide, High, false, slices);
        return picture;
    }
}
