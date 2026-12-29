using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// One item under the pointer, dragged or picked up. It stays in its place until it is dropped. Slot puts it in a
/// container slot, where the last argument is how many of a stack to move and 0 means all. Wear puts that
/// many in a gear slot and returns why not, or null when done. It is missing when the item has to be in the inventory first.
/// Out takes that many away from the player and returns them. With false it only tells what that would be. Null when that cannot be done.
/// </summary>
internal sealed record DraggedItem(string Id,Func<InventoryItem,int,int,bool> Slot,Func<EquipSlot,int,string?>? Wear=null,Func<int,bool,InventoryItem?>? Out=null);

internal static class ItemDrag
{
    internal const string SourceMeta="item_drag";
    private const string Payload="item";
    private static DraggedItem? _held;
    internal static DraggedItem? Held=>_held;

    /// <summary>The item that is being dragged, when that is what comes over a button.</summary>
    internal static DraggedItem? Read(Variant data)=>data.VariantType==Variant.Type.String && data.AsString()==Payload ? _held : null;

    /// <summary>A drag is over. Returns the item when nothing took it.</summary>
    internal static DraggedItem? End()
    {
        var left=_held;
        _held=null;
        return left;
    }

    /// <summary>Lets a button hand out items, and take them when drop is given.</summary>
    internal static void Source(Button button,Func<DraggedItem?> pick,Action<DraggedItem>? drop=null,Func<DraggedItem,bool>? accepts=null)
    {
        button.SetMeta(SourceMeta,true);
        button.SetDragForwarding(
            Callable.From<Vector2,Variant>(_=>{
                _held=pick();
                if(_held==null || ItemDatabase.Get(_held.Id) is not {} item) return default;
                button.SetDragPreview(new DragPicture(item));
                return Payload;
            }),
            Callable.From<Vector2,Variant,bool>((_,data)=>drop!=null && Read(data) is {} item && accepts?.Invoke(item)!=false),
            Callable.From<Vector2,Variant>((_,data)=>{
                if(Read(data) is not {} item) return;
                _held=null;
                drop?.Invoke(item);
            }));
    }
}

/// <summary>Godot draws a preview in the source's own layer. This one stays above every window.</summary>
internal partial class DragPicture : Control
{
    private const int Side=64;
    private readonly Control _icon;
    private readonly Vector2 _middle=Vector2.One*Side/2;

    internal DragPicture(ItemDef item,int count=0)
    {
        MouseFilter=MouseFilterEnum.Ignore;
        var layer=new CanvasLayer{Layer=50};
        AddChild(layer);
        var top=new Control{MouseFilter=MouseFilterEnum.Ignore};
        layer.AddChild(top);
        var (symbol,tone)=CharacterSheetUI.ItemSymbol(item);
        _icon=Folio.Icon(top,symbol,0,0,Side,tone);
        new StackBadge(_icon,Side).Count(count);
    }

    /// <summary>An amount of coins. The first of them is under the pointer.</summary>
    internal DragPicture(int copper)
    {
        MouseFilter=MouseFilterEnum.Ignore;
        var layer=new CanvasLayer{Layer=50};
        AddChild(layer);
        var top=new Control{MouseFilter=MouseFilterEnum.Ignore};
        layer.AddChild(top);
        var amount=Folio.Txt(top,Coins.Of(copper),0,0,500,40,28,Folio.Gold,bold:true);
        amount.AddThemeColorOverride("font_outline_color",Colors.Black);
        amount.AddThemeConstantOverride("outline_size",7);
        _icon=amount;
        _middle=new(14,20);
    }

    public override void _Ready()=>Follow(GetViewport().GetMousePosition());
    public override void _Input(InputEvent input)
    {
        if(input is InputEventMouseMotion motion) Follow(motion.Position);
    }
    private void Follow(Vector2 pointer)=>_icon.Position=pointer-_middle;
}
