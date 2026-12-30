using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>What waits in this zone, one row for each item, however many corpses it lies on. The second page sets the item rules.</summary>
internal partial class LootWindow : CanvasLayer, ILook
{
    private readonly LootLedger _loot;
    private readonly Control _rows;
    private readonly ScrollContainer _scroll;
    private readonly Label _status;
    private readonly Control _filters;
    private readonly LineEdit _search;
    private readonly Button _toggle,_all,_assigned;
    private readonly Panel _panel;
    private readonly AmountPrompt _prompt=new();
    internal AmountPrompt PromptForTest=>_prompt;
    internal ScrollContainer ListForTest=>_scroll;
    private bool _rules,_configured,_automatic;
    private int _page;
    private readonly KeptChoices _kept;
    /// <summary>What the page of the rules showed last. It starts at the top when that changes, and stays in place when a rule does.</summary>
    private (int Page,string Search,bool Configured) _top=(0,"",false);
    private const int PageSize=32,Gap=8;

    /// <summary>One row of the list. Shown holds whatever its looks depend on, so an unchanged row can stay.</summary>
    private readonly record struct Entry(int Y,int Height,object Shown,Func<Control> Build);
    private List<Entry> _entries=[];
    /// <summary>Only the rows in view exist. A long session leaves hundreds of items, and building them all took over a second at every kill.</summary>
    private Dictionary<object,Control> _built=[];

    internal LootWindow(LootLedger loot)
    {
        _loot=loot;
        Layer=18;
        var root=Root(this,"LootRoot");
        var p=Box(root,0,0,872,798,"101219","76603c",22);
        _panel=p;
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
        _scroll=Scroll(p,24,116,824,592,out var list,Gap);
        list.AddChild(_rows=new Control{MouseFilter=Control.MouseFilterEnum.Pass});
        _scroll.GetVScrollBar().ValueChanged+=_=>ShowRows();
        Rule(p,24,724,824);
        MakeSources(root);
        AddChild(_prompt);
        _status=Txt(p,"",30,732,816,52,21,Muted);
        Hide();
        _kept=new KeptChoices("loot",()=>{ _page=0; if(Visible && _rules) RefreshList(); }).Flag("assigned",()=>_configured,v=>_configured=v);
        _kept.Read();
    }

    public void ReadLook()=>_kept.Read();

