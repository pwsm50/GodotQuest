using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;

namespace CampCheck;

/// <summary>The keys that target somebody in particular: the group, the nearest player or villager, and the one before.</summary>
public partial class GameplaySession
{
    private const int KeptTargets = 8;
    /// <summary>Who was targeted before, the latest first. Null stands for the player.</summary>
    private readonly List<SpawnedNpc?> _before = [];

    /// <summary>Called when the target is about to change. Whoever died is not worth coming back to.</summary>
    private void RememberTarget()
    {
        if (Target is not { IsAlive: true } && !TargetingSelf) return;
        var old = TargetingSelf ? null : Target;
        _before.Remove(old);
        _before.Insert(0, old);
        if (_before.Count > KeptTargets) _before.RemoveAt(KeptTargets);
    }

    /// <summary>Goes back to the target before this one. Doing it again swaps the two.</summary>
    private bool TargetLast()
    {
        _before.RemoveAll(npc => npc != null && (!npc.IsAlive || !StillHere(npc)));
        foreach (var npc in _before)
        {
            if (npc == null ? TargetingSelf : npc == Target || npc.Unseen && !IsGroupMate(npc)) continue;
            SelectTarget(npc, self: npc == null);
            return true;
        }
        ShowMessage("You have no last target.");
        return false;
    }

    private bool TargetMember(CharacterState member)
    {
        if (member == Character) { SelectTarget(null, self: true); return true; }
        var actor = _bots.FirstOrDefault(b => b.State == member)?.Actor ?? PeerOf(member)?.Actor;
        // The group window also reaches those who are invisible.
        if (actor is not { IsAlive: true }) { ShowMessage($"{member.Name} is not here."); return false; }
        SelectTarget(actor);
        return true;
    }

    /// <param name="place">0 is the first in the group window besides the player.</param>
    private bool TargetGroup(int place)
    {
        if (Parties.Own?.Members.Where(m => m != Character).ElementAtOrDefault(place) is { } member) return TargetMember(member);
        ShowMessage(Parties.Own == null ? "You are not in a group." : $"Your group has no {(place + 2)}. member.");
        return false;
    }

    private bool TargetNearestPlayer()
        => TargetNearest(_bots.Select(b => b.Actor).Concat(_peers.Values.Select(p => p.Actor)), "There is no other player nearby.");

    private bool TargetNearestVillager()
        => TargetNearest(Content.Npcs.Where(n => !n.IsPlayer && (!n.Def.IsAttackable || n.Def.IsPeacefulGuard)), "There is nobody nearby.");

    /// <summary>The nearest in any direction. Again takes the next one further out.</summary>
    private bool TargetNearest(IEnumerable<SpawnedNpc> people, string nobody)
    {
        if (_world.Player is not { } player) return false;
        var near = people.Where(n => n.IsAlive && !n.Unseen).Distinct().ToList();
        var candidates = near.Select((n, i) => new TargetCandidate { Id = i, X = n.WorldX, Y = n.WorldY, Z = n.WorldZ, IsAttackable = false, IsNpc = true }).ToList();
        var at = player.GlobalPosition;
        if (TabTargetSelector.PickNext(candidates, Target == null ? -1 : near.IndexOf(Target), at.X, at.Z, 0f, 0f) is { } pick)
        {
            SelectTarget(near[pick.Id]);
            return true;
        }
        ShowMessage(nobody);
        return false;
    }
}
