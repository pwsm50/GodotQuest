# Cabilis East · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a froglok slave](#t00405) · [an Iksar crusader](#t00406) · [Arch Duke Xog](#t00338) · [Brewer Prixal](#t00339) · [Bugrin the Gatherer](#t00340) · [Clerk Doval](#t00341) · [Crusader Zixo](#t00342) · [Drill Master Dal](#t00343) · [Drill Master Kyg](#t00344) · [Drill Master Vygan](#t00345) · [Grand Master Glox](#t00346) · [Grype](#t00347) · [Haggle Baron Klok](#t00348) · [Half Elf Maiden](#t00349) · [Hierophant Dexl](#t00350) · [Hierophant Granix](#t00351) · [Hierophant Oxyn](#t00352) · [Hierophant Zand](#t00353) · [Himart Kichith](#t00354) · [Klok Dytar](#t00355) · [Klok Ephmir](#t00356) · [Klok Foxmyr](#t00357) · [Klok Gogon](#t00358) · [Klok Hoga](#t00359) · [Klok Ixmid](#t00360) · [Klok Mugruk](#t00361) · [Klok Poklon](#t00362) · [Klok Scaznar](#t00363) · [Klok Tempar](#t00364) · [Klok Unlar](#t00365) · [Klok Vednir](#t00366) · [Klok Wyga](#t00367) · [Librarian Zimor](#t00368) · [Lord Gikzic](#t00369) · [Lord Korzin](#t00370) · [Lord Qyzar](#t00371) · [Master Bain](#t00372) · [Master Glox](#t00373) · [Master Niska](#t00374) · [Master Raska](#t00375) · [Prime Hierophant Vek](#t00376) · [Prime Patriarch Vuzx](#t00337) · [Sarth Scarscale](#t00377) · [Shezlie Furscale](#t00378) · [Sirtha Scarscale](#t00379) · [Smithy Bashdyn](#t00380) · [Smithy Krikt](#t00381) · [Smithy Qag](#t00382) · [Smithy Vyx](#t00383) · [Smithy Xzatik](#t00384) · [Smithy Ygen](#t00385) · [Soulbinder Shakar](#t00386) · [Squire Gristle](#t00387) · [The Toilmaster](#t00388) · [Trooper Azalin](#t00389) · [Trooper Begzei](#t00390) · [Trooper Byzin](#t00391) · [Trooper Feglesh](#t00392) · [Trooper Fryp](#t00393) · [Trooper Googin](#t00394) · [Trooper Ishlin](#t00395) · [Trooper Keplar](#t00396) · [Trooper Nagraz](#t00397) · [Trooper Nishnish](#t00398) · [Trooper Rofylin](#t00399) · [Trooper Shestar](#t00400) · [War Baron Eator](#t00401) · [War Historian Kobl](#t00402) · [Weaponsmith Grugl](#t00403) · [Zazlan Furscale](#t00404)

## T00405

**a froglok slave** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/a_froglok_slave.lua)

NPC candidates 106005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Grayish Liquid #14799 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/a_froglok_slave.lua#L5) fearfully, beverage, clutches, greenish, assumes · request • QuestReward Froglok Goo #14805 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00406

**an Iksar crusader** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/an_Iksar_crusader.lua)

NPC candidates 106301

**Inputs** · hail / sent / traitor / charasis tome / recipients / spider riders / ready to depart

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_say · 8 | e.message:findi("hail") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/an_Iksar_crusader.lua#L9) Pain, attention, follower, together, clicks, heels · greeting, question |
| event\_say · 10 | e.message:findi("sent") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/an_Iksar_crusader.lua#L11) \[traitor / Charasis Tome / recipients\] · Still, Lords, Charasis, Tome, single-handed, delivering, formidable, recipients, certainly |
| event\_say · 12 | e.message:findi("traitor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/an_Iksar_crusader.lua#L13) \[ready to depart\] · Cabilis, Outland, disguised, outfitted, territory, skinless, outpost · question |
| event\_say · 14 | e.message:findi("charasis tome") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/an_Iksar_crusader.lua#L15) \[ready to depart\] · Charasis, Tome, apprehend, returned, traitor, depart, temple |
| event\_say · 16 | e.message:findi("recipients") | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/an_Iksar_crusader.lua#L17) \[spider riders\] · Evil, Bloated, disembowelment, inflicted, opponents, skinless, covered |
| event\_say · 18 | e.message:findi("spider riders") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/an_Iksar_crusader.lua#L19) Most, Little, encounters, reported, skinless, spiders, appear |
| event\_say · 20 | e.message:findi("ready to depart") | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/an_Iksar_crusader.lua#L21) Beware, disguised, hillside, returned, skinless, outpost · request, directions, warning, trade • SummonCursorItem A Coin #12691 |
| event\_timer · - | — | depop |

## T00338

**Arch Duke Xog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua)

NPC candidates 106109

**Inputs** · hail / greenmist / who is argest / ancient / where is argest / strange iksar / test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L3) Crusaders, Greenmist, Scaled, Mystics, Cazic, Thule, cazic-thule, suffering, grounds, belong, sacred · standing |
| event\_say · 4 | e.message:findi("greenmist") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L5) \[Argest\] · Greenmist, Unholy, Khukri, Rile, 1056, Argest, Pure, destroyed, knowledge, libraries, surprised, explorer · question |
| event\_say · 6 | e.message:findi("who is argest") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L7) \[ancient library\] · Lord, Pain, Argest, Kunark, Greenmist, believed, crusader, explorer, location, returned · directions |
| event\_say · 8 | e.message:findi("ancient") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L9) \[where\] · Within, Lord, Argest, discovered, themselves, decimated, discovery, explorers |
| event\_say · 10 | e.message:findi("where is argest") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L11) Alas, Greenmist, Argest, Reports, Legion's, Frontier, Mountain, Argest's, despondent, captured, digested, locating, question |
| event\_say · 12 | e.message:findi("strange iksar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L13) \[test\] · Crusader, According, Geanik, information, apparently, concerning, converting, obviously |
| event\_say · 14 | e.message:findi("test") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L15) Learning, Righteousness, Lord, Fear, Father, Crusader, Righteous, undistracted, reference, sapphires, actions, action · request, directions |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L21) traitor's, maggot, rubies, head, rest · question |
| event\_trade · - | — | [L22 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L22) sapphires, action, maggot, proof, rest · question |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L23) Hero, Khukri, Tome, Vok, Zov, requested, crusader, brought, true |
| event\_trade · 25 | Guild Summons #18205 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L26) Lords, Pain, Cazic, Thule, Crusaders, Seek, Lord, Gikzic, brotherhood, cazic-thule, hierophants, knighthood, deliver · request, directions, greeting • Faction Crusaders of Greenmist #442 100 • Faction Legion of Cabilis #441 25 • QuestReward Pawn's Khukri #5120 · XP 200 · coin math.random(10)c math.random(3)s 0g 0p |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 100 and Stupendous Tome #18051 + Hero's Khukri #5126 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L32) Vok, Zov, Cazic, Lord, Pain, yourself, abandon, legible, scrolls, accept · directions • Faction Crusaders of Greenmist #442 10 • Faction Legion of Cabilis #441 2 • QuestReward Lord of Pain's Khukri #5128 · XP 25000 · coin 0c 0s 0g math.random(8)p |
| event\_trade · 36 | Illegible Note: Bracer #14791 | [L37 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L37) \[strange Iksar\] · Finally, Several, Geanik, Goblins, Warsliks, Wood, Iksar, furthering, crusaders, loathsome, recently, against |
| event\_trade · 38 | Traitor's Heart #14807 + Sapphire #10034 + Sapphire #10034 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L39) resolving, reward, thanks, issue · gratitude • QuestReward Xog's Reference: Bracer #14808 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Illegible Note: Gauntlets #14792 | [L42 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L42) Right, Lord's, righteousness, instruction, direction, quietly, reading · request, hunt, directions · variable |
| event\_trade · 43 | Head of Blackhand #14806 + Star Ruby #10032 + Star Ruby #10032 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L44) done · gratitude · variable • QuestReward Xog's Reference: Gauntlet #14809 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 46 | Greenmist Icon #14814 | [L47 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Arch_Duke_Xog.lua#L47) Without, You're, Leave, profession, distance, suddenly, balcony, disdain · standing · variable • Faction Crusaders of Greenmist #442 -25 • Faction Legion of Cabilis #441 -6 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00339

**Brewer Prixal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Brewer_Prixal.lua)

NPC candidates 106096

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Brewer_Prixal.lua#L3) Brewer, Prixal, Kunark, astonishing, assortment, beverages, heartiest, drinks |

## T00340

**Bugrin the Gatherer** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Bugrin_the_Gatherer.lua)

NPC candidates 106302

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · - | — | depop |

## T00341

**Clerk Doval** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Clerk_Doval.lua)

NPC candidates 106122

**Inputs** · hail / proposition / deliver the restraining order / sisters of scale / about the skulls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Clerk_Doval.lua#L3) \[proposition\] · Looking, proposition, adventurer, lager, looks, sorts · question |
| event\_say · 4 | e.message:findi("proposition") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Clerk_Doval.lua#L5) \[deliver the restraining order\] · Legion, restraining, restraint, drinking, training, troopers · request, standing, question |
| event\_say · 6 | e.message:findi("deliver the restraining order") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Clerk_Doval.lua#L7) \[sign the restraining order\] · Ozlot, Ogmire, Nish, Frogzin, Gummin, Inkin, Roklon, Taer, Fryp, Selbat, alphabetical, restraining, restraint, troopers' · directions, trade • SummonCursorItem Legion Order #18240 |
| event\_say · 9 | e.message:findi("sisters of scale") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Clerk_Doval.lua#L10) \[about the skulls\] · ancients, babble, skulls, heard • DoAnim 49 |
| event\_say · 12 | e.message:findi("about the skulls") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Clerk_Doval.lua#L13) Trakanon, swallowed, hundred, babble, called, course · request, trade • DoAnim 48 |
| event\_trade · 20 | Legion Order #18250 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Clerk_Doval.lua#L21) personal, troopers, library, rowdy, band · gratitude, trade • Faction Cabilis Residents #440 3 • Faction Legion of Cabilis #441 1 • QuestReward pool The Book of Knowledge #12460 \| The Code of Combat #12461 · XP 1200 · coin 0c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00342

**Crusader Zixo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Crusader_Zixo.lua)

NPC candidates 106024

**Inputs** · hail / no / yes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Crusader_Zixo.lua#L5) handed, empty, knave, lose, pike · question |
| event\_say · 6 | e.message:findi("no") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Crusader_Zixo.lua#L7) Straighten, convince, wallowed, little, wretch, pride |
| event\_say · 8 | e.message:findi("yes") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Crusader_Zixo.lua#L9) Toilmaster, floating, pouring, prevent, breath, chance · request, directions, question • SummonCursorItem A Ragged Book #18271 |
| event\_trade · 16 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Crusader_Zixo.lua#L17) Lucky, Praise, Cazic, Thule, cazic-thule, thinking, chance, earned, return · request, gratitude • Faction Cabilis Residents #440 100 • Faction Legion of Cabilis #441 25 • QuestReward Partisan's Pike #5130 · XP 0 · coin 1c 1s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00343

**Drill Master Dal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua)

NPC candidates 106079

