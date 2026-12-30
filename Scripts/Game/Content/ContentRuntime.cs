using System;
using System.Collections.Generic;

namespace CampCheck.Game.Content;

/// <summary>Live state for one spawn: world position, health, roaming progress and respawn timer.</summary>
public sealed class SpawnedNpc
{
    public NpcDef Def { get; internal set; } = null!;
    public string Id => Def.Id;
    public string Name => Def.Name;
    public float OriginX { get; internal set; }
    public float OriginZ { get; internal set; }
    public float OffsetX { get; internal set; }
    public float OffsetZ { get; internal set; }
    public float WorldX { get; internal set; }
    /// <summary>How far a ship has carried them since they were last drawn. It is no walking.</summary>
    internal (float X, float Z) Carried { get; set; }
    public float WorldY { get; internal set; }
    internal RoamPathDef? Route { get; set; }
    public float WorldZ { get; internal set; }
    public float Yaw { get; internal set; }
    public int CurrentHp { get; internal set; }
    public int MaxHp => Def.MaxHp;
    public bool IsAlive
    {
        get => _isAlive;
        internal set
        {
            _isAlive = value;
            if (!value) Holding.Clear();
        }
    }
    private bool _isAlive = true;
    public float RespawnTimer { get; internal set; }
    public int PathIndex { get; internal set; }
    public int PathDirection { get; internal set; } = 1;
    public float WaitTimer { get; internal set; }
    public System.Numerics.Vector3 WorldPosition => new(WorldX, WorldY, WorldZ);
    /// <summary>Fighting, chasing or walking home. Patrol movement waits until this clears.</summary>
    internal bool Busy { get; set; }
    internal bool Swimming { get; set; }
    /// <summary>How much of its mana a creature has left, from 0 to 1, or below zero if it has none at all.</summary>
    internal float ManaPart { get; set; } = -1;
    /// <summary>How far above the floor a player who levitates is drawn. Rules use WorldY, which stays on the floor.</summary>
    internal float Hover { get; set; }
    /// <summary>How far the waves hold them above the calm water. Only for looks, and only in this game.</summary>
    internal float WaveLift { get; set; }
    /// <summary>Its place lies outside the map, where nobody could see or reach it, so it never comes up.</summary>
    internal bool Lost { get; set; }
    /// <summary>Where one of our own animals wanders whose made-up place has no ground.</summary>
    internal (float X1, float X2, float Z1, float Z2)? Haunt { get; set; }
    /// <summary>How deep it lies in the water, and for which of its occupants that was worked out.</summary>
    internal float Draught { get; set; }
    internal NpcDef? DraughtOf { get; set; }
    /// <summary>Another player or a test player, rather than one of the zone's people and creatures.</summary>
    internal bool IsPlayer { get; init; }
    /// <summary>What such a player wears.</summary>
    internal Player.WornGear? Gear { get; set; }
    /// <summary>The number of the light such a player carries, see <see cref="Items.ItemLight"/>.</summary>
    internal int Light { get; set; }
    /// <summary>What another player or their pet is casting, or null. Creatures have theirs in CombatMob.</summary>
    internal Combat.AbilityDef? Casting { get; set; }
    /// <summary>What a player rides, or null.</summary>
    internal Characters.MountDef? Mount { get; set; }
    /// <summary>What stands below the name: their guild, or whose pet it is.</summary>
    internal string Title { get; set; } = "";
    /// <summary>A player with a stall in the Bazaar.</summary>
    internal bool Trades { get; set; }
    /// <summary>A player whom others may attack. Their name is red.</summary>
    internal bool IsRed { get; set; }
    /// <summary>What another player says about themselves, and their last name.</summary>
    internal Social.PlayerMarks Marks { get; set; }
    internal string Surname { get; set; } = "";
    /// <summary>A game master, see <see cref="Net.Staff.Tag"/>.</summary>
    internal byte Staff { get; set; }
    /// <summary>What someone does who stands still, such as sitting. Null for just standing.</summary>
    internal World.AvatarAnimState? Pose { get; set; }
    /// <summary>How it rests by EverQuest's numbers, see <see cref="CreatureLooks"/>. It gets up to walk and to fight.</summary>
    internal int Rest { get; set; }
    /// <summary>What there is to see of it: whoever fights has got up.</summary>
    internal World.AvatarAnimState? Bearing => Pose ?? (Busy ? null : CreatureLooks.Show(Rest));
    /// <summary>A scripted event took it away, and it only comes back with the whole zone.</summary>
    internal bool Cleared { get; set; }
    /// <summary>Seconds until it looks around for enemies among the other creatures.</summary>
    internal float QuarrelWait { get; set; }
    internal float HomeY { get; set; }
    /// <summary>Researched spawns: where it came up, in offsets, which is not always the listed point.</summary>
    /// <summary>Invisible to this game's player.</summary>
    internal bool Unseen { get; set; }
    /// <summary>A dead player whose corpse is shown instead.</summary>
    internal bool LeftBody { get; set; }
    /// <summary>A player who is invisible or hides, whether or not this game's player sees them.</summary>
    internal bool Veiled { get; set; }
    /// <summary>A player under any invisibility, who looks like a ghost to whoever sees them.</summary>
    internal bool Ghostly { get; set; }
    /// <summary>A player whom the Sleeper's breastplate has turned prismatic.</summary>
    internal bool Prismatic { get; set; }
    internal float HomeX { get; set; }
    internal float HomeZ { get; set; }
    internal float HomeYaw { get; set; }
    /// <summary>Seconds since it came up.</summary>
    internal float Age { get; set; }
    /// <summary>Walking time owed to a mob nobody can see.</summary>
    internal float Debt { get; set; }
    internal float ProbeTimer { get; set; }
    /// <summary>The waypoint a random-path walker is heading for in the end.</summary>
    internal int Goal { get; set; }
    /// <summary>Where a free roamer is heading, in offsets.</summary>
    internal System.Numerics.Vector2? Heading { get; set; }
    internal bool Fresh { get; set; }
    /// <summary>The way round whatever stands between it and the place it walks to.</summary>
    internal Bypass? Bypass { get; set; }
    internal bool KillCredited { get; set; } = true;
    /// <summary>Where a quest script sent it, before it goes on with its own walk.</summary>
    internal Errand? Errand { get; set; }
    /// <summary>Told by a quest script to stand still.</summary>
    internal bool Halted { get; set; }
    internal bool Runs { get; set; }
    /// <summary>A quest script switched its point off, so nothing comes up there.</summary>
    internal bool Off { get; set; }
    /// <summary>The server moves it and decides whether it lives.</summary>
    internal bool IsRemote { get; set; }
    /// <summary>Its number between the server and the games in the zone.</summary>
    internal ushort Number { get; set; }
    /// <summary>Somebody else did most to kill it and gets what it carried.</summary>
    internal bool LootIsOthers { get; set; }
    /// <summary>Decides what this one carries, from when it comes up until it dies. The server's number counts online, so everyone sees the same.</summary>
    internal int LootSeed
    {
        get => _lootSeed;
        set
        {
            if (value != _lootSeed) { Gifts.Clear(); Holding.Clear(); }
            _lootSeed = value;
        }
    }
    private int _lootSeed = Random.Shared.Next();
    /// <summary>What players gave it while it was charmed. Whoever kills it finds that on its corpse.</summary>
    internal List<string> Gifts { get; } = new();
    /// <summary>
    /// What players handed it for a quest whose set is not complete, by EverQuest's numbers. Whoever brings the rest gets the reward.
    /// It is gone when the creature dies or leaves. docs/reference/quests.md
    /// </summary>
    internal List<int> Holding { get; } = new();
    /// <summary>The seed of a creature that carries nothing, such as the shadow of a boss who was beaten not long ago.</summary>
    internal const int NoLoot = -1;

