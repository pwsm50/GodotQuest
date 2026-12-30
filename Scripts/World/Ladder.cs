using System.Text.Json;
using Godot;

namespace CampCheck.World;

/// <summary>
/// A ladder that EverQuest placed in a zone, as a line that the climber's feet follow. tools/build-ladders.cjs measures
/// them all and writes Ladders.json. See docs/reference/ladders.md.
/// </summary>
/// <param name="Foot">The feet at the lower end, in meters.</param>
/// <param name="Top">The feet at the upper end.</param>
/// <param name="Toward">Level, from the climber to the rungs.</param>
/// <param name="Half">Half the width of the rungs.</param>
/// <param name="Off">Where one stands after climbing off at the top, at the height of <paramref name="Top"/>. Null where the ladder leads nowhere.</param>
internal sealed record Ladder(string Zone, Vector3 Foot, Vector3 Top, Vector3 Toward, float Half, Vector3? Off)
{
    private sealed record Row(string Zone, float[] Low, float[] High, float[] Face, float Half, float[]? Off);

    private static ILookup<string, Ladder>? _all;

    internal static IReadOnlyList<Ladder> In(string zone) => Shared.JoinedZones.Find(zone) is not { } joined ? [.. (_all ??= Load())[zone]]
        : [.. joined.Parts.SelectMany(p => In(p.Code).Select(l => (Part: p, Ladder: l.Moved(zone, new Vector3(-p.ShiftY, p.ShiftZ, p.ShiftX) * .3048f)))).Where(l => joined.At(l.Ladder.Foot.Z / .3048f, l.Ladder.Foot.X / -.3048f) == l.Part).Select(l => l.Ladder)];

    private Ladder Moved(string zone, Vector3 by) => new(zone, Foot + by, Top + by, Toward, Half, Off + by);

    private static ILookup<string, Ladder> Load()
    {
        using var stream = typeof(Ladder).Assembly.GetManifestResourceStream("Ladders.json") ?? throw new InvalidOperationException("Ladders.json is not embedded");
        static Vector3 At(float[] v) => new(v[0], v[1], v[2]);
        return JsonSerializer.Deserialize<Row[]>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!
            .ToLookup(r => r.Zone, r => new Ladder(r.Zone, At(r.Low), At(r.High), new Vector3(r.Face[0], 0f, r.Face[1]).Normalized(), r.Half, r.Off is { } off ? At(off) : null), StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Flat enough to run up like any hill, at full speed. Seven ladders are, between 48 and 63 degrees. The next one has 70.
    /// </summary>
    internal bool IsRamp { get; } = Mathf.RadToDeg(MathF.Atan2(Top.Y - Foot.Y, new Vector2(Top.X - Foot.X, Top.Z - Foot.Z).Length())) <= Player.PlayerController.FullSpeedDegrees;

    /// <summary>How far the rungs are in front of the feet on the line, level.</summary>
    private const float ToRungs = .36f;

    /// <summary>
    /// The ground of a zone with a smooth surface over the ladders that are run up. Only their rungs are solid, and small
    /// races would stick between them.
    /// </summary>
    internal static float[] WithRamps(string zone, float[] ground)
    {
        var ramps = In(zone).Where(l => l.IsRamp).ToArray();
        if (ramps.Length == 0) return ground;
        var all = new List<float>(ground);
        foreach (var l in ramps)
        {
            // It starts a little inside the ground.
            Vector3 up = (l.Top - l.Foot).Normalized(), near = l.Foot - up * .5f + l.Toward * ToRungs, far = l.Top + l.Toward * ToRungs, wide = l.Side * l.Half;
            foreach (var p in new[] { near - wide, near + wide, far + wide, near - wide, far + wide, far - wide }) all.AddRange([p.X, p.Y, p.Z]);
        }
        return [.. all];
    }

    internal Vector3 Side => new(-Toward.Z, 0f, Toward.X);
    internal float Yaw => MathF.Atan2(Toward.X, Toward.Z);

    /// <summary>The place on the line at this height. A ladder may lean.</summary>
    internal Vector3 At(float height) => Foot.Lerp(Top, Math.Clamp((height - Foot.Y) / (Top.Y - Foot.Y), 0f, 1f));
}
