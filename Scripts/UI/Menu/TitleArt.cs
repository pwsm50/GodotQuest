using static CampCheck.UI.Folio;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// What the title screen and the loading screen show behind their windows: motes of light in the dark. Nothing of it may come from
/// EverQuest (Paul's rule). The name of the game and the notice about the project are here too.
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
    /// Motes of light that rise through a slow mist in the dark. All of it is drawn by one shader and belongs to the project.
    /// Each layer is a grid with one mote in each square, which strays only so far that its glow never reaches the edge of the square.
    /// </summary>
    internal static void Motes(Control root)
    {
        var back = Fill(root, new ColorRect { Name = "Motes" });
        var look = new ShaderMaterial { Shader = Dark };
        back.Material = look;
        void Fit() => look.SetShaderParameter("aspect", root.Size.X / Math.Max(1, root.Size.Y));
        root.Resized += Fit;
        Fit();
    }

    private static readonly Shader Dark = new() { Code = """
        shader_type canvas_item;
        uniform float aspect = 2.39;

        float hash(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
        float noise(vec2 p) {
            vec2 i = floor(p), f = fract(p);
            f = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + 1.0), f.x), f.y);
        }
        float mist(vec2 p) { return noise(p) * 0.55 + noise(p * 2.1 + 7.3) * 0.3 + noise(p * 4.3 + 19.1) * 0.15; }

        // size is that of the glow in squares, up to 0.4. sharp is how much of it gathers in the core.
        vec3 motes(vec2 p, float squares, float seed, float rise, float size, float sharp, float many) {
            p.y -= TIME * rise;
            p.x += 0.05 * sin(p.y * 2.3 + TIME * 0.11 + seed);
            p = p * squares + seed * 17.0;
            vec2 cell = floor(p);
            float who = hash(cell + seed), other = hash(cell + seed + 51.7), third = hash(cell + seed + 93.1);
            if (who > many) return vec3(0.0);
            vec2 stray = vec2(sin(TIME * (0.12 + 0.2 * other) + 6.28 * third), cos(TIME * (0.10 + 0.2 * third) + 6.28 * other)) * (0.48 - size);
            float glow = max(0.0, 1.0 - length(fract(p) - 0.5 - stray) / size);
            float breath = 0.5 + 0.5 * sin(TIME * (0.25 + 0.55 * third) + 40.0 * other);
            // Moonlight, with some violet, and now and then a warm one.
            vec3 hue = mix(vec3(0.42, 0.86, 0.95), vec3(0.60, 0.52, 1.0), smoothstep(0.55, 0.85, other));
            hue = mix(hue, vec3(1.0, 0.80, 0.50), step(0.90, third));
            return (hue + 0.5 * pow(glow, sharp * 5.0)) * pow(glow, sharp) * breath * breath;
        }

        // A band of light that winds across the screen, soft at both edges. x is the glow, y the thin thread in it.
        vec2 wisp(vec2 p, float seed, float tilt, float wide) {
            float way = tilt * p.x + 0.20 * sin(p.x * 1.7 + TIME * 0.05 + seed) + 0.09 * sin(p.x * 3.9 - TIME * 0.07 + seed * 2.3);
            float off = (p.y - way) / (wide * (0.6 + 0.6 * noise(vec2(p.x * 1.4 + TIME * 0.03, seed))));
            return vec2(exp(-off * off), exp(-off * off * 60.0));
        }

        void fragment() {
            vec2 p = vec2((UV.x - 0.5) * aspect, 0.5 - UV.y);
            float t = TIME * 0.014;
            // The mist is bent by a mist of its own, so it curls.
            float bend = mist(p * 1.6 + vec2(t, -t * 0.7));
            float veil = smoothstep(0.30, 0.80, mist(p * vec2(1.8, 3.4) + vec2(bend * 2.6 - t * 1.6, bend * 1.9 + t * 0.6)));
            vec2 q = p + (bend - 0.5) * vec2(0.10, 0.26);
            vec2 one = wisp(q, 1.0, 0.16, 0.17), two = wisp(q, 4.4, -0.22, 0.12);
            float light = one.x + 0.7 * two.x;

            vec3 c = vec3(0.006, 0.009, 0.017);
            c += vec3(0.020, 0.075, 0.095) * one.x * (0.25 + 1.25 * veil);
            c += vec3(0.055, 0.036, 0.115) * two.x * (0.25 + 1.25 * veil);
            c += vec3(0.012, 0.020, 0.036) * veil;
            c += vec3(0.05, 0.11, 0.13) * one.y * veil * 0.55 + vec3(0.09, 0.07, 0.16) * two.y * veil * 0.45;

            // The motes gather in the light, and few stray from it.
            float near = 0.05 + smoothstep(0.05, 0.9, light);
            c += motes(q, 30.0, 1.0, 0.006, 0.16, 1.5, 0.75) * 0.34 * near;
            c += motes(q, 17.0, 2.0, 0.010, 0.20, 1.8, 0.70) * 0.50 * near;
            c += motes(p, 9.0, 3.0, 0.016, 0.24, 2.6, 0.55) * 0.70 * (0.12 + 0.88 * near);
            c += motes(p, 5.0, 4.0, 0.024, 0.30, 3.6, 0.42) * 0.80 * (0.25 + 0.75 * near);
            // Close to the eye and out of focus.
            c += motes(p, 3.1, 5.0, 0.034, 0.22, 0.55, 0.42) * 0.050;
            c += motes(p, 1.9, 6.0, 0.045, 0.26, 0.45, 0.40) * 0.034;

            c *= 1.0 - 0.55 * smoothstep(0.35, 1.0, length(vec2((UV.x - 0.5) * 1.5, UV.y - 0.5)) * 1.3);
            // Grain, because so dark a slope of color would show steps.
            c += (hash(FRAGCOORD.xy + fract(TIME) * 61.0) - 0.5) / 255.0;
            COLOR = vec4(c, 1.0);
        }
        """ };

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
}
