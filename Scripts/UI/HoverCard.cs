using System.Text.RegularExpressions;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// The description beside the pointer for items, spells, songs and abilities, in every window. A window calls Attach with what
/// to show and does nothing else. What the cards say is in ItemCards.cs and AbilityCards.cs. docs/reference/tooltips.md
/// </summary>
internal sealed partial class HoverCard : CanvasLayer
{
    private const string NodeName = "HoverCard";
    private const int Gap = 8;
    private static readonly Vector2 FromPointer = new(24, 18);
    private readonly Control _root;
    private Card[] _cards = [];
    private Control? _over;
    private Func<Rect2?>? _clear;
    private Vector2 _pointer;
    /// <summary>Takes the link to an item that the player clicks while holding Alt.</summary>
    internal static Action<string>? Linked { get; set; }

    /// <summary>Takes the item that the player right-clicks, to open it in a window of its own.</summary>
    internal static Action<ItemSight>? Opened { get; set; }

    private HoverCard()
    {
        Name = NodeName;
        // Above every window, below the questions that wait for an answer.
        Layer = 48;
        _root = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(_root);
        Visible = false;
    }

    /// <summary>Shows what the function makes as long as the pointer is over the control. The first card is the main one, the rest go beside it. None for no description.</summary>
    /// <param name="clear">What the cards must not cover, because the player may go there next.</param>
    internal static void Attach(Control over, Func<Card[]> cards, Func<Rect2?>? clear = null)
    {
        over.MouseEntered += () => Show(over, cards(), clear);
        over.GuiInput += input =>
        {
            if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left, AltPressed: true } && Linked != null && Of(over) is { _cards: [{ Link: not "" } main, ..] } known && known._over == over)
            {
                over.AcceptEvent();
                Linked(main.Link);
                return;
            }
            if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right } right && Opened != null)
            {
                // A click elsewhere in the window can have taken the description away already.
                var made = cards();
                var sight = made.FirstOrDefault()?.Sight;
                foreach (var card in made) card.Free();
                if (sight == null || sight.NeedsShift && !right.ShiftPressed) return;
                over.AcceptEvent();
                Hide(over);
                Opened(sight);
                return;
            }
            if (input is InputEventMouseMotion motion && Of(over) is { } shown && shown._over == over) shown.Follow(over.GetGlobalTransform() * motion.Position);
        };
        over.MouseExited += () => { if (Of(over) is { } shown && shown._over == over) shown.Close(); };
    }

    internal static void Show(Control over, Card[] cards, Func<Rect2?>? clear = null)
    {
        var view = over.GetViewport();
        Hide(over);
        if (cards.Length == 0 || view.GuiIsDragging()) { foreach (var card in cards) card.Free(); return; }
        var shown = Of(over);
        if (shown == null) view.AddChild(shown = new HoverCard());
        (shown._over, shown._clear) = (over, clear);
        shown._cards = cards;
        foreach (var card in cards) shown._root.AddChild(card);
        shown.Visible = true;
        shown.Follow(view.GetMousePosition());
    }

    /// <summary>Takes the description away, whatever it belongs to.</summary>
    internal static void Hide(Node near) => Of(near)?.Close();

    private static HoverCard? Of(Node near) => near.IsInsideTree() ? near.GetViewport().GetNodeOrNull<HoverCard>(NodeName) : null;

    internal static Rect2? BoundsForTest(Node near) => Of(near) is { _cards: [var first, ..] } ? first.GetGlobalRect() : null;
    internal static IReadOnlyList<Card> CardsForTest(Node near) => Of(near)?._cards ?? [];

    private void Close()
    {
        foreach (var card in _cards) { card.Hide(); card.QueueFree(); }
        _cards = [];
        (_over, _clear) = (null, null);
        Visible = false;
    }

    // A window that closes or makes its rows anew does not always tell that the pointer has left.
    public override void _Process(double delta)
    {
        if (_over != null && (!IsInstanceValid(_over) || _over.IsQueuedForDeletion() || !_over.IsVisibleInTree() || GetViewport().GuiIsDragging())) Close();
        // What must stay clear can appear after the cards.
        else if (_clear != null) Follow(_pointer);
    }

    private void Follow(Vector2 pointer)
    {
        _pointer = pointer;
        if (_cards.Length == 0) return;
        Vector2 view = GetViewport().GetVisibleRect().Size;
        float wide = _cards.Sum(c => c.Size.X) + Gap * (_cards.Length - 1), high = _cards.Max(c => c.Size.Y);
        float scale = Math.Min(1, Math.Min((view.X - 16) / wide, (view.Y - 16) / high));
        _root.Scale = Vector2.One * scale;
        // The main card stays next to the pointer, on whichever side has room for all of them.
        bool left = pointer.X + FromPointer.X + wide * scale > view.X - 8 && pointer.X > view.X / 2;
        // There is room between the pointer and what has to stay clear, or else on the other side of the pointer.
        if (_clear?.Invoke() is { } keep) left = keep.GetCenter().X > pointer.X ? pointer.X + FromPointer.X + wide * scale > keep.Position.X : pointer.X - FromPointer.X - wide * scale >= keep.End.X && left;
        float x = 0;
        foreach (var card in left ? _cards.Reverse() : _cards)
        {
            card.Position = new Vector2(x, 0);
            x += card.Size.X + Gap;
        }
        float at = left ? pointer.X - FromPointer.X - wide * scale : pointer.X + FromPointer.X;
        _root.Position = new Vector2(Math.Clamp(at, 8, Math.Max(8, view.X - wide * scale - 8)), Math.Clamp(pointer.Y + FromPointer.Y, 8, Math.Max(8, view.Y - high * scale - 8)));
    }
}

