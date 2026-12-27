using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Character select. The chosen character stands where they logged out, in their own zone, with nothing else living there.
// Such a zone is a "stage": a world session that has scenery and a body, but no gameplay, so it cannot tick or save.
// Entering adds the gameplay to the same session while the camera swings around.
public abstract partial class CampCheckApp
{
    // Zones stay loaded for quick switching. Each takes a few hundred MB.
    private const int StagesKept = 3;
    private const float SwingSeconds = 2.4f;

    private readonly List<WorldSession> _stages = new();
    private CharacterShot? _shot;
    private Curtain? _curtain;
    private CharacterSave? _shown, _wanted;
    private WorldSession? _stage;
    private Task? _staging;

    /// <summary>The time of each step, for the checks.</summary>
    internal List<string> SelectTimes { get; } = new();
    internal bool SelectReady => _menu != null && _staging is not { IsCompleted: false } && _shown != null && _shown == _wanted;
    internal bool Entering { get; private set; }
    internal MainMenuScreen? Menu => _menu;
    internal CharacterShot? Shot => _shot;
    internal WorldSession? World => _session;
    internal WorldSession? Stage => _stage;
    internal IReadOnlyList<WorldSession> Stages => _stages;

    internal void StopSaving() => _save = null;

    private void Timed(string step, Stopwatch clock)
    {
        SelectTimes.Add($"{step}: {clock.ElapsedMilliseconds} ms");
        GD.Print($"EverQuest: character select, {SelectTimes[^1]}");
    }

    private SignalAwaiter Frame() => ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    private async Task Wait(double seconds) => await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

    /// <param name="playing">The character who just left the game, already on their stage.</param>
    private async Task SelectCharacterAsync(CmdLineOptions opts, CharacterSave? playing = null)
    {
        var saves = CharacterSave.Read(CharacterSave.DirectoryPath);
        // The swing back ended on this one, whatever the order of the files.
        if (playing != null) saves = saves.OrderByDescending(s => s.Id == playing.Id).ToList();
        if (_curtain == null) AddChild(_curtain = new Curtain());
        // Window mode and render scale change now rather than while entering.
        if (DisplayServer.GetName() != "headless") new GameSettings().Apply();

        LoadingScreen? loading = null;
        if (saves.Count > 0 && playing == null)
        {
            AddChild(loading = new LoadingScreen("CHARACTER SELECT"));
            await Frame();
        }
        var menu = _menu = new MainMenuScreen(EqAssetsIndex.ResolveAssetsRoot(opts.Assets), saves);
        var choice = new TaskCompletionSource<CharacterDraft?>();
        menu.CharacterConfirmed += draft => choice.TrySetResult(draft);
        menu.QuitRequested += () => choice.TrySetResult(null);
        if (saves.Count > 0)
        {
            menu.OverWorld = true;
            menu.Select!.Dragged += pixels => _shot?.Orbit(pixels);
            menu.Select.Zoomed += factor => _shot?.Zoom(factor);
            menu.CharacterSelected += Want;
            menu.Select.Modulate = Colors.Transparent;
        }
        AddChild(menu);
        if (saves.Count > 0)
        {
            _wanted = saves[0];
            if (playing != null) _shown = _wanted;
            else await (_staging = StageWantedAsync(opts, loading));
            loading?.Dissolve(1.1);
            if (loading != null) await Wait(.5);
            menu.Select!.Slide(true, .7);
        }

        var draft = await choice.Task;
        var save = menu.SelectedSave;
        if (draft == null)
        {
            GetTree().Quit(0);
            return;
        }
        if (save == null)
        {
            await EnterNewAsync(opts, draft);
            return;
        }
        var clock = Stopwatch.StartNew();
        // An early click counts once the character is there.
        if (_staging != null) await _staging;
        if (_stage == null || _shown != save)
        {
            CloseMenu();
            ClearStages(null);
            // The usual way in shows what went wrong.
            await StartWorldAsync(opts, false, save.Draft.Clone(), save.Zone, null, "ENTERING WORLD");
            if (_session?.Gameplay != null) Begin(save);
            await _curtain.Fade(0f, .3);
            return;
        }
        menu.Select!.Slide(false, .4);
        await EnterAsync(opts, save, clock);

        void Want(CharacterSave next)
        {
            _wanted = next;
            if (_staging is not { IsCompleted: false }) _staging = StageWantedAsync(opts, null);
        }
    }

    private void CloseMenu()
    {
        _menu?.QueueFree();
        _menu = null;
    }

