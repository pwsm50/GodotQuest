# The City of Mist · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a black reaver](#t00488) · [a black reaver](#t00489) · [a black reaver](#t00490) · [a black reaver](#t00491) · [a human skeleton](#t00494) · [Lhranc](#t00484) · [Lhranc](#t00492) · [Lord Rak-Ashiir](#t00485) · [Marl Kastane](#t00486) · [Neh-Ashiir](#t00487) · [Wraith of Jaxion](#t00493)

## T00488

**a black reaver** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90005.lua)

NPC candidates 90005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | otherwise | spawn2 eq.ChooseRandom(90048,90177,90083,90179,90091,90181), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00489

**a black reaver** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90007.lua)

NPC candidates 90007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90007, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | otherwise | unique\_spawn Lord\_Ghiosk · 90010, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00490

**a black reaver** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90008.lua)

NPC candidates 90008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90008, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | otherwise | unique\_spawn #Neh\`Ashiir · 90011, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00491

**a black reaver** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90009.lua)

NPC candidates 90009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90009, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | otherwise | unique\_spawn #Lord\_Rak\`Ashiir · 90013, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00494

**a human skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/a_human_skeleton.lua)

NPC candidates 90000

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/a_human_skeleton.lua#L5) Save, Soul, Wizard, Desp · directions |
| event\_trade · 11 | an Ornate Bottle #12963 | QuestReward bottle of swirling smoke #12966 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00484

**Lhranc** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Lhranc.lua)

NPC candidates 90002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Depop", 7200000 |
| event\_death\_complete · - | — | spawn2 #Marl\_Kastane · 90016, 0, 0, 28.1, 1.4, 7, 192.5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T00492

**Lhranc** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Lhranc.lua)

NPC candidates 90002

**Inputs** · hail / curse / cure

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \< 7 → e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Lhranc.lua#L5) finally, curse, waste, lift, sent |
| event\_say · 3>6 | player:GetFaction(NPC) \< 7 → e.message:findi("curse") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Lhranc.lua#L7) condition, sentenced, eternity, exchange, powerful · standing |
| event\_say · 3>8 | player:GetFaction(NPC) \< 7 → e.message:findi("cure") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Lhranc.lua#L9) Innoruuk, Norrath, innocent, require, valiant, lifted, shadow · request |
| event\_say · 11 | otherwise | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Lhranc.lua#L12) ignore, seems |
| event\_trade · 18>19 | player:GetFactionValue(NPC) \>= -58 → Corrupted Ghoulbane #14367 + Heart of the Innocent #14368 + Head of the Valiant #14369 + Will of Innoruuk #14370 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Lhranc.lua#L20) Centuries, Soon, components, deafening, mortality, suspended, chanting • Faction Truespirit #404 10 • QuestReward Lhranc's Token #14384 · XP 0 · coin 0c 0s 0g 0p • spawn2 #Lhranc · 90015, 0, 0, 85.1, 0.9, 7.8, 192 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00485

**Lord Rak-Ashiir** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Lord_Rak-Ashiir.lua)

NPC candidates 90013, 90014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "faction", 5000 |
| event\_timer · 6 | e.timer == "faction" | set\_proximity NPC.X - 45, NPC.X + 45, NPC.Y - 45, NPC.Y + 45, NPC.Z -5, NPC.Z +5 |
| event\_enter · 12 | player:GetFactionValue(NPC) \< 1800 and player:Admin() \< 80 | AddToHateList player, 1 |
| event\_trade · 20 | Child's Tear #1673 |  |
| event\_trade · 20>21 | Child's Tear #1673 → player:GetFactionValue(NPC) \>= 1800 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Lord_Rak-Ashiir.lua#L22) Cazic, Thule, cazic-thule, repentance, anything, betrayal, daughter · hunt · variable • Faction Truespirit #404 100 • QuestReward none · XP 0 · coin 0c 0s 0g 0p • spawn2 #Lord\_Rak\`Ashiir\_ · 90014, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_trade · 20>27 | Child's Tear #1673 → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Lord_Rak-Ashiir.lua#L28) dedication, discuss, matters, cause, prove • attack player.Name • QuestReward Child's Tear #1673 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00486

**Marl Kastane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Marl_Kastane.lua)

NPC candidates 90016

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 4800000 |
| event\_say · 8>9 | e.message:findi("hail") → player:GetFaction(NPC) \< 7 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Marl_Kastane.lua#L10) Alas, Lhanrc's, possess, worries, others, people, simple · hunt, question |
| event\_trade · 18 | Lhranc's Token #14384 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Marl_Kastane.lua#L19) deliver · request, standing • Faction Truespirit #404 -53 • QuestReward Innoruuk's Curse #14383 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## T00487

**Neh-Ashiir** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Neh-Ashiir.lua)

NPC candidates 90011, 90012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | player:GetFactionValue(NPC) \>= 800 and Engraved Ring #1681 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Neh-Ashiir.lua#L5) Nothing, Brace, vengeance, yourself, ability, defeat, easily · hunt • Faction Truespirit #404 100 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p • spawn2 #Neh\`Ashiir\_ · 90012, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 12 | returned | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Neh-Ashiir.lua#L13) dedication, discuss, matters, cause, prove |

## T00493

**Wraith of Jaxion** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Wraith_of_Jaxion.lua)

NPC candidates 90004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Dull Ruby #10633 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Wraith_of_Jaxion.lua#L5) Hisss, Leave, forever, trapped, spirit, fate · standing • QuestReward Enchanted Ruby #10620 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

