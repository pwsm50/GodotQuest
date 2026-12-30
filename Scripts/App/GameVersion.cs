using Godot;

namespace CampCheck;

/// <summary>The number of the release that this game or server is, such as beta-v1.0.0. The control panel writes it into project.godot. docs/reference/releases.md</summary>
internal static class GameVersion
{
    /// <summary>Empty in the project's own game, which is ahead of every release.</summary>
    internal static string Number { get; } = ProjectSettings.GetSetting("application/config/version", "").AsString();
    /// <summary>For the screen.</summary>
    internal static string Text => Number == "" ? "Development version" : Number;
}
