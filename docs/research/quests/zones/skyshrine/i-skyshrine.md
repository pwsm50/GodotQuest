# Skyshrine · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Guardian of the Shrine](#i06536) · [a kromzek spy](#i06589) · [Abudan Fe-Dhar](#i06537) · [Adwetram Fe-Dhar](#i06538) · [Anex](#i06539) · [Asteinnon Fe-Dhar](#i06540) · [Charayan the Crusader](#i06541) · [Commander Leuz](#i06542) · [Crendatha Fe-Dhar](#i06543) · [Elaend Fe-Dhar](#i06544) · [Eldriaks Fe-Dhar](#i06530) · [Evreth Menesez](#i06545) · [Fardonad Fe-Dhar](#i06546) · [Grendish the Crusader](#i06547) · [Grudash the Baker](#i06548) · [Guardian Elgoyr](#i06549) · [Guardian Olgax](#i06550) · [Iago Sabuela](#i06551) · [Jaylorx](#i06552) · [Jendavudd Fe-Dhar](#i06553) · [Jortreva the Crusader](#i06554) · [Jualicn](#i06555) · [Kerafyrm](#i06531) · [kerafyrm trigger](#i06535) · [Komawin Fe-Dhar](#i06556) · [Larquin Fe-Dhar](#i06557) · [Lawyla](#i06558) · [Liason Dolvak](#i06559) · [Lieutenant Milven](#i06560) · [Lord Yelinak](#i06561) · [Lothieder Fe-Dhar](#i06562) · [Mercutius Del Torre](#i06563) · [Nalelin Fe-Dhar](#i06564) · [Ocoenydd Fe-Dhar](#i06565) · [Oglard](#i06532) · [Oglard](#i06566) · [Onerind Fe-Dhar](#i06567) · [Pyrox](#i06568) · [Qynydd Fe-Dhar](#i06569) · [Ralgyn](#i06533) · [Roagar Far-Huin](#i06570) · [Ruru the Cook](#i06571) · [Sentry Drahs](#i06572) · [Sentry Emil](#i06573) · [Sentry Iglotn](#i06574) · [Sentry Kale](#i06575) · [Sentry Kaop](#i06576) · [Sentry Kcor](#i06577) · [Sentry Maof](#i06578) · [Sentry Nalox](#i06579) · [Sentry Rotiart](#i06580) · [Sentry Wegylx](#i06581) · [Sentry Zalgoty](#i06582) · [Suez](#i06583) · [Supreme Laochsmith Psorin](#i06534) · [Susarrak the Crusader](#i06584) · [Telnaq](#i06585) · [Torm Wenrar](#i06586) · [Umykith Fe-Dhar](#i06587) · [Ziglark Whisperwing](#i06588)

## I06536

**A Guardian of the Shrine** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/A_Guardian_of_the_Shrine.lua)

NPC candidates 114508

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 8 | e.signal == 66 | [L9 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/A_Guardian_of_the_Shrine.lua#L9) Sleeper, Time, Skyshrine, awakened, beware, remain, death, means · warning, conflict |

## I06589

**a kromzek spy** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/a_kromzek_spy.lua)

NPC candidates 114141

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/a_kromzek_spy.lua#L6) Kromzek, Kael, Drakkel, crushed, bones |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06537

**Abudan Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua)

NPC candidates 114593, 114268

**Inputs** · hail / i am a necromancer / undertake your tasks / cap / robe / sleeves / wristband / glove / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L11) malevolently, eyes • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L12) necromancers, themselves, practice, magicks, call · directions, question |
| event\_say · 14 | e.message:findi("i am a necromancer") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L15) Excellent, undertake, weakling, skills, sight, tasks · question |
| event\_say · 17 | e.message:findi("undertake your tasks") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L18) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 20 | e.message:findi("cap") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L21) tattered, crushed, receive, require, turban |
| event\_say · 23 | e.message:findi("robe") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L24) exquisite, emeralds, exchange, pristine, tattered |
| event\_say · 26 | e.message:findi("sleeves") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L27) tattered, durable, sleeves, flawed, fetch · request |
| event\_say · 29 | e.message:findi("wristband") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L30) sapphires, wristband, crafting, requires, tattered · request |
| event\_say · 32 | e.message:findi("glove") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L33) tattered, crushed, gloves, return, three · request, directions |
| event\_say · 35 | e.message:findi("leggings") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L36) pantaloons, leggings, nephrite, provided, tattered |
| event\_say · 38 | e.message:findi("boots") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L39) jaundice, tattered, crushed, receipt, supple |
| event\_trade · 44 | Tattered Silk Turban #24982 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L45) done • SummonItem Rotting Crown #31161 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 51 | Tattered Silk Robe #24977 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L52) done • SummonItem Rotting Robe #31162 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 58 | Tattered Silk Sleeves #24979 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L59) done • SummonItem Rotting Sleeves #31163 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 65 | Tattered Silk Wristband #24981 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L66 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L66) done • SummonItem Rotting Wristguard #31164 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 72 | Tattered Silk Gloves #24983 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L73) done • SummonItem Rotting Gloves #31165 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 79 | Tattered Silk Pantaloons #24978 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L80 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L80) done • SummonItem Rotting Trousers #31166 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 86 | Tattered Silk Boots #24980 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L87 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Abudan_Fe-Dhar.lua#L87) done • SummonItem Rotting Boots #31167 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06538

**Adwetram Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua)

NPC candidates 114594, 114267

**Inputs** · hail / i wish to partake of your quests / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L11) paladins, knights, partake, called, quests · directions, question |
| event\_say · 13 | e.message:findi("i wish to partake of your quests") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L14) Excellent, breastplate, components, armplates, gauntlets, honorable · request, gratitude |
| event\_say · 16 | e.message:findi("helm") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L17) unadorned, crushed, require, helmet, pieces · request |
| event\_say · 19 | e.message:findi("breastplate") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L20) breastplate, unadorned, diamonds, flawless, protects · request |
| event\_say · 22 | e.message:findi("armplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L23) armplates, unadorned, vambraces, emeralds, receive · question |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L26) Bracers, Retrieve, components, unadorned, emeralds, crushed, bracer · request, question |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L29) Mighty, gauntlets, unadorned, crushed, greater, require |
| event\_say · 31 | e.message:findi("greaves") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L32) Sturdy, Gather, sapphires, unadorned, leggings, greaves, pillars · request |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L35) unadorned, brought, crushed, marble, pieces |
| event\_trade · 40 | Unadorned Plate Helmet #24961 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L41) done • SummonItem Scaled Knight's Helm #31119 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 47 | Unadorned Breastplate #24956 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L48) done • SummonItem Scaled Knight's Breastplate #31120 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 54 | Unadorned Plate Vambraces #24958 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L55) done • SummonItem Scaled Knight's Vambraces #31121 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Unadorned Plate Bracer #24960 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L62) done • SummonItem Scaled Knight's Bracer #31122 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Unadorned Plate Gauntlets #24962 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L69) done • SummonItem Scaled Knight's Gauntlets #31123 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Unadorned Plate Greaves #24957 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L76) done • SummonItem Scaled Knight's Greaves #31124 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Unadorned Plate Boots #24959 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Adwetram_Fe-Dhar.lua#L83) done • SummonItem Scaled Knight's Boots #31125 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06539

**Anex** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Anex.lua)

NPC candidates 114524

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Anex.lua#L7) Rumor, intelligence, careful, gotten, cubes, kind · warning, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06540

**Asteinnon Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua)

NPC candidates 114263, 114595

