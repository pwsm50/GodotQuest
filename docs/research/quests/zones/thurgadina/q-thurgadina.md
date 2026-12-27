# The City of Thurgadin · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#q05487) · [Adia Coldbeard](#q05488) · [Agar](#q05489) · [Agent of Druzzil](#q05490) · [Argash](#q05491) · [Avalanche](#q05492) · [Battlepriest Daragor](#q05493) · [Betti Frostweaver](#q05494) · [Boris](#q05495) · [Brimgald Brightsteel](#q05496) · [Brina Snowfox](#q05497) · [Captain Njall](#q05498) · [Clifus](#q05499) · [Cobi Frostbeard](#q05500) · [Dalgrim Underbelly](#q05501) · [Doogle McBanick](#q05502) · [Dorin Amberfeld](#q05503) · [Durgan Bottlenip](#q05504) · [Elder Reevis](#q05505) · [Erdarf Restil](#q05506) · [Fergus Sawdust](#q05507) · [Flonts](#q05508) · [Foreman Felspar](#q05509) · [fronden](#q05572) · [Frostpaw](#q05510) · [Frundle Frenkler](#q05511) · [Gilthan Brittleblade](#q05512) · [Grand Historian Thoridain](#q05513) · [Grimthor Brewbeard](#q05514) · [Guard Baldvin](#q05515) · [Guard Bjorn](#q05516) · [Guard Clorn](#q05517) · [Guard Dagur](#q05518) · [Guard Dobbs](#q05519) · [Guard Enre](#q05520) · [Guard Eyvindur](#q05521) · [Guard Gord](#q05522) · [Guard Kristrun](#q05523) · [Guard Leif](#q05524) · [Guard Mason](#q05525) · [Guard Pert](#q05526) · [Hakon Brightsteel](#q05527) · [horasug](#q05573) · [Hunter Tarvin](#q05528) · [Initiate Corrith](#q05529) · [Initiate Kroskain](#q05530) · [Jorumin](#q05531) · [Karey](#q05532) · [Kyla Frostbeard](#q05533) · [Leifur](#q05534) · [Lieutenant Grimur](#q05535) · [Lieutenant Ulfur](#q05536) · [Lorekeeper Brita](#q05537) · [Lorekeeper Derrin](#q05538) · [Lorekeeper Einar](#q05539) · [Lorekeeper Gundlt](#q05540) · [Lorekeeper Zorik](#q05541) · [Loremaster Borannin](#q05542) · [Loremaster Dorinan](#q05543) · [Loremaster Einar](#q05544) · [Loremaster Sarl](#q05485) · [Loremaster Sarl](#q05486) · [Mandla Klolp](#q05545) · [Mauren Frostbeard](#q05546) · [Meg Tucter](#q05547) · [Mordin Frostcleaver](#q05548) · [Nimren Stonecutter](#q05549) · [Normon Stonetooth](#q05550) · [Pearce Icefang](#q05551) · [Perkins Doughbeard](#q05552) · [Petcas Coldbeard](#q05553) · [Pythic Urson](#q05554) · [Rexx Frostweaver](#q05555) · [ronodun](#q05574) · [Rumagur](#q05556) · [script init](#q05576) · [Talem Tucter](#q05557) · [Tavir](#q05558) · [Templar Franchus](#q05559) · [Templar Tingar](#q05560) · [Terman Underbelly](#q05561) · [Thermin Wandereye](#q05562) · [thoridain](#q05575) · [Timer](#q05563) · [Tobart Dirkins](#q05564) · [Trademaster Kroven](#q05565) · [Travit Conwil](#q05566) · [Trita Coldheart](#q05567) · [Ungdin](#q05568) · [Valdicar Shadowfrost](#q05569) · [Yates the Butler](#q05570) · [You](#q05571)

## Q05487

**** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/115041.lua)

NPC candidates 115041

Source text matches [T05201](../../zones/thurgadina/t-thurgadina.md#t05201). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05488

**Adia Coldbeard** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Adia_Coldbeard.lua)

NPC candidates 115140

