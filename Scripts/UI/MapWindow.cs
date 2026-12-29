using CampCheck.Game.Tracking;
using CampCheck.World;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The full map. Those who can track also get the list of what is near.</summary>
internal sealed partial class MapWindow : Control, ILook
{
    private const int Wide = 2400, High = 1352, Top = 194, Deep = High - 78 - Top - 26, ListTop = 262;
    private const int SmallWide = 594, SmallHigh = 1190;
    private readonly Control _win, _small;
    private readonly Label _badge, _detail, _zoom, _place, _count, _smallWho, _offNote, _kindNote;
    private readonly Panel _frame, _side;
    private readonly Control _chrome;
    private readonly Button _in, _out, _fold, _track, _center;
    private readonly MapPad _pad;
    private readonly LineEdit _search;
    private readonly Control _listArea;
    private readonly (ContactKind Kind, Button Button)[] _kinds;
    private readonly (ContactOrder Order, string Name, Button Button)[] _orders;
    private bool _folded, _able, _off;
    private int _skill = -1;
    private readonly ContactList _list;
    private readonly string _city;
    private float _range = -1;
    private int _counted = -1;
    private ulong _told;
    private Tracker? _tracker;
    private KeptChoices? _kept;
    private readonly Panel _menu;
    private readonly Button _setWaypoint;
    private WaypointPlace? _wanted;

    internal ZoneMapView View { get; }
    internal LineEdit Search => _search;
    internal Button CenterButton => _center;
    internal Button FoldButton => _fold;
    internal Button KindButton(ContactKind kind) => _kinds.First(k => k.Kind == kind).Button;
    internal Button OrderButton(ContactOrder order) => _orders.First(o => o.Order == order).Button;
    /// <summary>Only the tracking list is left of the window.</summary>
    internal bool Folded => _small.Visible;
    internal Control SmallCard => _small;
    internal ContactList List => _list;
    internal bool ListShown => _side.Visible;
    internal string CountText => _count.Text;
    internal Control Card => _win;
    internal event Action<string?>? Picked;
    /// <summary>A place chosen for the waypoint, or null to clear it.</summary>
    internal event Action<WaypointPlace?>? WaypointPicked;
    internal event Action? NoGround;
    internal Button WaypointButton => _setWaypoint;

