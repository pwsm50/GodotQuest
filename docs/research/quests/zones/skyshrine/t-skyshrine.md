# Skyshrine · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Guardian of the Shrine](#t04482) · [a large velium statue](#t04557) · [a miniature shambling cube](#t04481) · [a shambling cube](#t04558) · [a small shambling cube](#t04480) · [a small shambling cube](#t04559) · [Abudan Fe-Dhar](#t04483) · [Adwetram Fe-Dhar](#t04484) · [Ahcaz](#t04485) · [Anex](#t04486) · [Asteinnon Fe-Dhar](#t04487) · [Chymot](#t04488) · [Commander Leuz](#t04489) · [Crendatha Fe-Dhar](#t04490) · [Elaend Fe-Dhar](#t04491) · [Eldriaks Fe-Dhar](#t04492) · [Erepon](#t04493) · [Fardonad Fe-Dhar](#t04494) · [Grudash the Baker](#t04477) · [Grudash the Baker](#t04495) · [Guardian Elgoyr](#t04496) · [Guardian Laigyr](#t04497) · [Guardian Llomed](#t04498) · [Guardian Lyaric](#t04499) · [Guardian Noit](#t04500) · [Guardian Olgax](#t04501) · [Guardian Rolsa](#t04502) · [Guardian Salgor](#t04503) · [Guardian Salva](#t04504) · [Guardian Selbbep](#t04505) · [Guardian Silnark](#t04506) · [Guardian Synarus](#t04507) · [Guardian Tion](#t04508) · [Guardian Xatyl](#t04509) · [Guardian Xilac](#t04510) · [Jaylorx](#t04511) · [Jendavudd Fe-Dhar](#t04512) · [Jualicn](#t04513) · [Komawin Fe-Dhar](#t04514) · [Larquin Fe-Dhar](#t04515) · [Lawyla](#t04516) · [Lord Yelinak](#t04517) · [Lothieder Fe-Dhar](#t04518) · [Lyphor](#t04519) · [Merec](#t04520) · [Nalelin Fe-Dhar](#t04521) · [Norsirx](#t04522) · [Ocoenydd Fe-Dhar](#t04523) · [Oglard](#t04524) · [Onerind Fe-Dhar](#t04525) · [Osino](#t04526) · [player](#t04560) · [Propron](#t04527) · [Pyrox](#t04528) · [Qynydd Fe-Dhar](#t04529) · [Ralgyn](#t04530) · [Ruru the Cook](#t04531) · [Sarot](#t04532) · [Sentry Drahs](#t04533) · [Sentry Dumtew](#t04534) · [Sentry Emil](#t04535) · [Sentry Enots](#t04536) · [Sentry Hubniq](#t04537) · [Sentry Iglotn](#t04538) · [Sentry Kale](#t04478) · [Sentry Kale](#t04539) · [Sentry Kale](#t04540) · [Sentry Kaop](#t04541) · [Sentry Kcor](#t04542) · [Sentry Maof](#t04543) · [Sentry Nalox](#t04544) · [Sentry Plaxgc](#t04545) · [Sentry Rotiart](#t04546) · [Sentry Trid](#t04547) · [Sentry Wegylx](#t04548) · [Sentry Zalgoty](#t04549) · [Suez](#t04550) · [Supreme Laochsmith Psorin](#t04551) · [Telnaq](#t04552) · [The Sleeper](#t04479) · [Umykith Fe-Dhar](#t04553) · [Yaced](#t04554) · [Ziglark Whisperwing](#t04555) · [Zynil](#t04556)

## T04482

**A Guardian of the Shrine** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/A_Guardian_of_the_Shrine.lua)

NPC candidates 114508

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5>11>13 | e.signal == 1 → npc and npc.valid → i == 1 | [L14 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/A_Guardian_of_the_Shrine.lua#L14) Sleeper, Flee, immediately, awakened, intends, beware, shouts · warning, conflict · variable |
| event\_signal · 5>11>15 | e.signal == 1 → npc and npc.valid → otherwise | [L16 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/A_Guardian_of_the_Shrine.lua#L16) Sleeper, Time, Skyshrine, awakened, beware, remain, shouts, death · warning, conflict · variable |
| event\_signal · 5 | e.signal == 1 | set\_timer "sleeper", 600000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 27 | e.timer == "sleeper" | set\_timer "repop", 86400000 • spawn2 #The\_Sleeper · SLEEPER\_TYPE, 0, 0, -328, 447, 46, 0, "Kerafyrm" |

## T04557

**a large velium statue** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/a_large_velium_statue.lua)

NPC candidates 114545

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/a_large_velium_statue.lua#L3) response, statue, huge |

## T04481

**a miniature shambling cube** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/114001.lua)

NPC candidates 114001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 6000000 |
| event\_timer · - | — | depop |

## T04558

**a shambling cube** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/a_shambling_cube.lua)

NPC candidates 114151, 114632, 114633, 114634, 114635, 114636

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/a_shambling_cube.lua#L3) emits |
| event\_death\_complete · - | — | find\_spawn\_point\_leftright find\_spawn\_point\_leftright NPC, x, y, z, dx, dy, 5, 0 |
| event\_death\_complete · - | — | find\_spawn\_point\_leftright find\_spawn\_point\_leftright NPC, x, y, z, dx, dy, 5, 1 |
| event\_death\_complete · 35 | NPC.Level \< 43 | spawn2 a\_miniature\_shambling\_cube · 114001, 0, 0, x1, y1, z, NPC.Heading • spawn2 a\_miniature\_shambling\_cube · 114001, 0, 0, x2, y2, z, NPC.Heading |
| event\_death\_complete · 38 | otherwise | spawn2 a\_small\_shambling\_cube · 114000, 0, 0, x1, y1, z, NPC.Heading • spawn2 a\_small\_shambling\_cube · 114000, 0, 0, x2, y2, z, NPC.Heading |

## T04480

**a small shambling cube** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/114000.lua)

NPC candidates 114000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 6000000 |
| event\_timer · - | — | depop |

## T04559

**a small shambling cube** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/a_small_shambling_cube.lua)

NPC candidates 114000

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/a_small_shambling_cube.lua#L3) emits |
| event\_death\_complete · - | — | find\_spawn\_point\_leftright find\_spawn\_point\_leftright NPC, x, y, z, dx, dy, 5, 0 |
| event\_death\_complete · - | — | find\_spawn\_point\_leftright find\_spawn\_point\_leftright NPC, x, y, z, dx, dy, 5, 1 |
| event\_death\_complete · - | — | spawn2 a\_miniature\_shambling\_cube · 114001, 0, 0, x1, y1, z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_miniature\_shambling\_cube · 114001, 0, 0, x2, y2, z, NPC.Heading |

## T04483

**Abudan Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua)

NPC candidates 114593

**Inputs** · hail / necromancer / task / cap / robe / sleeve / wristband / glove / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | silk\_helmet 3 × Crushed Flame Opal #25837 + Tattered Silk Turban #24982 → Rotting Crown #31161 · 100 XP |
| file · - | — | silk\_chest 3 × Pristine Emerald #25807 + Tattered Silk Robe #24977 → Rotting Robe #31162 · 100 XP |
| file · - | — | silk\_arms 3 × Flawed Topaz #25818 + Tattered Silk Sleeves #24979 → Rotting Sleeves #31163 · 100 XP |
| file · - | — | silk\_bracer 3 × Crushed Onyx Sapphire #25841 + Tattered Silk Wristband #24981 → Rotting Wristguard #31164 · 100 XP |
| file · - | — | silk\_gloves 3 × Crushed Topaz #25832 + Tattered Silk Gloves #24983 → Rotting Gloves #31165 · 100 XP |
| file · - | — | silk\_legs 3 × Nephrite #25816 + Tattered Silk Pantaloons #24978 → Rotting Trousers #31166 · 100 XP |
| file · - | — | silk\_boots 3 × Crushed Jaundice Gem #25829 + Tattered Silk Boots #24980 → Rotting Boots #31167 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L19) malevolently, necromancers, themselves, practice, magicks · directions, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("necromancer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L21) Excellent, undertake, weakling, skills, sight, tasks · question |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("task") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L23) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("cap") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L25) tattered, crushed, receive, require, turban |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("robe") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L27) exquisite, emeralds, exchange, pristine, tattered |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("sleeve") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L29) tattered, durable, sleeves, flawed, fetch · request |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("wristband") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L31) sapphires, wristband, crafting, requires, tattered · request |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("glove") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L33) tattered, crushed, gloves, return, three · request, directions |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L35) pantaloons, leggings, nephrite, provided, tattered |
| event\_say · 17>36 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L37) jaundice, tattered, crushed, receipt, supple |
| event\_say · 39 | otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Abudan_Fe-Dhar.lua#L40) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04484

**Adwetram Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua)

NPC candidates 114594

