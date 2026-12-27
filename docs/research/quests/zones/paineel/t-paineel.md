# Paineel · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Antus Shelbra](#t02751) · [Atdehim Sqonci](#t02752) · [Auhrik Siet-ka](#t02753) · [avatar of dread](#t02813) · [avatar of terror](#t02814) · [Azzar Habbib](#t02754) · [Brettas Norval](#t02755) · [Coriante Verisue](#t02756) · [Dannis Faleet](#t02757) · [Danus Kelmun](#t02758) · [Davorre Bloodthorn](#t02759) · [Derena Leflor](#t02760) · [Dilche Orlezcha](#t02761) · [Dovan Sires](#t02762) · [Duriek Bloodpool](#t02763) · [Dzan Amo](#t02764) · [Elia Athrex](#t02765) · [Ernax the Scholar](#t02766) · [Evus Doracmal](#t02767) · [Faratain](#t02768) · [Geomar Hapera](#t02769) · [Gerot Kastane](#t02770) · [Gorng Alusnein](#t02771) · [Guard Heridion](#t02772) · [Guard Korlack](#t02773) · [Guard Lecknar](#t02774) · [Guard Menbuknar](#t02775) · [Henly Nictropus](#t02776) · [Iva Tersala](#t02777) · [Keeshla Levlora](#t02778) · [Keletha Nightweaver](#t02779) · [Kelkarn](#t02780) · [Kilevra Natasu](#t02781) · [Leovre Kieqmarn](#t02782) · [Librarian Kesler](#t02783) · [library assistant](#t02815) · [Linnleu Brackmar](#t02784) · [Lolenton](#t02785) · [Mandaril Dark Knife](#t02786) · [Marsa Folor](#t02787) · [Miadera Shadowfyre](#t02788) · [Nadara Reloclen](#t02789) · [Nedorl Ipabrun](#t02790) · [Nivold Predd](#t02791) · [Noclin Saah](#t02792) · [Pardas Nalue](#t02793) · [Rallia Hapera](#t02794) · [Royal Guard Lilkus](#t02795) · [Royal Guard Sheltuin](#t02796) · [Sadorno Chomosh](#t02797) · [Sejako Mujan](#t02798) · [Sern Adolia](#t02799) · [Sheras Milaku](#t02800) · [Shevra Kollintar](#t02801) · [Shwara Volerno](#t02802) · [Soulbinder Tomas](#t02803) · [Talloth Vara](#t02804) · [Taralani Rahnta](#t02805) · [Taria Clayspinner](#t02806) · [Tatalros the Cruel](#t02807) · [Tentus Brackmar](#t02808) · [Tormented Soul](#t02809) · [Velana Kelmuza](#t02810) · [Winnla Crestus](#t02811) · [Yvonne Ani](#t02812)

## T02751

**Antus Shelbra** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Antus_Shelbra.lua)

NPC candidates 75089

**Inputs** · hail / much to learn / experienced heretic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Antus_Shelbra.lua#L3) \[experienced heretic / much to learn\] · experienced, searching, yourself, heretic, judge · greeting, question · variable |
| event\_say · 4 | e.message:findi("much to learn") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Antus_Shelbra.lua#L5) Erudite, Toxxulia, Aglthin, Dasmore, Cazic, Thule, Lord, Fear, Slay, cazic-thule, practices, stripped, decreed, fishing · request, hunt · variable |
| event\_say · 6 | e.message:findi("experienced heretic") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Antus_Shelbra.lua#L7) Excellent, Kerra, Ridge, Kirran, Mirrah, Hand, Hahaha, information, particular, encourage, providing, aspects · request · variable • SummonCursorItem A Smelly Sealed Bag #9968 |
| event\_trade · 14 | Aglthin's Fishing Pole #9969 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Antus_Shelbra.lua#L15) See source • Faction Heretics #265 3 • Faction Gate Callers #254 -3 • Faction Deepwater Knights #242 -3 • Faction Craftkeepers #231 -3 • Faction Crimson Hands #233 -3 • QuestReward Staff of the Abattoir Initiate #13697 · XP 500 · coin 4c 8s 4g 0p |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 0 and Karran's Head #9967 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Antus_Shelbra.lua#L23) Cazic, Thule, appreciation, cazic-thule, cooperative, glorious, change · request • Faction Heretics #265 5 • Faction Gate Callers #254 -5 • Faction Deepwater Knights #242 -5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • QuestReward none · XP 1000 · coin 2c 8s 2g 2p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02752

**Atdehim Sqonci** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Atdehim_Sqonci.lua)

NPC candidates 75019

**Inputs** · hail / rituals of fear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -100 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Atdehim_Sqonci.lua#L4) \[rituals of fear\] · Within, instructor, harness, rituals, student, temple · greeting |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -100 → e.message:findi("rituals of fear") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Atdehim_Sqonci.lua#L6) Odus, Kerran, Cazic, Thule, Fetch, cazic-thule, inhabitants, components, priestess, disciple · request, gratitude, question |
| event\_say · 8 | otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Atdehim_Sqonci.lua#L9) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 16 | player:GetFactionValue(NPC) \>= -100 and Kerran Doll #13716 + Ichor #16989 + Initiate Symbol of Cazic Thule #1437 + Giant Snake Fang #7005 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Atdehim_Sqonci.lua#L17) Excellent, Cazic, Thule, yourself, proving, worthy, serve, work · standing · variable • QuestReward Disciple Symbol of Cazic Thule #1438 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02753

**Auhrik Siet-ka** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Auhrik_Siet-ka.lua)

NPC candidates 75090

**Inputs** · understand common

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("understand common") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Auhrik_Siet-ka.lua#L5) Snake, Haha, carefully, mistaken, codfish, hanging, staring · request • SummonCursorItem Small Sealable Bag #17802 |
| event\_trade · 13 | A Rolled Up Note #14041 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Auhrik_Siet-ka.lua#L14) \[understand common\] · Haha, understand, common, forgot, giving, rats · question |
| event\_trade · 15 | Small Sealed Bag #12993 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Auhrik_Siet-ka.lua#L16) Off, services, fragile, studies, suppose, little · gratitude, standing, question • Faction Heretics #265 5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • QuestReward none · XP 2000 · coin 8c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02813

**avatar of dread** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/avatar_of_dread.lua)

NPC candidates 48391, 75194

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "shout", 17000 |
| event\_timer · 11 | count | [L12 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/avatar_of_dread.lua#L12) Grrrraaaaarrrrrg, Lord, Cazic, Thule, cazic-thule, permeates, faithful, stench, forge |
| event\_timer · 14 | count == 10 | depop |
| event\_trade · 22 | Mundane Shield #14105 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/avatar_of_dread.lua#L23) Wear, Lord, Cazic, Thule, cazic-thule, services, essence, imbued, shield • Faction Heretics #265 50 • Faction Deepwater Knights #242 -50 • Faction Gate Callers #254 -50 • Faction Craftkeepers #231 -50 • Faction Crimson Hands #233 -50 • QuestReward Dread Forged Shield #14107 · XP 1000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02814

**avatar of terror** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/avatar_of_terror.lua)

NPC candidates 48393, 75195

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "shout", 17000 |
| event\_timer · 11 | count | [L12 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/avatar_of_terror.lua#L12) Grrrraaaaarrrrrg, Lord, Cazic, Thule, cazic-thule, permeates, faithful, stench, forge |
| event\_timer · 14 | count == 10 | depop |
| event\_trade · 22 | Mundane Mask #14106 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/avatar_of_terror.lua#L23) Wear, Lord, Cazic, Thule, cazic-thule, devotion, crafted, essence, grant • Faction Heretics #265 50 • Faction Deepwater Knights #242 -50 • Faction Gate Callers #254 -50 • Faction Craftkeepers #231 -50 • Faction Crimson Hands #233 -50 • QuestReward Terror Forged Mask #14108 · XP 5000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02754

**Azzar Habbib** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Azzar_Habbib.lua)

