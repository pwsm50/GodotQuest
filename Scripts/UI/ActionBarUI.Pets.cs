using CampCheck.Game;
using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Pet orders on a hotbar, dragged there from the pet window. A slot keeps its order while there is no pet. See docs/reference/pets.md#orders.</summary>
public partial class ActionBarUI
{
    internal const string PetPrefix="pet:";

    internal static PetWindow.OrderButton? OrderOn(string? slot)
        =>slot?.StartsWith(PetPrefix,StringComparison.Ordinal)==true ? Array.Find(PetWindow.Orders,o=>o.Order.ToString()==slot[PetPrefix.Length..]) : null;

    private static void RenderOrder(Bar bar,int slot,PetWindow.OrderButton order)
    {
        var image=bar.Images[slot]=Icon(bar.Buttons[slot],order.Symbol,0,0,Cell,order.Tone);
        var name=Txt(image,order.Title,0,Cell-25,Cell,24,13,White,true,Center);
        name.AddThemeColorOverride("font_outline_color",Colors.Black);
        name.AddThemeConstantOverride("outline_size",5);
    }

    /// <summary>Dark without a pet, and golden while the pet does it.</summary>
    private Color OrderTint(PetWindow.OrderButton order)
        =>_engine.Pet is not {IsAlive:true} pet ? new Color(.44f,.44f,.48f) : PetWindow.IsOn(pet,order.Order) ? new Color(1.25f,1.1f,.6f) : Colors.White;

    private void ShowOrderTip(Bar bar,int index,PetWindow.OrderButton order)
    {
        string key=bar==_active ? "   ·   "+KeyBindings.Name(GameAction.Slot1+index) : "";
        var tip=_tip=Tip(_top,640,order.Symbol,order.Tone,order.Title,"Pet order"+key);
        string text=order.Tip.TrimEnd('.')+"."+(_engine.Pet is {IsAlive:true} ? "" : "\nYou have no pet.");
        var body=Txt(tip,text,34,160,570,80,24,White,wrap:true);
        tip.Size=new(640,202+Math.Max(80,body.GetMinimumSize().Y));
        Follow(tip,_top.GetLocalMousePosition());
    }
}
