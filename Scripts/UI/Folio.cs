using Godot;

namespace CampCheck.UI;

// Layout coordinates are in the reference artwork's pixels. Scale once at the window boundary.
internal static class Folio
{
    public const string Gold = "f6d68b", Muted = "978e7e", Ink = "0a0c12", White = "f3efe6", Green = "76d68b", Line = "302a22";
    public const HorizontalAlignment Right = HorizontalAlignment.Right, Center = HorizontalAlignment.Center;
    // Panels are also built off the main thread.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(bool, bool, int), Font> Fonts = new();
    internal static Font Typeface(bool serif, bool bold, int spacing)
    {
        var key = (serif, bold, spacing);
        if (!Fonts.TryGetValue(key, out var font))
        {
            var face = new SystemFont
            {
                FontNames = serif ? ["Georgia", "Cambria", "DejaVu Serif"] : ["Segoe UI", "DejaVu Sans"],
                FontWeight = bold || serif ? 700 : 400
            };
            font = new FontVariation { BaseFont = face, SpacingGlyph = spacing };
            Fonts[key] = font;
        }
        return font;
    }

    public static T At<T>(Control p, T c, int x, int y, int w, int h) where T : Control
    {
        p.AddChild(c);
        c.Position = new(x, y);
        c.Size = new(w, h);
        return c;
    }

    public static StyleBoxFlat Style(string fill, string edge = Line, int radius = 16, int stroke = 2)
    {
        var s = new StyleBoxFlat { BgColor = new(fill), BorderColor = new(edge), CornerDetail = 12 };
        s.SetCornerRadiusAll(radius);
        s.SetBorderWidthAll(stroke);
        s.SetContentMarginAll(0);
        return s;
    }

    public static Panel Box(Control p, int x, int y, int w, int h, string fill = Ink, string edge = "241f19", int r = 22)
    {
        var panel = At(p, new Panel { MouseFilter = Control.MouseFilterEnum.Ignore }, x, y, w, h);
        panel.AddThemeStyleboxOverride("panel", Style(fill, edge, r));
        return panel;
    }