**Inputs** · hail / armor / coif / breastplate / sleeves / bracer / gauntlet / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L11) speaks, deep, tone • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L12) protection, shaman, armor, speak, world · greeting |
| event\_say · 14 | e.message:findi("armor") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L15) breastplate, components, gauntlets, leggings, bracers · directions |
| event\_say · 17 | e.message:findi("coif") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L18) comprised, sapphires, unadorned, crushed, waiting |
| event\_say · 20 | e.message:findi("breastplate") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L21) breastplate, components, unadorned, retrieve, granted · request |
| event\_say · 23 | e.message:findi("sleeves") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L24) Sleeves, Complete, unadorned, jaundice, receipt, simple, chain |
| event\_say · 26 | e.message:findi("bracer") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L27) acquisition, unadorned, crushed, require, bracer |
| event\_say · 29 | e.message:findi("gauntlet") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L30) gauntlets, unadorned, complete, crushed, require |
| event\_say · 32 | e.message:findi("leggings") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L33) sapphires, unadorned, leggings, chipped, provide · request, directions, question |
| event\_say · 35 | e.message:findi("boots") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L36) unadorned, emeralds, crushed, receipt, boots |
| event\_trade · 41 | Unadorned Chain Coif #24968 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L42) done • SummonItem Wolf Caller's Helm #31105 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 48 | Unadorned Chain Tunic #24963 + Black Marble #25805 + Black Marble #25805 + Black Marble #25805 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L49) done • SummonItem Wolf Caller's Breastplate #31106 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 55 | Unadorned Chain Sleeves #24965 + Jaundice Gem #25815 + Jaundice Gem #25815 + Jaundice Gem #25815 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L56) done • SummonItem Wolf Caller's Vambraces #31107 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 62 | Unadorned Chain Bracer #24967 + Crushed Opal #25836 + Crushed Opal #25836 + Crushed Opal #25836 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L63) done • SummonItem Wolf Caller's Bracer #31108 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 69 | Unadorned Chain Gauntlets #24969 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 | [L70 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L70) done • SummonItem Wolf Caller's Gauntlets #31109 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 76 | Unadorned Chain Leggings #24964 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L77) done • SummonItem Wolf Caller's Greaves #31110 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 83 | Unadorned Chain Boots #24966 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Asteinnon_Fe-Dhar.lua#L84) done • SummonItem Wolf Caller's Boots #31111 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06541

**Charayan the Crusader** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Charayan_the_Crusader.lua)

Empty file. No dialogue inferred.

## I06542

**Commander Leuz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Commander_Leuz.lua)

NPC candidates 114410, 114227

**Inputs** · hail / task \| accept / accept

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Commander_Leuz.lua#L10) Skyshrine, Lord, Yelinak, commander, certain, joining, militia, noticed · greeting |
| event\_say · 11 | e.message:findi("task") and not e.message:findi("accept") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Commander_Leuz.lua#L12) communicate, information, wastelands, beginning, wandering · request, directions |
| event\_say · 13 | e.message:findi("accept") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Commander_Leuz.lua#L14) Strength, wastelands, western, haste, scout, tools · directions • SummonItem Scout Tools #29683 |
| event\_trade · 20 | Scout Report #29688 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Commander_Leuz.lua#L21) definitely, researched, artifact, object, report · gratitude • Faction Claws of Veeshan #430 20 • Faction Yelinak #436 5 • Faction Kromzek #448 -20 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06543

**Crendatha Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua)

NPC candidates 114609, 114265

**Inputs** · hail / you have my services / coif / breastplate / armplate / bracer / gauntlet / greaves \| leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L11) components, cutthroat, services, brought, certain · gratitude, question |
| event\_say · 13 | e.message:findi("you have my services") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L14) Excellent, skullduggery, breastplate, armplates, gauntlets, business · directions, trade |
| event\_say · 16 | e.message:findi("coif") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L17) unadorned, services, suitable, crushed, pieces · request |
| event\_say · 19 | e.message:findi("breastplate") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L20) breastplate, unadorned, crafting, diamonds, flawless · directions |
| event\_say · 22 | e.message:findi("armplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L23) armplates, unadorned, emeralds, require, sleeves · request |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L26) unadorned, emeralds, crushed, require, bracer · gratitude |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L29) gauntlets, unadorned, crushed, reward, chain · gratitude |
| event\_say · 31 | e.message:findi("greaves") or e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L32) sapphires, unadorned, complete, leggings, require |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L35) unadorned, crushed, marble, pieces, black · request |
| event\_trade · 40 | Unadorned Chain Coif #24968 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L41) done • SummonItem Shadow Crown #31126 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 47 | Unadorned Chain Tunic #24963 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L48) done • SummonItem Shadow Chestguard #31127 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 54 | Unadorned Chain Sleeves #24965 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L55) done • SummonItem Shadow Vambraces #31128 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Unadorned Chain Bracer #24967 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L62) done • SummonItem Shadow Bracer #31129 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Unadorned Chain Gauntlets #24969 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L69) done • SummonItem Shadow Gauntlets #31130 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Unadorned Chain Leggings #24964 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L76) done • SummonItem Shadow Greaves #31131 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Unadorned Chain Boots #24966 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Crendatha_Fe-Dhar.lua#L83) done • SummonItem Shadow Boots #31132 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06544

**Elaend Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua)

NPC candidates 114261, 114610

**Inputs** · hail / i am a wizard / undertake your tasks / cap / robe / sleeves / wristband / glove / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L11) yourself, manling, wizard, calls, call · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a wizard") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L14) Excellent, undertake, skills, sight, tasks · question |
| event\_say · 16 | e.message:findi("undertake your tasks") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L17) wristbands, challenge, completed, leggings, sleeves |
| event\_say · 19 | e.message:findi("cap") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L20) tattered, crushed, receive, require, turban |
| event\_say · 22 | e.message:findi("robe") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L23) exquisite, emeralds, exchange, pristine, tattered |
| event\_say · 25 | e.message:findi("sleeves") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L26) tattered, durable, sleeves, flawed, fetch · request |
| event\_say · 28 | e.message:findi("wristband") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L29) sapphires, wristband, crafting, requires, tattered · request |
| event\_say · 31 | e.message:findi("glove") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L32) tattered, crushed, gloves, return, three · request, directions |
| event\_say · 34 | e.message:findi("leggings") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L35) pantaloons, leggings, nephrite, provided, tattered |
| event\_say · 37 | e.message:findi("boots") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L38) jaundice, tattered, crushed, receipt, supple |
| event\_trade · 43 | Tattered Silk Turban #24982 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L44) done • SummonItem Icicle Circlet #31154 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 50 | Tattered Silk Robe #24977 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L51) done • SummonItem Robe of Icicles #31155 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 57 | Tattered Silk Sleeves #24979 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L58) done • SummonItem Icicle Sleeves #31156 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 64 | Tattered Silk Wristband #24981 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L65) done • SummonItem Icicle Bracelet #31157 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 71 | Tattered Silk Gloves #24983 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L72) done • SummonItem Icicle Gloves #31158 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 78 | Tattered Silk Pantaloons #24978 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L79) done • SummonItem Icicle Pantaloons #31159 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 85 | Tattered Silk Boots #24980 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Elaend_Fe-Dhar.lua#L86) done • SummonItem Icicle Boots #31160 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06530

**Eldriaks Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua)

NPC candidates 114611, 114000

