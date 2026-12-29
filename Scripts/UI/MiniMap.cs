using CampCheck.Game.Content;
using CampCheck.Game.Tracking;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The small map on the screen, a circle or a square without any frame, with the zone, the time and the position below it.
/// It is dragged anywhere on the map and resized at its rim.
/// </summary>
internal sealed partial class MiniMap : Control, ILook
{
    internal const int Side = 480, Below = 84;
    private const string Section = "minimap";
    private readonly Label _zoom, _time;
    private readonly Button _shape, _in, _out, _track;
    private Tracker? _tracker;
    private bool _on = true;
    private string _shown = "";

    internal ZoneMapView View { get; }
    internal string TimeText => _time.Text;
    internal string ZoneText { get; }
    internal Button ShapeButton => _shape;
    internal Button TrackButton => _track;
    internal Button ZoomIn => _in;
    internal Button ZoomOut => _out;

    internal MiniMap(string zoneName)
    {
        ZoneText = zoneName;
        Name = "MiniMap";
        Size = CustomMinimumSize = new Vector2(Side, Side + Below);
        View = Folio.At(this, new ZoneMapView(whole: false), 0, 0, Side, Side);
        _zoom = MapChrome.ZoomBadge(this, Side - 194, 16, 180, 44, .86f);
        _shape = MapChrome.Button(this, "", Side - 66, Side - 186, 50, () => SetRound(!View.Round, save: true));
        _in = MapChrome.Button(this, "+", Side - 66, Side - 126, 50, () => ZoomBy(1));
        _out = MapChrome.Button(this, "−", Side - 66, Side - 66, 50, () => ZoomBy(-1));
        _track = MapChrome.TrackButton(this, Side - 66, Side - 246, 50, () => _tracker?.Turn(_tracker.Off));
        _track.Visible = false;
        var zone = Folio.Txt(this, zoneName, 0, Side + 4, Side, 42, 30, Folio.Gold, true, Folio.Center);
        _time = Folio.Txt(this, "", 0, Side + 42, Side, 36, 24, "e9e2d2", align: Folio.Center);
        // Nothing is behind these lines, so they need an edge of their own.
        foreach (var label in new[] { zone, _time })
        {
            label.AddThemeConstantOverride("outline_size", 8);
            label.AddThemeColorOverride("font_outline_color", new Color("05070ad0"));
        }
        ReadLook();
    }

    public void ReadLook()
    {
        var config = new ConfigFile();
        bool stored = !FloatingPanel.InTest && config.Load(FloatingPanel.FileName) == Error.Ok;
        SetRound(!stored || config.GetValue(Section, "round", true).AsBool());
        SetZoom(stored ? MapChrome.Step(MapChrome.MiniZooms, (float)config.GetValue(Section, "zoom", 2f).AsDouble(), 0) : 2);
    }

