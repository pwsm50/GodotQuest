using Godot;

namespace CampCheck;

public static class WindowSetup
{
    public const int TargetWidth = 3440;
    public const int TargetHeight = 1440;

    /// <summary>Somebody started the game for a check: every one of them sets a CAMP_CHECK_ variable or uses --self-test.</summary>
    public static bool IsCheck => System.Environment.GetEnvironmentVariables().Keys.Cast<string>().Any(k => k.StartsWith("CAMP_CHECK_", StringComparison.OrdinalIgnoreCase));

    /// <summary>For what plays past the game's own output, such as the music that Windows synthesizes.</summary>
    public static bool IsSilent { get; private set; }

    /// <summary>
    /// Checks run while somebody else uses the computer, so nothing of them reaches the speakers. The volumes stay as they
    /// are, because some checks read them. CAMP_CHECK_SOUND=1 lets it be heard.
    /// </summary>
    public static void Silence()
    {
        if (OS.GetEnvironment("CAMP_CHECK_SOUND") != "") return;
        IsSilent = true;
        AudioServer.AddBusEffect(0, new AudioEffectAmplify { VolumeDb = -80f });
        GD.Print("EverQuest: a check, so without sound (CAMP_CHECK_SOUND=1 brings it back).");
    }

    /// <summary>
    /// Leaves the processor to whoever else uses the computer. Godot raises itself above other programs when it starts, whatever
    /// it was started with. The benchmark and a window of full size take times, so they keep that.
    /// </summary>
    public static void StepBack()
    {
        if (!OS.HasFeature("windows") || OS.GetEnvironment("CAMP_CHECK_OFFSCREEN") == "full") return;
        try
        {
            using var self = System.Diagnostics.Process.GetCurrentProcess();
            self.PriorityClass = System.Diagnostics.ProcessPriorityClass.BelowNormal;
            GD.Print("EverQuest: a check, so at low priority.");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { GD.Print("EverQuest: a check, but not at low priority: " + ex.Message); }
    }

    public static void Apply(CmdLineOptions opts, bool benchmark)
    {
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return;

        // "full" is the size of play, for taking times. Anything else is quicker and enough to look at.
        if (OS.GetEnvironment("CAMP_CHECK_OFFSCREEN") is { Length: > 0 } offscreen)
        {
            DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.NoFocus, true);
            DisplayServer.WindowSetSize(offscreen == "full" ? new Vector2I(TargetWidth, TargetHeight) : new Vector2I(1720, 720));
            DisplayServer.WindowSetPosition(new Vector2I(-6000, -4000));
            return;
        }
        try
        {
            if (opts.Fullscreen)
            {
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
            }
            else
            {
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                if (benchmark)
                {
                    // Borderless 3440x1440 avoids title-bar/client-area mismatch on a 3440x1440 monitor.
                    DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
                }
                Vector2I screenSize = DisplayServer.ScreenGetSize();
                if (!benchmark && (screenSize.X < TargetWidth || screenSize.Y < TargetHeight))
                {
                    // A smaller screen, such as a laptop's, would show only a part of that window.
                    DisplayServer.WindowSetSize(screenSize * 3 / 4);
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Maximized);
                    DisplayServer.WindowSetVsyncMode(opts.Vsync ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
                    return;
                }
                DisplayServer.WindowSetSize(new Vector2I(TargetWidth, TargetHeight));
                Vector2I screenPos = DisplayServer.ScreenGetPosition();
                DisplayServer.WindowSetPosition(screenPos + new Vector2I(
                    Math.Max(0, (screenSize.X - TargetWidth) / 2),
                    Math.Max(0, (screenSize.Y - TargetHeight) / 2)));
            }
            DisplayServer.WindowSetVsyncMode(opts.Vsync ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
        }
        catch (Exception ex)
        {
            GD.PushWarning("Window setup warning: " + ex.Message);
        }
    }
}