    internal MapWindow(CanvasLayer layer, string zone, string city, Action close)
    {
        Name = "WorldMap";
        Visible = false;
        MouseFilter = MouseFilterEnum.Ignore;
        layer.AddChild(this);
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _city = city;
        _win = Window(this, Wide, High, "MAP", "", "compass", close, out _badge, out _, "");
        var name = Txt(_win, zone, 158, 95, 900, 42, 25, White, bold: true);
        int x = 158 + (int)name.GetThemeFont("font").GetStringSize(zone, fontSize: 25).X + 2;
        _detail = Txt(_win, "", x, 95, Wide - 860 - x, 42, 24, Muted, space: 1);
        _fold = Btn(_win, "Hide map", Wide - 836, 54, 192, 60, () => Fold(true), size: 22);
        _frame = Box(_win, 48, Top, Wide - 96, Deep, "0a0c12", "241f19", 22);
        View = At(_frame, new ZoneMapView(whole: true, 1.12f), 22, 22, 100, 100);
        _pad = At(_frame, new MapPad(View), 22, 22, 100, 100);
        _pad.Picked += id => Picked?.Invoke(id == _tracker?.FollowedId ? null : id);
        _pad.PickedExit += exit => WaypointPicked?.Invoke(View.IsWaypoint(exit) ? null : View.PlaceOf(exit));
        _pad.RightClicked += OpenMenu;
        _chrome = At(_frame, new Control { MouseFilter = MouseFilterEnum.Ignore }, 0, 0, 100, 100);
        var north = At(_chrome, new Panel { MouseFilter = MouseFilterEnum.Ignore }, 44, 44, 52, 68);
        north.AddThemeStyleboxOverride("panel", MapChrome.Pill("6d5a38", 14));
        Txt(north, "▲", 0, 6, 52, 22, 15, Gold, align: Center);
        Txt(north, "N", 0, 24, 52, 40, 27, Gold, true, Center);
        _center = Btn(_chrome, "Center on me", 44, 124, 178, 54, () => View.Recenter(), size: 21);
        _center.AddThemeStyleboxOverride("normal", MapChrome.Pill("6d5a38", 14));
        _center.AddThemeColorOverride("font_color", new Color(Gold));
        _center.Visible = false;
        VisibilityChanged += () => { if (!Visible) { View.Recenter(); _menu!.Hide(); } };
        _zoom = MapChrome.ZoomBadge(_chrome, 0, 0, 168, 52, 1);
        _in = MapChrome.Button(_chrome, "+", 0, 0, 60, () => ZoomBy(1));
        _out = MapChrome.Button(_chrome, "−", 0, 0, 60, () => ZoomBy(-1));

        _menu = Box(_frame, 0, 0, 236, 72, "101219f5", "6d5a38", 14);
        _menu.MouseFilter = MouseFilterEnum.Stop;
        _menu.Visible = false;
        _setWaypoint = Btn(_menu, "Set Waypoint", 8, 8, 220, 56, () =>
        {
            _menu.Hide();
            if (_wanted is { } place) WaypointPicked?.Invoke(place);
            else NoGround?.Invoke();
        }, size: 23);

        _side = Box(_win, 1784, Top, 570, Deep, "0a0c12", "241f19", 22);
        Txt(_side, "NEARBY", 27, 14, 180, 56, 28, "efca7c", true, space: 4);
        _count = Txt(_side, "", 200, 16, 292, 52, 22, "a79d8c", align: Folio.Right);
        _track = MapChrome.TrackButton(_side, 506, 16, 50, () => _tracker?.Turn(_tracker.Off));
        Rule(_side, 2, 76, 566);
        _offNote = Txt(_side, "Tracking is off. Press the footprints to look for tracks again.", 60, 300, 450, 120, 25, Muted, align: Center, wrap: true);
        _listArea = At(_side, new Control { MouseFilter = MouseFilterEnum.Ignore }, 0, 0, 570, Deep);
        _search = At(_listArea, new LineEdit { ClearButtonEnabled = true }, 14, 88, 542, 56);
        Field(_search, 22);
        _search.AddThemeStyleboxOverride("read_only", _search.GetThemeStylebox("normal"));
        _search.AddThemeColorOverride("font_uneditable_color", new Color("cdc5b5"));
        _kindNote = Txt(_listArea, $"Kinds of creature: needs Tracking {TrackingRules.KindSkill}", 14, 154, 542, 48, 21, "827866", align: Center);
        _search.TextChanged += text => Refilter(f => f.Text = text);
        _kinds = new[] { (ContactKind.Beast, "Beasts"), (ContactKind.Foe, "Foes"), (ContactKind.Undead, "Undead"), (ContactKind.Folk, "Folk") }
            .Select((k, i) => (k.Item1, Btn(_listArea, k.Item2, 14 + i * 137, 154, 131, 48, () => Refilter(f => f.Toggle(k.Item1)), size: 21))).ToArray();
        _orders = new[] { (ContactOrder.Name, "Name", 60, 190), (ContactOrder.Level, "Level", 326, 92), (ContactOrder.Distance, "Distance", 414, 122) }
            .Select(o => (o.Item1, o.Item2, Btn(_listArea, "", o.Item3, 212, o.Item4, 42, () => Refilter(f => f.SortBy(o.Item1)), size: 20))).ToArray();
        foreach (var (order, _, button) in _orders)
        {
            foreach (string state in new[] { "normal", "hover", "pressed", "disabled" }) button.AddThemeStyleboxOverride(state, new StyleBoxEmpty());
            button.Alignment = order == ContactOrder.Name ? HorizontalAlignment.Left : HorizontalAlignment.Right;
        }
        var scroll = Scroll(_listArea, 8, ListTop, 554, Deep - ListTop - 12, out var holder, 0);
        _list = new ContactList(scroll) { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _list.Picked += id => Picked?.Invoke(id);
        holder.AddChild(_list);

        // The window that is left when the map is hidden. It has a place and a size of its own.
        _small = Box(this, 0, 0, SmallWide, SmallHigh, "101219", "433a2c", 24);
        _small.Visible = false;
        _ = new FloatingPanel(this, _small, "TrackingList", .75f, new Vector2(.78f, .5f));
        Txt(_small, "TRACKING", 30, 14, 290, 50, 32, Gold, true, space: 4);
        _smallWho = Txt(_small, "", 30, 60, 300, 32, 20, Muted);
        Btn(_small, "Show map", 334, 24, 160, 54, () => Fold(false), size: 21);
        Btn(_small, "×", SmallWide - 84, 24, 54, 54, close, size: 28);
        _folded = MapChrome.Chosen("folded");

        Txt(_win, "POSITION", Wide - 760, High - 72, 340, 62, 22, "d3ac5c", bold: true, align: Folio.Right, space: 3);
        _place = Txt(_win, "", Wide - 404, High - 72, 340, 62, 23, "b9b0a0", align: Folio.Right);
        SetZoom(1);
        Fit(0);
        Unlock(0);
    }

    internal void SetTracker(Tracker tracker)
    {
        _tracker = tracker;
        View.SetTracker(tracker);
        var filter = tracker.Filter;
        _kept = new KeptChoices("map", () => { ShowFilter(); ShowList(true); })
            .Number("zoom", () => View.Zoom, v => SetZoom((float)v), MapChrome.Zooms[0], MapChrome.Zooms[^1])
            .Option("order", () => filter.Order, v => filter.SortBy(v, filter.Reversed)).Flag("reversed", () => filter.Reversed, v => filter.SortBy(filter.Order, v));
        foreach (var kind in Enum.GetValues<ContactKind>()) _kept.Flag(kind.ToString(), () => filter.Shows(kind), v => filter.Show(kind, v));
        _kept.Read();
    }

    internal void SetWho(string name, int level, string profession)
    {
        _badge.Text = $"{name}   ·   Level {level} {profession}";
        _smallWho.Text = $"{name}, level {level} {profession}";
    }

    /// <summary>A right click takes the waypoint away, and anywhere else offers to set it there.</summary>
    private void OpenMenu(Vector2 at)
    {
        _menu.Hide();
        if (!View.HasMap) return;
        if (View.OnWaypoint(at)) { WaypointPicked?.Invoke(null); return; }
        _wanted = View.PointedExit is { } exit ? View.PlaceOf(exit) : View.PlaceAt(at);
        _menu.Position = (_pad.Position + at + Vector2.One * 4).Clamp(Vector2.Zero, _frame.Size - _menu.Size);
        _menu.Show();
    }

    public void ReadLook()
    {
        _folded = MapChrome.Chosen("folded");
        Fit(_range);
        _kept?.Read();
    }

    private void Fold(bool folded)
    {
        _menu.Hide();
        _folded = folded;
        MapChrome.Choose("folded", folded);
        Fit(_range);
    }

    private void Refilter(Action<ContactFilter> change)
    {
        if (_tracker == null) return;
        change(_tracker.Filter);
        ShowFilter();
        ShowList(true);
        _kept?.Keep();
    }

    private void ShowList(bool changed)
    {
        if (_tracker is not { CanTrack: true } tracker) return;
        _counted = tracker.Version;
        _list.Show(tracker, changed);
        _count.Text = _list.Rows.Count < tracker.Contacts.Count ? $"{_list.Rows.Count} of {tracker.Contacts.Count} shown" : $"{tracker.Contacts.Count} of {tracker.Living} within {tracker.Range:0} m";
    }

    /// <summary>Opens or closes the parts of the list that need skill.</summary>
    private void Unlock(int skill)
    {
        _skill = skill;
        bool search = skill >= TrackingRules.SearchSkill;
        _search.Editable = search;
        _search.MouseFilter = search ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore;
        _search.PlaceholderText = search ? "Search by name" : $"Search: needs Tracking {TrackingRules.SearchSkill}";
        _search.Modulate = search ? Colors.White : new Color(1, 1, 1, .55f);
        if (!search && _search.HasFocus()) _search.ReleaseFocus();
        foreach (var (_, button) in _kinds)
        {
            button.Visible = skill >= TrackingRules.KindSkill;
            button.TooltipText = "Show or hide these";
        }
        foreach (var (_, _, button) in _orders)
        {
            button.Disabled = skill < TrackingRules.SortSkill;
            button.TooltipText = button.Disabled ? $"Sorting needs Tracking {TrackingRules.SortSkill}" : "";
        }
        _kindNote.Visible = skill < TrackingRules.KindSkill;
        ShowFilter();
        _counted = -1;
    }

    private void ShowFilter()
    {
        var filter = _tracker?.Filter;
        foreach (var (kind, button) in _kinds)
        {
            bool on = filter?.Shows(kind) != false;
            Mark(button, on);
            button.AddThemeColorOverride("font_color", on ? ZoneMapView.ToneOf(kind) : new Color("6f685c"));
        }
        foreach (var (order, name, button) in _orders)
        {
            bool on = filter != null && !button.Disabled && filter.Order == order;
            button.Text = on ? $"{name} {(filter!.Reversed ? "▼" : "▲")}" : name;
            button.AddThemeColorOverride("font_color", new Color(on ? Gold : "a79d8c"));
        }
    }

    /// <summary>The map takes the whole window for those who cannot track, and only those who can may hide it.</summary>
    private void Fit(float range)
    {
        _range = range;
        bool tracks = range > 0, small = _able && _folded;
        _side.Visible = _fold.Visible = _able;
        _listArea.Visible = tracks;
        _offNote.Visible = !tracks;
        if (!tracks) _count.Text = "";
        var home = small ? _small : _win;
        if (_side.GetParent() != home) _side.Reparent(home, false);
        _side.Position = small ? new Vector2(12, 104) : new Vector2(1784, Top);
        _win.Visible = !small;
        _small.Visible = small;
        int wide = _able ? 1710 : Wide - 96;
        _frame.Size = new Vector2(wide, Deep);
        _pad.Size = View.Size = new Vector2(wide - 44, Deep - 44);
        _zoom.GetParent<Control>().Position = new Vector2(wide - 212, 44);
        _in.Position = new Vector2(wide - 104, Deep - 174);
        _out.Position = new Vector2(wide - 104, Deep - 104);
        string reach = $"{range:0} m";
        string city = _city.Length > 0 ? $"  ·  {_city}" : "";
        _detail.Text = tracks ? $"{city}  ·  creatures within {reach} of you are shown" : city;
        _counted = -1;
    }

    internal void Follow(Vector3 feet, float yaw, Vector3 server)
    {
        float range = _tracker?.Range ?? 0;
        bool able = _tracker?.Able == true, off = _tracker?.Off == true;
        if (range != _range || able != _able || off != _off)
        {
            (_able, _off) = (able, off);
            MapChrome.ShowTracking(_track, !off);
            Fit(range);
        }
        if (_tracker != null && _tracker.Skill != _skill) Unlock(_tracker.Skill);
        if (_win.Visible)
        {
            View.Follow(feet, yaw);
            if (_center.Visible != View.Panned) _center.Visible = View.Panned;
        }
        ulong now = Time.GetTicksMsec();
        if (now - _told < 200) return;
        _told = now;
        _place.Text = $"{MapChrome.Position(server)}  ·  Facing {MapChrome.Facing(yaw)}";
        if (_tracker is { CanTrack: true } tracker && _counted != tracker.Version) ShowList(false);
    }

    private void ZoomBy(int way)
    {
        SetZoom(MapChrome.Step(MapChrome.Zooms, View.Zoom, way));
        _kept?.Keep();
    }

    private void SetZoom(float zoom)
    {
        View.Zoom = zoom;
        _zoom.Text = MapChrome.Text(zoom);
        _in.Disabled = zoom >= MapChrome.Zooms[^1];
        _out.Disabled = zoom <= MapChrome.Zooms[0];
    }

    // The hotbar has - and = too, so the keys belong to the map only while the pointer is on it.
    public override void _Input(InputEvent input)
    {
        if (_menu.IsVisibleInTree() && input is InputEventMouseButton { Pressed: true } press && !_menu.GetGlobalRect().HasPoint(press.Position))
        {
            _menu.Hide();
            // Like in any menu, a click beside it only closes it.
            if (press.ButtonIndex == MouseButton.Left && GetViewport().GuiGetHoveredControl() == _pad) { GetViewport().SetInputAsHandled(); return; }
        }
        if (!_win.IsVisibleInTree() || GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit) return;
        int way = input switch
        {
            InputEventKey { Pressed: true, Keycode: Key.Equal or Key.Plus or Key.KpAdd } => 1,
            InputEventKey { Pressed: true, Keycode: Key.Minus or Key.KpSubtract } => -1,
            InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp } => 1,
            InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown } => -1,
            _ => 0
        };
        if (way == 0) return;
        var on = GetViewport().GuiGetHoveredControl();
        if (on == null || on != _win && !_win.IsAncestorOf(on)) return;
        if (input is InputEventMouse && _side.Visible && _side.GetGlobalRect().HasPoint(GetViewport().GetMousePosition())) return;
        ZoomBy(way);
        GetViewport().SetInputAsHandled();
    }
}

