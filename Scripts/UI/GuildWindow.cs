using System.Globalization;
using CampCheck.Game.Characters;
using CampCheck.Net;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal enum GuildTab { Members, Events, Dkp, Ranks, History }

/// <summary>
/// The guild of the player: members, calendar, ranks and history. It shows only the buttons that the player's rank may use,
/// but that is a courtesy. The server checks every wish again. docs/reference/online.md
/// </summary>
internal sealed partial class GuildWindow : CanvasLayer, ILook
{
    private const int Wide = 1760, High = 1240, PageTop = 346, PageHigh = 796;
    private readonly Label _badge, _name, _motto, _word, _nobody;
    private readonly Control _guild, _alone;
    private readonly Button _editMotto, _leave, _end, _found;
    private readonly LineEdit _mottoField, _foundField;
    private readonly Button[] _tabs;
    private readonly Control[] _pages;
    private Action<GuildView>? _waiting;
    private GuildView? _view;
    private GuildTab _tab;
    private readonly KeptChoices _kept;
    private GuildMay _may;
    private int _rank;
    private string _guildName = "";
    private double _wordFor;

    /// <summary>The name of the player's character.</summary>
    internal required Func<string> Me { get; init; }
    /// <summary>The window that asks whether the player is sure.</summary>
    internal required Func<ConfirmPrompt> Sure { get; init; }
    internal required Func<bool> IsOnline { get; init; }
    /// <summary>Asks the server for something. The last part writes whatever goes with it.</summary>
    internal required Action<GuildAct, string, Action<BinaryWriter>?> Ask { get; init; }
    internal required Action<string> Whisper { get; init; }
    internal required Func<string, bool> Nearby { get; init; }
    internal required Action<string> InviteToGroup { get; init; }

    internal GuildView? ViewForTest => _view;
    internal string WordForTest => _word.Text;
    internal LineEdit MottoForTest => _mottoField;
    internal Button EditMottoForTest => _editMotto;

    internal GuildWindow()
    {
        Layer = 24;
        var root = Root(this, "GuildWindow");
        var p = Window(root, Wide, High, "GUILD", "", "flag", Close, out _badge, out _name);
        _guild = At(p, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, 0, 0, Wide, High);
        Box(_guild, 48, 180, 1664, 78, "0c0e14", "302a22", 14);
        Txt(_guild, "Message of the day", 72, 180, 236, 78, 21, Muted);
        _motto = Txt(_guild, "", 312, 184, 1236, 70, 23, Gold, wrap: true);
        _mottoField = At(_guild, new LineEdit { MaxLength = Guild.MostMotto, PlaceholderText = "Message of the day" }, 306, 191, 1240, 56);
        Field(_mottoField, 22);
        _mottoField.TextSubmitted += _ => EditMotto();
        _editMotto = Btn(_guild, "Edit", 1564, 192, 132, 54, EditMotto, size: 22);

        ShowMottoField(false);

        _tabs = Enum.GetValues<GuildTab>().Select((t, i) => Btn(_guild, t == GuildTab.Dkp ? "DKP" : t.ToString(), 48 + i * 178, 274, 170, 56, () => Open(t), size: 22)).ToArray();
        _word = Txt(p, "", 944, 270, 398, 64, 19, White, align: Center, wrap: true);
        _leave = Btn(_guild, "Leave guild", 1350, 274, 176, 56, () => AskFirst(Question.LeaveGuild, "Leave the guild?", "Somebody has to invite you again to come back.", "Leave", () => Ask(GuildAct.Remove, "", null)), size: 21);
        _end = Btn(_guild, "End guild", 1536, 274, 176, 56, () => AskFirst(Question.EndGuild, $"End {_guildName}?", $"It ends for all {_view?.Members.Count} members. This cannot be undone.", "End guild", () => Ask(GuildAct.Delete, _guildName, null)), size: 21);
        _pages = Enum.GetValues<GuildTab>().Select(_ => At(_guild, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, 0, PageTop, Wide, PageHigh)).ToArray();
        BuildMembers(_pages[0]);
        BuildEvents(_pages[1]);
        BuildDkp(_pages[2]);
        BuildRanks(_pages[3]);
        BuildHistory(_pages[4]);

        _alone = At(p, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, 0, 0, Wide, High);
        Box(_alone, 430, 360, 900, 400);
        _nobody = Txt(_alone, "", 480, 390, 800, 150, 27, White, align: Center, wrap: true);
        _foundField = At(_alone, new LineEdit { MaxLength = 30, PlaceholderText = "Name of the new guild" }, 530, 570, 700, 66);
        Field(_foundField);
        _foundField.TextSubmitted += _ => FoundGuild();
        _found = Btn(_alone, "Found guild", 730, 662, 300, 66, FoundGuild, true);
        Hide();
        _kept = new KeptChoices("guild", () => { if (Visible) Display(); }).Option("tab", () => _tab, v => _tab = v)
            .Flag("offline", () => _showOffline, v => _showOffline = v)
            .Number("sort", () => _sort, v => _sort = (int)v, -1, Columns.Length - 1).Flag("backwards", () => _backwards, v => _backwards = v)
            .Option("dkp", () => _dkpPart, v => _dkpPart = v).Number("dkpsort", () => _dkpSort, v => _dkpSort = (int)v, 0, DkpColumns.Length - 1).Flag("dkpbackwards", () => _dkpBack, v => _dkpBack = v);
        _kept.Read();
    }

