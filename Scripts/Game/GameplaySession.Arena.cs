using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// The fight against both old dragons in the Arena. Whoever owns the zone, a server or a private world, decides who may call them, brings
// them and keeps the egg's rest. Each game shows the egg and their way in by itself. docs/reference/dragon-flight.md.
public partial class GameplaySession
{
    private const float EggReachMeters = 7f, BodySeconds = 5f, JoinMeters = 55f;
    private ArenaFight? _fight;
    private DragonEgg? _egg;
    /// <summary>The egg rests on the server.</summary>
    private bool _eggRests;
    private Vector3 _eggAt, _ringMiddle;
    private bool _oneFell;
    private readonly Dictionary<string, float> _fallen = new();

    internal ArenaFight? DragonFight => _fight;
    internal DragonEgg? Egg => _egg;
    internal Vector3 EggAt => _eggAt;
    internal Vector3 RingMiddle => _ringMiddle;

    /// <summary>Whether this game or server runs the fight, and does not only show it.</summary>
    private bool RunsFight => IsServer || !IsShared && (Online == null || _zoneKnown);

    private Vector3 SeatOf(ArenaFight.Dragon dragon) => ArenaPlace(ArenaFight.Middle.X, ArenaFight.Middle.Y + dragon.Side, ArenaFight.Middle.Z);

    private Vector3 ArenaPlace(float x, float y, float z)
    {
        Vector3 at = _mapper!.ToWorld(x, y, z);
        at.Y = _world.ClosestFloor(at.X, at.Z, at.Y + .5f, 4f, at.Y);
        return at;
    }

    /// <summary>Not on the main thread. Reads ahead of time what the dragons need, so that nothing stops when they fly.</summary>
    private void LoadDragons()
    {
        bool arena = _world.ZoneCode == ArenaFight.Zone;
        if (arena && _mapper != null)
        {
            _fight = new ArenaFight();
            _eggAt = ArenaPlace(ArenaFight.EggAt.X, ArenaFight.EggAt.Y, ArenaFight.EggAt.Z);
            _ringMiddle = ArenaPlace(ArenaFight.Middle.X, ArenaFight.Middle.Y, ArenaFight.Middle.Z);
        }
        if (IsServer) return;
        var flying = ArenaFight.Both.Where(d => arena || d.Key.StartsWith(_world.ZoneCode + "/", StringComparison.Ordinal)).ToList();
        if (flying.Count == 0) return;
        Actors.WarmDragons(flying.Select(DragonDef).OfType<NpcDef>().ToList(), chest: !arena);
        if (_fight != null) _egg = new DragonEgg();
    }

    private void PlaceEgg()
    {
        if (_egg == null) return;
        _world.WorldRoot.AddChild(_egg);
        _egg.Position = _eggAt;
    }

    private static NpcDef? DragonDef(ArenaFight.Dragon dragon) => MobCatalog.Catalog.ByKey(dragon.Key)?.Make(new Random(1));

    // ------------------------------------------------------------------------------------------------ the egg

    private bool ClickEgg(Vector2 screen)
    {
        if (_egg == null || _world.Player is not { } player) return false;
        var camera = _world.CameraRig.Camera;
        Vector3 from = camera.ProjectRayOrigin(screen);
        using var query = PhysicsRayQueryParameters3D.Create(from, from + camera.ProjectRayNormal(screen) * 200f, 1 | ZoneDoors.PickLayer);
        if (player is CollisionObject3D body) query.Exclude = [body.GetRid()];
        var hit = _world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (hit.Count == 0 || hit["collider"].AsGodotObject() != _egg) return false;
        TouchEgg();
        return true;
    }

    /// <summary>A beaten dragon's chest opens with either button.</summary>
    private bool ClickChest(Vector2 screen)
    {
        if (Actors.PickCorpse(_world.CameraRig.Camera, screen) is not { } id || !Actors.IsChest(id)) return false;
        OpenCorpse(id);
        return true;
    }

