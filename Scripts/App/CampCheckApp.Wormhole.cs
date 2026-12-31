using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Teleports without a loading screen. While the spell is cast, the destination loads next to the zone the player is in, in a
// 3D world of its own, and the wormhole shows it. When the player goes through, that world becomes the one on screen.
// Without a listener for its events the game teleports as before. See docs/reference/wormhole.md.
public abstract partial class CampCheckApp
{
    /// <summary>A destination that was not used stays ready this long, for the next try.</summary>
    private const double KeptSeconds = 45;
    private const float OpensAtOnce = .55f, OpensHere = .3f;

    /// <summary>A zone that loads out of sight.</summary>
    private sealed class Destination(string key, string zone, string who, SubViewport holder)
    {
        internal readonly string Key = key, Zone = zone, Who = who;
        internal readonly SubViewport Holder = holder;
        internal WorldSession? World;
        /// <summary>The camera behind the character who lands there.</summary>
        internal Transform3D Look;
        internal Task Work = Task.CompletedTask;
        internal bool Shown, Whole, Dropped, Used;
        /// <summary>Loaded because the player is close to a way there, and not for a wormhole.</summary>
        internal bool Ahead;
        /// <summary>Creatures and windows have been made too, out of files that looked like this.</summary>
        internal bool Filled;
        internal string? Stamp;
        /// <summary>Somebody waits for it now, so it no longer spares the frames.</summary>
        internal volatile bool Hurry;
        internal bool IsHurried() => Hurry;
        internal string? Problem;
        internal double KeptUntil = double.MaxValue;
    }

    private Destination? _destination;
    internal ZoneSky? SkyThereForTest => _destination?.World?.Sky;
    private Wormhole? _wormhole;
    private bool _passing, _jumping;
    /// <summary>The player has left the zone that is still on screen, so nothing happens there any more.</summary>
    private bool _still;

    /// <summary>Set by the checks, which otherwise teleport without a wormhole.</summary>
    internal static bool WormholeInChecks;
    internal Wormhole? Hole => _wormhole;
    internal bool Passing => _passing || _jumping;
    internal bool DestinationReady => _destination?.Whole == true;
    internal bool HasDestination => _destination != null;
    /// <summary>The time of each step, for the checks.</summary>
    internal List<string> PortTimes { get; } = new();
    internal string LastStep { get; private set; } = "";

    internal void TakePortForTest(Port port) => _ = PassAsync(_session!, port, false);

    private static double Clock => Time.GetTicksMsec() / 1000.0;

    private void WireWormhole(WorldSession world)
    {
        if (_opts!.SelfTest && !WormholeInChecks) return;
        // The first one must not wait for its rays.
        _ = WormholePaths.Prepare();
        var game = world.Gameplay!;
        game.PortOpened += port => { if (world == _session && !Passing) OpenWormhole(world, port, false); };
        game.PortClosed += () => { if (world == _session && !Passing) CloseWormhole(); };
        game.PortTaken += port => _ = PassAsync(world, port, false);
        game.JumpTaken += (at, yaw, go) => _ = JumpAsync(world, at, yaw, go);
    }

    /// <param name="middle">To the middle of the zone, for the teleport of the debug window.</param>
    private void OpenWormhole(WorldSession world, Port port, bool middle)
    {
        if (world.Player == null || _changingZone) return;
        CloseWormhole();
        LastStep = "opening";
        Pace.Step("wormhole", () => AddChild(_wormhole = new Wormhole(world, port.Seconds > 0f ? port.Seconds : OpensAtOnce)));
        if (ZoneCopy.KeyOf(world.Place) == port.Zone)
        {
            if (world.Gameplay!.LandingHere(port.Place) is { } spot) ShowHere(world, _wormhole, spot.At, spot.Yaw);
            return;
        }
        Pace.Opening = true;
        Load(world, port, middle);
        ShowDestination();
    }

    private void CloseWormhole()
    {
        _wormhole?.Close();
        _wormhole = null;
        Pace.Opening = false;
        if (_destination is { } ready) ready.KeptUntil = Clock + KeptSeconds;
    }

