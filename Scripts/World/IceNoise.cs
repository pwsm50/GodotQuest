using Godot;

namespace CampCheck.World;

/// <summary>
/// The clouds, cracks and dents of dense ice, worked out once per game instead of anew for every pixel. Each look at one of the two
/// blocks of numbers gives the shader what took it four or more looks at plain noise. Smaller copies for far away keep it cheap there
/// too, and calm. docs/reference/crystal-ice.md
/// </summary>
internal static class IceNoise
{
    private const int Base = 64, Wide = 96;
    /// <summary>The steepest slope that fits into a byte. The shader has the same number.</summary>
    private const float Steepest = 8f;

    private static readonly Lazy<(Texture3D Inside, Texture3D Skin)> Both = new(Make);

    /// <summary>Red: clouds. Green: a crack runs where it crosses one half. Blue: where cracks break off. Alpha: more plain noise.</summary>
    internal static Texture3D Inside => Both.Value.Inside;

    /// <summary>Red, green, blue: the slope of the dents. Alpha: how worn the ice is.</summary>
    internal static Texture3D Skin => Both.Value.Skin;

    private static (Texture3D, Texture3D) Make()
    {
        long start = System.Environment.TickCount64;
        var plain = new float[Base * Base * Base];
        // The same noise as FireVolumes.Material gives to fire.
        using (var noise = new FastNoiseLite { Seed = 5, Frequency = .07f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 3 })
        {
            var slices = noise.GetSeamlessImage3D(Base, Base, Base, false, .3f, true);
            for (int z = 0; z < Base; z++)
            {
                var slice = slices[z].GetData();
                for (int i = 0; i < Base * Base; i++) plain[z * Base * Base + i] = slice[i] / 255f;
                slices[z].Dispose();
            }
        }
        // Fine grain is taken from a copy of half the size, or it would flicker from one number to the next.
        int half = Base / 2;
        var soft = new float[half * half * half];
        for (int i = 0; i < soft.Length; i++)
        {
            int x = i % half * 2, y = i / half % half * 2, z = i / half / half * 2;
            for (int k = 0; k < 8; k++) soft[i] += plain[((z + (k >> 2)) * Base + y + (k >> 1 & 1)) * Base + x + (k & 1)] / 8f;
        }
        float At(Vector3 at) => Look(plain, Base, at);
        float Fine(Vector3 at) => Look(soft, half, at);
        byte[] inside = new byte[Wide * Wide * Wide * 4], skin = new byte[inside.Length];
        Parallel.For(0, Wide, z =>
        {
            for (int y = 0; y < Wide; y++)
                for (int x = 0; x < Wide; x++)
                {
                    var at = new Vector3(x + .5f, y + .5f, z + .5f) / Wide;
                    int to = ((z * Wide + y) * Wide + x) * 4;
                    inside[to] = Byte(At(at + Vector3.One * .17f) * .65f + Fine(at * new Vector3(3, 4, 3)) * .35f);
                    inside[to + 1] = Byte(At(at + Vector3.One * .61f));
                    inside[to + 2] = Byte(At(at * new Vector3(1, 2, 1) + Vector3.One * .4f));
                    inside[to + 3] = Byte(At(at + new Vector3(.37f, .84f, .05f)));
                    const float Step = .01f;
                    for (int k = 0; k < 3; k++)
                    {
                        var way = Vector3.Zero;
                        way[k] = Step;
                        skin[to + k] = Byte((At(at + way) - At(at - way)) / (2f * Step) / Steepest * .5f + .5f);
                    }
                    skin[to + 3] = Byte(At(at) * .6f + Fine(at * 3f) * .4f);
                }
        });
        var made = (Texture(inside), Texture(skin));
        GD.Print($"EverQuest: the inside of the ice is worked out, {System.Environment.TickCount64 - start} ms");
        return made;
    }

    private static byte Byte(float v) => (byte)Math.Clamp(v * 255f + .5f, 0f, 255f);

    private static float Look(float[] all, int wide, Vector3 at)
    {
        at = at * wide - Vector3.One * .5f;
        int x = Mathf.FloorToInt(at.X), y = Mathf.FloorToInt(at.Y), z = Mathf.FloorToInt(at.Z), last = wide - 1; // wide is a power of two
        float u = at.X - x, v = at.Y - y, w = at.Z - z;
        int x0 = x & last, x1 = x + 1 & last;
        float Row(int y, int z)
        {
            int row = ((z & last) * wide + (y & last)) * wide;
            return all[row + x0] * (1f - u) + all[row + x1] * u;
        }
        return (Row(y, z) * (1f - v) + Row(y + 1, z) * v) * (1f - w) + (Row(y, z + 1) * (1f - v) + Row(y + 1, z + 1) * v) * w;
    }

    private static ImageTexture3D Texture(byte[] all)
    {
        var slices = new Godot.Collections.Array<Image>();
        for (int wide = Wide; ; wide /= 2)
        {
            int each = wide * wide * 4;
            for (int z = 0; z < wide; z++) slices.Add(Image.CreateFromData(wide, wide, false, Image.Format.Rgba8, all[(z * each)..((z + 1) * each)]));
            if (wide == 1) break;
            all = Halve(all, wide);
        }
        var texture = new ImageTexture3D();
        texture.Create(Image.Format.Rgba8, Wide, Wide, Wide, true, slices);
        foreach (var slice in slices) EngineWork.Release(slice);
        return texture;
    }

    private static byte[] Halve(byte[] all, int wide)
    {
        int half = wide / 2;
        var small = new byte[half * half * half * 4];
        for (int i = 0; i < small.Length; i++)
        {
            int c = i % 4, x = i / 4 % half * 2, y = i / 4 / half % half * 2, z = i / 4 / half / half * 2, sum = 4;
            for (int k = 0; k < 8; k++) sum += all[(((z + (k >> 2)) * wide + y + (k >> 1 & 1)) * wide + x + (k & 1)) * 4 + c];
            small[i] = (byte)(sum / 8);
        }
        return small;
    }
}