    internal void TouchEgg()
    {
        if (_fight == null || _world.Player is not { } player || !Character.IsAlive || Character.IsUnconscious) return;
        if (player.GlobalPosition.DistanceTo(_eggAt) > EggReachMeters) { ShowMessage("You are too far away."); return; }
        var beaten = ArenaFight.Both.Select(d => ArenaFight.HasBeaten(QuestRecord.Memory, d)).ToArray();
        if (IsShared) Online?.Tell(Msg.Egg, w => { foreach (bool one in beaten) w.Write(one); w.Write(Escape.DebugEnabled); });
        else if (RunsFight && WakeEgg(beaten, Escape.DebugEnabled) is { } no) ShowMessage(no, 5.0);
    }

    /// <summary>On the server: a player touches the egg.</summary>
    internal string? EggTouched(ushort id, bool[] beaten, bool debug)
        => _fight == null || !_fighters.TryGetValue(id, out var who) || !who.Engine.CanFight ? null
            : who.At.DistanceTo(_eggAt) > EggReachMeters + 3f ? "You are too far away." : WakeEgg(beaten, debug);

    /// <summary>Calls the dragons, or says why they do not come.</summary>
    private string? WakeEgg(bool[] beaten, bool debug)
    {
        if (_fight!.WhyNot(d => beaten[Array.IndexOf(ArenaFight.Both, d)], debug) is { } no) return no;
        (_fight.Since, _fight.Idle, _oneFell) = (0f, 0f, false);
        TurnFight(ArenaPhase.Arriving);
        TellArena("The prismatic egg blazes with light, and from far above two roars answer it.");
        return null;
    }

    private void TellArena(string text)
    {
        if (IsServer) Ear?.Told(_eggAt, ChatKind.Shout, text);
        else Say(ChatKind.Shout, text);
    }

    private void TurnFight(ArenaPhase phase)
    {
        _fight!.Phase = phase;
        if (IsServer) Ear?.FightTurned();
        else ShowFight();
    }

    /// <summary>What everyone in the zone has to know about the fight.</summary>
    internal void WriteFight(BinaryWriter w)
    {
        w.Write((byte)(_fight?.Phase ?? ArenaPhase.Quiet));
        w.Write(_fight?.Since ?? 0f);
        w.Write(_fight?.Rests ?? false);
    }

    private void HearFight(BinaryReader r)
    {
        var phase = (ArenaPhase)r.ReadByte();
        float since = r.ReadFinite();
        bool rests = r.ReadBoolean();
        if (_fight == null || !Enum.IsDefined(phase)) return;
        (_fight.Since, _eggRests) = (since, rests);
        TurnFight(phase);
    }

    private void ShowFight()
    {
        if (Actors == null || _fight == null) return;
        if (_fight.Phase == ArenaPhase.Arriving)
            Actors.ShowArrival(ArenaFight.Both.Select(DragonDef).OfType<NpcDef>().ToList(), _ringMiddle, SeatOf(ArenaFight.Both[0]), _fight.Since);
        else if (_fight.Phase == ArenaPhase.Quiet) Actors.EndArrival();
    }

    // ------------------------------------------------------------------------------------------------ the fight

    private void TickFight(float dt)
    {
        if (_fight == null) return;
        if (_egg != null) _egg.Awake = _fight.Phase == ArenaPhase.Quiet && !(IsShared ? _eggRests : _fight.Rests);
        if (_fight.Phase == ArenaPhase.Arriving) _fight.Since += dt;
        if (!RunsFight) return;
        // Whatever fell stays a moment, because its body lies down from the way it hung in the air.
        foreach (string id in _fallen.Keys.ToList())
        {
            if ((_fallen[id] -= dt) > 0f) continue;
            _fallen.Remove(id);
            if (Content.FindNpc(id) is { IsAlive: false } gone) RemoveDragon(gone);
        }
        if (_fight.Phase == ArenaPhase.Arriving && _fight.Since >= ArenaFight.ArrivalSeconds)
        {
            foreach (var dragon in ArenaFight.Both) BringDragon(dragon);
            _fight.Idle = 0f;
            TurnFight(ArenaPhase.Fighting);
        }
        else if (_fight.Phase == ArenaPhase.Fighting) RunFight(dt);
        // The egg wakes when its rest is over.
        else if (IsServer && _fight.ReadyMs > 0 && !_fight.Rests)
        {
            _fight.ReadyMs = 0;
            TurnFight(ArenaPhase.Quiet);
        }
    }

