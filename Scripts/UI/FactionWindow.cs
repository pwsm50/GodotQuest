using CampCheck.Game;
using CampCheck.Game.Content;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// The character's standings: which changed last and by how much, how each faction regards the character, and to which one the
/// target belongs. docs/reference/factions.md
/// </summary>
internal sealed partial class FactionWindow : CanvasLayer, ILook
{
    private const int Wide = 1200, High = 1000, Left = 48, RowWide = Wide - 2 * Left, RowHigh = 84, ListTop = 452, AboutHigh = 176;
    private const string Orange = "eda15c";

    /// <summary>One faction's line. It is made once and then only rewritten.</summary>
    private sealed record Line(Panel Box, Label Regard, Label Points, Label Change, Label When)
    {
        public bool? Latest;
    }

    private readonly FactionBook _book;
    private readonly Func<SpawnedNpc?> _target;
    private readonly Func<IEnumerable<SpawnedNpc>> _around;
    private readonly Label _badge, _name, _side, _kill, _none;
    private readonly LineEdit _search;
    private readonly Button _changed, _all;
    private readonly ScrollContainer _scroll;
    private readonly VBoxContainer _list;
    private readonly Dictionary<int, Line> _lines = [];
    // The creature itself can become another one when it comes up again, so its record is kept.
    private (string Name, NpcDef Def)? _last;
    private bool _every, _stale = true;
    private readonly KeptChoices _kept;
    private double _next;

    internal Button AllForTest => _all;
    internal LineEdit SearchForTest => _search;
    internal string AboutForTest => string.Join(" | ", _name.Text, _side.Text, _kill.Text);
    internal IEnumerable<string> RowsForTest => _list.GetChildren().OfType<Panel>().Where(p => p.Visible).Select(p => string.Join(" | ", p.GetChildren().OfType<Label>().Select(l => l.Text)));
    internal Control? RowForTest(int faction) => _lines.GetValueOrDefault(faction)?.Box;

    internal FactionWindow(FactionBook book, Func<SpawnedNpc?> target, Func<IEnumerable<SpawnedNpc>> around)
    {
        (_book, _target, _around) = (book, target, around);
        Layer = 24;
        var p = Window(Root(this, "FactionWindow"), Wide, High, "FACTIONS", "How others regard you", "flag", Hide, out _badge, out _);
        var about = Box(p, Left, 184, RowWide, AboutHigh);
        _name = Txt(about, "", 24, 12, 460, 48, 30, Gold, true);
        _side = Txt(about, "", 24, 62, 460, 100, 24, wrap: true);
        _side.VerticalAlignment = VerticalAlignment.Top;
        _kill = Txt(about, "", 504, 14, RowWide - 528, AboutHigh - 28, 22, wrap: true);
        _kill.VerticalAlignment = VerticalAlignment.Top;
        _search = At(p, new LineEdit { PlaceholderText = "Search", ClearButtonEnabled = true }, Left, 376, 560, 60);
        Field(_search);
        _search.TextChanged += _ => Again();
        _changed = Btn(p, "Changed", Wide - Left - 410, 380, 200, 52, () => Choose(false), true, 22);
        _all = Btn(p, "All", Wide - Left - 200, 380, 200, 52, () => Choose(true), size: 22);
        _scroll = Scroll(p, Left, ListTop, RowWide, High - ListTop - 44, out _list);
        _none = Txt(p, "", Left, ListTop, RowWide, 240, 28, Muted, align: Center);
        _book.Changed += () => _stale = true;
        Hide();
        _kept = new KeptChoices("factions", () => Choose(_every)).Flag("every", () => _every, v => _every = v);
        _kept.Read();
    }

    public void ReadLook() => _kept.Read();

    internal void Toggle()
    {
        if (Visible) { Hide(); return; }
        Show();
        _stale = true;
    }

    private void Choose(bool every)
    {
        _every = every;
        Mark(_changed, !every);
        Mark(_all, every);
        Again();
        _kept.Keep();
    }

    private void Again()
    {
        _scroll.ScrollVertical = 0;
        _stale = true;
    }

    public override void _Process(double delta)
    {
        // Watched while the window is closed as well: what somebody has just killed is no longer their target.
        if (_target() is { IsPlayer: false } now && !ReferenceEquals(_last?.Def, now.Def))
        {
            _last = (now.Name, now.Def);
            _stale = true;
        }
        if (!Visible || !_stale && (_next -= delta) > 0) return;
        // Time goes on, and gear, illusions and spells count as well.
        Fill();
        (_stale, _next) = (false, 5);
    }