NPC candidates 75011

**Inputs** · hail / other tasks / hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Azzar_Habbib.lua#L3) conversation, favorite, gigantic, night, quite |
| event\_say · 4 | e.message:findi("other tasks") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Azzar_Habbib.lua#L5) components, necessary, dreadful, personal, feared · request, trade |
| event\_say · 6 | e.message:findi("hat") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Azzar_Habbib.lua#L7) Cazic, Thule, marvelous, textiles, divine, finest, imbued |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Azzar_Habbib.lua#L13) components, necessary |
| event\_trade · 15 | Azzar's Dreadful Hat #1528 | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Azzar_Habbib.lua#L16) \[other tasks\] · astonishment, further, reward, found, gasps · gratitude, question • Faction Heretics #265 5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • QuestReward Black Lace Sash #1530 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 23 | Bear Paw's Pelt #19076 + Gold Thread #12096 + Imbued Amber #22502 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Azzar_Habbib.lua#L24) dreadful, promised • Faction Heretics #265 5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • QuestReward Dreadful Cap #1529 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02755

**Brettas Norval** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Brettas_Norval.lua)

NPC candidates 75106

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Brettas_Norval.lua#L3) thought, browse, clink, coins, heard · greeting · variable |

## T02756

**Coriante Verisue** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Coriante_Verisue.lua)

NPC candidates 75091

**Inputs** · hail / miragul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Coriante_Verisue.lua#L4) \[Miragul\] · Miragul, gathering, performed, ancestor, harness, outside · request, gratitude, greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Coriante_Verisue.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("miragul") → player:GetFactionValue(NPC) \>= -100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Coriante_Verisue.lua#L10) Miragul, Dark, Truth, High, Man, Hole, treacherous, necromancy, heritage, creator, founder · question |
| event\_say · 8>11 | e.message:findi("miragul") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Coriante_Verisue.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Coriante_Verisue.lua#L19) reliability, required, receive, expect, future · request, gratitude |
| event\_trade · 21 | Dark Truth Guild Note #18018 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Coriante_Verisue.lua#L22) Dark, Truth, welcomed, yourself, learn, prove, young • Faction Heretics #265 100 • Faction Deepwater Knights #242 -100 • Faction Gate Callers #254 -100 • Faction Craftkeepers #231 -100 • Faction Crimson Hands #233 -100 • QuestReward Dirt Soiled Robe\* #13551 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= -100 and Bat Wing #13068 + Bat Wing #13068 + Snake Fang #13067 + Snake Fang #13067 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Coriante_Verisue.lua#L30) Maintain, Dark, Truth, diligence, acolyte, quickly, secrets, duties • Faction Heretics #265 2 • Faction Craftkeepers #231 -2 • Faction Crimson Hands #233 -2 • Faction Deepwater Knights #242 -2 • Faction Gate Callers #254 -2 • QuestReward pool Spell: Cavorting Bones #15338 \| Spell: Locate Corpse #15342 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02757

**Dannis Faleet** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dannis_Faleet.lua)

NPC candidates 75078

**Inputs** · hail / charges / people

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dannis_Faleet.lua#L3) \[charges and accusations\] · Fortune's, Fancy, accusations, beautiful, obviously, against, charges · greeting · variable |
| event\_say · 4 | e.message:findi("charges") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dannis_Faleet.lua#L5) \[people\] · Bah, shortchange, replacing, residents, precious, services |
| event\_say · 6 | e.message:findi("people") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dannis_Faleet.lua#L7) Between, citizens, required, jeweler, service, houses |

## T02758

**Danus Kelmun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Danus_Kelmun.lua)

NPC candidates 75088

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Danus_Kelmun.lua#L3) Scrolls, quickly, talking, stand, mind |

## T02759

**Davorre Bloodthorn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua)

NPC candidates 75110

**Inputs** · hail / neonate / pathetic cowardice / experienced / willing to assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L7) \[experienced / neonate\] · experienced, neonate, within, craft, worth · greeting, question |
| event\_say · 5>8 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L9) dedication, discuss, matters, cause, prove |
| event\_say · 5>10 | e.message:findi("hail") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L11) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 13>14 | e.message:findi("neonate") → player:GetFactionValue(NPC) \>= 100 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L15) \[make use of your pathetic cowardice\] · cowardice, pathetic, child, task · question |
| event\_say · 13>16 | e.message:findi("neonate") → player:GetFactionValue(NPC) \>= -0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L17) dedication, discuss, matters, cause, prove |
| event\_say · 13>18 | e.message:findi("neonate") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L19) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 21>22 | e.message:findi("pathetic cowardice") → player:GetFactionValue(NPC) \>= 100 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L23) Auhrik, Siet, illegible, yourself, clarify, rotting, writing · request, standing • SummonCursorItem A Rolled Up Note #14041 |
| event\_say · 21>25 | e.message:findi("pathetic cowardice") → player:GetFactionValue(NPC) \>= -0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L26) dedication, discuss, matters, cause, prove |
| event\_say · 21>27 | e.message:findi("pathetic cowardice") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L28) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 30>31 | e.message:findi("experienced") → player:GetFactionValue(NPC) \>= 100 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L32) \[willing to assist\] · Ahhhh, Ordinarily, confidence, commended, important, approach, willing · standing, question |
| event\_say · 30>33 | e.message:findi("experienced") → player:GetFactionValue(NPC) \>= -0 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L34) dedication, discuss, matters, cause, prove |
| event\_say · 30>35 | e.message:findi("experienced") → otherwise | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L36) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 38>39 | e.message:findi("willing to assist") → player:GetFactionValue(NPC) \>= 100 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L40) Deliver, Veisha, Fathomwalker, Toxxulia, Forest, Erudin's, patrolling, delusions, grandeur, yourself, clouded · request, directions, standing • SummonCursorItem Rolled up Note #12998 |
| event\_say · 38>42 | e.message:findi("willing to assist") → player:GetFactionValue(NPC) \>= -0 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L43) dedication, discuss, matters, cause, prove |
| event\_say · 38>44 | e.message:findi("willing to assist") → otherwise | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L45) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 52 | player:GetFactionValue(NPC) \>= 100 and Veisha's Engagement Ring #12997 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L53) forgotten, already, another, nothing, passed · request, directions • Faction Heretics #265 5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 60 | player:GetFactionValue(NPC) \>= 100 and Phaeril Nightshire's Head #12996 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L61) Apparently, Odus, Veisha, complete, pathetic, wretches, deliver, drifted · request • Faction Heretics #265 5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • QuestReward A Locked Chest #12995 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 68 | player:GetFactionValue(NPC) \>= 100 and Veisha Fathomwalker's Head #12994 | [L69 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Davorre_Bloodthorn.lua#L69) satisfied, yourself, revenge, severed, longer · gratitude, standing • Faction Heretics #265 20 • Faction Deepwater Knights #242 -20 • Faction Gate Callers #254 -20 • Faction Craftkeepers #231 -20 • Faction Crimson Hands #233 -20 • QuestReward Battle Worn Halberd #5526 · XP 6000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02760

**Derena Leflor** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Derena_Leflor.lua)

NPC candidates 75039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | e.wp == 28 | DoAnim 36 |

## T02761

**Dilche Orlezcha** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dilche_Orlezcha.lua)

NPC candidates 75105

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dilche_Orlezcha.lua#L3) Feel, adventurer, selection, powerful, enemies, weapons · greeting |

## T02762

**Dovan Sires** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dovan_Sires.lua)

NPC candidates 75108

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dovan_Sires.lua#L3) Hrm, Buy, alone, leave · trade, standing, question |

## T02763

**Duriek Bloodpool** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Duriek_Bloodpool.lua)

NPC candidates 75003

