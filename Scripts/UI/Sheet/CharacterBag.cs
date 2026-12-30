using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>A slot button that shows whatever its container holds at one index.</summary>
internal sealed class ItemCell(Button button,Label amount,Func<InventoryItem> bag,int index,int height)
{
    private TextureRect? _tile;
    private string? _shown="";
    private int _used, _count;
    private bool _marked;
    private int _icons;
    private readonly StackBadge _badge=new(button,Math.Min(120,height));
    internal StackBadge BadgeForTest=>_badge;
    internal Button Button=>button;
    /// <summary>The equipment slot whose picture this cell shows while it is empty.</summary>
    internal EquipSlot? Place { get; init; }
    internal InventoryItem Bag=>bag();
    internal int Index=>index;
    internal InventoryItem? Stack=>Bag.Slots.ElementAtOrDefault(index);

    internal void Update(bool marked)
    {
        if(marked!=_marked) Mark(button,_marked=marked);
        ShowItem();
        if(_tile!=null) _tile.Modulate=new Color(1,1,1,marked?.3f:1);
        if(Place!=null) button.Modulate=Stack==null ? CharacterSheetUI.Dim : Colors.White;
    }

    private void ShowItem()
    {
        var stack=Stack;
        var item=stack==null ? null : ItemDatabase.Get(stack.Id);
        amount.Text=stack is {Slots.Length:>0} ? $"{stack.Slots.Count(x=>x!=null)}/{stack.Slots.Length}" : "";
        if(_shown==stack?.Id && _used==(stack?.Used??0) && _count==(stack?.Count??0) && _icons==GameIcons.Version) return;
        _count=stack?.Count??0;
        _badge.Count(_count);
        _icons=GameIcons.Version;
        _shown=stack?.Id;
        _used=stack?.Used??0;
        if(_tile!=null) Folio.Discard(_tile);
        _tile=null;
        button.Text="";
        button.TooltipText=stack==null ? "Empty slot" : item==null ? stack.Id : "";
        int side=Math.Min(120,height)-8;
        if(stack==null && Place is {} place) _tile=CharacterSheetUI.EmptySlot(button,place,(120-side)/2,(height-side)/2,side);
        if(item==null) return;
        var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
        _tile=Icon(button,symbol,(120-side)/2,(height-side)/2,side,tone);
    }
}

public partial class CharacterSheetUI
{
    public event Action? OpenBook;
    public event Action? OpenJournal;
    internal event Action? OpenLoot;
    internal event Action? OpenSkills;
    internal event Action? OpenLockouts;
    internal event Action? OpenFactions;
    internal event Action? OpenKeyring;
    /// <summary>Tells of keys that have come on the keyring.</summary>
    internal event Action<IReadOnlyList<string>>? KeysHung;
    internal event Action<string>? Notice;
    public Func<int>? Coins { get; set; }
    private Button _delete=null!;
    internal Button DeleteForTest=>_delete;
    private Label _money=null!,_waiting=null!;
    private readonly ItemCell[] _cells=new ItemCell[12];
    private readonly List<BagWindow> _bags=[];
    // What the cursor carries. It comes from a container slot or from worn gear, and stays there until it is dropped.
    // Something from the ground has no such place, and lies in Inventory.Hand until it gets one. So does what the
    // wheel takes from a stack, and _home is where that goes back to.
    private DraggedItem? _carried;
    private DragPicture? _picture;
    private InventoryItem? _source,_carriedStack;
    private int _index,_carriedCount,_pictured;
    private (InventoryItem Bag,int Index,InventoryItem Held)? _home;
    private EquipSlot? _carriedGear;
    private readonly AmountPrompt _prompt=new();
    internal event Action? InventoryChanged;
    internal event Action<ItemUse>? ItemUsed;
    internal IReadOnlyList<BagWindow> BagWindows=>_bags;
    internal Button CellForTest(int i)=>_cells[i].Button;
    internal AmountPrompt PromptForTest=>_prompt;
    internal Label MoneyForTest=>_money;
    internal bool IsCarrying=>_carried!=null || _coinsHeld>0;
    internal string? CarriedId=>_carried?.Id;

