using Godot;

namespace CampCheck.UI;

/// <summary>Files with the player's choices are written beside the old one and then take its place, so that a crash or a full disk never leaves half a file.</summary>
internal static class SafeFile
{
    /// <summary>What the name of the version before ends with.</summary>
    internal const string Before = ".bak";

    /// <summary>
    /// Takes over from the file on the disk what this version of the game does not know. Two versions can share a player's files: a released one
    /// for the server and a newer one, and the older must not delete the newer one's settings. docs/reference/settings.md
    /// </summary>
    /// <param name="knows">Whether this version has that setting, and so has left it out on purpose.</param>
    internal static void KeepUnknown(this ConfigFile config, string file, Func<string, string, bool> knows)
    {
        using var before = new ConfigFile();
        if (!File.Exists(file) || before.Load(file) != Error.Ok) return;
        foreach (string section in before.GetSections())
            foreach (string key in before.GetSectionKeys(section))
                if (!config.HasSectionKey(section, key) && !knows(section, key)) config.SetValue(section, key, before.GetValue(section, key));
    }

    internal static Error SaveSafely(this ConfigFile config, string file)
    {
        string fresh = file + ".new";
        var error = config.Save(fresh);
        if (error != Error.Ok) return error;
        try
        {
            if (File.Exists(file)) File.Replace(fresh, file, file + Before, true);
            else File.Move(fresh, file);
            return Error.Ok;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Another program may have it open.
            GD.PushWarning($"EverQuest: {Path.GetFileName(file)} was written directly: {ex.Message}");
            return config.Save(file);
        }
    }
}
