using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// The servers that players pick by name. The game comes with some (server.txt and servers.txt), and those pass on where the others
/// are, so a new or moved server needs no new version. The names are what each server calls itself. docs/reference/online.md.
/// </summary>
internal static class ServerList
{
    internal const int Most = 20, LongestAddress = 100, LongestName = 40;

    /// <summary>Kept in server-list.json.</summary>
    private sealed class Kept
    {
        /// <summary>What the game came with when a server last passed on its list. A new version that brings others goes first again.</summary>
        public string Shipped { get; set; } = "";
        public List<string> Servers { get; set; } = [];
        /// <summary>What the server at each address calls itself.</summary>
        public Dictionary<string, string> Names { get; set; } = [];
    }

    /// <summary>Where the servers are, in the order in which they are offered.</summary>
    internal static List<string> Read()
    {
        var shipped = Shipped();
        var kept = Load();
        return Clean(kept.Servers.Count > 0 && kept.Shipped == Mark(shipped) ? kept.Servers : shipped.Select(s => s.Where));
    }

    internal static bool Has(string where) => Read().Contains(where, StringComparer.OrdinalIgnoreCase);

    /// <summary>What the server there calls itself, or what the game knows it by until it has answered once.</summary>
    internal static string NameOf(string where)
    {
        if (Load().Names.GetValueOrDefault(Key(where)) is { Length: > 0 } name) return name;
        return Shipped().Find(s => s.Where.Equals(where, StringComparison.OrdinalIgnoreCase)).Name is { Length: > 0 } given ? given : where;
    }

    internal static void Remember(string where, string name)
    {
        name = Tidy(name);
        var kept = Load();
        if (name == "" || kept.Names.GetValueOrDefault(Key(where)) == name) return;
        kept.Names[Key(where)] = name;
        Store(kept);
    }

    /// <summary>A server that has proved itself says which there are. Only one that players were offered may do that, or anybody's server could put itself in front of them.</summary>
    internal static void Learn(string from, IReadOnlyList<string> servers)
    {
        var all = Clean(servers);
        var before = Read();
        if (all.Count == 0 || !before.Contains(from, StringComparer.OrdinalIgnoreCase) || all.SequenceEqual(before)) return;
        var kept = Load();
        (kept.Shipped, kept.Servers) = (Mark(Shipped()), all);
        Store(kept);
    }

    /// <summary>What a server sends behind its greeting.</summary>
    internal static void Write(BinaryWriter writer, IReadOnlyList<string> servers)
    {
        var all = Clean(servers);
        writer.Write((byte)all.Count);
        foreach (string where in all) writer.Write(where);
    }

    /// <summary>Older servers send none.</summary>
    internal static List<string> ReadFrom(BinaryReader reader)
    {
        if (reader.BaseStream.Position >= reader.BaseStream.Length) return [];
        try
        {
            int count = Math.Min((int)reader.ReadByte(), Most);
            return Enumerable.Range(0, count).Select(_ => reader.ReadShort(LongestAddress)).ToList();
        }
        catch (Exception ex) when (ex is EndOfStreamException or InvalidDataException or FormatException) { return []; }
    }

    /// <summary>Whether this can be the address of a server, with or without a port.</summary>
    internal static bool Fits(string where) => where.Length <= LongestAddress && where.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or ':') && KnownServer.Split(where) != null;

    private static List<string> Clean(IEnumerable<string> servers) => servers.Where(Fits).Select(Short).Distinct(StringComparer.OrdinalIgnoreCase).Take(Most).ToList();

    /// <summary>Without the usual port, as <see cref="KnownServer.Where"/> writes it.</summary>
    private static string Short(string where) => KnownServer.Split(where) is { } parts ? new KnownServer { Address = parts.Address, Port = parts.Port }.Where : where;

    private static string Key(string where) => where.ToLowerInvariant();
    private static string Mark(IEnumerable<(string Where, string Name)> shipped) => string.Join(' ', shipped.Select(s => Key(s.Where)));
    private static string Tidy(string name) => string.Concat(name.Where(c => !char.IsControl(c)).Take(LongestName)).Trim();

    /// <summary>server.txt, for which the setup was made, then servers.txt: a line for each server, "address = name".</summary>
    private static List<(string Where, string Name)> Shipped()
    {
        var all = new List<(string Where, string Name)>();
        if (HandedServer.Read() is { } handed) all.Add((handed.Where, handed.Name));
        string path = System.Environment.GetEnvironmentVariable("CAMP_CHECK_SERVERS_FILE")
            ?? (EqTools.Packaged ? Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!, "servers.txt")
            // A check must not greet real servers.
            : UserFolder.Test == null && EqPlace.Project is { } project ? Path.Combine(project, EqPlace.FolderName, "servers.txt") : "");
        try
        {
            if (File.Exists(path))
                all.AddRange(File.ReadAllLines(path).Where(l => !l.TrimStart().StartsWith('#')).Select(l => l.Split('=', 2, StringSplitOptions.TrimEntries)).Select(p => (p[0], Tidy(p.ElementAtOrDefault(1) ?? ""))));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("servers.txt could not be read: " + ex.Message); }
        return all.Where(s => Fits(s.Where)).Select(s => (Short(s.Where), s.Name)).DistinctBy(s => Key(s.Item1)).ToList();
    }

    private static Kept Load()
    {
        try
        {
            string path = Path.Combine(KnownServer.Folder, "server-list.json");
            if (File.Exists(path)) return JsonSerializer.Deserialize<Kept>(File.ReadAllText(path)) ?? new();
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { GD.PushWarning("The names of the servers could not be read: " + ex.Message); }
        return new();
    }

    private static void Store(Kept kept)
    {
        try { WorldSave.Store(KnownServer.Folder, "server-list", JsonSerializer.Serialize(kept)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("The names of the servers could not be kept: " + ex.Message); }
    }
}
