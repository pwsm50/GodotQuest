# Raid tuning: 24 players at most

EverQuest built many raid bosses for 50 players and more. Here no boss needs more than 24, and small ones like Phinigel need 12. Health and damage are ours. EverQuest's own numbers stay beside them in the data, and how a boss fights is EverQuest's.

What the numbers aim at:

| | Knows the fight | New to it |
|---|---|---|
| EverQuest's bosses, in ordinary gear | about 9 of 10 | about 3 of 10 |
| [Terrorantula](terrorantula.md) and [both dragons in the Arena](dragon-flight.md) | 9.9 of 10, also in poor gear | 1 or 2 of 10, also in the best gear |

EverQuest's bosses are checks of gear and preparation. The two others are checks of what a raid has learned, and have rules and numbers of their own.

The numbers are the same in the open world, in [private copies](raid-copies.md) and on a server.

## What a boss expects

- **Level**: the highest of the boss's expansion, so 50, 60, 60, 60 and 65.
- **Players**: 24 or 12, a sensible mix of classes.
- **Gear of a starter raid**: good gear from ordinary creatures, at least five levels below the wearer. That holds for every boss that nothing stands in front of, also for those who are killed to get a key.
- **Gear behind a key**: the same, plus the drops of the bosses who had to die on the way. The list `after` in the data names them. Examples: the next island of the Plane of Sky, Veeshan's Peak after Trakanon, Sleeper's Tomb after its dragons, Vulak\`Aerr after the rest of the Temple of Veeshan, Vex Thal after the Emperor, the elemental planes after the gods who open them.
- **Never** the best gear there is, because that comes from the same bosses.

A raid in better gear has it easier.

## The fire giants, a raid for 12

They are ordinary creatures in the open part of Nagafen's Lair and stay so. In a private copy of the dungeon `RaidTuning.InCopy` makes them stronger, by the key of the copy (`soldungb`). The server and the game of each player do the same sum.

| | Health | Blows and spells | In the copy |
|---|---|---|---|
| King Tranix | ×1.75 | ×4 | 27,125 health, blows up to 580 |
| Warlord Skarlon | ×1.75 | ×2.5 | 32,179, up to 372 |
| Magi Rokyl | ×1.75 | ×2 | 15,121, up to 298 |
| fire giant warriors and wizards | ×1.25 | ×2 | 16,320 and 9,008 at level 47, up to 258 |

Measured with 12 test players of level 50, "new" are the slower ones described under Measuring:

| Fight | Gear | Knows it | New |
|---|---|---|---|
| Tranix and 2 giants | ordinary magic | 6 of 6 | 6 of 6 |
| Skarlon and 2 giants | ordinary magic | 5 of 6 | 6 of 6 |
| Rokyl and 2 giants | ordinary magic | 6 of 6 | 6 of 6 |
| 4 giants | ordinary magic | 6 of 6 | 4 of 6 |
| Tranix, Skarlon and 4 giants at once | ordinary magic | 0 of 4 | 0 of 4 |
| Tranix, Skarlon and 4 giants at once | the best | 2 of 4 | 2 of 4 |
| Skarlon and 2 giants | poor | 0 of 6 | 0 of 6 |
| Rokyl and 2 giants | poor | 0 of 6 | 1 of 6 |

Slower reactions cost little in these fights. What a new raid has to learn is the castle: whoever wakes both lords loses. The test players fight one group on open ground, so how often a new raid of people does that is not measured.

## Kerafyrm

He is the exception: tuned by hand for 24 players in the best gear up to the Planes of Power, to be nearly impossible. About 380 test fights led to 600,000 health and 3.5 times EverQuest's blows. The last ones:

| Raid in the best gear | Won | Left of him when it died |
|---|---|---|
| knows it and misses no warning | 4 of 10 | |
| misses 5% of the warnings | 1 of 10 | 15 to 32% |
| misses 15% | 0 of 10 | 31 to 45% |
| new, slow and without his rules | 0 of 6 | 81 to 93%, after 1.5 to 3.5 minutes |

With 660,000 health the first raid won 1 of 10, with 720,000 none. `RAID_SIZE_MISTAKES=0.05` is the share of warnings that each test player misses. No people have tried him.

## Rules for every tuned boss

- **Crowd control works where it worked in EverQuest.** Each boss has the immunities of the TAKP database, one by one: stun, sleep, charm, fear, root and snare. What it is not immune to can still be resisted, and most such spells do nothing above their own highest level. The sources list no immunity at all for Master Yael, Gorgalosk, the Protector of Sky, Oracle Vauris, Brother Balatin, Emperor Ganak, The Seer and King Raja Kerrath. Terrorantula can be stunned in the first ten seconds of a fight, as in EverQuest II.
- **What bosses do to players lasts as long as in EverQuest.** Against a dragon's roar or a cloud that stuns everybody, resistance helps, and little else.
- **A pause for stuns without one.** The Spirit of Sorrow's Death Roll stuns everybody for 12 seconds, and no source says how often. It waits 2.5 times as long as it holds, at least 30 seconds. A stun of everybody that comes with a blow, as Zlandicar's, waits at least twice as long as it holds.
- **Spells follow the blows.** The damage of a boss's harmful spells is multiplied like its blows, also against pets. So is a damage shield. Death touches, and spells that work in percent, stay as they are.
- **No running home.** A boss that flees when it is nearly dead turns 36 m from its home. Before, it could run past the 60 m of its leash and come back with full health.

## What was not tried

- Every fight was one boss alone on open ground: no helpers, no waves, no walls, no scripts of the real zone. The real fights can be harder.
- Test players do not move out of area spells. A practiced raid of people may have it easier than the numbers say.
- How often people win is a guess. A raid "that knows the fight" and one "new to it" are test players with different habits, see Measuring.
- The Rathe Council was measured as twelve councilmen at once, all awake. The gods of the last phase of the Plane of Time only exist inside its script and still have EverQuest's strength.
- Tallon Zek in the Plane of Tactics throws the raid so far apart on open ground that his numbers are an estimate.
- Lord Mithaniel Marr, Coirnav and the Manaetic Behemoth cannot be hurt until a script says so. They were measured as if it had.

## The data

`Scripts/Game/Content/RaidTuning.json` has one line for each boss, by creature type:

| Field | Meaning |
| --- | --- |
| `players` | 24 or 12 |
| `minutes` | How long the fight should last. The measurement shortens it where a long one would need harmless blows |
| `after` | Whose drops the raid wears: creature types, or a zone for all of its bosses |
| `eq` | Health, lowest and highest blow in EverQuest |
| `ours` | The same in this game. Without it the boss is as in EverQuest |
| `spells` | The share of EverQuest's spell damage |

`RaidTuning.cs` reads it. `ZonePopulation` puts our health and blows into the creature, so the Bestiary, `/summonmob` and the spawns agree. Quest scripts that set a boss's health or blows in the middle of a fight are scaled by the same share. Game and server need the same file.

To change a boss by hand, edit its line and run the check below.

## Measuring

`CAMP_CHECK_BOTS_ONLY=sizes:...` with `--self-test` lets a raid of exactly the right size fight each boss on open ground. Needs a zone like gfaydark, a stand-in will do.

| Value | What it does |
| --- | --- |
| `sizes:list` | Every raid boss that the game knows, with its data |
| `sizes:run:<part>/<parts>:<times>:<types or zones>` | Fights with the game's numbers. `RAID_SIZE_EQ=1` takes EverQuest's, `RAID_SIZE_PLAYERS=12` another size |
| `sizes:fit:<part>/<parts>:<types or zones>` | Changes the health until a raid that is still learning wins 3 of 10, and one that knows the fight 9 of 10 |
| `sizes:refit:<part>/<parts>:<types or zones>` | The same in small steps from the numbers of now, for a boss that came out too easy or too hard |
| `sizes:giants::<times>` | The fire giants of the private copy. `GIANTS_PACK` names one group, `GIANTS=1.75,3,1.25,2` tries other factors |
| `sizes:tune:<part>/<parts>:<types or zones>` | Looks for health and damage until the raid wins three times in a row, in about the wanted time and with at most a fifth of it dead |
| `sizes:fair::<times>:<types or zones>` | Whether test players play by the rules: the same character with a player's engine and with a test player's, then a fight watched for revivals, reach, sight, mana and damage by class |

`BOT_TRACE=1` prints the fight every five seconds. Whoever falls stays down. The search sets health by the time and damage by the deaths, in smaller and smaller steps, because the same fight can go very differently twice.

`/summonraid small` brings the 11 test players for a fight of 12.

Two kinds of raid measure each boss:

- **Knows the fight**: reacts in about 0.3 to 0.45 seconds, casts resistances against the boss's worst spells before the fight, sings one, and wears the pieces of its ordinary gear that resist them. What counts as worst is how many a spell hits, whether it holds them, how often it comes, and whether resistance helps at all.
- **New to it** (`RAID_SIZE_SLOW=4`): four times slower decisions, moments of doing nothing, healers who do not know what the others cast, and no preparation for this boss.

The search never makes a fight shorter than 40% of the wanted time. Where a raid still loses, the blows get weaker instead.

`RAID_SIZE_HARDER=1.2,1.1` adds a fifth to a boss's health and a tenth to its blows and spells.

## The numbers

272 bosses: 175 for 24 players and 97 for 12. Every one was found by test raids of that size, on open ground.

What the search ended with, over all bosses: raids that know the fight won 96% of their fights, new ones 49%. New raids were wanted at about 30%, but in a fight that checks gear, knowing it matters less than that. Some of them once more with the finished numbers, 24 or 12 test players each:

| Gear | Raid | Bosses | Won |
| --- | --- | --- | --- |
| ordinary | knows it | Nagafen, Phinigel, Hand of Veeshan, Gorenaire, Vulak\`Aerr, Emperor, Bertoxxulous, Naelizar, Tallon Zek | 50 of 54, Vulak\`Aerr only 3 of 6 |
| ordinary | new | Nagafen, Hand of Veeshan, Gorenaire, Vulak\`Aerr, Emperor, Bertoxxulous | 22 of 35, Nagafen 1 of 6 |
| poor | knows it | Nagafen, Phinigel, Trakanon, Vulak\`Aerr, Emperor, Bertoxxulous | 2 of 30 |
| the best | knows it | the same six | 30 of 30 |
| the best | new | the same six | 35 of 35 |

Limits:

- No blow is above 90% of the health of a tank in ordinary gear, unless EverQuest's own already was.
- A slow takes up to 75% of a boss's blows, as in EverQuest. Bosses without strong spells therefore needed blows of up to six times EverQuest's.
- **Held down for much of the fight:** Arbiter Korazhk, General Kizuhx, the Spirit of Rage and the Spirit of Sorrow are level 53 to 55, so ordinary stuns work on them, and nothing in the sources forbids it. No strength makes them hard for a raid that keeps stunning. They have at most three times EverQuest's blows.
- **Easy for new raids as well:** Brother Balatin, Veltar, Bristlebane, Lodizal, King Raja Kerrath, Praesertum Rhugol, Diabo Xi Xin, the Acolyte of Affliction and Va Dyn Khar. Their blows stop at five times EverQuest's.

### Classic

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Bazzt Zzzt | airplane | 24 | 32,000 | 42,300 | 850 | 266 |
| Eye of Veeshan | airplane | 24 | 32,000 | 25,600 | 173 | 34 |
| Gorgalosk | airplane | 12 | 29,000 | 21,000 | 360 | 573 |
| Keeper of Souls | airplane | 24 | 32,000 | 43,900 | 400 | 500 |
| Noble Dojorn | airplane | 12 | 32,000 | 8,860 | 305 | 172 |
| Overseer of Air | airplane | 24 | 32,000 | 33,900 | 750 | 234 |
| Protector of Sky | airplane | 12 | 21,400 | 32,700 | 290 | 548 |
| Sister of the Spire | airplane | 12 | 15,500 | 6,540 | 200 | 48 |
| The Spiroc Guardian | airplane | 12 | 22,700 | 38,900 | 250 | 560 |
| The Spiroc Lord | airplane | 24 | 32,000 | 34,500 | 320 | 160 |
| the Hand of Veeshan | airplane | 24 | 32,000 | 37,200 | 865 | 205 |
| Cazic Thule | fearplane | 24 | 32,000 | 48,300 | 425 | 189 |
| Dread | fearplane | 12 | 15,616 | 48,300 | 325 | 1,523 |
| Fright | fearplane | 12 | 14,325 | 36,500 | 325 | 1,522 |
| Terror | fearplane | 12 | 16,971 | 46,900 | 325 | 1,218 |
| a dracoliche | fearplane | 12 | 31,999 | 24,200 | 178 | 113 |
| Innoruuk | hateplane | 24 | 32,000 | 49,000 | 425 | 102 |
| Maestro of Rancor | hateplane | 12 | 32,000 | 22,500 | 255 | 172 |
| Master Yael | hole | 24 | 32,000 | 94,400 | 161 | 225 |
| Phinigel Autropos | kedge | 12 | 9,550 | 77,800 | 152 | 478 |
| Lady Vox | permafrost | 24 | 32,000 | 23,200 | 205 | 69 |
| Lord Nagafen | soldungb | 24 | 32,000 | 25,000 | 225 | 92 |

### Kunark

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Ixiblat Fer | burningwood | 12 | 32,000 | 103,000 | 575 | 481 |
| Overking Bathezid | chardok | 24 | 32,000 | 191,000 | 320 | 311 |
| Brother Balatin | dreadlands | 12 | 32,000 | 176,000 | 160 | 800 |
| Gorenaire | dreadlands | 24 | 32,000 | 52,000 | 520 | 574 |
| Veltar | dreadlands | 12 | 45,000 | 167,000 | 204 | 1,020 |
| Severilous | emeraldjungle | 24 | 32,000 | 20,300 | 520 | 177 |
| The Spirit of Rage | emeraldjungle | 12 | 55,000 | 131,000 | 225 | 675 |
| Oracle Vauris | fieldofbone | 12 | 32,000 | 69,700 | 335 | 663 |
| Quegmor O\`Cranic | firiona | 12 | 32,000 | 94,700 | 287 | 1,344 |
| Venril Sathir | karnor | 12 | 18,275 | 45,100 | 330 | 147 |
| Xenevorash | lakeofillomen | 12 | 32,000 | 63,100 | 215 | 402 |
| Trakanon | sebilis | 24 | 32,000 | 171,000 | 630 | 270 |
| Talendor | skyfire | 24 | 32,000 | 92,300 | 520 | 418 |
| Zordakalicus Ragefire | skyfire | 12 | 32,000 | 49,100 | 315 | 210 |
| The Spirit of Sorrow | swampofnohope | 12 | 50,000 | 103,000 | 225 | 675 |
| Ulump Pujluk | swampofnohope | 12 | 32,000 | 205,000 | 225 | 1,318 |
| Faydedar | timorous | 12 | 32,000 | 31,700 | 225 | 177 |
| Grandmaster Rinmark | timorous | 12 | 32,000 | 169,000 | 153 | 896 |
| Emperor Ganak | trakanon | 12 | 32,000 | 128,000 | 284 | 1,663 |
| Druushk | veeshan | 24 | 32,000 | 70,500 | 765 | 169 |
| Hoshkar | veeshan | 24 | 32,000 | 92,000 | 765 | 771 |
| Nexona | veeshan | 24 | 32,000 | 73,300 | 765 | 253 |
| Phara Dar | veeshan | 24 | 32,000 | 47,900 | 765 | 310 |
| Silverwing | veeshan | 24 | 32,000 | 81,300 | 765 | 345 |
| Xygoz | veeshan | 24 | 32,000 | 121,000 | 765 | 2,868 |

### Velious

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Kelorek\`Dar | cobaltscar | 12 | 100,000 | 119,000 | 219 | 180 |
| Narandi the Wretched | greatdivide | 24 | 150,000 | 190,000 | 480 | 1,800 |
| Ail the Elder | growthplane | 12 | 225,000 | 62,500 | 700 | 350 |
| Fayl Everstrong | growthplane | 12 | 150,000 | 109,000 | 700 | 1,834 |
| Guardian of Takish | growthplane | 12 | 200,000 | 72,300 | 177 | 1,062 |
| Guardian of Tunare | growthplane | 12 | 310,000 | 100,000 | 202 | 757 |
| Guardian of Tunare | growthplane | 12 | 310,000 | 98,000 | 202 | 133 |
| Rumbleroot | growthplane | 12 | 193,000 | 123,000 | 700 | 581 |
| Treah Greenroot | growthplane | 12 | 191,000 | 88,600 | 700 | 4,200 |
| Tunare | growthplane | 24 | 500,000 | 130,000 | 925 | 893 |
| Lodizal | iceclad | 12 | 40,561 | 168,000 | 300 | 1,500 |
| Derakor the Vindicator | kael | 24 | 180,000 | 180,000 | 700 | 2,778 |
| King Tormax | kael | 24 | 450,000 | 237,000 | 575 | 1,775 |
| The Avatar of War | kael | 24 | 850,000 | 186,000 | 1,154 | 2,792 |
| The Idol of Rallos Zek | kael | 24 | 650,000 | 203,000 | 1,100 | 2,033 |
| The Statue of Rallos Zek | kael | 24 | 400,000 | 285,000 | 1,100 | 2,603 |
| Bristlebane | mischiefplane | 24 | 1,000,000 | 177,000 | 505 | 2,525 |
| Spirit of Garzicor | necropolis | 12 | 150,000 | 60,200 | 350 | 311 |
| Zlandicar | necropolis | 24 | 110,000 | 64,900 | 315 | 56 |
| Lord Yelinak | skyshrine | 24 | 500,000 | 145,000 | 600 | 1,412 |
| The Seer | skyshrine | 12 | 150,000 | 145,000 | 293 | 508 |
| Hraashna the Warder | sleeper | 24 | 200,000 | 121,000 | 509 | 154 |
| Master of the Guard | sleeper | 12 | 100,000 | 72,500 | 432 | 1,433 |
| Nanzata the Warder | sleeper | 24 | 200,000 | 108,000 | 442 | 224 |
| The Final Arbiter | sleeper | 24 | 200,000 | 193,000 | 460 | 2,156 |
| The Progenitor | sleeper | 12 | 150,000 | 96,300 | 502 | 1,265 |
| Tukaarak the Warder | sleeper | 24 | 200,000 | 252,000 | 405 | 1,898 |
| Ventani the Warder | sleeper | 24 | 200,000 | 71,900 | 415 | 621 |
| Aaryonar | templeveeshan | 24 | 400,000 | 125,000 | 900 | 679 |
| Beldion Icewind | templeveeshan | 12 | 120,000 | 70,800 | 700 | 858 |
| Casalen | templeveeshan | 12 | 120,000 | 120,000 | 525 | 1,968 |
| Cekenar | templeveeshan | 24 | 500,000 | 212,000 | 700 | 387 |
| Cyndor Lightningfang | templeveeshan | 12 | 120,000 | 79,700 | 700 | 693 |
| Dagarn the Destroyer | templeveeshan | 24 | 300,000 | 168,000 | 754 | 283 |
| Dozekar the Cursed | templeveeshan | 24 | 350,000 | 122,000 | 900 | 405 |
| Eashen of the Sky | templeveeshan | 24 | 250,000 | 194,000 | 750 | 338 |
| Essedera | templeveeshan | 12 | 120,000 | 113,000 | 525 | 2,461 |
| Gozzrem | templeveeshan | 24 | 300,000 | 72,500 | 480 | 216 |
| Grozzmel | templeveeshan | 12 | 120,000 | 96,600 | 525 | 2,461 |
| Ikatiar the Venom | templeveeshan | 24 | 250,000 | 260,000 | 750 | 2,343 |
| Jorlleag | templeveeshan | 24 | 220,000 | 128,000 | 925 | 416 |
| Kalkar of the Maelstrom | templeveeshan | 12 | 120,000 | 100,000 | 700 | 954 |
| Krigara | templeveeshan | 12 | 120,000 | 128,000 | 525 | 1,968 |
| Lady Mirenilla | templeveeshan | 24 | 380,000 | 205,000 | 950 | 641 |
| Lady Nevederia | templeveeshan | 24 | 550,000 | 160,000 | 900 | 1,568 |
| Lendiniara the Keeper | templeveeshan | 24 | 250,000 | 114,000 | 660 | 287 |
| Lepethida | templeveeshan | 12 | 120,000 | 149,000 | 525 | 1,968 |
| Lord Feshlak | templeveeshan | 24 | 400,000 | 263,000 | 960 | 288 |
| Lord Koi\`Doken | templeveeshan | 24 | 600,000 | 173,000 | 690 | 351 |
| Lord Kreizenn | templeveeshan | 24 | 350,000 | 193,000 | 950 | 642 |
| Lord Vyemm | templeveeshan | 24 | 350,000 | 151,000 | 1,200 | 1,305 |
| Malteor Flamecaller | templeveeshan | 12 | 120,000 | 76,400 | 700 | 751 |
| Midayor | templeveeshan | 12 | 120,000 | 125,000 | 525 | 1,968 |
| Quellod Earthspirit | templeveeshan | 12 | 120,000 | 70,200 | 700 | 1,266 |
| Rarthek the Swiftclaw | templeveeshan | 24 | 200,000 | 189,000 | 454 | 1,430 |
| Sevalak | templeveeshan | 12 | 95,000 | 39,000 | 950 | 535 |
| Tavekalem | templeveeshan | 12 | 120,000 | 120,000 | 525 | 1,968 |
| Telkorenar | templeveeshan | 24 | 300,000 | 124,000 | 480 | 383 |
| The Herald of Vulak\`Aerr | templeveeshan | 24 | 300,000 | 155,000 | 854 | 1,618 |
| Vethrol the Skycaller | templeveeshan | 24 | 200,000 | 196,000 | 900 | 884 |
| Vulak\`Aerr | templeveeshan | 24 | 900,000 | 223,000 | 954 | 1,389 |
| Vyldin Flamereaver | templeveeshan | 12 | 120,000 | 90,600 | 700 | 648 |
| Ymmeln | templeveeshan | 12 | 120,000 | 141,000 | 525 | 1,968 |
| Yrrindor Emerald Claw | templeveeshan | 12 | 120,000 | 77,800 | 700 | 1,164 |
| Zlexak | templeveeshan | 12 | 100,000 | 20,200 | 595 | 731 |
| Zruk the Lifestealer | templeveeshan | 24 | 200,000 | 157,000 | 775 | 773 |
| Zyerek Onyxblood | templeveeshan | 12 | 120,000 | 81,400 | 700 | 1,168 |
| Dain Frostreaver IV | thurgadinb | 24 | 400,000 | 274,000 | 350 | 1,640 |
| Velketor the Sorcerer | velketor | 24 | 200,000 | 118,000 | 850 | 1,609 |
| Wuoshi | wakening | 24 | 46,000 | 27,200 | 520 | 104 |
| Klandicar | westwastes | 24 | 97,750 | 46,300 | 540 | 286 |
| Sontalak | westwastes | 24 | 97,500 | 43,300 | 425 | 167 |

### Luclin

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Archmage Gorraferg | acrylia | 24 | 600,000 | 331,000 | 650 | 1,071 |
| Foreman Gworknop | acrylia | 24 | 700,000 | 224,000 | 750 | 852 |
| Witchdoctor Gnorgtarg | acrylia | 24 | 700,000 | 235,000 | 524 | 332 |
| Shei Vinitras | akheva | 24 | 650,000 | 288,000 | 700 | 1,152 |
| The Insanity Crawler | akheva | 12 | 150,000 | 56,800 | 400 | 216 |
| The Itraer Vius | akheva | 24 | 600,000 | 335,000 | 600 | 160 |
| The Va\`Dyn | akheva | 12 | 250,000 | 111,000 | 525 | 2,178 |
| Grieg Veneficus | griegsend | 24 | 325,000 | 209,000 | 427 | 449 |
| King Raja Kerrath | sharvahl | 12 | 150,000 | 149,000 | 449 | 2,245 |
| Lord Inquisitor Seru | sseru | 24 | 1,025,000 | 208,000 | 771 | 370 |
| Praesertum Bikun | sseru | 12 | 200,000 | 151,000 | 500 | 1,875 |
| Praesertum Matpa | sseru | 12 | 150,000 | 138,000 | 418 | 1,959 |
| Praesertum Rhugol | sseru | 12 | 200,000 | 126,000 | 500 | 2,500 |
| Praesertum Vantorus | sseru | 12 | 250,000 | 143,000 | 510 | 3,227 |
| Advisor Zekuzh | ssratemple | 12 | 150,000 | 199,000 | 410 | 585 |
| Arbiter Korazhk | ssratemple | 12 | 150,000 | 153,000 | 510 | 1,530 |
| Arch Lich Rhag\`Zadune | ssratemple | 24 | 825,000 | 406,000 | 664 | 452 |
| Blood of Ssraeshza | ssratemple | 12 | 200,000 | 163,000 | 550 | 3,480 |
| Emperor Ssraeshza | ssratemple | 24 | 1,250,000 | 255,000 | 904 | 1,765 |
| General Kizuhx | ssratemple | 12 | 150,000 | 137,000 | 510 | 1,530 |
| High Priest of Ssraeshza | ssratemple | 24 | 930,000 | 153,000 | 722 | 810 |
| Rhag\`Mozdezh | ssratemple | 12 | 200,000 | 133,000 | 574 | 296 |
| Rhag\`Zhezum | ssratemple | 12 | 200,000 | 122,000 | 310 | 1,453 |
| Ssraeshzian Blood Golem | ssratemple | 12 | 200,000 | 176,000 | 550 | 3,480 |
| Vyzh\`dra the Banished | ssratemple | 24 | 450,000 | 112,000 | 624 | 304 |
| Vyzh\`dra the Cursed | ssratemple | 24 | 900,000 | 52,300 | 588 | 222 |
| Vyzh\`dra the Exiled | ssratemple | 24 | 450,000 | 106,000 | 624 | 313 |
| Xerkizh The Creator | ssratemple | 24 | 800,000 | 148,000 | 674 | 692 |
| A burrower parasite | thedeep | 24 | 850,000 | 216,000 | 1,100 | 3,437 |
| Thought Horror Overfiend | thedeep | 24 | 800,000 | 322,000 | 788 | 1,421 |
| Doomshade | umbral | 24 | 350,000 | 330,000 | 420 | 1,968 |
| Zelnithak | umbral | 24 | 251,000 | 321,000 | 400 | 838 |
| Aten Ha Ra | vexthal | 24 | 1,900,000 | 472,000 | 1,054 | 3,293 |
| Diabo Xi Va | vexthal | 24 | 1,050,000 | 466,000 | 654 | 4,452 |
| Diabo Xi Va Temariel | vexthal | 24 | 1,700,000 | 156,000 | 1,400 | 5,468 |
| Diabo Xi Xin | vexthal | 24 | 1,100,000 | 507,000 | 1,200 | 6,000 |
| Diabo Xi Xin Thall | vexthal | 24 | 1,500,000 | 550,000 | 750 | 4,394 |
| Kaas Thox Xi Ans Dyek | vexthal | 24 | 1,200,000 | 733,000 | 650 | 5,141 |
| Kaas Thox Xi Aten Ha Ra | vexthal | 24 | 1,900,000 | 548,000 | 1,650 | 851 |
| Thall Va Kelun | vexthal | 24 | 1,800,000 | 561,000 | 1,000 | 4,923 |
| Thall Va Xakra | vexthal | 24 | 900,000 | 569,000 | 950 | 6,011 |
| Thall Xundraux Diabo | vexthal | 24 | 1,400,000 | 580,000 | 654 | 5,173 |
| Va Dyn Khar | vexthal | 24 | 600,000 | 622,000 | 450 | 2,250 |
| Va Xi Aten Ha Ra | vexthal | 24 | 1,600,000 | 347,000 | 1,254 | 564 |

### Planes of Power

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Agnarr the Storm Lord | bothunder | 24 | 1,050,000 | 273,000 | 1,406 | 674 |
| Auliffe Chaoswind | bothunder | 12 | 300,000 | 102,000 | 876 | 1,036 |
| Brynju Thunderclap | bothunder | 12 | 330,000 | 77,600 | 876 | 226 |
| Eindride Icestorm | bothunder | 12 | 300,000 | 124,000 | 876 | 494 |
| Emmerik Skyfury | bothunder | 24 | 640,000 | 187,000 | 1,053 | 473 |
| Evynd Firestorm | bothunder | 24 | 460,000 | 302,000 | 928 | 245 |
| Kuanbyr Hailstorm | bothunder | 12 | 330,000 | 146,000 | 876 | 416 |
| Avhi Escron | codecay | 12 | 120,000 | 128,000 | 1,583 | 791 |
| Bertoxxulous | codecay | 24 | 600,000 | 309,000 | 1,957 | 2,841 |
| Bishop Toluwon | codecay | 12 | 160,000 | 163,000 | 1,777 | 4,932 |
| Carprin Deatharn | codecay | 24 | 1,000,000 | 399,000 | 1,221 | 459 |
| Carprin Deatharn | codecay | 12 | 160,000 | 91,400 | 1,221 | 390 |
| High Priest Ultor Szanvon | codecay | 12 | 250,000 | 171,000 | 1,811 | 2,830 |
| Raex Pwodill | codecay | 12 | 200,000 | 88,700 | 1,686 | 843 |
| Vindor Mawnil | codecay | 12 | 200,000 | 100,000 | 1,204 | 602 |
| Rydda\`Dar | hohonora | 24 | 500,000 | 103,000 | 2,060 | 793 |
| Lord Mithaniel Marr | hohonorb | 24 | 1,200,000 | 194,000 | 2,096 | 798 |
| Ralthazor, Champion of Marr | hohonorb | 24 | 275,000 | 316,000 | 1,600 | 4,184 |
| Terris Thule | nightmareb | 24 | 450,000 | 243,000 | 977 | 1,498 |
| Avatar of Dust | poair | 24 | 750,000 | 512,000 | 2,060 | 830 |
| Avatar of Mist | poair | 24 | 750,000 | 143,000 | 2,060 | 284 |
| Avatar of Smoke | poair | 24 | 750,000 | 656,000 | 2,060 | 4,006 |
| Avatar of Wind | poair | 24 | 750,000 | 571,000 | 2,060 | 1,728 |
| Baltaldor the Cursed | poair | 24 | 265,000 | 559,000 | 1,462 | 1,099 |
| Chamberlain Escalardian | poair | 24 | 300,000 | 651,000 | 1,686 | 1,854 |
| Gakamenial Fir\`Disralsi | poair | 24 | 265,000 | 560,000 | 1,462 | 308 |
| Melernil Faal\`Armanna | poair | 24 | 550,000 | 451,000 | 1,910 | 735 |
| Muzlakh the Chosen | poair | 24 | 1,100,000 | 529,000 | 1,910 | 5,504 |
| Pherlondien Clawpike | poair | 24 | 550,000 | 628,000 | 1,764 | 4,614 |
| Queen Silandria | poair | 24 | 280,000 | 707,000 | 1,540 | 1,535 |
| Rinturion Windblade | poair | 24 | 306,000 | 1,140,000 | 1,686 | 5,504 |
| Xegony the Queen of Air | poair | 24 | 1,500,000 | 239,000 | 2,440 | 1,171 |
| Grummus | podisease | 24 | 500,000 | 382,000 | 1,179 | 598 |
| Derugoak Bloodwalker | poeartha | 24 | 600,000 | 504,000 | 1,910 | 519 |
| Peregrin Rockskull | poeartha | 24 | 600,000 | 740,000 | 1,910 | 4,028 |
| Tantisala Jaggedtooth | poeartha | 24 | 600,000 | 368,000 | 1,910 | 3,161 |
| A Rathe Councilman | poearthb | 24 | 300,000 | 29,700 | 2,964 | 492 |
| A Rathe Councilman | poearthb | 24 | 300,000 | 29,700 | 2,964 | 492 |
| Avatar of Earth | poearthb | 24 | 500,000 | 393,000 | 1,958 | 1,523 |
| War Chieftan Awisano | poearthb | 24 | 400,000 | 396,000 | 1,866 | 821 |
| War Chieftan Birak | poearthb | 24 | 350,000 | 362,000 | 2,253 | 1,144 |
| War Chieftan Galronar | poearthb | 24 | 300,000 | 327,000 | 2,060 | 1,163 |
| Arch Mage Yozanni | pofire | 24 | 800,000 | 210,000 | 2,968 | 875 |
| Babnoxis the Spider Queen | pofire | 24 | 625,000 | 279,000 | 2,107 | 855 |
| Blazzax the Omnifiend | pofire | 24 | 850,000 | 397,000 | 3,540 | 1,062 |
| Criare Sunmane | pofire | 24 | 625,000 | 530,000 | 2,317 | 5,333 |
| Fennin Ro the Tyrant of Fire | pofire | 24 | 1,000,000 | 242,000 | 1,962 | 996 |
| General Druav Flamesinger | pofire | 24 | 600,000 | 273,000 | 2,264 | 3,350 |
| General Reparm | pofire | 24 | 850,000 | 349,000 | 3,174 | 1,037 |
| Jaxoliz Dawneyes | pofire | 24 | 625,000 | 740,000 | 2,698 | 5,333 |
| Magmaton | pofire | 24 | 800,000 | 421,000 | 2,929 | 2,852 |
| Pyronis | pofire | 24 | 650,000 | 426,000 | 2,650 | 2,241 |
| Quavonis Firetail | pofire | 24 | 825,000 | 331,000 | 3,300 | 4,111 |
| Manaetic Behemoth | poinnovation | 24 | 150,000 | 371,000 | 843 | 1,063 |
| The Seventh Hammer | pojustice | 24 | 1,080,000 | 314,000 | 1,240 | 1,646 |
| Vhaksiz the Shade | ponightmare | 12 | 300,000 | 267,000 | 1,184 | 1,174 |
| Dolshak the Ornery | postorms | 12 | 305,000 | 317,000 | 852 | 4,639 |
| Falto, Lord of Thunder | postorms | 12 | 305,000 | 129,000 | 1,137 | 111 |
| Relv the Mysterious | postorms | 12 | 305,000 | 259,000 | 1,481 | 3,391 |
| Ston\`Ruak, Ancient of the Trees | postorms | 12 | 305,000 | 284,000 | 1,481 | 2,962 |
| Rallos Zek | potactics | 24 | 750,000 | 564,000 | 1,072 | 1,356 |
| Rallos Zek the Warlord | potactics | 24 | 1,050,000 | 331,000 | 1,072 | 370 |
| Tallon Zek | potactics | 24 | 440,000 | 107,000 | 955 | 382 |
| Tallon Zek | potactics | 24 | 440,000 | 164,000 | 955 | 573 |
| Vallon Zek | potactics | 24 | 84,000 | 414,000 | 842 | 1,333 |
| Vallon Zek | potactics | 24 | 225,000 | 550,000 | 1,053 | 985 |
| Vallon Zek | potactics | 24 | 175,000 | 529,000 | 955 | 967 |
| Anar of Water | potimeb | 12 | 250,000 | 567,000 | 1,150 | 5,391 |
| Avatar of the Elements | potimeb | 24 | 700,000 | 773,000 | 1,842 | 1,274 |
| Bertoxxulous | potimeb | 24 | 1,700,000 | 312,000 | 1,600 | 614 |
| Cazic Thule | potimeb | 24 | 1,700,000 | 96,900 | 1,458 | 303 |
| Innoruuk | potimeb | 24 | 1,700,000 | 414,000 | 2,106 | 1,474 |
| Quarm | potimeb | 24 | 1,700,000 | 875,000 | 3,800 | 8,267 |
| Rallos Zek | potimeb | 24 | 1,700,000 | 581,000 | 2,200 | 1,238 |
| Ralthos Enrok | potimeb | 12 | 250,000 | 409,000 | 1,150 | 4,312 |
| Saryrn | potimeb | 24 | 1,400,000 | 721,000 | 1,853 | 2,764 |
| Supernatural Guardian | potimeb | 24 | 580,000 | 983,000 | 1,842 | 5,721 |
| Tallon Zek | potimeb | 24 | 1,400,000 | 435,000 | 3,040 | 1,231 |
| Terlok of Earth | potimeb | 12 | 250,000 | 504,000 | 1,155 | 5,775 |
| Terris Thule | potimeb | 24 | 1,100,000 | 681,000 | 1,801 | 853 |
| Vallon Zek | potimeb | 24 | 1,400,000 | 802,000 | 3,000 | 3,852 |
| Maareq the Prophet | potorment | 24 | 850,000 | 773,000 | 1,379 | 4,866 |
| Salczek the Fleshgrinder | potorment | 12 | 288,000 | 270,000 | 935 | 4,383 |
| Saryrn | potorment | 24 | 850,000 | 459,000 | 573 | 736 |
| The Acolyte of Affliction | potorment | 12 | 250,000 | 295,000 | 760 | 3,800 |
| The Keeper of Sorrows | potorment | 12 | 100,000 | 291,000 | 973 | 2,919 |
| Aerin\`Dar | povalor | 24 | 300,000 | 57,000 | 1,347 | 673 |
| Coirnav the Avatar of Water | powater | 24 | 3,000,000 | 101,000 | 1,653 | 1,514 |
| Grioihin the Wise | powater | 24 | 550,000 | 412,000 | 1,662 | 1,239 |
| Hydrotha | powater | 24 | 650,000 | 533,000 | 2,017 | 5,496 |
| Krziik the Mighty | powater | 24 | 900,000 | 468,000 | 2,166 | 4,548 |
| Nrinda of Ice | powater | 24 | 2,000,000 | 857,000 | 1,652 | 5,504 |
| Ofossaa the Enlightened | powater | 24 | 800,000 | 276,000 | 1,832 | 430 |
| Pwelon of Vapor | powater | 24 | 2,000,000 | 912,000 | 1,373 | 5,504 |
| Vamuil of Water | powater | 24 | 2,000,000 | 1,000,000 | 1,264 | 5,504 |
| Arlyxir | solrotower | 24 | 750,000 | 269,000 | 1,030 | 1,179 |
| Galremos | solrotower | 12 | 265,000 | 180,000 | 583 | 546 |
| Grezou | solrotower | 12 | 260,000 | 191,000 | 843 | 2,529 |
| Guardian of Dresolik | solrotower | 12 | 285,000 | 366,000 | 770 | 4,872 |
| Instadis | solrotower | 12 | 285,000 | 258,000 | 843 | 2,260 |
| Jiva | solrotower | 24 | 700,000 | 517,000 | 1,030 | 677 |
| Naelizar | solrotower | 12 | 315,000 | 259,000 | 843 | 2,324 |
| Rizlona | solrotower | 24 | 300,000 | 397,000 | 843 | 577 |
| Rizlona | solrotower | 24 | 600,000 | 469,000 | 1,515 | 1,136 |
| Solusek Ro | solrotower | 24 | 850,000 | 165,000 | 1,913 | 334 |
| The Protector of Dresolik | solrotower | 24 | 800,000 | 578,000 | 1,030 | 5,171 |
| Xuzl | solrotower | 24 | 600,000 | 563,000 | 1,030 | 5,158 |
| Zrexul | solrotower | 12 | 250,000 | 213,000 | 843 | 1,981 |
| Terrorantula | sro | 24 | 32,000 (made up) | 80,000 | 220 (made up) | 98 |