    internal void Close() { _search.ReleaseFocus(); HideSources(); Hide(); }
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
        HideSources();
        if(rules!=_rules) _scroll.ScrollVertical=0;
        _rules=rules;
        if(!rules) _search.ReleaseFocus();
        _toggle.Text=rules ? "Back to loot" : "Item rules";
        _all.Visible=!rules;
        _filters.Visible=rules;
        _scroll.Position=new Vector2(24,rules?202:116);
        _scroll.Size=new Vector2(824+BarWide,rules?506:592);
        RefreshList();
        Show();
    }

    internal void RefreshList()
    {
        _entries=[];
        if(_rules)
        {
            Mark(_assigned,_configured);
            _kept.Keep();
            var items=ItemDatabase.All.Where(i=>(_configured ? _loot.Rules.ContainsKey(i.Id) : i.InWorld) &&
                i.Name.Contains(_search.Text.Trim(),StringComparison.OrdinalIgnoreCase)).OrderBy(i=>i.Name).ToArray();
            int pages=Math.Max(1,(items.Length+PageSize-1)/PageSize);
            _page=Math.Clamp(_page,0,pages-1);
            foreach(var item in items.Skip(_page*PageSize).Take(PageSize)) AddItem(item,null);
            _status.Text=$"Page {_page+1}/{pages}   ·   {items.Length} items   ·   Rules apply at once, and to future drops.";
            if(_page!=_top.Page || _search.Text!=_top.Search || _configured!=_top.Configured) _scroll.ScrollVertical=0;
            _top=(_page,_search.Text,_configured);
            ShowRows();
            return;
        }
        if(_automatic && _loot.Pending.Count==0 && !HasBidding) { ShowRows(); Close(); return; }
        AddLots();
        foreach(var corpse in _loot.Pending.Where(_loot.Assignable)) AddAssignment(corpse);
        var all=_loot.Pending.Concat(_loot.Free).ToList();
        int coins=(int)Math.Min(int.MaxValue,all.Where(c=>!_loot.NeedsLeader(c)).Sum(c=>(long)c.Copper));
        if(coins>0) Add(68,("coins",coins),()=>{
            var row=new Control{CustomMinimumSize=new Vector2(0,68)};
            Btn(row,Coins.Of(coins),4,0,784,64,_loot.TakeAllCoins);
            return row;
        });
        var piles=_loot.Piles();
        foreach(var pile in piles)
            if(ItemDatabase.Get(pile.Id) is {} item) AddItem(item,pile);
        ShowRows();
        RefreshSources(piles);
        _all.Disabled=all.All(_loot.NeedsLeader);
        if(_all.Disabled && all.Count>0) { _status.Text="Assign each kill to a raid member above."; return; }
        _status.Text=_all.Disabled && _lots.Count>0 ? "" : _all.Disabled ? "No unclaimed loot in this zone." :
            $"{piles.Count} {(piles.Count==1?"item":"items")} on {all.Count} {(all.Count==1?"corpse":"corpses")}";
    }

    private void Add(int height,object shown,Func<Control> build)
        =>_entries.Add(new(_entries.Count==0 ? 0 : _entries[^1].Y+_entries[^1].Height+Gap,height,shown,build));

    private static string Contents(Remains corpse)
        =>string.Join(",  ",corpse.Drops.GroupBy(d=>d.Id).Select(g=>ItemDatabase.Get(g.Key)?.Name+(g.Sum(d=>d.Count) is >1 and var n ? $" ×{n}" : ""))
            .Prepend(corpse.Copper>0 ? Coins.Of(corpse.Copper) : "").Where(t=>t.Length>0));

    /// <summary>A raid leader hands out whole corpses, so these are still listed one by one.</summary>
    private void AddAssignment(Remains corpse)
    {
        var members=_loot.Roster!.Raiders.ToArray();
        string contents=Contents(corpse);
        Add(76,(corpse,contents,string.Join('|',members.Select(m=>m.Name))),()=>{
            var row=new Control{CustomMinimumSize=new Vector2(0,76)};
            Txt(row,corpse.Name,8,0,520,42,25,Gold,true);
            Txt(row,contents,8,40,520,32,19,Muted);
            var select=At(row,new Dropdown(),544,8,244,60);
            Field(select,20);
            select.AddItem("Assign loot…");
            foreach(var member in members) select.AddItem(member.Name);
            select.ItemSelected+=n=>{ if(n>0) _loot.Award(corpse,members[(int)n-1]); };
            return row;
        });
    }

    /// <param name="pile">Null on the page of the rules.</param>
    private void AddItem(ItemDef item,LootPile? pile)
        =>Add(72,(item.Id,pile?.Count,pile?.Held,_loot.Rules.GetValueOrDefault(item.Id),_loot.Owner.NotForSale.Contains(item.Id)),()=>ItemRow(item,pile?.Count,pile?.Held??0));

    /// <summary>Builds the rows that have come into view, and drops those that left it or have changed.</summary>
    private void ShowRows()
    {
        int total=_entries.Count==0 ? 0 : _entries[^1].Y+_entries[^1].Height;
        _rows.CustomMinimumSize=new Vector2(0,total);
        float view=_scroll.Size.Y,top=Math.Clamp(_scroll.ScrollVertical,0,Math.Max(0,total-view));
        var kept=new Dictionary<object,Control>();
        foreach(var entry in _entries)
        {
            if(entry.Y+entry.Height<top) continue;
            if(entry.Y>top+view) break;
            if(!_built.Remove(entry.Shown,out var row)) _rows.AddChild(row=entry.Build());
            row.Position=new Vector2(0,entry.Y);
            kept[entry.Shown]=row;
        }
        foreach(var gone in _built.Values) { _rows.RemoveChild(gone); gone.QueueFree(); }
        _built=kept;
    }

    private Control ItemRow(ItemDef item,int? count,int held)
    {
        var row=new Control{CustomMinimumSize=new Vector2(0,72)};
        bool loot=count!=null;
        var b=Btn(row,"",4,0,372,68,()=>{ if(loot) Collect(item,count!.Value); });
        var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
        Icon(b,symbol,5,5,58,tone);
        if(count>1) new StackBadge(At(b,new Control{MouseFilter=Control.MouseFilterEnum.Ignore},5,5,58,58),58).Count(count.Value);
        Txt(b,item.Name,76,0,count==0 && held>0?186:288,68,21,"d6cebf",bold:true,wrap:true);
        if(count==0 && held>0) Txt(b,$"{held} to assign",264,0,98,68,19,Muted,align:Right);
        HoverCard.Attach(b,()=>ItemCards.For(_loot.Owner,item,notes:Price(item)),()=>_sources.Visible ? _sources.GetGlobalRect() : null);
        if(!loot)
        {
            b.MouseDefaultCursorShape=Control.CursorShape.Arrow;
        }
        else
        {
            row.SetMeta(PileMeta,item.Id);
            if(count==0) b.Disabled=true;
            else ItemDrag.Source(b,()=>new(item.Id,(bag,slot,most)=>_loot.TakeTo(item.Id,bag,slot,most)));
        }
        var set=_loot.Rules.GetValueOrDefault(item.Id);
        for(int i=0;i<Actions.Length;i++)
        {
            var (rule,name)=Actions[i];
            var action=Btn(row,name,384+i*130,0,rule==LootRule.Destroy ? 156 : 126,68,()=>Choose(item.Id,rule),set==rule,18);
            action.TooltipText=set==rule ? "Click to turn this off" : "Now, and whenever it drops";
            action.Disabled=rule==LootRule.Sell && set!=rule && !_loot.CanAutoSell(item);
        }
        return row;
    }

    private static readonly (LootRule Rule,string Name)[] Actions=[(LootRule.Loot,"Auto-loot"),(LootRule.Sell,"Auto-sell"),(LootRule.Destroy,"Auto-destroy")];
    /// <summary>The next item moves under the mouse when one is dealt with. The second half of a double-click must not hit it.</summary>
    private const ulong ActionPause=200;
    private ulong _acted;

    /// <summary>A second click on the same action goes back to none.</summary>
    private void Choose(string id,LootRule rule)
    {
        ulong now=Time.GetTicksMsec();
        if(_acted>0 && now-_acted<ActionPause) return;
        _acted=now;
        _loot.SetRule(id,_loot.Rules.GetValueOrDefault(id)==rule ? LootRule.Manual : rule);
    }

    private void Collect(ItemDef item,int count)
    {
        if(count>1 && Input.IsKeyPressed(Key.Ctrl)) _prompt.Ask(item.Name,count,most=>_loot.Take(item.Id,most));
        else _loot.Take(item.Id);
    }

    private string? Price(ItemDef item)=>_loot.Owner.NotForSale.Contains(item.Id) ? "Not for sale" : LootLedger.AutoPrice(item) is >0 and var half ? $"Auto-sell pays {Coins.Of((int)half)}" : null;
}
