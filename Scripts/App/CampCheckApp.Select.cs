using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Character select. The chosen character stands where they logged out, in their own zone, with nothing else living there.
// Such a zone is a "stage": a world session that has scenery and a body, but no gameplay, so it cannot tick or save.
// Entering adds the gameplay to the same session while the camera swings around.
// A character who is being made stands on such a stage too, where EverQuest starts them.
public abstract partial class CampCheckApp
{
    // Zones stay loaded for quick switching. Each takes a few hundred MB.
    private const int StagesKept = 3;
    // The shortest swing. It lasts longer when the game needs longer to start.
    private const float SwingSeconds = 2.4f;

    // Clicking through the races quickly loads only the zone of the last one.
    private const double ChoiceSettles = .04;

    /// <summary>Who stands on the stage: a saved character, or one who is being made.</summary>
    private sealed class Role(CharacterSave? save, CharacterDraft draft, Outfit outfit = Outfit.Newcomer)
    {
        internal CharacterSave? Save { get; } = save;
        internal CharacterDraft Draft { get; } = draft;
        /// <summary>What a new character is shown in. It is never theirs.</summary>
        internal Outfit Outfit { get; } = outfit;
        internal string Name => Save != null ? Save.Draft.Name : $"New {Draft.Race} {Draft.Class}";
    }

    private readonly List<WorldSession> _stages = new();
    private CharacterShot? _shot;
    private Curtain? _curtain;
    private Role? _shown, _wanted;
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
    internal StageLibrary? Library => _library;
    internal IReadOnlyList<WorldSession> Stages => _stages;

    internal void StopSaving()
    {
        _save = null;
        _writing.Wait();
    }

    /// <summary>
    /// Ends the game once nothing uses the engine from another thread. The picture keeps running until then, because that
    /// loading needs the main thread now and then. Shutting down under it would hang or crash.
    /// </summary>
    internal async void Leave(int code)
    {
        if (_ending) return;
        _ending = true;
        // Whatever goes wrong here, the game still has to end: nobody can ask for it a second time.
        try
        {
            // Whoever leaves on purpose says so. Otherwise the server takes it for a broken connection and keeps their place in the group.
            _online?.Close();
            _startingZones?.Cancel();
            EqTools.Stop();
            foreach (var stage in _stages) stage.StopWarming();
            _stage?.StopWarming();
            EngineWork.Stop();
            // The window keeps its last picture. What is drawn no longer matters, and the loading ends sooner without it.
            RenderingServer.RenderLoopEnabled = false;
            var clock = Stopwatch.StartNew();
            // One piece of loading may start the next in the frame after.
            for (int quiet = 0; quiet < 4 && clock.Elapsed.TotalSeconds < 15; quiet++)
            {
                await Frame();
                if (!EngineWork.Idle || !_writing.IsCompleted) quiet = -1;
            }
            if (WindowSetup.IsCheck) GD.Print($"QUIT waited {clock.ElapsedMilliseconds} ms for loading, {(EngineWork.Idle ? "all of it over" : "some still going")}");
            ClearTestFolder();
        }
        catch (Exception ex) { GD.PushError("Ending the game went wrong: " + ex); }
        // Godot aborts when the collector frees one of its objects while it shuts C# down.
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GameEnd.Watch(code);
        GetTree().Quit(code);
    }

    /// <summary>
    /// The last chance to delete what waits outside the scene. In <see cref="Leave"/> it would be too early: the frame goes on
    /// after it, and somebody who is just being shown still puts the zone before away.
    /// </summary>
    public override void _ExitTree()
    {
        if (!_ending || !EngineWork.Idle) return;
        int strays = GameEnd.FreeStrays();
        if (WindowSetup.IsCheck) GD.Print($"QUIT {strays} things outside the scene deleted");
    }

    /// <summary>A check plays in a temporary folder and takes it away again. CAMP_CHECK_KEEP=1 leaves it to look at.</summary>
    private static void ClearTestFolder()
    {
        if (System.Environment.GetEnvironmentVariable("CAMP_CHECK_KEEP") == "1") return;
        string temp = Path.GetFullPath(Path.GetTempPath());
        foreach (string? folder in new[] { CharacterSave.TestFolder, UserFolder.Made })
            if (folder != null && Path.GetFullPath(folder) is var full && full.Length > temp.Length && full.StartsWith(temp, StringComparison.OrdinalIgnoreCase)) UserFolder.Remove(full);
    }

