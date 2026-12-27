# The Tenebrous Mountains · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#t05161) · [a coterie general](#t05160) · [a coterie legionnaire](#t05174) · [a darkwing bat](#t05175) · [a grimling runner](#t05176) · [Aellana Barleou](#t05152) · [Courier Balious](#t05162) · [Daksins](#t05163) · [Felodius Sworddancer](#t05164) · [Heratius Grolden](#t05153) · [Hoober](#t05154) · [Hoober](#t05165) · [johanius](#t05177) · [Johanius Barleou](#t05155) · [Johanius Barleou the Slayer](#t05156) · [Kerzar Clawtore](#t05157) · [Kerzar Clawtore](#t05166) · [Legionnaire Doctalious](#t05167) · [Legionnaire Falion](#t05168) · [Legionnaire Kovenic](#t05169) · [Legionnaire Spaldres](#t05170) · [Lyrra Rutledge](#t05158) · [Renaldok Masric](#t05171) · [script init](#t05178) · [Trilexior Aeridia](#t05172) · [Tymoz](#t05173) · [Valdanov Zevfeer](#t05159)

## T05161

**** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/172186.lua)

NPC candidates 172186

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · 6 | e.timer == "depop" | spawn2 Kerzar\_Clawtore · 172183, 2, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |

## T05160

**a coterie general** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23a_coterie_general.lua)

NPC candidates 172001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T05174

**a coterie legionnaire** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/a_coterie_legionnaire.lua)

NPC candidates 172056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/a_coterie_legionnaire.lua#L3) Ahhh, Join, carcass, mortal, traces, wolves, aroma · standing, conflict · variable |

## T05175

**a darkwing bat** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/a_darkwing_bat.lua)

NPC candidates 172039

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/a_darkwing_bat.lua#L3) flutters, audible, screech, barely, emits · variable |

## T05176

**a grimling runner** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/a_grimling_runner.lua)

NPC candidates 172060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1620000 |
| event\_timer · 6 | e.timer == "depop" | depop\_with\_timer |
| event\_waypoint\_arrive · 22 | e.wp == 10 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/a_grimling_runner.lua#L23) comrades, shipment, next |

## T05152

**Aellana Barleou** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Aellana_Barleou.lua)

NPC candidates 172006

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sit", 1000 |
| event\_timer · - | — | SetAppearance 1 |
| event\_timer · - | — | stop\_timer "sit" |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Aellana_Barleou.lua#L12) Coterie, Eternal, Night, Johanius, experienced, destroyed, vampyres, brother, captive · request, standing |

## T05162

**Courier Balious** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Courier_Balious.lua)

NPC candidates 172086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Note from Kellari #3872 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Courier_Balious.lua#L5) Colian, Northeast, Governor, Unja, coincidences, authorities, arrives, capture, heading • spawn2 Colain\_Jasior · 172000, 1, 0, 820, 743, -61, 201 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05163

**Daksins** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Daksins.lua)

NPC candidates 172036

**Inputs** · hail / return the extract

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Daksins.lua#L5) inhabitant, mountains, traveller, fiercest, vampires · greeting, conflict, question |
| event\_say · 6 | e.message:findi("return the extract") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Daksins.lua#L7) Zimloro, Katta, components, contains, monsters, received, retrieve · request, gratitude, standing · variable • SummonCursorItem Antidote Supplies #4765 |
| event\_trade · 15 | A List of Potion Components #4764 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Daksins.lua#L16) Zimloro, collecting, components, understand, decribes, horrible · request, conflict • Faction House of Stout #1512 25 • Faction Traders of the Haven #1508 2 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 21 | Vampyre Blood #2693 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Daksins.lua#L22) Zimloro, creatures, antidote, prepared, supplies, extract · request, conflict, question · variable • Faction House of Stout #1512 25 • Faction Traders of the Haven #1508 2 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05164

**Felodius Sworddancer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Felodius_Sworddancer.lua)

NPC candidates 172058