**Inputs** · hail / not a master smith / am a master smith / make the shaft / make the fitting / make the hilt / chronium / make the blade / craftsman / mandala / place / awaken

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L5) Hmmm, current, moments, mutters, studies, intent · question |
| event\_say · 3>6 | player:GetFaction(NPC) \< 2 → e.message:findi("not a master smith") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L7) master, return, weapon, forge, learn · request · variable |
| event\_say · 3>8 | player:GetFaction(NPC) \< 2 → e.message:findi("am a master smith") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L9) Naginata, Special, complicated, constructed, proficient, abilities, construct • SummonItem The Blade #18282 |
| event\_say · 3>11 | player:GetFaction(NPC) \< 2 → e.message:findi("make the shaft") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L12) Ring, Scale, Kunark, bronzewood, sufficient, continent, knowledge, withstand · directions |
| event\_say · 3>13 | player:GetFaction(NPC) \< 2 → e.message:findi("make the fitting") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L14) important, partially, possesion, fittings, discuss |
| event\_say · 3>15 | player:GetFaction(NPC) \< 2 → e.message:findi("make the hilt") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L16) Kromzek, blood-thirsty, destroying, enchanment, seperately, craftsman · directions, conflict |
| event\_say · 3>17 | player:GetFaction(NPC) \< 2 → e.message:findi("chronium") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L18) Chronium, Rallos, Zek, Kromzek, Kael, Drakkel, Forging, Heat, Hammer, Flask, Water, priests, temples, higher · directions |
| event\_say · 3>19 | player:GetFaction(NPC) \< 2 → e.message:findi("make the blade") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L20) First, Long, Veeshan, instructions, difficult, melting, mundane, follow |
| event\_say · 3>21 | player:GetFaction(NPC) \< 2 → e.message:findi("craftsman") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L22) Since, specifically, adventurer, craftsman, chronium, creating · directions |
| event\_say · 3>23 | player:GetFaction(NPC) \< 2 → e.message:findi("mandala") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L24) You'll, Garzicor, enchantment, craftsman, chronium, powerful, correct · directions |
| event\_say · 3>25 | player:GetFaction(NPC) \< 2 → e.message:findi("place") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L26) Ring, Scale, Sarnak, Iksar, Whoever, Tsuba, Blade, Shaft, recording, restrain, returned, sentient, created · request |
| event\_say · 3>27 | player:GetFaction(NPC) \< 2 → e.message:findi("awaken") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L28) First, Hopefully, Kromzek, Ethereal, Bladed, Naginata, represented, phylactery, assembled, existence, vengeance · request, hunt, directions, conflict |
| event\_trade · 36 | Dragon Crafted Urn #2053 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L37) Hmm, What's, Garzicor, constructed, construct, vengeance, murdered, nameless · question · variable • QuestReward Sanctified bone dust #2054 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | player:GetFaction(NPC) \< 2 and Finished Tsuba #2055 + Bronzewood Staff #1868 + Finished Naginata Blade #2056 | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L40) Excellent, Wyvern, Garzicor's, craftsmanship, together, fitings, remains, awaken · conflict • SummonItem Assembled Naginata #2426 • SummonItem Vial of Kromzek blood #2063 |
| event\_trade · 43 | player:GetFaction(NPC) \< 2 and Ethereal Bladed Naginata #1728 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L44) Garzicor's, Naginata, Kromzek, However, sorcerous, succeeded, vengeance, against, earring · request, standing · variable • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 2 • Faction Kromzek #448 -5 • QuestReward Ethereal Bladed Naginata #2097 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 49 | player:GetFaction(NPC) \< 2 and Ethereal Bladed Naginata #2097 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L50) Tis, Wear, earring, wielded, weapon, maker • QuestReward Sanctum Guardian's Earring #2065 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 52 | player:GetFaction(NPC) \< 2 and Sanctum Guardian's Earring #2065 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Eldriaks_Fe-Dhar.lua#L53) prefer, serve, ring · question · variable • QuestReward Pitted Iron Ring #2064 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06545

**Evreth Menesez** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Evreth_Menesez.lua)

Empty file. No dialogue inferred.

## I06546

**Fardonad Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua)

NPC candidates 114612, 114273

**Inputs** · hail / i wish your aid / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L11) conviction, potential, devotion, calling, cleric · greeting, question |
| event\_say · 13 | e.message:findi("i wish your aid") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L14) breastplate, armplates, gauntlets, achieved, rewarded |
| event\_say · 16 | e.message:findi("helm") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L17) unadorned, sapphire, crushed, helmet, pieces · directions |
| event\_say · 19 | e.message:findi("breastplate") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L20) breastplate, unadorned, protects, marble, pieces |
| event\_say · 22 | e.message:findi("armplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L23) yourselves, difficult, unadorned, vambraces, jaundice · request, directions, gratitude |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L26) acquisition, unadorned, faithful, bracers, crushed |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L29) gauntlets, unadorned, crushed, reward, rubies · gratitude |
| event\_say · 31 | e.message:findi("greaves") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L32) sapphires, unadorned, acquire, chipped, greaves · request |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L35) unadorned, emeralds, crushed, needed, boots |
| event\_trade · 40 | Unadorned Plate Helmet #24961 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L41) done • SummonItem Akkirus' Crown of the Risen #31140 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 47 | Unadorned Breastplate #24956 + Black Marble #25805 + Black Marble #25805 + Black Marble #25805 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L48) done • SummonItem Akkirus' Chestplate of the Risen #31141 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 54 | Unadorned Plate Vambraces #24958 + Jaundice Gem #25815 + Jaundice Gem #25815 + Jaundice Gem #25815 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L55) done • SummonItem Akkirus' Vambraces of the Risen #31142 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Unadorned Plate Bracer #24960 + Crushed Opal #25836 + Crushed Opal #25836 + Crushed Opal #25836 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L62) done • SummonItem Akkirus' Bracelet of the Risen #31143 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Unadorned Plate Gauntlets #24962 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L69) done • SummonItem Akkirus' Gauntlets of the Risen #31144 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Unadorned Plate Greaves #24957 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L76) done • SummonItem Akkirus' Greaves of the Risen #31145 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Unadorned Plate Boots #24959 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Fardonad_Fe-Dhar.lua#L83) done • SummonItem Akkirus' Boots of the Risen #31146 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06547

**Grendish the Crusader** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Grendish_the_Crusader.lua)

Empty file. No dialogue inferred.

## I06548

**Grudash the Baker** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Grudash_the_Baker.lua)

NPC candidates 114467

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 10 | e.signal == 2 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Grudash_the_Baker.lua#L11) Ruru, delusional, friend, ignore • signal Ruru\_the\_Cook · 114496, 3, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06549

**Guardian Elgoyr** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Guardian_Elgoyr.lua)

NPC candidates 114431

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Guardian_Elgoyr.lua#L7) Kin, created, protect, always, attack, shrine · conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06550

**Guardian Olgax** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Guardian_Olgax.lua)

NPC candidates 114550

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Guardian_Olgax.lua#L7) places, alone, leave, likes · directions, standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06551

**Iago Sabuela** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Iago_Sabuela.lua)

Empty file. No dialogue inferred.

## I06552

**Jaylorx** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jaylorx.lua)

NPC candidates 114497

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jaylorx.lua#L7) Watch, Yelinak, keeps, small, water, fish · warning |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06553

**Jendavudd Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua)

NPC candidates 114262, 114613

**Inputs** · hail / i am a warrior / life is a series of battles / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L11) powerful, service, warrior, leave, seek · directions, greeting, standing |
| event\_say · 13 | e.message:findi("i am a warrior") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L14) Excellent, Life, ferocity, strength, battles, admire, series · question |
| event\_say · 16 | e.message:findi("life is a series of battles") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L17) Instead, breastplate, handsomely, armplates, gauntlets, retrieve · hunt, gratitude |
| event\_say · 19 | e.message:findi("helm") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L20) unadorned, crushed, require, helmet, pieces · request |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L23) breastplate, discipline, unadorned, diamonds, flawless · request |
| event\_say · 25 | e.message:findi("armplate") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L26) throughout, armplates, unadorned, vambraces, emeralds · question |
| event\_say · 28 | e.message:findi("bracer") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L29) Bracers, Retrieve, components, unadorned, emeralds, crushed, mighty · request, question |
| event\_say · 31 | e.message:findi("gauntlet") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L32) Mighty, obliterating, gauntlets, unadorned, crushed, require · question |
| event\_say · 34 | e.message:findi("greaves") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L35) Strength, Gather, advantage, important, sapphires, unadorned, leggings · request, question |
| event\_say · 37 | e.message:findi("boots") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L38) unadorned, crushed, gotten, marble, pieces |
| event\_trade · 43 | Unadorned Plate Helmet #24961 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L44) done • SummonItem Crown of the Myrmidon #31182 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 50 | Unadorned Breastplate #24956 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L51) done • SummonItem Breastplate of the Myrmidon #31183 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 57 | Unadorned Plate Vambraces #24958 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L58) done • SummonItem Vambraces of the Myrmidon #31184 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 64 | Unadorned Plate Bracer #24960 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L65) done • SummonItem Bracer of the Myrmidon #31185 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 71 | Unadorned Plate Gauntlets #24962 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L72) done • SummonItem Gauntlets of the Myrmidon #31186 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 78 | Unadorned Plate Greaves #24957 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L79) done • SummonItem Greaves of the Myrmidon #31187 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 85 | Unadorned Plate Boots #24959 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jendavudd_Fe-Dhar.lua#L86) done • SummonItem Boots of the Myrmidon #31188 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06554

