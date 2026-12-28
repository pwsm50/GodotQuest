namespace CampCheck.Game.Characters;

/// <summary>How long since the last meal and the last drink. docs/reference/survival.md.</summary>
public sealed class Appetite
{
    /// <summary>After this long without food or water the body stops recovering.</summary>
    public const float StarvingSeconds = 3 * 3600f;
    /// <summary>Above this nobody can take another bite.</summary>
    public const float FullSeconds = 2 * 3600f;
    private const float FreshSeconds = 3600f;
    private const float LookSeconds = 90f;

    /// <summary>Seconds left until hunger, or below zero the time since it began.</summary>
    public float Food { get; private set; } = FreshSeconds;
    public float Drink { get; private set; } = FreshSeconds;
    private float _untilLook = LookSeconds;

    public bool IsHungry => Food <= 0f;
    public bool IsThirsty => Drink <= 0f;
    /// <summary>Mana and endurance no longer come back.</summary>
    public bool IsStarving => Food <= -StarvingSeconds || Drink <= -StarvingSeconds;
    public bool IsFull(bool drink) => (drink ? Drink : Food) >= FullSeconds;

    /// <summary>Big and restless races need twice as much.</summary>
    public static float Rate(RaceId race) => race is RaceId.Barbarian or RaceId.Halfling or RaceId.Ogre or RaceId.Troll ? 2f : 1f;

    /// <returns>Whether it is time to look for something to eat or drink.</returns>
    internal bool Tick(float seconds, RaceId race)
    {
        float spent = seconds * Rate(race);
        Food = MathF.Max(-StarvingSeconds, Food - spent);
        Drink = MathF.Max(-StarvingSeconds, Drink - spent);
        if ((_untilLook -= spent) > 0f) return false;
        _untilLook = LookSeconds;
        return true;
    }

    internal void Take(bool drink, float seconds)
    {
        if (drink) Drink += seconds;
        else Food += seconds;
    }

    /// <summary>Those from before there was hunger start well fed.</summary>
    internal void Restore(float? food, float? drink) => (Food, Drink) = (Clean(food), Clean(drink));
    private static float Clean(float? value) => value is { } v && float.IsFinite(v) ? Math.Clamp(v, -StarvingSeconds, 10 * FullSeconds) : FreshSeconds;

    /// <summary>In a word, for the character sheet.</summary>
    public static string Describe(float left, bool drink) => left switch
    {
        <= -StarvingSeconds => drink ? "Parched" : "Starving",
        <= 0f => drink ? "Thirsty" : "Hungry",
        >= FullSeconds => "Full",
        _ => left >= 5940f ? $"{left / 3600f:0} hours" : $"{Math.Max(1, MathF.Round(left / 60f)):0} min",
    };
}
