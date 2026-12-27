using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>A slot button that shows whatever its container holds at one index.</summary>
internal sealed class ItemCell(Button button,Label amount,Func<InventoryItem> bag,int index,int height)
{
    private TextureRect? _tile;
    private string? _shown="";
    private bool _marked;
    private int _icons;
    internal Button Button=>button;
    internal InventoryItem Bag=>bag();
    internal int Index=>index;
    internal InventoryItem? Stack=>Bag.Slots.ElementAtOrDefault(index);

    internal void Update(bool marked)
    {
        if(marked!=_marked) Mark(button,_marked=marked);
        ShowItem();
        if(_tile!=null) _tile.Modulate=new Color(1,1,1,marked?.3f:1);
    }

    private void ShowItem()
    {
        var stack=Stack;
        var item=stack==null ? null : ItemDatabase.Get(stack.Id);
        amount.Text=stack==null || item==null ? "" : stack.Slots.Length>0 ? $"{stack.Slots.Count(x=>x!=null)}/{stack.Slots.Length}" :
            stack.Count>1 ? $"×{stack.Count}" : item.ItemType;
        if(_shown==stack?.Id && _icons==GameIcons.Version) return;
        _icons=GameIcons.Version;
        _shown=stack?.Id;
        _tile?.QueueFree();
        _tile=null;
        button.Text=item==null ? stack?.Id??"" : "";
        button.TooltipText=stack==null ? "Empty slot" : item?.Kind!=ItemKind.Other ? "" :
            $"{item.Name}  ·  {item.ItemType}\nSell value  {Currency.Format(item.ValueCopper)}";
        if(item==null) return;
        var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
        int side=height-42;
        _tile=Icon(button,symbol,(120-side)/2,6,side,tone);
    }
}

public partial class CharacterSheetUI
{
    public event Action? OpenBook;
    public event Action? OpenJournal;
    internal event Action? OpenLoot;
    internal event Action<string>? Notice;
    public Func<int>? Coins { get; set; }
    private Label _money=null!,_inventoryHint=null!;
    private readonly ItemCell[] _cells=new ItemCell[12];
    private readonly List<BagWindow> _bags=[];
    // What the cursor carries. It comes from a container slot or from worn gear, and stays there until it is dropped.
    private DraggedItem? _carried;
    private DragPicture? _picture;
    private InventoryItem? _source,_carriedStack;
    private int _index,_carriedCount;
    private EquipSlot? _carriedGear;
    private readonly AmountPrompt _prompt=new();
    private Button _sell=null!;
    private int _confirmValue;
    internal Func<int,bool>? CreditSale;
    internal event Action? InventoryChanged;
    internal IReadOnlyList<BagWindow> BagWindows=>_bags;
    internal Button CellForTest(int i)=>_cells[i].Button;
    internal AmountPrompt PromptForTest=>_prompt;
    internal bool IsCarrying=>_carried!=null;
    internal string? CarriedId=>_carried?.Id;

    internal static (string,int) ItemSymbol(ItemDef item)=>GameIcons.Item(item.Id) is {} icon ? (icon,0) :
        item.Kind==ItemKind.Other ? (item.Id,item.BagSlots>0?2:4) : Symbol(item.Slot);

    private void BuildInventory(Control p)
    {
        AddChild(_prompt);
        Txt(p,"INVENTORY",964,1040,340,56,30,Gold,true);
        _money=Txt(p,"",1306,1040,442,56,25,Gold,align:Right);
        _money.TooltipText="Copper  ·  Silver  ·  Gold  ·  Platinum";
        Rule(p,964,1100,788);
        _inventoryHint=Txt(p,"",964,1106,788,58,20,Muted);
        _sell=Btn(p,"Sell",1482,1108,272,54,SellSelected,size:21);
        for(int i=0;i<_cells.Length;i++)
            _cells[i]=MakeCell(p,964+i%6*132,1176+i/6*144,128,()=>_character.Inventory.Root,i,_root);
    }

