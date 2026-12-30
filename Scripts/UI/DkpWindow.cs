using CampCheck.Net;
using CampCheck.World;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// Gives points to a raid: one part for the zone or the time, and one for each boss, each with its own amount and its own list of who
/// gets it. Everybody in the raid is ticked at first. docs/reference/dkp.md
/// </summary>
internal sealed partial class DkpWindow : CanvasLayer
{
    private const int Wide = 1240, High = 980, Top = 184, ListWide = 380, X = 460, RightWide = 732;
    private readonly Label _badge, _sub, _word, _count;
    private readonly VBoxContainer _parts, _people;
    private readonly ScrollContainer _peopleScroll;
    private readonly LineEdit _title, _amount;
    private readonly Button _give;
    private DkpSheet? _sheet;
    /// <summary>An award from the guild window that is being changed.</summary>
    private DkpView.Deed? _editing;
    private (int Kill, int Entry) _chosen;
    /// <summary>What the player has changed in each part and not sent yet.</summary>
    private readonly Dictionary<(int, int), Draft> _drafts = [];
    private double _wordFor, _pause;
    /// <summary>Bosses for which the window came up by itself, until somebody has given the points for them.</summary>
    private readonly List<int> _popped = [];

    private sealed class Draft
    {
        internal string? Title, Amount;
        internal readonly Dictionary<string, bool> Ticks = [];
    }

    internal required Action<DkpAct, string, Action<BinaryWriter>> Ask { get; init; }
    internal DkpSheet? SheetForTest => _sheet;
    internal LineEdit AmountForTest => _amount;
    internal Button GiveForTest => _give;

    internal DkpWindow()
    {
        Layer = 25;
        var root = Root(this, "DkpWindow");
        var p = Window(root, Wide, High, "AWARD DKP", "", "flag", Close, out _badge, out _sub);
        Scroll(p, 48, Top, ListWide, High - Top - 48, out _parts, 6);
        _title = At(p, new LineEdit { MaxLength = Guild.MostTitle, PlaceholderText = "What it is for" }, X, Top, 500, 62);
        Field(_title);
        _title.TextChanged += t => { Mine.Title = t; ShowGive(); };
        _amount = At(p, new LineEdit { MaxLength = 7, PlaceholderText = "0" }, X + 510, Top, 140, 62);
        Field(_amount, 26);
        _amount.TextChanged += t => { Mine.Amount = t; ShowGive(); };
        _amount.TextSubmitted += _ => Give();
        Txt(p, "each", X + 658, Top, 80, 62, 18, Muted);
        Btn(p, "Everybody", X, Top + 76, 160, 48, () => TickAll(true), size: 20);
        Btn(p, "Nobody", X + 170, Top + 76, 160, 48, () => TickAll(false), size: 20);
        _count = Txt(p, "", X + 350, Top + 76, RightWide - 350, 48, 21, Muted, align: Right);
        _peopleScroll = Scroll(p, X, Top + 136, RightWide - BarWide, High - Top - 136 - 176, out _people, 2);
        _word = Txt(p, "", X, High - 166, RightWide, 40, 20, White, align: Center);
        _give = Btn(p, "", X, High - 118, RightWide, 70, Give, true, 25);
        Hide();
    }

    private Draft Mine => _drafts.TryGetValue(_chosen, out var draft) ? draft : _drafts[_chosen] = new();

    /// <param name="edit">An award to change, or null to give a new one.</param>
    internal void Open(DkpView.Deed? edit)
    {
        _editing = edit;
        _word.Text = "";
        _chosen = edit == null ? (0, 0) : (0, edit.Id);
        if (edit != null) _drafts.Remove(_chosen);
        Show();
        Display();
        Ask(DkpAct.Sheet, "", w => w.Write(true));
    }

    internal void Close()
    {
        _popped.Clear();
        if (!Visible) return;
        foreach (var field in new[] { _title, _amount }) field.ReleaseFocus();
        Hide();
        Ask(DkpAct.Sheet, "", w => w.Write(false));
    }

