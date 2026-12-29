using Godot;

namespace CampCheck.UI;

/// <summary>One theme in the settings: a small window that is drawn as that theme draws it. A click chooses it.</summary>
internal sealed partial class ThemeSample : Control
{
    internal static readonly Vector2 Wanted = new(382, 178);
    private readonly Skin? _skin;
    private bool _over, _chosen, _ready;
    internal UiTheme Shown { get; }
    internal event Action? Chosen;

    internal bool IsChosen { get => _chosen; set { if (_chosen != value) { _chosen = value; QueueRedraw(); } } }

    public ThemeSample() : this(UiTheme.EverQuest) { }

    internal ThemeSample(UiTheme theme)
    {
        Shown = theme;
        _skin = Skin.All.FirstOrDefault(s => s.Id == theme);
        Skin.Alone(this);
        CustomMinimumSize = Wanted;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        MouseEntered += () => { _over = true; QueueRedraw(); };
        MouseExited += () => { _over = false; QueueRedraw(); };
        GuiInput += input =>
        {
            if (input is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left }) return;
            AcceptEvent();
            Chosen?.Invoke();
        };
    }

    /// <summary>Reads its files. One sample each frame, so that the page opens without a pause.</summary>
    internal void Load()
    {
        if (_ready) return;
        _ready = true;
        QueueRedraw();
    }

    internal bool Loaded => _ready;

    public override void _Draw()
    {
        if (!_ready) return;
        var rid = GetCanvasItem();
        var frame = new Rect2(24, 22, Size.X - 48, Size.Y - 44);
        if (_chosen || _over)
        {
            var mark = Folio.Style(_chosen ? "d9b56a2e" : "ffffff10", _chosen ? "f6d68b" : "ffffff30", 8, _chosen ? 3 : 1);
            DrawStyleBox(mark, new Rect2(Vector2.Zero, Size));
        }
        if (_skin == null) DrawStyleBox(Folio.Style("101219", "77603a", 14), frame);
        else DrawFrame(rid, frame);
        string name = _skin?.Name ?? "EverQuest";
        var (title, text) = (_skin?.Typeface(true, true, 0) ?? Folio.Typeface(true, true, 0), _skin?.Typeface(false, false, 0) ?? Folio.Typeface(false, false, 0));
        var ink = _skin?.Tones;
        Vector2 at = frame.Position + new Vector2(28, 38);
        int size = 25;
        while (size > 14 && title.GetStringSize(name, fontSize: size).X > frame.Size.X - 56) size--;
        DrawString(title, at, name, HorizontalAlignment.Left, -1, size, new Color(ink?.Title ?? Folio.Gold));
        DrawString(text, at + new Vector2(0, 26), "Strength", HorizontalAlignment.Left, -1, 17, new Color(ink?.Muted ?? Folio.Muted));
        DrawString(text, at + new Vector2(text.GetStringSize("Strength", fontSize: 17).X + 12, 26), "+15", HorizontalAlignment.Left, -1, 17, new Color(ink?.Good ?? Folio.Green));
        for (int i = 0; i < 3; i++)
        {
            var slot = new Rect2(at.X + i * 46, at.Y + 40, 40, 40);
            if (_skin == null) DrawStyleBox(Folio.Style("14151b", i == 0 ? "806435" : "302b25", 8), slot);
            else SkinBox.Slot(_skin, rid, slot, i == 0);
        }
        var bold = _skin?.Typeface(false, true, 0) ?? Folio.Typeface(false, true, 0);
        var button = new Rect2(frame.End.X - 28 - 118, at.Y + 42, 118, 36);
        if (_skin == null) DrawStyleBox(Folio.Style("30291f", "806435", 10), button);
        else SkinBox.Button(_skin, rid, button, true, false, false);
        string word = _chosen ? "In use" : "Use";
        float wide = bold.GetStringSize(word, fontSize: 18).X;
        DrawString(bold, new Vector2(button.GetCenter().X - wide / 2, button.GetCenter().Y + 6), word, HorizontalAlignment.Left, -1, 18, new Color(_skin?.ChosenInk ?? Folio.Gold));
    }

    private void DrawFrame(Rid rid, Rect2 frame) => SkinBox.Frame(_skin!, rid, frame, false);
}
