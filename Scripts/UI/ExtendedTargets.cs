using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class ExtendedTargets : Panel, ILook
{
    private readonly Label _title, _count;
    private readonly ScrollContainer _scroll;
    private readonly VBoxContainer _list;
    private readonly Dictionary<CombatMob,(Button Row, Gauge Hp, Label Value)> _rows = new();
    private readonly List<CombatMob> _remove = new();
    private CombatMob? _selected;
    private bool _background = PlayerFrame.Preference("extended","background",true);
    private bool _border = PlayerFrame.Preference("extended","border",true);
    private readonly Control _dismiss;
    private readonly Panel _menu;
    public event Action<string>? Selected;

    public ExtendedTargets()
    {
        Paint();
        _title=Txt(this,"Extended Targets",14,3,240,28,16,Gold,true);
        _count=Txt(this,"0",260,3,46,28,15,Muted,align:Right);
        _scroll=Scroll(this,10,34,300,1,out _list,4);
        var layer = new CanvasLayer { Layer=28 };
        AddChild(layer);
        _dismiss = new Control { Visible=false, MouseFilter=MouseFilterEnum.Stop };
        layer.AddChild(_dismiss);
        _dismiss.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _dismiss.GuiInput += e=>{ if (e is InputEventMouseButton {Pressed:true}) _dismiss.Hide(); };
        _menu=Box(_dismiss,0,0,300,162,"101219","77603a");
        _menu.MouseFilter=MouseFilterEnum.Stop;
        GuiInput += Context;
        Resized += Arrange;
        VisibilityChanged += ()=>{ if (!IsVisibleInTree()) _dismiss.Hide(); };
        _scroll.Hide();
        Hide();
    }

    private const int RowHigh=52,Gap=4,Around=44;
    private float _high;
    private int _shown=-1;
    /// <summary>At least one row, and names of some length.</summary>
    internal FreeSize Free=>new(200,1600,(Around+RowHigh,Around+20*(RowHigh+Gap),high=>{ _high=high; Arrange(); }));

    /// <summary>As high as the player made it, or as its rows, up to five of them.</summary>
    private void Arrange()
    {
        float high=_high>0 ? _high : _rows.Count==0 ? 36 : Around+Math.Min(5,_rows.Count)*(RowHigh+Gap)-Gap;
        if (!Mathf.IsEqualApprox(Size.Y,high)) { Size=new(Size.X,high); if (!Mathf.IsEqualApprox(Size.Y,high)) return; }
        float wide=Size.X-20;
        _title.Size=new(Math.Max(0,Size.X-68),_title.Size.Y);
        _count.Position=new(Size.X-60,_count.Position.Y);
        _scroll.Size=new(wide+BarWide,Math.Max(1,high-Around));
        foreach (var widgets in _rows.Values) FitRow(widgets.Row,widgets.Hp,widgets.Value,wide);
    }

    private static void FitRow(Button row,Gauge hp,Label value,float wide)
    {
        var name=row.GetChild<Label>(0);
        name.Size=new(wide-87,name.Size.Y);
        value.Position=new(wide-76,value.Position.Y);
        hp.Size=new(wide-37,hp.Size.Y);
    }

    public void ReadLook()
    {
        (_background,_border)=(PlayerFrame.Preference("extended","background",true),PlayerFrame.Preference("extended","border",true));
        Paint();
    }

    private void Context(InputEvent input)
    {
        if (input is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right} right) return;
        Clear(_menu);
        Section(_menu,"EXTENDED TARGETS",16,10,268);
        void Option(int y,string key,bool on,Action toggle)
        {
            Btn(_menu,(on?"Hide ":"Show ")+key,12,y,276,46,()=>{
                _dismiss.Hide();
                toggle();
                Paint();
                PlayerFrame.SavePreference("extended",key,!on);
            },size:20);
        }
        Option(50,"background",_background,()=>_background=!_background);
        Option(104,"border",_border,()=>_border=!_border);
        _menu.Position=right.GlobalPosition.Clamp(Vector2.Zero,(_dismiss.Size-_menu.Size).Max(Vector2.Zero));
        _dismiss.Show();
        AcceptEvent();
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (!_dismiss.Visible || input is not InputEventKey {Pressed:true,Keycode:Key.Escape}) return;
        _dismiss.Hide();
        GetViewport().SetInputAsHandled();
    }

    private void Paint()
    {
        AddThemeStyleboxOverride("panel",Style(_background?"101219ed":"00000000","78613b",16,_border?2:0));
        foreach (var (mob,widgets) in _rows) PaintRow(widgets.Row,mob==_selected);
    }

    private void PaintRow(Button row,bool active)
    {
        var highlight=Highlight();
        if (!_background) highlight.BgColor=Colors.Transparent;
        if (!_border) highlight.SetBorderWidthAll(0);
        row.AddThemeStyleboxOverride("hover",highlight);
        row.AddThemeStyleboxOverride("normal",active ? highlight : Style(_background?"ffffff06":"00000000","ffffff00"));
        row.GetChild<Label>(0).AddThemeColorOverride("font_color",new Color(active && !_border ? Gold : White));
    }

    internal static bool Engaged(CombatMob mob) => mob.IsAlive && mob.Aggroed && !mob.IsCharmed;

    public void Sync(IReadOnlyList<CombatMob> mobs,CombatMob? selected)
    {
        _remove.Clear();
        foreach (var mob in _rows.Keys)
            if (!Engaged(mob) || !mobs.Contains(mob)) _remove.Add(mob);
        foreach (var mob in _remove)
        {
            var row=_rows[mob].Row;
            _list.RemoveChild(row);
            row.QueueFree();
            _rows.Remove(mob);
        }
        foreach (var mob in mobs)
        {
            if (!Engaged(mob)) continue;
            if (!_rows.TryGetValue(mob,out var widgets))
            {
                var row=Row(_list,RowHigh,()=>Selected?.Invoke(mob.DefId),mob==selected);
                row.GuiInput+=Context;
                Txt(row,mob.Name,10,1,213,30,18,White,true);
                var value=Txt(row,"",224,1,49,30,16,Gold,align:Right);
                var hp=At(row,new Gauge(GaugeKind.Health),10,33,263,10);
                widgets=(row,hp,value);
                _rows.Add(mob,widgets);
                FitRow(row,hp,value,Size.X-20);
                PaintRow(row,mob==selected);
            }
            else if (_selected!=selected) PaintRow(widgets.Row,mob==selected);
            widgets.Hp.MaxValue=Math.Max(1,mob.MaxHp);
            widgets.Hp.Value=mob.Hp;
            widgets.Value.Text=$"{Math.Ceiling(widgets.Hp.Part*100)}%";
        }
        _selected=selected;
        _count.Text=_rows.Count.ToString();
        Visible = _rows.Count > 0;
        _scroll.Visible=Visible;
        if (_shown!=_rows.Count) { _shown=_rows.Count; Arrange(); }
    }
}
