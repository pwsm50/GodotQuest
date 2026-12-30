# Who may loot mythical items

Paul, 2026-12-29: only somebody who took part in the kill may loot a mythical item. Whoever died in the fight and wasn't there when the boss fell may. Whoever lost the connection has to ask a game master. How the items look, and the line about who first looted them, is in [tooltips](tooltips.md#mythical-items).

A world has a single one of each mythical item, ever. It counts when somebody loots it, not when it drops.

## Who took part

The server keeps a list for the attempt that ends with the boss dead (`SharedZone.Mythical.cs`):

- Everybody it hates: whoever hurt it, angered it, or healed somebody who fights it, and so do owners of pets.
- Friends of theirs in the same group or raid within 200 m of it, whatever they do there.
- Whoever died or left the zone stays on the list. An attempt is over when nobody has fought it for 30 seconds, and the next one starts an empty list.
- When it dies, whoever has lost the connection is left out. The server notices a pulled cable only after some seconds, so somebody who drops in the last moment can still be on it.

The 200 m and the 30 seconds are Claude's choice.

## The corpse

- The one who gets the corpse gets the mythical item with it if they are on the list. If not, it lies on a free corpse of its own.
- On a free corpse everybody can take the rest. For somebody who isn't on the list, the mythical item stays there, and a message says why.
- Such corpses are not cleared away early when many lie around. If one rots, the item is not used up, and the next kill drops it again.
- The taker's game only asks. The server looks at the list, writes it down in `relic.json` and then [owes](duplication.md) it to them. What still lies on other corpses vanishes.

## Game masters

- `/gmfought name` (GM) puts somebody on the list of the last kill whose item nobody has yet. Not for one's own account. It is noted in the record of what the staff did.
- `/gmgive name Breastplate of the Sleeper` gives it to somebody on the list, when the corpse is gone. That counts as looting it. It is refused when somebody has it already, or when nobody has killed the boss.
- The server's console has both: `gmfought` and `gmgive`.

## A new mythical item

1. Give it the word `Mythical` in `flags` in `RaidGear.json`.
2. Name the boss that leaves it in `GameplaySession.MythicalOf`, not in the loot tables. Everything else follows.

## In a private world

There is nobody else, so there is no list. The record of who has it is the same.

## Checks

With `--self-test --zone sleeper` and the real zone; the second one needs `gfaydark` too.

- `CAMP_CHECK_FEEL_ONLY=relic`: alone.
- `CAMP_CHECK_ONLINE_ONLY=relic`: a player hits him, is in another zone when he dies and loots later; a killed server; an old backup.
- The same with `CAMP_CHECK_RELIC=lost`: a player loses the connection before he dies, is refused, tries again, and gets it after a game master's word, once.
