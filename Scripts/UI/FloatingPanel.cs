using System.Runtime.CompilerServices;
using CampCheck.Game;
using Godot;

namespace CampCheck.UI;

/// <summary>Move on the background and resize proportionally from any corner, or with stretch the width and the height each on their own.</summary>
internal sealed class FloatingPanel
{
    /// <summary>A folder of its own for the check of the layouts, which reads and writes the files that the others leave alone.</summary>
    internal static string? TestFolder;
    internal static string FileName => UiLooks.PanelFile;
    internal static bool InTest => TestFolder==null && OS.GetCmdlineUserArgs().Any(a=>a is "--visual-test" or "--self-test");
    private readonly Control _panel, _root;
    private readonly string _key;
    private readonly FreeSize? _free;
    private readonly float _usualWidth;
    private bool _shaping;
    private readonly float _defaultScale;
    private readonly ScreenPlaces _places;
    private readonly ScreenPlace _original;
    /// <summary>The smallest and largest size of a panel that is stretched instead of scaled.</summary>
    private readonly (Vector2 Least,Vector2 Most)? _stretch;
    private static readonly ConditionalWeakTable<Control,FloatingPanel> Panels=new();
    /// <summary>The handle of this control, if it is a window that the player moves by itself.</summary>
    internal static FloatingPanel? Of(Control panel)=>Panels.TryGetValue(panel,out var found) ? found : null;
    private readonly WindowGesture _gesture;
    /// <summary>The player is moving or resizing it right now.</summary>
    internal bool Held=>_gesture.Held;
    internal WindowGesture Gesture=>_gesture;
    internal ScreenPlaces PlacesForTest=>_places;
    internal string KeyForTest=>_key;
    /// <summary>All that are in the scene now.</summary>
    internal static IReadOnlyList<(Control Panel,FloatingPanel Handle)> AllForTest=>Panels.Where(p=>GodotObject.IsInstanceValid(p.Key) && p.Key.IsInsideTree()).Select(p=>(p.Key,p.Value)).ToList();
    /// <summary>The player has moved it at some time.</summary>
    internal bool Placed {get;private set;}
    /// <param name="original">Where it starts, if that is not a part of the screen as in anchor.</param>
    public FloatingPanel(Control root, Control panel, string key, float scale, Vector2 anchor, bool stack=true, Action<Control>? clicked=null, bool growsDown=false, Func<Vector2,Vector2>? grip=null, bool ownButtons=false, ScreenPlace? original=null, (Vector2 Least,Vector2 Most)? stretch=null, FreeSize? free=null)
    {
        _stretch=stretch;
        _free=free;
        _usualWidth=panel.Size.X;
        _root=root;
        _panel=panel;
        _key=key;
        _defaultScale=scale;
        _original=original ?? new() { X=anchor.X,Y=anchor.Y };
        _original.Scale=scale;
        if(stretch!=null) (_original.Width,_original.Height)=(panel.Size.X,panel.Size.Y);
        var config=new ConfigFile();
        if(!InTest) config.Load(FileName);
        var places=Read(config);
        _places=new(root,panel,places,()=>stretch==null ? _panel.Size*_panel.Scale : Chosen,!stack && key is not ("escape" or "options" or "levelup"),growsDown);
        Panels.AddOrUpdate(panel,this);
        panel.MouseFilter=Control.MouseFilterEnum.Stop;
        panel.MouseForcePassScrollEvents=false;
        _gesture=new WindowGesture
        {
            Grip=grip,
            MinScale=scale*.65f, MaxScale=scale*2,
            PreferredScale=()=>Fitting,
            Changed=(pos,factor)=>{
                var place=_places.Edit();
                if(!Mathf.IsEqualApprox(factor,Fitting)) place.Exact=false;
                place.Scale=factor;
                Placed=true;
                var size=Apply(pos);
                _places.MoveTo(pos,size);
            },
            Reflow=free!=null ? (corner,direction,start,delta)=>Widen(corner,direction,start+delta) :
                stretch==null ? null : (corner,direction,start,delta)=>Stretch(corner,direction,start+delta),
            SidesOnly=free is { High: null },
            Reach=free!=null ? 9 : 6,
            Finished=Save,
            // With a click handler the whole panel is a handle, frames included.
            EmptySlot=_=>clicked!=null && !ownButtons,
            Clicked=clicked
        };
        _gesture.Bind(panel,stack);
        root.Resized+=Layout;
        if(stretch==null) panel.Resized+=()=>{ if(!_shaping) Layout(); };
        // These cover the game, or come and go by themselves.
        if(key is not ("escape" or "options" or "levelup" or LookWindow.RootName))
            WindowSnap.Add(new() { Key=key,Root=root,Panel=panel,Places=_places,Flat=key is "compass" or "Experience" or "castbar" or "fps",Hud=!stack,Fitted=Fitted,Fit=Fit,Save=Save });
        Layout();
    }

