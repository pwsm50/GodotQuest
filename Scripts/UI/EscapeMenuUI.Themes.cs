using Godot;

namespace CampCheck.UI;

// How all windows look: a sample of every theme to click on.
public partial class EscapeMenuUI
{
    private VBoxContainer _themesTab = null!;
    private readonly List<ThemeSample> _themes = [];
    internal IReadOnlyList<ThemeSample> ThemesForTest => _themes;

    private VBoxContainer BuildThemesTab()
    {
        var tab = MakeTabContent();
        tab.AddChild(SectionTitle("THEMES"));
        // Three beside each other, and more when the player makes the window wider.
        var grid = new HFlowContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 12);
        grid.AddThemeConstantOverride("v_separation", 8);
        foreach (var theme in Enum.GetValues<UiTheme>())
        {
            var sample = new ThemeSample(theme);
            sample.Chosen += () =>
            {
                _settings.Theme = theme;
                CommitSettings();
                ShowTheme();
            };
            _themes.Add(sample);
            grid.AddChild(sample);
        }
        tab.AddChild(grid);
        tab.VisibilityChanged += LoadThemes;
        return tab;
    }

    private void LoadThemes()
    {
        if (!_themesTab.IsVisibleInTree() || _themes.Find(s => !s.Loaded) is not { } next) return;
        next.Load();
        GetTree().Connect(SceneTree.SignalName.ProcessFrame, Callable.From(LoadThemes), (uint)ConnectFlags.OneShot);
    }

    private void ShowTheme() { foreach (var sample in _themes) sample.IsChosen = sample.Shown == _settings.Theme; }
}
