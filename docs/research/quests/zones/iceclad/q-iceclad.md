# Iceclad Ocean · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a lost pirate](#q01955) · [Adinel Jailbar](#q01922) · [Ami](#q01923) · [an agitated snowfang](#q01956) · [Avatar of Below](#q01924) · [Balix Misteyes](#q01925) · [Bilf](#q01926) · [Captain Nalot](#q01927) · [Corudoth](#q01928) · [enraged walrus](#q01959) · [Ergrez Shortpaw](#q01929) · [Errgriz](#q01930) · [Garou](#q01931) · [General Bragmur](#q01919) · [General Bragmur](#q01932) · [Graktar Bluehammer](#q01933) · [Grizlin Bloodfang](#q01934) · [Joshel the Large](#q01935) · [Keref Spiritspear](#q01936) · [Lodizal](#q01937) · [Madan Eflik](#q01938) · [Masurt Dok](#q01939) · [Nelet Durzit](#q01940) · [Nilham the Chef](#q01941) · [Novyak the Lookout](#q01942) · [pirate runners skiff](#q01960) · [player](#q01961) · [rabid snow cougar](#q01962) · [Ratop](#q01943) · [Relit](#q01944) · [Rendap](#q01945) · [Ritap](#q01946) · [script init](#q01963) · [shawleight](#q01957) · [Snowfang fisher](#q01920) · [Snowfang fisher](#q01947) · [Snowfang icehunter](#q01921) · [Snowfang spearguard](#q01948) · [Sojan the Sleepless](#q01949) · [Soulbinder Cubnitskin](#q01950) · [stormfeather](#q01958) · [Traboh](#q01951) · [Translocator Remina](#q01952) · [Tsilos the Swabby](#q01953) · [Xorbinasticalus Zimralicus](#q01954)

## Q01955

**a lost pirate** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/a_lost_pirate.lua)

NPC candidates 110057

**Inputs** · hail / not lost / map / gone / second part / third part / find the part / chapter p

Source text matches [T01798](../../zones/iceclad/t-iceclad.md#t01798). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01922

**Adinel Jailbar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Adinel_Jailbar.lua)

NPC candidates 110074

**Inputs** · hail / yes / stuff \| where

Source text matches [T01766](../../zones/iceclad/t-iceclad.md#t01766). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01923

**Ami** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ami.lua)

NPC candidates 110062

**Inputs** · hail / scurvy dog / bosun / grammar manual / chapter

Source text matches [T01767](../../zones/iceclad/t-iceclad.md#t01767). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01956

**an agitated snowfang** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/an_agitated_snowfang.lua)

NPC candidates 110015

**Inputs** · hail / magic thing

Source text matches [T01799](../../zones/iceclad/t-iceclad.md#t01799). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01924

**Avatar of Below** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Avatar_of_Below.lua)

NPC candidates 110026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Runed Coldain Prayer Shawl #1199 + Approved Issue Kit #8898 or Runed Coldain Prayer Shawl #8895 + Approved Issue Kit #8898 | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Avatar_of_Below.lua#L5) Avatar, Shawl, Brell, dissipated, shimmering, blessing, emanate, infused · variable • QuestReward Blessed Coldain Prayer Shawl #1200 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 4>7 | Runed Coldain Prayer Shawl #1199 + Approved Issue Kit #8898 or Runed Coldain Prayer Shawl #8895 + Approved Issue Kit #8898 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110019) | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Avatar_of_Below.lua#L8) Dain, immediately, events • depop 110019 |
| event\_trade · 4>7>10 | Runed Coldain Prayer Shawl #1199 + Approved Issue Kit #8898 or Runed Coldain Prayer Shawl #8895 + Approved Issue Kit #8898 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110019) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110069) | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Avatar_of_Below.lua#L11) Yar, Coldain, crazy |
| event\_trade · 14 | otherwise | [L15 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Avatar_of_Below.lua#L15) Avatar, Below, Runed, Coldain, Prayer, Shawl, Approved, Issue, Kit, require, tells |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01925

**Balix Misteyes** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Balix_Misteyes.lua)

NPC candidates 110043

**Inputs** · hail / shaman / listening / dangerous creatures / hunt

Source text matches [T01769](../../zones/iceclad/t-iceclad.md#t01769). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01926

**Bilf** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Bilf.lua)

NPC candidates 110056

**Inputs** · hail

Source text matches [T01770](../../zones/iceclad/t-iceclad.md#t01770). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01927

**Captain Nalot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Captain_Nalot.lua)

NPC candidates 110069

**Inputs** · hail / bad fish / boat / mean / funny / map / member of your crew

Source text matches [T01771](../../zones/iceclad/t-iceclad.md#t01771). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01928

**Corudoth** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Corudoth.lua)

NPC candidates 110037

**Inputs** · hail / owes helssen / great foes / abrams / key / halldor

Source text matches [T01772](../../zones/iceclad/t-iceclad.md#t01772). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01959

**enraged walrus** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/enraged_walrus.lua)

NPC candidates 110014

