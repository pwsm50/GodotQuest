using System.Collections.Concurrent;
using CampCheck.Shared;

namespace CampCheck.Game.Content;

internal enum Falling { Dry, Rain, Snow, Dust }

/// <summary>The great storm that a zone can have, see <see cref="ZoneMood.Storm"/>.</summary>
internal enum StormKind { None, Thunder, Blizzard, Dust }

/// <summary>What falls from the sky. Strength runs from 0 to 1 and fades in and out. Force is 1 to 3, heavy rain
/// or snow. Rage is above 0 only in a great storm, and 1 at its height.</summary>
internal readonly record struct WeatherNow(Falling Kind, float Force, float Strength, float Rage = 0f);

/// <summary>
/// The weather of every zone, computed from the clock alone. Two computers with the same clock see the same rain, so only a
/// weather that somebody set by hand ever has to be sent or kept. Follows the emulator's rules: a throw every 200 of Norrath's
/// minutes while it is dry, then rain or snow for some hours, then a pause as long again.
/// The old zones of a joined zone (JoinedZones.AreaOf) each have their own kind and share of it, but throw the same dice, so that it
/// comes and goes together. What is set or ended by hand counts for the whole zone.
/// </summary>
internal static class Weather
{
    private const int DayMinutes = 24 * 60, Cycle = 7 * DayMinutes, Retry = 200, Shortest = 20;
    /// <summary>How long it takes to come and to go: about 20 seconds.</summary>
    internal const double FadeMinutes = 7;

    internal readonly record struct Spell(double From, double To, Falling Kind, int Force, bool Storm = false);

    /// <summary>One great storm may come in each of these: every 24 minutes. A little less than half of them have one.</summary>
    internal const int StormEvery = 480;
    private const double StormChance = .45;
    /// <summary>It builds up and dies down in 75 seconds, and lasts 5 to 9 minutes with that.</summary>
    internal const double StormRise = 25;
    private const int ShortestStorm = 100, LongestStorm = 180;
    /// <summary>One that is set by hand is there after 8 seconds.</summary>
    private const double RiseByHand = 2.7;

    private static readonly ConcurrentDictionary<string, Spell> Forced = new();
    /// <summary>How wet the ground was when somebody last changed the weather by hand.</summary>
    private static readonly ConcurrentDictionary<string, (double At, float Wet)> Left = new();
    private static readonly ConcurrentDictionary<(string Zone, long Cycle), Spell[]> Known = new();

    /// <summary>Sets the weather of a zone by hand, until <see cref="Release"/>. The only way to change it.</summary>
    internal static void Force(string zone, Falling kind, int force)
    {
        Left[JoinedZones.WholeOf(zone)] = (GameClock.Exact, Wet(zone));
        Forced[JoinedZones.WholeOf(zone)] = new Spell(GameClock.Exact, double.MaxValue, kind, Math.Clamp(force, 1, 3));
    }

    /// <summary>The same with the great storm of one kind.</summary>
    internal static void Force(string zone, StormKind storm)
    {
        Left[JoinedZones.WholeOf(zone)] = (GameClock.Exact, Wet(zone));
        Forced[JoinedZones.WholeOf(zone)] = new Spell(GameClock.Exact, double.MaxValue, Brings(storm), 3, true);
    }

    internal static Falling Brings(StormKind storm) => storm switch { StormKind.Thunder => Falling.Rain, StormKind.Blizzard => Falling.Snow, StormKind.Dust => Falling.Dust, _ => Falling.Dry };

    internal static void Release(string zone)
    {
        Left[JoinedZones.WholeOf(zone)] = (GameClock.Exact, Wet(zone));
        Forced.TryRemove(JoinedZones.WholeOf(zone), out _);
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
        if (Forced.ContainsKey(JoinedZones.WholeOf(zone))) Release(zone);
        Ended[JoinedZones.WholeOf(zone)] = minutes;
    }

    private static Spell Cut(string zone, Spell spell)
        => Ended.TryGetValue(JoinedZones.WholeOf(zone), out double end) && end >= spell.From && end < spell.To ? spell with { To = Math.Min(spell.To, end + FadeMinutes) } : spell;

    internal static bool IsForced(string zone) => Forced.ContainsKey(JoinedZones.WholeOf(zone));

    internal static WeatherNow At(string zone) => At(zone, GameClock.Exact);

    internal static WeatherNow At(string zone, double minutes)
    {
        if (Forced.TryGetValue(JoinedZones.WholeOf(zone), out var set)) return set.Storm ? Rising(default, set.Kind, Math.Clamp((minutes - set.From) / RiseByHand, 0, 1)) : Now(set, minutes);
        long cycle = (long)Math.Floor(minutes / Cycle);
        WeatherNow calm = default;
        foreach (var spell in Of(zone, cycle).Select(s => Cut(zone, s))) if (minutes >= spell.From && minutes < spell.To) { calm = Now(spell, minutes); break; }
        return StormOf(zone, (long)Math.Floor(minutes / StormEvery)) is { } storm ? Rising(calm, storm.Kind, Height(zone, storm, minutes)) : calm;
    }