**Inputs** · hail / partake / helm / breastplate / armplate / bracer / gauntlet / greave / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Unadorned Plate Helmet #24961 → Scaled Knight's Helm #31119 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Unadorned Breastplate #24956 → Scaled Knight's Breastplate #31120 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Unadorned Plate Vambraces #24958 → Scaled Knight's Vambraces #31121 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Unadorned Plate Bracer #24960 → Scaled Knight's Bracer #31122 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Unadorned Plate Gauntlets #24962 → Scaled Knight's Gauntlets #31123 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Unadorned Plate Greaves #24957 → Scaled Knight's Greaves #31124 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Unadorned Plate Boots #24959 → Scaled Knight's Boots #31125 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L19) paladins, knights, partake, called, quests · directions, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("partake") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L21) Excellent, breastplate, components, armplates, gauntlets, honorable · request, gratitude |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("helm") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L23) unadorned, crushed, require, helmet, pieces · request |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L25) breastplate, unadorned, diamonds, flawless, protects · request |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("armplate") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L27) armplates, unadorned, vambraces, emeralds, receive · question |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L29) Bracers, Retrieve, components, unadorned, emeralds, crushed, bracer · request, question |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("gauntlet") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L31) Mighty, gauntlets, unadorned, crushed, greater, require |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("greave") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L33) Sturdy, Gather, sapphires, unadorned, leggings, greaves, pillars · request |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L35) unadorned, brought, crushed, marble, pieces |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Adwetram_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04485

**Ahcaz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ahcaz.lua)

NPC candidates 114531

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ahcaz.lua#L3) preparing, another, meeting · variable |

## T04486

**Anex** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Anex.lua)

NPC candidates 114524

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Anex.lua#L3) Rumor, intelligence, careful, gotten, cubes, kind · warning, greeting · variable |

## T04487

**Asteinnon Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua)

NPC candidates 114595

**Inputs** · hail / armor / coif / breastplate / sleeve / bracer / gauntlet / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | priest\_helmet 3 × Crushed Onyx Sapphire #25841 + Unadorned Chain Coif #24968 → Wolf Caller's Helm #31105 · 100 XP |
| file · - | — | priest\_chest 3 × Black Marble #25805 + Unadorned Chain Tunic #24963 → Wolf Caller's Breastplate #31106 · 100 XP |
| file · - | — | priest\_arms 3 × Jaundice Gem #25815 + Unadorned Chain Sleeves #24965 → Wolf Caller's Vambraces #31107 · 100 XP |
| file · - | — | priest\_bracer 3 × Crushed Opal #25836 + Unadorned Chain Bracer #24967 → Wolf Caller's Bracer #31108 · 100 XP |
| file · - | — | priest\_gloves 3 × Crushed Lava Ruby #25840 + Unadorned Chain Gauntlets #24969 → Wolf Caller's Gauntlets #31109 · 100 XP |
| file · - | — | priest\_legs 3 × Chipped Onyx Sapphire #25827 + Unadorned Chain Leggings #24964 → Wolf Caller's Greaves #31110 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L19) protection, shaman, speaks, armor, speak · greeting |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("armor") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L21) breastplate, components, gauntlets, leggings, bracers · directions |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("coif") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L23) comprised, sapphires, unadorned, crushed, waiting |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L25) breastplate, components, unadorned, retrieve, granted · request |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("sleeve") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L27) Sleeves, Complete, unadorned, jaundice, receipt, simple, chain |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L29) acquisition, unadorned, crushed, require, bracer |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("gauntlet") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L31) gauntlets, unadorned, complete, crushed, require |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L33) sapphires, unadorned, leggings, chipped, provide · request, directions, question |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L35) unadorned, emeralds, crushed, receipt, boots |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Asteinnon_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04488

**Chymot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Chymot.lua)

NPC candidates 114555

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Chymot.lua#L3) question · variable |

## T04489

**Commander Leuz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Commander_Leuz.lua)

NPC candidates 114410

**Inputs** · hail / task / volunteer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \< 4 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Commander_Leuz.lua#L4) Sky, Shrine, Militia, outlanders, commander, residents, aligned, benefit · greeting, question · variable |
| event\_say · 2>5 | player:GetFaction(NPC) \< 4 → e.message:findi("task") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Commander_Leuz.lua#L6) Western, Wastes, communicate, accurately, happening, volunteer, wandering · request |
| event\_say · 2>7 | player:GetFaction(NPC) \< 4 → e.message:findi("volunteer") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Commander_Leuz.lua#L8) report, return, scout, wait · request • SummonCursorItem Scout Tools #29683 |
| event\_trade · 17 | player:GetFaction(NPC) \< 4 and Scout Report #29688 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Commander_Leuz.lua#L18) researched, artifact, defently, object, report · gratitude • Faction Claws of Veeshan #430 20 • Faction Yelinak #436 5 • Faction Kromzek #448 -10 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04490

**Crendatha Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua)

NPC candidates 114609

**Inputs** · hail / service / coif / breastplate / armplate / bracer / gauntlet / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Unadorned Chain Coif #24968 → Shadow Crown #31126 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Unadorned Chain Tunic #24963 → Shadow Chestguard #31127 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Unadorned Chain Sleeves #24965 → Shadow Vambraces #31128 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Unadorned Chain Bracer #24967 → Shadow Bracer #31129 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Unadorned Chain Gauntlets #24969 → Shadow Gauntlets #31130 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Unadorned Chain Leggings #24964 → Shadow Greaves #31131 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Unadorned Chain Boots #24966 → Shadow Boots #31132 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L19) components, cutthroat, services, brought, certain · gratitude, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("service") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L21) Excellent, skullduggery, breastplate, armplates, gauntlets, business · directions, trade |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("coif") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L23) unadorned, services, suitable, crushed, pieces · request |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L25) breastplate, unadorned, crafting, diamonds, flawless · directions |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("armplate") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L27) armplates, unadorned, emeralds, require, sleeves · request |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L29) unadorned, emeralds, crushed, require, bracer · gratitude |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("gauntlet") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L31) gauntlets, unadorned, crushed, reward, chain · gratitude |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L33) sapphires, unadorned, complete, leggings, require |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L35) unadorned, crushed, marble, pieces, black · request |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Crendatha_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04491

**Elaend Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua)

NPC candidates 114610

**Inputs** · hail / wizard / task / cap / robe / sleeve / wristband / glove / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | silk\_helmet 3 × Crushed Flame Opal #25837 + Tattered Silk Turban #24982 → Icicle Circlet #31154 · 100 XP |
| file · - | — | silk\_chest 3 × Pristine Emerald #25807 + Tattered Silk Robe #24977 → Robe of Icicles #31155 · 100 XP |
| file · - | — | silk\_arms 3 × Flawed Topaz #25818 + Tattered Silk Sleeves #24979 → Icicle Sleeves #31156 · 100 XP |
| file · - | — | silk\_bracer 3 × Crushed Onyx Sapphire #25841 + Tattered Silk Wristband #24981 → Icicle Bracelet #31157 · 100 XP |
| file · - | — | silk\_gloves 3 × Crushed Topaz #25832 + Tattered Silk Gloves #24983 → Icicle Gloves #31158 · 100 XP |
| file · - | — | silk\_legs 3 × Nephrite #25816 + Tattered Silk Pantaloons #24978 → Icicle Pantaloons #31159 · 100 XP |
| file · - | — | silk\_boots 3 × Crushed Jaundice Gem #25829 + Tattered Silk Boots #24980 → Icicle Boots #31160 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L19) yourself, manling, wizard, calls, call · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("wizard") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L21) Excellent, undertake, skills, sight, tasks · question |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("task") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L23) wristbands, challenge, completed, leggings, sleeves |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("cap") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L25) tattered, crushed, receive, require, turban |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("robe") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L27) exquisite, emeralds, exchange, pristine, tattered |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("sleeve") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L29) tattered, durable, sleeves, flawed, fetch · request |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("wristband") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L31) sapphires, wristband, crafting, requires, tattered · request |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("glove") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L33) tattered, crushed, gloves, return, three · request, directions |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L35) pantaloons, leggings, nephrite, provided, tattered |
| event\_say · 17>36 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L37) jaundice, tattered, crushed, receipt, supple |
| event\_say · 39 | otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Elaend_Fe-Dhar.lua#L40) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04492

**Eldriaks Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua)

NPC candidates 114611

