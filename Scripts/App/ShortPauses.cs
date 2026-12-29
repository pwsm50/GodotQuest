namespace CampCheck;

/// <summary>
/// Cleans up memory often and a little at a time. Left alone, .NET lets about 256 MB of new objects pile up and then stops every
/// thread for a quarter second to sort them. The setting for that cannot be used here, because Godot starts .NET with a
/// configuration of its own.
/// </summary>
internal static class ShortPauses
{
    private const long Pile = 16 << 20;
    private static long _last;
    private static int _seen;
    private static volatile bool _busy;
    private static Thread? _cleaner;
    private static readonly SemaphoreSlim Wanted = new(0);
    private const int SweepAfterMs = 3000;
    private static long? _sweepAt;

    /// <summary>
    /// After a zone was left. A zone lives long enough to count as old, and .NET looks at old things so rarely that four or five
    /// zones, of several hundred MB each, would pile up. It waits a moment, because whoever ordered the change still knows the zone.
    /// </summary>
    internal static void SweepSoon() => _sweepAt = Environment.TickCount64 + SweepAfterMs;

    private static long _notBefore;

    /// <summary>For moments in which a pause would come on top of a long frame.</summary>
    internal static void Hold(int ms) => _notBefore = Environment.TickCount64 + ms;

    /// <summary>Once in every frame.</summary>
    internal static void Tick()
    {
        if (Environment.TickCount64 >= _sweepAt)
        {
            _sweepAt = null;
            // On a thread of its own, beside the game.
            GC.Collect(2, GCCollectionMode.Forced, blocking: false);
        }
        if (_busy || Environment.TickCount64 < _notBefore) return;
        long made = GC.GetTotalAllocatedBytes();
        if (GC.CollectionCount(0) is var count && count != _seen) (_seen, _last) = (count, made);
        if (made - _last < Pile) return;
        _busy = true;
        if (_cleaner == null)
        {
            _cleaner = new Thread(Clean) { IsBackground = true, Name = "Short pauses", Priority = ThreadPriority.AboveNormal };
            _cleaner.Start();
        }
        Wanted.Release();
    }

    /// <summary>
    /// On a thread of its own, because whoever asks also waits for a clean-up of old things that is still going on. That
    /// takes up to a tenth of a second, while everybody else only stops for the short one.
    /// </summary>
    private static void Clean()
    {
        while (true)
        {
            Wanted.Wait();
            Pace.Step("cleaning up young objects", () => GC.Collect(1, GCCollectionMode.Forced, blocking: true));
            (_seen, _last) = (GC.CollectionCount(0), GC.GetTotalAllocatedBytes());
            _busy = false;
        }
    }
}