**Inputs** · Hail / new recruit / soldier / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L3) \[new recruit / legion soldier\] · Another, recruit, soldier, legion, leave, speak · directions, standing, question |
| event\_say · 4>5 | e.message:findi("new recruit") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L6) \[ready for your task\] · Partisan, Fortress, Talishan, blacksmith, broodlings, available, dimwitted, knowledge · standing, question |
| event\_say · 4>7 | e.message:findi("new recruit") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L8) Iksar, anything, resident |
| event\_say · 4>9 | e.message:findi("new recruit") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L10) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 12>13 | e.message:findi("soldier") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L14) War, Baron, Marrtail's, Marauders, encountered, unavailable, themselves, operating, forsaken · request, directions |
| event\_say · 12>15 | e.message:findi("soldier") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L16) Iksar, anything, resident |
| event\_say · 12>17 | e.message:findi("soldier") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L18) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 20>21 | e.message:findi("ready") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L22) Partisan, Into, Hopefully, sabertooth, skeletons, curscale, decaying, rewarded · request, conflict • SummonCursorItem Partisan Pack #17997 |
| event\_say · 20>24 | e.message:findi("ready") → player:GetFactionValue(NPC) \>= 0 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L25) Iksar, anything, resident |
| event\_say · 20>26 | e.message:findi("ready") → otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L27) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 100 and Marauder Snout Ring 'MM' #12915 + Marauder Snout Ring 'MM' #12915 + Marauder Snout Ring 'MM' #12915 + Marauder Snout Ring 'MM' #12915 | [L36 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L36) shimmering, slithering, available, tailors, working · directions • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward pool Leech Husk Tunic #12917 \| Leech Husk Leggings #12918 \| Leech Husk Gloves #12919 \| Leech Husk Wrist Bands #12920 \| Leech Husk Boots #12921 · XP 1000 · coin 0c math.random(15)s 0g 0p |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 100 and Full Partisan Pack #12673 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Dal.lua#L44) \[ready for the task\] · Fantastic, Partisan, Drill, Master, Vygan, formidable, continue, yourself, curskin, defense · gratitude, trade · variable • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Curscale Buckler #12674 · XP 250 · coin 0c math.random(15)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00344

**Drill Master Kyg** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua)

NPC candidates 106077

**Inputs** · Hail / pike / beasts / weapons / moglok / Hikyg

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L3) \[footman pike\] · Time, Iksar, Empire, recruits, footman, weapons, welcome, fight · greeting |
| event\_say · 4 | e.message:findi("pike") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L5) \[slay many beasts\] · Fail, Forsaken, footman, warrior, beasts, exiled, prove · hunt |
| event\_say · 6>7 | e.message:findi("beasts") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L8) \[weapons of our foes\] · Fill, footman's, combined, returned, footman, militia · request, hunt • SummonCursorItem Footmans Pack #17027 |
| event\_say · 6>10 | e.message:findi("beasts") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L11) Iksar, anything, resident |
| event\_say · 6>12 | e.message:findi("beasts") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L13) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 15>16 | e.message:findi("weapons") → player:GetFactionValue(NPC) \>= 100 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L17) Fill, Froglok, Two, javelins, required, bounder, weapons, goblin |
| event\_say · 15>18 | e.message:findi("weapons") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L19) Iksar, anything, resident |
| event\_say · 15>20 | e.message:findi("weapons") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L21) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 23>24 | e.message:findi("moglok") → player:GetFactionValue(NPC) \>= 100 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L25) \[assist Warlord Hikyg\] · Warlord, Hikyg, Swamp, Gate, Trooper, Moglok, encountered, difficulty, requested, situation, soldier · directions, question |
| event\_say · 23>26 | e.message:findi("moglok") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L27) Iksar, anything, resident |
| event\_say · 23>28 | e.message:findi("moglok") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L29) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 31>32 | e.message:findi("Hikyg") → player:GetFactionValue(NPC) \>= 100 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L33) Footman, Moglok, garrison, instruct, mission, swamp, note · request • SummonCursorItem A Sealed Note #18234 |
| event\_say · 31>35 | e.message:findi("Hikyg") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L36) Iksar, anything, resident |
| event\_say · 31>37 | e.message:findi("Hikyg") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L38) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_trade · - | — | [L45 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L45) instructed, footmans, militia, return, full · request |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= 100 and Full Footman's Pack #12430 + Militia's Pike #5131 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Kyg.lua#L48) \[Memory of Sebilis\] · Kyg, Forge, War, Baron, Memory, Sebilis, legionnaire, footman's, audience, footman, subject • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Footman Head Plans #12475 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00345

**Drill Master Vygan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua)

NPC candidates 106078

**Inputs** · hail / militia pike / upgrade the partisan pike / what geozite tool / want a geozite tool / true warrior of the legion / partisan of cabilis

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L3) Drill, Master, Legion, Cabilis, chitchat, fortress, summoned, chosen, guild · directions |
| event\_say · 4>5 | e.message:findi("militia pike") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L6) \[geozite tool / desire to upgrade the partisan pike\] · Cabilis, performed, partisan, pursuits, upgraded, warriors · question |
| event\_say · 4>7 | e.message:findi("militia pike") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L8) Iksar, anything, resident |
| event\_say · 4>9 | e.message:findi("militia pike") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L10) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 12>13 | e.message:findi("upgrade the partisan pike") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L14) Someone, Iksar, swamplands, escaping, partisan, smuggled, contact · request |
| event\_say · 12>15 | e.message:findi("upgrade the partisan pike") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L16) Iksar, anything, resident |
| event\_say · 12>17 | e.message:findi("upgrade the partisan pike") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L18) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 20>21 | e.message:findi("what geozite tool") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L22) \[want a geozite tool\] · Geozite, Tool, Legion, Cabilis, broodling, necessary, serrated, warriors, produce · question |
| event\_say · 20>23 | e.message:findi("what geozite tool") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L24) Iksar, anything, resident |
| event\_say · 20>25 | e.message:findi("what geozite tool") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L26) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 28>29 | e.message:findi("want a geozite tool") → player:GetFactionValue(NPC) \>= 100 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L30) Cabilis, scorpions, scorpion, combine, pincers, satchel · request, directions • SummonCursorItem Pincer Satchel #17993 |
| event\_say · 28>32 | e.message:findi("want a geozite tool") → player:GetFactionValue(NPC) \>= 0 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L33) Iksar, anything, resident |
| event\_say · 28>34 | e.message:findi("want a geozite tool") → otherwise | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L35) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 37>38 | e.message:findi("true warrior of the legion") → player:GetFactionValue(NPC) \>= 100 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L39) Legion, claim, proof, wrath |
| event\_say · 37>40 | e.message:findi("true warrior of the legion") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L41) Iksar, anything, resident |
| event\_say · 37>42 | e.message:findi("true warrior of the legion") → otherwise | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L43) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 45>46 | e.message:findi("partisan of cabilis") → player:GetFactionValue(NPC) \>= 100 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L47) Bah, Report, Drill, Masters, incompetence, broodling, overcome, pray |
| event\_say · 45>48 | e.message:findi("partisan of cabilis") → player:GetFactionValue(NPC) \>= 0 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L49) Iksar, anything, resident |
| event\_say · 45>50 | e.message:findi("partisan of cabilis") → otherwise | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L51) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_trade · - | — | [L58 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L58) partisan, militia, traitor, escort, wield |
| event\_trade · 60 | Guild Summons #18203 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L61) \[a partisan of Cabilis / militia pike\] · Hmmph, Drill, Masters, Cabilis, blacksmithing, broodlings, partisan's, partisan, rewarded · trade, question • Faction Legion of Cabilis #441 100 • Faction Cabilis Residents #440 25 • Faction Scaled Mystics #445 25 • Faction Crusaders of Greenmist #442 25 • Faction Swift Tails #444 25 • QuestReward copper math.random(0,5) · silver math.random(0,2) · Partisan's Pike #5130 · exp 500 |
| event\_trade · 69 | player:GetFactionValue(NPC) \>= 100 and Froglok Escort Fife #12675 + An Iksar Head #12677 + Partisan's Pike #5130 | [L70 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L70) \[geozite tool\] · Past, mancatchers, militiaman, expected, perfomed, geozite • Faction Legion of Cabilis #441 10 • Faction Cabilis Residents #440 2 • Faction Scaled Mystics #445 2 • Faction Crusaders of Greenmist #442 2 • Faction Swift Tails #444 2 • QuestReward Militia's Pike #5131 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 77 | player:GetFactionValue(NPC) \>= 100 and Full Pincer Satchel #12658 | [L78 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Drill_Master_Vygan.lua#L78) \[geozite tool\] · Cabilis, Lord, instructed, obviously, desires, geozite, upgrade · request, gratitude • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward pool Note to Iksar Lord #18213 \| Note to Iksar Lord #18211 \| Note to Iksar Lord #18210 · XP 200 · coin math.random(10)c math.random(10)s math.random(3)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00346

**Grand Master Glox** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua)

NPC candidates 106100

**Inputs** · hail / trial of agility / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L4) greeting, reaction, shows |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trial of agility") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L6) \[ready\] · agility, claimed, others, tested, ready · question |
| event\_say · 2>7>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready") → player:GetFactionValue(NPC) \>= 100 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L9) prepared, hope, spar • CastSpell 2064, player.ID, 0, 1 |
| event\_say · 2>7>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L12) Swifttail, Caste, desires, further, service, share |
| event\_say · 2>7>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L14) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 17>18 | otherwise → e.message:findi("hail") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L19) greeting, reaction, shows |
| event\_trade · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L26) disappointment, confusion, implying, suddenly, realize |
| event\_trade · 28 | Guild Summons #18204 | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L29) Master, Bain, meditation, callused, forearms, forward, heavily · directions • Faction Swift Tails #444 200 • Faction Legion of Cabilis #441 50 • QuestReward Shackle of Dust #4190 · exp 1000 |
| event\_trade · 34 | Illegible Note: Helm #14788 | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L35) Grand, Master, Xlixinar, incoherently, immediately, intructions, meditation, whispering • QuestReward Note from Glox #18980 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 37 | a Tiny Collar #14782 + Star Ruby #10032 + Star Ruby #10032 | [L38 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grand_Master_Glox.lua#L38) slightly, nods • QuestReward Glox Reference #14783 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00347

**Grype** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grype.lua)

NPC candidates 106004

**Inputs** · hail / blue talon / stein

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grype.lua#L3) Looks, another, gulps, down, i'll, rest |
| event\_say · 4 | e.message:findi("blue talon") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grype.lua#L5) Fist, Hmpf, introduce, bruisers, nothin', didn't, motto · directions • DoAnim 5 |
| event\_say · 7>8 | e.message:findi("stein") → player:GetFactionValue(NPC) \>= 100 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grype.lua#L9) Lishen, staggering, acquired, business, drinking, favorite · request |
| event\_say · 7>10 | e.message:findi("stein") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grype.lua#L11) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 7>12 | e.message:findi("stein") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grype.lua#L13) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_trade · - | — | [L20 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grype.lua#L20) Ahhh, friends, coming, drinks, keep, shot |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 100 and A Stein #12862 | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grype.lua#L23) Blue, Talon, sloshing, treasure, broken, faints, nearly • QuestReward Foot of Candlestick #12852 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Cabilis Pale Ale #12609 + Cabilis Pale Ale #12609 + Cabilis Pale Ale #12609 + Cabilis Pale Ale #12609 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Grype.lua#L26) Blue, Talon, buuurrrpppp, expecting, swallows, yourself, helping · gratitude, trade, question • QuestReward none · XP 100 · coin math.random(5)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00348

**Haggle Baron Klok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Haggle_Baron_Klok.lua)

NPC candidates 106060

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Haggle_Baron_Klok.lua#L3) Haggle, Baron, discuss, matters, scents, smells, heavy · greeting, trade, question |

## T00349

**Half Elf Maiden** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Half_Elf_Maiden.lua)

NPC candidates 106023

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Half_Elf_Maiden.lua#L3) Baron, usually, person, sends, type · question |
| event\_trade · 9 | Klok's Seal #1096 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Half_Elf_Maiden.lua#L10) protection, careful, expect, family, father · request, gratitude, warning • QuestReward Sealed Letter #18863 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00350