**Inputs** · hail / not a master smith / am a master smith / make the shaft / make the fitting / make the hilt / chronium / make the blade / craftsman / mandala / place / awaken

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L4) Hmmm, current, moments, mutters, studies, intent · question |
| event\_say · 2>5 | player:GetFaction(NPC) \< 2 → e.message:findi("not a master smith") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L6) master, return, weapon, forge, learn · request · variable |
| event\_say · 2>7 | player:GetFaction(NPC) \< 2 → e.message:findi("am a master smith") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L8) Naginata, Special, complicated, constructed, proficient, abilities, construct • SummonCursorItem The Blade #18282 |
| event\_say · 2>10 | player:GetFaction(NPC) \< 2 → e.message:findi("make the shaft") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L11) Ring, Scale, Kunark, bronzewood, sufficient, continent, knowledge, withstand · directions |
| event\_say · 2>12 | player:GetFaction(NPC) \< 2 → e.message:findi("make the fitting") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L13) important, partially, possesion, fittings, discuss |
| event\_say · 2>14 | player:GetFaction(NPC) \< 2 → e.message:findi("make the hilt") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L15) Kromzek, blood-thirsty, destroying, enchanment, seperately, craftsman · directions, conflict |
| event\_say · 2>16 | player:GetFaction(NPC) \< 2 → e.message:findi("chronium") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L17) Chronium, Rallos, Zek, Kromzek, Kael, Drakkel, Forging, Heat, Hammer, Flask, Water, priests, temples, higher · directions |
| event\_say · 2>18 | player:GetFaction(NPC) \< 2 → e.message:findi("make the blade") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L19) First, Long, Veeshan, instructions, difficult, melting, mundane, follow |
| event\_say · 2>20 | player:GetFaction(NPC) \< 2 → e.message:findi("craftsman") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L21) Since, specifically, adventurer, craftsman, chronium, creating · directions |
| event\_say · 2>22 | player:GetFaction(NPC) \< 2 → e.message:findi("mandala") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L23) You'll, Garzicor, enchantment, craftsman, chronium, powerful, correct · directions |
| event\_say · 2>24 | player:GetFaction(NPC) \< 2 → e.message:findi("place") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L25) Ring, Scale, Sarnak, Iksar, Whoever, Tsuba, Blade, Shaft, recording, restrain, returned, sentient, created · request |
| event\_say · 2>26 | player:GetFaction(NPC) \< 2 → e.message:findi("awaken") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L27) First, Hopefully, Kromzek, Ethereal, Bladed, Naginata, represented, phylactery, assembled, existence, vengeance · request, hunt, directions, conflict |
| event\_trade · 35 | Dragon Crafted Urn #2053 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L36) Hmm, What's, Garzicor, constructed, construct, vengeance, murdered, nameless · question · variable • QuestReward Sanctified bone dust #2054 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | player:GetFaction(NPC) \< 2 and Finished Tsuba #2055 + Bronzewood Staff #1868 + Finished Naginata Blade #2056 | [L39 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L39) Excellent, Wyvern, Garzicor's, craftsmanship, together, fitings, remains, awaken · conflict • QuestReward Assembled Naginata #2426 + Vial of Kromzek blood #2063 |
| event\_trade · 41 | player:GetFaction(NPC) \< 2 and Ethereal Bladed Naginata #1728 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L42) Garzicor's, Naginata, Kromzek, However, sorcerous, succeeded, vengeance, against, earring · request, standing · variable • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 2 • Faction Kromzek #448 -5 • QuestReward Ethereal Bladed Naginata #2097 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | player:GetFaction(NPC) \< 2 and Ethereal Bladed Naginata #2097 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L48) Tis, Wear, earring, wielded, weapon, maker • QuestReward Sanctum Guardian's Earring #2065 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 50 | player:GetFaction(NPC) \< 2 and Sanctum Guardian's Earring #2065 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L51) prefer, serve, ring · question · variable • QuestReward Pitted Iron Ring #2064 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 53 | player:GetFaction(NPC) \< 2 and Pitted Iron Ring #2064 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Eldriaks_Fe-Dhar.lua#L54) Naginata, decided, wield · question • QuestReward Ethereal Bladed Naginata #2097 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04493

**Erepon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Erepon.lua)

NPC candidates 114576

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Erepon.lua#L3) chuckles, studying, goes |

## T04494

**Fardonad Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua)

NPC candidates 114612

**Inputs** · hail / aid / helm / breastplate / armplate / bracer / gauntlet / greave / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | priest\_helmet 3 × Crushed Onyx Sapphire #25841 + Unadorned Plate Helmet #24961 → Akkirus' Crown of the Risen #31140 · 100 XP |
| file · - | — | priest\_chest 3 × Black Marble #25805 + Unadorned Breastplate #24956 → Akkirus' Chestplate of the Risen #31141 · 100 XP |
| file · - | — | priest\_arms 3 × Jaundice Gem #25815 + Unadorned Plate Vambraces #24958 → Akkirus' Vambraces of the Risen #31142 · 100 XP |
| file · - | — | priest\_bracer 3 × Crushed Opal #25836 + Unadorned Plate Bracer #24960 → Akkirus' Bracelet of the Risen #31143 · 100 XP |
| file · - | — | priest\_gloves 3 × Crushed Lava Ruby #25840 + Unadorned Plate Gauntlets #24962 → Akkirus' Gauntlets of the Risen #31144 · 100 XP |
| file · - | — | priest\_legs 3 × Chipped Onyx Sapphire #25827 + Unadorned Plate Greaves #24957 → Akkirus' Greaves of the Risen #31145 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L19) conviction, potential, devotion, calling, cleric · greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("aid") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L21) breastplate, armplates, gauntlets, achieved, rewarded |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("helm") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L23) unadorned, sapphire, crushed, helmet, pieces · directions |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L25) breastplate, unadorned, protects, marble, pieces |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("armplate") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L27) yourselves, difficult, unadorned, vambraces, jaundice · request, directions, gratitude |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L29) acquisition, unadorned, faithful, bracers, crushed |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("gauntlet") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L31) gauntlets, unadorned, crushed, reward, rubies · gratitude |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("greave") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L33) sapphires, unadorned, acquire, chipped, greaves · request |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L35) unadorned, emeralds, crushed, needed, boots |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Fardonad_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04477

**Grudash the Baker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Grudash_the_Baker.lua)

NPC candidates 114639

**Inputs** · hail / boysenberry

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Grudash_the_Baker.lua#L3) Grudash, Baker, Watch, Halcix, Boysenberry, customers, encounter, reactions, strangers, voracious · request, greeting, question · variable |
| event\_say · 2>4 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114536) | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Grudash_the_Baker.lua#L5) See source • [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Grudash_the_Baker.lua#L6) Halcix, others, feed • [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Grudash_the_Baker.lua#L7) hungry |
| event\_say · 9 | e.message:findi("boysenberry") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Grudash_the_Baker.lua#L10) Ruru, chuckles, between, thought, better, cook · question |
| event\_say · 9>11 | e.message:findi("boysenberry") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114496) | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Grudash_the_Baker.lua#L12) Bah, Grudash, obviously, anything, grumbles, stranger, cuisine |

## T04495

**Grudash the Baker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Grudash_the_Baker.lua)

NPC candidates 114467

**Inputs** · hail / boysenberry

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Grudash_the_Baker.lua#L3) Boysenberry, Sky, Shrine, interest, stranger, delight, welcome, famous · greeting |
| event\_say · 2>4 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114496) | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Grudash_the_Baker.lua#L5) Hah, Whatever, Grudash, Roasted, Walrus, Plum, Sauce, better, admit • [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Grudash_the_Baker.lua#L6) Everyone, Roasted, Walrus, anyone, asking, rarely, admit, loves · question • [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Grudash_the_Baker.lua#L7) Grudash, days, wait • [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Grudash_the_Baker.lua#L8) Ruru, delusional, friend, ignore • [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Grudash_the_Baker.lua#L9) Bah |
| event\_say · 11 | e.message:findi("boysenberry") | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Grudash_the_Baker.lua#L12) Ruru, chuckles, between, thought, better, cook · question |
| event\_say · 11>13 | e.message:findi("boysenberry") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114496) | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Grudash_the_Baker.lua#L14) Bah, Grudash, obviously, anything, grumbles, stranger, cuisine |

## T04496

**Guardian Elgoyr** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Elgoyr.lua)

NPC candidates 114431

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Elgoyr.lua#L3) Kin, created, protect, always, attack, shrine · conflict |

## T04497

**Guardian Laigyr** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Laigyr.lua)

NPC candidates 114541

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Laigyr.lua#L3) Guardians, guardians', creatures, protect, purpose, shrine |

## T04498

**Guardian Llomed** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Llomed.lua)

NPC candidates 114448

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Llomed.lua#L3) Laoch, carefully, powerful, actions, further, hostile · directions |

## T04499

**Guardian Lyaric** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Lyaric.lua)

NPC candidates 114498

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Lyaric.lua#L3) Nothing, exciting, grumbles, hallway, happens, always |

## T04500

**Guardian Noit** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Noit.lua)

NPC candidates 114528

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Noit.lua#L3) cobalt, giants, invade, posted, we've |

## T04501

**Guardian Olgax** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Olgax.lua)

NPC candidates 114550

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Olgax.lua#L3) places, alone, leave, likes · directions, standing |

## T04502

**Guardian Rolsa** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Rolsa.lua)

NPC candidates 114426

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Rolsa.lua#L3) ignores |

## T04503

**Guardian Salgor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Salgor.lua)

NPC candidates 114546

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Salgor.lua#L3) shift, sorry, talk |

## T04504

**Guardian Salva** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Salva.lua)

NPC candidates 114509

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Salva.lua#L3) greeting, respond |

## T04505

**Guardian Selbbep** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Selbbep.lua)

NPC candidates 114535

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Selbbep.lua#L3) Herald, Ziglark, traveling, further, shrine, speak, wise · greeting · variable |

## T04506

**Guardian Silnark** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua)

