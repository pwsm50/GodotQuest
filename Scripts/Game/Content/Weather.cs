using System.Collections.Concurrent;

namespace CampCheck.Game.Content;

internal enum Falling { Dry, Rain, Snow }

/// <summary>What falls from the sky. Strength runs from 0 to 1 and fades in and out. Force is 1 to 3; 3 is a storm.</summary>
internal readonly record struct WeatherNow(Falling Kind, int Force, float Strength)
{
    public bool Storm => Kind == Falling.Rain && Force == 3;
}

/// <summary>
/// The weather of every zone, computed from the clock alone. Two computers with the same clock see the same rain, so only a
/// weather that somebody set by hand ever has to be sent or kept. Follows the emulator's rules: a throw every 200 of Norrath's
/// minutes while it is dry, then rain or snow for some hours, then a pause as long again.
/// </summary>
internal static class Weather
{
    private const int DayMinutes = 24 * 60, Cycle = 7 * DayMinutes, Retry = 200, Shortest = 20;
    /// <summary>How long it takes to come and to go: about 20 seconds.</summary>
    internal const double FadeMinutes = 7;

    internal readonly record struct Spell(double From, double To, Falling Kind, int Force);

    private static readonly ConcurrentDictionary<string, Spell> Forced = new();
    /// <summary>How wet the ground was when somebody last changed the weather by hand.</summary>
    private static readonly ConcurrentDictionary<string, (double At, float Wet)> Left = new();
    private static readonly ConcurrentDictionary<(string Zone, long Cycle), Spell[]> Known = new();

    /// <summary>Sets the weather of a zone by hand, until <see cref="Release"/>. The only way to change it.</summary>
    internal static void Force(string zone, Falling kind, int force)
    {
        Left[zone] = (GameClock.Exact, Wet(zone));
        Forced[zone] = new Spell(GameClock.Exact, double.MaxValue, kind, Math.Clamp(force, 1, 3));
    }

    internal static void Release(string zone)
    {
        Left[zone] = (GameClock.Exact, Wet(zone));
        Forced.TryRemove(zone, out _);
    }

    /// <summary>When a spell last ended the rain of a zone.</summary>
    private static readonly ConcurrentDictionary<string, double> Ended = new();

    /// <summary>Back to what the clock says everywhere. Every server and the private world have a weather of their own.</summary>
    internal static void Forget()
    {
        Forced.Clear();
        Left.Clear();
        Ended.Clear();
    }

    /// <summary>Ends what falls there now. Whatever comes later is not changed.</summary>
    internal static void End(string zone, double minutes)
    {
        if (Forced.ContainsKey(zone)) Release(zone);
        Ended[zone] = minutes;
    }

    private static Spell Cut(string zone, Spell spell)
        => Ended.TryGetValue(zone, out double end) && end >= spell.From && end < spell.To ? spell with { To = Math.Min(spell.To, end + FadeMinutes) } : spell;

    internal static bool IsForced(string zone) => Forced.ContainsKey(zone);

    internal static WeatherNow At(string zone) => At(zone, GameClock.Exact);

    internal static WeatherNow At(string zone, double minutes)
    {
        if (Forced.TryGetValue(zone, out var set)) return Now(set, minutes);
        long cycle = (long)Math.Floor(minutes / Cycle);
        foreach (var spell in Of(zone, cycle).Select(s => Cut(zone, s))) if (minutes >= spell.From && minutes < spell.To) return Now(spell, minutes);
        return default;
    }

    private static WeatherNow Now(Spell spell, double minutes)
        => new(spell.Kind, spell.Force, spell.Kind == Falling.Dry ? 0f : (float)Math.Clamp(Math.Min(minutes - spell.From, spell.To - minutes) / FadeMinutes, 0, 1));

    /// <summary>How long a storm takes to fill the puddles, and how long full ones take to dry: about 3 and 8 minutes.</summary>
    internal const double FillMinutes = 60, DryMinutes = 160;

    /// <summary>How much rain lies on open ground, from 0 to 1. It follows from the clock as the rain itself does.</summary>
    internal static float Wet(string zone) => Wet(zone, GameClock.Exact);

    internal static float Wet(string zone, double minutes)
    {
        var left = Left.TryGetValue(zone, out var l) && l.At <= minutes ? l : (At: double.MinValue, Wet: 0f);
        if (Forced.TryGetValue(zone, out var set)) return (float)Soak(left.Wet, set, left.At, minutes);
        double wet = 0, at = minutes - DryMinutes * 10;
        long cycle = (long)Math.Floor(minutes / Cycle);
        // What fell the week before may still lie there.
        foreach (var spell in Of(zone, cycle - 1).Concat(Of(zone, cycle)).Select(s => Cut(zone, s)))
        {
            if (spell.From >= minutes) break;
            wet = Soak(Math.Max(0, wet - Math.Max(0, spell.From - at) / DryMinutes), spell, spell.From, Math.Min(spell.To, minutes));
            at = spell.To;
        }
        if (minutes > at) wet = Math.Max(0, wet - (minutes - at) / DryMinutes);
        return (float)Math.Max(wet, left.Wet - (minutes - left.At) / DryMinutes);
    }

    // Light rain fills the puddles more slowly, and never as far.
    private static double Soak(double wet, Spell spell, double from, double to)
    {
        double most = spell.Kind == Falling.Rain ? .4 + .2 * spell.Force : 0, time = Math.Max(0, to - from);
        return wet > most ? Math.Max(most, wet - time / DryMinutes) : Math.Min(most, wet + time / FillMinutes * spell.Force / 3);
    }

    /// <summary>All rain and snow of a zone in one week of Norrath.</summary>
    internal static Spell[] Of(string zone, long cycle)
    {
        if (Known.TryGetValue((zone, cycle), out var known)) return known;
        if (Known.Count > 500) Known.Clear();
        return Known[(zone, cycle)] = Plan(ZoneMood.Of(zone), Seed(zone, cycle), cycle * (double)Cycle);
    }

    private static Spell[] Plan(ZoneMood mood, int seed, double start)
    {
        if (mood.Indoors || mood.Rain.Length + mood.Snow.Length == 0) return [];
        var dice = new Random(seed);
        var spells = new List<Spell>();
        // Begins up to a day early, so that zones do not all start the week dry.
        double end = start + Cycle, at = start - dice.Next(DayMinutes);
        while (at < end)
        {
            int pick = dice.Next(4), roll = dice.Next(101), force = dice.Next(1, 4);
            var rain = mood.Rain.ElementAtOrDefault(pick);
            var snow = mood.Snow.ElementAtOrDefault(pick);
            bool snows = snow.Percent > rain.Percent;
            var chance = snows ? snow : rain;
            if (chance.Percent == 0 || chance.Percent < roll) { at += Retry; continue; }
            double until = Math.Min(end, at + Length(chance));
            if (until > start) spells.Add(new Spell(Math.Max(at, start), until, snows ? Falling.Snow : Falling.Rain, force));
            pick = dice.Next(4);
            at = until + Length((snows ? mood.Snow : mood.Rain)[pick]);
        }
        return spells.ToArray();

        static double Length(ZoneMood.Chance chance) => chance.Hours == 0 ? Shortest : chance.Hours * 60;
    }

    /// <summary>The same on every computer, which string.GetHashCode is not.</summary>
    private static int Seed(string zone, long cycle)
    {
        uint hash = 2166136261;
        foreach (char c in zone) hash = (hash ^ c) * 16777619;
        return (int)((hash ^ (uint)cycle * 2654435761) & 0x7fffffff);
    }
}