    /// <summary>The saved places, or the one in the code.</summary>
    private List<ScreenPlace> Read(ConfigFile config)
    {
        var read=ScreenPlaces.Read(config,_key);
        Placed=read!=null || config.HasSectionKey(_key,"anchor");
        if(read!=null) return read;
        if(!Placed) return [_original.Copy()];
        // Saved before screens were noted.
        var old=config.GetValue(_key,"anchor",Vector2.Zero).AsVector2();
        var wide=config.GetValue(_key,"size",_panel.Size).AsVector2();
        return [new() { X=old.X,Y=old.Y,Scale=(float)config.GetValue(_key,"scale",_defaultScale).AsDouble(),Width=_stretch==null ? 0 : wide.X,Height=_stretch==null ? 0 : wide.Y }];
    }

    /// <summary>All windows go where the file has them now, except the one in which the player picks an interface while it is open.</summary>
    internal static void ReadAll()
    {
        var config=new ConfigFile();
        config.Load(FileName);
        var all=Panels.Where(p=>GodotObject.IsInstanceValid(p.Key) && p.Key.IsInsideTree() && (p.Value._key!=LookWindow.RootName || !p.Key.IsVisibleInTree())).Select(p=>p.Value).ToList();
        foreach(var one in all) one._places.Replace(one.Read(config));
        // Those that touch each other move as one, so all places have to be known first.
        foreach(var one in all) one.Layout();
        WindowSnap.Reread();
    }

    public static void AttachHud(Control panel,string key,float scale,Func<Vector2,Vector2>? grip=null,Action<Control>? clicked=null,(Vector2 Least,Vector2 Most)? stretch=null,bool growsDown=false,FreeSize? free=null)
    {
        var root=panel.GetParent<Control>();
        var size=panel.Size;
        var original=ScreenPlaces.From(root.Size,panel.Position,growsDown ? new(size.X*scale,0) : size*scale);
        panel.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
        panel.Size=size;
        _ = new FloatingPanel(root,panel,key,scale,Vector2.Zero,false,clicked,growsDown,grip:grip,ownButtons:true,original:original,stretch:stretch,free:free);
    }

    private float Fitting=>Math.Min(Math.Min(_root.Size.X/_panel.Size.X,_root.Size.Y/_panel.Size.Y),WantedScale);
    private float WantedScale=>_free is { OneScale: true } ? _defaultScale : Math.Clamp(_places.Current.Scale,_defaultScale*.65f,_defaultScale*2f);
    /// <summary>The size the player gave a stretched panel. A small screen may squeeze it, which is never saved.</summary>
    private Vector2 Chosen=>new Vector2(_places.Current.Width,_places.Current.Height).Clamp(_stretch!.Value.Least,_stretch.Value.Most);
    private void Stretch(Vector2 corner,Vector2 direction,Vector2 size)
    {
        var room=new Vector2(direction.X<0 ? corner.X : _root.Size.X-corner.X,direction.Y<0 ? corner.Y : _root.Size.Y-corner.Y);
        size=WindowGesture.GridSize(_root,size.Clamp(_stretch!.Value.Least,_stretch.Value.Most).Min(room));
        Resize(size);
        MoveTo(corner-size*(-direction).Max(Vector2.Zero));
    }

    /// <summary>The width that the player chose, or the usual one, in the units of the panel. Its text keeps its size.</summary>
    private void Shape()
    {
        if(_free is not {} free || _shaping) return;
        var place=_places.Current;
        var room=_root.Size/WantedScale;
        float wide=Math.Min(place.Width>0 ? Math.Clamp(place.Width,free.Least,free.Most) : _usualWidth,Math.Max(free.Least,room.X));
        _shaping=true;
        try
        {
            if(free.High is {} high) high.Set(place.Height>0 ? Math.Max(high.Least,Math.Min(Math.Min(place.Height,high.Most),room.Y)) : 0);
            if(!Mathf.IsEqualApprox(_panel.Size.X,wide)) _panel.Size=new(wide,_panel.Size.Y);
        }
        finally { _shaping=false; }
    }

    private void Widen(Vector2 corner,Vector2 direction,Vector2 size)
    {
        var free=_free!;
        float scale=Fitting;
        var room=new Vector2(direction.X<0 ? corner.X : _root.Size.X-corner.X,direction.Y<0 ? corner.Y : _root.Size.Y-corner.Y);
        var least=new Vector2(free.Least,free.High?.Least ?? 0)*scale;
        var most=new Vector2(free.Most,free.High?.Most ?? _root.Size.Y)*scale;
        size=WindowGesture.GridSize(_root,size.Clamp(least,most).Min(room));
        var place=_places.Edit();
        place.Exact=false;
        if(direction.X!=0) place.Width=size.X/scale;
        if(direction.Y!=0 && free.High!=null) place.Height=size.Y/scale;
        Shape();
        MoveTo(corner-Rounded(_panel.Size*Fitting)*(-direction).Max(Vector2.Zero));
    }

    private void Resize(Vector2 size)
    {
        var place=_places.Edit();
        (place.Width,place.Height)=(size.X,size.Y);
        place.Exact=false;
        _panel.Size=size;
    }

