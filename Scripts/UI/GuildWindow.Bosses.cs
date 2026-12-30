using CampCheck.Game.Content;
using CampCheck.Net;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

// Which bosses earn points, zone by zone, how many, and whether they go out by themselves. Every change here counts at once.
internal sealed partial class GuildWindow
{
    private Button _auto = null!, _allBosses = null!, _noBosses = null!;
    private LineEdit _perBoss = null!;
    private Dropdown _bossZone = null!;
    private ScrollContainer _bossScroll = null!;
    private VBoxContainer _bosses = null!;
    private List<string> _bossZones = [];
    private string _bossPlace = "";
    private bool _bossesWait;
    private readonly Dictionary<string, LineEdit> _bossAmounts = [];

    internal Button AutoForTest => _auto;
    internal LineEdit PerBossForTest => _perBoss;
    internal Button NoBossesForTest => _noBosses;
    internal Button AllBossesForTest => _allBosses;
    internal IReadOnlyList<string> BossZonesForTest => _bossZones;
    internal LineEdit? BossAmountForTest(string name) => _bossAmounts.GetValueOrDefault(name);
    internal Button? BossForTest(string name) => _bosses.GetNodeOrNull<Button>(RowName(name));

    private static string RowName(string boss) => "Boss" + string.Concat(boss.Where(char.IsLetterOrDigit));

    private void BuildBosses(Control p)
    {
        _auto = Btn(p, "", DkpX, 84, DkpWide, 54, () => SetBossRules(_rulesWas with { Auto = !_rulesWas.Auto }));
        Txt(_auto, "Award boss kills automatically", 20, 0, 600, 54, 23);
        _auto.Alignment = HorizontalAlignment.Right;
        Txt(p, "DKP for every boss without its own amount", DkpX + 20, 150, 580, 54, 23);
        _perBoss = At(p, new LineEdit { MaxLength = 7 }, DkpX + DkpWide - 200, 150, 200, 54);
        Field(_perBoss, 22);
        void Keep() { if (int.TryParse(_perBoss.Text.Trim() is { Length: > 0 } typed ? typed : "0", out int n) && n >= 0 && n != _rulesWas.PerBoss) SetBossRules(_rulesWas with { PerBoss = n }); }
        _perBoss.TextSubmitted += _ => _perBoss.ReleaseFocus();
        _perBoss.FocusExited += Keep;
        _bossZone = At(p, new Dropdown(), DkpX, 222, 490, 54);
        Field(_bossZone, 21);
        _bossZone.ItemSelected += n => { LetGo(); _bossPlace = _bossZones[(int)n]; Display(); };
        _allBosses = Btn(p, "All count", DkpX + 502, 222, 152, 54, () => { LetGo(); SetBosses(BossBook.In(_bossPlace), true); }, size: 20);
        _noBosses = Btn(p, "None count", DkpX + 662, 222, 152, 54, () => { LetGo(); SetBosses(BossBook.In(_bossPlace), false); }, size: 20);
        _bossScroll = Scroll(p, DkpX, 290, DkpWide - BarWide, PageHigh - 290 - 18, out _bosses, 2);
    }

    /// <summary>What the player has typed on the page for the other rules stays there.</summary>
    private void SetBossRules(DkpRules rules)
    {
        rules = rules.Sound;
        AskDkp(DkpAct.Rules, "", w => w.WriteAs(rules));
        _rulesNow = _rulesNow with { Auto = rules.Auto, PerBoss = rules.PerBoss };
        _rulesWas = rules;
        if (_points is { } view) ShowBosses(view);
    }

    /// <summary>What is typed in one of the fields counts, before the click does anything else.</summary>
    private void LetGo() { foreach (var field in _bossAmounts.Values.Append(_perBoss).Where(f => IsInstanceValid(f) && f.HasFocus()).ToList()) field.ReleaseFocus(); }

    /// <param name="amount">What each is worth, 0 for as much as the others, or -1 to leave that as it is.</param>
    private void SetBosses(IReadOnlyCollection<string> names, bool count, int amount = -1)
        => AskDkp(DkpAct.Boss, _bossPlace, w =>
        {
            w.Write(count); w.Write(amount); w.Write((ushort)names.Count);
            foreach (string name in names) w.Write(name);
        });

    internal void ChooseBossZone(string zone) { _bossPlace = zone; ChoosePoints(_pointsOf, DkpPart.Bosses); }

    private void ShowBosses(DkpView view)
    {
        bool may = view.Changes;
        _auto.Text = (_rulesWas.Auto ? "Yes" : "No") + "     ";
        Mark(_auto, _rulesWas.Auto);
        _auto.Disabled = _allBosses.Disabled = _noBosses.Disabled = !may;
        _perBoss.Editable = may;
        if (!_perBoss.HasFocus()) _perBoss.Text = _rulesWas.PerBoss > 0 ? _rulesWas.PerBoss.ToString() : "";
        _bossesWait = !BossBook.IsReady;
        if (_bossesWait) return;
        var zones = BossBook.Zones;
        if (!zones.SequenceEqual(_bossZones))
        {
            _bossZones = zones;
            _bossZone.Clear();
            foreach (string zone in zones) _bossZone.AddItem(ZoneNames.Of(zone));
        }
        if (!zones.Contains(_bossPlace)) _bossPlace = zones.Contains(MobCatalog.Here) ? MobCatalog.Here : zones.FirstOrDefault("");
        int at = zones.IndexOf(_bossPlace);
        if (_bossZone.Selected != at) _bossZone.Select(at);
        // News must not take away what the player types.
        if (_bossAmounts.Values.Any(f => IsInstanceValid(f) && f.HasFocus())) return;
        Refill(_bossScroll, _bosses, () =>
        {
            _bossAmounts.Clear();
            foreach (string name in BossBook.In(_bossPlace)) BossRow(name, view.Bosses.GetValueOrDefault(DkpBoss.KeyOf(_bossPlace, name)) ?? new(), may);
        });
    }

    private void BossRow(string name, DkpBoss boss, bool may)
    {
        var row = Row(_bosses, 58, () => { LetGo(); SetBosses([name], boss.Skips); });
        row.Name = RowName(name);
        row.Disabled = !may;
        Txt(row, boss.Skips ? "–" : "✓", 12, 0, 44, 58, 25, boss.Skips ? "625e56" : Green, align: Center, bold: true);
        Txt(row, name, 66, 0, 510, 58, 23, boss.Skips ? Muted : White, true);
        var field = At(row, new LineEdit { MaxLength = 7, Editable = may && !boss.Skips, Text = boss.Amount > 0 ? boss.Amount.ToString() : "", PlaceholderText = _rulesWas.PerBoss > 0 ? _rulesWas.PerBoss.ToString() : "DKP" }, 612, 3, 164, 52);
        Field(field, 21);
        _bossAmounts[name] = field;
        void Keep()
        {
            if (!field.IsInsideTree() || !int.TryParse(field.Text.Trim() is { Length: > 0 } typed ? typed : "0", out int amount) || amount < 0 || amount == boss.Amount) return;
            SetBosses([name], true, amount);
        }
        field.TextSubmitted += _ => field.ReleaseFocus();
        field.FocusExited += Keep;
    }

    /// <summary>The list of bosses has been read meanwhile.</summary>
    private void WaitForBosses()
    {
        if (_bossesWait && Visible && BossBook.IsReady && _points is { } view) ShowBosses(view);
    }
}