**Inputs** · apprentice / replace him / searching / items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \< 7 → e.message:findi("apprentice") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Duriek_Bloodpool.lua#L5) Had, Though, Feel, abilities, associate, doubtless, potential, replacing · gratitude |
| event\_say · 3>6 | player:GetFaction(NPC) \< 7 → e.message:findi("replace him") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Duriek_Bloodpool.lua#L7) Hmm, interested, important, hesitate, instruct, essence · request, standing |
| event\_say · 3>8 | player:GetFaction(NPC) \< 7 → e.message:findi("searching") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Duriek_Bloodpool.lua#L9) Recover, Ghoulbane, somewhere, uncovered, certain, corrupt, history · request · variable |
| event\_say · 3>10 | player:GetFaction(NPC) \< 7 → e.message:findi("items") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Duriek_Bloodpool.lua#L11) Ghoulbane, Soul, Leech, Blade, Abrogation, Decrepit, Sheath, Alas, Norrath, throughout, greatest, powerful, ability, collect · request, directions · variable |
| event\_trade · 20 | Letter to Duriek #18099 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Duriek_Bloodpool.lua#L21) Neriak, substantial, unfortunate, apprentice, otherwise, suspected · request, conflict • Faction Truespirit #404 3 • QuestReward none · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Cough Elixir #14365 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Duriek_Bloodpool.lua#L25) Ghoulbane, understanding, enchantments, manipulating, apprentice, collecting · gratitude • Faction Truespirit #404 3 |
| event\_trade · 27 | Dusty Tome #14382 | [L28 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Duriek_Bloodpool.lua#L28) You've, Duriek, underestimated, astonishment, previously, muttering, searching • Faction Truespirit #404 3 |
| event\_trade · 30>31 | charfaction \>= -83 → Ghoulbane #5403 + Soul Leech, Dark Sword of Blood #11609 + Blade of Abrogation #5430 + Decrepit Sheath #14366 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Duriek_Bloodpool.lua#L32) Ghoulbane, Duriek's, Duriek, Norrath, Lhranc, Farewell, unleashing, collapses, corrupted, intensely, retrieved · directions · variable • Faction Truespirit #404 3 • QuestReward Corrupted Ghoulbane #14367 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02764

**Dzan Amo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dzan_Amo.lua)

NPC candidates 75018

**Inputs** · hail / service

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= -100 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dzan_Amo.lua#L4) \[service\] · Tabernacle, Terror, control, service, welcome, fear · greeting |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= -100 → e.message:findi("service") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dzan_Amo.lua#L6) experimentation, creatures, fetched, outside, beetle · request |
| event\_say · 8 | otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dzan_Amo.lua#L9) Begone, Infidels, Cazic, Thule, cazic-thule, faithful, among, place · standing |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dzan_Amo.lua#L15) infected, require, livers, fewer, four |
| event\_trade · 17 | Bat Fur #13069 + Bat Fur #13069 + Fire Beetle Leg #13250 + Fire Beetle Leg #13250 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Dzan_Amo.lua#L18) principles, studies, assist, terror, young • Faction Heretics #265 5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • QuestReward Spell: Spook the Dead #15209 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02765

**Elia Athrex** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Elia_Athrex.lua)

NPC candidates 75020

**Inputs** · hail / cold / suffering

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "souls", 3100000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Elia_Athrex.lua#L6) Always, stench, death, souls, cold · directions, conflict |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Elia_Athrex.lua#L11) oh-so-delightfully, perfumed, breath, merely, grace · greeting, question |
| event\_say · 12 | e.message:findi("cold") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Elia_Athrex.lua#L13) Bah, Azrax, Soulstealer's, Binding, suffering, chilling, stealing, crueler, eternal · question |
| event\_say · 14 | e.message:findi("suffering") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Elia_Athrex.lua#L15) wouldn't, suffer, chill, spine, wish |

## T02766

**Ernax the Scholar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Ernax_the_Scholar.lua)

NPC candidates 75029

**Inputs** · hail / matter of.\* soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Ernax_the_Scholar.lua#L3) interesting, studying, devices, several, storage · greeting, standing |
| event\_say · 4 | e.message:findi("matter of.\* soul") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Ernax_the_Scholar.lua#L5) Hmmm, That's, Azrax's, instructions, finished, scribing, another, reading · request, conflict, question • SummonCursorItem Tattered Book #18956 |
| event\_trade · 13 | Tattered Book #18956 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Ernax_the_Scholar.lua#L14) painless, painful, warning, follow, wishes · warning, conflict • QuestReward Soul Trap #17803 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02767

**Evus Doracmal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Evus_Doracmal.lua)

NPC candidates 75097

**Inputs** · hail / other idol

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Evus_Doracmal.lua#L3) \[other idols\] · Taria, Lord, Fear, statuettes, depicting, creation, already, dabbles · question · variable |
| event\_say · 4 | e.message:findi("other idol") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Evus_Doracmal.lua#L5) Tunare, Iva, Bakery, representation, commissioned, downright, strange, always |

## T02768

**Faratain** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua)

NPC candidates 75046

**Inputs** · hail / armament / task / greaves / helm / boot / bracer / breastplate / gauntlet / vambrace

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L4) \[armaments\] · Salutations, Fell, Blade, Shadow, Knight, armaments, crafting, chamber, fitting, assist · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armament") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L6) \[task / fell blade helm / fell blade bracer / fell blade gauntlets / fell blade boots / fell blade vambraces / fell blade greaves / fell blade breastplate\] · Mail, Assembly, Kit, Fell, Blade, Armor, breastplate, construct, depending, gauntlets, important · request, question • SummonCursorItem Mail Assembly Kit #17124 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("task") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L9) \[Clan Kolbok\] · Clan, Kolbok, Kobold, Warrens, Paineel, blacksmiths, intricacies, traditional, techniques, traditions · request, directions |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L11) Fell, Greaves, Water, Flask, Crude, Mold, Bronze, Intact, Kobold, Pelts, Calcified, Tibia, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L14) Fell, Helm, Water, Flask, Crude, Mold, Bronze, Ruined, Kobold, Pelt, Calcified, Skull, Mail, Assembly • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L17) Fell, Boots, Water, Flask, Boot, Mold, Crude, Bronze, Ruined, Kobold, Pelts, Calcified, Foot, Bones • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L20) Fell, Bracer, Water, Flask, Crude, Mold, Bronze, Ruined, Kobold, Pelt, Calcified, Ulna, Bone, Mail • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L23) Fell, Breastplate, Water, Flask, Crude, Mold, Bronze, Pristine, Kobold, Pelt, Mail, Assembly, Kit, calcified • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L26) Fell, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Bronze, Ruined, Kobold, Pelt, Calcified, Finger, Bones • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("vambrace") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L29) Fell, Vambraces, Water, Flask, Crude, Vambrace, Mold, Bronze, Intact, Kobold, Pelt, Calcified, Humerus, Bones • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 32>33 | otherwise → e.message:findi("hail") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L34) Salutations, chamber, crafts, forges, pursue, within · variable |
| event\_trade · 42 | Clan Kolbok Blacksmith Traditions #20421 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L43) Dull, Fell, Blade, Cutlass, Sharp, Large, Briar, Snake, Skin, Petrified, Eyeball, immediately, sharpening, translated · request, gratitude · variable • Faction Heretics #265 5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • QuestReward Dull Fell Blade Cutlass #20403 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 50 | Sharp Fell Blade Cutlass #20404 + Large Briar Snake Skin #20355 + Petrified Eyeball #20402 | [L51 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Faratain.lua#L51) Faratain, Fell, Blade, Cutlass, Cazic, Thule, shimmering, petrified, substance, fashions, polishes • QuestReward Fell Blade Cutlass #20416 · XP 0 · coin 0c 0s 0g 0p |

## T02769

**Geomar Hapera** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Geomar_Hapera.lua)

NPC candidates 75080

