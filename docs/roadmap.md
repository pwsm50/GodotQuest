# Roadmap: EverQuest compared with this game

What EverQuest had, what this game has, and what is left to build. Written 2026-12-27 for Paul and for any assistant picking up work, last compared with `main` at `413aa74b` on 2026-12-28, 1:45 AM Eastern. That second search used sources outside this list, see [Sources](#sources). The goal is everything up to and including Planes of Power. [Paul's decisions](#pauls-decisions) are recorded below. The sizes and the detailed order of work are Claude's proposals.

**How it was judged.** By reading the code, data and docs on `main`. The game was not played for it. What EverQuest did comes from the pages under [Sources](#sources) where a link is given, and otherwise from general knowledge of the game, so check a number before you build on it. Project 1999 is itself a recreation of the 1999 to 2001 game.

**How this fits with the other lists.** [TODO.md](../TODO.md) holds the working rules and the small leftovers of finished work. The [reference docs](reference/) hold the details of each system. This page is the wide view and links to both.

## Reading the tables

- **State:** *missing* (nothing there), *partial* (some of it works), *stand-in* (something simpler or invented takes its place). *In progress* means another thread has it now.
- **Size:** *S* is one focused change, *M* is one system, *L* is several systems or a lot of data, *XL* is a project of its own.
- **From:** the expansion it came with in EverQuest. The host [opens expansions](reference/expansions.md) one by one.

## Where the game stands

| Area | Works today | Biggest gap |
| --- | --- | --- |
| Zones and creatures | 174 of 176 zones can be reached, 97 later zones have about 25,500 places to spawn | Little of it seen on screen yet. |
| Mob combat | Classes, spells, fleeing, calling friends, raid bosses of every expansion | Sleep and roots hold through damage, bane-only bosses can be hurt by anything |
| Player combat | Melee, spells, stacking, resists, fizzles, resting | [Melee rules](reference/melee.md), [skills and training](reference/skill-training.md) |
| Classes | 14 playable races, 15 classes, over 2,100 class spells to level 65 | [Pets](reference/pets.md) with bodies, orders and their own spells, charm, familiars. [Class skills](reference/class-skills.md) and [alternate advancement](reference/alternate-advancement.md) work |
| Death | Items stay on a corpse, experience debt, bind points, resurrection, consent, falls and drowning | Little |
| Items | About 26,900 items, loot, merchants, effects, bags, [rules](reference/item-rules.md), [books](reference/books.md) | Little |
| Quests and factions | 5,548 quest scripts and 508 factions through Planes of Power | Nobody has played the scripted battles |
| Tradeskills | Crafting window, stations, kits, foraging and fishing | Not played on screen |
| Other people | Shared creatures, doors, quests, loot, groups, raids, guilds, duels, trading, resurrection, gear and pets of others, test players | Not tried on two computers |
| World feel | Day and night, weather, zone moods, water, lava, fires that light the dark, zone music and ambience | Some lamps of the later zones are missing |

## Not gaps: Paul's choices

Do not "fix" these.

- Mobs stand inside each other, and only raid bosses leash.
- Player armor absorbs more than it did in classic.
- Removed classic items such as the Manastone keep dropping.
- Auto-sell pays half.
- `/camp` is instant. The 30 seconds of sitting stay out unless there is a real performance reason.
- Hills and stairs do not slow you.
- What a guard kills gives no experience or loot. Killing a [guard](reference/guards.md) yourself does.
- Swinging a weapon never tires you.
- Consider shows the exact level, but not health.
- Any learned spell, usable item or bag can go on a hotbar. There are no spell gems and no limit on memorized spells.
- Death costs experience debt instead of experience, so nobody loses a level.
- Everything goes up to Planes of Power. The classic zones keep their creatures and loot when a later expansion opens.

## 1. Combat and leveling

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Invented abilities.** "Defensive Stance" and "Poison Blade" are not from EverQuest. | in progress | S | Classic | Paul: remove them |
| **Consider.** It shows the exact level and hit points, where EverQuest only gave a colour and a sentence. | in progress | S | Classic | Paul: level stays, health goes |
| **Sleep through damage.** A creature put to sleep stays asleep while it is hit. In EverQuest any damage wakes it. Players and pets do wake. | missing | S | Classic | None |
| **Roots through damage.** Roots only run out. In EverQuest damage can break them early, and a rooted creature hits whoever is nearest. | missing | S | Classic | None |
| **Bosses that only bane weapons hurt.** 70 kinds are marked so in the data, among them Emperor Ssraeshza and Lord Inquisitor Seru, but any weapon hurts them. Needs the bane row in section 5 first, or nobody could. | missing | S | Luclin on | Bane damage |
| **Sitting draws attention.** EverQuest's creatures notice somebody who sits from further away and prefer to hit them. Here sitting only makes blows land in full. | missing | S | Classic | None |
| **Unconsciousness.** At 0 health you die at once. EverQuest let you lie unconscious down to -10, so a heal or bandage could save you. From general knowledge, no source read. | missing | S | Classic | None |
| **Nagafen and Vox** do not send away players above level 52 (patch of 22 June 2000). | missing | S | Classic | None |
| **Haste limit.** One flat limit instead of one by level. | stand-in | S | Classic | None |

## 2. Classes, spells and pets

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Weapons for charmed creatures.** They keep what they have. | missing | S | Classic | None |
| **Spells of others landing, online.** Other players show their casting effects, but not the effect where most of their spells land. A creature that somebody charmed shows no casting effects to others. | partial | S | Classic | None |
| **Buff limit.** Any number can be active. EverQuest allowed 15. | in progress | S | Classic | Paul: 15 |
| **Rain spells of creatures** hit once instead of three times. Those of players fall in waves. | partial | S | Classic | None |
| **Group travel spells** take real players along, but not test players. | partial | S | Classic | None |
| **Casting through walls.** Player spells check range but not sight. Bows and item clicks do check it. | missing | S | Classic | None |
| **Alternate abilities without effect.** Living Shield, Enhanced Root, Viscid Roots, Permanent Illusion, Elemental Pact, Scribble Notes, Soul Abrasion, Unfailing Divinity and Dragon Punch can be bought and do nothing, see [alternate advancement](reference/alternate-advancement.md). Three need roots to break first. The warriors' `/shield` is missing too. | partial | S | Luclin on | Roots |
| **Lowest level for strong buffs.** Spells above level 50 land on anyone. EverQuest needed level 40 to 45, depending on the spell. | missing | S | Kunark | None |
| **Resisted calming spells** always anger the creature. EverQuest first checked charisma, which also helped charm and memory blur. | partial | S | Classic | None |
| **Damage over time** is not cut to two thirds on a moving creature. | missing | S | Classic | None |
| **Bind Affinity works anywhere.** Casters could bind themselves almost everywhere, others only in cities, and nobody in the upper planes. | partial | S | Classic | None |
| **Apply Poison** can be trained but changes nothing. Poisons themselves work. | partial | S | Classic | None |
| **Spells that throw you up**, such as Gravity Flux, lift nobody. Ducking does not stop a cast. | missing | S | Classic | None |

## 3. Movement, death and survival

Nothing left to build. [Ladders](reference/ladders.md), ships, falls, drowning and food are in.

## 4. Creatures and zones

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Small boats to row, and crews and pirates on the ships.** The [ships](reference/boats.md) themselves sail. | missing | M | Classic | None |
| **Lifts for creatures.** They ride those of Kelethin and Mistmoore. Paineel, the Acrylia Caverns, Echo Caverns and the Plane of Knowledge have to be measured with their real files, see [doors](reference/doors.md). | partial | S | Classic | Paul's PC |
| **Eleven zone line volumes** lead nowhere. | partial | S | Classic | A source |
| **First look on screen** at the zones, raids, mob abilities and quests. They were checked mostly without a display. | partial | L | Classic | Paul's PC |

## 5. Items, money and tradeskills

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Some books and notes** (87 of 788) have no text in the source. The others can be read, see [books](reference/books.md). | partial | S | Classic | The texts |
| **Bane damage** against the later races and **focus effects** of range and resistance do nothing. | missing | S | Velious on | None |
| **Size of items.** Anything fits any bag. EverQuest's bags only took things up to their own size. The item data here has no sizes. | missing | S | Classic | Item data |
| **Skill bonuses on items**, such as tradeskill trophies, are not in the item data. | missing | S | Velious on | Item data |

## 6. Quests, epics and raids

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Scripts that change a creature's race or looks.** | missing | S | Classic | None |
| **Raids playable by one person.** Test players fill a raid, also on a server. How well they beat each boss is not known. | partial | M | Classic | On-screen tests |
| **Test players for later raids.** Their gear is from before Kunark even at level 65, and a raid holds 24. Raids of the Planes of Power held more, so the later bosses are probably out of reach. | partial | M | Kunark on | None |
| **Epic weapons.** The scripts and the zones are in. Nobody has done one from start to end. | partial | M | Kunark | On-screen tests |
| **The wars of Velious** come only from scripts that nobody has tested. The [Plane of Time](reference/plane-of-time.md) passes its check, but nobody has fought it. | partial | M | Velious on | On-screen tests |

## 7. World feel, sound and interface

| Gap | State | Size | From | Depends on |
| --- | --- | --- | --- | --- |
| **Missing objects in later zones.** About 5,900 lamps, torches and braziers of Luclin and the Planes of Power, and some other objects, are left out when the zones are prepared. See [fire](reference/fire.md). | partial | M | Luclin on | The extractor |
| **Carried light.** Lightstones and similar items give no light. Torches do. | missing | S | Classic | None |
| **Everyday commands.** `/split`, `/inspect` and social emotes work, see [social](reference/social.md). `/afk`, `/anon`, `/lfg`, `/played`, `/surname`, `/yell` and zone chat are missing. | partial | S | Classic | None |
| **Volume of music and combat.** The Audio tab only has master and environment, with a note that the others come later. | missing | S | None | None |
| **Brightness and chat text size** cannot be set. | missing | S | None | None |
| **Target keys.** Nothing targets a group member (F2 to F6), the nearest person or the last target. | missing | S | Classic | None |
| **Chat.** Own chat channels, item links, a sound for tells and `/hidecorpses` are missing. | missing | S | Classic on | None |
| **First steps.** Only `/help` explains the game. There is no help window and no random name button. | missing | S | Classic | None |
| **Marks over names** for guild, away and looking for a group. Comes with the everyday commands. | missing | S | Classic on | Everyday commands |

## 8. Online play

Plan and the rules for new code: [online-play.md](online-play.md).

Done: the headless server, accounts, bans, the server list with player counts, reconnecting, shared creatures, doors, corpses, quests, things on the ground, time and weather, groups, raids, guilds with a window, duels, trading, resurrection, consent, tells and `/who`, the gear and pets of others, backups, and one setup file for the game and the server.

| Gap | State | Size | Depends on |
| --- | --- | --- | --- |
| **A first evening on two computers.** The setup file and the hosting script were tried on one PC. Joining from another computer, the router, the firewall rule and starting with Windows were not. | in progress | S | Paul's laptop |
| **Player killing** works through the Priest of Discord or for a whole server, see [player killing](reference/player-killing.md). Teams, taking an item, pets as targets and a rule against logging out in a fight are missing. | partial | S | None |
| **Invisible and hidden players** are fully visible to other players. | missing | S | None |
| **Traps, arrows and mounted gestures** only show, or only hurt, in the player's own game. | partial | S | None |
| **Password.** Players cannot change their own. The host can. | missing | S | None |
| **Automatic coin split and group buffs on others' groups** (`/autosplit`, `/tgb`) are missing. | missing | S | None |
| **Guild wars** cannot be declared. | missing | S | None |
| **Bazaar search** has no race, stat or price fields, and prices cannot change while a stall is open. | partial | S | None |

## 9. Later expansions

Zones, travel, races, levels, spells, recipes, merchants, creatures, loot and quests of all four are in, and the host [opens them](reference/expansions.md). What is left beyond the tables above:

| Expansion | Still missing | Size |
| --- | --- | --- |
| Kunark | Veksar has no creatures in any source | S |
| Luclin | Beastlord creatures fight as shamans, and Vah Shir show no armor | S |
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

Nothing large is left to build.

1. **The combat rules that change fights:** waking from sleep, breaking roots, bane damage and bane-only bosses, sight for spells, and hidden players online.
2. **Play it.** A first evening on two computers, then zones, raids, quests, crafting and epics on screen. Fix what breaks.
3. **The medium rows.** The missing objects of the later zones, small boats and crews, and gear and raid size for test players.
4. **The small rows** above, in any order.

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
- Second search, 2026-12-28. Commands: [Project 1999](https://wiki.project1999.com/Command) and [Allakhazam](https://everquest.allakhazam.com/wiki/eq:Commands). Rules: [Mechanics](https://wiki.project1999.com/Mechanics), [Aggro](https://wiki.project1999.com/Aggro), [Statistics](https://wiki.project1999.com/Statistics), [Spell](https://wiki.project1999.com/Spell), [Enhanced Root](https://everquest.allakhazam.com/wiki/EQ:Enhanced_Root), [resisted calming spells](https://project1999.com/forums/archive/index.php/t-22276.html). Also the Trilogy and Luclin manuals, Allakhazam's patch notes from 1999 to mid 2003, player guides, and this repository's spell, item, creature and quest data.