    private Vector2? Fitted(bool wide,float length)
    {
        Vector2 size;
        if(_stretch is {} limits)
        {
            size=wide ? new(length,_panel.Size.Y) : new(_panel.Size.X,length);
            if(size!=size.Clamp(limits.Least,limits.Most)) return null;
        }
        else if(_free is {} free && (wide || free.High!=null))
        {
            float own=length/Fitting;
            var (least,most)=wide ? (free.Least,free.Most) : (free.High!.Value.Least,free.High.Value.Most);
            if(own<least || own>most) return null;
            size=wide ? new(length,_panel.Size.Y*Fitting) : new(_panel.Size.X*Fitting,length);
        }
        else
        {
            float scale=length/(wide ? _panel.Size.X : _panel.Size.Y);
            if(scale<_defaultScale*.65f || scale>_defaultScale*2) return null;
            size=_panel.Size*scale;
            // It gets higher by larger text, but not wider.
            if(_free is {} loose) size.X=Math.Clamp(_panel.Size.X*Fitting/scale,loose.Least,loose.Most)*scale;
        }
        return size.X<=_root.Size.X && size.Y<=_root.Size.Y ? size : null;
    }

    private void Fit(bool wide,float length)
    {
        if(Fitted(wide,length) is not {} size) return;
        var place=_places.Edit();
        place.Exact=true;
        if(_stretch!=null) (place.Width,place.Height)=(size.X,size.Y);
        else if(_free!=null)
        {
            if(!wide && _free.High==null) place.Scale=length/_panel.Size.Y;
            float factor=Math.Clamp(place.Scale,_defaultScale*.65f,_defaultScale*2);
            if(wide || _free.High==null) place.Width=size.X/factor;
            else place.Height=size.Y/factor;
        }
        else place.Scale=size.X/_panel.Size.X;
        Placed=true;
        _places.MoveTo(_panel.Position,Apply(_panel.Position));
    }

    /// <summary>On the grid, unless it is as long as the window it was snapped to.</summary>
    private Vector2 Rounded(Vector2 size)=>_places.Current.Exact ? size.Min(_root.Size) : WindowGesture.GridSize(_root,size);

    internal void Layout()
    {
        if(_root.Size.X<=0 || _root.Size.Y<=0 || _panel.Size.X<=0 || _panel.Size.Y<=0)return;
        Apply(null);
    }

    private Vector2 Apply(Vector2? desired)
    {
        Shape();
        var size=Rounded(_stretch==null ? _panel.Size*Fitting : Chosen);
        if(_stretch==null) _panel.Scale=size/_panel.Size;
        else _panel.Size=size;
        var wanted=desired ?? _places.Position(size);
        var at=WindowGesture.GridPosition(_root,size,wanted);
        // With another UI Scale than 100% the screen does not end on the grid, and a window at its edge belongs there.
        if(_root.Scale.X!=1)
        {
            var end=(_root.Size-size).Max(Vector2.Zero);
            at=new(wanted.X>end.X-UiEditController.GridStep/2 ? end.X : at.X,wanted.Y>end.Y-UiEditController.GridStep/2 ? end.Y : at.Y);
        }
        _panel.Position=at;
        WindowSnap.Touch(_panel);
        return size;
    }

    /// <summary>For the interface editor, which moves it too. Save keeps it.</summary>
    /// <param name="pull">The corner that is pulled. The opposite one stays.</param>
    /// <param name="size">As it is seen. What cannot be stretched keeps its shape, or it would have an empty rim that stops it at the edge.</param>
    internal void MoveTo(Vector2 at,Vector2? size=null,Vector2 pull=default)
    {
        Placed=true;
        var now=_stretch==null ? _panel.Size*_panel.Scale : _panel.Size;
        // Moving rounds the size to the grid, which is no wish for another one.
        if(size is {} wish && (wish-now).Abs() is var by && Math.Max(by.X,by.Y)>=UiEditController.GridStep)
        {
            if(_free!=null && pull!=default && (pull.X==0 || pull.Y==0 || _free.High!=null))
            {
                var start=_panel.Position;
                Widen(new(pull.X<0 ? start.X+now.X : start.X,pull.Y<0 ? start.Y+now.Y : start.Y),pull,wish);
                return;
            }
            if(_stretch is {} limit) Resize(wish.Clamp(limit.Least,limit.Most));
            else
            {
                var part=wish/_panel.Size;
                var place=_places.Edit();
                (place.Scale,place.Exact)=(by.X/now.X>by.Y/now.Y ? part.X : part.Y,false);
                at+=(wish-WindowGesture.GridSize(_root,_panel.Size*Fitting))*(-pull).Max(Vector2.Zero);
            }
        }
        _places.MoveTo(at,Apply(at));
    }

    internal void Reset()
    {
        WindowSnap.Forget(_panel);
        _places.Reset(_original);
        Layout();
        Save();
    }

    internal void Save()=>_places.Save(_key);
}

/// <summary>A window whose width the player chooses without a change to its text, in its own units.</summary>
/// <param name="High">Its height is free too. Set gets the chosen one, or 0 for as high as what is in it.</param>
/// <param name="OneScale">It could be scaled in the past. A scale saved then no longer counts.</param>
internal sealed record FreeSize(float Least,float Most,(float Least,float Most,Action<float> Set)? High=null,bool OneScale=false);