    private bool _ending, _welcomed;

    private void Timed(string step, Stopwatch clock)
    {
        SelectTimes.Add($"{step}: {clock.ElapsedMilliseconds} ms");
        GD.Print($"EverQuest: character select, {SelectTimes[^1]}");
    }

    private SignalAwaiter Frame() => ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    private async Task Wait(double seconds) => await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

    /// <param name="playing">The character who just left the game, already on their stage.</param>
    /// <param name="ready">Their characters and the menu, when those were made during the swing back.</param>
    private async Task SelectCharacterAsync(CmdLineOptions opts, CharacterSave? playing = null, Task<(IReadOnlyList<CharacterSave>, MainMenuScreen)>? ready = null, string? notice = null)
    {
        if (_online == null && (!ProjectCopy.Is || playing == null && !_private && Net.LoginPlace.Read() != null))
        {
            if (!await WelcomeAsync(notice)) { Leave(0); return; }
            if (!ProjectCopy.Is && _online == null) { Leave(1); return; }
            notice = null;
        }
        var (saves, menu) = ready != null ? await ready : MakeMenu(opts, null);
        if (_curtain == null) AddChild(_curtain = new Curtain());
        // Window mode and render scale change now rather than while entering.
        if (DisplayServer.GetName() != "headless") GameSettings.Mine.Apply();

        LoadingScreen? loading = null;
        if (saves.Count > 0 && playing == null)
        {
            AddChild(loading = new LoadingScreen("CHARACTER SELECT"));
            await Frame();
        }
        await EffectShaders.PrepareAsync(this);
        _menu = menu;
        var choice = new TaskCompletionSource<CharacterDraft?>();
        menu.CharacterConfirmed += draft => choice.TrySetResult(draft);
        menu.QuitRequested += () => choice.TrySetResult(null);
        if (saves.Count > 0)
        {
            menu.OverWorld = true;
            menu.CharacterSelected += save => { Want(new Role(save, save.Draft)); _ = PrepareRacesAsync(opts); };
            menu.Select!.Modulate = Colors.Transparent;
        }
        menu.Making += draft =>
        {
            PrepareStartingZones(opts);
            Want(new Role(null, draft, menu.Creation.Outfit));
        };
        foreach (var page in new ScenePage?[] { menu.Select, menu.Creation })
        {
            if (page == null) continue;
            page.Dragged += pixels => _shot?.Orbit(pixels);
            page.Zoomed += factor => _shot?.Zoom(factor);
        }
        AddChild(menu);
        menu.OnlineRequested += () => OpenLogin();
        menu.ExpansionsRequested += OpenExpansions;
        menu.OffersSettings = _online is not { MaySetWorld: false };
        menu.DeleteRequested += OpenDelete;
        menu.PasswordRequested += OpenPassword;
        menu.FilesRequested += () => _ = ChangeFolderAsync();
        bool elsewhere = false;
        _reselect = () => { elsewhere = true; choice.TrySetResult(null); };
        if (notice != null) OpenLogin(notice);
        // Whoever got the game together with a server wants to play there.
        else if (!_welcomed && playing == null && _online == null && Net.HandedServer.Read() != null && Net.LoginPlace.Read() == null) OpenLogin();
        _welcomed = true;
        if (saves.Count == 0) _ = _curtain.Fade(0f, 0);
        if (saves.Count > 0)
        {
            _wanted = new Role(saves[0], saves[0].Draft);
            if (playing != null) _shown = _wanted;
            else await (_staging = StageWantedAsync(opts, loading));
            loading?.Dissolve(1.1);
            if (loading != null) await Wait(.5);
            menu.Select!.Slide(true, .7);
            _ = PrepareRacesAsync(opts);
        }

        var draft = await choice.Task;
        _startingZones?.Cancel();
        _reselect = null;
        CloseLogin();
        if (_library != null) _library.Paused = true;
        if (elsewhere)
        {
            if (_staging != null) await _staging;
            Park();
            CloseMenu();
            ClearStages(null);
            await Frame();
            (string? why, _notice) = (_notice, null);
            await SelectCharacterAsync(opts, notice: why);
            return;
        }
        if (draft == null)
        {
            Leave(0);
            return;
        }
        var save = menu.SelectedSave;
        var clock = Stopwatch.StartNew();
        // An early click counts once the character is there.
        if (_staging != null) await _staging;
        if (_stage == null || _shown == null || _shown.Save != save)
        {
            CloseMenu();
            ClearStages(null);
            // The usual way in shows what went wrong.
            await StartWorldAsync(opts, false, draft, save?.Zone, null, "ENTERING WORLD");
            if (_session?.Gameplay != null)
            {
                Begin(save);
                await JoinAsync();
                SaveSoon();
            }
            await _curtain.Fade(0f, .3);
            return;
        }
        if (save != null) menu.Select!.Slide(false, .4);
        else
        {
            // Name, deity and attributes do not show, so the one on the stage may not have them yet. The preview gear comes off.
            _stage.Recast(draft);
            menu.Creation.Slide(false, .4);
        }
        await EnterAsync(opts, save, clock);

        void Want(Role next)
        {
            _wanted = next;
            if (_staging is not { IsCompleted: false }) _staging = StageWantedAsync(opts, null);
        }
    }

