using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Private copies of raids: the entrances, the way in and out, and the wait after a victory. On a server the server decides who may enter
// which copy. In a private world this game does. docs/reference/raid-copies.md.
public partial class GameplaySession
{
    private const float CrystalReachMeters = 8f;

    /// <summary>A private copy is gone for good.</summary>
    internal event Action<string>? CopyClosed;
    internal GatePrompt Gate { get; } = new();
    /// <summary>Until when the character waits before fighting a boss in a copy again, by creature type, in milliseconds since 1970.</summary>
    internal Dictionary<int, long> RaidWaits { get; private set; } = new();
    internal void RestoreWaits(Dictionary<int, long>? saved) => RaidWaits = saved ?? new();

    private readonly List<(RaidGate Gate, DragonEgg Crystal, Vector3 At)> _crystals = new();
    private bool _copiesSwept, _asksCopy;

    // ------------------------------------------------------------------------------------------------ the copy itself

    /// <summary>Leaves only the bosses in the zone, unless the copy is one of everybody.</summary>
    private static void KeepBosses(ZoneContentDef def, RaidGate gate)
    {
        if (gate.Whole) return;
        def.Npcs.RemoveAll(n => n.Point is not { } point
            || !(point.Event != null ? point.Event.Spawn.Concat(point.Event.Sets.SelectMany(s => s.Types)) : point.Group.Entries.Select(e => e.Type)).Any(gate.Bosses.Contains));
    }

    /// <summary>A private copy has just been made. Bosses that the character has to wait for are not in it.</summary>
    private void BeginCopy()
    {
        if (!IsServer && _world.Copy != null && Online == null && !Escape.DebugEnabled) RemoveBosses(RaidCopies.Waits(_world.Gate!, RaidWaits).Select(w => w.Boss));
    }

    internal void RemoveBosses(IEnumerable<int> types)
    {
        foreach (int type in types)
            foreach (var npc in Content.Npcs.Where(n => n.IsAlive && n.Def.NpcTypeId == type).ToList()) Content.Vanish(npc);
    }

    internal bool IsAliveHere(int type) => Content.Npcs.Any(n => n.IsAlive && n.Def.NpcTypeId == type);
    internal bool FightsHere(int type) => Content.Npcs.Any(n => n.IsAlive && n.Def.NpcTypeId == type && MobOf(n)?.Aggroed == true);

    /// <summary>
    /// Whether going to this zone means staying in this place. A spell that leads to somewhere in the same zone takes the player out of a
    /// private lair, but not out of a copy of a whole zone.
    /// </summary>
    private bool StaysHere(string zone)
        => ZoneCopy.Is(zone) || _world.Copy == null ? ZoneCopy.KeyOf(zone) == ZoneCopy.KeyOf(_world.Place)
            : EqAssetsIndex.CleanKey(zone) == EqAssetsIndex.CleanKey(_world.ZoneCode) && _world.Gate?.Whole == true;

    /// <summary>The spot in the open world where somebody stands who leaves a copy.</summary>
    internal (string Zone, Vector3 At, float Yaw)? OutsideOf(string copy)
    {
        if (ZoneCopy.GateOf(copy) is not { } gate) return null;
        if (gate.Out.Zone == _world.ZoneCode) return _world.Landing(gate.Out) is var (at, yaw) ? (gate.Out.Zone, at, yaw) : null;
        if (!CacheLayout.IsCacheCurrent(_world.CacheRoot, gate.Out.Zone)
            || EqZoneMapper.TryLoad(_world.AssetsRoot, gate.Out.Zone, ZoneCacheReader.LoadMeta(_world.CacheRoot, gate.Out.Zone).UnitScale) is not { } mapper) return null;
        return (gate.Out.Zone, mapper.ToWorld(gate.Out.X, gate.Out.Y, gate.Out.Z), YawOf(gate.Out.Heading));
    }

    // ------------------------------------------------------------------------------------------------ the entrance

    private void WireCopies()
    {
        AddChild(Gate);
        foreach (var gate in RaidGates.In(_world.ZoneCode))
        {
            if (gate.Crystal is not { } spot || _mapper == null) continue;
            var crystal = new DragonEgg(crystal: true);
            _world.WorldRoot.AddChild(crystal);
            Vector3 at = _mapper.ToWorld(spot.X, spot.Y, spot.Z);
            // One on land stands on the ground, one in the water hangs where it is.
            if (!IsWet(at)) at.Y = _world.ClosestFloor(at.X, at.Z, at.Y + .5f, 6f, at.Y);
            crystal.Position = at;
            _crystals.Add((gate, crystal, at));
        }
        if (_world.Gate is { } here) Say(ChatKind.System, $"{here.Name}, private. {(here.Crystal != null ? "The crystal" : "The entrance")} leads back out.");
    }