NPC candidates 114557

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 5 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L3) Xatyl, watch, goes · greeting, question |
| event\_waypoint\_arrive · 2>5 | e.wp == 5 → rand == 1 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L6) invasion, planning, another, giants, rumors • [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L7) Kin, Erepon, prepared, anyone, attack, agree, throw · conflict • [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L8) Aye, devastating, attackers, prepared, welcome, herald · greeting • [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L9) Farewell, rounds, watch • [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L10) Farewell |
| event\_waypoint\_arrive · 2>11 | e.wp == 5 → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L12) creatures, watchful, rumors, shrine, goes • [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L13) dangerous, defended, others, shrine • [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L14) creatures, fearsome, dragons, herald, killed • [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L15) Aye, Kin, fairwell |
| event\_waypoint\_arrive · 17 | e.wp == 13 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L18) Kin, Sarot, goes · greeting, question |
| event\_waypoint\_arrive · 17>20 | e.wp == 13 → rand1 == 1 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L21) visitors, meeting, herald, later, today • [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L22) Kin, Sarot, accompany, meeting · question • [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L23) Synarus, return, await, leave, fine · request, standing |
| event\_waypoint\_arrive · 17>24 | e.wp == 13 → rand1 == 2 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L25) Velium, servants, trouble, having, cubes, taste |
| event\_waypoint\_arrive · 17>26 | e.wp == 13 → otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L27) nothing, today, goes • [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Silnark.lua#L28) Indeed, someone, hoping, hear, news |

## T04507

**Guardian Synarus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Synarus.lua)

NPC candidates 114519

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Synarus.lua#L3) watching, scowls, door, goes |

## T04508

**Guardian Tion** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Tion.lua)

NPC candidates 114499

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Tion.lua#L3) Move, disturb, along, watch |

## T04509

**Guardian Xatyl** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Xatyl.lua)

NPC candidates 114477

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Xatyl.lua#L3) Erepon, shrugs, looks |

## T04510

**Guardian Xilac** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Xilac.lua)

NPC candidates 114559

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Guardian_Xilac.lua#L3) suspicious, dashing, mighty, velium, flesh · greeting · variable |

## T04511

**Jaylorx** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jaylorx.lua)

NPC candidates 114497

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jaylorx.lua#L3) Watch, Yelinak, keeps, small, water, fish · warning |

## T04512

**Jendavudd Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua)

NPC candidates 114613

**Inputs** · hail / warrior / battle / helm / breastplate / armplate / bracer / gauntlet / greave / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Unadorned Plate Helmet #24961 → Crown of the Myrmidon #31182 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Unadorned Breastplate #24956 → Breastplate of the Myrmidon #31183 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Unadorned Plate Vambraces #24958 → Vambraces of the Myrmidon #31184 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Unadorned Plate Bracer #24960 → Bracer of the Myrmidon #31185 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Unadorned Plate Gauntlets #24962 → Gauntlets of the Myrmidon #31186 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Unadorned Plate Greaves #24957 → Greaves of the Myrmidon #31187 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Unadorned Plate Boots #24959 → Boots of the Myrmidon #31188 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \<= 1 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L19) powerful, service, warrior, leave, seek · directions, greeting, standing |
| event\_say · 17>20 | player:GetFaction(NPC) \<= 1 → e.message:findi("warrior") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L21) Excellent, Life, ferocity, strength, battles, admire, series · question |
| event\_say · 17>22 | player:GetFaction(NPC) \<= 1 → e.message:findi("battle") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L23) Instead, breastplate, handsomely, armplates, gauntlets, retrieve · hunt, gratitude |
| event\_say · 17>24 | player:GetFaction(NPC) \<= 1 → e.message:findi("helm") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L25) unadorned, crushed, require, helmet, pieces · request |
| event\_say · 17>26 | player:GetFaction(NPC) \<= 1 → e.message:findi("breastplate") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L27) breastplate, discipline, unadorned, diamonds, flawless · request |
| event\_say · 17>28 | player:GetFaction(NPC) \<= 1 → e.message:findi("armplate") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L29) throughout, armplates, unadorned, vambraces, emeralds · question |
| event\_say · 17>30 | player:GetFaction(NPC) \<= 1 → e.message:findi("bracer") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L31) Bracers, Retrieve, components, unadorned, emeralds, crushed, mighty · request, question |
| event\_say · 17>32 | player:GetFaction(NPC) \<= 1 → e.message:findi("gauntlet") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L33) Mighty, obliterating, gauntlets, unadorned, crushed, require · question |
| event\_say · 17>34 | player:GetFaction(NPC) \<= 1 → e.message:findi("greave") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L35) Strength, Gather, advantage, important, sapphires, unadorned, leggings · request, question |
| event\_say · 17>36 | player:GetFaction(NPC) \<= 1 → e.message:findi("boot") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L37) unadorned, crushed, gotten, marble, pieces |
| event\_say · 39 | otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jendavudd_Fe-Dhar.lua#L40) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04513

**Jualicn** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jualicn.lua)

NPC candidates 114614

**Inputs** · hail / Teachings of Relinar / treasure / descendants of Relinar / I am ready to receive the lexicon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jualicn.lua#L3) chambers, trusted, brings, unless, today · greeting, question · variable |
| event\_say · 4 | e.message:findi("Teachings of Relinar") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jualicn.lua#L5) \[descendants of Relinar / treasure\] · Relinar, However, descendants, descendant, teachings, wasteland, blessing · request, directions |
| event\_say · 6 | e.message:findi("treasure") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jualicn.lua#L7) Lawyla, descendants, admittance, truthful, ancient, believe · request, standing • SummonCursorItem Jualicn's Token #1908 |
| event\_say · 9 | e.message:findi("descendants of Relinar") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jualicn.lua#L10) \[ready to receive the lexicon\] · Another, Excellent, Lexicon, Relinar, constructing, belongings, remembered, necessary, rearrange · request, question · variable |
| event\_say · 11 | e.message:findi("I am ready to receive the lexicon") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Jualicn.lua#L12) \[problems / with Kromzek spies\] · Combine, Relinar, Lawyla, Kromzek, teachings, problems, required, lexicon, having • SummonCursorItem Lexicon of Relinar #17061 |

## T04514

**Komawin Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua)

NPC candidates 114615

**Inputs** · hail / monk / cap / tunic / sleeve / bracer / glove / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Unadorned Leather Cap #24975 → White Lotus Headband #31189 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Unadorned Leather Tunic #24970 → White Lotus Chest Wraps #31190 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Unadorned Leather Sleeves #24972 → White Lotus Arm Wraps #31191 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Unadorned Leather Bracelet #24974 → White Lotus Wrist Wraps #31192 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Unadorned Leather Gloves #24976 → Fist of the White Lotus #31193 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Unadorned Leather Leggings #24971 → White Lotus Pants #31194 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Unadorned Leather Boots #24973 → White Lotus Slippers #31195 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L19) monkhood, yourself, chosen, call, path · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("monk") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L21) admirable, constant, leggings, physical, training |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("cap") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L23) exceptional, unadorned, crushed, leather, quality · request |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("tunic") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L25) Solid, mountains, unadorned, diamonds, flawless, imposing |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("sleeve") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L27) unadorned, emeralds, against, leather, sleeves · request |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L29) unadorned, bracelet, emeralds, crushed, leather · request, gratitude |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("glove") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L31) Subtle, everflowing, unadorned, complete, crushed, howling |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L33) Furnish, sapphires, unadorned, leggings, shelters, howling |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L35) Acquire, protection, unadorned, swiftest, crushed, leather |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Komawin_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04515

**Larquin Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua)

NPC candidates 114616

**Inputs** · hail / beastlord / cap / tunic / sleeve / bracer / glove / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Unadorned Leather Cap #24975 → Savage Helm #5446 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Unadorned Leather Tunic #24970 → Savage Chestguard #5447 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Unadorned Leather Sleeves #24972 → Savage Armband #5448 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Unadorned Leather Bracelet #24974 → Savage Bracer #5449 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Unadorned Leather Gloves #24976 → Savage Gloves #5450 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Unadorned Leather Leggings #24971 → Savage Leggings #5451 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Unadorned Leather Boots #24973 → Savage Boots #5452 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L19) Beastlord, yourself, looking, beasts, world, call · greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("beastlord") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L21) Beastlord, equipment, leggings, sleeves, waiting, arrive · standing |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("cap") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L23) exceptional, unadorned, crushed, leather, quality · request |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("tunic") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L25) Solid, mountains, unadorned, diamonds, flawless, imposing |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("sleeve") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L27) unadorned, emeralds, against, leather, sleeves · request |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L29) unadorned, bracelet, emeralds, crushed, leather · request, gratitude |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("glove") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L31) Subtle, everflowing, unadorned, complete, crushed, howling |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L33) Furnish, sapphires, unadorned, leggings, shelters, howling |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L35) Acquire, protection, unadorned, swiftest, crushed, leather |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Larquin_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04516

**Lawyla** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lawyla.lua)

NPC candidates 114617

