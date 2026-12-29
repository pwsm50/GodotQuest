using CampCheck.Game.Content;
using CampCheck.Game.Tracking;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The terrain of the zone with the player on it. Both maps are made of one. The ground is a single quad drawn by a shader, and what lies
/// on it is drawn again only when the tracker has looked around or the view has changed. In between it just slides along.
/// </summary>
internal sealed partial class ZoneMapView : Control
{
    internal readonly record struct Place(string Name, Vector2 At);

    private static readonly Lazy<Texture2D> Glow = new(() => Spot(true)), Bead = new(() => Spot(false)), Paper = new(Cloud);
    internal static Texture2D Grain => Paper.Value;
    private static readonly Color[] Tones = [new("f0b93c"), new("a9c6ff"), new("ef7d61"), new("9fc79a")];
    internal static Color ToneOf(ContactKind kind) => Tones[(int)kind];
    /// <summary>The color of the wisp, for the line to where it leads and for the waypoint.</summary>
    internal static readonly Color Wisp = new("8fe3e8");
    /// <summary>The ring around the player's target.</summary>
    private static readonly Color Aim = new("ff4a3a");
    internal static Texture2D Dot => Glow.Value;

    private readonly ShaderMaterial _paint = new() { Shader = GD.Load<Shader>("res://Shaders/zone_map.gdshader") };
    private readonly ColorRect _ground;
    private readonly Sheet _marks;
    private readonly Sheet _you, _tip, _aim;
    private readonly bool _whole;
    private readonly float _bold;
    private ZoneMap? _map;
    private IReadOnlyList<Place> _places = [];
    private Tracker? _tracker;
    private Waypoint? _waypoint;
    private Tombstones? _tombstones;
    private Func<SpawnedNpc?>? _targeted;
    private string? _aimId;
    private ContactKind _aimKind;
    private int _drawnWaypoint, _drawnTombstones, _exit = -1;
    private Vector2 _center, _drawnCenter, _player; // As ZoneMap.Flat has them.
    private float _yaw, _height, _across = 300, _ring = -1;
    private int _drawnVersion = -1;
    private bool _stale = true, _round;
    private ulong _drawnAt;
    private float _zoom = 1;

    /// <summary>How wide a creature's dot is on the screen, outline included: 4 pixels furthest out, 15 closest in.</summary>
    internal const float SmallestDot = 4, LargestDot = 15;
    /// <summary>How near the pointer must come to a dot, in pixels of the screen. The smallest dots are much too small to hit.</summary>
    private const float Touch = 12;

    /// <summary>The width of a dot in pixels of the screen. Each step of the zoom makes it larger by the same share.</summary>
    internal static float DotPixels(float[] zooms, float zoom)
    {
        float way = MathF.Log(zoom / zooms[0]) / MathF.Log(zooms[^1] / zooms[0]);
        return SmallestDot * MathF.Pow(LargestDot / SmallestDot, Math.Clamp(way, 0, 1));
    }

    // Pixels of the screen for each unit of this control, and a dot's width in those units.
    private float _pixels = 1, _dot = 10;
    /// <summary>A dot's width in pixels of the screen as it is drawn now, for the checks.</summary>
    internal float DotOnScreen => _dot * _pixels;
    private float DotRoom => _dot / 2 + 2;

    // UI Scale, the size of the window and the scale of this map all change what a pixel is.
    private void SizeDots()
    {
        float pixels = (GetViewport().GetFinalTransform() * GetGlobalTransformWithCanvas()).Scale.X;
        if (!(pixels > .01f)) return;
        float dot = DotPixels(_whole ? MapChrome.Zooms : MapChrome.MiniZooms, _zoom) / pixels;
        _pixels = pixels;
        if (MathF.Abs(dot - _dot) < .01f) return;
        _dot = dot;
        _stale = true;
        _aim.QueueRedraw();
    }

    /// <summary>A child that draws what its owner tells it to.</summary>
    private sealed partial class Sheet(Action<Sheet> draw) : Control
    {
        public override void _Draw() => draw(this);
    }

