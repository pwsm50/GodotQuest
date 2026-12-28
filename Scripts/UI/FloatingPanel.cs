using System.Runtime.CompilerServices;
using CampCheck.Game;
using Godot;

namespace CampCheck.UI;

/// <summary>Move on the background and resize proportionally from any corner, or with stretch the width and the height each on their own.</summary>
internal sealed class FloatingPanel
{
    /// <summary>A folder of its own for the check of the layouts, which reads and writes the files that the others leave alone.</summary>
    internal static string? TestFolder;
    internal static string FileName => Path.Combine(TestFolder ?? UserFolder.Root,"floating-panels.cfg");
    internal static bool InTest => TestFolder==null && OS.GetCmdlineUserArgs().Any(a=>a is "--visual-test" or "--self-test");
    private readonly Control _panel, _root;
    private readonly string _key;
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
    /// <summary>The player has moved it at some time.</summary>
    internal bool Placed {get;private set;}
    /// <param name="original">Where it starts, if that is not a part of the screen as in anchor.</param>
    public FloatingPanel(Control root, Control panel, string key, float scale, Vector2 anchor, bool stack=true, Action<Control>? clicked=null, bool growsDown=false, Func<Vector2,Vector2>? grip=null, bool ownButtons=false, ScreenPlace? original=null, (Vector2 Least,Vector2 Most)? stretch=null)
    {
        _stretch=stretch;
        _root=root;
        _panel=panel;
        _key=key;
        _defaultScale=scale;
        _original=original ?? new() { X=anchor.X,Y=anchor.Y };
        _original.Scale=scale;
        if(stretch!=null) (_original.Width,_original.Height)=(panel.Size.X,panel.Size.Y);
        var places=new List<ScreenPlace>{_original.Copy()};
        var config=new ConfigFile();
        if(!InTest && config.Load(FileName)==Error.Ok)
        {
            if(ScreenPlaces.Read(config,key) is {} read) (places,Placed)=(read,true);
            else if(config.HasSectionKey(key,"anchor"))
            {
                // Saved before screens were noted.
                var old=config.GetValue(key,"anchor",anchor).AsVector2();
                var wide=config.GetValue(key,"size",panel.Size).AsVector2();
                places=[new() { X=old.X,Y=old.Y,Scale=(float)config.GetValue(key,"scale",scale).AsDouble(),Width=stretch==null ? 0 : wide.X,Height=stretch==null ? 0 : wide.Y }];
                Placed=true;
            }
        }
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
                _places.Edit().Scale=factor;
                Placed=true;
                var size=Apply(pos);
                _places.MoveTo(pos,size);
            },
            Reflow=stretch==null ? null : (corner,direction,start,delta)=>Stretch(corner,direction,start+delta),
            Finished=Save,
            // With a click handler the whole panel is a handle, frames included.
            EmptySlot=_=>clicked!=null && !ownButtons,
            Clicked=clicked
        };
        _gesture.Bind(panel,stack);
        root.Resized+=Layout;
        if(stretch==null) panel.Resized+=Layout;
        Layout();
    }

    public static void AttachHud(Control panel,string key,float scale,Func<Vector2,Vector2>? grip=null,Action<Control>? clicked=null,(Vector2 Least,Vector2 Most)? stretch=null,bool growsDown=false)
    {
        var root=panel.GetParent<Control>();
        var size=panel.Size;
        var original=ScreenPlaces.From(root.Size,panel.Position,growsDown ? new(size.X*scale,0) : size*scale);
        panel.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
        panel.Size=size;
        _ = new FloatingPanel(root,panel,key,scale,Vector2.Zero,false,clicked,growsDown,grip:grip,ownButtons:true,original:original,stretch:stretch);
    }

    private float Fitting=>Math.Min(Math.Min(_root.Size.X/_panel.Size.X,_root.Size.Y/_panel.Size.Y),Math.Clamp(_places.Current.Scale,_defaultScale*.65f,_defaultScale*2f));
    /// <summary>The size the player gave a stretched panel. A small screen may squeeze it, which is never saved.</summary>
    private Vector2 Chosen=>new Vector2(_places.Current.Width,_places.Current.Height).Clamp(_stretch!.Value.Least,_stretch.Value.Most);
    private void Stretch(Vector2 corner,Vector2 direction,Vector2 size)
    {
        var room=new Vector2(direction.X<0 ? corner.X : _root.Size.X-corner.X,direction.Y<0 ? corner.Y : _root.Size.Y-corner.Y);
        size=WindowGesture.GridSize(_root,size.Clamp(_stretch!.Value.Least,_stretch.Value.Most).Min(room));
        Resize(size);
        MoveTo(corner-size*(-direction).Max(Vector2.Zero));
    }

    private void Resize(Vector2 size)
    {
        var place=_places.Edit();
        (place.Width,place.Height)=(size.X,size.Y);
        _panel.Size=size;
    }

    internal void Layout()
    {
        if(_root.Size.X<=0 || _root.Size.Y<=0 || _panel.Size.X<=0 || _panel.Size.Y<=0)return;
        Apply(null);
    }

    private Vector2 Apply(Vector2? desired)
    {
        var size=WindowGesture.GridSize(_root,_stretch==null ? _panel.Size*Fitting : Chosen);
        if(_stretch==null) _panel.Scale=size/_panel.Size;
        else _panel.Size=size;
        _panel.Position=WindowGesture.GridPosition(_root,size,desired ?? _places.Position(size));
        return size;
    }

    /// <summary>For the interface editor, which moves it too. Save keeps it.</summary>
    internal void MoveTo(Vector2 at)
    {
        Placed=true;
        // The editor sets the size of the panel first.
        if(_stretch!=null && !_panel.Size.IsEqualApprox(WindowGesture.GridSize(_root,Chosen))) Resize(_panel.Size);
        _places.MoveTo(at,Apply(at));
    }

    internal void Reset()
    {
        _places.Reset(_original);
        Layout();
        Save();
    }

    internal void Save()=>_places.Save(_key);
}
