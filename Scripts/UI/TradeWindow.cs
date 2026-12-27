using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>A trade with another player: what each of them gives, and whether they accept it.</summary>
internal partial class TradeWindow : CanvasLayer
{
    internal const int Places=8;
    private const int Pitch=126, Left=24, RightSide=554;
    private static readonly (string Name,int Worth)[] Units=[("p",1000),("g",100),("s",10),("c",1)];
    private readonly Label _title,_theirName,_theirCoins,_status;
    private readonly Button _accept;
    private readonly Panel _theirs;
    private readonly LineEdit[] _coins=new LineEdit[4];
    private readonly ItemCell[] _give=new ItemCell[Places],_get=new ItemCell[Places];
    private readonly Func<int> _purse;
    private Inventory _pack;
    private readonly InventoryItem _none=new(){Slots=new InventoryItem?[Places]};
    private InventoryItem _shown;
    private bool _filling,_theyAccept;

    internal ushort Partner {get;private set;}
    internal string PartnerName {get;private set;}="";
    internal List<InventoryItem> Theirs {get;private set;}=[];
    internal event Action<int>? Priced;
    internal event Action<bool>? Accepted;
    internal event Action? Ended;
    internal Button AcceptForTest=>_accept;
    internal Button GiveForTest(int i)=>_give[i].Button;
    internal LineEdit CoinForTest(int i)=>_coins[i];
    internal bool TheyAcceptForTest=>_theyAccept;

    internal TradeWindow(CharacterSheetUI sheet,Inventory pack,Func<int> purse)
    {
        (_pack,_purse,_shown)=(pack,purse,_none);
        Layer=25;
        var root=Root(this,"TradeRoot");
        var p=Box(root,0,0,1078,600,"101219","76603c",22);
        _=new FloatingPanel(root,p,"TradeRoot",.7f,new Vector2(.5f,.3f));
        _title=Txt(p,"",28,14,940,62,32,Gold,true);
        Btn(p,"×",990,18,64,56,()=>Ended?.Invoke(),size:32);
        Rule(p,24,84,1030);
        Txt(p,"You give",Left+4,94,480,40,23,Gold);
        _theirName=Txt(p,"",RightSide+4,94,490,40,23,Gold);
        _theirs=Box(p,RightSide-8,136,514,340,"0a0c12","241f19",16);
        for(int i=0;i<Places;i++)
        {
            int x=i%4*Pitch, y=144+i/4*134;
            _give[i]=sheet.MakeCell(p,Left+x,y,128,()=>_pack.Offer??_none,i,root);
            _get[i]=sheet.MakeView(p,RightSide+x,y,128,()=>_shown,i,root);
        }
        for(int i=0;i<4;i++)
        {
            _coins[i]=At(p,new LineEdit{MaxLength=6,PlaceholderText="0"},Left+i*Pitch,418,88,52);
            Field(_coins[i],22);
            _coins[i].TextChanged+=_=>Price();
            Txt(p,Units[i].Name,Left+i*Pitch+94,418,26,52,23,Gold);
        }
        _theirCoins=Txt(p,"",RightSide+4,418,486,52,24,Gold);
        Rule(p,24,492,1030);
        _status=Txt(p,"",28,504,700,80,20,Muted,wrap:true);
        _accept=Btn(p,"Accept",744,514,310,60,()=>Accepted?.Invoke(!_pack.Sealed),true);
        Hide();
    }

    internal void Open(Inventory pack,ushort partner,string name)
    {
        (_pack,Partner,PartnerName)=(pack,partner,name);
        _title.Text=$"Trade with {name}";
        _filling=true;
        foreach(var coin in _coins) coin.Text="";
        _filling=false;
        Show([],0,false);
        Show();
    }

    internal void Show(List<InventoryItem> goods,int copper,bool accepts)
    {
        Theirs=goods;
        _shown=new(){Slots=goods.Concat(Enumerable.Repeat<InventoryItem?>(null,Places)).Take(Places).ToArray()};
        _theirCoins.Text=copper>0 ? Currency.Format(copper) : "";
        _theyAccept=accepts;
        _theirName.Text=accepts ? $"{PartnerName} accepts" : $"{PartnerName} gives";
        _theirName.AddThemeColorOverride("font_color",new Color(accepts ? Green : Gold));
        _theirs.AddThemeStyleboxOverride("panel",Style("0a0c12",accepts ? Green : "241f19",16));
    }

    public override void _Process(double delta)
    {
        if(!Visible) return;
        foreach(var cell in _give) cell.Update(false);
        foreach(var cell in _get) cell.Update(false);
        bool closed=_pack.Sealed;
        foreach(var coin in _coins) if(coin.Editable==closed) { coin.Editable=!closed; if(closed) coin.ReleaseFocus(); }
        _accept.Text=closed ? "Take back" : "Accept";
        _status.Text=closed ? $"Waiting for {PartnerName}." : "Click or drag items here from your inventory. Any change means that both have to accept again.";
    }

    private void Price()
    {
        if(_filling) return;
        long sum=0;
        for(int i=0;i<4;i++) if(int.TryParse(_coins[i].Text,out int n) && n>0) sum+=(long)n*Units[i].Worth;
        int most=_pack.OfferCopper+_purse();
        if(sum>most)
        {
            sum=most;
            _filling=true;
            for(int i=0,left=most;i<4;left%=Units[i++].Worth) _coins[i].Text=left/Units[i].Worth is >0 and var n ? n.ToString() : "";
            _filling=false;
        }
        Priced?.Invoke((int)sum);
    }
}
