# Factions

Every EverQuest faction through Planes of Power is in the game: 508 factions, 1,620 creature groups and the group of 15,403 creature types, including those in zones that cannot be reached yet. The data comes from [the faction research](../research/factions/README.md), which reads the TAKP emulator tables of November 2026. No 1999 numbers were found, so treat them as later than March 2000.

| Part | File |
| --- | --- |
| Data | `Scripts/Game/Content/Factions.json`, written by `node tools/build-factions.cjs`. Never edit it by hand |
| Lookup and the character's standings | `Scripts/Game/Factions.cs` |
| What standing does in the world | `Scripts/Game/GameplaySession.Factions.cs` |
| Fights among creatures | `Scripts/Game/GameplaySession.Quarrels.cs` |
| Checks | `Scripts/Diagnostics/FactionChecks.cs` |

## Rules

- **Standing** is earned points plus the opinion of the character's race, class and deity, plus worn items such as the Amulet of the Haven. Only earned points are saved, within each faction's limits (mostly −2,000 to 2,000).
- **Reactions**, by standing: Ally 1,100, Warmly 750, Kindly 500, Amiable 100, Indifferent 0, Apprehensive −100, Dubious −500, Threatening −750, Scowls below that.
- **Kills** move every faction of the victim's group, with the classic messages. A kill counts when it would also give the player loot, so a guard's kill changes nothing.
- **Attack on sight.** Those who scowl attack. Threatening ones look once a second at a player beside them and attack one time in four. The chance is the emulator's, the interval is a guess. In Greater Faydark only orcs do this among creatures, and there threatening orcs attack at once.
- **Bold creatures.** 276 creatures, such as the orcs and gnolls of Highpass, attack however far the player is above their level.
- **Townspeople** and guards who hate the player attack too. Townspeople can then be fought, [guards](guards.md) always, merchants never. Guards and others of level 18 and up attack however high the player's level is.
- **Attacking peaceful townspeople** other than guards takes a second press of attack within five seconds. Friends of the victim within their own watch distance join in. They respawn at peace unless their faction now hates the player.
- **Merchants cannot be attacked** (Paul, 2026-12-29), by blows, arrows, spells, songs or pets, and they join no fight, whatever they think of the player. A server ignores blows against them from any game. The rule is `NpcDef.IsAttackable`. No quest needs a merchant's death, and nothing drops from merchants alone. A caught thief is shouted at, no more.
- **Merchants** refuse dubious or worse customers, with EverQuest's own words, and customers they cannot see. Amiable or better counts as 11 more charisma, and apprehensive merchants charge more.
- **Goods kept back.** 125 merchants hold back some goods from anyone whose own standing is below −100. This only shows when an Alliance spell or a worn item opened the shop, because neither counts here.
- **Alliance** (enchanter 8), **Benevolence** (20), **Collaboration** (51, above the level limit) and **Cinda's Charismatic Carillon** (bard 11) lift the standing with the target's faction by 100, 200, 300 and 10 plus 10 a level, never more than 300. The lift lasts until the spell wins over another faction or the character dies or leaves the zone. The Rod of Insidious Glamour and the Ornate Velium Pendant cast Alliance. The Celestial Scabard casts the guides' version, worth 2,200.
- **Illusions** replace the race. Factions marked `sees` look through shapes that nobody is born with, such as a skeleton. Tree and minor illusion hide the race entirely.
- **Feigning death** makes everyone indifferent, and a charmed creature judges its master amiably.
- **Greater Faydark** uses ProjectEQ's creature numbers, so its creatures are matched to TAKP by name in the research crosswalk. Merchant Vaelias, the orc legionnaire and Feyana Lightwing got the group of a neighbor, which is a guess. Stefan and Seana Marsinger have none.

## Fights among creatures

1,687 creatures attack others whose faction their group hates, such as bandits and lions in the Karanas. They look around about once a second within their own watch distance, by the same level rule as for players. The loser dies with no reward or faction change for the player.

Some limits are choices, not research:

- Fights only start within 150 m of a player, so that zones do not empty themselves unseen. Creatures that a quest script brought fight anywhere, because their battles have to go on.
- A creature gives up 60 m from its post, as guards do.
- Townspeople and guards fight back but are not hurt. Merchants, guild masters and raid bosses take no part.
- Friends within calling distance join a fight between creatures once their friend is hurt. Whoever wins turns to the next one who attacked them.
- Creatures cast at each other as they do at players: damage, damage over time, slows and other weakening spells, drains and heals. Stuns, mesmerizing, charm and fear are kept for players.
- Townspeople that a script brought into a battle can be hurt and killed. Those who live there cannot.
- A creature that other creatures killed is worth nothing, unless players did at least half of the damage. A guard's kill is always worth nothing.

A quest script can also set two characters on each other. That fight is to the death, for townspeople too, and the loser comes back at peace.

Scripts can move a character to another faction group, or to none, until it comes up again. Six do: Captain Klunga, Nitram Anizok, and Imxil Tbrow and Talym Shoontar twice each.

## For quests

`GameplaySession.Factions` has `Add(factionId, amount)`, `Value(factionId)`, `Earned(factionId)`, `ConOf(factionId)` and `Con(npc)`. `FactionCon` runs from 1 (Ally) to 9 (Scowls), as in the quest scripts. Faction numbers are TAKP's.

## In chat

- `/con` starts with the target's reaction.
- A death comes first, then the standings it changed, then the loot. The lines have the chat kind Faction, in green.
- `/faction` lists earned standings and `/faction guards of qeynos` looks one up.
- `/faction Guards of Qeynos +500` changes one in debug mode. The name must be complete.

## The window

**Alt+R**, the Factions button on the character sheet or `/factions` opens it (`UI/FactionWindow.cs`).

- The last changes come first, with their points and age. Those of the latest kill are highlighted. A standing that could not move any further says "at its limit".
- The top names the faction of the target, or of the last one, and what killing it changes. Names that only the data uses, such as "KOS_animal", count as no faction (`FactionTable.IsNamed`).
- Hovering a row shows what the number is made of and who in this zone belongs to the faction.
- The last change of each standing is saved with the character (`FactionChanges`). Changes from before 2026-12-29 have no points and no age.

## Known gaps

- The quest script for Kael's armor raises faction 188, which is Yeti. Kromrif (419) was probably meant. The scripts are unchanged, so the mistake is in the game.
- Of 125 merchants that keep goods back, 113 are in the merchant data.

## Research the game does not use

- The Quarm and IdleQuest tables describe two other servers and are there for comparison.
- 1,610 of the 2,118 faction records have no creature, quest or item that touches them.
- Everything for zones that cannot be entered yet is loaded, and works once the zone opens.

## Checking

`CAMP_CHECK_FACTION_ONLY=1` with `--self-test` checks the rules, including that no starting character is hated by its own city. A zone code instead of `1` checks merchants, guards, grudges and kills in that zone. `feerrott` checks the lines after a kill, and `window` the window (`CAMP_CHECK_ONLINE_ONLY=factions` on a server).
