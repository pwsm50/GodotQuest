using System.Globalization;

namespace CampCheck.Converter;

/// <summary>Reads the collision OBJ written next to a zone and scales it into meters.</summary>
internal static class ObjReader
{
    public static float[] Load(string path, float unitScale, out int sourceTriangles)
    {
        var vertices = new List<(float X, float Y, float Z)>();
        var triangles = new List<float>(1 << 18);
        sourceTriangles = 0;
        foreach (string rawLine in File.ReadLines(path))
        {
            ReadOnlySpan<char> line = rawLine.AsSpan().Trim();
            if (line.Length < 2 || line[0] == '#') continue;
            if (line[0] == 'v' && (line.Length == 1 || char.IsWhiteSpace(line[1])))
            {
                var parts = SplitTokens(line);
                if (parts.Count >= 3 &&
                    float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float y) &&
                    float.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out float z))
                {
                    vertices.Add((x * unitScale, y * unitScale, z * unitScale));
                }
            }
            else if (line[0] == 'f' && (line.Length == 1 || char.IsWhiteSpace(line[1])))
            {
                var parts = SplitTokens(line);
                if (parts.Count < 4) continue;
                var face = new List<int>(parts.Count - 1);
                for (int i = 1; i < parts.Count; i++)
                {
                    ReadOnlySpan<char> token = parts[i].AsSpan();
                    int slash = token.IndexOf('/');
                    if (slash >= 0) token = token.Slice(0, slash);
                    if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int idx))
                    {
                        int resolved = idx < 0 ? vertices.Count + idx : idx - 1;
                        if (resolved >= 0 && resolved < vertices.Count) face.Add(resolved);
                    }
                }
                for (int i = 1; i + 1 < face.Count; i++)
                {
                    Append(triangles, vertices[face[0]]);
                    Append(triangles, vertices[face[i]]);
                    Append(triangles, vertices[face[i + 1]]);
                    sourceTriangles++;
                }
            }
        }
        return triangles.ToArray();
    }

    private static List<string> SplitTokens(ReadOnlySpan<char> line)
    {
        var parts = new List<string>();
        int start = -1;
        for (int i = 0; i <= line.Length; i++)
        {
            bool ws = i == line.Length || char.IsWhiteSpace(line[i]);
            if (!ws && start < 0) start = i;
            else if (ws && start >= 0)
            {
                parts.Add(line.Slice(start, i - start).ToString());
                start = -1;
            }
        }
        return parts;
    }

    private static void Append(List<float> list, (float X, float Y, float Z) v)
    {
        list.Add(v.X);
        list.Add(v.Y);
        list.Add(v.Z);
    }
}
