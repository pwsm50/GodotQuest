# West Commonlands · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Tortured Revenant](#t00545) · [Dragoon Zytl](#t00532) · [Duggin Scumber](#t00533) · [Guard Colin](#t00534) · [Guard Valon](#t00535) · [Jahsohn Aksot](#t00536) · [Kizdean Gix](#t00537) · [Mojax Hikspin](#t00538) · [Noresa Sparkle](#t00539) · [Ranvigoz Tonsmith](#t00540) · [Simon Aldicott](#t00541) · [Skipynn Stoneheart](#t00542) · [Timtok Tonsmith](#t00543) · [Wallin Slyfoot](#t00544)

## T00545

**a Tortured Revenant** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/a_Tortured_Revenant.lua)

NPC candidates 21031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Simon\_Aldicott · 21011, 1 |

## T00532

**Dragoon Zytl** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Dragoon_Zytl.lua)

NPC candidates 21141

See the source for control flow or shared behavior.

## T00533

**Duggin Scumber** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Duggin_Scumber.lua)

NPC candidates 21136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6 | e.wp == 3 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Duggin_Scumber.lua#L7) Aha, Foolish, Qeynite, superior, whatever, yourself, steals, catch |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00534

**Guard Colin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Colin.lua)

NPC candidates 21117

**Inputs** · hail / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Colin.lua#L3) Sir, Lucan, Pay, traveler, order, piece, gold, head · greeting, trade |
| event\_say · 4 | e.message:findi("no") | attack player.Name |
| event\_trade · 11 | gold 1 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Colin.lua#L12) Freeport, Militia, anything, donate, happen, best, hate |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00535

**Guard Valon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua)

NPC candidates 21109

**Inputs** · hail / dangers.\* commonlands / assist.\* militia / no / hunt dervish cutthroats

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L5) \[dangers in the Commonlands\] · Freeport, Commonlands, traveler, dangers, pathway, pieces, silver · greeting, trade |
| event\_say · 6 | e.message:findi("dangers.\* commonlands") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L7) \[assist the Freeport Militia\] · Freeport, Militia, travelers, nuisance, perished, ridding, assist · question |
| event\_say · 8 | e.message:findi("assist.\* militia") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L9) Sir, Lucan, Patrol, Commonlands, Freeport, return, every, glory, pawns, picks · request, directions, trade |
| event\_say · 10 | e.message:findi("no") | attack player.Name |
| event\_say · 12>13 | e.message:findi("hunt dervish cutthroats") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L14) Dervish, Cutthroat, Insignia, Rings, Reserve, Freeport, Militia, accepted, combined, returned, fill, fine · request • SummonCursorItem Bag for Cutthroat Rings #17975 |
| event\_say · 12>16 | e.message:findi("hunt dervish cutthroats") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L17) Doing, increase, turning, pawns, picks, trust · standing |
| event\_say · 12>18 | e.message:findi("hunt dervish cutthroats") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L19) Stand, Freeport, Militia, believe, citizen, wanted |
| event\_trade · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L26) Captain, Hazran, reward, picks, four, hand, pawn · request, gratitude |
| event\_trade · 28 | Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L29) \[hunt dervish cutthroats\] · Reserve, Freeport, Militia, cutthroats, dervish, allow, trust, done · hunt, standing • Faction The Freeport Militia #330 3 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • QuestReward none · XP 500 · coin 0c 0s math.random(5)g 0p |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 100 and Bag of Cutthroat Rings #12272 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L36) Excellent, Maybe, Northern, Freeport, Until, Armory, Token, Militia, Armorer, House, Sir, Lucan, formidable, paladins · request, greeting · variable • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • QuestReward Militia Armory Token #12273 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 42 | silver 2 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Guard_Valon.lua#L43) Freeport, Militia, anything, donate, happen, best, hate |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00536

**Jahsohn Aksot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Jahsohn_Aksot.lua)

NPC candidates 21043

**Inputs** · hail / rykas / words / what task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Jahsohn_Aksot.lua#L3) greeting · variable |
| event\_say · 4 | e.message:findi("rykas") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Jahsohn_Aksot.lua#L5) Rykas, Words, Magi'kot, afterwards, speaking, balance, thought, anyone · question |
| event\_say · 6 | e.message:findi("words") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Jahsohn_Aksot.lua#L7) Words, Magi'kot, Magi, Norrath, Power, Orb, elementalists, elementalist, accomplish, throughout, separated · request |
| event\_say · 8 | e.message:findi("what task") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Jahsohn_Aksot.lua#L9) Magi'kot, amphibian, creature, murderer, haunted, rumored · request, conflict |
| event\_trade · 19 | Token of Mastery #28035 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Jahsohn_Aksot.lua#L20) believe, found · question • QuestReward none · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Torn Page of Magi\`kot pg. 1 #28000 + Torn Page of Magi\`kot pg. 2 #28001 + Torn Page of Magi\`kot pg. 3 #28002 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Jahsohn_Aksot.lua#L23) Rykas, Walnan, Mage, Norrath, Even, Seek, apprenticeship, apprenticed, successful, complete, journeys · directions · variable • QuestReward Words of Magi\`kot #28003 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00537

