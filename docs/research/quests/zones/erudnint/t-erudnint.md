# Erudin Palace · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Agryn Moonfield](#t00837) · [Akbaq Salid](#t00838) · [Chief Adair](#t00839) · [Ghanlin Skyphire](#t00840) · [Josper Kenshed](#t00841) · [Lanken Rjarn](#t00842) · [Mairee Silentone](#t00843) · [Markus Jaevins](#t00844) · [Nolusia Finharn](#t00845) · [Raskena Djor](#t00846) · [Sentinel Balthar](#t00847) · [Sentinel Charin](#t00848) · [Sentinel Cholis](#t00849) · [Sentinel Colm](#t00850) · [Sentinel Corin](#t00851) · [Sentinel Dadil](#t00852) · [Sentinel Desde](#t00853) · [Sentinel Edan](#t00854) · [Sentinel Golas](#t00855) · [Sentinel Hylin](#t00856) · [Sentinel Jeast](#t00857) · [Sentinel Knox](#t00858) · [Sentinel Laphis](#t00859) · [Sentinel Lixen](#t00860) · [Sentinel Nolbain](#t00861) · [Sentinel Ogen](#t00862) · [Sentinel Phis](#t00863) · [Sentinel Rysin](#t00864) · [Sentinel Thron](#t00865) · [Sentinel Tigonus](#t00866) · [Sentinel Vanil](#t00867) · [Sentinel Wren](#t00868) · [Shondo Billin](#t00869) · [Slansin](#t00870) · [Sparlus Penfold](#t00871) · [Toresian Fhabel](#t00872) · [Trilani Parlone](#t00873) · [Vasile Jahnir](#t00874) · [Warden Lius](#t00875)

## T00837

**Agryn Moonfield** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Agryn_Moonfield.lua)

NPC candidates 23065

**Inputs** · hail / guild coin / vasty deep water

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Agryn_Moonfield.lua#L3) Bank, Erudin, Agryn, manager, service, welcome · greeting, question |
| event\_say · 4 | e.message:findi("guild coin") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Agryn_Moonfield.lua#L5) guildmaster, guild, coin · trade |
| event\_say · 6 | e.message:findi("vasty deep water") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Agryn_Moonfield.lua#L7) Vasty, Deep, exchange, guilds, guild, water, coin · request, trade |
| event\_trade · 14 | Peacekeeper Token #13989 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Agryn_Moonfield.lua#L15) Peacekeeper, Vasty, Deep, already, sitting, hands, water, wrong • QuestReward Clear Water #13939 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00838

**Akbaq Salid** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Akbaq_Salid.lua)

NPC candidates 23077

**Inputs** · hail / sample / other / ancient snake

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:GetFaction(NPC) \<= 5 → e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Akbaq_Salid.lua#L7) \[samples\] · Erudin, Stonebrunt, Mountains, interested, acquiring, direction, recently, returned · greeting · variable |
| event\_say · 5>8 | player:GetFaction(NPC) \<= 5 → e.message:findi("sample") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Akbaq_Salid.lua#L9) \[others\] · Stonebrunt, Mountains, experiments, conducting, interested, sabretooth, different · directions |
| event\_say · 5>10 | player:GetFaction(NPC) \<= 5 → e.message:findi("other") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Akbaq_Salid.lua#L11) \[ancient snake\] · experimenting, gargantuan, interested, stonebrunt, mountains |
| event\_say · 5>12 | player:GetFaction(NPC) \<= 5 → e.message:findi("ancient snake") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Akbaq_Salid.lua#L13) assistance, properties, fashioned, uncovered, material · request, gratitude, trade |
| event\_say · 15>16 | otherwise → e.message:findi("hail") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Akbaq_Salid.lua#L17) entrust, quest |
| event\_trade · 25>26 | player:GetFaction(NPC) \<= 5 → Giant Leopard Hide #6960 + Giant White Sabertooth Hide #6946 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Akbaq_Salid.lua#L27) Titan, powerful, rewarded, services, spirits, known · variable • Faction Crimson Hands #233 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • Faction High Guard of Erudin #267 1 • QuestReward Astral Cloak of the Titans #2573 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 25>33 | player:GetFaction(NPC) \<= 5 → Gigantic Gorilla Hide #6958 + Gargantuan Panda Pelt #6964 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Akbaq_Salid.lua#L34) Excellent, condition, physical, happen, titans, unsure • Faction Crimson Hands #233 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • Faction High Guard of Erudin #267 1 • QuestReward Astral Leggings of the Titans #2575 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 25>40 | player:GetFaction(NPC) \<= 5 → Ancient Snake Skin #6947 + Platinum Thread #12097 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Akbaq_Salid.lua#L41) oppurtunity, anxiously, awaiting, mystical, powerful • Faction Crimson Hands #233 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • Faction High Guard of Erudin #267 1 • QuestReward Scaled Robe of the Elder Serpent #2574 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00839

