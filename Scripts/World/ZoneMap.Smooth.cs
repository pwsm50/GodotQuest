using Godot;

namespace CampCheck.World;

// An outdoor zone is built from large triangles, each with one picture. Drawn as they are, a map of them looks like a grid. Here the
// land gets soft colors and soft hills, and shores and paths get round edges. Buildings keep theirs. Dungeons are left alone.
internal sealed partial class ZoneMap
{
    /// <summary>The land seen from above, at half size: its color with the light on it, and how near it is to the end of the zone.</summary>
    internal ImageTexture? SoftTexture { get; private set; }
    /// <summary>How much of a pixel is water, path, building and anything at all.</summary>
    internal ImageTexture? ShapeTexture { get; private set; }
    internal Ground Liquid { get; private set; } = Ground.Water;

    /// <summary>Things of this size and smaller are clutter on a map: crates, stones, fallen logs.</summary>
    private const float Clutter = 40;
    private const float Lowest = -5000;

    private static bool IsLiquid(Ground g) => g is Ground.Water or Ground.Lava or Ground.Slime;
    private static bool IsMaybe(Ground g) => g >= Ground.MaybeRock;
    private static bool IsLand(Ground g) => g is >= Ground.Earth and <= Ground.Snow or Ground.Cliff;
    private static Ground AsLand(Ground g) => g switch { Ground.MaybeRock => Ground.Rock, Ground.MaybeGrass => Ground.Grass, _ => Ground.Earth };

    private int TopOf(int pixel)
    {
        int f = Floors - 1;
        while (f >= 0 && (_ground[pixel * Floors + f] == 0 || (float)_heights[pixel * Floors + f] < Lowest)) f--;
        return f;
    }

    private void Paint(int at, Ground g) => _ground[at] = (byte)((int)g << 4 | _ground[at] & 15);

    /// <summary>
    /// Says of every surface with the name of a building material whether it is one. Hills are often covered with "stone" or "wall".
    /// Those join the land around them without a step, and a building does not.
    /// </summary>
    private void Settle(bool city)
    {
        int pixels = Width * Height;
        var top = new sbyte[pixels];
        Parallel.For(0, Height, z => { for (int i = z * Width; i < (z + 1) * Width; i++) top[i] = (sbyte)TopOf(i); });
        if (!Indoors)
        {
            LiftLid(top);
            // Water under a hill, with no bed below it, is only the far part of a lake that nobody can reach.
            Parallel.For(0, pixels, i =>
            {
                int first = i * Floors;
                if (top[i] < 1 || !IsLiquid((Ground)(_ground[first] >> 4)) || (Ground)(_ground[first + 1] >> 4) is var over && !IsLand(over) && !IsMaybe(over)) return;
                for (int f = 0; f < Floors; f++)
                {
                    _ground[first + f] = f + 1 < Floors ? _ground[first + f + 1] : (byte)0;
                    _heights[first + f] = f + 1 < Floors ? _heights[first + f + 1] : (Half)Missing;
                }
                top[i]--;
            });
            var seen = new bool[pixels];
            var part = new List<int>();
            for (int start = 0; start < pixels; start++)
            {
                if (seen[start] || top[start] < 0 || KindAt(start) is var kind && !IsMaybe(kind) && kind is not (Ground.Floor or Ground.Wall)) continue;
                part.Clear();
                part.Add(start);
                seen[start] = true;
                int joined = 0, rim = 0, maybe = 0;
                double slope = 0;
                for (int n = 0; n < part.Count; n++)
                {
                    int i = part[n], x = i % Width, z = i / Width;
                    float h = (float)_heights[i * Floors + top[i]];
                    if (IsMaybe(KindAt(i))) maybe++;
                    for (int k = 0; k < 4; k++)
                    {
                        int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), nz = z + (k == 2 ? 1 : k == 3 ? -1 : 0);
                        if (nx < 0 || nz < 0 || nx >= Width || nz >= Height) continue;
                        int j = nz * Width + nx;
                        if (top[j] < 0) continue;
                        float step = MathF.Abs((float)_heights[j * Floors + top[j]] - h);
                        bool flush = step < .5f + PerPixel * 1.3f;
                        var other = KindAt(j);
                        if (IsMaybe(other) || other is Ground.Floor or Ground.Wall)
                        {
                            slope += MathF.Min(step, 3);
                            // A roof next to a hill is a part of its own.
                            if (!seen[j] && flush) { seen[j] = true; part.Add(j); }
                            else if (!flush) rim++;
                            continue;
                        }
                        rim++;
                        if (flush || IsLiquid(other)) joined++;
                    }
                }
                float area = part.Count * PerPixel * PerPixel;
                bool land = maybe > part.Count * .5f && joined >= rim * .6f && (!city || slope / part.Count / 4 > .07f * PerPixel);
                bool clutter = area < Clutter && joined + maybe < part.Count * 5;
                if (!land && !clutter) continue;
                foreach (int i in part) { var g = KindAt(i); Paint(i * Floors + top[i], IsMaybe(g) ? AsLand(g) : land ? Ground.Rock : Under(i, top[i])); }
            }
        }
        Parallel.For(0, _ground.Length, i => { if (IsMaybe((Ground)(_ground[i] >> 4))) Paint(i, Ground.Floor); });

