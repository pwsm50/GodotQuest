# Temple of Solusek Ro · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a keeper](#i06708) · [a plasmatic priest](#i06709) · [a seeker](#i06684) · [a seeker](#i06685) · [a seeker](#i06686) · [a seeker](#i06687) · [a seeker](#i06710) · [a ward of ro](#i06711) · [an incarnate](#i06712) · [an undead knight](#i06713) · [an undead knight](#i06714) · [Blaize the Radiant](#i06688) · [Cryssia Stardreamer](#i06689) · [Gardern](#i06690) · [Gavel the Temperant](#i06691) · [Genni](#i06692) · [Joyce](#i06693) · [Lon the Redeemed](#i06694) · [Lord Lyfyx of Burwood](#i06695) · [Lord Searfire](#i06696) · [Ostorm](#i06697) · [Romar Sunto](#i06698) · [Solomen](#i06699) · [Sultin](#i06700) · [Syllina](#i06701) · [Tazgar](#i06702) · [Terblyn Zelbus](#i06703) · [Vilissia](#i06704) · [Vira](#i06705) · [Vurgo](#i06706) · [Walthin Fireweaver](#i06707)

## I06708

**a keeper** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/a_keeper.lua)

NPC candidates 80033, 80020, 80019, 80036, 80008, 80006, 80032, 80018, 80029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_blazing\_elemental · 80040, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I06709

**a plasmatic priest** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/a_plasmatic_priest.lua)

NPC candidates 27129, 80042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |

## I06684

**a seeker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80002.lua)

NPC candidates 80002

**Inputs** · plasmatic priest / solusek ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | Check\_Gender Check\_Gender e |
| event\_spawn · - | — | set\_timer 'check\_gender', 30 \* 1000 |
| event\_say · 26>27 | hour \>= hour\_low and hour \<= hour\_high → e.message:findi("plasmatic priest") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80002.lua#L28) consumed, interest, return, spoken, temple · request, standing |
| event\_say · 26>29 | hour \>= hour\_low and hour \<= hour\_high → e.message:findi("solusek ro") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80002.lua#L30) Solusek, Master, Fire, Keeper, Power |
| event\_timer · 36 | e.timer == 'check\_gender' | Check\_Gender Check\_Gender e |
| event\_trade · 44>45 | hour \>= hour\_low and hour \<= hour\_high → eq.handin({\[28051\] = 1}) | [L46 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80002.lua#L46) explosion, plasmatic, violently, priest's, shatters • [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80002.lua#L47) Triumvirate, Ixiblat, Fer, Norrath, destroying, consumes, continue, restored, goblins · hunt, question • AddToHateList player, 1 • spawn2 a\_plasmatic\_priest · 80042, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I06685

**a seeker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80005.lua)

NPC candidates 80005

**Inputs** · solusek ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("solusek ro") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80005.lua#L6) Solusek, Master, Fire, Keeper, Power |

## I06686

**a seeker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80021.lua)

NPC candidates 80021

**Inputs** · solusek ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("solusek ro") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80021.lua#L6) Solusek, Master, Fire, Keeper, Power |

## I06687

**a seeker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80028.lua)

NPC candidates 80028

**Inputs** · solusek ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("solusek ro") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/80028.lua#L6) Solusek, Master, Fire, Keeper, Power |

## I06710

**a seeker** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/a_seeker.lua)

NPC candidates 80028, 80021, 80005, 80002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Coral Statue of Tarew #28051 | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/a_seeker.lua#L7) violently, shatters, reddish, begins, closes • spawn2 a\_plasmatic\_priest · 80042, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06711

**a ward of ro** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/a_ward_of_ro.lua)

NPC candidates 80009, 80004, 80037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which == 1 | spawn2 an\_incarnate · 80043, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 5 | which == 2 | spawn2 an\_incarnate · 80043, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_incarnate · 80043, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I06712

**an incarnate** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_incarnate.lua)

NPC candidates 80043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 5 | which == 2 | spawn2 an\_incarnate · 80043, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 7 | which == 3 | spawn2 an\_incarnate · 80043, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_incarnate · 80043, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I06713

**an undead knight** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight.lua)

NPC candidates 80000

**Inputs** · hail / gruesome fate / worse predicament / create darkforge armor / seek the darkforge armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight.lua#L7) \[gruesome fate\] · Away, gruesome, torment, haste, place, share · standing |
| event\_say · 8 | e.message:findi("gruesome fate") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight.lua#L9) \[darkforge armor / worse predicament\] · Upon, shadowknight, predicament, swamplands, darkforge, captured · request, directions |
| event\_say · 10 | e.message:findi("worse predicament") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight.lua#L11) \[create darkforge armor\] · Grandyf, Vile, Since, unfortunates, associates, assembled, darkforge, gauntlets |
| event\_say · 12 | e.message:findi("create darkforge armor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight.lua#L13) \[seek the darkforge armor\] · Unfortunately, shadowknights, crusaders, darkforge, lizardman, naturally · directions, question |
| event\_say · 14 | e.message:findi("seek the darkforge armor") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight.lua#L15) Darkforge, Solusek, Mining, Company, enchanted, gauntlets, legplates, melatite, platinum · trade |
| event\_trade · 21 | Decayed Left Gauntlet #12292 + Decayed Right Gauntlet #12291 + Enchanted Platinum Bar #16507 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight.lua#L22) reward, done · gratitude · variable • SummonItem Darkforge Gauntlets #3144 |
| event\_trade · 24 | Decayed Left Legplate #12294 + Decayed Right Legplate #12293 + Melatite #12297 + Melatite #12297 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight.lua#L25) reward, done · gratitude · variable • SummonItem Darkforge Greaves #3145 |
| event\_trade · 27 | Decayed Left Boot #12296 + Decayed Right Boot #12295 + Fairy Dust #12106 + Fairy Dust #12106 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight.lua#L28) reward, done · gratitude · variable • SummonItem Darkforge Boots #3146 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06714

**an undead knight** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua)

NPC candidates 80001