    /// <summary>Brings the wormhole in line with what has been loaded.</summary>
    private void ShowDestination()
    {
        if (_wormhole is not { } hole || _destination is not { Shown: true, World: { } world } far) return;
        LastStep = "pictures";
        hole.Show(world.WorldRoot.GetWorld3D(), far.Look, world.CameraRig.Camera.Far, world.CameraRig.Camera.CullMask);
        hole.Loaded = far.Whole ? 1f : .45f;
    }

    // ------------------------------------------------------------------------------------------------ loading

    private static string WhoIs(WorldSession world) => $"{world.Draft!.Race}|{world.Draft.Gender}|{world.Draft.FaceIndex}|{world.Draft.Class}";

    private void Load(WorldSession from, Port port, bool middle, bool ahead = false)
    {
        string who = WhoIs(from), key = $"{port.Zone}|{port.Place}|{middle}|{who}";
        if (_destination is { Dropped: false, Problem: null } ready && (ready.Stamp == null || ready.Stamp == StampOf(ready.Zone)))
        {
            // The whole zone is good for any spot in it.
            if (ready.Key != key && ready.Whole && ready.Zone == port.Zone && ready.Who == who && port.Place is { } other && ready.World!.Landing(other) is var (at, yaw))
            {
                ready.World.ExpectAt(at, yaw);
                ready.Look = ViewBehind(ready.World, at, yaw);
                (ready.KeptUntil, ready.Ahead) = (double.MaxValue, ahead);
                return;
            }
            if (ready.Key == key) { (ready.KeptUntil, ready.Ahead) = (double.MaxValue, ahead); return; }
        }
        DropDestination();
        var holder = new SubViewport { Name = "Destination", OwnWorld3D = true, Size = Vector2I.One * 2, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, HandleInputLocally = false, GuiDisableInput = true };
        AddChild(holder);
        var next = _destination = new Destination(key, port.Zone, who, holder) { Ahead = ahead };
        next.Work = LoadAsync(next, from, port, middle);
    }