**Chief Adair** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Chief_Adair.lua)

NPC candidates 23053

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Chief_Adair.lua#L3) business, citizen, quickly, speak · greeting, question |

## T00840

**Ghanlin Skyphire** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Ghanlin_Skyphire.lua)

NPC candidates 23042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18727 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Ghanlin_Skyphire.lua#L5) Ghanlin, Skyphire, Master, Wizard, Crimson, Hands, Let's, Here's, Raskena, She'll, mystical, training, devoted, started · request, directions, greeting • Faction Crimson Hands #233 100 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • Faction High Guard of Erudin #267 15 • QuestReward Old Used Robe\* #13550 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00841

**Josper Kenshed** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Josper_Kenshed.lua)

NPC candidates 23072

**Inputs** · hail / servant of wizardry / collect component \| special matter / collect component / special matter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Josper_Kenshed.lua#L3) \[servant of wizardry\] · knowledge, wizardry, forward, servant, within · directions, question |
| event\_say · 4 | e.message:findi("servant of wizardry") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Josper_Kenshed.lua#L5) \[collect components / special matter\] · apprentice, components, yourself, believe, collect · request, question |
| event\_say · 6>7>8 | e.message:findi("collect component") or e.message:findi("special matter") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("collect component") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Josper_Kenshed.lua#L9) Everfrost, Off, None, rust-covered, associates, creatures, wizard's, certain · request, directions • SummonCursorItem Empty Bag #17944 |
| event\_say · 6>7>11 | e.message:findi("collect component") or e.message:findi("special matter") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("special matter") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Josper_Kenshed.lua#L12) \[where is the scroll\] · Toxxulia, Ice, Capade, Column, Frost, Anyway, Ilanic, apprentice, victorious, everyone, returned, imagine · request, directions, question |
| event\_say · 6>14 | e.message:findi("collect component") or e.message:findi("special matter") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Josper_Kenshed.lua#L15) Crimson, Hands, quarrel, truly, trust · standing |
| event\_say · 6>16 | e.message:findi("collect component") or e.message:findi("special matter") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Josper_Kenshed.lua#L17) Crimson, Hands, relations, improve, nothing, death · conflict |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 100 and Bag of Ice Necklaces #13898 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Josper_Kenshed.lua#L26) apprentice, component, creation, greatest, nothing · request, gratitude, standing • Faction Crimson Hands #233 15 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -2 • Faction High Guard of Erudin #267 2 • QuestReward Servant's Staff #12208 · XP 1000 · coin 0c 7s 0g 0p |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 100 and Half of a Spell #12207 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Josper_Kenshed.lua#L34) Ilanic, Ice, Capa, Column, Frost, Don't, found, spell, hope, lose, mean · question • Faction Crimson Hands #233 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • Faction High Guard of Erudin #267 1 • QuestReward Spell: Column of Frost #15380 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00842

**Lanken Rjarn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Lanken_Rjarn.lua)

NPC candidates 23034