    public static Label Txt(Control p, string text, int x, int y, int w, int h, int size = 25, string color = White,
        bool serif = false, HorizontalAlignment align = HorizontalAlignment.Left, bool bold = false, int space = 0, bool wrap = false)
    {
        var l = new Label
        {
            Text = text,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = align,
            ClipText = true,
            AutowrapMode = wrap ? TextServer.AutowrapMode.WordSmart : TextServer.AutowrapMode.Off,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        l.AddThemeFontOverride("font", Typeface(serif, bold, space));
        l.AddThemeColorOverride("font_color", new Color(color));
        l.AddThemeFontSizeOverride("font_size", size);
        if (serif) { l.AddThemeColorOverride("font_shadow_color", new Color("00000099")); l.AddThemeConstantOverride("shadow_offset_y", 2); }
        return At(p, l, x, y, w, h);
    }

    public static void Rule(Control p, int x, int y, int w) =>
        At(p, new ColorRect { Color = new Color("4a403288"), MouseFilter = Control.MouseFilterEnum.Ignore }, x, y, w, 2);

    public static void Section(Control p, string title, int x, int y, int w)
    {
        var l = Txt(p, title.ToUpperInvariant(), x, y, w, 36, 21, "d3ac5c", bold: true, space: 3);
        int dx = (int)l.GetThemeFont("font").GetStringSize(l.Text, fontSize: 21).X + 18;
        if (dx < w) Rule(p, x + dx, y + 18, w - dx);
    }

    public static Button Btn(Control p, string title, int x, int y, int w, int h, Action click, bool selected = false, int size = 24)
    {
        var b = new Button { Text = title, FocusMode = Control.FocusModeEnum.None, ClipText = true, MouseDefaultCursorShape = Control.CursorShape.PointingHand };
        b.AddThemeFontOverride("font", Typeface(false, true, 0));
        b.AddThemeFontSizeOverride("font_size", size);
        b.AddThemeColorOverride("font_hover_color", new Color(Gold));
        b.AddThemeColorOverride("font_disabled_color", new Color("625e56"));
        b.AddThemeStyleboxOverride("hover", Style("272421", "977a43"));
        b.AddThemeStyleboxOverride("pressed", Style("3b3020", Gold));
        b.AddThemeStyleboxOverride("disabled", Style("101116", "201e1a"));
        Mark(b, selected);
        b.Pressed += click;
        return At(p, b, x, y, w, h);
    }

    public static void Mark(Button b, bool on)
    {
        b.AddThemeStyleboxOverride("normal", on ? Style("30291f", "806435", 13) : Style("14151b", "302b25", 13));
        b.AddThemeColorOverride("font_color", new Color(on ? Gold : "c3bbab"));
    }

    public static void Field(Control c, int size = 24)
    {
        bool search = c is LineEdit { ClearButtonEnabled: true };
        if (search)
        {
            var glyph = CourtTheme.Art(32, 32, """<circle cx="13" cy="13" r="9" fill="none" stroke="#978e7e" stroke-width="2.5"/><path d="M20 20L28 28" stroke="#978e7e" stroke-width="2.5"/>""");
            At(c, glyph, 20, 20, 32, 32);
        }
        c.AddThemeFontOverride("font", Typeface(false, false, 0));
        c.AddThemeFontSizeOverride("font_size", size);
        c.AddThemeColorOverride("font_color", new Color("cdc5b5"));
        c.AddThemeColorOverride("font_placeholder_color", new Color("827866"));
        foreach (string key in new[] { "normal", "focus", "hover", "pressed" })
        {
            var style = Style("080b10", key == "normal" ? "26221c" : "816639");
            style.ContentMarginLeft = search ? 64 : 20;
            style.ContentMarginRight = 16;
            c.AddThemeStyleboxOverride(key, style);
        }
    }

    public static Control Root(CanvasLayer layer, string name)
    {
        var root = new Control { Name = name, MouseFilter = Control.MouseFilterEnum.Ignore };
        layer.AddChild(root);
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        return root;
    }

    public static Control Window(Control root, int w, int h, string title, string subtitle, string icon, Action close,
        out Label badge, out Label sub, string foot, string end = "")
    {
        var win = Box(root, 0, 0, w, h, "101219", "433a2c", 28);
        void Layout()
        {
            var scale = Math.Min((root.Size.X - 32) / w, (root.Size.Y - 36) / h);
            win.Scale = Vector2.One * Math.Clamp(scale, .1f, title == "CHARACTER SELECT" ? .84f : 2f);
            win.Position = (root.Size - win.Size * win.Scale) / 2;
        }
        if (root.Name == "MenuRoot")
        {
            root.Resized += Layout;
            Layout();
        }
        else _ = new FloatingPanel(root,win,root.Name.ToString(),root.Name.ToString() switch { "WorldMap"=>.75f, "GuildWindow"=>.85f, _=>.55f },new Vector2(root.Name.ToString() switch { "CharacterSheetRoot"=>.04f, "QuestJournalRoot"=>.93f, _=>.47f },.36f));
        Shade(win, 2, 2, w - 4, 160, "29272a", "171922");
        Shade(win, 2, h - 76, w - 4, 74, "0b0c11", "090a10");
        Rule(win, 2, 162, w - 4);
        Rule(win, 2, h - 78, w - 4);
        Corners(win, w, h);
        Icon(win, icon, 54, 46, 76, 0);
        Txt(win, title, 158, 27, w - 790, 72, 50, Gold, true, space: 7);
        sub = Txt(win, subtitle, 158, 95, w - 800, 42, 24, Muted, space: 1);
        Box(win, w - 624, 54, 472, 60, "202127", "37312c", 30);
        badge = Txt(win, "", w - 616, 54, 456, 60, 23, "dacdb3", align: Center);
        Btn(win, "×", w - 122, 50, 68, 68, close, size: 34);
        Txt(win, foot, 54, h - 72, w - 620, 62, 22, Muted);
        Txt(win, end, w - 570, h - 72, 518, 62, 22, Muted, align: Right);
        return win;
    }

    /// <summary>The brass brackets in the four corners of a window.</summary>
    public static void Corners(Control win, int w, int h)
    {
        foreach (var x in new[] { 18, w - 18 })
            foreach (var y in new[] { 18, h - 18 })
            {
                int dx = x == 18 ? 1 : -1, dy = y == 18 ? 1 : -1;
                for (int i = 0; i < 2; i++)
                {
                    int len = i == 0 ? 44 : 18;
                    int a = x + dx * i * 8, b = y + dy * i * 8;
                    At(win, new ColorRect { Color = new("a18a58"), MouseFilter = Control.MouseFilterEnum.Ignore }, a + (dx < 0 ? -len : 0), b, len, 2);
                    At(win, new ColorRect { Color = new("a18a58"), MouseFilter = Control.MouseFilterEnum.Ignore }, a, b + (dy < 0 ? -len : 0), 2, len);
                }
            }
    }

    public static void Shade(Control p, int x, int y, int w, int h, string a, string b)
    {
        var t = new GradientTexture2D
        {
            Width = 128,
            Height = 128,
            FillFrom = new(0, 0),
            FillTo = new(.2f, 1),
            Gradient = new Gradient { Colors = [new Color(a), new Color(b)] }
        };
        At(p, new TextureRect { Texture = t, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = Control.MouseFilterEnum.Ignore }, x, y, w, h);
    }

    public static ScrollContainer Scroll(Control p, int x, int y, int w, int h, out VBoxContainer list, int gap = 8)
    {
        var scroll = At(p, new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled }, x, y, w, h);
        var bar = scroll.GetVScrollBar();
        bar.AddThemeStyleboxOverride("grabber", Style("473e31", "473e31", 6));
        bar.AddThemeStyleboxOverride("scroll", Style("101116", "101116", 6));
        list = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", gap);
        scroll.AddChild(list);
        return scroll;
    }
    public static void Clear(Control p)
    {
        foreach (Node n in p.GetChildren()) { p.RemoveChild(n); n.QueueFree(); }
    }
    public static StyleBoxFlat Highlight()
    {
        var box = Style("29241e", "856b39");
        box.BorderWidthLeft = 5;
        return box;
    }
    public static Button Row(VBoxContainer list, int height, Action click, bool active = false)
    {
        var row = Btn(list, "", 0, 0, 0, height, click);
        row.CustomMinimumSize = new(0, height);
        row.AddThemeStyleboxOverride("normal", active ? Highlight() : Style("ffffff06", "ffffff00"));
        row.AddThemeStyleboxOverride("hover", Highlight());
        return row;
    }
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(string, int), Texture2D> Icons = new();
    /// <summary>The picture for <see cref="Icon"/>, drawn once.</summary>
    internal static Texture2D Picture(string kind, int tone = 0)
    {
        bool game = kind.Contains('/');
        if (!Icons.TryGetValue((kind, tone), out var texture) && game) Icons[(kind, tone)] = texture = GameIcons.Texture(kind);
        if (texture == null)
        {
            string[] edges = ["85652b", "92a7bf", "c87332", "a49d8a", "e1aa31", "8871c9", "52bb8e", "94aa45"];
            string[] fills = ["43351b", "475362", "783f2b", "59554a", "705220", "47326e", "215740", "45562a"];
            string path = kind switch
            {
                "field_pouch" => "M40 28L54 32L68 28L62 42Q91 76 65 80H43Q17 76 46 42ZM40 42H68M58 42L70 56",
                "bone_chip" => "M33 62Q23 61 25 71Q26 77 34 76Q35 86 44 82Q51 79 46 71L72 45Q81 49 83 40Q85 31 75 32Q76 23 66 25Q59 27 62 36Z",
                "silk_thread" => "M32 30H76L68 38V70L76 78H32L40 70V38ZM40 44L68 38M40 54L68 48M40 64L68 58M43 72L68 68",
                "hide_scrap" => "M30 37L43 26Q54 40 65 26L78 37Q62 54 78 71L65 82Q54 68 43 82L30 71Q46 54 30 37Z",
                "worn_token" => "M30 54A24 24 0 1 0 78 54A24 24 0 1 0 30 54M54 40L64 54L54 68L44 54Z",
                "wind" => "M26 42H58C77 42 66 18 53 31M20 54H74C90 54 89 34 77 36M33 66H61C77 66 68 88 55 78",
                "wave" => "M20 54H33L39 37L48 76L57 26L66 68L73 46L78 54H88",
                "flame" => "M54 81C28 79 25 51 43 40Q39 56 50 53Q66 40 52 24Q78 37 72 55L81 46Q85 74 54 81ZM54 81Q38 75 56 58Q71 77 54 81",
                "bolt" => "M58 24L30 57H51L42 84L79 44H58L71 24Z",
                "Head" => "M28 64H80M32 64A22 22 0 0 1 76 64M54 42V34M38 62V70M70 62V70",
                "Neck" => "M36 32Q37 58 54 58T72 32M54 58V62M48 68A6 6 0 1 0 60 68A6 6 0 1 0 48 68",
                "Ear" => "M42 34Q54 51 66 34M54 43V52L46 63L54 75L62 63L54 52",
                "Face" => "M36 39Q54 34 72 39V56A18 18 0 0 1 36 56ZM43 50Q48 46 52 50M56 50Q61 46 65 50M48 61Q54 67 60 61",
                "Chest" => "M37 38L47 33Q54 39 61 33L71 38L68 50H62V77H46V50H40ZM46 56H62M46 63H62",
                "Arms" => "M32 53Q39 30 69 36L66 49L43 54ZM43 54L47 72L59 74L68 67L65 49",
                "Wrist" => "M42 34H66L71 65L63 73H45L37 65ZM46 46L65 48M46 56L65 58",
                "Hands" => "M42 74L41 59L36 49Q39 43 46 54V35Q50 29 53 35V47V32Q57 26 60 32V47V35Q64 31 67 35V51L70 62L66 74Z",
                "Finger" => "M40 60A14 14 0 1 0 68 60A14 14 0 1 0 40 60M46 48L54 32L62 48L54 55Z",
                "Waist" => "M31 45H77V61H31ZM48 42H60V64H48Z",
                "Legs" => "M39 31H69L66 76H56L54 50L52 76H42ZM40 40H68",
                "Feet" => "M43 32H57V54L72 63V74H41V64L43 60ZM42 68H72",
                "Shoulders" => "M32 62Q31 40 48 38L54 44L60 38Q77 40 76 62L66 58L62 70H46L42 58ZM42 58L44 48M66 58L64 48",
                "Back" => "M44 31Q54 38 64 31L76 74Q54 84 32 74ZM54 36V79M44 44L41 76M64 44L67 76",
                "OffHand" => "M34 38L54 30L74 38Q75 66 54 78Q33 66 34 38ZM54 38V68M42 50H66",
                "Range" => "M40 28Q72 54 40 80L40 28M34 54H76M68 47L76 54L68 61",
                "Ammo" => "M34 76L68 40M74 32L71 47L60 36ZM34 76L32 66M34 76L44 78M40 70L38 60M40 70L50 72",
                "spider" => "M45 46A9 9 0 1 1 63 46M41 56A13 13 0 1 0 67 56A13 13 0 1 0 41 56M42 51L32 46L26 39M42 59L26 60M45 66L33 76M66 51L76 46L82 39M66 59L82 60M63 66L75 76",
                "paw" => "M40 63C40 45 68 45 68 63C68 79 40 79 40 63ZM31 48A5 5 0 1 0 41 48A5 5 0 1 0 31 48M42 39A5 5 0 1 0 52 39A5 5 0 1 0 42 39M56 39A5 5 0 1 0 66 39A5 5 0 1 0 56 39M67 48A5 5 0 1 0 77 48A5 5 0 1 0 67 48",
                "bone" => "M37 65L64 38C58 27 72 24 72 35C84 35 81 50 70 44L43 71C49 82 34 85 34 74C23 74 26 59 37 65Z",
                "wasp" => "M54 40L47 31M54 40L61 31M45 55A9 15 0 1 0 63 55A9 15 0 1 0 45 55M45 50L32 43M62 50L76 43M45 58L32 65M63 58L76 65M46 50H62M46 58H62M54 70V75",
                "hammer" => "M32 78L58 42M46 40L57 27L76 41L66 54Z",
                "bow" => "M37 30L74 54L37 78ZM37 30Q58 54 37 78",
                "book" => "M35 33H65V73H39Q35 73 35 68ZM65 40H72V73H65M44 45H57M44 53H57",
                "leaf" => "M33 75Q36 35 74 33Q72 65 33 75L65 43M48 60L43 47M54 54L64 58",
                "star" => "M52 27L58 45L74 51L58 57L52 74L46 57L30 51L46 45ZM72 67V79M66 73H78",
                "person" => "M44 42A10 10 0 1 0 64 42A10 10 0 1 0 44 42M35 75C36 48 72 48 73 75",
                "shield" => "M34 38L54 30L74 38Q75 66 54 78Q33 66 34 38ZM54 41V63",
                "flag" => "M39 77V30L72 42L39 54",
                "Percussion" => "M35 44C35 33 73 33 73 44S35 55 35 44V65Q54 77 73 65V44M31 72L50 48L55 54L60 48L78 72",
                "Stringed" => "M55 53L70 30L80 37L63 58A15 15 0 1 1 55 53ZM47 65A4 4 0 1 1 55 65A4 4 0 1 1 47 65M51 65L71 40",
                "Singing" => "M55 65V32L73 38V46L55 41M38 65A9 9 0 1 0 56 65A9 9 0 1 0 38 65M32 38H44M38 32V44",
                "note" => "M44 66V37L73 30V60M44 46L73 39M27 66A9 9 0 1 0 45 66A9 9 0 1 0 27 66M55 60A9 9 0 1 0 73 60A9 9 0 1 0 55 60",
                "compass" => "M28 54A26 26 0 1 0 80 54A26 26 0 1 0 28 54M64 44L58 58L44 64L50 50ZM54 28V34M54 74V80M28 54H34M74 54H80",
                "moon" => "M59 32A22 22 0 1 0 75 67A23 23 0 0 1 59 32Z",
                "crown" => "M30 39L43 50L54 32L65 50L78 39L73 67H35ZM35 74H73",
                "eye" => "M27 54Q54 22 81 54Q54 86 27 54ZM46 54A8 8 0 1 0 62 54A8 8 0 1 0 46 54",
                "cross" => "M54 75V52M40 60H68M43 41A11 11 0 1 0 65 41A11 11 0 1 0 43 41",
                _ => "M38 70L68 36L77 34L76 43L56 65M47 52L65 69M35 70A4 4 0 1 0 43 70A4 4 0 1 0 35 70"
            };
            texture = CourtTheme.Vector(108, 108, $"""
              <radialGradient id="tile" cx=".28" cy=".18" r="1"><stop stop-color="#{fills[tone]}"/><stop offset="1" stop-color="#090a10"/></radialGradient>
              <rect x="1" y="1" width="106" height="106" rx="21" fill="url(#tile)" stroke="#{edges[tone]}" stroke-width="2"/>
              <path d="M7 21Q8 6 23 5H86" stroke="#fff" stroke-opacity=".15" stroke-width="3" fill="none"/>
              <g fill="none" stroke-linejoin="round" stroke-linecap="round" stroke-width="{(kind is "Percussion" or "Stringed" or "Singing" ? 2.5 : 4.5)}">
              <path d="{path}" transform="translate(0 3)" stroke="#000" opacity=".45"/><path d="{path}" stroke="#f9db90"/></g>
              """);
            Icons[(kind, tone)] = texture;
        }
        return texture;
    }

