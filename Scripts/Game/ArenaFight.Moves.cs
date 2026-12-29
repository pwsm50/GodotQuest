using CampCheck.Game.Characters;
using CampCheck.Game.Combat;

namespace CampCheck.Game;

/// <summary>What the dragons of the Arena do beside biting. The first two aim, the next two strike around them, the last two punish the raid.</summary>
internal enum DragonMove : byte
{
    /// <summary>Fire or frost straight ahead.</summary>
    Breath,
    /// <summary>The head snaps toward anybody at all and breathes there.</summary>
    Snap,
    Buffet, Rake,
    /// <summary>They are too close to each other.</summary>
    Clash,
    /// <summary>One of them is hurt more than the other.</summary>
    Uneven,
}

/// <summary>One move of a dragon, as the owner of the zone tells it to every game. Each game works out what it does to its own people.</summary>
/// <param name="Lands">False while the dragon only gathers for it.</param>
/// <param name="Percent">For the last two, how much of everybody's health it takes.</param>
internal readonly record struct DragonDeed(byte Who, DragonMove Move, bool Lands, float X, float Y, float Z, float Yaw, float Percent)
{
    internal void Write(BinaryWriter w)
    {
        w.Write(Who); w.Write((byte)Move); w.Write(Lands); w.Write(X); w.Write(Y); w.Write(Z); w.Write(Yaw); w.Write(Percent);
    }
}

// The rules of the fight's own moves. None of the dragons' spells and abilities from home are used here. The numbers are choices of this
// game: docs/reference/dragon-flight.md.
internal sealed partial class ArenaFight
{
    /// <summary>Each. Tried with 23 test players of level 50 in the best gear, who won three times out of five.</summary>
    internal const int Health = 22_000;
    /// <summary>Their bites and claws, as a share of those in their lairs.</summary>
    internal const float Blows = .4f;

    internal const float ConeMeters = 45f, SplashMeters = 60f, SplashShare = .25f, ConeDegrees = 35f, SnapDegrees = 20f;
    internal const float BuffetMeters = 20f, BuffetDegrees = 100f, RakeMeters = 22f, RakeDegrees = 130f;
    internal const int BreathDamage = 140, BuffetDamage = 56, RakeDamage = 100;
    /// <summary>However well somebody resists, this much of the breath gets through.</summary>
    internal const int LeastPercent = 25;
    /// <summary>How long a dragon gathers before a move lands. A breath takes longest, and the snap leaves just enough to step aside.</summary>
    internal static float WindUp(DragonMove move) => move switch { DragonMove.Breath => 1.8f, DragonMove.Snap => 1.2f, DragonMove.Buffet => .9f, DragonMove.Rake => .9f, _ => 0f };
    /// <summary>
    /// When Nagafen gathers for a move: that many seconds after the fight began, and then every so many. Nothing about it is random, so that a raid can
    /// plan, and no two of these ever fall together. Vox does everything two seconds after him.
    /// </summary>
    internal static (float First, float Every) Times(DragonMove move) => move switch
    {
        DragonMove.Breath => (4f, 16f), DragonMove.Snap => (8f, 24f), DragonMove.Buffet => (16f, 24f), _ => (12f, 16f),
    };
    internal const float VoxLater = 2f;
    /// <summary>A move that has to wait for a spell or a stun is left out after so many seconds. The later ones keep their times.</summary>
    internal const float Patience = 2f;
    /// <summary>The line for the two punishments, always the same. Both come a moment before the first blast.</summary>
    internal const string ClashSign = "Fire and frost rush together between the dragons!", UnevenSign = "The air trembles, for one dragon bleeds more than the other!";
    /// <summary>So long wounds have to be uneven before the line comes, because a raid crosses the border now and then.</summary>
    internal const float UnevenSignAfter = .5f;

    /// <summary>Closer than this, from middle to middle, fire and frost meet.</summary>
    internal const float TooCloseMeters = 30f;
    /// <summary>How much more health one may have than the other, in percent of the whole.</summary>
    internal const float EvenPercent = 2f;
    internal const float PunishMeters = 130f;
    /// <summary>Seconds until the first blast, between blasts, and what they take, growing with each: all of somebody's health after 8 seconds without healing.</summary>
    internal const float ClashFirst = 1.5f, ClashEvery = 1f;
    internal static float ClashPercent(int blast) => 8f + 1.5f * blast;
    /// <summary>The same for uneven wounds: all after about 25 seconds.</summary>
    internal const float UnevenFirst = 3f, UnevenEvery = 2.5f;
    internal static float UnevenPercent(int blast) => 7f + blast;

