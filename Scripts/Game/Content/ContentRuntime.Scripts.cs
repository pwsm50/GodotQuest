using System.Numerics;

namespace CampCheck.Game.Content;

/// <summary>A walk ordered by a quest script. Places are offsets from the zone focus, with the floor height.</summary>
internal sealed record Errand(float X, float Y, float Z, float? Yaw, bool Stays, Vector3? Back);

// What quest scripts do to creatures: bring them, take them away, and send them somewhere.
public sealed partial class ContentRuntime
{
    /// <summary>Creatures a quest script brought. They are not saved and never come back by themselves.</summary>
    internal const string QuestPrefix = "quest_";
    private const float PlainPace = CharacterPace * .4f, CharacterPace = Characters.CharacterState.BaseRunSpeedMetersPerSecond;

    /// <summary>A creature came up on its point.</summary>
    internal event Action<SpawnedNpc>? Appeared;
    /// <summary>A creature reached a stop of its route, counted from 0, or the end of an errand (-1 on a route, -2 without one).</summary>
    internal event Action<SpawnedNpc, int>? Arrived;

    private int _created;

    internal SpawnedNpc AddScripted(ZonePopulation zone, CreatureType type, Vector3 at, float yaw, RoamPathDef? route, string? id = null, int level = 0)
    {
        type = Awakening.Rouse(type);
        int number = ++_created;
        // No entries and no event, so its point never fills again.
        var group = new SpawnGroup { Id = -100000 - number };
        var def = new NpcDef
        {
            Id = id ?? QuestPrefix + number, HasEqCoords = true, OffsetX = at.X - OriginX, OffsetZ = at.Z - OriginZ, GroundHintY = at.Y, SpawnYaw = yaw, OldZone = JoinedContent.OwnListOf(_zone.ZoneCode, type.Id), RoamPathId = route?.Id,
            Point = new SpawnPoint { Id = -100000 - number, Zone = zone, Group = group, RespawnSeconds = 1e6f, InWater = type.Swims },
        }.As(type, level > 0 ? level : _rolls.Next(type.Level, Math.Max(type.Level, type.MaxLevel) + 1));
        var npc = new SpawnedNpc { Def = def, OriginX = OriginX, OriginZ = OriginZ };
        _population ??= zone;
        Weigh(npc);
        Stand(npc);
        npc.Route = route;
        if (type.Unseen) return npc;
        _populated.Add(npc);
        _byId.Add(def.Id, npc);
        _npcs.Add(npc);
        return npc;
    }

    /// <summary>Brings a creature that already has a point, with none of the point's usual rolls.</summary>
    internal void Refill(SpawnedNpc npc)
    {
        if (npc.IsAlive) return;
        if (npc.Def.Point == null) Respawn(npc);
        else Roll(npc);
    }

    /// <summary>
    /// Fills every place of the zone whose creature is dead, without waiting for its timer. The living stay as they are, and so does what
    /// scripts have brought. Not safe while something walks the spawn lists.
    /// </summary>
    /// <param name="waits">Those who stay away, because a script still needs their place.</param>
    /// <returns>How many came back.</returns>
    internal int Repopulate(Func<SpawnedNpc, bool> waits)
    {
        // Only the zone's own places. Anything made while playing never comes back by itself.
        var dead = _zone.Npcs.Select(n => _byId.GetValueOrDefault(n.Id)).OfType<SpawnedNpc>().Where(n => !n.IsAlive && !n.Off && !n.IsRemote && !waits(n)).ToList();
        foreach (var npc in dead)
        {
            if (npc.IsAlive) continue;
            if (npc.Def.Point is not { } point) { Respawn(npc); continue; }
            // What a death or a word brings only comes that way.
            if (point.Event != null || !IsActive(point) || point.Group.Entries.Any(e => Barred.Contains(e.Type))) continue;
            npc.Cleared = false;
            if (point.Group.Limit > 0) npc.RespawnTimer = Idle;
            else Roll(npc);
        }
        foreach (var group in _limited.Values) FillGroup(group);
        foreach (var e in _population?.Events.Where(e => e.Cycle > 0 && !e.Sets.Any(s => s.Types.Any(Barred.Contains))).ToList() ?? [])
            if (PointsOf(e) is { Count: > 0 } places && places.All(n => !n.IsAlive && !n.Off && !waits(n))) ReturnSet(e);
        return dead.Count(n => n.IsAlive);
    }

