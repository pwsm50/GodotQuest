using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using CampCheck.Game.Content;
using CampCheck.Shared;

namespace CampCheck.Game.Quests;

/// <summary>What the scripts of a zone say about one creature that they bring.</summary>
internal sealed class ScriptArrival
{
    /// <summary>What brings it, one sentence each.</summary>
    public List<string> Causes { get; } = [];
    /// <summary>Exact places in EverQuest's own coordinates, as far as a script names them.</summary>
    public List<(float X, float Y, float Z)> Spots { get; } = [];
    /// <summary>A script names it in a call that brings creatures. Otherwise a script only deals with it.</summary>
    public bool Certain { get; set; }
}

/// <summary>
/// Reads out of the quest scripts, without running them, which creatures they bring, on what occasion and where. It is for the
/// bestiary, so what it can't make out is left open. docs/reference/bestiary.md
/// </summary>
internal static partial class ScriptArrivals
{
    private const int MostCauses = 4;
    private static readonly ConcurrentDictionary<string, Lazy<Dictionary<int, ScriptArrival>>> Zones = new();
    private static readonly Dictionary<int, ScriptArrival> Empty = [];

    internal static ScriptArrival? Of(string zone, int type)
        => (MobCatalog.Catalog.Zone(zone) is var (data, _) ? Zones.GetOrAdd(zone, z => new(() => Read(z, data))).Value : Empty).GetValueOrDefault(type);

    internal static void ReadAll() => MobCatalog.Catalog.Mobs.Select(m => m.Zone).Distinct().AsParallel().ForAll(z => Of(z, 0));

    [GeneratedRegex(@"--\[\[.*?\]\]|--[^\n]*", RegexOptions.Singleline)] private static partial Regex Comment();
    [GeneratedRegex(@"\bfunction\s+([\w.:]+)\s*\(")] private static partial Regex Function();
    [GeneratedRegex(@"\b(\w+)\s*=(?!=)\s*")] private static partial Regex Assignment();
    [GeneratedRegex(@"\b(?:spawn2|unique_spawn)\s*\(")] private static partial Regex Call();
    [GeneratedRegex(@"register_npc_event\s*\(")] private static partial Regex Registration();
    [GeneratedRegex(@"[A-Za-z_]\w*|\d+")] private static partial Regex Word();

    /// <summary>One function of a file. The text before the first one counts as one without a name.</summary>
    private sealed record Part(string Name, string Text, Dictionary<string, HashSet<int>> Names);