**Jortreva the Crusader** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jortreva_the_Crusader.lua)

Empty file. No dialogue inferred.

## I06555

**Jualicn** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jualicn.lua)

NPC candidates 114004, 114614

**Inputs** · hail / teachings of relinar / treasure / descendants of relinar / ready to receive the lexicon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jualicn.lua#L10) chambers, trusted, brings, unless, today · greeting, question · variable |
| event\_say · 11 | e.message:findi("teachings of relinar") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jualicn.lua#L12) \[descendants of Relinar / treasure\] · Relinar, However, descendants, descendant, teachings, wasteland, blessing · request, directions |
| event\_say · 13 | e.message:findi("treasure") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jualicn.lua#L14) Lawyla, descendants, admittance, truthful, ancient, believe · request, standing • SummonItem Jualicn's Token #1908 |
| event\_say · 16 | e.message:findi("descendants of relinar") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jualicn.lua#L17) \[ready to receive the lexicon\] · Another, Excellent, Lexicon, Relinar, constructing, belongings, remembered, necessary, rearrange · request, question · variable |
| event\_say · 18 | e.message:findi("ready to receive the lexicon") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Jualicn.lua#L19) \[problems / with Kromzek spies\] · Combine, Relinar, Lawyla, Kromzek, teachings, problems, required, lexicon, having • SummonItem Lexicon of Relinar #17061 |

## I06531

**Kerafyrm** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Kerafyrm.lua)

Empty file. No dialogue inferred.

## I06535

**kerafyrm trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523kerafyrm_trigger.lua)

Empty file. No dialogue inferred.

## I06556

**Komawin Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua)

NPC candidates 114269, 114615

**Inputs** · hail / i am a monk / cap / tunic / sleeves / bracer / gloves / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L11) monkhood, yourself, chosen, call, path · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a monk") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L14) admirable, constant, leggings, physical, training |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L17) exceptional, unadorned, crushed, leather, quality · request |
| event\_say · 19 | e.message:findi("tunic") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L20) Solid, mountains, unadorned, diamonds, flawless, imposing |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L23) unadorned, emeralds, against, leather, sleeves · request |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L26) unadorned, bracelet, emeralds, crushed, leather · request, gratitude |
| event\_say · 28 | e.message:findi("gloves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L29) Subtle, everflowing, unadorned, complete, crushed, howling |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L32) Furnish, sapphires, unadorned, leggings, shelters, howling |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L35) Acquire, protection, unadorned, swiftest, crushed, leather |
| event\_trade · 40 | Unadorned Leather Cap #24975 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L41) done • SummonItem White Lotus Headband #31189 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 47 | Unadorned Leather Tunic #24970 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L48) done • SummonItem White Lotus Chest Wraps #31190 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 54 | Unadorned Leather Sleeves #24972 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L55) done • SummonItem White Lotus Arm Wraps #31191 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Unadorned Leather Bracelet #24974 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L62) done • SummonItem White Lotus Wrist Wraps #31192 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Unadorned Leather Gloves #24976 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L69) done • SummonItem Fist of the White Lotus #31193 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Unadorned Leather Leggings #24971 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L76) done • SummonItem White Lotus Pants #31194 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Unadorned Leather Boots #24973 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Komawin_Fe-Dhar.lua#L83) done • SummonItem White Lotus Slippers #31195 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06557

**Larquin Fe-Dhar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Larquin_Fe-Dhar.lua)

Empty file. No dialogue inferred.

## I06558

**Lawyla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lawyla.lua)

NPC candidates 114006, 114617

**Inputs** · hail / study the art of sorcery / wish to avenge hsagra / wish to prove my allegiance \| wish to prove your allegiance / lorekeeper / kromzek spies \| problems

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lawyla.lua#L10) \[study the art of sorcery\] · congratulate, appearance, adventure, obviously, traveled · greeting, question · variable |
| event\_say · 11 | e.message:findi("study the art of sorcery") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lawyla.lua#L12) \[wish to avenge Hsagra\] · Hsagra, Kromzek, Porlos, Unfortunately, Giants, Yelinak, King, Tormax, discovered, interested, extremely, powerful, terrible · hunt, question |
| event\_say · 13 | e.message:findi("wish to avenge hsagra") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lawyla.lua#L14) \[wish to prove your allegiance\] · Kromzek, allegiance, accompany, dangerous, educating, existence · directions, question |
| event\_say · 15 | e.message:findi("wish to prove my allegiance") or e.message:findi("wish to prove your allegiance") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lawyla.lua#L16) \[lorekeeper\] · Kromzek, First, Relinar, individually, lorekeeper, recreating, necessary, teachings · directions |
| event\_say · 17 | e.message:findi("lorekeeper") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lawyla.lua#L18) Jualicn, Ask, Relinar, Hsagra, Until, Kromzek, annihilation, rediscovered, discussion, acquiring, teachings · directions |
| event\_say · 19 | e.message:findi("kromzek spies") or e.message:findi("problems") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lawyla.lua#L20) Jualicn, Kromzek, Relinar, Hsagra, Helssen, components, creatures, necessary, teachings, treasures · request, hunt, greeting, standing · variable |
| event\_trade · 25 | Head of a Kromzek Spy #1897 + Teachings of Relinar #1898 + Scale of Hsagra #1899 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lawyla.lua#L26) Kin, Hsagra, Yelinak's, determination, assisting, commended, tormented, farewell · gratitude, greeting · variable • Faction Claws of Veeshan #430 100 • Faction Yelinak #436 100 • Faction Kromzek #448 -100 • AddEXP 1000 • SummonItem Spell: Hsagra's Wrath #19470 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06559

**Liason Dolvak** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Liason_Dolvak.lua)

Empty file. No dialogue inferred.

## I06560

**Lieutenant Milven** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua)

NPC candidates 114414, 114232

**Inputs** · hail / rampant problems / mission / assignment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L12) \[rampant problems\] · Hmm, functional, problems, replaced, sentries, another · question · variable |
| event\_say · 13 | e.message:findi("rampant problems") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L14) \[mission\] · Though, engagement, fortifying, outsiders, complete, position · standing, question |
| event\_say · 15 | e.message:findi("mission") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L16) You're, steel-plated, eliminated, recognize, strafing, looking · request, directions |
| event\_say · 17 | e.message:findi("assignment") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L18) While, Storm, Giant, Frost, indestructible, warriors, believe, helmets, strikes · request |
| event\_trade · 23 | Giant Warrior Helmet #29062 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L24) \[assignment\] · assignment, interested, continue, against, another · request, hunt, gratitude · variable • Faction Claws of Veeshan #430 15 • Faction Yelinak #436 3 • Faction Kromzek #448 -7 • AddEXP 10000 |
| event\_trade · 29 | Storm Giant Toes #29124 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L30) chuckles, giants, looks, toes • [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L31) appreciate, endeavors, becoming, continue, yourself · gratitude • [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L32) gives, grin, work • Faction Claws of Veeshan #430 7 • Faction Yelinak #436 1 • Faction Kromzek #448 -3 • AddMoneyToPP 14, 10, 14, 4, true • AddEXP 10000 |
| event\_trade · 38 | Frost Giant Toes #29125 | [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L39) chuckles, giants, looks, toes • [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L40) appreciate, endeavors, becoming, continue, yourself · gratitude • [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lieutenant_Milven.lua#L41) gives, grin, work • Faction Claws of Veeshan #430 7 • Faction Yelinak #436 1 • Faction Kromzek #448 -3 • AddMoneyToPP 14, 10, 14, 4, true • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06561

