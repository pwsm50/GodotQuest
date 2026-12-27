# Plane of Valor · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Planar Projection](#q03597) · [a planarian larvae](#q03637) · [A Squad Leader](#q03598) · [A Wandering Spirit](#q03595) · [A Wandering Spirit](#q03599) · [Abalin Goret](#q03600) · [Aerin-Dar](#q03596) · [Aken Feldmin](#q03601) · [An Apprentice Cartographer](#q03602) · [Baltron Werters](#q03603) · [Barry Karmme](#q03604) · [Boluen Areden](#q03605) · [Captain Ryglot Cupperhide](#q03606) · [Ceson Fallonic](#q03607) · [Fellon Garnuckle](#q03608) · [Fenric Zarign](#q03609) · [Franzik Wells](#q03610) · [Fyking Baer](#q03611) · [Genii Rolfs](#q03612) · [Grenic Drere](#q03613) · [Helix Jeson](#q03614) · [Johaan Landro](#q03615) · [Katizm Banum](#q03616) · [Lieutenant Aiden Finn](#q03617) · [Master Sergeant Aaramis Daryln](#q03618) · [Paralin Notion](#q03619) · [player](#q03638) · [Polarix Mudder](#q03620) · [Rahlgon](#q03621) · [Rammoc Mills](#q03622) · [Randle Cummings](#q03623) · [Ranin Tredbul](#q03624) · [Regalt Tripedes](#q03625) · [Rogbert Lilwen](#q03626) · [Rydric Kane](#q03627) · [Rylan Tragen](#q03628) · [Sergeant Amon Tillan](#q03629) · [Sergeant Gerrin Bakeside](#q03630) · [Sergeant Johson Popoah](#q03631) · [Sergeant Lusahn Matthers](#q03632) · [Sergeant Sikfaun Bowah](#q03633) · [Taggart Hines](#q03634) · [Xaven White](#q03635) · [Zech Terrun](#q03636)

## Q03597

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/A_Planar_Projection.lua)

NPC candidates 205156, 221042, 208207, 200269, 214322, 214323, 214324, 220025, 207317, 212420, 218398

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 17 | e.timer == "depop" | depop |
| event\_say · 27>29>31 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → not qglobals.aerindar and qglobals.mavuin and qglobals.mavuin == "3" and flags \< FLAG\_LIMIT | [L32 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/A_Planar_Projection.lua#L32) Planar, Projection's, Halls, Honor, thoughts, enter, done • set\_global "aerindar", "1", 5, "F" |

## Q03637

**a planarian larvae** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/a_planarian_larvae.lua)

NPC candidates 208030, 208183

Source text matches [T03394](../../zones/povalor/t-povalor.md#t03394). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03598

**A Squad Leader** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/A_Squad_Leader.lua)

NPC candidates 208027

**Inputs** · hail

Source text matches [T03356](../../zones/povalor/t-povalor.md#t03356). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03595

**A Wandering Spirit** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/%23A_Wandering_Spirit.lua)

NPC candidates 208061

**Inputs** · hail / help / belongings / amulet

Source text matches [T03353](../../zones/povalor/t-povalor.md#t03353). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03599

**A Wandering Spirit** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/A_Wandering_Spirit.lua)

NPC candidates 208061

**Inputs** · hail / help / belongings / amulet

Source text matches [T03357](../../zones/povalor/t-povalor.md#t03357). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03600

**Abalin Goret** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Abalin_Goret.lua)

NPC candidates 208051

**Inputs** · hail

Source text matches [T03358](../../zones/povalor/t-povalor.md#t03358). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03596

**Aerin-Dar** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/%23Aerin-Dar.lua)