**Inputs** · hail / problem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Lanken_Rjarn.lua#L3) Feel, irritably, trainers, problem, hands, looks |
| event\_say · 4 | e.message:findi("problem") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Lanken_Rjarn.lua#L5) Nolusia's, Leave, problems, brother, concern, deals · standing |
| event\_trade · 12 | A tattered note #18729 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Lanken_Rjarn.lua#L13) Craft, Keepers, Here's, Nolusia, training, anxious, started, welcome, lesson · request, greeting • Faction Craftkeepers #231 100 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • Faction High Guard of Erudin #267 15 • QuestReward Old Patched Robe\* #13549 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00843

**Mairee Silentone** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Mairee_Silentone.lua)

NPC candidates 23019

**Inputs** · ancient hammer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("ancient hammer") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Mairee_Silentone.lua#L5) ancient, hammer, heard, mind · question |
| event\_trade · 14 | Soulbound Hammer #20478 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Mairee_Silentone.lua#L15) Interesting, Plane, Sky, artifact, retrieve, swirling, ancient, cursing · request, directions • QuestReward Dwarven Smiths Hammer #20479 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Dwarven Smiths Hammer #20479 + Swirling Sphere of Color #20494 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Mairee_Silentone.lua#L18) Kinlo, eventually, intricate, patterns, crystal, raising • QuestReward Hammer of the Ancients #20485 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00844

**Markus Jaevins** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua)

NPC candidates 23037

**Inputs** · hail / crime / heretic / prisoner / purged / escaped

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua#L3) Erudin, overseer, address, manner, proper, city · greeting |
| event\_say · 4 | e.message:findi("crime") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua#L5) \[heretics\] · Erudin, Actually, Most, Erudite, non-erudite, committed, defective, heretics, inferior |
| event\_say · 6 | e.message:findi("heretic") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua#L7) \[prisoner\] · Erudites, necromancy, magicians, heretics, prisoner, snooping |
| event\_say · 8 | e.message:findi("prisoner") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua#L9) \[purged\] · Jail, Master, Lius, memorizing, heretic's, finally, heretic, infidel · request, directions, question |
| event\_say · 10 | e.message:findi("purged") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua#L11) Through, Erudite, Cleansers, accused's, cleansed, assured, magical, organs |
| event\_say · 12 | e.message:findi("escaped") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua#L13) Escaped, sentinels, release, proof, body, evil · request, directions |
| event\_trade · 20 | A tattered note #18728 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua#L21) Nowhere, Norrath, Gatecallers, Remember, Gatecaller, Vasile, summoning, interest, training, greater, welcome · directions, greeting • Faction Gate Callers #254 100 • Faction High Guard of Erudin #267 15 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • QuestReward Old Torn Robe\* #13548 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Bones #13127 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua#L28) knighted, young, fine, keep, work • Faction Gate Callers #254 25 • Faction High Guard of Erudin #267 3 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -3 • QuestReward none · XP 1000 · coin 0c math.random(5)s 0g 0p |
| event\_trade · 35 | Bones #13128 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Markus_Jaevins.lua#L36) knighted, young, fine, keep, work • Faction Gate Callers #254 50 • Faction High Guard of Erudin #267 7 • Faction High Council of Erudin #266 5 • Faction Heretics #265 -7 • QuestReward none · XP 1000 · coin 0c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00845

**Nolusia Finharn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Nolusia_Finharn.lua)

NPC candidates 23000

**Inputs** · hail / visitor \| moodoro / citizen / prexus / quellious

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Nolusia_Finharn.lua#L3) \[visitor or citizen of Erudin\] · Lanken, Erudin, citizen, visitor, sent · greeting, question · variable |
| event\_say · 4 | e.message:findi("visitor") or e.message:findi("moodoro") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Nolusia_Finharn.lua#L5) Vasty, Inn, questions, defilers, remember, tonight, answer |
| event\_say · 6 | e.message:findi("citizen") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Nolusia_Finharn.lua#L7) defilers, evening, better, inside, palace |
| event\_say · 8 | e.message:findi("prexus") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Nolusia_Finharn.lua#L9) Prexus, Oceanlord, Vasty, Deep, created, oceans, sacred, waters, world |
| event\_say · 10 | e.message:findi("quellious") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Nolusia_Finharn.lua#L11) Quellious, Tranquil, Within, doorways, brought, hidden, enter, minds · directions |

