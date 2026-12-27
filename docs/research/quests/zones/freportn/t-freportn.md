# North Freeport · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a greater spirit](#t01232) · [a greater spirit](#t01233) · [a minnow](#t01234) · [Arem Ulosia](#t01167) · [Bondl Felligan](#t01168) · [Caskin Marsheart](#t01169) · [Celsar Vestagon](#t01170) · [Edwardian Holyblade](#t01171) · [Eestyana Naestra](#t01172) · [Falia Frikniller](#t01173) · [Felisity Starbright](#t01174) · [Gern Tassel](#t01175) · [Ghonic Erharn](#t01176) · [Groflah Steadirt](#t01177) · [Guard Willia](#t01178) · [Gygus Remnara](#t01179) · [Innkeep Evelona](#t01180) · [Innkeep Palola](#t01181) · [Innkeep Rille](#t01182) · [Jemoz Lerkarson](#t01183) · [Kalatrina Plossen](#t01184) · [Lanis Herion](#t01185) · [Marus Kemson](#t01186) · [Merko Quetalis](#t01187) · [Nashia Lanseb](#t01188) · [Onytir Seavin](#t01189) · [Palious Jarten](#t01190) · [Plur Etinu](#t01191) · [Rashinda Elore](#t01192) · [Salinsa Delfdosan](#t01193) · [Sentry Andlin](#t01194) · [Sentry Boris](#t01195) · [Sentry Gallius](#t01196) · [Sentry Janeal](#t01197) · [Sentry Meighan](#t01198) · [Sentry Theo](#t01199) · [Sentry Warren](#t01200) · [Serna Tasknon](#t01201) · [Sir Ackmin](#t01202) · [Sir Arlin](#t01203) · [Sir Artanis](#t01204) · [Sir Breel](#t01205) · [Sir Costkin](#t01206) · [Sir Drolfis](#t01207) · [Sir Folon](#t01208) · [Sir Fosco](#t01209) · [Sir Glimmon](#t01210) · [Sir Hallis](#t01211) · [Sir Hogo](#t01212) · [Sir Iot](#t01213) · [Sir Lishmin](#t01214) · [Sir Mollin](#t01215) · [Sir Noshon](#t01216) · [Sir Ollin](#t01217) · [Sir Penan](#t01218) · [Sir Phallin](#t01219) · [Sir Rophol](#t01220) · [Sir Shalint](#t01221) · [Sir Willam](#t01222) · [Sir Xantille](#t01223) · [Sten Harnak](#t01224) · [Svinal Wyspin](#t01225) · [Theron Rolius](#t01226) · [Tholius Quey](#t01227) · [Thurion Desius](#t01228) · [Ton Twostring](#t01229) · [Valeron Dushire](#t01230) · [Zigg Flinn](#t01231)

## T01232

**a greater spirit** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua)

NPC candidates 8117, 98052

**Inputs** · hail / i follow justice / i follow fear / i follow war / i follow hate / i follow honor / trust / true spirits / very few / wisps of consciousness / heyokah / i will walk the path

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L8) \[Justice / War / Honor / Fear / Hate\] · Justice, War, Honor, Fear, Hate, follow, shaman · greeting, question |
| event\_say · 9 | e.message:findi("i follow justice") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L10) \[Trust / true spirits / Heyokah\] · Trust, Rather, Individuals, Heyokah, important, reverence, together, achieve, balance · standing |
| event\_say · 11 | e.message:findi("i follow fear") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L12) speaking, brother, served, best, next · variable • unique\_spawn a\_greater\_spirit\_ · 8118, 0, 0, 67, 103, 32.1, 508 |
| event\_say · 14 | e.message:findi("i follow war") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L15) speaking, brother, served, best, next · variable • unique\_spawn a\_greater\_spirit\_ · 8118, 0, 0, 67, 103, 32.1, 508 |
| event\_say · 17 | e.message:findi("i follow hate") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L18) speaking, brother, served, best, next · variable • unique\_spawn a\_greater\_spirit\_ · 8118, 0, 0, 67, 103, 32.1, 508 |
| event\_say · 20 | e.message:findi("i follow honor") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L21) \[Trust / true spirits / Heyokah\] · Trust, Rather, Individuals, Heyokah, important, reverence, together, achieve, balance · standing |
| event\_say · 22 | e.message:findi("trust") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L23) Trust, dissatisfied, effectively, maintaining, confidence, themselves · standing |
| event\_say · 24 | e.message:findi("true spirits") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L25) \[very few / wisps of consciousness\] · However, Everfrost, consciousness, difficult, emptiness, powerful, universe · trade |
| event\_say · 26 | e.message:findi("very few") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L27) \[Heyokah\] · Heyokah, Bondl, Whether, reluctantly, existence, important, patience, personal · directions, standing |
| event\_say · 28 | e.message:findi("wisps of consciousness") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L29) personification, understanding, difficult, endurance, consumed · hunt |
| event\_say · 30 | e.message:findi("heyokah") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L31) \[path of the Heyokah\] · Heyokah, counterparts, individuals, accomplish, grudgingly, contracts · directions, standing, question • QuestReward Opaque Gem #1666 · XP 0 · coin 0c 0s 0g 0p • delete\_global "shamanbondl" |
| event\_say · 34 | e.message:findi("i will walk the path") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit.lua#L35) Heyokah, First, Erud's, Crossing, Kerrans, Ooglyn, pilgrimage, patience, remember, contact, learned · request, standing • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • depop |
| event\_timer · - | — | depop |

## T01233

**a greater spirit** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit_.lua)

NPC candidates 8118

**Inputs** · hail / trust / true spirits / very few / wisps of consciousness / heyokah / i will walk the path

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit_.lua#L8) Bondl's, Thi, Heyokah, intentions, regardless, understand, brother, spirits · standing |
| event\_say · 9 | e.message:findi("trust") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit_.lua#L10) Trust, dissatisfied, effectively, maintaining, confidence, themselves · standing |
| event\_say · 11 | e.message:findi("true spirits") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit_.lua#L12) \[very few / wisps of consciousness\] · However, Everfrost, consciousness, difficult, emptiness, powerful, universe · trade |
| event\_say · 13 | e.message:findi("very few") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit_.lua#L14) \[Heyokah\] · Heyokah, Bondl, Whether, reluctantly, existence, important, patience, personal · directions, standing |
| event\_say · 15 | e.message:findi("wisps of consciousness") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit_.lua#L16) personification, understanding, difficult, endurance, consumed · hunt |
| event\_say · 17 | e.message:findi("heyokah") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit_.lua#L18) \[path of the Heyokah\] · Heyokah, counterparts, individuals, accomplish, grudgingly, contracts · directions, standing, question • QuestReward Opaque Gem #1666 · XP 0 · coin 0c 0s 0g 0p • delete\_global "shamanbondl" |
| event\_say · 21 | e.message:findi("i will walk the path") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_greater_spirit_.lua#L22) Heyokah, First, Erud's, Crossing, Kerrans, Ooglyn, pilgrimage, patience, remember, contact, learned · request, standing • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • depop |
| event\_timer · - | — | depop |

## T01234

**a minnow** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_minnow.lua)

NPC candidates 8000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A Jar of Liquid #13861 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/a_minnow.lua#L5) Knights, Truth, attempting, tolerate, darted, people, catch • Faction Knights of Truth #281 -2 • Faction Dismal Rage #271 1 • Faction The Freeport Militia #330 1 • Faction Priests of Marr #362 -2 • Faction Steel Warriors #311 -2 • QuestReward pool A Jar of Liquid #13861 \| Fish in a Jar #13862 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01167

**Arem Ulosia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Arem_Ulosia.lua)

NPC candidates 8034

**Inputs** · hail / healing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Arem_Ulosia.lua#L3) Praise, Marr, congregation, guidance, priests, welcome, friend · request, greeting |
| event\_say · 4 | e.message:findi("healing") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Arem_Ulosia.lua#L5) Plur, Etinu, somewhere, wounded, duty, seek · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01168

