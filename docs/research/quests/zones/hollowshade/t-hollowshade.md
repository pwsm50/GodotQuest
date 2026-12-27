# Hollowshade Moor · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Ahom Guzhin](#t01750) · [Gamali](#t01751) · [Grim Warning](#t01752) · [Guard Kliknaw](#t01753) · [Guard Rawkkun](#t01754) · [Kerr Tiparr](#t01755) · [Owl Warning](#t01756) · [Rittuh Purrik](#t01757) · [script init](#t01762) · [Sergeant Tylah](#t01749) · [Sonic Warning](#t01758) · [Tokk Smippah](#t01759) · [Tolah Rakknak](#t01760) · [war](#t01761)

## T01750

**Ahom Guzhin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua)

NPC candidates 166007

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L3) Journeyman's, Cloak, completely, converse, poorly, place, quick |
| event\_trade · 10 | Cloak of the Dar Khura Journeyman #6267 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L11) Time, journeyman, remember, becomes, haven't, seasons • [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L12) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • QuestReward Ahom's Journal #8466 + Cloak of the Dar Khura Journeyman #6267 |
| event\_trade · 14 | Cloak of the Jharin Journeyman #6159 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L15) Time, journeyman, remember, becomes, haven't, seasons • [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L16) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • QuestReward Ahom's Journal #8466 + Cloak of the Jharin Journeyman #6159 |
| event\_trade · 18 | Cloak of the Khala Dun Journeyman #6222 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L19) Time, journeyman, remember, becomes, haven't, seasons • [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L20) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • QuestReward Ahom's Journal #8466 + Cloak of the Khala Dun Journeyman #6222 |
| event\_trade · 22 | Cloak of the Khati Sha Journeyman #6184 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L23) Time, journeyman, remember, becomes, haven't, seasons • [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L24) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • QuestReward Ahom's Journal #8466 + Cloak of the Khati Sha Journeyman #6184 |
| event\_trade · 26 | Cloak of the Taruun Journeyman #6275 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L27) Time, journeyman, remember, becomes, haven't, seasons • [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Ahom_Guzhin.lua#L28) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • QuestReward Ahom's Journal #8466 + Cloak of the Taruun Journeyman #6275 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01751

**Gamali** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Gamali.lua)

NPC candidates 166090

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Gamali.lua#L3) Glances, grunts, moment, toward, turns, water |
| event\_trade · 11 | Bottle #16598 + Bottle #16598 + Bottle #16598 + Bottle #16598 |  |
| event\_trade · 13 | Bottle #16598 + Bottle #16598 + Bottle #16598 |  |
| event\_trade · 15 | Bottle #16598 + Bottle #16598 |  |
| event\_trade · 17 | Bottle #16598 |  |
| event\_trade · 21 | bottles \> 0 | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Gamali.lua#L23) Gamali, Merchant, Ahlam, distance, errands, quality, staring, assure · standing, question • QuestReward Bottle of fresh water #31761 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01752

**Grim Warning** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Grim_Warning.lua)

NPC candidates 166074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Grim_Warning.lua#L9) Mystic, Grimlings, incantations, murmuring, northwest, surrounds, dubious · greeting |

## T01753

**Guard Kliknaw** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Guard_Kliknaw.lua)

NPC candidates 166078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Daily Status Report #6220 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Guard_Kliknaw.lua#L5) Head, didn't, moment, pretty, report, count · request • Faction Guardians of Shar Vahl #1513 1 • QuestReward Daily Status Report #6221 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01754

**Guard Rawkkun** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Guard_Rawkkun.lua)

NPC candidates 166079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Daily Status Report #6220 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Guard_Rawkkun.lua#L5) Head, didn't, moment, pretty, report, count · request • Faction Guardians of Shar Vahl #1513 1 • QuestReward Daily Status Report #6221 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01755

**Kerr Tiparr** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Kerr_Tiparr.lua)

NPC candidates 166083

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Kerr_Tiparr.lua#L3) Vah, Shir, anything, consider, training, traveler, outpost · greeting, trade |
| event\_trade · 10 | Pot of Spicy Fish Stew #5566 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Kerr_Tiparr.lua#L11) delicious, thanks, empty, bowl · gratitude · variable • QuestReward Empty Stew Bowl #5567 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01756

**Owl Warning** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Owl_Warning.lua)

NPC candidates 166080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Owl_Warning.lua#L9) Owlbears, conspicuously, feathers, control, pierces, screech |

## T01757

**Rittuh Purrik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Rittuh_Purrik.lua)

NPC candidates 166081

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Rittuh_Purrik.lua#L3) Stock, Grimlings, protection, relative, tortured, husband, outpost · greeting · variable |
| event\_trade · 10 | A Folded Note #5573 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Rittuh_Purrik.lua#L11) Looks, rockhopper, backpack, gather, tails, fill · request · variable • QuestReward Rough Leather Backpack #17609 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 13 | Bag of Tails #5582 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Rittuh_Purrik.lua#L14) You're, Miann, She'll, considering, training, citizen, padding, pleased · request • Faction Guardians of Shar Vahl #1513 1 • QuestReward An Exaggerated Report #5577 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01762

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "war" |

