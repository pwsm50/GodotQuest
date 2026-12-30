using System.Runtime.InteropServices;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Many leaves of EverQuest's trees are two sheets in one place, back to back, because EverQuest draws each from its front only. The
/// game draws every leaf of a swaying tree from both sides with the same light, so the second sheet changes no pixel and only costs time.
/// </summary>
internal static class TwinLeaves
{
    /// <summary>Drops every second sheet that has the same corners, picture, light and sway as the first. Returns how many there were.</summary>
    internal static int Drop(List<MeshSurfaceData>[] cells, Predicate<int> cutout)
    {
        int dropped = 0;
        Parallel.For(0, cells.Length, c =>
        {
            foreach (var s in cells[c]) if (s.Sway.Length > 0 && cutout(s.MaterialId)) Interlocked.Add(ref dropped, Drop(s));
        });
        return dropped;
    }

    internal static int Drop(MeshSurfaceData s)
    {
        var points = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
        var ways = MemoryMarshal.Cast<float, Vector3>(s.Normals.AsSpan());
        var known = new Dictionary<(Vector3, Vector3, Vector3), int>();
        var left = new List<int>(s.Indices.Length);
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            Span<int> corners = [s.Indices[i], s.Indices[i + 1], s.Indices[i + 2]];
            // Whichever corner it starts with, and whichever way around.
            for (int a = 0; a < 2; a++) for (int b = 0; b < 2 - a; b++) if (Before(points[corners[b + 1]], points[corners[b]])) (corners[b], corners[b + 1]) = (corners[b + 1], corners[b]);
            var key = (points[corners[0]], points[corners[1]], points[corners[2]]);
            if (known.TryGetValue(key, out int first))
            {
                bool same = true;
                Span<int> others = [s.Indices[first], s.Indices[first + 1], s.Indices[first + 2]];
                foreach (int corner in corners)
                {
                    int twin = -1;
                    foreach (int other in others) if (points[other] == points[corner]) twin = other;
                    same &= twin >= 0 && Alike(s.Uvs, twin, corner, 2, .001f) && Alike(s.Sway, twin, corner, 2, .001f) && (ways.Length == 0 || ways[twin].Dot(ways[corner]) > .999f);
                }
                if (same) continue;
            }
            else known[key] = i;
            left.AddRange([s.Indices[i], s.Indices[i + 1], s.Indices[i + 2]]);
        }
        int gone = (s.Indices.Length - left.Count) / 3;
        if (gone > 0) s.Indices = left.ToArray();
        return gone;
    }

    private static bool Before(Vector3 a, Vector3 b) => a.X != b.X ? a.X < b.X : a.Y != b.Y ? a.Y < b.Y : a.Z < b.Z;

    private static bool Alike(float[] all, int a, int b, int each, float most)
    {
        if (all.Length == 0) return true;
        for (int i = 0; i < each; i++) if (MathF.Abs(all[a * each + i] - all[b * each + i]) > most) return false;
        return true;
    }
}
