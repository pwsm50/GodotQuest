using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Alternate advancement: the share of experience, the points and everything they can buy. docs/reference/alternate-advancement.md</summary>
internal sealed partial class AlternateWindow : CanvasLayer
{
    private static readonly (AaTab Tab, string Name)[] Tabs =
        [(AaTab.General, "General"), (AaTab.Archetype, "Archetype"), (AaTab.Class, "Class"), (AaTab.PowerAdvance, "Planar advance"), (AaTab.PowerAbility, "Planar ability")];

    private readonly CharacterState _actor;
    private readonly Func<bool> _debug;
    private readonly Label _badge, _share, _progress, _name, _info, _why;
    private readonly ColorRect _bar;
    private readonly VBoxContainer _list, _facts;
    private readonly ScrollContainer _scroll;
    private readonly Button _buy;
    private readonly Button[] _tabs;
    private readonly Control _debugRow;
    private AaTab _tab = AaTab.General;
    private int _chosen;
    private string _shown = "";
    private const int BarWidth = 700;

    internal Button BuyForTest => _buy;

    internal AlternateWindow(CharacterState actor, Func<bool> debug)
    {
        (_actor, _debug) = (actor, debug);
        Layer = 24;
        var root = Root(this, "AlternateWindow");
        var p = Window(root, 1420, 1060, "ADVANCEMENT", "Alternate advancement, from level 51", "book", Close, out _badge, out _,
            $"{KeyBindings.Name(GameAction.Advancement)}   ·   Alternate advancement       Abilities to use are in the ability book");
        Txt(p, "Experience for points", 54, 180, 300, 52, 23, Muted);
        Btn(p, "−", 354, 180, 56, 52, () => Share(-1), size: 28);
        _share = Txt(p, "", 414, 180, 100, 52, 25, Gold, align: Center, bold: true);
        Btn(p, "+", 518, 180, 56, 52, () => Share(1), size: 28);
        Box(p, 622, 192, BarWidth + 8, 28, "0a0c12", "302a22", 10);
        _bar = At(p, new ColorRect { Color = new Color("8a6a2c"), MouseFilter = Control.MouseFilterEnum.Ignore }, 626, 196, 0, 20);
        _progress = Txt(p, "", 626, 190, BarWidth, 32, 20, White, align: Center);
        _tabs = Tabs.Select((t, i) => Btn(p, t.Name, 48 + i * 266, 250, 256, 56, () => Open(t.Tab), size: 22)).ToArray();
        Box(p, 48, 322, 660, 642);
        _scroll = Scroll(p, 62, 336, 632, 614, out _list, 4);
        Box(p, 728, 322, 644, 642);
        _name = Txt(p, "", 756, 336, 588, 56, 31, Gold, true);
        _info = Txt(p, "", 756, 398, 588, 112, 23, White, wrap: true);
        Scroll(p, 756, 520, 588, 234, out _facts, 0);
        _why = Txt(p, "", 756, 760, 588, 40, 22, "eb9a80", align: Center);
        _buy = Btn(p, "Buy", 756, 806, 588, 64, Buy, true);
        _debugRow = At(p, new Control(), 756, 888, 588, 60);
        Btn(_debugRow, "Debug: +25 points", 0, 0, 230, 56, () => { _actor.Alternate.Grant(25); Display(); }, size: 20);
        Btn(_debugRow, "Every rank", 240, 0, 164, 56, () => { _actor.Alternate.BuyAll(); Display(); }, size: 20);
        Btn(_debugRow, "Take back", 414, 0, 174, 56, () => { _actor.Alternate.Reset(); Display(); }, size: 20);
        Hide();
    }

    internal void Close() => Hide();
    internal void Toggle()
    {
        if (Visible) { Close(); return; }
        Show();
        Display();
    }

    internal void Open(AaTab tab)
    {
        (_tab, _chosen) = (tab, 0);
        _scroll.ScrollVertical = 0;
        Display();
    }

    internal void Choose(int ability) { _chosen = ability; Display(); }

    public override void _Process(double delta)
    {
        if (Visible && State() != _shown) Display();
    }

    private string State() => $"{_actor.Level} {_actor.Alternate.Unspent} {_actor.Alternate.Xp} {_actor.Alternate.Percent} {_actor.Alternate.Spent} {Expansions.Open} {_debug()}";
    private void Share(int steps) { _actor.Alternate.SetPercent(_actor.Alternate.Percent + steps * AlternateAdvancement.StepPercent); Display(); }
    private void Buy() { _actor.Alternate.Buy(_chosen); Display(); }

