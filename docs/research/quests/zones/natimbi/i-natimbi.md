# natimbi · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a mastruq spiritbrute](#i03985) · [a mastruq warfiend](#i03986) · [a noc darklurch](#i03987) · [an ukun fleshhound](#i03988) · [Cragbeast Queen](#i03969) · [Fienne Silverleaf](#i03974) · [Gokk Moolgan](#i03975) · [Indurmer](#i03976) · [Kemik Arulon](#i03970) · [Kiki Mischiefmaker](#i03977) · [Kyv Heartpiercer](#i03971) · [Larsaki](#i03978) · [Lienni](#i03979) · [Lorri Stonesong](#i03980) · [Madronoa](#i03972) · [Magus Releua](#i03981) · [Misan Rostenan](#i03982) · [Mudarik Aletipper](#i03983) · [player](#i03989) · [Rhianna O-Mieden](#i03984) · [script init](#i03990) · [trenzar trap](#i03991) · [Whiahdi](#i03973)

## I03985

**a mastruq spiritbrute** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/a_mastruq_spiritbrute.lua)

NPC candidates 280036, 280055

See the source for control flow or shared behavior.

## I03986

**a mastruq warfiend** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/a_mastruq_warfiend.lua)

NPC candidates 280067, 280052, 280017, 280018, 280020

See the source for control flow or shared behavior.

## I03987

**a noc darklurch** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/a_noc_darklurch.lua)

NPC candidates 280051, 280016, 280034, 280026, 280035

See the source for control flow or shared behavior.

## I03988

**an ukun fleshhound** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/an_ukun_fleshhound.lua)

NPC candidates 280053, 280056, 280057

See the source for control flow or shared behavior.

## I03969

**Cragbeast Queen** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Cragbeast_Queen.lua)

NPC candidates 280080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L6 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Cragbeast_Queen.lua#L6) distance, muffled, echoes, roar |
| event\_combat · 22>27 | otherwise → zone\_time\["zone\_hour"\] \>= 2 and zone\_time\["zone\_hour"\] \< 24 | spawn\_condition "natimbi", 0, 1, 0 |
| event\_death\_complete · - | — | [L36 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Cragbeast_Queen.lua#L36) Cragbeast, Queen, Natimbi, gargantuan, crashing, defiance, staggers, entire |

## I03974

**Fienne Silverleaf** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Fienne_Silverleaf.lua)

NPC candidates 280043

**Inputs** · hail / wildlife / specimens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Fienne_Silverleaf.lua#L5) briskly, nods • [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Fienne_Silverleaf.lua#L6) \[wildlife\] · wildlife, observe, welcome, chance · greeting, question |
| event\_say · 7 | e.message:findi("wildlife") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Fienne_Silverleaf.lua#L8) \[specimens\] · disconcerting, appreciated, interesting, particular, stonemites |
| event\_say · 9 | e.message:findi("specimens") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Fienne_Silverleaf.lua#L10) attempting, structure, actually, analysis, continue |
| event\_trade · 16 | ? #54085 + ? #54084 + ? #54087 + ? #54086 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Fienne_Silverleaf.lua#L17) Wonderful, information, mentioned, specimens, garner, pearls • QuestReward ? #54092 · XP 12000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03975

**Gokk Moolgan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Gokk_Moolgan.lua)

NPC candidates 280029

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Gokk_Moolgan.lua#L4) everything, fishing, welcome, island, hand · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03976

**Indurmer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Indurmer.lua)

NPC candidates 280022

**Inputs** · hail / dead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Indurmer.lua#L4) transparent, finger, pursed, holds, index • [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Indurmer.lua#L5) Shhh, Legion, Mata, Muram, They'll, surely, trying, avoid, quiet, we're · hunt, directions |
| event\_say · 6 | e.message:findi("dead") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Indurmer.lua#L7) disbelief, aghast • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Indurmer.lua#L8) Dead, You're, boldfaced, filthy, can't, lying, liar • AddToHateList player, 1 |

## I03970

**Kemik Arulon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Kemik_Arulon.lua)

NPC candidates 280074

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Kemik_Arulon.lua#L3) Dranik's, Hollows, Murkglider, Hive |
| event\_say · 12>13>14 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("hail") → qglobals\["paladin\_epic\_hollowc"\] == "2" | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Kemik_Arulon.lua#L15) Anetal, compassionate, endeavors, valuable, daring, indeed · request, gratitude · variable • SummonItem ? #69953 |
| event\_say · 12>13>17 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("hail") → qglobals\["paladin\_epic\_hollowc"\] == "1" | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Kemik_Arulon.lua#L18) Anetal, Discord, Dranik, Hollows, passageway, received, friends, opening, reports · request, directions |
| event\_say · 12>13>19 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("hail") → otherwise | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Kemik_Arulon.lua#L20) Cough, Muramites, Discord, Wayfarers, However, Norrath, Curing, throughout, apologize, anything, everyday, mortally · directions, greeting, standing · variable |
| event\_trade · 30 | ? #69969 | [L31 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Kemik_Arulon.lua#L31) Kemik, Erollisi, blessing, goddess, prayer, beads, close • [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Kemik_Arulon.lua#L32) Praying, Anetal, Discord, Dranik, Hollows, passageway, received, sickness, friends, opening · request, directions, gratitude · variable • SummonItem ? #69969 • set\_global "paladin\_epic\_hollowc", "1", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03977

