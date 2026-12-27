using System.Runtime.CompilerServices;
using Godot;

namespace CampCheck.World;

/// <summary>
/// How a wormhole bends light: rays traced through the space around it, after James, von Tunzelmann, Franklin and Thorne,
/// "Visualizing Interstellar's Wormhole" (2015). A tunnel of fixed width widens into flat space at both ends. It looks the
/// same from all sides, so the distance and one angle say everything, and the answers fit in a small picture.
/// Lengths are in radii of the tunnel. Positive distances are on the near side, negative ones on the far side.
/// </summary>
internal static class WormholePaths
{
    /// <summary>Half of the tunnel's length, and how gently it widens. A larger second number bends more of the view.</summary>
    internal const double HalfLength = .9, Widening = .5;
    private const int Rows = 192, Columns = 256;
    private static Task<Image>? _image;
    private static ImageTexture? _texture;

    /// <summary>Traces the rays, once, on another thread.</summary>
    internal static Task<Image> Prepare() => _image ??= EngineWork.RunQuietly(Trace);
    internal static bool Ready => _image is { IsCompletedSuccessfully: true };
    internal static ImageTexture Texture => _texture ??= ImageTexture.CreateFromImage(_image!.Result);

    // Rows are close together near the tunnel, where the view changes fastest.
    private static double DistanceOf(double v) { double t = 2 * v - 1; return 2.2 * t + 60 * t * t * t * t * t; }
    internal static float RowOf(float distance)
    {
        double low = 0, high = 1;
        for (int i = 0; i < 30; i++) { double mid = (low + high) / 2; if (DistanceOf(mid) < distance) low = mid; else high = mid; }
        return (float)((low * (Rows - 1) + .5) / Rows);
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private static (double Radius, double Slope) Shape(double l)
    {
        double past = Math.Abs(l) - HalfLength;
        if (past <= 0) return (1, 0);
        double x = 2 * past / (Math.PI * Widening), bend = Math.Atan(x);
        return (1 + Widening * (x * bend - .5 * Math.Log(1 + x * x)), 2 / Math.PI * bend * Math.Sign(l));
    }

    internal static float RadiusAt(float distance) => (float)Shape(distance).Radius;

    /// <summary>The distance at which a circle around the wormhole has this radius.</summary>
    internal static float DistanceFor(float radius)
    {
        double low = HalfLength, high = radius + 10;
        for (int i = 0; i < 40; i++) { double mid = (low + high) / 2; if (Shape(mid).Radius < radius) low = mid; else high = mid; }
        return (float)low;
    }

    /// <summary>Rays closer than this to the way ahead come out on the far side.</summary>
    internal static float EdgeAt(float distance)
    {
        double angle = Math.Asin(1 / Shape(distance).Radius);
        return (float)(distance >= 0 ? angle : Math.PI - angle);
    }

    /// <summary>
    /// Follows one ray. The result is the angle from the way ahead at which it ends: on the far side in that zone's own
    /// directions, on the near side in ours.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    internal static (bool Through, double Angle) Follow(double l, double angle)
    {
        double b = Shape(l).Radius * Math.Sin(angle), p = -Math.Cos(angle), turned = 0;
        for (int i = 0; i < 700; i++)
        {
            double step = .06 + .12 * Math.Max(0, Math.Abs(l) - HalfLength);
            var (r, s) = Shape(l);
            double half = step / 2, l2 = l + p * half, p2 = p + b * b * s / (r * r * r) * half;
            (r, s) = Shape(l2);
            l += p2 * step;
            p += b * b * s / (r * r * r) * step;
            turned += b / (r * r) * step;
            if (Math.Abs(l) > 90 && p * l > 0) break;
        }
        double end = turned + Math.Atan2(b / Shape(l).Radius, Math.Abs(p));
        return l < 0 ? (true, end) : (false, Math.PI - end);
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private static Image Trace()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var angles = new float[Rows * Columns * 2];
        for (int y = 0; y < Rows; y++)
        {
            double l = DistanceOf((double)y / (Rows - 1)), edge = EdgeAt((float)l);
            for (int x = 0; x < Columns; x++)
            {
                double u = Math.Min((double)x / (Columns - 1), .9985), rest = 1 - u, w = Math.Max((double)x / (Columns - 1), .0015);
                angles[y * Columns * 2 + x] = (float)Follow(l, edge * (1 - rest * rest * rest)).Angle;
                angles[y * Columns * 2 + Columns + x] = (float)Follow(l, edge + (Math.PI - edge) * w * w * w).Angle;
            }
        }
        GD.Print($"EverQuest: wormhole rays traced in {clock.ElapsedMilliseconds} ms");
        return Image.CreateFromData(Columns * 2, Rows, false, Image.Format.Rf, System.Runtime.InteropServices.MemoryMarshal.AsBytes(angles.AsSpan()).ToArray());
    }
}
