using System.Globalization;
using Godot;

namespace CampCheck.Net;

// How many people play, over months, for the control panel. docs/reference/control-panel.md, "Player history"
internal sealed partial class GameServer
{
    internal const string CountsFile = "playercounts.csv";
    /// <summary>Minutes for each line, and for how long lines are kept.</summary>
    private const int CountMinutes = 5, CountDays = 800;
    private long _countSlot = -1, _countHour = -1;
    private int _countMost, _countSum, _countTimes;
    private readonly HashSet<string> _countWho = [];

    /// <summary>Once a second. Test players do not count.</summary>
    private void SweepCounts()
    {
        long minute = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 60, slot = minute / CountMinutes, hour = minute / 60;
        if (_countSlot < 0) { _countSlot = slot; _countHour = hour; ForgetLines(CountsFile, minute, CountDays); }
        if (slot != _countSlot || hour != _countHour) WriteCounts(hour != _countHour);
        (_countSlot, _countHour) = (slot, hour);
        int playing = Playing;
        _countMost = Math.Max(_countMost, playing);
        _countSum += playing;
        _countTimes++;
        // Enough to tell people apart from day to day, and no list of who was here when.
        if (playing > 0) foreach (var guest in _guests.Values.Where(g => g is { Playing: true, Body: null, Account: not null })) _countWho.Add(_store.Scramble("count " + guest.Account!.Name.ToLowerInvariant())[..8]);
    }

    /// <summary>"C,minute,most,average" for every five minutes that the server runs, and "W,minute,who" for every hour with somebody.</summary>
    private void WriteCounts(bool hourEnds)
    {
        if (_countTimes == 0) return;
        string lines = string.Create(CultureInfo.InvariantCulture, $"C,{_countSlot * CountMinutes},{_countMost},{(double)_countSum / _countTimes:0.##}\n");
        if (hourEnds && _countWho.Count > 0) { lines += $"W,{_countHour * 60},{string.Join(' ', _countWho.Order())}\n"; _countWho.Clear(); }
        (_countMost, _countSum, _countTimes) = (0, 0, 0);
        try { File.AppendAllText(Path.Combine(_store.Folder, CountsFile), lines); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("The player count could not be written: " + ex.Message); }
    }

    /// <summary>Drops the lines that are older than the days. The minute is the first number in each.</summary>
    private void ForgetLines(string name, long minute, int days)
    {
        string file = Path.Combine(_store.Folder, name);
        try
        {
            if (!File.Exists(file)) return;
            long oldest = minute - days * 1440L;
            static bool Minute(string line, out long minute) => long.TryParse(line.Split(',').FirstOrDefault(p => p.Length > 0 && char.IsAsciiDigit(p[0])), out minute);
            if (File.ReadLines(file).FirstOrDefault() is not { } first || Minute(first, out long begins) && begins >= oldest) return;
            var kept = File.ReadLines(file).Where(l => Minute(l, out long when) && when >= oldest).ToList();
            File.WriteAllLines(file + ".tmp", kept);
            File.Move(file + ".tmp", file, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"Old lines of {name} could not be deleted: " + ex.Message); }
    }
}
