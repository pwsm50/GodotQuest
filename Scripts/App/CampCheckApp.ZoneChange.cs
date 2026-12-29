using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// The way to another zone behind a loading screen: zone lines, ships, clicked doors, deaths and private copies, and teleports to a zone that
// has never been visited. The screen comes first, then everything that takes time. docs/reference/zone-lines.md.
public abstract partial class CampCheckApp
{
    /// <summary>The part of the bar that stands for preparing a zone, and the seconds in which about two thirds of that part fill.</summary>
    private const double PreparingPart = .6, PreparingPace = 12;

    /// <summary>What the player takes from one zone to the next.</summary>
    private sealed record Leaving(CharacterDraft? Draft, CharacterSave? Snapshot, GameplaySession? Left, bool Debug, bool ProtectPlayer, bool ProtectSpawns, bool SingsOn);

    /// <summary>Where the player goes back to when the way ahead is closed: the last firm ground they stood on, or beside their ship.</summary>
    private sealed record Stay(string Place, string Name, Vector3 At, float Yaw, Aboard? Deck);

    private static Stay StayOf(WorldSession world)
        => new(world.Place, world.Meta.ZoneName, world.Player?.LastSafePosition ?? Vector3.Zero, world.Player?.FacingYaw ?? 0f, world.Gameplay?.Ferries?.Carrier is { Small: null } ? world.Gameplay.AboardNow : null);

    /// <summary>Set by the checks: preparing this zone fails, or takes this many seconds longer.</summary>
    internal static string? UnpreparedForTest;
    internal static double SlowForTest;
    internal LoadingScreen? LoadingForTest => _loading;
    internal bool ChangingForTest => _changingZone;
    /// <summary>A character as from the menu, kept in the folder of the checks.</summary>
    internal void KeepForTest() => (_save = new CharacterSave()).Capture(_session!);

    private async Task ChangeZoneAsync(string to, string name, CharacterDraft? next = null, SpellDestination? arrival = null, bool toHome = false, bool again = false)
    {
        if (_changingZone || _session == null || _opts == null) return;
        _changingZone = true;
        // The camera is still swinging around the character in this zone.
        while (Entering) await Frame();
        CloseWormhole();
        DropDestination();
        if (_session is not { } old) { _changingZone = false; return; }
        string code = EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(to));
        bool ready = CacheLayout.IsCacheCurrent(old.CacheRoot, code);
        // What the server still sends to this zone would come after the save. It sends it again in the next one.
        if (_online != null) _online.Till = null;
        _loading = new LoadingScreen(again ? "CONNECTED AGAIN" : $"TRAVELLING TO {name}");
        _loading.SetStatus(ready ? $"Travelling to {name}..." : Preparing(name), .02);
        AddChild(_loading);
        // Nothing happens to the player from here on.
        _still = true;
        old.Player?.SetPhysicsProcess(false);
        old.CameraRig.ReleaseDrag();
        // The screen is seen before the slow work begins.
        await Frame();
        EqZoneRef? zone = null;
        string? stays = ready || EqAssetsIndex.Load(old.AssetsRoot).Zones.TryGetValue(code, out zone) ? null : $"The zone {code} is not in the local EverQuest files.";
        if (stays == null && !SaveNow()) stays = "Your character could not be saved, so you stay here.";
        if (stays != null)
        {
            _loading.QueueFree();
            _loading = null;
            old.Player?.SetPhysicsProcess(true);
            if (_online != null) _online.Till = old.Gameplay?.Till;
            (_still, _changingZone) = (false, false);
            old.Gameplay?.ShowMessage(stays);
            return;
        }
        bool debug = old.Gameplay?.Escape.DebugEnabled == true;
        var snapshot = _save;
        if (debug && snapshot == null)
        {
            // Skip-menu and self-test sessions have no disk save.
            snapshot = new CharacterSave();
            snapshot.Capture(old);
        }
        var with = new Leaving(next ?? old.Draft, snapshot, old.Gameplay, debug, old.Gameplay?.Character.DebugUnkillable == true, old.Gameplay?.DebugTools?.ProtectSpawns == true, next == null);
        var stay = StayOf(old);
        var position = old.Player?.GlobalPosition ?? Vector3.Zero;
        float yaw = old.Player?.FacingYaw ?? 0;
        string? problem;
        try
        {
            GD.Print($"EverQuest: zone travel -> {to}");
            // Preparing can take a minute, and nobody shall find the player at the zone line meanwhile.
            if (!again) _online?.StepOut();
            await LeaveOldAsync();
            problem = zone == null ? null : await PrepareOnScreenAsync(old, zone, name);
            if (problem == null)
            {
                problem = await MoveInAsync(with, to, toHome, canReturn: !again, session =>
                {
                    if (next != null && snapshot != null)
                    {
                        snapshot.ApplyDebugDraft(next);
                        snapshot.Location = [position.X, position.Y, position.Z, yaw];
                    }
                    // Whoever lost the connection in a private copy is still in it, although the save says that they are outside.
                    if (again && snapshot != null && session.Copy != null) (snapshot.Zone, snapshot.Location) = (session.ZoneCode, [position.X, position.Y, position.Z, yaw]);
                    snapshot?.Restore(session, travel: next == null && !again);
                    if (arrival != null && session.Gameplay?.Arrive(arrival) == false)
                        GD.Print($"EverQuest: no map to place the arrival in {to}; using the zone's middle.");
                    session.Gameplay?.Expect(with.Left?.FellowsTo(arrival));
                });
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr("EverQuest zone travel failed: " + ex);
            Console.Error.WriteLine("CAMP_CHECK_ZONE_TRAVEL_FAILED: " + ex.Message);
            problem = $"{name} could not be loaded. {ex.Message}";
        }
        if (problem != null) await ReturnAsync(with, stay, problem);
        ShortPauses.SweepSoon();
        (_still, _changingZone) = (false, false);
    }

