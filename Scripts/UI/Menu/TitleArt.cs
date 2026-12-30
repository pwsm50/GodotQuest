using static CampCheck.UI.Folio;
using CampCheck.Shared;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// What the title screen and the loading screen show behind their windows: the painting of EverQuest's own login screen, from the player's
/// installation. Without it the title screen draws a night of its own. The name of the game and the notice about the project are here too.
/// </summary>
internal static class TitleArt
{
    internal const string About = "A fan-made remake of the classic EverQuest";

    /// <summary>Paul's own statement. Every point of it has to stay.</summary>
    internal static readonly string[] Notice =
    [
        "This project is NOT created by or endorsed by Daybreak Games.",
        "I accept absolutely NO donations, payments, charity or anything else of the kind for this project.",
        "I will not humor any offers, not even \"under the table\". Making one could result in a permanent ban.",
    ];

    private static T Fill<T>(Control root, T control) where T : Control
    {
        control.MouseFilter = Control.MouseFilterEnum.Ignore;
        root.AddChild(control);
        control.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        return control;
    }

    /// <summary>
    /// The painting is 4:3, so it stands at full height in the middle and fades into the blurred colors of its own left and right edges, which fill wide screens.
    /// </summary>
    /// <param name="low">How bright its lower edge is.</param>
    /// <returns>False when the painting is missing or unreadable.</returns>
    internal static bool Paint(Control root, float low = .45f)
    {
        string path = Path.Combine(GameIcons.AssetsRoot, LoadingArt.Folder, LoadingArt.FileName);
        if (!File.Exists(path)) return false;
        using var art = new Image();
        if (art.LoadPngFromBuffer(File.ReadAllBytes(path)) != Error.Ok || art.IsEmpty()) return false;
        art.Convert(Image.Format.Rgb8);

        const int strip = 24, bands = 5;
        using var sides = Image.CreateEmpty(2, bands, false, Image.Format.Rgb8);
        for (int i = 0; i < 2; i++)
        {
            using var edge = art.GetRegion(new Rect2I(i * (art.GetWidth() - strip), 0, strip, art.GetHeight()));
            edge.Resize(1, bands, Image.Interpolation.Trilinear);
            sides.BlitRect(edge, new Rect2I(0, 0, 1, bands), new Vector2I(i, 0));
        }
        sides.Resize(64, 480, Image.Interpolation.Cubic);
        Fill(root, new TextureRect
        {
            Texture = ImageTexture.CreateFromImage(sides),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            Material = Shaded("COLOR.rgb *= 0.5 * smoothstep(-0.05, 0.3, side);"),
        });

        art.Resize(art.GetWidth() * 3, art.GetHeight() * 3, Image.Interpolation.Lanczos);
        var painting = new TextureRect
        {
            Texture = ImageTexture.CreateFromImage(art),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Material = Shaded($"COLOR.a *= smoothstep(0.0, 0.14, side); COLOR.rgb *= mix(1.0, {low.ToString(System.Globalization.CultureInfo.InvariantCulture)}, smoothstep(0.55, 1.0, UV.y));"),
        };
        root.AddChild(painting);
        float aspect = art.GetWidth() / (float)art.GetHeight();
        void Place()
        {
            painting.Size = new Vector2(root.Size.Y * aspect, root.Size.Y);
            painting.Position = new Vector2((root.Size.X - painting.Size.X) / 2, 0);
        }
        root.Resized += Place;
        Place();
        return true;
    }

    /// <param name="code">Shader lines. "side" is the distance to the nearest side edge, up to 0.5.</param>
    private static ShaderMaterial Shaded(string code) => new()
    {
        Shader = new Shader { Code = $"shader_type canvas_item; void fragment() {{ float side = min(UV.x, 1.0 - UV.x); {code} }}" }
    };

    /// <summary>Mountains and firs under the stars, for a computer without the painting.</summary>
    internal static void Night(Control root)
    {
        var night = Fill(root, new ColorRect());
        var look = new ShaderMaterial { Shader = new Shader { Code = """
            shader_type canvas_item;
            uniform float aspect = 2.39;
            float hash(vec2 p) { p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y); }
            float line(float x) { float i = floor(x), f = fract(x); return mix(hash(vec2(i, 7.0)), hash(vec2(i + 1.0, 7.0)), f); }
            float ridge(float x, float seed) { x += seed; return line(x * 2.0) * 0.55 + line(x * 5.3) * 0.27 + line(x * 13.0) * 0.12 + line(x * 31.0) * 0.06; }
            float firs(vec2 p, float wide, float seed) {
                float n = floor(p.x / wide), tall = 0.045 + 0.075 * hash(vec2(n, seed)), x = abs(fract(p.x / wide) - 0.5) * wide;
                float up = p.y / tall;
                return step(x, wide * 0.62 * (1.0 - up) * (0.65 + 0.35 * fract(-up * 6.0))) * step(up, 1.0);
            }
            void fragment() {
                vec2 p = vec2((UV.x - 0.5) * aspect, 1.0 - UV.y);
                vec3 c = mix(vec3(0.10, 0.24, 0.36), vec3(0.012, 0.03, 0.085), smoothstep(0.25, 0.95, p.y));
                vec2 cell = floor(p * 90.0), in_cell = fract(p * 90.0) - 0.5;
                float star = step(0.965, hash(cell));
                c += star * smoothstep(0.22, 0.0, length(in_cell)) * (0.45 + 0.4 * sin(TIME * (0.6 + hash(cell + 3.0)) + 40.0 * hash(cell + 9.0)));
                float far = 0.24 + 0.24 * ridge(p.x * 1.1, 11.0), near = 0.17 + 0.13 * ridge(p.x * 1.6, 47.0);
                if (p.y < far) {
                    float snow = smoothstep(0.33, 0.42, p.y + 0.05 * line(p.x * 60.0));
                    c = mix(vec3(0.05, 0.10, 0.17), vec3(0.30, 0.40, 0.52), snow) * (0.7 + 0.5 * line(p.x * 24.0 + p.y * 30.0));
                }
                if (p.y < near) c = vec3(0.022, 0.055, 0.075);
                if (firs(vec2(p.x, p.y - near * 0.55), 0.042, 3.0) > 0.0 && p.y > near * 0.55 || p.y < near * 0.55) c = vec3(0.010, 0.030, 0.036);
                COLOR = vec4(c * mix(0.4, 1.0, smoothstep(0.0, 0.2, p.y)), 1.0);
            }
            """ } };
        night.Material = look;
        void Fit() => look.SetShaderParameter("aspect", root.Size.X / Math.Max(1, root.Size.Y));
        root.Resized += Fit;
        Fit();
    }

