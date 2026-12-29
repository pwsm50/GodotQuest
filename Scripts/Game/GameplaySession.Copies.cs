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
    /// <summary>In a private world: the last private copy of each raid, by the key of its entrance.</summary>
    internal Dictionary<string, string> RaidPlaces { get; private set; } = new();
    internal void RestoreWaits(Dictionary<int, long>? saved, Dictionary<string, string>? places)
    {
        // The newest one, where several lairs have become one zone.
        RaidPlaces = (places ?? []).GroupBy(p => RaidGates.Of(p.Key)?.Key ?? p.Key).ToDictionary(g => g.Key, g => g.MaxBy(p => ZoneCopy.MadeAt(p.Value)).Value);
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        RaidWaits = saved?.Where(w => w.Value > now).ToDictionary(w => w.Key, w => w.Value) ?? new();
    }
    internal LockoutWindow Lockouts { get; private set; } = null!;
    private bool _waitsKnown;

    private readonly List<(RaidGate Gate, DragonEgg Crystal, Vector3 At)> _crystals = new();
    private bool _copiesSwept, _asksCopy;
    /// <summary>Where the player wants to arrive in the copy that they have asked for.</summary>
    private SpellDestination? _copySpot;

    // ------------------------------------------------------------------------------------------------ the copy itself

    /// <summary>Leaves only the bosses in the zone, unless the copy is one of everybody.</summary>
    private static void KeepBosses(ZoneContentDef def, RaidGate gate)
    {
        if (!gate.Whole) def.Npcs.RemoveAll(n => n.Point is not { } point
            || !(point.Event != null ? point.Event.Spawn.Concat(point.Event.Sets.SelectMany(s => s.Types)) : point.Group.Entries.Select(e => e.Type)).Any(t => gate.Bosses.Contains(t) || gate.Keep.Contains(t)));
        if (gate.Brings is not { } boss || def.Scripted?.Types.GetValueOrDefault(boss.Boss) is not { } type) return;
        var group = new SpawnGroup { Id = -ReadyPoint, Entries = [new(boss.Boss, 100, -1, -1)] };
        def.Npcs.Add(new NpcDef
        {
            Id = $"{gate.Zone}_ready_{boss.Boss}", HasEqCoords = true, EqX = boss.X, EqY = boss.Y, EqZ = boss.Z, SpawnYaw = boss.Heading * MathF.Tau / 512 - MathF.PI / 2, RespawnSeconds = 1e6f,
            RoamPathId = boss.Route > 0 ? $"{gate.Zone}_grid_{boss.Route}" : null, Point = new SpawnPoint { Id = -ReadyPoint, Zone = def.Scripted, Group = group, RespawnSeconds = 1e6f },
        }.As(type, type.Level));
    }

    private const int ReadyPoint = 90000;

    /// <summary>
    /// The scripts of a copy start anew when the zone is loaded again. The next boss of a fight whose first ones are
    /// already dead would never come then, so it is there at once.
    /// </summary>
    private void ResumeFight()
    {
        if (_world.Gate is not { Later.Length: > 0 } gate || Online != null) return;
        bool Fell(int type) => Content.Npcs.Where(n => n.Def.NpcTypeId == type).ToList() is { Count: > 0 } all && all.All(n => !n.IsAlive) || Fallen.Contains(type);
        foreach (var stage in gate.Later)
        {
            if (stage.After == 0 || IsAliveHere(stage.Boss) || Fallen.Contains(stage.Boss) || !Fell(stage.After)) continue;
            BringStage(stage);
            return;
        }
    }

    // ---- what waits for the raid while the copy sleeps

    private readonly HashSet<int> _passed = [];
    private WorldSave.Helper[] _helpers = [];

    private WorldSave.Helper[]? CaptureHelpers()
    {
        if (_world.Gate is not { } gate || Quests == null) return null;
        // Before the scripts run, they are still where the last save says.
        if (!_questsRun) return _helpers.Length > 0 ? _helpers : null;
        var ends = gate.Events.SelectMany(e => e.Ends).ToHashSet();
        var all = Quests.Waiting(n => IsScripted(n) && ends.Contains(n.Def.NpcTypeId)).Select(l =>
        {
            var at = _questWorld.PlaceOf(l.Npc);
            return new WorldSave.Helper(l.Type, at.X, at.Y, at.Z, at.Heading, l.Safe);
        }).ToArray();
        return all.Length > 0 ? all : null;
    }

    /// <summary>The scripts have begun in a copy that was asleep. Whoever waited for the raid is there again, and so is the way to what is left.</summary>
    private void WakeHelpers()
    {
        if (_world.Gate is not { } gate || Quests == null) return;
        foreach (var helper in _helpers)
        {
            if (Quests.OfType(helper.Type).Any() || Fallen.Contains(helper.Type) || _passed.Contains(helper.Type)) continue;
            if (_questWorld.Spawn(helper.Type, 0, new(helper.X, helper.Y, helper.Z, helper.Heading)) is { } npc) Quests.Return(npc, helper.Safe);
        }
        _helpers = [];
        foreach (var e in gate.Events)
        {
            bool Reached(int type) => _passed.Contains(type) || Fallen.Contains(type) || Quests.OfType(type).Any();
            if (e.Sum != 0 && Reached(e.Sum)) continue;
            if (e.Ends.Any(t => _passed.Contains(t) || Fallen.Contains(t)))
            {
                if (e.Teller != 0) Quests.Later(() => { foreach (var teller in Quests.OfType(e.Teller).ToList()) Quests.Signal(teller, e.Signal); });
                continue;
            }
            if (e.Ends.Any(Reached)) continue;
            var places = Content.Npcs.Where(n => n.Def.Point is { } p && p.Event == null && !IsScripted(n) && p.Group.Entries.Any(t => e.Begins.Contains(t.Type))).ToList();
            var living = places.Where(n => n.IsAlive).DistinctBy(n => n.Def.NpcTypeId).ToList();
            foreach (var dead in places.Where(n => !n.IsAlive).ToList())
                if (!e.Counts || living.Count == 0) Content.Refill(dead);
                else Quests.Later(() => { foreach (var one in living.Where(n => n.IsAlive)) Quests.Signal(one, dead.Def.Point!.Id); });
        }
    }

    /// <summary>Somebody has died in a private copy whom an event waited for.</summary>
    private void NotePassed(int type)
    {
        if (_world.Gate is not { } gate || Online != null || !gate.Events.Any(e => e.Sum == type || e.Ends.Contains(type)) || !_passed.Add(type)) return;
        Changed = true;
        WorldChanged?.Invoke();
    }

    internal bool CarriesForTest(int item) => _questWorld.Has(item);
    internal void BringStage(RaidStage stage) => _questWorld.Spawn(stage.Boss, 0, new(stage.X, stage.Y, stage.Z, stage.Heading));

    /// <summary>In a private copy: the bosses that have been beaten there.</summary>
    internal HashSet<int> Fallen { get; } = [];
    private long _keptUntil;

    /// <summary>A private copy is there as it was left. Whoever has fallen in it stays dead, also when the last save is older than that.</summary>
    private void SettleCopy(WorldSave? save)
    {
        if (_world.Copy is not { } place || _world.Gate is not { } gate || Online != null) return;
        Fallen.UnionWith(save?.Fallen ?? []);
        _keptUntil = save?.KeptUntilMs ?? 0;
        _passed.UnionWith(save?.Passed ?? []);
        _helpers = save?.Helpers ?? [];
        if (!IsServer && !Escape.DebugEnabled && RaidPlaces.GetValueOrDefault(gate.Key) == place) Fallen.UnionWith(gate.Bosses.Where(RaidWaits.ContainsKey));
        RemoveBosses(Fallen);
    }

    /// <summary>On a server: what it has noted about this copy itself.</summary>
    internal void KnowFallen(IEnumerable<int> bosses)
    {
        Fallen.UnionWith(bosses);
        RemoveBosses(Fallen);
        ResumeFight();
    }

    /// <summary>The dead of this copy come back, its bosses too. Lockouts stay.</summary>
    internal event Action? FallenForgotten;
    internal void ForgetFallen()
    {
        if (_world.Copy == null) return;
        Content.Barred.ExceptWith(Fallen);
        if (_fight is { Phase: ArenaPhase.Quiet } && Fallen.Contains(RaidGates.BothDragons))
        {
            _fight.ReadyMs = 0;
            TurnFight(ArenaPhase.Quiet);
        }
        Fallen.Clear();
        _passed.Clear();
        FallenForgotten?.Invoke();
        Changed = true;
    }

    internal void RemoveBosses(IEnumerable<int> types)
    {
        foreach (int type in types.ToList())
        {
            Content.Barred.Add(type);
            foreach (var npc in Content.Npcs.Where(n => n.IsAlive && n.Def.NpcTypeId == type).ToList()) Content.Vanish(npc);
        }
    }

    /// <summary>In a copy of the Arena: both dragons have been beaten.</summary>
    internal event Action<int>? CopyWon;

    internal bool IsAliveHere(int type) => type == RaidGates.BothDragons ? _fight is { Rests: false } : Content.Npcs.Any(n => n.IsAlive && n.Def.NpcTypeId == type);
    internal bool FightsHere(int type) => type == RaidGates.BothDragons ? _fight?.Phase == ArenaPhase.Fighting : Content.Npcs.Any(n => n.IsAlive && n.Def.NpcTypeId == type && MobOf(n)?.Aggroed == true);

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
            if ((_world.Gate == gate ? gate.Exit ?? gate.Crystal : gate.Crystal) is not { } spot || _mapper == null || _world.Gate is { } own && own != gate) continue;
            var crystal = new DragonEgg(crystal: true);
            _world.WorldRoot.AddChild(crystal);
            Vector3 at = _mapper.ToWorld(spot.X, spot.Y, spot.Z);
            // One on land stands on the ground, one in the water hangs where it is.
            if (!IsWet(at)) at.Y = _world.ClosestFloor(at.X, at.Z, at.Y + .5f, 6f, at.Y);
            crystal.Position = at;
            _crystals.Add((gate, crystal, at));
        }
        if (_world.Gate is { } here) Say(ChatKind.System, $"{here.Name}, private." + $" {(here.FallsOut ? "Falling off the islands" : here.Crystal != null || here.Exit != null || here.Whole ? "The crystal" : "The entrance")} leads back out.");
    }

    /// <summary>
    /// A copy of a whole zone has a crystal beside the place where players arrive, because some zones have no way out on foot. Every game
    /// finds the same spot for it, from the same ground.
    /// </summary>
    private void PlaceExit()
    {
        if (IsServer || _world.Gate is not { Whole: true, FallsOut: false } gate || _world.Landing(gate.In) is not var (middle, _)) return;
        bool wet = IsWet(middle);
        Vector3? found = null;
        foreach (float far in new[] { 5f, 4f, 3f, 7f, 2.2f })
        {
            for (int i = 0; i < 16 && found == null; i++)
            {
                float angle = i * MathF.Tau / 16f;
                var at = middle + new Vector3(MathF.Cos(angle), 0f, MathF.Sin(angle)) * far;
                if (!wet) at.Y = _world.ClosestFloor(at.X, at.Z, middle.Y + .3f, 1.5f, float.NaN);
                if (!float.IsFinite(at.Y) || IsWet(at) != wet || _egg != null && at.DistanceTo(_eggAt) < 5f) continue;
                // Room around it, and nothing between it and the player.
                var side = new Vector3(-MathF.Sin(angle), 0f, MathF.Cos(angle)) * .9f;
                if (IsOpen(middle, at) && IsOpen(at, at + side) && IsOpen(at, at - side) && IsOpen(at, at + (at - middle).Normalized() * .9f)) found = at;
            }
            if (found != null) break;
        }
        // Better in an odd place than none at all.
        var crystal = new DragonEgg(crystal: true);
        _world.WorldRoot.AddChild(crystal);
        crystal.Position = found ?? middle + new Vector3(0f, 0f, 2.2f);
        _crystals.Add((gate, crystal, crystal.Position));
    }

    private bool IsOpen(Vector3 from, Vector3 to)
    {
        using var query = PhysicsRayQueryParameters3D.Create(from + Vector3.Up * 1.1f, to + Vector3.Up * 1.1f, 1);
        if (_world.Player is CollisionObject3D body) query.Exclude = [body.GetRid()];
        return _world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(query).Count == 0;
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
        else UseCrystal(gate);
        return true;
    }

    internal void UseCrystal(RaidGate gate)
    {
        if (_world.Copy != null && gate.Whole) { if (Character.IsAlive) LeaveCopy(); }
        else ComeToGate(gate, null);
    }

    /// <summary>Somebody uses the entrance of a raid. False when it is only a door for them.</summary>
    /// <param name="open">What it does in the open world, or null when it does nothing there.</param>
    internal bool ComeToGate(RaidGate gate, Action? open)
    {
        if (!Character.IsAlive || _world.Player is not { } player) return false;
        if (_world.Copy != null)
        {
            // With a crystal as the way out, the entrance is a door like any other in there.
            if (gate.Key != _world.Gate?.Key || gate.Whole || gate.Exit != null && open != null) return false;
            LeaveCopy();
            return true;
        }
        // From behind it is the way out for whoever is in there in the open world.
        if (open != null && IsBehind(gate, player.GlobalPosition)) return false;
        AskWhere(gate, null, open);
        return true;
    }

    /// <summary>On the inner side of the entrance. The spot in front of it can lie around a corner, so distances to the two spots don't tell.</summary>
    internal bool IsBehind(RaidGate gate, Vector3 at)
    {
        if (_world.Landing(gate.In) is not var (inside, _) || _world.Landing(gate.Out) is not var (outside, _)) return false;
        if (gate.Door == 0 || ZoneDoorData.Load(gate.Out.Zone).FirstOrDefault(d => d.Id == gate.Door) is not { } def || _world.Places is not { } places)
            return at.DistanceTo(inside) < at.DistanceTo(outside);
        Vector3 door = Doors?.Find(gate.Door) is { } placed ? placed.Rest * placed.Model.Bounds.GetCenter() : places.ToWorld(def.X, def.Y, def.Z);
        if (gate.Step is { } step && _world.Landing(step) is var (before, _)) inside = door + (door - before);
        Vector3 way = (inside - door) with { Y = 0f };
        return way.Dot((at - door) with { Y = 0f }) > 0f;
    }

    /// <summary>
    /// On the way into a whole raid zone, by foot, portal or spell, the player chooses between the open world and a private copy. False when
    /// the zone is none, or when this is already the way back into a copy.
    /// </summary>
    /// <param name="open">Goes on into the open world.</param>
    private bool ComeToRaidZone(string zone, SpellDestination? place, Action open)
    {
        if (ZoneCopy.Is(zone) || RaidGates.ByZone(EqAssetsIndex.CleanKey(zone)) is not { } gate || !Character.IsAlive || _world.Player == null || TravelRequested == null) return false;
        AskWhere(gate, place, () =>
        {
            // The test players whom the spell has taken along have waited for the answer too.
            for (int i = 0; i < _boundAway.Count; i++) if (_boundAway[i].Place == place) _boundAway[i] = _boundAway[i] with { At = RealSeconds };
            open();
        });
        return true;
    }

    /// <summary>Where the window at the entrance leads, and what is carried for it.</summary>
    private (RaidGate Gate, bool Able)? _askedGate;

    private void AskWhere(RaidGate gate, SpellDestination? spot, Action? open)
    {
        Vector3 at = _world.Player!.GlobalPosition;
        _askedGate = (gate, IsAbleToOpen(gate));
        Gate.Ask(gate.Name, open != null ? "Open World" : "Stay", pick => AskForCopy(gate, spot, pick), () => open?.Invoke(),
            () => Character.IsAlive && _world.Player is { } p && p.GlobalPosition.DistanceTo(at) < 12f, LookForCopies);
        LookForCopies();
    }

    private bool IsAbleToOpen(RaidGate gate) => gate.Item == 0 || Escape.DebugEnabled || _questWorld.Has(gate.Item);

    /// <summary>Fills the window at the entrance. On a server it asks again while the window is open, because others come and go.</summary>
    private void LookForCopies()
    {
        if (_askedGate is not var (gate, able)) return;
        if (Online != null) { Online.Tell(Msg.CopyAsk, w => { w.Write(gate.Key); w.Write(able); w.Write((byte)CopyPick.Look); }); return; }
        bool kept = KeptCopy(gate) != null;
        long until = LockedUntil(gate);
        OfferCopies(gate, until > 0 && !kept ? RaidCopies.Wait(gate, until) : "", until > 0 && !kept ? [] : [new(kept ? CopyPick.Own : CopyPick.Party, CopyKind.Alone, kept, 0, gate.Most)]);
    }

    /// <summary>How many more test players may come into this private copy.</summary>
    private int BotRoom => _world.Copy != null && _world.Gate is { } gate ? Math.Max(0, gate.Most - 1 - _bots.Count - OtherPlayers.Count()) : int.MaxValue;
    private string? WhyNoBots(int count) => count > BotRoom ? RaidCopies.NoRoom(_world.Gate!) : null;

    private long LockedUntil(RaidGate gate) => Escape.DebugEnabled ? 0 : RaidCopies.LockedUntil(gate, RaidWaits);

    private void OfferCopies(RaidGate gate, string why, IReadOnlyList<CopyChoice> choices)
    {
        long until = LockedUntil(gate);
        int raid = Parties.InRaid(Character) ? Parties.Raiders.Count() : 1;
        Gate.Offer(why != "" ? why : until > 0 ? $"You are locked to this copy until {RaidCopies.When(until)}." : raid > gate.Most ? $"This raid is for {gate.Most} players. Yours has {raid}." : "", choices);
    }

    /// <summary>Wants to go into a private copy, a new one or one that is there already.</summary>
    /// <param name="spot">Where they want to arrive, or null for the usual place.</param>
    internal void AskForCopy(RaidGate gate, SpellDestination? spot = null, CopyPick pick = CopyPick.Any)
    {
        if (!Character.IsAlive || _asksCopy) return;
        _copySpot = spot;
        if ((WhyNotGo(gate.Zone) ?? TooLowFor(gate.Zone, Character.Level)) is { } closed) { ShowMessage(closed, 4.0); return; }
        bool able = IsAbleToOpen(gate);
        if (Online != null)
        {
            _asksCopy = true;
            Online.Tell(Msg.CopyAsk, w => { w.Write(gate.Key); w.Write(able); w.Write((byte)pick); });
            return;
        }
        string? place = KeptCopy(gate);
        if (place == null)
        {
            string? no = LockedUntil(gate) is > 0 and var until ? RaidCopies.Wait(gate, until) : able ? null : RaidCopies.Lacks(gate);
            if (no != null) { ShowMessage(no, 6.0); Say(ChatKind.System, no); return; }
            RaidPlaces[gate.Key] = place = ZoneCopy.Make(gate);
        }
        GoTo(place, spot ?? gate.In);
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
                else if (ZoneCopy.GateOf(place) is { } gate && Character.IsAlive) GoTo(place, _copySpot ?? gate.In);
                break;
            case Msg.CopyList:
                string key = r.ReadString(), reason = r.ReadString();
                int most = RaidGates.Of(key)?.Most ?? 0;
                var choices = Enumerable.Range(0, r.ReadByte()).Select(_ => new CopyChoice((CopyPick)r.ReadByte(), (CopyKind)r.ReadByte(), r.ReadBoolean(), r.ReadUInt16(), most)).ToList();
                if (Gate.Visible && _askedGate is var (asked, _) && asked.Key == key) OfferCopies(asked, reason, choices);
                break;
            case Msg.CopyGone: EndCopy(r.ReadString(), r.ReadString()); break;
            case Msg.RaidWaits:
                // The two clocks may differ. What counts is how long it still takes.
                long ahead = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - r.ReadInt64();
                var old = RaidWaits;
                RaidWaits = Enumerable.Range(0, r.ReadUInt16()).Select(_ => (r.ReadInt32(), r.ReadInt64())).ToDictionary(w => w.Item1, w => w.Item2 + ahead);
                // On the way into every zone the server repeats what is known already.
                if (_waitsKnown) foreach (var (boss, until) in RaidWaits) if (until > old.GetValueOrDefault(boss) + 60_000) SayLockout(boss, until);
                _waitsKnown = true;
                Lockouts.Know(RaidWaits);
                break;
        }
    }

    /// <summary>A copy has closed. Corpses that lay in it lie in front of the entrance now.</summary>
    /// <param name="why">Shown to somebody who is still in there.</param>
    private void EndCopy(string place, string why = RaidCopies.Gone)
    {
        if (!ZoneCopy.Is(place)) return;
        if (place == _world.Copy) { ShowMessage(why, 5.0); Say(ChatKind.System, why); LeaveCopy(); return; }
        if (ZoneCopy.GateOf(place) is { } left)
        {
            // A zone that this computer has not prepared gives no place to put them. Then they lie where they fell, in the open world.
            var outside = OutsideOf(place);
            int n = 0;
            foreach (var corpse in Graves.All.Where(c => c.Zone == place).ToList())
            {
                corpse.Zone = outside?.Zone ?? left.Zone;
                n++;
                if (outside is not var (_, front, yaw)) { Graves.Move(corpse, corpse.X, corpse.Y, corpse.Z); continue; }
                // Side by side, so that each can be clicked.
                var step = new Vector3(MathF.Cos(yaw), 0f, -MathF.Sin(yaw)) * (n / 2 * (n % 2 == 0 ? -1f : 1f));
                Graves.Move(corpse, front.X + step.X, front.Y, front.Z + step.Z);
            }
            if (n > 0) Say(ChatKind.System, $"{(why == "" ? "" : left.Name + " has closed. ")}{(n == 1 ? "Your corpse lies" : "Your corpses lie")} in {ZoneNames.Of(outside?.Zone ?? left.Zone)}.");
            _gravesChanged |= n > 0;
        }
        CopyClosed?.Invoke(place);
        WorldChanged?.Invoke();
    }

    private void SayLockout(int boss, long until)
    {
        if (RaidGates.With(boss) is { } gate) Say(ChatKind.System, $"{RaidCopies.NameOf(gate, boss)} {(boss == RaidGates.BothDragons ? "have" : "has")} fallen. You are locked to that private copy until {RaidCopies.When(until)}.");
    }

    private void AddLockouts()
    {
        AddWindow(Lockouts);
        Sheet.OpenLockouts += Lockouts.Toggle;
    }

    // ------------------------------------------------------------------------------------------------ in a private world

    /// <summary>The player's own copy that can still be entered, or null.</summary>
    private string? KeptCopy(RaidGate gate) => RaidPlaces.GetValueOrDefault(gate.Key) is { } place && ZoneCopy.GateOf(place) == gate && IsKept(Path.Combine(WorldSave.DirectoryPath, place + ".json"), LockedUntil(gate) > 0) ? place : null;

    /// <summary>A copy is a saved zone. Its file is written for as long as somebody is in it, and says how long somebody is locked to it.</summary>
    private static List<string> KeptCopies()
        => !Directory.Exists(WorldSave.DirectoryPath) ? [] : Directory.GetFiles(WorldSave.DirectoryPath, "*~*.json").Where(f => IsKept(f, true)).Select(f => Path.GetFileNameWithoutExtension(f)!).ToList();

    private static bool IsKept(string file, bool locked)
    {
        if (!File.Exists(file)) return false;
        if ((DateTime.UtcNow - File.GetLastWriteTimeUtc(file)).TotalSeconds < RaidCopies.KeptSeconds) return true;
        if (!locked) return false;
        try
        {
            using var save = System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(file));
            return save.RootElement.TryGetProperty(nameof(WorldSave.KeptUntilMs), out var until) && until.GetInt64() > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or IOException or UnauthorizedAccessException) { return false; }
    }

    private bool _levelSeen;
    /// <summary>Checks start in any zone with a new character, so only the one that looks at this rule has it.</summary>
    internal static bool SendsOutForTest;
    private double _sentOut;

    /// <summary>Whoever is in one of the older planes since before it asked for a level finds themselves outside of it.</summary>
    private void SendOutTooLow()
    {
        if (_levelSeen || Entering || IsServer || !Character.IsAlive || _world.Player == null || TravelRequested == null || RealSeconds < _sentOut) return;
        string zone = EqAssetsIndex.CleanKey(_world.ZoneCode);
        if (Escape.DebugEnabled || StaffRank != Net.StaffRank.None || UserFolder.Test != null && !SendsOutForTest || PlaneAccess.TooLow(zone, Character.Level) is not { } why || RaidGates.ByZone(zone) is not { } gate) { _levelSeen = true; return; }
        if (_sentOut == 0)
        {
            ShowMessage(why, 6.0);
            Say(ChatKind.System, why);
        }
        // The app takes no journey while it is still busy with the last one, so this asks again.
        _sentOut = RealSeconds + 2;
        GoTo(gate.Out.Zone, gate.Out);
    }

    private void TickCopies(float dt)
    {
        SendOutTooLow();
        SendOutOfSunsetHome();
        if (_copiesSwept || Entering) return;
        _copiesSwept = true;
        PlaceExit();
        ResumeFight();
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
    private void NoteWait(int boss)
    {
        NotePassed(boss);
        if (Online != null || _world.Gate is not { } gate || !gate.Bosses.Contains(boss)) return;
        Fallen.Add(boss);
        // The server keeps the lockouts itself.
        if (IsServer) return;
        SayLockout(boss, _keptUntil = RaidWaits[boss] = RaidCopies.Until(RaidCopies.WaitHours));
        RaidPlaces[gate.Key] = _world.Copy!;
        Lockouts.Know(RaidWaits);
        WorldChanged?.Invoke();
    }
}
