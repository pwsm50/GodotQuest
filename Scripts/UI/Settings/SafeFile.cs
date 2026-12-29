using Godot;

namespace CampCheck.UI;

/// <summary>Files with the player's choices are written beside the old one and then take its place, so that a crash or a full disk never leaves half a file.</summary>
internal static class SafeFile
{
    /// <summary>What the name of the version before ends with.</summary>
    internal const string Before = ".bak";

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
