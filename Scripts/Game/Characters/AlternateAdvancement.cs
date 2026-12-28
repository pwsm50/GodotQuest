using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Content;

namespace CampCheck.Game.Characters;

/// <summary>What a save keeps of alternate advancement.</summary>
public sealed class AlternateSave
{
    public Dictionary<int, int> Ranks { get; set; } = new();
    public int Unspent { get; set; }
    public long Xp { get; set; }
    public int Percent { get; set; }

    internal AlternateSave Copy() => new() { Ranks = new(Ranks), Unspent = Unspent, Xp = Xp, Percent = Percent };
}

/// <summary>A character's alternate advancement: the share of experience that goes there, the points, and what they bought.
/// Everything reads from here what an ability adds. It is 0 without the ability, and while its expansion is closed.</summary>
public sealed class AlternateAdvancement
{
    // Rule AA:ExpPerPoint of the TAKP server, whose experience is on the same scale as this game's.
    internal const long XpPerPoint = 18_750_000;
    internal const int FirstLevel = 51, MostUnspent = 30, StepPercent = 10;
    /// <summary>Points that have to be spent in General before Archetype, and in Archetype before Class.</summary>
    private const int GeneralFirst = 6, ArchetypeFirst = 12;

    private readonly CharacterState _owner;
    private readonly Dictionary<int, int> _ranks = new();
    private Dictionary<AaEffect, List<(AaDef Ability, int Value, int Extra)>>? _worth;
    private int _worthFor = -1;

    internal AlternateAdvancement(CharacterState owner) => _owner = owner;

    public IReadOnlyDictionary<int, int> Ranks => _ranks;
    private Guarded _unspent;
    public int Unspent { get => (int)_unspent.Get("Advancement points"); private set => _unspent.Set(value); }
    public long Xp { get; private set; }
    /// <summary>The share of experience that goes to points instead of the next level.</summary>
    public int Percent { get; private set; }
    internal bool IsOpen => Expansions.Has(Expansions.Luclin);
    internal bool CanEarn => IsOpen && _owner.Level >= FirstLevel;
    internal int Spent => _ranks.Sum(r => AlternateAbilities.Get(r.Key)?.CostUpTo(r.Value) ?? 0);
    internal int SpentIn(AaTab tab) => _ranks.Sum(r => AlternateAbilities.Get(r.Key) is { } a && a.Tab == tab ? a.CostUpTo(r.Value) : 0);
    internal event Action? PointGained;

    // ----------------------------------------------------------------- what the abilities add

    /// <summary>The rank of an ability, or 0.</summary>
    internal int Rank(int id) => _ranks.TryGetValue(id, out int rank) && AlternateAbilities.Get(id) is { } a && AlternateAbilities.IsFor(a, _owner) ? rank : 0;

    /// <summary>What all abilities together add to something.</summary>
    /// <param name="only">For effects that are about one skill or attribute, its number in EverQuest.</param>
    internal int Value(AaEffect effect, int? only = null)
    {
        int sum = 0;
        foreach (var (_, value, extra) in Worth(effect)) if (only == null || extra == only) sum += value;
        return sum;
    }

    /// <summary>The largest of what the abilities add.</summary>
    internal int Most(AaEffect effect) => Worth(effect).Select(w => w.Value).DefaultIfEmpty().Max();

    /// <summary>Percent chance or bonus of one ability alone.</summary>
    internal int ValueOf(int ability, AaEffect effect) => Worth(effect).Where(w => w.Ability.Id == ability).Sum(w => w.Value);

    internal IReadOnlyList<(AaDef Ability, int Value, int Extra)> Worth(AaEffect effect)
    {
        if (_ranks.Count == 0) return [];
        if (_worth == null || _worthFor != Expansions.Open)
        {
            _worthFor = Expansions.Open;
            _worth = new();
            foreach (AaDef a in Held())
                foreach (var (kind, value, extra) in EffectsOf(a))
                {
                    if (!_worth.TryGetValue((AaEffect)kind, out var list)) _worth[(AaEffect)kind] = list = new();
                    list.Add((a, value, extra));
                }
        }
        return _worth.TryGetValue(effect, out var found) ? found : [];
    }

    internal IEnumerable<AaDef> Held() => _ranks.Keys.Where(id => Rank(id) > 0).Select(id => AlternateAbilities.Get(id)!);
    internal (int Effect, int Value, int Extra)[] EffectsOf(AaDef a) => Rank(a.Id) is var rank and > 0 && a.Effects.Length >= rank ? a.Effects[rank - 1] : [];

    /// <summary>Percent more health.</summary>
    internal float HealthPercent
    {
        get
        {
            float more = Rank(Aa.Durability) switch { 1 => 2f, 2 => 5f, 3 => 10f, _ => 0f } + 2f * Rank(Aa.PhysicalEnhancement);
            // One rank for each level from 61.
            int planar = Math.Min(Rank(Aa.PlanarDurability), Math.Max(0, _owner.Level - 60));
            return more + planar * (_owner.Class == ClassId.Warrior ? 1.5f : 1f);
        }
    }

