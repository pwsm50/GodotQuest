# East Freeport · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[10183](#t01074) · [Beur Tenlah](#t01075) · [Biggle Limbokker](#t01076) · [Branis Noolright](#t01077) · [Bronto Thudfoot](#t01078) · [Brunar Rankin](#t01079) · [Brutol Rhaksen](#t01080) · [Elisi Nasin](#t01081) · [Fabian](#t01082) · [Giz Dinree](#t01083) · [Gord Smith](#t01084) · [Gregor Nasin](#t01085) · [Gren Frikniller](#t01086) · [Grendig](#t01087) · [Groflah Steadirt](#t01088) · [Guard Bittmin](#t01089) · [Guard Bribbely](#t01090) · [Guard Drake](#t01091) · [Guard Dreikin](#t01092) · [Guard Fentallin](#t01093) · [Guard Goemin](#t01094) · [Guard Hirazen](#t01095) · [Guard Nekropo](#t01096) · [Guard Nlool](#t01097) · [Guard Orpheen](#t01098) · [Guard Popal](#t01099) · [Guard Quallith](#t01100) · [Guard Ranlan](#t01101) · [Guard Sheg](#t01102) · [Guard Topplo](#t01103) · [Guard Ullindin](#t01104) · [Guard Wytiffin](#t01105) · [Guard Xyxax](#t01106) · [Guard Yandellen](#t01107) · [Guard Zeph](#t01108) · [Guard Zintrin](#t01109) · [Gunex Eklar](#t01110) · [Harkin Duskfoot](#t01111) · [Heneva Jexsped](#t01112) · [Henna Treghost](#t01113) · [Ikthar Fireheart](#t01114) · [Imxil Tbrow](#t01115) · [Innkeep Hunter](#t01116) · [Innkeep Nasumi](#t01117) · [Innkeep Paggie](#t01118) · [Innkeep Rastle](#t01119) · [Jenna Smith](#t01120) · [Jerra Renlock](#t01121) · [Jheron Felkis](#t01122) · [Jyle Windshot](#t01123) · [Kargek Redblade](#t01124) · [Konious Eranon](#t01125) · [Lenka Stoutheart](#t01126) · [Lozani](#t01127) · [Lunce Nasin](#t01128) · [Lyda Nasin](#t01129) · [Marv Orilis](#t01130) · [Nesin Tapper](#t01131) · [Nestral TGaza](#t01132) · [Netuk Phenzon](#t01133) · [Nexvok Thirod](#t01134) · [Olunea Miltin](#t01135) · [Opal Darkbriar](#t01136) · [Orc Centurion](#t01073) · [Palana Willin](#t01137) · [Palatos Kynarn](#t01138) · [Pietro Zarn](#t01139) · [player](#t01165) · [Plnorrick Spinecracker](#t01140) · [Quan Nektogo](#t01141) · [Raltur Caliskon](#t01142) · [Rigg Nostra](#t01143) · [Rolfic Gohar](#t01144) · [Saxarivza Zexus](#t01145) · [Sir Artanis](#t01146) · [Sir Edwin Motte](#t01147) · [SirensBane](#t01148) · [Soulbinder Grunson](#t01149) · [Stormbreaker](#t01150) · [Talym Shoontar](#t01151) · [Tlin Bowfright](#t01152) · [Tohsan Hallard](#t01153) · [Tovan Tenlah](#t01154) · [Trolon Lightleer](#t01155) · [Tykar Renlin](#t01156) · [Venox Tarkog](#t01157) · [Verona Rankin](#t01158) · [Vesagar Nekio](#t01159) · [water lily](#t01166) · [Wenden Blackhammer](#t01160) · [Winda Lylil](#t01161) · [Xelha Nevagon](#t01162) · [Zenita DRin](#t01163) · [Zhem Xecia](#t01164)

## T01074

**10183** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/10183.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 3 | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45 |
| event\_enter · - | — | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/10183.lua#L12) another, spirit, moves, land |

## T01075

**Beur Tenlah** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Beur_Tenlah.lua)

NPC candidates 10106

**Inputs** · hail / dwarven ale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Beur_Tenlah.lua#L3) \[dwarven ale\] · Heya, Kinda, dwarven, thirsty, little, makes, night · question · variable |
| event\_say · 4 | e.message:findi("dwarven ale") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Beur_Tenlah.lua#L5) Ahhh, Dwarven, Harkin, diggers, little, shower, stinky, gotta · question • signal Harkin\_Duskfoot · 10107, 2 |
| event\_signal · - | — | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Beur_Tenlah.lua#L12) Heh, Bwa, reminds, armpit, haha, home |
| event\_trade · 18 | Dwarven Ale #13036 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Beur_Tenlah.lua#L19) Whatta, Bah, Maybe, Bwahaha, sometime, anyways, stones, thanks, turtle · gratitude, trade, question • QuestReward none · XP 15 · coin 0c 0s 0g 0p • signal Harkin\_Duskfoot · 10107, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01076

**Biggle Limbokker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Biggle_Limbokker.lua)

NPC candidates 10160

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Biggle_Limbokker.lua#L3) Learn, business, breaks, fight, place, mind · variable |
| event\_signal · 14 | e.signal == 1 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Biggle_Limbokker.lua#L15) Send, Freeport, ladies, high |
| event\_signal · 17 | e.signal == 4 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Biggle_Limbokker.lua#L18) Qeynos, Rivervale, troops, aided, times, city |
| event\_signal · 20 | e.signal == 5 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Biggle_Limbokker.lua#L21) Erudites |
| event\_signal · 23 | e.signal == 6 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Biggle_Limbokker.lua#L24) scared, voice · standing |
| event\_signal · 26 | e.signal == 7 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Biggle_Limbokker.lua#L27) Biggle, Limbokker, Qeynos, ruler, grog, grub, song, vote |

## T01077

**Branis Noolright** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Branis_Noolright.lua)

NPC candidates 10158

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ready", 300000 |
| event\_timer · 9 | e.timer == "ready" | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Branis_Noolright.lua#L10) cheerful, crowd • stop\_timer "ready" |
| event\_timer · 13 | e.timer == "bar" | stop\_timer "bar" • set\_timer "table", 1000 • signal Tlin\_Bowfright · 10186, signal • signal Tykar\_Renlin · 10157, signal • signal Plnorrick\_Spinecracker · 10163, signal • signal Biggle\_Limbokker · 10160, signal |
| event\_timer · 21 | e.timer == "table" | stop\_timer "table" • signal Sir\_Edwin\_Motte · 10199, signal • signal Talym\_Shoontar · 10182, signal • signal Imxil\_Tbrow · 10012, signal • signal Groflah\_Steadirt · 10195, signal |
| event\_say · 31 | e.message:findi("hail") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Branis_Noolright.lua#L32) Sit, playing, drink, soon |
| event\_signal · 43 | song == 1 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Branis_Noolright.lua#L44) Stand, Feel, Because, Norrath, You're, Don't, Freeport, separated, thinking, together, enjoyed, friend · question • set\_timer "bar", 1000 |
| event\_signal · 47 | song == 2 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Branis_Noolright.lua#L48) Within, Oggok, Open, Instead, Drinking, smelling, enjoyed, nothing, inside, pretty · gratitude • set\_timer "bar", 1000 |
| event\_signal · 51 | song == 3 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Branis_Noolright.lua#L52) Sir, Lucan, Off, Bayle, Freeport, citizens, crusade, charge, others, liked · directions, gratitude • set\_timer "bar", 1000 |
| event\_signal · 55 | song == 4 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Branis_Noolright.lua#L56) Soon, Antonius, Bail, Qeynos, beautiful, favorite, ultimate, conquer, nothing · request, greeting • set\_timer "bar", 1000 |
| event\_signal · 59 | song == 5 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Branis_Noolright.lua#L60) Life, Erudite, Seafarer, knowledge, hijinks, lunches, schools, dreary • set\_timer "bar", 1000 |
| event\_signal · 63 | song == 6 | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Branis_Noolright.lua#L64) Here's, Sir, Lucan, Looking, Freeport, remember, fights, rulers, leave, ruler · hunt, gratitude, standing • set\_timer "bar", 1000 |

## T01078

**Bronto Thudfoot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Bronto_Thudfoot.lua)

NPC candidates 10135

**Inputs** · hail / blue beast / Lenka / Guk / rogue / silhouette

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and (fac \<= 5) | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Bronto_Thudfoot.lua#L5) Seein, conversation, joined, seein', doin', round · trade, question |
| event\_say · 6 | e.message:findi("hail") and (fac \> 5) | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Bronto_Thudfoot.lua#L7) Slime, common, didn't, temper, sewer, speak |
| event\_say · 8 | e.message:findi("blue beast") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Bronto_Thudfoot.lua#L9) Blue, Beast, Norrath, Lenka, fastest, sailing, anchor, design, likely |
| event\_say · 10 | e.message:findi("Lenka") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Bronto_Thudfoot.lua#L11) \[Guk / Blue Beast\] · Lenka, Stoutheart, Guk, Norrath, Blue, Beast, barbarian, alliance, survived, traveled, aboard · conflict |
| event\_say · 12 | e.message:findi("Guk") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Bronto_Thudfoot.lua#L13) Innothule, Guk, Lenka, Side, frogloks, treasure, kingdom, fought, hordes · directions |
| event\_say · 14 | e.message:findi("rogue") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Bronto_Thudfoot.lua#L15) \[silhouette\] · silhouette, anything, remember, smelled, baking |
| event\_say · 16 | e.message:findi("silhouette") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Bronto_Thudfoot.lua#L17) Yeah, silhouette, brawny, looked, surely, short |
| event\_signal · - | — | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Bronto_Thudfoot.lua#L22) Stay, taking, clear, sides, young, boss |

## T01079

**Brunar Rankin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brunar_Rankin.lua)

NPC candidates 10173

**Inputs** · hail / steal / Gregor / fishing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brunar_Rankin.lua#L3) Maybe, adventurer, fisherman, exciting, treasure, someday · question |
| event\_say · 4 | e.message:findi("steal") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brunar_Rankin.lua#L5) Poor, Repi, fisherman, children, accuse, copper, humble · request, trade, standing, question |
| event\_say · 6 | e.message:findi("Gregor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brunar_Rankin.lua#L7) Gregor, Nasin, Seafarer's, Roost, barkeep, really, catch, fish, pays |
| event\_say · 8 | e.message:findi("fishing") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brunar_Rankin.lua#L9) Gregor, plenty, today, haul · trade |
| event\_waypoint\_arrive · 15 | e.wp == 13 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brunar_Rankin.lua#L16) Gregor, catch, today • signal Gregor\_Nasin · 10171, 1 |
| event\_waypoint\_arrive · 18 | e.wp == 34 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brunar_Rankin.lua#L19) lovely |

## T01080

**Brutol Rhaksen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brutol_Rhaksen.lua)

NPC candidates 10118