**Bondl Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Bondl_Felligan.lua)

NPC candidates 8003

**Inputs** · hail / you can buy booze \| shamanbondl

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Bondl_Felligan.lua#L5) Bah, Leave, certainly, nothin', loudly, burps, face · standing, conflict |
| event\_say · 6 | e.message:findi("you can buy booze") and qglobals\["shamanbondl"\] ~= nil | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Bondl_Felligan.lua#L7) completely, suddenly, becomes, shaman, sober • unique\_spawn a\_greater\_spirit · 8117, 0, 0, 62, 66, 32.1, 254 |
| event\_say · 6>9 | e.message:findi("you can buy booze") and qglobals\["shamanbondl"\] ~= nil → NPC.X == 407 and NPC.Y == 235 | start 14 |
| event\_say · 6>12 | e.message:findi("you can buy booze") and qglobals\["shamanbondl"\] ~= nil → NPC.X == 589 and NPC.Y == 472 | start 15 |
| event\_trade · 22 | Tiny Gem #1665 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Bondl_Felligan.lua#L23) merchants, fortune, sellin', thanks, drink · gratitude, conflict • Faction Truespirit #404 100 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • set\_global "shamanbondl", "1", 1, "F" • start 13 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 33 | e.wp == 6 and NPC.X == 407 and NPC.Y == 235 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Bondl_Felligan.lua#L34) conditional, kindness, approve, buyin', drinks · trade, question |

## T01169

**Caskin Marsheart** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Caskin_Marsheart.lua)

NPC candidates 8068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18747 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Caskin_Marsheart.lua#L5) welcome, guild, let's, tunic, work · greeting • Faction League of Antonican Bards #284 100 • Faction Knights of Truth #281 15 • Faction Guards of Qeynos #262 15 • Faction Ring of Scale #304 -5 • Faction Mayong Mistmoore #285 -5 • QuestReward Colorfully Patched Tunic\* #13571 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01170

**Celsar Vestagon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Celsar_Vestagon.lua)

NPC candidates 8042

**Inputs** · hail / minnow / piranha / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Celsar_Vestagon.lua#L3) \[minnows of marr\] · Truthbringer, Celsar, Vestagon, Mithaniel, Marr, upholder, minnows, cleric, faith, guide · question |
| event\_say · 4 | e.message:findi("minnow") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Celsar_Vestagon.lua#L5) \[eradicate the piranha\] · Marr, Minnow, Hall, Truth, Unfortunately, Due, assistance, beautiful, eradicate, concerns, recently |
| event\_say · 6 | e.message:findi("piranha") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Celsar_Vestagon.lua#L7) Marr, Hall, Truth, Fill, You'd, surrounding, combine, piranha, waters, fewer · directions • SummonCursorItem Empty Fish Sack #17936 |
| event\_say · 9 | e.message:findi("heal") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Celsar_Vestagon.lua#L10) Palious, Jartan, binding, require, temple, wounds, speak |
| event\_trade · 17 | Sack of Piranha #13872 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Celsar_Vestagon.lua#L18) Marr, Minnow, flourishing, greater, chance, reward, done · request, gratitude • Faction Knights of Truth #281 20 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 4 • Faction Steel Warriors #311 2 • QuestReward none · XP 200 · coin 23c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01171

**Edwardian Holyblade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua)

NPC candidates 8015

**Inputs** · hail / training / ready to begin your tests / recipe / helm / gauntlet / greave / armguard / bracer / breastplate / boot / final test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L3) \[training\] · Edwardian, Holyblade, Marr, Mithaniel, necessary, paladins, training, devoted, paladin · greeting · variable |
| event\_say · 4 | e.message:findi("training") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L5) \[ready to begin my tests\] · Paladins, Marr, enlightenment, navigating, abilities, developed, important |
| event\_say · 6 | e.message:findi("ready to begin your tests") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L7) \[recipes\] · Freeport, North, Commonlands, appropriate, components, magically, materials, assembly · request, directions · variable • SummonCursorItem Lightbringers Assembly Kit #17266 |
| event\_say · 9 | e.message:findi("recipe") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L10) \[Helm / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplate / want\] · Truthbringers, Helm, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplate, appropriate, collecting, components, mentioned, material · request |
| event\_say · 11 | e.message:findi("helm") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L12) 2, Bricks, Crude, Iron, Ore, 1, Young, Kodiak, Paw, Ruined, Cat, Pelt, Hops, Truthbringers · warning • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 14 | e.message:findi("gauntlet") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L15) Sooner, Being, 3, Bricks, Crude, Iron, Ore, 1, Giant, Spider, Egg, Sack, Ruined, Bear • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 17 | e.message:findi("greave") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L18) 4, Bricks, Crude, Iron, Ore, 1, Coyote, Pelt, Shadow, Wolf, Tibia, Bottle, Raw, Bamboo · variable • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 20 | e.message:findi("armguard") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L21) 2, Bricks, Crude, Iron, Ore, Black, Bear, Paws, 1, Short, Beer, Truthbringers, Armguards, impossible • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 23 | e.message:findi("bracer") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L24) 1, Brick, Crude, Iron, Ore, Orc, Prayer, Beads, Red, Wine, Truthbringers, Bracer, protection, assembly • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 26 | e.message:findi("breastplate") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L27) \[final test\] · Truthbringer, Breastplate, 5, Bricks, Crude, Iron, Ore, 1, Young, Plains, Cat, Scalp, Puma, Skin • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 29 | e.message:findi("boot") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L30) Boots, 3, Bricks, Crude, Iron, Ore, 1, Lion, Mane, 2, Wolf, Meats, Truthbringers, protected • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 32 | e.message:findi("final test") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L33) Freeport, Militia, Marr, Soldiers, Pardor, commonlands, shopkeeper, dangerous, dastardly, demanding · hunt, directions, trade, question |
| event\_trade · 40 | Fefslans Bracer #9927 + Gnoosals Bracer #9928 + Walorinags Bracer #9929 + Eridals Bracer #9930 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Edwardian_Holyblade.lua#L41) Temple, Marr, unquestioned, adventures, dedication, wherever, fortune · request · variable • Faction Knights of Truth #281 25 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 5 • Faction Steel Warriors #311 2 • QuestReward Longsword of Marr #9936 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01172

**Eestyana Naestra** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Eestyana_Naestra.lua)

NPC candidates 8050

**Inputs** · hail / militia / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Eestyana_Naestra.lua#L3) Hall, Truth, Mithaniel, Marr, interest, knights, priests, welcome, faith · directions, greeting |
| event\_say · 4 | e.message:findi("militia") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Eestyana_Naestra.lua#L5) Freeport, Militia, Sir, Lucan, Lere, Hall, Truth, Knights, self-proclaimed, mercenaries, commanded, honorable, convicts |
| event\_say · 6 | e.message:findi("heal") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Eestyana_Naestra.lua#L7) Palious, Jartan, binding, require, temple, wounds, speak |
| event\_trade · 14 | A Note #18822 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Eestyana_Naestra.lua#L15) Hall, Truth, Theron, interference, avoided, service, member, reward · request, gratitude • Faction Knights of Truth #281 10 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 2 • Faction Steel Warriors #311 1 • QuestReward Spell: Courage\* #9985 · XP 500 · coin math.random(10)c 0s 0g 0p |
| event\_trade · 22 | A Note #18816 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Eestyana_Naestra.lua#L23) \[Militia\] · Karana, Bertoxxulous, Militia, Stay, Freeport, immediately, infiltrated, information, followers, journey's · directions, gratitude, trade • Faction Knights of Truth #281 20 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 4 • Faction Steel Warriors #311 2 • QuestReward pool Rusty Morning Star #6016 \| Prayer Beads #13296 · XP 1000 · coin 0c 0s math.random(10)g math.random(0,2)p |
| event\_trade · 31 | A tattered note #18735 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Eestyana_Naestra.lua#L32) Truthbringer, Marr, Wear, welcomes, yourself, conduct, pride, tunic • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • QuestReward Faded Purple Tunic\* #13554 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01173

