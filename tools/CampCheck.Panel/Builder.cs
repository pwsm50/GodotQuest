using System.Diagnostics;
using System.Formats.Tar;
using System.IO.Compression;
using System.Text.RegularExpressions;

namespace CampCheck.Panel;

/// <summary>Makes a server for Linux out of the latest code on GitHub, on this computer and without touching the project's folder.</summary>
internal sealed partial class Builder(string project, string godot)
{
    internal sealed record Change(string Id, string When, string Text);
    internal sealed record News(string Latest, bool Known, List<Change> Changes, int? Protocol);

    [GeneratedRegex(@"int Protocol = (\d+)")] private static partial Regex ProtocolLine();

    internal static async Task<string> RunAsync(string program, IEnumerable<string> words, string folder, CancellationToken stop, Action<string>? hear = null)
    {
        var start = new ProcessStartInfo(program, words) { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true, CreateNoWindow = true };
        // Git must never wait for a password that nobody can type.
        start.Environment["GIT_TERMINAL_PROMPT"] = "0";
        Process run;
        try { run = Process.Start(start)!; }
        catch (System.ComponentModel.Win32Exception) { throw new Problem($"{Path.GetFileName(program)} was not found on this computer."); }
        using var _ = run;
        run.StandardInput.Close();
        // Paul may be playing meanwhile.
        try { run.PriorityClass = ProcessPriorityClass.BelowNormal; } catch (Exception) { }
        var all = new List<string>();
        async Task Read(StreamReader from) { while (await from.ReadLineAsync(stop) is { } line) { lock (all) all.Add(line); hear?.Invoke(line); } }
        try { await Task.WhenAll(Read(run.StandardOutput), Read(run.StandardError)); await run.WaitForExitAsync(stop); }
        catch (OperationCanceledException) { try { run.Kill(true); } catch (InvalidOperationException) { } throw; }
        if (run.ExitCode != 0) throw new Problem($"{Path.GetFileName(program)} failed: {string.Join(" ", all.Where(l => l.Contains("rror") || l.Contains("fatal")).DefaultIfEmpty(all.LastOrDefault() ?? "").Take(3))}");
        return string.Join('\n', all);
    }

    private Task<string> GitAsync(CancellationToken stop, params string[] words) => RunAsync("git", words, project, stop);