/// <summary>One description: a heading with a picture, and lines below it. Every call adds something under what is there.</summary>
internal sealed partial class Card : Panel
{
    internal const string Bad = "e2705f", Note = "a89f8f";
    private const int Side = 12, IconSide = 42, Body = 16, LineHigh = 22;
    private readonly int _wide;
    private int _y = 10;
    private int Inner => _wide - 2 * Side;

    /// <summary>What stands for the item in chat, or nothing.</summary>
    internal string Link { get; init; } = "";

    /// <summary>The item to open in a window with a right-click. Null when a right-click there does something else.</summary>
    internal ItemSight? Sight { get; set; }

    /// <summary>Everything on the card, line by line.</summary>
    internal string TextForTest => string.Join("\n", GetChildren().Select(c => c is Label l ? l.Text : (c as RichTextLabel)?.GetParsedText()).OfType<string>());

    /// <param name="room">Space to leave free in the upper right corner.</param>
    /// <param name="mythical">Says below the title that the item is one of the rarest.</param>
    internal Card(string icon, int tone, string title, string about, int wide = 336, string corner = "", int room = 0, bool mythical = false)
    {
        _wide = wide;
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", Style("10121af8", "806a40", 9, 1));
        int picture = icon == "" ? 0 : IconSide;
        if (picture > 0) Icon(this, icon, Side, _y, IconSide, tone);
        int x = picture == 0 ? Side : Side + IconSide + 10, across = wide - x - Side - room, y = _y - 3, tag = 0;
        if (corner != "")
        {
            tag = Width(corner, true) + 14;
            var box = Box(this, wide - Side - tag, _y, tag, LineHigh, "24221f", "655332", 5);
            Txt(box, corner, 0, 0, tag, LineHigh, 15, Gold, align: Center, bold: true);
            tag += 6;
        }
        y += Wrapped(title, x, y, across - tag, 20, Gold, serif: true);
        if (mythical) y += Wrapped("Mythical", x, y, across, Body, MythicalBorder.Purple, bold: true, meant: true);
        if (about != "") y += Wrapped(about, x, y, across, 15, "cec4b3");
        _y = Math.Max(_y + picture, y) + 6;
        Fit();
    }