**Inputs** · hail / art of sorcery / avenge / prove my allegiance / lorekeeper / problem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lawyla.lua#L3) \[study the art of sorcery\] · congratulate, appearance, adventure, obviously, traveled · greeting, question · variable |
| event\_say · 4 | e.message:findi("art of sorcery") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lawyla.lua#L5) \[wish to avenge Hsagra\] · Hsagra, Kromzek, Porlos, Unfortunately, Giants, Yelinak, King, Tormax, discovered, interested, extremely, powerful, terrible · hunt, question |
| event\_say · 6 | e.message:findi("avenge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lawyla.lua#L7) \[wish to prove your allegiance\] · Kromzek, allegiance, accompany, dangerous, educating, existence · directions, question |
| event\_say · 8 | e.message:findi("prove my allegiance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lawyla.lua#L9) \[lorekeeper\] · Kromzek, First, Relinar, individually, lorekeeper, recreating, necessary, teachings · directions |
| event\_say · 10 | e.message:findi("lorekeeper") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lawyla.lua#L11) Jualicn, Ask, Relinar, Hsagra, Until, Kromzek, annihilation, rediscovered, discussion, acquiring, teachings · directions |
| event\_say · 12 | e.message:findi("problem") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lawyla.lua#L13) Jualicn, Kromzek, Relinar, Hsagra, Helssen, components, creatures, necessary, teachings, treasures · request, hunt, greeting, standing · variable |
| event\_trade · 20 | Head of a Kromzek Spy #1897 + Teachings of Relinar #1898 + Scale of Hsagra #1899 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lawyla.lua#L21) Kin, Hsagra, Yelinak's, determination, assisting, commended, tormented, farewell · gratitude, greeting · variable • Faction Claws of Veeshan #430 100 • Faction Yelinak #436 25 • Faction Kromzek #448 -50 • QuestReward Spell: Hsagra's Wrath #19470 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04517

**Lord Yelinak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua)

NPC candidates 114618

**Inputs** · hail / prove / treasure

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 200 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L4) Word, destructive, intentions, challenge, honorable, interest · greeting, standing, question |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L6) dedication, discuss, matters, cause, prove |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 10>11 | e.message:findi("prove") → player:GetFactionValue(NPC) \>= 200 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L12) Storm, King, Tormax, Kael, Veeshan, disgraces, children, vileness, actions, balance · request, directions |
| event\_say · 10>13 | e.message:findi("prove") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L14) dedication, discuss, matters, cause, prove |
| event\_say · 10>15 | e.message:findi("prove") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L16) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 18>19 | e.message:findi("treasure") → player:GetFactionValue(NPC) \>= 200 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L20) Back, Although, imperceptible, enchanted, evolution, feathered, relatives · request, directions, standing |
| event\_say · 18>21 | e.message:findi("treasure") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L22) dedication, discuss, matters, cause, prove |
| event\_say · 18>23 | e.message:findi("treasure") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 32 | King Tormax's Head #30516 |  |
| event\_trade · 32>33 | King Tormax's Head #30516 → player:GetFactionValue(NPC) \>= 200 | [L34 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L34) \[treasure\] · King, Tormax, Yelinak, Obviously, Finally, Nevertheless, all-encompassing, grandfather's, descendent, despicable, completed · gratitude, conflict • Faction Yelinak #436 50 • Faction Claws of Veeshan #430 25 • Faction King Tormax #429 -25 • QuestReward Clawed Griffin Sword #29647 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Clawed Griffin Sword #29647 |  |
| event\_trade · 40>41 | Clawed Griffin Sword #29647 → player:GetFactionValue(NPC) \>= 200 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L42) Tormaxs, enchantment, fashioned, gathered, powerful, casters • QuestReward White Dragonscale Boots #29645 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 45 | White Dragonscale Boots #29645 |  |
| event\_trade · 45>46 | White Dragonscale Boots #29645 → player:GetFactionValue(NPC) \>= 200 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L47) protection, enchanted, created, fragile, priests • QuestReward White Dragon Helm #29648 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 50 | White Dragon Helm #29648 |  |
| event\_trade · 50>51 | White Dragon Helm #29648 → player:GetFactionValue(NPC) \>= 200 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lord_Yelinak.lua#L52) Back, Although, imperceptible, enchanted, evolution, feathered, relatives · request, directions, standing • QuestReward Clawed Griffin Sword #29647 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04518

**Lothieder Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua)

NPC candidates 114619

**Inputs** · hail / enchanter / cap / robe / sleeve / wristband / glove / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | silk\_helmet 3 × Crushed Flame Opal #25837 + Tattered Silk Turban #24982 → Illusionist's Headband #31175 · 100 XP |
| file · - | — | silk\_chest 3 × Pristine Emerald #25807 + Tattered Silk Robe #24977 → Illusionist's Robe #31176 · 100 XP |
| file · - | — | silk\_arms 3 × Flawed Topaz #25818 + Tattered Silk Sleeves #24979 → Illusionist's Sleeves #31177 · 100 XP |
| file · - | — | silk\_bracer 3 × Crushed Onyx Sapphire #25841 + Tattered Silk Wristband #24981 → Illusionist's Wristguard #31178 · 100 XP |
| file · - | — | silk\_gloves 3 × Crushed Topaz #25832 + Tattered Silk Gloves #24983 → Illusionist's Gloves #31179 · 100 XP |
| file · - | — | silk\_legs 3 × Nephrite #25816 + Tattered Silk Pantaloons #24978 → Illusionist's Pantaloons #31180 · 100 XP |
| file · - | — | silk\_boots 3 × Crushed Jaundice Gem #25829 + Tattered Silk Boots #24980 → Illusionist's Slippers #31181 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L19) enchanters, themselves, call, seek · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("enchanter") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L21) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("cap") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L23) tattered, crushed, receive, require, turban |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("robe") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L25) exquisite, emeralds, exchange, pristine, tattered |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("sleeve") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L27) tattered, durable, sleeves, flawed, fetch · request |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("wristband") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L29) sapphires, wristband, crafting, requires, tattered · request |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("glove") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L31) tattered, crushed, gloves, return, three · request, directions |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L33) pantaloons, leggings, nephrite, provided, tattered |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L35) jaundice, tattered, crushed, receipt, supple |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lothieder_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04519

**Lyphor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lyphor.lua)

NPC candidates 114460

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Lyphor.lua#L3) concentrate, making, racket, voice, down · variable |

## T04520

**Merec** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Merec.lua)

NPC candidates 114433

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Merec.lua#L3) Hah, Osino, beleve, trying, teach |

## T04521

**Nalelin Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua)

NPC candidates 114620

**Inputs** · hail / submit / coif / breastplate / sleeve / bracer / gauntlet / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Unadorned Chain Coif #24968 → Golden Leaf Helm #31112 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Unadorned Chain Tunic #24963 → Golden Leaf Breastplate #31113 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Unadorned Chain Sleeves #24965 → Golden Leaf Vambraces #31114 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Unadorned Chain Bracer #24967 → Golden Leaf Bracer #31115 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Unadorned Chain Gauntlets #24969 → Golden Leaf Gauntlets #31116 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Unadorned Chain Leggings #24964 → Golden Leaf Greaves #31117 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Unadorned Chain Boots #24966 → Golden Leaf Boots #31118 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L19) protecting, stronger, forests, become, ranger · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("submit") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L21) Nature's, breastplate, gauntlets, leggings, struggle, woodland |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("coif") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L23) unadorned, elements, precious, crushed, protect |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L25) Even, breastplate, components, protection, unadorned, diamonds · request |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("sleeve") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L27) diligence, unadorned, emeralds, require, sleeves |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L29) unadorned, bracelet, emeralds, forearms, crushed · request |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("gauntlet") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L31) gauntlets, unadorned, crushed, chain, grant · request |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L33) continues, sapphires, unadorned, leggings, struggle · request, directions, question |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L35) unadorned, crushed, require, marble, pieces |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Nalelin_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04522

**Norsirx** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Norsirx.lua)

NPC candidates 114578

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Norsirx.lua#L3) unfortunate, occasional, quarters, traveler, treasure · greeting |

## T04523

**Ocoenydd Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua)

NPC candidates 114621

**Inputs** · hail / magician / cap / robe / sleeve / wristband / glove / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | silk\_helmet 3 × Crushed Flame Opal #25837 + Tattered Silk Turban #24982 → Prestidigitator's Headband #31168 · 100 XP |
| file · - | — | silk\_chest 3 × Pristine Emerald #25807 + Tattered Silk Robe #24977 → Prestidigitator's Robe #31169 · 100 XP |
| file · - | — | silk\_arms 3 × Flawed Topaz #25818 + Tattered Silk Sleeves #24979 → Prestidigitator's Sleeves #31170 · 100 XP |
| file · - | — | silk\_bracer 3 × Crushed Onyx Sapphire #25841 + Tattered Silk Wristband #24981 → Prestidigitator's Wristband #31171 · 100 XP |
| file · - | — | silk\_gloves 3 × Crushed Topaz #25832 + Tattered Silk Gloves #24983 → Prestidigitator's Gloves #31172 · 100 XP |
| file · - | — | silk\_legs 3 × Nephrite #25816 + Tattered Silk Pantaloons #24978 → Prestidigitator's Trousers #31173 · 100 XP |
| file · - | — | silk\_boots 3 × Crushed Jaundice Gem #25829 + Tattered Silk Boots #24980 → Prestidigitator's Boots #31174 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L19) themselves, magicians, magician, little, call · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("magician") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L21) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("cap") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L23) tattered, crushed, receive, require, turban |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("robe") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L25) exquisite, emeralds, exchange, pristine, tattered |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("sleeve") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L27) tattered, durable, sleeves, flawed, fetch · request |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("wristband") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L29) sapphires, wristband, crafting, requires, tattered · request |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("glove") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L31) tattered, crushed, gloves, return, three · request, directions |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L33) pantaloons, leggings, nephrite, provided, tattered |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L35) jaundice, tattered, crushed, receipt, supple |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ocoenydd_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04524

