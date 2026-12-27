# hateplaneb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Insanity](#i02812) · [player](#i02813) · [script init](#i02814)

## I02812

**Insanity** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua)

NPC candidates 186152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "emote", 45 \* 60 \* 1000 |
| event\_timer · 7>9 | e.timer=="emote" → rand ==1 | [L10 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L10) chilling, darkened, streets, echoes, blood · conflict |
| event\_timer · 7>11 | e.timer=="emote" → rand == 2 | [L12 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L12) Innoruuk, themselves, invading, presence, whispers, bravest · directions |
| event\_timer · 7>13 | e.timer=="emote" → rand == 3 | [L14 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L14) Brimming, hardly, looked, person, blood, spill · conflict |
| event\_timer · 7>15 | e.timer=="emote" → rand == 4 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L16) Becoming, paranoid, members, glance, count, party · question |
| event\_timer · 7>17 | e.timer=="emote" → rand == 5 | [L18 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L18) nauseating, rotting, stench, flesh |
| event\_timer · 7>19 | e.timer=="emote" → rand == 6 | [L20 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L20) really, place, hate |
| event\_timer · 7>21 | e.timer=="emote" → rand == 7 | [L22 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L22) dimension, hellish, rather, safe, warm |
| event\_timer · 7>23 | e.timer=="emote" → rand == 8 | [L24 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L24) Peals, directions, laughter, sinister, seem |
| event\_timer · 7>25 | e.timer=="emote" → rand == 9 | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L26) overwhelmed, unsettling, sensation, peering, shadow |
| event\_timer · 7>27 | e.timer=="emote" → rand == 10 | [L28 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/186152.lua#L28) involuntary, ripples, shiver, spine, down |

## I02813

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 4 | qglobals\["Fatestealer"\] == "1" and qglobals\["hpb\_zone\_emote"\] == nil | set\_timer "s1", 5000 • set\_timer "s2", 10000 • set\_timer "s3", 15000 • set\_global "hpb\_zone\_emote", "1", 3, "1H" |
| event\_enter\_zone · 9 | qglobals\["pre\_pal"\] == "2" | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/player.lua#L10) reverberates, attraction, direction, towards, center |
| event\_loot · 17>19 | NPC:Class() == "Rogue" and e.item.ID == 52337 → qglobals\["Fatestealer"\] == "1" and qglobals\["rogue\_hate\_chest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "rogue\_hate\_chest", "1", 5, "F" |
| event\_timer · 27 | e.timer=="s1" | [L28 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/player.lua#L28) Innoruuk, called, mortal, shouts, realm · standing, question • stop\_timer "s1" |
| event\_timer · 30 | e.timer=="s2" | [L31 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/player.lua#L31) Innoruuk, someone, shouts • stop\_timer "s2" |
| event\_timer · 33 | e.timer=="s3" | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/player.lua#L34) Innoruuk, Stay, Remember, attention, trespass, beneath, ignore, mortal · standing • stop\_timer "s3" |

## I02814

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hateplaneb/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'rogue\_1\_5' |
| file · - | — | load\_encounter 'maestro' |
| file · - | — | load\_encounter 'inny' |