**Hierophant Dexl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Dexl.lua)

NPC candidates 106101

**Inputs** · Hail / di nozok sent / sisters / vagnar

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Hail") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Dexl.lua#L6) \[sent\] · Bah, Away, preocupied, continues, examining, chanting, ignores · standing, question |
| event\_say · 4>7>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("di nozok sent") → player:GetFactionValue(NPC) \>= 100 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Dexl.lua#L9) \[Sisters of Scale\] · Egg, Sisters, Scale, Channeler, hierophant, splatters, holding, cudgel, female · request, directions · variable |
| event\_say · 4>7>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("di nozok sent") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Dexl.lua#L11) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 4>7>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("di nozok sent") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Dexl.lua#L13) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 4>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sisters") | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Dexl.lua#L16) Hmmph, Sisters, Scale, Vagnar, channeler, legendary, clothing, retrieve, mystics · directions, question • DoAnim 33 |
| event\_say · 4>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("vagnar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Dexl.lua#L19) Lord, Hierophant, channeler, competent, material, supplies, capable · standing |
| event\_say · 21>22 | otherwise → e.message:findi("Hail") | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Dexl.lua#L23) Bah, Away, preocupied, continues, examining, chanting, ignores · standing, question |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 100 and Iron Cudgel of the Channeler #5145 + An Iksar Skull #12748 + An Iksar Skull #12750 + An Iksar Skull #12749 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Dexl.lua#L32) Sisters, Scale, Dexl, Whew, hierophant's, returned, rewarded, ancient, cudgel · request, question • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward Iron Cudgel of the Hierophant #5146 · XP 140000 · coin 0c 0s 0g 10p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00351

**Hierophant Granix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua)

NPC candidates 106114

**Inputs** · hail / visions / dreams cloud your mind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua#L7) Leave, Faceless, company, visions, desire, little, peace · standing · variable |
| event\_say · 5>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua#L9) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 11>12 | e.message:findi("visions") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua#L13) Charasis, None, Something, Howling, Stones, investigate, happenings, happening, brothers, returned |
| event\_say · 11>14 | e.message:findi("visions") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua#L15) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 17>18 | e.message:findi("dreams cloud your mind") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua#L19) Ancient, Leader, Kaesora, Mystic, darkness, describe, terrible, spirits, coming · conflict |
| event\_say · 17>20 | e.message:findi("dreams cloud your mind") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua#L21) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= 100 and A Dusty Iksar Skull #30984 | [L31 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua#L31) Oracle, Qulin, necromancer, ancient's, ancients, animated, intently · request · variable • QuestReward A Dusty Iksar Skull #30984 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 100 and Note to Granix #30986 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua#L35) Cudgel, Heirophant, forcefully, ancients, ancient, glowing, spirits · request · variable • QuestReward Ornate Skull Case #17134 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= 100 and A Filled Ornate Skull Case #30988 + Iron Cudgel of the Hierophant #5146 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Granix.lua#L39) \[dreams / cloud\] · Commune, Ancestors, enlightenment, knowledge, troubling, ancients, brethren · variable • QuestReward SkyIron Cudgel of the Arisen #5148 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00352

**Hierophant Oxyn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua)

NPC candidates 106103

**Inputs** · hail / temple tasks / daily tasks / mud crabs / lost skulls / iron cudgel / larger problem / ancient skull / liquid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L6) \[temple tasks\] · Hierophants, Cabilis, Scale, Mystics, petitioners, ancients, guidance, temple, guide · greeting, question |
| event\_say · 7 | e.message:findi("temple tasks") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L8) \[perform daily tasks.\] · Temple, Terror, Scaled, Mystics, Crusaders, Greenmist, necessary, brothers, requires, perform, upkeep |
| event\_say · 9>10 | e.message:findi("daily tasks") → player:GetFactionValue(NPC) \>= 100 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L11) \[mud crabs\] · Component, Scaled, Mystics, importantly, components, following, devotion, mosquito · request, trade • SummonCursorItem Component Mortar #17020 |
| event\_say · 9>13 | e.message:findi("daily tasks") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L14) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 9>15 | e.message:findi("daily tasks") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L16) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 18 | e.message:findi("mud crabs") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L19) Mud, Lake, Ill, Omen, crustaceans, mudcaked, handful, forage, shores · directions |
| event\_say · 21>22 | e.message:findi("lost skulls") → player:GetFactionValue(NPC) \>= 100 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L23) Trilac, Brotherhoods, Crusaders, Every, disappearance, clairvoyants, petitioner, ancients, intruder · request, conflict |
| event\_say · 21>24 | e.message:findi("lost skulls") → player:GetFactionValue(NPC) \>= 0 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L25) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 21>26 | e.message:findi("lost skulls") → otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L27) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 29 | e.message:findi("iron cudgel") | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L30) \[lost skulls\] · Iron, Cudgel, Clairvoyant, mistaken, looking, finger, gather, handed · request, directions, standing • DoAnim 170 |
| event\_say · 33>34 | e.message:findi("larger problem") → player:GetFactionValue(NPC) \>= 100 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L35) \[assist in collecting the ancient skulls\] · collecting, hierophant, original, supposed, ancient · conflict |
| event\_say · 33>36 | e.message:findi("larger problem") → player:GetFactionValue(NPC) \>= 0 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L37) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 33>38 | e.message:findi("larger problem") → otherwise | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L39) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 41>42 | e.message:findi("ancient skull") → player:GetFactionValue(NPC) \>= 100 | [L43 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L43) Hmmm, First, Cleansers, Outlands, Hand, clairvoyant, prepared, unbroken, prowess, cudgel · request, directions, standing |
| event\_say · 41>44 | e.message:findi("ancient skull") → player:GetFactionValue(NPC) \>= 0 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L45) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 41>46 | e.message:findi("ancient skull") → otherwise | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L47) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 49>50 | e.message:findi("liquid") → eq.is\_the\_scars\_of\_velious\_enabled() | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L51) Rile, Crusaders, Greenmist, Seek, interlopers, determined, alchemist, corrupted, determine · directions |
| event\_trade · - | — | [L58 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L58) Trilac, Brotherhood, petitioner, cudgel, placed, skulls, three |
| event\_trade · 60 | player:GetFactionValue(NPC) \>= 0 and A note to Oxyn #3895 | [L61 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L61) \[liquid\] · Crusader, pleasure, prophecy, quickly, resting, visions · request • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 • QuestReward Bottle of Liquid Deklium #3892 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 65 | player:GetFactionValue(NPC) \>= 0 and Chunk of Tynnonium #3886 | [L66 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L66) Seek, Rile's, Librarian, Zimor, instruct, creator, further, learned, torment · request, directions • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 • QuestReward Note to Librarian Zimor #3893 + Chunk of Tynnonium #3886 · exp 5000 |
| event\_trade · 71 | player:GetFactionValue(NPC) \>= 100 and Full Component Mortar #12403 | [L72 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L72) \[lost skulls / iron cudgel of the clairvoyant\] · Oxyn, clairvoyant, nourishment, appreciate, broodlings, furscales · gratitude, trade • Faction Scaled Mystics #445 2 • Faction Legion of Cabilis #441 1 • QuestReward Cursed Wafers #12406 + Cursed Wafers #12406 · exp 50 |
| event\_trade · 77 | player:GetFactionValue(NPC) \>= 100 and Morgl Skull #12721 + Logrin Skull #12722 + Waz Skull #12723 + Iron Cudgel of the Petitioner #5140 | [L78 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L78) \[much larger problem\] · Excellent, clairvoyant, yourself, missing, problem, cudgel · standing • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 5 • QuestReward Iron Cudgel of the Clairvoyant #5141 · XP 2000 · coin 0c 0s 0g 1p |
| event\_trade · 83 | player:GetFactionValue(NPC) \>= 100 and Skull with I #12724 + Skull with II #12725 + Iron Cudgel of the Clairvoyant #5141 | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Oxyn.lua#L84) \[the chosen saviour\] · Hierophant, Zand, ancient, collect, further, saviour, chosen · request, directions · variable • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 5 • QuestReward Iron Cudgel of the Seer #5142 · XP 60000 · coin 0c 0s 5g 1p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00353

**Hierophant Zand** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua)

NPC candidates 106102

**Inputs** · chosen savior / hail / no / yes / skulls of di nozok

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("chosen savior") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L6) Skulls, Ancients, However, Froglok, Hexdoll, Frogloks, outlands, retrieve, honored, prowess, goblin · request, directions |
| event\_say · 4>7 | e.message:findi("chosen savior") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L8) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 4>9 | e.message:findi("chosen savior") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L10) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 12 | e.message:findi("hail") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L13) Cazic, Thule, Hatz, cazic-thule, everlasting, suffering, ancients, cudgel · question |
| event\_say · 14 | e.message:findi("no") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L15) Continue, Suffering, awaits, follow, hear, pain, path |
| event\_say · 16 | e.message:findi("yes") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L17) Toilmaster, Yesssss, unfortunate, transforms, speaker's, suffering, extended · request, directions • SummonCursorItem A Ragged Book #18271 |
| event\_say · 19 | e.message:findi("skulls of di nozok") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L20) legendary, infernal, whatever, digging, goblins · question • DoAnim 65 |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L27) Dai, Die, Become, channeler, ancient, prophet, recover, cudgel · request, conflict |
| event\_trade · 29 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L30) Lucky, Praise, Cazic, Thule, cazic-thule, thinking, chance, earned, return · request, gratitude • Faction Scaled Mystics #445 100 • Faction Legion of Cabilis #441 25 • QuestReward Iron Cudgel of the Petitioner #5140 · XP 0 · coin 1c 1s 0g 0p |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 100 and A Froglok Hex Doll #12734 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L37) Fine, adventurer, knowledge, purchase, written, lizard · request • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward The Bone Garrison #18054 · XP 80000 · coin 0c 0s 0g 5p |
| event\_trade · 42 | player:GetFactionValue(NPC) \>= 100 and Iksar Skull Helm #12741 + Iron Cudgel of the Prophet #5144 + Iksar Skull #12740 | [L43 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Hierophant_Zand.lua#L43) Nozok, Dexl, Farewell, Channeler, Cabilis, thoughts, reopens, closes, earned, pupils · directions, gratitude • Faction Scaled Mystics #445 20 • Faction Legion of Cabilis #441 5 • QuestReward Iron Cudgel of the Channeler #5145 · XP 120000 · coin 0c 0s 0g 10p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00354

**Himart Kichith** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Himart_Kichith.lua)

NPC candidates 106017

**Inputs** · hail / rare scroll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Himart_Kichith.lua#L3) \[rare scrolls\] · Himart, Kichith, Scaled, Mystics, storekeeper, interested, knowledge, valuable, looking · greeting |
| event\_say · 4 | e.message:findi("rare scroll") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Himart_Kichith.lua#L5) Talisman, Jasinth, Spirit, Scale, Cripple, Cannibalize, remaining, surfaced, scrolls, happen, indeed · request, directions |
| event\_trade · 13 | count \> 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Himart_Kichith.lua#L15) knowledge, gained, today, both • QuestReward pool Spell: Talisman of Shadoo #19267 \| Spell: Shroud of the Spirits #19271 \| Spell: Torrent of Poison #19274 \| Spell: Insidious Decay #19266 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00355

**Klok Dytar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Dytar.lua)

NPC candidates 106049

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Dytar.lua#L3) Going, Kunark, purification, assuredly, extractor, outfitter, elements · trade, question |

## T00356

**Klok Ephmir** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Ephmir.lua)

NPC candidates 106048