    /// <param name="whole">Zoomed out it shows the whole zone and does not leave it. Otherwise the player stays in the middle.</param>
    internal ZoneMapView(bool whole, float bold = 1)
    {
        _whole = whole;
        _bold = bold;
        MouseFilter = MouseFilterEnum.Ignore;
        ClipContents = true;
        _paint.SetShaderParameter("paper", Paper.Value);
        _ground = new ColorRect { Material = _paint, MouseFilter = MouseFilterEnum.Ignore };
        // The dots can be as small as 4 pixels, far less than their picture.
        _marks = new Sheet(DrawMarks) { MouseFilter = MouseFilterEnum.Ignore, TextureFilter = TextureFilterEnum.LinearWithMipmaps };
        _aim = new Sheet(DrawAim) { MouseFilter = MouseFilterEnum.Ignore, TextureFilter = TextureFilterEnum.LinearWithMipmaps, Visible = false };
        _you = new Sheet(DrawYou) { MouseFilter = MouseFilterEnum.Ignore };
        AddChild(_ground);
        AddChild(_marks);
        AddChild(_aim);
        AddChild(_you);
        AddChild(_tip = new Sheet(DrawTip) { MouseFilter = MouseFilterEnum.Ignore });
        Resized += Arrange;
    }

    // A size set before the control is on screen raises no signal.
    public override void _Ready() => Arrange();

    internal bool HasPlayer { get; private set; }
    internal bool HasMap => _map != null;
    internal float Zoom { get => _zoom; set { _zoom = value; _stale = true; } }
    /// <summary>Times the marks were drawn, for the checks.</summary>
    internal int Redraws { get; private set; }
    /// <summary>Tombstones on the map when the marks were last drawn, for the checks.</summary>
    internal int TombstonesDrawn { get; private set; }

    internal bool Round
    {
        get => _round;
        set { _round = value; Arrange(); }
    }

    internal void SetMap(ZoneMap map, IReadOnlyList<Place> places)
    {
        _map = map;
        _places = places;
        Paint(_paint, map);
        _stale = true;
    }

    /// <summary>Gives the terrain to a material with the map's shader.</summary>
    internal static void Paint(ShaderMaterial on, ZoneMap map)
    {
        on.SetShaderParameter("heights", map.HeightTexture);
        on.SetShaderParameter("ground", map.GroundTexture);
        on.SetShaderParameter("trees", map.TreeTexture);
        on.SetShaderParameter("origin", new Vector2(map.MinX, map.MinZ));
        on.SetShaderParameter("per_pixel", map.PerPixel);
        on.SetShaderParameter("base_height", map.Base);
        on.SetShaderParameter("indoors", map.Indoors);
        on.SetShaderParameter("smooth_land", map.SoftTexture != null);
        if (map.SoftTexture != null)
        {
            on.SetShaderParameter("soft", map.SoftTexture);
            on.SetShaderParameter("shape", map.ShapeTexture!);
            on.SetShaderParameter("liquid", (int)map.Liquid);
        }
        on.SetShaderParameter("ready", true);
    }

    internal void SetTracker(Tracker tracker) => _tracker = tracker;

    internal void SetWaypoint(Waypoint waypoint) => _waypoint = waypoint;

    internal void SetTombstones(Tombstones tombstones) => _tombstones = tombstones;

    /// <summary>Every class sees the creature they have targeted, with or without Tracking.</summary>
    internal void SetTarget(Func<SpawnedNpc?> targeted) => _targeted = targeted;

    /// <summary>Whether the marks are as large as the map, so that Godot does not leave them out at the edge of the screen. For the checks.</summary>
    internal bool MarksFill => _marks.Size.IsEqualApprox(Size) && _tip.Size.IsEqualApprox(Size);

    /// <summary>Where the target is marked on this control, or null when none is. For the checks.</summary>
    internal Vector2? AimSpot => _aim.Visible ? _aim.Position : null;