**Lord Yelinak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lord_Yelinak.lua)

NPC candidates 114618, 114106

**Inputs** · hail / i wish to prove my worth / treasure

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lord_Yelinak.lua#L10) Word, destructive, intentions, challenge, honorable, interest · greeting, standing, question |
| event\_say · 11 | e.message:findi("i wish to prove my worth") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lord_Yelinak.lua#L12) Storm, King, Tormax, Kael, Veeshan, disgraces, children, vileness, actions, balance · request, directions |
| event\_say · 13 | e.message:findi("treasure") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lord_Yelinak.lua#L14) Back, Although, imperceptible, enchanted, evolution, feathered, relatives · request, directions, standing |
| event\_trade · 19 | King Tormax's Head #30516 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lord_Yelinak.lua#L20) King, Tormax, Yelinak, Obviously, Finally, descendent, colossal, ancient, console, intense · conflict • [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lord_Yelinak.lua#L21) \[treasure\] · Nevertheless, all-encompassing, grandfathers, despicable, completed, gratitude · gratitude • SummonItem Clawed Griffin Sword #29647 • Faction Claws of Veeshan #430 50 • Faction Yelinak #436 50 • Faction King Tormax #429 -25 |
| event\_trade · 26 | Clawed Griffin Sword #29647 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lord_Yelinak.lua#L27) Tormaxs, enchantment, fashioned, gathered, powerful, casters • SummonItem White Dragonscale Boots #29645 |
| event\_trade · 29 | White Dragonscale Boots #29645 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lord_Yelinak.lua#L30) protection, enchanted, created, fragile, priests • SummonItem White Dragon Helm #29648 |
| event\_trade · 32 | White Dragon Helm #29648 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lord_Yelinak.lua#L33) Back, Although, imperceptible, enchanted, evolution, feathered, relatives · request, directions, standing • SummonItem Clawed Griffin Sword #29647 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06562

**Lothieder Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua)

NPC candidates 114271, 114619

**Inputs** · hail / i am an enchanter / cap / robe / sleeves / wristband / glove / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L11) enchanters, themselves, call, seek · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am an enchanter") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L14) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L17) tattered, crushed, receive, require, turban |
| event\_say · 19 | e.message:findi("robe") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L20) exquisite, emeralds, exchange, pristine, tattered |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L23) tattered, durable, sleeves, flawed, fetch · request |
| event\_say · 25 | e.message:findi("wristband") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L26) sapphires, wristband, crafting, requires, tattered · request |
| event\_say · 28 | e.message:findi("glove") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L29) tattered, crushed, gloves, return, three · request, directions |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L32) pantaloons, leggings, nephrite, provided, tattered |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L35) jaundice, tattered, crushed, receipt, supple |
| event\_trade · 40 | Tattered Silk Turban #24982 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L41) done • SummonItem Illusionist's Headband #31175 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 47 | Tattered Silk Robe #24977 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L48) done • SummonItem Illusionist's Robe #31176 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 54 | Tattered Silk Sleeves #24979 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L55) done • SummonItem Illusionist's Sleeves #31177 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Tattered Silk Wristband #24981 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L62) done • SummonItem Illusionist's Wristguard #31178 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Tattered Silk Gloves #24983 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L69) done • SummonItem Illusionist's Gloves #31179 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Tattered Silk Pantaloons #24978 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L76) done • SummonItem Illusionist's Pantaloons #31180 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Tattered Silk Boots #24980 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Lothieder_Fe-Dhar.lua#L83) done • SummonItem Illusionist's Slippers #31181 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06563

**Mercutius Del Torre** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Mercutius_Del_Torre.lua)

Empty file. No dialogue inferred.

## I06564

**Nalelin Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua)

NPC candidates 114620, 114266

**Inputs** · hail / submit to your will / coif / breastplate / sleeves / bracer / gauntlet / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L11) protecting, stronger, forests, become, ranger · directions, greeting, question |
| event\_say · 13 | e.message:findi("submit to your will") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L14) Nature's, breastplate, gauntlets, leggings, struggle, woodland |
| event\_say · 16 | e.message:findi("coif") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L17) unadorned, elements, precious, crushed, protect |
| event\_say · 19 | e.message:findi("breastplate") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L20) Even, breastplate, components, protection, unadorned, diamonds · request |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L23) diligence, unadorned, emeralds, require, sleeves |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L26) unadorned, bracelet, emeralds, forearms, crushed · request |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L29) gauntlets, unadorned, crushed, chain, grant · request |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L32) continues, sapphires, unadorned, leggings, struggle · request, directions, question |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L35) unadorned, crushed, require, marble, pieces |
| event\_trade · 40 | Unadorned Chain Coif #24968 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L41) done • SummonItem Golden Leaf Helm #31112 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 47 | Unadorned Chain Tunic #24963 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L48) done • SummonItem Golden Leaf Breastplate #31113 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 54 | Unadorned Chain Sleeves #24965 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L55) done • SummonItem Golden Leaf Vambraces #31114 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Unadorned Chain Bracer #24967 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L62) done • SummonItem Golden Leaf Bracer #31115 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Unadorned Chain Gauntlets #24969 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L69) done • SummonItem Golden Leaf Gauntlets #31116 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Unadorned Chain Leggings #24964 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L76) done • SummonItem Golden Leaf Greaves #31117 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Unadorned Chain Boots #24966 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Nalelin_Fe-Dhar.lua#L83) done • SummonItem Golden Leaf Boots #31118 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06565

**Ocoenydd Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua)

NPC candidates 114270, 114621

**Inputs** · hail / i am a magician / cap / robe / sleeves / wristband / glove / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L11) themselves, magicians, magician, little, call · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a magician") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L14) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L17) tattered, crushed, receive, require, turban |
| event\_say · 19 | e.message:findi("robe") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L20) exquisite, emeralds, exchange, pristine, tattered |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L23) tattered, durable, sleeves, flawed, fetch · request |
| event\_say · 25 | e.message:findi("wristband") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L26) sapphires, wristband, crafting, requires, tattered · request |
| event\_say · 28 | e.message:findi("glove") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L29) tattered, crushed, gloves, return, three · request, directions |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L32) pantaloons, leggings, nephrite, provided, tattered |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L35) jaundice, tattered, crushed, receipt, supple |
| event\_trade · 40 | Tattered Silk Turban #24982 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L41) done • SummonItem Prestidigitator's Headband #31168 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 47 | Tattered Silk Robe #24977 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L48) done • SummonItem Prestidigitator's Robe #31169 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 54 | Tattered Silk Sleeves #24979 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L55) done • SummonItem Prestidigitator's Sleeves #31170 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Tattered Silk Wristband #24981 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L62) done • SummonItem Prestidigitator's Wristband #31171 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Tattered Silk Gloves #24983 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L69) done • SummonItem Prestidigitator's Gloves #31172 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Tattered Silk Pantaloons #24978 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L76) done • SummonItem Prestidigitator's Trousers #31173 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Tattered Silk Boots #24980 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ocoenydd_Fe-Dhar.lua#L83) done • SummonItem Prestidigitator's Boots #31174 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06532

**Oglard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua)

NPC candidates 114001