**Inputs** · hail / serve / next orders

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brutol_Rhaksen.lua#L4) \[serve\] · Brutol, Rhaksen, Commmander, Dismal, Rage, warriors, really, serve, down, puny · greeting |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brutol_Rhaksen.lua#L6) \[next orders\] · Dismal, Rage, Rolfic, Gohar, outfitted, properly, amongst, enemies, protect · request • SummonCursorItem Note to Rolfic Gohar #19843 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("next orders") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brutol_Rhaksen.lua#L9) Ready, Beneath, West, Freeport, North, Knights, Truth, Sentries, Passion, Militia, Dismal, Rage, Tarsa, Yovar · request, directions, question · variable |
| event\_say · 11>12 | otherwise → e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brutol_Rhaksen.lua#L13) Brutol, Rhaksen, Commmander, Dismal, Rage, warriors, really, serve, down, puny · greeting |
| event\_trade · 22 | A tattered note #18857 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brutol_Rhaksen.lua#L23) Hahaha, valuable, little, prove, hope • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Faded Crimson Tunic\* #13561 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Tarsa Yovar's Head #19932 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brutol_Rhaksen.lua#L29) Giant, Rattlesnake, Skin, Dismal, Rage, Battle, Axe, Innoruuk, sharpened, yourself, proven, teach, wield · request • QuestReward Dull Dismal Battleaxe #19921 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Sharpened Dismal Battleaxe #19926 + Giant Rattlesnake Skin #19852 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Brutol_Rhaksen.lua#L32) Innoruuk, absolute, question, vanquish, proven, faith · request · variable • QuestReward Dismal Rage Battle Axe #19938 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01081

**Elisi Nasin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Elisi_Nasin.lua)

NPC candidates 10108

**Inputs** · hail / operation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Elisi_Nasin.lua#L3) \[operation\] · certainly, chit-chat, operation, listen, pretty · question |
| event\_say · 4 | e.message:findi("operation") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Elisi_Nasin.lua#L5) Let's, Grenny, profitable, importing, pestering, interest, ventures · variable • signal Gren\_Frikniller · 10122, 10 |
| event\_trade · 13 | A tattered note #18745 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Elisi_Nasin.lua#L14) Coalition, Tradesfolk, Anyways, Nestral, Gaza, underground, operations, attention, following, unneeded · greeting, question • Faction Coalition of Tradefolk Underground #336 100 • Faction Coalition of Tradefolk #229 100 • Faction Carson McCabe #329 10 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 15 • QuestReward Brown Faded Tunic\* #13568 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01082

**Fabian** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Fabian.lua)

NPC candidates 10114

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \< 4 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Fabian.lua#L4) gentlefolk, cross, enjoy, merry, music · greeting, trade |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Fabian.lua#L6) talking, refuse, novel, lump · standing |
| event\_trade · 15 | gold 2 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Fabian.lua#L16) Rat, Busted, Wind, Spirit's, Song, another, citizen, spittle, strings, loving · question • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 |
| event\_trade · 24 | Lute Strings #13709 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Fabian.lua#L25) Hmmmm, gentlefolk, gratitude, kindness, thanks, cross · gratitude, trade, question • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward An Etched Silver Coin #13710 · XP 5000 · coin 0c math.random(20)s math.random(10)g 1p |
| event\_trade · 36 | An Etched Silver Coin #13710 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Fabian.lua#L37) Dionna, Farewell, obligated, although, honesty, friend, honest · request, gratitude, trade, question • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward Note from Fabian #13708 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01083

**Giz Dinree** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Giz_Dinree.lua)

NPC candidates 10177

**Inputs** · hail / sent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Giz_Dinree.lua#L3) Excuse, alone, hopes, came |
| event\_say · 4>5 | e.message:findi("sent") → player:GetFaction(NPC) \<= 4 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Giz_Dinree.lua#L6) You're, Seafarer's, Roost, Lyda's, Tani, Neriak, daughter, hunting, mission, return, alive · request, hunt, question |
| event\_say · 4>7 | e.message:findi("sent") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Giz_Dinree.lua#L8) Ebon, Mask, Master, Hekzin, business, nothing, things, upset, done |
| event\_say · 4>9 | e.message:findi("sent") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Giz_Dinree.lua#L10) Ebon, Mask, approach, member, quite, smart, bold · standing |
| event\_trade · 17 | A Sealed Letter #18844 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Giz_Dinree.lua#L18) attempted, overboard, careful, problem, harbor · warning • QuestReward exp 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01084

**Gord Smith** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gord_Smith.lua)

NPC candidates 10048

**Inputs** · hail / buckler / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gord_Smith.lua#L3) \[seafarers' buckler / seafarers' weapons\] · Gord's, Smithy, assortment, seafarers', buckler, weapons, welcome · greeting, question • DoAnim 49 |
| event\_say · 5 | e.message:findi("buckler") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gord_Smith.lua#L6) Seafarers, Freeport, attempting, frequently, interested, seafarers', bucklers |
| event\_say · 7 | e.message:findi("weapon") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gord_Smith.lua#L8) Seafarers, Freeport, Daggers, appropriate, attempting, interested, seafarers', corrosive |

## T01085

**Gregor Nasin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua)

NPC candidates 10171

**Inputs** · hail / exotic drinks / barkeep's compendium / exotic ingredients / kiola nut / erud's Tonic / honey jum / koalindl fish / clurg / Brunar

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L3) \[exotic drinks\] · Sit, originality, lacking, create, drinks, exotic |
| event\_say · 4 | e.message:findi("exotic drinks") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L5) \[Barkeep's Compendium / exotic ingredients\] · Interested, Barkeep's, Compendium, ingredients, attempting, called, create, drinks · question |
| event\_say · 6 | e.message:findi("barkeep's compendium") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L7) \[Clurg / exotic ingredients\] · Freeport, East, Clurg, ingredients, experiment, littering, returned, amongst · directions |
| event\_say · 8 | e.message:findi("exotic ingredients") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L9) \[kiola nut / Erud's Tonic / honey jum / Koalindl fish / Barkeep's Compendium\] · Erud's, Tonic, Koalindl, Barkeep's, Compendium, Whoever, ingredients, returned, desire, longer, honey |
| event\_say · 10 | e.message:findi("kiola nut") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L11) Qeynos, Erudin, Ocean, Tears, territories, between, islands, usually, found |
| event\_say · 12 | e.message:findi("erud's Tonic") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L13) Found, Erudin, Qeynos, ingredient, forbidden, customer, frequent, assured · conflict |
| event\_say · 14 | e.message:findi("honey jum") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L15) Honey, Rivervale, shopkeeper, community, purchased, somewhere, halfling |
| event\_say · 16 | e.message:findi("koalindl fish") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L17) Koalindl, Qeynos, Jahnda's, Pool, Temple, Life, obtaining, ferocity, magical, members, problem |
| event\_say · 18 | e.message:findi("clurg") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L19) Ask, Maybe, heard, ogre |
| event\_say · 20 | e.message:findi("Brunar") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L21) Brunar, fisherman, supplied, catches, halibut, humble · trade, question |
| event\_trade · 29 | Erud's Tonic #13118 + Koalindl Fish #13383 + Honey Jum #13952 + Kiola Nut #13340 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L30) \[Clurg\] · Barkeep, Compendium, Whoops, Maybe, Clurg, ingredient, magically, mentioned, useless, closed · request, gratitude • Faction Coalition of Tradefolk Underground #336 5 • Faction Coalition of Tradefolk #229 5 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward Barkeep Compendium #13379 · XP 200 · coin 0c 0s 0g 2p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gregor_Nasin.lua#L43) Brunar, fisherman, storeroom, catches, earlier, better · request, gratitude |

## T01086

**Gren Frikniller** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gren_Frikniller.lua)

NPC candidates 10122

**Inputs** · hail / sister \| falia / rivervale / elisi

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gren_Frikniller.lua#L4) \[sister\] · Aya, Gren, Frikniller, Niller, Killer, killer', person, sister, howdy, money · request, greeting · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gren_Frikniller.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("sister") or e.message:findi("falia") → player:GetFactionValue(NPC) \>= -500 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gren_Frikniller.lua#L10) Falia, Rivervale, North, Freeport, traveled, haven't, staying, chance, letter · request, directions, gratitude, question · variable • SummonCursorItem Letter to Falia #18925 |
| event\_say · 8>12 | e.message:findi("sister") or e.message:findi("falia") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gren_Frikniller.lua#L13) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 15 | e.message:findi("rivervale") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gren_Frikniller.lua#L16) Rivervale, Fizzlethorpe, Grenny, Suddenly, defending, friendly, murderer, tweren't, believe · gratitude, question |
| event\_say · 17 | e.message:findi("elisi") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gren_Frikniller.lua#L18) Elisi, She's, Dang, protect, usually, pretty, smart, sworn |
| event\_trade · 25 | Broken Heirloom Necklace #13159 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gren_Frikniller.lua#L26) What's, Grandpa, Frikniller's, Poor, Bah, Here's, copperless, necklace, efforts, broken, gramps · gratitude, trade, question · variable • Faction Coalition of Tradefolk Underground #336 10 • Faction Coalition of Tradefolk #229 10 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward none · XP 200 · coin math.random(10)c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gren_Frikniller.lua#L39) Yea, Bite, shorty, tongue, shut |

## T01087

**Grendig** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Grendig.lua)

NPC candidates 10127

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Grendig.lua#L3) Kaladim, Dwarves, stomachs, arrived, journey, lighter, recover · request, directions, greeting |

## T01088

**Groflah Steadirt** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua)

NPC candidates 10195

**Inputs** · hail / celebration / ariska / pietro zarn / tumpy tonics

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L3) \[celebration / Tumpy Tonics\] · Join, Alas, Tumpy, Tonics, celebration, drinks · greeting · variable |
| event\_say · 4 | e.message:findi("celebration") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L5) Freeport, Militia, Luckily, themselves, grandma, best, feel, grog |
| event\_say · 6 | e.message:findi("ariska") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L7) \[Pietro Zarn\] · Ariska, Zimel, Halas, Kaladim, Pietro, Zarn, disappeared, knowledge, somewhere, involve, learned |
| event\_say · 8 | e.message:findi("pietro zarn") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L9) While, Lavastorm, Mountains, Innoruuk, Ariska, Suddenly, Pietro, Zarn, Soulfire, importantly, unattended, traveling, apparent, happened |
| event\_say · 10 | e.message:findi("tumpy tonics") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L11) Lets, rememeber, indeed, drink, kiola, means · request |
| event\_trade · 19 | A tattered flier #18818 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L20) Zimel's, Blades, Hmmmm, Read, Ariska, afterward, markings, probably, hanging, though · trade • QuestReward A tattered flier #18819 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Laken\_Boorheez · 10003, 0, 0, -920, -210, -52.1, 0 |
| event\_trade · 23 | Tumpy Tonic #12114 + Tumpy Tonic #12114 + Tumpy Tonic #12114 + Tumpy Tonic #12114 |  |
| event\_trade · 25 | Tumpy Tonic #12114 + Tumpy Tonic #12114 + Tumpy Tonic #12114 |  |
| event\_trade · 27 | Tumpy Tonic #12114 + Tumpy Tonic #12114 |  |
| event\_trade · 29 | Tumpy Tonic #12114 |  |
| event\_trade · 33 | Tumpy\_Tonic \> 0 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L35) Excuse, facilities, dwarf's, telling, little, missed • Faction Coalition of Tradefolk #229 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Knights of Truth #281 10 • Faction Merchants of Qeynos #291 7 • QuestReward none · XP 15 · coin math.random(10)c math.random(10)s math.random(2)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 55 | e.signal == 1 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L56) Aye, together, races, world, live, show |
| event\_signal · 58 | e.signal == 2 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L59) That's, Them, smelly, can't, count, ogres |
| event\_signal · 61 | e.signal == 4 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L62) Antonius, Bayle, badly, speak |
| event\_signal · 64 | e.signal == 7 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Groflah_Steadirt.lua#L65) Sing, Sir, Lucan, Lere, d'lere, friend, people, lass |

