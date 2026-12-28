using CampCheck.Game.Combat;
using Godot;
using CampCheck.Game.Items;

namespace CampCheck.UI;

internal static class CourtTheme
{
    public static readonly Color Brass = new("ad8955");
    public static readonly Color Ivory = new("f8e9cc");
    public static readonly Color Violet = new("cba9ff");
    public static Font Serif() => new SystemFont { FontNames = ["Georgia", "Cambria", "DejaVu Serif", "serif"] };

    public static Label Heading(string text, int size)
    {
        var label = UiKit.Label(text, size, Ivory, false);
        label.AddThemeFontOverride("font", Serif());
        return label;
    }

    public static Texture2D Vector(int w, int h, string shapes)
    {
        using var image = Drawing(w, h, shapes);
        image.GenerateMipmaps(); // Keeps the drawing readable at small sizes.
        return ImageTexture.CreateFromImage(image);
    }

    /// <summary>The same drawing before it goes to the graphics card. Reading a texture back is slow.</summary>
    internal static Image Drawing(int w, int h, string shapes)
    {
        var image = new Image();
        var svg = $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">
            <defs>
              <linearGradient id="gold" x2="0" y2="1"><stop stop-color="#fff4c8"/><stop offset=".52" stop-color="#d7a455"/><stop offset="1" stop-color="#79522a"/></linearGradient>
              <linearGradient id="steel" x2="1" y2=".4"><stop stop-color="#393048"/><stop offset=".45" stop-color="#b5a8ca"/><stop offset=".51" stop-color="#645677"/><stop offset="1" stop-color="#292438"/></linearGradient>
              <radialGradient id="glow"><stop stop-color="#ad64ff" stop-opacity=".62"/><stop offset="1" stop-color="#48168c" stop-opacity="0"/></radialGradient>
            </defs>
            {shapes}</svg>
            """;
        if (image.LoadSvgFromString(svg, 2) != Error.Ok) throw new InvalidOperationException("Invalid UI ornament");
        return image;
    }

    public static TextureRect Art(int w, int h, string shapes) => new()
    {
        Texture = Vector(w,h,shapes), CustomMinimumSize = new Vector2(w,h),
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
        MouseFilter = Control.MouseFilterEnum.Ignore
    };

    public static StyleBoxTexture Selection()
    {
        var style = new StyleBoxTexture
        {
            Texture = Vector(710, 80, """
                <defs>
                <linearGradient id="band"><stop stop-color="#37246a"/><stop offset=".42" stop-color="#27194d" stop-opacity=".9"/><stop offset="1" stop-color="#211739" stop-opacity="0"/></linearGradient>
                <linearGradient id="edge"><stop stop-color="#f8f1ff"/><stop offset=".28" stop-color="#b9a6ff"/><stop offset="1" stop-color="#7861ff" stop-opacity="0"/></linearGradient>
                </defs>
                <path d="M706 8H40L8 40L40 72H706" fill="url(#band)" stroke="url(#edge)" stroke-width="2"/>
                <path d="M675 4H38L2 40L38 76H675" fill="none" stroke="url(#edge)" opacity=".48"/>
                <path d="M12 40L32 32L27 40L32 48Z" fill="url(#gold)"/>
                """),
            ContentMarginLeft = 154, ContentMarginRight = 0, ContentMarginTop = 0, ContentMarginBottom = 0
        };
        return style;
    }

    public static StyleBoxTexture Heraldry(bool target)
    {
        int h = target ? 150 : 220;
        string jewel = target ? "#dc4038" : "#6c58f0";
        return new StyleBoxTexture {
            ContentMarginLeft = 112, ContentMarginRight = 22, ContentMarginTop = 18, ContentMarginBottom = 16,
            Texture = Vector(460,h,$"""
              <path fill="#080811" fill-opacity=".94" stroke="url(#gold)" stroke-width="2" d="M12 24L32 5H420Q435 17 456 18L448 35V{h-35}L456 {h-18}Q435 {h-17} 420 {h-5}H32L12 {h-24}Z"/>
              <path fill="none" stroke="#906b43" d="M54 10H416L442 27V{h-28}L416 {h-10}H54"/>
              <g transform="translate(58 {h/2})">
                <path fill="#211b30" stroke="url(#gold)" stroke-width="2" d="M0 -64L16 -44L49 -53L42 -20L55 0L40 15L34 38L0 64L-34 38L-40 15L-55 0L-42 -20L-49 -53L-16 -44Z"/>
                <circle r="44" fill="#090911" stroke="url(#gold)" stroke-width="5"/>
                <circle r="38" fill="{jewel}" fill-opacity=".25" stroke="url(#steel)" stroke-width="2"/>
                <path fill="url(#gold)" d="M0 -50L11 -14L32 -22L21 0L32 22L10 14L0 50L-10 14L-32 22L-21 0L-32 -22L-11 -14Z"/>
                <path fill="{jewel}" stroke="#33213c" stroke-width="3" d="M0 -32L18 0L0 32L-18 0Z"/>
                <path fill="#fff" opacity=".6" d="M0 -29V0L-15 0Z"/>
              </g>
              """)
        };
    }

    public static StyleBoxTexture Gauge(Color color) => new() {
        Texture = Vector(128,20,$"""
          <rect width="128" height="20" fill="#{color.ToHtml(false)}"/>
          <path fill="#fff" opacity=".22" d="M0 1H128V6H0Z"/>
          <path fill="#000" opacity=".32" d="M0 15H128V20H0Z"/>
          <path stroke="#ffda92" opacity=".6" d="M0 1H128M0 19H128"/>
          """)
    };

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(int,int),Texture2D> Sigils = new();
    public static Texture2D Sigil(AbilityDef a)
    {
        int family = a.HealMax>0 || a.HpPerTick>0 || a.HasFlag(CombatEngine.HealingFlag) ? 1 :
            a.HpPerTick<0 ? 2 : a.DamageMax>0 ? 3 : a.RunSpeedPct > 0 || a.HastePct > 0 ? 6 :
            a.Flags.Any(f => f is "mez" or "lull" or "utility") || a.SlowPct > 0 ? 7 :
            a.ResistModifiers.Count > 0 || a.AcModifier > 0 ? 4 : a.Kind == AbilityKind.Song ? 0 : a.Kind == AbilityKind.Spell ? 4 : 5;
        int hue = a.HastePct>0 ? 5 : a.SlowPct>0 ? 4 : a.AcModifier>0 ? 0 : family;
        if (Sigils.TryGetValue((family,hue),out var icon)) return icon;
        string[] palette = ["bb63ff","3ad686","e651b8","ff6633","57beff","f7bf57","38c6ff","e397ff"];
        string[] forms = [
            "M26 24L62 14V54C62 66 39 70 42 57Q44 50 56 50V28L32 35V63C32 76 9 78 12 65Q14 58 26 58Z",
            "M33 12H47V33H68V47H47V68H33V47H12V33H33Z",
            "M40 10Q45 24 57 39A21 21 0 1 1 23 39Z",
            "M46 9L17 44H35L26 72L65 31H45L60 9Z",
            "M40 10Q52 21 64 20Q66 53 40 70Q14 53 16 20Q28 21 40 10Z",
            "M9 65L24 50L15 40L19 36L29 45L55 15L70 10L65 26L35 51L45 61L40 66L30 56L15 71Z",
            "M7 20L68 11L49 33L21 38L41 24ZM13 45L54 39L38 55L18 60L29 48Z",
            "M7 40Q40 3 73 40Q40 77 7 40ZM25 40A15 15 0 1 0 55 40A15 15 0 1 0 25 40Z"];
        return Sigils[(family,hue)] = Vector(80,80,$"""
          <radialGradient id="aura"><stop stop-color="#{palette[hue]}"/><stop offset="1" stop-color="#090714"/></radialGradient>
          <rect x="1" y="1" width="78" height="78" rx="7" stroke="#{palette[hue]}" stroke-width="2" fill="url(#aura)"/>
          <circle cx="40" cy="40" r="30" fill="none" stroke="#fff" opacity=".35"/>
          <path fill="#{palette[hue]}" stroke="#fff" stroke-width="2" d="{forms[family]}"/>
          <path fill="white" d="M13 7L15 13L21 15L15 17L13 23L11 17L5 15L11 13Z"/>
          """);
    }

    public static void Frame(Control host)
    {
        foreach (int x in new[] { 0, 1 })
        foreach (int y in new[] { 0, 1 })
        {
            var corner = Art(112,112, """
                <path fill="#0a0910" stroke="url(#gold)" stroke-width="2" d="M111 12H50L32 3L9 9L3 32L12 50V111L16 63L24 43L43 24L63 16Z"/>
                <path fill="url(#gold)" d="M8 8Q22 18 57 16Q36 20 31 31Q20 36 16 57Q18 22 8 8M24 24L70 19L41 26L26 41L19 70Z"/>
                <path fill="#8643b6" stroke="#ffde94" stroke-width="2" d="M11 11L26 16L30 30L16 26Z"/>
                """);
            host.AddChild(corner);
            corner.AnchorLeft = corner.AnchorRight = x;
            corner.AnchorTop = corner.AnchorBottom = y;
            corner.OffsetLeft = x == 0 ? -12 : -100;
            corner.OffsetRight = x == 0 ? 100 : 12;
            corner.OffsetTop = y == 0 ? -12 : -100;
            corner.OffsetBottom = y == 0 ? 100 : 12;
            corner.FlipH = x == 1;
            corner.FlipV = y == 1;
        }
    }

    public static TextureRect Seal() => Art(500,160, """
        <circle cx="250" cy="80" r="80" fill="url(#glow)"/>
        <g stroke="url(#gold)" fill="none" stroke-width="2">
        <circle cx="250" cy="80" r="59"/><circle cx="250" cy="80" r="53" stroke-width="1"/>
        <path d="M4 113H140Q180 113 184 72L203 97L188 92Q170 118 130 120L174 120L203 108
                 M496 113H360Q320 113 316 72L297 97L312 92Q330 118 370 120L326 120L297 108"/>
        <path d="M183 81L205 51L217 39L211 23L250 5L289 23L283 39L295 51L317 81L292 111L250 151L208 111Z"/>
        </g>
        <path fill="url(#gold)" d="M246 12L250 2L254 12L253 42L276 38L288 51L255 47L250 57L245 47L212 51L224 38L247 42Z"/>
        <path fill="#a465ff" stroke="#e8deff" stroke-width="2" d="M242 51L250 56L258 51L255 119L250 145L245 119Z"/>
        <path fill="#f4eaff" d="M250 57L256 53L250 137Z"/>
        <path stroke="#ffdf9f" fill="#6923ae" stroke-width="2" d="M250 32L259 43L250 55L241 43Z"/>
        """);

    public static TextureRect Rule() => Art(540,24, """
        <path d="M0 12L247 11L258 6L270 12L282 6L293 11L540 12L293 13L282 18L270 12L258 18L247 13Z" fill="url(#gold)"/>
        <path d="M270 2L280 12L270 22L260 12Z" fill="#15101c" stroke="#c09a61"/><path d="M270 7L275 12L270 17L265 12Z" fill="#f2d297"/>
        """);

    public static Button Tab(string title, Action onClick, bool selected = false)
    {
        var b = new Button { Text = title, FocusMode = Control.FocusModeEnum.None,
            CustomMinimumSize = new Vector2(176,58), MouseDefaultCursorShape = Control.CursorShape.PointingHand };
        b.AddThemeFontOverride("font",Serif());
        b.AddThemeFontSizeOverride("font_size",25);
        b.AddThemeColorOverride("font_color",selected ? Colors.White : Ivory);
        var active = Panel(new Color("28143e"), Violet);
        active.ShadowSize = 10;
        active.ShadowColor = new Color("9c52ff55");
        b.AddThemeStyleboxOverride("normal",selected ? active : Panel(new Color("0b0a10"),new Color("6d563b")));
        b.AddThemeStyleboxOverride("hover",active);
        b.AddThemeStyleboxOverride("pressed",Panel(new Color("3c2053"),Ivory));
        b.Pressed += onClick;
        return b;
    }

    public static StyleBoxFlat Panel(Color fill, Color edge)
        => UiKit.PanelStyle(fill,edge,4,1,10);

    public static PanelContainer Inset(Control child, int width)
    {
        var panel = UiKit.Panel(child,UiKit.PanelStyle(new Color("0c0c14e8"),new Color("675137"),4,1,21));
        panel.CustomMinimumSize = new Vector2(width,0);
        panel.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        return panel;
    }

    public static TextureRect Slot(EquipSlot slot)
    {
        string path = slot switch
        {
            EquipSlot.Head => "M9 38V22Q10 6 28 5Q46 6 47 22V38L34 49V32L44 23L30 27L28 43L26 27L12 23L22 32V49Z",
            EquipSlot.Neck => "M5 4L28 27L51 4L34 29L41 36L28 52L15 36L22 29ZM28 30L22 36L28 45L34 36Z",
            EquipSlot.Face => "M4 14L28 22L52 14L45 36L32 40L28 32L24 40L11 36ZM12 23L17 31L24 28ZM44 23L39 31L32 28Z",
            EquipSlot.Chest => "M6 12L19 5Q28 23 37 5L50 12L42 25L40 45L28 51L16 45L14 25ZM16 21L28 32L40 21L28 26Z",
            EquipSlot.Arms => "M4 35Q7 3 35 9L51 26L33 23L20 39ZM6 39L21 43L35 28L43 30L23 50Z",
            EquipSlot.Wrist1 or EquipSlot.Wrist2 => "M16 5L46 13L33 48L10 42ZM19 13L19 18L39 22L40 18ZM15 33L14 37L31 41L32 37Z",
            EquipSlot.Hands => "M15 49L14 35L4 21L8 17L19 26L15 8L21 6L25 21L25 3H31L32 21L36 6L42 8L39 24L46 13L51 17L42 35L40 49Z",
            EquipSlot.Legs => "M10 5H46L43 50H31L28 21L25 50H13ZM14 10V13H42V10Z",
            EquipSlot.Feet => "M23 5H46L41 30L45 48H6Q4 40 18 36L26 29ZM25 12V16H42V12Z",
            EquipSlot.Waist => "M4 18H52V38H4ZM16 14V42H40V14ZM21 19H35V37H21Z",
            EquipSlot.MainHand => "M5 46L16 35L8 25L12 23L20 29L42 6L52 4L50 14L27 36L33 44L31 48L21 40L10 51Z",
            EquipSlot.Ear1 or EquipSlot.Ear2 => "M28 4A9 9 0 1 0 28 22A9 9 0 1 0 28 4ZM28 9A4 4 0 1 0 28 17A4 4 0 1 0 28 9ZM28 22L40 39L28 53L16 39Z",
            _ => "M28 12A20 20 0 1 0 28 52A20 20 0 1 0 28 12ZM28 19A13 13 0 1 0 28 45A13 13 0 1 0 28 19ZM16 9L28 2L40 9L28 22Z"
        };
        return Art(56,56,$"""
            <circle cx="28" cy="28" r="29" fill="url(#glow)" opacity=".7"/>
            <path d="{path}" transform="translate(1 2)" fill="#020207" stroke="#000" stroke-width="3"/>
            <path d="{path}" fill="url(#steel)" stroke="url(#gold)" stroke-width="1.8" fill-rule="evenodd"/>
            <path d="M9 15L11 10L16 9L11 8L9 3L8 8L3 9L8 10Z" fill="#fff1ca"/>
            """);
    }
}
