using CampCheck.Game.Characters;
using CampCheck.Game.Social;
using CampCheck.Net;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The player's friends with where they are, and those they do not want to hear.</summary>
internal sealed partial class FriendWindow : CanvasLayer, ILook
{
    private const int Wide = 1200, High = 1000;
    private readonly SocialLists _lists;
    private readonly Label _badge;
    private readonly Button _friends, _ignored, _add;
    private readonly LineEdit _name;
    private readonly VBoxContainer _list;
    private Dictionary<string, (PlayerLook Look, string Zone)> _online = new(StringComparer.OrdinalIgnoreCase);
    private bool _showsIgnored, _connected;
    private readonly KeptChoices _kept;
    private string _shown = "";

    internal required Action<string> Whisper { get; init; }
    internal required Action<string> InviteToGroup { get; init; }
    /// <summary>A list has changed here and has to be saved.</summary>
    internal required Action Changed { get; init; }
    internal IEnumerable<string> RowsForTest => _list.GetChildren().Select(row => string.Join(" ", row.GetChildren().OfType<Label>().Select(l => l.Text)));

    internal FriendWindow(SocialLists lists)
    {
        _lists = lists;
        Layer = 24;
        var root = Root(this, "FriendWindow");
        var p = Window(root, Wide, High, "FRIENDS", "Who is online", "person", Close, out _badge, out _);
        _friends = Btn(p, "Friends", 48, 184, 200, 58, () => Open(), size: 23);
        _ignored = Btn(p, "Ignored", 258, 184, 200, 58, () => Open(true), size: 23);
        _name = At(p, new LineEdit { MaxLength = 30, PlaceholderText = "Name of a player" }, 600, 184, 370, 58);
        Field(_name, 23);
        _name.TextSubmitted += _ => Add();
        _add = Btn(p, "Add", 984, 184, 168, 58, Add, true, 23);
        Scroll(p, 48, 262, Wide - 96, High - 262 - 100, out _list);
        lists.Changed += () => { if (Visible) Display(); };
        Hide();
        _kept = new KeptChoices("friends", () => { if (Visible) Display(); }).Flag("ignored", () => _showsIgnored, v => _showsIgnored = v);
        _kept.Read();
    }

    public void ReadLook() => _kept.Read();

    internal void Toggle() { if (Visible) Close(); else Open(_showsIgnored); }

    internal void Open(bool ignored = false)
    {
        _showsIgnored = ignored;
        _shown = "";
        Show();
        Display();
        _kept.Keep();
    }

    internal void Close() { _name.ReleaseFocus(); Hide(); }

    /// <summary>Who is on the server now, or null without one.</summary>
    internal void Know(IReadOnlyList<(PlayerLook Look, string Zone)>? all)
    {
        _connected = all != null;
        _online = new(StringComparer.OrdinalIgnoreCase);
        foreach (var one in all ?? []) _online[one.Look.Name] = one;
        Display();
    }

    private void Add()
    {
        var list = _showsIgnored ? _lists.Ignored : _lists.Friends;
        string name = _name.Text.Trim();
        if (name == "" || SocialLists.Has(list, name)) return;
        if (_lists.Toggle(list, name) != true) return;
        _name.Text = "";
        Changed();
    }

    private void Display()
    {
        Mark(_friends, !_showsIgnored);
        Mark(_ignored, _showsIgnored);
        _badge.Text = $"{_lists.Friends.Count(_online.ContainsKey)} of {_lists.Friends.Count} friends online";
        var rows = (_showsIgnored ? _lists.Ignored : _lists.Friends).OrderBy(n => !_online.ContainsKey(n)).ThenBy(n => n).Select(n => (Name: n, Text: State(n))).ToList();
        // Building the rows anew under the pointer would swallow a click.
        string now = _showsIgnored + string.Join('\n', rows);
        if (now == _shown) return;
        _shown = now;
        Clear(_list);
        foreach (var (name, text) in rows)
        {
            bool here = _online.ContainsKey(name);
            var row = new Panel { CustomMinimumSize = new(0, 62) };
            row.AddThemeStyleboxOverride("panel", Style("ffffff06", "ffffff00"));
            _list.AddChild(row);
            Txt(row, name, 18, 0, 260, 62, 24, here && !_showsIgnored ? Gold : White, true);
            Txt(row, text, 290, 0, _showsIgnored ? 560 : 420, 62, 21, here ? White : Muted);
            if (here && !_showsIgnored)
            {
                Btn(row, "Tell", 720, 8, 100, 46, () => Whisper(name), size: 20);
                Btn(row, "Invite", 828, 8, 110, 46, () => InviteToGroup(name), size: 20);
            }
            Btn(row, "Remove", 946, 8, 140, 46, () => { _lists.Toggle(_showsIgnored ? _lists.Ignored : _lists.Friends, name); Changed(); }, size: 20);
        }
        if (rows.Count == 0) Txt(_list, "", 0, 0, 0, 0).CustomMinimumSize = new(0, 1);
    }

    private string State(string name)
    {
        if (_showsIgnored) return "";
        if (!_online.TryGetValue(name, out var at)) return _connected ? "Offline" : "";
        if (at.Look.Level == 0) return "Online";
        return $"{at.Look.Level} {ClassicCharacterData.GetClass((ClassId)at.Look.Class).Name} in {ZoneNames.Of(at.Zone)}{(at.Look.Marks.HasFlag(PlayerMarks.Away) ? " · AFK" : "")}{(at.Look.Marks.HasFlag(PlayerMarks.Seeking) ? " · LFG" : "")}";
    }
}
