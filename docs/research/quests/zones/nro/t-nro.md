# Northern Desert of Ro · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Dorn B-Dynn](#t02622) · [pirate runners skiff](#t02623) · [player](#t02624)

## T02622

**Dorn B-Dynn** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nro/Dorn_B-Dynn.lua)

NPC candidates 34082

**Inputs** · attend to business / shelter / Zimbittle sent me / Mukk / Goonda

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("attend to business") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nro/Dorn_B-Dynn.lua#L3) business, mission, sent · question |
| event\_say · 4 | e.message:findi("shelter") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nro/Dorn_B-Dynn.lua#L5) cutthroats, elsewhere, shoulders, strangers, dervish · standing |
| event\_say · 6 | e.message:findi("Zimbittle sent me") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nro/Dorn_B-Dynn.lua#L7) Grobb, Zimbittle, certainly, although, passwrod, stench, though · standing, question |
| event\_say · 8>9 | e.message:findi("Mukk") → player:GetFaction(NPC) \<= 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nro/Dorn_B-Dynn.lua#L10) \[Goonda\] · Zimbittle, Kraagia, Bashers, Grobb, Goonda, disrupted, tolerate, longer, stench, hands · request, standing • SummonCursorItem A Sealed Letter #18886 |
| event\_say · 8>12 | e.message:findi("Mukk") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nro/Dorn_B-Dynn.lua#L13) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_say · 15 | e.message:findi("Goonda") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nro/Dorn_B-Dynn.lua#L16) Karana, Goonda, Ogre, western, charge, planes, shaman, seems · directions |

## T02623

**pirate runners skiff** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nro/pirate_runners_skiff.lua)

NPC candidates 843

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | e.wp == 13 | MovePC 110, -23000, 3556, -40, 0 |

## T02624

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nro/player.lua)

See the source for control flow or shared behavior.

