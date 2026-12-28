using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;

namespace CampCheck.Game;

/// <summary>
/// A number of the player's character that another program must not change in this game's memory. A second, masked copy lies beside it.
/// When the two no longer agree, the masked one counts and the attempt is noted. docs/reference/anti-cheat.md.
/// </summary>
internal struct Guarded
{
    /// <summary>Another one each time the game starts, so that nobody can look up where the copies are.</summary>
    private static readonly long Key = BitConverter.ToInt64(RandomNumberGenerator.GetBytes(8)) | 1;
    private long _plain, _masked;
    private bool _set;

    internal static Guarded Of(float value)
    {
        var made = new Guarded();
        made.SetFloat(value);
        return made;
    }

    internal float GetFloat(string name) => BitConverter.Int32BitsToSingle((int)Get(name, isFloat: true));
    internal void SetFloat(float value) => Set(BitConverter.SingleToInt32Bits(value));

    internal long Get(string name, bool isFloat = false)
    {
        long plain = _plain;
        return Agrees(plain) ? plain : Mend(name, isFloat);
    }

    /// <summary>Before anything was ever put here it is 0.</summary>
    private bool Agrees(long plain) => _set ? (plain ^ Key) == _masked : plain == 0;

    internal void Set(long value)
    {
        (_plain, _masked) = (value, value ^ Key);
        _set = true;
    }

    private long Mend(string name, bool isFloat)
    {
        // Another thread may be between the two halves of Set just now.
        for (int i = 0; i < 20; i++)
        {
            Thread.SpinWait(50);
            long again = _plain;
            if (Agrees(again)) return again;
        }
        long seen = _plain, real = _set ? _masked ^ Key : 0;
        Set(real);
        string Say(long value) => isFloat ? BitConverter.Int32BitsToSingle((int)value).ToString("0.0#") : value.ToString("N0");
        Tampering.Note("memory", name, $"{name} was {Say(real)} and something outside the game wrote {Say(seen)} over it. It is {Say(real)} again.");
        return real;
    }

    /// <summary>For the checks: what a memory editor does.</summary>
    internal void WriteOver(long value) => _plain = value;
}

/// <summary>What the game notices about itself being changed. A server hears of it, a private world only writes it into its log.</summary>
internal static class Tampering
{
    /// <param name="Kind">memory, debugger, module or clock.</param>
    /// <param name="What">Which value or part.</param>
    /// <param name="Times">How often since it was last told.</param>
    internal sealed record Sign(string Kind, string What, string Detail, int Times);

    /// <summary>The same thing is told again only after this long, however often it happens.</summary>
    private const int QuietMs = 15_000, MostKinds = 200;
    private static readonly Dictionary<(string, string), (long At, int Times, string Detail)> Seen = new();
    private static readonly ConcurrentQueue<Sign> Fresh = new();

    /// <summary>Any thread.</summary>
    internal static void Note(string kind, string what, string detail)
    {
        long now = Environment.TickCount64;
        lock (Seen)
        {
            bool known = Seen.TryGetValue((kind, what), out var last);
            if (!known && Seen.Count >= MostKinds) return;
            if (known && now - last.At < QuietMs)
            {
                Seen[(kind, what)] = last with { Times = last.Times + 1, Detail = detail };
                return;
            }
            Seen[(kind, what)] = (now, 0, detail);
            Fresh.Enqueue(new(kind, what, detail, last.Times + 1));
        }
        Godot.GD.Print($"EverQuest: the game was tampered with ({kind}). {detail}");
    }

    internal static bool Take(out Sign sign) => Fresh.TryDequeue(out sign!);
}
