using Godot;

namespace CampCheck.UI;

// Observe the actual control under the pointer. No overlay can intercept clicks or drops.
internal partial class WindowGesture : Node
{
    private const string Stack = "floating_game_windows";
    private Control _panel = null!;
    private Vector2 _press, _origin, _fixedCorner, _direction;
    private Vector2 _startSize;
    public Action<Vector2,Vector2,Vector2,Vector2>? Reflow;
    /// <summary>Reflow is only for the left and right side. A corner scales the whole panel.</summary>
    public bool SidesOnly;
    /// <summary>How near a side the pointer has to be to pull it.</summary>
    public float Reach=6;
    private float _startScale;
    private bool _held;
    public float MinScale, MaxScale;
    /// <summary>For a panel with a shape of its own: which way a spot on it pulls when it is resized. Zero moves it instead.</summary>
    public Func<Vector2,Vector2>? Grip;
    public Func<bool>? Locked;
    public Func<Control,bool>? EmptySlot;
    /// <summary>A press and release without a drag, on whatever EmptySlot let the gesture take over.</summary>
    public Action<Control>? Clicked;
    private Control? _pressed;
    public Action<Vector2,float>? Changed;
    public Action? Finished;
    public Func<float>? PreferredScale;
    public Func<float>? SidePadding;
    public bool Held => _held;
    private bool _moved;
    /// <summary>Where the pointer was last while it held this window.</summary>
    internal Vector2 Pointer { get; private set; }
    /// <summary>The button is down already, and from now on it moves this window.</summary>
    internal void Take(Vector2 pointer)
    {
        if (!Input.IsMouseButtonPressed(MouseButton.Left)) return;
        (_held,_pressed,_direction,_origin,_press)=(true,null,Vector2.Zero,_panel.Position,pointer);
        _moved=false;
        Pointer=pointer;
        _startScale=PreferredScale?.Invoke() ?? _panel.Scale.X;
        _startSize=_panel.Size*_panel.Scale;
    }
    private Control? _cursorOwner;
    private Control.CursorShape _previous;

    private Vector2 Edges(Vector2 mouse)
    {
        if (Grip!=null) return Grip(_panel.GetGlobalTransform().AffineInverse()*mouse);
        var rect=_panel.GetGlobalRect();
        float padding=SidePadding?.Invoke() ?? 0;
        rect=rect.GrowIndividual(padding,0,padding,0);
        var offset=mouse-rect.GetCenter();
        var edge=rect.Size/2-offset.Abs();
        if (edge.X<=13 && edge.Y<=13) return offset.Sign();
        if (Reflow==null) return Vector2.Zero;
        return new Vector2(edge.X<=Reach ? Math.Sign(offset.X) : 0,edge.Y<=Reach && !SidesOnly ? Math.Sign(offset.Y) : 0);
    }

    private void ResetCursor()
    {
        if (GodotObject.IsInstanceValid(_cursorOwner)) _cursorOwner!.MouseDefaultCursorShape=_previous;
        _cursorOwner=null;
    }

    public override void _ExitTree()=>ResetCursor();
    public override void _Process(double delta)
    {
        if (!_panel.IsVisibleInTree() || Locked?.Invoke()==true) { ResetCursor(); return; }
        var hit=GetViewport().GuiGetHoveredControl();
        if (hit==null || (hit!=_panel && !_panel.IsAncestorOf(hit))) { ResetCursor(); return; }
        var dir=_held ? _direction : Edges(GetViewport().GetMousePosition());
        if (dir==Vector2.Zero) { ResetCursor(); return; }
        if (hit!=_cursorOwner)
        {
            ResetCursor();
            _cursorOwner=hit;
            _previous=hit.MouseDefaultCursorShape;
        }
        hit.MouseDefaultCursorShape=dir.X==0 ? Control.CursorShape.Vsize :
            dir.Y==0 ? Control.CursorShape.Hsize :
            dir.X==dir.Y ? Control.CursorShape.Fdiagsize : Control.CursorShape.Bdiagsize;
    }

    // Round the two dimensions independently so both far edges lie on the edit grid.
    public static Vector2 GridSize(Control root, Vector2 size)
    {
        var step = UiEditController.GridStep;
        var available = ((root.GlobalPosition + root.Size) / step).Floor() - (root.GlobalPosition / step).Ceil();
        return (size / step).Round().Min(available).Max(Vector2.One) * step;
    }

    public static Vector2 GridPosition(Control root, Vector2 size, Vector2 desired)
    {
        var step = UiEditController.GridStep;
        var origin = root.GlobalPosition;
        var first = (origin / step).Ceil() * step;
        var last = ((origin + root.Size - size) / step).Floor() * step;
        var point = origin + desired;
        var snap = new Vector2(UiEditController.Snap(point.X), UiEditController.Snap(point.Y));
        return snap.Clamp(first, last.Max(first)) - origin;
    }

    public void Bind(Control panel, bool stack = false)
    {
        _panel = panel;
        panel.AddChild(this);
        panel.VisibilityChanged += () => { LetGo(); Raise(); };
        if (stack)
        {
            void Register()
            {
                panel.GetCanvasLayerNode().AddToGroup(Stack);
                Raise();
            }
            if (IsInsideTree()) Register();
            else Ready += Register;
        }
    }

