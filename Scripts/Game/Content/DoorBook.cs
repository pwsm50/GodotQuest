namespace CampCheck.Game.Content;

/// <summary>
/// Which doors, levers and lifts of a zone are open, and when they shut again. It knows nothing of how they look, so a server
/// can keep it for all players in the zone.
/// </summary>
internal sealed class DoorBook
{
    private const float LiftUnitsPerSecond = 10f;
    // Longer than the 5 seconds that the database gives lifts without a time of their own.
    private const float LiftStaySeconds = 20f;

    private sealed class Entry(DoorDef def)
    {
        internal readonly DoorDef Def = def;
        internal readonly float Seconds = SecondsOf(def);
        internal bool Open;
        internal float CloseIn;
        /// <summary>How far it is between closed (0) and open (1).</summary>
        internal float Part;
        /// <summary>Seconds since it last began to open or close.</summary>
        internal float Since = float.MaxValue;
    }

    private readonly Dictionary<int, Entry> _doors = new();

    /// <summary>A door begins to open or close.</summary>
    internal event Action<int, bool>? Changed;

    internal DoorBook(IEnumerable<DoorDef> doors)
    {
        foreach (var def in doors) if (!def.OutOfEra && def.Kind != DoorKind.Hidden) _doors[def.Id] = new Entry(def);
    }

    /// <summary>How long a door takes to move, or a lift to arrive.</summary>
    internal static float SecondsOf(DoorDef def) => def.Kind == DoorKind.Lift ? def.Travel / LiftUnitsPerSecond : def.Type switch
    {
        40 or 45 or 59 => .4f,
        30 => 3f,
        >= 10 and <= 27 => 1.5f,
        >= 60 and <= 99 => 2f,
        _ => 1f,
    };

    /// <summary>The doors that are not simply shut: open ones, and those still on the way. With how long ago they set off.</summary>
    internal IEnumerable<(int Id, bool Open, float Since)> Moved => _doors.Where(d => d.Value.Open || d.Value.Since < d.Value.Seconds).Select(d => (d.Key, d.Value.Open, d.Value.Since));

    /// <summary>Opens or closes a door, and what it is linked to. False when it cannot be moved this way.</summary>
    internal bool Use(int id)
    {
        if (!_doors.TryGetValue(id, out var door) || !door.Def.Usable || door.Def.Kind == DoorKind.Teleporter) return false;
        Toggle(door, []);
        return true;
    }

    /// <summary>A script moves a door, also one that does nothing when it is clicked.</summary>
    internal void Force(int id, bool open)
    {
        if (!_doors.TryGetValue(id, out var door) || door.Open == open) return;
        if (door.Def.Usable) Use(id);
        else if (door.Def.Kind != DoorKind.Teleporter) Set(door, open);
    }

    private void Toggle(Entry door, HashSet<Entry> done)
    {
        done.Add(door);
        Set(door, !door.Open);
        if (!_doors.TryGetValue(door.Def.Trigger, out var partner) || done.Contains(partner)) return;
        if (partner.Def.TriggerType == DoorDef.OnlyTriggered && door.Def.TriggerType != 1) return;
        // The two leaves of a gate stay together. A lift goes the other way from wherever it is.
        if (partner.Def.Kind == DoorKind.Door && door.Def.Kind == DoorKind.Door) Set(partner, door.Open);
        else Toggle(partner, done);
    }

    /// <summary>How high a lift is, from the bottom (0) to the top (1), and whether it moves. Null when there is none of that number.</summary>
    internal (float Height, bool Moves)? LiftAt(int id) => !_doors.TryGetValue(id, out var door) || door.Def.Kind != DoorKind.Lift ? null
        : (door.Def.Inverted ? 1f - door.Part : door.Part, door.Part != (door.Open ? 1f : 0f));

    /// <summary>A creature walks up to the door. It opens what is not locked, and never lifts, levers or trapdoors.</summary>
    internal void OpenFor(int id)
    {
        if (!_doors.TryGetValue(id, out var door) || door.Open || !door.Def.Usable || door.Def.IsLocked || door.Def.Kind != DoorKind.Door) return;
        Set(door, true);
        if (_doors.TryGetValue(door.Def.Trigger, out var partner) && partner.Def is { Kind: DoorKind.Door, TriggerType: not DoorDef.OnlyTriggered }) Set(partner, true);
    }

    private void Set(Entry door, bool open)
    {
        if (door.Open == open) return;
        door.Open = open;
        door.Since = 0f;
        float stay = door.Def.Kind == DoorKind.Lift && door.Def.Stay is > 0f and < LiftStaySeconds ? LiftStaySeconds : door.Def.Stay;
        door.CloseIn = open && stay > 0f ? MathF.Max(stay, door.Seconds) : 0f;
        Changed?.Invoke(door.Def.Id, open);
    }

    internal void Tick(float dt)
    {
        foreach (var door in _doors.Values)
        {
            if (door.Since < float.MaxValue) door.Since += dt;
            float end = door.Open ? 1f : 0f;
            if (door.Part != end) door.Part = door.Seconds <= 0f ? end : Math.Clamp(door.Part + MathF.Sign(end - door.Part) * dt / door.Seconds, 0f, 1f);
            if (door.Open && door.CloseIn > 0f && (door.CloseIn -= dt) <= 0f) Set(door, false);
        }
    }
}