    /// <summary>Shows the wanted character. A choice made meanwhile is next.</summary>
    private async Task StageWantedAsync(CmdLineOptions opts, LoadingScreen? loading)
    {
        while (_wanted is { } save && _shown != save && _menu != null)
        {
            void Report(string text)
            {
                if (loading != null) loading.SetStatus(text, .05, "");
                else _menu?.Select?.Report(text);
            }
            try
            {
                Report("");
                await StageAsync(opts, save, loading, Report);
                _shown = save;
            }
            catch (Exception ex)
            {
                GD.PrintErr($"EverQuest: {save.Draft.Name} cannot be shown: {ex}");
                if (_wanted != save) continue;
                _shown = null;
                _wanted = null;
                (_stage, _shot) = (null, null);
                Report($"{save.Draft.Name}'s zone could not be shown. Entering may still work.");
            }
        }
    }

    private async Task StageAsync(CmdLineOptions opts, CharacterSave save, LoadingScreen? loading, Action<string> report)
    {
        var clock = Stopwatch.StartNew();
        string assets = EqAssetsIndex.ResolveAssetsRoot(opts.Assets), cache = EqAssetsIndex.ResolveCacheRoot(opts.Cache);
        string code = EqAssetsIndex.CleanKey(save.Zone.Length > 0 ? save.Zone : StartLocationResolver.Get(save.Draft.Race, save.Draft.Class).ZoneCode);
        var known = _stages.Find(s => s.ZoneCode == code);
        Task down = loading == null ? _curtain!.Fade(1f, .28) : Task.CompletedTask;
        if (known == null)
        {
            string name = ZoneNames.Of(code);
            if (!CacheLayout.IsCacheCurrent(cache, code) && EqAssetsIndex.Load(assets).Zones.TryGetValue(code, out var zone))
            {
                report($"Preparing {name} for the first visit. This can take a minute.");
                if (await ConvertZoneAsync(assets, cache, zone) is { } error) GD.PushWarning(error);
            }
            if (loading == null) report($"Travelling to {name}");
            await down;
            // Nothing of the old view is seen again, so it need not be drawn while this one loads.
            Park();
            known = await WorldSession.BuildSceneAsync(this, opts, false, loading, save.Draft, code);
            _stages.Add(known);
        }
        else
        {
            await down;
            if (known != _stage) Park();
            known.Parked = false;
            known.ReplacePlayer(save.Draft);
        }
        bool sameZone = _stage == known;
        _stage = known;
        _stages.Remove(known);
        _stages.Add(known);
        while (_stages.Count > StagesKept)
        {
            _stages[0].DisposeWorld();
            _stages.RemoveAt(0);
        }
        Dress(known, save);
        save.Place(known);
        await SettleAsync(known);
        Look(known);
        // Shaders and textures of a new zone reach the graphics card in its first frames.
        for (int i = 0; i < 3; i++) await Frame();
        report("");
        known.WarmUp();
        if (_wanted == save || loading != null) _ = _curtain!.Fade(0f, .45);
        Timed($"{save.Draft.Name} in {code}{(loading != null ? ", first load" : sameZone ? ", same zone" : "")}", clock);
    }

    private void Park()
    {
        _shot?.QueueFree();
        _shot = null;
        if (_stage != null) _stage.Parked = true;
        _stage = null;
    }

    private void Look(WorldSession world)
    {
        _shot?.QueueFree();
        world.WorldRoot.AddChild(_shot = new CharacterShot(world));
    }

    /// <summary>Puts on the saved gear, or the starting clothes of a new character.</summary>
    private static void Dress(WorldSession world, CharacterSave? save)
    {
        var player = world.Player!;
        var settings = new GameSettings();
        world.Sun.ShadowEnabled = settings.Shadows;
        world.CameraRig.Camera.Far = settings.ViewDistanceMeters;
        player.AnimationSpeedMultiplier = settings.AnimationSpeedScale;
        player.InputEnabled = false;
        var wearer = new CharacterState(world.Draft!);
        if (save != null) wearer.RestoreSave(save.Copy());
        else wearer.SetEquipmentSet(Game.Items.GearTier.Starter);
        world.Equipment = new PlayerEquipmentVisuals(player, world.AssetsRoot);
        world.Equipment.Refresh(wearer);
    }

