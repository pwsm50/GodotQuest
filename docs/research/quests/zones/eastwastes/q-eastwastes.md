# Eastern Wastes · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a coldain lookout](#q00811) · [a Ry-Gorr messenger](#q00829) · [an ogre mercenary](#q00830) · [Boridain Glacierbane](#q00805) · [Boridain Glacierbane](#q00812) · [Captain Berradin](#q00806) · [Captain Berradin](#q00813) · [Corbin Blackwell](#q00814) · [Dobbin Crossaxe](#q00807) · [Dobbin Crossaxe](#q00815) · [Fjloaren Icebane](#q00816) · [Garadain Glacierbane](#q00804) · [Garadain Glacierbane](#q00808) · [Garadain Glacierbane](#q00817) · [Garath the Trader](#q00818) · [Gloradin Coldheart](#q00819) · [Korrigain](#q00820) · [Kromrif Death Squad](#q00821) · [Kromrif Guard](#q00822) · [Nelef the Trader](#q00823) · [Peffin Ambersnow](#q00809) · [Peffin Ambersnow](#q00824) · [ringeight](#q00831) · [ringfive](#q00832) · [ringfour](#q00833) · [ringseven](#q00834) · [ringsix](#q00835) · [rodrick](#q00836) · [script init](#q00837) · [Tain Hammerfrost](#q00825) · [Tanik Greskil](#q00826) · [Warden Bruke](#q00827) · [You have](#q00828) · [You stumble](#q00810)

## Q00811

**a coldain lookout** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/116177.lua)

NPC candidates 116177

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Rygorr Invasion Plans #30136 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/116177.lua#L5) Aahhh, You're, They're, Death, Scarbrow, arms, late · conflict • Faction Coldain #406 5 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -2 • unique\_spawn Scarbrow\_Ga\`Hruk · 116020, 0, 0, -110, -2715, 152, 200 • spawn2 a\_Ry\`Gorr\_Oracle · 116021, 0, 0, -93, -2696, 149, 200 • spawn2 a\_Ry\`Gorr\_Oracle · 116021, 0, 0, -91, -2731, 150, 200 • spawn2 a\_Ry\`Gorr\_invader · 116022, 0, 0, -115, -2687, 150, 200 • spawn2 a\_Ry\`Gorr\_invader · 116022, 0, 0, -91, -2727, 150, 200 • spawn2 a\_Ry\`Gorr\_invader · 116022, 0, 0, -97, -2716, 150, 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00829

**a Ry-Gorr messenger** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/a_Ry-Gorr_messenger.lua)

NPC candidates 116211

See the source for control flow or shared behavior.

## Q00830

**an ogre mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/an_ogre_mercenary.lua)

NPC candidates 116080

**Inputs** · hail

Source text matches [T00687](../../zones/eastwastes/t-eastwastes.md#t00687). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00805

**Boridain Glacierbane** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Boridain_Glacierbane.lua)

NPC candidates 116191

Source text matches [T00665](../../zones/eastwastes/t-eastwastes.md#t00665). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00812

**Boridain Glacierbane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Boridain_Glacierbane.lua)

NPC candidates 116191

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Boridain_Glacierbane.lua#L5) Boridain, Coldain, Glad, stranger, hunter, master, meet · greeting |
| event\_trade · 12 | Dull Bladed Axe #30265 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Boridain_Glacierbane.lua#L13) Say, Thurgadin, kodiak, return, tundra, beast, looks · request, hunt • unique\_spawn #Boridain\_Glacierbane · 116016, 13, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00806

**Captain Berradin** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Captain_Berradin.lua)

NPC candidates 116098

Source text matches [T00666](../../zones/eastwastes/t-eastwastes.md#t00666). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00813

**Captain Berradin** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Captain_Berradin.lua)

NPC candidates 116098

Source text matches [T00672](../../zones/eastwastes/t-eastwastes.md#t00672). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00814

**Corbin Blackwell** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Corbin_Blackwell.lua)

