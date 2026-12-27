using Godot;

namespace CampCheck.UI;

/// <summary>Move on the background and resize proportionally from any corner.</summary>
internal sealed class FloatingPanel
{
    internal const string FileName = "user://floating-panels.cfg";
    internal static bool InTest => OS.GetCmdlineUserArgs().Any(a=>a is "--visual-test" or "--self-test");
    private readonly Control _panel, _root;
    private readonly string _key;
    private readonly float _defaultScale;
    private Vector2 _anchor;
    private float _scale;
    private readonly bool _growsDown;
    public FloatingPanel(Control root, Control panel, string key, float scale, Vector2 anchor, bool stack=true, Action<Control>? clicked=null, bool growsDown=false, Func<Vector2,Vector2>? grip=null, bool ownButtons=false)
    {
        _growsDown=growsDown;
        _root=root;
        _panel=panel;
        _key=key;
        _defaultScale=scale;
        _anchor=anchor;
        _scale=scale;
        var config=new ConfigFile();
        if(!InTest && config.Load(FileName)==Error.Ok)
        {
            _anchor=config.GetValue(key,"anchor",anchor).AsVector2().Clamp(Vector2.Zero,Vector2.One);
            _scale=(float)config.GetValue(key,"scale",scale).AsDouble();
        }
        panel.MouseFilter=Control.MouseFilterEnum.Stop;
        panel.MouseForcePassScrollEvents=false;
        new WindowGesture
        {
            Grip=grip,
            MinScale=scale*.65f, MaxScale=scale*2,
            PreferredScale=()=>_scale,
            Changed=(pos,factor)=>{
                _scale=factor;
                Apply(pos);
                _anchor=pos/Reach.Max(Vector2.One);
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
        var anchor=(panel.Position/(root.Size-size).Max(Vector2.One)).Clamp(Vector2.Zero,Vector2.One);
        panel.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
        panel.Size=size;
        _ = new FloatingPanel(root,panel,key,scale,anchor,false,clicked,grip:grip,ownButtons:true);
    }

    private Vector2 Space => (_root.Size-_panel.Size*_panel.Scale).Max(Vector2.Zero);
    /// <summary>What the anchor is a part of. A panel that grows down keeps its top edge while its height changes.</summary>
    private Vector2 Reach => _growsDown ? new(Space.X,_root.Size.Y) : Space;
    private void Layout()
    {
        if(_root.Size.X<=0 || _root.Size.Y<=0 || _panel.Size.X<=0 || _panel.Size.Y<=0)return;
        var fit=Math.Min(_root.Size.X/_panel.Size.X,_root.Size.Y/_panel.Size.Y);
        _scale=Math.Min(fit,Math.Clamp(_scale,_defaultScale*.65f,_defaultScale*2f));
        Apply(null);
    }

    private void Apply(Vector2? desired)
    {
        var size=WindowGesture.GridSize(_root,_panel.Size*_scale);
        _panel.Scale=size/_panel.Size;
        _panel.Position=WindowGesture.GridPosition(_root,size,desired??(Reach*_anchor).Min(Space));
    }

    private void Save()
    {
        if (InTest) return;
        var config=new ConfigFile();
        config.Load(FileName);
        config.SetValue(_key,"scale",_scale);
        config.SetValue(_key,"anchor",_anchor);
        if(config.Save(FileName)!=Error.Ok) GD.PushWarning("Could not save window layout.");
    }
}