    /// <summary>The name of the game in beaten gold, with what it is below.</summary>
    internal const int NameWide = 1000, NameHigh = 236;
    internal static Control Name(Control parent)
    {
        var box = Skin.Alone(new Control { MouseFilter = Control.MouseFilterEnum.Ignore });
        At(parent, box, 0, 0, NameWide, NameHigh);
        var name = Txt(box, "CampCheck", 0, 0, NameWide, 180, 150, White, true, Center);
        // The tails of letters hang below the line.
        name.ClipText = false;
        name.AddThemeFontOverride("font", Skin.Of(UiTheme.Felwithe).Typeface(true, true, 5));
        name.AddThemeColorOverride("font_color", Colors.White);
        name.AddThemeColorOverride("font_outline_color", new Color("1c0e04"));
        name.AddThemeConstantOverride("outline_size", 22);
        name.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, .55f));
        name.AddThemeConstantOverride("shadow_offset_x", 4);
        name.AddThemeConstantOverride("shadow_offset_y", 7);
        name.AddThemeConstantOverride("shadow_outline_size", 24);
        // Only the letters are white. Their edge and shadow stay as they are.
        name.Material = new ShaderMaterial { Shader = new Shader { Code = """
            shader_type canvas_item;
            varying float down;
            varying float gold;
            void vertex() { down = VERTEX.y / 180.0; gold = step(0.9, COLOR.b); }
            void fragment() {
                vec3 c = mix(vec3(1.0, 0.97, 0.78), vec3(0.96, 0.74, 0.30), smoothstep(0.28, 0.52, down));
                c = mix(c, vec3(0.52, 0.27, 0.07), smoothstep(0.52, 0.60, down));
                c = mix(c, vec3(0.98, 0.80, 0.42), smoothstep(0.60, 0.86, down));
                COLOR.rgb = mix(COLOR.rgb, c, gold);
            }
            """ } };
        var about = Txt(box, About, 0, 182, NameWide, 50, 32, "fff3d2", true, Center);
        about.AddThemeColorOverride("font_outline_color", new Color("0a0f18"));
        about.AddThemeConstantOverride("outline_size", 10);
        return box;
    }

    /// <summary>The red lines along the lower edge of the screen.</summary>
    internal static Control Warn(Control root)
    {
        var strip = Skin.Alone(new ColorRect { Name = "Notice", Color = new Color(.02f, .015f, .02f, .88f), MouseFilter = Control.MouseFilterEnum.Ignore });
        root.AddChild(strip);
        var text = Txt(strip, string.Join("\n", Notice), 0, 0, 100, 100, 21, "ff6257", align: Center, bold: true, wrap: true);
        text.ClipText = false;
        // Players name it when something is wrong.
        var version = Txt(root, GameVersion.Text, 0, 0, 500, 32, 21, "b9b3a4");
        void Place()
        {
            float scale = Scale(root.Size), wide = Math.Min(root.Size.X / scale - 60, 2100);
            text.Size = new Vector2(wide, 0);
            float high = text.GetMinimumSize().Y;
            text.Size = new Vector2(wide, high);
            text.Scale = Vector2.One * scale;
            strip.Size = new Vector2(root.Size.X, (high + 28) * scale);
            strip.Position = new Vector2(0, root.Size.Y - strip.Size.Y);
            text.Position = new Vector2((root.Size.X - wide * scale) / 2, 14 * scale);
            version.Scale = Vector2.One * scale;
            version.Position = new Vector2(24 * scale, strip.Position.Y - 44 * scale);
        }
        root.Resized += Place;
        root.Ready += Place;
        return strip;
    }

    /// <summary>The canvas is 1440 high, and higher on narrow screens.</summary>
    internal static float Scale(Vector2 screen) => Math.Clamp(Math.Min(screen.X / 2100f, screen.Y / 1440f), .4f, 1.6f);

    /// <summary>The middle of name and window: over the lake and the sky of the painting, beside the lady.</summary>
    internal static float Middle(Vector2 screen, bool painted, float wide) => !painted ? screen.X / 2
        : Math.Clamp(screen.X / 2 + screen.Y * .16f, Math.Min(screen.X / 2, wide / 2 + 20), Math.Max(screen.X / 2, screen.X - wide / 2 - 20));
}
