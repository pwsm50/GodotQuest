using Godot;

namespace CampCheck.UI;

/// <summary>
/// Puts a theme on everything in the tree: it takes the boxes, colors and fonts that a window gave its parts, and puts those of the
/// theme in their place. What a window sets later is dressed at once too, and new windows as they enter the tree. Without a theme it
/// does nothing at all, and taking a theme off gives every part back exactly what its window gave it.
/// </summary>
internal static class Dresser
{
    private static readonly StringName[] Boxes = ["panel", "normal", "hover", "pressed", "disabled", "focus", "hover_pressed", "read_only"];
    private static readonly StringName[] Inks = ["font_color", "font_hover_color", "font_pressed_color", "font_disabled_color", "font_focus_color", "font_hover_pressed_color", "font_placeholder_color", "font_uneditable_color", "default_color"];
    private static readonly StringName[] Faces = ["font", "normal_font", "bold_font"];
    private static readonly StringName Normal = "normal", Panel = "panel", ArrowIcon = "arrow", Shadow = "font_shadow_color", Outline = "font_outline_color", FontColor = "font_color", Font = "font", DefaultColor = "default_color", NormalFont = "normal_font";

    /// <summary>What lies behind a text: the world, a frame of the theme, or a strip that stays dark.</summary>
    private enum Ground { World, Frame, Dark }

    private sealed class Worn
    {
        internal readonly Dictionary<StringName, (StyleBox Own, StyleBox Put)> Boxes = [];
        /// <summary>What it lay in when it was dressed, or 0 while it still waits.</summary>
        internal ulong In;
        internal readonly Dictionary<StringName, (Color Own, Color Put)> Inks = [];
        internal readonly Dictionary<StringName, (Font? Own, Font Put)> Faces = [];
        internal (Texture2D? Own, Texture2D? Put)? Picture, Arrow;
        internal (Color Own, Color Put)? Rect, Tint;
        /// <summary>Texts that had no color of their own.</summary>
        internal readonly HashSet<StringName> Bare = [];
        internal bool Strip;
        internal Ground Behind;
        internal Action? Later;
    }

    private static readonly Dictionary<ulong, Worn> All = [];
    private static int _sweepAt = 4000;
    private static bool _busy, _listening, _leaving;
    internal static int CountForTest => All.Count;
    /// <summary>The color that a window gave to a text, whatever theme is on.</summary>
    internal static Color InkForTest(Control text) => All.TryGetValue(text.GetInstanceId(), out var worn) && worn.Inks.TryGetValue(FontColor, out var ink) ? ink.Own : text.GetThemeColor(FontColor);

    /// <summary>After another theme was chosen: takes off the old one, and puts on the new one if there is one.</summary>
    internal static void Refresh()
    {
        if (Engine.GetMainLoop() is not SceneTree tree) return;
        foreach (var (id, worn) in All.ToArray())
            if (GodotObject.IsInstanceIdValid(id) && GodotObject.InstanceFromId(id) is Control control) Undress(control, worn);
            else foreach (var (_, put) in worn.Boxes.Values) (put as SkinBox)?.Drop();
        All.Clear();
        Waiting.Clear();
        if (!_leaving) { _leaving = true; tree.Root.TreeExiting += () => { foreach (var worn in All.Values) foreach (var (_, put) in worn.Boxes.Values) (put as SkinBox)?.Drop(); }; }
        if (Skin.Current == null)
        {
            if (_listening) { tree.NodeAdded -= Added; tree.ProcessFrame -= DressSome; _listening = false; }
        }
        else
        {
            if (!_listening) { tree.NodeAdded += Added; tree.ProcessFrame += DressSome; _listening = true; }
            Walk(tree.Root, n => Added(n));
        }
        Walk(tree.Root, n => { if (n is CanvasItem item) item.QueueRedraw(); });
    }

    private static void Walk(Node from, Action<Node> act)
    {
        act(from);
        foreach (var child in from.GetChildren(true)) Walk(child, act);
    }

