using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Doors, levers, lifts and clickable teleporters: who may use what, and what it does to the player.
public partial class GameplaySession
{
    private const float DoorReachMeters = 8f;
    private const float DoorKeyReachMeters = 4f;
    // How close a walking creature comes before it opens a door.
    private const float CreatureReachMeters = 2.5f;
    /// <summary>Tools of the source's lockpick type, and the percentage that each adds to the skill.</summary>
    private static readonly (int Item, int Bonus)[] Lockpicks = [(8995, 3), (16865, 2), (13010, 0)];

    /// <summary>The doors of this zone, or null where there are none or EverQuest's files are not there.</summary>
    internal ZoneDoors? Doors { get; private set; }
    internal CombatSounds Sounds { get; private set; } = null!;
    private EqZoneMapper? _doorMapper;
    private readonly Dictionary<SpawnedNpc, Vector3> _doorWalkers = new();
    private float _doorWatch;

    private void WireDoors()
    {
        if (Doors == null) return;
        Doors.Sounded += (name, door, repeat) => Sounds.AtDoor(name, door, repeat);
        _world.WorldRoot.AddChild(Doors);
        foreach (var door in Doors.All.Where(d => d.Def.Kind == DoorKind.Teleporter)) Platforms?.Hide(door.Rest.Origin);
        GD.Print($"EverQuest: {Doors.All.Count} doors, levers, lifts and other objects in {_world.ZoneCode}" +
                 (Doors.Missing.Count > 0 ? $", no model for {string.Join(", ", Doors.Missing)}" : "") + ".");
    }

    /// <summary>In the Sleeper's Tomb: the crystals and the shell follow the warders and the Sleeper.</summary>
    private void WireWards()
    {
        if (_world.ZoneCode != TombMagic.Tomb) return;
        var crystals = _world.Zone.GetNodeOrNull<WardCrystalsNode>("WardCrystals");
        var dome = Doors?.All.Select(d => d.Body.GetNodeOrNull<WardDomeNode>("WardDome")).FirstOrDefault(d => d != null);
        if (crystals != null || dome != null) _world.WorldRoot.AddChild(new WardWatch(Content, crystals, dome, () => !IsShared || HasCreatures) { Name = "WardWatch" });
    }

    private void LoadDoors()
    {
        DoorDef[] defs = ZoneDoorData.Load(_world.ZoneCode);
        if (defs.Length == 0) return;
        var installations = EqObjectModels.Installations(_world.AssetsRoot, _world.ZoneCode);
        if (installations.Count == 0
            || _world.Places is not { } mapper)
        {
            GD.PushWarning($"EverQuest: {_world.ZoneCode} has doors, but the EverQuest installation or the zone's regions map was not found, so none are shown.");
            return;
        }
        try
        {
            var wanted = defs.Where(d => d.Present && d.Kind != DoorKind.Hidden).Select(d => d.Model).ToHashSet(StringComparer.OrdinalIgnoreCase);
            Doors = new ZoneDoors(defs, EqObjectModels.Load(installations, _world.ZoneCode, wanted), mapper, _world.Player);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or InvalidOperationException)
        {
            GD.PushWarning($"EverQuest: the door models of {_world.ZoneCode} cannot be read: {ex.Message}");
            return;
        }
        _doorMapper = mapper;
    }

    /// <summary>A click in the world that hit no creature. False when it hit no door either.</summary>
    private bool ClickDoor(Vector2 screen)
    {
        if (Doors?.Pick(_world.CameraRig.Camera, screen) is not { } hit || !hit.Door.Def.Usable && !IsQuestDoor) return false;
        // The Plane of Sky's platforms have rules of their own.
        if (Platforms != null && hit.Door.Def.Kind == DoorKind.Teleporter)
        {
            var platform = Platforms.All.MinBy(p => p.At.DistanceSquaredTo(hit.Door.Rest.Origin));
            if (platform == null || platform.At.DistanceTo(hit.Door.Rest.Origin) > RunedPlatforms.SameMeters) return false;
            UsePlatform(platform);
            return true;
        }
        UseDoor(hit.Door, hit.At);
        return true;
    }

    internal void UseNearestDoor()
    {
        if (_world.Player is not { } player) return;
        if (Ferries?.Carrier != null && UseNearestShip()) return;
        if (Doors?.Nearest(player.GlobalPosition + Vector3.Up, DoorKeyReachMeters) is { } door) UseDoor(door, player.GlobalPosition);
        else if (!UseNearestShip()) ShowMessage("There is no door or lever close enough.");
    }

