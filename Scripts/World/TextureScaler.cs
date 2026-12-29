using System.Numerics;

namespace CampCheck.World;

/// <summary>How the player wants EverQuest's pictures on bodies, gear and the world drawn. The numbers are saved.</summary>
public enum TextureLook { Redrawn = 0, Crisp = 1, Soft = 2, Smooth = 3, Pixels = 4 }

/// <summary>
/// Enlarges EverQuest's small pictures without showing their pixels. Plain arithmetic on RGBA bytes, for any thread.
/// docs/reference/texture-looks.md
/// </summary>
internal static class TextureScaler
{
    /// <summary>Source pixels added on each side, so that a picture that repeats has no seam.</summary>
    private const int Margin = 4;
    private const int Largest = 512;
    private static readonly Vector4 Luma = new(.3f, .59f, .11f, .5f);

    /// <summary>How many times larger a picture becomes. One means that it stays as it is.</summary>
    internal static int Factor(int width, int height, TextureLook look)
    {
        int side = Math.Max(width, height);
        if (look == TextureLook.Smooth || side < 4) return 1;
        // The graphics card still blends between pixels, so the edges of pixels need more room.
        if (look == TextureLook.Pixels) return side <= 64 ? 8 : side <= 256 ? 4 : side <= 512 ? 2 : 1;
        return side <= Largest / 8 ? 8 : side <= Largest / 4 ? 4 : side <= Largest / 2 ? 2 : 1;
    }

    internal static byte[] Enlarge(byte[] rgba, int width, int height, int k, TextureLook look)
    {
        if (look == TextureLook.Pixels) return Repeat(rgba, width, height, k);
        bool holes = false;
        for (int i = 3; i < rgba.Length && !holes; i += 4) holes = rgba[i] < 250;
        if (holes) rgba = FillHidden(rgba, width, height);

        int wide = width + 2 * Margin, high = height + 2 * Margin;
        var (acrossX, acrossY) = Repeats(rgba, width, height);
        var source = new Vector4[wide * high];
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                int i = (Inside(y - Margin, height, acrossY) * width + Inside(x - Margin, width, acrossX)) * 4;
                source[y * wide + x] = new Vector4(rgba[i], rgba[i + 1], rgba[i + 2], rgba[i + 3]);
            }

        var picture = Upsample(source, wide, high, k, look == TextureLook.Soft);
        int w = wide * k, h = high * k;
        if (look == TextureLook.Redrawn) picture = Redraw(picture, w, h, k);