    internal void SetCondition(int id, int value)
    {
        if (_population == null || !_population.Conditions.TryGetValue(id, out var c)) return;
        int before = _conditionValues.GetValueOrDefault(id);
        _conditionValues[id] = value;
        Condition(c, before, value);
    }

    /// <summary>Everything that only scripts change is as it was in the beginning.</summary>
    internal void ResetConditions()
    {
        foreach (var c in _population?.Conditions.Values.Where(c => c.IsScripted) ?? []) SetCondition(c.Id, c.Boot);
    }

    /// <summary>Starts a point over. One whose condition is off stays empty until that changes.</summary>
    internal void Renew(SpawnedNpc npc)
    {
        npc.Cleared = false;
        if (npc.IsAlive) Vanish(npc, waits: false);
        if (IsActive(npc.Def.Point!)) Refill(npc);
        else npc.RespawnTimer = npc.Def.Point!.Group.Limit > 0 ? Idle : 0f;
    }

    /// <summary>A creature a script made is gone for good. Not safe while something walks the spawn lists.</summary>
    internal void RemoveScripted(SpawnedNpc npc)
    {
        _populated.Remove(npc);
        RemoveCreated(npc);
    }

    internal void Send(SpawnedNpc npc, Vector3 to, float? yaw, bool stays)
    {
        Vector3? back = stays || npc.Route != null ? null : npc.Errand is { } old ? old.Back : npc.WorldPosition;
        npc.WaitTimer = 0f;
        npc.Halted = false;
        npc.Errand = new Errand(to.X - OriginX, to.Y, to.Z - OriginZ, yaw, stays, back);
    }

    internal void Place(SpawnedNpc npc, Vector3 at, float? yaw)
    {
        npc.OffsetX = at.X - OriginX;
        npc.OffsetZ = at.Z - OriginZ;
        Settle(npc, at.Y);
        if (yaw is { } turn) npc.Yaw = turn;
        npc.Errand = null;
        npc.Bypass = null;
    }

    internal void SetHome(SpawnedNpc npc, Vector3 at, float yaw)
        => (npc.HomeX, npc.HomeY, npc.HomeZ, npc.HomeYaw) = (at.X - OriginX, at.Y, at.Z - OriginZ, yaw);

    // Townspeople stroll more slowly here than in EverQuest. Those a script brought keep its real speed, up to a player's run, because
    // the script's own timers count on it: defenders leave before the attackers arrive otherwise.
    private const float ScriptedHurry = 1.25f / .7f;

    private static float PaceOf(SpawnedNpc npc)
    {
        if (Awakening.IsAwake(npc)) return npc.Def.Creature!.Pace;
        if (npc.Runs) return CharacterPace;
        float pace = npc.Def.Creature?.Pace ?? PlainPace;
        return npc.Id.StartsWith(QuestPrefix, StringComparison.Ordinal) ? MathF.Min(CharacterPace, pace * ScriptedHurry) : pace;
    }

    private void RunErrand(SpawnedNpc npc, float dt)
    {
        var errand = npc.Errand!;
        float pace = PaceOf(npc);
        // Those who never walk by themselves still go where a script sends them.
        if (!WalkTo(npc, errand.X, errand.Z, errand.Y, (pace > .01f ? pace : PlainPace) * dt)) return;
        npc.Errand = null;
        if (errand.Yaw is { } yaw) npc.Yaw = yaw;
        if (errand.Stays) (npc.HomeX, npc.HomeY, npc.HomeZ, npc.HomeYaw) = (npc.OffsetX, npc.WorldY, npc.OffsetZ, npc.Yaw);
        else if (errand.Back is { } back) npc.Errand = new Errand(back.X - OriginX, back.Y, back.Z - OriginZ, npc.HomeYaw, true, null);
        Arrived?.Invoke(npc, npc.Route != null ? -1 : -2);
    }
}