**Inputs** · hail / bound to this land / shadowknight armor / lower body / darkforge armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua#L7) \[bound to this land\] · Leave, yourself, bound, place, land · directions, standing |
| event\_say · 8 | e.message:findi("bound to this land") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua#L9) \[shadowknight armor / lower body\] · shadowknight, complete, precious, failure, master |
| event\_say · 10 | e.message:findi("shadowknight armor") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua#L11) \[darkforge armor\] · crusaders, darkforge, lizardmen, worthless, decayed · question |
| event\_say · 12 | e.message:findi("lower body") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua#L13) \[darkforge armor\] · breastplates, champions, darkforge, vambraces, portions |
| event\_say · 14 | e.message:findi("darkforge armor") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua#L15) Darkforge, Freeport, Vambraces, Qeynos, Guard, breastplate, enchanted, minotaur, platinum, requires · trade |
| event\_trade · 21 | Decayed Helm #12283 + Decayed Visor #12284 + Damaged Militia Helm #13921 + Damaged Militia Helm #13921 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua#L22) reward, done · gratitude · variable • SummonItem Darkforge Helm #3140 |
| event\_trade · 24 | Decayed Breastplate #12285 + Decayed Chainmail #12286 + Enchanted Platinum Bar #16507 + Enchanted Platinum Bar #16507 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua#L25) reward, done · gratitude · variable • SummonItem Darkforge Breastplate #3141 |
| event\_trade · 27 | Decayed Left Vambrace #12288 + Decayed Right Vambrace #12287 + Qeynos Kite Shield #9023 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua#L28) reward, done · gratitude · variable • SummonItem Darkforge Vambraces #3142 |
| event\_trade · 30 | Decayed Left Bracer #12290 + Decayed Right Bracer #12289 + Broken Minotaur Lord's Horn #19075 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/an_undead_knight_.lua#L31) reward, done · gratitude · variable • SummonItem Darkforge Bracer #3143 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06688

**Blaize the Radiant** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua)

NPC candidates 80030

**Inputs** · hail / ingots and icons / reliant / ardent / fervent / penitent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| temple\_faction · - | — | Faction Temple of Solusek Ro #415 15 |
| temple\_faction · - | — | Faction Shadowed Men #416 -15 |
| temple\_faction · - | — | AddEXP 1000 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L13) \[Ingots and Icons\] · Blaize, Radiant, Brother, Gavel, Special, Ingots, Icons, retrieves, faithful, required, services, clerics · gratitude, greeting |
| event\_say · 14 | e.message:findi("ingots and icons") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L15) \[Reliant / Ardent / Fervent / Penitent\] · Ingots, Icons, Reliant, Ardent, Fervent, Penitent, require, virtues, cleric, named, held |
| event\_say · 16 | e.message:findi("reliant") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L17) Turgan, Reliant, Kithicor, Searching, Lake, Rathetear, Ingot, Icon, Enchanted, Platinum, Bar, always, burned, cabins · request, gratitude, trade |
| event\_say · 18 | e.message:findi("ardent") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L19) Theo, Ardent, Befallen, Babbinsbort, Poor, Everfrost, Ingot, Icon, 1, Galvanized, Platinum, Bar, necromancer, expedition · request, hunt, gratitude, trade |
| event\_say · 20 | e.message:findi("fervent") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L21) Jovan, Fervent, Kings, Court, Gull, Ocean, Tears, Highpass, Hold, Ingot, Icon, 1, Vulcanized, Platinum · request, gratitude, trade |
| event\_say · 22 | e.message:findi("penitent") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L23) Astrid, Penitent, Upper, Guk, Kerrans, Kerra, Ridge, Erudite, Maugarim, Ingot, Icon, Magnetized, Platinum, Bar · request, gratitude, trade |
| event\_trade · 29 | Ingot of the Reliant #19001 + Icon of the Reliant #19002 + Enchanted Platinum Bar #16507 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L30) reward, boots, done · gratitude • SummonItem Boots of the Reliant #4921 • temple\_faction temple\_faction e |
| event\_trade · 33 | Ingot of the Penitent #19007 + Icon of the Penitent #19008 + Magnetized Platinum Bar #19049 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L34) greaves, reward, done · gratitude • SummonItem Greaves of the Penitent #4924 • temple\_faction temple\_faction e |
| event\_trade · 37 | Ingot of the Ardent #19003 + Icon of the Ardent #19004 + Galvanized Platinum Bar #19047 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L38) gauntlets, reward, done · gratitude • SummonItem Gauntlets of the Ardent #4922 • temple\_faction temple\_faction e |
| event\_trade · 41 | Ingot of the Fervent #19005 + Icon of the Fervent #19006 + Vulcanized Platinum Bar #19048 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Blaize_the_Radiant.lua#L42) vambraces, reward, done · gratitude • SummonItem Vambraces of the Fervent #4923 • temple\_faction temple\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06689

**Cryssia Stardreamer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua)

NPC candidates 80012

**Inputs** · hail / no / yes / bracers / breastplate / helm / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L7) Cryssia, Stardreamer, Temple, Solusek, Norrath, protector, powerful, desires, journey, across · directions, question · variable |
| event\_say · 8 | e.message:findi("no") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L9) See source |
| event\_say · 10 | e.message:findi("yes") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L11) \[bracers / breastplate / helm / vambraces\] · Orstorm, Genni, Gardern, Vilissia, breastplate, vambraces, bracers, friends, lambent · directions |
| event\_say · 12 | e.message:findi("bracers") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L13) Alright, Dark, Boned, Bracelet, Griffenne, Charm, Lambent, Fire, Opal, bracers, needing, return, craft, items · request |
| event\_say · 14 | e.message:findi("breastplate") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L15) Basalt, Carapace, Gypsy, Lute, Lambent, Ruby, breastplate, difficult, needing, return, craft · request |
| event\_say · 16 | e.message:findi("helm") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L17) Mudwater, Rune, Opoline, Helm, Lambent, Star, Ruby, needing, craft, items, order · request |
| event\_say · 18 | e.message:findi("vambraces") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L19) Fiery, Vambraces, Rune, Eye, Lambent, Sapphire, portion |
| event\_trade · 25 | Dark Boned Bracelet #10564 + Griffenne Charm #10563 + Lambent Fire Opal #10128 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L26) Lambent, Bracers, done · gratitude • SummonItem Lambent Bracers #4156 |
| event\_trade · 28 | Basalt Carapace #4100 + Gypsy Lute #10565 + Lambent Ruby #10118 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L29) Lambent, Breastplate, done · gratitude • SummonItem Lambent Breastplate #4154 |
| event\_trade · 31 | Mudwater Rune #10559 + Opoline Helm #4099 + Lambent Star Ruby #10117 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L32) Lambent, Helm, done · gratitude • SummonItem Lambent Helm #4153 |
| event\_trade · 34 | Fiery Vambraces #4113 + Rune of the One Eye #10560 + Lambent Sapphire #10119 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Cryssia_Stardreamer.lua#L35) Lambent, Vambraces, done · gratitude • SummonItem Lambent Vambraces #4155 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06690

