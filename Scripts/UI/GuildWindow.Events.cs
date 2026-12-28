using CampCheck.Net;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

// The calendar of the guild. Times are kept as moments, and everyone sees them in the time zone of their own computer.
internal sealed partial class GuildWindow
{
    private static readonly (int Minutes, string Name)[] Lengths =
        [(30, "30 minutes"), (60, "1 hour"), (90, "1½ hours"), (120, "2 hours"), (180, "3 hours"), (240, "4 hours"), (300, "5 hours"), (360, "6 hours"), (480, "8 hours"), (720, "12 hours")];
    private const int CellWide = 131, CellHigh = 106, SideLeft = 1006, SideWide = 706;
    private Label _month = null!, _dayTitle = null!, _eventTitle = null!, _eventFacts = null!, _noEvents = null!;
    private readonly Button[] _cells = new Button[42];
    private Control _day = null!, _event = null!, _editor = null!;
    private VBoxContainer _dayList = null!, _replies = null!;
    private ScrollContainer _repliesScroll = null!;
    private readonly Button[] _answers = new Button[3];
    private Button _newEvent = null!, _editEvent = null!, _dropEvent = null!, _weekly = null!, _saveEvent = null!;
    private Label _editTitle = null!, _editDay = null!;
    private LineEdit _titleField = null!, _placeField = null!;
    private TextEdit _detailsField = null!;
    private OptionButton _hourField = null!, _minuteField = null!, _halfField = null!, _lengthField = null!;
    private DateTime _shownMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1), _chosenDay = DateTime.Today;
    private int _eventId, _editing = -1;
    private bool _repeats;

    internal Button NewEventForTest => _newEvent;
    internal Button EditEventForTest => _editEvent;
    internal Button DropEventForTest => _dropEvent;
    internal Button SaveEventForTest => _saveEvent;
    internal Button AnswerForTest(GuildReply reply) => _answers[(int)reply - 1];
    internal (LineEdit Title, LineEdit Place, TextEdit Details, OptionButton Hour, OptionButton Half) EditorForTest => (_titleField, _placeField, _detailsField, _hourField, _halfField);
    internal bool EditorShownForTest => _editor.Visible;

    private void BuildEvents(Control p)
    {
        Box(p, 48, 0, 940, PageHigh);
        Btn(p, "‹", 62, 12, 60, 52, () => TurnMonth(-1), size: 28);
        _month = Txt(p, "", 130, 12, 420, 52, 30, Gold, true, Center);
        Btn(p, "›", 558, 12, 60, 52, () => TurnMonth(1), size: 28);
        Btn(p, "Today", 636, 12, 120, 52, () => ChooseDay(DateTime.Today), size: 21);
        _newEvent = Btn(p, "New event", 794, 12, 180, 52, () => Edit(null), true, 21);
        for (int i = 0; i < 7; i++) Txt(p, Date(new DateTime(2023, 1, 1).AddDays(i), "ddd"), 60 + i * CellWide, 70, CellWide - 4, 34, 20, Muted, align: Center);
        for (int i = 0; i < 42; i++)
        {
            int at = i;
            _cells[i] = Btn(p, "", 60 + i % 7 * CellWide, 108 + i / 7 * (CellHigh + 7), CellWide - 5, CellHigh, () => ChooseDay(DayOf(at)));
        }

        Box(p, SideLeft, 0, SideWide, PageHigh);
        int x = SideLeft + 24, w = SideWide - 48;
        _day = At(p, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, 0, 0, Wide, PageHigh);
        _dayTitle = Txt(_day, "", x, 12, w, 48, 28, Gold, true);
        _noEvents = Txt(_day, "Nothing is planned for this day.", x, 70, w, 50, 23, Muted);
        Scroll(_day, x, 66, w, 168, out _dayList, 4);
        _event = At(_day, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, 0, 0, Wide, PageHigh);
        Folio.Rule(_event, x, 246, w);
        _eventTitle = Txt(_event, "", x, 256, w, 50, 30, White, true);
        _eventFacts = Txt(_event, "", x, 308, w, 190, 22, Muted, wrap: true);
        _eventFacts.VerticalAlignment = VerticalAlignment.Top;
        for (int i = 0; i < 3; i++)
        {
            var reply = (GuildReply)(i + 1);
            _answers[i] = Btn(_event, "", x + i * (w + 8) / 3, 506, (w - 16) / 3, 54, () => Reply(reply), size: 21);
        }
        _repliesScroll = Scroll(_event, x, 570, w, 142, out _replies, 2);
        _editEvent = Btn(_event, "Change", x, 722, (w - 10) / 2, 56, () => Edit(EventNow()), size: 21);
        _dropEvent = Btn(_event, "Cancel event", x + (w + 10) / 2, 722, (w - 10) / 2, 56, () =>
        {
            if (EventNow() is { } e) AskFirst(Question.CancelEvent, $"Cancel {e.Title}?", e.Weekly ? "It is canceled for every week." : "", "Cancel event", () => Ask(GuildAct.DropEvent, "", b => b.Write(e.Id)));
        }, size: 21);
        BuildEditor(p, x, w);
    }

    private void BuildEditor(Control p, int x, int w)
    {
        _editor = At(p, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, 0, 0, Wide, PageHigh);
        _editTitle = Txt(_editor, "", x, 12, w, 48, 28, Gold, true);
        T Line<T>(string name, int y, T field, int left = 0, int wide = 0) where T : Control
        {
            if (name != "") Txt(_editor, name, x, y, 130, 58, 22, Muted);
            At(_editor, field, x + 134 + left, y, wide == 0 ? w - 134 : wide, 58);
            Field(field, 22);
            return field;
        }
        OptionButton Pick(params string[] names)
        {
            var pick = new OptionButton { FitToLongestItem = false };
            foreach (string name in names) pick.AddItem(name);
            return pick;
        }
        _titleField = Line("Name", 70, new LineEdit { MaxLength = Guild.MostTitle, PlaceholderText = "Such as a raid or a camp" });
        _placeField = Line("Place", 138, new LineEdit { MaxLength = Guild.MostTitle, PlaceholderText = "Where to meet" });
        Txt(_editor, "Day", x, 206, 130, 58, 22, Muted);
        _editDay = Txt(_editor, "", x + 138, 206, w - 138, 58, 23, White);
        Txt(_editor, "Pick it in the calendar", x + 134, 206, w - 146, 58, 19, Muted, align: Right);
        _hourField = Line("Starts", 274, Pick([.. Enumerable.Range(1, 12).Select(h => h.ToString())]), 0, 110);
        _minuteField = Line("", 274, Pick([.. Enumerable.Range(0, 12).Select(m => $"{m * 5:00}")]), 120, 110);
        _halfField = Line("", 274, Pick("AM", "PM"), 240, 110);
        _lengthField = Line("Lasts", 342, Pick([.. Lengths.Select(l => l.Name)]), 0, 230);
        _weekly = Btn(_editor, "", x + 134 + 250, 342, w - 134 - 250, 58, () => { _repeats = !_repeats; ShowEditor(); }, size: 21);
        _detailsField = Line("Details", 410, new TextEdit { WrapMode = TextEdit.LineWrappingMode.Boundary, PlaceholderText = "Levels, what to bring, who leads" });
        _detailsField.Size = new(w - 134, 250);
        _saveEvent = Btn(_editor, "Save", x, 700, (w - 10) / 2, 64, SaveEvent, true);
        Btn(_editor, "Back", x + (w + 10) / 2, 700, (w - 10) / 2, 64, () => { CloseEditor(); Display(); });
        _editor.Hide();
    }

    // ------------------------------------------------------------------------------------------------ calendar

    private DateTime DayOf(int cell) => _shownMonth.AddDays(cell - (int)_shownMonth.DayOfWeek);
    private void TurnMonth(int by) { _shownMonth = _shownMonth.AddMonths(by); Display(); }

    internal void ChooseDay(DateTime day)
    {
        (_chosenDay, _shownMonth) = (day.Date, new DateTime(day.Year, day.Month, 1));
        Display();
    }

    /// <summary>What happens on a day. A weekly event also shows in the weeks to come.</summary>
    private static IEnumerable<GuildView.Event> On(GuildView view, DateTime day)
        => view.Events.Where(e => Clock(e.Start).Date is var first && (first == day || e.Weekly && day > first && (day - first).Days % 7 == 0)).OrderBy(e => Clock(e.Start).TimeOfDay);

    private GuildView.Event? EventNow() => _view?.Events.FirstOrDefault(e => e.Id == _eventId);

    private void ShowEvents(GuildView view)
    {
        _month.Text = Date(_shownMonth, "MMMM yyyy");
        _newEvent.Visible = May(GuildMay.Events | GuildMay.AllEvents);
        for (int i = 0; i < _cells.Length; i++)
        {
            var (day, cell) = (DayOf(i), _cells[i]);
            bool here = day.Month == _shownMonth.Month;
            Clear(cell);
            cell.AddThemeStyleboxOverride("normal", day == _chosenDay ? Highlight() : Style(here ? "14161d" : "0d0e13", day == DateTime.Today ? "806435" : "211e1a", 10));
            Txt(cell, day.Day.ToString(), 10, 2, 60, 32, 20, day == DateTime.Today ? Gold : here ? White : "57534b", bold: day == DateTime.Today);
            var events = On(view, day).ToList();
            for (int n = 0; n < Math.Min(2, events.Count); n++)
            {
                var label = Txt(cell, events[n].Title, 9, 34 + n * 24, CellWide - 22, 24, 17, ColorOf(events[n].ReplyOf(Me())));
                label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            }
            if (events.Count > 2) Txt(cell, $"+{events.Count - 2} more", 9, 81, CellWide - 22, 22, 15, Muted);
        }
        // The chance to change events can be lost while the player types.
        if (_editing > 0 && !MayEdit(view.Events.FirstOrDefault(e => e.Id == _editing)) || _editing == 0 && !_newEvent.Visible) CloseEditor();
        _editor.Visible = _editing >= 0;
        _day.Visible = _editing < 0;
        if (_editing >= 0) ShowEditor(); else ShowDay(view);
    }

    private static string ColorOf(GuildReply reply) => reply switch { GuildReply.Going => Green, GuildReply.Maybe => Gold, GuildReply.No => "625e56", _ => "c3bbab" };
    private bool MayEdit(GuildView.Event? e) => e != null && (May(GuildMay.AllEvents) || May(GuildMay.Events) && e.By == Me());

    private void ShowDay(GuildView view)
    {
        var events = On(view, _chosenDay).ToList();
        _dayTitle.Text = Date(_chosenDay, "dddd, MMMM d");
        _noEvents.Visible = events.Count == 0;
        var chosen = events.FirstOrDefault(e => e.Id == _eventId) ?? events.FirstOrDefault();
        _eventId = chosen?.Id ?? 0;
        Clear(_dayList);
        foreach (var e in events)
        {
            var row = Row(_dayList, 52, () => { _eventId = e.Id; Display(); }, e == chosen);
            Txt(row, Hour(Clock(e.Start)), 16, 0, 120, 52, 21, Muted);
            Txt(row, e.Title, 140, 0, 370, 52, 23, Gold, true);
            Txt(row, $"{e.Replies.Count(a => a.Reply == GuildReply.Going)} going", 510, 0, 126, 52, 20, Muted, align: Right);
        }
        _event.Visible = chosen != null;
        if (chosen == null) return;
        var start = Clock(chosen.Start);
        bool next = start.Date == _chosenDay;
        _eventTitle.Text = chosen.Title;
        _eventFacts.Text = $"{Hour(start)} to {Hour(start.AddMinutes(chosen.Minutes))}{(chosen.Weekly ? $", every {Date(start, "dddd")}" : "")}{(chosen.Place == "" ? "" : "   •   " + chosen.Place)}\nBy {chosen.By}{(chosen.Details == "" ? "" : "\n" + chosen.Details)}"
            + (next ? "" : $"\nAnswers are for the next one, on {Date(start, "MMMM d")}.");
        var mine = chosen.ReplyOf(Me());
        for (int i = 0; i < 3; i++)
        {
            var reply = (GuildReply)(i + 1);
            _answers[i].Text = $"{Word(reply)}   {chosen.Replies.Count(a => a.Reply == reply)}";
            Mark(_answers[i], reply == mine);
        }
        Refill(_repliesScroll, _replies, () =>
        {
            foreach (var group in chosen.Replies.GroupBy(a => a.Reply).OrderBy(g => g.Key))
            {
                var line = Txt(_replies, $"{Word(group.Key)}: {string.Join(", ", group.Select(a => a.Name).Order())}", 0, 0, 0, 0, 21, ColorOf(group.Key), wrap: true);
                line.CustomMinimumSize = new(630, 34);
            }
        });
        _editEvent.Visible = _dropEvent.Visible = MayEdit(chosen);
    }

    private static string Word(GuildReply reply) => reply switch { GuildReply.Going => "Going", GuildReply.Maybe => "Maybe", _ => "Can't come" };

    private void Reply(GuildReply reply)
    {
        if (EventNow() is not { } e) return;
        // The same answer again takes it back.
        var now = e.ReplyOf(Me()) == reply ? GuildReply.None : reply;
        Ask(GuildAct.Reply, "", w => { w.Write(e.Id); w.Write((byte)now); });
    }

    // ------------------------------------------------------------------------------------------------ make and change

    private void Edit(GuildView.Event? e)
    {
        var start = e != null ? Clock(e.Start) : _chosenDay.AddHours(20);
        if (e != null) ChooseDay(start);
        _editing = e?.Id ?? 0;
        (_titleField.Text, _placeField.Text, _detailsField.Text, _repeats) = (e?.Title ?? "", e?.Place ?? "", e?.Details ?? "", e?.Weekly ?? false);
        _hourField.Selected = (start.Hour + 11) % 12;
        _minuteField.Selected = start.Minute / 5;
        _halfField.Selected = start.Hour / 12;
        int minutes = e?.Minutes ?? 120;
        _lengthField.Selected = Math.Max(0, Array.FindLastIndex(Lengths, l => l.Minutes <= minutes));
        Display();
        _titleField.GrabFocus();
    }

    private void CloseEditor()
    {
        _editing = -1;
        _editor.Hide();
    }

    private void ShowEditor()
    {
        _editTitle.Text = _editing == 0 ? "New event" : "Change event";
        _editDay.Text = Date(_chosenDay, "dddd, MMMM d");
        _weekly.Text = _repeats ? "✓  Every week" : "Only once";
        Mark(_weekly, _repeats);
    }

    private void SaveEvent()
    {
        if (_titleField.Text.Trim() == "") { Notice("The event needs a name."); return; }
        int hour = (_hourField.Selected + 1) % 12 + _halfField.Selected * 12, id = _editing, minutes = Lengths[_lengthField.Selected].Minutes;
        var day = _chosenDay.AddHours(hour).AddMinutes(_minuteField.Selected * 5);
        long start = new DateTimeOffset(day).ToUnixTimeSeconds();
        // The server says the same, but then the fields would be gone.
        if (day < DateTime.Now && EventNow()?.Start != start) { Notice("That time has passed already."); return; }
        Ask(GuildAct.Event, _titleField.Text.Trim(), w =>
        {
            w.Write(id); w.Write(_placeField.Text.Trim());
            string details = _detailsField.Text.Trim();
            w.Write(details.Length > Guild.MostDetails ? details[..Guild.MostDetails] : details);
            w.Write(start); w.Write((ushort)minutes); w.Write(_repeats);
        });
        CloseEditor();
        Display();
    }
}
