using System.Text.Json;
using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Takes the painted fire cards out of a zone and puts volumetric fire where they stood. The cards give
/// each fire its place and size, so no new bake is needed.
/// </summary>
internal sealed partial class FireVolumes
{
    // Flame cards of the classic and later zones, plus the Plane of Fear ring. Lava, coals and glowing stone stay as they are.
    [GeneratedRegex(@"^(?<hue>[bgr]?)fire1$|^thule00$|^(?<hue>blueflame|pflame|crystalsurf)01$|^(?<hue>blueflame)$")]
    private static partial Regex Card();
    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_")]
    private static partial Regex Prefix();
    // Hearths with the fire painted into the stone: where it sits in the texture as left, top, width, height.
    private static readonly Dictionary<string, Rect2> Hearths = new()
    {
        ["gbfire1"] = new(.35f, .62f, .32f, .38f),
        ["hearth1"] = new(.28f, .58f, .44f, .42f),
        ["grobbfp1"] = new(.03f, .05f, .9f, .95f),
    };

    /// <summary>The bright part of lamps that burn without a flame. They stay as they are drawn and get a light.</summary>
    private static readonly HashSet<string> Glows = ["akbubble1", "akalight4", "poilamp01", "poilamp02", "poilamp03", "poilamp04", "poiplasma01", "ikgem1", "kallampdizn",
        "krlmptop1", "orbglow01", "knlamp01", "skullglow", "silamp01", "kdpearl", "tvtorch3", "glocoal01", "mistchandl", "polantpap01", "polantpap02", "polantpap03", "polantpap04", "polantpap05", "paglow1"];
    /// <summary>A wider or higher surface is a wall or a window, not a lamp.</summary>
    private const float LargestLamp = 4f;

    internal enum Kind { None, Card, Hearth, Lamp }

    internal readonly record struct Flame(Vector3 Base, float Yaw, Vector3 Size, Color Hue);
    internal readonly record struct Ring(Vector3 Base, float Inner, float Outer, float Height, Color Hue);

    internal readonly record struct Tri(Vector3 A, Vector3 B, Vector3 C, int Material)
    {
        public Vector3 Low => A.Min(B).Min(C);
        public Vector3 High => A.Max(B).Max(C);
    }

    private readonly Dictionary<int, (Kind Kind, string Name, Color Hue)> _materials = new();
    private readonly List<Tri> _cards = new(), _glows = new();
    private static Texture3D? _noise;

    internal List<Flame> Flames { get; } = new();
    internal List<Ring> Rings { get; } = new();
    /// <summary>Lamps without a flame: where they are, how large they are and their color.</summary>
    internal List<Flame> Lamps { get; } = new();
    internal int CardTriangles => _cards.Count;

    internal static string Clean(string material, string zone)
    {
        string name = Prefix().Replace(material.Trim().ToLowerInvariant(), "");
        if (name.StartsWith(zone + "_", StringComparison.Ordinal)) name = name[(zone.Length + 1)..];
        return name.StartsWith("obj_", StringComparison.Ordinal) ? name[4..] : name;
    }

    internal static Kind Classify(string material, string zone)
    {
        string name = Clean(material, zone);
        return Card().IsMatch(name) ? Kind.Card : Hearths.ContainsKey(name) ? Kind.Hearth : Glows.Contains(name) ? Kind.Lamp : Kind.None;
    }

    /// <summary>Note a zone material. Returns the texture to draw it with, with any painted flames put out.</summary>
    internal Texture2D? Register(MaterialMeta meta, Texture2D? painted, string zone)
    {
        var kind = Classify(meta.Name, zone);
        if (kind == Kind.None) return painted;
        string name = Clean(meta.Name, zone);
        if (kind == Kind.Lamp)
        {
            _materials[meta.Id] = (kind, name, Glow(painted));
            return painted;
        }
        var hue = Card().Match(name).Groups["hue"].Value switch
        {
            "b" => new Color(.13f, .38f, 1f),
            "g" => new Color(.12f, 1f, .22f),
            "r" => new Color(1f, .09f, .05f),
            "blueflame" => new Color(.13f, .2f, 1f),
            "pflame" => new Color(.6f, .16f, 1f),
            "crystalsurf" => new Color(.1f, 1f, .38f),
            _ => new Color(1f, .39f, .07f),
        };
        _materials[meta.Id] = (kind, name, hue);
        return kind == Kind.Hearth ? Douse(painted, Hearths[name]) : painted;
    }

