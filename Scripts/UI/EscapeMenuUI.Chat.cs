using Godot;

namespace CampCheck.UI;

/// <summary>The Chat tab: the color of each kind of chat line, and the way back to the one it had.</summary>
public partial class EscapeMenuUI
{
    private readonly List<(string Name, Label Sample, ColorPickerButton Picker, Button Default)> _chatColors = new();
    private Button _allChatColors = null!;

    /// <summary>Keeps the colors with the windows of the character.</summary>
    internal ChatUI? Chat { get; set; }

    internal (Label Sample, ColorPickerButton Picker, Button Default) ChatColorForTest(string name)
    {
        var row = _chatColors.First(c => c.Name == name);
        return (row.Sample, row.Picker, row.Default);
    }
    internal Button AllChatColorsForTest => _allChatColors;

    private VBoxContainer BuildChatTab()
    {
        var tab = MakeTabContent();
        var top = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        top.AddChild(SectionTitle("CHAT COLORS"));
        top.AddChild(UiKit.Spacer());
        _allChatColors = MakeButton("Reset All Colors", () =>
        {
            foreach (string name in ChatUI.ColorNames) Chat?.SetColor(name, null);
            ChatColorsChanged();
        }, 19, minHeight: 44, paddingH: 18);
        top.AddChild(_allChatColors);
        tab.AddChild(top);
        var grid = new GridContainer { Columns = 2, MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 56);
        grid.AddThemeConstantOverride("v_separation", 6);
        tab.AddChild(grid);
        foreach (string name in ChatUI.ColorNames)
        {
            var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            row.AddThemeConstantOverride("separation", 12);
            var sample = Skin.Meant(UiKit.Label(name, 21, UiKit.Text, false));
            sample.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            sample.VerticalAlignment = VerticalAlignment.Center;
            row.AddChild(sample);
            var picker = new ColorPickerButton { EditAlpha = false, CustomMinimumSize = new Vector2(155, 44) };
            // The chat is out of sight behind the menu, so it is enough when it follows at the end.
            picker.ColorChanged += color => { Chat?.SetColor(name, color); ShowChatColors(); };
            picker.PopupClosed += ChatColorsChanged;
            row.AddChild(picker);
            var back = MakeButton("Default", () => { Chat?.SetColor(name, null); ChatColorsChanged(); }, 19, minHeight: 44, paddingH: 18);
            row.AddChild(back);
            grid.AddChild(row);
            _chatColors.Add((name, sample, picker, back));
        }
        return tab;
    }

    private void ChatColorsChanged()
    {
        ShowChatColors();
        if (Chat?.ApplyColors() == true) _optionsStatus.Text = "Changes applied and saved.";
    }

    private void ShowChatColors()
    {
        if (Chat == null) return;
        foreach (var (name, sample, picker, back) in _chatColors)
        {
            var color = Chat.ColorOf(name);
            sample.AddThemeColorOverride("font_color", color);
            if (picker.Color != color) picker.Color = color;
            back.Disabled = !Chat.HasOwnColor(name);
        }
        _allChatColors.Disabled = _chatColors.All(c => c.Default.Disabled);
    }
}
