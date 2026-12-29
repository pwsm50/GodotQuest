# Abilities from debug mode

F8, "Use all abilities", gives a character every spell, song and ability of every class at any level. "Raise or lower skills" changes skills. Both stay when debug mode ends, through zones, logging out and restarts, until the same button or Reset takes them back.

| | In debug mode | After it |
|---|---|---|
| Mana, reagents | None | As usual. A borrowed spell takes at most all the mana the character can hold, so classes without mana cast for nothing |
| Fizzles | None | Only for what the character has learned |
| Interrupted by blows | Never | As usual. Classes without the Channeling skill keep a borrowed spell |
| Practice | None | Only for what the character has learned |
| Unkillable, flying, `/give` and the like | Yes | No |

"Borrowed" means another class's, never learned, or above the character's level. Hotbars and Melody have a set for all abilities and one for the learned ones. The first stays in use as long as the character has all abilities.

Zones, expansions, flags and items are not part of this and stay as closed as they are for anybody.

## On a server

Each game owns its character, so nothing new goes over the wire. Only somebody whom the host gave the debug tools (`debug name`) can get abilities this way. They keep them after the host takes the tools back. The server notes such characters in `Account.Gifted` and measures their blows by the highest level instead of their own. See [anti-cheat](anti-cheat.md).

## Code and tests

`CharacterState.AllAbilities`, `PaysForAll`, `IsBorrowed` and `ManaFor`; `GameplaySession.SetDebugMode`; `GameServer.NoteGifts`. `CAMP_CHECK_DEBUGTOOLS_ONLY=1` tests a private world, `CAMP_CHECK_ONLINE_ONLY=gifts` a server.