    internal void Set(DkpSheet sheet)
    {
        _sheet = sheet;
        if (!Visible) return;
        // Somebody has given the points, here or in another game. The next boss that waits comes up, or nothing is left to do.
        bool waited = _popped.Contains(_chosen.Kill);
        _popped.RemoveAll(k => sheet.Parts.Exists(p => p.Kill == k && p.Entry != 0));
        if (waited && !_popped.Contains(_chosen.Kill))
        {
            _drafts.Remove((_chosen.Kill, 0));
            if (_popped.Count == 0) { Close(); return; }
            _chosen = (_popped[0], 0);
        }
        else if (!waited && _editing == null && _popped.Find(k => sheet.Parts.Exists(p => p.Kill == k)) is not 0 and int next) _chosen = (next, 0);
        Display();
    }

    /// <summary>A boss has died, and its points wait for a word from this player.</summary>
    internal void Pop(int kill)
    {
        if (!Visible) Open(null);
        _popped.Add(kill);
        if (_sheet?.Parts.Exists(p => p.Kill == kill) == true) Set(_sheet);
    }

    internal void Notice(string text) => (_word.Text, _wordFor) = (text, 8);

    public override void _Process(double delta)
    {
        if (_wordFor > 0 && (_wordFor -= delta) <= 0) _word.Text = "";
        if (_pause > 0 && (_pause -= delta) <= 0) ShowGive();
    }

    private List<DkpSheet.Part> Parts()
    {
        var all = _sheet?.Parts.ToList() ?? [];
        if (_editing is not { } deed) return all;
        var here = all.Count > 0 ? all[0].People : [];
        var got = deed.Names.Select(n => here.Find(h => h.Name == n) is { } known ? known with { Raids = true } : new DkpSheet.Person(n, -1, "", true, true));
        all.Insert(0, new(0, deed.Id, deed.Title, deed.Place, deed.At, deed.Amount ?? 0, [.. got, .. here.Where(h => !deed.Names.Contains(h.Name)).Select(h => h with { Raids = false })]));
        return all;
    }

    private DkpSheet.Part? Chosen => Parts().Find(p => (p.Kill, p.Entry) == _chosen);
    private static bool MayGet(DkpSheet.Part part, DkpSheet.Person who) => who.Member || part.Entry != 0 && who.Raids;
    private bool Ticked(DkpSheet.Part part, DkpSheet.Person who) => MayGet(part, who) && (_drafts.GetValueOrDefault(_chosen)?.Ticks.TryGetValue(who.Name, out bool on) == true ? on : who.Raids);
    private List<string> Names(DkpSheet.Part part) => part.People.Where(w => Ticked(part, w)).Select(w => w.Name).ToList();
    internal IReadOnlyList<string> TickedForTest => Chosen is { } part ? Names(part) : [];

    internal void Choose(int kill, int entry)
    {
        _chosen = (kill, entry);
        Display();
    }

    internal void Tick(string name)
    {
        if (Chosen is not { } part || part.People.Find(w => w.Name == name) is not { } who || !MayGet(part, who)) return;
        Mine.Ticks[name] = !Ticked(part, who);
        ShowPeople(part);
    }

    private void TickAll(bool on)
    {
        if (Chosen is not { } part) return;
        // "Everybody" means the raid. Those who are not in it are ticked one by one.
        foreach (var who in part.People) Mine.Ticks[who.Name] = on && who.Raids;
        ShowPeople(part);
    }

