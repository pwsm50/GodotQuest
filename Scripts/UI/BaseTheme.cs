using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// The look of everything that Godot draws by itself: toggles, check boxes, sliders, scroll bars, the arrows of number fields
/// and menus. It replaces Godot's own look for the whole game, so a new CheckButton or HSlider needs nothing of its own.
/// </summary>
internal static class BaseTheme
{
    private const string Dark = "080b10", Dim = "5a4a30", Brass = "ad8955", Faded = "37312c", Grey = "625e56", Bright = "806435";

    /// <summary>Once at the start, before the first window.</summary>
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
        var (fill, edge, knob) = closed ? ("#101116", "#" + Faded, "#" + Faded) : on ? ("#5a431d", "#c39a4c", "url(#gold)") : ("#" + Dark, "#" + Dim, "#978e7e");
        return Picture(48, 26, $"""
            <rect x="1.5" y="1.5" width="45" height="23" rx="11.5" fill="{fill}" stroke="{edge}" stroke-width="1.6"/>
            <circle cx="{(on ? 35 : 13)}" cy="13" r="8" fill="{knob}" stroke="#0a0c12" stroke-width="1"/>
            """);
    }

    /// <summary>A box with or without a tick.</summary>
    internal static Texture2D Box(int size, bool on, bool closed)
    {
        string tick = on ? $"""<path d="M7 12.5L10.8 16L17.5 8" fill="none" stroke="#{(closed ? Grey : Gold)}" stroke-width="2.8" stroke-linecap="round" stroke-linejoin="round"/>""" : "";
        return Picture(size, size, $"""<rect x="3" y="3" width="18" height="18" rx="4" fill="#{Dark}" stroke="#{(closed ? Faded : on ? Brass : Bright)}" stroke-width="2"/>{tick}""", 24);
    }

    private static void Sliders(Theme look)
    {
        static StyleBoxFlat Track(string fill, string edge)
        {
            var track = Style(fill, edge, 5, 1);
            track.SetContentMarginAll(5);
            return track;
        }
        foreach (string slider in new[] { "HSlider", "VSlider" })
        {
            look.SetStylebox("slider", slider, Track(Dark, Dim));
            look.SetStylebox("grabber_area", slider, Track("8a6a34", "a98941"));
            look.SetStylebox("grabber_area_highlight", slider, Track("a98241", "d3ac5c"));
            foreach (var (state, fill, edge) in new[] { ("grabber", "url(#gold)", "#0a0c12"), ("grabber_highlight", "#fff0bd", "#c39a4c"), ("grabber_disabled", "#" + Grey, "#0a0c12") })
                look.SetIcon(state, slider, Picture(24, 24, $"""<circle cx="12" cy="12" r="10" fill="{fill}" stroke="{edge}" stroke-width="2"/>"""));
        }
    }

    private static void ScrollBars(Theme look)
    {
        foreach (string bar in new[] { "VScrollBar", "HScrollBar" })
            foreach (var (part, fill) in new[] { ("scroll", "15151a"), ("grabber", Dim), ("grabber_highlight", Bright), ("grabber_pressed", "d3ac5c") })
            {
                var style = Style(fill, "00000000", BarWide / 2, 0);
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
            foreach (var (state, icon, color) in new[] { ("", "", "c9a45c"), ("_hovered", "_hover", Gold), ("_pressed", "_pressed", Gold), ("_disabled", "_disabled", Grey) })
            {
                look.SetIcon(way + icon, field, Picture(14, 14, $"""<path d="{line}" fill="none" stroke="#{color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>"""));
                look.SetColor($"{way}{icon}_icon_modulate", field, Colors.White);
                look.SetStylebox($"{way}_background{state}", field, state is "_hovered" or "_pressed" ? Style("30291f", Bright, 5, 1) : new StyleBoxEmpty());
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
