using System.Collections.Concurrent;
using Godot;

namespace CampCheck.UI;

/// <summary>How the whole interface looks. The first is the look that the windows are written in, and nothing touches it.</summary>
public enum UiTheme { EverQuest, OldNorrath, Journal, Kelethin, Neriak, Kaladim, Felwithe, Cabilis, Akanon, Velious, Fear, EightBit, Clean }

/// <summary>The colors of a theme, by what they are for.</summary>
internal sealed record SkinTones(string Ink, string Title, string Muted, string Section, string Line, string Good, string Bad)
{
    internal bool Light { get; init; }
}

/// <summary>
/// One theme of the interface: colors, fonts, frames and ornaments. A theme only dresses what the windows are made of, see
/// <see cref="Dresser"/>, so no window knows about it. docs/reference/ui-themes.md
/// </summary>
internal sealed partial class Skin
{
    internal required UiTheme Id { get; init; }
    internal required string Name { get; init; }
    /// <summary>The beginning of its file names in Textures/themes.</summary>
    internal required string Key { get; init; }

    /// <summary>For texts on its frames.</summary>
    internal required SkinTones Tones { get; init; }
    /// <summary>For texts on dark ground: over the world, and on the dark strips of a light theme.</summary>
    internal SkinTones Dark { get => field ?? Tones; init; }

    internal required string Solid { get; init; }
    internal required string Inset { get; init; }
    internal required string Slot { get; init; }
    internal required string Edge { get; init; }
    internal required string Button { get; init; }
    internal required string ButtonEdge { get; init; }
    internal required string ButtonInk { get; init; }
    /// <summary>What is chosen: its ground, its edge and its text.</summary>
    internal required string Chosen { get; init; }
    internal required string Accent { get; init; }
    internal required string ChosenInk { get; init; }
    internal string Well { get; init; } = "";

    // Corners: upper left, upper right, lower right, lower left.
    internal int[] ButtonRound { get; init; } = [0, 0, 0, 0];
    internal int[] SlotRound { get; init; } = [0, 0, 0, 0];
    internal int InsetRound { get; init; }
    /// <summary>Corners are cut off instead of round.</summary>
    internal bool Cut { get; init; }
    /// <summary>The lit and the shaded side of a raised edge, or nothing for a plain one.</summary>
    internal (string Lit, string Shade)? Bevel { get; init; }
    /// <summary>Lines of an old screen over insets.</summary>
    internal bool Scanlines { get; init; }

    /// <summary>In the pictures of the frame: the part that never stretches, and the room around the frame. As in tools/theme-frames/build.js.</summary>
    internal int Fixed { get; init; }
    internal int Room { get; init; }
    internal bool Pictured => Fixed > 0;
    /// <summary>A shade over the frame's ground, from above to below.</summary>
    internal (string Top, string Bottom)? Wash { get; init; }
    /// <summary>Width of the corner drawing on a big window and on a small one, and how far it stands inside the frame.</summary>
    internal (int Big, int Small, int Inside) Corner { get; init; }
    /// <summary>Size of the drawing in the middle of the upper edge, and how far it stands above it.</summary>
    internal (int Wide, int High, int Above) Crest { get; init; }

    // ------------------------------------------------------------------ the one in use

    private static Skin? _current;
    /// <summary>The theme in use, or null for the game's own look.</summary>
    internal static Skin? Current => _current;
    internal static Skin Of(UiTheme theme) => All.First(s => s.Id == theme);
    internal static event Action? Changed;

    /// <summary>Dresses the whole interface at once. On the main thread.</summary>
    internal static void Use(UiTheme theme)
    {
        var next = All.FirstOrDefault(s => s.Id == theme);
        if (next == _current) return;
        _current = next;
        Dropdown.Forget();
        BaseTheme.Apply();
        Dresser.Refresh();
        Changed?.Invoke();
    }

    // ------------------------------------------------------------------ files

    private static readonly ConcurrentDictionary<string, Texture2D> Pictures = new();
    private static readonly ConcurrentDictionary<string, FontFile> Files = new();
    private readonly ConcurrentDictionary<(bool, bool, int), Font> _fonts = new();

    private static byte[]? Read(string name)
    {
        using var stream = typeof(Skin).Assembly.GetManifestResourceStream("themes." + name);
        if (stream == null) return null;
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return bytes;
    }

