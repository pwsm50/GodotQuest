# thenest · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Flameweave mender](#i07118) · [a harsh wind](#i07119) · [Aspect of Armor](#i07111) · [Aspect of Combat](#i07112) · [Aspect of Magic](#i07113) · [Aspect of Power](#i07114) · [Aspect of Protection](#i07115) · [Rampaging Monolith](#i07116) · [script init](#i07120) · [T\`Shara](#i07110) · [Zebeker, a necromancer-s pet](#i07117)

## I07118

**a Flameweave mender** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/a_Flameweave_mender.lua)

NPC candidates 343537, 343621, 343290, 343668, 343333

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 2>3>6 | player:IsTaskActive(5791) → math.random(100) \<= 20 → otherwise | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/a_Flameweave_mender.lua#L7) impression, pattern, perfect, search, bags · directions |

## I07119

**a harsh wind** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/a_harsh_wind.lua)

NPC candidates 343027

See the source for control flow or shared behavior.

## I07111

**Aspect of Armor** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Armor.lua)

NPC candidates 343361

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal #T\`Shara · 343358, 5 |
| event\_timer · 18 | e.timer == "powerup" | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Armor.lua#L25) Shara, infused, energy |
| event\_signal · 30 | e.signal == 1 | stop\_timer "powerup" |
| event\_combat · 40 | not e.joined | stop\_timer "powerup" |
| event\_combat · 42 | e.joined and tshara | set\_timer "powerup", 30000 |
| event\_combat · 42>46 | e.joined and tshara → npc.valid and (npc.NPCTypeID == 343363 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343362 or npc.NPCTypeID == 343359) | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 50>53 | e.joined and not tshara → npc.valid and (npc.NPCTypeID == 343363 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343362 or npc.NPCTypeID == 343359) | AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal #T\`Shara · 343358, 10 |
| event\_death\_complete · - | — | stop\_timer "powerup" |

## I07112

**Aspect of Combat** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Combat.lua)

NPC candidates 343363

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal #T\`Shara · 343358, 3 |
| event\_timer · 17 | e.timer == "powerup" | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Combat.lua#L24) Shara, infused, energy |
| event\_signal · 29 | e.signal == 1 | stop\_timer "powerup" |
| event\_combat · 38 | not e.joined | stop\_timer "powerup" |
| event\_combat · 40 | e.joined and tshara | set\_timer "powerup", 30000 |
| event\_combat · 40>44 | e.joined and tshara → npc.valid and (npc.NPCTypeID == 343358 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343362 or npc.NPCTypeID == 343361) | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 48>51 | e.joined and not tshara → npc.valid and (npc.NPCTypeID == 343358 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343362 or npc.NPCTypeID == 343361) | AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal #T\`Shara · 343358, 8 |
| event\_death\_complete · - | — | stop\_timer "powerup" |

## I07113

**Aspect of Magic** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Magic.lua)

NPC candidates 343359

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal #T\`Shara · 343358, 2 |
| event\_timer · 18 | e.timer == "powerup" | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Magic.lua#L25) Shara, infused, energy |
| event\_signal · 31 | e.signal == 1 | stop\_timer "powerup" |
| event\_combat · 40 | not e.joined | stop\_timer "powerup" |
| event\_combat · 42 | e.joined and tshara | set\_timer "powerup", 30000 |
| event\_combat · 42>46 | e.joined and tshara → npc.valid and (npc.NPCTypeID == 343363 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343362 or npc.NPCTypeID == 343361) | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 50>53 | e.joined and not tshara → npc.valid and (npc.NPCTypeID == 343363 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343362 or npc.NPCTypeID == 343361) | AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal #T\`Shara · 343358, 6 |
| event\_death\_complete · - | — | stop\_timer "powerup" |

## I07114

**Aspect of Power** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Power.lua)

NPC candidates 343362

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal #T\`Shara · 343358, 4 |
| event\_timer · 17 | e.timer == "powerup" | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Power.lua#L24) Shara, infused, energy |
| event\_signal · 29 | e.signal == 1 | stop\_timer "powerup" |
| event\_combat · 39 | not e.joined | stop\_timer "powerup" |
| event\_combat · 41 | e.joined and tshara | set\_timer "powerup", 30000 |
| event\_combat · 41>45 | e.joined and tshara → npc.valid and (npc.NPCTypeID == 343363 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343359 or npc.NPCTypeID == 343361) | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 49>52 | e.joined and not tshara → npc.valid and (npc.NPCTypeID == 343363 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343359 or npc.NPCTypeID == 343361) | AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal #T\`Shara · 343358, 9 |
| event\_death\_complete · - | — | stop\_timer "powerup" |

## I07115

**Aspect of Protection** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Protection.lua)