/// <summary>Takes the pointer on the full map: a drag moves the map, a click takes the creature or the zone line under it.</summary>
internal sealed partial class MapPad : Control
{
    private const float DragFrom = 5;
    private readonly ZoneMapView _view;
    private Vector2 _pressed, _last;
    private bool _down, _dragging;
    internal event Action<string>? Picked;
    internal event Action<ZoneMap.Exit>? PickedExit;
    internal event Action<Vector2>? RightClicked;

    internal MapPad(ZoneMapView view)
    {
        _view = view;
        MouseFilter = MouseFilterEnum.Stop;
        MouseExited += () => { if (!_dragging) _view.PointAt(null); };
        VisibilityChanged += () => { (_down, _dragging) = (false, false); _view.PointAt(null); };
    }

    public override void _GuiInput(InputEvent input)
    {
        if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left } button)
        {
            if (button.Pressed) (_down, _dragging, _pressed, _last) = (true, false, button.Position, button.Position);
            else
            {
                if (_down && !_dragging && _view.Pointed is { } c) Picked?.Invoke(c.Id);
                else if (_down && !_dragging && _view.PointedExit is { } exit) PickedExit?.Invoke(exit);
                (_down, _dragging) = (false, false);
                _view.PointAt(button.Position);
            }
            Shape();
            AcceptEvent();
        }
        if (input is InputEventMouseButton { ButtonIndex: MouseButton.Right } right)
        {
            if (right.Pressed && !_dragging)
            {
                _view.PointAt(right.Position);
                RightClicked?.Invoke(right.Position);
            }
            AcceptEvent();
        }
        if (input is not InputEventMouseMotion motion) return;
        // The button can be let go outside of the game.
        if ((motion.ButtonMask & MouseButtonMask.Left) == 0) (_down, _dragging) = (false, false);
        if (_down && !_dragging && motion.Position.DistanceTo(_pressed) >= DragFrom / GetGlobalTransform().Scale.X) _dragging = true;
        if (_dragging)
        {
            _view.PointAt(null);
            _view.Pan(motion.Position - _last);
            _last = motion.Position;
        }
        else if (!_down) _view.PointAt(motion.Position);
        Shape();
        AcceptEvent();
    }

    private void Shape()
    {
        var shape = _dragging ? CursorShape.Drag : _view.Pointed != null || _view.PointedExit != null ? CursorShape.PointingHand : CursorShape.Arrow;
        if (MouseDefaultCursorShape is CursorShape.Drag or CursorShape.PointingHand or CursorShape.Arrow && MouseDefaultCursorShape != shape) MouseDefaultCursorShape = shape;
    }
}

