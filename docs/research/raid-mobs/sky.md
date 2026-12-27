# Plane of Sky

Opened 20 January 2000. No player's levitation worked there from February 2000 (patch; newsgroup, 7 February 2000). Period posts on single bosses are few, so most values are TAKP's, checked against the spell file of 14 March 2000 and the 2006 guide. How each boss is called is in the [zone file](../zone-populations/zones/airplane/research.md).

All summon, need magical weapons and never flee.

| Boss | Id | Level | Hit points | Hits | Magic / cold / disease / fire / poison |
| --- | --- | --- | --- | --- | --- |
| Protector of Sky | 71059 | 55 | 21,400 | 62 to 290, 1.5 s | 190 / 175 / 165 / 175 / 160 |
| Gorgalosk | 71021 | 60 | 29,000 | 75 to 360, 1.8 s | 500 / 430 / 85 / 90 / 415 |
| Keeper of Souls | 71075 | 60 | 32,000 | 115 to 400, 1.8 s | 450 / 425 / 425 / 440 / 420 |
| The Spiroc Guardian | 71013 | 60 | 22,700 | 60 to 250, 1.8 s | 100 / 85 / 65 / 95 / 95 |
| The Spiroc Lord | 71012 | 63 | 32,000 | 92 to 320, 1.8 s | 435 / 435 / 420 / 435 / 420 |
| Bazzt Zzzt | 71072 | 63 | 32,000 | 204 to 850, 1.8 s | 435 each |
| Sister of the Spire | 71076 | 65 | 15,500 | 58 to 200, 0.8 s | 450 / 450 / 420 / 460 / 420 |
| Noble Dojorn | 71057 | 63 | 32,000 | 68 to 305, 1.8 s | 430 each |
| Overseer of Air | 71034 | 63 | 32,000 | 180 to 750, 1.8 s | 35 each, fire 40 |
| the Hand of Veeshan | 71060 | 63 | 32,000 | 105 to 865, 1.5 s | 450 / 445 / 420 / 415 / 420 |
| Eye of Veeshan | 71065 | 70 | 32,000 | 59 to 173, 1.6 s | 475 / 475 / 460 / 475 / 460 |

## Mechanics

| Boss | What it does | Evidence beyond TAKP | Confidence |
| --- | --- | --- | --- |
| Protector of Sky | WhirlBolt on 35% of melee rounds: root, 200 damage a tick for 2 ticks, lifts the target | file; 2006 guide | Medium |
| Gorgalosk | Does not attack first. Stone Breath on 40% of rounds: 12 s stun. Triple attack | file; guide. Post 15902 shows a player hailing it safely | Medium |
| Keeper of Souls | Death touch first, then every 45 s. Triple attack | guide. Post 17896 (April 2000): "on par with Innoruuk" | Medium |
| The Spiroc Guardian | Spiroc Thunder: 150 magic, every 12 s. Druid spells, heals itself. Darkness on 25% of rounds | file; guide | Medium |
| The Spiroc Lord | Death touch every 45 s. Greater Spiroc Thunder: 450, area 30, no resist, every 30 s. 20 s stun on 8% of rounds | file; guide | Medium |
| Bazzt Zzzt | Death touch every 45 s. Rotting Flesh every 35 s | file | Low |
| Sister of the Spire | Entomb in Ice: 1,000 and a 6 s stun, area 15, no resist, every 18 s. Death touch every 45 s | file; guide | Medium |
| Noble Dojorn | Efreeti Fire: 200, area 30, no resist, every 24 s. Soul Devour (500) on 5% of rounds. Triple attack, dual wields | Posts 13544, 17592, 17678 | High |
| Overseer of Air | Death touch every 45 s, Efreeti Fire, Soul Devour on 25%. Triple attack, dual wields | file; guide | Medium |
| the Hand of Veeshan | As the Overseer, without dual wield | file; guide | Medium |
| Eye of Veeshan | Death touch every 45 s. Soul Devour on 60% of rounds. Triple attack, dual wields | file; eqprogression | Medium |

Every one except the Protector, the Spiroc Guardian and the Spiroc Lord also **enrages** at low health and answers each frontal melee attack. TAKP and the 2006 guide say so, and no 2000 source mentions it, so this is marked later.

- **Conflict, Dojorn's fire:** post 13544 (24 January 2000) describes three ticks of over 270. The file of 14 March 2000 has one hit of 200. Built: the file.
- **Conflict, Dojorn's second weapon:** TAKP does not list dual wield. Posts of April 2000 say he fought with two of the weapons he carried. Built: dual wields.
- Post 13544: casters were "more or less unable to hit him", which fits 430 resistance.

## Conversations

| Part | Source | Confidence |
| --- | --- | --- |
| Killing Bazzt Zzzt brings a Sirran on island 6, and "I am one with the wall" said backward to him brings the Sister of the Spire | Allakhazam bestiary comment by Badiel, 15 October 2000 (`eq-archives`, `eqbeastiary.allakhazam.com/20010929112253`, zone 70); TAKP script | High, seven months after this version |
| Exact order of the words | The comment has "Llaw eht htiw eno ma i", with "IF I remember everything right". TAKP has "llaw eht htiw eno I ma" | Conflict. Built: both work |
| Where the Sister appears: -929, -1035, 1093 | TAKP script, which calls it the closest place it could find | Low |
| Sirran's two answers and his backward greeting | TAKP script `airplane/encounters/Sirran.lua` | Later source only |
| Gorgalosk can be hailed safely | eqbards post 15902, March 2000 | High |
| Gorgalosk's four lines, and that the last one starts the fight | TAKP script `airplane/Gorgalosk.lua` | Later source only |

No text of either conversation from 2000 was found in the newsgroups, mailing lists or saved web pages. The lines are copied from the scripts and none are made up. The player's clickable answers use the scripts' trigger words.
