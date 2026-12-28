using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Four things and some coins for a creature, and what it holds from before. docs/reference/quests.md</summary>
internal partial class GiveWindow : CanvasLayer
{
    internal const int Places=4;
    private const int Pitch=126, Left=24, Small=44, MostShown=11;
    private static readonly (string Name,int Worth)[] Units=[("p",1000),("g",100),("s",10),("c",1)];
    private readonly Label _title,_holds;
    private readonly Button _give;
    private readonly LineEdit[] _coins=new LineEdit[4];
    private readonly ItemCell[] _cells=new ItemCell[Places];
    private readonly Control _held;
    private readonly Func<int> _purse;
    private readonly Func<InventoryItem?> _things;
    private readonly CharacterState _character;
    private readonly InventoryItem _none=new(){Slots=new InventoryItem?[Places]};
    private IReadOnlyList<int> _holding=[];
    private string _shown="";
    private int _icons=-1;
    private bool _filling;

    internal event Action? Given, Cancelled;
    internal Button GiveForTest=>_give;
    internal Button CancelForTest {get;}
    internal Button CellForTest(int i)=>_cells[i].Button;
    internal LineEdit CoinForTest(int i)=>_coins[i];
    internal int HeldForTest=>_held.GetChildren().Count(c=>!c.IsQueuedForDeletion());

    /// <param name="things">What lies in the four places. They are in the inventory, so that a save has them.</param>
    internal GiveWindow(CharacterSheetUI sheet,CharacterState character,Func<InventoryItem?> things,Func<int> purse)
    {
        (_character,_things,_purse)=(character,things,purse);
        Layer=25;
        var root=Root(this,"GiveRoot");
        var p=Box(root,0,0,552,508,"101219","76603c",22);
        _=new FloatingPanel(root,p,"GiveRoot",.7f,new Vector2(.7f,.35f));
        _title=Txt(p,"",28,14,440,62,30,Gold,true);
        _title.ClipText=true;
        Btn(p,"×",476,18,56,56,()=>Cancelled?.Invoke(),size:32);
        Rule(p,24,84,504);
        for(int i=0;i<Places;i++) _cells[i]=sheet.MakeCell(p,Left+i*Pitch,100,128,()=>_things()??_none,i);
        for(int i=0;i<4;i++)
        {
            _coins[i]=At(p,new LineEdit{MaxLength=6,PlaceholderText="0"},Left+i*Pitch,242,88,52);
            Field(_coins[i],22);
            _coins[i].TextChanged+=_=>Clamp();
            Txt(p,Coins.For(Units[i].Name)+Units[i].Name,Left+i*Pitch+90,242,28,52,16,Gold);
        }
        Rule(p,24,310,504);
        _holds=Txt(p,"",28,318,496,36,20,Muted);
        _held=At(p,new Control{MouseFilter=Control.MouseFilterEnum.Ignore},Left,358,504,Small);
        Rule(p,24,416,504);
        _give=Btn(p,"Give",24,430,246,60,()=>Given?.Invoke(),true);
        CancelForTest=Btn(p,"Cancel",282,430,246,60,()=>Cancelled?.Invoke());
        Hide();
    }

    internal void Open(string name)
    {
        _title.Text=$"Give to {name}";
        _title.TooltipText=name;
        _filling=true;
        foreach(var coin in _coins) coin.Text="";
        _filling=false;
        _shown="";
        _icons=-1;
        Show();
    }

    /// <summary>What the creature holds may change while the window is open, because others give it something too.</summary>
    internal void ShowHolding(IReadOnlyList<int> holding)
    {
        string now=string.Join(",",holding);
        if(_icons==GameIcons.Version && now==_shown) return;
        (_shown,_icons,_holding)=(now,GameIcons.Version,holding.ToList());
        foreach(var old in _held.GetChildren()) { _held.RemoveChild(old); old.QueueFree(); }
        _holds.Text=_holding.Count==0 ? "It holds nothing for a quest." : _holding.Count>MostShown ? $"It already holds {_holding.Count} things, the first of them:" : "It already holds:";
        int x=0;
        foreach(int number in _holding.Take(MostShown))
        {
            if(DroppedItems.FindId(number) is not {} id || ItemDatabase.Get(id) is not {} item) continue;
            var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
            var icon=Icon(_held,symbol,x,0,Small,tone);
            icon.MouseFilter=Control.MouseFilterEnum.Stop;
            HoverCard.Attach(icon,()=>ItemCards.For(_character,item));
            x+=Small+2;
        }
    }

    internal int Copper
    {
        get
        {
            long sum=0;
            for(int i=0;i<4;i++) if(int.TryParse(_coins[i].Text,out int n) && n>0) sum+=(long)n*Units[i].Worth;
            return (int)Math.Min(sum,_purse());
        }
    }

    public override void _Process(double delta)
    {
        if(!Visible) return;
        foreach(var cell in _cells) cell.Update(false);
        _give.Disabled=Copper==0 && _things()?.Slots.Any(s=>s!=null)!=true;
    }

    /// <summary>Nobody can give more than they have.</summary>
    private void Clamp()
    {
        if(_filling) return;
        long sum=0;
        for(int i=0;i<4;i++) if(int.TryParse(_coins[i].Text,out int n) && n>0) sum+=(long)n*Units[i].Worth;
        if(sum<=_purse()) return;
        _filling=true;
        for(int i=0,left=_purse();i<4;left%=Units[i++].Worth) _coins[i].Text=left/Units[i].Worth is >0 and var n ? n.ToString() : "";
        _filling=false;
    }
}
