using System.Text.Json;
using CampCheck.Game;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Where one window belongs, on every screen. All movable windows use it.
/// Screens of about the same shape share a place. On any other shape the place is worked out from the nearest one the
/// player chose: the distance to the closest side, or to the middle, stays. Windows of the HUD that touch move as one.
/// Only moving or resizing a window writes a place, and only for the shape of the screen it happens on.
/// </summary>
internal sealed class ScreenPlaces
{
    /// <summary>Shapes closer than this count as the same, so a title bar or a taskbar makes no new layout.</summary>
    private const float Similar=.12f;
    private const float Touching=12;
    private static readonly List<ScreenPlaces> All=[];
    /// <summary>
    /// The screen of everything that was saved before screens were noted, and of the places in the code: a maximized window on a
    /// 3440x1440 monitor, whose title bar and taskbar take some of the height.
    /// </summary>
    internal static readonly Vector2 Usual=new(3619,1440);

    private readonly Control _root,_panel;
    private readonly Func<Vector2> _size;
    private readonly List<ScreenPlace> _list;
    private readonly bool _together,_growsDown;
    /// <summary>What a place without a screen is a part of, where that was not the whole screen.</summary>
    internal Rect2? OldArea {get;init;}

    /// <param name="size">The size of the window as it is seen.</param>
    /// <param name="together">Part of the HUD: it moves as one with the others that it touches.</param>
    /// <param name="growsDown">It keeps its top edge while its height changes.</param>
    internal ScreenPlaces(Control root,Control panel,List<ScreenPlace> list,Func<Vector2> size,bool together,bool growsDown=false)
    {
        (_root,_panel,_list,_size,_together,_growsDown)=(root,panel,list,size,together,growsDown);
        All.RemoveAll(p=>!Alive(p));
        if(together) All.Add(this);
    }

    private static bool Alive(ScreenPlaces p)=>GodotObject.IsInstanceValid(p._panel) && !p._panel.IsQueuedForDeletion() && GodotObject.IsInstanceValid(p._root);
    /// <summary>Whether no window of the HUD that is on screen lies there.</summary>
    internal static bool IsFree(Rect2 spot)=>!All.Exists(p=>Alive(p) && p._panel.IsVisibleInTree() && Times(new Rect2(p._panel.Position,p._size()),p.Zoom).Intersects(spot));
    private static Rect2 Times(Rect2 r,float by)=>new(r.Position*by,r.Size*by);
    /// <summary>The UI Scale of the HUD, which enlarges its whole root. Its windows count in units of their own.</summary>
    private float Zoom=>_root.Scale.X;
    internal static bool SameShape(Vector2 a,Vector2 b)=>Differ(a,b)<Similar;
    internal static float Differ(Vector2 a,Vector2 b)=>MathF.Abs(MathF.Log(a.X/a.Y*b.Y/b.X));

    private Vector2 Screen=>_root.Size;
    private bool Ready=>_root.Size.X>=1 && _root.Size.Y>=1;
    private static Vector2 Made(ScreenPlace p)=>p.ScreenWide>0 && p.ScreenHigh>0 ? new(p.ScreenWide,p.ScreenHigh) : Usual;
    /// <summary>The same in the units of this root, as large as the root would have been there.</summary>
    private Vector2 Counted(ScreenPlace p)=>p.Whole ? Made(p) : Made(p)/Zoom;
    /// <summary>In a corner, a window belongs to the corner of the screen, however little of it the root covered.</summary>
    private static bool Cornered(ScreenPlace p)=>p.X is <=.01f or >=.99f && p.Y is <=.01f or >=.99f;
    private ScreenPlace For(Vector2 screen)=>_list.MinBy(p=>Differ(Made(p),screen))!;

    /// <summary>The place that counts on this screen, which may come from another one.</summary>
    internal ScreenPlace Current=>Ready ? For(Screen) : _list[0];

    private Vector2 Reach(Vector2 area,Vector2 size)
    {
        var free=(area-size).Max(Vector2.Zero);
        return _growsDown ? new(free.X,area.Y) : free;
    }

    /// <summary>The window on the screen it was placed on.</summary>
    private Rect2 Before(ScreenPlace p,Vector2 made,Vector2 size)
    {
        var area=p.ScreenWide<=0 && OldArea is {} old ? old : new Rect2(Vector2.Zero,p.Whole || Cornered(p) ? made : Made(p));
        var part=new Vector2(p.X,p.Y).Clamp(Vector2.Zero,Vector2.One);
        // Without its height, which would pull it around while it grows.
        return new(area.Position+Reach(area.Size,size)*part,_growsDown ? new(size.X,0) : size);
    }

    /// <summary>Where a window of this size goes now.</summary>
    internal Vector2 Position(Vector2 size)
    {
        if(!Ready) return Vector2.Zero;
        var place=Current;
        var made=Counted(place);
        var own=Before(place,made,size);
        return own.Position+Shift(own,Group(own,made),made,Screen);
    }