    // The mark is a control of its own that moves with the creature on every frame, so the other marks need not be drawn again.
    private void TakeAim()
    {
        // Other players are not shown, so that nobody can follow an enemy on the map.
        var target = _targeted?.Invoke() is { IsAlive: true, IsPlayer: false, Unseen: false } npc ? npc : null;
        if (target?.Id != _aimId) (_aimId, _stale) = (target?.Id, true);
        if (target == null) { _aim.Visible = false; return; }
        _aim.Position = OnMap(ZoneMap.Flat(target.WorldX, target.WorldZ));
        _aim.Visible = Shows(_aim.Position, 16 * _bold);
        var kind = _tracker?.KindOf(target) ?? ContactKind.Foe;
        if (kind == _aimKind) return;
        _aimKind = kind;
        _aim.QueueRedraw();
    }

    private void DrawAim(Sheet on)
    {
        float r = 22 * _bold;
        DrawDot(on, Vector2.Zero, _aimKind);
        foreach (var (color, wide) in new[] { (new Color("07090ce6"), 7f), (Aim, 3.4f) })
        {
            on.DrawArc(Vector2.Zero, r, 0, MathF.Tau, 48, color, wide * _bold, true);
            float more = (wide - 3.4f) / 2 * _bold;
            for (int i = 0; i < 4; i++)
            {
                var way = Vector2.Right.Rotated(MathF.PI / 2 * i);
                on.DrawLine(way * (r - 5 * _bold - more), way * (r + 8 * _bold + more), color, wide * _bold, true);
            }
        }
    }

    private void Arrange()
    {
        // Godot leaves out a control whose own rectangle is off the screen, whatever it draws. Without a size that is a single point, and on a
        // map at the top of the screen it left with every step south and took all the dots with it.
        _ground.Size = _marks.Size = _tip.Size = Size;
        _paint.SetShaderParameter("pixels", Size);
        _paint.SetShaderParameter("round_corner", _round ? Size.X / 2 - 1.2f : _whole ? 8f : 14f);
        _paint.SetShaderParameter("shadow", _whole ? .45f : .5f);
        _you.QueueRedraw();
        _stale = true;
    }

    private float _roof = -1;
    /// <summary>1 shows the floors near the player, 0 everything as seen from the sky.</summary>
    internal float Roof { get => _roof; set { if (value != _roof) _paint.SetShaderParameter("roof", _roof = value); } }

    /// <summary>Shows the player where they are now. Called on every frame while the map is on screen.</summary>
    internal void Follow(Vector3 feet, float yaw)
    {
        HasPlayer = true;
        _player = ZoneMap.Flat(feet.X, feet.Z);
        _yaw = yaw;
        _height = feet.Y;
        if (Size.X < 1 || Size.Y < 1) return;
        SizeDots();
        float before = _across;
        // The player has dragged the map. It stays where they left it.
        if (_whole && _map is { } dragged && _look is { } look)
        {
            float full = MathF.Max(dragged.Land.Size.X, dragged.Land.Size.Y * Size.X / Size.Y) * 1.05f;
            _across = full / _zoom;
            _center = look;
        }
        else if (_whole && _map is { } map)
        {
            var land = map.Land;
            float aspect = Size.X / Size.Y;
            float all = MathF.Max(land.Size.X, land.Size.Y * aspect) * 1.05f;
            _across = all / _zoom;
            var half = new Vector2(_across, _across / aspect) / 2;
            var middle = land.GetCenter();
            // Closer in, the view follows the player but stays on the zone.
            var reach = (land.Size * .525f - half).Max(Vector2.Zero);
            _center = _player.Clamp(middle - reach, middle + reach);
        }
        else
        {
            _across = 300 / _zoom;
            _center = _player;
        }
        float ring = _tracker?.Range ?? 0;
        if (ring != _ring) { _ring = ring; _paint.SetShaderParameter("ring", ring); }
        if (ring > 0) _paint.SetShaderParameter("ring_center", _player);
        _paint.SetShaderParameter("center", _center);
        _paint.SetShaderParameter("span", new Vector2(_across, _across * Size.Y / Size.X));
        _paint.SetShaderParameter("viewer", feet.Y);
        TakeAim();
        _you.Position = OnMap(_player);
        _you.Rotation = -yaw - MathF.PI / 2;

        ulong now = Time.GetTicksMsec();
        bool moved = _drawnCenter.DistanceSquaredTo(_center) > .01f || _tracker?.FollowedId != null || _waypoint?.Place != null;
        if (_stale || before != _across || _waypoint != null && _waypoint.Version != _drawnWaypoint || _tombstones != null && _tombstones.Version != _drawnTombstones || _tracker != null && _tracker.Version != _drawnVersion || moved && now - _drawnAt > 100)
        {
            _stale = false;
            _drawnVersion = _tracker?.Version ?? -1;
            _drawnWaypoint = _waypoint?.Version ?? 0;
            _drawnTombstones = _tombstones?.Version ?? 0;
            _drawnCenter = _center;
            _drawnAt = now;
            _marks.QueueRedraw();
        }
        _marks.Position = (_drawnCenter - _center) * (Size.X / _across);
        PointAgain();
    }