NPC candidates 208074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RespawnAdds · - | — | SetTimer 1 |
| event\_spawn · - | — | set\_next\_hp\_event 85 |
| event\_spawn · - | — | RespawnAdds RespawnAdds |
| event\_hp · 61 | e.hp\_event == 85 | set\_next\_hp\_event 65 • WakeUp WakeUp 1, 2 |
| event\_hp · 65 | e.hp\_event == 65 | set\_next\_hp\_event 45 • WakeUp WakeUp 3, 4 |
| event\_hp · 69 | e.hp\_event == 45 | set\_next\_hp\_event 25 • WakeUp WakeUp 5, 6 |
| event\_hp · 73 | e.hp\_event == 25 | WakeUp WakeUp 7, 8, 9 |
| event\_combat · 79 | not e.joined and NPC.HPRatio \< 86 | set\_timer "checkhp", 3000 |
| event\_combat · 82 | e.joined | set\_timer "boundscheck", 3000 |
| event\_combat · 84 | otherwise | stop\_timer "boundscheck" |
| event\_timer · 96>98 | e.timer == "checkhp" → NPC.HPRatio == 100 | stop\_timer e.timer • set\_next\_hp\_event 85 • depop\_all MINION\_TYPE • depop\_all RAHLGON\_TYPE • RespawnAdds RespawnAdds |

## Q03601

**Aken Feldmin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Aken_Feldmin.lua)

NPC candidates 208037

**Inputs** · hail

Source text matches [T03359](../../zones/povalor/t-povalor.md#t03359). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03602

**An Apprentice Cartographer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/An_Apprentice_Cartographer.lua)

NPC candidates 208031

**Inputs** · hail

Source text matches [T03360](../../zones/povalor/t-povalor.md#t03360). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03603

**Baltron Werters** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Baltron_Werters.lua)

NPC candidates 208053

**Inputs** · hail

Source text matches [T03361](../../zones/povalor/t-povalor.md#t03361). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03604

**Barry Karmme** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Barry_Karmme.lua)

NPC candidates 208035

**Inputs** · hail

Source text matches [T03362](../../zones/povalor/t-povalor.md#t03362). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03605

**Boluen Areden** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Boluen_Areden.lua)

NPC candidates 208047

**Inputs** · hail

Source text matches [T03363](../../zones/povalor/t-povalor.md#t03363). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03606

**Captain Ryglot Cupperhide** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua)

NPC candidates 208021

**Inputs** · hail / busy / help / mission / war / willing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>7 | questState \>= 5 → e.message:findi("hail") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua#L8) \[busy\] · another, moment, busy · variable |
| event\_say · 5>10 | questState \>= 5 → e.message:findi("busy") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua#L11) \[help\] · Crystalline, Globe, Its, Unfortunately, relocating, separated, structure, believed, command |
| event\_say · 5>13 | questState \>= 5 → e.message:findi("help") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua#L14) \[mission\] · That's, diminished, objective, acquired, soldiers, yourself · request · variable |
| event\_say · 5>16 | questState \>= 5 → e.message:findi("mission") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua#L17) \[war\] · However, crystalline, exterminate, operation, missions, company |
| event\_say · 5>19 | questState \>= 5 → e.message:findi("war") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua#L20) \[willing\] · Unfortunately, However, information, together, release, willing, people |
| event\_say · 5>22 | questState \>= 5 → e.message:findi("willing") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua#L23) requested, we'll, hear, i've, talk · request |
| event\_say · 25>26 | otherwise → e.message:findi("hail") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua#L27) extremely, moment, leave, busy · standing |
| event\_trade · 36 | A piece of the crystalline globe #25796 + A piece of the crystalline globe #25797 + A piece of the crystalline globe #25798 |  |
| event\_trade · 36>38 | A piece of the crystalline globe #25796 + A piece of the crystalline globe #25797 + A piece of the crystalline globe #25798 → questState \>= 5 | [L39 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua#L39) That's, Unfortunately, Crystalline, Globe, Halls, Honor, Aerin, Dar, accomplish, dispatched, objective, surprise, together · request · variable • QuestReward A Crystalline Globe #25596 · exp 1 |
| event\_trade · 36>42 | A piece of the crystalline globe #25796 + A piece of the crystalline globe #25797 + A piece of the crystalline globe #25798 → otherwise | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Captain_Ryglot_Cupperhide.lua#L43) thanks, gift · gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03607