**Gardern** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gardern.lua)

NPC candidates 80034

**Inputs** · hail / staff of temperate flux \| lore to the staff / interested in the staff / weeping wand / interested in the wand

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| temple\_faction · - | — | Faction Temple of Solusek Ro #415 15 |
| temple\_faction · - | — | Faction Shadowed Men #416 -15 |
| temple\_faction · - | — | AddEXP 1000 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gardern.lua#L13) \[Staff of Temperate Flux / Weeping Wand\] · Gardern, Solusek, Staff, Temperate, Flux, Weeping, Wand, Wizardly, brethren, coveted, chosen, listed, among |
| event\_say · 14 | e.message:findi("staff of temperate flux") or e.message:findi("lore to the staff") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gardern.lua#L15) \[interested in the staff\] · Staff, Temperate, Flux, susceptibility, interested, elemental, creature, increase · question |
| event\_say · 16 | e.message:findi("interested in the staff") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gardern.lua#L17) Staff, Temperate, Flux, Heart, Fire, Inferno, Goblin, Wizard, Caverns, Solusek, Frost, Permafrost, Rod, Bone · request |
| event\_say · 18 | e.message:findi("weeping wand") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gardern.lua#L19) \[interested in the wand\] · Weeping, Wand, Wizard, concentration, interested, needed, focus, parry · question |
| event\_say · 20 | e.message:findi("interested in the wand") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gardern.lua#L21) Weeping, Wand, Silver, Tae, Feerrott, Bloodblack, Mountains, Rathe, Twice, Woven, Silk, Faerie, Guard, Faydark · request, trade |
| event\_trade · 27 | Heart of Fire #10548 + Heart of Frost #10549 + Rod of Bone #10550 + Darkwood Staff #6048 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gardern.lua#L28) Staff, Temperate, Flux, promised, craft, done · gratitude · variable • SummonItem Staff of Temperate Flux #6342 • temple\_faction temple\_faction e |
| event\_trade · 31 | Bloodblack Wand #10551 + Silver Wand #6338 + Twice-Woven Silk #10557 + Scepter #14364 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gardern.lua#L32) Weeping, Wand, promised, craft, done · gratitude · variable • SummonItem Weeping Wand #6341 • temple\_faction temple\_faction e |
| event\_trade · 35 | Sapphire #10034 + Sapphire #10034 + Lambent Stone #10000 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gardern.lua#L36) Genni, Lambent, Sapphire, sent • SummonItem Lambent Sapphire #10119 • temple\_faction temple\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06691

**Gavel the Temperant** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua)

NPC candidates 80031

**Inputs** · hail / ingots and icons / reverent / constant / devout / galvanized \| vulcanized \| magnetized

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| temple\_faction · - | — | Faction Temple of Solusek Ro #415 15 |
| temple\_faction · - | — | Faction Shadowed Men #416 -15 |
| temple\_faction · - | — | AddEXP 1000 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L13) \[ingots and icons / galvanized / vulcanized / magnetized\] · Solusek, Gavel, Temperant, Sister, Blaize, Because, galvanized, magnetized, vulcanized, enchanted, brothers · trade |
| event\_say · 14 | e.message:findi("ingots and icons") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L15) \[reverent / constant / devout\] · constant, reverent, require, virtues, cleric |
| event\_say · 16 | e.message:findi("reverent") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L17) Regis, Reverent, Lianna, Ferasa, Rathe, Mountains, Ask, enchanted, platinum, become, reward, forge · request, gratitude, trade |
| event\_say · 18 | e.message:findi("constant") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L19) Althuryn, Constant, Sludge, Runnyeye, Dwigus, Dagnor's, Cauldron, galvanized, brutally, platinum, goblins, called · request, gratitude, trade |
| event\_say · 20 | e.message:findi("devout") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L21) Nebbletob, Devout, Meldrath, Minotaur, Sentry, Everfrost, Brother, Theo, particularly, expedition, vulcanized, attacked, narrowly · request, gratitude, trade, conflict |
| event\_say · 22 | e.message:findi("galvanized") or e.message:findi("vulcanized") or e.message:findi("magnetized") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L23) Enchanted, Genni, Vilissia, Ostorm, galvanized, magnetized, vulcanized, platinum, bars · request, trade |
| event\_trade · 29 | Enchanted Platinum Bar #16507 + Enchanted Platinum Bar #16507 + Icon of the Reverent #19010 + Ingot of the Reverent #19009 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L30) crafted, skilled, bracer, cleric, truly · gratitude • SummonItem Bracers of the Reverent #4925 • temple\_faction temple\_faction e |
| event\_trade · 33 | Magnetized Platinum Bar #19049 + Magnetized Platinum Bar #19049 + Icon of Sacrament #19016 + Ingot of Sacrament #19015 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L34) crafted, skilled, cleric, weapon, truly · gratitude • SummonItem Caduceus of Sacrament #6407 • temple\_faction temple\_faction e |
| event\_trade · 37 | Galvanized Platinum Bar #19047 + Galvanized Platinum Bar #19047 + Ingot of the Constant #19011 + Icon of the Constant #19012 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L38) chestplate, crafted, skilled, cleric, truly · gratitude • SummonItem Chestplate of the Constant #4926 • temple\_faction temple\_faction e |
| event\_trade · 41 | Vulcanized Platinum Bar #19048 + Vulcanized Platinum Bar #19048 + Ingot of the Devout #19013 + Icon of the Devout #19014 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Gavel_the_Temperant.lua#L42) crafted, skilled, cleric, shield, truly · gratitude • SummonItem Shield of the Devout #9427 • temple\_faction temple\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06692

**Genni** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua)

NPC candidates 80024

