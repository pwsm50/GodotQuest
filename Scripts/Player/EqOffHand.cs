using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Player;

/// <summary>Draws the shield, second weapon or other thing in the off hand, on the avatar and in the character preview.</summary>
internal sealed class EqOffHand
{
    private Node? _attachment;
    private string _shown = "";

    /// <summary>The EverQuest model in the hand, or "" when it is empty or the model is missing.</summary>
    public string Model { get; private set; } = "";

    public void Apply(Node root, CharacterState character, string? assetsRoot)
    {
        ItemDef? item = character.GetEquippedItem(EquipSlot.OffHand);
        string wanted = item?.WeaponVisual == null ? "" : item.Id;
        if (wanted == _shown && (wanted == "" || _attachment != null && GodotObject.IsInstanceValid(_attachment))) return;
        if (_attachment != null && GodotObject.IsInstanceValid(_attachment))
        {
            _attachment.GetParent()?.RemoveChild(_attachment);
            _attachment.QueueFree();
        }
        _attachment = null;
        _shown = wanted;
        Model = "";
        if (wanted == "") return;
        var held = EqWeaponModels.TryLoad(CampCheck.Shared.EqAssetsIndex.ResolveAssetsRoot(assetsRoot), item!.WeaponVisual, null, out string code, out string missing, out string error);
        if (held == null) { GD.Print($"Camp Check: off-hand '{item.Name}' has no model {missing} ({error})."); return; }
        _attachment = EqWeaponModels.AttachToBone(root, held, item.Kind == ItemKind.Shield ? EqWeaponModels.ShieldBone : EqWeaponModels.OffHandBone);
        if (_attachment == null) held.Free(); else Model = code;
    }
}