**Inputs** · hail / story / gnome / forest / excitement / entrance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Felodius_Sworddancer.lua#L3) \[story\] · Felodius, Sworddancer, storyteller, travelling, historian, story, care · greeting, question · variable |
| event\_say · 4 | e.message:findi("story") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Felodius_Sworddancer.lua#L5) \[gnome\] · kobold, legend, cried, gnome, story · question |
| event\_say · 6 | e.message:findi("gnome") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Felodius_Sworddancer.lua#L7) \[forest\] · Anon, Faydark, clockworks, ak'anon, decided, kobolds, outside |
| event\_say · 8 | e.message:findi("forest") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Felodius_Sworddancer.lua#L9) \[excitement\] · Kobolds, Anon, excitement, direction, dragging, laughing, sprinted · hunt |
| event\_say · 10 | e.message:findi("excitement") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Felodius_Sworddancer.lua#L11) \[entrance\] · Angered, Anon, attacking, entrance, stations, ak'anon, another |
| event\_say · 12 | e.message:findi("entrance") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Felodius_Sworddancer.lua#L13) Kobolds, clockwork, following, screamed, vicious, fixing |

## T05153

**Heratius Grolden** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Heratius_Grolden.lua)

NPC candidates 172013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_death\_complete · - | — | unique\_spawn #Valdanov\_Zevfeer · 172014, 0, 0, -1425, 576, 317, 64 |

## T05154

**Hoober** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Hoober.lua)

NPC candidates 172009

**Inputs** · happened to behari

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "feign", 1000 |
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 9 | e.timer == "feign" | SetAppearance 3 • stop\_timer "feign" |
| event\_timer · 12 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_trade · 21 | Elixir of Obsession #5994 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Hoober.lua#L22) consciousness, coughs, elixir, comes, start · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_say · 29 | elixer == 1 and e.message:findi("happened to behari") | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Hoober.lua#L30) Behari, Hoober, uncontrollably, seventy-third, throughout, mountains, shouldn't · request, standing, conflict • QuestReward Aisha'a Locket #5996 · XP 500 · coin 0c 0s 0g 0p • depop |
| event\_death\_complete · - | — | spawn2 #Hoober · 172012, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T05165

**Hoober** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua)

NPC candidates 172009

**Inputs** · hail / Behari / love potion / luclin clover / drop of moonlight / essence of sonnet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "chat", math.random(96000,480000) |
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L7) Violet, Tri-tubes, Barrel, Trees, importance, oppression, crackling, direction, directly · question |
| event\_say · 8 | e.message:findi("Behari") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L9) Born, conversationalists, education, elemental, existence, wonderful · hunt, question |
| event\_say · 10 | e.message:findi("love potion") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L11) deliberately, moonlight, eternity, treasure, whomever · request |
| event\_say · 12 | e.message:findi("luclin clover") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L13) throughout, abundant, thicket |
| event\_say · 14 | e.message:findi("drop of moonlight") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L15) astrologer, skilled, thing · request |
| event\_say · 16 | e.message:findi("essence of sonnet") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L17) ingredients, difficult, acquire, thing, waste · request, directions |
| event\_trade · 24 | Elixir of Obsession #5994 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L25) force-feeding, force-feed, struggles, elixir, madman • attack player.Name • QuestReward Elixir of Obsession #5994 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | [L33 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L33) underground, elemental, absolute, awaiting, responds · question |
| event\_timer · - | — | [L34 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L34) implication, indignantly, elemental, invisible, strategic · question |
| event\_timer · - | — | [L35 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L35) Hoober, Sure, Cause, companion, continues, elemental, mentioned, attitude · question |
| event\_timer · - | — | [L36 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L36) Hoober, vegetables, whatsoever, continued, elemental, otherwise · request |
| event\_timer · - | — | [L37 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L37) First, exasperated, addressing, collecting, discussing, companion · question |
| event\_timer · - | — | [L38 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L38) conspiratorial, forthcoming, frightening, elemental, creature |
| event\_timer · 39 | e.timer == "chat" | [L40 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Hoober.lua#L40) variable • set\_timer "chat", math.random(96000,480000) |
| event\_death\_complete · - | — | depop\_with\_timer 172010 |
| event\_death\_complete · - | — | unique\_spawn #Hoober · 172012, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T05177

**johanius** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/encounters/johanius.lua)

