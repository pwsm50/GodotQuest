# Bank

Code: `Scripts/UI/BankWindow.cs`, `Scripts/Game/GameplaySession.Bank.cs`, `Scripts/Game/Items/Vault.cs`, `Scripts/Game/Content/Bankers.cs`, `Scripts/Net/GameServer.Bank.cs`. Test: `CAMP_CHECK_SURVIVAL_ONLY=1` with `--self-test`.

## Use

- Right-click a banker, or hail them, from up to 14 m. The bank opens next to the inventory and closes when you walk away, die or press Escape. Every banker opens the same bank and serves everyone, whatever their faction thinks.
- Eight places, each for an item or a bag with its contents. Clicking, dragging, swapping and Ctrl-click work as in the [inventory](loot-and-inventory.md).
- Two more places are shared by all of a player's characters in one world. They appear once Luclin is open 🔸 (EverQuest got them around its time) and refuse No Drop items.
- Coins: type amounts and press Deposit or Withdraw. Without an amount everything moves.
- Things in the bank weigh nothing, cannot be used there, stay after a death and do not count for quests.

## How it is kept

- The bank is `CharacterSave.Bank`. Older saves have none and get an empty one.
- Items only move there while `Inventory.Vault` is set, which is while the window is open.
- Every character's save has a copy of the shared places with a number that rises with each change (`Vault.SharedStamp`). The highest number counts, so an item and the bag it went into are always saved together. `Vault.Share` takes over the newest copy when a character enters the world.
- Online the server is asked each time (`Msg.Bank`). It answers with the newest copy, or that another character of the account is in the world. The shared places then stay closed, because two games could take the same thing twice.
- Deleting a character hands the newest copy to another one (`Vault.HandOver`). Without another character in that world, the shared things are deleted too.

## Bankers

`Bankers.cs` lists 56, by creature number: those of class 40 in the TAKP data behind the [zone populations](zone-populations.md), and later ones by name (Luclin, Velious, the Bazaar and the Plane of Knowledge). In Sanctus Seru and Katta Castellum one of each pair, Falak Tholos and Heracus Helsin, is inferred from the name 🔸. Chardok's Vault Master Shu\`zo is missing, because the zone's population leaves him out.