    internal IEnumerable<Vector3> CrystalsForTest => _crystals.Select(c => c.At);

    private bool ClickCrystal(Vector2 screen)
    {
        if (_crystals.Count == 0 || _world.Player is not { } player) return false;
        var camera = _world.CameraRig.Camera;
        Vector3 from = camera.ProjectRayOrigin(screen);
        using var query = PhysicsRayQueryParameters3D.Create(from, from + camera.ProjectRayNormal(screen) * 200f, 1 | ZoneDoors.PickLayer);
        if (player is CollisionObject3D body) query.Exclude = [body.GetRid()];
        var hit = _world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (hit.Count == 0) return false;
        var node = hit["collider"].AsGodotObject();
        if (_crystals.FirstOrDefault(c => c.Crystal == node) is not { Gate: { } gate, At: var at }) return false;
        if (player.GlobalPosition.DistanceTo(at) > CrystalReachMeters) ShowMessage("You are too far away.");
        else ComeToGate(gate, null);
        return true;
    }

    /// <summary>Somebody uses the entrance of a raid. False when it is only a door for them.</summary>
    /// <param name="open">What it does in the open world, or null when it does nothing there.</param>
    internal bool ComeToGate(RaidGate gate, Action? open)
    {
        if (!Character.IsAlive || _world.Player is not { } player) return false;
        if (_world.Copy != null)
        {
            if (gate.Key != _world.Gate?.Key) return false;
            LeaveCopy();
            return true;
        }
        // From behind it is the way out for whoever is in there in the open world.
        if (open != null && _world.Landing(gate.In) is var (inside, _) && _world.Landing(gate.Out) is var (outside, _)
            && player.GlobalPosition.DistanceTo(inside) < player.GlobalPosition.DistanceTo(outside)) return false;
        Vector3 at = player.GlobalPosition;
        string who = Parties.InRaid(Character) ? "for your raid" : Parties.Own is { Members.Count: > 1 } ? "for your group" : "for you alone";
        var waits = Escape.DebugEnabled ? [] : RaidCopies.Waits(gate, RaidWaits);
        string detail = $"Private is a copy {who}." + (waits.Count > 0 ? " " + (gate.Bosses.Length == 1 ? "Your wait" : "Your shortest wait") + $" there ends in {Game.Social.Persona.Span(waits.Min(w => w.Seconds))}." : "");
        Gate.Ask(gate.Name, detail, open != null ? "Open World" : "Stay", () => AskForCopy(gate), () => open?.Invoke(),
            () => Character.IsAlive && _world.Player is { } p && p.GlobalPosition.DistanceTo(at) < 12f);
        return true;
    }

    /// <summary>Wants to go into a private copy, a new one or the one of their friends.</summary>
    internal void AskForCopy(RaidGate gate)
    {
        if (!Character.IsAlive || _asksCopy) return;
        if (WhyNotGo(gate.Zone) is { } closed) { ShowMessage(closed, 4.0); return; }
        if (Online != null)
        {
            _asksCopy = true;
            Online.Tell(Msg.CopyAsk, w => w.Write(gate.Key));
            return;
        }
        string? place = KeptCopy(gate);
        if (place == null)
        {
            if (!Escape.DebugEnabled && RaidCopies.WhyNotOpen(gate, RaidWaits) is { } no) { ShowMessage(no, 6.0); Say(ChatKind.System, no); return; }
            place = ZoneCopy.Make(gate);
        }
        GoTo(place, gate.In);
    }

    private void LeaveCopy()
    {
        if (_world.Gate is { } gate) GoTo(gate.Out.Zone, gate.Out);
    }

    /// <summary>All of the player's test players come along, whatever group they are in.</summary>
    private void GoTo(string place, SpellDestination spot)
    {
        if (TravelRequested == null) return;
        foreach (var bot in _bots) SendAway(bot, spot, elsewhere: true);
        _leftAt = RealSeconds;
        WorldChanged?.Invoke();
        TravelRequested(place, spot);
    }

