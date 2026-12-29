using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>A small question beside the pointer. Escape or a click elsewhere cancels.</summary>
internal abstract partial class PointerPrompt : CanvasLayer
{
    private readonly Control _root;
    protected readonly Panel Frame;
    protected readonly Label Title;

    protected PointerPrompt(string name,int wide)
    {
        Layer=49;
        _root=Root(this,name);
        _root.MouseFilter=Control.MouseFilterEnum.Stop;
        _root.GuiInput+=e=>{ if(e is InputEventMouseButton {Pressed:true}) Close(); };
        Frame=Box(_root,0,0,wide,124,"101219","77603a",14);
        Frame.MouseFilter=Control.MouseFilterEnum.Stop;
        Title=Txt(Frame,"",16,8,wide-32,40,20,Gold);
        Hide();
    }

    protected void Open(LineEdit first)
    {
        Show();
        Frame.Position=(_root.GetLocalMousePosition()+new Vector2(12,12)).Clamp(Vector2.Zero,(_root.Size-Frame.Size).Max(Vector2.Zero));
        first.GrabFocus();
        first.SelectAll();
    }

    internal virtual void Close()
    {
        if(!Visible) return;
        if(GetViewport()?.GuiGetFocusOwner() is {} typing && Frame.IsAncestorOf(typing)) typing.ReleaseFocus();
        Hide();
    }

    public override void _Input(InputEvent input)
    {
        if(!Visible || input is not InputEventKey {Pressed:true} key || (key.Keycode!=Key.Escape && key.PhysicalKeycode!=Key.Escape)) return;
        Close();
        GetViewport().SetInputAsHandled();
    }
}