    private Vector2? _look, _pointer;
    private readonly List<(float Away, Contact Contact)> _under = new();
    private string _told = "";

    /// <summary>The map was dragged away from the player.</summary>
    internal bool Panned => _look != null;
    internal Vector2 Center => _center;
    internal void Recenter() => _look = null;
    internal void Pan(Vector2 by)
    {
        if (_map is not { } map || Size.X < 1) return;
        var land = map.Land;
        _look = (_center - by * (_across / Size.X)).Clamp(land.Position, land.End);
        _center = _look.Value;
    }

    /// <summary>The creatures under the pointer, nearest to it first.</summary>
    internal IReadOnlyList<(float Away, Contact Contact)> Under => _under;
    internal Contact? Pointed => _under.Count > 0 ? _under[0].Contact : null;
    /// <summary>Where a creature is on this control, for the checks.</summary>
    internal Vector2 SpotOf(Contact c) => OnMap(ZoneMap.Flat(c.X, c.Z));

    /// <summary>Where the pointer is on this control, or null when it is elsewhere.</summary>
    internal void PointAt(Vector2? at)
    {
        _pointer = at;
        PointAgain();
    }

    // Creatures move under a pointer that rests, so this is done on every frame while one is there.
    private void PointAgain()
    {
        if (_pointer == null && _under.Count == 0 && _exit < 0) return;
        _under.Clear();
        int exit = _pointer is { } on ? ExitAt(on) : -1;
        if (exit != _exit) (_exit, _stale) = (exit, true);
        if (_pointer is { } at && _tracker is { CanTrack: true } tracker && Shows(at, 0))
        {
            float reach = MathF.Max(15 * _bold, Touch / _pixels);
            for (int i = 0; i < tracker.Contacts.Count; i++)
            {
                var spot = SpotOf(tracker.Contacts[i]);
                float away = spot.DistanceTo(at);
                if (away <= reach && Shows(spot, DotRoom)) _under.Add((away, tracker.Contacts[i]));
            }
            _under.Sort(static (a, b) => a.Away.CompareTo(b.Away));
        }
        string told = _under.Count == 0 ? "" : string.Join('|', _under.Select(u => u.Contact.Id)) + _pointer;
        if (told == _told) return;
        _told = told;
        _tip.QueueRedraw();
    }

    /// <summary>The way to another zone whose label or mark is under the pointer.</summary>
    internal ZoneMap.Exit? PointedExit => _exit >= 0 && _under.Count == 0 && _map is { } map && _exit < map.Exits.Count ? map.Exits[_exit] : null;
    /// <summary>The middle of the label of a way to another zone, or null where it is not on the map. For the checks.</summary>
    internal Vector2? LabelSpot(int exit) => Labels()[exit] is { } label ? label.Around.GetCenter() : null;
    /// <summary>How many names are written, and how many of those lie on another. For the checks.</summary>
    internal (int Written, int Hidden, int Crossing) LabelsForTest()
    {
        var all = Labels().OfType<Label>().ToArray();
        var written = all.Where(l => l.Written).ToArray();
        return (written.Length, all.Length - written.Length, written.Where((l, i) => written.Skip(i + 1).Any(o => o.Around.Intersects(l.Around))).Count());
    }
    internal Vector2? WaypointSpot => _waypoint?.Place is { } place ? OnMap(ZoneMap.Flat(place.At.X, place.At.Z)) : null;

