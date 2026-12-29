#nullable enable
namespace CampCheck.Shared;

/// <summary>
/// The folder with everything that was made from EverQuest's files: eq-assets, and the converted zones in godot-cache. A game that
/// runs from the project keeps them in the project, in eq-files. An installed one keeps them in %APPDATA%\CampCheck, and so does a
/// project whose files are still there. run.ps1, tools/setup/host.ps1 and tools/eq-assets.cjs have the same rule.
/// </summary>
public static class EqPlace
{
    public const string FolderName = "eq-files", Assets = "eq-assets", Cache = "godot-cache";

    /// <summary>The project this runs from, or null in an installed game. The game sets it, the tools lie inside the project.</summary>
    public static string? Project { get; set; } = Above(AppContext.BaseDirectory);

    public static string Home => Choose(Project, Shared);

    private static string Shared => OperatingSystem.IsWindows()
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CampCheck")
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".campcheck");

    public static string Choose(string? project, string shared)
    {
        if (string.IsNullOrEmpty(project)) return shared;
        string own = Path.GetFullPath(Path.Combine(project, FolderName));
        return Directory.Exists(Path.Combine(own, Assets)) || !Directory.Exists(Path.Combine(shared, Assets)) ? own : shared;
    }

    /// <summary>Converted zones and saved bodies name their pictures by full path. This finds one after eq-assets has moved.</summary>
    public static string? Moved(string? file, string assetsRoot)
    {
        if (string.IsNullOrEmpty(file) || file.StartsWith(assetsRoot, StringComparison.OrdinalIgnoreCase)) return file;
        int at = file.Replace('\\', '/').LastIndexOf("/" + Assets + "/", StringComparison.OrdinalIgnoreCase);
        if (at < 0 || File.Exists(file)) return file;
        string now = Path.Combine(assetsRoot, file[(at + Assets.Length + 2)..]);
        return File.Exists(now) ? now : file;
    }

    public static string? Above(string? folder)
    {
        for (; !string.IsNullOrEmpty(folder); folder = Path.GetDirectoryName(folder))
            if (File.Exists(Path.Combine(folder, "project.godot"))) return folder;
        return null;
    }
}
