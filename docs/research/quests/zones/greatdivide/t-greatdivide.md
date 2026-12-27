# The Great Divide · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a frost giant berserker](#t01442) · [a frost giant elite](#t01443) · [a frost giant scout](#t01444) · [a furious tizmak warrior](#t01445) · [a tizmak augur](#t01446) · [a tizmak shaman](#t01447) · [a tizmak spiritcaller](#t01448) · [a tizmak warrior](#t01449) · [a velium miner](#t01450) · [an expedition guard](#t01451) · [Bekerak Coldbones](#t01435) · [Bloodmaw](#t01436) · [Fergul Frostsky](#t01433) · [gnomish captive](#t01454) · [gnomish deserter](#t01455) · [Gralk Dwarfkiller](#t01434) · [Kardakor](#t01437) · [Murdrick](#t01452) · [Relik](#t01438) · [Ring10](#t01453) · [script init](#t01456) · [Sentry Badain](#t01439) · [shardwurm broodmother](#t01457) · [Taskmaster Abyott](#t01440) · [Vores the Hunter](#t01441)

## T01442

**a frost giant berserker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_frost_giant_berserker.lua)

NPC candidates 118013

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_frost_giant_berserker.lua#L4) Move, duties, along, small, call |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_frost_giant_berserker.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |

## T01443

**a frost giant elite** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_frost_giant_elite.lua)

NPC candidates 118050

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_frost_giant_elite.lua#L4) Move, duties, along, small, call |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_frost_giant_elite.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |

## T01444

**a frost giant scout** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_frost_giant_scout.lua)

NPC candidates 118007

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_frost_giant_scout.lua#L4) Move, duties, along, small, call |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_frost_giant_scout.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |

## T01445

**a furious tizmak warrior** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_furious_tizmak_warrior.lua)

NPC candidates 118023

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_furious_tizmak_warrior.lua#L3) gurgling, strange, makes, sound, nods |

## T01446

**a tizmak augur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_tizmak_augur.lua)

NPC candidates 118034

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_tizmak_augur.lua#L3) gurgling, strange, makes, sound, nods |

## T01447

**a tizmak shaman** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_tizmak_shaman.lua)

NPC candidates 118089

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_tizmak_shaman.lua#L3) gurgling, strange, makes, sound, nods |

## T01448

**a tizmak spiritcaller** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_tizmak_spiritcaller.lua)

NPC candidates 118030

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_tizmak_spiritcaller.lua#L3) gurgling, strange, makes, sound, nods |

## T01449

**a tizmak warrior** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_tizmak_warrior.lua)

NPC candidates 118000

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_tizmak_warrior.lua#L3) gurgling, strange, makes, sound, nods |

## T01450

**a velium miner** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_velium_miner.lua)

NPC candidates 118069

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_velium_miner.lua#L4) Relik, mining, boss, busy, he's · greeting · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/a_velium_miner.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |

## T01451

**an expedition guard** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/an_expedition_guard.lua)

NPC candidates 118070

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/an_expedition_guard.lua#L4) Yeah, Which, Move, guardin', talkin, ain't, means · question · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/an_expedition_guard.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |

## T01435

**Bekerak Coldbones** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bekerak_Coldbones.lua)

NPC candidates 118011

**Inputs** · hail / supplies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bekerak_Coldbones.lua#L4) supplies, another, waiting, arrive, boring |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bekerak_Coldbones.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("supplies") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bekerak_Coldbones.lua#L10) Kael, Drakkel, Wenglawks, forgotten, shipment, supplies, supposed, receive |
| event\_say · 8>11 | e.message:findi("supplies") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bekerak_Coldbones.lua#L12) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · 20 | Bekerak's New Spear #25106 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bekerak_Coldbones.lua#L21) Wenglawks, Bahaha, Payment, merchant, talisman, together, fashion, finally · hunt, directions, question • AddToHateList player, 1 • spawn2 #an\_angry\_shardwurm · 118016, 0, 0, -2776, -3011, 255.5, 65.5 |
| event\_trade · 23 | Giant Shard Wurm Tooth #25191 | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bekerak_Coldbones.lua#L24) reconsider, fashions, necklace, minutes, payment • QuestReward Giant Icewurm Talisman #25130 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 0 and Giant Sack of Supplies #25266 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bekerak_Coldbones.lua#L27) Supplies, Svekk, Coldain, Leave, deliver, portion, pushing, quickly, little · request, standing, conflict, question · variable • Faction Kromrif #419 1 • Faction Kromzek #448 1 • Faction Coldain #406 -1 • Faction Claws of Veeshan #430 -1 • QuestReward Bekerak's Letter to Svekk #25267 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 0 and Large Supply Sack for Bekerak #25269 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bekerak_Coldbones.lua#L34) Coldain, Bekerak, Lord, Rallos, supplies, destroy, looking, pockets, strange · request, hunt · variable • Faction Kromrif #419 1 • Faction Kromzek #448 1 • Faction Coldain #406 -1 • Faction Claws of Veeshan #430 -1 • QuestReward Kromrif Battle Totem #25268 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01436

**Bloodmaw** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Bloodmaw.lua)

NPC candidates 118027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Yakman Parts #30264 + Yakman Parts #30264 + Yakman Parts #30264 + Yakman Parts #30264 | depop\_with\_timer 118026 • spawn2 gnomish\_captive · 118017, 0, 0, 3172, -5930, -107, 82 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01433

**Fergul Frostsky** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/%23Fergul_Frostsky.lua)

NPC candidates 118090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 3 | e.wp == 6 | depop 118012 • depop\_with\_timer 118040 |
| event\_death\_complete · - | — | depop 118012 |
| event\_death\_complete · - | — | depop\_with\_timer 118040 |

## T01454

**gnomish captive** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/gnomish_captive.lua)

NPC candidates 118017

**Inputs** · hail / map

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/gnomish_captive.lua#L7) Knowing, Anon, mountains, couldn't, ak'anon, believe, heading |
| event\_say · 8 | e.message:findi("map") | QuestReward Third part of an Iceclad Map #30045 · XP 1000 · coin 0c 0s 0g 0p • stop\_timer "depop" • depop |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## T01455

**gnomish deserter** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/gnomish_deserter.lua)

NPC candidates 118078

**Inputs** · hail / box / stuck / decision / here

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/gnomish_deserter.lua#L3) Hullo, Nice, congenially, currently, remember, somewhat, frozen |
| event\_say · 4 | e.message:findi("box") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/gnomish_deserter.lua#L5) Huh, Box, Where's, Heh · question |
| event\_say · 6 | e.message:findi("stuck") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/gnomish_deserter.lua#L7) Erm, Anyways, decision, knocked, running, towards, bridge · standing |
| event\_say · 8 | e.message:findi("decision") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/gnomish_deserter.lua#L9) Captain, Nalot, adventure, biscuits, pirate, really, gonna · standing |
| event\_say · 10 | e.message:findi("here") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/gnomish_deserter.lua#L11) Yup, There's, Arrrr, peaceful, anymore, problem, someone, arrrr' · directions |
| event\_trade · 18 | Dissolving Liquid #30061 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/gnomish_deserter.lua#L19) Hah, burning, thought, ground, sizzle, thumps • QuestReward Locked Rum Box #30039 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01434

**Gralk Dwarfkiller** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/%23Gralk_Dwarfkiller.lua)

NPC candidates 118091

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/%23Gralk_Dwarfkiller.lua#L4) Something, running, little, werent, crush, small · standing, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/%23Gralk_Dwarfkiller.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |

## T01437

**Kardakor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Kardakor.lua)

NPC candidates 118087

**Inputs** · hail / glanitar / disappear / rolandal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Kardakor.lua#L4) adventurers, intentions, hurting, unless, often · greeting · variable |
| event\_say · 2>5 | player:GetFaction(NPC) \<= 3 → e.message:findi("glanitar") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Kardakor.lua#L6) Glanitar, disappeared, unfortunate, become, normal, others · standing, question |
| event\_say · 2>7 | player:GetFaction(NPC) \<= 3 → e.message:findi("disappear") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Kardakor.lua#L8) Giant, Coldain, Divide, Glanitar, symbolize, anywhere, happened, received, remember · directions, conflict |
| event\_say · 2>9 | player:GetFaction(NPC) \<= 3 → e.message:findi("rolandal") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Kardakor.lua#L10) Rolandal, Wurm, Identification, Seek, Identified, dwelling, talisman, traveled, efforts, further · directions, gratitude · variable |
| event\_trade · 18 | An old worn Talisman #1861 + Head of the Taskmaster #1862 |  |
| event\_trade · 18>19 | An old worn Talisman #1861 + Head of the Taskmaster #1862 → player:GetFaction(NPC) \<= 3 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Kardakor.lua#L20) Glantitar, Kromzek, Taskmaster, However, Rolandal, identifying, appreciate, identify, possibly, talisman · directions, gratitude, question · variable • Faction Claws of Veeshan #430 50 • Faction Yelinak #436 12 • Faction Kromzek #448 -25 • QuestReward An old worn Talisman #1861 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01452