**Inputs** · hail / thank you / no I have not / yes I have / help / who are the one / comrade / his name / returned / will investigate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L5) provided, ancient, passage, sanctum, service · greeting · variable |
| event\_say · 3>6 | player:GetFaction(NPC) \< 2 → e.message:findi("thank you") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L7) Quite, Oglard's, impressed, judgement, creature, nobility, suddenly · question · variable |
| event\_say · 3>8 | player:GetFaction(NPC) \< 2 → e.message:findi("no I have not") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L9) Hmmm, information, brighter, quickly, travels, wurm's · gratitude • Faction Claws of Veeshan #430 -200 |
| event\_say · 3>11 | player:GetFaction(NPC) \< 2 → e.message:findi("yes I have") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L12) Dragons, carefully, beliefs, earlier, studies, battle |
| event\_say · 3>13 | player:GetFaction(NPC) \< 2 → e.message:findi("help") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L14) Dragon, Veeshan, Even, preperation, corporeal, greatest, however, spirits · conflict |
| event\_say · 3>15 | player:GetFaction(NPC) \< 2 → e.message:findi("who are the one") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L16) Dragon, transcend, befallen, comrades, confined, greatest |
| event\_say · 3>17 | player:GetFaction(NPC) \< 2 → e.message:findi("comrade") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L18) Dragon, Ring, Scale, Without, bloodline, centuries, eternally, helpless, memories · gratitude |
| event\_say · 3>19 | player:GetFaction(NPC) \< 2 → e.message:findi("his name") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L20) Unfortunately, 2, Lord, Yelinak, Apparently, continent, libraries, surprised, tormented, possible · directions, conflict |
| event\_say · 3>21 | player:GetFaction(NPC) \< 2 → e.message:findi("returned") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L22) Eastern, Wastes, Krom, Zek, Chances, Caldoin, Found, Keyno, investigate, protruding, continues, witnessed, recorded · question |
| event\_say · 3>23 | player:GetFaction(NPC) \< 2 → e.message:findi("will investigate") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L24) Begin, Giants, remembered, themselves, greatful, interest, restless · request, directions |
| event\_say · 26 | otherwise | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L27) nothing, likes, speak |
| event\_trade · 34 | Onyxbrand #1837 | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L35) Wurm's, Garzicor, Oglard, Garzicor's, Speak, 2, immediately, remembrance, attention, emotional, combined · request, directions, conflict · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Dragon Crafted Urn #17050 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | player:GetFaction(NPC) \< 2 and Dragon Crafted Urn #1887 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Oglard.lua#L41) Eldriaks, Dhar, confirmed, continue, striving, decided, started · request, gratitude · variable • QuestReward Dragon Crafted Urn #2053 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06566

**Oglard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua)

NPC candidates 114622

**Inputs** · hail / thank you / no I have not / yes I have / help / who are the one / comrade / his name / returned / will investigate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L5) provided, ancient, passage, sanctum, service · greeting · variable |
| event\_say · 3>6 | player:GetFaction(NPC) \< 2 → e.message:findi("thank you") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L7) Quite, Oglard's, impressed, judgement, creature, nobility, suddenly · question · variable |
| event\_say · 3>8 | player:GetFaction(NPC) \< 2 → e.message:findi("no I have not") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L9) Hmmm, information, brighter, quickly, travels, wurm's · gratitude • Faction Claws of Veeshan #430 -200 |
| event\_say · 3>11 | player:GetFaction(NPC) \< 2 → e.message:findi("yes I have") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L12) Dragons, carefully, beliefs, earlier, studies, battle |
| event\_say · 3>13 | player:GetFaction(NPC) \< 2 → e.message:findi("help") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L14) Dragon, Veeshan, Even, preperation, corporeal, greatest, however, spirits · conflict |
| event\_say · 3>15 | player:GetFaction(NPC) \< 2 → e.message:findi("who are the one") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L16) Dragon, transcend, befallen, comrades, confined, greatest |
| event\_say · 3>17 | player:GetFaction(NPC) \< 2 → e.message:findi("comrade") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L18) Dragon, Ring, Scale, Without, bloodline, centuries, eternally, helpless, memories · gratitude |
| event\_say · 3>19 | player:GetFaction(NPC) \< 2 → e.message:findi("his name") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L20) Unfortunately, 2, Lord, Yelinak, Apparently, continent, libraries, surprised, tormented, possible · directions, conflict |
| event\_say · 3>21 | player:GetFaction(NPC) \< 2 → e.message:findi("returned") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L22) Eastern, Wastes, Krom, Zek, Chances, Caldoin, Found, Keyno, investigate, protruding, continues, witnessed, recorded · question |
| event\_say · 3>23 | player:GetFaction(NPC) \< 2 → e.message:findi("will investigate") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L24) Begin, Giants, remembered, themselves, grateful, interest, restless · request, directions |
| event\_say · 26 | otherwise | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L27) nothing, likes, speak |
| event\_trade · 34 | Onyxbrand #1837 | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L35) Wurm's, Garzicor, Oglard, Garzicor's, Speak, 2, immediately, remembrance, attention, emotional, combined · request, directions, conflict · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Dragon Crafted Urn #17050 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | player:GetFaction(NPC) \< 2 and Dragon Crafted Urn #1887 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Oglard.lua#L41) Eldriaks, Dhar, confirmed, continue, striving, decided, started · request, gratitude · variable • QuestReward Dragon Crafted Urn #2053 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06567

**Onerind Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua)

NPC candidates 114264, 114623

**Inputs** · hail / armor / helm / breastplate / armplate / bracer / gauntlet / legging / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L11) looks • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L12) shadowknight, exquisite, address, corpse, pretty · standing, question |
| event\_say · 14 | e.message:findi("armor") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L15) deeply, laughs • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L16) breastplate, transparent, components, armplates, gauntlets |
| event\_say · 18 | e.message:findi("helm") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L19) immediately, comprehend, beginning, unadorned, crushed · question |
| event\_say · 21 | e.message:findi("breastplate") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L22) Nothing, insignificant, breastplate, perfection, unadorned, diamonds · trade |
| event\_say · 24 | e.message:findi("armplate") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L25) components, armplates, unadorned, vambraces, emeralds · request |
| event\_say · 27 | e.message:findi("bracer") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L28) decoration, unadorned, emeralds, bracers, crushed · standing |
| event\_say · 30 | e.message:findi("gauntlet") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L31) Fetch, yourselves, gauntlets, important, unadorned, attempts · request, question |
| event\_say · 33 | e.message:findi("legging") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L34) Legs, Don't, Leave, sapphires, unadorned, brethren, consider, favorite · standing, question |
| event\_say · 36 | e.message:findi("boots") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L37) Three, unadorned, acquire, crushed, prattle, marble · standing, question |
| event\_trade · 42 | Unadorned Plate Helmet #24961 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L43) done • SummonItem Blood Lord's Crown #31098 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 49 | Unadorned Breastplate #24956 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L50) done • SummonItem Blood Lord's Breastplate #31099 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 56 | Unadorned Plate Vambraces #24958 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L57) done • SummonItem Blood Lord's Vambraces #31100 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 63 | Unadorned Plate Bracer #24960 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L64) done • SummonItem Blood Lord's Bracer #31101 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 70 | Unadorned Plate Gauntlets #24962 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L71) done • SummonItem Blood Lord's Gauntlets #31102 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 77 | Unadorned Plate Greaves #24957 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L78 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L78) done • SummonItem Blood Lord's Greaves #31103 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 84 | Unadorned Plate Boots #24959 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L85 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Onerind_Fe-Dhar.lua#L85) done • SummonItem Blood Lord's Boots #31104 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06568

**Pyrox** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Pyrox.lua)

NPC candidates 114435

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Pyrox.lua#L7) Skyshrine, possessions, belongings, traveler, friend, keeper · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 17 | e.signal == 66 | [L18 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Pyrox.lua#L18) Sleeper, Time, Skyshrine, awakened, beware, remain, death, means · warning, conflict |

## I06569

**Qynydd Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua)

NPC candidates 114624, 114272

