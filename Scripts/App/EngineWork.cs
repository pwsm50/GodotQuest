using Godot;

namespace CampCheck;

/// <summary>Work on other threads that uses the engine. The game must not close while any of it runs.</summary>
internal static class EngineWork
{
    private static readonly CancellationTokenSource Ending = new();
    private static int _running;

    internal static bool Idle => Volatile.Read(ref _running) == 0;

    /// <summary>Cancelled when the game is closing. Long work ends early then.</summary>
    internal static CancellationToken Closing => Ending.Token;

    /// <summary>
    /// Gives up when the game is closing, with an exception that nobody needs to see. For the steps of long work: each thing made
    /// for the graphics card can take a whole frame, and quitting waits for the work to end.
    /// </summary>
    internal static void StopIfClosing() => Ending.Token.ThrowIfCancellationRequested();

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

    /// <summary>
    /// Makes a texture of a picture that nobody needs afterwards. Any thread may do this. Never dispose such a picture there:
    /// without a graphics card, as on a server, the renderer holds it until the main thread gets to it, and Godot's Dispose still
    /// reads what the main thread may have deleted a moment before.
    /// </summary>
    internal static ImageTexture Texture(Image picture)
    {
        var texture = ImageTexture.CreateFromImage(picture);
        Release(picture);
        return texture;
    }

    /// <summary>Lets go of a picture that the renderer was given, on the main thread.</summary>
    internal static void Release(Image picture)
    {
        if (OS.GetThreadCallerId() == OS.GetMainThreadId()) picture.Dispose();
        else Callable.From(picture.Dispose).CallDeferred();
    }

    internal static Task Run(Action work) => Run(() => { work(); return true; });
}
