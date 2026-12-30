using CampCheck.Game.Content;
using CampCheck.Game.Combat;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// Debug: any creature of any zone, by name. It fights, rewards and reacts as it does at home.
public partial class GameplaySession
{
    private const float SummonMeters = 5f;
    private const int SummonsPerRow = 5;
    private int _nextPeacefulId = 100000;

    /// <summary>The zone whose data describes a creature, which for a summoned one is not always this zone.</summary>
    internal string DataZone(NpcDef def) => def.HomeZone ?? _world.ZoneCode;

    /// <summary>Puts creatures in front of the player, facing them.</summary>
    internal List<SpawnedNpc> Summon(CatalogMob mob, int count = 1)
    {
        var made = new List<SpawnedNpc>();
        if (!Escape.DebugEnabled || _world.Player is not { } player) return made;
        count = Math.Clamp(count, 1, MobCatalog.MaxCount);
        Vector3 from = player.GlobalPosition, ahead = player.VisualForward, side = new(-ahead.Z, 0f, ahead.X);
        for (int i = 0; i < count; i++)
        {
            NpcDef def = mob.Make(Random.Shared);
            float body = BodyRadius(def), gap = MathF.Max(1.5f, body * 2.2f);
            int row = i / SummonsPerRow, inRow = Math.Min(SummonsPerRow, count - row * SummonsPerRow);
            Vector3 way = ahead * (SummonMeters + body + row * gap) + side * ((i % SummonsPerRow - (inRow - 1) / 2f) * gap);
            if (SummonSpot(from, way, def.Creature?.Swims == true) is not { } spot) continue;
            made.Add(BringUp(def, spot, MathF.Atan2(from.X - spot.X, from.Z - spot.Z)));
        }
        string where = mob.Zone == _world.ZoneCode ? "" : $" from {mob.ZoneName}";
        string message = made.Count == 0 ? "There is no room here. Face open ground."
            : made.Count == 1 ? $"You summon {mob.Name}{where}, level {made[0].Def.Level}."
            : $"You summon {made.Count} × {mob.Name}{where}." + (made.Count < count ? $" There was no room for {count - made.Count} more." : "");
        Say(ChatKind.System, message);
        DebugTools?.Report(message);
        if (made.Count == 0) return made;
        foreach (var npc in made)
            if (_combatMobs.TryGetValue(npc.Id, out var foe)) foe.DebugUnkillable = DebugTools?.ProtectSpawns == true;
        SelectTarget(made[0]);
        WorldChanged?.Invoke();
        return made;
    }

    /// <summary>The farthest place toward the wanted one that has a floor, or water for a swimmer, and no wall in between.</summary>
    private Vector3? SummonSpot(Vector3 from, Vector3 way, bool swims)
    {
        // Someone flying looks farther down once there is no floor at their own height.
        foreach (float reach in new[] { 4f, 200f })
        for (float part = 1f; part > .15f; part -= .2f)
        {
            Vector3 at = from + way * part;
            if (!_world.Map.Contains(at.X, at.Z)) continue;
            if (!(swims && IsWet(at)))
            {
                float floor = _world.ClosestFloor(at.X, at.Z, from.Y, reach, float.NaN);
                if (float.IsNaN(floor)) continue;
                at.Y = floor;
            }
            if (ClearPath(from, at)) return at;
        }
        return null;
    }

    private SpawnedNpc BringUp(NpcDef def, Vector3 at, float yaw)
    {
        def.Id = $"debug_{Guid.NewGuid():N}";
        def.OffsetX = at.X - Content.OriginX;
        def.OffsetZ = at.Z - Content.OriginZ;
        def.GroundHintY = at.Y;
        def.SpawnYaw = yaw;
        SpawnedNpc npc = Content.AddDebugMob(def);
        PlaceCreated(npc);
        QuestArrival(npc);
        return npc;
    }

    /// <summary>A summoned creature's death or words brought another.</summary>
    private void OnFollowed(CatalogMob mob, bool attacks, System.Numerics.Vector3 at, float yaw)
    {
        NpcDef def = mob.Make(Random.Shared);
        def.Ambushes |= attacks;
        BringUp(def, new Vector3(at.X, at.Y, at.Z), yaw);
        WorldChanged?.Invoke();
    }

    /// <summary>A save keeps a summoned creature's place and level. The rest comes from the data. Null when the data no longer has it.</summary>
    private static NpcDef? Rebuild(NpcDef saved)
    {
        if (saved.SummonedAs == null) return saved;
        if (MobCatalog.Catalog.ByKey(saved.SummonedAs) is not { } mob) return null;
        NpcDef def = mob.Make(Random.Shared, saved.Level);
        (def.Id, def.OffsetX, def.OffsetZ, def.GroundHintY, def.SpawnYaw) = (saved.Id, saved.OffsetX, saved.OffsetZ, saved.GroundHintY, saved.SpawnYaw);
        return def;
    }

    internal void RemoveForTest(SpawnedNpc npc)
    {
        TakeOut(npc);
        Content.RemoveCreated(npc);
    }

    private void RepopCommand(string text)
    {
        if (!Escape.DebugEnabled) Say(ChatKind.System, "Enable Debug Mode in the Escape menu to use /repop.");
        else if (text.Length != 0) Say(ChatKind.System, "Usage: /repop brings back every dead creature of this zone.");
        // The creatures belong to the server, which looks again whether this player may.
        else if (IsShared) Online?.Tell(Msg.Repop, _ => { });
        else Say(ChatKind.System, Repopulate());
    }

    /// <summary>Brings back every dead creature of the zone at once. Raid lockouts stay as they are.</summary>
    /// <returns>What to tell whoever asked for it.</returns>
    internal string Repopulate(bool all = true)
    {
        if (all) ForgetFallen();
        if (all) ForgetAwakening();
        int count = Content.Repopulate(npc => Quests != null && _questWorld.KeepsAway(npc));
        if (Quests != null) _questWorld.CameBack();
        WorldChanged?.Invoke();
        return count switch
        {
            0 => "Nobody is missing here.",
            1 => "1 creature is back.",
            _ => $"{count} creatures are back.",
        };
    }

    private void SummonCommand(string text)
    {
        if (!Escape.DebugEnabled) Say(ChatKind.System, "Enable Debug Mode in the Escape menu to use /summonmob.");
        else if (text.Length == 0) Say(ChatKind.System, "Usage: /summonmob name [count]");
        else if (MobCatalog.Catalog.Resolve(text) is var (entry, count)) Summon(entry.Item, count);
        else
        {
            MobCatalog.Catalog.Find(text, 1, out int total);
            Say(ChatKind.System, total == 0 ? $"No creature is called “{text}”." : $"{total} creatures match “{text}”. Type more of the name, or pick one from the list.");
        }
    }
}
