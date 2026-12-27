# The Wakening Land · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a faun](#t05496) · [a faun outcast](#t05497) · [a faun steward](#t05498) · [a frost giant laborer](#t05499) · [a frost giant sentinel](#t05500) · [a storm giant architect](#t05479) · [a storm giant escort](#t05501) · [a storm giant foreman](#t05480) · [a tar goo](#t05502) · [a tigeraptor](#t05503) · [a tigesaurous](#t05504) · [a troll mercenary](#t05505) · [a wood nymph](#t05506) · [barbarian mercenary](#t05507) · [Countess Silveana](#t05482) · [Eysa Florawhisper](#t05483) · [Gnome Mercenary](#t05484) · [human mercenary](#t05509) · [Korzak Stonehammer](#t05485) · [Lady Gelistial](#t05486) · [Lieutenant Krofer](#t05475) · [Lieutenant Krofer](#t05487) · [Lord Gossimerwind](#t05476) · [Lord Prismwing](#t05477) · [mist panther](#t05510) · [Ogre Mercenary](#t05488) · [Phenocryst](#t05489) · [Rapticor](#t05478) · [reinforcement](#t05508) · [Rolandal](#t05490) · [script init](#t05511) · [Shamus Aghllsews](#t05491) · [Teir-Dal Mercenary](#t05492) · [Tomekeeper Bjordnessin](#t05493) · [troll mercenary](#t05481) · [Troll Mercenary](#t05494) · [Wuoshi](#t05495)

## T05496

**a faun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_faun.lua)

NPC candidates 119100

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_faun.lua#L3) Watch, Share, Tunare, Mother, rustling, passing, rejoice, spirits, demise |

## T05497

**a faun outcast** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_faun_outcast.lua)

NPC candidates 119058

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_faun_outcast.lua#L3) Watch, Share, Tunare, Mother, rustling, passing, rejoice, spirits, demise |

## T05498

**a faun steward** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_faun_steward.lua)

NPC candidates 119153

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_faun_steward.lua#L3) Watch, Share, Tunare, Mother, rustling, passing, rejoice, spirits, demise |

## T05499

**a frost giant laborer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_frost_giant_laborer.lua)

NPC candidates 119041

**Inputs** · hail / build

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_frost_giant_laborer.lua#L4) Leave, diminutive, building, beneath, crushed, stones · standing |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_frost_giant_laborer.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("build") → player:GetFactionValue(NPC) \>= -100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_frost_giant_laborer.lua#L10) King, Tormax, desires, nothing, expand, mighty, lands |
| event\_say · 8>11 | e.message:findi("build") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_frost_giant_laborer.lua#L12) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |

## T05500

**a frost giant sentinel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_frost_giant_sentinel.lua)

NPC candidates 119043

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_frost_giant_sentinel.lua#L4) Tunare's, Kael, Drakkel, insignificant, constant, creature, yourself, minions |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_frost_giant_sentinel.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |

## T05479

**a storm giant architect** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23a_storm_giant_architect.lua)

NPC candidates 119019

**Inputs** · hail / make myself useful

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23a_storm_giant_architect.lua#L3) Hmmm, planning, possible, yourself, didn't, latter · standing, question |
| event\_say · 4 | e.message:findi("make myself useful") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23a_storm_giant_architect.lua#L5) Kromzek, Kael, expansion, worthless, creature, resource, yourself · request, directions |
| event\_trade · 12 | Block of Living Granite #24872 + Block of Living Granite #24872 + Block of Living Granite #24872 + Block of Living Granite #24872 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23a_storm_giant_architect.lua#L13) Don't, proved, value, head, work · request, directions • Faction Kromzek #448 2 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward A Gigantic Kromzek Pick #24877 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05501

**a storm giant escort** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_storm_giant_escort.lua)

NPC candidates 119060

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_storm_giant_escort.lua#L4) Display, destroyed, business, distance, official, intent |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_storm_giant_escort.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |

## T05480

**a storm giant foreman** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23a_storm_giant_foreman.lua)

NPC candidates 119021

