# Raid tuning: 24 players at most

EverQuest built many raid bosses for 50 players and more. Here no boss needs more than 24, and small ones like Phinigel need 12. Health and damage are ours. EverQuest's own numbers stay beside them in the data, and nothing else about a boss is changed except the three rules below.

The numbers are the same in the open world, in [private copies](raid-copies.md) and on a server.

## What a boss expects

- **Level**: the highest of the boss's expansion, so 50, 60, 60, 60 and 65.
- **Players**: 24 or 12, a sensible mix of classes.
- **Gear of a starter raid**: good gear from ordinary creatures, at least five levels below the wearer. That holds for every boss that nothing stands in front of, also for those who are killed to get a key.
- **Gear behind a key**: the same, plus the drops of the bosses who had to die on the way. The list `after` in the data names them. Examples: the next island of the Plane of Sky, Veeshan's Peak after Trakanon, Sleeper's Tomb after its dragons, Vulak\`Aerr after the rest of the Temple of Veeshan, Vex Thal after the Emperor, the elemental planes after the gods who open them.
- **Never** the best gear there is, because that comes from the same bosses.

A raid in better gear, or one that stays out of area spells, has it easier. The [fight with both dragons in the Arena](dragon-flight.md) has rules of its own and is not tuned here.

## The fire giants, a raid for 12

They are ordinary creatures in the open part of Nagafen's Lair and stay so. In the private copy of their castle `RaidTuning.InCopy` makes them stronger, by the key of the copy (`giants`). The server and the game of each player do the same sum.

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

## Rules for every tuned boss

- **No stuns and no sleep.** A raid of 12 kept Phinigel stunned until he died. Most bosses were immune already. The exception is [Terrorantula](terrorantula.md): he can be stunned in the first ten seconds of a fight, as in EverQuest II.
- **Room to breathe.** The fear, stun, sleep, charm or silence of a boss's spell lasts 8 seconds at most, and for 16 seconds after it no other one takes hold on that player. The damage of the spell stays. Severilous used to hold a whole raid for 35 of the first 40 seconds, so a fight was either easy or lost, whatever his strength.
- **Spells follow the blows.** The damage of a boss's harmful spells is multiplied like its blows, also against pets. So is a damage shield. Death touches, and spells that work in percent, stay as they are.

- **No running home.** A boss that flees when it is nearly dead turns 36 m from its home. Before, it could run past the 60 m of its leash and come back with full health.

## What was not tried

- Every fight was one boss alone on open ground: no helpers, no waves, no walls, no scripts of the real zone. The real fights can be harder.
- Test players do not move out of area spells or switch gear for resistances. A practiced raid has it easier than the numbers say.
- The Rathe Council is many bosses at once, and the gods of the last phase of the Plane of Time only exist inside its script. Both still have EverQuest's strength.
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
| `sizes:tune:<part>/<parts>:<types or zones>` | Looks for health and damage until the raid wins three times in a row, in about the wanted time and with at most a fifth of it dead |
| `sizes:fair::<times>:<types or zones>` | Whether test players play by the rules: the same character with a player's engine and with a test player's, then a fight watched for revivals, reach, sight, mana and damage by class |

`BOT_TRACE=1` prints the fight every five seconds. Whoever falls stays down. The search sets health by the time and damage by the deaths, in smaller and smaller steps, because the same fight can go very differently twice.

`/summonraid small` brings the 11 test players for a fight of 12.

`RAID_SIZE_HARDER=1.2,1.1` adds a fifth to a boss's health and a tenth to its blows and spells. `RAID_SIZE_SLOW=4` makes a raid that is still learning: four times slower decisions, moments of doing nothing, and healers who do not know what the others cast.

## The numbers

255 bosses: 163 for 24 players and 92 for 12. Every one was found by test raids of that size, on open ground.

### Classic

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Bazzt Zzzt | airplane | 24 | 32,000 | 20,000 | 850 | 425 |
| Eye of Veeshan | airplane | 24 | 32,000 | 14,105 | 173 | 86 |
| Gorgalosk | airplane | 12 | 29,000 | 18,969 | 360 | 576 |
| Keeper of Souls | airplane | 24 | 32,000 | 32,000 | 400 | 400 |
| Noble Dojorn | airplane | 12 | 32,000 | 7,563 | 305 | 154 |
| Overseer of Air | airplane | 24 | 32,000 | 20,000 | 750 | 375 |
| Protector of Sky | airplane | 12 | 21,400 | 20,330 | 290 | 482 |
| Sister of the Spire | airplane | 12 | 15,500 | 4,052 | 200 | 48 |
| The Spiroc Guardian | airplane | 12 | 22,700 | 22,700 | 250 | 400 |
| The Spiroc Lord | airplane | 24 | 32,000 | 19,000 | 320 | 160 |
| the Hand of Veeshan | airplane | 24 | 32,000 | 20,000 | 865 | 333 |
| Cazic Thule | fearplane | 24 | 32,000 | 36,539 | 425 | 212 |
| Dread | fearplane | 12 | 15,616 | 26,795 | 325 | 650 |
| Fright | fearplane | 12 | 14,325 | 24,722 | 325 | 650 |
| Terror | fearplane | 12 | 16,971 | 24,984 | 325 | 650 |
| a dracoliche | fearplane | 12 | 31,999 | 12,591 | 178 | 165 |
| Innoruuk | hateplane | 24 | 32,000 | 21,729 | 425 | 212 |
| Maestro of Rancor | hateplane | 12 | 32,000 | 7,407 | 255 | 219 |
| Master Yael | hole | 24 | 32,000 | 56,279 | 161 | 161 |
| Phinigel Autropos | kedge | 12 | 9,550 | 32,462 | 152 | 218 |
| Lady Vox | permafrost | 24 | 32,000 | 14,055 | 205 | 57 |
| Lord Nagafen | soldungb | 24 | 32,000 | 20,000 | 225 | 103 |
| Terrorantula | sro | 24 | 32,000 (made up) | 80,000 | 220 (made up) | 98 |

### Kunark

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Ixiblat Fer | burningwood | 12 | 32,000 | 67,024 | 575 | 450 |
| Overking Bathezid | chardok | 24 | 32,000 | 181,404 | 320 | 266 |
| Brother Balatin | dreadlands | 12 | 32,000 | 111,056 | 160 | 320 |
| Gorenaire | dreadlands | 24 | 32,000 | 68,399 | 520 | 627 |
| Veltar | dreadlands | 12 | 45,000 | 110,264 | 204 | 408 |
| Severilous | emeraldjungle | 24 | 32,000 | 71,043 | 520 | 182 |
| The Spirit of Rage | emeraldjungle | 12 | 55,000 | 145,722 | 225 | 450 |
| Oracle Vauris | fieldofbone | 12 | 32,000 | 52,692 | 335 | 335 |
| Quegmor O\`Cranic | firiona | 12 | 32,000 | 52,475 | 287 | 574 |
| Venril Sathir | karnor | 12 | 18,275 | 28,114 | 330 | 158 |
| Xenevorash | lakeofillomen | 12 | 32,000 | 44,281 | 215 | 380 |
| Trakanon | sebilis | 24 | 32,000 | 89,479 | 630 | 394 |
| Talendor | skyfire | 24 | 32,000 | 92,704 | 520 | 391 |
| Zordakalicus Ragefire | skyfire | 12 | 32,000 | 52,912 | 315 | 200 |
| The Spirit of Sorrow | swampofnohope | 12 | 50,000 | 111,571 | 225 | 450 |
| Ulump Pujluk | swampofnohope | 12 | 32,000 | 65,515 | 225 | 450 |
| Faydedar | timorous | 12 | 32,000 | 40,477 | 225 | 166 |
| Grandmaster Rinmark | timorous | 12 | 32,000 | 56,985 | 153 | 306 |
| Emperor Ganak | trakanon | 12 | 32,000 | 101,545 | 284 | 568 |
| Druushk | veeshan | 24 | 32,000 | 59,054 | 765 | 188 |
| Hoshkar | veeshan | 24 | 32,000 | 82,739 | 765 | 650 |
| Nexona | veeshan | 24 | 32,000 | 67,087 | 765 | 243 |
| Phara Dar | veeshan | 24 | 32,000 | 45,000 | 765 | 229 |
| Silverwing | veeshan | 24 | 32,000 | 56,373 | 765 | 399 |
| Xygoz | veeshan | 24 | 32,000 | 97,769 | 765 | 1,530 |

### Velious

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Kelorek\`Dar | cobaltscar | 12 | 100,000 | 30,985 | 219 | 289 |
| Narandi the Wretched | greatdivide | 24 | 150,000 | 112,814 | 480 | 960 |
| Ail the Elder | growthplane | 12 | 225,000 | 43,550 | 700 | 647 |
| Fayl Everstrong | growthplane | 12 | 150,000 | 81,817 | 700 | 1,400 |
| Guardian of Takish | growthplane | 12 | 200,000 | 47,789 | 177 | 354 |
| Guardian of Tunare | growthplane | 12 | 310,000 | 131,735 | 202 | 404 |
| Guardian of Tunare | growthplane | 12 | 310,000 | 49,224 | 202 | 222 |
| Rumbleroot | growthplane | 12 | 193,000 | 57,842 | 700 | 914 |
| Treah Greenroot | growthplane | 12 | 191,000 | 112,828 | 700 | 1,400 |
| Tunare | growthplane | 24 | 500,000 | 124,476 | 925 | 715 |
| Lodizal | iceclad | 12 | 40,561 | 87,347 | 300 | 600 |
| Derakor the Vindicator | kael | 24 | 180,000 | 180,000 | 700 | 1,400 |
| King Tormax | kael | 24 | 450,000 | 228,948 | 575 | 1,150 |
| The Avatar of War | kael | 24 | 850,000 | 244,019 | 1,154 | 1,357 |
| The Idol of Rallos Zek | kael | 24 | 650,000 | 234,650 | 1,100 | 1,046 |
| The Statue of Rallos Zek | kael | 24 | 400,000 | 229,035 | 1,100 | 1,813 |
| Bristlebane | mischiefplane | 24 | 1,000,000 | 294,774 | 505 | 1,010 |
| Spirit of Garzicor | necropolis | 12 | 150,000 | 39,899 | 350 | 448 |
| Zlandicar | necropolis | 24 | 110,000 | 45,705 | 315 | 43 |
| Lord Yelinak | skyshrine | 24 | 500,000 | 190,000 | 600 | 667 |
| The Seer | skyshrine | 12 | 150,000 | 63,767 | 293 | 468 |
| Hraashna the Warder | sleeper | 24 | 200,000 | 70,000 | 509 | 168 |
| Master of the Guard | sleeper | 12 | 100,000 | 56,840 | 432 | 864 |
| Nanzata the Warder | sleeper | 24 | 200,000 | 81,099 | 442 | 232 |
| The Final Arbiter | sleeper | 24 | 200,000 | 200,000 | 460 | 920 |
| The Progenitor | sleeper | 12 | 150,000 | 66,592 | 502 | 1,004 |
| Tukaarak the Warder | sleeper | 24 | 200,000 | 200,000 | 405 | 810 |
| Ventani the Warder | sleeper | 24 | 200,000 | 94,526 | 415 | 398 |
| Aaryonar | templeveeshan | 24 | 400,000 | 67,448 | 900 | 450 |
| Beldion Icewind | templeveeshan | 12 | 120,000 | 45,755 | 700 | 700 |
| Casalen | templeveeshan | 12 | 120,000 | 81,905 | 525 | 1,050 |
| Cekenar | templeveeshan | 24 | 500,000 | 84,729 | 700 | 647 |
| Cyndor Lightningfang | templeveeshan | 12 | 120,000 | 32,437 | 700 | 793 |
| Dagarn the Destroyer | templeveeshan | 24 | 300,000 | 83,526 | 754 | 365 |
| Dozekar the Cursed | templeveeshan | 24 | 350,000 | 79,346 | 900 | 504 |
| Eashen of the Sky | templeveeshan | 24 | 250,000 | 113,636 | 750 | 422 |
| Essedera | templeveeshan | 12 | 120,000 | 90,452 | 525 | 1,050 |
| Gozzrem | templeveeshan | 24 | 300,000 | 21,334 | 480 | 243 |
| Grozzmel | templeveeshan | 12 | 120,000 | 88,909 | 525 | 1,050 |
| Ikatiar the Venom | templeveeshan | 24 | 250,000 | 250,000 | 750 | 1,500 |
| Jorlleag | templeveeshan | 24 | 220,000 | 90,250 | 925 | 453 |
| Kalkar of the Maelstrom | templeveeshan | 12 | 120,000 | 66,106 | 700 | 823 |
| Krigara | templeveeshan | 12 | 120,000 | 87,762 | 525 | 1,050 |
| Lady Mirenilla | templeveeshan | 24 | 380,000 | 87,170 | 950 | 1,026 |
| Lady Nevederia | templeveeshan | 24 | 550,000 | 214,222 | 900 | 765 |
| Lendiniara the Keeper | templeveeshan | 24 | 250,000 | 44,629 | 660 | 455 |
| Lepethida | templeveeshan | 12 | 120,000 | 87,537 | 525 | 1,050 |
| Lord Feshlak | templeveeshan | 24 | 400,000 | 83,136 | 960 | 554 |
| Lord Koi\`Doken | templeveeshan | 24 | 600,000 | 105,344 | 690 | 411 |
| Lord Kreizenn | templeveeshan | 24 | 350,000 | 100,533 | 950 | 816 |
| Lord Vyemm | templeveeshan | 24 | 350,000 | 57,735 | 1,200 | 1,671 |
| Malteor Flamecaller | templeveeshan | 12 | 120,000 | 70,470 | 700 | 595 |
| Midayor | templeveeshan | 12 | 120,000 | 91,432 | 525 | 1,050 |
| Quellod Earthspirit | templeveeshan | 12 | 120,000 | 57,786 | 700 | 1,354 |
| Rarthek the Swiftclaw | templeveeshan | 24 | 200,000 | 200,000 | 454 | 908 |
| Sevalak | templeveeshan | 12 | 95,000 | 26,803 | 950 | 510 |
| Tavekalem | templeveeshan | 12 | 120,000 | 80,389 | 525 | 1,050 |
| Telkorenar | templeveeshan | 24 | 300,000 | 72,899 | 480 | 549 |
| The Herald of Vulak\`Aerr | templeveeshan | 24 | 300,000 | 163,449 | 854 | 1,040 |
| Vethrol the Skycaller | templeveeshan | 24 | 200,000 | 134,041 | 900 | 938 |
| Vulak\`Aerr | templeveeshan | 24 | 900,000 | 360,000 | 954 | 954 |
| Vyldin Flamereaver | templeveeshan | 12 | 120,000 | 62,191 | 700 | 618 |
| Ymmeln | templeveeshan | 12 | 120,000 | 90,695 | 525 | 1,050 |
| Yrrindor Emerald Claw | templeveeshan | 12 | 120,000 | 55,741 | 700 | 1,164 |
| Zlexak | templeveeshan | 12 | 100,000 | 45,504 | 595 | 415 |
| Zruk the Lifestealer | templeveeshan | 24 | 200,000 | 135,837 | 775 | 577 |
| Zyerek Onyxblood | templeveeshan | 12 | 120,000 | 67,601 | 700 | 1,078 |
| Dain Frostreaver IV | thurgadinb | 24 | 400,000 | 217,240 | 350 | 700 |
| Velketor the Sorcerer | velketor | 24 | 200,000 | 200,000 | 850 | 850 |
| Wuoshi | wakening | 12 | 46,000 | 20,393 | 520 | 252 |
| Klandicar | westwastes | 24 | 97,750 | 51,557 | 540 | 287 |
| Sontalak | westwastes | 24 | 97,500 | 55,996 | 425 | 133 |

### Luclin

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Archmage Gorraferg | acrylia | 24 | 600,000 | 229,980 | 650 | 800 |
| Foreman Gworknop | acrylia | 24 | 700,000 | 206,828 | 750 | 580 |
| Witchdoctor Gnorgtarg | acrylia | 24 | 700,000 | 117,953 | 524 | 521 |
| Shei Vinitras | akheva | 24 | 650,000 | 247,000 | 700 | 437 |
| The Insanity Crawler | akheva | 12 | 150,000 | 38,211 | 400 | 154 |
| The Itraer Vius | akheva | 24 | 600,000 | 143,337 | 600 | 304 |
| The Va\`Dyn | akheva | 12 | 250,000 | 90,649 | 525 | 975 |
| Grieg Veneficus | griegsend | 24 | 325,000 | 152,373 | 427 | 458 |
| King Raja Kerrath | sharvahl | 12 | 150,000 | 85,114 | 449 | 898 |
| Lord Inquisitor Seru | sseru | 24 | 1,025,000 | 122,774 | 771 | 461 |
| Praesertum Bikun | sseru | 12 | 200,000 | 78,403 | 500 | 1,000 |
| Praesertum Matpa | sseru | 12 | 150,000 | 65,048 | 418 | 836 |
| Praesertum Rhugol | sseru | 12 | 200,000 | 89,159 | 500 | 1,000 |
| Praesertum Vantorus | sseru | 12 | 250,000 | 100,000 | 510 | 1,020 |
| Advisor Zekuzh | ssratemple | 12 | 150,000 | 70,176 | 410 | 483 |
| Arbiter Korazhk | ssratemple | 12 | 150,000 | 105,038 | 510 | 1,020 |
| Arch Lich Rhag\`Zadune | ssratemple | 24 | 825,000 | 176,537 | 664 | 753 |
| Blood of Ssraeshza | ssratemple | 12 | 200,000 | 95,581 | 550 | 1,100 |
| Emperor Ssraeshza | ssratemple | 24 | 1,250,000 | 314,990 | 904 | 904 |
| General Kizuhx | ssratemple | 12 | 150,000 | 101,721 | 510 | 1,020 |
| High Priest of Ssraeshza | ssratemple | 24 | 930,000 | 158,084 | 722 | 851 |
| Rhag\`Mozdezh | ssratemple | 12 | 200,000 | 57,976 | 574 | 540 |
| Rhag\`Zhezum | ssratemple | 12 | 200,000 | 92,580 | 310 | 620 |
| Ssraeshzian Blood Golem | ssratemple | 12 | 200,000 | 91,451 | 550 | 1,100 |
| Vyzh\`dra the Banished | ssratemple | 24 | 450,000 | 94,687 | 624 | 195 |
| Vyzh\`dra the Cursed | ssratemple | 24 | 900,000 | 89,946 | 588 | 282 |
| Vyzh\`dra the Exiled | ssratemple | 24 | 450,000 | 88,799 | 624 | 424 |
| Xerkizh The Creator | ssratemple | 24 | 800,000 | 94,449 | 674 | 786 |
| A burrower parasite | thedeep | 24 | 850,000 | 214,039 | 1,100 | 2,200 |
| Thought Horror Overfiend | thedeep | 24 | 800,000 | 304,000 | 788 | 910 |
| Doomshade | umbral | 24 | 350,000 | 248,154 | 420 | 840 |
| Zelnithak | umbral | 24 | 251,000 | 251,000 | 400 | 800 |
| Aten Ha Ra | vexthal | 24 | 1,900,000 | 760,000 | 1,054 | 2,108 |
| Diabo Xi Va | vexthal | 24 | 1,050,000 | 623,620 | 654 | 1,308 |
| Diabo Xi Va Temariel | vexthal | 24 | 1,700,000 | 720,514 | 1,400 | 2,800 |
| Diabo Xi Xin | vexthal | 24 | 1,100,000 | 622,543 | 1,200 | 2,400 |
| Diabo Xi Xin Thall | vexthal | 24 | 1,500,000 | 833,272 | 750 | 1,500 |
| Kaas Thox Xi Ans Dyek | vexthal | 24 | 1,200,000 | 732,356 | 650 | 1,300 |
| Kaas Thox Xi Aten Ha Ra | vexthal | 24 | 1,900,000 | 274,149 | 1,650 | 981 |
| Thall Va Kelun | vexthal | 24 | 1,800,000 | 748,383 | 1,000 | 2,000 |
| Thall Va Xakra | vexthal | 24 | 900,000 | 542,057 | 950 | 1,900 |
| Thall Xundraux Diabo | vexthal | 24 | 1,400,000 | 669,415 | 654 | 1,308 |
| Va Dyn Khar | vexthal | 24 | 600,000 | 600,000 | 450 | 900 |
| Va Xi Aten Ha Ra | vexthal | 24 | 1,600,000 | 191,048 | 1,254 | 608 |

### Planes of Power

| Boss | Zone | Players | Health in EverQuest | Health here | Highest blow in EverQuest | Highest blow here |
| --- | --- | --- | --- | --- | --- | --- |
| Agnarr the Storm Lord | bothunder | 24 | 1,050,000 | 215,548 | 1,406 | 608 |
| Auliffe Chaoswind | bothunder | 12 | 300,000 | 51,466 | 876 | 965 |
| Brynju Thunderclap | bothunder | 12 | 330,000 | 68,028 | 876 | 201 |
| Eindride Icestorm | bothunder | 12 | 300,000 | 76,934 | 876 | 526 |
| Emmerik Skyfury | bothunder | 24 | 640,000 | 88,747 | 1,053 | 571 |
| Evynd Firestorm | bothunder | 24 | 460,000 | 206,001 | 928 | 232 |
| Kuanbyr Hailstorm | bothunder | 12 | 330,000 | 80,448 | 876 | 450 |
| Bertoxxulous | codecay | 24 | 600,000 | 316,113 | 1,957 | 1,933 |
| Carprin Deatharn | codecay | 24 | 1,000,000 | 203,639 | 1,221 | 470 |
| Rydda\`Dar | hohonora | 24 | 500,000 | 115,469 | 2,060 | 1,030 |
| Lord Mithaniel Marr | hohonorb | 24 | 1,200,000 | 411,600 | 2,096 | 511 |
| Ralthazor, Champion of Marr | hohonorb | 24 | 275,000 | 275,000 | 1,600 | 2,560 |
| Terris Thule | nightmareb | 24 | 450,000 | 249,248 | 977 | 1,140 |
| Avatar of Dust | poair | 24 | 750,000 | 231,322 | 2,060 | 889 |
| Avatar of Mist | poair | 24 | 750,000 | 213,736 | 2,060 | 331 |
| Avatar of Smoke | poair | 24 | 750,000 | 260,337 | 2,060 | 2,130 |
| Avatar of Wind | poair | 24 | 750,000 | 298,911 | 2,060 | 3,524 |
| Baltaldor the Cursed | poair | 24 | 265,000 | 226,351 | 1,462 | 826 |
| Chamberlain Escalardian | poair | 24 | 300,000 | 541,580 | 1,686 | 1,908 |
| Gakamenial Fir\`Disralsi | poair | 24 | 265,000 | 245,541 | 1,462 | 309 |
| Melernil Faal\`Armanna | poair | 24 | 550,000 | 302,439 | 1,910 | 909 |
| Muzlakh the Chosen | poair | 24 | 1,100,000 | 751,091 | 1,910 | 3,149 |
| Pherlondien Clawpike | poair | 24 | 550,000 | 550,000 | 1,764 | 2,822 |
| Queen Silandria | poair | 24 | 280,000 | 654,033 | 1,540 | 1,540 |
| Rinturion Windblade | poair | 24 | 306,000 | 612,091 | 1,686 | 3,372 |
| Xegony the Queen of Air | poair | 24 | 1,500,000 | 155,632 | 2,440 | 1,659 |
| Grummus | podisease | 24 | 500,000 | 255,034 | 1,179 | 672 |
| Derugoak Bloodwalker | poeartha | 24 | 600,000 | 208,817 | 1,910 | 773 |
| Peregrin Rockskull | poeartha | 24 | 600,000 | 600,000 | 1,910 | 1,910 |
| Tantisala Jaggedtooth | poeartha | 24 | 600,000 | 400,418 | 1,910 | 1,896 |
| Avatar of Earth | poearthb | 24 | 500,000 | 500,000 | 1,958 | 1,396 |
| War Chieftan Awisano | poearthb | 24 | 400,000 | 165,333 | 1,866 | 1,220 |
| War Chieftan Birak | poearthb | 24 | 350,000 | 166,250 | 2,253 | 1,554 |
| War Chieftan Galronar | poearthb | 24 | 300,000 | 166,667 | 2,060 | 1,400 |
| Arch Mage Yozanni | pofire | 24 | 800,000 | 108,023 | 2,968 | 934 |
| Babnoxis the Spider Queen | pofire | 24 | 625,000 | 247,396 | 2,107 | 739 |
| Blazzax the Omnifiend | pofire | 24 | 850,000 | 159,579 | 3,540 | 1,770 |
| Criare Sunmane | pofire | 24 | 625,000 | 466,432 | 2,317 | 4,634 |
| Fennin Ro the Tyrant of Fire | pofire | 24 | 1,000,000 | 158,152 | 1,962 | 1,026 |
| General Druav Flamesinger | pofire | 24 | 600,000 | 519,170 | 2,264 | 1,340 |
| General Reparm | pofire | 24 | 850,000 | 152,183 | 3,174 | 993 |
| Jaxoliz Dawneyes | pofire | 24 | 625,000 | 420,960 | 2,698 | 5,396 |
| Magmaton | pofire | 24 | 800,000 | 560,000 | 2,929 | 1,830 |
| Pyronis | pofire | 24 | 650,000 | 189,143 | 2,650 | 3,800 |
| Quavonis Firetail | pofire | 24 | 825,000 | 330,000 | 3,300 | 3,290 |
| Manaetic Behemoth | poinnovation | 24 | 150,000 | 309,564 | 843 | 991 |
| The Seventh Hammer | pojustice | 24 | 1,080,000 | 490,297 | 1,240 | 1,054 |
| Vhaksiz the Shade | ponightmare | 12 | 300,000 | 117,482 | 1,184 | 1,774 |
| Dolshak the Ornery | postorms | 12 | 305,000 | 221,990 | 852 | 1,704 |
| Falto, Lord of Thunder | postorms | 12 | 305,000 | 72,840 | 1,137 | 170 |
| Relv the Mysterious | postorms | 12 | 305,000 | 182,514 | 1,481 | 2,962 |
| Ston\`Ruak, Ancient of the Trees | postorms | 12 | 305,000 | 181,244 | 1,481 | 2,962 |
| Rallos Zek the Warlord | potactics | 24 | 1,050,000 | 210,393 | 1,072 | 457 |
| Tallon Zek | potactics | 24 | 440,000 | 200,000 | 955 | 477 |
| Vallon Zek | potactics | 24 | 84,000 | 352,209 | 842 | 1,247 |
| Anar of Water | potimeb | 12 | 250,000 | 250,000 | 1,150 | 2,300 |
| Avatar of the Elements | potimeb | 24 | 700,000 | 440,861 | 1,842 | 862 |
| Quarm | potimeb | 24 | 1,700,000 | 914,032 | 3,800 | 7,600 |
| Ralthos Enrok | potimeb | 12 | 250,000 | 250,000 | 1,150 | 2,300 |
| Saryrn | potimeb | 24 | 1,400,000 | 297,633 | 1,853 | 3,170 |
| Supernatural Guardian | potimeb | 24 | 580,000 | 911,671 | 1,842 | 3,684 |
| Tallon Zek | potimeb | 24 | 1,400,000 | 326,667 | 3,040 | 1,331 |
| Terlok of Earth | potimeb | 12 | 250,000 | 250,000 | 1,155 | 2,310 |
| Terris Thule | potimeb | 24 | 1,100,000 | 306,667 | 1,801 | 453 |
| Vallon Zek | potimeb | 24 | 1,400,000 | 1,119,180 | 3,000 | 2,097 |
| Maareq the Prophet | potorment | 24 | 850,000 | 620,052 | 1,379 | 2,758 |
| Salczek the Fleshgrinder | potorment | 12 | 288,000 | 167,490 | 935 | 1,496 |
| Saryrn | potorment | 24 | 850,000 | 528,743 | 573 | 549 |
| The Acolyte of Affliction | potorment | 12 | 250,000 | 182,916 | 760 | 1,520 |
| The Keeper of Sorrows | potorment | 12 | 100,000 | 177,269 | 973 | 1,946 |
| Aerin\`Dar | povalor | 24 | 300,000 | 166,667 | 1,347 | 673 |
| Coirnav the Avatar of Water | powater | 24 | 3,000,000 | 171,586 | 1,653 | 1,033 |
| Grioihin the Wise | powater | 24 | 550,000 | 237,500 | 1,662 | 1,941 |
| Hydrotha | powater | 24 | 650,000 | 650,000 | 2,017 | 3,227 |
| Krziik the Mighty | powater | 24 | 900,000 | 468,065 | 2,166 | 2,911 |
| Nrinda of Ice | powater | 24 | 2,000,000 | 820,054 | 1,652 | 3,304 |
| Ofossaa the Enlightened | powater | 24 | 800,000 | 143,314 | 1,832 | 573 |
| Pwelon of Vapor | powater | 24 | 2,000,000 | 846,044 | 1,373 | 2,746 |
| Vamuil of Water | powater | 24 | 2,000,000 | 834,409 | 1,264 | 2,528 |
| Arlyxir | solrotower | 24 | 750,000 | 260,337 | 1,030 | 1,054 |
| Galremos | solrotower | 12 | 265,000 | 97,412 | 583 | 1,166 |
| Grezou | solrotower | 12 | 260,000 | 161,467 | 843 | 1,686 |
| Guardian of Dresolik | solrotower | 12 | 285,000 | 210,884 | 770 | 1,540 |
| Instadis | solrotower | 12 | 285,000 | 182,941 | 843 | 1,686 |
| Jiva | solrotower | 24 | 700,000 | 217,108 | 1,030 | 1,085 |
| Naelizar | solrotower | 12 | 315,000 | 209,960 | 843 | 1,686 |
| Rizlona | solrotower | 24 | 300,000 | 258,222 | 843 | 779 |
| Solusek Ro | solrotower | 24 | 850,000 | 98,034 | 1,913 | 483 |
| The Protector of Dresolik | solrotower | 24 | 800,000 | 553,542 | 1,030 | 2,060 |
| Xuzl | solrotower | 24 | 600,000 | 600,000 | 1,030 | 2,060 |
| Zrexul | solrotower | 12 | 250,000 | 115,961 | 843 | 1,492 |
