using Godot;

namespace CampCheck.UI;

/// <summary>Short loading screen shown before the first frame. It also carries fatal setup errors with the fix.</summary>
public sealed partial class LoadingScreen : CanvasLayer
{
    private readonly Label _title;
    private readonly Label _status;
    private readonly Label _detail;
    private readonly Label _error;
    private readonly ProgressBar _progress;

    public LoadingScreen(string subtitle)
    {
        Layer = 100;
        var root = new Control { Name = "LoadingRoot", MouseFilter = Control.MouseFilterEnum.Stop };
        AddChild(root);
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var bg = new ColorRect { Color = new Color(0.03f, 0.042f, 0.06f, 1f), MouseFilter = Control.MouseFilterEnum.Stop };
        root.AddChild(bg);
        bg.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var center = new CenterContainer();
        root.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var card = new PanelContainer { CustomMinimumSize = new Vector2(1380, 0) };
        card.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.PanelBorder, 16, 2, 44));
        center.AddChild(card);

        var box = new VBoxContainer();
        box.AddThemeConstantOverride("separation", 14);
        card.AddChild(box);

        _title = UiKit.Label("CAMP CHECK", 84, UiKit.Gold, true);
        _title.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_title);

        var sub = UiKit.Label(subtitle, 30, UiKit.Text, true);
        sub.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(sub);

        var spacerTop = new Control { CustomMinimumSize = new Vector2(1, 18) };
        box.AddChild(spacerTop);

        _progress = UiKit.Progress(UiKit.Gold, 24, 1200);
        _progress.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        _progress.Value = 3;
        box.AddChild(_progress);

        _status = UiKit.Label("Starting...", 28, UiKit.Text, true);
        _status.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_status);

        _detail = UiKit.Label("", 20, UiKit.Muted, false);
        _detail.HorizontalAlignment = HorizontalAlignment.Center;
        _detail.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _detail.CustomMinimumSize = new Vector2(1240, 0);
        box.AddChild(_detail);

        _error = UiKit.Label("", 22, UiKit.Bad, true);
        _error.HorizontalAlignment = HorizontalAlignment.Left;
        _error.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _error.CustomMinimumSize = new Vector2(1240, 0);
        _error.Visible = false;
        box.AddChild(_error);
    }

    public void SetStatus(string status, double progress01, string? detail = null)
    {
        _status.Text = status;
        _progress.Value = Math.Clamp(progress01 * 100.0, 0.0, 100.0);
        if (detail != null) _detail.Text = detail;
    }

    public void SetDetail(string detail) => _detail.Text = detail;

    public void ShowError(string message, string details)
    {
        _status.Text = "Could not start";
        _title.AddThemeColorOverride("font_color", UiKit.Bad);
        _progress.Value = 0;
        _detail.Visible = false;
        _error.Visible = true;
        _error.Text = message + (string.IsNullOrWhiteSpace(details) ? "" : "\n\n" + details);
    }
}