    private async Task LoadAsync(Destination next, WorldSession from, Port port, bool middle)
    {
        try
        {
            var clock = Stopwatch.StartNew();
            var (opts, draft) = (_opts!, from.Draft!.Clone());
            string assets = from.AssetsRoot, cache = from.CacheRoot, code = ZoneCopy.CodeOf(port.Zone);
            CharacterSave gear = null!;
            Pace.Step("gear", () => gear = Worn(from).Copy());
            if (!await EngineWork.Run(() => CacheLayout.IsCacheCurrent(cache, code)))
            {
                if (!EqAssetsIndex.Load(assets).Zones.TryGetValue(code, out var zone)) throw new InvalidOperationException($"The zone {port.Zone} is not in the local EverQuest files.");
                await PrepareAsync(assets, cache, zone, ahead: next.Ahead);
                if (!CacheLayout.IsCacheCurrent(cache, code)) throw new InvalidOperationException($"Could not prepare {zone.Name}. See the game log for details.");
            }
            if (next.Dropped || _ending) return;
            var world = await EngineWork.Run(() => Pace.Gently(() => WorldSession.MakeArrival(this, opts, port.Zone, draft, port.Place, port.Place == null && !middle, gear), () => next.Hurry));
            next.World = world;
            // Not a lambda. One would share its variables with those above, and the new zone would keep the one that was left in memory, and that the one before.
            world.Hurry = next.IsHurried;
            if (next.Dropped || _ending) return;
            // In crowded zones the creatures take longer than everything else.
            if (AheadStage >= 3) world.WarmUp();
            var player = world.Player!;
            var spot = player.Position;
            world.Sky.Aside = true;
            if (from.Gameplay is { } there) world.SeeAs(there.Character, there.Settings);
            var rig = from.CameraRig;
            world.Sun.ShadowEnabled = from.Sun.ShadowEnabled;
            world.CameraRig.Camera.Far = rig.Camera.Far;
            world.CameraRig.Camera.CullMask = rig.Camera.CullMask;
            if (from.Player != null) player.TurnRadius = from.Player.TurnRadius;
            // They are not there yet.
            player.Visible = false;
            LastStep = "surroundings";
            Pace.Step("surroundings", () => next.Holder.AddChild(world.WorldRoot));
            world.CameraRig.Match(rig);
            // Collision answers after a physics step. The camera needs it to stay out of the walls.
            for (int i = 0; i < 3; i++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            Pace.Mark("collision ready");
            player.TeleportTo(spot);
            player.SetPhysicsProcess(false);
            for (int i = 0; i < 2; i++) await Frame();
            if (next.Dropped || _ending) return;
            next.Look = world.CameraRig.Camera.GlobalTransform;
            world.Mist?.Match(world.Sky.Look);
            next.Shown = true;
            PortTimed($"{port.Zone}, surroundings", clock);
            ShowDestination();
            LastStep = "whole";
            await world.CompleteAsync();
            LastStep = "whole added";
            world.Mist?.QueueFree();
            await Frame();
            if (next.Dropped || _ending) return;
            if (next.Ahead)
            {
                await world.DrawAheadAsync(next.Holder, from.Sky.IsOpen, () => next.Hurry || next.Dropped || _ending);
                if (next.Dropped || _ending) return;
            }
            next.Whole = true;
            PortTimed($"{port.Zone}, whole zone", clock);
            ShowDestination();
            if (AheadStage < 3) return;
            next.Stamp = StampOf(next.Zone);
            await world.FillAheadAsync(this, opts, gear);
            next.Filled = true;
            PortTimed($"{port.Zone}, creatures and windows made", clock);
        }
        catch (Exception ex)
        {
            next.Problem = ex.Message;
            GD.PushWarning($"EverQuest: {port.Zone} could not be loaded out of sight: {ex}");
        }
        finally { if (next.Dropped) Discard(next); }
    }

    private void PortTimed(string step, Stopwatch clock)
    {
        PortTimes.Add($"{step}: {clock.ElapsedMilliseconds} ms");
        GD.Print($"EverQuest: {(_destination is { Ahead: true } ? "ahead" : "wormhole")}, {PortTimes[^1]}");
    }

    /// <summary>The character as they are now.</summary>
    private CharacterSave Worn(WorldSession world)
    {
        var save = _save ?? new CharacterSave();
        if (world.Gameplay != null) save.Capture(world);
        return save;
    }

    private void DropDestination()
    {
        if (_destination is not { } gone) return;
        _destination = null;
        gone.Dropped = true;
        gone.World?.StopWarming();
        if (gone.Work.IsCompleted) Discard(gone);
    }

    private static void Discard(Destination gone)
    {
        if (gone.Used || !IsInstanceValid(gone.Holder)) return;
        if (gone.World is { } world) _ = world.DismantleAsync(gone.Holder);
        else gone.Holder.QueueFree();
    }

    private void ForgetOldDestination()
    {
        if (_destination is { } waiting && !Passing && _wormhole == null && (Clock > waiting.KeptUntil || _session == null)) DropDestination();
    }

    // ------------------------------------------------------------------------------------------------ going through

    /// <summary>Takes the player to another zone through the wormhole, which opens now unless a spell has opened it before.</summary>
    private async Task PassAsync(WorldSession old, Port port, bool middle)
    {
        if (_changingZone || Passing || old != _session || old.Gameplay is not { } before || old.Player is not { } body) return;
        _passing = true;
        bool left = false;
        Wormhole? hole = null;
        try
        {
            while (Entering) await Frame();
            if (_wormhole == null || _destination == null) OpenWormhole(old, port, middle);
            else Load(old, port, middle);
            if (_wormhole == null || _destination == null) return;
            hole = _wormhole;
            var far = _destination;
            // The first visit to a zone can take a minute. That needs a loading screen.
            if (!far.Shown && far.Problem == null && !CacheLayout.IsCacheCurrent(old.CacheRoot, ZoneCopy.CodeOf(port.Zone)))
            {
                _passing = false;
                await ChangeZoneAsync(port.Zone, ZoneNames.Of(port.Zone), arrival: port.Place, toHome: port.Place == null && !middle);
                return;
            }
            if (far.Problem != null)
            {
                CloseWormhole();
                before.ShowMessage(far.Problem, 5.0);
                return;
            }
            _changingZone = true;
            // In the tunnel a slower picture is hardly seen, but every second of waiting is.
            Pace.Waiting = true;
            var clock = Stopwatch.StartNew();
            if (_online != null) _online.Till = null;
            var snapshot = Worn(old);
            SaveSoon();
            var stay = StayOf(old);
            bool debug = before.Escape.DebugEnabled, protectPlayer = before.Character.DebugUnkillable, protectSpawns = before.DebugTools?.ProtectSpawns == true;
            var entered = new TaskCompletionSource();
            WorldEntrance? entrance = null;
            var filling = FillAsync();
            // From here on nothing can happen to them.
            _still = true;
            before.Entering = true;
            body.InputEnabled = false;
            old.CameraRig.ReleaseDrag();
            var panels = new WorldEntrance(old);
            panels.AddAll();
            before.Actors.ShowNames = false;
            double fade = 0;
            while (hole.Age < OpensAtOnce) await Fade();
            var inside = hole.GoIn();
            while (!inside.IsCompleted) await Fade();
            // The rest is not far behind, and is easier to add while nobody stands there.
            while (!far.Whole && far.Problem == null) await Frame();
            // The pictures of it must be finished before the zone moves out of the world they are taken in.
            while (!hole.Current && far.Problem == null) await Frame();
            await Frame();
            await Frame();
            PortTimed("inside", clock);
            if (filling.IsFaulted) await filling;
            if (far.Problem != null) throw new InvalidOperationException(far.Problem);
            var world = far.World!;
            left = true;
            far.Used = true;
            _destination = null;
            LastStep = "leaving";
            var leaving = old.LeaveBehindAsync();
            await Frame();
            far.Holder.RemoveChild(world.WorldRoot);
            world.Parked = false;
            world.Sky.Aside = false;
            world.SeeAs(before.Character, before.Settings);
            far.Holder.QueueFree();
            var player = world.Player!;
            player.Visible = true;
            hole.Arrive(world.CameraRig.Camera);
            await Frame();
            PortTimed("zones changed", clock);
            entered.SetResult();
            while (!filling.IsCompleted) { entrance?.Step((float)GetProcessDeltaTime()); await Frame(); }
            await filling;
            PortTimed($"creatures and panels, longest part {world.LongestPartMs:0} ms", clock);
            Pace.Waiting = false;
            player.SetPhysicsProcess(true);
            var way = hole.GoOut();
            for (double t = 0; !way.IsCompleted || !entrance!.Settled || t < 1; await Frame())
            {
                double step = Math.Min(GetProcessDeltaTime(), 1.0 / 30.0);
                t += step;
                entrance!.Step((float)step);
                entrance.Panels(Mathf.SmoothStep(.6f, 1.5f, (float)t));
                if (t < 1 || !world.Gameplay!.Entering) continue;
                world.Gameplay.Entering = false;
                world.Gameplay.Actors.ShowNames = !world.Gameplay.Escape.Visible;
            }
            entrance.Panels(1f);
            _wormhole = null;
            string? refused = await JoinAsync(canReturn: true);
            if (refused == null && _lost == null) SaveSoon();
            PortTimed("arrived", clock);
            await leaving;
            if (refused != null) await ReturnAsync(new Leaving(world.Draft, snapshot, before, debug, protectPlayer, protectSpawns, false), stay, refused);

            // Creatures and windows are made while the player is still on the way.
            async Task FillAsync()
            {
                while (!far.Whole) { if (far.Problem != null) return; await Frame(); }
                var world = far.World!;
                var fades = entrance = new WorldEntrance(world);
                int added = 0;
                await world.PopulateAsync(this, _opts!, false, null, new Arrival(fades.AddCreature, () =>
                {
                    fades.AddPanels();
                    world.Gameplay!.Actors.ShowNames = false;
                    hole.Ready = MathF.Min(1f, ++added / 45f);
                }, () => ArriveParts(world, before, snapshot, port.Place, fades, debug, protectPlayer, protectSpawns), snapshot, entered.Task));
            }

            async Task Fade()
            {
                fade += Math.Min(GetProcessDeltaTime(), 1.0 / 30.0);
                panels.Panels(1f - Mathf.Clamp((float)fade / .4f, 0f, 1f));
                await Frame();
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr("EverQuest: the way through the wormhole failed: " + ex);
            hole?.Close();
            if (!left)
            {
                // Still in the old zone. The usual way shows what is wrong.
                _wormhole = null;
                DropDestination();
                (_passing, _changingZone, _still) = (false, false, false);
                if (_online != null) _online.Till = before.Till;
                await ChangeZoneAsync(port.Zone, ZoneNames.Of(port.Zone), arrival: port.Place, toHome: port.Place == null && !middle);
                return;
            }
            hole?.QueueFree();
            _wormhole = null;
            if (_loading == null) AddChild(_loading = new LoadingScreen("TRAVELLING"));
            _loading.ShowError("Could not travel to the other zone.", ex.Message);
        }
        finally
        {
            Pace.Waiting = Pace.Opening = false;
            (_passing, _changingZone, _still) = (false, false, false);
        }
    }

    private IEnumerable<string> ArriveParts(WorldSession world, GameplaySession before, CharacterSave snapshot, SpellDestination? place, WorldEntrance? entrance, bool debug, bool protectPlayer, bool protectSpawns, Action? done = null)
    {
        var game = world.Gameplay!;
        foreach (string part in snapshot.RestoreParts(world, travel: true)) yield return part;
        if (place != null && !game.Arrive(place)) GD.Print($"EverQuest: no map to place the arrival in {world.ZoneCode}; using the zone's middle.");
        game.Expect(before.FellowsTo(place));
        yield return "place";
        if (_save != null)
        {
            if (_online != null) game.GoOnline(_online);
            game.BindChat(_save.Id);
            yield return "chat history";
            game.RestoreWorld(WorldSave.DirectoryPath, _save.Id);
            yield return "creatures as they were";
        }
        if (debug) game.DebugTools!.SetProtection(protectPlayer, protectSpawns);
        foreach (var living in world.Living.OfType<Node3D>())
            if (living != game.Actors) entrance?.AddCreature(living);
        _session = world;
        _still = false;
        WireGameplay();
        done?.Invoke();
    }

    // ------------------------------------------------------------------------------------------------ inside one zone

    private static Transform3D ViewBehind(WorldSession world, Vector3 at, float yaw)
    {
        var rig = world.CameraRig;
        var basis = new Basis(Vector3.Up, yaw - Mathf.Pi) * new Basis(Vector3.Right, -rig.Elevation);
        Vector3 pivot = at + Vector3.Up * rig.PivotHeight, back = basis.Z;
        var query = PhysicsRayQueryParameters3D.Create(pivot, pivot + back * rig.Distance, 1 | ZoneDoors.SolidLayer);
        if (world.Player != null) query.Exclude = [world.Player.GetRid()];
        var hit = world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(query);
        float room = hit.Count == 0 ? rig.Distance : MathF.Max(0f, pivot.DistanceTo((Vector3)hit["position"]) - .35f);
        return new Transform3D(basis, pivot + back * room);
    }

    private static void ShowHere(WorldSession world, Wormhole hole, Vector3 at, float yaw)
    {
        hole.Show(world.WorldRoot.GetWorld3D(), ViewBehind(world, at, yaw), world.CameraRig.Camera.Far, world.CameraRig.Camera.CullMask);
        hole.Loaded = 1f;
    }

    /// <summary>The short way: nothing has to load, and the game goes on around the player.</summary>
    private async Task JumpAsync(WorldSession world, Vector3 at, float yaw, Action go)
    {
        if (Passing || _changingZone || Entering || world != _session || world.Player is not { } player) { go(); return; }
        _jumping = true;
        var game = world.Gameplay!;
        Wormhole? hole = null;
        bool gone = false;
        try
        {
            if (_wormhole == null) AddChild(_wormhole = new Wormhole(world, OpensHere));
            hole = _wormhole;
            ShowHere(world, hole, at, yaw);
            game.Entering = true;
            world.CameraRig.ReleaseDrag();
            while (hole.Age < OpensHere) await Frame();
            var inside = hole.GoIn(1.7f);
            while (!inside.IsCompleted && Alive()) await Frame();
            if (!Alive()) return;
            gone = true;
            go();
            world.CameraRig.Snap();
            hole.Arrive(world.CameraRig.Camera);
            await Frame();
            await hole.GoOut(1.7f);
        }
        catch (Exception ex)
        {
            GD.PrintErr("EverQuest: the way through the wormhole failed: " + ex);
            if (!gone && Alive()) go();
        }
        finally
        {
            hole?.Close();
            if (gone && IsInstanceValid(hole)) hole!.Leave();
            if (_wormhole == hole) _wormhole = null;
            if (world.Gameplay == game) game.Entering = false;
            _jumping = false;
        }

        bool Alive() => world == _session && world.Gameplay == game && game.Character.IsAlive;
    }
}
