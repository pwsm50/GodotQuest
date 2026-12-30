using System.Text.Json;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// The bank belongs to the character, like the bags. While its window is open the items can move there. docs/reference/bank.md.
public partial class GameplaySession
{
    internal BankWindow Bank { get; private set; } = null!;
    internal KeyringWindow Keys { get; private set; } = null!;
    private SpawnedNpc? _banker;

    internal Godot.Vector3 SpotForTest { get => _world.Player!.GlobalPosition; set => _world.Player!.TeleportTo(value); }

    private void WireBank()
    {
        AddWindow(Bank);
        AddWindow(Keys);
        Sheet.OpenKeyring += Keys.Toggle;
        Sheet.KeysHung += keys => Say(ChatKind.Loot, keys.Count == 1 ? $"{ItemDatabase.Get(keys[0])!.Name} is now on your keyring." : $"{keys.Count} keys are now on your keyring.");
        Bank.Moved += MoveCoins;
        Sheet.CoinsBanked += MoveCoins;
        Bank.Closed += CloseBank;
        Combat.PlayerDied += CloseBank;
    }

    internal void OpenBank(SpawnedNpc banker)
    {
        if (!Character.IsAlive || _combatMobs.TryGetValue(banker.Def.Id, out var mob) && mob.Aggroed) return;
        _banker = banker;
        Character.Inventory.Vault = Character.Vault;
        // What is in the shared places and was not saved yet counts as newer than what the server knows.
        Character.Vault.Stamped();
        // On a server the shared places wait for its word.
        Bank.Open(Character.Vault, banker.Name, Online == null && SharesBank);
        Online?.Tell(Msg.Bank, _ => { });
        if (!Sheet.IsOpen) Sheet.Open();
        Sheet.UpdateBag();
    }

    // They came around the time of Luclin.
    private bool SharesBank => Expansions.Has(Expansions.Luclin) || Character.Vault.HasShared;

    private void HearBank(bool busy, long stamp, string shared)
    {
        if (_banker == null) return;
        if (busy)
        {
            if (SharesBank) ShowMessage("Another of your characters is in the world, so the shared places in the bank stay closed.");
            return;
        }
        try { Character.Vault.Share([new Vault { Shared = JsonSerializer.Deserialize<InventoryItem>(shared) ?? new(), SharedStamp = stamp }]); }
        catch (JsonException) { return; }
        Bank.ShowShared(SharesBank);
        Sheet.UpdateBag();
    }

    internal void CloseBank()
    {
        if (_banker == null) return;
        _banker = null;
        // Something picked up from the bank stays there.
        Sheet.StopCarrying();
        Character.Inventory.Vault = null;
        Bank.Hide();
        Sheet.UpdateBag();
        WorldChanged?.Invoke();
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
