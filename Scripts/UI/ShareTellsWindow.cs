using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// Where a player picks the private tells that the staff of a server may read: whose, how far back, and line by line. Nothing is picked at
/// first, nothing is remembered for the next time, and the right side is exactly what the staff gets. The warning and the last question
/// cannot be turned off. docs/reference/game-masters.md, "Private tells".
/// </summary>
internal sealed partial class ShareTellsWindow : CanvasLayer
{
    private const int Wide = 1500, High = 1080, Left = 48, Top = 392, PeopleWide = 560, Foot = High - 104, SeenX = Left + PeopleWide + 44, SeenWide = Wide - SeenX - Left - BarWide;
    private const string Red = "ff6b5e";
    /// <summary>How far back, in minutes. The first is nothing and the last is everything.</summary>
    private static readonly (string Name, double Minutes)[] Spans = [("Nothing", 0), ("Last 5 minutes", 5), ("Last 15 minutes", 15), ("Last 30 minutes", 30), ("Last hour", 60), ("Last 3 hours", 180), ("Everything", double.MaxValue)];

    private readonly Label _badge, _warning, _count, _none, _question, _detail;
    private readonly VBoxContainer _people, _seen;
    private readonly Button _share, _yes, _no;
    private readonly Control _asking;
    private readonly Dictionary<string, int> _spans = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<KeptTell> _left = new(ReferenceEqualityComparer.Instance);
    private List<KeptTell> _tells = [];
    private DateTime _now;
    private int _number;

    /// <summary>The number of the petition, or 0 for the newest one, and the tells in their order.</summary>
    internal required Action<int, IReadOnlyList<KeptTell>> Share { get; init; }
    internal Button ShareForTest => _share;
    internal Button YesForTest => _yes;
    internal Button NoForTest => _no;
    internal bool AsksForTest => _asking.Visible;
    internal string WarningForTest => _warning.Text;

    internal ShareTellsWindow()
    {
        Layer = 25;
        var root = Root(this, "ShareTellsWindow");
        var p = Window(root, Wide, High, "SHARE TELLS", "You decide what the staff may read", "book", Close, out _badge, out _);
        Box(p, Left, 182, Wide - 2 * Left, 164, "3a1210", Red, 14);
        Txt(p, "WARNING: OTHER PEOPLE WILL READ THESE PRIVATE TELLS", Left + 24, 190, Wide - 2 * Left - 48, 44, 29, Red, bold: true);
        _warning = Txt(p, "", Left + 24, 234, Wide - 2 * Left - 48, 104, 21, White, wrap: true);
        Section(p, "Whose, and how far back", Left, Top - 40, PeopleWide);
        Section(p, "Exactly what they will read", SeenX, Top - 40, SeenWide);
        Scroll(p, Left, Top + 6, PeopleWide, Foot - Top - 24, out _people);
        Scroll(p, SeenX, Top + 6, SeenWide, Foot - Top - 24, out _seen, 4);
        _none = Txt(p, "", SeenX, Top + 160, SeenWide, 60, 26, Muted, align: Center);
        _count = Txt(p, "", Left, Foot + 10, Wide - 2 * Left - 560, 62, 24, Red, bold: true);
        Btn(p, "Cancel", Wide - Left - 540, Foot + 10, 170, 62, Close);
        _share = Btn(p, "", Wide - Left - 356, Foot + 10, 356, 62, () => _asking!.Show(), true);

        _asking = At(p, new Panel { MouseFilter = Control.MouseFilterEnum.Stop }, 2, 2, Wide - 4, High - 4);
        _asking.AddThemeStyleboxOverride("panel", Style("0a0506f2", Red, 28, 3));
        _question = Txt(_asking, "", 120, 250, Wide - 244, 130, 42, Red, true, Center, wrap: true);
        _detail = Txt(_asking, "", 180, 390, Wide - 364, 260, 27, White, align: Center, wrap: true);
        _no = Btn(_asking, "No, keep them private", 250, 690, 460, 84, () => _asking.Hide(), true, 27);
        _yes = Btn(_asking, "", 780, 690, 460, 84, Send, size: 27);
        Hide();
    }

    internal void Open(int number, List<KeptTell> tells)
    {
        // What arrives from now on stays out of it, so that nothing slips in while the player reads.
        (_number, _tells, _now) = (number, tells, DateTime.UtcNow);
        _spans.Clear();
        _left.Clear();
        _badge.Text = number == 0 ? "For your newest petition" : $"For petition {number}";
        _warning.Text = "Every Guide, Senior Guide and GM who looks after your petition, and the host of this server, can open what stands on the right. They get nothing else: no other tells, and no group, guild, raid or channel chat. "
            + "A player whom you report does not see it. You are told who opens it. You can take it back at any time, but whoever has read it knows it.";
        _asking.Hide();
        ShowPeople();
        ShowSeen();
        Show();
    }