**Falia Frikniller** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Falia_Frikniller.lua)

NPC candidates 8103

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Falia_Frikniller.lua#L4) Aye, Anyway, Freeport, Wow, Rivervale, That's, Falia's, Foot, Combs, Footwear, Safe, beautiful, anything, business · greeting, trade, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Falia_Frikniller.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 14 | player:GetFactionValue(NPC) \>= -500 and Letter to Falia #18925 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Falia_Frikniller.lua#L15) Heh, Bah, Knowing, Grenny, grandfather's, delivering, necklace, probably, already · request, gratitude, conflict, question • QuestReward Broken Heirloom Necklace #13159 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01174

**Felisity Starbright** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua)

NPC candidates 8102

**Inputs** · hail / mail / agent / silna songsmith / travis.\* tone / drizda tunesinger / dark deathsinger / marsinger / lislia goldtune / jakum webdancer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L3) League, Antonican, Bards, Ton, Twostring, delivering, interested, helping, mail, talk · greeting · variable |
| event\_say · 4 | e.message:findi("mail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L5) \[agents / interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 6 | e.message:findi("agent") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L7) Silna, Songsmith, Travis, Two, Tone, Drizda, Tunesinger, Dark, Deathsinger, two-tone, report |
| event\_say · 8 | e.message:findi("silna songsmith") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L9) Silna, Songsmith, Rivervale, lives, small, city, folk |
| event\_say · 10 | e.message:findi("travis.\* tone") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L11) Travis, Two, Tone, Nektulos, Neriak, two-tone, forest, scouts, city, dark |
| event\_say · 12 | e.message:findi("drizda tunesinger") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L13) Drizda, Tunesinger, Feerrott, Oggok, scouts, city, near, ogre |
| event\_say · 14 | e.message:findi("dark deathsinger") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L15) Dark, Deathsinger, Innothule, Swamp, Grobb, scouts, troll, city, near |
| event\_say · 16 | e.message:findi("marsinger") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L17) Postmaster, Tralyn, Marsinger, Qeynos, lives, city |
| event\_say · 18 | e.message:findi("lislia goldtune") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L19) Postmistress, Lislia, Goldtune, High, fortress, lives, keep |
| event\_say · 20 | e.message:findi("jakum webdancer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L21) Postmaster, Jakum, Webdancer, Kelethin, lives, city |
| event\_trade · 27 | A Bardic Letter (Freeport) #18158 or A Bardic Letter (Freeport) #18155 or Bardic Letter (Freeport) #18157 or A Bardic Letter (Freeport) #18159 or A Pouch of Mail (Freeport) #18166 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Felisity_Starbright.lua#L28) Mail, Ton, Twostring, interested, troubles, front, gold, work · request, gratitude, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward none · XP 2000 · coin 0c 0s 12g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01175

**Gern Tassel** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gern_Tassel.lua)

NPC candidates 8014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Full Muffin Crate #1839 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gern_Tassel.lua#L6) obviously, business, promised, muffins, payment • Faction Aviak #63 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 12 | Bag of Bread Loaves #1838 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gern_Tassel.lua#L13) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction Aviak #63 4 • Faction Knights of Truth #281 4 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 4 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01176

**Ghonic Erharn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ghonic_Erharn.lua)

NPC candidates 8039

**Inputs** · hail / healing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ghonic_Erharn.lua#L3) Erollisi, Marr, Temple, Mithaniel, healing, passion, require, curing, strong |
| event\_say · 4 | e.message:findi("healing") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ghonic_Erharn.lua#L5) Plur, Etinu, somewhere, wounded, duty, seek · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01177

**Groflah Steadirt** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Groflah_Steadirt.lua)

NPC candidates 8001

**Inputs** · hail / ariska zimel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Groflah_Steadirt.lua#L3) Certainly, Groflah's, Forge, adventurer, deserves, hardened, yourself, prowess · greeting |
| event\_say · 4 | e.message:findi("ariska zimel") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Groflah_Steadirt.lua#L5) Zimel, busy, mean, talk · standing |
| event\_trade · 12 | A Sealed Letter #18820 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Groflah_Steadirt.lua#L13) Steel, Warrior, Rivervale, Commonlands, Larn, Brugal, Luck, possession, craftsmen, engraved, believe, workers · request, directions • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 15 | Reward Raw Short Sword #13919 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Groflah_Steadirt.lua#L16) sharpen, better, blade, heard, fray • Faction Coalition of Tradefolk #229 10 • Faction Knights of Truth #281 10 • Faction Merchants of Qeynos #291 7 • Faction Coalition of Tradefolk Underground #336 10 • QuestReward Groflah's Stoutbite #5418 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 22 | A tattered flier #18818 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Groflah_Steadirt.lua#L23) Zimel's, Blades, Hmmm, Meet, Seafarer's, sequence, hanging, entire, gutted, inside · request, directions, trade, question • QuestReward A tattered flier #18818 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01178

**Guard Willia** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Guard_Willia.lua)

NPC candidates 8110

**Inputs** · hail / freeport militia / why are you here / merko to forgive

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Guard_Willia.lua#L7) \[Freeport Militia\] · Freeport, Militia, group, leave, vile · standing • stop\_timer "depop" • set\_timer "cry", 30000 |
| event\_say · 10 | e.message:findi("freeport militia") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Guard_Willia.lua#L11) \[here\] · Little, forgiveness, militia, nothing, thought, local |
| event\_say · 12 | e.message:findi("why are you here") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Guard_Willia.lua#L13) \[Merko to forgive\] · Merko, forgive, militia, escape, came |
| event\_say · 14 | e.message:findi("merko to forgive") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Guard_Willia.lua#L15) \[Willia\] · Merko, Willia, altercation, encounter, forgive, somehow, answer |
| event\_timer · 20 | e.timer == "depop" | depop |
| event\_timer · 22 | e.timer == "cry" | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Guard_Willia.lua#L23) \[Freeport Militia\] · Freeport, Militia, Marr, Merko, Uncle, underneath, nobody, people, wanted, mercy · request, question • stop\_timer "cry" • set\_timer "run", 60000 |
| event\_timer · 26 | e.timer == "run" | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Guard_Willia.lua#L27) friend, maybe, mend, ways · gratitude • start 14 |

## T01179

**Gygus Remnara** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gygus_Remnara.lua)

NPC candidates 8037

**Inputs** · hail / heal / honored member

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gygus_Remnara.lua#L3) Temple, Marr, Gygus, Remnara, High, Sentinel, Sentries, Passion, Priests, paladins, welcomes, protect, charge, within |
| event\_say · 4 | e.message:findi("heal") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gygus_Remnara.lua#L5) Plur, Etinu, somewhere, wounded, duty, seek · directions |
| event\_say · 6>7 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 50 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gygus_Remnara.lua#L8) righteousness, shines, within, light |
| event\_say · 6>9 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gygus_Remnara.lua#L10) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 6>11 | e.message:findi("honored member") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gygus_Remnara.lua#L12) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_trade · 20 | A tattered note #18738 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Gygus_Remnara.lua#L21) Sentries, Passion, Temple, Marr, Wear, Mithaniel, Erollisi, protectors, remember, deities, priests, welcome · directions, greeting • Faction Priests of Marr #362 100 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 15 • QuestReward White and Blue Tunic\* #13556 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01180

**Innkeep Evelona** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Innkeep_Evelona.lua)

NPC candidates 8100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Full Muffin Crate #1839 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Innkeep_Evelona.lua#L6) business, exactly, looking, trouble, shelf · trade, standing • Faction Aviak #63 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 12 | Bag of Bread Loaves #1838 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Innkeep_Evelona.lua#L13) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction Aviak #63 4 • Faction Knights of Truth #281 4 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 4 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01181