NPC candidates 172032, 172136, 172007, 172005, 172006, 172003, 172041, 172020, 172044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| JohaniusWaypoint · 4 | e.wp == 15 | unique\_spawn #Aellana\_Barleou · 172006, 0, 0, -377, 1268, -28, 0 • unique\_spawn #Lyrra\_Rutledge · 172005, 0, 0, -366, 1254, -28, 0 • signal #invis\_johanius\_one · 172136, 1 |
| JohaniusSignal · 13 | e.signal == 1 | set\_timer "kill", 660000 |
| JohaniusSignal · 15 | e.signal == 2 | stop\_timer "kill" |
| JohaniusTimer · 22 | e.timer == "kill" | depop\_with\_timer 172032 • depop 172005 • depop 172006 • stop\_timer "kill" |
| Johanius2Waypoint · 34 | e.wp == 4 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/encounters/johanius.lua#L35) Katta, Castellum, sentiments, safety, haste, later, best |
| Johanius2Waypoint · 36>37 | e.wp == 5 → Aellana.valid and Lyrra.valid | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/encounters/johanius.lua#L38) Dearest, releaved, brother • [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/encounters/johanius.lua#L40) Johanius, companions, creatures, horrible, rescued, love |
| Johanius2Waypoint · 36>42 | e.wp == 5 → otherwise | depop 172005 • depop 172006 • depop 172007 |
| Johanius2Waypoint · 47 | e.wp == 25 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/encounters/johanius.lua#L48) Hurry, individuals, rewarding, assisted, shortly, inside |
| Johanius2Waypoint · 49 | e.wp == 26 | unique\_spawn #Johanius\_Barleou\_the\_Slayer · 172008, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| LyrraWaypoint · 56 | e.wp == 21 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/encounters/johanius.lua#L57) Johanius, hurry, home |
| AellanaWaypoint · 62 | e.wp == 21 | [L63 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/encounters/johanius.lua#L63) Johanius, hurry, home |
| CoterieDeath · 69 | coterie\_event == 1 and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172003) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172041) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172020) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172044) == false and eq.get\_entity\_list():IsMobSpawned | unique\_spawn #Sir\_Johanius\_Barleou · 172007, 7, 0, Johanius:CastToNPC().X, Johanius:CastToNPC().Y, Johanius:CastToNPC().Z, Johanius:CastToNPC().Heading • depop\_with\_timer 172032 • signal #invis\_johanius\_one · 172136, 2 |
| Coterie1Death · 84 | coterie\_event == 1 and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172003) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172020) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172044) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172032) and eq.get\_entity\_list():IsMobSpawnedByNpcType | unique\_spawn #Sir\_Johanius\_Barleou · 172007, 7, 0, Johanius:CastToNPC().X, Johanius:CastToNPC().Y, Johanius:CastToNPC().Z, Johanius:CastToNPC().Heading • depop\_with\_timer 172032 • signal #invis\_johanius\_one · 172136, 2 |
| Coterie2Death · 98 | coterie\_event == 1 and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172003) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172041) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172044) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172032) and eq.get\_entity\_list():IsMobSpawnedByNpcType | unique\_spawn #Sir\_Johanius\_Barleou · 172007, 7, 0, Johanius:CastToNPC().X, Johanius:CastToNPC().Y, Johanius:CastToNPC().Z, Johanius:CastToNPC().Heading • depop\_with\_timer 172032 • signal #invis\_johanius\_one · 172136, 2 |
| Coterie3Death · 112 | coterie\_event == 1 and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172003) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172041) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172020) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172032) and eq.get\_entity\_list():IsMobSpawnedByNpcType | unique\_spawn #Sir\_Johanius\_Barleou · 172007, 7, 0, Johanius:CastToNPC().X, Johanius:CastToNPC().Y, Johanius:CastToNPC().Z, Johanius:CastToNPC().Heading • depop\_with\_timer 172032 • signal #invis\_johanius\_one · 172136, 2 |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.waypoint\_arrive 172032 JohaniusWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.signal 172136 JohaniusSignal |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.timer 172136 JohaniusTimer |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.waypoint\_arrive 172007 Johanius2Waypoint |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.waypoint\_arrive 172005 LyrraWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.waypoint\_arrive 172006 AellanaWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.death\_complete 172003 CoterieDeath |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.death\_complete 172041 Coterie1Death |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.death\_complete 172020 Coterie2Death |
| event\_encounter\_load · - | — | register\_npc\_event "johanius" Event.death\_complete 172044 Coterie3Death |

## T05155

**Johanius Barleou** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Johanius_Barleou.lua)

NPC candidates 172032

