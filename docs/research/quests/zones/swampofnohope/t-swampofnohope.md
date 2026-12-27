# Swamp of No Hope · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Captain Nedar](#t05104) · [Dugroz](#t05105) · [Footman Moglok](#t05106) · [Grik the Exile](#t05107) · [Herikol the Lurker](#t05108) · [Mystic Dovan](#t05109) · [NameCycle](#t05120) · [Scout Eyru](#t05102) · [Scout Eyru](#t05110) · [script init](#t05121) · [Ssessthrass](#t05111) · [The Spirit of Sorrow](#t05103) · [Trooper Fodcod](#t05112) · [Trooper Harkee](#t05113) · [Trooper Inkin](#t05114) · [Trooper Keat](#t05115) · [Trooper Lorgen](#t05116) · [Trooper Nilzik](#t05117) · [Ulump Pujluk](#t05118) · [Warlord Hikyg](#t05119)

## T05104

**Captain Nedar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Captain_Nedar.lua)

NPC candidates 83034

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Captain_Nedar.lua#L3) Best, critters, garrison, numerous, froglok, tongues · request, gratitude, question |
| event\_trade · - | — | [L9 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Captain_Nedar.lua#L9) coins, four |
| event\_trade · 12 | Froglok Tad Tongue #12439 + Froglok Tad Tongue #12439 + Froglok Tad Tongue #12439 + Froglok Tad Tongue #12439 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Captain_Nedar.lua#L13) Warlord, befitting, reward, serve, small, done · gratitude • Faction Legion of Cabilis #441 3 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Flask of Bloodwater #12616 · XP 100 · coin math.random(10)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05105

**Dugroz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Dugroz.lua)

NPC candidates 83149

**Inputs** · hail / work / escape / small favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Dugroz.lua#L5) \[work for them\] · Fffrroaaak, another, anymore, slave, work · directions, standing |
| event\_say · 6 | e.message:findi("work") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Dugroz.lua#L7) \[escape\] · Finally, Iksar, Dugroz, Hearing, considering, necromancer, frightened, privileges, component |
| event\_say · 8 | e.message:findi("escape") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Dugroz.lua#L9) \[small favor\] · discarded, escaped, depths, gladly, myself · request |
| event\_say · 10 | e.message:findi("small favor") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Dugroz.lua#L11) Dugroz, Kaesora, Lake, Ill, Omen, researching, components, vampire's, chokidai, complete · conflict |
| event\_trade · 17 | Xalgozian Fang #7236 + Jade Chokidai Prod #7256 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Dugroz.lua#L18) master's, necklace, key--i, thanks, opens · request, directions, gratitude · variable • QuestReward Key to Charasis #20600 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05106

**Footman Moglok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Footman_Moglok.lua)

NPC candidates 83172

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Footman_Moglok.lua#L3) Woe, Moglok, Froglok, sorrowful, dripping, froglok', footman, nothing |
| event\_trade · 9 | A Sealed Note #18234 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Footman_Moglok.lua#L10) Warlord, Hikyg, Gubbnubb, Track, triplets, demoted, finally, mission, soldier · request • QuestReward A Froglok Head #12435 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05107

**Grik the Exile** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua)

NPC candidates 83221

**Inputs** · hail / mission / mercenaries / draw him out / implant / find her

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L3) busy · standing · variable |
| event\_say · 4 | e.message:findi("mission") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L5) \[mercenaries\] · experienced, intelligent, mercenaries, discomfort, unchecked · directions |
| event\_say · 6 | e.message:findi("mercenaries") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L7) \[draw him out\] · Streaven, interference, mercenaries, particular, personally, commanded · hunt, trade, conflict |
| event\_say · 8 | e.message:findi("draw him out") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L9) \[implant\] · While, Streaven, endangered, represents, ambitious, commander, implanted · warning |
| event\_say · 10 | e.message:findi("implant") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L11) \[find her\] · Retrieving, Kotiz, Brood, Vekis, Streaven, necromancer, dispatched, traumatic, activate, implant · directions, standing |
| event\_say · 12 | e.message:findi("find her") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L13) Streaven's, Head, 3, Arcut, Remember, perseverance, reference, activate, greatest, ancient · request, standing |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L19) Streaven, 3, interupt, thought, rubies, asked, head · request |
| event\_trade · 21 | Illegible Note: Breastplate #14789 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L22) snickers, moment, saying, looks, swamp • [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L23) \[mission\] · Perseverance, cultivate, reference, complete, greatest, warriors · request |
| event\_trade · 25 | Ruby #10035 + Ruby #10035 + Ruby #10035 + Streaven's Head #14819 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Grik_the_Exile.lua#L26) Grik, Excellent, promissed, reference, tactfully, briefly, pockets · variable • QuestReward Grik's Reference #14816 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05108

**Herikol the Lurker** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Herikol_the_Lurker.lua)

NPC candidates 83056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 20000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T05109