        Ground KindAt(int i) => (Ground)(_ground[i * Floors + top[i]] >> 4);
        Ground Under(int i, int f) => f > 0 && (Ground)(_ground[i * Floors + f - 1] >> 4) is var g && IsLand(g) ? g : Ground.Earth;
    }

    /// <summary>The Plane of Hate has one flat lid over its whole town. Nobody sees it from below, so the map goes without it.</summary>
    private void LiftLid(sbyte[] top)
    {
        var levels = new int[4096];
        int all = 0, over = 0;
        int Level(int i) => (int)(float)_heights[i * Floors + top[i]] / 2 + 2048;
        for (int i = 0; i < top.Length; i++)
        {
            if (top[i] < 0) continue;
            all++;
            if (top[i] > 0 && !IsLiquid((Ground)(_ground[i * Floors + top[i]] >> 4)) && Level(i) is >= 0 and < 4096 and var at) { levels[at]++; over++; }
        }
        int lid = Array.IndexOf(levels, levels.Max());
        if (over < all * .5f || levels[lid] < all * .5f) return;
        for (int i = 0; i < top.Length; i++)
        {
            if (top[i] < 0 || Math.Abs(Level(i) - lid) > 1) continue;
            _ground[i * Floors + top[i]] = 0;
            _heights[i * Floors + top[i]] = (Half)Missing;
            top[i]--;
            _cover[i] = top[i] < 0 ? (Half)Missing : _heights[i * Floors + top[i]];
        }
    }

    private static Color ToneOf(Ground g) => g switch
    {
        Ground.Grass => new(.090f, .160f, .108f), Ground.Path => new(.112f, .140f, .096f), Ground.Rock or Ground.Cliff => new(.150f, .152f, .146f),
        Ground.Sand => new(.235f, .200f, .130f), Ground.Snow => new(.270f, .310f, .345f), _ => new(.135f, .134f, .094f)
    };

    private void Soften(float grain, bool city)
    {
        int wide = (Width + 1) / 2, high = (Height + 1) / 2, cells = wide * high;
        var planes = new float[6][];
        for (int i = 0; i < planes.Length; i++) planes[i] = new float[cells];
        var (red, green, blue, weight, height, there) = (planes[0], planes[1], planes[2], planes[3], planes[4], planes[5]);
        var shapes = new float[4][];
        for (int i = 0; i < 4; i++) shapes[i] = new float[Width * Height];
        var liquids = new int[16];
        Parallel.For(0, high, hz =>
        {
            for (int hx = 0; hx < wide; hx++)
            {
                int c = hz * wide + hx;
                for (int k = 0; k < 4; k++)
                {
                    int x = hx * 2 + (k & 1), z = hz * 2 + (k >> 1);
                    if (x >= Width || z >= Height) continue;
                    int i = z * Width + x, f = TopOf(i);
                    if (f < 0) continue;
                    var kind = GroundOf(i, f);
                    shapes[3][i] = 1;
                    there[c] += .25f;
                    if (IsLiquid(kind)) { shapes[0][i] = 1; Interlocked.Increment(ref liquids[(int)kind]); }
                    if (kind == Ground.Path) shapes[1][i] = 1;
                    if (kind is Ground.Floor or Ground.Wall) shapes[2][i] = 1;
                    if (!IsLand(kind)) continue;
                    var tone = ToneOf(kind);
                    red[c] += tone.R; green[c] += tone.G; blue[c] += tone.B;
                    weight[c]++;
                    height[c] += (float)_heights[i * Floors + f];
                }
            }
        });
        Liquid = (Ground)Array.IndexOf(liquids, liquids.Max()) is var most && IsLiquid(most) ? most : Ground.Water;

        float half = PerPixel * 2;
        // Colors run into each other over about one triangle. Hills keep more of their shape.
        float colors = Math.Clamp(grain * .42f, 3, 14) / half, hills = Math.Clamp(grain * .34f, 2, 11) / half;
        var level = (float[])weight.Clone();
        Parallel.Invoke(() => Blur(red, wide, high, colors), () => Blur(green, wide, high, colors), () => Blur(blue, wide, high, colors),
            () => Blur(weight, wide, high, colors), () => Blur(height, wide, high, hills), () => Blur(level, wide, high, hills));
        Parallel.For(0, cells, c => height[c] = level[c] > 1e-3f ? height[c] / level[c] : float.NaN);
        // Small gaps between triangles are not holes in the ground.
        if (!city) CloseGaps(shapes[3], there, wide);
        // The end of the land sinks into the dark, but narrow ways out stay as they are.
        var broad = (float[])there.Clone();
        Blur(broad, wide, high, 14 / half);
        var core = broad.Select(b => b > .45f ? 1f : 0).ToArray();
        Blur(core, wide, high, 9 / half);

        var soft = new byte[cells * 4];
        Parallel.For(0, high, z =>
        {
            for (int x = 0; x < wide; x++)
            {
                int c = z * wide + x;
                float w = weight[c];
                float At(int ox, int oz) => height[Math.Clamp(z + oz, 0, high - 1) * wide + Math.Clamp(x + ox, 0, wide - 1)] is var h && float.IsNaN(h) ? height[c] : h;
                float light = .66f;
                if (!float.IsNaN(height[c]))
                {
                    float dx = (At(1, 0) - At(-1, 0)) / (2 * half) * 1.35f, dz = (At(0, 1) - At(0, -1)) / (2 * half) * 1.35f;
                    light = Math.Clamp((dx * .53f + .66f - dz * .53f) / MathF.Sqrt(1 + dx * dx + dz * dz), 0, 1);
                }
                float shade = Mathf.Lerp(.60f, 1.80f, Math.Clamp((light - .16f) / .84f, 0, 1));
                // Rock shows where it is steep, whatever picture lies on it.
                float edge = Mathf.Lerp(1, Mathf.SmoothStep(.42f, .97f, broad[c]), Mathf.SmoothStep(.05f, .4f, core[c]));
                var tone = w > 1e-4f ? new Color(red[c] / w, green[c] / w, blue[c] / w) * shade : new Color(.12f, .13f, .1f);
                // Twice as bright, so that the dark tones have enough steps.
                soft[c * 4] = (byte)Math.Clamp(tone.R * 510, 0, 255);
                soft[c * 4 + 1] = (byte)Math.Clamp(tone.G * 510, 0, 255);
                soft[c * 4 + 2] = (byte)Math.Clamp(tone.B * 510, 0, 255);
                soft[c * 4 + 3] = (byte)(edge * 255);
            }
        });
        float shore = Math.Clamp(grain * .14f, 1.2f, 4) / PerPixel;
        Parallel.Invoke(() => Blur(shapes[0], Width, Height, shore), () => Trails(shapes[1], Math.Clamp(grain * .2f, 3, 5.5f)),
            () => Blur(shapes[2], Width, Height, .7f), () => Blur(shapes[3], Width, Height, MathF.Max(.8f, 1.6f / PerPixel)));
        var shape = new byte[Width * Height * 4];
        Parallel.For(0, Width * Height, i => { for (int k = 0; k < 4; k++) shape[i * 4 + k] = (byte)(Math.Clamp(shapes[k][i], 0, 1) * 255 + .5f); });
        SoftTexture = Texture(wide, high, soft);
        ShapeTexture = Texture(Width, Height, shape);

        static ImageTexture Texture(int w, int h, byte[] bytes)
        {
            using var image = Image.CreateFromData(w, h, false, Image.Format.Rgba8, bytes);
            image.GenerateMipmaps();
            return ImageTexture.CreateFromImage(image);
        }
    }

    /// <summary>A path is a row of pictures with gaps between them and specks beside it. This makes one even line of it.</summary>
    private void Trails(float[] path, float round)
    {
        Blur(path, Width, Height, MathF.Max(1.2f, 2.6f / PerPixel));
        var on = new bool[path.Length];
        Parallel.For(0, path.Length, i => { on[i] = path[i] > .15f; path[i] = 0; });
        var part = new List<int>();
        for (int start = 0; start < on.Length; start++)
        {
            if (!on[start]) continue;
            part.Clear();
            part.Add(start);
            on[start] = false;
            for (int n = 0; n < part.Count; n++)
            {
                int i = part[n], x = i % Width, z = i / Width;
                Reach(i - 1, x > 0); Reach(i + 1, x < Width - 1); Reach(i - Width, z > 0); Reach(i + Width, z < Height - 1);
            }
            if (part.Count * PerPixel * PerPixel > 24 * round * round) foreach (int i in part) path[i] = 1;
        }
        Blur(path, Width, Height, MathF.Max(1.2f, round / PerPixel));

        void Reach(int j, bool inside) { if (inside && on[j]) { on[j] = false; part.Add(j); } }
    }

    private void CloseGaps(float[] any, float[] there, int wide)
    {
        int most = (int)(3000 / (PerPixel * PerPixel));
        var seen = new bool[any.Length];
        var part = new List<int>();
        for (int start = 0; start < any.Length; start++)
        {
            if (seen[start] || any[start] > 0) continue;
            part.Clear();
            part.Add(start);
            seen[start] = true;
            bool open = false;
            for (int n = 0; n < part.Count; n++)
            {
                int i = part[n], x = i % Width, z = i / Width;
                if (x == 0 || z == 0 || x == Width - 1 || z == Height - 1) { open = true; continue; }
                foreach (int j in (ReadOnlySpan<int>)[i - 1, i + 1, i - Width, i + Width])
                    if (!seen[j] && any[j] <= 0) { seen[j] = true; part.Add(j); }
            }
            if (open || part.Count > most) continue;
            foreach (int i in part) { any[i] = 1; there[i / Width / 2 * wide + i % Width / 2] += .25f; }
        }
    }

    /// <summary>Three box blurs in each direction, which is nearly a Gauss with this deviation in pixels.</summary>
    private static void Blur(float[] field, int wide, int high, float sigma)
    {
        int r = (int)MathF.Round((MathF.Sqrt(4 * sigma * sigma + 1) - 1) / 2);
        if (r < 1)
        {
            // Too fine for a box: one light pass over the neighbours.
            float side = Math.Clamp(sigma * sigma / 2, 0, .25f);
            Parallel.For(0, high, z => { var line = new float[wide]; for (int x = 0; x < wide; x++) line[x] = field[z * wide + x]; for (int x = 1; x < wide - 1; x++) field[z * wide + x] = line[x] * (1 - 2 * side) + (line[x - 1] + line[x + 1]) * side; });
            Parallel.For(0, wide, x => { var line = new float[high]; for (int z = 0; z < high; z++) line[z] = field[z * wide + x]; for (int z = 1; z < high - 1; z++) field[z * wide + x] = line[z] * (1 - 2 * side) + (line[z - 1] + line[z + 1]) * side; });
            return;
        }
        Parallel.For(0, high, z => Line(z * wide, 1, wide));
        // Columns in bundles, because one at a time would miss the processor's cache on every step.
        const int bundle = 32;
        Parallel.For(0, (wide + bundle - 1) / bundle, b =>
        {
            int from = b * bundle, count = Math.Min(bundle, wide - from);
            var part = new float[count * high];
            for (int z = 0; z < high; z++) for (int k = 0; k < count; k++) part[k * high + z] = field[z * wide + from + k];
            var spare = new float[high];
            for (int k = 0; k < count; k++) Boxes(part.AsSpan(k * high, high), spare, r);
            for (int z = 0; z < high; z++) for (int k = 0; k < count; k++) field[z * wide + from + k] = part[k * high + z];
        });

        void Line(int start, int _, int length) => Boxes(field.AsSpan(start, length), new float[length], r);
    }

    private static void Boxes(Span<float> line, Span<float> spare, int r)
    {
        int n = line.Length;
        for (int pass = 0; pass < 3; pass++)
        {
            float sum = 0, part = 1f / (2 * r + 1);
            for (int i = 0; i < Math.Min(r, n); i++) sum += line[i];
            for (int i = 0; i < n; i++)
            {
                if (i + r < n) sum += line[i + r];
                if (i - r - 1 >= 0) sum -= line[i - r - 1];
                spare[i] = sum * part;
            }
            spare[..n].CopyTo(line);
        }
    }
}
