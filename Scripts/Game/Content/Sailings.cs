using System.Text.Json;
using CampCheck.Shared;

namespace CampCheck.Game.Content;

/// <summary>A spot where a ship waits. Times are seconds from the start of the leg.</summary>
/// <param name="At">Which point of the way it is.</param>
/// <param name="H">The way the bow points, 512 to a circle.</param>
/// <param name="Name">What is there. Without it the zone's name serves.</param>
/// <param name="Pier">A dry spot beside the ship. Without it nobody boards here from land.</param>
/// <param name="Astern">The launch leaves stern first.</param>
internal sealed record BoatStop(int At, float Arrive, float Go, float H, string? Name = null, float[]? Pier = null, bool Astern = false);

/// <summary>A ship's way through one zone. The last stop is where it leaves for the next one.</summary>
/// <param name="Start">When it appears, in seconds of its period.</param>
/// <param name="Points">x and y in turn, in server coordinates.</param>
internal sealed record BoatLeg(string Zone, float Start, float Z, float[] Points, BoatStop[] Stops)
{
    internal float End => Stops[^1].Go;
}

/// <param name="Speed">EverQuest units a second.</param>
/// <param name="Period">Seconds from one round to the next.</param>
internal sealed record Boat(string Name, string Model, int Era, float Speed, float Period, BoatLeg[] Legs)
{
    internal bool StaysInZone => Legs.Length == 1;
    internal BoatLeg After(BoatLeg leg) => Legs[(Array.IndexOf(Legs, leg) + 1) % Legs.Length];
}

/// <summary>Somebody's place on a deck, in metres from the ship's middle with the bow along x, and the way they face from there.</summary>
public sealed record Aboard(string Boat, float X, float Y, float Z, float Yaw);

/// <summary>Where a ship is, in server coordinates. Stop is the one it lies at, or -1 under way.</summary>
internal readonly record struct BoatSpot(float X, float Y, float Z, float Heading, float Speed, int Stop);

/// <summary>
/// The timetable of every ship, from Boats.json. tools/build-boats.cjs writes that file, and docs/reference/boats.md explains it.
/// Where a ship is follows from Norrath's clock alone, so the server and every game agree without a word.
/// </summary>
internal static class Sailings
{
    private static readonly Lazy<List<Boat>> Data = new(() =>
    {
        using var stream = typeof(Sailings).Assembly.GetManifestResourceStream("Boats.json") ?? throw new InvalidOperationException("Boats.json is not embedded");
        return JsonSerializer.Deserialize<List<Boat>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!
            .ConvertAll(b => b with { Legs = [.. b.Legs.Select(Now)] });

        // A zone that has become a part of a joined one. Its harbor keeps the old name, because the whole zone says too little.
        static BoatLeg Now(BoatLeg leg) => JoinedZones.Around(leg.Zone) is not { } joined ? leg : leg with
        {
            Zone = joined.Zone.Code, Z = leg.Z + joined.Part.ShiftZ, Points = [.. leg.Points.Select((v, i) => v + (i % 2 == 0 ? joined.Part.ShiftX : joined.Part.ShiftY))],
            Stops = [.. leg.Stops.Select(s => s with
            {
                Name = s.Name ?? (s.Pier != null ? ZoneExits.OldNameOf(leg.Zone) : null),
                Pier = s.Pier is { } p ? [p[0] + joined.Part.ShiftX, p[1] + joined.Part.ShiftY, p[2] + joined.Part.ShiftZ, .. p[3..]] : null,
            })],
        };
    });

    private static readonly Lazy<Dictionary<string, float[][]>> SmallData = new(() =>
    {
        using var stream = typeof(Sailings).Assembly.GetManifestResourceStream("RowBoats.json") ?? throw new InvalidOperationException("RowBoats.json is not embedded");
        return JsonSerializer.Deserialize<Dictionary<string, float[][]>>(stream)!;
    });

