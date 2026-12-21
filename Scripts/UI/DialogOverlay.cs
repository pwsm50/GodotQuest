using System;
using System.Collections.Generic;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Classic EverQuest style NPC dialog: a black, semi-transparent band at the bottom of the screen that
/// fades to fully transparent at its top edge. The NPC's name and text sit on the right; the clickable
/// responses are a column to the LEFT of the NPC text. Visibility follows ContentRuntime.InDialog.
/// </summary>
public partial class DialogOverlay : CanvasLayer
{
    /// <summary>Fraction of the viewport height used by the bottom dialog band.</summary>
    public const float BandHeightFraction = 0.38f;
    /// <summary>Opacity at the very top of the dialog band (fully transparent).</summary>
    public const float TopFadeAlpha = 0f;
    /// <summary>Opacity at the bottom of the dialog band.</summary>
    public const float BottomFadeAlpha = 0.86f;

    private readonly ContentRuntime _runtime;
    private readonly List<string> _optionTexts = new();

    private Control _root = null!;
    private Control _band = null!;
    private VBoxContainer _optionsColumn = null!;
    private VBoxContainer _optionsList = null!;
    private Label _optionsTitle = null!;
    private VBoxContainer _npcColumn = null!;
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
    public string NpcText => _runtime.DialogNode?.NpcText ?? "";
    public int OptionCount => _runtime.DialogOptions.Count;
    public IReadOnlyList<string> OptionTexts => _optionTexts;
    /// <summary>True when the response column is laid out to the left of the NPC text column.</summary>
    public bool OptionsAreLeftOfNpc => _optionsColumn.GetIndex() < _npcColumn.GetIndex();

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

