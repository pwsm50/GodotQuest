using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>Where a pet goes when it has nobody to fight.</summary>
public enum PetOrder { Follow, Guard, Sit }

/// <summary>
/// A creature that serves a character: one they called, or one under their charm. Its owner's game runs it, also on a
/// server. It has a place in the world once <see cref="Stand"/> was called. docs/reference/pets.md
/// </summary>
public sealed class PetState
{
    private int _hp = 20, _maxHp = 20;

    public string TemplateId { get; set; } = "";
    public string Name { get; set; } = "Pet";
    public string ModelCode { get; set; } = "";
    public int Level { get; set; } = 1;
    public int Hp { get => Creature?.Hp ?? _hp; set { if (Creature != null) Creature.Hp = value; else _hp = value; } }
    public int MaxHp { get => Creature?.MaxHp ?? _maxHp; set => _maxHp = value; }
    public int DamageMin { get; set; } = 2;
    public int DamageMax { get; set; } = 4;
    public float AttackDelaySeconds { get; set; } = 2.5f;
    public float AttackTimer { get; set; } = 0.6f;
    /// <summary>The size of its body, or 0 for one that goes by its level.</summary>
    [JsonIgnore] internal float Height { get; init; }
    /// <summary>What spells such as Tiny Companion made of its size, 1 being the usual one.</summary>
    public float Resized { get; set; } = 1f;
    /// <summary>Seconds until it goes by itself, or 0 for one that stays.</summary>
    [JsonIgnore] internal float Left { get; set; }
    [JsonIgnore] public CombatMob? Target { get; set; }
    public bool IsUndead { get; set; }
    /// <summary>Spells on the pet.</summary>
    public List<ActiveEffect> Effects { get; set; } = new();

    // ------------------------------------------------------------------------------------------------ orders

    public PetOrder Order { get; set; }
    /// <summary>Whether it draws the attention of what it fights.</summary>
    public bool Taunts { get; set; } = true;
    /// <summary>It starts no fight by itself, not even when something strikes it.</summary>
    public bool Holds { get; set; }
    /// <summary>It was called off, and waits for the next blow before it defends anybody again.</summary>
    [JsonIgnore] internal bool Calmed { get; set; }

    // ------------------------------------------------------------------------------------------------ its place

    [JsonIgnore] public float X { get; private set; }
    [JsonIgnore] public float Y { get; private set; }
    [JsonIgnore] public float Z { get; private set; }
    /// <summary>It has a body in the world. Without one it counts as being with its owner.</summary>
    [JsonIgnore] public bool Stands { get; private set; }
    [JsonIgnore] internal float BodyRadius { get; set; } = .4f;

    internal void Stand(float x, float y, float z) => (X, Y, Z, Stands) = (x, y, z, true);
    internal void Vanish() => Stands = false;
    internal float DistanceTo(CombatMob mob) => mob.DistanceTo(X, Y, Z);
    internal bool Reaches(CombatMob mob) => DistanceTo(mob) <= CombatEngine.MeleeRange(mob);

    // ------------------------------------------------------------------------------------------------ what it is

    /// <summary>The creature of the zone that is charmed. Its health is the creature's.</summary>
    [JsonIgnore] internal CombatMob? Creature { get; init; }
    internal const string FromItem = "item:";
    /// <summary>An item made this pet, so no ability has to be known for it.</summary>
    internal bool IsFromItem => TemplateId.StartsWith(FromItem, StringComparison.Ordinal);
    /// <summary>An enchanter's animation, which obeys few orders.</summary>
    internal bool IsAnimation => Creature == null && ModelCode == "animation" && Type.StartsWith("Animation", StringComparison.Ordinal);
    /// <summary>EverQuest's name for this sort of pet, which is behind the colon of the template.</summary>
    internal string Type => TemplateId[(TemplateId.IndexOf(':') + 1)..];
    private MobProfile? _profile;
    /// <summary>Class, special attacks and spells, as far as a source gives them.</summary>
    [JsonIgnore] internal MobProfile Profile => Creature?.Profile ?? (_profile ??= Kin(Type)?.Profile ?? new MobProfile { Name = Name, Level = Level });
    /// <summary>What the source says of this sort of pet. The strongest few are missing there and take after the ones before them.</summary>
    internal static MobPetTemplate? Kin(string type) => MobClassDatabase.Pet(type switch
    {
        "SumEarthR15" or "SumWaterR15" or "SumFireR15" or "SumAirR15" => type[..^1] + "4",
        "skel_pet_61_" or "skel_pet_63_" or "skel_pet_65_" => "skel_pet_47_",
        "SumHammer" => "SumSword",
        _ => type,
    });
    public bool IsAlive => Hp > 0;