## T01089

**Guard Bittmin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua)

NPC candidates 10174

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bittmin.lua#L21) nonsense, heard, speak, thing · question |

## T01090

**Guard Bribbely** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bribbely.lua)

**Inputs** · nadox

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nadox") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bribbely.lua#L3) Sounds, You're, investigate, adventurer, supposed, clues, troll · question |
| event\_trade · 12 | ? #55003 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Bribbely.lua#L13) \[Crypts of Nadox\] · Bribbely, Jasmine, Guard, Freeport, Broken, Skull, Rock, Crypts, Nadox, Further, Stonebrunt, investigating, investigator', distribution · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01091

**Guard Drake** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua)

NPC candidates 10110

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Drake.lua#L21) nonsense, heard, speak, thing · question |

## T01092

**Guard Dreikin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua)

NPC candidates 10148

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Dreikin.lua#L21) nonsense, heard, speak, thing · question |

## T01093

**Guard Fentallin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua)

NPC candidates 10084

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Fentallin.lua#L21) nonsense, heard, speak, thing · question |

## T01094

**Guard Goemin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua)

NPC candidates 10024

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Goemin.lua#L21) nonsense, heard, speak, thing · question |

## T01095

**Guard Hirazen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua)

NPC candidates 10015

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Hirazen.lua#L21) nonsense, heard, speak, thing · question |

## T01096

**Guard Nekropo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua)

NPC candidates 10085

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nekropo.lua#L21) nonsense, heard, speak, thing · question |

## T01097

**Guard Nlool** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua)

NPC candidates 10151

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Nlool.lua#L21) nonsense, heard, speak, thing · question |

## T01098

**Guard Orpheen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua)

NPC candidates 10142

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Orpheen.lua#L21) nonsense, heard, speak, thing · question |

## T01099

**Guard Popal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua)

NPC candidates 10168

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Popal.lua#L21) nonsense, heard, speak, thing · question |

## T01100

**Guard Quallith** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua)

NPC candidates 10143

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Quallith.lua#L21) nonsense, heard, speak, thing · question |

## T01101

**Guard Ranlan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua)

NPC candidates 10103

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ranlan.lua#L21) nonsense, heard, speak, thing · question |

## T01102

**Guard Sheg** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua)

NPC candidates 10057

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Sheg.lua#L21) nonsense, heard, speak, thing · question |

## T01103

**Guard Topplo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua)

NPC candidates 10056

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Topplo.lua#L21) nonsense, heard, speak, thing · question |

## T01104

**Guard Ullindin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua)

NPC candidates 10055

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Ullindin.lua#L21) nonsense, heard, speak, thing · question |

## T01105

**Guard Wytiffin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua)

NPC candidates 10054

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Wytiffin.lua#L21) nonsense, heard, speak, thing · question |

## T01106

**Guard Xyxax** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua)

NPC candidates 10020

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Xyxax.lua#L21) nonsense, heard, speak, thing · question |

## T01107

**Guard Yandellen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua)

NPC candidates 10022

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Yandellen.lua#L21) nonsense, heard, speak, thing · question |

## T01108

**Guard Zeph** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua)

NPC candidates 10018

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zeph.lua#L21) nonsense, heard, speak, thing · question |

## T01109

**Guard Zintrin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua)

NPC candidates 10027

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Guard_Zintrin.lua#L21) nonsense, heard, speak, thing · question |

## T01110

**Gunex Eklar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gunex_Eklar.lua)

NPC candidates 10099

**Inputs** · hail / follow the path of rage / important task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gunex_Eklar.lua#L4) \[follow the path of rage\] · Begone, Shadowknight, Dismal, Rage, instruction, leaders, follow, teach, busy · directions, standing |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("follow the path of rage") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gunex_Eklar.lua#L6) \[important task\] · Dismal, Rage, Shadowknights, Clerics, Dark, Arts, Necromancers, Warriors, Quan, Nektogo, Freeport, construction, aggressions, colleagues · request • SummonCursorItem Note to Quan Nektogo #19845 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("important task") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gunex_Eklar.lua#L9) Sentries, Passion, Raenna, Griff, Knights, Truth, Freeport, Militia, Mar, Seek, sympathizers, incompetent, individual, attention · hunt, directions |
| event\_say · 11>12 | otherwise → e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gunex_Eklar.lua#L13) Begone, Shadowknight, Dismal, Rage, instruction, leaders, follow, teach, busy · directions, standing |
| event\_trade · 21 | Raenna Griff's Head #19934 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Gunex_Eklar.lua#L22) Militia, Dull, Dismal, Long, Sword, Sharpened, Giant, Rattlesnake, Skin, Quan, Nektogo, accomplished, preparations, sharpening · request • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Dull Dismal Long Sword #19923 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01111

**Harkin Duskfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Harkin_Duskfoot.lua)

NPC candidates 10107

**Inputs** · hail / message

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Harkin_Duskfoot.lua#L3) Guard, reminds, always, down, duty, fine · greeting, question · variable • signal Beur\_Tenlah · 10106, 1 |
| event\_say · 5 | e.message:findi("message") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Harkin_Duskfoot.lua#L6) Janam, West, Freeport, Theater, Tranquil, Rebby, Anyway, hanging, message, usually, front, reply · request, directions · variable • SummonCursorItem Note to Janam #18015 |
| event\_signal · 13 | e.signal == 1 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Harkin_Duskfoot.lua#L14) \[message\] · Bah, Don't, Janam, West, Freeport, important, message, friend, listen, little · directions, trade, conflict |
| event\_signal · 15 | e.signal == 2 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Harkin_Duskfoot.lua#L16) Yeah, Bwa, stinky, shut, tall, ugly |
| event\_trade · 23 | Note to Harkin #18016 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Harkin_Duskfoot.lua#L24) Elisi, efforts, hears, loyal, makes, quick · request · variable • Faction Coalition of Tradefolk Underground #336 20 • Faction Coalition of Tradefolk #229 20 • Faction Carson McCabe #329 2 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 3 • QuestReward Used Merchants Gloves #1054 · XP 1500 · coin math.random(10)c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01112

**Heneva Jexsped** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Heneva_Jexsped.lua)

NPC candidates 10121

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Heneva_Jexsped.lua#L3) bugging, quit · greeting · variable |
| event\_trade · 10 | A tattered note #18855 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Heneva_Jexsped.lua#L11) glimmer, welcome, friend, slight, eyes · greeting • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Old Stained Robe\* #13565 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01113

**Henna Treghost** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Henna_Treghost.lua)

NPC candidates 10172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sing", 1040000 |
| event\_timer · 8>18 | e.timer == "sing" → song == 1 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Henna_Treghost.lua#L19) Let's, music, hear |
| event\_timer · 8>20 | e.timer == "sing" → song == 2 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Henna_Treghost.lua#L21) Music |
| event\_timer · 8>22 | e.timer == "sing" → song == 3 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Henna_Treghost.lua#L23) Play, music, bard |
| event\_timer · 8>24 | e.timer == "sing" → song == 4 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Henna_Treghost.lua#L25) Let's, liven |
| event\_timer · 8>26 | e.timer == "sing" → song == 5 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Henna_Treghost.lua#L27) Try, cheer, place, bard |
| event\_timer · 8>28 | e.timer == "sing" → song == 6 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Henna_Treghost.lua#L29) bards, drink, music, grog · trade, question |
| event\_timer · 8>30 | e.timer == "sing" → song == 7 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Henna_Treghost.lua#L31) Sing, melody |
| event\_timer · 8 | e.timer == "sing" | signal Trolon\_Lightleer · 10141, 1 • signal Branis\_Noolright · 10158, 1 • signal Palana\_Willin · 10165, 1 |

## T01114

**Ikthar Fireheart** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Ikthar_Fireheart.lua)

NPC candidates 10081

**Inputs** · hail / necessary ore / techniques of crafting field plate / folded sheet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Ikthar_Fireheart.lua#L3) \[necessary ores\] · necessary, looking, plenty, sturdy, field |
| event\_say · 4 | e.message:findi("necessary ore") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Ikthar_Fireheart.lua#L5) \[techniques of crafting field plate\] · Field, Unfortunately, protection, techniques, crafting, infested, instruct |
| event\_say · 6 | e.message:findi("techniques of crafting field plate") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Ikthar_Fireheart.lua#L7) \[folded sheets\] · Field, Freeport, West, Different, appropriate, jointing, amounts, backing, crafted · directions |
| event\_say · 8 | e.message:findi("folded sheet") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Ikthar_Fireheart.lua#L9) Folded, Freeport, Qeynos, Royal, Forge, Field, Helms, Breastplates, fashioned, gauntlets, pauldrons, vambraces, standard |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01115

**Imxil Tbrow** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Imxil_Tbrow.lua)

NPC candidates 10012

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Imxil_Tbrow.lua#L5) includes, anyone, desire, speak |
| event\_signal · 23 | e.signal == 1 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Imxil_Tbrow.lua#L24) conquering, easier, ahead, fools, unite • signal Plnorrick\_Spinecracker · 10163, 10 |
| event\_signal · 26 | e.signal == 2 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Imxil_Tbrow.lua#L27) housebroken, halfwit, ogres, pets |
| event\_signal · 29 | e.signal == 4 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Imxil_Tbrow.lua#L30) Teir, Dal, reckoned, teir'dal, cower, force, true |
| event\_signal · 32 | e.signal == 5 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Imxil_Tbrow.lua#L33) Teir, Dal, teir'dal, circles, greater, magic |
| event\_signal · 35 | e.signal == 7 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Imxil_Tbrow.lua#L36) Sir, Lucan, Lere, Teir, Dal, teir'dal, destiny, d'lere, glory, seek · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01116

**Innkeep Hunter** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Hunter.lua)

NPC candidates 10059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Full Muffin Crate #1839 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Hunter.lua#L6) obviously, business, promised, muffins, payment • Faction Aviak #63 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 12 | Bag of Bread Loaves #1838 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Hunter.lua#L13) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction Aviak #63 4 • Faction Knights of Truth #281 4 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 4 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01117

**Innkeep Nasumi** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Nasumi.lua)

NPC candidates 10058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Full Muffin Crate #1839 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Nasumi.lua#L6) business, exactly, looking, trouble, shelf · trade, standing • Faction Aviak #63 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 12 | Bag of Bread Loaves #1838 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Nasumi.lua#L13) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction Aviak #63 4 • Faction Knights of Truth #281 4 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 4 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01118

