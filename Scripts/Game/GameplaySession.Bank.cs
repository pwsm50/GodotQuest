using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.UI;

namespace CampCheck;

// The bank belongs to the character, like the bags. While its window is open the items can move there. docs/reference/bank.md.
public partial class GameplaySession
{
    internal BankWindow Bank { get; private set; } = null!;
    private SpawnedNpc? _banker;

    private void WireBank()
    {
        AddChild(Bank = new BankWindow(Sheet, () => Combat.CoinsCopper));
        Bank.Moved += MoveCoins;
        Bank.Closed += CloseBank;
        Combat.PlayerDied += CloseBank;
    }

    internal void OpenBank(SpawnedNpc banker)
    {
        if (!Character.IsAlive || _combatMobs.TryGetValue(banker.Def.Id, out var mob) && mob.Aggroed) return;
        _banker = banker;
        Character.Inventory.Vault = Character.Vault;
        // Shared places came around the time of Luclin.
        Bank.Open(Character.Vault, banker.Name, Expansions.Has(Expansions.Luclin) || Character.Vault.HasShared);
        if (!Sheet.IsOpen) Sheet.Open();
        Sheet.UpdateBag();
    }

    internal void CloseBank()
    {
        if (_banker == null) return;
        _banker = null;
        // Something picked up from the bank stays there.
        Sheet.PutBack();
        Character.Inventory.Vault = null;
        Bank.Hide();
        Sheet.UpdateBag();
        WorldChanged?.Invoke();
    }

    private void TickBank()
    {
        if (_banker is { } banker && (!banker.IsAlive || !InTalkRange(banker))) CloseBank();
    }

    /// <param name="copper">Into the bank, or below zero out of it.</param>
    private void MoveCoins(int copper)
    {
        var vault = Character.Vault;
        if (_banker == null) return;
        if (copper > 0)
        {
            copper = Math.Min(copper, int.MaxValue - vault.Copper);
            if (!Combat.TrySpendCoins(copper)) return;
        }
        else
        {
            copper = -Math.Min(-copper, Math.Min(vault.Copper, int.MaxValue - Combat.CoinsCopper));
            Combat.AddCoins(-copper);
        }
        vault.Copper += copper;
        Sheet.UpdateBag();
        Weigh();
        WorldChanged?.Invoke();
    }
}
