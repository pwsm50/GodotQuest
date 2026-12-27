# The Overthere · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a cliff golem](#q02982) · [a glowing cliff golem](#q02983) · [a skeleton worker](#q02934) · [Alchemist Granika](#q02937) · [an undead foreman](#q02984) · [an undead marine](#q02933) · [an undead marine](#q02985) · [Astral Projection](#q02938) · [Bloated Belly](#q02939) · [Brinaa Darkpact](#q02940) · [Bukuku Wolffeetz](#q02941) · [Captain Rottgrime](#q02942) · [Dom K-Perl](#q02943) · [Dragoon Barber W-Selo](#q02944) · [Dragoon T-Vex](#q02945) · [Dragoon TVem](#q02946) · [Dragoon V-Lask](#q02947) · [Dragoon V-Resh](#q02948) · [DragoonDay](#q02935) · [DragoonNight](#q02936) · [Drixiv Arcut](#q02949) · [Dyth X-Teria](#q02950) · [Finlay Kitoran](#q02951) · [Galdon Vok Nir](#q02952) · [General V-Deers](#q02953) · [Gogu the Smasher](#q02954) · [High Priest I-Xar](#q02931) · [Impaler Tzilug](#q02955) · [Kelsi Q-Grinol](#q02956) · [Kurron Ni](#q02932) · [Kurron Ni](#q02957) · [Lissa T-Born](#q02958) · [Modani Qu-Loni](#q02959) · [Nekexin Virulence](#q02960) · [Siladdarae N-Riese](#q02961) · [Slicia J-Singe](#q02962) · [Soulbinder Kardin](#q02963) · [Tektite](#q02964) · [Tin Banker Assistant](#q02965) · [Tin Banker I](#q02966) · [Tin Merchant I](#q02967) · [Tin Merchant II](#q02968) · [Tin Merchant III](#q02969) · [Tin Merchant IV](#q02970) · [Tin Merchant IX](#q02971) · [Tin Merchant V](#q02972) · [Tin Merchant VI](#q02973) · [Tin Merchant VII](#q02974) · [Tin Merchant VIII](#q02975) · [Tin Merchant X](#q02976) · [Tin Merchant XI](#q02977) · [Utandar Rizndown](#q02978) · [Vaean the Night](#q02979) · [Vizra L-Nizlon](#q02980) · [Xlixinar Arcut](#q02981)

## Q02982

**a cliff golem** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/a_cliff_golem.lua)

NPC candidates 93077

Source text matches [T02747](../../zones/overthere/t-overthere.md#t02747). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02983

**a glowing cliff golem** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/a_glowing_cliff_golem.lua)

NPC candidates 93002

Source text matches [T02748](../../zones/overthere/t-overthere.md#t02748). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02934

**a skeleton worker** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/93182.lua)

NPC candidates 93182

Source text matches [T02700](../../zones/overthere/t-overthere.md#t02700). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02937

**Alchemist Granika** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Alchemist_Granika.lua)

NPC candidates 93075

**Inputs** · hail

Source text matches [T02703](../../zones/overthere/t-overthere.md#t02703). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02984

**an undead foreman** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/an_undead_foreman.lua)

NPC candidates 93082

**Inputs** · hail / new worker

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/an_undead_foreman.lua#L3) \[new worker\] · Huh, Speak, emanating, sockets, vacant, worker, faint · question |
| event\_say · 4>5 | e.message:findi("new worker") → player:GetFaction(NPC) \<= 4 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/an_undead_foreman.lua#L6) Hmmph, sledgehammer, favorite, payment, sockets, flesh |
| event\_say · 4>7 | e.message:findi("new worker") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/an_undead_foreman.lua#L8) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_trade · 16 | player:GetFaction(NPC) \<= 4 and Jade #10023 | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/an_undead_foreman.lua#L17) sledgehammer, foreman, hollow, places, socket • [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/an_undead_foreman.lua#L18) Scaled, Trident, assigned, decks, lower • QuestReward Worker Sledgemallet #12863 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 22 | returned | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/an_undead_foreman.lua#L23) entrust, item |