    // Whoever comes up next has a new seed, and with it all of their things again.
    private int _robbedSeed, _stolenCopper;
    private int? _disarmedSeed;
    private readonly List<string> _stolen = new();

    /// <summary>What thieves have taken from it.</summary>
    internal (int Copper, IReadOnlyList<string> Items) Stolen => _robbedSeed == LootSeed ? (_stolenCopper, _stolen) : (0, []);
    /// <summary>Its weapon was knocked out of its hand.</summary>
    internal bool Disarmed { get => _disarmedSeed == LootSeed; set => _disarmedSeed = value ? LootSeed : null; }

    internal void NoteTheft(int copper, string item)
    {
        if (_robbedSeed != LootSeed) { (_robbedSeed, _stolenCopper) = (LootSeed, 0); _stolen.Clear(); }
        _stolenCopper += copper;
        if (item != "" && !Gifts.Remove(item)) _stolen.Add(item);
    }

    /// <summary>Takes something from it, as far as it is still there. Returns what the thief gets.</summary>
    /// <param name="left">What it still carries.</param>
    internal (int Copper, string Item) Rob(Items.LootRoll left, int copper, string item)
    {
        copper = Math.Clamp(copper, 0, left.Copper);
        if (!left.Drops.Any(d => d.Id == item)) item = "";
        if (copper > 0 || item != "") NoteTheft(copper, item);
        return (copper, item);
    }
    public bool IsRoamer => !string.IsNullOrEmpty(Def.RoamPathId);
}

/// <summary>Active and completed quests with step counters. Kept snapshot-friendly for the journal UI.</summary>
public sealed class QuestLog
{
    private readonly Dictionary<string, QuestEntry> _byId = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<QuestEntry> _entries = new();
    private readonly List<string> _completed = new();

