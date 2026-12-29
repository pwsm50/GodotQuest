using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The looks of the bars, in the order of the settings.</summary>
public enum GaugeLook { Glass, Gold, Liquid, Stone, Slim, Plain }

/// <summary>What a bar shows, which decides its colors.</summary>
internal enum GaugeKind { Health, Mana, Stamina, Experience, Points, Cast, Breath, Progress, Song, FadingSong }

/// <summary>
/// The one bar of the whole interface: health, mana, casts, experience, loading and so on, drawn by Shaders/bar.gdshader in
/// the look that the player chose. It writes its own texts, because the slim look puts them beside the bar.
/// </summary>
internal partial class Gauge : Control
{
    internal const GaugeLook DefaultLook = GaugeLook.Gold;
    internal const float TrailWaits = .4f, TrailDrains = .6f, LowPart = .25f;
    private const float Beside = 14, Narrowest = 90; // The slim look keeps its texts on a bar that would get shorter than this.

    private static GaugeLook _look = DefaultLook;
    /// <summary>The look of all bars. A change shows at once.</summary>
    internal static GaugeLook Look
    {
        get => _look;
        set
        {
            if (_look == value) return;
            _look = value;
            LookChanged?.Invoke();
        }
    }
    internal static event Action? LookChanged;
    /// <summary>Whether the look has a frame of its own, so that a window around it needs none.</summary>
    internal static bool Framed => Look is not (GaugeLook.Glass or GaugeLook.Plain);

    private static readonly Lazy<Shader> Paint = new(() => GD.Load<Shader>("res://Shaders/bar.gdshader"));
    private readonly ShaderMaterial _paint;
    private GaugeKind _kind;
    private readonly GaugeLook? _own;
    private readonly int _fontSize;
    private Label? _left, _middle, _right;
    private (float Left, float Right)? _columns;
    private double _value, _max = 1;
    private float _part, _trailFrom, _trail, _debt, _since;
    private bool _fresh = true;
    private Rect2 _track;

    /// <param name="fontSize">Size of the texts. Zero follows the height of the bar.</param>
    /// <param name="look">Always this look, for samples.</param>
    internal Gauge(GaugeKind kind, int fontSize = 0, GaugeLook? look = null)
    {
        (_kind, _fontSize, _own) = (kind, fontSize, look);
        MouseFilter = MouseFilterEnum.Ignore;
        Material = _paint = new ShaderMaterial { Shader = Paint.Value };
        Resized += Arrange;
        Dress();
        SetProcess(false);
    }

    private GaugeLook Mine => _own ?? Look;
    internal GaugeLook LookForTest => Mine;
    internal float TrailForTest => _trail;
    internal Rect2 TrackForTest => _track;
    internal float Part => _part;

    internal GaugeKind Kind
    {
        get => _kind;
        set { if (_kind != value) { _kind = value; Dress(); } }
    }

    internal double MaxValue
    {
        get => _max;
        // Another maximum is another creature or level, not a loss.
        set { if (_max != value) { _max = value; _fresh = true; Refill(); } }
    }

    internal double Value
    {
        get => _value;
        set { if (_value != value || _fresh) { _value = value; Refill(); _fresh = false; } }
    }

    /// <summary>The red stretch behind the fill, as a part of the whole bar.</summary>
    internal float Debt
    {
        set { if (_debt != value) { _debt = value; _paint.SetShaderParameter("debt", value); } }
    }

    /// <summary>The next value is not a loss: the bar shows somebody else now.</summary>
    internal void Forget()
    {
        _fresh = true;
        EndTrail();
    }

    private void Refill()
    {
        float part = _max > 0 ? (float)Math.Clamp(_value / _max, 0, 1) : 0, before = _part;
        _part = part;
        _paint.SetShaderParameter("part", part);
        _paint.SetShaderParameter("low", _kind == GaugeKind.Health && part is > 0 and < LowPart);
        if (_kind != GaugeKind.Health || _fresh || part >= _trail) { EndTrail(); return; }
        if (part >= before) return;
        // A new blow holds what is still pale, and the wait starts again.
        _trailFrom = _trail;
        _since = 0;
        SetProcess(true);
    }

    private void EndTrail()
    {
        _trail = _trailFrom = _part;
        _paint.SetShaderParameter("trail", _trail);
        SetProcess(false);
    }

    public override void _Process(double delta)
    {
        _since += (float)delta;
        float left = 1 - Math.Clamp((_since - TrailWaits) / TrailDrains, 0, 1);
        if (left <= 0) { EndTrail(); return; }
        _trail = _part + (_trailFrom - _part) * left * left;
        _paint.SetShaderParameter("trail", _trail);
    }

    /// <summary>Writes on the bar. The middle one is only for a bar that has room.</summary>
    internal void Write(string left = "", string middle = "", string right = "")
    {
        bool changed = Put(ref _left, left, HorizontalAlignment.Left);
        changed |= Put(ref _middle, middle, HorizontalAlignment.Center);
        changed |= Put(ref _right, right, HorizontalAlignment.Right);
        if (changed) Arrange();
    }

    private bool Put(ref Label? label, string text, HorizontalAlignment align)
    {
        if ((label?.Text ?? "") == text) return false;
        if (label == null)
        {
            label = Skin.Colored(Txt(this, "", 0, 0, 10, 10, 16, "ffffff", align: align, bold: true));
            label.ClipText = false;
            label.AddThemeColorOverride("font_outline_color", new Color("04050ad9"));
            label.AddThemeConstantOverride("outline_size", 5);
        }
        label.Text = text;
        return true;
    }

