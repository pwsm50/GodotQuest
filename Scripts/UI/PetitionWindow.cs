using CampCheck.Net;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal enum PetitionTab { Petitions, Players, Log }

/// <summary>
/// For the staff of a server: what players ask for, who is online, and what the staff has done. For everybody else their own petitions, and
/// a line to write a new one. docs/reference/game-masters.md.
/// </summary>
internal sealed partial class PetitionWindow : CanvasLayer, ILook
{
    private const int Wide = 1500, High = 1000, Top = 184, Left = 48, ListWide = 470, Foot = High - 114;
    private const int DetailX = Left + ListWide + 40, DetailWide = Wide - DetailX - Left - BarWide;
    private readonly Label _badge, _none, _title, _about;
    private readonly Button[] _tabs;
    private readonly Control _cases, _wide, _orders;
    private readonly ScrollContainer _wideScroll;
    private readonly VBoxContainer _list, _lines, _rows;
    private readonly LineEdit _entry;
    private readonly Button _send;
    private readonly KeptChoices _kept;
    private StaffView _view = new(StaffRank.None, [], [], []);
    private PetitionTab _tab;
    private int _chosen;
    private string _shown = "";

    /// <summary>What the buttons do, as the player would type it.</summary>
    internal required Action<string> Command { get; init; }
    internal required Action<bool> Watch { get; init; }
    internal required Action<string> Whisper { get; init; }
    /// <summary>The player picks tells for this petition, or takes them back.</summary>
    internal required Action<int> ShareTells { get; init; }
    internal required Action<int> TakeBack { get; init; }
    internal LineEdit EntryForTest => _entry;
    internal StaffView ViewForTest => _view;
    internal int ChosenForTest => _chosen;
    private bool IsStaff => _view.Rank != StaffRank.None;

    internal PetitionWindow()
    {
        Layer = 24;
        var root = Root(this, "PetitionWindow");
        var p = Window(root, Wide, High, "PETITIONS", "Help from the game masters", "book", Close, out _badge, out _);
        _tabs = Enum.GetValues<PetitionTab>().Select((tab, i) => Btn(p, tab.ToString(), Left + i * 210, Top, 200, 58, () => Choose(tab), size: 23)).ToArray();
        _cases = At(p, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, 0, 0, Wide, High);
        Scroll(_cases, Left, Top + 78, ListWide, Foot - Top - 78 + 66, out _list);
        _title = Txt(_cases, "", DetailX, Top + 74, DetailWide, 46, 30, Gold, true);
        _about = Txt(_cases, "", DetailX, Top + 120, DetailWide, 36, 21, Muted);
        Scroll(_cases, DetailX, Top + 172, DetailWide, Foot - Top - 172 - 90, out _lines, 10);
        _orders = At(_cases, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, DetailX, Foot - 72, DetailWide, 54);
        _entry = At(_cases, new LineEdit { MaxLength = 400 }, DetailX, Foot + 8, DetailWide - 190, 58);
        Field(_entry, 23);
        _entry.TextSubmitted += _ => Send();
        _send = Btn(_cases, "Send", DetailX + DetailWide - 174, Foot + 8, 184, 58, Send, true, 23);
        _wide = At(p, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, 0, 0, Wide, High);
        _wideScroll = Scroll(_wide, Left, Top + 78, Wide - 2 * Left - BarWide, Foot - Top - 78 + 66, out _rows, 6);
        _none = Txt(p, "", Left, Top + 200, Wide - 2 * Left, 100, 30, Muted, align: Center);
        Hide();
        _kept = new KeptChoices("petitions", () => { if (Visible) Display(); }).Option("tab", () => _tab, v => _tab = v);
        _kept.Read();
    }

    public void ReadLook() => _kept.Read();

    internal void Toggle() { if (Visible) Close(); else Open(); }

    internal void Open()
    {
        Show();
        _shown = "";
        Display();
        Watch(true);
    }

    internal void Close()
    {
        if (Visible) Watch(false);
        _entry.ReleaseFocus();
        Hide();
    }

    internal void Know(StaffView view)
    {
        _view = view;
        Display();
    }