**Innkeep Palola** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Innkeep_Palola.lua)

NPC candidates 8086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Full Muffin Crate #1839 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Innkeep_Palola.lua#L6) business, exactly, looking, trouble, shelf · trade, standing • Faction Aviak #63 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 12 | Bag of Bread Loaves #1838 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Innkeep_Palola.lua#L13) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction Aviak #63 4 • Faction Knights of Truth #281 4 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 4 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01182

**Innkeep Rille** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Innkeep_Rille.lua)

NPC candidates 8099

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Full Muffin Crate #1839 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Innkeep_Rille.lua#L6) obviously, business, promised, muffins, payment • Faction Aviak #63 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 12 | Bag of Bread Loaves #1838 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Innkeep_Rille.lua#L13) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction Aviak #63 4 • Faction Knights of Truth #281 4 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 4 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01183

**Jemoz Lerkarson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua)

NPC candidates 8049

**Inputs** · hail / fallen knight / true organizer / devoted to truth / crush the freeport militia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L5) \[devoted to truth\] · Bless, Hall, Truth, Truthbringer, blessings, righteous, assemble, converts, deities · greeting |
| event\_say · 6 | e.message:findi("fallen knight") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L7) \[crush the Freeport Militia\] · Sir, Lucan, Lere, Freeport, Militia, Truth, organizer, beside, d'lere, fallen, knight |
| event\_say · 8 | e.message:findi("true organizer") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L9) Captain, Hazran, Freeport, Militia, Lucan, relegating, commander, collapse, together, brutes · request, directions, gratitude |
| event\_say · 10>11 | e.message:findi("devoted to truth") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L12) \[fallen knight / crush the Freeport Militia\] · Marr, Freeport, Truthbringer, Militia, followed, welcome, begins, fallen, knight · greeting • CastSpell 11, player.ID |
| event\_say · 10>14 | e.message:findi("devoted to truth") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L15) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 10>16 | e.message:findi("devoted to truth") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L17) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 19>20 | e.message:findi("crush the freeport militia") → player:GetFactionValue(NPC) \>= 100 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L21) Marr, Slay, Thieves, depravity, murderers, darkness, deserve, militia · request, hunt, gratitude, greeting, conflict |
| event\_say · 19>22 | e.message:findi("crush the freeport militia") → player:GetFactionValue(NPC) \>= 0 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L23) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 19>24 | e.message:findi("crush the freeport militia") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L25) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 0 and Damaged Militia Helm #13921 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L34) \[true organizer\] · Bless, Marr, Militia, Soon, organizer, continue, grateful, strength, crusade · request, hunt, gratitude • CastSpell 17, player.ID • Faction Knights of Truth #281 10 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 2 • Faction Steel Warriors #311 1 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | player:GetFactionValue(NPC) \>= 100 and Human Head #12142 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Jemoz_Lerkarson.lua#L43) Lucan, Alas, Beware, Freeport, Militia, Marr, Valeron, Dushire, Knights, Truth, attempted, assault, lookout, paladin · hunt, gratitude, warning • Faction Knights of Truth #281 20 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 4 • Faction Steel Warriors #311 2 |
| event\_trade · 42>49 | player:GetFactionValue(NPC) \>= 100 and Human Head #12142 → eq.is\_content\_flag\_enabled("May1999") | QuestReward pool Spell: Furor #15560 \| Spell: Root #15230 \| Spell: Center #15219 \| Spell: Fear #15229 \| Spell: Invigor #15222 \| Spell: Healing #15012 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 42>51 | player:GetFactionValue(NPC) \>= 100 and Human Head #12142 → otherwise | QuestReward pool Spell: Root #15230 \| Spell: Center #15219 \| Spell: Fear #15229 \| Spell: Invigor #15222 \| Spell: Healing #15012 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01184

**Kalatrina Plossen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua)

NPC candidates 8076

**Inputs** · hail / what.\* truthbringer \| who.\* truthbringer / who.\* lucan / serve.\* truthbringer / zimel.\* blades

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L5) \[serve the will of the Truthbringer\] · Hall, Truth, Knights, Lucan, Truthbringer, loosening, militia, welcome, d'lere, knight · directions, greeting |
| event\_say · 6 | e.message:findi("what.\* truthbringer") or e.message:findi("who.\* truthbringer") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L7) Shame, Hall, Truth, Still, Mithaniel, Marr, Truthbringer, Him, crushing, suppress, beliefs, living, built |
| event\_say · 8 | e.message:findi("who.\* lucan") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L9) Freeport, Hall's, Crusade, Tears, Join, self-proclaimed, infiltrated, convenient, protecting, remaining · directions, standing |
| event\_say · 10>11 | e.message:findi("serve.\* truthbringer") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L12) Stand, Say, Truth, infiltrate, prisoners, services, careful, militia · directions, warning • SummonCursorItem A Sealed Letter #18817 |
| event\_say · 10>14 | e.message:findi("serve.\* truthbringer") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L15) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 10>16 | e.message:findi("serve.\* truthbringer") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L17) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 19>20 | e.message:findi("zimel.\* blades") → player:GetFactionValue(NPC) \>= 100 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L21) Lucan, Soulfire, Seek, condemned, searching, building, visited, rumors · directions, question |
| event\_say · 19>22 | e.message:findi("zimel.\* blades") → player:GetFactionValue(NPC) \>= 0 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L23) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 19>24 | e.message:findi("zimel.\* blades") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L25) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_trade · 33 | A tattered flier #18818 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Kalatrina_Plossen.lua#L34) \[Zimel's Blades\] · Zimel's, Blades, Hmmmmm, Office, People, Rashinda, Freeport, remainder, happened, doesn't, existed, writing · question • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01185

**Lanis Herion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Lanis_Herion.lua)

NPC candidates 8035

**Inputs** · hail / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Lanis_Herion.lua#L3) Queen, Passion, Erollisi, Marr, following, teachings, souls, hope, love · greeting · variable |
| event\_say · 4 | e.message:findi("heal") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Lanis_Herion.lua#L5) Plur, Etinu, somewhere, wounded, duty, seek · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01186

**Marus Kemson** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Marus_Kemson.lua)

NPC candidates 8066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01187

**Merko Quetalis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua)

NPC candidates 8044

