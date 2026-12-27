# Lake of Ill Omen · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i03725) · [a bloodgill goblin](#i03752) · [a bloodgill mimic](#i03726) · [a scorpion hatchling](#i03753) · [Astral Projection](#i03728) · [Bruiser Noz](#i03729) · [Crix Tzo-mok](#i03730) · [Deep](#i03731) · [Doovix Mruzzik](#i03732) · [Impervious Bloodbeast](#i03733) · [Keras McArik](#i03734) · [Klok Sargin](#i03735) · [Lingering Axefall](#i03736) · [Pagik Tsissun](#i03737) · [Professor Akabao](#i03738) · [Spirit Sentinel](#i03724) · [Syrik Iceblood](#i03739) · [tainted barracuda](#i03727) · [tainted barracuda](#i03754) · [Trooper Curlish](#i03740) · [Trooper Digdul](#i03741) · [Trooper Frogzin](#i03742) · [Trooper Hegwez](#i03743) · [Trooper Kylpog](#i03744) · [Trooper Selbat](#i03745) · [Trooper Vaurk](#i03746) · [Vorash](#i03747) · [Warlord Geot](#i03748) · [Xenevorash](#i03749) · [Xiokai Rissthrum](#i03750) · [Yimic Pxo-hab](#i03751)

## I03725

**** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523_.lua)

NPC candidates 85239

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "laydown", 1 |
| event\_timer · 14 | e.timer == "laydown" | stop\_timer "laydown" • SetAppearance 3 |
| event\_death\_complete · 25 | character\_active and player:GetGlobal("wiz\_epic\_pre") == "2" | spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4949.8014, -2423.8932, 225, 321.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4905.3961, -2404.0442, 225, 259 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4859.6490, -2420.5676, 225, 196.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4838.1767, -2464.2111, 225, 134 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4853.0025, -2510.5362, 225, 71.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4895.8248, -2533.6028, 225, 9 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4942.6649, -2520.4946, 225, 458.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4967.2944, -2478.5517, 225, 396 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4955.9218, -2431.2603, 225, 333.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4914.9153, -2405.1014, 225, 271 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4867.2368, -2414.7230, 225, 208.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4839.5841, -2454.7374, 225, 146 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4847.4416, -2502.7382, 225, 83.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4886.4094, -2531.8470, 225, 21 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4934.6672, -2525.7643, 225, 470.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4965.1928, -2487.8960, 225, 408 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4960.8931, -2439.4468, 225, 345.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4924.1758, -2407.5461, 225, 283 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4875.6010, -2410.0569, 225, 220.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4842.3684, -2445.5733, 225, 158 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4843.0869, -2494.2076, 225, 95.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4877.3541, -2528.7268, 225, 33 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4925.9819, -2529.8016, 225, 482.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4961.7408, -2496.8301, 225, 420 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4964.6074, -2448.2750, 225, 357.5 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4932.9765, -2411.3250, 225, 295 • spawn2 a\_scorpion\_hatchling · 85240, 0, 0, 4884.5601, -2406.6705, 225, 232.5 • AddToHateList player, 1 |
| event\_death\_complete · 25>58 | character\_active and player:GetGlobal("wiz\_epic\_pre") == "2" → index == random | AddItem Cursed Talisman #16675 · 1 |

## I03752

**a bloodgill goblin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/a_bloodgill_goblin.lua)

NPC candidates 85048, 85053, 85057, 85047, 85058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5787) → math.random(100) \<= 30 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/a_bloodgill_goblin.lua#L9) impression, pattern, perfect, search, bags · directions |

## I03726

**a bloodgill mimic** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523a_bloodgill_mimic.lua)

NPC candidates 85206

**Inputs** · hail / who is he / master / Aida / where is she

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523a_bloodgill_mimic.lua#L4) Can't, across, blow, feel, hear, lake · question |
| event\_say · 5 | e.message:findi("who is he") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523a_bloodgill_mimic.lua#L6) \[evidence / master\] · evidence, master, sought, fell |
| event\_say · 7 | e.message:findi("master") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523a_bloodgill_mimic.lua#L8) master, same · question |
| event\_say · 9 | e.message:findi("Aida") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523a_bloodgill_mimic.lua#L10) Aida, partner, since, worry, years, seen |
| event\_say · 11 | e.message:findi("where is she") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523a_bloodgill_mimic.lua#L12) confident, airless, heading, place, last |
| event\_trade · 18 | ? #52941 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523a_bloodgill_mimic.lua#L19) Aida, terrible, yourself, believe, benefit, measure · request, gratitude • set\_global "EnchPre", "1", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03753

**a scorpion hatchling** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/a_scorpion_hatchling.lua)