Source text matches [T05202](../../zones/thurgadina/t-thurgadina.md#t05202). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05489

**Agar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Agar.lua)

NPC candidates 115160

**Inputs** · hail

Source text matches [T05203](../../zones/thurgadina/t-thurgadina.md#t05203). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05490

**Agent of Druzzil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Agent_of_Druzzil.lua)

NPC candidates 1200021

**Inputs** · Hail / bod

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Agent_of_Druzzil.lua#L5) \[bodies\] · Kromzek, Divide, Icewell, distribution, preventing, encounter, specific, temporal · greeting · variable |
| event\_say · 6 | e.message:findi("bod") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Agent_of_Druzzil.lua#L7) Allow, can't, body · directions, question • CastSpell 982, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05491

**Argash** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Argash.lua)

NPC candidates 115166

Source text matches [T05204](../../zones/thurgadina/t-thurgadina.md#t05204). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05492

**Avalanche** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Avalanche.lua)

NPC candidates 115184

Source text matches [T05205](../../zones/thurgadina/t-thurgadina.md#t05205). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05493

**Battlepriest Daragor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Battlepriest_Daragor.lua)

NPC candidates 115033

Source text matches [T05206](../../zones/thurgadina/t-thurgadina.md#t05206). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05494

**Betti Frostweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Betti_Frostweaver.lua)

NPC candidates 115168

**Inputs** · hail / embroidered / pattern / sacred coldain thread

Source text matches [T05207](../../zones/thurgadina/t-thurgadina.md#t05207). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05495

**Boris** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Boris.lua)

NPC candidates 115078

**Inputs** · hail

Source text matches [T05208](../../zones/thurgadina/t-thurgadina.md#t05208). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05496

**Brimgald Brightsteel** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Brimgald_Brightsteel.lua)

NPC candidates 115169

**Inputs** · hail

Source text matches [T05209](../../zones/thurgadina/t-thurgadina.md#t05209). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05497

**Brina Snowfox** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Brina_Snowfox.lua)

NPC candidates 115171

**Inputs** · hail

Source text matches [T05210](../../zones/thurgadina/t-thurgadina.md#t05210). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05498

**Captain Njall** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Captain_Njall.lua)

NPC candidates 115114

Source text matches [T05211](../../zones/thurgadina/t-thurgadina.md#t05211). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05499

**Clifus** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Clifus.lua)

NPC candidates 115089

**Inputs** · hail / drink

Source text matches [T05212](../../zones/thurgadina/t-thurgadina.md#t05212). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05500

**Cobi Frostbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Cobi_Frostbeard.lua)

NPC candidates 115150

**Inputs** · hail / druid / tunic / cap / sleeves / gloves / bracers / leggings / boots

Source text matches [T05213](../../zones/thurgadina/t-thurgadina.md#t05213). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05501

**Dalgrim Underbelly** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Dalgrim_Underbelly.lua)

NPC candidates 115146

**Inputs** · hail / material / helm / breastplate / armplates / bracers / gauntlets / greaves / boots

Source text matches [T05214](../../zones/thurgadina/t-thurgadina.md#t05214). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05502

**Doogle McBanick** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Doogle_McBanick.lua)

NPC candidates 115142

**Inputs** · hail / mug

Source text matches [T05215](../../zones/thurgadina/t-thurgadina.md#t05215). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05503

**Dorin Amberfeld** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Dorin_Amberfeld.lua)

NPC candidates 115070

**Inputs** · hail / sad / mine

Source text matches [T05216](../../zones/thurgadina/t-thurgadina.md#t05216). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05504

**Durgan Bottlenip** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Durgan_Bottlenip.lua)

NPC candidates 115163

**Inputs** · hail

Source text matches [T05217](../../zones/thurgadina/t-thurgadina.md#t05217). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05505

**Elder Reevis** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Elder_Reevis.lua)

NPC candidates 115068

**Inputs** · hail / day / seen

Source text matches [T05218](../../zones/thurgadina/t-thurgadina.md#t05218). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05506

**Erdarf Restil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Erdarf_Restil.lua)