**Inputs** · hail / urgent matter / prepared to slay

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \< 6 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Johanius_Barleou.lua#L4) \[urgent matter\] · Tenebrous, Mountains, Validus, Custodus, assistance, individual, traveler, defend, having · greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Johanius_Barleou.lua#L6) Katta, Castellum, unfortunately, established, individual, reputation, potential · standing |
| event\_say · 8 | player:GetFaction(NPC) \< 6 and e.message:findi("urgent matter") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Johanius_Barleou.lua#L9) Lyrra, settlements, captured, prepared, beloved, largest · hunt, conflict, question |
| event\_say · 10 | player:GetFaction(NPC) \< 6 and NPC.Grid == 0 and e.message:findi("prepared to slay") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Johanius_Barleou.lua#L11) Excellent, advance, commend, courage, happen, awful • start 6 |

## T05156

**Johanius Barleou the Slayer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Johanius_Barleou_the_Slayer.lua)

NPC candidates 172008

**Inputs** · vampyre slayer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_say · 10 | player:GetFaction(NPC) \< 6 and e.message:findi("vampyre slayer") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Johanius_Barleou_the_Slayer.lua#L11) Praecantors, Magus, Conlegium, enchanted, backpack, bloodied, rifles, brand · request · variable • SummonCursorItem Blood Crusted Stake #2690 |
| event\_trade · 19 | Blood Crusted Stake #2690 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Johanius_Barleou_the_Slayer.lua#L20) Katta, Castellum, Coterie, Eternal, Night, assistance, gratitude, citizens, behalf, extend • QuestReward Johanius Stake of Slaying #2689 · XP 5000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05157

**Kerzar Clawtore** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Kerzar_Clawtore.lua)

NPC candidates 172187

**Inputs** · valdanov / abilities

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 6 | e.message:findi("valdanov") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Kerzar_Clawtore.lua#L7) \[abilities\] · Valdanov, Zevfeer, Valdanov's, unfamiliar, abilities, developed, extracted, attacked · conflict |
| event\_say · 8 | e.message:findi("abilities") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Kerzar_Clawtore.lua#L9) Valdanov, investigations, facilities, abilities, afterlife, consider · conflict • [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Kerzar_Clawtore.lua#L10) indistinguishable, transforms, mountain, solidify, swirling • spawn2 #a\_coterie\_general · 172185, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 #a\_coterie\_general · 172185, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z, NPC.Heading • spawn2 #a\_coterie\_general · 172185, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • spawn2 #a\_coterie\_general · 172185, 0, 0, NPC.X+5, NPC.Y-5, NPC.Z, NPC.Heading • QuestReward Old Bone Key #31758 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_timer · 21 | e.timer == "depop" | depop |

## T05166

**Kerzar Clawtore** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Kerzar_Clawtore.lua)

NPC candidates 172183

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Kerzar_Clawtore.lua#L3) Run, appetite, presence, stronger, weakling, daggers |
| event\_trade · 10 | Katta Castellum Badge of Service #31754 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Kerzar_Clawtore.lua#L11) You've, Validus, Custodus, information, presumed, question, foolish, mortals · conflict • [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Kerzar_Clawtore.lua#L14) Vah, Shirs, glistening, flashing, average, sharper, longer • QuestReward Katta Castellum Badge of Service #31757 · XP 0 · coin 0c 0s 0g 0p • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | unique\_spawn #Kerzar\_Clawtore · 172187, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T05167

**Legionnaire Doctalious** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Doctalious.lua)

NPC candidates 172077

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Doctalious.lua#L3) Katta, Castellum, creatures, mountains, traveler, unsavory, amongst · directions, greeting, conflict |

## T05168

**Legionnaire Falion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Falion.lua)

NPC candidates 172064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Falion.lua#L3) Katta, Castellum, breathing, traveler, running, shelter, suppose · directions, greeting, conflict |
| event\_trade · 10 | Orders for Legionnaire Falion #31756 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Falion.lua#L11) Vah, Shir, Isn't, Coterie, Eternal, Night, Tenebrous, Mountains, occasionally, disturbing, travelers, arriving, question • Faction Validus Custodus #1503 4 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -2 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • unique\_spawn #\_ · 172186, 0, 0, -1414, -1265, -38, 0 • QuestReward none · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05169

**Legionnaire Kovenic** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Kovenic.lua)

NPC candidates 172092

**Inputs** · hail / vampyre hunter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Kovenic.lua#L3) \[vampyre hunters\] · You're, Validus, Custodus, business, merchant, hunters, looking, vampyre |
| event\_say · 4 | e.message:findi("vampyre hunter") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Kovenic.lua#L5) Speak, Kroldar, Strongarm, Governor, War, Iustus, Castellanus, vampyres, located, slaying, office |