    private int _racesAhead;

    /// <summary>
    /// Makes the races of the create screen ready while a saved character is on screen. The creatures of that
    /// one's own zone get a head start, because entering the game comes first. <see cref="ClearStages"/> frees all of it.
    /// </summary>
    private async Task PrepareRacesAsync(CmdLineOptions opts)
    {
        int mine = ++_racesAhead;
        if (_library != null) _library.Paused = true;
        var menu = _menu;
        bool Over() => mine != _racesAhead || _menu != menu || menu == null || Entering || _ending || _wanted is not { Save: not null };
        await Wait(.6);
        while (!Over() && !SelectReady) await Wait(.1);
        // Counted by the clock, since slow frames stretch every wait.
        for (ulong end = Time.GetTicksMsec() + 1000; Time.GetTicksMsec() < end && !Over() && _stage is not { Warmed: true };) await Wait(.1);
        if (Over()) return;
        if (_stage != null) WorldTextures.Prefer(_stage.WorldRoot);
        PrepareStartingZones(opts);
        var library = OpenLibrary(opts);
        library.Paused = false;
        library.Focus(menu!.Creation.Draft, menu.Creation.Outfit, aside: true);
        while (!Over() && library.Waiting > 0) await Wait(.5);
        if (!Over()) _ = menu!.Creation.PrepareFacesAsync();
    }

    private StageLibrary OpenLibrary(CmdLineOptions opts)
    {
        if (_library == null) (_library, _settings) = (new StageLibrary(this, opts), GameSettings.Mine);
        return _library;
    }

    private CancellationTokenSource? _startingZones;
    private readonly SemaphoreSlim _converting = new(1, 1);

    /// <summary>Gets every starting city ready, one after the other, while a character is being made.</summary>
    private void PrepareStartingZones(CmdLineOptions opts)
    {
        if (_startingZones is { IsCancellationRequested: false }) return;
        var stop = _startingZones = new CancellationTokenSource();
        _ = Task.Run(async () =>
        {
            string assets = EqAssetsIndex.ResolveAssetsRoot(opts.Assets), cache = EqAssetsIndex.ResolveCacheRoot(opts.Cache);
            var zones = EqAssetsIndex.Load(assets).Zones;
            foreach (string code in StartLocationResolver.Everywhere.Select(s => s.ZoneCode).Distinct())
            {
                if (stop.IsCancellationRequested) return;
                if (!zones.TryGetValue(code, out var zone) || CacheLayout.IsCacheCurrent(cache, code)) continue;
                await PrepareAsync(assets, cache, zone);
                Callable.From(() => _library?.Continue()).CallDeferred();
            }
        });
    }

    /// <summary>Converts a zone unless that has been done. Two of these never work on the same zone. Returns what went wrong, or null.</summary>
    private async Task<string?> PrepareAsync(string assets, string cache, EqZoneRef zone, bool ahead = false)
    {
        await _converting.WaitAsync();
        try
        {
            if (!CacheLayout.IsCacheCurrent(cache, zone.Code) && await ConvertZoneAsync(assets, cache, zone, ahead) is { } error)
            {
                GD.PushWarning(error);
                return error;
            }
            return null;
        }
        finally { _converting.Release(); }
    }

