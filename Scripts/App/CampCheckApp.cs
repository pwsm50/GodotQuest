using CampCheck.Game.Combat;
using CampCheck.Game;
using CampCheck.Diagnostics;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Shared;
using CampCheck.Player;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>
/// Shared entry point for Main.tscn and Benchmark.tscn. Parses runtime options, shows the main menu or
/// loading screen, builds the world session, wires zone travel, and optionally starts the benchmark.
/// </summary>
public abstract partial class CampCheckApp : Node3D
{
    protected abstract bool BenchmarkDefault { get; }
    private WorldSession? _session;
    private LoadingScreen? _loading;
    private MainMenuScreen? _menu;
    private CmdLineOptions? _opts;
    private bool _changingZone;
    private CharacterSave? _save;
    private double _saveTimer;
    private bool _worldChanged;

    private Task _writing = Task.CompletedTask;

    /// <summary>Saves the character and the zone. Everything is on the disk when this returns.</summary>
    private bool SaveNow()
    {
        if (!Save(out var files)) return false;
        try
        {
            _writing.Wait();
            files();
            return _online == null || _online.Flush();
        }
        catch (Exception ex)
        {
            GD.PushError("Character or world save failed: " + ex.Message);
            return false;
        }
    }

    internal bool SaveForTest() => SaveNow();

    /// <summary>The same during play. The disk is slow enough to be seen as a stutter, so another thread writes the files, in order.</summary>
    private void SaveSoon()
    {
        if (!Save(out var files)) return;
        _writing = _writing.ContinueWith(_ =>
        {
            try { files(); }
            catch (Exception ex) { GD.PushError("Character or world save failed: " + ex.Message); }
        });
    }

    /// <summary>The server gets the character as it is now before it hears what comes next, so that nothing is there twice.</summary>
    private bool SaveFirst(WorldSession world)
    {
        if (_online == null || _changingZone || world != _session || !Save(out var files)) return false;
        try
        {
            _writing.Wait();
            files();
            _online.SendSaves();
            return true;
        }
        catch (Exception ex)
        {
            GD.PushError("Character or world save failed: " + ex.Message);
            return false;
        }
    }

    private bool Save(out Action files)
    {
        files = () => { };
        if (_save == null || _session?.Gameplay == null) return true;
        try
        {
            _save.Capture(_session);
            UI.UiLooks.Note(_save, _online?.Server.Name ?? "");
            files = _online != null ? _online.Writer(_save) : _save.Writer(CharacterSave.DirectoryPath);
            // The creatures of a shared zone are the server's to keep.
            if (!_session.Gameplay.WorldSaveBlocked && !_session.Gameplay.IsShared)
                files += _session.Gameplay.CaptureWorld(_save.Id).Writer(WorldSave.DirectoryPath);
            _worldChanged = false;
            _saveTimer = 0;
            return true;
        }
        catch (Exception ex)
        {
            GD.PushError("Character or world save failed: " + ex.Message);
            return false;
        }
    }

    public override void _Notification(int what)
    {
        if (what != NotificationWMCloseRequest) return;
        SaveNow();
        Leave(0);
    }

    public override void _Ready()
    {
        // Closing the window saves and then ends the loading, see Leave.
        GetTree().AutoAcceptQuit = false;
        CampCheck.UI.Coins.Teach(ThemeDB.FallbackFont);
        _ = Boot();
    }

    /// <summary>What goes wrong here would otherwise go unheard, and a check would never end.</summary>
    private async Task Boot()
    {
        try { await BootAsync(); }
        catch (Exception ex)
        {
            GD.PushError("Starting failed: " + ex);
            if (WindowSetup.IsCheck || _opts is { SelfTest: true }) Leave(1);
        }
    }