    public IReadOnlyList<QuestEntry> ActiveEntries => _entries;
    public IReadOnlyList<string> CompletedQuestIds => _completed;
    public int ActiveCount => _entries.Count;

    public bool IsActive(string questId) => _byId.ContainsKey(questId);
    public bool IsCompleted(string questId) => _completed.Exists(id => string.Equals(id, questId, StringComparison.OrdinalIgnoreCase));

    public QuestEntry? GetEntry(string questId)
        => _byId.TryGetValue(questId, out QuestEntry? entry) ? entry : null;

    internal void Restore(ZoneContentDef zone, CharacterSave save)
    {
        _completed.AddRange(save.Completed);
        foreach (var (id, counts) in save.Quests)
        {
            if (zone.FindQuest(id) is not { } quest || !AcceptQuest(quest)) continue;
            var steps = _byId[id].Steps;
            for (int i = 0; i < Math.Min(steps.Count, counts.Length); i++)
                steps[i].Current = Math.Clamp(counts[i], 0, Math.Max(1,steps[i].Def.Count));
        }
    }

    public bool AcceptQuest(QuestDef quest)
    {
        if (string.IsNullOrEmpty(quest.Id)) return false;
        if (_byId.ContainsKey(quest.Id)) return false;
        if (!quest.Repeatable && IsCompleted(quest.Id)) return false;
        var entry = new QuestEntry { Def = quest };
        foreach (QuestStepDef step in quest.Steps)
            entry.Steps.Add(new QuestStepState { Def = step });
        _byId[quest.Id] = entry;
        _entries.Add(entry);
        return true;
    }

    public bool NotifyKill(string npcDefId, int amount = 1, Action<QuestEntry, QuestStepState>? onProgress = null)
        => Advance(QuestStepKind.KillMob, npcDefId, amount, onProgress);

    public bool NotifyTalk(string npcId, Action<QuestEntry, QuestStepState>? onProgress = null)
        => Advance(QuestStepKind.TalkTo, npcId, 1, onProgress);

    public bool NotifyItem(string itemId, int amount = 1, Action<QuestEntry, QuestStepState>? onProgress = null)
        => Advance(QuestStepKind.CollectItem, itemId, amount, onProgress);

    private bool Advance(QuestStepKind kind, string targetId, int amount, Action<QuestEntry, QuestStepState>? onProgress)
    {
        bool changed = false;
        foreach (QuestEntry entry in _entries)
        {
            foreach (QuestStepState state in entry.Steps)
            {
                if (state.Done || state.Def.Kind != kind) continue;
                if (!string.Equals(state.Def.TargetId, targetId, StringComparison.OrdinalIgnoreCase)) continue;
                int before = state.Current;
                state.Current = Math.Min(Math.Max(1, state.Def.Count), state.Current + Math.Max(1, amount));
                if (state.Current != before)
                {
                    changed = true;
                    onProgress?.Invoke(entry, state);
                }
            }
        }
        return changed;
    }

    public bool IsReadyToTurnIn(string questId)
    {
        QuestEntry? entry = GetEntry(questId);
        return entry != null && entry.Steps.Count > 0 && entry.ReadyToTurnIn;
    }

    public bool TurnInQuest(string questId, out QuestDef? quest, out QuestReward? reward)
    {
        quest = null;
        reward = null;
        QuestEntry? entry = GetEntry(questId);
        if (entry == null || entry.Steps.Count == 0 || !entry.ReadyToTurnIn) return false;
        _byId.Remove(questId);
        _entries.Remove(entry);
        if (!IsCompleted(questId)) _completed.Add(questId);
        quest = entry.Def;
        reward = new QuestReward { Xp = quest.XpReward, CoinCopper = quest.CoinRewardCopper };
        reward.ItemIds.AddRange(quest.ItemRewards);
        return true;
    }

    public bool Abandon(string questId)
    {
        QuestEntry? entry = GetEntry(questId);
        if (entry == null) return false;
        _byId.Remove(questId);
        _entries.Remove(entry);
        return true;
    }
}

/// <summary>
/// Per-zone content runtime: spawns and roamers, dialog state machine, quest log, and zone-line detection.
/// Pure C#: the Godot layer draws the spawns and forwards player input/position; rewards are delivered
/// through QuestCompleted and NpcKilled events.
/// </summary>
public sealed partial class ContentRuntime
{

    private readonly ZoneContentDef _zone;
    private readonly Func<float, float, float, float>? _groundHeight;
    private readonly float _originY;
    private readonly List<SpawnedNpc> _npcs = new();
    private readonly Dictionary<string, SpawnedNpc> _byId = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<DialogOptionView> _dialogOptions = new();

