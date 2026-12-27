using static CampCheck.UI.Folio;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The panels of character select: characters on the left, the chosen one's name on the right, and Enter World below.
/// The character stands in the world behind them. Drags and the wheel turn and move the camera there.
/// </summary>
internal sealed partial class CharacterSelectPage : Control
{
    private const int RowHeight = 124, RowWidth = 690, Side = 96;
    private readonly IReadOnlyList<CharacterSave> _saves;
    private readonly List<(Button Row, Control Mark, Label Name)> _rows = new();
    private readonly Control _left = new(), _right = new(), _bottom = new();
    private readonly Label _name, _details, _zone, _status, _hint;
    private readonly ScrollContainer _scroll;
    private readonly Button _enter;
    private bool _dragging;
    private Tween? _tween;

    internal event Action<int>? Selected;
    internal event Action? EnterPressed;
    internal event Action<Vector2>? Dragged;
    internal event Action<float>? Zoomed;
    internal int Index { get; private set; } = -1;

    internal CharacterSelectPage(IReadOnlyList<CharacterSave> saves, Action create, Action quit)
    {
        Name = "CharacterSelect";
        _saves = saves;
        MouseFilter = MouseFilterEnum.Stop;
        Fade(LayoutPreset.LeftWide, new Vector2(0, 0), new Vector2(1, 0), .88f, 1250, 0);
        Fade(LayoutPreset.BottomWide, new Vector2(0, 1), new Vector2(0, 0), .80f, 0, 560);
        foreach (var part in new[] { _left, _right, _bottom })
        {
            part.MouseFilter = MouseFilterEnum.Ignore;
            AddChild(part);
        }

        Txt(_left, "EverQuest", Side, 64, 900, 112, 78, Gold, true, space: 4);
        Txt(_left, "CHOOSE YOUR CHARACTER", Side + 4, 176, 700, 40, 22, "c9a662", bold: true, space: 6);
        _scroll = Scroll(_left, Side - 24, 262, RowWidth + 24, 100, out var list, 8);
        foreach (var save in saves)
        {
            int index = _rows.Count;
            var row = Plain(list, () => Select(index));
            row.Name = $"Character{index}";
            var mark = At(row, new TextureRect
            {
                Texture = Ramp(new Color(.90f, .70f, .33f, .30f), new Vector2(0, 0), new Vector2(1, 0)),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = MouseFilterEnum.Ignore,
            }, 0, 0, RowWidth, RowHeight);
            At(mark, new ColorRect { Color = new Color(Gold), MouseFilter = MouseFilterEnum.Ignore }, 0, 0, 5, RowHeight);
            var draft = save.Draft;
            var name = Txt(row, draft.Name, 32, 14, 440, 56, 38, White, true);
            Txt(row, $"Level {save.Level}", 470, 18, 190, 50, 25, "d9bd82", align: Right);
            Txt(row, $"{ClassicCharacterData.GetRace(draft.Race).Name} {ClassicCharacterData.GetClass(draft.Class).Name}", 32, 70, 330, 38, 23, "bdb4a4");
            Txt(row, ZoneName(save), 362, 70, 298, 38, 21, "968d7e", align: Right);
            _rows.Add((row, mark, name));
        }
        Txt(Plain(list, create), "+   Create a new character", 32, 0, 600, 84, 27, "c3bbab").GetParent<Button>().CustomMinimumSize = new(0, 84);

        _zone = Txt(_right, "", -1500, -330, 1500, 44, 25, "d9b468", align: Right, bold: true, space: 6);
        _name = Txt(_right, "", -1500, -292, 1500, 150, 112, White, true, Right);
        _details = Txt(_right, "", -1500, -142, 1500, 50, 31, "cfc6b5", align: Right);
        foreach (var label in new[] { _zone, _name, _details }) Outline(label);

        _enter = Btn(_bottom, "Enter World", -250, -214, 500, 100, Enter, true, 34);
        _enter.Name = "EnterWorld";
        _enter.AddThemeFontOverride("font", CourtTheme.Serif());
        foreach (var (state, fill, edge) in new[] { ("normal", "2a2114e6", "b98f48"), ("hover", "4a3719f2", Gold), ("pressed", "6b4f22f2", Gold) })
            _enter.AddThemeStyleboxOverride(state, Style(fill, edge, 6));
        _hint = Txt(_bottom, "Drag to look around   ·   Scroll to zoom", -500, -96, 1000, 40, 21, "a79e8f", align: Center);
        _status = Txt(_bottom, "", -900, -274, 1800, 46, 25, "e8cf97", align: Center);
        Outline(_hint);
        Outline(_status);
        var leave = Btn(_left, "Quit", Side - 24, 0, 170, 64, quit, size: 25);
        foreach (string state in new[] { "normal", "hover", "pressed" }) leave.AddThemeStyleboxOverride(state, Style("00000000", "00000000"));
        leave.Alignment = HorizontalAlignment.Left;
        leave.AddThemeStyleboxOverride("normal", Style("00000000", "00000000"));
        Resized += Arrange;
        void Arrange()
        {
            // The canvas grows taller than the 1440 it was drawn for on 16:9 screens.
            float scale = Mathf.Clamp(Size.Y / 1440f, .5f, 1.35f), height = Size.Y / scale;
            foreach (var part in new[] { _left, _right, _bottom }) part.Scale = Vector2.One * scale;
            _right.Position = new Vector2(Size.X - Side * scale, Size.Y);
            _bottom.Position = new Vector2(Size.X / 2, Size.Y);
            float room = height - 262 - 170, all = saves.Count * (RowHeight + 8) + 84;
            _scroll.Size = new Vector2(RowWidth + 24, Math.Min(room, all));
            leave.Position = new Vector2(Side + 2, height - 118);
        }
        _ready = Arrange;
        Select(0);
    }

