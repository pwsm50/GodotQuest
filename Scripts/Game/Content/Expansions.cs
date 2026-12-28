using System.Text.Json;
using Godot;

namespace CampCheck.Game.Content;

/// <summary>
/// Which expansions the world has opened: 0 only the classic game, 1 Kunark, 2 Velious, 3 Luclin, 4 Planes of Power. Each one needs those
/// before it. The host of a server decides for everyone there, and the player for the private world of this computer.
/// docs/reference/expansions.md.
/// </summary>
internal static class Expansions
{
    internal const int Classic = 0, Kunark = 1, Velious = 2, Luclin = 3, PlanesOfPower = 4;

    internal static readonly string[] Names = ["Classic", "The Ruins of Kunark", "The Scars of Velious", "The Shadows of Luclin", "The Planes of Power"];
    /// <summary>What each one opens, for the pages with the checkboxes.</summary>
    internal static readonly string[] Brings =
    [
        "",
        "The continent of Kunark by ship, the Iksar, and levels 51 to 60 with their spells",
        "The continent of Velious by ship from North Ro, and more spells",
        "The moon Luclin through the spires, the Vah Shir, and beastlords",
        "The Plane of Knowledge and its books, the planes beyond, and levels 61 to 65",
    ];

    private sealed record Choice(int Open);

    private static volatile int _open;

    /// <summary>The last expansion that is open in the world this program plays in or serves.</summary>
    internal static int Open => _open;
    internal static bool Has(int expansion) => expansion <= _open;
    /// <summary>It was opened or closed while the game runs.</summary>
    internal static event Action? Changed;

    internal static void Set(int open)
    {
        open = Clean(open);
        if (open == _open) return;
        _open = open;
        Changed?.Invoke();
    }

    internal static int Clean(int open) => Math.Clamp(open, Classic, PlanesOfPower);

    /// <summary>"Classic and Kunark" in a few words, such as "everything up to The Scars of Velious".</summary>
    internal static string Describe(int open) => open <= Classic ? "only the classic game" : $"everything up to {Names[Clean(open)]}";

    // ------------------------------------------------------------------------------------------------ the private world

    private static string Folder => CharacterSave.TestFolder ?? ProjectSettings.GlobalizePath("user://");

    /// <summary>What the player chose for the private world of this computer.</summary>
    internal static int Private
    {
        get
        {
            string path = Path.Combine(Folder, "expansions.json");
            try { return File.Exists(path) ? Clean(JsonSerializer.Deserialize<Choice>(File.ReadAllText(path))?.Open ?? Classic) : Classic; }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                GD.PushWarning("The unlocked expansions could not be read: " + ex.Message);
                return Classic;
            }
        }
        set => WorldSave.Store(Folder, "expansions", JsonSerializer.Serialize(new Choice(Clean(value))));
    }
}
