# The Deep · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[an enthralled outcast](#t05182) · [An Enthralled Razorfiend](#t05179) · [An Enthralled Underbulk](#t05180) · [BurrowerBeast](#t05183) · [Deklean Korgad](#t05181) · [script init](#t05184)

## T05182

**an enthralled outcast** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/an_enthralled_outcast.lua)

NPC candidates 164001, 164018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 5>6 | e.wp \> 0 and NPC.WaypointPause \> 1 → rand == 1 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/an_enthralled_outcast.lua#L7) Apparently, intruder, smells, sniffs · conflict |
| event\_waypoint\_arrive · 5>8 | e.wp \> 0 and NPC.WaypointPause \> 1 → otherwise | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/an_enthralled_outcast.lua#L9) impression, distinct, cavern, knows, peers |
| event\_waypoint\_depart · 15>16 | e.wp \> 0 and NPC.WaypointPause \> 1 → rand == 1 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/an_enthralled_outcast.lua#L17) indifference, indication, searching, gives, food |
| event\_waypoint\_depart · 15>18 | e.wp \> 0 and NPC.WaypointPause \> 1 → otherwise | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/an_enthralled_outcast.lua#L19) looking, caves, gives, goes |

## T05179

**An Enthralled Razorfiend** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/An_Enthralled_Razorfiend.lua)

NPC candidates 164002, 164017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 5>6 | e.wp \> 0 and NPC.WaypointPause \> 1 → rand == 1 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/An_Enthralled_Razorfiend.lua#L7) mushroom, nibbles, small, feet |
| event\_waypoint\_arrive · 5>8 | e.wp \> 0 and NPC.WaypointPause \> 1 → otherwise | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/An_Enthralled_Razorfiend.lua#L9) impression, distinct, cavern, knows, peers |
| event\_waypoint\_depart · 15>16 | e.wp \> 0 and NPC.WaypointPause \> 1 → rand == 1 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/An_Enthralled_Razorfiend.lua#L17) finishes, feeding, moves |
| event\_waypoint\_depart · 15>18 | e.wp \> 0 and NPC.WaypointPause \> 1 → otherwise | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/An_Enthralled_Razorfiend.lua#L19) looking, caves, gives, goes |

## T05180

**An Enthralled Underbulk** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/An_Enthralled_Underbulk.lua)

NPC candidates 164004, 164032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp \> 0 and NPC.WaypointPause \> 1 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/An_Enthralled_Underbulk.lua#L3) mushroom, nibbles, small, feet |
| event\_waypoint\_depart · 8 | e.wp \> 0 and NPC.WaypointPause \> 1 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/An_Enthralled_Underbulk.lua#L9) finishes, feeding, moves |

## T05183

**BurrowerBeast** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/encounters/BurrowerBeast.lua)

