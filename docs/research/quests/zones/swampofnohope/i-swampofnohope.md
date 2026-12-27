# Swamp of No Hope · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dire leech](#i07003) · [a swamp dragon](#i06987) · [Captain Nedar](#i06988) · [Dugroz](#i06989) · [Flighty Violet Wisp](#i06990) · [Footman Moglok](#i06991) · [Grik the Exile](#i06992) · [Mystic Dovan](#i06993) · [player](#i07004) · [Scout Eyru](#i06994) · [Skurza Slicekutt](#i06995) · [Ssessthrass](#i06996) · [Trooper Fodcod](#i06997) · [Trooper Harkee](#i06998) · [Trooper Inkin](#i06999) · [Trooper Lorgen](#i07000) · [Ulump Pujluk](#i07001) · [Warlord Hikyg](#i07002)

## I07003

**a dire leech** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/a_dire_leech.lua)

NPC candidates 83248

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 80 |
| event\_hp · 13 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(dragon\_id) | set\_next\_hp\_event 80 |
| event\_hp · - | — | spawn2 #a\_swamp\_dragon · dragon\_id, 0, 0, x, y, z, h |
| event\_hp · - | — | depop\_with\_timer |

## I06987

**a swamp dragon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/%2523a_swamp_dragon.lua)

NPC candidates 83249

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | not e.joined and NPC.HPRatio \< 97 | set\_timer "depop", 12000 |
| event\_combat · 10 | e.joined | stop\_timer "depop)" |
| event\_timer · 16 | NPC.HPRatio == 100 | depop |

## I06988

**Captain Nedar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Captain_Nedar.lua)

NPC candidates 83214

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Captain_Nedar.lua#L7) Best, critters, garrison, numerous, froglok, tongues · request, gratitude, question |
| event\_trade · 13 | Froglok Tad Tongue #12439 + Froglok Tad Tongue #12439 + Froglok Tad Tongue #12439 + Froglok Tad Tongue #12439 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Captain_Nedar.lua#L14) Warlord, befitting, reward, serve, small, done · gratitude • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 5 • Faction Scaled Mystics #445 5 • Faction Crusaders of Greenmist #442 5 • Faction Swift Tails #444 5 • GiveCash 7, 0, 0, 0 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06989

**Dugroz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Dugroz.lua)

NPC candidates 83149

**Inputs** · hail / work / escape / keys / small favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reward\_charasis\_key · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Dugroz.lua#L6) master's, necklace, key--i, thanks, opens · request, directions, gratitude · variable |
| reward\_charasis\_key · - | — | SummonItem Key to Charasis #20600 |
| reward\_charasis\_key · - | — | AddEXP 1000 |
| reward\_charasis\_key · - | — | set\_zone\_flag 105 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Dugroz.lua#L15) \[work for them\] · Fffrroaaak, another, anymore, slave, work · directions, standing |
| event\_say · 16 | e.message:findi("work") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Dugroz.lua#L17) \[escape\] · Finally, Iksar, Dugroz, Hearing, considering, necromancer, frightened, privileges, component |
| event\_say · 18 | e.message:findi("escape") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Dugroz.lua#L19) \[keys\] · slavemasters, throughout, carefully, compound, master's |
| event\_say · 20 | e.message:findi("keys") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Dugroz.lua#L21) \[small favor\] · discarded, escaped, depths, gladly, myself · request |
| event\_say · 22 | e.message:findi("small favor") | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Dugroz.lua#L23) Dugroz, Kaesora, Lake, Ill, Omen, researching, components, vampire's, chokidai, complete · conflict |
| event\_trade · 29 | Xalgozian Fang #7236 + Jade Chokidai Prod #7256 | reward\_charasis\_key reward\_charasis\_key e |
| event\_trade · 31 | Xalgozian Fang #7236 + Jade Chokidai Prod #7254 | reward\_charasis\_key reward\_charasis\_key e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06990