    /// <summary>With nobody left to fight for so long, both are whole again.</summary>
    internal const float RestSeconds = 10f;

    /// <summary>What part of a move somebody feels, from where they stand: ahead of the dragon and to its side, in meters.</summary>
    internal static float Share(DragonMove move, float ahead, float side)
    {
        float away = MathF.Sqrt(ahead * ahead + side * side), degrees = MathF.Abs(MathF.Atan2(side, ahead)) * 180f / MathF.PI;
        return move switch
        {
            DragonMove.Breath => away <= ConeMeters && degrees <= ConeDegrees ? 1f : away <= SplashMeters ? SplashShare : 0f,
            DragonMove.Snap => away <= ConeMeters && degrees <= SnapDegrees ? 1f : away <= SplashMeters ? SplashShare : 0f,
            DragonMove.Buffet => away <= BuffetMeters && degrees <= BuffetDegrees ? 1f : 0f,
            DragonMove.Rake => away <= RakeMeters && degrees >= RakeDegrees ? 1f : 0f,
            _ => away <= PunishMeters ? 1f : 0f,
        };
    }

    internal static float Share(DragonDeed deed, float x, float z)
    {
        float dx = x - deed.X, dz = z - deed.Z, sin = MathF.Sin(deed.Yaw), cos = MathF.Cos(deed.Yaw);
        return Share(deed.Move, dx * sin + dz * cos, dx * cos - dz * sin);
    }

    /// <summary>
    /// The creature without what it does at home: no spells but Vox's heals, no roar, no summoning, no strikes of a class, and no need to stand under its
    /// belly for a spell to reach it. What it cannot be subdued by stays.
    /// </summary>
    internal static MobProfile Bare(MobProfile profile)
    {
        MobSpecial[] gone = [MobSpecial.Summon, MobSpecial.Enrage, MobSpecial.Rampage, MobSpecial.AreaRampage, MobSpecial.Flurry, MobSpecial.NoSpellsFromAfar,
            MobSpecial.TurnsToNearest, MobSpecial.WarriorSkills, MobSpecial.SlowQuickens, MobSpecial.AlwaysFlees, MobSpecial.FleesAt, MobSpecial.TauntImmune];
        // A wizard is the class that has no strike, block or parry of its own.
        // Vox heals herself as she does at home, with the same spells and the same mana (Paul, 2026-12-29). Nobody else, and nothing else.
        var spells = profile.TypeId != Vox ? MobSpellList.None : profile.Spells with { Proc = null, AllyChance = 0, Entries = profile.Spells.Entries.Where(e => e.Use == MobSpellUse.Heal).ToList() };
        return profile with { Class = ClassId.Wizard, Spells = spells, Specials = profile.Specials.Where(s => !gone.Contains(s.Key)).ToDictionary(s => s.Key, s => s.Value) };
    }

    // ---- what they say. Each line holds a hint.

    /// <summary>While they come. The first is Nagafen.</summary>
    internal static readonly (float At, int Who, string Text)[] Welcome =
    [
        (3f, 0, "WHO LAYS THEIR GREASY LITTLE PAWS UPON OUR EGG?!"),
        (7.5f, 1, "Mortals, my flame. It is ALWAYS mortals. They break into our homes, they paw through our hoards, and still it is not enough for them!"),
        (12.5f, 0, "You looted my lair. You counted MY gold with YOUR filthy fingers. And now you touch what is OURS? I will wear your bones as toothpicks!"),
        (17.5f, 1, "Keep your distance when we descend upon them, Nagafen. You remember what becomes of the world when frost and flame touch."),
        (22f, 0, "I remember, my frost. Nothing was left alive. Yet let them learn this: our blood is one. Wound one of us and spare the other, and we shall BOTH answer."),
        (27f, 1, "And do not cower beneath our bellies, little casters. That trick died in our lairs. Our breath finds you wherever you hide."),
    ];