## T00846

**Raskena Djor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Raskena_Djor.lua)

NPC candidates 23041

**Inputs** · hail / ghanlin / gather

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Raskena_Djor.lua#L5) Raskena, Ghanlin, brings, send · greeting, question |
| event\_say · 6 | e.message:findi("ghanlin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Raskena_Djor.lua#L7) \[gather\] · components, experiment, rewarded, conduct, meaning · request |
| event\_say · 8 | e.message:findi("gather") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Raskena_Djor.lua#L9) Toxxulia, Forest, collected, beetles, require, beetle, reward · request, directions, gratitude |
| event\_trade · 16 | Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Leg #13250 + Fire Beetle Leg #13250 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Raskena_Djor.lua#L17) Nice, payment, passed, spell, task, work · request • QuestReward pool Spell: Sphere of Light #15373 \| Spell: Frost Bolt #15054 \| Spell: True North #15205 \| Spell: Minor Shielding #15288 \| Spell: Shock of Frost #15372 \| Spell: Numbing Cold #15374 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00847

**Sentinel Balthar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua)

NPC candidates 23025

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Balthar.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00848

**Sentinel Charin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua)

NPC candidates 23043

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Charin.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00849

**Sentinel Cholis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua)

NPC candidates 23057

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Cholis.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00850

**Sentinel Colm** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua)

NPC candidates 23061

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Colm.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00851

**Sentinel Corin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua)

NPC candidates 23070

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Corin.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00852

**Sentinel Dadil** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua)

NPC candidates 23039

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Dadil.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00853

**Sentinel Desde** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua)

NPC candidates 23026

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Desde.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00854

**Sentinel Edan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua)

NPC candidates 23035

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Edan.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00855

**Sentinel Golas** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua)

NPC candidates 23044

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Golas.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00856

**Sentinel Hylin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua)

NPC candidates 23023

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Hylin.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00857

**Sentinel Jeast** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua)

NPC candidates 23031

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Jeast.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00858

**Sentinel Knox** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua)

NPC candidates 23066

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Knox.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00859

**Sentinel Laphis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua)

NPC candidates 23027

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Laphis.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00860

**Sentinel Lixen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua)

NPC candidates 23024

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Lixen.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00861

**Sentinel Nolbain** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua)

NPC candidates 23068

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Nolbain.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00862

**Sentinel Ogen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua)

NPC candidates 23048

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Ogen.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00863

**Sentinel Phis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua)

NPC candidates 23067

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Phis.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00864

**Sentinel Rysin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua)

NPC candidates 23059

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Rysin.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00865

**Sentinel Thron** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua)

NPC candidates 23045

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Thron.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00866

**Sentinel Tigonus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua)

NPC candidates 23069

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Tigonus.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00867

**Sentinel Vanil** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua)

NPC candidates 23060

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Vanil.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00868

**Sentinel Wren** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua)

NPC candidates 23058

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L19) Vasty, Deep, Inn, located, outside, inside, palace, lower · directions |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L21) Bluehawk's, outside, suggest, palace, tavern, within |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L23) Bank, Erudin, Palace, Erud, located, level, lower |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L25) Palace, Erud, outside, shop · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("weapons") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L29) City, Armory, Palace, Erud, outside, leave, gate, gems, near · standing |
| event\_say · 30 | e.message:findi("jail") or e.message:findi("prison") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L31) City, Office, inside, palace, prison, level, lower |
| event\_say · 32 | e.message:findi("who.\* chief") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L33) Chief, Adair, operations, oversees, sentinel, highest, ranking |
| event\_say · 34 | e.message:findi("what.\* sentinel") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sentinel_Wren.lua#L35) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00869

**Shondo Billin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Shondo_Billin.lua)

NPC candidates 23021

