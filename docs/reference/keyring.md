# Keyring

Keys hang on a ring of their own. They take no place in the bags and weigh nothing. The key at the lower right of the character sheet opens the window.

## What goes on it

- Every item that opens a door or a teleporter in the [door data](doors.md), also when it does not look like a key: the Trakanon Idol, the Hand of Glory, the Scepter of Shadows.
- Everything that EverQuest calls a key, and what has the word in its name, such as the shackle keys of Crushbone.
- The Mark of Justice, which only a script asks for.
- Not: letters, trinkets and parts of something. `Keyring.NoKeys` lists them.
- Not: gear, potions and other things that teleport by a spell of their own.
- Gear that is a key as well, such as the Ring of the Shissar, hangs there until it is worn, and opens its way from both places.

## Rules

- A key goes on the ring by itself, wherever it comes from, also with full bags. Put into a bag, it goes back.
- A click takes it on the pointer, like any item. So it can be given to a creature, traded, dropped, put into the bank or destroyed. What comes back hangs on the ring again.
- Quests, recipes and spells find keys on the ring as they do in the bags. Lore, No Drop and No Rent count there too.
- Merchants do not offer to buy keys from the ring.
- A key that is put into the bank stays there. Keys that a trader offers in a satchel stay there as well.
- The dead keep their ring. Keys on a corpse from before there was a ring go on it when the owner takes them back.
- The keys of the Plane of Sky still vanish outside of it.
- A key that a quest has noted for good (`KeyRingAdd`) shows without the item. It can only be looked at.

## Online

The ring is a part of the character, so each player's game owns it like the bags, and the server stores it with the character. `Inventory.AllIds` includes it, so the server's quests and its watch for cheats count keys as before. Things change hands by the same ways as everything else ([items exist once](duplication.md)).

## Code

- `Scripts/Game/Items/Keyring.cs` says what a key is and holds `Inventory.Ring`. `Inventory.Store` hangs keys up, `Recover` collects what lies in the bags.
- Code that looks through the inventory uses `Inventory.Stock` or `Places`, not `Root`, when keys matter.
- The first load of an older save (`Ring` is null) also takes keys out of the character's own bank places. The shared places are left alone.
- `CAMP_CHECK_INVENTORY_ONLY=keys` with `--self-test`, and `CAMP_CHECK_ONLINE_ONLY=keys` for a server, a lost connection and what the server has stored.