**Inputs** · hail / summoned.\* hall.\* truth / squire / small task / token of generosity / test of truth / willia / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L3) \[summoned to the Hall of Truth\] · Hall, Truth, Freeport, Militia, oppression, citizens, summoned, citizen, dealing · directions, greeting, question |
| event\_say · 4>5 | e.message:findi("summoned.\* hall.\* truth") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L6) \[squire / Test of Truth\] · Hall, Test, Truth, nobility, summoned, squires, squire, pass · question |
| event\_say · 4>7 | e.message:findi("summoned.\* hall.\* truth") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L8) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 4>9 | e.message:findi("summoned.\* hall.\* truth") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L10) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 12>13 | e.message:findi("squire") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L14) \[small task\] · Squire, Being, Hall, Truth, Remember, perfectly, becoming, protect, welcome, always · greeting |
| event\_say · 12>15 | e.message:findi("squire") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L16) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 12>17 | e.message:findi("squire") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L18) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 20>21 | e.message:findi("small task") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L22) Venture, Commonlands, Altunic, Jartin, Hand, friend, lives, noble, works, home · directions • SummonCursorItem A note #18896 |
| event\_say · 20>24 | e.message:findi("small task") → player:GetFactionValue(NPC) \>= 0 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L25) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 20>26 | e.message:findi("small task") → otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L27) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 29>30 | e.message:findi("token of generosity") → player:GetFactionValue(NPC) \>= 100 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L31) North, Seek, Stand, tarantulas, creature, deserts, dreaded, require · request, directions |
| event\_say · 29>32 | e.message:findi("token of generosity") → player:GetFactionValue(NPC) \>= 0 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L33) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 29>34 | e.message:findi("token of generosity") → otherwise | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L35) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 37>38 | e.message:findi("test of truth") → player:GetFactionValue(NPC) \>= 100 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L39) Knights, Truth, Testimony, generosity, respected, survives, bravery, become |
| event\_say · 37>40 | e.message:findi("test of truth") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L41) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 37>42 | e.message:findi("test of truth") → otherwise | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L43) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 45 | e.message:findi("willia") | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L46) Lucan, Freeport, Militia, nobility, belongs, ordered, member, niece · hunt, conflict |
| event\_say · 47 | e.message:findi("heal") | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L48) Palious, Jartan, binding, require, temple, wounds, speak |
| event\_trade · 55 | player:GetFactionValue(NPC) \>= 100 and A Spider Venom Sac #14018 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L56) Test, Truth, tarantula, powerful, yourself, bravery, chance · request, hunt, gratitude • Faction Knights of Truth #281 10 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 2 • Faction Steel Warriors #311 1 • QuestReward Token of Bravery #12144 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 63 | player:GetFactionValue(NPC) \>= 100 and Token of Bravery #12144 + Token of Generosity #13865 | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L64) Inside, Victory, Remember, Send, Marr, afterlife, judgement, opponent, thoughts, across · request, directions • unique\_spawn Guard\_Willia · 8110, 0, 0, -257, 132, -17, 120 • Faction Knights of Truth #281 10 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 2 • Faction Steel Warriors #311 1 • QuestReward none · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 72 | player:GetFactionValue(NPC) \>= 100 and Token of Truth #13866 | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Merko_Quetalis.lua#L73) Freeport, Militia, Knights, Truth, Beware, Marr, allegiance, followers, performed, despise, surely · warning • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • QuestReward Testimony #18828 · XP 100 · coin 0c 0s math.random(10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01188

**Nashia Lanseb** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Nashia_Lanseb.lua)

NPC candidates 8032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01189

**Onytir Seavin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Onytir_Seavin.lua)

NPC candidates 8109

**Inputs** · hail / riddles / story / common goal / participants

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Onytir_Seavin.lua#L3) \[riddles\] · riddles · greeting, question · variable |
| event\_say · 4 | e.message:findi("riddles") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Onytir_Seavin.lua#L5) \[story\] · However, adventures, riddles, solving, adept, story |
| event\_say · 6 | e.message:findi("story") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Onytir_Seavin.lua#L7) \[common goal\] · adventurers, together, traveled, friends, rag-tag |
| event\_say · 8 | e.message:findi("common goal") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Onytir_Seavin.lua#L9) \[participants\] · accumulation, participants, scarecrows, adventure, anything · trade, question |
| event\_say · 10 | e.message:findi("participants") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Onytir_Seavin.lua#L11) Livius, Maximus, Moonglumm, Riptear, Rhuigha, Spirithealer, Littlun, Bigheart, Jaras, Loupgeist, Balshazzar, Synapse, Ironking, Riverraine |

## T01190

**Palious Jarten** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Palious_Jarten.lua)

NPC candidates 8043

**Inputs** · hail / cure disease

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Palious_Jarten.lua#L3) \[cure disease\] · Mithaniel, Marr, Him, clerics, disease, mention, require, tribute · trade · variable |
| event\_say · 4 | e.message:findi("cure disease") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Palious_Jarten.lua#L5) 10, disease, require, coins, cost, cure · trade |
| event\_trade · 12 | gold 10 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Palious_Jarten.lua#L13) Mithaniel, Marr, brightly, valor, burn, soul • CastSpell 213, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01191

**Plur Etinu** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Plur_Etinu.lua)

NPC candidates 8040

**Inputs** · hail / cure poison / cure disease / healing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Plur_Etinu.lua#L3) \[cure poison / cure disease / need healing\] · Queen, Love, Erollisi, Marr, Freeport, Militia, control, desires, disease, healing, welcome · greeting |
| event\_say · 4 | e.message:findi("cure poison") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Plur_Etinu.lua#L5) Queen, Passion, 3, stingers, perform, require, system, bixie |
| event\_say · 6 | e.message:findi("cure disease") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Plur_Etinu.lua#L7) affliction, portions, perform, purged, zombie |
| event\_say · 8 | e.message:findi("healing") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Plur_Etinu.lua#L9) 10, passion, require, tribute, wounds, power · trade |
| event\_trade · 16 | Zombie Skin #13074 + Zombie Skin #13074 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Plur_Etinu.lua#L17) Erollisi, Marr, unbridled, passion, body, flow • CastSpell 213, player.ID |
| event\_trade · 19 | Bixie Stinger #14029 + Bixie Stinger #14029 + Bixie Stinger #14029 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Plur_Etinu.lua#L20) Erollisi, Marr, unbridled, passion, body, flow • CastSpell 203, player.ID |
| event\_trade · 22 | gold 10 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Plur_Etinu.lua#L23) Erollisi, Marr, unbridled, passion, body, flow • CastSpell 17, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01192

**Rashinda Elore** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Rashinda_Elore.lua)

NPC candidates 8002

**Inputs** · hail / blade / zimel / groflah / condemned

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Rashinda_Elore.lua#L3) Rashinda, Elore, Landholder, Manager, downstairs, business, discuss, clerks, direct · greeting |
| event\_say · 4 | e.message:findi("blade") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Rashinda_Elore.lua#L5) \[Ariska Zimel / condemned\] · Zimel's, Blades, Ariska, Zimel, East, Freeport, available, condemned, overnight, potential, happened · directions, question |
| event\_say · 6 | e.message:findi("zimel") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Rashinda_Elore.lua#L7) Ariska, Zimel, Zimel's, Blades, Groflah, Steadirt, Mostly, disappointed, disappeared, merchandise, blacksmith, charred |
| event\_say · 8 | e.message:findi("groflah") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Rashinda_Elore.lua#L9) Groflah, Steadirt, Groflah's, Forge, Ariska, Zimel's, Freeport, Zimel, apparently, travelers, settling, dwarven, travels |
| event\_say · 10 | e.message:findi("condemned") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Rashinda_Elore.lua#L11) Ariska, Zimel's, Loud, disappearance, exploding, structure, building, rumbling |

## T01193

**Salinsa Delfdosan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua)

NPC candidates 8016

