using CampCheck.Net;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal enum DkpPart { History, Raids, Rules, Bosses }

// The guild's points: what everybody has, where it came from, what each raid gave and who got which item for how much.
internal sealed partial class GuildWindow
{
    private static readonly (string Name, int X, int Wide)[] DkpColumns = [("Name", 14, 196), ("Class", 214, 148), ("DKP", 366, 84), ("Earned", 454, 92), ("Spent", 550, 84), ("30 days", 638, 76), ("90 days", 716, 76)];
    private const int DkpX = 882, DkpWide = 814;
    private DkpView? _points;
    private bool _watchesPoints;
    private string _pointsOf = "", _pointsAsked = "";
    private DkpPart _dkpPart;
    private int _dkpSort = 2, _deed;
    private bool _dkpBack;
    private readonly Button[] _dkpHeads = new Button[DkpColumns.Length], _dkpTabs = new Button[4];
    private readonly Control[] _dkpPages = new Control[4];
    private ScrollContainer _standScroll = null!, _lineScroll = null!, _raidScroll = null!;
    private VBoxContainer _standings = null!, _dkpLines = null!, _raidList = null!;
    private Label _dkpWho = null!, _deedName = null!;
    private Button _award = null!, _adjust = null!, _tracker = null!, _savePrice = null!, _takeBack = null!, _changeTick = null!, _saveRules = null!, _decay = null!, _openPoints = null!, _starts = null!;
    private LineEdit _change = null!, _reason = null!, _price = null!, _seconds = null!, _least = null!, _remind = null!, _percent = null!;
    private Dropdown _scope = null!;
    private DkpRules _rulesWas = new(), _rulesNow = new();

    /// <summary>The description of an item, by its id.</summary>
    internal required Func<string, Card[]> About { get; init; }
    internal required Action<DkpView.Deed?> OpenAwards { get; init; }

    internal DkpView? PointsForTest => _points;
    internal LineEdit ChangeForTest => _change;
    internal LineEdit ReasonForTest => _reason;
    internal Button AdjustForTest => _adjust;
    internal Button TakeBackForTest => _takeBack;
    internal LineEdit PriceForTest => _price;
    internal Button SavePriceForTest => _savePrice;
    internal Button OpenPointsForTest => _openPoints;
    internal Button SaveRulesForTest => _saveRules;
    internal Button TrackerForTest => _tracker;

    private void AskDkp(DkpAct act, string text, Action<BinaryWriter> more) => Ask(GuildAct.Dkp, text, w => { w.Write((byte)act); more(w); });

    private static Control PageOn(Control p) => At(p, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, 0, 0, Wide, PageHigh);