**Inputs** · hail / tonic / where is the heretic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Shondo_Billin.lua#L5) \[tonic\] · Brell, nothing, tonic, wrong, city |
| event\_say · 6 | e.message:findi("tonic") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Shondo_Billin.lua#L7) Erudite, Qeynos, Erud's, Tonic, Brell, vomiting, insides, called, needed, wanted · question |
| event\_say · 8 | e.message:findi("where is the heretic") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Shondo_Billin.lua#L9) Vasty, Deep, Ale, heretic, request, asking, bottle, drink · conflict, question |
| event\_trade · 16 | Vasty Deep Ale #13126 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Shondo_Billin.lua#L17) Gulp, Aaahhh, Paineel, That's, rendezvous, heretic's, floating, mumbled, sailing • Faction Gem Choppers #255 10 • Faction Merchants of Ak\`Anon #288 2 • Faction King Ak\`Anon #333 2 • Faction Dark Reflection #238 -2 • Faction Clan Grikbar #1604 -1 • QuestReward none · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00870

**Slansin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Slansin.lua)

NPC candidates 23001, 23078

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Slansin.lua#L5) welcome, feel, free · greeting |
| event\_trade · 12 | Inert Potion #13983 |  |
| event\_trade · 12>13 | Inert Potion #13983 → NPC.Class == 41 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Slansin.lua#L14) expecting, require, mixing · gratitude • Faction Craftkeepers #231 -1 • Faction High Council of Erudin #266 -1 • Faction Heretics #265 1 • Faction High Guard of Erudin #267 -1 • QuestReward none · XP 300 · coin 0c math.random(5)s 0g 0p • depop |
| event\_trade · 12>22 | Inert Potion #13983 → NPC.Class == 14 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Slansin.lua#L23) Slansin, another, fortune, potion, stolen, crate · standing, conflict • Faction Coalition of Tradefolk Underground #336 2 • Faction Coalition of Tradefolk #229 2 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward none · XP 300 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00871

**Sparlus Penfold** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sparlus_Penfold.lua)

NPC candidates 23017

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Sparlus_Penfold.lua#L3) Odus, Chronicle, knowledge, current, further, someone, events · trade |

## T00872

**Toresian Fhabel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Toresian_Fhabel.lua)

NPC candidates 23073

**Inputs** · hail / study enchantment / study wizard / study magic / study heretic / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Toresian_Fhabel.lua#L5) \[study\] · Craftkeepers, enchantment, welcome, called, circle, friend · greeting, question |
| event\_say · 6 | e.message:findi("study enchantment") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Toresian_Fhabel.lua#L7) welcome, circle, blood · greeting, conflict |
| event\_say · 6>8 | e.message:findi("study enchantment") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(23078) == false or eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(23001) == false | unique\_spawn eq.ChooseRandom(23078,23001), 0, 0, 575, 683, -12.13, 78 |
| event\_say · 11 | e.message:findi("study wizard") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Toresian_Fhabel.lua#L12) Crimson, Hands, Palace, Erud, within, found, visit · directions |
| event\_say · 13 | e.message:findi("study magic") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Toresian_Fhabel.lua#L14) Gatecallers, assist, magic, speak, ours, ways |
| event\_say · 15 | e.message:findi("study heretic") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Toresian_Fhabel.lua#L16) Every, Erudite, black-hearted, contemplate, forbidden, heretics, studying · question |
| event\_say · 17>18 | e.message:findi("assist") → player:GetFactionValue(NPC) \>= 100 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Toresian_Fhabel.lua#L19) Ahhhhh, Slansin, Church, Marr, Freeport, mysteriously, disappeared, however, potions, cleric · variable • SummonCursorItem Inert Potion #13983 |
| event\_say · 17>21 | e.message:findi("assist") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Toresian_Fhabel.lua#L22) Craftkeepers, discuss, require, service, welcome, circle · greeting |
| event\_say · 17>23 | e.message:findi("assist") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Toresian_Fhabel.lua#L24) Leave, Craftkeepers, consequences, immediately, standing, amongst, welcome · greeting, standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00873

**Trilani Parlone** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Trilani_Parlone.lua)

NPC candidates 23020