**Inputs** · hail / old paineel / had

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Geomar_Hapera.lua#L3) Matter, Old, Paineel, everything, themselves, anywhere, supplied, moments · greeting |
| event\_say · 4 | e.message:findi("old paineel") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Geomar_Hapera.lua#L5) elementals, destroyed, forgotten, sometimes, hordes |
| event\_say · 6 | e.message:findi("had") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Geomar_Hapera.lua#L7) Hole, Toxxulia, Hah, actually, remember, splendor, forever, imagine · question |

## T02770

**Gerot Kastane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Gerot_Kastane.lua)

NPC candidates 75004

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and player:GetFactionValue(NPC) \>= -83 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Gerot_Kastane.lua#L5) Head, Valiant, Its, Light, construction, abomination, centuries, materials, creation · variable |
| event\_trade · 12 | Seal of Kastane #14375 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Gerot_Kastane.lua#L13) Innoruuk, Quickly, Marl, maddened, perverse, prophecy, stopping, brother · request • Faction Truespirit #404 3 • QuestReward Note to Marl #14376 |
| event\_trade · 16 | player:GetFactionValue(NPC) \>= -72 and Head of Glohnor #14378 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Gerot_Kastane.lua#L17) Innoruuk, enemies, travels, curse, dark • Faction Truespirit #404 3 • QuestReward Head of the Valiant #14369 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02771

**Gorng Alusnein** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Gorng_Alusnein.lua)

NPC candidates 75103

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Gorng_Alusnein.lua#L3) Iva, careful, waiting, happen, lately, rather · warning, greeting |

## T02772

**Guard Heridion** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Heridion.lua)

NPC candidates 75048

**Inputs** · hail / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 100 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Heridion.lua#L4) \[keyz\] · Uggg, Rrrrrrr, needz, keyz · question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 100 → e.message:findi("key") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Heridion.lua#L6) Uggggg, keyz • SummonCursorItem Bone Crafted Key #6378 |
| event\_say · 9 | player:GetFactionValue(NPC) \>= -0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Heridion.lua#L10) dedication, discuss, matters, cause, prove |
| event\_say · 11 | otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Heridion.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T02773

**Guard Korlack** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Korlack.lua)

NPC candidates 75041

**Inputs** · hail / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 100 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Korlack.lua#L4) \[keyz\] · Uggg, Rrrrrrr, needz, keyz · question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 100 → e.message:findi("key") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Korlack.lua#L6) Uggggg, keyz • SummonCursorItem Bone Crafted Key #6378 |
| event\_say · 9 | player:GetFactionValue(NPC) \>= -0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Korlack.lua#L10) dedication, discuss, matters, cause, prove |
| event\_say · 11 | otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Korlack.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T02774

**Guard Lecknar** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Lecknar.lua)

NPC candidates 75040

**Inputs** · hail / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 100 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Lecknar.lua#L4) \[keyz\] · Uggg, Rrrrrrr, needz, keyz · question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 100 → e.message:findi("key") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Lecknar.lua#L6) Uggggg, keyz • SummonCursorItem Bone Crafted Key #6378 |
| event\_say · 9 | player:GetFactionValue(NPC) \>= -0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Lecknar.lua#L10) dedication, discuss, matters, cause, prove |
| event\_say · 11 | otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Lecknar.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T02775

**Guard Menbuknar** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Menbuknar.lua)

NPC candidates 75047

**Inputs** · hail / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 100 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Menbuknar.lua#L4) \[keyz\] · Uggg, Rrrrrrr, needz, keyz · question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 100 → e.message:findi("key") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Menbuknar.lua#L6) Uggggg, keyz • SummonCursorItem Bone Crafted Key #6378 |
| event\_say · 9 | player:GetFactionValue(NPC) \>= -0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Menbuknar.lua#L10) dedication, discuss, matters, cause, prove |
| event\_say · 11 | otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Guard_Menbuknar.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T02776

**Henly Nictropus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Henly_Nictropus.lua)

NPC candidates 75113

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Henly_Nictropus.lua#L3) Dark, Truth, Kingdoms, Buy, principalities, mouthpieces, propaganda, current, reports · directions, trade |

## T02777

**Iva Tersala** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Iva_Tersala.lua)

NPC candidates 75104

**Inputs** · hail / tunare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Iva_Tersala.lua#L3) Paineel, cooking, finest, baked, goods, best · greeting · variable |
| event\_say · 4 | e.message:findi("tunare") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Iva_Tersala.lua#L5) Hush, Paineel, Cazic, Thule, Speak, cazic-thule, followers, citizens, devout, invoke · conflict |

## T02778

**Keeshla Levlora** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Keeshla_Levlora.lua)

NPC candidates 75044

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Keeshla_Levlora.lua#L3) Keeshla, Levlora, Cazic, Thule, practitioner, cazic-thule, necromancer, beautiful, resident · greeting · variable |

## T02779

**Keletha Nightweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Keletha_Nightweaver.lua)

NPC candidates 75083

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Keletha_Nightweaver.lua#L3) Interested, research, pursuit, several, tomes · greeting, question · variable |
| event\_trade · 10 | Envelope with dust sample #1774 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Keletha_Nightweaver.lua#L11) Royal, Guards, Permafrost, Iron, Cold, Miragul, properties, primitive, substance, chuckles, cultures · question • QuestReward Heretic's Report #1775 · XP 137180 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02780

**Kelkarn** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Kelkarn.lua)

NPC candidates 75094

See the source for control flow or shared behavior.

## T02781

**Kilevra Natasu** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Kilevra_Natasu.lua)

NPC candidates 75087

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Kilevra_Natasu.lua#L3) Danus, further, suggest, breath, spoken, waste · question |

## T02782

**Leovre Kieqmarn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Leovre_Kieqmarn.lua)

NPC candidates 75085

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Leovre_Kieqmarn.lua#L3) Feel, Slowly, inventory, anything, buying, pulled, spells · variable |

## T02783

**Librarian Kesler** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Librarian_Kesler.lua)

NPC candidates 75076

**Inputs** · hail / any book / history of paineel / about the hole / about the underfoot / about the old paineel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Librarian_Kesler.lua#L3) \[care for any books\] · researcher, selection, things, books, daily · greeting, question |
| event\_say · 4 | e.message:findi("any book") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Librarian_Kesler.lua#L5) Excellent, Hole, Paineel, Underfoot, interesting, interested, knowledge, research, history · question |
| event\_say · 6 | e.message:findi("history of paineel") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Librarian_Kesler.lua#L7) Tis, civilization, understands, excellent, history, learned · variable • SummonCursorItem History of Paineel #18093 |
| event\_say · 9 | e.message:findi("about the hole") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Librarian_Kesler.lua#L10) knowledge, priceless, worthless, bindings, value · variable • SummonCursorItem History of the Hole #18091 |
| event\_say · 12 | e.message:findi("about the underfoot") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Librarian_Kesler.lua#L13) Excellent, Underfoot, mysterious, choice, place, book, hope · variable • SummonCursorItem Underfoot Musings #18094 |
| event\_say · 15 | e.message:findi("about the old paineel") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Librarian_Kesler.lua#L16) contains, ancient, history, book, came · request · variable • SummonCursorItem Old Paineel #18092 |

## T02815

**library assistant** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/library_assistant.lua)

NPC candidates 75017

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/library_assistant.lua#L8) littering, deceased, another, library, rubbish · question |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/library_assistant.lua#L15) Lots, Feel, scrolls, browse, books, place, file |

## T02784

**Linnleu Brackmar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Linnleu_Brackmar.lua)

NPC candidates 75082

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Linnleu_Brackmar.lua#L3) necromancy, including, research, valuable, widely · greeting · variable |

## T02785

**Lolenton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Lolenton.lua)

NPC candidates 75092

See the source for control flow or shared behavior.

## T02786

**Mandaril Dark Knife** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Mandaril_Dark_Knife.lua)

