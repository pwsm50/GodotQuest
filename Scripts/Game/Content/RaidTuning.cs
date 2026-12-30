using System.Text.Json;
using System.Text.Json.Serialization;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Content;

/// <summary>
/// The strength of raid bosses in this game. EverQuest built many of them for 50 players and more, here none needs more than 24, and small
/// ones 12. RaidTuning.json has EverQuest's own numbers beside ours. The spawn data keeps the originals, so without a line here a boss is as
/// it was. docs/reference/raid-tuning.md.
/// </summary>
internal static class RaidTuning
{
    /// <summary>Health, and the lowest and highest blow.</summary>
    internal sealed record Strength(int Hp, int Min, int Max);

    internal sealed record Boss
    {
        public string Name { get; init; } = "";
        public string Zone { get; init; } = "";
        /// <summary>The raid that it is meant for.</summary>
        public int Players { get; init; } = 24;
        /// <summary>How long such a raid should need, in minutes.</summary>
        public float Minutes { get; init; }
        /// <summary>For bosses who come as a crowd: these types, one of each entry, all fight at once. Such a crowd can be put to sleep, as far as EverQuest allows.</summary>
        public int[] Together { get; init; } = [];
        /// <summary>Whose drops the raid wears, because they had to die on the way here: creature types, or a zone for all of its bosses. Empty for a raid
        /// to begin with, in good gear from ordinary creatures.</summary>
        public string[] After { get; init; } = [];
        /// <summary>The expansion whose level and gear the raid has, for a boss that is stronger than its zone. 0 for the zone's.</summary>
        public int Era { get; init; }
        /// <summary>The best gear there is, instead of what lies on the way.</summary>
        public bool Best { get; init; }
        /// <summary>As in EverQuest.</summary>
        public Strength Eq { get; init; } = new(1, 1, 1);
        /// <summary>As in this game, or null for the same.</summary>
        public Strength? Ours { get; init; }
        /// <summary>What its harmful spells do, as a share of EverQuest's.</summary>
        public float Spells { get; init; } = 1f;

        [JsonIgnore] internal Strength Now => Ours ?? Eq;
        /// <summary>For numbers that a script sets during the fight.</summary>
        [JsonIgnore] internal float Health => (float)Now.Hp / Eq.Hp;
        [JsonIgnore] internal float Blows => (float)Now.Max / Eq.Max;
    }

    private static readonly Lazy<Dictionary<int, Boss>> Bosses = new(() =>
    {
        using var stream = typeof(RaidTuning).Assembly.GetManifestResourceStream("RaidTuning.json") ?? throw new InvalidOperationException("RaidTuning.json is not embedded");
        return JsonSerializer.Deserialize<Dictionary<int, Boss>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    });

    internal static IReadOnlyDictionary<int, Boss> All => Bosses.Value;
    /// <summary>No raid boss can be kept stunned or asleep. EverQuest gave that to most of them, but a raid of 12 held Phinigel still until he died.</summary>
    internal static MobProfile Steady(MobProfile profile, Boss boss)
    {
        if (boss.Together.Length > 0 || profile.Has(MobSpecial.StunImmune) && profile.Has(MobSpecial.MezImmune)) return profile;
        var specials = profile.Specials.ToDictionary(s => s.Key, s => s.Value);
        specials.TryAdd(MobSpecial.StunImmune, [1]);
        specials.TryAdd(MobSpecial.MezImmune, [1]);
        return profile with { Specials = specials };
    }

    internal static Boss? Find(int type) => Bosses.Value.GetValueOrDefault(type);

    /// <summary>How much stronger a creature is in a private copy than in the open world: its health, and its blows with the damage of its spells.</summary>
    internal readonly record struct Growth(float Health, float Blows);

    /// <summary>
    /// The fire giants of Nagafen's Lair are ordinary creatures that a few groups fight. In a private copy they are a raid for 12.
    /// </summary>
    internal static Growth? InCopy(string? gate, int type) => gate != "soldungb" ? null : type switch
    {
        32022 => new(1.75f, 4f),    // King Tranix
        32020 => new(1.75f, 2.5f),  // Warlord Skarlon
        32000 => new(1.75f, 2f),    // Magi Rokyl
        32002 or 32054 => new(1.25f, 2f),
        _ => null,
    };
}