    // ------------------------------------------------------------------------------------------------ on a server

    private void HearCopy(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(Gate)) return;
        switch (kind)
        {
            case Msg.CopyOpen:
                _asksCopy = false;
                string place = r.ReadString(), why = r.ReadString();
                if (why != "") { ShowMessage(why, 6.0); Say(ChatKind.System, why); }
                else if (ZoneCopy.GateOf(place) is { } gate && Character.IsAlive) GoTo(place, gate.In);
                break;
            case Msg.CopyGone: EndCopy(r.ReadString()); break;
            case Msg.RaidWaits:
                RaidWaits = Enumerable.Range(0, r.ReadUInt16()).Select(_ => (r.ReadInt32(), r.ReadInt64())).ToDictionary(w => w.Item1, w => w.Item2);
                break;
        }
    }

    /// <summary>A copy has closed. Corpses that lay in it lie in front of the entrance now.</summary>
    private void EndCopy(string place)
    {
        if (!ZoneCopy.Is(place)) return;
        if (place == _world.Copy) { ShowMessage(RaidCopies.Gone, 5.0); LeaveCopy(); return; }
        if (OutsideOf(place) is { } outside)
        {
            int n = 0;
            foreach (var corpse in Graves.All.Where(c => c.Zone == place).ToList())
            {
                corpse.Zone = outside.Zone;
                // Side by side, so that each can be clicked.
                var step = new Vector3(MathF.Cos(outside.Yaw), 0f, -MathF.Sin(outside.Yaw)) * ((n + 1) / 2 * (n % 2 == 0 ? 1f : -1f));
                n++;
                Graves.Move(corpse, outside.At.X + step.X, outside.At.Y, outside.At.Z + step.Z);
            }
            if (n > 0) Say(ChatKind.System, $"{ZoneCopy.GateOf(place)!.Name} has closed. {(n == 1 ? "Your corpse lies" : "Your corpses lie")} in front of the entrance.");
            _gravesChanged |= n > 0;
        }
        CopyClosed?.Invoke(place);
        WorldChanged?.Invoke();
    }

    // ------------------------------------------------------------------------------------------------ in a private world

    /// <summary>The player's own copy that can still be entered, or null.</summary>
    private string? KeptCopy(RaidGate gate)
        => KeptCopies().Where(c => ZoneCopy.GateOf(c) == gate && ZoneCopy.MadeAt(c) > DateTimeOffset.UnixEpoch).MaxBy(ZoneCopy.MadeAt);

    /// <summary>A copy is a saved zone. Its file is written for as long as somebody is in it.</summary>
    private static List<string> KeptCopies()
    {
        if (!Directory.Exists(WorldSave.DirectoryPath)) return [];
        return Directory.GetFiles(WorldSave.DirectoryPath, "*~*.json").Where(f => (DateTime.UtcNow - File.GetLastWriteTimeUtc(f)).TotalSeconds < RaidCopies.KeptSeconds)
            .Select(f => Path.GetFileNameWithoutExtension(f)!).ToList();
    }

    private void TickCopies(float dt)
    {
        if (_copiesSwept || Entering) return;
        _copiesSwept = true;
        // The server says by itself which are gone, once it hears of the corpses.
        if (Online != null) return;
        var kept = KeptCopies();
        foreach (string gone in Graves.All.Select(c => c.Zone).Where(z => ZoneCopy.Is(z) && z != _world.Copy && !kept.Contains(z)).Distinct().ToList()) EndCopy(gone);
        if (!Directory.Exists(WorldSave.DirectoryPath)) return;
        foreach (string file in Directory.GetFiles(WorldSave.DirectoryPath, "*~*.json*"))
        {
            string place = Path.GetFileName(file).Split('.')[0];
            if (place == _world.Copy || kept.Contains(place)) continue;
            try { File.Delete(file); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"{file} could not be deleted: {ex.Message}"); }
        }
    }

    /// <summary>A boss has fallen in a private copy.</summary>
    private void NoteWait(SpawnedNpc npc)
    {
        if (Online != null || _world.Gate is not { } gate || !gate.Bosses.Contains(npc.Def.NpcTypeId)) return;
        RaidWaits[npc.Def.NpcTypeId] = DateTimeOffset.UtcNow.AddHours(RaidCopies.WaitHours).ToUnixTimeMilliseconds();
        WorldChanged?.Invoke();
    }
}
