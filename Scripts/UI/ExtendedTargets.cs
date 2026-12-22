using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class ExtendedTargets : Panel
{
    private readonly Label _count;
    private readonly ScrollContainer _scroll;
    private readonly VBoxContainer _list;
    private readonly Dictionary<CombatMob,(Button Row, ProgressBar Hp, Label Value)> _rows = new();
    private readonly List<CombatMob> _remove = new();
    private CombatMob? _selected;
    public event Action<string>? Selected;

    public ExtendedTargets()
    {
        AddThemeStyleboxOverride("panel",Style("101219ed","78613b"));
        Txt(this,"Extended Targets",14,4,240,34,22,Gold,true);
        _count=Txt(this,"0",260,4,46,34,18,Muted,align:Right);
        _scroll=Scroll(this,10,42,300,1,out _list,4);
        _scroll.Hide();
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
                var row=Row(_list,52,()=>Selected?.Invoke(mob.DefId),mob==selected);
                Txt(row,mob.Name,10,1,213,30,18,White,true);
                var value=Txt(row,"",224,1,49,30,16,Gold,align:Right);
                var hp=At(row,new ProgressBar {ShowPercentage=false,MouseFilter=MouseFilterEnum.Ignore},10,33,263,10);
                hp.AddThemeStyleboxOverride("background",Style("090b11","383234",4,1));
                hp.AddThemeStyleboxOverride("fill",Style("b84544","b84544",4,0));
                widgets=(row,hp,value);
                _rows.Add(mob,widgets);
            }
            if (_selected!=selected)
                widgets.Row.AddThemeStyleboxOverride("normal",mob==selected ? Highlight() : Style("ffffff06","ffffff00"));
            widgets.Hp.MaxValue=Math.Max(1,mob.MaxHp);
            widgets.Hp.Value=mob.Hp;
            widgets.Value.Text=$"{Math.Ceiling(widgets.Hp.Ratio*100)}%";
        }
        _selected=selected;
        _count.Text=_rows.Count.ToString();
        _scroll.Visible=_rows.Count>0;
        _scroll.Size=new(300,Math.Max(1,Math.Min(5,_rows.Count)*56-4));
        Size=new(320,_rows.Count==0 ? 44 : 52+_scroll.Size.Y);
    }
}
