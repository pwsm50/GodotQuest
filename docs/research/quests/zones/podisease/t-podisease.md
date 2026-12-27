# Plane of Disease · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Planar Projection](#t02860) · [An Arachnae Maleveler](#t02861) · [An Arachnae Serioun](#t02862) · [Aramin the Spider Guardian](#t02858) · [Grimror Plaguebringer](#t02863) · [Grummus](#t02859) · [player](#t02865) · [Ratboss](#t02864) · [script init](#t02866)

## T02860

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/A_Planar_Projection.lua)

NPC candidates 200269, 205156, 207317, 208207, 212420, 214322, 214323, 214324, 218398, 220025, 221042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 54 | e.timer == "depop" | depop |
| event\_say · 62>64>66>67 | ClientCanFlag(player) and flags \<= FLAG\_LIMIT → e.message:findi("hail") → qglobals.fuirstel → qglobals.fuirstel == "1" | [L68 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/A_Planar_Projection.lua#L68) Milyk, Fuirstel's, recognize, envelops, echoing, etheric, energy · request • [L70 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/A_Planar_Projection.lua#L70) character, received, flag • set\_global "fuirstel", "2", 5, "F" |
| event\_say · 62>64>66>67>73 | ClientCanFlag(player) and flags \<= FLAG\_LIMIT → e.message:findi("hail") → qglobals.fuirstel → qglobals.fuirstel == "1" → qglobals.cl\_grummus | delete\_global "cl\_grummus" |
| event\_say · 62>64>77>78 | ClientCanFlag(player) and flags \<= FLAG\_LIMIT → e.message:findi("hail") → otherwise → not qglobals.cl\_grummus | [L79 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/A_Planar_Projection.lua#L79) Planar, Projection, Grummus, Bertoxxulous, Deep, Push, bertoxxulous', pestilence, decaying, consume, travels · directions • [L81 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/A_Planar_Projection.lua#L81) checklist, received, flag • set\_global "cl\_grummus", "1", 5, "F" |
| event\_say · 62>64>86 | ClientCanFlag(player) and flags \<= FLAG\_LIMIT → e.message:findi("hail") → not qglobals.grummus | set\_global "grummus", "1", 5, "F" |

## T02861

**An Arachnae Maleveler** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/An_Arachnae_Maleveler.lua)

NPC candidates 205157

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 14 | e.timer == "depop" | depop |

## T02862

**An Arachnae Serioun** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/An_Arachnae_Serioun.lua)

NPC candidates 205158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 14 | e.timer == "depop" | depop |

## T02858

**Aramin the Spider Guardian** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/%23Aramin_the_Spider_Guardian.lua)

NPC candidates 205095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 t, 0, 0, x, y, z, 0 |

## T02863

**Grimror Plaguebringer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/Grimror_Plaguebringer.lua)

NPC candidates 205000

**Inputs** · hail / stuff / big plan / help Grimror / dem tings

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/Grimror_Plaguebringer.lua#L16) Grimror, Gots, stuffs, talk |
| event\_say · 17 | e.message:findi("stuff") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/Grimror_Plaguebringer.lua#L18) Zulort, Him, alchemy, gadder, stuffs, travel, lots · directions |
| event\_say · 19 | e.message:findi("big plan") | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/Grimror_Plaguebringer.lua#L20) Grimror, secrets, laughs, secret, gonna, keep · question |
| event\_say · 21 | e.message:findi("help Grimror") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/Grimror_Plaguebringer.lua#L22) Dat • [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/Grimror_Plaguebringer.lua#L23) Grimror, finushed, getting, compon, gonna, tings · question |
| event\_say · 24 | e.message:findi("dem tings") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/Grimror_Plaguebringer.lua#L25) Grimror, Bile, Keel, Dere, Yuuz, moss-skeeterz, anyting, buggiez, freends, wurmiez · request |
| event\_trade · - | — | [L31 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/Grimror_Plaguebringer.lua#L31) Grimror, Dis, thupeed, four |
| event\_trade · 33 | Sengian Larvae Flesh #9290 + Generian Larvae Flesh #9291 + Scaevian Larvae Flesh #9292 + Harrion Larvae Flesh #9293 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/Grimror_Plaguebringer.lua#L34) Yuuz, Grimror, Krypt, Deekay, Dunt, Dere, Bertoshulus, Grummus, Him, Dat, Guud, information, carefuul, anyting • QuestReward Bangle of Disease Warding #9294 · exp 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02859

**Grummus** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/%23Grummus.lua)

NPC candidates 205091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |

## T02865

**player** · quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_zone · 2 | e.zone\_id == 200 and NPC:HasZoneFlag(200) == false and eq.get\_qglobals(NPC).grummus | SetZoneFlag 200 |

## T02864

**Ratboss** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/encounters/Ratboss.lua)

NPC candidates 205134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RatbossCombatEvent · 10>12 | e.joined → not eventActive | spawn2 A\_gargantuan\_arachnae · SPIDER\_TYPE, 0, 0, 96, -3384, -214.25, 174 • spawn2 A\_gargantuan\_arachnae · SPIDER\_TYPE, 0, 0, -539, -3482, -257, 80 • set\_timer "cronies", 1000 • set\_timer "youth", 150000 • set\_timer "reset", 1200000 |
| RatbossDeathEvent · - | — | ResetEvent ResetEvent |
| RatbossTimerEvent · 34 | e.timer == "reset" | ResetEvent ResetEvent |
| RatbossTimerEvent · 38 | e.timer == "cronies" | set\_timer "cronies", 290000 • spawn2 a\_bubonian\_cronie · CRONIE\_TYPE, 22, 0, 96, -3384, -214.119, 0 • spawn2 a\_bubonian\_cronie · CRONIE\_TYPE, 22, 0, 113, -3377, -217.625, 0 |
| RatbossTimerEvent · 44 | e.timer == "youth" | set\_timer "youth", 360000 • spawn2 A\_bubonian\_youth · YOUTH\_TYPE, 22, 0, NPC.X + math.random(-5, 5), NPC.Y + math.random(-5, 5), NPC.Z, 0 |
| ResetEvent · - | — | stop\_timer "cronies" |
| ResetEvent · - | — | stop\_timer "youth" |
| ResetEvent · - | — | stop\_timer "reset" |
| ResetEvent · - | — | depop\_all SPIDER\_TYPE |
| TrashEventSpawn · - | — | set\_timer "depop", 300000 |
| TrashEventTimer · 79 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Ratboss" Event.combat RATBOSS\_TYPE RatbossCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Ratboss" Event.death RATBOSS\_TYPE RatbossDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Ratboss" Event.timer RATBOSS\_TYPE RatbossTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Ratboss" Event.combat t TrashEventCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Ratboss" Event.timer t TrashEventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ratboss" Event.spawn t TrashEventSpawn |

## T02866

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/podisease/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Ratboss" |