    internal static IReadOnlyList<Boat> All => Data.Value;
    /// <summary>Where the small boats of a zone lie that players steer themselves: x, y, z and heading.</summary>
    internal static float[][] SmallBoats(string zone) => JoinedZones.Find(zone) is not { } joined ? SmallData.Value.GetValueOrDefault(zone) ?? []
        : [.. joined.Parts.SelectMany(p => SmallBoats(p.Code).Select(b => (float[])[b[0] + p.ShiftX, b[1] + p.ShiftY, b[2] + p.ShiftZ, .. b[3..]]).Where(b => joined.At(b[0], b[1]) == p))];
    internal static IEnumerable<string> SmallBoatZones => SmallData.Value.Keys.Select(JoinedZones.Now).Distinct();
    internal static Boat? Find(string name) => All.FirstOrDefault(b => b.Name == name);

    /// <summary>Norrath's clock in seconds.</summary>
    internal static double Now => GameClock.Exact * (GameClock.SecondsPerHour / 60);

    /// <summary>A ship sails once its expansion is open, and for whoever is in a zone of that expansion anyway.</summary>
    internal static bool Sails(Boat boat, string from) => boat.Era <= Math.Max(Expansions.Open, ZoneExits.Era(from));

    /// <summary>Seconds since a ship last began this leg.</summary>
    internal static double Into(Boat boat, BoatLeg leg, double now) => ((now - leg.Start) % boat.Period + boat.Period) % boat.Period;

    /// <summary>The leg a ship is on, or the one that begins next.</summary>
    internal static BoatLeg LegAt(Boat boat, double now)
        => boat.Legs.Where(l => Into(boat, l, now) < l.End).MinBy(l => Into(boat, l, now)) ?? boat.Legs.MinBy(l => boat.Period - Into(boat, l, now))!;

    /// <summary>The next stop with a name or a pier, and in how many seconds the ship gets there.</summary>
    internal static (BoatLeg Leg, BoatStop Stop, double In) NextStop(Boat boat, BoatLeg leg, double into)
    {
        double ahead = 0;
        for (int i = 0; i <= boat.Legs.Length; i++)
        {
            foreach (var stop in leg.Stops)
                if (stop.Arrive + ahead > into && (stop.Pier != null || stop.Name != null)) return (leg, stop, stop.Arrive + ahead - into);
            var next = boat.After(leg);
            ahead += next == leg ? boat.Period : ((next.Start - leg.Start - 1) % boat.Period + boat.Period) % boat.Period + 1;
            leg = next;
        }
        return (leg, leg.Stops[0], 0);
    }

    internal static string Describe(BoatLeg leg, BoatStop stop) => stop.Name ?? ZoneExits.NameOf(leg.Zone);

    /// <summary>Dry land for someone whose ship has sailed without them.</summary>
    internal static float[]? PierOf(Boat boat, BoatLeg leg)
        => leg.Stops.Select(s => s.Pier).FirstOrDefault(p => p != null)
        ?? All.SelectMany(b => b.Legs).Where(l => l.Zone == leg.Zone).SelectMany(l => l.Stops).Select(s => s.Pier).FirstOrDefault(p => p != null);
}

/// <summary>Turns the time into a place on one leg. Corners are rounded, and a ship gathers way and slows down.</summary>
internal sealed class BoatRoute
{
    private readonly BoatLeg _leg;
    private readonly Stretch[] _stretches;

    /// <summary>The way between two stops, with the distance from its start at each point.</summary>
    private sealed record Stretch(BoatStop From, BoatStop To, (double X, double Y)[] P, double[] S, double Speed)
    {
        internal double Length => S[^1];
    }

    internal BoatRoute(Boat boat, BoatLeg leg)
    {
        _leg = leg;
        _bend = boat.Model.StartsWith("launch") ? 60 : 220;
        _swing = boat.Model.StartsWith("launch") ? 45 : 200;
        _stretches = new Stretch[leg.Stops.Length - 1];
        for (int i = 0; i < _stretches.Length; i++)
        {
            var (from, to) = (leg.Stops[i], leg.Stops[i + 1]);
            var p = Enumerable.Range(from.At, to.At - from.At + 1).Select(k => ((double)leg.Points[k * 2], (double)leg.Points[k * 2 + 1])).ToArray();
            var s = new double[p.Length];
            for (int k = 1; k < p.Length; k++) s[k] = s[k - 1] + Math.Sqrt(Sq(p[k].Item1 - p[k - 1].Item1) + Sq(p[k].Item2 - p[k - 1].Item2));
            _stretches[i] = new Stretch(from, to, p, s, boat.Speed);
        }
    }