    private Card(int wide)
    {
        _wide = wide;
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", Style("10121af8", "806a40", 9, 1));
    }

    /// <summary>Only a few words, for a button that does not explain itself.</summary>
    internal static Card Hint(string text) => new Card(Width(text, false) + 2 * Side + 2).Text(text);

    /// <summary>Whether a text fits in one line below the title.</summary>
    internal static bool FitsHeading(string text) => Skin.Face(false).GetStringSize(text, fontSize: 15).X <= 336 - IconSide - 10 - 2 * Side;

    /// <summary>A label as high as its text needs. Returns the height.</summary>
    private int Wrapped(string text, int x, int y, int w, int size, string color, bool serif = false, bool bold = false, bool meant = false)
    {
        var label = Txt(this, text, x, y, w, 10, size, color, serif, bold: bold, wrap: true);
        label.ClipText = false;
        if (meant) Skin.Meant(label);
        label.AddThemeConstantOverride("line_spacing", 0);
        int high = High(text, w, size, serif, bold);
        label.Size = new Vector2(w, high);
        return high;
    }

    // A label only knows how high it is after it was drawn once.
    private static int High(string text, int w, int size, bool serif = false, bool bold = false)
    {
        const TextServer.LineBreakFlag Breaks = TextServer.LineBreakFlag.Mandatory | TextServer.LineBreakFlag.WordBound | TextServer.LineBreakFlag.Adaptive;
        return (int)MathF.Ceiling(Skin.Face(bold, serif).GetMultilineStringSize(text, width: w, fontSize: size, brkFlags: Breaks).Y);
    }

    /// <summary>Green for what begins with a plus, red for a minus, or else the usual color.</summary>
    private static string Tint(string value, string usual) => value.StartsWith('+') ? Green : value.StartsWith('−') || value.StartsWith('-') ? Bad : usual;

    // "+15 strength" up to the end of its part of the sentence.
    [GeneratedRegex(@"(?<!\w)[+−-]\d(?:[^,.;()\n+−]|\.(?=\d))*")]
    private static partial Regex Gain();

    internal static IEnumerable<string> GainsForTest(string text) => Gain().Matches(text).Select(m => m.Value);

    /// <summary>A text in which everything with a plus is green and everything with a minus red.</summary>
    private int Tinted(string text, IEnumerable<Match> gains, string color)
    {
        int high = High(text, Inner, Body);
        var rich = At(this, new RichTextLabel { ScrollActive = false, ClipContents = false, AutowrapMode = TextServer.AutowrapMode.WordSmart, MouseFilter = MouseFilterEnum.Ignore }, Side, _y, Inner, high);
        rich.AddThemeFontOverride("normal_font", Typeface(false, false, 0));
        rich.AddThemeFontSizeOverride("normal_font_size", Body);
        rich.AddThemeColorOverride("default_color", new Color(color));
        rich.AddThemeConstantOverride("line_separation", 0);
        rich.AddThemeStyleboxOverride("normal", new StyleBoxEmpty());
        int at = 0;
        foreach (Match gain in gains)
        {
            rich.AddText(text[at..gain.Index]);
            rich.PushColor(Skin.Ink(Tint(gain.Value, color)));
            rich.AddText(gain.Value);
            rich.Pop();
            at = gain.Index + gain.Length;
        }
        rich.AddText(text[at..]);
        return high;
    }

    private static int Width(string text, bool bold) => (int)MathF.Ceiling(Skin.Face(bold).GetStringSize(text, fontSize: Body).X);

    private void Fit() => Size = new Vector2(_wide, _y + 8);