    public ZoneContentDef Zone => _zone;
    public float OriginX { get; }
    public float OriginZ { get; }
    public QuestLog Quests { get; } = new();
    public IReadOnlyList<SpawnedNpc> Npcs => _npcs;
    public IReadOnlyList<DialogOptionView> DialogOptions => _dialogOptions;
    public SpawnedNpc? DialogNpc { get; private set; }
    public DialogNodeDef? DialogNode { get; private set; }
    /// <summary>What the speaker says now, with the character's name in place of %n.</summary>
    public string DialogText => DialogNode?.NpcText.Replace("%n", PlayerName) ?? "";
    internal string PlayerName { get; set; } = "";
    public bool InDialog => DialogNpc != null && DialogNode != null;
    public string LastMessage { get; private set; } = "";

    public event Action? DialogChanged;
    public event Action<QuestDef>? QuestAccepted;
    public event Action<QuestDef, QuestReward>? QuestCompleted;
    public event Action<QuestEntry, QuestStepState>? QuestProgress;
    public event Action<SpawnedNpc>? VendorRequested;
    public event Action<SpawnedNpc, string>? NpcKilled;
    public event Action<string>? Message;

    private readonly Random _rolls;
    private readonly bool _epic;
    internal event Action<SpawnedNpc>? OccupantChanged;

    internal ContentRuntime(ZoneContentDef zone, float originX = 0f, float originZ = 0f, Func<float, float, float, float>? groundHeight = null, float originY = 0f,
        Random? rolls = null, bool epic = false, Func<string,int?>? savedType = null,
        WorldProbe? probe = null, Func<NpcDef, FactionCon>? regard = null, Func<string, WorldSave.Spawn?>? saved = null, RaidGate? copy = null)
    {
        _copy = copy;
        _probe = probe;
        _regard = regard;
        _rolls = rolls ?? Random.Shared;
        _epic = epic;
        _zone = zone ?? throw new ArgumentNullException(nameof(zone));
        OriginX = originX;
        OriginZ = originZ;
        _originY = originY;
        _groundHeight = groundHeight;
        foreach (NpcDef point in zone.Npcs)
        {
            if (point.Point != null)
            {
                var actor = AddPoint(point, originX, originZ, saved?.Invoke(point.Id));
                _npcs.Add(actor);
                _byId[point.Id] = actor;
                continue;
            }
            // Guild masters and merchants stand only on a known spot, never at a stand-in offset.
            if ((point.IsGuildMaster || point.IsMerchant) && point.GroundHintY == null) continue;
            var def = point.SelectOccupant(_rolls, savedType?.Invoke(point.Id), _epic);
            // The zone's own record outlives this visit and must not learn what its people think of the player.
            if (def.FactionGroup > 0) def = def.Copy();
            var spawned = new SpawnedNpc
            {
                Def = def,
                OriginX = originX,
                OriginZ = originZ,
                OffsetX = def.OffsetX,
                OffsetZ = def.OffsetZ,
                CurrentHp = def.MaxHp,
                IsAlive = true,
                RespawnTimer = 0f,
                PathIndex = 0,
                PathDirection = 1,
            };
            UpdateWorldPosition(spawned, initial: true);
            Weigh(spawned);
            _npcs.Add(spawned);
            _byId[def.Id] = spawned;
        }
        OpenZone();
    }

    private float GroundAt(float x, float z, float hintY) => _groundHeight?.Invoke(x, z, hintY) ?? 0f;

    private void UpdateWorldPosition(SpawnedNpc npc, bool initial = false)
    {
        npc.WorldX = OriginX + npc.OffsetX;
        npc.WorldZ = OriginZ + npc.OffsetZ;
        float hint = !initial && npc.Def.IsOfFaydark(_zone.ZoneCode) ? npc.WorldY : npc.Def.GroundHintY ?? _originY;
        npc.WorldY = GroundAt(npc.WorldX, npc.WorldZ, hint);
        if (initial)
        {
            npc.HomeY = npc.WorldY;
            npc.Yaw = npc.Def.SpawnYaw;
            RoamPathDef? path = npc.Route = npc.IsRoamer ? _zone.FindRoamPath(npc.Def.RoamPathId!) : null;
            if (path != null && path.Points.Count > 0)
            {
                PathPointDef p = path.Points[0];
                float dx = p.OffsetX - npc.OffsetX;
                float dz = p.OffsetZ - npc.OffsetZ;
                if (MathF.Abs(dx) + MathF.Abs(dz) > 1e-4f) npc.Yaw = MathF.Atan2(dx, dz);
            }
            Shelter(npc);
        }
    }

    internal SpawnedNpc AddDebugMob(NpcDef def)
    {
        var npc = new SpawnedNpc { Def=def, OriginX=OriginX, OriginZ=OriginZ, OffsetX=def.OffsetX,
            OffsetZ=def.OffsetZ, CurrentHp=def.MaxHp, IsAlive=true };
        UpdateWorldPosition(npc,initial:true);
        // A swimmer stays at the depth it was called to instead of dropping to the bottom.
        if (def.Creature is { Swims: true } && def.GroundHintY is { } depth && _probe?.IsWet(new(npc.WorldX, depth, npc.WorldZ)) == true) npc.WorldY = depth;
        npc.HomeY = npc.WorldY;
        Weigh(npc);
        _byId.Add(def.Id,npc);
        _npcs.Add(npc);
        return npc;
    }