    private void BringDragon(ArenaFight.Dragon dragon)
    {
        if (Content.FindNpc(dragon.Id) is { } old) RemoveDragon(old);
        _fallen.Remove(dragon.Id);
        if (DragonDef(dragon) is not { } def) return;
        PlaceDragon(def, dragon.Id, SeatOf(dragon), _ringMiddle);
    }

    /// <summary>Both a server and the games of its players make them from the same data.</summary>
    private SpawnedNpc PlaceDragon(NpcDef def, string id, Vector3 at, Vector3 faces)
    {
        def.Id = id;
        def.OffsetX = at.X - Content.OriginX;
        def.OffsetZ = at.Z - Content.OriginZ;
        def.GroundHintY = at.Y;
        def.SpawnYaw = MathF.Atan2(faces.X - at.X, faces.Z - at.Z);
        SpawnedNpc npc = Content.AddDebugMob(def);
        npc.Yaw = def.SpawnYaw;
        PlaceCreated(npc);
        return npc;
    }

    private void RemoveDragon(SpawnedNpc npc)
    {
        TakeOut(npc);
        Content.RemoveScripted(npc);
    }

    private void RunFight(float dt)
    {
        var alive = new List<(SpawnedNpc Npc, CombatMob Mob)>();
        foreach (var dragon in ArenaFight.Both)
        {
            if (Content.FindNpc(dragon.Id) is { IsAlive: true } npc && _combatMobs.GetValueOrDefault(npc.Id) is { } mob) alive.Add((npc, mob));
            else if (Content.FindNpc(dragon.Id) is { IsAlive: false } && _fallen.TryAdd(dragon.Id, BodySeconds)) _oneFell = true;
        }
        if (alive.Count == 0) { EndFight(); return; }
        foreach (var (npc, mob) in alive)
        {
            if (!mob.Aggroed) continue;
            _fight!.Idle = 0f;
            // Whoever fights one of them fights both.
            foreach (var (_, other) in alive)
                if (!other.Aggroed && (mob.Holder ?? Combat) is { CanFight: true } foe && Engage(Content.FindNpc(other.DefId)!).Home.DistanceTo(new(foe.PlayerX, foe.PlayerY, foe.PlayerZ)) < JoinMeters) foe.Anger(other);
        }
        _fight!.Idle += dt;
        if (_fight.Idle < (SomeoneNear(_ringMiddle, ArenaFight.NearMeters) ? ArenaFight.PatienceSeconds : ArenaFight.LonelySeconds)) return;
        foreach (var (npc, _) in alive) RemoveDragon(npc);
        TellArena("Nobody stands against the dragons. They rise from the Arena and are gone.");
        EndFight();
    }

    /// <summary>The egg rests if at least one of them has fallen, or one could be killed over and over.</summary>
    private void EndFight()
    {
        _fight!.ReadyMs = _oneFell ? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + ArenaFight.RestMs : 0;
        TurnFight(ArenaPhase.Quiet);
        if (IsServer) Changed = true;
        else WorldChanged?.Invoke();
    }

    /// <summary>A dragon was beaten, and this character had a part in it.</summary>
    private void NoteDragon(SpawnedNpc npc) => ArenaFight.Note(QuestRecord.Memory, npc.Def.NpcTypeId);
}
