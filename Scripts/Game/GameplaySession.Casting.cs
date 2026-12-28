using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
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
            if (bot.Up && CastOf(bot.Engine) is { } spell) yield return new(bot.Actor.Id, spell, At(bot.Actor), bot.Actor.Yaw);
        foreach (var peer in _peers.Values)
            if (peer.Actor is { CurrentHp: > 0, Casting: { } spell }) yield return new(peer.Actor.Id, spell, At(peer.Actor), peer.Actor.Yaw);
        foreach (var body in _pets)
            if (!body.Killed && body.Pet.Casting is { } spell) yield return new(body.Npc.Id, spell.Look, At(body.Npc), body.Npc.Yaw);
        foreach (var pet in _farPets.Values)
            if (pet.Look.Health > 0 && pet.Actor.Casting is { } spell) yield return new(pet.Actor.Id, spell, At(pet.Actor), pet.Actor.Yaw);
        foreach (var mob in _combatMobs.Values)
            if (mob is { IsAlive: true, Casting: { } spell }) yield return new(mob.DefId, spell.Look, new(mob.X, mob.Y, mob.Z), mob.Yaw, IsCreature: true);
    }
}
