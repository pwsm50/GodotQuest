using System.Runtime.CompilerServices;
using CampCheck.Game;
using Godot;

namespace CampCheck.UI;

/// <summary>Move on the background and resize proportionally from any corner.</summary>
internal sealed class FloatingPanel
{
    /// <summary>A folder of its own for the check of the layouts, which reads and writes the files that the others leave alone.</summary>
    internal static string? TestFolder;
    internal static string FileName => (TestFolder ?? "user:/")+"/floating-panels.cfg";
    internal static bool InTest => TestFolder==null && OS.GetCmdlineUserArgs().Any(a=>a is "--visual-test" or "--self-test");
    private readonly Control _panel, _root;
    private readonly string _key;
    private readonly float _defaultScale;
    private readonly ScreenPlaces _places;
    private readonly ScreenPlace _original;
    private static readonly ConditionalWeakTable<Control,FloatingPanel> Panels=new();
    /// <summary>The handle of this control, if it is a window that the player moves by itself.</summary>
    internal static FloatingPanel? Of(Control panel)=>Panels.TryGetValue(panel,out var found) ? found : null;
    internal ScreenPlaces PlacesForTest=>_places;
    /// <summary>The player has moved it at some time.</summary>
    internal bool Placed {get;private set;}
    /// <param name="original">Where it starts, if that is not a part of the screen as in anchor.</param>
    public FloatingPanel(Control root, Control panel, string key, float scale, Vector2 anchor, bool stack=true, Action<Control>? clicked=null, bool growsDown=false, Func<Vector2,Vector2>? grip=null, bool ownButtons=false, ScreenPlace? original=null)
    {
        _root=root;
        _panel=panel;
        _key=key;
        _defaultScale=scale;
        _original=original ?? new() { X=anchor.X,Y=anchor.Y };
        _original.Scale=scale;
        var places=new List<ScreenPlace>{_original.Copy()};
        var config=new ConfigFile();
        if(!InTest && config.Load(FileName)==Error.Ok)
        {
            if(ScreenPlaces.Read(config,key) is {} read) (places,Placed)=(read,true);
            else if(config.HasSectionKey(key,"anchor"))
            {
                // Saved before screens were noted.
                var old=config.GetValue(key,"anchor",anchor).AsVector2();
                places=[new() { X=old.X,Y=old.Y,Scale=(float)config.GetValue(key,"scale",scale).AsDouble() }];
                Placed=true;
            }
        }
        _places=new(root,panel,places,()=>_panel.Size*_panel.Scale,!stack && key is not ("escape" or "options"),growsDown);
        Panels.AddOrUpdate(panel,this);
        panel.MouseFilter=Control.MouseFilterEnum.Stop;
        panel.MouseForcePassScrollEvents=false;
        new WindowGesture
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
            Finished=Save,
            // With a click handler the whole panel is a handle, frames included.
            EmptySlot=_=>clicked!=null && !ownButtons,
            Clicked=clicked
        }.Bind(panel,stack);
        root.Resized+=Layout;
        panel.Resized+=Layout;
        Layout();
    }

    public static void AttachHud(Control panel,string key,float scale,Func<Vector2,Vector2>? grip=null,Action<Control>? clicked=null)
    {
        var root=panel.GetParent<Control>();
        var size=panel.Size;
        var original=ScreenPlaces.From(root.Size,panel.Position,size*scale);
        panel.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
        panel.Size=size;
        _ = new FloatingPanel(root,panel,key,scale,Vector2.Zero,false,clicked,grip:grip,ownButtons:true,original:original);
    }

    private float Fitting=>Math.Min(Math.Min(_root.Size.X/_panel.Size.X,_root.Size.Y/_panel.Size.Y),Math.Clamp(_places.Current.Scale,_defaultScale*.65f,_defaultScale*2f));
    private void Layout()
    {
        if(_root.Size.X<=0 || _root.Size.Y<=0 || _panel.Size.X<=0 || _panel.Size.Y<=0)return;
        Apply(null);
    }

    private Vector2 Apply(Vector2? desired)
    {
        var size=WindowGesture.GridSize(_root,_panel.Size*Fitting);
        _panel.Scale=size/_panel.Size;
        _panel.Position=WindowGesture.GridPosition(_root,size,desired ?? _places.Position(size));
        return size;
    }

    /// <summary>For the interface editor, which moves it too. Save keeps it.</summary>
    internal void MoveTo(Vector2 at)
    {
        Placed=true;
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