**Kiki Mischiefmaker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Kiki_Mischiefmaker.lua)

NPC candidates 280044

**Inputs** · hail / soup

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Kiki_Mischiefmaker.lua#L5) \[soup\] · Quite, creatures, marvelous, nowadays, careful, growing · warning, greeting, question |
| event\_say · 6 | e.message:findi("soup") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Kiki_Mischiefmaker.lua#L7) creatures, succulent, inedible, bruised, careful · request, warning |
| event\_trade · 13 | ? #54066 + ? #54066 + ? #54066 + ? #54066 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Kiki_Mischiefmaker.lua#L14) Marvelous, can't, book, copy, fine · gratitude • QuestReward ? #54067 · XP 12000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03971

**Kyv Heartpiercer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Kyv_Heartpiercer.lua)

NPC candidates 280075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Kyv_Heartpiercer.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I03978

**Larsaki** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Larsaki.lua)

NPC candidates 280072, 280042

**Inputs** · hail / materials / weaving

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") and player:HasItem(52125) | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Larsaki.lua#L4) surprise, notices, bundle, scales, carry • [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Larsaki.lua#L5) \[materials\] · Taelosia, centuries, composure, cragbeast, materials, practical · question |
| event\_say · 6 | e.message:findi("hail") and not player:HasItem(52125) | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Larsaki.lua#L7) extends, welcome, smiles · greeting • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Larsaki.lua#L8) \[weaving\] · Pleased, Stay, Wayfarers, makeshift, weaving, always, quaint, busy · variable |
| event\_say · 9 | e.message:findi("materials") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Larsaki.lua#L10) Splendid, Combine, Polished, Stonemite, Shells, Untainted, Spectral, Essences, Cragbeast, Queen's, Scales, container, materials, necessary · request · variable • SummonItem ? #52130 |
| event\_say · 12 | e.message:findi("weaving") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Larsaki.lua#L13) Among, While, generations, cragbeasts, decorative, seamstress, materials |
| event\_trade · 19 | ? #52132 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Larsaki.lua#L20) Wear, distinct, slightly, fashion, assist, finest · variable • QuestReward ? #52123 · XP 200000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03979

**Lienni** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lienni.lua)

NPC candidates 280071, 280041

**Inputs** · hail / repay / materials

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("hail") → player:HasItem(52125) | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lienni.lua#L6) \[materials\] · Unbelievable, absolutely, authentic, cragbeast, humongous, materials · question |
| event\_say · 4>7 | e.message:findi("hail") → otherwise | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lienni.lua#L8) \[repay\] · Feel, Wayfarers, Legion, Mata, Muram, direction, clutches, rescued, safety, peace · greeting |
| event\_say · 10 | e.message:findi("repay") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lienni.lua#L11) There's, decorative, discontent, seamstress, cragbeast, specialty |
| event\_say · 12 | e.message:findi("materials") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lienni.lua#L13) Combine, Pristine, Hynid, Manes, Untainted, Spectral, Essences, Cragbeast, Queen's, Scales, difficult, materials, shouldn't, yourself · request • SummonItem ? #52129 |
| event\_trade · 20 | ? #52131 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lienni.lua#L21) Wear, distinct, fashion, assist, finest, honor · variable • QuestReward ? #52124 · XP 200000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03980

**Lorri Stonesong** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lorri_Stonesong.lua)

NPC candidates 280046

**Inputs** · hail / siren hunting / menace / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lorri_Stonesong.lua#L5) \[siren hunting\] · Brotherhood, Feel, interested, wonderful, yourself, explore, hunting |
| event\_say · 6 | e.message:findi("siren hunting") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lorri_Stonesong.lua#L7) \[menace\] · Jaggedpine, Quite, exceptionally, discovered, performing, potameids, heinous |
| event\_say · 8 | e.message:findi("menace") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lorri_Stonesong.lua#L9) \[reward\] · perversions, inclined, yourself, certain, efforts · gratitude |
| event\_say · 10 | e.message:findi("reward") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lorri_Stonesong.lua#L11) efficiently, exterminate, undoubtedly, careful, habitat · request, gratitude, warning |
| event\_trade · 17 | ? #54090 + ? #54089 + ? #54088 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Lorri_Stonesong.lua#L18) promised, shield · gratitude • QuestReward ? #54091 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03972

**Madronoa** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Madronoa.lua)

NPC candidates 280066

**Inputs** · hail / wish to travel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Madronoa.lua#L6) \[wish to travel\] · Madronoa, Prayer, Grounds, Calling, While, However, Fragment, Sliver, High, Temple, Qvic, adventurers, preventing, geomantic · directions, greeting, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Madronoa.lua#L6) travel, wish · directions |
| event\_say · 7>15 | e.message:findi("wish to travel") → gm\_bypass or (player:HasZoneFlag(295) and tonumber(qglobals\["god\_qvic\_access"\]) \>= 2) | MovePC 295, -124, -651, -422, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03981

