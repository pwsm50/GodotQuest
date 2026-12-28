using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using CampCheck.Game;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// What tells one computer from another, so that a server can notice a banned player who comes back with a new account. The page
/// "Anti-Cheat Measures" at the login names the kinds of data but not these points, so that nobody has a list of what to change. docs/reference/anti-cheat.md.
/// </summary>
internal static class Traits
{
    internal const string Computer = "computer", Installation = "installation", Screens = "screens", Graphics = "graphics", Processor = "processor", Memory = "memory", System = "system", Clock = "timezone", Language = "language";
    internal const int Most = 16, MostLetters = 200;

    /// <summary>For the checks: as if the game ran on another computer.</summary>
    internal static List<(string Kind, string Value)>? ForTest;

    /// <summary>What the game tells a server after the login.</summary>
    /// <param name="world">Mixed into the numbers of the computer and the installation, so that they are others on every server and never leave the computer as they are.</param>
    internal static List<(string Kind, string Value)> Own(string world)
    {
        var all = new List<(string, string)>();
        void Add(string kind, Func<string> read)
        {
            string value;
            try { value = read().Trim(); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or TimeZoneNotFoundException or CultureNotFoundException or InvalidOperationException) { return; }
            if (value != "") all.Add((kind, value.Length > MostLetters ? value[..MostLetters] : value));
        }
        Add(Computer, () => OS.GetUniqueId() is { Length: > 0 } id ? Scramble(world, id) : "");
        Add(Installation, () => Scramble(world, InstallationId()));
        Add(Screens, () => DisplayServer.GetName() == "headless" ? "" : string.Join(", ", Enumerable.Range(0, DisplayServer.GetScreenCount()).Select(i => DisplayServer.ScreenGetSize(i)).Select(s => $"{s.X}x{s.Y}").Order(StringComparer.Ordinal)));
        Add(Graphics, RenderingServer.GetVideoAdapterName);
        Add(Processor, () => $"{OS.GetProcessorName()} ({OS.GetProcessorCount()})");
        Add(Memory, () => OS.GetMemoryInfo().TryGetValue("physical", out var bytes) && bytes.AsInt64() > 0 ? $"{Math.Round(bytes.AsInt64() / (double)(1 << 30))} GB" : "");
        Add(System, () => $"{OS.GetName()} {OS.GetVersion()}");
        Add(Clock, () => TimeZoneInfo.Local.Id);
        Add(Language, OS.GetLocale);
        return all;
    }

    /// <summary>A number by chance that the game makes once and keeps.</summary>
    private static string InstallationId()
    {
        string path = UserFolder.File("installation.txt");
        if (File.Exists(path) && File.ReadAllText(path).Trim() is { Length: 32 } known) return known;
        string made = Convert.ToHexString(global::System.Security.Cryptography.RandomNumberGenerator.GetBytes(16));
        File.WriteAllText(path, made);
        return made;
    }

    /// <summary>The same words always give the same letters, and nobody can read the words out of them.</summary>
    internal static string Scramble(string key, string words) => Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(key), Encoding.UTF8.GetBytes(words)))[..24];
}
