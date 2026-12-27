using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;

namespace CampCheck;

/// <summary>
/// .NET compiles each method when it is first called. For the hundreds of methods that all run for the first time when
/// the game starts, that shows as a stutter, so they are compiled on another thread while the player chooses a character.
/// </summary>
internal static class CodeWarmUp
{
    private static int _started;

    internal static void Start()
    {
        if (Interlocked.Exchange(ref _started, 1) == 1) return;
        new Thread(Compile) { IsBackground = true, Priority = ThreadPriority.BelowNormal, Name = "Code warm-up" }.Start();
    }

    private static void Compile()
    {
        var clock = Stopwatch.StartNew();
        int done = 0;
        const BindingFlags own = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        foreach (var type in typeof(CodeWarmUp).Assembly.GetTypes())
        {
            if (type.ContainsGenericParameters || type.FullName?.Contains("Diagnostics") == true) continue;
            foreach (MethodBase method in type.GetMethods(own).Concat<MethodBase>(type.GetConstructors(own & ~BindingFlags.Static)))
            {
                if (method.IsAbstract || method.ContainsGenericParameters) continue;
                try { RuntimeHelpers.PrepareMethod(method.MethodHandle); done++; }
                // Then it is compiled when it is called, as usual.
                catch (Exception) { }
            }
        }
        GD.Print($"EverQuest: {done} methods compiled ahead in {clock.ElapsedMilliseconds} ms");
    }
}