        // The band is anchored to the bottom of the viewport: top at (1 - fraction), bottom at 1.
        _band = new Control
        {
            Name = "DialogBand",
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        _root.AddChild(_band);
        _band.AnchorLeft = 0f;
        _band.AnchorTop = 1f - BandHeightFraction;
        _band.AnchorRight = 1f;
        _band.AnchorBottom = 1f;
        _band.OffsetLeft = 0f;
        _band.OffsetTop = 0f;
        _band.OffsetRight = 0f;
        _band.OffsetBottom = 0f;

        var fade = new DialogFadeControl { Name = "DialogFade" };
        _band.AddChild(fade);
        fade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var margin = new MarginContainer { Name = "DialogContent", MouseFilter = Control.MouseFilterEnum.Ignore };
        _band.AddChild(margin);
        margin.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        margin.AddThemeConstantOverride("margin_left", 40);
        margin.AddThemeConstantOverride("margin_right", 40);
        margin.AddThemeConstantOverride("margin_top", 14);
        margin.AddThemeConstantOverride("margin_bottom", 26);

        var columns = new HBoxContainer { Name = "DialogColumns", MouseFilter = Control.MouseFilterEnum.Ignore };
        columns.AddThemeConstantOverride("separation", 56);
        margin.AddChild(columns);

        // LEFT: responses.
        _optionsColumn = new VBoxContainer
        {
            Name = "DialogOptionsLeft",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 0.38f,
            CustomMinimumSize = new Vector2(680, 0),
        };
        _optionsColumn.AddThemeConstantOverride("separation", 8);
        columns.AddChild(_optionsColumn);

        _optionsTitle = UiKit.Label("RESPONSES", 18, UiKit.Gold, true);
        _optionsColumn.AddChild(_optionsTitle);

        _optionsList = new VBoxContainer
        {
            Name = "DialogOptionButtons",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
        };
        _optionsList.AddThemeConstantOverride("separation", 8);
        _optionsColumn.AddChild(_optionsList);

        _leaveButton = MakeOptionButton("Farewell", -1, "Close the conversation.");
        _leaveButton.Visible = false;
        _leaveButton.Pressed += OnLeavePressed;
        _optionsList.AddChild(_leaveButton);

        // RIGHT: NPC name and dialog text.
        _npcColumn = new VBoxContainer
        {
            Name = "DialogNpcText",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 0.62f,
        };
        _npcColumn.AddThemeConstantOverride("separation", 8);
        columns.AddChild(_npcColumn);

        _npcNameLabel = UiKit.Label("", 28, UiKit.Gold, true);
        _npcNameLabel.Name = "DialogNpcName";
        _npcColumn.AddChild(_npcNameLabel);

        _npcTextLabel = UiKit.Label("", 25, UiKit.Text, true);
        _npcTextLabel.Name = "DialogNpcLine";
        _npcTextLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _npcTextLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _npcColumn.AddChild(_npcTextLabel);

        _messageLabel = UiKit.Label("", 19, UiKit.Gold, true);
        _messageLabel.Name = "DialogMessage";
        _messageLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _messageLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _messageLabel.Visible = false;
        _npcColumn.AddChild(_messageLabel);

        // Keeps the NPC text near the bottom of the band, just above the lower edge.
        var bottomPad = new Control { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        _npcColumn.AddChild(bottomPad);
    }

    private Button MakeOptionButton(string text, int visibleIndex, string tooltip = "")
    {
        var button = new Button
        {
            Name = visibleIndex >= 0 ? $"DialogOption{visibleIndex + 1}" : "DialogOptionFarewell",
            Text = text,
            Alignment = HorizontalAlignment.Left,
            CustomMinimumSize = new Vector2(0, 46),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Stop,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            FocusMode = Control.FocusModeEnum.None,
            TooltipText = string.IsNullOrEmpty(tooltip) ? text : tooltip,
        };
        var normal = UiKit.PanelStyle(new Color(0.03f, 0.035f, 0.045f, 0.78f), new Color(0.62f, 0.52f, 0.32f, 0.65f), 6, 1, 10);
        var hover = UiKit.PanelStyle(new Color(0.16f, 0.13f, 0.07f, 0.92f), UiKit.Gold, 6, 2, 10);
        var pressed = UiKit.PanelStyle(new Color(0.24f, 0.19f, 0.08f, 0.96f), UiKit.Gold, 6, 2, 10);
        button.AddThemeStyleboxOverride("normal", normal);
        button.AddThemeStyleboxOverride("hover", hover);
        button.AddThemeStyleboxOverride("pressed", pressed);
        button.AddThemeStyleboxOverride("focus", hover);
        button.AddThemeColorOverride("font_color", UiKit.Text);
        button.AddThemeColorOverride("font_hover_color", UiKit.Gold);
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
            Button button = MakeOptionButton(label, visibleIndex, option.Text ?? "");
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
        _optionsTitle.Visible = _optionTexts.Count > 0;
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
        _npcTextLabel.Text = _runtime.DialogNode?.NpcText ?? "";
        RebuildOptions();
        _root.Visible = true;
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
        _messageLabel.Text = message ?? "";
        _messageLabel.Visible = !string.IsNullOrWhiteSpace(_messageLabel.Text);
        _messageRemaining = 4.0;
    }

    public override void _Process(double delta)
    {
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

/// <summary>Draws the bottom dialog backdrop: a vertical gradient from alpha 0 at the top to black at the bottom.</summary>
public partial class DialogFadeControl : Control
{
    public const int BandCount = 56;

    public DialogFadeControl()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        Resized += QueueRedraw;
    }

    public override void _Draw()
    {
        Vector2 size = Size;
        if (size.X <= 0f || size.Y <= 0f) return;
        Color top = new(0f, 0f, 0f, DialogOverlay.TopFadeAlpha);
        Color bottom = new(0f, 0f, 0f, DialogOverlay.BottomFadeAlpha);
        float slice = size.Y / BandCount;
        for (int i = 0; i < BandCount; i++)
        {
            // The very first slice has alpha 0 (fully transparent top edge). Opacity grows smoothly
            // toward the bottom so text stays readable while the world shows through the upper band.
            float t = (i + 0.5f) / BandCount;
            float eased = Mathf.Pow(t, 1.35f);
            Color color = top.Lerp(bottom, eased);
            DrawRect(new Rect2(0f, i * slice, size.X, slice + 1f), color, true);
        }
    }
}