    /// <summary>Takes away a creature that was added while playing. Not safe while something walks the spawn list.</summary>
    internal void RemoveCreated(SpawnedNpc npc)
    {
        _byId.Remove(npc.Id);
        _npcs.Remove(npc);
    }

    public SpawnedNpc? FindNpc(string id)
        => _byId.TryGetValue(id, out SpawnedNpc? npc) ? npc : null;

    public List<SpawnedNpc> Nearby(float worldX, float worldZ, float radius)
    {
        var result = new List<SpawnedNpc>();
        float r2 = radius * radius;
        foreach (SpawnedNpc npc in _npcs)
        {
            if (!npc.IsAlive) continue;
            float dx = npc.WorldX - worldX;
            float dz = npc.WorldZ - worldZ;
            if (dx * dx + dz * dz <= r2) result.Add(npc);
        }
        return result;
    }

    public GuildHallDef? GetGuildHall(string className)
        => ClassicZoneContentDatabase.GetGuildHall(_zone.ZoneCode, className);

    public bool TryGetGuildHallOffset(string className, out float offsetX, out float offsetZ)
    {
        GuildHallDef? hall = GetGuildHall(className);
        if (hall != null)
        {
            offsetX = hall.OffsetX;
            offsetZ = hall.OffsetZ;
            return true;
        }
        offsetX = 0f;
        offsetZ = 0f;
        return false;
    }

    /// <summary>Advance roaming spawns, respawn timers and the zone-line cooldown.</summary>
    public void Tick(float dt)
    {
        if (dt <= 0f) return;
        dt = MathF.Min(dt, 0.5f);

        TickPopulation(dt);
        TickArrivals(dt);

        foreach (SpawnedNpc npc in _npcs)
        {
            if (npc.Def.Point != null || npc.IsRemote) continue;
            if (!npc.IsAlive)
            {
                if (npc.Off || _copy != null) continue;
                npc.RespawnTimer -= dt * RespawnPace.Of(npc.Def);
                if (npc.RespawnTimer <= 0f) Respawn(npc);
                continue;
            }

            if (npc.Busy) continue;
            if (npc.Errand != null) { RunErrand(npc, dt); continue; }
            if (npc.Haunt is { } haunt)
            {
                if ((npc.WaitTimer -= dt) <= 0f && !npc.Halted) Roam(npc, haunt, 2f, 8f, 1.3f * dt);
                continue;
            }
            if (npc.Halted || !npc.IsRoamer) continue;
            RoamPathDef? path = npc.Route;
            if (path == null || path.Points.Count == 0) continue;

            if (npc.WaitTimer > 0f)
            {
                npc.WaitTimer -= dt;
                if (npc.WaitTimer > 0f) continue;
                npc.WaitTimer = 0f;
            }

            if (npc.PathIndex < 0 || npc.PathIndex >= path.Points.Count) npc.PathIndex = 0;
            PathPointDef target = path.Points[npc.PathIndex];
            System.Numerics.Vector3? corner = target.LiftTransfer || target.FloorHint is not { } goalY ? null : CornerOf(npc, target.OffsetX, target.OffsetZ, goalY);
            float dx = (corner?.X - OriginX ?? target.OffsetX) - npc.OffsetX;
            float dz = (corner?.Z - OriginZ ?? target.OffsetZ) - npc.OffsetZ;
            float dist = MathF.Sqrt(dx * dx + dz * dz);
            float step = MathF.Max(0.1f, path.SpeedMetersPerSecond) * dt;

            if (corner is { } bend && dist <= step)
            {
                (npc.OffsetX, npc.OffsetZ, npc.WorldY) = (bend.X - OriginX, bend.Z - OriginZ, bend.Y);
                if (++npc.Bypass!.At >= npc.Bypass.Way!.Corners.Length && npc.Bypass.Way.EndsEarly)
                {
                    npc.WaitTimer = MathF.Max(0f, target.WaitSeconds);
                    AdvancePath(npc, path);
                }
            }
            else if (target.LiftTransfer || dist <= step || dist < 1e-4f)
            {
                npc.OffsetX = target.OffsetX;
                npc.OffsetZ = target.OffsetZ;
                if (dist >= 1e-4f) npc.Yaw = MathF.Atan2(dx, dz);
                npc.WaitTimer = MathF.Max(0f, target.WaitSeconds);
                if (target.FloorHint is float floor) npc.WorldY = floor;
                if (target.EqWaypoint is {} p && p[3] >= 0 && npc.WaitTimer > 0)
                    npc.Yaw = p[3] * MathF.Tau / 512 - MathF.PI / 2;
                AdvancePath(npc, path);
            }
            else
            {
                float f = step / dist;
                npc.OffsetX += dx * f;
                npc.OffsetZ += dz * f;
                npc.Yaw = MathF.Atan2(dx, dz);
            }
            UpdateWorldPosition(npc);
        }
    }

