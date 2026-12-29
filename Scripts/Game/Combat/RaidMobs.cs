using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Combat;

/// <summary>What one raid boss does beyond its class, spell list and special abilities.</summary>
public sealed record RaidRules(int TypeId, string Name)
{
    /// <summary>Level and hit points that replace those of the spawn data, or 0.</summary>
    public int Level { get; init; }
    public int Hp { get; init; }
    /// <summary>The same after our own tuning.</summary>
    internal int Health => Content.RaidTuning.Find(TypeId)?.Ours?.Hp ?? Hp;
    /// <summary>How far away the boss notices the player.</summary>
    public float AggroMeters { get; init; }
    /// <summary>Sends away everyone above level 52, which its script does.</summary>
    public bool PicksFights { get; init; }
    public bool AttacksOnSight { get; init; } = true;
    /// <summary>Seconds between death touches, or 0 for a boss without one.</summary>
    public float DeathTouchSeconds { get; init; }
    /// <summary>Opens the fight with a death touch instead of waiting a full interval.</summary>
    public bool TouchesFirst { get; init; }
    /// <summary>While the player fights this mob, the boss with this id death touches from wherever it is.</summary>
    public int Wakes { get; init; }
    /// <summary>Calls every creature in the zone when the fight begins and every five minutes after.</summary>
    public string CallsZone { get; init; } = "";
    public string IdleShout { get; init; } = "";
    public string IdleAnswer { get; init; } = "";
    /// <summary>Creatures that never answer the calls.</summary>
    public IReadOnlyList<int> Deaf { get; init; } = Array.Empty<int>();
    public IReadOnlyList<MobSpecial> Gains { get; init; } = Array.Empty<MobSpecial>();
    public IReadOnlyList<MobSpecial> Loses { get; init; } = Array.Empty<MobSpecial>();
}

/// <summary>
/// The raid bosses of the launch zones, as they fought around March 2000, just before Kunark.
/// Sources, conflicts and choices are in docs/research/raid-mobs. Everything not listed here comes from the mob class data.
/// </summary>
public static class RaidMobs
{
    public const int CazicThule = 72005;
    private const int CazicTouchId = 982, AvatarPowerId = 808, LifeDrainId = 931;
    // The December 2000 patch notes call these new.
    private static readonly MobSpecial[] LaterAbilities = { MobSpecial.Rampage, MobSpecial.AreaRampage, MobSpecial.Flurry };

    private static readonly Dictionary<int, RaidRules> ByType = new[]
    {
        new RaidRules(32040, "Lord Nagafen") { AggroMeters = 60f, PicksFights = true },
        new RaidRules(73057, "Lady Vox") { AggroMeters = 60f, PicksFights = true },
        new RaidRules(64001, "Phinigel Autropos") { AggroMeters = 30f, Level = 50, Hp = 9550 },
        new RaidRules(39138, "Master Yael") { AggroMeters = 46f, DeathTouchSeconds = 45f },
        new RaidRules(CazicThule, "Cazic Thule")
        {
            AggroMeters = 60f, DeathTouchSeconds = 30f, Loses = new[] { MobSpecial.SnareImmune },
            CallsZone = "Denizens of Fear, your master commands you to come forth to his aid!!",
            IdleShout = "Beware all infidels who dare to taint my plane, for I shall rend your minds with fright, dread, and terror!",
            IdleAnswer = "Such is the will of Cazic-Thule!",
            // A broken golem, the Tempest Reaver and Irak Altil.
            Deaf = new[] { 72012, 72074, 72078 },
        },
        new RaidRules(72006, "a dracoliche") { AggroMeters = 60f, Wakes = CazicThule },
        new RaidRules(72007, "Dread") { AggroMeters = 9f, Wakes = CazicThule },
        new RaidRules(72008, "Fright") { AggroMeters = 9f, Wakes = CazicThule },
        new RaidRules(72009, "Terror") { AggroMeters = 9f, Wakes = CazicThule },
        new RaidRules(76003, "Innoruuk") { AggroMeters = 14f, DeathTouchSeconds = 30f, Loses = new[] { MobSpecial.SnareImmune } },
        new RaidRules(76006, "Maestro of Rancor") { AggroMeters = 23f, Gains = new[] { MobSpecial.DualWield } },
        new RaidRules(71059, "Protector of Sky") { AggroMeters = 30f },
        new RaidRules(71021, "Gorgalosk") { AttacksOnSight = false },
        new RaidRules(71075, "Keeper of Souls") { AggroMeters = 60f, DeathTouchSeconds = 45f, TouchesFirst = true },
        new RaidRules(71013, "The Spiroc Guardian") { AggroMeters = 18f },
        new RaidRules(71012, "The Spiroc Lord") { AggroMeters = 15f, DeathTouchSeconds = 45f },
        new RaidRules(71072, "Bazzt Zzzt") { AggroMeters = 60f, DeathTouchSeconds = 45f },
        new RaidRules(71076, "Sister of the Spire") { AggroMeters = 24f, DeathTouchSeconds = 45f },
        new RaidRules(71057, "Noble Dojorn") { AggroMeters = 26f, Gains = new[] { MobSpecial.DualWield } },
        new RaidRules(71034, "Overseer of Air") { AggroMeters = 21f, DeathTouchSeconds = 45f },
        new RaidRules(71060, "the Hand of Veeshan") { AggroMeters = 60f, DeathTouchSeconds = 45f },
        new RaidRules(71065, "Eye of Veeshan") { AggroMeters = 21f, DeathTouchSeconds = 45f },
    }.ToDictionary(r => r.TypeId);

    public static IReadOnlyCollection<RaidRules> All => ByType.Values;

    /// <param name="typeId">The creature's npc_types number. Names are not enough: later versions share them.</param>
    public static RaidRules? Find(int typeId) => ByType.GetValueOrDefault(typeId);

    /// <summary>The class data of a boss with this era's changes. Death touch leaves the spell list, because the raid rules time it.</summary>
    public static MobProfile Adjust(MobProfile profile, RaidRules rules)
    {
        var specials = profile.Specials.Where(s => !LaterAbilities.Contains(s.Key) && !rules.Loses.Contains(s.Key)).ToDictionary(s => s.Key, s => s.Value);
        foreach (MobSpecial gained in rules.Gains) specials.TryAdd(gained, Array.Empty<int>());
        var entries = profile.Spells.Entries.Where(e => e.Spell.Id != CazicTouchId).Select(e => e.Spell.Id switch
        {
            // The spell's own 35 second pause, for every boss that has it.
            AvatarPowerId => e with { Recast = -1 },
            // Players found that poison resistance helps against the Maestro and that he heals by what it takes.
            LifeDrainId when rules.TypeId == 76006 => e with { Spell = e.Spell with { Resist = ResistType.Poison, TargetType = MobSpell.LifetapTarget } },
            _ => e,
        }).ToArray();
        return profile with { Specials = specials, Spells = profile.Spells with { Entries = entries } };
    }
}
