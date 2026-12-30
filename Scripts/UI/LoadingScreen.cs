using static CampCheck.UI.Folio;
using CampCheck.Shared;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Loading screen shown before the first frame. It also carries fatal setup errors with the fix.
/// The painting comes from the local EverQuest install. Without it the background is plain.
/// </summary>
public sealed partial class LoadingScreen : CanvasLayer
{
    private const int CardWidth = 1380, CardHeight = 344, Header = 176;
    private readonly Control _root;
    private readonly Label _title, _subtitle;
    private readonly Label _status;
    private readonly Label _detail;
    private readonly Gauge _progress;
    private Control _card;

    /// <summary>False when the local painting is missing or unreadable.</summary>
    public bool HasArt { get; }
    internal Rect2 CardRect => new(_card.Position, _card.Size * _card.Scale);

    public LoadingScreen(string subtitle)
    {
        Layer = 100;
        _root = new Control { Name = "LoadingRoot", MouseFilter = Control.MouseFilterEnum.Stop };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        Fill(new ColorRect { Color = new Color("05070b") });
        HasArt = TitleArt.Paint(_root);

        _card = Card(CardHeight);
        _title = Txt(_card, "EverQuest", 60, 16, CardWidth - 120, 102, 78, Gold, true, Center, space: 6);
        _subtitle = Txt(_card, subtitle.ToUpperInvariant(), 60, 116, CardWidth - 120, 42, 25, "d3ac5c", align: Center, bold: true, space: 5);
        Box(_card, 86, 206, CardWidth - 172, 32, "080b10", "4a3d28", 8);
        _progress = At(_card, UiKit.Progress(GaugeKind.Progress, 24), 90, 210, CardWidth - 180, 24);
        _progress.Value = 3;
        _status = Txt(_card, "Starting...", 60, 246, CardWidth - 120, 44, 27, align: Center);
        _detail = Txt(_card, "", 60, 288, CardWidth - 120, 34, 21, Muted, align: Center);
        _root.Resized += PlaceCard;
        PlaceCard();
    }

    private T Fill<T>(T control) where T : Control
    {
        control.MouseFilter = Control.MouseFilterEnum.Ignore;
        _root.AddChild(control);
        control.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        return control;
    }

    private Control Card(int height)
    {
        var card = Box(_root, 0, 0, CardWidth, height, "101219", "433a2c", 28);
        Shade(card, 2, 26, CardWidth - 4, Header - 26, "101219", "1e1d22");
        Rule(card, 2, Header, CardWidth - 4);
        Corners(card, CardWidth, height);
        return card;
    }

    /// <summary>Low on the screen, so that it does not cover the painting. In the middle when there is none.</summary>
    private void PlaceCard()
    {
        var room = _root.Size;
        float scale = Math.Max(.1f, Math.Min(1, Math.Min((room.X - 32) / _card.Size.X, (room.Y - 36) / _card.Size.Y)));
        _card.Scale = Vector2.One * scale;
        var free = room - _card.Size * scale;
        _card.Position = new Vector2(free.X / 2, HasArt ? Math.Max(free.Y / 2, free.Y - 72) : free.Y / 2);
    }

    /// <summary>The part of the bar, up to 1, that was filled before the zone began to load.</summary>
    internal double Before { get; set; }
    internal double Filled => _progress.Value / 100.0;
    internal string Status => _status.Text;

    internal void Rename(string subtitle) => _subtitle.Text = subtitle.ToUpperInvariant();

    public void SetStatus(string status, double progress01, string? detail = null)
    {
        _status.Text = status;
        _progress.Value = 100.0 * (Before + (1.0 - Before) * Math.Clamp(progress01, 0.0, 1.0));
        if (detail != null) _detail.Text = detail;
    }

    /// <summary>Dissolves into whatever is behind it, then frees itself.</summary>
    internal void Dissolve(double seconds)
    {
        _root.MouseFilter = Control.MouseFilterEnum.Ignore;
        var tween = CreateTween();
        tween.TweenProperty(_root, "modulate:a", 0f, seconds).SetTrans(Tween.TransitionType.Sine);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    public void SetDetail(string detail) => _detail.Text = detail;

    public void ShowError(string message, string details)
    {
        string text = message + (string.IsNullOrWhiteSpace(details) ? "" : "\n\n" + details);
        // The card grows with the message, because it holds the steps that fix the problem.
        var error = Txt(_card, text, 70, 300, CardWidth - 140, 40, 23, "f0857a", wrap: true);
        error.ClipText = false;
        error.VerticalAlignment = VerticalAlignment.Top;
        int height = 300 + Mathf.CeilToInt(error.GetMinimumSize().Y) + 50;

        var old = _card;
        _card = Card(height);
        foreach (var part in new Control[] { _title, _status, error }) part.Reparent(_card, false);
        old.QueueFree();
        old.Visible = false;
        _title.AddThemeColorOverride("font_color", UiKit.Bad);
        _status.Text = "Could not start";
        _status.Position = new Vector2(_status.Position.X, 210);
        PlaceCard();
    }
}