    internal void SetRound(bool round, bool save = false)
    {
        View.Round = round;
        // The button shows the shape it changes to.
        _shape.Icon = Shape(!round);
        _shape.IconAlignment = HorizontalAlignment.Center;
        _shape.TooltipText = round ? "Square map" : "Round map";
        if (save) Store();
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<bool, Texture2D> Shapes = new();
    private static Texture2D Shape(bool round) => Shapes.GetOrAdd(round, r => CourtTheme.Vector(26, 26, r
        ? """<circle cx="13" cy="13" r="9" fill="none" stroke="#f6d68b" stroke-width="2.6"/>"""
        : """<rect x="4.5" y="4.5" width="17" height="17" rx="2" fill="none" stroke="#f6d68b" stroke-width="2.6"/>"""));

    private void ZoomBy(int way)
    {
        SetZoom(MapChrome.Step(MapChrome.MiniZooms, View.Zoom, way));
        Store();
    }

    private void SetZoom(float zoom)
    {
        View.Zoom = zoom;
        _zoom.Text = MapChrome.Text(zoom);
        _in.Disabled = zoom >= MapChrome.MiniZooms[^1];
        _out.Disabled = zoom <= MapChrome.MiniZooms[0];
    }

    private void Store()
    {
        if (FloatingPanel.InTest) return;
        var config = new ConfigFile();
        config.Load(FloatingPanel.FileName);
        config.SetValue(Section, "round", View.Round);
        config.SetValue(Section, "zoom", View.Zoom);
        if (config.SaveSafely(FloatingPanel.FileName) != Error.Ok) GD.PushWarning("Could not save the mini map's shape.");
    }

    internal void SetTracker(Tracker tracker)
    {
        _tracker = tracker;
        View.SetTracker(tracker);
    }

    /// <summary>The clock and the position, a few times a second.</summary>
    internal void Tell(string position)
    {
        string text = $"{GameClock.Describe()}   ·   {position}";
        if (text != _shown) _time.Text = _shown = text;
        if (_tracker == null) return;
        if (_track.Visible != _tracker.Able) _track.Visible = _tracker.Able;
        if (_on == _tracker.Off) MapChrome.ShowTracking(_track, _on = !_tracker.Off);
    }

    /// <summary>Outside the circle and beside the lines below it, clicks belong to the world.</summary>
    public override bool _HasPoint(Vector2 point)
    {
        if (point.Y > Side) return point.Y < Side + Below && MathF.Abs(point.X - Side / 2f) < 170;
        if (point.X < 0 || point.Y < 0 || point.X > Side) return false;
        return !View.Round || point.DistanceTo(Vector2.One * Side / 2) <= Side / 2f + 3;
    }

    /// <summary>Which way a grip at this spot pulls, or zero away from the rim.</summary>
    internal Vector2 Grip(Vector2 at)
    {
        // The rim of the circle runs through the button that zooms in. A press there is meant for the button.
        foreach (var button in new[] { _in, _out, _shape, _track })
            if (button.Visible && new Rect2(button.Position, button.Size).HasPoint(at)) return Vector2.Zero;
        var from = at - Vector2.One * Side / 2;
        float reach = 9 / Scale.X;
        if (View.Round)
        {
            if (MathF.Abs(from.Length() - Side / 2f) > reach) return Vector2.Zero;
            var way = from.Normalized();
            return new Vector2(MathF.Abs(way.X) > .38f ? MathF.Sign(way.X) : 0, MathF.Abs(way.Y) > .38f ? MathF.Sign(way.Y) : 0);
        }
        if (at.X < -reach || at.X > Side + reach || at.Y < -reach || at.Y > Side + reach) return Vector2.Zero;
        float right = Side / 2f - MathF.Abs(from.X), down = Side / 2f - MathF.Abs(from.Y);
        if (right < reach * 2 && down < reach * 2) return from.Sign();
        return new Vector2(right < reach ? MathF.Sign(from.X) : 0, down < reach ? MathF.Sign(from.Y) : 0);
    }

    /// <summary>A creature clicked on the map, or null to let go of it.</summary>
    internal event Action<string?>? Picked;

    /// <summary>Follows the creature under the pointer, or lets go of it.</summary>
    internal void PickPointed()
    {
        if (View.Pointed is { } c) Picked?.Invoke(c.Id == _tracker?.FollowedId ? null : c.Id);
    }

    /// <summary>The waypoint was right-clicked. Setting one is left to the full map.</summary>
    internal event Action? WaypointCleared;

    public override void _Ready() => MouseExited += () => PointAt(null);

    private void PointAt(Vector2? at)
    {
        View.PointAt(at is { Y: <= Side } ? at : null);
        var shape = View.Pointed != null ? CursorShape.PointingHand : CursorShape.Arrow;
        // At the rim the cursor belongs to the resizing.
        if (MouseDefaultCursorShape is CursorShape.PointingHand or CursorShape.Arrow && MouseDefaultCursorShape != shape) MouseDefaultCursorShape = shape;
    }

    public override void _GuiInput(InputEvent input)
    {
        if (input is InputEventMouseMotion motion) PointAt(motion.Position);
        if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right } right && right.Position.Y <= Side && View.OnWaypoint(right.Position))
        {
            WaypointCleared?.Invoke();
            AcceptEvent();
            return;
        }
        if (input is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown } wheel) return;
        ZoomBy(wheel.ButtonIndex == MouseButton.WheelUp ? 1 : -1);
        AcceptEvent();
    }
}