NPC candidates 343360

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal #T\`Shara · 343358, 1 |
| event\_timer · 17 | e.timer == "powerup" | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Aspect_of_Protection.lua#L24) Shara, infused, energy |
| event\_signal · 30 | e.signal == 1 | stop\_timer "powerup" |
| event\_combat · 39 | not e.joined | stop\_timer "powerup" |
| event\_combat · 41 | e.joined and tshara | set\_timer "powerup", 30000 |
| event\_combat · 41>45 | e.joined and tshara → npc.valid and (npc.NPCTypeID == 343363 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343362 or npc.NPCTypeID == 343361) | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 49>52 | e.joined and not tshara → npc.valid and (npc.NPCTypeID == 343363 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343358 or npc.NPCTypeID == 343362 or npc.NPCTypeID == 343361) | AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal #T\`Shara · 343358, 7 |
| event\_death\_complete · - | — | stop\_timer "powerup" |

## I07116

**Rampaging Monolith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Rampaging_Monolith.lua)

NPC candidates 343637

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_next\_hp\_event 85 |
| event\_hp · 8 | e.hp\_event == 85 | spawn2 flurry\_of\_debris · 343169, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 flurry\_of\_rubble · 343170, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_rubble · 343171, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_debris · 343172, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 70 |
| event\_hp · 15 | e.hp\_event == 70 | spawn2 flurry\_of\_debris · 343169, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 flurry\_of\_rubble · 343170, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_rubble · 343171, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_debris · 343172, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 55 |
| event\_hp · 22 | e.hp\_event == 55 | spawn2 flurry\_of\_debris · 343169, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 flurry\_of\_rubble · 343170, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_rubble · 343171, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_debris · 343172, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 40 |
| event\_hp · 29 | e.hp\_event == 40 | spawn2 flurry\_of\_debris · 343169, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 flurry\_of\_rubble · 343170, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_rubble · 343171, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_debris · 343172, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 25 |
| event\_hp · 36 | e.hp\_event == 25 | spawn2 flurry\_of\_debris · 343169, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 flurry\_of\_rubble · 343170, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_rubble · 343171, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_debris · 343172, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 10 |
| event\_hp · 43 | e.hp\_event == 10 | spawn2 flurry\_of\_debris · 343169, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 flurry\_of\_rubble · 343170, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_rubble · 343171, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 whirl\_of\_debris · 343172, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07120

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · 2 | version == instance\_version.the\_nest\_in\_the\_shadows | load\_encounter "in\_the\_shadows" |
| file · 4 | version == instance\_version.the\_nest\_spiders\_eye | load\_encounter "spiders\_eye" |
| file · 6 | version == instance\_version.the\_nest\_web\_of\_lies | load\_encounter "web\_of\_lies" |
| file · 8 | version == instance\_version.the\_nest\_failed\_expedition | load\_encounter "lost\_comrades" |
| file · 10 | version == instance\_version.the\_nest\_rivals | load\_encounter "rivals" |
| file · 12 | version == instance\_version.the\_nest\_clues | load\_encounter "clues" |
| file · 14 | version == instance\_version.the\_nest\_circle\_of\_drakes | load\_encounter "circle\_of\_drakes" |
| file · 16 | version == instance\_version.the\_nest\_dragons\_egg | load\_encounter "dragons\_egg" |
| file · 18 | version == instance\_version.the\_nest\_stopping\_firionas\_henchmen | load\_encounter "rival\_party" |
| file · 20 | version == instance\_version.the\_nest\_scrap\_metal | load\_encounter "scrap\_metal" |
| file · 22 | version == instance\_version.the\_nest\_curse\_of\_jurek | load\_encounter "the\_curse\_of\_jurek" |
| file · 24 | otherwise | load\_encounter "tshara" |

## I07110