## Q02933

**an undead marine** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/%23an_undead_marine.lua)

NPC candidates 93126

Source text matches [T02699](../../zones/overthere/t-overthere.md#t02699). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02985

**an undead marine** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/an_undead_marine.lua)

NPC candidates 93126

Source text matches [T02750](../../zones/overthere/t-overthere.md#t02750). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02938

**Astral Projection** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Astral_Projection.lua)

NPC candidates 93154

**Inputs** · hail / yes / i am the one

Source text matches [T02704](../../zones/overthere/t-overthere.md#t02704). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02939

**Bloated Belly** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Bloated_Belly.lua)

NPC candidates 839

Source text matches [T02705](../../zones/overthere/t-overthere.md#t02705). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02940

**Brinaa Darkpact** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Brinaa_Darkpact.lua)

NPC candidates 93114

**Inputs** · Hail / help in the search

Source text matches [T02706](../../zones/overthere/t-overthere.md#t02706). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02941

**Bukuku Wolffeetz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Bukuku_Wolffeetz.lua)

NPC candidates 93111

**Inputs** · Hail / smarty writin

Source text matches [T02707](../../zones/overthere/t-overthere.md#t02707). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02942

**Captain Rottgrime** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Captain_Rottgrime.lua)

NPC candidates 93085

**Inputs** · hail / shall not allow those sarnak to overtake the danak shipyards

Source text matches [T02708](../../zones/overthere/t-overthere.md#t02708). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02943

**Dom K-Perl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dom_K-Perl.lua)

NPC candidates 93148

**Inputs** · hail / rare finds / purchase / scribed tome pages / spectacle / binder

Source text matches [T02709](../../zones/overthere/t-overthere.md#t02709). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02944

**Dragoon Barber W-Selo** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dragoon_Barber_W-Selo.lua)

NPC candidates 93124

Source text matches [T02710](../../zones/overthere/t-overthere.md#t02710). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02945

**Dragoon T-Vex** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dragoon_T-Vex.lua)

NPC candidates 93084

Source text matches [T02711](../../zones/overthere/t-overthere.md#t02711). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02946

**Dragoon TVem** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dragoon_TVem.lua)

NPC candidates 93024

Source text matches [T02712](../../zones/overthere/t-overthere.md#t02712). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02947

**Dragoon V-Lask** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dragoon_V-Lask.lua)

NPC candidates 93125

Source text matches [T02713](../../zones/overthere/t-overthere.md#t02713). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02948

**Dragoon V-Resh** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dragoon_V-Resh.lua)

NPC candidates 93086

Source text matches [T02714](../../zones/overthere/t-overthere.md#t02714). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02935

**DragoonDay** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/93304.lua)

NPC candidates 93304

Source text matches [T02701](../../zones/overthere/t-overthere.md#t02701). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02936

**DragoonNight** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/93305.lua)

NPC candidates 93305

Source text matches [T02702](../../zones/overthere/t-overthere.md#t02702). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02949

**Drixiv Arcut** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Drixiv_Arcut.lua)

NPC candidates 93091

**Inputs** · hail / curse / redemption / armor / virtue / boots / bracer / guantlets / greaves

Source text matches [T02715](../../zones/overthere/t-overthere.md#t02715). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02950

**Dyth X-Teria** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua)

NPC candidates 93116

