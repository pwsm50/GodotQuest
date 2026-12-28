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

    private Card[] DescribeOrder(PetWindow.OrderButton order,string key)
        =>[new Card(order.Symbol,order.Tone,order.Title,"Pet order",corner:key).Text(order.Tip.TrimEnd('.')+".").Text(_engine.Pet is {IsAlive:true} ? null : "You have no pet.",Card.Bad)];
}