    private void Display()
    {
        AlternateAdvancement alternate = _actor.Alternate;
        _shown = State();
        _debugRow.Visible = _debug();
        _badge.Text = $"{alternate.Unspent} to spend   •   {alternate.Spent} spent";
        _share.Text = $"{alternate.Percent}%";
        float part = (float)alternate.Xp / AlternateAdvancement.XpPerPoint;
        _bar.Size = new Vector2(BarWidth * part, 20);
        _progress.Text = !alternate.IsOpen ? $"Needs {Expansions.Names[Expansions.Luclin]}" : _actor.Level < AlternateAdvancement.FirstLevel ? $"From level {AlternateAdvancement.FirstLevel}"
            : alternate.Unspent >= AlternateAdvancement.MostUnspent ? $"{AlternateAdvancement.MostUnspent} points are the most you can keep" : $"{part * 100f:0.0}% of the next point";
        for (int i = 0; i < Tabs.Length; i++)
        {
            Mark(_tabs[i], Tabs[i].Tab == _tab);
            _tabs[i].Disabled = Tabs[i].Tab >= AaTab.PowerAdvance && !Expansions.Has(Expansions.PlanesOfPower);
        }

        int scroll = _scroll.ScrollVertical;
        Clear(_list);
        Clear(_facts);
        var shown = AlternateAbilities.All.Where(a => a.Tab == _tab && AlternateAbilities.IsFor(a, _actor)).ToArray();
        AaDef? chosen = shown.FirstOrDefault(a => a.Id == _chosen) ?? shown.FirstOrDefault();
        foreach (AaDef a in shown)
        {
            int rank = alternate.Rank(a.Id);
            bool ready = alternate.WhyNot(a) == null;
            var row = Row(_list, 56, () => Choose(a.Id), a == chosen);
            Txt(row, a.Name, 18, 0, 420, 56, 24, rank == a.Ranks ? Green : ready ? Gold : rank > 0 ? White : Muted, true);
            Txt(row, $"{rank} / {a.Ranks}", 440, 0, 84, 56, 22, rank > 0 ? White : Muted, align: Right);
            Txt(row, rank == a.Ranks ? "✓" : a.CostOf(rank + 1).ToString(), 530, 0, 68, 56, 22, ready ? Gold : Muted, align: Right);
        }
        _scroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, scroll);
        _name.Text = chosen?.Name ?? "Nothing here";
        _info.Text = chosen?.Info ?? "";
        _why.Text = "";
        _buy.Disabled = true;
        _buy.Text = "Buy";
        if (chosen == null) return;
        _chosen = chosen.Id;
        int have = alternate.Rank(chosen.Id), next = have + 1;
        void Fact(string name, string value)
        {
            var line = new Control { CustomMinimumSize = new Vector2(0, 38) };
            _facts.AddChild(line);
            Txt(line, name, 0, 0, 260, 38, 22, Muted);
            Txt(line, value, 250, 0, 326, 38, 22, White, align: Right);
        }
        Fact("Rank", $"{have} of {chosen.Ranks}");
        if (next <= chosen.Ranks)
        {
            Fact("Next rank costs", $"{chosen.CostOf(next)} point{(chosen.CostOf(next) == 1 ? "" : "s")}");
            Fact("Level", chosen.LevelOf(next).ToString());
        }
        if (AlternateAbilities.Get(chosen.Needs) is { } first) Fact("Needs", first.Ranks == 1 ? first.Name : $"{first.Name} {chosen.NeedsRank}");
        if (chosen.IsUsed) Fact("Use again after", Wait(AlternateAbilities.WaitOf(chosen, _actor)));
        string? why = alternate.WhyNot(chosen);
        _why.Text = next > chosen.Ranks ? "" : why ?? "";
        _buy.Disabled = why != null;
        _buy.Text = next > chosen.Ranks ? "Complete" : chosen.Ranks == 1 ? "Buy" : $"Buy rank {next}";
    }

    private static string Wait(float seconds) => seconds < 60f ? $"{seconds:0} seconds" : seconds < 3600f ? $"{seconds / 60f:0.#} minutes" : $"{seconds / 3600f:0.#} hours";
}
