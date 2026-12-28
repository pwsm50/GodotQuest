using System.Diagnostics;
using System.Runtime.CompilerServices;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Goes back and forth between zones and looks whether the ones that were left stay in memory.
/// CAMP_CHECK_ZONE_MEMORY=butcher,freportw with --self-test.
/// </summary>
internal static class ZoneMemoryChecks
{
    private const int Rounds = 4;
    /// <summary>What may still be held just after leaving: the last zone, by the frame that is just ending.</summary>
    private const int MayStay = 1;

    internal static async Task<bool> RunAsync(CampCheckApp app, string[] zones)
    {
        var left = new List<(string Zone, WeakReference World, WeakReference Game)>();
        for (int i = 0; i < Rounds * zones.Length; i++)
        {
            Note(left, app.World!);
            await app.TravelAsync(app.World!, zones[i % zones.Length], null);
            for (int n = 0; n < 60; n++) await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            GD.Print($"MEMORY {zones[i % zones.Length]}: {Process.GetCurrentProcess().WorkingSet64 >> 20} MB, {GC.GetTotalMemory(false) >> 20} MB of C# objects, {(long)Performance.GetMonitor(Performance.Monitor.MemoryStatic) >> 20} MB of the engine, "
                + $"{Performance.GetMonitor(Performance.Monitor.ObjectCount):0} engine objects, {Performance.GetMonitor(Performance.Monitor.ObjectNodeCount):0} nodes, {Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount):0} outside the scene, "
                + $"{Performance.GetMonitor(Performance.Monitor.ObjectResourceCount):0} resources; still there: {left.Count(l => l.World.IsAlive)} worlds and {left.Count(l => l.Game.IsAlive)} games of {left.Count}");
        }
        bool good = left.Count(l => l.World.IsAlive) <= MayStay && left.Count(l => l.Game.IsAlive) <= MayStay;
        GD.Print(good ? "MEMORY ok   zones that were left are let go" : "MEMORY FAIL zones that were left stay in memory");
        return good;
    }

    // In a method of its own, because a local variable would keep the zone alive.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Note(List<(string, WeakReference, WeakReference)> left, WorldSession world)
        => left.Add((world.ZoneCode, new WeakReference(world), new WeakReference(world.Gameplay)));
}