**Inputs** · hail / task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23a_storm_giant_foreman.lua#L3) Kael, Drakkel, creature, laborers, yourself, scrawny, finest |
| event\_say · 4 | e.message:findi("task") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23a_storm_giant_foreman.lua#L5) Tunarean, Court, Lord, Gossimerwind, Prismwing, certainly, nuisance, become, deaths, dragon · request |
| event\_trade · 12 | A Gossamer Wing #24870 + a prismatic wing #24871 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23a_storm_giant_foreman.lua#L13) You've, Maybe, Kael, expansion, foolish, impeded, court, learn • Faction Kromzek #448 10 • Faction Kromrif #419 2 • Faction King Tormax #429 2 • Faction Claws of Veeshan #430 -5 • QuestReward pool Holgresh Mojo Stick #24887 \| Holgresh Grand Vizier Beads #24889 \| Holgresh Mojo Stick #24886 \| Holgresh Mojo Stick #24885 \| Holgresh Mojo Stick #24884 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05502

**a tar goo** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_tar_goo.lua)

NPC candidates 119017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_tar\_goo · 119035, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 #a\_tar\_goo · 119035, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading |

## T05503

**a tigeraptor** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_tigeraptor.lua)

NPC candidates 119001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_tigeraptor.lua#L3) pounces, deadly, flurry, claws, teeth · variable |

## T05504

**a tigesaurous** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_tigesaurous.lua)

NPC candidates 119033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_tigesaurous.lua#L3) pounces, deadly, flurry, claws, teeth · variable |

## T05505

**a troll mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_troll_mercenary.lua)

NPC candidates 119054

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_troll_mercenary.lua#L3) Spit, better · question · variable |
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_troll_mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Kromzek #448 3 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05506

**a wood nymph** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_wood_nymph.lua)

NPC candidates 119079

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/a_wood_nymph.lua#L3) giggles, timidly, smiles, fauns, heard · variable |

## T05507

**barbarian mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/barbarian_mercenary.lua)

NPC candidates 119016

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/barbarian_mercenary.lua#L3) Spit, better · question · variable |
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/barbarian_mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Kromzek #448 3 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05482

**Countess Silveana** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Countess_Silveana.lua)

NPC candidates 119091

**Inputs** · hail / tunarean / giant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Countess_Silveana.lua#L3) Countess, Silveana, Tunarean, Court, curtsies, politely, welcome, home · greeting |
| event\_say · 4 | e.message:findi("tunarean") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Countess_Silveana.lua#L5) Tunarean, Court, Tunares, Sifaye, creatures, consists, invading, wakening, blessed · directions |
| event\_say · 6 | e.message:findi("giant") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Countess_Silveana.lua#L7) Sifaye, eliminate, squashes, carries, further, largest |
| event\_trade · 14 | Kromzek Surveyor Scope #30221 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Countess_Silveana.lua#L15) Sifaye, boisterously, squashings, murderous, monsters, putting • Faction Tunarean Court #449 20 • QuestReward Crest of the Sifaye #24866 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05483

**Eysa Florawhisper** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Eysa_Florawhisper.lua)

NPC candidates 119081

**Inputs** · hail / friend of the court / gather

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Eysa_Florawhisper.lua#L3) Countess, Eysa, Florawhisper, Tunarean, Court, pleasure, friend, meet · question |
| event\_say · 4 | e.message:findi("friend of the court") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Eysa_Florawhisper.lua#L5) creature, preserve, returned, wakening, foreign · request, question |
| event\_say · 6 | e.message:findi("gather") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Eysa_Florawhisper.lua#L7) vineclinger, heartfruit, flarefire, following, cherries · directions • SummonCursorItem Empty Seed Collection Bag #17864 |
| event\_trade · 15 | Note to Tunare's Court #29067 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Eysa_Florawhisper.lua#L16) Zek, Otherwise, acceptance, children, greatful, survival, together · request, gratitude • Faction Tunarean Court #449 10 • QuestReward Eysa's Token #29623 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 20 | Bag of Seeds #24863 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Eysa_Florawhisper.lua#L21) Ohhhh, You're, Tunarean, Court, botanical, recognize, brethren, sweetest, friend · variable • Faction Tunarean Court #449 20 • QuestReward Crest of the Wood Nymphs #24864 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05484