**Mystic Dovan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua)

NPC candidates 83036

**Inputs** · Hail / cure disease / heal / purge toxins / rok nilok / galdon vok nir?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L5) \[cure disease / heal / purge toxins\] · Cazic, Thule, cazic-thule, resonating, blessings, disease, evening · greeting, question |
| event\_say · 6 | e.message:findi("cure disease") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L7) dissipate, deliver, malady, blood, giant · request, conflict |
| event\_say · 8 | e.message:findi("heal") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L9) Iksar, ancients, brittle, deliver, skulls, wounds · request |
| event\_say · 10 | e.message:findi("purge toxins") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L11) allegiance, watcher, empire, goblin, purged |
| event\_say · 12 | e.message:findi("rok nilok") and player:GetFaction(NPC) \< 6 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L13) Mystic, Dovan, Crusaders, Rok, Nolok, unspeakable, legendary, yourself, answers, lowers · request, directions |
| event\_say · 14 | e.message:findi("galdon vok nir?") and player:GetFaction(NPC) \< 8 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L15) \[trade\] · Overthere, Seek, merchant, easily, greedy, hiding, skull · request, directions |
| event\_trade · 22 | Full C.O.R.N. Chest #12736 + Iron Cudgel of the Mystic #5143 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L23) \[Galdon Vok Nir\] · Nozok, Lake, Ill, Omen, Galdon, Vok, Nir, Hierphant, Zand, retrieved, retrieve, answers, council, sarnak · request • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward Iron Cudgel of the Prophet #5144 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 28 | A Giant Blood Sac #12671 | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L29) beltpouch, punctures, tingles, bitter, exhale · conflict • CastSpell 213, player.ID • Faction Scaled Mystics #445 1 • Faction Legion of Cabilis #441 1 |
| event\_trade · 35 | Brittle Iksar Skull #12739 + Brittle Iksar Skull #12739 | [L36 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L36) cauterized, glowing, shatter, visible, powder • CastSpell 17, player.ID • Faction Scaled Mystics #445 1 • Faction Legion of Cabilis #441 1 |
| event\_trade · 42 | Watcher Signal Torch #12441 | [L43 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Mystic_Dovan.lua#L43) unbearable, beltpouch, coolness, courses, explode • CastSpell 203, player.ID • Faction Scaled Mystics #445 1 • Faction Legion of Cabilis #441 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05120

**NameCycle** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/encounters/NameCycle.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_encounter\_load · - | — | register\_npc\_event "NameCycle" Event.spawn MobCycle CycleSpawn |

## T05102

**Scout Eyru** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/%23Scout_Eyru.lua)

NPC candidates 83037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_trade · 14 | Totem of the Alligator #9042 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/%23Scout_Eyru.lua#L15) Splendid, Shar, Vahl, manifested, properties, negative, wrapping, ability · request, warning · variable • QuestReward Wrapped Alligator Totem #9043 + Official Seal of the Khati Sha #9031 · exp 5000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05110

**Scout Eyru** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Scout_Eyru.lua)

NPC candidates 83037

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Scout_Eyru.lua#L3) Shar, Vahl, Official, Seal, Khati, Sha, business, pleasure, waiting, assist, person · standing |
| event\_trade · 9 | Official Seal of the Khati Sha #9031 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Scout_Eyru.lua#L10) Shar, Vahl, transformation, destination, beginning, dangerous, miserable · directions • spawn2 #The\_Spirit\_of\_Sorrow · 83244, 0, 0, 2170, -2903, 4, 0 • unique\_spawn #Scout\_Eyru · 83046, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05121

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "NameCycle" |

## T05111

**Ssessthrass** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Ssessthrass.lua)

NPC candidates 83074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Ssessthrass.lua#L4) bothered, wisssh |
| event\_trade · 10 | Symbol of the Serpent #20644 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Ssessthrass.lua#L11) Sssso, Emkel, Apparently, Chardok, memberssss, perhapssss, ssssacred, ssssarnak, ssssymbol · request, question • QuestReward Scaled Symbol of the Serpent #20645 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 14 | Manisi Herb #20654 + Scaled Symbol of the Serpent #20645 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Ssessthrass.lua#L15) Ssessthrass, Emkel, alliessss, sssshadow, fearsome, powerful, pleased • QuestReward Refined Manisi Herb #20650 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05103

**The Spirit of Sorrow** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/%23The_Spirit_of_Sorrow.lua)

NPC candidates 83244

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roar", 1000 |
| event\_timer · 6 | e.timer == "roar" | [L9 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/%23The_Spirit_of_Sorrow.lua#L9) approach, appears, reptile, surface, senses • stop\_timer "roar" • set\_timer "depop", 1800000 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_death\_complete · - | — | unique\_spawn Herikol\_the\_Lurker · 83056, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T05112

**Trooper Fodcod** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Fodcod.lua)