    private readonly Action _ready;
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _ready();
    }

    private static string ZoneName(CharacterSave save)
        => ZoneNames.Of(save.Zone.Length > 0 ? save.Zone : StartLocationResolver.Get(save.Draft.Race, save.Draft.Class).ZoneCode);

    private static void Outline(Label label)
    {
        label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, .75f));
        label.AddThemeConstantOverride("shadow_outline_size", 10);
        label.AddThemeConstantOverride("shadow_offset_x", 0);
        label.AddThemeConstantOverride("shadow_offset_y", 2);
    }

    private static Button Plain(VBoxContainer list, Action press)
    {
        var row = Btn(list, "", 0, 0, RowWidth, RowHeight, press);
        row.CustomMinimumSize = new Vector2(RowWidth, RowHeight);
        row.AddThemeStyleboxOverride("normal", Style("00000000", "00000000", 0, 0));
        row.AddThemeStyleboxOverride("hover", Style("ffffff12", "00000000", 0, 0));
        row.AddThemeStyleboxOverride("pressed", Style("ffffff1c", "00000000", 0, 0));
        return row;
    }

    private static GradientTexture2D Ramp(Color color, Vector2 from, Vector2 to) => new()
    {
        Width = 128, Height = 128, FillFrom = from, FillTo = to,
        // The middle stop makes the end of the shade invisible.
        Gradient = new Gradient { Offsets = [0f, .45f, 1f], Colors = [color, color with { A = color.A * .42f }, color with { A = 0f }] },
    };

    private void Fade(LayoutPreset side, Vector2 from, Vector2 to, float strength, int width, int height)
    {
        var shade = new TextureRect
        {
            Texture = Ramp(new Color(.012f, .016f, .026f, strength), from, to), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = MouseFilterEnum.Ignore,
        };
        AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(side);
        if (width > 0) shade.OffsetRight = width;
        if (height > 0) shade.OffsetTop = -height;
    }

    internal void Select(int index)
    {
        if (index == Index || index < 0 || index >= _saves.Count) return;
        Index = index;
        var save = _saves[index];
        for (int i = 0; i < _rows.Count; i++)
        {
            _rows[i].Mark.Visible = i == index;
            _rows[i].Name.AddThemeColorOverride("font_color", new Color(i == index ? Gold : White));
        }
        _name.Text = save.Draft.Name;
        _zone.Text = ZoneName(save).ToUpperInvariant();
        _details.Text = $"Level {save.Level} {ClassicCharacterData.GetRace(save.Draft.Race).Name} {ClassicCharacterData.GetClass(save.Draft.Class).Name}";
        if (IsInsideTree())
        {
            _scroll.EnsureControlVisible(_rows[index].Row);
            foreach (var label in new[] { _name, _zone, _details })
            {
                label.Modulate = Colors.Transparent;
                CreateTween().TweenProperty(label, "modulate:a", 1f, .45);
            }
        }
        Selected?.Invoke(index);
    }

    /// <summary>A line above the button, for a zone that has to be prepared or did not load.</summary>
    internal void Report(string text) => _status.Text = text;

    private void Enter()
    {
        if (_enter.Disabled) return;
        _enter.Disabled = true;
        EnterPressed?.Invoke();
    }

    /// <summary>The panels slide in from their edges, or back out.</summary>
    internal void Slide(bool shown, double seconds)
    {
        MouseFilter = shown ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore;
        if (!shown) foreach (var (row, _, _) in _rows) row.Disabled = true;
        _tween?.Kill();
        _tween = CreateTween().SetParallel();
        if (shown) Modulate = Colors.Transparent;
        _tween.TweenProperty(this, "modulate:a", shown ? 1f : 0f, seconds);
        var home = _left.Position with { X = 0f };
        if (shown) _left.Position = home with { X = -60f };
        _tween.TweenProperty(_left, "position:x", shown ? 0f : -60f, seconds)
            .SetTrans(Tween.TransitionType.Cubic).SetEase(shown ? Tween.EaseType.Out : Tween.EaseType.In);
    }

    public override void _GuiInput(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseButton { ButtonIndex: MouseButton.Left or MouseButton.Right } button:
                _dragging = button.Pressed;
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp }: Zoomed?.Invoke(1 / 1.12f); break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown }: Zoomed?.Invoke(1.12f); break;
            case InputEventMouseMotion motion when _dragging: Dragged?.Invoke(motion.Relative); break;
            default: return;
        }
        AcceptEvent();
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (!IsVisibleInTree() || _enter.Disabled || @event is not InputEventKey { Pressed: true } key) return;
        switch (key.Keycode)
        {
            case Key.Up: Select(Index - 1); break;
            case Key.Down: Select(Index + 1); break;
            case Key.Enter or Key.KpEnter when !key.Echo: Enter(); break;
            default: return;
        }
        GetViewport().SetInputAsHandled();
    }
}
