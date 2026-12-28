using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using Godot;

namespace CampCheck;

/// <summary>Somebody in the zone who is casting right now.</summary>
/// <param name="Id">Of their body. The player's own is empty.</param>
internal readonly record struct Caster(string Id, AbilityDef Spell, Vector3 Foot, float Yaw, bool IsCreature = false);

// Who is casting what. The world draws their casting effects from this, whoever they are and wherever they are played.
public partial class GameplaySession
{
    /// <summary>Skills that take time, such as binding wounds, are no spells and have no such effects.</summary>
    private static AbilityDef? CastOf(CombatEngine engine) => engine.Player.IsAlive && engine.ActiveCast is { Kind: not AbilityKind.Ability } spell ? spell : null;
    private static string CastIdOf(CombatEngine engine) => CastOf(engine)?.Id ?? "";

    /// <summary>The spell another player's game names.</summary>
    internal static AbilityDef? CastFrom(string id)
    {
        if (id == "") return null;
        if (!id.StartsWith("mob:", StringComparison.Ordinal)) return AbilityDatabase.Get(id);
        return int.TryParse(id.AsSpan(4), out int number)
            ? (MobClassDatabase.Spell(number) ?? ItemSpells.Get(number) ?? ClassSpells.Get(number)?.Spell ?? AlternateAbilities.Spell(number))?.Look : null;
    }

    internal IEnumerable<Caster> Casters()
    {
        if (_world.Player is { } player && CastOf(Combat) is { } own) yield return new("", own, player.VisualPosition, player.FacingYaw);
        foreach (var bot in _bots)
            if (bot.Up && CastOf(bot.Engine) is { } spell) yield return new(bot.Actor.Id, spell, At(bot.Actor) + Vector3.Up * bot.Actor.Hover, bot.Actor.Yaw);
        foreach (var peer in _peers.Values)
            if (peer.Actor is { CurrentHp: > 0, Casting: { } spell }) yield return new(peer.Actor.Id, spell, At(peer.Actor) + Vector3.Up * peer.Actor.Hover, peer.Actor.Yaw);
        foreach (var body in _pets)
            if (!body.Killed && body.Pet.Casting is { } spell) yield return new(body.Npc.Id, spell.Look, At(body.Npc), body.Npc.Yaw);
        foreach (var pet in _farPets.Values)
            if (pet.Look.Health > 0 && pet.Actor.Casting is { } spell) yield return new(pet.Actor.Id, spell, At(pet.Actor), pet.Actor.Yaw);
        foreach (var (_, npc) in _farCharms.Values)
            if (npc is { IsAlive: true, Casting: { } spell }) yield return new(npc.Id, spell, At(npc), npc.Yaw);
        foreach (var mob in _combatMobs.Values)
            if (mob is { IsAlive: true, Casting: { } spell }) yield return new(mob.DefId, spell.Look, new(mob.X, mob.Y, mob.Z), mob.Yaw, IsCreature: true);
    }

    // ------------------------------------------------------------------------------------------------ where spells land

    private const float LandingSightMeters = 100f;

    private void TellOwnLanding(AbilityDef spell, CombatMob? mob, bool cast) { if (!cast && (mob != null || !Combat.HelpsAnother(spell))) TellLanding(0, spell, mob); }
    private void TellOwnHelp(AbilityDef spell, CombatEngine friend) => TellHelp(0, spell, friend);

    /// <param name="bot">The test player whose fight it is, or 0 for the player's.</param>
    /// <param name="mob">Whom it hits, or null for that fighter.</param>
    private void TellLanding(ushort bot, AbilityDef spell, CombatMob? mob)
    {
        if (mob == null) TellLanded(bot, spell, LandsOn.Caster, 0);
        else if (Content.FindNpc(mob.DefId) is { } npc) { if (npc.Number != 0) TellLanded(bot, spell, LandsOn.Creature, npc.Number); }
        else if (mob.DefId.StartsWith(PeerPrefix, StringComparison.Ordinal) && ushort.TryParse(mob.DefId.AsSpan(PeerPrefix.Length), out ushort foe)) TellLanded(bot, spell, LandsOn.Foe, foe);
    }

    private void TellHelp(ushort bot, AbilityDef spell, CombatEngine friend)
    {
        ushort id = friend == Combat ? Online?.Id ?? 0 : BotIdOf(friend) is var own and not 0 ? own : _peers.FirstOrDefault(p => p.Value.Engine == friend).Key;
        if (id != 0) TellLanded(bot, spell, LandsOn.Friend, id);
    }

    /// <summary>Only a picture, so nobody waits for it when it gets lost.</summary>
    private void TellLanded(ushort bot, AbilityDef spell, LandsOn on, ushort number)
        => TellFor(bot, Msg.Landed, w => { w.Write(spell.Id); w.Write((byte)on); w.Write(number); }, steady: false);

    private void ShowLanding(ushort by, string id, LandsOn on, ushort number)
    {
        if (CastFrom(id) is not { } spell) return;
        if (on == LandsOn.Caster) number = by;
        if (on == LandsOn.Creature)
        {
            if (_tracks.TryGetValue(number, out var track)) LandOn(track.Npc, spell);
        }
        else if (number == Online?.Id) { if (on == LandsOn.Foe) Feedback.Play(spell, null, false); }
        else if (BotOf(number) is { } bot) { if (on == LandsOn.Foe) LandOn(bot.Actor, spell); }
        else if (_peers.TryGetValue(number, out var peer)) LandOn(peer.Actor, spell);
    }

    private void LandOn(SpawnedNpc body, AbilityDef spell)
    {
        if (GetViewport().GetCamera3D() is not { } camera || camera.GlobalPosition.DistanceTo(At(body)) > LandingSightMeters) return;
        Feedback.Play(spell, new() { DefId = body.Id, Position = body.WorldPosition, Yaw = body.Yaw }, false);
    }
}
