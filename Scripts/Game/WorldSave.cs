using System.Text.Json;
using System.Text.Json.Serialization;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck;

// One shared file per visited zone. Authored spawns keep their current definitions.
// Only runtime-created spawns need a complete definition to reconstruct them.
internal sealed class WorldSave
{
    public int PopulationRevision { get; set; }
    /// <summary>Set while the player is on a server, so that its zones stay apart from single player.</summary>
    internal static string? OnlineFolder { get; set; }
    internal static string DirectoryPath => OnlineFolder ?? (CampCheck.Game.CharacterSave.TestFolder is { } test ? Path.Combine(test, "world") : CampCheck.Game.UserFolder.File("world/zones"));
    private static readonly JsonSerializerOptions Options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        IgnoreReadOnlyProperties = true,
        // Debug definitions use positive infinity for "never respawn".
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };
    public int Version { get; set; } = 1;
    public string Zone { get; set; } = "";
    public string CharacterId { get; set; } = "";
    public Dictionary<string,Spawn> Actors { get; set; } = new();
    /// <summary>When a server put the zone to sleep, or 0.</summary>
    public long SleptMs { get; set; }
    /// <summary>When this was noted. While nobody is there, creatures get over their wounds and the dead come back on time.</summary>
    public long SavedMs { get; set; }
    /// <summary>How many seconds the arrivals that a death calls, such as the Keeper of Souls, cannot be called again, by creature type.</summary>
    public Dictionary<int, float>? Locks { get; set; }
    /// <summary>On a server: corpses that anybody may loot.</summary>
    public List<Game.Items.Remains>? Free { get; set; }
    /// <summary>What players put on the ground.</summary>
    public List<Game.Items.DroppedThing>? Dropped { get; set; }
    /// <summary>Merchants whose shelves differ from their lists.</summary>
    public Dictionary<string, Game.Items.ShopShelf>? Shops { get; set; }

    /// <summary>In a private copy: the bosses that have been beaten there.</summary>
    public int[]? Fallen { get; set; }
    /// <summary>In a private copy: the ends of events that have been reached there, by creature type.</summary>
    public int[]? Passed { get; set; }
    /// <summary>In a private copy: those whom a script brought and who wait for the raid, such as whoever gives the flag for a dead boss.</summary>
    public Helper[]? Helpers { get; set; }
    /// <param name="Safe">Nobody can fight it, or not yet.</param>
    public sealed record Helper(int Type, float X, float Y, float Z, float Heading, bool Safe);
    /// <summary>In a private copy of a private world: until when somebody is locked to it, in milliseconds since 1970.</summary>
    public long KeptUntilMs { get; set; }

    /// <summary>When the egg in the Arena wakes again, or 0.</summary>
    public long EggReadyMs { get; set; }
    /// <summary>The dragons are in the Arena: what is left of the health of each, from 0 to 1.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public float[]? Dragons { get; set; }

    // Offsets use the same zone origin as Spawn.X/Z. A saved pursuit is a
    // return journey, never a reference to a character in another session.
    public sealed record ReturnPoint(float X,float Y,float Z,float Yaw,long StartedMs);
    public sealed class Spawn
    {
        public NpcDef? Created { get; set; }
        public int OccupantType { get; set; }
        public int Level { get; set; }
        public float Age { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public float Yaw { get; set; }
        public int Hp { get; set; }
        public bool Dead { get; set; }
        public float Respawn { get; set; }
        public int PathIndex { get; set; }
        public int Direction { get; set; }
        public float Wait { get; set; }
        public ReturnPoint? ReturnTo { get; set; }
        // Read old saves to recover interrupted patrols. New snapshots omit both flags.
        public bool Aggro { get; set; }
        public bool AggroPet { get; set; }
        public bool Protected { get; set; }
        public float AttackTimer { get; set; }
        /// <summary>Missing in older saves, which leaves the mob at full mana.</summary>
        public int? Mana { get; set; }
        public int? Stamina { get; set; }
        /// <summary>What it carries, so that it holds the same after loading. Missing in older saves and for empty hands.</summary>
        public int? LootSeed { get; set; }
        /// <summary>What players gave it. Null for nothing.</summary>
        public string[]? Gifts { get; set; }
        /// <summary>What it holds for a quest, by EverQuest's numbers. Null for nothing.</summary>
        public int[]? Holding { get; set; }
        public float EffectTimer { get; set; }
        public ActiveEffect[]? Effects { get; set; }
    }

    internal void Write(string directory) => Writer(directory)();

    /// <summary>Notes the zone as it is now. The returned step puts that on the disk and may run on another thread.</summary>
    internal Action Writer(string directory)
    {
        string text = JsonSerializer.Serialize(this, Options);
        return () => Store(directory, Zone, text);
    }

    /// <summary>Replaces a save in one step and keeps the one before it.</summary>
    /// <param name="flush">Waits until the disk really has it, so that a power cut cannot leave an empty file. For what has no second copy worth having.</param>
    internal static void Store(string directory, string name, string text, bool flush = false)
    {
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, name + ".json");
        string temp = path + ".tmp";
        for (int left = StoreTries; ; left--)
        {
            try
            {
                using (var file = new FileStream(temp, FileMode.Create))
                {
                    file.Write(System.Text.Encoding.UTF8.GetBytes(text));
                    file.Flush(flush);
                }
                if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
                else File.Move(temp, path);
                return;
            }
            // On Windows a virus scanner or a backup can hold the file for a moment.
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException && left > 1) { Thread.Sleep(StoreWaitMs); }
        }
    }

    private const int StoreTries = 4, StoreWaitMs = 25;

    /// <summary>Gives damaged files another name. False if that does not work.</summary>
    internal static bool SetAside(string directory, string zone)
    {
        try
        {
            foreach (string path in new[] { Path.Combine(directory, zone + ".json"), Path.Combine(directory, zone + ".json.bak") })
                if (File.Exists(path)) File.Move(path, path + ".damaged", true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    internal static WorldSave? Read(string directory, string zone)
    {
        string path = Path.Combine(directory, zone + ".json");
        bool damaged = false;
        foreach (var candidate in new[] { path, path + ".bak" })
        {
            if (!File.Exists(candidate)) continue;
            try
            {
                var save = JsonSerializer.Deserialize<WorldSave>(File.ReadAllText(candidate), Options);
                if (save == null || save.Version != 1 || save.Zone != zone || save.Actors == null)
                    throw new InvalidDataException("Invalid zone save.");
                foreach (var (id,s) in save.Actors)
                    if (s == null || !float.IsFinite(s.X+s.Y+s.Z+s.Yaw+s.Respawn+s.Wait+s.AttackTimer+s.EffectTimer)
                        || s.ReturnTo is {} post && !float.IsFinite(post.X+post.Y+post.Z+post.Yaw)
                        || s.Created != null && (s.Created.Id != id || !id.StartsWith("debug_"))
                        || s.Effects?.Any(e => e == null) == true)
                        throw new InvalidDataException("Invalid saved actor.");
                if (damaged) File.Copy(candidate, path, true);
                return save;
            }
            catch (Exception ex) when (ex is JsonException or InvalidDataException or IOException)
            {
                damaged = true;
                GD.PushWarning($"Cannot read {candidate}: {ex.Message}");
            }
        }
        if (damaged) throw new InvalidDataException($"Cannot recover {zone}. World saving disabled for this zone.");
        return null;
    }
}

public partial class GameplaySession
{
    internal event Action? WorldChanged;
    internal bool WorldSaveBlocked { get; private set; }
    private WorldSave? _initialWorld;

    private WorldSave? ReadWorld(string directory)
    {
        try { return WorldSave.Read(directory, _world.Place); }
        catch (Exception ex)
        {
            if (IsServer && WorldSave.SetAside(directory, _world.Place))
            {
                // Otherwise nothing that is put down here would ever be kept again.
                GD.PushError($"{ex.Message} The damaged files now end in .damaged, and the zone starts afresh.");
                return null;
            }
            WorldSaveBlocked = true;
            GD.PushError(ex.Message);
            return null;
        }
    }

    internal WorldSave CaptureWorld(string characterId)
    {
        var save = new WorldSave { Zone = _world.Place, CharacterId = characterId, SavedMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            PopulationRevision = _world.ZoneCode == "gfaydark" ? 1 : Content.Population != null ? ZonePopulation.Revision : 0, Shops = Shops.Save(), Dropped = CaptureDropped(), EggReadyMs = _fight?.ReadyMs ?? 0, Dragons = DragonsLeft(), Locks = Content.SaveLocks(),
            Fallen = _world.Copy != null && Fallen.Count > 0 ? [.. Fallen] : null, Passed = _world.Copy != null && _passed.Count > 0 ? [.. _passed] : null, Helpers = CaptureHelpers(), KeptUntilMs = _world.Copy != null ? _keptUntil : 0 };
        foreach (var npc in Content.Npcs)
        {
            bool created = npc.Id.StartsWith("debug_", StringComparison.Ordinal);
            if (created && !npc.IsAlive) continue;
            // A caster calls its pet again after loading.
            if (npc.Id.StartsWith(PetPrefix, StringComparison.Ordinal) || npc.Id.StartsWith(ContentRuntime.QuestPrefix, StringComparison.Ordinal)) continue;
            _combatMobs.TryGetValue(npc.Id,out var mob);
            // A lift waits at one of its ends after loading.
            Vector3 at = OffLift(npc) ?? At(npc);
            save.Actors[npc.Id] = new WorldSave.Spawn
            {
                Created = created ? npc.Def : null,
                OccupantType = npc.Def.OccupantType,
                Level = npc.Def.Point != null || GuardBook.Find(npc.Def.NpcTypeId) != null ? npc.Def.Level : 0, Age = npc.Age,
                X = at.X - Content.OriginX, Y = at.Y, Z = at.Z - Content.OriginZ, Yaw = npc.Yaw,
                Hp = mob == null ? npc.CurrentHp : mob.IsAlive ? Math.Max(1, mob.Hp - mob.AppliedHpBonus) : 0, Dead = !npc.IsAlive, Respawn = npc.RespawnTimer,
                PathIndex = npc.PathIndex, Direction = npc.PathDirection, Wait = npc.WaitTimer,
                ReturnTo = npc.IsAlive ? CaptureReturn(npc,mob?.Aggroed==true) : null,
                Protected = mob?.DebugUnkillable == true,
                Mana = mob?.Mana < mob?.MaxMana ? mob?.Mana : null, Stamina = mob?.Stamina < mob?.MaxStamina ? mob?.Stamina : null,
                LootSeed = npc.IsAlive && LootTables.InHands(_world.ZoneCode, npc) != null ? npc.LootSeed : null,
                Gifts = npc.IsAlive && npc.Gifts.Count > 0 ? [.. npc.Gifts] : null,
                Holding = npc.IsAlive && npc.Holding.Count > 0 ? [.. npc.Holding] : null,
                AttackTimer = mob?.AttackTimer ?? 0, EffectTimer = mob?.EffectTickAccum ?? 0,
                Effects = mob?.Effects.Count > 0 ? mob.Effects.Select(e=>e.Clone()).ToArray() : null
            };
        }
        return save;
    }

    /// <summary>Puts the zone into the state of a save, for the checks.</summary>
    internal void RestoreWorld(WorldSave save)
    {
        _initialWorld = save;
        RestoreWorld("", "");
    }

    internal void RestoreWorld(string directory, string characterId)
    {
        var save = _initialWorld ?? ReadWorld(directory);
        _initialWorld = null;
        if (save == null) { SettleCopy(null); return; }
        Shops.Restore(save.Shops);
        RestoreDropped(save.Dropped);
        if (_fight != null) (_fight.ReadyMs, _dragonsWait) = (save.EggReadyMs, save.Dragons);
        // The dead come back on time although nobody is there, in single player as on a server.
        long left = save.SleptMs > 0 ? save.SleptMs : save.SavedMs;
        float slept = left > 0 ? MathF.Max(0f, (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - left) / 1000f) : 0f;
        Content.RestoreLocks(save.Locks, slept);
        float rested = save.SavedMs > 0 ? Math.Clamp((DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - save.SavedMs) / 1000f / CombatEngine.EffectTickSeconds * CombatEngine.RestPercent / 100f, 0f, 1f) : 0f;
        foreach (var (id,state) in save.Actors)
        {
            var npc = Content.FindNpc(id);
            if (npc == null && state.Created != null)
            {
                if (Rebuild(state.Created) is not { } created) continue;
                npc = Content.AddDebugMob(created);
                RegisterActor(npc);
                Actors?.SpawnActor(npc);
                QuestArrival(npc);
            }
            if (npc == null) continue;
            if (save.PopulationRevision < 1 && _world.ZoneCode == "gfaydark" && state.Created == null)
            {
                // Old placeholders used different coordinates, routes and health pools.
                if (!state.Dead) continue;
                state.X = npc.OffsetX;
                state.Z = npc.OffsetZ;
                state.Y = npc.WorldY;
                state.PathIndex = 0;
            }
            // Greater Faydark keeps its own spawn list. The quest givers added to it start afresh.
            if (_world.ZoneCode == "gfaydark" && npc.Def.Point != null) continue;
            if (_world.ZoneCode != "gfaydark" && Content.Population != null && state.Created == null)
            {
                // Saves from before the zone was researched describe other mobs in other places.
                if (save.PopulationRevision < ZonePopulation.Revision) continue;
                if (npc.Def.Point != null)
                {
                    if (npc.Def.OccupantType != state.OccupantType && !state.Dead) continue;
                    npc.Age = state.Age;
                    npc.Goal = state.PathIndex;
                    (npc.HomeX, npc.HomeY, npc.HomeZ, npc.HomeYaw) = npc.Def.Point.Event != null ? (state.X, state.Y, state.Z, state.Yaw) : (npc.HomeX, npc.HomeY, npc.HomeZ, npc.HomeYaw);
                }
            }
            if (npc.Lost) continue;
            if (npc.Haunt is { } haunt && (state.X < haunt.X1 || state.X > haunt.X2 || state.Z < haunt.Z1 || state.Z > haunt.Z2))
                (state.X, state.Y, state.Z) = (npc.OffsetX, npc.WorldY, npc.OffsetZ); // From before it had ground to stand on.
            // Its range has moved since, or it walked under the land. It goes to its new place, and forgets a post at the old one.
            if (state.Created == null && !state.Dead && (state.ReturnTo is { } old ? Content.HasLeftRange(npc, old.X, old.Y, old.Z) : Content.HasLeftRange(npc, state.X, state.Y, state.Z)))
            {
                (state.X, state.Y, state.Z) = (npc.OffsetX, npc.WorldY, npc.OffsetZ);
                state.ReturnTo = null;
                state.Aggro = state.AggroPet = false;
                state.PathIndex = npc.PathIndex;
            }
            if ((npc.Def.IsGuildMaster || npc.Def.IsMerchant) && npc.Route == null && state.Created == null)
            {
                // They never leave their spot, so a save from before that spot was known is wrong.
                state.X = npc.OffsetX;
                state.Z = npc.OffsetZ;
                state.Y = npc.WorldY;
                state.Yaw = npc.Yaw;
            }
            Content.RestoreOccupant(npc, state.OccupantType, state.Level);
            npc.LootSeed = state.LootSeed ?? npc.LootSeed;
            if (!state.Dead) npc.Gifts.AddRange(state.Gifts ?? []);
            npc.OffsetX = state.X;
            npc.OffsetZ = state.Z;
            npc.WorldX = Content.OriginX + state.X;
            npc.WorldY = state.Y;
            npc.WorldZ = Content.OriginZ + state.Z;
            npc.Yaw = state.Yaw;
            npc.PathIndex = state.PathIndex;
            npc.PathDirection = state.Direction < 0 ? -1 : 1;
            npc.WaitTimer = npc.Def.IsOfFaydark(_world.ZoneCode) && npc.Def.ModelCode=="bat" ? Math.Min(state.Wait,3f) : state.Wait;
            npc.IsAlive = !state.Dead;
            npc.RespawnTimer = state.Respawn > 0f ? MathF.Max(0f, state.Respawn - slept * RespawnPace.Of(npc.Def)) : state.Respawn;
            // Another level means that the numbers of guards have changed since, and the wounds with them.
            npc.CurrentHp = state.Dead ? 0 : state.Level > 0 && state.Level != npc.Def.Level ? npc.MaxHp : Math.Clamp(state.Hp + (int)(npc.MaxHp * rested),1,Math.Max(1,npc.MaxHp));
            if (!_combatMobs.TryGetValue(id,out var mob)) continue;
            mob.X = npc.WorldX;
            mob.Y = npc.WorldY;
            mob.Z = npc.WorldZ;
            mob.Yaw = npc.Yaw;
            mob.Hp = npc.CurrentHp;
            mob.AttackTimer = state.AttackTimer;
            mob.EffectTickAccum = state.EffectTimer;
            mob.DebugUnkillable = state.Protected;
            mob.Mana = Math.Clamp((state.Mana ?? mob.MaxMana) + (int)(mob.MaxMana * rested), 0, mob.MaxMana);
            mob.Stamina = Math.Clamp(state.Stamina ?? mob.MaxStamina, 0, mob.MaxStamina);
            mob.Aggroed = mob.AggroPet = mob.Fleeing = mob.Cornered = false;
            mob.PlayerDamage = 0;
            mob.StrikeTimer = 0;
            mob.Casting = null;
            mob.Effects.Clear();
            // A restored player DoT would immediately put the old attacker back on the hate list.
            if (npc.IsAlive && state.Effects != null)
                mob.Effects.AddRange(state.Effects.Where(e=>!e.IsDebuff && e.HpPerTick>=0 &&
                    !e.IsRoot && !e.IsCharm && !e.IsFear && !e.IsMez && !e.IsStun && !e.IsSnare));
        }
        // Also for those that otherwise start afresh, because it belonged to players.
        foreach (var (id, state) in save.Actors)
            if (state is { Dead: false, Holding: { } held } && Content.FindNpc(id) is { IsAlive: true } npc && npc.Def.OccupantType == state.OccupantType)
            {
                npc.Holding.Clear();
                npc.Holding.AddRange(held);
            }
        ResumePosts(save);
        foreach (var corpse in save.Free ?? []) FreeCorpses[corpse.Id] = corpse;
        SettleCopy(save);
        if (IsServer) return;
        Actors.Sync(0, _world.CameraRig.Camera.GlobalPosition);
        RefreshHudNow();
    }
}
