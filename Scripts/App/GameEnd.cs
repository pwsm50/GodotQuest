using System.Runtime.InteropServices;
using Godot;

namespace CampCheck;

/// <summary>
/// The last step of quitting. Godot deletes only what is in the scene. Whatever waits outside it, such as the zones that
/// character select keeps ready, would stay behind, and Godot then writes a warning to the console for every single piece
/// of it while its window stands still. docs/reference/character-select.md.
/// </summary>
internal static class GameEnd
{
    /// <summary>How long Godot may take to shut down once everything is saved.</summary>
    private const int Patience = 8000;

    /// <summary>
    /// Deletes every node outside the scene and tells how many there were. Only when nothing works on another thread anymore,
    /// and on the main thread. An exported game cannot list them, and does not warn about them either.
    /// </summary>
    internal static int FreeStrays()
    {
        int freed = 0;
        // Declared as a list of int, which would cut the ids short.
        foreach (ulong id in ((Godot.Collections.Array)Node.GetOrphanNodeIds()).Select(i => i.AsUInt64()).ToList())
        {
            // The list has the children too. They go with their parent.
            if (!GodotObject.IsInstanceIdValid(id) || GodotObject.InstanceFromId(id) is not Node node || node.GetParent() != null || node.IsInsideTree()) continue;
            node.Free();
            freed++;
        }
        return freed;
    }

    /// <summary>Ends the program if Godot has not done so in time. Call it when everything is on the disk.</summary>
    internal static void Watch(int code, int patience = Patience)
    {
        // Looked up now, while everything still works.
        foreach (string call in OperatingSystem.IsWindows() ? new[] { nameof(GetCurrentProcess), nameof(TerminateProcess) } : [nameof(ExitNow)])
            Marshal.Prelink(typeof(GameEnd).GetMethod(call, System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!);
        new Thread(() =>
        {
            Thread.Sleep(patience);
            // Not Environment.Exit, which would wait for the engine that hangs.
            if (OperatingSystem.IsWindows()) TerminateProcess(GetCurrentProcess(), (uint)code);
            else ExitNow(code);
        }) { IsBackground = true, Name = "End of the game" }.Start();
    }

    [DllImport("kernel32.dll")] private static extern nint GetCurrentProcess();
    [DllImport("kernel32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool TerminateProcess(nint process, uint code);
    [DllImport("libc", EntryPoint = "_exit")] private static extern void ExitNow(int code);
}