    private void BuildDkp(Control p)
    {
        Box(p, 48, 0, 806, PageHigh);
        for (int i = 0; i < DkpColumns.Length; i++)
        {
            int at = i;
            _dkpHeads[i] = Btn(p, DkpColumns[i].Name, 60 + DkpColumns[i].X - 8, 14, DkpColumns[i].Wide, 40, () => { (_dkpBack, _dkpSort) = (_dkpSort == at && !_dkpBack, at); Display(); }, size: 17);
            _dkpHeads[i].Alignment = HorizontalAlignment.Left;
        }
        _standScroll = Scroll(p, 60, 62, 780, PageHigh - 78, out _standings, 2);

        Box(p, 866, 0, 846, PageHigh);
        for (int i = 0; i < 4; i++)
        {
            var part = (DkpPart)i;
            _dkpTabs[i] = Btn(p, part.ToString(), DkpX + i * 153, 14, 147, 52, () => { _dkpPart = part; Display(); }, size: 21);
            _dkpPages[i] = PageOn(p);
        }
        _award = Btn(p, "Award DKP", DkpX + DkpWide - 190, 14, 190, 52, () => OpenAwards(null), true, 21);

        var h = _dkpPages[0];
        _dkpWho = Txt(h, "", DkpX + 6, 72, DkpWide - 12, 46, 24, Gold, true);
        _lineScroll = Scroll(h, DkpX, 122, DkpWide - BarWide, 574, out _dkpLines, 2);
        _change = At(h, new LineEdit { PlaceholderText = "+ or – DKP", MaxLength = 8 }, DkpX, 716, 160, 62);
        Field(_change, 21);
        _reason = At(h, new LineEdit { PlaceholderText = "What for", MaxLength = Guild.MostNote }, DkpX + 168, 716, 330, 62);
        Field(_reason, 21);
        _reason.TextSubmitted += _ => Adjust();
        _adjust = Btn(h, "Adjust", DkpX + 506, 716, 122, 62, Adjust, true, 21);
        _tracker = Btn(h, "", DkpX + 636, 716, 178, 62, () => AskDkp(DkpAct.Tracker, _pointsOf, _ => { }), size: 19);

        var r = _dkpPages[1];
        _raidScroll = Scroll(r, DkpX, 78, DkpWide - BarWide, 618, out _raidList, 2);
        _deedName = Txt(r, "", DkpX + 6, 716, 340, 62, 21, White, wrap: true);
        _price = At(r, new LineEdit { MaxLength = 7 }, DkpX + 350, 716, 120, 62);
        Field(_price, 21);
        _savePrice = Btn(r, "Save price", DkpX + 478, 716, 160, 62, () => { if (int.TryParse(_price.Text.Trim(), out int price) && price >= 0) { int id = _deed; AskDkp(DkpAct.Price, "", w => { w.Write(id); w.Write(price); }); } }, size: 20);
        _changeTick = Btn(r, "Change", DkpX + 478, 716, 160, 62, () => { if (Deed is { } deed) OpenAwards(deed); }, size: 20);
        _takeBack = Btn(r, "", DkpX + 648, 716, 166, 62, () => { int id = _deed; AskDkp(DkpAct.Void, "", w => w.Write(id)); }, size: 20);

        BuildBosses(_dkpPages[3]);
        var s = _dkpPages[2];
        int y = 92;
        Button Switch(string text, Action flip)
        {
            var b = Btn(s, "", DkpX, y, DkpWide, 54, () => { flip(); ShowRules(); });
            Txt(b, text, 20, 0, 600, 54, 23);
            y += 66;
            return b;
        }
        LineEdit Number(string text, int most, Func<DkpRules, int, DkpRules> set)
        {
            Txt(s, text, DkpX + 20, y, 580, 54, 23);
            var f = At(s, new LineEdit { MaxLength = most }, DkpX + DkpWide - 200, y, 200, 54);
            Field(f, 22);
            f.TextChanged += t => { if (int.TryParse(t.Trim(), out int n)) _rulesNow = set(_rulesNow, n); ShowRules(false); };
            y += 66;
            return f;
        }
        _openPoints = Switch("Members see everybody's DKP", () => _rulesNow = _rulesNow with { Open = !_rulesNow.Open });
        _starts = Switch("Bidding begins as soon as loot drops", () => _rulesNow = _rulesNow with { Starts = !_rulesNow.Starts });
        _seconds = Number("Seconds to bid", 4, (k, n) => k with { Seconds = n });
        _least = Number("Lowest bid", 6, (k, n) => k with { LeastBid = n });
        _remind = Number("Remind of an award after minutes (0 = never)", 3, (k, n) => k with { RemindMinutes = n });
        Txt(s, "Up for bids", DkpX + 20, y, 300, 54, 23);
        _scope = At(s, new Dropdown(), DkpX + DkpWide - 470, y, 470, 54);
        Field(_scope, 20);
        foreach (string text in new[] { "Bosses, magic, Lore, No Drop", "Everything", "Bosses only" }) _scope.AddItem(text);
        _scope.ItemSelected += n => { _rulesNow = _rulesNow with { Scope = (DkpScope)(byte)n }; ShowRules(); };
        y += 78;
        _saveRules = Btn(s, "Save rules", DkpX + DkpWide - 260, y, 260, 60, () => { var rules = _rulesNow.Sound; AskDkp(DkpAct.Rules, "", w => w.WriteAs(rules)); _rulesWas = _rulesNow = rules; ShowRules(); }, true, 22);
        Txt(s, "Take from everybody, in percent", DkpX + 20, 716, 380, 62, 23);
        _percent = At(s, new LineEdit { MaxLength = 3, PlaceholderText = "10" }, DkpX + 420, 716, 120, 62);
        Field(_percent, 22);
        _decay = Btn(s, "Take decay", DkpX + DkpWide - 260, 716, 260, 62, () =>
        {
            if (!int.TryParse(_percent.Text.Trim(), out int percent) || percent is < 1 or > 100) { _percent.GrabFocus(); return; }
            AskFirst(Question.DecayDkp, $"Take {percent}% of everybody's DKP?", "It is one entry in the history, and can be taken back there.", "Take it", () => AskDkp(DkpAct.Decay, "", w => w.Write(percent)));
        }, size: 22);
    }

    /// <summary>The server sends the points only while the page is open.</summary>
    private void WatchDkp()
    {
        bool wants = Visible && _tab == GuildTab.Dkp && _guildName != "" && IsOnline();
        if (wants == _watchesPoints && (!wants || _pointsOf == _pointsAsked)) return;
        (_watchesPoints, _pointsAsked) = (wants, _pointsOf);
        if (IsOnline() && _guildName != "") AskDkp(DkpAct.Watch, _pointsOf, w => w.Write(wants));
    }