    /// <summary>The most that an attribute can reach. EverQuest counts them strength, stamina, agility, dexterity, wisdom, intelligence, charisma.</summary>
    internal int StatLimit(StatId stat) => 255 + Value(AaEffect.StatLimit, stat switch
    {
        StatId.Strength => 0, StatId.Stamina => 1, StatId.Agility => 2, StatId.Dexterity => 3, StatId.Wisdom => 4, StatId.Intelligence => 5, _ => 6,
    });

    // ----------------------------------------------------------------- points

    internal void SetPercent(int percent)
    {
        Percent = Math.Clamp(percent / StepPercent * StepPercent, 0, 100);
        _owner.NotifyChanged();
    }

    /// <summary>Takes the share of what a kill teaches that goes to points.</summary>
    /// <returns>What is left for the next level.</returns>
    internal long Take(long amount)
    {
        if (!CanEarn || Percent <= 0 || Unspent >= MostUnspent) return amount;
        long share = amount * Percent / 100;
        Xp += share;
        int gained = (int)Math.Min(Xp / XpPerPoint, MostUnspent - Unspent);
        Xp -= gained * XpPerPoint;
        if (Unspent + gained >= MostUnspent) Xp = Math.Min(Xp, XpPerPoint - 1);
        Unspent += gained;
        for (int i = 0; i < gained; i++) PointGained?.Invoke();
        return amount - share;
    }

    /// <summary>Debug: points for nothing, also more than the usual limit.</summary>
    internal void Grant(int points)
    {
        Unspent = Math.Clamp(Unspent + points, 0, 9999);
        _owner.NotifyChanged();
    }

    /// <summary>Why the next rank cannot be bought, or null when it can.</summary>
    internal string? WhyNot(AaDef a, bool ignorePoints = false)
    {
        if (!AlternateAbilities.IsFor(a, _owner)) return Expansions.Has(a.Era) ? "Not for your class." : $"Needs {Expansions.Names[a.Era]}.";
        int next = Rank(a.Id) + 1;
        if (next > a.Ranks) return "You have every rank.";
        if (a.Needs != 0 && Rank(a.Needs) < a.NeedsRank && AlternateAbilities.Get(a.Needs) is { } first)
            return first.Ranks == 1 ? $"Needs {first.Name}." : $"Needs {first.Name}, rank {a.NeedsRank}.";
        if (_owner.Level < a.LevelOf(next)) return $"Needs level {a.LevelOf(next)}.";
        if (a.Tab == AaTab.Archetype && SpentIn(AaTab.General) < GeneralFirst) return $"Spend {GeneralFirst} points in General first.";
        if (a.Tab == AaTab.Class && SpentIn(AaTab.Archetype) < ArchetypeFirst) return $"Spend {ArchetypeFirst} points in Archetype first.";
        return !ignorePoints && Unspent < a.CostOf(next) ? $"Costs {a.CostOf(next)} points." : null;
    }

    internal bool Buy(int id)
    {
        if (AlternateAbilities.Get(id) is not { } a || WhyNot(a) != null) return false;
        int next = Rank(id) + 1;
        Unspent -= a.CostOf(next);
        Set(a, next);
        return true;
    }

    /// <summary>Debug: every rank that the character's level, class and expansions allow.</summary>
    internal void BuyAll()
    {
        foreach (AaDef a in AlternateAbilities.All.Where(a => AlternateAbilities.IsFor(a, _owner)))
        {
            int rank = Enumerable.Range(1, a.Ranks).LastOrDefault(r => a.LevelOf(r) <= _owner.Level);
            if (rank > Rank(a.Id)) _ranks[a.Id] = rank;
        }
        Refresh();
    }

    /// <summary>Debug: takes everything back and returns the points.</summary>
    internal void Reset()
    {
        Unspent += Spent;
        _ranks.Clear();
        Refresh();
    }

    private void Set(AaDef a, int rank)
    {
        _ranks[a.Id] = rank;
        Refresh();
    }

    internal AlternateSave Snapshot() => new() { Ranks = new(_ranks), Unspent = Unspent, Xp = Xp, Percent = Percent };

    internal void Restore(AlternateSave? save)
    {
        _ranks.Clear();
        foreach (var (id, rank) in save?.Ranks ?? new())
            if (AlternateAbilities.Get(id) is { } a && rank > 0) _ranks[id] = Math.Min(rank, a.Ranks);
        Unspent = Math.Max(0, save?.Unspent ?? 0);
        Xp = Math.Clamp(save?.Xp ?? 0, 0, XpPerPoint - 1);
        Percent = Math.Clamp(save?.Percent ?? 0, 0, 100);
        Refresh();
    }

    private void Refresh()
    {
        _worth = null;
        // Those that are used are learned, so that hotbars take them.
        foreach (AaDef a in AlternateAbilities.All.Where(a => a.IsUsed))
            if (_ranks.ContainsKey(a.Id)) _owner.LearnAbility(AlternateAbilities.Prefix + a.Id, "alternate advancement");
            else _owner.RemoveAbility(AlternateAbilities.Prefix + a.Id);
        _owner.AlternateChanged();
    }
}
