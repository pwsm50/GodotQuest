# Roadmap: EverQuest compared with this game

What EverQuest had, what this game has, and what is left to build. Written 2026-12-27 for Paul and for any assistant picking up work. The order of work and the sizes are Claude's proposals. Paul has not approved them.

**How it was judged.** By reading the code and data on `main` at `1fea62f`, not only the docs. The game was not played for it. What EverQuest did comes from the pages under [Sources](#sources) where a link is given, and otherwise from general knowledge of the game, so check a number before you build on it. Project 1999 is itself a recreation of the 1999 to 2001 game.

**How this fits with the other lists.** [TODO.md](../TODO.md) holds the working rules and the small leftovers of finished work. The [reference docs](reference/) hold the details of each system. This page is the wide view and links to both.

## Reading the tables

- **State:** *missing* (nothing there), *partial* (some of it works), *stand-in* (something simpler or invented takes its place). *In progress* means another thread has it now.
- **Size:** *S* is one focused change, *M* is one system, *L* is several systems or a lot of data, *XL* is a project of its own.
- **Era:** *Now* belongs to March 2000. *Later* came with or after Kunark. *Online* only matters once other people can play.

## Where the game stands

| Area | Works today | Biggest gap |
| --- | --- | --- |
| Zones and creatures | 74 launch zones with models, spawns, timers, routes and factions | No pathfinding; little of it seen on screen yet |
| Mob combat | Classes, spells, fleeing, calling friends, 22 raid bosses | Bards have no songs, nobody gates away |
| Player combat | Melee, spells, stacking, resists, fizzles, resting | No defensive skills, melee abilities do not grow, no ranged attacks |
| Classes | 14 classes, 962 class spells to level 50 | Pets have no body or orders; several class skills do nothing |
| Death | You revive | No corpse, no experience loss, no resurrection, no bind point |
| Items | About 26,900 items, loot, merchants, effects, bags | No bank, no weight, few item rules enforced |
| Quests and factions | 5,548 quest scripts and 508 factions through Planes of Power | Quests that need tradeskills cannot be finished |
| Tradeskills | Recipe data is in the repo | No way to craft, forage or fish |
| World feel | Water, fire, smoke, doors, lifts | No music, ambience, night, weather or dark dungeons |
| Other people | Test players fill groups and raids | Everything online, including server selection |

## Not gaps: Paul's choices

Do not "fix" these.

- Mobs stand inside each other, and only raid bosses leash.
- Player armor absorbs more than it did in classic.
- Removed classic items such as the Manastone keep dropping.
- Auto-sell pays half.
- Hills and stairs do not slow you.
- Guard kills give no experience or loot.
- Items, quests, factions, doors and zone lines go up to Planes of Power. Creatures, loot, classes and raids stay at March 2000.

## 1. Combat and leveling

| Gap | State | Size | Era | Depends on |
| --- | --- | --- | --- | --- |
| **Experience per kill.** `CombatEngine.DefaultXpReward` gives 5 x level² + 10 x level. The Project 1999 formula is level² x a zone modifier of about 75 to 100. See [the table below](#experience-speed). | stand-in | S | Now | Paul's decision |
| **Zone experience modifiers, less for easy kills, group bonus.** All zones pay alike, light blue and green kills pay by the full formula, and a group only divides the total. | missing | S | Now | Experience decision |
| **Dodge, parry, block and riposte for the player.** The skills are defined, but `MobAttacksPlayer` only rolls to hit. Mobs do avoid the player's attacks. | missing | M | Now | None |
| **Melee abilities that grow.** Kick, Bash, Backstab and the monk strikes do the same flat damage at level 1 and 50. Backstab ignores weapon and position. | stand-in | M | Now | None |
| **Harm Touch, Lay on Hands and Mend.** Flat 30 damage, 50 healing (self only) and 25 healing. Project 1999 lists Harm Touch at 701 damage at level 50 with a 72 minute wait; here it is 5 minutes. | stand-in | S | Now | None |
| **Slam, Dragon Punch, Intimidation.** | missing | S | Now | Melee abilities |
| **Invented abilities.** "Defensive Stance" and "Poison Blade" are not from EverQuest. | stand-in | S | Now | Paul's choice to keep or drop |
| **Bows, throwing and ammunition.** | missing | M | Now | Arrow damage in the loot importer |
| **Skills start at their cap.** `EnsureInitialSkills` fills missing skills to the level's maximum, so skill-ups hardly matter. | stand-in | S | Now | Skill training |
| **Training with guild masters** using practice points. | missing | M | Now | Skill start values |
| **Skill caps per class.** Simplified. Feign Death, for example, has a cap for bards. | partial | M | Now | A caps source |
| **Consider.** It shows the exact level and hit points, where EverQuest only gave a colour and a sentence. Light blue came in November 2001. | stand-in | S | Now | Paul's taste |
| **Attack stamina.** The endurance bar exists, but swinging does not tire you. | partial | S | Now | Food and drink |
| **Disciplines.** | missing | M | Later | Levels above 50 |

### Experience speed

Kills of your own level needed per level, Human Cleric, alone, with an outdoor modifier of 75. Calculated, not measured in play.

| Level | This game | Project 1999 formula |
| --- | ---: | ---: |
| 1 | 67 | 13 |
| 5 | 349 | 33 |
| 10 | 452 | 36 |
| 20 | 519 | 38 |
| 30 | 1,107 | 79 |
| 40 | 1,431 | 100 |
| 49 | 791 | 55 |

Leveling here is roughly 5 to 15 times slower. Nothing in the docs says that this is intended.

## 2. Classes, spells and pets

| Gap | State | Size | Era | Depends on |
| --- | --- | --- | --- | --- |
| **The player's pet.** It has no body in the world and no position. It fights by itself and appears only as text. Mob pets already have bodies. | stand-in | L | Now | None |
| **Pet orders.** Attack, back off, follow, guard, sit, get lost, report health, and handing pets weapons. The engine has attack and follow, but nothing in the interface calls them. | missing | M | Now | Pet body |
| **Charm.** A charmed creature stands still instead of fighting for you. | stand-in | M | Now | Pet body and orders |
| **Sneak and Hide.** They give a buff with no effect on creatures. | stand-in | M | Now | None |
| **Track, Pick Pocket, Disarm, Evade.** The buttons exist and do nothing. Druids and bards have no Track. | missing | M | Now | A tracking window |
| **Feign Death.** It never fails and ends by itself after 12 seconds. | stand-in | S | Now | None |
| **Bind Wound, Sense Heading, Safe Fall, Begging, Sense and Disarm Traps, Make Poison, Alcohol Tolerance, Swimming.** Named as skills only. | missing | M | Now | Falling, traps, tradeskills, air |
| **Spell gems and memorizing.** Any learned spell can be cast from a hotbar. EverQuest allowed eight memorized spells. | stand-in | M | Now | Paul's decision |
| **Learning spells from scrolls.** Levels 1 to 20 are learned for free, and scrolls cannot be scribed. | stand-in | M | Now | Spell gem decision |
| **Reagents.** Spells do not use up their components. | missing | S | Now | Reagents on merchants |
| **Spell ranges.** Every spell reaches 40 m. | stand-in | S | Now | None |
| **Early spells.** Hand-written spells up to level 20 do not have EverQuest's numbers. See [class spells](reference/class-spells.md). | stand-in | M | Now | None |
| **20 spells left out.** Resurrection, Bind Affinity, corpse spells and the like. | missing | M | Now | Death and corpses |
| **Spells without an effect.** See invisible, enduring breath, night vision and magic absorption. | missing | M | Now | Air, darkness |
| **Buff limit.** Any number can be active. EverQuest allowed 15. | missing | S | Now | Paul's taste |
| **Specialization** of casting skills. | missing | S | Now | Skill training |
| **Group travel spells** take only the caster. | partial | S | Now | Test players that zone |

## 3. Movement, death and survival

| Gap | State | Size | Era | Depends on |
| --- | --- | --- | --- | --- |
| **Corpses.** Nothing stays behind when you die. In classic your items stayed on the corpse. | missing | L | Now | Paul's decision |
| **Experience loss and losing a level.** | missing | S | Now | Corpses, experience speed |
| **Bind point on death.** You revive at the start point of the zone you are in, although the message says guild hall. Only quest scripts can change where Gate leads. | stand-in | S | Now | Bind Affinity |
| **Resurrection, summoning, finding, dragging and consent for corpses.** | missing | M | Now | Corpses |
| **Falling damage.** It also weakens the Plane of Sky's Gravity Flux. | missing | S | Now | None |
| **Air and drowning.** | missing | S | Now | None |
| **Lava damage.** A thread is working on lava now. | in progress | S | Now | None |
| **Food, drink and alcohol.** They exist as items without use. | missing | M | Now | None |
| **Weight.** Items and coins weigh nothing, so strength and weight-reducing bags matter less. | missing | M | Now | None |
| **Camping out.** `/camp` is instant. EverQuest made you sit for 30 seconds. | stand-in | S | Now | None |
| **First-person view.** EverQuest's default view. The camera stops 3.2 m behind you. | missing | M | Now | None |
| **Autorun and `/follow`.** | missing | S | Now | None |

## 4. Creatures and zones

| Gap | State | Size | Era | Depends on |
| --- | --- | --- | --- | --- |
| **Pathfinding.** Creatures steer around things, follow your trail and in the end walk through obstacles. | stand-in | L | Now | Navigation data per zone |
| **Bard creatures have no songs.** | missing | S | Now | A song list |
| **Creatures that gate, turn invisible or use illusions.** | missing | M | Now | None |
| **Boats that sail.** A click moves you to the next pier. See [zone lines](reference/zone-lines.md#where-the-game-differs). | stand-in | L | Now | Riding a moving object across zones |
| **Traps.** They do no harm. | missing | S | Now | None |
| **Creatures on lifts.** | missing | M | Now | Pathfinding |
| **Ground items** all look like a small bag. | stand-in | S | Now | None |
| **Eleven zone line volumes** lead nowhere. | partial | S | Now | A source |
| **Townspeople** do not wear robes or hold weapons from the item data. | partial | S | Now | None |
| **First look on screen** at the zones, raids, mob abilities and quests. They were checked mostly without a display. | partial | L | Now | Paul's PC |

## 5. Items, money and tradeskills

| Gap | State | Size | Era | Depends on |
| --- | --- | --- | --- | --- |
| **Bank.** There is no banker service and no storage beyond what you carry. | missing | M | Now | None |
| **Item rules.** Lore, No Rent, race and deity limits are not enforced. | missing | S | Now | None |
| **Tradeskill combines.** Baking, brewing, smithing, tailoring, pottery, fletching, jewelry, tinkering, alchemy and poison. The repo already has about 7,400 recipes and 277 world objects such as forges, in `docs/research/items/evidence/` (`t-recipes.tsv`, `t-object.tsv`). They include later eras. | missing | L | Now | Skill training |
| **Foraging and fishing.** Data for both is in the same folder. | missing | M | Now | Tradeskill skill-ups |
| **Merchants that keep what you sell** and run out of limited goods. | missing | S | Now | None |
| **Books and notes** cannot be read. | missing | S | Now | The texts |
| **Items on hotbars, and 128 items whose spell is missing.** See [item catalog](reference/item-catalog.md#known-gaps). | partial | M | Now | Matching spells |

## 6. Quests, epics and raids

| Gap | State | Size | Era | Depends on |
| --- | --- | --- | --- | --- |
| **Quests that need crafted, foraged or fished items.** | missing | S | Now | Tradeskills |
| **Scripted battles.** Nobody joins, so larger events may stall. See [quests](reference/quests.md#known-gaps). | partial | M | Now | None |
| **Scripts that change a creature's race or looks, and emotes from the database.** | missing | S | Now | None |
| **Raids playable by one person.** Test players fill a raid. How well they beat each of the 22 bosses is not known. | partial | M | Now | On-screen tests |
| **Epic weapons.** The scripts are in. The quests date from 19 September 2000 and need Kunark zones. | partial | L | Later | Kunark, tradeskills |

## 7. World feel, sound and interface

| Gap | State | Size | Era | Depends on |
| --- | --- | --- | --- | --- |
| **Music.** The extractor already copies the music files. | missing | M | Now | None |
| **Zone ambience.** Wind, birds, caves, crowds. | missing | M | Now | None |
| **Spell, song, footstep, level-up and button sounds.** | missing | M | Now | None |
| **Day and night you can see.** The clock runs and changes some spawns, but every zone has the same fixed daylight. | missing | M | Now | None |
| **Sky, fog and light per zone.** Dungeons are as bright as fields. | stand-in | L | Now | Zone light data |
| **Light sources and night vision.** They only matter once it can be dark. | missing | M | Now | Night and dungeon light |
| **Rain and snow.** | missing | M | Now | Sky per zone |
| **Key rebinding.** | missing | M | Now | None |
| **Deleting a character** from character select. | missing | S | Now | None |
| **Everyday commands.** `/pet`, `/follow`, `/split`, `/inspect`, `/played`, `/surname`, `/yell` and social emotes such as `/wave`. | missing | M | Now | Pets for `/pet` |
| **18 skill icons and five failing self-checks.** See [TODO.md](../TODO.md). | partial | S | Now | Paul picks icons |

## 8. Online play

The game is single player and has no network code. Everything here depends on the first row.

| Gap | State | Size | Depends on |
| --- | --- | --- | --- |
| **Client and server split.** Combat, spawns, loot, quests and saves have to run on a server that clients cannot cheat. This changes most of the code. | missing | XL | Paul's decision |
| **Accounts and login.** | missing | L | Server |
| **Server selection.** The list, status and population of servers, then the characters on each. A list for show, with one local save folder per "server", is an *S* and needs no network. | missing | S or M | Login, for the real one |
| **Other players in the world.** Movement, looks, animation and zone hand-off. | missing | XL | Server |
| **Groups and raids with real people.** The windows and rules exist for test players. | stand-in | M | Other players |
| **Chat between people.** Tells, zone, guild, `/who`, friends, ignore, away and looking for group. | stand-in | M | Other players |
| **Trading between players.** | missing | M | Other players |
| **Guilds.** `/gu` is local chat only. | missing | M | Accounts |
| **Languages.** Everyone understands everything. | missing | S | Chat |
| **Duels and player killing** through the Priest of Discord. | missing | M | Other players |
| **Game master tools, bans and logs.** | missing | M | Server |

## 9. Later expansions

Their zones, zone lines, doors, items, quest scripts and factions are largely in. `ZoneExits.OpenExpansion` keeps the way closed. Each expansion still needs spawns, routes, loot, mob classes and raid bosses, which is about what the launch zones needed.

| Expansion | Zones | Also needs | Size |
| --- | ---: | --- | --- |
| Kunark | 27 | Iksar, levels 51 to 60 with their spells, disciplines, epics, its boats | XL |
| Velious | 21 | Its armor quests and faction raids, its boats | XL |
| Luclin | 29 | Vah Shir, Beastlord, Alternate Advancement, mounts, the Bazaar, new player models | XL |
| Planes of Power | 24 | Levels 61 to 65, planar progression flags, large scripted raids | XL |

The zone counts are from `ZoneLines.json`.

## Decisions for Paul

1. **Experience speed.** Keep today's slow leveling, use the classic formula, or something between.
2. **Death.** Full classic (items stay on the corpse, experience lost), or a softer version.
3. **Spells.** Eight memorized gems and scribing scrolls as in classic, or free casting from hotbars as now.
4. **Online play.** Whether v1 is single player. The order below assumes that it is. If online play is certain, the client and server split should come much earlier, because every system built before it has to be reworked.

## Proposed order to v1

This is Claude's proposal. Each step can be played when it is done.

1. **Make classes work.** Experience speed, defensive skills, growing melee abilities, pets with bodies and orders, charm, the class skills that do nothing.
2. **Make death matter.** Bind point, corpses, experience loss, resurrection, falling and drowning.
3. **Finish the combat basics.** Ranged attacks, real numbers for early spells, missing spells, reagents, ranges, skill training.
4. **Make the world feel right.** Music, ambience, spell sounds, night, zone light and fog, weather.
5. **Build the economy.** Bank, item rules, weight, food, tradeskills, foraging, fishing. This also unlocks the blocked quests.
6. **Improve creatures and travel.** Pathfinding, traps, creature spells, sailing boats.
7. **Finish and test.** Key rebinding, character deletion, everyday commands, then play every zone, raid and a sample of quests and fix what breaks. Release v1.

**After v1:** either Kunark or online play with server selection. Both are very large, so do one at a time.

Several steps can run side by side. Sound and light touch little of the combat code, and the bank and tradeskills touch little of either.

## Sources

- Experience: [Project 1999 wiki, Experience](https://wiki.project1999.com/Experience)
- Death and corpses: [Corpse](https://wiki.project1999.com/Corpse)
- Harm Touch: [Harm Touch](https://wiki.project1999.com/Harm_Touch)
- Backstab, weight, day length, sneaking: [Game Mechanics](https://wiki.project1999.com/Game_Mechanics)
- Skill list: [Skills](https://wiki.project1999.com/Skills). The per-class pages could not be read, so confirm the level at which each class gets a skill.
- Dates of epics and light blue: [EQLive timeline](https://wiki.project1999.com/Players:EQLive_Timeline)
- Commands and epics in 2000: [Allakhazam patch notes, July to December 2000](https://everquest.allakhazam.com/history/patches-2000-2.html). `/camp` as a typed command appears there only in September 2000.
- The start date of disciplines was not found. They are listed as later on general knowledge.
