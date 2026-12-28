using Godot;

namespace CampCheck.World;

/// <summary>
/// Pictures that should be see-through around their subject, but whose copy in some of EverQuest's archives is solid, such as
/// the ropes of the cooking pots in Crushbone. The background is cut out again when the zone loads. A copy that has its
/// transparency is left alone. docs/reference/cutout-textures.md
/// </summary>
internal static class LostMasks
{
    private static readonly Color Black = Colors.Black, Magenta = new(1f, 0f, 1f);

    private static readonly Dictionary<string, Color> Backgrounds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["cazfrope"] = Color.Color8(148, 107, 49),
        ["gchair301"] = Magenta, ["kustathe0104"] = Magenta, ["kustathe0004"] = Magenta,
        ["rung"] = Black, ["furrug1"] = Black, ["bearrug"] = Black, ["mistbanner"] = Black, ["unflag"] = Black, ["sbflag1"] = Black, ["cdbedsd"] = Black, ["slbdsd"] = Black,
        ["skelg0001"] = Black, ["skehn0001"] = Black, ["skeft0001"] = Black, ["skecl0001"] = Black, ["cdthrone01"] = Black,
    };

    /// <summary>The color to cut out of a material's picture, or null.</summary>
    internal static Color? Of(string material) => Backgrounds.TryGetValue(FireVolumes.Clean(material, "*"), out var color) ? color : null;

    /// <summary>
    /// Makes the background see-through. Only patches of it that reach the edge or are large enough count, so dark specks within
    /// the subject stay. Returns the share that was cut, and 0 when nothing was changed.
    /// </summary>
    internal static float Cut(byte[] rgba, int width, int height, Color background)
    {
        const int Near = 28;
        int count = width * height, smallest = Math.Max(6, count / 1500);
        for (int i = 0; i < count; i++) if (rgba[i * 4 + 3] < 250) return 0f;
        int r = background.R8, g = background.G8, b = background.B8;
        bool Matches(int i) => Math.Abs(rgba[i * 4] - r) <= Near && Math.Abs(rgba[i * 4 + 1] - g) <= Near && Math.Abs(rgba[i * 4 + 2] - b) <= Near;

        var seen = new bool[count];
        var gone = new List<int>();
        var patch = new List<int>();
        for (int first = 0; first < count; first++)
        {
            if (seen[first] || !Matches(first)) continue;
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
                    if (nx < 0 || ny < 0 || nx >= width || ny >= height || seen[i] || !Matches(i)) return;
                    seen[i] = true;
                    patch.Add(i);
                }
                Reach(x - 1, y);
                Reach(x + 1, y);
                Reach(x, y - 1);
                Reach(x, y + 1);
            }
            if (edge || patch.Count >= smallest) gone.AddRange(patch);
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
