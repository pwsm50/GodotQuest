namespace CampCheck.Game.Content;

// What a creature brings when it dies or speaks away from home. Its own zone has fixed places for that, other zones do not,
// so there everything appears where the creature was.
public sealed partial class ContentRuntime
{
    private sealed record Arrival(string Zone, int Type, bool Attacks, float X, float Y, float Z, float Yaw) { public float Wait; }
    private readonly List<Arrival> _arrivals = new();
    /// <summary>A creature wants to appear at a world position: its entry in the MobCatalog, whether it attacks, where, and which way it faces.</summary>
    internal event Action<CatalogMob, bool, System.Numerics.Vector3, float>? Arrived;

    /// <summary>Whether this zone's own spawn rules know the creature.</summary>
    private bool IsNative(SpawnedNpc npc) => _population != null && npc.Def.HomeZone == _zone.ZoneCode;
    private bool Lives(int type, SpawnedNpc? except = null) => _npcs.Any(n => n.IsAlive && n != except && n.Def.OccupantType == type);

    private void FollowStranger(SpawnedNpc dead)
    {
        if (dead.Def.HomeZone is not { } home || dead.Def.Creature is not { } creature) return;
        foreach (var e in MobCatalog.Catalog.Events(home))
        {
            if (Array.IndexOf(e.On, creature.Id) < 0 || e.While.Length > 0 || e.Spawn.Length == 0) continue;
            if (e.Last && e.On.Any(type => Lives(type, dead)) || _rolls.NextSingle() * 100f >= e.Chance) continue;
            Bring(e, dead, _rolls.Next(e.CountMin, e.CountMax + 1));
        }
    }

    private void AnswerStranger(SpawnedNpc speaker)
    {
        if (speaker.Def.HomeZone is not { } home || speaker.Def.Creature is not { } creature) return;
        foreach (var e in MobCatalog.Catalog.Events(home).Where(e => e.Say != 0 && e.Say == creature.Id)) Bring(e, speaker, 1);
    }

    private void Bring(SpawnEvent e, SpawnedNpc from, int count)
    {
        int type = e.Spawn[_rolls.Next(e.Spawn.Length)];
        if (e.Unique && Lives(type)) return;
        float wait = 0f;
        if (e.DelayMax > 0f)
        {
            if (_arrivals.Any(a => a.Type == type)) return;
            wait = float.Lerp(e.DelayMin, e.DelayMax, _rolls.NextSingle());
            count = 1;
        }
        for (int i = 0; i < count; i++)
        {
            float angle = i * MathF.Tau / Math.Max(1, count), gap = count > 1 ? 1.2f : 0f;
            _arrivals.Add(new(from.Def.HomeZone!, type, e.Attacks, from.WorldX + MathF.Sin(angle) * gap, from.WorldY, from.WorldZ + MathF.Cos(angle) * gap, from.Yaw) { Wait = wait });
        }
    }

    private void TickArrivals(float dt)
    {
        for (int i = _arrivals.Count - 1; i >= 0; i--)
        {
            var a = _arrivals[i];
            if ((a.Wait -= dt) > 0f) continue;
            _arrivals.RemoveAt(i);
            if (MobCatalog.Catalog.ByType(a.Zone, a.Type) is { } mob) Arrived?.Invoke(mob, a.Attacks, new(a.X, a.Y, a.Z), a.Yaw);
        }
    }
}
