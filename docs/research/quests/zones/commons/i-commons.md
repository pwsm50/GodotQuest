# West Commonlands · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Broken Claw Bandit](#i00972) · [a Dervish Cutthroat](#i00973) · [a Dervish Thug](#i00974) · [a Tortured Revenant](#i00975) · [Bealya Tanilsuia](#i00960) · [Duggin Scumber](#i00961) · [Guard Colin](#i00962) · [Guard Valon](#i00963) · [Jahsohn Aksot](#i00964) · [Kizdean Gix](#i00965) · [Mojax Hikspin](#i00966) · [Noresa Sparkle](#i00967) · [Ranvigoz Tonsmith](#i00968) · [Simon Aldicott](#i00969) · [Timtok Tonsmith](#i00970) · [Wallin Slyfoot](#i00971)

## I00972

**a Broken Claw Bandit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/a_Broken_Claw_Bandit.lua)

NPC candidates 21156

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/a_Broken_Claw_Bandit.lua#L8) Time · conflict · variable |

## I00973

**a Dervish Cutthroat** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/a_Dervish_Cutthroat.lua)

NPC candidates 21111, 21080, 21113, 21081, 21114, 21025, 21104, 21024, 21022, 21105, 21083, 21023, 21082, 21103, 21021, 21085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | NPC.Race == 54 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/a_Dervish_Cutthroat.lua#L9) Orc, weapons, blood, spill, stomp, kill · hunt, conflict |
| event\_combat · 10 | otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/a_Dervish_Cutthroat.lua#L11) Time · conflict · variable |

## I00974

**a Dervish Thug** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/a_Dervish_Thug.lua)

NPC candidates 21015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/a_Dervish_Thug.lua#L8) Time · conflict · variable |

## I00975

**a Tortured Revenant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/a_Tortured_Revenant.lua)

NPC candidates 21031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |
| event\_death\_complete · - | — | signal Simon\_Aldicott · 21011, 66 |

## I00960

**Bealya Tanilsuia** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Bealya_Tanilsuia.lua)

Empty file. No dialogue inferred.

## I00961

**Duggin Scumber** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Duggin_Scumber.lua)

NPC candidates 21136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Duggin_Scumber.lua#L5) steals, note, runs |
| event\_spawn · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Duggin_Scumber.lua#L6) Aha, Foolish, Qeynite, superior, whatever, yourself, catch, found |
| event\_spawn · - | — | Faction Knights of Truth #281 1 |
| event\_spawn · - | — | Faction Dismal Rage #271 -1 |
| event\_spawn · - | — | Faction The Freeport Militia #330 -1 |
| event\_spawn · - | — | Faction Steel Warriors #311 1 |
| event\_spawn · - | — | Faction Priests of Marr #362 1 |
| event\_spawn · - | — | set\_timer "run", 10000 |
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 17 | e.timer == "run" | stop\_timer "run" • start 2 |
| event\_timer · 20 | e.timer == "depop" | depop |
| event\_death\_complete · - | — | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Duggin_Scumber.lua#L26) Freeport, Militia, wanted, added, list, most |

## I00962

**Guard Colin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Colin.lua)

NPC candidates 21032, 21117

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Colin.lua#L6) Sir, Lucan, Pay, traveler, order, piece, gold, head · greeting, trade |
| event\_trade · 12 | gold 1 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Colin.lua#L13) Freeport, Militia, donate, happen, best, hate |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00963

**Guard Valon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Valon.lua)

NPC candidates 21109, 21086

