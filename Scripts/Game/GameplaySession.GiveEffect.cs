using CampCheck.Game.Combat;
using CampCheck.UI;

namespace CampCheck;

public partial class GameplaySession
{
    /// <summary>Debug: puts a buff or debuff on the player.</summary>
    internal void GiveEffect(EffectDef def)
    {
        if (!Escape.DebugEnabled) return;
        string? problem = Combat.Endow(def);
        DebugTools?.Report(problem ?? $"{def.Name}   ·   {(def.IsDebuff ? "Debuff" : "Buff")}");
        if (problem != null) Say(ChatKind.System, problem);
        else WorldChanged?.Invoke();
    }

    /// <summary>Debug: ends every buff and debuff except those of worn items.</summary>
    internal void RemoveEffects()
    {
        if (!Escape.DebugEnabled) return;
        Character.ClearEffects();
        DebugTools?.Report("All effects are gone, except those of worn items.");
        WorldChanged?.Invoke();
    }
}