**Gnome Mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Gnome_Mercenary.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Gnome_Mercenary.lua#L3) Spit, better · question · variable |
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Gnome_Mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Kromzek #448 3 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05509

**human mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/human_mercenary.lua)

NPC candidates 119148, 119301

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/human_mercenary.lua#L3) Spit, better · question · variable |
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/human_mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Kromzek #448 3 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05485

**Korzak Stonehammer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Korzak_Stonehammer.lua)

NPC candidates 119149

**Inputs** · missing helmet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("missing helmet") and player:GetFaction(NPC) \< 6 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Korzak_Stonehammer.lua#L7) Recently, Having, reported, helmets, workers, wreched, across · request, gratitude |
| event\_trade · 14 | Giant Sack of Supplies #25266 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Korzak_Stonehammer.lua#L15) Kael, Payment, Wenglawks, Don't, supplies, already, helmets, missing, ordered · request, question • Faction Kromrif #419 5 • Faction Kromzek #448 1 • Faction Coldain #406 -2 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05486

**Lady Gelistial** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lady_Gelistial.lua)

NPC candidates 119084

**Inputs** · hail / friend / lithiniath / prince

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lady_Gelistial.lua#L3) \[friend\] · Pharos, Tunare, Lady, Gelistial, Tunarean, Unicorns, Court, baroness, whispers, carried, passing, towards · question |
| event\_say · 4 | e.message:findi("friend") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lady_Gelistial.lua#L5) \[Prince Thirneg\] · Lithiniath, Prince, Thirneg, fascination, bloodline, delusions, inspired, pressing · directions |
| event\_say · 6 | e.message:findi("lithiniath") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lady_Gelistial.lua#L7) Lithiniath, Unicorn, Fizzlethorpe, Bristlebane, delusions, mischief, stumbled, unicorns, blacker |
| event\_say · 8 | e.message:findi("prince") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lady_Gelistial.lua#L9) Prince, Thirneg, Tunarean, Court, Plane, Growth, constant, contact, herself, resides, mother |

## T05475

**Lieutenant Krofer** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lieutenant_Krofer.lua)

NPC candidates 119050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_trade · 8 | Mission Report #1708 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lieutenant_Krofer.lua#L9) Failure, Incompetence, Drioc, anihilated, mercenary, worthless, happen, report · request • QuestReward Report of Failure #1709 · XP 1000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T05487

**Lieutenant Krofer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua)

NPC candidates 119050

