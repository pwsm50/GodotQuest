# Nektulos Forest · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[BridgeGuards](#t02460) · [Hetha V-Syph](#t02453) · [Kirak Vil](#t02454) · [Leatherfoot Deputy](#t02455) · [orc runner](#t02461) · [script init](#t02462) · [Slarin K-Vekn](#t02456) · [Travis Two Tone](#t02457) · [Venenzi Oberzendi](#t02458) · [Vol T-Vke](#t02459)

## T02460

**BridgeGuards** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/encounters/BridgeGuards.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnEvent · - | — | set\_timer "check\_move", 600000 |
| event\_encounter\_load · - | — | register\_npc\_event "BridgeGuards" Event.timer typ TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "BridgeGuards" Event.spawn typ SpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "BridgeGuards" Event.waypoint\_arrive typ WaypointArrive |

## T02453

**Hetha V-Syph** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Hetha_V-Syph.lua)

NPC candidates 25112

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Hetha_V-Syph.lua#L3) beautiful, direction, appears, cracked, escapes · conflict |

## T02454

**Kirak Vil** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Kirak_Vil.lua)

NPC candidates 25301

**Inputs** · hail / hypocrite / paladin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Kirak_Vil.lua#L3) \[hypocrite\] · Begone, challenge, hypocrite, patience, forget, quest · hunt, directions, standing |
| event\_say · 4 | e.message:findi("hypocrite") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Kirak_Vil.lua#L5) Paladins, Dragoon, self-righteous, earn, rank, slay · hunt, question |
| event\_say · 6 | e.message:findi("paladin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Kirak_Vil.lua#L7) Bah, Hate, Paladin, impertinence, instead, save, slay · hunt |

## T02455

**Leatherfoot Deputy** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Leatherfoot_Deputy.lua)

NPC candidates 25012, 25013, 25014

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Leatherfoot_Deputy.lua#L3) Leatherfoot, Raider, Hitchel, 25705, assist, number · question |

## T02461

**orc runner** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/orc_runner.lua)

NPC candidates 25025

See the source for control flow or shared behavior.

## T02462

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "BridgeGuards" |

## T02456

**Slarin K-Vekn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Slarin_K-Vekn.lua)

NPC candidates 25101

**Inputs** · hail / ultricle / dead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Slarin_K-Vekn.lua#L3) \[Ultricle\] · Ultricle, scavenger, business, beneath, eyelids, salvage · standing, conflict |
| event\_say · 4 | e.message:findi("ultricle") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Slarin_K-Vekn.lua#L5) \[recent and long dead\] · Ultricle, Teir, Dal, Innoruuk's, Nektulos, Forest, corruption, spreading, stronger, teir'dal, growing · gratitude, conflict |
| event\_say · 6 | e.message:findi("dead") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Slarin_K-Vekn.lua#L7) Most, Teir, Dal, Nektulos, Norrath, Neither, Human, creatures, underfoot, clinging, expected, attacks · conflict |

## T02457

**Travis Two Tone** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Travis_Two_Tone.lua)

NPC candidates 25063

**Inputs** · hail / mail \| deliver \| Freeport / interested / deliver \| Freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Travis_Two_Tone.lua#L9) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 10 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("Freeport") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Travis_Two_Tone.lua#L11) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 12 | e.message:findi("interested") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Travis_Two_Tone.lua#L13) \[deliver / Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question |
| event\_say · 14 | e.message:findi("deliver") or e.message:findi("Freeport") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Travis_Two_Tone.lua#L15) Felisity, Starbright, Freeport, compensate, troubles, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Freeport) #18158 |

## T02458

**Venenzi Oberzendi** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Venenzi_Oberzendi.lua)

NPC candidates 25113

**Inputs** · hail / master / reagents / task / dark art

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Venenzi_Oberzendi.lua#L5) \[master\] · Can't, gathering, reagents, quickly, master, punish · question |
| event\_say · 6 | e.message:findi("master") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Venenzi_Oberzendi.lua#L7) Kazen, Fecae, Lake, Rathetear, apprentices, illustrious, necromancer, yourself, teacher · directions, question |
| event\_say · 8 | e.message:findi("reagents") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Venenzi_Oberzendi.lua#L9) Miragul, following, footsteps, murmuring, studying, project |
| event\_say · 10 | e.message:findi("task") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Venenzi_Oberzendi.lua#L11) Neriak, Slay, gathering, occasions, magician, reagents, another · request, hunt, gratitude |
| event\_say · 12 | e.message:findi("dark art") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Venenzi_Oberzendi.lua#L13) truly, fool · conflict |
| event\_trade · 20 | Symbol of the Apprentice #20642 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Venenzi_Oberzendi.lua#L21) \[task\] · consider, gathered, reagents, gaining, assume · question • QuestReward Twisted Symbol of the Apprentice #20643 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Flowing Black Robe #1320 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Venenzi_Oberzendi.lua#L25) Najena, Neriak, Kazen, Don't, worthwhile, anything, reagents, treating, forget · request, hunt, gratitude · variable • QuestReward Rolling Stone Moss #20649 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02459

**Vol T-Vke** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Vol_T-Vke.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nektulos/Vol_T-Vke.lua#L3) Neriak, Troll, Try, unharmed, watchful, assault, welcome, guests · greeting · variable |