    // ------------------------------------------------------------------------------------------------ what it carries

    /// <summary>What its owner gave it. It is lost with the pet.</summary>
    public List<string> Items { get; set; } = new();
    private IEnumerable<ItemDef> Worn => Items.Select(ItemDatabase.Get).OfType<ItemDef>();
    internal ItemDef? InHand(bool off) => Worn.Where(Wields).Skip(off ? 1 : 0).FirstOrDefault();
    /// <summary>Whether this goes into its hands, the first such item into the main one and the next into the other.</summary>
    internal static bool Wields(ItemDef item) => item.IsWeapon && item.WeaponSkill is not ("Archery" or "Throwing");

    // ------------------------------------------------------------------------------------------------ how it fights

    private IEnumerable<ActiveEffect> On => Creature != null ? Creature.Effects.Where(e => !e.IsCharm) : Effects;
    internal IReadOnlyList<ActiveEffect> Shown => Creature?.Effects ?? Effects;
    internal bool IsHelpless => On.Any(e => e.IsStun || e.IsMez || e.IsFear);
    internal bool IsHeld => IsHelpless || On.Any(e => e.IsRoot);
    internal float SnarePercent => Math.Clamp(On.Where(e => e.IsSnare).Select(e => e.SlowPct).DefaultIfEmpty().Max(), 0f, 85f);
    private float SlowPercent => Math.Clamp(On.Where(e => !e.OnlySlowsFeet).Select(e => e.SlowPct).DefaultIfEmpty().Max(), 0f, 85f);
    /// <summary>The best haste of its spells and the best of what it wears.</summary>
    internal float HastePct => On.Select(e => e.HastePct).DefaultIfEmpty().Max() + Worn.Select(i => (float)i.HastePct).DefaultIfEmpty().Max();
    internal float SwingSpeed => (1f + HastePct / 100f) * (1f - SlowPercent / 100f);
    internal int Strength => On.Sum(e => e.StatModifiers.GetValueOrDefault(StatId.Strength));
    internal int Armor => 10 + Level * 3 + On.Sum(e => e.AcModifier) + Worn.Sum(i => i.Ac);

    // Weapons add twice their damage at most. Below level 10 a pet cannot make use of the better ones.
    private const int WeakestLevels = 10, WeakestMost = 21;
    internal int HighestBlow(bool off)
        => InHand(off) is { WeaponDamage: > 0 } weapon ? Math.Max(DamageMax, Level < WeakestLevels ? Math.Min(WeakestMost, weapon.WeaponDamage * 2) : weapon.WeaponDamage * 2) : DamageMax;

    // Everything below lasts only as long as a fight.
    internal float TickIn = CombatEngine.EffectTickSeconds, NoiseIn, StrikeIn, TauntIn, ClassAttackIn, SpellIn = 2f, CastLeft, Uncharmed;
    internal MobSpell? Casting;
    internal readonly Dictionary<int, double> SpellReady = new();

    /// <summary>EverQuest's creature skills, see <see cref="CombatMob.Skill"/>.</summary>
    internal int Skill(int fromLevel, int cap = 210) => Level < fromLevel ? 0 : Level > 50 ? Math.Max(cap, Math.Min(250, Level * 5)) : Math.Min(Level * 5, cap);

    /// <summary>A name as EverQuest gave its pets: one of seven letters and a few syllables.</summary>
    internal static string RandomName(Random dice)
    {
        string Any(params string[] parts) => parts[dice.Next(parts.Length)];
        while (true)
        {
            string name = Any("G", "J", "K", "L", "V", "X", "Z") + Any("", "ab", "ar", "as", "eb", "en", "ib", "ob", "on") + Any("", "an", "ar", "ek", "ob") + Any("er", "ab", "n", "tik");
            if (name.Length > 3 && name[1] is 'a' or 'e' or 'i' or 'o') return name;
        }
    }
}
