# Temple of Solusek Ro · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a keeper](#t04616) · [a seeker](#t04594) · [a seeker](#t04595) · [a seeker](#t04617) · [a ward of ro](#t04618) · [an incarnate](#t04619) · [an undead knight](#t04620) · [an undead knight](#t04621) · [Blaize the Radiant](#t04596) · [Cryssia Stardreamer](#t04597) · [Gardern](#t04598) · [Gavel the Temperant](#t04599) · [Genni](#t04600) · [Joyce](#t04601) · [Lon the Redeemed](#t04602) · [Lord Lyfyx of Burwood](#t04603) · [Lord Searfire](#t04604) · [Ostorm](#t04605) · [Romar Sunto](#t04606) · [Solomen](#t04607) · [Sultin](#t04608) · [Syllina](#t04609) · [Tazgar](#t04610) · [Terblyn Zelbus](#t04611) · [Vilissia](#t04612) · [Vira](#t04613) · [Vurgo](#t04614) · [Walthin Fireweaver](#t04615)

## T04616

**a keeper** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/a_keeper.lua)

NPC candidates 80032, 80043, 80044, 80045, 80046, 80047, 80048

**Inputs** · who.\* ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_blazing\_elemental · 80040, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_say · 6 | e.message:findi("who.\* ro") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/a_keeper.lua#L7) Solusek, Master, Fire, Keeper, Power |

## T04594

**a seeker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/80002.lua)

NPC candidates 80002

**Inputs** · solusek ro / plasmatic priest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("solusek ro") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/80002.lua#L3) Solusek, Master, Fire, Keeper, Power |
| event\_say · 4 | e.message:findi("plasmatic priest") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/80002.lua#L5) consumed, interest, return, spoken, temple · request, standing |
| event\_trade · 11 | Coral Statue of Tarew #28051 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/80002.lua#L12) Triumvirate, Ixiblat, Fer, Norrath, destroying, explosion, plasmatic, violently, consumes · hunt, question • AddToHateList player, 1 • spawn2 a\_plasmatic\_priest · 80042, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04595

**a seeker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/80028.lua)

NPC candidates 80028

**Inputs** · solusek ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("solusek ro") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/80028.lua#L3) Solusek, Master, Fire, Keeper, Power |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04617

**a seeker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/a_seeker.lua)

NPC candidates 80002, 80028, 80041

**Inputs** · who.\* ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* ro") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/a_seeker.lua#L3) Solusek, Master, Fire, Keeper, Power |

## T04618

**a ward of ro** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/a_ward_of_ro.lua)

NPC candidates 80004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | which == 1 | spawn2 an\_incarnate · 80005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | which == 2 | spawn2 an\_incarnate · 80005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_incarnate · 80005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T04619

**an incarnate** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_incarnate.lua)

NPC candidates 80005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | which == 1 | spawn2 an\_incarnate · 80005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | which == 2 | spawn2 an\_incarnate · 80005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_incarnate · 80005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T04620

**an undead knight** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua)

NPC candidates 80000

**Inputs** · Hail / gruesome fate / worse predicament / create darkforge armor / seek the darkforge armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua#L5) \[gruesome fate\] · Away, gruesome, torment, haste, place, share · standing |
| event\_say · 6 | e.message:findi("gruesome fate") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua#L7) \[darkforge armor / worse predicament\] · Upon, shadowknight, predicament, swamplands, darkforge, captured · request, directions |
| event\_say · 8 | e.message:findi("worse predicament") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua#L9) \[create darkforge armor\] · Grandyf, Vile, Since, unfortunates, associates, assembled, darkforge, gauntlets |
| event\_say · 10 | e.message:findi("create darkforge armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua#L11) \[seek the darkforge armor\] · Unfortunately, shadowknights, crusaders, darkforge, lizardman, naturally · directions, question |
| event\_say · 12 | e.message:findi("seek the darkforge armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua#L13) Darkforge, Solusek, Mining, Company, enchanted, gauntlets, legplates, melatite, platinum · trade |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua#L19) Two, portions, decayed, boots, fairy, dust |
| event\_trade · 21 | Decayed Left Gauntlet #12292 + Decayed Right Gauntlet #12291 + Enchanted Platinum Bar #16507 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua#L22) reward, done · gratitude · variable • QuestReward Darkforge Gauntlets #3144 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Decayed Left Legplate #12294 + Decayed Right Legplate #12293 + Melatite #12297 + Melatite #12297 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua#L26) darkforge, granted, greaves • QuestReward Darkforge Greaves #3145 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Decayed Left Boot #12296 + Decayed Right Boot #12295 + Fairy Dust #12106 + Fairy Dust #12106 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight.lua#L30) darkforge, boots, wear • QuestReward Darkforge Boots #3146 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04621

**an undead knight** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua)

NPC candidates 80001

**Inputs** · Hail / bound to this land / shadowknight armor / lower body / darkforge armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L5) \[bound to this land\] · Leave, yourself, bound, place, land · directions, standing |
| event\_say · 6 | e.message:findi("bound to this land") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L7) \[shadowknight armor / lower body\] · shadowknight, complete, precious, failure, master |
| event\_say · 8 | e.message:findi("shadowknight armor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L9) \[darkforge armor\] · crusaders, darkforge, lizardmen, worthless, decayed · question |
| event\_say · 10 | e.message:findi("lower body") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L11) \[darkforge armor\] · breastplates, champions, darkforge, vambraces, portions |
| event\_say · 12 | e.message:findi("darkforge armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L13) Darkforge, Freeport, Vambraces, Qeynos, Guard, breastplate, enchanted, minotaur, platinum, requires · trade |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L19) Two, Freeport, Militia, damaged, decayed, helms, visor, helm |
| event\_trade · - | — | [L20 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L20) breastplate, enchanted, platinum, decayed, bars · trade |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L21) minotaur, shackles, bracers, decayed, both |
| event\_trade · - | — | [L22 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L22) Qeynos, vambraces, decayed, shield, kite, left |
| event\_trade · 24 | Decayed Helm #12283 + Decayed Visor #12284 + Damaged Militia Helm #13921 + Damaged Militia Helm #13921 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L25) darkforge, helm • QuestReward Darkforge Helm #3140 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Decayed Breastplate #12285 + Decayed Chainmail #12286 + Enchanted Platinum Bar #16507 + Enchanted Platinum Bar #16507 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L29) breastplate, darkforge, grant • QuestReward Darkforge Breastplate #3141 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Decayed Left Vambrace #12288 + Decayed Right Vambrace #12287 + Qeynos Kite Shield #9023 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L33) darkforge, vambraces • QuestReward Darkforge Vambraces #3142 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Decayed Left Bracer #12290 + Decayed Right Bracer #12289 + Broken Minotaur Lord's Horn #19075 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/an_undead_knight_.lua#L37) darkforge, bracer • QuestReward Darkforge Bracer #3143 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04596

