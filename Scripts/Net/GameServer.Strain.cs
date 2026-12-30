using System.Globalization;
using Godot;

namespace CampCheck.Net;

// How full the machine is, for the control panel's advice on a bigger one. docs/reference/control-panel.md, "When it needs a bigger machine"
internal sealed partial class GameServer
{
    internal const string StrainFile = "serverload.csv";
    private const int StrainDays = 30, LeastSeconds = 60;
    private long _strainSlot = -1;
    private double _strainSince, _strainWork;
    private int _strainRounds, _strainSamples, _strainZones, _strainPlayers;
    private long _memorySum, _memoryAll, _swap;
    private (long All, long Idle, long Taken) _cpuBefore;

    /// <summary>"load" sets its own numbers back, so these are apart.</summary>
    private void CountStrain(double took) { _strainWork += took; _strainRounds++; }

    /// <summary>How much of the time for a round the zones and messages take, in percent. They share one thread, which the load of the whole machine hides.</summary>
    private double RoundShare => _strainWork / Math.Max(1, _strainRounds) * Math.Max(1, Engine.MaxFps) / 10;

    /// <summary>Once a second. A line "minute,memory,of,swap,processor %,taken away %,round ms,rounds a second,zones,players" for every five minutes.</summary>
    private void SweepStrain()
    {
        long minute = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 60, slot = minute / CountMinutes;
        if (_strainSlot < 0) { ForgetLines(StrainFile, minute, StrainDays); BeginStrain(slot); }
        if (slot != _strainSlot)
        {
            // The first seconds after the start say nothing about an evening.
            if (Now - _strainSince >= LeastSeconds && _strainSamples > 0) WriteStrain();
            BeginStrain(slot);
        }
        _strainZones = Math.Max(_strainZones, _zones.Count);
        _strainPlayers = Math.Max(_strainPlayers, Playing);
        if (ReadMemory() is not { } memory) return;
        _memorySum += memory.Used;
        (_memoryAll, _swap) = (memory.All, memory.Swap);
        _strainSamples++;
    }

    private void BeginStrain(long slot)
    {
        (_strainSlot, _strainSince, _strainWork, _strainRounds, _strainSamples, _strainZones, _strainPlayers, _memorySum) = (slot, Now, 0, 0, 0, 0, 0, 0);
        _cpuBefore = ReadProcessor();
    }

    private void WriteStrain()
    {
        var cpu = ReadProcessor();
        double all = Math.Max(1, cpu.All - _cpuBefore.All), taken = (cpu.Taken - _cpuBefore.Taken) / all * 100, used = 100 - (cpu.Idle - _cpuBefore.Idle) / all * 100 - taken;
        string line = string.Create(CultureInfo.InvariantCulture, $"{_strainSlot * CountMinutes},{_memorySum / _strainSamples},{_memoryAll},{_swap},{used:0.#},{taken:0.#},{_strainWork / Math.Max(1, _strainRounds):0.##},{_strainRounds / (Now - _strainSince):0.#},{_strainZones},{_strainPlayers}\n");
        try { File.AppendAllText(Path.Combine(_store.Folder, StrainFile), line); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("The server's load could not be written: " + ex.Message); }
    }

    /// <summary>In MB. Null where the system does not say, as on Windows: the advice is for the hosted server.</summary>
    private static (long Used, long All, long Swap)? ReadMemory()
    {
        if (!OperatingSystem.IsLinux()) return null;
        try
        {
            long all = 0, free = 0, swapAll = 0, swapFree = 0;
            foreach (string line in File.ReadLines("/proc/meminfo"))
            {
                long Of() => long.Parse(line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1], CultureInfo.InvariantCulture) >> 10;
                if (line.StartsWith("MemTotal:")) all = Of();
                else if (line.StartsWith("MemAvailable:")) free = Of();
                else if (line.StartsWith("SwapTotal:")) swapAll = Of();
                else if (line.StartsWith("SwapFree:")) { swapFree = Of(); break; }
            }
            return all > 0 ? (all - free, all, swapAll - swapFree) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException) { return null; }
    }

    /// <summary>"Taken" is time that the landlord of a rented machine gave to others.</summary>
    private static (long All, long Idle, long Taken) ReadProcessor()
    {
        if (!OperatingSystem.IsLinux()) return default;
        try
        {
            long[] n = File.ReadLines("/proc/stat").First().Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).Take(8).Select(v => long.Parse(v, CultureInfo.InvariantCulture)).ToArray();
            return (n.Sum(), n[3] + n[4], n[7]);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or IndexOutOfRangeException) { return default; }
    }
}
