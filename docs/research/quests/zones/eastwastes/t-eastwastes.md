# Eastern Wastes · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a coldain lookout](#t00670) · [a Ry-Gorr messenger](#t00686) · [an ogre mercenary](#t00687) · [Boridain Glacierbane](#t00665) · [Boridain Glacierbane](#t00671) · [Captain Berradin](#t00666) · [Captain Berradin](#t00672) · [Corbin Blackwell](#t00673) · [Dobbin Crossaxe](#t00667) · [Fjloaren Icebane](#t00674) · [Garadain Glacierbane](#t00664) · [Garadain Glacierbane](#t00675) · [Garath the Trader](#t00676) · [Gloradin Coldheart](#t00677) · [Korrigain](#t00678) · [Kromrif Death Squad](#t00679) · [Kromrif Guard](#t00680) · [Peffin Ambersnow](#t00668) · [Peffin Ambersnow](#t00681) · [ringeight](#t00688) · [ringfive](#t00689) · [ringfour](#t00690) · [ringseven](#t00691) · [ringsix](#t00692) · [rodrick](#t00693) · [script init](#t00694) · [Tain Hammerfrost](#t00682) · [Tanik Greskil](#t00683) · [Warden Bruke](#t00684) · [You have](#t00685) · [You stumble](#t00669)

## T00670

**a coldain lookout** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/116177.lua)

NPC candidates 116177

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Ry'Gorr Invasion Plans #30136 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/116177.lua#L5) Aahhh, You're, They're, Death, Scarbrow, arms, late · conflict • Faction Coldain #406 5 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -2 • unique\_spawn Scarbrow\_Ga\`Hruk · 116020, 0, 0, -110, -2715, 152, 200 • spawn2 a\_Ry\`Gorr\_Oracle · 116021, 0, 0, -93, -2696, 149, 200 • spawn2 a\_Ry\`Gorr\_Oracle · 116021, 0, 0, -91, -2731, 150, 200 • spawn2 a\_Ry\`Gorr\_invader · 116022, 0, 0, -115, -2687, 150, 200 • spawn2 a\_Ry\`Gorr\_invader · 116022, 0, 0, -91, -2727, 150, 200 • spawn2 a\_Ry\`Gorr\_invader · 116022, 0, 0, -97, -2716, 150, 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00686

**a Ry-Gorr messenger** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/a_Ry-Gorr_messenger.lua)

NPC candidates 116211

See the source for control flow or shared behavior.

## T00687

**an ogre mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/an_ogre_mercenary.lua)

NPC candidates 116080

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/an_ogre_mercenary.lua#L3) Spit, better · question · variable |
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/an_ogre_mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Kromzek #448 3 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s math.random(10)g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00665

**Boridain Glacierbane** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua)

NPC candidates 116191

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Rabid Kodiak Skin #30266 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua#L7) Coldain, greatest, finally, history, killing, revered • QuestReward Broken Axe #30267 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 14 | e.wp == 1 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua#L15) Hmmm, They're, hunting, thought, easier, prints, fresh |
| event\_waypoint\_arrive · 16 | e.wp == 2 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua#L17) Hmm, Let's, tundra, wasn't, beast, rabid · question |
| event\_waypoint\_arrive · 18 | e.wp == 3 | SetAppearance 1 |
| event\_waypoint\_arrive · 20 | e.wp == 4 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua#L21) Back, Stay, better, yonder, hear, hunt · hunt |
| event\_waypoint\_arrive · 22 | e.wp == 5 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua#L23) beast, vile, wait · directions, question |
| event\_waypoint\_arrive · 24 | e.wp == 6 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua#L26) Time, tracking, lookout, little, mighty, sleepy • SetAppearance 1 |
| event\_waypoint\_arrive · 27 | e.wp == 7 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua#L28) Back, refreshing, beast, smell, work |
| event\_waypoint\_arrive · 29 | e.wp == 8 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua#L30) thought, sign |
| event\_waypoint\_arrive · 31 | e.wp == 9 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Boridain_Glacierbane.lua#L32) kidding, become, hunter, miner, i'll · request • SetAppearance 1 • unique\_spawn Rabid\_Tundra\_Kodiak · 116017, 14, 0, 1510, -2532, 307, 0 |

## T00671

**Boridain Glacierbane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Boridain_Glacierbane.lua)

NPC candidates 116191

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Boridain_Glacierbane.lua#L5) Boridain, Coldain, Glad, stranger, hunter, master, meet · greeting |
| event\_trade · 12 | Dull Bladed Axe #30265 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Boridain_Glacierbane.lua#L13) Say, Thurgadin, kodiak, return, tundra, beast, looks · request, hunt • unique\_spawn #Boridain\_Glacierbane · 116016, 13, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00666

**Captain Berradin** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Captain_Berradin.lua)

NPC candidates 116098

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "playdead", 1000 |
| event\_combat · 6 | e.joined | stop\_timer "depop" |
| event\_combat · 8 | otherwise | set\_timer "depop", 50000 • SetAppearance 3 |
| event\_timer · 15 | e.timer == "playdead" | SetAppearance 3 • stop\_timer "playdead" • set\_timer "depop", 50000 |
| event\_timer · 19 | e.timer == "depop" | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Captain_Berradin.lua#L20) Uhhhh, Carry, Don't, poisoned, i've, vain, work · conflict • depop |
| event\_timer · 19>21 | e.timer == "depop" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116100) | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Captain_Berradin.lua#L22) Heh, anyway, liked |

## T00672

**Captain Berradin** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Captain_Berradin.lua)

NPC candidates 116098

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Tainted Avalanche Ale #1459 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Captain_Berradin.lua#L5) Avalanche, Ale, Haven't, Brell, Glug, bottle, kiddin, bless, gotta, stuff · question · variable • set\_timer "doanim", 53000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 12 | e.timer == "doanim" | DoAnim 15 • stop\_timer "doanim" • set\_timer "depop", 5000 |
| event\_timer · 16 | e.timer == "depop" | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Captain_Berradin.lua#L17) Uhhh, Someone, feeling, cleric, call • unique\_spawn #Captain\_Berradin · 116037, 0, 0, 2365, -61, 150, 119 • stop\_timer "depop" • depop\_with\_timer |

## T00673

**Corbin Blackwell** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Corbin_Blackwell.lua)

NPC candidates 116119

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Corbin_Blackwell.lua#L3) Hurry, There's, friend, rescue, proof, sent, show · request |
| event\_trade · 10 | Shackle key #1046 + Mithril Coldain Insignia Ring #30162 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Corbin_Blackwell.lua#L11) Brell, dwarfskin, stranger, weakened, thought, endure · gratitude • QuestReward Mithril Coldain Insignia Ring #30162 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn #Corbin\_Blackwell · 116034, 17, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_trade · 10>14 | Shackle key #1046 + Mithril Coldain Insignia Ring #30162 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116035) | depop 116035 • unique\_spawn Dobbin\_Crossaxe · 116036, 0, 0, -3188, -574, 158, 62 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00667

**Dobbin Crossaxe** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Dobbin_Crossaxe.lua)

NPC candidates 116118

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Mithril Coldain Insignia Ring #30162 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Dobbin_Crossaxe.lua#L5) Dain, Corbin, Garadain, mentioned, achieve, victory, deeds, enemy · request, gratitude · variable • Faction Coldain #406 15 • Faction Dain Frostreaver IV #405 3 • Faction Kromzek #448 -1 • Faction Kromrif #419 -7 • QuestReward Note from Corbin #1047 · XP 5000 · coin 0c 0s 0g 0p • unique\_spawn Dobbin\_Crossaxe · 116036, 0, 0, -3188, -574, 158, 62 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00674

