using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;

namespace CampCheck.Game.Combat;

/// <summary>
/// A combat discipline: a short stance on a long timer. While it lasts, the character carries an effect with the id of its ability.
/// Numbers from the TAKP server, see docs/reference/melee.md.
/// </summary>
internal sealed record Discipline(string Name, string ClassName, int Level, int Reuse, int Seconds)
{
    /// <summary>One timer serves them all.</summary>
    internal const string Timer = "timer:discipline";
    internal const string Flag = "discipline";
    private const int LongestReuse = 4320, ShortestReuse = 234, PerLevel = 54;

    internal string Started { get; init; } = "";
    internal string Faded { get; init; } = "";
    internal string Does { get; init; } = "";

    /// <summary>Percent more or less damage with weapons, given and taken.</summary>
    internal int Dealt { get; init; }
    internal int Taken { get; init; }
    /// <summary>Percent better or worse at hitting, and at not being hit.</summary>
    internal int Aim { get; init; }
    internal int Evasion { get; init; }
    internal bool AlwaysHits { get; init; }
    internal bool NeverHit { get; init; }
    internal bool AlwaysRipostes { get; init; }
    internal bool AlwaysParries { get; init; }
    internal bool AlwaysDodges { get; init; }
    internal bool AlwaysCrits { get; init; }
    internal bool NeverCrits { get; init; }
    internal bool AlwaysDoubles { get; init; }
    internal bool AlwaysDualWields { get; init; }
    /// <summary>No blow lands for less than this many times the weapon's damage.</summary>
    internal int LeastTimesBase { get; init; }
    /// <summary>Percent of the weapon's own delay taken off, on top of haste.</summary>
    internal int Quicker { get; init; }
    internal int ArcheryAim { get; init; }
    internal int ArcheryDamage { get; init; }
    /// <summary>Percent of melee damage that comes back as health.</summary>
    internal int Leech { get; init; }
    internal bool StopsSpells { get; init; }
    internal bool StopsFear { get; init; }
    internal bool SlaysUndead { get; init; }
    internal bool ResistsAll { get; init; }
    /// <summary>All songs sound as if played on the best instrument.</summary>
    internal float SongPower { get; init; }
    /// <summary>The one attack it waits for, by its ability's name, and how many percent harder that lands. It ends with that attack.</summary>
    internal string Next { get; init; } = "";
    internal int NextPercent { get; init; }

    internal string Id => $"disc_{ClassName.ToLowerInvariant()}_{Name.ToLowerInvariant().Replace(' ', '_')}";

    /// <summary>Every level above the one that teaches it takes 54 seconds off. The quicker half stops gaining at level 60.</summary>
    internal float ReuseAt(int level)
        => Math.Clamp(Reuse - (Math.Min(level, Reuse < 1620 ? Math.Max(60, Level) : level) - Level) * PerLevel, Math.Min(Reuse, ShortestReuse), LongestReuse);

    /// <summary>Resistant: three points at first, then a little more with the level.</summary>
    internal static int ResistsAt(int level) => level <= 34 ? 3 : level <= 40 ? 4 : level <= 50 ? 5 : Math.Min(10, level - 45);

    private static readonly Dictionary<string, Discipline> ById = new(StringComparer.OrdinalIgnoreCase);
    internal static IEnumerable<Discipline> All => ById.Values;
    internal static Discipline? Of(string id) => ById.GetValueOrDefault(id);

