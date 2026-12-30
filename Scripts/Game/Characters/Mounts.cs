using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace CampCheck.Game.Characters;

/// <summary>What a summoning spell puts under its caster.</summary>
/// <param name="Texture">The number of its coat.</param>
/// <param name="SpeedPercent">How much faster than on foot it runs.</param>
internal sealed record MountDef(int Spell, bool IsDrogmor, int Texture, int SpeedPercent);

/// <summary>The horses and drogmors of Luclin, from Mounts.json (written by tools/import-mounts.cjs). docs/reference/mounts.md</summary>
internal static class Mounts
{
    /// <summary>EverQuest's number of the effect that calls a mount.</summary>
    internal const int Summons = 113;
    internal const string HorseModel = "hsm", DrogmorModel = "hsf";
    /// <summary>In feet, as the horses that stand at the stables of the Bazaar.</summary>
    internal const float HeightFeet = 6f;

    private static readonly Lazy<(Dictionary<int, MountDef> Spells, HashSet<string> Indoors)> Loaded = new(Load);

    internal static IReadOnlyCollection<MountDef> All => Loaded.Value.Spells.Values;
    internal static MountDef? Get(int spell) => Loaded.Value.Spells.GetValueOrDefault(spell);
    /// <summary>Whether the zone lets people ride: anywhere under the open sky but Sanctus Seru.</summary>
    internal static bool Allows(string zone) => !Loaded.Value.Indoors.Contains(Shared.JoinedZones.Like(zone));

    private static (Dictionary<int, MountDef>, HashSet<string>) Load()
    {
        using var stream = typeof(Mounts).Assembly.GetManifestResourceStream("Mounts.json") ?? throw new InvalidOperationException("Mounts.json is not embedded");
        using var json = JsonDocument.Parse(stream);
        var spells = json.RootElement.GetProperty("spells").EnumerateObject().ToDictionary(row => int.Parse(row.Name), row =>
        {
            int[] n = row.Value.EnumerateArray().Select(v => v.GetInt32()).ToArray();
            return new MountDef(int.Parse(row.Name), n[0] == 1, n[1], n[2]);
        });
        return (spells, json.RootElement.GetProperty("indoors").EnumerateArray().Select(z => z.GetString()!).ToHashSet(StringComparer.OrdinalIgnoreCase));
    }
}