NPC candidates 85240

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 600000 |
| event\_timer · 11 | e.timer == "despawn" | stop\_timer "despawn" • depop |

## I03728

**Astral Projection** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Astral_Projection.lua)

NPC candidates 85153

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Astral_Projection.lua#L10) ignores |
| event\_trade · 16 | player:Class() == "Monk" and Eye of Kaiaren #1687 | depop\_with\_timer • spawn2 Vorash · 85211, 0, 0, x, y, z, h • spawn2 Deep · 85223, 0, 0, x, y, z, h |
| event\_trade · 24 | otherwise | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Astral_Projection.lua#L25) variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03729

**Bruiser Noz** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Bruiser_Noz.lua)

NPC candidates 85226

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Bruiser_Noz.lua#L5) Stay, Klok, 30, battle-scared, lager-tinged, approaches, pestered, seasons · question |
| event\_signal · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Bruiser_Noz.lua#L9) Bruiser's, dares, swamp, mush |
| event\_signal · - | — | attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03730

**Crix Tzo-mok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Crix_Tzo-mok.lua)

Empty file. No dialogue inferred.

## I03731

**Deep** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Deep.lua)

NPC candidates 85223

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Deep.lua#L6) ignores |
| event\_spawn · - | — | set\_proximity x - 50, x + 50, y - 50, y + 50 |
| event\_enter · 17 | player:Class() == "Monk" | attack player.Name |

## I03732

**Doovix Mruzzik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Doovix_Mruzzik.lua)

Empty file. No dialogue inferred.

## I03733

**Impervious Bloodbeast** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Impervious_Bloodbeast.lua)

NPC candidates 85225

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Lingering\_Axefall · 85091, 0 |

## I03734

**Keras McArik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Keras_McArik.lua)

Empty file. No dialogue inferred.

## I03735

**Klok Sargin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Klok_Sargin.lua)

NPC candidates 85140

**Inputs** · Sisters of Scale / slight favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Sisters of Scale") and player:GetFaction(NPC) \<= 5 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Klok_Sargin.lua#L8) \[slight favor\] · Looking, champion, staunch, afraid, gladly, lizard · request, question |
| event\_say · 9 | e.message:findi("slight favor") and player:GetFaction(NPC) \<= 5 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Klok_Sargin.lua#L10) purchased, requested, dragoons, garrison, examine |
| event\_trade · 17 | player:GetFaction(NPC) \<= 5 and Sarnak Dragoon Helm #12761 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Klok_Sargin.lua#L18) Uhh, Bruiser, asking, bought, lizard, thanks, kinda · gratitude · variable • unique\_spawn Bruiser\_Noz · 85226, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, NPC.Heading • set\_timer "emote", 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "emote" |
| event\_timer · - | — | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Klok_Sargin.lua#L27) Bruiser, trousers, across, begins, shakes, spread |
| event\_timer · - | — | signal Bruiser\_Noz · 85226, 51 |

## I03736

**Lingering Axefall** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Lingering_Axefall.lua)

Empty file. No dialogue inferred.

## I03737

**Pagik Tsissun** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Pagik_Tsissun.lua)

Empty file. No dialogue inferred.

## I03738

**Professor Akabao** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Professor_Akabao.lua)

NPC candidates 85138

**Inputs** · hail / tribes / kylong / medallion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Professor_Akabao.lua#L7) Salutations, Iksar, isolated, traveler, visitors, ancient, regions · question |
| event\_say · 8 | e.message:findi("tribes") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Professor_Akabao.lua#L9) Iksars, Shissar, Empire, Kunark, Three, Kunzar, Iksar, Kylong, extinguished, descendant, continent, kingdoms, learning |
| event\_say · 10 | e.message:findi("kylong") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Professor_Akabao.lua#L11) Kylong, Iksar, Shissar, Kunzar, Medallion, reassembling, documented, understand, knowledge, libraries |
| event\_say · 12 | e.message:findi("medallion") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Professor_Akabao.lua#L13) Kylong, Iksar, Sarnak, Medallion, destinations, indications, attempting, fortresses, necromancy · request |
| event\_trade · 19 | Piece of a medallion #19962 + Piece of a medallion #19963 + Piece of a medallion #19964 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Professor_Akabao.lua#L20) Iksar, Norrath, inhospitable, rebuilding, medallion, scattered, artifact • SummonItem Medallion of the Kylong #19955 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03724

**Spirit Sentinel** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523Spirit_Sentinel.lua)

Empty file. No dialogue inferred.

## I03739

**Syrik Iceblood** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Syrik_Iceblood.lua)

Empty file. No dialogue inferred.

## I03727

**tainted barracuda** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/%2523tainted_barracuda.lua)