    /// <summary>Whether a spot on this control is on the waypoint, or on the label of the zone line it stands at.</summary>
    internal bool OnWaypoint(Vector2 at)
    {
        if (WaypointSpot is not { } spot || !Shows(spot, 9 * _bold)) return false;
        if (new Rect2(spot - new Vector2(16, 46) * _bold, new Vector2(32, 56) * _bold).HasPoint(at)) return true;
        return ExitAt(at) is >= 0 and var exit && IsWaypoint(_map!.Exits[exit]);
    }

    /// <summary>Whether the waypoint stands at this zone line.</summary>
    internal bool IsWaypoint(ZoneMap.Exit exit) => _waypoint?.Place is { } place && place.At == exit.At;

    /// <summary>The waypoint for a spot on this control: the floor the map shows there, or the nearest ground. Null when there is none near.</summary>
    internal WaypointPlace? PlaceAt(Vector2 at)
    {
        if (_map is not { } map || Size.X < 1) return null;
        var flat = (at - Size / 2) * (_across / Size.X) + _center;
        if (map.GroundNear(flat.Y, -flat.X, MathF.Max(4, 24 * _bold * _across / Size.X)) is not { } ground) return null;
        // From the sky the highest floor is seen, and under a roof the one nearest to the player.
        float y = _roof > .5f ? ground.Floors.MinBy(f => MathF.Abs(f - _height)) : ground.Floors.Max();
        return new WaypointPlace(new Vector3(ground.At.X, y, ground.At.Y), ground.Floors);
    }

    internal WaypointPlace PlaceOf(ZoneMap.Exit exit) =>
        new(exit.At, _map!.GroundNear(exit.At.X, exit.At.Z, 4)?.Floors ?? [exit.At.Y], Game.Content.ZoneExits.NameOf(exit.To));

    private readonly record struct Label(string Text, Vector2 At, int Size, Rect2 Around, bool Written);

    /// <summary>
    /// The names of the ways to other zones, null for those off the map. A name goes to the side that has room. Where it would lie on another
    /// one on both sides, only its mark is drawn, and the pointer brings the name.
    /// </summary>
    private Label?[] Labels()
    {
        var exits = _map!.Exits;
        var labels = new Label?[exits.Count];
        if (!_whole) return labels;
        int size = (int)(23 * _bold);
        var font = Folio.Typeface(true, true, 0);
        Vector2 Spot(int i) => OnMap(ZoneMap.Flat(exits[i].At.X, exits[i].At.Z));
        Rect2 Mark(Vector2 at) => new(at - Vector2.One * 15 * _bold, Vector2.One * 30 * _bold);
        for (int i = 0; i < labels.Length; i++)
        {
            var at = Spot(i);
            if (!Shows(at, 12 * _bold)) continue;
            string text = "To " + Game.Content.ZoneExits.NameOf(exits[i].To);
            float wide = font.GetStringSize(text, fontSize: size).X;
            bool left = at.X > Size.X * .62f;
            Label? first = null, free = null;
            foreach (bool side in new[] { left, !left })
            {
                var start = new Vector2(side ? at.X - wide - 20 * _bold : at.X + 20 * _bold, at.Y + 8 * _bold);
                var words = new Rect2(start.X, at.Y - 17 * _bold, wide, 34 * _bold);
                var label = new Label(text, start, size, words.Merge(Mark(at)), true);
                first ??= label;
                if (side != left && (start.X < 0 || start.X + wide > Size.X)) continue;
                if (labels.Any(l => l is { } other && other.Around.Intersects(label.Around))) continue;
                if (Enumerable.Range(0, labels.Length).Any(k => k != i && Mark(Spot(k)).Intersects(words))) continue;
                free = label;
                break;
            }
            labels[i] = free ?? first!.Value with { Around = Mark(at), Written = false };
        }
        return labels;
    }