**Murdrick** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua)

NPC candidates 118061, 118121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| DavinConversation · - | — | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L5) friends, alive |
| DavinConversation · - | — | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L13) Rodrick, Dain, Thurgadin, Kromrif, opposition, citizens, dealings, calling, bottom · conflict |
| DavinConversation · - | — | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L16) Dain, gathered, nothing, thought, matter, given |
| DavinConversation · - | — | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L24) Rodrick, Dain, happened, friends, agreed, eager, none |
| DavinConversation · - | — | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L27) Rodrick, hesitation, thoughts, getting, passed, recall |
| DavinConversation · - | — | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L35) Murdrick, ahead, plan · question |
| DavinConversation · - | — | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L43) Berradin, Dain's, destroying, rebellion, situation, captain, thought · warning |
| DavinConversation · - | — | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L46) Dain, Kromrif, responsibility, discovery, continue, actions, closure · request |
| DavinConversation · 50 | davin.valid | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L51) Sounds, poisoning, boss, plan · question |
| DavinConversation · - | — | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L54) Berradin, Avalanche, Ale, particular, slightly, weakness, altered, include · request |
| DavinConversation · - | — | [L61 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L61) Chuckles, Murdrick, predicament, treacherous, volunteer, middle, you've |
| DavinConversation · - | — | [L64 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L64) Send, finished, rewarded, efforts, exactly, assure · request |
| DavinConversation · - | — | [L72 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Murdrick.lua#L72) Consider, Murd, Dain's, Rodrick's, Gorr, suspicious, dangerous, outlander, yourself, brother |
| MurdrickTimer · 77 | e.timer == "start" | spawn2 Dialogueman · 118121, 0, 0, 3690, -5919, 130, 65 |
| MurdrickCombat · 87>88 | e.joined → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118121) | depop\_with\_timer • depop 118121 • stop\_timer "start" • stop\_timer "murdrick" |
| MurdrickCombat · 87>93 | e.joined → otherwise | depop 118121 • stop\_timer "start" • stop\_timer "murdrick" |
| MurdrickCombat · 98 | otherwise | set\_timer "start", 267000 • set\_timer "murdrick", 10000 |
| ConvoSpawn · - | — | set\_timer "depop", 100000 |
| ConvoTimer · - | — | stop\_timer "depop" |
| ConvoTimer · - | — | depop |
| MurdrickSpawn · - | — | set\_timer "start", 267000 |
| MurdrickSpawn · - | — | set\_timer "murdrick", 10000 |
| event\_encounter\_load · - | — | register\_npc\_event "Murdrick" Event.timer 118061 MurdrickTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Murdrick" Event.spawn 118061 MurdrickSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Murdrick" Event.combat 118061 MurdrickCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Murdrick" Event.spawn 118121 ConvoSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Murdrick" Event.timer 118121 ConvoTimer |

## T01438

**Relik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Relik.lua)

NPC candidates 118065

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Relik.lua#L3) Huh, Speak, chatting, valuable, needin', ain't · question |
| event\_say · 4 | e.message:findi("help") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Relik.lua#L5) That's, improvise, pickheads, shardwurm, supplies, crawled · request |
| event\_trade · 12 | Shardwurm Claw #30262 + Shardwurm Claw #30262 + Shardwurm Claw #30262 + Shardwurm Claw #30262 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Relik.lua#L13) That's, properly, shipment, thankin', anytime, strong · variable • QuestReward Coldain Velium-Pick #30263 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01453

**Ring10** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua)

NPC candidates 118137, 118022, 118024, 118033, 118028, 118031, 118025, 118029, 118021, 118052, 118054, 118055, 118048, 118057, 118058, 118056, 118045, 118046, 118059, 118060, 118062, 118071, 118067, 118064, 118083, 118085, 118092, 118093, 118094, 118095, 118096, 118039, 118041, 118097, 118099, 118038, 118043