NPC candidates 75111

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Mandaril_Dark_Knife.lua#L3) Desist, chitchat, prattle, someone, idle, talk |
| event\_trade · 10 | Fell Blade Guild Note #18017 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Mandaril_Dark_Knife.lua#L11) Dark, Truth, welcomed, yourself, learn, prove, young • Faction Heretics #265 100 • Faction Deepwater Knights #242 -100 • Faction Gate Callers #254 -100 • Faction Craftkeepers #231 -100 • Faction Crimson Hands #233 -100 • QuestReward Blood Splattered Tunic #13573 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02787

**Marsa Folor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Marsa_Folor.lua)

NPC candidates 75100

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Marsa_Folor.lua#L3) Can't, Weighing, Leave, valuables, capable, prying, hands, quick · greeting, standing, question · variable |

## T02788

**Miadera Shadowfyre** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Miadera_Shadowfyre.lua)

NPC candidates 75070

**Inputs** · hail / summoning of terror

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Miadera_Shadowfyre.lua#L3) \[summoning of Terror\] · Ahhhahahaha, Cazic, Thule, Terror, cazic-thule, summoning, apostle, blanket, tingles · directions |
| event\_say · 4>5 | e.message:findi("summoning of terror") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Miadera_Shadowfyre.lua#L6) Lord, Soptyvr, widowmistress, frightfully, fulfilling, summons, basalt |
| event\_say · 4>7 | e.message:findi("summoning of terror") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Miadera_Shadowfyre.lua#L8) Continue, Lord, Cazic, Thule, cazic-thule, potential, striving, service, master |
| event\_say · 4>9 | e.message:findi("summoning of terror") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Miadera_Shadowfyre.lua#L10) Begone, Infidels, Cazic, Thule, cazic-thule, faithful, among, place · standing |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Miadera_Shadowfyre.lua#L17) Incompetence, Cazic, Thule, cazic-thule, anything, faithful, reagents, amongst |
| event\_trade · 19 | player:GetFaction(NPC) \< 5 and Eye of Urd #10523 + Basalt Drake Scales #19032 + Lens of Lord Soptyvr #14110 + Widowmistress Hair #14109 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Miadera_Shadowfyre.lua#L20) Terror, Quickly, prickling, apostles, chanters, standing, summoned · request, question • Faction Heretics #265 200 • Faction Deepwater Knights #242 -200 • Faction Gate Callers #254 -200 • Faction Craftkeepers #231 -200 • Faction Crimson Hands #233 -200 • QuestReward Mundane Mask #14106 · XP 5000 · coin math.random(9)c math.random(9)s math.random(9)g math.random(9)p • unique\_spawn avatar\_of\_terror · 75195, 0, 0, 421, 1182, -37, 128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02789

**Nadara Reloclen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nadara_Reloclen.lua)

NPC candidates 75099

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nadara_Reloclen.lua#L3) Fear, Marsa, valuables, anyone's, property, honest, person · greeting · variable |

## T02790

**Nedorl Ipabrun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nedorl_Ipabrun.lua)

NPC candidates 75084

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nedorl_Ipabrun.lua#L3) Buy, chitchat, leave, idle, mind · trade, standing |

## T02791

**Nivold Predd** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua)

NPC candidates 75071

**Inputs** · hail / summoning of dread / powder of reanimation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L4) \[summoning of Dread\] · Dread, summoning, disturb, assist, lest, plan · question |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L6) Continue, Lord, Cazic, Thule, cazic-thule, potential, striving, service, master |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L8) Begone, Infidels, Cazic, Thule, cazic-thule, faithful, among, place · standing |
| event\_say · 10>11 | e.message:findi("summoning of dread") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L12) \[powder of reanimation\] · Dread, Ishva, Mal, Fetch, Cazic, Thule, cazic-thule, reanimation, components, essential, mightiest · request |
| event\_say · 10>13 | e.message:findi("summoning of dread") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L14) Continue, Lord, Cazic, Thule, cazic-thule, potential, striving, service, master |
| event\_say · 10>15 | e.message:findi("summoning of dread") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L16) Begone, Infidels, Cazic, Thule, cazic-thule, faithful, among, place · standing |
| event\_say · 18>19 | e.message:findi("powder of reanimation") → player:GetFactionValue(NPC) \>= 100 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L20) Seek, experimenting, necromancer, reanimating, populated, frequent · directions |
| event\_say · 18>21 | e.message:findi("powder of reanimation") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L22) Continue, Lord, Cazic, Thule, cazic-thule, potential, striving, service, master |
| event\_say · 18>23 | e.message:findi("powder of reanimation") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L24) Begone, Infidels, Cazic, Thule, cazic-thule, faithful, among, place · standing |
| event\_trade · - | — | [L31 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L31) Incompetence, Cazic, Thule, cazic-thule, anything, faithful, reagents, amongst |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 100 and Ice Giant Toes #16540 + Griffon Eye #13739 + Brain of the Ishva Mal #14111 + Powder of Reanimation #14112 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Nivold_Predd.lua#L34) Commendable, Dread, Hurry, Fear, chanters, devotion, summoned, valuable, yourself • Faction Heretics #265 400 • Faction Deepwater Knights #242 -400 • Faction Gate Callers #254 -400 • Faction Craftkeepers #231 -400 • Faction Crimson Hands #233 -400 • QuestReward Mundane Shield #14105 · XP 5000 · coin math.random(9)c math.random(9)s math.random(9)g math.random(9)p • unique\_spawn avatar\_of\_dread · 75194, 0, 0, 474, 1230, -37, 128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02792

**Noclin Saah** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Noclin_Saah.lua)

NPC candidates 75000

**Inputs** · hail / matters of importance / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Noclin_Saah.lua#L4) \[matters of importance\] · Leave, importance, yourself, matters, ponder, fool · greeting, standing, conflict |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("matters of importance") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Noclin_Saah.lua#L6) \[reward\] · Hrm, apprentices, interested, attention, skeleten, affairs · request, hunt, gratitude |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("reward") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Noclin_Saah.lua#L8) Speak, finished, reward, simple, leave, task · gratitude, standing |
| event\_say · 10 | otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Noclin_Saah.lua#L11) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 0 and Rotting Femur #7107 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Noclin_Saah.lua#L19) obviously, worthless, presence, removed, labors · gratitude • Faction Heretics #265 3 • Faction Deepwater Knights #242 -3 • Faction Gate Callers #254 -3 • Faction Craftkeepers #231 -3 • Faction Crimson Hands #233 -3 • QuestReward Noclin's Femur #7106 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02793

**Pardas Nalue** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Pardas_Nalue.lua)

NPC candidates 75102

**Inputs** · Hail / what advertisement? / like \| yes / didn \| no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Pardas_Nalue.lua#L3) \[advertisement\] · Care, advertisement, absolutely, wonderful, slaving, choose · greeting, question · variable |
| event\_say · 4 | e.message:findi("what advertisement?") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Pardas_Nalue.lua#L5) Excellent, Pardas, Nalue's, Sinfully, Handsome, Tailor, everything, looking, almost, goes · question |
| event\_say · 6 | e.message:findi("like") or e.message:findi("yes") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Pardas_Nalue.lua#L7) Isn't, absolutely, fabulous, pouring, folks, let's · question |
| event\_say · 8 | e.message:findi("didn") or e.message:findi("no") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Pardas_Nalue.lua#L9) Fine, Hrmph, wonderful, ideas, share • DoAnim 30 |

## T02794

**Rallia Hapera** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Rallia_Hapera.lua)

NPC candidates 75079

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Rallia_Hapera.lua#L3) everything, looking, coming, wares, trip · gratitude, greeting · variable |

## T02795

**Royal Guard Lilkus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Lilkus.lua)

NPC candidates 75074