**Inputs** · hail / i need thinly sliced froglok / sharpen.\*disk / outlander

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Ephmir.lua#L3) Brood's, Alive, Dead, frogloks, delight, provide, trouble, desire · question |
| event\_say · 4 | e.message:findi("i need thinly sliced froglok") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Ephmir.lua#L6) \[sharpen the dull cutting disk\] · First, cutting, froglok, provide, sharpen, rather |
| event\_say · 7 | e.message:findi("sharpen.\*disk") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Ephmir.lua#L9) blacksmith, sharpening, froglok, provide, sharpen · request, directions • SummonCursorItem Dull Cutting Disk #12449 |
| event\_say · 11 | e.message:findi("outlander") | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Ephmir.lua#L12) Outlander, Tink, Babble, Bruiser, Noz, Firiona, lizards, mention, spotted, defeat, dubbed · hunt |
| event\_trade · 19 | Sharp Cutting Disk #12450 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Ephmir.lua#L21) Run, attaches, froglok, gristle, powered, begins • QuestReward Thin Sliced Froglok Meat #12445 + Thin Sliced Froglok Meat #12445 + Thin Sliced Froglok Meat #12445 + Thin Sliced Froglok Meat #12445 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00357

**Klok Foxmyr** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Foxmyr.lua)

NPC candidates 106047

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Foxmyr.lua#L3) Buy, Cabilis, fisherman, baiting, smells, waters, blood · trade, conflict |

## T00358

**Klok Gogon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Gogon.lua)

NPC candidates 106046

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Gogon.lua#L3) Whatever, Klok, Gogon, component, fletching, material, widdling, brushes · question |

## T00359

**Klok Hoga** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Hoga.lua)

NPC candidates 106053

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Hoga.lua#L3) Clay, Looking, treasures, treasure, creates, greater, covers · greeting, question |

## T00360

**Klok Ixmid** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Ixmid.lua)

NPC candidates 106045

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Ixmid.lua#L3) Searching, sparklies, journeys, outlands, found · question |

## T00361

**Klok Mugruk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Mugruk.lua)

NPC candidates 106059

**Inputs** · Hail / bristle silk / curscale armor / ^small service / perform.\* small service

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Mugruk.lua#L3) \[bristle silk\] · Ssss, Lucky, garmentsss, emperor's, finessst, bristle, emperor · greeting |
| event\_say · 4 | e.message:findi("bristle silk") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Mugruk.lua#L5) \[curscale armor\] · Huh, Under, Nahh, Still, Maybe, Hmm, affectionss, themselves, broodling, ssservice, curscale · question |
| event\_say · 6 | e.message:findi("curscale armor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Mugruk.lua#L7) \[small service\] · Curscale, Legion, Cabilisss, adventurers, broodlings, available, sssupply, service · question |
| event\_say · 8 | e.message:findi("^small service") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Mugruk.lua#L9) \[curscale armor / perform a small service\] · Legionnaires, Baron, curscale, demands, perform, service, ssskins · gratitude |
| event\_say · 10 | e.message:findi("perform.\* small service") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Mugruk.lua#L11) Combine, Mossst, Cabilisss, allegiance, available, important, curskins, curskin · request, gratitude, trade • SummonCursorItem Empty Curskin Bag #17992 |
| event\_trade · 19 | Full Curskin Bag #12655 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Mugruk.lua#L20) \[perform the small service\] · available, curscale, another, citizen, perform • Faction Cabilis Residents #440 5 • Faction Legion of Cabilis #441 1 • QuestReward pool Curscale Skullcap #4270 \| Curscale Snout Mount #4271 \| Curscale Choker #4272 \| Curscale Tunic #4273 \| Curscale Shawl #4274 \| Curscale Cape #4275 \| Curscale Belt #4276 \| Curscale Sleeves #4277 \| Curscale Gloves #4279 \| Curscale Leggings #4280 \| Curscale Boots #4281 · XP 10000 · coin math.random(0,9)c math.random(0, |
| event\_trade · 24 | Full Pouch of Leech Husks #12685 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Mugruk.lua#L25) Cabilis, broodling, prepared, training, already, granite · directions • Faction Cabilis Residents #440 3 • Faction Legion of Cabilis #441 1 • QuestReward Training Bag Husk #12687 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00362

**Klok Poklon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Poklon.lua)

NPC candidates 106055

**Inputs** · hail / talon southpaw / Sisters of Scale / What memory of Sebilis? / What steelhead gang? / lager

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Poklon.lua#L3) Pull, Its, traveler, troopers, thirsty, copper, drink · greeting, trade |
| event\_say · 4 | e.message:findi("talon southpaw") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Poklon.lua#L5) Talon, Southpaw, Thats, Master, Rinmark, possession, treasured, wrestling, gripping, remember |
| event\_say · 6 | e.message:findi("Sisters of Scale") and player:GetFaction(NPC) \< 6 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Poklon.lua#L7) Hmm, Babble, Kloks, Lake, Garrison, Sisters, Scale, Skull, Auction, Temple, bury, hear |
| event\_say · 8 | e.message:findi("What memory of Sebilis?") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Poklon.lua#L9) \[Steelhead gang\] · Legion, Lager, Puhh, That's, War, Baron, Sebilis, Steelhead, Cabilis, vomitorium, waltzing, blasted, brought, thieves |
| event\_say · 10 | e.message:findi("What steelhead gang?") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Poklon.lua#L11) Steelhead, Forsaken, Whew, Heheh, rebirthed, contests, frequent, involved, between |
| event\_say · 12 | e.message:findi("lager") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Poklon.lua#L13) Legion, Lager, You're, bloodwater, deadbone, drinking, yourself, allowed · standing, conflict, question |

## T00363

**Klok Scaznar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Scaznar.lua)

NPC candidates 106052

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Scaznar.lua#L3) Scaznar, Tailoring, adventuring, stitching, anything, rebirth, better · trade, standing |

## T00364

**Klok Tempar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Tempar.lua)

NPC candidates 106051

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Tempar.lua#L3) Chafe, Nothing, Lets, Cloth, displays, lizard's, overtake, apparel, breathe |

## T00365

**Klok Unlar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua)

NPC candidates 106058

**Inputs** · hail / bugrin / bixie berry pie / mudcomb muffin / mist myre pudding / honey berry pie / cactus tart / whipped hunkle pear pie / lichen clover sweet bread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L3) Heavy, Feel, sweetest, exactly, welcome, finest, treats · greeting, trade |
| event\_say · 4 | e.message:findi("bugrin") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L5) Bugrin, apprentice, protection, tutelage, yourself, concern · question |
| event\_say · 6 | e.message:findi("bixie berry pie") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L7) Bixie, Iksar, Bugrin, apprentice, nourished, poisonous, delivers, mistaken · question |
| event\_say · 8 | e.message:findi("mudcomb muffin") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L9) Mudcomb, mudcombs, muffins, require, indeed, morsel · question |
| event\_say · 10 | e.message:findi("mist myre pudding") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L11) Mist, Myre, City, ingredient, legendary, pudding, secret, made |
| event\_say · 12 | e.message:findi("honey berry pie") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L13) Honey, Warsliks, Woods, Overthere, Cabilis, dangerous, favorite, berries, become, dubbed |
| event\_say · 14 | e.message:findi("cactus tart") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L15) Dreadlands, ingredient, cactus, secret, comes, tarts |
| event\_say · 16 | e.message:findi("whipped hunkle pear pie") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L17) Dreadlands, Swamp, Hope, ingredients, necessary, fabulous, whipped, hunkle |
| event\_say · 18 | e.message:findi("lichen clover sweet bread") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L19) Iksar, Think, gatherers, clover, effort, lichen, obtain |
| event\_trade · 25 | Bixie Berry Pie #12676 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L26) questions, lockpick, answer, breaks, bugrin · question • unique\_spawn Bugrin\_the\_Gatherer · 106302, 0, 0, 120, 563, 4, 0 |

## T00366

**Klok Vednir** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Vednir.lua)

NPC candidates 106050

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Vednir.lua#L3) Encumbered, Treasures, Kunark, Lucky, craftsmanship, yourself, corners, outfit, craft · directions |

## T00367

**Klok Wyga** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Wyga.lua)

NPC candidates 106054

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Wyga.lua#L3) Haggle, Baron, instructs, complain, charge, prices |

## T00368

**Librarian Zimor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Librarian_Zimor.lua)

NPC candidates 106061

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Librarian_Zimor.lua#L3) Crusaders, Libraries, Chardok, Sacred, Khukri, Rile, Greenmist, Cazic, Thule, cazic-thule, immediately, creations, gathering, sanctuary · request, greeting |
| event\_trade · 10>11 | player:GetFaction(NPC) \< 8 → The History of the Greenmist #3887 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Librarian_Zimor.lua#L12) Lord, Hierophant, Oxyn, Librarian, information, attention, continues, disturbed, obviously · request • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 • QuestReward A note to Oxyn #3895 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 10>16 | player:GetFaction(NPC) \< 8 → Note to Librarian Zimor #3893 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Librarian_Zimor.lua#L17) Sarnak, Greenmist, shortsightedness, extraordinary, information, incredible, collected • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 • QuestReward Notes from the Greenmist Tome #18320 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00369

**Lord Gikzic** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua)

NPC candidates 106108

**Inputs** · hail / knight in training / test of a pawn / greater concern / retrieve the tome

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L5) \[knight in training\] · Lord, Pain, presence, training, foolish, intrude, knight · question |
| event\_say · 6 | e.message:findi("knight in training") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L7) \[wish to perform the test of a pawn\] · Complete, rewarded, perform, khukri, simple, begin · question |
| event\_say · 8>9 | e.message:findi("test of a pawn") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L10) Within, 4, Beware, Klok, Mugruk, formidable, available, hatchling, curscale, fighters · request, directions, gratitude, warning • SummonCursorItem Sarnak Head Pack #17017 |
| event\_say · 8>12 | e.message:findi("test of a pawn") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L13) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 8>14 | e.message:findi("test of a pawn") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L15) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_say · 17>18 | e.message:findi("greater concern") → player:GetFactionValue(NPC) \>= 100 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L19) \[retrieve the tome\] · Cabilis, Origins, Pain, expeditionary, overtaken, retreated, returning, abruptly · question |
| event\_say · 17>20 | e.message:findi("greater concern") → player:GetFactionValue(NPC) \>= 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L21) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 17>22 | e.message:findi("greater concern") → otherwise | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L23) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_say · 25>26 | e.message:findi("retrieve the tome") → player:GetFactionValue(NPC) \>= 100 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L27) Place, magically, remainder, powerful, combine, froglok · request, directions • SummonCursorItem A Page of A Tome #18229 |
| event\_say · 25>29 | e.message:findi("retrieve the tome") → player:GetFactionValue(NPC) \>= 0 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L30) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 25>31 | e.message:findi("retrieve the tome") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L32) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_trade · - | — | [L39 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L39) instructed, khukri, pawn's, return, sarnak · request |
| event\_trade · - | — | [L40 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L40) squire's, knave's, khukri, reward, unless · request, gratitude |
| event\_trade · 42 | player:GetFactionValue(NPC) \>= 100 and Full Pack of Sarnak Heads #12381 + Pawn's Khukri #5120 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L43) \[greater concern\] · formidable, opponents, precision, crusader, training • Faction Crusaders of Greenmist #442 10 • Faction Legion of Cabilis #441 2 • QuestReward Knave's Khukri #5121 · XP 100 · coin 0c 0s 1g 0p |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= 100 and Magically Locked Tome #12382 + Knave's Khukri #5121 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Gikzic.lua#L48) Soon, Lord, Pain, instructed, insanity, knight's, squire's, another · request, gratitude • Faction Crusaders of Greenmist #442 10 • Faction Legion of Cabilis #441 2 • QuestReward Squire's Khukri #5122 · XP 300 · coin 0c 0s 3g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00370