    internal void SetDkp(DkpView view)
    {
        _points = view;
        // What was changed on the page for bosses counts at once, and leaves the rest of the rules as they are typed.
        _rulesNow = _rulesNow == _rulesWas ? view.Rules : _rulesNow with { Auto = view.Rules.Auto, PerBoss = view.Rules.PerBoss };
        _rulesWas = view.Rules;
        if (Visible && _tab == GuildTab.Dkp) Display();
    }

    internal void ChoosePoints(string name, DkpPart part = DkpPart.History) { (_pointsOf, _dkpPart) = (name, part); Display(); }
    internal void ChooseDeed(int id) { _deed = id; Display(); }
    private DkpView.Deed? Deed => _points?.Raids.SelectMany(r => r.Deeds).FirstOrDefault(d => d.Id == _deed);

    private void Adjust()
    {
        if (!int.TryParse(_change.Text.Trim().Replace('–', '-'), out int change) || change == 0) { _change.GrabFocus(); return; }
        if (_reason.Text.Trim() is not { Length: > 0 } reason) { _reason.GrabFocus(); return; }
        AskDkp(DkpAct.Adjust, _points!.Who, w => { w.Write(change); w.Write(reason); });
        _change.Clear();
        _reason.Clear();
    }

    private static string Signed(int points) => points > 0 ? $"+{points:N0}" : points < 0 ? $"–{-(long)points:N0}" : "0";

    private void ShowDkp()
    {
        if (_points is not { } view) return;
        for (int i = 0; i < _dkpHeads.Length; i++)
        {
            Mark(_dkpHeads[i], i == _dkpSort);
            _dkpHeads[i].Text = $" {DkpColumns[i].Name}{(i != _dkpSort ? "" : _dkpBack ? " ▴" : " ▾")}";
        }
        var people = _dkpSort switch
        {
            0 => view.People.OrderBy(m => m.Name), 1 => view.People.OrderBy(m => ClassOf(m.Class)), 3 => view.People.OrderByDescending(m => m.Earned), 4 => view.People.OrderByDescending(m => m.Spent),
            5 => view.People.OrderByDescending(m => m.Lately), 6 => view.People.OrderByDescending(m => m.Longer), _ => view.People.OrderByDescending(m => m.Balance),
        };
        var rows = people.ThenBy(m => m.Name).ToList();
        if (_dkpBack) rows.Reverse();
        Refill(_standScroll, _standings, () =>
        {
            foreach (var m in rows)
            {
                var row = Row(_standings, 48, () => ChoosePoints(m.Name), m.Name == view.Who);
                string[] cells = [m.Name + (m.Tracker ? "  ✎" : ""), ClassOf(m.Class), m.Balance.ToString("N0"), m.Earned.ToString("N0"), m.Spent.ToString("N0"), m.Lately + "%", m.Longer + "%"];
                for (int i = 0; i < cells.Length; i++) Txt(row, cells[i], DkpColumns[i].X, 0, DkpColumns[i].Wide - 6, 48, 20, i == 2 ? Gold : i == 0 ? White : Muted, i is 0 or 2);
            }
        });
        for (int i = 0; i < 4; i++) { Mark(_dkpTabs[i], i == (int)_dkpPart); _dkpPages[i].Visible = i == (int)_dkpPart; }
        _award.Visible = view.Keeps;
        if (_dkpPart == DkpPart.History) ShowLines(view);
        else if (_dkpPart == DkpPart.Raids) ShowRaids(view);
        else if (_dkpPart == DkpPart.Bosses) ShowBosses(view);
        else ShowRules();
    }

    private void ShowLines(DkpView view)
    {
        var who = view.People.Find(m => m.Name == view.Who);
        _dkpWho.Text = $"{view.Who}   •   {who?.Balance ?? 0:N0} DKP";
        _change.Visible = _reason.Visible = _adjust.Visible = view.Keeps;
        _tracker.Visible = view.Changes;
        _tracker.Text = who?.Tracker == true ? "End tracker" : "Make tracker";
        _lineScroll.Size = new(_lineScroll.Size.X, view.Keeps || view.Changes ? 574 : 656);
        Refill(_lineScroll, _dkpLines, () =>
        {
            if (view.History.Count == 0) Row(_dkpLines, 50, () => { }).Text = "Nothing earned or spent yet";
            foreach (var e in view.History)
            {
                var row = Row(_dkpLines, 50, () => { _deed = e.Id; _dkpPart = DkpPart.Raids; Display(); });
                string quiet = e.Void ? "625e56" : Muted;
                Txt(row, Date(Clock(e.At), "MMM d, yyyy"), 12, 0, 136, 50, 18, quiet);
                Txt(row, e.Title, 152, 0, 296, 50, 21, e.Void ? quiet : White);
                Txt(row, e.Void ? "taken back" : e.Raid, 452, 0, 160, 50, 18, quiet);
                Txt(row, Signed(e.Change), 612, 0, 88, 50, 21, e.Void ? quiet : e.Change < 0 ? "e07a6a" : Green, align: Right, bold: true);
                Txt(row, e.Balance.ToString("N0"), 704, 0, 88, 50, 21, e.Void ? quiet : Gold, align: Right);
                if (e.Item != "") HoverCard.Attach(row, () => About(e.Item));
            }
        });
    }