**Ceson Fallonic** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Ceson_Fallonic.lua)

NPC candidates 208065

**Inputs** · hail

Source text matches [T03365](../../zones/povalor/t-povalor.md#t03365). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03608

**Fellon Garnuckle** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Fellon_Garnuckle.lua)

NPC candidates 208070

**Inputs** · hail / spy / hear them

Source text matches [T03366](../../zones/povalor/t-povalor.md#t03366). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03609

**Fenric Zarign** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Fenric_Zarign.lua)

NPC candidates 208038

**Inputs** · hail / disciplinary

Source text matches [T03367](../../zones/povalor/t-povalor.md#t03367). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03610

**Franzik Wells** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Franzik_Wells.lua)

NPC candidates 208058

**Inputs** · hail

Source text matches [T03368](../../zones/povalor/t-povalor.md#t03368). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03611

**Fyking Baer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Fyking_Baer.lua)

NPC candidates 208069

**Inputs** · hail / weapons / Ducee Lealson

Source text matches [T03369](../../zones/povalor/t-povalor.md#t03369). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03612

**Genii Rolfs** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Genii_Rolfs.lua)

NPC candidates 208036

**Inputs** · hail

Source text matches [T03370](../../zones/povalor/t-povalor.md#t03370). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03613

**Grenic Drere** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua)

NPC candidates 208025

**Inputs** · hail / situation / Mithaniel's Temple / information / paid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | eq.get\_data("pop\_alt\_access\_enabled") ~= "1" | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua#L3) Begone, Leave, arrangement, nothing, notices, offered, longer · standing |
| event\_say · 7>8 | e.message:findi("hail") → player:KeyRingCheck(29214) or player:HasItem(29214) | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua#L9) Halls, Honor, forever, nothing, waiting, ahead, wrong |
| event\_say · 7>10 | e.message:findi("hail") → otherwise | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua#L11) Mortals, Something, Regardless, situation, thought, planes · question |
| event\_say · 14 | e.message:findi("situation") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua#L15) \[Mithaniel's Temple\] · Mithaniel's, Temple, business, begone, exiled, valley, proud · standing |
| event\_say · 17 | e.message:findi("Mithaniel's Temple") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua#L18) \[information\] · Halls, Honor, Paladins, Norrath, Mithaniel, information, opportunity, challenge, extremely, honorable · directions, standing |
| event\_say · 20 | e.message:findi("information") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua#L21) \[paid\] · Halls, Honor, Marr, arrangements, apparent, however, methods, readily · gratitude |
| event\_say · 23 | e.message:findi("paid") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua#L24) Plane, Justice, punishment, bodiless, brothers, disposed, actions · request, directions |
| event\_trade · 30 | eq.get\_data("pop\_alt\_access\_enabled") ~= "1" | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua#L31) Begone, Leave, arrangement, nothing, notices, offered, longer · standing • return\_items NPC, player, e.trade |
| event\_trade · 36 | Box of Souls #29281 + Soul Sphere #29292 + Soul Sphere #29293 + Soul Sphere #29294 | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Grenic_Drere.lua#L37) Hmm, Soldiers, Marr, Halls, Honor, compatriots, nonetheless, responsible, vindication, punishment • QuestReward Ring of Marr #29214 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03614

**Helix Jeson** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Helix_Jeson.lua)

NPC candidates 208063

**Inputs** · hail

Source text matches [T03372](../../zones/povalor/t-povalor.md#t03372). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03615

**Johaan Landro** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Johaan_Landro.lua)

NPC candidates 208056

**Inputs** · hail

Source text matches [T03373](../../zones/povalor/t-povalor.md#t03373). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03616

**Katizm Banum** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Katizm_Banum.lua)

