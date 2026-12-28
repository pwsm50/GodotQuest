using CampCheck.Game.Characters;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// The experience bar. It can be dragged anywhere and pulled to any width and height by its edges and corners.
/// The red part is progress that comes at half the rate because of debt. While some experience goes to
/// advancement points, a second bar shows the next point.
/// </summary>
internal partial class ExperienceWindow : Panel
{
    internal const int Wide = 640, High = 30;
    private const string Key = "Experience";
    private const int Edge = 3;
    private static readonly Vector2 Smallest = new(100, 15), Largest = new(4000, 120);

    /// <summary>One bar with its texts.</summary>
    private sealed class Track
    {
        internal readonly Panel Back;
        internal readonly Label Left, Middle, Right;
        private readonly ColorRect _fill, _owed;
        private float _part, _debt;

        internal Track(Control parent, string color)
        {
            Back = Box(parent, 0, 0, 10, 10, "06080c", Line, 4);
            Back.ClipContents = true;
            _owed = At(Back, new ColorRect { Color = new Color("8f3b34"), MouseFilter = MouseFilterEnum.Ignore }, 0, 0, 0, 0);
            _fill = At(Back, new ColorRect { Color = new Color(color), MouseFilter = MouseFilterEnum.Ignore }, 0, 0, 0, 0);
            Left = Text(HorizontalAlignment.Left);
            Middle = Text(HorizontalAlignment.Center);
            Right = Text(HorizontalAlignment.Right);
        }

        private Label Text(HorizontalAlignment align)
        {
            Label label = Txt(Back, "", 0, 0, 10, 10, 16, "ffffff", align: align, bold: true);
            label.ClipText = false;
            label.AddThemeColorOverride("font_outline_color", Colors.Black);
            label.AddThemeConstantOverride("outline_size", 5);
            return label;
        }

        internal void Set(float part, float debt, string left, string middle, string right)
        {
            (_part, _debt) = (Math.Clamp(part, 0f, 1f), debt);
            (Left.Text, Middle.Text, Right.Text) = (left, middle, right);
        }

        internal void Fit(Rect2 rect)
        {
            (Back.Position, Back.Size) = (rect.Position, rect.Size);
            var room = (rect.Size - Vector2.One * 2).Max(Vector2.Zero);
            float done = room.X * _part;
            (_fill.Position, _fill.Size) = (Vector2.One, new(done, room.Y));
            (_owed.Position, _owed.Size) = (new(1 + done, 1), new(Math.Min(room.X - done, room.X * _debt), room.Y));

            int size = Math.Clamp((int)(rect.Size.Y * .7f), 10, 30);
            float inner = rect.Size.X - 16;
            float Width(Label label) => label.Text == "" ? 0 : label.GetThemeFont("font").GetStringSize(label.Text, fontSize: size).X + 14;
            // On a small bar the percentage stays longest.
            bool texts = rect.Size.Y >= 13 && Width(Right) <= inner;
            Right.Visible = texts;
            Left.Visible = texts && Width(Left) + Width(Right) <= inner;
            Middle.Visible = Left.Visible && Width(Middle) / 2 + Math.Max(Width(Left), Width(Right)) <= inner / 2;
            foreach (Label label in new[] { Left, Middle, Right })
            {
                label.AddThemeFontSizeOverride("font_size", size);
                label.Size = new(inner, rect.Size.Y);
                label.Position = new(8, (rect.Size.Y - label.Size.Y) / 2);
            }
        }
    }

    private readonly Track _level, _points;
    private Control? _root;
    private Vector2 _anchor;
    private Vector2 _size = new(Wide, High);
    private (int, long, long, long, bool, int, long, int) _shown = (-1, 0, 0, 0, false, 0, 0, 0);

    internal string TextForTest => $"{_level.Left.Text} | {_level.Middle.Text} | {_level.Right.Text}";
    internal bool PointsForTest => _points.Back.Visible;

    internal ExperienceWindow()
    {
        Name = "ExperienceWindow";
        MouseFilter = MouseFilterEnum.Stop;
        AddThemeStyleboxOverride("panel", Style("101219ed", "78613b", 6));
        _level = new Track(this, "3f8f55");
        _points = new Track(this, "8a6a2c");
        _points.Back.Hide();
        Resized += Arrange;
    }

