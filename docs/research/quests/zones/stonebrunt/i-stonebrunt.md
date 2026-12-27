# Stonebrunt Mountains · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a fading erudite apparition](#i06984) · [a heretic apparition](#i06985) · [a spirit](#i06986) · [Disciple Okarote](#i06974) · [Emylie Steelclaws](#i06975) · [Ghost of Ridossan](#i06976) · [Giang Yin](#i06973) · [Jali Kaliio](#i06977) · [Khonza Ayssla](#i06978) · [Miranda](#i06979) · [Mrowro Wirewhisker](#i06980) · [Ridossan the Unliving](#i06981) · [Saemey Wirewhisker](#i06982) · [Shazda Kaekwon](#i06983)

## I06984

**a fading erudite apparition** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/a_fading_erudite_apparition.lua)

NPC candidates 100223

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 329 |
| event\_spawn · - | — | set\_timer "depart", 60000 |
| event\_timer · 12 | e.timer == "depart" | stop\_timer "depart" • depop |

## I06985

**a heretic apparition** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/a_heretic_apparition.lua)

NPC candidates 100225

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 329 |
| event\_spawn · - | — | set\_timer "depart", 60000 |
| event\_timer · 12 | e.timer == "depart" | stop\_timer "depart" • depop |

## I06986

**a spirit** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/a_spirit.lua)

NPC candidates 100029

**Inputs** · hail / form / revenge / earlier campaign

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/a_spirit.lua#L6) \[form\] · Kejekans, apparently, whispering, attempted, listening, referring · hunt |
| event\_say · 7 | e.message:findi("form") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/a_spirit.lua#L8) \[revenge\] · whispering, brightly, commands, explains, rewarded |
| event\_say · 9 | e.message:findi("revenge") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/a_spirit.lua#L10) \[earlier campaign\] · Kejekans, campaign, powerful, whispers, earlier, likened · request, hunt, gratitude, conflict |
| event\_say · 11 | e.message:findi("earlier campaign") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/a_spirit.lua#L12) foolishness, explaining, believed, eventual, hesitant |
| event\_trade · 16 | Grimy Lance #2100 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/a_spirit.lua#L17) lance • [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/a_spirit.lua#L18) Within, Erudite, Despite, appearance, emaciated, condense, humanoid, burning • AddEXP 10000 • SummonItem Idol of Fear #2297 • set\_timer "turn", 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 26 | e.timer == "turn" | stop\_timer "turn" • unique\_spawn Ridossan\_the\_Unliving · 100221, 323, 0, -70, 474, 509, NPC.Heading • depop\_with\_timer |

## I06974

**Disciple Okarote** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Disciple_Okarote.lua)

NPC candidates 100133

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 5 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_death\_complete · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Disciple_Okarote.lua#L8) conscience, hundred, painful, slain, times · hunt |
| event\_death\_complete · - | — | unique\_spawn Ghost\_of\_Ridossan · 100222, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I06975

**Emylie Steelclaws** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Emylie_Steelclaws.lua)

NPC candidates 100195, 100134

**Inputs** · hail / kejek forge / purification process

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Emylie_Steelclaws.lua#L10) \[kejek forge\] · Shalom, Kalaaro, refurbishes, blacksmith, maintain, primary, village |
| event\_say · 11 | e.message:findi("kejek forge") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Emylie_Steelclaws.lua#L12) Titan, Spirits, supernatural, importantly, beneficial, imprisoned, properties |
| event\_say · 13 | e.message:findi("purification process") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Emylie_Steelclaws.lua#L14) Titan, Spirits, Titans, Large, Brick, High, Quality, Ore, Oak, Shaft, Soul, Orb, crystalline, blessings · request |
| event\_trade · 19 | Large Brick of High Quality Ore #10469 + Oak Shaft #10456 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Emylie_Steelclaws.lua#L20) fashions, supplies, hammer, hands • SummonItem Kejekan Smithy Hammer #6981 • Faction Kejek Village #473 10 • Faction Peace Keepers #298 10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06976

**Ghost of Ridossan** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Ghost_of_Ridossan.lua)

NPC candidates 100222

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 60000 |
| event\_spawn · - | — | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Ghost_of_Ridossan.lua#L7) Hand, assisted, rewarded, stranger, ultimate, reward · request, gratitude |
| event\_trade · 10 | Idol of Fear #2297 | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Ghost_of_Ridossan.lua#L11) Suffer, immediately, completely, spectral, letting, begins · standing • SummonItem Soulfiend Lance #2099 • stop\_timer "depop" • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 19 | e.timer == "depop" | stop\_timer "depop" • depop |

## I06973

**Giang Yin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/%2523Giang_Yin.lua)

