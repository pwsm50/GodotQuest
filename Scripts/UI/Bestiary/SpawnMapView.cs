using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The places of one creature on the map of its zone. Zones that were never visited have no terrain on this computer, and show
/// all the places of the zone as faint dots instead. No creature is ever shown where it is now.
/// </summary>
internal sealed partial class SpawnMapView : Control
{
    /// <param name="At">As ZoneMap.Flat has it.</param>
    internal readonly record struct Mark(Vector2 At, float Height, string Text, int Set);
    internal sealed record Trail(Vector2[] Points, bool Closed);

    private const float DragFrom = 5;
    private static readonly Color Spot = new("ffcf5c"), Way = new("8fe3e8");
    private readonly ShaderMaterial _paint = new() { Shader = GD.Load<Shader>("res://Shaders/zone_map.gdshader") };
    private readonly ColorRect _ground;
    private readonly Control _marks;
    private ZoneMap? _map;
    private bool _indoors, _down, _dragging;
    private Vector2[] _others = [];
    private (Vector2 At, string Name)[] _exits = [];
    private Mark[] _spots = [];
    private List<Trail> _trails = [];
    private Rect2 _land = new(-100, -100, 200, 200);
    private Vector2 _center, _pressed, _last;
    private float _across = 200, _level;
    private int _hover = -1;
    private (Vector2 At, float Yaw)? _you;

    internal event Action<int>? Picked;
    internal int Chosen { get; private set; } = -1;
    internal bool HasTerrain => _map != null;
    internal IReadOnlyList<Mark> Spots => _spots;
    internal bool ShowsAllSpots => _spots.All(s => new Rect2(Vector2.Zero, Size).HasPoint(OnMap(s.At)));
    internal float AcrossForTest => _across;
    internal int OthersForTest => _others.Length;

    private sealed partial class Sheet(Action<Control> draw) : Control
    {
        public override void _Draw() => draw(this);
    }

    internal SpawnMapView()
    {
        ClipContents = true;
        MouseFilter = MouseFilterEnum.Stop;
        _paint.SetShaderParameter("paper", ZoneMapView.Grain);
        _paint.SetShaderParameter("round_corner", 8f);
        _paint.SetShaderParameter("shadow", .45f);
        AddChild(_ground = new ColorRect { Material = _paint, MouseFilter = MouseFilterEnum.Ignore, Visible = false });
        AddChild(_marks = new Sheet(Draw) { MouseFilter = MouseFilterEnum.Ignore });
        Resized += Aim;
        MouseExited += () => { if (_hover < 0) return; _hover = -1; _marks.QueueRedraw(); };
    }

    public override void _Ready() => Aim();

    /// <param name="others">Every place of the zone.</param>
    internal void SetZone(ZoneMap? map, bool indoors, Vector2[] others, (Vector2, string)[] exits)
    {
        (_map, _indoors, _others, _exits) = (map, indoors, others, exits);
        _ground.Visible = map != null;
        if (map != null)
        {
            ZoneMapView.Paint(_paint, map);
            _land = map.Land;
        }
        else _land = Around(others);
    }

    /// <summary>The part of a zone without a map that holds all these places.</summary>
    private static Rect2 Around(Vector2[] places)
    {
        if (places.Length == 0) return new(-100, -100, 200, 200);
        var box = new Rect2(places[0], Vector2.Zero);
        foreach (var at in places) box = box.Expand(at);
        return box.Grow(MathF.Max(15, MathF.Max(box.Size.X, box.Size.Y) * .06f));
    }

    internal void SetSpots(Mark[] spots, List<Trail> trails)
    {
        (_spots, _trails, Chosen, _hover) = (spots, trails, -1, -1);
        // A script may bring a creature where nothing else stands.
        if (_map == null) _land = Around([.. _others, .. spots.Select(s => s.At)]);
        _level = spots.Length == 0 ? _map?.Base ?? 0 : spots.Select(s => s.Height).Order().ElementAt(spots.Length / 2);
        Whole();
    }

    internal IReadOnlyList<Trail> Trails => _trails;
    internal void SetTrails(List<Trail> trails)
    {
        _trails = trails;
        _marks.QueueRedraw();
    }

    internal void SetYou((Vector2 At, float Yaw)? you)
    {
        if (you == _you) return;
        _you = you;
        _marks.QueueRedraw();
    }

