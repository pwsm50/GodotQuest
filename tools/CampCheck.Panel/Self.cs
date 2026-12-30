using System.Diagnostics;
using System.Formats.Tar;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace CampCheck.Panel;

/// <summary>
/// Updates the panel itself. It builds what is on GitHub in a folder of its own and goes on from there, so the project's folder, where others may
/// be working, is only read. docs/reference/control-panel.md, "Updating the panel itself"
/// </summary>
internal sealed partial class Self
{
    private const string Dll = "CampCheck.Panel.dll", Parts = "tools/CampCheck.Panel/parts.txt";
    /// <summary>Holds the page's word for the next panel. An argument could be read by every program on the computer.</summary>
    internal const string WordKey = "EQ_PANEL_WORD";
    private static string Home => Path.Combine(Environment.GetEnvironmentVariable("EQ_PANEL_FOLDER") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CampCheck"), "panel");

    [GeneratedRegex("^[0-9a-f]{40}$")] private static partial Regex Commit();

    private readonly string _project, _godot, _word;
    private readonly int _port;
    private readonly string? _own;
    private readonly string _id = Guid.NewGuid().ToString("N");
    private readonly Lock _lock = new();
    private string _base = "";
    private List<string> _news = [];
    private (string Text, bool Busy, string Problem) _doing = ("", false, "");
    private DateTime _asked;

    /// <param name="own">The commit that this copy was built from, or null in the project's folder.</param>
    internal Self(string project, string godot, int port, string word, string? own) => (_project, _godot, _port, _word, _own) = (project, godot, port, word, own);

    internal bool Busy => _doing.Busy;

    private Task<string> GitAsync(params string[] words) => Builder.RunAsync("git", words, _project, default);

    private async Task<bool> HasAsync(string whole, string part)
    {
        try { await GitAsync("merge-base", "--is-ancestor", part, whole); return true; }
        catch (Problem) { return false; }
    }

    private static List<string> Copies() => Directory.Exists(Home) ? [.. Directory.GetDirectories(Home).Where(d => Commit().IsMatch(Path.GetFileName(d)) && File.Exists(Path.Combine(d, Dll)))] : [];

    /// <summary>The panel from the project's folder lets a newer copy go on in its place. False when there is none.</summary>
    internal async Task<bool> HandOverAsync(string[] args)
    {
        if (_own != null) return false;
        foreach (string copy in Copies().OrderByDescending(Directory.GetCreationTimeUtc))
            if (!await HasAsync("HEAD", Path.GetFileName(copy)))
            {
                Begin(copy, args.Contains("--no-window") ? ["--no-window"] : []);
                return true;
            }
        return false;
    }

    private void Begin(string copy, string[] more)
    {
        var start = new ProcessStartInfo("dotnet", [Path.Combine(copy, Dll), "--project", _project, "--godot", _godot, "--port", _port.ToString(), "--own", Path.GetFileName(copy), "--after", Environment.ProcessId.ToString(), .. more]) { WorkingDirectory = _project, CreateNoWindow = true };
        start.Environment[WordKey] = _word;
        try { Process.Start(start)!.Dispose(); }
        catch (System.ComponentModel.Win32Exception) { throw new Problem("The new panel could not be started. This one goes on."); }
    }

    /// <summary>Only once this panel has the port, so that no other one is running from there.</summary>
    internal async Task ReadyAsync()
    {
        try { _base = _own ?? (await GitAsync("rev-parse", "HEAD")).Trim(); } catch (Problem) { }
        if (Directory.Exists(Home)) foreach (string old in Directory.GetDirectories(Home).Where(d => Path.GetFileName(d) != _own)) Clean(old);
    }

    /// <summary>Looks on GitHub every 20 minutes, while the page is open.</summary>
    internal void Look()
    {
        lock (_lock)
        {
            if (_base == "" || _doing.Busy || DateTime.UtcNow - _asked < TimeSpan.FromMinutes(20)) return;
            _asked = DateTime.UtcNow;
        }
        _ = Task.Run(async () =>
        {
            try
            {
                await GitAsync("fetch", "--quiet", "origin", "main");
                string log = await GitAsync(["log", "--no-merges", "--format=%s", "-n", "30", _base + "..origin/main", "--", .. await PartsAsync()]);
                lock (_lock) _news = [.. log.Split('\n', StringSplitOptions.RemoveEmptyEntries)];
            }
            // Without the internet there is nothing to offer.
            catch (Problem) { }
        });
    }

    /// <summary>The new version says itself which files it is made of.</summary>
    private async Task<string[]> PartsAsync() => (await GitAsync("show", "origin/main:" + Parts)).Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries);

    internal JsonObject State()
    {
        lock (_lock) return new JsonObject { ["id"] = _id, ["news"] = new JsonArray([.. _news.Select(n => (JsonNode)n)]), ["text"] = _doing.Text, ["busy"] = _doing.Busy, ["problem"] = _doing.Problem };
    }

    internal void Update(Func<Task> end)
    {
        lock (_lock)
        {
            if (_doing.Busy) return;
            _doing = ("Getting the new panel from GitHub", true, "");
        }
        _ = Task.Run(async () =>
        {
            string work = Path.Combine(Home, "new");
            try
            {
                Clean(work);
                string source = Path.Combine(work, "source"), built = Path.Combine(work, "built"), tar = Path.Combine(work, "source.tar");
                Directory.CreateDirectory(source);
                await GitAsync("fetch", "--quiet", "origin", "main");
                string commit = (await GitAsync("rev-parse", "origin/main")).Trim();
                await GitAsync(["archive", "--format=tar", "-o", tar, commit, "--", .. await PartsAsync()]);
                await TarFile.ExtractToDirectoryAsync(tar, source, true);
                lock (_lock) _doing.Text = "Installing the new panel";
                await Builder.RunAsync("dotnet", ["publish", Path.Combine(source, "tools", "CampCheck.Panel"), "-c", "Release", "-v", "q", "--nologo", "-o", built], source, default);
                // One that cannot even begin never takes over.
                await Builder.RunAsync("dotnet", [Path.Combine(built, Dll), "--check"], built, default);
                string copy = Path.Combine(Home, commit);
                Clean(copy);
                Directory.Move(built, copy);
                Clean(work);
                Begin(copy, ["--no-window"]);
                lock (_lock) _doing.Text = "Starting the new panel";
                await end();
            }
            catch (Exception ex) when (ex is Problem or IOException or UnauthorizedAccessException or InvalidDataException)
            {
                Clean(work);
                lock (_lock) _doing = ("", false, "The panel could not be updated, so it stays as it is. " + ex.Message);
            }
        });
    }

    /// <summary>Waits for the panel before this one, which still has the port.</summary>
    internal static void WaitFor(string process)
    {
        try { using var before = Process.GetProcessById(int.Parse(process)); before.WaitForExit(30000); }
        catch (ArgumentException) { }
    }

    private static void Clean(string folder)
    {
        try { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
