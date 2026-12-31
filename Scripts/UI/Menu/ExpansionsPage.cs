using static CampCheck.UI.Folio;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The settings of the world: a checkbox for every expansion, how fast health and mana come back, how much experience everything gives, and how long the dead take to come back. The player sets them for the private
/// world of this computer. On a server it shows what the host has chosen.
/// </summary>
internal sealed partial class ExpansionsPage : Control
{
    private const int W = 1040, H = 1176, RowHeight = 92;
    /// <summary>A click goes on to the next of these.</summary>
    private static readonly int[] Rates = [100, 150, 200, 300, 500, 1000, 2000, 5000, 10000];
    private static readonly int[] ExperienceSteps = [25, 50, 75, .. Rates];
    private static readonly int[] RespawnSteps = [10, 25, 50, 75, 100, 150, 200, 300, 500];
    private readonly List<Button> _boxes = [];
    private readonly List<Label> _rates = [];

    internal event Action? Closed;
    private readonly Action<int, int>? _change;

    /// <param name="server">The name of the server the player is on, or null for the private world.</param>
    /// <param name="change">Sends a change to the server. Null for whoever may only look.</param>
    internal ExpansionsPage(string? server, Action<int, int>? change = null)
    {
        _change = change;
        bool fixedByHost = server != null && change == null;
        Name = "ExpansionsPage";
        MouseFilter = MouseFilterEnum.Stop;
        var dim = new ColorRect { Color = new Color(.012f, .016f, .026f, .72f), MouseFilter = MouseFilterEnum.Ignore };
        AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var box = Box(this, 0, 0, W, H, "101219", "433a2c", 16);
        Corners(box, W, H);
        Txt(box, "World Settings", 60, 36, 900, 72, 48, Gold, true);
        Rule(box, 60, 116, W - 120);
        if (server != null) Txt(box, fixedByHost ? $"The host of {server} decides these settings." : $"These settings count for everybody on {server}.", 60, 132, W - 120, 40, 22, "d8d0c0");
        for (int i = 0; i < Expansions.Names.Length; i++)
        {
            int expansion = i;
            var row = Btn(box, "", 60, 190 + i * RowHeight, W - 120, RowHeight - 10, () => Choose(expansion));
            row.Name = $"Expansion{i}";
            row.Disabled = fixedByHost || i == Expansions.Classic;
            Txt(row, Expansions.Names[i], 90, 8, 800, 40, 27, White, bold: true);
            Txt(row, i == Expansions.Classic ? "Always open" : Expansions.Brings[i], 90, 44, 820, 32, 20, Muted);
            var tick = Box(row, 26, 22, 38, 38, "07080c", "c9a662", 6);
            tick.MouseFilter = MouseFilterEnum.Ignore;
            Txt(tick, "✓", 0, 0, 38, 36, 27, Gold, bold: true, align: Center).Name = "Tick";
            _boxes.Add(row);
        }
        Txt(box, "Respawn time, raid bosses not included", 60, 950, W - 120, 36, 22, "d8d0c0");
        Txt(box, "Experience from kills and quests", 60, 838, W - 120, 36, 22, "d8d0c0");
        Txt(box, "Health and mana regeneration", 60, 658, W - 120, 36, 22, "d8d0c0");
        for (int i = 0; i < RecoveryRates.Names.Length; i++)
        {
            int which = i;
            var (x, y) = i < RecoveryRates.ExperienceIndex ? (i % 2, 700 + i / 2 * 68) : i == RecoveryRates.ExperienceIndex ? (0, 880) : (i - RecoveryRates.RespawnIndex, 992);
            var row = Btn(box, "", 60 + x * 465, y, 455, 60, () => Hasten(which));
            row.Name = $"Recovery{i}";
            row.Disabled = fixedByHost;
            Txt(row, RecoveryRates.Names[i], 24, 0, 320, 58, 22, White);
            var rate = Txt(row, "", 341, 0, 90, 58, 25, Gold, bold: true, align: Right);
            rate.Name = "Rate";
            _rates.Add(rate);
        }
        Btn(box, "Done", W - 250, H - 106, 190, 68, () => Closed?.Invoke(), true, 26).Name = "Done";
        void Arrange()
        {
            box.Scale = Vector2.One * Math.Min(.85f * TitleArt.Scale(Size), Math.Min((Size.X - 40) / W, (Size.Y - 40) / H));
            box.Position = (Size - box.Size * box.Scale) / 2;
        }
        Resized += Arrange;
        Show(Expansions.Open);
        Expansions.Changed += Follow;
        RecoveryRates.Changed += ShowRates;
        TreeExited += () => { Expansions.Changed -= Follow; RecoveryRates.Changed -= ShowRates; };
        ShowRates();
    }

    public override void _Ready() => SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

    private void Follow() => Show(Expansions.Open);

    /// <summary>Checking one opens those before it too, and unchecking closes the later ones too.</summary>
    private void Choose(int expansion)
    {
        int open = Expansions.Has(expansion) ? expansion - 1 : expansion;
        if (_change != null) { _change(0, open); return; }
        Expansions.Private = open;
        Expansions.Set(open);
    }

    private void Hasten(int which)
    {
        int now = RecoveryRates.Current.At(which);
        int[] steps = which == RecoveryRates.ExperienceIndex ? ExperienceSteps : which >= RecoveryRates.RespawnIndex ? RespawnSteps : Rates;
        var rates = RecoveryRates.Current.With(which, steps.FirstOrDefault(r => r > now, steps[0]));
        if (_change != null) { _change(1 + which, rates.At(which)); return; }
        RecoveryRates.Private = rates;
        RecoveryRates.Set(rates);
    }

    private void ShowRates()
    {
        for (int i = 0; i < _rates.Count; i++) _rates[i].Text = RecoveryRates.Current.At(i) + "%";
    }

    private void Show(int open)
    {
        for (int i = 0; i < _boxes.Count; i++) _boxes[i].FindChild("Tick", true, false)?.Set("visible", i <= open);
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Keycode: Key.Escape }) return;
        GetViewport().SetInputAsHandled();
        Closed?.Invoke();
    }
}