Source text matches [T01802](../../zones/iceclad/t-iceclad.md#t01802). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01929

**Ergrez Shortpaw** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua)

NPC candidates 110010

**Inputs** · skinning / important / armor / favor / low quality cougarskin / medium quality cougarskin / high quality cougarskin / low quality dire wolf fur / medium quality dire wolf fur

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "skin", 120000 |
| event\_timer · - | — | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L6) cleaning, skinning, works, furs |
| event\_say · 10 | e.message:findi("skinning") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L11) important, hunters, animal, things, catch |
| event\_say · 12 | e.message:findi("important") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L13) Life, important, knowledge, anymore, clothes, covers |
| event\_say · 14 | e.message:findi("armor") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L15) islands, wanting, animal, armors, armor |
| event\_say · 16 | e.message:findi("favor") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L17) Snowfangs, materials, stronger, wanting, cougar, lately · request |
| event\_say · 18 | e.message:findi("low quality cougarskin") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L19) Keeps, healthy, gnolls, walrus, meat, skin · request |
| event\_say · 20 | e.message:findi("medium quality cougarskin") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L21) Grrrrr, cutting, shells |
| event\_say · 22 | e.message:findi("high quality cougarskin") | [L23 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L23) Smells, mammoth, growls, loudly, making, things · request |
| event\_say · 24 | e.message:findi("low quality dire wolf fur") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L25) Bad, Bindings, furless, sewing, skull, small, bark · request |
| event\_say · 26 | e.message:findi("medium quality dire wolf fur") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L27) skinning, though, cloak, rocks, rock |
| event\_trade · 34 | Medium Quality Cougarskin #30064 + Cutting Shells #30065 + Cutting Shells #30065 | [L35 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L35) skinning, awhile, sewing, works • QuestReward Cougarskin Boots #30020 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 37 | High Quality Cougarskin #30030 + Mammoth Meat #13407 + Mammoth Meat #13407 | [L38 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L38) skinning, awhile, sewing, works • QuestReward Cougarskin Mask #30027 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Low Quality Cougarskin #30031 + Walrus Meat #30097 + Walrus Meat #30097 | [L41 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L41) skinning, awhile, sewing, works • QuestReward Cougarskin Sleeves #30028 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Medium Quality Dire Wolf Fur #30025 + Skinning Rock #30062 + Skinning Rock #30062 | [L44 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L44) skinning, awhile, sewing, works • QuestReward Dire Wolf-Hide Cloak #25019 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 46 | Low Quality Dire Wolf Fur #30024 + Bark Bindings #30063 + Bark Bindings #30063 | [L47 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ergrez_Shortpaw.lua#L47) skinning, awhile, sewing, works • QuestReward Direwolf Fur Hood #30029 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01930

**Errgriz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Errgriz.lua)

NPC candidates 110084

**Inputs** · hail / learning / furs / things do you make

Source text matches [T01774](../../zones/iceclad/t-iceclad.md#t01774). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01931

**Garou** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Garou.lua)

NPC candidates 110002

Source text matches [T01775](../../zones/iceclad/t-iceclad.md#t01775). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01919

**General Bragmur** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/%23General_Bragmur.lua)

NPC candidates 110033

Source text matches [T01763](../../zones/iceclad/t-iceclad.md#t01763). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01932

**General Bragmur** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/General_Bragmur.lua)

NPC candidates 110033

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/General_Bragmur.lua#L3) kindly, leave, voice, busy, down · standing |
| event\_trade · 10 | Approved Issue Kit #8898 | [L12 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/General_Bragmur.lua#L12) Finally, Dain, proceeding, arrival, begins, gotten, orders • QuestReward Approved Issue Kit #8898 · XP 0 · coin 0c 0s 0g 0p • spawn2 #General\_Bragmur · 110017, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01933

**Graktar Bluehammer** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Graktar_Bluehammer.lua)

NPC candidates 110078

Source text matches [T01777](../../zones/iceclad/t-iceclad.md#t01777). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01934

**Grizlin Bloodfang** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Grizlin_Bloodfang.lua)

NPC candidates 110008

**Inputs** · hail / harpoon / strong staff / bone / strong rope

Source text matches [T01778](../../zones/iceclad/t-iceclad.md#t01778). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01935

**Joshel the Large** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Joshel_the_Large.lua)

NPC candidates 110038

**Inputs** · hail

Source text matches [T01779](../../zones/iceclad/t-iceclad.md#t01779). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01936

**Keref Spiritspear** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Keref_Spiritspear.lua)

NPC candidates 110050

**Inputs** · hail / vengeful winter / new home / groumshak

Source text matches [T01780](../../zones/iceclad/t-iceclad.md#t01780). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01937

**Lodizal** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Lodizal.lua)

NPC candidates 110003

Source text matches [T01781](../../zones/iceclad/t-iceclad.md#t01781). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01938

**Madan Eflik** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Madan_Eflik.lua)

NPC candidates 110040

Source text matches [T01782](../../zones/iceclad/t-iceclad.md#t01782). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01939

**Masurt Dok** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Masurt_Dok.lua)

NPC candidates 110058

**Inputs** · hail / triple strength / ingredient

