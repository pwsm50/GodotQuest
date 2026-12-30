using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// EverQuest painted the floor and the sides of some pools with the same picture as their water: a solid sheet a foot or more below
/// the see-through one. Drawn as water, such a floor shows the emptiness behind it, and an ankle-deep pool looks like a hole.
/// This gives everything solid under a see-through sheet of water a bed of stone. docs/reference/water.md (Beds)
/// </summary>
internal static class PoolBeds
{
    /// <summary>What a solid water material holds its bed under.</summary>
    internal const string BedMark = "bed";
    /// <summary>The deepest pools of this kind are 20 feet deep.</summary>
    private const float Deepest = 7f, Least = .05f, Aside = .05f;

    private sealed record Part(MeshSurfaceData Surface, int First, Vector3 A, Vector3 B, Vector3 C)
    {
        internal Vector3 Middle => (A + B + C) / 3f;
        /// <summary>The height of the water over it, once known.</summary>
        internal float? Level;
    }

    /// <summary>Solid water, which may turn out to be a bed.</summary>
    internal static bool IsSolid(string material) => material.Trim().StartsWith("d_", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The stone for the beds of a zone: its own picture of rock under water where it has one, or else the picture the bed has.
    /// </summary>
    internal static MaterialMeta StoneOf(IEnumerable<MaterialMeta> materials, MaterialMeta bed, string zone)
        => materials.Where(m => IsSolid(m.Name) && FireVolumes.Clean(m.Name, zone).StartsWith("watrock", StringComparison.Ordinal)).OrderBy(m => m.Name, StringComparer.Ordinal).FirstOrDefault() ?? bed;

    /// <summary>The floors of the Hole's pools that EverQuest gave a picture of their own.</summary>
    internal static bool IsPainted(string material, string zone) => zone == "hole" && IsSolid(material) && FireVolumes.Clean(material, zone) is "wmarb1" or "wflr1";

    /// <summary>
    /// EverQuest painted stone under water in the color of the water. The water here tints what lies in it by its depth, so with both
    /// even a puddle was dark green. This takes most of the painted color out.
    /// </summary>
    internal static Texture2D? Plain(Texture2D? painted)
    {
        if (painted?.GetImage() is not { } image || image.IsEmpty()) return painted;
        if (image.IsCompressed()) image.Decompress();
        image.ClearMipmaps();
        image.Convert(Image.Format.Rgba8);
        byte[] data = image.GetData();
        Span<double> sum = stackalloc double[3];
        for (int i = 0; i < data.Length; i += 4) for (int c = 0; c < 3; c++) sum[c] += data[i + c];
        double gray = (sum[0] + sum[1] + sum[2]) / 3;
        if (gray <= 0) return painted;
        const double Taken = .65, Brighter = 1.1;
        var by = new byte[3][];
        for (int c = 0; c < 3; c++)
        {
            double factor = Brighter * (1 - Taken + Taken * Math.Min(3, gray / Math.Max(1, sum[c])));
            by[c] = [.. Enumerable.Range(0, 256).Select(v => (byte)Math.Min(255, Math.Round(v * factor)))];
        }
        for (int i = 0; i < data.Length; i += 4) for (int c = 0; c < 3; c++) data[i + c] = by[c][data[i + c]];
        var plain = Image.CreateFromData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgba8, data);
        plain.GenerateMipmaps();
        return ImageTexture.CreateFromImage(plain);
    }