**Flighty Violet Wisp** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Flighty_Violet_Wisp.lua)

NPC candidates 83245

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 9 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_combat · 16 | e.joined | stop\_timer "depop" |
| event\_combat · 18 | otherwise | set\_timer "depop", 600000 |
| event\_death\_complete · - | — | stop\_timer "depop" |

## I06991

**Footman Moglok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Footman_Moglok.lua)

NPC candidates 83172, 83068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Footman_Moglok.lua#L7) sorrowful, dripping, looks, wipes, eyes • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Footman_Moglok.lua#L8) Woe, Moglok, Froglok, froglok', footman, nothing, remarks, heard |
| event\_trade · 14 | Sealed Note #18234 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Footman_Moglok.lua#L15) beams, smile • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Footman_Moglok.lua#L16) Warlord, Hikyg, Gubbnubb, Track, triplets, demoted, finally, mission, soldier · request • SummonItem Froglok Head #12435 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06992

**Grik the Exile** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Grik_the_Exile.lua)

NPC candidates 83221

**Inputs** · mission / mercenaries / draw him out / implant / find her

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("mission") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Grik_the_Exile.lua#L7) \[mercenaries\] · experienced, intelligent, mercenaries, discomfort, unchecked · directions |
| event\_say · 8 | e.message:findi("mercenaries") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Grik_the_Exile.lua#L9) \[draw him out\] · Streaven, interference, mercenaries, particular, personally, commanded · hunt, trade, conflict |
| event\_say · 10 | e.message:findi("draw him out") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Grik_the_Exile.lua#L11) \[implant\] · While, Streaven, endangered, represents, ambitious, commander, implanted · warning |
| event\_say · 12 | e.message:findi("implant") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Grik_the_Exile.lua#L13) \[find her\] · Retrieving, Kotiz, Brood, Vekis, Streaven, necromancer, dispatched, traumatic, activate, implant · directions, standing |
| event\_say · 14 | e.message:findi("find her") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Grik_the_Exile.lua#L15) Streaven's, Head, 3, Arcut, Remember, perseverance, reference, activate, greatest, ancient · request, standing |
| event\_trade · 21 | Illegible Note: Breastplate #14789 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Grik_the_Exile.lua#L22) snickers, moment, saying, looks, swamp • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Grik_the_Exile.lua#L23) \[mission\] · Perseverance, cultivate, reference, complete, greatest, warriors · request |
| event\_trade · 24 | Ruby #10035 + Ruby #10035 + Ruby #10035 + Streaven's Head #14819 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Grik_the_Exile.lua#L27) done · gratitude • SummonItem Glox Reference #14783 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06993

**Mystic Dovan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua)

NPC candidates 83014