    private static Dictionary<int, ScriptArrival> Read(string zone, ZonePopulation data)
    {
        var found = new Dictionary<int, ScriptArrival>();
        foreach (string file in QuestScripts.In(zone).Order(StringComparer.Ordinal))
        {
            // Scripts in a part of a joined zone have that part's coordinates.
            var moved = JoinedZones.Find(zone)?.Part(file[..file.IndexOf('/')]);
            string text = Comment().Replace(QuestScripts.Read(file)!, "");
            var starts = Function().Matches(text);
            var parts = new List<Part> { new("", text[..(starts.Count > 0 ? starts[0].Index : text.Length)], []) };
            for (int i = 0; i < starts.Count; i++)
                parts.Add(new(starts[i].Groups[1].Value, text[starts[i].Index..(i + 1 < starts.Count ? starts[i + 1].Index : text.Length)], []));
            var shared = parts[0].Names;
            // A name can stand for another name, so a few rounds are needed.
            for (int round = 0; round < 3; round++)
                foreach (var part in parts)
                    foreach (Match set in Assignment().Matches(part.Text))
                    {
                        string name = set.Groups[1].Value, value = Value(part.Text, set.Index + set.Length);
                        if (Call().IsMatch(value)) continue;
                        var ids = Ids(value, part, shared, data, 1000);
                        if (ids.Count == 0) continue;
                        var target = name.All(c => char.IsUpper(c) || char.IsDigit(c) || c == '_') ? shared : part.Names;
                        if (!target.TryGetValue(name, out var known)) target[name] = known = [];
                        known.UnionWith(ids);
                    }

            bool isEvent = file.Contains("/encounters/", StringComparison.OrdinalIgnoreCase);
            var handlers = parts.SelectMany(p => Registration().Matches(p.Text).Select(m => (Part: p, Args: Arguments(p.Text, m.Index + m.Length)))).Where(r => r.Args.Count >= 4)
                .Select(r => (Event: r.Args[1].Replace("Event.", "").Trim(), Types: Ids(r.Args[2], r.Part, shared, data, 0), To: r.Args[3].Trim())).ToLookup(r => r.To);
            string? own = isEvent ? null : OwnerOf(zone, file[(file.LastIndexOf('/') + 1)..], data);

            List<string> CausesOf(Part part)
            {
                var causes = new List<string>();
                var seen = new HashSet<string>();
                void Look(Part at, int depth)
                {
                    if (!seen.Add(at.Name) || depth > 4) return;
                    if (at.Name.StartsWith("event_", StringComparison.Ordinal) && !at.Name.StartsWith("event_encounter", StringComparison.Ordinal)) { causes.Add(Sentence(at.Name[6..], own)); return; }
                    if (at.Name == "") return;
                    foreach (var h in handlers[at.Name]) causes.Add(Sentence(h.Event, NameOf(h.Types, data)));
                    if (handlers[at.Name].Any()) return;
                    var calls = new Regex(@"\b" + Regex.Escape(at.Name) + @"\s*\(");
                    foreach (var other in parts) if (other != at && calls.IsMatch(other.Text)) Look(other, depth + 1);
                }
                Look(part, 0);
                if (PhaseOf(zone, file) is { } phase) return [phase];
                // What it follows says more than that some time passes.
                var clear = causes.Where(c => c != Later).Distinct().ToList();
                if (clear.Count == 0) clear = causes.Distinct().ToList();
                if (isEvent) clear.Insert(0, "Part of an event in the zone.");
                return clear;
            }

            var certain = new HashSet<int>();
            foreach (var part in parts)
                foreach (Match call in Call().Matches(part.Text))
                {
                    var args = Arguments(part.Text, call.Index + call.Length);
                    if (args.Count == 0) continue;
                    var ids = Ids(args[0], part, shared, data, 0);
                    if (ids.Count == 0) continue;
                    var causes = CausesOf(part);
                    foreach (int id in ids)
                    {
                        var arrival = For(id);
                        arrival.Certain = true;
                        certain.Add(id);
                        foreach (string cause in causes) Add(arrival, cause);
                        if (args.Count >= 6 && Number(args[3]) is { } x && Number(args[4]) is { } y && Number(args[5]) is { } z)
                        {
                            if ((x != 0 || y != 0) && (x + (moved?.ShiftX ?? 0), y + (moved?.ShiftY ?? 0), z + (moved?.ShiftZ ?? 0)) is var at && !arrival.Spots.Contains(at)) arrival.Spots.Add(at);
                        }
                        else if (args.Count >= 6 && args[3].Contains("self:GetX")) Add(arrival, own != null ? $"It appears where {own} is." : "It appears beside whoever brings it.");
                    }
                }
            // Lists that a script picks from in a way that can't be followed here.
            if (!Call().IsMatch(text)) continue;
            foreach (int id in parts.SelectMany(p => p.Names.Values).SelectMany(v => v).Distinct().Where(id => !certain.Contains(id)))
                Add(For(id), PhaseOf(zone, file) ?? (own != null ? $"Has a part in what {own} does." : "Part of an event in the zone."));
        }
        return found;

        ScriptArrival For(int id) => found.TryGetValue(id, out var known) ? known : found[id] = new();
        static void Add(ScriptArrival to, string cause) { if (to.Causes.Count < MostCauses && !to.Causes.Contains(cause)) to.Causes.Add(cause); }
    }

    private const string Later = "Comes after a while.";

