using System;
using System.Collections.Generic;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The conversation window: the NPC's name, what they said, and the responses underneath. It is as tall as its
/// content. What does not fit on the screen scrolls. Visibility follows ContentRuntime.InDialog.
/// </summary>
public partial class DialogOverlay : CanvasLayer
{
    private const float Width = 1200f, SideMargin = 28f, TopMargin = 14f, BottomMargin = 20f, Gap = 14f;
    /// <summary>The most of the screen's height the window takes.</summary>
    private const float MostHeight = 0.7f;
    /// <summary>With many responses, this much of a long text stays in view.</summary>
    private const float LeastText = 150f;

    private readonly ContentRuntime _runtime;
    private readonly List<string> _optionTexts = new();

    private Control _root = null!;
    private Control _band = null!;
    private ScrollContainer _textScroll = null!, _optionsScroll = null!;
    private VBoxContainer _optionsList = null!;
    private Label _npcNameLabel = null!;
    private Label _npcTextLabel = null!;
    private Label _messageLabel = null!;
    private Button _leaveButton = null!;
    private double _messageRemaining;

    public DialogOverlay(ContentRuntime runtime)
    {
        _runtime = runtime ?? throw new ArgumentNullException(nameof(runtime));
        Name = "DialogOverlay";
        Layer = 15;
        BuildUi();
        _runtime.DialogChanged += Refresh;
        _runtime.Message += OnMessage;
        Refresh();
        SetProcess(true);
        SetProcessUnhandledInput(true);
    }

    public bool IsShowing => _runtime.InDialog;
    public string NpcName => _runtime.DialogNpc?.Name ?? "";
    public string NpcText => _runtime.DialogText;
    public int OptionCount => _runtime.DialogOptions.Count;
    public IReadOnlyList<string> OptionTexts => _optionTexts;
    /// <summary>True when the responses start below the NPC's text.</summary>
    public bool OptionsAreBelowText => _optionsScroll.Position.Y >= _textScroll.Position.Y + _textScroll.Size.Y;
    /// <summary>How much of the content is out of view and has to be scrolled to.</summary>
    internal (float Text, float Options) HiddenHeight => (TextHeight - _textScroll.Size.Y, OptionsHeight - _optionsScroll.Size.Y);

    private void BuildUi()
    {
        _root = new Control
        {
            Name = "DialogOverlayRoot",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Visible = false,
        };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        _band = Folio.At(_root, new Control { Name = "DialogBand" }, 0, 0, (int)Width, 200);
        var glass = new Panel { MouseFilter = Control.MouseFilterEnum.Ignore };
        glass.AddThemeStyleboxOverride("panel", MenuStyles.Glass());
        _band.AddChild(glass);
        glass.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        MenuStyles.Shine(_band, 110);
        _ = new FloatingPanel(_root, _band, "dialog", .68f, new(.5f, .76f));

        _npcNameLabel = UiKit.Label("", 30, new Color(Folio.Gold), true);
        _npcNameLabel.AddThemeFontOverride("font", CourtTheme.Serif());
        _npcNameLabel.Name = "DialogNpcName";
        _band.AddChild(_npcNameLabel);

        _textScroll = Folio.Scroll(_band, 0, 0, 100, 100, out var text);
        Widen(text);
        _textScroll.MouseFilter = text.MouseFilter = Control.MouseFilterEnum.Pass;
        _npcTextLabel = UiKit.Label("", 25, UiKit.Text, true);
        _npcTextLabel.Name = "DialogNpcLine";
        _npcTextLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _npcTextLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        text.AddChild(_npcTextLabel);

        _messageLabel = UiKit.Label("", 19, UiKit.Gold, true);
        _messageLabel.Name = "DialogMessage";
        _messageLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _messageLabel.Visible = false;
        _band.AddChild(_messageLabel);

        _optionsScroll = Folio.Scroll(_band, 0, 0, 100, 100, out _optionsList);
        Widen(_optionsList);
        _optionsScroll.MouseFilter = _optionsList.MouseFilter = Control.MouseFilterEnum.Pass;
        _optionsList.Name = "DialogOptionButtons";

        foreach (var bar in new[] { _textScroll.GetVScrollBar(), _optionsScroll.GetVScrollBar() })
        {
            bar.CustomMinimumSize = new Vector2(10, 0);
            bar.AddThemeStyleboxOverride("grabber", Folio.Style("806435", "806435", 5));
        }

        _leaveButton = MakeOptionButton("Farewell", -1, "Close the conversation.");
        _leaveButton.Visible = false;
        _leaveButton.Pressed += OnLeavePressed;
        _optionsList.AddChild(_leaveButton);
    }