**Blaize the Radiant** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua)

NPC candidates 80030

**Inputs** · Hail / ingots and icons / reliant / ardent / fervent / penitent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L5) \[Ingots and Icons\] · Blaize, Radiant, Brother, Gavel, Special, Ingots, Icons, retrieves, faithful, required, services, clerics · gratitude, greeting |
| event\_say · 6 | e.message:findi("ingots and icons") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L7) \[Reliant / Ardent / Fervent / Penitent\] · Ingots, Icons, Reliant, Ardent, Fervent, Penitent, require, virtues, cleric, named, held |
| event\_say · 8 | e.message:findi("reliant") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L9) Turgan, Reliant, Kithicor, Searching, Lake, Rathetear, Ingot, Icon, Enchanted, Platinum, Bar, always, burned, cabins · request, gratitude, trade |
| event\_say · 10 | e.message:findi("ardent") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L11) Theo, Ardent, Befallen, Babbinsbort, Poor, Everfrost, Ingot, Icon, 1, Galvanized, Platinum, Bar, necromancer, expedition · request, hunt, gratitude, trade |
| event\_say · 12 | e.message:findi("fervent") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L13) Jovan, Fervent, Kings, Court, Gull, Ocean, Tears, Highpass, Hold, Ingot, Icon, 1, Vulcanized, Platinum · request, gratitude, trade |
| event\_say · 14 | e.message:findi("penitent") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L15) Astrid, Penitent, Upper, Guk, Kerrans, Kerra, Ridge, Erudite, Maugarim, Ingot, Icon, Magnetized, Platinum, Bar · request, gratitude, trade |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L21) Impressive, rest · question |
| event\_trade · 23 | Ingot of the Reliant #19001 + Icon of the Reliant #19002 + Enchanted Platinum Bar #16507 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L24) Wear, pride • QuestReward Boots of the Reliant #4921 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 26 | Ingot of the Penitent #19007 + Icon of the Penitent #19008 + Magnetized Platinum Bar #19049 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L27) Wear, pride • QuestReward Greaves of the Penitent #4924 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Ingot of the Ardent #19003 + Icon of the Ardent #19004 + Galvanized Platinum Bar #19047 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L30) Wear, pride • QuestReward Gauntlets of the Ardent #4922 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Ingot of the Fervent #19005 + Icon of the Fervent #19006 + Vulcanized Platinum Bar #19048 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Blaize_the_Radiant.lua#L33) Wear, pride • QuestReward Vambraces of the Fervent #4923 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04597

**Cryssia Stardreamer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua)

NPC candidates 80012

**Inputs** · hail / no / yes / bracers / breastplate / helm / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L6) Cryssia, Stardreamer, Temple, Solusek, Norrath, protector, powerful, desires, journey, across · directions, question · variable |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("no") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L8) See source |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("yes") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L10) \[bracers / breastplate / helm / vambraces\] · Orstorm, Genni, Gardern, Vilissia, breastplate, vambraces, bracers, friends, lambent · directions |
| event\_say · 4>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("bracers") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L12) Alright, Dark, Boned, Bracelet, Griffenne, Charm, Lambent, Fire, Opal, bracers, needing, return, craft, items · request |
| event\_say · 4>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("breastplate") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L14) Basalt, Carapace, Gypsy, Lute, Lambent, Ruby, breastplate, difficult, needing, return, craft · request |
| event\_say · 4>15 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("helm") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L16) Mudwater, Rune, Opoline, Helm, Lambent, Star, Ruby, needing, craft, items, order · request |
| event\_say · 4>17 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("vambraces") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L18) Fiery, Vambraces, Rune, Eye, Lambent, Sapphire, portion |
| event\_say · 20 | otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L21) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= 0 and Dark Boned Bracelet #10564 + Griffenne Charm #10563 + Lambent Fire Opal #10128 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L30) lambent, bracer, show · variable • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Lambent Bracers #4156 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 0 and Basalt Carapace #4100 + Gypsy Lute #10565 + Lambent Ruby #10118 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L35) Exceptionally, Wear, breastplate, lambent, pride, done · gratitude · variable • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Lambent Breastplate #4154 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | player:GetFactionValue(NPC) \>= 0 and Mudwater Rune #10559 + Opoline Helm #4099 + Lambent Star Ruby #10117 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L40) Wear, League, Antonican, Bards, lambent, praises, done, helm · gratitude · variable • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Lambent Helm #4153 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | player:GetFactionValue(NPC) \>= 0 and Fiery Vambraces #4113 + Rune of the One Eye #10560 + Lambent Sapphire #10119 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Cryssia_Stardreamer.lua#L45) Excellent, resourceful, vambraces, yourself, lambent, proved · variable • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Lambent Vambraces #4155 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04598