    /// <summary>The color of the brightest parts of a picture, at full strength.</summary>
    internal static Color Glow(Texture2D? painted)
    {
        var plain = new Color(1f, .85f, .64f);
        if (painted?.GetImage() is not { } image || image.IsEmpty()) return plain;
        if (image.IsCompressed()) image.Decompress();
        float r = 0, g = 0, b = 0;
        int w = image.GetWidth(), h = image.GetHeight(), step = Math.Max(1, Math.Max(w, h) / 32);
        for (int y = 0; y < h; y += step)
            for (int x = 0; x < w; x += step)
            {
                var c = image.GetPixel(x, y);
                float weight = c.A < .5f ? 0f : Mathf.Pow(Mathf.Max(c.R, Mathf.Max(c.G, c.B)), 4f);
                (r, g, b) = (r + c.R * weight, g + c.G * weight, b + c.B * weight);
            }
        float most = Mathf.Max(r, Mathf.Max(g, b));
        return most <= .0001f ? plain : new Color(r / most, g / most, b / most);
    }

    private static Texture2D? Douse(Texture2D? painted, Rect2 area)
    {
        if (painted?.GetImage() is not { } image || image.IsEmpty()) return painted;
        if (image.IsCompressed()) image.Decompress();
        image.ClearMipmaps();
        int w = image.GetWidth(), h = image.GetHeight();
        area = area.Grow(.06f);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (!area.HasPoint(new Vector2((x + .5f) / w, (y + .5f) / h))) continue;
                var c = image.GetPixel(x, y);
                float hot = Mathf.SmoothStep(.06f, .2f, c.R - c.B);
                image.SetPixel(x, y, c.Lerp(new Color(.035f, .03f, .028f, c.A), hot));
            }
        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }

    /// <summary>True when the surface is a fire card and must not be drawn. Called once per cell surface, off the main thread.</summary>
    internal bool Take(MeshSurfaceData s)
    {
        if (!_materials.TryGetValue(s.MaterialId, out var fire)) return false;
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            if (fire.Kind != Kind.Hearth) (fire.Kind == Kind.Card ? _cards : _glows).Add(new Tri(At(s, s.Indices[i]), At(s, s.Indices[i + 1]), At(s, s.Indices[i + 2]), s.MaterialId));
            else AddHearth(s, i, Hearths[fire.Name], fire.Hue);
        }
        return fire.Kind == Kind.Card;
    }

    internal static Vector3 At(MeshSurfaceData s, int v) => new(s.Positions[v * 3], s.Positions[v * 3 + 1], s.Positions[v * 3 + 2]);

    // Maps the painted fire's place in the texture onto the wall.
    private void AddHearth(MeshSurfaceData s, int i, Rect2 area, Color hue)
    {
        int a = s.Indices[i], b = s.Indices[i + 1], c = s.Indices[i + 2];
        Vector2 Uv(int v) => new(s.Uvs[v * 2], s.Uvs[v * 2 + 1]);
        Vector2 ua = Uv(a), e1 = Uv(b) - ua, e2 = Uv(c) - ua;
        float det = e1.Cross(e2);
        if (MathF.Abs(det) < 1e-6f) return;
        Vector3 pa = At(s, a), d1 = At(s, b) - pa, d2 = At(s, c) - pa;
        Vector3 du = (d1 * e2.Y - d2 * e1.Y) / det, dv = (d2 * e1.X - d1 * e2.X) / det;
        var wall = d1.Cross(d2).Normalized(); // the drawn side; stored normals can point into the wall
        if (MathF.Abs(wall.Y) > .5f) return;
        Vector2 low = ua.Min(Uv(b)).Min(Uv(c)), high = ua.Max(Uv(b)).Max(Uv(c)), mid = area.GetCenter();
        for (float u = MathF.Floor(low.X); u <= high.X; u++)
            for (float v = MathF.Floor(low.Y); v <= high.Y; v++)
            {
                var from = mid + new Vector2(u, v) - ua;
                float x = from.Cross(e2) / det, y = e1.Cross(from) / det;
                if (x < 0 || y < 0 || x + y >= 1) continue; // the other half of the wall has it
                Vector3 size = new(du.Length() * area.Size.X * .55f, dv.Length() * area.Size.Y * 1.15f, 0);
                size.Z = size.X * .7f;
                var foot = pa + du * from.X + dv * (from.Y + area.Size.Y * .5f) + wall * size.Z * .55f;
                Flames.Add(new Flame(foot, MathF.Atan2(wall.X, wall.Z), size, hue));
            }
    }

    // The later zones burn with geng00 (red-orange), geng10 (blue), geng501, genpop00 (yellower) and genpop01 (green). csmoke and popsmoke are smoke.
    [GeneratedRegex(@"\b(geng|genpop)\d|fire|flame|torch|candle|brazier", RegexOptions.IgnoreCase)]
    private static partial Regex Burning();

    // Glass and bars stand close around these, so their flame stays small.
    [GeneratedRegex("^(?!katslamp302$).*(lamp|lantern)|^ftorch30[24]$|^aktorch30[1-3]$|^havstlight|^havtorch301$|^pojstake501$", RegexOptions.IgnoreCase)]
    private static partial Regex Closed();

    /// <summary>
    /// Fires that need more than their particles say: some rise from well above their bowl, and wide ones would be a thin flame.
    /// How far the fire lies below the emitter, half its width and its height, in units of the zone file for a lamp of size 1.
    /// </summary>
    private static readonly Dictionary<string, (float Below, float Half, float High)> Bowls = new(StringComparer.OrdinalIgnoreCase)
    {
        ["srttorch500"] = (.065f, .055f, .26f), ["srtbrazr501"] = (.43f, .52f, .75f), ["srtcldrn500"] = (.48f, .48f, .75f),
        ["hohbrazier500"] = (.05f, .33f, .4f), ["hohbrazier501"] = (.05f, .33f, .4f), ["hohbrazier502"] = (.05f, .33f, .4f),
        ["palcfire301"] = (.04f, .33f, .42f),
    };

    /// <summary>The lamps that <see cref="ReadEmitters"/> lit, and how many of each.</summary>
    internal Dictionary<string, int> Lit { get; } = new();
    /// <summary>Particles of the zone's objects that are no fire: what they are called, and on how many objects.</summary>
    internal Dictionary<string, int> OtherParticles { get; } = new();

    /// <summary>
    /// The lamps, torches and braziers of the later zones have no painted cards. Their flames are particles, and the extractor
    /// writes down where they rise. Call before <see cref="Solve"/>. Without that file nothing happens.
    /// </summary>
    internal void ReadEmitters(string? assetsRoot, string zone, float unitScale)
    {
        string code = EqAssetsIndex.CleanKey(zone);
        if (EqAssetsIndex.EmittersFile(assetsRoot, code) is not { } path) return;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllBytes(path));
            foreach (var e in doc.RootElement.EnumerateArray())
            {
                float Number(string name) => e.GetProperty(name).GetSingle();
                string pictures = string.Join(' ', e.GetProperty("pictures").EnumerateArray().Select(p => p.GetString()));
                if (!Burning().IsMatch(pictures))
                {
                    OtherParticles[pictures] = OtherParticles.GetValueOrDefault(pictures) + 1;
                    continue;
                }
                float[] at = e.GetProperty("at").EnumerateArray().Select(v => v.GetSingle()).ToArray();
                // Lengths of particles are in EverQuest's own units, ten to one of the zone file.
                float unit = Number("size") * unitScale * .1f;
                float picture = Number("scale"), wide = Mathf.Clamp(picture * .5f * unit, .07f, 1.5f), high = Mathf.Clamp((Number("speed") * Number("life") * .001f + picture) * unit, .25f, 3f);
                var foot = new Vector3(at[0], at[1], at[2]) * unitScale;
                // Several clouds often make one fire.
                if (Flames.Any(f => f.Base.DistanceTo(foot) < .15f)) continue;
                // The pictures rise from their middle, so the fire begins a little below.
                string on = e.GetProperty("on").GetString() ?? "";
                if (Closed().IsMatch(on)) (wide, high) = (Math.Min(wide, .09f), Math.Min(high, .3f));
                if (Bowls.TryGetValue(on, out var bowl))
                {
                    float full = Number("size") * unitScale;
                    (wide, high) = (bowl.Half * full, bowl.High * full);
                    foot.Y -= bowl.Below * full;
                }
                else foot.Y -= Math.Min(high * .25f, picture * .25f * unit);
                Lit[on] = Lit.GetValueOrDefault(on) + 1;
                Flames.Add(new Flame(foot, 0f, new Vector3(wide, high, wide), HueOf(pictures)));
            }
        }
        catch (Exception e) when (e is IOException or JsonException or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException)
        {
            GD.PushWarning($"EverQuest: the flames of {code} could not be read: {e.Message}");
        }
    }

    private static Color HueOf(string pictures)
    {
        if (pictures.Contains("blue", StringComparison.OrdinalIgnoreCase) || pictures.Contains("geng1", StringComparison.OrdinalIgnoreCase)) return new Color(.13f, .38f, 1f);
        if (pictures.Contains("green", StringComparison.OrdinalIgnoreCase) || pictures.Contains("genpop01", StringComparison.OrdinalIgnoreCase)) return new Color(.12f, 1f, .22f);
        if (pictures.Contains("purple", StringComparison.OrdinalIgnoreCase)) return new Color(.6f, .16f, 1f);
        return pictures.Contains("genpop", StringComparison.OrdinalIgnoreCase) ? new Color(1f, .5f, .11f) : new Color(1f, .39f, .07f);
    }

    /// <summary>Triangles of one material that touch, as one group each.</summary>
    private static IEnumerable<IGrouping<int, int>> Touching(List<Tri> cards)
    {
        const float Touch = .02f;
        var order = Enumerable.Range(0, cards.Count).OrderBy(i => cards[i].Low.X).ToArray();
        var parent = Enumerable.Range(0, cards.Count).ToArray();
        int Root(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
        var open = new List<int>();
        foreach (int i in order)
        {
            Vector3 low = cards[i].Low - Vector3.One * Touch, high = cards[i].High + Vector3.One * Touch;
            open.RemoveAll(j => cards[j].High.X < low.X);
            foreach (int j in open)
            {
                Vector3 l = cards[j].Low, h = cards[j].High;
                if (cards[i].Material == cards[j].Material && l.Y <= high.Y && h.Y >= low.Y && l.Z <= high.Z && h.Z >= low.Z) parent[Root(j)] = Root(i);
            }
            open.Add(i);
        }
        return Enumerable.Range(0, cards.Count).GroupBy(Root);
    }

    /// <summary>Group touching cards into fires, and the bright parts of lamps into lamps. Call once, after every cell has been taken.</summary>
    internal void Solve()
    {
        foreach (var group in Touching(_glows))
        {
            Vector3 low = group.Select(i => _glows[i].Low).Aggregate((a, b) => a.Min(b)), size = group.Select(i => _glows[i].High).Aggregate((a, b) => a.Max(b)) - low;
            if (Mathf.Max(size.X, Mathf.Max(size.Y, size.Z)) > LargestLamp) continue;
            Lamps.Add(new Flame(new Vector3(low.X + size.X * .5f, low.Y, low.Z + size.Z * .5f), 0f, new Vector3(Mathf.Max(size.X, size.Z), size.Y, Mathf.Min(size.X, size.Z)), _materials[_glows[group.First()].Material].Hue));
        }
        foreach (var group in Touching(_cards))
        {
            var points = group.SelectMany(i => new[] { _cards[i].A, _cards[i].B, _cards[i].C }).ToArray();
            var hue = _materials[_cards[group.First()].Material].Hue;
            Vector3 low = points.Aggregate((a, b) => a.Min(b)), high = points.Aggregate((a, b) => a.Max(b)), size = high - low;
            if (size.Y < .03f) continue;
            if (size.X > 30 && size.Z > 30)
            {
                var center = new Vector2(low.X + high.X, low.Z + high.Z) * .5f;
                var radii = points.Select(p => center.DistanceTo(new Vector2(p.X, p.Z))).ToArray();
                if (radii.Min() > radii.Max() * .6f)
                {
                    Rings.Add(new Ring(new Vector3(center.X, low.Y, center.Y), radii.Min(), radii.Max(), size.Y, hue));
                    continue;
                }
            }
            // Veksar's card runs up behind its mantelpiece; the flame has to stay in the opening.
            if (_materials[_cards[group.First()].Material].Name == "pflame01") size.Y *= .62f;
            Flames.Add(Fit(points, low, size, hue));
        }
    }

    // Turn the box to the cards when they form a row, as in a grate.
    internal static Flame Fit(Vector3[] points, Vector3 low, Vector3 size, Color hue)
    {
        var mid = low + size * .5f;
        float xx = 0, zz = 0, xz = 0;
        foreach (var p in points) { float x = p.X - mid.X, z = p.Z - mid.Z; xx += x * x; zz += z * z; xz += x * z; }
        float angle = .5f * MathF.Atan2(2 * xz, xx - zz);
        Vector2 along = new(MathF.Cos(angle), MathF.Sin(angle)), side = new(-along.Y, along.X);
        float length = 0, width = 0;
        foreach (var p in points)
        {
            var o = new Vector2(p.X - mid.X, p.Z - mid.Z);
            length = MathF.Max(length, MathF.Abs(o.Dot(along)));
            width = MathF.Max(width, MathF.Abs(o.Dot(side)));
        }
        if (length < width * 1.35f) { angle = 0; length = width = (size.X + size.Z) * .25f; }
        width = MathF.Max(width, length * .25f);
        // Cards are filled edge to edge; a flame needs a little room to sway.
        return new Flame(new Vector3(mid.X, low.Y, mid.Z), -angle, new Vector3(length * 1.15f, size.Y * 1.12f, width * 1.15f), hue);
    }

    /// <summary>A shader from the Shaders folder, given the noise that fire and smoke move through.</summary>
    internal static ShaderMaterial Material(string file)
    {
        var material = new ShaderMaterial { Shader = GD.Load<Shader>($"res://Shaders/{file}.gdshader") };
        material.SetShaderParameter("noise_tex", _noise ??= new NoiseTexture3D
        {
            Width = 64, Height = 64, Depth = 64, Seamless = true, SeamlessBlendSkirt = .3f,
            Noise = new FastNoiseLite { Seed = 5, Frequency = .07f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 3 }
        });
        return material;
    }

    /// <summary>The box a flame or plume is marched through, standing on its base.</summary>
    internal static ArrayMesh UnitBox(Material material)
    {
        var mesh = new ArrayMesh();
        using (var arrays = new BoxMesh { Size = new Vector3(2, 1, 2) }.GetMeshArrays())
        {
            var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            for (int i = 0; i < points.Length; i++) points[i].Y += .5f;
            arrays[(int)Mesh.ArrayType.Vertex] = points;
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        }
        mesh.SurfaceSetMaterial(0, material);
        return mesh;
    }

    /// <summary>Air that shimmers. Drawn before water, fire and smoke, which the screen texture it bends does not hold.</summary>
    internal static ShaderMaterial HotAir(string file = "heat")
    {
        var material = Material(file);
        material.RenderPriority = -10;
        return material;
    }

    /// <summary>
    /// Hot air in one box. Farther off its ripples are about a pixel, so it is not drawn. That matters: the first one in
    /// view makes the renderer copy the whole screen, which costs about 1 ms at 3440x1440.
    /// </summary>
    internal static MeshInstance3D HotAirOver(Transform3D place, ArrayMesh mesh) => new()
    {
        Mesh = mesh, Transform = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        VisibilityRangeEnd = 4 + 40 * MathF.Max(place.Basis.X.Length(), place.Basis.Z.Length()),
    };

    /// <summary>The hot air over a flame, in the flame's own box: a little wider, and rising well above the tip.</summary>
    internal static readonly Transform3D OverFlame = new(Basis.FromScale(new Vector3(1.5f, 1.9f, 1.5f)), Vector3.Up * .15f);

    /// <summary>One flame of unit size at the origin, for a fire that is carried.</summary>
    internal static MultiMesh Single()
    {
        var one = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, UseCustomData = true, Mesh = UnitBox(Material("fire")), InstanceCount = 1 };
        one.SetInstanceTransform(0, Transform3D.Identity);
        one.SetInstanceColor(0, new Color(1f, .39f, .07f));
        one.SetInstanceCustomData(0, new Color(.37f, 0, 0));
        return one;
    }

    /// <param name="walls">What stands in the way of the light.</param>
    internal Node3D Build(ZoneWalls walls)
    {
        var root = new Node3D { Name = "Fire" };
        walls.LeaveOut(Flames.Concat(Lamps));
        var lights = Flames.Count + Rings.Count + Lamps.Count == 0 ? null : new FireLights(Flames, Lamps);
        // Also without a fire, for what people carry.
        root.AddChild(new LightShadows(walls, lights));
        if (lights == null) return root;
        var hot = new Node3D { Name = "Heat" };
        root.AddChild(hot);
        root.AddChild(lights);
        if (Flames.Count > 0)
        {
            var mesh = UnitBox(Material("fire"));
            var heat = UnitBox(HotAir());
            // Small groups, so fires out of view cost nothing.
            foreach (var group in Flames.GroupBy(f => ((int)MathF.Floor(f.Base.X / 48), (int)MathF.Floor(f.Base.Z / 48))))
            {
                var flames = group.ToArray();
                var many = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, UseCustomData = true, Mesh = mesh, InstanceCount = flames.Length };
                for (int i = 0; i < flames.Length; i++)
                {
                    var f = flames[i];
                    var place = new Transform3D(new Basis(Vector3.Up, f.Yaw) * Basis.FromScale(f.Size), f.Base);
                    many.SetInstanceTransform(i, place);
                    hot.AddChild(HotAirOver(place * OverFlame, heat));
                    many.SetInstanceColor(i, f.Hue);
                    many.SetInstanceCustomData(i, new Color(Mathf.PosMod(f.Base.X * .731f + f.Base.Y * .377f + f.Base.Z * .519f, 1f), 0, 0));
                }
                root.AddChild(new MultiMeshInstance3D { Multimesh = many, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
            }
        }
        foreach (var ring in Rings)
        {
            var material = Material("fire_wall");
            material.SetShaderParameter("center", ring.Base);
            material.SetShaderParameter("inner_radius", ring.Inner);
            material.SetShaderParameter("outer_radius", ring.Outer);
            material.SetShaderParameter("height", ring.Height);
            material.SetShaderParameter("hue", new Vector3(ring.Hue.R, ring.Hue.G, ring.Hue.B));
            float tall = ring.Height * 1.2f;
            root.AddChild(new MeshInstance3D
            {
                Name = "FireRing", CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                Mesh = new BoxMesh { Size = new Vector3(ring.Outer * 2, tall, ring.Outer * 2), Material = material },
                Position = ring.Base + Vector3.Up * tall * .5f,
            });
            var air = HotAir("heat_wall");
            air.SetShaderParameter("center", ring.Base);
            air.SetShaderParameter("radius", (ring.Inner + ring.Outer) * .5f);
            air.SetShaderParameter("height", ring.Height * 1.6f);
            hot.AddChild(new MeshInstance3D
            {
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                Mesh = new BoxMesh { Size = new Vector3(ring.Outer * 2, ring.Height * 1.6f, ring.Outer * 2), Material = air },
                Position = ring.Base + Vector3.Up * ring.Height * .8f,
            });
        }
        return root;
    }
}
