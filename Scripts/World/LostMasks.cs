namespace CampCheck.World;

/// <summary>
/// Pictures that should be see-through around their subject, but whose copy in some of EverQuest's archives is solid, such as
/// the ropes of the cooking pots in Crushbone. The background is cut out again when the zone loads. A copy that has its
/// transparency is left alone. docs/reference/cutout-textures.md
/// </summary>
internal static class LostMasks
{
    /// <param name="Near">How far each part of a color may be off.</param>
    /// <param name="Inner">Large patches within the picture count too, such as between the rungs of a ladder.</param>
    internal readonly record struct Background(byte R, byte G, byte B, int Near, bool Inner);

    // Tried on the real pictures one by one: a wider range eats dark cloth and bones.
    private static readonly Dictionary<string, Background[]> Backgrounds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["cazfrope"] = [new(148, 107, 49, 28, true)],
        ["gchair301"] = [new(255, 0, 255, 28, true)], ["kustathe0104"] = [new(255, 0, 255, 28, true)], ["kustathe0004"] = [new(255, 0, 255, 28, true)],
        ["rung"] = [new(0, 0, 0, 6, true)], ["frnchain1"] = [new(57, 41, 41, 2, true)], ["mistbanner"] = [new(82, 53, 49, 6, true)],
        ["furrug1"] = [new(41, 20, 16, 6, false)], ["bearrug"] = [new(8, 0, 0, 6, false)], ["unflag"] = [new(8, 8, 8, 10, false)],
        ["sbflag1"] = [new(49, 45, 33, 6, false)], ["slbdsd"] = [new(49, 28, 16, 10, false)],
        // The Burning Wood and Chardok have copies on different colors.
        ["cdbedsd"] = [new(24, 4, 0, 10, false), new(0, 0, 0, 6, false)],
        ["skelg0001"] = [new(0, 0, 0, 10, false)], ["skehn0001"] = [new(0, 0, 0, 10, false)], ["skecl0001"] = [new(0, 0, 0, 10, false)],
        ["skeft0001"] = [new(0, 0, 0, 6, false)], ["cdthrone01"] = [new(0, 0, 0, 6, false)],
    };

    /// <summary>What to cut out of a material's picture, or null. Of several, the one that the picture's edge shows most counts.</summary>
    internal static Background[]? Of(string material) => Backgrounds.GetValueOrDefault(FireVolumes.Clean(material, "*"));

    private static bool Matches(byte[] rgba, int i, Background b)
        => Math.Abs(rgba[i * 4] - b.R) <= b.Near && Math.Abs(rgba[i * 4 + 1] - b.G) <= b.Near && Math.Abs(rgba[i * 4 + 2] - b.B) <= b.Near;

    // By distance, because the ranges of two dark colors overlap.
    private static Background Likeliest(byte[] rgba, int width, int height, Background[] known)
    {
        if (known.Length == 1) return known[0];
        var votes = new int[known.Length];
        for (int i = 0; i < width * height; i++)
        {
            int x = i % width, y = i / width;
            if (x != 0 && y != 0 && x != width - 1 && y != height - 1) continue;
            int Off(Background b) => Math.Abs(rgba[i * 4] - b.R) + Math.Abs(rgba[i * 4 + 1] - b.G) + Math.Abs(rgba[i * 4 + 2] - b.B);
            int best = Enumerable.Range(0, known.Length).MinBy(k => Off(known[k]));
            if (Matches(rgba, i, known[best])) votes[best]++;
        }
        return known[Array.IndexOf(votes, votes.Max())];
    }

    /// <summary>
    /// Makes the background see-through. Only patches of it that reach the edge count, and large ones where the picture says so,
    /// so dark specks within the subject stay. Returns the share that was cut, and 0 when nothing was changed.
    /// </summary>
    internal static float Cut(byte[] rgba, int width, int height, params Background[] known)
    {
        int count = width * height, smallest = Math.Max(6, count / 1500);
        for (int i = 0; i < count; i++) if (rgba[i * 4 + 3] < 250) return 0f;
        var background = Likeliest(rgba, width, height, known);

        var seen = new bool[count];
        var gone = new List<int>();
        var patch = new List<int>();
        for (int first = 0; first < count; first++)
        {
            if (seen[first] || !Matches(rgba, first, background)) continue;
            patch.Clear();
            patch.Add(first);
            seen[first] = true;
            bool edge = false;
            for (int n = 0; n < patch.Count; n++)
            {
                int x = patch[n] % width, y = patch[n] / width;
                edge |= x == 0 || y == 0 || x == width - 1 || y == height - 1;
                void Reach(int nx, int ny)
                {
                    int i = ny * width + nx;
                    if (nx < 0 || ny < 0 || nx >= width || ny >= height || seen[i] || !Matches(rgba, i, background)) return;
                    seen[i] = true;
                    patch.Add(i);
                }
                Reach(x - 1, y);
                Reach(x + 1, y);
                Reach(x, y - 1);
                Reach(x, y + 1);
            }
            if (edge || background.Inner && patch.Count >= smallest) gone.AddRange(patch);
        }
        // A picture that would vanish was not meant.
        if (gone.Count == 0 || gone.Count > count * .97f) return 0f;

        // The background's color would show as a rim in smaller copies of the picture, so it takes on the subject's.
        foreach (int i in gone) rgba[i * 4 + 3] = 0;
        long red = 0, green = 0, blue = 0, kept = count - gone.Count;
        for (int i = 0; i < count; i++)
            if (rgba[i * 4 + 3] != 0) (red, green, blue) = (red + rgba[i * 4], green + rgba[i * 4 + 1], blue + rgba[i * 4 + 2]);
        foreach (int i in gone) (rgba[i * 4], rgba[i * 4 + 1], rgba[i * 4 + 2]) = ((byte)(red / kept), (byte)(green / kept), (byte)(blue / kept));
        return gone.Count / (float)count;
    }
}
