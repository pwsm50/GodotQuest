using Godot;

namespace CampCheck.UI;

/// <summary>
/// Stands in for a box of the game's own look while a theme is on. It asks the box what it is, a window, a button, a slot or a part of a
/// window, and draws that in the theme. The box itself stays as it is, so a window can go on changing it, and takes its place again
/// with the game's own look. Margins are those of the box: no theme moves anything.
/// </summary>
internal sealed partial class SkinBox : StyleBox
{
    internal StyleBoxFlat Own { get; }
    private readonly string _state;
    private readonly bool _button, _nested, _dim;
    private readonly Action? _changed;
    /// <summary>This one whatever the player has chosen, see <see cref="TitleLook"/>.</summary>
    private readonly Skin? _always;

    public SkinBox() : this(new StyleBoxFlat(), "", false, false, false) { }

    /// <param name="state">Under which name the control has the box, such as "hover".</param>
    /// <param name="nested">It lies in another frame, so it is no window.</param>
    internal SkinBox(StyleBoxFlat own, string state, bool button, bool nested, bool dim, Skin? always = null)
    {
        (Own, _state, _button, _nested, _dim, _always) = (own, state, button, nested, dim, always);
        Measure();
        if (always != null) return;
        _changed = () => { Measure(); EmitChanged(); };
        own.Changed += _changed;
    }

    /// <summary>The box as the window made it, whatever theme is on.</summary>
    internal static StyleBoxFlat Plain(StyleBox box) => box is SkinBox skin ? skin.Own : (StyleBoxFlat)box;

    internal void Drop()
    {
        if (IsInstanceValid(Own)) Own.Changed -= _changed;
        foreach (var (gear, _, _) in _gears) RenderingServer.FreeRid(gear);
        _gears.Clear();
        Turning.Remove(this);
    }

    // Gears turn as items of their own, so that nothing has to be drawn again for it.
    private static readonly HashSet<SkinBox> Turning = [];
    private static bool _ticks;
    private readonly List<(Rid Item, Transform2D Place, float Speed)> _gears = [];

    private static void Turn()
    {
        float now = Time.GetTicksMsec() / 1000f;
        foreach (var box in Turning) foreach (var (gear, place, speed) in box._gears) RenderingServer.CanvasItemSetTransform(gear, place * new Transform2D(now * speed, Vector2.Zero));
    }

    /// <param name="corners">Where the corner drawing stands: its box of 90 points, turned to each corner.</param>
    private void PlaceGears(Skin skin, Rid item, IEnumerable<Transform2D> corners)
    {
        if (!_ticks && Engine.GetMainLoop() is SceneTree tree) { _ticks = true; tree.ProcessFrame += Turn; }
        foreach (var (gear, _, _) in _gears) RenderingServer.FreeRid(gear);
        _gears.Clear();
        foreach (var corner in corners)
            foreach (var (big, at, speed) in new[] { (true, new Vector2(34, 34), .26f), (false, new Vector2(69, 20), -.52f) })
            {
                var gear = RenderingServer.CanvasItemCreate();
                RenderingServer.CanvasItemSetParent(gear, item);
                RenderingServer.CanvasItemSetDrawIndex(gear, -1000);
                float side = big ? 64 : 34;
                RenderingServer.CanvasItemAddTextureRect(gear, new Rect2(-side / 2, -side / 2, side, side), skin.Gear(big).GetRid());
                _gears.Add((gear, corner * new Transform2D(0, at), speed));
            }
        Turning.Add(this);
        Turn();
    }

    private void Measure()
    {
        foreach (Side side in new[] { Side.Left, Side.Top, Side.Right, Side.Bottom }) SetContentMargin(side, Own.GetMargin(side));
    }

    /// <summary>Whether it hides what lies behind it, so that texts on it need the colors for a frame.</summary>
    internal static bool Covers(StyleBoxFlat box) => box.BgColor.A > .45f;

    /// <summary>A button that the game's own look only hints at with a thin edge.</summary>
    internal static bool IsFaint(StyleBoxFlat box) => box.BgColor is { A: > 0 and < .1f, V: > .8f } && box.BorderColor.A > .2f && box.BorderWidthTop > 0;

    public override void _Draw(Rid item, Rect2 rect)
    {
        if ((_always ?? Skin.Current) is { } skin) Paint(skin, item, rect);
        else Own.Draw(item, rect);
    }