**Inputs** · Hail / cure disease / heal / purge toxins / rok nilok \| rok nolok / galdon vok nir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L6) \[cure disease / heal / purge toxins\] · Cazic, Thule, cazic-thule, resonating, blessings, disease, evening · greeting, question |
| event\_say · 7 | e.message:findi("cure disease") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L8) dissipate, deliver, malady, blood, giant · request, conflict |
| event\_say · 9 | e.message:findi("heal") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L10) Iksar, ancients, brittle, deliver, skulls, wounds · request |
| event\_say · 11 | e.message:findi("purge toxins") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L12) allegiance, watcher, empire, goblin, purged |
| event\_say · 13 | (e.message:findi("rok nilok") or e.message:findi("rok nolok")) and player:GetFaction(NPC) \< 6 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L14) Mystic, Dovan, Crusaders, Rok, Nolok, unspeakable, legendary, yourself, answers, lowers · request, directions |
| event\_say · 15 | e.message:findi("galdon vok nir") and player:GetFaction(NPC) \< 8 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L16) \[trade\] · Overthere, Seek, merchant, easily, greedy, hiding, skull · request, directions |
| event\_trade · 23 | Full C.O.R.N. Chest #12736 + Iron Cudgel of the Mystic #5143 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L24) \[Galdon Vok Nir\] · Nozok, Lake, Ill, Omen, Galdon, Vok, Nir, Hierphant, Zand, retrieved, retrieve, answers, council, sarnak · request • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward Iron Cudgel of the Prophet #5144 · XP 100000 · coin 0c 5s 0g 0p |
| event\_trade · 29 | Giant Blood Sac #12671 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L30) beltpouch, punctures, tingles, bitter, exhale · conflict • CastSpell 213, player.ID • Faction Scaled Mystics #445 1 • Faction Legion of Cabilis #441 1 |
| event\_trade · 36 | Brittle Iksar Skull #12739 + Brittle Iksar Skull #12739 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L37) cauterized, glowing, shatter, visible, powder • CastSpell 17, player.ID • Faction Scaled Mystics #445 1 • Faction Legion of Cabilis #441 1 |
| event\_trade · 43 | Watcher Signal Torch #12441 | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Mystic_Dovan.lua#L44) unbearable, beltpouch, coolness, courses, explode • CastSpell 203, player.ID • Faction Scaled Mystics #445 1 • Faction Legion of Cabilis #441 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07004

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/player.lua)

Empty file. No dialogue inferred.

## I06994

**Scout Eyru** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Scout_Eyru.lua)

NPC candidates 83231

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Scout_Eyru.lua#L9) Shar, Vahl, Official, Seal, Khati, Sha, business, pleasure, waiting, assist, person · standing |
| event\_trade · 15 | Official Seal of the Khati Sha #9031 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Scout_Eyru.lua#L16) Shar, Vahl, transformation, destination, beginning, dangerous, miserable · directions • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Scout_Eyru.lua#L17) Shar, Vahl, prepare, release, resting, several, surface · request, directions • [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Scout_Eyru.lua#L18) approach, appears, reptile, surface, senses • spawn2 The\_Spirit\_of\_Sorrow · 83244, 0, 0, 2289, -3001, -28, 0 |
| event\_trade · 20 | Totem of the Alligator #9042 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Scout_Eyru.lua#L21) Splendid, Shar, Vahl, manifested, properties, negative, wrapping, ability · request, warning · variable • SummonItem Wrapped Alligator Totem #9043 • SummonItem Official Seal of the Khati Sha #9031 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06995

**Skurza Slicekutt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Skurza_Slicekutt.lua)

NPC candidates 83250

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → qglobals\["shadowknight\_epic"\] == "6" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Skurza_Slicekutt.lua#L7) bashhh • SetLevel 66 • AddToHateList player, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06996

**Ssessthrass** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Ssessthrass.lua)

NPC candidates 83074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Ssessthrass.lua#L9) bothered, wish |
| event\_trade · 15 | Symbol of the Serpent #20644 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Ssessthrass.lua#L16) Sssso, Emkel, Apparently, Chardok, memberssss, perhapssss, ssssacred, ssssarnak, ssssymbol · request, question • AddEXP 500 • SummonItem Scaled Symbol of the Serpent #20645 |
| event\_trade · 20 | Manisi Herb #20654 + Scaled Symbol of the Serpent #20645 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Ssessthrass.lua#L21) sssshadow, fearsome, weaver, looks, truly • AddEXP 1000 • SummonItem Refined Manisi Herb #20650 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06997

**Trooper Fodcod** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Fodcod.lua)

NPC candidates 83061

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Fodcod.lua#L6) Watch, adventurer, swamplands, frogloks, lost, step · greeting |

## I06998

**Trooper Harkee** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Harkee.lua)

NPC candidates 83065

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Harkee.lua#L6) foraging, starving, yourself, froglok, tongues · directions |

## I06999

**Trooper Inkin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Inkin.lua)