    private int ExitAt(Vector2 at)
    {
        if (!_whole || _map == null || !Shows(at, 0)) return -1;
        // The last label drawn lies on top.
        var labels = Labels();
        for (int i = labels.Length - 1; i >= 0; i--)
            if (labels[i] is { } label && label.Around.HasPoint(at)) return i;
        return -1;
    }

    /// <summary>The names under the pointer. The first is the one a click takes.</summary>
    private void DrawTip(Sheet on)
    {
        if (_under.Count == 0 || _pointer is not { } at) return;
        const int most = 6;
        var font = Folio.Typeface(false, true, 0);
        int size = (int)(23 * _bold), row = (int)(31 * _bold), rows = Math.Min(most, _under.Count);
        string Line(int i) => i == most - 1 && _under.Count > most ? $"and {_under.Count - most + 1} more" : _under[i].Contact.Name;
        float wide = 0;
        for (int i = 0; i < rows; i++) wide = MathF.Max(wide, font.GetStringSize(Line(i), fontSize: size).X);
        var box = new Vector2(wide + 28 * _bold, rows * row + 14 * _bold);
        var corner = at + new Vector2(20, 18) * _bold;
        if (corner.X + box.X > Size.X) corner.X = at.X - box.X - 12 * _bold;
        if (corner.Y + box.Y > Size.Y) corner.Y = at.Y - box.Y - 12 * _bold;
        on.DrawStyleBox(MapChrome.Pill("6d5a38", 10), new Rect2(corner.Max(Vector2.Zero), box));
        for (int i = 0; i < rows; i++)
            on.DrawString(font, corner.Max(Vector2.Zero) + new Vector2(14 * _bold, 7 * _bold + row * (i + .76f)), Line(i), HorizontalAlignment.Left, -1, size, i == 0 ? new Color("fff3cf") : new Color("b9b0a0"));
    }

    private Vector2 OnMap(Vector2 world) => (world - _center) * (Size.X / _across) + Size / 2;

    /// <summary>Whether a spot lies on the map with a little room around it.</summary>
    private bool Shows(Vector2 spot, float room)
    {
        if (_round) return spot.DistanceTo(Size / 2) < Size.X / 2 - room;
        return spot.X > room && spot.Y > room && spot.X < Size.X - room && spot.Y < Size.Y - room;
    }

    private void DrawMarks(Sheet on)
    {
        Redraws++;
        var serif = Folio.Typeface(true, true, 0);
        if (_map != null)
        {
            var labels = Labels();
            // The one under the pointer comes last and lies on top.
            foreach (int i in Enumerable.Range(0, labels.Length).OrderBy(i => i == _exit))
            {
                var exit = _map.Exits[i];
                var at = OnMap(ZoneMap.Flat(exit.At.X, exit.At.Z));
                if (!Shows(at, 12 * _bold)) continue;
                Diamond(on, at, 11 * _bold);
                if (labels[i] is { } label && (label.Written || i == _exit)) Write(on, serif, label.Text, label.At, label.Size, IsWaypoint(exit) ? Wisp : new Color(i == _exit ? "ffe9ad" : "dcd2bd"));
            }
            if (_whole)
                foreach (var place in _places)
                {
                    int size = (int)(29 * _bold);
                    string text = place.Name.ToUpperInvariant();
                    var font = Folio.Typeface(true, true, 3);
                    var at = OnMap(place.At);
                    if (Shows(at, 0)) Write(on, font, text, at + new Vector2(-font.GetStringSize(text, fontSize: size).X / 2, 62 * _bold), size, new Color(Folio.Gold));
                }
        }
        var goal = WaypointSpot;
        if (goal is { } there && _tracker?.Followed == null) DrawLead(on, OnMap(_player), there);
        if (_tracker is { CanTrack: true } tracker) DrawContacts(on, tracker, serif);
        TombstonesDrawn = 0;
        if (_tombstones is { } graves)
            foreach (var grave in graves.Places)
            {
                var foot = OnMap(ZoneMap.Flat(grave.X, grave.Z));
                if (!Shows(foot, 9 * _bold)) continue;
                DrawTombstone(on, foot);
                TombstonesDrawn++;
            }
        if (goal is { } pin && Shows(pin, 9 * _bold)) DrawPin(on, pin);
    }

