using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Whoever comes close to a way into another zone has that zone loaded out of sight, in the same way as behind a wormhole, with its
// creatures and windows. Crossing then only swaps the two. docs/reference/zone-lines.md.
public abstract partial class CampCheckApp
{
    /// <summary>Loading takes four to seven seconds, so it begins this long before the player can be there, within these distances.</summary>
    private const float SecondsBefore = 10f, NearestMeters = 30f, FurthestMeters = 100f;
    /// <summary>What was loaded is kept until the player has been so many times further away for a while, or at once from the second on.</summary>
    private const float LeftTimes = 1.5f, FarTimes = 3f;
    private const double AwaySeconds = 10, LookSeconds = .25;
    /// <summary>Another zone takes over when it is this much closer.</summary>
    private const float CloserMeters = 6f;
    /// <summary>Who has just arrived stands beside the way back. It only counts once they come this much closer to it again.</summary>
    private const float TurnsBackMeters = 2f;

    /// <summary>Set by the checks, which otherwise load nothing ahead.</summary>
    internal static bool AheadInChecks;
    /// <summary>How much is loaded ahead: 0 nothing, 1 only files, 2 the zone, 3 creatures and windows too. For measuring.</summary>
    internal static int AheadStage = 3;
    internal string? AheadForTest => _destination is { Ahead: true } far ? $"{far.Zone} {(far.Filled ? "filled" : far.Whole ? "whole" : far.Shown ? "shown" : "begun")}{(far.Problem == null ? "" : " " + far.Problem)}" : null;
    internal bool AheadReady => _destination is { Ahead: true, Problem: null } far && (AheadStage < 3 ? far.Whole : far.Filled);
    /// <summary>The last crossing: how long the picture stood still, and the time until the player could move.</summary>
    internal string CrossedForTest { get; private set; } = "";

    private double _aheadLook, _awaySince = double.MaxValue;
    private string _cameFrom = "";
    private float _wentAway;
    private string? _notAhead;
    private static bool _knowsSaves;

    /// <summary>How far before a way into another zone loading begins for somebody who runs this fast.</summary>
    internal static float AheadMeters(float speed) => Math.Clamp(speed * SecondsBefore, NearestMeters, FurthestMeters);

    /// <summary>For measuring: how long the next few pictures take to draw.</summary>
    private static void MarkDraws(int left)
    {
        RenderingServer.FramePreDraw += Before;
        RenderingServer.FramePostDraw += After;
        static void Before() => Pace.Mark("drawing");
        void After()
        {
            Pace.Mark("drawn");
            if (--left > 0) return;
            RenderingServer.FramePreDraw -= Before;
            RenderingServer.FramePostDraw -= After;
        }
    }

    private void LookAhead()
    {
        if (_opts!.SelfTest && !AheadInChecks) return;
        // .NET takes a tenth of a second to get to know what a character is made of.
        if (!_knowsSaves) { _knowsSaves = true; _ = EngineWork.RunQuietly(() => new CharacterSave().Copy()); }
        if (AheadStage == 0 || Clock < _aheadLook) return;
        _aheadLook = Clock + LookSeconds;
        if (_session is not { Gameplay: { } game } world || _changingZone || Passing || Entering || _ending || _wormhole != null || _reconnect != null || _lost != null) return;
        var ready = _destination is { Ahead: true } ahead ? ahead : null;
        float near = AheadMeters(world.Player?.MoveSpeedMetersPerSecond ?? 0f);
        var way = game.WayNear(near);
        string? zone = way is { } w ? EqAssetsIndex.CleanKey(w.Place.Zone) : null;
        float meters = way?.Meters ?? float.MaxValue;
        if (zone != _cameFrom) _wentAway = near + TurnsBackMeters;
        else if (ready?.Zone != zone)
        {
            _wentAway = MathF.Max(_wentAway, meters);
            if (meters > _wentAway - TurnsBackMeters) (way, zone, meters) = (null, null, float.MaxValue);
        }
        if (ready != null)
        {
            float still = game.WayNear(near * FarTimes, ready.Zone)?.Meters ?? float.MaxValue;
            if (still < near * LeftTimes) _awaySince = double.MaxValue;
            else if (_awaySince == double.MaxValue) _awaySince = Clock;
            // Windows that have been moved and settings that have changed since then would come back as they were.
            bool stale = ready.Stamp != null && ready.Stamp != StampOf(ready.Zone) || ready.Who != WhoIs(world);
            bool other = zone != null && zone != ready.Zone && meters + CloserMeters < still;
            if (!stale && !other && still < near * FarTimes && Clock - _awaySince < AwaySeconds) return;
            DropDestination();
        }
        if (zone == null || zone == _notAhead) return;
        _awaySince = double.MaxValue;
        BeginAhead(world, way!.Value.Place with { Zone = zone });
    }

