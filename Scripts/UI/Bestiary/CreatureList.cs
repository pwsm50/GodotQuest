using CampCheck.Game.Content;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The creatures that fit the search, drawn as one control. Thousands of rows would otherwise be thousands of labels.</summary>
internal sealed partial class CreatureList : Control
{
    internal const int RowHigh = 58;
    private readonly ScrollContainer _scroll;
    private int _hover = -1;
    internal IReadOnlyList<CatalogMob> Rows { get; private set; } = [];
    internal CatalogMob? Chosen { get; private set; }
    internal event Action<CatalogMob>? Picked;

    internal CreatureList(ScrollContainer scroll)
    {
        _scroll = scroll;
        MouseFilter = MouseFilterEnum.Pass;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        SizeFlagsHorizontal = SizeFlags.ExpandFill;
        scroll.GetVScrollBar().ValueChanged += _ => QueueRedraw();
        MouseExited += () => { _hover = -1; QueueRedraw(); };
    }

    internal void Fill(IReadOnlyList<CatalogMob> rows)
    {
        Rows = rows;
        CustomMinimumSize = new(0, rows.Count * RowHigh);
        _scroll.ScrollVertical = 0;
        QueueRedraw();
    }

    internal void Choose(CatalogMob? mob)
    {
        Chosen = mob;
        QueueRedraw();
    }

    internal void Reveal()
    {
        int at = Rows.ToList().IndexOf(Chosen!);
        if (at < 0) return;
        int top = at * RowHigh;
        if (top >= _scroll.ScrollVertical && top + RowHigh <= _scroll.ScrollVertical + _scroll.Size.Y) return;
        // The list has its new height only after the next layout.
        Callable.From(() => { if (IsInstanceValid(_scroll)) _scroll.ScrollVertical = Math.Max(0, top - (int)_scroll.Size.Y / 3); }).CallDeferred();
    }

    public override void _Draw()
    {
        Font plain = Typeface(false, false, 0), bold = Typeface(false, true, 0);
        int first = Math.Max(0, _scroll.ScrollVertical / RowHigh), last = Math.Min(Rows.Count, (int)((_scroll.ScrollVertical + _scroll.Size.Y) / RowHigh) + 1);
        for (int i = first; i < last; i++)
        {
            var mob = Rows[i];
            float y = i * RowHigh;
            bool chosen = mob == Chosen;
            if (chosen || i == _hover) DrawRect(new Rect2(0, y + 2, Size.X, RowHigh - 4), new Color(chosen ? "3a2f1d" : "1c1b1e"));
            if (chosen) DrawRect(new Rect2(0, y + 2, 5, RowHigh - 4), new Color(Gold));
            DrawString(bold, new Vector2(18, y + 26), mob.Name, HorizontalAlignment.Left, Size.X - 130, 22, new Color(chosen || Game.Content.Bestiary.IsNamed(mob) ? Gold : "e2dbcd"));
            DrawString(plain, new Vector2(18, y + 49), mob.ZoneName, HorizontalAlignment.Left, Size.X - 40, 18, new Color("8d8475"));
            DrawString(plain, new Vector2(Size.X - 112, y + 26), mob.Levels, HorizontalAlignment.Right, 98, 20, new Color("b9b0a0"));
        }
    }

    private int RowAt(Vector2 at) => (int)(at.Y / RowHigh) is var i && i >= 0 && i < Rows.Count ? i : -1;

    public override void _GuiInput(InputEvent input)
    {
        if (input is InputEventMouseMotion move && RowAt(move.Position) is var row && row != _hover) { _hover = row; QueueRedraw(); }
        if (input is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click || RowAt(click.Position) is not (>= 0 and var hit)) return;
        Picked?.Invoke(Rows[hit]);
        AcceptEvent();
    }
}

/// <summary>The coordinates of many places in columns, drawn as one control for the same reason.</summary>
internal sealed partial class PlaceGrid : Control
{
    private const int High = 34, Columns = 4;
    private readonly IReadOnlyList<string> _texts;
    private readonly Action<int> _picked;
    private int _hover = -1;
    internal int First { get; }
    internal int Count => _texts.Count;

    /// <param name="first">The number of its first place among all places of the creature.</param>
    internal PlaceGrid(IReadOnlyList<string> texts, int first, Action<int> picked)
    {
        (_texts, First, _picked) = (texts, first, picked);
        MouseFilter = MouseFilterEnum.Pass;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        CustomMinimumSize = new(0, (texts.Count + Columns - 1) / Columns * High);
        MouseExited += () => { _hover = -1; QueueRedraw(); };
    }

    private int _chosen = -1;
    internal void Choose(int spot)
    {
        spot = spot >= First && spot < First + Count ? spot - First : -1;
        if (spot == _chosen) return;
        _chosen = spot;
        QueueRedraw();
    }

    internal Vector2 SpotOf(int spot) => new((spot - First) % Columns * (Size.X / Columns) + 40, (spot - First) / Columns * High + High / 2f);

    public override void _Draw()
    {
        var font = Typeface(false, false, 0);
        float wide = Size.X / Columns;
        for (int i = 0; i < _texts.Count; i++)
        {
            var box = new Rect2(i % Columns * wide, i / Columns * High, wide - 6, High - 4);
            if (i == _chosen || i == _hover) DrawRect(box, new Color(i == _chosen ? "3a2f1d" : "1c1b1e"));
            DrawString(font, box.Position + new Vector2(10, 22), _texts[i], HorizontalAlignment.Left, wide - 20, 19, new Color(i == _chosen ? Gold : "cdc5b5"));
        }
    }

    private int At(Vector2 at) => (int)(at.Y / High) * Columns + Math.Clamp((int)(at.X / (Size.X / Columns)), 0, Columns - 1) is var i && i >= 0 && i < _texts.Count ? i : -1;

    public override void _GuiInput(InputEvent input)
    {
        if (input is InputEventMouseMotion move && At(move.Position) is var over && over != _hover) { _hover = over; QueueRedraw(); }
        if (input is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click || At(click.Position) is not (>= 0 and var hit)) return;
        _picked(First + hit);
        AcceptEvent();
    }
}