**Inputs** · for the dain, attack / garadain to my side / dobbin assist me / churn protect me / corbin attack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| WarSpawn · - | — | set\_timer "Sentry", 10000 |
| WarSpawn · - | — | set\_timer "Reset", 7200000 |
| WarTimer · 22 | e.timer == "Sentry" | stop\_timer "Sentry" • unique\_spawn Sentry\_Badain\_ · 118021, 58, 0, 141, -1085, 21, 258 |
| WarTimer · 25>27 | e.timer == "StartWave" → wave \>= 1 and wave \< 7 | set\_timer "StartWave", 190000 |
| WarTimer · 25>29 | e.timer == "StartWave" → wave == 7 | set\_timer "StartWave", 10000 |
| WarTimer · 25>31 | e.timer == "StartWave" → wave == 8 | set\_timer "StartWave", 520000 |
| WarTimer · 25>33 | e.timer == "StartWave" → wave \>= 9 and wave \< 13 | set\_timer "StartWave", 285000 |
| WarTimer · 25>35 | e.timer == "StartWave" → wave == 13 | set\_timer "StartWave", 255000 |
| WarTimer · 25>37 | e.timer == "StartWave" → wave == 14 | set\_timer "StartWave", 685000 |
| WarTimer · 25>39 | e.timer == "StartWave" → wave \>= 15 and wave \< 20 | set\_timer "StartWave", 320000 |
| WarTimer · 25>43 | e.timer == "StartWave" → wave == 1 | KromrifGroup3 KromrifGroup3 e |
| WarTimer · 25>45>46 | e.timer == "StartWave" → wave == 2 → switch == 1 | KromrifGroup2 KromrifGroup2 e |
| WarTimer · 25>45>48 | e.timer == "StartWave" → wave == 2 → switch == 2 | KromrifGroup4 KromrifGroup4 e |
| WarTimer · 25>45>50 | e.timer == "StartWave" → wave == 2 → otherwise | KromrifGroup1 KromrifGroup1 e |
| WarTimer · 25>53>54 | e.timer == "StartWave" → wave == 3 → switch == 1 | KromrifGroup3 KromrifGroup3 e |
| WarTimer · 25>53>56 | e.timer == "StartWave" → wave == 3 → switch == 2 | KromrifGroup5 KromrifGroup5 e |
| WarTimer · 25>53>58 | e.timer == "StartWave" → wave == 3 → otherwise | KromrifGroup2 KromrifGroup2 e |
| WarTimer · 25>61>62 | e.timer == "StartWave" → wave == 4 → switch == 1 | KromrifGroup1 KromrifGroup1 e |
| WarTimer · 25>61>64 | e.timer == "StartWave" → wave == 4 → otherwise | KromrifGroup3 KromrifGroup3 e |
| WarTimer · 25>67>68 | e.timer == "StartWave" → wave == 5 → switch == 1 | KromrifGroup3 KromrifGroup3 e |
| WarTimer · 25>67>70 | e.timer == "StartWave" → wave == 5 → switch == 2 | KromrifGroup4 KromrifGroup4 e |
| WarTimer · 25>67>72 | e.timer == "StartWave" → wave == 5 → otherwise | KromrifGroup2 KromrifGroup2 e |
| WarTimer · 25>75>76 | e.timer == "StartWave" → wave == 6 → switch == 1 | KromrifGroup1 KromrifGroup1 e |
| WarTimer · 25>75>78 | e.timer == "StartWave" → wave == 6 → switch == 2 | KromrifGroup5 KromrifGroup5 e |
| WarTimer · 25>75>80 | e.timer == "StartWave" → wave == 6 → otherwise | KromrifGroup4 KromrifGroup4 e |
| WarTimer · 25>83>84 | e.timer == "StartWave" → wave == 7 → switch == 2 | KromrifGroup1 KromrifGroup1 e |
| WarTimer · 25>83>86 | e.timer == "StartWave" → wave == 7 → otherwise | KromrifGroup5 KromrifGroup5 e |
| WarTimer · 25>89>90 | e.timer == "StartWave" → wave == 8 → switch == 1 | KromrifGroup4 KromrifGroup4 e |
| WarTimer · 25>89>92 | e.timer == "StartWave" → wave == 8 → switch == 2 | KromrifGroup2 KromrifGroup2 e |
| WarTimer · 25>89>94 | e.timer == "StartWave" → wave == 8 → otherwise | KromrifGroup1 KromrifGroup1 e |
| WarTimer · 25>97 | e.timer == "StartWave" → wave == 9 | KromrifGroup3A KromrifGroup3A e |
| WarTimer · 25>99>100 | e.timer == "StartWave" → wave == 10 → switchA == 1 | KromrifGroup2A KromrifGroup2A e |
| WarTimer · 25>99>102 | e.timer == "StartWave" → wave == 10 → switchA == 2 | KromrifGroup4A KromrifGroup4A e |
| WarTimer · 25>99>104 | e.timer == "StartWave" → wave == 10 → otherwise | KromrifGroup1A KromrifGroup1A e |
| WarTimer · 25>107>108 | e.timer == "StartWave" → wave == 11 → switchA == 1 | KromrifGroup1A KromrifGroup1A e |
| WarTimer · 25>107>110 | e.timer == "StartWave" → wave == 11 → switchA == 2 | KromrifGroup5A KromrifGroup5A e |
| WarTimer · 25>107>112 | e.timer == "StartWave" → wave == 11 → otherwise | KromrifGroup2A KromrifGroup2A e |
| WarTimer · 25>115>116 | e.timer == "StartWave" → wave == 12 → switchA == 1 | KromrifGroup5A KromrifGroup5A e |
| WarTimer · 25>115>118 | e.timer == "StartWave" → wave == 12 → switchA == 2 | KromrifGroup2A KromrifGroup2A e |
| WarTimer · 25>115>120 | e.timer == "StartWave" → wave == 12 → otherwise | KromrifGroup1A KromrifGroup1A e |
| WarTimer · 25>123>124 | e.timer == "StartWave" → wave == 13 → switchA == 2 | KromrifGroup1A KromrifGroup1A e |
| WarTimer · 25>123>126 | e.timer == "StartWave" → wave == 13 → otherwise | KromrifGroup5A KromrifGroup5A e |
| WarTimer · 25>129>130 | e.timer == "StartWave" → wave == 14 → switchA == 1 | KromrifGroup4A KromrifGroup4A e |
| WarTimer · 25>129>132 | e.timer == "StartWave" → wave == 14 → switchA == 2 | KromrifGroup3A KromrifGroup3A e |
| WarTimer · 25>129>134 | e.timer == "StartWave" → wave == 14 → otherwise | KromrifGroup5A KromrifGroup5A e |
| WarTimer · 25>137 | e.timer == "StartWave" → wave == 15 | KromrifGroup3B KromrifGroup3B e |
| WarTimer · 25>139>140 | e.timer == "StartWave" → wave == 16 → switchB == 1 | KromrifGroup5B KromrifGroup5B e |
| WarTimer · 25>139>142 | e.timer == "StartWave" → wave == 16 → switchB == 2 | KromrifGroup1B KromrifGroup1B e |
| WarTimer · 25>139>144 | e.timer == "StartWave" → wave == 16 → otherwise | KromrifGroup4B KromrifGroup4B e |
| WarTimer · 25>147>148 | e.timer == "StartWave" → wave == 17 → switchB == 1 | KromrifGroup1B KromrifGroup1B e |
| WarTimer · 25>147>150 | e.timer == "StartWave" → wave == 17 → otherwise | KromrifGroup5B KromrifGroup5B e |
| WarTimer · 25>153>154 | e.timer == "StartWave" → wave == 18 → switchB == 3 | KromrifGroup1B KromrifGroup1B e |
| WarTimer · 25>153>156 | e.timer == "StartWave" → wave == 18 → otherwise | KromrifGroup4B KromrifGroup4B e |
| WarTimer · 25>159>160 | e.timer == "StartWave" → wave == 19 → switchB == 1 | KromrifGroup2B KromrifGroup2B e |
| WarTimer · 25>159>162 | e.timer == "StartWave" → wave == 19 → switchB == 2 | KromrifGroup1B KromrifGroup1B e |
| WarTimer · 25>159>164 | e.timer == "StartWave" → wave == 19 → otherwise | KromrifGroup3B KromrifGroup3B e |
| WarTimer · 25>167 | e.timer == "StartWave" → wave == 20 | unique\_spawn Narandi\_the\_Wretched · 118083, 104, 0, 240, -2545, -85, 0 • NarandiSpawnDepop NarandiSpawnDepop e • stop\_timer "StartWave" |
| WarTimer · 172 | e.timer == "WarEnd" | stop\_timer "WarEnd" • depop |
| WarTimer · 176 | e.timer == "Reset" | stop\_timer "Reset" • depop |
| WarSignal · 184 | e.signal == 1 | set\_timer "StartWave", 125000 |
| WarSignal · 192 | e.signal == 2 | stop\_timer "StartWave" • set\_timer "WarEnd", 7200000 |
| WarSignal · 195 | e.signal == 3 | set\_timer "WarEnd", 120000 |
| WarSignal · 197 | e.signal == 4 | set\_timer "Reset", 7200000 |
| ZrelikSpawn · - | — | set\_timer "sit", 1000 |
| ZrelikTimer · 207 | e.timer == "sit" | stop\_timer "sit" • SetAppearance 1 |
| ChurnSpawn · - | — | set\_timer "sit", 1000 |
| ChurnTimer · 218 | e.timer == "sit" | stop\_timer "sit" • SetAppearance 1 |
| CorbinSpawn · - | — | set\_timer "sit", 1000 |
| CorbinTimer · 229 | e.timer == "sit" | stop\_timer "sit" • SetAppearance 1 |
| DobbinSpawn · - | — | set\_timer "sit", 1000 |
| DobbinTimer · 240 | e.timer == "sit" | stop\_timer "sit" • SetAppearance 1 |
| GaradainSpawn · - | — | set\_timer "sit", 1000 |
| GaradainTimer · 251 | e.timer == "sit" | stop\_timer "sit" • SetAppearance 1 |
| KarginSpawn · - | — | set\_timer "sit", 1000 |
| KarginTimer · 262 | e.timer == "sit" | stop\_timer "sit" • SetAppearance 1 |
| SenschalSpawn · - | — | set\_timer "sit", 1000 |
| SenschalSpawn · - | — | signal War · 118137, 4 |
| SenschalTimer · 274 | e.timer == "sit" | stop\_timer "sit" • SetAppearance 1 |
| SenschalTimer · 277 | e.timer == "conversation" | [L279 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L279) Kromrif, Outlander, Dain, Thurgadin, circumstance, developments, appointed, adjusted, discover • stop\_timer "conversation" • set\_timer "continue", 7000 |
| SenschalTimer · 282>284 | e.timer == "continue" → nextconv == 1 | [L285 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L285) Use, rewarded, soldiers, command, defense, handful |
| SenschalTimer · 282>286 | e.timer == "continue" → nextconv == 2 | [L287 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L287) Garadain, Churn, Dobbin, Kromrif, clearing, directly, vicinity, command, attack · directions, conflict |
| SenschalTimer · 282>288 | e.timer == "continue" → nextconv == 3 | [L289 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L289) Lastly, Corbin, Remember, outlander, stationed, surprise, attack, people · directions, conflict |
| SenschalTimer · 282>290 | e.timer == "continue" → nextconv == 4 | [L291 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L291) Kromrif, Narandi, Rumor, invasion, powerful, leader, named, ninth |
| SenschalTimer · 282>292 | e.timer == "continue" → nextconv == 5 | [L293 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L293) Scout, Zrelik, Show, identity, memorize, follow, herald, orders · request • stop\_timer "continue" |
| SentryWaypoint · 300 | e.wp == 1 | [L301 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L301) Sentry, Badain, Excellent, Dain, Kromrif, Follow, Seneschal, preparations, commanders, movement, reported, getting • unique\_spawn Zrelik\_the\_Scout · 118022, 0, 0, -142, -520, 78, 128 |
| SentryWaypoint · 303 | e.wp == 2 | ColdainLeader ColdainLeader e |
| SentryWaypoint · 305>306 | e.wp == 5 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118031) | [L307 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L307) Seneschal, definitely, outlander, soldiers, defense, eastern · directions |
| SentryWaypoint · 309>310 | e.wp == 6 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118029) | [L311 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L311) Garadain, Kargin, Churn, eastern, station, bowmen, troops, caves · directions • set\_timer "ChurnSay", 5000 |
| SentryWaypoint · 314 | e.wp == 7 | [L315 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L315) Sentry, Badain, Excuse, Seneschal, Aldikar, instructed, outlander, returned, brought, report |
| SentryWaypoint · 314>316 | e.wp == 7 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118029) | [L317 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L317) Perfect, Badain, carefully, dismissed, outlander, listen, seated • signal Seneschal\_Aldikar · 118029, 1 |
| SentryWaypoint · 314>319 | e.wp == 7 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118054) | [L320 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L320) Perfect, Badain, carefully, dismissed, outlander, listen, seated |
| SentryWaypoint · 322 | e.wp == 8 | [L323 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L323) Sir, yessir |
| SentrySpawn · - | — | signal War · 118137, 4 |
| SentryTimer · - | — | stop\_timer "ChurnSay" |
| SentryTimer · - | — | [L334 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L334) Understood |
| SenschalSignal · 338 | e.signal == 1 | set\_timer "conversation", 14000 |
| SenschalTrade · 346 | Coldain Hero's Insignia Ring #30369 | [L347 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L347) Commit, Zrelik, memorizing, themselves, positions, finished, moment's · variable • QuestReward Coldain Hero's Insignia Ring #30369 + Orders of engagement #18511 • depop 118022 • unique\_spawn Zrelik\_the\_Scout · 118052, 0, 0, -142, -520, 78, 128 |
| SenschalTrade · - | — | return\_items NPC, player, e.trade |
| Zrelik2Spawn · - | — | signal War · 118137, 4 |
| Zrelik2Trade · 363 | Orders of engagement #18511 | [L364 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L364) Remember, leadership, disengage, crucial, issuing, service · variable • follow player.ID • depop 118029 • spawn2 Seneschal\_Aldikar · 118054, 0, 0, -140, -545, 78, 64 |
| Zrelik2Trade · - | — | return\_items NPC, player, e.trade |
| Zrelik2Say · 375 | e.message:findi("for the dain, attack") | [L376 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L376) Coldain |
| Zrelik2Say · 375>377 | e.message:findi("for the dain, attack") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118058) | GaradainHelp GaradainHelp e |
| Zrelik2Say · 375>380 | e.message:findi("for the dain, attack") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118057) | DobbinHelp DobbinHelp e |
| Zrelik2Say · 375>383 | e.message:findi("for the dain, attack") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118055) | ChurnHelp ChurnHelp e |
| Zrelik2Say · 375>386 | e.message:findi("for the dain, attack") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118048) | CorbinHelp CorbinHelp e |
| Zrelik2Say · 389 | e.message:findi("garadain to my side") | [L390 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L390) Garadain, needs · variable |
| Zrelik2Say · 389>391 | e.message:findi("garadain to my side") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118058) | GaradainHelp GaradainHelp e |
| Zrelik2Say · 394>395 | e.message:findi("dobbin assist me") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118057) | DobbinHelp DobbinHelp e |
| Zrelik2Say · 398 | e.message:findi("churn protect me") | [L399 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L399) Churn, c'mere, double, needs · variable |
| Zrelik2Say · 398>400 | e.message:findi("churn protect me") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118055) | ChurnHelp ChurnHelp e |
| Zrelik2Say · 403 | e.message:findi("corbin attack") | [L404 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L404) Corbin · request · variable |
| Zrelik2Say · 403>405 | e.message:findi("corbin attack") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118048) | CorbinHelp CorbinHelp e |
| GaradainHelp · 415>417>419 | npc\_list ~= nil → Coldain\_List\[npc.NPCTypeID\] ~= nil → npc.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |
| DobbinHelp · 431>433>435 | npc\_list ~= nil → Coldain\_List\[npc.NPCTypeID\] ~= nil → npc.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |
| ChurnHelp · 447>449>451 | npc\_list ~= nil → Coldain\_List\[npc.NPCTypeID\] ~= nil → npc.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |
| CorbinHelp · 463>465>467 | npc\_list ~= nil → Coldain\_List\[npc.NPCTypeID\] ~= nil → npc.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |
| Senschal2Spawn · - | — | set\_timer "prepare", 12000 |
| Senschal2Timer · 490>492 | e.timer == "prepare" → prepare == 1 | [L493 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L493) Thurgadin, Kromrif, offensive, citizens, marching, towards, danger · request, warning • signal War · 118137, 1 • ArcherSpawns ArcherSpawns e |
| Senschal2Timer · 490>496 | e.timer == "prepare" → prepare == 2 | [L497 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L497) Dain, Frostreaver, Fourth, Coldain, Children, immediately, unseasoned, authority, travelers, disabled · conflict • AxemanSpawn AxemanSpawn e |
| Senschal2Timer · 490>499 | e.timer == "prepare" → prepare == 3 | [L500 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L500) Hero, Dain, alongside, outlander, endeavor, newcomer, soldiers · request, gratitude • EastSpawn EastSpawn e |
| Senschal2Timer · 490>502 | e.timer == "prepare" → prepare == 4 | [L503 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L503) Brell, Nor, Colin, Dain, Through, slaughtered, forefather, centuries, sacrifice, heathens • SouthSpawn SouthSpawn e |
| Senschal2Timer · 490>505 | e.timer == "prepare" → prepare == 5 | [L506 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L506) Kromrif, Coldain, Brell, shackled, together, promise, beasts, better · standing, conflict, question • SoldierSpawn SoldierSpawn e |
| Senschal2Timer · 490>508 | e.timer == "prepare" → prepare == 6 | [L509 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L509) positions, troops • DepopLeader DepopLeader e • ColdainLeader2 ColdainLeader2 e • move\_to -112, 30, 102, 128, true • set\_timer "leader", 1000 |
| Senschal2Timer · 490>514 | e.timer == "prepare" → prepare == 7 | SpearmanSpawn SpearmanSpawn e • stop\_timer "prepare" |
| Senschal2Timer · 518 | e.timer == "leader" | LeaderMove LeaderMove e • stop\_timer "leader" |
| ColdainLeader · - | — | unique\_spawn Churn\_the\_Axeman · 118024, 0, 0, -130, -525, 78, 144 |
| ColdainLeader · - | — | unique\_spawn Corbin\_Blackwell · 118033, 0, 0, -120, -550, 77, 200 |
| ColdainLeader · - | — | unique\_spawn Dobbin\_Crossaxe · 118028, 0, 0, -125, -565, 78, 227 |
| ColdainLeader · - | — | unique\_spawn Garadain\_Glacierbane · 118031, 0, 0, -140, -570, 78, 0 |
| ColdainLeader · - | — | unique\_spawn Kargin\_the\_Archer · 118025, 0, 0, -120, -535, 78, 170 |
| ColdainLeader · - | — | unique\_spawn Seneschal\_Aldikar · 118029, 0, 0, -140, -545, 78, 64 |
| DepopLeader · - | — | depop 118024 |
| DepopLeader · - | — | depop 118033 |
| DepopLeader · - | — | depop 118028 |
| DepopLeader · - | — | depop 118031 |
| DepopLeader · - | — | depop 118025 |
| ColdainLeader2 · - | — | unique\_spawn Churn\_the\_Axeman · 118055, 0, 0, -130, -525, 78, 144 |
| ColdainLeader2 · - | — | unique\_spawn Corbin\_Blackwell · 118048, 0, 0, -120, -550, 77, 200 |
| ColdainLeader2 · - | — | unique\_spawn Dobbin\_Crossaxe · 118057, 0, 0, -125, -565, 78, 227 |
| ColdainLeader2 · - | — | unique\_spawn Garadain\_Glacierbane · 118058, 0, 0, -140, -570, 78, 0 |
| ColdainLeader2 · - | — | unique\_spawn Kargin\_the\_Archer · 118056, 0, 0, -120, -535, 78, 170 |
| LeaderMove · - | — | MoveTo 1544, -1070, 322, 0, true |
| LeaderMove · - | — | MoveTo 100, -2880, -144, 0, true |
| LeaderMove · - | — | MoveTo 0, -1090, 26, 128, true |
| LeaderMove · - | — | MoveTo -1840, -570, 75, 128, true |
| LeaderMove · - | — | MoveTo 870, -1095, 26, 52, true |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -160, -1085, 68, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -50, -145, 110, 192 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -50, -125, 110, 192 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -50, -105, 110, 192 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -168, -145, 115, 64 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -168, -125, 115, 64 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, 122, -1103, 55, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -145, -1090, 53, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -1875, -518, 101, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -168, -105, 115, 64 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -1780, -510, 99, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, 875, -1050, 64, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -1860, -515, 96, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -1840, -510, 99, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -1820, -510, 99, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -1800, -510, 99, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, 875, -1150, 56, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, 875, -1130, 57, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, 875, -1110, 59, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, 875, -1090, 61, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, 875, -1070, 62, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, 155, -1092, 66, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, 134, -1093, 68, 128 |
| ArcherSpawns · - | — | spawn2 Royal\_Archer · 118037, 0, 0, -180, -1090, 71, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1555, -1075, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1565, -1080, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1535, -1065, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1525, -1060, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1585, -1080, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1575, -1075, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1565, -1070, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1555, -1065, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1545, -1060, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1535, -1055, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1525, -1050, 320, 128 |
| AxemanSpawn · - | — | spawn2 Royal\_Axeman · 118038, 0, 0, 1515, -1045, 320, 128 |
| EastSpawn · - | — | spawn2 Royal\_Cleric · 118039, 0, 0, -1875, -545, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Cleric · 118039, 0, 0, -1860, -545, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Cleric · 118039, 0, 0, -1845, -545, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Cleric · 118039, 0, 0, -1830, -545, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Cleric · 118039, 0, 0, -1815, -545, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Cleric · 118039, 0, 0, -1800, -545, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Guard · 118041, 0, 0, -1875, -560, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Guard · 118041, 0, 0, -1860, -560, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Guard · 118041, 0, 0, -1845, -560, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Guard · 118041, 0, 0, -1830, -560, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Guard · 118041, 0, 0, -1815, -560, 70, 128 |
| EastSpawn · - | — | spawn2 Royal\_Guard · 118041, 0, 0, -1800, -560, 70, 128 |
| SouthSpawn · - | — | spawn2 Royal\_Cleric · 118097, 0, 0, 140, -2860, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Cleric · 118097, 0, 0, 125, -2860, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Cleric · 118097, 0, 0, 110, -2860, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Cleric · 118097, 0, 0, 95, -2860, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Cleric · 118097, 0, 0, 80, -2860, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Cleric · 118097, 0, 0, 65, -2860, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Guard · 118099, 0, 0, 140, -2845, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Guard · 118099, 0, 0, 125, -2845, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Guard · 118099, 0, 0, 110, -2845, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Guard · 118099, 0, 0, 95, -2845, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Guard · 118099, 0, 0, 80, -2845, -142, 0 |
| SouthSpawn · - | — | spawn2 Royal\_Guard · 118099, 0, 0, 65, -2845, -142, 0 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, 69, -1100, 21, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, 56, -1100, 21, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, 43, -1100, 21, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, 30, -1100, 21, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, 17, -1100, 21, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, 4, -1100, 22, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, -9, -1100, 23, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, -22, -1100, 23, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, -35, -1100, 23, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, -48, -1100, 24, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, -61, -1100, 24, 128 |
| SoldierSpawn · - | — | spawn2 Royal\_Soldier · 118043, 0, 0, -74, -1100, 24, 128 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 600, -2420, -83, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 625, -2360, -80, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 650, -2300, -81, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 675, -2240, -79, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 700, -2180, -70, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 725, -2120, -63, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 750, -2060, -57, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 775, -2000, -53, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 800, -1940, -48, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 825, -1880, -42, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 850, -1820, -35, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, 875, -1760, -30, 228 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, -765, -2275, -72, 94 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, -742, -2232, -70, 94 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, -719, -2189, -63, 94 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, -696, -2146, -57, 94 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, -673, -2103, -53, 94 |
| SpearmanSpawn · - | — | spawn2 Kromrif\_Spearman · 118044, 0, 0, -650, -2060, -49, 94 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Captain · 118046, 70, 0, 930, -2060, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 75, 0, 960, -2120, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 74, 0, 960, -2090, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 73, 0, 960, -2060, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 72, 0, 960, -2030, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 71, 0, 960, -2000, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 80, 0, 1000, -2120, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 79, 0, 1000, -2090, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 78, 0, 1000, -2060, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 77, 0, 1000, -2030, -55, 0 |
| KromrifGroup1 · - | — | spawn2 Kromrif\_Recruit · 118045, 76, 0, 1000, -2000, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Kromrif\_General · 118062, 70, 0, 930, -2060, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Kromrif\_Warrior · 118059, 75, 0, 960, -2120, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Kromrif\_Warrior · 118059, 74, 0, 960, -2090, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Kromrif\_Warrior · 118059, 73, 0, 960, -2060, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Kromrif\_Warrior · 118059, 72, 0, 960, -2030, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Priest\_of\_Zek · 118060, 71, 0, 960, -2000, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Kromrif\_Warrior · 118059, 80, 0, 1000, -2120, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Kromrif\_Warrior · 118059, 79, 0, 1000, -2090, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Kromrif\_Warrior · 118059, 78, 0, 1000, -2060, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Kromrif\_Warrior · 118059, 77, 0, 1000, -2030, -55, 0 |
| KromrifGroup1A · - | — | spawn2 Priest\_of\_Zek · 118060, 76, 0, 1000, -2000, -55, 0 |
| KromrifGroup1B · - | — | spawn2 Kromrif\_Warlord · 118064, 70, 0, 930, -2060, -55, 0 |
| KromrifGroup1B · - | — | spawn2 Kromrif\_Veteran · 118071, 75, 0, 960, -2120, -55, 0 |
| KromrifGroup1B · - | — | spawn2 Kromrif\_Veteran · 118071, 74, 0, 960, -2090, -55, 0 |
| KromrifGroup1B · - | — | spawn2 Kromrif\_Veteran · 118071, 73, 0, 960, -2060, -55, 0 |
| KromrifGroup1B · - | — | spawn2 Kromrif\_Veteran · 118071, 72, 0, 960, -2030, -55, 0 |
| KromrifGroup1B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 71, 0, 960, -2000, -55, 0 |
| KromrifGroup1B · - | — | spawn2 Kromrif\_Veteran · 118071, 80, 0, 1000, -2120, -55, 0 |
| KromrifGroup1B · - | — | spawn2 Kromrif\_Veteran · 118071, 79, 0, 1000, -2090, -55, 0 |
| KromrifGroup1B · - | — | spawn2 Kromrif\_Veteran · 118071, 78, 0, 1000, -2060, -55, 0 |
| KromrifGroup1B · - | — | spawn2 Kromrif\_Veteran · 118071, 77, 0, 1000, -2030, -55, 0 |
| KromrifGroup1B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 76, 0, 1000, -2000, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Captain · 118046, 81, 0, 900, -2140, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 82, 0, 870, -2080, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 83, 0, 870, -2110, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 84, 0, 870, -2140, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 85, 0, 870, -2170, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 86, 0, 870, -2200, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 87, 0, 830, -2080, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 88, 0, 830, -2110, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 89, 0, 830, -2140, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 90, 0, 830, -2170, -55, 0 |
| KromrifGroup2 · - | — | spawn2 Kromrif\_Recruit · 118045, 91, 0, 830, -2200, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Kromrif\_General · 118062, 81, 0, 900, -2140, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Kromrif\_Warrior · 118059, 82, 0, 870, -2080, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Kromrif\_Warrior · 118059, 83, 0, 870, -2110, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Kromrif\_Warrior · 118059, 84, 0, 870, -2140, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Kromrif\_Warrior · 118059, 85, 0, 870, -2170, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Priest\_of\_Zek · 118060, 86, 0, 870, -2200, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Kromrif\_Warrior · 118059, 87, 0, 830, -2080, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Kromrif\_Warrior · 118059, 88, 0, 830, -2110, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Kromrif\_Warrior · 118059, 89, 0, 830, -2140, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Kromrif\_Warrior · 118059, 90, 0, 830, -2170, -55, 0 |
| KromrifGroup2A · - | — | spawn2 Priest\_of\_Zek · 118060, 91, 0, 830, -2200, -55, 0 |
| KromrifGroup2B · - | — | spawn2 Kromrif\_Warlord · 118064, 81, 0, 900, -2140, -55, 0 |
| KromrifGroup2B · - | — | spawn2 Kromrif\_Veteran · 118071, 82, 0, 870, -2080, -55, 0 |
| KromrifGroup2B · - | — | spawn2 Kromrif\_Veteran · 118071, 83, 0, 870, -2110, -55, 0 |
| KromrifGroup2B · - | — | spawn2 Kromrif\_Veteran · 118071, 84, 0, 870, -2140, -55, 0 |
| KromrifGroup2B · - | — | spawn2 Kromrif\_Veteran · 118071, 85, 0, 870, -2170, -55, 0 |
| KromrifGroup2B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 86, 0, 870, -2200, -55, 0 |
| KromrifGroup2B · - | — | spawn2 Kromrif\_Veteran · 118071, 87, 0, 830, -2080, -55, 0 |
| KromrifGroup2B · - | — | spawn2 Kromrif\_Veteran · 118071, 88, 0, 830, -2110, -55, 0 |
| KromrifGroup2B · - | — | spawn2 Kromrif\_Veteran · 118071, 89, 0, 830, -2140, -55, 0 |
| KromrifGroup2B · - | — | spawn2 Kromrif\_Veteran · 118071, 90, 0, 830, -2170, -55, 0 |
| KromrifGroup2B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 91, 0, 830, -2200, -55, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Captain · 118046, 69, 0, 240, -2545, -85, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 68, 0, 527, -2330, -70, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 67, 0, 458, -2354, -80, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 66, 0, 392, -2378, -85, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 65, 0, 324, -2402, -90, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 64, 0, 257, -2426, -95, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 63, 0, 190, -2450, -100, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 62, 0, 122, -2474, -100, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 61, 0, 55, -2498, -100, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 60, 0, -13, -2522, -100, 0 |
| KromrifGroup3 · - | — | spawn2 Kromrif\_Recruit · 118045, 59, 0, -80, -2545, -96, 0 |
| KromrifGroup3A · - | — | spawn2 Kromrif\_General · 118062, 69, 0, 240, -2545, -85, 0 |
| KromrifGroup3A · - | — | spawn2 Kromrif\_Warrior · 118059, 68, 0, 527, -2330, -70, 0 |
| KromrifGroup3A · - | — | spawn2 Kromrif\_Warrior · 118059, 67, 0, 458, -2354, -80, 0 |
| KromrifGroup3A · - | — | spawn2 Kromrif\_Warrior · 118059, 66, 0, 392, -2378, -85, 0 |
| KromrifGroup3A · - | — | spawn2 Kromrif\_Warrior · 118059, 65, 0, 324, -2402, -90, 0 |
| KromrifGroup3A · - | — | spawn2 Priest\_of\_Zek · 118060, 64, 0, 257, -2426, -95, 0 |
| KromrifGroup3A · - | — | spawn2 Kromrif\_Warrior · 118059, 63, 0, 190, -2450, -100, 0 |
| KromrifGroup3A · - | — | spawn2 Kromrif\_Warrior · 118059, 62, 0, 122, -2474, -100, 0 |
| KromrifGroup3A · - | — | spawn2 Kromrif\_Warrior · 118059, 61, 0, 55, -2498, -100, 0 |
| KromrifGroup3A · - | — | spawn2 Kromrif\_Warrior · 118059, 60, 0, -13, -2522, -100, 0 |
| KromrifGroup3A · - | — | spawn2 Priest\_of\_Zek · 118060, 59, 0, -80, -2545, -96, 0 |
| KromrifGroup3B · - | — | spawn2 Kromrif\_Warlord · 118064, 69, 0, 240, -2545, -85, 0 |
| KromrifGroup3B · - | — | spawn2 Kromrif\_Veteran · 118071, 68, 0, 527, -2330, -70, 0 |
| KromrifGroup3B · - | — | spawn2 Kromrif\_Veteran · 118071, 67, 0, 458, -2354, -80, 0 |
| KromrifGroup3B · - | — | spawn2 Kromrif\_Veteran · 118071, 66, 0, 392, -2378, -85, 0 |
| KromrifGroup3B · - | — | spawn2 Kromrif\_Veteran · 118071, 65, 0, 324, -2402, -90, 0 |
| KromrifGroup3B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 64, 0, 257, -2426, -95, 0 |
| KromrifGroup3B · - | — | spawn2 Kromrif\_Veteran · 118071, 63, 0, 190, -2450, -100, 0 |
| KromrifGroup3B · - | — | spawn2 Kromrif\_Veteran · 118071, 62, 0, 122, -2474, -100, 0 |
| KromrifGroup3B · - | — | spawn2 Kromrif\_Veteran · 118071, 61, 0, 55, -2498, -100, 0 |
| KromrifGroup3B · - | — | spawn2 Kromrif\_Veteran · 118071, 60, 0, -13, -2522, -100, 0 |
| KromrifGroup3B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 59, 0, -80, -2545, -96, 0 |
| KromrifGroup4 · - | — | spawn2 Kromrif\_Recruit · 118045, 97, 0, -1100, -2120, -50, 0 |
| KromrifGroup4 · - | — | spawn2 Kromrif\_Recruit · 118045, 94, 0, -1100, -2080, -50, 0 |
| KromrifGroup4 · - | — | spawn2 Kromrif\_Recruit · 118045, 96, 0, -1080, -2120, -50, 0 |
| KromrifGroup4 · - | — | spawn2 Kromrif\_Recruit · 118045, 93, 0, -1080, -2080, -50, 0 |
| KromrifGroup4 · - | — | spawn2 Kromrif\_Recruit · 118045, 95, 0, -1060, -2120, -50, 0 |
| KromrifGroup4 · - | — | spawn2 Kromrif\_Recruit · 118045, 92, 0, -1060, -2080, -50, 0 |
| KromrifGroup4A · - | — | spawn2 Priest\_of\_Zek · 118060, 97, 0, -1100, -2120, -50, 0 |
| KromrifGroup4A · - | — | spawn2 Priest\_of\_Zek · 118060, 94, 0, -1100, -2080, -50, 0 |
| KromrifGroup4A · - | — | spawn2 Kromrif\_Warrior · 118059, 96, 0, -1080, -2120, -50, 0 |
| KromrifGroup4A · - | — | spawn2 Kromrif\_Warrior · 118059, 93, 0, -1080, -2080, -50, 0 |
| KromrifGroup4A · - | — | spawn2 Kromrif\_Warrior · 118059, 95, 0, -1060, -2120, -50, 0 |
| KromrifGroup4A · - | — | spawn2 Kromrif\_Warrior · 118059, 92, 0, -1060, -2080, -50, 0 |
| KromrifGroup4B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 97, 0, -1100, -2120, -50, 0 |
| KromrifGroup4B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 94, 0, -1100, -2080, -50, 0 |
| KromrifGroup4B · - | — | spawn2 Kromrif\_Veteran · 118071, 96, 0, -1080, -2120, -50, 0 |
| KromrifGroup4B · - | — | spawn2 Kromrif\_Veteran · 118071, 93, 0, -1080, -2080, -50, 0 |
| KromrifGroup4B · - | — | spawn2 Kromrif\_Veteran · 118071, 95, 0, -1060, -2120, -50, 0 |
| KromrifGroup4B · - | — | spawn2 Kromrif\_Veteran · 118071, 92, 0, -1060, -2080, -50, 0 |
| KromrifGroup5 · - | — | spawn2 Kromrif\_Recruit · 118045, 103, 0, -2730, -1890, -30, 0 |
| KromrifGroup5 · - | — | spawn2 Kromrif\_Recruit · 118045, 102, 0, -2730, -1870, -30, 0 |
| KromrifGroup5 · - | — | spawn2 Kromrif\_Recruit · 118045, 101, 0, -2730, -1850, -30, 0 |
| KromrifGroup5 · - | — | spawn2 Kromrif\_Recruit · 118045, 100, 0, -2690, -1890, -30, 0 |
| KromrifGroup5 · - | — | spawn2 Kromrif\_Recruit · 118045, 99, 0, -2690, -1870, -30, 0 |
| KromrifGroup5 · - | — | spawn2 Kromrif\_Recruit · 118045, 98, 0, -2690, -1850, -30, 0 |
| KromrifGroup5A · - | — | spawn2 Priest\_of\_Zek · 118060, 103, 0, -2730, -1890, -30, 0 |
| KromrifGroup5A · - | — | spawn2 Kromrif\_Warrior · 118059, 102, 0, -2730, -1870, -30, 0 |
| KromrifGroup5A · - | — | spawn2 Kromrif\_Warrior · 118059, 101, 0, -2730, -1850, -30, 0 |
| KromrifGroup5A · - | — | spawn2 Priest\_of\_Zek · 118060, 100, 0, -2690, -1890, -30, 0 |
| KromrifGroup5A · - | — | spawn2 Kromrif\_Warrior · 118059, 99, 0, -2690, -1870, -30, 0 |
| KromrifGroup5A · - | — | spawn2 Kromrif\_Warrior · 118059, 98, 0, -2690, -1850, -30, 0 |
| KromrifGroup5B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 103, 0, -2730, -1890, -30, 0 |
| KromrifGroup5B · - | — | spawn2 Kromrif\_Veteran · 118071, 102, 0, -2730, -1870, -30, 0 |
| KromrifGroup5B · - | — | spawn2 Kromrif\_Veteran · 118071, 101, 0, -2730, -1850, -30, 0 |
| KromrifGroup5B · - | — | spawn2 High\_Priest\_of\_Zek · 118067, 100, 0, -2690, -1890, -30, 0 |
| KromrifGroup5B · - | — | spawn2 Kromrif\_Veteran · 118071, 99, 0, -2690, -1870, -30, 0 |
| KromrifGroup5B · - | — | spawn2 Kromrif\_Veteran · 118071, 98, 0, -2690, -1850, -30, 0 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -150, -75, 107, 64 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -150, -115, 107, 64 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -150, -155, 107, 64 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -150, -195, 107, 64 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -65, -195, 107, 192 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -65, -155, 107, 192 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -65, -115, 107, 192 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -65, -75, 107, 192 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -130, 5, 110, 64 |
| KromrifEliteGuard · - | — | spawn2 Kromrif\_Elite\_Guard · 118047, 0, 0, -90, 5, 110, 192 |
| WarLose · - | — | spawn\_condition "thurgadina", 1, 0 |
| WarLose · - | — | spawn\_condition "thurgadina", 1, 1 |
| WarLose · - | — | spawn\_condition "thurgadina", 2, 1 |
| WarLose · - | — | spawn\_condition "thurgadinb", 4, 0 |
| WarLose · - | — | spawn\_condition "thurgadinb", 4, 1 |
| WarLose · - | — | spawn\_condition "thurgadinb", 5, 1 |
| WarLose · - | — | signal War · 118137, 2 |
| WarLose · - | — | depop\_all 118043 |
| WarLose · - | — | depop\_all 118041 |
| WarLose · - | — | depop\_all 118039 |
| WarLose · - | — | depop\_all 118097 |
| WarLose · - | — | depop\_all 118099 |
| WarLose · - | — | depop\_all 118038 |
| WarLose · - | — | depop\_all 118037 |
| WarLose · - | — | depop 118055 |
| WarLose · - | — | depop 118048 |
| WarLose · - | — | depop 118057 |
| WarLose · - | — | depop 118058 |
| WarLose · - | — | depop 118056 |
| WarLose · - | — | depop 118054 |
| WarLose · - | — | depop 118052 |
| WarLose · - | — | depop\_all 118046 |
| WarLose · - | — | depop\_all 118045 |
| WarLose · - | — | depop\_all 118062 |
| WarLose · - | — | depop\_all 118059 |
| WarLose · - | — | depop\_all 118060 |
| WarLose · - | — | depop\_all 118064 |
| WarLose · - | — | depop\_all 118067 |
| WarLose · - | — | depop\_all 118071 |
| WarLose · - | — | depop 118083 |
| WarLose · - | — | depop |
| NarandiSpawnDepop · - | — | depop\_all 118043 |
| NarandiSpawnDepop · - | — | depop\_all 118041 |
| NarandiSpawnDepop · - | — | depop\_all 118039 |
| NarandiSpawnDepop · - | — | depop\_all 118038 |
| NarandiSpawnDepop · - | — | depop\_all 118037 |
| NarandiSpawnDepop · - | — | depop\_all 118097 |
| NarandiSpawnDepop · - | — | depop\_all 118099 |
| RecruitWaypoint · 950 | e.wp == 8 | KromrifEliteGuard KromrifEliteGuard e • WarLose WarLose e |
| CaptainWaypoint · 959 | e.wp == 8 | KromrifEliteGuard KromrifEliteGuard e • WarLose WarLose e |
| WarriorWaypoint · 968 | e.wp == 8 | KromrifEliteGuard KromrifEliteGuard e • WarLose WarLose e |
| ZekWaypoint · 977 | e.wp == 8 | KromrifEliteGuard KromrifEliteGuard e • WarLose WarLose e |
| GeneralWaypoint · 986 | e.wp == 8 | KromrifEliteGuard KromrifEliteGuard e • WarLose WarLose e |
| VeteranWaypoint · 995 | e.wp == 8 | KromrifEliteGuard KromrifEliteGuard e • WarLose WarLose e |
| HighZekWaypoint · 1004 | e.wp == 8 | KromrifEliteGuard KromrifEliteGuard e • WarLose WarLose e |
| WarlordWaypoint · 1013 | e.wp == 8 | KromrifEliteGuard KromrifEliteGuard e • WarLose WarLose e |
| NarandiWaypoint · 1020 | e.wp == 3 | [L1021 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L1021) Meddling, Engage, warned, fools, likes, match, peril |
| NarandiWaypoint · 1022 | e.wp == 8 | signal War · 118137, 3 • DespawnKromrif DespawnKromrif e • depop 118055 • depop 118048 • depop 118057 • depop 118058 • depop 118056 • depop 118054 • depop 118052 |
| NarandiCombat · 1036 | e.joined | CheckSurvivor CheckSurvivor e • depop 118052 |
| NarandiDeath · - | — | DespawnKromrif DespawnKromrif e |
| NarandiDeath · - | — | signal War · 118137, 2 |
| NarandiDeath · - | — | depop 118054 |
| NarandiDeath · - | — | spawn2 #Seneschal\_Aldikar · 118085, 0, 0, -140, -545, 78, 64 |
| NarandiDeath · - | — | SpawnSurvivors SpawnSurvivors e |
| DespawnKromrif · - | — | depop\_all 118044 |
| DespawnKromrif · - | — | depop\_all 118046 |
| DespawnKromrif · - | — | depop\_all 118045 |
| DespawnKromrif · - | — | depop\_all 118062 |
| DespawnKromrif · - | — | depop\_all 118059 |
| DespawnKromrif · - | — | depop\_all 118060 |
| DespawnKromrif · - | — | depop\_all 118064 |
| DespawnKromrif · - | — | depop\_all 118067 |
| DespawnKromrif · - | — | depop\_all 118071 |
| CheckSurvivor · 1063 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118055) | depop 118055 |
| CheckSurvivor · 1067 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118048) | depop 118048 |
| CheckSurvivor · 1071 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118057) | depop 118057 |
| CheckSurvivor · 1075 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118058) | depop 118058 |
| CheckSurvivor · 1079 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118056) | depop 118056 |
| SpawnSurvivors · 1086 | ChurnSurvive == 1 | spawn2 #Churn\_the\_Axeman · 118092, 0, 0, -130, -525, 78, 144 |
| SpawnSurvivors · 1089 | CorbinSurvive == 1 | spawn2 #Corbin\_Blackwell · 118093, 0, 0, -120, -550, 77, 200 |
| SpawnSurvivors · 1092 | DobbinSurvive == 1 | spawn2 #Dobbin\_Crossaxe · 118094, 0, 0, -125, -565, 78, 227 |
| SpawnSurvivors · 1095 | GaradainSurvive == 1 | spawn2 #Garadain\_Glacierbane · 118095, 0, 0, -140, -570, 78, 0 |
| SpawnSurvivors · 1098 | KarginSurvive == 1 | spawn2 #Kargin\_the\_Archer · 118096, 0, 0, -120, -535, 78, 170 |
| Senschal3Spawn · - | — | signal War · 118137, 4 |
| Senschal3Trade · 1110 | Narandi's head #1739 + Coldain Hero's Insignia Ring #30369 | [L1111 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L1111) Narandi's, Dain, unsheathes, gracious, certain, present, require • [L1117 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L1117) Show, Dain, surviving, quickly, wounded, heroes, report • Faction Coldain #406 100 • Faction Dain Frostreaver IV #405 25 • Faction Kromzek #448 -10 • Faction Kromrif #419 -50 • QuestReward Shorn Head of Narandi #1741 + Ring of Dain Frostreaver IV #30385 · exp 5000 • signal War · 118137, 3 • depop |
| Senschal3Trade · - | — | return\_items NPC, player, e.trade |
| Churn2Trade · 1127 | Shorn Head of Narandi #1741 | [L1128 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L1128) Narandi, Thurgadin, Honor, praises, battle, crown, grace, halls • Faction Coldain #406 100 • Faction Dain Frostreaver IV #405 25 • Faction Kromzek #448 -10 • Faction Kromrif #419 -50 • QuestReward Shorn Head of Narandi #1741 + Crown of Narandi #1746 · exp 5000 • depop |
| Churn2Trade · - | — | return\_items NPC, player, e.trade |
| Corbin2Trade · 1142 | Shorn Head of Narandi #1741 | [L1143 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L1143) Narandi's, Hmm, earring, glowing, special, unhooks, earned · gratitude · variable • Faction Coldain #406 100 • Faction Dain Frostreaver IV #405 25 • Faction Kromzek #448 -10 • Faction Kromrif #419 -50 • QuestReward Shorn Head of Narandi #1741 + Earring of the Frozen Skull #1744 · exp 5000 • depop |
| Corbin2Trade · - | — | return\_items NPC, player, e.trade |
| Dobbin2Trade · 1157 | Shorn Head of Narandi #1741 | [L1158 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L1158) Selia, Rather, New, Tanaan, collectively, enchantments, comprising, confidence, crusaders · greeting · variable • Faction Coldain #406 100 • Faction Dain Frostreaver IV #405 25 • Faction Kromzek #448 -10 • Faction Kromrif #419 -50 • QuestReward Shorn Head of Narandi #1741 + Faceguard of Bentos the Hero #1743 · exp 5000 • depop |
| Dobbin2Trade · - | — | return\_items NPC, player, e.trade |
| Garadain2Trade · 1172 | Shorn Head of Narandi #1741 | [L1173 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L1173) Congratulations, Brell, Farewell, couldn't, friends, protect, removes, returns · variable • Faction Coldain #406 100 • Faction Dain Frostreaver IV #405 25 • Faction Kromzek #448 -10 • Faction Kromrif #419 -50 • QuestReward Shorn Head of Narandi #1741 + Choker of the Wretched #1742 · exp 5000 • depop |
| Garadain2Trade · - | — | return\_items NPC, player, e.trade |
| Kargin2Trade · 1187 | Shorn Head of Narandi #1741 | [L1188 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/encounters/Ring10.lua#L1188) Bastard, Hope, dismembered, knocking, brother, killed, socket • Faction Coldain #406 100 • Faction Dain Frostreaver IV #405 25 • Faction Kromzek #448 -10 • Faction Kromrif #419 -50 • QuestReward Shorn Head of Narandi #1741 + Eye of Narandi #1745 · exp 5000 • depop |
| Kargin2Trade · - | — | return\_items NPC, player, e.trade |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118137 WarSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118137 WarTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.signal 118137 WarSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118022 ZrelikSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118022 ZrelikTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118024 ChurnSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118024 ChurnTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118033 CorbinSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118033 CorbinTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118028 DobbinSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118028 DobbinTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118031 GaradainSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118031 GaradainTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118025 KarginSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118025 KarginTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118029 SenschalSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118029 SenschalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.signal 118029 SenschalSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.trade 118029 SenschalTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118021 SentrySpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118021 SentryWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118021 SentryTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118052 Zrelik2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.trade 118052 Zrelik2Trade |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.say 118052 Zrelik2Say |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118054 Senschal2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.timer 118054 Senschal2Timer |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118055 Churn2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118048 Corbin2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118057 Dobbin2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118058 Garadain2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118056 Kargin2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118045 RecruitWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118046 CaptainWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118059 WarriorWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118060 ZekWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118062 GeneralWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118071 VeteranWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118067 HighZekWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118064 WarlordWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.waypoint\_arrive 118083 NarandiWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.death\_complete 118083 NarandiDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.combat 118083 NarandiCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118085 Senschal3Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.trade 118085 Senschal3Trade |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.trade 118092 Churn2Trade |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.trade 118093 Corbin2Trade |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.trade 118094 Dobbin2Trade |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.trade 118095 Garadain2Trade |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.trade 118096 Kargin2Trade |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118039 RClericSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118041 RGuardSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118097 RCleric2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118099 RGuard2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118038 RAxemanSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Ring10" Event.spawn 118043 RSoldierSpawn |