    private void Display()
    {
        var parts = Parts();
        // The award has just been given or taken back, so its part has another number.
        if (parts.Count > 0 && !parts.Exists(p => (p.Kill, p.Entry) == _chosen))
        {
            var next = parts.Find(p => p.Kill != 0 && p.Kill == _chosen.Kill) ?? parts[0];
            _drafts.Remove(_chosen);
            _chosen = (next.Kill, next.Entry);
        }
        _badge.Text = _sheet == null ? "" : _sheet.Raid == "" ? "You are not in a raid" : $"{parts.Find(p => p is { Kill: 0, Entry: 0 })?.People.Count(w => w.Raids) ?? 0} in the raid";
        _sub.Text = _sheet?.Raid ?? "";
        Clear(_parts);
        foreach (var part in parts)
        {
            var key = (part.Kill, part.Entry);
            var row = Row(_parts, 78, () => Choose(key.Kill, key.Entry), key == _chosen);
            Txt(row, part.Title, 18, 6, ListWide - 34, 38, 23, White, true);
            Txt(row, part.Entry != 0 ? $"Given: {part.Amount:N0} DKP" : part.Kill == 0 ? "Zone, start or time" : $"{GuildWindow.Clock(part.At):h:mm tt}   •   not given yet", 18, 42, ListWide - 34, 28, 18, part.Entry != 0 ? Green : Muted);
        }
        if (Chosen is not { } now) { Clear(_people); return; }
        var draft = _drafts.GetValueOrDefault(_chosen);
        void Load(LineEdit field, string text) { if (!field.HasFocus() && field.Text != text) field.Text = text; }
        Load(_title, draft?.Title ?? now.Title);
        Load(_amount, draft?.Amount ?? (now.Amount > 0 ? now.Amount.ToString() : ""));
        ShowPeople(now);
    }

    private void ShowPeople(DkpSheet.Part part)
    {
        int at = _peopleScroll.ScrollVertical;
        Clear(_people);
        bool others = false;
        foreach (var who in part.People)
        {
            if (!who.Raids && !others)
            {
                others = true;
                var line = new Control { CustomMinimumSize = new(0, 46), MouseFilter = Control.MouseFilterEnum.Ignore };
                _people.AddChild(line);
                Txt(line, part.Entry != 0 ? "Did not get it" : part.Kill == 0 ? "Not in the raid" : "Did not take part", 14, 6, 500, 40, 20, Muted);
            }
            bool may = MayGet(part, who), on = Ticked(part, who);
            var row = Row(_people, 50, () => Tick(who.Name));
            row.Name = "Person" + who.Name;
            row.Disabled = !may;
            Txt(row, on ? "✓" : "–", 12, 0, 44, 50, 25, on ? Green : "625e56", align: Center, bold: true);
            Txt(row, who.Name, 66, 0, 250, 50, 23, on ? White : Muted, true);
            Txt(row, GuildWindow.ClassOf(who.Class), 322, 0, 160, 50, 20, Muted);
            Txt(row, may ? who.Where == "" ? "Offline" : ZoneNames.Of(who.Where) : "Not in the guild", 486, 0, 220, 50, 20, Muted, align: Right);
        }
        _peopleScroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, at);
        ShowGive();
    }

    private void ShowGive()
    {
        if (Chosen is not { } part) { _give.Disabled = true; return; }
        int count = Names(part).Count;
        bool sound = int.TryParse(_amount.Text.Trim(), out int amount) && amount > 0;
        _count.Text = $"{count} ticked";
        _give.Text = part.Entry != 0 ? "Save changes" : sound ? $"Award {amount:N0} DKP to {count}" : "Award DKP";
        _give.Disabled = count == 0 || !sound || _title.Text.Trim() == "" || _pause > 0;
    }

    private void Give()
    {
        if (_give.Disabled || Chosen is not { } part || !int.TryParse(_amount.Text.Trim(), out int amount)) return;
        var names = Names(part);
        int id = part.Entry != 0 ? part.Entry : part.Kill;
        // The second half of a double-click must not give it twice.
        _pause = 1.5;
        _title.ReleaseFocus();
        _amount.ReleaseFocus();
        Ask(part.Entry != 0 ? DkpAct.EditTick : DkpAct.Award, _title.Text.Trim(), w =>
        {
            w.Write(id); w.Write(amount); w.Write((ushort)names.Count);
            foreach (string name in names) w.Write(name);
        });
        _drafts.Remove(_chosen);
        if (part.Entry != 0 && _editing?.Id == part.Entry) Close();
        else ShowPeople(part);
    }
}