    private void Fill()
    {
        Describe();
        string wanted = _search.Text.Trim();
        var changes = _book.Changes;
        long latest = changes.Count == 0 ? 0 : changes.Values.Max(c => c.When);
        // A search looks through all of them.
        var shown = (_every || wanted != "" ? FactionTable.Ids.Where(FactionTable.IsNamed) : _book.AllEarned.Keys.Union(changes.Keys))
            .Where(f => wanted == "" || FactionTable.Name(f).Contains(wanted, StringComparison.OrdinalIgnoreCase));
        var order = (_every || wanted != "" ? shown.OrderBy(FactionTable.Name, StringComparer.OrdinalIgnoreCase)
            : shown.OrderByDescending(f => changes.GetValueOrDefault(f)?.When ?? 0).ThenByDescending(f => Math.Abs(_book.Earned(f)))).ToList();
        foreach (var (faction, line) in _lines) line.Box.Visible = false;
        for (int i = 0; i < order.Count; i++)
        {
            if (!_lines.TryGetValue(order[i], out var line)) _lines[order[i]] = line = Make(order[i]);
            line.Box.Visible = true;
            if (line.Box.GetIndex() != i) _list.MoveChild(line.Box, i);
            // One kill moves several at once.
            Write(order[i], line, changes.GetValueOrDefault(order[i]) is { } change && latest - change.When < 500);
        }
        _none.Visible = order.Count == 0;
        _none.Text = wanted != "" ? "No faction has this name" : "No standing has changed yet";
        int moved = _book.AllEarned.Count;
        _badge.Text = moved == 1 ? "1 standing changed" : $"{moved} standings changed";
    }

    private Line Make(int faction)
    {
        var box = new Panel { CustomMinimumSize = new(0, RowHigh), MouseFilter = Control.MouseFilterEnum.Pass };
        _list.AddChild(box);
        Txt(box, FactionTable.Name(faction), 22, 6, 560, 40, 26, Gold, true);
        var line = new Line(box, Txt(box, "", 22, 46, 300, 32, 22), Txt(box, "", 600, 0, 190, RowHigh, 28, align: Right, bold: true),
            Txt(box, "", 820, 6, RowWide - 842, 40, 28, align: Right, bold: true), Txt(box, "", 820, 46, RowWide - 842, 32, 20, Muted, align: Right));
        HoverCard.Attach(box, () => [Explain(faction)]);
        return line;
    }

    private void Write(int faction, Line line, bool latest)
    {
        var con = _book.ConOf(faction);
        Say(line.Regard, con.ToString(), Tone(con));
        Say(line.Points, Number(_book.Value(faction)), White);
        var change = _book.Changes.GetValueOrDefault(faction);
        Say(line.Change, change == null ? "" : change.Points == 0 ? "at its limit" : Signed(change.Points), change?.Points switch { > 0 => Green, < 0 => Card.Bad, _ => Muted });
        line.When.Text = Ago(faction);
        if (line.Latest == latest) return;
        line.Latest = latest;
        line.Box.AddThemeStyleboxOverride("panel", latest ? Highlight() : Style("ffffff06", "ffffff00"));
    }

    private void Describe()
    {
        if (_last is not { } seen)
        {
            (_name.Text, _kill.Text) = ("No target", "");
            Say(_side, "", Muted);
            return;
        }
        int group = seen.Def.FactionGroup, own = FactionTable.Primary(group);
        _name.Text = seen.Name;
        if (FactionTable.IsNamed(own)) Say(_side, $"{FactionTable.Name(own)}\n{_book.ConOf(own)}", Tone(_book.ConOf(own)));
        else Say(_side, "No faction", Muted);
        var hits = FactionTable.Hits(group);
        _kill.Text = hits.Count == 0 ? "Killing it changes no standing" : "Killing it\n" + string.Join(", ", hits.OrderBy(h => h.Value).Select(h => $"{FactionTable.Name(h.Key)} {Signed(h.Value)}"));
    }

    /// <summary>What a standing is made of, and who here belongs to the faction.</summary>
    private Card Explain(int faction)
    {
        var (race, cls, deity) = _book.Opinion(faction);
        int value = _book.Value(faction), earned = _book.Earned(faction), other = value - _book.OwnValue(faction);
        var card = new Card("", 0, FactionTable.Name(faction), _book.ConOf(faction).ToString()).Part("Standing", Number(value)).Line();
        foreach (var (name, points) in new[] { ("Race", race), ("Class", cls), ("Deity", deity), ("Your deeds", earned), ("Spells and items", other) })
            if (points != 0) card.Part(name, Signed(points));
        var here = _around().Where(n => n is { IsPlayer: false, Unseen: false } && FactionTable.Primary(n.Def.FactionGroup) == faction).Select(n => n.Name).Distinct().Order().ToList();
        if (here.Count > 0) card.Line().Text("In this zone: " + string.Join(", ", here.Take(8)) + (here.Count > 8 ? $" and {here.Count - 8} more" : ""));
        return card;
    }

    private string Ago(int faction)
    {
        if (_book.Changes.GetValueOrDefault(faction) is not { } change) return "";
        long minutes = Math.Max(0, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - change.When) / 60_000;
        return minutes switch { < 1 => "just now", < 60 => $"{minutes} min ago", < 1440 => $"{minutes / 60} hr ago", < 2880 => "1 day ago", _ => $"{minutes / 1440} days ago" };
    }

    private static void Say(Label label, string text, string color)
    {
        label.Text = text;
        if (label.GetThemeColor("font_color") is var now && now != new Color(color)) label.AddThemeColorOverride("font_color", new Color(color));
    }

    private static string Number(int points) => points < 0 ? $"−{-points}" : points.ToString();
    private static string Signed(int points) => points > 0 ? $"+{points}" : Number(points);
    private static string Tone(FactionCon con) => con switch
    {
        <= FactionCon.Amiable => Green, FactionCon.Indifferent => White, FactionCon.Apprehensive => Gold, FactionCon.Dubious => Orange, _ => "ff7060",
    };
}
