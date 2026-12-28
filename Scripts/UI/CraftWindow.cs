using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Game.Tradeskills;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal sealed partial class CraftWindow : CanvasLayer
{
    private readonly CharacterState _actor;
    private readonly Func<Bench[]> _tools;
    private readonly Func<string,int,CraftReport> _attempt;
    private readonly OptionButton _select;
    private readonly LineEdit _search;
    private readonly Label _badge,_status,_page;
    private readonly VBoxContainer _recipes,_details;
    private readonly Button _combine;
    private readonly ScrollContainer _scroll;
    private Bench[] _benches=[];
    private string _key="";
    private int _recipe,_offset;
    private const int PageSize=24;
    private double _remaining;

    internal CraftWindow(CharacterState actor,Func<Bench[]> tools,Func<string,int,CraftReport> attempt)
    {
        _actor=actor;
        _tools=tools;
        _attempt=attempt;
        Layer=24;
        var root=Root(this,"CraftWindow");
        var p=Window(root,1420,1000,"CRAFTING","Carried kits and nearby stations","book",Close,
            out _badge,out _,"C   ·   Crafting       Materials come from your inventory and bags.");
        _select=At(p,new OptionButton(),48,186,602,66);
        Field(_select);
        _select.ItemSelected+=i=>{ _key=_benches[i].Key; ResetList(); };
        _search=At(p,new LineEdit { PlaceholderText="Search recipes or ingredients…" },678,186,694,66);
        Field(_search);
        _search.TextChanged+=_=>ResetList();
        Box(p,48,276,602,624);
        _scroll=Scroll(p,62,290,574,526,out _recipes);
        Btn(p,"‹",66,828,88,56,()=>Page(-1));
        _page=Txt(p,"",160,828,370,56,22,Muted,align:Center);
        Btn(p,"›",542,828,88,56,()=>Page(1));
        Box(p,678,276,694,624);
        Scroll(p,702,292,646,432,out _details);
        _status=Txt(p,"",708,732,634,82,22,Gold,wrap:true);
        _combine=Btn(p,"Combine",708,818,634,64,Combine,true);
        Hide();
    }

    internal void Close() { _search.ReleaseFocus(); Hide(); }
    internal void Toggle()
    {
        if(Visible) { Close(); return; }
        Show();
        RefreshTools(true);
    }

    public override void _Process(double delta)
    {
        if(!Visible || (_remaining-=delta)>0) return;
        _remaining=.5;
        RefreshTools(false);
    }

    private void RefreshTools(bool force)
    {
        var next=_tools();
        if(!force && next.SequenceEqual(_benches)) return;
        _benches=next;
        _select.Clear();
        foreach(var b in next) _select.AddItem(b.Name);
        if(next.Length==0) _select.AddItem("No crafting container in reach");
        _select.Disabled=next.Length==0;
        int index=Math.Max(0,Array.FindIndex(next,b=>b.Key==_key));
        _select.Select(index);
        _key=next.ElementAtOrDefault(index)?.Key??"";
        ResetList();
    }

    internal void InventoryUpdated() { if(Visible) { RefreshTools(false); Display(); } }
    private void ResetList() { _offset=_recipe=0; _status.Text=""; Display(); }
    private void Page(int step) { _offset=Math.Max(0,_offset+step*PageSize); _recipe=0; Display(); }

    private void Display()
    {
        Clear(_recipes);
        Clear(_details);
        _combine.Disabled=true;
        _scroll.ScrollVertical=0;
        var bench=_benches.FirstOrDefault(x=>x.Key==_key);
        var have=Workshop.Counts(_actor);
        string query=_search.Text.Trim();
        bool Matches(string s)=>s.Contains(query,StringComparison.OrdinalIgnoreCase);
        var choices=bench==null?Array.Empty<Recipe>():Workshop.Shared.Value.Choices(bench)
            .Where(r=>Matches(r.Name)||r.Inputs.Keys.Any(i=>Matches(Workshop.Name(i))))
            .OrderByDescending(r=>Workshop.Ready(r,have)).ToArray();
        _badge.Text=$"{choices.Count(r=>Workshop.Ready(r,have))} with materials   •   {choices.Length} recipes";
        if(_offset>=choices.Length) _offset=Math.Max(0,(choices.Length-1)/PageSize*PageSize);
        int keep=Array.FindIndex(choices,r=>r.Id==_recipe);
        if(keep>=0) _offset=keep/PageSize*PageSize;
        _page.Text=choices.Length==0?"No recipes":$"{_offset+1}–{Math.Min(_offset+PageSize,choices.Length)} of {choices.Length}";
        var page=choices.Skip(_offset).Take(PageSize).ToArray();
        var selected=page.FirstOrDefault(x=>x.Id==_recipe)??page.FirstOrDefault();
        void Line(string name,string value,string color=White)
        {
            var row=new Control { CustomMinimumSize=new Vector2(0,46) };
            _details.AddChild(row);
            Txt(row,name,0,0,490,46,23,color);
            Txt(row,value,496,0,118,46,22,color,align:Right);
        }
        if(selected==null)
        {
            Line(bench==null?"Bring a kit or approach a station.":"No matching recipe.","",Gold);
            return;
        }
        _recipe=selected.Id;
        foreach(var r in page)
        {
            var row=Row(_recipes,68,()=>{ int scroll=_scroll.ScrollVertical; _recipe=r.Id; _status.Text=""; Display(); _scroll.ScrollVertical=scroll; },r==selected);
            if(ItemDatabase.Get(DroppedItems.FindId(r.Success.Keys.First())??"") is {} item)
            {
                var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
                Icon(row,symbol,8,6,56,tone);
                HoverCard.Attach(row,()=>ItemCards.For(_actor,item));
            }
            Txt(row,r.Name,78,0,402,68,24,Workshop.Ready(r,have)?Gold:Muted,true);
            Txt(row,r.NoFail?"✓":r.Trivial.ToString(),480,0,58,68,21,Muted,align:Right);
        }
        string skill=Workshop.Trade(selected.Trade);
        Line(selected.Name,"",Gold);
        Line(skill,selected.Trade==75?"—":_actor.GetSkill(skill).ToString());
        Line(selected.NoFail||selected.Trade==75?"Guaranteed success":"Trivial at "+selected.Trivial,
            selected.Minimum>0?"Min "+selected.Minimum:"",Muted);
        if(selected.Replace) Line("Consumes the kit on success","","eb9a80");
        Line("INGREDIENTS","Held / Need",Gold);
        foreach(var (num,n) in selected.Inputs)
        {
            int own=have.GetValueOrDefault(DroppedItems.FindId(num)??"");
            Line(Workshop.Name(num),$"{own} / {n}",own>=n?Green:"eb9a80");
        }
        Line("ON SUCCESS","",Gold);
        foreach(var (num,n) in selected.Success) Line(Workshop.Name(num),"×"+Workshop.Pieces(num,n));
        if(selected.Failure.Count>0) Line("RETURNED ON FAILURE","",Gold);
        foreach(var (num,n) in selected.Failure) Line(Workshop.Name(num),"×"+Workshop.Pieces(num,n));
        _combine.Disabled=!Workshop.Ready(selected,have);
    }

    private void Combine()
    {
        var report=_attempt(_key,_recipe);
        RefreshTools(false);
        Display();
        _status.Text=report.Message;
    }
}
