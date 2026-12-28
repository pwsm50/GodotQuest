using CampCheck.Game.Characters;
using CampCheck.Game.Content;

namespace CampCheck.Game.Items;

/// <summary>What the create screen can show a new character in, from the least to the most.</summary>
internal enum Outfit { Newcomer, Adventurer, Veteran, Champion, Legend }

/// <summary>
/// Dresses the figure on the create screen. It only ever makes a stand-in that is thrown away afterwards: the character who enters
/// the game is another one, dressed by <see cref="StartingGear"/>. docs/reference/character-select.md.
/// </summary>
internal static class PreviewGear
{
    internal const Outfit Usual = Outfit.Adventurer;

    internal static string Describe(Outfit outfit) => outfit switch
    {
        Outfit.Newcomer => "What you start with: a simple weapon and a cloth shirt.",
        Outfit.Adventurer => "The plain gear of the first levels.",
        Outfit.Veteran => "Solid gear of an experienced adventurer.",
        Outfit.Champion => "The best of the classic game, with the armor of the planes.",
        _ => $"The best of everything up to {Expansions.Names[Expansions.Open]}.",
    };

    /// <summary>Why it cannot be shown, or null. In the classic game nothing is better than a champion's gear.</summary>
    internal static string? WhyClosed(Outfit outfit) => outfit == Outfit.Legend && Expansions.Open == Expansions.Classic ? "The best gear of later expansions, and none of them is open." : null;

    /// <summary>A stand-in with the looks of that character.</summary>
    internal static CharacterState Model(CharacterDraft draft, Outfit outfit)
    {
        var model = new CharacterState(draft);
        switch (outfit)
        {
            case Outfit.Newcomer: StartingGear.Dress(model); break;
            case Outfit.Adventurer: SummonGear.Dress(model, GearTier.Starter); break;
            default:
                model.SetLevel(outfit == Outfit.Legend ? Math.Max(SummonGear.ClassicLevel, CharacterState.MaxLevel) : SummonGear.ClassicLevel);
                SummonGear.Dress(model, outfit == Outfit.Veteran ? GearTier.Medium : GearTier.BestInSlot);
                break;
        }
        return model;
    }
}
