using static CampCheck.UI.Folio;
using static CampCheck.UI.MenuStyles;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The panels of character select: characters on the left, the chosen one's name on the right, and Enter World below.
/// The character stands in the world behind them. Drags and the wheel turn and move the camera there.
/// </summary>
internal sealed partial class CharacterSelectPage : ScenePage
{
    private const int RowHeight = 124, RowWidth = 690, ShadeWidth = 1400;
    private readonly IReadOnlyList<CharacterSave> _saves;
    private readonly List<(Button Row, Control Mark, Label Name)> _rows = new();
    private readonly Control _left = new(), _right = new(), _bottom = new();
    private readonly Label _name, _details, _zone, _status, _hint;
    private readonly ScrollContainer _scroll;
    private readonly Button _enter;
    private Tween? _tween;

    internal event Action<int>? Selected;
    internal event Action? EnterPressed;
    internal int Index { get; private set; } = -1;

    internal CharacterSelectPage(IReadOnlyList<CharacterSave> saves, Action create, Action quit, Action online, Action files, Action expansions, Action delete, Action password, string? server)
    {
        Name = "CharacterSelect";
        _saves = saves;
        MouseFilter = MouseFilterEnum.Stop;
        var shade = ListShade(this);
        Shade(this, Side.Bottom, .80f, 560);
        foreach (var part in new[] { _left, _right, _bottom })
        {
            part.MouseFilter = MouseFilterEnum.Ignore;
            AddChild(part);
        }

        Txt(_left, "EverQuest", Margin, 64, 900, 112, 78, Gold, true, space: 4);
        Txt(_left, (server ?? "This computer").ToUpperInvariant(), Margin + 4, 176, RowWidth - 250, 40, 22, "c9a662", bold: true, space: 6).ClipText = true;
        if (server != null)
        {
            var change = Plain(_left, "Change Password", Margin + RowWidth - 240, 170, 240, 50, password, 21);
            change.Name = "ChangePassword";
            change.Alignment = HorizontalAlignment.Right;
        }
        _scroll = Scroll(_left, Margin - 24, 262, RowWidth + 24, 100, out var list, 8);
        foreach (var save in saves)
        {
            int index = _rows.Count;
            var row = Row(list, () => Select(index));
            row.Name = $"Character{index}";
            var mark = Glow(row, RowWidth, RowHeight);
            var draft = save.Draft;
            var name = Txt(row, draft.Name, 32, 14, 440, 56, 38, White, true);
            Outline(Txt(row, $"Level {save.Level}", 470, 18, 190, 50, 25, "e8cf97", align: Right));
            Outline(Txt(row, $"{ClassicCharacterData.GetRace(draft.Race).Name} {ClassicCharacterData.GetClass(draft.Class).Name}", 32, 70, 330, 38, 23, "d6cdbc"));
            Outline(Txt(row, ZoneName(save), 362, 70, 298, 38, 22, "d6cdbc", align: Right));
            _rows.Add((row, mark, name));
        }
        Txt(Row(list, create), "+   Create a new character", 32, 0, 600, 84, 27, "c3bbab").GetParent<Button>().CustomMinimumSize = new(0, 84);

        _zone = Txt(_right, "", -1500, -330, 1500, 44, 25, "d9b468", align: Right, bold: true, space: 6);
        _name = Txt(_right, "", -1500, -292, 1500, 150, 112, White, true, Right);
        _details = Txt(_right, "", -1500, -142, 1500, 50, 31, "cfc6b5", align: Right);
        foreach (var label in new[] { _zone, _name, _details }) Outline(label);

        var remove = Plain(_right, "Delete Character", -240, -88, 264, 54, delete, 22);
        remove.Name = "DeleteCharacter";
        remove.AddThemeColorOverride("font_color", new Color("a79e8f"));

        _enter = Main(_bottom, "Enter World", -250, -214, 500, 100, Enter);
        _enter.Name = "EnterWorld";
        _hint = Txt(_bottom, "Drag to look around   ·   Scroll to zoom", -500, -96, 1000, 40, 21, "a79e8f", align: Center);
        _status = Txt(_bottom, "", -900, -274, 1800, 46, 25, "e8cf97", align: Center);
        Outline(_hint);
        Outline(_status);
        var leave = Plain(_left, "Quit", Margin - 24, 0, 170, 64, quit, 25);
        leave.Alignment = HorizontalAlignment.Left;
        var other = Plain(_left, "Change Server", Margin + 160, 0, 260, 64, online, 25);
        other.Name = "Online";
        other.Alignment = HorizontalAlignment.Left;
        var folder = Plain(_left, "Game Files", Margin + 430, 0, 220, 64, files, 25);
        folder.Name = "GameFiles";
        folder.Alignment = HorizontalAlignment.Left;
        var unlocks = Plain(_left, "World Settings", Margin + 640, 0, 220, 64, expansions, 25);
        unlocks.Name = "Expansions";
        unlocks.Alignment = HorizontalAlignment.Left;
        Resized += Arrange;
        void Arrange()
        {
            float scale = PanelScale, height = Size.Y / scale;
            foreach (var part in new[] { _left, _right, _bottom }) part.Scale = Vector2.One * scale;
            shade.OffsetRight = ShadeWidth * scale;
            _right.Position = new Vector2(Size.X - Margin * scale, Size.Y);
            _bottom.Position = new Vector2(Size.X / 2, Size.Y);
            float room = height - 262 - 170, all = saves.Count * (RowHeight + 8) + 84;
            _scroll.Size = new Vector2(RowWidth + 24, Math.Min(room, all));
            leave.Position = new Vector2(Margin + 2, height - 118);
            other.Position = new Vector2(Margin + 160, height - 118);
            folder.Position = new Vector2(Margin + 430, height - 118);
            unlocks.Position = new Vector2(Margin + 640, height - 118);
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
        => ZoneNames.Of(save.Zone.Length > 0 ? save.Zone : StartLocationResolver.Get(save.Draft).ZoneCode);

    private static Button Row(VBoxContainer list, Action press)
    {
        var row = Plain(list, "", 0, 0, RowWidth, RowHeight, press);
        row.CustomMinimumSize = new Vector2(RowWidth, RowHeight);
        return row;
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
