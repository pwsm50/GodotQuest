using CampCheck.Game.Content;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Which dungeons and raids the character is locked to, how long that lasts, and when they may go back. docs/reference/raid-copies.md.</summary>
internal sealed partial class LockoutWindow : CanvasLayer
{
    private const int Wide = 1200, High = 900, RowHigh = 118, RowWide = Wide - 96;
    private readonly Func<IReadOnlyDictionary<int, long>> _waits;
    private readonly Label _badge, _none;
    private readonly VBoxContainer _list;
    private List<(long Until, Label Left)> _clocks = [];
    private double _next;
    internal IEnumerable<string> RowsForTest => _list.GetChildren().Select(row => string.Join(" | ", row.GetChildren().OfType<Label>().Select(l => l.Text)));

    internal LockoutWindow(Func<IReadOnlyDictionary<int, long>> waits)
    {
        _waits = waits;
        Layer = 24;
        var root = Root(this, "LockoutWindow");
        var p = Window(root, Wide, High, "LOCKOUTS", "Private dungeons and raids", "hourglass", Hide, out _badge, out _);
        Scroll(p, 48, 190, RowWide, High - 190 - 48, out _list);
        _none = Txt(p, "No lockouts", 48, 190, RowWide, 300, 30, Muted, align: HorizontalAlignment.Center);
        Hide();
    }

    internal void Toggle() { if (Visible) Hide(); else Open(); }

    internal void Open()
    {
        Show();
        Know(_waits());
    }

    /// <summary>Something has changed, such as a boss who has just fallen.</summary>
    internal void Know(IReadOnlyDictionary<int, long> waits)
    {
        if (!Visible) return;
        Clear(_list);
        _clocks = [];
        foreach (var (gate, bosses, until) in RaidCopies.Lockouts(waits))
        {
            var row = new Panel { CustomMinimumSize = new(0, RowHigh), MouseFilter = Control.MouseFilterEnum.Pass };
            row.AddThemeStyleboxOverride("panel", Style("ffffff06", "ffffff00"));
            _list.AddChild(row);
            string names = string.Join(", ", bosses.Select(b => RaidCopies.NameOf(gate, b)).Distinct()), zone = ZoneNames.Of(gate.Zone);
            // A whole zone goes by its own name, with those who have fallen below, if any.
            bool many = gate.Whole && gate.Bosses.Length > 1 || bosses.Length == 0;
            Txt(row, many ? gate.Name : names, 22, 14, 560, 46, 28, Gold, true).ClipText = true;
            Txt(row, many ? names : gate.Whole || gate.Name == names || gate.Name == zone ? gate.Whole ? gate.Name : zone : $"{gate.Name}, {zone}", 22, 62, 560, 38, 22, Muted).ClipText = true;
            var left = Txt(row, "", 600, 14, RowWide - 622, 46, 28, White, true, align: HorizontalAlignment.Right);
            Txt(row, RaidCopies.When(until), 600, 62, RowWide - 622, 38, 24, Green, align: HorizontalAlignment.Right);
            _clocks.Add((until, left));
        }
        _none.Visible = _clocks.Count == 0;
        _badge.Text = _clocks.Count == 1 ? "1 lockout" : $"{_clocks.Count} lockouts";
        Tell();
    }

    public override void _Process(double delta)
    {
        if (!Visible || (_next -= delta) > 0) return;
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        if (_clocks.Any(c => c.Until <= now)) Know(_waits());
        else Tell();
    }

    private void Tell()
    {
        _next = 1;
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        foreach (var (until, left) in _clocks) left.Text = Left(until - now);
    }

    /// <summary>Such as "2 days 21 hr 59 min", and seconds during the last minute.</summary>
    private static string Left(long ms)
    {
        if (ms < 60_000) return $"{Math.Max(0, (ms + 999) / 1000)} sec";
        long minutes = ms / 60_000, days = minutes / 1440, hours = minutes / 60 % 24;
        return (days > 0 ? days == 1 ? "1 day " : $"{days} days " : "") + (days > 0 || hours > 0 ? $"{hours} hr " : "") + $"{minutes % 60} min";
    }
}