**Innkeep Paggie** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Paggie.lua)

NPC candidates 10042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Paggie.lua#L3) You'll, stocked, fully, goods, happy, usual · greeting · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Paggie.lua#L11) business, exactly, looking, trouble, shelf · trade, standing • Faction Aviak #63 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 17 | Bag of Bread Loaves #1838 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Paggie.lua#L18) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction Aviak #63 4 • Faction Knights of Truth #281 4 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 4 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01119

**Innkeep Rastle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Rastle.lua)

NPC candidates 10043

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Rastle.lua#L3) Business, baked, goods, items, stock, days · greeting · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Rastle.lua#L11) obviously, business, promised, muffins, payment • Faction Aviak #63 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 17 | Bag of Bread Loaves #1838 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Innkeep_Rastle.lua#L18) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction Aviak #63 4 • Faction Knights of Truth #281 4 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 4 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01120

**Jenna Smith** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jenna_Smith.lua)

NPC candidates 10046

**Inputs** · hail / armor / method / infused ring / strange temper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jenna_Smith.lua#L3) \[armor\] · Sir, Ranlon's, Issilyn, interesting, moment, armor, forge, heard · standing, question · variable |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jenna_Smith.lua#L5) \[method\] · Already, individuals, honourable, impressive, pioneered, unrusting |
| event\_say · 6 | e.message:findi("method") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jenna_Smith.lua#L7) \[infused rings\] · Freeport, Traditional, Forge, Isn't, constructed, chainmail, infused, leather, pattern · question |
| event\_say · 8 | e.message:findi("infused ring") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jenna_Smith.lua#L9) \[strange temper\] · Velium, However, strengthening, strengthens, technique, quality, strange |
| event\_say · 10 | e.message:findi("strange temper") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jenna_Smith.lua#L11) Downz, Issilyn, Freeport, bustling, question, acquire, baffles, earshot · trade |

## T01121

**Jerra Renlock** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua)

NPC candidates 10126

**Inputs** · hail / dismal priest boots / dismal priest bracer / dismal priest breastplate / dismal priest gauntlets / dismal priest greaves / dismal priest helm / dismal priest vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L3) Freeport, Militia, interested, ridiculous, imposed, nothing, money · trade, question |
| event\_say · 4 | e.message:findi("dismal priest boots") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L5) Dismal, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Coyote, Pelts, Large, Fire • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 7 | e.message:findi("dismal priest bracer") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L8) Dismal, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Sand, Scarab, Hatchling • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 10 | e.message:findi("dismal priest breastplate") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L11) Dismal, Breastplate, Water, Flask, Crude, Mold, Iron, Coyote, Pelt, Giant, Fire, Beetle, Carapace, Tergites • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 13 | e.message:findi("dismal priest gauntlets") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L14) Dismal, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Coyote, Pelt, Sand, Scarab, Hatchling • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 16 | e.message:findi("dismal priest greaves") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L17) Dismal, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Coyote, Pelts, Large, Fire, Beetle • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 19 | e.message:findi("dismal priest helm") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L20) Dismal, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Sand, Scarab, Hatchling, Eyes • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 22 | e.message:findi("dismal priest vambraces") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L23) Dismal, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Coyote, Pelt, Large, Fire • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_trade · 31 | Note to Jerra Renlock #19844 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L32) \[dismal priest helm / dismal priest bracer / dismal priest gauntlets / dismal priest boots / dismal priest vambraces / dismal priest greaves / dismal priest breastplate\] · Zhem, Mail, Assembly, Kit, breastplate, associate, construct, gauntlets, materials • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Refined Dismal Flail #19927 + Giant Rattlesnake Skin #19852 | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jerra_Renlock.lua#L35) Priest, Rage, rattlesnake, substance, fashions, polishes, glowing • QuestReward Dismal Rage Flail #19939 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01122

**Jheron Felkis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jheron_Felkis.lua)

NPC candidates 10130

**Inputs** · hail / shipment of book

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jheron_Felkis.lua#L3) \[shipment of books\] · Settled, shipment, traveler, deliver, aren't, books · request, greeting, question |
| event\_say · 4 | e.message:findi("shipment of book") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jheron_Felkis.lua#L5) Umvera, Dekash, Erudin, librarian, shipments, typically, position, promoted |
| event\_trade · 12 | Tesch Val Compilation #18508 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jheron_Felkis.lua#L14) Umvera, intersting, schooling, father's, forever, afford · standing, question • QuestReward Pawbook #18510 · exp 2500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01123

**Jyle Windshot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jyle_Windshot.lua)

NPC candidates 10175

**Inputs** · hail / treant wood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jyle_Windshot.lua#L3) Nice, people's, barging, company, looking, problem · greeting, question |
| event\_say · 4 | e.message:findi("treant wood") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jyle_Windshot.lua#L5) Hmm, 2, Faydark, Champion, Tunic, shards, treant, nifty, trade, gold · trade, question |
| event\_trade · 12 | Dirty Green Tunic\* #13536 + gold 2 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Jyle_Windshot.lua#L13) Mostly, Highkeep, lantern, friend, thanks, night, card · gratitude • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 1 • Faction Clerics of Tunare #226 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • QuestReward pool Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| a wooden heart #12334 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01124

**Kargek Redblade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Kargek_Redblade.lua)

NPC candidates 10117

**Inputs** · hail / wenden / scabbard / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Kargek_Redblade.lua#L3) Kargek, Wenden, extremely, scabbard, strapped, speaks, drawn · greeting, question |
| event\_say · 4 | e.message:findi("wenden") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Kargek_Redblade.lua#L5) Wenden, probably, question, standing, answers, partner |
| event\_say · 6 | e.message:findi("scabbard") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Kargek_Redblade.lua#L7) \[favor\] · heirloom, behind, family, little, favor |
| event\_say · 8 | e.message:findi("favor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Kargek_Redblade.lua#L9) Feerrott, Oknoggin, Stonesmacker, appreciate, associate, somewhere, wandering, deliver · request, gratitude • SummonCursorItem Wax Sealed Note #20673 |
| event\_trade · 17 | Tenal's note to Kargek #20684 + Spiroc Wingblade #20679 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Kargek_Redblade.lua#L18) Kargek, Place, Gartrog, Seems, Antonica, Wayfarer's, Brotherhood, discovered, addresses, discovery, scattered, dungeons · gratitude, standing, question • QuestReward Red Scabbard #17859 · XP 1000000 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Tiny Lute #20674 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Kargek_Redblade.lua#L21) Tenal, delivering, associate, scabbard, brother, history · request, directions, gratitude • QuestReward Redblade's Legacy #18083 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01125

**Konious Eranon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Konious_Eranon.lua)

NPC candidates 10120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Konious_Eranon.lua#L3) Konious, Eranon, Master, Enchanter, Innoruuk, Nexvok, all-powerful, assistant, follower, devoted, mighty · greeting |
| event\_trade · 10 | A tattered note #18856 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Konious_Eranon.lua#L11) Nex, volunteer, another, friend, sucker, let's • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Blood Spotted Robe\* #13566 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01126

**Lenka Stoutheart** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua)

NPC candidates 10136

**Inputs** · hail / toala sent me / beast / kunark run / Firiona Vie / journal strongbox / Bronto

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and (fac \<= 5) | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L5) Heed, dangerous, stranger, blood, parts, words · conflict • signal Bronto\_Thudfoot · 10135, 10 |
| event\_say · 7 | e.message:findi("hail") and (fac \> 5) | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L8) Run, Wolves, North, presence, tolerate · directions |
| event\_say · 9 | e.message:findi("toala sent me") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L10) \[Beast\] · Beast, Bronto, Ask, containing, courtesy, herself, voucher, friend |
| event\_say · 11 | e.message:findi("beast") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L12) \[Kunark run / Bronto\] · You're, Blue, Beast, Norrath, Kunark, Bronto, designed, fastest, joking, heard, three · question |
| event\_say · 13 | e.message:findi("kunark run") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L14) \[Firiona Vie\] · Kunark, Freeport, Firiona, Vie, inspections, dangerous, splinters, avoiding, unwanted · hunt |
| event\_say · 15 | e.message:findi("Firiona Vie") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L16) Firiona, Vie, Kunark, Every, Blue, Beast, improvements, impervious, continent, supplies, attacks |
| event\_say · 17 | e.message:findi("journal strongbox") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L18) Academy, Arcane, Science, Ocean, Tears, Freeport, Militia, Mostly, Directly, strongbox, panicked, alcohol, boarded, dropped • set\_global "strongbox", "1", 7, "H1" |
| event\_say · 20 | e.message:findi("Bronto") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L21) \[Beast\] · Together, Beast, mechanical, superior, skilled, trusted, aboard · directions |
| event\_trade · 28 | Boat Beacon #13818 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L29) Erudite, Palatos, Freeport, drinking, portrait, anymore, beacon, guess • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 1 • Faction Heretics #265 1 • Faction High Guard of Erudin #267 1 • QuestReward Ak'Anon's Portrait #12146 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | L.S. Pouch #13814 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lenka_Stoutheart.lua#L37) Hmmmm, Darn, stealing, voucher, thanks, though, drink · gratitude, trade • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • QuestReward pool Snapped Pole #13922 \| Moggok's Right Eye #13923 · XP 200 · coin 0c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01127

**Lozani** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lozani.lua)

NPC candidates 10156

**Inputs** · hail / orc oracles / oracle scroll / apprentice cantrips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lozani.lua#L3) \[orc oracles\] · Lozani, Scribe, Supreme, Eldritch, Collective, Library, Mechanimagica, Anon, Crushbone, Kerra, Ridge, Better, knowledge, languages · greeting |
| event\_say · 4 | e.message:findi("orc oracles") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lozani.lua#L5) \[oracle scrolls / apprentice cantrips\] · Heard, Argh, Gemchopper, interrogating, rat-carcass, apprentice, beginning, cantrips · question |
| event\_say · 6 | e.message:findi("oracle scroll") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lozani.lua#L7) Orc, Mere, Nothing, illegible, decipher, scrolls, oracle, shaman · request, trade, question |
| event\_say · 8 | e.message:findi("apprentice cantrips") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lozani.lua#L9) Orc, Child's, Sometimes, Nothing, apprentice, necromancy, difficult, illegible, knowledge · request |

## T01128

**Lunce Nasin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lunce_Nasin.lua)

NPC candidates 10011

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lunce_Nasin.lua#L3) Looking, empty, room · greeting, question |

## T01129

**Lyda Nasin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lyda_Nasin.lua)

NPC candidates 10193

**Inputs** · hail / ship.\* docking

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lyda_Nasin.lua#L3) Isn't, Freeport, grandest, upstairs, watching, docking, someone · directions, question |
| event\_say · 4 | e.message:findi("ship.\* docking") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Lyda_Nasin.lua#L5) Oooh, hear, pull, ship • start 29 |

## T01130

**Marv Orilis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua)

NPC candidates 10124