**Lord Korzin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua)

NPC candidates 106107

**Inputs** · hail / eternal suffering / sent / accept the calling

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L5) \[Eternal suffering\] · Eternal, suffering, seek · directions, question |
| event\_say · 6 | e.message:findi("eternal suffering") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L7) \[sent\] · Cazic, Thule, Were, Gikzic, cazic-thule, faithful, servants, blessed, curses · question |
| event\_say · 8>9 | e.message:findi("sent") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L10) \[accept the calling\] · Origins, Pain, Cazic, Thule, Skull, Torture, Lord, Kurn, cazic-thule, instructed, crusader, reported, talented · directions, question |
| event\_say · 8>11 | e.message:findi("sent") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L12) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 8>13 | e.message:findi("sent") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L14) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_say · 16>17 | e.message:findi("accept the calling") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L18) Seek, Kurn, Skull, Torture, Cazic, Thule, recognize, knight's, squire's, choice, easily · request, directions, gratitude |
| event\_say · 16>19 | e.message:findi("accept the calling") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L20) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 16>21 | e.message:findi("accept the calling") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L22) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_trade · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L29) Skull, Torture, possession, knight's, rewarded, squire's, khukri |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 100 and A Glowing Skull #12401 + Squire's Khukri #5122 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Korzin.lua#L32) Excellent, crusaders, magical, khukri, knight, squire • Faction Crusaders of Greenmist #442 10 • Faction Legion of Cabilis #441 2 • QuestReward Knight's Khukri #5123 · XP 1500 · coin 0c 0s math.random(0,15)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00371

**Lord Qyzar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua)

NPC candidates 106106

**Inputs** · hail / 371 AG.\* Rile \| Rile.\* 371 AG / zealot khukri / chalp diagram / rescue grizzle / matter of betrayal / visceral dagger / greenmist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L5) Father, birth, looks, sneer, year · question |
| event\_say · 6 | e.message:findi("371 AG.\* Rile") or e.message:findi("Rile.\* 371 AG") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L7) \[zealot khukri\] · allegiance, student, khukri, knight, search · directions, question |
| event\_say · 8>9 | e.message:findi("zealot khukri") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L10) \[Chalp diagram / rescue Grizzle\] · Grizzle, Kromdul, Chalp, dispatched, exchange, fortress, secretly, diagram · request, directions, question |
| event\_say · 8>11 | e.message:findi("zealot khukri") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L12) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 8>13 | e.message:findi("zealot khukri") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L14) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_say · 16>17 | e.message:findi("chalp diagram") → player:GetFactionValue(NPC) \>= 100 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L18) \[rescue Grizzle\] · Chalp, Grizzle, Kromdul, awaiting, grimaces, prisoner, another, diagram · request |
| event\_say · 16>19 | e.message:findi("chalp diagram") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L20) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 16>21 | e.message:findi("chalp diagram") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L22) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_say · 24 | e.message:findi("rescue grizzle") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L25) Chalp, diagram, become, khukri, knight, zealot · directions |
| event\_say · 26>27 | e.message:findi("matter of betrayal") → player:GetFactionValue(NPC) \>= 100 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L28) Goxnok, Charasis, Outlands, Hurry, charasis', delivered, entitled, evidence, departs • unique\_spawn an\_Iksar\_crusader · 106301, 0, 0, -113, 1000, -23.9, 30 |
| event\_say · 26>30 | e.message:findi("matter of betrayal") → player:GetFactionValue(NPC) \>= 0 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L31) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 26>32 | e.message:findi("matter of betrayal") → otherwise | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L33) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_say · 35>36 | e.message:findi("visceral dagger") → player:GetFactionValue(NPC) \>= 100 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L37) Brood, Kotiz, torturing, visceral, ancient, dagger, forged |
| event\_say · 35>38 | e.message:findi("visceral dagger") → player:GetFactionValue(NPC) \>= 0 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L39) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 35>40 | e.message:findi("visceral dagger") → otherwise | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L41) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_say · 43>44 | e.message:findi("greenmist") → player:GetFactionValue(NPC) \>= 100 | [L45 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L45) Greenmist, Father, Arch, Duke, delivered, knowledge, shudders, stumbled, ancient · question |
| event\_say · 43>46 | e.message:findi("greenmist") → player:GetFactionValue(NPC) \>= 0 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L47) Crusaders, Greenmist, knowledge, devotion, revealed, further, demand · directions |
| event\_say · 43>48 | e.message:findi("greenmist") → otherwise | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L49) Ignorant, Crusaders, Greenmist, suffering, nothing, ponder, lout |
| event\_trade · - | — | [L56 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L56) Chalp, diagram, khukri, knight, zealot |
| event\_trade · - | — | [L57 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L57) Charasis, Tome, disappoint, khukri, zealot, along, copy |
| event\_trade · - | — | [L58 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L58) crusader, saddened, visceral, failure, procure |
| event\_trade · 60 | player:GetFactionValue(NPC) \>= 100 and Chalp Diagram #12496 + Knight's Khukri #5123 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L61) \[matter of betrayal\] · Chalp, Being, betrayal, yourself, diagram, emperor, knight • Faction Crusaders of Greenmist #442 10 • Faction Legion of Cabilis #441 2 • QuestReward Zealot's Khukri #5124 · XP 1600 · coin 0c 0s math.random(0,10)g math.random(0,2)p |
| event\_trade · 65 | player:GetFactionValue(NPC) \>= 100 and Charasis Tome Copy #1730 + Zealot's Khukri #5124 + Charasis Tome #1729 | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L66) \[visceral dagger\] · Congratulations, Crusaders, Golin, Fodcod, celebration, dispatched, operatives, artifact, crusader · request, directions • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 5 • QuestReward Crusader's Khukri #5125 · XP 2000 · coin 0c 0s math.random(0,10)g math.random(0,2)p |
| event\_trade · 70 | player:GetFactionValue(NPC) \>= 100 and The Visceral Dagger #7324 + Crusader's Khukri #5125 | [L71 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L71) Ahhh, Temple, Terror, Cabilis, Crusaders, Greenmist, astonishment, returned, visceral, brought, dagger · greeting · variable • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 5 • QuestReward Hero's Khukri #5126 · XP 3000 · coin 0c 0s math.random(0,10)g math.random(0,3)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00372

**Master Bain** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua)

NPC candidates 106099

**Inputs** · Hail / Grand Master Glox / ready to train / menial tasks / tailor training bags / master rinmark

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L3) \[sent\] · welcome, sent · greeting, question |
| event\_say · 4>5 | e.message:findi("Grand Master Glox") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L6) \[ready to train\] · Grand, Master, Glox, Swifttail, Under, destruction, meditation, paramount, bothered, concerns · question |
| event\_say · 4>7 | e.message:findi("Grand Master Glox") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L8) Swifttail, Caste, desires, further, service, share |
| event\_say · 4>9 | e.message:findi("Grand Master Glox") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L10) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 12>13 | e.message:findi("ready to train") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L14) \[menial tasks\] · chronicler, knowledge, brothers, remember, training |
| event\_say · 12>15 | e.message:findi("ready to train") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L16) Swifttail, Caste, desires, further, service, share |
| event\_say · 12>17 | e.message:findi("ready to train") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L18) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 20>21 | e.message:findi("menial tasks") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L22) \[tailor training bags\] · Young, training, members, perform, require, menial |
| event\_say · 20>23 | e.message:findi("menial tasks") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L24) Swifttail, Caste, desires, further, service, share |
| event\_say · 20>25 | e.message:findi("menial tasks") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L26) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 28>29 | e.message:findi("tailor training bags") → player:GetFactionValue(NPC) \>= 100 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L30) Klok, Mugruk, ready-made, instruct, toughens, training, combine · request • SummonCursorItem Leech Husk Pouch #17998 |
| event\_say · 28>32 | e.message:findi("tailor training bags") → player:GetFactionValue(NPC) \>= 0 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L33) Swifttail, Caste, desires, further, service, share |
| event\_say · 28>34 | e.message:findi("tailor training bags") → otherwise | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L35) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 37 | e.message:findi("master rinmark") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L38) Seeking, Master, Rinmark, Court, Pain, Gone, Overthere, elements, thoughts, believe, thunder, headed · question |
| event\_trade · 44 | Pale White Tome #18468 + Vine Woven Basket #22923 | [L45 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L45) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 5 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 49 | Dim White Tome #18467 + Earthenware Bowl #22922 | [L50 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L50) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 5 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 54 | player:GetFactionValue(NPC) \>= 100 and Monk Training Bag #12688 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Bain.lua#L55) continue, exchange, training, service, accept · gratitude · variable • Faction Swift Tails #444 5 • Faction Legion of Cabilis #441 1 • QuestReward pool Sparring Headgear #4350 \| Sparring Facemask #4351 \| Sparring Collar #4352 \| Sparring Harness #4353 \| Sparring Shoulder Pads #4354 \| Sparring Rib Pad #4355 \| Sparring Arm Guards #4356 \| Sparring Grappler Gloves #4357 \| Sparring Shin Guards #4358 \| Sparring Clogs #4359 · XP 500 · coin 0c 0s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00373

**Master Glox** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Glox.lua)

NPC candidates 106120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Glox.lua#L5) agility, prove, ready, took · question |

## T00374

**Master Niska** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua)

NPC candidates 106097

**Inputs** · hail / no / yes / shackle of rock / fists of talon / troubles with.\* outlander / will be your personal courier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L3) Swifttails, Shackle, Dust, adornments, discipline, harnessers, identified, elegance · greeting, question |
| event\_say · 4 | e.message:findi("no") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L5) Toilmaster, Read, Cazic, Thule, immediately, disgrace, marking, hisses, praise · request, directions, question • SummonCursorItem A Ragged Book #18271 |
| event\_say · 7 | e.message:findi("yes") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L8) Broodling, Display, Brood, adornment, enemies, pride, ranks, sight |
| event\_say · 9>10 | e.message:findi("shackle of rock") → player:GetFactionValue(NPC) \>= 100 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L11) \[Fists of Talon\] · Shackle, Rock, Fists, Talon, complete, embraces, interest, yourself, amazing · directions, question |
| event\_say · 9>12 | e.message:findi("shackle of rock") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L13) Swifttail, Caste, desires, further, service, share |
| event\_say · 9>14 | e.message:findi("shackle of rock") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L15) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 17>18 | e.message:findi("fists of talon") → player:GetFactionValue(NPC) \>= 100 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L19) Court, Chronicler, Talon, Shackle, Rock, chronicled, obtain, points, fists, known |
| event\_say · 17>20 | e.message:findi("fists of talon") → player:GetFactionValue(NPC) \>= 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L21) Swifttail, Caste, desires, further, service, share |
| event\_say · 17>22 | e.message:findi("fists of talon") → otherwise | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L23) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 25>26 | e.message:findi("troubles with.\* outlander") → player:GetFactionValue(NPC) \>= 100 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L27) Klok, Ephmir, Baron, Shackles, Rock, Stone, encountered, outlanders, existence, outlander, hunting · directions |
| event\_say · 25>28 | e.message:findi("troubles with.\* outlander") → player:GetFactionValue(NPC) \>= 0 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L29) Swifttail, Caste, desires, further, service, share |
| event\_say · 25>30 | e.message:findi("troubles with.\* outlander") → otherwise | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L31) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 33>34 | e.message:findi("will be your personal courier") → player:GetFactionValue(NPC) \>= 100 | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L35) Master, Rinmark, resting, grabs, quick, feet · request • SummonCursorItem A Tin Box #12829 |
| event\_say · 33>37 | e.message:findi("will be your personal courier") → player:GetFactionValue(NPC) \>= 0 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L38) Swifttail, Caste, desires, further, service, share |
| event\_say · 33>39 | e.message:findi("will be your personal courier") → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L40) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_trade · - | — | [L47 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L47) Tsk, Talon's, Fists, gathering, shackle, closer, third, earn · request |
| event\_trade · - | — | [L48 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L48) shackles, caste, seeks, stone, item · request |
| event\_trade · 50 | player:GetFactionValue(NPC) \>= 100 and Iksar Right Hand =\|- #12797 + Iksar Left Hand =\|- #12798 + Iksar Left Hand =\|- #12799 | [L51 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L51) \[troubles with an outlander\] · disciplines, outlander, troubles, crudley, removes • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 2 • QuestReward Shackle of Rock #4193 · XP 20000 · coin 0c 0s math.random(0,10)g 0p |
| event\_trade · 55 | player:GetFactionValue(NPC) \>= 100 and An Outlander's Head #12821 + Shackle of Stone #4192 + Shackle of Rock #4193 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L56) \[personal courier\] · Shackle, Copper, Emperor, Mistress, Niska, outlander, personal, courier, pleased, someone · trade, question • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 2 • QuestReward Shackle of Copper #4194 · XP 40000 · coin 0c 0s math.random(0,10)g 0p |
| event\_trade · 60 | Light Grey Tome #18466 + Kromdul Bracelet #22921 | [L61 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L61) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 5 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 65 | Greyed Tome #18465 + Ring of the Construct #22920 | [L66 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L66) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 5 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 70 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Niska.lua#L71) Shackle, Dust, replacement, better, earned, care · gratitude • Faction Swift Tails #444 100 • Faction Legion of Cabilis #441 25 • QuestReward Shackle of Dust #4190 · XP 500 · coin 1c 1s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00375