**Inputs** · hail / dangers in the commonlands / assist the freeport militia / hunt dervish cutthroats

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Valon.lua#L7) \[dangers in the Commonlands\] · Freeport, Commonlands, traveler, dangers, pathway, pieces, silver · greeting, trade |
| event\_say · 8 | e.message:findi("dangers in the commonlands") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Valon.lua#L9) \[assist the Freeport Militia\] · Freeport, Militia, travelers, nuisance, perished, ridding, assist · question |
| event\_say · 10 | e.message:findi("assist the freeport militia") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Valon.lua#L11) Sir, Lucan, Patrol, Commonlands, Freeport, return, every, glory, pawns, picks · request, directions, trade |
| event\_say · 12>13 | e.message:findi("hunt dervish cutthroats") → player:GetFaction(NPC) \<= 5 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Valon.lua#L14) Dervish, Cutthroat, Insignia, Rings, Reserve, Freeport, Militia, accepted, combined, returned, fill, fine · request • SummonItem Bag for Cutthroat Rings #17975 |
| event\_say · 12>16 | e.message:findi("hunt dervish cutthroats") → otherwise | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Valon.lua#L17) Orc, Pawns, Freeport, Militia, running, prove, worth, less |
| return\_picks · - | — | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Valon.lua#L23) Orc, Pawn, Picks, Captain, Hazran, reward, four, hand, says · request, gratitude |
| return\_picks · - | — | SummonItem Orc Pawn Pick #13885 |
| event\_trade · 31 | Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Valon.lua#L32) \[hunt dervish cutthroats\] · Reserve, Freeport, Militia, cutthroats, dervish, allow, trust, done · hunt, standing • Faction The Freeport Militia #330 3 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • AddEXP 100 • GiveCash 0, 0, 1, 0 |
| event\_trade · 40 | Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 | return\_picks return\_picks e, 3 |
| event\_trade · 42 | Orc Pawn Pick #13885 + Orc Pawn Pick #13885 | return\_picks return\_picks e, 2 |
| event\_trade · 44 | Orc Pawn Pick #13885 | return\_picks return\_picks e, 1 |
| event\_trade · 46 | player:GetFaction(NPC) \<= 5 and Bag of Cutthroat Rings #12272 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Guard_Valon.lua#L47) Excellent, Maybe, Northern, Freeport, Until, Armory, Token, Militia, Armorer, House, Sir, Lucan, formidable, paladins · request, greeting · variable • SummonItem Militia Armory Token #12273 • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00964

**Jahsohn Aksot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Jahsohn_Aksot.lua)

NPC candidates 21043

