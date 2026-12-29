using System;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// What wears a character down besides enemies: falls, water in the lungs, hunger and drink. docs/reference/survival.md
// tells which numbers have a source and which are estimates.
public sealed partial class CombatEngine
{
    public const float SafeDropMeters = 5f;
    /// <summary>Such a drop does not hurt yet, but teaches those with the skill how to land.</summary>
    private const float PracticeDropMeters = 2.5f;
    private const float DrowningSeconds = 2f, SwimPracticeSeconds = 10f;
    private const string DrunkId = "alcohol";
    /// <summary>So many drinks make the floor move.</summary>
    private const int StaggerDrinks = 4, MostDrinks = 10;

    private float _drowningTimer, _swamFor, _staminaTimer, _breathUsed;
    private int _drinksShown;

    /// <summary>What a landing costs, by the metres since the highest point.</summary>
    /// <param name="overload">How far they are over their weight limit, as a part of it.</param>
    public static int FallDamage(float drop, int safeFall, float overload)
    {
        if (drop <= SafeDropMeters) return 0;
        double damage = .8 * Math.Pow(drop - SafeDropMeters, 1.5) * (1 + Math.Min(1f, overload)) * (1 - Math.Clamp(safeFall / 210f, 0f, .95f));
        return Math.Max(1, (int)damage);
    }

    /// <returns>The damage done.</returns>
    internal int LandFromFall(float drop, bool harmless)
    {
        if (!_player.IsAlive || drop < PracticeDropMeters) return 0;
        int damage = harmless || _player.IsInvulnerable ? 0 : FallDamage(drop, _player.GetSkill(SkillDatabase.SafeFall), _player.Overload);
        damage -= damage * AcrobaticsPercent / 100;
        Practice(SkillDatabase.SafeFall);
        if (damage > 0) Suffer(damage, $"{_player.Name} takes {damage} points of damage from the fall.", "");
        return damage;
    }

    /// <summary>How long the character can hold their breath.</summary>
    public static float BreathSeconds(int stamina) => 30f + .6f * Math.Clamp(stamina, 0, 255);

    /// <summary>What is left of the breath, from one to nothing.</summary>
    public float Breath => Math.Clamp(1f - _breathUsed / (BreathSeconds(_player.GetStat(StatId.Stamina)) * LongerBy(AaEffect.Breath)), 0f, 1f);

    /// <returns>The damage done now.</returns>
    internal int TickBreath(bool underWater, float dt)
    {
        if (!underWater || !_player.IsAlive || _player.BreathesWater || _player.IsInvulnerable) { _breathUsed = _drowningTimer = 0f; return 0; }
        _breathUsed += dt;
        if (Breath > 0f || (_drowningTimer -= dt) > 0f) return 0;
        _drowningTimer = DrowningSeconds;
        int damage = 4 + _player.MaxHp / 20;
        Suffer(damage, "You are drowning!", "Drowning");
        return damage;
    }

    internal void TickSwimming(bool strokes, float dt)
    {
        if (!strokes || (_swamFor += dt) < SwimPracticeSeconds) return;
        _swamFor = 0f;
        Practice(SkillDatabase.Swimming);
    }

    private void Suffer(int damage, string text, string source)
    {
        Show(null, "Damage", -Math.Min(_player.TrueHp - CharacterState.LeastHp + 1, damage), source);
        Message?.Invoke(text);
        if (_player.TakeDamage(damage)) OnCharacterDied();
        else OnPlayerDamagedDuringCast();
    }

    // ------------------------------------------------------------------------------------------------ food and drink

    /// <summary>Hunger, thirst and what they do to endurance.</summary>
    internal void TickAppetite(float dt)
    {
        if (!_player.IsAlive) return;
        if ((_staminaTimer += dt) >= EffectTickSeconds)
        {
            _staminaTimer -= EffectTickSeconds;
            // Gone in ten minutes when starving, back in five otherwise.
            if (_player.Appetite.IsStarving) _player.RestoreEndurance(-Math.Min(_player.Endurance, Math.Max(1, _player.MaxEndurance / 100)));
            else if (_player.Endurance < _player.MaxEndurance) _player.RestoreEndurance(Math.Max(1, _player.MaxEndurance / 50));
        }
        if (_player.IsNourished || !_player.Appetite.Tick(dt * (_player.Mount != null ? RidersAppetite : 1f) / LongerBy(AaEffect.FoodLasts), _player.Race)) return;
        FeedFromBags(false);
        FeedFromBags(true);
    }

