namespace CampCheck;

/// <summary>Work on other threads that uses the engine. The game must not close while any of it runs.</summary>
internal static class EngineWork
{
    private static readonly CancellationTokenSource Ending = new();
    private static int _running;

    internal static bool Idle => Volatile.Read(ref _running) == 0;

    /// <summary>Cancelled when the game is closing. Long work ends early then.</summary>
    internal static CancellationToken Closing => Ending.Token;

    internal static void Stop() => Ending.Cancel();

    internal static Task<T> Run<T>(Func<T> work)
    {
        Interlocked.Increment(ref _running);
        return Task.Run(() =>
        {
            try { return work(); }
            finally { Interlocked.Decrement(ref _running); }
        });
    }

    /// <summary>For what is not needed yet. It gives way to the game.</summary>
    internal static Task<T> RunQuietly<T>(Func<T> work)
    {
        Interlocked.Increment(ref _running);
        var done = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        new Thread(() =>
        {
            try { done.SetResult(work()); }
            catch (Exception ex) { done.SetException(ex); }
            finally { Interlocked.Decrement(ref _running); }
        }) { IsBackground = true, Priority = ThreadPriority.Lowest, Name = "Ahead" }.Start();
        return done.Task;
    }

    internal static Task Run(Action work) => Run(() => { work(); return true; });
}