    /// <summary>Zones that have become parts of a joined one were prepared by themselves before. Nothing reads that any more, and it takes a lot of room.</summary>
    private static void DropOldZones(CmdLineOptions opts)
    {
        if (UserFolder.Test != null) return;
        string cache = EqAssetsIndex.ResolveCacheRoot(opts.Cache);
        foreach (string old in JoinedZones.All.Where(z => !z.Trial).SelectMany(z => z.Parts).Select(p => CacheLayout.ZoneDirectory(cache, p.Code)))
        {
            if (!File.Exists(Path.Combine(old, CacheFormat.ZoneMetaFileName))) continue;
            try { Directory.Delete(old, true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"{old} could not be deleted: {ex.Message}"); }
        }
    }

    private (IReadOnlyList<CharacterSave>, MainMenuScreen) MakeMenu(CmdLineOptions opts, CharacterSave? playing)
    {
        DropOldZones(opts);
        var net = _online;
        var saves = net?.Characters() ?? CharacterSave.Read(CharacterSave.DirectoryPath);
        // A character plays only where it was made, also when somebody copies its file.
        saves = saves.Where(s => s.World == (net?.World ?? "")).ToList();
        // The swing back ends on this one, whatever the order of the files.
        if (playing != null) saves = saves.OrderByDescending(s => s.Id == playing.Id).ToList();
        return (saves, new MainMenuScreen(EqAssetsIndex.ResolveAssetsRoot(opts.Assets), saves, net?.Server.Name, net == null ? null : net.NameTaken));
    }

    private void OpenDelete(CharacterSave save)
    {
        if (_menu == null || _reselect == null || _menu.FindChild("DeleteCharacterPage", true, false) != null) return;
        var page = new DeleteCharacterPage(save, _online?.Server.Name);
        page.Closed += page.QueueFree;
        page.Confirmed += () => _ = DeleteAsync(page);
        _menu.AddChild(page);
    }

    private void OpenPassword()
    {
        if (_menu == null || _online is not { } net || _menu.FindChild("PasswordPage", true, false) != null) return;
        var page = new PasswordPage(net.Server.Common ? "all servers" : net.Server.Name, net.Server.Account);
        page.Closed += page.QueueFree;
        page.Confirmed += async (old, wanted) =>
        {
            string? problem = net.Server.Common ? await Net.LoginClient.ChangePasswordAsync(this, old, wanted) : await net.ChangePasswordAsync(old, wanted);
            if (IsInstanceValid(page)) page.Report(problem);
        };
        _menu.AddChild(page);
    }