    private static string Sentence(string happening, string? who) => happening switch
    {
        "trade" => $"Comes when {who ?? "somebody"} is given the right items.",
        "say" or "proximity_say" => who == null ? "Comes at the right words." : $"Comes when {who} hears the right words.",
        "death" or "death_complete" => who == null ? "Comes after a death in the zone." : $"Comes when {who} dies.",
        "slay" => $"Comes when {who ?? "a creature there"} kills somebody.",
        "combat" or "hp" or "attack" or "hate_list" or "target_change" => who == null ? "Comes during a fight." : $"Comes during the fight with {who}.",
        "enter" or "exit" or "leave" => who == null ? "Comes when somebody gets near a certain place." : $"Comes when somebody gets near {who}.",
        "waypoint_arrive" or "waypoint_depart" => who == null ? "Comes when a walker reaches a certain place." : $"Comes when {who} reaches a certain place.",
        "click_door" => "Comes when somebody uses a door or a lever.",
        "signal" => who == null ? "Comes when an event calls it." : $"Comes when {who} gets the call to bring it.",
        "spawn" => who == null ? "Comes at the start of an event." : $"Comes together with {who}.",
        "timer" => who == null ? Later : $"{char.ToUpperInvariant(who[0])}{who[1..]} brings it after a while.",
        _ => "Part of an event in the zone.",
    };

    [GeneratedRegex(@"Phase(\d)")] private static partial Regex PhaseNumber();
    private static string? PhaseOf(string zone, string file) => zone != "potimeb" ? null
        : PhaseNumber().Match(file) is { Success: true } phase ? $"Comes in phase {phase.Groups[1].Value} of the Plane of Time." : "Part of the fights in the Plane of Time.";

    /// <summary>The creature that a script belongs to, or null for one that nobody can see.</summary>
    private static string? OwnerOf(string zone, string file, ZonePopulation data)
    {
        if (int.TryParse(file, out int type)) return data.Types.TryGetValue(type, out var known) && !known.Unseen ? known.Name : null;
        string name = file.Trim('#', '_', ' ').Replace('_', ' ').Replace('-', '`');
        // A file for something that is no creature, or for one that this zone does not have, names nobody the player could look for.
        var same = data.Types.Values.Where(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).ToList();
        return same.Count > 0 && same.All(t => t.Unseen) || name is "player" or "" ? null : same.FirstOrDefault()?.Name ?? (data.Types.Count == 0 || zone == "gfaydark" ? name : null);
    }

    private static string? NameOf(HashSet<int> types, ZonePopulation data)
    {
        var names = types.Where(data.Types.ContainsKey).Select(t => data.Types[t]).Where(t => !t.Unseen).Select(t => t.Name).Distinct().ToList();
        return names.Count is 0 or > 2 ? null : string.Join(" or ", names);
    }

    /// <summary>The creatures that an expression can stand for.</summary>
    private static HashSet<int> Ids(string value, Part part, Dictionary<string, HashSet<int>> shared, ZonePopulation data, int least)
    {
        var ids = new HashSet<int>();
        foreach (Match word in Word().Matches(value))
            if (int.TryParse(word.Value, out int id)) { if (id >= least && data.Types.ContainsKey(id)) ids.Add(id); }
            else if (part.Names.TryGetValue(word.Value, out var own)) ids.UnionWith(own);
            else if (shared.TryGetValue(word.Value, out var all)) ids.UnionWith(all);
        return ids;
    }

    private static float? Number(string text) => float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float n) ? n : null;

    /// <summary>What is assigned: the rest of the line, or a whole table.</summary>
    private static string Value(string text, int at)
    {
        if (at < text.Length && text[at] == '{')
        {
            int depth = 0;
            for (int i = at; i < text.Length; i++)
                if (text[i] == '{') depth++;
                else if (text[i] == '}' && --depth == 0) return text[at..i];
        }
        int end = text.IndexOfAny(['\n', ';'], at);
        return end < 0 ? text[at..] : text[at..end];
    }

    /// <summary>The arguments of a call whose bracket has just been opened.</summary>
    private static List<string> Arguments(string text, int at)
    {
        var all = new List<string>();
        int depth = 0, from = at;
        for (int i = at; i < text.Length; i++)
        {
            char c = text[i];
            if (c is '(' or '{' or '[') depth++;
            else if (c is ')' or '}' or ']' && --depth < 0) { all.Add(text[from..i]); return all; }
            else if (c == ',' && depth == 0) { all.Add(text[from..i]); from = i + 1; }
        }
        return all;
    }
}
