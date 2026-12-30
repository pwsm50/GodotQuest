using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;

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
    /// <summary>Spells of its own instead of those of its class, cast whenever they are ready.</summary>
    public IReadOnlyList<MobSpellEntry> Spells { get; init; } = Array.Empty<MobSpellEntry>();
    /// <summary>How thick its body is, for a boss whose legs reach much farther than that. 0 works it out from the size.</summary>
    public float BodyMeters { get; init; }
    /// <summary>Forgets every that long whom it hates, and by how much. 0 never forgets.</summary>
    public float ForgetsSeconds { get; init; }
    /// <summary>How far from its home it follows before it gives up. 0 for the usual 60 m.</summary>
    public float LeashMeters { get; init; }
    /// <summary>How much faster than a player on foot it runs, in percent. 0 for the usual pace of creatures.</summary>
    public float RunsPercent { get; init; }
    /// <summary>The chat line that comes with it.</summary>
    public string ForgetsNoise { get; init; } = "";
    /// <summary>Spells of <see cref="Spells"/> that come at fixed times of the fight, so that a raid can plan with them.</summary>
    public IReadOnlyList<RaidTimer> Timed { get; init; } = Array.Empty<RaidTimer>();
    /// <summary>Can only be stunned that long after the fight began. 0 for the usual rules.</summary>
    public float StunnableSeconds { get; init; }
    /// <summary>What it resists every kind of spell with, instead of its own, or 0.</summary>
    public int Resists { get; init; }
    /// <summary>The most players that count in full against it. With more of them everybody does less, so that a crowd is no faster. 0 for no such rule.</summary>
    public int CrowdOf { get; init; }
    /// <summary>What it heals by whenever somebody falls near it, in percent of its health.</summary>
    public int FeedsPercent { get; init; }
    /// <summary>After so long a fight everything it does hurts more, and every minute as much again. 0 for never.</summary>
    public float FurySeconds { get; init; }
    public string FuryNoise { get; init; } = "";
    /// <summary>The one class whose taunts it ignores. Everybody else's work.</summary>
    public ClassId? IgnoresTauntsOf { get; init; }
}

/// <summary>A spell at fixed times: that many seconds after the fight began, and then every so many. The fight begins anew when the creature has nobody left to hate.</summary>
/// <param name="Below">Only while it has at most this percent of its health.</param>
public sealed record RaidTimer(MobSpell Spell, float First, float Every, int Below = 100);

/// <summary>
/// The raid bosses of the launch zones, as they fought around March 2000, just before Kunark.
/// Sources, conflicts and choices are in docs/research/raid-mobs. Everything not listed here comes from the mob class data.
/// </summary>
public static class RaidMobs
{
    public const int CazicThule = 72005;
    /// <summary>EverQuest II's raid spider of the desert, in place of the named one. docs/reference/terrorantula.md.</summary>
    public const int Terrorantula = 35144;
    /// <summary>Kerafyrm, awake or asleep. docs/reference/sleepers-tomb.md.</summary>
    public const int Sleeper = 128094;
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
        new RaidRules(Terrorantula, "Terrorantula")
        {
            Level = 50, AggroMeters = 24f, BodyMeters = 8f, LeashMeters = 240f,
            // Halfway between a player on foot and the fastest a bard gets with a drum.
            RunsPercent = Characters.CharacterState.FastestBardPercent / 2f, ForgetsSeconds = 60f, StunnableSeconds = 10f, IgnoresTauntsOf = ClassId.Warrior,
            Gains = [MobSpecial.MezImmune, MobSpecial.CharmImmune, MobSpecial.FearImmune, MobSpecial.PacifyImmune, MobSpecial.SnareImmune, MobSpecial.NeverFlees, MobSpecial.Summon],
            Spells = [new(RaidSpells.Venom, MobSpellUse.Nuke, 1, 255, 0, 0, 45, 0), new(RaidSpells.Cloud, MobSpellUse.Nuke, 0, 255, 0, 0, 30, 0)],
            Timed = [new(RaidSpells.Cloud, 12f, 30f), new(RaidSpells.Venom, 5f, 45f)],
            ForgetsNoise = "rears up and shrieks: SKREEEEEAAAAGH!",
        },
        new RaidRules(Sleeper, "Kerafyrm")
        {
            Level = 75, AggroMeters = 40f, LeashMeters = 100_000f, Resists = 150, CrowdOf = 24, FeedsPercent = 1, ForgetsSeconds = 50f, FurySeconds = 900f,
            Gains = [MobSpecial.Flurry, MobSpecial.Rampage],
            Spells = [new(RaidSpells.Nova, MobSpellUse.Nuke, 0, 255, 0, 0, 40, 0), new(RaidSpells.Rift, MobSpellUse.Nuke, 0, 255, 0, 0, 40, 0),
                new(RaidSpells.Blight, MobSpellUse.Nuke, 0, 255, 0, 0, 40, 0), new(RaidSpells.Gaze, MobSpellUse.Nuke, 0, 255, 0, 0, 20, 0)],
            Timed = [new(RaidSpells.Nova, 15f, 40f), new(RaidSpells.Rift, 35f, 40f, Below: 85), new(RaidSpells.Blight, 48f, 40f, Below: 50), new(RaidSpells.Gaze, 5f, 20f)],
            ForgetsNoise = "tosses his head and looks for new prey: RRRAAAAUGH!",
            FuryNoise = "remembers all that was done to him: THIS ENDS NOW!",
        },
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
        if (rules.Resists > 0) profile = profile with { Resists = profile.Resists.Keys.Concat([ResistType.Magic, ResistType.Fire, ResistType.Cold, ResistType.Poison, ResistType.Disease]).Distinct().ToDictionary(r => r, _ => rules.Resists) };
        return profile with { Specials = specials, Spells = profile.Spells with { Entries = rules.Spells.Count > 0 ? rules.Spells : entries } };
    }
}

