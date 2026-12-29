using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

// Spiders that walk on the ground as it is: Terrorantula, and everybody in a spider's shape. docs/reference/terrorantula.md.
public partial class ContentWorldRenderer
{
    /// <summary>From how far away its legs still move. It is seen from much farther than any other creature.</summary>
    private const float LegsMeters = 400f;
    /// <summary>How much the ground under a foot may differ from that under the body.</summary>
    internal const float LegReachMeters = 14f;

    private static bool WalksOnRealGround(SpawnedNpc npc)
        => npc.IsPlayer || (npc.Def.NpcTypeId != 0 ? npc.Def.NpcTypeId : npc.Def.GearType ?? 0) == RaidMobs.Terrorantula;

    private void GiveLegs(Actor actor)
    {
        if (Ground == null || !WalksOnRealGround(actor.Npc) || actor.Rig is not { } rig || !SpiderLegs.Fits(rig)) return;
        var (npc, holder) = (actor.Npc, actor.Holder);
        rig.AddChild(actor.Legs = new SpiderLegs(() => new(holder.GlobalPosition, holder.GlobalBasis.GetEuler().Y, npc.Swimming, npc.IsPlayer && npc.Pose == AvatarAnimState.Death), Ground));
        actor.Splits = false;
    }

    internal SpiderLegs? LegsOf(string npcId) => _actors.GetValueOrDefault(npcId)?.Legs;
    internal SpiderLegs? CorpseLegs(string id) => _corpses.GetValueOrDefault(id)?.Legs;
}
