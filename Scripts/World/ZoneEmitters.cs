using CampCheck.Shared;
using System.Buffers.Binary;
using System.Globalization;
using Godot;

namespace CampCheck.World;

/// <summary>
/// A place that makes a sound, from EverQuest's own list for the zone. Positions and distances are EverQuest's, times are seconds.
/// </summary>
/// <param name="Placed">Heard from its place and fainter with distance. Others are equally loud everywhere within reach.</param>
/// <param name="Day">The sound by day, or empty for silence. A pause of 0 makes it a loop.</param>
internal readonly record struct Emitter(System.Numerics.Vector3 At, float Reach, float FullReach, bool Placed,
    string Day, float DayVolume, float DayPause, string Night, float NightVolume, float NightPause, float RandomPause)
{
    /// <summary>The sound of the hour, how loud it is, and the least pause between two of them.</summary>
    internal (string Sound, float Volume, float Pause) Now(bool day) => day ? (Day, DayVolume, DayPause) : (Night, NightVolume, NightPause);
}

/// <summary>
/// Reads which sounds a zone makes from the player's own EverQuest folder. The older zones have a list of 84 bytes per sound
/// with its names in a second file (_sounds.eff and _sndbnk.eff), the newer ones a text file (.emt).
/// </summary>
internal static class ZoneEmitters
{
    private const int Entry = 84;
    // Sounds the old client knew by itself, whatever the zone.
    private static readonly Dictionary<int, string> Known = new() { [143] = "thunder1", [144] = "thunder2", [158] = "wind_lp1", [159] = "rainloop", [160] = "torch_lp", [161] = "watundlp" };

    /// <summary>The first folder that knows the zone counts. Where the sounds come from is for the checks.</summary>
    internal static (List<Emitter> All, string From) Read(IEnumerable<string> folders, string zone)
    {
        if (JoinedZones.Find(zone) is { } joined)
        {
            var parts = joined.Parts.Select(p => (Part: p, Read: Read(folders, p.Code))).ToArray();
            return ([.. parts.SelectMany(r => r.Read.All.Select(e => e with { At = e.At + new System.Numerics.Vector3(r.Part.ShiftX, r.Part.ShiftY, r.Part.ShiftZ) }).Where(e => joined.At(e.At.X, e.At.Y) == r.Part))],
                string.Join(", ", parts.Select(r => r.Read.From).Where(f => f != "")));
        }
        if (zone.Length == 0 || !zone.All(c => char.IsAsciiLetterOrDigit(c) || c == '_')) return ([], "");
        foreach (string folder in folders)
        {
            string stem = Path.Combine(folder, zone);
            try
            {
                if (File.Exists(stem + "_sounds.eff") && File.Exists(stem + "_sndbnk.eff")
                    && Classic(File.ReadAllBytes(stem + "_sounds.eff"), File.ReadAllLines(stem + "_sndbnk.eff")) is { Count: > 0 } old) return (old, stem + "_sounds.eff");
                if (File.Exists(stem + ".emt") && Later(File.ReadAllLines(stem + ".emt")) is { Count: > 0 } late) return (late, stem + ".emt");
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { GD.PushWarning($"EverQuest: the sounds of {zone} cannot be read. {e.Message}"); }
        }
        return ([], "");
    }

    internal static List<Emitter> Classic(byte[] data, string[] bank)
    {
        var emitted = new List<string>();
        var looped = new List<string>();
        List<string>? list = null;
        foreach (string line in bank.Select(l => l.Trim()).Where(l => l.Length > 0))
            if (line.Equals("EMIT", StringComparison.OrdinalIgnoreCase)) list = emitted;
            else if (line.Equals("LOOP", StringComparison.OrdinalIgnoreCase)) list = looped;
            else list?.Add(Path.GetFileNameWithoutExtension(line).ToLowerInvariant());
        string Name(int id) => id <= 0 ? "" : id < 32 ? emitted.ElementAtOrDefault(id - 1) ?? "" : id < 162 ? Known.GetValueOrDefault(id, "") : looped.ElementAtOrDefault(id - 162) ?? "";

        var all = new List<Emitter>();
        for (int at = 0; at + Entry <= data.Length; at += Entry)
        {
            var row = data.AsSpan(at, Entry);
            float Real(ReadOnlySpan<byte> r, int i) => BinaryPrimitives.ReadSingleLittleEndian(r[i..]);
            int Whole(ReadOnlySpan<byte> r, int i) => BinaryPrimitives.ReadInt32LittleEndian(r[i..]);
            byte type = row[56];
            // 1 is music, which ZoneMusic plays.
            if (type is not (0 or 2)) continue;
            // The files name Y before X. The fire sounds of six zones lie at their fires only this way around.
            var place = new System.Numerics.Vector3(Real(row, 20), Real(row, 16), Real(row, 24));
            float reach = Real(row, 28);
            if (!float.IsFinite(place.LengthSquared()) || !(reach is > 0f and < 1e5f)) continue;
            string day = Name(Whole(row, 48));
            float louder = Loudness(Whole(row, 60)), pause = Seconds(Whole(row, 32)), random = Seconds(Whole(row, 40));
            if (type == 2)
            {
                if (day != "") all.Add(new(place, reach, reach * .15f, true, day, louder, pause, day, louder, pause, random));
                continue;
            }
            string night = Name(Whole(row, 52));
            if (day != "" || night != "") all.Add(new(place, reach, reach, false, day, louder, pause, night, Loudness(Whole(row, 64)), Seconds(Whole(row, 36)), random));
        }
        return all;
    }

    /// <summary>
    /// The text file: kind, sound, -, when (0 always, 1 day, 2 night), volume, fade in, fade out, loop (0) or repeat (1), Y, X, Z,
    /// full loudness within, heard within, random place, starts within, least pause, most pause.
    /// </summary>
    internal static List<Emitter> Later(string[] lines)
    {
        var all = new List<Emitter>();
        foreach (var f in lines.Select(l => l.Split(',').Select(c => c.Trim()).ToArray()))
        {
            if (f.Length < 17 || f[0].StartsWith(';') || !f[1].EndsWith(".wav", StringComparison.OrdinalIgnoreCase)) continue;
            float Of(int i) => float.TryParse(f[i], CultureInfo.InvariantCulture, out float v) && float.IsFinite(v) ? v : 0f;
            string name = Path.GetFileNameWithoutExtension(f[1]).ToLowerInvariant();
            float full = Of(11), reach = Math.Max(Of(12), Of(14)), volume = Of(4) is > 0f and <= 1f and var v ? v : 1f;
            if (reach <= 0f) continue;
            bool repeats = f[7] != "0";
            float least = repeats ? Math.Max(.1f, Seconds((int)Of(15))) : 0f, more = repeats ? Math.Max(0f, Seconds((int)Of(16)) - least) : 0f;
            all.Add(new(new(Of(9), Of(8), Of(10)), reach, Math.Clamp(full, 0f, reach), true,
                f[3] == "2" ? "" : name, volume, least, f[3] == "1" ? "" : name, volume, least, more));
        }
        return all;
    }

    private static float Seconds(int milliseconds) => Math.Clamp(milliseconds / 1000f, 0f, 3600f);
    // Hundredths of a decibel below full, with or without the sign.
    private static float Loudness(int level) => Mathf.Pow(10f, -Math.Min(10000f, Math.Abs((float)level)) / 2000f);
}