    /// <summary>Names with their values, in as many columns as fit.</summary>
    internal Card Facts(IReadOnlyList<(string Name, string Value)> facts)
    {
        if (facts.Count == 0) return this;
        const int between = 14;
        int columns = Math.Min(3, facts.Count), spare;
        int[] names, values;
        while (true)
        {
            int Widest(int column, Func<(string Name, string Value), int> wide) => facts.Where((_, i) => i % columns == column).Max(wide);
            names = [.. Enumerable.Range(0, columns).Select(c => Widest(c, f => Width(f.Name, false)) + 6)];
            values = [.. Enumerable.Range(0, columns).Select(c => Widest(c, f => Width(f.Value, true)) + 2)];
            spare = Inner - names.Sum() - values.Sum() - between * (columns - 1);
            if (spare >= 0 || columns == 1) break;
            columns--;
        }
        // Up to a point the columns move apart, so that short ones line up with those of the next block.
        int apart = columns == 1 ? 0 : between + Math.Min(24, spare / (columns - 1));
        for (int column = 0, x = Side; column < columns; x += names[column] + values[column] + apart, column++)
            for (int i = column; i < facts.Count; i += columns)
            {
                int y = _y + i / columns * LineHigh;
                Txt(this, facts[i].Name, x, y, names[column], LineHigh, Body, Note);
                Txt(this, facts[i].Value, x + names[column], y, columns == 1 ? Inner - names[column] : values[column], LineHigh, Body, Tint(facts[i].Value, "ffffff"), bold: true);
            }
        _y += (facts.Count + columns - 1) / columns * LineHigh + 4;
        Fit();
        return this;
    }

    internal Card Text(string? text, string color = "d6cebf")
    {
        if (string.IsNullOrWhiteSpace(text)) return this;
        text = Coins.In(text.Trim());
        _y += (Gain().Matches(text) is { Count: > 0 } gains ? Tinted(text, gains, color) : Wrapped(text, Side, _y, Inner, Body, color)) + 4;
        Fit();
        return this;
    }

    internal Card Line()
    {
        Rule(this, Side, _y, Inner);
        _y += 6;
        return this;
    }

    /// <summary>Small print in one line, one part at each end.</summary>
    internal Card Foot(string left, string right)
    {
        Txt(this, left, Side, _y, Inner, LineHigh, 15, Note);
        Txt(this, right, Side, _y, Inner, LineHigh, 15, Note, align: Right);
        _y += LineHigh;
        Fit();
        return this;
    }

    /// <summary>One thing that a number is made of, with how much it adds at the right.</summary>
    internal Card Part(string name, string value, bool counts = true)
    {
        if (!counts) value = $"({value})";
        int high = Math.Max(LineHigh, Wrapped(name, Side, _y, Inner - Width(value, true) - 10, Body, counts ? "d6cebf" : Note));
        Txt(this, value, Side, _y, Inner, LineHigh, Body, counts ? Tint(value, "ffffff") : Note, align: Right, bold: true);
        _y += high + 1;
        Fit();
        return this;
    }

    /// <summary>One line of a comparison, as in a list of changes to a text. The sign tells more or less, the color better or worse.</summary>
    internal Card Change(bool more, bool better, string text, string values = "")
    {
        string color = better ? Green : Bad;
        var back = At(this, new ColorRect { Color = new Color(color + "20"), MouseFilter = MouseFilterEnum.Ignore }, 1, _y, _wide - 2, LineHigh);
        Txt(this, more ? "+" : "−", Side, _y, 16, LineHigh, Body, color, bold: true);
        int right = values == "" ? 0 : Width(values, false) + 6;
        int high = Wrapped(text, Side + 18, _y, Inner - 18 - right, Body, color);
        if (values != "") Txt(this, values, Side, _y, Inner, LineHigh, 15, Note, align: Right);
        back.Size = new Vector2(_wide - 2, Math.Max(high, LineHigh));
        _y += Math.Max(high, LineHigh) + 1;
        Fit();
        return this;
    }
}