    /// <param name="onFoot">Walked into, as an entrance, instead of clicked.</param>
    internal bool UseDoor(ZoneDoors.Placed door, Vector3 at, bool onFoot = false)
    {
        if (_world.Player is not { } player || !Character.IsAlive || Character.IsUnconscious || _reviveTimer > 0f || !door.Def.Usable && !IsQuestDoor) return false;
        if (player.GlobalPosition.DistanceTo(at) > DoorReachMeters) { ShowMessage("You are too far away."); return false; }
        // A script may do something where a click on its own does nothing.
        if (!door.Def.Usable) { AskQuestDoor(door.Def.Id); return false; }
        // Shutting an open door needs no key.
        if (!door.Open && !Unlock(door.Def)) return false;
        // The gods' own portals open when they are dead, and their script sends the player on.
        if (_world.ZoneCode == "potimeb" && door.Def is { Kind: DoorKind.Teleporter, To.Zone: not "potimea" }) { AskQuestDoor(door.Def.Id); return true; }
        if (door.Def is { Kind: DoorKind.Teleporter, To: { } away } && PlaneAccess.Of(away.Zone) != null)
        {
            // The script behind the door may give the flag for it first.
            AskQuestDoor(door.Def.Id, () => EnterPlane(new SpellDestination(away.Zone, away.X, away.Y, away.Z, away.Heading), onFoot));
            return true;
        }
        AskQuestDoor(door.Def.Id);
        if (door.Def.Kind != DoorKind.Teleporter) return Doors!.Use(door);
        DoorDestination to = door.Def.To!;
        if (to.Zone == _world.ZoneCode) { StepThrough(to); return true; }
        return Travel(new SpellDestination(to.Zone, to.X, to.Y, to.Z, to.Heading), onFoot);
    }

    internal bool Unlock(DoorDef door)
    {
        if (!door.IsLocked) return true;
        if (door.Keys is { } keys && keys.Any(k => QuestRecord.Memory.Keys.Contains(k) || DroppedItems.FindId(k) is { } id && (Character.Inventory.AllIds().Contains(id) || Character.EquippedItemIds.Values.Contains(id)))) return true;
        if (door.Lock > 0 && SkillDatabase.IsUsable(Character, SkillDatabase.PickLock)
            && Lockpicks.FirstOrDefault(p => DroppedItems.FindId(p.Item) is { } id && Character.Inventory.AllIds().Contains(id)) is { Item: > 0 } tool)
        {
            float skill = Character.GetSkill(SkillDatabase.PickLock) * (1f + tool.Bonus / 100f);
            if (skill < door.Lock) { ShowMessage("You are not sufficiently skilled to pick this lock."); return false; }
            if (SkillDatabase.TrySkillUp(Character, SkillDatabase.PickLock))
                Say(ChatKind.System, $"You have become better at Pick Lock! ({Character.GetSkill(SkillDatabase.PickLock)})");
            ShowMessage("You successfully picked the lock.");
            return true;
        }
        ShowMessage("It's locked and you're not holding the key.");
        return false;
    }

    private void StepThrough(DoorDestination to)
    {
        Vector3 at = _doorMapper!.ToWorld(to.X, to.Y, to.Z);
        // The server gives the middle of the body.
        float floor = _world.ClosestFloor(at.X, at.Z, at.Y, 3f, float.NaN);
        if (!float.IsNaN(floor)) at.Y = floor + .05f;
        float yaw = YawOf(to.Heading);
        Jump(at, yaw, () => { Arrive(at, yaw); WorldChanged?.Invoke(); });
    }

    /// <summary>Moves the player within the zone, out of reach of whatever followed.</summary>
    private void Arrive(Vector3 at, float yaw)
    {
        foreach (var mob in _combatMobs.Values)
        {
            if (mob.IsRemote) Combat.Forget(mob);
            else mob.Aggroed = mob.AggroPet = false;
        }
        if (Combat.IsAutoAttacking) Combat.StopAutoAttack();
        SelectTarget(null);
        Content.EndDialog();
        MovePlayer(at);
        _world.Player!.SetFacingYaw(yaw);
        _world.CameraRig.AddYaw(yaw - Mathf.Pi - _world.CameraRig.Yaw);
    }

    /// <summary>Creatures open the doors that they walk up to.</summary>
    private void TickDoors(float step)
    {
        if (Doors == null || _world.Player is not { } player || (_doorWatch -= step) > 0f) return;
        _doorWatch = .25f;
        var closed = Doors.All.Where(d => !d.Open && d.Def.Kind == DoorKind.Door && !d.Def.IsLocked && ZoneDoors.Distance(d, player.GlobalPosition) < 60f).ToArray();
        if (closed.Length == 0) return;
        foreach (SpawnedNpc npc in Content.Npcs)
        {
            var at = new Vector3(npc.WorldX, npc.WorldY + 1f, npc.WorldZ);
            bool walked = _doorWalkers.TryGetValue(npc, out Vector3 before) && before.DistanceSquaredTo(at) > .01f;
            _doorWalkers[npc] = at;
            if (!walked || !npc.IsAlive || at.DistanceSquaredTo(player.GlobalPosition) > 65f * 65f) continue;
            Vector3 way = (at - before).Normalized();
            foreach (var door in closed)
                if (ZoneDoors.Distance(door, at) < CreatureReachMeters && way.Dot(door.Bounds.GetCenter() - at) > 0f) Doors.OpenFor(door);
        }
    }
}