**Fjloaren Icebane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Fjloaren_Icebane.lua)

NPC candidates 116069

**Inputs** · hail / supplies / coldain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Fjloaren_Icebane.lua#L8) speak, kind · question · variable |
| event\_say · 6>9 | e.message:findi("hail") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Fjloaren_Icebane.lua#L10) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 12>13 | e.message:findi("supplies") → player:GetFactionValue(NPC) \>= -100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Fjloaren_Icebane.lua#L14) supplies, waiting, fool, keep · request, conflict |
| event\_say · 12>15 | e.message:findi("supplies") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Fjloaren_Icebane.lua#L16) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 18>19 | e.message:findi("coldain") → player:GetFactionValue(NPC) \>= -100 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Fjloaren_Icebane.lua#L20) Coldain, unbearable, outposts, created, several, beasts · hunt |
| event\_say · 18>21 | e.message:findi("coldain") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Fjloaren_Icebane.lua#L22) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= -100 and Giant Sack of Supplies #25266 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Fjloaren_Icebane.lua#L31) Coldain, Svekk, bringing, supplies, animals, treated, brazen · request, hunt, gratitude · variable • Faction Kromrif #419 5 • Faction Kromzek #448 1 • Faction Coldain #406 -2 • Faction Claws of Veeshan #430 -1 • QuestReward Velium Torque #25278 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00664

**Garadain Glacierbane** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23%23Garadain_Glacierbane.lua)