**Master Raska** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua)

NPC candidates 106098

**Inputs** · hail / whiff / second shackle / shackle.\* stone / task.\* cleansing / gandan tailfist / whistling fist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L3) \[whiff\] · Hmmph, Expect, Maybe, appear, master, whiff · question |
| event\_say · 4 | e.message:findi("whiff") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L5) \[second shackle\] · Inexperienced, striking, shackle, second, sound, whiff |
| event\_say · 6>7 | e.message:findi("second shackle") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L8) Outlands, sabertooth, following, scorpion, skipping, yourself · request • SummonCursorItem First Rite Pack #17026 |
| event\_say · 6>10 | e.message:findi("second shackle") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L11) Swifttail, Caste, desires, further, service, share |
| event\_say · 6>12 | e.message:findi("second shackle") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L13) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 15>16 | e.message:findi("shackle.\* stone") → player:GetFactionValue(NPC) \>= 100 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L17) \[task of cleansing\] · Interested, cleansing, shackles, perform, shackle, earned · gratitude, question |
| event\_say · 15>18 | e.message:findi("shackle.\* stone") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L19) Swifttail, Caste, desires, further, service, share |
| event\_say · 15>20 | e.message:findi("shackle.\* stone") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L21) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 23>24 | e.message:findi("task.\* cleansing") → player:GetFactionValue(NPC) \>= 100 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L25) Iksar, traitorous, shackles, bandits, refused, shackle · request, directions, gratitude, trade |
| event\_say · 23>26 | e.message:findi("task.\* cleansing") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L27) Swifttail, Caste, desires, further, service, share |
| event\_say · 23>28 | e.message:findi("task.\* cleansing") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L29) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 31>32 | e.message:findi("gandan tailfist") → player:GetFactionValue(NPC) \>= 100 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L33) \[Whistling Fists\] · Gandan, Tailfist, Swifttails, Whistling, Fists, Iksar, Bandits, Unless, information, whereabouts, commander, regarding, require |
| event\_say · 31>34 | e.message:findi("gandan tailfist") → player:GetFactionValue(NPC) \>= 0 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L35) Swifttail, Caste, desires, further, service, share |
| event\_say · 31>36 | e.message:findi("gandan tailfist") → otherwise | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L37) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 39>40 | e.message:findi("whistling fist") → player:GetFactionValue(NPC) \>= 100 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L41) Whistling, Fists, disciplines, legendary, crafted, devised, wielder |
| event\_say · 39>42 | e.message:findi("whistling fist") → player:GetFactionValue(NPC) \>= 0 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L43) Swifttail, Caste, desires, further, service, share |
| event\_say · 39>44 | e.message:findi("whistling fist") → otherwise | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L45) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_trade · - | — | [L52 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L52) shackles, nothing, bandit, masks, clay |
| event\_trade · 54 | player:GetFactionValue(NPC) \>= 100 and Full First Rite Pack #12427 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L55) \[shackle of stone\] · intensity, succeeded, increase, required, training · variable • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 2 • QuestReward Shackle of Clay #4191 · XP 5000 · coin 0c 0s math.random(0,10)g 0p |
| event\_trade · 59 | player:GetFactionValue(NPC) \>= 100 and Shackle of Dust #4190 + Shackle of Clay #4191 + Iksar Bandit Mask #12428 + Iksar Bandit Mask #12428 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L60) Mistress, Niska, supremely, elements, earning, shackle, earned · gratitude · variable • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 2 • QuestReward Shackle of Stone #4192 · XP 10000 · coin 0c 0s math.random(0,10)g 0p |
| event\_trade · 64 | Faded White Tome #18469 + A Mechanical Iksar Tail #12822 | [L65 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L65) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 5 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 69 | Pure White Tome #18470 + Sealed Journal #22924 | [L70 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L70) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 5 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 74 | First Half of Torn Note #18232 + Second Half of Torn Note #18233 | [L75 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Master_Raska.lua#L75) Gandan, Tailfist, better, found, quest, fare, luck • Faction Swift Tails #444 5 • Faction Legion of Cabilis #441 1 • QuestReward Ancient Thin Flute #12429 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00376

**Prime Hierophant Vek** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua)

NPC candidates 106104

**Inputs** · hail / unique weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua#L3) Praise, Prime, Hierophant, Temple, Terror, Through, ancestors, suffering, ancients, priests, fellow |
| event\_say · 5 | e.message:findi("unique weapon") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua#L6) Though, Iksar, unintelligent, imagination, contagions, disgusting, imaginable |
| event\_trade · 14 | Guild Summons #18206 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua#L15) Scaled, Mystics, Ours, Through, Someday, Seek, hierophants, petitioner, ancestors, knowldege, suffering · directions, greeting • Faction Scaled Mystics #445 100 • Faction Legion of Cabilis #441 25 • QuestReward Iron Cudgel of the Petitioner #5140 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 21 | Solid Black Tome #18462 + Frozen Soulstone #22917 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua#L22) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 1 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Dark Black Tome #18359 + Skyfire Pumice #22916 | [L28 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua#L28) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 1 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Illegible Note: Pauldron #14795 | [L34 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua#L34) Right, Spine, Poison, Extract, Willow, Moss, Fire, Emeralds, Lord's, righteousness, instruction, direction, quietly, reading · request, hunt · variable |
| event\_trade · 36 | Illegible Note: Vambraces #14790 | [L37 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua#L37) \[unique weapon\] · Brothers, Legionnaire, Fallen, generations, recognizes, sacrifice, confused, greatest · request, question • QuestReward Hierophant's Knife #14784 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Hierophant's Knife #14784 + Diseased Tongue #14785 + Sapphire #10034 + Opal #10030 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua#L41) done · gratitude • QuestReward Vek's Reference: Vambraces #14786 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Fire Emerald #10033 + Fire Emerald #10033 + Froglok Goo #14805 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Prime_Hierophant_Vek.lua#L45) done · gratitude • QuestReward Vek's Reference: Pauldrons #14787 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00337

**Prime Patriarch Vuzx** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua)

NPC candidates 106084

**Inputs** · hail / powers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L3) \[powers\] · Patriarchs, Cabilis, develop, beasts, follow, powers, train · greeting |
| event\_say · 4 | e.message:findi("powers") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L5) Patriarch, Cabilis, First, Leech, Husks, insignificant, creatures, mastering, nuisances, heading · request, hunt |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L11) requested, leeches, husks, four |
| event\_trade · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L12) spiderling, requested, carapace, scarab, silks |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L13) requested, watchers, torches, goblin, four |
| event\_trade · - | — | [L14 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L14) Goblin, Hunter, Javelins, Sarnak, Broodling, Fangs, requested |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L15) Froglok, Tuk, Bucklers, requested, four |
| event\_trade · 17 | Leech Husk #12686 + Leech Husk #12686 + Leech Husk #12686 + Leech Husk #12686 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L18) Head, Field, Bone, Spiderling, Silks, Scarab, Carapace, nuisances, patriarch, bearing, believe, outside · request, gratitude • Faction Scaled Mystics #445 5 • Faction Legion of Cabilis #441 1 • QuestReward Patriarch's Bracer #7827 · exp 250 |
| event\_trade · 23 | Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Scarab Carapace #13849 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L24) Empires, Even, Locate, Goblin, Watcher, Signal, Torches, unintelligent, intelligence, intelligent, possessing, creatures · request, hunt • Faction Scaled Mystics #445 5 • Faction Legion of Cabilis #441 1 • QuestReward Patriarch's Cap #7828 · exp 400 |
| event\_trade · 29 | Watcher Signal Torch #12441 + Watcher Signal Torch #12441 + Watcher Signal Torch #12441 + Watcher Signal Torch #12441 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L30) Mere, Goblin, Hunters, Sarnak, Iksar, Empires, Journey, Hunter, Javelins, Broodling, Fangs, opportunity, wilderness, dragonmen · request, directions • Faction Scaled Mystics #445 8 • Faction Legion of Cabilis #441 2 • QuestReward Patriarch's Leggings #7829 · exp 600 |
| event\_trade · 35 | Sarnak Broodling Fang #14599 + Sarnak Broodling Fang #14599 + Goblin Hunter Javelin #12432 + Goblin Hunter Javelin #12432 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L36) Legion, Cabilis, Krup, Iksar, Froglok, Tuk, Warriors, unsuspecting, settlement, citizens, frogloks, ventures · request, directions • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 2 • QuestReward Patriarch's Claw #7830 · exp 1000 |
| event\_trade · 41 | Froglok Tuk Buckler #8999 + Froglok Tuk Buckler #8999 + Froglok Tuk Buckler #8999 + Froglok Tuk Buckler #8999 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L42) Congratulations, Patriarch, Hierophants, glimpsed, hatching, fulfill, learned, venture • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 2 • QuestReward Patriarch's Leather #7831 · exp 1000 |
| event\_trade · 47 | A tattered note #18848 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/%23Prime_Patriarch_Vuzx.lua#L48) \[powers\] · Hierophants, Wear, Legion, Cabilis, Scaled, Spiritist, inspiring, obedience, recognize, harness, powers • Faction Scaled Mystics #445 15 • Faction Legion of Cabilis #441 3 • QuestReward Dusty Green Tunic\* #13577 · exp 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00377

**Sarth Scarscale** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua)

NPC candidates 106011