NPC candidates 115120

**Inputs** · hail / priestly magic / old one / done

Source text matches [T05219](../../zones/thurgadina/t-thurgadina.md#t05219). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05507

**Fergus Sawdust** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Fergus_Sawdust.lua)

NPC candidates 115065

**Inputs** · hail / carpentry / rotten

Source text matches [T05220](../../zones/thurgadina/t-thurgadina.md#t05220). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05508

**Flonts** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Flonts.lua)

NPC candidates 115009

**Inputs** · hail

Source text matches [T05221](../../zones/thurgadina/t-thurgadina.md#t05221). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05509

**Foreman Felspar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Foreman_Felspar.lua)

NPC candidates 115087

Source text matches [T05222](../../zones/thurgadina/t-thurgadina.md#t05222). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05572

**fronden** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/encounters/fronden.lua)

NPC candidates 115010, 115014

Source text matches [T05285](../../zones/thurgadina/t-thurgadina.md#t05285). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05510

**Frostpaw** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Frostpaw.lua)

NPC candidates 115183

Source text matches [T05223](../../zones/thurgadina/t-thurgadina.md#t05223). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05511

**Frundle Frenkler** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Frundle_Frenkler.lua)

NPC candidates 115006

**Inputs** · velium vapor / velium vial / velium vapor \| velium vial

Source text matches [T05224](../../zones/thurgadina/t-thurgadina.md#t05224). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05512

**Gilthan Brittleblade** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Gilthan_Brittleblade.lua)

NPC candidates 115172

**Inputs** · hail

Source text matches [T05225](../../zones/thurgadina/t-thurgadina.md#t05225). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05513

**Grand Historian Thoridain** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Grand_Historian_Thoridain.lua)

NPC candidates 115135

**Inputs** · hail

Source text matches [T05226](../../zones/thurgadina/t-thurgadina.md#t05226). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05514

**Grimthor Brewbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Grimthor_Brewbeard.lua)

NPC candidates 115049

**Inputs** · cutlass fish oil / liquid velium

Source text matches [T05227](../../zones/thurgadina/t-thurgadina.md#t05227). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05515

**Guard Baldvin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Baldvin.lua)

NPC candidates 115132

**Inputs** · hail

Source text matches [T05228](../../zones/thurgadina/t-thurgadina.md#t05228). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05516

**Guard Bjorn** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Bjorn.lua)

NPC candidates 115112

Source text matches [T05229](../../zones/thurgadina/t-thurgadina.md#t05229). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05517

**Guard Clorn** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Clorn.lua)

NPC candidates 115211

Source text matches [T05230](../../zones/thurgadina/t-thurgadina.md#t05230). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05518

**Guard Dagur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Dagur.lua)

NPC candidates 115133

**Inputs** · hail

Source text matches [T05231](../../zones/thurgadina/t-thurgadina.md#t05231). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05519

**Guard Dobbs** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Dobbs.lua)

NPC candidates 115206

Source text matches [T05232](../../zones/thurgadina/t-thurgadina.md#t05232). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05520

**Guard Enre** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Enre.lua)

NPC candidates 115207

Source text matches [T05233](../../zones/thurgadina/t-thurgadina.md#t05233). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05521

**Guard Eyvindur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Eyvindur.lua)

NPC candidates 115131

**Inputs** · hail

Source text matches [T05234](../../zones/thurgadina/t-thurgadina.md#t05234). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05522

**Guard Gord** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Gord.lua)

NPC candidates 115209

Source text matches [T05235](../../zones/thurgadina/t-thurgadina.md#t05235). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05523

**Guard Kristrun** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Kristrun.lua)

NPC candidates 115130

**Inputs** · hail

Source text matches [T05236](../../zones/thurgadina/t-thurgadina.md#t05236). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05524

**Guard Leif** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Leif.lua)

NPC candidates 115198

Source text matches [T05237](../../zones/thurgadina/t-thurgadina.md#t05237). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05525

**Guard Mason** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Mason.lua)

NPC candidates 115208