NPC candidates 116084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Chief Ry\`Gorr's Head #1092 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23%23Garadain_Glacierbane.lua#L5) Dain, Coldain, Seneschal, Farewell, couldn't, defeated, pleasure, knowing, ry'gorr · request, standing · variable • Faction Coldain #406 35 • Faction Dain Frostreaver IV #405 8 • Faction Kromzek #448 -3 • Faction Kromrif #419 -17 • QuestReward Velium Coldain Insignia Ring #30164 · XP 8000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00675

**Garadain Glacierbane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua)

NPC candidates 116084

**Inputs** · hail / friend / tired / blanket / nephew / beast / assistance / hunting / slow / knife / smithing hammer / tain / plans / orders / favor / mission / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L6) \[friend\] · Hrmff, Either, Coldain, selfrighteous, heathens, friend, giant, wurms · question |
| event\_say · 7 | e.message:findi("friend") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L8) \[tired\] · Coldain, Anyway, haven't, remains, friend, sayin', argue · question |
| event\_say · 9 | e.message:findi("tired") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L10) \[blanket\] · Exhausted, Ever, blizzard, blanket, haven't, huntin', rustle · directions, standing, question |
| event\_say · 11 | e.message:findi("blanket") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L12) Say, Sew, couldn't, blanket, blended, panther, wrapped |
| event\_say · 16 | e.message:findi("nephew") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L17) \[beast\] · Boridain, Thurgadin, Every, bothersome, hysterical, thinking, running, hunter · hunt, directions, standing |
| event\_say · 18 | e.message:findi("beast") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L19) \[assistance\] · Boridain, assistance, outsider, solution, stumbled, critter |
| event\_say · 20 | e.message:findi("assistance") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L21) eagerness, unnoticed, stranger, hurting, liking · request, directions • SummonCursorItem Dull Bladed Axe #30265 |
| event\_say · 26 | e.message:findi("hunting") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L27) \[slow\] · Coldain, Things, frustratingly, proficient, recorded, history, hunters |
| event\_say · 28 | e.message:findi("slow") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L29) \[knife\] · considerably, proficient, giantmen, skinning, hunting |
| event\_say · 30 | e.message:findi("knife") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L31) Hunt, Combine, flawless, insignia, skinning, silver, walrus · request, hunt, trade |
| event\_say · 35 | e.message:findi("smithing hammer") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L36) \[Tain\] · Tain, Hammerfrost · request, directions • SummonCursorItem Note to Tain #30139 |
| event\_say · 38 | e.message:findi("tain") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L39) Tain, Kromriff, particular, settle, score, short, left |
| event\_say · 43 | e.message:findi("plans") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L44) \[orders\] · Gorr, Scarbrow, Without, encampment, intercept, captain, friends, ga'hruk · conflict |
| event\_say · 45 | e.message:findi("orders") | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L46) Gorr, Scarbrow, messenger, insignia, platinum, thwarted, carries · request, directions, trade, conflict |
| event\_say · 50 | e.message:findi("favor") | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L51) Coldain, Kromrif, responsible, gathered, unsolved, mystery, seasons · request |
| event\_say · 55 | e.message:findi("mission") | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L56) Coldain, Rygorr, Corbin, Blackwell, information, imperative, brainless, gathering, important · request, directions |
| event\_say · 60 | e.message:findi("ready") | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L61) Adamantite, Gloradin, Chief, battleground, marching, underway, follow, orders · request · variable |
| event\_trade · 72 | Coldain Hunting Blanket #30135 | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L73) \[nephew\] · Coldain, disappeared, continue, tomorrow, trinket, nephew · request • Faction Coldain #406 5 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -2 • QuestReward Copper Coldain Insignia Ring #30131 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 83 | Copper Coldain Insignia Ring #30131 + Broken Axe #30267 | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L84) \[hunting\] · adventure, business, couldn't, quenched, handled · gratitude • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 2 • Faction Kromzek #448 -1 • Faction Kromrif #419 -5 • QuestReward Silver Coldain Insignia Ring #30133 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 94 | Silver Coldain Insignia Ring #30133 + Coldain Hunting Knife #30137 | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L95) \[smithing hammer\] · Hrmm, Coldain, Barely, Fetch, Thurgadin, associates, functional, smithing, needing, hammer · request • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 5 • Faction Kromzek #448 -2 • Faction Kromrif #419 -10 • QuestReward Gold Coldain Insignia Ring #30132 · XP 3000 · coin 0c 0s 0g 0p |
| event\_trade · 105 | Coldain Smithing Hammer #30140 + Gold Coldain Insignia Ring #30132 | [L106 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L106) \[plans\] · discovered, return, plans, spies, hunt · request, hunt • Faction Coldain #406 25 • Faction Dain Frostreaver IV #405 6 • Faction Kromzek #448 -2 • Faction Kromrif #419 -12 • QuestReward Platinum Coldain Insignia Ring #30134 · XP 4000 · coin 0c 0s 0g 0p |
| event\_trade · 116 | Head of Scarbrow #30141 + Platinum Coldain Insignia Ring #30134 | [L117 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L117) \[favor\] · Without, assistance, loyalty, special, proven, throne · gratitude • Faction Coldain #406 25 • Faction Dain Frostreaver IV #405 6 • Faction Kromzek #448 -2 • Faction Kromrif #419 -12 • QuestReward Obsidian Coldain Insignia Ring #30268 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 127 | Rodrick's Head #1045 + Note from Kromrif #18084 + Obsidian Coldain Insignia Ring #30268 | [L128 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L128) \[mission\] · delicate, families, invasion, closure, mission · gratitude, trade • Faction Coldain #406 25 • Faction Dain Frostreaver IV #405 6 • Faction Kromzek #448 -2 • Faction Kromrif #419 -12 • QuestReward Mithril Coldain Insignia Ring #30162 · XP 6000 · coin 0c 0s 0g 0p |
| event\_trade · 138 | Note from Corbin #1047 | [L139 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L139) \[ready\] · Prepare, transgressions, glorious, yourself, against, helpful · gratitude, trade · variable • Faction Coldain #406 25 • Faction Dain Frostreaver IV #405 6 • Faction Kromzek #448 -2 • Faction Kromrif #419 -12 • QuestReward Adamantium Coldain Insignia Ring #30163 · XP 7000 · coin 0c 0s 0g 0p |
| event\_trade · 149 | Adamantium Coldain Insignia Ring #30163 | [L150 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garadain_Glacierbane.lua#L150) Gloradin, Brell, immediately, return · request • Faction Coldain #406 15 • Faction Dain Frostreaver IV #405 3 • Faction Kromzek #448 -1 • Faction Kromrif #419 -7 • QuestReward Marching Orders #1093 · XP 3500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00676

**Garath the Trader** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garath_the_Trader.lua)

NPC candidates 116136

**Inputs** · hail / weapon / monk / knight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garath_the_Trader.lua#L3) \[weapons to trade\] · Traveller, Name's, Garath, encountered, merchanting, exploring, wonderous, ventured · greeting |
| event\_say · 4 | e.message:findi("weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garath_the_Trader.lua#L5) \[Monk / Knight\] · Interested, Humm, Anyhow, Sadly, Monk, Knight, warhammer, finding, getting, unlucky, warrior · question |
| event\_say · 6 | e.message:findi("monk") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garath_the_Trader.lua#L7) Maybe, Tomb, Heck, priceless, warhammer, straight, getting, weather · request, question |
| event\_say · 8 | e.message:findi("knight") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garath_the_Trader.lua#L9) Knight, Yeah, Clearly, That's, distinction, priceless, knight's, knightly, warsword · directions, question |
| event\_trade · 17 | Priceless Velium Battlehammer #27301 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garath_the_Trader.lua#L18) Guess, Safe, worthwhile, excellent, getting, standin, friend · directions • QuestReward Priceless Velium Fist Wraps #5833 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 21 | Primal Velium Battlehammer #27321 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garath_the_Trader.lua#L22) Guess, Safe, worthwhile, excellent, getting, standin, friend · directions • QuestReward Primal Velium Fist Wraps #27320 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Priceless Velium Warsword #27300 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garath_the_Trader.lua#L26) Guess, Safe, worthwhile, excellent, getting, standin, friend · directions • QuestReward Priceless Velium Knight's Sword #5834 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Primal Velium Warsword #27328 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Garath_the_Trader.lua#L30) Guess, Safe, worthwhile, excellent, getting, standin, friend · directions • QuestReward Primal Velium Knight's Sword #5835 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00677

**Gloradin Coldheart** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Gloradin_Coldheart.lua)

NPC candidates 116169

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Marching Orders #1093 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Gloradin_Coldheart.lua#L5) Dain, Garadain, Brell, battlefield, underway, returns, victory, battle · request, gratitude • depop\_with\_timer 116084 • depop\_with\_timer 116196 • depop\_with\_timer 116063 • depop\_all 116007 • depop\_all 116013 • depop\_all 116197 • depop\_all 116015 • depop\_all 116571 • unique\_spawn #Garadain\_Glacierbane · 116064, 22, 0, -390, -2713, 181.5, 19 • unique\_spawn #Gloradin\_Coldheart · 116058, 21, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00678

**Korrigain** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Korrigain.lua)

NPC candidates 116024

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Korrigain.lua#L5) Coldain, disturb, friend, mighty, plight, dares · question |
| event\_trade · 12 | Obsidian Coldain Insignia Ring #30268 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Korrigain.lua#L13) Thurgadin, Along, Kromrif, Somehow, Gorr, eliminate, comrades, faithful, presence, surprise · conflict • QuestReward Obsidian Coldain Insignia Ring #30268 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00679

**Kromrif Death Squad** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Kromrif_Death_Squad.lua)

NPC candidates 116014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 6 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_death\_complete · - | — | stop\_timer "depop" |

## T00680

**Kromrif Guard** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Kromrif_Guard.lua)

NPC candidates 116031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 280000 |
| event\_timer · - | — | depop |

## T00668

**Peffin Ambersnow** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Peffin_Ambersnow.lua)

NPC candidates 116107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 265000 |
| event\_combat · 6 | e.joined | [L7 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Peffin_Ambersnow.lua#L7) Kromrif, outlander, enjoy, steel, taste, ends · hunt |
| event\_timer · - | — | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23Peffin_Ambersnow.lua#L17) protection, cowards, friends, fled, seem · gratitude |
| event\_timer · - | — | depop\_all 116040 |
| event\_timer · - | — | depop |

## T00681

**Peffin Ambersnow** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Peffin_Ambersnow.lua)

NPC candidates 116107

**Inputs** · hail / murdrick / berradin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Peffin_Ambersnow.lua#L3) Umm, Brelll, Kromrif, torture, bloody, you've, repay, saved · gratitude, greeting, question |
| event\_say · 4 | e.message:findi("murdrick") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Peffin_Ambersnow.lua#L5) Ehh, Mur, stammers, looks · standing, question |
| event\_say · 6 | e.message:findi("berradin") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Peffin_Ambersnow.lua#L7) Hmm, Berradin, Sorry, heard, paler, usual, goes, i've · question |
| event\_trade · 14 | Letter to Peffin #18171 | QuestReward none · XP 5000 · coin 0c 0s 0g 0p • PeffinCampFire PeffinCampFire e • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| PeffinCampFire · - | — | unique\_spawn #Peffin\_Ambersnow · 116038, 0, 0, 3413, -1742, 143, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3411, -1768, 155, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3382, -1754, 155, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3383, -1740, 155, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3382, -1719, 155, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3410, -1710, 155, 194 |
| PeffinCampFire · - | — | spawn2 Kromrif\_Elite · 116182, 0, 0, 3323, -1557, 173, 47 |
| PeffinCampFire · - | — | spawn2 Kromrif\_Elite · 116182, 0, 0, 3370, -1564, 173, 34 |
| PeffinCampFire · - | — | spawn2 Kromrif\_Elite · 116182, 0, 0, 3375, -1616, 173, 23 |

## T00688

**ringeight** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua)

NPC candidates 116064, 116067, 116043, 116042, 116049, 116047, 116046, 116045, 116068, 116056, 116054, 116066, 116057, 116050, 116053, 116051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| GaradainWaypoint · 31 | e.wp == 1 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L32) Follow, situation, describe, closely, essence, friend • ArcherWolvenSpawn ArcherWolvenSpawn e |
| GaradainWaypoint · 34 | e.wp == 3 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L35) Dain's, experienced, unfortunate, disposal, hardened, indicate · conflict • RoyalBrellSpawn RoyalBrellSpawn e • GiantOrcSpawns1 GiantOrcSpawns1 e |
| GaradainWaypoint · 38 | e.wp == 5 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L39) Chief, Rygorr, Dain's, definitely, distracted, importance, throughout, keeping • GiantOrcSpawn2 GiantOrcSpawn2 e |
| GaradainWaypoint · 41 | e.wp == 7 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L42) Kromrif, prepared, thought, attack, tested, troops · conflict |
| GaradainWaypoint · 43 | e.wp == 9 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L44) troops, fall • FirstMove FirstMove e • spawn2 ##Garadain\_Glacierbane · 116067, 23, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| Garadain2Waypoint · 52 | e.wp == 1 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L53) listen • FaceHeading FaceHeading e |
| Garadain2Waypoint · 55 | e.wp == 2 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L56) Recent, Dain, annihilation, declared, decades, menaced, nothing |
| Garadain2Waypoint · 57 | e.wp == 3 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L58) Coldain, Kromrif, presence, tolerate, heathen, longer, deeds |
| Garadain2Waypoint · 59 | e.wp == 4 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L60) Today, Tomorrow, Kromrif, fall, gorr • DoAnimation DoAnimation e |
| Garadain2Waypoint · 62 | e.wp == 5 | [L63 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L63) Fall • SecondMove SecondMove e |
| Garadain2Waypoint · 65 | e.wp == 6 | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L66) Stay, Follow, directly, closely, engaged, initial, charge |
| Garadain2Waypoint · 67 | e.wp == 8 | [L68 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringeight.lua#L68) Glory, Thurgadin, charge • ThirdMove ThirdMove e |
| Garadain2Waypoint · 70 | e.wp == 9 | depop\_all 116042 • SecondArcherSpawn SecondArcherSpawn e |
| GiantOrcSpawns1 · - | — | depop\_with\_timer 116165 |
| GiantOrcSpawns1 · - | — | depop\_with\_timer 116006 |
| GiantOrcSpawns1 · - | — | spawn2 #Firbrand\_the\_Black · 116057, 0, 0, 440, -3630, 147, 0 |
| GiantOrcSpawns1 · - | — | spawn2 #Oracle\_of\_Ry\`Gorr · 116066, 0, 0, 420, -3630, 147, 0 |
| GiantOrcSpawns1 · - | — | spawn2 #Chief\_Ry\`Gorr · 116056, 0, 0, 430, -3640, 147, 0 |
| GiantOrcSpawns1 · - | — | spawn2 Kromrif\_Commander · 116054, 0, 0, 450, -3640, 155, 0 |
| GiantOrcSpawns1 · - | — | spawn2 Kromrif\_Commander · 116054, 0, 0, 410, -3640, 155, 0 |
| GiantOrcSpawns1 · - | — | spawn2 #Kromrif\_Soldier · 116050, 0, 0, 275, -3476, 155, 0 |
| GiantOrcSpawns1 · - | — | spawn2 #Kromrif\_Soldier · 116050, 0, 0, 255, -3476, 155, 0 |
| GiantOrcSpawns1 · - | — | spawn2 #Kromrif\_Soldier · 116050, 0, 0, 275, -3496, 155, 0 |
| GiantOrcSpawn2 · - | — | spawn2 #Kromrif\_Soldier · 116050, 0, 0, 595, -3476, 155, 0 |
| GiantOrcSpawn2 · - | — | spawn2 #Kromrif\_Soldier · 116050, 0, 0, 575, -3496, 155, 0 |
| GiantOrcSpawn2 · - | — | spawn2 #Kromrif\_Soldier · 116050, 0, 0, 595, -3496, 155, 0 |
| GiantOrcSpawn2 · - | — | spawn2 #Kromrif\_Soldier · 116050, 0, 0, 575, -3476, 155, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Oracle · 116053, 0, 0, 515, -3496, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Oracle · 116053, 0, 0, 495, -3496, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Oracle · 116053, 0, 0, 475, -3496, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Oracle · 116053, 0, 0, 455, -3496, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Oracle · 116053, 0, 0, 395, -3496, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Oracle · 116053, 0, 0, 375, -3496, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Oracle · 116053, 0, 0, 355, -3496, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Oracle · 116053, 0, 0, 315, -3496, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Elite · 116051, 0, 0, 315, -3476, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Elite · 116051, 0, 0, 355, -3476, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Elite · 116051, 0, 0, 375, -3476, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Elite · 116051, 0, 0, 395, -3476, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Elite · 116051, 0, 0, 455, -3476, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Elite · 116051, 0, 0, 475, -3476, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Elite · 116051, 0, 0, 495, -3476, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Elite · 116051, 0, 0, 515, -3476, 147, 0 |
| GiantOrcSpawn2 · - | — | spawn2 Ry\`Gorr\_Elite · 116051, 0, 0, 535, -3476, 147, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Archer · 116042, 0, 0, 776, -2953, 188, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Archer · 116042, 0, 0, 876, -2711, 191, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Archer · 116042, 0, 0, 497, -2905, 163, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Archer · 116042, 0, 0, 1305, -2775, 172, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Archer · 116042, 0, 0, 1180, -3069, 226, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Archer · 116042, 0, 0, 875, -2687, 187, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Archer · 116042, 0, 0, 539, -2861, 157, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Archer · 116042, 0, 0, 1287, -2753, 170, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Wolven\_Guard · 116043, 0, 0, 1157, -3009, 222, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Wolven\_Guard · 116043, 0, 0, 793, -2947, 188, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Wolven\_Guard · 116043, 0, 0, 887, -2730, 195, 0 |
| ArcherWolvenSpawn · - | — | spawn2 Royal\_Wolven\_Guard · 116043, 0, 0, 887, -2730, 195, 0 |
| RoyalBrellSpawn · - | — | spawn2 Royal\_Guard\_of\_the\_Dain · 116045, 0, 0, 844, -2727, 190, 0 |
| RoyalBrellSpawn · - | — | spawn2 Royal\_Guard\_of\_the\_Dain · 116045, 0, 0, 762, -2915, 182, 0 |
| RoyalBrellSpawn · - | — | spawn2 Royal\_Guard\_of\_the\_Dain · 116045, 0, 0, 524, -2895, 161, 0 |
| RoyalBrellSpawn · - | — | spawn2 Royal\_Guard\_of\_the\_Dain · 116045, 0, 0, 1287, -2795, 177, 0 |
| RoyalBrellSpawn · - | — | spawn2 Coldain\_Icechipper · 116046, 0, 0, 848, -2699, 187, 0 |
| RoyalBrellSpawn · - | — | spawn2 Coldain\_Icechipper · 116046, 0, 0, 1199, -3089, 227, 0 |
| RoyalBrellSpawn · - | — | spawn2 Coldain\_Icechipper · 116046, 0, 0, 1197, -2974, 223, 0 |
| RoyalBrellSpawn · - | — | spawn2 Coldain\_Icechipper · 116046, 0, 0, 758, -2940, 183, 0 |
| RoyalBrellSpawn · - | — | spawn2 Priest\_of\_Brell · 116047, 0, 0, 520, -2870, 158, 0 |
| RoyalBrellSpawn · - | — | spawn2 Priest\_of\_Brell · 116047, 0, 0, 780, -2927, 186, 0 |
| RoyalBrellSpawn · - | — | spawn2 Priest\_of\_Brell · 116047, 0, 0, 1173, -2986, 222, 0 |
| RoyalBrellSpawn · - | — | spawn2 Priest\_of\_Brell · 116047, 0, 0, 495, -2872, 158, 0 |
| RoyalBrellSpawn · - | — | spawn2 Paladin\_of\_Brell · 116049, 0, 0, 1333, -2783, 172, 0 |
| RoyalBrellSpawn · - | — | spawn2 Paladin\_of\_Brell · 116049, 0, 0, 1330, -2755, 167, 0 |
| RoyalBrellSpawn · - | — | spawn2 Paladin\_of\_Brell · 116049, 0, 0, 1214, -3074, 227, 0 |
| RoyalBrellSpawn · - | — | spawn2 Paladin\_of\_Brell · 116049, 0, 0, 1178, -2965, 222, 0 |
| FirstMove · 148 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RWolven00.ID) | MoveTo 695, -2440, 162, 0, true |
| FirstMove · 151 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RWolven01.ID) | MoveTo 710, -2440, 163, 0, true |
| FirstMove · 154 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RWolven02.ID) | MoveTo 725, -2440, 164, 0, true |
| FirstMove · 157 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RWolven03.ID) | MoveTo 740, -2440, 165, 0, true |
| FirstMove · 160 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher00.ID) | MoveTo 695, -2455, 162, 0, true |
| FirstMove · 163 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher01.ID) | MoveTo 710, -2455, 163, 0, true |
| FirstMove · 166 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher02.ID) | MoveTo 725, -2455, 164, 0, true |
| FirstMove · 169 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher03.ID) | MoveTo 740, -2455, 165, 0, true |
| FirstMove · 172 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher04.ID) | MoveTo 695, -2470, 162, 0, true |
| FirstMove · 175 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher05.ID) | MoveTo 725, -2470, 164, 0, true |
| FirstMove · 178 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher06.ID) | MoveTo 740, -2470, 165, 0, true |
| FirstMove · 181 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher07.ID) | MoveTo 710, -2470, 163, 0, true |
| FirstMove · 184 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin00.ID) | MoveTo 740, -2485, 165, 0, true |
| FirstMove · 187 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin01.ID) | MoveTo 725, -2485, 164, 0, true |
| FirstMove · 190 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin02.ID) | MoveTo 695, -2485, 162, 0, true |
| FirstMove · 193 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin03.ID) | MoveTo 710, -2485, 163, 0, true |
| FirstMove · 196 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest00.ID) | MoveTo 695, -2500, 162, 0, true |
| FirstMove · 199 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest01.ID) | MoveTo 710, -2500, 163, 0, true |
| FirstMove · 202 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest02.ID) | MoveTo 725, -2500, 164, 0, true |
| FirstMove · 205 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest03.ID) | MoveTo 740, -2500, 165, 0, true |
| FirstMove · 208 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper00.ID) | MoveTo 695, -2515, 162, 0, true |
| FirstMove · 211 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper01.ID) | MoveTo 710, -2515, 163, 0, true |
| FirstMove · 214 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper02.ID) | MoveTo 725, -2515, 164, 0, true |
| FirstMove · 217 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper03.ID) | MoveTo 740, -2515, 165, 0, true |
| FirstMove · 220 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain00.ID) | MoveTo 710, -2530, 163, 0, true |
| FirstMove · 223 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain01.ID) | MoveTo 740, -2530, 165, 0, true |
| FirstMove · 226 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain02.ID) | MoveTo 725, -2530, 164, 0, true |
| FirstMove · 229 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain03.ID) | MoveTo 695, -2530, 162, 0, true |
| SecondMove · 235 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RWolven00.ID) | MoveTo 305, -3140, 189, 128, true |
| SecondMove · 238 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RWolven01.ID) | MoveTo 325, -3140, 189, 128, true |
| SecondMove · 241 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RWolven02.ID) | MoveTo 525, -3140, 194, 128, true |
| SecondMove · 244 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RWolven03.ID) | MoveTo 545, -3140, 196, 128, true |
| SecondMove · 247 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher00.ID) | MoveTo 315, -3160, 185, 128, true |
| SecondMove · 250 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher01.ID) | MoveTo 335, -3160, 185, 128, true |
| SecondMove · 253 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher02.ID) | MoveTo 355, -3160, 185, 128, true |
| SecondMove · 256 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher03.ID) | MoveTo 375, -3160, 185, 128, true |
| SecondMove · 259 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher04.ID) | MoveTo 475, -3160, 188, 128, true |
| SecondMove · 262 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher05.ID) | MoveTo 515, -3160, 190, 128, true |
| SecondMove · 265 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher06.ID) | MoveTo 535, -3160, 192, 128, true |
| SecondMove · 268 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher07.ID) | MoveTo 495, -3160, 188, 128, true |
| SecondMove · 271 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin00.ID) | MoveTo 505, -3140, 193, 128, true |
| SecondMove · 274 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin01.ID) | MoveTo 345, -3140, 190, 128, true |
| SecondMove · 277 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin02.ID) | MoveTo 325, -3125, 190, 128, true |
| SecondMove · 280 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin03.ID) | MoveTo 545, -3125, 194, 128, true |
| SecondMove · 283 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest00.ID) | MoveTo 305, -3125, 162, 128, true |
| SecondMove · 286 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest01.ID) | MoveTo 365, -3125, 189, 128, true |
| SecondMove · 289 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest02.ID) | MoveTo 485, -3125, 190, 128, true |
| SecondMove · 292 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest03.ID) | MoveTo 525, -3125, 192, 128, true |
| SecondMove · 295 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper00.ID) | MoveTo 345, -3125, 189, 128, true |
| SecondMove · 298 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper01.ID) | MoveTo 465, -3125, 189, 128, true |
| SecondMove · 301 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper02.ID) | MoveTo 465, -3125, 189, 128, true |
| SecondMove · 304 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper03.ID) | MoveTo 505, -3125, 191, 128, true |
| SecondMove · 307 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain00.ID) | MoveTo 385, -3140, 189, 128, true |
| SecondMove · 310 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain01.ID) | MoveTo 485, -3140, 192, 128, true |
| SecondMove · 313 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain02.ID) | MoveTo 465, -3140, 191, 128, true |
| SecondMove · 316 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain03.ID) | MoveTo 365, -3140, 189, 128, true |
| ThirdMove · 322 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher00.ID) | MoveTo 315, -3400, 145, 0, true |
| ThirdMove · 325 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher01.ID) | MoveTo 315, -3400, 145, 0, true |
| ThirdMove · 328 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher02.ID) | MoveTo 355, -3400, 145, 0, true |
| ThirdMove · 331 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher03.ID) | MoveTo 375, -3400, 145, 0, true |
| ThirdMove · 334 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher04.ID) | MoveTo 475, -3400, 145, 0, true |
| ThirdMove · 337 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher05.ID) | MoveTo 515, -3400, 145, 0, true |
| ThirdMove · 340 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher06.ID) | MoveTo 535, -3400, 145, 0, true |
| ThirdMove · 343 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher07.ID) | MoveTo 495, -3400, 145, 0, true |
| ThirdMove · 346 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin00.ID) | MoveTo 505, -3465, 145, 0, true |
| ThirdMove · 349 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin01.ID) | MoveTo 345, -3465, 145, 0, true |
| ThirdMove · 352 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest01.ID) | MoveTo 365, -3465, 145, 0, true |
| ThirdMove · 355 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest02.ID) | MoveTo 485, -3465, 145, 0, true |
| ThirdMove · 358 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper00.ID) | MoveTo 345, -3465, 145, 0, true |
| ThirdMove · 361 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper01.ID) | MoveTo 465, -3465, 145, 0, true |
| ThirdMove · 364 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper02.ID) | MoveTo 465, -3465, 145, 0, true |
| ThirdMove · 367 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper03.ID) | MoveTo 505, -3465, 145, 0, true |
| ThirdMove · 370 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain00.ID) | MoveTo 385, -3465, 145, 0, true |
| ThirdMove · 373 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain01.ID) | MoveTo 485, -3465, 145, 0, true |
| ThirdMove · 376 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain02.ID) | MoveTo 465, -3465, 145, 0, true |
| ThirdMove · 379 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain03.ID) | MoveTo 365, -3465, 145, 0, true |
| SecondArcherSpawn · - | — | spawn2 #Royal\_Archer · 116068, 0, 0, 315, -3400, 145, 128 |
| SecondArcherSpawn · - | — | spawn2 #Royal\_Archer · 116068, 0, 0, 335, -3400, 145, 128 |
| SecondArcherSpawn · - | — | spawn2 #Royal\_Archer · 116068, 0, 0, 355, -3400, 145, 128 |
| SecondArcherSpawn · - | — | spawn2 #Royal\_Archer · 116068, 0, 0, 375, -3400, 145, 128 |
| SecondArcherSpawn · - | — | spawn2 #Royal\_Archer · 116068, 0, 0, 495, -3400, 146, 128 |
| SecondArcherSpawn · - | — | spawn2 #Royal\_Archer · 116068, 0, 0, 515, -3400, 146, 128 |
| SecondArcherSpawn · - | — | spawn2 #Royal\_Archer · 116068, 0, 0, 535, -3400, 146, 128 |
| FaceHeading · 395 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher00.ID) | MoveTo 695, -2456, 162, 155, true |
| FaceHeading · 398 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher01.ID) | MoveTo 710, -2456, 163, 164, true |
| FaceHeading · 401 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher02.ID) | MoveTo 725, -2456, 164, 172, true |
| FaceHeading · 404 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher03.ID) | MoveTo 740, -2456, 165, 175, true |
| FaceHeading · 407 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher04.ID) | MoveTo 695, -2471, 162, 168, true |
| FaceHeading · 410 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher05.ID) | MoveTo 725, -2471, 164, 181, true |
| FaceHeading · 413 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher06.ID) | MoveTo 740, -2471, 165, 182, true |
| FaceHeading · 416 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RArcher07.ID) | MoveTo 710, -2471, 163, 176, true |
| FaceHeading · 419 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin00.ID) | MoveTo 740, -2484, 165, 192, true |
| FaceHeading · 422 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin01.ID) | MoveTo 725, -2484, 164, 192, true |
| FaceHeading · 425 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin02.ID) | MoveTo 695, -2484, 162, 192, true |
| FaceHeading · 428 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPaladin03.ID) | MoveTo 710, -2484, 163, 192, true |
| FaceHeading · 431 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest00.ID) | MoveTo 695, -2501, 162, 212, true |
| FaceHeading · 434 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest01.ID) | MoveTo 710, -2501, 163, 206, true |
| FaceHeading · 437 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest02.ID) | MoveTo 725, -2501, 164, 202, true |
| FaceHeading · 440 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RPriest03.ID) | MoveTo 740, -2501, 165, 199, true |
| FaceHeading · 443 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper00.ID) | MoveTo 695, -2516, 162, 227, true |
| FaceHeading · 446 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper01.ID) | MoveTo 710, -2516, 163, 217, true |
| FaceHeading · 449 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper02.ID) | MoveTo 725, -2516, 164, 211, true |
| FaceHeading · 452 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RChipper03.ID) | MoveTo 740, -2516, 165, 208, true |
| FaceHeading · 455 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain00.ID) | MoveTo 710, -2531, 163, 225, true |
| FaceHeading · 458 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain01.ID) | MoveTo 740, -2531, 165, 215, true |
| FaceHeading · 461 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain02.ID) | MoveTo 725, -2531, 164, 218, true |
| FaceHeading · 464 | eq.get\_entity\_list():IsMobSpawnedByEntityID(RDain03.ID) | MoveTo 695, -2531, 162, 235, true |
| DoAnimation · 473>475>477 | npc\_list ~= nil → Coldain\_List\[npc.NPCTypeID\] ~= nil → npc.valid | DoAnim 27 |
| RWolvenSpawn · - | — | set\_timer "depop", 1200000 |
| RArcherSpawn · - | — | set\_timer "depop", 1200000 |
| RPaladinSpawn · - | — | set\_timer "depop", 1200000 |
| RPriestSpawn · - | — | set\_timer "depop", 1200000 |
| RChipperSpawn · - | — | set\_timer "depop", 1200000 |
| RDainSpawn · - | — | set\_timer "depop", 1200000 |
| RArcher2Spawn · - | — | set\_timer "depop", 900000 |
| ChiefSpawn · - | — | set\_timer "depop", 1200000 |
| CommanderSpawn · - | — | set\_timer "depop", 1200000 |
| OracleSpawn · - | — | set\_timer "depop", 1200000 |
| FirbrandSpawn · - | — | set\_timer "depop", 1200000 |
| SoldierSpawn · - | — | set\_timer "depop", 1200000 |
| RyOracSpawn · - | — | set\_timer "depop", 1200000 |
| EliteSpawn · - | — | set\_timer "depop", 1200000 |
| RWolvenTimer · - | — | depop |
| RArcherTimer · - | — | depop |
| RPaladinTimer · - | — | depop |
| RPriestTimer · - | — | depop |
| RChipperTimer · - | — | depop |
| RDainTimer · - | — | depop |
| RArcher2Timer · - | — | depop |
| ChiefTimer · - | — | depop |
| CommanderTimer · - | — | depop |
| OracleTimer · - | — | depop |
| FirbrandTimer · - | — | depop |
| SoldierTimer · - | — | depop |
| RyOracTimer · - | — | depop |
| EliteTimer · - | — | depop |
| RWolvenCombat · - | — | combat combat e |
| RArcherCombat · - | — | combat combat e |
| RPaladinCombat · - | — | combat combat e |
| RPriestCombat · - | — | combat combat e |
| RChipperCombat · - | — | combat combat e |
| RDainCombat · - | — | combat combat e |
| RArcher2Combat · - | — | combat combat e |
| ChiefCombat · - | — | combat combat e |
| CommanderCombat · - | — | combat combat e |
| OracleCombat · - | — | combat combat e |
| FirbrandCombat · - | — | combat combat e |
| SoldierCombat · - | — | combat combat e |
| RyOracCombat · - | — | combat combat e |
| EliteCombat · - | — | combat combat e |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.waypoint\_arrive 116064 GaradainWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.waypoint\_arrive 116067 Garadain2Waypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116043 RWolvenSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116042 RArcherSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116049 RPaladinSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116047 RPriestSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116046 RChipperSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116045 RDainSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116068 RArcher2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116056 ChiefSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116054 CommanderSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116066 OracleSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116057 FirbrandSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116050 SoldierSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116053 RyOracSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.spawn 116051 EliteSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116043 RWolvenTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116042 RArcherTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116049 RPaladinTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116047 RPriestTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116046 RChipperTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116045 RDainTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116068 RArcher2Timer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116056 ChiefTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116054 CommanderTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116066 OracleTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116057 FirbrandTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116050 SoldierTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116053 RyOracTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.timer 116051 EliteTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116043 RWolvenCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116042 RArcherCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116049 RPaladinCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116047 RPriestCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116046 RChipperCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116045 RDainCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116068 RArcher2Combat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116056 ChiefCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116054 CommanderCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116066 OracleCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116057 FirbrandCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116050 SoldierCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116053 RyOracCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringeight" Event.combat 116051 EliteCombat |

## T00689

**ringfive** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringfive.lua)

NPC candidates 116020, 116021, 116022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ScarbrowSpawn · - | — | set\_timer "gogo", 1000 |
| oracleSpawn · - | — | set\_timer "gogo", 20000 |
| invaderSpawn · - | — | set\_timer "gogo", 15000 |
| ScarbrowTimer · 19 | e.timer == "gogo" | move\_to -350, -2653, 174, 0, true • stop\_timer "gogo" |
| ScarbrowTimer · 23 | e.timer == "depop" | depop • stop\_timer "depop" |
| oracleTimer · 30 | e.timer == "gogo" and not NPC:IsMezzed() | move\_to -346, -2630, 172, 0, true • move\_to -409, -2670, 179, 0, true • stop\_timer "gogo" |
| oracleTimer · 34 | e.timer == "depop" | depop |
| invaderTimer · 40 | e.timer == "gogo" and not NPC:IsMezzed() | move\_to -391, -2623, 176, 0, true • move\_to -374, -2664, 176, 0, true • move\_to -407, -2647, 178, 0, true • stop\_timer "gogo" |
| invaderTimer · 44 | e.timer == "depop" | depop • stop\_timer "depop" |
| ScarbrowCombat · 51 | e.joined | stop\_timer "depop" |
| ScarbrowCombat · 53 | otherwise | set\_timer "depop", 5000 |
| oracleCombat · 59 | e.joined | stop\_timer "depop" |
| oracleCombat · 61 | otherwise | set\_timer "depop", 20000 |
| invaderCombat · 67 | e.joined | stop\_timer "depop" |
| invaderCombat · 69 | otherwise | set\_timer "depop", 20000 |
| event\_encounter\_load · - | — | register\_npc\_event "ringfive" Event.spawn 116020 ScarbrowSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringfive" Event.spawn 116021 oracleSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringfive" Event.spawn 116022 invaderSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringfive" Event.timer 116020 ScarbrowTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringfive" Event.timer 116021 oracleTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringfive" Event.timer 116022 invaderTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringfive" Event.combat 116020 ScarbrowCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringfive" Event.combat 116021 oracleCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringfive" Event.combat 116022 invaderCombat |

## T00690

**ringfour** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringfour.lua)

NPC candidates 116005, 116018, 116019

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TainSpawn · - | — | set\_timer "passout", 30000 |
| GhrekSpawn · - | — | set\_timer "attack", 1000 |
| FrostSpawn · - | — | set\_timer "attack", 2000 |
| GhrekCombat · 18 | e.joined | stop\_timer "depop" |
| GhrekCombat · 20 | otherwise | set\_timer "depop", 30000 |
| FrostCombat · 27 | e.joined | stop\_timer "depop" |
| FrostCombat · 29 | otherwise | set\_timer "depop", 30000 |
| FrostTimer · 36 | e.timer == "depop" | depop • stop\_timer "depop" |
| FrostTimer · 39 | e.timer == "attack" | stop\_timer "attack" |
| GhrekTimer · 46 | e.timer == "depop" | depop • stop\_timer "depop" |
| GhrekTimer · 49 | e.timer == "attack" | stop\_timer "attack" |
| TainSay · 56 | e.message:findi("hail") | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringfour.lua#L57) \[help\] · Kromrif, They'll, Without, ambushed, tracking, escaped, bloody, finish · conflict • SetAppearance 0 |
| TainSay · 59 | e.message:findi("help") and hailtimer == 0 | unique\_spawn Ghrek\_Squatnot · 116018, 0, 0, -3260, -4819, 190, 65 • spawn2 #a\_frost\_giant · 116019, 0, 0, -3260, -4793, 190, 65 • spawn2 #a\_frost\_giant · 116019, 0, 0, -3260, -4859, 190, 65 • spawn2 #a\_frost\_giant · 116019, 0, 0, -3260, -4881, 190, 65 • SetAppearance 3 • set\_timer "hailing", 600000 |
| TainTimer · 71 | e.timer == "passout" | SetAppearance 3 |
| TainCombat · 79 | e.joined | stop\_timer "passout" |
| TainCombat · 81 | otherwise | set\_timer "passout", 30000 |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.say 116005 TainSay |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.timer 116005 TainTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.spawn 116005 TainSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.combat 116005 TainCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.spawn 116018 GhrekSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.spawn 116019 FrostSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.combat 116019 FrostCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.combat 116018 GhrekCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.timer 116018 GhrekTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringfour" Event.timer 116019 FrostTimer |

## T00691

**ringseven** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringseven.lua)

NPC candidates 116034, 116118, 116029, 116129, 116030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CorbinWaypoint · 3 | e.wp == 2 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringseven.lua#L4) Almost, further |
| CorbinWaypoint · 5 | e.wp == 3 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringseven.lua#L6) somehow, handle, tipped, looks, hope • spawn2 Commander\_Bahreck · 116029, 18, 0, -2366, -428, 205, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -2364, -448, 205, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -2392, -436, 205, 0 • spawn2 Kromrif\_Soldier · 116129, 19, 0, -1756, -951, 220, 0 • spawn2 Kromrif\_Soldier · 116129, 19, 0, -1780, -935, 220, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -1808, -952, 215, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -1512, -244, 186, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -1487, -262, 188, 0 |
| CorbinWaypoint · 15 | e.wp == 5 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringseven.lua#L16) tougher, credit, friend, given, camp |
| CorbinWaypoint · 17>18 | e.wp == 6 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116118) or eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116036) | depop 116036 • depop\_with\_timer 116118 • unique\_spawn #Dobbin\_Crossaxe · 116035, 0, 0, -3188, -574, 158, 62 |
| CorbinWaypoint · 23 | e.wp == 7 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringseven.lua#L24) certain, escaped, friends, death, saved · conflict |
| CorbinWaypoint · 23>25 | e.wp == 7 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116035) | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringseven.lua#L26) Dain, pleased, thought, late |
| CorbinWaypoint · 28>29 | e.wp == 8 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116035) | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringseven.lua#L30) Mithril, gratitude, friend, ring, show |
| DobbinSpawn · 36 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116036) | depop 116036 |
| DobbinSpawn · 38 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116035) | depop\_with\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.waypoint\_arrive 116034 CorbinWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.spawn 116118 DobbinSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.spawn 116029 CommanderSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.spawn 116129 SoldierSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.spawn 116030 BasherSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.waypoint\_arrive 116029 CommanderWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.waypoint\_arrive 116129 SoldierWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.waypoint\_arrive 116030 BasherWaypoint |

## T00692

**ringsix** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringsix.lua)

NPC candidates 116534, 116026, 116027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| IcefangWaypoint · 2 | e.wp == 2 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringsix.lua#L3) approaches, whimpers |
| IcefangWaypoint · 4>6 | e.wp == 3 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116024) | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/ringsix.lua#L7) Icefang, Follow, Brell, attackers, farewell, overcome, avenged, remains |
| IcefangWaypoint · 9 | e.wp == 7 | unique\_spawn Poxbreath\_Yellowfang · 116026, 0, 0, -4495, -3319, 148, 0 • spawn2 an\_oracle\_of\_Ry\`Gorr · 116027, 0, 0, -4396, -3380, 148, 0 • spawn2 an\_oracle\_of\_Ry\`Gorr · 116027, 0, 0, -4432, -3323, 148, 0 • spawn2 an\_oracle\_of\_Ry\`Gorr · 116027, 0, 0, -4355, -3363, 148, 0 |
| PoxSpawn · - | — | set\_timer "depop", 120000 |
| OracleSpawn · - | — | set\_timer "depop", 120000 |
| PoxTimer · 36 | e.timer == "depop" | depop • stop\_timer "depop" |
| OracleCombat · 43 | e.joined | AddToHateList player, 1 |
| OracleTimer · 54 | e.timer == "depop" | depop • stop\_timer "depop" |
| event\_encounter\_load · - | — | register\_npc\_event "ringsix" Event.waypoint\_arrive 116534 IcefangWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringsix" Event.spawn 116026 PoxSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringsix" Event.spawn 116027 OracleSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringsix" Event.combat 116026 PoxCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringsix" Event.combat 116027 OracleCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringsix" Event.timer 116026 PoxTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringsix" Event.timer 116027 OracleTimer |

## T00693

**rodrick** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua)

NPC candidates 116025, 116141

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| EmissaryConversation · - | — | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L5) beginning, happened, friend, little |
| EmissaryConversation · 9 | Rodrick.valid | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L10) followed, measures, risking, someone, wasn't |
| EmissaryConversation · - | — | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L12) Rodrick, That's, paranoid, unworthy, little, blood, fault · standing, conflict |
| EmissaryConversation · 15 | Rodrick.valid | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L16) Dain, discovered, suspicious, generous, massacre, already · question |
| EmissaryConversation · - | — | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L18) Rodrick, Chief, Kromrif, Thurgadin, Dain, interrupts, citizens, enslaved, assure, govern |
| EmissaryConversation · 21 | Rodrick.valid | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L22) Okay, anxiety, chief |
| EmissaryConversation · - | — | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L24) news, word · request, question |
| EmissaryConversation · 27 | Rodrick.valid | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L28) Dain, Corbin, Blackwell, prisoner, taken, dear |
| EmissaryConversation · - | — | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L30) interrogators, forthcoming, information, valuable, working |
| EmissaryConversation · 33 | Rodrick.valid | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L34) Dain, Coldain, attempting, priority, recovery, better, matter |
| EmissaryConversation · - | — | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L36) forgotten, prepared, contact, chief, soon |
| EmissaryWaypoint · 42 | e.wp == 1 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L43) sniveling, little, worm · question |
| EmissaryWaypoint · 44 | e.wp == 2 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L45) supposed, hours |
| EmissaryWaypoint · 46 | e.wp == 3 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L47) discovered, tolerates, insolent, betray, chief · conflict |
| EmissaryWaypoint · 48 | e.wp == 4 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/encounters/rodrick.lua#L49) another, minute, myself, makes, i'll |
| EmissaryWaypoint · 50 | e.wp == 5 | unique\_spawn Rodrick\_Tardok · 116141, 0, 0, 1056, -3405, 150, 199 |
| EmissarySpawn · - | — | set\_timer "Emissary\_hb", 4000 |
| RodrickSpawn · - | — | set\_timer "depop", 200000 |
| RodrickTimer · 84 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "rodrick" Event.waypoint\_arrive 116025 EmissaryWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "rodrick" Event.timer 116025 EmissaryHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "rodrick" Event.spawn 116025 EmissarySpawn |
| event\_encounter\_load · - | — | register\_npc\_event "rodrick" Event.spawn 116141 RodrickSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "rodrick" Event.combat 116141 RodrickCombat |
| event\_encounter\_load · - | — | register\_npc\_event "rodrick" Event.timer 116141 RodrickTimer |

## T00694

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "ringfour" |
| file · - | — | load\_encounter "ringfive" |
| file · - | — | load\_encounter "ringsix" |
| file · - | — | load\_encounter "ringseven" |
| file · - | — | load\_encounter "ringeight" |
| file · - | — | load\_encounter "rodrick" |

## T00682

**Tain Hammerfrost** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Tain_Hammerfrost.lua)

NPC candidates 116005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Frozen Elixir #30138 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Tain_Hammerfrost.lua#L5) Thurgadin, Fare, selfless, troubles, actions, friend, report · request, directions • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 2 • Faction Kromzek #448 -1 • Faction Kromrif #419 -5 • QuestReward Coldain Smithing Hammer #30140 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00683

**Tanik Greskil** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Tanik_Greskil.lua)

NPC candidates 116010

**Inputs** · hail / help / velium vapor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "faint", 1000 |
| event\_spawn · - | — | set\_timer "moveloc", 120000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Tanik_Greskil.lua#L10) Outlander, Brell, Kromrif, compromised, surviving, wandered, imagine, mission · directions, gratitude |
| event\_say · 11 | e.message:findi("help") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Tanik_Greskil.lua#L12) Quickly, Velium, Vapors, attention, desperate, clerics, return, home · request |
| event\_say · 13 | e.message:findi("velium vapor") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Tanik_Greskil.lua#L14) Drat, Run, Thurgadin, Frundle, Hurry, discovered, outlander, telling, alive, speak · question |
| event\_trade · 21 | Vial of Velium Vapors #1553 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Tanik_Greskil.lua#L22) Borannin, Dain, Farewell, assistance, imperative, eternally, outlander, grateful · request, gratitude · variable • QuestReward Tanik's note #1560 · XP 0 · coin 0c 0s 0g 0p • stop\_timer "moveloc" • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 31 | e.timer == "faint" | stop\_timer "faint" • SetAppearance 3 |
| event\_timer · 34 | e.timer == "moveloc" | stop\_timer "moveloc" • depop |
| event\_death\_complete · - | — | stop\_timer "moveloc" |

## T00684

**Warden Bruke** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/Warden_Bruke.lua)

NPC candidates 116028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → Guards == 4 | MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -381, 430, -3, 0 • MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -373, 431, -3, 0 • MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -355, 428, -3, 0 • MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -343, 410, -3, 0 |
| event\_combat · 2>9 | e.joined → Guards == 3 | MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -373, 431, -3, 0 • MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -355, 428, -3, 0 • MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -343, 410, -3, 0 |
| event\_combat · 2>13 | e.joined → Guards == 2 | MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -373, 431, -3, 0 • MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -355, 428, -3, 0 |
| event\_combat · 2>16 | e.joined → Guards == 1 | MoveTo -360, 313, 15, 0, true • spawn2 Kromrif\_Guard · 116031, 0, 0, -373, 431, -3, 0 |

## T00685

**You have** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/You_have.lua)

NPC candidates 116565

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 20, NPC.X + 20, NPC.Y - 20, NPC.Y + 20 |
| event\_enter · - | — | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/You_have.lua#L8) ambushed |
| event\_enter · - | — | spawn2 Kromrif\_Death\_Squad · 116014, 0, 0, NPC.X+5, NPC.Y-5, NPC.Z, 0 |
| event\_enter · - | — | spawn2 Kromrif\_Death\_Squad · 116014, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z, 0 |
| event\_enter · - | — | spawn2 Kromrif\_Death\_Squad · 116014, 0, 0, NPC.X+10, NPC.Y-5, NPC.Z, 0 |
| event\_enter · - | — | spawn2 Kromrif\_Death\_Squad · 116014, 0, 0, NPC.X-5, NPC.Y+10, NPC.Z, 0 |
| event\_enter · - | — | depop\_with\_timer |

## T00669

**You stumble** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23You_stumble.lua)

NPC candidates 116558

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 50, NPC.X + 50, NPC.Y - 50, NPC.Y + 50 |
| event\_enter · 8 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116010) | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23You_stumble.lua#L9) snow |
| event\_enter · 10 | otherwise | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastwastes/%23You_stumble.lua#L11) coldain, injured, uncover, body • unique\_spawn Tanik\_Greskil · 116010, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