    private static Texture2D Picture(string name) => Pictures.GetOrAdd(name, file =>
    {
        var image = new Image();
        var bytes = Read(file) ?? throw new InvalidOperationException("No picture of a theme: " + file);
        var error = file.EndsWith(".svg") ? image.LoadSvgFromString(System.Text.Encoding.UTF8.GetString(bytes), DrawnLarger) : image.LoadWebpFromBuffer(bytes);
        if (error != Error.Ok) throw new InvalidOperationException("Unreadable picture of a theme: " + file);
        image.GenerateMipmaps();
        return EngineWork.Texture(image);
    });

    private const int DrawnLarger = 3;
    internal Texture2D Frame(bool big) => Picture($"{Key}-{(big ? "big" : "small")}.webp");
    internal Texture2D CornerPicture => Picture(Key + "-corner.svg");
    internal Texture2D Gear(bool big) => Picture($"{Key}-gear-{(big ? "big" : "small")}.svg");
    internal Texture2D CrestPicture => Picture(Key + "-crest.svg");

    /// <summary>What stands in for Georgia or Segoe UI. As wide and as high as those, see tools/build-theme-fonts.py.</summary>
    internal Font Typeface(bool title, bool bold, int spacing) => _fonts.GetOrAdd((title, bold, spacing), key =>
    {
        FontFile? File(string part) => Read($"{Key}-{part}.ttf") is null ? null : Files.GetOrAdd($"{Key}-{part}.ttf", name => new FontFile { Data = Read(name)!, GenerateMipmaps = true });
        var face = title ? File("title") : bold ? File("bold") : null;
        var font = new FontVariation { BaseFont = face ?? File("text"), SpacingGlyph = spacing };
        if (!title && bold && face == null) font.VariationEmbolden = .35f;
        // The game's own font has the signs that this one lacks.
        font.Fallbacks = [Folio.Typeface(title, bold, 0)];
        return Coins.Teach(font);
    });

    // ------------------------------------------------------------------ colors

    /// <summary>The color for a text that a window writes in this one. For what a window draws by itself.</summary>
    internal static Color Ink(string hex) => Ink(new Color(hex));
    internal static Color Ink(Color own) => _current is { } skin ? Text(own, skin.Tones) : own;
    /// <summary>The same for the ground and the lines of what a window draws by itself.</summary>
    internal static Color Ground(string hex) => _current is { } skin ? skin.Fill(new Color(hex)) : new Color(hex);
    internal static Color Lines(string hex) => _current is { } skin ? skin.Rim(new Color(hex)) : new Color(hex);

    /// <summary>
    /// Takes a color of the game's own look for what it means there: pale is text, grey is a remark, gold a heading, green good and
    /// red bad. Other hues have a meaning of their own and stay.
    /// </summary>
    internal static Color Text(Color own, SkinTones tones)
    {
        own.ToHsv(out float hue, out float full, out float bright);
        hue *= 360;
        string? role =
            bright < .2f ? null
            : full < .2f || full < .36f && bright < .72f && hue is > 20 and < 60 ? bright switch { > .84f => tones.Ink, > .7f => null, > .3f => tones.Muted, _ => null }
            : hue is > 24 and < 62 ? bright < .62f ? tones.Muted : bright > .88f ? tones.Title : tones.Section
            : hue is > 80 and < 170 ? tones.Good
            : hue is < 18 or > 342 ? tones.Bad
            : null;
        Color made;
        if (role != null) made = new Color(role);
        else if (full < .36f && bright is > .7f and <= .84f && (full < .2f || hue is > 20 and < 60)) made = new Color(tones.Ink).Lerp(new Color(tones.Muted), .4f);
        else if (bright < .2f) made = own;
        else made = tones.Light ? Color.FromHsv(hue / 360, Math.Clamp(full * 1.5f, .5f, 1), Math.Min(bright, .55f)) : own;
        return made with { A = made.A * own.A };
    }

    internal static float Contrast(Color a, Color b) => (Math.Max(a.Luminance, b.Luminance) + .05f) / (Math.Min(a.Luminance, b.Luminance) + .05f);
    internal static bool Lightness(string hex) => new Color(hex) is { V: > .7f, A: > .5f };
    /// <summary>The font for texts that a window draws or measures by itself.</summary>
    internal static Font Face(bool bold, bool serif = false) => _current?.Typeface(serif, bold, 0) ?? Folio.Typeface(serif, bold, 0);
    /// <summary>The ground of a line that is chosen, or under the pointer, in a list that draws itself.</summary>
    internal static Color RowMark(bool chosen) => _current is { } skin ? chosen ? new Color(skin.Accent) with { A = .26f } : new Color(skin.Tones.Ink) with { A = .1f } : new Color(chosen ? "3a2f1d" : "1c1b1e");
    internal static Color Mix(Color a, Color b, float part) => a.Lerp(b, part) with { A = a.A + (b.A - a.A) * part };

