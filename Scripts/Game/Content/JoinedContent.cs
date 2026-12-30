using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Nodes;
using CampCheck.Shared;

namespace CampCheck.Game.Content;

/// <summary>
/// What lives in a joined zone (JoinedZones): the creatures, routes, events and things on the ground of its parts, moved to where
/// their ground lies now. It is put together from the parts' own files when it is read. docs/reference/joined-zones.md
/// </summary>
internal static class JoinedContent
{
    private static readonly ConcurrentDictionary<(string Zone, string From), byte[]?> Made = new();

    /// <summary>The data of a joined zone in the form of a file of one zone, or null when none of its parts has any.</summary>
    internal static JsonDocument? Open(JoinedZone zone, string from)
        => Made.GetOrAdd((zone.Code, from), _ => Join(zone, part => ZonePopulation.Open(part.Code, from) is { } doc ? doc.RootElement : null)) is { } bytes ? JsonDocument.Parse(bytes) : null;

    /// <summary>The same for the later creatures of QuestSupply.</summary>
    internal static JsonElement? Supply(JoinedZone zone)
        => Made.GetOrAdd((zone.Code, "Supply"), _ => Join(zone, part => QuestSupply.In(part.Code))) is { } bytes ? JsonDocument.Parse(bytes).RootElement : null;

    private static byte[]? Join(JoinedZone zone, Func<ZonePart, JsonElement?> open)
    {
        JsonObject? all = null;
        foreach (var part in zone.Parts)
        {
            if (open(part) is not { } data) continue;
            var mine = JsonNode.Parse(data.GetRawText())!.AsObject();
            Move(zone, part, mine);
            if (all == null) { all = mine; continue; }
            foreach (var (name, value) in mine.ToList())
            {
                mine.Remove(name);
                if (value is JsonObject more && all[name] is JsonObject known)
                    foreach (var (key, entry) in more.ToList())
                    {
                        more.Remove(key);
                        // Creatures and groups have one number in all zones.
                        if (!known.TryAdd(key, entry) && name is not ("types" or "groups" or "joins")) throw new InvalidOperationException($"{zone.Code}: two parts have {name} {key}");
                    }
                else if (value is JsonArray rows && all[name] is JsonArray list && name != "repop")
                    foreach (var row in rows.ToList()) { rows.Remove(row); list.Add(row); }
                else if (!all.ContainsKey(name)) all[name] = value;
            }
        }
        if (all == null) return null;
        all["zone"] = zone.Code;
        all["name"] = zone.Name;
        return JsonSerializer.SerializeToUtf8Bytes(all);
    }

    /// <summary>Everything that has a place gets its new one, and what is numbered zone by zone gets numbers of its own.</summary>
    private static void Move(JoinedZone zone, ZonePart part, JsonObject data)
    {
        void Shift(JsonArray at, int index, float by) { if (by != 0) at[index] = at[index]!.GetValue<float>() + by; }
        void Place(JsonNode? at) { if (at is JsonArray p) { Shift(p, 0, part.ShiftX); Shift(p, 1, part.ShiftY); if (p.Count > 2) Shift(p, 2, part.ShiftZ); } }
        bool Own(JsonNode at) => zone.At(at[0]!.GetValue<float>(), at[1]!.GetValue<float>()) == part;
        void Box(JsonNode? box) { if (box is JsonArray b) { Shift(b, 0, part.ShiftX); Shift(b, 1, part.ShiftX); Shift(b, 2, part.ShiftY); Shift(b, 3, part.ShiftY); } }
        void Number(JsonNode of, string name) { if (of[name] is JsonValue v) of[name] = zone.Number(part, v.GetValue<int>()); }
        IEnumerable<JsonNode> Rows(string name) => data[name] is JsonArray rows ? rows.Select(r => r!) : data[name] is JsonObject named ? named.Select(r => r.Value!) : [];

        foreach (var group in Rows("groups")) Box(group["box"]);
        foreach (var route in Rows("grids"))
        {
            var stops = route["w"]!.AsArray();
            foreach (var stop in stops) Place(stop);
            // Behind a rock wall there is no ground of this part any more, but where the border is open one can go on.
            bool Reached(JsonNode at) => Own(at) || zone.Opening is { } open && open.Has(at[0]!.GetValue<float>(), at[1]!.GetValue<float>());
            if (zone.Cliffs && stops.Any(s => Own(s!)))
                foreach (var stop in stops.Where(s => !Reached(s!)).ToList()) stops.Remove(stop);
        }
        if (data["grids"] is JsonObject routes)
            foreach (var (name, route) in routes.ToList()) { routes.Remove(name); routes[zone.Number(part, int.Parse(name)).ToString()] = route; }
        foreach (var condition in Rows("conditions")) Number(condition, "id");
        foreach (var point in Rows("points"))
        {
            Place(point["at"]);
            if (part.ShiftZ != 0 && point["floor"] is JsonValue floor) point["floor"] = floor.GetValue<float>() + part.ShiftZ;
            Number(point, "grid");
            if (point["c"] is JsonArray when) when[0] = zone.Number(part, when[0]!.GetValue<int>());
        }
        foreach (var thing in Rows("ground"))
        {
            Box(thing["box"]);
            if (part.ShiftZ != 0) thing["z"] = (thing["z"]?.GetValue<float>() ?? 0) + part.ShiftZ;
        }
        foreach (var e in Rows("events"))
        {
            if (e["at"] is JsonArray places) foreach (var at in places) Place(at);
            Number(e, "grid");
        }
        if (data["repop"] is JsonArray repop) repop[1] = zone.Number(part, repop[1]!.GetValue<int>());
    }

    private static readonly ConcurrentDictionary<string, Dictionary<int, string>> Homes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The zone that a creature of a joined zone comes from. Tables of loot, classes and scripts go by it. In any other zone it is that zone.</summary>
    internal static string HomeOf(string zone, int type)
        => JoinedZones.Find(zone) is not { } joined ? zone : Known(joined).GetValueOrDefault(type) ?? joined.Parts[0].Code;

    /// <summary>For NpcDef.OldZone: Greater Faydark when a creature that its quests bring to a joined zone is from there.</summary>
    internal static string? OwnListOf(string zone, int type)
        => JoinedZones.Find(zone) is { } joined && joined.Part("gfaydark") != null && Known(joined).GetValueOrDefault(type) == "gfaydark" ? "gfaydark" : null;

    private static Dictionary<int, string> Known(JoinedZone joined)
        => Homes.GetOrAdd(joined.Code, _ =>
        {
            var found = new Dictionary<int, string>();
            foreach (var part in joined.Parts)
                foreach (int id in (ZonePopulation.Load(part.Code) ?? ZonePopulation.LoadQuests(part.Code)).Types.Keys) found.TryAdd(id, part.Code);
            return found;
        });
}