**Oglard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua)

NPC candidates 114622

**Inputs** · hail / thank you / no I have not / yes I have / help / who are the one / comrade / his name / returned / will investigate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L4) provided, ancient, passage, sanctum, service · greeting · variable |
| event\_say · 2>5 | player:GetFaction(NPC) \< 2 → e.message:findi("thank you") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L6) Quite, Oglard's, impressed, judgement, creature, nobility, suddenly · question · variable |
| event\_say · 2>7 | player:GetFaction(NPC) \< 2 → e.message:findi("no I have not") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L8) Hmmm, information, brighter, quickly, travels, wurm's · gratitude • Faction Claws of Veeshan #430 -200 |
| event\_say · 2>10 | player:GetFaction(NPC) \< 2 → e.message:findi("yes I have") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L11) Dragons, carefully, beliefs, earlier, studies, battle |
| event\_say · 2>12 | player:GetFaction(NPC) \< 2 → e.message:findi("help") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L13) Dragon, Veeshan, Even, preperation, corporeal, greatest, however, spirits · conflict |
| event\_say · 2>14 | player:GetFaction(NPC) \< 2 → e.message:findi("who are the one") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L15) Dragon, transcend, befallen, comrades, confined, greatest |
| event\_say · 2>16 | player:GetFaction(NPC) \< 2 → e.message:findi("comrade") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L17) Dragon, Ring, Scale, Without, bloodline, centuries, eternally, helpless, memories · gratitude |
| event\_say · 2>18 | player:GetFaction(NPC) \< 2 → e.message:findi("his name") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L19) Unfortunately, 2, Lord, Yelinak, Apparently, continent, libraries, surprised, tormented, possible · directions, conflict |
| event\_say · 2>20 | player:GetFaction(NPC) \< 2 → e.message:findi("returned") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L21) Eastern, Wastes, Krom, Zek, Chances, Caldoin, Found, Keyno, investigate, protruding, continues, witnessed, recorded · question |
| event\_say · 2>22 | player:GetFaction(NPC) \< 2 → e.message:findi("will investigate") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L23) Begin, Giants, remembered, themselves, greatful, interest, restless · request, directions |
| event\_say · 25 | otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L26) nothing, likes, speak |
| event\_trade · 33 | Onyxbrand #1837 | [L34 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L34) Wurm's, Garzicor, Oglard, Garzicor's, Speak, 2, immediately, remembrance, attention, emotional, combined · request, directions, conflict · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Dragon Crafted Urn #17050 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | player:GetFaction(NPC) \< 2 and Dragon Crafted Urn #1887 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Oglard.lua#L40) Eldriaks, Dhar, confirmed, continue, striving, decided, started · request, gratitude · variable • QuestReward Dragon Crafted Urn #2053 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04525

**Onerind Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua)

NPC candidates 114623

**Inputs** · hail / armor / helm / breastplate / armplate / bracer / gauntlet / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Unadorned Plate Helmet #24961 → Blood Lord's Crown #31098 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Unadorned Breastplate #24956 → Blood Lord's Breastplate #31099 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Unadorned Plate Vambraces #24958 → Blood Lord's Vambraces #31100 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Unadorned Plate Bracer #24960 → Blood Lord's Bracer #31101 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Unadorned Plate Gauntlets #24962 → Blood Lord's Gauntlets #31102 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Unadorned Plate Greaves #24957 → Blood Lord's Greaves #31103 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Unadorned Plate Boots #24959 → Blood Lord's Boots #31104 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \<= 1 → e.message:findi("hail") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L19) shadowknight, exquisite, address, corpse, pretty · standing, question |
| event\_say · 17>20 | player:GetFaction(NPC) \<= 1 → e.message:findi("armor") | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L21) breastplate, transparent, components, armplates, gauntlets |
| event\_say · 17>22 | player:GetFaction(NPC) \<= 1 → e.message:findi("helm") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L23) immediately, comprehend, beginning, unadorned, crushed · question |
| event\_say · 17>24 | player:GetFaction(NPC) \<= 1 → e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L25) Nothing, insignificant, breastplate, perfection, unadorned, diamonds · trade |
| event\_say · 17>26 | player:GetFaction(NPC) \<= 1 → e.message:findi("armplate") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L27) components, armplates, unadorned, vambraces, emeralds · request |
| event\_say · 17>28 | player:GetFaction(NPC) \<= 1 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L29) decoration, unadorned, emeralds, bracers, crushed · standing |
| event\_say · 17>30 | player:GetFaction(NPC) \<= 1 → e.message:findi("gauntlet") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L31) Fetch, yourselves, gauntlets, important, unadorned, attempts · request, question |
| event\_say · 17>32 | player:GetFaction(NPC) \<= 1 → e.message:findi("legging") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L33) Legs, Don't, Leave, sapphires, unadorned, brethren, consider, favorite · standing, question |
| event\_say · 17>34 | player:GetFaction(NPC) \<= 1 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L35) Three, unadorned, acquire, crushed, prattle, marble · standing, question |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Onerind_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04526

**Osino** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Osino.lua)

NPC candidates 114539

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Osino.lua#L3) distract, further, trying, teach · standing |

## T04560

**player** · quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 3>4 | door\_id == 225 → NPC:HasItem(28602) and not NPC:KeyRingCheck(28602) | KeyRingAdd 28602 |
| event\_click\_door · 3>7 | door\_id == 225 → NPC:KeyRingCheck(28602) | MoveGroup MoveGroup NPC.Group, NPC, NPC.X, NPC.Y, NPC.Z, 75, 894, -942, 315, 5 |
| MoveGroup · 14>20>22 | frozen\_group.valid → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 117, tgt\_x, tgt\_y, tgt\_z, tgt\_h |
| MoveGroup · 28 | otherwise | MovePC 117, tgt\_x, tgt\_y, tgt\_z, tgt\_h |

## T04527

**Propron** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Propron.lua)

NPC candidates 114451

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Propron.lua#L3) bothering, trying, study, stop |

## T04528

**Pyrox** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Pyrox.lua)

NPC candidates 114435

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Pyrox.lua#L3) Skyshrine, possessions, belongings, traveler, friend, keeper · greeting |

## T04529

**Qynydd Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua)

NPC candidates 114624

**Inputs** · hail / druid / cap / tunic / sleeve / bracer / glove / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | priest\_helmet 3 × Crushed Onyx Sapphire #25841 + Unadorned Leather Cap #24975 → Woven Grass Headband #31147 · 100 XP |
| file · - | — | priest\_chest 3 × Black Marble #25805 + Unadorned Leather Tunic #24970 → Woven Grass Chestguard #31148 · 100 XP |
| file · - | — | priest\_arms 3 × Jaundice Gem #25815 + Unadorned Leather Sleeves #24972 → Woven Grass Vambraces #31149 · 100 XP |
| file · - | — | priest\_bracer 3 × Crushed Opal #25836 + Unadorned Leather Bracelet #24974 → Woven Grass Bracelet #31150 · 100 XP |
| file · - | — | priest\_gloves 3 × Crushed Lava Ruby #25840 + Unadorned Leather Gloves #24976 → Woven Grass Gauntlets #31151 · 100 XP |
| file · - | — | priest\_legs 3 × Chipped Onyx Sapphire #25827 + Unadorned Leather Leggings #24971 → Woven Grass Greaves #31152 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L19) yourself, manling, calls, druid, call · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \< 2 → e.message:findi("druid") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L21) admirable, guardian, leggings, nature's, struggle · directions |
| event\_say · 17>22 | player:GetFaction(NPC) \< 2 → e.message:findi("cap") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L23) exceptional, ingredients, sapphires, unadorned, crushed · request |
| event\_say · 17>24 | player:GetFaction(NPC) \< 2 → e.message:findi("tunic") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L25) unadorned, leather, gained, marble, nature |
| event\_say · 17>26 | player:GetFaction(NPC) \< 2 → e.message:findi("sleeve") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L27) unadorned, jaundice, protects, leather, protect · request |
| event\_say · 17>28 | player:GetFaction(NPC) \< 2 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L29) unadorned, bracelet, crushed, leather, require · gratitude |
| event\_say · 17>30 | player:GetFaction(NPC) \< 2 → e.message:findi("glove") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L31) unadorned, complete, elements, crushed, leather |
| event\_say · 17>32 | player:GetFaction(NPC) \< 2 → e.message:findi("legging") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L33) Furnish, sapphires, unadorned, leggings, chipped, leather |
| event\_say · 17>34 | player:GetFaction(NPC) \< 2 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L35) Acquire, protection, unadorned, emeralds, swiftest, crushed |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Qynydd_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04530