        var result = new byte[width * k * height * k * 4];
        int at = 0;
        for (int y = Margin * k; y < h - Margin * k; y++)
            for (int x = Margin * k; x < w - Margin * k; x++, at += 4)
            {
                var c = Vector4.Clamp(picture[y * w + x], Vector4.Zero, new Vector4(255f)) + new Vector4(.5f);
                (result[at], result[at + 1], result[at + 2], result[at + 3]) = ((byte)c.X, (byte)c.Y, (byte)c.Z, holes ? (byte)c.W : (byte)255);
            }
        return result;
    }

    private static int Inside(int i, int size, bool repeats) => repeats ? (i % size + size) % size : Math.Clamp(i, 0, size - 1);

    private static byte[] Repeat(byte[] rgba, int width, int height, int k)
    {
        var result = new byte[rgba.Length * k * k];
        var from = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(rgba);
        var to = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(result.AsSpan());
        int w = width * k;
        for (int y = 0; y < height; y++)
        {
            var row = to.Slice(y * k * w, w);
            for (int x = 0; x < width; x++) row.Slice(x * k, k).Fill(from[y * width + x]);
            for (int i = 1; i < k; i++) row.CopyTo(to.Slice((y * k + i) * w, w));
        }
        return result;
    }

    /// <summary>
    /// Whether the left edge goes on at the right one, and the top at the bottom. Only then may one bleed into the other. The edge is
    /// looked at in pieces, because a picture may end in grass on one side and in half grass, half sand on the other.
    /// </summary>
    /// <param name="strict">Also counts small differences, which only matter where the picture is shown once.</param>
    internal static (bool X, bool Y) Repeats(byte[] rgba, int width, int height, bool strict = false)
    {
        return (Meets(height, width, (along, deep) => (along * width + deep) * 4), Meets(width, height, (along, deep) => (deep * width + along) * 4));

        bool Meets(int length, int depth, Func<int, int, int> at)
        {
            int piece = Math.Max(1, length / 16), strip = Math.Clamp(depth / 32, 1, 4);
            for (int from = 0; from + piece <= length; from += piece)
            {
                // The average of a few pixels, so that grain does not count.
                Vector3 Average(int first)
                {
                    var sum = Vector3.Zero;
                    for (int a = from; a < from + piece; a++)
                        for (int d = first; d < first + strip; d++)
                        {
                            int i = at(a, d);
                            sum += new Vector3(rgba[i], rgba[i + 1], rgba[i + 2]);
                        }
                    return sum / (piece * strip);
                }
                Vector3 low = Average(0), high = Average(depth - strip);
                if (depth < strip * 4) continue;
                float near = MathF.Max(Vector3.Distance(low, Average(strip)), Vector3.Distance(high, Average(depth - 2 * strip)));
                if (Vector3.Distance(low, high) > (strict ? 8f + near * 1.2f : 18f + near * 2f)) return false;
            }
            return true;
        }
    }

    /// <summary>Gives see-through pixels the color of what is next to them. Many are black or magenta, which would show as a rim.</summary>
    private static byte[] FillHidden(byte[] rgba, int width, int height)
    {
        var filled = (byte[])rgba.Clone();
        var known = new bool[width * height];
        for (int i = 0; i < known.Length; i++) known[i] = rgba[i * 4 + 3] >= 128;
        var found = new List<int>();
        for (int round = 0; round < 6; round++)
        {
            found.Clear();
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    int i = y * width + x;
                    if (known[i] || rgba[i * 4 + 3] >= 16 && round == 0) continue;
                    int r = 0, g = 0, b = 0, n = 0;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int j = (y + dy + height) % height * width + (x + dx + width) % width;
                            if (!known[j]) continue;
                            (r, g, b, n) = (r + filled[j * 4], g + filled[j * 4 + 1], b + filled[j * 4 + 2], n + 1);
                        }
                    if (n == 0) continue;
                    // Half see-through pixels, such as in smoke, have a color that is meant.
                    if (rgba[i * 4 + 3] < 16) (filled[i * 4], filled[i * 4 + 1], filled[i * 4 + 2]) = ((byte)(r / n), (byte)(g / n), (byte)(b / n));
                    found.Add(i);
                }
            if (found.Count == 0) break;
            foreach (int i in found) known[i] = true;
        }
        return filled;
    }

    /// <summary>By cubic curves: through every pixel (Catmull-Rom), or softly past them (B-spline).</summary>
    private static Vector4[] Upsample(Vector4[] source, int wide, int high, int k, bool soft)
    {
        var weights = new (float A, float B, float C, float D, int Step)[k];
        for (int i = 0; i < k; i++)
        {
            float at = (i + .5f) / k - .5f;
            int step = at < 0 ? -1 : 0;
            float t = at - step, u = 1f - t;
            weights[i] = soft
                ? (u * u * u / 6f, (3f * t * t * t - 6f * t * t + 4f) / 6f, (3f * u * u * u - 6f * u * u + 4f) / 6f, t * t * t / 6f, step)
                : (((-.5f * t + 1f) * t - .5f) * t, (1.5f * t - 2.5f) * t * t + 1f, ((-1.5f * t + 2f) * t + .5f) * t, (.5f * t - .5f) * t * t, step);
        }
        int w = wide * k, h = high * k;
        var rows = new Vector4[w * high];
        for (int y = 0; y < high; y++)
            for (int x = 0; x < w; x++)
            {
                var (a, b, c, d, step) = weights[x % k];
                int i = x / k + step, row = y * wide, last = wide - 1;
                rows[y * w + x] = source[row + Math.Clamp(i - 1, 0, last)] * a + source[row + Math.Clamp(i, 0, last)] * b
                    + source[row + Math.Clamp(i + 1, 0, last)] * c + source[row + Math.Clamp(i + 2, 0, last)] * d;
            }
        var result = new Vector4[w * h];
        for (int y = 0; y < h; y++)
        {
            var (a, b, c, d, step) = weights[y % k];
            int i = y / k + step;
            int ra = Math.Clamp(i - 1, 0, high - 1) * w, rb = Math.Clamp(i, 0, high - 1) * w, rc = Math.Clamp(i + 1, 0, high - 1) * w, rd = Math.Clamp(i + 2, 0, high - 1) * w;
            for (int x = 0; x < w; x++) result[y * w + x] = rows[ra + x] * a + rows[rb + x] * b + rows[rc + x] * c + rows[rd + x] * d;
        }
        return result;
    }

    /// <summary>
    /// Follows the lines in the picture, as somebody who paints it anew would: colors are blended along every edge, which takes
    /// the steps out of it, and pushed apart across it, which keeps it sharp. Coherence-enhancing shock filtering
    /// (J. Weickert, 2003), three rounds.
    /// </summary>
    private static Vector4[] Redraw(Vector4[] picture, int w, int h, int k)
    {
        var next = new Vector4[picture.Length];
        var tensor = new Vector4[picture.Length];
        var light = new float[picture.Length];
        var spare = new Vector4[picture.Length];
        for (int round = 0; round < 3; round++)
        {
            for (int i = 0; i < picture.Length; i++) spare[i] = new Vector4(Vector4.Dot(picture[i], Luma));
            Blur(spare, tensor, w, h, k >= 8 ? 2 : 1, k == 2 ? 1 : 3);
            for (int i = 0; i < light.Length; i++) light[i] = spare[i].X;
            Array.Clear(tensor);
            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                {
                    int i = y * w + x;
                    float nw = light[i - w - 1], ne = light[i - w + 1], sw = light[i + w - 1], se = light[i + w + 1];
                    float gx = (ne + se - nw - sw + 2f * (light[i + 1] - light[i - 1])) * .125f, gy = (sw + se - nw - ne + 2f * (light[i + w] - light[i - w])) * .125f;
                    tensor[i] = new Vector4(gx * gx, gx * gy, gy * gy, 0f);
                }
            Blur(tensor, spare, w, h, k >= 8 ? 5 : k == 4 ? 2 : 1, 3);

            float reach = k / 3f, side = .3f * k;
            // Below this a change of color is the grain of the picture, not a line in it.
            float grain = 60f / (k * k);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    var t = tensor[i];
                    float d = MathF.Sqrt((t.X - t.Z) * (t.X - t.Z) + 4f * t.Y * t.Y);
                    float line = d / (t.X + t.Z + grain);
                    if (line < .02f) { next[i] = picture[i]; continue; }
                    // The direction across the edge.
                    var across = t.X >= t.Z ? new Vector2(d + t.X - t.Z, 2f * t.Y) : new Vector2(2f * t.Y, d + t.Z - t.X);
                    across /= across.Length();
                    float r = reach * line, ax = -across.Y * r, ay = across.X * r;
                    var u = picture[i];
                    u += .7788f * (At(picture, w, h, x + ax, y + ay) + At(picture, w, h, x - ax, y - ay));
                    u += .3679f * (At(picture, w, h, x + 2f * ax, y + 2f * ay) + At(picture, w, h, x - 2f * ax, y - 2f * ay));
                    u += .1054f * (At(picture, w, h, x + 3f * ax, y + 3f * ay) + At(picture, w, h, x - 3f * ax, y - 3f * ay));
                    next[i] = u / (1f + 2f * (.7788f + .3679f + .1054f));
                    spare[i] = new Vector4(across.X * side, across.Y * side, line, 0f);
                }
            (picture, next) = (next, picture);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    var u = picture[i];
                    var t = tensor[i];
                    var way = spare[i];
                    if (MathF.Sqrt((t.X - t.Z) * (t.X - t.Z) + 4f * t.Y * t.Y) / (t.X + t.Z + grain) < .02f) { next[i] = u; continue; }
                    Vector4 p = At(picture, w, h, x + way.X, y + way.Y), q = At(picture, w, h, x - way.X, y - way.Y);
                    float push = MathF.Tanh(-Vector4.Dot(p + q - 2f * u, Luma) / 6f) * .5f * way.Z;
                    next[i] = push > 0f ? u + push * (Vector4.Max(Vector4.Max(p, q), u) - u) : u + push * (u - Vector4.Min(Vector4.Min(p, q), u));
                }
            (picture, next) = (next, picture);
        }
        return picture;
    }

    private static Vector4 At(Vector4[] picture, int w, int h, float x, float y)
    {
        x = Math.Clamp(x, 0f, w - 1.001f);
        y = Math.Clamp(y, 0f, h - 1.001f);
        int left = (int)x, top = (int)y, i = top * w + left;
        float fx = x - left, fy = y - top;
        var upper = picture[i] + (picture[i + 1] - picture[i]) * fx;
        var lower = picture[i + w] + (picture[i + w + 1] - picture[i + w]) * fx;
        return upper + (lower - upper) * fy;
    }

    /// <summary>Running averages. Three of them in a row come close to a Gaussian blur, however wide.</summary>
    private static void Blur(Vector4[] data, Vector4[] spare, int w, int h, int radius, int rounds)
    {
        float share = 1f / (2 * radius + 1);
        for (int round = 0; round < rounds; round++)
        {
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                var sum = data[row] * radius;
                for (int x = 0; x <= radius; x++) sum += data[row + Math.Min(x, w - 1)];
                for (int x = 0; x < w; x++)
                {
                    spare[row + x] = sum * share;
                    sum += data[row + Math.Min(x + radius + 1, w - 1)] - data[row + Math.Max(x - radius, 0)];
                }
            }
            // Row by row, which is much faster than column by column.
            var sums = new Vector4[w];
            for (int x = 0; x < w; x++) sums[x] = spare[x] * radius;
            for (int y = 0; y <= radius; y++)
                for (int x = 0; x < w; x++) sums[x] += spare[Math.Min(y, h - 1) * w + x];
            for (int y = 0; y < h; y++)
            {
                int row = y * w, enter = Math.Min(y + radius + 1, h - 1) * w, leave = Math.Max(y - radius, 0) * w;
                for (int x = 0; x < w; x++)
                {
                    data[row + x] = sums[x] * share;
                    sums[x] += spare[enter + x] - spare[leave + x];
                }
            }
        }
    }
}
