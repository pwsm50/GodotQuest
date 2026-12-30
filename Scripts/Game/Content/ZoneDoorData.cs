using CampCheck.Shared;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CampCheck.Game.Content;

[JsonConverter(typeof(JsonStringEnumConverter<DoorKind>))]
internal enum DoorKind { Door, Lever, Lift, Teleporter, Trap, Spinner, Scenery, Hidden }

/// <summary>Where a clicked object takes the player, in EverQuest server coordinates.</summary>
internal sealed record DoorDestination(string Zone, float X, float Y, float Z, float Heading)
{
    /// <summary>The same place in the joined zone, if the old one has become a part of it.</summary>
    internal DoorDestination Now() => JoinedZones.Around(Zone) is { } now ? new(now.Zone.Code, X + now.Part.ShiftX, Y + now.Part.ShiftY, Z + now.Part.ShiftZ, Heading) : this;
}

/// <summary>
/// An object that EverQuest's server places in a zone: a door, lever, lift, teleporter or scenery.
/// Written by tools/import-doors.cjs. Positions are server coordinates, and 512 is a full turn.
/// </summary>
/// <param name="Type">EverQuest's open type, which says how it moves and sounds.</param>
/// <param name="Travel">How far it rises, in EverQuest units.</param>
/// <param name="Inverted">It starts out opened. A lift starts at the top.</param>
/// <param name="Stay">Seconds until it goes back by itself, or 0 for never.</param>
/// <param name="Fixed">A click does nothing, though a lever may still move it.</param>
/// <param name="Trigger">The id of what it moves along with itself.</param>
/// <param name="TriggerType">255 moves only when something else triggers it.</param>
/// <param name="Lock">The Pick Lock skill that opens it. 0 cannot be picked.</param>
/// <param name="Keys">Any of these EverQuest items opens it. An empty list means that the player never can.</param>
/// <param name="OutOfEra">Never there in the state of the world that the game shows.</param>
/// <param name="From">The expansion that brings it to a zone that was there before.</param>
internal sealed record DoorDef(int Id, string Model, DoorKind Kind, float X, float Y, float Z, float Heading, int Type, float Incline = 0f,
    float Size = 100f, float Travel = 0f, bool Inverted = false, float Stay = 5f, bool Fixed = false, int Trigger = 0, int TriggerType = 0,
    int Lock = 0, int[]? Keys = null, DoorDestination? To = null, bool OutOfEra = false, int From = 0)
{
    internal const int OnlyTriggered = 255;
    internal bool Present => !OutOfEra && Expansions.Has(From);
    /// <summary>Takes whoever walks into it, without a click. The entrance of the Temple of Solusek Ro is an unseen one.</summary>
    internal bool ByTouch => Kind == DoorKind.Teleporter && Type == 57;
    internal bool IsLocked => Lock > 0 || Keys != null;
    internal bool Usable => !Fixed && TriggerType != OnlyTriggered && Kind is (DoorKind.Door or DoorKind.Lever or DoorKind.Lift or DoorKind.Teleporter);
}

internal static class ZoneDoorData
{
    private static readonly JsonSerializerOptions Format = new(JsonSerializerDefaults.Web);

    /// <summary>Everything the server places in a zone, also what is not there in this era. Empty for a zone without any.</summary>
    internal static DoorDef[] Load(string zone)
    {
        // Each part gives the doors that stand on its own ground.
        if (JoinedZones.Find(zone) is { } joined)
            return [.. joined.Parts.SelectMany(p => Load(p.Code).Select(d => d with { Id = joined.Number(p, d.Id), Trigger = joined.Number(p, d.Trigger), X = d.X + p.ShiftX, Y = d.Y + p.ShiftY, Z = d.Z + p.ShiftZ })
                .Where(d => joined.At(d.X, d.Y) == p))];
        using var stream = typeof(ZoneDoorData).Assembly.GetManifestResourceStream($"Doors.{zone}.json");
        return stream == null ? [] : [.. JsonSerializer.Deserialize<DoorDef[]>(stream, Format)!.Select(d => d.To == null ? d : d with { To = d.To.Now() })];
    }

    internal static IEnumerable<string> Zones => typeof(ZoneDoorData).Assembly.GetManifestResourceNames()
        .Where(n => n.StartsWith("Doors.") && n.EndsWith(".json")).Select(n => n[6..^5]);
}
