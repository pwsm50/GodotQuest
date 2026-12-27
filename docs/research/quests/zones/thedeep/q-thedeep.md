# The Deep · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Agent of Solusek](#q05464) · [an enthralled outcast](#q05468) · [An Enthralled Razorfiend](#q05465) · [An Enthralled Underbulk](#q05466) · [BurrowerBeast](#q05469) · [Deklean Korgad](#q05467) · [script init](#q05470)

## Q05464

**Agent of Solusek** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/Agent_of_Solusek.lua)

NPC candidates 1200045

**Inputs** · Hail / patience

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/Agent_of_Solusek.lua#L5) \[patience\] · Sister, Goddess, Magic, Grey, Shissar, Temple, instructed, entrance, patience, provides, caverns · greeting · variable |
| event\_say · 6 | e.message:findi("patience") | [L7 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/Agent_of_Solusek.lua#L7) God, Fire, slightly, angered • Faction Temple of Solusek Ro #415 -1 • CastSpell 982, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05468

**an enthralled outcast** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/an_enthralled_outcast.lua)

NPC candidates 164018, 164001

Source text matches [T05182](../../zones/thedeep/t-thedeep.md#t05182). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05465

**An Enthralled Razorfiend** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/An_Enthralled_Razorfiend.lua)

NPC candidates 164017, 164002

Source text matches [T05179](../../zones/thedeep/t-thedeep.md#t05179). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05466

**An Enthralled Underbulk** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/An_Enthralled_Underbulk.lua)

NPC candidates 164032, 164004

Source text matches [T05180](../../zones/thedeep/t-thedeep.md#t05180). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05469

**BurrowerBeast** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/encounters/BurrowerBeast.lua)

NPC candidates 164116, 164011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| BeastSpawn · - | — | set\_proximity NPC.X-100, NPC.X+165, NPC.Y-325, NPC.Y+225, NPC.Z-10, NPC.Z+50 |
| BeastEnter · 13 | not ringActive and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(164098) | [L14 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/encounters/BurrowerBeast.lua#L14) momentarily, standing, beneath, surface, ground • set\_timer "wave", 10000 • set\_timer "proximity", 15000 |
| BeastTimer · 22 | not ringActive | stop\_timer "wave" • stop\_timer "proximity" |
| BeastTimer · 27>29 | e.timer == "wave" → wave == 1 | [L30 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/encounters/BurrowerBeast.lua#L30) burrowers, standing, beneath, surface, appear • unique\_spawn A\_massive\_burrower · 164012, 0, 1, 1561, 284, -53, 64 • SpawnFirstType SpawnFirstType • set\_timer "wave", 192000 |
| BeastTimer · 27>34 | e.timer == "wave" → wave \<= 2 | [L35 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/encounters/BurrowerBeast.lua#L35) burrowers, standing, beneath, surface, appear • SpawnFirstType SpawnFirstType • set\_timer "wave", 240000 |
| BeastTimer · 27>38 | e.timer == "wave" → wave \<= 6 | [L39 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/encounters/BurrowerBeast.lua#L39) Even, burrowers, standing, beneath, surface, appear • SpawnSecondType SpawnSecondType • set\_timer "wave", 240000 |
| BeastTimer · 27>42 | e.timer == "wave" → wave == 7 | [L43 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/encounters/BurrowerBeast.lua#L43) Powerful, burrowers, standing, beneath, surface, appear • SpawnThirdType SpawnThirdType • set\_timer "wave", 480000 |
| BeastTimer · 27>46 | e.timer == "wave" → wave == 8 | [L47 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/encounters/BurrowerBeast.lua#L47) burrower, parasite, appears, massive • spawn2 A\_burrower\_parasite · 164011, 9, 1, 1790, 20, -77, 250 • stop\_timer "wave" |
| BeastTimer · 51>52 | e.timer == "proximity" → CountClientsInRing() == 0 | [L53 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/encounters/BurrowerBeast.lua#L53) disappear, shaking, tremors, ground, begin • set\_timer "endring", 120000 • stop\_timer "wave" • stop\_timer "proximity" |
| BeastTimer · 58 | e.timer == "endring" | set\_timer "resetevent", 600000 • stop\_timer "endring" • EndRingEvent EndRingEvent |
| BeastTimer · 62 | e.timer == "resetevent" | stop\_timer "resetevent" • RingReset RingReset |
| BeastDeath · - | — | depop\_with\_timer 164098 |
| BeastDeath · - | — | EndRingEvent EndRingEvent |
| EndRingEvent · - | — | [L74 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/encounters/BurrowerBeast.lua#L74) burrowers, retreat, shaking, ceases, ground |
| EndRingEvent · - | — | depop 164012 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 1, 1837, 146, -33, 240 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 1, 1671, 165, -21, 29 |
| SpawnFirstType · - | — | spawn2 eq.ChooseRandom(164005,164006,164007), 9, 1, 1649, 233, -32, 48 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 1, 1666, 392, -17, 88 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 1, 1747, 392, -27, 118 |
| SpawnFirstType · - | — | spawn2 eq.ChooseRandom(164005,164006,164007), 9, 1, 1847, 403, -36, 162 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 1, 1870, 389, -21, 150 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 1, 1882, 321, -32, 192 |
| SpawnFirstType · - | — | spawn2 eq.ChooseRandom(164005,164006,164007), 9, 1, 1903, 160, -16, 226 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 1, 1852, 206, -67, 222 |
| SpawnFirstType · - | — | spawn2 A\_rock\_burrower · 164005, 9, 1, 1770, 294, -59, 50 |
| SpawnFirstType · - | — | spawn2 eq.ChooseRandom(164005,164006,164007), 9, 1, 1790, 20, -77, 250 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 1, 1837, 146, -33, 240 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 1, 1649, 233, -32, 48 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 1, 1666, 392, -17, 88 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 1, 1747, 392, -27, 118 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 1, 1903, 160, -16, 226 |
| SpawnSecondType · - | — | spawn2 A\_core\_burrower · 164009, 9, 1, 1770, 294, -59, 50 |
| SpawnThirdType · - | — | spawn2 A\_parasite\_larva · 164010, 9, 1, 1790, 20, -77, 250 |
| SpawnThirdType · - | — | spawn2 A\_parasite\_larva · 164010, 9, 1, 1810, 20, -77, 250 |
| event\_encounter\_load · - | — | RingReset RingReset |
| event\_encounter\_load · - | — | register\_npc\_event "BurrowerBeast" Event.spawn 164116 BeastSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "BurrowerBeast" Event.enter 164116 BeastEnter |
| event\_encounter\_load · - | — | register\_npc\_event "BurrowerBeast" Event.timer 164116 BeastTimer |
| event\_encounter\_load · - | — | register\_npc\_event "BurrowerBeast" Event.death 164011 BeastDeath |

## Q05467

**Deklean Korgad** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/Deklean_Korgad.lua)

NPC candidates 164082

**Inputs** · hail / move again / deep spore / chasm / fake bridge / thought horror

Source text matches [T05181](../../zones/thedeep/t-thedeep.md#t05181). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05470

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thedeep/script_init.lua)

Source text matches [T05184](../../zones/thedeep/t-thedeep.md#t05184). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