    /// <summary>The scroll bar stands in the margin, so the content is equally wide with and without one.</summary>
    private const float Inner = Width - 2 * SideMargin, ScrollBarRoom = 18f;
    private static void Widen(Control list) => (list.CustomMinimumSize, list.SizeFlagsHorizontal) = (new Vector2(Inner, 0), Control.SizeFlags.ShrinkBegin);
    private float TextHeight => HeightOf(_npcTextLabel, Inner);
    private float OptionsHeight
    {
        get
        {
            var shown = _optionsList.GetChildren().OfType<Button>().Where(b => b.Visible).ToList();
            return shown.Sum(b => HeightOf(b, Inner)) + Math.Max(0, shown.Count - 1) * _optionsList.GetThemeConstant("separation");
        }
    }

    /// <summary>The height of wrapped text at a width.</summary>
    private static float HeightOf(Control control, float width)
    {
        if (!Mathf.IsEqualApprox(control.Size.X, width)) control.Size = new Vector2(width, control.Size.Y);
        // The combined size is only brought up to date at the end of the frame.
        return MathF.Max(control.GetMinimumSize().Y, control.CustomMinimumSize.Y);
    }

    /// <summary>Stacks the name, text and responses and makes the window as tall as they are.</summary>
    private void Fit()
    {
        float name = _npcNameLabel.GetCombinedMinimumSize().Y, message = _messageLabel.Visible ? HeightOf(_messageLabel, Inner) + Gap / 2 : 0f;
        float text = TextHeight, options = OptionsHeight, frame = TopMargin + name + 6f + message + Gap + BottomMargin;
        float room = MathF.Max(200f, _root.Size.Y * MostHeight / MathF.Max(.01f, _band.Scale.Y) - frame);
        if (text + options > room)
        {
            options = MathF.Min(options, room - MathF.Min(text, LeastText));
            text = MathF.Min(text, room - options);
        }

        float y = TopMargin;
        void Put(Control control, float height, float gap)
        {
            var (place, size) = (new Vector2(SideMargin, y), new Vector2(control is ScrollContainer ? Inner + ScrollBarRoom : Inner, height));
            if (control.Position != place) control.Position = place;
            if (control.Size != size) control.Size = size;
            y += height + gap;
        }
        Put(_npcNameLabel, name, 6f);
        Put(_textScroll, text, 0f);
        if (_messageLabel.Visible) { y += Gap / 2; Put(_messageLabel, message - Gap / 2, 0f); }
        y += Gap;
        Put(_optionsScroll, options, BottomMargin);
        var whole = new Vector2(Width, MathF.Ceiling(y));
        if (_band.Size != whole) _band.Size = whole;
    }

    private Button MakeOptionButton(string text, int visibleIndex, string tooltip = "")
    {
        var button = new Button
        {
            Name = visibleIndex >= 0 ? $"DialogOption{visibleIndex + 1}" : "DialogOptionFarewell",
            Text = text,
            Alignment = HorizontalAlignment.Left,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            CustomMinimumSize = new Vector2(0, 46),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Stop,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            FocusMode = Control.FocusModeEnum.None,
            TooltipText = string.IsNullOrEmpty(tooltip) ? text : tooltip,
        };
        static StyleBoxFlat Look(string fill, string edge, int bar)
        {
            var style = Folio.Style(fill, edge, 6, 1);
            style.BorderWidthLeft = bar;
            (style.ContentMarginLeft, style.ContentMarginRight, style.ContentMarginTop, style.ContentMarginBottom) = (18, 14, 7, 7);
            return style;
        }
        StyleBoxFlat normal = Look("ffffff0a", "7a603555", 1), hover = Look("4a371999", Folio.Gold, 5), pressed = Look("6b4f22cc", Folio.Gold, 5);
        button.AddThemeStyleboxOverride("normal", normal);
        button.AddThemeStyleboxOverride("hover", hover);
        button.AddThemeStyleboxOverride("pressed", pressed);
        button.AddThemeStyleboxOverride("focus", hover);
        button.AddThemeColorOverride("font_color", UiKit.Text);
        button.AddThemeColorOverride("font_hover_color", new Color(Folio.Gold));
        button.AddThemeColorOverride("font_pressed_color", UiKit.Gold);
        button.AddThemeColorOverride("font_focus_color", UiKit.Text);
        button.AddThemeFontSizeOverride("font_size", 22);
        if (visibleIndex >= 0)
        {
            int index = visibleIndex;
            button.Pressed += () => ChooseOption(index);
        }
        return button;
    }