    public static TextureRect Icon(Control parent, string kind, int x, int y, int size, int tone = 0)
    {
        var texture = Picture(kind, tone);
        var rect = new TextureRect { Texture = texture, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = Control.MouseFilterEnum.Ignore };
        rect.TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps;
        return At(parent, rect, x, y, size, size);
    }
    public static Panel Tip(Control root, int width, string icon, int tone, string title, string info)
    {
        var t = Box(root, 0, 0, width, 180, "10121a", "806a40", 24);
        t.ZIndex = 90;
        Shade(t, 5, 5, width - 10, 160, "28262a", "10121a");
        Icon(t, icon, 34, 32, 108, tone);
        Txt(t, title, 168, 24, width - 190, 70, title.Length > 21 ? 28 : 38, Gold, true, wrap: true);
        Txt(t, info, 168, 92, width - 192, 50, 24, "cec4b3");
        return t;
    }
    public static void FollowRow(Control row, Func<Panel?> tooltip)
    {
        row.GuiInput += e =>
        {
            if (e is InputEventMouseMotion motion && tooltip() is { } t)
            {
                var pointer = row.GetGlobalTransform() * motion.Position;
                Follow(t, t.GetParent<Control>().GetGlobalTransform().AffineInverse() * pointer);
            }
        };
    }
    public static void Follow(Control tip, Vector2 point)
    {
        var bounds = tip.GetParent<Control>().Size;
        tip.Scale = Vector2.One * Math.Min(.64f, Math.Min((bounds.Y - 30) / tip.Size.Y, (bounds.X - 30) / tip.Size.X));
        var size = tip.Size * tip.Scale;
        float x = point.X + 24;
        if (x + size.X > bounds.X - 10) x = point.X - size.X - 24;
        tip.Position = new(Math.Max(8, x), Math.Clamp(point.Y + 18, 8, bounds.Y - size.Y - 8));
    }
}