    /// <summary>The player's own corpse, a tombstone that stands on the place.</summary>
    private void DrawTombstone(Sheet on, Vector2 foot)
    {
        void Slab(float grow, Color color)
        {
            float half = 12 * _bold + grow, shoulder = -21 * _bold;
            var points = new List<Vector2> { foot + new Vector2(half, 3 * _bold + grow), foot + new Vector2(-half, 3 * _bold + grow) };
            for (int i = 0; i <= 14; i++) points.Add(foot + new Vector2(0, shoulder) + Vector2.Left.Rotated(MathF.PI * i / 14) * half);
            on.DrawColoredPolygon([.. points], color);
        }
        Slab(3 * _bold, new Color("07090ce6"));
        Slab(0, new Color("c9ced6"));
        var cut = new Color("3a414c");
        on.DrawLine(foot + new Vector2(0, -27) * _bold, foot + new Vector2(0, -7) * _bold, cut, 3.6f * _bold);
        on.DrawLine(foot + new Vector2(-6, -20) * _bold, foot + new Vector2(6, -20) * _bold, cut, 3.6f * _bold);
    }

    /// <summary>The waypoint, a pin whose tip is on the place.</summary>
    private void DrawPin(Sheet on, Vector2 tip)
    {
        void Shape(float grow, Color color)
        {
            var head = tip + new Vector2(0, -30) * _bold;
            float r = 13 * _bold + grow;
            on.DrawColoredPolygon([head + new Vector2(-r * .92f, r * .4f), head + new Vector2(r * .92f, r * .4f), tip + new Vector2(0, grow * 1.6f)], color);
            on.DrawCircle(head, r, color, true, -1, true);
        }
        Shape(3 * _bold, new Color("071418e6"));
        Shape(0, Wisp);
        on.DrawCircle(tip + new Vector2(0, -30) * _bold, 5.5f * _bold, new Color("0d2a30"), true, -1, true);
    }

    private void DrawDot(Sheet on, Vector2 at, ContactKind kind) => on.DrawTextureRect(Bead.Value, new Rect2(at - Vector2.One * _dot / 2, Vector2.One * _dot), false, ToneOf(kind));

    private void DrawContacts(Sheet on, Tracker tracker, Font serif)
    {
        if (tracker.Followed is { } followed) DrawLead(on, OnMap(_player), OnMap(ZoneMap.Flat(followed.X, followed.Z)));
        var contacts = tracker.Contacts;
        for (int i = contacts.Count - 1; i >= 0; i--)
        {
            var c = contacts[i];
            // The target has a dot of its own.
            if (c.Id == _aimId) continue;
            var at = OnMap(ZoneMap.Flat(c.X, c.Z));
            if (Shows(at, DotRoom)) DrawDot(on, at, c.Kind);
        }
        if (tracker.Followed is not { } chosen) return;
        var spot = OnMap(ZoneMap.Flat(chosen.X, chosen.Z));
        if (!Shows(spot, 9 * _bold)) return;
        // The ring keeps its size, so that it is found at every zoom.
        DrawDot(on, spot, chosen.Kind);
        on.DrawArc(spot, 17 * _bold, 0, MathF.Tau, 40, new Color("fff3cf"), 2.4f * _bold, true);
        if (_whole) Write(on, serif, chosen.Name, spot + new Vector2(24 * _bold, 8 * _bold), (int)(23 * _bold), new Color("fff3cf"));
    }