    /// <summary>The great storm in one of those stretches of <see cref="StormEvery"/> minutes, if it has one.</summary>
    internal static Spell? StormOf(string zone, long stretch)
    {
        var kind = ZoneMood.Of(zone).Storm;
        if (kind == StormKind.None) return null;
        var dice = new Random(Seed(zone, stretch) ^ 0x53746f72);
        if (dice.NextDouble() >= StormChance) return null;
        int length = dice.Next(ShortestStorm, LongestStorm + 1), from = dice.Next(StormEvery - length);
        double at = stretch * (double)StormEvery + from;
        return new Spell(at, at + length, Brings(kind), 3, true);
    }

    /// <summary>The storm that rages there or comes next, for the host of a server. Nothing where there are none.</summary>
    internal static string Outlook(string zone, double minutes)
    {
        string kind = ZoneMood.Of(zone).Storm switch { StormKind.Thunder => "thunderstorm", StormKind.Blizzard => "blizzard", StormKind.Dust => "dust storm", _ => "" };
        if (kind == "") return "no storms";
        var next = Enumerable.Range(0, 400).Select(i => StormOf(zone, (long)Math.Floor(minutes / StormEvery) + i)).OfType<Spell>().Select(s => Cut(zone, s)).First(s => s.To > minutes);
        static string Span(double span) => $"{Math.Ceiling(span / 20):0} min";
        return next.From <= minutes ? $"a {kind} for another {Span(next.To - minutes)}" : $"a {kind} in {Span(next.From - minutes)}";
    }

    private static double Height(string zone, Spell storm, double minutes)
    {
        double Then(double at) => Math.Clamp(Math.Min(at - storm.From, storm.To - at) / StormRise, 0, 1);
        // A spell that clears the sky lets it die down from wherever it was.
        if (Ended.TryGetValue(JoinedZones.WholeOf(zone), out double end) && end >= storm.From && end < storm.To && minutes >= end) return Then(end) * Math.Clamp(1 - (minutes - end) / FadeMinutes, 0, 1);
        return Then(minutes);
    }

    // Goes on from whatever falls already. Rain has to stop before a blizzard can come, and the other way round.
    private static WeatherNow Rising(WeatherNow calm, Falling kind, double height)
    {
        float up = (float)height;
        if (up <= 0f) return calm;
        if (calm.Kind != Falling.Dry && calm.Kind != kind)
        {
            const float change = .3f;
            if (up < change) return calm with { Strength = calm.Strength * (1f - up / change) };
            (calm, up) = (default, (up - change) / (1f - change));
        }
        return calm.Kind == Falling.Dry ? new(kind, 3f, up, up) : new(kind, calm.Force + (3f - calm.Force) * up, calm.Strength + (1f - calm.Strength) * up, up);
    }

    private static WeatherNow Now(Spell spell, double minutes)
        => new(spell.Kind, spell.Force, spell.Kind == Falling.Dry ? 0f : (float)Math.Clamp(Math.Min(minutes - spell.From, spell.To - minutes) / FadeMinutes, 0, 1));

    /// <summary>How long a storm takes to fill the puddles, and how long full ones take to dry: about 3 and 8 minutes.</summary>
    internal const double FillMinutes = 60, DryMinutes = 160;

    /// <summary>How much rain lies on open ground, from 0 to 1. It follows from the clock as the rain itself does.</summary>
    internal static float Wet(string zone) => Wet(zone, GameClock.Exact);

    internal static float Wet(string zone, double minutes)
    {
        var left = Left.TryGetValue(JoinedZones.WholeOf(zone), out var l) && l.At <= minutes ? l : (At: double.MinValue, Wet: 0f);
        if (Forced.TryGetValue(JoinedZones.WholeOf(zone), out var set)) return (float)Soak(left.Wet, set, left.At, minutes);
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
        return (float)Math.Max(Math.Max(wet, StormWet(zone, minutes)), left.Wet - (minutes - left.At) / DryMinutes);
    }

    /// <summary>What the last great storms left on the ground.</summary>
    private static double StormWet(string zone, double minutes)
    {
        if (ZoneMood.Of(zone).Storm != StormKind.Thunder) return 0;
        double wet = 0, at = double.MinValue;
        long stretch = (long)Math.Floor(minutes / StormEvery);
        for (long s = stretch - 1; s <= stretch; s++)
        {
            if (StormOf(zone, s) is not { } storm || storm.From >= minutes) continue;
            storm = Cut(zone, storm);
            wet = Soak(Math.Max(0, wet - Math.Max(0, storm.From - at) / DryMinutes), storm, storm.From, Math.Min(storm.To, minutes));
            at = storm.To;
        }
        return minutes > at ? Math.Max(0, wet - (minutes - at) / DryMinutes) : wet;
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
        foreach (char c in JoinedZones.WholeOf(zone)) hash = (hash ^ c) * 16777619;
        return (int)((hash ^ (uint)cycle * 2654435761) & 0x7fffffff);
    }
}