**Inputs** · hail / recently joined / protective clothing / rage sorcerer cap / rage sorcerer wristband / rage sorcerer gloves / rage sorcerer boots / rage sorcerer sleeves / rage sorcerer pantaloons / rage sorcerer robe / staff of dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L3) \[recently joined\] · Dismal, Rage, necromancers, enchanters, magicians, recently, sorcerer · question |
| event\_say · 4 | e.message:findi("recently joined") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L5) \[protective clothing / Staff of Dismal Rage\] · Dismal, Rage, Under, Opal, Darkbriar, Innoruuk, Prince, Hate, Staff, practitioner, protective, obtaining, outfitted, sorcerers · request, greeting |
| event\_say · 6 | e.message:findi("protective clothing") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L7) \[rage sorcerer cap / rage sorcerer wristband / rage sorcerer gloves / rage sorcerer boots / rage sorcerer sleeves / rage sorcerer pantaloons / rage sorcerer robe\] · Curing, Kit, pantaloons, depending, materials, wristband, clothing · question • SummonCursorItem Curing Kit #17125 |
| event\_say · 9 | e.message:findi("rage sorcerer cap") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L10) \[silk thread\] · Rage, Sorcerer, Cap, Curing, Kit, Tattered, Pattern, components, hatchling, necessary, combine, monster • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 12 | e.message:findi("rage sorcerer wristband") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L13) \[silk thread\] · Rage, Sorcerer, Wristband, Curing, Kit, Tattered, Pattern, rattlesnake, components, hatchling, necessary, combine • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 15 | e.message:findi("rage sorcerer gloves") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L16) \[silk thread\] · Rage, Sorcerer, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, spiderling, hatchling, necessary, combine • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 18 | e.message:findi("rage sorcerer boots") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L19) \[silk thread\] · Rage, Sorcerer, Boots, Curing, Kit, Tattered, Boot, Pattern, components, hatchling, necessary, combine, monster • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 21 | e.message:findi("rage sorcerer sleeves") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L22) \[silk thread\] · Rage, Sorcerer, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, monster, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 24 | e.message:findi("rage sorcerer pantaloons") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L25) \[silk thread\] · Rage, Sorcerer, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, necessary, combine, monster, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 27 | e.message:findi("rage sorcerer robe") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L28) \[silk thread\] · Rage, Sorcerer, Robe, Curing, Kit, Tattered, Pattern, components, necessary, tarantula, combine, monster • SummonCursorItem Tattered Robe Pattern #11395 |
| event\_say · 30 | e.message:findi("staff of dismal rage") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L31) Dismal, Rage, Freeport, Lately, Arcane, Scientists, Yovik, Splegle, Opal, Darkbriar, inquisitive, completed, destroyed, questions · request, directions |
| event\_trade · 38 | Yovik Splegle's Head #19935 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Marv_Orilis.lua#L39) Poor, Yovik, Splegle, Haha, Excellent, Quickly, Rough, Hewn, Dismal, Staff, Rage, rattlesnake, construct, scarab · request · variable • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Rough Hewn Dismal Staff #19924 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 44 | Rough Hewn Dismal Staff #19924 + Giant Rattlesnake Skin #19852 + Giant Leaf Scarab Eye #19936 | Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Staff of Dismal Rage #19941 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01131

**Nesin Tapper** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nesin_Tapper.lua)

NPC candidates 10051

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nesin_Tapper.lua#L3) fancy, order |

## T01132

**Nestral TGaza** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nestral_TGaza.lua)

NPC candidates 10105

**Inputs** · hail / help / janam and rebby / stanos / highpass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nestral_TGaza.lua#L3) \[help\] · Barely, employed, someone, lately, really, alone · greeting · variable |
| event\_say · 4 | e.message:findi("help") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nestral_TGaza.lua#L5) \[Janam and Rebby's\] · Yea, Geez, Start, Janam, Rebby's, someone, things · question |
| event\_say · 6 | e.message:findi("janam and rebby") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nestral_TGaza.lua#L7) Janam, Rebby, Theater, Tranquil, Ashen, Order, West, Freeport, Don't, merchants, unnoticed, efforts, rascals, someone · request, directions · variable • SummonCursorItem Message to Rebby #18923 |
| event\_say · 9 | e.message:findi("stanos") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nestral_TGaza.lua#L10) Damnation, Stanos, Certain, looking, people · question |
| event\_say · 11 | e.message:findi("highpass") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nestral_TGaza.lua#L12) information, ears, goes · gratitude |
| event\_trade · 19 | Rebby's Rat Whiskers #13158 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nestral_TGaza.lua#L20) done · gratitude · variable • Faction Coalition of Tradefolk Underground #336 10 • Faction Coalition of Tradefolk #229 10 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward none · XP 62 · coin 7c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01133

**Netuk Phenzon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Netuk_Phenzon.lua)

NPC candidates 10101

**Inputs** · hail / mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Netuk_Phenzon.lua#L3) \[mission\] · Innoruuk, citizens, services, mission, welcome, fellow · greeting · variable |
| event\_say · 4>5 | e.message:findi("mission") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Netuk_Phenzon.lua#L6) Groflah, Steadirt, Freeport, End, frequents, miserable, parchment, business, evening · request |
| event\_say · 4>7 | e.message:findi("mission") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Netuk_Phenzon.lua#L8) dedication, discuss, matters, cause, prove |
| event\_say · 4>9 | e.message:findi("mission") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Netuk_Phenzon.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 100 and A tattered flier #18818 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Netuk_Phenzon.lua#L19) Innoruuk, returned, spread, proud, land • Faction Dismal Rage #271 30 • Faction Knights of Truth #281 -4 • Faction Opal Darkbriar #296 6 • QuestReward Spell: Siphon Strength #15343 · XP 500 · coin 0c math.random(0,15)s math.random(0,10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01134

**Nexvok Thirod** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nexvok_Thirod.lua)

NPC candidates 10119

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nexvok_Thirod.lua#L3) Nexvok, Dismal, Rage, Heneva, Konious, Zarn, People, Pietro, associates, services, provide, regular, course |
| event\_trade · 10 | A tattered note #18854 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Nexvok_Thirod.lua#L11) Fresh, worst, best, meat • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Dirty Torn Robe\* #13564 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01135

**Olunea Miltin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Olunea_Miltin.lua)

NPC candidates 10016

**Inputs** · hail / fish

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Olunea_Miltin.lua#L3) Try, Grub, Grog, patrons, supply, scare, fish, love · greeting, standing |
| event\_say · 4 | e.message:findi("fish") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Olunea_Miltin.lua#L5) exceptionally, family, filled, harbor, myself |
| event\_trade · 12 | Snapped Pole #13922 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Olunea_Miltin.lua#L13) stranger, another, seasons, afford, broken · gratitude • Faction The Freeport Militia #330 5 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • QuestReward Fishing Pole #13100 · XP 2000 · coin math.random(5)c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01136

**Opal Darkbriar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Opal_Darkbriar.lua)

NPC candidates 10094

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Opal_Darkbriar.lua#L3) excuse, prefer, alone, leave, left · greeting, standing |
| event\_trade · 10 | A tattered note #18742 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Opal_Darkbriar.lua#L11) Guild, welcome, let's, robe, work · greeting • Faction Opal Darkbriar #296 100 • Faction Dismal Rage #271 25 • Faction The Dead #239 25 • Faction Dark Reflection #238 25 • Faction Bloodsabers #221 25 • QuestReward Dark Stained Robe\* #13562 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01073

**Orc Centurion** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/10000.lua)

NPC candidates 10000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Large Crate of Mining Supplies #19930 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/10000.lua#L7) Arg • QuestReward Rough Blue Gem #19918 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01137

**Palana Willin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palana_Willin.lua)

NPC candidates 10165

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ready", 300000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palana_Willin.lua#L10) Nice, compositions, fine, hear, hope, meet · variable |
| event\_timer · 15 | e.timer == "ready" | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palana_Willin.lua#L16) cheerful, crowd • stop\_timer "ready" |
| event\_timer · 19 | e.timer == "bar" | stop\_timer "bar" • set\_timer "table", 1000 • signal Tlin\_Bowfright · 10186, signal • signal Tykar\_Renlin · 10157, signal • signal Plnorrick\_Spinecracker · 10163, signal • signal Biggle\_Limbokker · 10160, signal |
| event\_timer · 27 | e.timer == "table" | stop\_timer "table" • signal Sir\_Edwin\_Motte · 10199, signal • signal Talym\_Shoontar · 10182, signal • signal Imxil\_Tbrow · 10012, signal • signal Groflah\_Steadirt · 10195, signal |
| event\_signal · 43 | song == 1 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palana_Willin.lua#L44) Here's, Sir, Lucan, Looking, Freeport, remember, fights, rulers, leave, ruler · hunt, gratitude, standing • set\_timer "bar", 1000 |
| event\_signal · 47 | song == 2 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palana_Willin.lua#L48) Sir, Fear, Turgin, Under, encountered, buccaneer, harrassed, overseas, foolish · question |
| event\_signal · 49 | song == 3 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palana_Willin.lua#L50) Sir, Lucan, Off, Bayle, Freeport, citizens, crusade, charge, others, liked · directions, gratitude • set\_timer "bar", 1000 |
| event\_signal · 53 | song == 4 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palana_Willin.lua#L54) Soon, Antonius, Bail, Qeynos, beautiful, favorite, ultimate, conquer, nothing · request, greeting • set\_timer "bar", 1000 |
| event\_signal · 57 | song == 5 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palana_Willin.lua#L58) Life, Erudite, Hijinks, Seafarer, knowledge, lunches, schools, dreary, drinks • set\_timer "bar", 1000 |
| event\_signal · 61 | song == 6 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palana_Willin.lua#L62) Joffrey, Clay, Qeynos, Packed, Off, Put, Dumped, favorite, special, former, freeze, killed · standing • set\_timer "bar", 1000 |

## T01138

**Palatos Kynarn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palatos_Kynarn.lua)

NPC candidates 10112

**Inputs** · hail / captain / danaria sent me / portrait

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palatos_Kynarn.lua#L3) \[captain\] · Can't, captain, dilemma, anyone, desire, person · question |
| event\_say · 4 | e.message:findi("captain") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palatos_Kynarn.lua#L5) establishment, fine |
| event\_say · 6 | e.message:findi("danaria sent me") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palatos_Kynarn.lua#L7) \[captain\] · Danaria, misguided, business, captain, discuss, working · standing |
| event\_say · 8 | e.message:findi("portrait") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palatos_Kynarn.lua#L9) Hic, Danaria, portrait · request |
| event\_trade · 17 | Capt. Orlin's Spiced Ale #13817 + Capt. Orlin's Spiced Ale #13817 + Capt. Orlin's Spiced Ale #13817 + Capt. Orlin's Spiced Ale #13817 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palatos_Kynarn.lua#L18) Hic, Ask, Unnnhh, Prexus, beacon, gnomes, build, drink, boat · request • Faction Craftkeepers #231 2 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • Faction High Guard of Erudin #267 1 • QuestReward Beacon Mount #12145 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Boat Beacon #13818 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palatos_Kynarn.lua#L26) Lenka, Stoutheart, captain, mething, little, thanks, money · request, gratitude • Faction Craftkeepers #231 10 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • Faction Heretics #265 -1 • QuestReward none · XP 20000 · coin 0c 0s 0g 1p |
| event\_trade · 33 | Ak'Anon's Portrait #12146 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Palatos_Kynarn.lua#L34) Wise, Little, Bye, decision, reward, large, deed · gratitude • Faction Craftkeepers #231 5 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • Faction Heretics #265 -1 • QuestReward none · XP 200 · coin 0c 0s 0g 1p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01139

