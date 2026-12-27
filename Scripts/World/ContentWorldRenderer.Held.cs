using CampCheck.Player;
using Godot;

namespace CampCheck.World;

public partial class ContentWorldRenderer
{
    /// <summary>Puts models into an actor's main and off hand, in place of what it held before.</summary>
    private void FillHands(Actor actor, string[]? held)
    {
        foreach (var old in actor.InHands)
        {
            old.GetParent()?.RemoveChild(old);
            old.QueueFree();
        }
        actor.InHands.Clear();
        for (int hand = 0; hand < held?.Length; hand++)
        {
            if (held[hand] == "" || _models.Held(held[hand]) is not { } item) continue;
            if (EqWeaponModels.AttachToBone(actor.Model, item, hand == 0 ? EqWeaponModels.MainHandBone : EqWeaponModels.OffHandBone) is { } attachment)
                actor.InHands.Add(attachment);
            else item.Free();
        }
        foreach (var attachment in actor.InHands)
            foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(attachment))
            {
                part.VisibilityRangeEnd = MathF.Max(120f, actor.HeightMeters * SeenHeights);
                if (part.Mesh != null) actor.Template.ShapeOf(part.Mesh);
            }
    }

    /// <summary>The models in a creature's hands, the main hand first.</summary>
    internal string[] InHands(string id) => _actors[id].InHands
        .Select(a => $"{a.BoneName}:{a.GetChild(0).GetMeta("eq_code").AsString()}").ToArray();
}