    /// <summary>The whole zone at once.</summary>
    internal void Whole()
    {
        _center = _land.GetCenter();
        _across = Widest;
        Aim();
    }

    private float Aspect => Size.Y > 0 ? Size.X / Size.Y : 1;
    private float Widest => MathF.Max(10, MathF.Max(_land.Size.X, _land.Size.Y * Aspect) * 1.05f);

    /// <summary>Marks one of the places and brings it to the middle.</summary>
    internal void Choose(int spot, bool center = true)
    {
        Chosen = spot;
        if (spot >= 0)
        {
            _level = _spots[spot].Height;
            if (center)
            {
                _center = _spots[spot].At;
                _across = MathF.Min(_across, MathF.Max(Widest / 4, 60));
            }
        }
        Aim();
    }

    internal void Zoom(float by, Vector2? around = null)
    {
        Vector2 at = around ?? Size / 2, before = InZone(at);
        _across = Math.Clamp(_across / by, 25, Widest);
        _center += before - InZone(at);
        Aim();
    }

    private void Aim()
    {
        var half = new Vector2(_across, _across / Aspect) / 2;
        var reach = (_land.Size * .525f - half).Max(Vector2.Zero);
        var middle = _land.GetCenter();
        if (_across >= Widest * .999f) _center = middle;
        else _center = _center.Clamp(middle - reach - half * .5f, middle + reach + half * .5f);
        _ground.Size = _marks.Size = Size;
        if (_map is { } map)
        {
            _paint.SetShaderParameter("pixels", Size);
            _paint.SetShaderParameter("center", _center);
            _paint.SetShaderParameter("span", new Vector2(_across, _across / Aspect));
            _paint.SetShaderParameter("viewer", _level);
            // Under a roof only the floors near the chosen place are shown.
            bool under = _indoors || Chosen >= 0 && map.CoverAt(_spots[Chosen].At.Y, -_spots[Chosen].At.X) > _level + 2.5f;
            _paint.SetShaderParameter("roof", under ? 1f : 0f);
        }
        _marks.QueueRedraw();
    }

    internal Vector2 OnMap(Vector2 at) => (at - _center) * (Size.X / _across) + Size / 2;
    private Vector2 InZone(Vector2 at) => (at - Size / 2) * (_across / Size.X) + _center;

