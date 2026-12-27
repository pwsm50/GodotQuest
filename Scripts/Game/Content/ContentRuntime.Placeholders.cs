namespace CampCheck.Game.Content;

public sealed partial class ContentRuntime
{
    // A placeholder belongs to a particular spawn slot, never to an entire species.
    // Include dormant points in the search so the list stays stable across respawns.
    internal IEnumerable<(string Name, SpawnedNpc Slot)> PlaceholderLinks(bool activeOnly)
    {
        int hour = GameClock.HourOf(GameClock.Minutes);
        foreach (var slot in _npcs)
        {
            var def = slot.Def;
            if (activeOnly && (!slot.IsAlive || !def.IsAttackable)) continue;
            if (def.Choices is { Length: > 1 } choices)
            {
                foreach (var choice in choices)
                    if (choice.Weight > 0 && (choice.Type != 54237 || _epic) &&
                        choices.Any(c => c.Weight > 0 && c.Name != choice.Name))
                        yield return (choice.Name, slot);
            }
            if (def.Point is not { } point) continue;
            // A death-triggered event's output slots are not themselves placeholders.
            // A timed set, however, rerolls when its final member dies.
            if (point.Event is { Cycle: <= 0 }) continue;
            var entries = point.Group.Entries;
            if (entries.Length < 2) continue;
            foreach (var entry in entries)
            {
                if (entry.Weight <= 0 || (activeOnly && !entry.IsOpen(hour)) ||
                    !point.Zone.Types.TryGetValue(entry.Type, out var type) || type.Kind != NpcKind.Mob) continue;
                if (entries.Any(e => e.Weight > 0 && point.Zone.Types.TryGetValue(e.Type, out var other)
                    && other.Name != type.Name && other.Kind == NpcKind.Mob))
                    yield return (type.Name, slot);
            }
        }
        if (_population == null) yield break;
        foreach (var trigger in _population.Events)
        {
            if (trigger.While.Length != 0 || trigger.Chance <= 0 || trigger.On.Length == 0) continue;
            foreach (var id in trigger.Spawn)
            {
                if (!_population.Types.TryGetValue(id, out var type) || type.Kind != NpcKind.Mob) continue;
                foreach (var slot in _populated)
                    if (activeOnly ? slot.IsAlive && slot.Def.IsAttackable && trigger.On.Contains(slot.Def.OccupantType)
                        : slot.Def.Point!.Group.Entries.Any(e => trigger.On.Contains(e.Type)))
                        yield return (type.Name, slot);
            }
        }
    }
}
