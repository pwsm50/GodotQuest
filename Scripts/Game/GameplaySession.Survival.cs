using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.World;

namespace CampCheck;

// Falls, breath, weight, food and drink of the player. Each player's own game does this for its own character.
// docs/reference/survival.md.
public partial class GameplaySession
{
    private const float WeighSeconds = .5f;
    // The old starting food of EverQuest, 20 of each since March 2002.
    internal const int StartingMeals = 20;
    internal static readonly string[] StartingFood = ["bread_cakes", "skin_of_milk"];

    private float _weighTimer;
    private bool _wasOverloaded;
    internal bool UnderWaterForTest;

    private void WireSurvival()
    {
        if (_world.Player is { } player)
        {
            player.Landed += OnLanded;
            TreeExiting += () => player.Landed -= OnLanded;
        }
        Combat.PlayerDied += () => { Combat.TickBreath(false, 0f); _world.Hud.SetBreath(null); };
        Weigh();
        _wasOverloaded = Character.Overload > 0f;
    }

    private void OnLanded(float drop)
    {
        if (!Character.IsAlive || _reviveTimer > 0f) return;
        // Nobody has been hurt by a fall in the Bazaar since January 2002.
        Hurt(Combat.LandFromFall(drop, harmless: _world.ZoneCode == "bazaar"));
    }

    private void Hurt(int damage)
    {
        if (damage <= 0) return;
        _hudTimer = 1f;
        if (Character.IsAlive && _world.Player is { InOneShot: false } player) player.PlayOneShot(AvatarAnimState.Damage);
    }

    private void TickSurvival(PlayerController? player, float step)
    {
        if ((_weighTimer -= step) <= 0f)
        {
            _weighTimer = WeighSeconds;
            Weigh();
            if (Character.Overload > 0f != _wasOverloaded)
            {
                _wasOverloaded = !_wasOverloaded;
                ShowMessage(_wasOverloaded ? $"You are encumbered! You carry {Character.CarriedWeight / 10} pounds and can bear {Character.WeightLimit / 10}." : "You are no longer encumbered.");
            }
        }
        Combat.TickAppetite(step);
        Combat.TickAlcohol();
        if (player == null) return;
        player.SwimFactor = SwimSpeed(Character.GetSkill(SkillDatabase.Swimming));
        player.Stagger = Combat.Stagger;
        Combat.TickSwimming(player.IsSwimming && Combat.PlayerMoving, step);
        bool under = player.IsUnderWater || UnderWaterForTest;
        Hurt(Combat.TickBreath(under, step));
        _world.Hud.SetBreath(under && !Character.BreathesWater ? Combat.Breath : null);
    }

    /// <summary>A master swims about a fifth faster than a beginner.</summary>
    internal static float SwimSpeed(int skill) => PlayerController.SwimSpeedFactor + .15f * Math.Min(1f, skill / 200f);

    private void Weigh()
    {
        Character.SetCarriedWeight(Load.Carried(Character, Combat.CoinsCopper));
        Character.SetMeals(CombatEngine.NextMeal(Character.Inventory, drink: false), CombatEngine.NextMeal(Character.Inventory, drink: true));
    }

    /// <summary>A new character's food and drink.</summary>
    internal void GiveStartingMeals()
    {
        foreach (string id in StartingFood)
        {
            int left = Character.Inventory.Store(id, StartingMeals);
            for (; left > 0; left--) Character.Inventory.Grant(id);
        }
    }
}