    private void ShowRaids(DkpView view)
    {
        Refill(_raidScroll, _raidList, () =>
        {
            if (view.Raids.Count == 0) Row(_raidList, 50, () => { }).Text = "No raid has been awarded yet";
            foreach (var raid in view.Raids)
            {
                var head = new Control { CustomMinimumSize = new(0, 52), MouseFilter = Control.MouseFilterEnum.Ignore };
                _raidList.AddChild(head);
                Txt(head, raid.Name, 12, 6, 420, 44, 24, Gold, true);
                Txt(head, Date(Clock(raid.At), "dddd, MMMM d, yyyy"), 436, 6, 354, 44, 19, Muted, align: Right);
                foreach (var d in raid.Deeds)
                {
                    var row = Row(_raidList, 48, () => ChooseDeed(d.Id), d.Id == _deed);
                    string quiet = d.Void ? "625e56" : Muted;
                    bool item = d.Kind == DkpKind.Item;
                    Txt(row, Hour(Clock(d.At)), 12, 0, 96, 48, 18, quiet);
                    Txt(row, item ? d.Winner : d.Title, 112, 0, 236, 48, 21, d.Void ? quiet : White, item);
                    Txt(row, d.Void ? "taken back" : item ? d.Title + (d.Count > 1 ? $" x{d.Count}" : "") : $"{d.Present} present", 352, 0, 316, 48, 20, item && !d.Void ? "d6cebf" : quiet);
                    Txt(row, d.Amount is not { } amount ? "" : (item ? "–" : "+") + amount.ToString("N0"), 672, 0, 118, 48, 21, d.Void ? quiet : item ? "e07a6a" : Green, align: Right, bold: true);
                    if (item) HoverCard.Attach(row, () => About(d.Item));
                    else if (d.Id == _deed && d.Names.Count > 0)
                    {
                        string names = string.Join(", ", d.Names);
                        int high = 12 + 28 * (1 + names.Length / 74);
                        var line = new Control { CustomMinimumSize = new(0, high), MouseFilter = Control.MouseFilterEnum.Ignore };
                        _raidList.AddChild(line);
                        Txt(line, names, 112, 0, 676, high, 18, Muted, wrap: true);
                    }
                }
            }
        });
        var chosen = view.Keeps ? Deed : null;
        _raidScroll.Size = new(_raidScroll.Size.X, chosen != null ? 618 : 702);
        _deedName.Visible = _takeBack.Visible = chosen != null;
        _price.Visible = _savePrice.Visible = chosen is { Kind: DkpKind.Item };
        _changeTick.Visible = chosen is { Kind: DkpKind.Tick, Void: false };
        if (chosen == null) return;
        _deedName.Text = chosen.Kind == DkpKind.Item ? $"{chosen.Title}, entered by {chosen.By}" : chosen.By == "" ? $"{chosen.Title}, by itself" : $"{chosen.Title}, by {chosen.By}";
        _takeBack.Text = chosen.Void ? "Put back" : "Take back";
        if (_shownDeed != (chosen.Id, chosen.Amount) && !_price.HasFocus()) _price.Text = chosen.Amount?.ToString() ?? "";
        _shownDeed = (chosen.Id, chosen.Amount);
    }

    private (int, int?) _shownDeed;

    /// <param name="fields">Also what is in the fields for numbers, which the player may be typing in.</param>
    private void ShowRules(bool fields = true)
    {
        bool may = _points?.Changes == true;
        foreach (var (button, on) in new[] { (_openPoints, _rulesNow.Open), (_starts, _rulesNow.Starts) })
        {
            button.Alignment = HorizontalAlignment.Right;
            button.Text = (on ? "Yes" : "No") + "     ";
            button.Disabled = !may;
            Mark(button, on);
        }
        foreach (var (field, number) in new[] { (_seconds, _rulesNow.Seconds), (_least, _rulesNow.LeastBid), (_remind, _rulesNow.RemindMinutes) })
        {
            field.Editable = may;
            if (fields && !field.HasFocus()) field.Text = number.ToString();
        }
        _scope.Disabled = !may;
        if (_scope.Selected != (int)_rulesNow.Scope) _scope.Select((int)_rulesNow.Scope);
        _saveRules.Visible = _decay.Visible = _percent.Visible = may;
        foreach (var label in _dkpPages[2].GetChildren().OfType<Label>()) if (label.Position.Y >= 716) label.Visible = may;
        _saveRules.Disabled = _rulesNow == _rulesWas;
    }
}