    internal static void Register()
    {
        const string War = "WARRIOR", Mnk = "MONK", Rog = "ROGUE", Pal = "PALADIN", Rng = "RANGER", Shd = "SHADOWKNIGHT", Brd = "BARD", Bst = "BEASTLORD";
        const string Normal = "You return to your normal fighting style.";
        Discipline riposte = new("", "", 0, 3600, 9) { AlwaysRipostes = true, Does = "You riposte every attack from the front." };
        Discipline stone = new("", "", 0, 720, 12) { Taken = -90, Does = "You take 90% less melee damage." };
        Discipline untouched = new("", "", 0, 3600, 8) { NeverHit = true, Does = "No melee attack can hit you." };
        Discipline strong = new("", "", 0, 1800, 12) { Dealt = 100, LeastTimesBase = 4, Does = "Your blows land twice as hard, and never for less than four times the weapon's damage." };
        Discipline fast = new("", "", 0, 1800, 15) { Quicker = 15, Does = "You attack faster, on top of any haste." };
        Discipline sure = new("", "", 0, 1800, 14) { AlwaysHits = true, Does = "Your attacks do not miss." };
        Discipline nimble = new("", "", 0, 1800, 12) { AlwaysDodges = true, Does = "You dodge every attack from the front." };

        Add(riposte with { Name = "Furious", ClassName = War, Level = 56, Started = "A consuming rage takes over your weapons.", Faded = "The rage leaves you." });
        Add(riposte with { Name = "Whirlwind", ClassName = Mnk, Level = 53, Started = "Your instincts take over as you turn aside every attack.", Faded = "Your fury fades." });
        Add(riposte with { Name = "Counterattack", ClassName = Rog, Level = 53, Started = "Your weapons move with uncanny grace.", Faded = "Your weapons lose their uncanny grace." });
        Add(stone with { Name = "Stonestance", ClassName = Mnk, Level = 51, Started = "Your body becomes one with the earth.", Faded = "You are no longer one with the earth." });
        Add(stone with { Name = "Protective Spirit", ClassName = Bst, Level = 55, Started = "A protective spirit guards you.", Faded = "The protective spirit leaves you." });
        Add(untouched with { Name = "Fortitude", ClassName = War, Level = 59, Started = "Your instincts take over as you avoid every attack.", Faded = "Your battle instinct leaves you." });
        Add(untouched with { Name = "Voiddance", ClassName = Mnk, Level = 54, Started = "You become untouchable.", Faded = "Your movements return to normal." });
        Add(strong with { Name = "Fellstrike", ClassName = War, Level = 58, Started = "Your weapons strike true.", Faded = "Your weapons lose their accuracy." });
        Add(strong with { Name = "Innerflame", ClassName = Mnk, Level = 56, Started = "Your muscles bulge with the force of will.", Faded = "Your strength of will fades." });
        Add(strong with { Name = "Bestial Rage", ClassName = Bst, Level = 60, Started = "A bestial fury consumes you.", Faded = "The bestial fury fades." });
        Add(strong with { Name = "Duelist", ClassName = Rog, Level = 59, Started = "Your muscles quiver with power.", Faded = "Your fury fades." });
        Add(fast with { Name = "Hundred Fists", ClassName = Mnk, Level = 57, Started = "Your fists begin to blur.", Faded = "Your hands slow down." });
        Add(fast with { Name = "Blinding Speed", ClassName = Rog, Level = 58, Started = "Your hands speed up.", Faded = "Your hands slow down." });
        Add(sure with { Name = "Charge", ClassName = War, Level = 53, Started = "Your focus becomes perfect.", Faded = "Your perfect focus fades." });
        Add(sure with { Name = "Deadeye", ClassName = Rog, Level = 54, Started = "You feel unstoppable.", Faded = "Your confidence fades." });
        Add(nimble with { Name = "Nimble", ClassName = Rog, Level = 55, Started = "You bounce about nimbly.", Faded = "Your movements return to normal." });
        Add(nimble with { Name = "Deftdance", ClassName = Brd, Level = 55, Reuse = 4320, Seconds = 15, AlwaysDualWields = true, Started = "You dance about nimbly.",
            Faded = "Your movements return to normal.", Does = "You dodge every attack from the front, and your off hand strikes every time." });

        Add(new("Aggressive", War, 60, 1620, 180) { Dealt = 33, Taken = 50, Started = "You assume an aggressive fighting style.", Faded = Normal, Does = "You deal a third more melee damage and take half as much again." });
        Add(new("Precision", War, 57, 1800, 180) { Aim = 50, Evasion = -33, Started = "You assume a precise fighting style.", Faded = Normal, Does = "You hit more often, and are hit more often." });
        Add(new("Defensive", War, 55, 900, 180) { Taken = -50, Dealt = -55, NeverCrits = true, Started = "You assume a defensive fighting style.", Faded = Normal, Does = "You take half the melee damage and deal 55% less. No critical hits." });
        Add(new("Evasive", War, 52, 900, 180) { Evasion = 50, Aim = -33, Started = "You assume an evasive fighting style.", Faded = Normal, Does = "You are hit less often, and hit less often." });
        Add(new("Mighty Strike", War, 54, 3600, 10) { AlwaysCrits = true, Started = "You feel like a killing machine.", Faded = "Your killer instinct fades.", Does = "Every hit is a critical hit." });
        Add(new("Kinesthetics", Rog, 57, 1800, 18) { AlwaysDoubles = true, AlwaysDualWields = true, Started = "Your arms feel alive with mystic energy.", Faded = "The mystic energy fades.", Does = "Both hands strike twice every time." });
        Add(new("Thunderkick", Mnk, 52, 540, 0) { Next = "Flying Kick", NextPercent = 75, Started = "Your feet glow with mystic power.", Faded = "The glow fades from your feet.", Does = "Your next Flying Kick lands 75% harder." });
        Add(new("Silentfist", Mnk, 59, 594, 0) { Next = "Dragon Punch", NextPercent = 65, Started = "Your body is filled with silent fury.", Faded = "The silent fury fades away.", Does = "Your next Dragon Punch lands 65% harder and can stun." });
        Add(new("Ashenhand", Mnk, 60, 4320, 0) { Next = "Eagle Strike", NextPercent = 500, Started = "Your hands clench with fatal fervor.", Faded = "Your fists lose their fervor.", Does = "Your next Eagle Strike lands six times as hard." });
        Add(new("Holyforge", Pal, 55, 4320, 300) { SlaysUndead = true, Started = "Your weapon is bathed in a holy light.", Faded = "The holy light fades from your weapon.", Does = "Your blows can slay the undead or cripple them." });
        Add(new("Sanctification", Pal, 60, 4320, 15) { StopsSpells = true, Started = "Your body is surrounded in an aura of sanctification.", Faded = "Your sanctification fades.", Does = "You resist every spell." });
        Add(new("Trueshot", Rng, 55, 4320, 120) { ArcheryAim = 33, ArcheryDamage = 102, Started = "Your bow crackles with natural energy.", Faded = "The natural energy fades from your bow.", Does = "Your arrows hit more often and twice as hard." });
        Add(new("Weapon Shield", Rng, 60, 4320, 20) { AlwaysParries = true, Started = "Your weapons begin to spin.", Faded = "Your weapons slow down.", Does = "You parry every attack from the front." });
        Add(new("Unholy Aura", Shd, 55, 4320, 0) { Next = "Harm Touch", NextPercent = 50, Started = "An unholy aura envelopes your body.", Faded = "The unholy aura fades.", Does = "Your next Harm Touch does half as much damage again." });
        Add(new("Leechcurse", Shd, 60, 4320, 20) { Leech = 100, Started = "Your skin glows with dark energy.", Faded = "The dark energy fades from your skin.", Does = "Your melee damage comes back to you as health." });
        Add(new("Puretone", Brd, 60, 4320, 240) { SongPower = 2.8f, Started = "Your voice becomes perfectly melodious.", Faded = "Your voice loses its perfection.", Does = "All your songs sound as if played on the finest instrument." });
        foreach (string cls in new[] { War, Mnk, Rog, Pal, Rng, Shd, Brd, Bst })
        {
            bool early = cls is War or Mnk or Rog;
            Add(new("Resistant", cls, early ? 30 : 51, 3600, 300) { ResistsAll = true, Started = "You channel your will into magical resistance.", Faded = "Your resistance fades.", Does = "You resist all magic a little better." });
            Add(new("Fearless", cls, early ? 40 : 54, 3600, 11) { StopsFear = true, Started = "Your will drives fear from your mind.", Faded = "The specter of fear returns to your mind.", Does = "Nothing can frighten you." });
        }
    }

    private static void Add(Discipline d)
    {
        ById[d.Id] = d;
        AbilityDatabase.Add(new AbilityDef
        {
            Id = d.Id, Name = d.Name + " Discipline", ClassName = d.ClassName, Level = d.Level, Era = Expansions.Kunark, Kind = AbilityKind.Ability, TargetType = AbilityTarget.Self,
            Resist = ResistType.None, RecastSeconds = d.Reuse, DurationSeconds = d.Seconds, Flags = { Flag },
            Description = d.Does + (d.Seconds > 0 ? "" : " It waits until then.") + " All disciplines share one timer.",
        });
    }
}