/// <summary>What the tracker found, drawn as one control. Hundreds of rows would otherwise be thousands of labels.</summary>
internal sealed partial class ContactList : Control
{
    internal const int RowHeight = 60;
    private readonly ScrollContainer _scroll;
    private readonly List<Contact> _rows = new(256), _wanted = new(256);
    private readonly Dictionary<string, int> _index = new();
    private string? _chosen;
    private int _hover = -1;
    internal event Action<string?>? Picked;
    internal IReadOnlyList<Contact> Rows => _rows;

    internal ContactList(ScrollContainer scroll)
    {
        _scroll = scroll;
        MouseFilter = MouseFilterEnum.Pass;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        scroll.GetVScrollBar().ValueChanged += _ => QueueRedraw();
        MouseExited += () => { _hover = -1; QueueRedraw(); };
    }

    /// <param name="changed">The player asked for another order or other creatures, so every row may move.</param>
    internal void Show(Tracker tracker, bool changed)
    {
        _chosen = tracker.FollowedId;
        var found = _wanted;
        tracker.Filter.Apply(tracker.Contacts, tracker.Skill, found);
        if (!changed && _hover >= 0 && _rows.Count > 0)
        {
            // Rows keep their places under the pointer, so that a click never lands on another creature.
            _index.Clear();
            for (int i = 0; i < found.Count; i++) _index[found[i].Id] = i;
            for (int i = _rows.Count - 1; i >= 0; i--)
                if (_index.Remove(_rows[i].Id, out int at)) _rows[i] = found[at];
                else _rows.RemoveAt(i);
            foreach (int at in _index.Values.Order()) _rows.Add(found[at]);
        }
        else
        {
            _rows.Clear();
            for (int i = 0; i < found.Count; i++) _rows.Add(found[i]);
        }
        float high = _rows.Count * RowHeight;
        if (CustomMinimumSize.Y != high) CustomMinimumSize = new Vector2(0, high);
        QueueRedraw();
    }