    private static void Added(Node node)
    {
        if (node is CanvasLayer { Visible: false } layer && Layers.Add(layer.GetInstanceId())) layer.VisibilityChanged += () => Show(layer);
        else if (node is Window { Visible: false } window && Layers.Add(window.GetInstanceId())) window.VisibilityChanged += () => Show(window);
        if (node is not Control control) return;
        ulong id = control.GetInstanceId();
        if (!All.TryGetValue(id, out var worn))
        {
            for (Node? at = control; at is Control part; at = at.GetParent()) if (part.HasMeta("skin") && Skin.MarkOf(part) == "alone") return;
            if (All.Count > _sweepAt) Sweep();
            All[id] = worn = new Worn();
            var mine = worn;
            // A control can be deleted while its window still holds it: then this never comes.
            worn.Later = () => { if (!_busy) Dress(control, mine); };
            control.ThemeChanged += worn.Later;
        }
        // A window that is taken out and put back comes with all it has.
        else if (worn.In != 0 && control.GetParent() is Control { } parent && parent.GetInstanceId() == worn.In) return;
        if (worn.In == 0 && !control.IsVisibleInTree())
        {
            Waiting.Enqueue(control);
            if (!control.Visible) control.VisibilityChanged += () => Show(control);
            return;
        }
        Dress(control, worn);
    }

    // Most windows are closed when a zone begins. They are dressed little by little, or at the moment they open.
    private const double MsPerFrame = 1.5;
    private static readonly Queue<Control> Waiting = [];

    private static readonly HashSet<ulong> Layers = [];

    /// <summary>Dresses what was closed until now.</summary>
    internal static void Show(Node opened)
    {
        if (Waiting.Count > 0) Walk(opened, n => { if (n is Control control && All.TryGetValue(n.GetInstanceId(), out var worn) && worn.In == 0) Dress(control, worn); });
    }

    private static void DressSome()
    {
        if (Waiting.Count == 0) return;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        while (clock.Elapsed.TotalMilliseconds < MsPerFrame && Waiting.TryDequeue(out var control))
            if (GodotObject.IsInstanceValid(control) && All.TryGetValue(control.GetInstanceId(), out var worn) && worn.In == 0) Dress(control, worn);
    }

    private static void Sweep()
    {
        foreach (var (id, worn) in All.Where(e => !GodotObject.IsInstanceIdValid(e.Key)).ToArray())
        {
            foreach (var (_, put) in worn.Boxes.Values) (put as SkinBox)?.Drop();
            All.Remove(id);
        }
        Layers.RemoveWhere(id => !GodotObject.IsInstanceIdValid(id));
        _sweepAt = Math.Max(4000, All.Count * 2);
    }

    private static Ground BehindOf(Control control)
    {
        if (Skin.MarkOf(control) == "dim") return Ground.Dark;
        for (Node? at = control.GetParent(); at is Control part; at = at.GetParent())
        {
            string mark = part.HasMeta("skin") ? Skin.MarkOf(part) : "";
            if (mark == "dim") return Ground.Dark;
            if (!All.TryGetValue(part.GetInstanceId(), out var worn)) continue;
            foreach (var name in new[] { Panel, Normal })
                if (worn.Boxes.TryGetValue(name, out var box) && box.Own is StyleBoxFlat flat && SkinBox.Covers(flat)) return Ground.Frame;
            // Some windows lay their background beside their contents.
            if (part.GetChildCount() > 1 && part.GetChild(0) is Control first && first != control && All.TryGetValue(first.GetInstanceId(), out var back) && back.Boxes.TryGetValue(Panel, out var ground)
                && ground.Own is StyleBoxFlat under && SkinBox.Covers(under) && first.Size.X >= part.Size.X * .9f && first.Size.Y >= part.Size.Y * .9f) return Ground.Frame;
            if (part is not Godot.Panel and not PanelContainer) return worn.Behind;
        }
        return Ground.World;
    }

    private static bool Nested(Control control)
    {
        for (Node? at = control.GetParent(); at is Control part; at = at.GetParent())
            if (All.TryGetValue(part.GetInstanceId(), out var worn) && worn.Boxes.TryGetValue(Panel, out var box) && box.Own is StyleBoxFlat flat && SkinBox.Covers(flat)) return true;
        return false;
    }

