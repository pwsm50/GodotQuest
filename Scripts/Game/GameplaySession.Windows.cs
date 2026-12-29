using Godot;

namespace CampCheck;

// Closed windows go into the scene after the crossing into a zone that was loaded ahead, so that the picture stands still for less time. docs/reference/zone-lines.md.
public partial class GameplaySession
{
    /// <summary>About this many nodes go into the scene in one frame.</summary>
    private const int NodesAtOnce = 60;
    /// <summary>The first frames after a crossing have enough to do.</summary>
    private const int FramesFirst = 4;

    /// <summary>Creatures this close are there at once after a crossing. The others follow within about a tenth of a second.</summary>
    private const float NearCreatures = 40f;

    /// <summary>Something that waits for its turn, with its place among the children of the parent.</summary>
    private readonly record struct Waiting(Node Node, Node Parent, Node Place);

    private readonly List<Waiting> _later = [];
    private int _settle = FramesFirst;
    /// <summary>Set while everything is put into the scene in one long frame.</summary>
    internal bool WindowsLater;
    internal int WindowsWaiting => _later.Count;
    /// <summary>Quest scripts begin in the third frame after a crossing. The windows follow two frames later.</summary>
    private bool Settled => _later.Count == 0 || _settle < 2;

    private void AddWindow(CanvasLayer window)
    {
        if (!WindowsLater || window.Visible) { AddChild(window); return; }
        if (_later.Count == 0) TreeExiting += FreeWaiting;
        var place = KeepPlace();
        AddChild(place);
        _later.Add(new(window, this, place));
    }

    /// <summary>A node without a purpose, so that the order of the children stays the same.</summary>
    private static Control KeepPlace() => new() { Visible = false };

    /// <summary>A part of a window in each frame. A window that was opened in the meantime goes first.</summary>
    private void AddWaiting()
    {
        if (_later.Count == 0 || WindowsLater || _settle-- > 0) return;
        int next = _later.FindIndex(w => w.Parent != this);
        if (next < 0) next = Math.Max(0, _later.FindIndex(w => w.Node is CanvasLayer { Visible: true }));
        // Parts of a window were taken out in order, and the first ones can hold the later ones.
        int most = NodesAtOnce;
        do most -= Enter(next, split: true);
        while (most > 0 && (next = _later.FindIndex(w => w.Parent != this)) >= 0);
    }

    /// <summary>The player may be about to open any of them.</summary>
    internal void AddAllWaiting()
    {
        for (int next; _later.Count > 0; Enter(next, split: false)) next = Math.Max(0, _later.FindIndex(w => w.Parent != this));
    }

    public override void _Input(InputEvent input)
    {
        if (_later.Count > 0 && !WindowsLater && input is InputEventKey { Pressed: true, Echo: false } or InputEventMouseButton { Pressed: true }) AddAllWaiting();
    }

    private int Enter(int which, bool split)
    {
        var (node, parent, place) = _later[which];
        _later.RemoveAt(which);
        // The window may have thrown the part away meanwhile, for example to fill a list again.
        bool wanted = IsInstanceValid(node) && !node.IsQueuedForDeletion();
        if (!IsInstanceValid(place) || place.IsQueuedForDeletion()) { if (wanted) node.QueueFree(); return 1; }
        if (!wanted) { place.QueueFree(); return 1; }
        int count = split ? Split(node, NodesAtOnce) : 0;
        Pace.Step("window " + node.Name, () =>
        {
            int at = place.GetIndex();
            parent.RemoveChild(place);
            parent.AddChild(node);
            parent.MoveChild(node, at);
        });
        place.QueueFree();
        return count;
    }

    /// <summary>Takes so much out of a window that few enough nodes stay in it, and says how many. Only the engine's own nodes are taken apart.</summary>
    private int Split(Node node, int most)
    {
        int count = 1;
        for (int i = 0; i < node.GetChildCount(); i++)
        {
            var child = node.GetChild(i);
            int size = Count(child);
            if (count + size <= most) { count += size; continue; }
            if (count < most && size > most && child.GetType().Assembly == typeof(Node).Assembly) { count += Split(child, most - count); continue; }
            var place = KeepPlace();
            node.RemoveChild(child);
            node.AddChild(place);
            node.MoveChild(place, i);
            _later.Add(new(child, node, place));
        }
        return count;
    }

    private static int Count(Node node)
    {
        int count = 1;
        for (int i = 0; i < node.GetChildCount(); i++) count += Count(node.GetChild(i));
        return count;
    }

    private void FreeWaiting()
    {
        foreach (var (node, _, place) in _later)
        {
            if (IsInstanceValid(node)) node.QueueFree();
            if (IsInstanceValid(place)) place.QueueFree();
        }
        _later.Clear();
    }
}