NPC candidates 83061

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Fodcod.lua#L3) Watch, adventurer, swamplands, frogloks, lost, step · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05113

**Trooper Harkee** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Harkee.lua)

NPC candidates 83065

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Harkee.lua#L3) foraging, starving, yourself, froglok, tongues · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05114

**Trooper Inkin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Inkin.lua)

NPC candidates 83063

**Inputs** · hail / sign the restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Inkin.lua#L3) Beware, frogloks, froglok, village, nearby, sneaky · warning |
| event\_say · 4 | e.message:findi("sign the restraining order") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Inkin.lua#L5) Can't, Baron, Keeping, Frogloks, expecting, skipping, stones, argue, grand · request |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Inkin.lua#L11) skipping, froglok, legion, order, stone · request |
| event\_trade · 13 | Legion Order #18243 + Skipping Stone #12425 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Inkin.lua#L14) autograph, champion, skipping, smooth, stone • QuestReward Legion Order #18244 · XP 500 · coin math.random(10)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05115

**Trooper Keat** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Keat.lua)

NPC candidates 83064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Keat.lua#L3) Skipping, champion, frogloks, corpses, seasons, across · question |

## T05116

**Trooper Lorgen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Lorgen.lua)

NPC candidates 83066

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Lorgen.lua#L3) None, stronghold, defended, garrison, returned, troopers · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05117

**Trooper Nilzik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Nilzik.lua)

NPC candidates 83062

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Trooper_Nilzik.lua#L3) horrible, smelled, thought, sniffs |

## T05118

**Ulump Pujluk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Ulump_Pujluk.lua)

NPC candidates 83030

**Inputs** · hail / pain / corruption

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Ulump_Pujluk.lua#L3) Something, Ulump, scratching, covered, croaks, filthy, slowly |
| event\_say · 4 | e.message:findi("pain") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Ulump_Pujluk.lua#L5) Found, Ulump, Twisted, corruption, beneath, warrior, bottle, caught |
| event\_say · 6 | e.message:findi("corruption") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Ulump_Pujluk.lua#L7) Corruption, Ulump, Kill, stormwalker, corrupted, beneath, cleanse, disease · hunt |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05119

**Warlord Hikyg** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Warlord_Hikyg.lua)

NPC candidates 83067

**Inputs** · hail / trooper reporting for duty / geozite

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Warlord_Hikyg.lua#L3) Iksar, Warlord, Captain, Nedar, Fool, business, garrison, speaking, yourself, evening · directions, conflict, question |
| event\_say · 4 | e.message:findi("trooper reporting for duty") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Warlord_Hikyg.lua#L5) Kunark, Krup, You're, combined, garrison, toughest, troopers, shields · request • SummonCursorItem Swamp Garrison Pack #17043 |
| event\_say · 7 | e.message:findi("geozite") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Warlord_Hikyg.lua#L8) Seek, Drill, Master, Vygan, Fortress, Talishan, questions, geozite, answer, within, speak · directions |
| event\_trade · - | — | [L14 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Warlord_Hikyg.lua#L14) Narsh, Barsh, Flendle, Trooper, expecting, soldier's, promoted, heads, pike |
| event\_trade · 16 | Note to Iksar Lord #18211 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Warlord_Hikyg.lua#L17) Apparently, Fill, attempting, breaking, frogloks, recruits, shackles · request, directions • QuestReward Slave Shackle Bag #17994 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Filled Slave Shackle Bag #12661 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Warlord_Hikyg.lua#L21) War, Baron, Legion, Cabilis, instructed, garrison, battles, geozite, trooper · directions, gratitude · variable • Faction Legion of Cabilis #441 10 • Faction Cabilis Residents #440 2 • Faction Scaled Mystics #445 2 • Faction Swift Tails #444 2 • Faction Crusaders of Greenmist #442 2 • QuestReward Geozite Tool #12657 · XP 0 · coin 0c math.random(10)s 0g 0p |
| event\_trade · 29 | A Froglok Head #12435 + A Froglok Head #12436 + A Froglok Head #12437 + Soldier's Pike #5133 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Warlord_Hikyg.lua#L30) Congratulations, Legion, Cabilis, trooper's, trooper, mighty, weapon, fight • Faction Cabilis Residents #440 2 • Faction Legion of Cabilis #441 2 • Faction Scaled Mystics #445 2 • Faction Swift Tails #444 2 • Faction Crusaders of Greenmist #442 2 • QuestReward Trooper Head Plans #12477 · XP 1200 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Four Crushed Shields #12913 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/swampofnohope/Warlord_Hikyg.lua#L39) croak-faced, promotion, recommend, garrison, skulking · hunt, gratitude, question • Faction Cabilis Residents #440 2 • Faction Legion of Cabilis #441 2 • Faction Scaled Mystics #445 2 • Faction Swift Tails #444 2 • Faction Crusaders of Greenmist #442 2 • QuestReward Legionnaire Recommendation #18073 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