    public override void _Draw()
    {
        var plain = Skin.Face(false);
        int first = Math.Max(0, _scroll.ScrollVertical / RowHeight), last = Math.Min(_rows.Count, (int)((_scroll.ScrollVertical + _scroll.Size.Y) / RowHeight) + 1);
        for (int i = first; i < last; i++)
        {
            var c = _rows[i];
            float y = i * RowHeight;
            bool chosen = c.Id == _chosen;
            if (chosen || i == _hover) DrawRect(new Rect2(6, y + 3, Size.X - 20, RowHeight - 6), Skin.RowMark(chosen));
            if (chosen) DrawRect(new Rect2(6, y + 3, 5, RowHeight - 6), Skin.Lines(Gold));
            DrawTextureRect(ZoneMapView.Dot, new Rect2(16, y + 11, 38, 38), false, ZoneMapView.ToneOf(c.Kind));
            DrawString(plain, new Vector2(60, y + 39), c.Name, HorizontalAlignment.Left, 292, 25, Skin.Ink(chosen ? Gold : "d9d2c4"));
            DrawString(plain, new Vector2(362, y + 38), $"Lvl {c.Level}", HorizontalAlignment.Left, 80, 22, Skin.Ink("8d8475"));
            DrawString(plain, new Vector2(Size.X - 136, y + 38), $"{c.Distance:0} m", HorizontalAlignment.Right, 110, 22, Skin.Ink("9e9585"));
        }
    }

    private int RowAt(Vector2 at) => (int)(at.Y / RowHeight) is var i && i >= 0 && i < _rows.Count ? i : -1;

    public override void _GuiInput(InputEvent input)
    {
        if (input is InputEventMouseMotion move && RowAt(move.Position) is var row && row != _hover) { _hover = row; QueueRedraw(); }
        if (input is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click || RowAt(click.Position) is not (>= 0 and var hit)) return;
        // A second click lets go of it.
        Picked?.Invoke(_rows[hit].Id == _chosen ? null : _rows[hit].Id);
        AcceptEvent();
    }
}
