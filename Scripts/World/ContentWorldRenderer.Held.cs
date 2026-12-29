using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using Godot;

namespace CampCheck.World;

public partial class ContentWorldRenderer
{
    /// <summary>Puts models into an actor's main and off hand, in place of what it held before.</summary>
    private void FillHands(Actor actor, string[]? held)
    {
        EmptyHands(actor);
        for (int hand = 0; hand < held?.Length; hand++)
        {
            if (held[hand] == "") continue;
            string bone = hand == 0 ? EqWeaponModels.MainHandBone : EqWeaponModels.IsShield(held[hand]) ? EqWeaponModels.ShieldBone : EqWeaponModels.OffHandBone;
            if (!HasBone(actor.Model, bone)) bone = hand == 0 ? bone : EqWeaponModels.OffHandBone;
            // Beasts have no hands to hold what they carry.
            if (!HasBone(actor.Model, bone) || _models.Held(held[hand]) is not { } item) continue;
            if (EqWeaponModels.AttachToBone(actor.Model, item, bone) is { } attachment)
                actor.InHands.Add(attachment);
            else item.Free();
        }
        FitHands(actor);
    }

    internal static bool HasBone(Node model, string name) => NearMobTemplate.FindAll<Skeleton3D>(model)
        .Any(s => Enumerable.Range(0, s.GetBoneCount()).Any(i => s.GetBoneName(i).ToString().Equals(name, StringComparison.OrdinalIgnoreCase)));

    private static void EmptyHands(Actor actor)
    {
        foreach (var old in actor.InHands)
        {
            old.GetParent()?.RemoveChild(old);
            old.QueueFree();
        }
        actor.InHands.Clear();
    }

    private static void FitHands(Actor actor)
    {
        foreach (var attachment in actor.InHands)
            foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(attachment))
            {
                part.VisibilityRangeEnd = MathF.Max(LeastSeenMeters, actor.HeightMeters * SeenHeights);
                if (part.Mesh != null) actor.Template.ShapeOf(part.Mesh);
            }
    }

    /// <summary>Shows what another player or a test player wears now.</summary>
    internal void Dress(SpawnedNpc npc)
    {
        if (!_actors.TryGetValue(npc.Id, out var actor)) return;
        Write(actor.Label, npc);
        CarriedLight.On(actor.Holder, npc.Light, actor.HeightMeters);
        if (npc.Gear is not { } gear || actor.Wears == gear) return;
        Dress(actor, gear, ActorModels.HidesGear(npc.Def.ModelCode));
        if (_target == npc) InvalidateMarker();
    }

    private void Dress(Actor actor, WornGear gear, bool hidden = false)
    {
        actor.Wears = gear;
        if (hidden) gear = new("", gear.Face);
        (actor.Armor ??= new ArmorTextures()).Apply(actor.Model, gear.At, gear.Face);
        EmptyHands(actor);
        Hold(gear.At(EquipSlot.MainHand), EqWeaponModels.MainHandBone);
        Hold(gear.At(EquipSlot.OffHand), gear.At(EquipSlot.OffHand)?.Kind == ItemKind.Shield ? EqWeaponModels.ShieldBone : EqWeaponModels.OffHandBone);
        actor.InHands.AddRange(EqFists.Attach(actor.Model, gear.At));
        FitHands(actor);
        foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(actor.Model))
        {
            part.VisibilityRangeEnd = MathF.Max(LeastSeenMeters, actor.HeightMeters * SeenHeights);
            if (part.Mesh != null) actor.Template.ShapeOf(part.Mesh);
        }

        void Hold(ItemDef? item, string bone)
        {
            if (item?.WeaponVisual is not { } visual || _models.Held(visual) is not { } model) return;
            if (EqWeaponModels.AttachToBone(actor.Model, model, bone) is { } attachment) actor.InHands.Add(attachment);
            else model.Free();
        }
    }

    internal string WornMeshes(string id) => _actors[id].Armor is { } armor ? $"{armor.Count} surfaces, {armor.Missing} missing {armor.Meshes}" : "";

    /// <summary>A loose copy of something that can be held, or null without a model for it.</summary>
    internal Node3D? HeldModel(string code) => code == "" ? null : _models.Held(code);

    /// <summary>The models in a creature's hands, the main hand first.</summary>
    internal int LightOf(string id) => _actors[id].Holder.GetNodeOrNull<CarriedLight>("CarriedLight")?.Kind ?? 0;
    internal string[] InHands(string id) => _actors[id].InHands
        .Select(a => $"{a.BoneName}:{a.GetChild(0).GetMeta("eq_code").AsString()}").ToArray();
}
