using CampCheck.Game.Items;
using CampCheck.Net;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

// What the raid won and bids for with its points. The server has these items: a player sends a bid, and whoever keeps the points sees all
// of them and says who gets it. docs/reference/dkp.md
internal partial class LootWindow
{
    private List<DkpLots> _lots=[];
    /// <summary>When bidding ends on the clock of this game, by item.</summary>
    private readonly Dictionary<int,ulong> _ends=[];
    private readonly Dictionary<int,Label> _clocks=[];
    /// <summary>What the player has typed or chosen and not sent. News must not take it away.</summary>
    private readonly Dictionary<int,string> _offers=[],_winners=[],_prices=[];

    internal Action<DkpAct,string,Action<BinaryWriter>>? AskDkp;
    internal Action? OpenAwards;
    internal IReadOnlyList<DkpLots> LotsForTest=>_lots;
    internal Control? BidPartForTest(int lot,string part)=>_built.Values.Select(r=>r.FindChild(part+lot,true,false)).OfType<Control>().FirstOrDefault();

    /// <param name="fresh">There is something among them that the player has not seen yet.</param>
    internal void SetLots(List<DkpLots> lots,bool fresh)
    {
        _lots=lots;
        ulong now=Time.GetTicksMsec();
        _ends.Clear();
        foreach(var lot in lots.SelectMany(g=>g.All))
            if(lot.LeftMs>0) _ends[lot.Id]=now+(ulong)lot.LeftMs;
        foreach(var kept in new[]{_offers,_winners,_prices})
            foreach(int gone in kept.Keys.Where(id=>!lots.Any(g=>g.All.Any(l=>l.Id==id))).ToList()) kept.Remove(gone);
        if(!fresh) { if(Visible) RefreshList(); return; }
        bool automatic=!Visible || _automatic;
        Open();
        _automatic=automatic;
    }

    /// <summary>Something still waits for this player, so the window stays open.</summary>
    private bool HasBidding=>_lots.Any(g=>g.Keeps ? g.All.Count>0 : g.All.Any(l=>l.Raided && l.LeftMs!=0));

    private void Say(DkpAct act,int lot,int number,string text="")=>AskDkp?.Invoke(act,text,w=>{ w.Write(lot); w.Write(number); });

    private void AddLots()
    {
        foreach(var guild in _lots)
        {
            bool unwanted=guild.All.Any(l=>l.LeftMs==0 && l.Bids.Count==0);
            Add(60,("dkp",guild.Guild,guild.Balance,guild.Keeps,unwanted),()=>{
                var row=new Control{CustomMinimumSize=new Vector2(0,60)};
                Txt(row,guild.All.Any(l=>l.MayBid) || guild.Keeps ? $"You have {guild.Balance:N0} DKP" : $"{guild.Guild} bids with DKP",8,0,370,58,25,Gold,true);
                if(!guild.Keeps) return row;
                if(unwanted) Btn(row,"Release unwanted",384,2,216,54,()=>Say(DkpAct.ReleaseUnwanted,0,0),size:19).Name="Unwanted0";
                Btn(row,"Award DKP",610,2,208,54,()=>OpenAwards?.Invoke(),size:19);
                return row;
            });
            foreach(var lot in guild.All)
            {
                if(ItemDatabase.Get(lot.Item) is not {} item) continue;
                bool refused=_loot.Owner.Inventory.Refuses(lot.Item);
                Add(72,(lot.Id,lot.Mine,State(lot),lot.MayBid,refused),()=>LotRow(guild,lot,item,refused));
                if(!guild.Keeps) continue;
                if(lot.Bids.Count>0) Add(lot.Bids.Count*38+4,(lot.Id,"bids",State(lot),string.Join('|',lot.Bids)),()=>BidRows(lot));
                Add(66,(lot.Id,"decide",State(lot),string.Join('|',lot.People)),()=>DecideRow(guild,lot,item));
            }
        }
    }

    private static int State(DkpLots.Lot lot)=>Math.Sign(lot.LeftMs);

