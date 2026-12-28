using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// The cast bar with the name of the spell or song over it. It can be dragged anywhere and pulled to any width and height.
/// It shows while the player casts, except for the songs that Melody plays. The interface editor shows it at any time.
/// </summary>
internal partial class CastBar : Control
{
    internal const int Wide = 360, High = 40;
    private const string Sample = "Cast Bar";
    private static readonly Vector2 Smallest = new(100, 25), Largest = new(4000, 160);

    private readonly Label _name;
    private readonly Panel _back;
    private readonly ColorRect _fill;
    private CombatEngine? _engine;
    private Func<bool>? _editing;
    private float _part;

    internal string NameForTest => _name.Text;
    internal float PartForTest => _part;

    internal CastBar()
    {
        Name = "CastBar";
        // Before the interface editor, which hides what the player switched off.
        ProcessPriority = -1;
        _name = Txt(this, "", 0, 0, 10, 10, 18, "ffffff", align: HorizontalAlignment.Center, bold: true);
        _name.AddThemeColorOverride("font_outline_color", Colors.Black);
        _name.AddThemeConstantOverride("outline_size", 5);
        _name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        _back = Box(this, 0, 0, 10, 10, "06080c", Line, 4);
        _back.ClipContents = true;
        _fill = At(_back, new ColorRect { Color = new Color("bd8ad7"), MouseFilter = MouseFilterEnum.Ignore }, 0, 0, 0, 0);
        Resized += Arrange;
        Hide();
    }

    /// <summary>Lets the player move and stretch the bar, and puts it where they left it.</summary>
    internal void EnableHandles() => FloatingPanel.AttachHud(this, "castbar", 1f, stretch: (Smallest, Largest));

    internal void Bind(CombatEngine engine, Func<bool> editing) => (_engine, _editing) = (engine, editing);

    public override void _Process(double delta)
    {
        if (_engine == null) return;
        AbilityDef? cast = _engine.IsSongCasting && _engine.IsMelodyEnabled ? null : _engine.ActiveCast;
        if (cast != null) Set(cast.Name, _engine.CastProgress01);
        else if (_editing?.Invoke() == true) Set(Sample, .6f);
        // A cast that ends does not take the bar out of the player's hand.
        else if (Visible && FloatingPanel.Of(this)?.Held != true) Hide();
    }

    private void Set(string name, float part)
    {
        bool renamed = _name.Text != name;
        _name.Text = name;
        _part = part;
        if (renamed) Arrange();
        else Fill();
        if (!Visible) Show();
    }

    private void Fill()
    {
        var room = (_back.Size - Vector2.One * 2).Max(Vector2.Zero);
        (_fill.Position, _fill.Size) = (Vector2.One, new(room.X * _part, room.Y));
    }

    private void Arrange()
    {
        float label = MathF.Round(Size.Y * .6f);
        (_back.Position, _back.Size) = (new(0, label), new(Size.X, Size.Y - label));
        int font = Math.Clamp((int)(label * .78f), 11, 60);
        float width = _name.GetThemeFont("font").GetStringSize(_name.Text, fontSize: font).X + 6;
        // A long name on a narrow bar gets smaller before it is cut off.
        if (width > Size.X) font = Math.Max(11, (int)(font * Size.X / width));
        _name.AddThemeFontSizeOverride("font_size", font);
        _name.Size = new(Size.X, label);
        _name.Position = new(0, (label - _name.Size.Y) / 2);
        Fill();
    }
}