Source text matches [T05238](../../zones/thurgadina/t-thurgadina.md#t05238). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05526

**Guard Pert** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Guard_Pert.lua)

NPC candidates 115109

Source text matches [T05239](../../zones/thurgadina/t-thurgadina.md#t05239). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05527

**Hakon Brightsteel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Hakon_Brightsteel.lua)

NPC candidates 115134

**Inputs** · hail / stonetooth

Source text matches [T05240](../../zones/thurgadina/t-thurgadina.md#t05240). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05573

**horasug** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/encounters/horasug.lua)

NPC candidates 115013

Source text matches [T05286](../../zones/thurgadina/t-thurgadina.md#t05286). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05528

**Hunter Tarvin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Hunter_Tarvin.lua)

NPC candidates 115092

**Inputs** · hail / thing / hunter

Source text matches [T05241](../../zones/thurgadina/t-thurgadina.md#t05241). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05529

**Initiate Corrith** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Initiate_Corrith.lua)

NPC candidates 115205

Source text matches [T05242](../../zones/thurgadina/t-thurgadina.md#t05242). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05530

**Initiate Kroskain** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Initiate_Kroskain.lua)

NPC candidates 115203

Source text matches [T05243](../../zones/thurgadina/t-thurgadina.md#t05243). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05531

**Jorumin** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Jorumin.lua)

NPC candidates 115188

Source text matches [T05244](../../zones/thurgadina/t-thurgadina.md#t05244). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05532

**Karey** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Karey.lua)

NPC candidates 115017

**Inputs** · hail

Source text matches [T05245](../../zones/thurgadina/t-thurgadina.md#t05245). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05533

**Kyla Frostbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Kyla_Frostbeard.lua)

NPC candidates 115149

Source text matches [T05246](../../zones/thurgadina/t-thurgadina.md#t05246). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05534

**Leifur** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Leifur.lua)

NPC candidates 115090

**Inputs** · hail / component / helm / breastplate / armplate / bracers / gauntlets / greaves / boots

Source text matches [T05247](../../zones/thurgadina/t-thurgadina.md#t05247). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05535

**Lieutenant Grimur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Lieutenant_Grimur.lua)

NPC candidates 115126

**Inputs** · hail / yap / dispute

Source text matches [T05248](../../zones/thurgadina/t-thurgadina.md#t05248). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05536

**Lieutenant Ulfur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Lieutenant_Ulfur.lua)

NPC candidates 115103

**Inputs** · hail / regiment / yes / no

Source text matches [T05249](../../zones/thurgadina/t-thurgadina.md#t05249). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05537

**Lorekeeper Brita** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Lorekeeper_Brita.lua)

NPC candidates 115152

**Inputs** · hail / enchanter / cap / robe / sleeve / wristband / legging / boot / glove

Source text matches [T05250](../../zones/thurgadina/t-thurgadina.md#t05250). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05538

**Lorekeeper Derrin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Lorekeeper_Derrin.lua)

NPC candidates 115154

**Inputs** · hail

Source text matches [T05251](../../zones/thurgadina/t-thurgadina.md#t05251). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05539

**Lorekeeper Einar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Lorekeeper_Einar.lua)

NPC candidates 115118

**Inputs** · hail / monk / cap / tunic / sleeve / legging / glove / bracer / boot

Source text matches [T05252](../../zones/thurgadina/t-thurgadina.md#t05252). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05540

**Lorekeeper Gundlt** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Lorekeeper_Gundlt.lua)

NPC candidates 115186

**Inputs** · hail / royal / crown

Source text matches [T05253](../../zones/thurgadina/t-thurgadina.md#t05253). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05541

**Lorekeeper Zorik** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Lorekeeper_Zorik.lua)

NPC candidates 115153

Source text matches [T05254](../../zones/thurgadina/t-thurgadina.md#t05254). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05542

**Loremaster Borannin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Loremaster_Borannin.lua)

NPC candidates 115016

**Inputs** · hail / for the crown / task / chore / brewing / accept this mission / advance my reputation