    private void Paint(Skin skin, Rid item, Rect2 rect)
    {
        var (ground, edge) = (Own.BgColor, Own.BorderColor);
        int stroke = Math.Max(Own.BorderWidthTop, Own.BorderWidthRight), round = Own.CornerRadiusTopLeft;
        float least = Math.Min(rect.Size.X, rect.Size.Y);
        if (least < 1) return;
        edge.ToHsv(out float hue, out float full, out float bright);
        bool dark = ground.V < .3f, circle = round * 2 >= least - 2 && Math.Abs(rect.Size.X - rect.Size.Y) < 3, alarm = stroke > 0 && (hue * 360 is < 12 or > 345) && full > .5f;
        var frame = stroke > 0 ? edge : Colors.Transparent;

        if (Own.BorderWidthLeft > stroke) { Row(skin, item, rect); return; }
        if (alarm)
        {
            // The frame of somebody who attacks glows red in every theme.
            if (ground.A > .3f) Frame(skin, item, rect, false);
            Flat(item, rect, Colors.Transparent, edge, stroke, [round, round, round, round], glow: (Own.ShadowColor, Own.ShadowSize));
            return;
        }
        if (_button && IsFaint(Own)) { Button(skin, item, rect, _state is "pressed" or "hover_pressed", _state == "hover", _state == "disabled"); return; }
        if (_button && ground.A > .1f && !(ground.V > .8f))
        {
            bool field = ground.V < .07f && !Skin.IsChosen(ground);
            if (field) Part(skin, item, rect, _state is "normal" or "read_only" ? new Color(skin.Edge) : new Color(skin.Accent), Math.Min(stroke, 2));
            else Button(skin, item, rect, Skin.IsChosen(ground) && _state != "hover" || _state is "pressed" or "hover_pressed", _state == "hover", _state == "disabled", ground);
            return;
        }
        if (_dim && skin.Tones.Light) { Flat(item, rect, new Color(skin.Well) with { A = Math.Max(ground.A, .9f) }, new Color(skin.Edge), Math.Min(stroke, 2), Four(skin.InsetRound)); return; }
        if (ground.A > .45f && dark && !circle && stroke > 0)
        {
            bool square = least < 150 && rect.Size.X / rect.Size.Y is > .7f and < 1.4f;
            if (square) { Slot(skin, item, rect, bright > .62f); return; }
            if (bright >= .25f && least >= 60)
            {
                if (_nested) Flat(item, rect, new Color(skin.Solid), new Color(skin.Edge), 2, Four(skin.InsetRound), skin.Cut);
                else Frame(skin, item, rect, bright > .8f, this);
                return;
            }
            if (least >= 60) { Part(skin, item, rect, new Color(skin.Edge), 1); return; }
        }
        int[] corners = circle || round * 2 >= least - 2 ? Four(skin.InsetRound == 0 && !circle ? 0 : round) : Four(Math.Min(round, Math.Max(skin.InsetRound, 0)));
        Flat(item, rect, skin.Fill(ground), stroke > 0 ? skin.Rim(frame) : Colors.Transparent, stroke, corners, glow: Own.ShadowSize > 0 && Own.ShadowColor.S > .3f ? (skin.Rim(Own.ShadowColor), Own.ShadowSize) : default);
    }

    private static int[] Four(int round) => [round, round, round, round];

    private static void Flat(Rid item, Rect2 rect, Color fill, Color edge, int stroke, int[] round, bool cut = false, (Color Color, int Size) glow = default)
    {
        using var box = new StyleBoxFlat { BgColor = fill, BorderColor = edge, DrawCenter = fill.A > 0, CornerDetail = cut ? 1 : 10, AntiAliasing = true };
        box.SetBorderWidthAll(edge.A > 0 ? stroke : 0);
        int most = (int)Math.Min(rect.Size.X, rect.Size.Y) / 2;
        box.CornerRadiusTopLeft = Math.Min(round[0], most);
        box.CornerRadiusTopRight = Math.Min(round[1], most);
        box.CornerRadiusBottomRight = Math.Min(round[2], most);
        box.CornerRadiusBottomLeft = Math.Min(round[3], most);
        if (glow.Size > 0) (box.ShadowColor, box.ShadowSize) = (glow.Color, glow.Size);
        box.Draw(item, rect);
    }

    private static void Bar(Rid item, float x, float y, float w, float h, Color color) => RenderingServer.CanvasItemAddRect(item, new Rect2(x, y, w, h), color);

    /// <summary>A raised edge, or with the sides changed a sunken one.</summary>
    private static void Bevel(Rid item, Rect2 r, Color lit, Color shade, float wide)
    {
        Bar(item, r.Position.X, r.Position.Y, r.Size.X, wide, lit);
        Bar(item, r.Position.X, r.Position.Y, wide, r.Size.Y, lit);
        Bar(item, r.Position.X, r.End.Y - wide, r.Size.X, wide, shade);
        Bar(item, r.End.X - wide, r.Position.Y, wide, r.Size.Y, shade);
    }