    /// <summary>Collision answers after a physics step, and the character has to come down on the ground.</summary>
    private async Task SettleAsync(WorldSession world)
    {
        for (int i = 0; i < 40; i++)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            if (i > 2 && (world.Player!.IsGrounded || world.Player.IsSwimming)) return;
        }
    }

    private void ClearStages(WorldSession? keep)
    {
        foreach (var stage in _stages) if (stage != keep) stage.DisposeWorld();
        _stages.Clear();
        (_stage, _shown, _wanted, _staging) = (null, null, null, null);
    }

    /// <summary>A new character has no place yet. The zone loads behind the painting, then the same swing begins.</summary>
    private async Task EnterNewAsync(CmdLineOptions opts, CharacterDraft draft)
    {
        CloseMenu();
        _shot = null;
        ClearStages(null);
        _loading = new LoadingScreen("ENTERING WORLD");
        AddChild(_loading);
        try
        {
            _stage = await WorldSession.BuildSceneAsync(this, opts, false, _loading, draft);
            Dress(_stage, null);
            await SettleAsync(_stage);
            Look(_stage);
        }
        catch (Exception ex)
        {
            GD.PrintErr("EverQuest failed to start: " + ex);
            _loading?.ShowError("The zone could not be loaded.", "Run the converter first, then start again. See README.md for the exact commands.\n\n" + ex.Message);
            return;
        }
        await EnterAsync(opts, null, Stopwatch.StartNew());
    }

    private void Begin(CharacterSave? save)
    {
        if (save != null) save.Restore(_session!);
        else _session!.Gameplay!.GiveStartingNote();
        _save = save ?? new CharacterSave();
        _session!.Gameplay!.BindChat(_save.Id);
        _session.Gameplay.RestoreWorld(WorldSave.DirectoryPath, _save.Id);
    }

    /// <summary>The false set becomes the game: creatures and panels appear while the camera swings behind the character.</summary>
    private async Task EnterAsync(CmdLineOptions opts, CharacterSave? save, Stopwatch clock)
    {
        var world = _stage!;
        var shot = _shot!;
        var player = world.Player!;
        Entering = true;
        WorldEntrance? entrance = null;
        var work = Stopwatch.StartNew();
        try
        {
            await world.PopulateAsync(this, opts, false, null, () =>
            {
                var (place, yaw) = (player.GlobalPosition, player.FacingYaw);
                _session = world;
                world.Gameplay!.Entering = true;
                WireGameplay();
                Begin(save);
                // Restoring puts them back to the saved spot, a hair above the ground they already stand on.
                if (player.GlobalPosition.DistanceSquaredTo(place) < 1f)
                {
                    player.TeleportTo(place);
                    player.SetFacingYaw(yaw);
                }
                shot.MakeCurrent();
                entrance = new WorldEntrance(world);
                entrance.Panels(0f);
                entrance.Creatures(0f);
                world.Gameplay.Actors.ShowNames = false;
                Timed($"starting the game, longest stop {world.LongestPartMs:0} ms, total", work);
            });
        }
        catch (Exception ex)
        {
            GD.PrintErr("EverQuest failed to start: " + ex);
            CloseMenu();
            Entering = false;
            _session = null;
            if (_loading == null) AddChild(_loading = new LoadingScreen("ENTERING WORLD"));
            _loading.ShowError("The game could not be started.", ex.Message);
            return;
        }
        CloseMenu();
        if (_loading != null)
        {
            _loading.Dissolve(1.1);
            _loading = null;
            await Wait(1.5);
        }
        Timed("click to swing", clock);
        await shot.SwingBehind(SwingSeconds, t =>
        {
            entrance!.Creatures(Mathf.SmoothStep(.12f, .7f, t));
            entrance.Panels(Mathf.SmoothStep(.68f, 1f, t));
            if (t < .8f || !world.Gameplay!.Entering) return;
            world.Gameplay.Entering = false;
            world.Gameplay.Actors.ShowNames = !world.Gameplay.Escape.Visible;
        });
        _shot = null;
        ClearStages(world);
        Entering = false;
        Timed("click to play", clock);
        SaveNow();
    }

    private async Task ReturnToRoster()
    {
        if (_session?.Gameplay == null || _opts == null || _changingZone || Entering || !SaveNow()) return;
        var (world, save, player) = (_session, _save!, _session.Player!);
        Entering = true;
        var clock = Stopwatch.StartNew();
        world.CameraRig.ReleaseDrag();
        world.Gameplay.Entering = true;
        world.Gameplay.Escape.Close();
        var entrance = new WorldEntrance(world);
        world.Gameplay.Actors.ShowNames = false;
        for (double t = 0; t < .35; t += GetProcessDeltaTime())
        {
            entrance.Panels(1f - (float)(t / .35));
            entrance.Creatures(1f - (float)(t / .35));
            await Frame();
        }
        // The last steps count too.
        SaveNow();
        var behind = CharacterShot.Behind(world);
        var stood = player.GlobalPosition;
        _session = null;
        _save = null;
        if (_curtain == null) AddChild(_curtain = new Curtain());
        bool here = save.Location.Length == 4 && stood.DistanceTo(new Vector3(save.Location[0], save.Location[1], save.Location[2])) < 1f;
        // After a death, or from the air, they stand somewhere else than here.
        if (!here) await _curtain.Fade(1f, .3);
        world.Depopulate();
        world.ReplacePlayer(save.Draft);
        Dress(world, save);
        save.Place(world);
        world.WarmUp();
        _stage = world;
        _stages.Add(world);
        await SettleAsync(world);
        Look(world);
        if (here) await _shot!.SwingFront(behind, 1.7f);
        else _ = _curtain.Fade(0f, .45);
        Entering = false;
        Timed("back to character select", clock);
        await SelectCharacterAsync(_opts, save);
    }
}