    private static void Dress(Control control, Worn worn)
    {
        if (Skin.Current is not { } skin) return;
        _busy = true;
        control.BeginBulkThemeOverride();
        try
        {
            string mark = control.HasMeta("skin") ? Skin.MarkOf(control) : "";
            worn.In = control.GetParent()?.GetInstanceId() ?? 1;
            worn.Behind = BehindOf(control);
            Box(control, worn, skin, mark);
            if (control is Label or BaseButton or LineEdit or TextEdit or RichTextLabel) Text(control, worn, skin, mark);
            else if (control is TextureRect picture) Picture(picture, worn, skin, mark);
            else if (control is ColorRect rect) Rect(rect, worn, skin, mark);
        }
        finally
        {
            control.EndBulkThemeOverride();
            _busy = false;
        }
    }

    private static void Box(Control control, Worn worn, Skin skin, string mark)
    {
        bool button = control is BaseButton or LineEdit or TextEdit;
        bool? nested = null;
        bool changed = false;
        foreach (var name in Boxes)
        {
            if (!control.HasThemeStyleboxOverride(name)) { Forget(name); continue; }
            var now = control.GetThemeStylebox(name);
            if (worn.Boxes.TryGetValue(name, out var had) && had.Put == now) continue;
            Forget(name);
            if (now is StyleBoxTexture band && button)
            {
                worn.Boxes[name] = (band, skin.Band);
                control.AddThemeStyleboxOverride(name, skin.Band);
                continue;
            }
            if (now is not StyleBoxFlat own || worn.Strip && name == Normal) continue;
            var put = new SkinBox(own, name.ToString(), button, nested ??= Nested(control), mark == "dim");
            worn.Boxes[name] = (own, put);
            changed |= name == Normal;
            control.AddThemeStyleboxOverride(name, put);
        }
        // Texts that lie on a button go with its ground.
        if (changed && control is Godot.Button)
            foreach (var child in control.GetChildren())
                if (child is Label label && All.TryGetValue(label.GetInstanceId(), out var text)) Repaint(label, text);
        void Forget(StringName name) { if (worn.Boxes.Remove(name, out var old)) (old.Put as SkinBox)?.Drop(); }
    }

    private static void Repaint(Label label, Worn worn)
    {
        _busy = true;
        if (worn.Inks.Remove(FontColor, out var ink) && label.GetThemeColor(FontColor) == ink.Put) label.AddThemeColorOverride(FontColor, ink.Own);
        Dress(label, worn);
        _busy = true;
    }

