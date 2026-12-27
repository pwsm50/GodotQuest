using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Takes the painted rainbows out of a zone, and out of the objects placed in it, and hangs a soft band of light where it stood. The arc and the colours
/// are measured from the picture itself, so the band bends where the picture does, whatever its size or tilt.
/// </summary>
internal sealed partial class RainbowVolumes
{
    // The only rainbow of all eras: the great arc in the Plane of Air, and the teleporter there. Zone and object archives were searched by colour.
    [GeneratedRegex(@"^poarnbow501(\.\w+)?$")]
    private static partial Regex Card();

    /// <summary>A flat picture in the world: Middle is halfway along its lower edge, Across half its width, Up its height.</summary>
    internal readonly record struct Bow(Vector3 Middle, Vector3 Across, Vector3 Up, Image Picture)
    {
        public Vector3 At(float u, float v) => Middle + Across * (u * 2 - 1) + Up * (1 - v);
    }

    internal readonly record struct Corner(Vector3 At, Vector2 Uv);
    private readonly record struct Tri(Corner A, Corner B, Corner C, Image Picture);

    /// <summary>Leaves the painted rainbow in place, to compare with it.</summary>
    internal static bool KeepPainted => OS.GetEnvironment("CAMP_CHECK_PAINTED_RAINBOW") == "1";

    private readonly Dictionary<int, Image> _pictures = new();
    private readonly List<Tri> _cards = new();

    internal List<Bow> Bows { get; } = new();
    internal int CardTriangles => _cards.Count;

    internal static bool IsRainbow(string material, string zone = "") => Card().IsMatch(FireVolumes.Clean(material, zone));

    internal void Register(MaterialMeta meta, Texture2D? painted, string zone)
    {
        if (!IsRainbow(meta.Name, zone) || painted?.GetImage() is not { } picture || picture.IsEmpty()) return;
        if (picture.IsCompressed()) picture.Decompress();
        _pictures[meta.Id] = picture;
    }

    /// <summary>True when the surface is a painted rainbow and must not be drawn. Called once per cell surface, off the main thread.</summary>
    internal bool Take(MeshSurfaceData s)
    {
        if (!_pictures.TryGetValue(s.MaterialId, out var picture)) return false;
        Corner Of(int v) => new(FireVolumes.At(s, v), new Vector2(s.Uvs[v * 2], s.Uvs[v * 2 + 1]));
        for (int i = 0; i + 2 < s.Indices.Length; i += 3) _cards.Add(new Tri(Of(s.Indices[i]), Of(s.Indices[i + 1]), Of(s.Indices[i + 2]), picture));
        return !KeepPainted;
    }

    /// <summary>Work out where each picture hangs. Call once, after every cell has been taken.</summary>
    internal void Solve()
    {
        foreach (var t in _cards) Place(Bows, t.A, t.B, t.C, t.Picture);
    }

    /// <summary>Where the picture hangs that this triangle is part of. The other half of the picture, and its back, are the same rainbow.</summary>
    internal static void Place(List<Bow> bows, Corner a, Corner b, Corner c, Image picture)
    {
        Vector2 e1 = b.Uv - a.Uv, e2 = c.Uv - a.Uv;
        float det = e1.Cross(e2);
        if (MathF.Abs(det) < 1e-6f) return;
        Vector3 d1 = b.At - a.At, d2 = c.At - a.At;
        Vector3 du = (d1 * e2.Y - d2 * e1.Y) / det, dv = (d2 * e1.X - d1 * e2.X) / det;
        var from = new Vector2(.5f, 1) + ((a.Uv + b.Uv + c.Uv) / 3).Floor() - a.Uv;
        var bow = new Bow(a.At + du * from.X + dv * from.Y, du * .5f, -dv, picture);
        if (!bows.Exists(o => o.Middle.DistanceTo(bow.Middle) < bow.Up.Length() * .1f)) bows.Add(bow);
    }

    private const int Angles = 256, Shades = 256, FieldWide = 256, FieldTall = 128;
    /// <summary>How far past its edges the band is looked up, in band widths. The soft edge of the paint lies there.</summary>
    internal const float Spill = .3f;

    /// <summary>
    /// The picture as a path: for each direction from the middle of the lower edge, where the band begins and ends and how strong it is there,
    /// and the colours from the inner edge to the outer. Lengths are in picture widths.
    /// </summary>
    internal sealed record Path(float Middle, float Aspect, float[] Inner, float[] Outer, float[] Strength, Color[] Colours)
    {
        public float Band => Inner.Zip(Outer, (a, b) => b - a).Average();

        /// <summary>Where a point of the picture lies across the band, 0 at the inner edge and 1 at the outer, and how strong the band is there.</summary>
        public (float Across, float Strength) Find(float u, float v)
        {
            float x = u - Middle, y = MathF.Max(0, (1 - v) * Aspect);
            float a = Math.Clamp(MathF.Atan2(y, x) / MathF.PI, 0, 1) * (Angles - 1);
            int i = Math.Min((int)a, Angles - 2);
            float Mix(float[] of) => Mathf.Lerp(of[i], of[i + 1], a - i);
            float inner = Mix(Inner);
            return ((MathF.Sqrt(x * x + y * y) - inner) / (Mix(Outer) - inner), Mix(Strength));
        }

