# Roadmap: EverQuest compared with this game

What EverQuest had, what this game has, and what is left to build. Written 2026-12-27 for Paul and for any assistant picking up work, last compared with `main` at `fbc5c09c` that night, 9 PM Eastern. The goal is everything up to and including Planes of Power. [Paul's decisions](#pauls-decisions) are recorded below. The sizes and the detailed order of work are Claude's proposals.

**How it was judged.** By reading the code, data and docs on `main`. The game was not played for it. What EverQuest did comes from the pages under [Sources](#sources) where a link is given, and otherwise from general knowledge of the game, so check a number before you build on it. Project 1999 is itself a recreation of the 1999 to 2001 game.

**How this fits with the other lists.** [TODO.md](../TODO.md) holds the working rules and the small leftovers of finished work. The [reference docs](reference/) hold the details of each system. This page is the wide view and links to both.

## Reading the tables

- **State:** *missing* (nothing there), *partial* (some of it works), *stand-in* (something simpler or invented takes its place). *In progress* means another thread has it now.
- **Size:** *S* is one focused change, *M* is one system, *L* is several systems or a lot of data, *XL* is a project of its own.
- **From:** the expansion it came with in EverQuest. The host [opens expansions](reference/expansions.md) one by one.

## Where the game stands

| Area | Works today | Biggest gap |
| --- | --- | --- |
| Zones and creatures | 174 of 176 zones can be reached, 97 later zones have about 25,500 places to spawn | Little of it seen on screen yet. Pathfinding is being tested |
| Mob combat | Classes, spells, fleeing, calling friends, raid bosses of every expansion | Bards have no songs |
| Player combat | Melee, spells, stacking, resists, fizzles, resting | Skills start at their cap, no training. [Melee rules](reference/melee.md) |
| Classes | 14 playable races, 15 classes, over 2,100 class spells to level 65 | Pets get bodies and orders now. [Class skills](reference/class-skills.md) and [alternate advancement](reference/alternate-advancement.md) work |
| Death | Items stay on a corpse, experience debt, bind points, resurrection, consent, falls and drowning | Little |
| Items | About 26,900 items, loot, merchants, effects, bags | Few item rules enforced |
| Quests and factions | 5,548 quest scripts and 508 factions through Planes of Power | Nobody has played the scripted battles |
| Tradeskills | Crafting window, stations, kits, foraging and fishing | Not played on screen |
| Other people | Shared creatures, doors, quests, loot, groups, one raid, guilds, duels, trading, resurrection, gear and pets of others | Not tried on two computers |
| World feel | Day and night, weather, zone moods, water, lava, fires that light the dark, zone music and ambience | All races see alike in the dark |

## Not gaps: Paul's choices

Do not "fix" these.

- Mobs stand inside each other, and only raid bosses leash.
- Player armor absorbs more than it did in classic.
- Removed classic items such as the Manastone keep dropping.
- Auto-sell pays half.
- Hills and stairs do not slow you.
- What a guard kills gives no experience or loot. Killing a [guard](reference/guards.md) yourself does.
- Any learned spell can go on a hotbar. There are no spell gems and no limit on memorized spells.
- Death costs experience debt instead of experience, so nobody loses a level.
- Everything goes up to Planes of Power. The classic zones keep their creatures and loot when a later expansion opens.

## 1. Combat and leveling

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Invented abilities.** "Defensive Stance" and "Poison Blade" are not from EverQuest. | stand-in | S | Classic | Paul's choice to keep or drop |
| **Skills start at their cap.** `EnsureInitialSkills` fills missing skills to the level's maximum, so skill-ups hardly matter. | stand-in | S | Classic | Skill training |
| **Training with guild masters** using practice points. | missing | M | Classic | Skill start values |
| **Consider.** It shows the exact level and hit points, where EverQuest only gave a colour and a sentence. Light blue came in November 2001. | stand-in | S | Classic | Paul's taste |
| **Attack stamina.** The endurance bar exists, but swinging does not tire you. | partial | S | Classic | Food and drink |
| **Alternate advancement.** The abilities for pets and charms are left. | in progress | S | Luclin | Pets |
| **Creatures do not heal by themselves** after a fight. | missing | S | Classic | None |

## 2. Classes, spells and pets

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **The player's pet.** It has no body in the world and no position. It fights by itself and appears only as text. Mob pets already have bodies. | in progress | L | Classic | None |
| **Pet orders.** Attack, back off, follow, guard, sit, get lost, report health, and handing pets weapons. The engine has attack and follow, but nothing in the interface calls them. | in progress | M | Classic | Pet body |
| **Charm.** A charmed creature stands still instead of fighting for you. | in progress | M | Classic | Pet body and orders |
| **Learning spells from scrolls.** Levels 1 to 20 are learned for free, and scrolls cannot be scribed. | stand-in | M | Classic | None |
| **Reagents.** Spells do not use up their components. | missing | S | Classic | Reagents on merchants |
| **Spells for pets.** Summon Companion, Tiny Companion, Sight Graft, Rage of Zomm and others wait for pets with a body. Familiars give their effects without the creature. See [class spells](reference/class-spells.md#not-in-the-game). | in progress | S | Classic, Kunark on | Pets with a body |
| **Buff limit.** Any number can be active. EverQuest allowed 15. | missing | S | Classic | Paul's taste |
| **Specialization** of casting skills. | missing | S | Classic | Skill training |
| **Group travel spells** take real players along, but not test players. | partial | S | Classic | None |

## 3. Movement, death and survival

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Resurrection sickness.** See [experience and death](reference/experience-and-death.md). | missing | S | Classic | None |
| **Camping out.** `/camp` is instant. EverQuest made you sit for 30 seconds. | stand-in | S | Classic | None |
| **Autorun and `/follow`.** | missing | S | Classic | None |

## 4. Creatures and zones

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Pathfinding.** Creatures steer around things, follow your trail and in the end walk through obstacles. | in progress | L | Classic | Navigation data per zone |
| **Bard creatures have no songs.** | missing | S | Classic | A song list |
| **Creatures that gate, turn invisible or use illusions.** Gating came with Kunark. | missing | M | Classic, Kunark | None |
| **Boats that sail.** A click moves you to the next pier. See [zone lines](reference/zone-lines.md#where-the-game-differs). | in progress | L | Classic | Riding a moving object across zones |
| **Creatures on lifts.** | missing | M | Classic | Pathfinding |
| **Ground items** all look like a small bag. | stand-in | S | Classic | None |
| **Eleven zone line volumes** lead nowhere. | partial | S | Classic | A source |
| **Townspeople** do not wear robes or hold weapons from the item data. | partial | S | Classic | None |
| **First look on screen** at the zones, raids, mob abilities and quests. They were checked mostly without a display. | partial | L | Classic | Paul's PC |

## 5. Items, money and tradeskills

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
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
| **Scripts that change a creature's race or looks.** | missing | S | Classic | None |
| **Raids playable by one person.** Test players fill a raid, but not on a server. How well they beat each boss is not known. | partial | M | Classic | On-screen tests |
| **Epic weapons.** The scripts and the zones are in. Nobody has done one from start to end. | partial | M | Kunark | On-screen tests |
| **The wars of Velious** come only from scripts that nobody has tested. The [Plane of Time](reference/plane-of-time.md) passes its check, but nobody has fought it. | partial | M | Velious on | On-screen tests |

## 7. World feel, sound and interface

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Button sounds.** | missing | M | Classic | None |
| **Night vision and lamps.** All races see alike in the dark, and lamps without a flame give no light. Torches and fires do. | partial | M | Classic | None |
| **Everyday commands.** `/pet`, `/follow`, `/split`, `/inspect`, `/played`, `/surname`, `/yell` and social emotes such as `/wave`. | missing | M | Classic | Pets for `/pet` |
| **18 skill icons.** See [TODO.md](../TODO.md). | partial | S | Classic | Paul picks icons |

## 8. Online play

Plan and the rules for new code: [online-play.md](online-play.md).

Done: the headless server, accounts, the server list, shared creatures, doors, corpses, quests, things on the ground, time and weather, groups, one raid, guilds with a window, duels, trading, resurrection, consent, tells and `/who`, the gear and pets of others, backups, and one setup file for the game and the server.

| Gap | State | Size | Depends on |
| --- | --- | --- | --- |
| **A first evening on two computers.** The setup file and the hosting script were tried on one PC. Joining from another computer, the router, the firewall rule and starting with Windows were not. | in progress | S | Paul's laptop |
| **Test players on a server.** They only work in the private world. | in progress | L | None |
| **More than one raid at a time.** | missing | S | None |
| **Friends, ignore, away, looking for group and zone chat.** | missing | S | None |
| **Player killing** through the Priest of Discord. Duels work. | missing | M | None |
| **Languages.** Everyone understands everything. | missing | S | None |
| **Server list with status**, reconnecting after a drop, ban. | missing | S | None |

## 9. Later expansions

Zones, travel, races, levels, spells, recipes, merchants, creatures, loot and quests of all four are in, and the host [opens them](reference/expansions.md). What is left beyond the tables above:

| Expansion | Still missing | Size |
| --- | --- | --- |
| Kunark | The ships of the later zones are being built. Veksar has no creatures in any source | S |
| Luclin | Mounts and player traders in the Bazaar are in progress. Beastlord creatures fight as shamans, and Vah Shir show no armor | L |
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

Being built now: pets and charm, pathfinding, sailing ships, mounts, Bazaar traders, and test players on a server. What nobody has started follows in the order Claude proposes. Paul has not ranked it.

1. **Play it.** A first evening on two computers, then zones, raids, quests, crafting and epics on screen. Fix what breaks.
2. **Skills and spells to learn.** Skills that start low and rise, training with guild masters, specialization, scribing scrolls, reagents.
3. **Items with rules.** Lore, No Rent, race and deity, items on hotbars, merchants that keep goods, books.
4. **Living creatures.** Healing after a fight, bard songs, gating and invisibility, riding lifts, scripted battles with everyone taking part.
5. **Everyday comfort.** Commands, social emotes, friends and ignore, autorun and follow, button sounds, server status and reconnecting.
6. **The rest.** Night vision, player killing, languages, several raids, resurrection sickness and the small rows above.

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