**Inputs** · hail / lambent stones / star \| ruby / ruby / sapphire / fire opal / sell

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L7) \[lambent stones\] · Genni, Solusek, custodian, lambent, stones, temple, serve |
| event\_say · 8 | e.message:findi("lambent stones") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L9) \[star ruby / ruby / sapphire / fire opal\] · Lambent, Alone, receptacles, gemstones, combined, sapphire, making |
| event\_say · 10 | e.message:findi("star") and e.message:findi("ruby") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L11) Lambent, griffons, giants, rubies, stones, found · request |
| event\_say · 12 | e.message:findi("ruby") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L13) Sister, Vilissia, Though, lambent, secrets, making, rubies, stones · request |
| event\_say · 14 | e.message:findi("sapphire") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L15) Brother, Gardern, Though, sapphires, sapphire, lambent, making, secret · request |
| event\_say · 16 | e.message:findi("fire opal") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L17) \[sell / fire opal\] · Brother, Ostorm, Though, interested, lambent, making, secret, stones · request, trade |
| event\_say · 18 | e.message:findi("sell") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L19) 550, Remember, golden, coins, metal, fire, gold · trade |
| event\_trade · 25 | Star Ruby #10032 + Star Ruby #10032 + Lambent Stone #10000 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L26) lambent, prize, ruby, star • SummonItem Lambent Star Ruby #10117 • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 |
| event\_trade · 30 | gold 550 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L31) prize, fire, opal • SummonItem Fire Opal #10031 • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 |
| event\_trade · 35 | Enchanted Platinum Bar #16507 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Genni.lua#L36) Gavel, galvanized, platinum, sent · trade • SummonItem Galvanized Platinum Bar #19047 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06693

**Joyce** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua)

NPC candidates 80035

**Inputs** · hail / circlet of mist / interested in the circlet / clay bracelet / interested in the bracelet / earthen boots / interested in the boots / robe of the elements / interested in the robe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| temple\_faction · - | — | Faction Temple of Solusek Ro #415 15 |
| temple\_faction · - | — | Faction Shadowed Men #416 -15 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L12) \[Robe of the Elements / Clay Bracelet / Earthen Boots / Circlet of Mist\] · Joyce, Temple, Solusek, Robe, Elements, Clay, Bracelet, Earthen, Boots, Circlet, Mist, elementalist, guardian, magician |
| event\_say · 13 | e.message:findi("circlet of mist") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L14) \[interested in the circlet\] · Circlet, Mist, interested, beautiful, increase, produces, mental · question |
| event\_say · 15 | e.message:findi("interested in the circlet") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L16) Globe, Mist, Water, Ring, Tidal, Lord, Dagnor's, Cauldron, Evoluoy, Feerrott, Sapphire, components, alligator, festering |
| event\_say · 17 | e.message:findi("clay bracelet") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L18) \[interested in the bracelet\] · interested, protection, resistance, wonderful, bracelet · question |
| event\_say · 19 | e.message:findi("interested in the bracelet") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L20) Three, Rathe, Mountains, Ocean, Tears, necromancers, components, headmaster, somewhere, bracelet · request |
| event\_say · 21 | e.message:findi("earthen boots") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L22) \[interested in the boots\] · Earthen, Boots, Magician, interested, adornment, wonderful, animals, enhance · question |
| event\_say · 23 | e.message:findi("interested in the boots") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L24) Stone, Marker, Glyphed, Guard, Castle, Mistmoore, Heart, Skeleton, Soiled, Boots, Tonta, Knight, Guk, Cats · request |
| event\_say · 25 | e.message:findi("robe of the elements") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L26) \[interested in the robe\] · Robe, Elements, Magician, interested, protection, provides, attacks, cloak · question |
| event\_say · 27 | e.message:findi("interested in the robe") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L28) Robe, Elements, Twice, Woven, Cloak, Faerie, Guards, Faydark, twice-woven, components, elemental, needing, goblin · request |
| event\_trade · 34 | Globe of Mist #10545 + Ring of Evoluoy #10547 + Sapphire #10034 + Water Ring #10546 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L35) Circlet, Mist, magician, powerful, truly, done • SummonItem Circlet of Mist #2358 • temple\_faction temple\_faction e |
| event\_trade · 38 | Rune of Clay #10539 + Rune of Clay #10542 + Rune of Clay #10540 + Rune of Clay #10541 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L39) Clay, Bracelet, competent, impressed, earned, looked, runes · gratitude • SummonItem Clay Bracelet #2359 • temple\_faction temple\_faction e |
| event\_trade · 42 | Stone Marker #10543 + Cat's Eye Agate #10026 + Heart of Stone #10544 + Soiled Boots #2363 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L43) Earthen, Boots, magician, powerful, truly, done • SummonItem Earthen Boots #2357 • temple\_faction temple\_faction e • AddEXP 1000 |
| event\_trade · 48 | Fire Goblin Skin #2361 + Frost Goblin Skin #2362 + Spell: Elemental Armor #15109 + Twice-Woven Cloak #2360 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Joyce.lua#L49) Robe, Elements, magician, powerful, truly, done • SummonItem Robe of the Elements #1356 • temple\_faction temple\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06694

**Lon the Redeemed** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lon_the_Redeemed.lua)

NPC candidates 80007

**Inputs** · hail / rogue in need of redemption / conium darkblade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lon_the_Redeemed.lua#L7) \[rogue in need of redemption\] · House, Neriak, Burning, Prince, redemption, redeemed, talents, welcome, friend · greeting, question |
| event\_say · 8 | e.message:findi("rogue in need of redemption") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lon_the_Redeemed.lua#L9) \[Conium Darkblade\] · Ortallius, Conium, Darkblade, righteousness, commands, passion, stamina, former · request • SummonItem Sealed Note #18955 |
| event\_say · 11 | e.message:findi("conium darkblade") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lon_the_Redeemed.lua#L12) Conium, Darkblade, homeland, believe, dwarf's, poisons, shadows |

## I06695

**Lord Lyfyx of Burwood** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Lyfyx_of_Burwood.lua)

NPC candidates 80038

