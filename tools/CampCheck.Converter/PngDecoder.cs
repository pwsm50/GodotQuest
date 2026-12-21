using System.Buffers.Binary;
using System.IO.Compression;

namespace CampCheck.Converter;

internal sealed class DecodedPng
{
    public int Width { get; init; }
    public int Height { get; init; }
    public byte[] Rgba { get; init; } = Array.Empty<byte>();
}

/// <summary>
/// Small PNG reader for the 8-bit, non-interlaced images the EQ extractor writes. Supports gray, RGB,
/// palette, gray+alpha and RGBA. Unsupported PNGs return false and the runtime falls back to Godot's loader.
/// </summary>
internal static class PngDecoder
{
    private static readonly byte[] Signature = { 137, 80, 78, 71, 13, 10, 26, 10 };

    public static bool TryDecode(byte[] png, int maxDimension, out DecodedPng? result, out string error)
    {
        result = null;
        error = "";
        try
        {
            if (png.Length < 33 || !png.AsSpan(0, 8).SequenceEqual(Signature))
            {
                error = "not a PNG";
                return false;
            }

            int width = 0, height = 0, bitDepth = 0, colorType = 0, interlace = 0;
            byte[]? palette = null;
            byte[]? transparency = null;
            using var idat = new MemoryStream();
            int offset = 8;
            bool sawHeader = false;
            while (offset + 12 <= png.Length)
            {
                int length = (int)BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(offset, 4));
                string type = System.Text.Encoding.ASCII.GetString(png, offset + 4, 4);
                int dataStart = offset + 8;
                if (length < 0 || dataStart + length + 4 > png.Length)
                {
                    error = "truncated chunk";
                    return false;
                }
                ReadOnlySpan<byte> data = png.AsSpan(dataStart, length);
                if (type == "IHDR")
                {
                    if (length < 13) { error = "short IHDR"; return false; }
                    width = (int)BinaryPrimitives.ReadUInt32BigEndian(data.Slice(0, 4));
                    height = (int)BinaryPrimitives.ReadUInt32BigEndian(data.Slice(4, 4));
                    bitDepth = data[8];
                    colorType = data[9];
                    int compression = data[10];
                    int filter = data[11];
                    interlace = data[12];
                    if (compression != 0 || filter != 0) { error = "bad PNG compression/filter"; return false; }
                    sawHeader = true;
                }
                else if (type == "PLTE") palette = data.ToArray();
                else if (type == "tRNS") transparency = data.ToArray();
                else if (type == "IDAT") idat.Write(data);
                else if (type == "IEND") break;
                offset = dataStart + length + 4;
            }

            if (!sawHeader || width <= 0 || height <= 0 || width > 16384 || height > 16384)
            {
                error = "bad PNG header";
                return false;
            }
            if (bitDepth != 8 || interlace != 0)
            {
                error = $"unsupported PNG (bit depth {bitDepth}, interlace {interlace})";
                return false;
            }
            int channels = colorType switch { 0 => 1, 2 => 3, 3 => 1, 4 => 2, 6 => 4, _ => 0 };
            if (channels == 0) { error = $"unsupported PNG color type {colorType}"; return false; }
            if (colorType == 3 && (palette == null || palette.Length < 3)) { error = "palette PNG without PLTE"; return false; }

            int rowBytes = checked(width * channels);
            int rawSize = checked((rowBytes + 1) * height);
            byte[] raw = new byte[rawSize];
            idat.Position = 0;
            using (var z = new ZLibStream(idat, CompressionMode.Decompress))
            {
                int read = 0;
                while (read < raw.Length)
                {
                    int n = z.Read(raw, read, raw.Length - read);
                    if (n <= 0) break;
                    read += n;
                }
                if (read != raw.Length) { error = "short PNG image data"; return false; }
            }

            byte[] pixels = new byte[rowBytes * height];
            int bpp = channels;
            for (int y = 0; y < height; y++)
            {
                int src = y * (rowBytes + 1);
                int filter = raw[src++];
                int dstRow = y * rowBytes;
                int prevRow = dstRow - rowBytes;
                for (int x = 0; x < rowBytes; x++)
                {
                    byte value = raw[src + x];
                    int a = x >= bpp ? pixels[dstRow + x - bpp] : 0;
                    int b = y > 0 ? pixels[prevRow + x] : 0;
                    int c = (x >= bpp && y > 0) ? pixels[prevRow + x - bpp] : 0;
                    int add = filter switch
                    {
                        0 => 0,
                        1 => a,
                        2 => b,
                        3 => (a + b) >> 1,
                        4 => Paeth(a, b, c),
                        _ => throw new InvalidDataException("bad PNG filter"),
                    };
                    pixels[dstRow + x] = unchecked((byte)(value + add));
                }
            }
            _ = bpp;

            int outW = width, outH = height;
            byte[] rgba = new byte[checked(width * height * 4)];
            for (int i = 0, count = width * height; i < count; i++)
            {
                int o = i * 4;
                switch (colorType)
                {
                    case 0:
                        rgba[o] = rgba[o + 1] = rgba[o + 2] = pixels[i];
                        rgba[o + 3] = 255;
                        break;
                    case 2:
                        rgba[o] = pixels[i * 3];
                        rgba[o + 1] = pixels[i * 3 + 1];
                        rgba[o + 2] = pixels[i * 3 + 2];
                        rgba[o + 3] = 255;
                        break;
                    case 3:
                    {
                        int pi = Math.Min(pixels[i], palette!.Length / 3 - 1) * 3;
                        rgba[o] = palette[pi];
                        rgba[o + 1] = palette[pi + 1];
                        rgba[o + 2] = palette[pi + 2];
                        rgba[o + 3] = transparency != null && pixels[i] < transparency.Length ? transparency[pixels[i]] : (byte)255;
                        break;
                    }
                    case 4:
                        rgba[o] = rgba[o + 1] = rgba[o + 2] = pixels[i * 2];
                        rgba[o + 3] = pixels[i * 2 + 1];
                        break;
                    default:
                        rgba[o] = pixels[i * 4];
                        rgba[o + 1] = pixels[i * 4 + 1];
                        rgba[o + 2] = pixels[i * 4 + 2];
                        rgba[o + 3] = pixels[i * 4 + 3];
                        break;
                }
            }

            if (maxDimension > 0 && Math.Max(width, height) > maxDimension)
            {
                int factor = (Math.Max(width, height) + maxDimension - 1) / maxDimension;
                outW = Math.Max(1, width / factor);
                outH = Math.Max(1, height / factor);
                byte[] smaller = new byte[outW * outH * 4];
                for (int y = 0; y < outH; y++)
                {
                    for (int x = 0; x < outW; x++)
                    {
                        int r = 0, g = 0, b = 0, a = 0, n = 0;
                        for (int dy = 0; dy < factor; dy++)
                        {
                            int sy = y * factor + dy;
                            if (sy >= height) continue;
                            for (int dx = 0; dx < factor; dx++)
                            {
                                int sx = x * factor + dx;
                                if (sx >= width) continue;
                                int si = (sy * width + sx) * 4;
                                r += rgba[si];
                                g += rgba[si + 1];
                                b += rgba[si + 2];
                                a += rgba[si + 3];
                                n++;
                            }
                        }
                        int di = (y * outW + x) * 4;
                        smaller[di] = (byte)(r / n);
                        smaller[di + 1] = (byte)(g / n);
                        smaller[di + 2] = (byte)(b / n);
                        smaller[di + 3] = (byte)(a / n);
                    }
                }
                rgba = smaller;
            }

            result = new DecodedPng { Width = outW, Height = outH, Rgba = rgba };
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    private static int Paeth(int a, int b, int c)
    {
        int p = a + b - c;
        int pa = Math.Abs(p - a);
        int pb = Math.Abs(p - b);
        int pc = Math.Abs(p - c);
        if (pa <= pb && pa <= pc) return a;
        return pb <= pc ? b : c;
    }
}