    private static void AdvancePath(SpawnedNpc npc, RoamPathDef path)
    {
        int count = path.Points.Count;
        if (count <= 1) { npc.PathIndex = 0; return; }
        if (path.LoopMode == RoamLoopMode.Loop)
        {
            npc.PathIndex = (npc.PathIndex + 1) % count;
        }
        else
        {
            int next = npc.PathIndex + npc.PathDirection;
            if (next >= count || next < 0)
            {
                npc.PathDirection = -npc.PathDirection;
                next = Math.Clamp(npc.PathIndex + npc.PathDirection, 0, count - 1);
            }
            npc.PathIndex = next;
        }
    }

    public void Respawn(SpawnedNpc npc)
    {
        if (npc.Def.Point != null) { Roll(npc); return; }
        var previous = npc.Def.OccupantType;
        bool fought = npc.Def.IsAttackable;
        int level = npc.Def.Level;
        npc.Def = npc.Def.SelectOccupant(_rolls, null, _epic);
        npc.Def.Provoked = false;
        npc.Def.Allegiance = null;
        Weigh(npc);
        npc.OffsetX = npc.Def.OffsetX;
        npc.OffsetZ = npc.Def.OffsetZ;
        npc.CurrentHp = npc.Def.MaxHp;
        npc.IsAlive = true;
        npc.RespawnTimer = 0f;
        npc.PathIndex = 0;
        npc.PathDirection = 1;
        npc.WaitTimer = 0f;
        npc.Busy = npc.Swimming = false;
        npc.Bypass = null;
        UpdateWorldPosition(npc, initial: true);
        if (previous != npc.Def.OccupantType || level != npc.Def.Level || fought != npc.Def.IsAttackable) OccupantChanged?.Invoke(npc);
    }

    /// <summary>Makes a creature of the server the one that stands there now.</summary>
    /// <returns>False when this game does not know such a creature.</returns>
    internal bool Impose(SpawnedNpc npc, int type, int level)
    {
        int before = npc.Def.OccupantType, old = npc.Def.Level;
        bool fought = npc.Def.IsAttackable, reshaped = npc.Def.IsReshaped;
        if (npc.Def.Point is { } point)
        {
            if (!point.Zone.Types.TryGetValue(type, out var kind)) return false;
            npc.Def = npc.Def.As(kind, level);
        }
        else npc.Def = npc.Def.SelectOccupant(_rolls, type, _epic, level);
        npc.Def.Provoked = false;
        npc.Def.Allegiance = null;
        Weigh(npc);
        npc.Errand = null;
        npc.Halted = npc.Runs = npc.Busy = npc.Swimming = false;
        if (before != npc.Def.OccupantType || old != npc.Def.Level || npc.Def.IsRaidBoss || reshaped || fought != npc.Def.IsAttackable) OccupantChanged?.Invoke(npc);
        return true;
    }

    /// <summary>
    /// An expansion was opened or closed, and some guards are not the same in both. Those who live change at once,
    /// for otherwise they would stay as they are until somebody kills them.
    /// </summary>
    internal List<SpawnedNpc> RenewGuards(Func<SpawnedNpc, bool> isFighting)
    {
        var renewed = new List<SpawnedNpc>();
        foreach (var npc in _npcs)
        {
            if (!npc.IsAlive || npc.IsRemote || GuardBook.Find(npc.Def.NpcTypeId) is not { HasTwoVersions: true, Now: { } now } || now.Fits(npc.Def.Level) || isFighting(npc)) continue;
            npc.Def = npc.Def.Point != null ? npc.Def.As(npc.Def.Creature!, now.Roll(_rolls)) : npc.Def.SelectOccupant(_rolls, npc.Def.OccupantType, _epic);
            Weigh(npc);
            npc.CurrentHp = npc.Def.MaxHp;
            OccupantChanged?.Invoke(npc);
            renewed.Add(npc);
        }
        return renewed;
    }

    internal void Announce(SpawnedNpc npc) => Appeared?.Invoke(npc);

