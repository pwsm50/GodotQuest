using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>What the character has in the bank. Items move as in the inventory, coins with the two buttons.</summary>
internal partial class BankWindow : CanvasLayer
{
    private const int Pitch=126, Left=24, SharedLeft=554, Narrow=552, Wide=700;
    private readonly CharacterSheetUI _sheet;
    private readonly Panel _panel;
    private readonly Label _title,_kept,_carried,_sharedLabel;
    private readonly Button _close;
    private readonly CoinFields _coins;
    private readonly ItemCell[] _own=new ItemCell[Vault.OwnPlaces],_shared=new ItemCell[Vault.SharedPlaces];
    private readonly Func<int> _purse;
    private Vault _vault=new();

    /// <summary>Copper to put into the bank, or below zero to take out.</summary>
    internal event Action<int>? Moved;
    internal event Action? Closed;
    internal Button OwnForTest(int i)=>_own[i].Button;
    internal Button SharedForTest(int i)=>_shared[i].Button;
    internal LineEdit CoinForTest(int i)=>_coins[i];
    internal Label MoneyForTest(bool bank)=>bank ? _kept : _carried;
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
        sheet.TakeCoinsFrom(_kept,true);
        sheet.TakeCoinsFrom(_carried,false);
        HoverCard.Attach(_carried,()=>sheet.IsCarrying ? [] : Coins.Weights(_purse()));
        _coins=new(_panel,Left,477,Pitch);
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
        _coins.Clear();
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
        _kept.Text=Coins.Of(_sheet.CoinsLeftIn(true),true);
        _carried.Text=Coins.Of(_sheet.CoinsLeftIn(false),true);
    }

    private void MoveCoins(bool deposit)
    {
        int most=deposit ? _purse() : _vault.Copper;
        int amount=_coins.Empty ? most : (int)Math.Min(_coins.Typed,most);
        _coins.Clear();
        for(int i=0;i<4;i++) _coins[i].ReleaseFocus();
        if(amount>0) Moved?.Invoke(deposit ? amount : -amount);
    }
}
