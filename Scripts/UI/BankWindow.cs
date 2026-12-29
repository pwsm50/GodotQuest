using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>What the character has in the bank. Items move as in the inventory, coins with the two buttons.</summary>
internal partial class BankWindow : CanvasLayer
{
    private const int Pitch=126, Left=24, SharedLeft=554, Narrow=552, Wide=700;
    private static readonly (string Name,int Worth)[] Units=[("p",1000),("g",100),("s",10),("c",1)];
    private readonly CharacterSheetUI _sheet;
    private readonly Panel _panel;
    private readonly Label _title,_kept,_carried,_sharedLabel;
    private readonly Button _close;
    private readonly LineEdit[] _coins=new LineEdit[4];
    private readonly ItemCell[] _own=new ItemCell[Vault.OwnPlaces],_shared=new ItemCell[Vault.SharedPlaces];
    private readonly Func<int> _purse;
    private Vault _vault=new();

    /// <summary>Copper to put into the bank, or below zero to take out.</summary>
    internal event Action<int>? Moved;
    internal event Action? Closed;
    internal Button OwnForTest(int i)=>_own[i].Button;
    internal Button SharedForTest(int i)=>_shared[i].Button;
    internal LineEdit CoinForTest(int i)=>_coins[i];
    internal Button DepositForTest {get;}
    internal Button WithdrawForTest {get;}

    internal BankWindow(CharacterSheetUI sheet,Func<int> purse)
    {
        (_sheet,_purse)=(sheet,purse);
        Layer=24;
        var root=Root(this,"BankRoot");
        _panel=Box(root,0,0,Wide,616,"101219","76603c",22);
        _=new FloatingPanel(root,_panel,"BankRoot",.7f,new Vector2(.62f,.3f));
        _title=Txt(_panel,"",28,14,460,62,30,Gold,true);
        _close=Btn(_panel,"×",0,18,60,56,()=>Closed?.Invoke(),size:32);
        for(int i=0;i<_own.Length;i++) _own[i]=sheet.MakeCell(_panel,Left+i%4*Pitch,96+i/4*134,128,()=>_vault.Own,i);
        _sharedLabel=Txt(_panel,"Shared",SharedLeft,366,120,36,20,Muted,align:Center);
        _sharedLabel.TooltipText="All your characters in this world reach these places. No Drop items cannot go there.";
        _sharedLabel.MouseFilter=Control.MouseFilterEnum.Stop;
        for(int i=0;i<_shared.Length;i++) _shared[i]=sheet.MakeCell(_panel,SharedLeft,96+i*134,128,()=>_vault.Shared,i);
        Rule(_panel,24,374,504);
        Txt(_panel,"In the bank",Left+4,386,170,40,23,Muted);
        _kept=Txt(_panel,"",196,386,330,40,23,Gold,align:Right);
        Txt(_panel,"With you",Left+4,426,170,40,23,Muted);
        _carried=Txt(_panel,"",196,426,330,40,23,Gold,align:Right);
        _carried.MouseFilter=Control.MouseFilterEnum.Stop;
        HoverCard.Attach(_carried,()=>Coins.Weights(_purse()));
        for(int i=0;i<4;i++)
        {
            _coins[i]=At(_panel,new LineEdit{MaxLength=7,PlaceholderText="0"},Left+i*Pitch,478,92,50);
            Field(_coins[i],22);
            Txt(_panel,Coins.For(Units[i].Name)+Units[i].Name,Left+i*Pitch+94,478,28,50,16,Gold);
        }
        DepositForTest=Btn(_panel,"Deposit",Left,544,248,54,()=>MoveCoins(true),size:22);
        WithdrawForTest=Btn(_panel,"Withdraw",Left+256,544,248,54,()=>MoveCoins(false),size:22);
        DepositForTest.TooltipText=WithdrawForTest.TooltipText="Without an amount, everything.";
        Hide();
    }

    internal void Open(Vault vault,string banker,bool shared)
    {
        _vault=vault;
        _title.Text=banker;
        ShowShared(shared);
        foreach(var coin in _coins) coin.Text="";
        Show();
    }

    internal void ShowShared(bool shared)
    {
        foreach(var cell in _shared) cell.Button.Visible=shared;
        _sharedLabel.Visible=shared;
        _panel.Size=new(shared ? Wide : Narrow,_panel.Size.Y);
        _close.Position=new(_panel.Size.X-84,18);
    }

    public override void _Process(double delta)
    {
        if(!Visible) return;
        foreach(var cell in _own.Concat(_shared)) cell.Update(_sheet.IsCarried(cell));
        _kept.Text=Coins.Of(_vault.Copper,true);
        _carried.Text=Coins.Of(_purse(),true);
    }

    private void MoveCoins(bool deposit)
    {
        long sum=0;
        for(int i=0;i<4;i++) if(int.TryParse(_coins[i].Text,out int n) && n>0) sum+=(long)n*Units[i].Worth;
        int most=deposit ? _purse() : _vault.Copper;
        int amount=_coins.All(c=>string.IsNullOrWhiteSpace(c.Text)) ? most : (int)Math.Min(sum,most);
        foreach(var coin in _coins) { coin.Text=""; coin.ReleaseFocus(); }
        if(amount>0) Moved?.Invoke(deposit ? amount : -amount);
    }
}