    /// <summary>Corners made for a button or slot of the usual size grow with it.</summary>
    private static int[] Grown(int[] round, float least, float usual) => [.. round.Select(r => (int)Math.Round(r * Math.Clamp(least / usual, .5f, 2.4f)))];

    internal static void Button(Skin skin, Rid item, Rect2 rect, bool chosen, bool hover, bool closed, Color own = default)
    {
        float least = Math.Min(rect.Size.X, rect.Size.Y);
        if (own.A > 0 && rect.Size.X / rect.Size.Y is > .85f and < 1.18f && least is > 64 and < 150) { Slot(skin, item, rect, chosen || hover); return; }
        own.ToHsv(out float hue, out float full, out _);
        var fill = new Color(chosen ? skin.Chosen : skin.Button);
        if (own.A > 0 && hue * 360 is < 14 or > 345 && full > .4f) fill = Skin.Mix(new Color(skin.Solid), new Color(skin.Tones.Bad), hover ? .5f : .35f);
        else if (hover) fill = Skin.Mix(fill, new Color(skin.Accent), .18f);
        var edge = new Color(chosen || hover ? skin.Accent : skin.ButtonEdge);
        if (closed) (fill, edge) = (fill with { A = fill.A * .45f }, edge with { A = edge.A * .35f });
        float wide = Math.Clamp(least / 24, 1.5f, 3);
        if (skin.Bevel is { } bevel)
        {
            Flat(item, rect, fill, Colors.Transparent, 0, Four(0));
            var (lit, shade) = (new Color(bevel.Lit), new Color(bevel.Shade));
            if (hover) lit = new Color(skin.Accent);
            if (closed) (lit, shade) = (lit with { A = .3f }, shade with { A = .3f });
            if (chosen) (lit, shade) = (shade, lit);
            Bevel(item, rect, lit, shade, wide);
            return;
        }
        Flat(item, rect, fill, edge, (int)Math.Round(skin.Id == UiTheme.EightBit ? wide * 1.3f : Math.Min(wide, 2)), Grown(skin.ButtonRound, least, 44), skin.Cut);
    }

    internal static void Slot(Skin skin, Rid item, Rect2 rect, bool chosen)
    {
        float least = Math.Min(rect.Size.X, rect.Size.Y);
        int stroke = Math.Clamp((int)(least / 26), 1, 3);
        if (skin.Bevel is { } bevel)
        {
            Flat(item, rect, new Color(skin.Slot), Colors.Transparent, 0, Four(0));
            Bevel(item, rect, chosen ? new Color(skin.Accent) : new Color(bevel.Shade), chosen ? new Color(skin.Accent) : new Color(bevel.Lit) with { A = .75f }, stroke);
            return;
        }
        Flat(item, rect, new Color(skin.Slot), new Color(chosen ? skin.Accent : skin.Edge), stroke, Grown(skin.SlotRound, least, 74), skin.Cut);
    }

    /// <summary>A sunken part of a window, and a field to write in.</summary>
    internal static void Part(Skin skin, Rid item, Rect2 rect, Color edge, int stroke)
    {
        Flat(item, rect, new Color(skin.Inset), skin.Bevel == null ? edge : Colors.Transparent, stroke, Four(skin.InsetRound));
        if (skin.Bevel is { } bevel) Bevel(item, rect, new Color(bevel.Shade), new Color(bevel.Lit) with { A = .6f }, 2);
        if (skin.Scanlines) for (float y = rect.Position.Y + 4; y < rect.End.Y - 4; y += 4) Bar(item, rect.Position.X + 3, y, rect.Size.X - 6, 1.5f, new Color(0, 0, 0, .22f));
    }

    /// <summary>A chosen line of a list. It keeps the text colors of the list, so its ground is only a tint.</summary>
    private static void Row(Skin skin, Rid item, Rect2 rect)
    {
        var tint = skin.Chosen == skin.ChosenInk || new Color(skin.Chosen).V > .8f ? new Color(skin.Accent) with { A = .22f } : new Color(skin.Chosen) with { A = skin.Tones.Light ? .2f : .6f };
        Flat(item, rect, tint, new Color(skin.Accent) with { A = .6f }, 1, Four(Math.Min(skin.InsetRound, 8)));
        Bar(item, rect.Position.X, rect.Position.Y + 3, 5, rect.Size.Y - 6, new Color(skin.Accent));
    }

