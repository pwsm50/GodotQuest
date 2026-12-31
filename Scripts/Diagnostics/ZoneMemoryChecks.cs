using System.Diagnostics;
using System.Runtime.CompilerServices;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Goes back and forth between zones and looks whether the ones that were left stay in memory.
/// CAMP_CHECK_ZONE_MEMORY=butcher,freportw with --self-test. "wormhole:butcher,freportw" goes through wormholes, CAMP_CHECK_ONLINE_ONLY=memory does that on a server.
/// </summary>
internal static class ZoneMemoryChecks
{
    private const int Rounds = 5;
    /// <summary>What may still be held just after leaving: the last zone, by the frame that is just ending.</summary>
    private const int MayStay = 1;

    internal static async Task<bool> RunAsync(CampCheckApp app, string[] zones, bool wormhole = false)
    {
        var left = new List<(string Zone, WeakReference World, WeakReference Game)>();
        for (int i = 0; i < Rounds * zones.Length; i++)
        {
            Note(left, app.World!);
            string to = zones[i % zones.Length];
            if (wormhole)
            {
                async Task Until(Func<bool> done) { for (ulong end = Time.GetTicksMsec() + 40000; !done() && Time.GetTicksMsec() < end;) await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame); }
                bool Quiet() => !app.ChangingForTest && !app.Passing && !app.Entering && app.World?.Gameplay is { Entering: false };
                await Until(Quiet);
                app.TakePortForTest(new Port(to, null, 0f));
                await Until(() => app.World?.ZoneCode == to && Quiet());
            }
            else await app.TravelAsync(app.World!, to, null);
            if (app.World?.ZoneCode != to) { GD.Print($"MEMORY FAIL still in {app.World?.ZoneCode} instead of {to}"); return false; }
            // The game cleans up by itself, see ShortPauses.
            await app.ToSignal(app.GetTree().CreateTimer(5), SceneTreeTimer.SignalName.Timeout);
            GD.Print($"MEMORY {zones[i % zones.Length]}: {Process.GetCurrentProcess().WorkingSet64 >> 20} MB, {GC.GetTotalMemory(false) >> 20} MB of C# objects, {(long)Performance.GetMonitor(Performance.Monitor.MemoryStatic) >> 20} MB of the engine, "
                + $"{Performance.GetMonitor(Performance.Monitor.ObjectCount):0} engine objects, {Performance.GetMonitor(Performance.Monitor.ObjectNodeCount):0} nodes, {Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount):0} outside the scene, "
                + $"{Performance.GetMonitor(Performance.Monitor.ObjectResourceCount):0} resources; still there: {left.Count(l => l.World.IsAlive)} worlds and {left.Count(l => l.Game.IsAlive)} games of {left.Count}, numbers {string.Join(' ', left.Select((l, n) => l.World.IsAlive ? n : -1).Where(n => n >= 0))}");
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