**Inputs** · hail / next assignment / prepared / reinforcement / next assignment \| prepared

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | player:GetFaction(NPC) \<= 5 and e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L3) Unless, reinforcements, intestines, mercenary, decorate, presence |
| event\_say · 4>5 | player:GetFaction(NPC) \< 5 → e.message:findi("next assignment") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L6) successful, messenger, revealed, attacks, decided · request, directions |
| event\_say · 4>7 | player:GetFaction(NPC) \< 5 → e.message:findi("prepared") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L8) Sifaye, Kael, Drakkel, Drioc, assistance, coordinate, assembled, northeast, decided · request, conflict • SummonCursorItem Krofer's Requisition #1706 |
| event\_say · 4>10 | player:GetFaction(NPC) \< 5 → e.message:findi("reinforcement") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L11) assignment, show · question · variable |
| event\_say · 13>14 | player:GetFaction(NPC) == 5 → e.message:findi("next assignment") or e.message:findi("prepared") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L15) dedication, discuss, matters, cause, prove |
| event\_say · 17 | player:GetFaction(NPC) \> 5 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L18) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L24 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L24) manling, rest · question |
| event\_trade · 26 | player:GetFaction(NPC) \<= 5 and Mercenary Assignment #1702 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L27) Drioc, assignment, mercenary, annoying, forest's, panthers · request, question · variable • Faction Kromzek #448 10 • Faction Kromrif #419 2 • Faction King Tormax #429 2 • Faction Claws of Veeshan #430 -5 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | player:GetFaction(NPC) \<= 5 and Panther Meat #22851 + Panther Meat #22851 + Raptor Meat #22852 + Tar goo strands #1703 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L34) Speak, assignment, payment, suppose, fodder, ready · directions • Faction Kromzek #448 10 • Faction Kromrif #419 2 • Faction King Tormax #429 2 • Faction Claws of Veeshan #430 -5 • QuestReward none · XP 1000 · coin 1c 7s 0g 12p |
| event\_trade · 40 | player:GetFaction(NPC) \< 5 and Sifaye messenger's report #1704 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L41) Excellent, Rest, undergrowth, accomplish, dangerous, actually, prepared · gratitude, conflict · variable • Faction Kromzek #448 13 • Faction Kromrif #419 3 • Faction King Tormax #429 3 • Faction Claws of Veeshan #430 -6 • QuestReward Velium Studded Cloak #1705 · XP 1000 · coin 0c 5s 4g 11p |
| event\_trade · 47 | Signed Requisition #1707 | [L48 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Lieutenant_Krofer.lua#L48) Sifaye, destroyed, formation, satisfied, corporal, observe · request, conflict • QuestReward Mission Report #1708 · XP 1000 · coin 0c 0s 0g 0p • unique\_spawn Corporal\_Hlash · 119022, 0, 0, -4975, -699, -182, 63 • unique\_spawn Berzerker\_Dolvad · 119025, 0, 0, -4954, -697, -182, 63 • unique\_spawn Berzerker\_Voldak · 119027, 0, 0, -4954, -671, -182, 63 • unique\_spawn Disciple\_Atharm · 119028, 0, 0, -4976, -672, -182, 63 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05476

**Lord Gossimerwind** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lord_Gossimerwind.lua)

NPC candidates 119155

**Inputs** · hail / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lord_Gossimerwind.lua#L3) Tunarean, Faerie, Dragons, strangely, draconic, musical, azzizt, blinks · question |
| event\_say · 4 | e.message:findi("assist") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lord_Gossimerwind.lua#L5) Kromzek, Foreman, continuing, deztroy, azzizt, proof, helm · request |
| event\_trade · 12 | Kromzek Foreman Helm #24873 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lord_Gossimerwind.lua#L13) Yeez, dragons', reezpect, crushes, peoplez, seeming • Faction Tunarean Court #449 20 • QuestReward Crest of the Faerie Dragons #24868 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05477

**Lord Prismwing** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lord_Prismwing.lua)

NPC candidates 119011

**Inputs** · hail / friend

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lord_Prismwing.lua#L3) Although, Count, Tunarean, Drixies, Court, shimmering, understand, flutters, meaning, pitched · greeting, question · variable |
| event\_say · 4 | e.message:findi("friend") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lord_Prismwing.lua#L5) Othmir, Cobalt, Scar, direction, returned, attempt, deliver, heralds · request, directions |
| event\_trade · 12 | drixie remains #24876 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Lord_Prismwing.lua#L13) Tunares, returned, court, body, laid, land • Faction Tunarean Court #449 10 • QuestReward Crest of the Drixie #24867 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05510

**mist panther** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/mist_panther.lua)

NPC candidates 119066

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/mist_panther.lua#L3) cleaning, flashes, hunger, itself, gleam |
| event\_trade · 10 | Fresh Chunk of Wooly Rhino #30066 + Fresh Chunk of Wooly Rhino #30066 + Fresh Chunk of Wooly Rhino #30066 + Fresh Chunk of Wooly Rhino #30066 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/mist_panther.lua#L11) snatches, feasts, notice, object, jumps · standing • QuestReward Golden Broken Key #30057 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05488

**Ogre Mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Ogre_Mercenary.lua)

NPC candidates 119018

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Ogre_Mercenary.lua#L3) Spit, better · question · variable |
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Ogre_Mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Kromzek #448 3 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05489

**Phenocryst** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua)

NPC candidates 119024