**Magus Releua** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Magus_Releua.lua)

NPC candidates 280060

**Inputs** · hail / nedaria / abysmal sea

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Magus_Releua.lua#L5) \[Nedaria Nedaria  /  Abysmal Sea Abysmal Sea\] · Nedaria, Landing, Queen, Thorns, Abysmal, Sea, Farstone, Speak, travel, magic, you'd, send, wish · directions · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Magus_Releua.lua#L5) Nedaria • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Magus_Releua.lua#L5) Abysmal, Sea |
| event\_say · 6 | e.message:findi("nedaria") | CastSpell 4580, player.ID |
| event\_say · 8 | e.message:findi("abysmal sea") | MovePC 279, 39, -150, 139.05, 180 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03982

**Misan Rostenan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Misan_Rostenan.lua)

NPC candidates 280045

**Inputs** · hail / paranormal research

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Misan_Rostenan.lua#L5) \[paranormal research\] · adventurous, interested, paranormal, research, wouldn't · greeting, question |
| event\_say · 6 | e.message:findi("paranormal research") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Misan_Rostenan.lua#L7) supernatural, extensive, religious, sightings, wonderful · request, question |
| event\_trade · 13 | ? #54064 + ? #54064 + ? #54064 + ? #54064 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Misan_Rostenan.lua#L14) Marvelous, can't, book, copy, fine · gratitude • QuestReward ? #54065 · XP 12000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03983

**Mudarik Aletipper** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Mudarik_Aletipper.lua)

NPC candidates 280028

**Inputs** · hail / Cragbeast Queen / remind / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Mudarik_Aletipper.lua#L5) \[Cragbeast Queen\] · Blast, Brell, Cragbeast, Queen, possessed, drinkin', mouthful, thought, dwarf · question · variable |
| event\_say · 6 | e.message:findi("Cragbeast Queen") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Mudarik_Aletipper.lua#L7) \[rewards\] · She's, Rumor, adventurers, appearance, carefully, explosion, knowingly · request, directions · variable |
| event\_say · 8 | e.message:findi("remind") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Mudarik_Aletipper.lua#L9) Reyna, Bunch, differently, balderdash, mysterious, understood, blabbin' |
| event\_say · 10>11 | e.message:findi("reward") → player:HasItem(52111) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Mudarik_Aletipper.lua#L12) Collected, Cragbeast, Queen's, Bile, That's, bio-lumee-nessence, nauseatin', specially, wretched, glowin' · question · variable |
| event\_say · 10>13 | e.message:findi("reward") → player:HasItem(52114) | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Mudarik_Aletipper.lua#L14) Brell, Cragbeast, Queen's, craftsmanship, jewelcrafter, replacement, jeweler's, shouldn't · directions |
| event\_say · 10>15 | e.message:findi("reward") → player:HasItem(52113) | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Mudarik_Aletipper.lua#L16) \[reminds me\] · What's, Cragbeast, Queen, Hmph, Maybe, Hrmph, recovered, reminds, almost, seein', shaped · question · variable |
| event\_say · 10>17 | e.message:findi("reward") → otherwise | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Mudarik_Aletipper.lua#L18) Nay, Cragbeast, anything, dwarf's, pulling, seeking, friend · hunt, gratitude, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03989

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/player.lua)

Empty file. No dialogue inferred.

## I03984

**Rhianna O-Mieden** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Rhianna_O-Mieden.lua)

NPC candidates 280047

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/Rhianna_O-Mieden.lua#L4) Ahoy, Watch, invaders, amongst, however, shelter, strange · directions, greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03990

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'druid\_1\_5' |

## I03991

**trenzar trap** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/trenzar_trap.lua)

NPC candidates 280083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 50, NPC.X + 50, NPC.Y - 50, NPC.Y + 50 |
| event\_enter · 7 | qglobals\["ranger\_epic"\] == "2" and qglobals\["ranger\_epic\_natimbi"\] == nil and player:HasItem(62844) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(280084) | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/trenzar_trap.lua#L8) Red, Dogwood, Seed, violently, moment, spirit, thrash, water • set\_global "ranger\_epic\_natimbi", "1", 2, "H2" • set\_timer "ranger\_epic\_depop", 30\*60\*1000 • load\_encounter 'ranger\_1\_5' • spawn2 Spiritbinder\_Trenzar · 280084, 0, 0, 1600, -490, 439, 431.2 • spawn2 a\_bound\_earth\_spirit · 280085, 0, 0, 1515, -455, 420.2, 468 • spawn2 a\_bound\_fire\_spirit · 280086, 0, 0, 1482, -478, 420.7, 494 |
| event\_timer · 19 | e.timer=="ranger\_epic\_depop" | stop\_timer "ranger\_epic\_depop" • depop\_all 280085 • depop\_all 280086 • depop\_all 280087 • depop\_all 280088 • depop\_all 280089 • depop\_all 280084 |

## I03973

**Whiahdi** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/natimbi/%2523Whiahdi.lua)

Empty file. No dialogue inferred.

