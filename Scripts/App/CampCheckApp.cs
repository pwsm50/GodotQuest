using CampCheck.Diagnostics;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Shared;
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

    public override void _Ready()
    {
        _ = BootAsync();
    }

    private async Task BootAsync()
    {
        CmdLineOptions opts;
        bool benchmark;
        try
        {
            opts = CmdLineOptions.Parse(OS.GetCmdlineUserArgs());
            benchmark = opts.Benchmark || BenchmarkDefault;
        }
        catch (Exception ex)
        {
            GD.PrintErr("Camp Check: " + ex.Message);
            GD.Print(CmdLineOptions.Usage);
            GetTree().Quit(2);
            return;
        }
        _opts = opts;

        if (opts.Help)
        {
            GD.Print(CmdLineOptions.Usage);
            GetTree().Quit(0);
            return;
        }

        if (opts.AssetAudit)
        {
            var result = CampCheck.Diagnostics.AssetAudit.Run(opts.Assets, opts.Cache, GD.Print);
            _ = result.ExitCode;
            GetTree().Quit(0);
            return;
        }

        WindowSetup.Apply(opts, benchmark);
        GD.Print($"Camp Check: mode={(benchmark ? "benchmark" : "game")}, mobs={opts.Mobs}, " +
                 $"near={opts.NearLimit}, shadows={(opts.Shadows ? "on" : "off")}, vsync={(opts.Vsync ? "on" : "off")}");

        if (opts.SelfTest)
        {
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

        string assetsRoot = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        var menu = new MainMenuScreen(assetsRoot);
        _menu = menu;
        AddChild(menu);
        var tcs = new TaskCompletionSource<CharacterDraft?>();
        menu.CharacterConfirmed += draft => tcs.TrySetResult(draft);
        menu.QuitRequested += () => tcs.TrySetResult(null);
        CharacterDraft? confirmed = await tcs.Task;
        if (IsInstanceValid(menu)) menu.QueueFree();
        _menu = null;
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        if (confirmed == null)
        {
            GetTree().Quit(0);
            return;
        }
        await StartWorldAsync(opts, false, confirmed, null, null, "ENTERING WORLD");
    }

    private static CharacterDraft CreateDefaultDraft()
    {
        IReadOnlyList<DeityId> deities = CharacterCreationRules.GetAvailableDeities(RaceId.WoodElf, ClassId.Warrior);
        var draft = new CharacterDraft
        {
            Name = "Camper",
            Race = RaceId.WoodElf,
            Class = ClassId.Warrior,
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
            GD.PrintErr("Camp Check failed to start: " + ex);
            string details = "Run the converter first, then start again. See README.md for the exact commands.\n\n" + ex.Message;
            _loading?.ShowError("Camp Check could not load the zone cache.", details);
            Console.Error.WriteLine("CAMP_CHECK_START_FAILED: " + ex.Message);
            if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase))
                GetTree().Quit(1);
        }
    }

    private void WireGameplay()
    {
        if (_session?.Gameplay == null) return;
        _session.Gameplay.ZoneChangeRequested += line => _ = ChangeZoneAsync(line);
    }

    private async Task ChangeZoneAsync(ZoneLineDef line)
    {
        if (_changingZone || _session == null || _opts == null) return;
        _changingZone = true;
        CmdLineOptions opts = _opts;
        CharacterDraft? draft = _session.Draft;
        try
        {
            GD.Print($"Camp Check: zone travel -> {line.ToZone} via {line.Id}");
            _loading = new LoadingScreen($"TRAVELLING TO {line.ToZoneName.ToUpperInvariant()}");
            AddChild(_loading);
            _session.DisposeWorld();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            _session = null;
            _session = await WorldSession.BuildAsync(this, opts, false, _loading, draft, line.ToZone,
                new Vector2(line.DestinationOffsetX, line.DestinationOffsetZ));
            _loading.QueueFree();
            _loading = null;
            WireGameplay();
            _session?.Hud.ShowMessage($"You arrive in {_session.Meta.ZoneName}.", 4.0);
        }
        catch (Exception ex)
        {
            GD.PrintErr("Camp Check zone travel failed: " + ex);
            _loading?.ShowError("Could not travel through the zone line.", ex.Message);
            Console.Error.WriteLine("CAMP_CHECK_ZONE_TRAVEL_FAILED: " + ex.Message);
        }
        finally
        {
            _changingZone = false;
        }
    }

    public override void _Process(double delta)
    {
        _session?.Process(delta);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        _session?.HandleInput(@event);
    }
}
