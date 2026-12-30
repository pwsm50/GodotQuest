using CampCheck.Shared;
using System.Text.Json;
using CampCheck.World;

namespace CampCheck.Game.Content;

/// <summary>What a quest script made of a creature's looks. Everything it left alone is -1. Lasts until it comes up again.</summary>
internal readonly record struct CreatureShape(int Race = -1, int Gender = -1, int Skin = -1, int Head = -1)
{
    internal static readonly CreatureShape None = new(-1);

    internal void Write(BinaryWriter w) { w.Write((short)Race); w.Write((sbyte)Gender); w.Write((short)Skin); w.Write((short)Head); }
    internal static CreatureShape Read(BinaryReader r) => new(r.ReadInt16(), r.ReadSByte(), r.ReadInt16(), r.ReadInt16());
}

/// <summary>EverQuest's races and their models, and the places where somebody sits, kneels or lies. Written by tools/build-creature-looks.cjs.</summary>
internal static class CreatureLooks
{
    private sealed record Table(Dictionary<int, string[]> Races, Dictionary<string, (int Race, int Gender)> Models, Dictionary<string, Dictionary<int, int>> Poses);
    private static readonly Lazy<Table> Loaded = new(Load);

    private static Table Load()
    {
        using var stream = typeof(CreatureLooks).Assembly.GetManifestResourceStream("CreatureLooks.json")!;
        using var doc = JsonDocument.Parse(stream);
        var races = doc.RootElement.GetProperty("races").EnumerateObject().ToDictionary(p => int.Parse(p.Name), p => p.Value.EnumerateArray().Select(m => m.GetString()!).ToArray());
        var models = new Dictionary<string, (int, int)>(StringComparer.OrdinalIgnoreCase);
        // The third is for creatures without a gender.
        foreach (var kin in doc.RootElement.GetProperty("kin").EnumerateObject())
        {
            var three = races[kin.Value.GetInt32()];
            models[kin.Name] = (kin.Value.GetInt32(), three.All(m => m == three[0]) ? 2 : Array.FindIndex(three, m => m.Equals(kin.Name, StringComparison.OrdinalIgnoreCase)));
        }
        var poses = doc.RootElement.GetProperty("poses").EnumerateObject().ToDictionary(z => z.Name,
            z => z.Value.EnumerateObject().SelectMany(p => p.Value.EnumerateArray().Select(id => (Id: id.GetInt32(), Pose: int.Parse(p.Name)))).ToDictionary(p => p.Id, p => p.Pose));
        return new Table(races, models, poses);
    }

    internal static bool Knows(int race) => Loaded.Value.Races.ContainsKey(race);
    internal static string? ModelOf(int race, int gender) => Loaded.Value.Races.TryGetValue(race, out var models) ? models[gender is 0 or 1 ? gender : 2] : null;
    /// <summary>The race and gender behind a model, or 0 and 2.</summary>
    internal static (int Race, int Gender) Of(string model) => Loaded.Value.Models.GetValueOrDefault(model.Trim(), (0, 2));

    internal const int Standing = 0, Sitting = 1, Crouching = 2, Lying = 3, Kneeling = 4;
    /// <summary>How somebody at a spawn point holds themselves, by EverQuest's numbers.</summary>
    internal static int PoseAt(string zone, int point) => JoinedZones.Find(zone) is { } joined ? joined.Parts.Max(p => PoseAt(p.Code, point))
        : Loaded.Value.Poses.TryGetValue(zone, out var points) ? points.GetValueOrDefault(point) : Standing;

    internal static AvatarAnimState? Show(int pose) => pose switch
    {
        Sitting => AvatarAnimState.Sit, Crouching => AvatarAnimState.Crouch, Lying => AvatarAnimState.Death, Kneeling => AvatarAnimState.Kneel, _ => null,
    };
}