NPC candidates 83063

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Inkin.lua#L7) Beware, frogloks, froglok, village, nearby, sneaky · warning |
| event\_say · 8 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Inkin.lua#L9) Can't, Baron, Keeping, Frogloks, expecting, skipping, stones, argue, grand · request |
| event\_trade · 15 | Legion Order #18243 + Skipping Stone #12425 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Inkin.lua#L16) autograph, champion, skipping, smooth, stone • SummonItem Legion Order #18244 • AddEXP 500 • GiveCash 7, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07000

**Trooper Lorgen** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Lorgen.lua)

NPC candidates 83066

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Trooper_Lorgen.lua#L6) None, stronghold, defended, garrison, returned, troopers · directions |

## I07001

**Ulump Pujluk** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Ulump_Pujluk.lua)

NPC candidates 83030

**Inputs** · hail / pain / corruption

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Ulump_Pujluk.lua#L7) Something, Ulump, scratching, covered, croaks, filthy, slowly |
| event\_say · 8 | e.message:findi("pain") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Ulump_Pujluk.lua#L9) Found, Ulump, Twisted, corruption, beneath, warrior, bottle, caught |
| event\_say · 10 | e.message:findi("corruption") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Ulump_Pujluk.lua#L11) Corruption, Ulump, Kill, stormwalker, corrupted, beneath, cleanse, disease · hunt |

## I07002

**Warlord Hikyg** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Warlord_Hikyg.lua)

NPC candidates 83067

**Inputs** · hail / prepared to hunt escaped froglok slaves / trooper reporting for duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| legion\_faction · - | — | Faction Cabilis Residents #440 2 |
| legion\_faction · - | — | Faction Legion of Cabilis #441 2 |
| legion\_faction · - | — | Faction Scaled Mystics #445 2 |
| legion\_faction · - | — | Faction Swift Tails #444 2 |
| legion\_faction · - | — | Faction Crusaders of Greenmist #442 2 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Warlord_Hikyg.lua#L15) Iksar, Warlord, Captain, Nedar, Fool, business, garrison, speaking, yourself, evening · directions, conflict, question |
| event\_say · 16 | e.message:findi("prepared to hunt escaped froglok slaves") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Warlord_Hikyg.lua#L17) combined, denizens, frogloks, shackles, concern · request, hunt, directions |
| event\_say · 18 | e.message:findi("trooper reporting for duty") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Warlord_Hikyg.lua#L19) Kunark, Krup, You're, combined, garrison, toughest, troopers, shields · request • SummonItem Swamp Garrison Pack #17043 |
| event\_trade · 26 | Note to Iksar Lord #18211 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Warlord_Hikyg.lua#L27) \[prepared to hunt escaped froglok slaves\] · servitude, prepared, troopers, escaped, froglok · hunt, question • SummonItem Slave Shackle Bag #17994 |
| event\_trade · 29 | Filled Slave Shackle Bag #12661 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Warlord_Hikyg.lua#L30) War, Baron, Legion, Cabilis, instructed, garrison, battles, geozite, trooper · directions, gratitude · variable • SummonItem Geozite Tool #12657 • GiveCash 0, 0, 1, 0 • AddEXP 200 • legion\_faction legion\_faction e |
| event\_trade · 36 | Froglok Head #12435 + Froglok Head #12436 + Froglok Head #12437 + Soldier's Pike #5133 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Warlord_Hikyg.lua#L37) trooper's, hands, plans, head, pike • [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Warlord_Hikyg.lua#L38) Congratulations, Legion, Cabilis, trooper, mighty, weapon, fight, honor • SummonItem Trooper Head Plans #12477 • legion\_faction legion\_faction e • AddEXP 1200 |
| event\_trade · 43 | Four Crushed Shields #12913 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/swampofnohope/Warlord_Hikyg.lua#L44) croak-faced, promotion, recommend, garrison, skulking · hunt, gratitude, question • SummonItem Legionnaire Recommendation #18073 • AddEXP 2000 • legion\_faction legion\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