**Inputs** · Hail / new spells / brain bite / gather a few souls / interlopers / take the bottles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L6) Neriak, wizardry, appears, clearly, emblem, master • [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L7) \[new spells\] · Speak, Neriak, Kunark, adventuring, information, dispatched, knowledge, research |
| event\_say · 8 | e.message:findi("new spells") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L9) \[Brain Bite\] · Within, Neriak, Brain, Bite, civilizations, discovered, knowledge, extinct, ordered · directions |
| event\_say · 10 | e.message:findi("brain bite") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L11) \[gather a few souls\] · Brain, Bite, gather, souls, spell, copy, glad · request |
| event\_say · 12 | e.message:findi("gather a few souls") | [L13 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L13) bottles, reveals, ornate, three • [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L14) \[interlopers / take the bottles\] · While, Brain, Bite, Unfortunately, encountered, interlopers, dispatch, finished, garrison · question |
| event\_say · 15 | e.message:findi("interlopers") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L16) Hampton, Mardon, Ryla, fortress, garrison, infested, informed, ancient |
| event\_say · 17 | e.message:findi("take the bottles") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L18) bottles, peridot, prepare, require, finish · request |
| event\_trade · - | — | [L24 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L24) knowledge, wizard, souls, three |
| event\_trade · 26 | Onyx #10027 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L27) Identify, Ryla's, prison, comes • QuestReward an Ornate Bottle #12964 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Peridot #10028 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L30) Hampton, bottle, called • QuestReward an Ornate Bottle #12962 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Star Rose Quartz #10021 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L33) Mardon, identify, bottle • QuestReward an Ornate Bottle #12963 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 35 | bottle of swirling smoke #12965 + bottle of swirling smoke #12966 + bottle of swirling smoke #12967 | [L36 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Dyth_X-Teria.lua#L36) hopefully, bottle's, swirling, thousand, tortured · gratitude • Faction Venril Sathir #318 30 • QuestReward Scroll of Brain Bite #12968 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02951

**Finlay Kitoran** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Finlay_Kitoran.lua)

NPC candidates 93119

Source text matches [T02717](../../zones/overthere/t-overthere.md#t02717). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02952

**Galdon Vok Nir** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Galdon_Vok_Nir.lua)

NPC candidates 93147

**Inputs** · Hail / di nozok / open.\* canopic / sealed / key

Source text matches [T02718](../../zones/overthere/t-overthere.md#t02718). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02953

**General V-Deers** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/General_V-Deers.lua)

NPC candidates 93087

Source text matches [T02719](../../zones/overthere/t-overthere.md#t02719). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02954

**Gogu the Smasher** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Gogu_the_Smasher.lua)

NPC candidates 93155

**Inputs** · what realm of heroes / who cazic / who kizrak the tyrant

Source text matches [T02720](../../zones/overthere/t-overthere.md#t02720). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02931

**High Priest I-Xar** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/%23High_Priest_I-Xar.lua)

Source text matches [T02697](../../zones/overthere/t-overthere.md#t02697). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02955

**Impaler Tzilug** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Impaler_Tzilug.lua)

NPC candidates 93149

Source text matches [T02721](../../zones/overthere/t-overthere.md#t02721). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02956

**Kelsi Q-Grinol** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Kelsi_Q-Grinol.lua)

NPC candidates 93118

Source text matches [T02722](../../zones/overthere/t-overthere.md#t02722). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02932

**Kurron Ni** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/%23Kurron_Ni.lua)

NPC candidates 93083

Source text matches [T02698](../../zones/overthere/t-overthere.md#t02698). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02957

**Kurron Ni** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Kurron_Ni.lua)

NPC candidates 93083

**Inputs** · Hail / seek / i am worthy / agreed / mission

Source text matches [T02723](../../zones/overthere/t-overthere.md#t02723). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02958

**Lissa T-Born** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Lissa_T-Born.lua)

NPC candidates 93123

Source text matches [T02724](../../zones/overthere/t-overthere.md#t02724). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02959

**Modani Qu-Loni** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Modani_Qu-Loni.lua)

NPC candidates 93001

**Inputs** · hail / ready / chalice of kings / xolion rod / snow blossoms / innoruuks word / sack

Source text matches [T02725](../../zones/overthere/t-overthere.md#t02725). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02960

**Nekexin Virulence** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Nekexin_Virulence.lua)

NPC candidates 93043

**Inputs** · corruption

Source text matches [T02726](../../zones/overthere/t-overthere.md#t02726). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02961

**Siladdarae N-Riese** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Siladdarae_N-Riese.lua)

NPC candidates 93109

**Inputs** · Hail / missing scrolls

