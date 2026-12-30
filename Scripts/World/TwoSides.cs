using System.Runtime.InteropServices;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// EverQuest draws every surface from its front only, so a banner is two sheets in one place, back to back. The game shows
/// pictures with holes from both sides, because many leaves and fences have no second sheet. Where there is one, both were drawn
/// in the same spot with different light, and they flickered through each other. Such sheets show from their front only.
/// docs/reference/texture-looks.md
/// </summary>
internal static class TwoSides
{
    private const float Touching = .02f, Opposite = -.98f, Along = .9f, Small = 1f, Large = 8f;
    /// <summary>A surface that reaches into more small buckets than this looks into the large ones.</summary>
    private const double Many = 64;
    internal static readonly Vector3[] Samples = [new(1 / 3f, 1 / 3f, 1 / 3f), new(.8f, .1f, .1f), new(.1f, .8f, .1f), new(.1f, .1f, .8f)];

    internal sealed record Sheet(MeshSurfaceData Surface, int First, Vector3 A, Vector3 B, Vector3 C, Vector3 Way)
    {
        /// <summary>Which of the samples have another sheet right behind them.</summary>
        public int Backed;
        public bool Cloth;
        public IEnumerable<Vector3> Corners => [A, B, C];
    }

    /// <summary>
    /// Moves the sheets that have their other side to a material that shows only the front, and returns how many there are. Swaying
    /// trees are left alone: their shader lights both sides alike.
    /// </summary>
    /// <param name="cells">All surfaces of the zone, as another cell can hold the other side.</param>
    /// <param name="materials">The zone's materials. The copies are added behind them.</param>
    internal static int Part(List<MeshSurfaceData>[] cells, List<Material> materials)
    {
        var both = materials.Select(m => m is StandardMaterial3D { CullMode: BaseMaterial3D.CullModeEnum.Disabled, Transparency: not BaseMaterial3D.TransparencyEnum.Alpha }).ToArray();
        bool Both(MeshSurfaceData s) => s.MaterialId >= 0 && s.MaterialId < both.Length && both[s.MaterialId] && s.Sway.Length == 0 && s.Ice.Length == 0;
        bool Solid(MeshSurfaceData s) => s.MaterialId >= 0 && s.MaterialId < both.Length && materials[s.MaterialId] is StandardMaterial3D { Transparency: not BaseMaterial3D.TransparencyEnum.Alpha };

        var sheets = cells.SelectMany(c => c).Where(Both).SelectMany(Sheets).ToList();
        if (sheets.Count == 0) return 0;
        var solid = cells.SelectMany(c => c).Where(Solid).ToList();
        FindBacks(sheets, solid);

        var paired = sheets.Where(s => s.Backed == (1 << Samples.Length) - 1).ToList();
        if (paired.Count == 0) return 0;
        FindCloth(paired, solid.Where(s => !Both(s)));

        var copies = new Dictionary<int, int>();
        var taken = paired.GroupBy(p => p.Surface).ToDictionary(g => g.Key, g => g.ToList());
        foreach (var surfaces in cells)
            for (int s = surfaces.Count - 1; s >= 0; s--)
            {
                if (!taken.TryGetValue(surfaces[s], out var fronts)) continue;
                var whole = surfaces[s];
                if (!copies.TryGetValue(whole.MaterialId, out int id))
                {
                    var copy = (StandardMaterial3D)materials[whole.MaterialId].Duplicate();
                    copy.CullMode = BaseMaterial3D.CullModeEnum.Back;
                    copies[whole.MaterialId] = id = materials.Count;
                    materials.Add(copy);
                }
                var gone = fronts.Select(f => f.First).ToHashSet();
                var rest = Enumerable.Range(0, whole.Indices.Length / 3).Select(t => t * 3).Where(t => !gone.Contains(t)).ToList();
                surfaces[s] = Take(whole, fronts.Select(f => f.First).ToList(), id);
                Light(surfaces[s], fronts);
                if (rest.Count > 0) surfaces.Add(Take(whole, rest, whole.MaterialId));
            }
        return paired.Count;
    }

