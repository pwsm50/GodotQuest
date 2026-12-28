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

    /// <summary>Once in every frame.</summary>
    internal static void Tick()
    {
        long made = GC.GetTotalAllocatedBytes();
        if (GC.CollectionCount(0) is var count && count != _seen) (_seen, _last) = (count, made);
        if (made - _last < Pile) return;
        GC.Collect(1, GCCollectionMode.Forced, blocking: true);
        (_seen, _last) = (GC.CollectionCount(0), made);
    }
}