**Ralgyn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua)

NPC candidates 114098

**Inputs** · hail / worries / promise / broken / training / patrol / kardakor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 1000 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L4) quarters, treasure, greater, someone, worries · directions, greeting, question · variable |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L6) dedication, discuss, matters, cause, prove |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 10>11 | e.message:findi("worries") → player:GetFactionValue(NPC) \>= 1000 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L12) intentions, dragonkin, anything, quarters, against |
| event\_say · 10>13 | e.message:findi("worries") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L14) dedication, discuss, matters, cause, prove |
| event\_say · 10>15 | e.message:findi("worries") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L16) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 18>19 | e.message:findi("promise") → player:GetFactionValue(NPC) \>= 1000 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L20) Faliana, wingmate, promise, broken, feel, made |
| event\_say · 18>21 | e.message:findi("promise") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L22) dedication, discuss, matters, cause, prove |
| event\_say · 18>23 | e.message:findi("promise") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("broken") → player:GetFactionValue(NPC) \>= 1000 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L28) Faliana, Faliana's, Talisman, Glanitar, whereabouts, concerned, behavior, happened, involved · directions |
| event\_say · 26>29 | e.message:findi("broken") → player:GetFactionValue(NPC) \>= 0 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L30) dedication, discuss, matters, cause, prove |
| event\_say · 26>31 | e.message:findi("broken") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L32) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 34>35 | e.message:findi("training") → player:GetFactionValue(NPC) \>= 1000 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L36) Glanitar, Wurm, Patrol, Even, Although, accomplishments, development, involvement, practicing, progressed · request, standing |
| event\_say · 34>37 | e.message:findi("training") → player:GetFactionValue(NPC) \>= 0 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L38) dedication, discuss, matters, cause, prove |
| event\_say · 34>39 | e.message:findi("training") → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L40) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 42>43 | e.message:findi("patrol") → player:GetFactionValue(NPC) \>= 1000 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L44) \[Kardakor\] · Divide, Kardakor, collection, dragonkind, discovery, intruders, labyrinth |
| event\_say · 42>45 | e.message:findi("patrol") → player:GetFactionValue(NPC) \>= 0 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L46) dedication, discuss, matters, cause, prove |
| event\_say · 42>47 | e.message:findi("patrol") → otherwise | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L48) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 50>51 | e.message:findi("kardakor") → player:GetFactionValue(NPC) \>= 1000 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L52) Kardakor, Warrior, Giants, developing, techniques, respected, champion, fighters |
| event\_say · 50>53 | e.message:findi("kardakor") → player:GetFactionValue(NPC) \>= 0 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L54) dedication, discuss, matters, cause, prove |
| event\_say · 50>55 | e.message:findi("kardakor") → otherwise | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L56) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 64 | player:GetFactionValue(NPC) \>= 1000 and Glanitar's Imbued Talisman #1866 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ralgyn.lua#L65) Mother, However, Circlet, Faliana, Sadly, unquestioned, whereabouts, assistance, dedication, symbolizes · request, gratitude, conflict · variable • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • QuestReward Circlet of the Falinkan #1867 · XP 10000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04531

**Ruru the Cook** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ruru_the_Cook.lua)

NPC candidates 114496

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ruru_the_Cook.lua#L3) Hmm, Ruru, Best, introduce, stranger, cooking, myself, lands · question |
| event\_say · 2>4 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114467) | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ruru_the_Cook.lua#L5) Boysenberry, Roasted, Walrus, Plum, Sauce, laughs, prefer • [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ruru_the_Cook.lua#L6) Don't, prefered, cuisine, started, laughs |
| event\_say · 2>7 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114639) | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ruru_the_Cook.lua#L8) Boysenberry, Roasted, Walrus, Plum, Sauce, laughs, prefer • [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ruru_the_Cook.lua#L9) Don't, prefered, cuisine, started, laughs |

## T04532

**Sarot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sarot.lua)

NPC candidates 114554

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sarot.lua#L3) Leave, concentrate, trying · standing · variable |

## T04533

**Sentry Drahs** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Drahs.lua)

NPC candidates 114454

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Drahs.lua#L3) wandering, careful, gotten, lost, maze · warning |

## T04534

**Sentry Dumtew** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Dumtew.lua)

NPC candidates 114517

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Dumtew.lua#L3) Lord, Yelinak, Kin, created, protect, serve |

## T04535

**Sentry Emil** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Emil.lua)

NPC candidates 114544

**Inputs** · hail / interest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Emil.lua#L3) Kin, interested, yourselves, strangers, proving, friend · greeting, question |
| event\_say · 4 | e.message:findi("interest") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Emil.lua#L5) Kragen, Morshire, Skyshrine, Tunare, Court, Wakening, Eysa, Florawhisper, indicating, performing, residence, retreated, assigned · request, gratitude, question • SummonCursorItem Note to Tunare's Court #29067 |
| event\_trade · 13 | Eysa's Token #29623 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Emil.lua#L14) Skyshrine, Continue, Farewell, appreciated, superiors, citizens, greatest, greater · gratitude · variable • Faction Claws of Veeshan #430 1 • Faction Yelinak #436 1 • Faction Kromzek #448 -1 • QuestReward none · XP 1000 · coin 7c 7s 8g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04536

**Sentry Enots** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua)

NPC candidates 114566

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L3) Halt, Kin, Yelinak, forewarned, themselves, servants, enemies, beyond · directions |
| event\_say · 2>4 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114581) | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L5) Sky, Shrine, journeying, herald, speak, best, deep |
| event\_trade · 14 | helmet \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L16) yourself, proving • Faction Claws of Veeshan #430 15 • Faction Yelinak #436 3 • Faction Kromzek #448 -7 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 29 | e.wp == 10 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L30) Pardon, intrusion, master, gate, news · request |
| event\_waypoint\_arrive · 29>31 | e.wp == 10 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114343) | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L32) Enots, news · request, question • [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L33) Kcor, attempting, outsiders, arrived, discern, intent • [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L34) Guardian, Selbbep, information, outsiders, alarming, council, meeting · request, gratitude • [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L35) Kin, master, obey • [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L36) lord · standing |
| event\_waypoint\_arrive · 38 | e.wp == 21 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Enots.lua#L39) Herald, Ziglark, Whisperwing, outsiders, audience, waiting, wishes, keep |

## T04537

**Sentry Hubniq** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Hubniq.lua)

NPC candidates 114510

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Hubniq.lua#L3) Move, stranger, chatter, along |

## T04538

**Sentry Iglotn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Iglotn.lua)

NPC candidates 114515

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Iglotn.lua#L3) Move, along |

## T04478

**Sentry Kale** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Sentry_Kale.lua)

NPC candidates 114002

**Inputs** · hail / friend

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Sentry_Kale.lua#L3) outsiders, become, friend, travel, heard · directions, question |
| event\_say · 4 | e.message:findi("friend") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Sentry_Kale.lua#L5) Wenglawks, Kael, 100, information, concerning, importance, strategist, assisting · request, trade • SummonCursorItem Note to Wenglawks #29068 |
| event\_trade · 13 | a spy report #29065 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23Sentry_Kale.lua#L14) Zek, Soon, Hopefully, frightening, infiltrate, encounter, gratitude, ourselves · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Dragon Tooth Choker #29050 · XP 5000 · coin math.random(10)c math.random(10)s math.random(10)g math.random(0,10)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04539

**Sentry Kale** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kale.lua)

NPC candidates 114590

**Inputs** · hail / prove

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kale.lua#L3) Seek, yourself, amongst, prove, home, task · directions, question |
| event\_say · 4 | e.message:findi("prove") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kale.lua#L5) Lately, dwindling, eliminate, pilfering, amongst, capable · request, directions, gratitude |
| event\_trade · 13 | Velium Spider Leg #29080 + Velium Spider Leg #29080 + Velium Spider Leg #29080 + Velium Spider Leg #29080 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kale.lua#L14) Excellent, payment, reward, work · request, gratitude · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Ring of the Chameleon #29063 · XP 5000 · coin math.random(10)c math.random(10)s math.random(10)g math.random(0,10)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04540

**Sentry Kale** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kale_.lua)

NPC candidates 114003

**Inputs** · hail / willing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kale_.lua#L3) Skyshrine, assistance, strangers, willing, heard, task · question |
| event\_say · 4 | e.message:findi("willing") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kale_.lua#L5) Word, Coldain, Deliver, 50, Ungdin, arranged, complete, platinum, shipment, supplies · request, gratitude, trade • SummonCursorItem Velium Delivery Note #1725 |
| event\_trade · 14 | A shipment of Velium Ore #29064 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kale_.lua#L15) gratitude, loyalty, accept, needed, people · gratitude · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Bracer of Hammerfal #1727 · XP 5000 · coin math.random(10)c math.random(10)s math.random(10)g math.random(0,10)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04541

**Sentry Kaop** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kaop.lua)

NPC candidates 114558

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kaop.lua#L3) dashing, footing, watch, fall, i've |