## T01749

**Sergeant Tylah** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/%23Sergeant_Tylah.lua)

NPC candidates 166028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/%23Sergeant_Tylah.lua#L3) rockhopper, favorite, boiled, happen, hungry · question · variable |
| event\_trade · 10 | Boiled Rockhopper Egg #3457 + Boiled Rockhopper Egg #3457 + Boiled Rockhopper Egg #3457 + Boiled Rockhopper Egg #3457 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/%23Sergeant_Tylah.lua#L11) Delicious, yourself, acrylia, devours, spirits, trouble · directions, trade · variable • QuestReward Acrylia Flakes #3459 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01758

**Sonic Warning** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Sonic_Warning.lua)

NPC candidates 166064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Sonic_Warning.lua#L9) Eerie, Hollowshade, high-pitched, throughout, victorious, crossing, control |

## T01759

**Tokk Smippah** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Tokk_Smippah.lua)

NPC candidates 166082

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Tokk_Smippah.lua#L3) Tokk, grimling, merchant, together, weren't, working · greeting, question · variable |

## T01760

**Tolah Rakknak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Tolah_Rakknak.lua)

NPC candidates 166084

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/Tolah_Rakknak.lua#L3) Tolah, considering, shopping, always, peruse, prices · request, directions, greeting · variable |

## T01761

**war** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua)