    /// <summary>Moves the beds to their stone, and returns how many triangles there were.</summary>
    /// <param name="materials">The zone's materials. The stones are added behind them.</param>
    internal static int Lay(List<MeshSurfaceData>[] cells, List<Material> materials)
    {
        bool Known(int id) => id >= 0 && id < materials.Count;
        var solid = materials.Select(m => WaterSurface.IsPool(m) && m.HasMeta(BedMark)).ToArray();
        if (!solid.Contains(true)) return 0;
        var parts = Parts(s => solid[s.MaterialId]);
        var sheets = Parts(s => WaterSurface.IsPool(materials[s.MaterialId]) && !solid[s.MaterialId]).Where(p => MathF.Abs((p.B - p.A).Cross(p.C - p.A).Normalized().Y) > .95f).ToList();
        if (parts.Count == 0 || sheets.Count == 0) return 0;

        Parallel.ForEach(parts, part =>
        {
            // The sides stand under the very edge of the sheet, so they are asked from a little inside.
            var way = (part.B - part.A).Cross(part.C - part.A).Normalized();
            foreach (var at in new[] { part.Middle, part.Middle.Lerp(part.A, .7f), part.Middle.Lerp(part.B, .7f), part.Middle.Lerp(part.C, .7f) })
                foreach (int side in new[] { 1, -1 })
                    foreach (var sheet in sheets)
                        if (Over(sheet, at + way * Aside * side) is { } level && level - at.Y is > Least and < Deepest && !(part.Level < level)) part.Level = level;
        });
        // A floor between the two means that they are different pools, one above the other.
        var found = parts.Where(p => p.Level != null).ToList();
        if (found.Count > 0)
        {
            Vector3 low = found.Select(p => p.Middle).Aggregate((a, b) => a.Min(b)), high = found.Select(p => p.Middle with { Y = p.Level!.Value }).Aggregate((a, b) => a.Max(b));
            var floors = Parts(s => materials[s.MaterialId] is StandardMaterial3D { Transparency: BaseMaterial3D.TransparencyEnum.Disabled })
                .Where(f => Overlaps(f, low, high) && MathF.Abs((f.B - f.A).Cross(f.C - f.A).Normalized().Y) > .5f).ToList();
            Parallel.ForEach(found, p =>
            {
                float level = p.Level!.Value;
                if (floors.Any(f => Over(f, p.Middle) is { } y && y > p.Middle.Y + Least && y < level - Least)) p.Level = null;
            });
        }
        // What goes on from a bed below the water, such as the floor of a flooded passage, belongs to it.
        var corners = parts.SelectMany(p => new[] { p.A, p.B, p.C }.Select(c => (Key: Key(c), Part: p))).ToLookup(p => p.Key, p => p.Part);
        var open = new Queue<Part>(parts.Where(p => p.Level != null));
        while (open.TryDequeue(out var bed))
            foreach (var next in new[] { bed.A, bed.B, bed.C }.SelectMany(c => corners[Key(c)]))
            {
                if (next.Level != null || next.Middle.Y > bed.Level - Least) continue;
                next.Level = bed.Level;
                open.Enqueue(next);
            }

        var beds = parts.Where(p => p.Level != null).GroupBy(p => p.Surface).ToDictionary(g => g.Key, g => g.Select(p => p.First).ToHashSet());
        if (beds.Count == 0) return 0;
        var stones = new Dictionary<int, int>();
        foreach (var surfaces in cells)
            for (int s = surfaces.Count - 1; s >= 0; s--)
            {
                if (!beds.TryGetValue(surfaces[s], out var mine)) continue;
                var whole = surfaces[s];
                if (!stones.TryGetValue(whole.MaterialId, out int stone))
                {
                    stones[whole.MaterialId] = stone = materials.Count;
                    materials.Add((Material)materials[whole.MaterialId].GetMeta(BedMark).AsGodotObject());
                }
                var all = Enumerable.Range(0, whole.Indices.Length / 3).Select(t => t * 3).ToList();
                surfaces[s] = TwoSides.Take(whole, all.Where(mine.Contains).ToList(), stone);
                var rest = all.Where(t => !mine.Contains(t)).ToList();
                if (rest.Count > 0) surfaces.Add(TwoSides.Take(whole, rest, whole.MaterialId));
            }
        return beds.Values.Sum(b => b.Count);

        List<Part> Parts(Func<MeshSurfaceData, bool> which)
        {
            var list = new List<Part>();
            foreach (var s in cells.SelectMany(c => c).Where(s => Known(s.MaterialId) && which(s)))
                for (int i = 0; i + 2 < s.Indices.Length; i += 3)
                    list.Add(new Part(s, i, FireVolumes.At(s, s.Indices[i]), FireVolumes.At(s, s.Indices[i + 1]), FireVolumes.At(s, s.Indices[i + 2])));
            return list;
        }
    }

    private static (int, int, int) Key(Vector3 at) => (Mathf.RoundToInt(at.X * 50f), Mathf.RoundToInt(at.Y * 50f), Mathf.RoundToInt(at.Z * 50f));

    private static bool Overlaps(Part p, Vector3 low, Vector3 high)
    {
        Vector3 from = p.A.Min(p.B).Min(p.C), to = p.A.Max(p.B).Max(p.C);
        return from.X <= high.X && from.Y <= high.Y && from.Z <= high.Z && to.X >= low.X && to.Y >= low.Y && to.Z >= low.Z;
    }

    /// <summary>The height of a triangle straight above or below a place.</summary>
    private static float? Over(Part p, Vector3 at)
    {
        float d = (p.B.Z - p.C.Z) * (p.A.X - p.C.X) + (p.C.X - p.B.X) * (p.A.Z - p.C.Z);
        if (MathF.Abs(d) < 1e-7f) return null;
        float a = ((p.B.Z - p.C.Z) * (at.X - p.C.X) + (p.C.X - p.B.X) * (at.Z - p.C.Z)) / d, b = ((p.C.Z - p.A.Z) * (at.X - p.C.X) + (p.A.X - p.C.X) * (at.Z - p.C.Z)) / d, c = 1f - a - b;
        return a < -1e-4f || b < -1e-4f || c < -1e-4f ? null : a * p.A.Y + b * p.B.Y + c * p.C.Y;
    }
}