NPC candidates 100208

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/%2523Giang_Yin.lua#L10) Giang, Yin, approach, creature, standing, beneath, courage |
| event\_trade · 15 | Kejekan Smithy Hammer #6981 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/%2523Giang_Yin.lua#L16) crystalline, blessing, hammer, shadow, souls • SummonItem Soulforge Hammer #6979 • AddEXP 10000 • Faction Kejek Village #473 10 • Faction Peace Keepers #298 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06977

**Jali Kaliio** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua)

NPC candidates 100132

**Inputs** · hail / peaceful intentions / help / khonza ayssla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L10) \[peaceful intentions\] · intentions, outsider, peaceful, visiting, village · greeting, standing, question |
| event\_say · 11 | e.message:findi("peaceful intentions") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L12) enemies, kobolds, trouble, caused, filthy • [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L13) Jali, Kejekan, somewhat, another, glances, patches, strange • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L14) Yuio, accursed, sickness, kobolds, caused, doubt • [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L15) Anger, Jali's, speaks, wracks, face • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L16) \[help\] · greatful, stranger, forever, nothing, assist |
| event\_say · 17 | e.message:findi("help") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L18) \[Khonza Ayssla\] · Yuio, Khonza, Ayssla, affliction, speak, cure, dear, fear · directions, gratitude |
| event\_say · 19 | e.message:findi("khonza ayssla") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L20) Khonza, Ayssla, High, Shaman, Okanjo, Jali, village's, ancient, teaches, worried, assist · directions, standing |
| event\_trade · 25 | Vial of Healing Liquid #6976 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L26) Yuio, disappear, medicine, regains, gently, begin • [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Jali_Kaliio.lua#L27) accept, friend, indeed, reward, ours · gratitude • SummonItem Wakizashi of the Frozen Skies #6952 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06978

**Khonza Ayssla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Khonza_Ayssla.lua)

NPC candidates 100149

**Inputs** · hail / kejek / spirits / jali sent me / fetch them

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Khonza_Ayssla.lua#L10) \[Kejek / spirits\] · Kejek, spirits, welcome, offend, lands · greeting · variable |
| event\_say · 11 | e.message:findi("kejek") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Khonza_Ayssla.lua#L12) Kejek, Klaw, Vah, Shir, Stonebrunt, Mountains, Erudites, persecution, protection, ancestors, continue, location |
| event\_say · 13 | e.message:findi("spirits") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Khonza_Ayssla.lua#L14) protectors, ancestors, devotions, becoming, mystical |
| event\_say · 15 | e.message:findi("jali sent me") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Khonza_Ayssla.lua#L16) \[fetch them\] · Jali, Unfortunately, ingredients, creatures, angered, believe, looking · request, question |
| event\_say · 17 | e.message:findi("fetch them") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Khonza_Ayssla.lua#L18) Panda, Claws, Tiger, Skins, Asp, Poison, Sacs, Bamboo, Shoot, Kejekan, Palm, Fruit, relatively, following · request, directions • SummonItem Burlap Satchel #17884 |
| event\_trade · 24 | Full Gathering Satchel #6975 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Khonza_Ayssla.lua#L25) Jali, Titan, Spirits, works, pray, vial · request • SummonItem Vial of Healing Liquid #6976 • Faction Kejek Village #473 30 • Faction Peace Keepers #298 30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06979

**Miranda** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Miranda.lua)

NPC candidates 100143

**Inputs** · hail / candy / dice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Miranda.lua#L10) \[candy / dice\] · strangers, supposed, parents, candy, guess · request, question |
| event\_say · 11 | e.message:findi("candy") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Miranda.lua#L12) Khonza, Ayssla, cinnesticks, chocolates, chocolate, cherries, covered · standing |
| event\_say · 13 | e.message:findi("dice") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Miranda.lua#L14) kobolds, outside, village, little, found |
| event\_trade · 19 | Chocolate Marr Cherries #19992 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Miranda.lua#L20) Chocolate, cherries, favorite • SummonItem Pouch of Kejek Catnip #20115 • AddEXP 50 • Faction Kejek Village #473 1 • Faction Peace Keepers #298 1 |
| event\_trade · 25 | Tiny Pouch of Bone Dice #2088 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Miranda.lua#L26) found, dice · gratitude • SummonItem Ball of Burlap Yarn #20116 • AddEXP 120 • Faction Kejek Village #473 5 • Faction Peace Keepers #298 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06980

**Mrowro Wirewhisker** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Mrowro_Wirewhisker.lua)

NPC candidates 100130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Kejek Spirit Powder #6980 + Fading Soul Orb #6978 | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Mrowro_Wirewhisker.lua#L10) apparition, performs, shatters, appears, fading • SummonItem Shattered Fading Soul Orb #2577 • spawn2 a\_fading\_erudite\_apparition · 100223, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • Faction Kejek Village #473 10 • Faction Peace Keepers #298 10 • AddEXP 50000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06981

**Ridossan the Unliving** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Ridossan_the_Unliving.lua)

