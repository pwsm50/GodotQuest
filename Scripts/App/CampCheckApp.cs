using CampCheck.Diagnostics;
using CampCheck.UI;
using Godot;

namespace CampCheck;

/// <summary>
/// Shared entry point for Main.tscn and Benchmark.tscn. Parses runtime options, shows the loading screen,
/// builds the world session, and optionally starts the benchmark.
/// </summary>
public abstract partial class CampCheckApp : Node3D
{
    protected abstract bool BenchmarkDefault { get; }
    private WorldSession? _session;
    private LoadingScreen? _loading;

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

        if (opts.Help)
        {
            GD.Print(CmdLineOptions.Usage);
            GetTree().Quit(0);
            return;
        }

        WindowSetup.Apply(opts, benchmark);
        GD.Print($"Camp Check Phase 0: mode={(benchmark ? "benchmark" : "interactive")}, mobs={opts.Mobs}, " +
                 $"near={opts.NearLimit}, shadows={(opts.Shadows ? "on" : "off")}, vsync={(opts.Vsync ? "on" : "off")}");

        _loading = new LoadingScreen(benchmark ? "PHASE 0 BENCHMARK" : "PHASE 0 SLICE");
        AddChild(_loading);

        if (opts.SelfTest)
        {
            await SelfTestRunner.RunAsync(this, opts, _loading);
            return;
        }

        try
        {
            _session = await WorldSession.BuildAsync(this, opts, benchmark, _loading);
            _loading.QueueFree();
            _loading = null;

            if (benchmark)
            {
                var runner = new BenchmarkRunner(_session, opts);
                _session.Benchmark = runner;
                AddChild(runner);
                runner.Begin();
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

    public override void _Process(double delta)
    {
        _session?.Process(delta);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        _session?.HandleInput(@event);
    }
}