    private void BeginAhead(WorldSession from, SpellDestination place)
    {
        if (!CacheLayout.IsCacheCurrent(from.CacheRoot, place.Zone))
        {
            if (!EqAssetsIndex.Load(from.AssetsRoot).Zones.ContainsKey(place.Zone)) { _notAhead = place.Zone; return; }
            if (AheadStage < 2) { _ = PrepareAheadAsync(from, place.Zone); return; }
        }
        if (AheadStage < 2) return;
        GD.Print($"EverQuest: loading {place.Zone} ahead");
        Load(from, new Port(place.Zone, place, 0f), false, ahead: true);
    }

    /// <summary>What the player's files say that creatures and windows are made of.</summary>
    private static string StampOf(string zone)
    {
        var files = new List<string> { GameSettings.ConfigPath, FloatingPanel.FileName, UiLooks.EditorFile, UiLooks.FrameFile };
        files.AddRange(new[] { ".json", ".json.bak" }.Select(end => Path.Combine(WorldSave.DirectoryPath, zone + end)));
        return string.Join('|', files.Select(f => File.Exists(f) ? File.GetLastWriteTimeUtc(f).Ticks : 0));
    }

    /// <summary>Whether the zone behind this way is loaded or being loaded, for the character as they are.</summary>
    private Destination? AheadFor(WorldSession old, string to, SpellDestination? place)
        => place != null && _destination is { Ahead: true, Dropped: false, Problem: null } far && far.Zone == EqAssetsIndex.CleanKey(to) && far.Who == WhoIs(old)
            && (far.Stamp == null || far.Stamp == StampOf(far.Zone)) && CacheLayout.IsCacheCurrent(old.CacheRoot, far.Zone) ? far : null;

