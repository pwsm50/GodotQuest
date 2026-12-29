using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

// Coins on the pointer. They are only an amount: until they are put somewhere, the purse or the bank still has them.
// So a lost connection, a zone change or a crash can neither lose nor double them. docs/reference/loot-and-inventory.md
public partial class CharacterSheetUI
{
    private int _coinsHeld;
    private bool _coinsOfBank;
    private readonly CoinPrompt _coinPrompt=new();
    internal CoinPrompt CoinPromptForTest=>_coinPrompt;
    /// <summary>How much is on the pointer, in copper.</summary>
    internal int CarriedCoins=>_coinsHeld;
    /// <summary>Coins over the world, and over the button that destroys.</summary>
    internal event Action<int>? CoinsDown, CoinsThrownAway;
    /// <summary>Into the bank, or below zero out of it.</summary>
    internal event Action<int>? CoinsBanked;
    /// <summary>Into the trade with a player, or else into the window for giving to a creature.</summary>
    internal event Action<int,bool>? CoinsGiven;

    private int CoinsIn(bool bank)=>bank ? _character.Inventory.Vault?.Copper??0 : Coins?.Invoke()??0;
    /// <summary>What the purse or the bank shows, without what is on the pointer.</summary>
    internal int CoinsLeftIn(bool bank)=>CoinsIn(bank)-(_coinsOfBank==bank ? _coinsHeld : 0);

    /// <summary>Lets the player take coins from an amount on the screen by a click, and put them back there.</summary>
    internal void TakeCoinsFrom(Label label,bool bank)
    {
        label.MouseFilter=Control.MouseFilterEnum.Stop;
        // A click here does not move the window.
        label.SetMeta(ItemDrag.SourceMeta,true);
        label.GuiInput+=e=>{
            if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Left} click) return;
            label.AcceptEvent();
            ClickCoins(bank,UnitAt(label,click.Position.X));
        };
    }

    /// <summary>Which of the four coins in a line that ends at the right edge is under the pointer.</summary>
    private static int UnitAt(Label label,float x)
    {
        var parts=label.Text.Split("  ");
        var font=label.GetThemeFont("font");
        int size=label.GetThemeFontSize("font_size");
        float right=label.Size.X;
        for(int i=parts.Length-1;i>0;i--)
            if(x>=(right-=font.GetStringSize("  "+parts[i],fontSize:size).X)) return Math.Min(i,3);
        return 0;
    }

    internal void ClickCoins(bool bank,int unit)
    {
        HideItem();
        if(_carried!=null) return;
        if(_coinsHeld>0) { DropCoins(bank ? _character.Inventory.Vault?.Own : _character.Inventory.Root); return; }
        if(CoinsIn(bank) is >0 and var most) _coinPrompt.Ask(most,unit,copper=>{ if(!IsCarrying && copper<=CoinsIn(bank)) CarryCoins(copper,bank); });
    }

    internal void CarryCoins(int copper,bool bank=false)
    {
        LetGo();
        (_coinsHeld,_coinsOfBank)=(copper,bank);
        _picture=new DragPicture(copper);
        GetParent().AddChild(_picture);
        if(_open) Refresh();
        else UpdateBag();
    }

    /// <summary>Puts the coins on the pointer where a container is: into a trade, to a creature, into the bank or to the player's own. False when there are none.</summary>
    internal bool DropCoins(InventoryItem? into)
    {
        if(_coinsHeld==0 || into==null) return false;
        var pack=_character.Inventory;
        var (copper,ofBank)=(_coinsHeld,_coinsOfBank);
        bool leaves=pack.OnTable(into), banked=pack.InVault(into);
        if(leaves && ofBank) { Notice?.Invoke(OutOfReach); return true; }
        if(copper>CoinsIn(ofBank)) copper=0;
        PutBack();
        if(copper==0) return true;
        if(leaves) CoinsGiven?.Invoke(copper,pack.InOffer(into));
        else if(banked!=ofBank) CoinsBanked?.Invoke(banked ? copper : -copper);
        return true;
    }

    private bool LeaveCoins(Action<int>? how)
    {
        if(_coinsHeld==0) return false;
        if(_coinsOfBank) Notice?.Invoke(OutOfReach);
        else how?.Invoke(_coinsHeld);
        return true;
    }
}