    internal void Choose(PetitionTab tab)
    {
        _tab = tab;
        Display();
        _kept.Keep();
    }

    internal void Pick(int number)
    {
        if (_chosen != number) _entry.Text = "";
        _chosen = number;
        Display();
    }

    private StaffView.Case? Chosen => _view.Cases.Find(c => c.Number == _chosen);

    private void Send()
    {
        string text = _entry.Text.Trim();
        if (text == "") return;
        if (!IsStaff) Command("/petition " + text);
        else if (Chosen is { IsOpen: true }) Command($"/petitions {_chosen} reply {text}");
        else return;
        _entry.Text = "";
    }

    private void Display()
    {
        // The tabs belong to a rank, but the choice is kept for whoever loses it only for a while.
        var tab = !IsStaff || _tab == PetitionTab.Log && _view.Rank != StaffRank.GameMaster ? PetitionTab.Petitions : _tab;
        for (int i = 0; i < _tabs.Length; i++)
        {
            _tabs[i].Visible = IsStaff && ((PetitionTab)i != PetitionTab.Log || _view.Rank == StaffRank.GameMaster);
            Mark(_tabs[i], (int)tab == i);
        }
        if (Chosen == null) _chosen = _view.Cases.FirstOrDefault()?.Number ?? 0;
        int open = _view.Cases.Count(c => c.IsOpen);
        _badge.Text = open == 1 ? "1 open" : $"{open} open";
        // Building the rows anew under the pointer would swallow a click.
        string now = $"{tab} {_chosen} {_view.Pack()}";
        if (now == _shown) return;
        _shown = now;
        _cases.Visible = tab == PetitionTab.Petitions;
        _wide.Visible = !_cases.Visible;
        _none.Text = tab == PetitionTab.Petitions && _view.Cases.Count == 0 ? "No petitions" : "";
        if (tab == PetitionTab.Petitions) ShowCases();
        else if (tab == PetitionTab.Players) ShowPeople();
        else ShowLog();
    }

    private void ShowCases()
    {
        Clear(_list);
        Clear(_lines);
        Clear(_orders);
        foreach (var one in _view.Cases)
        {
            var row = Row(_list, 84, () => Pick(one.Number), one.Number == _chosen);
            Txt(row, $"{one.Number}  {(one.About == "" ? one.Name : $"{one.Name} about {one.About}")}", 18, 8, ListWide - 36, 36, 24, one.IsOpen ? White : Muted, true);
            Txt(row, one.IsOpen ? one.Taker == "" ? "Waiting" : $"With {one.Taker}" : "Closed", 18, 44, ListWide - 36, 32, 20, one.IsOpen && one.Taker == "" ? Green : Muted);
        }
        var c = Chosen;
        _title.Text = c == null ? "" : IsStaff ? $"{c.Title}  ·  {c.Name}" : c.Title;
        _about.Text = c == null ? "" : $"{c.Opened.ToLocalTime():MMMM d, HH:mm}  ·  {c.Place}{(IsStaff ? c.Online ? "  ·  online" : "  ·  offline" : "")}{(c.IsOpen ? "" : $"  ·  {c.Outcome}")}";
        foreach (var line in c?.Lines ?? []) Paragraph($"{line.From}:  {line.Text}", line.Staff ? Gold : White, 24);
        if (c is { Shared.Count: > 0 })
        {
            string with = string.Join(", ", c.Shared.Select(s => $"{s.Name} ({s.Count}, {s.From.ToLocalTime():HH:mm} to {s.To.ToLocalTime():HH:mm})"));
            Paragraph(IsStaff ? $"{c.Name} lets you read private tells with {with}" : $"The staff can read these private tells of yours: {with}", IsStaff ? "d3ac5c" : "ff6b5e", 21);
            if (!IsStaff) Paragraph(c.ReadBy.Count == 0 ? "Nobody has opened them yet" : $"Opened by {string.Join(", ", c.ReadBy)}", Muted, 20);
            foreach (string tell in c.Tells ?? []) Paragraph(tell, White, 20);
        }
        else if (c is { IsOpen: true }) Paragraph(IsStaff ? $"{c.Name} has shared no private tells" : "The staff cannot read any of your private tells", Muted, 20);
        if (c?.Heard.Count > 0)
        {
            Paragraph(IsStaff ? $"What {c.Name} had heard in open chat" : "Open chat that went along", "d3ac5c", 21);
            foreach (string heard in c.Heard) Paragraph(heard, Muted, 20);
        }
        _entry.Visible = _send.Visible = !IsStaff || c is { IsOpen: true };
        _entry.PlaceholderText = IsStaff ? "Answer" : _view.Cases.Any(o => o is { IsOpen: true, About: "" }) ? "Add to your petition" : "What you need help with";
        if (c is not { IsOpen: true }) return;
        int x = 0;
        void Order(string text, int wide, string line) { Btn(_orders, text, x, 0, wide, 54, () => Command(line), size: 21); x += wide + 10; }
        void Decide(string text, int wide, Action click) { Btn(_orders, text, x, 0, wide, 54, click, size: 21); x += wide + 10; }
        if (!IsStaff)
        {
            if (c.About == "") Order("Withdraw", 150, "/petition delete");
            Decide(c.Shared.Count == 0 ? "Share private tells…" : "Change shared tells…", 270, () => ShareTells(c.Number));
            if (c.Shared.Count > 0) Decide("Take tells back", 200, () => TakeBack(c.Number));
            return;
        }
        Order(c.Taker == "" ? "Take" : "Let go", 120, $"/petitions {c.Number} take");
        if (c.Online)
        {
            Order("Go to", 120, $"/goto {c.Name}");
            Order("Summon", 130, $"/summon {c.Name}");
        }
        if (c.Shared.Count > 0 && c.Tells == null) Order("Read tells", 150, $"/petitions {c.Number} tells");
        Order("Pass on", 130, $"/petitions {c.Number} up");
        Order("Close", 120, $"/petitions {c.Number} close");
    }