    private static void Text(Control control, Worn worn, Skin skin, string mark)
    {
        var tones = worn.Behind == Ground.Frame ? skin.Tones : skin.Dark;
        // Buttons stand on their own ground, unless they have none.
        var ground = control is Godot.Button or LineEdit or TextEdit && worn.Boxes.TryGetValue(Normal, out var box) ? box.Own as StyleBoxFlat : null;
        bool field = ground != null && ground.BgColor.V < .07f && !Skin.IsChosen(ground.BgColor), solid = ground != null && (SkinBox.IsFaint(ground) || ground is { BgColor.A: > .1f, BgColor.V: < .8f } && !field);
        if (ground is { BgColor.A: > .45f, BgColor.V: < .8f } && field) tones = skin.Tones;
        // A name in gold or plain white is only a name.
        bool meant = mark == "meant" && control.GetThemeColor(FontColor) is var shown && (worn.Inks.TryGetValue(FontColor, out var before) && before.Put == shown ? before.Own : shown) is var color && color != new Color(Folio.Gold) && color != new Color(Folio.White);
        foreach (var name in Inks)
        {
            if (!control.HasThemeColorOverride(name))
            {
                worn.Inks.Remove(name);
                // Texts without a color of their own are white, which a light theme can't show.
                if (!(tones.Light && (name == FontColor && control is Label or Godot.Button || name == DefaultColor && control is RichTextLabel))) continue;
                worn.Bare.Add(name);
            }
            var now = control.GetThemeColor(name);
            if (worn.Inks.TryGetValue(name, out var had) && had.Put == now) continue;
            Color put;
            if (mark == "colored" || meant) put = now;
            else if (solid)
            {
                bool chosen = Skin.IsChosen(ground!.BgColor);
                now.ToHsv(out float hue, out float full, out _);
                put = new Color(name.ToString() switch
                {
                    "font_disabled_color" => skin.ButtonInk + "80",
                    "font_placeholder_color" => skin.ButtonInk + "a0",
                    "font_pressed_color" or "font_hover_pressed_color" => skin.ChosenInk,
                    "font_hover_color" => skin.Tones.Title,
                    _ => chosen ? skin.ChosenInk : skin.ButtonInk,
                });
                // A letter with a color of its own, such as for a kind of creature.
                if (full > .3f && hue * 360 is < 20 or > 66 && !chosen && name == FontColor) put = Skin.Text(now, Skin.Lightness(skin.Button) ? skin.Tones : skin.Dark);
                if (skin.Id == UiTheme.Velious && name == "font_hover_color") put = new Color(skin.ButtonInk);
            }
            else if (control is Label && control.GetParent() is Godot.Button under && All.TryGetValue(under.GetInstanceId(), out var beneath) && beneath.Boxes.TryGetValue(Normal, out var floor)
                && floor.Own is StyleBoxFlat { BgColor.A: > .45f } flat && flat.BorderWidthLeft <= flat.BorderWidthTop)
                put = Skin.IsChosen(flat.BgColor) ? new Color(skin.ChosenInk) : Skin.Text(now, Skin.Lightness(skin.Button) ? skin.Tones : skin.Dark);
            else put = Skin.Text(now, tones);
            if (control is Label && control.GetParent() is not Godot.Button && control.HasThemeFontOverride(Font) && put == new Color(tones.Ink) && Look(control.GetThemeFont(Font)).Title && now.S > .1f) put = new Color(tones.Title);
            worn.Inks[name] = (now, put);
            control.AddThemeColorOverride(name, put);
        }
        // Black edges and shadows belong to light text.
        foreach (var name in new[] { Shadow, Outline })
        {
            if (!control.HasThemeColorOverride(name)) { worn.Inks.Remove(name); continue; }
            var now = control.GetThemeColor(name);
            if (worn.Inks.TryGetValue(name, out var had) && had.Put == now) continue;
            var put = tones.Light && !meant && mark != "colored" ? now with { A = 0 } : now;
            worn.Inks[name] = (now, put);
            control.AddThemeColorOverride(name, put);
        }
        foreach (var name in Faces)
        {
            bool has = control.HasThemeFontOverride(name);
            if (!has && !(name == Font && control is not RichTextLabel || name == NormalFont && control is RichTextLabel)) { worn.Faces.Remove(name); continue; }
            var now = control.GetThemeFont(name);
            if (worn.Faces.TryGetValue(name, out var had) && had.Put == now) continue;
            var (title, bold, spacing) = has ? Look(now) : (false, false, 0);
            var put = skin.Typeface(title, bold, spacing);
            worn.Faces[name] = (has ? now : null, put);
            control.AddThemeFontOverride(name, put);
        }
        if (mark is "meant" or "feed")
        {
            // Colors with a meaning stay as they are, so what is behind them has to be dark enough.
            bool feed = mark == "feed", strip = skin.Well != "" && worn.Behind == Ground.Frame && (feed || meant && Skin.Contrast(control.GetThemeColor(FontColor), new Color(skin.Solid)) < 3);
            if (strip && !worn.Strip) control.AddThemeStyleboxOverride(Normal, new StyleBoxFlat { BgColor = new Color(skin.Well) with { A = !feed || skin.Tones.Light ? 1 : .82f }, CornerRadiusTopLeft = 6, CornerRadiusTopRight = 6, CornerRadiusBottomLeft = 6, CornerRadiusBottomRight = 6, ExpandMarginLeft = feed ? 4 : 7, ExpandMarginRight = feed ? 4 : 12, DrawCenter = true, ContentMarginLeft = 0, ContentMarginRight = 0, ContentMarginTop = 0, ContentMarginBottom = 0 });
            else if (!strip && worn.Strip) control.RemoveThemeStyleboxOverride(Normal);
            worn.Strip = strip;
        }
        if (control is OptionButton && control.HasThemeIconOverride(ArrowIcon))
        {
            var now = control.GetThemeIcon(ArrowIcon);
            if (worn.Arrow is not { } had || had.Put != now)
            {
                var put = Dropdown.ArrowFor(skin);
                worn.Arrow = (now, put);
                control.AddThemeIconOverride(ArrowIcon, put);
            }
        }
    }