**Kizdean Gix** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Kizdean_Gix.lua)

NPC candidates 21006

**Inputs** · hail / thex mallet / utalk adarev otcin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Kizdean_Gix.lua#L3) business, chitchat, little, waste, gone |
| event\_say · 4>5 | e.message:findi("thex mallet") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Kizdean_Gix.lua#L6) Thex, Mallet, Norrath, Queen, Cristanos, Loveal, commands, creation, ancient, special, itself · request, directions |
| event\_say · 4>7 | e.message:findi("thex mallet") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Kizdean_Gix.lua#L8) Dead, presence, strike, enter, dare, down · question |
| event\_say · 10>11 | e.message:findi("utalk adarev otcin") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Kizdean_Gix.lua#L12) \[Thex Mallet\] · Dead, Loveal, Inside, Befallen, Thex, Mallet, Hubard, information, assistance, assistant, returned, quickly · request, directions • SummonCursorItem A Tattered Cloth Note #18891 |
| event\_say · 10>14 | e.message:findi("utalk adarev otcin") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Kizdean_Gix.lua#L15) Dead, presence, strike, enter, dare, down · question |
| event\_death\_complete · 21 | math.random(100) \< 15 | unique\_spawn Dragoon\_Zytl · 21141, 0, 0, 3036, -706, -39, 0 |

## T00538

**Mojax Hikspin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Mojax_Hikspin.lua)

NPC candidates 21120

**Inputs** · hail / job / qeynos / hall of truth / antonius bayle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Mojax_Hikspin.lua#L3) \[job\] · Skipynn, different, biting, pretty, tells, fish · question |
| event\_say · 4 | e.message:findi("job") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Mojax_Hikspin.lua#L5) \[Antonius Bayle / Qeynos\] · Antonius, Bayle, Qeynos, messenger, ruler, city |
| event\_say · 6 | e.message:findi("qeynos") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Mojax_Hikspin.lua#L7) Huh, Qeynos, Antonica, You'd, influence, mightiest, stretches, horizons, journey · directions, question |
| event\_say · 8 | e.message:findi("hall of truth") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Mojax_Hikspin.lua#L9) expecting, parched, bottle, milk, note · question |
| event\_say · 10 | e.message:findi("antonius bayle") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Mojax_Hikspin.lua#L11) Antonius, Bayle, Antonica, Norrath, Surely, continent, powerful, named, rules, city · question |
| event\_trade · 19 | not NPC:IsMoving() and milk \> 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Mojax_Hikspin.lua#L21) Aaahhhh, refreshing, bedroll, inside, sound, note • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Priests of Marr #362 1 • QuestReward none · XP 50 · coin 0c 0s 0g 0p • unique\_spawn Duggin\_Scumber · 21136, 8, 0, 2720, -520, -51, 0 |
| event\_trade · 19>32 | not NPC:IsMoving() and milk \> 0 → NPC.Grid == 0 | start eq.ChooseRandom(9,10) |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 40 | (NPC.Grid == 9 and e.wp == 22) or (NPC.Grid == 10 and e.wp == 46) | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Mojax_Hikspin.lua#L41) Eastyana, Temple, Marr, goodbye, behind, marker |

## T00539

**Noresa Sparkle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Noresa_Sparkle.lua)

NPC candidates 21069

**Inputs** · hail / Kizdean

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Noresa_Sparkle.lua#L3) \[Kizdean\] · Wou, Kizdean, return, quick · request, greeting, trade, question |
| event\_say · 4 | e.message:findi("Kizdean") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Noresa_Sparkle.lua#L5) Sshhh, save |
| event\_trade · 12 | A Sparkle Purse #17931 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Noresa_Sparkle.lua#L13) craftsman, original, captive, horrid, stolen · request, directions, gratitude • QuestReward A Tiny Key #12352 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00540

**Ranvigoz Tonsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Ranvigoz_Tonsmith.lua)

NPC candidates 21041