**Gardern** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua)

NPC candidates 80034

**Inputs** · Hail / staff of temperate flux / interested.\* staff / weeping wand / interested.\* wand

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("Hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L7) \[Staff of Temperate Flux / Weeping Wand\] · Gardern, Solusek, Staff, Temperate, Flux, Weeping, Wand, Wizardly, brethren, coveted, chosen, listed, among |
| event\_say · 5>8 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("staff of temperate flux") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L9) \[interested in the staff\] · Staff, Temperate, Flux, susceptibility, interested, elemental, creature, increase · question |
| event\_say · 5>10 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* staff") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L11) Staff, Temperate, Flux, Heart, Fire, Inferno, Goblin, Wizard, Caverns, Solusek, Frost, Permafrost, Rod, Bone · request |
| event\_say · 5>12 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("weeping wand") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L13) \[interested in the wand\] · Weeping, Wand, Wizard, concentration, interested, needed, focus, parry · question |
| event\_say · 5>14 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* wand") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L15) Weeping, Wand, Silver, Silvered, Guard, Temple, Cazic, Thule, Bloodblack, Mountains, Rathe, Twice, Woven, Silk · request, trade |
| event\_say · 17 | otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L24 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L24) Solusek, measures, believe, half |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 0 and Heart of Fire #10548 + Heart of Frost #10549 + Rod of Bone #10550 + Darkwood Staff #6048 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L27) Temperate, Flux, Use, Temple, Solusek, blessings, staff, done · gratitude · variable • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Staff of Temperate Flux #6342 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 0 and Bloodblack Wand #10551 + Silver Wand #6338 + Twice-Woven Silk #10557 + A Scepter #14364 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L32) Weeping, Wand, promised, craft, done · gratitude · variable • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Weeping Wand #6341 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 0 and Sapphire #10034 + Sapphire #10034 + Lambent Stone #10000 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gardern.lua#L37) sapphire, lambent, prize • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward Lambent Sapphire #10119 · XP 1000 · coin 0c 0s 0g 0p |

## T04599

**Gavel the Temperant** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua)

NPC candidates 80031

**Inputs** · hail / ingots and icons / reverent / constant / devout / sacrament / galvanized / vulcanized / magnetized

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L5) \[ingots and icons / galvanized / vulcanized / magnetized\] · Solusek, Gavel, Temperant, Sister, Blaize, Because, galvanized, magnetized, vulcanized, enchanted, brothers · trade |
| event\_say · 6 | e.message:findi("ingots and icons") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L7) \[reverent / constant / devout\] · constant, reverent, require, virtues, cleric |
| event\_say · 8 | e.message:findi("reverent") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L9) Regis, Reverent, Lianna, Ferasa, Rathe, Mountains, Ask, enchanted, platinum, become, reward, forge · request, gratitude, trade |
| event\_say · 10 | e.message:findi("constant") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L11) Althuryn, Constant, Sludge, Runnyeye, Dwigus, Dagnor's, Cauldron, galvanized, brutally, platinum, goblins, called · request, gratitude, trade |
| event\_say · 12 | e.message:findi("devout") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L13) Nebbletob, Devout, Meldrath, Minotaur, Sentry, Everfrost, Brother, Theo, particularly, expedition, vulcanized, attacked, narrowly · request, gratitude, trade, conflict |
| event\_say · 14 | e.message:findi("sacrament") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L15) Ingot, Sacrament, 2, magnetized, sometimes, believed, platinum, legend · trade |
| event\_say · 16 | e.message:findi("galvanized") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L17) Enchanted, Genni, Vilissia, Ostorm, galvanized, magnetized, vulcanized, platinum, bars · request, trade |
| event\_say · 18 | e.message:findi("vulcanized") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L19) Enchanted, Genni, Vilissia, Ostorm, galvanized, magnetized, vulcanized, platinum, bars · request, trade |
| event\_say · 20 | e.message:findi("magnetized") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L21) Enchanted, Genni, Vilissia, Ostorm, galvanized, magnetized, vulcanized, platinum, bars · request, trade |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L27) Impressive, rest · question |
| event\_trade · 29 | Enchanted Platinum Bar #16507 + Enchanted Platinum Bar #16507 + Icon of the Reverent #19010 + Ingot of the Reverent #19009 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L30) Wear, pride • QuestReward Bracers of the Reverent #4925 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Magnetized Platinum Bar #19049 + Magnetized Platinum Bar #19049 + Icon of Sacrament #19016 + Ingot of Sacrament #19015 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L33) Wield, weapon, forge, honor, pride • QuestReward Caduceus of Sacrament #6407 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Galvanized Platinum Bar #19047 + Galvanized Platinum Bar #19047 + Ingot of the Constant #19011 + Icon of the Constant #19012 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L36) Wear, pride • QuestReward Chestplate of the Constant #4926 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Vulcanized Platinum Bar #19048 + Vulcanized Platinum Bar #19048 + Ingot of the Devout #19013 + Icon of the Devout #19014 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Gavel_the_Temperant.lua#L39) Wear, pride • QuestReward Shield of the Devout #9427 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04600

**Genni** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua)

NPC candidates 80024