        public Color Shade(float across)
        {
            float at = Math.Clamp((across + Spill) / (1 + 2 * Spill), 0, 1) * (Shades - 1);
            int i = Math.Min((int)at, Shades - 2);
            return Colours[i].Lerp(Colours[i + 1], at - i);
        }
    }

    // The picture has a black background, so how bright it is says how much rainbow there is.
    internal static float Glow(Color c) => MathF.Max(c.R, MathF.Max(c.G, c.B)) * c.A;

    internal static Path Trace(Image picture, float aspect)
    {
        int w = picture.GetWidth(), h = picture.GetHeight();
        if (picture.GetFormat() != Image.Format.Rgba8 || picture.HasMipmaps())
        {
            picture = (Image)picture.Duplicate();
            picture.ClearMipmaps();
            picture.Convert(Image.Format.Rgba8);
        }
        byte[] bytes = picture.GetData();
        Color Pixel(int x, int y) { int i = (y * w + x) * 4; return new Color(bytes[i] / 255f, bytes[i + 1] / 255f, bytes[i + 2] / 255f, bytes[i + 3] / 255f); }
        Color At(float u, float v)
        {
            float x = u * w - .5f, y = v * h - .5f;
            if (x < 0 || y < 0 || x > w - 1 || y > h - 1) return new Color(0, 0, 0, 0);
            int i = Math.Min((int)x, w - 2), j = Math.Min((int)y, h - 2);
            return Pixel(i, j).Lerp(Pixel(i + 1, j), x - i).Lerp(Pixel(i, j + 1).Lerp(Pixel(i + 1, j + 1), x - i), y - j);
        }
        // Halfway between the feet, which stand on the lower edge.
        float left = 1, right = 0;
        for (int y = h / 2; y < h; y += 4)
            for (int x = 0; x < w; x++)
                if (Glow(Pixel(x, y)) > .4f) { left = MathF.Min(left, (x + .5f) / w); right = MathF.Max(right, (x + .5f) / w); }
        float middle = right > left ? (left + right) * .5f : .5f;

        const int Along = 600;
        float far = MathF.Sqrt(.25f + aspect * aspect);
        Vector2 Point(int angle, float r)
        {
            float a = MathF.PI * angle / (Angles - 1);
            return new Vector2(middle + MathF.Cos(a) * r, 1 - MathF.Sin(a) * r / aspect);
        }
        float[] inner = new float[Angles], outer = new float[Angles], strength = new float[Angles];
        for (int a = 0; a < Angles; a++)
        {
            var glow = new float[Along];
            for (int i = 0; i < Along; i++) { var p = Point(a, far * i / Along); glow[i] = Glow(At(p.X, p.Y)); }
            float peak = strength[a] = glow.Max();
            if (peak < .25f) continue;
            float Edge(int i, int step) => i - step + step * (peak * .5f - glow[i - step]) / (glow[i] - glow[i - step]);
            int first = Math.Max(1, Array.FindIndex(glow, g => g > peak * .5f)), last = Math.Min(Along - 2, Array.FindLastIndex(glow, g => g > peak * .5f));
            (inner[a], outer[a]) = (Edge(first, 1) * far / Along, Edge(last, -1) * far / Along);
        }
        // The feet fade away before the lowest directions. There the band goes on as it last was.
        int from = Array.FindIndex(outer, o => o > 0), to = Array.FindLastIndex(outer, o => o > 0);
        if (from < 0) throw new System.IO.InvalidDataException("There is no rainbow in the picture.");
        for (int a = 0; a < Angles; a++)
            if (a < from || a > to) (inner[a], outer[a]) = (inner[Math.Clamp(a, from, to)], outer[Math.Clamp(a, from, to)]);
        float[] Smooth(float[] of) => Enumerable.Range(0, Angles).Select(i => Enumerable.Range(-2, 5).Average(k => of[Math.Clamp(i + k, 0, Angles - 1)])).ToArray();
        float most = strength.Max();
        (inner, outer, strength) = (Smooth(inner), Smooth(outer), Smooth(strength.Select(s => s / most).ToArray()));

        var colours = new Color[Shades];
        for (int i = 0; i < Shades; i++)
        {
            float across = -Spill + (1 + 2 * Spill) * i / (Shades - 1);
            var sum = new Color(0, 0, 0, 0);
            float count = 0;
            for (int a = 0; a < Angles; a++)
            {
                if (strength[a] < .9f) continue;
                var p = Point(a, Mathf.Lerp(inner[a], outer[a], across));
                var c = At(p.X, p.Y);
                float glow = Glow(c);
                sum += new Color(c.R * c.A, c.G * c.A, c.B * c.A, glow);
                count++;
            }
            sum /= MathF.Max(count, 1);
            float full = MathF.Max(sum.R, MathF.Max(sum.G, sum.B));
            colours[i] = full < .004f ? new Color(0, 0, 0, 0) : new Color(sum.R / full, sum.G / full, sum.B / full, MathF.Min(1, sum.A / most));
        }
        // Past the last paint the colour stays that of the edge, so that no dark rim blends in.
        int low = Array.FindIndex(colours, c => c.A > .1f), high = Array.FindLastIndex(colours, c => c.A > .1f);
        for (int i = 0; i < Shades; i++)
            if (i < low || i > high) colours[i] = new Color(colours[Math.Clamp(i, low, high)], colours[i].A);
        colours[0].A = colours[^1].A = 0;
        return new Path(middle, aspect, inner, outer, strength, colours);
    }