**Inputs** · hail / help you / find what / gather

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \<= 5 → e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua#L4) communication, attempting, understand, soundless, language |
| event\_say · 2>5>6 | player:GetFaction(NPC) \<= 5 → player:HasItem(1693) → e.message:findi("help you") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua#L7) empathically, experiences, asscention, harbringer, language · request, directions |
| event\_say · 2>9>10 | player:GetFaction(NPC) \<= 5 → player:HasItem(1701) → e.message:findi("find what") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua#L11) constructed, harbinger, ourselves, thoughts, whispers · request, standing |
| event\_say · 2>9>12 | player:GetFaction(NPC) \<= 5 → player:HasItem(1701) → e.message:findi("gather") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua#L13) Harbinger, 3, Beryl, Stibnite, Iron, Focus, Menhir, relatively, construct, crystals, minerals, prophecy · request, gratitude • SummonCursorItem Elbaite Focus #1694 • NukeItem Velium Focus #1701 |
| event\_trade · 24 | Velium Focus #1692 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua#L25) fullfillment, asscention, harbringer, wonderful, prophecy • Faction Geonid Collective #458 100 • QuestReward Velium Focus #1693 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Velium Focus #1701 | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua#L29) disappointment, themselves, direction, ourselves, questions · directions • Faction Geonid Collective #458 100 • QuestReward Velium Focus #1701 |
| event\_trade · 32 | Azurite Focus #1698 + Holy Symbol of Zek #1699 + Holy Symbol of Zek #1699 + Holy Symbol of Zek #1699 | [L33 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua#L33) Because, Menhir, overwhelms, construct, sentience, thoughts, feeling • Faction Geonid Collective #458 100 • QuestReward Phenocryst's Focus #1700 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Elbaite Focus #1694 + Reddish Crystal #1695 + Heavy Metallic Crystal #1697 + Bent Metallic Crystal #1696 | [L37 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua#L37) knowledge, questions, wonderful, happened, memories • [L43 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Phenocryst.lua#L43) Harbinger, Focus, Menhir, Ones, 3, distruction, asscention, friendship, construct, familiar · request • Faction Geonid Collective #458 100 • QuestReward Azurite Focus #1698 · XP 0 · coin 0c 0s 0g 0p • spawn2 accolyte\_of\_Zek · 119032, 0, 0, 408.10, -690.21, -201.55, 187 • spawn2 accolyte\_of\_Zek · 119032, 0, 0, -564.04, -985.80, -191.31, 187 • spawn2 Bloodpriest\_Ioukond · 119034, 0, 0, 303.02, 254.44, -201.54, 187 • set\_timer "depop", 3600000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop 119034 |
| event\_timer · - | — | depop\_all 119032 |

## T05478

**Rapticor** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Rapticor.lua)

NPC candidates 119116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/%23Rapticor.lua#L3) pounces, deadly, flurry, claws, teeth · variable |

## T05508

**reinforcement** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/encounters/reinforcement.lua)

NPC candidates 119022, 119025, 119027, 119029