NPC candidates 166053, 166015, 166054, 166051, 166045, 166059, 166055, 166056, 166057, 166046, 166058, 166259, 166151, 166008, 166011, 166009, 166152, 166232

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ScriptSpawn · - | — | set\_timer "Reset", 5000 |
| ScriptTimer · 15 | e.timer == "Reset" | stop\_timer "Reset" • Reset Reset e |
| ScriptTimer · 18 | e.timer == "OwlStart" | [L21 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L21) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L22 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L22) Grimlings, nervously, scurry, south · directions • stop\_timer "OwlStart" • set\_timer "StartWar", 720000 • OwlNPCID OwlNPCID e • NorthAttackerSpawn NorthAttackerSpawn e • GrimDefenderNPCID GrimDefenderNPCID e • SouthDefendSpawn SouthDefendSpawn e |
| ScriptTimer · 27 | e.timer == "GrimStart" | [L30 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L30) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L31 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L31) disoriented, wolves, sonic, east, seem · directions • stop\_timer "GrimStart" • set\_timer "StartWar", 720000 • GrimNPCID GrimNPCID e • SouthAttackerSpawn SouthAttackerSpawn e • SonicDefenderNPCID SonicDefenderNPCID e • EastDefendSpawn EastDefendSpawn e |
| ScriptTimer · 36 | e.timer == "SonicStart" | [L39 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L39) Frenzied, offensive, mounting, howling, aspect, taking • [L40 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L40) Owlbear, frantically, assault, prepare, north · directions • stop\_timer "SonicStart" • set\_timer "StartWar", 720000 • SonicNPCID SonicNPCID e • EastAttackerSpawn EastAttackerSpawn e • OwlDefenderNPCID OwlDefenderNPCID e • NorthDefendSpawn NorthDefendSpawn e |
| ScriptTimer · 45 | e.timer == "StartWar" | DespawnRemaining DespawnRemaining e |
| ScriptTimer · 45>48 | e.timer == "StartWar" → north == "owl" and east == "sonic" and south == "grim" | stop\_timer "StartWar" |
| ScriptTimer · 45>51>52>53 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "owl" and east == "owl" and south == "sonic" → HollowshadeRand \> 50 | [L54 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L54) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L55 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L55) disoriented, wolves, sonic, south, seem · directions • OwlNPCID OwlNPCID e • NorthAttackerSpawn NorthAttackerSpawn e • SonicDefenderNPCID SonicDefenderNPCID e • SouthDefendSpawn SouthDefendSpawn e |
| ScriptTimer · 45>51>52>60 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "owl" and east == "owl" and south == "sonic" → otherwise | [L61 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L61) Frenzied, offensive, mounting, howling, aspect, taking • [L62 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L62) Owlbear, themselves, occupying, positions, stretched, imminent · directions, conflict • SonicNPCID SonicNPCID e • SouthAttackerSpawn SouthAttackerSpawn e |
| ScriptTimer · 45>51>66>67 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "owl" and east == "sonic" and south == "owl" → HollowshadeRand \> 50 | [L68 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L68) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L69 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L69) disoriented, wolves, sonic, east, seem · directions • OwlNPCID OwlNPCID e • SouthAttackerSpawn SouthAttackerSpawn e • SonicDefenderNPCID SonicDefenderNPCID e • EastDefendSpawn EastDefendSpawn e |
| ScriptTimer · 45>51>66>74 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "owl" and east == "sonic" and south == "owl" → otherwise | [L75 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L75) Frenzied, offensive, mounting, howling, aspect, taking • [L76 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L76) Owlbear, themselves, occupying, positions, stretched, imminent · directions, conflict • SonicNPCID SonicNPCID e • EastAttackerSpawn EastAttackerSpawn e |
| ScriptTimer · 45>51>80>81 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "sonic" and east == "owl" and south == "owl" → HollowshadeRand \> 50 | [L82 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L82) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L83 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L83) disoriented, wolves, north, sonic, seem · directions • OwlNPCID OwlNPCID e • EastAttackerSpawn EastAttackerSpawn e • SonicDefenderNPCID SonicDefenderNPCID e • NorthDefendSpawn NorthDefendSpawn e |
| ScriptTimer · 45>51>80>88 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "sonic" and east == "owl" and south == "owl" → otherwise | [L89 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L89) Frenzied, offensive, mounting, howling, aspect, taking • [L90 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L90) Owlbear, themselves, occupying, positions, stretched, imminent · directions, conflict • SonicNPCID SonicNPCID e • NorthAttackerSpawn NorthAttackerSpawn e |
| ScriptTimer · 45>51>94>95 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "sonic" and east == "sonic" and south == "owl" → HollowshadeRand \> 50 | [L96 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L96) Frenzied, offensive, mounting, howling, aspect, taking • [L97 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L97) Owlbear, frantically, assault, prepare, south · directions • SonicNPCID SonicNPCID e • NorthAttackerSpawn NorthAttackerSpawn e • OwlDefenderNPCID OwlDefenderNPCID e • SouthDefendSpawn SouthDefendSpawn e |
| ScriptTimer · 45>51>94>102 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "sonic" and east == "sonic" and south == "owl" → otherwise | [L103 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L103) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L104 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L104) Sonic, frustration, staunchest, defenders, intercept, offensive · directions • OwlNPCID OwlNPCID e • SouthAttackerSpawn SouthAttackerSpawn e |
| ScriptTimer · 45>51>108>109 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "sonic" and east == "owl" and south == "sonic" → HollowshadeRand \> 50 | [L110 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L110) Frenzied, offensive, mounting, howling, aspect, taking • [L111 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L111) Owlbear, frantically, assault, prepare, east · directions • SonicNPCID SonicNPCID e • SouthAttackerSpawn SouthAttackerSpawn e • OwlDefenderNPCID OwlDefenderNPCID e • EastDefendSpawn EastDefendSpawn e |
| ScriptTimer · 45>51>108>116 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "sonic" and east == "owl" and south == "sonic" → otherwise | [L117 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L117) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L118 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L118) Sonic, frustration, staunchest, defenders, intercept, offensive · directions • OwlNPCID OwlNPCID e • EastAttackerSpawn EastAttackerSpawn e |
| ScriptTimer · 45>51>122>123 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "owl" and east == "sonic" and south == "sonic" → HollowshadeRand \> 50 | [L124 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L124) Frenzied, offensive, mounting, howling, aspect, taking • [L125 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L125) Owlbear, frantically, assault, prepare, north · directions • SonicNPCID SonicNPCID e • EastAttackerSpawn EastAttackerSpawn e • OwlDefenderNPCID OwlDefenderNPCID e • NorthDefendSpawn NorthDefendSpawn e |
| ScriptTimer · 45>51>122>130 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "sonic" or east == "sonic" or south == "sonic") → north == "owl" and east == "sonic" and south == "sonic" → otherwise | [L131 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L131) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L132 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L132) Sonic, frustration, staunchest, defenders, intercept, offensive · directions • OwlNPCID OwlNPCID e • NorthAttackerSpawn NorthAttackerSpawn e |
| ScriptTimer · 45>137>138>139 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "owl" and east == "owl" and south == "grim" → HollowshadeRand \> 50 | [L140 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L140) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L141 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L141) Grimlings, nervously, scurry, south · directions • OwlNPCID OwlNPCID e • NorthAttackerSpawn NorthAttackerSpawn e • GrimDefenderNPCID GrimDefenderNPCID e • SouthDefendSpawn SouthDefendSpawn e |
| ScriptTimer · 45>137>138>146 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "owl" and east == "owl" and south == "grim" → otherwise | [L147 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L147) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L148 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L148) Owlbear, themselves, occupying, positions, stretched, imminent · directions, conflict • GrimNPCID GrimNPCID e • SouthAttackerSpawn SouthAttackerSpawn e |
| ScriptTimer · 45>137>152>153 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "owl" and east == "grim" and south == "owl" → HollowshadeRand \> 50 | [L154 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L154) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L155 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L155) Grimlings, nervously, scurry, east · directions • OwlNPCID OwlNPCID e • SouthAttackerSpawn SouthAttackerSpawn e • GrimDefenderNPCID GrimDefenderNPCID e • EastDefendSpawn EastDefendSpawn e |
| ScriptTimer · 45>137>152>160 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "owl" and east == "grim" and south == "owl" → otherwise | [L161 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L161) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L162 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L162) Owlbear, themselves, occupying, positions, stretched, imminent · directions, conflict • GrimNPCID GrimNPCID e • EastAttackerSpawn EastAttackerSpawn e |
| ScriptTimer · 45>137>166>167 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "owl" and south == "owl" → HollowshadeRand \> 50 | [L168 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L168) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L169 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L169) Grimlings, nervously, scurry, north · directions • OwlNPCID OwlNPCID e • EastAttackerSpawn EastAttackerSpawn e • GrimDefenderNPCID GrimDefenderNPCID e • NorthDefendSpawn NorthDefendSpawn e |
| ScriptTimer · 45>137>166>174 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "owl" and south == "owl" → otherwise | [L175 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L175) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L176 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L176) Owlbear, themselves, occupying, positions, stretched, imminent · directions, conflict • GrimNPCID GrimNPCID e • NorthAttackerSpawn NorthAttackerSpawn e |
| ScriptTimer · 45>137>180>181 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "grim" and south == "owl" → HollowshadeRand \> 50 | [L182 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L182) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L183 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L183) Owlbear, frantically, assault, prepare, south · directions • GrimNPCID GrimNPCID e • NorthAttackerSpawn NorthAttackerSpawn e • OwlDefenderNPCID OwlDefenderNPCID e • SouthDefendSpawn SouthDefendSpawn e |
| ScriptTimer · 45>137>180>188 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "grim" and south == "owl" → otherwise | [L189 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L189) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L190 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L190) Grimlings, assistance, inevitable, themselves, undefended, position · hunt • OwlNPCID OwlNPCID e • SouthAttackerSpawn SouthAttackerSpawn e |
| ScriptTimer · 45>137>194>195 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "owl" and south == "grim" → HollowshadeRand \> 50 | [L196 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L196) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L197 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L197) Owlbear, frantically, assault, prepare, east · directions • GrimNPCID GrimNPCID e • SouthAttackerSpawn SouthAttackerSpawn e • OwlDefenderNPCID OwlDefenderNPCID e • EastDefendSpawn EastDefendSpawn e |
| ScriptTimer · 45>137>194>202 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "owl" and south == "grim" → otherwise | [L203 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L203) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L204 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L204) Grimlings, assistance, inevitable, themselves, undefended, northern · hunt • OwlNPCID OwlNPCID e • EastAttackerSpawn EastAttackerSpawn e |
| ScriptTimer · 45>137>208>209 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "owl" and east == "grim" and south == "grim" → HollowshadeRand \> 50 | [L210 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L210) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L211 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L211) Owlbear, frantically, assault, prepare, north · directions • GrimNPCID GrimNPCID e • EastAttackerSpawn EastAttackerSpawn e • OwlDefenderNPCID OwlDefenderNPCID e • NorthDefendSpawn NorthDefendSpawn e |
| ScriptTimer · 45>137>208>216 | e.timer == "StartWar" → (north == "owl" or east == "owl" or south == "owl") and (north == "grim" or east == "grim" or south == "grim") → north == "owl" and east == "grim" and south == "grim" → otherwise | [L217 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L217) Somewhere, Owlbear, unsettling, boulders, distance, scraping, sharpen • [L218 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L218) Grimlings, assistance, inevitable, themselves, undefended, position · hunt • OwlNPCID OwlNPCID e • NorthAttackerSpawn NorthAttackerSpawn e |
| ScriptTimer · 45>223>224>225 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "sonic" and east == "sonic" and south == "grim" → HollowshadeRand \> 50 | [L226 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L226) Frenzied, offensive, mounting, howling, aspect, taking • [L227 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L227) Grimlings, nervously, scurry, south · directions • SonicNPCID SonicNPCID e • NorthAttackerSpawn NorthAttackerSpawn e • GrimDefenderNPCID GrimDefenderNPCID e • SouthDefendSpawn SouthDefendSpawn e |
| ScriptTimer · 45>223>224>232 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "sonic" and east == "sonic" and south == "grim" → otherwise | [L233 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L233) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L234 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L234) Sonic, frustration, staunchest, defenders, intercept, offensive · directions • GrimNPCID GrimNPCID e • SouthAttackerSpawn SouthAttackerSpawn e |
| ScriptTimer · 45>223>238>239 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "sonic" and east == "grim" and south == "sonic" → HollowshadeRand \> 50 | [L240 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L240) Frenzied, offensive, mounting, howling, aspect, taking • [L241 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L241) Grimlings, nervously, scurry, east · directions • SonicNPCID SonicNPCID e • SouthAttackerSpawn SouthAttackerSpawn e • GrimDefenderNPCID GrimDefenderNPCID e • EastDefendSpawn EastDefendSpawn e |
| ScriptTimer · 45>223>238>246 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "sonic" and east == "grim" and south == "sonic" → otherwise | [L247 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L247) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L248 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L248) Sonic, frustration, staunchest, defenders, intercept, offensive · directions • GrimNPCID GrimNPCID e • EastAttackerSpawn EastAttackerSpawn e |
| ScriptTimer · 45>223>252>253 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "sonic" and south == "sonic" → HollowshadeRand \> 50 | [L254 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L254) Frenzied, offensive, mounting, howling, aspect, taking • [L255 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L255) Grimlings, nervously, scurry, north · directions • SonicNPCID SonicNPCID e • EastAttackerSpawn EastAttackerSpawn e • GrimDefenderNPCID GrimDefenderNPCID e • NorthDefendSpawn NorthDefendSpawn e |
| ScriptTimer · 45>223>252>260 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "sonic" and south == "sonic" → otherwise | [L261 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L261) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L262 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L262) Sonic, frustration, staunchest, defenders, intercept, offensive · directions • GrimNPCID GrimNPCID e • NorthAttackerSpawn NorthAttackerSpawn e |
| ScriptTimer · 45>223>266>267 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "grim" and south == "sonic" → HollowshadeRand \> 50 | [L268 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L268) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L269 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L269) disoriented, wolves, sonic, south, seem · directions • GrimNPCID GrimNPCID e • NorthAttackerSpawn NorthAttackerSpawn e • SonicDefenderNPCID SonicDefenderNPCID e • SouthDefendSpawn SouthDefendSpawn e |
| ScriptTimer · 45>223>266>274 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "grim" and south == "sonic" → otherwise | [L275 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L275) Frenzied, offensive, mounting, howling, aspect, taking • [L276 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L276) Grimlings, assistance, inevitable, themselves, undefended, position · hunt • SonicNPCID SonicNPCID e • SouthAttackerSpawn SouthAttackerSpawn e |
| ScriptTimer · 45>223>280>281 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "sonic" and south == "grim" → HollowshadeRand \> 50 | [L282 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L282) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L283 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L283) disoriented, wolves, sonic, east, seem · directions • GrimNPCID GrimNPCID e • SouthAttackerSpawn SouthAttackerSpawn e • SonicDefenderNPCID SonicDefenderNPCID e • EastDefendSpawn EastDefendSpawn e |
| ScriptTimer · 45>223>280>288 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "grim" and east == "sonic" and south == "grim" → otherwise | [L289 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L289) Frenzied, offensive, mounting, howling, aspect, taking • [L290 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L290) Grimlings, assistance, inevitable, themselves, undefended, northern · hunt • SonicNPCID SonicNPCID e • EastAttackerSpawn EastAttackerSpawn e |
| ScriptTimer · 45>223>294>295 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "sonic" and east == "grim" and south == "grim" → HollowshadeRand \> 50 | [L296 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L296) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy • [L297 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L297) disoriented, wolves, north, sonic, seem · directions • GrimNPCID GrimNPCID e • EastAttackerSpawn EastAttackerSpawn e • SonicDefenderNPCID SonicDefenderNPCID e • NorthDefendSpawn NorthDefendSpawn e |
| ScriptTimer · 45>223>294>302 | e.timer == "StartWar" → (north == "sonic" or east == "sonic" or south == "sonic") and (north == "grim" or east == "grim" or south == "grim") → north == "sonic" and east == "grim" and south == "grim" → otherwise | [L303 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L303) Frenzied, offensive, mounting, howling, aspect, taking • [L304 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L304) Grimlings, assistance, inevitable, themselves, undefended, position · hunt • SonicNPCID SonicNPCID e • NorthAttackerSpawn NorthAttackerSpawn e |
| ScriptTimer · 310 | e.timer == "victory" | stop\_timer "StartWar" • stop\_timer "victory" • set\_timer "GuardPostCond", 90000 |
| ScriptTimer · 310>314 | e.timer == "victory" → north == "owl" and east == "owl" and south == "owl" | [L315 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L315) Skriat, Chakku, piercing, owlbear, screech, mother, shaken • [L317 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L317) Guards, Grab, Shar, Vahl, Hurry, merchants, retreat, battle, carry • spawn\_condition "hollowshade", 6, 1 • GuardPostLeave GuardPostLeave e |
| ScriptTimer · 310>319 | e.timer == "victory" → north == "sonic" and east == "sonic" and south == "sonic" | [L320 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L320) triumphant, calling, emanate, howling, someone • [L322 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L322) Grab, Shar, Vahl, retreat, wolves, carry • spawn\_condition "hollowshade", 5, 1 • GuardPostLeave GuardPostLeave e |
| ScriptTimer · 310>324 | e.timer == "victory" → north == "grim" and east == "grim" and south == "grim" | [L325 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L325) Grimling, Chieftain, Bow, everything, rightful, witness, master, shouts · conflict • [L327 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L327) Grimling, Chieftain, Prince, Fill, swamplands, cleansed, presence, strength, shouts • spawn\_condition "hollowshade", 7, 1 • GuardPostLeave GuardPostLeave e |
| ScriptTimer · 330 | e.timer == "GuardPostCond" | stop\_timer "GuardPostCond" • spawn\_condition "hollowshade", 1, 0 |
| ScriptSignal · 337 | e.signal == 1 | set\_timer "OwlStart", 5000 |
| ScriptSignal · 339 | e.signal == 2 | set\_timer "GrimStart", 5000 |
| ScriptSignal · 341 | e.signal == 3 | set\_timer "SonicStart", 5000 |
| ScriptSignal · 343 | e.signal == 4 | set\_timer "victory", 15000 |
| ScriptSignal · 345 | e.signal == 5 | set\_timer "Reset", 10000 • stop\_timer "GuardPostCond" |
| DespawnRemaining · - | — | depop\_all 166058 |
| DespawnRemaining · - | — | depop\_all 166055 |
| DespawnRemaining · - | — | depop\_all 166056 |
| DespawnRemaining · - | — | depop\_all 166057 |
| DespawnRemaining · - | — | depop\_all 166046 |
| DespawnRemaining · - | — | depop\_all 166053 |
| DespawnRemaining · - | — | depop\_all 166054 |
| DespawnRemaining · - | — | depop\_all 166015 |
| Reset · - | — | spawn\_condition "hollowshade", 1, 0 |
| Reset · - | — | spawn\_condition "hollowshade", 1, 1 |
| Reset · - | — | spawn\_condition "hollowshade", 2, 1 |
| Reset · - | — | spawn\_condition "hollowshade", 3, 1 |
| Reset · - | — | spawn\_condition "hollowshade", 4, 1 |
| Reset · - | — | spawn\_condition "hollowshade", 5, 0 |
| Reset · - | — | spawn\_condition "hollowshade", 6, 0 |
| Reset · - | — | spawn\_condition "hollowshade", 7, 0 |
| Reset · - | — | spawn\_condition "hollowshade", 8, 0 |
| Reset · - | — | spawn\_condition "hollowshade", 9, 0 |
| Reset · - | — | spawn\_condition "hollowshade", 10, 0 |
| Reset · - | — | spawn\_condition "hollowshade", 11, 0 |
| Reset · - | — | spawn\_condition "hollowshade", 12, 0 |
| Reset · - | — | spawn\_condition "hollowshade", 13, 0 |
| chieftainDeath · 384 | WarStart == 0 | signal SpawnManScripted · 166232, 1 |
| SonicPackDeath · 391 | WarStart == 0 | signal SpawnManScripted · 166232, 2 |
| SonicGhowlikDeath · 398 | WarStart == 0 | signal SpawnManScripted · 166232, 2 |
| OwlChaDeath · 405 | WarStart == 0 | signal SpawnManScripted · 166232, 3 |
| OwlChuDeath · 412 | WarStart == 0 | signal SpawnManScripted · 166232, 3 |
| OwlDenDeath · 419 | WarStart == 0 | signal SpawnManScripted · 166232, 3 |
| NorthDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, 1157, 2171, 165, 170 |
| NorthDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, 1137, 2151, 165, 170 |
| NorthDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, 1145, 2132, 165, 170 |
| EastDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, -2718, 536, 55, 72 |
| EastDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, -2716, 551, 55, 72 |
| EastDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, -2720, 568, 55, 72 |
| SouthDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, -618, -2763, 59, 0 |
| SouthDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, -621, -2771, 60, 0 |
| SouthDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, -605, -2760, 59, 0 |
| SouthDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, -627, -2764, 58, 0 |
| SouthDefendSpawn · - | — | spawn2 a\_grimling\_defender · DefNPC\_ID, 0, 0, -609, -2767, 61, 0 |
| NorthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID1, 73, 0, 1390, 2160, 165, 0 |
| NorthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID2, 73, 0, 1417, 2164, 160, 0 |
| NorthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID2, 73, 0, 1429, 2167, 155, 0 |
| NorthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID3, 73, 0, 1444, 2170, 155, 0 |
| NorthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID3, 73, 0, 1463, 2175, 150, 0 |
| EastAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID1, 72, 0, -2918, 541, 60, 0 |
| EastAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID2, 72, 0, -2898, 542, 60, 0 |
| EastAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID2, 72, 0, -2875, 544, 60, 0 |
| EastAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID3, 72, 0, -2857, 546, 60, 0 |
| EastAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID3, 72, 0, -2839, 548, 60, 0 |
| SouthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID1, 71, 0, -1714, -1776, -122, 0 |
| SouthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID2, 71, 0, -1702, -1767, -118, 0 |
| SouthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID2, 71, 0, -1687, -1763, -114, 0 |
| SouthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID3, 71, 0, -1652, -1751, -117, 0 |
| SouthAttackerSpawn · - | — | spawn2 a\_grimling\_invader · NPC\_ID3, 71, 0, -1640, -1720, -120, 0 |
| OwlWaypoint · 550 | NPC.Grid == 71 and e.wp == 5 | [L555 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L555) Owlbear, screeches, swampland, filled, claim, ears · directions • spawn\_condition "hollowshade", 3, 0 • spawn\_condition "hollowshade", 11, 0 • spawn\_condition "hollowshade", 10, 1 • depop\_all 166046 • depop |
| OwlWaypoint · 550>556 | NPC.Grid == 71 and e.wp == 5 → north == "owl" and east == "owl" and south == "owl" | signal SpawnManScripted · 166232, 4 |
| OwlWaypoint · 561 | NPC.Grid == 72 and e.wp == 11 | [L566 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L566) Owlbear, cavernous, recovered, delight, screech, having · directions • spawn\_condition "hollowshade", 8, 0 • spawn\_condition "hollowshade", 9, 0 • spawn\_condition "hollowshade", 2, 1 • depop\_all 166046 • depop |
| OwlWaypoint · 561>567 | NPC.Grid == 72 and e.wp == 11 → north == "owl" and east == "owl" and south == "owl" | signal SpawnManScripted · 166232, 4 |
| OwlWaypoint · 572 | NPC.Grid == 73 and e.wp == 20 | [L577 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L577) Owlbear, remaining, survivors, southern, shores, chase • spawn\_condition "hollowshade", 4, 0 • spawn\_condition "hollowshade", 13, 0 • spawn\_condition "hollowshade", 12, 1 • depop\_all 166046 • depop |
| OwlWaypoint · 572>578 | NPC.Grid == 73 and e.wp == 20 → north == "owl" and east == "owl" and south == "owl" | signal SpawnManScripted · 166232, 4 |
| SonicWaypoint · 587 | NPC.Grid == 71 and e.wp == 5 | [L592 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L592) Sonic, delighted, recovered, together, cavern, unison · directions • spawn\_condition "hollowshade", 10, 0 • spawn\_condition "hollowshade", 11, 0 • spawn\_condition "hollowshade", 3, 1 • depop\_all 166058 • depop |
| SonicWaypoint · 587>593 | NPC.Grid == 71 and e.wp == 5 → north == "sonic" and east == "sonic" and south == "sonic" | signal SpawnManScripted · 166232, 4 |
| SonicWaypoint · 598 | NPC.Grid == 72 and e.wp == 11 | [L603 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L603) Sonic, celebration, inhabitants, northern, overrun, having • spawn\_condition "hollowshade", 2, 0 • spawn\_condition "hollowshade", 9, 0 • spawn\_condition "hollowshade", 8, 1 • depop\_all 166058 • depop |
| SonicWaypoint · 598>604 | NPC.Grid == 72 and e.wp == 11 → north == "sonic" and east == "sonic" and south == "sonic" | signal SpawnManScripted · 166232, 4 |
| SonicWaypoint · 609 | NPC.Grid == 73 and e.wp == 20 | [L614 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L614) Sonic, themselves, remaining, survivors, southern, shores · hunt • spawn\_condition "hollowshade", 4, 0 • spawn\_condition "hollowshade", 12, 0 • spawn\_condition "hollowshade", 13, 1 • depop\_all 166058 • depop |
| SonicWaypoint · 609>615 | NPC.Grid == 73 and e.wp == 20 → north == "sonic" and east == "sonic" and south == "sonic" | signal SpawnManScripted · 166232, 4 |
| Grim1Waypoint · 624 | NPC.Grid == 71 and e.wp == 5 | [L629 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L629) Grimling, celebration, victory, across, sounds, swamp · directions • spawn\_condition "hollowshade", 10, 0 • spawn\_condition "hollowshade", 3, 0 • spawn\_condition "hollowshade", 11, 1 • depop\_all 166056 • depop\_all 166057 • depop\_all 166055 • depop |
| Grim1Waypoint · 624>630 | NPC.Grid == 71 and e.wp == 5 → north == "grim" and east == "grim" and south == "grim" | signal SpawnManScripted · 166232, 4 |
| Grim1Waypoint · 637 | NPC.Grid == 72 and e.wp == 11 | [L642 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L642) Grimlings, chattering, resounds, excited, network, caves · directions • spawn\_condition "hollowshade", 2, 0 • spawn\_condition "hollowshade", 8, 0 • spawn\_condition "hollowshade", 9, 1 • depop\_all 166056 • depop\_all 166057 • depop\_all 166055 • depop |
| Grim1Waypoint · 637>643 | NPC.Grid == 72 and e.wp == 11 → north == "grim" and east == "grim" and south == "grim" | signal SpawnManScripted · 166232, 4 |
| Grim1Waypoint · 650 | NPC.Grid == 73 and e.wp == 20 | [L655 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L655) Grimlings, celebration, ancestral, reclaimed, southern, hosting • spawn\_condition "hollowshade", 13, 0 • spawn\_condition "hollowshade", 12, 0 • spawn\_condition "hollowshade", 4, 1 • depop\_all 166056 • depop\_all 166057 • depop\_all 166055 • depop |
| Grim1Waypoint · 650>656 | NPC.Grid == 73 and e.wp == 20 → north == "grim" and east == "grim" and south == "grim" | signal SpawnManScripted · 166232, 4 |
| Grim2Waypoint · 667 | NPC.Grid == 71 and e.wp == 5 | [L672 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L672) Grimling, celebration, victory, across, sounds, swamp · directions • spawn\_condition "hollowshade", 10, 0 • spawn\_condition "hollowshade", 3, 0 • spawn\_condition "hollowshade", 11, 1 • depop\_all 166057 • depop\_all 166055 • depop\_all 166056 • depop |
| Grim2Waypoint · 667>673 | NPC.Grid == 71 and e.wp == 5 → north == "grim" and east == "grim" and south == "grim" | signal SpawnManScripted · 166232, 4 |
| Grim2Waypoint · 680 | NPC.Grid == 72 and e.wp == 11 | [L685 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L685) Grimlings, chattering, resounds, excited, network, caves · directions • spawn\_condition "hollowshade", 2, 0 • spawn\_condition "hollowshade", 8, 0 • spawn\_condition "hollowshade", 9, 1 • depop\_all 166057 • depop\_all 166055 • depop\_all 166056 • depop |
| Grim2Waypoint · 680>686 | NPC.Grid == 72 and e.wp == 11 → north == "grim" and east == "grim" and south == "grim" | signal SpawnManScripted · 166232, 4 |
| Grim2Waypoint · 693 | NPC.Grid == 73 and e.wp == 20 | [L698 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L698) Grimlings, celebration, ancestral, reclaimed, southern, hosting • spawn\_condition "hollowshade", 13, 0 • spawn\_condition "hollowshade", 12, 0 • spawn\_condition "hollowshade", 4, 1 • depop\_all 166057 • depop\_all 166055 • depop\_all 166056 • depop |
| Grim2Waypoint · 693>699 | NPC.Grid == 73 and e.wp == 20 → north == "grim" and east == "grim" and south == "grim" | signal SpawnManScripted · 166232, 4 |
| Grim3Waypoint · 710 | NPC.Grid == 71 and e.wp == 5 | [L715 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L715) Grimling, celebration, victory, across, sounds, swamp · directions • spawn\_condition "hollowshade", 10, 0 • spawn\_condition "hollowshade", 3, 0 • spawn\_condition "hollowshade", 11, 1 • depop\_all 166055 • depop\_all 166056 • depop\_all 166057 • depop |
| Grim3Waypoint · 710>716 | NPC.Grid == 71 and e.wp == 5 → north == "grim" and east == "grim" and south == "grim" | signal SpawnManScripted · 166232, 4 |
| Grim3Waypoint · 723 | NPC.Grid == 72 and e.wp == 11 | [L728 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L728) Grimlings, chattering, resounds, excited, network, caves · directions • spawn\_condition "hollowshade", 2, 0 • spawn\_condition "hollowshade", 8, 0 • spawn\_condition "hollowshade", 9, 1 • depop\_all 166055 • depop\_all 166056 • depop\_all 166057 • depop |
| Grim3Waypoint · 723>729 | NPC.Grid == 72 and e.wp == 11 → north == "grim" and east == "grim" and south == "grim" | signal SpawnManScripted · 166232, 4 |
| Grim3Waypoint · 736 | NPC.Grid == 73 and e.wp == 20 | [L741 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L741) Grimlings, celebration, ancestral, reclaimed, southern, hosting • spawn\_condition "hollowshade", 13, 0 • spawn\_condition "hollowshade", 12, 0 • spawn\_condition "hollowshade", 4, 1 • depop\_all 166055 • depop\_all 166056 • depop\_all 166057 • depop |
| Grim3Waypoint · 736>742 | NPC.Grid == 73 and e.wp == 20 → north == "grim" and east == "grim" and south == "grim" | signal SpawnManScripted · 166232, 4 |
| GarzemortDeath · - | — | [L753 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L753) Garzemort, Small, Master, resurrection, descends, grimling, owlbears, prince's · request, directions, conflict |
| GarzemortDeath · - | — | signal SpawnManScripted · 166232, 5 |
| GnarlickDeath · - | — | [L757 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L757) Gnarlick's, respectful, swamplands, grimlings, successor, bringing · conflict |
| GnarlickDeath · - | — | signal SpawnManScripted · 166232, 5 |
| ChakkuDeath · - | — | [L761 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hollowshade/encounters/war.lua#L761) Skriat, Chakku, Grimling, Fortunately, Owlbear, swamplands, collapses, denmother, bringing, defeated |
| ChakkuDeath · - | — | signal SpawnManScripted · 166232, 5 |
| OwlDefSpawn · 767 | client\_list ~= nil | set\_timer "depop", 600000 |
| OwlDefSpawn · 769 | otherwise | set\_timer "depop", 60000 |
| OwlDefTimer · - | — | stop\_timer "depop" |
| OwlDefTimer · - | — | depop |
| SonicDefSpawn · 791 | client\_list ~= nil | set\_timer "depop", 600000 |
| SonicDefSpawn · 793 | otherwise | set\_timer "depop", 60000 |
| SonicDefTimer · - | — | stop\_timer "depop" |
| SonicDefTimer · - | — | depop |
| GrimDefSpawn · 815 | client\_list ~= nil | set\_timer "depop", 600000 |
| GrimDefSpawn · 817 | otherwise | set\_timer "depop", 60000 |
| GrimDefTimer · - | — | stop\_timer "depop" |
| GrimDefTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.spawn 166053 OwlDefSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.timer 166053 OwlDefTimer |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.combat 166053 OwlDefCombat |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.spawn 166015 SonicDefSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.timer 166015 SonicDefTimer |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.combat 166015 SonicDefCombat |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.spawn 166054 GrimDefSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.timer 166054 GrimDefTimer |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.combat 166054 GrimDefCombat |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.death 166051 GarzemortDeath |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.death 166045 GnarlickDeath |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.death 166059 ChakkuDeath |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.waypoint\_arrive 166055 Grim1Waypoint |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.waypoint\_arrive 166056 Grim2Waypoint |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.waypoint\_arrive 166057 Grim3Waypoint |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.waypoint\_arrive 166046 OwlWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.waypoint\_arrive 166058 SonicWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.death 166259 chieftainDeath |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.death 166151 SonicPackDeath |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.death 166008 SonicGhowlikDeath |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.death 166011 OwlChaDeath |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.death 166009 OwlChuDeath |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.death 166152 OwlDenDeath |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.spawn 166232 ScriptSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.timer 166232 ScriptTimer |
| event\_encounter\_load · - | — | register\_npc\_event "war" Event.signal 166232 ScriptSignal |