    public void ReadLook() => _kept.Read();

    // ------------------------------------------------------------------------------------------------ open and close

    internal void Toggle() { if (Visible) Close(); else Open(_tab); }

    internal void Open(GuildTab tab)
    {
        if (!Visible)
        {
            _view = null;
            Show();
            if (IsOnline()) Ask(GuildAct.Watch, "1", null);
        }
        if (tab != _tab) CloseEditor();
        _tab = tab;
        Display();
    }

    internal void Close()
    {
        if (!Visible) return;
        CloseEditor();
        ShowMottoField(false);
        Hide();
        WatchDkp();
        if (IsOnline()) Ask(GuildAct.Watch, "", null);
    }

    /// <summary>Which guild the player is in now, and what they may do there.</summary>
    internal void Belong(string guild, int rank, GuildMay may)
    {
        if (guild != _guildName)
        {
            (_view, _points, _pointsOf, _watchesPoints) = (null, null, "", false);
            CloseEditor();
            if (guild != "" && Visible) Ask(GuildAct.List, "", null);
        }
        (_guildName, _rank, _may) = (guild, rank, may);
        if (Visible) Display();
    }

    internal void Set(GuildView view)
    {
        _view = view;
        var waiting = _waiting;
        _waiting = null;
        waiting?.Invoke(view);
        if (Visible) Display();
    }

    /// <summary>Does something with the guild as it is now.</summary>
    internal void WithView(Action<GuildView> then)
    {
        _waiting = then;
        Ask(GuildAct.List, "", null);
    }

    /// <summary>Shows what the server answered, for a while.</summary>
    internal void Notice(string text) => (_word.Text, _wordFor) = (text, 8);

    public override void _Process(double delta)
    {
        if (_wordFor > 0 && (_wordFor -= delta) <= 0) _word.Text = "";
    }

    private bool May(GuildMay what) => (_may & what) != 0;

    /// <summary>Asks first. The question goes when the window closes or the player leaves the guild.</summary>
    private void AskFirst(Question kind, string title, string detail, string yes, Action agreed)
    {
        string guild = _guildName;
        Sure().Ask(kind, title, detail, yes, "Cancel", agreed, still: () => Visible && _guildName == guild);
    }

    internal void AskRemove(string name)
    {
        if (!Visible) Open(GuildTab.Members);
        AskFirst(Question.RemoveMember, $"Remove {name} from the guild?", "Somebody has to invite them again to come back.", "Remove", () => Ask(GuildAct.Remove, name, null));
    }

    private void FoundGuild() => Ask(GuildAct.Create, _foundField.Text.Trim(), null);

    private void EditMotto()
    {
        if (!_mottoField.Visible)
        {
            _mottoField.Text = _view?.Motto ?? "";
            ShowMottoField(true);
            _mottoField.GrabFocus();
            return;
        }
        string text = _mottoField.Text.Trim();
        ShowMottoField(false);
        if (text != _view?.Motto) Ask(GuildAct.Motto, text == "" ? "-" : text, null);
    }

    private void ShowMottoField(bool on)
    {
        _mottoField.Visible = on;
        _motto.Visible = !on;
        _editMotto.Text = on ? "Save" : "Edit";
    }

    // ------------------------------------------------------------------------------------------------ show