NPC candidates 164116, 164011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| BeastSpawn · - | — | set\_proximity NPC.X-100, NPC.X+165, NPC.Y-325, NPC.Y+225, NPC.Z-10, NPC.Z+50 |
| BeastEnter · 13 | not ringActive and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(164098) | [L14 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/encounters/BurrowerBeast.lua#L14) momentarily, standing, beneath, surface, ground • set\_timer "wave", 10000 • set\_timer "proximity", 2000 |
| BeastTimer · 22 | not ringActive | stop\_timer "wave" • stop\_timer "proximity" |
| BeastTimer · 27>29 | e.timer == "wave" → wave == 1 | unique\_spawn A\_massive\_burrower · 164012, 0, 0, 1561, 284, -53, 64 • SpawnFirstType SpawnFirstType • set\_timer "wave", 192000 |
| BeastTimer · 27>33 | e.timer == "wave" → wave \<= 3 | SpawnFirstType SpawnFirstType • set\_timer "wave", 240000 |
| BeastTimer · 27>36 | e.timer == "wave" → wave \<= 6 | SpawnSecondType SpawnSecondType • set\_timer "wave", 240000 |
| BeastTimer · 27>39 | e.timer == "wave" → wave == 7 | SpawnThirdType SpawnThirdType • set\_timer "wave", 480000 |
| BeastTimer · 27>42 | e.timer == "wave" → wave == 8 | spawn2 A\_burrower\_parasite · 164011, 9, 0, 1790, 20, -77, 250 • stop\_timer "wave" |
| BeastTimer · 46>47 | e.timer == "proximity" → CountClientsInRing() == 0 | set\_timer "endring", 120000 • stop\_timer "wave" • stop\_timer "proximity" |
| BeastTimer · 52 | e.timer == "endring" | set\_timer "resetevent", 600000 • stop\_timer "endring" • EndRingEvent EndRingEvent |
| BeastTimer · 56 | e.timer == "resetevent" | stop\_timer "resetevent" • RingReset RingReset |
| BeastDeath · - | — | depop\_with\_timer 164098 |
| BeastDeath · - | — | EndRingEvent EndRingEvent |
| EndRingEvent · - | — | depop 164012 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 0, 1837, 146, -33, 240 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 0, 1671, 165, -21, 29 |
| SpawnFirstType · - | — | spawn2 eq.ChooseRandom(164005,164006,164007), 9, 0, 1649, 233, -32, 48 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 0, 1666, 392, -17, 88 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 0, 1747, 392, -27, 118 |
| SpawnFirstType · - | — | spawn2 eq.ChooseRandom(164005,164006,164007), 9, 0, 1847, 403, -36, 162 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 0, 1870, 389, -21, 150 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 0, 1882, 321, -32, 192 |
| SpawnFirstType · - | — | spawn2 eq.ChooseRandom(164005,164006,164007), 9, 0, 1903, 160, -16, 226 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 0, 1852, 206, -67, 222 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 0, 1770, 294, -59, 50 |
| SpawnFirstType · - | — | spawn2 eq.ChooseRandom(164005,164006,164007), 9, 0, 1790, 20, -77, 250 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 0, 1837, 146, -33, 240 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 0, 1649, 233, -32, 48 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 0, 1666, 392, -17, 88 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 0, 1747, 392, -27, 118 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 0, 1903, 160, -16, 226 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 0, 1770, 294, -59, 50 |
| SpawnThirdType · - | — | spawn2 A\_parasite\_larva · 164010, 9, 0, 1790, 20, -77, 250 |
| SpawnThirdType · - | — | spawn2 A\_parasite\_larva · 164010, 9, 0, 1810, 20, -77, 250 |
| event\_encounter\_load · - | — | register\_npc\_event "BurrowerBeast" Event.spawn 164116 BeastSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "BurrowerBeast" Event.enter 164116 BeastEnter |
| event\_encounter\_load · - | — | register\_npc\_event "BurrowerBeast" Event.timer 164116 BeastTimer |
| event\_encounter\_load · - | — | register\_npc\_event "BurrowerBeast" Event.death 164011 BeastDeath |

## T05181

**Deklean Korgad** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/Deklean_Korgad.lua)

NPC candidates 164082

**Inputs** · hail / move again / deep spore / chasm / fake bridge / thought horror

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/Deklean_Korgad.lua#L3) \[move again\] · suspiciously, completely, impossible, oblivious, bothered · standing |
| event\_say · 4 | e.message:findi("move again") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/Deklean_Korgad.lua#L5) \[deep spores\] · You're, shriekers, thrashing, beasties, supposed, scaring · directions, question |
| event\_say · 6 | e.message:findi("deep spore") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/Deklean_Korgad.lua#L7) Deepspores, Most, delicious, different, mushrooms, spending, universe · question |
| event\_say · 8 | e.message:findi("chasm") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/Deklean_Korgad.lua#L9) Hmm, There's, especially, obnoxious, corridor, crashing, explored |
| event\_say · 10 | e.message:findi("fake bridge") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/Deklean_Korgad.lua#L11) Somehow, Few, beasties, careless, lemmings, sneaking, straight · gratitude, warning, standing |
| event\_say · 12 | e.message:findi("thought horror") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/Deklean_Korgad.lua#L13) 2, Deep, Cavern, Bourbon, uncontrollably, shadowhaven, composure, tentacles, finally · request |
| event\_trade · 20 | A Deepspore #32400 + A Deepspore #32400 + A Deepspore #32400 + A Deepspore #32400 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/Deklean_Korgad.lua#L21) \[chasm\] · appreciate, mushrooms, hungrily, yourself, pockets · request, gratitude, standing • Faction Deklean Korgad #1569 2 • QuestReward A fungus covered hunk of rock #32402 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05184

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thedeep/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "BurrowerBeast" |

