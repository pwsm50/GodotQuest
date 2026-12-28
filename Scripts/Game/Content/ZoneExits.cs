using System.Text.Json;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Content;

/// <summary>Where a zone line leads, in server coordinates. A missing coordinate or heading stays what it was.</summary>
internal sealed record ZoneExit(string To, float? X = null, float? Y = null, float? Z = null, float? H = null, float ShiftX = 0f)
{
    /// <summary>The arrival for someone who leaves from the given server coordinates.</summary>
    internal SpellDestination From(float x, float y, float z, float heading)
        => new(To, X ?? x + ShiftX, Y ?? y, Z ?? z, H ?? heading, AnyHeight: Z == null);
}

/// <summary>A ship at a pier. Dock is a spot on the pier beside it.</summary>
internal sealed record Ferry(string Name, string Zone, float[] At, float[] Dock, ZoneExit To);

/// <summary>A circle that takes whoever stands in it to another zone: the spires on Norrath and the platforms of the Nexus. Reach is in EverQuest units.</summary>
internal sealed record Portal(string Name, string Zone, float[] At, float Reach, ZoneExit To);

/// <summary>
/// Every zone's name, expansion and ways out, the boats and the travel spells, from ZoneLines.json. tools/build-zone-lines.cjs
/// writes that file, and docs/reference/zone-lines.md explains it.
/// </summary>
internal static class ZoneExits
{
    private sealed record ZoneRow(string Name, int Era, Dictionary<int, ZoneExit>? Lines, float[]? Safe);
    internal sealed record TravelSpell(string Name, string Class, int Level, float Mana, float Cast, float Recast, bool Group, ZoneExit? At, int Era = 0);
    private sealed record Table(Dictionary<string, ZoneRow> Zones, List<Ferry> Boats, List<Portal> Portals, List<TravelSpell> Spells);

    private static readonly Lazy<Table> Data = new(() =>
    {
        using var stream = typeof(ZoneExits).Assembly.GetManifestResourceStream("ZoneLines.json") ?? throw new InvalidOperationException("ZoneLines.json is not embedded");
        return JsonSerializer.Deserialize<Table>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    });

    internal static IReadOnlyList<Ferry> Boats => Data.Value.Boats;
    internal static IReadOnlyList<Portal> Portals => Data.Value.Portals;
    internal static IReadOnlyList<TravelSpell> Spells => Data.Value.Spells;
    internal static IEnumerable<string> Zones => Data.Value.Zones.Keys;
    internal static bool Knows(string zone) => Data.Value.Zones.ContainsKey(zone);
    internal static string NameOf(string zone) => Data.Value.Zones.TryGetValue(zone, out var row) ? row.Name : zone;
    internal static IReadOnlyDictionary<int, ZoneExit> Of(string zone)
        => Data.Value.Zones.TryGetValue(zone, out var row) && row.Lines != null ? row.Lines : new Dictionary<int, ZoneExit>();

    /// <summary>Where Evacuate and Succor lead to in a zone.</summary>
    internal static SpellDestination? SafePoint(string zone)
        => Data.Value.Zones.TryGetValue(zone, out var row) && row.Safe is [var x, var y, var z] ? new(zone, x, y, z, 0f) : null;

    /// <summary>What the host has not unlocked stays closed, but someone already in such a zone can move around in its era.</summary>
    internal static bool IsOpen(string from, string to) => Era(to) <= Math.Max(Expansions.Open, Era(from));
    /// <summary>The expansion that a zone came with.</summary>
    internal static int Era(string zone) => Data.Value.Zones.TryGetValue(zone, out var row) ? row.Era : 0;
}
