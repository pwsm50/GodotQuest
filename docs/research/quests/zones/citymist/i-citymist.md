# The City of Mist · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a black reaver](#i00886) · [a black reaver](#i00887) · [a black reaver](#i00888) · [a black reaver](#i00889) · [a black reaver](#i00890) · [a human skeleton](#i00893) · [Lhranc](#i00880) · [Lhranc](#i00891) · [Lord Rak-Ashiir](#i00881) · [Lord Rak-Ashiir](#i00882) · [Marl Kastane](#i00883) · [Neh-Ashiir](#i00884) · [Neh-Ashiir](#i00885) · [Wraith of Jaxion](#i00892)

## I00886

**a black reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/90000.lua)

NPC candidates 90000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 12 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90000, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 14 | otherwise | spawn2 #Neh\`Ashiir · 90184, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00887

**a black reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/90010.lua)

NPC candidates 90010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 10 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90010, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 12 | otherwise | unique\_spawn #Lord\_Rak\`Ashiir · 90174, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00888

**a black reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/90012.lua)

NPC candidates 90012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 11 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90012, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 13 | otherwise | unique\_spawn Lord\_Ghiosk · 90180, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00889

**a black reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/90192.lua)

NPC candidates 90192

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 12 | roll \<= 15 | unique\_spawn #Neh\`Ashiir · 90184, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 14 | otherwise | spawn2 a\_black\_reaver · 90192, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00890

**a black reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/90199.lua)

NPC candidates 90199

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 10 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90199, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 12 | otherwise | spawn2 eq.ChooseRandom(90210,90211,90201,90203,90218,90219), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00893

**a human skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/a_human_skeleton.lua)

NPC candidates 90167, 90212, 90170

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/a_human_skeleton.lua#L5) Save, Soul, Wizard, Desp · directions |
| event\_trade · 12 | Ornate Bottle #12963 | QuestReward Bottle of Swirling Smoke #12966 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00880

**Lhranc** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Lhranc.lua)

NPC candidates 90093, 90221

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |

## I00891

**Lhranc** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/Lhranc.lua)

NPC candidates 90093, 90221

**Inputs** · hail / curse / cure

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \> 42 → e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/Lhranc.lua#L11) finally, curse, waste, lift, sent |
| event\_say · 9>12 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \> 42 → e.message:findi("curse") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/Lhranc.lua#L13) condition, sentenced, eternity, exchange, powerful · standing |
| event\_say · 9>14 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \> 42 → e.message:findi("cure") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/Lhranc.lua#L15) Innoruuk, Norrath, innocent, require, valiant, lifted, shadow · request |
| event\_say · 17 | otherwise | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/Lhranc.lua#L18) ignore, seems |
| event\_trade · 24 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 72 and Corrupted Ghoulbane #14367 + Heart of the Innocent #14368 + Head of the Valiant #14369 + Will of Innoruuk #14370 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/Lhranc.lua#L26) Centuries, mortality, enjoyed, fruits, myself, passed • Faction Truespirit #404 10 • spawn2 #Lhranc · 90187, 0, 0, 85.1, 0.9, 7.8, 192 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00881

**Lord Rak-Ashiir** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Lord_Rak-Ashiir.lua)

NPC candidates 90174, 90183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "faction", 5000 |
| event\_timer · 6 | e.timer == "faction" | set\_proximity NPC.X - 45, NPC.X + 45, NPC.Y - 45, NPC.Y + 45, NPC.Z -5, NPC.Z +5 |
| event\_enter · 12 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \< 1800 and player:Admin() \< 80 | AddToHateList player, 1 |
| event\_trade · 20 | Child's Tear #1673 |  |
| event\_trade · 20>21 | Child's Tear #1673 → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 1800 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Lord_Rak-Ashiir.lua#L22) Cazic, Thule, cazic-thule, repentance, anything, betrayal, daughter · hunt · variable • Faction Truespirit #404 100 • spawn2 #Lord\_Rak\`Ashiir\_ · 90183, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_trade · 20>27 | Child's Tear #1673 → otherwise | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Lord_Rak-Ashiir.lua#L28) dedication, discuss, matters, cause, prove • attack player.Name • QuestReward Child's Tear #1673 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00882

**Lord Rak-Ashiir** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Lord_Rak-Ashiir_.lua)

NPC candidates 90174, 90183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |

## I00883

**Marl Kastane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Marl_Kastane.lua)

NPC candidates 90189

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 4800000 |
| event\_say · 8>9 | e.message:findi("hail") → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \> 82 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Marl_Kastane.lua#L10) Alas, Lhanrc's, possess, worries, others, people, simple · hunt, question |
| event\_trade · 18 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \> 82 and Lhranc's Token #14384 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Marl_Kastane.lua#L19) deliver · request, standing • Faction Truespirit #404 -53 • QuestReward Innoruuk's Curse #14383 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00884

**Neh-Ashiir** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Neh-Ashiir.lua)

NPC candidates 90184, 90181

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 800 and Engraved Ring #1681 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Neh-Ashiir.lua#L5) Nothing, Brace, vengeance, yourself, ability, defeat, easily · hunt • Faction Truespirit #404 100 • QuestReward exp 5000 • spawn2 #Neh\`Ashiir\_ · 90181, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 12 | returned | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Neh-Ashiir.lua#L13) dedication, discuss, matters, cause, prove |

## I00885

**Neh-Ashiir** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/%2523Neh-Ashiir_.lua)

NPC candidates 90184, 90181

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |

## I00892

**Wraith of Jaxion** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/Wraith_of_Jaxion.lua)

NPC candidates 90204, 90185

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Dull Ruby #10633 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/citymist/Wraith_of_Jaxion.lua#L5) Hisss, Leave, forever, trapped, spirit, fate · standing • QuestReward Enchanted Ruby #10620 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