**Pietro Zarn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Pietro_Zarn.lua)

NPC candidates 10102

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Pietro_Zarn.lua#L4) Pietro, Zarn, Innoruuk, Begone, interest, nothing, common, expect, speaks · standing · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Pietro_Zarn.lua#L6) Blasphemer, Dismal, Rage, Run, ally, legs |
| event\_trade · 14 | A tattered note #18743 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Pietro_Zarn.lua#L15) \[trades\] · Innoruuk, Hopefully, Hall, Truth, Wear, Gunex, Eklar, battlefields, experienced, developing, available, gathering · request, conflict • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Faded Crimson Tunic\* #13561 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 20 | player:GetFactionValue(NPC) \>= 250 and Bayle List #18825 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Pietro_Zarn.lua#L21) Innoruuk, Rage, Use, commands, yourself, called, forces, hatred · gratitude, greeting • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Rage War Maul #12153 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01165

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 2 | NPC.BoatID == 770 or NPC.BoatID == 771 | signal Olunea\_Miltin · 10016, 1 |
| event\_enter\_zone · 4 | otherwise | signal Olunea\_Miltin · 10016, 2 |

## T01140

**Plnorrick Spinecracker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Plnorrick_Spinecracker.lua)

NPC candidates 10163

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Plnorrick_Spinecracker.lua#L3) change, spare · question |
| event\_signal · 14 | e.signal == 1 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Plnorrick_Spinecracker.lua#L15) together, strong, live |
| event\_signal · 17 | e.signal == 2 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Plnorrick_Spinecracker.lua#L18) Dumb, Plnorrick, ogres, bash |
| event\_signal · 20 | e.signal == 3 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Plnorrick_Spinecracker.lua#L21) Clap, Glug, Hic, love, song |
| event\_signal · 23 | e.signal == 5 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Plnorrick_Spinecracker.lua#L24) Smash, Erudin, destroyed, weak |
| event\_signal · 26 | e.signal == 10 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Plnorrick_Spinecracker.lua#L31) unite, face, fist • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(10012), 500 • signal Imxil\_Tbrow · 10012, 10 |

## T01141

**Quan Nektogo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua)

NPC candidates 10125

**Inputs** · hail / forge / dismal knight boots / dismal knight bracer / dismal knight breastplate / dismal knight gauntlets / dismal knight greaves / dismal knight helm / dismal knight vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L3) Sorry, Freeport, Militia, Coalition, Tradefolk, imposed, nothing, friend, moment, heavy · trade |
| event\_say · 4 | e.message:findi("forge") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L5) Freeport, Inside, buildings, weapons, armor, sold · directions |
| event\_say · 6 | e.message:findi("dismal knight boots") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L7) \[forge\] · Dismal, Knight, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Cat, Pelts, Large, Leaf • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 9 | e.message:findi("dismal knight bracer") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L10) \[forge\] · Dismal, Knight, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Cat, Pelt, Leaf, Scarab, Sternite • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 12 | e.message:findi("dismal knight breastplate") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L13) \[forge\] · Dismal, Knight, Breastplate, Water, Flask, Crude, Mold, Iron, Medium, Quality, Cat, Pelt, Giant, Leaf • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 15 | e.message:findi("dismal knight gauntlets") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L16) \[forge\] · Dismal, Knight, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Cat, Pelt, Leaf, Scarab • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 18 | e.message:findi("dismal knight greaves") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L19) \[forge\] · Dismal, Knight, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Cat, Pelts, Large, Leaf • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 21 | e.message:findi("dismal knight helm") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L22) \[forge\] · Dismal, Knight, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Cat, Pelt, Large, Leaf, Scarab • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 24 | e.message:findi("dismal knight vambraces") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L25) \[forge\] · Dismal, Knight, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Cat, Pelt, Large • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_trade · 33 | Sharpened Dismal Long Sword #19928 + Giant Rattlesnake Skin #19852 | [L34 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L34) rattlesnake, substance, fashions, polishes, enemies • QuestReward Dismal Rage Long Sword #19940 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Note to Quan Nektogo #19845 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Quan_Nektogo.lua#L37) \[dismal knight helm / dismal knight bracer / dismal knight gauntlets / dismal knight boots / dismal knight vambraces / dismal knight greaves / dismal knight breastplate\] · Sorry, Gunex, You'll, Mail, Assembly, Kit, breastplate, associate, construct, gauntlets, materials • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01142

**Raltur Caliskon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Raltur_Caliskon.lua)

NPC candidates 10100

**Inputs** · hail / serve innoruuk / mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Raltur_Caliskon.lua#L3) \[serve Innoruuk\] · Innoruuk, Soon, Dismal, Rage, Freeport, numbers, rampant, streets, welcome, within · greeting · variable |
| event\_say · 4 | e.message:findi("serve innoruuk") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Raltur_Caliskon.lua#L5) \[from the Shrine of Innoruuk\] · Wise, Dismal, Rage, Teir, Dal, Ours, Freeport, Militia, Sir, Lucan, Shrine, Innoruuk, Little, incompetence · request, directions, standing |
| event\_say · 6>7 | e.message:findi("mission") → not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Raltur_Caliskon.lua#L8) \[Bayle List\] · Antonius, Bayle, Visiting, Lady, Shae, Qeynos, List, information, returning, alliance, certain, clearly · request, directions |
| event\_trade · 16 | A Note #18816 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Raltur_Caliskon.lua#L17) \[mission\] · Antonius, Bayle, Knights, Truth, Dismal, Rage, Sir, Lucan, Lere, Innoruuk, infiltrators, shadowknight, alliance, pathetic • Faction Dismal Rage #271 20 • Faction Knights of Truth #281 -3 • Faction Opal Darkbriar #296 4 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Bayle List III #18810 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Raltur_Caliskon.lua#L23) Bayle, List, Rathmana, Allin, South, First, Venox, Tarkog, remaining, collect, deserts, mission, useless · request, directions • QuestReward Bayle List III #18810 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01143

**Rigg Nostra** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rigg_Nostra.lua)

NPC candidates 10128

**Inputs** · crate of pick head / bundle of hardwood shaft

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("crate of pick head") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rigg_Nostra.lua#L3) Grendig, Coalition, Tradefolk, Freeport, Inn, South, Gate, Kaladim, registered, convince', peddling, recently, arrived · directions |
| event\_say · 4 | e.message:findi("bundle of hardwood shaft") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rigg_Nostra.lua#L5) Jimble, Woodentoe, Freeport, Commonlands, Rivervale, Coalition, Tradefolk, occasionally, woodcrafts, convince', direction, traveling · directions |
| event\_trade · 12 | Bent Playing Card #19917 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rigg_Nostra.lua#L13) \[crate of pick heads / bundle of hardwood shafts\] · Excellent, Coalition, assistance, associate, collected, delivery, hardwood · request |
| event\_trade · 14 | Bundle of Hardwood Staves #19931 + Crate of Pick Axe Heads #19929 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rigg_Nostra.lua#L15) behind, fellow, thanks, crate, hand · gratitude · variable • QuestReward Large Crate of Mining Supplies #19930 · XP 0 · coin 0c 0s 0g 0p • spawn2 Orc\_Centurion · 10000, 0, 0, -144, -456, -52, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01144

**Rolfic Gohar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua)

NPC candidates 10184

**Inputs** · hail / forge / dismal warrior breastplate / dismal warrior helm / dismal warrior bracer / dismal warrior gauntlet / dismal warrior boot / dismal warrior vambrace / dismal warrior greave

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L3) struggling, merchant, purchase, trinkets, amongst · question |
| event\_say · 4 | e.message:findi("forge") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L5) freeport, forges · directions |
| event\_say · 6 | e.message:findi("dismal warrior breastplate") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L7) \[forge\] · Dismal, Warrior, Breastplate, Water, Flask, Crude, Mold, Iron, Coyote, Pelt, Dune, Tarantula, Thorax, Abdomen • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 9 | e.message:findi("dismal warrior helm") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L10) \[forge\] · Dismal, Warrior, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Desert, Tarantula, Eyes • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 12 | e.message:findi("dismal warrior bracer") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L13) \[forge\] · Dismal, Warrior, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Dune, Spiderling • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 15 | e.message:findi("dismal warrior gauntlet") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L16) \[forge\] · Dismal, Warrior, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Coyote, Pelt, Dune, Spiderling • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 18 | e.message:findi("dismal warrior boot") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L19) \[forge\] · Dismal, Warrior, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Coyote, Pelts, Dune • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 21 | e.message:findi("dismal warrior vambrace") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L22) \[forge\] · Dismal, Warrior, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Coyote, Pelt, Desert • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 24 | e.message:findi("dismal warrior greave") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L25) \[forge\] · Dismal, Warrior, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Coyote, Pelts, Desert, Tarantula • SummonCursorItem Crude Greaves Mold #19636 |
| event\_trade · 33 | Note to Rolfic Gohar #19843 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Rolfic_Gohar.lua#L34) \[dismal warrior helm / dismal warrior bracer / dismal warrior gauntlets / dismal warrior boots / dismal warrior vambraces / dismal warrior greaves / dismal warrior breastplate\] · Mail, Assembly, Kit, construction, breastplate, affordable, construct, endeavors • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01145

**Saxarivza Zexus** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Saxarivza_Zexus.lua)

NPC candidates 10185

**Inputs** · hail / devoted to innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Saxarivza_Zexus.lua#L3) \[devoted to Innoruuk\] · Salutations, High, Priest, Perrir, Innoruuk, Spires, followers, hierarchy, brother, devoted, among · directions, question · variable |
| event\_say · 4>5 | e.message:findi("devoted to innoruuk") → player:GetFactionValue(NPC) \>= -200 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Saxarivza_Zexus.lua#L6) Neriak, Spires, Innoruuk, Perrir, presence, requests, brother, inform, note · request · variable • SummonCursorItem note of recommendation #18148 |
| event\_say · 4>8 | e.message:findi("devoted to innoruuk") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Saxarivza_Zexus.lua#L9) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable • SummonCursorItem note of recommendation #18148 |

## T01146

**Sir Artanis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Artanis.lua)

**Inputs** · befallen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("befallen") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Artanis.lua#L3) Valeron, Dushire, Norrath, Knights, Truth, directly, monster, putting, someday, swiftly · request, directions |
| event\_trade · 10 | Scroll of the Burning Dead #18474 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Artanis.lua#L11) Marr, Burning, Dead, Marnek, stopped, blade · directions, question |
| event\_trade · 12 | Ghostly Bridle #31492 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Artanis.lua#L13) valiant, beyond, horses, master, grave • QuestReward Bridle of Sir Ariam #31496 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01147

**Sir Edwin Motte** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Edwin_Motte.lua)