**Inputs** · hail / scale / xyfyl

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Lyfyx_of_Burwood.lua#L8) Temple, Burning, Prince, sanctuary, courtesy, welcome, follow, friend · greeting • DoAnim 24 |
| event\_say · 9 | e.message:findi("scale") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Lyfyx_of_Burwood.lua#L10) Tektite, peridot, desire |
| event\_say · 11 | e.message:findi("xyfyl") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Lyfyx_of_Burwood.lua#L12) Pronouncing, backwards, pronounce, silliness, court, names · conflict, question |
| event\_trade · 18 | Peridot #10028 + Tektite #12831 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Lyfyx_of_Burwood.lua#L19) performs, further, begins, bother, inside · directions, standing • Faction Temple of Solusek Ro #415 15 • Faction Shadowed Men #416 -15 • SummonItem Dragon Scales #12952 • AddEXP 50000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06696

**Lord Searfire** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Searfire.lua)

NPC candidates 80003

**Inputs** · hail / ronium / bar of the alloy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Searfire.lua#L7) Solusek, Called, Burning, Prince, occasionally, eternal, service, venture, always · request, directions, greeting |
| event\_say · 8 | e.message:findi("ronium") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Searfire.lua#L9) \[bar of the alloy\] · formula, metals, ronium, secret, temple · directions, question |
| event\_say · 10>12 | e.message:findi("bar of the alloy") → fac \<= 4 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Searfire.lua#L13) Sol, Cauldron, Within, Mistmoore, Underfoot, blacksmith, enchanted, combined, elements, melatite · request, trade • SummonItem Sol Cauldron #17977 |
| event\_say · 10>15 | e.message:findi("bar of the alloy") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Lord_Searfire.lua#L16) Seek, crusade, perform, service, desert, proven · directions, standing |

## I06697

**Ostorm** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua)

NPC candidates 80013

**Inputs** · hail / steal \| memories / losing / lose advanced memory / fifty gold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L7) \[steal / memories\] · Ostorm, Temple, Solusek, Kintaz, proximity, distance, guardian, memories, crystal |
| event\_say · 8 | e.message:findi("steal") or e.message:lower() == "memories" | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L9) \[losing / memories\] · Kintaz, Solusek, interested, memories, wardings, crystal, losing · question |
| event\_say · 10 | e.message:findi("losing") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L11) \[lose advanced memory\] · Recently, specialization, experimenting, specialized, advanced, filtered · question |
| event\_say · 12 | e.message:findi("lose advanced memory") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L13) exposure, crystal, effects, exposed, reverse · request |
| event\_say · 14 | e.message:findi("fifty gold") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L15) Kintaz, allowing, promised, remember, crystal, exposed · trade, question |
| event\_trade · 21 | Ruby #10035 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L22) \[fifty gold\] · memories, crystal, exposed, coming, stupor · trade, standing, question • [L30 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L30) 49, specialize, skills • SetSkill 43, 49 • SetSkill 44, 49 • SetSkill 45, 49 • SetSkill 46, 49 • SetSkill 47, 49 • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • AddEXP 1000 |
| event\_trade · 32 | gold 50 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L33) gratitude • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 |
| event\_trade · 36 | Fire Opal #10031 + Fire Opal #10031 + Lambent Stone #10000 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L37) Genni, Lambent, Fire, Opal, sent • SummonItem Lambent Fire Opal #10128 • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 |
| event\_trade · 41 | Enchanted Platinum Bar #16507 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Ostorm.lua#L42) Gavel, magnetized, platinum, sent · trade • SummonItem Magnetized Platinum Bar #19049 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06698

**Romar Sunto** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua)

NPC candidates 80026

**Inputs** · hail / darkwood staves / tash / reward / coin pouch / coin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua#L4) \[Coin / Tash / reward / Darkwood Staves\] · Romar, Sunto, Solusek, Coin, Tash, Darkwood, Staves, Staff, interested, dispenser, enchanter, searching, sometimes · gratitude, trade |
| event\_say · 5 | e.message:findi("darkwood staves") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua#L6) Lambent, Stone, Hill, Gant, Sand, Giant, Griffon, Darkwood, Staff · request |
| event\_say · 7 | e.message:findi("tash") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua#L8) Tash, jewelcrafter, enchanter, master, mighty |
| event\_say · 9 | e.message:findi("reward") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua#L10) Tashania, personal, course, reward, scroll, spell · gratitude |
| event\_say · 11 | e.message:findi("coin pouch") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua#L12) 10, Coin, Tash, antique, combine, gladly, silver, coins · trade • SummonItem Coin Pouch #17511 |
| event\_say · 14 | e.message:findi("coin") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua#L15) \[coin pouch\] · Tash, 10, Coin, Tome, 50, collection, interested, reportedly, detailing, different · request, trade |
| event\_trade · 20 | eq.handin({\[10000\] = 1}) | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua#L21) staff, stone • SummonItem Darkwood Staff #6048 • Faction Temple of Solusek Ro #415 15 • Faction Shadowed Men #416 -15 • AddEXP 1000 |
| event\_trade · 27 | eq.handin({\[10793\] = 1}) | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua#L28) Coin, Tash, Tashania, enchanted, promised, scroll, fully, debt · trade • SummonItem Spell: Tashania #15678 • Faction Temple Of Sol Ro #5029 15 • Faction Shadowed Men #416 -15 • AddEXP 1000 |
| event\_trade · 34 | eq.handin({\[10790\] = 1}) | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Romar_Sunto.lua#L35) Coin, Tash, Tarn, Visilin, High, enchanted, keep · trade • SummonItem Coin of Tash #10790 |
| event\_trade · 37 | eq.handin({gold = 50}) | SummonItem Tome of Tesh #18032 |

## I06699

**Solomen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Solomen.lua)

NPC candidates 80023

**Inputs** · hail / history / wizards / agree

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Solomen.lua#L8) Norrath, history, scribe, found, magic, study |
| event\_say · 9 | e.message:findi("history") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Solomen.lua#L10) beginnings, everything, chronicle, consider, modern |
| event\_say · 11 | e.message:findi("wizards") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Solomen.lua#L12) Camin, Erudin, delivered, undertake, envelope, wizard, agree · directions, question |
| event\_say · 13 | e.message:findi("agree") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Solomen.lua#L14) journey, luck · directions • SummonItem Note to Camin #18088 |
| event\_trade · 21 | Magically Sealed Bag #14340 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Solomen.lua#L22) Solusek, actually, wizards, proud, staff, world · request • SummonItem Staff of the Four #14341 • Faction Truespirit #404 -100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06700

**Sultin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua)

NPC candidates 80025