**Inputs** · Hail / mantle of a crusader / armor / bracers / greaves / mask / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L5) \[mantle of a crusader\] · Sarth, Rile, worthiness, crusader, provided, hisses, loudly · gratitude, question |
| event\_say · 6 | e.message:findi("mantle of a crusader") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L7) \[armor / bracers / greaves / masks / breastplates\] · Father, Sirtha, breastplates, specialize, hatchling, address, bracers · standing |
| event\_say · 8 | e.message:findi("armor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L9) \[armor / bracers / greaves / masks / breastplates\] · Father, Sirtha, breastplates, specialize, hatchling, address, bracers |
| event\_say · 10 | e.message:findi("bracers") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L11) Bloodgills, broodling, sapphire, seconds, banded, bracer · request, question |
| event\_say · 12 | e.message:findi("greaves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L13) Zorash, Grachnist, themselves, excellent, merchants, attacked, deliver · request, question |
| event\_say · 14 | e.message:findi("mask") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L15) Kill, Queen, encountered, annoyance, emerald, banded, beyond · request, hunt, question |
| event\_say · 16 | e.message:findi("breastplate") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L17) Ahhhh, Fetch, Intact, breastplate, extremely, hatchling, scorpion, carcass · request, question |
| event\_trade · 24 | Bloodgill Scales #14824 + Banded Bracer #3061 + Sapphire #10034 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L25) Cazic's, glorious, agreed, curses, done, flow · gratitude • QuestReward Dreadscale Bracer #4971 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Boots of Zorash #14829 + Grachnist's Head #14820 + Banded Leggings #3063 + Star Ruby #10032 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L30) Cazic's, glorious, agreed, curses, done, flow · gratitude • QuestReward Dreadscale Greaves #4973 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Wings of the Drixie Queen #14827 + Banded Mask #3054 + Fire Emerald #10033 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L35) Cazic's, glorious, agreed, curses, done, flow · gratitude • QuestReward Dreadscale Mask #4975 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | A Sarnak War Braid #12982 + Scorpion Chitin #14821 + Banded Mail #3056 + Ruby #10035 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sarth_Scarscale.lua#L40) Cazic's, glorious, agreed, curses, done, flow · gratitude • QuestReward Dreadscale Breastplate #4969 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00378

**Shezlie Furscale** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Shezlie_Furscale.lua)

NPC candidates 106012

**Inputs** · hail / oxyn sent me / collect some more bundle / payment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Shezlie_Furscale.lua#L3) \[protect\] · Injured, broodlings, structures, unstable, yourself, careful · warning · variable |
| event\_say · 4 | e.message:findi("oxyn sent me") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Shezlie_Furscale.lua#L5) \[collect some more bundles / payment\] · Temple, Terror, interested, bundles, collect, helping, passing · request |
| event\_say · 6 | e.message:findi("collect some more bundle") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Shezlie_Furscale.lua#L7) Bargynn's, Digger, Sythrax's, Another, recruitment, spectacles, watchman's, collected, guantlets · request |
| event\_say · 8 | e.message:findi("payment") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Shezlie_Furscale.lua#L9) Payment, rebuilding, currently, equipment, funds, spent |
| event\_trade · 16 | Banded Mail #3056 + Star Ruby #10032 + Watchman's Spectacles #14777 + Nectar of Isolation #14778 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Shezlie_Furscale.lua#L17) succeeded, supplies, getting, payment, rebuild · request • QuestReward Scaled Mystic Breastplate #4989 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Banded Gauntlets #3062 + Ruby #10035 + Venomous Parchment #14773 + Warlord Drawing Pen #14774 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Shezlie_Furscale.lua#L20) succeeded, supplies, getting, payment, rebuild · request • QuestReward Scaled Mystic Gauntlets #4985 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Banded Leggings #3063 + Fire Emerald #10033 + Sarnak Recruitment Letter #14775 + Exiled Iksar Head #14776 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Shezlie_Furscale.lua#L23) succeeded, supplies, getting, payment, rebuild · request • QuestReward Scaled Mystic Greaves #4987 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Banded Helm #3053 + Sapphire #10034 + Bargynn's Digger #14771 + Sythrax Building Plans #14772 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Shezlie_Furscale.lua#L26) succeeded, supplies, getting, payment, rebuild · request • QuestReward Scaled Mystic Helm #4990 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00379

**Sirtha Scarscale** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua)

NPC candidates 106010

**Inputs** · Hail / Rile / armor / helm / boots / gauntlets / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L5) \[Rile's\] · Sirtha, Sarth, Rile's, approaches, broodling, hatchling, children, intently · question |
| event\_say · 6 | e.message:findi("Rile") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L7) \[armor\] · Crusaders, Greenmist, Fail, crusader, provided, simple, smiths, worthy · standing |
| event\_say · 8 | e.message:findi("armor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L9) \[helms / gauntlets / boots / vambraces\] · breastplate, broodmate, gauntlets, vambraces, bracers |
| event\_say · 10 | e.message:findi("helm") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L11) Iksar, Order, Knights, attacking, berserker, bidding, mockery, nothing · request |
| event\_say · 12 | e.message:findi("boots") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L13) Cactus, Begone, skeletal, emerald, working, banded, lethal · directions, standing, question |
| event\_say · 14 | e.message:findi("gauntlets") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L15) conducting, properties, befitting, currently, gauntlets |
| event\_say · 16 | e.message:findi("vambraces") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L17) Golra, creatures, sapphires, vambraces, ferocity, indicate · request |
| event\_trade · 24 | Sarnak Berserker Head #14822 + Sarnak Knight's Sword #14826 + Banded Helm #3053 + Ruby #10035 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L25) Cazic's, glorious, agreed, curses, done, flow · gratitude • QuestReward Dreadscale Helm #4968 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Cactus Quills #14828 + Skeletal Feet #14823 + Banded Boots #3064 + Fire Emerald #10033 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L30) Cazic's, glorious, agreed, curses, done, flow · gratitude • QuestReward Dreadscale Boots #4974 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Skeletal Hand #14825 + Banded Gauntlets #3062 + Star Ruby #10032 + Star Ruby #10032 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L35) Cazic's, glorious, agreed, curses, done, flow · gratitude • QuestReward Dreadscale Gauntlets #4972 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Golra Skin #14830 + Banded Sleeves #3060 + Sapphire #10034 + Sapphire #10034 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Sirtha_Scarscale.lua#L40) Cazic's, glorious, agreed, curses, done, flow · gratitude • QuestReward Dreadscale Vambraces #4970 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00380

**Smithy Bashdyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Bashdyn.lua)

NPC candidates 106040

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Bashdyn.lua#L3) Shields, rebirth, talents, finest, friend, among · directions |

## T00381

**Smithy Krikt** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Krikt.lua)

NPC candidates 106112

**Inputs** · Hail / wares / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Krikt.lua#L3) Legion, Cabilis, crafting, smithing, warriors, weapons, assist · question |
| event\_say · 4 | e.message:findi("wares") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Krikt.lua#L5) Simply, Weapons, necessary, pole-arms, smithing, pommels, require |
| event\_say · 6 | e.message:findi("assist") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Krikt.lua#L7) \[skyiron weapons / imbued weapons\] · Basic, Shan, Toks, Fer, Esh, Sheer, Blades, Blade, Mold, Hilt, Pommel, Folded, Sheet, Metal · conflict |

## T00382

**Smithy Qag** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Qag.lua)

NPC candidates 106041

**Inputs** · Hail / new project / interested / infused scale / infused sheet / temper / limited success / second ingredient

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Qag.lua#L3) \[new project\] · Smithy, Qag, exceptionally, business, suitable, covered, project · greeting, standing, question · variable |
| event\_say · 4 | e.message:findi("new project") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Qag.lua#L5) \[interested\] · Skyiron, flexibility, interested, remarkable, material, strength · question |
| event\_say · 6 | e.message:findi("interested") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Qag.lua#L7) \[infused scales / infused sheets\] · Excellent, Smithy, Qag, Skyiron, appropriate, sectional, chuckles, blessed, forging |
| event\_say · 8 | e.message:findi("infused scale") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Qag.lua#L9) lightweight, incredibly, celestial, potter's, essence |
| event\_say · 10 | e.message:findi("infused sheet") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Qag.lua#L11) \[temper\] · Cabilis, Forge, You'll, mysterious, product, skyiron, folded, hammer |
| event\_say · 12 | e.message:findi("temper") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Qag.lua#L13) \[limited success\] · Quite, Smithy, Qag, evaluating, presented, suggested, contents, identify |
| event\_say · 14 | e.message:findi("limited success") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Qag.lua#L15) \[second ingredient\] · ingredient, quantities, ascertain, celestial, precisely |
| event\_say · 16 | e.message:findi("second ingredient") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Qag.lua#L17) Guesses, gemstone, glimmers, stranger, appears, attempt · directions |

## T00383

**Smithy Vyx** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Vyx.lua)

NPC candidates 106038

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Vyx.lua#L3) devastating, piercing, created, pierce, weapon |

## T00384

**Smithy Xzatik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Xzatik.lua)

NPC candidates 106111

**Inputs** · Hail / cabilis scale mail / imbued mail / skyiron targ shields / work skyiron

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Xzatik.lua#L3) \[work Skyiron / Skyiron Targ Shields / Cabilis Scale Mail\] · Skyiron, Ores, Feel, Legion, Targ, Shields, Cabilis, Scale, Mail, techniques, teaching, charged, examine, members · greeting · variable |
| event\_say · 4 | e.message:findi("cabilis scale mail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Xzatik.lua#L5) \[imbued mail\] · Cabilis, Scale, Mail, Legion, Forge, East, Mold, Flask, Blood, Water, Coifs, Masks, Gorgets, Mantles · directions, conflict |
| event\_say · 6 | e.message:findi("imbued mail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Xzatik.lua#L7) Imbued, Cabilis, Scale, Mail, Temper, Blood, Water, Speak, exceptions, available, obtaining, powerful, standard · conflict |
| event\_say · 8 | e.message:findi("skyiron targ shields") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Xzatik.lua#L9) Skyiron, Targ, Shields, Legion, Cabilis, Forge, Shield, Mold, Folded, Sheet, Forging, Hammer, Scale, Temper |
| event\_say · 10 | e.message:findi("work skyiron") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Xzatik.lua#L11) Skyiron, Cabilis, Forge, East, Blood, Water, Folded, Sheets, Forging, Hammers, Smithy, Scales, Scale, Mail · directions, conflict |

## T00385

**Smithy Ygen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Ygen.lua)

NPC candidates 106042

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Smithy_Ygen.lua#L3) Kunark, purchase, survive, finest, forged, metals · directions |

## T00386

**Soulbinder Shakar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Soulbinder_Shakar.lua)

NPC candidates 106117

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Soulbinder_Shakar.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Soulbinder_Shakar.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00387

**Squire Gristle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Squire_Gristle.lua)

NPC candidates 106082

**Inputs** · hail / yes / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Squire_Gristle.lua#L5) Broodling, displayed, display, reflect, always, brings · gratitude, greeting, question |
| event\_say · 6 | e.message:findi("yes") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Squire_Gristle.lua#L7) Continue, Greenmist, Cazic, Thule, Victory, cazic-thule, beneath, enemies, blades, fall |
| event\_say · 8 | e.message:findi("no") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Squire_Gristle.lua#L9) Toilmaster, Read, incompetence, immediately, impossible, broodling, overcome · request, directions • SummonCursorItem A Ragged Book #18271 |
| event\_trade · 16 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Squire_Gristle.lua#L17) Lucky, Praise, Cazic, Thule, cazic-thule, thinking, chance, earned, return · request, gratitude • Faction Cabilis Residents #440 100 • Faction Legion of Cabilis #441 25 • QuestReward Pawn's Khukri #5120 · XP 0 · coin 1c 1s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00388

**The Toilmaster** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/The_Toilmaster.lua)

NPC candidates 106066