**Inputs** · hail / recruits / young cleric of house marr / recipe components / helm / bracer / armguard / boot / greave / gauntlet / breastplate / final mission / deisnak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L5) \[recruits\] · Pleasure, Lady, Salinsa, Deifdosan, House, Marr, battlefield, glorious, recruits, training, however · variable |
| event\_say · 6 | e.message:findi("recruits") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L7) \[young cleric of House Marr\] · House, Marr, assignments, adventurer, themselves, developed, gathering · gratitude, question |
| event\_say · 8 | e.message:findi("young cleric of house marr") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L9) \[recipe components\] · components, explaining, quantities, fashioned, materials · request • SummonCursorItem Gem Encrusted Mail Kit #17259 |
| event\_say · 11 | e.message:findi("recipe components") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L12) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Freeport, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, surrounding, components, different, necessary, material · request |
| event\_say · 13 | e.message:findi("helm") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L14) 2, Bricks, Crude, Iron, Ore, 1, Leaf, Scarab, Carapace, Armadillo, Tooth, Fish, Scales, Helm · conflict • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 16 | e.message:findi("bracer") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L17) Bracers, 1, Bricks, Crude, Iron, Ore, Young, Puma, Skin, Snake, Egg, Malachite, Bracer, Ordained · directions • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 19 | e.message:findi("armguard") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L20) Armguards, Being, 2, Bricks, Crude, Iron, Ore, Giant, Fire, Beetle, Brains, 1, Lion, Mane • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 22 | e.message:findi("boot") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L23) Boots, 3, Bricks, Crude, Iron, Ore, 1, Large, Leaf, Scarab, Leg, 2, Spiderling, Eyes • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 25 | e.message:findi("greave") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L26) Pants, 4, Bricks, Crude, Iron, Ore, 1, Deathfist, Orc, Skull, Zombie, Skin, Bottle, Lion • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L29) Gauntlets, 3, Bricks, Crude, Iron, Ore, 1, Black, Bear, Paw, Giant, Scarab, Brain, 2 · directions • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 31 | e.message:findi("breastplate") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L32) \[final mission\] · Breastplate, Ordained, 5, Bricks, Crude, Iron, Ore, 1, Preserved, Snake, Eye, Young, Kodiak, Paw · request • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 34 | e.message:findi("final mission") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L35) \[Deisnak\] · Freeport, Militia, Things, Deisnak, delivering, newsletter, harassing, abducted, actually |
| event\_say · 36 | e.message:findi("deisnak") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L37) Deisnak, Freeport, Militia, Qeynos, Pristine, Scarab, Eyes, untouchable, newsletter, important, necessary, messages · request, gratitude |
| event\_trade · 44 | A Torn Qeynos Newsletter #9931 + Pristine Scarab Eye #9932 + Pristine Scarab Eye #9932 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Salinsa_Delfdosan.lua#L45) Deisnak, House, Knobinshu, information, devotion, tireless, brought, carried · gratitude • Faction Knights of Truth #281 25 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 5 • Faction Steel Warriors #311 2 • QuestReward Mace of the Ordained #9937 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01194

**Sentry Andlin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Andlin.lua)

NPC candidates 8058

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Andlin.lua#L3) converse, standing, cansee, watch, love · greeting |
| event\_trade · 10 | Full Potion of Marr #12127 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Andlin.lua#L11) strength, bottle, sentry, thanks, feel · gratitude • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Part of Potion of Marr #12128 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01195

**Sentry Boris** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Boris.lua)

NPC candidates 8057

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Boris.lua#L3) Sentry, Passion, guidance, clerics, protect, temple, within · directions |
| event\_trade · 10 | Part of Potion of Marr #12128 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Boris.lua#L11) Ahhh, energy, sentry, given, lost, next · request, gratitude • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Part of Potion of Marr #12129 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01196

**Sentry Gallius** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Gallius.lua)

NPC candidates 8055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Gallius.lua#L3) Temple, Marr, Erollisi, Mithaniel, guidance, clerics, deities, welcome, home · directions, greeting |
| event\_trade · 10 | Part of Potion of Marr #12129 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Gallius.lua#L11) Excellent, refreshed, sentry, quite, feel, next · request • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Part of Potion of Marr #12130 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01197

**Sentry Janeal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Janeal.lua)

NPC candidates 8056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Janeal.lua#L3) Marr, Freeport, Militia, clerics, tyranny, welcome, friend, words · directions, greeting |
| event\_trade · 10 | Part of Potion of Marr #12130 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Janeal.lua#L11) sentry, alert, quite, feel, next · request, gratitude • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Half of Potion of Marr #12131 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01198

**Sentry Meighan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Meighan.lua)

NPC candidates 8054

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Meighan.lua#L3) Marr, defender, clerics, further, masters, nothing |
| event\_trade · 10 | Half of Potion of Marr #12131 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Meighan.lua#L11) Nothing, awaits, sentry, alert, feel, next • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Part of Potion of Marr #12132 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01199

**Sentry Theo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Theo.lua)

NPC candidates 8053

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Theo.lua#L3) converse, masters, speak, watch |
| event\_trade · 10 | Part of Potion of Marr #12132 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Theo.lua#L11) sentry, gives, life, next • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Part of Potion of Marr #12133 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01200

**Sentry Warren** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Warren.lua)

NPC candidates 8052

**Inputs** · hail / sisterhood of erollisi

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Warren.lua#L3) Marr, knowledge, masters, passed, temple, words · directions |
| event\_say · 4 | e.message:findi("sisterhood of erollisi") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Warren.lua#L5) Sisterhood, Erollisi, Kelethin, Ocean, Tears, founders, warriors, female, island, check · greeting |
| event\_trade · 12 | Part of Potion of Marr #12133 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sentry_Warren.lua#L13) \[Sisterhood of Erollisi\] · Sentry, Xyrin, Sisterhood, Erollisi, Styria, believe, temple, speak, left, seek · directions, gratitude • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Last of Potion of Marr #12134 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01201

**Serna Tasknon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua)

NPC candidates 8038

**Inputs** · hail / join the fight / assist / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L3) \[Join the fight against the Freeport Militia\] · Freeport, Militia, Join, strength, visiting, warriors, against, fooled |
| event\_say · 4>5 | e.message:findi("join the fight") → player:GetFactionValue(NPC) \>= -100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L6) \[assist the Temple of Marr\] · Theron, Hall, Truth, North, Freeport, Clerics, Temple, Marr, concetrate, healthy, keeping, knights, paladin · directions, question |
| event\_say · 4>7 | e.message:findi("join the fight") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L8) Queen, Love, Begone, passion, favor, sight · standing |
| event\_say · 10>11 | e.message:findi("assist") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L12) Potion, Marr, Sentries, Passion, Start, Sentry, Andlin, Xyrin, alphabetical, protectors, alphabet, temple, eight · request • SummonCursorItem Full Potion of Marr #12127 |
| event\_say · 10>14 | e.message:findi("assist") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L15) correct, further, travel, worry, path · directions |
| event\_say · 10>16 | e.message:findi("assist") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L17) Queen, Love, Begone, passion, favor, sight · standing |
| event\_say · 19 | e.message:findi("heal") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L20) Plur, Etinu, somewhere, wounded, duty, seek · directions |
| event\_trade · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L26) 10, arangement, bones, coins, shark, three · trade |
| event\_trade · 28 | Shark Bones #12126 + Shark Bones #12126 + Shark Bones #12126 + gold 10 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L29) imposed, militia, oxygen, powder, weekly · gratitude, trade • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Shark Powder #12125 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Inert Potion #13983 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L36) Tonmerk, Unfortunately, Freeport, payment, require, agreed, desire, fierce · trade • Faction Priests of Marr #362 5 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward none · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Empty Potion of Marr #12135 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Serna_Tasknon.lua#L43) Sentries, Passion, Ocean, Tears, Sentry, Xyrin, exceptional, performed, informed, deities, journey · request, directions • Faction Priests of Marr #362 5 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Spell: Divine Aura #15207 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01202

**Sir Ackmin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua)

NPC candidates 8045

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ackmin.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01203

**Sir Arlin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua)

NPC candidates 8005

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Arlin.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01204

**Sir Artanis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Artanis.lua)

NPC candidates 8074

**Inputs** · befallen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("befallen") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Artanis.lua#L3) Valeron, Dushire, Norrath, Knights, Truth, directly, monster, putting, someday, swiftly · request, directions |
| event\_trade · 10 | Ghostly Bridle #31492 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Artanis.lua#L11) valiant, beyond, horses, master, grave • QuestReward Bridle of Sir Ariam #31496 · XP 6400 · coin 0c 0s 0g 0p |
| event\_trade · 13 | Scroll of the Burning Dead #18474 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Artanis.lua#L14) Marr, Burning, Dead, Marnek, stopped, blade · directions, question • QuestReward none · XP 6400 · coin math.random(10)c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01205

**Sir Breel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua)

NPC candidates 8011

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Breel.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01206

**Sir Costkin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua)

NPC candidates 8010

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Costkin.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01207

**Sir Drolfis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua)

NPC candidates 8009

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Drolfis.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01208

**Sir Folon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua)

NPC candidates 8083

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Folon.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01209

**Sir Fosco** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua)

NPC candidates 8080

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Fosco.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01210

**Sir Glimmon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua)

