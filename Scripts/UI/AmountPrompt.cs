using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Asks how many of a stack to pick up. Enter accepts. Escape or a click elsewhere cancels.</summary>
internal partial class AmountPrompt : CanvasLayer
{
    private readonly Control _root;
    private readonly Panel _box;
    private readonly Label _title;
    private readonly LineEdit _amount;
    private int _most;
    private Action<int>? _chosen;
    internal LineEdit FieldForTest=>_amount;

    internal AmountPrompt()
    {
        Layer=49;
        _root=Root(this,"AmountRoot");
        _root.MouseFilter=Control.MouseFilterEnum.Stop;
        _root.GuiInput+=e=>{ if(e is InputEventMouseButton {Pressed:true}) Close(); };
        _box=Box(_root,0,0,300,124,"101219","77603a",14);
        _box.MouseFilter=Control.MouseFilterEnum.Stop;
        _title=Txt(_box,"",16,8,268,40,20,Gold);
        _amount=At(_box,new LineEdit{MaxLength=4,SelectAllOnFocus=true},14,54,170,54);
        Field(_amount);
        _amount.TextSubmitted+=_=>Accept();
        Btn(_box,"Take",194,54,92,54,Accept,size:21);
        Hide();
    }

    internal void Ask(string name,int most,Action<int> chosen)
    {
        (_most,_chosen)=(most,chosen);
        _title.Text=$"{name}  ·  1 to {most}";
        _amount.Text=most.ToString();
        Show();
        _box.Position=(_root.GetLocalMousePosition()+new Vector2(12,12)).Clamp(Vector2.Zero,(_root.Size-_box.Size).Max(Vector2.Zero));
        _amount.GrabFocus();
        _amount.SelectAll();
    }

    private void Accept()
    {
        if(!int.TryParse(_amount.Text,out int count) || count<1) { _amount.SelectAll(); return; }
        var chosen=_chosen;
        Close();
        chosen?.Invoke(Math.Min(count,_most));
    }

    internal void Close()
    {
        _chosen=null;
        _amount.ReleaseFocus();
        Hide();
    }

    public override void _Input(InputEvent input)
    {
        if(!Visible || input is not InputEventKey {Pressed:true} key || (key.Keycode!=Key.Escape && key.PhysicalKeycode!=Key.Escape)) return;
        Close();
        GetViewport().SetInputAsHandled();
    }
}