**Inputs** · hail / rykas gave it to me / words / what task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Jahsohn_Aksot.lua#L9) greeting · variable |
| event\_say · 10 | e.message:findi("rykas gave it to me") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Jahsohn_Aksot.lua#L11) Words, Magi'kot · question |
| event\_say · 12 | e.message:findi("words") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Jahsohn_Aksot.lua#L13) Words, Magi'kot, Magi, Norrath, Power, Orb, elementalists, elementalist, accomplish, throughout, separated · request |
| event\_say · 14 | e.message:findi("what task") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Jahsohn_Aksot.lua#L15) Magi'kot, amphibian, creature, murderer, haunted, rumored · request, conflict |
| event\_trade · 21 | Token of Mastery #28035 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Jahsohn_Aksot.lua#L22) believe, found · question • AddEXP 50 |
| event\_trade · 24 | Torn Page of Magi\`kot pg. 1 #28000 + Torn Page of Magi\`kot pg. 2 #28001 + Torn Page of Magi\`kot pg. 3 #28002 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Jahsohn_Aksot.lua#L25) Rykas, Walnan, Mage, Norrath, Even, Seek, apprenticeship, apprenticed, successful, complete, journeys · directions · variable • SummonItem Words of Magi\`kot #28003 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00965

**Kizdean Gix** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Kizdean_Gix.lua)

NPC candidates 21006

**Inputs** · hail / utalk adarev otcin / messages for neriak / silent watch

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Kizdean_Gix.lua#L7) business, chitchat, little, waste, gone |
| event\_say · 8 | e.message:findi("utalk adarev otcin") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Kizdean_Gix.lua#L9) \[Thex Mallet\] · Dead, Loveal, Inside, Befallen, Thex, Mallet, Hubard, information, assistance, assistant, returned, quickly · request, directions • SummonItem Tattered Cloth Note #18891 |
| event\_say · 11 | e.message:findi("messages for neriak") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Kizdean_Gix.lua#L12) \[Silent Watch\] · Dead, Feir, Dal, Silent, Watch, wastelands, feir'dal, humanity, courier, learned · request • SummonItem Sealed Letter #18889 |
| event\_say · 14 | e.message:findi("silent watch") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Kizdean_Gix.lua#L15) Koada, Dal, Teir, Dragoons, righteousness, despicable, koada'dal, paladins, skimming |

## I00966

**Mojax Hikspin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Mojax_Hikspin.lua)

NPC candidates 21120, 21050

**Inputs** · hail / job / qeynos / antonius bayle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Mojax_Hikspin.lua#L7) \[job\] · Skipynn, different, biting, pretty, tells, fish · question |
| event\_say · 8 | e.message:findi("job") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Mojax_Hikspin.lua#L9) \[Antonius Bayle / Qeynos\] · Antonius, Bayle, Qeynos, messenger, ruler, city |
| event\_say · 10 | e.message:findi("qeynos") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Mojax_Hikspin.lua#L11) Huh, Qeynos, Antonica, You'd, influence, mightiest, stretches, horizons, journey · directions, question |
| event\_say · 12 | e.message:findi("antonius bayle") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Mojax_Hikspin.lua#L13) Antonius, Bayle, Antonica, Norrath, Surely, continent, powerful, named, rules, city · question |
| event\_trade · 19 | Bottle of Milk #13087 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Mojax_Hikspin.lua#L20) Aaahhhh, refreshing, bedroll, inside, sound, note • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Priests of Marr #362 1 • spawn2 Duggin\_Scumber · 21136, 0, 0, 2750, -307, -62, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00967

**Noresa Sparkle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Noresa_Sparkle.lua)

NPC candidates 21069

**Inputs** · hail / Kizdean

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Noresa_Sparkle.lua#L7) \[Kizdean\] · Wou, Kizdean, return, quick · request, greeting, trade, question |
| event\_say · 8 | e.message:findi("Kizdean") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Noresa_Sparkle.lua#L9) Sshhh, save |
| event\_trade · 15 | Sparkle #17931 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Noresa_Sparkle.lua#L16) craftsman, original, captive, horrid, stolen · request, directions, gratitude • AddEXP 15000 • SummonItem Tiny Key #12351 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00968

**Ranvigoz Tonsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Ranvigoz_Tonsmith.lua)

NPC candidates 21041

**Inputs** · hail / resize / crafted armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| resize\_reward · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Ranvigoz_Tonsmith.lua#L6) better, armor, fits, hope |
| resize\_reward · - | — | Faction Coalition of Tradefolk #229 10 |
| resize\_reward · - | — | Faction Knights of Truth #281 10 |
| resize\_reward · - | — | Faction Merchants of Qeynos #291 10 |
| resize\_reward · - | — | Faction Coalition of TradeFolk III #5015 10 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Ranvigoz_Tonsmith.lua#L15) \[resize / Crafted Armor\] · Ranvigoz, Tonsmith, Timtok, Kaladim, Crafted, Armor, interested, manageable, brother, happily, finest · greeting |
| event\_say · 16 | e.message:findi("resize") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Ranvigoz_Tonsmith.lua#L17) Crafted, Bracers, Greaves, Pauldron, Breastplate, Gauntlets, Vambrace, Helm, Boots, brother, resize, armor · request |
| event\_say · 18 | e.message:findi("crafted armor") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Ranvigoz_Tonsmith.lua#L19) Crafted, Armor, Meadowgreen, Karanas, southern, smiths, found, made, part |
| event\_trade · 25 | Crafted Bracers #4177 | SummonItem Small Crafted Bracers #4185 • resize\_reward resize\_reward e |
| event\_trade · 28 | Crafted Greaves #4179 | SummonItem Small Crafted Greaves #4187 • resize\_reward resize\_reward e |
| event\_trade · 31 | Crafted Pauldron #4175 | SummonItem Small Crafted Pauldron #4183 • resize\_reward resize\_reward e |
| event\_trade · 34 | Crafted Breastplate #4174 | SummonItem Small Crafted Breastplate #4182 • resize\_reward resize\_reward e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00969

**Simon Aldicott** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Simon_Aldicott.lua)

NPC candidates 21011

**Inputs** · hail / funeral service

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Simon_Aldicott.lua#L7) Simon, Aldicott, Mithaniel, Marr, funeral, kingdom, prepare, service, cleric · greeting |
| event\_say · 8 | e.message:findi("funeral service") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Simon_Aldicott.lua#L9) Valeron, remains, coffin, knight, waters, bless · request, question |
| event\_trade · 15 | Gem Encrusted Casket #6708 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Simon_Aldicott.lua#L16) Lord, Valor, kingdom, begins, coffin, knight, places · request • spawn2 a\_Tortured\_Revenant · 21031, 0, 0, 2901, 259.7, -51, 50 |
| event\_trade · 18 | Revenant Ash #6709 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Simon_Aldicott.lua#L19) Knight, Remember, accomplished, ancient, holiest, knights, reward · gratitude • SummonItem Spell: Divine Might #15693 • Faction Priests of Marr #362 100 • Faction The Freeport Militia #330 -50 • Faction Knights of Truth #281 100 • AddEXP 200000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 30 | e.signal == 66 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Simon_Aldicott.lua#L31) Tis, Teir, Dal, Marrs, Holy, Knights, Marr, destroyed, teir'dal, ancient, current, finally · request |

## I00970

**Timtok Tonsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Timtok_Tonsmith.lua)

NPC candidates 21040

**Inputs** · hail / resize / crafted armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| resize\_reward · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Timtok_Tonsmith.lua#L6) better, armor, fits, hope |
| resize\_reward · - | — | Faction Coalition of Tradefolk #229 10 |
| resize\_reward · - | — | Faction Knights of Truth #281 10 |
| resize\_reward · - | — | Faction Merchants of Qeynos #291 10 |
| resize\_reward · - | — | Faction Coalition of TradeFolk III #5015 10 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Timtok_Tonsmith.lua#L15) \[resize / Crafted Armor\] · Timtok, Tonsmith, Ranvigoz, Kaladim, Crafted, Armor, interested, manageable, brother, happily, finest · greeting |
| event\_say · 16 | e.message:findi("resize") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Timtok_Tonsmith.lua#L17) Crafted, Gauntlets, Vambrace, Helm, Boots, Bracers, Greaves, Pauldrun, Breastplate, brother, resize, armor · request |
| event\_say · 18 | e.message:findi("crafted armor") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Timtok_Tonsmith.lua#L19) Crafted, Armor, Meadowgreen, Karanas, southern, smiths, found, made, part |
| event\_trade · 25 | Crafted Gauntlets #4178 | SummonItem Small Crafted Gauntlets #4186 • resize\_reward resize\_reward e |
| event\_trade · 28 | Crafted Vambraces #4176 | SummonItem Small Crafted Vambraces #4184 • resize\_reward resize\_reward e |
| event\_trade · 31 | Crafted Helm #4173 | SummonItem Small Crafted Helm #4181 • resize\_reward resize\_reward e |
| event\_trade · 34 | Crafted Plate Boots #4180 | SummonItem Small Crafted Plate Boots #4188 • resize\_reward resize\_reward e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00971

**Wallin Slyfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Wallin_Slyfoot.lua)

NPC candidates 21049

**Inputs** · hail / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Wallin_Slyfoot.lua#L8) assist · question |
| event\_say · 9 | e.message:findi("assist") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/commons/Wallin_Slyfoot.lua#L10) Master, Whoopal, Nektulos, Brussels, importance, delivered, deliver, message, sprouts · request, question • SummonItem Leatherfoot Raider Orders #18957 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

