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
    internal Button Button=>button;
    internal InventoryItem Bag=>bag();
    internal int Index=>index;
    internal InventoryItem? Stack=>Bag.Slots.ElementAtOrDefault(index);

    internal void Update(bool marked)
    {
        if(marked!=_marked) Mark(button,_marked=marked);
        var stack=Stack;
        var item=stack==null ? null : ItemDatabase.Get(stack.Id);
        amount.Text=stack==null || item==null ? "" : stack.Slots.Length>0 ? $"{stack.Slots.Count(x=>x!=null)}/{stack.Slots.Length}" :
            stack.Count>1 ? $"×{stack.Count}" : item.ItemType;
        if(_shown==stack?.Id) return;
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
    // The item offered for sale. Moving items never depends on it.
    private InventoryItem? _source;
    private int _index;
    private Button _sell=null!;
    private int _confirmValue;
    internal Func<int,bool>? CreditSale;
    internal event Action? InventoryChanged;
    internal IReadOnlyList<BagWindow> BagWindows=>_bags;
    internal Button CellForTest(int i)=>_cells[i].Button;

    internal static (string,int) ItemSymbol(ItemDef item)=>GameIcons.Item(item.Id) is {} icon ? (icon,0) :
        item.Kind==ItemKind.Other ? (item.Id,item.BagSlots>0?2:4) : Symbol(item.Slot);

    private void BuildInventory(Control p)
    {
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
        var button=Btn(parent,"",x,y,120,height,()=>SelectForSale(cell),size:21);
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
            if(item.Slot(cell.Bag,i,Input.IsKeyPressed(Key.Shift))) AfterMove();
            else Notice?.Invoke("That item cannot go there.");
        });
        return cell;
    }

    private DraggedItem? Pick(ItemCell cell)
    {
        HideItem();
        var from=cell.Bag;
        int i=cell.Index;
        if(cell.Stack is not {} stack) return null;
        return new(stack.Id,
            (to,dest,one)=>from.Slots[i]==stack && (to==from && dest==i ||
                (one && stack.Count>1 && to.Slots[dest]==null ? _character.Inventory.Split(from,i,to,dest) : _character.Inventory.Move(from,i,to,dest))),
            ()=>{
                if(from.Slots[i]!=stack || ItemDatabase.Get(stack.Id) is not {} item) return false;
                var old=_character.GetEquippedItem(item.Slot);
                if(!_character.Equip(item.Id)) return false;
                from.Slots[i]=old==null ? null : new(){Id=old.Id};
                return true;
            });
    }

    private void BindGear(Button button,EquipSlot slot)=>ItemDrag.Source(button,
        ()=>{
            HideItem();
            if(_character.GetEquippedItem(slot) is not {} worn) return null;
            return new(worn.Id,(to,dest,_)=>TakeOff(slot,worn,to,dest),()=>true);
        },
        item=>{
            HideItem();
            if(item.Wear!()) AfterMove();
            else Notice?.Invoke("Your class cannot equip that item.");
        },
        item=>item.Wear!=null && ItemDatabase.Get(item.Id) is {Kind:not ItemKind.Other} def && def.Slot==slot);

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
        _source=null;
        _confirmValue=0;
        _character.Inventory.Recover();
        InventoryChanged?.Invoke();
        if(_open) Refresh();
        else UpdateBag();
    }

    private void SelectForSale(ItemCell cell)
    {
        HideItem();
        _confirmValue=0;
        bool again=_source==cell.Bag && _index==cell.Index;
        _source=_open && !again && cell.Stack!=null ? cell.Bag : null;
        _index=cell.Index;
        UpdateBag();
    }

    private void SellSelected()
    {
        if(_source?.Slots[_index] is not {} stack || stack.Slots.Any(x=>x!=null)) return;
        int value=(ItemDatabase.Get(stack.Id)?.ValueCopper??0)*stack.Count;
        if(value<=0) return;
        if(_confirmValue!=value)
        {
            _confirmValue=value;
            UpdateBag();
            return;
        }
        if(CreditSale?.Invoke(value)!=true) return;
        _source.Slots[_index]=null;
        AfterMove();
    }

    private void ClearSale()
    {
        _source=null;
        _confirmValue=0;
        UpdateBag();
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
        };
        _bags.Add(window);
        // A sibling, so that closing the character sheet leaves it open.
        GetParent().AddChild(window);
        UpdateBag();
    }

    internal bool IsForSale(ItemCell cell)=>_source==cell.Bag && _index==cell.Index;

    internal void UpdateBag()
    {
        _money.Text=Currency.Format(Coins?.Invoke()??0,true);
        // Auto-loot can add to a stack, but a sold or replaced one is no longer on offer.
        var selected=_source!=null && (_source==_character.Inventory.Root || _character.Inventory.Holds(_source)) ? _source.Slots[_index] : null;
        if(selected==null) _source=null;
        int value=selected==null ? 0 : (ItemDatabase.Get(selected.Id)?.ValueCopper??0)*selected.Count;
        _sell.Visible=value>0 && !selected!.Slots.Any(x=>x!=null);
        _sell.Text=(_confirmValue==value ? "Confirm " : "Sell ")+Currency.Format(value);
        _inventoryHint.Size=new(_sell.Visible?510:788,58);
        int extra=_character.Inventory.Overflow.Count;
        _inventoryHint.Text=extra>0 ? $"{extra} items waiting for space" :
            _sell.Visible ? "Click Sell, or drag to move" : "Drag to move or equip  ·  Shift-drop splits one  ·  Right-click opens a bag";
        foreach(var cell in _cells) cell.Update(IsForSale(cell));
        foreach(var window in _bags.ToArray())
            if(_character.Inventory.Holds(window.Container)) window.UpdateCells();
            else window.Close();
    }
}