**Inputs** · hail / lambent stones / what.\* star ruby / what ruby / what.\* sapphire / what.\* fire opal / sell

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L6) \[lambent stones\] · Genni, Solusek, custodian, lambent, stones, temple, serve |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("lambent stones") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L8) \[star ruby / ruby / sapphire / fire opal\] · Lambent, Alone, receptacles, gemstones, combined, sapphire, making |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("what.\* star ruby") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L10) Lambent, griffons, giants, rubies, stones, found · request |
| event\_say · 4>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("what ruby") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L12) Sister, Vilissia, Though, lambent, secrets, making, rubies, stones · request |
| event\_say · 4>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("what.\* sapphire") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L14) Brother, Gardern, Though, sapphires, sapphire, lambent, making, secret · request |
| event\_say · 4>15 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("what.\* fire opal") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L16) \[sell / fire opal\] · Brother, Ostorm, Though, interested, lambent, making, secret, stones · request, trade |
| event\_say · 4>17 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("sell") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L18) 550, Remember, golden, coins, metal, fire, gold · trade |
| event\_say · 20 | otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L21) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L27) Solusek, measures, believe, half |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= 0 and Star Ruby #10032 + Star Ruby #10032 + Lambent Stone #10000 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L30) lambent, prize, ruby, star • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward Lambent Star Ruby #10117 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 0 and gold 550 | Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward Fire Opal #10031 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= 0 and Enchanted Platinum Bar #16507 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Genni.lua#L39) Gavel, galvanized, platinum, sent · trade • QuestReward Galvanized Platinum Bar #19047 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04601

**Joyce** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua)

NPC candidates 80035

**Inputs** · hail / mist / circlet / clay / bracelet / earthen / boots / elements / robe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L6) \[Robe of the Elements / Clay Bracelet / Earthen Boots / Circlet of Mist\] · Joyce, Temple, Solusek, Robe, Elements, Clay, Bracelet, Earthen, Boots, Circlet, Mist, elementalist, guardian, magician |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("mist") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L8) \[interested in the circlet\] · Circlet, Mist, interested, beautiful, increase, produces, mental · question |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("circlet") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L10) Circlet, Mist, Estate, Unrest, Dagnor's, Cauldron, Evoluoy, Temple, Cazic, Thule, cazic-thule, alligators, components, construct · request |
| event\_say · 4>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("clay") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L12) \[interested in the bracelet\] · interested, protection, resistance, wonderful, bracelet · question |
| event\_say · 4>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("bracelet") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L14) Three, Rathe, Mountains, Ocean, Tears, necromancers, components, headmaster, somewhere, bracelet · request |
| event\_say · 4>15 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("earthen") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L16) \[interested in the boots\] · Earthen, Boots, Magician, interested, adornment, wonderful, animals, enhance · question |
| event\_say · 4>17 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("boots") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L18) Castle, Mistmoore, Lake, Rathe, Guk, components, skeleton, caverns, earthen, froglok · request |
| event\_say · 4>19 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("elements") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L20) \[interested in the robe\] · Robe, Elements, Magician, interested, protection, provides, attacks, cloak · question |
| event\_say · 4>21 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("robe") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L22) Robe, Elements, Twice, Woven, Cloak, Faerie, Guards, Faydark, twice-woven, components, elemental, needing, goblin · request |
| event\_say · 24 | otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L25) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L31 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L31) Solusek, measures, believe, half |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 0 and Globe of Mist #10545 + Ring of Evoluoy #10547 + Sapphire #10034 + Water Ring #10546 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L35) Astounding, Circlet, Mist, Wasn't, complements, components, annoying, goblins, always · request, directions, gratitude, question • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Circlet of Mist #2358 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 0 and Rune of Clay #10539 + Rune of Clay #10542 + Rune of Clay #10540 + Rune of Clay #10541 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L41) Clay, Bracelet, competent, impressed, earned, looked, runes · gratitude • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Clay Bracelet #2359 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 0 and A Stone Marker #10543 + Cat's Eye Agate #10026 + Heart of Stone #10544 + Soiled Boots #2363 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L47) Marker, earthen, cobble, boots, heart, items · gratitude • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Earthen Boots #2357 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 52 | player:GetFactionValue(NPC) \>= 0 and Fire Goblin Skin #2361 + Frost Goblin Skin #2362 + Spell: Elemental Armor #15109 + Twice-Woven Cloak #2360 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Joyce.lua#L53) Robe, Elements, components, pleasure, brought, knew · request • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Robe of the Elements #1356 · XP 500 · coin 0c 0s 0g 0p |

## T04602

**Lon the Redeemed** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lon_the_Redeemed.lua)

NPC candidates 80007

**Inputs** · hail / rogue in need of redemption / conium darkblade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lon_the_Redeemed.lua#L3) \[rogue in need of redemption\] · House, Neriak, Burning, Prince, redemption, redeemed, talents, welcome, friend · greeting, question |
| event\_say · 4 | e.message:findi("rogue in need of redemption") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lon_the_Redeemed.lua#L5) \[Conium Darkblade\] · Ortallius, Conium, Darkblade, righteousness, commands, passion, stamina, former · request • SummonCursorItem a sealed note #18955 |
| event\_say · 7 | e.message:findi("conium darkblade") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lon_the_Redeemed.lua#L8) Conium, Darkblade, homeland, believe, dwarf's, poisons, shadows |

## T04603

**Lord Lyfyx of Burwood** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Lyfyx_of_Burwood.lua)

NPC candidates 80038