    internal static (string,int) ItemSymbol(ItemDef item)=>GameIcons.Item(item.Id) is {} icon ? (icon,0) :
        item.Kind==ItemKind.Other ? (Keyring.IsKey(item.Id) ? "key" : item.Id,item.BagSlots>0?2:4) : Symbol(item.Slot);

    private void BuildInventory(Control p)
    {
        AddChild(_prompt);
        AddChild(_coinPrompt);
        Txt(p,"INVENTORY",964,852,340,56,30,Gold,true);
        _money=Txt(p,"",1306,852,442,56,25,Gold,align:Right);
        TakeCoinsFrom(_money,false);
        HoverCard.Attach(_money,()=>IsCarrying ? [] : CampCheck.UI.Coins.Weights(Coins?.Invoke()??0));
        Rule(p,964,912,788);
        _delete=Btn(p,"Destroy",1632,922,112,56,DeleteCarried,size:21);
        ItemDrag.Source(_delete,()=>null,item=>ThrownAway?.Invoke(item,Input.IsKeyPressed(Key.Shift) ? 1 : 0));
        _waiting=Txt(p,"",964,918,640,58,20,Muted);
        for(int i=0;i<_cells.Length;i++)
            _cells[i]=MakeCell(p,964+i%6*132,988+i/6*144,128,()=>_character.Inventory.Root,i);
    }

