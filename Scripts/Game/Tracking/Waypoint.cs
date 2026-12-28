using Godot;

namespace CampCheck.Game.Tracking;

/// <summary>A place on the map that somebody wants to go to.</summary>
/// <param name="At">The floor that the map shows there.</param>
/// <param name="Floors">The heights of all floors there. When no way leads to the shown one, such as a roof, another will do.</param>
/// <param name="Zone">The name of the zone behind it when it is a zone line, or empty.</param>
internal sealed record WaypointPlace(Vector3 At, IReadOnlyList<float> Floors, string Zone = "");

/// <summary>
/// The one waypoint of this player, until they reach it, clear it or leave the zone. Everyone has it, whether they can track or not.
/// It exists only in the player's own game. The maps, the compass and the wisp read it.
/// </summary>
internal sealed class Waypoint
{
    internal const float ReachedMeters = 4;

    internal WaypointPlace? Place { get; private set; }
    /// <summary>Goes up with every change. It also tells one waypoint from the next.</summary>
    internal int Version { get; private set; }

    internal void Set(WaypointPlace? place)
    {
        Place = place;
        Version++;
    }

    /// <summary>Whether someone stands there.</summary>
    /// <param name="found">The height of the floor that the way leads to, or null when it is not known.</param>
    internal static bool IsReached(WaypointPlace place, Vector3 feet, float? found)
    {
        if (new Vector2(place.At.X - feet.X, place.At.Z - feet.Z).Length() > ReachedMeters) return false;
        return found is { } y ? MathF.Abs(y - feet.Y) <= ReachedMeters : MathF.Abs(place.At.Y - feet.Y) <= ReachedMeters || place.Floors.Any(f => MathF.Abs(f - feet.Y) <= ReachedMeters);
    }
}