NPC candidates 10199

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Edwin_Motte.lua#L3) Sir, Edwin, Motte, Freeport, championship, eradicator, creatures, encounter, greatness · greeting · variable |
| event\_signal · 14 | e.signal == 1 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Edwin_Motte.lua#L15) Let's, political, revelry, jests |
| event\_signal · 17 | e.signal == 2 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Edwin_Motte.lua#L18) Haha, Forgive, friends, laugh, ogre, true |
| event\_signal · 20 | e.signal == 3 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Edwin_Motte.lua#L21) Sir, Lucan, nobility |
| event\_signal · 23 | e.signal == 4 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Edwin_Motte.lua#L24) Antonius, supreme, fought, virtue, bayle, side |
| event\_signal · 26 | e.signal == 5 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Edwin_Motte.lua#L27) Bloody, fellows, can't, down, grog, keep |
| event\_signal · 29 | e.signal == 7 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Sir_Edwin_Motte.lua#L30) Bloody, Sir, Lucan, nothing, warrior, knight, mere |

## T01148

**SirensBane** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/SirensBane.lua)

NPC candidates 771

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 12 | e.wp == 9 | spawn\_condition "freporte", 3, 0 • spawn\_condition "freporte", 4, 0 |
| callback 17 · 12 | e.wp == 9 | MovePC 69, -10607, -2995, 20, 0 |

## T01149

**Soulbinder Grunson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Soulbinder_Grunson.lua)

NPC candidates 10191

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Soulbinder_Grunson.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Soulbinder_Grunson.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01150

**Stormbreaker** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Stormbreaker.lua)

NPC candidates 770

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 12 | e.wp == 9 | spawn\_condition "freporte", 3, 0 • spawn\_condition "freporte", 4, 0 |
| callback 17 · 12 | e.wp == 9 | MovePC 69, -10607, -2995, 20, 0 |

## T01151

**Talym Shoontar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua)

NPC candidates 10182

**Inputs** · hail / hager / poach / collect / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L5) Antonica, Surefall, Glade, Hager, Sureshot, friend, happen, alive, visit · directions, greeting, question |
| event\_say · 6 | e.message:findi("hager") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L7) Hager, Sureshot, Protectors, Pine, Surefall, Glade, protect, charge, ranger, thinks, wrong |
| event\_say · 8 | e.message:findi("poach") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L9) \[collect the bounty / no\] · Excuse, collect, answer, better, bounty, hunter · request, question |
| event\_say · 10 | e.message:findi("collect") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L11) practice, friends, nearby, gypsy, whelp |
| event\_say · 12 | e.message:findi("no") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L13) market, heard, skins, kind |
| event\_signal · 30 | e.signal == 1 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L31) troll's, breath, girly, stank, kind · question |
| event\_signal · 33 | e.signal == 2 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L34) That's, Them, ogres, thick |
| event\_signal · 36 | e.signal == 3 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L37) clappin', ain't |
| event\_signal · 39 | e.signal == 4 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L40) Antonius, Bayle, blithering, fool · conflict • signal Tlin\_Bowfright · 10186, 10 |
| event\_signal · 43 | e.signal == 5 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L44) Erudite, outdrink, grandma |
| event\_signal · 46 | e.signal == 6 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L47) Can't, carry, stage, lass, left, tune · question |
| event\_signal · 49 | e.signal == 7 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L50) Yeah, Sir, Lucan, glorymonger, nothing |
| event\_signal · 52 | e.signal == 10 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Talym_Shoontar.lua#L55) Tlin, smash, face • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(10186), 100 |

## T01152

**Tlin Bowfright** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tlin_Bowfright.lua)

NPC candidates 10186

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tlin_Bowfright.lua#L3) Nice, Sit, attracts, uncommon, anyone, pretty, annoy |
| event\_signal · 14 | e.signal == 1 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tlin_Bowfright.lua#L15) Let's, everyone, together, except, trolls, elves |
| event\_signal · 17 | e.signal == 2 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tlin_Bowfright.lua#L18) smelly, ogres, dumb |
| event\_signal · 20 | e.signal == 4 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tlin_Bowfright.lua#L21) Qeynos, Guards, Freeport, Militia, mercenaries, criminals, conquer, nothing, wish |
| event\_signal · 23 | e.signal == 6 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tlin_Bowfright.lua#L24) milady, care |
| event\_signal · 26 | e.signal == 7 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tlin_Bowfright.lua#L27) Freeport, Militia, arrest, down, hear, keep, song |
| event\_signal · 29 | e.signal == 10 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tlin_Bowfright.lua#L30) Talym, Shoontar, blithering, fool · conflict • signal Talym\_Shoontar · 10182, 10 |

## T01153

**Tohsan Hallard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tohsan_Hallard.lua)

NPC candidates 10053

**Inputs** · hail / special offer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tohsan_Hallard.lua#L3) \[special offer\] · Hallard's, Commonlands, littering, obtained, begging, special, weapons · directions, greeting, trade |
| event\_say · 4 | e.message:findi("special offer") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tohsan_Hallard.lua#L5) Highpass, Hold, returned, lottery, pieces, silver, ticket · trade |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tohsan_Hallard.lua#L11) lottery, receive, silver, ticket, picks · trade |
| event\_trade · 13 | Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tohsan_Hallard.lua#L14) Highpass, promised, season's, lottery, mention, course · trade • Faction Coalition of Tradefolk #229 4 • Faction Knights of Truth #281 4 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 4 • QuestReward pool Lottery Ticket # 14350 #12264 \| Lottery Ticket # 14001 #12265 \| Lottery Ticket # 15600 #12261 \| Lottery Ticket # 15601 #12262 \| Lottery Ticket # 15602 #12263 \| Lottery Ticket # 16568 #12266 · XP 200 · coin 0c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01154

**Tovan Tenlah** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tovan_Tenlah.lua)

NPC candidates 10154

**Inputs** · hail / gear / next task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tovan_Tenlah.lua#L3) \[gear / line of work\] · Nestrals, employees, necessary, outfitted, suppose, people · question |
| event\_say · 4 | e.message:findi("gear") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tovan_Tenlah.lua#L5) \[next task\] · Verona, Rankin, outfitted, clothing, tailored, traders, inform · request • SummonCursorItem Note to Verona Rankin #19846 |
| event\_say · 7 | e.message:findi("next task") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tovan_Tenlah.lua#L8) Ready, Outside, Freeports, South, Rigg, Nostra, Coalition, Tradefolk, Freeport, Militia, instructions, intermediary, associates, carefully · request, directions, question • SummonCursorItem Bent Playing Card #19917 |
| event\_trade · 16 | Rough Blue Gem #19918 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tovan_Tenlah.lua#L17) Sharpen, Verona, Rankin, rattlesnake, dagger, skin • Faction Coalition of Tradefolk Underground #336 5 • Faction Coalition of Tradefolk #229 5 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward Faceted Blue Gem #19919 + Dull Coalition Dirk #19920 · exp 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01155

**Trolon Lightleer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Trolon_Lightleer.lua)

NPC candidates 10141

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ready", 300000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Trolon_Lightleer.lua#L10) Trolon, Lightleer, Harmonizer, playing, order, soon, soul · greeting |
| event\_timer · 15 | e.timer == "ready" | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Trolon_Lightleer.lua#L16) cheerful, crowd • stop\_timer "ready" |
| event\_timer · 19 | e.timer == "bar" | stop\_timer "bar" • set\_timer "table", 1000 • signal Tlin\_Bowfright · 10186, signal • signal Tykar\_Renlin · 10157, signal • signal Plnorrick\_Spinecracker · 10163, signal • signal Biggle\_Limbokker · 10160, signal |
| event\_timer · 27 | e.timer == "table" | stop\_timer "table" • signal Sir\_Edwin\_Motte · 10199, signal • signal Talym\_Shoontar · 10182, signal • signal Imxil\_Tbrow · 10012, signal • signal Groflah\_Steadirt · 10195, signal |
| event\_signal · 43 | song == 1 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Trolon_Lightleer.lua#L44) Stand, Feel, Because, Norrath, You're, Don't, Freeport, separated, thinking, together, enjoyed, friend · question • set\_timer "bar", 1000 |
| event\_signal · 47 | song == 2 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Trolon_Lightleer.lua#L48) Within, Oggok, Open, Instead, Drinking, smelling, enjoyed, nothing, inside, pretty · gratitude • set\_timer "bar", 1000 |
| event\_signal · 51 | song == 3 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Trolon_Lightleer.lua#L52) Sir, Fear, Turgin, Under, encountered, buccaneer, harrassed, overseas, foolish · question |
| event\_signal · 53 | song == 4 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Trolon_Lightleer.lua#L54) Soon, Antonius, Bail, Qeynos, beautiful, favorite, ultimate, conquer, nothing · request, greeting • set\_timer "bar", 1000 |
| event\_signal · 57 | song == 5 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Trolon_Lightleer.lua#L58) Life, Erudite, Seafarer, knowledge, hijinks, lunches, schools, dreary • set\_timer "bar", 1000 |
| event\_signal · 61 | song == 6 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Trolon_Lightleer.lua#L62) Here's, Sir, Lucan, Looking, Freeport, remember, fights, rulers, leave, ruler · hunt, gratitude, standing • set\_timer "bar", 1000 |

## T01156

**Tykar Renlin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua)

NPC candidates 10157

**Inputs** · hail / lucan / zimel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua#L3) coppers, thirsty, spare, soul · question |
| event\_say · 4 | e.message:findi("lucan") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua#L5) Zimel, begging, friend, jailed, merely, ruler |
| event\_say · 6 | e.message:findi("zimel") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua#L7) Zimel, Maybe, uncertain, parched, flavor, friend, loosen · question |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua#L13) Oooh, Maybe, another, almost, loose, taste, trick |
| event\_trade · 15 | Drom's Champagne #13829 + Drom's Champagne #13829 + Drom's Champagne #13829 + Drom's Champagne #13829 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua#L16) Zimel, Freeport, Militia, released, blanket, reached, beggar, fellow · request, question • QuestReward Bunker Cell #1 #12196 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 29 | e.signal == 1 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua#L30) tranquility, together, peace, live |
| event\_signal · 32 | e.signal == 2 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua#L33) Ogres, Sniff, smell |
| event\_signal · 35 | e.signal == 5 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua#L36) lunch, waste, grog |
| event\_signal · 38 | e.signal == 7 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Tykar_Renlin.lua#L39) Zimel, begging, friend, jailed, merely, ruler |

## T01157

**Venox Tarkog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Venox_Tarkog.lua)

NPC candidates 10098