**Inputs** · hail / incandescent / wand / mask / gloves / interested \| rod / rod

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| temple\_faction · - | — | Faction Temple of Solusek Ro #415 5 |
| temple\_faction · - | — | Faction Shadowed Men #416 -1 |
| temple\_faction · - | — | AddEXP 1000 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L13) \[Incandescent / Rod\] · Sultin, Incandescent, Rod, Insidious, Glamour, Enchanter, keeper, power, three, deal |
| event\_say · 14 | e.message:findi("incandescent") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L15) \[Wand / Mask / Gloves / interested\] · Incandescent, Wand, Mask, Gloves, interested, items, power, three · question |
| event\_say · 16 | e.message:findi("wand") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L17) Incandescent, Wand, Pouch, Silver, Dust, Werebat, Estate, Unrest, Silvered, Guard, Temple, Cazic, Thule, Esmirella · request, trade |
| event\_say · 18 | e.message:findi("mask") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L19) Incandescent, Mask, Glowing, Guk, Runes, Fortune, Rune, Dark, Elf, Enynti, Chasm, Castle, Mistmoore, 50 · request, gratitude |
| event\_say · 20 | e.message:findi("gloves") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L21) Incandescent, Gloves, Glowing, Shadowed, Men, Radiant, Cazic, Thule, Enchanted, Gleaming, 50, Tizina, Lavastorm, Gypsies · request |
| event\_say · 22>23 | e.message:findi("interested") and e.message:findi("rod") → player:GetFaction(NPC) \> 4 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L24) perform, service, proven, trust, worth · standing |
| event\_say · 22>25 | e.message:findi("interested") and e.message:findi("rod") → otherwise | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L26) Golden, Rod, Guk, Shining, Stone, Shadowed, Men, Cynthia, Rathe, Mountain, Gypsy, Clan, 50, Insidious · request |
| event\_say · 28 | e.message:findi("rod") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L29) \[interested / rod\] · Rod, Insidious, Glamour, Charisma, interested, obtaining, increase, whomever, deceit · question |
| event\_trade · 35 | Glowing Glamour Stone #10087 + Golden Rod #6337 |  |
| event\_trade · 35>36 | Glowing Glamour Stone #10087 + Golden Rod #6337 → player:GetFaction(NPC) \> 4 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L37) perform, service, proven, trust, worth · standing |
| event\_trade · 35>38 | Glowing Glamour Stone #10087 + Golden Rod #6337 → otherwise | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L39) reward, done · gratitude · variable • SummonItem Rod of Insidious Glamour #6329 • temple\_faction temple\_faction e |
| event\_trade · 43 | Pouch of Silver Dust #12240 + Glowing Silver Wand #6340 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L44) incandescent, resourceful, earned, wand · gratitude • SummonItem Incandescent Wand #6334 • temple\_faction temple\_faction e |
| event\_trade · 47 | Glowing Gloves #2353 + Enchanted Gloves #2354 + Gleaming Gloves #2355 + Radiant Gloves #2356 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L48) Four, better, gloves, return, given, pairs · request, question • SummonItem Incandescent Gloves #2351 • temple\_faction temple\_faction e |
| event\_trade · 51 | Glowing Mask #2352 + Rune of Fortune #10530 + Rune of Fortune #10531 + Rune of Fortune #10532 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Sultin.lua#L52) Fortune, favors, mask • SummonItem Incandescent Mask #2350 • temple\_faction temple\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06701

**Syllina** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua)

NPC candidates 80017

**Inputs** · hail / shadow lore / shadowbound boots / boot components / shadowbound gloves / glove components / robe of enshroudment / robe components / shadow silk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| temple\_faction · - | — | Faction Temple of Solusek Ro #415 15 |
| temple\_faction · - | — | Faction Shadowed Men #416 -15 |
| temple\_faction · - | — | AddEXP 1000 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L13) \[Shadow Lore\] · Syllina, Solusek, Shadow, Lore, follower, keeper · greeting |
| event\_say · 14 | e.message:findi("shadow lore") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L15) \[ShadowBound Boots / ShadowBound Gloves / Robe of Enshroudment / Shadow Silk\] · Shadow, Lore, Necromancers, Boots, Gloves, Robe, Enshroudment, Silk, shadowbound, interested, secrets, highly, making |
| event\_say · 16 | e.message:findi("shadowbound boots") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L17) \[boot components\] · Boots, shadowbound, components, interested, purest, shadow |
| event\_say · 18 | e.message:findi("boot components") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L19) Boots, Shadow, Silk, Scepter, Sorrow, Castle, Mistmoore, Eye, Shadowed, Men, Skeletal, Rathe, Giant, Skeleton |
| event\_say · 20 | e.message:findi("shadowbound gloves") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L21) \[glove components\] · Gloves, shadowbound, components, interested, purest, shadow |
| event\_say · 22 | e.message:findi("glove components") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L23) Gloves, Inky, Shadow, Silk, Scepter, Tears, Guk, Hand, Shadowed, Men, Skeletal, Rathe, Giant, Skeleton |
| event\_say · 24 | e.message:findi("robe of enshroudment") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L25) \[robe components\] · Robe, Enshroudment, components, interested, following, purest, shadow |
| event\_say · 26 | e.message:findi("robe components") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L27) Robe, Enshroudment, Large, Shadow, Silk, Werebat, Wing, Estate, Unrest, Mask, Shadowed, Men, Globe, Nokta |
| event\_say · 28 | e.message:findi("shadow silk") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L29) Shadow, Silk, 50, interested, secrets, making, pieces, gold · trade |
| event\_trade · 35 | gold 50 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L36) Shadow, Wolf, Pelt, Silk, Swatch, Scroll, Gather, Shadows, components, following, together, tailor, extra · request • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 |
| event\_trade · 39 | Large Shadow Silk #16484 + Werebat Wing #13239 + Mask of Shadow #2309 + Globe of Shadow #10535 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L40) promised, done, robe · gratitude · variable • SummonItem Robe of Enshroudment #1355 • temple\_faction temple\_faction e |
| event\_trade · 43 | Scepter #14363 + Hand of Shadow #13234 + Skeletal Finger #10534 + Inky Shadow Silk #16485 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L44) promised, gloves, done · gratitude · variable • SummonItem ShadowBound Gloves #3318 • temple\_faction temple\_faction e |
| event\_trade · 47 | Scepter #14364 + Eye of Shadow #13180 + Skeletal Toe #10533 + Shadow Silk #16483 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Syllina.lua#L48) promised, boots, done · gratitude · variable • SummonItem ShadowBound Boots #3317 • temple\_faction temple\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06702