NPC candidates 208050

**Inputs** · hail / exploring

Source text matches [T03374](../../zones/povalor/t-povalor.md#t03374). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03617

**Lieutenant Aiden Finn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Lieutenant_Aiden_Finn.lua)

NPC candidates 208013

**Inputs** · hail

Source text matches [T03375](../../zones/povalor/t-povalor.md#t03375). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03618

**Master Sergeant Aaramis Daryln** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua)

NPC candidates 208049

**Inputs** · hail / aid the cause / aerin / glass lair / company / mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>7 | questState == 3 or questState == 4 → e.message:findi("hail") | [L8 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua#L8) attention, stands |
| event\_say · 5>10 | questState == 3 or questState == 4 → e.message:findi("aid the cause") | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua#L11) \[Aerin\`Dar\] · Aerin, Dar, Master, Sergeant, uncontrollably, nonsense, possibly, suggest, wasting · hunt, question |
| event\_say · 5>13 | questState == 3 or questState == 4 → e.message:findi("aerin") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua#L14) Leave, explain, dragon, angry, glass · standing |
| event\_say · 5>13>15 | questState == 3 or questState == 4 → e.message:findi("aerin") → questState == 3 | set\_global "pov\_orb\_quest", "4", 1, "F" |
| event\_say · 20>22 | questState \>= 5 → e.message:findi("hail") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua#L23) \[glass lair\] · Paralin, Notion, That's, However, Captain, permission, walking, indeed, can't, glass |
| event\_say · 20>25 | questState \>= 5 → e.message:findi("glass lair") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua#L26) \[Aerin\`Dar\] · Aerin, Dar, generations, encased, prison, it's |
| event\_say · 20>28 | questState \>= 5 → e.message:findi("aerin") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua#L29) \[company\] · Aerin, Dar, Plane, Valor, During, Glassy, Wasteland, Planarian, crystalline, dispatched, eventually, eliminate, rainstorm |
| event\_say · 20>31 | questState \>= 5 → e.message:findi("company") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua#L32) \[mission\] · Che, Virtuson, However, Ducee, Buled, Captain, Ryglot, specifically, problems, command, mission, lately |
| event\_say · 20>34 | questState \>= 5 → e.message:findi("mission") | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua#L35) You'll, Captain, Aaramis, Ryglot, information, classified, details, divulge, liberty · hunt, directions · variable |
| event\_say · 20>34>36 | questState \>= 5 → e.message:findi("mission") → questState == 5 | set\_global "pov\_orb\_quest", "6", 1, "F" |
| event\_say · 40>41 | otherwise → e.message:findi("hail") | [L42 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Master_Sergeant_Aaramis_Daryln.lua#L42) direction, nods |

## Q03619

**Paralin Notion** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua)

NPC candidates 208066

**Inputs** · hail / prove / brave / stupid / company / squad / assistance / razorfiend / trials / things

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | player:HasItem(25596) and e.message:findi("hail") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L7) Battalion, beginning, salutes, you'd, knew · variable |
| event\_say · 13>15 | questState == 4 → e.message:findi("hail") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L16) \[prove\] · Master, Sergeant, yourself, attempt, unable, fire', prove |
| event\_say · 13>18 | questState == 4 → e.message:findi("prove") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L19) Capture, Trial, infestations, crystalline, razorfiends, razorfiend, capturing · request · variable |
| event\_say · 22>24 | questState == 2 or questState == 3 → e.message:findi("hail") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L25) \[brave / stupid\] · You're, either, stupid, brave |
| event\_say · 22>27 | questState == 2 or questState == 3 → e.message:findi("brave") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L28) \[company\] · interested, company, helping, you'd |
| event\_say · 22>35 | questState == 2 or questState == 3 → e.message:findi("company") | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L37) \[squad\] · Battalion, Marr, Che, Virtuson, Plane, Valor, Unfortunately, dispatched, eliminate, soldiers, mission, behind |
| event\_say · 22>39 | questState == 2 or questState == 3 → e.message:findi("squad") | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L41) \[razorfiend / assistance\] · Ducee, Tapferson, You've, assistance, razorfiend, successful, capturing, bravery |
| event\_say · 22>43 | questState == 2 or questState == 3 → e.message:findi("assistance") | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L45) \[Trials\] · Other, Halls, Trials, complete, anxious, company, regroup, leave · standing |
| event\_say · 22>47 | questState == 2 or questState == 3 → e.message:findi("razorfiend") | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L49) beasts, caves, live, vile, west · directions |
| event\_say · 22>51 | questState == 2 or questState == 3 → e.message:findi("trials") | [L53 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L53) \[things\] · Trials, Heroes, Marr, Temple, overseen, passed, things, allow, enter |
| event\_say · 22>55 | questState == 2 or questState == 3 → e.message:findi("things") | [L57 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L57) Master, Sergeant, cause · directions • set\_global "pov\_orb\_quest", "3", 1, "F" |
| event\_say · 60>61 | otherwise → e.message:findi("hail") | [L62 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L62) direction, nods |
| event\_trade · 71 | A Crystalline Spider's Heart #25597 + A Razorfiend's Heart #25598 + A Planarian Larvae's Heart #25599 |  |
| event\_trade · 71>73 | A Crystalline Spider's Heart #25597 + A Razorfiend's Heart #25598 + A Planarian Larvae's Heart #25599 → questState \>= 4 | [L75 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L75) You've, Master, Sergeant, definitely, surprise, yourself, friend, proven · directions • QuestReward exp 1 |
| event\_trade · 71>73>78 | A Crystalline Spider's Heart #25597 + A Razorfiend's Heart #25598 + A Planarian Larvae's Heart #25599 → questState \>= 4 → questState == 4 | set\_global "pov\_orb\_quest", "5", 1, "F" |
| event\_trade · 71>81 | A Crystalline Spider's Heart #25597 + A Razorfiend's Heart #25598 + A Planarian Larvae's Heart #25599 → otherwise | [L82 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Paralin_Notion.lua#L82) disgust, wonders, looks |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03638

