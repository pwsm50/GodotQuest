using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;

namespace CampCheck.Game.Characters;

internal enum AaTab { General = 1, Archetype, Class, PowerAdvance, PowerAbility }

/// <summary>EverQuest's numbers for what an ability changes for good.</summary>
internal enum AaEffect
{
    Health = 0, Mana = 15, SpellHate = 114, CriticalHit = 169, Avoidance = 172, DoubleAttackSkill = 177, FearResist = 181, StunResist = 195,
    HeadShot = 217, SlayUndead = 219, DoubleRiposte = 223, ReturnKick = 224, DoubleAttack = 225, TwoHandBash = 226, ShorterWait = 227, FoodLasts = 233, Channeling = 235,
    KeepIllusion = 238, Reclaim = 241, CharmHolds = 243, RootHolds = 244, Breath = 246, EndlessQuiver = 251, StabFromFront = 253, PetHold = 257,
    Mitigation = 259, Instrument = 260, InstrumentLimit = 261, StatLimit = 262, CraftMasteries = 263, NoFizzle = 265, ExtraTwoHandAttack = 266,
    BindWoundLimit = 269, SongRange = 270, RunSpeed = 271, SongLevel = 272, HealTwice = 274, MendTwice = 275, DualWield = 276, DeathPact = 277,
    FinishingBlow = 278, Flurry = 279, BindWound = 282, SpecialTwice = 283, HideMoving = 285, Knockback = 288, SongRunSpeed = 290, StrikeThrough = 292,
    SpellTwice = 294, Archery = 301, WeaponSpellDamage = 302, HeadShotLevel = 346, FinishingBlowLevel = 440,
}

/// <summary>Abilities whose effect no number in the list describes.</summary>
internal static class Aa
{
    internal const int CastingMastery = 83, Reinforcement = 86, Durability = 107, MassGroupBuff = 128, AlchemyMastery = 150, PermanentIllusion = 158, JewelcraftMastery = 159, ElementalPact = 182,
        ImprovedLayOnHands = 189, PoisonMastery = 244, ReinforcementMastery = 266, PhysicalEnhancement = 279, Acrobatics = 283, ScribbleNotes = 286, PlanarDurability = 423,
        FeignedMinion = 574, AnimationEmpathy = 580, RushToJudgment = 583, LivingShield = 586, ConsumptionOfTheSoul = 589, FerventBlessing = 593, TouchOfTheWicked = 596, ShroudOfStealth = 605,
        Ingenuity = 625, TheftOfLife = 634, UnholyTouch = 646;
}

/// <summary>What an ability that is used does, and how long until it can be used again.</summary>
/// <param name="Spells">The spell of each rank, or 0.</param>
/// <param name="Act">EverQuest's number for what no spell does, see CombatEngine.Alternate.cs.</param>
internal sealed record AaUse(int WaitSeconds, int[] Spells, int Act, int Mana, int SoonerAbility, int SoonerPercent);

internal sealed record AaDef(int Id, string Name, string Info, AaTab Tab, int Cost, int CostMore, int Ranks, int Level, int LevelMore, int Classes, int Era,
    int Needs, int NeedsRank, (int Effect, int Value, int Extra)[][] Effects, AaUse? Use)
{
    internal int CostOf(int rank) => Cost + CostMore * (rank - 1);
    internal int LevelOf(int rank) => Level + LevelMore * (rank - 1);
    internal int CostUpTo(int rank) => Enumerable.Range(1, rank).Sum(CostOf);
    /// <summary>It goes on a hotbar. Two abilities only make an earlier one better.</summary>
    internal bool IsUsed => Use != null && !AlternateAbilities.IsUpgrade(Id);
    internal bool FitsClass(ClassId cls) => (Classes & 1 << AlternateAbilities.NumberOf(cls)) != 0;
}

/// <summary>The alternate advancement abilities of Luclin and the Planes of Power, from AlternateAbilities.json (written by tools/import-aa.cjs).
/// docs/reference/alternate-advancement.md</summary>
internal static class AlternateAbilities
{
    internal const string Prefix = "aa_", ClassName = "ALTERNATE";
    // The numbers EverQuest gives the reach of a spell.
    private const int AroundCaster = 4, Corpse = 15, UndeadAround = 24, SummonedAround = 25, WholeGroup = 41, Group = 3, AroundTarget = 8;
    private const int DireCharm = 145, Regeneration = 131, Renewal = 531, Familiar = 155, BetterFamiliar = 533;
    /// <summary>EverQuest's order of the classes, from 1.</summary>
    private static readonly ClassId[] Classes =
    [
        ClassId.Warrior, ClassId.Cleric, ClassId.Paladin, ClassId.Ranger, ClassId.ShadowKnight, ClassId.Druid, ClassId.Monk, ClassId.Bard,
        ClassId.Rogue, ClassId.Shaman, ClassId.Necromancer, ClassId.Wizard, ClassId.Magician, ClassId.Enchanter, ClassId.Beastlord,
    ];

