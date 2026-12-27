# Factions

Every EverQuest faction through Planes of Power is in the game: 508 factions, 1,620 creature groups and the group of 15,403 creature types, including those in zones that cannot be reached yet. The data comes from [the faction research](../research/factions/README.md), which reads the TAKP emulator tables of November 2026. No 1999 numbers were found, so treat them as later than March 2000.

| Part | File |
| --- | --- |
| Data | `Scripts/Game/Content/Factions.json`, written by `node tools/build-factions.cjs`. Never edit it by hand |
| Lookup and the character's standings | `Scripts/Game/Factions.cs` |
| What standing does in the world | `Scripts/Game/GameplaySession.Factions.cs` |
| Checks | `Scripts/Diagnostics/FactionChecks.cs` |

## Rules

- **Standing** is earned points plus the opinion of the character's race, class and deity, plus worn items such as the Amulet of the Haven. Only earned points are saved, within each faction's limits (mostly −2,000 to 2,000).
- **Reactions**, by standing: Ally 1,100, Warmly 750, Kindly 500, Amiable 100, Indifferent 0, Apprehensive −100, Dubious −500, Threatening −750, Scowls below that.
- **Kills** move every faction of the victim's group, with the classic messages. A kill counts when it would also give the player loot, so a guard's kill changes nothing.
- **Attack on sight.** Those who scowl attack. Threatening ones look once a second at a player beside them and attack one time in four. The chance is the emulator's, the interval is a guess. In Greater Faydark only orcs do this among creatures, and there threatening orcs attack at once.
- **Townspeople** and guards who hate the player attack too, and can then be fought. Merchants never start a fight. Guards and others of level 18 and up attack however high the player's level is.
- **Attacking peaceful townspeople** takes a second press of attack within five seconds. Friends of the victim within their own watch distance join in. They respawn at peace unless their faction now hates the player.
- **Merchants** refuse dubious or worse customers, with EverQuest's own words, and customers they cannot see. Amiable or better counts as 11 more charisma, and apprehensive merchants charge more.
- **Illusions** replace the race. Factions marked `sees` look through shapes that nobody is born with, such as a skeleton. Tree and minor illusion hide the race entirely.
- **Greater Faydark** uses ProjectEQ's creature numbers, so its creatures are matched to TAKP by name in the research crosswalk. Merchant Vaelias, the orc legionnaire and Feyana Lightwing got the group of a neighbor, which is a guess. Stefan and Seana Marsinger have none.

## For quests

`GameplaySession.Factions` has `Add(factionId, amount)`, `Value(factionId)`, `Earned(factionId)`, `ConOf(factionId)` and `Con(npc)`. `FactionCon` runs from 1 (Ally) to 9 (Scowls), as in the quest scripts. Faction numbers are TAKP's.

## In chat

- `/con` starts with the target's reaction.
- `/faction` lists earned standings and `/faction guards of qeynos` looks one up.
- `/faction Guards of Qeynos +500` changes one in debug mode. The name must be complete.

## Known gaps

- Alliance, Benevolence, Collaboration and Cinda's Charismatic Carillon do not raise standing yet.
- Captain Klunga and five other scripted changes of allegiance are not in the game ([list](../research/factions/evidence/t-switches.tsv)).
- Factions that change by script rather than by kill or quest hand-in depend on the quest work.

## Checking

`CAMP_CHECK_FACTION_ONLY=1` with `--self-test` checks the rules, including that no starting character is hated by its own city. A zone code instead of `1` checks merchants, guards, grudges and kills in that zone.