    private static ImageTexture Table(int wide, int tall, Image.Format format, float[] values) =>
        ImageTexture.CreateFromImage(Image.CreateFromData(wide, tall, false, format, System.Runtime.InteropServices.MemoryMarshal.AsBytes<float>(values).ToArray()));

    /// <summary>The soft depth of the band to either side of the picture, in band widths.</summary>
    private const float Depth = .3f;

    internal Node3D Build()
    {
        var root = new Node3D { Name = "Rainbows" };
        foreach (var bow in Bows) root.AddChild(Hang(bow));
        return root;
    }

    /// <summary>The nodes of the volumetric rainbows, for the checks.</summary>
    internal const string Group = "rainbows";

    /// <summary>A band of light where a picture hangs, in the space the picture is given in.</summary>
    internal static Node3D Hang(Bow bow)
    {
        var root = new Node3D { Name = "Rainbow", Visible = !KeepPainted };
        root.AddToGroup(Group);
        float width = bow.Across.Length() * 2;
        var path = Trace(bow.Picture, bow.Up.Length() / width);
        float band = path.Band * width;

        var field = new float[FieldWide * FieldTall * 2];
        for (int y = 0; y < FieldTall; y++)
            for (int x = 0; x < FieldWide; x++)
            {
                var (across, strength) = path.Find((x + .5f) / FieldWide, (y + .5f) / FieldTall);
                (field[(y * FieldWide + x) * 2], field[(y * FieldWide + x) * 2 + 1]) = (across, strength);
            }
        var shades = new float[Shades * 4];
        for (int i = 0; i < Shades; i++)
        {
            var c = path.Colours[i].SrgbToLinear();
            (shades[i * 4], shades[i * 4 + 1], shades[i * 4 + 2], shades[i * 4 + 3]) = (c.R, c.G, c.B, path.Colours[i].A);
        }
        var edges = new float[Angles * 4];
        for (int i = 0; i < Angles; i++) (edges[i * 4], edges[i * 4 + 1], edges[i * 4 + 2]) = (path.Inner[i], path.Outer[i], path.Strength[i]);
        var ramp = Table(Shades, 1, Image.Format.Rgbaf, shades);

        var place = new Transform3D(new Basis(bow.Across, bow.Up, bow.Across.Cross(bow.Up).Normalized() * band * Depth), bow.Middle);
        var light = FireVolumes.Material("rainbow");
        light.SetShaderParameter("field", Table(FieldWide, FieldTall, Image.Format.Rgf, field));
        light.SetShaderParameter("ramp", ramp);
        light.SetShaderParameter("band", band);
        root.AddChild(new MeshInstance3D { Name = "Band", Mesh = FireVolumes.UnitBox(light), Transform = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });

        var glint = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/rainbow_glint.gdshader"), RenderPriority = 1 };
        glint.SetShaderParameter("edges", Table(Angles, 1, Image.Format.Rgbaf, edges));
        glint.SetShaderParameter("ramp", ramp);
        glint.SetShaderParameter("band", band);
        glint.SetShaderParameter("middle", path.Middle);
        glint.SetShaderParameter("aspect", path.Aspect);
        root.AddChild(new MultiMeshInstance3D { Name = "Glints", Multimesh = Glints(glint), Transform = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, CustomAabb = new Aabb(new Vector3(-1, 0, -1), new Vector3(2, 1, 2)) });
        return root;
    }

    // The shader finds each one its place on the arc, from where along it, where across it, how deep in it, and a number of its own.
    private static MultiMesh Glints(Material material)
    {
        const int Count = 900;
        var random = new Random(7);
        var many = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseCustomData = true, Mesh = new QuadMesh { Size = Vector2.One * 2, Material = material }, InstanceCount = Count };
        for (int i = 0; i < Count; i++)
        {
            many.SetInstanceTransform(i, Transform3D.Identity);
            many.SetInstanceCustomData(i, new Color(random.NextSingle(), random.NextSingle(), random.NextSingle(), random.NextSingle()));
        }
        return many;
    }
}