NPC candidates 100221

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Ridossan_the_Unliving.lua#L4) maniacally, begins, gazes, lance, laugh |
| event\_spawn · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Ridossan_the_Unliving.lua#L5) Assist, Kejekan, corporeal, heheheheh, rewarded, brothel, village · conflict |
| event\_waypoint\_arrive · 9 | e.wp == 6 | unique\_spawn Disciple\_Okarote · 100133, 0, 0, -629, 1219, 1028, 79 |

## I06982

**Saemey Wirewhisker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Saemey_Wirewhisker.lua)

NPC candidates 100135

**Inputs** · hail / atrocities / crystalline shadow / soul orbs / spirit powder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Saemey_Wirewhisker.lua#L10) \[atrocities\] · Kejek, atrocities, committing, committed, prevented, affinity · greeting |
| event\_say · 11 | e.message:findi("atrocities") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Saemey_Wirewhisker.lua#L12) \[crystalline shadow\] · Long, Vah, Shir, Heretic, Erudin, Tserrina, Syl, Tor, crystalline, transformed, devastated, abundance, ancestors |
| event\_say · 13 | e.message:findi("crystalline shadow") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Saemey_Wirewhisker.lua#L14) \[soul orbs\] · Tserrina's, Island, Emylie, Steelclaws, Kejek, Titan, Spirits, Ask, purification, crystalline, imprisoned, properties, developed · directions |
| event\_say · 15 | e.message:findi("soul orbs") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Saemey_Wirewhisker.lua#L16) \[spirit powder\] · Simply, apprentice, imprisoned, perfected, ceremony, perform · request |
| event\_say · 17 | e.message:findi("spirit powder") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Saemey_Wirewhisker.lua#L18) Valley, Spiritling, Stone, Jungle, Mountain, Collecting, spiritlings, eventually, disperses, composed, essence · request |
| event\_trade · 23 | Valley Spiritling Stone #6970 + Jungle Spiritling Stone #6971 + Mountain Spiritling Stone #6972 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Saemey_Wirewhisker.lua#L24) Kejek, Spirit, Powder, spiritling, grinds, stones • SummonItem Kejek Spirit Powder #6980 |
| event\_trade · 26 | Kejek Spirit Powder #6980 + Soul Orb #6977 | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Saemey_Wirewhisker.lua#L27) apparition, performs, shatters, appears, ritual • SummonItem Shattered Soul Orb #2576 • spawn2 a\_heretic\_apparition · 100225, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • Faction Kejek Village #473 10 • Faction Peace Keepers #298 10 • AddEXP 50000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06983

**Shazda Kaekwon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Shazda_Kaekwon.lua)

NPC candidates 100150

**Inputs** · hail / trying times / heretics / rognarog

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Shazda_Kaekwon.lua#L11) \[trying times\] · Shalom, village, welcome, humble, trying, times · greeting · variable |
| event\_say · 12 | e.message:findi("trying times") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Shazda_Kaekwon.lua#L13) \[Rognarog / heretics\] · Clan, Kolbok, Rognarog, Infuriated, Kejek, territories, boundaries, practicing, recklessly, sustenance · hunt |
| event\_say · 14 | e.message:findi("heretics") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Shazda_Kaekwon.lua#L15) Fill, Kejek, allegiance, corrupted, sorceries, heretics, invading · gratitude • SummonItem Burlap Satchel #17883 |
| event\_say · 17 | e.message:findi("rognarog") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Shazda_Kaekwon.lua#L18) Rognarog, Infuriated, Clan, Kolbok, Rolfron, Zek, Stonebrunt, creatures, mountains, devotion, devoured, shedding · gratitude, conflict |
| event\_trade · 23 | Satchel of Heretic Heads #6969 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Shazda_Kaekwon.lua#L24) Less, Kejek, assistance, gratitude, repelling, heretics, heretic • SummonItem pool Kejekan Tribal Headband #6955 \| Kejekan Tribal Headband #6955 \| Kejekan Tribal Headband #6955 \| Kejekan Tribal Headband #6955 \| Kejekan Tribal Headband #6955 \| Kejekan Tribal Headband #6955 \| Kejekan Tribal Headband #6955 \| Kejekan Tribal Headband #6955 \| Kejekan Tribal Headband #6955 \| Swiftclaw Sash #6953 • AddMoneyToPP 0, 0, 0, 2, true • Faction Kejek Village #473 10 • Faction Peace Keepers #298 10 • AddEXP 10000 |
| event\_trade · 30 | Kobold Head #6968 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stonebrunt/Shazda_Kaekwon.lua#L31) Rognarog, assistance, actions, crossed, noticed, pleased · gratitude • SummonItem pool Titan Blessed Tanto #6982 \| Titan Blessed Tachi #6983 \| Titan Blessed Bokken #6984 • Faction Kejek Village #473 10 • Faction Peace Keepers #298 10 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