    /// <param name="level">The saved level, or 0. It matters only for guards.</param>
    internal void RestoreOccupant(SpawnedNpc npc, int type, int level = 0)
    {
        bool same = npc.Def.Choices == null || npc.Def.OccupantType == type;
        int? known = level > 0 && npc.Def.Point == null && npc.Def.Kind == NpcKind.Guard ? GuardBook.Restore(type > 0 ? type : npc.Def.NpcTypeId, level) : null;
        if (same && (known == null || known == npc.Def.Level)) return;
        int previous = npc.Def.OccupantType, old = npc.Def.Level;
        npc.Def = npc.Def.SelectOccupant(_rolls, type, _epic, known);
        Weigh(npc);
        npc.Route = npc.IsRoamer ? _zone.FindRoamPath(npc.Def.RoamPathId!) : null;
        if (previous != npc.Def.OccupantType || old != npc.Def.Level) OccupantChanged?.Invoke(npc);
    }

    // ---------------- Dialog ----------------

    public IReadOnlyList<DialogOptionView>? StartDialog(string npcId)
    {
        if (string.IsNullOrWhiteSpace(npcId)) return null;
        SpawnedNpc? npc = FindNpc(npcId);
        if (npc == null || !npc.IsAlive) return null;
        if (string.IsNullOrWhiteSpace(npc.Def.DialogId)) return null;
        DialogNodeDef? node = _zone.FindDialogNode(npc.Def.DialogId!);
        if (node == null) return null;

        Quests.NotifyTalk(npc.Def.Id, (entry, step) => QuestProgress?.Invoke(entry, step));
        DialogNpc = npc;
        DialogNode = node;
        RebuildOptions();
        DialogChanged?.Invoke();
        return DialogOptions;
    }

    /// <summary>Something said out loud to a creature. True when it has an answer to that.</summary>
    internal bool Hear(SpawnedNpc npc, string words)
    {
        if (!npc.IsAlive || npc.Def.NpcTypeId == 0) return false;
        DialogNodeDef? answer = _zone.Dialogs.FirstOrDefault(d => d.Speaker == npc.Def.NpcTypeId && d.Hears.Any(h => words.Contains(h, StringComparison.OrdinalIgnoreCase)));
        if (answer == null) return false;
        DialogNpc = npc;
        Show(answer);
        return true;
    }

    private void Show(DialogNodeDef node)
    {
        DialogNode = node;
        RebuildOptions();
        DialogChanged?.Invoke();
        if (node.Then == DialogAction.None || DialogNpc is not { } speaker) return;
        if (node.Then == DialogAction.Call) Answer(speaker);
        else EndDialog();
        DialogDeed?.Invoke(speaker, node.Then);
    }

    /// <summary>Whether the player can make a trade now, and the exchange itself. Set by the session, which owns the inventory.</summary>
    internal Func<DialogOptionDef, bool>? CanTrade { get; set; }
    internal Action<DialogOptionDef>? Exchange { get; set; }

    /// <summary>The trade a creature makes for this item, whether or not it is talking.</summary>
    internal DialogOptionDef? TradeFor(SpawnedNpc npc, int eqItem)
        => npc.Def.NpcTypeId == 0 ? null : _zone.Dialogs.Where(d => d.Speaker == npc.Def.NpcTypeId).SelectMany(d => d.Options)
            .FirstOrDefault(o => o.Action == DialogAction.Trade && o.Takes == eqItem);

    /// <summary>Hands an item over without going through the talk first.</summary>
    internal bool Trade(SpawnedNpc npc, DialogOptionDef trade)
    {
        if (!npc.IsAlive || CanTrade?.Invoke(trade) != true) return false;
        DialogNpc = npc;
        Exchange?.Invoke(trade);
        Transition(trade.NextNodeId);
        return true;
    }

    /// <summary>A speaker did something after its last line.</summary>
    internal event Action<SpawnedNpc, DialogAction>? DialogDeed;

    public bool ChooseDialogOption(int visibleIndex)
    {
        if (!InDialog) return false;
        if (visibleIndex < 0 || visibleIndex >= _dialogOptions.Count) return false;
        DialogOptionView view = _dialogOptions[visibleIndex];
        if (DialogNode == null || view.Index < 0 || view.Index >= DialogNode.Options.Count) return false;
        DialogOptionDef option = DialogNode.Options[view.Index];

        switch (option.Action)
        {
            case DialogAction.End:
                EndDialog();
                return true;

            case DialogAction.AcceptQuest:
            {
                QuestDef? quest = _zone.FindQuest(option.QuestId);
                if (quest == null) return false;
                if (!Quests.AcceptQuest(quest))
                {
                    SetMessage("You cannot take that task right now.");
                    RebuildOptions();
                    DialogChanged?.Invoke();
                    return false;
                }
                QuestAccepted?.Invoke(quest);
                Transition(option.NextNodeId);
                return true;
            }

            case DialogAction.CompleteQuest:
            {
                if (!Quests.TurnInQuest(option.QuestId, out QuestDef? quest, out QuestReward? reward) || quest == null || reward == null)
                {
                    SetMessage("You have not finished that task yet.");
                    RebuildOptions();
                    DialogChanged?.Invoke();
                    return false;
                }
                QuestCompleted?.Invoke(quest, reward);
                Transition(option.NextNodeId);
                return true;
            }

            case DialogAction.Trade:
                return DialogNpc != null && Trade(DialogNpc, option);

            case DialogAction.Ask:
            case DialogAction.Hand:
                if (DialogNpc == null) return false;
                ScriptedChoice?.Invoke(DialogNpc, option);
                return true;

            case DialogAction.OpenVendor:
            {
                if (DialogNpc == null) return false;
                VendorRequested?.Invoke(DialogNpc);
                return true;
            }

            case DialogAction.Train:
                if (DialogNpc == null) return false;
                TrainingRequested?.Invoke(DialogNpc);
                return true;

            default:
                Transition(option.NextNodeId);
                return true;
        }
    }

