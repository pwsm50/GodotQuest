using System.Diagnostics;
using Godot;

namespace CampCheck.Net;

// How busy the server is, for the host's command "load" and for the stress test (tools/dev/stress.py).
internal sealed partial class GameServer
{
    /// <summary>A step that takes longer than this is felt by the players, so the log says what it was.</summary>
    private const double SlowMs = 150;
    private const double SlowNewsSeconds = 60;

    private readonly Dictionary<string, (double Sum, double Most)> _work = new();
    private readonly Stopwatch _step = new();
    /// <summary>From the start of one round to the start of the next. Zones that wake work between the rounds.</summary>
    private readonly Stopwatch _round = new();
    private double _loadSince, _gapMost, _frameSum, _slowNews;
    private int _frames;

    private void Timed(string what, Action work)
    {
        double before = _step.Elapsed.TotalMilliseconds;
        _heaviest = (0, 0);
        try { work(); }
        finally
        {
            double took = _step.Elapsed.TotalMilliseconds - before;
            var (sum, most) = _work.GetValueOrDefault(what);
            _work[what] = (sum + took, Math.Max(most, took));
            if (took > SlowMs) TellSlow(took, _heaviest.Ms > took / 2 ? $"{what}: {_heaviest.Kind}" : what);
        }
    }

    private void TellSlow(double took, string what)
    {
        if (Now < _slowNews) return;
        _slowNews = Now + SlowNewsSeconds;
        Log($"The server stood still for {took:0} ms ({what}).");
    }

    private (double Ms, Msg Kind) _heaviest;

    /// <summary>The message that took longest says more than "messages".</summary>
    private void Weigh(byte[] data, double before)
    {
        double took = _step.Elapsed.TotalMilliseconds - before;
        if (took > _heaviest.Ms && data.Length > 0) _heaviest = (took, (Msg)data[0]);
    }

    private void StartRound()
    {
        // The last round is told by itself, so only what lies between is new.
        double gap = _round.Elapsed.TotalMilliseconds, between = gap - _lastRound;
        _gapMost = Math.Max(_gapMost, gap);
        if (between > SlowMs + 1000.0 / Math.Max(1, Engine.MaxFps)) TellSlow(between, _waking.Count > 0 || _woke ? "waking a zone" : "between two rounds");
        _woke = false;
        _round.Restart();
        _step.Restart();
    }

    private double _lastRound;
    private bool _woke;

    private void CountFrame()
    {
        double took = _step.Elapsed.TotalMilliseconds;
        _lastRound = took;
        _frames++;
        _frameSum += took;
        CountStrain(took);
    }

    /// <summary>What has been going on since the last time somebody asked.</summary>
    private void ShowLoad()
    {
        double seconds = Math.Max(.001, Now - _loadSince);
        using var self = Process.GetCurrentProcess();
        Print($"Load: up {TimeSpan.FromSeconds(Now):d\\.hh\\:mm\\:ss}, {_frames / seconds:0.0} rounds a second, {_frameSum / Math.Max(1, _frames):0.0} ms each, {_gapMost:0} ms the longest, "
            + $"memory {self.WorkingSet64 >> 20} MB ({GC.GetTotalMemory(false) >> 20} MB of it objects), {Performance.GetMonitor(Performance.Monitor.ObjectNodeCount):0} nodes, "
            + $"{_guests.Count} connections, {_held.Count} places held, {_graves.Values.Sum(g => g.Count)} corpses, {_calls.Count + _leave.Count + _later.Count + Passwords.Failures} small things");
        ShowGuard();
        foreach (var (what, (sum, most)) in _work.OrderByDescending(w => w.Value.Sum)) Print($"  {what}: {sum / seconds / 10:0.0}% of the time, {most:0} ms the longest");
        foreach (var zone in _zones.Values) Print($"  {ZoneName(zone.Zone)}: {zone.Tally}");
        _work.Clear();
        (_loadSince, _frames, _frameSum, _gapMost) = (Now, 0, 0, 0);
    }
}