Source text matches [T01783](../../zones/iceclad/t-iceclad.md#t01783). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01940

**Nelet Durzit** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Nelet_Durzit.lua)

NPC candidates 110059

**Inputs** · hail / cold

Source text matches [T01784](../../zones/iceclad/t-iceclad.md#t01784). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01941

**Nilham the Chef** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Nilham_the_Chef.lua)

NPC candidates 110065

**Inputs** · hail / cat / crate / stay / piratism / bad thing / learn more words

Source text matches [T01785](../../zones/iceclad/t-iceclad.md#t01785). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01942

**Novyak the Lookout** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Novyak_the_Lookout.lua)

NPC candidates 110070

**Inputs** · hail / staring / Lookout

Source text matches [T01786](../../zones/iceclad/t-iceclad.md#t01786). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01960

**pirate runners skiff** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/pirate_runners_skiff.lua)

NPC candidates 843

Source text matches [T01803](../../zones/iceclad/t-iceclad.md#t01803). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01961

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/player.lua)

Source text matches [T01804](../../zones/iceclad/t-iceclad.md#t01804). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01962

**rabid snow cougar** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/rabid_snow_cougar.lua)

NPC candidates 110012

Source text matches [T01805](../../zones/iceclad/t-iceclad.md#t01805). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01943

**Ratop** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ratop.lua)

NPC candidates 110052

**Inputs** · hail

Source text matches [T01787](../../zones/iceclad/t-iceclad.md#t01787). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01944

**Relit** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Relit.lua)

NPC candidates 110063

**Inputs** · hail

Source text matches [T01788](../../zones/iceclad/t-iceclad.md#t01788). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01945

**Rendap** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Rendap.lua)

NPC candidates 110060

**Inputs** · hail / sight / coast

Source text matches [T01789](../../zones/iceclad/t-iceclad.md#t01789). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01946

**Ritap** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Ritap.lua)

NPC candidates 110053

**Inputs** · hail / tinkered rope

Source text matches [T01790](../../zones/iceclad/t-iceclad.md#t01790). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01963

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/script_init.lua)

Source text matches [T01806](../../zones/iceclad/t-iceclad.md#t01806). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01957

**shawleight** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/encounters/shawleight.lua)

NPC candidates 110017, 110019, 110026, 110069

**Inputs** · runed coldain prayer shawl

Source text matches [T01800](../../zones/iceclad/t-iceclad.md#t01800). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01920

**Snowfang fisher** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/%23Snowfang_fisher.lua)

NPC candidates 110013

**Inputs** · hail / curse / bad magic / offering

Source text matches [T01764](../../zones/iceclad/t-iceclad.md#t01764). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01947

**Snowfang fisher** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Snowfang_fisher.lua)

NPC candidates 110047

**Inputs** · hail

Source text matches [T01791](../../zones/iceclad/t-iceclad.md#t01791). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01921

**Snowfang icehunter** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/%23Snowfang_icehunter.lua)

NPC candidates 110007

Source text matches [T01765](../../zones/iceclad/t-iceclad.md#t01765). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01948

**Snowfang spearguard** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Snowfang_spearguard.lua)

NPC candidates 110046

**Inputs** · hail

Source text matches [T01792](../../zones/iceclad/t-iceclad.md#t01792). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01949

**Sojan the Sleepless** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Sojan_the_Sleepless.lua)

NPC candidates 110066

**Inputs** · hail / conversation

Source text matches [T01793](../../zones/iceclad/t-iceclad.md#t01793). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01950

**Soulbinder Cubnitskin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Soulbinder_Cubnitskin.lua)

NPC candidates 110072

**Inputs** · Hail / bind my soul

Source text matches [T01794](../../zones/iceclad/t-iceclad.md#t01794). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01958

**stormfeather** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/encounters/stormfeather.lua)

NPC candidates 110214, 110005

Source text matches [T01801](../../zones/iceclad/t-iceclad.md#t01801). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01951

**Traboh** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Traboh.lua)

NPC candidates 110064

**Inputs** · hail

Source text matches [T01795](../../zones/iceclad/t-iceclad.md#t01795). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01952

**Translocator Remina** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Translocator_Remina.lua)

NPC candidates 1501023

**Inputs** · hail / North Ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Translocator_Remina.lua#L3) \[North Ro\] · North, malfunctioning, gnomes, boats, seems · directions |
| event\_say · 4 | e.message:findi("North Ro") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Translocator_Remina.lua#L5) Teleporting, North, travels, safe · directions • MovePC 34, -920, 790, 1, 396 |

## Q01953

**Tsilos the Swabby** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Tsilos_the_Swabby.lua)

NPC candidates 110068

**Inputs** · hail / yelling

Source text matches [T01796](../../zones/iceclad/t-iceclad.md#t01796). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01954

**Xorbinasticalus Zimralicus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad/Xorbinasticalus_Zimralicus.lua)

NPC candidates 110039

**Inputs** · hail / magic.\* advisor / original member / scroll

Source text matches [T01797](../../zones/iceclad/t-iceclad.md#t01797). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