**Inputs** · hail / innoruuk / bayle list

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Venox_Tarkog.lua#L3) \[Innoruuk\] · Dismal, Rage, Innoruuk, disposal, priests, release, welcome, shrine · greeting |
| event\_say · 4 | e.message:findi("innoruuk") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Venox_Tarkog.lua#L5) Prince, Hate, Innoruuk, Pietro, Zarn, Dismal, Rage, understand, beliefs, someone, better, create |
| event\_say · 6>7 | e.message:findi("bayle list") → not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Venox_Tarkog.lua#L8) \[Pietro Zarn\] · Pietro, Zarn, Bayle, List, Alone, Together, Antonius, Lady, Shae, Captain, Linarius, Grafe, Qeynos, Guards · request, directions |
| event\_trade · 16 | A tattered note #18744 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Venox_Tarkog.lua#L17) Dismal, Rage, Put, Prince, Hate, Innoruuk, Destroy, introduce, follower, together, belongs, oppose · hunt, directions • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Faded Crimson Tunic\* #13561 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01158

**Verona Rankin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua)

NPC candidates 10129

**Inputs** · hail / boot / bracer / cap / glove / legging / sleeve / tunic / silk thread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L3) Coalition, Tradefolk, Tovan, Tenlah, employee, suggest, excuse, speak, work |
| event\_say · 4 | e.message:findi("boot") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L5) \[silk thread\] · Coalition, Trader, Boots, Curing, Kit, Tattered, Boot, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 8 | e.message:findi("bracer") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L9) \[silk thread\] · Coalition, Trader, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, spiderling, necessary, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 12 | e.message:findi("cap") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L13) \[silk thread\] · Coalition, Trader, Cap, Curing, Kit, Tattered, Coif, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 16 | e.message:findi("glove") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L17) \[silk thread\] · Coalition, Trader, Gloves, Curing, Kit, Tattered, Glove, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 20 | e.message:findi("legging") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L21) \[silk thread\] · Coalition, Trader, Leggings, Curing, Kit, Tattered, Pant, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 24 | e.message:findi("sleeve") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L25) \[silk thread\] · Coalition, Trader, Sleeves, Curing, Kit, Tattered, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 28 | e.message:findi("tunic") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L29) \[silk thread\] · Coalition, Trader, Tunic, Curing, Kit, Tattered, Pattern, rattlesnake, components, necessary, tarantula, combine • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 32 | e.message:findi("silk thread") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L33) 2, Spiderling, Silk, tailor, thread, town · directions |
| event\_trade · 40 | Note to Verona Rankin #19846 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L41) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic\] · Tovan, Use, Curing, Kit, Coalition, Trader, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, construct · question • QuestReward Curing Kit #17125 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Faceted Blue Gem #19919 + Sharpened Coalition Dirk #19925 + Rattlesnake Skin #19850 | [L44 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Verona_Rankin.lua#L44) Congratulations, rattlesnake, secures, crafts, dagger, dirk · variable • Faction Coalition of Tradefolk Underground #336 5 • Faction Coalition of Tradefolk #229 5 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward Coalition Trader Dirk #19937 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01159

**Vesagar Nekio** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Vesagar_Nekio.lua)

NPC candidates 10097

**Inputs** · hail / cure poison / cure disease / require healing / cure poison \| cure disease \| require healing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Vesagar_Nekio.lua#L5) \[cure poison / cure disease / require healing\] · Vesagar, Nekio, Innoruuk, disease, healing, require, servant, welcome · greeting |
| event\_say · 6 | e.message:findi("cure poison") and fac \<= 4 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Vesagar_Nekio.lua#L7) Ally, Dismal, Rage, poison, free • CastSpell 203, player.ID |
| event\_say · 9 | e.message:findi("cure disease") and fac \<= 4 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Vesagar_Nekio.lua#L10) Ally, Dismal, Rage, disease, free • CastSpell 213, player.ID |
| event\_say · 12 | e.message:findi("require healing") and fac \<= 4 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Vesagar_Nekio.lua#L13) Ally, Dismal, Rage, healed, wounds • CastSpell 13, player.ID |
| event\_say · 15 | (e.message:findi("cure poison") or e.message:findi("cure disease") or e.message:findi("require healing")) and fac \> 4 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Vesagar_Nekio.lua#L16) Blasphemer, Dismal, Rage, Run, ally, legs |

## T01166

**water lily** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/water_lily.lua)

NPC candidates 10188

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_condition "freporte", 3, 0 |
| event\_spawn · - | — | spawn\_condition "freporte", 4, 0 |

## T01160

**Wenden Blackhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua)

NPC candidates 10116

**Inputs** · hail / severely damaged dragon head / unjeweled dragon head / hilt / repaired / golem / rejesiam

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L3) specific, busy · question |
| event\_say · 4 | e.message:findi("severely damaged dragon head") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L5) Denken, materials, material, powerful, rejesiam, severely · directions, question |
| event\_say · 6 | e.message:findi("unjeweled dragon head") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L7) different, expensive, settings, whatever, forever · request |
| event\_say · 8 | e.message:findi("hilt") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L9) \[repaired\] · repaired, knowing, hilts, made · question |
| event\_say · 10 | e.message:findi("repaired") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L11) repaired, hilt, i'll |
| event\_say · 12 | e.message:findi("golem") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L13) constructions, powerful, magical, center, golems · directions |
| event\_say · 14 | e.message:findi("rejesiam") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L15) Rejesiam, Kunark, Mentrax, Mountainbone, Wenden, particularly, mountains, fortress, frontier, mountain · directions |
| event\_trade · 22 | Unjeweled Dragon Head Hilt #20668 + Diamond #10037 + Black Sapphire #10036 + Jacinth #10053 | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L23) Wenden, That's, impressive, strangely, familiar, material, pressing • QuestReward Jeweled Dragon Head Hilt #20671 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Severely Damaged Dragon Head Hilt #20669 + Rejesiam Ore #20666 + Ball of Everliving Golem #20677 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L26) resonance, balance, bending, handing, shaping • QuestReward Finely Crafted Dragon Head Hilt #20672 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Severely Damaged Dragon Head Hilt #20669 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Wenden_Blackhammer.lua#L29) materials, material, powerful, rejesiam, severely · directions, question • QuestReward Severely Damaged Dragon Head Hilt #20669 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01161

**Winda Lylil** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Winda_Lylil.lua)

NPC candidates 10062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Full Muffin Crate #1839 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Winda_Lylil.lua#L6) business, sometime, exactly, looking, trouble · trade, standing • Faction The Freeport Militia #330 2 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 12 | Bag of Bread Loaves #1838 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Winda_Lylil.lua#L13) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction The Freeport Militia #330 4 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01162

**Xelha Nevagon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua)

NPC candidates 10093

**Inputs** · hail / assist the great xelha

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L4) \[assist the great Xelha\] · Xelha, Nevagon, necromancer, apprentice, recruit, waiting, assist · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("assist the great xelha") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L10) Fantastic, Stick, Fetch, Xelha, Begone, components, spiderling, following, collect, quickly · request, standing, question |
| event\_say · 8>11 | e.message:findi("assist the great xelha") → player:GetFaction(NPC) == 5 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L12) dedication, discuss, matters, cause, prove |
| event\_say · 8>13 | e.message:findi("assist the great xelha") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L21) beetles, reward, flame, pairs, eyes · gratitude, question |
| event\_trade · - | — | [L22 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L22) Aren't, Despite, spiderling, obviously, wonderful, cowardly, managed · hunt, question |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 0 and Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L25) Let's, Xelha, Xelha's, Sparkler, cyclops, neither, serving, really, reward · request, gratitude, standing • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Xelha's Sparkler #12247 · XP 250 · coin math.random(9)c math.random(7)s 0g 0p |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 0 and Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L32) Bah, Innoruuk, knowledge, summoning, complete, current, mixture · gratitude • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward pool Spell: Cavorting Bones #15338 \| Spell: Reclaim Energy #15331 · XP 225 · coin math.random(9)c math.random(7)s 0g 0p |
| event\_trade · 38 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L39) Excellent, Innoruuk, Continue, favorably, service, caused, helper, little • Faction Dismal Rage #271 5 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 1 • QuestReward none · XP 250 · coin math.random(9)c 0s 0g 0p |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 500 and Cyclops Eye #13927 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Xelha_Nevagon.lua#L47) Dismal, Rage, Innoruuk, appreciative, surrounds, believed, gettingg, journeys · request • Faction Dismal Rage #271 25 • Faction Knights of Truth #281 -3 • Faction Opal Darkbriar #296 5 • QuestReward pool Spell: Gate #15036 \| Spell: Leering Corpse #15491 · XP 500 · coin 0c 0s math.random(9)g math.random(7)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01163

**Zenita DRin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zenita_DRin.lua)

NPC candidates 10153

**Inputs** · hail / lens / play a game of chance / fight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zenita_DRin.lua#L3) realized, whelps, waste, chat, love · greeting |
| event\_say · 4 | e.message:findi("lens") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zenita_DRin.lua#L5) \[fight / play a game of chance\] · Spare, Lens, Zenita, chance, obtain, fight, game, play · directions |
| event\_say · 6 | e.message:findi("play a game of chance") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zenita_DRin.lua#L7) King, Naythox, Innoruuks, Kiss, Death, Chops, Hops, Spare, Lens, barkeep, bottle, rather, return, simple · request, directions, trade, conflict |
| event\_say · 8 | e.message:findi("fight") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zenita_DRin.lua#L9) Darn, hoping, fight, hear, word • attack player.Name |
| event\_trade · 17 | King Card #22298 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zenita_DRin.lua#L18) Spare, Lens, thought, square, sight, deck, fair • QuestReward A Telescope Lens #13279 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Innoruuk's Kiss of Death #13121 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zenita_DRin.lua#L21) pulled, card • QuestReward pool Castle Card #22293 \| Beggar Card #22294 \| Joker Card #22295 \| Wild Card #22296 \| Queen Card #22297 \| King Card #22298 \| Knight Card #22299 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 23 | item\_lib.check\_turn\_in(NPC, e.trade, {item1 = 22299} or {item1 = 22297} or {item1 = 22296} or {item1 = 22294} or {item1 = 22293}) | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zenita_DRin.lua#L24) Bad, aren't, beggar, strong, suits, lose · variable |
| event\_trade · 25 | Joker Card #22295 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zenita_DRin.lua#L26) represents, yourself, drawn, best, card · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01164

**Zhem Xecia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zhem_Xecia.lua)

NPC candidates 10095

**Inputs** · hail / serve the dismal rage / further instruction

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zhem_Xecia.lua#L4) \[serve the Dismal Rage\] · Dismal, Rage, meaningless, clerics, looking, suggest, banter · directions, question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve the dismal rage") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zhem_Xecia.lua#L6) \[further instruction\] · Dismal, Rage, Norrath, Jerra, Renlock, instruction, creatures, obtaining, outfitted, familiar · request • SummonCursorItem Note to Jerra Renlock #19844 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zhem_Xecia.lua#L9) Dismal, Rage, Sentries, Passion, Ulia, Yovar, Freeport, Seek, attempting, arrogance, insidious, believed, citizens · request, directions, warning, question |
| event\_say · 11>12 | otherwise → e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zhem_Xecia.lua#L13) maggot · question |
| event\_trade · 21 | Ulia Yovar's Head #19933 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freporte/Zhem_Xecia.lua#L22) Rough, Dismal, Flail, Refined, Giant, Rattlesnake, Skin, Jerra, Renlock, sharpening, unfamiliar, finishing, attempts, mission · request • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Rough Dismal Flail #19922 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

