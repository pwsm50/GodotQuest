using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// Items on a hotbar. A slot only names the item, which stays where it is in the bags or worn, so the slot survives
/// when the last one is used up and works again with the next. See docs/reference/item-effects.md#hotbars.
/// </summary>
public partial class ActionBarUI
{
    internal const string ItemPrefix="item:";
    private const double CountSeconds=.2;
    private double _nextCount;
    /// <summary>The item on the pointer, if one was picked up, and the way to put it back.</summary>
    internal Func<string?>? PickedUp { get; set; }
    internal Action? PutBack { get; set; }
    internal event Action<string>? ItemPressed;
    internal event Action<string>? Notice;

    internal static ItemDef? ItemOn(string? slot)=>slot?.StartsWith(ItemPrefix,StringComparison.Ordinal)==true ? ItemDatabase.Get(slot[ItemPrefix.Length..]) : null;
    internal Label? CountForTest(int index,int bar=0)=>_bars[bar].Counts[index];
    private static bool Useful(ItemDef item)=>item.IsUsable || item.BagSlots>0;

    /// <summary>A click with an item on the pointer puts it on the slot. False when there was none.</summary>
    private bool TakePickedUp(Bar bar,int slot)
    {
        if(PickedUp?.Invoke() is not {} id || ItemDatabase.Get(id) is not {} item) return false;
        PutBack?.Invoke();
        if(Useful(item)) Assign(bar,slot,ItemPrefix+item.Id);
        else Notice?.Invoke($"{item.Name} does nothing when used, so it has no place on a hotbar.");
        return true;
    }

    private void Assign(Bar bar,int slot,string id)
    {
        bar.Data.Slots[slot]=id;
        HideTip();
        Render(bar);
    }

    private static string? DroppedItem(Variant data)=>ItemDrag.Read(data) is {} held && ItemDatabase.Get(held.Id) is {} item && Useful(item) ? ItemPrefix+item.Id : null;

    private void RenderItem(Bar bar,int slot,ItemDef item)
    {
        var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
        bar.Images[slot]=Icon(bar.Buttons[slot],symbol,0,0,Cell,tone);
        if(item.Click!=null) bar.Waits[slot]=new CooldownShade(bar.Images[slot]!,Cell);
        bar.Counts[slot]=new StackBadge(bar.Images[slot]!,Cell);
        _nextCount=0;
    }

    /// <summary>How many there are, or how many charges the next one to be used has.</summary>
    private string Amount(ItemDef item)
    {
        int have=_character.Inventory.CountOf(item.Id)+_character.EquippedItemIds.Where(e=>e.Value==item.Id).Sum(e=>_character.EquippedCount(e.Key));
        if(have==0) return "0";
        if(item.Click is {Charges:>0} && item.StackLimit<=1 && ItemUse.Find(_character,item.Id) is {} use && use.Left() is >=0 and var left) return left.ToString();
        return have>1 || item.StackLimit>1 ? have.ToString() : "";
    }

    private void UpdateItems(double delta)
    {
        if((_nextCount-=delta)>0) return;
        _nextCount=CountSeconds;
        foreach(var bar in _bars)
        for(int i=0;i<SlotsPerPage;i++)
        {
            if(bar.Counts[i] is not {} label || ItemOn(bar.Data.Slots[i]) is not {} item) continue;
            label.Write(Amount(item));
        }
    }

    private Color ItemTint(ItemDef item,Label? count)=>count?.Text=="0" ? new Color(.35f,.35f,.38f) : _engine.ItemBeingCast==item.Id ? new Color(.62f,.86f,1.15f) : Colors.White;

    /// <summary>The one that a press would use, with its charges.</summary>
    private Card[] DescribeItem(ItemDef item,string key)
    {
        var use=ItemUse.Find(_character,item.Id);
        bool worn=_character.EquippedItemIds.Values.Contains(item.Id), none=!worn && _character.Inventory.CountOf(item.Id)==0;
        var one=use==null ? null : new InventoryItem{Id=item.Id,Count=1,Used=item.Click is {Charges:>0} click && use.Left() is >=0 and var left ? click.Charges-left : 0};
        var cards=ItemCards.For(_character,item,one,!worn,key,none ? "You carry none." : null);
        cards[0].Sight=null;
        return cards;
    }
}