NPC candidates 8082

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Glimmon.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01211

**Sir Hallis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua)

NPC candidates 8004

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hallis.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01212

**Sir Hogo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua)

NPC candidates 8081

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Hogo.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01213

**Sir Iot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua)

NPC candidates 8079

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Iot.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01214

**Sir Lishmin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua)

NPC candidates 8006

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Lishmin.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01215

**Sir Mollin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua)

NPC candidates 8071

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Mollin.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01216

**Sir Noshon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua)

NPC candidates 8063

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Noshon.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01217

**Sir Ollin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua)

NPC candidates 8062

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Ollin.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01218

**Sir Penan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua)

NPC candidates 8061

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Penan.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01219

**Sir Phallin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua)

NPC candidates 8059

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Phallin.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01220

**Sir Rophol** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua)

NPC candidates 8060

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Rophol.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01221

**Sir Shalint** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua)

NPC candidates 8007

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Shalint.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01222

**Sir Willam** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Willam.lua)

NPC candidates 8008

See the source for control flow or shared behavior.

## T01223

**Sir Xantille** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua)

NPC candidates 8046

**Inputs** · where.\* bank \| where.\* vault / who.\* leader / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| what.\* bunker / who.\* lucan / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr / who.\* truthbringer \| who.\* mithaniel / who.\* marr / where.\* bard guild \| where.\* marsheart / what.\* knight.\* truth / where.\* monk guild \| where.\* ashen house / who.\* coalition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L3) You're, Tassel's, Tavern, Jade, Tiger, Inn, correct, next, part, town |
| event\_say · 4 | e.message:findi("who.\* leader") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L5) Sir, Valeron, Dushire, Knight, Truth, Lucan, enlightened, trained, fallen, most |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L7) Freeport, located, arena, city, side, west · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L9) Close, Groflah's, Forge, Hallard's, merchandise, weaponsmith, district, inferior, purchase · directions |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("what.\* bunker") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L11) Freeport, Steel, Warriors, fighters, revelry, spirits, better, bunker · directions |
| event\_say · 12 | e.message:findi("who.\* lucan") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L13) Sir, Lucan, Lere, called, d'lere, enemy, ruler, sworn |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L15) Knights, Truth, Freeport, ridiculous, destroyed, question, place, knew |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L17) Tassel's, Tavern, district, spirits, food · directions |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L19) Hall, Truth, North, Freeport, Knights, Truthbringer, strengthen, located, skills, faith, hone · directions |
| event\_say · 20 | e.message:findi("who.\* truthbringer") or e.message:findi("who.\* mithaniel") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L21) Mithaniel, Marr, Truthbringer, nobility, follow, known, lives, valor |
| event\_say · 22 | e.message:findi("who.\* marr") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L23) Marrs, Erollisi, Mithaniel, Marr, deities, precise, twin |
| event\_say · 24 | e.message:findi("where.\* bard guild") or e.message:findi("where.\* marsheart") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L25) Choir, Lore, Marsheart's, Chords, called, bards, lutes, north, place · directions |
| event\_say · 26 | e.message:findi("what.\* knight.\* truth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L27) Knights, Truth, Freeport, Militia, territory, northern, better, guards, member |
| event\_say · 28 | e.message:findi("where.\* monk guild") or e.message:findi("where.\* ashen house") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L29) Ashen, House, Order, West, Freeport, monks, home · directions |
| event\_say · 30 | e.message:findi("who.\* coalition") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sir_Xantille.lua#L31) Freeport, Coalition, Tradesfolk, House, Militia, percentage, merchants, merchant, register, required · directions |

## T01224

**Sten Harnak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua)

NPC candidates 8067

**Inputs** · hail / what work / what specific test / what recipe / armguard / bracer / gauntlet / boot / helm / greave / breastplate / important task / collect some warbead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L4) \[work\] · Sten, Harnak, Virtuoso, Freeport, performance, songweaving, training, concert, studied · greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("what work") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L6) \[specific tests\] · determination, songweaver, completed, complete, concerts · standing |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("what specific test") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L8) \[recipes\] · Freeport, First, Songweavers, Assembly, Kit, appropriate, magically, materials, musicians, respected • SummonCursorItem Songweavers Assembly Kit #17257 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("what recipe") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L11) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates / want / I want to craft a helm\] · Songweavers, Platemail, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, breastplate, components, available, difficult, necessary · request |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L13) Armguards, 2, Bricks, Crude, Iron, Ore, 1, Preserved, Snake, Eye, Burned, Lightstone, Mead, Songweavers • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L16) 1, Brick, Crude, Iron, Ore, 2, Chunks, Meat, Black, Wolf, Skin, Cats, Eye, Agate • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L19) Keeping, 3, Bricks, Crude, Iron, Ore, 1, Fire, Beetle, Eye, Orc, Pawn, Pick, 2 · directions • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L22) Boots, 3, Bricks, Crude, Iron, Ore, 1, Ruined, Bear, Pelt, Severed, Orc, Foot, Songweavers • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L25) 2, Bricks, Crude, Iron, Ore, 1, Ruined, Wolf, Pelt, Deathfist, Pawn, Scalp, Barley, Songweavers · standing, conflict · variable • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L28) Greaves, 4, Bricks, Crude, Iron, Ore, 2, Spiderling, Eyes, 1, Lion, Tail, Bottle, Grizzly · request • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L31) \[important task\] · 5, Bricks, Crude, Iron, Ore, 1, Coyote, Skull, Snake, Bile, Enlarged, Fire, Beetle, Leg · request • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("important task") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L34) \[collect some warbeads\] · Orcs, Commonlands, Regardless, Obtaining, stockpiling, surrounding, increased, actually, numerous · request, question |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("collect some warbead") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L36) Orc, Chieftans, Chief, Fosloas, Diedridan, Kelleru, battlefield, companions, specific, warbeads, forward · request |
| event\_say · 38>39 | otherwise → e.message:findi("hail") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L40) Sten, Harnak, Virtuoso, Freeport, songweaving, concert, studied, always, eager · greeting · variable |
| event\_trade · 48 | Chief Fosloas Warbeads #9924 + Chief Diedridans Warbeads #9925 + Chief Kellerus Warbeads #9926 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Sten_Harnak.lua#L49) Choir, Lore, dedication, definitely, creatures, constant, journeys · hunt · variable • Faction League of Antonican Bards #284 25 • Faction Knights of Truth #281 3 • Faction Guards of Qeynos #262 3 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward Etched Songweavers Longsword #9935 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01225

**Svinal Wyspin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Svinal_Wyspin.lua)

NPC candidates 8095

**Inputs** · hail / boat beacon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Svinal_Wyspin.lua#L3) Emporium, welcome · greeting |
| event\_say · 4 | e.message:findi("boat beacon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Svinal_Wyspin.lua#L5) Looking, Anon, lightstone, ak'anon, combine, getting, greater · directions, trade, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01226

**Theron Rolius** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua)

NPC candidates 8075

