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
    private const float EggReachMeters = 7f, BodySeconds = 5f;
    private ArenaFight? _fight;
    private DragonEgg? _egg;
    /// <summary>The egg rests on the server.</summary>
    private bool _eggRests;
    private Vector3 _eggAt, _ringMiddle;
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

    private static NpcDef? DragonDef(ArenaFight.Dragon dragon)
    {
        if (MobCatalog.Catalog.ByKey(dragon.Key)?.Make(new Random(1)) is not { } def) return null;
        def.MaxHp = ArenaFight.Health;
        // Their fight here is balanced by itself.
        if (RaidTuning.Find(def.NpcTypeId)?.Eq is { } eq) (def.DamageMin, def.DamageMax) = ((int)(eq.Min * ArenaFight.Blows), (int)(eq.Max * ArenaFight.Blows));
        return def;
    }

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
        ComeToEgg();
        return true;
    }

    /// <summary>A beaten dragon's chest opens with either button.</summary>
    private bool ClickChest(Vector2 screen)
    {
        if (Actors.PickCorpse(_world.CameraRig.Camera, screen) is not { } id || !Actors.IsChest(id)) return false;
        OpenCorpse(id);
        return true;
    }

    /// <summary>In the open world the egg asks whether to fight in private. In a private Arena it calls the dragons, and leads out once they are beaten.</summary>
    internal void ComeToEgg()
    {
        if (_fight == null || _world.Player is not { } player || !Character.IsAlive || Character.IsUnconscious) return;
        bool near = player.GlobalPosition.DistanceTo(_eggAt) <= EggReachMeters;
        if (near && _world.Copy != null && _fight.Phase == ArenaPhase.Quiet && (IsShared ? _eggRests : _fight.Rests)) LeaveCopy();
        else if (near && _world.Copy == null && RaidGates.Of(RaidGates.Egg) is { } gate && (Escape.DebugEnabled || ArenaFight.HasBeatenBoth(QuestRecord.Memory))) AskWhere(gate, null, TouchEgg);
        else TouchEgg();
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
        (_fight.Since, _fight.Idle, _said) = (0f, 0f, 0);
        TurnFight(ArenaPhase.Arriving);
        TellArena("The prismatic egg blazes with light, and from far above two roars answer it.");
        return null;
    }

    private void TellArena(string text, ChatKind kind = ChatKind.Shout)
    {
        if (IsServer) Ear?.Told(_eggAt, kind, text, float.MaxValue);
        else Say(kind, text);
        if (UserFolder.Test != null) Heard.Add(text);
    }

    private void TurnFight(ArenaPhase phase)
    {
        _fight!.Phase = phase;
        // Test players split up for this fight.
        _bandsChanged = true;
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
        _toldProven = null;
    }

    /// <summary>What the server was told last about the player's victories. Test players count as if they had beaten both.</summary>
    private bool? _toldProven;

    /// <summary>
    /// Whoever has not beaten both dragons in their lairs is hunted here. Only the player's game knows the victories, so it tells the server,
    /// which decides whom the dragons go for. The game itself makes their blows harder.
    /// </summary>
    private void KnowTheUnproven()
    {
        foreach (var dragon in ArenaFight.Both) if (_combatMobs.GetValueOrDefault(dragon.Id) is { } mob) mob.HatesUnproven = true;
        if (IsServer) return;
        bool proven = Escape.DebugEnabled || ArenaFight.HasBeatenBoth(QuestRecord.Memory);
        Combat.Unproven = !proven;
        if (!IsShared || _toldProven == proven) return;
        _toldProven = proven;
        Online?.Tell(Msg.Proven, w => w.Write(proven));
    }

    /// <summary>On the server: whether this player has beaten both.</summary>
    internal void HearProven(ushort id, bool proven) { if (_fighters.TryGetValue(id, out var who)) who.Engine.Unproven = !proven; }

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
        KnowTheUnproven();
        if (_egg != null) _egg.Awake = _fight.Phase == ArenaPhase.Quiet && !(IsShared ? _eggRests : _fight.Rests);
        if (_fight.Phase == ArenaPhase.Arriving) _fight.Since += dt;
        if (!RunsFight) return;
        if (_dragonsWait != null) BringBack();
        while (_fight.Phase == ArenaPhase.Arriving && _said < ArenaFight.Welcome.Length && ArenaFight.Welcome[_said].At <= _fight.Since)
        {
            var (_, who, text) = ArenaFight.Welcome[_said++];
            Shout(who, text);
        }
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
            BeginFight();
            TellArena(ArenaFight.Hurry);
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

    /// <summary>Both have fallen, and the egg rests.</summary>
    private void EndFight()
    {
        _fight!.ReadyMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (_world.Copy != null ? 365L * 86_400_000 : ArenaFight.RestMs);
        TurnFight(ArenaPhase.Quiet);
        if (_world.Copy != null)
        {
            NoteWait(RaidGates.BothDragons);
            CopyWon?.Invoke(RaidGates.BothDragons);
        }
        if (IsServer) Changed = true;
        else WorldChanged?.Invoke();
    }

    /// <summary>A dragon was beaten, and this character had a part in it.</summary>
    private void NoteDragon(SpawnedNpc npc) => ArenaFight.Note(QuestRecord.Memory, npc.Def.NpcTypeId);
}
