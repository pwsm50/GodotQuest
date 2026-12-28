using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// The monk's epic weapon, Celestial Fists, are gloves, so there is no model in the hand to carry their effect. It hangs on each
/// hand that holds nothing.
/// </summary>
internal sealed class EqFists
{
    private readonly List<Node> _shown = new();
    private string _key = "";

    /// <summary>For a body that keeps its parts: the avatar and the character sheet.</summary>
    public void Apply(Node root, Func<EquipSlot, ItemDef?> worn)
    {
        string wanted = string.Join(' ', Hands(worn));
        if (wanted == _key && _shown.All(s => GodotObject.IsInstanceValid(s) && root.IsAncestorOf(s))) return;
        foreach (var old in _shown.Where(GodotObject.IsInstanceValid))
        {
            old.GetParent()?.RemoveChild(old);
            old.QueueFree();
        }
        _shown.Clear();
        _shown.AddRange(Attach(root, worn));
        _key = wanted;
    }

    /// <summary>Puts the effect on the bare hands, if the gloves are worn.</summary>
    public static IEnumerable<BoneAttachment3D> Attach(Node root, Func<EquipSlot, ItemDef?> worn)
    {
        foreach (string bone in Hands(worn))
        {
            var fist = new Node3D { Name = "Fist" };
            fist.SetMeta("eq_code", WeaponLooks.Fists);
            fist.SetMeta("eq_blade_dir", Vector3.Right);
            fist.AddChild(new WeaponEffect { Name = "Effect", Look = WeaponLooks.Fists });
            if (EqWeaponModels.AttachToBone(root, fist, bone) is { } attachment) yield return attachment;
            else fist.Free();
        }
    }

    private static IEnumerable<string> Hands(Func<EquipSlot, ItemDef?> worn)
    {
        if (worn(EquipSlot.Hands)?.Id != WeaponLooks.FistsItem) yield break;
        var main = worn(EquipSlot.MainHand);
        if (main?.WeaponVisual == null) yield return EqWeaponModels.MainHandBone;
        if (worn(EquipSlot.OffHand)?.WeaponVisual == null && main?.WeaponVisual?.IsTwoHanded != true) yield return EqWeaponModels.OffHandBone;
    }
}
