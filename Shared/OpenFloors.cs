namespace CampCheck.Shared;

/// <summary>
/// EverQuest draws a surface from its front only, and some floors have no ceiling modelled under them. North Freeport's
/// balcony over the underground pool is one: from the pool you looked straight through it. This gives such a floor its
/// own underside, and a ceiling that shows from above its own top.
/// </summary>
public static class OpenFloors
{
    private const float Touching = 0.02f, Room = 0.5f, MinSlope = 0.2f, Bucket = 4f, Largest = 256f;
    private static readonly (float A, float B, float C)[] Samples = [(1 / 3f, 1 / 3f, 1 / 3f), (.8f, .1f, .1f), (.1f, .8f, .1f), (.1f, .1f, .8f)];

    private readonly record struct Sheet(int Surface, int First, float Ax, float Ay, float Az, float Bx, float By, float Bz, float Cx, float Cy, float Cz, bool Up, bool Solid)
    {
        public bool HeightAt(float x, float z, out float y)
        {
            float area = (Bx - Ax) * (Cz - Az) - (Cx - Ax) * (Bz - Az);
            float b = ((x - Ax) * (Cz - Az) - (Cx - Ax) * (z - Az)) / area, c = ((Bx - Ax) * (z - Az) - (x - Ax) * (Bz - Az)) / area;
            y = Ay + b * (By - Ay) + c * (Cy - Ay);
            return b >= -1e-4f && c >= -1e-4f && b + c <= 1.0001f;
        }
    }

    /// <summary>
    /// Adds the missing sides to one cell's surfaces and returns how many triangles that took. Behind a closed surface,
    /// the next one shows its back, as the two enclose something solid. If the next one shows its front, there is a room
    /// in between, and whoever stands there would look through. A skylight is meant to be looked through, so what lies
    /// behind glass that shows only toward the room stays open. Water shows both ways, and does not count as glass.
    /// </summary>
    /// <param name="solid">Which materials are drawn from the front only. The others already show from both sides.</param>
    public static int Close(List<MeshSurfaceData> surfaces, Predicate<int> solid)
    {
        var sheets = new List<Sheet>();
        for (int s = 0; s < surfaces.Count; s++)
        {
            bool front = solid(surfaces[s].MaterialId);
            float[] p = surfaces[s].Positions;
            int[] index = surfaces[s].Indices;
            for (int t = 0; t + 2 < index.Length; t += 3)
            {
                int a = index[t] * 3, b = index[t + 1] * 3, c = index[t + 2] * 3;
                float ux = p[b] - p[a], uy = p[b + 1] - p[a + 1], uz = p[b + 2] - p[a + 2], vx = p[c] - p[a], vy = p[c + 1] - p[a + 1], vz = p[c + 2] - p[a + 2];
                float nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx, length = MathF.Sqrt(nx * nx + ny * ny + nz * nz);
                if (length < 1e-6f || MathF.Abs(ny) < MinSlope * length) continue;
                // A few zones have a sheet of many kilometres around them. The converter leaves that in one piece.
                if (MathF.Max(MathF.Abs(ux), MathF.Max(MathF.Abs(vx), MathF.Abs(ux - vx))) > Largest || MathF.Max(MathF.Abs(uz), MathF.Max(MathF.Abs(vz), MathF.Abs(uz - vz))) > Largest) continue;
                sheets.Add(new Sheet(s, t, p[a], p[a + 1], p[a + 2], p[b], p[b + 1], p[b + 2], p[c], p[c + 1], p[c + 2], ny > 0, front));
            }
        }

        var columns = new Dictionary<(int, int), List<int>>();
        for (int i = 0; i < sheets.Count; i++)
        {
            var s = sheets[i];
            for (int x = At(MathF.Min(s.Ax, MathF.Min(s.Bx, s.Cx))); x <= At(MathF.Max(s.Ax, MathF.Max(s.Bx, s.Cx))); x++)
                for (int z = At(MathF.Min(s.Az, MathF.Min(s.Bz, s.Cz))); z <= At(MathF.Max(s.Az, MathF.Max(s.Bz, s.Cz))); z++)
                {
                    if (!columns.TryGetValue((x, z), out var column)) columns[(x, z)] = column = [];
                    column.Add(i);
                }
        }

        var open = new Dictionary<int, List<int>>();
        int added = 0;
        for (int i = 0; i < sheets.Count; i++)
        {
            if (!sheets[i].Solid || !IsOpen(i)) continue;
            if (!open.TryGetValue(sheets[i].Surface, out var list)) open[sheets[i].Surface] = list = [];
            list.Add(sheets[i].First);
            added++;
        }
        foreach (var (s, triangles) in open) surfaces[s] = WithBacks(surfaces[s], triangles);
        return added;

        static int At(float v) => (int)MathF.Floor(v / Bucket);

        bool IsOpen(int i)
        {
            var s = sheets[i];
            bool open = false;
            foreach (var (a, b, c) in Samples)
            {
                float x = a * s.Ax + b * s.Bx + c * s.Cx, y = a * s.Ay + b * s.By + c * s.Cy, z = a * s.Az + b * s.Bz + c * s.Cz;
                if (!columns.TryGetValue((At(x), At(z)), out var column)) continue;
                float nearest = float.MaxValue, glass = float.MaxValue, water = float.MaxValue;
                bool front = false;
                foreach (int j in column)
                {
                    var o = sheets[j];
                    if (j == i || !o.HeightAt(x, z, out float height)) continue;
                    float behind = s.Up ? y - height : height - y;
                    // Another surface back to back with this one is its other side. A second one would flicker against it.
                    if (o.Solid && MathF.Abs(behind) < Touching && o.Up != s.Up) return false;
                    if (!o.Solid)
                    {
                        if (behind < 0) continue;
                        if (o.Up == s.Up) water = MathF.Min(water, behind);
                        else glass = MathF.Min(glass, behind);
                        continue;
                    }
                    if (behind < Touching || behind > nearest + Touching) continue;
                    bool shows = o.Up == s.Up;
                    front = behind < nearest - Touching ? shows : front && shows;
                    nearest = MathF.Min(nearest, behind);
                }
                if (glass < nearest && glass < water - Touching) return false;
                open |= front && nearest > Room;
            }
            return open;
        }
    }

    private static MeshSurfaceData WithBacks(MeshSurfaceData s, List<int> triangles)
    {
        int first = s.VertexCount, count = triangles.Count * 3;
        var positions = new float[(first + count) * 3];
        var normals = new float[(first + count) * 3];
        var uvs = new float[(first + count) * 2];
        var indices = new int[s.Indices.Length + count];
        s.Positions.CopyTo(positions, 0);
        s.Normals.CopyTo(normals, 0);
        s.Uvs.CopyTo(uvs, 0);
        s.Indices.CopyTo(indices, 0);
        int v = first, at = s.Indices.Length;
        foreach (int t in triangles)
            for (int corner = 2; corner >= 0; corner--, v++)
            {
                int from = s.Indices[t + corner];
                for (int k = 0; k < 3; k++)
                {
                    positions[v * 3 + k] = s.Positions[from * 3 + k];
                    normals[v * 3 + k] = -s.Normals[from * 3 + k];
                }
                uvs[v * 2] = s.Uvs[from * 2];
                uvs[v * 2 + 1] = s.Uvs[from * 2 + 1];
                indices[at++] = v;
            }
        return new MeshSurfaceData { MaterialId = s.MaterialId, Positions = positions, Normals = normals, Uvs = uvs, Indices = indices };
    }
}
