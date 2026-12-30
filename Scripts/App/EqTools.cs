using System.Diagnostics;
using Godot;

namespace CampCheck;

/// <summary>
/// The two programs that read EverQuest's files for the game: the extractor and the converter. The zip that players get has them
/// ready to run next to the game. In the project they are started with dotnet. docs/reference/packaging.md.
/// </summary>
internal static class EqTools
{
    private static readonly HashSet<Process> Running = new();
    private static bool _stopped;

    /// <summary>True in the game that players unzip, where there is no project, no dotnet and no script to update with.</summary>
    internal static bool Packaged { get; } = OS.HasFeature("template");

    internal static ProcessStartInfo Converter(params string[] arguments) => Start("CampCheck.Converter", "net10.0", arguments);
    internal static ProcessStartInfo Extractor(params string[] arguments) => Start("EqExtractor", "net10.0", arguments);

    /// <summary>Only in the project: play.cmd builds the converter alone.</summary>
    internal static ProcessStartInfo ExtractorBuild()
    {
        var start = Start("EqExtractor", "net10.0", ["-c", "Release", "--nologo", "-v:minimal"]);
        (start.ArgumentList[0], string dll) = ("build", start.ArgumentList[0]);
        start.ArgumentList.Insert(1, Path.GetFullPath(Path.Combine(Path.GetDirectoryName(dll)!, "..", "..", "..")));
        return start;
    }

    private static ProcessStartInfo Start(string name, string framework, string[] arguments)
    {
        string root = Packaged ? Path.GetDirectoryName(OS.GetExecutablePath())! : ProjectSettings.GlobalizePath("res://");
        var start = new ProcessStartInfo
        {
            WorkingDirectory = root,
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true,
        };
        if (Packaged) start.FileName = Path.Combine(root, "tools", OperatingSystem.IsWindows() ? name + ".exe" : name);
        else
        {
            start.FileName = "dotnet";
            start.ArgumentList.Add(Path.Combine(root, "tools", name, "bin", "Release", framework, name + ".dll"));
        }
        foreach (string argument in arguments) start.ArgumentList.Add(argument);
        return start;
    }

    /// <summary>Runs one of them in the background and hands over every line it writes. Ends with the game, see Stop.</summary>
    /// <returns>The exit code, or -1 when it could not be started.</returns>
    internal static async Task<int> RunAsync(ProcessStartInfo start, Action<string> line)
    {
        using var job = new Process { StartInfo = start };
        job.OutputDataReceived += (_, e) => { if (e.Data != null) line(e.Data); };
        job.ErrorDataReceived += (_, e) => { if (e.Data != null) line(e.Data); };
        try
        {
            lock (Running)
            {
                if (_stopped) return -1;
                job.Start();
                Running.Add(job);
            }
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { line($"{start.FileName}: {ex.Message}"); return -1; }
        // The computer stays usable while all its cores read archives.
        try { job.PriorityClass = ProcessPriorityClass.BelowNormal; }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
        job.BeginOutputReadLine();
        job.BeginErrorReadLine();
        await job.WaitForExitAsync();
        lock (Running) Running.Remove(job);
        return job.ExitCode;
    }

    /// <summary>Called when the game closes. A closed game must not leave them running.</summary>
    internal static void Stop()
    {
        lock (Running)
        {
            _stopped = true;
            foreach (var job in Running)
                try { job.Kill(true); }
                catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
        }
    }
}
