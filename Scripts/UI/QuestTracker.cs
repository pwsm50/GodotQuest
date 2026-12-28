using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The quests the player follows: a small name each, with what is left to do below it. Drag it to move it, click a quest to read it in the journal.</summary>
internal sealed partial class QuestTracker : CanvasLayer
{
    internal sealed record Line(string Quest, string Title, string Need, bool Ready);

    private const int Width = 470, Pad = 20, Most = 8;
    private readonly Control _panel;
    private readonly List<(Control Row, string Quest)> _rows = [];
    private List<Line> _shown = [];

    internal event Action<string>? Chosen;

    internal QuestTracker()
    {
        Name = "QuestTracker";
        Layer = 9;
        var root = Root(this, "QuestTrackerRoot");
        var panel = At(root, new Panel { Name = "QuestTrackerPanel" }, 0, 0, Width, 100);
        panel.AddThemeStyleboxOverride("panel", MenuStyles.Glass(.8f));
        MenuStyles.Shine(panel, 70);
        panel.Hide();
        _panel = panel;
        _ = new FloatingPanel(root, panel, "tracker", .8f, new(.985f, .36f), false, hit =>
        {
            if (_rows.Find(r => r.Row == hit || r.Row.IsAncestorOf(hit)).Quest is { } quest) Chosen?.Invoke(quest);
        }, growsDown: true);
    }

    internal Control Panel => _panel;

    internal void Show(List<Line> lines)
    {
        if (lines.SequenceEqual(_shown)) return;
        _shown = lines;
        foreach (var (row, _) in _rows) { _panel.RemoveChild(row); row.QueueFree(); }
        _rows.Clear();
        int y = 14;
        foreach (var line in lines.Take(Most))
        {
            var row = At(_panel, new Control { MouseFilter = Control.MouseFilterEnum.Pass, MouseDefaultCursorShape = Control.CursorShape.PointingHand }, 0, y, Width, 60);
            var title = Txt(row, line.Title, Pad, 0, Width - 2 * Pad, 30, 22, Gold, true);
            title.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            var need = Txt(row, Coins.In(line.Need), Pad, 31, Width - 2 * Pad, 26, 18, line.Ready ? Green : "cfc6b6", wrap: true);
            need.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            need.MaxLinesVisible = 2;
            int height = 31 + (need.GetLineCount() > 1 ? 52 : 26);
            need.Size = new(Width - 2 * Pad, height - 31);
            row.Size = new(Width, height);
            _rows.Add((row, line.Quest));
            y += height + 12;
        }
        if (lines.Count > Most)
        {
            var row = At(_panel, new Control { MouseFilter = Control.MouseFilterEnum.Pass }, 0, y, Width, 24);
            Txt(row, $"and {lines.Count - Most} more in the journal", Pad, 0, Width - 2 * Pad, 24, 17, Muted);
            _rows.Add((row, lines[Most].Quest));
            y += 36;
        }
        _panel.Size = new(Width, y + 2);
        _panel.Visible = lines.Count > 0;
    }
}