**Inputs** · hail / resize / crafted armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \< 6 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Ranvigoz_Tonsmith.lua#L6) \[resize / Crafted Armor\] · Ranvigoz, Tonsmith, Timtok, Kaladim, Crafted, Armor, interested, manageable, brother, happily, finest · greeting |
| event\_say · 4>7 | player:GetFaction(NPC) \< 6 → e.message:findi("resize") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Ranvigoz_Tonsmith.lua#L8) Crafted, Bracers, Greaves, Pauldron, Breastplate, Gauntlets, Vambrace, Helm, Boots, brother, resize, armor · request |
| event\_say · 4>9 | player:GetFaction(NPC) \< 6 → e.message:findi("crafted armor") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Ranvigoz_Tonsmith.lua#L10) Crafted, Armor, Meadowgreen, Karanas, southern, smiths, found, made, part |
| event\_trade · 18>19 | player:GetFaction(NPC) \< 6 → Crafted Bracers #4177 | factionsay factionsay e • QuestReward Small Crafted Bracers #4185 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18>22 | player:GetFaction(NPC) \< 6 → Crafted Greaves #4179 | factionsay factionsay e • QuestReward Small Crafted Greaves #4187 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18>25 | player:GetFaction(NPC) \< 6 → Crafted Pauldron #4175 | factionsay factionsay e • QuestReward Small Crafted Pauldron #4183 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18>28 | player:GetFaction(NPC) \< 6 → Crafted Breastplate #4174 | factionsay factionsay e • QuestReward Small Crafted Breastplate #4182 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| factionsay · - | — | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Ranvigoz_Tonsmith.lua#L37) better, armor, fits, hope |
| factionsay · - | — | Faction Coalition of Tradefolk #229 1 |
| factionsay · - | — | Faction Knights of Truth #281 1 |
| factionsay · - | — | Faction Merchants of Qeynos #291 1 |
| factionsay · - | — | Faction Coalition of Tradefolk Underground #336 1 |

## T00541

**Simon Aldicott** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Simon_Aldicott.lua)

NPC candidates 21011

**Inputs** · hail / funeral service

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Simon_Aldicott.lua#L5) Simon, Aldicott, Mithaniel, Marr, funeral, kingdom, prepare, service, cleric · greeting |
| event\_say · 6 | e.message:findi("funeral service") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Simon_Aldicott.lua#L7) Valeron, remains, coffin, knight, waters, bless · request, question |
| event\_trade · 14 | A Gem Encrusted Casket #6708 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Simon_Aldicott.lua#L15) Lord, Valor, kingdom, begins, coffin, knight, places · request • spawn2 a\_Tortured\_Revenant · 21031, 0, 0, 2901, 259.7, -51, 25 |
| event\_trade · 17 | Revenant Ash #6709 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Simon_Aldicott.lua#L18) Knight, Remember, accomplished, ancient, holiest, knights, reward · gratitude • Faction Priests of Marr #362 10 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Spell: Divine Might #15693 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Simon_Aldicott.lua#L28) Tis, Teir, Dal, Marrs, Holy, Knights, Marr, destroyed, teir'dal, ancient, current, finally · request |

## T00542

**Skipynn Stoneheart** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Skipynn_Stoneheart.lua)

NPC candidates 21056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Skipynn_Stoneheart.lua#L3) Try, claimed, fishing, hope, lake, plan · greeting |

## T00543

**Timtok Tonsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Timtok_Tonsmith.lua)

NPC candidates 21040

**Inputs** · hail / resize / crafted armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Timtok_Tonsmith.lua#L6) \[resize / Crafted Armor\] · Timtok, Tonsmith, Ranvigoz, Kaladim, Crafted, Armor, interested, manageable, brother, happily, finest · greeting |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("resize") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Timtok_Tonsmith.lua#L8) Crafted, Gauntlets, Vambrace, Helm, Boots, Bracers, Greaves, Pauldrun, Breastplate, brother, resize, armor · request |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("crafted armor") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Timtok_Tonsmith.lua#L10) Crafted, Armor, Meadowgreen, Karanas, southern, smiths, found, made, part |
| event\_trade · 18>19 | player:GetFactionValue(NPC) \>= 0 → Crafted Gauntlets #4178 | factionsay factionsay e • QuestReward Small Crafted Gauntlets #4186 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18>22 | player:GetFactionValue(NPC) \>= 0 → Crafted Vambraces #4176 | factionsay factionsay e • QuestReward Small Crafted Vambraces #4184 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18>25 | player:GetFactionValue(NPC) \>= 0 → Crafted Helm #4173 | factionsay factionsay e • QuestReward Small Crafted Helm #4181 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18>28 | player:GetFactionValue(NPC) \>= 0 → Crafted Plate Boots #4180 | factionsay factionsay e • QuestReward Small Crafted Plate Boots #4188 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| factionsay · - | — | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Timtok_Tonsmith.lua#L38) better, armor, fits, hope |
| factionsay · - | — | Faction Coalition of Tradefolk #229 1 |
| factionsay · - | — | Faction Knights of Truth #281 1 |
| factionsay · - | — | Faction Merchants of Qeynos #291 1 |
| factionsay · - | — | Faction Coalition of Tradefolk Underground #336 1 |

## T00544

**Wallin Slyfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Wallin_Slyfoot.lua)

NPC candidates 21049

**Inputs** · hail / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Wallin_Slyfoot.lua#L3) assist · question |
| event\_say · 4 | e.message:findi("assist") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/commons/Wallin_Slyfoot.lua#L5) Master, Whoopal, Nektulos, Brussels, importance, delivered, deliver, message, sprouts · request, question • SummonCursorItem Leatherfoot Raider Orders #18957 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

