using System.Text.Json;
using System.Text.RegularExpressions;

namespace CampCheck.Panel;

/// <summary>One release: the players' setup and the server, made from the same commit.</summary>
/// <param name="Version">The build, as the server names it.</param>
/// <param name="Number">As the players know it, such as beta-v1.0.0.</param>
/// <param name="Made">When the server began to run it, in UTC.</param>
/// <param name="Setup">The setup's file name in the project's folder dist.</param>
/// <param name="Needed">Whether setups from before can no longer join.</param>
/// <param name="Sent">Whether the setup is behind the players' download link.</param>
internal sealed record Release(string Server, string Version, string Number, int Protocol, DateTime Made, string Setup, string News, bool Needed = false, bool Sent = false);

/// <summary>
/// The releases made on this computer. The last two setups are in the project's folder dist, for handing out. The unpacked game of the newest one lies in
/// %LOCALAPPDATA%\CampCheck\released: run.ps1 starts it when the project's own game is too new for the server. docs/reference/releases.md
/// </summary>
internal sealed partial class Shelf(string project)
{
    private const int Kept = 2, Remembered = 100;
    internal const string NewsFile = "What is new.txt";
    private static string Home => Path.Combine(Environment.GetEnvironmentVariable("EQ_PANEL_FOLDER") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CampCheck"), "released");
    /// <summary>Beside the finished ones, so that moving them there copies nothing.</summary>
    internal static string Work => Path.Combine(Home, "work");
    private static string ListFile => Path.Combine(Home, "releases.json");
    private string Dist => Path.Combine(project, "dist");
    private List<Release> _all = Read();

    /// <summary>The newest first.</summary>
    internal IReadOnlyList<Release> All => _all;
    internal string Login => Path.Combine(project, "eq-files", "login.json");
    /// <summary>Holds the players' download address. It is a secret, so it is neither on GitHub nor in the setup.</summary>
    private string Address { get { try { return File.ReadAllText(Path.Combine(project, "eq-files", "download-address.txt")).Trim(); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ""; } } }
    internal string? PathOf(Release release) => Path.Combine(Dist, release.Setup) is var file && File.Exists(file) ? file : null;

    private static List<Release> Read()
    {
        try { return JsonSerializer.Deserialize<List<Release>>(File.ReadAllText(ListFile)) ?? []; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return []; }
    }

    /// <summary>The server runs it now, so it takes the place of the one before.</summary>
    internal void Add(Release release, string setup, string game)
    {
        Directory.CreateDirectory(Dist);
        File.Move(setup, Path.Combine(Dist, release.Setup), true);
        File.WriteAllText(Path.Combine(Dist, NewsFile), release.News.ReplaceLineEndings());
        string place = Path.Combine(Home, release.Version);
        Clean(place);
        Directory.Move(game, place);
        var before = _all.Where(r => r.Version != release.Version).ToList();
        _all = [release, .. before.Take(Remembered - 1)];
        // Written before anything goes away.
        Write();
        foreach (string file in before.Skip(Kept - 1).Select(r => r.Setup).Where(s => _all.Take(Kept).All(r => r.Setup != s)))
            try { File.Delete(Path.Combine(Dist, file)); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        // Whoever still plays the one before keeps its files open. It goes with the next release then.
        foreach (string old in Directory.GetDirectories(Home).Where(d => d != place && d != Work)) Clean(old);
    }

    /// <summary>The setup is behind the download link now.</summary>
    internal void Sent(Release release) { _all = [.. _all.Select(r => r.Version == release.Version ? r with { Sent = true } : r)]; Write(); }

    /// <summary>In one step, because the game's start reads it.</summary>
    private void Write()
    {
        string draft = ListFile + ".new";
        File.WriteAllText(draft, JsonSerializer.Serialize(_all, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(draft, ListFile, true);
    }

    internal static void Clean(string folder)
    {
        try { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    // ------------------------------------------------------------------------------------------------ what is new, for the players

    /// <summary>What Discord takes in one message.</summary>
    private const int PostLength = 2000;

    /// <summary>
    /// The post about a release, for Discord. Paul wants every one laid out exactly alike: only the number and the changes differ. Empty as long as the
    /// download address is not known on this computer.
    /// </summary>
    internal string PostOf(Release release)
    {
        const string more = "- More on the download page";
        if (Address == "") return "";
        var post = new System.Text.StringBuilder($"# CampCheck {release.Number}\nQuit the game, then download and run the new setup file. It installs over the old one. Your characters and settings stay.\n**Download:** <{Address}>\n## What's new");
        string[] lines = [.. release.News.Split('\n').Where(l => l.StartsWith("- "))];
        if (lines.Length == 0) lines = ["- Small repairs"];
        for (int i = 0; i < lines.Length; i++)
        {
            int rest = i == lines.Length - 1 ? 0 : 1 + more.Length;
            if (post.Length + 1 + lines[i].Length + rest > PostLength) return post.Append('\n').Append(more).ToString();
            post.Append('\n').Append(lines[i]);
        }
        return post.ToString();
    }

    [GeneratedRegex(@"\[([^\]]+)\]\([^)]*\)")] private static partial Regex Link();
    /// <summary>What only somebody with the project or a server of their own can use.</summary>
    [GeneratedRegex(@"\.cmd\b|\.sh\b|\.ps1\b|control panel|\bFor hosts\b|\bdebug", RegexOptions.IgnoreCase)] private static partial Regex Inside();

    /// <summary>The lines that the changelog has gained, under their headings. Nothing if the one before is not known, because the whole changelog is no news.</summary>
    internal static string NewsOf(string before, string after)
    {
        if (before == "") return "";
        var known = before.Split('\n').Select(l => l.Trim()).ToHashSet();
        var said = new List<string>();
        string heading = "", shown = "";
        foreach (string line in after.Split('\n').Select(l => l.Trim()))
        {
            if (line.StartsWith("## ")) heading = line[3..].Replace("Unreleased — ", "").Trim();
            if (!line.StartsWith("- ") || known.Contains(line) || Inside().IsMatch(line)) continue;
            if (heading != shown) { if (said.Count > 0) said.Add(""); said.Add(shown = heading); }
            said.Add(Link().Replace(line, "$1").Replace("**", "").Replace("`", ""));
        }
        return string.Join('\n', said);
    }
}