    /// <summary>Lets the player move and stretch the window, and puts it where they left it.</summary>
    internal void EnableHandles()
    {
        _root = GetParent<Control>();
        _anchor = (Position / (_root.Size - Size).Max(Vector2.One)).Clamp(Vector2.Zero, Vector2.One);
        SetAnchorsPreset(LayoutPreset.TopLeft);
        var config = new ConfigFile();
        if (!FloatingPanel.InTest && config.Load(FloatingPanel.FileName) == Error.Ok)
        {
            _anchor = config.GetValue(Key, "anchor", _anchor).AsVector2().Clamp(Vector2.Zero, Vector2.One);
            _size = config.GetValue(Key, "size", _size).AsVector2().Clamp(Smallest, Largest);
        }
        new WindowGesture
        {
            Changed = (at, _) => Settle(at),
            Reflow = (corner, direction, start, delta) =>
            {
                var room = new Vector2(direction.X < 0 ? corner.X : _root.Size.X - corner.X, direction.Y < 0 ? corner.Y : _root.Size.Y - corner.Y);
                _size = WindowGesture.GridSize(_root, (start + delta).Clamp(Smallest, Largest).Min(room));
                Settle(corner - _size * (-direction).Max(Vector2.Zero));
            },
            Finished = Save,
        }.Bind(this);
        _root.Resized += Place;
        Place();
    }

    private void Settle(Vector2 at)
    {
        _anchor = (at / (_root!.Size - _size).Max(Vector2.One)).Clamp(Vector2.Zero, Vector2.One);
        Place();
    }

    private void Place()
    {
        if (_root == null || _root.Size.X < 1 || _root.Size.Y < 1) return;
        Size = WindowGesture.GridSize(_root, _size);
        Position = WindowGesture.GridPosition(_root, Size, (_root.Size - Size).Max(Vector2.Zero) * _anchor);
    }

    private void Save()
    {
        if (FloatingPanel.InTest) return;
        var config = new ConfigFile();
        config.Load(FloatingPanel.FileName);
        config.SetValue(Key, "anchor", _anchor);
        config.SetValue(Key, "size", _size);
        if (config.Save(FloatingPanel.FileName) != Error.Ok) GD.PushWarning("Could not save window layout.");
    }

    internal void Sync(CharacterState who)
    {
        AlternateAdvancement points = who.Alternate;
        bool two = points.CanEarn && points.Percent > 0;
        var now = (who.Level, who.ExperienceIntoLevel, who.ExperienceSpanForLevel, who.ExperienceDebt, two, points.Percent, points.Xp, points.Unspent);
        if (now == _shown) return;
        _shown = now;
        float span = who.ExperienceSpanForLevel, part = who.ExperienceIntoLevel / span, debt = who.ExperienceDebt / span;
        _level.Set(part, debt, $"Level {who.Level}", debt > 0 ? $"{Percent(debt)} debt" : "", Percent(part));
        string tip = $"Level {who.Level}: {who.ExperienceIntoLevel:N0} of {who.ExperienceSpanForLevel:N0} experience";
        if (debt > 0) tip += $"\nDebt: the next {who.ExperienceDebt:N0} experience comes at half the rate";
        if (two)
        {
            float next = (float)points.Xp / AlternateAdvancement.XpPerPoint;
            _points.Set(next, 0, $"Advancement {points.Percent}%", points.Unspent > 0 ? $"{points.Unspent} to spend" : "", Percent(next));
            tip += $"\nAdvancement: {points.Percent}% of your experience, {Percent(next)} of the next point, {points.Unspent} to spend";
        }
        TooltipText = tip;
        _points.Back.Visible = two;
        Arrange();
    }

    /// <summary>Rounded down, so that a bar is never full before the level is.</summary>
    private static string Percent(float part) => FormattableString.Invariant($"{Math.Floor(part * 1000f) / 10f:0.0}%");

    private void Arrange()
    {
        var inside = new Rect2(Edge, Edge, (Size - Vector2.One * 2 * Edge).Max(Vector2.One));
        if (!_points.Back.Visible) { _level.Fit(inside); return; }
        float half = (inside.Size.Y - 2) / 2;
        _level.Fit(new(inside.Position, new(inside.Size.X, half)));
        _points.Fit(new(inside.Position + new Vector2(0, half + 2), new(inside.Size.X, half)));
    }
}