    private async Task DeleteAsync(DeleteCharacterPage page)
    {
        var save = page.Save;
        string? problem;
        try
        {
            // A save still on its way to the disk would bring the character back.
            await _writing;
            problem = _online != null ? await _online.DeleteAsync(save.Id) : null;
            if (problem == null && _online == null)
            {
                string folder = CharacterSave.DirectoryPath;
                CampCheck.Game.Items.Vault.HandOver(save, CharacterSave.Read(folder))?.Write(folder);
                CharacterSave.Delete(folder, save.Id);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { problem = "The file could not be deleted: " + ex.Message; }
        if (!IsInstanceValid(page) || !page.IsInsideTree()) return;
        if (problem != null) { page.Fail(problem); return; }
        GD.Print($"EverQuest: {save.Draft.Name} was deleted");
        UI.UiLooks.Forget(save.Id);
        page.QueueFree();
        _reselect?.Invoke();
    }

    private void CloseMenu()
    {
        _menu?.QueueFree();
        _menu = null;
    }

    /// <summary>Shows the wanted character. A choice made meanwhile is next.</summary>
    private async Task StageWantedAsync(CmdLineOptions opts, LoadingScreen? loading)
    {
        while (_wanted is { } role && _shown != role && _menu != null && !_ending)
        {
            void Report(string text)
            {
                if (loading != null) loading.SetStatus(text, .05, "");
                else _menu?.Report(text);
            }
            try
            {
                Report("");
                if (await StageAsync(opts, role, loading, Report)) _shown = role;
            }
            catch (Exception ex)
            {
                GD.PrintErr($"EverQuest: {role.Name} cannot be shown: {ex}");
                if (_wanted != role) continue;
                _shown = null;
                _wanted = null;
                (_stage, _shot) = (null, null);
                Report($"{(role.Save != null ? role.Name + "'s" : "This starting")} zone could not be shown. Entering may still work.");
            }
        }
    }

    /// <summary>False when another choice was made before this one could be seen.</summary>
    private async Task<bool> StageAsync(CmdLineOptions opts, Role role, LoadingScreen? loading, Action<string> report)
    {
        var clock = Stopwatch.StartNew();
        var save = role.Save;
        var start = StartLocationResolver.Get(role.Draft);
        string assets = EqAssetsIndex.ResolveAssetsRoot(opts.Assets), cache = EqAssetsIndex.ResolveCacheRoot(opts.Cache);
        string code = EqAssetsIndex.CleanKey(save is { Zone.Length: > 0 } ? save.Zone : start.ZoneCode);
        bool Stale() => _wanted != role && loading == null;
        if (save == null)
        {
            // Behind the first page there is nothing yet.
            if (_stage == null) await _curtain!.Fade(1f, 0);
            var library = OpenLibrary(opts);
            library.Paused = false;
            bool converted = library.Converted(role.Draft);
            var cast = library.Ready(role.Draft, role.Outfit);
            if (cast == null)
            {
                await Wait(ChoiceSettles);
                if (Stale()) return false;
                if (!converted && EqAssetsIndex.Load(assets).Zones.TryGetValue(code, out var fresh))
                {
                    report($"Preparing {ZoneNames.Of(code)} for the first visit.");
                    await PrepareAsync(assets, cache, fresh);
                    if (Stale()) return false;
                }
                cast = await library.Get(role.Draft, role.Outfit);
                if (Stale()) return false;
            }
            if (cast != null)
            {
                await ShowSetAsync(cast);
                library.Focus(role.Draft, role.Outfit);
                CodeWarmUp.Start();
                report("");
                Timed($"{role.Name} in {code}", clock);
                _ = LoadRestLater(cast.World);
                return true;
            }
            if (_ending) return false;
            // Without a set, the whole zone does as well.
        }
        var known = _stages.Find(s => s.ZoneCode == code);
        Task down = loading == null ? _curtain!.Fade(1f, .28) : Task.CompletedTask;
        if (known == null)
        {
            string name = ZoneNames.Of(code);
            if (!CacheLayout.IsCacheCurrent(cache, code) && EqAssetsIndex.Load(assets).Zones.TryGetValue(code, out var zone))
            {
                report($"Preparing {name} for the first visit. This can take a minute.");
                await PrepareAsync(assets, cache, zone);
            }
            if (loading == null) report($"Travelling to {name}");
            await down;
            if (Stale()) return false;
            // Nothing of the old view is seen again, so it need not be drawn while this one loads.
            Park();
            known = await WorldSession.BuildSceneAsync(this, opts, false, loading, role.Draft, code);
            _stages.Add(known);
        }
        else
        {
            var body = known.LoadBody(role.Draft);
            await down;
            if (known != _stage) Park();
            known.Parked = false;
            known.ReplacePlayer(role.Draft, await body);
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
        if (Stale())
        {
            // The zone stays ready, but nobody looks at it.
            Park();
            return false;
        }
        Dress(known, role);
        save?.Place(known);
        await SettleAsync(known);
        Look(known);
        // Shaders and textures of a new zone reach the graphics card in its first frames.
        await ContentWorldRenderer.WarmOutline(known.WorldRoot, known.Player!.ModelRoot, 3, known.Zone.Walls);
        report("");
        known.WarmUp();
        CodeWarmUp.Start();
        if (!Stale()) _ = _curtain!.Fade(0f, .45);
        Timed($"{role.Name} in {code}{(loading != null ? ", first load" : sameZone ? ", same zone" : "")}", clock);
        return true;
    }

    private StageLibrary? _library;

    /// <summary>
    /// Swaps finished pieces, which takes one frame. Someone else on the same spot appears at once and the camera stays.
    /// For another place the picture dips to black for a moment.
    /// </summary>
    private async Task ShowSetAsync(Cast cast)
    {
        var world = cast.World;
        bool stays = _stage == world && _shot != null;
        if (!stays) await _curtain!.Fade(1f, .07);
        var before = stays ? _shot : null;
        if (!stays) Park();
        world.Show(cast);
        // What they wear here is only shown to them, so their race alone counts.
        world.SeeAs(new CharacterState(cast.Draft), _settings);
        WorldEffects.Shade(world.Sun, _settings.SunShadows);
        world.CameraRig.Camera.Far = ZoneRenderer.Reach = _settings.ViewDistanceMeters;
        world.Parked = false;
        before?.QueueFree();
        world.WorldRoot.AddChild(_shot = new CharacterShot(world, before, cast.Front));
        _stage = world;
        WorldTextures.Prefer(world.WorldRoot);
        await Frame();
        _ = _curtain!.Fade(0f, .2);
    }

    private GameSettings _settings = null!;

    /// <summary>The rest of the zone is only worth loading once somebody lingers there.</summary>
    private async Task LoadRestLater(WorldSession world)
    {
        await Wait(2.5);
        // The other races come first. Somebody who enters now gets the rest at once anyway.
        while (_stage == world && _library?.Busy == true) await Wait(.2);
        if (_stage != world || !world.IsSet || Entering || _menu == null || _ending) return;
        try { await world.LoadRestAsync(); }
        // Entering tries again and shows what is wrong.
        catch (Exception ex) { GD.PushWarning($"EverQuest: {world.ZoneCode} was not loaded ahead: {ex.Message}"); }
    }

    private void Park()
    {
        _shot?.QueueFree();
        _shot = null;
        if (_stage != null)
        {
            _stage.Parked = true;
            _stage.DropRest();
        }
        _stage = null;
    }

    private void Look(WorldSession world)
    {
        _shot?.QueueFree();
        world.WorldRoot.AddChild(_shot = new CharacterShot(world));
    }

    /// <summary>Puts on the saved gear, or what a new character is shown in.</summary>
    private static void Dress(WorldSession world, Role role)
    {
        var save = role.Save;
        var player = world.Player!;
        var settings = GameSettings.Mine;
        settings.ApplyLook();
        WorldEffects.Shade(world.Sun, settings.SunShadows);
        world.CameraRig.Camera.Far = ZoneRenderer.Reach = settings.ViewDistanceMeters;
        player.InputEnabled = false;
        var wearer = PreviewGear.Model(world.Draft!, role.Outfit);
        if (save != null) wearer.RestoreSave(save.Copy());
        world.Equipment = new PlayerEquipmentVisuals(player, world.AssetsRoot) { Bareheaded = save == null };
        world.Equipment.Refresh(wearer);
        // A new character is only shown in this gear and does not own it.
        world.SeeAs(save != null ? wearer : new CharacterState(world.Draft!), settings);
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
        keep?.KeepBody();
        _library?.Close(keep);
        _library = null;
        _stages.Clear();
        (_stage, _shown, _wanted, _staging) = (null, null, null, null);
    }

    private void Begin(CharacterSave? save)
    {
        foreach (var _ in BeginParts(_session!, save)) { }
    }

    private IEnumerable<string> BeginParts(WorldSession world, CharacterSave? save)
    {
        if (save != null) foreach (string part in save.RestoreParts(world)) yield return part;
        else
        {
            world.Gameplay!.GiveStartingNote();
            world.Gameplay!.GiveStartingMeals();
        }
        yield return "place";
        string home = _online?.World ?? "";
        world.Gameplay!.Character.Vault.Share((_online?.Characters() ?? CharacterSave.Read(CharacterSave.DirectoryPath)).Where(s => s.World == home).Select(s => s.Bank));
        yield return "bank";
        _save = save ?? new CharacterSave { World = _online?.World ?? "" };
        if (_online != null) world.Gameplay!.GoOnline(_online);
        GameplaySession.EndTalk();
        world.Gameplay!.BindChat(_save.Id, fresh: save == null);
        yield return "chat history";
        world.Gameplay.RestoreWorld(WorldSave.DirectoryPath, _save.Id);
        yield return "creatures as they were";
    }

    /// <summary>The false set becomes the game: creatures and panels appear while the camera swings behind the character.</summary>
    private async Task EnterAsync(CmdLineOptions opts, CharacterSave? save, Stopwatch clock)
    {
        var world = _stage!;
        var shot = _shot!;
        var player = world.Player!;
        Entering = true;
        var (place, yaw) = (player.GlobalPosition, player.FacingYaw);
        var entrance = new WorldEntrance(world);
        bool loaded = false;
        Timed("click to swing", clock);
        float arrived = 0f;
        var swing = shot.SwingBehind(Math.Max(SwingSeconds, _usualWait), () => !loaded, t =>
        {
            entrance.Step((float)Math.Min(GetProcessDeltaTime(), 1.0 / 30.0));
            if (!loaded) { arrived = t; return; }
            entrance.Panels(Mathf.SmoothStep(Math.Max(arrived, .6f), 1f, t));
            if (t < .85f || !world.Gameplay!.Entering) return;
            world.Gameplay.Entering = false;
            world.Gameplay.Actors.ShowNames = !world.Gameplay.Escape.Visible;
        });
        var work = Stopwatch.StartNew();
        try
        {
            if (world.IsSet)
            {
                await world.CompleteAsync();
                world.Mist?.Open(2.6f);
            }
            await world.PopulateAsync(this, opts, false, null, new Arrival(entrance.AddCreature, () =>
            {
                entrance.AddPanels();
                world.Gameplay!.Actors.ShowNames = false;
                shot.MakeCurrent();
            }, Begin, save));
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
        Timed($"starting the game, longest part {world.LongestPartMs:0} ms, total", work);
        // The next swing lasts about as long as this PC needs.
        _usualWait = Math.Min(6f, (float)work.Elapsed.TotalSeconds * 1.15f);
        CloseMenu();
        loaded = true;
        await swing;
        while (!entrance.Settled)
        {
            entrance.Step((float)GetProcessDeltaTime());
            await Frame();
        }
        _shot = null;
        ClearStages(world);
        await JoinAsync();
        Entering = false;
        Timed("click to play", clock);
        SaveSoon();

        IEnumerable<string> Begin()
        {
            foreach (string part in BeginParts(world, save))
            {
                // Restoring puts them back to the saved spot, a hair above the ground they already stand on.
                if (player.GlobalPosition.DistanceSquaredTo(place) < 1f)
                {
                    player.TeleportTo(place);
                    player.SetFacingYaw(yaw);
                }
                yield return part;
            }
            foreach (var living in world.Living.OfType<Node3D>())
                if (living != world.Gameplay!.Actors) entrance.AddCreature(living);
            _session = world;
            WireGameplay();
        }
    }

    private float _usualWait;

    private async Task ReturnToRoster()
    {
        if (_session?.Gameplay is { FightsRival: true } busy) { busy.ShowMessage("You cannot camp in the middle of a fight with another player."); return; }
        if (_session?.Gameplay == null || _opts == null || _changingZone || Passing || Entering || !SaveNow()) return;
        var (world, save, player) = (_session, _save!, _session.Player!);
        CloseWormhole();
        DropDestination();
        Entering = true;
        var clock = Stopwatch.StartNew();
        world.CameraRig.ReleaseDrag();
        world.Gameplay.Entering = true;
        world.Gameplay.Escape.Close();
        var body = world.LoadBody(save.Draft);
        var entrance = new WorldEntrance(world);
        entrance.AddAll();
        world.Gameplay.Actors.ShowNames = false;
        for (double t = 0; t < .35; t += GetProcessDeltaTime())
        {
            entrance.Panels(1f - (float)(t / .35));
            entrance.Hide((float)(t / .35));
            await Frame();
        }
        // The last steps count too.
        SaveNow();
        _online?.Leave();
        var behind = CharacterShot.Behind(world);
        var stood = player.GlobalPosition;
        _session = null;
        _save = null;
        if (_curtain == null) AddChild(_curtain = new Curtain());
        bool here = save.Location.Length == 4 && stood.DistanceTo(new Vector3(save.Location[0], save.Location[1], save.Location[2])) < 1f;
        // After a death, or from the air, they stand somewhere else than here.
        if (!here) await _curtain.Fade(1f, .3);
        var model = await body;
        var menu = EngineWork.Run(() => MakeMenu(_opts, save));
        world.Depopulate();
        world.ReplacePlayer(save.Draft, model);
        Dress(world, new Role(save, save.Draft));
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
        await SelectCharacterAsync(_opts, save, menu);
    }
}