**Inputs** · troop attack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CorporalSpawn · - | — | set\_timer "onset", 60000 |
| BerzDolSpawn · - | — | set\_timer "onset", 55000 |
| BerzVolSpawn · - | — | set\_timer "onset", 58000 |
| CorporalTimer · 14 | e.timer == "onset" | MoveTo -4341, -748, -183, -1, true • stop\_timer "onset" • set\_timer "readygo", 90000 |
| CorporalTimer · 18 | e.timer == "readygo" and NPC.X ==-4341 and NPC.Y ==-748 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/encounters/reinforcement.lua#L19) Onward, Zek, eyes • stop\_timer "readygo" |
| BerzDolTimer · - | — | MoveTo -4310, -741, -183, -1, true |
| BerzDolTimer · - | — | stop\_timer "onset" |
| BerzVolTimer · - | — | MoveTo -4311, -720, -183, -1, true |
| BerzVolTimer · - | — | stop\_timer "onset" |
| CorporalWayPoint · 39 | e.wp == 5 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/encounters/reinforcement.lua#L40) Hold, squad |
| CorporalSay · 45 | e.message:findi("troop attack") and NPC.X ==-225 and NPC.Y ==1725 | [L48 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/encounters/reinforcement.lua#L48) Destroy · hunt • [L49 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/encounters/reinforcement.lua#L49) Sifaye, Kromzek, Lieutenant, understand, existence, obviously, divinity, withdraw • [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/encounters/reinforcement.lua#L50) Woah, ambushed, we're • depop\_with\_timer 119050 • unique\_spawn #Lieutenant\_Krofer · 119030, 0, 0, -4457, -1288, -115, 9 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(eq.ChooseRandom(119022,119025,119027,119028)), 1 • spawn2 a\_sifaye\_defender · 119029, 0, 0, -146, 1703, -192, 187 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(eq.ChooseRandom(119022,119025,119027,119028)), 1 • spawn2 a\_sifaye\_defender · 119029, 0, 0, -149, 1731, -192, 187 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(eq.ChooseRandom(119022,119025,119027,119028)), 1 • spawn2 a\_sifaye\_defender · 119029, 0, 0, -162, 1738, -192, 187 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(eq.ChooseRandom(119022,119025,119027,119028)), 1 • spawn2 a\_sifaye\_defender · 119029, 0, 0, -172, 1758, -192, 182 |
| DefenderSpawn · - | — | set\_timer "depop", 300000 |
| DefenderTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.spawn 119022 CorporalSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.spawn 119025 BerzDolSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.spawn 119027 BerzVolSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.timer 119022 CorporalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.timer 119025 BerzDolTimer |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.timer 119027 BerzVolTimer |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.waypoint\_arrive 119022 CorporalWayPoint |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.say 119022 CorporalSay |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.spawn 119029 DefenderSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "reinforcement" Event.timer 119029 DefenderTimer |

## T05490

**Rolandal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua)

NPC candidates 119104

**Inputs** · hail / kardakor / talisman / rare treasure

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 750 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L4) Traveler, unfortunate, occasional, quarters, treasure, visitors · greeting |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L6) dedication, discuss, matters, cause, prove |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 10>11 | e.message:findi("kardakor") → player:GetFactionValue(NPC) \>= 750 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L12) Kardakor, reason, surely, stand, sent · question |
| event\_say · 10>13 | e.message:findi("kardakor") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L14) dedication, discuss, matters, cause, prove |
| event\_say · 10>15 | e.message:findi("kardakor") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L16) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 18>19 | e.message:findi("talisman") → player:GetFactionValue(NPC) \>= 750 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L20) Kardakor, identification, requested, treasures, directed, identify · directions |
| event\_say · 18>21 | e.message:findi("talisman") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L22) dedication, discuss, matters, cause, prove |
| event\_say · 18>23 | e.message:findi("talisman") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("rare treasure") → player:GetFactionValue(NPC) \>= 750 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L28) 3, Kromzek, Gkrean, Cursed, Necropolis, Head, Staff, Sergeant, Present, Talisman, dedication, musterious, teachings, continue · request, directions |
| event\_say · 26>29 | e.message:findi("rare treasure") → player:GetFactionValue(NPC) \>= 0 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L30) dedication, discuss, matters, cause, prove |
| event\_say · 26>31 | e.message:findi("rare treasure") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L32) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 750 and (An old worn Talisman #1861 + Teachings of Gkrean #1864 + Head of Staff Sergeant Drioc #1865 + A chipped fang #1863 or Teachings of Gkrean #1864 + Head of Staff Sergeant Drioc #1865 + A chipped fang #1863) | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L41) Head, Ralgyn, finally, reward, made · gratitude • Faction Claws of Veeshan #430 50 • Faction Yelinak #436 12 • Faction Kromzek #448 -25 • QuestReward Glanitar's Imbued Talisman #1866 · XP 10000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= 500 and An old worn Talisman #1861 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Rolandal.lua#L48) possesses, treasures, finding, present, require • QuestReward An old worn Talisman #1861 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05511

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "reinforcement" |

## T05491

**Shamus Aghllsews** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Shamus_Aghllsews.lua)

NPC candidates 119080

