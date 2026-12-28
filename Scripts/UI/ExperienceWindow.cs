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
    private const int Edge = 3;
    private static readonly Vector2 Smallest = new(100, 15), Largest = new(4000, 120);

    private readonly Gauge _level, _points;
    private (int, long, long, long, bool, int, long, int) _shown = (-1, 0, 0, 0, false, 0, 0, 0);

    internal string TextForTest => _level.TextForTest;
    internal bool PointsForTest => _points.Visible;

    internal ExperienceWindow()
    {
        Name = "ExperienceWindow";
        MouseFilter = MouseFilterEnum.Stop;
                _level = At(this, new Gauge(GaugeKind.Experience), 0, 0, 10, 10);
        _points = At(this, new Gauge(GaugeKind.Points), 0, 0, 10, 10);
        _points.Hide();
        Resized += Arrange;
    }

    public override void _EnterTree()
    {
        Gauge.LookChanged += Dress;
        Dress();
    }

    public override void _ExitTree() => Gauge.LookChanged -= Dress;

    // Only a look without a frame of its own gets one from the window.
    private void Dress() => AddThemeStyleboxOverride("panel", Gauge.Framed ? new StyleBoxEmpty() : Style("101219ed", "78613b", 6));

    private static void Set(Gauge bar, float part, string left, string middle, string right)
    {
        bar.Value = part;
        bar.Reserve("", "100.0%");
        bar.Write(left, middle, right);
    }

    /// <summary>Lets the player move and stretch the window, and puts it where they left it.</summary>
    internal void EnableHandles() => FloatingPanel.AttachHud(this, "Experience", 1f, stretch: (Smallest, Largest));

    internal void Sync(CharacterState who)
    {
        AlternateAdvancement points = who.Alternate;
        bool two = points.CanEarn && points.Percent > 0;
        var now = (who.Level, who.ExperienceIntoLevel, who.ExperienceSpanForLevel, who.ExperienceDebt, two, points.Percent, points.Xp, points.Unspent);
        if (now == _shown) return;
        _shown = now;
        float span = who.ExperienceSpanForLevel, part = who.ExperienceIntoLevel / span, debt = who.ExperienceDebt / span;
        _level.Debt = debt;
        Set(_level, part, $"Level {who.Level}", debt > 0 ? $"{Percent(debt)} debt" : "", Percent(part));
        string tip = $"Level {who.Level}: {who.ExperienceIntoLevel:N0} of {who.ExperienceSpanForLevel:N0} experience";
        if (debt > 0) tip += $"\nDebt: the next {who.ExperienceDebt:N0} experience comes at half the rate";
        if (two)
        {
            float next = (float)points.Xp / AlternateAdvancement.XpPerPoint;
            Set(_points, next, $"Advancement {points.Percent}%", points.Unspent > 0 ? $"{points.Unspent} to spend" : "", Percent(next));
            tip += $"\nAdvancement: {points.Percent}% of your experience, {Percent(next)} of the next point, {points.Unspent} to spend";
        }
        TooltipText = tip;
        _points.Visible = two;
        Arrange();
    }

    /// <summary>Rounded down, so that a bar is never full before the level is.</summary>
    private static string Percent(float part) => FormattableString.Invariant($"{Math.Floor(part * 1000f) / 10f:0.0}%");

    private void Arrange()
    {
        var inside = new Rect2(Edge, Edge, (Size - Vector2.One * 2 * Edge).Max(Vector2.One));
        if (!_points.Visible) { Fit(_level, inside); return; }
        float half = (inside.Size.Y - 2) / 2;
        Fit(_level, new(inside.Position, new(inside.Size.X, half)));
        Fit(_points, new(inside.Position + new Vector2(0, half + 2), new(inside.Size.X, half)));
    }

    private static void Fit(Gauge bar, Rect2 rect) => (bar.Position, bar.Size) = (rect.Position, rect.Size);
}
