using CampCheck.Game.Tracking;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The full map. Those who can track also get the list of what is near.</summary>
internal sealed partial class MapWindow : Control
{
    private const int Wide = 2400, High = 1352, Top = 194, Deep = High - 78 - Top - 26;
    private readonly Control _win;
    private readonly Label _badge, _detail, _zoom, _foot, _place, _count;
    private readonly Panel _frame, _side;
    private readonly Control _chrome;
    private readonly Button _in, _out;
    private readonly ContactList _list;
    private readonly string _city;
    private float _range = -1;
    private int _counted = -1;
    private ulong _told;
    private Tracker? _tracker;

    internal ZoneMapView View { get; }
    internal ContactList List => _list;
    internal bool ListShown => _side.Visible;
    internal string CountText => _count.Text;
    internal Control Card => _win;
    internal event Action<string?>? Picked;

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
        _detail = Txt(_win, "", x, 95, Wide - 640 - x, 42, 24, Muted, space: 1);
        _frame = Box(_win, 48, Top, Wide - 96, Deep, "0a0c12", "241f19", 22);
        View = At(_frame, new ZoneMapView(whole: true, 1.12f), 22, 22, 100, 100);
        _chrome = At(_frame, new Control { MouseFilter = MouseFilterEnum.Ignore }, 0, 0, 100, 100);
        var north = At(_chrome, new Panel { MouseFilter = MouseFilterEnum.Ignore }, 44, 44, 52, 68);
        north.AddThemeStyleboxOverride("panel", MapChrome.Pill("6d5a38", 14));
        Txt(north, "▲", 0, 6, 52, 22, 15, Gold, align: Center);
        Txt(north, "N", 0, 24, 52, 40, 27, Gold, true, Center);
        _zoom = MapChrome.ZoomBadge(_chrome, 0, 0, 168, 52, 1);
        _in = MapChrome.Button(_chrome, "+", 0, 0, 60, () => ZoomBy(1));
        _out = MapChrome.Button(_chrome, "−", 0, 0, 60, () => ZoomBy(-1));

        _side = Box(_win, 1784, Top, 570, Deep, "0a0c12", "241f19", 22);
        Txt(_side, "NEARBY", 27, 14, 240, 56, 28, "efca7c", true, space: 4);
        _count = Txt(_side, "", 230, 16, 313, 52, 22, "a79d8c", align: Folio.Right);
        Rule(_side, 2, 76, 566);
        var scroll = Scroll(_side, 8, 86, 554, Deep - 98, out var holder, 0);
        _list = new ContactList(scroll) { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _list.Picked += id => Picked?.Invoke(id);
        holder.AddChild(_list);

        _foot = Txt(_win, "", 54, High - 72, 1300, 62, 23, Muted);
        Txt(_win, "POSITION", Wide - 760, High - 72, 340, 62, 22, "d3ac5c", bold: true, align: Folio.Right, space: 3);
        _place = Txt(_win, "", Wide - 404, High - 72, 340, 62, 23, "b9b0a0", align: Folio.Right);
        SetZoom(1);
        Fit(0);
    }

    internal void SetTracker(Tracker tracker)
    {
        _tracker = tracker;
        View.SetTracker(tracker);
    }

    internal void SetWho(string name, int level, string profession) => _badge.Text = $"{name}   ·   Level {level} {profession}";

    /// <summary>The map takes the whole window for those who cannot track.</summary>
    private void Fit(float range)
    {
        _range = range;
        bool tracks = range > 0;
        _side.Visible = tracks;
        int wide = tracks ? 1710 : Wide - 96;
        _frame.Size = new Vector2(wide, Deep);
        View.Size = new Vector2(wide - 44, Deep - 44);
        _zoom.GetParent<Control>().Position = new Vector2(wide - 212, 44);
        _in.Position = new Vector2(wide - 104, Deep - 174);
        _out.Position = new Vector2(wide - 104, Deep - 104);
        string reach = $"{range:0} m";
        string city = _city.Length > 0 ? $"  ·  {_city}" : "";
        _detail.Text = tracks ? $"{city}  ·  creatures within {reach} of you are shown" : city;
        _foot.Text = "Scroll or press + / − to zoom" + (tracks ? $"    ·    Click a creature to follow its trail    ·    Your tracking reaches {reach}" : "");
        _counted = -1;
    }

    internal void Follow(Vector3 feet, float yaw, Vector3 server)
    {
        float range = _tracker?.Range ?? 0;
        if (range != _range) Fit(range);
        View.Follow(feet, yaw);
        ulong now = Time.GetTicksMsec();
        if (now - _told < 200) return;
        _told = now;
        _place.Text = $"{MapChrome.Position(server)}  ·  Facing {MapChrome.Facing(yaw)}";
        if (_tracker is not { CanTrack: true } tracker || _counted == tracker.Version) return;
        _counted = tracker.Version;
        _count.Text = $"{tracker.Contacts.Count} of {tracker.Living} within {range:0} m";
        _list.Show(tracker);
    }

    private void ZoomBy(int way) => SetZoom(MapChrome.Step(View.Zoom, way));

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
        if (!IsVisibleInTree() || GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit) return;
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

/// <summary>What the tracker found, drawn as one control. Hundreds of rows would otherwise be thousands of labels.</summary>
internal sealed partial class ContactList : Control
{
    internal const int RowHeight = 60;
    private readonly ScrollContainer _scroll;
    private readonly List<Contact> _rows = new(256);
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

    internal void Show(Tracker tracker)
    {
        _chosen = tracker.FollowedId;
        var found = tracker.Contacts;
        if (_hover >= 0 && _rows.Count > 0)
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
        var plain = Typeface(false, false, 0);
        int first = Math.Max(0, _scroll.ScrollVertical / RowHeight), last = Math.Min(_rows.Count, (int)((_scroll.ScrollVertical + _scroll.Size.Y) / RowHeight) + 1);
        for (int i = first; i < last; i++)
        {
            var c = _rows[i];
            float y = i * RowHeight;
            bool chosen = c.Id == _chosen;
            if (chosen || i == _hover) DrawRect(new Rect2(6, y + 3, Size.X - 20, RowHeight - 6), new Color(chosen ? "3a2f1d" : "1c1b1e"));
            if (chosen) DrawRect(new Rect2(6, y + 3, 5, RowHeight - 6), new Color(Gold));
            DrawTextureRect(ZoneMapView.Dot, new Rect2(16, y + 11, 38, 38), false, ZoneMapView.ToneOf(c.Kind));
            DrawString(plain, new Vector2(60, y + 39), c.Name, HorizontalAlignment.Left, 292, 25, new Color(chosen ? Gold : "d9d2c4"));
            DrawString(plain, new Vector2(362, y + 38), $"Lvl {c.Level}", HorizontalAlignment.Left, 80, 22, new Color("8d8475"));
            DrawString(plain, new Vector2(Size.X - 136, y + 38), $"{c.Distance:0} m", HorizontalAlignment.Right, 110, 22, new Color("9e9585"));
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