**Inputs** · hail / hammer / bag / pebbles / who.\* king

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/The_Toilmaster.lua#L5) granite, bother, slaves, unless, chain · standing |
| event\_say · 6 | e.message:findi("hammer") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/The_Toilmaster.lua#L7) Don't, Let's, impression, massive, rubbish, hammer, handle • SummonCursorItem Hammer of Exoneration #24767 |
| event\_say · 9 | e.message:findi("bag") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/The_Toilmaster.lua#L10) distance, shoulder, looking, returns, dusty • SummonCursorItem Penance Bag #17091 |
| event\_say · 12 | e.message:findi("pebbles") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/The_Toilmaster.lua#L13) Looking, Swifttail, shackles, caste's, froglok, granite, nothing · request, question |
| event\_say · 14 | e.message:findi("who.\* king") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/The_Toilmaster.lua#L15) Sss, Emperor, Vekin, Iksar, Empire, Old, Sebilis, Trakanon, reclaim, restore, mighty, glory, head · hunt, greeting |
| event\_trade · 21 | Busted Froglok Slave Shackles #12660 + Busted Froglok Slave Shackles #12660 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/The_Toilmaster.lua#L22) escaped, froglok, granite, pebbles, slaves • Faction Legion of Cabilis #441 3 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Pile of Granite Pebbles #12689 · XP 350 · coin math.random(0,5)c math.random(0,3)s 0g 0p |
| event\_trade · 30 | A Ragged Book #18271 | [L31 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/The_Toilmaster.lua#L31) Broodling, Froglok, Slaves, Brood, Cazic, Thule, Read, cazic-thule, destroying, questions, situation, crushing · request • QuestReward Rites of Exoneration #18272 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00389

**Trooper Azalin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Azalin.lua)

NPC candidates 106067

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Azalin.lua#L3) Cabilis, Kloks, adventuring, provisions, center · directions |

## T00390

**Trooper Begzei** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Begzei.lua)

NPC candidates 106068

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Begzei.lua#L3) Cabilis, New, Sebilis, Someday, Emperor, Vekin, Until, capital, resides, dragon, retake, within |

## T00391

**Trooper Byzin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Byzin.lua)

NPC candidates 106075

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Byzin.lua#L3) conversation, duties, leave · standing |

## T00392

**Trooper Feglesh** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Feglesh.lua)

NPC candidates 106070

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Feglesh.lua#L3) Cabilis, sweets, chefs, fancy, offer, seek · directions |

## T00393

**Trooper Fryp** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Fryp.lua)

NPC candidates 106062

**Inputs** · hail / sign

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Fryp.lua#L3) Unfortunately, barracudas, catfish, citizen, fishing, lately · greeting, question |
| event\_say · 4 | e.message:findi("sign") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Fryp.lua#L5) Alas, Long, Heh, Can't, Hand, afternoons, authority, evenings, mornings, learned · request |
| event\_trade · 11 | Legion Order #18241 + A Quill #13051 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Fryp.lua#L12) writing, fancy, hands, least, order • QuestReward Legion Order #18242 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00394

**Trooper Googin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Googin.lua)

NPC candidates 106076

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Googin.lua#L3) threatening, gnashes, gives, teeth |

## T00395

**Trooper Ishlin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Ishlin.lua)

NPC candidates 106073

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Ishlin.lua#L3) Kloks, Haggle, Baron's, Cabilis, merchandise, available, finest, heavy, house · trade |

## T00396

**Trooper Keplar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Keplar.lua)

NPC candidates 106074

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Keplar.lua#L3) Trooper, Keplar, Fortress, Talishan, summoned, rebirth, within, grand · question |

## T00397

**Trooper Nagraz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Nagraz.lua)

NPC candidates 106063

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Nagraz.lua#L3) Cabilis, Capital, Iksar, Empire, wretched, enslave, welcome, entire, wurms · request, greeting |

## T00398

**Trooper Nishnish** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Nishnish.lua)

NPC candidates 106072

**Inputs** · hail / sign the restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Nishnish.lua#L3) barracudas, broodlings, waterways, swimming, citizen · greeting |
| event\_say · 4 | e.message:findi("sign the restraining order") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Nishnish.lua#L5) Nay, Hand, barracuda, messenger, complete, gathers, legion · request, question |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Nishnish.lua#L11) barracuda, signature, legion, order, teeth |
| event\_trade · 13 | Legion Order #18244 + Barracuda Tooth #12465 + Barracuda Tooth #12465 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Nishnish.lua#L14) barracuda, attaches, becoming, necklace, slipping · request • Faction Legion of Cabilis #441 2 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Legion Order #18245 · XP 800 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00399

**Trooper Rofylin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Rofylin.lua)

NPC candidates 106071

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Rofylin.lua#L3) Emerald, Jungle, Torsis, Army, expeditionary, searched, succeed, armory, number · directions |

## T00400

**Trooper Shestar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Shestar.lua)

NPC candidates 106069

**Inputs** · Hail / shestar scaled coif?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Shestar.lua#L5) \[Shestar scaled coif\] · Shestar, Alas, blacksmith, smithing, rebirth, warrior, father |
| event\_say · 6 | e.message:findi("shestar scaled coif?") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Shestar.lua#L7) Shestar, Scaled, Coif, fashion, require, create, father, scales · request, trade |
| event\_trade · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Shestar.lua#L12) scales, asked, loose, three, five · trade |
| event\_trade · 14 | Loose Scale #12466 + Loose Scale #12466 + Loose Scale #12466 + gold 5 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Trooper_Shestar.lua#L15) Scaled, Wolf, Scales, Unfinished, Coif, additional, blacksmith, complete, finished, possibly · directions • QuestReward Shestar's Unfinished Coif #12468 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00401

**War Baron Eator** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua)

NPC candidates 106080

**Inputs** · Hail / memory / trooper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L3) Troopers, War, Baron, Cabilis, intruder, recruits, chamber, ordered, thought · standing, conflict |
| event\_say · 4>5 | e.message:findi("memory") → player:GetFactionValue(NPC) \>= 100 | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L6) Phlegm, Memory, Sebilis, Kept, Taken, Forsaken, excellent, footman's, chambers, croakin', dribbles · request, directions |
| event\_say · 4>7 | e.message:findi("memory") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L8) Iksar, anything, resident |
| event\_say · 4>9 | e.message:findi("memory") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L10) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 12>13 | e.message:findi("trooper") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L14) \[trooper reporting for duty\] · Word, Report, Warlord, recommendations, legionnaire, garrisons, reporting, spreading · question |
| event\_say · 12>15 | e.message:findi("trooper") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L16) Iksar, anything, resident |
| event\_say · 12>17 | e.message:findi("trooper") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L18) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L25) recommendation, letters, trooper, await, three |
| event\_trade · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L26) footman's, complete, quickly, bright, memory · gratitude |
| event\_trade · 28 | Dark Grey Tome #18464 + Sarnak Hide #22919 | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L29) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 2 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Light Black Tome #18463 + Chokadai Scale #22918 | [L34 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L34) Cazic, Thule, dedication, smiles, hands, small • Faction Swift Tails #444 2 • Faction Legion of Cabilis #441 1 • QuestReward Mark of Clarity #7881 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= 100 and An Emerald #12899 + A Sapphire #12898 + A Ruby #12896 + Footman's Pike #5132 | [L39 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L39) \[brave trooper of the empire\] · returned, footman, soldier, trooper, become · request · variable • Faction Cabilis Residents #440 20 • Faction Legion of Cabilis #441 5 • Faction Scaled Mystics #445 5 • Faction Swift Tails #444 5 • Faction Crusaders of Greenmist #442 5 • QuestReward Soldier Head Plans #12476 · XP 800 · coin 0c 0s 0g 0p |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 100 and Legionnaire Recommendation #18073 + Legionnaire Recommendation #18072 + Legionnaire Recommendation #18074 + Trooper's Pike #5134 | [L47 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Baron_Eator.lua#L47) \[true warrior of the legion\] · Legionnaire, another, polearm, warrior, legion, weapon · standing · variable • Faction Cabilis Residents #440 2 • Faction Legion of Cabilis #441 2 • Faction Scaled Mystics #445 2 • Faction Swift Tails #444 2 • Faction Crusaders of Greenmist #442 2 • QuestReward Legionnaire Crown Plans #12478 · XP 4000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00402

**War Historian Kobl** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Historian_Kobl.lua)

NPC candidates 106037

**Inputs** · Hail / materials / ink / parchment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Historian_Kobl.lua#L3) \[unique writing materials\] · importance, knowledge, materials, warriors, seeking · question |
| event\_say · 4 | e.message:findi("materials") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Historian_Kobl.lua#L5) \[blood ink / illweed parchment\] · Always, Cabilis, important, parchment, talented, illweed, assist · conflict, question |
| event\_say · 6 | e.message:findi("ink") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Historian_Kobl.lua#L7) Tower, Death, disintegrate, carnivorous, ingredients, mosquitoes, creatures · request, directions, conflict |
| event\_say · 8 | e.message:findi("parchment") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/War_Historian_Kobl.lua#L9) Lake, Ill, Omen, parchment, fishing, illweed, perform, obtain · request, directions |

## T00403

**Weaponsmith Grugl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Weaponsmith_Grugl.lua)

NPC candidates 106039

**Inputs** · hail / footmans pike / soldier pike / trooper pike / legionnaire mancatcher / champions mancatcher

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Weaponsmith_Grugl.lua#L3) Nah, equipment, practice, bashing, forging, testing · question |
| event\_say · 4 | e.message:findi("footmans pike") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Weaponsmith_Grugl.lua#L5) petrified, requires, footman, forging, geozite |
| event\_say · 6 | e.message:findi("soldier pike") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Weaponsmith_Grugl.lua#L7) frontier, requires, forging, geozite, mention · trade |
| event\_say · 8 | e.message:findi("trooper pike") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Weaponsmith_Grugl.lua#L9) meteorite, requires, forging, geozite, radiant |
| event\_say · 10 | e.message:findi("legionnaire mancatcher") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Weaponsmith_Grugl.lua#L11) legionnaire, blacksmith, mancatcher, geozite, peridot |
| event\_say · 12 | e.message:findi("champions mancatcher") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Weaponsmith_Grugl.lua#L13) Champion, blacksmith, mancatcher, geozite, forged, hammer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00404

**Zazlan Furscale** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Zazlan_Furscale.lua)

NPC candidates 106013

**Inputs** · hail / oxyn sent me / collect more rare supplies / payment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Zazlan_Furscale.lua#L3) Leave, critters, yourself, mumbles, looks, down · standing |
| event\_say · 4 | e.message:findi("oxyn sent me") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Zazlan_Furscale.lua#L5) \[rare supplies to be collected / payment\] · Exsssscellent, Ours, Vorszaaku, broodlings, collected, completed, supplies, arrived · request |
| event\_say · 6 | e.message:findi("collect more rare supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Zazlan_Furscale.lua#L7) redistribute, broodlings, production, adhesive, builders · request |
| event\_say · 8 | e.message:findi("payment") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Zazlan_Furscale.lua#L9) Hierophants, Temple, Terror, distribute, rebuilding, complete, benefit, payment |
| event\_trade · 16 | Banded Boots #3064 + Fire Emerald #10033 + Spirit Caller Beads #14767 + Rhino Hoof #14768 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Zazlan_Furscale.lua#L17) succeeded, supplies, getting, payment, rebuild · request • QuestReward Scaled Mystic Boots #4984 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Banded Bracer #3061 + Ruby #10035 + Coercion Implant #14769 + Gooey Adhesive #14770 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Zazlan_Furscale.lua#L20) succeeded, supplies, getting, payment, rebuild · request • QuestReward Scaled Mystic Bracers #4988 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Banded Cloak #3058 + Star Ruby #10032 + Forest Giant Hammer #14765 + Worn Charbone #14766 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Zazlan_Furscale.lua#L23) succeeded, supplies, getting, payment, rebuild · request • QuestReward Scaled Mystic Cloak #4991 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Banded Sleeves #3060 + Sapphire #10034 + Frenzied Gnawer Tail #14763 + Froglok Treated Planks #14764 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Zazlan_Furscale.lua#L26) succeeded, supplies, getting, payment, rebuild · request • QuestReward Scaled Mystic Vambraces #4986 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