    private async Task BootAsync()
    {
        CmdLineOptions opts;
        bool benchmark;
        try
        {
            opts = CmdLineOptions.Parse(OS.GetCmdlineUserArgs());
            benchmark = opts.Benchmark || BenchmarkDefault;
            // Also a check's server, which knows it by the variables.
            if (!benchmark && (opts.SelfTest || opts.VisualTest || opts.SkipMenu || WindowSetup.IsCheck)) WindowSetup.StepBack();
        }
        catch (Exception ex)
        {
            GD.PrintErr("EverQuest: " + ex.Message);
            GD.Print(CmdLineOptions.Usage);
            Leave(2);
            return;
        }
        _opts = opts;

        // Where somebody plays, a check without a log of its own would write into the player's.
        if (UserFolder.SharesEngineLog && Directory.Exists(Path.Combine(UserFolder.Players, "characters")) && Directory.EnumerateFiles(Path.Combine(UserFolder.Players, "characters")).Any())
        {
            GD.PrintErr("EverQuest: somebody plays on this computer. Start checks with --log-file <a file of your own> before the --, so that they leave the player's log alone.");
            Leave(2);
            return;
        }

        if (opts.Help)
        {
            GD.Print(CmdLineOptions.Usage);
            Leave(0);
            return;
        }

        AssetFolder.Apply();
        // Godot registers the text field inside a SpinBox when the first one is made, and warns if that is on another thread.
        // The windows of the game are built on one.
        new SpinBox().Free();
        if (opts.LoginCheck)
        {
            string answer = await Net.LoginClient.ProbeAsync(this);
            GD.Print(answer);
            Leave(answer.StartsWith("The login answers") ? 0 : 1);
            return;
        }
        if (opts.LoginServer)
        {
            Net.LoginServer.Start(this, opts, Leave);
            return;
        }
        if (opts.Server)
        {
            Net.GameServer.Start(this, opts, Leave);
            return;
        }

        if (opts.ServerFiles != null)
        {
            Leave(Net.ServerFiles.Gather(opts));
            return;
        }

        if (!ProjectCopy.Is && (benchmark || opts.SelfTest || opts.VisualTest || opts.SkipMenu))
        {
            GD.PrintErr("EverQuest: checks only run in the project folder.");
            Leave(2);
            return;
        }
        UI.OnlinePage.SideDoors = opts.Private;
        // The first loading screen has a bar already.
        Gauge.Look = GameSettings.Mine.BarLook;

        if (opts.AssetList != null || opts.AssetCheck != null)
        {
            Leave(CompareAlone(opts));
            return;
        }

        if (opts.Prepare != null)
        {
            Leave(await PrepareAloneAsync(opts));
            return;
        }

        if (opts.AssetAudit)
        {
            var result = CampCheck.Diagnostics.AssetAudit.Run(opts.Assets, opts.Cache, GD.Print);
            _ = result.ExitCode;
            Leave(0);
            return;
        }

        // Checks begin with the classic game, whatever this computer's private world has.
        if (!opts.SelfTest) { Expansions.Set(Expansions.Private); RecoveryRates.Set(RecoveryRates.Private); }
        // And with characters who can do everything of their level.
        CampCheck.Game.Combat.Training.FullKits = opts.SelfTest || WindowSetup.IsCheck;
        GameIcons.UseAssets(EqAssetsIndex.ResolveAssetsRoot(opts.Assets)); // The loading screen shows art before the world sets this.
        WindowSetup.Apply(opts, benchmark);
        if (!benchmark)
        {
            AddChild(new ButtonSounds(EqAssetsIndex.ResolveAssetsRoot(opts.Assets)));
            BaseTheme.Apply();
            UI.Skin.Use(GameSettings.Mine.Theme);
        }
        if (benchmark || opts.SelfTest || opts.VisualTest || opts.SkipMenu || WindowSetup.IsCheck) WindowSetup.Silence();
        GD.Print($"EverQuest: mode={(benchmark ? "benchmark" : "game")}, mobs={opts.Mobs}, " +
                 $"near={opts.NearLimit}, shadows={(opts.Shadows ? "on" : "off")}, vsync={(opts.Vsync ? "on" : "off")}");

        if (opts.SelfTest)
        {
            if (OS.GetEnvironment("CAMP_CHECK_CHAT_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Bard),"gfaydark",null,"Chat checks");
                if (_session?.Gameplay is not {} chatGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { ChatChecks.Run(chatGame,_session.Player!.ModelRoot,_session); Leave(0); }
                catch (Exception e) { GD.Print("CHAT failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_PASSAGES") is { Length: > 0 } passages)
            {
                int wrong = 0;
                CampCheck.Game.Content.Expansions.Set(CampCheck.Game.Content.Expansions.PlanesOfPower);
                bool shown = DisplayServer.GetName() != "headless";
                foreach (string code in passages.Split(','))
                {
                    try
                    {
                        await StartWorldAsync(opts,false,PassageChecks.Traveler(code),code,null,"Passage checks");
                        if (_session?.Gameplay is not {} there || _session.ZoneCode != code) { GD.Print($"PASSAGES {code} FAIL did not load"); wrong++; continue; }
                        _changingZone = true;
                        wrong += await PassageChecks.RunZone(there,_session,shown ? CaptureAsync : null);
                    }
                    catch (Exception e) { GD.Print($"PASSAGES {code} FAIL "+e); wrong++; }
                    _changingZone = false;
                    _session?.DisposeWorld();
                    _session = null;
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                GD.Print($"PASSAGES finished, {wrong} failures");
                Leave(wrong == 0 ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_BOATS") is { Length: > 0 } boats)
            {
                try { Leave(await CheckBoatsAsync(opts, boats) == 0 ? 0 : 1); }
                catch (Exception e) { GD.Print("BOATS failed " + e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_EXPANSIONS_ONLY") != "")
            {
                try { Leave(await ExpansionChecks.RunAsync(this, CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("EXPANSIONS failed " + e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ALTERNATE_ONLY") != "")
            {
                try { Leave(await AlternateChecks.RunAsync(this, CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("ALTERNATE failed " + e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_FOLDER_ONLY") == "1")
            {
                Leave(await FolderChecks.RunAsync(this, EqAssetsIndex.ResolveAssetsRoot(opts.Assets)) ? 0 : 1);
                return;
            }
            string raid = OS.GetEnvironment("CAMP_CHECK_RAID_ONLY");
            if (raid == "1")
            {
                try { Leave(RaidChecks.RunRules() ? 0 : 1); }
                catch (Exception e) { GD.Print("RAID failed "+e); Leave(1); }
                return;
            }
            if (raid != "")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),raid,null,"Raid checks");
                if (_session?.Gameplay is not {} raidGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await RaidChecks.RunZone(raidGame,_session) ? 0 : 1); }
                catch (Exception e) { GD.Print("RAID failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_LIQUIDS") is { Length: > 0 } places)
            {
                Leave(LiquidChecks.RunAll(places, EqAssetsIndex.ResolveAssetsRoot(opts.Assets)) ? 0 : 1);
                return;
            }
            string zoneWalk = OS.GetEnvironment("CAMP_CHECK_ZONEWALK_ONLY");
            if (zoneWalk != "")
            {
                try
                {
                    await StartWorldAsync(opts,false,CreateDefaultDraft(),zoneWalk,null,"Zone line walk");
                    if (_session?.Gameplay is not {} walkGame) { Leave(1); return; }
                    // The lines ask for the trip, but nobody leaves.
                    _changingZone = true;
                    Leave(await ZoneWalkChecks.RunZone(walkGame,_session) ? 0 : 1);
                }
                catch (Exception e) { GD.Print("ZONEWALK failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_HEIGHTS") is { Length: > 0 } heights)
            {
                Leave(await HeightChecks.RunAll(this, opts, opts.Cache, EqAssetsIndex.ResolveAssetsRoot(opts.Assets), heights) ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_PATHS") is { Length: > 0 } walks)
            {
                Leave(await PathChecks.RunAll(this, opts, opts.Cache, EqAssetsIndex.ResolveAssetsRoot(opts.Assets), walks) ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SERVED") is { Length: > 0 } served)
            {
                Leave(await ServedGroundChecks.RunAll(this, opts.Cache, EqAssetsIndex.ResolveAssetsRoot(opts.Assets), served) ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ROUTES") is { Length: > 0 } patrols)
            {
                Leave(await ServedGroundChecks.Learn(this, opts, EqAssetsIndex.ResolveCacheRoot(opts.Cache), EqAssetsIndex.ResolveAssetsRoot(opts.Assets), patrols) ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_TRUNKS") is { Length: > 0 } woodlands)
            {
                Leave(await TrunkChecks.RunAll(this, opts, opts.Cache, EqAssetsIndex.ResolveAssetsRoot(opts.Assets), woodlands) ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_LIFTS") is { Length: > 0 } lifts)
            {
                Leave(await LiftChecks.RunAll(this, opts, opts.Cache, EqAssetsIndex.ResolveAssetsRoot(opts.Assets), lifts) ? 0 : 1);
                return;
            }
            string zoneLines = OS.GetEnvironment("CAMP_CHECK_ZONELINES_ONLY");
            if (zoneLines != "")
            {
                try
                {
                    bool passed = ZoneLineChecks.RunRules();
                    if (zoneLines is "first" or "ahead" || zoneLines.StartsWith("pace:"))
                    {
                        WormholeInChecks = true;
                        CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-zoning", Guid.NewGuid().ToString("N"));
                        await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Druid),zoneLines.StartsWith("pace:") ? opts.Zone : "gfaydark",null,"Zone change checks");
                        if (_session?.Gameplay == null) { Leave(1); return; }
                        KeepForTest();
                        passed &= zoneLines == "ahead" ? await AheadChecks.RunAsync(this) : zoneLines.StartsWith("pace:") ? await AheadChecks.PaceAsync(this, zoneLines[5..].Split(',')) : await ZoneChangeChecks.RunAsync(this);
                        StopSaving();
                    }
                    else if (zoneLines != "1")
                    {
                        bool travel = zoneLines == "travel";
                        await StartWorldAsync(opts,false,CreateDefaultDraft(),travel ? "gfaydark" : zoneLines,null,"Zone line checks");
                        if (_session?.Gameplay is not {} lineGame) { Leave(1); return; }
                        await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                        // The checks only listen to what the lines ask for.
                        _changingZone = !travel;
                        if (!travel) passed &= await ZoneLineChecks.RunZone(lineGame,_session);
                        else
                        {
                            bool held = ZoneLineChecks.HoldMouse(_session);
                            lineGame.Travel(ZoneExits.Of("gfaydark")[3].From(0,0,0,300));
                            for (int i = 0; i < 600 && (_changingZone || _session?.ZoneCode != "butcher"); i++) await ToSignal(GetTree().CreateTimer(.1),SceneTreeTimer.SignalName.Timeout);
                            var at = EqZoneMapper.TryLoad(_session!.AssetsRoot,"butcher",_session!.Meta.UnitScale)!.ToWorld(-3082,-1320,1);
                            float off = _session.Player!.GlobalPosition.DistanceTo(at);
                            passed &= _session.ZoneCode == "butcher" && off < 3f;
                            GD.Print($"ZONELINES travel: in {_session.ZoneCode}, {off:0.0} m from the landing");
                            bool shown = Input.MouseMode == Input.MouseModeEnum.Visible;
                            passed &= shown && (held || DisplayServer.GetName() == "headless");
                            GD.Print($"ZONELINES cursor: hidden by the mouse button before {held}, shown after {shown}");
                        }
                    }
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("ZONELINES failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_WORKSHOP_ONLY") == "1") { Leave(WorkshopChecks.Run(this)); return; }
            if (OS.GetEnvironment("CAMP_CHECK_GATHERING_ONLY") == "1") { Leave(GatheringChecks.Run()); return; }
            string factions = OS.GetEnvironment("CAMP_CHECK_FACTION_ONLY");
            if (factions != "")
            {
                try
                {
                    bool passed = true;
                    if (factions == "1") passed = FactionChecks.RunRules();
                    else
                    {
                        await StartWorldAsync(opts,false,CreateDefaultDraft(),factions == "window" ? opts.Zone ?? "gfaydark" : factions,null,"Faction checks");
                        if (_session?.Gameplay is not {} factionGame) { Leave(1); return; }
                        await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                        if (factions == "window")
                        {
                            bool seen = DisplayServer.GetName() != "headless";
                            await FactionWindowChecks.Run(factionGame,(ok,what) => { passed &= ok; GD.Print($"FACTION {(ok ? "ok  " : "FAIL")} {what}"); },name => seen ? CaptureAsync(name,.3) : Task.CompletedTask);
                        }
                        else passed = FactionChecks.RunZone(factionGame,_session);
                    }
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("FACTION failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_MOUNTS_ONLY") is { Length: > 0 } stable)
            {
                try
                {
                    CampCheck.Game.Content.Expansions.Set(CampCheck.Game.Content.Expansions.PlanesOfPower);
                    bool passed = MountChecks.RunRules();
                    string pasture = stable == "1" ? "gfaydark" : stable;
                    await StartWorldAsync(opts,false,CreateDefaultDraft(),pasture,null,"Mount checks");
                    if (_session?.Gameplay is not {} rider) { Leave(1); return; }
                    await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                    bool seen = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                    passed &= await MountChecks.RunZone(rider,_session,seen ? name => CaptureAsync("mounts-"+name) : null);
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("MOUNTS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_TIME_ONLY") != "")
            {
                try { Leave(TimeChecks.Run() ? 0 : 1); }
                catch (Exception e) { GD.Print("TIME failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_FLAGS_ONLY") != "")
            {
                try { Leave(FlagChecks.Run() ? 0 : 1); }
                catch (Exception e) { GD.Print("FLAGS failed "+e); Leave(1); }
                return;
            }
            string death = OS.GetEnvironment("CAMP_CHECK_DEATH_ONLY");
            if (death != "")
            {
                try
                {
                    bool passed = DeathChecks.RunRules();
                    if (death != "1")
                    {
                        await StartWorldAsync(opts,false,DeathChecks.Cleric(),death,null,"Death checks");
                        if (_session?.Gameplay is not {} deathGame) { Leave(1); return; }
                        await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                        passed &= DeathChecks.RunZone(deathGame,_session);
                    }
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("DEATH failed "+e); Leave(1); }
                return;
            }
            string battle = OS.GetEnvironment("CAMP_CHECK_BATTLES_ONLY");
            if (battle != "")
            {
                try
                {
                    if (battle.Contains(":server"))
                    {
                        Leave(await BattleChecks.RunServedAsync(this,opts,CacheForTest,AssetsForTest,battle.Split(':')[0],battle.Contains(":help")) ? 0 : 1);
                        return;
                    }
                    await StartWorldAsync(opts,false,CreateDefaultDraft(),battle.Split(':')[0],null,"Battle checks");
                    if (_session?.Gameplay is not {} battleGame) { Leave(1); return; }
                    await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                    Leave(BattleChecks.RunZone(battleGame,_session,battle.Contains(":help")) ? 0 : 1);
                }
                catch (Exception e) { GD.Print("BATTLES failed "+e); Leave(1); }
                return;
            }
            string joined = OS.GetEnvironment("CAMP_CHECK_JOINED_ONLY");
            if (joined != "")
            {
                try
                {
                    if (joined.StartsWith("walk:")) { Leave(JoinedZoneChecks.Walk(joined[5..], CacheForTest, AssetsForTest) ? 0 : 1); return; }
                    if (joined.StartsWith("pictures:") || joined.StartsWith("frames:") || joined.StartsWith("light:") || joined.StartsWith("runner:"))
                    {
                        await StartWorldAsync(opts,false,CreateDefaultDraft(),joined[(joined.IndexOf(':')+1)..],null,"Joined zones");
                        if (_session?.Gameplay is not {} joinedGame) { Leave(1); return; }
                        if (joined.StartsWith("runner:")) { Leave(await JoinedZoneChecks.Runner(joinedGame, _session) ? 0 : 1); return; }
                        if (joined.StartsWith("light:"))
                        {
                            Leave(await JoinedZoneChecks.Light(joinedGame, _session, DisplayServer.GetName() == "headless" ? null : CaptureAsync) ? 0 : 1);
                            return;
                        }
                        await JoinedZoneChecks.Look(joinedGame, _session, joined.StartsWith("pictures:") ? CaptureAsync : null);
                        Leave(0);
                        return;
                    }
                    Leave(JoinedZoneChecks.Run(joined, CacheForTest, AssetsForTest) ? 0 : 1);
                }
                catch (Exception e) { GD.Print("JOINED failed "+e); Leave(1); }
                return;
            }
            string shapes = OS.GetEnvironment("CAMP_CHECK_SHAPES_ONLY");
            if (shapes != "")
            {
                try
                {
                    ShapeChecks.Prepare(shapes);
                    await StartWorldAsync(opts,false,CreateDefaultDraft(),shapes,null,"Shape checks");
                    if (_session?.Gameplay is not {} shapesGame) { Leave(1); return; }
                    await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                    Leave(await ShapeChecks.RunAsync(this,opts,CacheForTest,AssetsForTest,shapesGame,_session) ? 0 : 1);
                }
                catch (Exception e) { GD.Print("SHAPES failed "+e); Leave(1); }
                return;
            }
            string quests = OS.GetEnvironment("CAMP_CHECK_QUESTS_ONLY");
            if (quests != "")
            {
                try
                {
                    bool passed = true;
                    if (quests == "1") passed = QuestChecks.RunRules();
                    else if (quests.StartsWith("supply")) passed = SupplyChecks.Run(quests);
                    else if (quests.StartsWith("trades")) passed = QuestTradeChecks.Run(quests);
                    else if (quests.StartsWith("loops")) passed = QuestTradeChecks.Loops(quests);
                    else if (quests.StartsWith("later:"))
                    {
                        string laterZone = quests.Split(':')[1];
                        SupplyChecks.Close();
                        await StartWorldAsync(opts,false,CreateDefaultDraft(),laterZone,null,"Later creatures");
                        if (_session?.Gameplay is not {} laterGame) { Leave(1); return; }
                        await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                        passed = SupplyChecks.RunAlone(laterGame,_session) & await SupplyChecks.RunServedAsync(this,opts,CacheForTest,AssetsForTest,laterZone);
                    }
                    else
                    {
                        await StartWorldAsync(opts,false,CreateDefaultDraft(),quests == "give" ? "gfaydark" : quests,null,"Quest checks");
                        if (_session?.Gameplay is not {} questGame) { Leave(1); return; }
                        await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                        passed = quests == "give" ? await GiveChecks.RunAsync(this,questGame,_session) : QuestChecks.RunZone(questGame,_session);
                    }
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("QUESTS failed "+e); Leave(1); }
                return;
            }
            string mobClass = OS.GetEnvironment("CAMP_CHECK_MOBCLASS_ONLY");
            if (mobClass == "1")
            {
                try { Leave(MobClassChecks.RunRules() ? 0 : 1); }
                catch (Exception e) { GD.Print("MOBCLASS failed "+e); Leave(1); }
                return;
            }
            if (mobClass != "")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),mobClass,null,"Mob class checks");
                if (_session?.Gameplay is not {} classGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(MobClassChecks.RunZone(classGame,_session) ? 0 : 1); }
                catch (Exception e) { GD.Print("MOBCLASS failed "+e); Leave(1); }
                return;
            }
            string spells = OS.GetEnvironment("CAMP_CHECK_SPELLS_ONLY");
            if (spells != "" && spells != "1")
            {
                await StartWorldAsync(opts,false,DeathChecks.Cleric(),spells,null,"Spell checks");
                if (_session?.Gameplay is not {} spellGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await WorldSpellChecks.RunZone(spellGame,_session,name=>DisplayServer.GetName()=="headless" ? Task.CompletedTask : CaptureAsync("spells-"+name)) ? 0 : 1); }
                catch (Exception e) { GD.Print("SPELLS failed "+e); Leave(1); }
                return;
            }
            if (spells != "")
            {
                try { Leave(ClassSpellChecks.RunRules() ? 0 : 1); }
                catch (Exception e) { GD.Print("SPELLS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_MELEE_ONLY") != "")
            {
                try { Leave(MeleeChecks.RunRules() ? 0 : 1); }
                catch (Exception e) { GD.Print("MELEE failed "+e); Leave(1); }
                return;
            }
            string maps = OS.GetEnvironment("CAMP_CHECK_MAP_ONLY");
            if (maps == "rules")
            {
                try { Leave(MapChecks.Rules() ? 0 : 1); }
                catch (Exception e) { GD.Print("MAP failed " + e); Leave(1); }
                return;
            }
            if (maps == "ways" || maps.StartsWith("ways:"))
            {
                try { Leave(await MapChecks.Ways(this, opts, maps.Length > 5 ? maps[5..] : "") ? 0 : 1); }
                catch (Exception e) { GD.Print("MAP failed " + e); Leave(1); }
                return;
            }
            if (maps != "")
            {
                try { Leave(await MapChecks.Pictures(this, opts, maps, CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("MAP failed " + e); Leave(1); }
                return;
            }
            string training = OS.GetEnvironment("CAMP_CHECK_TRAINING_ONLY");
            if (training != "")
            {
                try
                {
                    bool passed = TrainingChecks.RunRules();
                    if (training != "1")
                    {
                        CampCheck.Game.Combat.Training.FullKits = false;
                        await StartWorldAsync(opts,false,TrainingChecks.Novice(),training,null,"Training checks");
                        if (_session?.Gameplay is not {} trainingGame) { Leave(1); return; }
                        await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                        bool shown = DisplayServer.GetName() != "headless";
                        passed &= await TrainingChecks.RunZone(trainingGame,_session,name => shown ? CaptureAsync(name) : Task.CompletedTask);
                    }
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("TRAINING failed "+e); Leave(1); }
                return;
            }
            string classSkills = OS.GetEnvironment("CAMP_CHECK_CLASSSKILLS_ONLY");
            if (classSkills != "")
            {
                try
                {
                    bool passed = ClassSkillChecks.RunRules();
                    if (classSkills != "1")
                    {
                        await StartWorldAsync(opts,false,CreateDefaultDraft(),classSkills,null,"Class skill checks");
                        if (_session?.Gameplay is not {} skillGame) { Leave(1); return; }
                        await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                        bool shown = DisplayServer.GetName() != "headless";
                        passed &= await ClassSkillChecks.RunZone(skillGame,_session,name => shown ? CaptureAsync(name) : Task.CompletedTask);
                    }
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("SKILLS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_FOCUS_ONLY") is { Length: > 0 } focusPart)
            {
                Leave(FocusChecks.Rules(focusPart) ? 0 : 1);
                return;
            }
            string itemEffects = OS.GetEnvironment("CAMP_CHECK_ITEMFX_ONLY");
            if (itemEffects != "")
            {
                try
                {
                    bool passed = itemEffects == "gear" ? ItemEffectChecks.RunGear() : itemEffects == "texts" ? ItemEffectChecks.RunTexts() : ItemEffectChecks.RunRules();
                    if (itemEffects is not ("1" or "gear" or "texts"))
                    {
                        await StartWorldAsync(opts,false,CreateDefaultDraft(),itemEffects,null,"Item effect checks");
                        if (_session?.Gameplay is not {} effectGame) { Leave(1); return; }
                        await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                        passed &= await ItemEffectChecks.RunZone(effectGame,_session);
                    }
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("ITEMFX failed "+e); Leave(1); }
                return;
            }
            string skies = OS.GetEnvironment("CAMP_CHECK_SKY_ONLY");
            if (skies != "")
            {
                try
                {
                    bool passed = SkyChecks.RunRules(), shown = DisplayServer.GetName() != "headless";
                    if (skies != "1")
                        foreach (string code in skies.Split(','))
                        {
                            await StartWorldAsync(opts,false,CreateDefaultDraft(),code,null,"Sky checks");
                            if (_session?.Gameplay is not {} skyGame) { Leave(1); return; }
                            await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                            // Or the gods of Fear banish the player in the middle of it.
                            _changingZone = true;
                            passed &= await SkyChecks.RunZone(skyGame,_session,name => shown ? CaptureAsync(name,.3) : Task.CompletedTask);
                            _changingZone = false;
                            _session.DisposeWorld();
                            _session = null;
                            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                        }
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("SKY failed "+e); Leave(1); }
                return;
            }
            string doors = OS.GetEnvironment("CAMP_CHECK_DOORS_ONLY");
            if (doors != "")
            {
                try
                {
                    bool passed = DoorChecks.RunRules();
                    if (doors == "models") passed &= DoorChecks.RunModels(EqAssetsIndex.ResolveAssetsRoot(opts.Assets));
                    else if (doors != "1")
                    {
                        await StartWorldAsync(opts,false,CreateDefaultDraft(),doors.Split(':')[0],null,"Door checks");
                        if (_session?.Gameplay is not {} doorGame) { Leave(1); return; }
                        if (_session.ZoneCode != doors.Split(':')[0]) { GD.Print($"DOORS FAIL {doors.Split(':')[0]} is not prepared, {_session.ZoneCode} opened instead"); Leave(1); return; }
                        await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                        bool shown = DisplayServer.GetName() != "headless";
                        passed &= await DoorChecks.RunZone(doorGame,_session,name => shown ? CaptureAsync(name) : Task.CompletedTask,
                            doors.Contains(':') && int.TryParse(doors.Split(':')[1], out int one) ? one : 0, doors.EndsWith(":spots"), doors.EndsWith(":riders"));
                    }
                    Leave(passed ? 0 : 1);
                }
                catch (Exception e) { GD.Print("DOORS failed "+e); Leave(1); }
                return;
            }
            string hardZone = OS.GetEnvironment("CAMP_CHECK_SURVIVAL_ONLY");
            if (hardZone is not ("" or "1"))
            {
                bool allWell = true;
                CampCheck.Game.Content.Expansions.Set(CampCheck.Game.Content.Expansions.PlanesOfPower);
                foreach (string code in hardZone.Split(','))
                {
                    try
                    {
                        await StartWorldAsync(opts,false,PassageChecks.Traveler(code),code,null,"Survival checks");
                        if (_session?.Gameplay is not {} there || _session.ZoneCode != code) { GD.Print($"SURVIVAL FAIL {code} did not load"); allWell = false; continue; }
                        _changingZone = true;
                        bool visible = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                        allWell &= await SurvivalChecks.RunZone(there,_session,name => visible ? CaptureAsync(name) : Task.CompletedTask);
                    }
                    catch (Exception e) { GD.Print($"SURVIVAL FAIL {code} "+e); allWell = false; }
                    _changingZone = false;
                    _session?.DisposeWorld();
                    _session = null;
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                Leave(allWell ? 0 : 1);
                return;
            }
            if (hardZone == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Survival checks");
                if (_session?.Gameplay is not {} hardGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                try { await SurvivalChecks.Run(hardGame,_session,name => shown ? CaptureAsync(name) : Task.CompletedTask); Leave(0); }
                catch (Exception e) { GD.Print("SURVIVAL failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY") is "1" or "coins" or "hotbars" or "hover" or "hoverall" or "helmet" or "slots" or "windows" or "carry" or "keys")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Inventory checks");
                if (_session?.Gameplay is not {} bagGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                try { await InventoryChecks.Run(bagGame,name => shown ? CaptureAsync(name) : Task.CompletedTask); Leave(0); }
                catch (Exception e) { GD.Print("INV failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_WINDOW_THREADS") != "")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),null,null,"Window checks");
                if (_session?.Gameplay is not {} threadGame) { Leave(1); return; }
                await WindowThreadChecks.Run(this,threadGame,_session.AssetsRoot);
                Leave(0);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ZONE_MEMORY") is { Length: > 0 } remembered)
            {
                WormholeInChecks = remembered.StartsWith("wormhole:");
                await StartWorldAsync(opts,false,CreateDefaultDraft(),null,null,"Memory checks");
                Leave(_session?.Gameplay != null && await ZoneMemoryChecks.RunAsync(this, remembered.Split(':')[^1].Split(','), WormholeInChecks) ? 0 : 1);
                return;
            }
            string summons = OS.GetEnvironment("CAMP_CHECK_SUMMON_ONLY");
            if (summons != "")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),summons == "1" ? "gfaydark" : summons,null,"Summoning checks");
                if (_session?.Gameplay is not {} summonGame) { Leave(1); return; }
                bool shown = DisplayServer.GetName() != "headless";
                try { await SummonChecks.Run(summonGame,_session,name => shown ? CaptureAsync(name) : Task.CompletedTask); Leave(0); }
                catch (Exception e) { GD.Print("SUMMON failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_REPOP_ONLY") is { Length: > 0 } emptied)
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),emptied,null,"Repopulation checks");
                if (_session?.Gameplay is not {} emptyGame) { Leave(1); return; }
                try { RepopChecks.Run(emptyGame); Leave(0); }
                catch (Exception e) { GD.Print("REPOP failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_STAFF_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),CampCheck.Game.Items.StaffShops.Zone,null,"Sunset Home checks");
                if (_session?.Gameplay is not {} staffGame) { Leave(1); return; }
                try { StaffChecks.Run(staffGame); Leave(0); }
                catch (Exception e) { GD.Print("STAFF failed "+e); Leave(1); }
                return;
            }
            string creatures = OS.GetEnvironment("CAMP_CHECK_BESTIARY_ONLY");
            if (creatures != "")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),creatures == "1" ? "gfaydark" : creatures,null,"Bestiary checks");
                if (_session?.Gameplay is not {} bookGame) { Leave(1); return; }
                bool shown = DisplayServer.GetName() != "headless";
                int wrong = 0;
                void Note(bool ok,string what) { GD.Print($"BESTIARY {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) wrong++; }
                try
                {
                    string part = OS.GetEnvironment("CAMP_CHECK_BESTIARY_PART");
                    if (part == "models") await BestiaryChecks.Models(bookGame,Note,name => shown ? CaptureAsync(name) : Task.CompletedTask);
                    if (part is "" or "data") BestiaryChecks.Data(Note);
                    if (part is "" or "window") await BestiaryChecks.Window(bookGame,_session,Note,name => shown ? CaptureAsync(name) : Task.CompletedTask);
                }
                catch (Exception e) { Note(false,e.ToString()); }
                GD.Print($"BESTIARY {wrong} failures");
                Leave(wrong > 0 ? 1 : 0);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_GIVE_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Item giver checks");
                if (_session?.Gameplay is not {} giveGame) { Leave(1); return; }
                bool shown = DisplayServer.GetName() != "headless";
                try { await GiveItemChecks.Run(giveGame,name => shown ? CaptureAsync(name) : Task.CompletedTask); Leave(0); }
                catch (Exception e) { GD.Print("GIVE failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_EFFECTS_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Effect giver checks");
                if (_session?.Gameplay is not {} effectGame) { Leave(1); return; }
                bool shown = DisplayServer.GetName() != "headless";
                try
                {
                    await EffectGiverChecks.Run(effectGame,name => shown ? CaptureAsync(name) : Task.CompletedTask);
                    KeepForTest();
                    bool sees = true;
                    await EffectTextChecks.Sight(this,(ok,text) => { GD.Print($"EFFECTS {(ok ? "ok" : "FAIL")}: {text}"); sees &= ok; },null);
                    Leave(sees ? 0 : 1);
                }
                catch (Exception e) { GD.Print("EFFECTS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_DEBUGTOOLS_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Debug tool checks");
                if (_session?.Gameplay is not {} debugGame) { Leave(1); return; }
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                try { await DebugToolChecks.Run(debugGame,_session,name => shown ? CaptureAsync(name) : Task.CompletedTask); Leave(0); }
                catch (Exception e) { GD.Print("DEBUG failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_LOADING_ONLY") == "1")
            {
                bool shown = DisplayServer.GetName() != "headless";
                try { await LoadingScreenChecks.Run(this,name => shown ? CaptureAsync(name,.3) : Task.CompletedTask); Leave(0); }
                catch (Exception e) { GD.Print("LOADING failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ICONS_ONLY") == "effects")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Bard),"gfaydark",null,"Effect icon checks");
                if (_session?.Gameplay is not {} effectGame) { Leave(1); return; }
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                int wrong = 0;
                void Check(bool ok,string what) { GD.Print($"EFFECT ICONS {(ok ? "ok" : "FAILED")}: {what}"); if (!ok) wrong++; }
                try { await EffectIconChecks.Run(effectGame,Check,name => shown ? CaptureAsync(name) : Task.CompletedTask); GD.Print($"EFFECT ICONS done, {wrong} failures"); Leave(wrong==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("EFFECT ICONS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ICONS_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Bard),"gfaydark",null,"Icon checks");
                if (_session?.Gameplay is not {} iconGame) { Leave(1); return; }
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                try { await IconChecks.Run(iconGame,name => shown ? CaptureAsync(name) : Task.CompletedTask); Leave(0); }
                catch (Exception e) { GD.Print("ICONS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_MACROICONS_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Bard),"gfaydark",null,"Macro icon checks");
                if (_session?.Gameplay is not {} macroGame) { Leave(1); return; }
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                int wrong = 0;
                void Check(bool ok,string what) { GD.Print($"MACRO ICONS {(ok ? "ok" : "FAILED")}: {what}"); if (!ok) wrong++; }
                async Task Wait(double seconds) => await ToSignal(GetTree().CreateTimer(seconds),SceneTreeTimer.SignalName.Timeout);
                try { await MacroIconChecks.Run(macroGame,Check,Wait,name => shown ? CaptureAsync(name) : Task.CompletedTask); GD.Print($"MACRO ICONS done, {wrong} failures"); Leave(wrong==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("MACRO ICONS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_MACROTEXT_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Bard),"gfaydark",null,"Macro text checks");
                if (_session?.Gameplay is not {} textGame) { Leave(1); return; }
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                int wrong = 0;
                void Check(bool ok,string what) { GD.Print($"MACRO TEXT {(ok ? "ok" : "FAILED")}: {what}"); if (!ok) wrong++; }
                async Task Wait(double seconds) => await ToSignal(GetTree().CreateTimer(seconds),SceneTreeTimer.SignalName.Timeout);
                try { await MacroTextChecks.Run(textGame,Check,Wait,name => shown ? CaptureAsync(name) : Task.CompletedTask); GD.Print($"MACRO TEXT done, {wrong} failures"); Leave(wrong==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("MACRO TEXT failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_MELODY_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Bard),"gfaydark",null,"Melody checks");
                if (_session?.Gameplay is not {} bardGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                int wrong = 0;
                void Check(bool ok, string text) { if (!ok) wrong++; GD.Print($"MELODY {(ok ? "ok" : "FAIL")}: {text}"); }
                async Task Until(Func<bool> done, string what, double seconds)
                {
                    ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000);
                    while (!done()) { if (Time.GetTicksMsec() > end) throw new TimeoutException(what); await Frame(); }
                }
                try
                {
                    await MelodyChecks.Run(bardGame,_session,name => shown ? CaptureAsync(name) : Task.CompletedTask);
                    // Without a saved character only the debug tools take one along to the next zone.
                    _session.Gameplay!.Escape.SetDebugEnabled(true);
                    await SongTravelChecks.Run(this, Check, Until, teleports: true);
                    Leave(wrong == 0 ? 0 : 1);
                }
                catch (Exception e) { GD.Print("MELODY failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_BLEND_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Warrior),"gfaydark",null,"Blend checks");
                if (_session?.Gameplay is not {} blendGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                try { await BlendChecks.Run(blendGame,_session,(name,delay) => shown ? CaptureAsync(name,delay) : Task.CompletedTask); Leave(0); }
                catch (Exception e) { GD.Print("BLEND failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_INSTRUMENT_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Bard),"gfaydark",null,"Instrument checks");
                if (_session?.Gameplay is not {} songGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool shown = !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase);
                try { await InstrumentPoseChecks.Run(songGame,_session,(name,delay) => shown ? CaptureAsync(name,delay) : Task.CompletedTask); Leave(0); }
                catch (Exception e) { GD.Print("INSTRUMENT failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_GFAY_ONLY") == "1")
            {
                var errors = ContentSelfCheck.Run();
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Bard),"gfaydark",null,"Faydark checks");
                if (_session?.Gameplay is not {} game) { Leave(1); return; }
                int elevated = 0, supported = 0, routes = 0, grounded = 0;
                var decks = new List<SpawnedNpc>();
                foreach (var actor in game.Content.Npcs)
                {
                    if (actor.Route != null) routes++;
                    var d = actor.Def;
                    if (float.IsFinite(_session.ClosestFloor(actor.WorldX, actor.WorldZ, actor.WorldY, .1f, float.NaN)))
                        grounded++;
                    else errors.Add("Missing floor " + d.Id);
                    if (d.EqZ < 70 || Math.Abs(d.EqX)>900 || Math.Abs(d.EqY)>1100) continue;
                    elevated++;
                    float floor = _session.ClosestFloor(actor.WorldX, actor.WorldZ, d.EqZ*.3048f-.94f, 1.6f, float.NaN);
                    if (Math.Abs(floor-actor.WorldY)<.05f) supported++;
                    else errors.Add("Unsupported " + d.Name);
                    if (actor.Route != null && actor.Route.Id is not ("gfay_grid_205" or "gfay_grid_248")) decks.Add(actor);
                }
                for (int i=0;i<400;i++)
                {
                    game.Content.Tick(.25f);
                    foreach (var actor in decks)
                        if (actor.WorldY < 10f && !errors.Contains(actor.Def.Name)) errors.Add(actor.Def.Name);
                }
                FaydarkSpawnChecks.Run(game, errors);
                int population=game.Content.Npcs.Count;
                BotChecks.Run(game,errors); // Adds one temporary opponent after counting the zone.
                GD.Print($"GFAY {grounded}/{population} supported, {routes} grids, {supported}/{elevated} elevated, {errors.Count} issues");
                foreach (var error in errors.Take(10)) GD.Print("GFAY " + error);
                Leave(errors.Count == 0 && game.Content.Zone.RoamPaths.Count==244 && routes is 243 or 244 &&
                    elevated == 104 && population == 382 ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_CONTROLS_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),opts.Zone ?? "gfaydark",null,"Control checks");
                if (_session?.Gameplay is not {} controlGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await ControlChecks.Run(controlGame,_session,name => DisplayServer.GetName() != "headless" ? CaptureAsync(name,.3) : Task.CompletedTask) ? 0 : 1); }
                catch (Exception e) { GD.Print("CONTROLS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_LAYOUT_ONLY") is "1" or "snap" or "options")
            {
                ScreenLayoutChecks.Prepare();
                await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Layout checks");
                if (_session?.Gameplay == null) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                int wrong = 0;
                Func<WorldSession,Action<bool,string>,Func<string,Task>,Task> layoutCheck = OS.GetEnvironment("CAMP_CHECK_LAYOUT_ONLY") switch { "snap" => SnapChecks.Run, "options" => OptionsSizeChecks.Run, _ => ScreenLayoutChecks.Run };
                try { await layoutCheck(_session,(ok,text) => { GD.Print($"LAYOUT {(ok ? "ok  " : "FAIL")} {text}"); if (!ok) wrong++; },name => CaptureAsync(name,.4)); }
                catch (Exception e) { GD.Print("LAYOUT failed "+e); wrong++; }
                Leave(wrong == 0 ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_CAST_ONLY") is { Length: > 0 } caster)
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(Enum.TryParse(caster,true,out ClassId chosen) && Enum.IsDefined(chosen) && caster != "1" ? chosen : ClassId.Bard),opts.Zone ?? "gfaydark",null,"Cast bar checks");
                if (_session?.Gameplay == null) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool seen = DisplayServer.GetName() != "headless";
                try { Leave(await CastBarChecks.Run(_session,name => seen ? CaptureAsync(name,.2) : Task.CompletedTask) ? 0 : 1); }
                catch (Exception e) { GD.Print("CAST failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_LEVELUP_ONLY") is { Length: > 0 } riser)
            {
                await StartWorldAsync(opts,false,PetChecks.Draft(Enum.TryParse(riser,true,out ClassId rising) && Enum.IsDefined(rising) && riser != "1" ? rising : ClassId.Cleric),opts.Zone ?? "gfaydark",null,"Level up checks");
                if (_session?.Gameplay == null) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool seen = DisplayServer.GetName() != "headless";
                try { Leave(await LevelUpChecks.Run(_session,name => seen ? CaptureAsync(name,.2) : Task.CompletedTask) ? 0 : 1); }
                catch (Exception e) { GD.Print("LEVELUP failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_EXPERIENCE_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),opts.Zone ?? "gfaydark",null,"Experience bar checks");
                if (_session?.Gameplay is not {} learner) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool seen = DisplayServer.GetName() != "headless";
                try { Leave(await ExperienceChecks.Run(learner,_session.Hud.Experience,name => seen ? CaptureAsync(name,.4) : Task.CompletedTask) ? 0 : 1); }
                catch (Exception e) { GD.Print("EXPERIENCE failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_BARS_ONLY") is "1" or "names")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),opts.Zone ?? "gfaydark",null,"Bar checks");
                if (_session?.Gameplay == null) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool seen = DisplayServer.GetName() != "headless";
                try { Leave(await BarChecks.Run(_session,name => seen ? CaptureAsync(name,.2) : Task.CompletedTask, OS.GetEnvironment("CAMP_CHECK_BARS_ONLY")) ? 0 : 1); }
                catch (Exception e) { GD.Print("BARS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_THEMES_ONLY") is { Length: > 0 } themes)
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),opts.Zone ?? "gfaydark",null,"Theme checks");
                if (_session?.Gameplay == null) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool seen = DisplayServer.GetName() != "headless";
                try { Leave(await ThemeChecks.Run(_session,EqAssetsIndex.ResolveAssetsRoot(opts.Assets) ?? "",name => seen ? CaptureAsync(name,.1) : Task.CompletedTask,themes) ? 0 : 1); }
                catch (Exception e) { GD.Print("THEMES failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_DROPDOWNS_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),opts.Zone ?? "gfaydark",null,"Dropdown checks");
                if (_session?.Gameplay == null) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool seen = DisplayServer.GetName() != "headless";
                try { Leave(await DropdownChecks.Run(_session,EqAssetsIndex.ResolveAssetsRoot(opts.Assets),name => seen ? CaptureAsync(name,.2) : Task.CompletedTask) ? 0 : 1); }
                catch (Exception e) { GD.Print("DROPDOWNS failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_PARTY_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Party window checks");
                if (_session?.Gameplay is not {} partyGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                bool shown = DisplayServer.GetName() != "headless";
                try { Leave(await PartyWindowChecks.Run(partyGame,name => shown ? CaptureAsync(name,.4) : Task.CompletedTask) ? 0 : 1); }
                catch (Exception e) { GD.Print("PARTY failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_CASTFX_ONLY") != "")
            {
                await StartWorldAsync(opts,false,PetChecks.Draft(ClassId.Magician),opts.Zone ?? "gfaydark",null,"Casting effect checks");
                if (_session?.Gameplay is not {} castGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                DeathChecks.StandOnGround(_session);
                bool shown = DisplayServer.GetName() != "headless";
                try { Leave(await CastEffectChecks.WorldAsync(castGame,(name,delay) => shown ? CaptureAsync(name,delay) : Task.CompletedTask) & await LandingChecks.ServedAsync(this,opts,CacheForTest,AssetsForTest,opts.Zone ?? "gfaydark") ? 0 : 1); }
                catch (Exception e) { GD.Print("CASTFX failed "+e); Leave(1); }
                return;
            }
            string petPart = OS.GetEnvironment("CAMP_CHECK_PETS_ONLY");
            if (petPart != "")
            {
                bool ok = petPart == "world" || PetChecks.Rules();
                if (petPart != "rules")
                {
                    await StartWorldAsync(opts,false,PetChecks.Draft(ClassId.Magician),opts.Zone ?? "gfaydark",null,"Pet checks");
                    if (_session?.Gameplay is not {} petGame) { Leave(1); return; }
                    await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                    DeathChecks.StandOnGround(_session);
                    petGame.TickForTest(1,10);
                    bool shown = DisplayServer.GetName() != "headless";
                    try { ok &= await PetChecks.WorldAsync(petGame,_session,(name,delay) => shown ? CaptureAsync(name,delay) : Task.CompletedTask); }
                    catch (Exception e) { GD.Print("PETS failed "+e); ok = false; }
                }
                Leave(ok ? 0 : 1);
                return;
            }
            string botPart = OS.GetEnvironment("CAMP_CHECK_BOTS_ONLY");
            if (botPart != "")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Test player fights");
                if (_session?.Gameplay is not {} botGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                DeathChecks.StandOnGround(_session);
                BotFightChecks.StandInTheOpen(_session);
                botGame.TickForTest(1,10);
                try { Leave(botPart.StartsWith("sizes") ? RaidSizeChecks.Run(botGame,botPart) ? 0 : 1 : BotFightChecks.Run(botGame,botPart) ? 0 : 1); }
                catch (Exception e) { GD.Print("BOTS failed "+e); Leave(1); }
                return;
            }
            string balance = OS.GetEnvironment("CAMP_CHECK_BALANCE_ONLY");
            if (balance != "")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Balance checks");
                if (_session?.Gameplay is not {} balanceGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                DeathChecks.StandOnGround(_session);
                BotFightChecks.StandInTheOpen(_session);
                balanceGame.TickForTest(1,10);
                try { Leave(BalanceChecks.Run(balanceGame,balance) ? 0 : 1); }
                catch (Exception e) { GD.Print("BALANCE failed "+e); Leave(1); }
                return;
            }
            string services = OS.GetEnvironment("CAMP_CHECK_SERVICES");
            if (services != "")
            {
                int wrong = 0;
                foreach (string code in services.Split(','))
                {
                    await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Bard),code,null,"Guild and merchant checks");
                    if (_session?.Gameplay is not {} townGame || _session.ZoneCode != code) { Leave(1); return; }
                    wrong += ServiceSpotChecks.Run(townGame,_session);
                    if (code=="butcher" && !DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase))
                        await CaptureOrcAsync(townGame);
                    _session.DisposeWorld();
                    _session = null;
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                Leave(wrong == 0 ? 0 : 1);
                return;
            }
            string populations = OS.GetEnvironment("CAMP_CHECK_POPULATION");
            if (populations != "")
            {
                var rules = PopulationChecks.Rules();
                foreach (string rule in rules) GD.Print("POP rules ISSUE " + rule);
                int wrong = rules.Count;
                foreach (string code in populations.Split(','))
                {
                    var clock = System.Diagnostics.Stopwatch.StartNew();
                    await StartWorldAsync(opts,false,CreateDefaultDraft(),code,null,"Population checks");
                    if (_session?.Gameplay is not {} popGame || _session.ZoneCode != code) { GD.Print($"POP {code} ISSUE did not load"); Leave(1); return; }
                    GD.Print($"POP {code} loaded in {clock.Elapsed.TotalSeconds:0.0} s");
                    await ToSignal(GetTree(),SceneTree.SignalName.PhysicsFrame);
                    if (DisplayServer.GetName() != "headless") await PopulationPictures.Take(popGame,_session,CaptureAsync);
                    wrong += OS.GetEnvironment("CAMP_CHECK_SPREAD") != "" ? PopulationSpread.Run(popGame,_session) : PopulationChecks.Run(popGame,_session);
                    _session.DisposeWorld();
                    _session = null;
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                GD.Print($"POP finished, {wrong} issues");
                Leave(wrong == 0 ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_LOOKS") is { Length: > 0 } looks)
            {
                if (looks == "game")
                {
                    await StartWorldAsync(opts,false,CreateDefaultDraft(),"gfaydark",null,"Look checks");
                    var dressed = _session!.Gameplay!;
                    bool shown = true;
                    foreach (string gear in new[] { "plate", "robe" })
                    {
                        EquipmentLookChecks.Dress(dressed.Character, gear == "robe" ? 12 : 3);
                        dressed.Equipment.Refresh(dressed.Character);
                        GD.Print($"LOOK {gear}: {dressed.Equipment.ArmorMeshes}, off hand {dressed.Equipment.OffHandModel}, missing {dressed.Equipment.MissingArmorTextures}");
                        shown &= dressed.Equipment.OffHandModel != "" && dressed.Equipment.ArmorMeshes != "" && dressed.Equipment.MissingArmorTextures == 0;
                        if (DisplayServer.GetName() == "headless") continue;
                        dressed.Sheet.Open();
                        await CaptureAsync("look-game-" + gear);
                        dressed.Sheet.Close();
                    }
                    // A torch burns upright in either hand.
                    foreach (var slot in new[] { CampCheck.Game.Items.EquipSlot.OffHand, CampCheck.Game.Items.EquipSlot.MainHand })
                    {
                        EquipmentLookChecks.Dress(dressed.Character, 3);
                        var worn = (Dictionary<CampCheck.Game.Items.EquipSlot, string>)dressed.Character.EquippedItemIds;
                        worn[slot] = CampCheck.Game.Items.ItemDatabase.All.First(i => i.WeaponVisual?.EqModelCode == EqWeaponModels.Torch).Id;
                        dressed.Equipment.Refresh(dressed.Character);
                        if (DisplayServer.GetName() != "headless") await CaptureAsync("look-game-torch-" + slot);
                        else for (int frame = 0; frame < 3; frame++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                        int lit = NearMobTemplate.FindAll<HeldFlame>(this).Count(f => f.IsInsideTree() && f.GlobalBasis.Y.Normalized().Dot(Vector3.Up) > .999f);
                        GD.Print($"LOOK torch {slot}: {lit} upright flames of {string.Join(" ", NearMobTemplate.FindAll<HeldFlame>(this).Select(f => $"{f.GlobalBasis.Y.Normalized().Dot(Vector3.Up):0.0000}"))}");
                        shown &= lit > 0;
                        if (DisplayServer.GetName() == "headless") continue;
                        dressed.Sheet.Open();
                        await CaptureAsync("look-game-torch-sheet-" + slot);
                        dressed.Sheet.Close();
                    }
                    Leave(shown ? 0 : 1);
                    return;
                }
                var checks = new EquipmentLookChecks(this, opts.Assets, DisplayServer.GetName() == "headless" ? null : CaptureAsync);
                try { Leave(await checks.Run(looks) ? 0 : 1); }
                catch (Exception e) { GD.Print("LOOK failed "+e); Leave(1); }
                return;
            }
            string sizes = OS.GetEnvironment("CAMP_CHECK_SIZES");
            if (sizes != "")
            {
                var wrong = ModelSizeChecks.Rules();
                foreach (string code in sizes.Split(','))
                {
                    await StartWorldAsync(opts,false,CreateDefaultDraft(),code,null,"Size checks");
                    if (_session?.Gameplay is not {} sizeGame || _session.ZoneCode != code) { Leave(1); return; }
                    await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                    wrong.AddRange(ModelSizeChecks.Zone(sizeGame).Select(e => code + ": " + e));
                    if (!DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase)) await CaptureSizesAsync(sizeGame);
                    _session.DisposeWorld();
                    _session = null;
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                foreach (string error in wrong) GD.Print("SIZE " + error);
                GD.Print($"SIZE finished, {wrong.Count} issues");
                Leave(wrong.Count == 0 ? 0 : 1);
                return;
            }
            string feel = OS.GetEnvironment("CAMP_CHECK_FEEL_ONLY");
            if (feel.StartsWith("map"))
            {
                // map plays a Ranger, mapplain a Warrior, mapwaypoint sets waypoints, maptarget targets creatures as a Warrior and maptargetranger as a Ranger, maptime measures.
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-maps", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(feel is "mapplain" or "maptarget" ? ClassId.Warrior : ClassId.Ranger),opts.Zone ?? "gfaydark",null,"Map checks");
                if (_session?.Gameplay is not {} mapGame) { Leave(1); return; }
                if (feel=="maptombstone")
                {
                    int wrongs=0;
                    try { await TombstoneChecks.World(mapGame,_session,(ok,what)=>{ GD.Print($"TOMBSTONE {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; },name=>DisplayServer.GetName()=="headless" ? Task.CompletedTask : CaptureAsync(name,.3)); Leave(wrongs==0 ? 0 : 1); }
                    catch (Exception e) { GD.Print("TOMBSTONE failed "+e); Leave(1); }
                    return;
                }
                if (feel is "maptarget" or "maptargetranger")
                {
                    int wrongs=0;
                    try { await MapTargetChecks.World(mapGame,_session,(ok,what)=>{ GD.Print($"MAPTARGET {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; },name=>DisplayServer.GetName()=="headless" ? Task.CompletedTask : CaptureAsync(name,.3)); Leave(wrongs==0 ? 0 : 1); }
                    catch (Exception e) { GD.Print("MAPTARGET failed "+e); Leave(1); }
                    return;
                }
                if (feel=="mapwaypoint")
                {
                    int wrongs=0;
                    try { await WaypointChecks.World(mapGame,_session,(ok,what)=>{ GD.Print($"WAYPOINT {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; },name=>DisplayServer.GetName()=="headless" ? Task.CompletedTask : CaptureAsync(name,.3)); Leave(wrongs==0 ? 0 : 1); }
                    catch (Exception e) { GD.Print("WAYPOINT failed "+e); Leave(1); }
                    return;
                }
                try { Leave(await (feel=="maptime" ? MapChecks.Timings(mapGame,_session) : MapChecks.World(mapGame,_session,feel=="map",CaptureAsync)) ? 0 : 1); }
                catch (Exception e) { GD.Print("MAP failed "+e); Leave(1); }
                return;
            }
            if (feel == "shots")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-shots", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Ranger),opts.Zone ?? "gfaydark",null,"Shots");
                if (_session?.Gameplay is not {} shotGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await MeleeChecks.Shots(shotGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("SHOTS failed "+e); Leave(1); }
                return;
            }
            if (feel == "dragons")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-dragons", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Warrior),opts.Zone ?? ArenaFight.Zone,null,"Dragons");
                if (_session?.Gameplay is null) { Leave(1); return; }
                try { Leave(await DragonChecks.Run(this,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("DRAGONS failed "+e); Leave(1); }
                return;
            }
            if (feel == "raidgear")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-raidgear", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Warrior),opts.Zone ?? "gfaydark",null,"Raid gear");
                if (_session?.Gameplay is not {} gearGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await RaidGearChecks.World(gearGame,_session) & await RaidGearChecks.Slip(gearGame,_session) ? 0 : 1); }
                catch (Exception e) { GD.Print("RAIDGEAR failed "+e); Leave(1); }
                return;
            }
            if (feel == "terrorantula")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-terrorantula", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Warrior),opts.Zone ?? "desertofro",null,"Terrorantula");
                if (_session?.Gameplay is null) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await TerrorantulaChecks.Run(this,_session) ? 0 : 1); }
                catch (Exception e) { GD.Print("TERRORANTULA failed "+e); Leave(1); }
                return;
            }
            if (feel == "dkp")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-dkp", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Warrior),opts.Zone ?? "permafrost",null,"DKP");
                if (_session?.Gameplay is null) { Leave(1); return; }
                Begin(null);
                try { Leave(await AloneDkpChecks.Run(this,DisplayServer.GetName()=="headless" ? (_,_) => Task.CompletedTask : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("DKP failed "+e); Leave(1); }
                return;
            }
            if (feel == "copies")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-copies", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Warrior),opts.Zone ?? "soldungb",null,"Copies");
                if (_session?.Gameplay is null) { Leave(1); return; }
                Begin(null);
                try { Leave(await CopyChecks.Alone(this) ? 0 : 1); }
                catch (Exception e) { GD.Print("COPIES failed "+e); Leave(1); }
                return;
            }
            if (feel == "swing")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-swing", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Warrior),opts.Zone ?? "gfaydark",null,"First swings");
                if (_session?.Gameplay is not {} swingGame) { Leave(1); return; }
                try { Leave(await MeleeChecks.FirstSwings(swingGame,_session) ? 0 : 1); }
                catch (Exception e) { GD.Print("SWING failed "+e); Leave(1); }
                return;
            }
            if (feel == "numbers")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-numbers", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(),opts.Zone ?? "gfaydark",null,"Numbers");
                if (_session?.Gameplay is not {} numberGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await NumberChecks.Run(numberGame,_session,DisplayServer.GetName()!="headless") ? 0 : 1); }
                catch (Exception e) { GD.Print("NUMBERS failed "+e); Leave(1); }
                return;
            }
            if (feel == "corpse")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-corpse", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(),opts.Zone ?? "rathemtn",null,"Corpses");
                if (_session?.Gameplay is not {} corpseGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await CorpseLookChecks.Run(corpseGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("CORPSE failed "+e); Leave(1); }
                return;
            }
            if (feel == "looks")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-looks", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "commonlands",null,"Looks");
                if (_session?.Gameplay is not {} looksGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await LooksChecks.Run(looksGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("LOOKS failed "+e); Leave(1); }
                return;
            }
            if (feel == "cull")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-cull", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Culling");
                if (_session?.Gameplay is not {} cullGame) { Leave(1); return; }
                int wrongs=0;
                try { await CullChecks.World(cullGame,_session,(ok,what)=>{ GD.Print($"CULL {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; },name=>DisplayServer.GetName()=="headless" ? Task.CompletedTask : CaptureAsync(name,.3)); Leave(wrongs==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("CULL failed "+e); Leave(1); }
                return;
            }
            if (feel == "walls")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-walls", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Hidden by walls");
                if (_session?.Gameplay is not {} wallsGame) { Leave(1); return; }
                int wrongs=0;
                try { await WallChecks.World(wallsGame,_session,(ok,what)=>{ GD.Print($"WALLS {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; },name=>DisplayServer.GetName()=="headless" ? Task.CompletedTask : CaptureAsync(name,.3)); Leave(wrongs==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("WALLS failed "+e); Leave(1); }
                return;
            }
            if (feel == "unseen")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-unseen", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Unseen creatures");
                if (_session?.Gameplay is not {} unseenGame) { Leave(1); return; }
                int wrongs=0;
                try { await UnseenChecks.World(unseenGame,_session,(ok,what)=>{ GD.Print($"UNSEEN {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; }); Leave(wrongs==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("UNSEEN failed "+e); Leave(1); }
                return;
            }
            if (feel == "wallgain")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-wallgain", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Behind walls");
                if (_session?.Gameplay is not {} wallGame) { Leave(1); return; }
                int wrongs=0;
                try { await WallGain.Measure(wallGame,_session,(ok,what)=>{ GD.Print($"WALLS {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; }); Leave(wrongs==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("WALLS failed "+e); Leave(1); }
                return;
            }
            if (feel == "thin")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-thin", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Cost of a frame");
                if (_session?.Gameplay is null) { Leave(1); return; }
                int wrongs=0;
                try { ZoneThin.Measure(_session,(ok,what)=>{ GD.Print($"THIN {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; }); Leave(wrongs==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("THIN failed "+e); Leave(1); }
                return;
            }
            if (feel == "reach")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-reach", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Cost of a frame");
                if (_session?.Gameplay is not {} reachGame) { Leave(1); return; }
                int wrongs=0;
                try { await ZoneReach.Measure(reachGame,_session,(ok,what)=>{ GD.Print($"REACH {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; }); Leave(wrongs==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("REACH failed "+e); Leave(1); }
                return;
            }
            if (feel == "zonecost")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-zonecost", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Cost of a frame");
                if (_session?.Gameplay is not {} costGame) { Leave(1); return; }
                int wrongs=0;
                try { await ZoneCost.Measure(costGame,_session,(ok,what)=>{ GD.Print($"COST {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; }); Leave(wrongs==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("COST failed "+e); Leave(1); }
                return;
            }
            if (feel == "animations")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-animations", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Animation distance");
                if (_session?.Gameplay is not {} animationGame) { Leave(1); return; }
                int wrongs=0;
                try { await AnimationDistanceChecks.World(animationGame,_session,(ok,what)=>{ GD.Print($"ANIMATIONS {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; },name=>DisplayServer.GetName()=="headless" ? Task.CompletedTask : CaptureAsync(name,.3)); Leave(wrongs==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("ANIMATIONS failed "+e); Leave(1); }
                return;
            }
            if (feel == "daylight")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-daylight", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Daylight");
                if (_session?.Gameplay is not {} dayGame) { Leave(1); return; }
                int wrongs=0;
                try { await DaylightChecks.World(dayGame,_session,(ok,what)=>{ GD.Print($"DAYLIGHT {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; }); Leave(wrongs==0 ? 0 : 1); }
                catch (Exception e) { GD.Print("DAYLIGHT failed "+e); Leave(1); }
                return;
            }
            if (feel == "graphics")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-graphics", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "commonlands",null,"Graphics");
                if (_session?.Gameplay is not {} graphicsGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await GraphicsChecks.Run(graphicsGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("GRAPHICS failed "+e); Leave(1); }
                return;
            }
            if (feel == "trunks")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-trunks", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "burningdread",null,"Trunks");
                if (_session?.Gameplay is not {} woods) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await TrunkChecks.Walk(woods,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("TRUNKS failed "+e); Leave(1); }
                return;
            }
            if (feel == "sway")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-sway", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "gfaydark",null,"Sway");
                if (_session?.Gameplay is not {} windyGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await SwayChecks.Run(windyGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("SWAY failed "+e); Leave(1); }
                return;
            }
            if (feel == "textures")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-textures", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "commonlands",null,"Textures");
                if (_session?.Gameplay is not {} textureGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await TextureChecks.Run(textureGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("TEXTURE failed "+e); Leave(1); }
                return;
            }
            if (feel == "epics")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-epics", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(race: RaceId.Human),opts.Zone ?? "commonlands",null,"Epic weapons");
                if (_session?.Gameplay is not {} epicGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await EpicChecks.World(epicGame,_session,null,null,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("EPIC failed "+e); Leave(1); }
                return;
            }
            if (feel == "ring")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-ring", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(),opts.Zone ?? "gfaydark",null,"Target ring");
                if (_session?.Gameplay is not {} ringGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await TargetRingChecks.Run(ringGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("RING failed "+e); Leave(1); }
                return;
            }
            if (feel == "shadow")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-shadow", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(),opts.Zone ?? "commonlands",null,"Shadowed men");
                if (_session?.Gameplay is not {} shadowGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                try { Leave(await ShadowmanChecks.Run(shadowGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                catch (Exception e) { GD.Print("SHADOW failed "+e); Leave(1); }
                return;
            }
            if (feel != "")
            {
                if (feel is "glass" or "tomb" or "relic" or "fearportal" or "glassfire" or "moving" or "sludge" or "ice" or "crystals" or "skybehind") CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-glass", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(),feel is "crystals" ? opts.Zone ?? "crystal" : feel is "floors" ? opts.Zone ?? "freportn" : feel is "banners" or "falls" ? opts.Zone ?? "chardok" : feel is "fire" or "shadows" or "ambience" or "smoke" or "rainbow" or "click" or "kill" or "lava" or "slime" or "sludge" or "liquid" or "waves" or "climbout" or "swimmers" or "jump" ? opts.Zone ?? "gfaydark" : feel is "glass" or "moving" ? opts.Zone ?? "potorment" : feel is "skybehind" ? opts.Zone ?? "fearplane" : feel is "ice" ? opts.Zone ?? "permafrost" : feel is "glassfire" ? opts.Zone ?? "poearthb" : feel is "fearportal" ? opts.Zone ?? "feerrott" : feel is "temple" ? opts.Zone ?? "cazicthule" : feel is "meteorite" ? opts.Zone ?? "burningdread" : feel is "tomb" or "relic" ? opts.Zone ?? "sleeper" : feel is "streams" ? opts.Zone ?? "firiona" : feel is "skylights" ? opts.Zone ?? "hole" : feel is "swim" or "dive" or "water" or "swimpose" ? "butcher" : "gfaydark",null,"Combat checks");
                if (_session?.Gameplay is not {} feelGame) { Leave(1); return; }
                await ToSignal(GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
                if (feel=="dive") { Leave(await CheckDivingAsync() ? 0 : 1); return; }
                if (feel=="water") { await CaptureWaterAsync(feelGame); Leave(0); return; }
                if (feel=="outline") { await CaptureOutlineAsync(feelGame); Leave(0); return; }
                if (feel=="shadows")
                {
                    try { Leave(await LightShadowChecks.Run(feelGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception ex) { GD.Print("SHADOWS FAIL "+ex); Leave(1); }
                    return;
                }
                if (feel=="fire")
                {
                    try { Leave(await FireChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("FIRE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="ambience")
                {
                    try { Leave(await AmbienceChecks.Run(feelGame,_session) ? 0 : 1); }
                    catch (Exception e) { GD.Print("AMBIENCE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="floors")
                {
                    try { Leave(await OpenFloorChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("FLOORS failed "+e); Leave(1); }
                    return;
                }
                if (feel=="banners")
                {
                    try { Leave(await TwoSidesChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("BANNERS failed "+e); Leave(1); }
                    return;
                }
                if (feel=="streams")
                {
                    try { Leave(await StreamChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("STREAMS failed "+e); Leave(1); }
                    return;
                }
                if (feel=="falls")
                {
                    try { Leave(await WaterfallChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("FALLS failed "+e); Leave(1); }
                    return;
                }
                if (feel=="glassfire")
                {
                    try { Leave(await GlassFireChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("GLASSFIRE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="fearportal")
                {
                    try { Leave(await FearPortalChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("FEARPORTAL failed "+e); Leave(1); }
                    return;
                }
                if (feel=="temple")
                {
                    try { Leave(await TempleChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("TEMPLE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="omens")
                {
                    // Pictures of the first, a middle and the last one while they stand, and halfway in.
                    var omens=_session!.Hud.Omen;
                    foreach (int i in new[] { 0, 3, 6 })
                    {
                        omens.Tell(Game.Content.Awakening.Omens[i], i / 6f);
                        omens.JumpForTest(UI.OmenOverlay.ComeSeconds*.45);
                        await CaptureAsync($"omen-{i}-comes", .1);
                        omens.JumpForTest(UI.OmenOverlay.ComeSeconds+1);
                        await CaptureAsync($"omen-{i}");
                        omens.JumpForTest(UI.OmenOverlay.Lasts);
                        for (int f=0;f<3;f++) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    }
                    Leave(0);
                    return;
                }
                if (feel=="relic")
                {
                    Begin(null);
                    try { Leave(await RelicChecks.Alone(this,feelGame) ? 0 : 1); }
                    catch (Exception e) { GD.Print("RELIC failed "+e); Leave(1); }
                    return;
                }
                if (feel=="tomb")
                {
                    try { Leave(await TombChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("TOMB failed "+e); Leave(1); }
                    return;
                }
                if (feel=="meteorite")
                {
                    try { Leave(await MeteoriteChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("METEORITE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="skylights")
                {
                    try { Leave(await SkylightChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("SKYLIGHTS failed "+e); Leave(1); }
                    return;
                }
                if (feel=="moving")
                {
                    try { Leave(await MovingChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("MOVING failed "+e); Leave(1); }
                    return;
                }
                if (feel=="skybehind")
                {
                    try { Leave(await SkyBehindChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("SKYBEHIND failed "+e); Leave(1); }
                    return;
                }
                if (feel=="crystals")
                {
                    try { Leave(await CrystalChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("CRYSTAL failed "+e); Leave(1); }
                    return;
                }
                if (feel=="ice")
                {
                    try { Leave(await IceChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("ICE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="rainbow")
                {
                    try { Leave(await RainbowChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("RAINBOW failed "+e); Leave(1); }
                    return;
                }
                if (feel=="glass")
                {
                    try { Leave(await GlassChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("GLASS failed "+e); Leave(1); }
                    return;
                }
                if (feel=="smoke")
                {
                    try { Leave(await SmokeChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("SMOKE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="liquid")
                {
                    try { Leave(await LiquidChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("LIQUID failed "+e); Leave(1); }
                    return;
                }
                if (feel=="climbout")
                {
                    try { Leave(await ClimbOutChecks.Run(feelGame,_session) ? 0 : 1); }
                    catch (Exception e) { GD.Print("CLIMBOUT failed "+e); Leave(1); }
                    return;
                }
                if (feel=="waves")
                {
                    try { Leave(await WaveChecks.Run(feelGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("WAVES failed "+e); Leave(1); }
                    return;
                }
                if (feel=="sludge")
                {
                    try { Leave(await SludgeChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("SLUDGE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="swimmers")
                {
                    try { Leave(await SwimmerChecks.Run(feelGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("SWIMMER failed "+e); Leave(1); }
                    return;
                }
                if (feel=="slime")
                {
                    try { Leave(await LavaChecks.RunSlime(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("SLIME failed "+e); Leave(1); }
                    return;
                }
                if (feel=="lava")
                {
                    try { Leave(await LavaChecks.Run(feelGame,_session,CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("LAVA failed "+e); Leave(1); }
                    return;
                }
                if (feel=="loot")
                {
                    int wrongs=0;
                    try { await LootWindowChecks.Run(feelGame,_session,(ok,what)=>{ GD.Print($"LOOT {(ok ? "ok  " : "FAIL")} {what}"); if(!ok) wrongs++; },name=>DisplayServer.GetName()=="headless" ? Task.CompletedTask : CaptureAsync(name,.3)); Leave(wrongs==0 ? 0 : 1); }
                    catch (Exception e) { GD.Print("LOOT failed "+e); Leave(1); }
                    return;
                }
                if (feel=="kill")
                {
                    try { Leave(await KillChecks.Run(feelGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("KILL failed "+e); Leave(1); }
                    return;
                }
                if (feel=="click")
                {
                    try { Leave(await ClickChecks.Run(feelGame,_session) ? 0 : 1); }
                    catch (Exception e) { GD.Print("CLICK failed "+e); Leave(1); }
                    return;
                }
                if (feel=="prism")
                {
                    try { Leave(await PrismChecks.Run(feelGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("PRISM failed "+e); Leave(1); }
                    return;
                }
                if (feel=="ghost")
                {
                    try { Leave(await GhostChecks.Run(feelGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("GHOST failed "+e); Leave(1); }
                    return;
                }
                if (feel=="posture")
                {
                    try { Leave(await PostureChecks.Run(feelGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("POSTURE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="footing")
                {
                    try { Leave(await FootingChecks.Run(feelGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("FOOTING failed "+e); Leave(1); }
                    return;
                }
                if (feel=="gait")
                {
                    try { Leave(await GaitChecks.Run(feelGame,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("GAIT failed "+e); Leave(1); }
                    return;
                }
                if (feel=="fall")
                {
                    try { Leave(await FallChecks.Run(this,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("FALL failed "+e); Leave(1); }
                    return;
                }
                if (feel=="levitate")
                {
                    try { Leave(await LevitateChecks.Run(this,_session,DisplayServer.GetName()=="headless" ? null : CaptureAsync) ? 0 : 1); }
                    catch (Exception e) { GD.Print("LEVITATE failed "+e); Leave(1); }
                    return;
                }
                if (feel=="jump")
                {
                    try { Leave(await JumpChecks.Run(this,_session) ? 0 : 1); }
                    catch (Exception e) { GD.Print("JUMP failed "+e); Leave(1); }
                    return;
                }
                if (feel is "swimpose" or "swimraces")
                {
                    Func<string,double,Task>? capture = DisplayServer.GetName()=="headless" ? null : CaptureAsync;
                    try { Leave(await (feel=="swimpose" ? SwimChecks.Pose(feelGame,_session,capture) : SwimChecks.Models(this,_session,capture)) ? 0 : 1); }
                    catch (Exception e) { GD.Print("SWIM failed "+e); Leave(1); }
                    return;
                }
                if (feel=="fx") { await CaptureEffectsAsync(feelGame); Leave(0); return; }
                try { Leave(CombatFeelChecks.Run(feel,feelGame,_session) ? 0 : 1); }
                catch (Exception e) { GD.Print("FEEL failed "+e); Leave(1); }
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SLOPES_ONLY") == "1")
            {
                await StartWorldAsync(opts,false,CreateDefaultDraft(),null,null,"Slope checks");
                if (_session != null)
                    Leave(await SelfTestRunner.CheckSlopes(this,_session) ? 0 : 1);
                return;
            }
            string stairs = OS.GetEnvironment("CAMP_CHECK_STAIRS");
            if (stairs != "")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-stairs", Guid.NewGuid().ToString("N"));
                bool level = true;
                foreach (string code in stairs.Split(','))
                {
                    await StartWorldAsync(opts,false,CreateDefaultDraft(),code,null,"Stair checks");
                    if (_session?.Gameplay == null || _session.ZoneCode != code) { GD.Print($"STAIRS {code} did not load"); Leave(1); return; }
                    level &= await StairChecks.Run(this,_session);
                    _session.DisposeWorld();
                    _session = null;
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                Leave(level ? 0 : 1);
                return;
            }
            string ladders = OS.GetEnvironment("CAMP_CHECK_LADDERS");
            if (ladders != "")
            {
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-ladders", Guid.NewGuid().ToString("N"));
                bool climbed = true;
                foreach (string code in ladders.Split(','))
                {
                    await StartWorldAsync(opts,false,CreateDefaultDraft(race: Enum.TryParse(OS.GetEnvironment("CAMP_CHECK_LADDERS_RACE"),out RaceId climber) ? climber : RaceId.WoodElf),code,null,"Ladder checks");
                    if (_session?.Gameplay == null || _session.ZoneCode != code) { GD.Print($"LADDER FAIL {code} did not load"); Leave(1); return; }
                    climbed &= await LadderChecks.Run(this,_session,DisplayServer.GetName() == "headless" ? null : CaptureAsync);
                    _session.DisposeWorld();
                    _session = null;
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                Leave(climbed ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_COMBAT_ONLY") == "1")
            {
                var errors = CombatEngine.CombatSelfCheck();
                SelfTestRunner.CheckCombatPanels(this, errors);
                var save = new CharacterSave { Draft = CreateDefaultDraft(), Level = 5, Bag = ["test"] };
                save.ApplyDebugDraft(CreateDefaultDraft(ClassId.Bard));
                save.ApplyDebugDraft(CreateDefaultDraft());
                if (save.Bag is not ["test"]) errors.Add("Debug class change lost the original bag.");
                if (OS.GetEnvironment("CAMP_CHECK_DEBUG_TEST") == "1")
                {
                    await StartWorldAsync(opts, false, CreateDefaultDraft(), null, null, "Debug checks");
                    var game = _session!.Gameplay!;
                    game.Escape.Open();
                    game.Escape.SetDebugEnabled(true);
                    game.Escape.Close();
                    var panel = game.DebugTools!;
                    if (!panel.Visible || !_session.Player!.Flying) errors.Add("Debug mode failed to open.");
                    var lists = panel.FindChildren("*","ItemList",true,false).OfType<ItemList>().ToArray();
                    GD.Print($"Debug lists: {lists[0].ItemCount} mobs, {lists[1].ItemCount} zones");
                    int before = game.Actors.ActorCount;
                    lists[0].EmitSignal(ItemList.SignalName.ItemActivated, 0);
                    if (game.Actors.ActorCount != before + 1 || game.Target == null) errors.Add("Debug spawn failed.");
                    game.Escape.SetDebugEnabled(false);
                    if (panel.Visible || _session.Player!.Flying) errors.Add("Debug mode failed to close.");
                    if (game.Target is {} spawned)
                    {
                        var folder = Directory.CreateTempSubdirectory("CampCheck-world-");
                        var victim = game.Content.Npcs.First(n=>n.Def.IsAttackable && n != spawned);
                        game.Content.NotifyNpcKilled(victim.Id);
                        var practice = game.Combat.Mobs.Single(m=>m.DefId==spawned.Id);
                        game.ChatInput("/kill");
                        if(!practice.IsAlive) errors.Add("Debug kill allowed with debug mode off.");
                        practice.Hp = 7;
                        practice.Aggroed = practice.AggroPet = true;
                        practice.Effects.Add(new ActiveEffect { Id="old-dot", HpPerTick=-1, DurationSeconds=12, RemainingSeconds=10 });
                        practice.Effects.Add(new ActiveEffect { Id="probe", RemainingSeconds=9, DurationSeconds=12 });
                        var record = new CharacterSave();
                        record.Capture(_session);
                        if (record.DebugEnabled) errors.Add("Disabled debug mode was saved as enabled.");
                        game.Escape.SetDebugEnabled(true);
                        _session.Player!.DebugSpeed = 32;
                        _session.Player.SetDebugMovement(true,false);
                        game.Escape.Open();
                        record.Capture(_session);
                        record.Write(folder.FullName);
                        record = CharacterSave.Read(folder.FullName).Single();
                        var zone = game.CaptureWorld(record.Id);
                        var chase=zone.Actors[spawned.Id];
                        if(!practice.Aggroed || chase.Aggro || chase.AggroPet || chase.ReturnTo==null)
                            errors.Add("Saving changed live aggro or persisted threat.");
                        // Simulate a chase that ended far from the break point and a long absence.
                        chase.X+=30;
                        if(chase.ReturnTo is {} post) chase.ReturnTo=post with {StartedMs=post.StartedMs-60000};
                        zone.Write(folder.FullName);
                        var originalTimer = victim.RespawnTimer;
                        _session.DisposeWorld();
                        _session = null;
                        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                        await StartWorldAsync(opts,false,record.Draft,zone.Zone,null,"World save check");
                        var restored = _session!.Gameplay!;
                        record.Restore(_session);
                        if (!restored.Escape.DebugEnabled || restored.DebugTools?.Visible != true ||
                            !_session.Player!.DebugMovement || _session.Player.Flying || _session.Player.DebugSpeed != 32)
                            errors.Add("Debug preferences did not survive character reload.");
                        restored.RestoreWorld(folder.FullName,record.Id);
                        var dead = restored.Content.FindNpc(victim.Id);
                        var loadedMob = restored.Combat.Mobs.SingleOrDefault(m=>m.DefId==spawned.Id);
                        if (dead == null || dead.IsAlive || dead.RespawnTimer>originalTimer || dead.RespawnTimer<originalTimer-120 || // It goes on while the zone is not loaded.
                            loadedMob?.Hp!=7 || loadedMob.Effects.SingleOrDefault()?.Id!="probe" ||
                            restored.Actors.ActorCount!=before+1 || Math.Abs(loadedMob.X-spawned.WorldX)>.01f || loadedMob.Aggroed || loadedMob.AggroPet)
                            errors.Add("World round trip lost a death, timer, position, effect or debug spawn.");
                        restored.SelectTargetForTest(spawned.Id);
                        if(loadedMob!=null) loadedMob.DebugUnkillable=true;
                        long xp=restored.Character.Experience;
                        int priorCoins=restored.Combat.CoinsCopper;
                        restored.Loot.Roll=_=>new(42,[new(){Id="bone_chip"}]);
                        restored.ChatInput("/kill");
                        if(loadedMob?.IsAlive!=false || !loadedMob.KillCredited || restored.Character.Experience<=xp ||
                            restored.Combat.CoinsCopper!=priorCoins+42 ||
                            !restored.Loot.Pending.Any(c=>c.Copper==0 && c.Drops.Any(d=>d.Id=="bone_chip")))
                            errors.Add("Debug kill failed to grant normal credit, XP and rolled loot.");
                        if (restored.CaptureWorld(record.Id).Actors.ContainsKey(spawned.Id))
                            errors.Add("A killed debug spawn would return.");
                        File.Delete(Path.Combine(folder.FullName,record.Id+".json"));
                        File.Delete(Path.Combine(folder.FullName,zone.Zone+".json"));
                        folder.Delete();
                    }
                }
                foreach (string error in errors) GD.PrintErr(error);
                GD.Print($"Combat checks: {errors.Count} failures");
                Leave(errors.Count == 0 ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ATTACKS") != "") { Leave(await AttackChecks.RunAsync(this, opts) == 0 ? 0 : 1); return; }
            if (OS.GetEnvironment("CAMP_CHECK_VISITOR") != "")
            {
                Leave(await Visitor.RunAsync(this, () => SelectCharacterAsync(opts)));
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_STRESS") != "")
            {
                Leave(await StressPlayer.RunAsync(this, () => SelectCharacterAsync(opts)));
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_ONLINE_ONLY") != "")
            {
                bool passed = await OnlineChecks.RunAsync(this, () => SelectCharacterAsync(opts), CaptureAsync);
                Leave(passed ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_WORMHOLE") is { Length: > 0 } wormhole)
            {
                WormholeInChecks = true;
                CharacterSave.TestFolder ??= Path.Combine(Path.GetTempPath(), "camp-check-wormhole", Guid.NewGuid().ToString("N"));
                await StartWorldAsync(opts,false,CreateDefaultDraft(ClassId.Druid),opts.Zone ?? "gfaydark",null,"Wormhole checks");
                if (_session?.Gameplay == null) { Leave(1); return; }
                bool passed = false;
                try { passed = await WormholeChecks.Run(this,wormhole); }
                catch (Exception e) { GD.Print("WORMHOLE failed "+e); }
                StopSaving();
                Leave(passed ? 0 : 1);
                return;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") != "")
            {
                bool passed = await SelectChecks.RunAsync(this, () => SelectCharacterAsync(opts), CaptureAsync);
                Leave(passed ? 0 : 1);
                return;
            }
            _loading = new LoadingScreen("SELF TEST");
            AddChild(_loading);
            await SelfTestRunner.RunAsync(this, opts, _loading);
            return;
        }

        if (benchmark)
        {
            await StartWorldAsync(opts, true, null, null, null, "PHASE 0 BENCHMARK");
            return;
        }

        if (opts.SkipMenu)
        {
            await StartWorldAsync(opts, false, CreateDefaultDraft(), null, null, "ENTERING WORLD");
            return;
        }

        await ShowRosterAsync(opts);
    }

    private async Task ShowRosterAsync(CmdLineOptions opts)
    {
        if (opts.VisualTest && OS.GetEnvironment("CAMP_CHECK_GRIP_TEST") == "1")
        {
            await StartWorldAsync(opts, false, CreateDefaultDraft(ClassId.Bard), null, null, "ENTERING WORLD");
            await ToSignal(GetTree().CreateTimer(.35), SceneTreeTimer.SignalName.Timeout);
            var player = _session!.Player!;
            var socket = player.ModelRoot.FindChild("Attach_r_point", true, false) as BoneAttachment3D;
            if (socket?.GetChild<Node3D>(0) is not {} weapon)
            {
                GD.PrintErr("Grip check failed to start.");
                Leave(1);
                return;
            }
            var blade = (Vector3)weapon.GetMeta("eq_blade_dir", Vector3.Up);
            Vector3 BladeAxis() => (player.ModelRoot.GlobalBasis.Inverse() * weapon.GlobalBasis * blade).Normalized();
            var initial = BladeAxis();
            var standing = initial.AngleTo(CampCheck.Player.EqWeaponModels.DesiredBladeDirection)<.32f;
            var attacking = player.PlayOneShot(AvatarAnimState.Attack);
            var grip = weapon.Transform;
            float angle = 0, drift = 0;
            bool stable = true;
            for (int i=0; i<40; ++i)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                angle = Math.Max(angle,initial.AngleTo(BladeAxis()));
                drift = Math.Max(drift,weapon.GlobalPosition.DistanceTo(socket.GlobalPosition));
                stable &= grip.IsEqualApprox(weapon.Transform);
            }
            GD.Print($"Grip check: idle={initial}, swing={Mathf.RadToDeg(angle):F1} degrees, drift={drift:F5} m, local offset stable={stable}");
            var session = _session.Gameplay!;
            session.Character.TakeDamage(session.Character.MaxHp+100);
            bool died = player.IsDead;
            await ToSignal(GetTree().CreateTimer(3.2), SceneTreeTimer.SignalName.Timeout);
            var revived = BladeAxis();
            GD.Print($"Grip after death: died={died} alive={!player.IsDead} axis={revived}, state={player.CurrentState} local stable={grip.IsEqualApprox(weapon.Transform)}");
            Leave(standing && attacking && stable && angle>.05f && drift<.001f && died && !player.IsDead &&
                revived.AngleTo(initial)<.2f ? 0 : 1);
            return;
        }
        if (!opts.VisualTest)
        {
            if (FirstLaunchCheck.Folder != "") _ = FirstLaunchCheck.RunAsync(this);
            if (!await PrepareEverQuestAsync(opts)) return;
            await SelectCharacterAsync(opts);
            return;
        }
        string assetsRoot = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        var menu = new MainMenuScreen(assetsRoot);
        _menu = menu;
        AddChild(menu);
        if (opts.VisualTest)
        {
            try
            {
                await CaptureAsync("title");
                CharacterSave TestSave(string name,ClassId cls,int level,GenderId gender,string zone)
                {
                    var draft=CreateDefaultDraft(cls);
                    draft.Name=name;
                    draft.Gender=gender;
                    var state=new CharacterState(draft);
                    state.SetEquipmentSet(Game.Items.GearTier.Starter);
                    return new CharacterSave {Draft=draft,Level=level,Zone=zone,Gear=new(state.EquippedItemIds)};
                }
                var saves=new[]{
                    TestSave("Aria",ClassId.Bard,5,GenderId.Female,"gfaydark"),
                    TestSave("Rowan",ClassId.Warrior,12,GenderId.Male,"felwithea"),
                    TestSave("Elowen",ClassId.Druid,3,GenderId.Female,"gfaydark")
                };
                var previewRoster=new MainMenuScreen(assetsRoot,saves);
                AddChild(previewRoster);
                await CaptureAsync("character-select",.45);
                previewRoster.FindChild("Character1",true,false).EmitSignal(BaseButton.SignalName.Pressed);
                await CaptureAsync("character-select-second",.25);
                previewRoster.FindChild("EnterWorld",true,false).EmitSignal(BaseButton.SignalName.Pressed);
                if(previewRoster.SelectedSave!=saves[1])throw new InvalidOperationException("Roster selected the wrong character.");
                previewRoster.Hide();
                previewRoster.QueueFree();
                menu.ShowCreation();
                var preview = CreateDefaultDraft(ClassId.Bard);
                preview.Gender=GenderId.Female;
                preview.FaceIndex=1;
                preview.Name="Aria";
                preview.SetBonus(StatId.Stamina,0);
                preview.SetBonus(StatId.Dexterity,10);
                preview.SetBonus(StatId.Charisma,10);
                if(CharacterCreationRules.GetAvailableDeities(preview.Race,preview.Class).Contains(DeityId.Tunare)) preview.Deity=DeityId.Tunare;
                menu.SetDraft(preview);
                await CaptureAsync("creation", 1);
                menu.SetDraft(CreateDefaultDraft(ClassId.Bard));
                await CaptureAsync("creation-male",.2);
                menu.QueueFree();
                _menu = null;
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                await StartWorldAsync(opts, false, CreateDefaultDraft(ClassId.Bard), null, null, "ENTERING WORLD");
                if (_session?.Gameplay == null || _loading != null)
                    throw new InvalidOperationException("Gameplay failed to start.");
                await CaptureAsync("world", 8);
                GD.Print(_session.Gameplay.Telemetry.FormatLines());
                GD.Print($"Floor candidates: {_session.FloorCandidates} / {_session.FloorSamples}");
                _session.Gameplay.Escape.Open();
                await CaptureAsync("escape");
                _session.Gameplay.Escape.OpenOptions();
                _session.Gameplay.Escape.SelectTab("gameplay");
                await CaptureAsync("settings");
                _session.Gameplay.Escape.Close();
                _session.Gameplay.Sheet.Open();
                await CaptureAsync("character");
                Vector2 Hover(Control button)
                {
                    var point=button.GetGlobalRect().GetCenter();
                    GetViewport().PushInput(new InputEventMouseMotion { Position=point,GlobalPosition=point },true);
                    return point;
                }
                void CheckHover(Vector2 pointer,Rect2? bounds)
                {
                    GD.Print($"Hover point {pointer} tooltip {bounds}");
                    if(bounds is not {} rect || Math.Min(Math.Abs(rect.Position.X-pointer.X),Math.Abs(rect.End.X-pointer.X))>32
                        || !GetViewport().GetVisibleRect().Encloses(rect))
                        throw new InvalidOperationException("Tooltip missing, clipped or detached from pointer.");
                }
                var itemPoint=Hover(_session.Gameplay.Sheet.EquipmentButton(Game.Items.EquipSlot.MainHand));
                CheckHover(itemPoint,_session.Gameplay.Sheet.ItemTipBounds);
                await CaptureAsync("item-tooltip",.2);
                GetViewport().PushInput(new InputEventMouseMotion {Position=Vector2.One,GlobalPosition=Vector2.One},true);
                _session.Gameplay.Sheet.Doll.AdjustZoom(6);
                await CaptureAsync("sheet-face",.25);
                _session.Gameplay.Sheet.Close();
                _session.Gameplay.Sheet.Open();
                GD.Print($"Equipped surfaces: player={_session.Gameplay.Equipment.ArmorTextureCount} preview={_session.Gameplay.Sheet.Doll.TintedSurfaceCount}");
                foreach(var id in _session.Gameplay.Character.EquippedItemIds.Values) _session.Gameplay.Character.Inventory.Keep(id);
                _session.Gameplay.Character.SetEquipmentSet(CampCheck.Game.Items.GearTier.BestInSlot);
                await CaptureAsync("outfit");
                GD.Print($"Equipped surfaces: player={_session.Gameplay.Equipment.ArmorTextureCount} preview={_session.Gameplay.Sheet.Doll.TintedSurfaceCount}");
                _session.Gameplay.Sheet.Close();
                await CaptureAsync("world-outfit");
                var gs = _session.Gameplay;
                gs._UnhandledInput(new InputEventKey { Keycode = Key.V, PhysicalKeycode = Key.V, Pressed = true });
                if (!gs.SpellBook.IsOpen || !gs.SpellBook.GetNode<Control>("SpellBookRoot").IsVisibleInTree())
                    throw new InvalidOperationException("V did not open the spell book.");
                gs.Character.SetLevel(5);
                ProgressionHelper.LearnAutoAbilities(gs.Character);
                gs.SpellBook.Close();
                gs.SpellBook.Open();
                await CaptureAsync("spellbook");
                var spellPoint=Hover(gs.SpellBook.EntryForTest(5));
                CheckHover(spellPoint,gs.SpellBook.TipBounds);
                await CaptureAsync("spell-tooltip",.25);
                var rowRect=gs.SpellBook.EntryForTest(5).GetGlobalRect();
                var moved=spellPoint+Vector2.Right*rowRect.Size.X*.42f;
                GetViewport().PushInput(new InputEventMouseMotion { Position=moved,GlobalPosition=moved },true);
                CheckHover(moved,gs.SpellBook.TipBounds);
                void Pointer(Vector2 p,bool down,MouseButton button=MouseButton.Left)
                {
                    GetViewport().PushInput(new InputEventMouseButton {Position=p,GlobalPosition=p,ButtonIndex=button,Pressed=down,
                        ButtonMask=down?(button==MouseButton.Left?MouseButtonMask.Left:MouseButtonMask.Right):0},true);
                }
                void Drag(Vector2 from,Vector2 to)
                {
                    GetViewport().PushInput(new InputEventMouseMotion { Position=from,GlobalPosition=from },true);
                    Pointer(from,true);
                    foreach(float part in new[]{.1f,.6f,1f})
                    {
                        var pos=from.Lerp(to,part);
                        GetViewport().PushInput(new InputEventMouseMotion { Position=pos,GlobalPosition=pos,Relative=(to-from)*.2f,ButtonMask=MouseButtonMask.Left },true);
                    }
                    Pointer(to,false);
                }
                var barSlot=gs.ActionBar.SlotButtonForTest(4);
                var to=barSlot.GetGlobalRect().GetCenter();
                Drag(spellPoint,to);
                await CaptureAsync("hotbar",.25);
                GD.Print($"Hotbar assignment: {gs.ActionBar.Snapshot()[0].Slots[4]}, movement: {_session.Player!.InputEnabled}");
                Hover(gs.ActionBar.SlotButtonForTest(0));
                Hover(barSlot);
                CheckHover(to,gs.ActionBar.TooltipBounds);
                await CaptureAsync("hotbar-tooltip",.2);
                var bars=gs.ActionBar;
                var frame=barSlot.GetParent<Control>();
                Vector2 Slot(int index,int bar=0)=>bars.SlotButtonForTest(index,bar).GetGlobalRect().GetCenter();
                void Right(Vector2 p)
                {
                    GetViewport().PushInput(new InputEventMouseMotion {Position=p,GlobalPosition=p},true);
                    Pointer(p,true,MouseButton.Right);
                    Pointer(p,false,MouseButton.Right);
                }
                void Click(Control target)
                {
                    var point=Hover(target);
                    Pointer(point,true);
                    Pointer(point,false);
                }
                var menuPanel=bars.MenuForTest;
                if(bars.Snapshot()[0].Slots[4]!="bard_selos_accelerando" || !_session.Player.InputEnabled)
                    throw new InvalidOperationException("Spell assignment or movement with book open failed.");
                Right(to);
                if(menuPanel.IsVisibleInTree() || !string.IsNullOrEmpty(bars.Snapshot()[0].Slots[4]))
                    throw new InvalidOperationException("Right-click did not clear the slot.");
                Drag(spellPoint,to);
                bool Aligned(Rect2 r)=>new[]{r.Position.X,r.Position.Y,r.End.X,r.End.Y}
                    .All(v=>Math.Abs(v-UiEditController.Snap(v))<.01f);
                void ViewMode(HotbarView mode)
                {
                    Right(Slot(10));
                    Click(menuPanel.GetNode<Button>("Spacing"+mode));
                    if(bars.Snapshot()[0].View!=mode || !Aligned(frame.GetGlobalRect()))
                        throw new InvalidOperationException("Hotbar view or grid failed for "+mode);
                }
                var normalWidth=frame.GetGlobalRect().Size.X;
                ViewMode(HotbarView.Comfortable);
                if(frame.GetGlobalRect().Size.X<=normalWidth)throw new InvalidOperationException("Comfortable spacing missing.");
                await CaptureAsync("comfortable",.2);
                ViewMode(HotbarView.Default);
                var start=frame.GetGlobalRect();
                Drag(start.Position+new Vector2(5,5),start.Position+new Vector2(172,19));
                Drag(Slot(10),Slot(10)+new Vector2(-43,-22));
                var placed=frame.GetGlobalRect();
                GD.Print($"Hotbar resized and moved {start} to {placed}");
                if(placed.Size.X>=start.Size.X || !Aligned(placed) || placed.Position.Y>=start.Position.Y)
                    throw new InvalidOperationException("Bar resize or snap failed.");
                ViewMode(HotbarView.Compact);
                Hover(barSlot);
                bars._Process(0);
                if(!bars.ShowingExtension(0) || Math.Abs(bars.SlotButtonForTest(0).GetGlobalRect().End.X-bars.SlotButtonForTest(1).GetGlobalRect().Position.X)>.01f)
                    throw new InvalidOperationException("Compact hover or icon spacing failed.");
                await CaptureAsync("compact-hover",.25);
                Hover(barSlot);
                bars._Process(0);
                var compact=frame.GetGlobalRect();
                var side=compact.Position+new Vector2(-9,compact.Size.Y/2);
                Drag(side,side+new Vector2(32,-22));
                if(frame.GetGlobalRect().Position==compact.Position || !Aligned(frame.GetGlobalRect()))
                    throw new InvalidOperationException("Compact side drag failed.");
                Right(Slot(10));
                await CaptureAsync("hotbar-menu",.2);
                if(!menuPanel.IsVisibleInTree() || !menuPanel.GetChild<Button>(-1).Disabled)
                    throw new InvalidOperationException("Last bar delete should be disabled.");
                Click(menuPanel.GetChild<Button>(0));
                Hover(barSlot);
                await CaptureAsync("compact-locked",.2);
                if(bars.ShowingExtension(0))throw new InvalidOperationException("Locked bar expanded.");
                if(!bars.Snapshot()[0].Locked)throw new InvalidOperationException("Lock failed.");
                Right(Slot(10));
                Click(menuPanel.GetChild<Button>(1));
                if(bars.PageCount!=2 || bars.Snapshot()[1].Scale!=bars.Snapshot()[0].Scale || bars.Snapshot()[1].View!=HotbarView.Compact || !bars.Snapshot()[1].Locked)
                    throw new InvalidOperationException("New hotbar scale failed.");
                var beforeSwap=bars.Snapshot()[0].Slots[0];
                Drag(Slot(4),Slot(0));
                if(bars.Snapshot()[0].Slots[4]!=beforeSwap || bars.Snapshot()[0].Slots[0]!="bard_selos_accelerando")
                    throw new InvalidOperationException("Occupied slot swap failed.");
                Drag(Slot(0),Slot(4));
                Drag(Slot(4),Slot(6));
                Drag(Slot(6),Slot(2,1));
                await CaptureAsync("stacked-bars",.2);
                if(bars.Snapshot()[1].Slots[2]!="bard_selos_accelerando" || !string.IsNullOrEmpty(bars.Snapshot()[0].Slots[6]))
                    throw new InvalidOperationException("Slot transfer failed.");
                Drag(Slot(2,1),new Vector2(450,700));
                if(!string.IsNullOrEmpty(bars.Snapshot()[1].Slots[2]))throw new InvalidOperationException("Drop outside failed.");
                Drag(spellPoint,Slot(4));
                if(bars.Snapshot()[0].Slots[4]!="bard_selos_accelerando")
                    throw new InvalidOperationException("Assignment to position-locked hotbar failed.");
                bars.DeleteBar(1);
                bars.DeleteBar(0);
                if(bars.PageCount!=1)throw new InvalidOperationException("Last bar removed.");
                void ToggleWindow(Key key)=>gs._UnhandledInput(new InputEventKey {Keycode=key,PhysicalKeycode=key,Pressed=true});
                ToggleWindow(Key.E);
                ToggleWindow(Key.J);
                ToggleWindow(Key.M);
                if(!gs.Sheet.IsOpen || !gs.Journal.IsOpen || !gs.SpellBook.IsOpen || !_session.Hud.WorldMapVisible)
                    throw new InvalidOperationException("Opening a window closed another.");
                ToggleWindow(Key.M);
                await CaptureAsync("windows",.25);
                ToggleWindow(Key.E);
                ToggleWindow(Key.J);
                var panel=gs.SpellBook.GetNode<Control>("SpellBookRoot").GetChild<Control>(0);
                var initial=panel.GetGlobalRect();
                var footer=initial.End-new Vector2(160,20);
                Drag(footer,footer+new Vector2(160,36));
                var corner=panel.GetGlobalRect().End-new Vector2(5,5);
                Drag(corner,corner+new Vector2(132,110));
                if(!Aligned(panel.GetGlobalRect()) || panel.GetGlobalRect().Size.X<=initial.Size.X || panel.GetGlobalRect().Position.X<initial.Position.X+100)
                    throw new InvalidOperationException("Window drag or resize failed.");
                GD.Print("Hotbar transfers, grid, stacked windows and drag/resize passed.");
                await CaptureAsync("resized-book",.2);
                gs.SpellBook.SetNameFilterForTest("Chant of Battle");
                gs.SpellBook.SetLevelRangeForTest(1, 3);
                gs.SpellBook.SetCategoryForTest("Buff");
                if (gs.SpellBook.FilteredCount != 1) throw new InvalidOperationException("Spell filter failed");
                gs.SpellBook.SetLevelRangeForTest(2, 10);
                if (gs.SpellBook.FilteredCount != 0) throw new InvalidOperationException("Level range failed");
                gs.SpellBook.Close();
                foreach(var quest in gs.Content.Zone.Quests) gs.Content.Quests.AcceptQuest(quest);
                gs.Content.Quests.NotifyKill("mob_gfay_orc_hatchetman",2);
                gs.Journal.Open();
                await CaptureAsync("journal",.35);
                gs.Journal.Close();
                var npc = gs.Content.Npcs.FirstOrDefault(n => n.Def.ModelCode == "skeleton");
                if (npc != null)
                {
                    gs.SelectTargetForTest(npc.Id);
                    await CaptureAsync("target", .25);
                    var camera = new Camera3D { Fov = 45 };
                    AddChild(camera);
                    camera.MakeCurrent();
                    gs.ActionBar.Hide();
                    _session.Hud.Hide();
                    var center = gs.Actors.GetActorCenter(npc);
                    camera.GlobalPosition = center + new Vector3(2.5f, .35f, 2.5f);
                    camera.LookAt(center);
                    await CaptureAsync("idle", .15);
                    if (!gs.Actors.PlayOneShot(npc.Id, AvatarAnimState.Attack))
                        throw new InvalidOperationException("No attack animation.");
                    await CaptureAsync("attack", .32);
                    camera.GlobalPosition = center + new Vector3(3.2f, .65f, 3.2f);
                    camera.LookAt(center + Vector3.Up*.42f);
                    gs.Feedback.Play(AbilityDatabase.Get("bard_chant_of_battle")!, gs.Combat.Target, false);
                    gs.Feedback.Float(gs.Combat.Target, "DoT", -14);
                    gs.Feedback.Float(gs.Combat.Target, "Miss", 0);
                    await CaptureAsync("combat", .27);
                    GD.Print($"Matched FX {gs.Feedback.Matches}, emitters {gs.Feedback.ParticlesStarted}, labels {gs.Feedback.TextCount}");
                    GD.Print($"Swing poses: {gs.Actors.SwingPoses}, clip attacks: {gs.Actors.NativeAttacks}, fallback attacks: {gs.Actors.FallbackAttacks}");
                    camera.QueueFree();
                }
                var record = new CharacterSave();
                record.Capture(_session);
                string folder = Path.Combine(Path.GetTempPath(), "camp-check-" + record.Id);
                record.Write(folder);
                record.Write(folder);
                var loaded = CharacterSave.Read(folder).Single();
                File.Delete(Path.Combine(folder, record.Id + ".json"));
                File.Delete(Path.Combine(folder, record.Id + ".json.bak"));
                Directory.Delete(folder);
                _session.DisposeWorld();
                _session = null;
                var roster = new MainMenuScreen(assetsRoot, [loaded]);
                AddChild(roster);
                await CaptureAsync("roster");
                roster.QueueFree();
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                await StartWorldAsync(opts, false, loaded.Draft, loaded.Zone, null, "ENTERING WORLD");
                loaded.Restore(_session!);
                var check = new CharacterSave();
                check.Capture(_session!);
                if (check.Hotbars[0].View!=HotbarView.Compact || !check.Hotbars[0].Locked || !check.Bag.SequenceEqual(record.Bag) || check.Draft.Name != record.Draft.Name || check.Zone != record.Zone || check.Level != record.Level
                    || !check.Hotbars.SelectMany(b=>b.Slots).SequenceEqual(record.Hotbars.SelectMany(b=>b.Slots)) || !check.Gear.OrderBy(x=>x.Key).SequenceEqual(record.Gear.OrderBy(x=>x.Key)))
                    throw new InvalidOperationException("Character round trip failed");
                GD.Print("Character round trip passed");
                Leave(0);
            }
            catch (Exception ex)
            {
                GD.PrintErr("Visual test failed: " + ex);
                Leave(1);
            }
            return;
        }
    }

    /// <summary>The player's own swimming, with real physics frames.</summary>
    private async Task<bool> CheckDivingAsync()
    {
        var player = _session!.Player!;
        var (bed, surface) = CombatFeelChecks.DeepWater(_session);
        int failures = 0;
        void Check(bool ok, string text) { GD.Print($"FEEL {(ok ? "ok  " : "FAIL")} {text}"); if (!ok) failures++; }
        async Task Wait(double seconds) => await ToSignal(GetTree().CreateTimer(seconds),SceneTreeTimer.SignalName.Timeout);
        var splashes = _session.Gameplay!.GetNode<CombatSounds>("CombatSounds").Splashes!;
        player.TeleportTo(new Vector3(bed.X,surface+4,bed.Z));
        player.SetTestInput(Vector2.Zero);
        await Wait(3);
        Check(splashes.Falls==1 && Math.Abs(splashes.Last.Y-surface)<.2f,$"{splashes.Falls} splash on falling in, {splashes.Last.Y-surface:F2} m off the surface");
        float rest = player.GlobalPosition.Y;
        Check(player.IsSwimming && rest<surface-.5f && rest>bed.Y+2,$"fell in and floats {surface-rest:F1} m down, bed {surface-bed.Y:F0} m");
        foreach (float height in new[] { 1.5f, 15f, 60f, 150f })
        {
            player.TeleportTo(new Vector3(bed.X,surface+height,bed.Z));
            await Wait(MathF.Max(MathF.Sqrt(height/12), height/PlayerController.MaxFallSpeed+.7f)+1.5);
            float deep = surface-player.GlobalPosition.Y;
            Check(player.IsSwimming && deep is > 1 and < 4,$"a {height:F0} m fall ends {deep:F1} m down");
        }
        rest = player.GlobalPosition.Y;
        await Wait(1);
        Check(Math.Abs(player.GlobalPosition.Y-rest)<.05f,"holds its depth");
        player.SetTestInput(Vector2.Zero,false,true);
        float high = player.GlobalPosition.Y;
        await Wait(1);
        Check(high-player.GlobalPosition.Y is > 3f and < 4.4f,$"Shift dives {high-player.GlobalPosition.Y:F1} m in 1 s");
        player.SetTestInput(Vector2.Zero,true);
        await Wait(4);
        float top = surface-player.GlobalPosition.Y;
        Check(player.IsSwimming && top/player.VisualHeightMeters is > .5f and < .65f,$"rises to the surface and stops {top:F1} m down");
        float before = player.GlobalPosition.Y;
        await Wait(1);
        Check(Math.Abs(player.GlobalPosition.Y-before)<.1f,"does not bob or leap at the surface");
        player.SetTestInput(new Vector2(0,1));
        var from = player.GlobalPosition;
        await Wait(2);
        float speed = from.DistanceTo(player.GlobalPosition)/2;
        int strokes = splashes.StepSounds;
        await Wait(5);
        Check(splashes.StepSounds-strokes is 2 or 3,$"{splashes.StepSounds-strokes} sounds in 5 s of swimming at the surface");
        Check(speed is > 3.2f and < 4.1f && player.CurrentState==AvatarAnimState.Swim,$"swims at {speed:F1} m/s, {player.CurrentState}");
        // Wade: out of swimming depth, a splash for each stride and none while standing.
        var (shallow, along) = CombatFeelChecks.Shallows(_session);
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(shallow+Vector3.Up*.05f);
        await Wait(1);
        int steps = splashes.Steps, falls = splashes.Falls;
        await Wait(1);
        Check(splashes.Steps==steps && !player.IsSwimming,"stands quietly in the shallows");
        _session.CameraRig.AddYaw(MathF.Atan2(-along.X,-along.Z)-_session.CameraRig.Yaw);
        player.SetTestInput(new Vector2(0,1));
        int before2 = splashes.StepSounds;
        await Wait(.8);
        int ran = splashes.Steps-steps;
        Check(splashes.StepSounds-before2==ran,"every step in the shallows is heard");
        Check(ran is >= 2 and <= 6 && splashes.Falls==falls && Math.Abs(splashes.Last.Y-surface)<.2f,$"{ran} splashes in 0.8 s of running, {splashes.Last.Y-surface:F2} m off the surface");
        player.TeleportTo(shallow+Vector3.Up*.05f);
        player.SetTestInput(Vector2.Zero);
        await Wait(.5);
        steps = splashes.Steps;
        player.SetTestInput(new Vector2(0,1),false,true);
        await Wait(2);
        Check(splashes.Steps-steps is >= 2 and <= 7,$"{splashes.Steps-steps} splashes in 2 s of walking");
        // Someone else falling in.
        var game = _session.Gameplay!;
        var diver = CombatFeelChecks.Spawn(game,new Vector3(bed.X,surface+3,bed.Z),"orc");
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(new Vector3(bed.X+5,surface-1,bed.Z));
        await Wait(.3);
        falls = splashes.Falls;
        for (int i=0; i<40; i++) { diver.WorldY -= .15f; await ToSignal(GetTree(),SceneTree.SignalName.PhysicsFrame); }
        Check(splashes.Falls==falls+1,$"{splashes.Falls-falls} splash for a falling orc");
        player.TeleportTo(_session.PlayerSpawn);
        await Wait(1.5);
        Check(!player.IsSwimming,"walks again on land");
        GD.Print($"FEEL dive: {failures} failures");
        return failures == 0;
    }

    private async Task CaptureWaterAsync(GameplaySession game)
    {
        var player = _session!.Player!;
        var (bed, surface) = CombatFeelChecks.DeepWater(_session);
        game.ActionBar.Hide();
        game.Chat.Hide();
        _session.Hud.Hide();
        player.InputEnabled = false;
        player.TeleportTo(new Vector3(bed.X,surface-.38f,bed.Z));
        var camera = new Camera3D { Fov = 68, Far = 1800 };
        AddChild(camera);
        camera.MakeCurrent();
        async Task Shot(string name, Vector3 at, Vector3 look)
        {
            camera.GlobalPosition = at;
            camera.LookAt(look);
            await CaptureAsync("water-"+name,1.2);
        }
        // Side on, level with the water: treading and swimming after holding Space.
        player.SetTestInput(Vector2.Zero,true);
        await ToSignal(GetTree().CreateTimer(2),SceneTreeTimer.SignalName.Timeout);
        foreach (var (name, move) in new[] { ("tread",Vector2.Zero), ("stroke",new Vector2(0,1)) })
        {
            player.SetTestInput(move,true);
            await ToSignal(GetTree().CreateTimer(.7),SceneTreeTimer.SignalName.Timeout);
            var swimmer = player.GlobalPosition;
            GD.Print($"FEEL {name}: feet {surface-swimmer.Y:F2} m under, height {player.VisualHeightMeters:F2}");
            camera.GlobalPosition = new Vector3(swimmer.X,surface+.9f,swimmer.Z)+_session.CameraRig.Camera.GlobalBasis.X*3.5f;
            camera.LookAt(new Vector3(swimmer.X,surface-.2f,swimmer.Z));
            await CaptureAsync("water-"+name,.05);
        }
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(new Vector3(bed.X,surface-.38f,bed.Z));
        var body = player.GlobalPosition;
        await Shot("surface",body+new Vector3(4,3.2f,4),body+Vector3.Up);
        await Shot("below",new Vector3(body.X+3,surface-2.5f,body.Z+3),body+Vector3.Up*.7f);
        await Shot("up",new Vector3(body.X+2,surface-6,body.Z+2),body+Vector3.Up);
        // Look for a beach: the closest dry ground, seen from over the water and from the land.
        Vector3? shore = null;
        for (float r=10; r<900 && shore==null; r+=4)
            for (int a=0; a<32 && shore==null; a++)
            {
                var p = bed + Vector3.Forward.Rotated(Vector3.Up,a*Mathf.Pi/16)*r;
                if (!_session.Map.Contains(p.X,p.Z)) continue;
                float y = _session.Map.SampleHeight(p.X,p.Z,float.NaN);
                if (y>surface+.4f && y<surface+3) shore = new(p.X,y,p.Z);
            }
        if (shore is not {} beach) throw new InvalidOperationException("No shore");
        var out_ = (bed-beach) with { Y=0 };
        out_ = out_.Normalized();
        await Shot("shore",beach+out_*14+Vector3.Up*3.5f,beach);
        await Shot("beach",beach-out_*4+Vector3.Up*3,beach+out_*20);
        await Shot("wide",beach+Vector3.Up*22-out_*10,beach+out_*60);
        // The moment after falling in, and a run through the shallows.
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(new Vector3(bed.X,surface+3,bed.Z));
        camera.GlobalPosition = new Vector3(bed.X+4,surface+2,bed.Z+4);
        camera.LookAt(new Vector3(bed.X,surface+.4f,bed.Z));
        await CaptureAsync("water-fall",.95);
        await CaptureAsync("water-fall2",.45);
        var (shallow, along) = CombatFeelChecks.Shallows(_session);
        _session.CameraRig.AddYaw(MathF.Atan2(-along.X,-along.Z)-_session.CameraRig.Yaw);
        player.TeleportTo(shallow+Vector3.Up*.05f);
        var middle = shallow+along*3.5f;
        camera.GlobalPosition = middle+along.Rotated(Vector3.Up,Mathf.Pi/2)*4+Vector3.Up*2.2f+along*1.5f;
        camera.LookAt(middle+Vector3.Up*.6f);
        await ToSignal(GetTree().CreateTimer(.6),SceneTreeTimer.SignalName.Timeout);
        player.SetTestInput(new Vector2(0,1));
        await CaptureAsync("water-wade",.62);
        player.SetTestInput(Vector2.Zero);
        _session.Hud.Show();
        game.Escape.Open();
        game.Escape.OpenOptions();
        game.Escape.SelectTab("audio");
        await CaptureAsync("audio-settings",.5);
    }

    /// <summary>The zone's own orc, up close, and the place where debug travel arrives.</summary>
    private async Task CaptureOrcAsync(GameplaySession game)
    {
        await CaptureAsync("butcher-arrival");
        var orc = game.Content.Npcs.First(n => n.Def.ModelCode == "orc");
        var camera = new Camera3D { Fov = 45 };
        AddChild(camera);
        camera.MakeCurrent();
        camera.GlobalPosition = new Vector3(orc.WorldX + 3, orc.WorldY + 2, orc.WorldZ + 3);
        camera.LookAt(new Vector3(orc.WorldX, orc.WorldY + 1, orc.WorldZ));
        await CaptureAsync("butcher-orc");
        camera.QueueFree();
    }

    /// <summary>One picture for each differently divided particle sheet, to spot tiling or upside down art.</summary>
    /// <summary>A targeted dragon with the player and another mob in front, then both behind it.</summary>
    private async Task CaptureOutlineAsync(GameplaySession game)
    {
        var player = _session!.Player!;
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        var settings = new GameSettings(false) { OutlineTargets = true };
        settings.Outline.MatchCon = false;
        settings.Outline.Tint = Colors.Lime;
        settings.Outline.Glow = 60;
        game.Actors.ConfigureMarker(settings, game.Character);
        var camera = new Camera3D { Fov = 60 };
        AddChild(camera);
        camera.MakeCurrent();
        game.ActionBar.Hide();
        game.Chat.Hide();
        _session.Hud.Hide();
        // A routed spawn on the forest floor has open ground around it.
        var guide = game.Content.Npcs.Where(n => n.Route?.Points.Count > 3 && n.WorldY < 12).MaxBy(n => n.Route!.Points.Count)!;
        player.TeleportTo(new Vector3(guide.WorldX, guide.WorldY, guide.WorldZ));
        var feet = player.GlobalPosition;
        SpawnedNpc Place(string model, float feetTall, Vector3 at) => game.SpawnForTest(new NpcDef
        {
            Id = "outline_" + model, Name = model, Kind = NpcKind.Mob, IsAttackable = true, ModelCode = model,
            Level = 5, HeightFeet = feetTall, MaxHp = 100, AttackDelaySeconds = 2, RespawnSeconds = float.PositiveInfinity,
            OffsetX = at.X - game.Content.OriginX, OffsetZ = at.Z - game.Content.OriginZ, GroundHintY = at.Y
        });
        var space = GetViewport().World3D.DirectSpaceState;
        float Open(Vector3 way)
        {
            var from = feet + Vector3.Up * 1.5f;
            var hit = space.IntersectRay(PhysicsRayQueryParameters3D.Create(from, from + way * 40, 1));
            return hit.Count == 0 ? 40 : from.DistanceTo((Vector3)hit["position"]);
        }
        var way = Enumerable.Range(0,24).Select(i => Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Pi / 12))
            .MaxBy(d => Math.Min(Open(d), 14) + Math.Min(Open(-d), 14));
        var side = way.Cross(Vector3.Up);
        var dragon = Place("dra", 20, feet + way * 4);
        Place("orc", 6, feet + way + side * 1.8f);
        game.Actors.SetTarget(dragon);
        async Task Shoot(string name, Vector3 from)
        {
            camera.GlobalPosition = from;
            camera.LookAt(feet + way * 2 + Vector3.Up * 1.4f);
            await CaptureAsync(name);
        }
        await Shoot("outline-front", feet - way * 5 + Vector3.Up * 2.6f);
        await Shoot("outline-close", feet - way * 2.5f + Vector3.Up * 2 - side * .8f);
        await Shoot("outline-behind", feet + way * 14 + Vector3.Up * 3);
        await Shoot("outline-side", feet + way * 2 + side * 11 + Vector3.Up * 3);
    }

    /// <summary>The zone's dragon or giant beside the player, or rows of creatures in an open zone.</summary>
    private async Task CaptureSizesAsync(GameplaySession game)
    {
        var player = _session!.Player!;
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        var camera = new Camera3D { Fov = 55, Far = 600 };
        AddChild(camera);
        camera.MakeCurrent();
        game.ActionBar.Hide();
        game.Chat.Hide();
        _session.Hud.Hide();
        var space = GetViewport().World3D.DirectSpaceState;
        float Open(Vector3 from, Vector3 way, float reach = 40)
        {
            var hit = space.IntersectRay(PhysicsRayQueryParameters3D.Create(from, from + way * reach, 1));
            return hit.Count == 0 ? reach : from.DistanceTo((Vector3)hit["position"]);
        }
        Vector3 Floor(Vector3 at) => new(at.X, _session.ClosestFloor(at.X, at.Z, at.Y, 6f, at.Y), at.Z);
        static Vector3 At(SpawnedNpc n) => new(n.WorldX, n.WorldY, n.WorldZ);
        string zone = _session.ZoneCode;
        if (game.Content.Npcs.FirstOrDefault(n => n.Name is "Lord Nagafen" or "Lady Vox" or "Cazic Thule" or "Innoruuk") is { } boss)
        {
            var heart = game.Actors.GetActorCenter(boss);
            var ways = Enumerable.Range(0,24).Select(i => Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Pi / 12)).OrderByDescending(d => Open(heart, d)).ToArray();
            var away = ways[0];
            player.TeleportTo(Floor(At(boss) + away * Math.Min(9, Open(heart, away) * .5f)));
            for (int i = 0; i < 2; i++)
            {
                float back = Math.Min(24, Open(heart, ways[i * 3]) - .6f);
                camera.GlobalPosition = heart + ways[i * 3] * back;
                camera.LookAt(heart - Vector3.Up);
                await CaptureAsync($"size-{zone}-{i + 1}");
            }
            camera.QueueFree();
            return;
        }
        // The most level open ground near a spawn.
        Vector3 Spread(Vector3 at) { float low = 9e9f, high = -9e9f; for (int i = 0; i < 12; i++) { float y = _session.Map.SampleHeight(at.X + 12 * MathF.Cos(i * Mathf.Pi / 6), at.Z + 12 * MathF.Sin(i * Mathf.Pi / 6), at.Y); low = MathF.Min(low, y); high = MathF.Max(high, y); } return new(high - low, 0, 0); }
        var spot = game.Content.Npcs.Select(At).Where(p => Open(p + Vector3.Up * 2, Vector3.Forward) > 30 && Open(p + Vector3.Up * 2, Vector3.Right) > 25 && Open(p + Vector3.Up * 2, Vector3.Left) > 25 && Open(p + Vector3.Up * 2, Vector3.Back) > 35).MinBy(p => Spread(p).X);
        foreach (var npc in game.Content.Npcs.Where(n => At(n).DistanceTo(spot) < 60).ToArray()) npc.IsAlive = false;
        (string Name, (string Model, float Size, float Room)[] Row, float Back)[] rows =
        [
            ("people", [("gnm",3,1.6f),("hof",3.5f,1.6f),("dwm",4,1.7f),("elf",5,1.7f),("dam",5,1.7f),("haf",5.5f,1.8f),("hum",6,1.9f),("erf",6,1.9f),("bam",7,2.1f),("trm",8,2.4f),("ogm",9,2.6f)], 13),
            ("small", [("rat",2,1.8f),("sna",3,3),("bet",3,2.5f),("spi",3,2.5f),("wol",4,2.5f),("bat",3,3),("bea",5,3.5f),("all",6,3),("lim",6,3),("gor",7,3)], 14),
            ("large", [("gol",9,4),("min",9,4),("mam",14,8),("gri",8,6),("dra",6,17),("tre",20,9),("gia",24,8)], 38),
        ];
        foreach (var (name, row, back) in rows)
        {
            float wide = row.Sum(r => r.Room), x = -wide / 2;
            var placed = new List<SpawnedNpc>();
            foreach (var (model, size, room) in row)
            {
                var at = Floor(spot + new Vector3(x + room / 2, 0, 0));
                x += room;
                var npc = game.SpawnForTest(new NpcDef
                {
                    Id = $"size_{name}_{model}", Name = model, Kind = NpcKind.Mob, IsAttackable = true, ModelCode = model, Level = 1, HeightFeet = size, MaxHp = 100,
                    AttackDelaySeconds = 2, RespawnSeconds = float.PositiveInfinity, OffsetX = at.X - game.Content.OriginX, OffsetZ = at.Z - game.Content.OriginZ, GroundHintY = at.Y,
                });
                npc.Yaw = model is "dra" or "mam" or "all" or "sna" or "wol" or "rat" ? .9f : 0f;
                placed.Add(npc);
            }
            player.TeleportTo(Floor(spot + new Vector3(-wide / 2 - 1.2f, 0, 0)));
            camera.Fov = 32;
            camera.GlobalPosition = Floor(spot + Vector3.Back * back) + Vector3.Up * (back * .12f + 1);
            camera.LookAt(spot + Vector3.Up * back * .13f);
            await CaptureAsync("size-row-" + name);
            foreach (var npc in placed) game.Actors.RemoveActor(npc.Id);
        }
        camera.QueueFree();
    }

    private async Task CaptureEffectsAsync(GameplaySession game)
    {
        var player = _session!.Player!;
        var camera = new Camera3D { Fov = 45 };
        AddChild(camera);
        camera.MakeCurrent();
        game.ActionBar.Hide();
        game.Chat.Hide();
        _session.Hud.Hide();
        player.ModelRoot.Hide();
        var center = player.GlobalPosition + Vector3.Up;
        // Stand where nothing blocks the view, with the longest open space behind the effect.
        var space = GetViewport().World3D.DirectSpaceState;
        float Open(Vector3 way)
        {
            var hit = space.IntersectRay(PhysicsRayQueryParameters3D.Create(center,center+way*40,1));
            return hit.Count == 0 ? 40 : center.DistanceTo((Vector3)hit["position"]);
        }
        var side = Enumerable.Range(0,24).Select(i => Vector3.Forward.Rotated(Vector3.Up,i*Mathf.Pi/12))
            .Where(d => Open(d) > 3.2f).MaxBy(d => Open(-d));
        camera.GlobalPosition = center + side*2.7f + Vector3.Up*.2f;
        camera.LookAt(center + Vector3.Up*.2f);
        while (!game.Feedback.Loaded) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        var seen = new HashSet<string>();
        foreach (var ability in AbilityDatabase.All)
        {
            string[] images = game.Feedback.ImagesFor(ability);
            if (!images.Any(i => !seen.Contains(i)) || seen.Count >= 24) continue;
            seen.UnionWith(images);
            game.Feedback.Play(ability,null,false);
            await CaptureAsync("fx-"+ability.Id,.3);
            GD.Print($"FX {ability.Name}: {string.Join(", ",images)}");
            await ToSignal(GetTree().CreateTimer(1.2),SceneTreeTimer.SignalName.Timeout);
        }
    }

    private async Task CaptureAsync(string name, double delay = 1.0)
    {
        if (DisplayServer.GetName() == "headless")
            throw new InvalidOperationException("Visual tests require a graphical display.");
        await ToSignal(GetTree().CreateTimer(delay), SceneTreeTimer.SignalName.Timeout);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using var image = GetViewport().GetTexture().GetImage();
        string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual");
        System.IO.Directory.CreateDirectory(folder);
        string path = System.IO.Path.Combine(folder, name + ".png");
        if (image.IsEmpty() || image.SavePng(path) != Error.Ok)
            throw new System.IO.IOException("Could not capture " + path);
        GD.Print("Visual test saved " + path);
    }

    private async Task<int> CheckBoatsAsync(CmdLineOptions opts, string what)
    {
        int wrong = BoatChecks.RunRules();
        if (what == "rules") return wrong;
        Expansions.Set(Expansions.PlanesOfPower);
        if (what.StartsWith("voyage:") || what.StartsWith("ahead:"))
        {
            string ship = what[(what.IndexOf(':') + 1)..];
            AheadInChecks = what.StartsWith("ahead:");
            var boat = Sailings.Find(ship) ?? throw new ArgumentException("no ship " + ship);
            await StartWorldAsync(opts, false, CreateDefaultDraft(), boat.Legs[0].Zone, null, "Boat checks");
            for (int i = 0; i <= boat.Legs.Length && _session?.Gameplay is { } game; i++)
            {
                var leg = boat.Legs[i % boat.Legs.Length];
                await ToSignal(GetTree().CreateTimer(.5), SceneTreeTimer.SignalName.Timeout);
                if (i == 0)
                {
                    GameClock.Ahead += (leg.Start + 5 - Sailings.Now % boat.Period) / 3;
                    BoatChecks.CheckVoyage(game.StepAboard(new Aboard(boat.Name, 999, 0, 0, 0)), $"aboard {boat.Name} in {leg.Zone}");
                }
                BoatChecks.CheckVoyage(_session.ZoneCode == leg.Zone && game.AboardNow?.Boat == boat.Name && game.Ferries?.Carrier?.Leg == leg, $"voyage {i}: on {game.AboardNow} in {_session.ZoneCode}");
                if (i == boat.Legs.Length) break;
                BoatChecks.Skip(boat, leg);
                var was = _session;
                for (int k = 0; k < 900 && (_session == was || _changingZone || _session == null); k++) await ToSignal(GetTree().CreateTimer(.1), SceneTreeTimer.SignalName.Timeout);
            }
            return BoatChecks.Failures;
        }
        foreach (string code in what.Split(','))
        {
            await StartWorldAsync(opts, false, PassageChecks.Traveler(code), code, null, "Boat checks");
            if (_session?.Gameplay is not { } there || _session.ZoneCode != code) { GD.Print($"BOATS FAIL {code} did not load"); wrong++; continue; }
            // The checks only listen to where the ships would take the player.
            _changingZone = true;
            await ToSignal(GetTree().CreateTimer(.4), SceneTreeTimer.SignalName.Timeout);
            wrong += await BoatChecks.RunZone(there, _session, DisplayServer.GetName() != "headless" ? CaptureAsync : null);
            _changingZone = false;
            _session?.DisposeWorld();
            _session = null;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        GD.Print($"BOATS finished, {wrong} failures");
        return wrong;
    }

    internal static CharacterDraft CreateDefaultDraft(ClassId profession = ClassId.Warrior, RaceId race = RaceId.WoodElf)
    {
        IReadOnlyList<DeityId> deities = CharacterCreationRules.GetAvailableDeities(race, profession);
        var draft = new CharacterDraft
        {
            Name = "Camper",
            Race = race,
            Class = profession,
            Gender = GenderId.Male,
            FaceIndex = 0,
            Deity = deities.Count > 0 ? deities[0] : DeityId.Agnostic,
        };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        return draft;
    }

    private async Task StartWorldAsync(CmdLineOptions opts, bool benchmark, CharacterDraft? draft, string? zoneOverride,
        Vector2? spawnOffset, string title)
    {
        _loading = new LoadingScreen(title);
        AddChild(_loading);
        try
        {
            await EffectShaders.PrepareAsync(this);
            _session = await WorldSession.BuildAsync(this, opts, benchmark, _loading, draft, zoneOverride, spawnOffset);
            _loading.QueueFree();
            _loading = null;
            if (benchmark)
            {
                var runner = new BenchmarkRunner(_session, opts);
                _session.Benchmark = runner;
                AddChild(runner);
                runner.Begin();
            }
            else
            {
                WireGameplay();
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr("EverQuest failed to start: " + ex);
            string details = (EqTools.Packaged ? "Close the game and start it again. If that does not help, send this message to whoever gave you the game."
                : "Run the converter first, then start again. See README.md for the exact commands.") + "\n\n" + ex.Message;
            _loading?.ShowError("The zone could not be loaded.", details);
            Console.Error.WriteLine("CAMP_CHECK_START_FAILED: " + ex.Message);
            if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase))
                Leave(1);
        }
    }

    private void WireGameplay()
    {
        if (_session?.Gameplay == null) return;
        _session.Gameplay.Escape.SelectCharacterRequested += () => _ = ReturnToRoster();
        _session.Gameplay.Escape.ExitRequested += () => { if (SaveNow()) Leave(0); };
        var world = _session;
        world.Gameplay.WorldChanged += () => _worldChanged = true;
        world.Gameplay.SaveFirst = () => SaveFirst(world);
        world.Gameplay.CharacterId = () => _save?.Id ?? "";
        world.Gameplay.KeepNow = () => !_changingZone && world == _session && SaveNow();
        world.Gameplay.DebugTravelRequested += zone => _ = DebugTravelAsync(world, zone);
        world.Gameplay.TravelRequested += (zone, place) => _ = TravelAsync(world, zone, place);
        world.Gameplay.ZoneAhead += zone => _ = PrepareAheadAsync(world, zone);
        WireWormhole(world);
        world.Gameplay.DebugCharacterRequested += next => _ = ChangeZoneAsync(world.Place, world.Meta.ZoneName, next);
        world.Gameplay.CopyClosed += place => _save?.ZoneLoot.Remove(place);
    }

    internal async Task DebugTravelAsync(WorldSession world, EqZoneRef zone)
    {
        if (_changingZone || world != _session || world.Gameplay?.DebugTools == null) return;
        if ((!_opts!.SelfTest || WormholeInChecks) && EqAssetsIndex.CleanKey(zone.Code) != ZoneCopy.KeyOf(world.Place))
            await PassAsync(world, new Port(EqAssetsIndex.CleanKey(zone.Code), null, 0f), middle: true);
        else await ChangeZoneAsync(zone.Code, zone.Name);
    }

    /// <param name="to">A zone, or a private copy of one.</param>
    internal async Task TravelAsync(WorldSession world, string to, SpellDestination? place)
    {
        // Right after a step into this zone the old one may still be on its way out. A click in that moment waits for it.
        if (_changingZone && !_travelWaits && world == _session && world.Gameplay is { Entering: false })
        {
            _travelWaits = true;
            double end = Clock + 5;
            while (_changingZone && world == _session && Clock < end) await Frame();
            _travelWaits = false;
        }
        if (_changingZone || world != _session || world.Gameplay == null) return;
        if (AheadFor(world, to, place) is { } far) await StepOverAsync(world, far, ZoneNames.Of(to), place!);
        else await ChangeZoneAsync(to, ZoneNames.Of(to), arrival: place, toHome: place == null);
    }

    /// <summary>Makes a zone ready while the player is still on the way there.</summary>
    private async Task PrepareAheadAsync(WorldSession world, string code)
    {
        if (_changingZone || world != _session || CacheLayout.IsCacheCurrent(world.CacheRoot, code)
            || !EqAssetsIndex.Load(world.AssetsRoot).Zones.TryGetValue(code, out EqZoneRef? zone)) return;
        GD.Print($"EverQuest: preparing {zone.Name} ahead of the first visit");
        await PrepareAsync(world.AssetsRoot, world.CacheRoot, zone, ahead: true);
    }

    private bool _travelWaits;
    private static volatile System.Diagnostics.Process? _aheadJob;

    /// <summary>Somebody waits for the zone that is being converted.</summary>
    private static void HurryConverter() { if (_aheadJob is { } job) SetPriority(job, System.Diagnostics.ProcessPriorityClass.Normal); }

    private static void SetPriority(System.Diagnostics.Process job, System.Diagnostics.ProcessPriorityClass to)
    {
        // It may have ended meanwhile, and not every system allows raising it again.
        try { job.PriorityClass = to; }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException) { }
    }

    /// <summary>Runs the converter for one zone. Returns what went wrong, or null.</summary>
    /// <param name="ahead">Nobody waits for it, so it gives way to the game.</param>
    internal static async Task<string?> ConvertZoneAsync(string assetsRoot, string cacheRoot, EqZoneRef zone, bool ahead = false)
    {
        try
        {
            await ZoneRestorer.RestoreAsync(assetsRoot, zone);
            var start = EqTools.Converter("--zone", zone.Code, "--mob", "hum", "--assets", assetsRoot, "--cache", cacheRoot);
            using var job = System.Diagnostics.Process.Start(start)!;
            if (ahead) { SetPriority(job, System.Diagnostics.ProcessPriorityClass.BelowNormal); _aheadJob = job; }
            var output = job.StandardOutput.ReadToEndAsync();
            var error = job.StandardError.ReadToEndAsync();
            await Task.WhenAll(job.WaitForExitAsync(), output, error);
            if (_aheadJob == job) _aheadJob = null;
            return job.ExitCode == 0 && CacheLayout.IsCacheCurrent(cacheRoot, zone.Code) ? null : $"{zone.Name} was not converted. {await error}";
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            return ex.Message;
        }
    }

    public override void _Process(double delta)
    {
        Pace.Lap("nodes before");
        ShortPauses.Tick();
        Pace.Lap("short pauses");
        LeaveLostServer();
        LeaveClosedCopy();
        // Between two zones the old one stands still. The new one starts once it is complete.
        if (!_still && _reconnect == null) _session?.Process(delta);
        Pace.Lap("end of the session");
        ForgetOldDestination();
        LookAhead();
        Pace.Lap("look ahead");
        if (_save != null && !_changingZone && !Entering && (_saveTimer += delta) >= (_worldChanged ? 1 : 15))
        {
            _saveTimer = 0;
            _worldChanged = false;
            SaveSoon();
            Pace.Lap("save");
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        _session?.HandleInput(@event);
    }
}