    private Rect2 Group(Rect2 own,Vector2 made)
    {
        if(!_together) return own;
        // The others may not know of the new screen yet, so they are asked about this one.
        var others=new List<Rect2>();
        foreach(var other in All)
        {
            if(other==this || !Alive(other) || !other._root.IsInsideTree() || !_root.IsInsideTree() || other._root.GetViewport()!=_root.GetViewport()) continue;
            var place=other.For(Screen);
            var screen=other.Counted(place);
            if(Differ(screen,made)<Similar) others.Add(Times(other.Before(place,screen,other._size()),other.Zoom/Zoom));
        }
        var found=new List<Rect2>{own};
        for(int i=0;i<found.Count;i++)
        {
            var near=found[i].Grow(Touching);
            for(int o=others.Count-1;o>=0;o--)
                if(near.Intersects(others[o])) { found.Add(others[o]); others.RemoveAt(o); }
        }
        return found.Aggregate((a,b)=>a.Merge(b));
    }

    private static Vector2 Shift(Rect2 own,Rect2 group,Vector2 from,Vector2 to)
        =>new(Shift(own.Position.X,own.End.X,group.Position.X,group.End.X,from.X,to.X),
              Shift(own.Position.Y,own.End.Y,group.Position.Y,group.End.Y,from.Y,to.Y));

    private static float Shift(float ownLow,float ownHigh,float low,float high,float from,float to)
    {
        // Less than one step of the grid, such as a title bar that is a pixel higher.
        if(Math.Abs(to-from)<UiEditController.GridStep) return 0;
        // A group along the whole side belongs to neither end.
        if(high-low>from*2/3) (low,high)=(ownLow,ownHigh);
        float middle=(low+high)/2/from,edge=from*.04f;
        bool first=low<=edge,last=from-high<=edge;
        float part=first!=last ? (first ? 0 : 1) : middle<1/3f ? 0 : middle>2/3f ? 1 : .5f;
        // The group stays on the screen as one, if there is room. Whole steps of the grid keep its windows from being rounded apart.
        float by=Math.Min(to-high,(to-from)*part),step=UiEditController.GridStep;
        return Math.Max(-low,MathF.Floor(by/step+.001f)*step);
    }

    /// <summary>The place for screens of this shape, to change. The places for other shapes stay as they are.</summary>
    internal ScreenPlace Edit()
    {
        if(!Ready) return _list[0];
        var size=_size();
        var at=Position(size);
        var place=Current.Copy();
        _list.RemoveAll(p=>Differ(Made(p),Screen)<Similar);
        (place.ScreenWide,place.ScreenHigh,place.Whole)=(Screen.X,Screen.Y,true);
        _list.Add(place);
        Put(place,at,size);
        return place;
    }

    internal void MoveTo(Vector2 at,Vector2 size)
    {
        if(Ready) Put(Edit(),at,size);
    }

    private void Put(ScreenPlace place,Vector2 at,Vector2 size)
    {
        var part=(at/Reach(Screen,size).Max(Vector2.One)).Clamp(Vector2.Zero,Vector2.One);
        (place.X,place.Y)=(part.X,part.Y);
    }

    /// <summary>A place from where the code put the window on this screen, noted for the usual one.</summary>
    internal static ScreenPlace From(Vector2 screen,Vector2 at,Vector2 size)
    {
        var own=new Rect2(at,size);
        var part=((at+Shift(own,own,screen,Usual))/(Usual-size).Max(Vector2.One)).Clamp(Vector2.Zero,Vector2.One);
        return new() { ScreenWide=Usual.X,ScreenHigh=Usual.Y,Whole=true,X=part.X,Y=part.Y };
    }

    /// <summary>Back to the given place. On another shape than the usual one the window follows that layout again.</summary>
    internal void Reset(ScreenPlace original)
    {
        if(!Ready) return;
        _list.RemoveAll(p=>Differ(Made(p),Screen)<Similar);
        if(_list.Count==0 || Differ(Usual,Screen)<Similar) _list.Add(original.Copy());
    }

    internal void Replace(IEnumerable<ScreenPlace> places)
    {
        var all=places.ToList();
        _list.Clear();
        _list.AddRange(all);
    }

    internal List<ScreenPlace> Copy()=>_list.Select(p=>p.Copy()).ToList();

    internal static List<ScreenPlace>? Read(ConfigFile config,string key)
    {
        try
        {
            var list=JsonSerializer.Deserialize<List<ScreenPlace>>(config.GetValue(key,"places","null").AsString());
            return list?.RemoveAll(p=>p==null)>=0 && list.Count>0 ? list : null;
        }
        catch(JsonException) { return null; }
    }

    internal void Save(string key)
    {
        if(FloatingPanel.InTest) return;
        var config=new ConfigFile();
        config.Load(FloatingPanel.FileName);
        config.SetValue(key,"places",JsonSerializer.Serialize(_list));
        if(config.SaveSafely(FloatingPanel.FileName)!=Error.Ok) GD.PushWarning("Could not save window layout.");
    }
}