    internal static void Frame(Skin skin, Rid item, Rect2 rect, bool chosen, SkinBox? box = null)
    {
        float least = Math.Min(rect.Size.X, rect.Size.Y);
        // Windows that are drawn large and shown smaller need a stronger frame than the small ones on the screen.
        float unit = Math.Clamp(.85f + least / 700, 1, 2.8f);
        bool big = least > 620;
        if (skin.Id == UiTheme.EightBit) { Blocks(skin, item, rect, Math.Clamp(MathF.Round(least / 170), 2, 6), chosen); return; }
        if (!skin.Pictured)
        {
            Flat(item, rect, new Color(skin.Solid) with { A = least < 220 ? .55f : .88f }, new Color(chosen ? skin.Accent : skin.Edge), chosen ? 2 : 1, Four(3));
            return;
        }
        unit = Math.Min(unit, least / (2 * skin.Fixed + 2));
        float zoom = big ? 2.5f : 1.5f, scale = unit / zoom;
        var margin = Vector2.One * (skin.Fixed + skin.Room) * zoom;
        var room = rect.Grow(skin.Room * unit);
        var texture = skin.Frame(big);
        RenderingServer.CanvasItemAddSetTransform(item, new Transform2D(0, Vector2.One * scale, 0, room.Position));
        RenderingServer.CanvasItemAddNinePatch(item, new Rect2(Vector2.Zero, room.Size / scale), new Rect2(Vector2.Zero, texture.GetSize()), texture.GetRid(), margin, margin,
            RenderingServer.NinePatchAxisMode.TileFit, RenderingServer.NinePatchAxisMode.TileFit, true, chosen ? new Color(1.25f, 1.25f, 1.25f) : Colors.White);
        RenderingServer.CanvasItemAddSetTransform(item, Transform2D.Identity);
        if (skin.Wash is { } wash) Shade(item, rect.Grow(-5 * unit), new Color(wash.Top), new Color(wash.Bottom));
        Ornaments(skin, item, rect, unit, least, box);
    }

    private static void Shade(Rid item, Rect2 r, Color top, Color bottom) => RenderingServer.CanvasItemAddPolygon(item,
        [r.Position, new(r.End.X, r.Position.Y), r.End, new(r.Position.X, r.End.Y)], [top, top, bottom, bottom]);

    private static void Ornaments(Skin skin, Rid item, Rect2 rect, float unit, float least, SkinBox? box)
    {
        if (skin.Corner.Big > 0 && least >= 64)
        {
            float side = (least > 620 ? skin.Corner.Big : skin.Corner.Small) * unit, inside = skin.Corner.Inside * unit * (least > 620 ? 1 : .6f);
            side = Math.Min(side, least * .55f);
            if (skin.Id == UiTheme.Akanon && box != null)
            {
                float s = side / 90;
                box.PlaceGears(skin, item, new[] { (1, 1), (-1, 1), (1, -1), (-1, -1) }.Select(c => new Transform2D(new Vector2(c.Item1 * s, 0), new Vector2(0, c.Item2 * s),
                    new Vector2(c.Item1 > 0 ? rect.Position.X + inside : rect.End.X - inside, c.Item2 > 0 ? rect.Position.Y + inside : rect.End.Y - inside))));
                return;
            }
            var texture = skin.CornerPicture.GetRid();
            foreach (bool right in new[] { false, true })
                foreach (bool low in new[] { false, true })
                    RenderingServer.CanvasItemAddTextureRect(item, new Rect2(right ? rect.End.X - inside - side : rect.Position.X + inside, low ? rect.End.Y - inside - side : rect.Position.Y + inside,
                        right ? -side : side, low ? -side : side), texture);
        }
        if (skin.Crest.Wide > 0 && least >= 330)
        {
            float wide = skin.Crest.Wide * unit * .9f, high = skin.Crest.High * unit * .9f;
            RenderingServer.CanvasItemAddTextureRect(item, new Rect2(rect.GetCenter().X - wide / 2, rect.Position.Y - skin.Crest.Above * unit * .9f, wide, high), skin.CrestPicture.GetRid());
        }
    }

    /// <summary>A blue box with a white line of blocks and a black one around it.</summary>
    private static void Blocks(Skin skin, Rid item, Rect2 r, float block, bool chosen)
    {
        var (white, black) = (chosen ? new Color(skin.Accent) : Colors.White, new Color("111111"));
        var inner = r.Grow(-block);
        void Cross(Rect2 area, float by, Color color)
        {
            RenderingServer.CanvasItemAddRect(item, area.GrowIndividual(by, 0, by, 0), color);
            RenderingServer.CanvasItemAddRect(item, area.GrowIndividual(0, by, 0, by), color);
        }
        Cross(r, block, black);
        Bar(item, r.Position.X, r.Position.Y, r.Size.X, r.Size.Y, black);
        Cross(inner, block, white);
        Shade(item, inner, new Color(skin.Wash!.Value.Top), new Color(skin.Wash.Value.Bottom));
    }
}