**player** · dialogue, quest lead, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 8>16>17 | door\_id == 3 → not qglobals.aerindar → not RaidWilling.CanEnter(NPC, 211) | [L18 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/player.lua#L18) portal, safely, lack, pass |
| event\_click\_door · 8>20 | door\_id == 3 → otherwise | [L22 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/player.lua#L22) character, received, flag • set\_global "aerindar", "2", 5, "F" |
| event\_click\_door · 8>20>24 | door\_id == 3 → otherwise → qglobals.cl\_aerindar | delete\_global "cl\_aerindar" |
| event\_click\_door · 8>20>28 | door\_id == 3 → otherwise → NPC:HasZoneFlag(211) == false | SetZoneFlag 211 |
| event\_click\_door · 34 | door\_id == 6 and adUp | MovePC 208, 352, 2172, 33, 0 |
| event\_click\_door · 42>45 | door\_id == 8 or door\_id == 9 → has\_globe and not NPC.GM and not NPC:KeyRingCheck(25596) | KeyRingAdd 25596 |

## Q03620

**Polarix Mudder** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Polarix_Mudder.lua)

NPC candidates 208064

**Inputs** · hail

Source text matches [T03378](../../zones/povalor/t-povalor.md#t03378). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03621

**Rahlgon** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Rahlgon.lua)

NPC candidates 208176

See the source for control flow or shared behavior.

## Q03622

**Rammoc Mills** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Rammoc_Mills.lua)

NPC candidates 208052

**Inputs** · hail

Source text matches [T03379](../../zones/povalor/t-povalor.md#t03379). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03623

**Randle Cummings** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Randle_Cummings.lua)

NPC candidates 208032