    private static void Picture(TextureRect picture, Worn worn, Skin skin, string mark)
    {
        if (mark == "own") { Fade(picture, worn); return; }
        if (worn.Picture is { } had && had.Put == picture.Texture) return;
        worn.Picture = null;
        // Golden lights behind chosen rows.
        if (picture.Texture is GradientTexture2D { Gradient: { } gradient } light && gradient.Colors is { Length: > 0 } colors && colors[0] is { S: > .4f, V: > .6f })
        {
            var put = (GradientTexture2D)light.Duplicate();
            put.Gradient = new Gradient { Offsets = gradient.Offsets, Colors = [.. colors.Select(c => new Color(skin.Accent) with { A = c.A })] };
            worn.Picture = (light, put);
            picture.Texture = put;
        }
    }

    private static void Rect(ColorRect rect, Worn worn, Skin skin, string mark)
    {
        if (mark == "own") { Fade(rect, worn); return; }
        if (worn.Rect is { } had && had.Put == rect.Color) return;
        var own = rect.Color;
        own.ToHsv(out float hue, out float full, out float bright);
        hue *= 360;
        if (own.A < .01f || bright < .12f || full < .1f || hue is < 20 or > 62) { worn.Rect = null; return; }
        var put = bright > .62f ? new Color(skin.Accent) with { A = own.A } : new Color(skin.Tones.Line) is var line && own.A < .99f ? line with { A = line.A * Math.Min(1, own.A * 1.6f) } : bright < .22f ? skin.Fill(own) : line;
        worn.Rect = (own, put);
        rect.Color = put;
    }

    private static void Fade(Control part, Worn worn)
    {
        if (worn.Tint != null) return;
        var put = part.SelfModulate with { A = 0 };
        worn.Tint = (part.SelfModulate, put);
        part.SelfModulate = put;
    }

    /// <summary>Gives a control back what its window gave it, unless the window has set something else by now.</summary>
    private static void Undress(Control control, Worn worn)
    {
        if (worn.Later != null) control.ThemeChanged -= worn.Later;
        control.BeginBulkThemeOverride();
        foreach (var (name, (own, put)) in worn.Boxes)
        {
            if (control.HasThemeStyleboxOverride(name) && control.GetThemeStylebox(name) == put) control.AddThemeStyleboxOverride(name, own);
            (put as SkinBox)?.Drop();
        }
        foreach (var (name, (own, put)) in worn.Inks)
            if (control.HasThemeColorOverride(name) && control.GetThemeColor(name) == put)
                if (worn.Bare.Contains(name)) control.RemoveThemeColorOverride(name); else control.AddThemeColorOverride(name, own);
        foreach (var (name, (own, put)) in worn.Faces)
            if (control.HasThemeFontOverride(name) && control.GetThemeFont(name) == put)
                if (own == null) control.RemoveThemeFontOverride(name); else control.AddThemeFontOverride(name, own);
        if (worn.Strip) control.RemoveThemeStyleboxOverride(Normal);
        if (worn.Arrow is { } arrow) control.AddThemeIconOverride(ArrowIcon, arrow.Own);
        control.EndBulkThemeOverride();
        if (worn.Tint is { } tint && control.SelfModulate == tint.Put) control.SelfModulate = tint.Own;
        if (worn.Rect is { } rect && control is ColorRect colored && colored.Color == rect.Put) colored.Color = rect.Own;
        if (worn.Picture is { } shown && control is TextureRect picture && picture.Texture == shown.Put) picture.Texture = shown.Own;
    }

    private static readonly Dictionary<ulong, (bool Title, bool Bold, int Spacing)> Looks = [];

    /// <summary>What kind of font a window chose: for headings or not, bold or not, and how wide it is spaced.</summary>
    private static (bool Title, bool Bold, int Spacing) Look(Font font)
    {
        ulong id = font.GetInstanceId();
        if (Looks.TryGetValue(id, out var look)) return look;
        int spacing = 0;
        Font at = font;
        while (at is FontVariation { BaseFont: { } inner } variation) { spacing += variation.SpacingGlyph; at = inner; }
        look = at is SystemFont face ? (face.FontNames.Contains("Georgia"), face.FontWeight >= 600, spacing) : (false, false, spacing);
        if (Looks.Count > 2000) Looks.Clear();
        return Looks[id] = look;
    }
}
