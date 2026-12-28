using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using CampCheck.Game;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// Looks at the program of this game, and at nothing else on the computer: whether a debugger holds it, whether a known cheating tool has loaded
/// something into it, and whether its clock runs faster than the computer's. docs/reference/anti-cheat.md.
/// </summary>
internal static class OwnProcess
{
    private const double LookSeconds = 5, ClockSeconds = 10;
    /// <summary>Beginnings of the names of what Cheat Engine and similar tools put into a program. Overlays, recorders and drivers are not among them.</summary>
    private static readonly string[] Modules = ["speedhack-", "vehdebug-", "luaclient-", "allochook-", "monodatacollector", "dotnetdatacollector", "ced3d9hook", "ced3d10hook", "ced3d11hook", "d3dhook", "winhook-", "cheatengine", "frida-", "easyhook", "extremeinjector", "winject"];
    private static readonly string[] Assemblies = ["0harmony", "harmonylib", "monomod", "bepinex", "melonloader", "reloaded.hooks", "easyhook", "sharpmonoinjector"];

    private static int _busy;
    private static double _next, _clockFrom;
    private static DateTime _wallFrom;
    private static int _fast;

    /// <summary>Main thread, as often as one likes. The look itself happens on another.</summary>
    internal static void Watch()
    {
        double now = Time.GetTicksUsec() / 1e6;
        if (now < _next) return;
        _next = now + LookSeconds;
        WatchClock(now, DateTime.UtcNow);
        if (Interlocked.Exchange(ref _busy, 1) != 0) return;
        Task.Run(() =>
        {
            try { Look(); }
            catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException or DllNotFoundException or EntryPointNotFoundException) { }
            finally { Volatile.Write(ref _busy, 0); }
        });
    }

    /// <summary>A speed hack makes the program's own clock run fast. The time of day does not follow, and somebody who sets the time does so once.</summary>
    internal static void WatchClock(double ticks, DateTime wall)
    {
        double passed = ticks - _clockFrom, real = (wall - _wallFrom).TotalSeconds;
        if (_clockFrom != 0 && passed < ClockSeconds) return;
        if (_clockFrom != 0)
        {
            // A computer that slept has let the time of day run on, never the other way round.
            _fast = real > 1 && passed / real > 1.08 ? _fast + 1 : 0;
            if (_fast >= 3) Tampering.Note("clock", "speed", $"The game's clock ran {passed / real:0.00} times as fast as the computer's for {_fast * ClockSeconds:0} seconds.");
        }
        (_clockFrom, _wallFrom) = (ticks, wall);
    }

    private static void Look()
    {
        foreach (string found in Suspicious(AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetName().Name ?? ""), Assemblies))
            Tampering.Note("module", found, $"The code library {found} is loaded into the game. It is made to change programs while they run.");
        if (!OperatingSystem.IsWindows()) return;
        bool remote = false;
        CheckRemoteDebuggerPresent(System.Diagnostics.Process.GetCurrentProcess().Handle, ref remote);
        if (remote || IsDebuggerPresent()) Tampering.Note("debugger", "debugger", "A debugger is attached to the game.");
        using var own = System.Diagnostics.Process.GetCurrentProcess();
        foreach (string found in Suspicious(own.Modules.Cast<ProcessModule>().Select(m => m.ModuleName ?? ""), Modules))
            Tampering.Note("module", found, $"{found} is loaded into the game. A cheating tool puts it there.");
    }

    internal static IEnumerable<string> Suspicious(IEnumerable<string> loaded, string[] known)
        => loaded.Where(name => known.Any(k => name.StartsWith(k, StringComparison.OrdinalIgnoreCase))).Distinct();

    internal static bool IsTool(string module) => Suspicious([module], Modules).Any() || Suspicious([module], Assemblies).Any();

    [DllImport("kernel32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool IsDebuggerPresent();
    [DllImport("kernel32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool CheckRemoteDebuggerPresent(nint process, [MarshalAs(UnmanagedType.Bool)] ref bool present);

    /// <summary>Which copy of the game this is. Two copies out of one setup file have the same, one that somebody has changed or built themselves another.</summary>
    internal static readonly Lazy<string> Copy = new(() =>
    {
        var code = typeof(OwnProcess).Assembly;
        try
        {
            // Godot may load the code from memory, and then there is no place to read it from.
            string path = code.Location is { Length: > 0 } known ? known : Path.Combine(AppContext.BaseDirectory, code.GetName().Name + ".dll");
            if (File.Exists(path)) using (var file = File.OpenRead(path)) return Convert.ToHexString(SHA256.HashData(file))[..16];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { }
        return code.ManifestModule.ModuleVersionId.ToString("N")[..16].ToUpperInvariant();
    });
}
