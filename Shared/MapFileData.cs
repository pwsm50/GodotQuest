namespace CampCheck.Shared;

/// <summary>Top-down zone height grid and shaded map pixels, baked by the converter.</summary>
public sealed class MapFileData
{
    public int Width { get; set; }
    public int Height { get; set; }
    public float MinX { get; set; }
    public float MinZ { get; set; }
    public float MaxX { get; set; }
    public float MaxZ { get; set; }
    public float MinHeight { get; set; }
    public float MaxHeight { get; set; }
    /// <summary>Row-major float heights. NaN means no geometry in that pixel.</summary>
    public float[] Heights { get; set; } = Array.Empty<float>();
    /// <summary>Row-major RGBA8 shaded map image, Width * Height * 4 bytes.</summary>
    public byte[] Rgba { get; set; } = Array.Empty<byte>();

    public bool Contains(float x, float z)
    {
        return x >= MinX && x <= MaxX && z >= MinZ && z <= MaxZ;
    }

    public bool TryMapToUnit(float x, float z, out float u, out float v)
    {
        float w = MaxX - MinX;
        float d = MaxZ - MinZ;
        u = w > 1e-5f ? (x - MinX) / w : 0.5f;
        v = d > 1e-5f ? (z - MinZ) / d : 0.5f;
        return u >= 0f && u <= 1f && v >= 0f && v <= 1f;
    }

    /// <summary>Samples the baked height grid with bilinear filtering, falling back to nearby valid pixels.</summary>
    public float SampleHeight(float x, float z, float fallback)
    {
        if (Width <= 0 || Height <= 0 || (_small?.Length ?? Heights.Length) < Width * Height) return fallback;

        float spanX = MaxX - MinX;
        float spanZ = MaxZ - MinZ;
        float fx = spanX > 1e-5f ? (x - MinX) / spanX * Width - 0.5f : 0f;
        float fz = spanZ > 1e-5f ? (z - MinZ) / spanZ * Height - 0.5f : 0f;
        int x0 = (int)MathF.Floor(fx);
        int z0 = (int)MathF.Floor(fz);
        float tx = fx - x0;
        float tz = fz - z0;

        float h00 = HeightAt(x0, z0);
        float h10 = HeightAt(x0 + 1, z0);
        float h01 = HeightAt(x0, z0 + 1);
        float h11 = HeightAt(x0 + 1, z0 + 1);
        if (!float.IsNaN(h00) && !float.IsNaN(h10) && !float.IsNaN(h01) && !float.IsNaN(h11))
        {
            float a = h00 + (h10 - h00) * tx;
            float b = h01 + (h11 - h01) * tx;
            return a + (b - a) * tz;
        }

        int cx = (int)MathF.Round(fx);
        int cz = (int)MathF.Round(fz);
        for (int radius = 0; radius <= 12; radius++)
        {
            float best = float.NaN;
            float bestDist = float.MaxValue;
            for (int dz = -radius; dz <= radius; dz++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    if (radius > 0 && Math.Abs(dx) != radius && Math.Abs(dz) != radius) continue;
                    float h = HeightAt(cx + dx, cz + dz);
                    if (float.IsNaN(h)) continue;
                    float d = dx * dx + dz * dz;
                    if (d < bestDist)
                    {
                        bestDist = d;
                        best = h;
                    }
                }
            }
            if (!float.IsNaN(best)) return best;
        }
        return fallback;
    }

    private float HeightAt(int x, int z)
    {
        if (x < 0 || z < 0 || x >= Width || z >= Height) return float.NaN;
        if (_small is not { } small) return Heights[z * Width + x];
        return small[z * Width + x] is var step && step == ushort.MaxValue ? float.NaN : MinHeight + step * _step;
    }

    private ushort[]? _small;
    private float _step;

    /// <summary>Keeps the heights in half the memory, for a server with many zones. They are then a few centimeters off at most, and <see cref="Heights"/> is empty.</summary>
    public void Shrink()
    {
        if (_small != null || Heights.Length < Width * Height) return;
        float low = float.MaxValue, high = float.MinValue;
        foreach (float h in Heights) if (float.IsFinite(h)) (low, high) = (MathF.Min(low, h), MathF.Max(high, h));
        if (low > high) return;
        (MinHeight, MaxHeight, _step) = (low, high, MathF.Max((high - low) / (ushort.MaxValue - 1), 1e-6f));
        var small = new ushort[Heights.Length];
        for (int i = 0; i < small.Length; i++) small[i] = float.IsFinite(Heights[i]) ? (ushort)MathF.Round((Heights[i] - low) / _step) : ushort.MaxValue;
        (_small, Heights) = (small, Array.Empty<float>());
    }
}