    internal void Raise()
    {
        if (!IsInsideTree() || !_panel.IsVisibleInTree()) return;
        var layer = _panel.GetCanvasLayerNode();
        if (!layer.IsInGroup(Stack)) return;
        int z = 17;
        foreach (var other in GetTree().GetNodesInGroup(Stack).OfType<CanvasLayer>().OrderBy(c => c.Layer))
            if (other != layer) other.Layer = other.Visible ? Math.Min(z++, 28) : 17;
        layer.Layer = Math.Min(z, 29); // The Escape menu is on 30.
        // With many windows open several share a layer, where the last one is in front.
        if (layer.GetParent() is ItemWindows all && layer.GetIndex() < all.GetChildCount() - 1) all.MoveChild(layer, -1);
    }

    public override void _Notification(int what)
    {
        if (what == NotificationApplicationFocusOut) LetGo();
    }

    private void LetGo()
    {
        if (_held && _moved) WindowSnap.Cancel();
        _held = _moved = false;
        _pressed = null;
    }

    public override void _Input(InputEvent input)
    {
        if (!IsInsideTree() || !_panel.IsVisibleInTree()) return;
        var viewport = GetViewport();
        if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
        {
            if (!click.Pressed)
            {
                if (!_held) return;
                _held = false;
                if (!click.CtrlPressed) WindowSnap.Loose();
                if (_pressed is {} pressed)
                {
                    _pressed = null;
                    if (GodotObject.IsInstanceValid(pressed)) Clicked?.Invoke(pressed);
                }
                else
                {
                    Finished?.Invoke();
                    if (_moved) WindowSnap.Drop(_panel);
                }
                _moved = false;
                viewport.SetInputAsHandled();
                return;
            }
            var hit = viewport.GuiGetHoveredControl();
            if (hit == null || (hit != _panel && !_panel.IsAncestorOf(hit))) return;
            var rect = _panel.GetGlobalRect();
            var padding = SidePadding?.Invoke() ?? 0;
            rect = rect.GrowIndividual(padding,0,padding,0);
            if (!rect.HasPoint(click.Position)) return;
            // A window that comes forward here could cover the slot the item is headed for.
            if (!hit.HasMeta(ItemDrag.SourceMeta)) Raise();
            if (Locked?.Invoke() == true) return;
            _direction = Edges(click.Position);
            if (_direction == Vector2.Zero && EmptySlot?.Invoke(hit) != true)
                for (Node? n = hit; n != _panel; n = n.GetParent())
                    if (n.HasMeta(ItemDrag.SourceMeta) || n is PlayerFrame or ContactList or CreatureList or PlaceGrid or SpawnMapView or MapPad or BaseButton or LineEdit or TextEdit or Godot.Range or SpinBox or SubViewportContainer or ItemList or Tree)
                        return;
            viewport.GuiReleaseFocus();
            _held = true;
            _moved = false;
            _origin = _panel.Position;
            _press = click.Position;
            _pressed = Clicked != null && _direction == Vector2.Zero ? hit : null;
            _startScale = PreferredScale?.Invoke() ?? _panel.Scale.X;
            _startSize = _panel.Size * _panel.Scale;
            // A pull on one side keeps the middle of the opposite side where it is.
            _fixedCorner = _origin + _startSize * (Reflow != null ? (-_direction).Max(Vector2.Zero) : (Vector2.One - _direction) / 2);
            viewport.SetInputAsHandled();
        }
        if (!_held) return;
        // Ctrl counts at once, also while the mouse stands still.
        if (input is InputEventKey { Keycode: Key.Ctrl, Echo: false } key && _moved && _direction == Vector2.Zero) Pull(Pointer, key.Pressed);
        if (input is not InputEventMouseMotion motion) return;
        viewport.SetInputAsHandled();
        Pointer = motion.Position;
        if (_pressed != null && motion.Position.DistanceTo(_press) < 5) return;
        _pressed = null;
        _moved = true;
        Pull(motion.Position, motion.CtrlPressed);
    }

    private void Pull(Vector2 pointer, bool ctrl)
    {
        var bounds = _panel.GetParent<Control>().Size;
        var delta = (pointer - _press) / _panel.GetParent<Control>().GetGlobalTransform().Scale;
        var pos = _origin + delta;
        var scale = _startScale;
        if (_direction != Vector2.Zero)
        {
            if (Reflow != null && !(SidesOnly && _direction.Y != 0))
            {
                Reflow(_fixedCorner, _direction, _startSize, delta * _direction);
                WindowSnap.Resizing(_panel);
                return;
            }
            static float Room(float direction, float corner, float bound)
                => direction > 0 ? bound - corner : direction < 0 ? corner : Math.Min(corner, bound - corner) * 2;
            var room = new Vector2(Room(_direction.X, _fixedCorner.X, bounds.X), Room(_direction.Y, _fixedCorner.Y, bounds.Y)) / _panel.Size;
            var pulled = _panel.Size * _direction.Abs();
            var change = (delta * _direction).Dot(pulled) / pulled.LengthSquared();
            scale = Math.Min(Math.Clamp(_startScale + change, MinScale, MaxScale), Math.Min(room.X, room.Y));
            pos = _fixedCorner - GridSize(_panel.GetParent<Control>(), _panel.Size * scale) * (Vector2.One - _direction) / 2;
        }
        pos = pos.Clamp(Vector2.Zero, (bounds - _panel.Size * scale).Max(Vector2.Zero));
        if (_direction == Vector2.Zero)
        {
            var root = _panel.GetParent<Control>().GetGlobalTransform();
            pos = root.AffineInverse() * WindowSnap.Carry(_panel, root * pos, ctrl, pointer.DistanceTo(_press));
        }
        Changed?.Invoke(pos, scale);
        if (_direction == Vector2.Zero) WindowSnap.Carried(_panel);
        else WindowSnap.Resizing(_panel);
    }
}