**Inputs** · hail / scale / xyfyl / burning prince \| temple of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Lyfyx_of_Burwood.lua#L7) Temple, Burning, Prince, sanctuary, courtesy, welcome, follow, friend · greeting • DoAnim 24 |
| event\_say · 8>9 | e.message:findi("scale") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Lyfyx_of_Burwood.lua#L10) Tektite, peridot, desire |
| event\_say · 8>11 | e.message:findi("scale") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Lyfyx_of_Burwood.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14 | e.message:findi("xyfyl") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Lyfyx_of_Burwood.lua#L15) Pronouncing, backwards, pronounce, silliness, court, names · conflict, question |
| event\_say · 16 | e.message:findi("burning prince") or e.message:findi("temple of ro") | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Lyfyx_of_Burwood.lua#L17) Far, forgotten, better, closes, shakes, sorrow · standing |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 0 and Peridot #10028 + Tektite #12831 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Lyfyx_of_Burwood.lua#L25) performs, further, begins, bother, inside · directions, standing • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Dragon Scales #12952 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04604

**Lord Searfire** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Searfire.lua)

NPC candidates 80003

**Inputs** · hail / ronium / armor.\* ro / bar of the alloy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Searfire.lua#L3) Solusek, Called, Burning, Prince, occasionally, eternal, service, venture, always · request, directions, greeting |
| event\_say · 4 | e.message:findi("ronium") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Searfire.lua#L5) \[bar of the alloy\] · formula, metals, ronium, secret, temple · directions, question |
| event\_say · 6 | e.message:findi("armor.\* ro") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Searfire.lua#L7) \[Ronium\] · Armor, Ronium, blacksmithing, paladins, crafted, esteem, mighty · question |
| event\_say · 8>9 | e.message:findi("bar of the alloy") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Searfire.lua#L10) Sol, Cauldron, Within, Mistmoore, Underfoot, blacksmith, enchanted, combined, elements, melatite · request, trade • SummonCursorItem Sol Cauldron #17977 |
| event\_say · 8>12 | e.message:findi("bar of the alloy") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Searfire.lua#L13) Seek, crusade, perform, service, desert, proven · directions, standing |
| event\_say · 8>14 | e.message:findi("bar of the alloy") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Lord_Searfire.lua#L15) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T04605

**Ostorm** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua)

NPC candidates 80013

**Inputs** · hail / steal / losing / advanced / gold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L7) \[steal / memories\] · Ostorm, Temple, Solusek, Kintaz, proximity, distance, guardian, memories, crystal |
| event\_say · 5>8 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("steal") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L9) \[losing / memories\] · Kintaz, Solusek, interested, memories, wardings, crystal, losing · question |
| event\_say · 5>10 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("losing") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L11) \[lose advanced memory\] · Recently, specialization, experimenting, specialized, advanced, filtered · question |
| event\_say · 5>12 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("advanced") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L13) exposure, crystal, effects, exposed, reverse · request |
| event\_say · 5>14 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("gold") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L15) Kintaz, allowing, promised, remember, crystal, exposed · trade, question |
| event\_say · 17 | otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L24 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L24) Solusek, measures, believe, half |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 0 and (player.Class == 2 or player.Class == 6 or player.Class == 10 or player.Class == 11 or player.Class == 12 or player.Class == 13 or player.Class == 14) and Ruby #10035 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L27) \[fifty gold\] · memories, crystal, exposed, coming, stupor · trade, standing, question • [L33 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L33) 49, specialize, skills • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • SetSkill skill, 49 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | gold 50 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L36) gratitude • Faction Temple of Solusek Ro #415 2 • Faction Shadowed Men #416 -2 |
| event\_trade · 41 | player:GetFactionValue(NPC) \>= 0 and Fire Opal #10031 + Fire Opal #10031 + Lambent Stone #10000 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L42) lambent, prize, fire, opal • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward Lambent Fire Opal #10128 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= 0 and Enchanted Platinum Bar #16507 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Ostorm.lua#L48) Gavel, magnetized, platinum, sent · trade • QuestReward Magnetized Platinum Bar #19049 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04606

**Romar Sunto** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua)

NPC candidates 80026

**Inputs** · hail / darkwood stave / tash / reward / coin pouch / what.\* coin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L4) \[coin / Tash / reward / darkwood staves\] · Romar, Sunto, Solusek, Tash, Staff, interested, dispenser, enchanter, searching, sometimes · gratitude, trade |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("darkwood stave") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L6) darkwood, griffon, lambent, giant, staff · request |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("tash") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L8) Tash, jewelcrafter, enchanter, master, mighty |
| event\_say · 2>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("reward") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L10) Tashania, personal, course, reward, scroll, spell · gratitude |
| event\_say · 2>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("coin pouch") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L12) 10, Coin, Tash, antique, combine, gladly, silver, coins · trade • SummonCursorItem A coin pouch #17511 |
| event\_say · 2>14 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("what.\* coin") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L15) \[coin pouch\] · Tash, 10, Tome, 50, collection, interested, reportedly, detailing, different · request, trade |
| event\_say · 17 | otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 0 and Lambent Stone #10000 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L26) staff, stone • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward Darkwood Staff #6048 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= 0 and Radiant Coin of Tash #10793 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L31) Coin, Tash, Tashania, enchanted, promised, scroll, fully, debt · trade • QuestReward Spell: Tashania #15678 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 0 and Coin of Tash #10790 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L34) Coin, Tash, Tarn, Visilin, High, enchanted, keep · trade • QuestReward Coin of Tash #10790 |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 0 and gold 50 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Romar_Sunto.lua#L37) Coin, Tash, Tarn, Vislin, enchanted, highkeep, combine, enchant, library · request, trade • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward Tome of Tesh #18032 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04607

**Solomen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Solomen.lua)

NPC candidates 80023