    /// <summary>The player asked a guild master for lessons.</summary>
    internal event Action<SpawnedNpc>? TrainingRequested;

    /// <summary>The player picked words or things for a creature with a quest script.</summary>
    internal event Action<SpawnedNpc, DialogOptionDef>? ScriptedChoice;

    /// <summary>Shows what a quest script made a creature say.</summary>
    internal void ShowScripted(SpawnedNpc npc, DialogNodeDef node)
    {
        if (DialogNpc != npc) Quests.NotifyTalk(npc.Def.Id, (entry, step) => QuestProgress?.Invoke(entry, step));
        DialogNpc = npc;
        Show(node);
    }

    private void Transition(string nextNodeId)
    {
        if (string.IsNullOrWhiteSpace(nextNodeId))
        {
            EndDialog();
            return;
        }
        DialogNodeDef? next = _zone.FindDialogNode(nextNodeId);
        if (next == null)
        {
            EndDialog();
            return;
        }
        Show(next);
    }

    public void EndDialog()
    {
        if (DialogNpc == null && DialogNode == null) return;
        DialogNpc = null;
        DialogNode = null;
        _dialogOptions.Clear();
        DialogChanged?.Invoke();
    }

    public void RefreshDialog()
    {
        if (!InDialog) return;
        RebuildOptions();
        DialogChanged?.Invoke();
    }

    private void RebuildOptions()
    {
        _dialogOptions.Clear();
        if (DialogNode == null || DialogNpc == null) return;
        for (int i = 0; i < DialogNode.Options.Count; i++)
        {
            DialogOptionDef option = DialogNode.Options[i];
            bool visible = true;
            switch (option.Action)
            {
                case DialogAction.AcceptQuest:
                {
                    QuestDef? quest = _zone.FindQuest(option.QuestId);
                    visible = quest != null && !Quests.IsActive(quest.Id) && (quest.Repeatable || !Quests.IsCompleted(quest.Id));
                    break;
                }
                case DialogAction.CompleteQuest:
                    visible = Quests.IsActive(option.QuestId) && Quests.IsReadyToTurnIn(option.QuestId);
                    break;
                case DialogAction.OpenVendor:
                    visible = DialogNpc.Def.IsMerchant || DialogNpc.Def.IsBanker;
                    break;
                case DialogAction.Train:
                    visible = Combat.Training.ClassTaughtBy(DialogNpc.Def) != null;
                    break;
                case DialogAction.Trade:
                    visible = CanTrade?.Invoke(option) == true;
                    break;
            }
            if (!visible) continue;
            _dialogOptions.Add(new DialogOptionView
            {
                Text = option.Text,
                Action = option.Action,
                QuestId = option.QuestId,
                Index = i,
            });
        }
    }

    private void SetMessage(string message)
    {
        LastMessage = message;
        Message?.Invoke(message);
    }

    // ---------------- Kills and quest progress ----------------

    public bool NotifyNpcKilled(string npcId, string killer = "", int amount = 1, bool credited = true)
    {
        SpawnedNpc? npc = FindNpc(npcId);
        if (npc == null || !npc.IsAlive || !npc.Def.IsAttackable) return false;
        npc.IsAlive = false;
        npc.CurrentHp = 0;
        npc.RespawnTimer = npc.Def.Point is { } point ? NextTimer(point) : MathF.Max(1f, npc.Def.RespawnSeconds);
        npc.KillCredited = credited;
        NpcKilled?.Invoke(npc, killer);
        npc.LootSeed = Random.Shared.Next();
        if (credited) Quests.NotifyKill(npc.Def.KillCreditId ?? npc.Def.Id, amount, (entry, step) => QuestProgress?.Invoke(entry, step));
        if (!npc.IsRemote) FollowDeath(npc);
        if (InDialog) RefreshDialog();
        return true;
    }

    public void NotifyItemCollected(string itemId, int amount = 1)
    {
        Quests.NotifyItem(itemId, amount, (entry, step) => QuestProgress?.Invoke(entry, step));
        if (InDialog) RefreshDialog();
    }
}
