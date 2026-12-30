using CampCheck.Game.Content;
using CampCheck.Shared;

namespace CampCheck.UI;

/// <summary>Zone names from the local EverQuest files, for zones that have no authored content.</summary>
internal static class ZoneNames
{
    private static Dictionary<string, string>? _names;

    /// <summary>Every zone the game knows.</summary>
    internal static IReadOnlyList<string> Codes => [.. ZoneExits.Zones];

    /// <summary>For when the files have changed.</summary>
    internal static void Forget() => _names = null;

    internal static string Of(string code)
    {
        if (ZoneCopy.GateOf(code) is { } gate) return gate.Name + " (private)";
        code = JoinedZones.Now(code);
        string authored = ClassicZoneContentDatabase.ZoneDisplayName(code);
        if (authored != code) return authored;
        if (_names == null)
        {
            try { _names = EqAssetsIndex.Load(GameIcons.AssetsRoot).Zones.ToDictionary(z => z.Key, z => z.Value.Name, StringComparer.OrdinalIgnoreCase); }
            catch (Exception ex) when (ex is IOException or InvalidDataException or System.Text.Json.JsonException or ArgumentException) { _names = new(); }
        }
        return _names.TryGetValue(code, out var name) && name.Length > 0 ? name : code;
    }
}