**Inputs** · Hail / history / wizard / agree

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Solomen.lua#L3) Norrath, history, scribe, found, magic, study |
| event\_say · 4 | e.message:findi("history") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Solomen.lua#L5) Solusek, Norrath, beginnings, documented, everything, throughout, chronicle |
| event\_say · 6 | e.message:findi("wizard") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Solomen.lua#L7) \[agree\] · Unfortunately, Camin, Erudin, delivered, knowledge, undertake, envelope, myself · directions, question |
| event\_say · 8 | e.message:findi("agree") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Solomen.lua#L9) journey, luck · directions • SummonCursorItem Note to Camin #18088 |
| event\_trade · 17 | Magically Sealed Bag #14340 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Solomen.lua#L18) Solusek, intelligence, actually, followed, patience, thought · request • Faction Truespirit #404 -50 • QuestReward Staff of the Four #14341 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04608

**Sultin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua)

NPC candidates 80025

**Inputs** · hail / incandescent / interested.\* wand / interested.\* mask / interested.\* glove / interested.\* rod / what.\* rod

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L6) \[Incandescent / Rod\] · Sultin, Incandescent, Rod, Insidious, Glamour, Enchanter, keeper, power, three, deal |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("incandescent") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L8) \[Wand / Mask / Gloves / interested\] · Incandescent, Wand, Mask, Gloves, interested, items, power, three · question |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* wand") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L10) Incandescent, Wand, Pouch, Silver, Dust, Werebat, Estate, Unrest, Silvered, Guard, Temple, Cazic, Thule, Esmirella · request, trade |
| event\_say · 4>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* mask") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L12) Incandescent, Mask, Glowing, Guk, Runes, Fortune, Rune, Dark, Elf, Enynti, Chasm, Castle, Mistmoore, 50 · request, gratitude |
| event\_say · 4>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* glove") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L14) Incandescent, Gloves, Glowing, Shadowed, Men, Radiant, Feerrott, Enchanted, Gleaming, 50, Tizina, Lavastrom, Gypsies, Tarn · request |
| event\_say · 4>15 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* rod") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L16) Golden, Rod, Guk, Shining, Stone, Shadowed, Men, Cynthia, Rathe, Mountain, Gypsy, Clan, 50, Insidious · request |
| event\_say · 4>17 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("what.\* rod") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L18) \[interested / rod\] · Rod, Insidious, Glamour, Charisma, interested, obtaining, increase, whomever, deceit · question |
| event\_say · 20 | otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L21) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L27) Solusek, measures, believe, half |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= 0 and Glowing Glamour Stone #10087 + Golden Rod #6337 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L31) adventurer, bargain, done, keep, kept · gratitude • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Rod of Insidious Glamour #6329 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 0 and Pouch of Silver Dust #12240 + Glowing Silver Wand #6340 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L37) incandescent, resourceful, earned, wand · gratitude • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Incandescent Wand #6334 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | player:GetFactionValue(NPC) \>= 0 and Glowing Gloves #2353 + Enchanted Gloves #2354 + Gleaming Gloves #2355 + Radiant Gloves #2356 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L43) Four, better, gloves, return, given, pairs · request, question • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Incandescent Gloves #2351 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 0 and Glowing Mask #2352 + Rune of Fortune #10530 + Rune of Fortune #10531 + Rune of Fortune #10532 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Sultin.lua#L49) Fortune, favors, mask • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Incandescent Mask #2350 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04609

**Syllina** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua)

NPC candidates 80017

**Inputs** · Hail / lore / shadowbound boots / boot components / shadowbound gloves / glove components / robe of enshroudment / robe components / shadow silk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L5) \[Shadow Lore\] · Syllina, Solusek, Shadow, Lore, follower, keeper · greeting |
| event\_say · 6 | e.message:findi("lore") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L7) \[ShadowBound Boots / ShadowBound Gloves / Robe of Enshroudment / Shadow Silk\] · Shadow, Lore, Necromancers, Boots, Gloves, Robe, Enshroudment, Silk, shadowbound, interested, secrets, highly, making |
| event\_say · 8 | e.message:findi("shadowbound boots") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L9) \[boot components\] · Boots, shadowbound, components, interested, purest, shadow |
| event\_say · 10 | e.message:findi("boot components") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L11) Boots, Shadow, Silk, Scepter, Sorrow, Castle, Mistmoore, Eye, Shadowed, Men, Skeletal, Rathe, Giant, Skeleton |
| event\_say · 12 | e.message:findi("shadowbound gloves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L13) \[glove components\] · Gloves, shadowbound, components, interested, purest, shadow |
| event\_say · 14 | e.message:findi("glove components") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L15) Gloves, Inky, Shadow, Silk, Scepter, Tears, Guk, Hand, Shadowed, Men, Skeletal, Rathe, Giant, Skeleton |
| event\_say · 16 | e.message:findi("robe of enshroudment") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L17) \[robe components\] · Robe, Enshroudment, components, interested, following, purest, shadow |
| event\_say · 18 | e.message:findi("robe components") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L19) Robe, Enshroudment, Large, Shadow, Silk, Werebat, Wing, Estate, Unrest, Mask, Shadowed, Men, Globe, Nokta |
| event\_say · 20 | e.message:findi("shadow silk") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L21) Shadow, Silk, 50, interested, secrets, making, pieces, gold · trade |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L27) Solusek, measures, believe, half |
| event\_trade · 30 | gold 50 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L31) Shadow, Wolf, Pelt, Silk, Swatch, Scroll, Gather, Shadows, components, following, together, tailor, extra · request • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 |
| event\_trade · 35 | Large Shadow Silk #16484 + A Werebat Wing #13239 + Mask of Shadow #2309 + Globe of Shadow #10535 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L36) Silk, Enshroudment, components, necessary, making, reward, globe · gratitude • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Robe of Enshroudment #1355 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | A Scepter #14363 + Hand of Shadow #13234 + A skeletal finger #10534 + Inky Shadow Silk #16485 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L42) Shadowbound, Gloves, components, gathered, wanting, weave, done · gratitude • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward ShadowBound Gloves #3318 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | A Scepter #14364 + Eye of Shadow #13180 + A skeletal toe #10533 + Shadow Silk #16483 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Syllina.lua#L48) Shadowbound, Boots, components, necessary, gathered, done · gratitude • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward ShadowBound Boots #3317 · XP 1000 · coin 0c 0s 0g 0p |