    private static string Preparing(string name) => $"Preparing {name} for the first visit...";

    /// <summary>Empties the screen's place for the next zone.</summary>
    private async Task LeaveOldAsync()
    {
        _session?.DisposeWorld();
        await Frame();
        _session = null;
        _still = false;
    }

    /// <summary>Converts a zone while the loading screen shows it. Returns what went wrong, or null.</summary>
    private async Task<string?> PrepareOnScreenAsync(WorldSession from, EqZoneRef zone, string name)
    {
        // The converter does not say how far it is, so the bar slows down the longer it takes.
        ulong start = Time.GetTicksMsec();
        double Seconds() => (Time.GetTicksMsec() - start) / 1000.0;
        HurryConverter();
        var work = UnpreparedForTest == zone.Code ? Task.FromResult<string?>("The check wants this to fail.") : PrepareAsync(from.AssetsRoot, from.CacheRoot, zone);
        while (!work.IsCompleted || Seconds() < SlowForTest)
        {
            _loading!.SetStatus(Preparing(name), PreparingPart * (1 - Math.Exp(-Seconds() / PreparingPace)));
            await Frame();
        }
        string? problem = await work;
        _loading!.Before = Math.Max(PreparingPart, _loading.Filled);
        if (problem != null) return $"{name} could not be prepared. See the game log for details.";
        GD.Print($"EverQuest: {zone.Code} prepared in {Seconds():0.0} s");
        return null;
    }

    /// <summary>Builds a zone behind the loading screen and enters it. Returns why the server does not let the player in, or null.</summary>
    /// <param name="settle">Gives the player back what they had, and a place to stand.</param>
    private async Task<string?> MoveInAsync(Leaving with, string to, bool toHome, bool canReturn, Action<WorldSession> settle)
    {
        var session = _session = await WorldSession.BuildAsync(this, _opts!, false, _loading, with.Draft, to, toHome ? null : Vector2.Zero);
        WireGameplay();
        settle(session);
        if (_save != null)
        {
            if (_online != null) session.Gameplay!.GoOnline(_online);
            session.Gameplay!.BindChat(_save.Id);
            session.Gameplay.RestoreWorld(WorldSave.DirectoryPath, _save.Id);
        }
        if (with.Debug && session.Gameplay is { Escape.DebugEnabled: true } game) game.DebugTools!.SetProtection(with.ProtectPlayer, with.ProtectSpawns);
        if (with is { SingsOn: true, Left: { } left }) session.Gameplay?.Combat.SingOn(left.Combat);
        if (await JoinAsync(canReturn) is { } refused) return refused;
        _loading?.QueueFree();
        _loading = null;
        // Whom the server does not let in there has not arrived.
        if (_lost == null) SaveNow();
        return null;
    }

    /// <summary>The way ahead is closed. The player comes back to the zone they left, and reads why.</summary>
    private async Task ReturnAsync(Leaving with, Stay stay, string why)
    {
        GD.Print($"EverQuest: back to {stay.Place}. {why}");
        bool changing = _changingZone;
        _changingZone = true;
        try
        {
            if (_loading == null) AddChild(_loading = new LoadingScreen(""));
            _loading.Rename($"BACK TO {stay.Name}");
            if (_online != null) _online.Till = null;
            if (_session != null) await LeaveOldAsync();
            await MoveInAsync(with, stay.Place, false, false, session =>
            {
                with.Snapshot?.Restore(session, travel: true);
                if (stay.Deck is { } deck && session.Gameplay?.LandBeside(deck) == true || session.Player is not { } player) return;
                player.TeleportTo(stay.At + Vector3.Up * .05f);
                player.SetFacingYaw(stay.Yaw);
                session.CameraRig.AddYaw(stay.Yaw - Mathf.Pi - session.CameraRig.Yaw);
            });
            _session?.Gameplay?.ShowMessage(why);
        }
        catch (Exception ex)
        {
            GD.PrintErr("EverQuest: the way back failed: " + ex);
            if (_loading == null) AddChild(_loading = new LoadingScreen(""));
            _loading.ShowError("Could not travel to the other zone.", why + "\n\n" + ex.Message);
        }
        finally { _changingZone = changing; }
    }
}