    private static (float Hue, float Full, float Bright) Parts(Color c) { c.ToHsv(out float h, out float s, out float v); return (h * 360, s, v); }

    /// <summary>Whether a ground stands for something chosen, or for the one button that matters.</summary>
    internal static bool IsChosen(Color ground)
    {
        var (hue, full, bright) = Parts(ground);
        return ground.A > .3f && bright is > .1f and < .5f && (hue is > 24 and < 60 && full >= .33f || hue is > 245 and < 300 && full >= .4f);
    }

    /// <summary>The ground of a part inside a frame.</summary>
    internal Color Fill(Color own)
    {
        if (own.A < .01f) return own;
        var (hue, full, bright) = Parts(own);
        if (IsChosen(own)) return new Color(Chosen);
        if (bright > .8f && full < .2f) return own.A < .3f ? new Color(Tones.Ink) with { A = own.A * 1.5f } : own;
        if (bright < .3f && (full < .62f || hue is > 180 and < 260 or < 60 && bright < .14f)) return Mix(new Color(Solid), new Color(Inset) with { A = 1 }, new Color(Inset).A) with { A = own.A };
        if (hue is > 24 and < 62) return new Color(Accent) with { A = own.A };
        return hue is > 80 and < 170 ? Mix(new Color(Solid), new Color(Tones.Good), .3f) with { A = own.A }
            : hue is < 18 or > 342 ? Mix(new Color(Solid), new Color(Tones.Bad), .35f) with { A = own.A } : own;
    }

    /// <summary>The edge of a part inside a frame.</summary>
    internal Color Rim(Color own)
    {
        if (own.A < .01f) return own;
        var (hue, full, bright) = Parts(own);
        if (hue is > 80 and < 170 && full > .3f) return new Color(Tones.Good) with { A = own.A };
        if (hue is < 16 or > 342 && full > .4f && bright > .5f) return new Color(Tones.Bad) with { A = own.A };
        if (hue is > 170 and < 245 && full > .3f && bright > .4f) return own;
        var made = new Color(bright > .62f ? Accent : bright > .3f ? Edge : Tones.Line);
        return made with { A = made.A * own.A };
    }

    // ------------------------------------------------------------------ marks that a window can leave

    private static readonly StringName Mark = "skin";
    private static readonly ConcurrentDictionary<UiTheme, StyleBoxTexture> Bands = new();
    /// <summary>The band behind the chosen line of the main menu.</summary>
    internal StyleBoxTexture Band => Bands.GetOrAdd(Id, _ => CourtTheme.Selection(Chosen, Accent));
    /// <summary>A light, a shade or a bracket of the game's own look that no theme shows.</summary>
    internal static T Own<T>(T part) where T : Control { part.SetMeta(Mark, "own"); return part; }
    /// <summary>A text whose color has a meaning, such as how dangerous a creature is. It keeps the color, on a dark strip where the theme is light.</summary>
    internal static T Meant<T>(T text) where T : Control { text.SetMeta(Mark, "meant"); return text; }
    /// <summary>A text with an edge of its own that can be read anywhere, such as on a bar.</summary>
    internal static T Colored<T>(T text) where T : Control { text.SetMeta(Mark, "colored"); return text; }
    /// <summary>Lines in many colors that the player chose, as in chat. They get a dark ground.</summary>
    internal static T Feed<T>(T text) where T : Control { text.SetMeta(Mark, "feed"); return text; }
    /// <summary>A part with chosen colors on it. It stays dark in light themes.</summary>
    internal static T Dim<T>(T part) where T : Control { part.SetMeta(Mark, "dim"); return part; }
    /// <summary>Draws itself, or is a sample of something. No theme touches it or what is in it.</summary>
    internal static T Alone<T>(T part) where T : Control { part.SetMeta(Mark, "alone"); return part; }
    internal static string MarkOf(Control part) => part.HasMeta(Mark) ? part.GetMeta(Mark).AsString() : "";
}
