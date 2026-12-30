using System.Text.Json;
using CampCheck.Game;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>
/// The one folder that zones, creatures, animations, textures, icons, sounds and music are read from. The player picks it on the
/// first launch and may change it later. It holds files that are ready for this game, or an EverQuest installation (also several,
/// each in a folder of its own) that is made ready first. docs/reference/packaging.md.
/// </summary>
internal static class AssetFolder
{
    /// <summary>What was found in a folder.</summary>
    /// <param name="Ready">The folder with the prepared files, or null.</param>
    /// <param name="Installations">EverQuest installations in it.</param>
    /// <param name="Missing">What the game will have to do without.</param>
    internal sealed record Finding(string Folder, string? Ready, IReadOnlyList<string> Installations, IReadOnlyList<string> Has, IReadOnlyList<string> Missing)
    {
        internal bool Usable => Ready != null || Installations.Count > 0;
    }

    private sealed record Choice(string Folder, string Assets, string Cache);

    /// <summary>A check reads the player's choice until it makes its own, because it needs the EverQuest files.</summary>
    private static string File => UserFolder.File("assets.json") is var own && System.IO.File.Exists(own) ? own : Path.Combine(UserFolder.Players, "assets.json");
    private static string Home => EqPlace.Home;

    /// <summary>Points the game at the remembered folder. False when there is one and it is gone.</summary>
    internal static bool Apply()
    {
        EqPlace.Project = EqTools.Packaged ? null : ProjectSettings.GlobalizePath("res://");
        try
        {
            if (!System.IO.File.Exists(File) || JsonSerializer.Deserialize<Choice>(System.IO.File.ReadAllText(File)) is not { } choice) return true;
            EqAssetsIndex.Choose(choice.Folder, choice.Assets, choice.Cache);
            return Exists(choice.Folder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            GD.PushWarning("The choice of the asset folder could not be read. " + ex.Message);
            return true;
        }
    }

    /// <summary>True when the chosen folder is there, or both of them.</summary>
    internal static bool Exists(string choice) => EqObjectModels.Folders(choice) is { Count: > 0 } folders && folders.All(Directory.Exists);

    /// <summary>Remembers the folder. Zones that were converted from another one stay apart from its own.</summary>
    internal static void Remember(string folder, string assets)
    {
        string cache = Same(assets, EqAssetsIndex.DefaultAssetsRoot) ? EqAssetsIndex.DefaultCacheRoot : EqAssetsIndex.DefaultCacheRoot + "-" + Short(assets);
        WorldSave.Store(UserFolder.Root, "assets", JsonSerializer.Serialize(new Choice(folder, assets, cache)));
        EqAssetsIndex.Choose(folder, assets, cache);
    }

    /// <summary>Where the files made from an installation go.</summary>
    internal static string PlaceFor(IReadOnlyList<string> installations)
    {
        string usual = EqAssetsIndex.DefaultAssetsRoot;
        // Nothing there yet, or it was made from these very folders.
        if (!System.IO.File.Exists(Path.Combine(usual, "manifest.json"))) return usual;
        if (EqObjectModels.Sources(usual) is { Count: > 0 } sources && installations.All(i => sources.Any(s => Same(s, i)))) return usual;
        return Path.Combine(Home, "eq-assets-" + Short(string.Join("|", installations)));
    }

    /// <summary>Looks at a folder, or at two with a semicolon between them, without changing anything there.</summary>
    internal static Finding Look(string folder)
    {
        folder = folder.Trim().Trim('"');
        var none = new Finding(folder, null, [], [], []);
        if (!Exists(folder)) return none;
        var folders = EqObjectModels.Folders(folder).Select(Path.GetFullPath).ToList();
        folder = string.Join(";", folders);
        try
        {
            string? ready = folders.SelectMany(f => new[] { f, Path.Combine(f, "eq-assets") }).FirstOrDefault(f => System.IO.File.Exists(Path.Combine(f, "manifest.json")) && !System.IO.File.Exists(EqSetup.UnfinishedFile(f)));
            var inside = EqObjectModels.Inside(folder);
            var installs = inside.Where(EqSetup.IsEverQuest).ToList();
            List<string> has = [], missing = [];
            void Note(bool there, string what) => (there ? has : missing).Add(what);
            bool Any(IEnumerable<string> where, params string[] patterns) => where.Any(f => Directory.Exists(f) && patterns.Any(p => Directory.EnumerateFiles(f, p).Any()));
            if (ready != null)
            {
                var index = EqAssetsIndex.Load(ready);
                int zones = index.Zones.Values.Count(z => z.Parts.Length == 0 && z.IsHere);
                bool people = EqRaceModels.Resolve(ready, "hum") != null;
                if (zones == 0 || !people)
                {
                    Note(zones > 0, "zones"); Note(people, "people");
                    // A list without its files. An installation beside it can still do.
                    return installs.Count > 0 ? OfInstallations() : none with { Folder = folder, Missing = missing };
                }
                has.Add($"{zones} zones");
                Note(index.Mobs.Count > 0, index.Mobs.Count > 0 ? $"{index.Mobs.Count} creatures" : "creatures");
                Note(index.Equipment.Count > 0, "weapons and other items in the hand");
                Note(System.IO.File.Exists(Path.Combine(ready, IconSheets.Folder, IconSheets.IndexFile)), "icons");
                Note(System.IO.File.Exists(Path.Combine(ready, "spells", "spellsnew.eff")), "spell effects");
                // The rest is played or read from the installations themselves.
                var sources = EqObjectModels.Local(inside).Concat(EqObjectModels.Sources(ready)).Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists).ToList();
                Note(Any(sources, "snd*.pfs"), "sounds");
                Note(Any(sources.Append(Path.Combine(ready, "music")), "*.xmi", "*.mp3"), "music");
                Note(Any(sources, "*_obj.s3d"), "doors");
                return new(folder, ready, installs, has, missing);
            }
            return installs.Count > 0 ? OfInstallations() : none with { Folder = folder };

            Finding OfInstallations()
            {
                has.Clear(); missing.Clear();
                var archives = installs.SelectMany(i => Directory.EnumerateFiles(i, "*.s3d")).Select(f => Path.GetFileNameWithoutExtension(f)!).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var known = UI.ZoneNames.Codes.SelectMany(z => JoinedZones.Find(z)?.Parts.Select(p => p.Code) ?? [z]).ToList();
                int zones = known.Count(archives.Contains);
                has.Add($"{zones} zones");
                if (zones < known.Count) missing.Add($"{known.Count - zones} zones of other expansions");
                Note(archives.Contains("global_chr"), "people and creatures");
                Note(archives.Contains("gequip"), "weapons and other items in the hand");
                Note(installs.Any(i => Directory.Exists(Path.Combine(i, "uifiles", "default"))), "icons");
                Note(installs.Any(i => System.IO.File.Exists(Path.Combine(i, "spellsnew.eff"))), "spell effects");
                Note(Any(installs, "snd*.pfs"), "sounds");
                Note(Any(installs, "*.xmi", "*.mp3"), "music");
                return new(folder, null, installs, has, missing);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or JsonException)
        {
            return none with { Folder = folder, Missing = [ex.Message] };
        }
    }

    internal static bool Same(string a, string b) => Path.GetFullPath(a).TrimEnd('\\', '/').Equals(Path.GetFullPath(b).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
    private static string Short(string text) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text.ToLowerInvariant())))[..8].ToLowerInvariant();
}
