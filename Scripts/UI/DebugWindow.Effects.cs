using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

// The Effects tab: every buff and debuff, to put on oneself.
internal partial class DebugWindow
{
    internal event Action<EffectDef>? Endow;
    /// <summary>The level of the player, which decides how strong an effect is.</summary>
    internal Func<int>? EffectLevel;
    internal event Action? EndEffects;
    private Button _effectTab=null!,_endow=null!,_endAll=null!;
    private LineEdit _effectSearch=null!;
    private ItemList _effects=null!;
    private Label _effectCount=null!;
    private Dropdown _effectSort=null!,_effectSource=null!;
    private readonly Button[] _effectKinds=new Button[3];
    private readonly List<EffectDef> _foundEffects=[];
    private int _effectKind;
    private KeptChoices _effectChoices=null!;
    public void ReadLook()=>_effectChoices.Read();
    internal (Button Tab,LineEdit Search,Button[] Kinds,OptionButton Sort,OptionButton Source,ItemList List,Button Give,Button End) EffectsForTest
        =>(_effectTab,_effectSearch,_effectKinds,_effectSort,_effectSource,_effects,_endow,_endAll);

    private static readonly (EffectSort Sort,string Name)[] EffectSorts=
    [
        (0,"All types"),(EffectSort.Armor,"Armor"),(EffectSort.Attack,"Attack"),(EffectSort.AttackSpeed,"Attack speed"),(EffectSort.Attributes,"Attributes"),
        (EffectSort.Control,"Control"),(EffectSort.Health,"Health"),(EffectSort.Illusions,"Illusions"),(EffectSort.Invisibility,"Invisibility"),(EffectSort.Mana,"Mana"),
        (EffectSort.Running,"Movement"),(EffectSort.Resistances,"Resistances"),(EffectSort.Shields,"Shields"),(EffectSort.Slowing,"Slowing"),(EffectSort.Sight,"Vision"),(EffectSort.Other,"Other"),
    ];
    private static readonly (string Name,Func<EffectDef,bool> Fits)[] EffectSources=
    [
        ("All sources",_=>true),
        ..Enum.GetValues<ClassId>().Select(c=>(ClassicCharacterData.GetClass(c).Name,(Func<EffectDef,bool>)(e=>e.Classes.Keys.Any(k=>k.Equals(c.ToString(),StringComparison.OrdinalIgnoreCase))))).OrderBy(c=>c.Name),
        ("Items",e=>e.FromItems),("Creatures",e=>e.FromCreatures),
    ];

    private void BuildEffects(Control p)
    {
        Box(p,1152,194,568,756);
        _effectSearch=At(p,new LineEdit {ClearButtonEnabled=true,PlaceholderText="Search by name or what it does"},1174,269,524,58);
        Field(_effectSearch,22);
        _effectSearch.TextChanged+=_=>FindEffects();
        string[] kinds=["All","Buffs","Debuffs"];
        for(int i=0;i<kinds.Length;i++)
        {
            int kind=i;
            _effectKinds[i]=Btn(p,kinds[i],1174+i*177,337,170,48,()=>
            {
                _effectKind=kind;
                MarkKinds();
                FindEffects();
            },i==0,20);
        }
        Dropdown Filter(IEnumerable<string> names,int x)
        {
            var list=At(p,new Dropdown {FitToLongestItem=false},x,395,258,50);
            Field(list,20);
            foreach(string name in names) list.AddItem(name);
            list.ItemSelected+=_=>FindEffects();
            return list;
        }
        _effectSort=Filter(EffectSorts.Select(s=>s.Name),1174);
        _effectSource=Filter(EffectSources.Select(s=>s.Name),1440);
        _effects=At(p,new ItemList {AllowSearch=false,FocusMode=Control.FocusModeEnum.None},1174,457,524,336);
        Dress(_effects);
        _effects.ItemActivated+=_=>GiveEffect();
        _effectCount=Txt(p,"",1174,801,524,48,21,Muted);
        _endow=Btn(p,"Give effect",1174,863,330,62,GiveEffect,true);
        _endAll=Btn(p,"Remove all",1514,863,184,62,()=>EndEffects?.Invoke(),size:21);
        _actions.AddRange([_endow,_endAll]);
        // The list itself is first filled when its tab is opened.
        _effectChoices=new KeptChoices("effects",()=>{ MarkKinds(); if(_effects.ItemCount>0) FindEffects(); })
            .Number("kind",()=>_effectKind,v=>_effectKind=(int)v,0,_effectKinds.Length-1).List("sort",_effectSort).List("source",_effectSource);
        _effectChoices.Read();
    }

    private void MarkKinds()
    {
        for(int k=0;k<_effectKinds.Length;k++) Mark(_effectKinds[k],k==_effectKind);
    }

    private void FindEffects()
    {
        var sort=EffectSorts[Math.Max(0,_effectSort.Selected)].Sort;
        var fits=EffectSources[Math.Max(0,_effectSource.Selected)].Fits;
        var found=EffectSearch.Catalog.Find(_effectSearch.Text,MostRows,out int total,
            e=>(_effectKind==0 || e.IsDebuff==(_effectKind==2)) && (sort==0 || (e.Sorts & sort)!=0) && fits(e));
        _effectChoices.Keep();
        _effects.Clear();
        _foundEffects.Clear();
        foreach(var entry in found)
        {
            var effect=entry.Item;
            _foundEffects.Add(effect);
            int row=_effects.AddItem($"{entry.Label}   ·   {effect.Origin}");
            if(effect.IsDebuff) _effects.SetItemCustomFgColor(row,new Color("ffaaa2"));
            _effects.SetItemTooltip(row,$"{effect.Name}\n{(effect.IsDebuff ? "Debuff" : "Buff")}   ·   {effect.Origin}\n{effect.DoesAt(EffectLevel?.Invoke() ?? 1)}".Trim());
        }
        if(found.Count>0) _effects.Select(0);
        _effects.GetVScrollBar().Value=0;
        _effectCount.Text=total>found.Count ? $"First {found.Count} of {total:N0}" : total==1 ? "1 effect" : $"{total:N0} effects";
    }

    private void GiveEffect()
    {
        if(_busy || !Visible) return;
        if(_effects.GetSelectedItems() is not [var row] || row>=_foundEffects.Count) { Report("Select an effect first."); return; }
        _effectSearch.ReleaseFocus();
        Endow?.Invoke(_foundEffects[row]);
    }
}