**Tazgar** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Tazgar.lua)

NPC candidates 80022

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | Faction Temple of Solusek Ro #415 -50 |

## I06703

**Terblyn Zelbus** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Terblyn_Zelbus.lua)

NPC candidates 80039

**Inputs** · hail / al \| kabor / sorko talvazon / nifty secrets / selfish / vital information / teleportation / dragon circles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Terblyn_Zelbus.lua#L6) \[Al'Kabor\] · Terblyn, Zelbus, Kabor, assistants, pressures, al'kabor, couldn't, merchant · greeting · variable |
| event\_say · 7 | e.message:findi("al") and e.message:findi("kabor") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Terblyn_Zelbus.lua#L8) \[Sorko Talvazon\] · Master, Kabor, Norrath, Sorko, Talvazon, experiments, assistants, al'kabor, powerful, suffered |
| event\_say · 9 | e.message:findi("sorko talvazon") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Terblyn_Zelbus.lua#L10) \[nifty secrets\] · Sorko, Talvazon, information, assistants, master's, decided, forever · trade, question |
| event\_say · 11 | e.message:findi("nifty secrets") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Terblyn_Zelbus.lua#L12) \[selfish\] · Hehe, Awhile, Sorko, Talvazon, Norrath, Kabor, Erudin, experiment, laboratory, al'kabor, informed, wouldn't · standing, question |
| event\_say · 13 | e.message:findi("selfish") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Terblyn_Zelbus.lua#L14) \[vital information\] · Kabor, Sorko, Over, Unfortunately, Enraged, Master, information, intercepted, distribute, handsomely, laboratory · request, warning, trade |
| event\_say · 15 | e.message:findi("vital information") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Terblyn_Zelbus.lua#L16) \[teleportation\] · Sorko, Kabor's, profitability, teleportation, enchantment, information, al'kabor's · request, trade, question |
| event\_say · 17 | e.message:findi("teleportation") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Terblyn_Zelbus.lua#L18) \[dragon circles\] · Aye, Translocation, Apparently, Care, Velious, teleportation, continent, location, circles, needing · directions, trade, question |
| event\_say · 19 | e.message:findi("dragon circles") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Terblyn_Zelbus.lua#L20) Kabor's, translocation, incantations, al'kabor's, delivering, determined · trade |

## I06704

**Vilissia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua)

NPC candidates 80014

**Inputs** · hail / runescale cloak / interested in the cloak / tishans kilt \| tishan's kilt / acumen mask \| interested in the mask

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| temple\_faction · - | — | Faction Temple of Solusek Ro #415 15 |
| temple\_faction · - | — | Faction Shadowed Men #416 -15 |
| temple\_faction · - | — | AddEXP 1000 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua#L13) \[Runescale Cloak / Tishans Kilt / Acumen Mask\] · Vilissia, Solusek, Wizardly, Runescale, Cloak, Tishans, Kilt, Acumen, Mask, practitioner, chosen, keeper, arts, lore |
| event\_say · 14 | e.message:findi("runescale cloak") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua#L15) \[interested in the cloak\] · Runescale, Wizard, interested, wonderful, defense, cloak, item · question |
| event\_say · 16 | e.message:findi("interested in the cloak") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua#L17) Runescale, Cloak, Lizardscale, Feerrott, Runes, Scale, Crocodiles, Saltwater, Caverns, Guk, Deepwater, Oasis, Marr, Firescale · request |
| event\_say · 18 | e.message:findi("tishans kilt") or e.message:findi("tishan's kilt") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua#L19) Tishan, Tishans, Kilt, Shadowed, Ball, Men, Trankia, Everfrost, Mountains, interested, acquiring, mightiest, counted, enemies · request |
| event\_say · 20 | e.message:findi("acumen mask") or e.message:findi("interested in the mask") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua#L21) Acumen, Mask, Glowing, Skeletal, Monk, Caverns, Guk, Patch, Shadow, Shadowed, Men, Darkbone, Skull, Skeleton · request |
| event\_trade · 27 | Glowing Mask #2352 + Patch of Shadow #2368 + Darkbone Skull #10558 + Bonechipped Mask #2367 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua#L28) powerful, crafted, wizard, truly, done · gratitude · variable • SummonItem Acumen Mask #2366 • temple\_faction temple\_faction e |
| event\_trade · 31 | Lizardscale Cloak #2332 + Rune of Scale #10553 + Rune of Scale #10554 + Rune of Scale #10555 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua#L32) powerful, crafted, wizard, cloak, truly · gratitude · variable • SummonItem Runescale Cloak #2364 • temple\_faction temple\_faction e |
| event\_trade · 35 | Ruby #10035 + Ruby #10035 + Lambent Stone #10000 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua#L36) Okay, Lambent, Ruby • SummonItem Lambent Ruby #10118 • temple\_faction temple\_faction e |
| event\_trade · 39 | Enchanted Platinum Bar #16507 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vilissia.lua#L40) Gavel, vulcanized, platinum, sent · trade • SummonItem Vulcanized Platinum Bar #19048 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06705

**Vira** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua)

NPC candidates 80015

