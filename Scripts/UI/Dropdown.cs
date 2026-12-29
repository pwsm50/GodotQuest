using System.Collections.Concurrent;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// The one list to pick from in the whole interface: a field with a brass arrow, and a dark list with a brass edge whose
/// text is as large as that of the field. Call <see cref="Folio.Field"/> on it for another text size.
/// </summary>
internal sealed partial class Dropdown : OptionButton
{
    private static readonly ConcurrentDictionary<int, Theme> Themes = new();
    private static readonly Lazy<Texture2D> Arrow = new(() => ArrowOf("c9a45c"));
    private static readonly ConcurrentDictionary<UiTheme, Texture2D> Arrows = new();
    private static Texture2D ArrowOf(string color) =>
        BaseTheme.Picture(18, 18, $"""<path d="M4 7L12 16L20 7" fill="none" stroke="#{color}" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"/>""", 24);
    internal static Texture2D ArrowFor(Skin skin) => Arrows.GetOrAdd(skin.Id, _ => ArrowOf(skin.Tones.Section));

    /// <summary>After another theme was chosen. Every list asks for its look when it opens.</summary>
    internal static void Forget() => Themes.Clear();

    internal Dropdown()
    {
        FocusMode = FocusModeEnum.None;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        Field(this, 20);
        AddThemeStyleboxOverride("hover_pressed", GetThemeStylebox("pressed"));
        foreach (string state in new[] { "font_hover_color", "font_pressed_color", "font_hover_pressed_color" })
            AddThemeColorOverride(state, new Color(Gold));
        AddThemeIconOverride("arrow", Arrow.Value);
        AddThemeConstantOverride("arrow_margin", 14);
        GetPopup().AboutToPopup += FitList;
    }

    /// <summary>Only now, because the window sets the text size after this field is made. Godot scales the list with the window by itself.</summary>
    private void FitList() => Dress(GetPopup(), GetThemeFontSize("font_size"));

    /// <summary>Gives a menu the look of the lists.</summary>
    internal static void Dress(PopupMenu menu, int size)
    {
        var look = Look(size);
        if (menu.Theme != look) menu.Theme = look;
    }

    internal static Theme Look(int size) => Themes.GetOrAdd(Math.Clamp(size, 10, 48), MakeLook);

    private static Theme MakeLook(int size)
    {
        const string menu = "PopupMenu";
        var look = new Theme();
        var panel = Style("0c0e14", "77603a", Math.Max(6, size / 2), 1);
        if (Skin.Current is { } skin) { (panel.BgColor, panel.BorderColor) = (new Color(skin.Solid), new Color(skin.ButtonEdge)); panel.SetCornerRadiusAll(skin.InsetRound); }
        panel.SetContentMarginAll(Math.Max(4, size / 3));
        panel.ShadowColor = new Color(0, 0, 0, .5f);
        panel.ShadowSize = 10;
        look.SetStylebox("panel", menu, panel);
        var hover = Style("30291f", "806435", Math.Max(4, size / 3), 1);
        if (Skin.Current is { } chosen) { (hover.BgColor, hover.BorderColor) = (new Color(chosen.Chosen), new Color(chosen.Accent)); hover.SetCornerRadiusAll(Math.Min(chosen.InsetRound, size / 3)); }
        look.SetStylebox("hover", menu, hover);
        look.SetStylebox("separator", menu, new StyleBoxLine { Color = Skin.Lines("4a403288"), Thickness = 1 });
        look.SetFont("font", menu, Skin.Current?.Typeface(false, false, 0) ?? Typeface(false, false, 0));
        look.SetFontSize("font_size", menu, size);
        look.SetColor("font_color", menu, Skin.Ink("cdc5b5"));
        look.SetColor("font_hover_color", menu, new Color(Skin.Current?.ChosenInk ?? Gold));
        look.SetColor("font_disabled_color", menu, Skin.Ink("625e56"));
        look.SetColor("font_accelerator_color", menu, Skin.Ink(Muted));
        look.SetConstant("v_separation", menu, size / 2);
        look.SetConstant("h_separation", menu, size / 2);
        look.SetConstant("item_start_padding", menu, size / 2);
        look.SetConstant("item_end_padding", menu, size);

        // One of several: a gem beside the chosen one, nothing beside the others.
        Texture2D Mark(string shapes) => BaseTheme.Picture(Math.Max(8, size * 4 / 5), Math.Max(8, size * 4 / 5), shapes, 24);
        const string gem = """<path d="M12 3L20 12L12 21L4 12Z" """;
        look.SetIcon("radio_checked", menu, Mark(gem + $"""fill="#{Skin.Current?.Accent ?? "f6d68b"}" stroke="#{Skin.Current?.Edge ?? "ad8955"}" stroke-width="2"/>"""));
        look.SetIcon("radio_checked_disabled", menu, Mark(gem + """fill="#625e56"/>"""));
        // Any number of them: boxes.
        int side = Math.Max(8, size * 4 / 5);
        foreach (bool on in new[] { true, false })
        {
            look.SetIcon(on ? "checked" : "unchecked", menu, BaseTheme.Box(side, on, false));
            look.SetIcon(on ? "checked_disabled" : "unchecked_disabled", menu, BaseTheme.Box(side, on, true));
        }
        var none = Mark("");
        look.SetIcon("radio_unchecked", menu, none);
        look.SetIcon("radio_unchecked_disabled", menu, none);
        return look;
    }
}