    internal ItemCell MakeCell(Control parent,int x,int y,int height,Func<InventoryItem> bag,int i,Control tipRoot)
    {
        ItemCell cell=null!;
        var button=Btn(parent,"",x,y,120,height,()=>ClickCell(cell),size:21);
        cell=new(button,Txt(button,"",4,height-36,112,34,21,Gold,align:Center,bold:true),bag,i,height);
        button.GuiInput+=e=>{
            if(e is InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right} && cell.Stack is {Slots.Length:>0} container)
            {
                button.AcceptEvent();
                ToggleBag(container);
            }
        };
        button.MouseEntered+=()=>{
            if(cell.Stack is {} entry && ItemDatabase.Get(entry.Id) is {Kind:not ItemKind.Other} item) ShowItem(item,tipRoot);
        };
        button.MouseExited+=HideItem;
        FollowRow(button,()=>_tip);
        ItemDrag.Source(button,()=>Pick(cell),item=>{
            HideItem();
            Drop(item,cell,Input.IsKeyPressed(Key.Shift)?1:0);
        });
        return cell;
    }

    private DraggedItem? Pick(ItemCell cell)
    {
        HideItem();
        if(IsCarrying) return null;
        var from=cell.Bag;
        int i=cell.Index;
        if(cell.Stack is not {} stack) return null;
        return new(stack.Id,
            (to,dest,count)=>from.Slots[i]==stack && (to==from && dest==i ||
                (count>0 && count<stack.Count ? _character.Inventory.Split(from,i,to,dest,count) : _character.Inventory.Move(from,i,to,dest))),
            ()=>{
                if(from.Slots[i]!=stack || ItemDatabase.Get(stack.Id) is not {} item) return false;
                var old=_character.GetEquippedItem(item.Slot);
                if(!_character.Equip(item.Id)) return false;
                from.Slots[i]=old==null ? null : new(){Id=old.Id};
                return true;
            });
    }

    private void Drop(DraggedItem item,ItemCell cell,int count)
    {
        if(item.Slot(cell.Bag,cell.Index,count)) AfterMove();
        else Notice?.Invoke("That item cannot go there.");
    }

    private void ClickCell(ItemCell cell)
    {
        HideItem();
        _confirmValue=0;
        if(_carried is {} held) { Drop(held,cell,_carriedCount); return; }
        if(cell.Stack is not {} stack || ItemDatabase.Get(stack.Id) is not {} item) return;
        if(Input.IsKeyPressed(Key.Shift) && item.Kind!=ItemKind.Other)
        {
            if(_character.GetEquippedItem(item.Slot)!=null) Notice?.Invoke($"You are already wearing something there ({ItemDatabase.SlotDisplayName(item.Slot)}).");
            else if(Pick(cell)?.Wear?.Invoke()==true) AfterMove();
            else Notice?.Invoke("Your class cannot equip that item.");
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
        _confirmValue=0;
        if(_carried is {} held)
        {
            if(!Fits(held,slot)) Notice?.Invoke("That item cannot go there.");
            else Wear(held);
            return;
        }
        if(_character.GetEquippedItem(slot) is not {} worn) return;
        if(Input.IsKeyPressed(Key.Shift))
        {
            if(_character.Inventory.Store(worn.Id)>0) { Notice?.Invoke("Your inventory is full."); return; }
            _character.Unequip(slot);
            AfterMove();
            return;
        }
        if(PickGear(slot) is not {} picked) return;
        _carriedGear=slot;
        Carry(picked,worn,0,1);
    }

    private void Carry(DraggedItem picked,ItemDef item,int count,int all)
    {
        (_carried,_carriedCount)=(picked,count);
        _picture=new DragPicture(item,count>0?count:all);
        GetParent().AddChild(_picture);
        if(_open) Refresh();
        else UpdateBag();
    }

    /// <summary>Lets go of the carried item, which never left its place. False when nothing was carried.</summary>
    internal bool PutBack()
    {
        if(!IsCarrying) return false;
        LetGo();
        if(_open) Refresh();
        else UpdateBag();
        return true;
    }

    private void LetGo()
    {
        _carried=null;
        _source=_carriedStack=null;
        _carriedGear=null;
        _carriedCount=_confirmValue=0;
        _picture?.QueueFree();
        _picture=null;
    }

    private static bool Fits(DraggedItem item,EquipSlot slot)=>
        item.Wear!=null && ItemDatabase.Get(item.Id) is {Kind:not ItemKind.Other} def && def.Slot==slot;

    private void Wear(DraggedItem item)
    {
        if(item.Wear!()) AfterMove();
        else Notice?.Invoke("Your class cannot equip that item.");
    }

    private DraggedItem? PickGear(EquipSlot slot)
    {
        HideItem();
        if(IsCarrying || _character.GetEquippedItem(slot) is not {} worn) return null;
        return new(worn.Id,(to,dest,_)=>TakeOff(slot,worn,to,dest),()=>true);
    }

    private void BindGear(Button button,EquipSlot slot)
    {
        button.Pressed+=()=>ClickGear(slot);
        ItemDrag.Source(button,()=>PickGear(slot),item=>{
            HideItem();
            Wear(item);
        },item=>Fits(item,slot));
    }

    private bool TakeOff(EquipSlot slot,ItemDef worn,InventoryItem to,int dest)
    {
        if(_character.GetEquippedItem(slot)!=worn) return false;
        if(to.Slots[dest] is not {} held)
        {
            if(_character.Inventory.StoreAt(to,dest,worn.Id)>0) return false;
            _character.Unequip(slot);
            return true;
        }
        // Dropping on another piece for the same slot trades places.
        if(ItemDatabase.Get(held.Id) is not {Kind:not ItemKind.Other} next || next.Slot!=slot || !_character.Equip(next.Id)) return false;
        to.Slots[dest]=new(){Id=worn.Id};
        return true;
    }

    private void AfterMove()
    {
        LetGo();
        _character.Inventory.Recover();
        InventoryChanged?.Invoke();
        if(_open) Refresh();
        else UpdateBag();
    }

    private int SaleCount=>_carriedCount>0 ? _carriedCount : _carriedStack?.Count??0;
    private int SaleValue=>_carriedStack is {} stack && !stack.Slots.Any(x=>x!=null) ? (ItemDatabase.Get(stack.Id)?.ValueCopper??0)*SaleCount : 0;

    private void SellSelected()
    {
        int value=SaleValue;
        if(value<=0 || _source!.Slots[_index]!=_carriedStack) return;
        if(_confirmValue!=value)
        {
            _confirmValue=value;
            UpdateBag();
            return;
        }
        if(CreditSale?.Invoke(value)!=true) return;
        if((_carriedStack!.Count-=SaleCount)<=0) _source.Slots[_index]=null;
        AfterMove();
    }

    internal void ToggleBag(InventoryItem container)
    {
        HideItem();
        if(_bags.Find(b=>b.Container==container) is {} open) { open.Close(); return; }
        container.Window??=new(){X=Math.Min(.5f+_bags.Count%4*.1f,1),Y=.35f+_bags.Count/4%3*.2f};
        var window=new BagWindow(this,container);
        window.Closed+=()=>{
            HideItem();
            _bags.Remove(window);
            if(!_open && _bags.Count==0) PutBack();
        };
        _bags.Add(window);
        // A sibling, so that closing the character sheet leaves it open.
        GetParent().AddChild(window);
        UpdateBag();
    }

    internal bool IsCarried(ItemCell cell)=>_source==cell.Bag && _index==cell.Index;

    internal void UpdateBag()
    {
        _money.Text=Currency.Format(Coins?.Invoke()??0,true);
        // Another class loadout or a sale elsewhere can take the carried item away.
        if(_carriedStack!=null && (_source!.Slots[_index]!=_carriedStack || !_character.Inventory.Holds(_source)) ||
            _carriedGear is {} slot && _character.GetEquippedItem(slot)?.Id!=_carried?.Id) LetGo();
        int value=SaleValue;
        _sell.Visible=value>0;
        _sell.Text=(_confirmValue==value ? "Confirm " : "Sell ")+Currency.Format(value);
        _inventoryHint.Size=new(_sell.Visible?510:788,58);
        int extra=_character.Inventory.Overflow.Count;
        _inventoryHint.Text=extra>0 ? $"{extra} items waiting for space" :
            IsCarrying ? "Click a slot to drop  ·  Esc puts it back" : "Click or drag to move  ·  Shift-click equips  ·  Ctrl-click splits  ·  Right-click opens a bag";
        foreach(var cell in _cells) cell.Update(IsCarried(cell));
        foreach(var window in _bags.ToArray())
            if(_character.Inventory.Holds(window.Container)) window.UpdateCells();
            else window.Close();
    }
}