**Inputs** · hail

Source text matches [T03380](../../zones/povalor/t-povalor.md#t03380). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03624

**Ranin Tredbul** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Ranin_Tredbul.lua)

NPC candidates 208048

**Inputs** · hail

Source text matches [T03381](../../zones/povalor/t-povalor.md#t03381). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03625

**Regalt Tripedes** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Regalt_Tripedes.lua)

NPC candidates 208068

**Inputs** · hail

Source text matches [T03382](../../zones/povalor/t-povalor.md#t03382). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03626

**Rogbert Lilwen** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Rogbert_Lilwen.lua)

NPC candidates 208045

**Inputs** · hail / rumors

Source text matches [T03383](../../zones/povalor/t-povalor.md#t03383). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03627

**Rydric Kane** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Rydric_Kane.lua)

NPC candidates 208071

**Inputs** · hail

Source text matches [T03384](../../zones/povalor/t-povalor.md#t03384). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03628

**Rylan Tragen** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Rylan_Tragen.lua)

NPC candidates 208059

**Inputs** · hail

Source text matches [T03385](../../zones/povalor/t-povalor.md#t03385). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03629

**Sergeant Amon Tillan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Sergeant_Amon_Tillan.lua)

NPC candidates 208060

**Inputs** · hail

Source text matches [T03386](../../zones/povalor/t-povalor.md#t03386). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03630

**Sergeant Gerrin Bakeside** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Sergeant_Gerrin_Bakeside.lua)

NPC candidates 208014

**Inputs** · hail / Ducee Lealson / honor

Source text matches [T03387](../../zones/povalor/t-povalor.md#t03387). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03631

**Sergeant Johson Popoah** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Sergeant_Johson_Popoah.lua)

NPC candidates 208015

**Inputs** · hail / compound

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → questState == 0 | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Sergeant_Johson_Popoah.lua#L7) \[compound\] · State, business, compound, leave · standing |
| event\_say · 5>6>8 | e.message:findi("hail") → questState == 0 → questState == 0 | set\_global "pov\_orb\_quest", "1", 1, "F" |
| event\_say · 5>11 | e.message:findi("hail") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Sergeant_Johson_Popoah.lua#L12) Leave, bloodshed · standing |
| event\_say · 5>11>13 | e.message:findi("hail") → otherwise → questState == 1 | set\_global "pov\_orb\_quest", "2", 1, "F" |
| event\_say · 19 | e.message:findi("compound") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Sergeant_Johson_Popoah.lua#L20) Che, Virtuson, Captain, Ryglot, leadership, guidance, command, primary, center · standing |
| event\_say · 19>21 | e.message:findi("compound") → questState == 1 | [L23 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Sergeant_Johson_Popoah.lua#L23) leave, nods · standing • set\_global "pov\_orb\_quest", "2", 1, "F" |

## Q03632

**Sergeant Lusahn Matthers** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Sergeant_Lusahn_Matthers.lua)

NPC candidates 208054

**Inputs** · hail / field / plight

Source text matches [T03389](../../zones/povalor/t-povalor.md#t03389). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03633

**Sergeant Sikfaun Bowah** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Sergeant_Sikfaun_Bowah.lua)

NPC candidates 208020

**Inputs** · hail

Source text matches [T03390](../../zones/povalor/t-povalor.md#t03390). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03634

**Taggart Hines** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Taggart_Hines.lua)

NPC candidates 208046

**Inputs** · hail

Source text matches [T03391](../../zones/povalor/t-povalor.md#t03391). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03635

**Xaven White** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Xaven_White.lua)

NPC candidates 208057

**Inputs** · hail

Source text matches [T03392](../../zones/povalor/t-povalor.md#t03392). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03636

**Zech Terrun** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/povalor/Zech_Terrun.lua)

NPC candidates 208067

**Inputs** · hail

Source text matches [T03393](../../zones/povalor/t-povalor.md#t03393). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