**Inputs** · hail / business / job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Lilkus.lua#L3) \[have business with the Overlord / job\] · None, Overlord, business, heretics, further, looking, ground · trade · variable |
| event\_say · 4 | e.message:findi("business") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Lilkus.lua#L5) Overlord, Sheltian, announce, audience, business, whatever, arrival · directions |
| event\_say · 6>7 | e.message:findi("job") → player:GetFactionValue(NPC) \>= -200 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Lilkus.lua#L8) Paineel, administer, annoyances, threatened, campaigns, hindered · request, hunt, directions |
| event\_say · 6>9 | e.message:findi("job") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Lilkus.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= -200 and (mlr \> 0) | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Lilkus.lua#L21) Sheltuin, important, perform, reward, dogs, slay · hunt, gratitude · variable • Faction Heretics #265 7 • Faction Deepwater Knights #242 -7 • Faction Gate Callers #254 -7 • Faction Craftkeepers #231 -7 • Faction Crimson Hands #233 -7 • QuestReward none · exp 3800 · gold math.random(6) · silver math.random(0,9) · copper math.random(0,9) |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02796

**Royal Guard Sheltuin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua)

NPC candidates 75073

**Inputs** · hail / audience with the overlord / interested / fool / important task / knight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L4) completely, ignoring, appears |
| event\_say · 2>5 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("audience with the overlord") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L6) \[interested\] · Overlord, experience, interested, annoyance, however, anyone · question · variable |
| event\_say · 2>7 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("interested") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L8) \[fool\] · Erudites, However, adventurous, attempting, movements, frequent, person's · request, hunt, conflict |
| event\_say · 2>9 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("fool") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L10) Whoever, Erudite, obviously, disguise, outsider, appears, attempt · request, directions |
| event\_say · 2>11 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("important task") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L12) According, Odus, uncovered, evidence, appears, knights, kobolds · question · variable |
| event\_say · 2>13 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("knight") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L14) Don't, Although, Lyris, Moonbane, Qeynos, Fear, instructions, complete, solitude, assigns, deliver · request • SummonCursorItem Heavy Locked Chest #1792 |
| event\_say · 17>18 | otherwise → e.message:findi("hail") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L19) completely, ignoring, appears |
| event\_trade · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L26) evidence, supplier, courier, return, asked · request, question |
| event\_trade · 28 | Large Empty Crate #1773 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L29) Hmmm, Arcane, Keletha, Nightweaver, transported, brothers, examine, implies, report · request, directions, question • QuestReward Envelope with dust sample #1774 · XP 137180 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Heretic's Report #1775 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L32) information, suprisingly, bringing, building, measured · request, hunt, directions, standing · variable • QuestReward none · XP 137180 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Crate full of Ore #1776 + Courier's Head #1777 + Sealed Letter #18174 + Supplier's Head #1778 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L35) \[important task\] · Honestly, Knight, Fear, Wear, Ridossan, intelligence, conspiracy, important, strength, ancient · request · variable • Faction Heretics #265 20 • Faction Deepwater Knights #242 -20 • Faction Gate Callers #254 -20 • Faction Craftkeepers #231 -20 • Faction Crimson Hands #233 -20 • QuestReward Leggings of Ridossan #1764 · XP 137180 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Empty Jar #1892 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Royal_Guard_Sheltuin.lua#L43) 8, Tunic, Rodossan, complete, crusader, triumphs, yourself, ancient · gratitude · variable • Faction Heretics #265 40 • Faction Deepwater Knights #242 -40 • Faction Gate Callers #254 -40 • Faction Craftkeepers #231 -40 • Faction Crimson Hands #233 -40 • QuestReward Tunic of Ridossan #1765 · XP 137180 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02797

**Sadorno Chomosh** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua)

NPC candidates 75016

**Inputs** · hail / armament / boot / helm / bracer / gauntlet / vambrace / greave / breastplate / pending task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L3) \[armaments\] · Salutations, Sadorno, Chomosh, Templar, Terror, Cazic, Thule, unimaginable, cazic-thule, acquiring, armaments, dangerous · directions |
| event\_say · 4 | e.message:findi("armament") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L5) \[pending task / helm / bracer / gauntlets / boots / vambraces / greaves / breastplate\] · Mail, Assembly, Kit, Templar, Fright, construction, breastplate, according, gauntlets, materials · request, question • SummonCursorItem Mail Assembly Kit #17124 |
| event\_say · 7 | e.message:findi("boot") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L8) Templar, Fright, Boots, Mail, Assembly, Kit, assemble, combine, bricks, bronze, kobold • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 10 | e.message:findi("helm") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L11) Templar, Fright, Helm, Mail, Assembly, Kit, assemble, combine, bricks, bronze, kobold • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 13 | e.message:findi("bracer") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L14) Templar, Fright, Mail, Assembly, Kit, assemble, combine, bracer, bronze, kobold • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 16 | e.message:findi("gauntlet") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L17) Templar, Fright, Mail, Assembly, Kit, gauntlets, assemble, gauntlet, combine, bricks • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 19 | e.message:findi("vambrace") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L20) Templar, Fright, Water, Flask, Crude, Vambrace, Mold, Bronze, Vambraces, Intact, Kobold, Pelt, Humerus, Bones • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 22 | e.message:findi("greave") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L23) Templar, Fright, Greaves, Water, Flask, Crude, Mold, Bronze, Intact, Kobold, Pelts, Tibia, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 25 | e.message:findi("breastplate") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L26) Templar, Fright, Breastplate, Water, Flask, Crude, Mold, Bronze, Pristine, Kobold, Pelt, Mail, Assembly, Kit • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 28 | e.message:findi("pending task") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L29) Tabernacle, Terror, Odus, Cazic, Thule, Prexus, Quellious, Erudin, Erudite, Behind, Toxxulia, Forest, Terago, Omath · request, directions, conflict |
| event\_trade · 36 | Terago Omath's Head #20419 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L37) Cudgel, Briar, sharpening, petrified, another, appears, control · request, gratitude, conflict • QuestReward Rusty Templar of Fright Cudgel #20414 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Refined Templar of Fright Cudgel #20415 + Large Briar Snake Skin #20355 + Petrified Eyeball #20402 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sadorno_Chomosh.lua#L40) Cudgel, work • QuestReward Templar of Fright Cudgel #20417 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02798

**Sejako Mujan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sejako_Mujan.lua)

NPC candidates 75117

**Inputs** · Hail / speak elsewhere / current research / samples

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | (e.message:findi("Hail")) and (NPC.X==924) and (NPC.Y==958) | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sejako_Mujan.lua#L3) \[speak elsewhere\] · Shhhh, Alaria, elsewhere, speak, voice, down, keep |
| event\_say · 4 | (e.message:findi("speak elsewhere")) and (NPC.X==924) and (NPC.Y==958) | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sejako_Mujan.lua#L5) \[current research\] · Follow, research, current, discuss, assist • start 16 |
| event\_say · 7 | (e.message:findi("current research")) and (NPC.X==820) and (NPC.Y==930) | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sejako_Mujan.lua#L8) \[samples\] · Recently, Stonebrunt, Mountains, Kejekans, Erudin, Odus, Titans, encountering, investigate, manipulate, physiology, abilities |
| event\_say · 9 | (e.message:findi("samples")) and (NPC.X==820) and (NPC.Y==930) | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sejako_Mujan.lua#L10) Titans, sabretooth, sightings, gorilla, leopard, require |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sejako_Mujan.lua#L16) research, require, samples, desire, pursue |
| event\_trade · 18 | Gigantic Gorilla Fang #6957 + Giant Sabertooth Fang #6943 + Giant Leopard Fang #6959 + Ancient Snake Rattle #6948 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sejako_Mujan.lua#L19) Excellent, information, research, valuable, provide, spirit • QuestReward Staff of the Moribund Spirits #2568 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02799

**Sern Adolia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua)

NPC candidates 75072