NPC candidates 85217

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_barracuda · 85224, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03754

**tainted barracuda** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/tainted_barracuda.lua)

NPC candidates 85212

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_barracuda · 85224, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03740

**Trooper Curlish** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Curlish.lua)

NPC candidates 85146

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Curlish.lua#L6) Kloks, Water, Extractor, venturing, poisoned, purchase, drink, tried · directions, question |

## I03741

**Trooper Digdul** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Digdul.lua)

NPC candidates 85150

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Digdul.lua#L6) Lake, Ill, Omen, Strange, disappearing, fishermen, sightings, abound, rumors |

## I03742

**Trooper Frogzin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Frogzin.lua)

NPC candidates 85149

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Frogzin.lua#L7) Mind, Stay, yourself, dangers, parts, water, whats · standing |
| event\_say · 8 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Frogzin.lua#L9) Cabilis, Hand, enjoyment, believe, mention, banned, legion · request |
| event\_trade · 15 | Legion Order #18240 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Frogzin.lua#L16) threatening, unpleasant, mumbles, vaguely, signed • SummonItem Legion Order #18241 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03743

**Trooper Hegwez** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Hegwez.lua)

NPC candidates 85151

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Hegwez.lua#L6) Stay, Lake, Ill, Omen, adventurer, aptly, close, gates, named · greeting |

## I03744

**Trooper Kylpog** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Kylpog.lua)

NPC candidates 85148

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Kylpog.lua#L6) structures, reported, standing, treasure, dangers |

## I03745

**Trooper Selbat** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Selbat.lua)

NPC candidates 85170

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Selbat.lua#L7) dangerous, citizen, evening, stroll, night |
| event\_say · 8 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Selbat.lua#L9) Hand, bringing, officers, angry, order, best · request, hunt |
| event\_trade · 15 | Legion Order #18248 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Selbat.lua#L16) messenger, choose, hands, signs, note · hunt • SummonItem Legion Order #18249 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03746

**Trooper Vaurk** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Trooper_Vaurk.lua)

NPC candidates 85158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03747

**Vorash** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Vorash.lua)

NPC candidates 85211

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Vorash.lua#L7) ignores |
| event\_spawn · - | — | set\_proximity x - 50, x + 50, y - 50, y + 50 |
| event\_enter · 18 | player:Class() == "Monk" | attack player.Name |
| event\_death\_complete · - | — | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Vorash.lua#L24) Foolish, Rallos, Zek, defeated, witness, mortal, power, true · question |
| event\_death\_complete · - | — | spawn2 Xenevorash · 85208, 0, 0, -542, -807, 79.12, 0 |

## I03748

**Warlord Geot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Warlord_Geot.lua)

NPC candidates 85152

**Inputs** · hail / trooper reporting for duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| legion\_faction · - | — | Faction Legion of Cabilis #441 1 |
| legion\_faction · - | — | Faction Cabilis Residents #440 1 |
| legion\_faction · - | — | Faction Scaled Mystics #445 1 |
| legion\_faction · - | — | Faction Crusaders of Greenmist #442 1 |
| legion\_faction · - | — | Faction Swift Tails #444 1 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Warlord_Geot.lua#L15) exterminated, adventurer, hatchlings, problem, reports · request, gratitude, greeting |
| event\_say · 16 | e.message:findi("trooper reporting for duty") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Warlord_Geot.lua#L17) Trooper, Fill, legionnaires, attacking, promotion, caravans, consider · request, directions · variable • SummonItem Lake Garrison Pack #17044 |
| event\_trade · 24 | Four Sarnak Heads #12914 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Warlord_Geot.lua#L25) War, Baron, promotion, recommend, patrols, trooper, warrior • AddEXP 2000 • SummonItem Legionnaire Recommendation #18074 • legion\_faction legion\_faction e |
| event\_trade · 30 | Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Warlord_Geot.lua#L31) Bravo, greater, service, empire, reward, small · gratitude • AddEXP 3000 • legion\_faction legion\_faction e • GiveCash 0, 1, 0, 0 • SummonItem Dried Froglok Leg #12614 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03749

**Xenevorash** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Xenevorash.lua)

NPC candidates 85208

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 50, x + 50, y - 50, y + 50 |
| event\_enter · 12 | player.ClassName == "Monk" | attack player.Name |
| event\_death\_complete · - | — | [L18 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Xenevorash.lua#L18) Grraaaagghhhh, Possible |

## I03750

**Xiokai Rissthrum** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Xiokai_Rissthrum.lua)

Empty file. No dialogue inferred.

## I03751

**Yimic Pxo-hab** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakeofillomen/Yimic_Pxo-hab.lua)

Empty file. No dialogue inferred.