    /// <summary>Over the line into the zone that was loaded ahead. What is still missing loads behind the loading screen.</summary>
    private async Task StepOverAsync(WorldSession old, Destination far, string name, SpellDestination place)
    {
        if (_changingZone || old.Gameplay is not { } before || old.Player is not { } body) return;
        _changingZone = true;
        var clock = Stopwatch.StartNew();
        bool left = false;
        Leaving? with = null;
        Stay? stay = null;
        try
        {
            far.Hurry = true;
            if (_online != null) _online.Till = null;
            // Nothing happens to the player from here on.
            _still = true;
            body.SetPhysicsProcess(false);
            old.CameraRig.ReleaseDrag();
            bool waits = !far.Filled;
            if (waits)
            {
                AddChild(_loading = new LoadingScreen($"TRAVELLING TO {name}"));
                _loading.SetStatus($"Travelling to {name}...", .1);
            }
            // A step of the old zone may have called this, and still needs what is about to go.
            await Frame();
            if (!SaveNow())
            {
                Stop();
                before.ShowMessage("Your character could not be saved, so you stay here.");
                return;
            }
            var snapshot = _save;
            if (snapshot == null) (snapshot = new CharacterSave()).Capture(old);
            bool debug = before.Escape.DebugEnabled;
            with = new Leaving(old.Draft, snapshot, before, debug, before.Character.DebugUnkillable, before.DebugTools?.ProtectSpawns == true, true);
            stay = StayOf(old);
            if (waits)
            {
                _online?.StepOut();
                while (!far.Work.IsCompleted) { _loading!.SetStatus($"Travelling to {name}...", far.Whole ? .7 : far.Shown ? .45 : .2); await Frame(); }
                if (far.Problem != null || far.World is not { IsSet: false })
                {
                    // The usual way shows what is wrong.
                    Stop();
                    await ChangeZoneAsync(far.Zone, name, arrival: place);
                    return;
                }
            }
            GD.Print($"EverQuest: zone travel -> {far.Zone}, loaded ahead");
            var world = far.World!;
            left = far.Used = true;
            _destination = null;
            double freed = 0;
            bool runs = !waits && body.Autorun;
            var rig = old.CameraRig;
            var leaving = old.LeaveBehindAsync(later: true);
            freed = clock.Elapsed.TotalMilliseconds;
            far.Holder.RemoveChild(world.WorldRoot);
            world.Hurry = null;
            world.Parked = false;
            world.Sky.Aside = false;
            world.Sky.Follow(old.Sky);
            world.SeeAs(before.Character, before.Settings);
            far.Holder.QueueFree();
            var player = world.Player!;
            player.Visible = true;
            world.CameraRig.Match(rig);
            if (place.Deck == null && world.Landing(place) is var (at, yaw)) world.ExpectAt(at, yaw);
            world.CameraRig.Camera.MakeCurrent();
            double swapped = clock.Elapsed.TotalMilliseconds;
            // Until all of it is there, the screen shows the last picture of the old zone.
            await world.PopulateAsync(this, _opts!, false, null, new Arrival(_ => { }, () => { },
                () => ArriveParts(world, before, snapshot, place, null, debug, with.ProtectPlayer, with.ProtectSpawns, () =>
                {
                    world.Gameplay!.Combat.SingOn(before.Combat);
                    world.Gameplay.Entering = false;
                    player.SetPhysicsProcess(true);
                    player.Autorun = runs;
                    if (Pace.Report) MarkDraws(6);
                    CrossedForTest = $"{far.Zone}: {(waits ? "waited" : "at once")}, left {freed:0} ms, swapped {swapped:0} ms, filled {clock.Elapsed.TotalMilliseconds:0} ms, {world.Gameplay.Actors.Following} creatures and {world.Gameplay.WindowsWaiting} windows follow";
                }), snapshot, null, AtOnce: true));
            _loading?.QueueFree();
            _loading = null;
            (_cameFrom, _wentAway) = (EqAssetsIndex.CleanKey(old.ZoneCode), 0f);
            GD.Print("EverQuest: crossed into " + CrossedForTest);
            string? refused = await JoinAsync(canReturn: true);
            if (refused == null && _lost == null) Pace.Step("save", SaveSoon);
            await leaving;
            if (refused != null) await ReturnAsync(with, stay, refused);
            ShortPauses.SweepSoon();
        }
        catch (Exception ex)
        {
            GD.PrintErr("EverQuest: crossing into a zone that was loaded ahead failed: " + ex);
            if (left) await ReturnAsync(with!, stay!, $"{name} could not be loaded. {ex.Message}");
            else
            {
                Stop();
                DropDestination();
                await ChangeZoneAsync(far.Zone, name, arrival: place);
            }
        }
        finally { (_still, _changingZone) = (false, false); }

        // Back to how it was, in the old zone.
        void Stop()
        {
            _loading?.QueueFree();
            _loading = null;
            body.SetPhysicsProcess(true);
            if (_online != null) _online.Till = before.Till;
            (_still, _changingZone) = (false, false);
        }
    }
}