NPC candidates 116119

**Inputs** · hail

Source text matches [T00673](../../zones/eastwastes/t-eastwastes.md#t00673). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00807

**Dobbin Crossaxe** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Dobbin_Crossaxe.lua)

NPC candidates 116118

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Dobbin_Crossaxe.lua#L3) Corbin, breaking, free · gratitude, greeting · variable |
| event\_trade · 10 | Mithril Coldain Insignia Ring #30162 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Dobbin_Crossaxe.lua#L11) Dain, Corbin, Garadain, mentioned, achieve, victory, deeds, enemy · request, gratitude · variable • Faction Coldain #406 15 • Faction Dain Frostreaver IV #405 3 • Faction Kromzek #448 -1 • Faction Kromrif #419 -7 • QuestReward Note from Corbin #1047 · XP 5000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00815

**Dobbin Crossaxe** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Dobbin_Crossaxe.lua)

NPC candidates 116118

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00816

**Fjloaren Icebane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Fjloaren_Icebane.lua)

NPC candidates 116069

**Inputs** · hail / supplies / coldain

Source text matches [T00674](../../zones/eastwastes/t-eastwastes.md#t00674). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00804

**Garadain Glacierbane** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23%23Garadain_Glacierbane.lua)

NPC candidates 116084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Chief Ry\`Gorrs Head #1092 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23%23Garadain_Glacierbane.lua#L5) Dain, Coldain, Seneschal, Farewell, couldn't, defeated, pleasure, knowing, ry'gorr · request, standing · variable • Faction Coldain #406 35 • Faction Dain Frostreaver IV #405 8 • Faction Kromzek #448 -3 • Faction Kromrif #419 -17 • QuestReward Velium Coldain Insignia Ring #30164 · XP 8000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00808

**Garadain Glacierbane** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Garadain_Glacierbane.lua)

NPC candidates 116084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Chief Ry\`Gorrs Head #1092 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Garadain_Glacierbane.lua#L5) Dain, Coldain, Seneschal, Farewell, couldn't, defeated, pleasure, knowing, ry'gorr · request, standing · variable • Faction Coldain #406 35 • Faction Dain Frostreaver IV #405 8 • Faction Kromzek #448 -3 • Faction Kromrif #419 -17 • QuestReward Velium Coldain Insignia Ring #30164 · XP 8000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00817

**Garadain Glacierbane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua)

NPC candidates 116084

**Inputs** · hail / friend / tired / blanket / nephew / beast / assistance / hunting / slow / knife / smithing hammer / tain / plans / orders / favor / mission / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L6) \[friend\] · Hrmff, Either, Coldain, selfrighteous, heathens, friend, giant, wurms · question |
| event\_say · 7 | e.message:findi("friend") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L8) \[tired\] · Coldain, Anyway, haven't, remains, friend, sayin', argue · question |
| event\_say · 9 | e.message:findi("tired") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L10) \[blanket\] · Exhausted, Ever, blizzard, blanket, haven't, huntin', rustle · directions, standing, question |
| event\_say · 11 | e.message:findi("blanket") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L12) Say, Sew, couldn't, blanket, blended, panther, wrapped |
| event\_say · 16 | e.message:findi("nephew") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L17) \[beast\] · Boridain, Thurgadin, Every, bothersome, hysterical, thinking, running, hunter · hunt, directions, standing |
| event\_say · 18 | e.message:findi("beast") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L19) \[assistance\] · Boridain, assistance, outsider, solution, stumbled, critter |
| event\_say · 20 | e.message:findi("assistance") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L21) eagerness, unnoticed, stranger, hurting, liking · request, directions • SummonCursorItem Dull Bladed Axe #30265 |
| event\_say · 26 | e.message:findi("hunting") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L27) \[slow\] · Coldain, Things, frustratingly, proficient, recorded, history, hunters |
| event\_say · 28 | e.message:findi("slow") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L29) \[knife\] · considerably, proficient, giantmen, skinning, hunting |
| event\_say · 30 | e.message:findi("knife") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L31) Hunt, Combine, flawless, insignia, skinning, silver, walrus · request, hunt, trade |
| event\_say · 35 | e.message:findi("smithing hammer") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L36) \[Tain\] · Tain, Hammerfrost · request, directions • SummonCursorItem Note to Tain #30139 |
| event\_say · 38 | e.message:findi("tain") | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L39) Tain, Kromriff, particular, settle, score, short, left |
| event\_say · 43 | e.message:findi("plans") | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L44) \[orders\] · Gorr, Scarbrow, Without, encampment, intercept, captain, friends, ga'hruk · conflict |
| event\_say · 45 | e.message:findi("orders") | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L46) Gorr, Scarbrow, messenger, insignia, platinum, thwarted, carries · request, directions, trade, conflict |
| event\_say · 50 | e.message:findi("favor") | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L51) Coldain, Kromrif, responsible, gathered, unsolved, mystery, seasons · request |
| event\_say · 55 | e.message:findi("mission") | [L56 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L56) Coldain, Rygorr, Corbin, Blackwell, information, imperative, brainless, gathering, important · request, directions |
| event\_say · 60 | e.message:findi("ready") | [L61 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L61) Adamantite, Gloradin, Chief, battleground, marching, underway, follow, orders · request · variable |
| event\_trade · 72 | Coldain Hunting Blanket #30135 | [L73 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L73) \[nephew\] · Coldain, disappeared, continue, tomorrow, trinket, nephew · request • Faction Coldain #406 5 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -2 • QuestReward Copper Coldain Insignia Ring #30131 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 83 | Copper Coldain Insignia Ring #30131 + Broken Axe #30267 | [L84 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L84) \[hunting\] · adventure, business, couldn't, quenched, handled · gratitude • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 2 • Faction Kromzek #448 -1 • Faction Kromrif #419 -5 • QuestReward Silver Coldain Insignia Ring #30133 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 94 | Silver Coldain Insignia Ring #30133 + Coldain Hunting Knife #30137 | [L95 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L95) \[smithing hammer\] · Hrmm, Coldain, Barely, Fetch, Thurgadin, associates, functional, smithing, needing, hammer · request • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 5 • Faction Kromzek #448 -2 • Faction Kromrif #419 -10 • QuestReward Gold Coldain Insignia Ring #30132 · XP 3000 · coin 0c 0s 0g 0p |
| event\_trade · 105 | Coldain Smithing Hammer #30140 + Gold Coldain Insignia Ring #30132 | [L106 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L106) \[plans\] · discovered, return, plans, spies, hunt · request, hunt • Faction Coldain #406 25 • Faction Dain Frostreaver IV #405 6 • Faction Kromzek #448 -2 • Faction Kromrif #419 -12 • QuestReward Platinum Coldain Insignia Ring #30134 · XP 4000 · coin 0c 0s 0g 0p |
| event\_trade · 116 | Head of Scarbrow #30141 + Platinum Coldain Insignia Ring #30134 | [L117 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L117) \[favor\] · Without, assistance, loyalty, special, proven, throne · gratitude • Faction Coldain #406 25 • Faction Dain Frostreaver IV #405 6 • Faction Kromzek #448 -2 • Faction Kromrif #419 -12 • QuestReward Obsidian Coldain Insignia Ring #30268 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 127 | Rodrick's Head #1045 + Note from Kromrif #18084 + Obsidian Coldain Insignia Ring #30268 | [L128 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L128) \[mission\] · delicate, families, invasion, closure, mission · gratitude, trade • Faction Coldain #406 25 • Faction Dain Frostreaver IV #405 6 • Faction Kromzek #448 -2 • Faction Kromrif #419 -12 • QuestReward Mithril Coldain Insignia Ring #30162 · XP 6000 · coin 0c 0s 0g 0p |
| event\_trade · 138 | Note from Corbin #1047 | [L139 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L139) \[ready\] · Prepare, transgressions, glorious, yourself, against, helpful · gratitude, trade · variable • Faction Coldain #406 25 • Faction Dain Frostreaver IV #405 6 • Faction Kromzek #448 -2 • Faction Kromrif #419 -12 • QuestReward Adamantium Coldain Insignia Ring #30163 · XP 7000 · coin 0c 0s 0g 0p |
| event\_trade · 149 | Adamantium Coldain Insignia Ring #30163 | [L150 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L150) Gloradin, Brell, immediately, return · request • Faction Coldain #406 15 • Faction Dain Frostreaver IV #405 3 • Faction Kromzek #448 -1 • Faction Kromrif #419 -7 • QuestReward Marching Orders #1093 · XP 3500 · coin 0c 0s 0g 0p |
| event\_trade · 160 | Chief Ry\`Gorrs Head #1092 | [L161 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garadain_Glacierbane.lua#L161) Dain, Coldain, Seneschal, Farewell, couldn't, defeated, pleasure, knowing, ry'gorr · request, standing · variable • Faction Coldain #406 35 • Faction Dain Frostreaver IV #405 8 • Faction Kromzek #448 -3 • Faction Kromrif #419 -17 • QuestReward Velium Coldain Insignia Ring #30164 · XP 8000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00818

**Garath the Trader** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Garath_the_Trader.lua)

NPC candidates 116136

**Inputs** · hail / weapon / monk / knight

Source text matches [T00676](../../zones/eastwastes/t-eastwastes.md#t00676). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00819

**Gloradin Coldheart** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Gloradin_Coldheart.lua)

NPC candidates 116169

Source text matches [T00677](../../zones/eastwastes/t-eastwastes.md#t00677). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00820

**Korrigain** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Korrigain.lua)

NPC candidates 116024

**Inputs** · hail

Source text matches [T00678](../../zones/eastwastes/t-eastwastes.md#t00678). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00821

**Kromrif Death Squad** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Kromrif_Death_Squad.lua)

NPC candidates 116014

Source text matches [T00679](../../zones/eastwastes/t-eastwastes.md#t00679). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00822

**Kromrif Guard** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Kromrif_Guard.lua)

NPC candidates 116031

Source text matches [T00680](../../zones/eastwastes/t-eastwastes.md#t00680). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00823

**Nelef the Trader** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Nelef_the_Trader.lua)

NPC candidates 116121

**Inputs** · hail / traversed the cold / proof / prismatic power

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Nelef_the_Trader.lua#L3) \[traversed the cold / prismatic power\] · imagination, prismatic, traversed, forsaken, sleeping · question |
| event\_say · 4 | e.message:findi("traversed the cold") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Nelef_the_Trader.lua#L5) \[proof\] · Aha, adventurer, privelege, skeptical, intrepid, wretched |
| event\_say · 6 | e.message:findi("proof") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Nelef_the_Trader.lua#L7) interested, prismatic, provide, trinket, dragon · question |
| event\_say · 8 | e.message:findi("prismatic power") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Nelef_the_Trader.lua#L9) adventurers, destroyed, prismatic, entrance, released · request |
| event\_trade · 16 | Essence Lens #2698 | QuestReward Sleeper's Key #27265 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18 | Essence Mace #2699 | QuestReward Sleeper's Key #27265 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Essence Blade #2700 | QuestReward Sleeper's Key #27265 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Essence Pearl #2748 | QuestReward Sleeper's Key #27265 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Essence Ring #2842 | QuestReward Sleeper's Key #27265 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00809

**Peffin Ambersnow** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Peffin_Ambersnow.lua)

NPC candidates 116107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 265000 |
| event\_combat · 6 | e.joined | [L7 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Peffin_Ambersnow.lua#L7) Kromrif, outlander, enjoy, steel, taste, ends · hunt |
| event\_timer · - | — | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23Peffin_Ambersnow.lua#L17) protection, cowards, friends, fled, seem · gratitude |
| event\_timer · - | — | depop\_all 116040 |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | depop\_all 116040 |
| event\_death\_complete · - | — | depop\_all 116182 |

## Q00824

**Peffin Ambersnow** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Peffin_Ambersnow.lua)

NPC candidates 116107

**Inputs** · hail / murdrick / berradin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Peffin_Ambersnow.lua#L3) Umm, Brelll, Kromrif, torture, bloody, you've, repay, saved · gratitude, greeting, question |
| event\_say · 4 | e.message:findi("murdrick") | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Peffin_Ambersnow.lua#L5) Ehh, Mur, stammers, looks · standing, question |
| event\_say · 6 | e.message:findi("berradin") | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Peffin_Ambersnow.lua#L7) Hmm, Berradin, Sorry, heard, paler, usual, goes, i've · question |
| event\_trade · 14 | Letter to Peffin #18171 | QuestReward none · XP 5000 · coin 0c 0s 0g 0p • PeffinCampFire PeffinCampFire e • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| PeffinCampFire · - | — | depop\_all 116040 |
| PeffinCampFire · - | — | depop\_all 116182 |
| PeffinCampFire · - | — | unique\_spawn #Peffin\_Ambersnow · 116038, 0, 0, 3413, -1742, 143, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3411, -1768, 155, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3382, -1754, 155, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3383, -1740, 155, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3382, -1719, 155, 194 |
| PeffinCampFire · - | — | spawn2 #Kromrif\_Elite · 116040, 0, 0, 3410, -1710, 155, 194 |
| PeffinCampFire · - | — | spawn2 Kromrif\_Elite · 116182, 0, 0, 3323, -1557, 173, 47 |
| PeffinCampFire · - | — | spawn2 Kromrif\_Elite · 116182, 0, 0, 3370, -1564, 173, 34 |
| PeffinCampFire · - | — | spawn2 Kromrif\_Elite · 116182, 0, 0, 3375, -1616, 173, 23 |

## Q00831

**ringeight** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringeight.lua)

NPC candidates 116064, 116067, 116043, 116042, 116049, 116047, 116046, 116045, 116068, 116056, 116054, 116066, 116057, 116050, 116053, 116051

Source text matches [T00688](../../zones/eastwastes/t-eastwastes.md#t00688). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00832

**ringfive** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringfive.lua)

NPC candidates 116020, 116021, 116022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ScarbrowSpawn · - | — | set\_timer "gogo", 1000 |
| oracleSpawn · - | — | set\_timer "gogo", 20000 |
| invaderSpawn · - | — | set\_timer "gogo", 15000 |
| ScarbrowTimer · 19 | e.timer == "gogo" | move\_to -350, -2653, 174, 0, true • stop\_timer "gogo" |
| ScarbrowTimer · 23 | e.timer == "depop" | depop • stop\_timer "depop" |
| oracleTimer · 30 | e.timer == "gogo" | move\_to -346, -2630, 172, 0, true • move\_to -409, -2670, 179, 0, true • stop\_timer "gogo" |
| oracleTimer · 34 | e.timer == "depop" | depop |
| invaderTimer · 40 | e.timer == "gogo" | move\_to -391, -2623, 176, 0, true • move\_to -374, -2664, 176, 0, true • move\_to -407, -2647, 178, 0, true • stop\_timer "gogo" |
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

## Q00833

**ringfour** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringfour.lua)

NPC candidates 116005, 116018, 116019

**Inputs** · hail / help

Source text matches [T00690](../../zones/eastwastes/t-eastwastes.md#t00690). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00834

**ringseven** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringseven.lua)

NPC candidates 116034, 116029, 116129, 116030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CorbinWaypoint · 3 | e.wp == 2 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringseven.lua#L4) Almost, further |
| CorbinWaypoint · 5 | e.wp == 3 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringseven.lua#L6) somehow, handle, tipped, looks, hope • spawn2 Commander\_Bahreck · 116029, 18, 0, -2366, -428, 205, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -2364, -448, 205, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -2392, -436, 205, 0 • spawn2 Kromrif\_Soldier · 116129, 19, 0, -1756, -951, 220, 0 • spawn2 Kromrif\_Soldier · 116129, 19, 0, -1780, -935, 220, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -1808, -952, 215, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -1512, -244, 186, 0 • spawn2 Ry\`Gorr\_Basher · 116030, 19, 0, -1487, -262, 188, 0 |
| CorbinWaypoint · 15 | e.wp == 5 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringseven.lua#L16) tougher, credit, friend, given, camp |
| CorbinWaypoint · 17 | e.wp == 6 | unique\_spawn #Dobbin\_Crossaxe · 116035, 0, 0, -3188, -574, 158, 62 |
| CorbinWaypoint · 19 | e.wp == 7 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringseven.lua#L20) certain, escaped, friends, death, saved · conflict |
| CorbinWaypoint · 19>21 | e.wp == 7 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116035) | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringseven.lua#L22) Dain, pleased, thought, late |
| CorbinWaypoint · 24>25 | e.wp == 8 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116035) | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringseven.lua#L26) Mithril, gratitude, friend, ring, show |
| CommanderSpawn · - | — | set\_timer "depop\_commander", 3600000 |
| CommanderTimer · 37 | e.timer == "depop\_commander" | depop |
| SoldierSpawn · - | — | set\_timer "depop\_soldier", 3600000 |
| SoldierTimer · 58 | e.timer == "depop\_soldier" | depop |
| BasherSpawn · - | — | set\_timer "depop\_basher", 3600000 |
| BasherTimer · 80 | e.timer == "depop\_basher" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.waypoint\_arrive 116034 CorbinWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.spawn 116029 CommanderSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.spawn 116129 SoldierSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.spawn 116030 BasherSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.waypoint\_arrive 116029 CommanderWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.timer 116029 CommanderTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.combat 116029 CommanderCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.waypoint\_arrive 116129 SoldierWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.timer 116129 SoldierTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.combat 116129 SoldierCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.waypoint\_arrive 116030 BasherWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.timer 116030 BasherTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ringseven" Event.combat 116030 BasherCombat |

## Q00835

**ringsix** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/ringsix.lua)

NPC candidates 116534, 116026, 116027

Source text matches [T00692](../../zones/eastwastes/t-eastwastes.md#t00692). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00836

**rodrick** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/encounters/rodrick.lua)

NPC candidates 116025, 116141

Source text matches [T00693](../../zones/eastwastes/t-eastwastes.md#t00693). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00837

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/script_init.lua)

Source text matches [T00694](../../zones/eastwastes/t-eastwastes.md#t00694). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00825

**Tain Hammerfrost** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Tain_Hammerfrost.lua)

NPC candidates 116005

Source text matches [T00682](../../zones/eastwastes/t-eastwastes.md#t00682). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00826

**Tanik Greskil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Tanik_Greskil.lua)

NPC candidates 116010

**Inputs** · hail / help / velium vapor

Source text matches [T00683](../../zones/eastwastes/t-eastwastes.md#t00683). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00827

**Warden Bruke** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/Warden_Bruke.lua)

NPC candidates 116028

Source text matches [T00684](../../zones/eastwastes/t-eastwastes.md#t00684). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00828

**You have** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/You_have.lua)

NPC candidates 116565

Source text matches [T00685](../../zones/eastwastes/t-eastwastes.md#t00685). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00810

**You stumble** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastwastes/%23You_stumble.lua)

NPC candidates 116558

Source text matches [T00669](../../zones/eastwastes/t-eastwastes.md#t00669). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