    /// <summary>What has come to GitHub since the version that the server runs.</summary>
    internal async Task<News> NewsAsync(string running, CancellationToken stop)
    {
        await GitAsync(stop, "fetch", "--quiet", "origin", "main");
        string latest = (await GitAsync(stop, "rev-parse", "origin/main")).Trim();
        string code = running.Split('-')[^1];
        bool known = false;
        if (code.Length >= 7) try { await GitAsync(stop, "cat-file", "-e", code + "^{commit}"); known = true; } catch (Problem) { }
        string log = await GitAsync(stop, ["log", "--no-merges", "--format=%h%x09%cI%x09%s", "-n", known ? "200" : "20", known ? $"{code}..origin/main" : "origin/main"]);
        var protocol = ProtocolLine().Match(await GitAsync(stop, "show", "origin/main:Scripts/Net/Wire.cs"));
        return new(latest, known, [.. log.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Split('\t', 3)).Where(p => p.Length == 3).Select(p => new Change(p[0], p[1], p[2]))], protocol.Success ? int.Parse(protocol.Groups[1].Value) : null);
    }

    /// <summary>Builds and packs the latest version. The caller deletes the folder.</summary>
    internal async Task<(string Version, string File)> BuildAsync(string work, Action<string> say, CancellationToken stop)
    {
        if (new DriveInfo(Path.GetPathRoot(Path.GetFullPath(work))!).AvailableFreeSpace < 3L << 30) throw new Problem("This computer needs 3 GB of free space to build the server. It is all freed again afterwards.");
        if (!File.Exists(godot)) throw new Problem("Godot was not found, so this computer cannot build the server. Start the panel with panel.cmd.");
        say("Getting the latest code from GitHub");
        await GitAsync(stop, "fetch", "--quiet", "origin", "main");
        string code = (await GitAsync(stop, "rev-parse", "--short=8", "origin/main")).Trim(), version = $"{DateTime.UtcNow:yyyyMMdd-HHmm}-{code}";
        string source = Path.Combine(work, "source"), result = Path.Combine(work, "server"), tar = Path.Combine(work, "source.tar");
        Directory.CreateDirectory(source);
        Directory.CreateDirectory(result);
        // What is on GitHub, not what somebody is changing in the folder right now.
        await GitAsync(stop, "archive", "--format=tar", "-o", tar, "origin/main");
        await TarFile.ExtractToDirectoryAsync(tar, source, true, stop);
        File.Delete(tar);
        await PartsAsync(source, say, stop);
        say("Building the server. This takes a few minutes");
        await RunAsync(godot, ["--headless", "--path", source, "--export-release", "Linux server", Path.Combine(result, "eq-server")], source, stop);
        if (!File.Exists(Path.Combine(result, "eq-server")) || !File.Exists(Path.Combine(result, "data_CampCheckGodot_linuxbsd_x86_64", "CampCheckGodot.dll"))) throw new Problem("The build has no game in it. Does the game itself build on this computer?");
        // Otherwise the engine keeps its lines back, and the log comes late.
        await File.WriteAllTextAsync(Path.Combine(result, "override.cfg"), "[application]\nrun/flush_stdout_on_print=true\n", stop);
        say("Packing");
        string file = Path.Combine(work, version + ".tar.gz");
        await using (var zip = new GZipStream(File.Create(file), CompressionLevel.Optimal))
        await using (var pack = new TarWriter(zip, TarEntryFormat.Pax))
            foreach (string path in Directory.EnumerateFiles(result, "*", SearchOption.AllDirectories))
            {
                string name = Path.GetRelativePath(result, path).Replace('\\', '/');
                await using var data = File.OpenRead(path);
                await pack.WriteEntryAsync(new PaxTarEntry(TarEntryType.RegularFile, name) { DataStream = data, Mode = (UnixFileMode)(name == "eq-server" ? 0b111_101_101 : 0b110_100_100) }, stop);
            }
        return (version, file);
    }

    /// <summary>Godot's part for Linux. It is one file of a 1.2 GB download, so only that file is fetched.</summary>
    private static async Task PartsAsync(string source, Action<string> say, CancellationToken stop)
    {
        const string version = "4.8.stable.mono", name = "linux_release.x86_64";
        string folder = OperatingSystem.IsWindows() ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Godot", "export_templates", version)
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "godot", "export_templates", version);
        string file = Path.Combine(folder, name);
        if (File.Exists(file)) return;
        say("Getting Godot's part for Linux (only the first time)");
        Directory.CreateDirectory(folder);
        using var client = new HttpClient();
        await using var far = await FarFile.OpenAsync(client, "https://github.com/godotengine/godot-builds/releases/download/4.8-stable/Godot_v4.8-stable_mono_export_templates.tpz", stop);
        await using var all = new ZipArchive(far, ZipArchiveMode.Read);
        foreach (string wanted in new[] { "version.txt", name })
        {
            var part = all.GetEntry("templates/" + wanted) ?? throw new Problem("Godot's download does not have the part for Linux.");
            string draft = Path.Combine(folder, wanted + ".part");
            await using (var from = part.Open()) await using (var to = File.Create(draft)) await from.CopyToAsync(to, stop);
            File.Move(draft, Path.Combine(folder, wanted), true);
        }
    }
}

/// <summary>A file on the internet that is read in pieces, so that one part of a large archive can be had alone.</summary>
internal sealed class FarFile(HttpClient client, Uri address, long length) : Stream
{
    private const int Piece = 4 << 20;
    private byte[] _near = [];
    private long _from = -1;

    internal static async Task<FarFile> OpenAsync(HttpClient client, string address, CancellationToken stop)
    {
        using var ask = new HttpRequestMessage(HttpMethod.Get, address);
        ask.Headers.Range = new(0, 0);
        using var answer = await client.SendAsync(ask, HttpCompletionOption.ResponseHeadersRead, stop);
        return new(client, answer.RequestMessage!.RequestUri!, answer.Content.Headers.ContentRange?.Length ?? throw new Problem("Godot's download cannot be reached right now."));
    }

    public override int Read(Span<byte> into)
    {
        if (Position >= length || into.Length == 0) return 0;
        if (_from < 0 || Position < _from || Position >= _from + _near.Length)
        {
            using var ask = new HttpRequestMessage(HttpMethod.Get, address);
            ask.Headers.Range = new(Position, Math.Min(length, Position + Piece) - 1);
            using var answer = client.Send(ask);
            if (answer.StatusCode != System.Net.HttpStatusCode.PartialContent) throw new IOException($"The download broke off ({(int)answer.StatusCode}).");
            using var body = new MemoryStream();
            answer.Content.ReadAsStream().CopyTo(body);
            (_near, _from) = (body.ToArray(), Position);
        }
        int count = (int)Math.Min(into.Length, _from + _near.Length - Position);
        _near.AsSpan((int)(Position - _from), count).CopyTo(into);
        Position += count;
        return count;
    }

    public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));
    public override long Seek(long offset, SeekOrigin origin) => Position = origin switch { SeekOrigin.Begin => offset, SeekOrigin.Current => Position + offset, _ => length + offset };
    public override long Position { get; set; }
    public override long Length => length;
    public override bool CanRead => true;
    public override bool CanSeek => true;
    public override bool CanWrite => false;
    public override void Flush() { }
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