**Inputs** · hail / i am a druid / cap / tunic / sleeves / bracer / gloves / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L11) yourself, manling, calls, druid, call · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a druid") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L14) admirable, guardian, leggings, nature's, struggle · directions |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L17) exceptional, ingredients, sapphires, unadorned, crushed · request |
| event\_say · 19 | e.message:findi("tunic") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L20) unadorned, leather, gained, marble, nature |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L23) unadorned, jaundice, protects, leather, protect · request |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L26) unadorned, bracelet, crushed, leather, require · gratitude |
| event\_say · 28 | e.message:findi("gloves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L29) unadorned, complete, elements, crushed, leather |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L32) Furnish, sapphires, unadorned, leggings, chipped, leather |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L35) Even, Acquire, protection, unadorned, emeralds, swiftest, crushed |
| event\_trade · 40 | Unadorned Leather Cap #24975 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L41) done • SummonItem Woven Grass Headband #31147 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 47 | Unadorned Leather Tunic #24970 + Black Marble #25805 + Black Marble #25805 + Black Marble #25805 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L48) done • SummonItem Woven Grass Chestguard #31148 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 54 | Unadorned Leather Sleeves #24972 + Jaundice Gem #25815 + Jaundice Gem #25815 + Jaundice Gem #25815 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L55) done • SummonItem Woven Grass Vambraces #31149 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Unadorned Leather Bracelet #24974 + Crushed Opal #25836 + Crushed Opal #25836 + Crushed Opal #25836 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L62) done • SummonItem Woven Grass Bracelet #31150 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Unadorned Leather Gloves #24976 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L69) done • SummonItem Woven Grass Gauntlets #31151 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Unadorned Leather Leggings #24971 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L76) done • SummonItem Woven Grass Greaves #31152 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Unadorned Leather Boots #24973 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Qynydd_Fe-Dhar.lua#L83) done • SummonItem Woven Grass Boots #31153 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06533

**Ralgyn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Ralgyn.lua)

NPC candidates 114625, 114002

**Inputs** · hail / worries / promise \| broken / broken / training / patrol / kardakor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Ralgyn.lua#L11) quarters, treasure, greater, someone, worries · directions, greeting, question · variable |
| event\_say · 12 | e.message:findi("worries") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Ralgyn.lua#L13) intentions, dragonkin, anything, quarters, against |
| event\_say · 14 | e.message:findi("promise") and not e.message:findi("broken") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Ralgyn.lua#L15) Faliana, wingmate, promise, broken, feel, made |
| event\_say · 16 | e.message:findi("broken") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Ralgyn.lua#L17) Faliana, Faliana's, Talisman, Glanitar, whereabouts, concerned, behavior, happened, involved · directions |
| event\_say · 18 | e.message:findi("training") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Ralgyn.lua#L19) Glanitar, Wurm, Patrol, Even, Although, accomplishments, development, involvement, practicing, progressed · request, standing |
| event\_say · 20 | e.message:findi("patrol") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Ralgyn.lua#L21) \[Kardakor\] · Divide, Kardakor, collection, dragonkind, discovery, intruders, labyrinth |
| event\_say · 22 | e.message:findi("kardakor") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Ralgyn.lua#L23) Kardakor, Warrior, Giants, developing, techniques, respected, champion, fighters |
| event\_trade · 28 | Glanitar's Imbued Talisman #1866 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Ralgyn.lua#L29) Mother, However, Circlet, Faliana, Sadly, unquestioned, whereabouts, assistance, dedication, symbolizes · request, gratitude, conflict · variable • SummonItem Circlet of the Falinkan #1867 • Faction Yelinak #436 18 • Faction Claws of Veeshan #430 75 • Faction Kromzek #448 -36 • AddEXP 100000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06570

**Roagar Far-Huin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Roagar_Far-Huin.lua)

Empty file. No dialogue inferred.

## I06571

**Ruru the Cook** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ruru_the_Cook.lua)

NPC candidates 114496

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ruru_the_Cook.lua#L10) Ruru, stranger, cooking, pleased, coming, hungry |
| event\_signal · 15 | e.signal == 3 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ruru_the_Cook.lua#L16) Bah |
| event\_signal · 17 | e.signal == 4 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ruru_the_Cook.lua#L18) Bah, Grudash, obviously, anything, grumbles, stranger, cuisine |
| event\_signal · 19 | e.signal == 5 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ruru_the_Cook.lua#L20) Don't, prefered, cuisine, started, laughs |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06572

**Sentry Drahs** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Drahs.lua)

NPC candidates 114454

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Drahs.lua#L7) wandering, careful, gotten, lost, maze · warning |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06573

**Sentry Emil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Emil.lua)

NPC candidates 114544

**Inputs** · hail / proving

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Emil.lua#L12) Kin, interested, yourselves, strangers, proving, friend · greeting, question |
| event\_say · 13 | e.message:findi("proving") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Emil.lua#L14) Eysa, Florawhisper, Wakening, indicating, performing, received, message, report · request, gratitude, question • SummonItem Note to Tunare's Court #29067 |
| event\_trade · 20 | Eysa's Token #29623 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Emil.lua#L21) Skyshrine, Continue, appreciated, citizens, greatest, greater, loyalty · gratitude · variable • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 10 • Faction Kromzek #448 -30 • AddEXP 5000 • AddMoneyToPP 7, 7, 3, 1, true |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06574

**Sentry Iglotn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Iglotn.lua)

NPC candidates 114515

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Iglotn.lua#L7) Move, along |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06575

**Sentry Kale** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua)

NPC candidates 114590, 114061, 114349

**Inputs** · hail / prove myself / friend of the kin / sentinel / problem / supplies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua#L12) \[friend of the kin\] · outsiders, become, friend, travel, heard · directions, question |
| event\_say · 13 | e.message:findi("prove myself") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua#L14) Crystal, raiding, spiders, galley, guards, velium · request |
| event\_say · 15 | e.message:findi("friend of the kin") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua#L16) Wenglawks, Kael, 100, information, concerning, platinum, received, amongst · request, trade • SummonItem Note to Wenglawks #29068 |
| event\_say · 18 | e.message:findi("sentinel") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua#L19) However, sentinels, identity, recently, secluded, supplies |
| event\_say · 20 | e.message:findi("problem") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua#L21) Unfortunately, creatures, extensive, gargoyles, necessity, extended |
| event\_say · 22 | e.message:findi("supplies") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua#L23) Ungdin, information, remember, thoughts, yourself, initial · request, directions · variable • SummonItem Velium Delivery Note #1725 |
| event\_trade · 29 | Spy Report #29065 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua#L30) gratitude, venerable, allowed, service, passed · variable • SummonItem Dragon Tooth Choker #29050 • AddEXP 32500 • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 10 • Faction Kromzek #448 -30 |
| event\_trade · 36 | Shipment of Velium Ore #29064 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua#L37) You've, assignments, interested, returned, shipment, looking · variable • AddEXP 12500 • Faction Yelinak #436 10 • Faction Claws of Veeshan #430 10 • Faction Kromzek #448 -30 • AddMoneyToPP 0, 0, 0, 4, true |
| event\_trade · 36>43 | Shipment of Velium Ore #29064 → math.random(1, 3) \<= 2 | SummonItem Bracer of Hammerfal #1727 |
| event\_trade · 44 | Velium Spider Leg #29080 + Velium Spider Leg #29080 + Velium Spider Leg #29080 + Velium Spider Leg #29080 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kale.lua#L46) Excellent, payment, four, work · request, directions · variable • AddEXP 10000 • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 10 • Faction Kromzek #448 -30 • AddMoneyToPP 0, 0, 0, math.random(0, 4), true |
| event\_trade · 44>52 | Velium Spider Leg #29080 + Velium Spider Leg #29080 + Velium Spider Leg #29080 + Velium Spider Leg #29080 → math.random(1, 3) \<= 1 | SummonItem Ring of the Chameleon #29063 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06576

**Sentry Kaop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kaop.lua)

NPC candidates 114558

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kaop.lua#L7) dashing, footing, watch, fall, i've |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06577

**Sentry Kcor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kcor.lua)

NPC candidates 114581