**Inputs** · hail / husband

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Trilani_Parlone.lua#L6) \[husband\] · adventurer, husband, word · request, greeting, question |
| event\_say · 7 | e.message:findi("husband") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Trilani_Parlone.lua#L8) Tolkar, Felwithe, beloved, husband, lives, study, hard |
| event\_trade · 15 | Black Stone Candlestick #1598 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Trilani_Parlone.lua#L16) Fire, Peak, Goblin, Wizards, Unrest, candlestick, divinatory, suspension, hellebore, substance · request • QuestReward Magical Suspension Fluid #1596 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18 | Divinatory Concoction #1597 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Trilani_Parlone.lua#L19) Teir, Dal, Ghasts, Yeolarn, High, Tower, Erudin, monstrosities, candlestick, divinatory, unordinary, creations • Faction Faydarks Champions #246 15 • Faction Keepers of the Art #275 3 • Faction King Tearis Thex #279 2 • Faction The Dead #239 -3 • QuestReward Powder of Unanimation #1599 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Faded Cloak #1056 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Trilani_Parlone.lua#L26) Tunare, Wear, gratitude, daughter, humblest, returned, trouble · gratitude • Faction Faydarks Champions #246 15 • Faction Keepers of the Art #275 3 • Faction King Tearis Thex #279 2 • Faction The Dead #239 -3 • QuestReward Mystic Cloak #1057 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00874

**Vasile Jahnir** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Vasile_Jahnir.lua)

NPC candidates 23074

**Inputs** · hail / slight problem \| summoning / slight problem / summoning

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Vasile_Jahnir.lua#L6) Gatecallers, knowledge, taught, offer, power, seek · directions, greeting, question |
| event\_say · 7>8>9 | e.message:findi("slight problem") or e.message:findi("summoning") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("slight problem") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Vasile_Jahnir.lua#L10) Toxxulia, During, Slay, Fire, Flux, Burn, available, residence, whichever, watchful, command · request, hunt |
| event\_say · 7>8>11 | e.message:findi("slight problem") or e.message:findi("summoning") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("summoning") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Vasile_Jahnir.lua#L12) Norrath, Gatecaller, summoners, summoning, summoned, daggers, supreme · request |
| event\_say · 7>14 | e.message:findi("slight problem") or e.message:findi("summoning") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Vasile_Jahnir.lua#L15) Gatecallers, respect, trust, earn · standing |
| event\_say · 7>16 | e.message:findi("slight problem") or e.message:findi("summoning") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Vasile_Jahnir.lua#L17) Gatecallers, Leave, approach, summoned, forth, dare, rage · standing |
| event\_trade · - | — | [L24 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Vasile_Jahnir.lua#L24) summoned, daggers, loaves, black, bread |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 100 and Summoned: Black Bread #13078 + Summoned: Black Bread #13078 + Summoned: Dagger #7305 + Summoned: Dagger #7305 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Vasile_Jahnir.lua#L27) \[slight problem\] · Gatecaller, Cumbersome, Nevertheless, Gatecallers, assistance, merchants, magician, mastered, circles • Faction Gate Callers #254 5 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • Faction Heretics #265 -1 • QuestReward Gloves of the Gatecaller #12209 · XP 175 · coin 0c 0s 0g 0p |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 100 and Troll Head #13895 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Vasile_Jahnir.lua#L35) Erudite, excellent, knowledge, promised, student, brain • Faction Gate Callers #254 10 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • Faction Heretics #265 -1 • QuestReward Spell: Fire Flux #15313 · XP 250 · coin 0c 0s math.random(20)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00875

**Warden Lius** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Warden_Lius.lua)

NPC candidates 23022

**Inputs** · hail / hollow men / heretic's remain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Warden_Lius.lua#L5) \[hollow men\] · citizen, hollow, place, keep · greeting |
| event\_say · 6 | e.message:findi("hollow men") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Warden_Lius.lua#L7) Erudin, Erud's, Crossing, literally, cleansed, criminal, sentence, anarchy · conflict |
| event\_say · 8 | e.message:findi("heretic's remain") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnint/Warden_Lius.lua#L9) Guildmaster, Markus, impossible, prisoner, returned, skirmish, thieving · directions, standing |