    internal void Close()
    {
        Hide();
        _asking.Hide();
        // Nothing of it stays behind.
        (_tells, _number) = ([], 0);
        _spans.Clear();
        _left.Clear();
        Clear(_people);
        Clear(_seen);
    }

    /// <summary>Whose tells, and which entry of the list.</summary>
    internal void Pick(string with, int span)
    {
        _spans[with] = span;
        _asking.Hide();
        ShowSeen();
    }

    internal void LeaveOut(KeptTell tell)
    {
        if (!_left.Remove(tell)) _left.Add(tell);
        _asking.Hide();
        ShowSeen();
    }

    private IEnumerable<KeptTell> InReach => _tells.Where(t => Spans[_spans.GetValueOrDefault(t.With)].Minutes is var m && m > 0 && (_now - t.At).TotalMinutes <= m);
    internal List<KeptTell> Picked => InReach.Where(t => t.Text != null && !_left.Contains(t)).ToList();

    private void ShowPeople()
    {
        Clear(_people);
        foreach (var one in _tells.GroupBy(t => t.With, StringComparer.OrdinalIgnoreCase).OrderByDescending(g => g.Last().At))
        {
            string name = one.Key;
            var row = new Panel { CustomMinimumSize = new(0, 76) };
            row.AddThemeStyleboxOverride("panel", Style("ffffff06", "ffffff00"));
            _people.AddChild(row);
            Txt(row, name, 18, 6, 280, 36, 25, White, true);
            Txt(row, $"{one.Count()} {(one.Count() == 1 ? "tell" : "tells")}, last {one.Last().At.ToLocalTime():HH:mm}", 18, 42, 280, 28, 19, Muted);
            var list = At(row, new Dropdown(), 300, 13, 246, 50);
            foreach (var span in Spans) list.AddItem(span.Name);
            list.Selected = 0;
            list.ItemSelected += i => Pick(name, (int)i);
        }
    }

    private void ShowSeen()
    {
        Clear(_seen);
        foreach (var tell in InReach)
        {
            bool shared = tell.Text != null && !_left.Contains(tell);
            var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            row.AddThemeConstantOverride("separation", 12);
            _seen.AddChild(row);
            string words = tell.Text == null ? "(in a language you do not fully know, stays private)" : shared ? tell.Text : "(left out: they see that something is missing here, but not what)";
            var label = Txt(row, $"{tell.At.ToLocalTime():HH:mm}  {(tell.Mine ? $"You to {tell.With}" : $"{tell.With} to you")}: {words}", 0, 0, 10, 10, 21, shared ? White : "7d776c", wrap: true);
            label.ClipText = false;
            label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            label.CustomMinimumSize = new(SeenWide - 140, 0);
            if (tell.Text == null) continue;
            var button = Btn(row, shared ? "Leave out" : "Put back", 0, 0, 120, 40, () => LeaveOut(tell), size: 18);
            button.CustomMinimumSize = new(120, 40);
            button.SizeFlagsVertical = Control.SizeFlags.ShrinkBegin;
        }
        var picked = Picked;
        string count = picked.Count == 1 ? "1 private tell" : $"{picked.Count} private tells";
        string names = string.Join(", ", picked.Select(t => t.With).Distinct(StringComparer.OrdinalIgnoreCase));
        _none.Text = _tells.Count == 0 ? "You have no tells since you started the game" : _seen.GetChildCount() == 0 ? "Nothing. All of your tells are private" : "";
        _count.Text = picked.Count == 0 ? "" : $"The staff will read {count}";
        _share.Text = picked.Count == 0 ? "Nothing picked" : $"Share {count}";
        _share.Disabled = picked.Count == 0;
        _question.Text = $"Let the staff read {count} with {names}?";
        _detail.Text = "The Guides and GMs who look after your petition and the host of this server will be able to read every word that you have picked, both what you wrote and what was written to you. If anything in it is too personal, go back and leave it out.";
        _yes.Text = $"Yes, let them read {(picked.Count == 1 ? "it" : $"these {picked.Count}")}";
    }

    private void Send()
    {
        var picked = Picked;
        int number = _number;
        Close();
        if (picked.Count > 0) Share(number, picked);
    }
}