## T04610

**Tazgar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Tazgar.lua)

NPC candidates 80022

**Inputs** · hail / solusek ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | Faction Temple of Solusek Ro #415 -50 |
| event\_say · 5 | e.message:findi("solusek ro") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Tazgar.lua#L6) Solusek, Master, Fire, Keeper, Power |

## T04611

**Terblyn Zelbus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Terblyn_Zelbus.lua)

NPC candidates 80039

**Inputs** · hail / who is al / sorko talvazon / nifty secrets / selfish / vital information / teleportation / dragon circles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Terblyn_Zelbus.lua#L3) \[Al'Kabor\] · Terblyn, Zelbus, Kabor, assistants, pressures, al'kabor, couldn't, merchant · greeting · variable |
| event\_say · 4 | e.message:findi("who is al") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Terblyn_Zelbus.lua#L5) \[Sorko Talvazon\] · Master, Kabor, Norrath, Sorko, Talvazon, experiments, assistants, al'kabor, powerful, suffered |
| event\_say · 6 | e.message:findi("sorko talvazon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Terblyn_Zelbus.lua#L7) \[nifty secrets\] · Sorko, Talvazon, information, assistants, master's, decided, forever · trade, question |
| event\_say · 8 | e.message:findi("nifty secrets") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Terblyn_Zelbus.lua#L9) \[selfish\] · Hehe, Awhile, Sorko, Talvazon, Norrath, Kabor, Erudin, experiment, laboratory, al'kabor, informed, wouldn't · standing, question |
| event\_say · 10 | e.message:findi("selfish") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Terblyn_Zelbus.lua#L11) \[vital information\] · Kabor, Sorko, Over, Unfortunately, Enraged, Master, information, intercepted, distribute, handsomely, laboratory · request, warning, trade |
| event\_say · 12 | e.message:findi("vital information") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Terblyn_Zelbus.lua#L13) \[teleportation\] · Sorko, Kabor's, profitability, teleportation, enchantment, information, al'kabor's · request, trade, question |
| event\_say · 14 | e.message:findi("teleportation") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Terblyn_Zelbus.lua#L15) \[dragon circles\] · Aye, Translocation, Apparently, Care, Velious, teleportation, continent, location, circles, needing · directions, trade, question |
| event\_say · 16 | e.message:findi("dragon circles") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Terblyn_Zelbus.lua#L17) Kabor's, translocation, incantations, al'kabor's, delivering, determined · trade |

## T04612

**Vilissia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua)

NPC candidates 80014

**Inputs** · hail / runescale cloak / interested.\* cloak / acumen mask / interested.\* mask / tishan.\* kilt

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L4) \[runescale cloak / Tishan's kilt / acumen mask\] · Vilissia, Solusek, Tishan's, practitioner, runescale, wizardly, acumen, chosen |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("runescale cloak") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L6) \[interested / cloak\] · Runescale, interested, wonderful, defense, wizard, cloak · question |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* cloak") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L8) Cazic, Thule, Runes, Scale, Guk, Oasis, Marr, Lavastorm, cazic-thule, lizardscale, components, crocodiles, deepwater · request |
| event\_say · 2>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("acumen mask") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L10) \[interested / mask\] · interested, knowledge, obtaining, suggests, certain · question |
| event\_say · 2>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* mask") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L12) Guk, Shadow, Skull, Estate, Unrest, Ocean, Tears, bonechipped, components, headmaster, darkbone, shadowed · request |
| event\_say · 2>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("tishan.\* kilt") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L14) Tishan, Tishan's, Trankia, Everfrost, Mountains, interested, acquiring, mightiest, shadowed, counted · request |
| event\_say · 16 | otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L17) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L23) Solusek, measures, believe, half |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 0 and Glowing Mask #2352 + Bonechipped Mask #2367 + Patch of Shadow #2368 + Darkbone Skull #10558 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L26) Mask, Excellent, Solusek, necessary, acumen, praise, items, patch • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Acumen Mask #2366 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= 0 and Lambent Stone #10000 + Ruby #10035 + Ruby #10035 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L31) lambent, prize, ruby • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward Lambent Ruby #10118 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 0 and Lizardscale Cloak #2332 + Rune of Scale #10553 + Rune of Scale #10554 + Rune of Scale #10555 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L36) Runescale, Cloak, adventurer, expected, bargain, impress, return · request • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Runescale Cloak #2364 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 0 and Enchanted Platinum Bar #16507 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vilissia.lua#L41) Gavel, vulcanized, platinum, sent · trade • QuestReward Vulcanized Platinum Bar #19048 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04613

**Vira** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua)

NPC candidates 80015