**Inputs** · hail / elemental summoning / broom of trilon / interested \| broom / shovel of ponz / interested \| shovel / stein of ulissa / interested \| stein / torch of alna / interested \| torch

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| temple\_faction · - | — | AddEXP 1000 |
| temple\_faction · - | — | Faction Temple of Solusek Ro #415 15 |
| temple\_faction · - | — | Faction Shadowed Men #416 -15 |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L14) \[elemental summoning\] · Vira, Solusek, elementalist, interested, elemental, summoning, magician |
| event\_say · 15 | e.message:findi("elemental summoning") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L16) \[broom of Trilon / shovel of Ponz / torch of Alna / stein of Ulissa\] · Trilon, Ponz, Alna, Ulissa, construction, elementals, magicians, summoning, secrets |
| event\_say · 17 | e.message:findi("broom of trilon") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L18) \[interested in the broom\] · Trilon, Mistress, Air, interested, infamous, broom, held, same · question |
| event\_say · 19 | e.message:findi("interested") and e.message:findi("broom") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L20) Trilon, Najena, components, construct, elemental, following, magician · request |
| event\_say · 21 | e.message:findi("shovel of ponz") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L22) \[interested in the shovel\] · Ponz, interested, crafted, earthen, master, shovel · question |
| event\_say · 23 | e.message:findi("interested") and e.message:findi("shovel") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L24) Ponz, Najena, components, construct, elemental, following, gargoyle · request |
| event\_say · 25 | e.message:findi("stein of ulissa") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L26) \[interested in the stein\] · Ulissa, interested, mistress, found, stein, water · question |
| event\_say · 27 | e.message:findi("interested") and e.message:findi("stein") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L28) Ulissa, Najena, components, elemental, following, magician, sapphire · request |
| event\_say · 29 | e.message:findi("torch of alna") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L30) \[interested in the torch\] · Alna, constructed, interested, mistress, torch, fire · question |
| event\_say · 31 | e.message:findi("interested") and e.message:findi("torch") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L32) Alna, Najena, components, elemental, following, magician, emerald · request |
| event\_trade · 38 | Broom #16544 + Cyclops Toes #16543 + Griffon Feathers #16538 + Star Ruby #10032 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L39) Trilon, adventurer, components, infamous, yourself, proven · gratitude, standing • SummonItem Broom of Trilon #6360 • temple\_faction temple\_faction e |
| event\_trade · 42 | Ruby #10035 + Gargoyle Eye #10014 + Shovel #16545 + Hill Giant Toes #16539 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L43) Shovel, Ponz, construct, displayed, ingenuity, needed, famed • SummonItem Shovel of Ponz #6361 • temple\_faction temple\_faction e |
| event\_trade · 46 | Ice Giant Toes #16540 + Mermaid Scale #16542 + Sapphire #10034 + Stein #16547 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L47) Ulissa, components, displayed, impressed, required, grant · question • SummonItem Stein of Ulissa #6363 • temple\_faction temple\_faction e |
| event\_trade · 50 | Torch #16546 + Fire Drake Scale #16534 + Fire Emerald #10033 + Fire Giant Toes #16541 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vira.lua#L51) Torch, Alna, displayed, courage, thought, famous, pieces · directions • SummonItem Torch of Alna #6362 • temple\_faction temple\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06706

**Vurgo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua)

NPC candidates 80016

**Inputs** · hail / harvester / scythe components / words of darkness / word components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua#L8) \[harvester / Words of Darkness\] · Vurgo, Solusek, Words, Darkness, harvester, follower, welcome, holder · greeting |
| event\_say · 9 | e.message:findi("harvester") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua#L10) \[scythe components\] · components, correct, scythe, forge · request |
| event\_say · 11 | e.message:findi("scythe components") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua#L12) shadowed, enemies, mortal, scythe, thing |
| event\_say · 13 | e.message:findi("words of darkness") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua#L14) \[word components\] · Words, Darkness, components, correct, scribe, word · request |
| event\_say · 15 | e.message:findi("word components") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua#L16) shadowed, enemies, mortal, thing, book |
| event\_trade · 22 | Shadowed Scythe #5103 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua#L23) Shadowed, Scythe, Man, Harvester, Fungus, Eye, Mortuary, Estate, Unrest, Knife, Island, Goblin, Headmaster, Ocean · request, gratitude • SummonItem Note #18944 • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • AddEXP 1000 |
| event\_trade · 29 | Note #18944 + Fungus Eye #10538 + Shadowed Knife #7331 + Fire Opal #10031 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua#L30) Harvester, adventurer, components, necessary, earned, scythe · gratitude • SummonItem Harvester #5316 • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • AddEXP 1000 |
| event\_trade · 36 | Shadowed Book #10529 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua#L37) Words, Darkness, Erudites, Lake, Rathe, Permafrost, 300, disappear, following, banished, shadowed, supplied · request, gratitude • SummonItem Note #18945 • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • AddEXP 1000 |
| event\_trade · 43 | Note #18945 + Book of Darkness #10536 + Book of Frost #10537 + gold 300 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Vurgo.lua#L44) Words, Darkness, adventurer, components, necessary, earned, scribe · gratitude • SummonItem Words of Darkness #10527 • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06707

**Walthin Fireweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua)

NPC candidates 80011

**Inputs** · hail / lambent stones / lambent armor / lambent gauntlets / lambent greaves / lambent boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua#L9) \[lambent stones / lambent armor\] · Walthin, Fireweaver, League, Antonican, Bards, Cryssia, Solusek, interested, followers, standing, lambent, perfect |
| event\_say · 10 | e.message:findi("lambent stones") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua#L11) Lambent, Genni, information, gemstones, midnight, stones, color |
| event\_say · 12 | e.message:findi("lambent armor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua#L13) \[lambent gauntlets / lambent greaves / lambent boots\] · Lambent, Solusek, Cryssia, custom-crafted, meadowgreen, especially, interested, enchanted |
| event\_say · 14 | e.message:findi("lambent gauntlets") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua#L15) Lambent, Solusek, Castle, Mistmoore, Genni, exceptionally, interested, followers, following, gauntlets · request |
| event\_say · 16 | e.message:findi("lambent greaves") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua#L17) Collect, Permafrost, leggings, caverns, greaves, lambent, bestow · request |
| event\_say · 18 | e.message:findi("lambent boots") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua#L19) Lambent, Solusek, Mage, Eye, Froon, firewalker, sapphire, portion, almost, choice · request |
| event\_trade · 26 | Firewalker Boots #2318 + Lambent Sapphire #10119 + Rune of the One Eye #10561 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua#L27) Excellent, Lambent, Boots • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -5 • QuestReward Lambent Boots #4159 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Black Silk Gloves #2319 + Lambent Star Ruby #10117 + Shin Gauntlets #4114 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua#L32) Excellent, Lambent, Gauntlets • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -5 • QuestReward Lambent Gauntlets #4157 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Icy Greaves #4115 + Lambent Fire Opal #10128 + Shin Greaves #4116 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soltemple/Walthin_Fireweaver.lua#L37) Excellent, Lambent, Greaves • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -5 • QuestReward Lambent Greaves #4158 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

