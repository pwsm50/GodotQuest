# Roadmap: EverQuest compared with this game

What EverQuest had, what this game has, and what is left to build. Written 2026-12-27 for Paul and for any assistant picking up work, last compared with `main` at `5bc1309` on the evening of the same day (Eastern). The goal is everything up to and including Planes of Power. [Paul's decisions](#pauls-decisions) are recorded below. The sizes and the detailed order of work are Claude's proposals.

**How it was judged.** By reading the code, data and docs on `main`. The game was not played for it. What EverQuest did comes from the pages under [Sources](#sources) where a link is given, and otherwise from general knowledge of the game, so check a number before you build on it. Project 1999 is itself a recreation of the 1999 to 2001 game.

**How this fits with the other lists.** [TODO.md](../TODO.md) holds the working rules and the small leftovers of finished work. The [reference docs](reference/) hold the details of each system. This page is the wide view and links to both.

## Reading the tables

- **State:** *missing* (nothing there), *partial* (some of it works), *stand-in* (something simpler or invented takes its place). *In progress* means another thread has it now.
- **Size:** *S* is one focused change, *M* is one system, *L* is several systems or a lot of data, *XL* is a project of its own.
- **From:** the expansion it came with in EverQuest. The host [opens expansions](reference/expansions.md) one by one.

## Where the game stands

| Area | Works today | Biggest gap |
| --- | --- | --- |
| Zones and creatures | 174 of 176 zones can be reached, 97 later zones have about 25,500 places to spawn | No pathfinding; little of it seen on screen yet |
| Mob combat | Classes, spells, fleeing, calling friends, raid bosses of every expansion | About 95 later bosses fight without their special parts; bards have no songs |
| Player combat | Melee, spells, stacking, resists, fizzles, resting | No defensive skills, melee abilities do not grow, no ranged attacks |
| Classes | 14 playable races, 15 classes, 2,148 class spells to level 65 | Pets have no body or orders; several class skills do nothing; no alternate advancement |
| Death | Items stay on a corpse, experience debt, bind points, resurrection, consent | No falling damage or drowning |
| Items | About 26,900 items, loot, merchants, effects, bags | No bank, no weight, few item rules enforced |
| Quests and factions | 5,548 quest scripts and 508 factions through Planes of Power | Nobody has played the scripted battles; no planar flags |
| Tradeskills | Crafting window, stations, kits, foraging and fishing | Not played on screen |
| World feel | Day and night, weather, zone moods, water, lava, fire, zone music | No ambience; torches do not light the dark |
| Other people | Shared creatures, doors, quests, loot, groups, one raid, trading, resurrection | Other players' gear and pets do not show; not tried on two computers |

## Not gaps: Paul's choices

Do not "fix" these.

- Mobs stand inside each other, and only raid bosses leash.
- Player armor absorbs more than it did in classic.
- Removed classic items such as the Manastone keep dropping.
- Auto-sell pays half.
- Hills and stairs do not slow you.
- Guard kills give no experience or loot.
- Any learned spell can go on a hotbar. There are no spell gems and no limit on memorized spells.
- Death costs experience debt instead of experience, so nobody loses a level.
- Everything goes up to Planes of Power. The classic zones keep their creatures and loot when a later expansion opens.

## 1. Combat and leveling

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Dodge, parry, block and riposte for the player.** The skills are defined, but `MobAttacksPlayer` only rolls to hit. Mobs do avoid the player's attacks. | missing | M | Classic | None |
| **Melee abilities that grow.** Kick, Bash, Backstab and the monk strikes do the same flat damage at level 1 and 50. Backstab ignores weapon and position. | stand-in | M | Classic | None |
| **Harm Touch, Lay on Hands and Mend.** Flat 30 damage, 50 healing (self only) and 25 healing. Project 1999 lists Harm Touch at 701 damage at level 50 with a 72 minute wait; here it is 5 minutes. | stand-in | S | Classic | None |
| **Slam, Dragon Punch, Intimidation.** | missing | S | Classic | Melee abilities |
| **Invented abilities.** "Defensive Stance" and "Poison Blade" are not from EverQuest. | stand-in | S | Classic | Paul's choice to keep or drop |
| **Bows, throwing and ammunition.** | missing | M | Classic | Arrow damage in the loot importer |
| **Skills start at their cap.** `EnsureInitialSkills` fills missing skills to the level's maximum, so skill-ups hardly matter. | stand-in | S | Classic | Skill training |
| **Training with guild masters** using practice points. | missing | M | Classic | Skill start values |
| **Consider.** It shows the exact level and hit points, where EverQuest only gave a colour and a sentence. Light blue came in November 2001. | stand-in | S | Classic | Paul's taste |
| **Attack stamina.** The endurance bar exists, but swinging does not tire you. | partial | S | Classic | Food and drink |
| **Disciplines.** Levels 51 to 65 are playable without them. | missing | M | Kunark | None |
| **Alternate advancement.** Points, the window and the abilities of all classes. | missing | XL | Luclin | None |
| **City guards you can attack**, with stats, loot, experience and faction hits of their own. | in progress | M | Classic | None |

## 2. Classes, spells and pets

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **The player's pet.** It has no body in the world and no position. It fights by itself and appears only as text. Mob pets already have bodies. | stand-in | L | Classic | None |
| **Pet orders.** Attack, back off, follow, guard, sit, get lost, report health, and handing pets weapons. The engine has attack and follow, but nothing in the interface calls them. | missing | M | Classic | Pet body |
| **Charm.** A charmed creature stands still instead of fighting for you. | stand-in | M | Classic | Pet body and orders |
| **Sneak and Hide.** They give a buff with no effect on creatures. | stand-in | M | Classic | None |
| **Pick Pocket, Disarm, Evade.** The buttons exist and do nothing. [Tracking](reference/tracking.md) works. | missing | M | Classic | None |
| **Feign Death.** It never fails and ends by itself after 12 seconds. | stand-in | S | Classic | None |
| **Bind Wound, Sense Heading, Safe Fall, Begging, Sense and Disarm Traps, Make Poison, Alcohol Tolerance, Swimming.** Named as skills only. | missing | M | Classic | Falling, traps, tradeskills, air |
| **Learning spells from scrolls.** Levels 1 to 20 are learned for free, and scrolls cannot be scribed. | stand-in | M | Classic | None |
| **Reagents.** Spells do not use up their components. | missing | S | Classic | Reagents on merchants |
| **Spell ranges.** Every spell reaches 40 m. | stand-in | S | Classic | None |
| **Early spells.** Hand-written spells up to level 20 do not have EverQuest's numbers. See [class spells](reference/class-spells.md). | stand-in | M | Classic | None |
| **16 early spells left out.** Bind Sight, Summon Corpse, Shrink and the like. See [class spells](reference/class-spells.md#not-in-the-game). | missing | M | Classic | None |
| **Later spells left out.** Call of the Hero, Divine Intervention, Banishment, cures for curses, changes of anger, focus effects and others. Familiars give their effects without the creature. | missing | M | Kunark on | None |
| **Spells without an effect.** See invisible, enduring breath, night vision and magic absorption. | missing | M | Classic | Air, darkness |
| **Buff limit.** Any number can be active. EverQuest allowed 15. | missing | S | Classic | Paul's taste |
| **Specialization** of casting skills. | missing | S | Classic | Skill training |
| **Group travel spells** take real players along, but not test players. | partial | S | Classic | None |

## 3. Movement, death and survival

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Summon Corpse, resurrection sickness.** See [experience and death](reference/experience-and-death.md). | missing | S | Classic | None |
| **Falling damage.** It also weakens the Plane of Sky's Gravity Flux. | missing | S | Classic | None |
| **Air and drowning.** | missing | S | Classic | None |
| **Food, drink and alcohol.** They exist as items without use. | missing | M | Classic | None |
| **Weight.** Items and coins weigh nothing, so strength and weight-reducing bags matter less. | missing | M | Classic | None |
| **Camping out.** `/camp` is instant. EverQuest made you sit for 30 seconds. | stand-in | S | Classic | None |
| **First-person view.** EverQuest's default view. The camera stops 3.2 m behind you. | missing | M | Classic | None |
| **Autorun and `/follow`.** | missing | S | Classic | None |

## 4. Creatures and zones

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Pathfinding.** Creatures steer around things, follow your trail and in the end walk through obstacles. | stand-in | L | Classic | Navigation data per zone |
| **Bard creatures have no songs.** | missing | S | Classic | A song list |
| **Creatures that gate, turn invisible or use illusions.** Gating came with Kunark. | missing | M | Classic, Kunark | None |
| **Boats that sail.** A click moves you to the next pier. See [zone lines](reference/zone-lines.md#where-the-game-differs). | stand-in | L | Classic | Riding a moving object across zones |
| **Traps.** They do no harm. | missing | S | Classic | None |
| **Creatures on lifts.** | missing | M | Classic | Pathfinding |
| **Ground items** all look like a small bag. | stand-in | S | Classic | None |
| **Eleven zone line volumes** lead nowhere. | partial | S | Classic | A source |
| **Townspeople** do not wear robes or hold weapons from the item data. | partial | S | Classic | None |
| **First look on screen** at the zones, raids, mob abilities and quests. They were checked mostly without a display. | partial | L | Classic | Paul's PC |

## 5. Items, money and tradeskills

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Bank.** There is no banker service and no storage beyond what you carry. | missing | M | Classic | None |
| **Item rules.** Lore, No Rent, race and deity limits are not enforced. | missing | S | Classic | None |
| **Merchants that keep what you sell** and run out of limited goods. | missing | S | Classic | None |
| **Books and notes** cannot be read. | missing | S | Classic | The texts |
| **Bane damage and focus effects** of range, reagents and resistance do nothing. | missing | S | Velious on | None |
| **Items on hotbars, and 128 items whose spell is missing.** See [item catalog](reference/item-catalog.md#known-gaps). | partial | M | Classic | Matching spells |

## 6. Quests, epics and raids

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Quests that need crafted, foraged or fished items.** Crafting works now. Check again which turn-ins are still blocked. | partial | S | Classic | None |
| **Scripted battles.** Nobody joins, so larger events may stall. See [quests](reference/quests.md#known-gaps). | partial | M | Classic | None |
| **Scripts that change a creature's race or looks, and emotes from the database.** | missing | S | Classic | None |
| **Raids playable by one person.** Test players fill a raid, but not on a server. How well they beat each boss is not known. | partial | M | Classic | On-screen tests |
| **Epic weapons.** The scripts and the zones are in. Nobody has done one from start to end. | partial | M | Kunark | On-screen tests |
| **Boss fights of the later zones.** About 95 raid bosses have their level, health, hits and spells but no special parts. See [the list](reference/later-zones.md#everywhere). | partial | XL | Kunark on | Sources for each fight |
| **Planar progression.** Every plane is open to everyone. The flags are missing. | missing | L | Planes of Power | Boss fights |
| **Plane of Time and the wars of Velious** come only from scripts that nobody has tested. | partial | M | Velious on | On-screen tests |

## 7. World feel, sound and interface

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Zone ambience.** Wind, birds, caves, crowds. | missing | M | Classic | None |
| **Button sounds.** | missing | M | Classic | None |
| **Light sources and night vision.** Nights and dungeons are dark now, but torches light nothing and all races see alike. | missing | M | Classic | None |
| **Key rebinding.** | missing | M | Classic | None |
| **Deleting a character** from character select. | missing | S | Classic | None |
| **Everyday commands.** `/pet`, `/follow`, `/split`, `/inspect`, `/played`, `/surname`, `/yell` and social emotes such as `/wave`. | missing | M | Classic | Pets for `/pet` |
| **18 skill icons.** See [TODO.md](../TODO.md). | partial | S | Classic | Paul picks icons |

## 8. Online play

Plan and the rules for new code: [online-play.md](online-play.md).

Done: the headless server, accounts, the server list, shared creatures, doors, corpses, quests, things on the ground, time and weather, groups, one raid, trading, resurrection, consent, tells and `/who`, backups, and one setup file for the game and the server.

| Gap | State | Size | Depends on |
| --- | --- | --- | --- |
| **A first evening on two computers.** The setup file and the hosting script were tried on one PC. Joining from another computer, the router, the firewall rule and starting with Windows were not. | in progress | S | Paul's laptop |
| **How others look.** Armor beyond the basic look and held weapons do not show. | partial | M | None |
| **Other players' pets.** Only their owner sees them fight. | missing | M | Pet body |
| **Test players on a server.** They only work in the private world. | missing | L | None |
| **More than one raid at a time.** | missing | S | None |
| **Guilds.** `/gu` is local chat only. | missing | M | None |
| **Friends, ignore, away, looking for group and zone chat.** | missing | S | None |
| **Duels and player killing** through the Priest of Discord. | missing | M | None |
| **Languages.** Everyone understands everything. | missing | S | None |
| **Server list with status**, reconnecting after a drop, ban. | missing | S | None |

## 9. Later expansions

Zones, travel, races, levels, spells, recipes, merchants, creatures, loot and quests of all four are in, and the host [opens them](reference/expansions.md). What is left beyond the tables above:

| Expansion | Still missing | Size |
| --- | --- | --- |
| Kunark | 15 boats of the later zones. Veksar has no creatures in any source | S |
| Luclin | Mounts, player traders in the Bazaar, the beastlord creatures' own abilities, armor on the Vah Shir | L |
| Planes of Power | The Plane of War never opened and has no creatures | S |

## Paul's decisions

Made on 2026-12-27.

1. **Experience speed** matches Project 1999.
2. **Death** leaves your items on the corpse. Instead of losing experience, the next 10% of a level is earned at half the rate.
3. **Spells** have no gem limit. Any learned spell can go on a hotbar.
4. **Online play** is part of v1. Its main parts are built.
5. **World mood**, with day and night, weather and zones with a sky of their own, is built.
6. **Scope** is everything up to and including Planes of Power, opened by the host expansion by expansion.

## Order to v1

Claude's proposal. Paul has not ranked it. Each step can be played when it is done.

1. **Finish what is running.** City guards, and a first evening on two computers.
2. **Make classes work.** Pets with bodies and orders, charm, defensive skills, growing melee abilities, the class skills that do nothing.
3. **Finish the combat basics.** Ranged attacks, disciplines, real numbers for early spells, missing spells, reagents, ranges, skill training, falling and drowning.
4. **Build the economy.** Bank, item rules, weight, food, light.
5. **Improve creatures and travel.** Pathfinding, traps, creature spells, sailing boats.
6. **Play together.** Gear and pets of others, guilds, test players on a server.
7. **The late game.** Alternate advancement, boss fights, planar flags, mounts, the Bazaar.
8. **Finish and test.** Ambience, key rebinding, character deletion, everyday commands, then play zones, raids and quests and fix what breaks.

**Rule for all steps:** follow the rules for new code in [online-play.md](online-play.md), so that a server can run it without a screen.

## Sources

- Experience: [Project 1999 wiki, Experience](https://wiki.project1999.com/Experience)
- Death and corpses: [Corpse](https://wiki.project1999.com/Corpse)
- Harm Touch: [Harm Touch](https://wiki.project1999.com/Harm_Touch)
- Backstab, weight, day length, sneaking: [Game Mechanics](https://wiki.project1999.com/Game_Mechanics)
- Skill list: [Skills](https://wiki.project1999.com/Skills). The per-class pages could not be read, so confirm the level at which each class gets a skill.
- Dates of epics and light blue: [EQLive timeline](https://wiki.project1999.com/Players:EQLive_Timeline)
- Commands and epics in 2000: [Allakhazam patch notes, July to December 2000](https://everquest.allakhazam.com/history/patches-2000-2.html). `/camp` as a typed command appears there only in September 2000.
- The start date of disciplines was not found. They are listed under Kunark on general knowledge.