**Inputs** · hail / elemental summoning / shovel of ponz / interested.\* shovel / broom of trilon / interested.\* broom / torch of alna / interested.\* torch / stein of ulissa / interested.\* stein

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L4) \[elemental summoning\] · Vira, Solusek, elementalist, interested, elemental, summoning, magician |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("elemental summoning") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L6) \[broom of Trilon / shovel of Ponz / torch of Alna / stein of Ulissa\] · Trilon, Ponz, Alna, Ulissa, construction, elementals, magicians, summoning, assist |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("shovel of ponz") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L8) \[interested / shovel\] · Ponz, interested, crafted, earthen, master, shovel · question |
| event\_say · 2>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* shovel") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L10) Ponz, Najena, components, construct, elemental, following, gargoyle · request |
| event\_say · 2>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("broom of trilon") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L12) \[interested / broom\] · Trilon, Mistress, Air, interested, infamous, broom, held, same · question |
| event\_say · 2>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* broom") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L14) Trilon, Najena, components, construct, elemental, following, magician · request |
| event\_say · 2>15 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("torch of alna") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L16) \[interested / torch\] · Alna, constructed, interested, mistress, torch, fire · question |
| event\_say · 2>17 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* torch") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L18) Alna, Najena, components, elemental, following, magician, emerald · request |
| event\_say · 2>19 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("stein of ulissa") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L20) \[interested / stein\] · Ulissa, interested, mistress, found, stein, water · question |
| event\_say · 2>21 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("interested.\* stein") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L22) Ulissa, Najena, components, elemental, following, magician, sapphire · request |
| event\_say · 24 | otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L25) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L31 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L31) Solusek, measures, believe, half |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 0 and A Broom #16544 + Cyclops Toes #16543 + Griffon Feathers #16538 + Star Ruby #10032 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L34) Trilon, adventurer, components, infamous, yourself, proven · gratitude, standing • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Broom of Trilon #6360 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= 0 and Ruby #10035 + Gargoyle Eye #10014 + A Shovel #16545 + Hill Giant Toes #16539 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L39) Shovel, Ponz, construct, displayed, ingenuity, needed, famed • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Shovel of Ponz #6361 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 0 and A Torch #16546 + Fire Drake Scale #16534 + Fire Emerald #10033 + Fire Giant Toes #16541 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L44) Torch, Alna, displayed, courage, thought, famous, pieces · directions • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Torch of Alna #6362 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 0 and Ice Giant Toes #16540 + Mermaid Scale #16542 + Sapphire #10034 + A Stein #16547 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vira.lua#L49) Ulissa, components, displayed, impressed, required, grant · question • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • QuestReward Stein of Ulissa #6363 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04614

**Vurgo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua)

NPC candidates 80016

**Inputs** · hail / harvester / scythe components / words of darkness / word components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L4) \[harvester / Words of Darkness\] · Vurgo, Solusek, Words, Darkness, harvester, follower, welcome, holder · greeting |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("harvester") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L6) \[scythe components\] · components, correct, scythe, forge · request |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("scythe components") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L8) shadowed, enemies, mortal, scythe, thing |
| event\_say · 2>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("words of darkness") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L10) \[word components\] · Words, Darkness, components, correct, scribe, word · request |
| event\_say · 2>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("word components") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L12) shadowed, enemies, mortal, thing, book |
| event\_say · 14 | otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L15) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L21) Solusek, measures, believe, half |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= 0 and Shadowed Scythe #5103 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L24) Estate, Unrest, Ocean, Tears, headmaster, disappear, following, harvester, banished · request, gratitude • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward A note #18944 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 0 and Shadowed Book #10529 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L29) Words, Darkness, Erudites, Lake, Rathe, Permafrost, 300, disappear, following, banished, shadowed, supplied · request, gratitude • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward A note #18945 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 0 and A fungus eye #10538 + Fire Opal #10031 + A shadowed knife #7331 + A note #18944 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L34) adventurer, components, harvester, necessary, shadowed · gratitude, trade • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward Harvester #5316 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= 0 and Book of Darkness #10536 + Book of Frost #10537 + A note #18945 + gold 300 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Vurgo.lua#L39) Words, Darkness, adventurer, components, necessary, earned, scribe · gratitude • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward Words of Darkness #10527 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04615

**Walthin Fireweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua)

NPC candidates 80011

**Inputs** · hail / no / yes / boots / gauntlets / greaves

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L6) Walthin, Fireweaver, Temple, Solusek, Norrath, protector, invented, ancient, journey, across · directions, greeting, question · variable |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("no") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L8) See source |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("yes") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L10) \[boots / gauntlets / greaves\] · Lambent, Armor, Cryssia, Stardreamer, Orstorm, Genni, Gardern, Vilissia, gauntlets, invented, friends, greaves, require · directions |
| event\_say · 4>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("boots") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L12) Alright, Firewalker, Boots, Lambent, Sapphire, Rune, Eye, require, middle, return, craft, items · request |
| event\_say · 4>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("gauntlets") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L14) Alright, Black, Silk, Gloves, Lambent, Star, Ruby, Shin, Gauntlets, retrieve, return, craft · request |
| event\_say · 4>15 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("greaves") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L16) Icy, Greaves, Lambent, Fire, Opal, Shin, return, craft, items · request |
| event\_say · 18 | otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L19) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 27 | player:GetFactionValue(NPC) \>= 0 and Firewalker Boots #2318 + Lambent Sapphire #10119 + Rune of the One Eye #10561 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L28) Quality, boots, bard, done · gratitude · variable • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Lambent Boots #4159 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | player:GetFactionValue(NPC) \>= 0 and Black Silk Gloves #2319 + Lambent Star Ruby #10117 + Shin Gauntlets #4114 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L33) gauntlets, lambent, earned, justly, done · gratitude · variable • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Lambent Gauntlets #4157 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | player:GetFactionValue(NPC) \>= 0 and Icy Greaves #4115 + Lambent Fire Opal #10128 + Shin Greaves #4116 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soltemple/Walthin_Fireweaver.lua#L38) greaves, lambent, always, done, earn · gratitude · variable • Faction Temple of Solusek Ro #415 10 • Faction Shadowed Men #416 -1 • QuestReward Lambent Greaves #4158 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