    internal ItemCell MakeCell(Control parent,int x,int y,int height,Func<InventoryItem> bag,int i)
    {
        ItemCell cell=null!;
        var button=Btn(parent,"",x,y,120,height,()=>ClickCell(cell),size:21);
        var amount=Txt(button,"",4,height-40,112,34,21,Gold,align:Center,bold:true);
        amount.ZIndex=1;
        amount.AddThemeColorOverride("font_outline_color",Colors.Black);
        amount.AddThemeConstantOverride("outline_size",5);
        cell=new(button,amount,bag,i,height);
        button.GuiInput+=e=>{
            if(e is InputEventMouseButton {ShiftPressed:true,ButtonIndex:>=MouseButton.WheelUp and <=MouseButton.WheelRight} wheel)
            {
                // Some systems turn the wheel sideways while Shift is down.
                button.AcceptEvent();
                if(wheel.Pressed) CountOut(cell,wheel.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelRight);
                return;
            }
            if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right,ShiftPressed:false}) return;
            if(cell.Stack is {Slots.Length:>0} container) { button.AcceptEvent(); ToggleBag(container); }
            // One that tells about the item on the pointer. Any other opens its window, which HoverCard does.
            else if(IsCarrying && ItemUse.Carried(_character.Inventory,cell.Bag,cell.Index) is {} use) { button.AcceptEvent(); Use(use); }
        };
        HoverCard.Attach(button,()=>{
            bool opens=cell.Stack is {Slots.Length:>0};
            var cards=Describe(cell);
            if(cards.Length>0) cards[0].Sight=cards[0].Sight! with {Mine=true,NeedsShift=opens};
            return cards;
        });
        ItemDrag.Source(button,()=>Pick(cell),item=>{
            HideItem();
            Drop(item,cell,Input.IsKeyPressed(Key.Shift)?1:0);
        });
        return cell;
    }

    private Card[] Describe(ItemCell cell)=>!IsCarrying && cell.Stack is {} stack && ItemDatabase.Get(stack.Id) is {} item ? ItemCards.For(_character,item,stack) : [];

    /// <summary>A slot that only shows something, with the same description as the player's own.</summary>
    internal ItemCell MakeView(Control parent,int x,int y,int height,Func<InventoryItem> bag,int i,EquipSlot? place=null)
    {
        var button=Btn(parent,"",x,y,120,height,()=>{},size:21);
        var amount=Txt(button,"",4,height-40,112,34,21,Gold,align:Center,bold:true);
        amount.ZIndex=1;
        var cell=new ItemCell(button,amount,bag,i,height){Place=place};
        HoverCard.Attach(button,()=>Describe(cell));
        return cell;
    }

    /// <summary>Puts the carried item in the first free slot of a container.</summary>
    internal void DropCarried(InventoryItem into)
    {
        if(DropCoins(into) || _carried is not {} held) return;
        int free=Array.IndexOf(into.Slots,null);
        if(into==_character.Inventory.Handing)
        {
            // One piece for each place: as many as the player counted out, and one of a whole stack.
            int given=0;
            int most=InHand ? _pictured : Math.Max(1,_carriedCount);
            for(;free>=0 && given<most && held.Slot(into,free,1);free=Array.IndexOf(into.Slots,null)) given++;
            if(given>0) { AfterMove(); return; }
        }
        else if(free>=0 && held.Slot(into,free,_carriedCount)) { AfterMove(); return; }
        Notice?.Invoke(free<0 ? "There is no free place." : Refusal(held,into));
        PutBack();
    }

    private string Refusal(DraggedItem item,InventoryItem to)=>
        _character.Inventory.LeavesOwner(to) && ItemDatabase.Get(item.Id) is {IsNoDrop:true} bound ?
            $"{bound.Name} is No Drop and cannot be {(_character.Inventory.InOffer(to) ? "traded" : "shared")}."
        : to.Id==Keyring.RingId ? "Only keys go on the keyring."
        : _character.Inventory.IsInner(to) ? InnerBag
        : !Inventory.Takes(to,item.Id) ? $"{ItemDatabase.Get(item.Id)!.Name} is too large for {ItemDatabase.Get(to.Id)!.Name}."
        : ItemDatabase.Get(item.Id) is {BagSlots:>0} bag && (to.Id!="" || _character.Inventory.InOffer(to)) ?
            to.Id!="" ? $"Only an empty bag goes into another one. Empty the {bag.Name} first." : $"The {bag.Name} has a filled bag in it. Take that one out first."
        : NotThere;

    private const string InnerBag="A bag inside another bag stays closed. Take it out first.";

    /// <summary>A right-click opens a bag, or the window of an item.</summary>
    internal static bool TakesRightClick(ItemCell cell)=>
        cell.Stack is {} stack && (stack.Slots.Length>0 || ItemDatabase.Get(stack.Id)!=null);

    internal void Use(ItemUse? use)
    {
        // What identifies another item needs that one under the pointer.
        if(use==null || IsCarrying && !Game.Combat.CombatEngine.Identifies(use.Item)) return;
        HideItem();
        ItemUsed?.Invoke(use);
    }

    /// <summary>Uses an item from a hotbar: a worn one first, then the first in the bags that has a charge left. A bag opens or closes.</summary>
    internal void UseFromBar(string id)
    {
        if(ItemDatabase.Get(id) is not {} item) return;
        if(item.BagSlots>0)
        {
            if((_character.Inventory.Root.Slots.OfType<InventoryItem>().Concat(_character.Inventory.Root.Contents())).FirstOrDefault(s=>s.Id==id) is {} bag) ToggleBag(bag);
            else Notice?.Invoke($"You have no {item.Name}.");
        }
        else if(ItemUse.Find(_character,id) is {} use) Use(use);
        else Notice?.Invoke($"You have no {item.Name}.");
    }

    private DraggedItem? Pick(ItemCell cell)=>Pick(cell.Bag,cell.Index);
    private DraggedItem? Pick(InventoryItem from,int i)
    {
        HideItem();
        if(IsCarrying) return null;
        if(from.Slots.ElementAtOrDefault(i) is not {} stack || _character.Inventory is {Sealed:true} pack && pack.InOffer(from)) return null;
        if(_character.Inventory.IsLocked(from,i)) { Notice?.Invoke("That is on sale. Close your stall first."); return null; }
        return new(stack.Id,
            (to,dest,count)=>from.Slots[i]==stack && (to==from && dest==i ||
                (count>0 && count<stack.Count ? _character.Inventory.Split(from,i,to,dest,count) : _character.Inventory.Move(from,i,to,dest))),
            (slot,count)=>{
                if(from.Slots[i]!=stack || _character.Inventory.OnTable(from) || ItemDatabase.Get(stack.Id) is not {} item) return NotThere;
                if(_character.CannotEquip(item,slot) is {} reason) return reason;
                var old=_character.GetEquippedItem(slot);
                if(old is {IsNoDrop:true} && _character.Inventory.LeavesOwner(from)) return $"{old.Name} is No Drop and cannot be shared.";
                int used=_character.EquippedUsed(slot), worn=_character.EquippedCount(slot), have=old==item && item.StackLimit>1 ? worn : 0;
                int add=Math.Min(count>0 && count<stack.Count ? count : stack.Count,item.StackLimit-have);
                if(add<=0) return "That stack is full.";
                // The old item needs the place that the new one leaves.
                if(old!=null && have==0 && add<stack.Count) return NotThere;
                bool trades=old!=null && have==0, back=trades && Inventory.Takes(from,old!.Id);
                if(trades && !back && !_character.Inventory.HasRoom(old!.Id)) return _character.Inventory.NoRoomFor(old.Id);
                _character.Equip(item.Id,slot,have+add,stack.Used);
                if(add<stack.Count) stack.Count-=add;
                else from.Slots[i]=back ? new(){Id=old!.Id,Count=worn,Used=used} : null;
                // The old one is too large for this bag and goes to another place.
                if(trades && !back) _character.Inventory.Receive(new(){Id=old!.Id,Count=worn,Used=used,Slots=[]});
                return null;
            },
            (count,really)=>{
                var pack=_character.Inventory;
                if(from.Slots[i]!=stack || !pack.Holds(from) || pack.OnTable(from) || pack.InVault(from) || pack.IsLocked(from,i)) return null;
                bool part=count>0 && count<stack.Count;
                if(really && part) stack.Count-=count;
                else if(really) from.Slots[i]=null;
                return part ? new(){Id=stack.Id,Count=count,Used=stack.Used} : stack;
            });
    }

    private const string NotThere="That item cannot go there.";

    private void Drop(DraggedItem item,ItemCell cell,int count)
    {
        if(PutInside(item,cell.Stack,count,out bool asked)) { AfterMove(); return; }
        // Loot of a server's corpse arrives later, so nobody asks for it twice.
        if(asked && item is {Wear:null,Out:null}) return;
        if(item.Slot(cell.Bag,cell.Index,count)) AfterMove();
        else Notice?.Invoke(Refusal(item,cell.Bag));
    }

    /// <summary>Puts an item into the container it was dropped on: onto stacks of its own kind first, then into free places.
    /// What does not fit stays where it was. False when nothing went in.</summary>
    /// <param name="count">How many of a stack. 0 for all.</param>
    private static bool PutInside(DraggedItem item,InventoryItem? container,int count,out bool asked)
    {
        asked=false;
        if(container is not {Slots:{Length:>0} places}) return false;
        int Inside()=>places.Where(s=>s?.Id==item.Id).Sum(s=>s!.Count);
        int limit=ItemDatabase.Get(item.Id)?.StackLimit??1, before=Inside();
        var own=Enumerable.Range(0,places.Length).Where(i=>limit>1 && places[i] is {} s && s.Id==item.Id && s.Count<limit);
        var free=Enumerable.Range(0,places.Length).Where(i=>places[i]==null);
        foreach(int i in own.ToList().Concat(free.ToList()))
        {
            int left=count-(Inside()-before);
            if(count>0 && left<=0) break;
            asked=true;
            // A place that is not full means that there is no more.
            if(!item.Slot(container,i,count>0 ? left : 0) || places[i]?.Count<limit) break;
        }
        return Inside()>before;
    }

    private void ClickCell(ItemCell cell)
    {
        HideItem();
        if(DropCoins(cell.Bag)) return;
        if(_carried is {} held) { Drop(held,cell,_carriedCount); return; }
        if(cell.Stack is not {} stack || ItemDatabase.Get(stack.Id) is not {} item) return;
        if(Input.IsKeyPressed(Key.Shift) && item.Kind!=ItemKind.Other)
        {
            if(_character.OpenSlot(item) is {} open) { if(Pick(cell) is {} worn) Wear(worn,open,0); }
            else Notice?.Invoke(_character.GetEquippedItem(item.Slot)==null ? _character.CannotEquip(item,item.Slot)!
                : $"You are already wearing something there ({ItemDatabase.SlotDisplayName(item.Slot)}).");
            return;
        }
        if(Input.IsKeyPressed(Key.Ctrl) && stack.Count>1)
        {
            _prompt.Ask(item.Name,stack.Count,count=>{ if(cell.Stack==stack && !IsCarrying) Take(count); });
            return;
        }
        Take(0);

        void Take(int count)
        {
            if(Pick(cell) is not {} picked) return;
            (_source,_index,_carriedStack)=(cell.Bag,cell.Index,stack);
            Carry(picked,item,count>0 && count<stack.Count ? count : 0,stack.Count);
        }
    }

    private void ClickGear(EquipSlot slot)
    {
        HideItem();
        if(_coinsHeld>0) { PutBack(); return; }
        if(_carried is {} held)
        {
            if(!Fits(held,slot)) Notice?.Invoke(NotThere);
            else Wear(held,slot,_carriedCount);
            return;
        }
        if(_character.GetEquippedItem(slot) is not {} worn) return;
        if(Input.IsKeyPressed(Key.Shift))
        {
            int all=_character.EquippedCount(slot), left=_character.Inventory.Store(worn.Id,all,_character.EquippedUsed(slot));
            if(left>0) Notice?.Invoke(_character.Inventory.NoRoomFor(worn.Id));
            if(left==all) return;
            Leave(slot,worn,left);
            AfterMove();
            return;
        }
        if(PickGear(slot) is not {} picked) return;
        _carriedGear=slot;
        Carry(picked,worn,0,_character.EquippedCount(slot));
    }

    private void Carry(DraggedItem picked,ItemDef item,int count,int all)
    {
        (_carried,_carriedCount)=(picked,count);
        _pictured=count>0?count:all;
        _picture=new DragPicture(item,_pictured);
        GetParent().AddChild(_picture);
        if(_open) Refresh();
        else UpdateBag();
    }

    /// <summary>Puts back what is carried, and drops the question of how many to take.</summary>
    internal void StopCarrying()
    {
        _prompt.Close();
        _coinPrompt.Close();
        PutDownOwn();
    }

    private bool InHand=>IsCarrying && _character.Inventory.InHand(_source);
    private bool HasHome=>_home is {} home && home.Held==_character.Inventory.Lifted && _character.Inventory.Holds(home.Bag);

    /// <summary>When windows close, only something without a place to go back to stays on the pointer.</summary>
    private void PutDownOwn() { if(!InHand || HasHome) PutBack(); }

    /// <summary>Shift and the wheel over a slot: one more of a stack comes on the pointer, or one goes back into the slot.</summary>
    private void CountOut(ItemCell cell,bool take)
    {
        var pack=_character.Inventory;
        if(!IsCarrying && !take || IsCarrying && !InHand && !HoldCarried()) return;
        bool first=pack.Lifted==null;
        if(!(take ? pack.LiftFrom(cell.Bag,cell.Index,1) : pack.PutOne(cell.Bag,cell.Index)))
        {
            if(!take && pack.Lifted is {} held && cell.Stack==null) Notice?.Invoke(Refusal(_carried!,cell.Bag));
            return;
        }
        if(first) _home=(cell.Bag,cell.Index,pack.Lifted!);
        HideItem();
        AfterMove();
    }

    /// <summary>What was clicked is still in its slot. To count it, it has to come out. False for worn gear and for what does not stack.</summary>
    private bool HoldCarried()
    {
        var pack=_character.Inventory;
        if(_source is not {} from || _carriedStack is not {} stack || !pack.LiftFrom(from,_index,_carriedCount>0 ? _carriedCount : stack.Count)) return false;
        _home=(from,_index,pack.Lifted!);
        LetGo();
        CarryLifted();
        return true;
    }

    /// <summary>Takes what <see cref="Inventory.Hand"/> holds on the pointer.</summary>
    private void CarryLifted()
    {
        var pack=_character.Inventory;
        if(IsCarrying || pack.Lifted is not {} stack) return;
        if(ItemDatabase.Get(stack.Id) is not {} item || Pick(pack.Hand!,0) is not {} picked) { pack.EmptyHand(); return; }
        (_source,_index,_carriedStack)=(pack.Hand,0,stack);
        Carry(picked,item,0,stack.Count);
    }

    /// <summary>Lets go of the carried item, which never left its place. What is only in hand goes into the bags,
    /// and stays on the pointer when they are full. False when nothing was carried.</summary>
    internal bool PutBack()
    {
        if(!IsCarrying) return false;
        bool moves=InHand;
        if(InHand && !(HasHome ? _character.Inventory.PutAway(_home!.Value.Bag,_home.Value.Index) : _character.Inventory.PutAway())) Notice?.Invoke(_character.Inventory.NoRoomFor(_carried!.Id));
        LetGo();
        if(moves) InventoryChanged?.Invoke();
        if(_open) Refresh();
        else UpdateBag();
        return true;
    }

    private void LetGo()
    {
        _carried=null;
        _source=_carriedStack=null;
        _carriedGear=null;
        _carriedCount=_coinsHeld=0;
        _picture?.QueueFree();
        _picture=null;
    }

    private static bool Fits(DraggedItem item,EquipSlot slot)=>
        item.Wear!=null && ItemDatabase.Get(item.Id)?.Fits(slot)==true;

    private void Wear(DraggedItem item,EquipSlot slot,int count)
    {
        if(item.Wear!(slot,count) is {} reason) Notice?.Invoke(reason);
        else AfterMove();
    }

    private DraggedItem? PickGear(EquipSlot slot)
    {
        HideItem();
        if(IsCarrying || _character.GetEquippedItem(slot) is not {} worn) return null;
        return new(worn.Id,(to,dest,_)=>TakeOff(slot,worn,to,dest),(other,_)=>_character.MoveEquipped(slot,other),(_,really)=>{
            if(_character.GetEquippedItem(slot)!=worn) return null;
            var all=new InventoryItem{Id=worn.Id,Count=_character.EquippedCount(slot),Used=_character.EquippedUsed(slot)};
            if(really) _character.SetWornCount(slot,0);
            return all;
        });
    }

    private void BindGear(Button button,EquipSlot slot)
    {
        button.Pressed+=()=>ClickGear(slot);
        button.GuiInput+=e=>{
            if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right} || !IsCarrying || ItemUse.Equipped(_character,slot) is not {} use) return;
            button.AcceptEvent();
            Use(use);
        };
        ItemDrag.Source(button,()=>PickGear(slot),item=>{
            HideItem();
            Wear(item,slot,0);
        },item=>Fits(item,slot));
    }

    private bool TakeOff(EquipSlot slot,ItemDef worn,InventoryItem to,int dest)
    {
        if(_character.GetEquippedItem(slot)!=worn) return false;
        int all=_character.EquippedCount(slot), used=_character.EquippedUsed(slot);
        if(to.Slots[dest] is not {} held || held.Id==worn.Id && worn.StackLimit>1)
        {
            int left=_character.Inventory.StoreAt(to,dest,worn.Id,all,used);
            if(left==all) return false;
            Leave(slot,worn,left);
            return true;
        }
        // Dropping on another piece for the same slot trades places.
        if(!Inventory.Takes(to,worn.Id) || _character.Inventory.OnTable(to) || worn.IsNoDrop && _character.Inventory.LeavesOwner(to) || held.Count>(ItemDatabase.Get(held.Id)?.StackLimit??1) || !_character.Equip(held.Id,slot,held.Count,held.Used)) return false;
        to.Slots[dest]=new(){Id=worn.Id,Count=all,Used=used};
        return true;
    }

    /// <summary>Keeps only what is left of a worn stack.</summary>
    private void Leave(EquipSlot slot,ItemDef worn,int left)
    {
        _character.SetWornCount(slot,left);
    }

    /// <summary>Why something under the pointer can neither be dropped nor deleted.</summary>
    internal const string OutOfReach="Put it in your inventory first.";
    /// <summary>The player lets go of an item over the world, or over the button that deletes it, with how many of a stack.</summary>
    internal event Action<DraggedItem,int>? PutDown, ThrownAway;

    /// <summary>The world was clicked. False when nothing was carried.</summary>
    internal bool DropOnGround()
    {
        if(LeaveCoins(CoinsDown)) return true;
        if(_carried is not {} held) return false;
        PutDown?.Invoke(held,_carriedCount);
        return true;
    }

    /// <summary>What was carried is no longer the player's.</summary>
    internal void Removed()=>AfterMove();

    private void DeleteCarried()
    {
        if(!LeaveCoins(CoinsThrownAway) && _carried is {} held) ThrownAway?.Invoke(held,_carriedCount);
    }

    public override void _Notification(int what)
    {
        if(what!=NotificationDragEnd || ItemDrag.End() is not {} left || GetViewport() is not {} view) return;
        // The button is still down when Escape ends a drag.
        if(view.GuiIsDragSuccessful() || Input.IsMouseButtonPressed(MouseButton.Left) || view.GuiGetHoveredControl()!=null) return;
        PutDown?.Invoke(left,Input.IsKeyPressed(Key.Shift) ? 1 : 0);
    }

    private void AfterMove()
    {
        LetGo();
        _character.Inventory.Recover();
        InventoryChanged?.Invoke();
        if(_open) Refresh();
        else UpdateBag();
    }

    internal void ToggleBag(InventoryItem container)
    {
        HideItem();
        if(_bags.Find(b=>b.Container==container) is {} open) { open.Close(); return; }
        if(_character.Inventory.IsInner(container)) { Notice?.Invoke(InnerBag); return; }
        bool isNew=container.Window==null;
        container.Window??=new(){X=Math.Min(.5f+_bags.Count%4*.1f,1),Y=.35f+_bags.Count/4%3*.2f};
        var window=new BagWindow(this,container);
        window.Closed+=()=>{
            HideItem();
            _bags.Remove(window);
            if(!_open && _bags.Count==0) PutDownOwn();
        };
        _bags.Add(window);
        // A sibling, so that closing the character sheet leaves it open.
        GetParent().AddChild(window);
        if(isNew) window.FindPlace(_bags.Where(b=>b!=window).Select(b=>b.Area));
        UpdateBag();
    }

    /// <summary>Opens every bag in the inventory, or closes them when all are open. Those of the bank are left alone.</summary>
    internal void ToggleAllBags()
    {
        var all=_character.Inventory.Root.Slots.OfType<InventoryItem>().Where(b=>b.Slots.Length>0).ToList();
        if(all.Count==0) { Notice?.Invoke("You have no bags."); return; }
        var closed=all.Where(b=>!_bags.Exists(w=>w.Container==b)).ToList();
        foreach(var bag in closed.Count>0 ? closed : all) ToggleBag(bag);
    }

    internal bool IsCarried(ItemCell cell)=>_source==cell.Bag && _index==cell.Index;

    internal void UpdateBag()
    {
        // Something else may have used up the coins.
        if(_coinsHeld>CoinsIn(_coinsOfBank)) LetGo();
        _money.Text=CampCheck.UI.Coins.Of(CoinsLeftIn(false),true);
        // Another class loadout or a sale elsewhere can take the carried item away.
        if(_carriedStack!=null && (_source!.Slots[_index]!=_carriedStack || !_character.Inventory.Holds(_source)) ||
            _carriedGear is {} slot && _character.GetEquippedItem(slot)?.Id!=_carried?.Id || InHand && _carriedStack!.Count!=_pictured) LetGo();
        CarryLifted();
        if(KeysHung!=null && _character.Inventory.NewKeys is {Count:>0} hung)
        {
            string[] news=[..hung];
            hung.Clear();
            KeysHung(news);
        }
        int extra=_character.Inventory.Waiting;
        _waiting.Text=extra>0 ? $"{extra} items waiting for space" : "";
        foreach(var cell in _cells) cell.Update(IsCarried(cell));
        foreach(var window in _bags.ToArray())
            if(_character.Inventory.Holds(window.Container) && !_character.Inventory.IsInner(window.Container)) window.UpdateCells();
            else window.Close();
    }
}