Source text matches [T05255](../../zones/thurgadina/t-thurgadina.md#t05255). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05543

**Loremaster Dorinan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Loremaster_Dorinan.lua)

NPC candidates 115015

**Inputs** · hail / cleric / aid / helm / breastplate / armplate / bracer / boot / gauntlet / greave

Source text matches [T05256](../../zones/thurgadina/t-thurgadina.md#t05256). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05544

**Loremaster Einar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Loremaster_Einar.lua)

Source text matches [T05257](../../zones/thurgadina/t-thurgadina.md#t05257). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05485

**Loremaster Sarl** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/%23%23Loremaster_Sarl.lua)

NPC candidates 115082

Source text matches [T05199](../../zones/thurgadina/t-thurgadina.md#t05199). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05486

**Loremaster Sarl** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/%23Loremaster_Sarl.lua)

NPC candidates 115082

**Inputs** · hail / name.\* slain / dragon / black

Source text matches [T05200](../../zones/thurgadina/t-thurgadina.md#t05200). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05545

**Mandla Klolp** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Mandla_Klolp.lua)

NPC candidates 115064

**Inputs** · hail / him \| husband

Source text matches [T05258](../../zones/thurgadina/t-thurgadina.md#t05258). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05546

**Mauren Frostbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Mauren_Frostbeard.lua)

NPC candidates 115216

Source text matches [T05259](../../zones/thurgadina/t-thurgadina.md#t05259). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05547

**Meg Tucter** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Meg_Tucter.lua)

NPC candidates 115161

**Inputs** · hail / pure enchanted velium / etching tool

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Meg_Tucter.lua#L3) Wakenin, Lands, communicate, reportedly, collected, somewhere, actually · directions |
| event\_say · 4 | e.message:findi("pure enchanted velium") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Meg_Tucter.lua#L5) Wow, Pure, Coldain, Tis, enchanted, expensive, materials, requires, combing · variable |
| event\_say · 6 | e.message:findi("etching tool") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Meg_Tucter.lua#L7) Talem, Brell, surprised, faceting, interest, recently, really · request, question • SummonCursorItem Etching Tools #8893 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05548

**Mordin Frostcleaver** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Mordin_Frostcleaver.lua)

NPC candidates 115159

**Inputs** · hail / tasks / tundrabear sandwich / snow bunny stew / ulthork meat pie / snow griffin souffle

Source text matches [T05261](../../zones/thurgadina/t-thurgadina.md#t05261). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05549

**Nimren Stonecutter** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Nimren_Stonecutter.lua)

NPC candidates 115170

**Inputs** · hail

Source text matches [T05262](../../zones/thurgadina/t-thurgadina.md#t05262). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05550

**Normon Stonetooth** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Normon_Stonetooth.lua)

NPC candidates 115050

**Inputs** · hail / who are you / mine / secret / favor / stone

Source text matches [T05263](../../zones/thurgadina/t-thurgadina.md#t05263). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05551

**Pearce Icefang** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Pearce_Icefang.lua)

NPC candidates 115063

**Inputs** · hail / beastlord / armor / cap / tunic / sleeves / bracers / gloves / leggings / boots

Source text matches [T05264](../../zones/thurgadina/t-thurgadina.md#t05264). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05552

**Perkins Doughbeard** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Perkins_Doughbeard.lua)

NPC candidates 115158

**Inputs** · hail

Source text matches [T05265](../../zones/thurgadina/t-thurgadina.md#t05265). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05553

**Petcas Coldbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Petcas_Coldbeard.lua)

NPC candidates 115141

**Inputs** · hail / souvenir

Source text matches [T05266](../../zones/thurgadina/t-thurgadina.md#t05266). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05554

**Pythic Urson** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Pythic_Urson.lua)

NPC candidates 115119

**Inputs** · hail / ale / mining / crud / boots / warriors

Source text matches [T05267](../../zones/thurgadina/t-thurgadina.md#t05267). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05555

**Rexx Frostweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Rexx_Frostweaver.lua)

NPC candidates 115167

**Inputs** · hail / prayer shawl / worthy