    private Control LotRow(DkpLots guild,DkpLots.Lot lot,ItemDef item,bool refused)
    {
        var row=new Control{CustomMinimumSize=new Vector2(0,72)};
        var b=Btn(row,"",4,0,372,68,()=>{});
        b.MouseDefaultCursorShape=Control.CursorShape.Arrow;
        var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
        Icon(b,symbol,5,5,58,tone);
        if(lot.Count>1) new StackBadge(At(b,new Control{MouseFilter=Control.MouseFilterEnum.Ignore},5,5,58,58),58).Count(lot.Count);
        Txt(b,item.Name,76,4,288,36,item.Name.Length>22 ? 17 : 20,item.IsMythical ? "b57bff" : "d6cebf",bold:true).TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        Txt(b,lot.From,76,36,288,28,17,Muted);
        HoverCard.Attach(b,()=>ItemCards.For(_loot.Owner,item),()=>_sources.Visible ? _sources.GetGlobalRect() : null);
        if(lot.LeftMs>0)
        {
            var clock=Txt(row,"",694,0,126,68,28,Gold,bold:true,align:Center);
            _clocks[lot.Id]=clock;
            ShowClock(lot.Id,clock);
        }
        if(lot.LeftMs<0) Txt(row,"Bidding has not begun",394,0,420,68,22,Muted);
        else if(lot.LeftMs==0)
        {
            Txt(row,"Bidding is over",394,0,220,68,22,Muted);
            Txt(row,lot.Mine>=0 ? $"You bid {lot.Mine:N0}" : "No bid from you",594,0,206,68,22,lot.Mine>=0 ? White : Muted,align:Right);
        }
        else if(!lot.MayBid) Txt(row,lot.Raided ? "Only the guild bids" : "You were not there",394,0,290,68,22,Muted);
        else if(refused) Txt(row,"You have one already",394,0,290,68,22,Muted);
        else
        {
            var field=At(row,new LineEdit{MaxLength=7,PlaceholderText="Bid",Name="Offer"+lot.Id},384,2,136,64);
            Field(field,24);
            field.Text=_offers.TryGetValue(lot.Id,out string? typed) ? typed : lot.Mine>=0 ? lot.Mine.ToString() : "";
            void Send()
            {
                if(!int.TryParse(field.Text.Trim(),out int amount) || amount<0) { field.SelectAll(); return; }
                _offers.Remove(lot.Id);
                field.ReleaseFocus();
                Say(DkpAct.Bid,lot.Id,amount);
            }
            field.TextChanged+=t=>_offers[lot.Id]=t;
            field.TextSubmitted+=_=>Send();
            Btn(row,lot.Mine>=0 ? "Change" : "Bid",528,2,104,64,Send,lot.Mine<0,20).Name="Bid"+lot.Id;
            if(lot.Mine>=0) Btn(row,"×",638,2,52,64,()=>{ _offers.Remove(lot.Id); Say(DkpAct.Bid,lot.Id,-1); },size:26).Name="Withdraw"+lot.Id;
        }
        return row;
    }

    /// <summary>All bids, the highest first. Once bidding is over, a click on one chooses it.</summary>
    private Control BidRows(DkpLots.Lot lot)
    {
        var rows=new Control{CustomMinimumSize=new Vector2(0,lot.Bids.Count*38+4)};
        for(int i=0;i<lot.Bids.Count;i++)
        {
            var bid=lot.Bids[i];
            var line=Btn(rows,"",84,i*38,736,36,()=>{ if(lot.LeftMs==0) Pick(lot,bid.Name); });
            line.AddThemeStyleboxOverride("normal",Style("ffffff06","ffffff00"));
            Txt(line,bid.Name,16,0,290,36,20,i==0 ? Gold : White,bold:i==0);
            Txt(line,$"{bid.Amount:N0} DKP",316,0,170,36,20,i==0 ? Gold : White,bold:i==0);
            Txt(line,$"has {bid.Balance:N0}",500,0,220,36,18,Muted,align:Right);
        }
        return rows;
    }