    private void Paragraph(string text, string color, int size)
    {
        var label = Txt(_lines, text, 0, 0, DetailWide, 10, size, color, wrap: true);
        label.ClipText = false;
        label.CustomMinimumSize = new(DetailWide, 0);
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
    }

    private void ShowPeople()
    {
        Clear(_rows);
        foreach (var one in _view.People)
        {
            var row = new Panel { CustomMinimumSize = new(0, 62) };
            row.AddThemeStyleboxOverride("panel", Style("ffffff06", "ffffff00"));
            _rows.AddChild(row);
            Txt(row, Staff.Tag((byte)one.Rank) + one.Name, 18, 0, 290, 62, 24, one.Rank == StaffRank.None ? White : Gold, true);
            Txt(row, $"{(one.State == "" ? "" : $"{one.State}  ·  ")}{one.About}  ·  {one.Place}", 320, 0, 490, 62, 21, Muted);
            int x = 820;
            void Order(string text, int wide, Action click) { Btn(row, text, x, 8, wide, 46, click, size: 20); x += wide + 8; }
            Order("Tell", 80, () => Whisper(one.Name));
            Order("Go to", 90, () => Command($"/goto {one.Name}"));
            Order("Summon", 110, () => Command($"/summon {one.Name}"));
            bool muted = one.State.Contains("muted"), frozen = one.State.Contains("frozen");
            Order(muted ? "Unmute" : "Mute", 110, () => Command($"/{(muted ? "unmute" : "mute")} {one.Name}"));
            Order(frozen ? "Unfreeze" : "Freeze", 120, () => Command($"/{(frozen ? "unfreeze" : "freeze")} {one.Name}"));
        }
    }

    private void ShowLog()
    {
        Clear(_rows);
        foreach (string line in Enumerable.Reverse(_view.Log))
        {
            var label = Txt(_rows, line, 0, 0, Wide - 2 * Left - BarWide, 10, 20, Muted, wrap: true);
            label.ClipText = false;
            label.CustomMinimumSize = new(Wide - 2 * Left - BarWide, 0);
        }
        _wideScroll.ScrollVertical = 0;
    }
}