    /// <summary>The line from the player to the creature they follow or to their waypoint. It ends at the rim when that is beyond it.</summary>
    private void DrawLead(Sheet on, Vector2 from, Vector2 to)
    {
        var way = to - from;
        float length = way.Length();
        if (length < 4) return;
        way /= length;
        float end = length;
        if (!Shows(to, 9 * _bold))
        {
            float low = 0;
            for (int i = 0; i < 14; i++)
            {
                float middle = (low + end) / 2;
                if (Shows(from + way * middle, 9 * _bold)) low = middle; else end = middle;
            }
        }
        var tip = from + way * end;
        on.DrawLine(from, tip, new Color(0, 0, 0, .45f), 6 * _bold, true);
        on.DrawLine(from, tip, Wisp, 2.6f * _bold, true);
        if (end >= length) return;
        var side = way.Orthogonal() * 7 * _bold;
        on.DrawColoredPolygon([tip, tip - way * 14 * _bold + side, tip - way * 14 * _bold - side], Wisp);
    }

    private static void Diamond(Sheet on, Vector2 at, float r)
    {
        Vector2[] Square(float s) => [at + new Vector2(0, -s), at + new Vector2(s, 0), at + new Vector2(0, s), at + new Vector2(-s, 0), at + new Vector2(0, -s)];
        on.DrawColoredPolygon(Square(r + 2)[..4], new Color("0b0c10dd"));
        on.DrawPolyline(Square(r), new Color("e3b968"), r * .2f, true);
        on.DrawColoredPolygon(Square(r * .36f)[..4], new Color("f6d68b"));
    }

    private static void Write(Sheet on, Font font, string text, Vector2 at, int size, Color color)
    {
        on.DrawStringOutline(font, at, text, HorizontalAlignment.Left, -1, size, Math.Max(4, size / 4), new Color("05070ae0"));
        on.DrawString(font, at, text, HorizontalAlignment.Left, -1, size, color);
    }

    private void DrawYou(Sheet on)
    {
        // The view opens towards where the player looks.
        const int rays = 10;
        float far = 110 * _bold;
        for (int i = 0; i < rays; i++)
        {
            Vector2 At(int k) => Vector2.Up.Rotated((k / (float)rays - .5f) * 1.0f) * far;
            on.DrawPolygon([Vector2.Zero, At(i), At(i + 1)], [new Color(.85f, .94f, 1, .34f), new Color(.85f, .94f, 1, 0), new Color(.85f, .94f, 1, 0)]);
        }
        on.DrawCircle(Vector2.Zero, 25 * _bold, new Color(.72f, .84f, .92f, .22f), true, -1, true);
        float s = 1.25f * _bold;
        Vector2[] arrow = [new Vector2(0, -19) * s, new Vector2(12, 13) * s, new Vector2(0, 6) * s, new Vector2(-12, 13) * s];
        on.DrawColoredPolygon(arrow, new Color("d9ecfa"));
        on.DrawPolyline([.. arrow, arrow[0]], new Color("0c1622"), 3.2f * _bold, true);
    }

    private static ImageTexture Spot(bool lit)
    {
        const int side = 96;
        var bytes = new byte[side * side * 4];
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                float d = new Vector2(x + .5f - side / 2f, y + .5f - side / 2f).Length() / (side / 2f);
                // A bright dot with a dark rim, in a soft light of its own color or filling the whole picture.
                if (!lit) d *= .56f;
                float core = 1 - (lit ? Mathf.SmoothStep(.36f, .41f, d) : Mathf.SmoothStep(.44f, .48f, d)), rim = 1 - Mathf.SmoothStep(.50f, .56f, d), halo = lit ? (1 - Mathf.SmoothStep(.5f, .96f, d)) * .30f : 0;
                float value = Mathf.Lerp(Mathf.Lerp(1, .06f, rim), 1, core), alpha = MathF.Max(halo, rim * .92f);
                int i = (y * side + x) * 4;
                bytes[i] = bytes[i + 1] = bytes[i + 2] = (byte)(value * 255);
                bytes[i + 3] = (byte)(alpha * 255);
            }
        var image = Image.CreateFromData(side, side, false, Image.Format.Rgba8, bytes);
        image.GenerateMipmaps();
        return EngineWork.Texture(image);
    }

    private static ImageTexture Cloud()
    {
        using var noise = new FastNoiseLite { Seed = 5, Frequency = .012f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 3 };
        var image = noise.GetSeamlessImage(256, 256);
        image.GenerateMipmaps();
        return EngineWork.Texture(image);
    }
}