Source text matches [T02727](../../zones/overthere/t-overthere.md#t02727). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02962

**Slicia J-Singe** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Slicia_J-Singe.lua)

NPC candidates 93110

**Inputs** · Hail / magical scrolls / i have something you need

Source text matches [T02728](../../zones/overthere/t-overthere.md#t02728). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02963

**Soulbinder Kardin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Soulbinder_Kardin.lua)

NPC candidates 93156

**Inputs** · Hail / bind my soul

Source text matches [T02729](../../zones/overthere/t-overthere.md#t02729). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02964

**Tektite** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tektite.lua)

NPC candidates 93143

**Inputs** · tektite

Source text matches [T02730](../../zones/overthere/t-overthere.md#t02730). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02965

**Tin Banker Assistant** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Banker_Assistant.lua)

NPC candidates 93528

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Banker_Assistant.lua#L4) Insert, Metal, Key, whirrrr |
| event\_trade · 10 | A Metal Key #12849 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Banker_Assistant.lua#L11) Whirrrr • QuestReward A Journal #18065 · XP 0 · coin 0c 0s 0g 0p |

## Q02966

**Tin Banker I** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Banker_I.lua)

NPC candidates 93128

**Inputs** · hail

Source text matches [T02731](../../zones/overthere/t-overthere.md#t02731). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02967

**Tin Merchant I** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_I.lua)

NPC candidates 93139

Source text matches [T02732](../../zones/overthere/t-overthere.md#t02732). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02968

**Tin Merchant II** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_II.lua)

NPC candidates 93138

Source text matches [T02733](../../zones/overthere/t-overthere.md#t02733). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02969

**Tin Merchant III** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_III.lua)

NPC candidates 93137

Source text matches [T02734](../../zones/overthere/t-overthere.md#t02734). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02970

**Tin Merchant IV** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_IV.lua)

NPC candidates 93136

Source text matches [T02735](../../zones/overthere/t-overthere.md#t02735). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02971

**Tin Merchant IX** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_IX.lua)

NPC candidates 93131

Source text matches [T02736](../../zones/overthere/t-overthere.md#t02736). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02972

**Tin Merchant V** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_V.lua)

NPC candidates 93135

Source text matches [T02737](../../zones/overthere/t-overthere.md#t02737). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02973

**Tin Merchant VI** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_VI.lua)

NPC candidates 93134

Source text matches [T02738](../../zones/overthere/t-overthere.md#t02738). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02974

**Tin Merchant VII** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_VII.lua)

NPC candidates 93133

Source text matches [T02739](../../zones/overthere/t-overthere.md#t02739). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02975

**Tin Merchant VIII** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_VIII.lua)

NPC candidates 93132

Source text matches [T02740](../../zones/overthere/t-overthere.md#t02740). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02976

**Tin Merchant X** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_X.lua)

NPC candidates 93130

Source text matches [T02741](../../zones/overthere/t-overthere.md#t02741). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02977

**Tin Merchant XI** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Tin_Merchant_XI.lua)

NPC candidates 93129

Source text matches [T02742](../../zones/overthere/t-overthere.md#t02742). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02978

**Utandar Rizndown** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Utandar_Rizndown.lua)

NPC candidates 93112

**Inputs** · Hail / new powers / lacking

Source text matches [T02743](../../zones/overthere/t-overthere.md#t02743). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02979

**Vaean the Night** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Vaean_the_Night.lua)

NPC candidates 93113

**Inputs** · Hail / mortal bidding

Source text matches [T02744](../../zones/overthere/t-overthere.md#t02744). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02980

**Vizra L-Nizlon** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Vizra_L-Nizlon.lua)

NPC candidates 93121

Source text matches [T02745](../../zones/overthere/t-overthere.md#t02745). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02981

**Xlixinar Arcut** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/overthere/Xlixinar_Arcut.lua)

NPC candidates 93090

**Inputs** · hail / curse / redemption / armor / virtue / breastplate / helm / vambraces / pauldrons

Source text matches [T02746](../../zones/overthere/t-overthere.md#t02746). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