    /// <summary>Notes for each sheet which of its samples have the back of another surface behind them.</summary>
    internal static void FindBacks(List<Sheet> sheets, List<MeshSurfaceData> solid)
    {
        // Crowded rooms need small buckets, wide ground large ones.
        Dictionary<(int, int, int), List<(Sheet Sheet, int Sample, Vector3 At)>> small = new(), large = new();
        foreach (var sheet in sheets)
            for (int i = 0; i < Samples.Length; i++)
            {
                var at = Samples[i].X * sheet.A + Samples[i].Y * sheet.B + Samples[i].Z * sheet.C;
                (CollectionsMarshal.GetValueRefOrAddDefault(small, Key(at, Small), out _) ??= []).Add((sheet, i, at));
                (CollectionsMarshal.GetValueRefOrAddDefault(large, Key(at, Large), out _) ??= []).Add((sheet, i, at));
            }
        // In the Plane of Knowledge half a million triangles meet fifty thousand samples, so on all threads.
        Parallel.ForEach(solid, surface =>
        {
            foreach (var other in Sheets(surface)) Back(other);
        });

        void Back(Sheet o)
        {
            Vector3 low = o.A.Min(o.B).Min(o.C) - Vector3.One * Touching, high = o.A.Max(o.B).Max(o.C) + Vector3.One * Touching;
            var (spots, from, to) = (small, Key(low, Small), Key(high, Small));
            if (Buckets() > Many) (spots, from, to) = (large, Key(low, Large), Key(high, Large));
            // A sheet of many kilometres around a zone covers more buckets than there are.
            if (Buckets() > spots.Count)
            {
                foreach (var spot in spots.Values) Look(spot);
                return;
            }
            for (int x = from.Item1; x <= to.Item1; x++)
                for (int y = from.Item2; y <= to.Item2; y++)
                    for (int z = from.Item3; z <= to.Item3; z++)
                        if (spots.TryGetValue((x, y, z), out var spot)) Look(spot);

            double Buckets() => (to.Item1 - from.Item1 + 1.0) * (to.Item2 - from.Item2 + 1.0) * (to.Item3 - from.Item3 + 1.0);

            void Look(List<(Sheet Sheet, int Sample, Vector3 At)> spot)
            {
                foreach (var (sheet, sample, at) in spot)
                    if (MathF.Abs((at - o.A).Dot(o.Way)) <= Touching && sheet.Way.Dot(o.Way) < Opposite && Covers(o, at)) Interlocked.Or(ref sheet.Backed, 1 << sample);
            }
        }
    }

    /// <summary>
    /// Leaves take the light of the ground (<see cref="ZoneNormals"/>). The fringe of a banner must not: the solid cloth above it is
    /// lit by its own side, and the two would differ in color. So what goes on from a solid sheet counts as cloth.
    /// </summary>
    private static void FindCloth(List<Sheet> paired, IEnumerable<MeshSurfaceData> solid)
    {
        var corners = new Dictionary<Vector3, List<Sheet>>();
        foreach (var sheet in paired)
            foreach (var corner in sheet.Corners)
                if (corners.TryGetValue(corner, out var there)) there.Add(sheet);
                else corners[corner] = [sheet];
        var open = new Queue<Sheet>();
        foreach (var other in solid.SelectMany(Sheets))
        {
            var shared = other.Corners.Where(corners.ContainsKey).ToList();
            if (shared.Count < 2) continue;
            foreach (var sheet in shared.SelectMany(c => corners[c]).GroupBy(s => s).Where(g => g.Count() > 1).Select(g => g.Key)) Join(sheet, other.Way);
        }
        while (open.TryDequeue(out var sheet))
            foreach (var next in sheet.Corners.SelectMany(c => corners[c])) Join(next, sheet.Way);

        void Join(Sheet sheet, Vector3 way)
        {
            if (sheet.Cloth || sheet.Way.Dot(way) < Along) return;
            sheet.Cloth = true;
            open.Enqueue(sheet);
        }
    }

    private static void Light(MeshSurfaceData part, List<Sheet> sheets)
    {
        var normals = MemoryMarshal.Cast<float, Vector3>(part.Normals.AsSpan());
        for (int t = 0; t < sheets.Count; t++)
            if (sheets[t].Cloth) normals.Slice(t * 3, 3).Fill(sheets[t].Way);
    }

    internal static IEnumerable<Sheet> Sheets(MeshSurfaceData s)
    {
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            Vector3 a = Point(s, i), b = Point(s, i + 1), c = Point(s, i + 2);
            var way = (b - a).Cross(c - a);
            if (way.LengthSquared() > 1e-12f) yield return new Sheet(s, i, a, b, c, way.Normalized());
        }
    }

    private static Vector3 Point(MeshSurfaceData s, int index)
    {
        int at = s.Indices[index] * 3;
        return new Vector3(s.Positions[at], s.Positions[at + 1], s.Positions[at + 2]);
    }

    /// <summary>Whether a place lies on a sheet.</summary>
    internal static bool Covers(Sheet o, Vector3 at)
    {
        if (MathF.Abs((at - o.A).Dot(o.Way)) > Touching) return false;
        return Inside(o.A, o.B) && Inside(o.B, o.C) && Inside(o.C, o.A);

        bool Inside(Vector3 from, Vector3 to) => (to - from).Cross(at - from).Dot(o.Way) >= -1e-3f * (to - from).Length();
    }

    private static (int, int, int) Key(Vector3 at, float size) => (Mathf.FloorToInt(at.X / size), Mathf.FloorToInt(at.Y / size), Mathf.FloorToInt(at.Z / size));

    internal static MeshSurfaceData Take(MeshSurfaceData s, List<int> triangles, int material)
    {
        int count = triangles.Count * 3;
        var (positions, normals, uvs) = (new float[count * 3], new float[count * 3], new float[count * 2]);
        for (int n = 0; n < count; n++)
        {
            int from = s.Indices[triangles[n / 3] + n % 3];
            Array.Copy(s.Positions, from * 3, positions, n * 3, 3);
            Array.Copy(s.Normals, from * 3, normals, n * 3, 3);
            Array.Copy(s.Uvs, from * 2, uvs, n * 2, 2);
        }
        return new MeshSurfaceData { MaterialId = material, Positions = positions, Normals = normals, Uvs = uvs, Indices = [.. Enumerable.Range(0, count)] };
    }
}