    private void RebuildOptions()
    {
        _optionTexts.Clear();
        foreach (Node child in _optionsList.GetChildren())
        {
            if (child == _leaveButton) continue;
            _optionsList.RemoveChild(child);
            child.QueueFree();
        }

        int number = 1;
        foreach (DialogOptionView option in _runtime.DialogOptions)
        {
            int visibleIndex = _optionTexts.Count;
            _optionTexts.Add(option.Text ?? "");
            string label = $"{number}. {option.Text}";
            Button button = MakeOptionButton(Coins.In(label), visibleIndex, Coins.In(option.Text ?? ""));
            _optionsList.AddChild(button);
            number++;
        }

        // A node with no responses still needs a way out of the conversation.
        if (_optionTexts.Count == 0)
        {
            _leaveButton.Text = "1. Farewell";
            _leaveButton.Visible = true;
        }
        else
        {
            _leaveButton.Visible = false;
        }
    }

    private void OnLeavePressed()
    {
        CloseDialog();
    }

    public void Refresh()
    {
        bool showing = _runtime.InDialog;
        _root.Visible = showing;
        if (!showing)
        {
            _optionTexts.Clear();
            foreach (Node child in _optionsList.GetChildren())
            {
                if (child == _leaveButton) continue;
                _optionsList.RemoveChild(child);
                child.QueueFree();
            }
            _leaveButton.Visible = false;
            _npcNameLabel.Text = "";
            _npcTextLabel.Text = "";
            _messageLabel.Visible = false;
            return;
        }

        _npcNameLabel.Text = _runtime.DialogNpc?.Name ?? "";
        _npcTextLabel.Text = Coins.In(_runtime.DialogText);
        RebuildOptions();
        _textScroll.ScrollVertical = _optionsScroll.ScrollVertical = 0;
        _root.Visible = true;
        Fit();
    }

    public void ChooseOption(int index)
    {
        if (!IsShowing) return;
        if (index < 0 || index >= _runtime.DialogOptions.Count) return;
        _runtime.ChooseDialogOption(index);
        // The runtime raises DialogChanged, but refresh immediately as well so click tests are deterministic.
        Refresh();
    }

    public void CloseDialog()
    {
        if (_runtime.InDialog) _runtime.EndDialog();
        else Refresh();
    }

    private void OnMessage(string message)
    {
        _messageLabel.Text = Coins.In(message ?? "");
        _messageLabel.Visible = !string.IsNullOrWhiteSpace(_messageLabel.Text);
        _messageRemaining = 4.0;
    }

    public override void _Process(double delta)
    {
        if (_root.Visible) Fit();
        if (_messageRemaining <= 0.0) return;
        _messageRemaining -= delta;
        if (_messageRemaining <= 0.0)
        {
            _messageLabel.Text = "";
            _messageLabel.Visible = false;
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!_root.Visible) return;
        if (@event is not InputEventKey key || !key.Pressed || key.Echo) return;
        int index = key.Keycode switch
        {
            Key.Key1 => 0,
            Key.Key2 => 1,
            Key.Key3 => 2,
            Key.Key4 => 3,
            Key.Key5 => 4,
            Key.Key6 => 5,
            Key.Key7 => 6,
            Key.Key8 => 7,
            Key.Key9 => 8,
            _ => -1,
        };
        if (index < 0 || index >= _optionTexts.Count) return;
        ChooseOption(index);
        GetViewport().SetInputAsHandled();
    }

    public override void _ExitTree()
    {
        _runtime.DialogChanged -= Refresh;
        _runtime.Message -= OnMessage;
    }
}