    private void Draw(Control on)
    {
        if (_map == null)
        {
            on.DrawRect(new Rect2(Vector2.Zero, Size), new Color("0a0c12"));
            // Lines of a round number of metres show how far things are apart.
            float step = _across > 1500 ? 304.8f : _across > 400 ? 91.44f : 30.48f;
            Vector2 from = InZone(Vector2.Zero), to = InZone(Size);
            for (float x = MathF.Ceiling(from.X / step) * step; x < to.X; x += step) on.DrawLine(new(OnMap(new(x, 0)).X, 0), new(OnMap(new(x, 0)).X, Size.Y), new Color("ffffff0a"));
            for (float y = MathF.Ceiling(from.Y / step) * step; y < to.Y; y += step) on.DrawLine(new(0, OnMap(new(0, y)).Y), new(Size.X, OnMap(new(0, y)).Y), new Color("ffffff0a"));
            foreach (var at in _others) on.DrawCircle(OnMap(at), 3, new Color("7d7566"), true, -1, true);
        }
        var serif = Folio.Typeface(true, true, 0);
        var written = new List<Rect2>();
        foreach (var (at, name) in _exits)
        {
            var spot = OnMap(at);
            if (!new Rect2(Vector2.Zero, Size).HasPoint(spot)) continue;
            on.DrawColoredPolygon([spot + new Vector2(0, -8), spot + new Vector2(8, 0), spot + new Vector2(0, 8), spot + new Vector2(-8, 0)], new Color("e3b968"));
            float wide = serif.GetStringSize(name, fontSize: 18).X;
            var start = spot + new Vector2(spot.X > Size.X * .65f ? -wide - 14 : 14, 6);
            var words = new Rect2(start - new Vector2(0, 18), new Vector2(wide, 24));
            // Where many ways are close together, names must not lie on each other. Closer in there is room for more.
            if (written.Any(w => w.Intersects(words))) continue;
            written.Add(words);
            Write(on, serif, name, start, 18, new Color("dcd2bd"));
        }
        foreach (var trail in _trails)
        {
            var points = trail.Points.Select(OnMap).ToArray();
            if (trail.Closed) points = [.. points, points[0]];
            if (points.Length < 2) continue;
            on.DrawPolyline(points, new Color(0, 0, 0, .45f), 5, true);
            on.DrawPolyline(points, new Color(Way, .75f), 2, true);
        }
        for (int i = 0; i < _spots.Length; i++) if (i != Chosen && i != _hover) Dot(on, i, 32);
        if (_hover >= 0 && _hover != Chosen) Dot(on, _hover, 42);
        if (Chosen >= 0)
        {
            Dot(on, Chosen, 46);
            on.DrawArc(OnMap(_spots[Chosen].At), 17, 0, MathF.Tau, 40, new Color("fff3cf"), 2.4f, true);
        }
        if (_you is { } you)
        {
            Vector2 at = OnMap(you.At);
            Vector2[] arrow = [.. new[] { new Vector2(0, -19), new Vector2(12, 13), new Vector2(0, 6), new Vector2(-12, 13) }.Select(p => at + p.Rotated(-you.Yaw - MathF.PI / 2))];
            on.DrawColoredPolygon(arrow, new Color("d9ecfa"));
            on.DrawPolyline([.. arrow, arrow[0]], new Color("0c1622"), 3, true);
        }
        foreach (int named in new[] { Chosen, _hover }.Distinct().Where(i => i >= 0))
        {
            var font = Folio.Typeface(false, true, 0);
            string text = _spots[named].Text;
            var at = OnMap(_spots[named].At);
            float wide = font.GetStringSize(text, fontSize: 21).X;
            Write(on, font, text, new Vector2(at.X + 24 + wide > Size.X ? at.X - 24 - wide : at.X + 24, Math.Clamp(at.Y + 8, 24, Size.Y - 8)), 21, new Color("fff3cf"));
        }
    }

    private void Dot(Control on, int i, float size)
        => on.DrawTextureRect(ZoneMapView.Dot, new Rect2(OnMap(_spots[i].At) - Vector2.One * size / 2, Vector2.One * size), false, Spot);

    private static void Write(Control on, Font font, string text, Vector2 at, int size, Color color)
    {
        on.DrawStringOutline(font, at, text, HorizontalAlignment.Left, -1, size, 6, new Color("05070ae0"));
        on.DrawString(font, at, text, HorizontalAlignment.Left, -1, size, color);
    }

    private int SpotAt(Vector2 at)
    {
        int best = -1;
        float least = 18;
        for (int i = 0; i < _spots.Length; i++)
            if (OnMap(_spots[i].At).DistanceTo(at) is var away && away < least) (best, least) = (i, away);
        return best;
    }

    public override void _GuiInput(InputEvent input)
    {
        switch (input)
        {
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown } wheel:
                Zoom(wheel.ButtonIndex == MouseButton.WheelUp ? 1.25f : 1 / 1.25f, wheel.Position);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left } button:
                if (button.Pressed) (_down, _dragging, _pressed, _last) = (true, false, button.Position, button.Position);
                else
                {
                    if (_down && !_dragging && SpotAt(button.Position) is >= 0 and var hit)
                    {
                        Choose(hit, center: false);
                        Picked?.Invoke(hit);
                    }
                    (_down, _dragging) = (false, false);
                }
                break;
            case InputEventMouseMotion motion:
                // The button can be let go outside of the game.
                if ((motion.ButtonMask & MouseButtonMask.Left) == 0) (_down, _dragging) = (false, false);
                if (_down && !_dragging && motion.Position.DistanceTo(_pressed) >= DragFrom) _dragging = true;
                if (_dragging)
                {
                    _center -= (motion.Position - _last) * (_across / Size.X);
                    _last = motion.Position;
                    Aim();
                }
                else if (SpotAt(motion.Position) is var over && over != _hover)
                {
                    _hover = over;
                    _marks.QueueRedraw();
                }
                MouseDefaultCursorShape = _dragging ? CursorShape.Drag : _hover >= 0 ? CursorShape.PointingHand : CursorShape.Arrow;
                break;
            default: return;
        }
        AcceptEvent();
    }
}