**Inputs** · hail / seek.\* knowledge / duties / assist / chips / vial

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L4) \[seek the knowledge\] · Temple, Fear, contemplations, disturbing, knowledge, meditate, reason · directions, question |
| event\_say · 2>5 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("seek.\* knowledge") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L6) Fear, necromancers, concoction, developed, devotion, ingested · request, directions |
| event\_say · 2>7>8 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("duties") → player:GetFactionValue(NPC) \>= 100 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L9) \[assist me in summoning\] · Cazic, Thule, Fright, Terror, Dread, Faceless, researching, currently, summoning, devotion, avatars · question |
| event\_say · 2>7>10 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("duties") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L11) Continue, Lord, Cazic, Thule, cazic-thule, potential, striving, service, master |
| event\_say · 2>7>12 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("duties") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L13) Begone, Infidels, Cazic, Thule, cazic-thule, faithful, among, place · standing |
| event\_say · 2>15>16 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("assist") → player:GetFactionValue(NPC) \>= 100 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L17) \[charred bone chips / vial of Tunare's Breath\] · Fright, Fetch, Tunare's, Breath, mummification, components, charred, process, require · request |
| event\_say · 2>15>18 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("assist") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L19) Continue, Lord, Cazic, Thule, cazic-thule, potential, striving, service, master |
| event\_say · 2>15>20 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("assist") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L21) Begone, Infidels, Cazic, Thule, cazic-thule, faithful, among, place · standing |
| event\_say · 2>23 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("chips") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L24) Obretl, Rathmana, Allin, Ortallius, Solusek, Slay, abomination, necromancer, existence, pathetic, skeleton · request, hunt |
| event\_say · 2>25 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("vial") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L26) Tunare's, Breath, Fier, Dal, Soldiers, Tunare, Seek, Kalayia, Faydarks, Procure, Shed, life-giving, fier'dal, reagents · directions, conflict |
| event\_say · 28>29 | otherwise → e.message:findi("hail") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L30) contemplations, disturbing, reason, hope |
| event\_trade · - | — | [L37 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L37) infected, require, livers, fewer, four |
| event\_trade · - | — | [L38 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L38) Incompetence, Cazic, Thule, cazic-thule, anything, faithful, reagents, amongst |
| event\_trade · 40 | Harbingers of Fear Guild Note #18019 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L41) Dark, Truth, welcomed, yourself, learn, prove, young • Faction Heretics #265 100 • Faction Deepwater Knights #242 -100 • Faction Gate Callers #254 -100 • Faction Craftkeepers #231 -100 • Faction Crimson Hands #233 -100 • QuestReward Blood Splattered Tunic #13573 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 50>51 | eq.is\_the\_ruins\_of\_kunark\_enabled() → player:GetFactionValue(NPC) \>= 0 and Infected Rat Livers #13270 + Infected Rat Livers #13270 + Infected Rat Livers #13270 + Infected Rat Livers #13270 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L52) \[duties\] · Lord, Cazic, Thule, contemplations, cazic-thule, continue, granted, reaping · gratitude • Faction Heretics #265 5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • QuestReward Initiate Symbol of Cazic Thule #1437 · XP 500 · coin math.random(10)c math.random(20)s 0g 0p |
| event\_trade · 50>59 | eq.is\_the\_ruins\_of\_kunark\_enabled() → player:GetFactionValue(NPC) \>= 100 and Zombie Skin #13074 + Embalming Dust #16990 + Charred Bone Chips #14102 + Vial of Tunare's Breath #14103 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sern_Adolia.lua#L60) Excellent, Job, Lord, Cazic, Thule, Atdehim, Sqonci, immeasurably, cazic-thule, components, research, further · variable • Faction Heretics #265 30 • Faction Craftkeepers #231 -30 • Faction Crimson Hands #233 -30 • Faction Deepwater Knights #242 -30 • Faction Gate Callers #254 -30 • QuestReward Fright Forged Helm #14100 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 50 | eq.is\_the\_ruins\_of\_kunark\_enabled() | return\_items NPC, player, e.trade |

## T02800

**Sheras Milaku** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sheras_Milaku.lua)

NPC candidates 75107

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Sheras_Milaku.lua#L3) Feel, browsing, purchase, intend, peruse, wares · greeting · variable |

## T02801

**Shevra Kollintar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shevra_Kollintar.lua)

NPC candidates 75109

**Inputs** · hail / make myself useful / high council

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shevra_Kollintar.lua#L3) \[make yourself useful\] · Unless, Lord, Cazic, Thule, Him, cazic-thule, meditations, training, yourself, someone · request |
| event\_say · 4 | e.message:findi("make myself useful") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shevra_Kollintar.lua#L5) \[the High Council\] · Malik, Zaren, High, Council, Golden, Roosters, Pass, Hold, Erudin, Palace, Hunt, information, containing, roosters' · request, hunt, gratitude |
| event\_say · 6 | e.message:findi("high council") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shevra_Kollintar.lua#L7) High, Council, Erudin, Beware, governing, enemies, warmly, board, sworn · warning |
| event\_trade · 13 | A Sealed Letter #12270 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shevra_Kollintar.lua#L14) Wear, certainly, excellent, doubts, work · variable • Faction Heretics #265 25 • Faction Deepwater Knights #242 -25 • Faction Gate Callers #254 -25 • Faction Craftkeepers #231 -25 • Faction Crimson Hands #233 -25 • QuestReward pool Blackened Iron Coif #3040 \| Blackened Iron Collar #3042 \| Blackened Iron Mail #3043 \| Blackened Iron Spaulder #3044 \| Blackened Iron Waistband #3046 \| Blackened Iron Armplates #3047 \| Blackened Iron Bracers #3048 \| Blackened Iron Gloves #3049 \| Blackened Iron Legplates #3050 \| Blackened Iron Boots #3051 · XP 500 · |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02802

**Shwara Volerno** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua)

NPC candidates 75015

**Inputs** · Hail / clothing / important research / new information / cap / glove / wristband / sleeve / boot / pantaloon / robe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L3) \[clothing\] · Abattoir, Cazicite, Shwara, Volerno, Mistress, Necromancy, Necromantic, Abattoirs, Paineel, Erudin, conducting, unprepared, obtaining, residents · greeting |
| event\_say · 4 | e.message:findi("clothing") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L5) \[important research / abattoir initiate cap / abattoir initiate wristband / abattoir initiate gloves / abattoir initiate boots / abattoir initiate sleeves / abattoir initiate pantaloons / abattoir initiate robe\] · Curing, Kit, Abattoir, Initiate, Clothing, components, pantaloons, according, fabricate, important · request, question • SummonCursorItem Curing Kit #17125 |
| event\_say · 7 | e.message:findi("important research") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L8) \[new information\] · Cazicites, Abattoir, Necromancers, Norrath, Erudin, Despite, studiousness, information, assistance, beneficial, themselves |
| event\_say · 9 | e.message:findi("new information") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L10) Abattoir, Kobold, Spiritist, Warrens, Clan, Kolbok, Paineel, necromantic, possibility, discovered, parchments, possession · request, directions |
| event\_say · 11 | e.message:findi("cap") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L12) \[silk thread\] · Abattoir, Initiate, Cap, Curing, Kit, Tattered, Pattern, components, necessary, combine, obtain, thread • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 14 | e.message:findi("glove") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L15) \[silk thread\] · Abattoir, Initiate, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, combine, obtain, thread • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 17 | e.message:findi("wristband") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L18) \[silk thread\] · Abattoir, Wristband, Curing, Kit, Tattered, Pattern, components, necessary, initiate, combine, obtain • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 20 | e.message:findi("sleeve") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L21) \[silk thread\] · Abattoir, Initiate, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, obtain, thread • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 23 | e.message:findi("boot") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L24) \[silk thread\] · Abattoir, Initiate, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, combine, obtain, thread • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 26 | e.message:findi("pantaloon") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L27) \[silk thread\] · Abattoir, Initiate, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, necessary, combine, obtain, thread • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 29 | e.message:findi("robe") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L30) \[silk thread\] · Abattoir, Initiate, Robe, Curing, Kit, Tattered, Pattern, components, necessary, combine, obtain, thread • SummonCursorItem Tattered Robe Pattern #11395 |
| event\_trade · 37 | Arcane Kobold Parchments #20420 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L38) Abattoirs, Rough, Abattoir, Staff, Giant, Briar, Snake, Skin, Petrified, Eyeball, experienced, immediately, researchers, translators · request, gratitude · variable • Faction Heretics #265 1 • Faction Deepwater Knights #242 -1 • Faction Gate Callers #254 -1 • Faction Craftkeepers #231 -1 • Faction Crimson Hands #233 -1 • QuestReward Rough Abattoir Initiate Staff #20358 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 45 | Rough Abattoir Initiate Staff #20358 + Giant Briar Snake Skin #20356 + Petrified Eyeball #20402 | [L46 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Shwara_Volerno.lua#L46) Giant, Briar, Snake, Skin, Petrified, Eyeball, Abattoirs, Initiate, Staff, shimmering, substance, tarnishes, fashions, fastens · variable • Faction Heretics #265 1 • Faction Deepwater Knights #242 -1 • Faction Gate Callers #254 -1 • Faction Craftkeepers #231 -1 • Faction Crimson Hands #233 -1 • QuestReward Abattoir Initiate Staff #20418 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02803