    /// <summary>What each says while it gets away from its lair, in seconds after the last blow. The same in every game. The first is Nagafen.</summary>
    internal static readonly (float At, bool Far, string Text)[][] Farewell =
    [
        [
            (.3f, false, "ENOUGH! You dare draw blood from ME, you thieving little maggots?!"),
            (4.5f, false, "Choke on my gold, vermin! I was hoarding it before your kind had learned to walk upright, and I will take it back from your ashes!"),
            (11f, true, "My frozen queen shall hear of this. Come where Discord reigns within, if you dare, and burn before us BOTH!"),
        ],
        [
            (.3f, false, "My scales! You wretched, warm-blooded parasites, you have cracked my SCALES!"),
            (4.5f, false, "Paw through my treasures while you still have fingers to do it with. I will not perish in a cave for the amusement of mortals!"),
            (11f, true, "My beloved flame will know what you have done. Where Discord reigns within, we shall teach you what winter and fire can do TOGETHER!"),
        ],
    ];

    internal const string Hurry = "They hang in the air above the Arena, one of fire and one of frost, and wait for someone foolish enough.";

    private static string Pick(string[] lines) => lines[Random.Shared.Next(lines.Length)];

    /// <summary>What everybody near reads when a dragon gathers for a move.</summary>
    internal static string Sign(int who, DragonMove move, string target)
    {
        string name = Both[who].Name;
        return move switch
        {
            DragonMove.Breath => who == 0 ? $"{name} draws a deep breath, and flames lick between his teeth." : $"{name} draws a deep breath, and frost creeps from her jaws.",
            DragonMove.Snap => $"{name}'s head snaps toward {target}!",
            DragonMove.Buffet => $"{name} rears back and spreads {(who == 0 ? "his" : "her")} wings wide.",
            _ => $"{name}'s tail coils behind {(who == 0 ? "him" : "her")}.",
        };
    }

    /// <summary>To somebody who has not beaten both of them alone.</summary>
    internal static string UnprovenLine(int who, string target) => who == 0
        ? Pick([$"{target}! I do not know your scent. You never faced us in our lairs, and you dare stand HERE?", $"You have not EARNED this death, {target}! It will be all the quicker for it!"])
        : Pick([$"Who let this one in? {target} has never stood before us both. Such a fragile little guest...", $"{target}, uninvited and unproven. You will shatter first."]);

    internal static string Taunt(int who, DragonMove move, string target) => move switch
    {
        DragonMove.Breath => who == 0
            ? Pick(["Stand before me and BURN! The rest of you may enjoy the embers!", "There is no corner of this pit that my fire cannot warm!"])
            : Pick(["Stand before me and FREEZE! The chill will find the rest of you!", "Run where you like. Winter does not need to aim."]),
        DragonMove.Snap => who == 0 ? Pick([$"I SMELL YOU, {target}!", $"Did you think I had forgotten YOU, {target}?"]) : Pick([$"I see you there, {target}...", $"So quiet, {target}. So warm. Not for long."]),
        DragonMove.Buffet => who == 0 ? "OUT OF MY FACE, INSECTS!" : "Away from me, vermin!",
        DragonMove.Rake => who == 0 ? "Only fools creep up behind a dragon!" : "My tail has eyes of its own, little thieves.",
        DragonMove.Clash => who == 0 ? "TOO CLOSE! Fire and frost devour each other, and YOU WITH THEM! Run, worms, if you can drag us apart!" : "He is too near! Our breath runs wild! Nothing survives between frost and flame!",
        _ => "",
    };

    /// <param name="who">The one with more health left.</param>
    internal static string UnevenLine(int who) => who == 0
        ? "You bleed my beloved while I stand here WHOLE? OUR BLOOD IS ONE! Give me the same wounds, or burn!"
        : "Nagafen suffers, and you leave me untouched? OUR BLOOD IS ONE! Share it out evenly, or freeze!";
    internal static string ApartLine(int who) => who == 0 ? "Yes... keep her away from me. For your own sakes." : "Better. Hold him over there, and you may live a little longer.";
    internal static string EvenLine(int who) => who == 0 ? "Good. We bleed as one again." : "The balance is restored. For now.";
    /// <param name="who">The one who still lives.</param>
    internal static string MournLine(int who) => who == 0 ? "VOX! NO! ... Then finish it, thieves. I will not outlive her." : "Nagafen! My flame... Then come, thieves. I have nothing left to guard.";
    internal static string VictoryLine(int who) => who == 0 ? "Is that all? Send more of you. We have eternity, and we are not leaving." : "How quickly they cool. Who is next? We will wait right here.";
}
