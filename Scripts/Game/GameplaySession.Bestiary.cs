using CampCheck.Game.Content;
using CampCheck.Game.Quests;
using CampCheck.Game.Tracking;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// The book of all creatures. Everything in it comes from the data of the player's own game, so a server has no part in it. docs/reference/bestiary.md
public partial class GameplaySession
{
    internal BestiaryWindow Creatures { get; private set; } = null!;

    private void MakeBestiary() => AddChild(Creatures = new BestiaryWindow(new()
    {
        Who = Character,
        Factions = Factions,
        Zone = () => _world.ZoneCode,
        Stands = () => _world.Player is { } player ? (player.GlobalPosition, player.FacingYaw) : null,
        Models = () => (_world.Meta.Mob, _world.AssetsRoot),
        Maps = () => (_world.CacheRoot, _world.AssetsRoot, _world.MapTask),
        Trades = TradesOf,
        Guide = GuideToSpawn,
    }));

    /// <summary>/bestiary with a name searches for it, and without one it opens at the target.</summary>
    private void BestiaryCommand(string name)
    {
        if (name.Trim() is { Length: > 0 } text) Creatures.Find(text);
        else if (Target is not { IsPlayer: false } npc || !Creatures.Find(npc.Def, _world.ZoneCode)) Creatures.Open();
    }

    /// <summary>What a creature would trade with this character now, tried out as when somebody talks to it.</summary>
    private IReadOnlyList<Exchange> TradesOf(CatalogMob mob)
    {
        if (_questTrial == null) return [];
        try { return _questTrial.Exchanges(new SpawnedNpc { Def = Bestiary.DefOf(mob, mob.Level) }, _questStage).Where(e => e.Rewards).ToList(); }
        catch (Exception ex)
        {
            GD.PushWarning($"EverQuest: the trades of {mob.Key} are not known ({ex.Message}).");
            return [];
        }
    }

    private void GuideToSpawn(Vector3 at)
    {
        float[] floors = _world.MapTask is { IsCompletedSuccessfully: true } map && map.Result.GroundNear(at.X, at.Z, 6) is { } ground ? ground.Floors : [];
        // The server's places lie a little above the floor.
        SetWaypoint(new WaypointPlace(at with { Y = floors.Length > 0 ? floors.MinBy(f => MathF.Abs(f - at.Y + .94f)) : at.Y - .94f }, floors.Length > 0 ? floors : [at.Y - .94f]));
    }
}