**Inputs** · hail / worthy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kcor.lua#L11) \[worthy\] · Halt, Hmmm, Kin, outsiders, strangers, amongst, manner, worthy · standing, question |
| event\_say · 12 | e.message:findi("worthy") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kcor.lua#L13) Velious, Kin, warriors, colder, finest, giants, hearts · request, hunt |
| event\_trade · 18 | Giant Warrior Helmet #29062 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kcor.lua#L21) yourself, proving • Faction Claws of Veeshan #430 15 • Faction Yelinak #436 3 • Faction Kromzek #448 -7 |
| event\_trade · 18>25 | Giant Warrior Helmet #29062 → i == 4 or not (Giant Warrior Helmet #29062) |  |
| event\_trade · 27 | Mercenary Assignments #29624 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kcor.lua#L30) Ahhh, interloper, eradicate, people, reward, status · gratitude · variable • AddMoneyToPP 13, 6, 6, 0, true • Faction Claws of Veeshan #430 6 • Faction Yelinak #436 6 • Faction Kromzek #448 -5 |
| event\_trade · 27>35 | Mercenary Assignments #29624 → i == 4 or not (Mercenary Assignments #29624) |  |
| event\_trade · 37 | Storm Giant Toes #29124 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Kcor.lua#L40) collection, trouble, nicely, reward, small · gratitude • AddMoneyToPP 4, 1, 2, 0, true • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -3 • AddEXP 1500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06578

**Sentry Maof** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Maof.lua)

NPC candidates 114468

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Maof.lua#L7) They've, getting, hostile, lately, cubes, watch · warning |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06579

**Sentry Nalox** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Nalox.lua)

NPC candidates 114466

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Nalox.lua#L7) hostiles, watch, keep, talk |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06580

**Sentry Rotiart** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Rotiart.lua)

NPC candidates 114129, 114626

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Dispelling device #29626 | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Rotiart.lua#L10) Startled, Kromzek, replaced, suddenly, catches, towards, warrior • spawn2 a\_Kromzek\_Spy · 114437, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06581

**Sentry Wegylx** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Wegylx.lua)

NPC candidates 114580

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Wegylx.lua#L7) Ogard, father, rumor, young, lost, maze · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06582

**Sentry Zalgoty** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Zalgoty.lua)

NPC candidates 114495

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Sentry_Zalgoty.lua#L7) Don't, attention, anything, caught, velium, duty · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06583

**Suez** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Suez.lua)

NPC candidates 114553

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Suez.lua#L7) Can't, busy · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06534

**Supreme Laochsmith Psorin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua)

NPC candidates 114627, 114249

**Inputs** · hail / special helm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L10) \[special helm\] · Shrine, Mother, unfortunate, understand, blessings, scaleless, addition · variable |
| event\_say · 11 | e.message:findi("special helm") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L12) Using, Shrine, Blood, Lord's, Crown, Scaled, Knight's, Helm, Twilight, Akkirus, Risen, Cowl, Mortality, Frostreaver's · request, conflict · variable |
| event\_trade · 17 | Akkirus' Crown of the Risen #31140 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L18) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • SummonItem Akkirus' Custom Crown of the Risen #31528 |
| event\_trade · 20 | Scaled Knight's Helm #31119 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L21) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • SummonItem Custom Scaled Knight's Helm #31526 |
| event\_trade · 23 | Helm of Twilight #31133 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L24) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • SummonItem Custom Helm of Twilight #31527 |
| event\_trade · 26 | Blood Lord's Crown #31098 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L27) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • SummonItem Custom Blood Lord's Crown #31525 |
| event\_trade · 29 | Crown of the Myrmidon #31182 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L30) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • SummonItem Custom Crown of the Myrmidon #31529 |
| event\_trade · 32 | Cowl of Mortality #26025 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L33) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • SummonItem Custom Cowl of Mortality #2612 |
| event\_trade · 35 | Crown of the Kromzek Kings #25194 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L36) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • SummonItem Custom Crown of the Kromzek Kings #2611 |
| event\_trade · 38 | Frostreaver's Velium Crown #30507 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/%2523Supreme_Laochsmith_Psorin.lua#L39) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • SummonItem Custom Frostreaver's Velium Crown #2610 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06584

**Susarrak the Crusader** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Susarrak_the_Crusader.lua)

Empty file. No dialogue inferred.

## I06585

**Telnaq** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Telnaq.lua)

NPC candidates 114532

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Telnaq.lua#L7) Lord, Yelinak, traveling, invasion, protect, levels, shrine · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06586

**Torm Wenrar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Torm_Wenrar.lua)

Empty file. No dialogue inferred.

## I06587

**Umykith Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua)

NPC candidates 114628, 114275

**Inputs** · hail / outfit / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L11) New, World, exchange, another, manners, stories, forget · directions, greeting, question |
| event\_say · 13 | e.message:findi("outfit") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L14) breastplate, armplates, comprised, gauntlets, bracers · request |
| event\_say · 16 | e.message:findi("helm") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L17) unadorned, audience, presence, crushed, helmet |
| event\_say · 19 | e.message:findi("breastplate") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L20) breastplate, vegetables, audiences, unadorned, diamonds · directions |
| event\_say · 22 | e.message:findi("armplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L23) craftsmanship, armplates, retrieved, unadorned, vambraces |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L26) unadorned, emeralds, tactical, bracers, crushed |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L29) gauntlets, unadorned, wouldn't, crushed, injured · request, question |
| event\_say · 31 | e.message:findi("greaves") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L32) Fetch, sapphires, unadorned, greaves, stained, flawed · request |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L35) unadorned, crushed, require, running, marble · question |
| event\_trade · 40 | Unadorned Plate Helmet #24961 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L41) done • SummonItem Helm of Twilight #31133 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 47 | Unadorned Breastplate #24956 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L48) done • SummonItem Breastplate of Twilight #31134 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 54 | Unadorned Plate Vambraces #24958 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L55) done • SummonItem Vambraces of Twilight #31135 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Unadorned Plate Bracer #24960 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L62) done • SummonItem Bracer of Twilight #31136 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Unadorned Plate Gauntlets #24962 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L69) done • SummonItem Gauntlets of Twilight #31137 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Unadorned Plate Greaves #24957 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L76) done • SummonItem Greaves of Twilight #31138 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Unadorned Plate Boots #24959 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Umykith_Fe-Dhar.lua#L83) done • SummonItem Boots of Twilight #31139 • AddEXP 175000 • Faction Claws of Veeshan #430 30 • Faction Yelinak #436 30 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06588

**Ziglark Whisperwing** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ziglark_Whisperwing.lua)

NPC candidates 114343, 114053

**Inputs** · hail / access \| mundane \| trivial / worthy / challenge / deliver

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ziglark_Whisperwing.lua#L10) \[access\] · Skyshrine, Herald, Lord, Yelinak, assignments, functional, greatness, granting, position · directions, greeting · variable |
| event\_say · 11 | e.message:findi("access") or e.message:findi("mundane") or e.message:findi("trivial") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ziglark_Whisperwing.lua#L12) \[worthy\] · Lord, Yelinak, Cobalt, Scar, Access, monument, recesses, commune, granted, however · directions, standing |
| event\_say · 13 | e.message:findi("worthy") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ziglark_Whisperwing.lua#L14) Wenglawks, Kael, Velious, Lately, 200, Skyshrine, acquaintance, disappeared, information, locations, movements · request, trade • SummonItem Message to Wenglawks #28600 |
| event\_say · 16 | e.message:findi("challenge") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ziglark_Whisperwing.lua#L17) \[deliver\] · Wenglawks, Kkeak, Velious, information, difficult, homelands, movements, couriers · request, directions |
| event\_say · 18 | e.message:findi("deliver") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ziglark_Whisperwing.lua#L19) 200, information, platinum, figured, request, pieces · request, trade • SummonItem Message to Wenglawks #28600 |
| event\_trade · 25 | Message to Herald #28601 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyshrine/Ziglark_Whisperwing.lua#L26) Cobalt, Scar, Praise, declaration, apologize, journeys, mistaken, traverse · standing · variable • AddEXP 500 • SummonItem Shrine Key #28602 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

