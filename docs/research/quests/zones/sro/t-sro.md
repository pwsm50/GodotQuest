# Southern Desert of Ro · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Andad Filla](#t04641) · [Obretl](#t04642) · [Ortallius](#t04643) · [Rathmana Allin](#t04644) · [Smith Tv-ysa](#t04645) · [Terrorantula](#t04646)

## T04641

**Andad Filla** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Andad_Filla.lua)

NPC candidates 35030

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Andad_Filla.lua#L12) traveler, someone, waiting, bother · greeting |
| event\_trade · 18 | Torch of Ro #20533 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Andad_Filla.lua#L19) Seek, Misty, Tekcihta, Lake, Rathe, Run, arena, near, wind · directions • QuestReward Torch of Rathe #20534 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04642

**Obretl** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Obretl.lua)

NPC candidates 35176

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Obretl.lua#L3) living, place |

## T04643

**Ortallius** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Ortallius.lua)

NPC candidates 35036

**Inputs** · hail / dervish cutthroats / join the crusade / solusek / rathmana

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Ortallius.lua#L13) \[dervish cutthroats\] · Stand, Solusek, Death, cutthroats, dervish, reclaim, welcome, desert · greeting, conflict |
| event\_say · 14 | e.message:findi("dervish cutthroats") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Ortallius.lua#L15) \[join the crusade\] · Solusek, extermination, cutthroats, commanded, travelers, assault · question |
| event\_say · 16 | e.message:findi("join the crusade") | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Ortallius.lua#L17) Hunt, enthusiastically, insignia, deaths, rarely, reward · request, hunt, gratitude |
| event\_say · 18 | e.message:findi("solusek") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Ortallius.lua#L19) Solusek, Burning, Prince, Ortallius, righteousness, greatness, bestowed, created, crusade |
| event\_say · 20 | e.message:findi("rathmana") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Ortallius.lua#L21) \[Solusek / dervish cutthroats\] · Rathmana, Solusek, cutthroats, captured, mother's, dervish, desert |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Ortallius.lua#L27) instructed, gems, wait |
| event\_trade · 29 | Gem of Stamina #12348 + A Sparkling Sapphire #12349 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Ortallius.lua#L30) Burning, Prince, Redeemed, Practice, Evil, Long, approaches, completion, instructed, yourself, prepare · request, gratitude • Faction Temple of Solusek Ro #415 25 • Faction Shadowed Men #416 -1 • QuestReward Burning Rapier #7041 · XP 0 · coin 0c 0s 0g 4p |
| event\_trade · 34 | Cutthroat Insignia Ring #1903 + Cutthroat Insignia Ring #1903 + Cutthroat Insignia Ring #1903 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Ortallius.lua#L35) Continue, Defenders, righteousness, challenge, cleansing, addition, paladins • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward pool Rusty Short Sword #5013 \| Rusty Axe #5014 \| Rusty Scythe #5015 \| Rusty Broad Sword #5016 \| Rusty Long Sword #5019 \| Rusty Battle Axe #5020 \| Rusty Battle Axe #5020 \| Rusty Scimitar #5021 \| Rusty Bastard Sword #5022 \| Rusty Two Handed Sword #5023 \| Rusty Halberd #5024 \| Rusty Two Handed Battle Axe #5025 \| Rusty Sho |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04644

**Rathmana Allin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua)

NPC candidates 35056

**Inputs** · hail / business / traveling / offer / solusek / heretic / ortallius \| orc

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L5) \[traveling / business\] · Company, Won't, necessary, traveling, business, pleasant, supplies · trade, question |
| event\_say · 6 | e.message:findi("business") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L7) Someone, Rathmana, adventurer, traveling, merchant, course, metals · request, trade |
| event\_say · 8 | e.message:findi("traveling") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L9) \[offer\] · Ortallius, merchandise, wonderful, approach, bandits, believe · directions |
| event\_say · 10 | e.message:findi("offer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L11) Rathmana, beforehand, knowledge, exchange, retrieve, another · request, trade, question |
| event\_say · 12 | e.message:findi("solusek") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L13) Solusek, Burning, Prince, Rathmana, Ortallius, heretics, chooses, watches, desert, lives |
| event\_say · 14 | e.message:findi("heretic") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L15) Erudite, Erud, Solusek, Norrath, Since, Burning, Prince, necromancers, transported, completely, eventually, necromancy |
| event\_say · 16 | e.message:findi("ortallius") or e.message:findi("orc") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L17) Pay, mother's, opposite, blazing, anyway, curled · trade |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L23) believe |
| event\_trade · 25 | gold 30 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L26) Solusek, friend, guide, hand, luck • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward pool Spell: Force Shock #15022 \| Spell: Bind Affinity #15035 \| Spell: Lightning Bolt #15038 \| Spell: Quickness #15039 \| Spell: Whirl till you hurl #15303 \| Spell: Column of Fire #15328 \| Spell: Engulfing Darkness #15355 \| Spell: Banshee Aura #15364 \| Spell: Lifedraw #15445 \| Spell: Charm #15300 \| Rotted Illegible Scrol |
| event\_trade · 32 | Bayle List I #18808 + Bayle List II #18809 + Bayle List III #18810 + gold 20 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Rathmana_Allin.lua#L33) Rathmana, translation, child's, easiest, bother, earned · gratitude, trade, question • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Bayle List #18825 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04645

**Smith Tv-ysa** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Smith_Tv-ysa.lua)

NPC candidates 35032

**Inputs** · hail / Concordance of Research / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Smith_Tv-ysa.lua#L8) \[Concordance of Research\] · Concordance, Research, guardian |
| event\_say · 6>9 | e.message:findi("hail") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Smith_Tv-ysa.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 12 | e.message:findi("Concordance of Research") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Smith_Tv-ysa.lua#L13) \[interested\] · Concordance, Research, Runes, researching, interested, research', academia, volumes |
| event\_say · 14 | e.message:findi("interested") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Smith_Tv-ysa.lua#L15) Runes, Research, Concordance, lightstone, research', whichever, greater, several · request |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 0 and (ls \> 0) | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Smith_Tv-ysa.lua#L26) Runes, Research, lightstone, research', copy · gratitude, question • Faction Dark Bargainers #236 10 • Faction Dreadguard Outer #334 1 • Faction Dreadguard Inner #370 1 • QuestReward pool Runes and Research Volume I #18175 \| Runes and Research Volume II #18176 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 0 and (gls \> 0) | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Smith_Tv-ysa.lua#L37) Concordance, Research, lightstone, research', greater · gratitude, question • Faction Dark Bargainers #236 10 • Faction Dreadguard Outer #334 1 • Faction Dreadguard Inner #370 1 • QuestReward Concordance of Research #17504 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04646

**Terrorantula** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sro/Terrorantula.lua)

NPC candidates 35144

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_terrorantuling · 35069, 15, 0, xloc + 5, yloc, zloc, myheading |
| event\_death\_complete · - | — | spawn2 a\_terrorantuling · 35069, 15, 0, xloc - 5, yloc, zloc, myheading |
| event\_death\_complete · - | — | spawn2 a\_terrorantuling · 35069, 15, 0, xloc, yloc + 5, zloc, myheading |
| event\_death\_complete · - | — | spawn2 a\_terrorantuling · 35069, 15, 0, xloc, yloc - 5, zloc, myheading |

