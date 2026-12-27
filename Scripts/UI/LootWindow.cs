using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class LootWindow : CanvasLayer
{
    private readonly LootLedger _loot;
    private readonly VBoxContainer _rows;
    private readonly ScrollContainer _scroll;
    private readonly Label _status;
    private readonly Control _filters;
    private readonly LineEdit _search;
    private readonly Button _toggle,_all,_assigned;
    private bool _rules,_configured,_automatic;
    private int _page;
    private const int PageSize=32;

    internal LootWindow(LootLedger loot)
    {
        _loot=loot;
        Layer=18;
        var root=Root(this,"LootRoot");
        var p=Box(root,0,0,872,798,"101219","76603c",22);
        _=new FloatingPanel(root,p,"LootRoot",.6f,new Vector2(.78f,.42f));
        Txt(p,"L O O T",34,16,250,70,38,Gold,true);
        _toggle=Btn(p,"Item rules",364,22,220,60,()=>Open(!_rules));
        _all=Btn(p,"Loot all",598,22,152,60,loot.TakeAll,true);
        Btn(p,"×",776,22,64,60,Close,size:32);
        Rule(p,24,102,824);
        _filters=At(p,new Control(),24,116,824,70);
        _search=At(_filters,new LineEdit{PlaceholderText="Search items",ClearButtonEnabled=true},0,0,388,66);
        Field(_search);
        _search.TextChanged+=_=>{_page=0; RefreshList();};
        _assigned=Btn(_filters,"Assigned only",400,0,224,66,()=>{
            _configured=!_configured;
            _page=0;
            RefreshList();
        },size:22);
        Btn(_filters,"‹",642,0,80,66,()=>{_page--; RefreshList();},size:36);
        Btn(_filters,"›",736,0,80,66,()=>{_page++; RefreshList();},size:36);
        _scroll=Scroll(p,24,116,824,592,out _rows);
        Rule(p,24,724,824);
        _status=Txt(p,"",30,732,816,52,21,Muted);
        Hide();
    }

    internal void Close() { _search.ReleaseFocus(); Hide(); }
    /// <summary>A kill opens the window by itself, and it then closes itself once everything is collected.</summary>
    internal void OpenForKill()
    {
        if(_loot.Pending.Count==0) return;
        bool automatic=!Visible || _automatic;
        Open();
        _automatic=automatic;
    }

    /// <summary>Opened by the player, so it stays until the player closes it.</summary>
    internal void Open(bool rules=false)
    {
        _automatic=false;
        _rules=rules;
        if(!rules) _search.ReleaseFocus();
        _toggle.Text=rules ? "Back to loot" : "Item rules";
        _all.Visible=!rules;
        _filters.Visible=rules;
        _scroll.Position=new Vector2(24,rules?202:116);
        _scroll.Size=new Vector2(824,rules?506:592);
        RefreshList();
        Show();
    }

    internal void RefreshList()
    {
        Clear(_rows);
        if(_rules)
        {
            Mark(_assigned,_configured);
            var items=ItemDatabase.All.Where(i=>(_configured ? _loot.Rules.ContainsKey(i.Id) : i.InWorld) &&
                i.Name.Contains(_search.Text.Trim(),StringComparison.OrdinalIgnoreCase)).OrderBy(i=>i.Name).ToArray();
            int pages=Math.Max(1,(items.Length+PageSize-1)/PageSize);
            _page=Math.Clamp(_page,0,pages-1);
            foreach(var item in items.Skip(_page*PageSize).Take(PageSize)) ItemRow(item,null,null);
            _status.Text=$"Page {_page+1}/{pages}   ·   {items.Length} items   ·   Rules apply to future drops.";
            _scroll.ScrollVertical=0;
            return;
        }
        if(_automatic && _loot.Pending.Count==0) { Close(); return; }
        foreach(var corpse in _loot.Pending.Concat(_loot.Free))
        {
            var header=new Control{CustomMinimumSize=new Vector2(0,58)};
            _rows.AddChild(header);
            bool assign=_loot.Assignable(corpse);
            Txt(header,_loot.Free.Contains(corpse)?corpse.Name+"  ·  free for all":corpse.Name,8,0,assign?282:532,58,27,Gold,true);
            if(assign)
            {
                var select=At(header,new OptionButton(),294,2,238,54);
                Field(select,20);
                select.AddItem("Assign loot…");
                var members=_loot.Roster!.Raiders.ToArray();
                foreach(var member in members) select.AddItem(member.Name);
                select.ItemSelected+=n=>{ if(n>0) _loot.Award(corpse,members[(int)n-1]); };
            }
            if(corpse.Copper>0)
                Btn(header,Currency.Format(corpse.Copper),544,2,244,54,()=>_loot.Take(corpse,null),size:22).Disabled=_loot.NeedsLeader(corpse);
            foreach(var drop in corpse.Drops)
                if(ItemDatabase.Get(drop.Id) is {} item) ItemRow(item,corpse,drop);
        }
        _all.Disabled=_loot.Free.Count==0 && _loot.Pending.All(_loot.NeedsLeader);
        if(_all.Disabled && _loot.Pending.Count>0) { _status.Text="Assign each kill to a raid member above."; return; }
        _status.Text=_all.Disabled ? "No unclaimed loot in this zone." :
            $"{_loot.Pending.Count+_loot.Free.Count} remaining   ·   Click, or drag to a slot, to collect   ·   /loot";
    }

    private void ItemRow(ItemDef item,Remains? corpse,InventoryItem? drop)
    {
        var row=new Control{CustomMinimumSize=new Vector2(0,72)};
        _rows.AddChild(row);
        string title=item.Name+(drop?.Count>1?$"  ×{drop.Count}":"");
        var b=Btn(row,"",4,0,524,68,()=>{if(corpse!=null) _loot.Take(corpse,drop);});
        var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
        Icon(b,symbol,5,5,58,tone);
        Txt(b,title,78,0,438,68,23,"d6cebf",bold:true);
        b.TooltipText=$"{title}  ·  {item.ItemType}\nValue  {Currency.Format(item.ValueCopper)}"+
            (LootLedger.AutoPrice(item) is >0 and var half ? $"\nAuto-sell pays  {Currency.Format((int)half)}" : item.IsNoDrop ? "\nNo Drop, cannot be sold" : "");
        if(corpse==null) b.MouseDefaultCursorShape=Control.CursorShape.Arrow;
        else if(_loot.NeedsLeader(corpse)) b.Disabled=true;
        else ItemDrag.Source(b,()=>new(item.Id,(bag,slot,_)=>_loot.TakeTo(corpse,drop!,bag,slot)));
        var options=At(row,new OptionButton(),544,0,244,68);
        Field(options,22);
        foreach(var label in new[]{"Manual","Auto-loot","Auto-sell","Auto-destroy"}) options.AddItem(label);
        options.SetItemDisabled(2,LootLedger.AutoPrice(item)<=0);
        options.Select((int)_loot.Rules.GetValueOrDefault(item.Id));
        options.TooltipText="Applies to future drops only";
        options.ItemSelected+=n=>{
            _loot.SetRule(item.Id,(LootRule)n);
            Callable.From(RefreshList).CallDeferred();
        };
    }
}
