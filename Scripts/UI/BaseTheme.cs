using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// The look of everything that Godot draws by itself: toggles, check boxes, sliders, scroll bars, the arrows of number fields
/// and menus. It replaces Godot's own look for the whole game, so a new CheckButton or HSlider needs nothing of its own.
/// </summary>
internal static class BaseTheme
{
    // The colors of the game's own look, or what a theme has for the same.
    private static string Of(Func<Skin, string> theme, string own) => Skin.Current is { } skin ? theme(skin) : own;
    private static string Dark => Of(s => s.Slot, "080b10");
    private static string Dim => Of(s => s.Edge, "5a4a30");
    private static string Brass => Of(s => s.Accent, "ad8955");
    private static string Faded => Of(s => s.Tones.Line, "37312c");
    private static string Grey => Of(s => s.Tones.Muted, "625e56");
    private static string Bright => Of(s => s.ButtonEdge, "806435");
    private static string Tick => Of(s => s.Accent, Gold);
    private static string Metal => Of(s => "#" + s.Accent, "url(#gold)");
    private static string Chosen => Of(s => s.Chosen, "5a431d");
    private static int Round(int own) => Skin.Current is { } skin ? Math.Min(own, skin.InsetRound * 3) : own;

    /// <summary>Once at the start, before the first window, and again for another theme.</summary>
    internal static void Apply()
    {
        var look = new Theme();
        look.MergeWith(Dropdown.Look(16));
        Toggles(look);
        Sliders(look);
        ScrollBars(look);
        Numbers(look);
        ThemeDB.GetDefaultTheme().MergeWith(look);
    }

    private static void Toggles(Theme look)
    {
        foreach (bool on in new[] { true, false })
            foreach (bool closed in new[] { true, false })
            {
                string state = (on ? "checked" : "unchecked") + (closed ? "_disabled" : "");
                look.SetIcon(state, "CheckButton", Switch(on, closed));
                look.SetIcon(state, "CheckBox", Box(24, on, closed));
            }
        look.SetConstant("h_separation", "CheckBox", 8);
    }

    private static Texture2D Switch(bool on, bool closed)
    {
        var (fill, edge, knob) = closed ? ("#101116", "#" + Faded, "#" + Faded) : on ? ("#" + Chosen, Of(s => "#" + s.Accent, "#c39a4c"), Of(s => "#" + s.ChosenInk, "url(#gold)")) : ("#" + Dark, "#" + Dim, Of(s => "#" + s.Tones.Muted, "#978e7e"));
        return Picture(48, 26, $"""
            <rect x="1.5" y="1.5" width="45" height="23" rx="{Round(11).ToString()}{(Round(11) == 11 ? ".5" : "")}" fill="{fill}" stroke="{edge}" stroke-width="1.6"/>
            {(Round(8) == 8 ? $"""<circle cx="{(on ? 35 : 13)}" cy="13" r="8" """ : $"""<rect x="{(on ? 27 : 5)}" y="5" width="16" height="16" rx="{Round(8)}" """)}fill="{knob}" stroke="#0a0c12" stroke-width="1"/>
            """);
    }

    /// <summary>A box with or without a tick.</summary>
    internal static Texture2D Box(int size, bool on, bool closed)
    {
        string tick = on ? $"""<path d="M7 12.5L10.8 16L17.5 8" fill="none" stroke="#{(closed ? Grey : Tick)}" stroke-width="2.8" stroke-linecap="round" stroke-linejoin="round"/>""" : "";
        return Picture(size, size, $"""<rect x="3" y="3" width="18" height="18" rx="{Round(4)}" fill="#{Dark}" stroke="#{(closed ? Faded : on ? Brass : Bright)}" stroke-width="2"/>{tick}""", 24);
    }

    private static void Sliders(Theme look)
    {
        static StyleBoxFlat Track(string fill, string edge)
        {
            var track = Style(fill, edge, Round(5), 1);
            track.SetContentMarginAll(5);
            return track;
        }
        foreach (string slider in new[] { "HSlider", "VSlider" })
        {
            look.SetStylebox("slider", slider, Track(Dark, Dim));
            look.SetStylebox("grabber_area", slider, Track(Of(s => s.Accent, "8a6a34"), Of(s => s.Accent, "a98941")));
            look.SetStylebox("grabber_area_highlight", slider, Track(Of(s => s.Accent, "a98241"), Of(s => s.Accent, "d3ac5c")));
            foreach (var (state, fill, edge) in new[] { ("grabber", Metal, "#0a0c12"), ("grabber_highlight", Of(s => "#" + s.ChosenInk, "#fff0bd"), Of(s => "#" + s.Accent, "#c39a4c")), ("grabber_disabled", "#" + Grey, "#0a0c12") })
                look.SetIcon(state, slider, Picture(24, 24, (Round(10) == 10 ? """<circle cx="12" cy="12" r="10" """ : $"""<rect x="4" y="2" width="16" height="20" rx="{Round(10)}" """) + $"""fill="{fill}" stroke="{edge}" stroke-width="2"/>"""));
        }
    }

    private static void ScrollBars(Theme look)
    {
        foreach (string bar in new[] { "VScrollBar", "HScrollBar" })
            foreach (var (part, fill) in new[] { ("scroll", Of(s => s.Inset, "15151a")), ("grabber", Dim), ("grabber_highlight", Bright), ("grabber_pressed", Of(s => s.Accent, "d3ac5c")) })
            {
                var style = Style(fill, "00000000", Round(BarWide / 2), 0);
                style.SetContentMarginAll(BarWide / 2);
                look.SetStylebox(part, bar, style);
            }
    }

    private static void Numbers(Theme look)
    {
        const string field = "SpinBox";
        foreach (string way in new[] { "up", "down" })
        {
            string line = way == "up" ? "M3 9L7 5L11 9" : "M3 5L7 9L11 5";
            foreach (var (state, icon, color) in new[] { ("", "", Of(s => s.Tones.Section, "c9a45c")), ("_hovered", "_hover", Tick), ("_pressed", "_pressed", Tick), ("_disabled", "_disabled", Grey) })
            {
                look.SetIcon(way + icon, field, Picture(14, 14, $"""<path d="{line}" fill="none" stroke="#{color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>"""));
                look.SetColor($"{way}{icon}_icon_modulate", field, Colors.White);
                look.SetStylebox($"{way}_background{state}", field, state is "_hovered" or "_pressed" ? Style(Of(s => s.Chosen, "30291f"), Bright, Round(5), 1) : new StyleBoxEmpty());
            }
        }
        look.SetConstant("buttons_width", field, 24);
    }

    /// <summary>A drawing for exactly this many pixels of the interface.</summary>
    /// <param name="field">How wide and high the drawing itself is, if it is not drawn in these pixels.</param>
    internal static Texture2D Picture(int width, int height, string shapes, int field = 0)
    {
        var image = CourtTheme.Drawing(field > 0 ? field : width, field > 0 ? field : height, shapes);
        image.Resize(width, height, Image.Interpolation.Lanczos);
        return EngineWork.Texture(image);
    }
}
