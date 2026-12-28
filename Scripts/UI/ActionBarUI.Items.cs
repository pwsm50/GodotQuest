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
        var count=bar.Counts[slot]=Txt(bar.Images[slot]!,"",0,38,Cell-4,26,19,Gold,true,Right);
        count.AddThemeColorOverride("font_outline_color",Colors.Black);
        count.AddThemeConstantOverride("outline_size",5);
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
            string amount=Amount(item);
            if(label.Text!=amount) label.Text=amount;
        }
    }

    private Color ItemTint(ItemDef item,Label? count)=>count?.Text=="0" ? new Color(.35f,.35f,.38f) : _engine.ItemBeingCast==item.Id ? new Color(.62f,.86f,1.15f) : Colors.White;

    private void ShowItemTip(Bar bar,int index,ItemDef item)
    {
        var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
        string key=bar==_active ? "   ·   "+KeyBindings.Name(GameAction.Slot1+index) : "";
        var tip=_tip=Tip(_top,640,symbol,tone,item.Name,item.ItemType+key);
        var use=ItemUse.Find(_character,item.Id);
        var lines=new List<string>();
        if(item.BagSlots>0) lines.Add("Opens and closes the bag.");
        if(!string.IsNullOrWhiteSpace(item.Description)) lines.Add(item.Description);
        if(use!=null && item.Click is {Charges:>0} && item.StackLimit<=1) lines.Add($"Charges: {use.Left()}");
        if(_character.Inventory.CountOf(item.Id)==0 && use is not {Worn:true}) lines.Add("You carry none.");
        var body=Txt(tip,string.Join("\n",lines),34,160,570,80,24,White,wrap:true);
        tip.Size=new(640,202+Math.Max(80,body.GetMinimumSize().Y));
        Follow(tip,_top.GetLocalMousePosition());
    }
}