**Inputs** · hail / join the crusade / assist in other areas / retrieve the message / fishing duties / reef shark / hunt / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L3) \[join the crusade\] · Truthbringer, Knights, Truth, Freeport, Militia, proclaim, clerics, crusade, greater, grounds · directions, greeting · variable |
| event\_say · 4 | e.message:findi("join the crusade") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L5) \[assist in other areas\] · Freeport, Militia, Sir, Lucan, prepared, against, members, assist, bashed · gratitude |
| event\_say · 6 | e.message:findi("assist in other areas") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L7) \[retrieve the message / fishing duties\] · awaiting, delegate, retrieve, acolyte, fishing |
| event\_say · 8>9 | e.message:findi("retrieve the message") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L10) Venture, Commonlands, Qeynos, Hall, Truth, Eestyana, Naestra, courier, deliver, message, city, lake · request, gratitude · variable |
| event\_say · 8>11 | e.message:findi("retrieve the message") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L12) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 8>13 | e.message:findi("retrieve the message") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L14) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 16 | e.message:findi("fishing duties") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L17) \[reef shark / reef sharks\] · Right, Unfortunately, dangerous, sharkskin, creating, crusade, knights · hunt, question |
| event\_say · 18 | e.message:findi("reef shark") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L19) \[hunt\] · Reef, Even, Ocean, Tears, smallest, acolyte, require, docile, sharks · hunt • SummonCursorItem Empty Shark Sack #17937 |
| event\_say · 21 | e.message:findi("hunt") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L22) Travel, Ocean, Tears, shoulders, combined, numerous, returned, require · request, directions, gratitude |
| event\_say · 23 | e.message:findi("heal") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L24) Palious, Jartan, binding, require, temple, wounds, speak |
| event\_trade · 32 | player:GetFactionValue(NPC) \>= -500 and (dmh \> 0) | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L34) Fantastic, appreciation, sharkskin, paladins, testing, knight • Faction Knights of Truth #281 25 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 5 • Faction Steel Warriors #311 2 • QuestReward none · XP 1000 · coin 0c 0s 0g 3p |
| event\_trade · 44 | Sack of Sharkskins #13873 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Theron_Rolius.lua#L45) duties, shield, thanks, hard, work · gratitude • Faction Knights of Truth #281 25 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 5 • Faction Steel Warriors #311 2 • QuestReward Sharkskin Shield #13868 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01227

**Tholius Quey** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Tholius_Quey.lua)

NPC candidates 8051

**Inputs** · hail / knight / crusade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Tholius_Quey.lua#L3) \[fallen knight\] · Temple, Marr, Become, another, passion, welcome, caused, defeat · hunt, greeting · variable |
| event\_say · 4 | e.message:findi("knight") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Tholius_Quey.lua#L5) \[Crusade of Tears\] · Sir, Lucan, Lere, Knight, Truth, Crusade, Tears, proclaimed, d'lere, fallen, united, ruler |
| event\_say · 6 | e.message:findi("crusade") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Tholius_Quey.lua#L7) Knights, Truth, Erollisi, Mithaniel, Marr, Ocean, Tears, Faydwer, Freeport, Sir, Lucan, Lere, unfortunate, instructed |
| event\_trade · 14 | A tattered note #18736 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Tholius_Quey.lua#L15) Priests, Marr, Erollisi, Queen, Love, Wear, powerful, passion, welcome, taught, truly · greeting • Faction Priests of Marr #362 100 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 15 • QuestReward White and Blue Tunic\* #13556 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01228

**Thurion Desius** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Thurion_Desius.lua)

NPC candidates 8036

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01229

**Ton Twostring** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua)

NPC candidates 8101

**Inputs** · Hail / mail \| deliver \| kelethin \| highpass / interested / deliver \| kelethin / deliver \| highpass / silna songsmith / travis.\* tone / drizda tunesinger / dark deathsinger

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("kelethin") and not e.message:findi("highpass") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L9) \[deliver / Kelethin / Highpass\] · Highpass, Kelethin, messages, deliver, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") and e.message:findi("kelethin") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L11) Idia, Kelethin, compensate, troubles, guild, pouch, bard · request, directions • SummonCursorItem A Pouch of Mail (Kelethin) #18167 |
| event\_say · 13 | e.message:findi("deliver") and e.message:findi("highpass") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L14) Lislia, Goldtune, Highpass, compensate, entrance, highkeep, troubles, pouch · request, directions • SummonCursorItem A Pouch of Mail (Highpass) #18156 |
| event\_say · 16 | e.message:findi("silna songsmith") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L17) Silna, Songsmith, Rivervale, lives, small, city, folk |
| event\_say · 18 | e.message:findi("travis.\* tone") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L19) Travis, Two, Tone, Nektulos, Neriak, two-tone, forest, scouts, city, dark |
| event\_say · 20 | e.message:findi("drizda tunesinger") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L21) Drizda, Tunesinger, Feerrott, Oggok, scouts, city, near, ogre |
| event\_say · 22 | e.message:findi("dark deathsinger") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L23) Dark, Deathsinger, Innothule, Swamp, Grobb, scouts, troll, city, near |
| event\_trade · 29 | A Pouch of Mail (Freeport) #18164 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Ton_Twostring.lua#L30) interested, noteworthy, troubles, service, done · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward none · XP 100 · coin 0c 0s math.random(9)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01230

**Valeron Dushire** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua)

NPC candidates 8077

**Inputs** · hail / freeport militia / stop.\* lucan / sir lucan / went awry / hero / accept / have all the bones / who is \| him \| diggs / honored member / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L3) \[Freeport Militia\] · Sir, Valeron, Dushire, Knights, Truth, Mithaniel, Marr, Soon, Freeport, Militia, strength, tyranny, behind, leader |
| event\_say · 4 | e.message:findi("freeport militia") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L5) \[Sir Lucan\] · Freeport, Militia, Sir, Lucan, Lere, Jemoz, Theron, Truthbringer, against, control, nothing, respect, tyranny · standing |
| event\_say · 6>7 | e.message:findi("stop.\* lucan") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L8) Sir, Lucan, Every, Hall, Truth, impossible, testimony, carries, destroy, militia · request, hunt |
| event\_say · 6>9 | e.message:findi("stop.\* lucan") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L10) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 6>11 | e.message:findi("stop.\* lucan") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L12) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 14 | e.message:findi("sir lucan") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L15) \[went awry\] · Lucan, Sir, Temple, Marr, Priests, Knights, Truth, Gygus, formidable, requested, trainers, nothing, trained |
| event\_say · 16 | e.message:findi("went awry") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L17) \[stop Sir Lucan\] · During, Norrath, Sir, Lucan, Freeport, Militia, Sentry, Dillius, Priests, Marr, Someone, mercenaries, playground, overtaken |
| event\_say · 18>19 | e.message:findi("hero") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L20) \[accept\] · Kithicor, Dead, Tier, Dal, Holy, Quest, Hero's, experimented, necromantic, perverting, surrounded, attempted · request, question |
| event\_say · 22>23 | e.message:findi("accept") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L24) \[have all the bones\] · Neriak, Norrath, throughout, remaining, retrieved, scattered, already · request, directions |
| event\_say · 26>27 | e.message:findi("have all the bones") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L28) Excellent, Holy, Knight, Ping, Fuzzlecutter, Ask, Simon, Aldicott, Marr, Commonlands, outside, western, coffin, indeed · request, standing |
| event\_say · 30>31 | e.message:findi("who is") or e.message:findi("him") or e.message:findi("diggs") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L32) \[Hero\] · According, Paladin, Hero, recovered, bones, crest, tunic, lost |
| event\_say · 34>35 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 50 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L36) righteousness, shines, within, light |
| event\_say · 34>37 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 0 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L38) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 34>39 | e.message:findi("honored member") → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L40) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 42 | e.message:findi("heal") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L43) Palious, Jartan, binding, require, temple, wounds, speak |
| event\_trade · 50 | A tattered note #18737 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L51) Guild, welcome, let's, tunic, work · greeting • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • QuestReward Faded Purple Tunic\* #13554 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 58 | A Dusty Old Leg Bone #6701 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L59) \[him\] · adventurer, thought, mind · directions, greeting, question • QuestReward A Dusty Old Leg Bone #6701 · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · 61 | player:GetFactionValue(NPC) \>= 100 and A Testimony of Truth #18827 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Valeron_Dushire.lua#L62) Praise, Marr, Sir, Lucan, Tribunal, Hall, Truth, Sword, Faith, Beware, righteousness, impossible, remainder, redeemed · request, gratitude, warning • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • QuestReward Brilliant Sword of Faith #13947 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01231

**Zigg Flinn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Zigg_Flinn.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportn/Zigg_Flinn.lua#L3) Zigg · greeting · variable |