/// <summary>Spells that EverQuest does not have. The creature spells know them by their numbers, so that a server can name them.</summary>
public static class RaidSpells
{
    private const int Damage = 0, Stun = 21, PoisonCounter = 36;

    /// <summary>A bite for the one it fights, which stuns.</summary>
    public static readonly MobSpell Venom = Make(new MobSpell
    {
        Id = 9001, Name = "Paralyzing Venom", Noise = "clacks his fangs: KRRRK-TIK-TIK-TIK!", CastSeconds = 2.5f, RecoverySeconds = 1f, RecastSeconds = 45f, RangeMeters = 45f, TargetType = 5, Resist = ResistType.Poison, ResistAdjust = -50,
        OnYou = "Venom burns through your veins and locks your limbs.", OnOther = " is paralyzed by venom.",
        Effects = [new(Damage, -900, 0, 100), new(Stun, 4000, 0, 100)],
    });

    /// <summary>A cloud around it, for everybody who stands near when it bursts. Whoever is caught, not cured and not healed is dead after the third bite, six seconds each.</summary>
    public static readonly MobSpell Cloud = Make(new MobSpell
    {
        Id = 9002, Name = "Venomous Cloud", CastSeconds = 4f, HealthPercent = 45, Warning = "swells with venom!", Noise = "swells and gurgles: GRRRGLGLGLGL-HSSSSSSH!", RecoverySeconds = 1f, RecastSeconds = 24f, AreaMeters = 25f, TargetType = 4, Resist = ResistType.None, IgnoresWalls = true,
        DurationFormula = 7, DurationLimit = 3, OnYou = "A venomous cloud fills your lungs.", OnOther = " chokes on a venomous cloud.",
        Effects = [new(Damage, -80, 0, 100), new(PoisonCounter, 1, 0, 100)],
    });

    // The Sleeper's. Resistances do not help, places do: out of his light when he draws it in, close to him when he spreads it out.
    private const int NoResisting = -1000;

    /// <summary>Whoever is near him when it bursts loses most of their health, and the one he fights half as much.</summary>
    public static readonly MobSpell Nova = Make(new MobSpell
    {
        Id = 9003, Name = "Prismatic Nova", CastSeconds = 4.5f, HealthPercentAtOnce = 85, Warning = "draws in every color of the light! Get away from him!", Noise = "draws in the light: HHHHHRRRRRMMMMMM!",
        RecoverySeconds = .5f, RecastSeconds = 40f, AreaMeters = 25f, TargetType = 4, Resist = ResistType.Magic, ResistAdjust = NoResisting, IgnoresWalls = true,
        OnYou = "Every color there is burns through you.", OnOther = " is burned by every color there is.", Effects = [new(Damage, -1, 0, 100)],
    });

    /// <summary>The opposite: only those close to him are spared.</summary>
    public static readonly MobSpell Rift = Make(new MobSpell
    {
        Id = 9004, Name = "Shattered Light", CastSeconds = 5f, HealthPercentAtOnce = 85, SafeMeters = 14f, Warning = "spreads his wings, and the light breaks! Get close to him!", Noise = "spreads his wings: KRRRAAAAASSSSSHHHH!",
        RecoverySeconds = .5f, RecastSeconds = 40f, AreaMeters = 150f, TargetType = 4, Resist = ResistType.Magic, ResistAdjust = NoResisting, IgnoresWalls = true,
        OnYou = "Splinters of light tear through you.", OnOther = " is torn by splinters of light.", Effects = [new(Damage, -1, 0, 100)],
    });

    /// <summary>For everybody around, wherever they stand: a poison that has to be cured, or healed through.</summary>
    public static readonly MobSpell Blight = Make(new MobSpell
    {
        Id = 9005, Name = "Blight of Ages", CastSeconds = 2.5f, HealthPercent = 10, Warning = "breathes out the rot of ages!", Noise = "breathes out: HAAAAAAAAAHHHH!", RecoverySeconds = .5f, RecastSeconds = 40f, AreaMeters = 100f,
        TargetType = 4, Resist = ResistType.Poison, ResistAdjust = NoResisting, IgnoresWalls = true, DurationFormula = 7, DurationLimit = 5,
        OnYou = "The rot of ages creeps into your lungs.", OnOther = " breathes the rot of ages.", Effects = [new(Damage, -80, 0, 100), new(PoisonCounter, 1, 0, 100)],
    });

    /// <summary>For the one he fights.</summary>
    public static readonly MobSpell Gaze = Make(new MobSpell
    {
        Id = 9006, Name = "Gaze of the Prismatic One", CastSeconds = 2f, HealthPercentAtOnce = 35, Noise = "fixes his gaze: GRRRRRRROOOOH!", RecoverySeconds = .5f, RecastSeconds = 20f, RangeMeters = 60f, TargetType = 5,
        Resist = ResistType.Magic, ResistAdjust = NoResisting, OnYou = "His gaze burns into your mind.", OnOther = " staggers under his gaze.", Effects = [new(Damage, -1, 0, 100)],
    });

    public static IReadOnlyList<MobSpell> All => [Venom, Cloud, Nova, Rift, Blight, Gaze];

    private static MobSpell Make(MobSpell spell) => spell with { Look = MobClassDatabase.LookOf(spell) };
}