## T05170

**Legionnaire Spaldres** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Spaldres.lua)

NPC candidates 172076

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Legionnaire_Spaldres.lua#L3) Katta, Castellum, Don't, Validus, Custodus, observantly, receiving, visiting, causing, trouble · greeting |

## T05158

**Lyrra Rutledge** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Lyrra_Rutledge.lua)

NPC candidates 172005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sit", 1000 |
| event\_timer · - | — | SetAppearance 1 |
| event\_timer · - | — | stop\_timer "sit" |

## T05171

**Renaldok Masric** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Renaldok_Masric.lua)

NPC candidates 172062

**Inputs** · hail / services / sacrifice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Renaldok_Masric.lua#L7) \[services\] · Coterie, Eternal, Night, sacrifice, surrounds, offering, services, already · greeting, conflict, question |
| event\_say · 5>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Renaldok_Masric.lua#L9) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 11>12 | e.message:findi("services") → player:GetFactionValue(NPC) \>= -500 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Renaldok_Masric.lua#L13) Twilight, Luclin, Akheva, Failure, Coterie, powerful, wineskin, journey, regions, either · directions, conflict • QuestReward Empty Blood Skin #17096 · XP 0 · coin 0c 0s 0g 0p |
| event\_say · 11>15 | e.message:findi("services") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Renaldok_Masric.lua#L16) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 18 | e.message:findi("sacrifice") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Renaldok_Masric.lua#L19) scented, choice, blood, death, feast · conflict • attack player.Name |
| event\_trade · 27 | Skin of Akheva Blood #10799 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Renaldok_Masric.lua#L28) mortal, served, done · gratitude • Faction Coterie of the Eternal Night #1506 20 • Faction Validus Custodus #1503 -2 • Faction Nathyn Illuminious #1505 -2 • Faction Valdanov Zevfeer #1507 2 • QuestReward Coterie Mask of the Dead #7778 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05178

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "johanius" |

## T05172

**Trilexior Aeridia** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Trilexior_Aeridia.lua)

NPC candidates 172067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2>3 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172013) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(172014) == false → math.random(100) \< 5 | unique\_spawn #Heratius\_Grolden · 172013, 0, 0, -1391, 632, 317, 128 |

## T05173

**Tymoz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Tymoz.lua)

NPC candidates 172047

**Inputs** · hail / assist the coterie

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Tymoz.lua#L6) Tymoz, Governor, Coterie, Eternal, Night, sustenance, village, assist, better, mighty · question · variable |
| event\_say · 4>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Tymoz.lua#L8) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 10>11 | e.message:findi("assist the coterie") → player:GetFactionValue(NPC) \>= -500 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Tymoz.lua#L12) Validus, Custodus, Katta, Castellum, intelligent, legionnaire, centurion, decision, meddling · gratitude |
| event\_say · 10>13 | e.message:findi("assist the coterie") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Tymoz.lua#L14) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Tymoz.lua#L21) custodus, damaged, require, deeds, helms |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= -500 and Damaged Custodus Legionnaire Helm #31748 + Damaged Custodus Legionnaire Helm #31748 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Tymoz.lua#L24) Excellent, Two, Validus, Custodus, righteous, goons, worry, less, self • Faction Coterie of the Eternal Night #1506 1 • Faction Validus Custodus #1503 -1 • Faction Nathyn Illuminious #1505 -1 • Faction Valdanov Zevfeer #1507 1 • QuestReward Blood Dipped Dart #31750 + pool 0 \| Blood Dipped Dart #31750 + pool 0 \| Blood Dipped Dart #31750 + pool 0 \| Blood Dipped Dart #31750 + pool 0 \| Blood Dipped Dart #31750 · exp 5000 |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= -500 and Damaged Custodus Centurion Helm #31749 + Damaged Custodus Centurion Helm #31749 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/Tymoz.lua#L31) Excellent, Two, Validus, Custodus, righteous, goons, worry, less, self • Faction Coterie of the Eternal Night #1506 1 • Faction Validus Custodus #1503 -1 • Faction Nathyn Illuminious #1505 -1 • Faction Valdanov Zevfeer #1507 1 • QuestReward Potent Vitae #31833 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05159

**Valdanov Zevfeer** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tenebrous/%23Valdanov_Zevfeer.lua)

NPC candidates 172014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · 6 | e.timer == "depop" | depop |