    private sealed record Data(Dictionary<int, AaDef> Abilities, Dictionary<int, MobSpell> Spells, Dictionary<int, (int Icon, string Swarm)> Extras, Dictionary<string, ItemPet> Swarms, HashSet<int> Flesh);
    private static readonly Lazy<Data> Loaded = new(Load);

    internal static IReadOnlyCollection<AaDef> All => Loaded.Value.Abilities.Values;
    internal static AaDef? Get(int id) => Loaded.Value.Abilities.GetValueOrDefault(id);
    internal static AaDef? Named(string name) => All.FirstOrDefault(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    internal static MobSpell? Spell(int id) => Loaded.Value.Spells.GetValueOrDefault(id);
    internal static int IconOf(int spell) => Loaded.Value.Extras.GetValueOrDefault(spell).Icon;
    /// <summary>The creatures that a spell calls to attack for a while, or null.</summary>
    internal static (string Type, ItemPet Pet)? Swarm(int spell)
        => Loaded.Value.Extras.GetValueOrDefault(spell).Swarm is { } type && Loaded.Value.Swarms.TryGetValue(type, out ItemPet? pet) ? (type, pet) : null;
    /// <summary>Items that Flesh to Bone turns into bone chips, by EverQuest's numbers.</summary>
    internal static bool IsFlesh(int item) => Loaded.Value.Flesh.Contains(item);
    internal static int NumberOf(ClassId cls) => Array.IndexOf(Classes, cls) + 1;

    /// <summary>The ability behind an entry of the hotbar, or null.</summary>
    internal static AaDef? Of(AbilityDef? ability)
        => ability != null && ability.Id.StartsWith(Prefix, StringComparison.Ordinal) && int.TryParse(Family(ability.Id).AsSpan(Prefix.Length), out int id) ? Get(id) : null;

    internal static bool IsFor(AaDef ability, CharacterState character) => ability.FitsClass(character.Class) && Expansions.Has(ability.Era);

    /// <summary>What the character can use, for the ability book.</summary>
    internal static IEnumerable<AbilityDef> Available(CharacterState character)
        => All.Where(a => a.IsUsed && character.Alternate.Rank(a.Id) > 0).Select(a => AbilityDatabase.Get(Prefix + a.Id)!);

    /// <summary>Puts those that are used among the abilities, so that they go on a hotbar. The rank is looked up when they are used.</summary>
    internal static void Register()
    {
        foreach (AaDef a in All.Where(a => a.IsUsed))
        {
            MobSpell? spell = Spell(a.Use!.Spells[0]);
            AbilityDatabase.Add(new AbilityDef
            {
                Id = Prefix + a.Id, Name = a.Name, ClassName = ClassName, Level = a.Level, Era = a.Era, Kind = spell is { CastSeconds: > 0f } ? AbilityKind.Spell : AbilityKind.Ability,
                TargetType = AbilityTarget.Self, RecastSeconds = a.Use.WaitSeconds, ManaCost = a.Use.Mana, CastTimeSeconds = spell?.CastSeconds ?? 0f, Description = a.Info,
            });
        }
    }

    internal static bool IsUpgrade(int id) => id is Renewal or BetterFamiliar;

    // ----------------------------------------------------------------- the rank that is used

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, AbilityDef> Ready = new();

    /// <summary>What the ability does at the character's rank, or the same ability when it is no alternate one. Null when the character does not have it.</summary>
    internal static AbilityDef? For(AbilityDef ability, CharacterState character)
    {
        if (!ability.IsAlternate || Of(ability) is not { Use: { } use } a) return ability;
        int rank = character.Alternate.Rank(a.Id);
        if (rank == 0 && character.AllAbilities) rank = 1;
        if (rank == 0) return null;
        int spell = a.Id switch
        {
            DireCharm => character.Class switch { ClassId.Druid => 2760, ClassId.Necromancer => 2759, _ => 2761 },
            Regeneration when character.Alternate.Rank(Renewal) is var better and > 0 => Get(Renewal)!.Use!.Spells[better - 1],
            Familiar when character.Alternate.Rank(BetterFamiliar) > 0 => Get(BetterFamiliar)!.Use!.Spells[0],
            _ => use.Spells[Math.Min(rank, use.Spells.Length) - 1],
        };
        return Ranked($"{Prefix}{a.Id}_{(spell > 0 ? spell : rank)}");
    }

    /// <summary>One rank of an ability: aa_, its number, and its spell or its rank. Other players' games ask for it by that name.</summary>
    internal static AbilityDef? Ranked(string id)
    {
        if (string.IsNullOrEmpty(id) || !id.StartsWith(Prefix, StringComparison.Ordinal)) return null;
        if (Ready.TryGetValue(id, out AbilityDef? known)) return known;
        string[] parts = id[Prefix.Length..].Split('_');
        if (parts.Length != 2 || !int.TryParse(parts[0], out int skill) || !int.TryParse(parts[1], out int number) || Get(skill) is not { Use: { } use } a) return null;
        AbilityDef made;
        if (Spell(number) is { } spell && spell.TargetType != Corpse)
        {
            made = ClassSpells.Ability(new ClassSpells.Row(spell, 0, IconOf(number), new Dictionary<string, int>(), new Dictionary<string, int> { [ClassName] = a.Era }), ClassName, a.Level, _ => false);
            made.RecastSeconds = use.WaitSeconds;
            made.ManaCost = use.Mana;
            if (made.IsInstant) made.Kind = AbilityKind.Ability;
        }
        else
        {
            if (number < 1 || number > a.Ranks && Spell(number) == null) return null;
            const int purgePoison = 3, warcry = 4, actOfValor = 10;
            made = new AbilityDef
            {
                Level = a.Level, Era = a.Era, ClassName = ClassName, Kind = AbilityKind.Ability, ManaCost = use.Mana, RecastSeconds = use.WaitSeconds, Description = a.Info,
                TargetType = use.Act switch { actOfValor or purgePoison => AbilityTarget.SingleAlly, warcry => AbilityTarget.Group, _ => AbilityTarget.Self },
                Flags = Spell(number)?.TargetType == Corpse ? ["resurrect"] : ["utility"], RestoresPercent = Spell(number)?.Effects[0].Base ?? 0,
            };
        }
        made.Id = id;
        made.Name = a.Name;
        return Ready.GetOrAdd(id, made);
    }

    /// <summary>All ranks of an ability share one wait.</summary>
    internal static string Family(string id)
        => id.StartsWith(Prefix, StringComparison.Ordinal) && id.IndexOf('_', Prefix.Length) is var end and > 0 ? id[..end] : id;

    /// <summary>Seconds until the character can use it again.</summary>
    internal static float WaitOf(AaDef a, CharacterState character)
        => a.Use is not { } use ? 0f : use.WaitSeconds * Math.Max(0f, 100f - use.SoonerPercent * (use.SoonerAbility > 0 ? character.Alternate.Rank(use.SoonerAbility) : 0)) / 100f;

    /// <summary>Puts EverQuest's rarer ways to aim a spell in terms of the usual ones.</summary>
    private static MobSpell Aim(MobSpell spell) => spell.TargetType switch
    {
        WholeGroup => spell with { TargetType = Group },
        UndeadAround or SummonedAround => spell with { TargetType = spell.RangeMeters > 0f ? AroundTarget : AroundCaster, OnlyKind = spell.TargetType == UndeadAround ? 10 : 11 },
        _ => spell,
    };

    private static Data Load()
    {
        using var stream = typeof(AlternateAbilities).Assembly.GetManifestResourceStream("AlternateAbilities.json") ?? throw new InvalidOperationException("AlternateAbilities.json is not embedded");
        using var json = JsonDocument.Parse(stream);
        JsonElement root = json.RootElement;
        var data = new Data(new(), new(), new(), new(), new());
        foreach (JsonElement row in root.GetProperty("abilities").EnumerateArray())
        {
            int Int(string name) => row.GetProperty(name).GetInt32();
            int[] needs = row.TryGetProperty("needs", out JsonElement n) ? Ints(n) : [0, 0];
            var effects = row.TryGetProperty("effects", out JsonElement ranks)
                ? ranks.EnumerateArray().Select(r => r.EnumerateArray().Select(e => (e[0].GetInt32(), e[1].GetInt32(), e[2].GetInt32())).ToArray()).ToArray() : [];
            AaUse? use = null;
            if (row.TryGetProperty("use", out JsonElement u))
            {
                int[] sooner = u.TryGetProperty("sooner", out JsonElement s) ? Ints(s) : [0, 0];
                use = new AaUse(u.GetProperty("wait").GetInt32(), Ints(u.GetProperty("spells")), u.GetProperty("act").GetInt32(),
                    u.TryGetProperty("mana", out JsonElement mana) ? mana.GetInt32() : 0, sooner[0], sooner[1]);
            }
            data.Abilities[Int("id")] = new AaDef(Int("id"), row.GetProperty("name").GetString()!, row.GetProperty("info").GetString()!, (AaTab)Int("tab"), Int("cost"), Int("costMore"),
                Int("ranks"), Int("level"), Int("levelMore"), Int("classes"), Int("era"), needs[0], needs[1], effects, use);
        }
        foreach (JsonProperty row in root.GetProperty("spells").EnumerateObject())
        {
            int id = int.Parse(row.Name);
            data.Spells[id] = Aim(MobClassDatabase.ReadSpell(id, row.Value));
            data.Extras[id] = (row.Value.GetProperty("icon").GetInt32(), row.Value.TryGetProperty("swarm", out JsonElement swarm) ? swarm.GetString()! : null!);
        }
        foreach (JsonProperty row in root.GetProperty("swarms").EnumerateObject())
        {
            int[] n = Ints(row.Value);
            data.Swarms[row.Name] = new ItemPet(n[0], n[1], n[2], n[3], n[4], n[5]);
        }
        data.Flesh.UnionWith(Ints(root.GetProperty("flesh")));
        return data;

        static int[] Ints(JsonElement list) => list.EnumerateArray().Select(v => v.GetInt32()).ToArray();
    }
}