## T04542

**Sentry Kcor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua)

NPC candidates 114581

**Inputs** · hail / worthy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L3) Halt, Hmmm, Kin, outsiders, strangers, amongst, manner, worthy · standing, question |
| event\_say · 2>4 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114566) and eq.get\_entity\_list():GetMobByNpcTypeID(114566).X == -686 and eq.get\_entity\_list():GetMobByNpcTypeID(114566).Y == 50 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L5) Outsiders, outsider, dragons, trusted, forced, flee • [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L6) Kragen, Morshire, Kin, themselves, strangers, amongst, chance, unlike · request, standing • [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L7) Kcor |
| event\_say · 9 | e.message:findi("worthy") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L10) Velious, Kin, warriors, colder, finest, giants, hearts · request, hunt |
| event\_say · 9>11 | e.message:findi("worthy") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(114566) and eq.get\_entity\_list():GetMobByNpcTypeID(114566).X == -686 and eq.get\_entity\_list():GetMobByNpcTypeID(114566).Y == 50 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L12) Herald, Kcor, return, speak, gate · request • [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L14) Enots, Lord, Yelinak, invaders, arrive, hide, post |
| event\_trade · 26 | helmet \> 0 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L29) yourself, proving • Faction Claws of Veeshan #430 15 • Faction Yelinak #436 3 • Faction Kromzek #448 -7 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | storm\_toe \> 0 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L39) collection, trouble, nicely, reward, small · gratitude • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 2 • Faction Kromzek #448 -5 • QuestReward none · XP 10000 · coin math.random(10)c math.random(10)s math.random(10)g math.random(10)p |
| event\_trade · 46 | assignment \> 0 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L48) Ahhh, interloper, eradicate, people, reward, status · gratitude · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward none · XP 5000 · coin math.random(10)c math.random(10)s math.random(10)g math.random(5)p |
| event\_trade · 55 | frost\_toe \> 0 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Kcor.lua#L57) collection, trouble, nicely, reward, small · gratitude • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward none · XP 5000 · coin math.random(10)c math.random(10)s math.random(10)g math.random(5)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04543

**Sentry Maof** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Maof.lua)

NPC candidates 114468

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Maof.lua#L3) They've, getting, hostile, lately, cubes, watch · warning |

## T04544

**Sentry Nalox** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Nalox.lua)

NPC candidates 114466

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Nalox.lua#L3) hostiles, watch, keep, talk |

## T04545

**Sentry Plaxgc** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Plaxgc.lua)

NPC candidates 114486

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Plaxgc.lua#L3) Beware, arrivals, hostile, gotten, cubes, since · warning |

## T04546

**Sentry Rotiart** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Rotiart.lua)

NPC candidates 114626

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Dispelling device #29626 | AddToHateList player, 1 • spawn2 a\_kromzek\_spy · 114004, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04547

**Sentry Trid** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Trid.lua)

NPC candidates 114529

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Trid.lua#L3) perform, begone, duties · standing |

## T04548

**Sentry Wegylx** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Wegylx.lua)

NPC candidates 114580

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Wegylx.lua#L3) Ogard, father, rumor, young, lost, maze · directions |

## T04549

**Sentry Zalgoty** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Zalgoty.lua)

NPC candidates 114495

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Sentry_Zalgoty.lua#L3) Don't, attention, anything, caught, velium, duty · trade |

## T04550

**Suez** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Suez.lua)

NPC candidates 114553

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Suez.lua#L3) Can't, busy · question |

## T04551

**Supreme Laochsmith Psorin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua)

NPC candidates 114014

**Inputs** · hail / special helm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L3) \[special helm\] · Shrine, Mother, unfortunate, understand, blessings, scaleless, addition · variable |
| event\_say · 4 | e.message:findi("special helm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L5) Using, Shrine, Blood, Lord's, Crown, Scaled, Knight's, Helm, Twilight, Akkirus, Risen, Cowl, Mortality, Frostreaver's · request, conflict · variable |
| event\_trade · 12 | Akkirus' Crown of the Risen #31140 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L13) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • QuestReward Akkirus' Custom Crown of the Risen #31528 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 15 | Scaled Knight's Helm #31119 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L16) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • QuestReward Custom Scaled Knight's Helm #31526 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18 | Helm of Twilight #31133 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L19) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • QuestReward Custom Helm of Twilight #31527 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 21 | Blood Lord's Crown #31098 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L22) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • QuestReward Custom Blood Lord's Crown #31525 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Crown of the Myrmidon #31182 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L25) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • QuestReward Custom Crown of the Myrmidon #31529 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Cowl of Mortality #26025 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L28) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • QuestReward Custom Cowl of Mortality #2612 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Crown of the Kromzek Kings #25194 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L31) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • QuestReward Custom Crown of the Kromzek Kings #2611 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Frostreaver's Velium Crown #30507 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Supreme_Laochsmith_Psorin.lua#L34) Helm, Shrine, gratitude, service, accept, token · gratitude · variable • QuestReward Custom Frostreaver's Velium Crown #2610 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04552

**Telnaq** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Telnaq.lua)

NPC candidates 114532

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Telnaq.lua#L3) Lord, Yelinak, traveling, invasion, protect, levels, shrine · greeting · variable |

## T04479

**The Sleeper** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23The_Sleeper.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · - | — | [L236 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/%23The_Sleeper.lua#L236) Begone, slaying, insect · standing |

## T04553

**Umykith Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua)

NPC candidates 114628

**Inputs** · hail / outfit / helm / breastplate / armplate / bracer / gauntlet / greave / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Unadorned Plate Helmet #24961 → Helm of Twilight #31133 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Unadorned Breastplate #24956 → Breastplate of Twilight #31134 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Unadorned Plate Vambraces #24958 → Vambraces of Twilight #31135 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Unadorned Plate Bracer #24960 → Bracer of Twilight #31136 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Unadorned Plate Gauntlets #24962 → Gauntlets of Twilight #31137 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Unadorned Plate Greaves #24957 → Greaves of Twilight #31138 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Unadorned Plate Boots #24959 → Boots of Twilight #31139 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \<= 1 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L19) New, World, exchange, another, manners, stories, forget · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \<= 1 → e.message:findi("outfit") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L21) breastplate, armplates, comprised, gauntlets, bracers · request |
| event\_say · 17>22 | player:GetFaction(NPC) \<= 1 → e.message:findi("helm") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L23) unadorned, audience, presence, crushed, helmet |
| event\_say · 17>24 | player:GetFaction(NPC) \<= 1 → e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L25) Nothing, insignificant, breastplate, perfection, unadorned, diamonds · trade |
| event\_say · 17>26 | player:GetFaction(NPC) \<= 1 → e.message:findi("armplate") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L27) components, armplates, unadorned, vambraces, emeralds · request |
| event\_say · 17>28 | player:GetFaction(NPC) \<= 1 → e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L29) unadorned, emeralds, tactical, bracers, crushed |
| event\_say · 17>30 | player:GetFaction(NPC) \<= 1 → e.message:findi("gauntlet") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L31) gauntlets, unadorned, wouldn't, crushed, injured · request, question |
| event\_say · 17>32 | player:GetFaction(NPC) \<= 1 → e.message:findi("greave") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L33) Fetch, sapphires, unadorned, greaves, stained, flawed · request |
| event\_say · 17>34 | player:GetFaction(NPC) \<= 1 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L35) Three, unadorned, acquire, crushed, prattle, marble · standing, question |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Umykith_Fe-Dhar.lua#L38) Claws, Veeshan, dedication, prove, speak · directions |
| event\_trade · - | — | quest\_turn\_in e, 1, QUEST\_ITEMS, quest\_helper.skyshrine\_armor\_success |

## T04554

**Yaced** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Yaced.lua)

NPC candidates 114561

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Yaced.lua#L3) sorry, speak, today · directions, greeting · variable |

## T04555

**Ziglark Whisperwing** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ziglark_Whisperwing.lua)

NPC candidates 114343

**Inputs** · hail / mundane task / passage / worth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ziglark_Whisperwing.lua#L3) Herald, Lord, Yelinak, charged, mundane, trivial, dragon, taking · greeting · variable |
| event\_say · 4 | e.message:findi("mundane task") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ziglark_Whisperwing.lua#L5) First, Skyshrine, inhabitants, cleaning, keeping, orderly, passage · standing |
| event\_say · 6 | e.message:findi("passage") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ziglark_Whisperwing.lua#L7) Skyshrine, followers, allowed, passage, worth, hold |
| event\_say · 8 | e.message:findi("worth") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ziglark_Whisperwing.lua#L9) Wenglawks, Kael, Velious, Lately, 200, Skyshrine, acquaintance, disappeared, information, locations, movements · request, trade • SummonCursorItem Message to Wenglawks #28600 |
| event\_trade · 17 | Message to Herald #28601 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Ziglark_Whisperwing.lua#L18) Excellent, Skyshrine, information, courtyard, flaming, center, dragon · standing • QuestReward Shrine Key #28602 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04556

**Zynil** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Zynil.lua)

NPC candidates 114493

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyshrine/Zynil.lua#L3) someone, pester · question · variable |