    /// <summary>The bid of that player becomes the price, or nothing if they did not bid.</summary>
    private void Pick(DkpLots.Lot lot,string name)
    {
        _winners[lot.Id]=name;
        _prices[lot.Id]=(lot.Bids.Find(b=>b.Name==name)?.Amount ?? 0).ToString();
        // The row shows it anew.
        foreach(var (key,row) in _built.Where(b=>b.Key is ValueTuple<int,string,int,string> k && k.Item1==lot.Id && k.Item2=="decide").ToList())
        {
            _built.Remove(key);
            _rows.RemoveChild(row);
            row.QueueFree();
        }
        ShowRows();
    }

    private Control DecideRow(DkpLots guild,DkpLots.Lot lot,ItemDef item)
    {
        var row=new Control{CustomMinimumSize=new Vector2(0,66)};
        if(lot.LeftMs>0)
        {
            Btn(row,"Close bidding",84,2,200,54,()=>Say(DkpAct.Close,lot.Id,0),size:19).Name="Close"+lot.Id;
            Btn(row,"+30 seconds",294,2,180,54,()=>Say(DkpAct.Start,lot.Id,30),size:19).Name="More"+lot.Id;
            return row;
        }
        if(lot.LeftMs<0)
        {
            Btn(row,"Start bidding",84,2,200,54,()=>Say(DkpAct.Start,lot.Id,guild.Seconds),true,19).Name="Start"+lot.Id;
            Btn(row,"Close bidding",294,2,180,54,()=>Say(DkpAct.Close,lot.Id,0),size:19).Name="Close"+lot.Id;
        }
        else
        {
            var names=lot.Bids.Select(b=>b.Name).Union(lot.People).ToList();
            string chosen=_winners.GetValueOrDefault(lot.Id,lot.Bids.Count>0 ? lot.Bids[0].Name : "");
            var who=At(row,new Dropdown{Name="Winner"+lot.Id},84,2,244,54);
            Field(who,19);
            who.AddItem("Who gets it…");
            foreach(string name in names) who.AddItem(lot.Bids.Find(b=>b.Name==name) is {} bid ? $"{name}  ·  {bid.Amount:N0}" : name);
            who.Select(Math.Max(0,names.IndexOf(chosen)+1));
            var price=At(row,new LineEdit{MaxLength=7,PlaceholderText="DKP",Name="Price"+lot.Id},336,2,112,54);
            Field(price,20);
            price.Text=_prices.GetValueOrDefault(lot.Id,lot.Bids.Find(b=>b.Name==chosen)?.Amount.ToString() ?? "");
            price.TextChanged+=t=>_prices[lot.Id]=t;
            var give=Btn(row,"Confirm",456,2,130,54,()=>{
                if(!int.TryParse(price.Text.Trim(),out int amount) || amount<0) { price.GrabFocus(); return; }
                Say(DkpAct.Give,lot.Id,amount,names[who.Selected-1]);
            },true,20);
            give.Name="Give"+lot.Id;
            give.Disabled=who.Selected<1;
            who.ItemSelected+=n=>{ if(n>0) Pick(lot,names[(int)n-1]); };
            Btn(row,"Bid again",594,2,112,54,()=>Say(DkpAct.Start,lot.Id,guild.Seconds),size:18).Name="Start"+lot.Id;
        }
        if(!item.IsMythical) Btn(row,"Release",714,2,106,54,()=>Say(DkpAct.Release,lot.Id,0),size:18).Name="Release"+lot.Id;
        return row;
    }

    private void TickLots()
    {
        foreach(var (id,label) in _clocks.ToArray())
            if(IsInstanceValid(label) && !label.IsQueuedForDeletion()) ShowClock(id,label);
            else _clocks.Remove(id);
    }

    private void ShowClock(int id,Label label)
    {
        ulong now=Time.GetTicksMsec(),end=_ends.GetValueOrDefault(id);
        int left=end<=now ? 0 : (int)((end-now+999)/1000);
        string text=$"{left/60}:{left%60:00}";
        if(label.Text!=text) label.Text=text;
    }
}