    private void FeedFromBags(bool drink)
    {
        Appetite appetite = _player.Appetite;
        if (drink ? !appetite.IsThirsty : !appetite.IsHungry) return;
        if (NextMeal(_player.Inventory, drink) is not { } meal)
        {
            Message?.Invoke(drink ? "You are thirsty." : "You are hungry.");
            return;
        }
        _player.Inventory.Take(meal.Id);
        Swallow(meal);
        int left = _player.Inventory.Root.Contents().Sum(i => ItemDatabase.Get(i.Id) is { } item && (drink ? item.IsDrink : item.IsFood) ? i.Count : 0);
        if (left <= 1) Message?.Invoke(left == 1 ? $"You are low on {(drink ? "drink" : "food")}." : $"You are out of {(drink ? "drink" : "food")}.");
        ItemSpent?.Invoke();
    }

    /// <summary>The first food or drink in the bags, in the order of their places.</summary>
    internal static ItemDef? NextMeal(Inventory pack, bool drink)
        => pack.Root.Contents().Select(i => ItemDatabase.Get(i.Id)).FirstOrDefault(i => drink ? i?.IsDrink == true : i?.IsFood == true);

    private void Swallow(ItemDef meal)
    {
        _player.Appetite.Take(meal.IsDrink, meal.MealSeconds);
        Message?.Invoke(meal.IsDrink ? $"You drink {Some(meal)}." : $"You eat {Some(meal)}.");
    }

    // The two starting items are named with a star.
    private static string Some(ItemDef meal) => meal.Name.TrimEnd('*');

    private bool TryEat(ItemUse use)
    {
        ItemDef item = use.Item;
        string? problem = _player.IsHelpless ? "You cannot act." : use.Left() == 0 ? $"You have no {item.Name}."
            : !item.IsAlcohol && _player.Appetite.IsFull(item.IsDrink) ? $"You could not possibly {(item.IsDrink ? "drink" : "eat")} any more."
            : item.IsAlcohol && Drunkenness >= MostDrinks ? "You could not possibly drink any more." : null;
        if (problem != null) { Message?.Invoke(problem); return false; }
        use.Spend();
        if (item.IsAlcohol) DrinkAlcohol(item);
        else Swallow(item);
        ItemSpent?.Invoke();
        return true;
    }

    // ------------------------------------------------------------------------------------------------ alcohol

    /// <summary>How long one drink lasts: four minutes for a beginner, nine seconds for a master.</summary>
    public static float DrinkSeconds(int tolerance) => 240f * MathF.Pow(9f / 240f, Math.Clamp(tolerance, 0, 255) / 255f);

    private ActiveEffect? Drink => _player.ActiveEffects.FirstOrDefault(e => e.Id == DrunkId);
    /// <summary>How many drinks are still at work.</summary>
    internal int Drunkenness => Drink is { } drink ? (int)MathF.Ceiling(drink.RemainingSeconds / DrinkSeconds(_player.GetSkill(SkillDatabase.AlcoholTolerance)) - .001f) : 0;
    /// <summary>From nothing to one: how much the character sways on their feet.</summary>
    internal float Stagger => Math.Clamp((Drunkenness - StaggerDrinks + 1) / (float)(MostDrinks - StaggerDrinks + 1), 0f, 1f);

    private void DrinkAlcohol(ItemDef item)
    {
        float left = Math.Max(0f, Drink?.RemainingSeconds ?? 0f) + DrinkSeconds(_player.GetSkill(SkillDatabase.AlcoholTolerance));
        Message?.Invoke($"You drink {item.Name}.");
        SetDrunk(left);
        Practice(SkillDatabase.AlcoholTolerance);
    }

    /// <summary>Wears off one drink at a time.</summary>
    internal void TickAlcohol()
    {
        if (Drink is not { } drink) { _drinksShown = 0; return; }
        if (Drunkenness != _drinksShown) SetDrunk(drink.RemainingSeconds);
    }

    private void SetDrunk(float seconds)
    {
        _player.RemoveEffect(DrunkId);
        if (seconds <= 0f) return;
        int drinks = Math.Clamp((int)MathF.Ceiling(seconds / DrinkSeconds(_player.GetSkill(SkillDatabase.AlcoholTolerance)) - .001f), 1, MostDrinks);
        _drinksShown = drinks;
        _player.AddEffect(new ActiveEffect
        {
            Id = DrunkId, Name = "Alcohol", Source = "Alcohol", IsDebuff = true, IconGlyph = "~", DurationSeconds = seconds, RemainingSeconds = seconds,
            StatModifiers = { [StatId.Intelligence] = -8 * drinks, [StatId.Wisdom] = -8 * drinks, [StatId.Strength] = 2 * drinks, [StatId.Stamina] = 2 * drinks },
        });
    }
}
