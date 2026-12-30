using System.Diagnostics;
using Godot;

namespace CampCheck;

/// <summary>
/// Keeps loading on other threads from being felt. What such a thread makes for the graphics card is carried over by the main
/// thread at the start of the next frame, all of it at once. Work inside <see cref="Gently"/> therefore stops when it has made
/// enough for one frame. Everything else runs as fast as it can.
/// </summary>
internal static partial class Pace
{
    private const double MsPerFrame = 5, OpeningTimes = 2, WaitingTimes = 3;
    private static readonly AsyncLocal<Budget?> Current = new();
    /// <summary>Set by the checks: steps on the main thread that take long are printed.</summary>
    internal static bool Report;

    private static volatile bool _waiting;
    /// <summary>Somebody is in the tunnel of a wormhole and waits for the zone behind it, so each frame may take more of it.</summary>
    internal static bool Waiting { set => _waiting = value; }

    private static volatile bool _opening;
    /// <summary>A wormhole is open or opening. Its caster stands still and will go through in seconds.</summary>
    internal static bool Opening { set => _opening = value; }

    private sealed class Budget { internal double Spent; internal ulong Frame; internal Func<bool>? Hurry; internal double Most = MsPerFrame; }

    /// <param name="hurry">Once this is true, somebody waits for the result and the work no longer stops.</param>
    /// <param name="share">How many such works run side by side and have to share a frame.</param>
    internal static T Gently<T>(Func<T> work, Func<bool>? hurry = null, int share = 1)
    {
        Current.Value = new Budget { Hurry = hurry, Most = MsPerFrame / share };
        try { return work(); }
        finally { Current.Value = null; }
    }

    internal static void Texture(Image image) => Spend(.12 + image.GetDataSize() / 1.5e6);
    internal static void Mesh(int points) => Spend(.12 + points / 30000.0);

    internal static void Solid(int triangles) => Spend(.05 + triangles / 400.0);

    /// <summary>Says how long the main thread will need for what was just made, and waits when that is enough for now.</summary>
    private static void Spend(double ms)
    {
        if (Current.Value is not { } budget || budget.Hurry?.Invoke() == true) return;
        lock (budget)
        {
            ulong now = Engine.GetProcessFrames();
            if (now != budget.Frame) (budget.Frame, budget.Spent) = (now, 0);
            budget.Spent += ms;
            if (budget.Spent < budget.Most * (_waiting ? WaitingTimes : _opening ? OpeningTimes : 1)) return;
            // The main thread may itself be waiting for this work, so never for long.
            Share("waiting for frames", () => { for (var clock = Stopwatch.StartNew(); Engine.GetProcessFrames() == now && clock.ElapsedMilliseconds < 60 && !EngineWork.Closing.IsCancellationRequested;) Thread.Sleep(1); return true; });
        }
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, (int Times, long Ticks)> Shares = new();

    /// <summary>Adds up what kinds of loading take, on any thread. Work inside other work counts for both.</summary>
    internal static T Share<T>(string kind, Func<T> work)
    {
        long start = Stopwatch.GetTimestamp();
        try { return work(); }
        finally { Add(kind, Stopwatch.GetTimestamp() - start); }
    }

    private static void Add(string kind, long took) => Shares.AddOrUpdate(kind, (1, took), (_, s) => (s.Times + 1, s.Ticks + took));

    /// <summary>The same for steps that follow each other: each call adds the time since the last one.</summary>
    internal static Action<string> SharesInTurn()
    {
        long last = Stopwatch.GetTimestamp();
        return kind =>
        {
            long now = Stopwatch.GetTimestamp();
            Add(kind, now - last);
            last = now;
        };
    }

    /// <summary>What was added up since the last call.</summary>
    internal static string TakeShares()
    {
        var all = Shares.ToArray();
        Shares.Clear();
        return string.Join(", ", all.OrderByDescending(s => s.Value.Ticks).Select(s => $"{s.Key} {s.Value.Times} x {s.Value.Ticks * 1000 / Stopwatch.Frequency} ms"));
    }

    /// <summary>For finding out what a slow frame was busy with.</summary>
    internal static void Mark(string text) { if (Report) Marks.Enqueue($"EverQuest: step at {Time.GetTicksMsec()} {text}"); }

    private static readonly System.Collections.Concurrent.ConcurrentQueue<string> Marks = new();

    /// <summary>Printing takes 2 to 3 ms a line on Windows, so the lines wait until nothing is being measured.</summary>
    internal static void PrintMarks() { while (Marks.TryDequeue(out var line)) GD.Print(line); }

    private sealed partial class Probe : Node { public override void _Process(double delta) => Lap("up to the end of " + GetParent().Name); }

    /// <summary>Says how long each child and everything in it took to process, for a node of the scene.</summary>
    internal static void Watch(Node node)
    {
        if (Report) foreach (var child in node.GetChildren()) child.AddChild(new Probe());
    }

    /// <summary>Set by the checks: what all laps of a name took together, the longest of them, and how much memory they asked for.</summary>
    internal static void Count(Dictionary<string, (double Sum, double Most, long Bytes)>? into) => (_sums, _lap, _bytes) = (into, Time.GetTicksUsec(), GC.GetAllocatedBytesForCurrentThread());
    private static Dictionary<string, (double Sum, double Most, long Bytes)>? _sums;
    /// <summary>Whether laps are being added up, for those too small for anything else.</summary>
    internal static bool Counts => _sums != null;

    private static ulong _lap;
    private static long _bytes;

    /// <summary>Main thread only: prints what came since the last lap, if it took long.</summary>
    internal static void Lap(string name)
    {
        if (_sums is { } sums)
        {
            double ms = (Time.GetTicksUsec() - _lap) / 1000.0;
            var (sum, most, bytes) = sums.GetValueOrDefault(name);
            sums[name] = (sum + ms, Math.Max(most, ms), bytes + GC.GetAllocatedBytesForCurrentThread() - _bytes);
            _bytes = GC.GetAllocatedBytesForCurrentThread();
            _lap = Time.GetTicksUsec();
            return;
        }
        if (!Report) return;
        ulong took = Time.GetTicksUsec() - _lap;
        if (took > 1500) Mark($"{name} took {took / 1000.0:0.0} ms");
        _lap = Time.GetTicksUsec();
    }

    internal static void Step(string name, Action work)
    {
        var clock = Stopwatch.StartNew();
        work();
        if (Report && clock.Elapsed.TotalMilliseconds > 5) Mark($"{name} took {clock.Elapsed.TotalMilliseconds:0} ms");
    }
}