**T\`Shara** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/343358.lua)

NPC candidates 343358

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 21 | e.joined | set\_timer "aggro", 1000 • set\_timer "check", 2000 |
| event\_combat · 21>26 | e.joined → npc.valid and (npc.NPCTypeID == 343362 or npc.NPCTypeID == 343363 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343361 or npc.NPCTypeID == 343359) | AddToHateList NPC.HateRandom, 1 |
| event\_signal · 60 | e.signal == 6 | [L67 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/343358.lua#L67) reabsorbs, weakness, magic • set\_timer "magic", 150000 |
| event\_signal · 70 | e.signal == 7 | [L73 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/343358.lua#L73) barrier, divine, loses • set\_timer "protection", 150000 |
| event\_signal · 76 | e.signal == 8 | [L79 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/343358.lua#L79) combat, grace, loses • set\_timer "combat", 150000 |
| event\_signal · 81 | e.signal == 9 | [L87 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/343358.lua#L87) loses, power, fury • set\_timer "power", 150000 |
| event\_signal · 89 | e.signal == 10 | [L92 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/343358.lua#L92) vulnerable, seems • set\_timer "armor", 150000 |
| event\_timer · 100 | e.timer == "magic" | spawn2 Aspect\_of\_Magic · 343359, 0, 0, -1539.36, -368.39, -176.32, 393.5 • signal Aspect\_of\_Magic · 343359, 2 • stop\_timer "magic" |
| event\_timer · 104 | e.timer == "protection" | spawn2 Aspect\_of\_Protection · 343360, 0, 0, -1595.10, -497.14, -177.46, 505.3 • signal Aspect\_of\_Protection · 343360, 2 • stop\_timer "protection" |
| event\_timer · 108 | e.timer == "combat" | spawn2 Aspect\_of\_Combat · 343363, 0, 0, -1482.40, -670.43, -176.52, 463.0 • signal Aspect\_of\_Combat · 343363, 2 • stop\_timer "combat" |
| event\_timer · 112 | e.timer == "power" | spawn2 Aspect\_of\_Power · 343362, 0, 0, -1694.66, -551.08, -178.08, 57.0 • signal Aspect\_of\_Power · 343362, 2 • stop\_timer "power" |
| event\_timer · 116 | e.timer == "armor" | spawn2 Aspect\_of\_Armor · 343361, 0, 0, -1711.16, -421.83, -176.46, 121.5 • signal Aspect\_of\_Armor · 343361, 2 • stop\_timer "armor" |
| event\_timer · 120 | (e.timer == "check") and add == 0 | [L121 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/343358.lua#L121) Aspect, Protection, focuses, imbues, moment • spawn2 Aspect\_of\_Protection · 343360, 0, 0, -1595.10, -497.14, -177.46, 505.3 • signal Aspect\_of\_Protection · 343360, 2 • stop\_timer "protection" |
| event\_timer · 125>128 | e.timer == "aggro" → npc.valid and (npc.NPCTypeID == 343362 or npc.NPCTypeID == 343363 or npc.NPCTypeID == 343360 or npc.NPCTypeID == 343361 or npc.NPCTypeID == 343359) | AddToHateList NPC.HateRandom, 1 |
| event\_spawn · - | — | depop 343362 |
| event\_spawn · - | — | depop 343363 |
| event\_spawn · - | — | depop 343360 |
| event\_spawn · - | — | depop 343361 |
| event\_spawn · - | — | depop 343359 |
| event\_spawn · - | — | spawn2 Aspect\_of\_Power · 343362, 0, 0, -1694.66, -551.08, -178.08, 57.0 |
| event\_spawn · - | — | signal Aspect\_of\_Power · 343362, 2 |
| event\_spawn · - | — | spawn2 Aspect\_of\_Combat · 343363, 0, 0, -1482.40, -670.43, -176.52, 463.0 |
| event\_spawn · - | — | signal Aspect\_of\_Combat · 343363, 2 |
| event\_spawn · - | — | spawn2 Aspect\_of\_Protection · 343360, 0, 0, -1595.10, -497.14, -177.46, 505.3 |
| event\_spawn · - | — | signal Aspect\_of\_Protection · 343360, 2 |
| event\_spawn · - | — | spawn2 Aspect\_of\_Armor · 343361, 0, 0, -1711.16, -421.83, -176.46, 121.5 |
| event\_spawn · - | — | signal Aspect\_of\_Armor · 343361, 2 |
| event\_spawn · - | — | spawn2 Aspect\_of\_Magic · 343359, 0, 0, -1539.36, -368.39, -176.32, 393.5 |
| event\_spawn · - | — | signal Aspect\_of\_Magic · 343359, 2 |
| event\_death\_complete · - | — | signal Aspect\_of\_Power · 343362, 1 |
| event\_death\_complete · - | — | signal Aspect\_of\_Armor · 343361, 1 |
| event\_death\_complete · - | — | signal Aspect\_of\_Magic · 343359, 1 |
| event\_death\_complete · - | — | signal Aspect\_of\_Combat · 343363, 1 |
| event\_death\_complete · - | — | signal Aspect\_of\_Protection · 343360, 1 |

## I07117

**Zebeker, a necromancer-s pet** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Zebeker%252C_a_necromancer-s_pet.lua)

NPC candidates 343544, 343113

**Inputs** · hail / master / mission / bone(.\*)chip

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Zebeker%252C_a_necromancer-s_pet.lua#L6) \[master\] · Zebeker, Yeah, Were, necromancer, savaging, master, c'mon, fast · request, question |
| event\_say · 7 | e.message:findi("master") | [L8 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Zebeker%252C_a_necromancer-s_pet.lua#L8) \[mission\] · Zebeker, Don't, accidentally, necromancer, too--always, unleashed, anything · request, question |
| event\_say · 9 | e.message:findi("mission") | [L10 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Zebeker%252C_a_necromancer-s_pet.lua#L10) \[bone chips\] · Zebeker, ill-conceived, necromancer, commands, deserves, summoned |
| event\_say · 11 | e.message:findi("bone(.\*)chip") | [L12 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thenest/Zebeker%252C_a_necromancer-s_pet.lua#L12) Zebeker, Aaagh, contestable, necromancer, everything, preventing, fragments · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