**Inputs** · hail / pledge friendship / court

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Shamus_Aghllsews.lua#L3) Duke, Shamus, Aghllsews, Tunarean, Court, Wakening, Lands, friendship, membership, sanctuary, allowed, fiefdom · greeting · variable |
| event\_say · 4 | e.message:findi("pledge friendship") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Shamus_Aghllsews.lua#L5) Tunarean, Court, Kromrif, Laborers, participate, attempting, friendship, intentions, permit · request |
| event\_say · 6 | e.message:findi("court") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Shamus_Aghllsews.lua#L7) Tunarean, Court, Tunares, Norrath, Koada, Dal, Feir, Takish, Hiz, Duke, Plane, Growth, governing, hierarchy |
| event\_trade · 16 | Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Shamus_Aghllsews.lua#L17) Kromrif, Kromzek, Kael, Tunare, Tunarean, Court, occasionally, baronesses, blueprints, countesses, membership · directions, standing • Faction Tunarean Court #449 20 |
| event\_trade · 16>19 | Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 → player:HasItem(17865) | QuestReward none · XP 3500 · coin 0c 0s 0g 0p |
| event\_trade · 16>21 | Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 → otherwise | QuestReward Empty Crest Case #17865 · XP 3500 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Kromzek Architect Blueprints #30222 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Shamus_Aghllsews.lua#L25) Fill, Kael, Drakkel, crystallized, blueprints, explosion, gratitude, building · hunt · variable • Faction Tunarean Court #449 30 • QuestReward Empty Sulfur Collection Bag #17862 + Bag of Crushed Herbs #24860 · exp 3500 |
| event\_trade · 28 | Pile of Rubble #22855 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Shamus_Aghllsews.lua#L29) Fauns, Tunarean, Court, Kromzeks, destruction, building, progress, supplies, yourself • Faction Tunarean Court #449 20 • QuestReward Crest of the Fauns #24865 · XP 3500 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Case of Tunarean Crests #1095 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Shamus_Aghllsews.lua#L33) Tunarean, Court, Thane, Tunareans, welcome, signet, status, among, honor · greeting · variable • Faction Tunarean Court #449 50 • QuestReward Tunarean Signet Ring #8950 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05492

**Teir-Dal Mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Teir-Dal_Mercenary.lua)

NPC candidates 119109, 119298, 119299

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Teir-Dal_Mercenary.lua#L3) Spit, better · question · variable |
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Teir-Dal_Mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Kromzek #448 3 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05493

**Tomekeeper Bjordnessin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Tomekeeper_Bjordnessin.lua)

NPC candidates 119062

**Inputs** · hail / herb that harms dragon / dragonbane / sage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Tomekeeper_Bjordnessin.lua#L3) Speak, King's, question, disturb, brings, books, using · greeting, question |
| event\_say · 4 | e.message:findi("herb that harms dragon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Tomekeeper_Bjordnessin.lua#L5) Tomekeeper, dragonbane, speaking, believe, dragons, furrows · question |
| event\_say · 6 | e.message:findi("dragonbane") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Tomekeeper_Bjordnessin.lua#L7) existence, giant's, reddens, growls, shifts · question |
| event\_say · 8 | e.message:findi("sage") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Tomekeeper_Bjordnessin.lua#L9) Dragon, Sage, thousand, legend, wretch, absur, claim · question |
| event\_trade · 16 | Giant Loyalist Token #1782 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Tomekeeper_Bjordnessin.lua#L17) Amazing, Simply, Dragon, Sage, Maybe, information, considered, discovered, friendship, discovery · request, standing • QuestReward Giant Scalebound Tome #1783 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05481

**troll mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/119296.lua)

NPC candidates 119296

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/119296.lua#L3) Spit, better · question · variable |
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/119296.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Kromzek #448 3 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05494

**Troll Mercenary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Troll_Mercenary.lua)

NPC candidates 119015, 119296

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Troll_Mercenary.lua#L3) Spit, better · question · variable |
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Troll_Mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Kromzek #448 3 • Faction Kromrif #419 1 • Faction King Tormax #429 1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05495

**Wuoshi** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Wuoshi.lua)

NPC candidates 119112

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Wuoshi.lua#L3) Sleeper, Shun, Skyshrine, awakened, lives, value, soon |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/wakening/Wuoshi.lua#L9) Kromrif, Kromzek, Tunarean, Court, friend, enemy, hope, sake |