    private void Display()
    {
        _kept.Keep();
        bool online = IsOnline(), member = _guildName != "" && online;
        _guild.Visible = member;
        _alone.Visible = !member;
        _foundField.Visible = _found.Visible = online;
        _name.Text = member ? $"<{_guildName}>{(_view == null ? "" : Wars(_view))}" : "You are not in a guild";
        _badge.Text = _view != null && member ? $"{_view.Ranks[_rank < _view.Ranks.Count ? _rank : 0].Name}   •   {Count(_view.Members.Count, "member")}, {_view.Members.Count(m => m.Online)} online" : Me();
        _nobody.Text = online ? "Found a guild of your own, or let somebody invite you to theirs." : "Guilds need a server. You are playing on your own.";
        if (!member) return;
        for (int i = 0; i < _tabs.Length; i++)
        {
            Mark(_tabs[i], i == (int)_tab);
            _pages[i].Visible = i == (int)_tab && _view != null;
        }
        _end.Visible = _rank == 0;
        // A leader has to hand the guild to somebody first.
        _leave.Visible = _rank != 0;
        _editMotto.Visible = May(GuildMay.Motto);
        if (!_editMotto.Visible) ShowMottoField(false);
        WatchDkp();
        if (_view is not { } view) return;
        _motto.Text = view.Motto == "" ? "—" : view.Motto;
        switch (_tab)
        {
            case GuildTab.Members: ShowMembers(view); break;
            case GuildTab.Events: ShowEvents(view); break;
            case GuildTab.Dkp: ShowDkp(); break;
            case GuildTab.Ranks: ShowRanks(view); break;
            default: ShowHistory(view); break;
        }
    }

    private static string Wars(GuildView view) => view.Wars.Count switch { 0 => "", 1 => $"   •   At war with {view.Wars[0].With}", _ => $"   •   At war with {view.Wars.Count} guilds" };

    // ------------------------------------------------------------------------------------------------ history

    private ScrollContainer _pastScroll = null!;
    private VBoxContainer _past = null!;

    private void BuildHistory(Control p)
    {
        Box(p, 48, 0, 1664, PageHigh);
        _pastScroll = Scroll(p, 66, 16, 1628, PageHigh - 32, out _past, 2);
    }

    private void ShowHistory(GuildView view)
    {
        Refill(_pastScroll, _past, () =>
        {
            foreach (var d in view.Deeds.Reverse())
            {
                var line = new Control { CustomMinimumSize = new(0, 42), MouseFilter = Control.MouseFilterEnum.Ignore };
                _past.AddChild(line);
                Txt(line, $"{Clock(d.At):MMM d, yyyy}   {Hour(Clock(d.At))}", 14, 0, 330, 42, 21, Muted);
                Txt(line, d.Text, 350, 0, 1240, 42, 23, White);
            }
        });
    }

    // ------------------------------------------------------------------------------------------------ words

    private static readonly CultureInfo Plain = CultureInfo.InvariantCulture;

    internal static DateTime Clock(long seconds) => DateTimeOffset.FromUnixTimeSeconds(seconds).LocalDateTime;
    private static string Hour(DateTime at) => at.ToString("h:mm tt", Plain);
    private static string Date(DateTime day, string how) => day.ToString(how, Plain);
    private static string Count(int n, string what) => $"{n} {what}{(n == 1 ? "" : "s")}";

    /// <summary>"today at 8:00 PM", or with the date for later days.</summary>
    internal static string When(long seconds)
    {
        var at = Clock(seconds);
        int days = (at.Date - DateTime.Today).Days;
        return (days switch { 0 => "today", 1 => "tomorrow", _ => at.ToString("dddd, MMMM d", Plain) }) + " at " + Hour(at);
    }

    private static string Ago(long seconds)
    {
        if (seconds == 0) return "unknown";
        var gone = DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeSeconds(seconds);
        return gone.TotalMinutes < 60 ? $"{Count(Math.Max(1, (int)gone.TotalMinutes), "minute")} ago" : gone.TotalHours < 24 ? $"{Count((int)gone.TotalHours, "hour")} ago" : $"{Count((int)gone.TotalDays, "day")} ago";
    }

    internal static string ClassOf(GuildView.Person m) => ClassOf(m.Class);
    internal static string ClassOf(int id) => Enum.IsDefined((ClassId)id) ? ClassicCharacterData.GetClass((ClassId)id).Name : "";

    /// <summary>Fills a list anew and stays where the player had scrolled to.</summary>
    private static void Refill(ScrollContainer scroll, VBoxContainer list, Action fill)
    {
        int at = scroll.ScrollVertical;
        Clear(list);
        fill();
        scroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, at);
    }

    /// <summary>A field for a text of the guild. News from the server does not disturb what the player is typing.</summary>
    private sealed class Draft(LineEdit line)
    {
        private string _of = "", _was = "";
        internal LineEdit Field => line;
        internal bool Changed => line.Text != _was;

        internal void Load(string of, string text)
        {
            if ((of != _of || !Changed) && line.Text != text) line.Text = text;
            (_of, _was) = (of, text);
        }
    }
}
