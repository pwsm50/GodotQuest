using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

public partial class CharacterSheetUI
{
    public event Action? OpenBook;
    public event Action? OpenJournal;
    internal event Action? OpenLoot;
    public Func<int>? Coins { get; set; }
    private Label _money=null!,_inventoryHint=null!,_containerName=null!;
    private Button _back=null!;
    private readonly Button[] _cells=new Button[12];
    private readonly Stack<InventoryItem> _path=new();
    private InventoryItem? _source;
    private int _index;
    private Button _sell=null!;
    private int _confirmValue;
    private readonly Label[] _amounts=new Label[12];
    private readonly TextureRect?[] _tiles=new TextureRect?[12];
    internal Func<int,bool>? CreditSale;
    internal event Action? InventoryChanged;
    private InventoryItem Current=>_path.TryPeek(out var bag)?bag:_character.Inventory.Root;

    private void BuildInventory(Control p)
    {
        _containerName=Txt(p,"Inventory",964,1040,340,56,30,Gold,true);
        _money=Txt(p,"",1306,1040,442,56,25,Gold,align:Right);
        _money.TooltipText="Copper  ·  Silver  ·  Gold  ·  Platinum";
        Rule(p,964,1100,788);
        _back=Btn(p,"Back",964,1108,120,54,()=>{
            _path.TryPop(out _);
            UpdateBag();
        },size:21);
        _inventoryHint=Txt(p,"",1098,1106,654,58,20,Muted);
        _sell=Btn(p,"Sell",1482,1108,272,54,SellSelected,size:21);
        for(int n=0;n<_cells.Length;n++)
        {
            int i=n;
            var cell=_cells[i]=Btn(p,"",964+i%6*132,1176+i/6*144,120,128,()=>SelectCell(i),size:21);
            _amounts[i]=Txt(cell,"",4,92,112,34,21,Gold,align:Center,bold:true);
            cell.GuiInput+=e=>{
                if(e is InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right}) UseCell(i);
            };
            cell.MouseEntered+=()=>{
                if(Current.Slots.ElementAtOrDefault(i) is {} entry && ItemDatabase.Get(entry.Id) is {Kind:not ItemKind.Other} item)
                    ShowItem(item);
            };
            cell.MouseExited+=HideItem;
            FollowRow(cell,()=>_tip);
        }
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
        _source=null;
        _character.Inventory.Recover();
        InventoryChanged?.Invoke();
        UpdateBag();
    }

    private void ResetInventory()
    {
        _path.Clear();
        _source=null;
        UpdateBag();
    }

    private void SelectCell(int i)
    {
        HideItem();
        bool blocked=false;
        _confirmValue=0;
        if(_source!=null)
        {
            if(_source!=Current || _index!=i)
            {
                if(Input.IsKeyPressed(Key.Shift) && Current.Slots[i]==null && _source.Slots[_index] is {Count:>1} stack)
                {
                    Current.Slots[i]=new(){Id=stack.Id,Count=1};
                    stack.Count--;
                }
                else blocked=!_character.Inventory.Move(_source,_index,Current,i);
                if(!blocked) InventoryChanged?.Invoke();
            }
            _source=null;
            _character.Inventory.Recover();
        }
        else if(Current.Slots[i]!=null)
        {
            _source=Current;
            _index=i;
        }
        UpdateBag();
        if(blocked) _inventoryHint.Text="Cannot move that item here.";
    }

    private void UseCell(int i)
    {
        HideItem();
        _confirmValue=0;
        var container=Current;
        if(container.Slots[i] is not {} stack || ItemDatabase.Get(stack.Id) is not {} item) return;
        if(stack.Slots.Length>0)
        {
            if(_source?.Slots[_index]==stack) _source=null;
            _path.Push(stack);
            UpdateBag();
            return;
        }
        if(item.Kind==ItemKind.Other) return;
        _source=null;
        var old=_character.GetEquippedItem(item.Slot);
        if(!_character.Equip(item.Id)) { _inventoryHint.Text="Your class cannot equip that item."; return; }
        container.Slots[i]=old==null ? null : new(){Id=old.Id};
        InventoryChanged?.Invoke();
        _character.Inventory.Recover();
        UpdateBag();
    }

    private static string Amount(InventoryItem stack)=>stack.Slots.Length>0 ? $"{stack.Slots.Count(x=>x!=null)}/{stack.Slots.Length}" :
        stack.Count>1 ? $"×{stack.Count}" : ItemDatabase.Get(stack.Id)?.ItemType??"";

    internal void UpdateBag()
    {
        _money.Text=Currency.Format(Coins?.Invoke()??0,true);
        var bag=Current;
        _containerName.Text=_path.Count==0 ? "INVENTORY" : $"{ItemDatabase.Get(bag.Id)?.Name}   ·   {_path.Count}";
        _back.Disabled=_path.Count==0;
        var selected=_source?.Slots[_index];
        int value=selected==null ? 0 : (ItemDatabase.Get(selected.Id)?.ValueCopper??0)*selected.Count;
        _sell.Visible=value>0 && !selected!.Slots.Any(x=>x!=null);
        _sell.Text=(_confirmValue==value ? "Confirm " : "Sell ")+Currency.Format(value);
        _inventoryHint.Size=new(_sell.Visible?380:654,58);
        int extra=_character.Inventory.Overflow.Count;
        _inventoryHint.Text=_source!=null ? "Place  ·  Shift-click to split one" :
            extra>0 ? $"{extra} items waiting for space" : "Click to move  ·  Right-click to equip or open";
        for(int i=0;i<_cells.Length;i++)
        {
            var cell=_cells[i];
            cell.Visible=i<bag.Slots.Length;
            if(!cell.Visible) continue;
            Mark(cell,_source==bag && i==_index);
            var stack=bag.Slots[i];
            if(_tiles[i]?.Name.ToString()==stack?.Id && stack!=null)
            {
                _amounts[i].Text=Amount(stack);
                continue;
            }
            if(_tiles[i] is {} prev) { cell.RemoveChild(prev); prev.QueueFree(); _tiles[i]=null; }
            cell.Text="";
            _amounts[i].Text="";
            if(stack==null) { cell.TooltipText="Empty slot"; continue; }
            var item=ItemDatabase.Get(stack.Id);
            if(item==null) { cell.Text=stack.Id; continue; }
            var (symbol,tone)=item.Kind==ItemKind.Other ? (item.Id,item.BagSlots>0?2:4) : Symbol(item.Slot);
            var tile=_tiles[i]=Icon(cell,symbol,17,6,86,tone);
            tile.Name=stack.Id;
            _amounts[i].Text=Amount(stack);
            cell.TooltipText=item.Kind==ItemKind.Other ? $"{item.Name}  ·  {item.ItemType}\nSell value  {Currency.Format(item.ValueCopper)}" : "";
        }
    }
}