    /// <summary>Over how much of its way a ship rounds a corner, and over how much it swings to or from its berth.</summary>
    private readonly double _bend, _swing;
    private static double Sq(double v) => v * v;

    internal BoatSpot At(double t)
    {
        for (int i = 0; i < _stretches.Length; i++)
        {
            var way = _stretches[i];
            if (t < way.From.Go || i == 0 && t <= 0) return Moored(i, way.P[0], way.From);
            if (t < way.To.Arrive) return Sail(way, t - way.From.Go);
        }
        return Moored(_leg.Stops.Length - 1, _stretches[^1].P[^1], _leg.Stops[^1]);
    }

    private BoatSpot Moored(int stop, (double X, double Y) at, BoatStop def) => new((float)at.X, (float)at.Y, _leg.Z, def.H, 0f, stop);

    private BoatSpot Sail(Stretch way, double t)
    {
        double length = way.Length, all = way.To.Arrive - way.From.Go, ramp = Math.Clamp(all - length / way.Speed, .1, all / 2), top = length / (all - ramp);
        double s = t < ramp ? top * t * t / (2 * ramp) : t > all - ramp ? length - top * Sq(all - t) / (2 * ramp) : top * (t - ramp / 2);
        double pace = top * Math.Min(1, Math.Min(t, all - t) / ramp);
        // The middle of a piece of the way around this spot, which cuts the corners. The piece shrinks to nothing at both ends.
        double half = Math.Max(.05, Math.Min(_bend / 2, Math.Min(s, length - s)));
        double from = Math.Max(0, s - half), to = Math.Min(length, s + half);
        var (ax, ay) = Point(way, from);
        var (bx, by) = Point(way, to);
        var (x, y) = Mean(way, from, to);
        double course = Math.Atan2(bx - ax, by - ay) * 256 / Math.PI + (way.From.Astern ? 256 : 0);
        double swing = Math.Min(_swing, length / 2);
        if (s < swing) course = way.From.H + Turn(way.From.H, course) * Ease(s / swing);
        else if (length - s < swing) course = way.To.H + Turn(way.To.H, course) * Ease((length - s) / swing);
        return new((float)x, (float)y, _leg.Z, (float)((course % 512 + 512) % 512), (float)pace, -1);
    }

    private static double Ease(double t) => t * t * (3 - 2 * t);
    private static double Turn(double from, double to) => ((to - from) % 512 + 768) % 512 - 256;

    private static int Piece(Stretch way, double s)
    {
        int k = 1;
        while (k < way.S.Length - 1 && way.S[k] < s) k++;
        return k;
    }

    private static (double X, double Y) Point(Stretch way, double s)
    {
        int k = Piece(way, s);
        double part = (s - way.S[k - 1]) / Math.Max(1e-9, way.S[k] - way.S[k - 1]);
        return (way.P[k - 1].X + (way.P[k].X - way.P[k - 1].X) * part, way.P[k - 1].Y + (way.P[k].Y - way.P[k - 1].Y) * part);
    }

    private static (double X, double Y) Mean(Stretch way, double from, double to)
    {
        double x = 0, y = 0, at = from;
        var a = Point(way, from);
        for (int k = Piece(way, from); at < to && k < way.S.Length; k++)
        {
            double end = Math.Min(to, way.S[k]), run = end - at;
            if (run <= 0) continue;
            var b = Point(way, end);
            (x, y, at, a) = (x + (a.X + b.X) / 2 * run, y + (a.Y + b.Y) / 2 * run, end, b);
        }
        return to - from < 1e-6 ? a : (x / (to - from), y / (to - from));
    }
}