## T01456

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Murdrick" |
| file · - | — | load\_encounter "Ring10" |

## T01439

**Sentry Badain** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Sentry_Badain.lua)

NPC candidates 118003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Declaration of War #1567 + Coldain Hero's Insignia Ring #30369 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Sentry_Badain.lua#L5) inhabitants, breathes, mountain, deeply, echoes • [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Sentry_Badain.lua#L6) i'll · variable • QuestReward Coldain Hero's Insignia Ring #30369 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn War · 118137, 0, 0, -74, -19, 208, 0 • spawn\_condition "greatdivide", 1, 0 • spawn\_condition "greatdivide", 1, 1 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01457

**shardwurm broodmother** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/shardwurm_broodmother.lua)

NPC candidates 118040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4>5 | NPC.X == -1164 and NPC.Y == -3301 and NPC.Grid == 0 → Harness of Control #30272 | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/shardwurm_broodmother.lua#L6) fortress, harness, shamble, strange, tightly • QuestReward none · XP 20000 · coin 0c 0s 0g 0p • start 54 |
| event\_trade · 4>10 | NPC.X == -1164 and NPC.Y == -3301 and NPC.Grid == 0 → Giants Harness of Control #30274 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/shardwurm_broodmother.lua#L11) Coldain, harness, shamble, strange, tightly, towards • QuestReward none · XP 20000 · coin 0c 0s 0g 0p • set\_timer "korf", 90000 • start 56 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 24 | e.wp == 13 and NPC.Grid == 54 | set\_proximity -2020-65, -2020+65, -2453-65, -2453+65 |
| event\_waypoint\_arrive · 27>31 | e.wp == 17 and NPC.Grid == 56 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118019) | depop 118019 • unique\_spawn #Korf\_Brokenhammer · 118020, 57, 0, -3194, -6207, -367, 0 |
| event\_enter · - | — | spawn2 #Fergul\_Frostsky · 118015, 0, 0, -2397, -2615, 294, 0 |
| event\_enter · - | — | spawn2 #Gralk\_Dwarfkiller · 118012, 0, 0, -2391, -2569, 299, 0 |
| event\_timer · 54 | e.timer == "korf" | unique\_spawn #Relik · 118018, 0, 0, -3171, -6187, -370, 0 • unique\_spawn Korf\_Brokenhammer\_ · 118019, 0, 0, -3194, -6207, -367, 0 • stop\_timer "korf" |

## T01440

**Taskmaster Abyott** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Taskmaster_Abyott.lua)

NPC candidates 118088

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Taskmaster_Abyott.lua#L3) destination, immediate, important, continue, whatever |

## T01441

**Vores the Hunter** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Vores_the_Hunter.lua)

NPC candidates 118079

**Inputs** · hail / wurm / control / theories

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Vores_the_Hunter.lua#L3) Coldain, direction, already, bashin', sniffin, squints · question |
| event\_say · 4 | e.message:findi("wurm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Vores_the_Hunter.lua#L5) Sure'n, shardwurms, outlander, stabbin', kidding, yerself |
| event\_say · 6 | e.message:findi("control") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Vores_the_Hunter.lua#L7) Control, Aye, Break, Domesticate, theories, ain't, found, dogs |
| event\_say · 8 | e.message:findi("theories") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Vores_the_Hunter.lua#L9) Ain't, Unfortunately, Them, somethin', caster's, diagrams, hundread, thinkin' · question |
| event\_trade · 16 | Gem of Persuasion #30270 + Blood Wolf Harness #30249 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/greatdivide/Vores_the_Hunter.lua#L17) Heh, travelin', harness, mother, pretty, wantin · request, directions, question • QuestReward Harness of Control #30272 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

