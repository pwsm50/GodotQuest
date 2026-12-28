using System.Text.Json;

namespace CampCheck.Game.Content;

/// <summary>
/// Where a creature stands on a lift, and the floor beside it at both ends. In EverQuest's coordinates. The model of a lift
/// says where that is, and a server has no models, so the check gfaydark:spots measures it once. See docs/reference/doors.md.
/// </summary>
/// <param name="Deck">On the lift while it is at the bottom.</param>
/// <param name="Top">On the lift while it is at the top.</param>
internal sealed record LiftSpot(string Zone, int Id, float[] Deck, float[] Low, float[] Top, float[] High)
{
    private static LiftSpot[]? _all;

    internal static LiftSpot[] All
    {
        get
        {
            if (_all != null) return _all;
            using var stream = typeof(LiftSpot).Assembly.GetManifestResourceStream("LiftSpots.json")!;
            return _all = JsonSerializer.Deserialize<LiftSpot[]>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        }
    }
}