    internal string TextForTest => $"{_left?.Text} | {_middle?.Text} | {_right?.Text}";

    /// <summary>
    /// The widest texts that will stand here. The slim look leaves this room, so that bars in one window line up and keep
    /// their length while the numbers change.
    /// </summary>
    internal void Reserve(string left, string right)
    {
        int size = FontSize();
        var columns = (Wide(left, size), Wide(right, size));
        if (_columns == columns) return;
        _columns = columns;
        Arrange();
    }

    private static float Wide(string text, int size) => text == "" ? 0 : Typeface(false, true, 0).GetStringSize(text, fontSize: size).X + Beside;
    private int FontSize() => _fontSize > 0 ? _fontSize : Math.Clamp((int)(Size.Y * .7f), 10, 30);

    private void Arrange()
    {
        var (size, look) = (FontSize(), Mine);
        float high = Size.Y, wide = Size.X;
        (float left, float right) = (Wide(_left?.Text ?? "", size), Wide(_right?.Text ?? "", size));
        bool texts = high >= 13;
        _track = new(0, 0, wide, high);
        if (look == GaugeLook.Slim && high >= 9)
        {
            float track = MathF.Max(6, MathF.Round(high * .5f));
            float a = texts ? Math.Max(left, _columns?.Left ?? 0) : 0, b = texts ? Math.Max(right, _columns?.Right ?? 0) : 0;
            bool beside = wide - a - b >= Narrowest;
            if (!beside && a > 0 && wide - b >= Narrowest) (a, beside) = (0, true);
            _track = beside ? new(a, (high - track) / 2, wide - a - b, track) : new(0, (high - track) / 2, wide, track);
            if (beside && a == 0) left = 0;
        }
        bool outside = _track.Size.X < wide;
        // Texts keep clear of gems and stone ends.
        float edge = outside ? 0 : look switch { GaugeLook.Gold => Math.Min(high, 34) * .7f, GaugeLook.Stone => Math.Min(high, 34) * .45f + 6, _ => 8 };
        float inner = Math.Max(0, wide - 2 * edge);
        void Set(Label? label, bool shown, Rect2 room)
        {
            if (label == null) return;
            label.Visible = shown && label.Text != "";
            label.AddThemeFontSizeOverride("font_size", size);
            label.Size = room.Size;
            // A label is never lower than its font, so it is put in the middle by its own height.
            label.Position = new(room.Position.X, room.Position.Y + (room.Size.Y - label.Size.Y) / 2);
        }
        // On a small bar the number gets smaller first, and then stays longest.
        if (texts && !outside && right > inner && right > 0)
        {
            size = Math.Max(10, (int)(size * Math.Max(0, inner - Beside) / (right - Beside)));
            (left, right) = (Wide(_left?.Text ?? "", size), Wide(_right?.Text ?? "", size));
        }
        bool number = texts && (outside || right <= inner), name = number && left > 0 && (outside || left + right <= inner);
        Rect2 all = new(edge, 0, inner, high);
        Set(_right, number, all);
        Set(_left, name || texts && left > 0 && right == 0, all);
        float middle = Wide(_middle?.Text ?? "", size);
        Set(_middle, texts && (outside ? middle <= _track.Size.X : middle / 2 + Math.Max(left, right) <= inner / 2),
            outside ? new(_track.Position.X, 0, _track.Size.X, high) : all);
        _paint.SetShaderParameter("at", _track.Position);
        _paint.SetShaderParameter("size", _track.Size);
        QueueRedraw();
    }

    private void Dress()
    {
        Tint(_paint, _kind, Mine);
        Arrange();
    }

    /// <summary>Gives a material of either bar shader its look and colors.</summary>
    /// <param name="lift">Brightens the fill, for bars of a few pixels.</param>
    internal static void Tint(ShaderMaterial paint, GaugeKind kind, GaugeLook look, float lift = 0)
    {
        var (hi, mid, lo, flat) = kind switch
        {
            GaugeKind.Health => ("ff8f7d", "c8332f", "6d1115", "b84544"),
            GaugeKind.Mana => ("8fd0ff", "2f78cf", "123a78", "427ebf"),
            GaugeKind.Stamina => ("ffe08a", "c8912c", "6b430f", "b88b3c"),
            GaugeKind.Experience => ("a5f0a8", "35995a", "12512e", "3f8f55"),
            GaugeKind.Points => ("ffdc8f", "a97c26", "583809", "8a6a2c"),
            GaugeKind.Cast => ("ecc8ff", "a262d0", "532679", "bd8ad7"),
            GaugeKind.Breath => ("c5f3ff", "4aa9d8", "165a80", "5aa9e6"),
            GaugeKind.FadingSong => ("ffb0a4", "e0584c", "7a2018", "e0584c"),
            _ => ("fff0b8", "d3ac5c", "74501a", "d3ac5c")
        };
        paint.SetShaderParameter("look", (int)look);
        paint.SetShaderParameter("hi", new Color(hi));
        paint.SetShaderParameter("mid", new Color(mid).Lerp(new Color(hi), lift));
        paint.SetShaderParameter("lo", new Color(lo).Lerp(new Color(hi), lift));
        paint.SetShaderParameter("flat_fill", new Color(flat).Lerp(new Color(hi), lift));
    }

    // Windows are built off the main thread, but enter the tree on it.
    public override void _EnterTree()
    {
        LookChanged += Dress;
        Dress();
    }

    public override void _ExitTree() => LookChanged -= Dress;

    // Wider than the bar, for gems and shadows.
    public override void _Draw() => DrawRect(_track.Grow(Math.Min(_track.Size.Y, 34) * .5f + 3), Colors.White);
}
