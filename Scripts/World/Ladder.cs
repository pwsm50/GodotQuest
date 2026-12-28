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

    internal static IReadOnlyList<Ladder> In(string zone) => [.. (_all ??= Load())[zone]];

    private static ILookup<string, Ladder> Load()
    {
        using var stream = typeof(Ladder).Assembly.GetManifestResourceStream("Ladders.json") ?? throw new InvalidOperationException("Ladders.json is not embedded");
        static Vector3 At(float[] v) => new(v[0], v[1], v[2]);
        return JsonSerializer.Deserialize<Row[]>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!
            .ToLookup(r => r.Zone, r => new Ladder(r.Zone, At(r.Low), At(r.High), new Vector3(r.Face[0], 0f, r.Face[1]).Normalized(), r.Half, r.Off is { } off ? At(off) : null), StringComparer.OrdinalIgnoreCase);
    }

    internal Vector3 Side => new(-Toward.Z, 0f, Toward.X);
    internal float Yaw => MathF.Atan2(Toward.X, Toward.Z);

    /// <summary>The place on the line at this height. A ladder may lean.</summary>
    internal Vector3 At(float height) => Foot.Lerp(Top, Math.Clamp((height - Foot.Y) / (Top.Y - Foot.Y), 0f, 1f));
}