Source text matches [T05268](../../zones/thurgadina/t-thurgadina.md#t05268). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05574

**ronodun** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/encounters/ronodun.lua)

NPC candidates 115019

Source text matches [T05287](../../zones/thurgadina/t-thurgadina.md#t05287). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05556

**Rumagur** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Rumagur.lua)

NPC candidates 115187

Source text matches [T05269](../../zones/thurgadina/t-thurgadina.md#t05269). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05576

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/script_init.lua)

Source text matches [T05289](../../zones/thurgadina/t-thurgadina.md#t05289). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05557

**Talem Tucter** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Talem_Tucter.lua)

NPC candidates 115162

**Inputs** · hail / casing

Source text matches [T05270](../../zones/thurgadina/t-thurgadina.md#t05270). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05558

**Tavir** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Tavir.lua)

NPC candidates 115165

**Inputs** · hail

Source text matches [T05271](../../zones/thurgadina/t-thurgadina.md#t05271). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05559

**Templar Franchus** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Templar_Franchus.lua)

NPC candidates 115204

Source text matches [T05272](../../zones/thurgadina/t-thurgadina.md#t05272). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05560

**Templar Tingar** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Templar_Tingar.lua)

NPC candidates 115200

Source text matches [T05273](../../zones/thurgadina/t-thurgadina.md#t05273). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05561

**Terman Underbelly** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Terman_Underbelly.lua)

NPC candidates 115147

**Inputs** · hail / shaman / armor / coif / tunic / sleeve / bracer / gauntlet / legging / boot

Source text matches [T05274](../../zones/thurgadina/t-thurgadina.md#t05274). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05562

**Thermin Wandereye** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Thermin_Wandereye.lua)

NPC candidates 115069

**Inputs** · hail / they / quest

Source text matches [T05275](../../zones/thurgadina/t-thurgadina.md#t05275). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05575

**thoridain** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/encounters/thoridain.lua)

NPC candidates 115135, 115191, 115197, 115194, 115021

Source text matches [T05288](../../zones/thurgadina/t-thurgadina.md#t05288). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05563

**Timer** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Timer.lua)

NPC candidates 115004

Source text matches [T05276](../../zones/thurgadina/t-thurgadina.md#t05276). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05564

**Tobart Dirkins** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Tobart_Dirkins.lua)

NPC candidates 115164

**Inputs** · hail

Source text matches [T05277](../../zones/thurgadina/t-thurgadina.md#t05277). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05565

**Trademaster Kroven** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Trademaster_Kroven.lua)

NPC candidates 115073

**Inputs** · burin

Source text matches [T05278](../../zones/thurgadina/t-thurgadina.md#t05278). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05566

**Travit Conwil** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Travit_Conwil.lua)

NPC candidates 115093

**Inputs** · hail / unfortunate

Source text matches [T05279](../../zones/thurgadina/t-thurgadina.md#t05279). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05567

**Trita Coldheart** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Trita_Coldheart.lua)

NPC candidates 115075

Source text matches [T05280](../../zones/thurgadina/t-thurgadina.md#t05280). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05568

**Ungdin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Ungdin.lua)

NPC candidates 115008

**Inputs** · hail

Source text matches [T05281](../../zones/thurgadina/t-thurgadina.md#t05281). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05569

**Valdicar Shadowfrost** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Valdicar_Shadowfrost.lua)

NPC candidates 115077

**Inputs** · hail / guts / contract

Source text matches [T05282](../../zones/thurgadina/t-thurgadina.md#t05282). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05570

**Yates the Butler** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/Yates_the_Butler.lua)

NPC candidates 115079

**Inputs** · hail

Source text matches [T05283](../../zones/thurgadina/t-thurgadina.md#t05283). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05571

**You** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadina/You.lua)

NPC candidates 115230

**Inputs** · hail / oh brell, thank you for protecting me and seeing me through my trials. forgive me for the things I think and say and do that displease you. Please reveal to me your will and bless me with the patience and obedience to do that which you desire. amen

Source text matches [T05284](../../zones/thurgadina/t-thurgadina.md#t05284). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

