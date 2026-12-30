using CampCheck.Shared;
using System.Text.Json;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Content;

/// <summary>Where a zone line leads, in server coordinates. A missing coordinate or heading stays what it was.</summary>
internal sealed record ZoneExit(string To, float? X = null, float? Y = null, float? Z = null, float? H = null, float ShiftX = 0f, float ShiftY = 0f, float ShiftZ = 0f)
{
    /// <summary>The arrival for someone who leaves from the given server coordinates.</summary>
    internal SpellDestination From(float x, float y, float z, float heading)
        => new(To, X ?? x + ShiftX, Y ?? y + ShiftY, Z ?? z + ShiftZ, H ?? heading, AnyHeight: Z == null);
}

/// <summary>A circle that takes whoever stands in it to another zone: the spires on Norrath and the platforms of the Nexus. Lengths are in EverQuest units.</summary>
/// <param name="AtOnce">It takes whoever touches it, like a zone line. The others wait for ten seconds.</param>
internal sealed record Portal(string Name, string Zone, float[] At, float Reach, ZoneExit To, bool AtOnce = false, float Down = 13f, float Up = 13f);

/// <summary>
/// Every zone's name, expansion and ways out, and the travel spells, from ZoneLines.json. tools/build-zone-lines.cjs
/// writes that file, and docs/reference/zone-lines.md explains it.
/// </summary>
internal static class ZoneExits
{
    private sealed record ZoneRow(string Name, int Era, Dictionary<int, ZoneExit>? Lines, float[]? Safe);
    internal sealed record TravelSpell(string Name, string Class, int Level, float Mana, float Cast, float Recast, bool Group, ZoneExit? At, int Era = 0);
    private sealed record Table(Dictionary<string, ZoneRow> Zones, List<Portal> Portals, List<TravelSpell> Spells);

    private static readonly Lazy<Table> Data = new(() =>
    {
        using var stream = typeof(ZoneExits).Assembly.GetManifestResourceStream("ZoneLines.json") ?? throw new InvalidOperationException("ZoneLines.json is not embedded");
        var table = JsonSerializer.Deserialize<Table>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        foreach (var joined in JoinedZones.All) Join(table, joined);
        // Everything that led to an old zone leads to the joined one.
        foreach (var row in table.Zones.Values)
            foreach (var (number, exit) in row.Lines?.ToList() ?? []) row.Lines![number] = Now(exit);
        table.Portals.RemoveAll(p => JoinedZones.Around(p.Zone) != null);
        for (int i = 0; i < table.Portals.Count; i++) table.Portals[i] = table.Portals[i] with { To = Now(table.Portals[i].To) };
        for (int i = 0; i < table.Spells.Count; i++) if (table.Spells[i].At is { } at) table.Spells[i] = table.Spells[i] with { At = Now(at) };
        return table;
    });

    /// <summary>The same way with the present place of its end.</summary>
    internal static ZoneExit Now(ZoneExit exit) => JoinedZones.Around(exit.To) is not { } now ? exit : exit with
    {
        To = now.Zone.Code, X = exit.X + now.Part.ShiftX, Y = exit.Y + now.Part.ShiftY, Z = exit.Z + now.Part.ShiftZ,
        ShiftX = exit.ShiftX + now.Part.ShiftX, ShiftY = exit.ShiftY + now.Part.ShiftY, ShiftZ = exit.ShiftZ + now.Part.ShiftZ,
    };

    /// <summary>A joined zone has the ways out of all its parts, except those from one to the other.</summary>
    private static void Join(Table table, JoinedZone zone)
    {
        var rows = zone.Parts.Select(p => (Part: p, Row: table.Zones[p.Code])).ToArray();
        var lines = rows.SelectMany(r => (r.Row.Lines ?? []).Where(l => zone.Part(l.Value.To) == null)
            .Select(l => (Number: zone.Number(r.Part, l.Key), Exit: l.Value with { ShiftX = l.Value.ShiftX - r.Part.ShiftX, ShiftY = l.Value.ShiftY - r.Part.ShiftY, ShiftZ = l.Value.ShiftZ - r.Part.ShiftZ }))).ToDictionary(l => l.Number, l => l.Exit);
        float[]? safe = rows[0].Row.Safe is [var x, var y, var z] ? [x + rows[0].Part.ShiftX, y + rows[0].Part.ShiftY, z + rows[0].Part.ShiftZ] : null;
        table.Zones[zone.Code] = new ZoneRow(zone.Name, rows.Max(r => r.Row.Era), lines, safe);
        foreach (var portal in table.Portals.ToList())
            if (zone.Part(portal.Zone) is { } part) table.Portals.Add(portal with { Zone = zone.Code, At = [portal.At[0] + part.ShiftX, portal.At[1] + part.ShiftY, portal.At[2] + part.ShiftZ, .. portal.At.Skip(3)] });
    }

    internal static IReadOnlyList<Portal> Portals => Data.Value.Portals;
    internal static IReadOnlyList<TravelSpell> Spells => Data.Value.Spells;
    internal static IEnumerable<string> Zones => Data.Value.Zones.Keys.Where(z => JoinedZones.Around(z) == null);
    internal static bool Knows(string zone) => Data.Value.Zones.ContainsKey(zone);
    internal static string NameOf(string zone) => OldNameOf(JoinedZones.Now(zone));
    /// <summary>The name that a part of a joined zone had by itself.</summary>
    internal static string OldNameOf(string zone) => Data.Value.Zones.TryGetValue(zone, out var row) ? row.Name : zone;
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