**Soulbinder Tomas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Soulbinder_Tomas.lua)

NPC candidates 75115

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Soulbinder_Tomas.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Soulbinder_Tomas.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02804

**Talloth Vara** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua)

NPC candidates 75077

**Inputs** · Hail / dark truth / necromancers / rivals / dartain / real truth / hole / vault / wrong / sacrificed / new city / old city / minion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L3) \[Dark Truth\] · Anthenaeum, Necromanita, Seekers, Dark, Truth, knowledge, serves, stores, place · greeting · variable |
| event\_say · 4 | e.message:findi("dark truth") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L5) \[necromancers / real truth\] · Dark, Truth, Paineel, necromancers, interesting, learn, real, seek · directions |
| event\_say · 6 | e.message:findi("necromancers") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L7) \[rivals\] · Seekers, Dark, Truth, Speaker, Coriante, Verisue, necromancers, current, however, called, leader |
| event\_say · 8 | e.message:findi("rivals") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L9) \[Dartain\] · Coriante, Darton, Seeker's, Chief, Researcher, Dartain, descendant, individual, position, respect, support |
| event\_say · 10 | e.message:findi("dartain") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L11) Erudin, During, Hole, catastrophic, conflicts, performed, heretics, effects · variable |
| event\_say · 12 | e.message:findi("real truth") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L13) Seekers, Dark, Truth, by-product, necromancy, actually, believe, whereas |
| event\_say · 14 | e.message:findi("hole") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L15) \[Vault\] · Hole, Within, Seekers, Vault, interesting, mysterious, remarkable, creation, research · directions |
| event\_say · 16 | e.message:findi("vault") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L17) \[wrong\] · Vault, Brell, Serilis, Plane, Underfoot, Norrath, Something, passageway, artifact, denizens, terribly, between |
| event\_say · 18 | e.message:findi("wrong") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L19) \[sacrificed\] · During, Seekers, Vault, Had, Dartain, investigation, elementals, properties, sacrificed, released |
| event\_say · 20 | e.message:findi("sacrificed") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L21) \[new city\] · Seekers, Vault, Dartain, Plane, Underfoot, magicially, developed, knowledge, magically, allowing |
| event\_say · 22 | e.message:findi("new city") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L23) \[old city\] · New, Paineel, Hole, attention, studies, blight, really, ruins · question |
| event\_say · 24 | e.message:findi("old city") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L25) \[minions\] · Underfoot, destruction, remarkable, displayed, marvelous, captures |
| event\_say · 26 | e.message:findi("minion") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Talloth_Vara.lua#L27) Earthen, Lord, Yael, Tread, creatures, elemental, strongest, commands, hesitate |

## T02805

**Taralani Rahnta** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Taralani_Rahnta.lua)

NPC candidates 75095

**Inputs** · hail / skeletal servants / interest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Taralani_Rahnta.lua#L3) \[skeletal servants\] · Fear, appreciate, countrymen, purchase, servants, skeletal · gratitude, greeting · variable |
| event\_say · 4 | e.message:findi("skeletal servants") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Taralani_Rahnta.lua#L5) Can't, Heh, Don't, Say, interesting, incredibly, servants, bussing, cheaply · question |
| event\_say · 6 | e.message:findi("interest") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Taralani_Rahnta.lua#L7) Norrath, Bartender, Vah, Shir, They're, 1000, significance, collector's, collection, historical, thousands · trade, question |
| event\_trade · 14 | platinum 1000 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Taralani_Rahnta.lua#L15) brightest, platinum, chuckle, eagerly, quickly · trade, standing • QuestReward Kejekan Tool Kit #17062 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02806

**Taria Clayspinner** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Taria_Clayspinner.lua)

NPC candidates 75098

**Inputs** · Hail / what special orders

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Taria_Clayspinner.lua#L3) \[special orders\] · Norrath, statuettes, realistic, lifelike, depicts, special · greeting · variable |
| event\_say · 4 | e.message:findi("what special orders") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Taria_Clayspinner.lua#L5) Cazic, Thule, cazic-thule, statuettes, worshipers, worshiper, practice |

## T02807

**Tatalros the Cruel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Tatalros_the_Cruel.lua)

NPC candidates 75114

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Tatalros_the_Cruel.lua#L3) Erudite, unearthly, fearsome, guttural, pleasure, releases · greeting |

## T02808

**Tentus Brackmar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Tentus_Brackmar.lua)

NPC candidates 75096

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Tentus_Brackmar.lua#L3) priceless, yourself, break, items, watch · trade |

## T02809

**Tormented Soul** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Tormented_Soul.lua)

NPC candidates 75030

**Inputs** · Hail / counsel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Tormented_Soul.lua#L3) Whaaat, counsel, spirit, foool, seek · directions, question |
| event\_say · 4 | e.message:findi("counsel") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Tormented_Soul.lua#L5) Waste, definitions, converse, counsel, dullard, anger · conflict |
| event\_trade · 12 | player:GetFactionValue(NPC) \>= 500 and Soul Trap #7114 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Tormented_Soul.lua#L13) Ahhh, Sweet, Release, Curse, Azrax, damnation, leather, filthy, bind, wait · question • Faction Heretics #265 75 • Faction Deepwater Knights #242 -15 • Faction Gate Callers #254 -15 • Faction Craftkeepers #231 -15 • Faction Crimson Hands #233 -15 • QuestReward Mantle of Souls #7105 · XP 5000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02810

**Velana Kelmuza** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Velana_Kelmuza.lua)

NPC candidates 75045

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Velana_Kelmuza.lua#L3) faring, hope · greeting · variable |

## T02811

**Winnla Crestus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Winnla_Crestus.lua)

NPC candidates 75101

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Winnla_Crestus.lua#L3) Cazic, Thule, cazic-thule, chatter, endless, peruse, keeps · hunt, greeting · variable |

## T02812

**Yvonne Ani** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Yvonne_Ani.lua)

NPC candidates 75081

**Inputs** · hail / who are the seekers of the dark truth / what herbs

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Yvonne_Ani.lua#L3) \[the Seekers of the Dark Truth\] · Feel, Seekers, Dark, Truth, generally, purchase, whatever, stocked, welcome · greeting · variable |
| event\_say · 4 | e.message:findi("who are the seekers of the dark truth") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Yvonne_Ani.lua#L5) \[herbs\] · Seekers, Paineel, knowledgeable, necromancers, purchase, guild, herbs · question |
| event\_say · 6 | e.message:findi("what herbs") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paineel/Yvonne_Ani.lua#L7) necromancers, preservation, properties, typically, useful · question |

