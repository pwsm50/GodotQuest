using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck;

// The ground itself, as opposed to the treetops and roofs above it. docs/reference/zone-populations.md, "Treetops".
public sealed partial class WorldSession
{
    /// <summary>
    /// Triangles that hang together form a piece. The land of a zone is one or a few wide pieces. A tree, a house or a rock is a
    /// small one of its own, and the widest crowns measure 160 m. A piece that is almost as wide as land, but too detailed for a
    /// tree, can be a loose hill or a castle.
    /// </summary>
    private const float LandMeters = 200f, HillMeters = 100f;
    private const int HillTriangles = 400;

    internal enum Kind : byte { Thing, Land, Unsure }

    private Task<Kind[]>? _land;

    /// <summary>Looks for the land on another thread, because it takes a moment in a large zone.</summary>
    private void FindLand(Vector3[] faces)
    {
        var map = Map;
        _land = ContentRuntime.IsOpenCountry(ZoneCode) ? Task.Run(() => LandOf(faces, map.SampleHeight)) : null;
    }

    /// <summary>
    /// The height of the ground in the open: the highest solid surface that is part of the land. NaN where there is none,
    /// where it cannot be told, and in zones that are not open country. Knows nothing of water.
    /// </summary>
    /// <param name="hills">Takes what may be a loose hill for one, instead of answering NaN.</param>
    internal float OpenGround(float x, float z, bool hills = false)
    {
        if (_land?.Result is not { } land || _collisionFaces is not { } faces || !Map.Contains(x, z) || !_floorGrid.TryGetValue((Cell(x), Cell(z)), out var candidates)) return float.NaN;
        // The lid of the box can hang together with the land.
        float best = float.NaN, unsure = float.NaN, most = Map.SampleHeight(x, z, float.NaN) + 1.5f;
        foreach (int i in candidates)
        {
            var kind = land[i / 3];
            if (kind == Kind.Thing) continue;
            Vector3 a = faces[i], b = faces[i + 1], c = faces[i + 2];
            float whole = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z);
            if (MathF.Abs(whole) < 1e-6f) continue;
            float u = ((b.Z - c.Z) * (x - c.X) + (c.X - b.X) * (z - c.Z)) / whole, v = ((c.Z - a.Z) * (x - c.X) + (a.X - c.X) * (z - c.Z)) / whole;
            if (u < -.001f || v < -.001f || u + v > 1.001f) continue;
            float y = u * a.Y + v * b.Y + (1f - u - v) * c.Y;
            if (y > most) continue;
            if (kind == Kind.Land) { if (!(y <= best)) best = y; }
            else if (!(y <= unsure)) unsure = y;
        }
        return unsure <= best || float.IsNaN(unsure) ? best : hills ? unsure : float.NaN;
    }

    /// <summary>The bottom of the box around the zone, or the lowest floor of a zone without one.</summary>
    internal float Bottom => _collisionFaces is { Length: > 0 } faces ? faces.Min(f => f.Y) : float.NaN;

    /// <summary>The first surface above or below a place that is not a wall: its height, whether its upper side is the one to be seen, whether it is flat and broad like the box around a zone, and its triangle.</summary>
    internal (float Y, bool FacesUp, bool Broad, int Face)? NextSurface(Vector3 at, bool above)
    {
        if (_collisionFaces is not { } faces || !_floorGrid.TryGetValue((Cell(at.X), Cell(at.Z)), out var candidates)) return null;
        (float Y, bool FacesUp, bool Broad, int Face)? best = null;
        foreach (int i in candidates)
        {
            Vector3 a = faces[i], b = faces[i + 1], c = faces[i + 2], normal = (b - a).Cross(c - a);
            if (normal.Y * normal.Y < .05f * normal.LengthSquared()) continue;
            float whole = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z);
            if (MathF.Abs(whole) < 1e-9f) continue;
            float u = ((b.Z - c.Z) * (at.X - c.X) + (c.X - b.X) * (at.Z - c.Z)) / whole, v = ((c.Z - a.Z) * (at.X - c.X) + (a.X - c.X) * (at.Z - c.Z)) / whole;
            if (u < -.001f || v < -.001f || u + v > 1.001f) continue;
            float y = u * a.Y + v * b.Y + (1f - u - v) * c.Y;
            if (above ? y > at.Y && !(y >= best?.Y) : y <= at.Y && !(y <= best?.Y))
                best = (y, normal.Y < 0f, MathF.Abs(normal.Y) > 400f && normal.Y * normal.Y > .9999f * normal.LengthSquared(), i / 3); // The corners of a floor run clockwise, seen from above.
        }
        return best;
    }

    private float? _bottom;
    private bool? _landInPieces;

    /// <summary>In a few zones the triangles of much of the land don't hang together, so <see cref="OpenGround"/> knows only the rest.</summary>
    private bool LandInPieces => _landInPieces ??= UnknownLand() > .25f;

    private float UnknownLand()
    {
        const int steps = 40;
        int all = 0, unknown = 0;
        for (int i = 0; i < steps * steps; i++)
        {
            float x = Mathf.Lerp(Map.MinX, Map.MaxX, (i % steps + .5f) / steps), z = Mathf.Lerp(Map.MinZ, Map.MaxZ, (i / steps + .5f) / steps);
            if (float.IsNaN(Map.SampleHeight(x, z, float.NaN))) continue;
            all++;
            if (float.IsNaN(OpenGround(x, z, true))) unknown++;
        }
        return all == 0 ? 0f : (float)unknown / all;
    }

    /// <summary>In the open: whether a triangle belongs to a rock, a tree, a house or the like, and not to the land.</summary>
    internal bool IsLoose(int face) => _land?.Result is { } land && land[face] == Kind.Thing && !LandInPieces;

    /// <summary>
    /// The ground above a place that lies under it, where one sees the back of the ground and falls through. NaN for every other
    /// place, also in a cave or under a roof, because those have a ceiling.
    /// </summary>
    internal float GroundOver(float x, float y, float z)
    {
        if (NextSurface(new Vector3(x, y + 1f, z), true) is not { FacesUp: true } over) return float.NaN;
        // A loose rock or crown over a gap in the land is no ground to come up on: whoever passes there goes through it.
        if (IsLoose(over.Face)) return float.NaN;
        var under = NextSurface(new Vector3(x, y + .5f, z), false);
        if (under is { FacesUp: true } floor)
        {
            if (_land != null)
            {
                // In the open, a rock, a crown or a hut has only an upper side too, and someone inside one still stands on a floor.
                // The bottom of the box is no floor: it is flat, in triangles far broader than those of the land.
                if (!floor.Broad || MathF.Abs(OpenGround(x, z) - floor.Y) < .5f) return float.NaN;
            }
            else if (floor.Y > y - 1f || floor.Y > (_bottom ??= Bottom) + 1f) return float.NaN;
        }
        return over.Y;
    }

    /// <summary>Which triangles belong to the land, and which to trees, houses and other things on it.</summary>
    /// <param name="seen">The highest surface that one can see at a place.</param>
    internal static Kind[] LandOf(Vector3[] faces, Func<float, float, float, float> seen)
    {
        int count = faces.Length / 3;
        if (count == 0) return [];
        // Corners at the same place hold triangles together.
        var keys = new long[count * 3];
        var corners = new int[count * 3];
        for (int i = 0; i < keys.Length; i++)
        {
            static long Part(float v) => (long)MathF.Round(v * 20f) & 0x1FFFFF;
            keys[i] = Part(faces[i].X) << 42 | Part(faces[i].Y) << 21 | Part(faces[i].Z);
            corners[i] = i;
        }
        Array.Sort(keys, corners);
        var piece = new int[count];
        for (int i = 0; i < count; i++) piece[i] = i;
        int Find(int t)
        {
            while (piece[t] != t) t = piece[t] = piece[piece[t]];
            return t;
        }
        for (int i = 1; i < keys.Length; i++)
            if (keys[i] == keys[i - 1]) piece[Find(corners[i] / 3)] = Find(corners[i - 1] / 3);

        var low = new Vector2[count];
        var high = new Vector2[count];
        var hidden = new float[count];
        Array.Fill(low, new Vector2(float.MaxValue, float.MaxValue));
        Array.Fill(high, new Vector2(float.MinValue, float.MinValue));
        for (int t = 0; t < count; t++)
        {
            int p = Find(t);
            Vector3 a = faces[t * 3], b = faces[t * 3 + 1], c = faces[t * 3 + 2], middle = (a + b + c) / 3f, least = a.Min(b).Min(c), most = a.Max(b).Max(c);
            low[p] = low[p].Min(new Vector2(least.X, least.Z));
            high[p] = high[p].Max(new Vector2(most.X, most.Z));
            if (middle.Y > seen(middle.X, middle.Z, float.MaxValue) + 10f) hidden[p] += MathF.Abs((b - a).Cross(c - a).Y) / 2f;
        }
        // EverQuest shuts its zones in a box that nobody sees, with a lid above everything and a bottom below the land.
        const float lid = 10_000f;
        var sizes = new int[count];
        float bottom = float.MaxValue;
        for (int t = 0; t < count; t++) sizes[Find(t)]++;
        foreach (var corner in faces) bottom = MathF.Min(bottom, corner.Y);
        int main = Array.IndexOf(sizes, sizes.Max());
        var land = new Kind[count];
        for (int t = 0; t < count; t++)
        {
            int p = Find(t);
            var size = high[p] - low[p];
            float wide = MathF.Max(size.X, size.Y);
            if (p != main && hidden[p] >= lid || MathF.Max(faces[t * 3].Y, MathF.Max(faces[t * 3 + 1].Y, faces[t * 3 + 2].Y)) <= bottom + .5f) continue;
            land[t] = wide >= LandMeters ? Kind.Land : wide >= HillMeters && sizes[p] >= HillTriangles ? Kind.Unsure : Kind.Thing;
        }
        return land;
    }
}
